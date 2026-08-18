using System;
using UnityEngine;

namespace PortfolioBaseball.Gameplay
{
    public sealed class BaseRunner : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float runSpeed = 3.2f;

        private Transform _target;
        private BaseId _targetBase;

        public RunnerState State { get; private set; } = RunnerState.Idle;
        public BaseId CurrentBase { get; private set; } = BaseId.Home;
        public BaseId TargetBase => _targetBase;
        public float RunSpeed => runSpeed;

        public event Action<BaseRunner, BaseId> ReachedBase;

        public void ConfigureRunSpeed(float speed)
        {
            runSpeed =
                Mathf.Clamp(
                    speed,
                    2.5f,
                    8f);
        }

        public void ResetRunner(
            Vector3 homePosition,
            Quaternion homeRotation)
        {
            transform.SetPositionAndRotation(
                homePosition,
                homeRotation);

            CurrentBase = BaseId.Home;
            _target = null;
            _targetBase = BaseId.Home;
            State = RunnerState.Idle;
        }

        public void RunTo(
            BaseId targetBase,
            Transform target)
        {
            if (target == null)
                return;

            _targetBase = targetBase;
            _target = target;
            State = RunnerState.Running;
        }

        public void MarkSafe(BaseId baseId)
        {
            CurrentBase = baseId;
            _target = null;
            _targetBase = baseId;
            State =
                baseId == BaseId.Home
                    ? RunnerState.Scored
                    : RunnerState.Safe;
        }

        public void MarkOut()
        {
            _target = null;
            State = RunnerState.Out;
        }

        private void Update()
        {
            if (State != RunnerState.Running ||
                _target == null)
                return;

            Vector3 destination =
                _target.position;

            Vector3 direction =
                destination - transform.position;

            direction.y = 0f;

            if (direction.sqrMagnitude > .001f)
            {
                Quaternion face =
                    Quaternion.LookRotation(
                        direction.normalized,
                        Vector3.up);

                transform.rotation =
                    Quaternion.Slerp(
                        transform.rotation,
                        face,
                        Time.deltaTime * 12f);
            }

            transform.position =
                Vector3.MoveTowards(
                    transform.position,
                    destination,
                    runSpeed * Time.deltaTime);

            if ((transform.position - destination)
                    .sqrMagnitude <= .01f)
            {
                CurrentBase = _targetBase;
                _target = null;
                State = RunnerState.Safe;

                ReachedBase?.Invoke(
                    this,
                    CurrentBase);
            }
        }
    }
}
