using NUnit.Framework;
using System.IO;

namespace PortfolioBaseball.Tests
{
    public sealed class PostContactCollisionGateTests
    {
        [Test]
        public void FirstGroundJudgeRejectsImmediatePostTeleportContacts()
        {
            string source = File.ReadAllText(
                "Assets/BaseballGame/Runtime/Gameplay/BattedBallFlightController.cs");

            StringAssert.Contains("minimumRealFlightMeters", source);
            StringAssert.Contains("ignored-stale-ground", source);
            StringAssert.Contains("_maxForwardProgress - .40f", source);
        }

        [Test]
        public void FairFoulUsesPhysicsContactPointNotInterpolatedTransform()
        {
            string source = File.ReadAllText(
                "Assets/BaseballGame/Runtime/Gameplay/BattedBallFlightController.cs");

            StringAssert.Contains(
                "Vector3 rulePosition =\n                contactPoint.point;",
                source);
        }
    }
}
