using System;
using StarFishing.Progression;
using UnityEngine;

namespace StarFishing.Core
{
    public struct SaveResult
    {
        public bool success;
        public string errorMessage;
    }

    public struct LoadResult
    {
        public bool success;
        public bool wasMissing;
        public bool wasCorrupt;
        public SaveData data;
        public string errorMessage;
    }

    public class SaveSystem
    {
        public const string DefaultSaveKey = "star_fishing_save_v1";

        private readonly ISaveStorage _storage;
        private readonly string _saveKey;

        private InventoryManager _boundInventory;
        private StarAtlasManager _boundAtlas;
        private Func<SaveData> _captureCallback;
        private bool _suppressAutoSave;

        public event Action<SaveData> OnSaved;
        public event Action<string> OnSaveError;

        public SaveSystem(ISaveStorage storage = null, string saveKey = DefaultSaveKey)
        {
            _saveKey = string.IsNullOrEmpty(saveKey) ? DefaultSaveKey : saveKey;
            if (storage != null)
            {
                _storage = storage;
            }
            else
            {
#if UNITY_WEBGL && !UNITY_EDITOR
                _storage = new PlayerPrefsSaveStorage();
#else
                _storage = new FileSaveStorage(Application.persistentDataPath);
#endif
            }
        }

        public bool HasSave() => _storage.Exists(_saveKey);

        public void DeleteSave() => _storage.Delete(_saveKey);

        public SaveResult SaveNow(SaveData data)
        {
            if (data == null)
            {
                const string err = "Cannot save null SaveData.";
                OnSaveError?.Invoke(err);
                return new SaveResult { success = false, errorMessage = err };
            }

            try
            {
                data.schemaVersion = SaveData.CurrentSchemaVersion;
                data.savedAtUnixSeconds = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                string json = JsonUtility.ToJson(data, prettyPrint: true);
                _storage.Write(_saveKey, json);
                OnSaved?.Invoke(data);
                return new SaveResult { success = true };
            }
            catch (Exception ex)
            {
                OnSaveError?.Invoke(ex.Message);
                return new SaveResult { success = false, errorMessage = ex.Message };
            }
        }

        public LoadResult Load()
        {
            if (!_storage.Exists(_saveKey))
            {
                return new LoadResult
                {
                    success = true,
                    wasMissing = true,
                    wasCorrupt = false,
                    data = SaveData.CreateDefault()
                };
            }

            try
            {
                string json = _storage.Read(_saveKey);
                if (string.IsNullOrWhiteSpace(json))
                {
                    return new LoadResult
                    {
                        success = false,
                        wasCorrupt = true,
                        data = SaveData.CreateDefault(),
                        errorMessage = "Save file was empty."
                    };
                }

                SaveData parsed = JsonUtility.FromJson<SaveData>(json);
                if (parsed == null || parsed.schemaVersion <= 0)
                {
                    return new LoadResult
                    {
                        success = false,
                        wasCorrupt = true,
                        data = SaveData.CreateDefault(),
                        errorMessage = "Save file had invalid schema."
                    };
                }

                return new LoadResult
                {
                    success = true,
                    wasMissing = false,
                    wasCorrupt = false,
                    data = parsed
                };
            }
            catch (Exception ex)
            {
                return new LoadResult
                {
                    success = false,
                    wasCorrupt = true,
                    data = SaveData.CreateDefault(),
                    errorMessage = ex.Message
                };
            }
        }

        public void BindAutoSave(InventoryManager inventory, StarAtlasManager atlas, Func<SaveData> captureCallback)
        {
            UnbindAutoSave();

            _boundInventory = inventory;
            _boundAtlas = atlas;
            _captureCallback = captureCallback;

            if (_boundInventory != null)
            {
                _boundInventory.OnInventoryChanged += HandleAutoSaveTrigger;
            }
            if (_boundAtlas != null)
            {
                _boundAtlas.OnAtlasChanged += HandleAutoSaveTrigger;
            }
        }

        public void UnbindAutoSave()
        {
            if (_boundInventory != null)
            {
                _boundInventory.OnInventoryChanged -= HandleAutoSaveTrigger;
            }
            if (_boundAtlas != null)
            {
                _boundAtlas.OnAtlasChanged -= HandleAutoSaveTrigger;
            }

            _boundInventory = null;
            _boundAtlas = null;
            _captureCallback = null;
        }

        public void TriggerAutoSave()
        {
            if (_suppressAutoSave || _captureCallback == null) return;
            SaveData snapshot = _captureCallback();
            if (snapshot != null)
            {
                SaveNow(snapshot);
            }
        }

        public void RestoreInto(SaveData data, InventoryManager inventory, StarAtlasManager atlas)
        {
            SaveData source = data ?? SaveData.CreateDefault();
            _suppressAutoSave = true;
            try
            {
                inventory?.RestoreSaveData(source.inventory);
                atlas?.RestoreSaveData(source.atlas);
            }
            finally
            {
                _suppressAutoSave = false;
            }
        }

        private void HandleAutoSaveTrigger()
        {
            TriggerAutoSave();
        }
    }
}
