namespace PortfolioBaseball.Gameplay
{
    public readonly struct TagUpPlan
    {
        public readonly bool AttemptAdvance;
        public readonly BaseId SourceBase;
        public readonly bool ScoresOnSuccess;

        public TagUpPlan(
            bool attemptAdvance,
            BaseId sourceBase,
            bool scoresOnSuccess)
        {
            AttemptAdvance = attemptAdvance;
            SourceBase = sourceBase;
            ScoresOnSuccess = scoresOnSuccess;
        }
    }

    /// <summary>
    /// Pure baseball rule policy for sacrifice-fly/tag-up decisions.
    /// Conservative arcade realism: only a runner on third attempts home
    /// on a sufficiently deep fly ball. This avoids fake automatic scoring.
    /// </summary>
    public static class TagUpPlayPlanner
    {
        public static TagUpPlan Evaluate(
            int baseMask,
            int outsBeforeCatch,
            float catchDistanceFromHome)
        {
            bool runnerOnThird =
                (baseMask & 0b100) != 0;

            bool canTag =
                runnerOnThird &&
                outsBeforeCatch < 2 &&
                catchDistanceFromHome >= 38f;

            return new TagUpPlan(
                canTag,
                BaseId.Third,
                canTag);
        }

        public static int MaskAfterThirdRunnerScores(
            int baseMask)
        {
            return baseMask & ~0b100;
        }
    }
}
