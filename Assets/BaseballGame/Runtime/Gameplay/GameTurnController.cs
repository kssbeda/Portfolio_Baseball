using PortfolioBaseball.Core;
using PortfolioBaseball.Data;
using PortfolioBaseball.Presentation;
using System.Collections;
using UnityEngine;

namespace PortfolioBaseball.Gameplay
{
    public enum PlayerTurn
    {
        Offense,
        Defense
    }

    /// <summary>
    /// Owns the high-level player turn.
    /// Offense: Ready -> opponent pitcher throws -> player may swing.
    /// Defense: Ready -> player pitch is thrown -> swing is disabled.
    /// </summary>
    public sealed class GameTurnController : MonoBehaviour
    {
        [SerializeField] private PitchController pitcher;
        [SerializeField] private BattingController batter;
        [SerializeField] private BattedBallFlightController ballFlight;
        [SerializeField] private PitchDefinition defaultPitch;
        [SerializeField] private HUDPresenter hud;
        [SerializeField] private OpponentBatterVisual opponentBatter;
        [SerializeField] private PlayerBatterVisual playerBatter;
        [SerializeField] private PitcherMotionController pitcherMotion;
        [SerializeField] private PlayerViewCameraController viewCamera;
        [SerializeField] private GameplayViewOverlay viewOverlay;
        [SerializeField] private PlayerTurn initialTurn = PlayerTurn.Offense;
        [SerializeField] private Vector2 defaultAim = Vector2.zero;

        private PlayerTurn _turn;
        private bool _ready;
        private bool _awaitingResolution;

        public PlayerTurn Turn => _turn;
        public bool CanSwing => _turn == PlayerTurn.Offense && _ready && _awaitingResolution;

        private void Start()
        {
            if (pitcher != null)
                pitcher.PitchCrossedPlate += OnPitchCrossedPlate;

            if (ballFlight != null)
                ballFlight.PlayResolved += OnPlayResolved;

            SetTurn(initialTurn);
        }

        private void OnDestroy()
        {
            if (pitcher != null)
                pitcher.PitchCrossedPlate -= OnPitchCrossedPlate;

            if (ballFlight != null)
                ballFlight.PlayResolved -= OnPlayResolved;
        }

        public void Ready()
        {
            if (_awaitingResolution)
                return;

            _ready = true;

            if (_turn == PlayerTurn.Offense)
            {
                hud?.SetStatusText("공격 준비 완료 - 상대 투수가 던집니다");
                opponentBatter?.SetVisible(false);
                ThrowPitch();
            }
            else
            {
                hud?.SetStatusText("수비 준비 완료 - 투구합니다");
                opponentBatter?.SetVisible(true);
                ThrowPitch();
            }
        }

        public void Swing()
        {
            if (!CanSwing)
                return;

            batter.SwingNow();
        }

        public void SetOffense()
        {
            SetTurn(PlayerTurn.Offense);
        }

        public void SetDefense()
        {
            SetTurn(PlayerTurn.Defense);
        }

        public void ToggleTurn()
        {
            SetTurn(_turn == PlayerTurn.Offense
                ? PlayerTurn.Defense
                : PlayerTurn.Offense);
        }

        private void SetTurn(PlayerTurn turn)
        {
            _turn = turn;
            _ready = false;
            _awaitingResolution = false;

            if (_turn == PlayerTurn.Offense)
            {
                opponentBatter?.SetVisible(false);
                playerBatter?.SetVisible(true);
                viewCamera?.SetOffenseView();
                viewOverlay?.ShowOffense();
                hud?.SetTurnText("공격");
                hud?.SetStatusText("화면을 터치하면 상대 투수가 투구합니다");
            }
            else
            {
                opponentBatter?.SetVisible(true);
                playerBatter?.SetVisible(false);
                viewCamera?.SetDefenseView();
                viewOverlay?.ShowDefense();
                hud?.SetTurnText("수비");
                hud?.SetStatusText("화면을 터치하면 투구 준비를 시작합니다");
            }
        }

        private void ThrowPitch()
        {
            if (pitcher == null || defaultPitch == null)
            {
                Debug.LogError("GameTurnController: pitcher/defaultPitch 참조가 없습니다.", this);
                _awaitingResolution = false;
                return;
            }

            if (pitcher.HasActivePitch || (ballFlight != null && ballFlight.IsActive))
                return;

            _awaitingResolution = true;

            if (pitcherMotion != null)
            {
                pitcherMotion.PlayPitch();
                StartCoroutine(ThrowAfterMotion(pitcherMotion.ReleaseDelay));
            }
            else
            {
                pitcher.Throw(defaultPitch, defaultAim);
            }
        }


        private IEnumerator ThrowAfterMotion(float delay)
        {
            yield return new WaitForSeconds(delay);

            if (pitcher != null && defaultPitch != null)
                pitcher.Throw(defaultPitch, defaultAim);
        }

        public void NotifyPitchResolved()
        {
            _awaitingResolution = false;
            _ready = false;

            hud?.SetStatusText(_turn == PlayerTurn.Offense
                ? "화면을 터치해 다음 타석을 준비하세요"
                : "화면을 터치해 다음 투구를 준비하세요");
        }

        private void OnPitchCrossedPlate(PitchResult result)
        {
            NotifyPitchResolved();

            if (_turn == PlayerTurn.Offense)
                viewCamera?.SetOffenseView();
            else
                viewCamera?.SetDefenseView();
        }

        private void OnPlayResolved(BattedBallResult result)
        {
            NotifyPitchResolved();

            if (_turn == PlayerTurn.Offense)
                viewCamera?.SetOffenseView();
            else
                viewCamera?.SetDefenseView();
        }
    }
}
