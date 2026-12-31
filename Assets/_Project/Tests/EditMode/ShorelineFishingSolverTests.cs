using NUnit.Framework;
using UnityEngine;
using StarFishing.Fishing;

namespace StarFishing.Tests
{
    public class ShorelineFishingSolverTests
    {
        /// <summary>
        /// Mirrors the walkable island + pier footprint from World_Beta (M1SceneBuilder).
        /// Island: center (-4.5, 0), size (13.6, 14.4) -> X in [-11.3, 2.3], Z in [-7.2, 7.2]
        /// Pier:   center ( 6.2, 0), size ( 9.4,  3.8) -> X in [  1.5, 10.9], Z in [-1.9, 1.9]
        /// </summary>
        private static bool IsWorldBetaLand(Vector3 point)
        {
            bool onIsland = point.x >= -11.3f && point.x <= 2.3f && point.z >= -7.2f && point.z <= 7.2f;
            bool onPier = point.x >= 1.5f && point.x <= 10.9f && point.z >= -1.9f && point.z <= 1.9f;
            return onIsland || onPier;
        }

        [Test]
        public void PierTip_FacingEast_CanFishEastOverWater()
        {
            Vector3 playerPos = new Vector3(9.4f, 0.65f, 0f);
            bool canFish = ShorelineFishingSolver.TryFindWaterCastSpan(
                playerPos, Vector3.right, IsWorldBetaLand, out WaterCastSolution sol);

            Assert.IsTrue(canFish, "Player at pier tip facing east should be able to fish.");
            Assert.Greater(sol.CastDirection.x, 0.9f);
            AssertCastSpanValidOverWater(sol);
        }

        [Test]
        public void PierNorthSide_FacingNorth_CanFishNorthOverWater()
        {
            Vector3 playerPos = new Vector3(6.0f, 0.65f, 1.2f);
            bool canFish = ShorelineFishingSolver.TryFindWaterCastSpan(
                playerPos, Vector3.forward, IsWorldBetaLand, out WaterCastSolution sol);

            Assert.IsTrue(canFish, "Player on north side of pier facing north should be able to fish.");
            Assert.Greater(sol.CastDirection.z, 0.9f);
            AssertCastSpanValidOverWater(sol);
        }

        [Test]
        public void PierSouthSide_FacingSouth_CanFishSouthOverWater()
        {
            Vector3 playerPos = new Vector3(6.0f, 0.65f, -1.2f);
            bool canFish = ShorelineFishingSolver.TryFindWaterCastSpan(
                playerPos, Vector3.back, IsWorldBetaLand, out WaterCastSolution sol);

            Assert.IsTrue(canFish, "Player on south side of pier facing south should be able to fish.");
            Assert.Less(sol.CastDirection.z, -0.9f);
            AssertCastSpanValidOverWater(sol);
        }

        [TestCase(-4.5f, 5.8f, 0f, 1f, "Island North Shore")]
        [TestCase(-4.5f, -5.8f, 0f, -1f, "Island South Shore")]
        [TestCase(-9.8f, 0f, -1f, 0f, "Island West Shore")]
        [TestCase(1.2f, 4.6f, 1f, 0f, "Island East-North Shore")]
        [TestCase(1.2f, -4.6f, 1f, 0f, "Island East-South Shore")]
        public void IslandShorelines_FacingOutward_CanFishInWater(
            float px, float pz, float fx, float fz, string label)
        {
            Vector3 playerPos = new Vector3(px, 0.60f, pz);
            Vector3 forward = new Vector3(fx, 0f, fz).normalized;

            bool canFish = ShorelineFishingSolver.TryFindWaterCastSpan(
                playerPos, forward, IsWorldBetaLand, out WaterCastSolution sol);

            Assert.IsTrue(canFish, $"{label} should allow fishing when facing the water.");
            Assert.Greater(Vector3.Dot(sol.CastDirection, forward), 0.95f, $"{label} should preserve player's outward facing direction.");
            AssertCastSpanValidOverWater(sol);
        }

        [TestCase(-4.5f, 5.8f, 0f, -1f, 0f, 1f, "North shore facing south inland")]
        [TestCase(-4.5f, -5.8f, 0f, 1f, 0f, -1f, "South shore facing north inland")]
        [TestCase(-9.8f, 0f, 1f, 0f, -1f, 0f, "West shore facing east inland")]
        [TestCase(9.4f, 0f, -1f, 0f, 1f, 0f, "Pier tip facing west inland")]
        public void StandingNearShore_FacingInland_AutoFacesNearestWater(
            float px, float pz, float fx, float fz, float expectedDirX, float expectedDirZ, string label)
        {
            Vector3 playerPos = new Vector3(px, 0.60f, pz);
            Vector3 inlandForward = new Vector3(fx, 0f, fz).normalized;
            Vector3 expectedWaterDir = new Vector3(expectedDirX, 0f, expectedDirZ).normalized;

            bool canFish = ShorelineFishingSolver.TryFindWaterCastSpan(
                playerPos, inlandForward, IsWorldBetaLand, out WaterCastSolution sol);

            Assert.IsTrue(canFish, $"{label} should still allow fishing by auto-snapping to nearest water.");
            Assert.Greater(Vector3.Dot(sol.CastDirection, expectedWaterDir), 0.7f,
                $"{label} should auto-face nearest water direction ({expectedWaterDir}), got {sol.CastDirection}.");
            AssertCastSpanValidOverWater(sol);
        }

        [Test]
        public void DeepInland_FarFromWater_CannotFish()
        {
            Vector3 islandCenter = new Vector3(-4.5f, 0.60f, 0f);

            bool canFish = ShorelineFishingSolver.TryFindWaterCastSpan(
                islandCenter, Vector3.right, IsWorldBetaLand, out WaterCastSolution sol);

            Assert.IsFalse(canFish, "Player standing deep inland at island center should not be able to fish.");
            Assert.IsFalse(sol.CanFish);
        }

        [Test]
        public void CastMinAndMax_AlwaysLandOverWaterAtWaterSurfaceY()
        {
            const float expectedWaterY = 0.05f;
            Vector3[] shorelineSpots =
            {
                new Vector3(9.4f, 0.65f, 0f),
                new Vector3(6.5f, 0.65f, 1.3f),
                new Vector3(6.5f, 0.65f, -1.3f),
                new Vector3(-4.5f, 0.60f, 6.0f),
                new Vector3(-4.5f, 0.60f, -6.0f),
                new Vector3(-10.0f, 0.60f, 0f),
                new Vector3(1.4f, 0.60f, 4.5f)
            };

            foreach (Vector3 pos in shorelineSpots)
            {
                bool canFish = ShorelineFishingSolver.TryFindWaterCastSpan(
                    pos, Vector3.left, IsWorldBetaLand, out WaterCastSolution sol, expectedWaterY);

                Assert.IsTrue(canFish, $"Expected valid water cast from {pos}.");
                Assert.AreEqual(expectedWaterY, sol.WaterMinPoint.y, 0.0001f);
                Assert.AreEqual(expectedWaterY, sol.WaterMaxPoint.y, 0.0001f);
                AssertCastSpanValidOverWater(sol);
            }
        }

        private static void AssertCastSpanValidOverWater(WaterCastSolution sol)
        {
            Assert.IsTrue(sol.CanFish);
            Assert.AreEqual(ShorelineFishingSolver.DefaultWaterSurfaceY, sol.WaterMinPoint.y, 0.0001f);
            Assert.AreEqual(ShorelineFishingSolver.DefaultWaterSurfaceY, sol.WaterMaxPoint.y, 0.0001f);
            Assert.IsFalse(IsWorldBetaLand(sol.WaterMinPoint), $"WaterMinPoint {sol.WaterMinPoint} landed on land/pier.");
            Assert.IsFalse(IsWorldBetaLand(sol.WaterMaxPoint), $"WaterMaxPoint {sol.WaterMaxPoint} landed on land/pier.");

            Vector3 mid = Vector3.Lerp(sol.WaterMinPoint, sol.WaterMaxPoint, 0.5f);
            Assert.IsFalse(IsWorldBetaLand(mid), $"Cast midpoint {mid} landed on land/pier.");
            Assert.Greater(Vector3.Distance(sol.WaterMinPoint, sol.WaterMaxPoint), 2.0f);
        }
    }
}
