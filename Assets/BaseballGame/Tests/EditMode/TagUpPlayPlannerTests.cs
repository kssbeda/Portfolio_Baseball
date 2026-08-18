using NUnit.Framework;
using PortfolioBaseball.Gameplay;

namespace PortfolioBaseball.Tests
{
    public sealed class TagUpPlayPlannerTests
    {
        [Test]
        public void DeepFly_RunnerThird_LessThanTwoOuts_AttemptsHome()
        {
            TagUpPlan plan =
                TagUpPlayPlanner.Evaluate(
                    0b100,
                    1,
                    55f);

            Assert.IsTrue(plan.AttemptAdvance);
            Assert.IsTrue(plan.ScoresOnSuccess);
        }

        [Test]
        public void ShallowFly_RunnerThird_Holds()
        {
            TagUpPlan plan =
                TagUpPlayPlanner.Evaluate(
                    0b100,
                    1,
                    25f);

            Assert.IsFalse(plan.AttemptAdvance);
        }

        [Test]
        public void TwoOuts_NoTagUpAttempt()
        {
            TagUpPlan plan =
                TagUpPlayPlanner.Evaluate(
                    0b100,
                    2,
                    60f);

            Assert.IsFalse(plan.AttemptAdvance);
        }

        [Test]
        public void SuccessfulTagUp_RemovesThirdRunner()
        {
            Assert.AreEqual(
                0b001,
                TagUpPlayPlanner.MaskAfterThirdRunnerScores(
                    0b101));
        }
    }
}
