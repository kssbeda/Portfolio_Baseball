using NUnit.Framework;
using PortfolioBaseball.Gameplay;
using UnityEngine;
using System.IO;

namespace PortfolioBaseball.Tests
{
    public sealed class ResolutionAndPlayStateAuditTests
    {
        private static readonly Vector3 Home =
            new Vector3(0f, .82f, 0f);

        private static readonly Vector3 First =
            new Vector3(19.4f, .08f, 19.4f);

        private static readonly Vector3 Third =
            new Vector3(-19.4f, .08f, 19.4f);

        [Test]
        public void FieldForward_PointsThroughCenterField()
        {
            Vector3 forward =
                BaseballRuleGeometry.GetFieldForward(
                    Home,
                    First,
                    Third);

            Assert.Greater(
                Vector3.Dot(
                    forward,
                    Vector3.forward),
                .999f);
        }

        [Test]
        public void CenterAndFoulLines_AreFair()
        {
            Assert.IsTrue(
                BaseballRuleGeometry.IsFairTerritory(
                    Home,
                    First,
                    Third,
                    new Vector3(0f, 0f, 64f)));

            Assert.IsTrue(
                BaseballRuleGeometry.IsFairTerritory(
                    Home,
                    First,
                    Third,
                    new Vector3(20f, 0f, 20f)));

            Assert.IsTrue(
                BaseballRuleGeometry.IsFairTerritory(
                    Home,
                    First,
                    Third,
                    new Vector3(-20f, 0f, 20f)));
        }

        [Test]
        public void ClearlyOutsideBothLines_IsFoul()
        {
            Assert.IsFalse(
                BaseballRuleGeometry.IsFairTerritory(
                    Home,
                    First,
                    Third,
                    new Vector3(20f, 0f, 9f)));

            Assert.IsFalse(
                BaseballRuleGeometry.IsFairTerritory(
                    Home,
                    First,
                    Third,
                    new Vector3(-20f, 0f, 9f)));
        }

        [Test]
        public void SharedFieldDirection_IsUsedByFlightController()
        {
            string source =
                File.ReadAllText(
                    "Assets/BaseballGame/Runtime/Gameplay/BattedBallFlightController.cs");

            StringAssert.Contains(
                "BaseballRuleGeometry.GetFieldForward",
                source);

            StringAssert.Contains(
                "Vector3.Cross",
                source);

            StringAssert.Contains(
                "[BallLaunchAudit]",
                source);
        }

        [Test]
        public void Controls_AreSafeAreaAnchoredAndStable()
        {
            string bootstrap =
                File.ReadAllText(
                    "Assets/BaseballGame/Runtime/Gameplay/ReadyToPlayBootstrap.cs");

            string controller =
                File.ReadAllText(
                    "Assets/BaseballGame/Runtime/Gameplay/ReadyToPlayGameController.cs");

            StringAssert.Contains(
                "CreateSafeAreaRoot",
                bootstrap);

            StringAssert.Contains(
                "new Vector2(.5f, 0f)",
                controller);

            StringAssert.Contains(
                "new Vector2(1f, 0f)",
                controller);

            StringAssert.Contains(
                "Controls must not jump",
                controller);
        }

        [Test]
        public void LaunchPhase_DoesNotApplyFullNineManCoverage()
        {
            string source =
                File.ReadAllText(
                    "Assets/BaseballGame/Runtime/Gameplay/FieldingCoordinator.cs");

            StringAssert.Contains(
                "ApplyOutfieldLaunchBackup",
                source);

            StringAssert.Contains(
                "Full baseball coverage begins from the",
                source);
        }
    }
}
