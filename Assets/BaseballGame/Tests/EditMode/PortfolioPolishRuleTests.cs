using NUnit.Framework;
using PortfolioBaseball.Core;
using PortfolioBaseball.Gameplay;
using UnityEngine;

namespace PortfolioBaseball.Tests
{
    public sealed class PortfolioPolishRuleTests
    {
        [Test]
        public void FairTerritory_CenterField_IsFair()
        {
            Vector3 home = Vector3.zero;
            Vector3 landing = new Vector3(0f, 0f, 30f);

            Assert.IsTrue(
                BaseballRuleGeometry.IsFairTerritory(
                    home,
                    landing));
        }

        [Test]
        public void FairTerritory_InsideFirstBaseLine_IsFair()
        {
            Vector3 home = Vector3.zero;
            Vector3 landing = new Vector3(12f, 0f, 14f);

            Assert.IsTrue(
                BaseballRuleGeometry.IsFairTerritory(
                    home,
                    landing));
        }

        [Test]
        public void FairTerritory_OutsideFirstBaseLine_IsFoul()
        {
            Vector3 home = Vector3.zero;
            Vector3 landing = new Vector3(15f, 0f, 12f);

            Assert.IsFalse(
                BaseballRuleGeometry.IsFairTerritory(
                    home,
                    landing));
        }

        [Test]
        public void DefenseAim_ExtendsOutsideStrikeZone_ForChasePitch()
        {
            Vector2 worldOffset =
                BaseballRuleGeometry.DefenseAimToWorldOffset(
                    Vector2.one);

            Assert.Greater(
                worldOffset.x,
                PitchController.StrikeHalfWidth);

            Assert.Greater(
                worldOffset.y,
                PitchController.StrikeHalfHeight);
        }

        [Test]
        public void ThirdCalledStrike_RaisesStrikeOutMessage()
        {
            var signals = new GameSignals();
            var model = new MatchModel(signals);
            var resolver =
                new PlayResolver(model, signals);

            string message = null;
            signals.MessageChanged +=
                value => message = value;

            model.AddStrike();
            model.AddStrike();

            resolver.ResolveTakenPitch(
                new PitchResult(
                    Vector3.zero,
                    20f,
                    true));

            Assert.AreEqual(
                GameTextKo.StrikeOut,
                message);

            Assert.AreEqual(1, model.Outs);
        }
    }
}
