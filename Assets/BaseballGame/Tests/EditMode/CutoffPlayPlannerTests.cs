using NUnit.Framework;
using PortfolioBaseball.Gameplay;
using UnityEngine;

namespace PortfolioBaseball.Tests
{
    public sealed class CutoffPlayPlannerTests
    {
        [Test]
        public void ShortThrow_StaysDirect()
        {
            CutoffDecision result =
                CutoffPlayPlanner.Evaluate(
                    Vector3.zero,
                    new Vector3(20f, 0f, 0f),
                    BaseId.Second);

            Assert.IsFalse(result.UseCutoff);
            Assert.AreEqual(BaseId.Second, result.TargetBase);
        }

        [Test]
        public void LongThrow_UsesCutoff()
        {
            CutoffDecision result =
                CutoffPlayPlanner.Evaluate(
                    new Vector3(80f, 0f, 0f),
                    Vector3.zero,
                    BaseId.Home);

            Assert.IsTrue(result.UseCutoff);
            Assert.AreEqual(BaseId.Home, result.TargetBase);
        }

        [Test]
        public void CutoffPoint_IsBetweenFielderAndTarget()
        {
            CutoffDecision result =
                CutoffPlayPlanner.Evaluate(
                    new Vector3(100f, 0f, 0f),
                    Vector3.zero,
                    BaseId.Home);

            Assert.Greater(result.CutoffPoint.x, 0f);
            Assert.Less(result.CutoffPoint.x, 100f);
        }
    }
}
