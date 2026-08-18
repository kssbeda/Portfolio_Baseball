using NUnit.Framework;
using PortfolioBaseball.Gameplay;
using UnityEngine;

namespace PortfolioBaseball.Tests
{
    public sealed class ZoneContactModelTests
    {
        [Test]
        public void RightHanded_InsidePitch_BiasesPullSide()
        {
            ZoneContactProfile profile =
                ZoneContactModel.Evaluate(
                    new Vector2(-.8f, 0f),
                    false);

            Assert.Less(
                profile.SprayBias,
                0f);

            Assert.AreEqual(
                "당겨친 타구",
                profile.DirectionLabel);
        }

        [Test]
        public void LeftHanded_InsidePitch_MirrorsPullSide()
        {
            ZoneContactProfile profile =
                ZoneContactModel.Evaluate(
                    new Vector2(.8f, 0f),
                    true);

            Assert.Greater(
                profile.SprayBias,
                0f);

            Assert.AreEqual(
                "당겨친 타구",
                profile.DirectionLabel);
        }

        [Test]
        public void OutsidePitch_BiasesOppositeField()
        {
            ZoneContactProfile right =
                ZoneContactModel.Evaluate(
                    new Vector2(.8f, 0f),
                    false);

            ZoneContactProfile left =
                ZoneContactModel.Evaluate(
                    new Vector2(-.8f, 0f),
                    true);

            Assert.Greater(
                right.SprayBias,
                0f);

            Assert.Less(
                left.SprayBias,
                0f);

            Assert.AreEqual(
                "밀어친 타구",
                right.DirectionLabel);
        }

        [Test]
        public void HighPitch_AddsLaunchAngle()
        {
            ZoneContactProfile profile =
                ZoneContactModel.Evaluate(
                    new Vector2(0f, .8f),
                    false);

            Assert.Greater(
                profile.LaunchBias,
                0f);
        }

        [Test]
        public void LowPitch_ReducesLaunchAngle()
        {
            ZoneContactProfile profile =
                ZoneContactModel.Evaluate(
                    new Vector2(0f, -.8f),
                    false);

            Assert.Less(
                profile.LaunchBias,
                0f);
        }
    }
}
