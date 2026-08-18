using System.Collections;
using PortfolioBaseball.Core;
using PortfolioBaseball.Data;
using PortfolioBaseball.Presentation;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace PortfolioBaseball.Gameplay
{
    public sealed class ReadyToPlayGameController : MonoBehaviour
    {
        public enum TurnMode
        {
            Offense,
            Defense
        }

        private const float ReadyDelaySeconds = 1.25f;

        // Ball-in-play presentation is intentionally faster than pitching.
        // All gameplay systems share the same time scale, preserving relative
        // runner/ball/throw timing while reducing real-world waiting.
        private const float PostHitTimeScale = 1.40f;
        private const float NormalTimeScale = 1f;

        private PitchController _pitcher;
        private BattingController _playerBatter;
        private BattingController _opponentBatter;
        private BattedBallFlightController _ballFlight;
        private PitchDefinition _pitch;
        private PlayerViewCameraController _camera;

        private PitcherMotionController _opponentPitcherMotion;
        private PitcherMotionController _playerPitcherMotion;
        private BatterSwingMotion _playerSwing;
        private BatterSwingMotion _opponentSwing;

        private FieldingCoordinator _fielding;
        private RunnerCoordinator _playerRunner;
        private RunnerCoordinator _opponentRunner;
        private BattingLineupController _playerLineup;
        private BattingLineupController _opponentLineup;
        private FielderAgent[] _playerFielders;
        private FielderAgent[] _opponentFielders;
        private BaseOccupancyVisualizer _baseOccupancy;

        private GameObject _playerBatterVisual;
        private GameObject _opponentBatterVisual;
        private GameObject _opponentPitcherVisual;
        private GameObject _playerPitcherVisual;
        private GameObject _opponentCatcherVisual;
        private GameObject _playerCatcherVisual;
        private ViewSelectiveCharacterVisibility _opponentCatcherVisibility;
        private ViewSelectiveCharacterVisibility _playerCatcherVisibility;
        private GameObject _offenseOverlay;
        private GameObject _defenseOverlay;

        private Text _scoreText;
        private Text _inningText;
        private Text _countText;
        private Text _basesText;
        private BaseDiamondHUD _baseDiamondHud;
        private Text _turnText;
        private Text _statusText;
        private Text _resultText;
        private Button _readyButton;
        private Button _actionButton;
        private Button _demoOutButton;
        private Text _actionButtonLabel;
        private RectTransform _readyButtonRect;
        private RectTransform _actionButtonRect;
        private RectTransform _demoOutButtonRect;
        private GamePauseMenu _pauseMenu;
        private BattingFeedbackPresenter _battingFeedback;

        private bool _defensePitchArmed;
        private bool _gameFinished;

        private readonly GameSignals _signals = new();
        private MatchModel _match;
        private PlayResolver _resolver;

        // Player is Blue / away team.
        // Top half = player offense, bottom half = player defense.
        private TurnMode _turn = TurnMode.Offense;

        private bool _pitchInProgress;
        private bool _pitchReleased;
        private bool _swingOccurred;
        private bool _fairBallPlayActive;

        private Vector3 _defenseTargetWorld;
        private int _opponentPitchIndex;
        private Coroutine _readyRoutine;
        private Coroutine _opponentSwingRoutine;
        private Coroutine _resultTransitionRoutine;

        private const float ResultConfirmSeconds = .85f;
        private Coroutine _messageRoutine;
        private bool _advanceBatterAfterPlay;

        // Multi-runner ground-ball state.
        private int _prePlayBaseMask;
        private float _ballInPlayStartedAt;
        private bool _leadForceSequence;
        private bool _leadForceOut;
        private BaseId _leadForceBase = BaseId.First;
        private bool _customMultiRunnerResolved;
        private Vector3 _lastFieldingPosition;
        private bool _tagUpThrowInProgress;
        private float _tagUpRunnerHomeArrival;
        private int _outsBeforeBallInPlay;

        private RunnerCoordinator ActiveRunner =>
            _turn == TurnMode.Offense
                ? _playerRunner
                : _opponentRunner;

        public void Configure(
            PitchController pitcher,
            BattingController playerBatter,
            BattingController opponentBatter,
            BattedBallFlightController ballFlight,
            PitchDefinition pitch,
            PlayerViewCameraController cameraController,
            PitcherMotionController opponentPitcherMotion,
            PitcherMotionController playerPitcherMotion,
            BatterSwingMotion playerSwing,
            BatterSwingMotion opponentSwing,
            FieldingCoordinator fielding,
            RunnerCoordinator playerRunner,
            RunnerCoordinator opponentRunner,
            BattingLineupController playerLineup,
            BattingLineupController opponentLineup,
            FielderAgent[] playerFielders,
            FielderAgent[] opponentFielders,
            BaseOccupancyVisualizer baseOccupancy,
            GameObject playerBatterVisual,
            GameObject opponentBatterVisual,
            GameObject opponentPitcherVisual,
            GameObject playerPitcherVisual,
            GameObject opponentCatcherVisual,
            GameObject playerCatcherVisual,
            GameObject offenseOverlay,
            GameObject defenseOverlay,
            Text scoreText,
            Text inningText,
            Text countText,
            Text basesText,
            Text turnText,
            Text statusText,
            Text resultText)
        {
            _pitcher = pitcher;
            _playerBatter = playerBatter;
            _opponentBatter = opponentBatter;
            _ballFlight = ballFlight;
            _pitch = pitch;
            _camera = cameraController;

            if (_pitcher != null &&
                _pitcher.StrikeZoneCenter != null)
            {
                _defenseTargetWorld =
                    _pitcher.StrikeZoneCenter.position;
            }

            _opponentPitcherMotion = opponentPitcherMotion;
            _playerPitcherMotion = playerPitcherMotion;
            _playerSwing = playerSwing;
            _opponentSwing = opponentSwing;

            _fielding = fielding;
            _playerRunner = playerRunner;
            _opponentRunner = opponentRunner;
            _playerLineup = playerLineup;
            _opponentLineup = opponentLineup;

            if (_playerLineup != null)
            {
                _playerBatter?.SetHandedness(
                    _playerLineup.CurrentIsLeftHanded);
            }

            if (_opponentLineup != null)
            {
                _opponentBatter?.SetHandedness(
                    _opponentLineup.CurrentIsLeftHanded);
            }
            _playerFielders = playerFielders;
            _opponentFielders = opponentFielders;
            _baseOccupancy = baseOccupancy;

            _playerBatterVisual = playerBatterVisual;
            _opponentBatterVisual = opponentBatterVisual;
            _opponentPitcherVisual = opponentPitcherVisual;
            _playerPitcherVisual = playerPitcherVisual;
            _opponentCatcherVisual = opponentCatcherVisual;
            _playerCatcherVisual = playerCatcherVisual;

            _opponentCatcherVisibility =
                _opponentCatcherVisual != null
                    ? _opponentCatcherVisual.GetComponent<ViewSelectiveCharacterVisibility>()
                    : null;

            _playerCatcherVisibility =
                _playerCatcherVisual != null
                    ? _playerCatcherVisual.GetComponent<ViewSelectiveCharacterVisibility>()
                    : null;

            _offenseOverlay = offenseOverlay;
            _defenseOverlay = defenseOverlay;

            _scoreText = scoreText;
            _inningText = inningText;
            _countText = countText;
            _basesText = basesText;
            _baseDiamondHud =
                _basesText != null
                    ? _basesText.GetComponent<BaseDiamondHUD>()
                    : null;
            _turnText = turnText;
            _statusText = statusText;
            _resultText = resultText;

            _match = new MatchModel(_signals);
            _resolver = new PlayResolver(_match, _signals);

            _signals.ScoreChanged += OnScoreChanged;
            _signals.CountChanged += OnCountChanged;
            _signals.InningChanged += OnInningChanged;
            _signals.BasesChanged += OnBasesChanged;
            _signals.MessageChanged += OnMessageChanged;

            _pitcher.PitchReleased += OnPitchReleased;
            _pitcher.PitchCrossedPlate += OnPitchCrossedPlate;
            _playerBatter.ContactResolved += OnPlayerContact;
            _opponentBatter.ContactResolved += OnOpponentContact;
            _ballFlight.BallLaunched += OnBallLaunched;
            _ballFlight.FirstGroundContact += OnFirstGroundContact;
            _ballFlight.FairLandingDestinationChanged +=
                OnFairLandingDestinationChanged;
            _ballFlight.PlayResolved += OnBattedBallResolved;

            _fielding.DefensivePlayResolved += OnDefensivePlayResolved;
            _fielding.DefensiveThrowCompleted += OnDefensiveThrowCompleted;
            _playerRunner.RunnerPlayResolved += OnRunnerPlayResolved;
            _opponentRunner.RunnerPlayResolved += OnRunnerPlayResolved;
            _playerRunner.RundownRelayRequested += OnRundownRelayRequested;
            _opponentRunner.RundownRelayRequested += OnRundownRelayRequested;

            if (_playerLineup != null)
                _playerLineup.BatterChanged += OnPlayerBatterChanged;

            if (_opponentLineup != null)
                _opponentLineup.BatterChanged += OnOpponentBatterChanged;

            OnScoreChanged(0, 0, 1);
            OnCountChanged(0, 0, 0);
            OnInningChanged(1, true);
            OnBasesChanged(0);

            SyncTurnToHalfInning(forceVisualRefresh: true);
        }

        public void SetReadyButton(Button readyButton)
        {
            _readyButton = readyButton;
            _readyButtonRect =
                _readyButton != null
                    ? _readyButton.GetComponent<RectTransform>()
                    : null;

            UpdateControlLayout();
            SetReadyHelpVisible(true);
        }

        public void SetActionButton(Button actionButton)
        {
            _actionButton = actionButton;

            if (_actionButton != null)
            {
                _actionButtonLabel =
                    _actionButton.GetComponentInChildren<Text>(true);

                _actionButtonRect =
                    _actionButton.GetComponent<RectTransform>();
            }

            UpdateControlLayout();
            RefreshActionButtonForIdle();
        }

        public void SetDemoOutButton(
            Button demoOutButton)
        {
            _demoOutButton =
                demoOutButton;

            _demoOutButtonRect =
                _demoOutButton != null
                    ? _demoOutButton.GetComponent<RectTransform>()
                    : null;

            UpdateControlLayout();
            RefreshDemoOutButton();
        }

        private void SetDemoOutButtonVisible(
            bool visible)
        {
            if (_demoOutButton == null)
                return;

            bool readyState =
                !_pitchInProgress &&
                !_pitchReleased &&
                !_defensePitchArmed &&
                !_fairBallPlayActive &&
                _readyRoutine == null;

            _demoOutButton.gameObject.SetActive(
                visible &&
                readyState &&
                _turn == TurnMode.Offense &&
                !_gameFinished);
        }

        private void RefreshDemoOutButton()
        {
            SetDemoOutButtonVisible(true);
        }

        public void DemoImmediateOut()
        {
            if (_gameFinished ||
                _turn != TurnMode.Offense ||
                _fairBallPlayActive)
            {
                return;
            }

            // Cancel any live pitch before applying the demo result.
            if (_readyRoutine != null)
            {
                StopCoroutine(
                    _readyRoutine);
                _readyRoutine = null;
            }

            if (_opponentSwingRoutine != null)
            {
                StopCoroutine(
                    _opponentSwingRoutine);
                _opponentSwingRoutine = null;
            }

            _pitcher?.CancelActivePitch();
            _playerBatter?.EndPitch();
            _opponentBatter?.EndPitch();

            _swingOccurred = true;
            _pitchInProgress = false;
            _pitchReleased = false;
            _defensePitchArmed = false;
            _advanceBatterAfterPlay = true;

            SetActionButtonVisible(false);
            SetDemoOutButtonVisible(false);

            _match.RecordOut();

            _battingFeedback?.ShowPlayResult(
                "데모 아웃",
                "포트폴리오 진행 확인용 즉시 아웃");

            SetStatus(
                "데모 아웃! 다음 타석으로 진행합니다");

            EndPitchState();
        }

        public void SetBattingFeedback(
            BattingFeedbackPresenter presenter)
        {
            _battingFeedback = presenter;
        }

        public void SetPauseMenu(GamePauseMenu pauseMenu)
        {
            _pauseMenu = pauseMenu;
            _pauseMenu?.SetAvailable(false);
        }

        private void SetReadyHelpVisible(bool visible)
        {
            if (_readyButton != null)
                _readyButton.gameObject.SetActive(visible);

            if (_statusText != null)
                _statusText.gameObject.SetActive(visible);

            _pauseMenu?.SetAvailable(visible);
        }

        private void SetActionButtonVisible(bool visible)
        {
            if (_actionButton != null)
                _actionButton.gameObject.SetActive(visible);
        }

        private void SetActionButtonLabel(string value)
        {
            if (_actionButtonLabel != null)
                _actionButtonLabel.text = value;
        }

        private void RefreshActionButtonForIdle()
        {
            if (_turn == TurnMode.Offense)
            {
                SetActionButtonLabel("스윙");
                SetActionButtonVisible(false);
            }
            else
            {
                SetActionButtonLabel("투구");
                SetActionButtonVisible(false);
            }
        }

        private void EnablePostHitTempo()
        {
            if (Time.timeScale <= 0f)
                return;

            Time.timeScale =
                PostHitTimeScale;
        }

        private void RestoreNormalTempo()
        {
            if (Time.timeScale <= 0f)
                return;

            Time.timeScale =
                NormalTimeScale;
        }

        private void OnDestroy()
        {
            _resultTransitionRoutine = null;

            if (Time.timeScale > 0f)
                Time.timeScale = NormalTimeScale;

            _signals.ScoreChanged -= OnScoreChanged;
            _signals.CountChanged -= OnCountChanged;
            _signals.InningChanged -= OnInningChanged;
            _signals.BasesChanged -= OnBasesChanged;
            _signals.MessageChanged -= OnMessageChanged;

            if (_pitcher != null)
            {
                _pitcher.PitchReleased -= OnPitchReleased;
                _pitcher.PitchCrossedPlate -= OnPitchCrossedPlate;
            }

            if (_playerBatter != null)
                _playerBatter.ContactResolved -= OnPlayerContact;

            if (_opponentBatter != null)
                _opponentBatter.ContactResolved -= OnOpponentContact;

            if (_ballFlight != null)
            {
                _ballFlight.BallLaunched -= OnBallLaunched;
                _ballFlight.FirstGroundContact -= OnFirstGroundContact;
                _ballFlight.FairLandingDestinationChanged -=
                    OnFairLandingDestinationChanged;
                _ballFlight.PlayResolved -= OnBattedBallResolved;
            }

            if (_fielding != null)
            {
                _fielding.DefensivePlayResolved -= OnDefensivePlayResolved;
                _fielding.DefensiveThrowCompleted -= OnDefensiveThrowCompleted;
            }

            if (_playerRunner != null)
            {
                _playerRunner.RunnerPlayResolved -= OnRunnerPlayResolved;
                _playerRunner.RundownRelayRequested -= OnRundownRelayRequested;
            }

            if (_opponentRunner != null)
            {
                _opponentRunner.RunnerPlayResolved -= OnRunnerPlayResolved;
                _opponentRunner.RundownRelayRequested -= OnRundownRelayRequested;
            }

            if (_playerLineup != null)
                _playerLineup.BatterChanged -= OnPlayerBatterChanged;

            if (_opponentLineup != null)
                _opponentLineup.BatterChanged -= OnOpponentBatterChanged;
        }

        public void Ready()
        {
            if (_gameFinished ||
                _pitchInProgress ||
                _defensePitchArmed ||
                _ballFlight.IsActive ||
                _readyRoutine != null)
                return;

            _swingOccurred = false;
            _pitchReleased = false;
            _fairBallPlayActive = false;

            SetReadyHelpVisible(false);
            SetDemoOutButtonVisible(false);

            if (_turn == TurnMode.Defense)
            {
                _defensePitchArmed = true;
                _offenseOverlay?.SetActive(false);
                _defenseOverlay?.SetActive(true);

                SetActionButtonLabel("투구");
                SetActionButtonVisible(true);
                return;
            }

            _pitchInProgress = true;
            SetActionButtonLabel("스윙");
            SetActionButtonVisible(true);

            _readyRoutine = StartCoroutine(
                OffenseReadySequence());
        }

        public void ActionButtonPressed()
        {
            if (_gameFinished)
                return;

            if (_turn == TurnMode.Defense)
            {
                PitchFromSelectedTarget();
                return;
            }

            Swing();
        }

        public void Swing()
        {
            if (_turn != TurnMode.Offense ||
                !_pitchInProgress ||
                !_pitchReleased ||
                _swingOccurred)
                return;

            // One swing per pitch. Hide the button immediately so the player
            // gets clear feedback that the input was consumed.
            SetActionButtonVisible(false);

            _playerSwing?.PlaySwing();
            _playerBatter.SwingNow();
        }

        private void PitchFromSelectedTarget()
        {
            if (_turn != TurnMode.Defense ||
                !_defensePitchArmed ||
                _pitchInProgress ||
                _readyRoutine != null)
                return;

            _defensePitchArmed = false;
            _pitchInProgress = true;

            SetActionButtonVisible(false);
            _readyRoutine = StartCoroutine(
                DefensePitchSequence());
        }

        // Kept for debugging, but the shipped UI no longer needs manual switching.
        public void ToggleTurn()
        {
            if (_pitchInProgress ||
                _ballFlight.IsActive ||
                _readyRoutine != null)
                return;

            _turn = _turn == TurnMode.Offense
                ? TurnMode.Defense
                : TurnMode.Offense;

            ApplyTurnVisuals();
        }

        public void SetDefenseTarget(
            Vector3 worldTarget)
        {
            _defenseTargetWorld =
                worldTarget;
        }

        private IEnumerator OffenseReadySequence()
        {
            _offenseOverlay?.SetActive(true);
            _defenseOverlay?.SetActive(false);

            yield return new WaitForSeconds(
                ReadyDelaySeconds);

            PitcherMotionController motion =
                _opponentPitcherMotion;

            if (motion != null)
            {
                motion.PlayPitch();
                yield return new WaitForSeconds(
                    motion.ReleaseDelay);
            }

            _readyRoutine = null;
            ThrowNow();
        }

        private IEnumerator DefensePitchSequence()
        {
            // Small confirmation beat after the user presses 투구.
            yield return new WaitForSeconds(.25f);

            PitcherMotionController motion =
                _playerPitcherMotion;

            if (motion != null)
            {
                motion.PlayPitch();
                yield return new WaitForSeconds(
                    motion.ReleaseDelay);
            }

            _readyRoutine = null;
            ThrowNow();
        }

        private void ThrowNow()
        {
            if (_turn == TurnMode.Defense)
            {
                _pitcher.ThrowAtWorldTarget(
                    _pitch,
                    _defenseTargetWorld);
                return;
            }

            _pitcher.Throw(
                _pitch,
                CreateOpponentPitchAim());
        }

        private Vector2 CreateOpponentPitchAim()
        {
            int index = _opponentPitchIndex++ % 5;

            switch (index)
            {
                case 0:
                    return Vector2.zero;

                case 1:
                    return new Vector2(
                        -PitchController.StrikeHalfWidth * .55f,
                        PitchController.StrikeHalfHeight * .45f);

                case 2:
                    return new Vector2(
                        PitchController.StrikeHalfWidth * .58f,
                        -PitchController.StrikeHalfHeight * .40f);

                case 3:
                    return new Vector2(
                        PitchController.StrikeHalfWidth * .30f,
                        PitchController.StrikeHalfHeight * .62f);

                default:
                    return new Vector2(
                        PitchController.StrikeHalfWidth * 1.18f,
                        PitchController.StrikeHalfHeight * .10f);
            }
        }

        private void OnPitchReleased(PitchSnapshot snapshot)
        {
            _pitchReleased = true;

            SetStatus(_turn == TurnMode.Offense
                ? "공 궤적과 타격 위치를 보고 스윙하세요"
                : "투구 중");

            if (_turn == TurnMode.Offense)
            {
                _offenseOverlay?.SetActive(true);
                _defenseOverlay?.SetActive(false);
                _playerBatter.BeginPitch(snapshot);
            }
            else
            {
                _opponentBatter.BeginPitch(snapshot);

                if (_opponentSwingRoutine != null)
                    StopCoroutine(_opponentSwingRoutine);

                _opponentSwingRoutine = StartCoroutine(
                    OpponentSwingRoutine(snapshot));
            }
        }

        private IEnumerator OpponentSwingRoutine(
            PitchSnapshot snapshot)
        {
            // Portfolio defense demo: the opponent should put the ball in play
            // frequently enough that the user can actually test fielding.
            float desiredOffset =
                -0.07f +
                Mathf.Sin(
                    Time.time * 1.53f) *
                .018f;

            float wait = Mathf.Max(
                0f,
                snapshot.PlateArrivalTime -
                Time.time +
                desiredOffset);

            yield return new WaitForSeconds(wait);

            if (!_pitchInProgress ||
                _swingOccurred)
            {
                yield break;
            }

            Vector2 aiAim =
                snapshot.PlateOffsetNormalized +
                new Vector2(
                    Mathf.Sin(
                        Time.time * 2.17f) * .018f,
                    Mathf.Cos(
                        Time.time * 1.83f) * .016f);

            _opponentBatter.SetAim(aiAim);
            _opponentSwing?.PlaySwing();
            _opponentBatter.SwingNow();
        }

        private void OnPitchCrossedPlate(PitchResult result)
        {
            if (!_swingOccurred)
            {
                _advanceBatterAfterPlay =
                    result.IsStrike
                        ? _match.Strikes >= 2
                        : _match.Balls >= 3;

                _resolver.ResolveTakenPitch(result);
            }

            EndPitchState();
        }

        private void OnPlayerContact(ContactResult result)
        {
            _swingOccurred = true;
            ResolveContact(result);
        }

        private void OnOpponentContact(ContactResult result)
        {
            _swingOccurred = true;
            ResolveContact(result);
        }

        private void ResolveContact(ContactResult result)
        {
            BatterSwingMotion activeSwing =
                _turn == TurnMode.Offense
                    ? _playerSwing
                    : _opponentSwing;

            activeSwing?.RegisterContact(
                result.Quality);

            _battingFeedback?.ShowContact(
                result);

            _camera?.PlayContactImpact(
                result.Quality);

            if (result.Quality == ContactQuality.Miss)
            {
                _advanceBatterAfterPlay =
                    _match.Strikes >= 2;

                _resolver.ResolveSwingMiss();
                EndPitchState();
                return;
            }

            if (!_pitcher.TryTakeActiveBall(
                    out Baseball ball))
            {
                _advanceBatterAfterPlay =
                    _match.Strikes >= 2;

                _resolver.ResolveSwingMiss();
                EndPitchState();
                return;
            }

            _offenseOverlay?.SetActive(false);
            _defenseOverlay?.SetActive(false);

            _camera.FollowBall(ball);
            _ballFlight.Launch(
                ball,
                _pitcher,
                result);
        }

        private void OnBallLaunched(
            BallLaunchSnapshot snapshot)
        {
            SetDemoOutButtonVisible(false);
            EnablePostHitTempo();

            // In real baseball the batter-runner starts immediately on contact.
            // Fair/foul is resolved by the actual first ground contact, not by
            // a prediction that can disagree with what the player sees.
            _fairBallPlayActive = true;
            _prePlayBaseMask = _match.BaseMask;
            _outsBeforeBallInPlay = _match.Outs;
            _ballInPlayStartedAt = Time.time;
            _leadForceSequence = false;
            _leadForceOut = false;
            _customMultiRunnerResolved = false;

            _baseOccupancy?.PreviewAdvance(
                _prePlayBaseMask,
                (int)snapshot.SuggestedDestination);

            ActiveRunner?.StartBatterRun(
                snapshot.SuggestedDestination);

            FielderAgent[] defense =
                _turn == TurnMode.Offense
                    ? _opponentFielders
                    : _playerFielders;

            _fielding.SetFielders(defense);
            _fielding.BeginPlay(
                snapshot.Ball,
                snapshot.InitialFieldingTarget,
                snapshot.InfieldBallCandidate);

            _camera.FollowBattedBall(
                snapshot.Ball,
                snapshot.PredictedLanding,
                _fielding.AssignedFielder);

            if (snapshot.PredictedFair)
            {
                SetStatus(
                    snapshot.InfieldBallCandidate
                        ? "내야 타구! 가까운 수비수가 앞으로 들어와 처리합니다"
                        : "외야 타구! 가장 가까운 수비수가 낙하지점으로 이동합니다");
            }
            else
            {
                // A foul fly is still live until it lands; a defender may catch
                // it for an out under baseball rules.
                SetStatus(
                    "파울 지역 예상 · 뜬공을 잡으면 아웃, 떨어지면 파울");
            }
        }

        private void OnFirstGroundContact(
            Vector3 landingPoint,
            bool fair)
        {
            if (!_fairBallPlayActive)
                return;

            _fielding.NotifyFirstGroundContact(
                landingPoint,
                fair);

            if (fair &&
                _fielding.AssignedFielder != null)
            {
                _camera.FocusFielding(
                    _ballFlight.CurrentBall,
                    _fielding.AssignedFielder);
            }

            if (fair)
            {
                SetStatus(
                    "페어! 인플레이");

                _battingFeedback?.ShowPlayResult(
                    "페어!",
                    "인플레이 · 수비가 타구를 처리합니다");
            }
            else
            {
                SetStatus(
                    "파울!");

                _battingFeedback?.ShowPlayResult(
                    "파울!",
                    "파울 지역 첫 바운드");
            }
        }

        private void OnFairLandingDestinationChanged(
            BaseId destination)
        {
            if (!_fairBallPlayActive)
                return;

            ActiveRunner?.UpdatePlannedDestination(
                destination);

            SetStatus(
                destination switch
                {
                    BaseId.Third =>
                        "깊은 타구! 타자가 3루까지 노립니다",
                    BaseId.Second =>
                        "장타 코스! 타자가 2루까지 노립니다",
                    _ =>
                        "페어 타구! 타자가 1루로 달립니다"
                });
        }

        private void OnDefensivePlayResolved(
            DefensivePlayResult result)
        {
            if (!_fairBallPlayActive)
                return;

            _lastFieldingPosition =
                result.FieldingPosition;

            _camera.FocusFielding(
                _ballFlight.CurrentBall,
                result.Fielder);

            if (result.AirborneCatch)
            {
                float catchDistance =
                    HorizontalDistanceFromHome(
                        result.FieldingPosition);

                TagUpPlan tagPlan =
                    TagUpPlayPlanner.Evaluate(
                        _prePlayBaseMask,
                        _outsBeforeBallInPlay,
                        catchDistance);

                if (tagPlan.AttemptAdvance)
                {
                    StartCoroutine(
                        ResolveTagUpAfterCatch(
                            result.Fielder,
                            result.FieldingPosition));
                }
                else
                {
                    StartCoroutine(
                        ResolveCaughtFlyAfterPresentation());
                }

                return;
            }

            RunnerCoordinator runner =
                ActiveRunner;

            if (runner == null)
                return;

            BaseId beforeDecision =
                runner.PlannedDestination;

            BaseRunningDecision runningDecision =
                runner.ReevaluateAdvanceAfterFielded(
                    result.FieldingPosition,
                    _fielding.ThrowSpeed);

            if (runningDecision.Destination !=
                beforeDecision)
            {
                SetStatus(
                    RunningDecisionMessage(
                        beforeDecision,
                        runningDecision));
            }

            BaseId throwTarget;

            if ((_prePlayBaseMask & 0b001) != 0)
            {
                // Existing runner on first creates a force chain.
                // Prefer the lead supported force (2B or 3B), then relay to 1B.
                throwTarget =
                    MultiRunnerPlayPlanner.ChooseForceTarget(
                        _prePlayBaseMask);

                _leadForceSequence = true;
                _leadForceBase = throwTarget;

                SetStatus(
                    $"포스 플레이! {BaseName(throwTarget)} 승부");
            }
            else
            {
                throwTarget =
                    runner.ChooseThrowTarget(
                        result.FieldingPosition,
                        _fielding.ThrowSpeed);

                SetStatus(
                    $"수비가 {BaseName(throwTarget)}로 송구합니다");
            }

            FrameThrowPlay(
                result.Fielder,
                throwTarget);

            _fielding.ThrowSmart(
                result.Fielder,
                throwTarget);
        }

        private void OnDefensiveThrowCompleted(
            DefensiveThrowResult result)
        {
            if (!_fairBallPlayActive)
                return;

            if (_tagUpThrowInProgress &&
                result.TargetBase == BaseId.Home)
            {
                _tagUpThrowInProgress = false;

                bool runnerOutAtHome =
                    result.ArrivalTime <=
                    _tagUpRunnerHomeArrival + .08f;

                int nextMask = _prePlayBaseMask;
                int outsAdded = 1; // caught fly

                if (runnerOutAtHome)
                {
                    outsAdded++;
                    SetStatus("홈 송구 아웃! 뜬공 + 태그업 병살");
                }
                else
                {
                    nextMask =
                        TagUpPlayPlanner.MaskAfterThirdRunnerScores(
                            nextMask);

                    // Sacrifice fly is one out plus a run in one atomic
                    // domain transition, preventing count/base double-publish.
                    _match.ApplySacrificeFly(
                        nextMask,
                        1);

                    _customMultiRunnerResolved = true;
                    SetStatus("세이프! 희생플라이 득점");
                    _ballFlight.ResolveAirOut();
                    return;
                }

                _customMultiRunnerResolved = true;
                _match.ApplyResolvedOut(
                    nextMask,
                    outsAdded);

                _ballFlight.ResolveAirOut();
                return;
            }

            if (_leadForceSequence &&
                result.TargetBase == _leadForceBase)
            {
                float forcedRunnerArrival =
                    _ballInPlayStartedAt +
                    27.43f / 7.0f;

                _leadForceOut =
                    result.ArrivalTime <=
                    forcedRunnerArrival + .08f;

                SetStatus(
                    _leadForceOut
                        ? $"{BaseName(_leadForceBase)} 포스 아웃! 1루로 릴레이"
                        : $"{BaseName(_leadForceBase)} 세이프! 1루로 릴레이");

                FrameRelayPlay(
                    _leadForceBase,
                    BaseId.First);

                _fielding.RelayThrow(
                    _leadForceBase,
                    BaseId.First);

                return;
            }

            bool forceAtTarget =
                result.TargetBase == BaseId.First;

            ActiveRunner?.ResolveThrow(
                result.TargetBase,
                result.ArrivalTime,
                forceAtTarget);
        }

        private void OnRundownRelayRequested(
            BaseId fromBase,
            BaseId safeBase)
        {
            if (!_fairBallPlayActive)
                return;

            SetStatus(
                $"런다운! {BaseName(fromBase)}에서 {BaseName(safeBase)}로 역송구");

            FrameRelayPlay(
                fromBase,
                safeBase);

            _fielding.RelayThrow(
                fromBase,
                safeBase);
        }

        private IEnumerator ResolveTagUpAfterCatch(
            FielderAgent fielder,
            Vector3 catchPosition)
        {
            SetStatus("뜬공 캐치! 3루 주자가 태그업 준비");

            // Runner must retouch third after the catch before advancing.
            yield return new WaitForSeconds(.24f);

            float homeDistance = 27.43f;
            float runnerSpeed = 7.0f;
            _tagUpRunnerHomeArrival =
                Time.time +
                homeDistance / runnerSpeed;

            _tagUpThrowInProgress = true;

            SetStatus(
                "태그업! 외야 송구 · 거리가 멀면 중계 플레이");

            _baseOccupancy?.PreviewAdvance(
                0b100,
                1);

            FrameThrowPlay(
                fielder,
                BaseId.Home);

            _fielding.ThrowSmart(
                fielder,
                BaseId.Home);
        }

        private void FrameThrowPlay(
            FielderAgent thrower,
            BaseId targetBase)
        {
            FielderAgent receiver =
                _fielding.GetCoveringFielder(
                    targetBase);

            _camera.FrameThrow(
                thrower != null
                    ? thrower.transform
                    : null,
                receiver != null
                    ? receiver.transform
                    : null,
                _fielding.GetBaseWorldPosition(
                    targetBase));
        }

        private void FrameRelayPlay(
            BaseId fromBase,
            BaseId targetBase)
        {
            FielderAgent receiver =
                _fielding.GetCoveringFielder(
                    targetBase);

            _camera.FrameThrow(
                _fielding.GetBaseWorldPosition(
                    fromBase),
                receiver != null
                    ? receiver.transform
                    : null,
                _fielding.GetBaseWorldPosition(
                    targetBase));
        }

        private float HorizontalDistanceFromHome(
            Vector3 worldPosition)
        {
            Vector3 home =
                _pitcher != null &&
                _pitcher.StrikeZoneCenter != null
                    ? _pitcher.StrikeZoneCenter.position
                    : Vector3.zero;

            Vector3 delta =
                worldPosition - home;

            delta.y = 0f;
            return delta.magnitude;
        }

        private IEnumerator ResolveCaughtFlyAfterPresentation()
        {
            SetStatus("뜬공 캐치! 아웃");

            // Keep the caught ball/fielder visible briefly so the play does not
            // look like it advanced while the ball was still flying.
            yield return new WaitForSeconds(.34f);

            ActiveRunner?.ResolveAirOut();
            _ballFlight.ResolveAirOut();
        }

        private void OnRunnerPlayResolved(
            RunnerPlayResult result)
        {
            if (!_fairBallPlayActive)
                return;

            _battingFeedback?.ShowSafeOut(
                result.BatterOut,
                BaseName(
                    result.BatterOut
                        ? result.ThrowTarget
                        : result.SafeBase),
                result.OutMechanic);

            if (_leadForceSequence)
            {
                int outsAdded =
                    (_leadForceOut ? 1 : 0) +
                    (result.BatterOut ? 1 : 0);

                int nextMask =
                    MultiRunnerPlayPlanner.BaseMaskAfterLeadForceOut(
                        _prePlayBaseMask,
                        _leadForceBase,
                        !result.BatterOut);

                if (!_leadForceOut)
                {
                    // Lead runner beat the force throw, so preserve the occupied
                    // lead base and advance the trailing forced runner.
                    nextMask = MultiRunnerPlayPlanner.ResolveHit(
                        _prePlayBaseMask,
                        1).BaseMask;

                    if (result.BatterOut)
                        nextMask &= ~0b001;
                }

                _customMultiRunnerResolved = true;

                if (outsAdded > 0)
                {
                    _match.ApplyResolvedOut(
                        nextMask,
                        outsAdded);
                }
                else
                {
                    _match.ApplyResolvedHit(
                        nextMask,
                        0);
                }

                SetStatus(
                    outsAdded >= 2
                        ? "병살 플레이!"
                        : outsAdded == 1
                            ? "포스 아웃! 주자는 진루"
                            : "모두 세이프!");

                _ballFlight.ResolveDefensivePlay(
                    result.BatterOut,
                    result.SafeBase);

                return;
            }

            if (result.BatterOut)
            {
                SetStatus(
                    result.OutMechanic switch
                    {
                        OutMechanic.Force =>
                            $"{BaseName(result.ThrowTarget)} 포스 아웃!",
                        OutMechanic.Tag =>
                            $"{BaseName(result.ThrowTarget)} 태그 아웃!",
                        OutMechanic.Rundown =>
                            "런다운 태그 아웃!",
                        _ =>
                            $"{BaseName(result.ThrowTarget)} 아웃!"
                    });
            }
            else
            {
                if (_prePlayBaseMask != 0)
                {
                    RunnerCoordinator runner =
                        ActiveRunner;

                    if (runner != null)
                    {
                        ExistingRunnerDecision existingDecision =
                            ExistingRunnerDecisionPlanner.EvaluateSafeHit(
                                _prePlayBaseMask,
                                result.SafeBase,
                                _lastFieldingPosition,
                                runner.RunnerSpeed,
                                _fielding.ThrowSpeed,
                                runner.HomePosition,
                                runner.FirstBasePosition,
                                runner.SecondBasePosition,
                                runner.ThirdBasePosition,
                                Mathf.Max(
                                    0f,
                                    Time.time -
                                    _ballInPlayStartedAt));

                        _match.ApplyResolvedHit(
                            existingDecision.BaseMask,
                            existingDecision.Runs);

                        _customMultiRunnerResolved = true;

                        SetStatus(
                            existingDecision.Runs > 0
                                ? $"{HitName(result.SafeBase)} · 선행주자 {existingDecision.Runs}득점"
                                : $"{HitName(result.SafeBase)} · 주자 상황 판단 완료");
                    }
                }
                else
                {
                    SetStatus(
                        HitName(result.SafeBase));
                }
            }

            _ballFlight.ResolveDefensivePlay(
                result.BatterOut,
                result.SafeBase);
        }

        private void OnBattedBallResolved(
            BattedBallResult result)
        {
            _fielding.EndPlay();

            _camera?.PlayResultImpact(
                result.Outcome);

            _battingFeedback?.ShowPlayResult(
                OutcomeHeadline(
                    result.Outcome),
                ResultDetail(result));

            _advanceBatterAfterPlay =
                result.Outcome != BattedBallOutcome.Foul;

            if (!_customMultiRunnerResolved)
                _resolver.ResolveBattedBall(result);

            _customMultiRunnerResolved = false;

            // The RULE result is already final. Only the transition to the
            // next Ready state waits so the player can actually read it.
            SetActionButtonVisible(false);
            SetReadyHelpVisible(false);
            SetDemoOutButtonVisible(false);

            if (_resultTransitionRoutine != null)
            {
                StopCoroutine(
                    _resultTransitionRoutine);
            }

            _resultTransitionRoutine =
                StartCoroutine(
                    EndPitchAfterResultConfirmation());
        }

        private IEnumerator EndPitchAfterResultConfirmation()
        {
            yield return new WaitForSecondsRealtime(
                ResultConfirmSeconds);

            _resultTransitionRoutine = null;
            EndPitchState();
        }

        private void EndPitchState()
        {
            RestoreNormalTempo();

            _pitchInProgress = false;
            _pitchReleased = false;
            _fairBallPlayActive = false;
            _leadForceSequence = false;
            _leadForceOut = false;
            _tagUpThrowInProgress = false;

            _playerBatter.EndPitch();
            _opponentBatter.EndPitch();

            _fielding.EndPlay();
            _playerRunner.ResetForNextPlay();
            _opponentRunner.ResetForNextPlay();

            // MatchModel is authoritative. Cancel any preview animation and
            // snap static base runners to the resolved occupancy before Ready.
            _baseOccupancy?.SetMask(
                _match != null
                    ? _match.BaseMask
                    : 0);

            if (_advanceBatterAfterPlay)
            {
                if (_turn == TurnMode.Offense)
                    _playerLineup?.Advance();
                else
                    _opponentLineup?.Advance();

                _advanceBatterAfterPlay = false;
            }

            if (TryFinishSelectedGame())
                return;

            SyncTurnToHalfInning(
                forceVisualRefresh: false);

            // A new Ready state is a dead-ball reset. Do not visually make
            // defenders jog back from the previous foul/fielding position.
            FielderAgent[] readyDefense =
                _turn == TurnMode.Offense
                    ? _opponentFielders
                    : _playerFielders;

            _fielding.SetFielders(
                readyDefense);
            _fielding.ResetFormationImmediate();

            _defensePitchArmed = false;

            if (_turn == TurnMode.Offense)
            {
                _camera.SetOffenseView();
                _offenseOverlay?.SetActive(false);
                _defenseOverlay?.SetActive(false);
            }
            else
            {
                _camera.SetDefenseView();
                _offenseOverlay?.SetActive(false);
                _defenseOverlay?.SetActive(true);
            }

            RefreshActionButtonForIdle();
            SetStatus(
                _turn == TurnMode.Offense
                    ? "화면을 터치하면 상대 투수가 투구합니다"
                    : "화면을 터치한 후 코스를 정하고 투구하세요");
            SetReadyHelpVisible(true);
            RefreshDemoOutButton();
        }

        private bool TryFinishSelectedGame()
        {
            int selectedInnings =
                GameSessionSettings.SelectedInnings;

            // The selected game length ends after the bottom half has completed
            // and MatchModel advances to the next inning's top half.
            if (_match == null ||
                _match.Inning <= selectedInnings ||
                !_match.IsTop)
                return false;

            _gameFinished = true;
            _pitchInProgress = false;
            _defensePitchArmed = false;

            SetReadyHelpVisible(false);
            SetActionButtonVisible(false);
            SetDemoOutButtonVisible(false);
            _offenseOverlay?.SetActive(false);
            _defenseOverlay?.SetActive(false);

            GameSessionResult.Set(
                _match.AwayScore,
                _match.HomeScore);

            SceneManager.LoadScene("ResultScene");
            return true;
        }

        private void SyncTurnToHalfInning(
            bool forceVisualRefresh)
        {
            TurnMode desired =
                _match.IsTop
                    ? TurnMode.Offense
                    : TurnMode.Defense;

            bool changed = desired != _turn;
            _turn = desired;

            if (changed || forceVisualRefresh)
            {
                ApplyTurnVisuals();

                if (changed)
                {
                    SetStatus(
                        _turn == TurnMode.Offense
                            ? "공수 교대! 이제 공격입니다"
                            : "3아웃! 공수 교대, 이제 투수입니다");
                }
            }
        }

        private void ApplyTurnVisuals()
        {
            bool offense =
                _turn == TurnMode.Offense;

            _baseOccupancy?.SetOffenseTeam(
                offense);

            _playerBatterVisual?.SetActive(offense);
            _opponentBatterVisual?.SetActive(!offense);
            _opponentPitcherVisual?.SetActive(offense);
            _playerPitcherVisual?.SetActive(!offense);

            _opponentCatcherVisual?.SetActive(offense);
            _playerCatcherVisual?.SetActive(!offense);

            // From the player's batting camera the catcher sits directly in the
            // pitch sightline. Keep its gameplay agent active but hide its
            // renderers. In defense view the player's catcher remains visible.
            _opponentCatcherVisibility?.SetVisible(false);
            _playerCatcherVisibility?.SetVisible(!offense);

            SetFieldersActive(
                _opponentFielders,
                offense);

            SetFieldersActive(
                _playerFielders,
                !offense);

            _fielding.SetFielders(
                offense
                    ? _opponentFielders
                    : _playerFielders);

            _offenseOverlay?.SetActive(false);
            _defenseOverlay?.SetActive(!offense);

            if (offense)
                _camera.SetOffenseView();
            else
                _camera.SetDefenseView();

            UpdateTurnLabel();

            _defensePitchArmed = false;
            UpdateControlLayout();

            if (!_pitchInProgress && _readyRoutine == null)
            {
                RefreshActionButtonForIdle();

                SetStatus(
                    offense
                        ? "화면을 터치하면 상대 투수가 투구합니다"
                        : "화면을 터치한 후 코스를 정하고 투구하세요");

                SetReadyHelpVisible(true);
            }
        }

        private static void SetFieldersActive(
            FielderAgent[] fielders,
            bool active)
        {
            if (fielders == null)
                return;

            for (int i = 0; i < fielders.Length; i++)
                if (fielders[i] != null)
                    fielders[i].gameObject.SetActive(active);
        }

        private static string OutcomeHeadline(
            BattedBallOutcome outcome)
        {
            return outcome switch
            {
                BattedBallOutcome.HomeRun => "홈런!",
                BattedBallOutcome.Triple => "3루타!",
                BattedBallOutcome.Double => "2루타!",
                BattedBallOutcome.Single => "안타!",
                BattedBallOutcome.FlyOut => "뜬공 아웃",
                BattedBallOutcome.GroundOut => "땅볼 아웃",
                BattedBallOutcome.Foul => "파울",
                _ => outcome.ToString()
            };
        }

        private static string ResultDetail(
            BattedBallResult result)
        {
            return result.Outcome switch
            {
                BattedBallOutcome.HomeRun =>
                    $"비거리 {result.Distance:0.0} m",
                BattedBallOutcome.Triple =>
                    $"비거리 {result.Distance:0.0} m",
                BattedBallOutcome.Double =>
                    $"비거리 {result.Distance:0.0} m",
                BattedBallOutcome.Single =>
                    $"타구 거리 {result.Distance:0.0} m",
                _ =>
                    $"타구 거리 {result.Distance:0.0} m"
            };
        }

        private static string HitName(
            BaseId safeBase)
        {
            return safeBase switch
            {
                BaseId.Third => "3루타!",
                BaseId.Second => "2루타!",
                _ => "안타!"
            };
        }

        private static string RunningDecisionMessage(
            BaseId previous,
            BaseRunningDecision decision)
        {
            if ((int)decision.Destination >
                (int)previous)
            {
                return
                    $"수비 송구가 늦습니다 · {BaseName(decision.Destination)}까지 추가 진루!";
            }

            if ((int)decision.Destination <
                (int)previous)
            {
                return
                    $"{BaseName(decision.Destination)}에서 멈춤 · 무리한 추가 진루 포기";
            }

            return
                $"{BaseName(decision.Destination)} 진루 유지";
        }

        private static string BaseName(
            BaseId baseId)
        {
            return baseId switch
            {
                BaseId.Home => "홈",
                BaseId.Third => "3루",
                BaseId.Second => "2루",
                _ => "1루"
            };
        }

        private void SetStatus(string value)
        {
            if (_statusText != null)
                _statusText.text = value;
        }

        private void OnScoreChanged(
            int home,
            int away,
            int inning)
        {
            if (_scoreText != null)
            {
                _scoreText.text =
                    $"Blue      {away}\nRed      {home}";
            }
        }

        private void OnCountChanged(
            int balls,
            int strikes,
            int outs)
        {
            if (_countText != null)
            {
                _countText.text =
                    $"B {balls}    S {strikes}    O {outs}";
            }
        }

        private void OnInningChanged(
            int inning,
            bool top)
        {
            if (_inningText != null)
            {
                _inningText.text =
                    $"{inning}회 {(top ? "초" : "말")}";
            }
        }

        private void OnBasesChanged(int mask)
        {
            if (_baseDiamondHud != null)
            {
                _baseDiamondHud.SetMask(mask);
            }
            else if (_basesText != null)
            {
                // Fallback for older scenes only. No escaped newline text.
                string first =
                    (mask & 1) != 0 ? "◆" : "◇";
                string second =
                    (mask & 2) != 0 ? "◆" : "◇";
                string third =
                    (mask & 4) != 0 ? "◆" : "◇";

                _basesText.text =
                    $"{third} {second} {first}";
            }

            _baseOccupancy?.SetMask(mask);
        }

        private void OnMessageChanged(
            string message)
        {
            if (_resultText == null)
                return;

            if (_messageRoutine != null)
                StopCoroutine(_messageRoutine);

            _resultText.gameObject.SetActive(true);
            _resultText.text = message;

            float duration =
                IsUmpireCall(message)
                    ? 1f
                    : 1.4f;

            _messageRoutine =
                StartCoroutine(
                    HideResultMessageAfter(
                        duration));
        }

        private IEnumerator HideResultMessageAfter(
            float seconds)
        {
            yield return new WaitForSeconds(seconds);

            if (_resultText != null)
            {
                _resultText.text = string.Empty;
                _resultText.gameObject.SetActive(false);
            }

            _messageRoutine = null;
        }

        private static bool IsUmpireCall(
            string message)
        {
            return
                message == GameTextKo.CalledStrike ||
                message == GameTextKo.StrikeOut ||
                message == GameTextKo.Ball ||
                message == GameTextKo.FoulBall ||
                message == GameTextKo.SwingMiss;
        }

        private void OnPlayerBatterChanged(
            bool leftHanded,
            int order)
        {
            _playerBatter?.SetHandedness(
                leftHanded);

            if (_turn == TurnMode.Offense)
            {
                UpdateControlLayout();
                UpdateTurnLabel();
            }
        }

        private void OnOpponentBatterChanged(
            bool leftHanded,
            int order)
        {
            _opponentBatter?.SetHandedness(
                leftHanded);

            if (_turn == TurnMode.Defense)
            {
                UpdateControlLayout();
                UpdateTurnLabel();
            }
        }

        private void UpdateTurnLabel()
        {
            if (_turnText == null)
                return;

            BattingLineupController lineup =
                _turn == TurnMode.Offense
                    ? _playerLineup
                    : _opponentLineup;

            if (lineup == null)
            {
                _turnText.text =
                    _turn == TurnMode.Offense
                        ? "공격"
                        : "수비";
                return;
            }

            string handedness =
                lineup.CurrentIsLeftHanded
                    ? "좌타"
                    : "우타";

            _turnText.text =
                _turn == TurnMode.Offense
                    ? $"공격 · {lineup.CurrentOrder}번 {handedness}"
                    : $"수비 · 상대 {lineup.CurrentOrder}번 {handedness}";
        }

        private void UpdateControlLayout()
        {
            // Controls must not jump when batter handedness, aspect ratio, or
            // resolution changes. They are anchored inside ControlsSafeArea.
            if (_readyButtonRect != null)
            {
                _readyButtonRect.anchorMin =
                    Vector2.zero;
                _readyButtonRect.anchorMax =
                    Vector2.one;
                _readyButtonRect.offsetMin =
                    Vector2.zero;
                _readyButtonRect.offsetMax =
                    Vector2.zero;
            }

            if (_actionButtonRect != null)
            {
                _actionButtonRect.anchorMin =
                    new Vector2(1f, 0f);
                _actionButtonRect.anchorMax =
                    new Vector2(1f, 0f);
                _actionButtonRect.anchoredPosition =
                    new Vector2(-180f, 92f);
            }

            if (_demoOutButtonRect != null)
            {
                _demoOutButtonRect.anchorMin =
                    new Vector2(0f, 0f);
                _demoOutButtonRect.anchorMax =
                    new Vector2(0f, 0f);
                _demoOutButtonRect.anchoredPosition =
                    new Vector2(180f, 92f);
            }
        }
    }
}
