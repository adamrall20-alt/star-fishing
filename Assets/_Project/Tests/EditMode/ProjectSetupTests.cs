using NUnit.Framework;
using StarFishing.Core;

namespace StarFishing.Tests
{
    public class ProjectSetupTests
    {
        [Test]
        public void GameConstants_HasExpectedBetaDefaults()
        {
            Assert.AreEqual("Star Fishing!", GameConstants.GameTitle);
            Assert.AreEqual("v0.1 Beta", GameConstants.BetaVersion);
            Assert.Greater(GameConstants.WeatherCycleDurationSeconds, 0f);
        }
    }
}
