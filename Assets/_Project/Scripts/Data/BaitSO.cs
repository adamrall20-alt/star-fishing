using StarFishing.Fishing;
using UnityEngine;

namespace StarFishing.Data
{
    [CreateAssetMenu(fileName = "SO_Bait_", menuName = "Star Fishing/Data/Bait")]
    public class BaitSO : ScriptableObject
    {
        [Header("Identity")]
        public string id;
        public string displayName;
        [TextArea(2, 4)]
        public string description;

        [Header("Economy")]
        public int priceStarbits = 25;
        public int packQuantity = 5;

        [Header("Modifiers")]
        public float biteTimeMultiplier = 1.0f;
        public float luckBonus;
        public float mutationChanceBonus;
        public float weightBonus;
        public StarRarity preferredRarity = StarRarity.Common;
        public float preferredRarityMultiplier = 1.0f;

        [Header("Visuals")]
        public Sprite icon;
    }
}
