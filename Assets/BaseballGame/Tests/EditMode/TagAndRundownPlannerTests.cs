using NUnit.Framework;
using PortfolioBaseball.Gameplay;

namespace PortfolioBaseball.Tests
{
    public sealed class TagAndRundownPlannerTests
    {
        [Test]
        public void BatterRunner_FirstBase_IsForceOut()
        {
            TagPlayDecision result =
                TagAndRundownPlanner.Evaluate(
                    BaseId.Home,
                    BaseId.First,
                    true,
                    10.0f,
                    9.8f);

            Assert.AreEqual(
                OutMechanic.Force,
                result.Mechanic);
            Assert.IsTrue(result.Out);
        }

        [Test]
        public void NonForce_ClosePlay_UsesTagOut()
        {
            TagPlayDecision result =
                TagAndRundownPlanner.Evaluate(
                    BaseId.First,
                    BaseId.Second,
                    false,
                    10.0f,
                    9.9f);

            Assert.AreEqual(
                OutMechanic.Tag,
                result.Mechanic);
            Assert.IsTrue(result.Out);
        }

        [Test]
        public void NonForce_DefenseWaitingEarly_StartsRundown()
        {
            TagPlayDecision result =
                TagAndRundownPlanner.Evaluate(
                    BaseId.First,
                    BaseId.Second,
                    false,
                    10.0f,
                    9.0f);

            Assert.AreEqual(
                OutMechanic.Rundown,
                result.Mechanic);
            Assert.IsTrue(result.Retreat);
            Assert.AreEqual(
                BaseId.First,
                result.RetreatBase);
        }

        [Test]
        public void RunnerBeatsThrow_IsSafe()
        {
            TagPlayDecision result =
                TagAndRundownPlanner.Evaluate(
                    BaseId.First,
                    BaseId.Second,
                    false,
                    9.5f,
                    10.0f);

            Assert.AreEqual(
                OutMechanic.None,
                result.Mechanic);
            Assert.IsFalse(result.Out);
        }

        [Test]
        public void RundownRelayBeatsRunner_CanTagOut()
        {
            Assert.IsTrue(
                TagAndRundownPlanner.ResolveRundownTag(
                    1.2f,
                    .7f));
        }

        [Test]
        public void BasesLoaded_HasForceAtHome()
        {
            Assert.AreEqual(
                BaseId.Home,
                MultiRunnerPlayPlanner.ChooseForceTarget(
                    0b111));

            Assert.IsTrue(
                MultiRunnerPlayPlanner.HasForceAt(
                    0b111,
                    BaseId.Home));
        }
    }
}
