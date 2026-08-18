using System;
using System.Globalization;
using System.IO;
using UnityEngine;

namespace PortfolioBaseball.Diagnostics
{
    /// <summary>
    /// Writes benchmark samples to Application.persistentDataPath.
    /// Uses one StreamWriter for the session rather than per-sample file opens.
    /// </summary>
    public sealed class PerformanceCsvLogger : IDisposable
    {
        private StreamWriter _writer;

        public string FilePath { get; private set; }

        public void Begin(string scenarioName)
        {
            Dispose();

            string safeScenario = Sanitize(scenarioName);
            string fileName =
                $"perf_{safeScenario}_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

            FilePath = Path.Combine(Application.persistentDataPath, fileName);
            _writer = new StreamWriter(FilePath, false);
            _writer.WriteLine(
                "time_s,scenario,fps,main_thread_ms,gc_alloc_bytes,total_used_memory_bytes,draw_calls,setpass_calls");
        }

        public void Write(
            float elapsed,
            string scenario,
            in PerformanceSnapshot snapshot)
        {
            if (_writer == null)
                return;

            _writer.Write(elapsed.ToString("F3", CultureInfo.InvariantCulture));
            _writer.Write(',');
            _writer.Write(Sanitize(scenario));
            _writer.Write(',');
            _writer.Write(snapshot.AverageFps.ToString("F2", CultureInfo.InvariantCulture));
            _writer.Write(',');
            _writer.Write(snapshot.MainThreadMs.ToString("F4", CultureInfo.InvariantCulture));
            _writer.Write(',');
            _writer.Write(snapshot.GcAllocatedBytes);
            _writer.Write(',');
            _writer.Write(snapshot.TotalUsedMemoryBytes);
            _writer.Write(',');
            _writer.Write(snapshot.DrawCalls);
            _writer.Write(',');
            _writer.Write(snapshot.SetPassCalls);
            _writer.WriteLine();
        }

        public void Flush() => _writer?.Flush();

        public void Dispose()
        {
            if (_writer == null)
                return;

            _writer.Flush();
            _writer.Dispose();
            _writer = null;
        }

        private static string Sanitize(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return "unnamed";

            return value
                .Replace(',', '_')
                .Replace(' ', '_')
                .Replace('/', '_')
                .Replace('\\', '_');
        }
    }
}
