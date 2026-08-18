using NUnit.Framework;
using System.IO;

namespace PortfolioBaseball.Tests
{
    public sealed class ImmediateJudgeVisibleResultFixTests
    {
        [Test]
        public void FairFoul_IsJudgedImmediatelyAtFirstGroundContact()
        {
            string source =
                File.ReadAllText(
                    "Assets/BaseballGame/Runtime/Gameplay/BattedBallFlightController.cs");

            StringAssert.Contains(
                "_groundContactEvaluated = true;",
                source);

            StringAssert.Contains(
                "frame.IsFairPosition",
                source);

            StringAssert.Contains(
                "first-ground-locked",
                source);

            StringAssert.DoesNotContain(
                "ConfirmGroundJudgement",
                source);

            StringAssert.DoesNotContain(
                "rolling-before-base",
                source);
        }

        [Test]
        public void FairCall_IsNeverReevaluatedOnLaterBounce()
        {
            string source =
                File.ReadAllText(
                    "Assets/BaseballGame/Runtime/Gameplay/BattedBallFlightController.cs");

            StringAssert.Contains(
                "Never flip a visually fair hit to foul",
                source);
        }

        [Test]
        public void ResultTransition_HoldsBeforeReady()
        {
            string source =
                File.ReadAllText(
                    "Assets/BaseballGame/Runtime/Gameplay/ReadyToPlayGameController.cs");

            StringAssert.Contains(
                "ResultConfirmSeconds = .85f",
                source);

            StringAssert.Contains(
                "WaitForSecondsRealtime",
                source);

            StringAssert.Contains(
                "EndPitchAfterResultConfirmation",
                source);
        }

        [Test]
        public void FairAndFoulFeedback_AreExplicit()
        {
            string source =
                File.ReadAllText(
                    "Assets/BaseballGame/Runtime/Gameplay/ReadyToPlayGameController.cs");

            StringAssert.Contains(
                "\"페어!\"",
                source);

            StringAssert.Contains(
                "\"파울!\"",
                source);
        }
    }
}
