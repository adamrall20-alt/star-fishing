using NUnit.Framework;
using StarFishing.Fishing;
using StarFishing.Progression;

namespace StarFishing.Tests
{
    public class InventoryManagerTests
    {
        [Test]
        public void Wallet_AddAndSpend_RespectsBounds()
        {
            var inv = new InventoryManager(startingStarbits: 100);
            Assert.AreEqual(100, inv.Starbits);

            inv.AddStarbits(50);
            Assert.AreEqual(150, inv.Starbits);

            inv.AddStarbits(-20);
            Assert.AreEqual(150, inv.Starbits);

            Assert.IsFalse(inv.TrySpendStarbits(200));
            Assert.IsFalse(inv.TrySpendStarbits(0));
            Assert.IsTrue(inv.TrySpendStarbits(75));
            Assert.AreEqual(75, inv.Starbits);
        }

        [Test]
        public void Baits_StackConsumeAndAutoUnequip_WhenDepleted()
        {
            var inv = new InventoryManager();
            Assert.IsFalse(inv.TryEquipBait("sugar_star_crumb"));

            inv.AddBait("sugar_star_crumb", 2);
            inv.AddBait("sugar_star_crumb", 1);
            Assert.AreEqual(3, inv.GetBaitCount("sugar_star_crumb"));

            Assert.IsTrue(inv.TryEquipBait("sugar_star_crumb"));
            Assert.AreEqual("sugar_star_crumb", inv.EquippedBaitId);

            Assert.IsTrue(inv.TryConsumeBait("sugar_star_crumb", 2));
            Assert.AreEqual(1, inv.GetBaitCount("sugar_star_crumb"));
            Assert.AreEqual("sugar_star_crumb", inv.EquippedBaitId);

            Assert.IsTrue(inv.TryConsumeBait("sugar_star_crumb", 1));
            Assert.AreEqual(0, inv.GetBaitCount("sugar_star_crumb"));
            Assert.AreEqual(string.Empty, inv.EquippedBaitId);
        }

        [Test]
        public void Catches_SellProtectsFavorites_AndSellAllNonFavoritesWorks()
        {
            var inv = new InventoryManager();
            var c1 = inv.AddCaughtInstance(MakeCaught("twinkle_minnow", 20));
            var c2 = inv.AddCaughtInstance(MakeCaught("ribbon_koi", 60));
            var c3 = inv.AddCaughtInstance(MakeCaught("sunken_crown_ray", 380));

            Assert.AreEqual(3, inv.CatchCount);
            Assert.IsTrue(inv.SetFavorite(c3.instanceId, true));

            Assert.IsFalse(inv.TrySellCatch(c3.instanceId, out _));
            Assert.AreEqual(3, inv.CatchCount);

            int earned = inv.SellAllNonFavorites(out int soldCount);
            Assert.AreEqual(2, soldCount);
            Assert.AreEqual(80, earned);
            Assert.AreEqual(80, inv.Starbits);
            Assert.AreEqual(1, inv.CatchCount);
            Assert.IsNotNull(inv.GetCatch(c3.instanceId));
        }

        [Test]
        public void Rods_PurchaseAndEquip_WorksCleanly()
        {
            var inv = new InventoryManager(startingStarbits: 500);
            Assert.IsTrue(inv.OwnsRod("driftwood_lantern"));
            Assert.AreEqual("driftwood_lantern", inv.EquippedRodId);

            Assert.IsFalse(inv.TryEquipRod("cotton_cloud"));
            Assert.IsFalse(inv.TryPurchaseRod("prism_crystal", 1800));

            Assert.IsTrue(inv.TryPurchaseRod("cotton_cloud", 450));
            Assert.AreEqual(50, inv.Starbits);
            Assert.IsTrue(inv.OwnsRod("cotton_cloud"));
            Assert.IsTrue(inv.TryEquipRod("cotton_cloud"));
            Assert.AreEqual("cotton_cloud", inv.EquippedRodId);
        }

        [Test]
        public void StarJar_SlotsClearWhenCatchRemoved()
        {
            var inv = new InventoryManager();
            var c1 = inv.AddCaughtInstance(MakeCaught("twinkle_minnow", 25));
            Assert.IsTrue(inv.TrySetStarJarSlot(0, c1.instanceId));
            Assert.AreEqual(c1.instanceId, inv.StarJarInstanceIds[0]);

            Assert.IsTrue(inv.TrySellCatch(c1.instanceId, out _));
            Assert.AreEqual(string.Empty, inv.StarJarInstanceIds[0]);
        }

        [Test]
        public void CaptureAndRestore_PreservesFullInventoryState()
        {
            var inv = new InventoryManager(startingStarbits: 300);
            inv.UnlockRod("cotton_cloud");
            inv.TryEquipRod("cotton_cloud");
            inv.AddBait("aurora_dewdrop", 4);
            inv.TryEquipBait("aurora_dewdrop");
            var c1 = inv.AddCaughtInstance(MakeCaught("ribbon_koi", 75, MutationType.Prismatic));
            inv.SetFavorite(c1.instanceId, true);
            inv.TrySetStarJarSlot(2, c1.instanceId);

            InventorySaveData snapshot = inv.CaptureSaveData();

            var restored = new InventoryManager();
            restored.RestoreSaveData(snapshot);

            Assert.AreEqual(300, restored.Starbits);
            Assert.AreEqual("cotton_cloud", restored.EquippedRodId);
            Assert.AreEqual("aurora_dewdrop", restored.EquippedBaitId);
            Assert.AreEqual(4, restored.GetBaitCount("aurora_dewdrop"));
            Assert.AreEqual(1, restored.CatchCount);
            Assert.IsTrue(restored.GetCatch(c1.instanceId).isFavorite);
            Assert.AreEqual(MutationType.Prismatic, restored.GetCatch(c1.instanceId).mutation);
            Assert.AreEqual(c1.instanceId, restored.StarJarInstanceIds[2]);
        }

        private static CaughtStarInstance MakeCaught(string id, int value, MutationType mutation = MutationType.None)
        {
            return new CaughtStarInstance
            {
                definition = new CatchDefinition
                {
                    id = id,
                    displayName = id,
                    rarity = StarRarity.Common,
                    baseValueStarbits = value
                },
                weightKg = 0.5f,
                mutation = mutation,
                valueStarbits = value
            };
        }
    }
}
