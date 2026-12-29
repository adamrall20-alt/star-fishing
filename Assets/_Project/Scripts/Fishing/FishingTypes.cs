using System;
using UnityEngine;

namespace StarFishing.Fishing
{
    public enum StarRarity
    {
        Common = 0,
        Uncommon = 1,
        Rare = 2,
        Mythic = 3
    }

    public enum MutationType
    {
        None = 0,
        Stardust = 1,
        CottonCloud = 2,
        Frosted = 3,
        Prismatic = 4,
        Eclipse = 5,
        Gilded = 6
    }

    public enum FishAIPattern
    {
        LazyDrifter = 0,
        ZigZagDart = 1,
        GravityPulse = 2,
        ShootingStarDash = 3
    }

    public enum FishingState
    {
        Idle = 0,
        ChargingCast = 1,
        Casting = 2,
        WaitingForBite = 3,
        BiteAlert = 4,
        Reeling = 5,
        CatchResult = 6
    }

    [Serializable]
    public class CatchDefinition
    {
        public string id;
        public string displayName;
        public StarRarity rarity = StarRarity.Common;
        public FishAIPattern aiPattern = FishAIPattern.LazyDrifter;
        public float minWeightKg = 0.2f;
        public float maxWeightKg = 1.5f;
        public int baseValueStarbits = 25;
        public float spawnWeight = 10f;
        [Range(0.2f, 2.0f)]
        public float difficulty = 1.0f;
        public Sprite illustration;
    }

    [Serializable]
    public class CaughtStarInstance
    {
        public CatchDefinition definition;
        public float weightKg;
        public MutationType mutation;
        public int valueStarbits;
        public bool wasPerfectCast;
    }
}
