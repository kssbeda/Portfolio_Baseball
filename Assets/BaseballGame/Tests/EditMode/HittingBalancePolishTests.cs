using NUnit.Framework;
using System.IO;

namespace PortfolioBaseball.Tests
{
    public sealed class HittingBalancePolishTests
    {
        [Test]
        public void BattingDefaults_ArePortfolioFriendly()
        {
            string path =
                "Assets/BaseballGame/Runtime/Gameplay/BattingController.cs";

            string source =
                File.ReadAllText(path);

            StringAssert.Contains(
                "contactWindow = .40f",
                source);

            StringAssert.Contains(
                "aimContactRadius = 1.02f",
                source);

            StringAssert.Contains(
                "zoneAssistStrength = .90f",
                source);

            StringAssert.Contains(
                "fairBallAssist = .72f",
                source);

            StringAssert.Contains(
                "maxAssistedSprayAngle = 27f",
                source);
        }
    }
}
