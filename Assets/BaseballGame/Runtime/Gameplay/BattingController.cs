using System;
using PortfolioBaseball.Data;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PortfolioBaseball.Gameplay
{
    public enum ContactQuality
    {
        Miss,
        Weak,
        Normal,
        Perfect
    }

    public readonly struct ContactResult
    {
        public readonly ContactQuality Quality;
        public readonly float ExitVelocity;
        public readonly float LaunchAngle;
        public readonly float SprayAngle;
        public readonly float TimingOffset;
        public readonly float AimError;
        public readonly string DirectionLabel;
        public readonly string ZoneHeightLabel;

        public ContactResult(
            ContactQuality quality,
            float exitVelocity,
            float launchAngle,
            float sprayAngle,
            float timingOffset,
            float aimError = 0f,
            string directionLabel = "",
            string zoneHeightLabel = "")
        {
            Quality = quality;
            ExitVelocity = exitVelocity;
            LaunchAngle = launchAngle;
            SprayAngle = sprayAngle;
            TimingOffset = timingOffset;
            AimError = aimError;
            DirectionLabel = directionLabel;
            ZoneHeightLabel = zoneHeightLabel;
        }
    }

    public sealed class BattingController : MonoBehaviour
    {
        [SerializeField] private BatterDefinition batter;
        [SerializeField, Range(.02f, .35f)] private float perfectWindow = .22f;
        [SerializeField, Range(.08f, .90f)] private float contactWindow = .78f;
        [SerializeField, Range(.15f, 2.2f)] private float aimContactRadius = 1.85f;
        [SerializeField, Range(.05f, 1.2f)] private float perfectAimRadius = .82f;
        [Header("9-Zone Batting Assist")]
        [SerializeField, Range(0f, 1f)] private float zoneAssistStrength = .997f;
        [SerializeField, Range(.01f, .5f)] private float sameZoneAimError = .02f;
        [SerializeField, Range(.03f, .8f)] private float adjacentZoneAimError = .09f;
        [Header("Portfolio-Friendly Contact")]
        [SerializeField, Range(0f, 1f)] private float fairBallAssist = .985f;
        [SerializeField, Range(6f, 40f)] private float maxAssistedSprayAngle = 12f;
        [SerializeField, Range(20f, 50f)] private float gapContactMinExitVelocity = 36f;
        [SerializeField, Range(8f, 30f)] private float gapContactMinLaunchAngle = 14f;
        [SerializeField, Range(10f, 35f)] private float gapContactMaxLaunchAngle = 24f;

        private PitchSnapshot _pitch;
        private bool _pitchAvailable;
        private Vector2 _battingAim;
        private int _selectedZone = 4;
        private bool _leftHanded;

        public int SelectedZone => _selectedZone;
        public bool IsLeftHanded => _leftHanded;

        public event Action<ContactResult> ContactResolved;

        public void Configure(BatterDefinition definition)
        {
            batter = definition;
        }

        public void SetAim(Vector2 normalizedAim)
        {
            _battingAim = Vector2.ClampMagnitude(normalizedAim, 1.25f);
            _selectedZone = ZoneFromNormalized(_battingAim);
        }

        public void SelectZone(int zoneIndex)
        {
            _selectedZone = Mathf.Clamp(zoneIndex, 0, 8);
            _battingAim = ZoneCenter(_selectedZone);
        }

        public void SetHandedness(bool leftHanded)
        {
            _leftHanded = leftHanded;
        }

        public void BeginPitch(PitchSnapshot snapshot)
        {
            _pitch = snapshot;
            _pitchAvailable = true;
        }

        public void EndPitch()
        {
            _pitchAvailable = false;
        }

        public void OnSwing(InputAction.CallbackContext context)
        {
            if (context.performed)
                SwingNow();
        }

        public void SwingNow()
        {
            if (!_pitchAvailable)
                return;

            _pitchAvailable = false;
            ResolveSwing(Time.time - _pitch.PlateArrivalTime);
        }

        private void ResolveSwing(float timingOffset)
        {
            if (batter == null)
            {
                ContactResolved?.Invoke(new ContactResult(
                    ContactQuality.Miss, 0f, 0f, 0f, timingOffset, 2f));
                return;
            }

            float absTiming = Mathf.Abs(timingOffset);
            float rawAimError = Vector2.Distance(
                _battingAim,
                _pitch.PlateOffsetNormalized);

            int pitchZone =
                ZoneFromNormalized(
                    _pitch.PlateOffsetNormalized);

            int zoneDistance =
                ZoneGridDistance(
                    _selectedZone,
                    pitchZone);

            float assistedAimError =
                zoneDistance == 0
                    ? Mathf.Min(
                        rawAimError,
                        sameZoneAimError)
                    : zoneDistance == 1
                        ? Mathf.Min(
                            rawAimError,
                            adjacentZoneAimError)
                        : rawAimError;

            float aimError =
                Mathf.Lerp(
                    rawAimError,
                    assistedAimError,
                    zoneAssistStrength);

            if (absTiming > contactWindow || aimError > aimContactRadius)
            {
                ContactResolved?.Invoke(new ContactResult(
                    ContactQuality.Miss, 0f, 0f, 0f, timingOffset, aimError));
                return;
            }

            float contactStat = batter.Contact / 100f;
            float powerStat = batter.Power / 100f;

            float timing01 = 1f - Mathf.Clamp01(absTiming / contactWindow);
            float aim01 = 1f - Mathf.Clamp01(aimError / aimContactRadius);

            float combined =
                timing01 * .42f +
                aim01 * .38f +
                contactStat * .20f;
            bool perfect = absTiming <= perfectWindow && aimError <= perfectAimRadius;

            ContactQuality quality = perfect
                ? ContactQuality.Perfect
                : combined >= .42f
                    ? ContactQuality.Normal
                    : ContactQuality.Weak;

            // Portfolio demo assist: selecting the same or adjacent 3x3 zone
            // should showcase the batting/fielding systems rather than punish
            // the player. Such contact is never weaker than Normal.
            if (zoneDistance <= 1 &&
                quality == ContactQuality.Weak)
            {
                quality =
                    ContactQuality.Normal;
            }

            float contactStrength =
                Mathf.Clamp01(
                    timing01 * .50f +
                    aim01 * .35f +
                    contactStat * .15f);

            ZoneContactProfile zoneProfile =
                ZoneContactModel.Evaluate(
                    _pitch.PlateOffsetNormalized,
                    _leftHanded);

            float exitVelocity =
                Mathf.Lerp(
                    25f,
                    51f,
                    Mathf.Clamp01(
                        powerStat * .72f +
                        contactStrength * .28f)) *
                zoneProfile.ExitVelocityMultiplier;

            float baseLaunchAngle = quality switch
            {
                ContactQuality.Weak =>
                    Mathf.Lerp(3f, 11f, contactStrength),

                ContactQuality.Perfect =>
                    Mathf.Lerp(18f, 29f, powerStat),

                _ =>
                    Mathf.Lerp(12f, 24f, contactStrength)
            };

            float launchAngle =
                Mathf.Clamp(
                    baseLaunchAngle +
                    zoneProfile.LaunchBias,
                    -2f,
                    36f);

            bool gapContact =
                quality != ContactQuality.Weak &&
                zoneDistance <= 1 &&
                timing01 >= .42f;

            if (gapContact)
            {
                exitVelocity =
                    Mathf.Max(
                        exitVelocity,
                        gapContactMinExitVelocity);

                launchAngle =
                    Mathf.Clamp(
                        launchAngle,
                        gapContactMinLaunchAngle,
                        gapContactMaxLaunchAngle);
            }

            // Timing still matters: early contact tends toward pull,
            // late contact tends toward the opposite field.
            float timingSpray =
                Mathf.Clamp(
                    -timingOffset / contactWindow,
                    -1f,
                    1f) *
                24f;

            float aimCorrection =
                Mathf.Clamp(
                    _battingAim.x -
                    _pitch.PlateOffsetNormalized.x,
                    -1f,
                    1f) *
                5f;

            float rawSprayAngle =
                zoneProfile.SprayBias +
                timingSpray +
                aimCorrection;

            // The 3x3 zone selection is the player's primary batting skill.
            // Once the selected zone is correct/adjacent and contact is made,
            // gently pull extreme spray angles back toward fair territory.
            // Poor timing still creates fouls, but ordinary contact should
            // produce a playable ball far more often.
            float zoneFairAssist =
                zoneDistance == 0
                    ? fairBallAssist
                    : zoneDistance == 1
                        ? fairBallAssist * .65f
                        : fairBallAssist * .20f;

            float timingFairAssist =
                Mathf.Lerp(
                    .35f,
                    1f,
                    timing01);

            float assistedSpray =
                Mathf.Lerp(
                    rawSprayAngle,
                    Mathf.Clamp(
                        rawSprayAngle,
                        -maxAssistedSprayAngle,
                        maxAssistedSprayAngle),
                    zoneFairAssist *
                    timingFairAssist);

            float qualityAdjustedSpray =
                quality switch
                {
                    // A perfect barrel should overwhelmingly produce a fair
                    // line drive/gap ball, not a foul-line lottery.
                    ContactQuality.Perfect =>
                        Mathf.Clamp(
                            assistedSpray * .22f,
                            -6f,
                            6f),

                    // Normal contact still has directional variety, but stays
                    // comfortably away from the foul lines most of the time.
                    ContactQuality.Normal =>
                        Mathf.Clamp(
                            assistedSpray * .58f,
                            -14f,
                            14f),

                    // Weak contact is where hooks/slices and foul balls belong.
                    _ =>
                        Mathf.Clamp(
                            assistedSpray,
                            -30f,
                            30f)
                };

            float sprayAngle =
                qualityAdjustedSpray;

            ContactResolved?.Invoke(new ContactResult(
                quality,
                exitVelocity,
                launchAngle,
                sprayAngle,
                timingOffset,
                aimError,
                zoneProfile.DirectionLabel,
                zoneProfile.HeightLabel));
        }

        private static int ZoneFromNormalized(
            Vector2 normalized)
        {
            int col =
                normalized.x < -.333f
                    ? 0
                    : normalized.x > .333f
                        ? 2
                        : 1;

            int row =
                normalized.y > .333f
                    ? 0
                    : normalized.y < -.333f
                        ? 2
                        : 1;

            return row * 3 + col;
        }

        private static Vector2 ZoneCenter(
            int zoneIndex)
        {
            int row = zoneIndex / 3;
            int col = zoneIndex % 3;

            return new Vector2(
                (col - 1) * .666f,
                (1 - row) * .666f);
        }

        private static int ZoneGridDistance(
            int a,
            int b)
        {
            int ar = a / 3;
            int ac = a % 3;
            int br = b / 3;
            int bc = b % 3;

            return Mathf.Max(
                Mathf.Abs(ar - br),
                Mathf.Abs(ac - bc));
        }
    }
}
