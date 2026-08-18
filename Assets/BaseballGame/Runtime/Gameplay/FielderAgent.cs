using System;
using UnityEngine;

namespace PortfolioBaseball.Gameplay
{
    public enum FielderState
    {
        Ready,
        Chasing,
        Fielding,
        Throwing,
        Returning
    }

    public sealed class FielderAgent : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float moveSpeed = 9f;
        [SerializeField, Min(.1f)] private float fieldRadius = 1.15f;
        [SerializeField, Min(.5f)] private float catchHeight = 2.35f;
        [SerializeField, Range(2f, 15f)] private float maxAirReadCorrectionMeters = 10f;
        [SerializeField, Range(.5f, 8f)] private float airReadResponsiveness = 4.5f;
        [SerializeField, Range(.05f, 1.2f)] private float groundBallLeadSeconds = .42f;
        [SerializeField, Range(1f, 12f)] private float maxGroundBallLeadMeters = 6.5f;

        private Vector3 _home;
        private Quaternion _homeRotation;
        private Vector3 _target;
        private Baseball _trackedBall;
        private bool _configured;
        private bool _ballGrounded;
        private FielderMotionController _motion;

        public FielderState State { get; private set; } = FielderState.Ready;
        public float FieldRadius => fieldRadius;
        public Vector3 HomePosition => _home;
        public Quaternion HomeRotation => _homeRotation;
        public float MoveSpeed => moveSpeed;

        public event Action<FielderAgent, Baseball, bool> BallFielded;

        private void Awake()
        {
            _home = transform.position;
            _homeRotation = transform.rotation;
            _configured = true;
        }

        public void Configure(float speed, float radius)
        {
            moveSpeed = Mathf.Max(1f, speed);
            fieldRadius = Mathf.Max(.1f, radius);
            _home = transform.position;
            _homeRotation = transform.rotation;
            _configured = true;
            State = FielderState.Ready;
        }

        public void SetMotionController(
            FielderMotionController motion)
        {
            _motion = motion;
        }

        public float SqrDistanceTo(Vector3 point)
        {
            Vector3 planarTarget = point;
            planarTarget.y = transform.position.y;
            return (transform.position - planarTarget).sqrMagnitude;
        }

        public void Chase(Baseball ball, Vector3 target)
        {
            if (!_configured)
                _home = transform.position;

            _trackedBall = ball;
            _ballGrounded = false;
            SetTarget(target);
            State = FielderState.Chasing;
            _motion?.PlayReadyField();
        }

        public void Retarget(Vector3 target, bool ballGrounded)
        {
            if (State != FielderState.Chasing)
                return;

            _ballGrounded = ballGrounded;
            SetTarget(target);
        }

        public void ChaseGroundBall(
            Baseball ball,
            Vector3 currentBallPosition)
        {
            if (ball == null)
                return;

            _trackedBall = ball;
            _ballGrounded = true;

            SetTarget(
                currentBallPosition);

            State =
                FielderState.Chasing;

            _motion?.PlayReadyField();
            _motion?.SetRunning(true);
        }

        public void MarkBallGrounded(Vector3 landingPoint)
        {
            _ballGrounded = true;

            if (_trackedBall != null)
            {
                SetTarget(
                    PredictGroundBallIntercept());
            }
            else
            {
                SetTarget(landingPoint);
            }
        }

        public void MoveToCutoff(Vector3 target)
        {
            MoveToSupport(target);
        }

        public void MoveToSupport(Vector3 target)
        {
            _trackedBall = null;
            _ballGrounded = false;
            SetTarget(target);
            State = FielderState.Chasing;
        }

        public void PrepareReceive(
            Vector3 throwFrom)
        {
            _motion?.PlayReceive(
                throwFrom);
        }

        public void BeginThrow(
            Vector3 target)
        {
            State =
                FielderState.Throwing;

            _motion?.PlayThrow(
                target);
        }

        public bool IsNear(Vector3 point, float radius)
        {
            Vector3 a = transform.position;
            Vector3 b = point;
            a.y = 0f;
            b.y = 0f;
            return (a - b).sqrMagnitude <= radius * radius;
        }

        public bool TryInterceptLiveBall(
            Baseball ball)
        {
            if (ball == null ||
                State == FielderState.Throwing)
                return false;

            Vector3 ballPosition =
                ball.transform.position;

            Vector3 planarBall =
                ballPosition;

            planarBall.y =
                transform.position.y;

            float planarDistance =
                Vector3.Distance(
                    transform.position,
                    planarBall);

            float verticalReach =
                Mathf.Abs(
                    ballPosition.y -
                    (transform.position.y + 1.35f));

            bool groundLike =
                ballPosition.y <=
                    transform.position.y + .65f ||
                (ball.Body != null &&
                 ball.Body.linearVelocity.y <= .35f &&
                 ballPosition.y <=
                    transform.position.y + 1.05f);

            // Grounders must be fielded through the chase/ground-ball path so
            // the pitcher visibly attacks the ball instead of freezing and
            // instantly producing a throw.
            if (groundLike)
                return false;

            // Only true comeback line drives can be intercepted immediately.
            if (planarDistance >
                    fieldRadius * 1.20f ||
                verticalReach >
                    catchHeight * .62f)
            {
                return false;
            }

            _trackedBall = ball;
            _ballGrounded = false;
            CompleteFielding(true);
            return true;
        }

        public void ResetToHomeImmediate()
        {
            _trackedBall = null;
            _ballGrounded = false;
            _target = _home;

            transform.SetPositionAndRotation(
                _home,
                _homeRotation);

            State = FielderState.Ready;
            _motion?.SetRunning(false);
            _motion?.ResetPose();
        }

        public void ReturnHome()
        {
            _trackedBall = null;
            _ballGrounded = false;
            _target = _home;
            State = FielderState.Returning;
            _motion?.ResetPose();
            _motion?.SetRunning(true);
        }

        private void SetTarget(Vector3 target)
        {
            _target = target;
            _target.y = transform.position.y;
        }

        private void Update()
        {
            if (State != FielderState.Chasing &&
                State != FielderState.Returning)
                return;

            if (State == FielderState.Chasing &&
                _ballGrounded &&
                _trackedBall != null)
            {
                _target =
                    PredictGroundBallIntercept();

                _target.y =
                    transform.position.y;
            }

            if (State == FielderState.Chasing &&
                !_ballGrounded &&
                _trackedBall != null)
            {
                Vector3 airIntercept;

                if (TryPredictAirCatchPoint(
                        out airIntercept))
                {
                    Vector3 correction =
                        airIntercept - _target;

                    correction.y = 0f;

                    if (correction.magnitude >
                        maxAirReadCorrectionMeters)
                    {
                        correction =
                            correction.normalized *
                            maxAirReadCorrectionMeters;
                    }

                    Vector3 desiredTarget =
                        _target + correction;

                    desiredTarget.y =
                        transform.position.y;

                    _target =
                        Vector3.Lerp(
                            _target,
                            desiredTarget,
                            Time.deltaTime *
                            airReadResponsiveness);
                }
            }

            Vector3 movementDirection =
                _target - transform.position;

            _motion?.SetRunning(
                movementDirection.sqrMagnitude > .02f);

            _motion?.FaceMovement(
                movementDirection);

            transform.position = Vector3.MoveTowards(
                transform.position,
                _target,
                moveSpeed * Time.deltaTime);

            if (State == FielderState.Returning)
            {
                if ((transform.position - _home).sqrMagnitude <= .02f)
                {
                    State = FielderState.Ready;
                    transform.rotation =
                        _homeRotation;
                    _motion?.SetRunning(false);
                    _motion?.ResetPose();
                }

                return;
            }

            if (_trackedBall == null)
            {
                // Cutoff movement has no tracked ball. Stay at the target once
                // the relay position is reached until the coordinator releases us.
                if ((_target - transform.position).sqrMagnitude <= .02f)
                {
                    State = FielderState.Fielding;
                    _motion?.SetRunning(false);
                }

                return;
            }

            // While the ball is airborne, keep running to the defensive
            // read / expected landing point. Do NOT chase the ball's current
            // horizontal position. Otherwise an outfielder who starts near the
            // read target can run all the way toward the pitcher while the ball
            // is still travelling through the infield.
            //
            // After first ground contact, PredictGroundBallIntercept() above
            // takes over and continuously leads the rolling ball.
            Vector3 ballPosition =
                _trackedBall.Body != null
                    ? _trackedBall.Body.position
                    : _trackedBall.transform.position;
            Vector3 planarBall = ballPosition;
            planarBall.y = transform.position.y;

            float planarDistance =
                Vector3.Distance(transform.position, planarBall);

            if (_ballGrounded)
            {
                if (planarDistance <= fieldRadius)
                    CompleteFielding(false);
                return;
            }

            // Fly-ball out requires the fielder to physically reach the ball
            // before first ground contact. Use the fielder's actual catch
            // volume rather than the old 55% height restriction; that old
            // restriction made an outfielder stand under a routine fly ball
            // and wait until it hit the grass.
            float catchPointY =
                transform.position.y + 1.35f;

            float verticalReach =
                Mathf.Abs(
                    ballPosition.y -
                    catchPointY);

            bool descending =
                _trackedBall.Body != null &&
                _trackedBall.Body.linearVelocity.y <= .15f;

            bool insideCatchCylinder =
                planarDistance <=
                    fieldRadius * 1.35f &&
                verticalReach <=
                    catchHeight;

            if (descending &&
                insideCatchCylinder)
            {
                CompleteFielding(true);
            }
        }

        private bool TryPredictAirCatchPoint(
            out Vector3 predicted)
        {
            predicted = _target;

            if (_trackedBall == null ||
                _trackedBall.Body == null)
            {
                return false;
            }

            Rigidbody body =
                _trackedBall.Body;

            if (body.isKinematic)
                return false;

            Vector3 position =
                body.position;

            Vector3 velocity =
                body.linearVelocity;

            float catchY =
                transform.position.y +
                Mathf.Clamp(
                    1.35f,
                    .8f,
                    catchHeight);

            float gravityY =
                Physics.gravity.y;

            // Solve:
            // y(t) = y0 + vy*t + 0.5*g*t^2 = catchY
            float a =
                .5f * gravityY;

            float b =
                velocity.y;

            float c =
                position.y - catchY;

            float discriminant =
                b * b -
                4f * a * c;

            if (discriminant < 0f ||
                Mathf.Abs(a) < .0001f)
            {
                return false;
            }

            float sqrt =
                Mathf.Sqrt(
                    discriminant);

            float t1 =
                (-b - sqrt) /
                (2f * a);

            float t2 =
                (-b + sqrt) /
                (2f * a);

            float time =
                float.PositiveInfinity;

            if (t1 > .02f)
                time = t1;

            if (t2 > .02f &&
                t2 < time)
            {
                time = t2;
            }

            if (float.IsPositiveInfinity(time) ||
                time > 4.5f)
            {
                return false;
            }

            // We want the descending crossing of catch height. If the first
            // positive solution is still ascending, prefer the later root.
            float verticalAtTime =
                velocity.y +
                gravityY * time;

            if (verticalAtTime > .15f)
            {
                float later =
                    Mathf.Max(t1, t2);

                if (later > .02f &&
                    later <= 4.5f)
                {
                    time = later;
                }
            }

            Vector3 horizontalVelocity =
                velocity;

            horizontalVelocity.y = 0f;

            predicted =
                position +
                horizontalVelocity *
                time;

            predicted.y =
                transform.position.y;

            return true;
        }

        private Vector3 PredictGroundBallIntercept()
        {
            if (_trackedBall == null)
                return _target;

            Vector3 ballPosition =
                _trackedBall.Body != null
                    ? _trackedBall.Body.position
                    : _trackedBall.transform.position;

            Vector3 velocity =
                _trackedBall.Body != null
                    ? _trackedBall.Body.linearVelocity
                    : Vector3.zero;

            velocity.y = 0f;

            Vector3 lead =
                velocity *
                groundBallLeadSeconds;

            if (lead.magnitude >
                maxGroundBallLeadMeters)
            {
                lead =
                    lead.normalized *
                    maxGroundBallLeadMeters;
            }

            Vector3 predicted =
                ballPosition + lead;

            predicted.y =
                transform.position.y;

            return predicted;
        }

        private void CompleteFielding(bool airborneCatch)
        {
            if (_trackedBall == null)
                return;

            State = FielderState.Fielding;
            _trackedBall.Stop();

            _motion?.SetRunning(false);
            _motion?.PlayCatch(
                airborneCatch);

            BallFielded?.Invoke(
                this,
                _trackedBall,
                airborneCatch);
        }
    }
}
