using System;
using System.Collections.Generic;

namespace StarFishing.Fishing
{
    public struct LootRollContext
    {
        /// <summary>Additive luck bonus (e.g., 0.15f for Perfect Cast).</summary>
        public float luckBonus;
        /// <summary>Optional per-rarity multiplier from active weather.</summary>
        public float rareAndMythicWeatherMultiplier;
        /// <summary>Number of consecutive Common catches before this roll (for pity protection).</summary>
        public int consecutiveCommons;
        /// <summary>Optional fixed pity threshold (defaults to 5 if &lt;= 0).</summary>
        public int pityThreshold;
    }

    public class LootTableResolver
    {
        public const int DefaultPityThreshold = 5;

        private readonly Random _rng;

        public LootTableResolver(int? seed = null)
        {
            _rng = seed.HasValue ? new Random(seed.Value) : new Random();
        }

        public CatchDefinition ResolveCatch(IReadOnlyList<CatchDefinition> pool, LootRollContext context)
        {
            if (pool == null || pool.Count == 0)
            {
                throw new ArgumentException("Catch pool cannot be null or empty.", nameof(pool));
            }

            int pityLimit = context.pityThreshold > 0 ? context.pityThreshold : DefaultPityThreshold;
            bool forceNonCommon = context.consecutiveCommons >= pityLimit && HasNonCommon(pool);

            float luck = Math.Max(0f, context.luckBonus);
            float weatherRareMult = context.rareAndMythicWeatherMultiplier > 0f
                ? context.rareAndMythicWeatherMultiplier
                : 1f;

            float totalWeight = 0f;
            float[] effectiveWeights = new float[pool.Count];

            for (int i = 0; i < pool.Count; i++)
            {
                CatchDefinition entry = pool[i];
                if (entry == null || entry.spawnWeight <= 0f)
                {
                    effectiveWeights[i] = 0f;
                    continue;
                }

                if (forceNonCommon && entry.rarity == StarRarity.Common)
                {
                    effectiveWeights[i] = 0f;
                    continue;
                }

                float w = entry.spawnWeight * GetRarityWeightMultiplier(entry.rarity, luck, weatherRareMult);
                effectiveWeights[i] = w;
                totalWeight += w;
            }

            if (totalWeight <= 0f)
            {
                return pool[0];
            }

            double roll = _rng.NextDouble() * totalWeight;
            double cumulative = 0.0;

            for (int i = 0; i < pool.Count; i++)
            {
                cumulative += effectiveWeights[i];
                if (roll <= cumulative && effectiveWeights[i] > 0f)
                {
                    return pool[i];
                }
            }

            return pool[pool.Count - 1];
        }

        public float RollWeightKg(CatchDefinition definition, float luckBonus = 0f)
        {
            if (definition == null)
            {
                return 0.5f;
            }

            float min = Math.Max(0.05f, definition.minWeightKg);
            float max = Math.Max(min, definition.maxWeightKg);

            // Average of two rolls gives a cozy bell-like curve, nudged up slightly by luck
            double u = (_rng.NextDouble() + _rng.NextDouble()) * 0.5;
            double boosted = Math.Min(1.0, u + Math.Max(0f, luckBonus) * 0.15);
            float raw = (float)(min + (max - min) * boosted);
            return (float)Math.Round(raw, 2);
        }

        public static float GetRarityWeightMultiplier(StarRarity rarity, float luckBonus, float weatherRareMult)
        {
            float luck = Math.Max(0f, luckBonus);
            switch (rarity)
            {
                case StarRarity.Common:
                    return Math.Max(0.35f, 1.0f - luck * 0.45f);
                case StarRarity.Uncommon:
                    return 1.0f + luck * 0.65f;
                case StarRarity.Rare:
                    return (1.0f + luck * 1.40f) * weatherRareMult;
                case StarRarity.Mythic:
                    return (1.0f + luck * 2.25f) * weatherRareMult;
                default:
                    return 1.0f;
            }
        }

        private static bool HasNonCommon(IReadOnlyList<CatchDefinition> pool)
        {
            for (int i = 0; i < pool.Count; i++)
            {
                if (pool[i] != null && pool[i].rarity != StarRarity.Common && pool[i].spawnWeight > 0f)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
