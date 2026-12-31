using System;
using System.Collections.Generic;
using UnityEngine;

namespace StarFishing.Data
{
    [CreateAssetMenu(fileName = "SO_ContentDatabase", menuName = "Star Fishing/Data/Content Database")]
    public class ContentDatabaseSO : ScriptableObject
    {
        public List<StarCatchSO> catches = new List<StarCatchSO>();
        public List<RodSO> rods = new List<RodSO>();
        public List<BaitSO> baits = new List<BaitSO>();
        public List<WeatherSO> weathers = new List<WeatherSO>();
        public List<LocationSO> locations = new List<LocationSO>();
        public List<QuestSO> quests = new List<QuestSO>();

        public StarCatchSO GetCatch(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            for (int i = 0; i < catches.Count; i++)
            {
                if (catches[i] != null && string.Equals(catches[i].id, id, StringComparison.Ordinal))
                    return catches[i];
            }
            return null;
        }

        public RodSO GetRod(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            for (int i = 0; i < rods.Count; i++)
            {
                if (rods[i] != null && string.Equals(rods[i].id, id, StringComparison.Ordinal))
                    return rods[i];
            }
            return null;
        }

        public BaitSO GetBait(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            for (int i = 0; i < baits.Count; i++)
            {
                if (baits[i] != null && string.Equals(baits[i].id, id, StringComparison.Ordinal))
                    return baits[i];
            }
            return null;
        }

        public WeatherSO GetWeather(WeatherType type)
        {
            for (int i = 0; i < weathers.Count; i++)
            {
                if (weathers[i] != null && weathers[i].weatherType == type)
                    return weathers[i];
            }
            return null;
        }

        public LocationSO GetLocation(LocationId id)
        {
            for (int i = 0; i < locations.Count; i++)
            {
                if (locations[i] != null && locations[i].locationId == id)
                    return locations[i];
            }
            return null;
        }

        public LocationSO GetLocation(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            for (int i = 0; i < locations.Count; i++)
            {
                if (locations[i] != null && string.Equals(locations[i].id, id, StringComparison.Ordinal))
                    return locations[i];
            }
            return null;
        }

        public QuestSO GetQuest(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            for (int i = 0; i < quests.Count; i++)
            {
                if (quests[i] != null && string.Equals(quests[i].id, id, StringComparison.Ordinal))
                    return quests[i];
            }
            return null;
        }

        public List<StarCatchSO> GetCatchesForLocation(LocationId locationId)
        {
            var result = new List<StarCatchSO>();
            for (int i = 0; i < catches.Count; i++)
            {
                if (catches[i] != null && catches[i].location == locationId)
                    result.Add(catches[i]);
            }
            return result;
        }
    }
}
