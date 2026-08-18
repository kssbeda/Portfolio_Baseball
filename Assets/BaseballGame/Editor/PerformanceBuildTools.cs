#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace PortfolioBaseball.Editor
{
    public static class PerformanceBuildTools
    {
        [MenuItem("Portfolio Baseball/Performance/Build Android Profiling APK")]
        public static void BuildProfilingApk()
        {
            AndroidPortfolioBuilder.ConfigureAndroid();

            const string outputDirectory = "Builds/Android";
            const string outputPath = outputDirectory + "/PortfolioBaseball-Profile.apk";

            Directory.CreateDirectory(outputDirectory);

            string[] scenes = GetEnabledScenes();
            if (scenes.Length == 0)
            {
                Debug.LogError(
                    "No enabled scenes. Create the mobile demo first.");
                return;
            }

            var options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = outputPath,
                target = BuildTarget.Android,
                options =
                    BuildOptions.Development |
                    BuildOptions.ConnectWithProfiler
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);

            if (report.summary.result == BuildResult.Succeeded)
            {
                Debug.Log(
                    $"Profiling APK created: {outputPath}\n" +
                    "Install it on the Android device and attach Unity Profiler.");
            }
            else
            {
                Debug.LogError(
                    $"Profiling APK failed: {report.summary.result}");
            }
        }

        [MenuItem("Portfolio Baseball/Performance/Open Persistent Data Folder")]
        public static void OpenPersistentDataFolder()
        {
            EditorUtility.RevealInFinder(Application.persistentDataPath);
        }

        private static string[] GetEnabledScenes()
        {
            EditorBuildSettingsScene[] settings = EditorBuildSettings.scenes;
            int count = 0;

            for (int i = 0; i < settings.Length; i++)
                if (settings[i].enabled)
                    count++;

            string[] result = new string[count];
            int index = 0;

            for (int i = 0; i < settings.Length; i++)
                if (settings[i].enabled)
                    result[index++] = settings[i].path;

            return result;
        }
    }
}
#endif
