using StarFishing.Core;
using UnityEngine;
using UnityEngine.UI;

namespace StarFishing.UI
{
    /// <summary>
    /// Pause Screen (Esc): Resume, Settings, Controls, Save Now, Title Screen.
    /// </summary>
    public class PauseMenuUI : MonoBehaviour
    {
        [SerializeField] private GameObject pauseRoot;
        [SerializeField] private GameObject controlsRoot;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button controlsButton;
        [SerializeField] private Button controlsBackButton;
        [SerializeField] private Button saveNowButton;
        [SerializeField] private Button titleScreenButton;
        [SerializeField] private SettingsPanelUI settingsPanel;
        [SerializeField] private string mainMenuSceneName = "MainMenu";

        private UIPanelRouter _router;

        public void Bind(UIPanelRouter router)
        {
            _router = router;
        }

        private void Awake()
        {
            if (resumeButton != null) resumeButton.onClick.AddListener(() => _router?.CloseAll());
            if (settingsButton != null) settingsButton.onClick.AddListener(() => _router?.OpenPanel(MenuPanelType.Settings));
            if (controlsButton != null) controlsButton.onClick.AddListener(() => _router?.OpenPanel(MenuPanelType.Controls));
            if (controlsBackButton != null) controlsBackButton.onClick.AddListener(() => _router?.OpenPanel(MenuPanelType.Pause));
            if (saveNowButton != null) saveNowButton.onClick.AddListener(OnSaveNowClicked);
            if (titleScreenButton != null) titleScreenButton.onClick.AddListener(OnTitleScreenClicked);
        }

        public void SetPanelState(MenuPanelType activePanel)
        {
            if (pauseRoot != null) pauseRoot.SetActive(activePanel == MenuPanelType.Pause);
            if (controlsRoot != null) controlsRoot.SetActive(activePanel == MenuPanelType.Controls);

            if (settingsPanel != null)
            {
                if (activePanel == MenuPanelType.Settings)
                {
                    settingsPanel.Show(() => _router?.OpenPanel(MenuPanelType.Pause));
                }
                else
                {
                    settingsPanel.Hide();
                }
            }
        }

        private void OnSaveNowClicked()
        {
            GameSessionManager.Instance?.SaveNow();
        }

        private void OnTitleScreenClicked()
        {
            GameSessionManager.Instance?.SaveNow();
            _router?.CloseAll();
            CloudWipeTransition.EnsureInstance().TransitionToScene(mainMenuSceneName);
        }
    }
}
