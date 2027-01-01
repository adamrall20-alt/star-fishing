using System;
using System.Collections.Generic;
using StarFishing.Data;
using StarFishing.Fishing;
using StarFishing.Progression;
using StarFishing.UI;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace StarFishing.Core
{
    /// <summary>
    /// Persistent DontDestroyOnLoad session manager owning Inventory, StarAtlas, SaveSystem,
    /// WeatherClock, Onboarding, and Audio/Visual Settings.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
    public partial class GameSessionManager : MonoBehaviour
    {
        public static GameSessionManager Instance { get; private set; }

        [SerializeField] private ContentDatabaseSO contentDatabase;

        public ContentDatabaseSO ContentDatabase => contentDatabase;
        public InventoryManager Inventory { get; private set; }
        public StarAtlasManager Atlas { get; private set; }
        public SaveSystem SaveSystem { get; private set; }
        public WeatherClockModel WeatherClock { get; private set; }
        public OnboardingController Onboarding { get; private set; }
        public AudioSettingsSaveData Settings { get; private set; }
        public string CurrentLocationId { get; private set; } = "starlight_pier";

        public static float EffectiveSfxVolume => Instance != null
            ? GameSettingsUtility.ComputeEffectiveVolume(Instance.Settings.masterVolume, Instance.Settings.sfxVolume)
            : 1f;

        public static float EffectiveMusicVolume => Instance != null
            ? GameSettingsUtility.ComputeEffectiveVolume(Instance.Settings.masterVolume, Instance.Settings.musicVolume)
            : 0.8f;

        public event Action OnAutoSaved;
        public event Action<string> OnSoftWarning;
        public event Action<string> OnNewAtlasDiscovery;
        public event Action OnSessionRestored;

        private FishingStateMachine _registeredFsm;

        public static GameSessionManager EnsureInstance(ContentDatabaseSO fallbackDb = null)
        {
            if (Instance != null)
            {
                if (Instance.contentDatabase == null && fallbackDb != null)
                {
                    Instance.SetContentDatabase(fallbackDb);
                }
                return Instance;
            }

            var go = new GameObject("GameSessionManager");
            var mgr = go.AddComponent<GameSessionManager>();
            if (fallbackDb != null) mgr.SetContentDatabase(fallbackDb);
            return mgr;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeSystems();
        }

        private void Update()
        {
            WeatherClock?.Advance(Time.deltaTime);
        }

        private void OnDestroy()
        {
            if (_registeredFsm != null)
            {
                _registeredFsm.OnCatchSucceeded -= HandleCatchSucceeded;
                _registeredFsm.OnCastReleased -= HandleCastReleased;
                _registeredFsm = null;
            }

            if (SaveSystem != null)
            {
                SaveSystem.OnSaved -= HandleSystemSaved;
                SaveSystem.UnbindAutoSave();
            }

            if (Instance == this) Instance = null;
        }

        public void SetContentDatabase(ContentDatabaseSO db)
        {
            contentDatabase = db;
            RegisterAllSpeciesFromDatabase();
        }

        public bool HasExistingSave() => SaveSystem != null && SaveSystem.HasSave();

        public void StartNewJourney()
        {
            SaveData fresh = SaveData.CreateDefault();
            RestoreFromSaveData(fresh);
            SaveSystem.SaveNow(fresh);
            OnSessionRestored?.Invoke();
        }

        public void ContinueJourney()
        {
            LoadResult loaded = SaveSystem.Load();
            RestoreFromSaveData(loaded.data);
            OnSessionRestored?.Invoke();
        }

        public SaveResult SaveNow()
        {
            return SaveSystem.SaveNow(CaptureSaveData());
        }

        public void ApplySettings(AudioSettingsSaveData next)
        {
            if (next == null) return;
            Settings.masterVolume = GameSettingsUtility.Clamp01(next.masterVolume);
            Settings.musicVolume = GameSettingsUtility.Clamp01(next.musicVolume);
            Settings.sfxVolume = GameSettingsUtility.Clamp01(next.sfxVolume);
            Settings.bloomEnabled = next.bloomEnabled;
            Settings.screenShakeEnabled = next.screenShakeEnabled;
            Settings.fullscreenEnabled = next.fullscreenEnabled;

            AudioListener.volume = Settings.masterVolume;

            Volume[] volumes = FindObjectsByType<Volume>();
            for (int i = 0; i < volumes.Length; i++)
            {
                if (volumes[i] != null && volumes[i].profile != null && volumes[i].profile.TryGet(out Bloom bloom))
                {
                    bloom.active = Settings.bloomEnabled;
                }
            }

#if !UNITY_EDITOR
            Screen.fullScreen = Settings.fullscreenEnabled;
#endif
        }

        public void RegisterFishingStateMachine(FishingStateMachine fsm)
        {
            if (_registeredFsm == fsm) return;
            if (_registeredFsm != null)
            {
                _registeredFsm.OnCatchSucceeded -= HandleCatchSucceeded;
                _registeredFsm.OnCastReleased -= HandleCastReleased;
            }

            _registeredFsm = fsm;
            if (_registeredFsm != null)
            {
                _registeredFsm.OnCatchSucceeded += HandleCatchSucceeded;
                _registeredFsm.OnCastReleased += HandleCastReleased;
            }
        }

        public SaveData CaptureSaveData()
        {
            return new SaveData
            {
                schemaVersion = SaveData.CurrentSchemaVersion,
                savedAtUnixSeconds = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                currentLocationId = CurrentLocationId,
                inventory = Inventory.CaptureSaveData(),
                atlas = Atlas.CaptureSaveData(),
                settings = new AudioSettingsSaveData
                {
                    masterVolume = Settings.masterVolume,
                    musicVolume = Settings.musicVolume,
                    sfxVolume = Settings.sfxVolume,
                    bloomEnabled = Settings.bloomEnabled,
                    screenShakeEnabled = Settings.screenShakeEnabled,
                    fullscreenEnabled = Settings.fullscreenEnabled
                },
                onboardingStep = Onboarding.CurrentStep,
                onboardingCompleted = Onboarding.IsCompleted
            };
        }

        private void InitializeSystems()
        {
            Inventory = new InventoryManager();
            Atlas = new StarAtlasManager();
            SaveSystem = new SaveSystem();
            WeatherClock = new WeatherClockModel(GameConstants.WeatherCycleDurationSeconds);
            Onboarding = new OnboardingController();
            Settings = new AudioSettingsSaveData();

            RegisterAllSpeciesFromDatabase();

            SaveSystem.OnSaved += HandleSystemSaved;
            SaveSystem.BindAutoSave(Inventory, Atlas, CaptureSaveData);

            if (SaveSystem.HasSave())
            {
                LoadResult loaded = SaveSystem.Load();
                RestoreFromSaveData(loaded.data);
            }
            else
            {
                ApplySettings(Settings);
            }
        }

        private void RegisterAllSpeciesFromDatabase()
        {
            if (contentDatabase == null || contentDatabase.catches == null || Atlas == null) return;
            var ids = new List<string>(contentDatabase.catches.Count);
            for (int i = 0; i < contentDatabase.catches.Count; i++)
            {
                if (contentDatabase.catches[i] != null && !string.IsNullOrEmpty(contentDatabase.catches[i].id))
                {
                    ids.Add(contentDatabase.catches[i].id);
                }
            }
            Atlas.RegisterSpecies(ids);
        }

        private void RestoreFromSaveData(SaveData data)
        {
            SaveData source = data ?? SaveData.CreateDefault();
            CurrentLocationId = string.IsNullOrEmpty(source.currentLocationId) ? "starlight_pier" : source.currentLocationId;
            SaveSystem.RestoreInto(source, Inventory, Atlas);
            Onboarding.Restore(source.onboardingStep, source.onboardingCompleted);
            ApplySettings(source.settings ?? new AudioSettingsSaveData());
        }

        private void HandleCatchSucceeded(CaughtStarInstance caught)
        {
            if (caught == null || caught.definition == null) return;

            InventoryCatchItem added = Inventory.AddCaughtInstance(caught);
            if (added == null)
            {
                OnSoftWarning?.Invoke("Bag full! Sell catches at Pip's Observatory.");
            }

            AtlasRecordResult rec = Atlas.RecordCatch(caught.definition.id, caught.weightKg, caught.mutation);
            if (rec.isNewSpecies)
            {
                OnNewAtlasDiscovery?.Invoke(caught.definition.id);
            }
        }

        private void HandleCastReleased(bool wasPerfect)
        {
            if (string.IsNullOrEmpty(Inventory.EquippedBaitId)) return;
            string baitId = Inventory.EquippedBaitId;
            if (Inventory.TryConsumeBait(baitId, 1) && Inventory.GetBaitCount(baitId) <= 0)
            {
                OnSoftWarning?.Invoke("Out of bait!");
            }
        }

        private void HandleSystemSaved(SaveData _)
        {
            OnAutoSaved?.Invoke();
        }
    }
}
