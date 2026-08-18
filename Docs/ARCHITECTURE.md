# Architecture — Portfolio Baseball

## Runtime flow

```text
DemoKeyboardInput / Input System
        |
        v
PitchController ------> PitchSnapshot ------> BattingController
        |                                      |
        |                                      v
        |                               ContactResult
        |                                      |
        +------ live pooled Baseball <----------+
                       |
                       v
             BattedBallFlightController
                       |
                       v
                BattedBallResult
                       |
                       v
                 PlayResolver
                       |
                       v
                  MatchModel
                       |
                       v
                  GameSignals
                       |
                       v
                  HUDPresenter
```

## Responsibility boundaries

### MatchModel
Pure C# domain rules. Owns balls, strikes, outs, innings, score, and base occupancy.

### PitchController
Owns only the pitch lifecycle and its pooled ball until contact.

### BattingController
Owns swing timing and converts timing/player stats into contact parameters.

### BattedBallFlightController
Receives ownership of the live baseball after contact, switches it to Rigidbody simulation,
and resolves the landing result.

### PlayResolver
Maps physical/gameplay results to baseball rules. This keeps field simulation separate from
score/count rules.

### BaseballGameInstaller
Composition root. Wires dependencies once and keeps the scene free of service locators and
global searches.

## Senior-engineering discussion points

- Pure domain logic can be tested without scene loading.
- Runtime object ownership is explicit: PitchController -> BattedBallFlightController -> Pool.
- Events are instance-scoped, avoiding static-event lifetime leaks.
- Repeated ball lifecycle is pooled.
- Input, simulation, rules, and presentation have separate boundaries.
- ScriptableObjects are configuration, not mutable runtime state.
