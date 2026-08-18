using System;
using System.Collections;
using UnityEngine;

namespace PortfolioBaseball.Gameplay
{
    public readonly struct DefensivePlayResult
    {
        public readonly bool AirborneCatch;
        public readonly FielderAgent Fielder;
        public readonly Vector3 FieldingPosition;
        public readonly float FieldingTime;

        public DefensivePlayResult(
            bool airborneCatch,
            FielderAgent fielder,
            Vector3 fieldingPosition,
            float fieldingTime)
        {
            AirborneCatch = airborneCatch;
            Fielder = fielder;
            FieldingPosition = fieldingPosition;
            FieldingTime = fieldingTime;
        }
    }

    public readonly struct DefensiveThrowResult
    {
        public readonly BaseId TargetBase;
        public readonly float ArrivalTime;

        public DefensiveThrowResult(
            BaseId targetBase,
            float arrivalTime)
        {
            TargetBase = targetBase;
            ArrivalTime = arrivalTime;
        }
    }

    public sealed class FieldingCoordinator : MonoBehaviour
    {
        private FielderAgent[] _fielders =
            Array.Empty<FielderAgent>();

        private Transform _homePlate;
        private Transform _firstBase;
        private Transform _secondBase;
        private Transform _thirdBase;

        private const float ThrowReleaseDelay = .13f;

        private float _throwSpeed = 30f;
        private FielderAgent _assigned;
        private Baseball _liveBall;
        private float _launchTime;

        private const float OutfieldWallRadius = 102f;
        private const float WallReadStartRadius = 72f;
        private const float ReboundInterceptInset = 13f;
        private Coroutine _throwRoutine;
        private Coroutine _fieldingPresentationRoutine;
        private FielderAgent _cutoffFielder;
        private BaseId _cutoffTargetBase;
        private CoverageAssignment[] _coverage = Array.Empty<CoverageAssignment>();

        public float ThrowSpeed => _throwSpeed;
        public bool CutoffInProgress => _cutoffFielder != null;
        public FielderAgent AssignedFielder => _assigned;

        public Vector3 GetBaseWorldPosition(
            BaseId baseId)
        {
            Transform target =
                GetBaseTransform(baseId);

            return target != null
                ? target.position
                : Vector3.zero;
        }

        public event Action<DefensivePlayResult>
            DefensivePlayResolved;

        public event Action<DefensiveThrowResult>
            DefensiveThrowCompleted;

        private void Update()
        {
            TryImmediateComebackerInterception();
            UpdateWallReboundRead();
        }

        private void TryImmediateComebackerInterception()
        {
            if (_liveBall == null ||
                _fielders == null ||
                _fielders.Length <=
                    (int)DefensiveRole.Pitcher)
            {
                return;
            }

            FielderAgent pitcher =
                _fielders[(int)DefensiveRole.Pitcher];

            if (pitcher == null ||
                pitcher == _assigned)
                return;

            Vector3 ball =
                _liveBall.transform.position;

            Vector3 planarBall = ball;
            planarBall.y =
                pitcher.HomePosition.y;

            if (Vector3.Distance(
                    planarBall,
                    pitcher.HomePosition) > 2.15f)
                return;

            FielderAgent previousAssigned =
                _assigned;

            // Set the assignment before TryInterceptLiveBall because the
            // catch event is raised synchronously inside the fielder.
            _assigned = pitcher;

            if (!pitcher.TryInterceptLiveBall(
                    _liveBall))
            {
                _assigned =
                    previousAssigned;
                return;
            }

            if (previousAssigned != null &&
                previousAssigned != pitcher)
            {
                previousAssigned.ReturnHome();
            }
        }

        public void Configure(
            FielderAgent[] fielders,
            Transform homePlate,
            Transform firstBase,
            Transform secondBase,
            Transform thirdBase,
            float throwSpeed = 30f)
        {
            _homePlate = homePlate;
            _firstBase = firstBase;
            _secondBase = secondBase;
            _thirdBase = thirdBase;
            _throwSpeed =
                Mathf.Max(10f, throwSpeed);

            SetFielders(fielders);
        }

        private void OnDestroy()
        {
            Unsubscribe();
        }

        public void SetFielders(
            FielderAgent[] fielders)
        {
            Unsubscribe();

            _fielders =
                fielders ??
                Array.Empty<FielderAgent>();

            for (int i = 0;
                 i < _fielders.Length;
                 i++)
            {
                if (_fielders[i] != null)
                {
                    _fielders[i].BallFielded +=
                        OnBallFielded;
                }
            }
        }

        public void BeginPlay(
            Baseball ball,
            Vector3 initialFieldingTarget,
            bool infieldBallCandidate)
        {
            EndPlay();

            _launchTime = Time.time;
            _liveBall = ball;

            _assigned =
                FindBestInitialRead(
                    initialFieldingTarget,
                    infieldBallCandidate);

            if (_assigned != null)
            {
                _assigned.Chase(
                    ball,
                    initialFieldingTarget);

#if UNITY_EDITOR || DEVELOPMENT_BUILD
                BaseballFieldFrame debugFrame =
                    new BaseballFieldFrame(
                        _homePlate.position,
                        _firstBase.position,
                        _secondBase.position,
                        _thirdBase.position);

                Vector3 debugTarget =
                    debugFrame.ToFieldLocal(
                        initialFieldingTarget);

                Vector3 debugHome =
                    debugFrame.ToFieldLocal(
                        _assigned.HomePosition);

                Debug.Log(
                    $"[InitialFielderRead] fielder={_assigned.name} " +
                    $"home=({debugHome.x:0.0},{debugHome.z:0.0}) " +
                    $"target=({debugTarget.x:0.0},{debugTarget.z:0.0}) " +
                    $"move={Vector3.Distance(_assigned.HomePosition, initialFieldingTarget):0.0}m");
#endif
            }

            // Do not make all nine defenders sprint toward a speculative
            // ballistic landing point at contact. Only the primary defender
            // gets the first read. Full baseball coverage begins from the
            // actual first-ground-contact position.
            if (!infieldBallCandidate)
            {
                ApplyOutfieldLaunchBackup(
                    initialFieldingTarget,
                    _assigned);
            }
        }

        private void ApplyOutfieldLaunchBackup(
            Vector3 target,
            FielderAgent primary)
        {
            int primaryIndex =
                Array.IndexOf(
                    _fielders,
                    primary);

            if (primaryIndex < 0)
                return;

            for (int i =
                    (int)DefensiveRole.LeftField;
                 i <=
                    (int)DefensiveRole.RightField;
                 i++)
            {
                FielderAgent fielder =
                    GetFielderAt(i);

                if (fielder == null ||
                    fielder == primary)
                {
                    continue;
                }

                BaseballFieldFrame frame =
                    new BaseballFieldFrame(
                        _homePlate != null
                            ? _homePlate.position
                            : Vector3.zero,
                        _firstBase != null
                            ? _firstBase.position
                            : Vector3.zero,
                        _secondBase != null
                            ? _secondBase.position
                            : Vector3.forward,
                        _thirdBase != null
                            ? _thirdBase.position
                            : Vector3.zero);

                Vector3 homeLocal =
                    frame.ToFieldLocal(
                        fielder.HomePosition);

                Vector3 targetLocal =
                    frame.ToFieldLocal(
                        target);

                Vector3 backupLocal =
                    Vector3.Lerp(
                        homeLocal,
                        targetLocal,
                        .18f);

                // Before the actual first bounce, supporting outfielders may
                // shade sideways/inward but never sprint deeper toward the wall.
                backupLocal.z =
                    Mathf.Min(
                        backupLocal.z,
                        homeLocal.z);

                Vector3 backup =
                    frame.ToWorld(
                        backupLocal.x,
                        backupLocal.z,
                        fielder.HomePosition.y);

                fielder.MoveToSupport(
                    backup);
            }
        }

        private void UpdateWallReboundRead()
        {
            if (_liveBall == null ||
                _assigned == null ||
                _liveBall.Body == null ||
                _homePlate == null ||
                _firstBase == null ||
                _secondBase == null ||
                _thirdBase == null)
            {
                return;
            }

            int assignedIndex =
                Array.IndexOf(
                    _fielders,
                    _assigned);

            if (assignedIndex <
                    (int)DefensiveRole.LeftField ||
                assignedIndex >
                    (int)DefensiveRole.RightField)
            {
                return;
            }

            Rigidbody body =
                _liveBall.Body;

            if (body.isKinematic)
                return;

            // Airborne wall-bound balls get a pre-carom read. A rolling ball
            // already has live velocity-leading logic in FielderAgent, which
            // will react naturally after the fence rebound.
            if (body.position.y <= 1.15f)
                return;

            BaseballFieldFrame frame =
                new BaseballFieldFrame(
                    _homePlate.position,
                    _firstBase.position,
                    _secondBase.position,
                    _thirdBase.position);

            Vector3 localPosition =
                frame.ToFieldLocal(
                    body.position);

            Vector3 horizontalVelocity =
                body.linearVelocity;

            horizontalVelocity.y = 0f;

            Vector3 localVelocity =
                new Vector3(
                    Vector3.Dot(
                        horizontalVelocity,
                        frame.Right),
                    0f,
                    Vector3.Dot(
                        horizontalVelocity,
                        frame.Forward));

            Vector2 position2 =
                new Vector2(
                    localPosition.x,
                    localPosition.z);

            Vector2 velocity2 =
                new Vector2(
                    localVelocity.x,
                    localVelocity.z);

            float radius =
                position2.magnitude;

            if (radius <
                    WallReadStartRadius ||
                velocity2.sqrMagnitude <
                    .25f)
            {
                return;
            }

            // Only plan a carom if the ball is still moving toward the fence.
            if (Vector2.Dot(
                    position2,
                    velocity2) <= 0f)
            {
                return;
            }

            Vector2 direction =
                velocity2.normalized;

            float b =
                2f *
                Vector2.Dot(
                    position2,
                    direction);

            float c =
                position2.sqrMagnitude -
                OutfieldWallRadius *
                OutfieldWallRadius;

            float discriminant =
                b * b -
                4f * c;

            if (discriminant < 0f)
                return;

            float sqrt =
                Mathf.Sqrt(
                    discriminant);

            float distanceToWall =
                (-b + sqrt) * .5f;

            if (distanceToWall < 0f ||
                distanceToWall > 45f)
            {
                return;
            }

            Vector2 wallPoint =
                position2 +
                direction *
                distanceToWall;

            Vector2 outwardNormal =
                wallPoint.normalized;

            Vector2 reflected =
                Vector2.Reflect(
                    direction,
                    outwardNormal);

            // Target a point well inside the fence along the expected carom.
            Vector2 reboundTarget =
                wallPoint +
                reflected *
                ReboundInterceptInset;

            Vector3 worldTarget =
                frame.ToWorld(
                    reboundTarget.x,
                    reboundTarget.y,
                    _assigned.transform.position.y);

            _assigned.Retarget(
                worldTarget,
                false);

#if UNITY_EDITOR || DEVELOPMENT_BUILD
            Debug.Log(
                $"[WallRead] wall=({wallPoint.x:0.0}," +
                $"{wallPoint.y:0.0}) " +
                $"intercept=({reboundTarget.x:0.0}," +
                $"{reboundTarget.y:0.0}) " +
                $"fielder={_assigned.name}");
#endif
        }

        public void EndPlay()
        {
            if (_throwRoutine != null)
            {
                StopCoroutine(
                    _throwRoutine);

                _throwRoutine = null;
            }

            if (_fieldingPresentationRoutine != null)
            {
                StopCoroutine(
                    _fieldingPresentationRoutine);

                _fieldingPresentationRoutine = null;
            }

            for (int i = 0;
                 i < _fielders.Length;
                 i++)
            {
                if (_fielders[i] != null)
                    _fielders[i].ReturnHome();
            }

            _cutoffFielder = null;
            _assigned = null;
            _liveBall = null;
        }

        public void ResetFormationImmediate()
        {
            if (_throwRoutine != null)
            {
                StopCoroutine(
                    _throwRoutine);
                _throwRoutine = null;
            }

            if (_fieldingPresentationRoutine != null)
            {
                StopCoroutine(
                    _fieldingPresentationRoutine);
                _fieldingPresentationRoutine = null;
            }

            for (int i = 0;
                 i < _fielders.Length;
                 i++)
            {
                _fielders[i]?.ResetToHomeImmediate();
            }

            _cutoffFielder = null;
            _assigned = null;
            _liveBall = null;
        }

        public void NotifyFirstGroundContact(
            Vector3 landingPoint,
            bool fair)
        {
            if (_liveBall == null)
                return;

            if (!fair)
            {
                if (_assigned != null)
                    _assigned.ReturnHome();

                _assigned = null;
                return;
            }

            FielderAgent closest =
                ChooseGroundBallFielder(
                    landingPoint);

            if (closest != _assigned)
            {
                if (_assigned != null)
                    _assigned.ReturnHome();

                _assigned = closest;

                if (_assigned != null)
                {
                    _assigned.Chase(
                        _liveBall,
                        landingPoint);
                }
            }

            if (_assigned != null)
            {
                int assignedIndex =
                    Array.IndexOf(
                        _fielders,
                        _assigned);

                if (assignedIndex ==
                    (int)DefensiveRole.Pitcher)
                {
                    // A pitcher fielding a comebacker should visibly move to
                    // the rolling ball before the out/throw logic starts.
                    _assigned.ChaseGroundBall(
                        _liveBall,
                        _liveBall.transform.position);
                }
                else
                {
                    _assigned.MarkBallGrounded(
                        landingPoint);
                }
            }

            ApplyCoverage(landingPoint);
        }

        private void ApplyCoverage(Vector3 ballTarget)
        {
            int primaryIndex = Array.IndexOf(_fielders, _assigned);
            _coverage = DefensiveCoveragePlanner.Plan(
                ballTarget,
                primaryIndex,
                _homePlate != null ? _homePlate.position : Vector3.zero,
                _firstBase != null ? _firstBase.position : Vector3.zero,
                _secondBase != null ? _secondBase.position : Vector3.zero,
                _thirdBase != null ? _thirdBase.position : Vector3.zero);

            for (int i = 0; i < _coverage.Length && i < _fielders.Length; i++)
            {
                FielderAgent fielder = _fielders[i];
                if (fielder == null || fielder == _assigned)
                    continue;

                if (i == (int)DefensiveRole.Pitcher &&
                    ShouldHoldPitcherForComebacker(
                        ballTarget,
                        fielder))
                {
                    continue;
                }

                fielder.MoveToSupport(
                    _coverage[i].Target);
            }
        }

        private bool ShouldHoldPitcherForComebacker(
            Vector3 predictedTarget,
            FielderAgent pitcher)
        {
            if (_liveBall == null ||
                pitcher == null ||
                _homePlate == null ||
                _firstBase == null ||
                _secondBase == null ||
                _thirdBase == null)
            {
                return false;
            }

            BaseballFieldFrame frame =
                new BaseballFieldFrame(
                    _homePlate.position,
                    _firstBase.position,
                    _secondBase.position,
                    _thirdBase.position);

            Vector3 ballWorld =
                _liveBall.transform.position;

            Vector3 ball =
                frame.ToFieldLocal(
                    ballWorld);

            Vector3 mound =
                frame.ToFieldLocal(
                    pitcher.HomePosition);

            // Once the ball has clearly passed the mound toward center field,
            // the pitcher can leave the mound for normal backup duties.
            if (ball.z >
                mound.z + 2.5f)
            {
                return false;
            }

            Vector3 target =
                frame.ToFieldLocal(
                    predictedTarget);

            Vector2 start =
                new Vector2(
                    ball.x,
                    ball.z);

            Vector2 end =
                new Vector2(
                    target.x,
                    target.z);

            Vector2 mound2D =
                new Vector2(
                    mound.x,
                    mound.z);

            Vector2 segment =
                end - start;

            float lengthSqr =
                segment.sqrMagnitude;

            if (lengthSqr < .001f)
                return false;

            float t =
                Mathf.Clamp01(
                    Vector2.Dot(
                        mound2D - start,
                        segment) /
                    lengthSqr);

            Vector2 closest =
                start +
                segment * t;

            return
                Vector2.Distance(
                    closest,
                    mound2D) <= 2.4f;
        }

        public void ThrowSmart(
            FielderAgent fielder,
            BaseId targetBase)
        {
            if (fielder == null ||
                _throwRoutine != null)
                return;

            Transform target =
                GetBaseTransform(targetBase);

            if (target == null)
                return;

            CutoffDecision decision =
                CutoffPlayPlanner.Evaluate(
                    fielder.transform.position,
                    target.position,
                    targetBase);

            if (!decision.UseCutoff)
            {
                ThrowToBase(
                    fielder,
                    targetBase);
                return;
            }

            FielderAgent cutoff =
                FindBestCutoff(
                    fielder,
                    decision.CutoffPoint);

            if (cutoff == null)
            {
                ThrowToBase(
                    fielder,
                    targetBase);
                return;
            }

            _cutoffFielder = cutoff;
            _cutoffTargetBase = targetBase;
            cutoff.MoveToCutoff(
                decision.CutoffPoint);

            cutoff.PrepareReceive(
                fielder.transform.position);

            fielder.BeginThrow(
                decision.CutoffPoint);

            _throwRoutine =
                StartCoroutine(
                    CutoffThrowSequence(
                        fielder,
                        cutoff,
                        decision.CutoffPoint,
                        targetBase,
                        target));
        }

        public void ThrowToBase(
            FielderAgent fielder,
            BaseId targetBase)
        {
            if (fielder == null ||
                _throwRoutine != null)
                return;

            Transform target =
                GetBaseTransform(
                    targetBase);

            if (target == null)
                return;

            FielderAgent receiver =
                GetReceiverForBase(
                    targetBase,
                    fielder);

            if (receiver != null)
            {
                receiver.MoveToSupport(
                    target.position);

                receiver.PrepareReceive(
                    fielder.transform.position);
            }

            fielder.BeginThrow(
                target.position);

            float throwSeconds =
                Vector3.Distance(
                    fielder.transform.position,
                    target.position) /
                _throwSpeed;

            float receiverSeconds =
                EstimateReceiverSeconds(
                    receiver,
                    target.position);

            float duration =
                Mathf.Max(
                    throwSeconds,
                    receiverSeconds);

            float arrivalTime =
                Time.time +
                ThrowReleaseDelay +
                duration;

            _throwRoutine =
                StartCoroutine(
                    ThrowAnimation(
                        fielder,
                        receiver,
                        targetBase,
                        target,
                        duration,
                        arrivalTime));
        }

        public void RelayThrow(
            BaseId fromBase,
            BaseId targetBase)
        {
            if (_throwRoutine != null)
                return;

            Transform from =
                GetBaseTransform(fromBase);

            Transform target =
                GetBaseTransform(targetBase);

            if (from == null ||
                target == null)
                return;

            FielderAgent receiver =
                GetReceiverForBase(
                    targetBase,
                    null);

            if (receiver != null)
            {
                receiver.MoveToSupport(
                    target.position);

                receiver.PrepareReceive(
                    from.position);
            }

            float distance =
                Vector3.Distance(
                    from.position,
                    target.position);

            float throwSeconds =
                distance / _throwSpeed;

            float receiverSeconds =
                EstimateReceiverSeconds(
                    receiver,
                    target.position);

            float duration =
                Mathf.Max(
                    throwSeconds,
                    receiverSeconds);

            float arrival =
                Time.time + duration;

            _throwRoutine =
                StartCoroutine(
                    RelayThrowAnimation(
                        from,
                        receiver,
                        target,
                        targetBase,
                        duration,
                        arrival));
        }

        private IEnumerator RelayThrowAnimation(
            Transform from,
            FielderAgent receiver,
            Transform target,
            BaseId targetBase,
            float duration,
            float arrivalTime)
        {
            Vector3 start =
                from.position +
                Vector3.up * 1.0f;

            Vector3 end =
                GetReceivingPosition(
                    receiver,
                    target);

            GameObject marker =
                GameObject.CreatePrimitive(
                    PrimitiveType.Sphere);

            marker.name =
                $"RelayTo_{targetBase}";

            marker.transform.localScale =
                Vector3.one * .16f;

            Collider collider =
                marker.GetComponent<Collider>();

            if (collider != null)
                UnityEngine.Object.Destroy(collider);

            float elapsed = 0f;
            duration = Mathf.Max(.08f, duration);

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t =
                    Mathf.Clamp01(
                        elapsed / duration);

                end =
                    GetReceivingPosition(
                        receiver,
                        target);

                Vector3 position =
                    Vector3.Lerp(
                        start,
                        end,
                        t);

                position.y +=
                    Mathf.Sin(t * Mathf.PI) *
                    1.05f;

                marker.transform.position =
                    position;

                yield return null;
            }

            UnityEngine.Object.Destroy(marker);
            _throwRoutine = null;

            DefensiveThrowCompleted?.Invoke(
                new DefensiveThrowResult(
                    targetBase,
                    arrivalTime));
        }

        private FielderAgent FindBestCutoff(
            FielderAgent throwingFielder,
            Vector3 cutoffPoint)
        {
            FielderAgent best = null;
            float bestScore = float.MaxValue;

            for (int i = 0; i < _fielders.Length; i++)
            {
                FielderAgent candidate = _fielders[i];

                if (candidate == null ||
                    candidate == throwingFielder)
                    continue;

                float score =
                    candidate.SqrDistanceTo(
                        cutoffPoint);

                // Middle infielders are normally the best relay choices.
                // Corner infielders retain their base-cover responsibilities.
                if (i == (int)DefensiveRole.Shortstop ||
                    i == (int)DefensiveRole.SecondBase)
                {
                    score *= .58f;
                }
                else if (i == (int)DefensiveRole.FirstBase ||
                         i == (int)DefensiveRole.ThirdBase)
                {
                    score *= 1.65f;
                }

                if (score < bestScore)
                {
                    bestScore = score;
                    best = candidate;
                }
            }

            return best;
        }

        private IEnumerator CutoffThrowSequence(
            FielderAgent outfielder,
            FielderAgent cutoff,
            Vector3 cutoffPoint,
            BaseId targetBase,
            Transform finalTarget)
        {
            // Let the cutoff man move into the throwing lane. The outfielder
            // does not wait forever: if necessary he throws toward the moving cutoff.
            float setupDeadline =
                Time.time + .65f;

            while (!cutoff.IsNear(cutoffPoint, 1.2f) &&
                   Time.time < setupDeadline)
            {
                yield return null;
            }

            Vector3 firstStart =
                outfielder.transform.position +
                Vector3.up * 1.35f;

            Vector3 firstEnd =
                cutoff.transform.position +
                Vector3.up * 1.1f;

            float firstDuration =
                Vector3.Distance(
                    firstStart,
                    firstEnd) /
                _throwSpeed;

            yield return AnimateRelayBall(
                firstStart,
                firstEnd,
                firstDuration,
                "CutoffThrow");

            // Small catch-and-transfer beat communicates a real relay instead
            // of making the ball teleport through the infielder.
            yield return new WaitForSeconds(.12f);

            FielderAgent receiver =
                GetReceiverForBase(
                    targetBase,
                    cutoff);

            if (receiver != null)
            {
                receiver.MoveToSupport(
                    finalTarget.position);

                receiver.PrepareReceive(
                    cutoff.transform.position);
            }

            cutoff.BeginThrow(
                finalTarget.position);

            Vector3 secondStart =
                cutoff.transform.position +
                Vector3.up * 1.1f;

            Vector3 secondEnd =
                GetReceivingPosition(
                    receiver,
                    finalTarget);

            float throwSeconds =
                Vector3.Distance(
                    secondStart,
                    secondEnd) /
                (_throwSpeed * 1.08f);

            float receiverSeconds =
                EstimateReceiverSeconds(
                    receiver,
                    finalTarget.position);

            float secondDuration =
                Mathf.Max(
                    throwSeconds,
                    receiverSeconds);

            float finalArrival =
                Time.time + secondDuration;

            yield return AnimateRelayBallToReceiver(
                secondStart,
                receiver,
                finalTarget,
                secondDuration,
                $"CutoffTo_{targetBase}");

            DefensiveThrowCompleted?.Invoke(
                new DefensiveThrowResult(
                    targetBase,
                    finalArrival));

            outfielder.ReturnHome();
            cutoff.ReturnHome();

            _assigned = null;
            _cutoffFielder = null;
            _throwRoutine = null;
        }

        private static IEnumerator AnimateRelayBallToReceiver(
            Vector3 start,
            FielderAgent receiver,
            Transform fallbackTarget,
            float duration,
            string objectName)
        {
            GameObject marker =
                GameObject.CreatePrimitive(
                    PrimitiveType.Sphere);

            marker.name = objectName;
            marker.transform.localScale =
                Vector3.one * .16f;

            Collider collider =
                marker.GetComponent<Collider>();

            if (collider != null)
                UnityEngine.Object.Destroy(collider);

            duration =
                Mathf.Max(.08f, duration);

            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;

                float t =
                    Mathf.Clamp01(
                        elapsed / duration);

                Vector3 end =
                    GetReceivingPosition(
                        receiver,
                        fallbackTarget);

                Vector3 position =
                    Vector3.Lerp(
                        start,
                        end,
                        t);

                position.y +=
                    Mathf.Sin(t * Mathf.PI) *
                    .8f;

                marker.transform.position =
                    position;

                yield return null;
            }

            UnityEngine.Object.Destroy(marker);
        }

        private static IEnumerator AnimateRelayBall(
            Vector3 start,
            Vector3 end,
            float duration,
            string objectName)
        {
            GameObject marker =
                GameObject.CreatePrimitive(
                    PrimitiveType.Sphere);

            marker.name = objectName;
            marker.transform.localScale =
                Vector3.one * .16f;

            Collider collider =
                marker.GetComponent<Collider>();

            if (collider != null)
                UnityEngine.Object.Destroy(collider);

            duration = Mathf.Max(.08f, duration);
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t =
                    Mathf.Clamp01(
                        elapsed / duration);

                Vector3 position =
                    Vector3.Lerp(
                        start,
                        end,
                        t);

                position.y +=
                    Mathf.Sin(t * Mathf.PI) *
                    .8f;

                marker.transform.position =
                    position;

                yield return null;
            }

            UnityEngine.Object.Destroy(marker);
        }

        private void Unsubscribe()
        {
            for (int i = 0;
                 i < _fielders.Length;
                 i++)
            {
                if (_fielders[i] != null)
                {
                    _fielders[i].BallFielded -=
                        OnBallFielded;
                }
            }
        }

        private FielderAgent ChooseGroundBallFielder(
            Vector3 landingPoint)
        {
            if (_homePlate == null ||
                _firstBase == null ||
                _secondBase == null ||
                _thirdBase == null)
            {
                return FindClosest(landingPoint);
            }

            BaseballFieldFrame frame =
                new BaseballFieldFrame(
                    _homePlate.position,
                    _firstBase.position,
                    _secondBase.position,
                    _thirdBase.position);

            Vector3 local =
                frame.ToFieldLocal(
                    landingPoint);

            // A ball in the central outfield corridor belongs to CF unless
            // another outfielder is dramatically closer. This makes routes
            // visually baseball-like and prevents LF/RF crossing the CF lane.
            if (local.z >= 38f &&
                Mathf.Abs(local.x) <= 12f)
            {
                FielderAgent center =
                    GetFielderAt(
                        (int)DefensiveRole.CenterField);

                if (center != null)
                    return center;
            }

            return FindClosest(landingPoint);
        }

        private FielderAgent FindBestInitialRead(
            Vector3 target,
            bool infieldBallCandidate)
        {
            if (infieldBallCandidate)
            {
                return
                    FindClosestInRange(
                        target,
                        (int)DefensiveRole.ThirdBase,
                        (int)DefensiveRole.FirstBase);
            }

            // Central shallow/mid outfield belongs to CF on the initial read,
            // not only after the first bounce. Previously CF ownership was
            // applied in ChooseGroundBallFielder(), so a different outfielder
            // could be assigned while airborne and CF would remain frozen until
            // the ball hit the grass.
            if (_homePlate != null &&
                _firstBase != null &&
                _secondBase != null &&
                _thirdBase != null)
            {
                BaseballFieldFrame frame =
                    new BaseballFieldFrame(
                        _homePlate.position,
                        _firstBase.position,
                        _secondBase.position,
                        _thirdBase.position);

                Vector3 local =
                    frame.ToFieldLocal(target);

                if (local.z >= 36f &&
                    Mathf.Abs(local.x) <= 13f)
                {
                    FielderAgent center =
                        GetFielderAt(
                            (int)DefensiveRole.CenterField);

                    if (center != null)
                        return center;
                }
            }

            return
                FindClosestInRange(
                    target,
                    (int)DefensiveRole.LeftField,
                    (int)DefensiveRole.RightField);
        }

        private FielderAgent FindClosestInRange(
            Vector3 target,
            int firstIndex,
            int lastIndex)
        {
            FielderAgent best = null;
            float bestSqr =
                float.MaxValue;

            for (int i = firstIndex;
                 i <= lastIndex &&
                 i < _fielders.Length;
                 i++)
            {
                FielderAgent fielder =
                    _fielders[i];

                if (fielder == null)
                    continue;

                float sqr =
                    fielder.SqrDistanceTo(
                        target);

                if (sqr < bestSqr)
                {
                    bestSqr = sqr;
                    best = fielder;
                }
            }

            return best;
        }

        private FielderAgent FindClosest(
            Vector3 target)
        {
            FielderAgent best = null;
            float bestSqr =
                float.MaxValue;

            for (int i = 0;
                 i < _fielders.Length;
                 i++)
            {
                FielderAgent fielder =
                    _fielders[i];

                if (fielder == null)
                    continue;

                float sqr =
                    fielder.SqrDistanceTo(
                        target);

                if (sqr < bestSqr)
                {
                    bestSqr = sqr;
                    best = fielder;
                }
            }

            return best;
        }

        private void OnBallFielded(
            FielderAgent fielder,
            Baseball ball,
            bool airborneCatch)
        {
            if (fielder != _assigned)
                return;

            if (_fieldingPresentationRoutine != null)
            {
                StopCoroutine(
                    _fieldingPresentationRoutine);
            }

            _fieldingPresentationRoutine =
                StartCoroutine(
                    ResolveFieldingAfterPresentation(
                        fielder,
                        airborneCatch));
        }

        private IEnumerator ResolveFieldingAfterPresentation(
            FielderAgent fielder,
            bool airborneCatch)
        {
            // Let the catch/ground-fielding animation become visible before
            // ReadyToPlayGameController decides the throw target.
            float holdSeconds =
                airborneCatch
                    ? .22f
                    : .34f;

            yield return new WaitForSeconds(
                holdSeconds);

            if (fielder == null ||
                fielder != _assigned)
            {
                _fieldingPresentationRoutine = null;
                yield break;
            }

            DefensivePlayResolved?.Invoke(
                new DefensivePlayResult(
                    airborneCatch,
                    fielder,
                    fielder.transform.position,
                    Time.time - _launchTime));

            _fieldingPresentationRoutine = null;
        }

        private IEnumerator ThrowAnimation(
            FielderAgent fielder,
            FielderAgent receiver,
            BaseId targetBase,
            Transform target,
            float duration,
            float arrivalTime)
        {
            // Let the thrower's arm load and body turn toward the base before
            // the visible ball leaves the hand.
            yield return new WaitForSeconds(
                ThrowReleaseDelay);

            Vector3 start =
                fielder.transform.position +
                Vector3.up * 1.35f;

            Vector3 end =
                GetReceivingPosition(
                    receiver,
                    target);

            GameObject marker =
                GameObject.CreatePrimitive(
                    PrimitiveType.Sphere);

            marker.name =
                $"ThrowTo_{targetBase}";

            marker.transform.localScale =
                Vector3.one * .16f;

            Collider markerCollider =
                marker.GetComponent<Collider>();

            if (markerCollider != null)
            {
                UnityEngine.Object.Destroy(
                    markerCollider);
            }

            Renderer renderer =
                marker.GetComponent<Renderer>();

            if (renderer != null)
                renderer.material.color =
                    Color.white;

            float elapsed = 0f;
            duration =
                Mathf.Max(.08f, duration);

            while (elapsed < duration)
            {
                elapsed +=
                    Time.deltaTime;

                float t =
                    Mathf.Clamp01(
                        elapsed / duration);

                end =
                    GetReceivingPosition(
                        receiver,
                        target);

                Vector3 position =
                    Vector3.Lerp(
                        start,
                        end,
                        t);

                position.y +=
                    Mathf.Sin(
                        t * Mathf.PI) *
                    1.25f;

                marker.transform.position =
                    position;

                yield return null;
            }

            UnityEngine.Object.Destroy(
                marker);

            DefensiveThrowCompleted?.Invoke(
                new DefensiveThrowResult(
                    targetBase,
                    arrivalTime));

            fielder.ReturnHome();
            _assigned = null;
            _throwRoutine = null;
        }

        public FielderAgent GetCoveringFielder(
            BaseId baseId)
        {
            return GetReceiverForBase(
                baseId,
                null);
        }

        private FielderAgent GetReceiverForBase(
            BaseId baseId,
            FielderAgent throwingFielder)
        {
            int preferred =
                baseId switch
                {
                    BaseId.Home =>
                        (int)DefensiveRole.Catcher,
                    BaseId.First =>
                        (int)DefensiveRole.FirstBase,
                    BaseId.Second =>
                        (int)DefensiveRole.SecondBase,
                    BaseId.Third =>
                        (int)DefensiveRole.ThirdBase,
                    _ => -1
                };

            FielderAgent receiver =
                GetFielderAt(preferred);

            if (receiver != null &&
                receiver != throwingFielder)
            {
                return receiver;
            }

            // Baseball backup responsibilities when the usual receiver
            // is the one who fielded/threw the ball.
            int alternate =
                baseId switch
                {
                    BaseId.Home =>
                        (int)DefensiveRole.Pitcher,
                    BaseId.First =>
                        (int)DefensiveRole.Pitcher,
                    BaseId.Second =>
                        (int)DefensiveRole.Shortstop,
                    BaseId.Third =>
                        (int)DefensiveRole.Shortstop,
                    _ => -1
                };

            receiver =
                GetFielderAt(alternate);

            if (receiver != throwingFielder)
                return receiver;

            return null;
        }

        private FielderAgent GetFielderAt(
            int index)
        {
            if (index < 0 ||
                index >= _fielders.Length)
                return null;

            return _fielders[index];
        }

        private static float EstimateReceiverSeconds(
            FielderAgent receiver,
            Vector3 targetPosition)
        {
            if (receiver == null)
                return 0f;

            Vector3 from =
                receiver.transform.position;

            from.y = 0f;
            targetPosition.y = 0f;

            return
                Vector3.Distance(
                    from,
                    targetPosition) /
                Mathf.Max(
                    1f,
                    receiver.MoveSpeed);
        }

        private static Vector3 GetReceivingPosition(
            FielderAgent receiver,
            Transform baseTransform)
        {
            Vector3 position =
                receiver != null
                    ? receiver.transform.position
                    : baseTransform.position;

            position.y += 1.0f;
            return position;
        }

        private Transform GetBaseTransform(
            BaseId baseId)
        {
            return baseId switch
            {
                BaseId.Home => _homePlate,
                BaseId.First => _firstBase,
                BaseId.Second => _secondBase,
                BaseId.Third => _thirdBase,
                _ => null
            };
        }
    }
}
