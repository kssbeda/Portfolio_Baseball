using System;

namespace PortfolioBaseball.Gameplay
{
    public readonly struct MultiRunnerAdvanceResult
    {
        public readonly int BaseMask;
        public readonly int Runs;
        public readonly int OutsAdded;
        public readonly BaseId PriorityThrowBase;
        public readonly bool ForcePlay;

        public MultiRunnerAdvanceResult(
            int baseMask,
            int runs,
            int outsAdded,
            BaseId priorityThrowBase,
            bool forcePlay)
        {
            BaseMask = baseMask;
            Runs = runs;
            OutsAdded = outsAdded;
            PriorityThrowBase = priorityThrowBase;
            ForcePlay = forcePlay;
        }
    }

    /// <summary>
    /// Deterministic baseball base-running rules for a ball put in play.
    /// Visual runners can consume the same plan later; MatchModel uses it now
    /// so existing runners no longer disappear or advance by a batter-only rule.
    /// </summary>
    public static class MultiRunnerPlayPlanner
    {
        public static MultiRunnerAdvanceResult ResolveHit(
            int currentMask,
            int batterBases)
        {
            batterBases = Math.Max(1, Math.Min(4, batterBases));

            int nextMask = 0;
            int runs = 0;

            // Lead runners resolve first to avoid overwriting a trailing runner.
            for (int source = 2; source >= 0; source--)
            {
                if ((currentMask & (1 << source)) == 0)
                    continue;

                int destination = source + 1 + batterBases;

                if (destination >= 4)
                    runs++;
                else
                    nextMask |= 1 << (destination - 1);
            }

            if (batterBases >= 4)
                runs++;
            else
                nextMask |= 1 << (batterBases - 1);

            return new MultiRunnerAdvanceResult(
                nextMask,
                runs,
                0,
                BaseId.First,
                false);
        }

        public static BaseId ChooseForceTarget(
            int currentMask)
        {
            bool first = (currentMask & 0b001) != 0;
            bool second = (currentMask & 0b010) != 0;
            bool third = (currentMask & 0b100) != 0;

            // Bases loaded creates a real force at home.
            if (first && second && third)
                return BaseId.Home;

            if (first && second)
                return BaseId.Third;

            if (first)
                return BaseId.Second;

            return BaseId.First;
        }

        public static int BaseMaskAfterLeadForceOut(
            int currentMask,
            BaseId forceBase,
            bool batterSafeAtFirst)
        {
            bool first = (currentMask & 0b001) != 0;
            bool second = (currentMask & 0b010) != 0;
            bool third = (currentMask & 0b100) != 0;

            if (forceBase == BaseId.Home &&
                first && second && third)
            {
                // Runner from third is out at home. All trailing forced runners
                // advance one base; batter may still be retired on the relay.
                third = true;
                second = true;
                first = batterSafeAtFirst;
            }
            else if (forceBase == BaseId.Third &&
                first && second)
            {
                // Runner from second is out at third. Runner from first
                // continues to second; non-forced runner on third holds.
                second = true;
                first = batterSafeAtFirst;
            }
            else if (forceBase == BaseId.Second &&
                     first)
            {
                // Runner from first is out at second.
                second = false;
                first = batterSafeAtFirst;
            }
            else
            {
                first = batterSafeAtFirst;
            }

            return
                (first ? 0b001 : 0) |
                (second ? 0b010 : 0) |
                (third ? 0b100 : 0);
        }

        public static bool HasForceAt(
            int currentMask,
            BaseId target)
        {
            return target switch
            {
                BaseId.First => true, // batter-runner
                BaseId.Second => (currentMask & 0b001) != 0,
                BaseId.Third =>
                    (currentMask & 0b011) == 0b011,
                BaseId.Home =>
                    (currentMask & 0b111) == 0b111,
                _ => false
            };
        }
    }
}
