using UnityEngine;

namespace PortfolioBaseball.Gameplay
{
    public enum DefensiveRole
    {
        ThirdBase = 0,
        Shortstop = 1,
        SecondBase = 2,
        FirstBase = 3,
        LeftField = 4,
        CenterField = 5,
        RightField = 6,
        Pitcher = 7,
        Catcher = 8
    }

    public readonly struct CoverageAssignment
    {
        public readonly int FielderIndex;
        public readonly Vector3 Target;
        public readonly string Purpose;

        public CoverageAssignment(
            int fielderIndex,
            Vector3 target,
            string purpose)
        {
            FielderIndex = fielderIndex;
            Target = target;
            Purpose = purpose;
        }
    }

    /// <summary>
    /// Defensive coverage expressed only in BaseballFieldFrame coordinates.
    /// No raw world X/Z assumptions are allowed here.
    /// </summary>
    public static class DefensiveCoveragePlanner
    {
        public const int DefenderCount = 9;
        public const float OutfieldForwardMeters = 38f;

        public static CoverageAssignment[] Plan(
            Vector3 ballTarget,
            int primaryIndex,
            Vector3 home,
            Vector3 first,
            Vector3 second,
            Vector3 third)
        {
            BaseballFieldFrame frame =
                new BaseballFieldFrame(
                    home,
                    first,
                    second,
                    third);

            CoverageAssignment[] result =
                new CoverageAssignment[
                    DefenderCount];

            Vector3 localBall =
                frame.ToFieldLocal(
                    ballTarget);

            bool outfieldBall =
                IsOutfieldBall(
                    frame,
                    ballTarget);

            Vector3 cutoff =
                Vector3.Lerp(
                    ballTarget,
                    home,
                    .58f);

            Vector3 firstBackup =
                first +
                (first - home)
                    .normalized * 5.5f;

            Vector3 homeBackup =
                frame.ToWorld(
                    0f,
                    -5f,
                    home.y);

            Vector3 leftBackup =
                outfieldBall
                    ? frame.ToWorld(
                        localBall.x - 7f,
                        Mathf.Max(
                            44f,
                            localBall.z + 5f),
                        ballTarget.y)
                    : frame.ToWorld(
                        -20f,
                        42f,
                        third.y);

            Vector3 centerBackup =
                outfieldBall
                    ? frame.ToWorld(
                        localBall.x * .30f,
                        Mathf.Max(
                            46f,
                            localBall.z - 8f),
                        ballTarget.y)
                    : frame.ToWorld(
                        0f,
                        44f,
                        second.y);

            Vector3 rightBackup =
                outfieldBall
                    ? frame.ToWorld(
                        localBall.x + 7f,
                        Mathf.Max(
                            44f,
                            localBall.z + 5f),
                        ballTarget.y)
                    : frame.ToWorld(
                        20f,
                        42f,
                        first.y);

            Vector3 shortstopBackup =
                frame.ToWorld(
                    -3f,
                    29f,
                    second.y);

            for (int i = 0;
                 i < result.Length;
                 i++)
            {
                if (i == primaryIndex)
                {
                    result[i] =
                        new CoverageAssignment(
                            i,
                            ballTarget,
                            "타구 처리");
                    continue;
                }

                DefensiveRole role =
                    (DefensiveRole)i;

                result[i] = role switch
                {
                    DefensiveRole.FirstBase =>
                        new CoverageAssignment(
                            i,
                            first,
                            "1루 커버"),

                    DefensiveRole.SecondBase =>
                        new CoverageAssignment(
                            i,
                            second,
                            "2루 커버"),

                    DefensiveRole.ThirdBase =>
                        new CoverageAssignment(
                            i,
                            third,
                            "3루 커버"),

                    DefensiveRole.Shortstop =>
                        new CoverageAssignment(
                            i,
                            outfieldBall
                                ? cutoff
                                : shortstopBackup,
                            outfieldBall
                                ? "중계 위치"
                                : "2루 백업"),

                    DefensiveRole.Pitcher =>
                        new CoverageAssignment(
                            i,
                            ChoosePitcherBackup(
                                frame,
                                localBall,
                                firstBackup,
                                homeBackup),
                            ChoosePitcherPurpose(
                                localBall)),

                    DefensiveRole.Catcher =>
                        new CoverageAssignment(
                            i,
                            home,
                            "홈 커버"),

                    DefensiveRole.LeftField =>
                        new CoverageAssignment(
                            i,
                            leftBackup,
                            outfieldBall
                                ? "좌측 외야 백업"
                                : "3루 뒤 백업"),

                    DefensiveRole.CenterField =>
                        new CoverageAssignment(
                            i,
                            centerBackup,
                            outfieldBall
                                ? "외야 중앙 백업"
                                : "2루 뒤 백업"),

                    DefensiveRole.RightField =>
                        new CoverageAssignment(
                            i,
                            rightBackup,
                            outfieldBall
                                ? "우측 외야 백업"
                                : "1루 뒤 백업"),

                    _ =>
                        new CoverageAssignment(
                            i,
                            homeBackup,
                            "홈 백업")
                };
            }

            return result;
        }

        public static bool IsOutfieldBall(
            BaseballFieldFrame frame,
            Vector3 point)
        {
            Vector3 local =
                frame.ToFieldLocal(
                    point);

            return
                local.z >=
                    OutfieldForwardMeters ||
                new Vector2(
                    local.x,
                    local.z).magnitude >= 43f;
        }

        // Compatibility helper for older unit tests only.
        public static bool IsOutfieldBall(
            Vector3 point)
        {
            BaseballFieldFrame defaultFrame =
                new BaseballFieldFrame(
                    Vector3.zero,
                    new Vector3(19.4f, 0f, 19.4f),
                    new Vector3(0f, 0f, 27.4f),
                    new Vector3(-19.4f, 0f, 19.4f));

            return
                IsOutfieldBall(
                    defaultFrame,
                    point);
        }

        private static Vector3 ChoosePitcherBackup(
            BaseballFieldFrame frame,
            Vector3 localBall,
            Vector3 firstBackup,
            Vector3 homeBackup)
        {
            // Positive field-local X is first-base side.
            bool firstSide =
                localBall.x >= -2f &&
                localBall.z <= 42f;

            return firstSide
                ? firstBackup
                : homeBackup;
        }

        private static string ChoosePitcherPurpose(
            Vector3 localBall)
        {
            bool firstSide =
                localBall.x >= -2f &&
                localBall.z <= 42f;

            return firstSide
                ? "1루 백업"
                : "홈 백업";
        }
    }
}
