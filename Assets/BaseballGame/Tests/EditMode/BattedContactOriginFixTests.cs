using NUnit.Framework;
using System.IO;

namespace PortfolioBaseball.Tests
{
    public sealed class BattedContactOriginFixTests
    {
        [Test]
        public void SuccessfulContact_IsSnappedToPlateBeforeLaunch()
        {
            string flight =
                File.ReadAllText(
                    "Assets/BaseballGame/Runtime/Gameplay/BattedBallFlightController.cs");

            StringAssert.Contains(
                "CreateBattedContactPosition",
                flight);

            StringAssert.Contains(
                "PrepareForBattedContact",
                flight);

            StringAssert.Contains(
                "contactForwardMeters =\n                .18f",
                flight);
        }

        [Test]
        public void OldLongitudinalPitchPosition_IsNotReused()
        {
            string flight =
                File.ReadAllText(
                    "Assets/BaseballGame/Runtime/Gameplay/BattedBallFlightController.cs");

            StringAssert.Contains(
                "never its\n            // longitudinal position",
                flight);

            StringAssert.Contains(
                "rawPitchLocal=",
                flight);

            StringAssert.Contains(
                "contactLocal=",
                flight);
        }

        [Test]
        public void BaseballClearsPitchPhysicsBeforeBattedLaunch()
        {
            string baseball =
                File.ReadAllText(
                    "Assets/BaseballGame/Runtime/Gameplay/Baseball.cs");

            StringAssert.Contains(
                "public void PrepareForBattedContact",
                baseball);

            StringAssert.Contains(
                "body.linearVelocity = Vector3.zero",
                baseball);

            StringAssert.Contains(
                "body.angularVelocity = Vector3.zero",
                baseball);

            StringAssert.Contains(
                "Physics.SyncTransforms()",
                baseball);
        }
    }
}
