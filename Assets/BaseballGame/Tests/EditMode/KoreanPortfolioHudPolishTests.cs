using NUnit.Framework;
using System.IO;

namespace PortfolioBaseball.Tests
{
    public sealed class KoreanPortfolioHudPolishTests
    {
        [Test]
        public void ScoreboardIsNarrowerAndFlushLeft()
        {
            string source = File.ReadAllText(
                "Assets/BaseballGame/Runtime/Gameplay/ReadyToPlayBootstrap.cs");

            StringAssert.Contains("new Vector2(350f, 124f)", source);
            StringAssert.Contains("Vector2.zero", source);
        }

        [Test]
        public void ScoreAndBasesAreCloser()
        {
            string source = File.ReadAllText(
                "Assets/BaseballGame/Runtime/Gameplay/ReadyToPlayBootstrap.cs");

            StringAssert.Contains("new Vector2(82f, -16f)", source);
            StringAssert.Contains("new Vector2(212f, -8f)", source);
        }

        [Test]
        public void PortfolioDocumentsAreKoreanFirst()
        {
            string readme = File.ReadAllText("README.md");
            string portfolio = File.ReadAllText("PORTFOLIO_KO.md");

            StringAssert.StartsWith("# 유니티 3D 야구 게임", readme);
            StringAssert.StartsWith("# 유니티 3D 야구 게임", portfolio);
        }
    }
}
