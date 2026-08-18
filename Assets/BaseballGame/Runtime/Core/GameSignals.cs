using System;

namespace PortfolioBaseball.Core
{
    /// <summary>
    /// Instance-scoped application event hub.
    /// Avoids static event lifetime issues and keeps tests isolated.
    /// </summary>
    public sealed class GameSignals
    {
        public event Action<int, int, int> ScoreChanged;
        public event Action<int, int, int> CountChanged;
        public event Action<int, bool> InningChanged;
        public event Action<int> BasesChanged;
        public event Action<string> MessageChanged;

        public void RaiseScore(int home, int away, int inning) =>
            ScoreChanged?.Invoke(home, away, inning);

        public void RaiseCount(int balls, int strikes, int outs) =>
            CountChanged?.Invoke(balls, strikes, outs);

        public void RaiseInning(int inning, bool top) =>
            InningChanged?.Invoke(inning, top);

        public void RaiseBases(int mask) =>
            BasesChanged?.Invoke(mask);

        public void RaiseMessage(string message) =>
            MessageChanged?.Invoke(message);
    }
}
