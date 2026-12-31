using NUnit.Framework;
using UnityEngine;
using StarFishing.World;
using StarFishing.Player;

namespace StarFishing.Tests.EditMode
{
    public class InteractionSystemTests
    {
        [Test]
        public void SelectBestIndex_EmptyOrOutOfRange_ReturnsMinusOne()
        {
            Assert.AreEqual(-1, InteractionTargetSelector.SelectBestIndex(Vector3.zero, Vector3.forward, null));
            Assert.AreEqual(-1, InteractionTargetSelector.SelectBestIndex(Vector3.zero, Vector3.forward, new InteractableCandidate[0]));

            var far = new[] { new InteractableCandidate(new Vector3(10f, 0f, 0f), 2.5f, true) };
            Assert.AreEqual(-1, InteractionTargetSelector.SelectBestIndex(Vector3.zero, Vector3.forward, far));
        }

        [Test]
        public void SelectBestIndex_IgnoresInactiveTargets()
        {
            var candidates = new[]
            {
                new InteractableCandidate(new Vector3(0.5f, 0f, 0f), 3.0f, false),
                new InteractableCandidate(new Vector3(1.8f, 0f, 0f), 3.0f, true)
            };

            Assert.AreEqual(1, InteractionTargetSelector.SelectBestIndex(Vector3.zero, Vector3.right, candidates));
        }

        [Test]
        public void SelectBestIndex_PrefersCloserTarget()
        {
            var candidates = new[]
            {
                new InteractableCandidate(new Vector3(0f, 0f, 2.2f), 3.0f, true),
                new InteractableCandidate(new Vector3(0f, 0f, 1.1f), 3.0f, true)
            };

            Assert.AreEqual(1, InteractionTargetSelector.SelectBestIndex(Vector3.zero, Vector3.forward, candidates));
        }

        [Test]
        public void SelectBestIndex_PrefersForwardFacingWhenSimilarDistance()
        {
            var candidates = new[]
            {
                new InteractableCandidate(new Vector3(0f, 0f, -1.5f), 3.0f, true),
                new InteractableCandidate(new Vector3(0f, 0f, 1.6f), 3.0f, true)
            };

            Assert.AreEqual(1, InteractionTargetSelector.SelectBestIndex(Vector3.zero, Vector3.forward, candidates));
        }

        [Test]
        public void DetectSurface_ReturnsExpectedZones()
        {
            Assert.AreEqual(FootstepSurface.WoodPier, PlayerFootstepAudio.DetectSurface(new Vector3(4.0f, 0.6f, 0f)));
            Assert.AreEqual(FootstepSurface.Cobblestone, PlayerFootstepAudio.DetectSurface(new Vector3(-2.0f, 0.6f, 0.5f)));
            Assert.AreEqual(FootstepSurface.Grass, PlayerFootstepAudio.DetectSurface(new Vector3(-8.0f, 0.6f, 4.0f)));
        }
    }
}
