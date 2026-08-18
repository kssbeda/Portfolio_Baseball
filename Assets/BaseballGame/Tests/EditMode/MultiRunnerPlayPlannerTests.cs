using NUnit.Framework;
using PortfolioBaseball.Gameplay;

namespace PortfolioBaseball.Tests
{
    public sealed class MultiRunnerPlayPlannerTests
    {
        [Test]
        public void Single_WithRunnerOnFirst_ProducesFirstAndSecond()
        {
            MultiRunnerAdvanceResult result =
                MultiRunnerPlayPlanner.ResolveHit(
                    0b001,
                    1);

            Assert.AreEqual(0b011, result.BaseMask);
            Assert.AreEqual(0, result.Runs);
        }

        [Test]
        public void Double_WithRunnerOnFirst_ScoresLeadRunner()
        {
            MultiRunnerAdvanceResult result =
                MultiRunnerPlayPlanner.ResolveHit(
                    0b001,
                    2);

            Assert.AreEqual(0b010, result.BaseMask);
            Assert.AreEqual(1, result.Runs);
        }

        [Test]
        public void Double_WithRunnersFirstSecond_ScoresBoth()
        {
            MultiRunnerAdvanceResult result =
                MultiRunnerPlayPlanner.ResolveHit(
                    0b011,
                    2);

            Assert.AreEqual(0b010, result.BaseMask);
            Assert.AreEqual(2, result.Runs);
        }

        [Test]
        public void ForceTarget_RunnerFirst_IsSecond()
        {
            Assert.AreEqual(
                BaseId.Second,
                MultiRunnerPlayPlanner.ChooseForceTarget(0b001));
        }

        [Test]
        public void ForceTarget_RunnersFirstSecond_IsThird()
        {
            Assert.AreEqual(
                BaseId.Third,
                MultiRunnerPlayPlanner.ChooseForceTarget(0b011));
        }

        [Test]
        public void LeadForceAtSecond_BatterSafe_LeavesRunnerFirst()
        {
            int mask =
                MultiRunnerPlayPlanner.BaseMaskAfterLeadForceOut(
                    0b001,
                    BaseId.Second,
                    true);

            Assert.AreEqual(0b001, mask);
        }

        [Test]
        public void LeadForceAtThird_BatterSafe_KeepsThirdAndAdvancesFirstRunner()
        {
            int mask =
                MultiRunnerPlayPlanner.BaseMaskAfterLeadForceOut(
                    0b111,
                    BaseId.Third,
                    true);

            Assert.AreEqual(0b111, mask);
        }
    }
}
