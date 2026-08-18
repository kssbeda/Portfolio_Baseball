using UnityEngine;

namespace PortfolioBaseball.Infrastructure
{
    public enum MobileQualityTier
    {
        Low,
        Medium,
        High
    }

    /// <summary>
    /// Runtime quality scaler designed for mobile portfolio testing.
    /// It avoids package-specific dependencies so it works with Unity 6.3 LTS's
    /// built-in Adaptive Performance feature set.
    /// </summary>
    public sealed class MobileQualityController : MonoBehaviour
    {
        [SerializeField] private MobileQualityTier initialTier = MobileQualityTier.High;
        [SerializeField, Range(.5f, 1f)] private float lowRenderScale = .7f;
        [SerializeField, Range(.5f, 1f)] private float mediumRenderScale = .85f;

        public MobileQualityTier CurrentTier { get; private set; }

        private void Awake() => Apply(initialTier);

        public void Apply(MobileQualityTier tier)
        {
            CurrentTier = tier;

            switch (tier)
            {
                case MobileQualityTier.Low:
                    QualitySettings.vSyncCount = 0;
                    Application.targetFrameRate = 30;
                    ScalableBufferManager.ResizeBuffers(lowRenderScale, lowRenderScale);
                    QualitySettings.shadowDistance = 25f;
                    break;

                case MobileQualityTier.Medium:
                    QualitySettings.vSyncCount = 0;
                    Application.targetFrameRate = 45;
                    ScalableBufferManager.ResizeBuffers(mediumRenderScale, mediumRenderScale);
                    QualitySettings.shadowDistance = 45f;
                    break;

                default:
                    QualitySettings.vSyncCount = 0;
                    Application.targetFrameRate = 60;
                    ScalableBufferManager.ResizeBuffers(1f, 1f);
                    QualitySettings.shadowDistance = 70f;
                    break;
            }
        }

        public void StepDown()
        {
            if (CurrentTier == MobileQualityTier.High)
                Apply(MobileQualityTier.Medium);
            else if (CurrentTier == MobileQualityTier.Medium)
                Apply(MobileQualityTier.Low);
        }

        public void StepUp()
        {
            if (CurrentTier == MobileQualityTier.Low)
                Apply(MobileQualityTier.Medium);
            else if (CurrentTier == MobileQualityTier.Medium)
                Apply(MobileQualityTier.High);
        }
    }
}
