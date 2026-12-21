using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using UnityEditor;
using UnityEngine;
using WildForge.World;

namespace WildForge.Editor
{
    [InitializeOnLoad]
    public static class LegacyAssetImportPipeline
    {
        private const string SourceFolder = "Assets/_LegacySource/assets/packs/dogal";
        private const string OutputFolder = "Assets/Resources/LegacyWorld";

        private static readonly Dictionary<string,string> SpriteMap = new Dictionary<string,string>
        {
            ["tree"]="tree", ["oak"]="oak", ["beech"]="beech", ["maple_red"]="maple_red",
            ["maple_orange"]="maple_orange", ["birch_yellow"]="birch_yellow", ["pine_snow"]="pine_snow",
            ["fir_snow"]="fir_snow", ["swamp_tree"]="swamp_tree", ["jungle_tree"]="jungle_tree",
            ["palm"]="palm", ["banana_tree"]="banana_tree", ["dead_tree"]="dead_tree",
            ["giant_mushroom"]="giant_mushroom", ["fallen_log"]="fallen_log", ["rock"]="rock",
            ["boulder"]="boulder", ["pebble"]="pebble", ["desert_rock"]="desert_rock",
            ["snow_rock"]="snow_rock", ["mineral_rock"]="mineral_rock", ["obsidian_rock"]="obsidian_rock",
            ["crystal_rock"]="crystal_rock", ["cactus"]="cactus", ["dead_bush"]="dead_bush",
            ["clay_deposit"]="clay_deposit", ["ash_pile"]="ash_pile", ["fern"]="fern",
            ["moss_patch"]="moss_patch", ["flower_red"]="flower_red", ["flower_yellow"]="flower_yellow",
            ["flower_blue"]="flower_blue", ["leaf_pile"]="leaf_pile", ["tall_grass"]="tall_grass",
            ["reeds"]="reeds", ["lily"]="lily", ["coconut"]="coconut", ["poison_plant"]="poison_plant",
            ["winter_bush"]="winter_bush_berries", ["fruit_bush"]="fruit_bush_berries",
            ["bush"]="bush_berries", ["mushroom"]="mushroom", ["mushroom_purple"]="mushroom_purple",
            ["glow_mushroom"]="glow_mushroom", ["cave_entrance"]="cave_entrance",
            ["ancient_pillar"]="ancient_pillar", ["ruin_statue"]="ruin_statue",
            ["artifact_pile"]="artifact_pile", ["cave_roots"]="cave_roots",
            ["stalagmite"]="stalagmite", ["ice_pillar"]="ice_pillar", ["ice_crystal"]="ice_crystal",
            ["crystal_cluster"]="crystal_cluster", ["fire_shrine"]="fire_shrine", ["dig_site"]="dig_site"
        };

        static LegacyAssetImportPipeline()
        {
            EditorApplication.delayCall += EnsureAndImport;
        }

        [MenuItem("WildForge/Import Original Survival Art")]
        public static void EnsureAndImport()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating) return;
            var sourcePath = Path.Combine(Application.dataPath, "_LegacySource/assets/packs/dogal");
            if (!Directory.Exists(sourcePath))
            {
                TryInitializeSubmodule();
                if (!Directory.Exists(sourcePath))
                {
                    UnityEngine.Debug.LogWarning("WildForge legacy art submodule is not present. Git submodule update was attempted; original sprite import will retry after the source is available.");
                    return;
                }
            }

            Directory.CreateDirectory(Path.Combine(Application.dataPath, "Resources/LegacyWorld"));
            var imported = 0;
            foreach (var pair in SpriteMap)
            {
                var png = Path.Combine(sourcePath, pair.Value + ".png");
                if (!File.Exists(png)) continue;
                var assetPath = "Assets/_LegacySource/assets/packs/dogal/" + pair.Value + ".png";
                var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
                if (importer == null) continue;
                var changed = false;
                if (importer.textureType != TextureImporterType.Sprite) { importer.textureType = TextureImporterType.Sprite; changed = true; }
                if (importer.spriteImportMode != SpriteImportMode.Single) { importer.spriteImportMode = SpriteImportMode.Single; changed = true; }
                if (importer.spritePixelsPerUnit != 32f) { importer.spritePixelsPerUnit = 32f; changed = true; }
                if (importer.spriteAlignment != (int)SpriteAlignment.BottomCenter) { importer.spriteAlignment = (int)SpriteAlignment.BottomCenter; changed = true; }
                if (importer.filterMode != FilterMode.Point) { importer.filterMode = FilterMode.Point; changed = true; }
                if (importer.textureCompression != TextureImporterCompression.Uncompressed) { importer.textureCompression = TextureImporterCompression.Uncompressed; changed = true; }
                if (importer.mipmapEnabled) { importer.mipmapEnabled = false; changed = true; }
                if (importer.alphaIsTransparency == false) { importer.alphaIsTransparency = true; changed = true; }
                if (changed) importer.SaveAndReimport();

                var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
                if (sprite == null) continue;
                var prefabPath = OutputFolder + "/" + pair.Key + ".prefab";
                var existing = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
                var existingRenderer = existing != null ? existing.GetComponent<SpriteRenderer>() : null;
                if (existingRenderer != null && existingRenderer.sprite == sprite) continue;

                var visual = new GameObject(pair.Key);
                var renderer = visual.AddComponent<SpriteRenderer>();
                renderer.sprite = sprite;
                renderer.color = Color.white;
                visual.AddComponent<LegacySpriteBillboard>();
                PrefabUtility.SaveAsPrefabAsset(visual, prefabPath);
                UnityEngine.Object.DestroyImmediate(visual);
                imported++;
            }
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            if (imported > 0) UnityEngine.Debug.Log("WildForge imported or refreshed " + imported + " original 3D billboard prefabs from WildForge-Survival v1.0.0.3.3.");
        }

        private static void TryInitializeSubmodule()
        {
            try
            {
                var projectRoot = Directory.GetParent(Application.dataPath).FullName;
                var start = new ProcessStartInfo
                {
                    FileName = "git",
                    Arguments = "submodule update --init --recursive",
                    WorkingDirectory = projectRoot,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };
                using (var process = Process.Start(start))
                {
                    if (process == null) return;
                    if (!process.WaitForExit(120000))
                    {
                        process.Kill();
                        UnityEngine.Debug.LogWarning("WildForge legacy art checkout timed out.");
                        return;
                    }
                    if (process.ExitCode != 0)
                        UnityEngine.Debug.LogWarning("WildForge legacy art checkout failed: " + process.StandardError.ReadToEnd());
                }
            }
            catch (Exception exception)
            {
                UnityEngine.Debug.LogWarning("WildForge could not initialize the original art submodule automatically: " + exception.Message);
            }
        }
    }
}
