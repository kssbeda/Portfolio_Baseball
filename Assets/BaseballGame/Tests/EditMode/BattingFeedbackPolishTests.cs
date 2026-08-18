using NUnit.Framework;
using PortfolioBaseball.Gameplay;
using UnityEngine;

namespace PortfolioBaseball.Tests
{
    public sealed class BattingFeedbackPolishTests
    {
        [Test]
        public void ContactImpact_DoesNotChangeGameplayCameraMode()
        {
            GameObject root =
                new GameObject("CameraController");

            GameObject cameraObject =
                new GameObject("Camera");

            GameObject offense =
                new GameObject("Offense");

            GameObject defense =
                new GameObject("Defense");

            try
            {
                cameraObject.AddComponent<Camera>();

                PlayerViewCameraController controller =
                    root.AddComponent<PlayerViewCameraController>();

                controller.Configure(
                    cameraObject.transform,
                    offense.transform,
                    defense.transform);

                controller.SetOffenseView();
                controller.PlayContactImpact(
                    ContactQuality.Perfect);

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
        public void FeedbackPresenter_CanBeAddedWithoutTmpAssets()
        {
            GameObject root =
                new GameObject("Feedback");

            try
            {
                BattingFeedbackPresenter presenter =
                    root.AddComponent<
                        BattingFeedbackPresenter>();

                Assert.IsNotNull(presenter);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }
    }
}
