using System;
using System.Collections.Generic;
using StarFishing.Fishing;

namespace StarFishing.Progression
{
    [Serializable]
    public class InventoryCatchItem
    {
        public string instanceId;
        public string catchId;
        public string displayName;
        public StarRarity rarity;
        public float weightKg;
        public MutationType mutation;
        public int valueStarbits;
        public bool isFavorite;
        public long caughtAtUnixSeconds;
    }

    [Serializable]
    public class BaitStack
    {
        public string baitId;
        public int quantity;
    }

    [Serializable]
    public class InventorySaveData
    {
        public int starbits;
        public string equippedRodId;
        public string equippedBaitId;
        public List<string> ownedRodIds = new List<string>();
        public List<BaitStack> baits = new List<BaitStack>();
        public List<InventoryCatchItem> catches = new List<InventoryCatchItem>();
        public List<string> starJarInstanceIds = new List<string>();
    }
}
