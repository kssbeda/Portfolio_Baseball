using System;
using UnityEngine;

namespace PortfolioBaseball.Gameplay
{
    public readonly struct RunnerPlayResult
    {
        public readonly bool BatterOut;
        public readonly BaseId ThrowTarget;
        public readonly BaseId SafeBase;
        public readonly float RunnerArrivalTime;
        public readonly float BallArrivalTime;
        public readonly OutMechanic OutMechanic;

        public RunnerPlayResult(
            bool batterOut,
            BaseId throwTarget,
            BaseId safeBase,
            float runnerArrivalTime,
            float ballArrivalTime,
            OutMechanic outMechanic = OutMechanic.None)
        {
            BatterOut = batterOut;
            ThrowTarget = throwTarget;
            SafeBase = safeBase;
            RunnerArrivalTime = runnerArrivalTime;
            BallArrivalTime = ballArrivalTime;
            OutMechanic = outMechanic;
        }
    }

    public sealed class RunnerCoordinator : MonoBehaviour
    {
        private BaseRunner _runner;
        private Transform _batterBox;
        private Transform _firstBase;
        private Transform _secondBase;
        private Transform _thirdBase;
        private Transform _batVisual;

        private BaseId _plannedDestination =
            BaseId.First;

        private bool _active;
        private bool _defenseThrowCompleted;
        private BaseId _lastThrowTarget;
        private float _lastBallArrivalTime;
        private bool _rundownActive;
        private BaseId _rundownSafeBase;
        private float _rundownRunnerArrival;
        private OutMechanic _lastOutMechanic =
            OutMechanic.None;

        private readonly float[] _arrivalTimes =
            new float[4];

        public event Action<RunnerPlayResult>
            RunnerPlayResolved;

        public event Action<BaseId, BaseId>
            RundownRelayRequested;

        public BaseId PlannedDestination =>
            _plannedDestination;

        public BaseId CurrentBase =>
            _runner != null
                ? _runner.CurrentBase
                : BaseId.Home;

        public bool IsActive => _active;
        public float RunnerSpeed =>
            _runner != null
                ? _runner.RunSpeed
                : 7f;

        public Vector3 HomePosition =>
            _batterBox != null
                ? _batterBox.position
                : Vector3.zero;

        public Vector3 FirstBasePosition =>
            _firstBase != null
                ? _firstBase.position
                : Vector3.zero;

        public Vector3 SecondBasePosition =>
            _secondBase != null
                ? _secondBase.position
                : Vector3.zero;

        public Vector3 ThirdBasePosition =>
            _thirdBase != null
                ? _thirdBase.position
                : Vector3.zero;

        public void Configure(
            BaseRunner runner,
            Transform batterBox,
            Transform firstBase,
            Transform secondBase,
            Transform thirdBase,
            Transform batVisual)
        {
            if (_runner != null)
                _runner.ReachedBase -= OnReachedBase;

            _runner = runner;
            _batterBox = batterBox;
            _firstBase = firstBase;
            _secondBase = secondBase;
            _thirdBase = thirdBase;
            _batVisual = batVisual;

            if (_runner != null)
            {
                _runner.ReachedBase += OnReachedBase;
                ResetForNextPlay();
            }
        }

        private void OnDestroy()
        {
            if (_runner != null)
                _runner.ReachedBase -= OnReachedBase;
        }

        public void StartBatterRun(
            BaseId plannedDestination)
        {
            if (_runner == null ||
                _batterBox == null ||
                _firstBase == null)
                return;

            _plannedDestination =
                ClampHitDestination(
                    plannedDestination);

            ResetArrivalTimes();
            _defenseThrowCompleted = false;
            _lastThrowTarget = BaseId.First;
            _lastBallArrivalTime =
                float.PositiveInfinity;
            _rundownActive = false;
            _lastOutMechanic = OutMechanic.None;

            _active = true;
            SetBatVisible(false);

            _runner.ResetRunner(
                _batterBox.position,
                _batterBox.rotation);

            RunNextLegFrom(BaseId.Home);
        }

        public void UpdatePlannedDestination(
            BaseId destination)
        {
            if (!_active)
                return;

            BaseId clamped =
                ClampHitDestination(destination);

            int minimumDestination =
                _runner.CurrentBase == BaseId.Home
                    ? (int)BaseId.First
                    : (int)_runner.CurrentBase;

            if ((int)clamped <
                minimumDestination)
            {
                clamped =
                    (BaseId)minimumDestination;
            }

            _plannedDestination = clamped;

            if (_runner.State !=
                RunnerState.Running)
            {
                RunNextLegFrom(
                    _runner.CurrentBase);
            }
        }

        public BaseRunningDecision ReevaluateAdvanceAfterFielded(
            Vector3 fielderPosition,
            float throwSpeed)
        {
            if (!_active ||
                _runner == null ||
                _firstBase == null ||
                _secondBase == null ||
                _thirdBase == null)
            {
                return new BaseRunningDecision(
                    _plannedDestination,
                    float.PositiveInfinity,
                    float.PositiveInfinity,
                    0f);
            }

            BaseRunningDecision decision =
                BaseRunningDecisionPlanner.EvaluateBatterRunner(
                    _runner.transform.position,
                    _runner.CurrentBase,
                    _runner.RunSpeed,
                    _firstBase.position,
                    _secondBase.position,
                    _thirdBase.position,
                    fielderPosition,
                    throwSpeed);

            BaseId previous =
                _plannedDestination;

            _plannedDestination =
                decision.Destination;

            // If the runner has already rounded a base but the defense fields
            // the ball quickly, allow him to retreat and hold the last safe base.
            if (_runner.State == RunnerState.Running &&
                (int)_runner.TargetBase >
                    (int)_plannedDestination)
            {
                Transform holdBase =
                    GetBaseTransform(
                        _plannedDestination);

                if (holdBase != null)
                {
                    _runner.RunTo(
                        _plannedDestination,
                        holdBase);
                }
            }
            else if (_runner.State != RunnerState.Running &&
                     (int)_runner.CurrentBase <
                        (int)_plannedDestination)
            {
                RunNextLegFrom(
                    _runner.CurrentBase);
            }

            return decision;
        }

        public BaseId ChooseThrowTarget(
            Vector3 fielderPosition,
            float throwSpeed)
        {
            if (!_active)
                return BaseId.First;

            throwSpeed =
                Mathf.Max(1f, throwSpeed);

            // Try to record the earliest possible out first.
            // A batter-runner can be forced at first, then tagged at later bases.
            for (int baseNumber = 1;
                 baseNumber <=
                    (int)_plannedDestination;
                 baseNumber++)
            {
                BaseId candidate =
                    (BaseId)baseNumber;

                if ((int)_runner.CurrentBase >=
                    baseNumber)
                    continue;

                float throwArrival =
                    EstimateBallArrival(
                        fielderPosition,
                        GetBaseTransform(candidate),
                        throwSpeed);

                float runnerArrival =
                    EstimateRunnerArrival(
                        candidate);

                if (throwArrival <=
                    runnerArrival + .08f)
                    return candidate;
            }

            // No likely out: throw ahead of the runner to the base
            // they are trying to reach, as a realistic cutoff/hold play.
            return _plannedDestination;
        }

        public float EstimateRunnerArrival(
            BaseId baseId)
        {
            int index = (int)baseId;

            if (index <= 0 ||
                index >= _arrivalTimes.Length)
                return Time.time;

            if (!float.IsPositiveInfinity(
                    _arrivalTimes[index]))
                return _arrivalTimes[index];

            if (_runner == null)
                return float.PositiveInfinity;

            float seconds = 0f;
            Vector3 from =
                _runner.transform.position;

            int nextBase =
                Mathf.Max(
                    (int)_runner.CurrentBase + 1,
                    1);

            if (_runner.State ==
                    RunnerState.Running &&
                (int)_runner.TargetBase >= nextBase)
            {
                nextBase =
                    (int)_runner.TargetBase;
            }

            for (int i = nextBase;
                 i <= index;
                 i++)
            {
                Transform target =
                    GetBaseTransform(
                        (BaseId)i);

                if (target == null)
                    return float.PositiveInfinity;

                seconds +=
                    Vector3.Distance(
                        from,
                        target.position) /
                    Mathf.Max(
                        1f,
                        _runner.RunSpeed);

                from = target.position;
            }

            return Time.time + seconds;
        }

        public void ResolveAirOut()
        {
            if (!_active)
                return;

            _runner.MarkOut();
            _active = false;
        }

        public void ResolveThrow(
            BaseId throwTarget,
            float ballArrivalTime,
            bool forceAtTarget = false)
        {
            if (!_active)
                return;

            // Second leg of a rundown: the ball has been relayed back toward
            // the base the runner is trying to retreat to.
            if (_rundownActive &&
                throwTarget == _rundownSafeBase)
            {
                float ballSeconds =
                    Mathf.Max(
                        0f,
                        ballArrivalTime -
                        Time.time);

                float runnerSeconds =
                    Mathf.Max(
                        0f,
                        _rundownRunnerArrival -
                        Time.time);

                bool taggedOut =
                    TagAndRundownPlanner.ResolveRundownTag(
                        runnerSeconds,
                        ballSeconds);

                _rundownActive = false;

                if (taggedOut)
                {
                    _runner.MarkOut();
                    _active = false;
                    _lastOutMechanic =
                        OutMechanic.Rundown;

                    RunnerPlayResolved?.Invoke(
                        new RunnerPlayResult(
                            true,
                            throwTarget,
                            _rundownSafeBase,
                            _rundownRunnerArrival,
                            ballArrivalTime,
                            OutMechanic.Rundown));
                }
                else
                {
                    _runner.MarkSafe(
                        _rundownSafeBase);

                    ResolveSafeAtDestination(
                        throwTarget,
                        _rundownRunnerArrival,
                        ballArrivalTime);
                }

                return;
            }

            float runnerArrival =
                EstimateRunnerArrival(
                    throwTarget);

            TagPlayDecision tagDecision =
                TagAndRundownPlanner.Evaluate(
                    _runner.CurrentBase,
                    throwTarget,
                    forceAtTarget,
                    runnerArrival,
                    ballArrivalTime);

            if (tagDecision.Out)
            {
                _runner.MarkOut();
                _active = false;
                _lastOutMechanic =
                    tagDecision.Mechanic;

                RunnerPlayResolved?.Invoke(
                    new RunnerPlayResult(
                        true,
                        throwTarget,
                        _runner.CurrentBase,
                        runnerArrival,
                        ballArrivalTime,
                        tagDecision.Mechanic));

                return;
            }

            if (tagDecision.Retreat &&
                _runner.CurrentBase != BaseId.Home)
            {
                Transform retreat =
                    GetBaseTransform(
                        tagDecision.RetreatBase);

                if (retreat != null)
                {
                    _rundownActive = true;
                    _rundownSafeBase =
                        tagDecision.RetreatBase;

                    float distance =
                        Vector3.Distance(
                            _runner.transform.position,
                            retreat.position);

                    _rundownRunnerArrival =
                        Time.time +
                        distance /
                        Mathf.Max(
                            1f,
                            _runner.RunSpeed);

                    _runner.RunTo(
                        _rundownSafeBase,
                        retreat);

                    RundownRelayRequested?.Invoke(
                        throwTarget,
                        _rundownSafeBase);

                    return;
                }
            }

            _defenseThrowCompleted = true;
            _lastThrowTarget = throwTarget;
            _lastBallArrivalTime =
                ballArrivalTime;

            if (_runner.State !=
                    RunnerState.Running &&
                (int)_runner.CurrentBase <
                    (int)_plannedDestination)
            {
                RunNextLegFrom(
                    _runner.CurrentBase);
            }

            if ((int)_runner.CurrentBase >=
                (int)_plannedDestination)
            {
                ResolveSafeAtDestination(
                    throwTarget,
                    runnerArrival,
                    ballArrivalTime);
            }
        }

        public void ResolveNoThrowSafe()
        {
            if (!_active)
                return;

            if ((int)_runner.CurrentBase <
                (int)_plannedDestination)
            {
                _runner.MarkSafe(
                    _plannedDestination);
            }

            ResolveSafeAtDestination(
                _plannedDestination,
                Time.time,
                float.PositiveInfinity);
        }

        public void ResetForNextPlay()
        {
            _active = false;
            _plannedDestination =
                BaseId.First;

            ResetArrivalTimes();
            _defenseThrowCompleted = false;
            _lastThrowTarget = BaseId.First;
            _lastBallArrivalTime =
                float.PositiveInfinity;
            _rundownActive = false;
            _lastOutMechanic = OutMechanic.None;

            if (_runner != null &&
                _batterBox != null)
            {
                _runner.ResetRunner(
                    _batterBox.position,
                    _batterBox.rotation);
            }

            SetBatVisible(true);
        }

        private void OnReachedBase(
            BaseRunner runner,
            BaseId baseId)
        {
            if (!_active)
                return;

            _arrivalTimes[(int)baseId] =
                Time.time;

            if ((int)baseId <
                (int)_plannedDestination)
            {
                RunNextLegFrom(baseId);
                return;
            }

            if (_defenseThrowCompleted)
            {
                ResolveSafeAtDestination(
                    _lastThrowTarget,
                    Time.time,
                    _lastBallArrivalTime);
            }

            // Otherwise the runner waits on the base while the defensive
            // throw is still traveling.
        }

        private void RunNextLegFrom(
            BaseId current)
        {
            int next =
                (int)current + 1;

            if (next >
                (int)_plannedDestination)
                return;

            BaseId nextBase =
                (BaseId)next;

            Transform target =
                GetBaseTransform(nextBase);

            if (target != null)
                _runner.RunTo(
                    nextBase,
                    target);
        }

        private void ResolveSafeAtDestination(
            BaseId throwTarget,
            float runnerArrival,
            float ballArrival)
        {
            _runner.MarkSafe(
                _plannedDestination);

            _active = false;

            RunnerPlayResolved?.Invoke(
                new RunnerPlayResult(
                    false,
                    throwTarget,
                    _plannedDestination,
                    runnerArrival,
                    ballArrival,
                    OutMechanic.None));
        }

        private Transform GetBaseTransform(
            BaseId baseId)
        {
            return baseId switch
            {
                BaseId.First => _firstBase,
                BaseId.Second => _secondBase,
                BaseId.Third => _thirdBase,
                _ => _batterBox
            };
        }

        private static float EstimateBallArrival(
            Vector3 from,
            Transform target,
            float throwSpeed)
        {
            if (target == null)
                return float.PositiveInfinity;

            return
                Time.time +
                Vector3.Distance(
                    from,
                    target.position) /
                throwSpeed;
        }

        private static BaseId ClampHitDestination(
            BaseId baseId)
        {
            if ((int)baseId < (int)BaseId.First)
                return BaseId.First;

            if ((int)baseId > (int)BaseId.Third)
                return BaseId.Third;

            return baseId;
        }

        private void ResetArrivalTimes()
        {
            for (int i = 0;
                 i < _arrivalTimes.Length;
                 i++)
            {
                _arrivalTimes[i] =
                    float.PositiveInfinity;
            }
        }

        private void SetBatVisible(
            bool visible)
        {
            if (_batVisual != null)
                _batVisual.gameObject
                    .SetActive(visible);
        }
    }
}
