using NUnit.Framework;
using PortfolioBaseball.Gameplay;
using PortfolioBaseball.Presentation;
using UnityEngine;

namespace PortfolioBaseball.Tests
{
    public sealed class HitFeelPolishTests
    {
        [Test]
        public void BaseballHitTrail_CanBeAttachedOnce()
        {
            GameObject ball =
                new GameObject("Ball");

            try
            {
                BaseballHitTrail trail =
                    ball.AddComponent<BaseballHitTrail>();

                Assert.IsNotNull(trail);
                Assert.AreEqual(
                    1,
                    ball.GetComponents<BaseballHitTrail>()
                        .Length);
            }
            finally
            {
                Object.DestroyImmediate(ball);
            }
        }

        [Test]
        public void BatterSwingMotion_AcceptsContactQuality()
        {
            GameObject batter =
                new GameObject("Batter");

            GameObject bat =
                new GameObject("Bat");

            try
            {
                bat.transform.SetParent(
                    batter.transform);

                BatterSwingMotion motion =
                    batter.AddComponent<
                        BatterSwingMotion>();

                motion.Configure(
                    bat.transform);

                motion.RegisterContact(
                    ContactQuality.Perfect);

                Assert.IsNotNull(motion);
            }
            finally
            {
                Object.DestroyImmediate(batter);
            }
        }
    }
}
