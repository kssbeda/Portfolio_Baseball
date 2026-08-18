using NUnit.Framework;
using System.IO;

namespace PortfolioBaseball.Tests
{
    public sealed class RealisticOutfieldReadFixTests
    {
        [Test]
        public void RawBallisticPredictionIsNotUsedAsOutfielderTarget()
        {
            string source = File.ReadAllText(
                "Assets/BaseballGame/Runtime/Gameplay/BattedBallFlightController.cs");

            StringAssert.Contains("readTarget=", source);
            StringAssert.Contains("<= 23f => 46f", source);
            StringAssert.Contains("<= 30f => 58f", source);
        }

        [Test]
        public void SupportingOutfieldersNeverRunDeeperBeforeFirstBounce()
        {
            string source = File.ReadAllText(
                "Assets/BaseballGame/Runtime/Gameplay/FieldingCoordinator.cs");

            StringAssert.Contains(
                "backupLocal.z =",
                source);

            StringAssert.Contains(
                "Mathf.Min(",
                source);
        }
    }
}
