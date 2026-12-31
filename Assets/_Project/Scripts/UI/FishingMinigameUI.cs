using UnityEngine;
using UnityEngine.UI;
using StarFishing.Fishing;

namespace StarFishing.UI
{
    /// <summary>
    /// Controls the M1 Cast Charge Bar, Bite '!' Alert, Horizontal Fisch-style Reeling Bar,
    /// Circular Starlight Progress Ring, and gentle status/escape toasts.
    /// </summary>
    public class FishingMinigameUI : MonoBehaviour
    {
        [Header("Core Reference")]
        [SerializeField] private FishingStateMachine stateMachine;

        [Header("Legacy Idle Prompt (Hidden)")]
        [SerializeField] private GameObject idlePromptRoot;
        [SerializeField] private Text idlePromptText;

        [Header("Cast Charge Bar")]
        [SerializeField] private GameObject chargeBarRoot;
        [SerializeField] private RectTransform chargeTrackRect;
        [SerializeField] private RectTransform chargeFillRect;
        [SerializeField] private RectTransform perfectZoneRect;

        [Header("Bite Alert")]
        [SerializeField] private GameObject biteAlertRoot;

        [Header("Horizontal Reeling Bar")]
        [SerializeField] private GameObject reelBarRoot;
        [SerializeField] private RectTransform reelTrackRect;
        [SerializeField] private RectTransform lanternZoneRect;
        [SerializeField] private Image lanternZoneImage;
        [SerializeField] private RectTransform catchStarRect;
        [SerializeField] private Image catchStarImage;
        [SerializeField] private Image progressRingFill;
        [SerializeField] private Text progressPercentText;

        [Header("Toast Banner")]
        [SerializeField] private GameObject toastRoot;
        [SerializeField] private Text toastText;
        [SerializeField] private CanvasGroup toastCanvasGroup;

        private float _toastTimer;
        private float _toastDuration = 2.0f;

        private static readonly Color AlignedZoneColor = new Color(1.00f, 0.96f, 0.78f, 1.0f);
        private static readonly Color OffTargetZoneColor = new Color(0.95f, 0.78f, 0.45f, 0.65f);
        private static readonly Color ProgressGold = new Color(1.00f, 0.83f, 0.28f, 1.0f);
        private static readonly Color ProgressCyan = new Color(0.30f, 0.90f, 1.00f, 1.0f);
        private static readonly Color TelegraphMagenta = new Color(1.00f, 0.36f, 0.66f, 1.0f);

        private void Awake()
        {
            HideLegacyIdlePrompt();
        }

        private void OnEnable()
        {
            if (stateMachine != null)
            {
                stateMachine.OnStateChanged += HandleStateChanged;
                stateMachine.OnCastReleased += HandleCastReleased;
                stateMachine.OnCatchEscaped += HandleCatchEscaped;
            }
        }

        private void OnDisable()
        {
            if (stateMachine != null)
            {
                stateMachine.OnStateChanged -= HandleStateChanged;
                stateMachine.OnCastReleased -= HandleCastReleased;
                stateMachine.OnCatchEscaped -= HandleCatchEscaped;
            }
        }

        private void Start()
        {
            HideLegacyIdlePrompt();
            ConfigurePerfectZoneVisual();
            if (stateMachine != null)
            {
                HandleStateChanged(stateMachine.CurrentState);
            }
            if (toastRoot != null)
            {
                toastRoot.SetActive(false);
            }
        }

        private void HideLegacyIdlePrompt()
        {
            if (idlePromptRoot != null)
            {
                idlePromptRoot.SetActive(false);
                return;
            }

            Transform searchRoot = transform;
            Canvas parentCanvas = GetComponentInParent<Canvas>();
            if (parentCanvas != null)
            {
                searchRoot = parentCanvas.transform;
            }

            Transform legacyPill = searchRoot.Find("IdlePromptPill");
            if (legacyPill != null)
            {
                legacyPill.gameObject.SetActive(false);
            }
        }

        private void Update()
        {
            UpdateToast(Time.deltaTime);

            if (stateMachine == null) return;

            switch (stateMachine.CurrentState)
            {
                case FishingState.ChargingCast:
                    UpdateChargeBar();
                    break;
                case FishingState.BiteAlert:
                    if (biteAlertRoot != null)
                    {
                        float pulse = 1.0f + Mathf.Sin(Time.time * 24f) * 0.14f;
                        biteAlertRoot.transform.localScale = Vector3.one * pulse;
                    }
                    break;
                case FishingState.Reeling:
                    UpdateReelingBar();
                    break;
            }
        }

        private void HandleStateChanged(FishingState state)
        {
            if (idlePromptRoot != null) idlePromptRoot.SetActive(false);
            if (chargeBarRoot != null) chargeBarRoot.SetActive(state == FishingState.ChargingCast);
            if (biteAlertRoot != null) biteAlertRoot.SetActive(state == FishingState.BiteAlert);
            if (reelBarRoot != null) reelBarRoot.SetActive(state == FishingState.Reeling);
        }

        private void HandleCastReleased(bool wasPerfect)
        {
            if (wasPerfect)
            {
                ShowToast("★ Perfect Cast! (+15% Luck)", 1.7f);
            }
        }

        private void HandleCatchEscaped(string message)
        {
            ShowToast(message, 2.4f);
        }

        private void ConfigurePerfectZoneVisual()
        {
            if (stateMachine == null || perfectZoneRect == null) return;
            perfectZoneRect.anchorMin = new Vector2(stateMachine.PerfectZoneMin, 0f);
            perfectZoneRect.anchorMax = new Vector2(stateMachine.PerfectZoneMax, 1f);
            perfectZoneRect.offsetMin = Vector2.zero;
            perfectZoneRect.offsetMax = Vector2.zero;
        }

        private void UpdateChargeBar()
        {
            if (chargeFillRect == null) return;
            float fill = Mathf.Clamp01(stateMachine.CastCharge01);
            chargeFillRect.anchorMin = new Vector2(0f, 0f);
            chargeFillRect.anchorMax = new Vector2(fill, 1f);
            chargeFillRect.offsetMin = Vector2.zero;
            chargeFillRect.offsetMax = Vector2.zero;
        }

        private void UpdateReelingBar()
        {
            if (reelTrackRect == null) return;
            float trackWidth = reelTrackRect.rect.width;

            // Position & size Lantern Zone
            if (lanternZoneRect != null)
            {
                float halfW = stateMachine.LanternZoneHalfWidth;
                float center = stateMachine.LanternZoneCenter;
                float zoneWidth = halfW * 2f * trackWidth;
                lanternZoneRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, zoneWidth);
                lanternZoneRect.anchoredPosition = new Vector2((center - 0.5f) * trackWidth, 0f);
            }

            if (lanternZoneImage != null)
            {
                lanternZoneImage.color = stateMachine.IsLanternAligned ? AlignedZoneColor : OffTargetZoneColor;
            }

            // Position Catch Star + Telegraph Flash
            if (catchStarRect != null)
            {
                float starX = (stateMachine.CatchStarPosition - 0.5f) * trackWidth;
                catchStarRect.anchoredPosition = new Vector2(starX, 0f);

                bool telegraph = stateMachine.IsCatchTelegraphingDash;
                float scale = telegraph ? (1.18f + Mathf.Sin(Time.time * 42f) * 0.14f) : 1.0f;
                catchStarRect.localScale = Vector3.one * scale;

                if (catchStarImage != null)
                {
                    catchStarImage.color = telegraph
                        ? Color.Lerp(Color.white, TelegraphMagenta, 0.5f + 0.5f * Mathf.Sin(Time.time * 40f))
                        : Color.white;
                }
            }

            // Circular Starlight Progress Ring
            float prog = stateMachine.CatchProgress01;
            if (progressRingFill != null)
            {
                progressRingFill.fillAmount = prog;
                progressRingFill.color = Color.Lerp(ProgressGold, ProgressCyan, prog);
            }

            if (progressPercentText != null)
            {
                progressPercentText.text = $"{Mathf.RoundToInt(prog * 100f)}%";
            }
        }

        private void ShowToast(string message, float duration)
        {
            if (toastRoot == null || toastText == null) return;
            toastText.text = message;
            _toastDuration = Mathf.Max(0.6f, duration);
            _toastTimer = _toastDuration;
            toastRoot.SetActive(true);
            if (toastCanvasGroup != null) toastCanvasGroup.alpha = 1f;
        }

        private void UpdateToast(float dt)
        {
            if (toastRoot == null || !toastRoot.activeSelf) return;
            _toastTimer -= dt;
            if (_toastTimer <= 0f)
            {
                toastRoot.SetActive(false);
                return;
            }
            if (toastCanvasGroup != null && _toastTimer < 0.45f)
            {
                toastCanvasGroup.alpha = Mathf.Clamp01(_toastTimer / 0.45f);
            }
        }
    }
}
