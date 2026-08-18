using NUnit.Framework;
using System.IO;

namespace PortfolioBaseball.Tests
{
    public sealed class AirCatchRunnerSpeedFixTests
    {
        [Test]
        public void RoutineFlyUsesFullCatchVolume()
        {
            string source = File.ReadAllText(
                "Assets/BaseballGame/Runtime/Gameplay/FielderAgent.cs");

            StringAssert.Contains("insideCatchCylinder", source);
            StringAssert.Contains("verticalReach <=\n                    catchHeight", source);
            StringAssert.DoesNotContain("catchHeight * .55f", source);
        }

        [Test]
        public void RuntimeRunnerSpeedIsExplicitlyConfigured()
        {
            string bootstrap = File.ReadAllText(
                "Assets/BaseballGame/Runtime/Gameplay/ReadyToPlayBootstrap.cs");

            StringAssert.Contains(
                "playerBaseRunner.ConfigureRunSpeed(3.2f)",
                bootstrap);
            StringAssert.Contains(
                "opponentBaseRunner.ConfigureRunSpeed(3.2f)",
                bootstrap);
        }
    }
}
