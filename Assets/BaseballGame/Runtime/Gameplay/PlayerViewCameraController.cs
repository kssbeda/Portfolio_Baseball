using UnityEngine;

namespace PortfolioBaseball.Gameplay
{
    public enum PlayerViewMode
    {
        Offense,
        Defense,
        BallFlight,
        Fielding,
        ThrowPlay
    }

    /// <summary>
    /// Player-view camera plus lightweight broadcast framing.
    /// Gameplay never depends on this class; it only reads world targets.
    /// </summary>
    public sealed class PlayerViewCameraController : MonoBehaviour
    {
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private Transform offenseView;
        [SerializeField] private Transform defenseView;

        [Header("Damping")]
        [SerializeField, Min(1f)] private float positionDamping = 8.5f;
        [SerializeField, Min(1f)] private float rotationDamping = 10.5f;

        [Header("FOV")]
        [SerializeField] private float offenseFov = 50f;
        [SerializeField] private float defenseFov = 43f;
        [SerializeField] private float ballFlightFov = 56f;
        [SerializeField] private float fieldingFov = 52f;
        [SerializeField] private float throwPlayFov = 48f;

        private Camera _camera;
        private Transform _ballTarget;
        private Transform _fielderTarget;
        private Transform _throwerTarget;
        private Transform _receiverTarget;

        private Vector3 _predictedLanding;
        private Vector3 _throwFallbackTarget;
        private Vector3 _fixedThrowerPosition;
        private bool _useFixedThrower;
        private float _impactFovOffset;
        private float _impactDecay = 7f;
        private float _impactShakeAmplitude;
        private float _impactShakeDecay = 11f;
        private float _impactShakePhase;

        private PlayerViewMode _mode =
            PlayerViewMode.Offense;

        public PlayerViewMode Mode => _mode;

        public void Configure(
            Transform cameraTarget,
            Transform offense,
            Transform defense)
        {
            cameraTransform = cameraTarget;
            offenseView = offense;
            defenseView = defense;

            _camera =
                cameraTarget != null
                    ? cameraTarget.GetComponent<Camera>()
                    : null;

            if (cameraTransform != null &&
                offenseView != null)
            {
                cameraTransform.SetPositionAndRotation(
                    offenseView.position,
                    offenseView.rotation);
            }
        }

        public void PlayContactImpact(
            ContactQuality quality)
        {
            _impactFovOffset =
                quality switch
                {
                    ContactQuality.Perfect => -8f,
                    ContactQuality.Normal => -4f,
                    ContactQuality.Weak => -2f,
                    _ => 0f
                };

            _impactShakeAmplitude =
                quality switch
                {
                    ContactQuality.Perfect => .16f,
                    ContactQuality.Normal => .09f,
                    ContactQuality.Weak => .04f,
                    _ => 0f
                };

            _impactShakePhase = 0f;
        }

        public void PlayResultImpact(
            BattedBallOutcome outcome)
        {
            _impactFovOffset =
                outcome switch
                {
                    BattedBallOutcome.HomeRun => -10f,
                    BattedBallOutcome.Triple => -6f,
                    BattedBallOutcome.Double => -4f,
                    _ => _impactFovOffset
                };
        }

        public void SetOffenseView()
        {
            ClearDynamicTargets();
            _mode = PlayerViewMode.Offense;
        }

        public void SetDefenseView()
        {
            ClearDynamicTargets();
            _mode = PlayerViewMode.Defense;
        }

        public void FollowBall(
            Baseball ball)
        {
            FollowBattedBall(
                ball,
                ball != null
                    ? ball.transform.position
                    : Vector3.zero,
                null);
        }

        public void FollowBattedBall(
            Baseball ball,
            Vector3 predictedLanding,
            FielderAgent assignedFielder)
        {
            if (ball == null)
                return;

            _mode =
                PlayerViewMode.BallFlight;

            _ballTarget =
                ball.transform;

            _fielderTarget =
                assignedFielder != null
                    ? assignedFielder.transform
                    : null;

            _predictedLanding =
                predictedLanding;

            _throwerTarget = null;
            _receiverTarget = null;
            _useFixedThrower = false;
        }

        public void FocusFielding(
            Baseball ball,
            FielderAgent fielder)
        {
            _mode =
                PlayerViewMode.Fielding;

            _ballTarget =
                ball != null
                    ? ball.transform
                    : null;

            _fielderTarget =
                fielder != null
                    ? fielder.transform
                    : null;

            _throwerTarget = null;
            _receiverTarget = null;
        }

        public void FrameThrow(
            Transform thrower,
            Transform receiver,
            Vector3 fallbackTarget)
        {
            _mode =
                PlayerViewMode.ThrowPlay;

            _throwerTarget = thrower;
            _receiverTarget = receiver;
            _useFixedThrower = false;
            _throwFallbackTarget =
                fallbackTarget;

            _ballTarget = null;
            _fielderTarget = null;
        }

        public void FrameThrow(
            Vector3 throwerPosition,
            Transform receiver,
            Vector3 fallbackTarget)
        {
            _mode =
                PlayerViewMode.ThrowPlay;

            _throwerTarget = null;
            _fixedThrowerPosition =
                throwerPosition;
            _useFixedThrower = true;

            _receiverTarget = receiver;
            _throwFallbackTarget =
                fallbackTarget;

            _ballTarget = null;
            _fielderTarget = null;
        }

        private void LateUpdate()
        {
            if (cameraTransform == null)
                return;

            Vector3 targetPosition;
            Quaternion targetRotation;
            float targetFov;

            switch (_mode)
            {
                case PlayerViewMode.Defense:
                    if (!TryStaticView(
                            defenseView,
                            defenseFov,
                            out targetPosition,
                            out targetRotation,
                            out targetFov))
                        return;
                    break;

                case PlayerViewMode.BallFlight:
                    BuildBallFlightShot(
                        out targetPosition,
                        out targetRotation,
                        out targetFov);
                    break;

                case PlayerViewMode.Fielding:
                    BuildFieldingShot(
                        out targetPosition,
                        out targetRotation,
                        out targetFov);
                    break;

                case PlayerViewMode.ThrowPlay:
                    BuildThrowShot(
                        out targetPosition,
                        out targetRotation,
                        out targetFov);
                    break;

                default:
                    if (!TryStaticView(
                            offenseView,
                            offenseFov,
                            out targetPosition,
                            out targetRotation,
                            out targetFov))
                        return;
                    break;
            }

            float pt =
                1f -
                Mathf.Exp(
                    -positionDamping *
                    Time.deltaTime);

            float rt =
                1f -
                Mathf.Exp(
                    -rotationDamping *
                    Time.deltaTime);

            if (_impactShakeAmplitude > .001f)
            {
                _impactShakePhase +=
                    Time.deltaTime * 38f;

                Vector3 shake =
                    cameraTransform.right *
                    (Mathf.Sin(
                        _impactShakePhase) *
                     _impactShakeAmplitude);

                shake +=
                    cameraTransform.up *
                    (Mathf.Sin(
                        _impactShakePhase * 1.73f) *
                     _impactShakeAmplitude *
                     .55f);

                targetPosition += shake;

                _impactShakeAmplitude =
                    Mathf.Lerp(
                        _impactShakeAmplitude,
                        0f,
                        1f -
                        Mathf.Exp(
                            -_impactShakeDecay *
                            Time.deltaTime));
            }

            cameraTransform.position =
                Vector3.Lerp(
                    cameraTransform.position,
                    targetPosition,
                    pt);

            cameraTransform.rotation =
                Quaternion.Slerp(
                    cameraTransform.rotation,
                    targetRotation,
                    rt);

            if (_camera != null)
            {
                float impactTargetFov =
                    Mathf.Clamp(
                        targetFov +
                        _impactFovOffset,
                        32f,
                        68f);

                _camera.fieldOfView =
                    Mathf.Lerp(
                        _camera.fieldOfView,
                        impactTargetFov,
                        rt);

                _impactFovOffset =
                    Mathf.Lerp(
                        _impactFovOffset,
                        0f,
                        1f -
                        Mathf.Exp(
                            -_impactDecay *
                            Time.deltaTime));
            }
        }

        private void BuildBallFlightShot(
            out Vector3 position,
            out Quaternion rotation,
            out float fov)
        {
            if (_ballTarget == null)
            {
                BuildFieldingShot(
                    out position,
                    out rotation,
                    out fov);
                return;
            }

            Vector3 ball =
                _ballTarget.position;

            Vector3 landing =
                _predictedLanding;

            Vector3 planarDirection =
                landing - ball;

            planarDirection.y = 0f;

            if (planarDirection.sqrMagnitude <
                .01f)
            {
                planarDirection =
                    Vector3.forward;
            }

            planarDirection.Normalize();

            // Immediately after contact, stay behind the ball like a gameplay
            // camera. As it approaches a defender, blend the composition toward
            // the defender so the catch is readable.
            float fielderBlend = 0f;

            if (_fielderTarget != null)
            {
                Vector3 toFielder =
                    _fielderTarget.position -
                    ball;

                toFielder.y = 0f;

                fielderBlend =
                    1f -
                    Mathf.Clamp01(
                        toFielder.magnitude /
                        18f);
            }

            Vector3 focus =
                ball;

            if (_fielderTarget != null)
            {
                focus =
                    Vector3.Lerp(
                        ball,
                        (_fielderTarget.position +
                         ball) * .5f,
                        fielderBlend * .75f);
            }

            float height =
                Mathf.Clamp(
                    7f + ball.y * .22f,
                    7f,
                    15f);

            float backDistance =
                Mathf.Lerp(
                    11f,
                    16f,
                    Mathf.Clamp01(
                        ball.y / 18f));

            position =
                focus -
                planarDirection *
                backDistance +
                Vector3.up *
                height;

            rotation =
                LookAt(
                    position,
                    focus +
                    Vector3.up * 1.2f);

            fov =
                Mathf.Lerp(
                    ballFlightFov,
                    fieldingFov,
                    fielderBlend);
        }

        private void BuildFieldingShot(
            out Vector3 position,
            out Quaternion rotation,
            out float fov)
        {
            // Broadcast overview: keep the diamond, the fielder and the ball
            // readable together instead of zooming tightly onto the catch.
            Vector3 ball =
                _ballTarget != null
                    ? _ballTarget.position
                    : _predictedLanding;

            Vector3 fielder =
                _fielderTarget != null
                    ? _fielderTarget.position
                    : ball;

            Vector3 focus =
                Vector3.Lerp(
                    new Vector3(0f, 0f, 27f),
                    (ball + fielder) * .5f,
                    .42f);

            position =
                new Vector3(
                    focus.x * .20f,
                    66f,
                    24f);

            rotation =
                LookAt(
                    position,
                    new Vector3(
                        focus.x * .20f,
                        0f,
                        27f));

            fov = 58f;
        }

        private void BuildThrowShot(
            out Vector3 position,
            out Quaternion rotation,
            out float fov)
        {
            Vector3 thrower =
                _throwerTarget != null
                    ? _throwerTarget.position
                    : _useFixedThrower
                        ? _fixedThrowerPosition
                        : Vector3.zero;

            Vector3 receiver =
                _receiverTarget != null
                    ? _receiverTarget.position
                    : _throwFallbackTarget;

            // High broadcast camera intentionally frames the whole diamond.
            // The viewer can see where the ball is thrown, which base is
            // covered and where runners are advancing in one shot.
            Vector3 playMidpoint =
                (thrower + receiver) * .5f;

            Vector3 fieldCenter =
                new Vector3(
                    playMidpoint.x * .18f,
                    0f,
                    25f);

            position =
                new Vector3(
                    fieldCenter.x,
                    70f,
                    22f);

            rotation =
                LookAt(
                    position,
                    new Vector3(
                        fieldCenter.x,
                        0f,
                        25f));

            fov = 60f;
        }

        private static Quaternion LookAt(
            Vector3 cameraPosition,
            Vector3 target)
        {
            Vector3 direction =
                target - cameraPosition;

            if (direction.sqrMagnitude <
                .001f)
                return Quaternion.identity;

            return
                Quaternion.LookRotation(
                    direction.normalized,
                    Vector3.up);
        }

        private static bool TryStaticView(
            Transform view,
            float fov,
            out Vector3 position,
            out Quaternion rotation,
            out float targetFov)
        {
            if (view == null)
            {
                position = Vector3.zero;
                rotation = Quaternion.identity;
                targetFov = fov;
                return false;
            }

            position = view.position;
            rotation = view.rotation;
            targetFov = fov;
            return true;
        }

        private void ClearDynamicTargets()
        {
            _ballTarget = null;
            _fielderTarget = null;
            _throwerTarget = null;
            _receiverTarget = null;
            _useFixedThrower = false;
        }
    }
}
