using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace BestJam.EditorTools
{
    /// <summary>
    /// Batch build entry points for itch.io (Windows + WebGL).
    /// </summary>
    public static class GameBuild
    {
        private static readonly string[] Scenes =
        {
            "Assets/Scenes/Bootstrap.unity",
            "Assets/Scenes/MainMenu.unity",
            "Assets/Scenes/Gameplay.unity"
        };

        [MenuItem("BestJam/Build/Windows")]
        public static void BuildWindows()
        {
            PreparePlayerSettings();
            Directory.CreateDirectory("Builds/Windows");

            var options = new BuildPlayerOptions
            {
                scenes = Scenes,
                locationPathName = "Builds/Windows/PosledniyGost.exe",
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            Report(report, "Windows");
        }

        [MenuItem("BestJam/Build/WebGL")]
        public static void BuildWebGL()
        {
            PreparePlayerSettings();
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.decompressionFallback = true;
            PlayerSettings.runInBackground = true;
            Directory.CreateDirectory("Builds/WebGL");

            var options = new BuildPlayerOptions
            {
                scenes = Scenes,
                locationPathName = "Builds/WebGL",
                target = BuildTarget.WebGL,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            Report(report, "WebGL");
        }

        [MenuItem("BestJam/Build/All")]
        public static void BuildAll()
        {
            BuildWindows();
            BuildWebGL();
        }

        private static void PreparePlayerSettings()
        {
            PlayerSettings.companyName = "BestJam";
            PlayerSettings.productName = "Posledniy Gost";
            PlayerSettings.bundleVersion = "2.8.4";
        }

        private static void Report(BuildReport report, string label)
        {
            BuildSummary summary = report.summary;
            Debug.Log("[BestJam] " + label + " build: " + summary.result +
                      " | size: " + summary.totalSize + " bytes" +
                      " | errors: " + summary.totalErrors +
                      " | output: " + summary.outputPath);

            if (summary.result != BuildResult.Succeeded)
            {
                Debug.LogError("[BestJam] " + label + " build failed with " + summary.totalErrors + " errors.");
                EditorApplication.Exit(1);
            }
        }
    }
}

