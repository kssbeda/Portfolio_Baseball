using PortfolioBaseball.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PortfolioBaseball.Gameplay
{
    public sealed class HUDPresenter : MonoBehaviour
    {
        [SerializeField] private Text scoreText;
        [SerializeField] private Text countText;
        [SerializeField] private Text inningText;
        [SerializeField] private Text basesText;
        [SerializeField] private Text messageText;
        [SerializeField] private Text turnText;
        [SerializeField] private Text statusText;

        private GameSignals _signals;

        public void Bind(GameSignals signals)
        {
            Unbind();
            _signals = signals;

            _signals.ScoreChanged += OnScoreChanged;
            _signals.CountChanged += OnCountChanged;
            _signals.InningChanged += OnInningChanged;
            _signals.BasesChanged += OnBasesChanged;
            _signals.MessageChanged += OnMessageChanged;

            OnScoreChanged(0, 0, 1);
            OnCountChanged(0, 0, 0);
            OnInningChanged(1, true);
            OnBasesChanged(0);
            OnMessageChanged("화면을 터치해 시작하세요");
        }

        public void Unbind()
        {
            if (_signals == null)
                return;

            _signals.ScoreChanged -= OnScoreChanged;
            _signals.CountChanged -= OnCountChanged;
            _signals.InningChanged -= OnInningChanged;
            _signals.BasesChanged -= OnBasesChanged;
            _signals.MessageChanged -= OnMessageChanged;
            _signals = null;
        }

        public void SetTurnText(string value)
        {
            if (turnText != null)
                turnText.text = $"현재: {value}";
        }

        public void SetStatusText(string value)
        {
            if (statusText != null)
                statusText.text = value;
        }

        private void OnScoreChanged(int home, int away, int inning)
        {
            if (scoreText != null)
                scoreText.text = $"원정 {away}  :  {home} 홈";
        }

        private void OnCountChanged(int balls, int strikes, int outs)
        {
            if (countText != null)
                countText.text = $"볼 {balls}   스트라이크 {strikes}   아웃 {outs}";
        }

        private void OnInningChanged(int inning, bool top)
        {
            if (inningText != null)
                inningText.text = $"{inning}회 {(top ? GameTextKo.Top : GameTextKo.Bottom)}";
        }

        private void OnBasesChanged(int mask)
        {
            if (basesText == null)
                return;

            int first = (mask & 0b001) != 0 ? 1 : 0;
            int second = (mask & 0b010) != 0 ? 1 : 0;
            int third = (mask & 0b100) != 0 ? 1 : 0;
            basesText.text = $"3루[{third}]  2루[{second}]  1루[{first}]";
        }

        private void OnMessageChanged(string message)
        {
            if (messageText != null)
                messageText.text = message;
        }
    }
}
