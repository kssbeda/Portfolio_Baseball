using NUnit.Framework;
using System.IO;

namespace PortfolioBaseball.Tests
{
    public sealed class FinalScoreboardLayoutTests
    {
        [Test]
        public void ScoreboardIsTopLeftAnchoredAnd350Wide()
        {
            string source = File.ReadAllText(
                "Assets/BaseballGame/Runtime/Gameplay/ReadyToPlayBootstrap.cs");

            StringAssert.Contains(
                "CreateTopLeftBroadcastPanel",
                source);

            StringAssert.Contains(
                "new Vector2(350f, 124f)",
                source);

            StringAssert.Contains(
                "rect.anchoredPosition =\n                Vector2.zero;",
                source);
        }

        [Test]
        public void InningLivesLeftOfTeamRows()
        {
            string source = File.ReadAllText(
                "Assets/BaseballGame/Runtime/Gameplay/ReadyToPlayBootstrap.cs");

            StringAssert.Contains(
                "new Vector2(12f, -44f)",
                source);

            StringAssert.Contains(
                "new Vector2(82f, -16f)",
                source);
        }

        [Test]
        public void BasesAndCountAreCloseToScore()
        {
            string source = File.ReadAllText(
                "Assets/BaseballGame/Runtime/Gameplay/ReadyToPlayBootstrap.cs");

            StringAssert.Contains(
                "new Vector2(212f, -8f)",
                source);

            StringAssert.Contains(
                "new Vector2(190f, -82f)",
                source);
        }

        [Test]
        public void TurnTextCannotWrap()
        {
            string source = File.ReadAllText(
                "Assets/BaseballGame/Runtime/Gameplay/ReadyToPlayBootstrap.cs");

            StringAssert.Contains(
                "HorizontalWrapMode.Overflow",
                source);
        }
    }
}
