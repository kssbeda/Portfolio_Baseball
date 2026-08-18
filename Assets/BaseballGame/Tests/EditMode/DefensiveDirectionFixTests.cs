using NUnit.Framework;
using PortfolioBaseball.Gameplay;
using UnityEngine;

namespace PortfolioBaseball.Tests
{
    public sealed class DefensiveDirectionFixTests
    {
        [Test]
        public void InfieldBall_IsNotClassifiedAsOutfield()
        {
            Assert.IsFalse(
                DefensiveCoveragePlanner.IsOutfieldBall(
                    new Vector3(0f, 0f, 22f)));
        }

        [Test]
        public void DeepBall_IsClassifiedAsOutfield()
        {
            Assert.IsTrue(
                DefensiveCoveragePlanner.IsOutfieldBall(
                    new Vector3(0f, 0f, 60f)));
        }

        [Test]
        public void InfieldCoverage_BackupsStayBehindBases()
        {
            Vector3 home = Vector3.zero;
            Vector3 first =
                new Vector3(19.4f, 0f, 19.4f);
            Vector3 second =
                new Vector3(0f, 0f, 27.4f);
            Vector3 third =
                new Vector3(-19.4f, 0f, 19.4f);

            CoverageAssignment[] plan =
                DefensiveCoveragePlanner.Plan(
                    new Vector3(0f, 0f, 20f),
                    (int)DefensiveRole.Pitcher,
                    home,
                    first,
                    second,
                    third);

            Assert.Greater(
                plan[(int)DefensiveRole.LeftField]
                    .Target.z,
                third.z);

            Assert.Greater(
                plan[(int)DefensiveRole.CenterField]
                    .Target.z,
                second.z);

            Assert.Greater(
                plan[(int)DefensiveRole.RightField]
                    .Target.z,
                first.z);
        }

        [Test]
        public void FairGeometry_CenterInfield_IsFair()
        {
            Vector3 home =
                new Vector3(0f, .82f, 0f);

            Vector3 first =
                new Vector3(19.4f, .08f, 19.4f);

            Vector3 third =
                new Vector3(-19.4f, .08f, 19.4f);

            Assert.IsTrue(
                BaseballRuleGeometry.IsFairTerritory(
                    home,
                    first,
                    third,
                    new Vector3(0f, 0f, 20f)));
        }
    }
}
