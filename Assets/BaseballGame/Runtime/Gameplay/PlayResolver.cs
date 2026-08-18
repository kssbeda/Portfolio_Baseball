using PortfolioBaseball.Core;

namespace PortfolioBaseball.Gameplay
{
    public sealed class PlayResolver
    {
        private readonly MatchModel _match;
        private readonly GameSignals _signals;

        public PlayResolver(
            MatchModel match,
            GameSignals signals)
        {
            _match = match;
            _signals = signals;
        }

        public void ResolveTakenPitch(PitchResult result)
        {
            if (result.IsStrike)
            {
                bool strikeOut = _match.Strikes >= 2;
                _match.AddStrike();

                _signals.RaiseMessage(
                    strikeOut
                        ? GameTextKo.StrikeOut
                        : GameTextKo.CalledStrike);
            }
            else
            {
                _match.AddBall();
                _signals.RaiseMessage(GameTextKo.Ball);
            }
        }

        public void ResolveSwingMiss()
        {
            bool strikeOut = _match.Strikes >= 2;
            _match.AddStrike();

            _signals.RaiseMessage(
                strikeOut
                    ? GameTextKo.StrikeOut
                    : GameTextKo.SwingMiss);
        }

        public void ResolveBattedBall(
            BattedBallResult result)
        {
            switch (result.Outcome)
            {
                case BattedBallOutcome.Foul:
                    _match.AddFoul();
                    _signals.RaiseMessage(
                        GameTextKo.FoulBall);
                    break;

                case BattedBallOutcome.GroundOut:
                    _match.RecordOut();
                    _signals.RaiseMessage(
                        GameTextKo.GroundOut);
                    break;

                case BattedBallOutcome.FlyOut:
                    _match.RecordOut();
                    _signals.RaiseMessage(
                        GameTextKo.FlyOut);
                    break;

                case BattedBallOutcome.Single:
                    _match.RecordHit(1);
                    _signals.RaiseMessage(
                        GameTextKo.Single);
                    break;

                case BattedBallOutcome.Double:
                    _match.RecordHit(2);
                    _signals.RaiseMessage(
                        GameTextKo.Double);
                    break;

                case BattedBallOutcome.Triple:
                    _match.RecordHit(3);
                    _signals.RaiseMessage(
                        GameTextKo.Triple);
                    break;

                case BattedBallOutcome.HomeRun:
                    _match.RecordHit(4);
                    _signals.RaiseMessage(
                        GameTextKo.HomeRun);
                    break;
            }
        }
    }
}
