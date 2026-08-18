#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace PortfolioBaseball.Editor
{
    public static class CIBuild
    {
        public static void PerformAndroidBuild()
        {
            AndroidPortfolioBuilder.ConfigureAndroid();

            string output =
                GetArgument("-buildPath") ??
                "Builds/Android/PortfolioBaseball-CI.apk";

            string directory = Path.GetDirectoryName(output);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            string[] scenes = GetEnabledScenes();
            if (scenes.Length == 0)
                throw new Exception("No enabled scenes in Build Settings.");

            var options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = output,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);

            if (report.summary.result != BuildResult.Succeeded)
                throw new Exception(
                    $"Android CI build failed: {report.summary.result}, errors={report.summary.totalErrors}");

            Debug.Log(
                $"Android CI build succeeded: {output}, bytes={report.summary.totalSize}");
        }

        private static string[] GetEnabledScenes()
        {
            EditorBuildSettingsScene[] source = EditorBuildSettings.scenes;
            int count = 0;

            for (int i = 0; i < source.Length; i++)
                if (source[i].enabled)
                    count++;

            string[] result = new string[count];
            int index = 0;

            for (int i = 0; i < source.Length; i++)
                if (source[i].enabled)
                    result[index++] = source[i].path;

            return result;
        }

        private static string GetArgument(string name)
        {
            string[] args = Environment.GetCommandLineArgs();

            for (int i = 0; i < args.Length - 1; i++)
                if (args[i] == name)
                    return args[i + 1];

            return null;
        }
    }
}
#endif
