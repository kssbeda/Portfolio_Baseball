using NUnit.Framework;
using PortfolioBaseball.Gameplay;
using UnityEngine;

namespace PortfolioBaseball.Tests
{
    public sealed class UnifiedFieldFrameTests
    {
        private static readonly Vector3 Home =
            new Vector3(0f, 0f, 0f);

        private static readonly Vector3 First =
            new Vector3(19.4f, 0f, 19.4f);

        private static readonly Vector3 Second =
            new Vector3(0f, 0f, 27.4f);

        private static readonly Vector3 Third =
            new Vector3(-19.4f, 0f, 19.4f);

        [Test]
        public void HomeToSecond_IsExactlyFieldCenter()
        {
            BaseballFieldFrame frame =
                new BaseballFieldFrame(
                    Home,
                    First,
                    Second,
                    Third);

            Vector3 toSecond =
                Second - Home;

            Assert.AreEqual(
                0f,
                frame.SignedAngleFromForward(
                    toSecond),
                .001f);

            Assert.Greater(
                Vector3.Dot(
                    frame.Forward,
                    toSecond.normalized),
                .9999f);

            Assert.IsTrue(
                frame.IsFairDirection(
                    toSecond));
        }

        [Test]
        public void SixtyFourMeterCenterBall_IsFair()
        {
            BaseballFieldFrame frame =
                new BaseballFieldFrame(
                    Home,
                    First,
                    Second,
                    Third);

            Assert.IsTrue(
                frame.IsFairPosition(
                    new Vector3(
                        0f,
                        0f,
                        64f)));
        }

        [Test]
        public void FoulLinesThemselves_AreFair()
        {
            BaseballFieldFrame frame =
                new BaseballFieldFrame(
                    Home,
                    First,
                    Second,
                    Third);

            Assert.IsTrue(
                frame.IsFairPosition(
                    First * 2f));

            Assert.IsTrue(
                frame.IsFairPosition(
                    Third * 2f));
        }

        [Test]
        public void ClearlyOutsideLines_IsFoul()
        {
            BaseballFieldFrame frame =
                new BaseballFieldFrame(
                    Home,
                    First,
                    Second,
                    Third);

            Assert.IsFalse(
                frame.IsFairPosition(
                    new Vector3(
                        25f,
                        0f,
                        10f)));

            Assert.IsFalse(
                frame.IsFairPosition(
                    new Vector3(
                        -25f,
                        0f,
                        10f)));
        }

        [Test]
        public void SprayZero_PointsExactlyAtSecondBase()
        {
            BaseballFieldFrame frame =
                new BaseballFieldFrame(
                    Home,
                    First,
                    Second,
                    Third);

            Vector3 launch =
                frame.DirectionFromAngle(
                    0f);

            Assert.Greater(
                Vector3.Dot(
                    launch,
                    (Second - Home).normalized),
                .9999f);
        }

        [Test]
        public void InfieldBallAtSecond_IsNotOutfield()
        {
            BaseballFieldFrame frame =
                new BaseballFieldFrame(
                    Home,
                    First,
                    Second,
                    Third);

            Assert.IsFalse(
                DefensiveCoveragePlanner.IsOutfieldBall(
                    frame,
                    new Vector3(
                        0f,
                        0f,
                        24f)));
        }

        [Test]
        public void InfieldCoverage_DoesNotSendOutfieldersDeeper()
        {
            CoverageAssignment[] plan =
                DefensiveCoveragePlanner.Plan(
                    new Vector3(0f, 0f, 24f),
                    (int)DefensiveRole.SecondBase,
                    Home,
                    First,
                    Second,
                    Third);

            BaseballFieldFrame frame =
                new BaseballFieldFrame(
                    Home,
                    First,
                    Second,
                    Third);

            float leftForward =
                frame.ToFieldLocal(
                    plan[(int)DefensiveRole.LeftField]
                        .Target).z;

            float centerForward =
                frame.ToFieldLocal(
                    plan[(int)DefensiveRole.CenterField]
                        .Target).z;

            float rightForward =
                frame.ToFieldLocal(
                    plan[(int)DefensiveRole.RightField]
                        .Target).z;

            Assert.LessOrEqual(
                leftForward,
                44f);

            Assert.LessOrEqual(
                centerForward,
                44f);

            Assert.LessOrEqual(
                rightForward,
                44f);
        }
    }
}
