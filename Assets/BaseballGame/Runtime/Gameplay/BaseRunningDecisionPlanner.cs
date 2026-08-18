using UnityEngine;

namespace PortfolioBaseball.Gameplay
{
    public readonly struct BaseRunningDecision
    {
        public readonly BaseId Destination;
        public readonly float RunnerArrivalTime;
        public readonly float DefensiveArrivalTime;
        public readonly float SafetyMarginSeconds;

        public BaseRunningDecision(
            BaseId destination,
            float runnerArrivalTime,
            float defensiveArrivalTime,
            float safetyMarginSeconds)
        {
            Destination = destination;
            RunnerArrivalTime = runnerArrivalTime;
            DefensiveArrivalTime = defensiveArrivalTime;
            SafetyMarginSeconds = safetyMarginSeconds;
        }
    }

    /// <summary>
    /// Pure runner-risk policy used after a defender actually fields the ball.
    /// The runner takes the farthest base whose ETA beats the defense by the
    /// configured safety margin. Long throws include a cutoff-transfer estimate.
    /// </summary>
    public static class BaseRunningDecisionPlanner
    {
        public const float ConservativeMargin = .20f;
        public const float CutoffDistance = 38f;
        public const float CutoffTransferSeconds = .12f;

        public static BaseRunningDecision EvaluateBatterRunner(
            Vector3 runnerPosition,
            BaseId currentBase,
            float runnerSpeed,
            Vector3 firstBase,
            Vector3 secondBase,
            Vector3 thirdBase,
            Vector3 fielderPosition,
            float throwSpeed)
        {
            runnerSpeed = Mathf.Max(1f, runnerSpeed);
            throwSpeed = Mathf.Max(1f, throwSpeed);

            BaseId minimum =
                (int)currentBase < (int)BaseId.First
                    ? BaseId.First
                    : currentBase;

            BaseRunningDecision best =
                new BaseRunningDecision(
                    minimum,
                    Time.time,
                    float.PositiveInfinity,
                    float.PositiveInfinity);

            for (int candidateIndex =
                    Mathf.Max(1, (int)currentBase + 1);
                 candidateIndex <= 3;
                 candidateIndex++)
            {
                BaseId candidate =
                    (BaseId)candidateIndex;

                float runnerArrival =
                    Time.time +
                    EstimateRunnerSeconds(
                        runnerPosition,
                        currentBase,
                        candidate,
                        runnerSpeed,
                        firstBase,
                        secondBase,
                        thirdBase);

                Vector3 basePosition =
                    GetBasePosition(
                        candidate,
                        firstBase,
                        secondBase,
                        thirdBase);

                float defenseArrival =
                    Time.time +
                    EstimateDefensiveSeconds(
                        fielderPosition,
                        basePosition,
                        throwSpeed);

                float safety =
                    defenseArrival -
                    runnerArrival;

                if (safety >= ConservativeMargin)
                {
                    best =
                        new BaseRunningDecision(
                            candidate,
                            runnerArrival,
                            defenseArrival,
                            safety);
                }
                else
                {
                    // If the next base is no longer safely available, do not
                    // consider even farther bases.
                    break;
                }
            }

            // Batter-runner cannot simply stop before first.
            if (currentBase == BaseId.Home &&
                (int)best.Destination < (int)BaseId.First)
            {
                best =
                    new BaseRunningDecision(
                        BaseId.First,
                        best.RunnerArrivalTime,
                        best.DefensiveArrivalTime,
                        best.SafetyMarginSeconds);
            }

            return best;
        }

        public static float EstimateDefensiveSeconds(
            Vector3 from,
            Vector3 target,
            float throwSpeed)
        {
            float distance =
                HorizontalDistance(
                    from,
                    target);

            float directSeconds =
                distance /
                Mathf.Max(1f, throwSpeed);

            if (distance <= CutoffDistance)
                return directSeconds;

            // Approximate the same 60% cutoff geometry used by CutoffPlayPlanner.
            float firstLeg =
                distance * .60f /
                throwSpeed;

            float secondLeg =
                distance * .40f /
                (throwSpeed * 1.08f);

            return
                firstLeg +
                CutoffTransferSeconds +
                secondLeg;
        }

        private static float EstimateRunnerSeconds(
            Vector3 runnerPosition,
            BaseId currentBase,
            BaseId destination,
            float runnerSpeed,
            Vector3 firstBase,
            Vector3 secondBase,
            Vector3 thirdBase)
        {
            Vector3 from = runnerPosition;
            float seconds = 0f;

            int firstCandidate =
                Mathf.Max(
                    1,
                    (int)currentBase + 1);

            for (int baseIndex =
                    firstCandidate;
                 baseIndex <=
                    (int)destination;
                 baseIndex++)
            {
                Vector3 target =
                    GetBasePosition(
                        (BaseId)baseIndex,
                        firstBase,
                        secondBase,
                        thirdBase);

                seconds +=
                    HorizontalDistance(
                        from,
                        target) /
                    runnerSpeed;

                from = target;
            }

            return seconds;
        }

        private static Vector3 GetBasePosition(
            BaseId baseId,
            Vector3 firstBase,
            Vector3 secondBase,
            Vector3 thirdBase)
        {
            return baseId switch
            {
                BaseId.Second => secondBase,
                BaseId.Third => thirdBase,
                _ => firstBase
            };
        }

        private static float HorizontalDistance(
            Vector3 a,
            Vector3 b)
        {
            a.y = 0f;
            b.y = 0f;
            return Vector3.Distance(a, b);
        }
    }
}
