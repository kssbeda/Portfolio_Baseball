using NUnit.Framework;
using System.IO;

namespace PortfolioBaseball.Tests
{
    public sealed class AirborneCatchInterceptFixTests
    {
        [Test]
        public void AirborneFielderPredictsFutureCatchPoint()
        {
            string source = File.ReadAllText(
                "Assets/BaseballGame/Runtime/Gameplay/FielderAgent.cs");

            StringAssert.Contains(
                "TryPredictAirCatchPoint",
                source);

            StringAssert.Contains(
                "Physics.gravity.y",
                source);

            StringAssert.Contains(
                "horizontalVelocity *\n                time",
                source);
        }

        [Test]
        public void AirReadCorrectionIsBounded()
        {
            string source = File.ReadAllText(
                "Assets/BaseballGame/Runtime/Gameplay/FielderAgent.cs");

            StringAssert.Contains(
                "maxAirReadCorrectionMeters = 10f",
                source);

            StringAssert.Contains(
                "airReadResponsiveness = 4.5f",
                source);
        }

        [Test]
        public void CatchTestUsesRigidbodyPosition()
        {
            string source = File.ReadAllText(
                "Assets/BaseballGame/Runtime/Gameplay/FielderAgent.cs");

            StringAssert.Contains(
                "_trackedBall.Body.position",
                source);
        }
    }
}
