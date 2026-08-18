using NUnit.Framework;
using System.IO;

namespace PortfolioBaseball.Tests
{
    public sealed class FasterPostHitFlowTests
    {
        [Test]
        public void BallInPlay_UsesFastTempo()
        {
            string source =
                File.ReadAllText(
                    "Assets/BaseballGame/Runtime/Gameplay/ReadyToPlayGameController.cs");

            StringAssert.Contains(
                "PostHitTimeScale = 1.40f",
                source);

            StringAssert.Contains(
                "EnablePostHitTempo();",
                source);

            StringAssert.Contains(
                "RestoreNormalTempo();",
                source);
        }

        [Test]
        public void PauseMenu_RestoresPreviousTempo()
        {
            string source =
                File.ReadAllText(
                    "Assets/BaseballGame/Runtime/UI/GamePauseMenu.cs");

            StringAssert.Contains(
                "_resumeTimeScale",
                source);

            StringAssert.Contains(
                "Time.timeScale =\n                Mathf.Max(",
                source);
        }

        [Test]
        public void PresentationHolds_AreShorter()
        {
            string fielding =
                File.ReadAllText(
                    "Assets/BaseballGame/Runtime/Gameplay/FieldingCoordinator.cs");

            string game =
                File.ReadAllText(
                    "Assets/BaseballGame/Runtime/Gameplay/ReadyToPlayGameController.cs");

            StringAssert.Contains(
                "? .22f",
                fielding);

            StringAssert.Contains(
                ": .34f",
                fielding);

            StringAssert.Contains(
                "WaitForSeconds(.24f)",
                game);

            StringAssert.Contains(
                "WaitForSeconds(.34f)",
                game);
        }
    }
}
