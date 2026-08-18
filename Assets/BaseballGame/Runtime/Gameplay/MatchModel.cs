using PortfolioBaseball.Core;

namespace PortfolioBaseball.Gameplay
{
    /// <summary>
    /// Pure C# baseball domain model.
    /// Base occupancy uses a 3-bit mask: bit0=1B, bit1=2B, bit2=3B.
    /// No Unity dependency => fast EditMode tests and deterministic rule validation.
    /// </summary>
    public sealed class MatchModel
    {
        private readonly GameSignals _signals;

        public int Inning { get; private set; } = 1;
        public bool IsTop { get; private set; } = true;
        public int Outs { get; private set; }
        public int Balls { get; private set; }
        public int Strikes { get; private set; }
        public int AwayScore { get; private set; }
        public int HomeScore { get; private set; }
        public int BaseMask { get; private set; }

        public MatchModel(GameSignals signals)
        {
            _signals = signals;
        }

        public void AddBall()
        {
            Balls++;
            if (Balls >= 4)
            {
                AwardWalk();
                return;
            }

            PublishCount();
        }

        public void AddStrike()
        {
            Strikes++;
            if (Strikes >= 3)
            {
                RecordOut();
                return;
            }

            PublishCount();
        }

        public void AddFoul()
        {
            if (Strikes < 2)
                Strikes++;

            PublishCount();
        }

        public void AwardWalk()
        {
            // Only forced runners advance.
            bool first = (BaseMask & 0b001) != 0;
            bool second = (BaseMask & 0b010) != 0;
            bool third = (BaseMask & 0b100) != 0;

            int runs = first && second && third ? 1 : 0;

            if (first && second)
                third = true;
            if (first)
                second = true;
            first = true;

            BaseMask = (first ? 0b001 : 0) |
                       (second ? 0b010 : 0) |
                       (third ? 0b100 : 0);

            AddRuns(runs);
            ResetCount();
            PublishAll();
        }

        public void RecordHit(int bases)
        {
            if (bases < 1) bases = 1;
            if (bases > 4) bases = 4;

            int runs = 0;
            int nextMask = 0;

            for (int baseIndex = 0; baseIndex < 3; baseIndex++)
            {
                if ((BaseMask & (1 << baseIndex)) == 0)
                    continue;

                int destination = baseIndex + bases;
                if (destination >= 3)
                    runs++;
                else
                    nextMask |= 1 << destination;
            }

            if (bases >= 4)
                runs++;
            else
                nextMask |= 1 << (bases - 1);

            BaseMask = nextMask;
            AddRuns(runs);
            ResetCount();
            PublishAll();
        }

        public void ApplyResolvedHit(
            int nextBaseMask,
            int runs)
        {
            BaseMask = nextBaseMask & 0b111;
            AddRuns(runs);
            ResetCount();
            PublishAll();
        }

        public void ApplySacrificeFly(
            int nextBaseMask,
            int runs)
        {
            BaseMask = nextBaseMask & 0b111;
            Outs++;
            AddRuns(runs);
            ResetCount();

            if (Outs >= 3)
            {
                AdvanceHalfInning();
                return;
            }

            PublishAll();
        }

        public void ApplyResolvedOut(
            int nextBaseMask,
            int outsAdded = 1)
        {
            BaseMask = nextBaseMask & 0b111;
            Outs += System.Math.Max(1, outsAdded);
            ResetCount();

            if (Outs >= 3)
            {
                AdvanceHalfInning();
                return;
            }

            PublishAll();
        }

        public void RecordOut()
        {
            Outs++;
            ResetCount();

            if (Outs >= 3)
            {
                AdvanceHalfInning();
                return;
            }

            PublishCount();
        }

        public void ResetCount()
        {
            Balls = 0;
            Strikes = 0;
        }

        private void AddRuns(int amount)
        {
            if (amount <= 0) return;

            if (IsTop) AwayScore += amount;
            else HomeScore += amount;

            _signals.RaiseScore(HomeScore, AwayScore, Inning);
        }

        private void AdvanceHalfInning()
        {
            Outs = 0;
            BaseMask = 0;
            ResetCount();

            if (IsTop)
            {
                IsTop = false;
            }
            else
            {
                IsTop = true;
                Inning++;
            }

            _signals.RaiseInning(Inning, IsTop);
            PublishAll();
        }

        private void PublishCount() =>
            _signals.RaiseCount(Balls, Strikes, Outs);

        private void PublishAll()
        {
            _signals.RaiseCount(Balls, Strikes, Outs);
            _signals.RaiseBases(BaseMask);
        }
    }
}
