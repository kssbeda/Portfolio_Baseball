# Optimization Case Study Template

## Case
`Example: Repeated pitch/contact gameplay`

## Environment

- Unity: `6000.3.22f1`
- Device: `TBD`
- Android: `TBD`
- Resolution: `TBD`
- Quality Tier: `TBD`
- Build: `IL2CPP / ARM64`
- Scenario duration: `TBD`

## Problem

Describe the observable problem and why it matters to the player.

Examples:
- periodic frame spike
- sustained CPU pressure
- GC allocation during repeated gameplay
- high peak memory after stadium changes
- duplicated Addressables dependencies

Do not start with the solution.

## Baseline evidence

| Metric | Baseline |
|---|---:|
| Average FPS | TBD |
| FPS p95 / low-frame evidence | TBD |
| Main Thread avg | TBD |
| Main Thread p95 | TBD |
| GC Alloc/frame | TBD |
| Total Used Memory | TBD |
| Draw Calls | TBD |
| SetPass Calls | TBD |

Attach:
- Profiler Timeline capture
- Memory Profiler snapshot if relevant
- Addressables Build Layout/Analyze result if relevant
- raw CSV

## Root cause

Explain the actual cause found during profiling.

## Change

Describe the implementation change.

## Result

| Metric | Before | After | Delta |
|---|---:|---:|---:|
| Average FPS | TBD | TBD | TBD |
| Main Thread avg | TBD | TBD | TBD |
| Main Thread p95 | TBD | TBD | TBD |
| GC Alloc/frame | TBD | TBD | TBD |
| Total Used Memory | TBD | TBD | TBD |
| Draw Calls | TBD | TBD | TBD |
| SetPass Calls | TBD | TBD | TBD |

## Tradeoffs

State what the optimization costs:
- memory
- visual quality
- complexity
- loading time
- maintainability

## Why this demonstrates senior client engineering

Explain the profiling method, ownership decisions, tradeoffs, and how the change was
validated rather than just describing the final code.
