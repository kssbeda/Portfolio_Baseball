using NUnit.Framework;
using PortfolioBaseball.Gameplay;
using UnityEngine;

namespace PortfolioBaseball.Tests
{
    public sealed class DefensiveCoveragePlannerTests
    {
        private static readonly Vector3 Home = Vector3.zero;
        private static readonly Vector3 First = new(27.43f, 0f, 0f);
        private static readonly Vector3 Second = new(27.43f, 0f, 27.43f);
        private static readonly Vector3 Third = new(0f, 0f, 27.43f);

        [Test]
        public void FirstBaseman_CoversFirst_WhenNotPrimary()
        {
            CoverageAssignment[] plan =
                DefensiveCoveragePlanner.Plan(
                    new Vector3(-20f, 0f, 50f),
                    (int)DefensiveRole.LeftField,
                    Home, First, Second, Third);

            Assert.AreEqual(
                First,
                plan[(int)DefensiveRole.FirstBase].Target);
        }

        [Test]
        public void SecondBaseman_CoversSecond_WhenNotPrimary()
        {
            CoverageAssignment[] plan =
                DefensiveCoveragePlanner.Plan(
                    new Vector3(20f, 0f, 50f),
                    (int)DefensiveRole.RightField,
                    Home, First, Second, Third);

            Assert.AreEqual(
                Second,
                plan[(int)DefensiveRole.SecondBase].Target);
        }

        [Test]
        public void Shortstop_BecomesCutoff_OnOutfieldBall()
        {
            Vector3 ball =
                new Vector3(-15f, 0f, 60f);

            CoverageAssignment[] plan =
                DefensiveCoveragePlanner.Plan(
                    ball,
                    (int)DefensiveRole.LeftField,
                    Home, First, Second, Third);

            Assert.AreEqual(
                "중계 위치",
                plan[(int)DefensiveRole.Shortstop].Purpose);
        }

        [Test]
        public void PrimaryFielder_RemainsBallHandler()
        {
            CoverageAssignment[] plan =
                DefensiveCoveragePlanner.Plan(
                    new Vector3(0f, 0f, 55f),
                    (int)DefensiveRole.CenterField,
                    Home, First, Second, Third);

            Assert.AreEqual(
                "타구 처리",
                plan[(int)DefensiveRole.CenterField].Purpose);
        }
    }
}
