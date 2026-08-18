using PortfolioBaseball.Core;
using UnityEngine;

namespace PortfolioBaseball.Gameplay
{
    /// <summary>
    /// Legacy scene installer kept compile-compatible for portfolio samples.
    /// The shipped GameScene uses ReadyToPlayGameController instead.
    /// </summary>
    public sealed class BaseballGameInstaller : MonoBehaviour
    {
        [SerializeField] private PitchController pitchController;
        [SerializeField] private BattingController battingController;
        [SerializeField] private BattedBallFlightController battedBallController;
        [SerializeField] private FieldingCoordinator fieldingCoordinator;
        [SerializeField] private RunnerCoordinator runnerCoordinator;
        [SerializeField] private PlayerViewCameraController cameraController;
        [SerializeField] private HUDPresenter hud;

        private GameSignals _signals;
        private MatchModel _match;
        private PlayResolver _resolver;
        private bool _swingOccurred;

        private void Awake()
        {
            _signals = new GameSignals();
            _match = new MatchModel(_signals);
            _resolver = new PlayResolver(_match, _signals);

            pitchController.PitchReleased += OnPitchReleased;
            pitchController.PitchCrossedPlate += OnPitchCrossedPlate;
            battingController.ContactResolved += OnContactResolved;
            battedBallController.BallLaunched += OnBallLaunched;
            battedBallController.FirstGroundContact += OnFirstGroundContact;
            battedBallController.FairLandingDestinationChanged += OnFairDestinationChanged;
            battedBallController.PlayResolved += OnBattedBallResolved;
            fieldingCoordinator.DefensivePlayResolved += OnDefensivePlayResolved;
            fieldingCoordinator.DefensiveThrowCompleted += OnDefensiveThrowCompleted;
            runnerCoordinator.RunnerPlayResolved += OnRunnerPlayResolved;

            hud.Bind(_signals);
        }

        private void OnDestroy()
        {
            pitchController.PitchReleased -= OnPitchReleased;
            pitchController.PitchCrossedPlate -= OnPitchCrossedPlate;
            battingController.ContactResolved -= OnContactResolved;
            battedBallController.BallLaunched -= OnBallLaunched;
            battedBallController.FirstGroundContact -= OnFirstGroundContact;
            battedBallController.FairLandingDestinationChanged -= OnFairDestinationChanged;
            battedBallController.PlayResolved -= OnBattedBallResolved;
            fieldingCoordinator.DefensivePlayResolved -= OnDefensivePlayResolved;
            fieldingCoordinator.DefensiveThrowCompleted -= OnDefensiveThrowCompleted;
            runnerCoordinator.RunnerPlayResolved -= OnRunnerPlayResolved;
            hud.Unbind();
        }

        private void OnPitchReleased(PitchSnapshot snapshot)
        {
            _swingOccurred = false;
            battingController.BeginPitch(snapshot);
            _signals.RaiseMessage(GameTextKo.Pitch);
        }

        private void OnPitchCrossedPlate(PitchResult result)
        {
            battingController.EndPitch();

            if (!_swingOccurred)
                _resolver.ResolveTakenPitch(result);
        }

        private void OnContactResolved(ContactResult result)
        {
            _swingOccurred = true;

            if (result.Quality == ContactQuality.Miss)
            {
                _resolver.ResolveSwingMiss();
                return;
            }

            if (!pitchController.TryTakeActiveBall(out Baseball ball))
            {
                _resolver.ResolveSwingMiss();
                return;
            }

            cameraController?.FollowBall(ball);
            battedBallController.Launch(
                ball,
                pitchController,
                result);
        }

        private void OnBallLaunched(BallLaunchSnapshot snapshot)
        {
            runnerCoordinator.StartBatterRun(
                snapshot.SuggestedDestination);

            fieldingCoordinator.BeginPlay(
                snapshot.Ball,
                snapshot.InitialFieldingTarget,
                snapshot.InfieldBallCandidate);
        }

        private void OnFirstGroundContact(
            Vector3 landingPoint,
            bool fair)
        {
            fieldingCoordinator.NotifyFirstGroundContact(
                landingPoint,
                fair);
        }

        private void OnFairDestinationChanged(
            BaseId destination)
        {
            runnerCoordinator.UpdatePlannedDestination(
                destination);
        }

        private void OnDefensivePlayResolved(
            DefensivePlayResult result)
        {
            if (result.AirborneCatch)
            {
                runnerCoordinator.ResolveAirOut();
                battedBallController.ResolveAirOut();
                return;
            }

            BaseId target =
                runnerCoordinator.ChooseThrowTarget(
                    result.FieldingPosition,
                    fieldingCoordinator.ThrowSpeed);

            fieldingCoordinator.ThrowSmart(
                result.Fielder,
                target);
        }

        private void OnDefensiveThrowCompleted(
            DefensiveThrowResult result)
        {
            runnerCoordinator.ResolveThrow(
                result.TargetBase,
                result.ArrivalTime);
        }

        private void OnRunnerPlayResolved(
            RunnerPlayResult result)
        {
            battedBallController.ResolveDefensivePlay(
                result.BatterOut,
                result.SafeBase);
        }

        private void OnBattedBallResolved(
            BattedBallResult result)
        {
            fieldingCoordinator.EndPlay();
            _resolver.ResolveBattedBall(result);
        }
    }
}
