using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace WildForge.Editor
{
    public static class WildForgeAndroidBuilder
    {
        private const string ScenePath = "Assets/Generated/WildForgeBootstrap.unity";
        private const string OutputPath = "build/Android/WildForge-0.1.0.apk";

        public static void BuildAndroid()
        {
            try
            {
                Directory.CreateDirectory("Assets/Generated");
                Directory.CreateDirectory("build/Android");

                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                scene.name = "WildForgeBootstrap";
                if (!EditorSceneManager.SaveScene(scene, ScenePath))
                    throw new InvalidOperationException("Could not save generated bootstrap scene.");

                EditorBuildSettings.scenes = new[]
                {
                    new EditorBuildSettingsScene(ScenePath, true)
                };

                if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android))
                    throw new InvalidOperationException("Could not switch Unity to Android build target.");

                PlayerSettings.companyName = "Birperiyani";
                PlayerSettings.productName = "WildForge";
                PlayerSettings.applicationIdentifier = "com.birperiyani.wildforge";
                PlayerSettings.bundleVersion = "0.1.0";
                PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
                PlayerSettings.allowedAutorotateToLandscapeLeft = true;
                PlayerSettings.allowedAutorotateToLandscapeRight = true;
                PlayerSettings.allowedAutorotateToPortrait = false;
                PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
                PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
                PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
                PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
                PlayerSettings.SetApiCompatibilityLevel(BuildTargetGroup.Android, ApiCompatibilityLevel.NET_Standard);

                var options = new BuildPlayerOptions
                {
                    scenes = new[] { ScenePath },
                    locationPathName = OutputPath,
                    target = BuildTarget.Android,
                    options = BuildOptions.None
                };

                var report = BuildPipeline.BuildPlayer(options);
                if (report.summary.result != BuildResult.Succeeded)
                    throw new InvalidOperationException($"Android build failed: {report.summary.result}; errors={report.summary.totalErrors}");

                if (!File.Exists(OutputPath) || new FileInfo(OutputPath).Length < 1024 * 1024)
                    throw new InvalidOperationException("APK output is missing or unexpectedly small.");

                Debug.Log($"WILDFORGE_APK_BUILD_OK path={OutputPath} bytes={new FileInfo(OutputPath).Length}");
                EditorApplication.Exit(0);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                EditorApplication.Exit(1);
            }
        }
    }
}