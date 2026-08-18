using UnityEngine;

namespace PortfolioBaseball.Gameplay
{
    /// <summary>
    /// The ONE authoritative fair/foul rule used by gameplay.
    ///
    /// Forward is derived from Home -> midpoint(First, Third), so the result
    /// cannot be reversed by world axes, camera direction, or first/third
    /// cross-product ordering.
    ///
    /// With a normal baseball diamond the foul lines are exactly:
    ///     abs(lateral) <= forward
    /// (45 degrees either side of center field).
    /// </summary>
    public static class BaseballFairFoulRule
    {
        public const float LineToleranceMeters = .35f;

        public static bool IsFair(
            Vector3 home,
            Vector3 first,
            Vector3 third,
            Vector3 ballCenter)
        {
            Vector2 firstLocal =
                Xz(first - home);

            Vector2 thirdLocal =
                Xz(third - home);

            Vector2 forward =
                (firstLocal + thirdLocal) * .5f;

            if (forward.sqrMagnitude < .01f)
                return false;

            forward.Normalize();

            Vector2 right =
                new Vector2(
                    forward.y,
                    -forward.x);

            Vector2 point =
                Xz(ballCenter - home);

            float forwardMeters =
                Vector2.Dot(
                    point,
                    forward);

            float lateralMeters =
                Mathf.Abs(
                    Vector2.Dot(
                        point,
                        right));

            // Anything meaningfully behind home plate is foul.
            if (forwardMeters <
                -LineToleranceMeters)
            {
                return false;
            }

            // Derive the actual foul-line slope from the generated bases.
            // For this project it is 1.0 (45 degrees), but deriving it keeps
            // the rule valid if the diamond dimensions are later adjusted.
            float firstForward =
                Mathf.Abs(
                    Vector2.Dot(
                        firstLocal,
                        forward));

            float firstLateral =
                Mathf.Abs(
                    Vector2.Dot(
                        firstLocal,
                        right));

            float thirdForward =
                Mathf.Abs(
                    Vector2.Dot(
                        thirdLocal,
                        forward));

            float thirdLateral =
                Mathf.Abs(
                    Vector2.Dot(
                        thirdLocal,
                        right));

            float firstSlope =
                firstForward > .01f
                    ? firstLateral /
                      firstForward
                    : 1f;

            float thirdSlope =
                thirdForward > .01f
                    ? thirdLateral /
                      thirdForward
                    : 1f;

            float foulSlope =
                Mathf.Clamp(
                    Mathf.Max(
                        firstSlope,
                        thirdSlope),
                    .75f,
                    1.25f);

            float allowedLateral =
                Mathf.Max(
                    LineToleranceMeters,
                    Mathf.Max(
                        0f,
                        forwardMeters) *
                    foulSlope +
                    LineToleranceMeters);

            return
                lateralMeters <=
                allowedLateral;
        }

        private static Vector2 Xz(
            Vector3 value)
        {
            return
                new Vector2(
                    value.x,
                    value.z);
        }
    }
}
