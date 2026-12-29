using NUnit.Framework;
using StarFishing.Fishing;

namespace StarFishing.Tests
{
    public class FishAIControllerTests
    {
        [TestCase(FishAIPattern.LazyDrifter)]
        [TestCase(FishAIPattern.ZigZagDart)]
        [TestCase(FishAIPattern.GravityPulse)]
        [TestCase(FishAIPattern.ShootingStarDash)]
        public void AllPatterns_StayWithinNormalizedBarBoundsAndMove(FishAIPattern pattern)
        {
            FishAIController ai = new FishAIController(101);
            ai.Reset(pattern, 1.0f, 0.5f);

            float minSeen = 1f;
            float maxSeen = 0f;

            for (int i = 0; i < 300; i++)
            {
                float pos = ai.Step(0.02f); // 6 seconds total
                Assert.GreaterOrEqual(pos, 0f);
                Assert.LessOrEqual(pos, 1f);
                if (pos < minSeen) minSeen = pos;
                if (pos > maxSeen) maxSeen = pos;
            }

            Assert.Greater(maxSeen - minSeen, 0.15f, $"Pattern {pattern} should move visibly across the bar.");
        }

        [Test]
        public void ShootingStarDash_TriggersTelegraphBeforeDash()
        {
            FishAIController ai = new FishAIController(7);
            ai.Reset(FishAIPattern.ShootingStarDash, 1.0f, 0.5f);

            bool sawTelegraph = false;
            for (int i = 0; i < 200; i++)
            {
                ai.Step(0.02f);
                if (ai.IsTelegraphingDash)
                {
                    sawTelegraph = true;
                    break;
                }
            }

            Assert.IsTrue(sawTelegraph, "ShootingStarDash should expose a telegraph flash window before darting.");
        }
    }
}
