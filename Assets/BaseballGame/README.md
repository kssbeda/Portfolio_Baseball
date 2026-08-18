4. Create a baseball prefab with:
   - Sphere
   - Rigidbody
   - `Baseball` component
5. Create `PitchDefinition` and `BatterDefinition` ScriptableObjects from the Create menu.
6. Add `PitchController`, `BattingController`, `BaseballGameInstaller`, and HUD objects.
7. Create a `Swing` input action and bind Space / gamepad south button / mobile UI button.
8. Wire `Swing` performed callback to `BattingController.OnSwing`.

## Interview talking points

- Why `MatchModel` does not inherit `MonoBehaviour`
- Why events are instance-based rather than static
- Why pooling is bounded
- Why ScriptableObjects are used only as configuration assets
- Why dependency wiring lives in one composition root
- How to profile GC Alloc, CPU frame time, physics, and rendering independently
