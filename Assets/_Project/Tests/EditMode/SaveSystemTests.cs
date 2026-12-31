using System.IO;
using NUnit.Framework;
using StarFishing.Core;
using StarFishing.Fishing;
using StarFishing.Progression;

namespace StarFishing.Tests
{
    public class SaveSystemTests
    {
        [Test]
        public void Load_WhenMissing_ReturnsDefaultSaveData()
        {
            var storage = new InMemorySaveStorage();
            var saveSystem = new SaveSystem(storage, "test_missing");

            LoadResult result = saveSystem.Load();
            Assert.IsTrue(result.success);
            Assert.IsTrue(result.wasMissing);
            Assert.IsFalse(result.wasCorrupt);
            Assert.IsNotNull(result.data);
            Assert.AreEqual("starlight_pier", result.data.currentLocationId);
            Assert.Contains("driftwood_lantern", result.data.inventory.ownedRodIds);
        }

        [Test]
        public void Load_WhenCorruptJson_RecoversGracefullyWithDefaults()
        {
            var storage = new InMemorySaveStorage();
            storage.Write("test_corrupt", "{ not valid json !!!");
            var saveSystem = new SaveSystem(storage, "test_corrupt");

            LoadResult result = saveSystem.Load();
            Assert.IsFalse(result.success);
            Assert.IsTrue(result.wasCorrupt);
            Assert.IsNotNull(result.data);
            Assert.AreEqual(SaveData.CurrentSchemaVersion, result.data.schemaVersion);
        }

        [Test]
        public void SaveAndLoad_RoundTripsFullGameState()
        {
            var storage = new InMemorySaveStorage();
            var saveSystem = new SaveSystem(storage, "test_roundtrip");

            var inv = new InventoryManager(startingStarbits: 420);
            inv.UnlockRod("prism_crystal");
            inv.TryEquipRod("prism_crystal");
            inv.AddBait("comet_dust", 3);
            var c1 = inv.AddCaughtInstance(new CaughtStarInstance
            {
                definition = new CatchDefinition { id = "astral_monarch", displayName = "The Astral Monarch", rarity = StarRarity.Mythic, baseValueStarbits = 950 },
                weightKg = 7.25f,
                mutation = MutationType.Gilded,
                valueStarbits = 3800
            });
            inv.SetFavorite(c1.instanceId, true);

            var atlas = new StarAtlasManager(new[] { "astral_monarch", "twinkle_minnow" });
            atlas.RecordCatch("astral_monarch", 7.25f, MutationType.Gilded);

            SaveData toSave = SaveData.CreateDefault();
            toSave.currentLocationId = "floating_observatory";
            toSave.completedQuestIds.Add("q1_first_starfall");
            toSave.inventory = inv.CaptureSaveData();
            toSave.atlas = atlas.CaptureSaveData();

            SaveResult saveRes = saveSystem.SaveNow(toSave);
            Assert.IsTrue(saveRes.success);
            Assert.IsTrue(saveSystem.HasSave());

            LoadResult loadRes = saveSystem.Load();
            Assert.IsTrue(loadRes.success);
            Assert.IsFalse(loadRes.wasMissing);
            Assert.AreEqual("floating_observatory", loadRes.data.currentLocationId);
            Assert.Contains("q1_first_starfall", loadRes.data.completedQuestIds);

            var inv2 = new InventoryManager();
            var atlas2 = new StarAtlasManager(new[] { "astral_monarch", "twinkle_minnow" });
            saveSystem.RestoreInto(loadRes.data, inv2, atlas2);

            Assert.AreEqual(420, inv2.Starbits);
            Assert.AreEqual("prism_crystal", inv2.EquippedRodId);
            Assert.AreEqual(1, inv2.CatchCount);
            Assert.IsTrue(atlas2.IsDiscovered("astral_monarch"));
            Assert.AreEqual(7.25f, atlas2.GetEntry("astral_monarch").heaviestWeightKg, 0.001f);
        }

        [Test]
        public void AutoSave_FiresOnChanges_AndSuppressesDuringRestore()
        {
            var storage = new InMemorySaveStorage();
            var saveSystem = new SaveSystem(storage, "test_autosave");
            var inv = new InventoryManager();
            var atlas = new StarAtlasManager(new[] { "twinkle_minnow" });

            int saveCount = 0;
            saveSystem.OnSaved += _ => saveCount++;
            saveSystem.BindAutoSave(inv, atlas, () =>
            {
                var d = SaveData.CreateDefault();
                d.inventory = inv.CaptureSaveData();
                d.atlas = atlas.CaptureSaveData();
                return d;
            });

            inv.AddStarbits(50);
            Assert.AreEqual(1, saveCount);

            atlas.RecordCatch("twinkle_minnow", 0.30f, MutationType.None);
            Assert.AreEqual(2, saveCount);

            SaveData loaded = saveSystem.Load().data;
            saveSystem.RestoreInto(loaded, inv, atlas);
            Assert.AreEqual(2, saveCount);
        }

        [Test]
        public void FileSaveStorage_WritesAndReadsFromDisk()
        {
            string tempDir = Path.Combine(Path.GetTempPath(), "star_fishing_save_test_" + System.Guid.NewGuid().ToString("N"));
            try
            {
                var fileStorage = new FileSaveStorage(tempDir);
                var saveSystem = new SaveSystem(fileStorage, "disk_test");

                var data = SaveData.CreateDefault();
                data.inventory.starbits = 777;
                Assert.IsTrue(saveSystem.SaveNow(data).success);

                LoadResult loaded = saveSystem.Load();
                Assert.IsTrue(loaded.success);
                Assert.AreEqual(777, loaded.data.inventory.starbits);
            }
            finally
            {
                if (Directory.Exists(tempDir))
                {
                    Directory.Delete(tempDir, recursive: true);
                }
            }
        }
    }
}
