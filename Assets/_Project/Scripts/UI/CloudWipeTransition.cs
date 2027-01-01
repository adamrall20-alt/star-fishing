using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace StarFishing.UI
{
    /// <summary>
    /// Puffy pastel Cloud-Wipe overlay for smooth scene and area transitions.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
    public partial class CloudWipeTransition : MonoBehaviour
    {
        public static CloudWipeTransition Instance { get; private set; }

        [SerializeField] private Sprite cloudPuffSprite;

        private Canvas _canvas;
        private CanvasGroup _backdropGroup;
        private RectTransform _leftCloud;
        private RectTransform _rightCloud;
        private bool _isTransitioning;

        public static CloudWipeTransition EnsureInstance(Sprite puffSprite = null)
        {
            if (Instance != null)
            {
                if (Instance.cloudPuffSprite == null && puffSprite != null)
                {
                    Instance.SetCloudSprite(puffSprite);
                }
                return Instance;
            }

            var go = new GameObject("CloudWipeTransition");
            var wipe = go.AddComponent<CloudWipeTransition>();
            if (puffSprite != null) wipe.SetCloudSprite(puffSprite);
            return wipe;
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
            BuildOverlayIfNeeded();
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public void SetCloudSprite(Sprite sprite)
        {
            cloudPuffSprite = sprite;
            if (_leftCloud != null)
            {
                Image img = _leftCloud.GetComponent<Image>();
                if (img != null) img.sprite = sprite;
            }
            if (_rightCloud != null)
            {
                Image img = _rightCloud.GetComponent<Image>();
                if (img != null) img.sprite = sprite;
            }
        }

        public void TransitionToScene(string sceneName)
        {
            if (_isTransitioning || string.IsNullOrEmpty(sceneName)) return;
            StartCoroutine(SceneWipeRoutine(sceneName));
        }

        public void PlayAreaWipe(Action onMidpoint)
        {
            if (_isTransitioning) return;
            StartCoroutine(AreaWipeRoutine(onMidpoint));
        }

        private IEnumerator SceneWipeRoutine(string sceneName)
        {
            _isTransitioning = true;
            _canvas.gameObject.SetActive(true);

            yield return AnimateClouds(0f, 1f, 0.36f);
            Time.timeScale = 1f;

            AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
            while (op != null && !op.isDone)
            {
                yield return null;
            }

            yield return AnimateClouds(1f, 0f, 0.42f);
            _canvas.gameObject.SetActive(false);
            _isTransitioning = false;
        }

        private IEnumerator AreaWipeRoutine(Action onMidpoint)
        {
            _isTransitioning = true;
            _canvas.gameObject.SetActive(true);

            yield return AnimateClouds(0f, 1f, 0.32f);
            onMidpoint?.Invoke();
            yield return AnimateClouds(1f, 0f, 0.36f);

            _canvas.gameObject.SetActive(false);
            _isTransitioning = false;
        }

        private IEnumerator AnimateClouds(float from, float to, float duration)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float eased = t * t * (3f - 2f * t);
                float k = Mathf.Lerp(from, to, eased);

                _backdropGroup.alpha = k;
                _leftCloud.anchoredPosition = new Vector2(Mathf.Lerp(-1200f, -180f, k), 0f);
                _rightCloud.anchoredPosition = new Vector2(Mathf.Lerp(1200f, 180f, k), 0f);
                yield return null;
            }
        }

        private void BuildOverlayIfNeeded()
        {
            if (_canvas != null) return;

            var canvasGo = new GameObject("CloudWipeCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            canvasGo.transform.SetParent(transform, false);
            _canvas = canvasGo.GetComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _canvas.sortingOrder = 500;

            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            var bgGo = new GameObject("TwilightBackdrop", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            bgGo.transform.SetParent(canvasGo.transform, false);
            var bgRt = bgGo.GetComponent<RectTransform>();
            bgRt.anchorMin = Vector2.zero;
            bgRt.anchorMax = Vector2.one;
            bgRt.offsetMin = Vector2.zero;
            bgRt.offsetMax = Vector2.zero;
            bgGo.GetComponent<Image>().color = new Color(0.17f, 0.20f, 0.40f, 0.96f);
            _backdropGroup = bgGo.GetComponent<CanvasGroup>();
            _backdropGroup.blocksRaycasts = true;

            _leftCloud = CreateCloudSide("LeftCloud", canvasGo.transform, new Color(1.00f, 0.75f, 0.83f, 1f), new Vector2(-1200f, 0f));
            _rightCloud = CreateCloudSide("RightCloud", canvasGo.transform, new Color(0.72f, 0.57f, 1.00f, 1f), new Vector2(1200f, 0f));

            _canvas.gameObject.SetActive(false);
        }

        private RectTransform CreateCloudSide(string name, Transform parent, Color tint, Vector2 startPos)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(1400f, 960f);
            rt.anchoredPosition = startPos;
            var img = go.GetComponent<Image>();
            img.sprite = cloudPuffSprite;
            img.color = tint;
            img.raycastTarget = false;
            return rt;
        }
    }
}
