using UnityEngine;

namespace PortfolioBaseball.Gameplay
{
    public readonly struct ZoneContactProfile
    {
        public readonly float SprayBias;
        public readonly float LaunchBias;
        public readonly float ExitVelocityMultiplier;
        public readonly string DirectionLabel;
        public readonly string HeightLabel;

        public ZoneContactProfile(
            float sprayBias,
            float launchBias,
            float exitVelocityMultiplier,
            string directionLabel,
            string heightLabel)
        {
            SprayBias = sprayBias;
            LaunchBias = launchBias;
            ExitVelocityMultiplier = exitVelocityMultiplier;
            DirectionLabel = directionLabel;
            HeightLabel = heightLabel;
        }
    }

    /// <summary>
    /// Maps the actual 3x3 pitch location to baseball-like batted-ball tendencies.
    /// Horizontal location is interpreted relative to batter handedness.
    /// </summary>
    public static class ZoneContactModel
    {
        public static ZoneContactProfile Evaluate(
            Vector2 pitchLocation,
            bool leftHanded)
        {
            int col =
                pitchLocation.x < -.333f
                    ? 0
                    : pitchLocation.x > .333f
                        ? 2
                        : 1;

            int row =
                pitchLocation.y > .333f
                    ? 0
                    : pitchLocation.y < -.333f
                        ? 2
                        : 1;

            // Right-handed batter stands on the negative-X side of the plate.
            bool inside =
                leftHanded
                    ? col == 2
                    : col == 0;

            bool outside =
                leftHanded
                    ? col == 0
                    : col == 2;

            float pullSign =
                leftHanded
                    ? 1f
                    : -1f;

            float sprayBias = 0f;
            string direction = "중앙 타구";

            if (inside)
            {
                sprayBias =
                    pullSign * 10f;
                direction = "당겨친 타구";
            }
            else if (outside)
            {
                sprayBias =
                    -pullSign * 9f;
                direction = "밀어친 타구";
            }

            float launchBias = 0f;
            float velocityMultiplier = 1f;
            string height = "중간 높이";

            if (row == 0)
            {
                // High pitches are easier to elevate when squared up.
                launchBias = 7f;
                velocityMultiplier = 1.035f;
                height = "높은 공";
            }
            else if (row == 2)
            {
                // Low pitches trend toward hard grounders/low liners.
                launchBias = -8f;
                velocityMultiplier = .97f;
                height = "낮은 공";
            }

            if (inside)
                velocityMultiplier *= 1.025f;
            else if (outside)
                velocityMultiplier *= .985f;

            return new ZoneContactProfile(
                sprayBias,
                launchBias,
                velocityMultiplier,
                direction,
                height);
        }
    }
}
