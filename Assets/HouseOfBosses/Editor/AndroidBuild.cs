using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace HouseOfBosses.Editor
{
    public static class AndroidBuild
    {
        public const string ApplicationId = "com.houseofbosses.prototype";
        public const string ApkPath = "Builds/Android/HouseOfBosses-dev.apk";

        [MenuItem("House of Bosses/Build Android Development APK")]
        public static void BuildDevelopment()
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
                throw new BuildFailedException("Install Android Build Support, SDK/NDK and OpenJDK for this Unity version in Unity Hub.");
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
                throw new BuildFailedException("Switch to Android in Build Profiles first, or launch Unity with -buildTarget Android.");
            if (!File.Exists(ProjectSetup.ScenePath))
                throw new BuildFailedException("BattleSandbox scene is missing. Create the initial sandbox before building.");
            if (PlayerSettings.Android.useCustomKeystore)
                throw new BuildFailedException("This development build expects debug signing. Preserve the custom keystore settings and use a separate release workflow.");

            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, ApplicationId);
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            EditorUserBuildSettings.buildAppBundle = false;
            EditorUserBuildSettings.exportAsGoogleAndroidProject = false;
            AssetDatabase.SaveAssets();

            Directory.CreateDirectory(Path.GetDirectoryName(ApkPath));
            Directory.CreateDirectory("work");
            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { ProjectSetup.ScenePath },
                locationPathName = ApkPath,
                target = BuildTarget.Android,
                options = BuildOptions.Development
            });

            var summary = new DevelopmentBuildSummary
            {
                builtAtUtc = DateTime.UtcNow.ToString("O"),
                unityVersion = Application.unityVersion,
                applicationId = ApplicationId,
                version = PlayerSettings.bundleVersion,
                versionCode = PlayerSettings.Android.bundleVersionCode,
                architecture = "ARM64",
                result = report.summary.result.ToString(),
                errors = report.summary.totalErrors,
                warnings = report.summary.totalWarnings,
                bytes = report.summary.totalSize,
                seconds = report.summary.totalTime.TotalSeconds,
                apkPath = Path.GetFullPath(ApkPath)
            };
            File.WriteAllText("work/android-build-report.json", JsonUtility.ToJson(summary, true));
            if (report.summary.result != BuildResult.Succeeded)
                throw new BuildFailedException("Android build failed. See work/android-build.log and android-build-report.json.");
            Debug.Log("HOB Android development APK: " + summary.apkPath);
        }

        [Serializable]
        private sealed class DevelopmentBuildSummary
        {
            public string builtAtUtc;
            public string unityVersion;
            public string applicationId;
            public string version;
            public int versionCode;
            public string architecture;
            public string result;
            public int errors;
            public int warnings;
            public ulong bytes;
            public double seconds;
            public string apkPath;
        }
    }
}
