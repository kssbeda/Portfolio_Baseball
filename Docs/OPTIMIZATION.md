# Optimization Notes

## Implemented

### 1. Baseball pooling
The same pooled `Baseball` component transitions from manually-driven pitch motion into
Rigidbody batted-ball simulation. Contact does not instantiate a replacement ball.

### 2. No scene-wide runtime searches
Dependencies are serialized or injected from the composition root. There is no
`GameObject.Find`, `FindObjectOfType`, or runtime service locator in the gameplay loop.

### 3. GC-conscious hot paths
The repeated gameplay path avoids LINQ, per-frame closures, string concatenation, and
temporary collections.

### 4. Pure rule model
`MatchModel` is plain C#, reducing MonoBehaviour overhead and making rule tests cheap.

### 5. Bounded pool
The object pool has a maximum size. Excess objects are destroyed only outside the normal
steady-state path rather than allowing unbounded retained memory.

### 6. Event lifetime discipline
All runtime event subscriptions are paired with unsubscription.

### 7. Camera damping
Camera interpolation uses exponential damping and does not allocate per frame.

## Profiler evidence to capture before publishing

Capture these in Unity Profiler on a representative desktop/mobile target:

| Scenario | CPU Main Thread | GC Alloc/frame | Physics | Draw Calls | Memory |
|---|---:|---:|---:|---:|---:|
| Idle batting view | TBD | target 0 B | TBD | TBD | TBD |
| Pitch flight | TBD | target 0 B | TBD | TBD | TBD |
| Batted-ball flight | TBD | target 0 B | TBD | TBD | TBD |
| 100 repeated pitches | TBD | target stable | TBD | TBD | stable |

Do not publish invented numbers. Record actual measurements and attach profiler screenshots.
