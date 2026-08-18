using UnityEngine;

namespace PortfolioBaseball.Gameplay
{
    public enum OutMechanic
    {
        None,
        Force,
        Tag,
        Rundown
    }

    public readonly struct TagPlayDecision
    {
        public readonly OutMechanic Mechanic;
        public readonly bool Out;
        public readonly bool Retreat;
        public readonly BaseId RetreatBase;
        public readonly float TimeDifference;

        public TagPlayDecision(
            OutMechanic mechanic,
            bool isOut,
            bool retreat,
            BaseId retreatBase,
            float timeDifference)
        {
            Mechanic = mechanic;
            Out = isOut;
            Retreat = retreat;
            RetreatBase = retreatBase;
            TimeDifference = timeDifference;
        }
    }

    /// <summary>
    /// Separates force outs from tag plays. A non-forced runner is not out just
    /// because the ball reaches the next base first. If the defense is waiting
    /// well ahead of the runner, the runner retreats and a rundown can begin.
    /// </summary>
    public static class TagAndRundownPlanner
    {
        public const float TagWindowSeconds = .18f;
        public const float RetreatThresholdSeconds = .55f;

        public static TagPlayDecision Evaluate(
            BaseId currentBase,
            BaseId targetBase,
            bool forceAtTarget,
            float runnerArrivalTime,
            float ballArrivalTime)
        {
            float ballLead =
                runnerArrivalTime -
                ballArrivalTime;

            if (forceAtTarget)
            {
                return new TagPlayDecision(
                    OutMechanic.Force,
                    ballLead >= -.08f,
                    false,
                    currentBase,
                    ballLead);
            }

            // A non-forced runner may turn back if the defender is waiting far
            // enough ahead. In a closer play the receiver can step off the bag
            // and apply a tag as the runner arrives.
            if (ballLead >=
                RetreatThresholdSeconds)
            {
                return new TagPlayDecision(
                    OutMechanic.Rundown,
                    false,
                    true,
                    currentBase,
                    ballLead);
            }

            if (ballLead >= -TagWindowSeconds)
            {
                return new TagPlayDecision(
                    OutMechanic.Tag,
                    true,
                    false,
                    currentBase,
                    ballLead);
            }

            return new TagPlayDecision(
                OutMechanic.None,
                false,
                false,
                targetBase,
                ballLead);
        }

        public static bool ResolveRundownTag(
            float runnerSecondsToSafeBase,
            float ballSecondsToSafeBase)
        {
            // Defense must beat the runner with enough time to receive and tag.
            return
                ballSecondsToSafeBase +
                TagWindowSeconds <=
                runnerSecondsToSafeBase;
        }
    }
}
