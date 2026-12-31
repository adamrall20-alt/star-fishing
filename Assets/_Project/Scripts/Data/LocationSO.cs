using System.Collections.Generic;
using UnityEngine;

namespace StarFishing.Data
{
    [CreateAssetMenu(fileName = "SO_Location_", menuName = "Star Fishing/Data/Location")]
    public class LocationSO : ScriptableObject
    {
        [Header("Identity")]
        public string id;
        public LocationId locationId = LocationId.StarlightPier;
        public string displayName;
        [TextArea(2, 4)]
        public string description;

        [Header("Progression")]
        public bool unlockedByDefault;
        public string requiredQuestId;

        [Header("Fishing Content")]
        public List<StarCatchSO> catchPool = new List<StarCatchSO>();
        public string[] fishingSpotNames;
    }
}
