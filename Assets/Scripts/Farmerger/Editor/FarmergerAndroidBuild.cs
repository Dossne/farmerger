#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Build.Reporting;

namespace Farmerger.Editor
{
    public static class FarmergerAndroidBuild
    {
        private const string OutputDirectory = "Builds";
        private const string ApkBaseName = "farmerger";
        private const string ApkExtension = ".apk";
        private const string AabExtension = ".aab";
        private static readonly Regex VersionedApkPattern = new Regex(
            $"^{ApkBaseName}(\\d{{4}}){Regex.Escape(ApkExtension)}$",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        private static readonly Regex VersionedAabPattern = new Regex(
            $"^{ApkBaseName}(\\d{{4}}){Regex.Escape(AabExtension)}$",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        [MenuItem("Farmerger/Build/Build Android APK")]
        public static void BuildAndroidApkMenu()
        {
            BuildAndroidApk();
        }

        [MenuItem("Farmerger/Build/Build Android AAB")]
        public static void BuildAndroidAabMenu()
        {
            BuildAndroidAab();
        }

        public static void BuildAndroidApk()
        {
            BuildAndroidArtifact(BuildArtifactKind.Apk, null);
        }

        public static void BuildAndroidAab()
        {
            BuildAndroidArtifact(BuildArtifactKind.Aab, null);
        }

        public static void BuildAndroidApkAndAab()
        {
            string outputDirectory = Path.GetFullPath(OutputDirectory);
            Directory.CreateDirectory(outputDirectory);

            int version = GetNextBuildVersion(outputDirectory);
            BuildAndroidArtifact(BuildArtifactKind.Apk, version);
            BuildAndroidArtifact(BuildArtifactKind.Aab, version);
        }

        private static void BuildAndroidArtifact(BuildArtifactKind kind, int? explicitVersion)
        {
            FarmergerAndroidBranding.ApplyAndroidBranding();

            string[] scenePaths = EditorBuildSettings.scenes
                .Where(scene => scene.enabled)
                .Select(scene => scene.path)
                .ToArray();

            if (scenePaths.Length == 0)
            {
                throw new InvalidOperationException("No enabled scenes were found in EditorBuildSettings.");
            }

            string outputDirectory = Path.GetFullPath(OutputDirectory);
            Directory.CreateDirectory(outputDirectory);

            int nextVersion = explicitVersion ?? GetNextBuildVersion(outputDirectory);
            string outputPath = Path.Combine(outputDirectory, $"{ApkBaseName}{nextVersion:0000}{GetExtension(kind)}");
            bool previousBuildAppBundle = EditorUserBuildSettings.buildAppBundle;

            try
            {
                EditorUserBuildSettings.buildAppBundle = kind == BuildArtifactKind.Aab;

                BuildPlayerOptions options = new BuildPlayerOptions
                {
                    scenes = scenePaths,
                    locationPathName = outputPath,
                    target = BuildTarget.Android,
                    options = BuildOptions.None
                };

                BuildReport report = BuildPipeline.BuildPlayer(options);
                if (report.summary.result != BuildResult.Succeeded)
                {
                    throw new InvalidOperationException($"Android {kind} build failed with result: {report.summary.result}");
                }

                UnityEngine.Debug.Log($"Android {kind} built successfully at: {outputPath}");
            }
            finally
            {
                EditorUserBuildSettings.buildAppBundle = previousBuildAppBundle;
            }
        }

        private static int GetNextBuildVersion(string outputDirectory)
        {
            string[] existingArtifactPaths = Directory.GetFiles(outputDirectory, $"{ApkBaseName}*", SearchOption.TopDirectoryOnly);
            int latestVersion = 0;

            foreach (string existingArtifactPath in existingArtifactPaths)
            {
                string fileName = Path.GetFileName(existingArtifactPath);
                Match match = VersionedApkPattern.Match(fileName);
                if (!match.Success)
                {
                    match = VersionedAabPattern.Match(fileName);
                }

                if (!match.Success)
                {
                    continue;
                }

                if (int.TryParse(match.Groups[1].Value, out int version))
                {
                    latestVersion = Math.Max(latestVersion, version);
                }
            }

            return latestVersion + 1;
        }

        private static string GetExtension(BuildArtifactKind kind)
        {
            return kind == BuildArtifactKind.Aab ? AabExtension : ApkExtension;
        }

        private enum BuildArtifactKind
        {
            Apk = 0,
            Aab = 1
        }
    }
}
#endif
