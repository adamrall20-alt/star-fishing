using System.Collections.Generic;
using UnityEngine;

namespace StarFishing.World
{
    public readonly struct InteractableCandidate
    {
        public Vector3 Position { get; }
        public float Radius { get; }
        public bool IsActive { get; }

        public InteractableCandidate(Vector3 position, float radius, bool isActive = true)
        {
            Position = position;
            Radius = radius;
            IsActive = isActive;
        }
    }

    /// <summary>
    /// Pure C# proximity + facing-bias selector for nearby world interactables.
    /// </summary>
    public static class InteractionTargetSelector
    {
        private const float FacingBonusWeight = 0.35f;

        public static int SelectBestIndex(
            Vector3 origin,
            Vector3 forward,
            IReadOnlyList<InteractableCandidate> candidates)
        {
            if (candidates == null || candidates.Count == 0)
            {
                return -1;
            }

            Vector2 originXZ = new Vector2(origin.x, origin.z);
            Vector2 flatForward = new Vector2(forward.x, forward.z);
            bool hasForward = flatForward.sqrMagnitude > 0.0001f;
            if (hasForward)
            {
                flatForward.Normalize();
            }

            int bestIndex = -1;
            float bestScore = float.MaxValue;

            for (int i = 0; i < candidates.Count; i++)
            {
                InteractableCandidate c = candidates[i];
                if (!c.IsActive || c.Radius <= 0f) continue;

                Vector2 toTarget = new Vector2(c.Position.x, c.Position.z) - originXZ;
                float dist = toTarget.magnitude;
                if (dist > c.Radius) continue;

                float facingBonus = 0f;
                if (hasForward && dist > 0.001f)
                {
                    float dot = Vector2.Dot(flatForward, toTarget / dist);
                    facingBonus = FacingBonusWeight * Mathf.Clamp01(dot);
                }

                float score = dist - facingBonus;
                if (score < bestScore - 0.0001f)
                {
                    bestScore = score;
                    bestIndex = i;
                }
            }

            return bestIndex;
        }
    }
}
