using NUnit.Framework;
using PortfolioBaseball.Gameplay;
using UnityEngine;

namespace PortfolioBaseball.Tests
{
    public sealed class FairFoulSingleSourceTests
    {
        private static readonly Vector3 Home = Vector3.zero;
        private static readonly Vector3 First = new(19.4f, 0f, 19.4f);
        private static readonly Vector3 Third = new(-19.4f, 0f, 19.4f);

        [TestCase(0f, 10f)]
        [TestCase(0f, 18.44f)]
        [TestCase(0f, 27.4f)]
        [TestCase(0f, 50f)]
        [TestCase(0f, 64f)]
        [TestCase(10f, 50f)]
        [TestCase(-10f, 50f)]
        [TestCase(30f, 50f)]
        [TestCase(-30f, 50f)]
        public void VisuallyInsideField_IsFair(float x, float z)
        {
            Assert.IsTrue(
                BaseballFairFoulRule.IsFair(
                    Home, First, Third,
                    new Vector3(x, 0f, z)));
        }

        [TestCase(25f, 10f)]
        [TestCase(-25f, 10f)]
        [TestCase(60f, 30f)]
        [TestCase(-60f, 30f)]
        public void VisuallyOutsideField_IsFoul(float x, float z)
        {
            Assert.IsFalse(
                BaseballFairFoulRule.IsFair(
                    Home, First, Third,
                    new Vector3(x, 0f, z)));
        }

        [TestCase(20f, 20f)]
        [TestCase(-20f, 20f)]
        [TestCase(50f, 50f)]
        [TestCase(-50f, 50f)]
        public void FoulLineItself_IsFair(float x, float z)
        {
            Assert.IsTrue(
                BaseballFairFoulRule.IsFair(
                    Home, First, Third,
                    new Vector3(x, 0f, z)));
        }

        [Test]
        public void SwappingFirstAndThird_DoesNotReverseFairTerritory()
        {
            Vector3 centerField = new(0f, 0f, 64f);

            Assert.IsTrue(
                BaseballFairFoulRule.IsFair(
                    Home, First, Third, centerField));

            Assert.IsTrue(
                BaseballFairFoulRule.IsFair(
                    Home, Third, First, centerField));
        }
    }
}
