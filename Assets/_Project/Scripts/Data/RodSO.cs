using UnityEngine;

namespace StarFishing.Data
{
    [CreateAssetMenu(fileName = "SO_Rod_", menuName = "Star Fishing/Data/Rod")]
    public class RodSO : ScriptableObject
    {
        [Header("Identity")]
        public string id;
        public string displayName;
        [TextArea(2, 4)]
        public string description;

        [Header("Economy & Unlock")]
        public int priceStarbits;
        public bool unlockedByDefault;
        public string requiredQuestId;

        [Header("Stats")]
        public float lanternZoneWidthBonus;
        public float controlSmoothing;
        public float luckBonus;
        public float mutationChanceBonus;
        public float dashResistance;

        [Header("Visuals")]
        public Color lineGlowColor = new Color(1.0f, 0.83f, 0.28f, 1.0f);
        public Sprite icon;
    }
}
