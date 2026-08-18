# Phase 4 — Senior Client Engineering Layer

## Scope

Phase 4 shifts the portfolio from a gameplay prototype toward a client-engineering sample.

### Defense
- Full 9-position scene setup
- Pure C# force-play priority engine
- Double-play eligibility rule
- Fielder movement remains separated from baseball rules
- Defensive decisions are unit-testable without loading a scene

### Runner architecture
- Multi-runner visual coordinator
- MatchModel remains authoritative for base occupancy
- Runner GameObjects are presentation/simulation actors rather than the source of truth

### Addressables
Groups prepared for:
- Baseball_Core
- Baseball_Stadium
- Baseball_Players
- Baseball_UI
- Baseball_Audio

Runtime facade demonstrates explicit Addressables handle ownership and release.

### Mobile performance
Three runtime tiers:
- Low: 30 FPS target, reduced render scale/shadow distance
- Medium: 45 FPS target
- High: 60 FPS target

A sustained-frame-budget monitor can step quality up/down without reacting to a single spike.

Unity 6.3 LTS includes Adaptive Performance functionality in the engine. The project therefore
keeps its quality policy independent, so it can later consume thermal/performance signals
without coupling gameplay systems to a specific provider package.

### Android / CI
Editor menu:
`Portfolio Baseball > Build Android APK`

Batch mode:
`PortfolioBaseball.Editor.CIBuild.PerformAndroidBuild`

An example GitHub Actions workflow is included for a self-hosted Unity runner.
It runs EditMode tests and then builds the APK.

## Important portfolio rule

Do not publish invented optimization numbers.

Capture real measurements for:
- Main Thread ms
- Render Thread ms
- GC Alloc/frame
- total managed heap
- native memory
- draw calls / SetPass
- physics time
- thermal state / sustained FPS
- Addressables bundle duplication

Then place screenshots and measured before/after values in `Docs/`.
