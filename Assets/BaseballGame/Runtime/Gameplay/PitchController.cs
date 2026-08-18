using System;
using System.Collections;
using PortfolioBaseball.Data;
using UnityEngine;

namespace PortfolioBaseball.Gameplay
{
    public sealed class PitchController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Baseball ballPrefab;
        [SerializeField] private Transform releasePoint;
        [SerializeField] private Transform plateCenter;

        [Header("Pool")]
        [SerializeField, Min(1)] private int preload = 4;
        [SerializeField, Min(2)] private int maxPoolSize = 12;

        private ObjectPool<Baseball> _pool;
        private Baseball _activeBall;
        private Coroutine _pitchRoutine;

        public event Action<PitchSnapshot> PitchReleased;
        public event Action<PitchResult> PitchCrossedPlate;

        public const float StrikeHalfWidth = 0.43f;
        public const float StrikeHalfHeight = 0.55f;

        public Baseball ActiveBall => _activeBall;
        public Transform StrikeZoneCenter => plateCenter;

        private void Awake()
        {
            if (ballPrefab == null)
                ballPrefab = CreateRuntimeFallbackBall();

            _pool = new ObjectPool<Baseball>(
                ballPrefab,
                preload,
                maxPoolSize,
                transform);
        }

        private Baseball CreateRuntimeFallbackBall()
        {
            GameObject go =
                GameObject.CreatePrimitive(
                    PrimitiveType.Sphere);

            go.name = "RuntimeFallbackBaseball";
            go.transform.SetParent(transform, false);
            go.transform.localScale =
                Vector3.one * .11f;

            Rigidbody rb =
                go.AddComponent<Rigidbody>();

            rb.mass = .145f;
            rb.collisionDetectionMode =
                CollisionDetectionMode.ContinuousDynamic;
            rb.interpolation =
                RigidbodyInterpolation.Interpolate;

            Renderer renderer =
                go.GetComponent<Renderer>();

            if (renderer != null)
                renderer.material.color = Color.white;

            Baseball baseball =
                go.AddComponent<Baseball>();

            baseball.Initialize(rb);

            go.SetActive(false);
            return baseball;
        }

        public bool HasActivePitch =>
            _activeBall != null;

        /// <summary>
        /// Compatibility API for AI pitches. Aim is an offset from zone center.
        /// </summary>
        public void Throw(
            PitchDefinition definition,
            Vector2 aimOffset)
        {
            EnsureRuntimeReferences();

            if (plateCenter == null)
                return;

            Vector3 target =
                plateCenter.position +
                new Vector3(
                    aimOffset.x,
                    aimOffset.y,
                    0f);

            ThrowAtWorldTarget(
                definition,
                target);
        }

        /// <summary>
        /// Authoritative pitch API. The passed world point is the exact
        /// plate-crossing destination.
        /// </summary>
        public void ThrowAtWorldTarget(
            PitchDefinition definition,
            Vector3 requestedTarget)
        {
            if (definition == null)
            {
                Debug.LogError(
                    "PitchController: PitchDefinition이 비어 있습니다.",
                    this);
                return;
            }

            EnsureRuntimeReferences();

            if (releasePoint == null ||
                plateCenter == null)
            {
                Debug.LogError(
                    "PitchController: releasePoint/plateCenter가 없습니다.",
                    this);
                return;
            }

            CancelActivePitch();

            Vector3 target =
                ClampSelectableTarget(
                    requestedTarget);

            float speed =
                Mathf.Max(1f, definition.Speed);

            float duration =
                PitchTrajectoryModel.CalculateDuration(
                    releasePoint.position,
                    target,
                    speed);

            float releaseTime = Time.time;
            bool expectedStrike =
                IsStrike(target);

            _activeBall =
                _pool.Rent(
                    releasePoint.position,
                    Quaternion.identity);

            if (_activeBall == null)
            {
                Debug.LogError(
                    "PitchController: Baseball Pool에서 공을 가져오지 못했습니다.",
                    this);
                return;
            }

            _activeBall.PrepareForPitch();

            Vector2 normalizedOffset =
                new Vector2(
                    (target.x - plateCenter.position.x) /
                        StrikeHalfWidth,
                    (target.y - plateCenter.position.y) /
                        StrikeHalfHeight);

            PitchReleased?.Invoke(
                new PitchSnapshot(
                    target,
                    speed,
                    releaseTime,
                    releaseTime + duration,
                    expectedStrike,
                    normalizedOffset));

            _pitchRoutine =
                StartCoroutine(
                    PitchRoutine(
                        definition,
                        target,
                        duration));
        }

        private Vector3 ClampSelectableTarget(
            Vector3 target)
        {
            Vector3 center =
                plateCenter.position;

            float halfWidth =
                StrikeHalfWidth *
                BaseballRuleGeometry
                    .PitchSelectionWidthScale;

            float halfHeight =
                StrikeHalfHeight *
                BaseballRuleGeometry
                    .PitchSelectionHeightScale;

            target.x = Mathf.Clamp(
                target.x,
                center.x - halfWidth,
                center.x + halfWidth);

            target.y = Mathf.Clamp(
                target.y,
                center.y - halfHeight,
                center.y + halfHeight);

            target.z = center.z;
            return target;
        }

        private void EnsureRuntimeReferences()
        {
            if (plateCenter == null)
            {
                GameObject zone =
                    GameObject.Find(
                        "StrikeZoneCenter");

                if (zone != null)
                    plateCenter = zone.transform;
            }

            if (releasePoint == null)
            {
                GameObject release =
                    GameObject.Find(
                        "ReleasePoint");

                if (release != null)
                    releasePoint = release.transform;
            }

            if (_pool == null)
            {
                if (ballPrefab == null)
                    ballPrefab =
                        CreateRuntimeFallbackBall();

                _pool =
                    new ObjectPool<Baseball>(
                        ballPrefab,
                        preload,
                        maxPoolSize,
                        transform);
            }
        }

        public bool TryTakeActiveBall(
            out Baseball ball)
        {
            if (_activeBall == null)
            {
                ball = null;
                return false;
            }

            if (_pitchRoutine != null)
            {
                StopCoroutine(_pitchRoutine);
                _pitchRoutine = null;
            }

            ball = _activeBall;
            _activeBall = null;
            return true;
        }

        public void Recycle(Baseball ball)
        {
            if (ball == null)
                return;

            ball.Stop();
            _pool.Return(ball);
        }

        public void CancelActivePitch()
        {
            if (_pitchRoutine != null)
            {
                StopCoroutine(_pitchRoutine);
                _pitchRoutine = null;
            }

            if (_activeBall != null)
            {
                Recycle(_activeBall);
                _activeBall = null;
            }
        }

        private IEnumerator PitchRoutine(
            PitchDefinition definition,
            Vector3 target,
            float duration)
        {
            Baseball ball = _activeBall;
            Vector3 start =
                releasePoint.position;

            float elapsed = 0f;

            while (elapsed < duration &&
                   ball == _activeBall)
            {
                elapsed += Time.deltaTime;

                float t =
                    Mathf.Clamp01(
                        elapsed / duration);

                ball.transform.position =
                    PitchTrajectoryModel.Evaluate(
                        start,
                        target,
                        definition,
                        t);

                yield return null;
            }

            if (ball != _activeBall)
                yield break;

            // Exact final sample. No curve/control/random error is applied here.
            ball.transform.position = target;

            PitchCrossedPlate?.Invoke(
                new PitchResult(
                    target,
                    definition.Speed,
                    IsStrike(target)));

            Recycle(ball);
            _activeBall = null;
            _pitchRoutine = null;
        }

        private bool IsStrike(
            Vector3 target)
        {
            Vector3 center =
                plateCenter.position;

            return
                Mathf.Abs(target.x - center.x) <=
                    StrikeHalfWidth &&
                Mathf.Abs(target.y - center.y) <=
                    StrikeHalfHeight;
        }
    }
}
