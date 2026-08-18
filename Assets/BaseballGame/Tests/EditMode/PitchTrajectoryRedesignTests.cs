using NUnit.Framework;
using PortfolioBaseball.Data;
using PortfolioBaseball.Gameplay;
using UnityEngine;

namespace PortfolioBaseball.Tests
{
    public sealed class PitchTrajectoryRedesignTests
    {
        [Test]
        public void Trajectory_StartAndTarget_AreExact()
        {
            PitchDefinition definition =
                ScriptableObject.CreateInstance<PitchDefinition>();

            definition.Configure(
                PitchType.Slider,
                20f,
                new Vector2(.35f, -.18f),
                1f);

            Vector3 start =
                new Vector3(.25f, 1.8f, 18f);

            Vector3 target =
                new Vector3(-.42f, 1.05f, .05f);

            Vector3 atRelease =
                PitchTrajectoryModel.Evaluate(
                    start,
                    target,
                    definition,
                    0f);

            Vector3 atPlate =
                PitchTrajectoryModel.Evaluate(
                    start,
                    target,
                    definition,
                    1f);

            Assert.Less(
                Vector3.Distance(start, atRelease),
                .0001f);

            Assert.Less(
                Vector3.Distance(target, atPlate),
                .0001f);

            Object.DestroyImmediate(definition);
        }

        [Test]
        public void Trajectory_BreakChangesMiddle_NotDestination()
        {
            PitchDefinition definition =
                ScriptableObject.CreateInstance<PitchDefinition>();

            definition.Configure(
                PitchType.Curve,
                20f,
                new Vector2(.4f, -.3f),
                1f);

            Vector3 start =
                new Vector3(0f, 1.8f, 18f);

            Vector3 target =
                new Vector3(0f, 1.2f, 0f);

            Vector3 middle =
                PitchTrajectoryModel.Evaluate(
                    start,
                    target,
                    definition,
                    .55f);

            Vector3 straightMiddle =
                Vector3.Lerp(
                    start,
                    target,
                    .55f);

            Assert.Greater(
                Vector3.Distance(
                    middle,
                    straightMiddle),
                .01f);

            Vector3 atPlate =
                PitchTrajectoryModel.Evaluate(
                    start,
                    target,
                    definition,
                    1f);

            Assert.Less(
                Vector3.Distance(target, atPlate),
                .0001f);

            Object.DestroyImmediate(definition);
        }
    }
}
