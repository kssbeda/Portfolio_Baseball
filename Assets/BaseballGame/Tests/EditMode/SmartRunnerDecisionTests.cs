using NUnit.Framework;
using PortfolioBaseball.Gameplay;
using UnityEngine;

namespace PortfolioBaseball.Tests
{
    public sealed class SmartRunnerDecisionTests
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
        public void RunnerAlreadyPastFirst_DeepFielding_AllowsSecond()
        {
            BaseRunningDecision decision =
                BaseRunningDecisionPlanner.EvaluateBatterRunner(
                    new Vector3(27.43f, 0f, 18f),
                    BaseId.First,
                    7f,
                    First,
                    Second,
                    Third,
                    new Vector3(0f, 0f, 92f),
                    28f);

            Assert.GreaterOrEqual(
                (int)decision.Destination,
                (int)BaseId.Second);
        }

        [Test]
        public void RunnerAtFirst_CloseDefense_HoldsFirst()
        {
            BaseRunningDecision decision =
                BaseRunningDecisionPlanner.EvaluateBatterRunner(
                    First,
                    BaseId.First,
                    7f,
                    First,
                    Second,
                    Third,
                    new Vector3(25f, 0f, 31f),
                    28f);

            Assert.AreEqual(
                BaseId.First,
                decision.Destination);
        }

        [Test]
        public void BatterRunner_IsAlwaysForcedAtLeastToFirst()
        {
            BaseRunningDecision decision =
                BaseRunningDecisionPlanner.EvaluateBatterRunner(
                    Home,
                    BaseId.Home,
                    7f,
                    First,
                    Second,
                    Third,
                    new Vector3(27f, 0f, 1f),
                    28f);

            Assert.GreaterOrEqual(
                (int)decision.Destination,
                (int)BaseId.First);
        }

        [Test]
        public void LongDefensiveThrow_IncludesCutoffTransfer()
        {
            float seconds =
                BaseRunningDecisionPlanner.EstimateDefensiveSeconds(
                    new Vector3(0f, 0f, 90f),
                    Home,
                    28f);

            float pureDirect =
                90f / 28f;

            Assert.Greater(
                seconds,
                pureDirect * .9f);
        }

        [Test]
        public void ExistingRunnerDecision_PreservesBatterBase()
        {
            ExistingRunnerDecision result =
                ExistingRunnerDecisionPlanner.EvaluateSafeHit(
                    0b010,
                    BaseId.First,
                    new Vector3(0f, 0f, 60f),
                    7f,
                    28f,
                    Home,
                    First,
                    Second,
                    Third);

            Assert.AreEqual(
                0b001,
                result.BaseMask & 0b001);
        }
    }
}
