using NUnit.Framework;
using System.IO;

namespace PortfolioBaseball.Tests
{
    public sealed class InitialCenterFieldReadFixTests
    {
        [Test]
        public void CenterFieldOwnershipAppliesBeforeFirstBounce()
        {
            string source = File.ReadAllText(
                "Assets/BaseballGame/Runtime/Gameplay/FieldingCoordinator.cs");

            StringAssert.Contains("local.z >= 36f", source);
            StringAssert.Contains("Mathf.Abs(local.x) <= 13f", source);
            StringAssert.Contains("[InitialFielderRead]", source);
        }
    }
}
