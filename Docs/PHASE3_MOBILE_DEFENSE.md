# Phase 3 — Defense, Runner FSM, Mobile/APK

## Added gameplay systems

- Closest-fielder assignment without LINQ or temporary collections
- Predicted batted-ball landing position
- Fielder FSM: Ready -> Chasing -> Fielding -> Returning
- Batter-runner FSM: Idle -> Running -> Safe/Out
- Throw-to-first arrival-time calculation
- Runner-vs-ball timestamp comparison for Safe/Out
- Defensive result integrated with the existing MatchModel
- Mobile PITCH / SWING UI buttons
- One-click Android portfolio configuration
- One-click APK build menu

## Runtime flow

```text
Contact
  |
  +--> BattedBallFlightController
  |       |
  |       +--> Predict landing
  |                 |
  |                 v
  |          FieldingCoordinator
  |                 |
  |          nearest FielderAgent
  |                 |
  |           field + throw
  |                 |
  |                 v
  +--------> RunnerCoordinator
                    |
              runner vs throw
                    |
                Safe / Out
                    |
                    v
            BattedBall outcome
                    |
                    v
                MatchModel
```

## Why the design matters

The fielding AI does not directly modify score or outs.
The runner does not know the MatchModel.
The physical ball does not know baseball rules.

Each layer emits a result, and the composition layer connects those results.
This keeps presentation/physics replaceable without rewriting the domain rules.

## APK workflow

1. Install Unity 6.3 LTS Android Build Support from Unity Hub.
2. Include Android SDK & NDK Tools and OpenJDK.
3. Open the project.
4. Run `Portfolio Baseball > Create Phase 3 Mobile Demo`.
5. Enter Play Mode and verify PITCH/SWING buttons.
6. Run `Portfolio Baseball > Build Android APK`.
7. Output:
   `Builds/Android/PortfolioBaseball.apk`

Default portfolio build configuration:
- Landscape
- Android API 26 minimum
- IL2CPP
- ARM64
- APK output

For Google Play distribution, switch to Android App Bundle (AAB) and configure signing.
