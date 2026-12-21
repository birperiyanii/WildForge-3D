using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using WildForge.Bootstrap;

namespace WildForge.EditorTools
{
    public static class WildForgeSceneSetup
    {
        private const string ScenePath = "Assets/_Project/Scenes/WildForge_Main.unity";

        [MenuItem("WildForge/Setup First Test Scene")]
        public static void SetupFirstTestScene()
        {
            WildForge.Editor.WildForgeAndroidBuilder.EnsureUrp();
            Directory.CreateDirectory("Assets/_Project/Scenes");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var bootstrap = new GameObject("WildForge_RuntimeBootstrap");
            bootstrap.AddComponent<WorldAutoBootstrap>();
            EditorSceneManager.SaveScene(scene, ScenePath);

            var buildScenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            buildScenes.RemoveAll(item => item.path == ScenePath);
            buildScenes.Add(new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = buildScenes.ToArray();
            AssetDatabase.Refresh();
            Debug.Log("WildForge test scene created and added to Build Settings.");
        }
    }
}