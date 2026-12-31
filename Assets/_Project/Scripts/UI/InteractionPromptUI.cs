using UnityEngine;
using UnityEngine.UI;
using StarFishing.Fishing;
using StarFishing.Player;
using StarFishing.World;

namespace StarFishing.UI
{
    /// <summary>
    /// Renders the floating world-space [E] / [Space / Click] prompt pill and the
    /// cozy Animal Crossing-style sign/plaque/NPC inspection card.
    /// </summary>
    public class InteractionPromptUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PlayerInteractionController interactionController;
        [SerializeField] private FishingStateMachine fishingStateMachine;
        [SerializeField] private Camera worldCamera;

        [Header("Floating Prompt Pill")]
        [SerializeField] private GameObject promptRoot;
        [SerializeField] private RectTransform promptRect;
        [SerializeField] private Text promptKeyText;
        [SerializeField] private Text promptLabelText;
        [SerializeField] private Image promptKeyBg;
        [SerializeField] private RectTransform promptKeyBgRect;
        [SerializeField] private RectTransform promptLabelRect;

        [Header("Inspection Card")]
        [SerializeField] private GameObject inspectionRoot;
        [SerializeField] private RectTransform inspectionCardRect;
        [SerializeField] private Text inspectionTitleText;
        [SerializeField] private GameObject inspectionSubTitleRoot;
        [SerializeField] private Text inspectionSubTitleText;
        [SerializeField] private Text inspectionBodyText;
        [SerializeField] private Button closeButton;

        private static readonly Color GoldBadge = new Color(1.00f, 0.83f, 0.28f, 1f);
        private static readonly Color MintBadge = new Color(0.32f, 0.82f, 0.72f, 1f);

        private float _inspectAnimTimer;
        private bool _wasInspecting;

        private void Awake()
        {
            if (worldCamera == null)
            {
                worldCamera = Camera.main;
            }
            if (closeButton != null)
            {
                closeButton.onClick.AddListener(HandleCloseClicked);
            }
        }

        private void Start()
        {
            if (promptRoot != null) promptRoot.SetActive(false);
            if (inspectionRoot != null) inspectionRoot.SetActive(false);
        }

        private void LateUpdate()
        {
            bool isInspecting = interactionController != null && interactionController.IsInspecting;
            if (isInspecting)
            {
                if (!_wasInspecting)
                {
                    _inspectAnimTimer = 0f;
                    PopulateInspectionCard(interactionController.InspectingTarget);
                }
                _wasInspecting = true;

                if (promptRoot != null && promptRoot.activeSelf) promptRoot.SetActive(false);
                if (inspectionRoot != null && !inspectionRoot.activeSelf) inspectionRoot.SetActive(true);

                _inspectAnimTimer += Time.deltaTime;
                if (inspectionCardRect != null)
                {
                    float t = Mathf.Clamp01(_inspectAnimTimer / 0.16f);
                    float s = Mathf.Lerp(0.86f, 1.0f, 1f - Mathf.Pow(1f - t, 3f));
                    inspectionCardRect.localScale = Vector3.one * s;
                }
                return;
            }

            _wasInspecting = false;
            if (inspectionRoot != null && inspectionRoot.activeSelf) inspectionRoot.SetActive(false);

            bool isIdle = fishingStateMachine == null || fishingStateMachine.CurrentState == FishingState.Idle;
            WorldInteractable target = interactionController != null ? interactionController.ActiveTarget : null;

            if (isIdle && target != null)
            {
                ShowWorldInteractPrompt(target);
            }
            else if (isIdle && fishingStateMachine != null && fishingStateMachine.CanFish)
            {
                ShowFishCastPrompt();
            }
            else if (promptRoot != null && promptRoot.activeSelf)
            {
                promptRoot.SetActive(false);
            }
        }

        private void PopulateInspectionCard(WorldInteractable target)
        {
            if (target == null) return;
            if (inspectionTitleText != null) inspectionTitleText.text = target.SignTitle;

            bool hasSub = !string.IsNullOrEmpty(target.SignSubTitle);
            if (inspectionSubTitleRoot != null) inspectionSubTitleRoot.SetActive(hasSub);
            if (inspectionSubTitleText != null && hasSub) inspectionSubTitleText.text = target.SignSubTitle;

            if (inspectionBodyText != null) inspectionBodyText.text = target.InspectionBody;
        }

        private void ShowWorldInteractPrompt(WorldInteractable target)
        {
            if (promptRoot == null || promptRect == null) return;
            if (!promptRoot.activeSelf) promptRoot.SetActive(true);

            if (promptKeyText != null) promptKeyText.text = target.PromptKey;
            if (promptLabelText != null) promptLabelText.text = target.PromptActionText;
            if (promptKeyBg != null) promptKeyBg.color = GoldBadge;
            ApplyPromptSizing(270f, 52f, 76f);

            Camera cam = worldCamera != null ? worldCamera : Camera.main;
            if (cam != null)
            {
                Vector3 screenPos = cam.WorldToScreenPoint(target.GetPromptWorldPosition());
                if (screenPos.z > 0f)
                {
                    float bob = Mathf.Sin(Time.time * 3.5f) * 4f;
                    promptRect.anchorMin = promptRect.anchorMax = Vector2.zero;
                    promptRect.pivot = new Vector2(0.5f, 0.5f);
                    promptRect.position = new Vector3(
                        Mathf.Clamp(screenPos.x, 180f, Screen.width - 180f),
                        Mathf.Clamp(screenPos.y + bob, 90f, Screen.height - 90f),
                        0f);
                }
            }
        }

        private void ShowFishCastPrompt()
        {
            if (promptRoot == null || promptRect == null) return;
            if (!promptRoot.activeSelf) promptRoot.SetActive(true);

            if (promptKeyText != null) promptKeyText.text = "Space / Click";
            if (promptLabelText != null) promptLabelText.text = "Cast Starline";
            if (promptKeyBg != null) promptKeyBg.color = MintBadge;
            ApplyPromptSizing(350f, 148f, 172f);

            promptRect.anchorMin = promptRect.anchorMax = new Vector2(0.5f, 0f);
            promptRect.pivot = new Vector2(0.5f, 0.5f);
            promptRect.anchoredPosition = new Vector2(0f, 92f + Mathf.Sin(Time.time * 3.0f) * 3f);
        }

        private void ApplyPromptSizing(float pillWidth, float keyWidth, float labelLeftOffset)
        {
            if (promptRect != null)
            {
                promptRect.sizeDelta = new Vector2(pillWidth, 54f);
            }
            RectTransform keyRt = promptKeyBgRect != null ? promptKeyBgRect : (promptKeyBg != null ? promptKeyBg.rectTransform : null);
            if (keyRt != null)
            {
                keyRt.sizeDelta = new Vector2(keyWidth, 38f);
            }
            if (promptLabelRect != null)
            {
                promptLabelRect.offsetMin = new Vector2(labelLeftOffset, 0f);
            }
        }

        private void HandleCloseClicked()
        {
            interactionController?.CloseInspection();
        }
    }
}
