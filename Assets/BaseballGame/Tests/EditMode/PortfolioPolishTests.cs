using NUnit.Framework;
using System.IO;

namespace PortfolioBaseball.Tests
{
    public sealed class PortfolioPolishTests
    {
        [Test]
        public void ReadyUsesFullscreenTouchSurface()
        {
            string bootstrap = File.ReadAllText(
                "Assets/BaseballGame/Runtime/Gameplay/ReadyToPlayBootstrap.cs");

            StringAssert.Contains(
                "CreateReadyTouchSurface",
                bootstrap);

            StringAssert.Contains(
                "\"TapToReadySurface\"",
                bootstrap);

            StringAssert.DoesNotContain(
                "\"레디\"",
                bootstrap);
        }

        [Test]
        public void ReadyMessageUsesScreenTouch()
        {
            string controller = File.ReadAllText(
                "Assets/BaseballGame/Runtime/Gameplay/ReadyToPlayGameController.cs");

            StringAssert.Contains(
                "화면을 터치하면 상대 투수가 투구합니다",
                controller);

            StringAssert.Contains(
                "화면을 터치한 후 코스를 정하고 투구하세요",
                controller);
        }

        [Test]
        public void ScoreboardIsCompact()
        {
            string bootstrap = File.ReadAllText(
                "Assets/BaseballGame/Runtime/Gameplay/ReadyToPlayBootstrap.cs");

            StringAssert.Contains(
                "new Vector2(350f, 124f)",
                bootstrap);

            StringAssert.Contains(
                "new Vector2(212f, -8f)",
                bootstrap);

            StringAssert.Contains(
                "new Vector2(190f, -82f)",
                bootstrap);
        }

        [Test]
        public void PortfolioReadmeExists()
        {
            Assert.IsTrue(
                File.Exists("README.md"));

            Assert.IsTrue(
                File.Exists("PORTFOLIO_KO.md"));
        }
    }
}
