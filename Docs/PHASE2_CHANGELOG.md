# Phase 2 Changelog

## Playable vertical slice

- Corrected swing timing to use predicted plate-arrival time.
- Added Early / Perfect / Late timing influence.
- Added exit velocity, launch angle, and spray angle.
- Reuses the live pitched baseball for batted-ball Rigidbody simulation.
- Added fair/foul geometry.
- Added ground out, fly out, single, double, triple, and home run outcomes.
- Added base occupancy using a compact bitmask.
- Added walk force-advance logic.
- Added foul-with-two-strikes rule.
- Added inning base clearing.
- Added lightweight batted-ball camera following.
- Added zero-setup keyboard demo controls.
- Expanded EditMode baseball-rule tests.
- Added one-click playable demo scene generator.

## Controls

- `P`: throw default pitch
- `Space`: swing

## Next milestone

Phase 3 should replace distance-only play resolution with:
fielders, defensive AI, runner state machines, throw/catch timing, and base-safe/out resolution.
