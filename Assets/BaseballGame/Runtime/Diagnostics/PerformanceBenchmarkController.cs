using UnityEngine;

namespace PortfolioBaseball.Diagnostics
{
    /// <summary>
    /// Device-side benchmark recorder.
    /// Attach to the Phase 5 demo scene and use the UI buttons or public methods
    /// to start/stop a reproducible scenario capture.
    /// </summary>
    public sealed class PerformanceBenchmarkController : MonoBehaviour
    {
        [SerializeField] private string scenario = "GameplayLoop";
        [SerializeField, Min(.1f)] private float sampleInterval = .5f;
        [SerializeField, Min(5f)] private float autoStopSeconds = 60f;
        [SerializeField] private bool startOnAwake;

        private readonly RuntimePerformanceRecorder _recorder = new();
        private readonly PerformanceCsvLogger _csv = new();

        private float _elapsed;
        private float _sampleTimer;
        private bool _recording;

        public bool IsRecording => _recording;
        public string LastCsvPath => _csv.FilePath;

        private void Start()
        {
            if (startOnAwake)
                StartBenchmark();
        }

        private void Update()
        {
            if (!_recording)
                return;

            float dt = Time.unscaledDeltaTime;
            _elapsed += dt;
            _sampleTimer += dt;
            _recorder.Tick(dt);

            if (_sampleTimer >= sampleInterval)
            {
                _sampleTimer = 0f;
                PerformanceSnapshot snapshot = _recorder.Capture();
                _csv.Write(_elapsed, scenario, in snapshot);
            }

            if (_elapsed >= autoStopSeconds)
                StopBenchmark();
        }

        public void StartBenchmark()
        {
            if (_recording)
                return;

            _elapsed = 0f;
            _sampleTimer = 0f;

            _recorder.Start();
            _csv.Begin(scenario);
            _recording = true;

            Debug.Log(
                $"Performance benchmark started: {scenario}\n" +
                $"CSV: {_csv.FilePath}");
        }

        public void StopBenchmark()
        {
            if (!_recording)
                return;

            _recording = false;
            _recorder.Dispose();
            _csv.Flush();
            _csv.Dispose();

            Debug.Log(
                $"Performance benchmark finished.\nCSV: {_csv.FilePath}");
        }

        private void OnDestroy()
        {
            if (_recording)
                StopBenchmark();

            _recorder.Dispose();
            _csv.Dispose();
        }
    }
}
