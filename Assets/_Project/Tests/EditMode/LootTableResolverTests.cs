using System.Collections.Generic;
using NUnit.Framework;
using StarFishing.Fishing;

namespace StarFishing.Tests
{
    public class LootTableResolverTests
    {
        private List<CatchDefinition> CreateStandardPool()
        {
            return new List<CatchDefinition>
            {
                new CatchDefinition
                {
                    id = "twinkle_minnow",
                    displayName = "Twinkle Minnow",
                    rarity = StarRarity.Common,
                    aiPattern = FishAIPattern.LazyDrifter,
                    minWeightKg = 0.2f,
                    maxWeightKg = 1.0f,
                    baseValueStarbits = 25,
                    spawnWeight = 60f
                },
                new CatchDefinition
                {
                    id = "ribbon_koi",
                    displayName = "Ribbon Koi",
                    rarity = StarRarity.Uncommon,
                    aiPattern = FishAIPattern.ZigZagDart,
                    minWeightKg = 0.8f,
                    maxWeightKg = 2.4f,
                    baseValueStarbits = 65,
                    spawnWeight = 25f
                },
                new CatchDefinition
                {
                    id = "crescent_owl",
                    displayName = "Crescent Owl",
                    rarity = StarRarity.Rare,
                    aiPattern = FishAIPattern.GravityPulse,
                    minWeightKg = 1.5f,
                    maxWeightKg = 4.0f,
                    baseValueStarbits = 160,
                    spawnWeight = 11f
                },
                new CatchDefinition
                {
                    id = "sunken_crown_ray",
                    displayName = "Sunken Crown Ray",
                    rarity = StarRarity.Mythic,
                    aiPattern = FishAIPattern.ShootingStarDash,
                    minWeightKg = 4.0f,
                    maxWeightKg = 12.0f,
                    baseValueStarbits = 450,
                    spawnWeight = 4f
                }
            };
        }

        [Test]
        public void ResolveCatch_SameSeed_IsDeterministic()
        {
            List<CatchDefinition> pool = CreateStandardPool();
            LootTableResolver r1 = new LootTableResolver(12345);
            LootTableResolver r2 = new LootTableResolver(12345);

            LootRollContext ctx = new LootRollContext { luckBonus = 0.15f };

            for (int i = 0; i < 20; i++)
            {
                Assert.AreEqual(r1.ResolveCatch(pool, ctx).id, r2.ResolveCatch(pool, ctx).id);
            }
        }

        [Test]
        public void ResolveCatch_PityThreshold_GuaranteesNonCommon()
        {
            List<CatchDefinition> pool = CreateStandardPool();
            LootTableResolver resolver = new LootTableResolver(99);
            LootRollContext ctx = new LootRollContext
            {
                consecutiveCommons = LootTableResolver.DefaultPityThreshold
            };

            for (int i = 0; i < 100; i++)
            {
                CatchDefinition result = resolver.ResolveCatch(pool, ctx);
                Assert.AreNotEqual(StarRarity.Common, result.rarity);
            }
        }

        [Test]
        public void ResolveCatch_HighLuckAndWeather_IncreasesRareAndMythicShare()
        {
            List<CatchDefinition> pool = CreateStandardPool();
            LootTableResolver baselineResolver = new LootTableResolver(777);
            LootTableResolver boostedResolver = new LootTableResolver(777);

            int baseHigh = 0;
            int boostedHigh = 0;
            const int trials = 2000;

            LootRollContext baseCtx = new LootRollContext { luckBonus = 0f, rareAndMythicWeatherMultiplier = 1f };
            LootRollContext boostCtx = new LootRollContext { luckBonus = 0.50f, rareAndMythicWeatherMultiplier = 2.5f };

            for (int i = 0; i < trials; i++)
            {
                StarRarity b = baselineResolver.ResolveCatch(pool, baseCtx).rarity;
                if (b == StarRarity.Rare || b == StarRarity.Mythic) baseHigh++;

                StarRarity h = boostedResolver.ResolveCatch(pool, boostCtx).rarity;
                if (h == StarRarity.Rare || h == StarRarity.Mythic) boostedHigh++;
            }

            Assert.Greater(boostedHigh, baseHigh);
        }

        [Test]
        public void RollWeightKg_StaysWithinConfiguredBounds()
        {
            CatchDefinition def = CreateStandardPool()[2];
            LootTableResolver resolver = new LootTableResolver(42);

            for (int i = 0; i < 200; i++)
            {
                float w = resolver.RollWeightKg(def, 0.15f);
                Assert.GreaterOrEqual(w, def.minWeightKg);
                Assert.LessOrEqual(w, def.maxWeightKg);
            }
        }
    }
}
