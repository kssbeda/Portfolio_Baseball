using UnityEngine;

namespace PortfolioBaseball.Gameplay
{
    public readonly struct PitchSnapshot
    {
        public readonly Vector3 Target;
        public readonly float Speed;
        public readonly float ReleaseTime;
        public readonly float PlateArrivalTime;
        public readonly bool ExpectedStrike;
        public readonly Vector2 PlateOffsetNormalized;

        public PitchSnapshot(
            Vector3 target,
            float speed,
            float releaseTime,
            float plateArrivalTime,
            bool expectedStrike,
            Vector2 plateOffsetNormalized)
        {
            Target = target;
            Speed = speed;
            ReleaseTime = releaseTime;
            PlateArrivalTime = plateArrivalTime;
            ExpectedStrike = expectedStrike;
            PlateOffsetNormalized = plateOffsetNormalized;
        }
    }

    public readonly struct PitchResult
    {
        public readonly Vector3 PlatePosition;
        public readonly float Speed;
        public readonly bool IsStrike;

        public PitchResult(Vector3 platePosition, float speed, bool isStrike)
        {
            PlatePosition = platePosition;
            Speed = speed;
            IsStrike = isStrike;
        }
    }
}
