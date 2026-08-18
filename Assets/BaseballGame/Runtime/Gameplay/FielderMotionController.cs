using System.Collections;
using UnityEngine;

namespace PortfolioBaseball.Gameplay
{
    /// <summary>
    /// Lightweight procedural fielding animation for the portfolio block players.
    /// It animates only the visual hierarchy, leaving gameplay/root movement to
    /// FielderAgent so presentation never changes the baseball simulation.
    /// </summary>
    public sealed class FielderMotionController : MonoBehaviour
    {
        private Transform _visualRoot;
        private Transform _body;
        private Transform _throwingArm;
        private Transform _gloveArm;

        private Quaternion _visualRest;
        private Quaternion _bodyRest;
        private Quaternion _throwRest;
        private Quaternion _gloveRest;

        private Coroutine _actionRoutine;
        private bool _running;
        private float _runPhase;

        public void Configure(
            Transform visualRoot,
            Transform body,
            Transform throwingArm,
            Transform gloveArm)
        {
            _visualRoot = visualRoot;
            _body = body;
            _throwingArm = throwingArm;
            _gloveArm = gloveArm;

            if (_visualRoot != null)
                _visualRest = _visualRoot.localRotation;

            if (_body != null)
                _bodyRest = _body.localRotation;

            if (_throwingArm != null)
                _throwRest = _throwingArm.localRotation;

            if (_gloveArm != null)
                _gloveRest = _gloveArm.localRotation;
        }

        public void SetRunning(
            bool running)
        {
            _running = running;

            if (!running &&
                _actionRoutine == null)
            {
                RestoreRestPoseSoft();
            }
        }

        private void LateUpdate()
        {
            if (!_running ||
                _actionRoutine != null)
                return;

            _runPhase +=
                Time.deltaTime * 10.5f;

            float swing =
                Mathf.Sin(_runPhase) * 24f;

            float bob =
                Mathf.Abs(
                    Mathf.Sin(_runPhase)) *
                2.5f;

            if (_throwingArm != null)
            {
                _throwingArm.localRotation =
                    _throwRest *
                    Quaternion.Euler(
                        swing,
                        0f,
                        0f);
            }

            if (_gloveArm != null)
            {
                _gloveArm.localRotation =
                    _gloveRest *
                    Quaternion.Euler(
                        -swing,
                        0f,
                        0f);
            }

            if (_body != null)
            {
                _body.localRotation =
                    _bodyRest *
                    Quaternion.Euler(
                        6f + bob,
                        0f,
                        0f);
            }
        }

        public void FaceMovement(
            Vector3 worldDirection)
        {
            worldDirection.y = 0f;

            if (worldDirection.sqrMagnitude <
                .001f)
                return;

            Quaternion target =
                Quaternion.LookRotation(
                    worldDirection.normalized,
                    Vector3.up);

            transform.rotation =
                Quaternion.Slerp(
                    transform.rotation,
                    target,
                    Time.deltaTime * 9f);
        }

        public void PlayCatch(
            bool airborne)
        {
            StartAction(
                CatchRoutine(
                    airborne));
        }

        public void PlayReceive(
            Vector3 throwFrom)
        {
            Vector3 direction =
                throwFrom -
                transform.position;

            FaceImmediately(direction);

            StartAction(
                ReceiveRoutine());
        }

        public void PlayThrow(
            Vector3 target)
        {
            Vector3 direction =
                target -
                transform.position;

            FaceImmediately(direction);

            StartAction(
                ThrowRoutine());
        }

        public void PlayReadyField()
        {
            StartAction(
                ReadyFieldRoutine());
        }

        public void ResetPose()
        {
            _running = false;
            StopAction();

            if (_visualRoot != null)
                _visualRoot.localRotation =
                    _visualRest;

            if (_body != null)
                _body.localRotation =
                    _bodyRest;

            if (_throwingArm != null)
                _throwingArm.localRotation =
                    _throwRest;

            if (_gloveArm != null)
                _gloveArm.localRotation =
                    _gloveRest;
        }

        private void RestoreRestPoseSoft()
        {
            if (_body != null)
            {
                _body.localRotation =
                    Quaternion.Slerp(
                        _body.localRotation,
                        _bodyRest,
                        .45f);
            }

            if (_throwingArm != null)
            {
                _throwingArm.localRotation =
                    Quaternion.Slerp(
                        _throwingArm.localRotation,
                        _throwRest,
                        .45f);
            }

            if (_gloveArm != null)
            {
                _gloveArm.localRotation =
                    Quaternion.Slerp(
                        _gloveArm.localRotation,
                        _gloveRest,
                        .45f);
            }
        }

        private void StartAction(
            IEnumerator routine)
        {
            StopAction();

            _actionRoutine =
                StartCoroutine(routine);
        }

        private void StopAction()
        {
            if (_actionRoutine == null)
                return;

            StopCoroutine(_actionRoutine);
            _actionRoutine = null;
        }

        private void FaceImmediately(
            Vector3 direction)
        {
            direction.y = 0f;

            if (direction.sqrMagnitude <
                .001f)
                return;

            transform.rotation =
                Quaternion.LookRotation(
                    direction.normalized,
                    Vector3.up);
        }

        private IEnumerator CatchRoutine(
            bool airborne)
        {
            float duration =
                airborne
                    ? .28f
                    : .22f;

            Quaternion gloveTarget =
                _gloveRest *
                Quaternion.Euler(
                    airborne
                        ? -125f
                        : -72f,
                    0f,
                    airborne
                        ? -18f
                        : -8f);

            Quaternion bodyTarget =
                _bodyRest *
                Quaternion.Euler(
                    airborne
                        ? -8f
                        : 20f,
                    0f,
                    0f);

            Quaternion throwTarget =
                _throwRest *
                Quaternion.Euler(
                    airborne
                        ? -30f
                        : 24f,
                    0f,
                    10f);

            yield return BlendPose(
                duration,
                bodyTarget,
                throwTarget,
                gloveTarget);

            // Secure the ball briefly so the catch reads on screen.
            yield return new WaitForSeconds(
                airborne
                    ? .16f
                    : .08f);

            yield return BlendPose(
                .16f,
                _bodyRest,
                _throwRest,
                _gloveRest);

            _actionRoutine = null;
        }

        private IEnumerator ReceiveRoutine()
        {
            Quaternion gloveTarget =
                _gloveRest *
                Quaternion.Euler(
                    -92f,
                    0f,
                    -12f);

            Quaternion bodyTarget =
                _bodyRest *
                Quaternion.Euler(
                    -5f,
                    0f,
                    0f);

            yield return BlendPose(
                .16f,
                bodyTarget,
                _throwRest,
                gloveTarget);

            yield return new WaitForSeconds(.08f);

            yield return BlendPose(
                .12f,
                _bodyRest,
                _throwRest,
                _gloveRest);

            _actionRoutine = null;
        }

        private IEnumerator ThrowRoutine()
        {
            Quaternion loadArm =
                _throwRest *
                Quaternion.Euler(
                    72f,
                    12f,
                    -25f);

            Quaternion gloveSet =
                _gloveRest *
                Quaternion.Euler(
                    -30f,
                    0f,
                    -18f);

            Quaternion bodyLoad =
                _bodyRest *
                Quaternion.Euler(
                    0f,
                    -18f,
                    -5f);

            yield return BlendPose(
                .12f,
                bodyLoad,
                loadArm,
                gloveSet);

            Quaternion releaseArm =
                _throwRest *
                Quaternion.Euler(
                    -115f,
                    -6f,
                    22f);

            Quaternion bodyRelease =
                _bodyRest *
                Quaternion.Euler(
                    8f,
                    22f,
                    4f);

            yield return BlendPose(
                .15f,
                bodyRelease,
                releaseArm,
                gloveSet);

            yield return BlendPose(
                .18f,
                _bodyRest,
                _throwRest,
                _gloveRest);

            _actionRoutine = null;
        }

        private IEnumerator ReadyFieldRoutine()
        {
            Quaternion glove =
                _gloveRest *
                Quaternion.Euler(
                    -35f,
                    0f,
                    -10f);

            Quaternion body =
                _bodyRest *
                Quaternion.Euler(
                    10f,
                    0f,
                    0f);

            yield return BlendPose(
                .14f,
                body,
                _throwRest,
                glove);

            _actionRoutine = null;
        }

        private IEnumerator BlendPose(
            float duration,
            Quaternion bodyTarget,
            Quaternion throwTarget,
            Quaternion gloveTarget)
        {
            duration =
                Mathf.Max(.03f, duration);

            Quaternion bodyStart =
                _body != null
                    ? _body.localRotation
                    : Quaternion.identity;

            Quaternion throwStart =
                _throwingArm != null
                    ? _throwingArm.localRotation
                    : Quaternion.identity;

            Quaternion gloveStart =
                _gloveArm != null
                    ? _gloveArm.localRotation
                    : Quaternion.identity;

            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;

                float t =
                    Mathf.SmoothStep(
                        0f,
                        1f,
                        Mathf.Clamp01(
                            elapsed / duration));

                if (_body != null)
                {
                    _body.localRotation =
                        Quaternion.Slerp(
                            bodyStart,
                            bodyTarget,
                            t);
                }

                if (_throwingArm != null)
                {
                    _throwingArm.localRotation =
                        Quaternion.Slerp(
                            throwStart,
                            throwTarget,
                            t);
                }

                if (_gloveArm != null)
                {
                    _gloveArm.localRotation =
                        Quaternion.Slerp(
                            gloveStart,
                            gloveTarget,
                            t);
                }

                yield return null;
            }
        }
    }
}
