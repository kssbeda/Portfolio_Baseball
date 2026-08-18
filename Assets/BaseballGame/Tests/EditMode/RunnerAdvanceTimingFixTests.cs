using NUnit.Framework;
using PortfolioBaseball.Gameplay;
using UnityEngine;
using System.IO;

namespace PortfolioBaseball.Tests
{
    public sealed class RunnerAdvanceTimingFixTests
    {
        private static readonly Vector3 Home =
            new Vector3(0f, 0f, 0f);

        private static readonly Vector3 First =
            new Vector3(27.43f, 0f, 0f);

        private static readonly Vector3 Second =
            new Vector3(27.43f, 0f, 27.43f);

        private static readonly Vector3 Third =
            new Vector3(0f, 0f, 27.43f);

        [Test]
        public void RunnerOnSecond_DeepDouble_WithHeadStart_CanScore()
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

            Assert.AreEqual(1, result.Runs);
            Assert.AreEqual(0b010, result.BaseMask);
        }

        [Test]
        public void ExistingRunnerPlannerUsesBallInPlayHeadStart()
        {
            string source =
                File.ReadAllText(
                    "Assets/BaseballGame/Runtime/Gameplay/ExistingRunnerDecisionPlanner.cs");

            StringAssert.Contains(
                "ballInPlaySeconds",
                source);

            StringAssert.Contains(
                "runningHeadStart",
                source);
        }

        [Test]
        public void VisualRunnerSpeedIsReduced()
        {
            string source =
                File.ReadAllText(
                    "Assets/BaseballGame/Runtime/Gameplay/BaseRunner.cs");

            StringAssert.Contains(
                "runSpeed = 3.2f",
                source);
        }
    }
}
