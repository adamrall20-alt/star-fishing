using NUnit.Framework;
using StarFishing.Core;
using StarFishing.Data;
using StarFishing.UI;

namespace StarFishing.Tests
{
    public class M4UISystemTests
    {
        [Test]
        public void UIPanelRouter_ToggleAndEscape_BehavesDeterministically()
        {
            var router = new UIPanelRouter();
            Assert.AreEqual(MenuPanelType.None, router.ActivePanel);
            Assert.IsFalse(router.IsGameplayInputLocked);

            router.TogglePanel(MenuPanelType.Inventory);
            Assert.AreEqual(MenuPanelType.Inventory, router.ActivePanel);
            Assert.IsTrue(router.IsGameplayInputLocked);
            Assert.IsFalse(router.IsPaused);

            router.TogglePanel(MenuPanelType.Inventory);
            Assert.AreEqual(MenuPanelType.None, router.ActivePanel);

            router.HandleEscape();
            Assert.AreEqual(MenuPanelType.Pause, router.ActivePanel);
            Assert.IsTrue(router.IsPaused);

            router.OpenPanel(MenuPanelType.Settings);
            Assert.AreEqual(MenuPanelType.Settings, router.ActivePanel);
            Assert.IsTrue(router.IsPaused);

            router.HandleEscape();
            Assert.AreEqual(MenuPanelType.Pause, router.ActivePanel);

            router.HandleEscape();
            Assert.AreEqual(MenuPanelType.None, router.ActivePanel);
        }

        [Test]
        public void OnboardingController_AdvancesAndSkipsCleanly()
        {
            var onboarding = new OnboardingController();
            Assert.IsTrue(onboarding.IsVisible);
            Assert.AreEqual(0, onboarding.CurrentStep);

            onboarding.NextStep();
            Assert.AreEqual(1, onboarding.CurrentStep);
            Assert.IsTrue(onboarding.IsVisible);

            onboarding.NextStep();
            Assert.AreEqual(2, onboarding.CurrentStep);
            Assert.IsTrue(onboarding.IsVisible);

            onboarding.NextStep();
            Assert.IsTrue(onboarding.IsCompleted);
            Assert.IsFalse(onboarding.IsVisible);

            onboarding.Restore(1, false);
            Assert.IsTrue(onboarding.IsVisible);
            Assert.AreEqual(1, onboarding.CurrentStep);

            onboarding.Skip();
            Assert.IsTrue(onboarding.IsCompleted);
            Assert.IsFalse(onboarding.IsVisible);
        }

        [Test]
        public void WeatherClockModel_CyclesThroughAllFourWeathers()
        {
            var clock = new WeatherClockModel(300f);
            Assert.AreEqual(WeatherType.CottonCandyTwilight, clock.CurrentWeather);
            Assert.AreEqual(1f, clock.NormalizedRemaining01, 0.001f);

            clock.Advance(150f);
            Assert.AreEqual(0.5f, clock.NormalizedRemaining01, 0.001f);

            clock.Advance(150f);
            Assert.AreEqual(WeatherType.NeonAurora, clock.CurrentWeather);

            clock.Advance(300f);
            Assert.AreEqual(WeatherType.MagentaMeteorShower, clock.CurrentWeather);

            clock.Advance(300f);
            Assert.AreEqual(WeatherType.VelvetEclipse, clock.CurrentWeather);

            clock.Advance(300f);
            Assert.AreEqual(WeatherType.CottonCandyTwilight, clock.CurrentWeather);
        }

        [Test]
        public void ToastQueueModel_QueuesAndExpiresMessages()
        {
            var queue = new ToastQueueModel();
            Assert.IsFalse(queue.HasActiveToast);

            queue.Enqueue("Out of bait!", 2.0f);
            queue.Enqueue("Bag full!", 1.5f);
            Assert.IsTrue(queue.HasActiveToast);
            Assert.AreEqual("Out of bait!", queue.ActiveMessage);

            queue.Tick(2.1f);
            Assert.IsTrue(queue.HasActiveToast);
            Assert.AreEqual("Bag full!", queue.ActiveMessage);

            queue.Tick(1.6f);
            Assert.IsFalse(queue.HasActiveToast);
        }

        [Test]
        public void GameSettingsUtility_ClampsAndMultipliesVolumes()
        {
            Assert.AreEqual(0f, GameSettingsUtility.Clamp01(-0.5f), 0.0001f);
            Assert.AreEqual(1f, GameSettingsUtility.Clamp01(1.8f), 0.0001f);
            Assert.AreEqual(0.4f, GameSettingsUtility.ComputeEffectiveVolume(0.5f, 0.8f), 0.0001f);
        }

        [Test]
        public void SaveSystem_RoundTripsM4SettingsAndOnboardingFields()
        {
            var storage = new InMemorySaveStorage();
            var saveSystem = new SaveSystem(storage, "m4_test_save");

            SaveData data = SaveData.CreateDefault();
            data.settings.fullscreenEnabled = false;
            data.settings.bloomEnabled = false;
            data.onboardingStep = 2;
            data.onboardingCompleted = true;

            SaveResult res = saveSystem.SaveNow(data);
            Assert.IsTrue(res.success);

            LoadResult loaded = saveSystem.Load();
            Assert.IsTrue(loaded.success);
            Assert.IsFalse(loaded.data.settings.fullscreenEnabled);
            Assert.IsFalse(loaded.data.settings.bloomEnabled);
            Assert.AreEqual(2, loaded.data.onboardingStep);
            Assert.IsTrue(loaded.data.onboardingCompleted);
        }
    }
}
