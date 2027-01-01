using StarFishing.Core;
using UnityEngine;
using UnityEngine.UI;

namespace StarFishing.UI
{
    /// <summary>
    /// 3-step cozy first-time onboarding tutorial card (Move -> Cast -> Pocket & Atlas).
    /// </summary>
    public class OnboardingCardUI : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private Text stepBadgeText;
        [SerializeField] private Text titleText;
        [SerializeField] private Text bodyText;
        [SerializeField] private Button nextButton;
        [SerializeField] private Text nextButtonText;
        [SerializeField] private Button skipButton;

        private OnboardingController _controller;

        private void Awake()
        {
            if (nextButton != null) nextButton.onClick.AddListener(OnNextClicked);
            if (skipButton != null) skipButton.onClick.AddListener(OnSkipClicked);
        }

        public void Bind(OnboardingController controller)
        {
            if (_controller != null) _controller.OnChanged -= Refresh;
            _controller = controller;
            if (_controller != null) _controller.OnChanged += Refresh;
            Refresh();
        }

        private void OnDestroy()
        {
            if (_controller != null) _controller.OnChanged -= Refresh;
        }

        public void Refresh()
        {
            if (_controller == null || !_controller.IsVisible)
            {
                if (root != null) root.SetActive(false);
                return;
            }

            if (root != null) root.SetActive(true);
            int step = _controller.CurrentStep;
            (string title, string body) = OnboardingController.GetStepContent(step);

            if (stepBadgeText != null) stepBadgeText.text = $"GUIDE  {step + 1} / {OnboardingController.TotalSteps}";
            if (titleText != null) titleText.text = title;
            if (bodyText != null) bodyText.text = body;
            if (nextButtonText != null)
            {
                nextButtonText.text = step >= OnboardingController.TotalSteps - 1 ? "Got it!" : "Next";
            }
        }

        private void OnNextClicked()
        {
            _controller?.NextStep();
            GameSessionManager.Instance?.SaveNow();
        }

        private void OnSkipClicked()
        {
            _controller?.Skip();
            GameSessionManager.Instance?.SaveNow();
        }
    }
}
