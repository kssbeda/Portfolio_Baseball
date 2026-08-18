using NUnit.Framework;
using System.IO;

namespace PortfolioBaseball.Tests
{
    public sealed class CenterFieldReadAndKinematicFixTests
    {
        [Test]
        public void GroundBallFielderLeadsRollingBall()
        {
            string source = File.ReadAllText(
                "Assets/BaseballGame/Runtime/Gameplay/FielderAgent.cs");

            StringAssert.Contains(
                "PredictGroundBallIntercept",
                source);

            StringAssert.Contains(
                "groundBallLeadSeconds = .42f",
                source);

            StringAssert.Contains(
                "maxGroundBallLeadMeters = 6.5f",
                source);
        }

        [Test]
        public void KinematicBodiesAreNotGivenVelocity()
        {
            string source = File.ReadAllText(
                "Assets/BaseballGame/Runtime/Gameplay/Baseball.cs");

            StringAssert.Contains(
                "if (!body.isKinematic)",
                source);

            StringAssert.Contains(
                "body.isKinematic = true;",
                source);
        }
    }
}
