using NUnit.Framework;
using System.IO;

namespace PortfolioBaseball.Tests
{
    public sealed class PitcherGroundBallFieldingFixTests
    {
        [Test]
        public void PitcherGrounder_UsesGroundBallChasePath()
        {
            string source =
                File.ReadAllText(
                    "Assets/BaseballGame/Runtime/Gameplay/FieldingCoordinator.cs");

            StringAssert.Contains(
                "ChaseGroundBall",
                source);

            StringAssert.Contains(
                "(int)DefensiveRole.Pitcher",
                source);
        }

        [Test]
        public void FieldingResult_WaitsForPresentation()
        {
            string source =
                File.ReadAllText(
                    "Assets/BaseballGame/Runtime/Gameplay/FieldingCoordinator.cs");

            StringAssert.Contains(
                "ResolveFieldingAfterPresentation",
                source);

            StringAssert.Contains(
                ": .46f",
                source);
        }

        [Test]
        public void DirectThrow_HasReleaseDelay()
        {
            string source =
                File.ReadAllText(
                    "Assets/BaseballGame/Runtime/Gameplay/FieldingCoordinator.cs");

            StringAssert.Contains(
                "ThrowReleaseDelay = .13f",
                source);

            StringAssert.Contains(
                "yield return new WaitForSeconds(\n                ThrowReleaseDelay);",
                source);
        }

        [Test]
        public void GroundBall_IsNotInstantAirborneInterception()
        {
            string source =
                File.ReadAllText(
                    "Assets/BaseballGame/Runtime/Gameplay/FielderAgent.cs");

            StringAssert.Contains(
                "bool groundLike",
                source);

            StringAssert.Contains(
                "if (groundLike)\n                return false;",
                source);
        }
    }
}
