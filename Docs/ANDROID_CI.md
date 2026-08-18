# Android CI

## Local Editor build

1. Install Android Build Support, SDK/NDK tools and OpenJDK through Unity Hub.
2. Run `Portfolio Baseball > Create Phase 3 Mobile Demo`.
3. Run `Portfolio Baseball > Build Android APK`.

Output:
`Builds/Android/PortfolioBaseball.apk`

## Batch mode

The project includes:

`PortfolioBaseball.Editor.CIBuild.PerformAndroidBuild`

Pass an optional output path:

```text
-buildPath <path-to-apk>
```

## Example automated pipeline

`.github/workflows/android-build.example.yml`

The sample intentionally uses a self-hosted runner. Set `UNITY_PATH` to the Unity Editor
executable on that machine. Licensing/activation should be handled according to your own
Unity license and CI environment.

Pipeline:
1. checkout
2. EditMode tests
3. Android IL2CPP/ARM64 APK
4. upload APK + test results + Unity build log
