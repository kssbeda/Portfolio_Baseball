using NUnit.Framework;
using PortfolioBaseball.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace PortfolioBaseball.Tests
{
    public sealed class PitcherFieldingAndHudPolishTests
    {
        [Test]
        public void PitcherMound_IsFairTerritory()
        {
            Assert.IsTrue(
                BaseballRuleGeometry.IsFairTerritory(
                    Vector3.zero,
                    new Vector3(0f, 0f, 18.15f)));
        }

        [Test]
        public void FielderImmediateReset_RestoresPositionAndRotation()
        {
            GameObject go =
                new GameObject("Pitcher");

            try
            {
                go.transform.SetPositionAndRotation(
                    new Vector3(0f, 0f, 18.15f),
                    Quaternion.Euler(0f, 180f, 0f));

                FielderAgent agent =
                    go.AddComponent<FielderAgent>();

                agent.Configure(
                    8.8f,
                    1.25f);

                Vector3 home =
                    agent.HomePosition;

                Quaternion homeRotation =
                    agent.HomeRotation;

                go.transform.SetPositionAndRotation(
                    new Vector3(7f, 0f, 11f),
                    Quaternion.Euler(0f, 90f, 0f));

                agent.ResetToHomeImmediate();

                Assert.AreEqual(
                    home,
                    go.transform.position);

                Assert.Less(
                    Quaternion.Angle(
                        homeRotation,
                        go.transform.rotation),
                    .01f);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void BaseDiamondHud_UsesIndependentMarkers()
        {
            GameObject root =
                new GameObject("Bases");

            GameObject firstObject =
                new GameObject("First");
            GameObject secondObject =
                new GameObject("Second");
            GameObject thirdObject =
                new GameObject("Third");

            try
            {
                firstObject.transform.SetParent(
                    root.transform);
                secondObject.transform.SetParent(
                    root.transform);
                thirdObject.transform.SetParent(
                    root.transform);

                Text first =
                    firstObject.AddComponent<Text>();
                Text second =
                    secondObject.AddComponent<Text>();
                Text third =
                    thirdObject.AddComponent<Text>();

                BaseDiamondHUD hud =
                    root.AddComponent<BaseDiamondHUD>();

                hud.Configure(
                    first,
                    second,
                    third);

                hud.SetMask(
                    0b101);

                Assert.AreEqual("◆", first.text);
                Assert.AreEqual("◇", second.text);
                Assert.AreEqual("◆", third.text);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }
    }
}
