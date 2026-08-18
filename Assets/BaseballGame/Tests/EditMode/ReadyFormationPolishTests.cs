using NUnit.Framework;
using PortfolioBaseball.Gameplay;
using UnityEngine;

namespace PortfolioBaseball.Tests
{
    public sealed class ReadyFormationPolishTests
    {
        [Test]
        public void ResetToHomeImmediate_TeleportsAndReturnsReady()
        {
            GameObject go =
                new GameObject("Fielder");

            try
            {
                go.transform.position =
                    new Vector3(4f, 0f, 8f);

                FielderAgent agent =
                    go.AddComponent<FielderAgent>();

                agent.Configure(8f, 1f);

                Vector3 home =
                    agent.HomePosition;

                agent.MoveToSupport(
                    new Vector3(30f, 0f, 40f));

                go.transform.position =
                    new Vector3(20f, 0f, 25f);

                agent.ResetToHomeImmediate();

                Assert.AreEqual(
                    home,
                    go.transform.position);

                Assert.AreEqual(
                    FielderState.Ready,
                    agent.State);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }
    }
}
