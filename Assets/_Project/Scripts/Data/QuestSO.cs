using StarFishing.Fishing;
using UnityEngine;

namespace StarFishing.Data
{
    [CreateAssetMenu(fileName = "SO_Quest_", menuName = "Star Fishing/Data/Quest")]
    public class QuestSO : ScriptableObject
    {
        [Header("Identity")]
        public string id;
        public int questNumber = 1;
        public string title;
        public QuestNpcId giverNpc = QuestNpcId.Pip;
        [TextArea(2, 4)]
        public string description;
        public string prerequisiteQuestId;

        [Header("Objective")]
        public QuestObjectiveType objectiveType = QuestObjectiveType.CatchAnyCount;
        public int targetCount = 1;
        public MutationType requiredMutation = MutationType.None;
        public WeatherType requiredWeather = WeatherType.CottonCandyTwilight;
        public LocationId requiredLocation = LocationId.StarlightPier;
        public bool filterByLocation;
        public StarRarity requiredRarity = StarRarity.Common;
        public bool filterByRarity;

        [Header("Rewards & Unlocks")]
        public int rewardStarbits = 100;
        public string unlocksLocationId;
        public string unlocksRodId;
    }
}
