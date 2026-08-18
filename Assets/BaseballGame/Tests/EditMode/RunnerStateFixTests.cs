using NUnit.Framework;
using PortfolioBaseball.Gameplay;
using UnityEngine;

namespace PortfolioBaseball.Tests
{
    public sealed class RunnerStateFixTests
    {
        private static readonly Vector3 Home =
            Vector3.zero;
        private static readonly Vector3 First =
            new Vector3(27.43f, 0f, 0f);
        private static readonly Vector3 Second =
            new Vector3(27.43f, 0f, 27.43f);
        private static readonly Vector3 Third =
            new Vector3(0f, 0f, 27.43f);

        [Test]
        public void Single_WithRunnerOnFirst_MovesRunnerToSecond()
        {
            ExistingRunnerDecision result =
                ExistingRunnerDecisionPlanner.EvaluateSafeHit(
                    0b001,
                    BaseId.First,
                    new Vector3(0f, 0f, 45f),
                    7f,
                    28f,
                    Home,
                    First,
                    Second,
                    Third);

            Assert.AreEqual(
                0b011,
                result.BaseMask);

            Assert.AreEqual(
                0,
                result.Runs);
        }

        [Test]
        public void Single_WithRunnerOnSecond_DoesNotSkipPastHome()
        {
            ExistingRunnerDecision result =
                ExistingRunnerDecisionPlanner.EvaluateSafeHit(
                    0b010,
                    BaseId.First,
                    new Vector3(0f, 0f, 45f),
                    7f,
                    28f,
                    Home,
                    First,
                    Second,
                    Third);

            Assert.AreEqual(
                0b101,
                result.BaseMask);

            Assert.AreEqual(
                0,
                result.Runs);
        }

        [Test]
        public void Double_WithRunnerOnSecond_DeepBall_CanScore()
        {
            ExistingRunnerDecision result =
                ExistingRunnerDecisionPlanner.EvaluateSafeHit(
                    0b010,
                    BaseId.Second,
                    new Vector3(0f, 0f, 70f),
                    5.6f,
                    28f,
                    Home,
                    First,
                    Second,
                    Third,
                    3.2f);

            Assert.AreEqual(
                1,
                result.Runs);

            Assert.AreEqual(
                0b010,
                result.BaseMask);
        }
    }
}
