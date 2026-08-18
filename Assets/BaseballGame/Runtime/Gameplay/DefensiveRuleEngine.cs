namespace PortfolioBaseball.Gameplay
{
    public enum ForcePlayType
    {
        None,
        ForceAtFirst,
        ForceAtSecond,
        ForceAtThird,
        ForceAtHome
    }

    public readonly struct ForcePlayDecision
    {
        public readonly ForcePlayType Type;
        public readonly BaseId TargetBase;

        public ForcePlayDecision(ForcePlayType type, BaseId targetBase)
        {
            Type = type;
            TargetBase = targetBase;
        }
    }

    /// <summary>
    /// Pure C# decision layer for force-play priorities.
    /// Keeps baseball rules outside fielder movement/animation code.
    /// </summary>
    public static class DefensiveRuleEngine
    {
        public static ForcePlayDecision SelectPrimaryForcePlay(int baseMask, int outs)
        {
            bool first = (baseMask & 0b001) != 0;
            bool second = (baseMask & 0b010) != 0;
            bool third = (baseMask & 0b100) != 0;

            if (first && second && third)
                return new ForcePlayDecision(ForcePlayType.ForceAtHome, BaseId.Home);

            if (first && second)
                return new ForcePlayDecision(ForcePlayType.ForceAtThird, BaseId.Third);

            if (first)
                return new ForcePlayDecision(ForcePlayType.ForceAtSecond, BaseId.Second);

            return new ForcePlayDecision(ForcePlayType.ForceAtFirst, BaseId.First);
        }

        public static bool CanAttemptDoublePlay(int baseMask, int outs)
        {
            if (outs >= 2)
                return false;

            return (baseMask & 0b001) != 0;
        }
    }
}
