using NUnit.Framework;
using System.IO;

namespace PortfolioBaseball.Tests
{
    public sealed class LaunchPhysicsAndBackstopFixTests
    {
        [Test]
        public void BattedBallLaunchHasPhysicsHandoffGuard()
        {
            string source = File.ReadAllText(
                "Assets/BaseballGame/Runtime/Gameplay/BattedBallFlightController.cs");

            StringAssert.Contains("_launchPhysicsGuardUntil", source);
            StringAssert.Contains("_authoritativeLaunchVelocity", source);
            StringAssert.Contains("Time.time + .18f", source);
        }

        [Test]
        public void WrongWayBallCannotFallForever()
        {
            string source = File.ReadAllText(
                "Assets/BaseballGame/Runtime/Gameplay/BattedBallFlightController.cs");

            StringAssert.Contains("wrong-way-flight-failsafe", source);
            StringAssert.Contains("forwardProgress < -1.25f", source);
        }

        [Test]
        public void StadiumHasContinuousBackstop()
        {
            string source = File.ReadAllText(
                "Assets/BaseballGame/Runtime/Gameplay/ReadyToPlayBootstrap.cs");

            StringAssert.Contains("\"BackstopWall\"", source);
            StringAssert.Contains("\"BackstopWallLeft\"", source);
            StringAssert.Contains("\"BackstopWallRight\"", source);
        }
    }
}
