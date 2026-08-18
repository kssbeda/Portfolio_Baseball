using PortfolioBaseball.Data;
using UnityEngine;

namespace PortfolioBaseball.Gameplay
{
    /// <summary>
    /// Deterministic analytic pitch trajectory.
    /// Start and target are exact; pitch break exists only between them.
    /// </summary>
    public static class PitchTrajectoryModel
    {
        public static float CalculateDuration(
            Vector3 start,
            Vector3 target,
            float speed)
        {
            return Vector3.Distance(start, target) /
                   Mathf.Max(1f, speed);
        }

        public static Vector3 Evaluate(
            Vector3 start,
            Vector3 target,
            PitchDefinition definition,
            float normalizedTime)
        {
            float t = Mathf.Clamp01(normalizedTime);
            Vector3 basePosition =
                Vector3.LerpUnclamped(start, target, t);

            if (definition == null)
                return basePosition;

            // Zero at release and plate crossing, strongest in the middle/late
            // part of the flight. This preserves exact target accuracy.
            float envelope =
                Mathf.Sin(Mathf.PI * t);

            float lateBias =
                Mathf.SmoothStep(
                    .35f,
                    1f,
                    Mathf.InverseLerp(.15f, .82f, t));

            float breakWeight =
                envelope * lateBias;

            Vector3 breakOffset =
                new Vector3(
                    definition.Break.x,
                    definition.Break.y,
                    0f) *
                breakWeight;

            // Subtle visual drop. It also vanishes at both endpoints, so it can
            // never change the selected plate destination.
            float dropWeight =
                Mathf.Sin(Mathf.PI * t) *
                Mathf.SmoothStep(0f, 1f, t);

            Vector3 visualDrop =
                Vector3.down *
                (.09f * dropWeight);

            return basePosition +
                   breakOffset +
                   visualDrop;
        }
    }
}
