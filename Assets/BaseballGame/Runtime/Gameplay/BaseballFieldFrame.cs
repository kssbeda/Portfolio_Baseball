using UnityEngine;

namespace PortfolioBaseball.Gameplay
{
    /// <summary>
    /// One authoritative baseball-field coordinate frame.
    ///
    /// Forward = Home -> Second base.
    /// Right   = perpendicular to Forward toward First base.
    /// First/Third rays define the actual foul-line half angles.
    ///
    /// Batting direction, fair/foul and defensive planning must all use this
    /// frame instead of assuming world +Z / world X.
    /// </summary>
    public readonly struct BaseballFieldFrame
    {
        public readonly Vector3 Home;
        public readonly Vector3 First;
        public readonly Vector3 Second;
        public readonly Vector3 Third;

        public readonly Vector3 Forward;
        public readonly Vector3 Right;

        public readonly float FirstLineAngle;
        public readonly float ThirdLineAngle;

        public BaseballFieldFrame(
            Vector3 home,
            Vector3 first,
            Vector3 second,
            Vector3 third)
        {
            Home = home;
            First = first;
            Second = second;
            Third = third;

            Vector3 forward =
                second - home;

            forward.y = 0f;

            if (forward.sqrMagnitude < .001f)
            {
                Vector3 toFirst =
                    first - home;

                Vector3 toThird =
                    third - home;

                toFirst.y = 0f;
                toThird.y = 0f;

                forward =
                    toFirst.normalized +
                    toThird.normalized;
            }

            if (forward.sqrMagnitude < .001f)
                forward = Vector3.forward;

            Forward = forward.normalized;

            Vector3 right =
                Vector3.Cross(
                    Vector3.up,
                    Forward);

            Vector3 toFirstCheck =
                first - home;

            toFirstCheck.y = 0f;

            if (Vector3.Dot(
                    right,
                    toFirstCheck) < 0f)
            {
                right = -right;
            }

            Right = right.normalized;

            FirstLineAngle =
                SignedAngle(
                    Forward,
                    Right,
                    first - home);

            ThirdLineAngle =
                SignedAngle(
                    Forward,
                    Right,
                    third - home);
        }

        private static float SignedAngle(
            Vector3 forwardAxis,
            Vector3 rightAxis,
            Vector3 worldDirection)
        {
            worldDirection.y = 0f;

            if (worldDirection.sqrMagnitude < .001f)
                return 0f;

            Vector3 direction =
                worldDirection.normalized;

            float forward =
                Vector3.Dot(
                    direction,
                    forwardAxis);

            float right =
                Vector3.Dot(
                    direction,
                    rightAxis);

            return
                Mathf.Atan2(
                    right,
                    forward) *
                Mathf.Rad2Deg;
        }

        public bool IsValid =>
            Forward.sqrMagnitude > .99f &&
            Right.sqrMagnitude > .99f;

        public float SignedAngleFromForward(
            Vector3 worldDirection)
        {
            worldDirection.y = 0f;

            if (worldDirection.sqrMagnitude < .001f)
                return 0f;

            Vector3 direction =
                worldDirection.normalized;

            float forward =
                Vector3.Dot(
                    direction,
                    Forward);

            float right =
                Vector3.Dot(
                    direction,
                    Right);

            return
                Mathf.Atan2(
                    right,
                    forward) *
                Mathf.Rad2Deg;
        }

        public Vector3 DirectionFromAngle(
            float angleDegrees)
        {
            float radians =
                angleDegrees *
                Mathf.Deg2Rad;

            Vector3 direction =
                Forward *
                    Mathf.Cos(radians) +
                Right *
                    Mathf.Sin(radians);

            direction.y = 0f;

            return
                direction.sqrMagnitude > .001f
                    ? direction.normalized
                    : Forward;
        }

        public Vector3 ToFieldLocal(
            Vector3 worldPosition)
        {
            Vector3 delta =
                worldPosition - Home;

            return new Vector3(
                Vector3.Dot(delta, Right),
                delta.y,
                Vector3.Dot(delta, Forward));
        }

        public Vector3 ToWorld(
            float rightMeters,
            float forwardMeters,
            float y)
        {
            Vector3 world =
                Home +
                Right * rightMeters +
                Forward * forwardMeters;

            world.y = y;
            return world;
        }

        public bool IsFairDirection(
            Vector3 worldDirection,
            float angularTolerance = .25f)
        {
            float angle =
                SignedAngleFromForward(
                    worldDirection);

            // Do not depend on the stored sign/order of the two base rays.
            // Fair territory is the wedge centered on Home -> Second.
            float fairHalfAngle =
                Mathf.Min(
                    Mathf.Abs(
                        FirstLineAngle),
                    Mathf.Abs(
                        ThirdLineAngle));

            // A malformed base transform must never turn center field into foul.
            if (fairHalfAngle < 5f ||
                fairHalfAngle > 85f)
            {
                fairHalfAngle = 45f;
            }

            return
                Mathf.Abs(angle) <=
                fairHalfAngle +
                angularTolerance;
        }

        public bool IsFairPosition(
            Vector3 worldPosition,
            float angularTolerance = .25f)
        {
            Vector3 delta =
                worldPosition - Home;

            delta.y = 0f;

            // Home plate itself is on both foul lines and therefore fair.
            if (delta.sqrMagnitude < .02f)
                return true;

            return IsFairDirection(
                delta,
                angularTolerance);
        }

        public bool HasPassedFirstThirdLine(
            Vector3 worldPosition)
        {
            Vector3 local =
                ToFieldLocal(
                    worldPosition);

            float firstForward =
                Mathf.Abs(
                    Vector3.Dot(
                        First - Home,
                        Forward));

            float thirdForward =
                Mathf.Abs(
                    Vector3.Dot(
                        Third - Home,
                        Forward));

            float lockForward =
                Mathf.Min(
                    firstForward,
                    thirdForward);

            return
                local.z >=
                lockForward;
        }
    }
}
