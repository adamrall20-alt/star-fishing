using System;
using System.Collections.Generic;
using StarFishing.Core;
using StarFishing.Data;

namespace StarFishing.UI
{
    public enum MenuPanelType
    {
        None = 0,
        Inventory = 1,
        Atlas = 2,
        Quests = 3,
        Map = 4,
        Pause = 5,
        Settings = 6,
        Controls = 7,
        Credits = 8
    }

    public class UIPanelRouter
    {
        public MenuPanelType ActivePanel { get; private set; } = MenuPanelType.None;
        private MenuPanelType _returnPanel = MenuPanelType.None;

        public bool IsAnyPanelOpen => ActivePanel != MenuPanelType.None;

        public bool IsPaused => ActivePanel == MenuPanelType.Pause
                             || ActivePanel == MenuPanelType.Settings
                             || ActivePanel == MenuPanelType.Controls;

        public bool IsGameplayInputLocked => ActivePanel != MenuPanelType.None;

        public event Action<MenuPanelType, MenuPanelType> OnPanelChanged;

        public void OpenPanel(MenuPanelType panel)
        {
            if (ActivePanel == panel) return;

            MenuPanelType prev = ActivePanel;
            if (panel == MenuPanelType.Settings || panel == MenuPanelType.Controls)
            {
                _returnPanel = prev == MenuPanelType.Pause ? MenuPanelType.Pause : MenuPanelType.None;
            }
            else if (panel == MenuPanelType.None)
            {
                _returnPanel = MenuPanelType.None;
            }

            ActivePanel = panel;
            OnPanelChanged?.Invoke(prev, ActivePanel);
        }

        public void TogglePanel(MenuPanelType panel)
        {
            if (panel == MenuPanelType.None)
            {
                CloseAll();
                return;
            }

            if (ActivePanel == panel)
            {
                CloseAll();
            }
            else
            {
                OpenPanel(panel);
            }
        }

        public void CloseAll()
        {
            _returnPanel = MenuPanelType.None;
            if (ActivePanel == MenuPanelType.None) return;

            MenuPanelType prev = ActivePanel;
            ActivePanel = MenuPanelType.None;
            OnPanelChanged?.Invoke(prev, ActivePanel);
        }

        public void HandleEscape()
        {
            if (ActivePanel == MenuPanelType.None)
            {
                OpenPanel(MenuPanelType.Pause);
                return;
            }

            if ((ActivePanel == MenuPanelType.Settings || ActivePanel == MenuPanelType.Controls)
                && _returnPanel == MenuPanelType.Pause)
            {
                OpenPanel(MenuPanelType.Pause);
                return;
            }

            CloseAll();
        }
    }

    public class OnboardingController
    {
        public const int TotalSteps = 3;

        public int CurrentStep { get; private set; }
        public bool IsCompleted { get; private set; }
        public bool IsVisible => !IsCompleted && CurrentStep >= 0 && CurrentStep < TotalSteps;

        public event Action OnChanged;

        public void NextStep()
        {
            if (IsCompleted) return;
            CurrentStep++;
            if (CurrentStep >= TotalSteps)
            {
                CurrentStep = TotalSteps - 1;
                IsCompleted = true;
            }
            OnChanged?.Invoke();
        }

        public void Skip()
        {
            if (IsCompleted) return;
            IsCompleted = true;
            OnChanged?.Invoke();
        }

        public void Restore(int step, bool completed)
        {
            IsCompleted = completed;
            CurrentStep = Math.Max(0, Math.Min(TotalSteps - 1, step));
            OnChanged?.Invoke();
        }

        public static (string title, string body) GetStepContent(int step)
        {
            switch (step)
            {
                case 0:
                    return ("Explore Starlight Pier",
                        "Use WASD / Arrow Keys to walk around Starlight Pier and press [Q/E] to rotate the camera.");
                case 1:
                    return ("Cast Your Starline",
                        "Walk up to the pier edge or pond shoreline, then hold [Space / Left-Click] to cast and reel in a Star-Catch!");
                default:
                    return ("Pocket & Star Atlas",
                        "Press [Tab] to open your Pocket, [B] for the Star Atlas, and [F] to read signs or visit Pip & Momo's shops!");
            }
        }
    }

    public class WeatherClockModel
    {
        private static readonly WeatherType[] CycleOrder =
        {
            WeatherType.CottonCandyTwilight,
            WeatherType.NeonAurora,
            WeatherType.MagentaMeteorShower,
            WeatherType.VelvetEclipse
        };

        private readonly float _cycleDurationSeconds;
        private int _index;

        public WeatherType CurrentWeather => CycleOrder[_index];
        public float ElapsedSeconds { get; private set; }
        public float CycleDurationSeconds => _cycleDurationSeconds;
        public float RemainingSeconds => Math.Max(0f, _cycleDurationSeconds - ElapsedSeconds);
        public float NormalizedRemaining01 => _cycleDurationSeconds > 0f
            ? Math.Max(0f, Math.Min(1f, RemainingSeconds / _cycleDurationSeconds))
            : 0f;

        public event Action<WeatherType> OnWeatherChanged;

        public WeatherClockModel(float cycleDurationSeconds = GameConstants.WeatherCycleDurationSeconds)
        {
            _cycleDurationSeconds = cycleDurationSeconds > 0f ? cycleDurationSeconds : GameConstants.WeatherCycleDurationSeconds;
        }

        public void Advance(float deltaTime)
        {
            if (deltaTime <= 0f) return;
            ElapsedSeconds += deltaTime;
            while (ElapsedSeconds >= _cycleDurationSeconds)
            {
                ElapsedSeconds -= _cycleDurationSeconds;
                _index = (_index + 1) % CycleOrder.Length;
                OnWeatherChanged?.Invoke(CurrentWeather);
            }
        }

        public void SetWeather(WeatherType weather, float elapsed = 0f)
        {
            for (int i = 0; i < CycleOrder.Length; i++)
            {
                if (CycleOrder[i] == weather)
                {
                    _index = i;
                    ElapsedSeconds = Math.Max(0f, Math.Min(_cycleDurationSeconds - 0.01f, elapsed));
                    OnWeatherChanged?.Invoke(CurrentWeather);
                    return;
                }
            }
        }
    }

    public class ToastQueueModel
    {
        private readonly Queue<(string message, float duration)> _queue = new Queue<(string, float)>();

        public string ActiveMessage { get; private set; } = string.Empty;
        public float RemainingSeconds { get; private set; }
        public bool HasActiveToast => RemainingSeconds > 0f && !string.IsNullOrEmpty(ActiveMessage);

        public void Enqueue(string message, float durationSeconds = 2.4f)
        {
            if (string.IsNullOrEmpty(message) || durationSeconds <= 0f) return;
            if (!HasActiveToast)
            {
                ActiveMessage = message;
                RemainingSeconds = durationSeconds;
            }
            else
            {
                _queue.Enqueue((message, durationSeconds));
            }
        }

        public void Tick(float deltaTime)
        {
            if (deltaTime <= 0f || !HasActiveToast) return;

            RemainingSeconds -= deltaTime;
            if (RemainingSeconds <= 0f)
            {
                if (_queue.Count > 0)
                {
                    (string msg, float dur) = _queue.Dequeue();
                    ActiveMessage = msg;
                    RemainingSeconds = dur;
                }
                else
                {
                    ActiveMessage = string.Empty;
                    RemainingSeconds = 0f;
                }
            }
        }
    }

    public static class GameSettingsUtility
    {
        public static float Clamp01(float value) => value < 0f ? 0f : (value > 1f ? 1f : value);

        public static float ComputeEffectiveVolume(float master, float channel)
        {
            return Clamp01(master) * Clamp01(channel);
        }
    }
}
