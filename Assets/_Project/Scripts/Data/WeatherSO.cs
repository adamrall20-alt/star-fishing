using StarFishing.Fishing;
using UnityEngine;

namespace StarFishing.Data
{
    [CreateAssetMenu(fileName = "SO_Weather_", menuName = "Star Fishing/Data/Weather")]
    public class WeatherSO : ScriptableObject
    {
        [Header("Identity")]
        public string id;
        public WeatherType weatherType = WeatherType.CottonCandyTwilight;
        public string displayName;
        [TextArea(1, 2)]
        public string bonusSummary;
        [TextArea(2, 4)]
        public string description;

        [Header("Cycle & Gameplay Multipliers")]
        public float durationSeconds = 300f;
        public float rareAndMythicMultiplier = 1f;
        public float commonAndUncommonMultiplier = 1f;
        public MutationType boostedMutation = MutationType.None;
        public float mutationWeightMultiplier = 1f;

        [Header("Sky & Lighting Palette")]
        public Color zenithColor = new Color(0.24f, 0.14f, 0.45f, 1f);
        public Color horizonColor = new Color(1.0f, 0.48f, 0.72f, 1f);
        public Color cloudTint = new Color(1.0f, 0.84f, 0.89f, 1f);
        public Color ambientLightColor = new Color(0.86f, 0.72f, 0.96f, 1f);
        public Sprite icon;
    }
}
