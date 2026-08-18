#!/usr/bin/env python3
import csv
import statistics
import sys
from pathlib import Path

NUMERIC = [
    "fps",
    "main_thread_ms",
    "gc_alloc_bytes",
    "total_used_memory_bytes",
    "draw_calls",
    "setpass_calls",
]

def percentile(values, q):
    if not values:
        return 0.0
    ordered = sorted(values)
    if len(ordered) == 1:
        return ordered[0]
    index = (len(ordered) - 1) * q
    lo = int(index)
    hi = min(lo + 1, len(ordered) - 1)
    frac = index - lo
    return ordered[lo] * (1.0 - frac) + ordered[hi] * frac

def main():
    if len(sys.argv) != 2:
        print("Usage: python Tools/analyze_perf.py <performance.csv>")
        return 2

    path = Path(sys.argv[1])
    rows = list(csv.DictReader(path.open(encoding="utf-8")))

    if not rows:
        print("No samples found.")
        return 1

    columns = {}
    for name in NUMERIC:
        values = []
        for row in rows:
            try:
                values.append(float(row[name]))
            except (KeyError, ValueError):
                pass
        columns[name] = values

    print(f"file: {path}")
    print(f"samples: {len(rows)}")
    print(f"scenario: {rows[0].get('scenario', 'unknown')}")
    print()

    for name in NUMERIC:
        values = columns[name]
        if not values:
            continue

        print(
            f"{name}: "
            f"avg={statistics.fmean(values):.3f}, "
            f"p50={percentile(values, .50):.3f}, "
            f"p95={percentile(values, .95):.3f}, "
            f"max={max(values):.3f}"
        )

    if columns["fps"]:
        below_30 = sum(1 for v in columns["fps"] if 0 < v < 30)
        below_60 = sum(1 for v in columns["fps"] if 0 < v < 60)
        print()
        print(f"fps samples <30: {below_30}")
        print(f"fps samples <60: {below_60}")

    return 0

if __name__ == "__main__":
    raise SystemExit(main())
