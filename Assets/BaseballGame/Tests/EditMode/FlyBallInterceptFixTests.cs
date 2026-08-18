using NUnit.Framework;
using System.IO;

namespace PortfolioBaseball.Tests
{
    public sealed class FlyBallInterceptFixTests
    {
        [Test]
        public void DefensiveReadUsesCalibratedFirstBounce()
        {
            string source = File.ReadAllText(
                "Assets/BaseballGame/Runtime/Gameplay/BattedBallFlightController.cs");

            StringAssert.Contains(
                "predictedPlanarDistance *\n                    .29f",
                source);
            StringAssert.Contains("calibratedBounce=", source);
        }

        [Test]
        public void AirborneFielderDoesNotChaseCurrentBallPosition()
        {
            string source = File.ReadAllText(
                "Assets/BaseballGame/Runtime/Gameplay/FielderAgent.cs");

            StringAssert.DoesNotContain(
                "Vector3 liveTarget = _trackedBall.transform.position",
                source);
            StringAssert.Contains("PredictGroundBallIntercept()", source);
        }
    }
}
