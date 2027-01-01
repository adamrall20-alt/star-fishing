using System.Collections.Generic;
using StarFishing.Core;
using StarFishing.Data;
using StarFishing.Fishing;
using StarFishing.Player;
using StarFishing.Progression;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace StarFishing.UI
{
    public class WeatherTooltipTrigger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        public GameObject tooltipRoot;

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (tooltipRoot != null) tooltipRoot.SetActive(true);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (tooltipRoot != null) tooltipRoot.SetActive(false);
        }
    }

    /// <summary>
    /// Master M4 In-Game HUD Controller:
    /// Top-Left Starbits + Location, Top-Right 5 Quick Menu Pills + Active Quest Mini-Card,
    /// Bottom-Left Rod & Bait Pills + Quick Bait Selector, Bottom-Right Weather Clock + Saved Toast.
    /// </summary>
    public class GameHUDController : MonoBehaviour
    {
        [Header("Gameplay References")]
        [SerializeField] private ContentDatabaseSO contentDatabase;
        [SerializeField] private FishingStateMachine fishingStateMachine;
        [SerializeField] private PlayerController3D playerController;
        [SerializeField] private PlayerInteractionController interactionController;

        [Header("Top-Left Pills")]
        [SerializeField] private RectTransform starbitPillRect;
        [SerializeField] private Text starbitText;
        [SerializeField] private Text locationText;

        [Header("Top-Right Quick Menu & Quest Mini-Card")]
        [SerializeField] private Button bagButton;
        [SerializeField] private GameObject bagUnreadDot;
        [SerializeField] private Button atlasButton;
        [SerializeField] private GameObject atlasUnreadDot;
        [SerializeField] private Button questsButton;
        [SerializeField] private Button mapButton;
        [SerializeField] private Button pauseButton;
        [SerializeField] private Button questCollapseButton;
        [SerializeField] private GameObject questBodyRoot;
        [SerializeField] private Text questTitleText;
        [SerializeField] private Text questProgressText;

        [Header("Bottom-Left Gear Pills")]
        [SerializeField] private Text rodNameText;
        [SerializeField] private Button baitPillButton;
        [SerializeField] private Text baitNameText;
        [SerializeField] private GameObject quickBaitPopupRoot;
        [SerializeField] private Transform quickBaitListContainer;
        [SerializeField] private Sprite pillSprite;
        [SerializeField] private Font uiFont;

        [Header("Bottom-Right Weather & Saved Toast")]
        [SerializeField] private Image weatherIconImage;
        [SerializeField] private Text weatherLabelText;
        [SerializeField] private Image weatherRingFill;
        [SerializeField] private GameObject weatherTooltipRoot;
        [SerializeField] private Text weatherTooltipText;
        [SerializeField] private GameObject savedToastRoot;

        [Header("Top-Center Warning Toast")]
        [SerializeField] private GameObject warningToastRoot;
        [SerializeField] private Text warningToastText;

        [Header("Panels")]
        [SerializeField] private InventoryPanelUI inventoryPanel;
        [SerializeField] private StarAtlasPanelUI atlasPanel;
        [SerializeField] private QuestsAndMapPanelUI questsAndMapPanel;
        [SerializeField] private PauseMenuUI pauseMenu;
        [SerializeField] private OnboardingCardUI onboardingCard;

        private readonly UIPanelRouter _router = new UIPanelRouter();
        private readonly ToastQueueModel _warningQueue = new ToastQueueModel();

        private float _displayedStarbits;
        private int _targetStarbits;
        private float _starbitBounceTimer;
        private float _savedToastTimer;
        private bool _questCollapsed;

        private void Awake()
        {
            GameSessionManager session = GameSessionManager.EnsureInstance(contentDatabase);
            if (fishingStateMachine != null)
            {
                session.RegisterFishingStateMachine(fishingStateMachine);
            }

            if (bagButton != null) bagButton.onClick.AddListener(() => _router.TogglePanel(MenuPanelType.Inventory));
            if (atlasButton != null) atlasButton.onClick.AddListener(() => _router.TogglePanel(MenuPanelType.Atlas));
            if (questsButton != null) questsButton.onClick.AddListener(() => _router.TogglePanel(MenuPanelType.Quests));
            if (mapButton != null) mapButton.onClick.AddListener(() => _router.TogglePanel(MenuPanelType.Map));
            if (pauseButton != null) pauseButton.onClick.AddListener(() => _router.TogglePanel(MenuPanelType.Pause));
            if (questCollapseButton != null) questCollapseButton.onClick.AddListener(ToggleQuestMiniCard);
            if (baitPillButton != null) baitPillButton.onClick.AddListener(ToggleQuickBaitPopup);

            inventoryPanel?.BindClose(() => _router.CloseAll());
            atlasPanel?.BindClose(() => _router.CloseAll());
            questsAndMapPanel?.BindClose(() => _router.CloseAll());
            pauseMenu?.Bind(_router);
        }

        private void OnEnable()
        {
            _router.OnPanelChanged += HandlePanelChanged;

            GameSessionManager session = GameSessionManager.Instance;
            if (session != null)
            {
                session.Inventory.OnStarbitsChanged += HandleStarbitsChanged;
                session.Inventory.OnInventoryChanged += RefreshGearAndQuestUI;
                session.Inventory.OnCatchAdded += HandleCatchAdded;
                session.OnAutoSaved += HandleAutoSaved;
                session.OnSoftWarning += HandleSoftWarning;
                session.OnNewAtlasDiscovery += HandleNewAtlasDiscovery;
                session.WeatherClock.OnWeatherChanged += HandleWeatherChanged;
                onboardingCard?.Bind(session.Onboarding);
            }
        }

        private void OnDisable()
        {
            _router.OnPanelChanged -= HandlePanelChanged;
            Time.timeScale = 1f;

            GameSessionManager session = GameSessionManager.Instance;
            if (session != null)
            {
                session.Inventory.OnStarbitsChanged -= HandleStarbitsChanged;
                session.Inventory.OnInventoryChanged -= RefreshGearAndQuestUI;
                session.Inventory.OnCatchAdded -= HandleCatchAdded;
                session.OnAutoSaved -= HandleAutoSaved;
                session.OnSoftWarning -= HandleSoftWarning;
                session.OnNewAtlasDiscovery -= HandleNewAtlasDiscovery;
                session.WeatherClock.OnWeatherChanged -= HandleWeatherChanged;
            }
        }

        private void Start()
        {
            GameSessionManager session = GameSessionManager.Instance;
            if (session != null)
            {
                _targetStarbits = session.Inventory.Starbits;
                _displayedStarbits = _targetStarbits;
                UpdateStarbitText();
                RefreshLocationPill(session);
                RefreshGearAndQuestUI();
                HandleWeatherChanged(session.WeatherClock.CurrentWeather);
            }

            if (bagUnreadDot != null) bagUnreadDot.SetActive(false);
            if (atlasUnreadDot != null) atlasUnreadDot.SetActive(false);
            if (quickBaitPopupRoot != null) quickBaitPopupRoot.SetActive(false);
            if (weatherTooltipRoot != null) weatherTooltipRoot.SetActive(false);
            if (savedToastRoot != null) savedToastRoot.SetActive(false);
            if (warningToastRoot != null) warningToastRoot.SetActive(false);

            ApplyPanelVisibility(MenuPanelType.None);
        }

        private void Update()
        {
            HandleHotkeys();
            UpdateStarbitCountUp();
            UpdateWeatherClockRing();
            UpdateToasts();
        }

        private void HandleHotkeys()
        {
            Keyboard kb = Keyboard.current;
            if (kb == null) return;

            if (interactionController != null && interactionController.IsInspecting)
            {
                return;
            }

            if (kb.escapeKey.wasPressedThisFrame)
            {
                _router.HandleEscape();
                return;
            }

            if (kb.tabKey.wasPressedThisFrame)
            {
                _router.TogglePanel(MenuPanelType.Inventory);
            }
            else if (kb.bKey.wasPressedThisFrame)
            {
                _router.TogglePanel(MenuPanelType.Atlas);
            }
            else if (kb.qKey.wasPressedThisFrame)
            {
                _router.TogglePanel(MenuPanelType.Quests);
            }
            else if (kb.mKey.wasPressedThisFrame)
            {
                _router.TogglePanel(MenuPanelType.Map);
            }
        }

        private void HandlePanelChanged(MenuPanelType prev, MenuPanelType current)
        {
            ApplyPanelVisibility(current);

            if (current == MenuPanelType.Inventory && bagUnreadDot != null) bagUnreadDot.SetActive(false);
            if (current == MenuPanelType.Atlas && atlasUnreadDot != null) atlasUnreadDot.SetActive(false);
            if (current != MenuPanelType.None && quickBaitPopupRoot != null) quickBaitPopupRoot.SetActive(false);

            bool locked = _router.IsGameplayInputLocked;
            if (playerController != null) playerController.ExternalInputLocked = locked;
            if (interactionController != null) interactionController.ExternalInputLocked = locked;
            if (fishingStateMachine != null) fishingStateMachine.ExternalInputLocked = locked;

            Time.timeScale = _router.IsPaused ? 0f : 1f;
        }

        private void ApplyPanelVisibility(MenuPanelType current)
        {
            inventoryPanel?.SetVisible(current == MenuPanelType.Inventory);
            atlasPanel?.SetVisible(current == MenuPanelType.Atlas);
            questsAndMapPanel?.SetPanelState(current);
            pauseMenu?.SetPanelState(current);
        }

        private void HandleStarbitsChanged(int newTotal)
        {
            if (newTotal > _targetStarbits) _starbitBounceTimer = 0.25f;
            _targetStarbits = newTotal;
        }

        private void UpdateStarbitCountUp()
        {
            if (Mathf.Abs(_displayedStarbits - _targetStarbits) > 0.1f)
            {
                _displayedStarbits = Mathf.MoveTowards(_displayedStarbits, _targetStarbits, Time.unscaledDeltaTime * Mathf.Max(40f, Mathf.Abs(_targetStarbits - _displayedStarbits) * 5f));
                UpdateStarbitText();
            }

            if (_starbitBounceTimer > 0f && starbitPillRect != null)
            {
                _starbitBounceTimer = Mathf.Max(0f, _starbitBounceTimer - Time.unscaledDeltaTime);
                float s = 1f + Mathf.Sin((_starbitBounceTimer / 0.25f) * Mathf.PI) * 0.12f;
                starbitPillRect.localScale = Vector3.one * s;
            }
        }

        private void UpdateStarbitText()
        {
            if (starbitText != null) starbitText.text = $"★ {Mathf.RoundToInt(_displayedStarbits)}";
        }

        private void RefreshLocationPill(GameSessionManager session)
        {
            if (locationText == null || session.ContentDatabase == null) return;
            LocationSO loc = session.ContentDatabase.GetLocation(session.CurrentLocationId);
            locationText.text = loc != null ? loc.displayName : "Starlight Pier";
        }

        private void RefreshGearAndQuestUI()
        {
            GameSessionManager session = GameSessionManager.Instance;
            if (session == null) return;

            InventoryManager inv = session.Inventory;
            ContentDatabaseSO db = session.ContentDatabase;

            if (rodNameText != null)
            {
                RodSO rod = db != null ? db.GetRod(inv.EquippedRodId) : null;
                rodNameText.text = rod != null ? rod.displayName : inv.EquippedRodId;
            }

            if (baitNameText != null)
            {
                if (string.IsNullOrEmpty(inv.EquippedBaitId))
                {
                    baitNameText.text = "Bait: None";
                }
                else
                {
                    BaitSO bait = db != null ? db.GetBait(inv.EquippedBaitId) : null;
                    int count = inv.GetBaitCount(inv.EquippedBaitId);
                    baitNameText.text = $"{(bait != null ? bait.displayName : inv.EquippedBaitId)} ×{count}";
                }
            }

            if (questTitleText != null && questProgressText != null && db != null && db.quests.Count > 0)
            {
                QuestSO q = db.quests[0];
                if (q != null)
                {
                    int progress = Mathf.Min(q.targetCount, inv.CatchCount);
                    questTitleText.text = q.title;
                    questProgressText.text = $"Catch {progress}/{q.targetCount} Star-Catches";
                }
            }
        }

        private void ToggleQuestMiniCard()
        {
            _questCollapsed = !_questCollapsed;
            if (questBodyRoot != null) questBodyRoot.SetActive(!_questCollapsed);
        }

        private void ToggleQuickBaitPopup()
        {
            if (quickBaitPopupRoot == null) return;
            bool next = !quickBaitPopupRoot.activeSelf;
            quickBaitPopupRoot.SetActive(next);
            if (next) PopulateQuickBaitPopup();
        }

        private void PopulateQuickBaitPopup()
        {
            GameSessionManager session = GameSessionManager.Instance;
            if (session == null || quickBaitListContainer == null) return;

            for (int i = quickBaitListContainer.childCount - 1; i >= 0; i--)
            {
                Destroy(quickBaitListContainer.GetChild(i).gameObject);
            }

            CreateQuickBaitButton("None (No Bait)", string.Empty, session.Inventory);
            IReadOnlyList<BaitStack> baits = session.Inventory.Baits;
            for (int i = 0; i < baits.Count; i++)
            {
                BaitSO def = session.ContentDatabase != null ? session.ContentDatabase.GetBait(baits[i].baitId) : null;
                string label = $"{(def != null ? def.displayName : baits[i].baitId)} ×{baits[i].quantity}";
                CreateQuickBaitButton(label, baits[i].baitId, session.Inventory);
            }
        }

        private void CreateQuickBaitButton(string label, string baitId, InventoryManager inv)
        {
            var go = new GameObject("BaitOption", typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(quickBaitListContainer, false);
            go.GetComponent<RectTransform>().sizeDelta = new Vector2(210f, 38f);
            var img = go.GetComponent<Image>();
            img.sprite = pillSprite;
            img.type = Image.Type.Sliced;
            img.color = string.Equals(inv.EquippedBaitId, baitId, System.StringComparison.Ordinal)
                ? new Color(0.32f, 0.82f, 0.72f, 1f)
                : new Color(1.00f, 0.98f, 0.90f, 1f);

            go.GetComponent<Button>().onClick.AddListener(() =>
            {
                inv.TryEquipBait(baitId);
                quickBaitPopupRoot.SetActive(false);
            });

            var txtGo = new GameObject("Label", typeof(RectTransform), typeof(Text));
            txtGo.transform.SetParent(go.transform, false);
            var rt = txtGo.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            var t = txtGo.GetComponent<Text>();
            t.font = uiFont != null ? uiFont : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.text = label;
            t.fontSize = 15;
            t.fontStyle = FontStyle.Bold;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = new Color(0.29f, 0.21f, 0.18f, 1f);
        }

        private void HandleWeatherChanged(WeatherType weather)
        {
            GameSessionManager session = GameSessionManager.Instance;
            WeatherSO w = session != null && session.ContentDatabase != null
                ? session.ContentDatabase.GetWeather(weather)
                : null;

            if (weatherIconImage != null && w != null && w.icon != null)
            {
                weatherIconImage.sprite = w.icon;
            }
            if (weatherLabelText != null)
            {
                weatherLabelText.text = w != null ? w.displayName : weather.ToString();
            }
            if (weatherTooltipText != null)
            {
                weatherTooltipText.text = w != null ? $"{w.displayName}\n{w.bonusSummary}" : weather.ToString();
            }
        }

        private void UpdateWeatherClockRing()
        {
            GameSessionManager session = GameSessionManager.Instance;
            if (session == null || weatherRingFill == null) return;
            weatherRingFill.fillAmount = session.WeatherClock.NormalizedRemaining01;
        }

        private void HandleCatchAdded(InventoryCatchItem _)
        {
            if (bagUnreadDot != null && _router.ActivePanel != MenuPanelType.Inventory)
            {
                bagUnreadDot.SetActive(true);
            }
        }

        private void HandleNewAtlasDiscovery(string _)
        {
            if (atlasUnreadDot != null && _router.ActivePanel != MenuPanelType.Atlas)
            {
                atlasUnreadDot.SetActive(true);
            }
        }

        private void HandleAutoSaved()
        {
            _savedToastTimer = 1.8f;
            if (savedToastRoot != null) savedToastRoot.SetActive(true);
        }

        private void HandleSoftWarning(string message)
        {
            _warningQueue.Enqueue(message, 2.5f);
        }

        private void UpdateToasts()
        {
            if (_savedToastTimer > 0f)
            {
                _savedToastTimer -= Time.unscaledDeltaTime;
                if (_savedToastTimer <= 0f && savedToastRoot != null)
                {
                    savedToastRoot.SetActive(false);
                }
            }

            _warningQueue.Tick(Time.unscaledDeltaTime);
            if (warningToastRoot != null)
            {
                bool show = _warningQueue.HasActiveToast;
                if (warningToastRoot.activeSelf != show) warningToastRoot.SetActive(show);
                if (show && warningToastText != null) warningToastText.text = _warningQueue.ActiveMessage;
            }
        }
    }
}
