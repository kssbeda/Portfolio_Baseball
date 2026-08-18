using NUnit.Framework;
using PortfolioBaseball.Gameplay;

namespace PortfolioBaseball.Tests
{
    public sealed class DefensiveRuleEngineTests
    {
        [Test]
        public void RunnerOnFirst_PrioritizesForceAtSecond()
        {
            ForcePlayDecision result =
                DefensiveRuleEngine.SelectPrimaryForcePlay(0b001, 0);

            Assert.AreEqual(ForcePlayType.ForceAtSecond, result.Type);
            Assert.AreEqual(BaseId.Second, result.TargetBase);
        }

        [Test]
        public void BasesLoaded_PrioritizesForceAtHome()
        {
            ForcePlayDecision result =
                DefensiveRuleEngine.SelectPrimaryForcePlay(0b111, 1);

            Assert.AreEqual(ForcePlayType.ForceAtHome, result.Type);
            Assert.AreEqual(BaseId.Home, result.TargetBase);
        }

        [Test]
        public void TwoOuts_DisablesDoublePlayAttempt()
        {
            Assert.IsFalse(
                DefensiveRuleEngine.CanAttemptDoublePlay(0b001, 2));
        }

        [Test]
        public void RunnerOnFirstWithLessThanTwoOuts_AllowsDoublePlay()
        {
            Assert.IsTrue(
                DefensiveRuleEngine.CanAttemptDoublePlay(0b001, 1));
        }
    }
}
