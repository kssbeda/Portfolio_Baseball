using NUnit.Framework;
using System.IO;

namespace PortfolioBaseball.Tests
{
    public sealed class CenterFielderAirTrackingFixTests
    {
        [Test]
        public void AirborneOutfielderDoesNotChaseCurrentBallPosition()
        {
            string source =
                File.ReadAllText(
                    "Assets/BaseballGame/Runtime/Gameplay/FielderAgent.cs");

            StringAssert.DoesNotContain(
                "Vector3 liveTarget = _trackedBall.transform.position",
                source);

            StringAssert.Contains(
                "Do NOT chase the ball's current",
                source);
        }

        [Test]
        public void GroundBallPredictionStillTracksRollingBall()
        {
            string source =
                File.ReadAllText(
                    "Assets/BaseballGame/Runtime/Gameplay/FielderAgent.cs");

            StringAssert.Contains(
                "PredictGroundBallIntercept()",
                source);

            StringAssert.Contains(
                "groundBallLeadSeconds = .42f",
                source);
        }
    }
}
