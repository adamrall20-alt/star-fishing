using UnityEngine;
using UnityEngine.UI;
using StarFishing.Fishing;

namespace StarFishing.UI
{
    /// <summary>
    /// Cozy cream-cloud Catch Result Popup + M1 session Starbit counter.
    /// </summary>
    public class CatchResultPopupUI : MonoBehaviour
    {
        [SerializeField] private FishingStateMachine stateMachine;
        [SerializeField] private GameObject popupRoot;
        [SerializeField] private RectTransform cardTransform;
        [SerializeField] private Image catchIllustrationImage;
        [SerializeField] private Text catchNameText;
        [SerializeField] private Text weightAndValueText;
        [SerializeField] private Image rarityBadgeImage;
        [SerializeField] private Text rarityBadgeText;
        [SerializeField] private GameObject mutationBadgeRoot;
        [SerializeField] private Image mutationBadgeImage;
        [SerializeField] private Text mutationBadgeText;
        [SerializeField] private Text sessionStarbitsText;

        private int _sessionStarbits;
        private float _popAnimTimer;
        private bool _isShowing;

        private void OnEnable()
        {
            if (stateMachine != null)
            {
                stateMachine.OnCatchSucceeded += HandleCatchSucceeded;
                stateMachine.OnStateChanged += HandleStateChanged;
            }
        }

        private void OnDisable()
        {
            if (stateMachine != null)
            {
                stateMachine.OnCatchSucceeded -= HandleCatchSucceeded;
                stateMachine.OnStateChanged -= HandleStateChanged;
            }
        }

        private void Start()
        {
            if (popupRoot != null) popupRoot.SetActive(false);
            UpdateStarbitsCounter();
        }

        private void Update()
        {
            if (!_isShowing || cardTransform == null) return;

            _popAnimTimer += Time.deltaTime;
            float t = Mathf.Clamp01(_popAnimTimer / 0.32f);
            // Cozy springy overshoot bounce
            float s = 1f + Mathf.Sin(t * Mathf.PI) * 0.12f * (1f - t) - (1f - t) * (1f - t) * 0.55f;
            cardTransform.localScale = Vector3.one * Mathf.Max(0.45f, s);
        }

        private void HandleStateChanged(FishingState state)
        {
            if (state != FishingState.CatchResult && _isShowing)
            {
                _isShowing = false;
                if (popupRoot != null) popupRoot.SetActive(false);
            }
        }

        private void HandleCatchSucceeded(CaughtStarInstance caught)
        {
            if (caught == null || caught.definition == null) return;

            _sessionStarbits += caught.valueStarbits;
            UpdateStarbitsCounter();

            if (catchIllustrationImage != null)
            {
                catchIllustrationImage.sprite = caught.definition.illustration;
                catchIllustrationImage.preserveAspect = true;
                catchIllustrationImage.color = caught.mutation != MutationType.None
                    ? Color.Lerp(Color.white, MutationRoller.GetBadgeColor(caught.mutation), 0.18f)
                    : Color.white;
            }

            if (catchNameText != null)
            {
                catchNameText.text = caught.definition.displayName;
            }

            if (weightAndValueText != null)
            {
                string perfectTag = caught.wasPerfectCast ? "  •  Perfect Cast!" : string.Empty;
                weightAndValueText.text = $"{caught.weightKg:0.00} kg   •   ★ {caught.valueStarbits} Starbits{perfectTag}";
            }

            if (rarityBadgeText != null)
            {
                rarityBadgeText.text = caught.definition.rarity.ToString().ToUpperInvariant();
            }
            if (rarityBadgeImage != null)
            {
                rarityBadgeImage.color = GetRarityColor(caught.definition.rarity);
            }

            bool hasMutation = caught.mutation != MutationType.None;
            if (mutationBadgeRoot != null)
            {
                mutationBadgeRoot.SetActive(hasMutation);
            }
            if (hasMutation)
            {
                if (mutationBadgeText != null)
                {
                    float mult = MutationRoller.GetValueMultiplier(caught.mutation);
                    mutationBadgeText.text = $"{MutationRoller.GetDisplayName(caught.mutation)} ({mult:0.0}×)";
                }
                if (mutationBadgeImage != null)
                {
                    mutationBadgeImage.color = MutationRoller.GetBadgeColor(caught.mutation);
                }
            }

            _isShowing = true;
            _popAnimTimer = 0f;
            if (popupRoot != null) popupRoot.SetActive(true);
            if (cardTransform != null) cardTransform.localScale = Vector3.one * 0.5f;
        }

        private void UpdateStarbitsCounter()
        {
            if (StarFishing.Core.GameSessionManager.Instance != null) return;
            if (sessionStarbitsText != null)
            {
                sessionStarbitsText.text = $"★ {_sessionStarbits}";
            }
        }

        private static Color GetRarityColor(StarRarity rarity)
        {
            switch (rarity)
            {
                case StarRarity.Uncommon: return new Color(0.32f, 0.82f, 0.72f); // Mint Pill
                case StarRarity.Rare: return new Color(0.65f, 0.55f, 0.98f);     // Lavender Pill
                case StarRarity.Mythic: return new Color(1.00f, 0.43f, 0.71f);   // Berry Pink Pill
                default: return new Color(1.00f, 0.83f, 0.28f);                  // Starbit Gold Pill
            }
        }
    }
}
