using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace ReGame.Editor
{
    /// <summary>Windows builds share all player settings. Only review builds contain test controls.</summary>
    public static class Build
    {
        public static void Review() => WindowsPlayer(true);
        public static void Windows() => WindowsPlayer(false);

        private static void WindowsPlayer(bool review)
        {
            var options = new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray(),
                locationPathName = review ? "Builds/Review/ReGame.exe" : "Builds/Windows/ReGame.exe",
                target = BuildTarget.StandaloneWindows64,
                extraScriptingDefines = review ? new[] { "REGAME_QA" } : Array.Empty<string>()
            };
            if (options.scenes.Length == 0) throw new BuildFailedException("Missing entry scene.");
            var report = BuildPipeline.BuildPlayer(options);
            var summary = report.summary;
            Debug.Log($"ReGame: {summary.result} | {summary.totalTime} | {summary.totalSize:N0} bytes");
            if (summary.result != BuildResult.Succeeded || summary.totalErrors > 0)
                throw new BuildFailedException($"Windows player failed with {summary.totalErrors} errors.");
        }
    }
}
