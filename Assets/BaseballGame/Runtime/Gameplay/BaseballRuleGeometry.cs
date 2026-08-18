using UnityEngine;

namespace PortfolioBaseball.Gameplay
{
    public static class BaseballRuleGeometry
    {
        public const float FoulLineAngularTolerance = .25f;
        public const float PitchSelectionWidthScale = 1.75f;
        public const float PitchSelectionHeightScale = 1.60f;

        public static BaseballFieldFrame CreateFieldFrame(
            Vector3 home,
            Vector3 first,
            Vector3 second,
            Vector3 third)
        {
            return
                new BaseballFieldFrame(
                    home,
                    first,
                    second,
                    third);
        }

        public static Vector3 GetFieldForward(
            Vector3 home,
            Vector3 first,
            Vector3 second,
            Vector3 third)
        {
            return
                CreateFieldFrame(
                    home,
                    first,
                    second,
                    third).Forward;
        }

        public static float GetSignedFieldAngle(
            Vector3 home,
            Vector3 first,
            Vector3 second,
            Vector3 third,
            Vector3 position)
        {
            BaseballFieldFrame frame =
                CreateFieldFrame(
                    home,
                    first,
                    second,
                    third);

            return
                frame.SignedAngleFromForward(
                    position - home);
        }

        public static bool IsFairTerritory(
            Vector3 home,
            Vector3 first,
            Vector3 second,
            Vector3 third,
            Vector3 position)
        {
            BaseballFieldFrame frame =
                CreateFieldFrame(
                    home,
                    first,
                    second,
                    third);

            return
                frame.IsFairPosition(
                    position,
                    FoulLineAngularTolerance);
        }

        public static bool IsFairDirection(
            Vector3 home,
            Vector3 first,
            Vector3 second,
            Vector3 third,
            Vector3 worldDirection)
        {
            BaseballFieldFrame frame =
                CreateFieldFrame(
                    home,
                    first,
                    second,
                    third);

            return
                frame.IsFairDirection(
                    worldDirection,
                    FoulLineAngularTolerance);
        }

        // Legacy overloads retained only for older tools/tests.
        // They synthesize second base from the midpoint of the two foul rays.
        public static Vector3 GetFieldForward(
            Vector3 home,
            Vector3 first,
            Vector3 third)
        {
            Vector3 second =
                home +
                (first - home) +
                (third - home);

            return GetFieldForward(
                home,
                first,
                second,
                third);
        }

        public static bool IsFairTerritory(
            Vector3 home,
            Vector3 first,
            Vector3 third,
            Vector3 position)
        {
            Vector3 second =
                home +
                (first - home) +
                (third - home);

            return IsFairTerritory(
                home,
                first,
                second,
                third,
                position);
        }

        public static float GetSignedFieldAngle(
            Vector3 home,
            Vector3 first,
            Vector3 third,
            Vector3 position)
        {
            Vector3 second =
                home +
                (first - home) +
                (third - home);

            return GetSignedFieldAngle(
                home,
                first,
                second,
                third,
                position);
        }

        public static float GetFairHalfAngle(
            Vector3 home,
            Vector3 first,
            Vector3 third)
        {
            Vector3 second =
                home +
                (first - home) +
                (third - home);

            BaseballFieldFrame frame =
                CreateFieldFrame(
                    home,
                    first,
                    second,
                    third);

            return
                Mathf.Max(
                    Mathf.Abs(
                        frame.FirstLineAngle),
                    Mathf.Abs(
                        frame.ThirdLineAngle));
        }

        public static bool IsFairTerritory(
            Vector3 home,
            Vector3 position)
        {
            Vector3 first =
                home +
                new Vector3(1f, 0f, 1f);

            Vector3 second =
                home +
                new Vector3(0f, 0f, 2f);

            Vector3 third =
                home +
                new Vector3(-1f, 0f, 1f);

            return IsFairTerritory(
                home,
                first,
                second,
                third,
                position);
        }

        public static Vector2 DefenseAimToWorldOffset(
            Vector2 normalizedAim)
        {
            return new Vector2(
                Mathf.Clamp(
                    normalizedAim.x,
                    -1f,
                    1f) *
                PitchController.StrikeHalfWidth *
                PitchSelectionWidthScale,

                Mathf.Clamp(
                    normalizedAim.y,
                    -1f,
                    1f) *
                PitchController.StrikeHalfHeight *
                PitchSelectionHeightScale);
        }
    }
}
