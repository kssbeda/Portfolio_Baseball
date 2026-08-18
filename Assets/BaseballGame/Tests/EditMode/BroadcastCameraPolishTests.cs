using NUnit.Framework;
using PortfolioBaseball.Gameplay;
using UnityEngine;

namespace PortfolioBaseball.Tests
{
    public sealed class BroadcastCameraPolishTests
    {
        [Test]
        public void StaticViews_SwitchModes()
        {
            GameObject root =
                new GameObject("CameraController");
            GameObject cameraObject =
                new GameObject("Camera");
            GameObject offense =
                new GameObject("OffenseView");
            GameObject defense =
                new GameObject("DefenseView");

            try
            {
                cameraObject.AddComponent<Camera>();

                PlayerViewCameraController controller =
                    root.AddComponent<PlayerViewCameraController>();

                controller.Configure(
                    cameraObject.transform,
                    offense.transform,
                    defense.transform);

                controller.SetDefenseView();
                Assert.AreEqual(
                    PlayerViewMode.Defense,
                    controller.Mode);

                controller.SetOffenseView();
                Assert.AreEqual(
                    PlayerViewMode.Offense,
                    controller.Mode);
            }
            finally
            {
                Object.DestroyImmediate(root);
                Object.DestroyImmediate(cameraObject);
                Object.DestroyImmediate(offense);
                Object.DestroyImmediate(defense);
            }
        }

        [Test]
        public void ThrowFraming_UsesThrowPlayMode()
        {
            GameObject root =
                new GameObject("CameraController");
            GameObject cameraObject =
                new GameObject("Camera");
            GameObject offense =
                new GameObject("OffenseView");
            GameObject defense =
                new GameObject("DefenseView");

            try
            {
                cameraObject.AddComponent<Camera>();

                PlayerViewCameraController controller =
                    root.AddComponent<PlayerViewCameraController>();

                controller.Configure(
                    cameraObject.transform,
                    offense.transform,
                    defense.transform);

                controller.FrameThrow(
                    new Vector3(20f, 0f, 40f),
                    null,
                    Vector3.zero);

                Assert.AreEqual(
                    PlayerViewMode.ThrowPlay,
                    controller.Mode);
            }
            finally
            {
                Object.DestroyImmediate(root);
                Object.DestroyImmediate(cameraObject);
                Object.DestroyImmediate(offense);
                Object.DestroyImmediate(defense);
            }
        }
    }
}
