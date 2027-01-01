using System;
using System.Collections.Generic;
using StarFishing.Progression;

namespace StarFishing.Core
{
    [Serializable]
    public class AudioSettingsSaveData
    {
        public float masterVolume = 1f;
        public float musicVolume = 0.8f;
        public float sfxVolume = 0.9f;
        public bool bloomEnabled = true;
        public bool screenShakeEnabled = true;
        public bool fullscreenEnabled = true;
    }

    [Serializable]
    public class SaveData
    {
        public const int CurrentSchemaVersion = 1;

        public int schemaVersion = CurrentSchemaVersion;
        public long savedAtUnixSeconds;
        public string currentLocationId = "starlight_pier";
        public List<string> unlockedLocationIds = new List<string>();
        public List<string> completedQuestIds = new List<string>();
        public InventorySaveData inventory = new InventorySaveData();
        public AtlasSaveData atlas = new AtlasSaveData();
        public AudioSettingsSaveData settings = new AudioSettingsSaveData();
        public int onboardingStep = 0;
        public bool onboardingCompleted = false;

        public static SaveData CreateDefault()
        {
            return new SaveData
            {
                schemaVersion = CurrentSchemaVersion,
                savedAtUnixSeconds = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                currentLocationId = "starlight_pier",
                unlockedLocationIds = new List<string> { "starlight_pier", "cotton_candy_cliffs" },
                completedQuestIds = new List<string>(),
                inventory = new InventorySaveData
                {
                    starbits = 0,
                    equippedRodId = "driftwood_lantern",
                    equippedBaitId = string.Empty,
                    ownedRodIds = new List<string> { "driftwood_lantern" }
                },
                atlas = new AtlasSaveData(),
                settings = new AudioSettingsSaveData()
            };
        }
    }
}
