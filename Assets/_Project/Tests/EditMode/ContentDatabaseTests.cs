using System.Collections.Generic;
using NUnit.Framework;
using StarFishing.Data;
using StarFishing.Fishing;
using UnityEditor;

namespace StarFishing.Tests
{
    public class ContentDatabaseTests
    {
        [Test]
        public void ContentDatabase_HasCompleteBalancedM2Roster()
        {
            var db = AssetDatabase.LoadAssetAtPath<ContentDatabaseSO>("Assets/_Project/ScriptableObjects/SO_ContentDatabase.asset");
            Assert.IsNotNull(db, "SO_ContentDatabase.asset must exist. Run Star Fishing/Generate M2 Data Assets & Icons.");

            Assert.AreEqual(24, db.catches.Count, "Expected 24 catches.");
            Assert.AreEqual(4, db.rods.Count, "Expected 4 rods.");
            Assert.AreEqual(4, db.baits.Count, "Expected 4 baits.");
            Assert.AreEqual(4, db.weathers.Count, "Expected 4 weathers.");
            Assert.AreEqual(4, db.locations.Count, "Expected 4 locations.");
            Assert.AreEqual(6, db.quests.Count, "Expected 6 quests.");

            var catchIds = new HashSet<string>();
            foreach (StarCatchSO c in db.catches)
            {
                Assert.IsNotNull(c);
                Assert.IsFalse(string.IsNullOrEmpty(c.id));
                Assert.IsTrue(catchIds.Add(c.id), $"Duplicate catch id: {c.id}");
                Assert.Greater(c.maxWeightKg, c.minWeightKg);
                Assert.Greater(c.baseValueStarbits, 0);
                Assert.Greater(c.spawnWeight, 0f);
                Assert.IsNotNull(c.illustration, $"Missing illustration on {c.id}");
            }

            Assert.AreEqual(6, db.GetCatchesForLocation(LocationId.StarlightPier).Count);
            Assert.AreEqual(6, db.GetCatchesForLocation(LocationId.CottonCandyCliffs).Count);
            Assert.AreEqual(6, db.GetCatchesForLocation(LocationId.PrismLake).Count);
            Assert.AreEqual(6, db.GetCatchesForLocation(LocationId.FloatingObservatory).Count);

            // Verify LootTableResolver compatibility with ToCatchDefinition()
            var pierPool = new List<CatchDefinition>();
            foreach (StarCatchSO c in db.GetCatchesForLocation(LocationId.StarlightPier))
            {
                pierPool.Add(c.ToCatchDefinition());
            }

            var resolver = new LootTableResolver(42);
            CatchDefinition rolled = resolver.ResolveCatch(pierPool, new LootRollContext { luckBonus = 0.15f });
            Assert.IsNotNull(rolled);
        }
    }
}
