using StarFishing.Fishing;
using UnityEngine;

namespace StarFishing.Data
{
    [CreateAssetMenu(fileName = "SO_Catch_", menuName = "Star Fishing/Data/Star Catch")]
    public class StarCatchSO : ScriptableObject
    {
        [Header("Identity")]
        public string id;
        public string displayName;
        public LocationId location = LocationId.StarlightPier;

        [Header("Fishing Stats")]
        public StarRarity rarity = StarRarity.Common;
        public FishAIPattern aiPattern = FishAIPattern.LazyDrifter;
        public float minWeightKg = 0.2f;
        public float maxWeightKg = 1.5f;
        public int baseValueStarbits = 25;
        public float spawnWeight = 10f;
        [Range(0.2f, 2.0f)]
        public float difficulty = 1.0f;

        [Header("Weather Affinity")]
        public WeatherType preferredWeather = WeatherType.CottonCandyTwilight;
        public bool hasPreferredWeather;
        public bool requiresPreferredWeather;

        [Header("Presentation")]
        [TextArea(2, 4)]
        public string flavorText;
        public Sprite illustration;

        public CatchDefinition ToCatchDefinition()
        {
            return new CatchDefinition
            {
                id = id,
                displayName = displayName,
                rarity = rarity,
                aiPattern = aiPattern,
                minWeightKg = minWeightKg,
                maxWeightKg = maxWeightKg,
                baseValueStarbits = baseValueStarbits,
                spawnWeight = spawnWeight,
                difficulty = difficulty,
                illustration = illustration
            };
        }
    }
}
