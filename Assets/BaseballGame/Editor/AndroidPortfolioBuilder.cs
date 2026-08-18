#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace PortfolioBaseball.Editor
{
    public static class AndroidPortfolioBuilder
    {
        private const string OutputDirectory = "Builds/Android";
        private const string ApkName = "PortfolioBaseball.apk";

        [MenuItem("Portfolio Baseball/Configure Android Portfolio Build")]
        public static void ConfigureAndroid()
        {
            PlayerSettings.companyName = "Portfolio";
            PlayerSettings.productName = "Portfolio Baseball";
            PlayerSettings.SetApplicationIdentifier(
                BuildTargetGroup.Android,
                "com.portfolio.baseball");

            PlayerSettings.defaultInterfaceOrientation =
                UIOrientation.LandscapeLeft;

            PlayerSettings.Android.minSdkVersion =
                AndroidSdkVersions.AndroidApiLevel26;

            PlayerSettings.SetScriptingBackend(
                BuildTargetGroup.Android,
                ScriptingImplementation.IL2CPP);

            PlayerSettings.Android.targetArchitectures =
                AndroidArchitecture.ARM64;

            EditorUserBuildSettings.buildAppBundle = false;

            Debug.Log(
                "Android portfolio settings configured: Landscape, API 26+, IL2CPP, ARM64, APK.");
        }

        [MenuItem("Portfolio Baseball/Build Android APK")]
        public static void BuildApk()
        {
            ConfigureAndroid();

            if (!Directory.Exists(OutputDirectory))
                Directory.CreateDirectory(OutputDirectory);

            string[] scenes = GetEnabledScenes();
            if (scenes.Length == 0)
            {
                Debug.LogError(
                    "No enabled scenes in Build Settings. Run 'Create Phase 3 Mobile Demo' first.");
                return;
            }

            var options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = Path.Combine(OutputDirectory, ApkName),
                target = BuildTarget.Android,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;

            if (summary.result == BuildResult.Succeeded)
            {
                Debug.Log(
                    $"APK build succeeded: {options.locationPathName}\n" +
                    $"Size: {summary.totalSize / (1024f * 1024f):F1} MB");
            }
            else
            {
                Debug.LogError(
                    $"APK build failed: {summary.result}, errors: {summary.totalErrors}");
            }
        }

        private static string[] GetEnabledScenes()
        {
            var settings = EditorBuildSettings.scenes;
            int enabledCount = 0;

            for (int i = 0; i < settings.Length; i++)
                if (settings[i].enabled)
                    enabledCount++;

            string[] scenes = new string[enabledCount];
            int index = 0;

            for (int i = 0; i < settings.Length; i++)
                if (settings[i].enabled)
                    scenes[index++] = settings[i].path;

            return scenes;
        }
    }
}
#endif
