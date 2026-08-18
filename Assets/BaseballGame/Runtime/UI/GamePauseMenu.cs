using UnityEngine;
using UnityEngine.UI;

namespace PortfolioBaseball.Gameplay
{
    public sealed class GamePauseMenu : MonoBehaviour
    {
        private Button _pauseButton;
        private GameObject _pausePanel;
        private bool _paused;
        private float _resumeTimeScale = 1f;

        public void Configure(
            Button pauseButton,
            GameObject pausePanel,
            Button mainButton,
            Button closeButton)
        {
            _pauseButton = pauseButton;
            _pausePanel = pausePanel;

            if (_pausePanel != null)
                _pausePanel.SetActive(false);

            _pauseButton?.onClick.AddListener(Open);
            mainButton?.onClick.AddListener(ReturnToMain);
            closeButton?.onClick.AddListener(Close);

            SetAvailable(false);
        }

        public void SetAvailable(bool available)
        {
            if (_pauseButton != null)
                _pauseButton.gameObject.SetActive(
                    available && !_paused);
        }

        private void Open()
        {
            if (_paused)
                return;

            _paused = true;
            _resumeTimeScale =
                Mathf.Max(
                    .01f,
                    Time.timeScale);
            Time.timeScale = 0f;

            if (_pauseButton != null)
                _pauseButton.gameObject.SetActive(false);

            if (_pausePanel != null)
                _pausePanel.SetActive(true);
        }

        private void Close()
        {
            if (!_paused)
                return;

            _paused = false;
            Time.timeScale =
                Mathf.Max(
                    .01f,
                    _resumeTimeScale);

            if (_pausePanel != null)
                _pausePanel.SetActive(false);

            if (_pauseButton != null)
                _pauseButton.gameObject.SetActive(true);
        }

        private void ReturnToMain()
        {
            _paused = false;
            Time.timeScale = 1f;
            AppFlowBootstrap.ReturnToMainMenu();
        }

        private void OnDestroy()
        {
            if (_paused)
                Time.timeScale = 1f;
        }
    }
}
