using UnityEngine;

namespace PortfolioBaseball.Infrastructure
{
    /// <summary>
    /// Lightweight fallback scaler for devices where no thermal-provider integration
    /// is configured. It reacts to sustained frame-time pressure, not single spikes.
    /// </summary>
    public sealed class FrameBudgetMonitor : MonoBehaviour
    {
        [SerializeField] private MobileQualityController quality;
        [SerializeField, Min(10)] private int sampleFrames = 120;
        [SerializeField, Range(15f, 60f)] private float downgradeBelowFps = 27f;
        [SerializeField, Range(20f, 90f)] private float upgradeAboveFps = 55f;
        [SerializeField, Min(1f)] private float decisionCooldown = 8f;

        private float _accumulated;
        private int _frames;
        private float _nextDecisionTime;

        private void Update()
        {
            _accumulated += Time.unscaledDeltaTime;
            _frames++;

            if (_frames < sampleFrames)
                return;

            float fps = _frames / Mathf.Max(.0001f, _accumulated);
            _accumulated = 0f;
            _frames = 0;

            if (Time.unscaledTime < _nextDecisionTime)
                return;

            if (fps < downgradeBelowFps)
            {
                quality.StepDown();
                _nextDecisionTime = Time.unscaledTime + decisionCooldown;
            }
            else if (fps > upgradeAboveFps)
            {
                quality.StepUp();
                _nextDecisionTime = Time.unscaledTime + decisionCooldown;
            }
        }
    }
}
