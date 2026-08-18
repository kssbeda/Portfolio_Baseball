namespace PortfolioBaseball.Diagnostics
{
    public readonly struct PerformanceSnapshot
    {
        public readonly double MainThreadMs;
        public readonly long GcAllocatedBytes;
        public readonly long TotalUsedMemoryBytes;
        public readonly long DrawCalls;
        public readonly long SetPassCalls;
        public readonly float AverageFps;

        public PerformanceSnapshot(
            double mainThreadMs,
            long gcAllocatedBytes,
            long totalUsedMemoryBytes,
            long drawCalls,
            long setPassCalls,
            float averageFps)
        {
            MainThreadMs = mainThreadMs;
            GcAllocatedBytes = gcAllocatedBytes;
            TotalUsedMemoryBytes = totalUsedMemoryBytes;
            DrawCalls = drawCalls;
            SetPassCalls = setPassCalls;
            AverageFps = averageFps;
        }
    }
}
