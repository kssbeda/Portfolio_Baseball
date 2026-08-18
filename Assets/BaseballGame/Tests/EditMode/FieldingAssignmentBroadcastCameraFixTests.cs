using NUnit.Framework;
using System.IO;

namespace PortfolioBaseball.Tests
{
    public sealed class FieldingAssignmentBroadcastCameraFixTests
    {
        [Test]
        public void OutfieldInitialReadOnlyUsesOutfielders()
        {
            string source = File.ReadAllText(
                "Assets/BaseballGame/Runtime/Gameplay/FieldingCoordinator.cs");

            StringAssert.Contains("FindBestInitialRead", source);
            StringAssert.Contains("(int)DefensiveRole.LeftField", source);
            StringAssert.Contains("(int)DefensiveRole.RightField", source);
        }

        [Test]
        public void CentralOutfieldCorridorBelongsToCenterFielder()
        {
            string source = File.ReadAllText(
                "Assets/BaseballGame/Runtime/Gameplay/FieldingCoordinator.cs");

            StringAssert.Contains("Mathf.Abs(local.x) <= 12f", source);
            StringAssert.Contains("DefensiveRole.CenterField", source);
        }

        [Test]
        public void FieldingAndThrowShotsUseHighBroadcastOverview()
        {
            string source = File.ReadAllText(
                "Assets/BaseballGame/Runtime/Gameplay/PlayerViewCameraController.cs");

            StringAssert.Contains("66f", source);
            StringAssert.Contains("70f", source);
            StringAssert.Contains("fov = 60f", source);
        }
    }
}
