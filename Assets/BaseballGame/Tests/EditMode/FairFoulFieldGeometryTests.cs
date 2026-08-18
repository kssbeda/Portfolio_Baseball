using NUnit.Framework;
using PortfolioBaseball.Gameplay;
using UnityEngine;

namespace PortfolioBaseball.Tests
{
    public sealed class FairFoulFieldGeometryTests
    {
        private static readonly Vector3 Home =
            new Vector3(0f, .82f, 0f);

        private static readonly Vector3 First =
            new Vector3(19.4f, .08f, 19.4f);

        private static readonly Vector3 Third =
            new Vector3(-19.4f, .08f, 19.4f);

        [Test]
        public void CenterField_IsFair()
        {
            Assert.IsTrue(
                BaseballRuleGeometry.IsFairTerritory(
                    Home,
                    First,
                    Third,
                    new Vector3(0f, 0f, 64f)));
        }

        [Test]
        public void RightOfFirstBaseLine_IsFoul()
        {
            Assert.IsFalse(
                BaseballRuleGeometry.IsFairTerritory(
                    Home,
                    First,
                    Third,
                    new Vector3(14f, 0f, 8f)));
        }

        [Test]
        public void LeftOfThirdBaseLine_IsFoul()
        {
            Assert.IsFalse(
                BaseballRuleGeometry.IsFairTerritory(
                    Home,
                    First,
                    Third,
                    new Vector3(-14f, 0f, 8f)));
        }

        [Test]
        public void DeepOutfieldBetweenLines_IsFair()
        {
            Assert.IsTrue(
                BaseballRuleGeometry.IsFairTerritory(
                    Home,
                    First,
                    Third,
                    new Vector3(20f, 0f, 70f)));
        }

        [Test]
        public void FoulLineItself_IsFair()
        {
            Assert.IsTrue(
                BaseballRuleGeometry.IsFairTerritory(
                    Home,
                    First,
                    Third,
                    new Vector3(12f, 0f, 12f)));
        }
    }
}
