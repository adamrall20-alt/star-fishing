using System;
using UnityEngine;

namespace StarFishing.Fishing
{
    /// <summary>
    /// Immutable result of probing the shoreline around the player for a valid open-water cast span.
    /// </summary>
    public readonly struct WaterCastSolution
    {
        public readonly bool CanFish;
        public readonly Vector3 CastDirection;
        public readonly Vector3 WaterMinPoint;
        public readonly Vector3 WaterMaxPoint;
        public readonly float DistanceToWaterEdge;

        public WaterCastSolution(
            bool canFish,
            Vector3 castDirection,
            Vector3 waterMinPoint,
            Vector3 waterMaxPoint,
            float distanceToWaterEdge)
        {
            CanFish = canFish;
            CastDirection = castDirection;
            WaterMinPoint = waterMinPoint;
            WaterMaxPoint = waterMaxPoint;
            DistanceToWaterEdge = distanceToWaterEdge;
        }
    }

    /// <summary>
    /// Pure, deterministic shoreline solver that determines whether the player can fish from
    /// any walkable spot along a pier or island coast, resolving an open-water cast span
    /// (preferring the player's facing direction, or auto-snapping to the nearest open water).
    /// </summary>
    public static class ShorelineFishingSolver
    {
        public const float DefaultWaterSurfaceY = 0.05f;
        public const float DefaultMaxEdgeReach = 4.2f;
        public const float DefaultMinCastDistance = 3.5f;
        public const float DefaultMaxCastDistance = 9.5f;
        public const int DefaultRadialDirectionCount = 16;

        private const float EdgeProbeStart = 0.8f;
        private const float EdgeProbeStep = 0.35f;
        private const float MinClearancePastEdge = 1.35f;
        private const float MinCastSpanLength = 2.5f;
        private const int CastSpanSampleCount = 5;

        /// <summary>
        /// Attempts to find a valid open-water cast span from <paramref name="playerPos"/>.
        /// First checks <paramref name="playerForward"/>; if that direction does not lead to
        /// open water within <paramref name="maxEdgeReach"/>, scans radially to find the
        /// nearest open-water direction.
        /// </summary>
        public static bool TryFindWaterCastSpan(
            Vector3 playerPos,
            Vector3 playerForward,
            Func<Vector3, bool> isLand,
            out WaterCastSolution solution,
            float waterSurfaceY = DefaultWaterSurfaceY,
            float maxEdgeReach = DefaultMaxEdgeReach,
            float minCastDistance = DefaultMinCastDistance,
            float maxCastDistance = DefaultMaxCastDistance,
            int radialDirectionCount = DefaultRadialDirectionCount)
        {
            solution = default;
            if (isLand == null) return false;

            Vector3 forward = new Vector3(playerForward.x, 0f, playerForward.z);
            forward = forward.sqrMagnitude > 0.0001f ? forward.normalized : Vector3.right;

            // 1. Prefer the player's current facing direction if it looks out over open water.
            if (TryEvaluateDirection(
                playerPos, forward, isLand, waterSurfaceY, maxEdgeReach, minCastDistance, maxCastDistance,
                out WaterCastSolution forwardSolution))
            {
                solution = forwardSolution;
                return true;
            }

            // 2. Otherwise scan radially to auto-face the nearest open water edge.
            int count = Mathf.Max(8, radialDirectionCount);
            bool foundAny = false;
            WaterCastSolution best = default;
            float bestAlignment = -2f;

            for (int i = 0; i < count; i++)
            {
                float angleRad = (i * Mathf.PI * 2f) / count;
                Vector3 dir = new Vector3(Mathf.Cos(angleRad), 0f, Mathf.Sin(angleRad));

                if (!TryEvaluateDirection(
                    playerPos, dir, isLand, waterSurfaceY, maxEdgeReach, minCastDistance, maxCastDistance,
                    out WaterCastSolution candidate))
                {
                    continue;
                }

                float alignment = Vector3.Dot(dir, forward);
                if (!foundAny)
                {
                    foundAny = true;
                    best = candidate;
                    bestAlignment = alignment;
                }
                else
                {
                    float edgeDelta = candidate.DistanceToWaterEdge - best.DistanceToWaterEdge;
                    // Prefer the nearest water edge; tie-break by closest angular alignment to playerForward.
                    if (edgeDelta < -0.15f || (Mathf.Abs(edgeDelta) <= 0.15f && alignment > bestAlignment))
                    {
                        best = candidate;
                        bestAlignment = alignment;
                    }
                }
            }

            if (foundAny)
            {
                solution = best;
                return true;
            }

            return false;
        }

        private static bool TryEvaluateDirection(
            Vector3 playerPos,
            Vector3 dir,
            Func<Vector3, bool> isLand,
            float waterSurfaceY,
            float maxEdgeReach,
            float minCastDistance,
            float maxCastDistance,
            out WaterCastSolution solution)
        {
            solution = default;

            // Locate where open water begins along this ray within maxEdgeReach.
            float edgeDist = -1f;
            for (float d = EdgeProbeStart; d <= maxEdgeReach + 0.001f; d += EdgeProbeStep)
            {
                float clampedD = Mathf.Min(d, maxEdgeReach);
                Vector3 probe = new Vector3(playerPos.x + dir.x * clampedD, waterSurfaceY, playerPos.z + dir.z * clampedD);
                if (!isLand(probe))
                {
                    edgeDist = clampedD;
                    break;
                }
            }

            if (edgeDist < 0f)
            {
                return false;
            }

            // Ensure water stays clear immediately past the detected edge.
            Vector3 nearWaterCheck = new Vector3(
                playerPos.x + dir.x * (edgeDist + 0.5f),
                waterSurfaceY,
                playerPos.z + dir.z * (edgeDist + 0.5f));
            if (isLand(nearWaterCheck))
            {
                return false;
            }

            float castMinDist = Mathf.Max(minCastDistance, edgeDist + MinClearancePastEdge);
            float castMaxDist = Mathf.Max(maxCastDistance, castMinDist + MinCastSpanLength);

            // Verify every sample along the cast landing span is over open water (not crossing a pier or landmass).
            for (int i = 0; i < CastSpanSampleCount; i++)
            {
                float t = CastSpanSampleCount > 1 ? (float)i / (CastSpanSampleCount - 1) : 0f;
                float sampleDist = Mathf.Lerp(castMinDist, castMaxDist, t);
                Vector3 samplePoint = new Vector3(
                    playerPos.x + dir.x * sampleDist,
                    waterSurfaceY,
                    playerPos.z + dir.z * sampleDist);

                if (isLand(samplePoint))
                {
                    return false;
                }
            }

            Vector3 minPoint = new Vector3(
                playerPos.x + dir.x * castMinDist,
                waterSurfaceY,
                playerPos.z + dir.z * castMinDist);
            Vector3 maxPoint = new Vector3(
                playerPos.x + dir.x * castMaxDist,
                waterSurfaceY,
                playerPos.z + dir.z * castMaxDist);

            solution = new WaterCastSolution(true, dir, minPoint, maxPoint, edgeDist);
            return true;
        }
    }
}
