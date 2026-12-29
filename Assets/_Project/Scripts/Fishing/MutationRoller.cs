using System;
using UnityEngine;

namespace StarFishing.Fishing
{
    public struct MutationRollContext
    {
        /// <summary>Base chance (0..1) that a catch receives a mutation (defaults to 0.22 if &lt;= 0).</summary>
        public float baseMutationChance;
        /// <summary>Additive chance bonus from rod/bait/perfect cast.</summary>
        public float bonusChance;
        /// <summary>Optional weather-favored mutation (e.g., Prismatic during Neon Aurora).</summary>
        public MutationType weatherBoostedMutation;
        /// <summary>Weight multiplier for the weather-favored mutation (e.g., 3.0f).</summary>
        public float weatherBoostMultiplier;
    }

    public class MutationRoller
    {
        public const float DefaultBaseMutationChance = 0.22f;

        private readonly System.Random _rng;

        public MutationRoller(int? seed = null)
        {
            _rng = seed.HasValue ? new System.Random(seed.Value) : new System.Random();
        }

        public MutationType RollMutation(MutationRollContext context)
        {
            float baseChance = context.baseMutationChance > 0f
                ? context.baseMutationChance
                : DefaultBaseMutationChance;
            float totalChance = Math.Min(0.95f, Math.Max(0f, baseChance + context.bonusChance));

            if (_rng.NextDouble() > totalChance)
            {
                return MutationType.None;
            }

            MutationType[] candidates =
            {
                MutationType.Stardust,
                MutationType.CottonCloud,
                MutationType.Frosted,
                MutationType.Prismatic,
                MutationType.Eclipse,
                MutationType.Gilded
            };

            float[] baseWeights = { 34f, 24f, 18f, 12f, 8f, 4f };
            float boostMult = context.weatherBoostMultiplier > 1f ? context.weatherBoostMultiplier : 1f;

            float sum = 0f;
            for (int i = 0; i < candidates.Length; i++)
            {
                if (candidates[i] == context.weatherBoostedMutation && context.weatherBoostedMutation != MutationType.None)
                {
                    baseWeights[i] *= boostMult;
                }
                sum += baseWeights[i];
            }

            double roll = _rng.NextDouble() * sum;
            double acc = 0.0;
            for (int i = 0; i < candidates.Length; i++)
            {
                acc += baseWeights[i];
                if (roll <= acc)
                {
                    return candidates[i];
                }
            }

            return MutationType.Stardust;
        }

        public static float GetValueMultiplier(MutationType mutation)
        {
            switch (mutation)
            {
                case MutationType.Stardust: return 1.5f;
                case MutationType.CottonCloud: return 1.8f;
                case MutationType.Frosted: return 2.0f;
                case MutationType.Prismatic: return 2.5f;
                case MutationType.Eclipse: return 3.0f;
                case MutationType.Gilded: return 4.0f;
                default: return 1.0f;
            }
        }

        public static string GetDisplayName(MutationType mutation)
        {
            switch (mutation)
            {
                case MutationType.Stardust: return "Stardust";
                case MutationType.CottonCloud: return "Cotton-Cloud";
                case MutationType.Frosted: return "Frosted";
                case MutationType.Prismatic: return "Prismatic";
                case MutationType.Eclipse: return "Eclipse";
                case MutationType.Gilded: return "Gilded";
                default: return string.Empty;
            }
        }

        public static Color GetBadgeColor(MutationType mutation)
        {
            switch (mutation)
            {
                case MutationType.Stardust: return new Color(1.00f, 0.83f, 0.28f);     // Starbit Gold
                case MutationType.CottonCloud: return new Color(1.00f, 0.68f, 0.82f);  // Cotton Pink
                case MutationType.Frosted: return new Color(0.55f, 0.90f, 1.00f);      // Frosted Cyan
                case MutationType.Prismatic: return new Color(1.00f, 0.36f, 0.66f);    // Muse-Pop Magenta
                case MutationType.Eclipse: return new Color(0.48f, 0.29f, 0.89f);      // Electric Violet
                case MutationType.Gilded: return new Color(0.97f, 0.73f, 0.33f);       // Warm Amber Gold
                default: return Color.white;
            }
        }

        public static int CalculateStarbitValue(CatchDefinition definition, float weightKg, MutationType mutation)
        {
            if (definition == null)
            {
                return 0;
            }

            float min = Math.Max(0.05f, definition.minWeightKg);
            float max = Math.Max(min + 0.01f, definition.maxWeightKg);
            float normWeight = Math.Min(1f, Math.Max(0f, (weightKg - min) / (max - min)));
            float weightFactor = 0.85f + normWeight * 0.65f; // 0.85x to 1.50x based on weight
            float mutFactor = GetValueMultiplier(mutation);

            return Math.Max(1, (int)Math.Round(definition.baseValueStarbits * weightFactor * mutFactor));
        }
    }
}
