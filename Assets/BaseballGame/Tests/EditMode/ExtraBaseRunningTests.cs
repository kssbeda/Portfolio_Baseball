using NUnit.Framework;
using PortfolioBaseball.Gameplay;
using UnityEngine;

namespace PortfolioBaseball.Tests
{
    public sealed class ExtraBaseRunningTests
    {
        [Test]
        public void Runner_CanChain_FirstSecondThird()
        {
            GameObject runnerObject =
                new GameObject("Runner");

            GameObject box =
                new GameObject("Box");

            GameObject first =
                new GameObject("First");

            GameObject second =
                new GameObject("Second");

            GameObject third =
                new GameObject("Third");

            try
            {
                box.transform.position =
                    Vector3.zero;

                first.transform.position =
                    new Vector3(10f, 0f, 0f);

                second.transform.position =
                    new Vector3(10f, 0f, 10f);

                third.transform.position =
                    new Vector3(0f, 0f, 10f);

                BaseRunner runner =
                    runnerObject.AddComponent<BaseRunner>();

                RunnerCoordinator coordinator =
                    new GameObject("Coordinator")
                        .AddComponent<RunnerCoordinator>();

                coordinator.Configure(
                    runner,
                    box.transform,
                    first.transform,
                    second.transform,
                    third.transform,
                    null);

                coordinator.StartBatterRun(
                    BaseId.Third);

                Assert.AreEqual(
                    BaseId.Third,
                    coordinator.PlannedDestination);

                Assert.AreEqual(
                    BaseId.First,
                    runner.TargetBase);

                Object.DestroyImmediate(
                    coordinator.gameObject);
            }
            finally
            {
                Object.DestroyImmediate(runnerObject);
                Object.DestroyImmediate(box);
                Object.DestroyImmediate(first);
                Object.DestroyImmediate(second);
                Object.DestroyImmediate(third);
            }
        }

        [Test]
        public void Defense_ChoosesFirst_WhenThrowBeatsRunner()
        {
            GameObject runnerObject =
                new GameObject("Runner");

            GameObject box =
                new GameObject("Box");

            GameObject first =
                new GameObject("First");

            GameObject second =
                new GameObject("Second");

            GameObject third =
                new GameObject("Third");

            GameObject coordinatorObject =
                new GameObject("Coordinator");

            try
            {
                box.transform.position =
                    Vector3.zero;

                first.transform.position =
                    new Vector3(20f, 0f, 0f);

                second.transform.position =
                    new Vector3(20f, 0f, 20f);

                third.transform.position =
                    new Vector3(0f, 0f, 20f);

                BaseRunner runner =
                    runnerObject.AddComponent<BaseRunner>();

                RunnerCoordinator coordinator =
                    coordinatorObject.AddComponent<RunnerCoordinator>();

                coordinator.Configure(
                    runner,
                    box.transform,
                    first.transform,
                    second.transform,
                    third.transform,
                    null);

                coordinator.StartBatterRun(
                    BaseId.Third);

                BaseId target =
                    coordinator.ChooseThrowTarget(
                        first.transform.position,
                        30f);

                Assert.AreEqual(
                    BaseId.First,
                    target);
            }
            finally
            {
                Object.DestroyImmediate(runnerObject);
                Object.DestroyImmediate(box);
                Object.DestroyImmediate(first);
                Object.DestroyImmediate(second);
                Object.DestroyImmediate(third);
                Object.DestroyImmediate(coordinatorObject);
            }
        }
    }
}
