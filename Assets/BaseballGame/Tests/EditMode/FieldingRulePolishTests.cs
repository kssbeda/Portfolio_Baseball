using NUnit.Framework;
using PortfolioBaseball.Gameplay;
using UnityEngine;

namespace PortfolioBaseball.Tests
{
    public sealed class FieldingRulePolishTests
    {
        [Test]
        public void PredictedLanding_InsideFoulLines_IsFair()
        {
            Assert.IsTrue(
                BaseballRuleGeometry.IsFairTerritory(
                    Vector3.zero,
                    new Vector3(12f, 0f, 30f)));
        }

        [Test]
        public void PredictedLanding_OutsideFoulLines_IsFoul()
        {
            Assert.IsFalse(
                BaseballRuleGeometry.IsFairTerritory(
                    Vector3.zero,
                    new Vector3(30f, 0f, 12f)));
        }

        [Test]
        public void FielderDistance_IgnoresBallHeight_ForAssignment()
        {
            GameObject go = new GameObject("Fielder");
            try
            {
                FielderAgent fielder =
                    go.AddComponent<FielderAgent>();

                go.transform.position =
                    new Vector3(5f, 0f, 5f);

                float ground =
                    fielder.SqrDistanceTo(
                        new Vector3(8f, 0f, 9f));

                float airborne =
                    fielder.SqrDistanceTo(
                        new Vector3(8f, 30f, 9f));

                Assert.AreEqual(
                    ground,
                    airborne,
                    .0001f);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }
    }
}
