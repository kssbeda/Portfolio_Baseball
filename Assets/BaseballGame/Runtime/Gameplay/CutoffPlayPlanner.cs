using UnityEngine;

namespace PortfolioBaseball.Gameplay
{
    public readonly struct CutoffDecision
    {
        public readonly bool UseCutoff;
        public readonly Vector3 CutoffPoint;
        public readonly BaseId TargetBase;

        public CutoffDecision(
            bool useCutoff,
            Vector3 cutoffPoint,
            BaseId targetBase)
        {
            UseCutoff = useCutoff;
            CutoffPoint = cutoffPoint;
            TargetBase = targetBase;
        }
    }

    /// <summary>
    /// Pure defensive decision policy. Long outfield throws use a cutoff man
    /// positioned on the fielder-to-base line. Short throws stay direct.
    /// </summary>
    public static class CutoffPlayPlanner
    {
        public static CutoffDecision Evaluate(
            Vector3 fielderPosition,
            Vector3 targetPosition,
            BaseId targetBase,
            float directThrowThreshold = 38f)
        {
            Vector3 from = fielderPosition;
            Vector3 to = targetPosition;
            from.y = 0f;
            to.y = 0f;

            float distance =
                Vector3.Distance(from, to);

            if (distance <= directThrowThreshold)
            {
                return new CutoffDecision(
                    false,
                    Vector3.zero,
                    targetBase);
            }

            // Put the cutoff roughly 60% of the way from the outfielder toward
            // the destination, but keep him away from the receiving base.
            Vector3 cutoff =
                Vector3.Lerp(from, to, .60f);

            return new CutoffDecision(
                true,
                cutoff,
                targetBase);
        }
    }
}
