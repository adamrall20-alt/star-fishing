using NUnit.Framework;
using StarFishing.Fishing;
using StarFishing.Progression;

namespace StarFishing.Tests
{
    public class StarAtlasManagerTests
    {
        [Test]
        public void RecordCatch_TracksDiscoveryWeightAndMutations()
        {
            var atlas = new StarAtlasManager(new[] { "twinkle_minnow", "ribbon_koi", "crescent_owl", "astral_monarch" });
            Assert.AreEqual(4, atlas.TotalSpeciesCount);
            Assert.AreEqual(0, atlas.DiscoveredSpeciesCount);
            Assert.AreEqual(0f, atlas.CompletionPercent, 0.01f);

            var r1 = atlas.RecordCatch("twinkle_minnow", 0.35f, MutationType.None);
            Assert.IsTrue(r1.isNewSpecies);
            Assert.IsTrue(r1.isNewRecordWeight);
            Assert.IsFalse(r1.isNewMutation);
            Assert.AreEqual(1, atlas.DiscoveredSpeciesCount);
            Assert.AreEqual(25f, atlas.CompletionPercent, 0.01f);

            var r2 = atlas.RecordCatch("twinkle_minnow", 0.50f, MutationType.Stardust);
            Assert.IsFalse(r2.isNewSpecies);
            Assert.IsTrue(r2.isNewRecordWeight);
            Assert.IsTrue(r2.isNewMutation);

            var r3 = atlas.RecordCatch("twinkle_minnow", 0.40f, MutationType.Stardust);
            Assert.IsFalse(r3.isNewSpecies);
            Assert.IsFalse(r3.isNewRecordWeight);
            Assert.IsFalse(r3.isNewMutation);

            AtlasSpeciesEntry entry = atlas.GetEntry("twinkle_minnow");
            Assert.AreEqual(3, entry.timesCaught);
            Assert.AreEqual(0.50f, entry.heaviestWeightKg, 0.001f);
            Assert.AreEqual(1, entry.discoveredMutations.Count);
        }

        [Test]
        public void CaptureAndRestore_PreservesDiscoveredEntries()
        {
            var ids = new[] { "twinkle_minnow", "ribbon_koi", "sunken_crown_ray" };
            var atlas = new StarAtlasManager(ids);
            atlas.RecordCatch("twinkle_minnow", 0.42f, MutationType.CottonCloud);
            atlas.RecordCatch("sunken_crown_ray", 6.80f, MutationType.Eclipse);

            AtlasSaveData saved = atlas.CaptureSaveData();

            var restored = new StarAtlasManager(ids);
            restored.RestoreSaveData(saved);

            Assert.AreEqual(2, restored.DiscoveredSpeciesCount);
            Assert.IsTrue(restored.IsDiscovered("twinkle_minnow"));
            Assert.IsFalse(restored.IsDiscovered("ribbon_koi"));
            Assert.IsTrue(restored.IsDiscovered("sunken_crown_ray"));
            Assert.AreEqual(6.80f, restored.GetEntry("sunken_crown_ray").heaviestWeightKg, 0.001f);
            Assert.AreEqual(2, restored.TotalUniqueMutationsDiscovered);
        }
    }
}
