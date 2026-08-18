using NUnit.Framework;
using System.IO;

namespace PortfolioBaseball.Tests
{
    public sealed class BlueRedRunnerSpeedFixTests
    {
        [Test]
        public void RuntimeRunnerSpeedIsThreePointTwo()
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

        [Test]
        public void ScoreboardUsesBlueAndRed()
        {
            string source = File.ReadAllText(
                "Assets/BaseballGame/Runtime/Gameplay/ReadyToPlayGameController.cs");

            StringAssert.Contains(
                "$\"Blue      {away}\\nRed       {home}\"",
                source);

            StringAssert.DoesNotContain("BLUE WAVE", source);
            StringAssert.DoesNotContain("RED COMET", source);
        }
    }
}
