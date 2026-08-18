# Addressables Portfolio Plan

## Group responsibilities

### Baseball_Core
Always-needed lightweight shared assets. Keep this group small.

### Baseball_Stadium
Stadium meshes, materials, environment VFX, stadium-specific audio.

### Baseball_Players
Player prefabs, uniforms, animation-related presentation assets.

### Baseball_UI
Menu/HUD screens and non-core UI presentation.

### Baseball_Audio
Music, commentary, crowd, batting/fielding audio.

## Review points for interview

1. Avoid putting everything into one group.
2. Inspect duplicated dependencies between groups.
3. Make handle ownership explicit.
4. Pair every successful load/instantiate with release/release-instance.
5. Separate always-loaded core assets from stadium/team content.
6. Measure peak memory before and after group/layout changes.
7. Use the Addressables Analyze tools and actual build-layout data before claiming savings.
