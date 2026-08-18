using System;
using Unity.Profiling;
using UnityEngine;

namespace PortfolioBaseball.Diagnostics
{
    /// <summary>
    /// Lightweight runtime telemetry using Unity ProfilerRecorder.
    /// Marker availability can differ by platform/player configuration, so each
    /// recorder is treated as optional and invalid recorders report zero.
    /// </summary>
    public sealed class RuntimePerformanceRecorder : IDisposable
    {
        private ProfilerRecorder _mainThread;
        private ProfilerRecorder _gcAlloc;
        private ProfilerRecorder _usedMemory;
        private ProfilerRecorder _drawCalls;
        private ProfilerRecorder _setPassCalls;

        private float _fpsElapsed;
        private int _fpsFrames;
        private float _lastAverageFps;

        public bool IsRunning { get; private set; }

        public void Start()
        {
            DisposeRecorders();

            _mainThread = StartOptional(
                ProfilerCategory.Internal,
                "Main Thread",
                15);

            _gcAlloc = StartOptional(
                ProfilerCategory.Memory,
                "GC Allocated In Frame",
                15);

            _usedMemory = StartOptional(
                ProfilerCategory.Memory,
                "Total Used Memory",
                15);

            _drawCalls = StartOptional(
                ProfilerCategory.Render,
                "Draw Calls Count",
                15);

            _setPassCalls = StartOptional(
                ProfilerCategory.Render,
                "SetPass Calls Count",
                15);

            _fpsElapsed = 0f;
            _fpsFrames = 0;
            _lastAverageFps = 0f;
            IsRunning = true;
        }

        public void Tick(float unscaledDeltaTime)
        {
            if (!IsRunning)
                return;

            _fpsElapsed += unscaledDeltaTime;
            _fpsFrames++;

            if (_fpsElapsed >= 1f)
            {
                _lastAverageFps = _fpsFrames / Mathf.Max(.0001f, _fpsElapsed);
                _fpsElapsed = 0f;
                _fpsFrames = 0;
            }
        }

        public PerformanceSnapshot Capture()
        {
            return new PerformanceSnapshot(
                ToMilliseconds(_mainThread),
                LastValue(_gcAlloc),
                LastValue(_usedMemory),
                LastValue(_drawCalls),
                LastValue(_setPassCalls),
                _lastAverageFps);
        }

        public void Dispose()
        {
            IsRunning = false;
            DisposeRecorders();
        }

        private static ProfilerRecorder StartOptional(
            ProfilerCategory category,
            string marker,
            int capacity)
        {
            try
            {
                return ProfilerRecorder.StartNew(category, marker, capacity);
            }
            catch
            {
                return default;
            }
        }

        private static long LastValue(ProfilerRecorder recorder) =>
            recorder.IsRunning ? recorder.LastValue : 0L;

        private static double ToMilliseconds(ProfilerRecorder recorder)
        {
            if (!recorder.IsRunning)
                return 0d;

            // Time markers are reported in nanoseconds.
            return recorder.LastValue * 1e-6d;
        }

        private void DisposeRecorders()
        {
            DisposeIfValid(ref _mainThread);
            DisposeIfValid(ref _gcAlloc);
            DisposeIfValid(ref _usedMemory);
            DisposeIfValid(ref _drawCalls);
            DisposeIfValid(ref _setPassCalls);
        }

        private static void DisposeIfValid(ref ProfilerRecorder recorder)
        {
            if (recorder.IsRunning)
                recorder.Dispose();

            recorder = default;
        }
    }
}
