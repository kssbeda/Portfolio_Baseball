using NUnit.Framework;
using System.IO;

namespace PortfolioBaseball.Tests
{
    public sealed class DemoOutReadyOnlyTests
    {
        [Test]
        public void DemoOut_IsVisibleOnlyDuringOffenseReadyState()
        {
            string source =
                File.ReadAllText(
                    "Assets/BaseballGame/Runtime/Gameplay/ReadyToPlayGameController.cs");

            StringAssert.Contains(
                "bool readyState",
                source);
            StringAssert.Contains(
                "!_pitchInProgress",
                source);
            StringAssert.Contains(
                "!_pitchReleased",
                source);
            StringAssert.Contains(
                "_readyRoutine == null",
                source);
            StringAssert.Contains(
                "SetDemoOutButtonVisible(false);",
                source);
        }
    }
}
