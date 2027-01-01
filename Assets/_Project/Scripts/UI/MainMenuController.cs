using StarFishing.Core;
using StarFishing.Data;
using UnityEngine;
using UnityEngine.UI;

namespace StarFishing.UI
{
    /// <summary>
    /// Controls MainMenu.unity: animated twilight sky, drifting clouds, twinkling stars,
    /// shooting stars, Continue/New Journey/Settings/Credits, and Settings/Credits overlays.
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        [Header("Session Fallback")]
        [SerializeField] private ContentDatabaseSO contentDatabase;
        [SerializeField] private Sprite cloudPuffSprite;
        [SerializeField] private string worldSceneName = "World_Beta";

        [Header("Logo & Buttons")]
        [SerializeField] private RectTransform logoRect;
        [SerializeField] private Button continueButton;
        [SerializeField] private Button newJourneyButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button creditsButton;

        [Header("Overlays")]
        [SerializeField] private SettingsPanelUI settingsPanel;
        [SerializeField] private GameObject creditsRoot;
        [SerializeField] private Button creditsCloseButton;

        [Header("Animated Sky Elements")]
        [SerializeField] private RectTransform[] driftingClouds;
        [SerializeField] private float[] cloudSpeeds;
        [SerializeField] private Image[] twinklingStars;
        [SerializeField] private RectTransform shootingStarRect;

        private float _shootingTimer;
        private float _shootingActiveTimer = -1f;
        private Vector2 _shootingStart;
        private Vector2 _shootingEnd;

        private void Awake()
        {
            GameSessionManager.EnsureInstance(contentDatabase);
            CloudWipeTransition.EnsureInstance(cloudPuffSprite);

            if (continueButton != null) continueButton.onClick.AddListener(OnContinueClicked);
            if (newJourneyButton != null) newJourneyButton.onClick.AddListener(OnNewJourneyClicked);
            if (settingsButton != null) settingsButton.onClick.AddListener(OnSettingsClicked);
            if (creditsButton != null) creditsButton.onClick.AddListener(OnCreditsClicked);
            if (creditsCloseButton != null) creditsCloseButton.onClick.AddListener(() => SetCreditsVisible(false));
        }

        private void Start()
        {
            bool hasSave = GameSessionManager.Instance != null && GameSessionManager.Instance.HasExistingSave();
            if (continueButton != null)
            {
                continueButton.gameObject.SetActive(hasSave);
            }

            if (settingsPanel != null)
            {
                settingsPanel.Hide();
            }
            SetCreditsVisible(false);
            _shootingTimer = 2.2f;
        }

        private void Update()
        {
            float t = Time.unscaledTime;

            if (logoRect != null)
            {
                logoRect.anchoredPosition = new Vector2(0f, 220f + Mathf.Sin(t * 1.4f) * 8f);
            }

            if (driftingClouds != null)
            {
                for (int i = 0; i < driftingClouds.Length; i++)
                {
                    RectTransform rt = driftingClouds[i];
                    if (rt == null) continue;
                    float spd = (cloudSpeeds != null && i < cloudSpeeds.Length) ? cloudSpeeds[i] : 18f;
                    Vector2 pos = rt.anchoredPosition;
                    pos.x += spd * Time.unscaledDeltaTime;
                    if (pos.x > 1250f) pos.x = -1250f;
                    rt.anchoredPosition = pos;
                }
            }

            if (twinklingStars != null)
            {
                for (int i = 0; i < twinklingStars.Length; i++)
                {
                    Image star = twinklingStars[i];
                    if (star == null) continue;
                    Color c = star.color;
                    c.a = 0.35f + 0.60f * (0.5f + 0.5f * Mathf.Sin(t * (1.8f + (i % 4) * 0.55f) + i * 1.3f));
                    star.color = c;
                }
            }

            UpdateShootingStar(Time.unscaledDeltaTime);
        }

        private void UpdateShootingStar(float dt)
        {
            if (shootingStarRect == null) return;

            if (_shootingActiveTimer >= 0f)
            {
                _shootingActiveTimer += dt;
                float p = Mathf.Clamp01(_shootingActiveTimer / 0.65f);
                shootingStarRect.anchoredPosition = Vector2.Lerp(_shootingStart, _shootingEnd, p);
                if (p >= 1f)
                {
                    _shootingActiveTimer = -1f;
                    shootingStarRect.gameObject.SetActive(false);
                }
                return;
            }

            _shootingTimer -= dt;
            if (_shootingTimer <= 0f)
            {
                _shootingTimer = Random.Range(3.2f, 6.0f);
                _shootingActiveTimer = 0f;
                _shootingStart = new Vector2(Random.Range(-400f, 700f), Random.Range(260f, 480f));
                _shootingEnd = _shootingStart + new Vector2(-620f, -340f);
                shootingStarRect.anchoredPosition = _shootingStart;
                shootingStarRect.gameObject.SetActive(true);
            }
        }

        private void OnContinueClicked()
        {
            GameSessionManager.Instance?.ContinueJourney();
            CloudWipeTransition.EnsureInstance(cloudPuffSprite).TransitionToScene(worldSceneName);
        }

        private void OnNewJourneyClicked()
        {
            GameSessionManager.Instance?.StartNewJourney();
            CloudWipeTransition.EnsureInstance(cloudPuffSprite).TransitionToScene(worldSceneName);
        }

        private void OnSettingsClicked()
        {
            SetCreditsVisible(false);
            settingsPanel?.Show(null);
        }

        private void OnCreditsClicked()
        {
            settingsPanel?.Hide();
            SetCreditsVisible(true);
        }

        private void SetCreditsVisible(bool visible)
        {
            if (creditsRoot != null) creditsRoot.SetActive(visible);
        }
    }
}
