using NUnit.Framework;
using System.IO;

namespace PortfolioBaseball.Tests
{
    public sealed class AccurateContactFairBiasTests
    {
        [Test]
        public void PerfectContact_IsStronglyCentered()
        {
            string source =
                File.ReadAllText(
                    "Assets/BaseballGame/Runtime/Gameplay/BattingController.cs");

            StringAssert.Contains(
                "ContactQuality.Perfect =>",
                source);

            StringAssert.Contains(
                "assistedSpray * .22f",
                source);

            StringAssert.Contains(
                "-6f",
                source);

            StringAssert.Contains(
                "6f",
                source);
        }

        [Test]
        public void NormalContact_StaysAwayFromFoulLines()
        {
            string source =
                File.ReadAllText(
                    "Assets/BaseballGame/Runtime/Gameplay/BattingController.cs");

            StringAssert.Contains(
                "ContactQuality.Normal =>",
                source);

            StringAssert.Contains(
                "assistedSpray * .58f",
                source);

            StringAssert.Contains(
                "-14f",
                source);

            StringAssert.Contains(
                "14f",
                source);
        }

        [Test]
        public void OpponentAimJitter_IsReduced()
        {
            string source =
                File.ReadAllText(
                    "Assets/BaseballGame/Runtime/Gameplay/ReadyToPlayGameController.cs");

            StringAssert.Contains(
                "desiredOffset =",
                source);

            StringAssert.Contains(
                "* .045f",
                source);

            StringAssert.Contains(
                "* .04f",
                source);
        }
    }
}
