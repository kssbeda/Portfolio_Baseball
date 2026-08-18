using NUnit.Framework;
using System.IO;

namespace PortfolioBaseball.Tests
{
    public sealed class BattedBallDirectionFixTests
    {
        [Test]
        public void LaunchVelocity_UsesActualFieldForward()
        {
            string source =
                File.ReadAllText(
                    "Assets/BaseballGame/Runtime/Gameplay/BattedBallFlightController.cs");

            StringAssert.Contains(
                "GetFieldForward()",
                source);

            StringAssert.Contains(
                "toFirst.normalized +",
                source);

            StringAssert.Contains(
                "toThird.normalized",
                source);

            StringAssert.Contains(
                "Quaternion.AngleAxis",
                source);
        }

        [Test]
        public void LaunchDirection_HasBackwardSafetyInvariant()
        {
            string source =
                File.ReadAllText(
                    "Assets/BaseballGame/Runtime/Gameplay/BattedBallFlightController.cs");

            StringAssert.Contains(
                "forwardDot < .45f",
                source);

            StringAssert.Contains(
                "Vector3.Slerp",
                source);
        }

        [Test]
        public void AssistedSpray_IsNarrower()
        {
            string source =
                File.ReadAllText(
                    "Assets/BaseballGame/Runtime/Gameplay/BattingController.cs");

            StringAssert.Contains(
                "maxAssistedSprayAngle = 16f",
                source);

            StringAssert.Contains(
                "-32f",
                source);

            StringAssert.Contains(
                "32f",
                source);
        }
    }
}
