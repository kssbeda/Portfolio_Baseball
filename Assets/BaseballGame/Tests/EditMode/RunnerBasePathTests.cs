using NUnit.Framework;
using PortfolioBaseball.Gameplay;

namespace PortfolioBaseball.Tests
{
    public sealed class RunnerBasePathTests
    {
        [Test]
        public void FirstRunner_CanOnlyAdvanceToSecond()
        {
            Assert.AreEqual(
                BaseId.Second,
                RunnerBasePath.Next(
                    BaseId.First));

            Assert.IsTrue(
                RunnerBasePath.IsLegalSingleStep(
                    BaseId.First,
                    BaseId.Second));

            Assert.IsFalse(
                RunnerBasePath.IsLegalSingleStep(
                    BaseId.First,
                    BaseId.Home));
        }

        [Test]
        public void SecondRunner_AdvancesToThird()
        {
            Assert.AreEqual(
                BaseId.Third,
                RunnerBasePath.Next(
                    BaseId.Second));
        }

        [Test]
        public void ThirdRunner_AdvancesToHome()
        {
            Assert.AreEqual(
                BaseId.Home,
                RunnerBasePath.Next(
                    BaseId.Third));
        }
    }
}
