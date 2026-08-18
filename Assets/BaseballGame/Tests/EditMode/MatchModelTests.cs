using NUnit.Framework;
using PortfolioBaseball.Core;
using PortfolioBaseball.Gameplay;

namespace PortfolioBaseball.Tests
{
    public sealed class MatchModelTests
    {
        [Test]
        public void ThreeStrikes_RecordOneOut_AndResetCount()
        {
            var model = new MatchModel(new GameSignals());

            model.AddStrike();
            model.AddStrike();
            model.AddStrike();

            Assert.AreEqual(1, model.Outs);
            Assert.AreEqual(0, model.Strikes);
            Assert.AreEqual(0, model.Balls);
        }

        [Test]
        public void FoulWithTwoStrikes_DoesNotStrikeOut()
        {
            var model = new MatchModel(new GameSignals());

            model.AddStrike();
            model.AddStrike();
            model.AddFoul();

            Assert.AreEqual(2, model.Strikes);
            Assert.AreEqual(0, model.Outs);
        }

        [Test]
        public void ThreeOuts_AdvanceTopToBottom_AndClearBases()
        {
            var model = new MatchModel(new GameSignals());
            model.RecordHit(1);

            model.RecordOut();
            model.RecordOut();
            model.RecordOut();

            Assert.IsFalse(model.IsTop);
            Assert.AreEqual(1, model.Inning);
            Assert.AreEqual(0, model.Outs);
            Assert.AreEqual(0, model.BaseMask);
        }

        [Test]
        public void LoadedBasesWalk_ScoresExactlyOneRun()
        {
            var model = new MatchModel(new GameSignals());

            model.RecordHit(1);
            model.RecordHit(1);
            model.RecordHit(1);
            model.AwardWalk();

            Assert.AreEqual(1, model.AwayScore);
            Assert.AreEqual(0b111, model.BaseMask);
        }

        [Test]
        public void HomeRun_ClearsBases_AndScoresAllRunnersPlusBatter()
        {
            var model = new MatchModel(new GameSignals());

            model.RecordHit(1);
            model.RecordHit(1);
            model.RecordHit(4);

            Assert.AreEqual(3, model.AwayScore);
            Assert.AreEqual(0, model.BaseMask);
        }
    }
}
