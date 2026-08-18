using NUnit.Framework;
using PortfolioBaseball.Gameplay;
using UnityEngine;

namespace PortfolioBaseball.Tests
{
    public sealed class FullNineDefenseTests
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
        public void CoveragePlan_ContainsNineDefenders()
        {
            CoverageAssignment[] plan =
                DefensiveCoveragePlanner.Plan(
                    new Vector3(5f, 0f, 45f),
                    (int)DefensiveRole.CenterField,
                    Home,
                    First,
                    Second,
                    Third);

            Assert.AreEqual(
                DefensiveCoveragePlanner.DefenderCount,
                plan.Length);
        }

        [Test]
        public void Catcher_CoversHome_WhenNotPrimary()
        {
            CoverageAssignment[] plan =
                DefensiveCoveragePlanner.Plan(
                    new Vector3(20f, 0f, 50f),
                    (int)DefensiveRole.RightField,
                    Home,
                    First,
                    Second,
                    Third);

            CoverageAssignment catcher =
                plan[(int)DefensiveRole.Catcher];

            Assert.AreEqual(
                Home,
                catcher.Target);

            Assert.AreEqual(
                "홈 커버",
                catcher.Purpose);
        }

        [Test]
        public void Pitcher_BacksUpFirst_OnRightSideInfieldBall()
        {
            CoverageAssignment[] plan =
                DefensiveCoveragePlanner.Plan(
                    new Vector3(10f, 0f, 22f),
                    (int)DefensiveRole.SecondBase,
                    Home,
                    First,
                    Second,
                    Third);

            CoverageAssignment pitcher =
                plan[(int)DefensiveRole.Pitcher];

            Assert.AreEqual(
                "1루 백업",
                pitcher.Purpose);

            Assert.Greater(
                Vector3.Distance(
                    pitcher.Target,
                    First),
                1f);
        }

        [Test]
        public void Pitcher_BacksUpHome_OnDeepOutfieldBall()
        {
            CoverageAssignment[] plan =
                DefensiveCoveragePlanner.Plan(
                    new Vector3(-25f, 0f, 75f),
                    (int)DefensiveRole.LeftField,
                    Home,
                    First,
                    Second,
                    Third);

            Assert.AreEqual(
                "홈 백업",
                plan[(int)DefensiveRole.Pitcher]
                    .Purpose);
        }

        [Test]
        public void PrimaryCatcher_CanHandleShortBall()
        {
            CoverageAssignment[] plan =
                DefensiveCoveragePlanner.Plan(
                    new Vector3(0f, 0f, 3f),
                    (int)DefensiveRole.Catcher,
                    Home,
                    First,
                    Second,
                    Third);

            Assert.AreEqual(
                "타구 처리",
                plan[(int)DefensiveRole.Catcher]
                    .Purpose);
        }
    }
}
