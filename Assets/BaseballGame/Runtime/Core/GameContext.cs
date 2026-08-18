using PortfolioBaseball.Gameplay;

namespace PortfolioBaseball.Core
{
    /// <summary>
    /// Small runtime context shared by state transitions.
    /// Keeps scene lookups and static mutable globals out of gameplay code.
    /// </summary>
    public sealed class GameContext
    {
        public MatchModel Match { get; }
        public PitchController Pitcher { get; }
        public BattingController Batter { get; }

        public GameContext(MatchModel match, PitchController pitcher, BattingController batter)
        {
            Match = match;
            Pitcher = pitcher;
            Batter = batter;
        }
    }
}
