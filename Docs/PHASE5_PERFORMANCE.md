# Phase 5 — Measured Performance Portfolio

## Goal

Phase 5 does not invent optimization claims. It creates a repeatable way to collect,
compare, and present performance evidence from the actual Android player.

## Runtime counters

`RuntimePerformanceRecorder` uses Unity `ProfilerRecorder` counters when available:

- Main Thread time
- GC Allocated In Frame
- Total Used Memory
- Draw Calls Count
- SetPass Calls Count
- rolling FPS

Unavailable counters safely report zero, because marker availability can differ by player
configuration and platform.

## CSV benchmark

`PerformanceBenchmarkController` samples the counters and writes:

```text
time_s
scenario
fps
main_thread_ms
gc_alloc_bytes
total_used_memory_bytes
draw_calls
setpass_calls
```

Output directory:

```text
Application.persistentDataPath
```

The default benchmark automatically stops after 60 seconds.

## Recommended scenarios

Run the same scenario before and after each optimization.

### Scenario A — Idle
Camera/HUD active, no pitch.

### Scenario B — Repeated Pitch
Repeated pooled pitch lifecycle.

### Scenario C — Contact / Ball Flight
Repeated contact, Rigidbody flight, camera follow.

### Scenario D — Full Loop
Pitch -> swing -> defense -> runner -> result.

### Scenario E — Addressables
Load stadium/team presentation content, enter gameplay, release, repeat.

## Android profiling APK

Run:

```text
Portfolio Baseball
  > Performance
    > Build Android Profiling APK
```

This creates a Development build with Profiler connection enabled:

```text
Builds/Android/PortfolioBaseball-Profile.apk
```

Use this APK only for profiling. Use the normal release APK for final portfolio distribution.

## CSV analysis

Pull/copy the benchmark CSV and run:

```text
python Tools/analyze_perf.py path/to/perf_GameplayLoop_YYYYMMDD_HHMMSS.csv
```

The script prints average, median, p95, and maximum values.

## Measurement discipline

- Use the same physical device.
- Use the same game scenario.
- Warm the app before capture.
- Avoid comparing Editor values with Android Player values.
- Record development/profiling build separately from release build.
- Repeat each scenario several times.
- Preserve raw CSV and Profiler captures.
- Report device model, Android version, Unity version, resolution, and quality tier.

The portfolio should show evidence, not merely phrases such as "optimized GC" or
"improved rendering performance".
