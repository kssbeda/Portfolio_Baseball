using NUnit.Framework;
using System.IO;

namespace PortfolioBaseball.Tests
{
    public sealed class PortfolioDemoAssistTests
    {
        [Test]
        public void Batting_IsExtremelyForgiving()
        {
            string source =
                File.ReadAllText(
                    "Assets/BaseballGame/Runtime/Gameplay/BattingController.cs");

            StringAssert.Contains(
                "contactWindow = .78f",
                source);

            StringAssert.Contains(
                "aimContactRadius = 1.85f",
                source);

            StringAssert.Contains(
                "zoneAssistStrength = .997f",
                source);

            StringAssert.Contains(
                "quality =\n                    ContactQuality.Normal",
                source);
        }

        [Test]
        public void GapContact_IsEasyToTrigger()
        {
            string source =
                File.ReadAllText(
                    "Assets/BaseballGame/Runtime/Gameplay/BattingController.cs");

            StringAssert.Contains(
                "timing01 >= .42f",
                source);

            StringAssert.Contains(
                "gapContactMinExitVelocity = 36f",
                source);
        }

        [Test]
        public void DemoOut_IsWiredToNormalOutFlow()
        {
            string controller =
                File.ReadAllText(
                    "Assets/BaseballGame/Runtime/Gameplay/ReadyToPlayGameController.cs");

            string bootstrap =
                File.ReadAllText(
                    "Assets/BaseballGame/Runtime/Gameplay/ReadyToPlayBootstrap.cs");

            StringAssert.Contains(
                "public void DemoImmediateOut()",
                controller);

            StringAssert.Contains(
                "_match.RecordOut();",
                controller);

            StringAssert.Contains(
                "EndPitchState();",
                controller);

            StringAssert.Contains(
                "\"아웃\"",
                bootstrap);

            StringAssert.Contains(
                "game.DemoImmediateOut",
                bootstrap);
        }

        [Test]
        public void DemoOut_IsOffenseOnly()
        {
            string source =
                File.ReadAllText(
                    "Assets/BaseballGame/Runtime/Gameplay/ReadyToPlayGameController.cs");

            StringAssert.Contains(
                "_turn != TurnMode.Offense",
                source);

            StringAssert.Contains(
                "_fairBallPlayActive",
                source);
        }
    }
}
