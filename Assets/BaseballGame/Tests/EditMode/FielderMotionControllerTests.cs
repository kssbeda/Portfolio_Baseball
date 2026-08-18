using NUnit.Framework;
using PortfolioBaseball.Gameplay;
using UnityEngine;

namespace PortfolioBaseball.Tests
{
    public sealed class FielderMotionControllerTests
    {
        [Test]
        public void MotionController_ConfiguresAndResetsPose()
        {
            GameObject root =
                new GameObject("Fielder");

            GameObject visual =
                new GameObject("VisualRoot");

            GameObject body =
                new GameObject("Body");

            GameObject throwArm =
                new GameObject("RightArm");

            GameObject gloveArm =
                new GameObject("LeftArm");

            try
            {
                visual.transform.SetParent(
                    root.transform);

                body.transform.SetParent(
                    visual.transform);

                throwArm.transform.SetParent(
                    visual.transform);

                gloveArm.transform.SetParent(
                    visual.transform);

                FielderMotionController motion =
                    root.AddComponent<
                        FielderMotionController>();

                motion.Configure(
                    visual.transform,
                    body.transform,
                    throwArm.transform,
                    gloveArm.transform);

                motion.ResetPose();

                Assert.AreEqual(
                    Quaternion.identity,
                    body.transform.localRotation);

                Assert.AreEqual(
                    Quaternion.identity,
                    throwArm.transform.localRotation);

                Assert.AreEqual(
                    Quaternion.identity,
                    gloveArm.transform.localRotation);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void FielderAgent_AcceptsMotionController()
        {
            GameObject root =
                new GameObject("Fielder");

            try
            {
                FielderAgent agent =
                    root.AddComponent<FielderAgent>();

                FielderMotionController motion =
                    root.AddComponent<
                        FielderMotionController>();

                agent.Configure(
                    9f,
                    1.2f);

                agent.SetMotionController(
                    motion);

                Assert.IsNotNull(agent);
                Assert.IsNotNull(motion);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }
    }
}
