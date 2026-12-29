using NUnit.Framework;
using StarFishing.Fishing;

namespace StarFishing.Tests
{
    public class MutationRollerTests
    {
        [Test]
        public void GetValueMultiplier_MatchesBetaPlanSpecs()
        {
            Assert.AreEqual(1.0f, MutationRoller.GetValueMultiplier(MutationType.None));
            Assert.AreEqual(1.5f, MutationRoller.GetValueMultiplier(MutationType.Stardust));
            Assert.AreEqual(1.8f, MutationRoller.GetValueMultiplier(MutationType.CottonCloud));
            Assert.AreEqual(2.0f, MutationRoller.GetValueMultiplier(MutationType.Frosted));
            Assert.AreEqual(2.5f, MutationRoller.GetValueMultiplier(MutationType.Prismatic));
            Assert.AreEqual(3.0f, MutationRoller.GetValueMultiplier(MutationType.Eclipse));
            Assert.AreEqual(4.0f, MutationRoller.GetValueMultiplier(MutationType.Gilded));
        }

        [Test]
        public void RollMutation_WeatherBoost_IncreasesFavoredMutationRate()
        {
            MutationRoller normalRoller = new MutationRoller(31415);
            MutationRoller auroraRoller = new MutationRoller(31415);

            int normalPrismatic = 0;
            int auroraPrismatic = 0;
            const int trials = 2500;

            MutationRollContext normalCtx = new MutationRollContext
            {
                baseMutationChance = 0.50f
            };
            MutationRollContext auroraCtx = new MutationRollContext
            {
                baseMutationChance = 0.50f,
                weatherBoostedMutation = MutationType.Prismatic,
                weatherBoostMultiplier = 3.0f
            };

            for (int i = 0; i < trials; i++)
            {
                if (normalRoller.RollMutation(normalCtx) == MutationType.Prismatic) normalPrismatic++;
                if (auroraRoller.RollMutation(auroraCtx) == MutationType.Prismatic) auroraPrismatic++;
            }

            Assert.Greater(auroraPrismatic, normalPrismatic);
        }

        [Test]
        public void CalculateStarbitValue_ScalesWithMutationAndWeight()
        {
            CatchDefinition def = new CatchDefinition
            {
                minWeightKg = 1.0f,
                maxWeightKg = 5.0f,
                baseValueStarbits = 100
            };

            int lightNormal = MutationRoller.CalculateStarbitValue(def, 1.0f, MutationType.None);
            int heavyNormal = MutationRoller.CalculateStarbitValue(def, 5.0f, MutationType.None);
            int heavyGilded = MutationRoller.CalculateStarbitValue(def, 5.0f, MutationType.Gilded);

            Assert.Greater(heavyNormal, lightNormal);
            Assert.AreEqual(heavyNormal * 4, heavyGilded);
        }
    }
}
