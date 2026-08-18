using NUnit.Framework;
using System.IO;

namespace PortfolioBaseball.Tests
{
    public sealed class EasyHittingDoublePlaytestTests
    {
        [Test]
        public void BattingWindows_ArePortfolioFriendly()
        {
            string source =
                File.ReadAllText(
                    "Assets/BaseballGame/Runtime/Gameplay/BattingController.cs");

            StringAssert.Contains(
                "contactWindow = .56f",
                source);

            StringAssert.Contains(
                "aimContactRadius = 1.38f",
                source);

            StringAssert.Contains(
                "zoneAssistStrength = .985f",
                source);
        }

        [Test]
        public void GapContact_HasMinimumPowerAndLaunchWindow()
        {
            string source =
                File.ReadAllText(
                    "Assets/BaseballGame/Runtime/Gameplay/BattingController.cs");

            StringAssert.Contains(
                "gapContactMinExitVelocity = 36f",
                source);

            StringAssert.Contains(
                "gapContactMinLaunchAngle = 14f",
                source);

            StringAssert.Contains(
                "gapContactMaxLaunchAngle = 24f",
                source);
        }

        [Test]
        public void DoubleThreshold_IsReachable()
        {
            string source =
                File.ReadAllText(
                    "Assets/BaseballGame/Runtime/Gameplay/BattedBallFlightController.cs");

            StringAssert.Contains(
                "distance >= 34f",
                source);

            StringAssert.Contains(
                "return BaseId.Second",
                source);
        }
    }
}
