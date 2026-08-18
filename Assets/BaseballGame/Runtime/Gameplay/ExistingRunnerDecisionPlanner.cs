using UnityEngine;

namespace PortfolioBaseball.Gameplay
{
    public readonly struct ExistingRunnerDecision
    {
        public readonly int BaseMask;
        public readonly int Runs;

        public ExistingRunnerDecision(
            int baseMask,
            int runs)
        {
            BaseMask = baseMask;
            Runs = runs;
        }
    }

    /// <summary>
    /// Resolves runners who were already on base when a hit began.
    /// Forced runners must vacate; non-forced runners only take an extra base
    /// when their ETA beats a possible defensive throw by a safety margin.
    /// </summary>
    public static class ExistingRunnerDecisionPlanner
    {
        private const float ExistingRunnerMargin = .10f;
        private const float DefensiveReadDelay = .38f;
        private const float ExistingRunnerStartDelay = .18f;

        public static ExistingRunnerDecision EvaluateSafeHit(
            int originalMask,
            BaseId batterSafeBase,
            Vector3 fielderPosition,
            float runnerSpeed,
            float throwSpeed,
            Vector3 home,
            Vector3 first,
            Vector3 second,
            Vector3 third,
            float ballInPlaySeconds = 0f)
        {
            int nextMask = 0;
            int runs = 0;

            // Lead runners first.
            for (int source = 3;
                 source >= 1;
                 source--)
            {
                if ((originalMask &
                     (1 << (source - 1))) == 0)
                    continue;

                int minimum =
                    IsForced(
                        originalMask,
                        batterSafeBase,
                        source)
                        ? source + 1
                        : source;

                int destination =
                    Mathf.Min(minimum, 4);

                // A normal hit does not allow an existing runner to skip an
                // arbitrary number of bases just because the fielder is far
                // away. Limit optional advancement to the hit's natural base
                // value: single=1, double=2, triple=3.
                int naturalAdvance =
                    Mathf.Clamp(
                        (int)batterSafeBase,
                        1,
                        3);

                int maximumDestination =
                    Mathf.Min(
                        4,
                        source + naturalAdvance);

                // Consider optional advancement one base at a time, but never
                // beyond the natural limit for this hit.
                for (int candidate =
                        destination + 1;
                     candidate <=
                        maximumDestination;
                     candidate++)
                {
                    float runnerSeconds =
                        EstimateRunnerSeconds(
                            source,
                            candidate,
                            runnerSpeed,
                            home,
                            first,
                            second,
                            third);

                    // Existing runners break on contact. By the time the
                    // defense actually fields the ball they have already been
                    // running for most of the ball-in-play interval.
                    float runningHeadStart =
                        Mathf.Max(
                            0f,
                            ballInPlaySeconds -
                            ExistingRunnerStartDelay);

                    runnerSeconds =
                        Mathf.Max(
                            .05f,
                            runnerSeconds -
                            runningHeadStart);

                    Vector3 target =
                        PositionForBase(
                            candidate,
                            home,
                            first,
                            second,
                            third);

                    float defenseSeconds =
                        DefensiveReadDelay +
                        BaseRunningDecisionPlanner
                            .EstimateDefensiveSeconds(
                                fielderPosition,
                                target,
                                throwSpeed);

                    if (defenseSeconds -
                        runnerSeconds >=
                        ExistingRunnerMargin)
                    {
                        destination = candidate;
                    }
                    else
                    {
                        break;
                    }
                }

                if (destination >= 4)
                    runs++;
                else
                    nextMask |=
                        1 << (destination - 1);
            }

            // Add batter-runner after lead runners have vacated the route.
            if ((int)batterSafeBase >= (int)BaseId.Third)
                nextMask |= 0b100;
            else if (batterSafeBase == BaseId.Second)
                nextMask |= 0b010;
            else
                nextMask |= 0b001;

            return new ExistingRunnerDecision(
                nextMask,
                runs);
        }

        private static bool IsForced(
            int mask,
            BaseId batterSafeBase,
            int source)
        {
            int batterBase =
                (int)batterSafeBase;

            if (source <= batterBase)
                return true;

            bool first =
                (mask & 0b001) != 0;
            bool second =
                (mask & 0b010) != 0;

            if (source == 2 &&
                first &&
                batterBase >= 1)
                return true;

            if (source == 3)
            {
                if (batterBase >= 2 &&
                    second)
                    return true;

                if (batterBase >= 1 &&
                    first &&
                    second)
                    return true;
            }

            return false;
        }

        private static float EstimateRunnerSeconds(
            int source,
            int destination,
            float runnerSpeed,
            Vector3 home,
            Vector3 first,
            Vector3 second,
            Vector3 third)
        {
            runnerSpeed =
                Mathf.Max(1f, runnerSpeed);

            float seconds = 0f;
            Vector3 from =
                PositionForBase(
                    source,
                    home,
                    first,
                    second,
                    third);

            for (int next = source + 1;
                 next <= destination;
                 next++)
            {
                Vector3 to =
                    PositionForBase(
                        next,
                        home,
                        first,
                        second,
                        third);

                seconds +=
                    HorizontalDistance(
                        from,
                        to) /
                    runnerSpeed;

                from = to;
            }

            return seconds;
        }

        private static Vector3 PositionForBase(
            int baseIndex,
            Vector3 home,
            Vector3 first,
            Vector3 second,
            Vector3 third)
        {
            return baseIndex switch
            {
                1 => first,
                2 => second,
                3 => third,
                _ => home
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
