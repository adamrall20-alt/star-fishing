using System;
using StarFishing.Core;
using UnityEngine;
using UnityEngine.UI;

namespace StarFishing.UI
{
    /// <summary>
    /// Reusable Settings panel for both MainMenu and World_Beta Pause screen.
    /// </summary>
    public class SettingsPanelUI : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private Slider masterSlider;
        [SerializeField] private Text masterValueText;
        [SerializeField] private Slider musicSlider;
        [SerializeField] private Text musicValueText;
        [SerializeField] private Slider sfxSlider;
        [SerializeField] private Text sfxValueText;
        [SerializeField] private Toggle fullscreenToggle;
        [SerializeField] private Toggle bloomToggle;
        [SerializeField] private Toggle screenShakeToggle;
        [SerializeField] private Button closeButton;

        private Action _onCloseCallback;
        private bool _suppressCallbacks;

        private void Awake()
        {
            if (masterSlider != null) masterSlider.onValueChanged.AddListener(_ => OnControlChanged());
            if (musicSlider != null) musicSlider.onValueChanged.AddListener(_ => OnControlChanged());
            if (sfxSlider != null) sfxSlider.onValueChanged.AddListener(_ => OnControlChanged());
            if (fullscreenToggle != null) fullscreenToggle.onValueChanged.AddListener(_ => OnControlChanged());
            if (bloomToggle != null) bloomToggle.onValueChanged.AddListener(_ => OnControlChanged());
            if (screenShakeToggle != null) screenShakeToggle.onValueChanged.AddListener(_ => OnControlChanged());
            if (closeButton != null) closeButton.onClick.AddListener(HandleCloseClicked);
        }

        public void Show(Action onClose)
        {
            _onCloseCallback = onClose;
            LoadFromSession();
            if (root != null) root.SetActive(true);
        }

        public void Hide()
        {
            if (root != null) root.SetActive(false);
        }

        private void LoadFromSession()
        {
            AudioSettingsSaveData s = GameSessionManager.Instance != null
                ? GameSessionManager.Instance.Settings
                : new AudioSettingsSaveData();

            _suppressCallbacks = true;
            if (masterSlider != null) masterSlider.value = s.masterVolume;
            if (musicSlider != null) musicSlider.value = s.musicVolume;
            if (sfxSlider != null) sfxSlider.value = s.sfxVolume;
            if (fullscreenToggle != null) fullscreenToggle.isOn = s.fullscreenEnabled;
            if (bloomToggle != null) bloomToggle.isOn = s.bloomEnabled;
            if (screenShakeToggle != null) screenShakeToggle.isOn = s.screenShakeEnabled;
            _suppressCallbacks = false;

            RefreshLabels(s);
        }

        private void OnControlChanged()
        {
            if (_suppressCallbacks) return;

            var next = new AudioSettingsSaveData
            {
                masterVolume = masterSlider != null ? masterSlider.value : 1f,
                musicVolume = musicSlider != null ? musicSlider.value : 0.8f,
                sfxVolume = sfxSlider != null ? sfxSlider.value : 0.9f,
                fullscreenEnabled = fullscreenToggle == null || fullscreenToggle.isOn,
                bloomEnabled = bloomToggle == null || bloomToggle.isOn,
                screenShakeEnabled = screenShakeToggle == null || screenShakeToggle.isOn
            };

            RefreshLabels(next);
            GameSessionManager.Instance?.ApplySettings(next);
        }

        private void RefreshLabels(AudioSettingsSaveData s)
        {
            if (masterValueText != null) masterValueText.text = $"{Mathf.RoundToInt(s.masterVolume * 100f)}%";
            if (musicValueText != null) musicValueText.text = $"{Mathf.RoundToInt(s.musicVolume * 100f)}%";
            if (sfxValueText != null) sfxValueText.text = $"{Mathf.RoundToInt(s.sfxVolume * 100f)}%";
        }

        private void HandleCloseClicked()
        {
            GameSessionManager.Instance?.SaveNow();
            Hide();
            _onCloseCallback?.Invoke();
        }
    }
}
