using System;
using System.Collections;
using UnityEngine;

namespace PortfolioBaseball.Gameplay
{
    public enum BattedBallOutcome
    {
        Foul,
        GroundOut,
        FlyOut,
        Single,
        Double,
        Triple,
        HomeRun
    }

    public readonly struct BattedBallResult
    {
        public readonly BattedBallOutcome Outcome;
        public readonly Vector3 LandingPosition;
        public readonly float Distance;

        public BattedBallResult(
            BattedBallOutcome outcome,
            Vector3 landingPosition,
            float distance)
        {
            Outcome = outcome;
            LandingPosition = landingPosition;
            Distance = distance;
        }
    }

    public readonly struct BallLaunchSnapshot
    {
        public readonly Baseball Ball;
        public readonly Vector3 Velocity;
        public readonly Vector3 PredictedLanding;
        public readonly bool PredictedFair;
        public readonly float PredictedDistance;
        public readonly BaseId SuggestedDestination;
        public readonly Vector3 InitialFieldingTarget;
        public readonly bool InfieldBallCandidate;

        public BallLaunchSnapshot(
            Baseball ball,
            Vector3 velocity,
            Vector3 predictedLanding,
            bool predictedFair,
            float predictedDistance,
            BaseId suggestedDestination,
            Vector3 initialFieldingTarget,
            bool infieldBallCandidate)
        {
            Ball = ball;
            Velocity = velocity;
            PredictedLanding = predictedLanding;
            PredictedFair = predictedFair;
            PredictedDistance = predictedDistance;
            SuggestedDestination = suggestedDestination;
            InitialFieldingTarget = initialFieldingTarget;
            InfieldBallCandidate = infieldBallCandidate;
        }
    }

    public sealed class BattedBallFlightController : MonoBehaviour
    {
        [SerializeField] private Transform homePlate;
        [SerializeField] private Transform firstBase;
        [SerializeField] private Transform secondBase;
        [SerializeField] private Transform thirdBase;
        [SerializeField, Min(30f)] private float homeRunDistance = 95f;
        [SerializeField, Min(.5f)] private float maxFlightSeconds = 8f;
        [SerializeField] private float backspinRadians = 35f;
        [SerializeField] private float lateFlightDownwardAcceleration = 18f;

        private Baseball _ball;
        private PitchController _owner;
        private float _launchTime;
        private bool _resolved;
        private bool _groundContactEvaluated;
        private bool _fairAtFirstGroundContact;
        private bool _predictedFair;
        private bool _launchDirectionFair;
        private bool _fairLockedPastBases;
        private Vector3 _launchOrigin;
        private Vector3 _launchForward;
        private Vector3 _authoritativeLaunchVelocity;
        private float _maxForwardProgress;
        private float _launchPhysicsGuardUntil;
        private ContactResult _contact;

        public event Action<BallLaunchSnapshot> BallLaunched;
        public event Action<Vector3, bool> FirstGroundContact;
        public event Action<BaseId> FairLandingDestinationChanged;
        public event Action<BattedBallResult> PlayResolved;

        public bool IsActive => _ball != null;
        public Baseball CurrentBall => _ball;

        public void Launch(
            Baseball ball,
            PitchController owner,
            ContactResult contact)
        {
            if (_ball != null)
                ForceRecycle();

            _ball = ball;
            _owner = owner;
            _contact = contact;
            _resolved = false;
            _groundContactEvaluated = false;
            _fairAtFirstGroundContact = false;
            _predictedFair = true;
            _launchDirectionFair = true;
            _fairLockedPastBases = false;
            _launchTime = Time.time;

            BaseballFieldFrame fieldFrame =
                GetFieldFrame();

            Vector3 rawPitchPosition =
                ball.transform.position;

            Vector3 contactPosition =
                CreateBattedContactPosition(
                    fieldFrame,
                    rawPitchPosition);

            _ball.PrepareForBattedContact(
                contactPosition);

            _launchOrigin =
                contactPosition;

            _launchForward =
                GetFieldForward();

            _maxForwardProgress = 0f;

            _ball.CollisionEntered += OnBallCollision;

            Vector3 velocity =
                CreateLaunchVelocity(contact);

            _authoritativeLaunchVelocity =
                velocity;

            // During the pitch -> batted-ball handoff Unity may still solve an
            // old contact manifold from the pitched ball. For a few fixed
            // steps, preserve the new batted-ball horizontal velocity so that
            // a stale catcher/dirt contact cannot reverse a fair hit.
            _launchPhysicsGuardUntil =
                Time.time + .18f;

            Vector3 predictedLanding =
                BallisticsUtility.PredictLanding(
                    ball.transform.position,
                    velocity,
                    homePlate.position.y - .8f);

            Vector3 planarVelocity =
                new Vector3(
                    velocity.x,
                    0f,
                    velocity.z);

            Vector3 spinAxis =
                planarVelocity.sqrMagnitude > .001f
                    ? Vector3.Cross(
                        Vector3.up,
                        planarVelocity.normalized)
                    : Vector3.right;

            Vector3 spin =
                spinAxis.normalized *
                backspinRadians;

            _ball.Launch(velocity, spin);
            _ball.PlayBattedBallTrail(
                contact.Quality);

            Vector3 directionProbe =
                homePlate.position +
                new Vector3(
                    velocity.x,
                    0f,
                    velocity.z)
                    .normalized *
                30f;

            _launchDirectionFair =
                HasFieldGeometry() &&
                BaseballFairFoulRule.IsFair(
                    homePlate.position,
                    firstBase.position,
                    thirdBase.position,
                    directionProbe);

            bool predictedFair =
                HasFieldGeometry() &&
                BaseballFairFoulRule.IsFair(
                    homePlate.position,
                    firstBase.position,
                    thirdBase.position,
                    predictedLanding);

            _predictedFair =
                predictedFair;

#if UNITY_EDITOR || DEVELOPMENT_BUILD
            float launchFieldAngle =
                fieldFrame.IsValid
                    ? fieldFrame.SignedAngleFromForward(
                        velocity)
                    : 0f;

            Vector3 rawLocal =
                fieldFrame.ToFieldLocal(
                    rawPitchPosition);

            Vector3 contactLocal =
                fieldFrame.ToFieldLocal(
                    contactPosition);

            Debug.Log(
                $"[BallLaunchAudit] spray={contact.SprayAngle:0.0}° " +
                $"fieldAngle={launchFieldAngle:0.0}° " +
                $"directionFair={_launchDirectionFair} " +
                $"predictedFair={_predictedFair} " +
                $"rawPitchLocal=({rawLocal.x:0.00},{rawLocal.z:0.00}) " +
                $"contactLocal=({contactLocal.x:0.00},{contactLocal.z:0.00}) " +
                $"predicted=({predictedLanding.x:0.0}, {predictedLanding.z:0.0})");
#endif

            float predictedDistance =
                HorizontalDistance(
                    predictedLanding);

            BaseId suggestedDestination =
                ClassifyRunnerDestination(
                    predictedDistance,
                    contact);

            bool infieldBallCandidate =
                IsInfieldBallCandidate(
                    contact,
                    predictedDistance);

            Vector3 initialFieldingTarget =
                CreateInitialFieldingTarget(
                    ball.transform.position,
                    velocity,
                    predictedLanding,
                    contact,
                    infieldBallCandidate);

            BallLaunched?.Invoke(
                new BallLaunchSnapshot(
                    ball,
                    velocity,
                    predictedLanding,
                    predictedFair,
                    predictedDistance,
                    suggestedDestination,
                    initialFieldingTarget,
                    infieldBallCandidate));
        }

        public void ResolveDefensivePlay(
            bool batterOut,
            BaseId safeBase)
        {
            if (_ball == null ||
                _resolved)
                return;

            if (batterOut)
            {
                Resolve(
                    BattedBallOutcome.GroundOut,
                    _ball.transform.position);
                return;
            }

            Resolve(
                OutcomeForSafeBase(
                    safeBase),
                _ball.transform.position);
        }

        public void ResolveNoThrowSafe(
            BaseId safeBase)
        {
            if (_ball == null ||
                _resolved)
                return;

            Resolve(
                OutcomeForSafeBase(
                    safeBase),
                _ball.transform.position);
        }

        public void ResolveAirOut()
        {
            if (_ball == null || _resolved)
                return;

            Resolve(
                BattedBallOutcome.FlyOut,
                _ball.transform.position);
        }

        public void ResolveNoPlaySingle()
        {
            if (_ball == null || _resolved)
                return;

            Resolve(
                BattedBallOutcome.Single,
                _ball.transform.position);
        }

        private void Update()
        {
            if (_ball == null || _resolved)
                return;

            if (!_groundContactEvaluated)
            {
                Rigidbody body =
                    _ball.Body;

                if (body != null &&
                    !body.isKinematic &&
                    Time.time <
                        _launchPhysicsGuardUntil)
                {
                    Vector3 currentVelocity =
                        body.linearVelocity;

                    Vector3 guardedHorizontal =
                        new Vector3(
                            _authoritativeLaunchVelocity.x,
                            0f,
                            _authoritativeLaunchVelocity.z);

                    body.linearVelocity =
                        new Vector3(
                            guardedHorizontal.x,
                            Mathf.Max(
                                currentVelocity.y,
                                _authoritativeLaunchVelocity.y *
                                .72f),
                            guardedHorizontal.z);
                }

                Vector3 position =
                    _ball.Body != null
                        ? _ball.Body.position
                        : _ball.transform.position;

                float forwardProgress =
                    Vector3.Dot(
                        position -
                        _launchOrigin,
                        _launchForward);

                _maxForwardProgress =
                    Mathf.Max(
                        _maxForwardProgress,
                        forwardProgress);

                // A batted ball whose authoritative launch direction is fair
                // must never disappear behind home because of a physics handoff
                // error. If that ever happens after the guard window, resolve
                // it as a foul/dead ball instead of allowing an endless fall.
                if (_launchDirectionFair &&
                    Time.time >=
                        _launchPhysicsGuardUntil &&
                    forwardProgress < -1.25f)
                {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                    Debug.Log(
                        $"[BattedBallFailsafe] wrong-way-flight " +
                        $"forward={forwardProgress:0.00}m");
#endif
                    ResolveFoulImmediately(
                        position,
                        "wrong-way-flight-failsafe");
                    return;
                }
            }

            // Fair/foul is decided exactly once at the first valid ground
            // contact. Never flip a visually fair hit to foul on later bounces.
            if (!_groundContactEvaluated &&
                Time.time - _launchTime >=
                    maxFlightSeconds)
            {
                Rigidbody body =
                    _ball.Body;

                if (body != null &&
                    !body.isKinematic)
                {
                    body.AddForce(
                        Vector3.down *
                        lateFlightDownwardAcceleration,
                        ForceMode.Acceleration);
                }
            }
        }

        private void OnBallCollision(
            Baseball ball,
            Collision collision)
        {
            if (ball != _ball || _resolved)
                return;

            if (collision.contactCount <= 0)
                return;

            ContactPoint contactPoint =
                collision.GetContact(0);

            BaseballOutfieldWall outfieldWall =
                collision.collider != null
                    ? collision.collider.GetComponent<
                        BaseballOutfieldWall>()
                    : null;

            // Fence play is independent of first-ground fair/foul state.
            // A fair ball may bounce on the grass and then reach the fence.
            if (outfieldWall != null)
            {
                ApplyOutfieldWallRebound(
                    ball,
                    contactPoint,
                    outfieldWall);

                return;
            }

            if (_groundContactEvaluated)
                return;

            BaseballGroundSurface groundSurface =
                collision.collider != null
                    ? collision.collider.GetComponent<
                        BaseballGroundSurface>()
                    : null;

            // Only an explicitly marked baseball ground surface can establish
            // the fair/foul landing. A fielder, wall, stand, bat, or other
            // collider is never allowed to become the "first bounce".
            if (groundSurface == null)
            {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                string ignoredName =
                    collision.collider != null
                        ? collision.collider.name
                        : "<null>";

                Debug.Log(
                    $"[FairFoulCollision] ignored={ignoredName}");
#endif
                return;
            }

            if (contactPoint.normal.y <= .35f)
                return;

            // Unity can emit a stale penetration/contact event immediately
            // after the pitched ball is teleported to the batting contact
            // point and switched back to dynamic physics. That stale event was
            // the source of visually fair balls being judged at z < 0.
            //
            // A real first bounce must occur AFTER the batted ball has actually
            // travelled forward from the plate. Track the furthest forward
            // position reached and reject any ground collision whose sampled
            // position is behind that already-observed flight path.
            Vector3 currentPosition =
                ball.Body != null
                    ? ball.Body.position
                    : ball.transform.position;

            float currentForward =
                Vector3.Dot(
                    currentPosition -
                    _launchOrigin,
                    _launchForward);

            _maxForwardProgress =
                Mathf.Max(
                    _maxForwardProgress,
                    currentForward);

            const float minimumRealFlightMeters =
                .55f;

            bool stalePostTeleportContact =
                currentForward <
                    minimumRealFlightMeters ||
                currentForward <
                    _maxForwardProgress - .40f;

            if (stalePostTeleportContact)
            {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                Debug.Log(
                    $"[FairFoulCollision] ignored-stale-ground " +
                    $"surface={groundSurface.Kind} " +
                    $"forwardFromContact={currentForward:0.00}m " +
                    $"maxForward={_maxForwardProgress:0.00}m " +
                    $"position=({currentPosition.x:0.00}," +
                    $"{currentPosition.z:0.00})");
#endif
                return;
            }

            _groundContactEvaluated = true;

            // ContactPoint.point is the actual physics surface contact. Use it
            // for rule geometry instead of Transform.position, which can be an
            // interpolated visual pose one frame behind Rigidbody simulation.
            Vector3 rulePosition =
                contactPoint.point;

            // Lift the contact point only for display/event consumers; X/Z are
            // the authoritative fair/foul coordinates.
            rulePosition.y =
                currentPosition.y;

            BaseballFieldFrame frame =
                GetFieldFrame();

            bool positionFair =
                HasFieldGeometry() &&
                BaseballFairFoulRule.IsFair(
                    homePlate.position,
                    firstBase.position,
                    thirdBase.position,
                    rulePosition);

            _fairAtFirstGroundContact =
                positionFair;

            // Once first-ground judgment is made, the result is locked.
            _fairLockedPastBases =
                _fairAtFirstGroundContact;

#if UNITY_EDITOR || DEVELOPMENT_BUILD
            Vector3 local =
                frame.IsValid
                    ? frame.ToFieldLocal(
                        rulePosition)
                    : Vector3.zero;

            float fieldAngle =
                frame.IsValid
                    ? frame.SignedAngleFromForward(
                        rulePosition -
                        frame.Home)
                    : 0f;

            Vector3 centerForward =
                ((firstBase.position +
                  thirdBase.position) * .5f -
                 homePlate.position);

            centerForward.y = 0f;
            centerForward.Normalize();

            Vector3 centerRight =
                Vector3.Cross(
                    Vector3.up,
                    centerForward);

            Vector3 landingDelta =
                rulePosition -
                homePlate.position;

            float forwardMeters =
                Vector3.Dot(
                    landingDelta,
                    centerForward);

            float lateralMeters =
                Vector3.Dot(
                    landingDelta,
                    centerRight);

            Debug.Log(
                $"[ImmediateFairFoul] fair={_fairAtFirstGroundContact} " +
                $"surface={groundSurface.Kind} " +
                $"positionFair={positionFair} " +
                $"forward={forwardMeters:0.00}m " +
                $"lateral={lateralMeters:0.00}m " +
                $"quality={_contact.Quality} " +
                $"spray={_contact.SprayAngle:0.0}° " +
                $"angle={fieldAngle:0.0}° " +
                $"local=({local.x:0.00},{local.z:0.00}) " +
                $"landing=({rulePosition.x:0.00},{rulePosition.z:0.00}) " +
                $"body=({currentPosition.x:0.00},{currentPosition.z:0.00}) " +
                $"forwardFromContact={currentForward:0.00}m");
#endif

            FirstGroundContact?.Invoke(
                rulePosition,
                _fairAtFirstGroundContact);

            if (!_fairAtFirstGroundContact)
            {
                ResolveFoulImmediately(
                    rulePosition,
                    "first-ground-locked");
                return;
            }

            float actualDistance =
                HorizontalDistance(
                    rulePosition);

            FairLandingDestinationChanged?.Invoke(
                ClassifyRunnerDestination(
                    actualDistance,
                    _contact));

            if (actualDistance >=
                    homeRunDistance &&
                _contact.Quality !=
                    ContactQuality.Weak)
            {
                Resolve(
                    BattedBallOutcome.HomeRun,
                    rulePosition);
            }
        }

        private void ApplyOutfieldWallRebound(
            Baseball ball,
            ContactPoint contactPoint,
            BaseballOutfieldWall wall)
        {
            if (ball == null ||
                ball.Body == null ||
                wall == null)
            {
                return;
            }

            Rigidbody body =
                ball.Body;

            if (body.isKinematic)
                return;

            Vector3 incoming =
                body.linearVelocity;

            Vector3 normal =
                contactPoint.normal;

            normal.y = 0f;

            if (normal.sqrMagnitude < .001f)
            {
                BaseballFieldFrame frame =
                    GetFieldFrame();

                Vector3 local =
                    frame.ToFieldLocal(
                        contactPoint.point);

                Vector3 outward =
                    frame.Right * local.x +
                    frame.Forward * local.z;

                normal =
                    -outward.normalized;
            }
            else
            {
                normal.Normalize();
            }

            // Contact normals can occasionally face the wrong way depending
            // on overlap resolution. We need a normal opposing the incoming
            // horizontal velocity so Reflect() always returns toward the field.
            Vector3 incomingHorizontal =
                new Vector3(
                    incoming.x,
                    0f,
                    incoming.z);

            if (Vector3.Dot(
                    incomingHorizontal,
                    normal) > 0f)
            {
                normal = -normal;
            }

            Vector3 reflected =
                Vector3.Reflect(
                    incoming,
                    normal);

            Vector3 reflectedHorizontal =
                new Vector3(
                    reflected.x,
                    0f,
                    reflected.z);

            reflectedHorizontal *=
                wall.Rebound;

            float vertical =
                reflected.y;

            // Fence impacts should produce a readable carom, not kill the ball
            // against the padding or launch it unrealistically upward.
            vertical =
                Mathf.Clamp(
                    vertical * .72f,
                    -8f,
                    8f);

            body.linearVelocity =
                new Vector3(
                    reflectedHorizontal.x,
                    vertical,
                    reflectedHorizontal.z);

#if UNITY_EDITOR || DEVELOPMENT_BUILD
            BaseballFieldFrame debugFrame =
                GetFieldFrame();

            Vector3 localPoint =
                debugFrame.ToFieldLocal(
                    contactPoint.point);

            Vector3 localVelocity =
                new Vector3(
                    Vector3.Dot(
                        body.linearVelocity,
                        debugFrame.Right),
                    body.linearVelocity.y,
                    Vector3.Dot(
                        body.linearVelocity,
                        debugFrame.Forward));

            Debug.Log(
                $"[WallRebound] hit=({localPoint.x:0.0}," +
                $"{localPoint.z:0.0}) " +
                $"reboundVel=({localVelocity.x:0.0}," +
                $"{localVelocity.z:0.0})");
#endif
        }

        private static bool IsInfieldBallCandidate(
            ContactResult contact,
            float predictedDistance)
        {
            // Low launch angles are grounders/low liners even when a simple
            // ballistic prediction says they would travel deep before hitting
            // an infinite flat plane. Stadium/mound collisions happen sooner.
            return
                contact.LaunchAngle <= 16f ||
                predictedDistance <= 40f;
        }

        private Vector3 CreateInitialFieldingTarget(
            Vector3 ballStart,
            Vector3 velocity,
            Vector3 predictedLanding,
            ContactResult contact,
            bool infieldBallCandidate)
        {
            Vector3 horizontal =
                new Vector3(
                    velocity.x,
                    0f,
                    velocity.z);

            if (horizontal.sqrMagnitude < .001f)
            {
                horizontal =
                    GetFieldForward();
            }

            horizontal.Normalize();

            Vector3 origin =
                homePlate != null
                    ? homePlate.position
                    : ballStart;

            float predictedPlanarDistance =
                new Vector2(
                    predictedLanding.x - origin.x,
                    predictedLanding.z - origin.z)
                .magnitude;

            float readDistance;

            if (infieldBallCandidate)
            {
                readDistance =
                    Mathf.Clamp(
                        predictedPlanarDistance * .45f,
                        18f,
                        30f);
            }
            else
            {
                // BallisticsUtility predicts against an infinite flat plane.
                // With the portfolio ballpark physics it can report 120~180m
                // even though the visible first bounce occurs around 35~60m.
                // Defenders should read launch shape, not sprint to that raw
                // mathematical endpoint.
                // Calibrate the defensive read from the observed relationship
                // between the raw ballistic estimate and the real first bounce.
                // Recent gameplay: 164-177m raw -> about 45-52m first bounce.
                float calibratedBounce =
                    predictedPlanarDistance *
                    .29f;

                readDistance =
                    Mathf.Clamp(
                        calibratedBounce,
                        32f,
                        72f);

                if (contact.Quality ==
                    ContactQuality.Weak)
                {
                    readDistance =
                        Mathf.Min(
                            readDistance,
                            42f);
                }
            }

            Vector3 target =
                origin +
                horizontal *
                readDistance;

            target.y =
                ballStart.y;

#if UNITY_EDITOR || DEVELOPMENT_BUILD
            Debug.Log(
                $"[DefensiveRead] launch={contact.LaunchAngle:0.0}° " +
                $"rawPredicted={predictedPlanarDistance:0.0}m " +
                $"calibratedBounce={(predictedPlanarDistance * .29f):0.0}m " +
                $"readTarget={readDistance:0.0}m " +
                $"infield={infieldBallCandidate}");
#endif

            return target;
        }

        private bool HasFieldGeometry()
        {
            return
                homePlate != null &&
                firstBase != null &&
                secondBase != null &&
                thirdBase != null;
        }

        private BaseballFieldFrame GetFieldFrame()
        {
            if (!HasFieldGeometry())
            {
                return
                    new BaseballFieldFrame(
                        Vector3.zero,
                        new Vector3(1f, 0f, 1f),
                        new Vector3(0f, 0f, 2f),
                        new Vector3(-1f, 0f, 1f));
            }

            return
                new BaseballFieldFrame(
                    homePlate.position,
                    firstBase.position,
                    secondBase.position,
                    thirdBase.position);
        }

        private Vector3 CreateBattedContactPosition(
            BaseballFieldFrame frame,
            Vector3 rawPitchPosition)
        {
            if (!frame.IsValid)
            {
                return
                    new Vector3(
                        homePlate.position.x,
                        Mathf.Clamp(
                            rawPitchPosition.y,
                            .72f,
                            1.90f),
                        homePlate.position.z + .12f);
            }

            Vector3 rawLocal =
                frame.ToFieldLocal(
                    rawPitchPosition);

            // Preserve the pitch's horizontal/vertical location, but never its
            // longitudinal position. Contact happens at the plate, not several
            // metres behind the catcher because of a late demo swing.
            float lateral =
                Mathf.Clamp(
                    rawLocal.x,
                    -1.05f,
                    1.05f);

            float height =
                Mathf.Clamp(
                    rawPitchPosition.y,
                    .72f,
                    1.90f);

            const float contactForwardMeters =
                .18f;

            return
                frame.ToWorld(
                    lateral,
                    contactForwardMeters,
                    height);
        }

        private Vector3 CreateLaunchVelocity(
            ContactResult contact)
        {
            float vertical =
                contact.LaunchAngle *
                Mathf.Deg2Rad;

            BaseballFieldFrame frame =
                GetFieldFrame();

            // This is the only horizontal batting-direction conversion.
            // 0° is EXACTLY Home -> Second base.
            Vector3 planar =
                frame.DirectionFromAngle(
                    contact.SprayAngle);

            return
                planar *
                    (Mathf.Cos(vertical) *
                     contact.ExitVelocity) +
                Vector3.up *
                    (Mathf.Sin(vertical) *
                     contact.ExitVelocity);
        }

        private Vector3 GetFieldForward()
        {
            return
                GetFieldFrame().Forward;
        }

        private void ResolveFoulImmediately(
            Vector3 position,
            string reason)
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            Debug.Log(
                $"[FairFoulResolve] FOUL reason={reason} " +
                $"position=({position.x:0.00},{position.z:0.00})");
#endif
            _fairAtFirstGroundContact = false;

            Resolve(
                BattedBallOutcome.Foul,
                position);
        }

        private static BaseId ClassifyRunnerDestination(
            float distance,
            ContactResult contact)
        {
            // Portfolio arcade-realism thresholds:
            // infield/shallow outfield -> 1B,
            // gap/deep outfield -> 2B,
            // very deep gap/corner -> 3B.
            // Home runs are still resolved by the fence-distance rule.
            if (distance >= 78f &&
                contact.Quality ==
                    ContactQuality.Perfect)
            {
                return BaseId.Third;
            }

            if (distance >= 34f &&
                contact.Quality !=
                    ContactQuality.Weak)
            {
                return BaseId.Second;
            }

            return BaseId.First;
        }

        private static BattedBallOutcome OutcomeForSafeBase(
            BaseId baseId)
        {
            return baseId switch
            {
                BaseId.Third =>
                    BattedBallOutcome.Triple,
                BaseId.Second =>
                    BattedBallOutcome.Double,
                _ =>
                    BattedBallOutcome.Single
            };
        }

        private float HorizontalDistance(
            Vector3 position)
        {
            Vector3 delta =
                position - homePlate.position;

            return new Vector2(
                delta.x,
                delta.z).magnitude;
        }

        private void Resolve(
            BattedBallOutcome outcome,
            Vector3 position)
        {
            if (_resolved)
                return;

            _resolved = true;

            PlayResolved?.Invoke(
                new BattedBallResult(
                    outcome,
                    position,
                    HorizontalDistance(position)));

            ForceRecycle();
        }

        private void ForceRecycle()
        {
            if (_ball == null)
                return;

            _ball.CollisionEntered -= OnBallCollision;
            _owner.Recycle(_ball);
            _ball = null;
            _owner = null;
        }

        private void OnDestroy()
        {
            ForceRecycle();
        }
    }
}
