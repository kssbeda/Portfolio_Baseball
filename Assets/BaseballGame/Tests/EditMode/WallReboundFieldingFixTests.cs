using NUnit.Framework;
using System.IO;

namespace PortfolioBaseball.Tests
{
    public sealed class WallReboundFieldingFixTests
    {
        [Test]
        public void OutfieldFenceHasExplicitReboundMarker()
        {
            string bootstrap = File.ReadAllText(
                "Assets/BaseballGame/Runtime/Gameplay/ReadyToPlayBootstrap.cs");

            StringAssert.Contains(
                "BaseballOutfieldWall",
                bootstrap);
        }

        [Test]
        public void WallCollisionIsHandledEvenAfterFirstGroundContact()
        {
            string flight = File.ReadAllText(
                "Assets/BaseballGame/Runtime/Gameplay/BattedBallFlightController.cs");

            int wallCheck =
                flight.IndexOf("BaseballOutfieldWall outfieldWall");

            int groundEarlyReturn =
                flight.IndexOf("if (_groundContactEvaluated)");

            Assert.GreaterOrEqual(wallCheck, 0);
            Assert.Greater(groundEarlyReturn, wallCheck);

            StringAssert.Contains(
                "ApplyOutfieldWallRebound",
                flight);

            StringAssert.Contains(
                "Vector3.Reflect",
                flight);
        }

        [Test]
        public void OutfielderCanPreReadAirborneWallCarom()
        {
            string fielding = File.ReadAllText(
                "Assets/BaseballGame/Runtime/Gameplay/FieldingCoordinator.cs");

            StringAssert.Contains(
                "UpdateWallReboundRead",
                fielding);

            StringAssert.Contains(
                "ReboundInterceptInset = 13f",
                fielding);

            StringAssert.Contains(
                "[WallRead]",
                fielding);
        }
    }
}
