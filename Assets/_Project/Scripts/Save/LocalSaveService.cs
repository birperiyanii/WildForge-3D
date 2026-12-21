using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using WildForge.Items;
using WildForge.Crafting;
using WildForge.Survival;
using WildForge.World;
using WildForge.Farming;

namespace WildForge.Save
{
    [Serializable]
    public sealed class PlayerSaveData
    {
        public int schemaVersion = 7;
        public string worldId = "default-world";
        public Vector3 playerPosition;
        public InventorySnapshot inventory;
        public SurvivalSnapshot survival;
        public WorldClockSnapshot worldClock;
        public int worldSeed;
        public List<string> depletedWorldResources = new List<string>();
        public List<ResourceRegrowSnapshot> resourceRegrowth = new List<ResourceRegrowSnapshot>();
        public CraftingSnapshot crafting;
        public FarmingSnapshot farming;
    }

    public static class LocalSaveService
    {
        private const int CurrentSchemaVersion = 7;
        private static string SavePath => Path.Combine(Application.persistentDataPath, "wildforge_world_01.json");
        private static string BackupPath => SavePath + ".bak";
        private static string TemporaryPath => SavePath + ".tmp";

        public static bool Save(Transform player, PlayerInventory inventory, string worldId = "default-world", SurvivalVitals vitals = null, WorldClock clock = null, WorldStreamer streamer = null)
        {
            if (player == null || inventory == null) return false;
            try
            {
                var data = new PlayerSaveData
                {
                    schemaVersion = CurrentSchemaVersion,
                    worldId = worldId,
                    playerPosition = player.position,
                    inventory = inventory.Capture(),
                    survival = vitals != null ? vitals.Capture() : null,
                    worldClock = clock != null ? clock.Capture() : null,
                    worldSeed = streamer != null ? streamer.worldSeed : 0,
                    depletedWorldResources = streamer != null ? streamer.CaptureDepletedResources() : new List<string>(),
                    resourceRegrowth = streamer != null ? streamer.CaptureResourceRegrowth() : new List<ResourceRegrowSnapshot>(),
                    crafting = player.GetComponent<PlayerCrafting>() != null ? player.GetComponent<PlayerCrafting>().Capture() : null,
                    farming = player.GetComponent<FarmingSystem>() != null ? player.GetComponent<FarmingSystem>().Capture() : null
                };
                File.WriteAllText(TemporaryPath, JsonUtility.ToJson(data, true));
                if (File.Exists(SavePath)) File.Copy(SavePath, BackupPath, true);
                if (File.Exists(SavePath)) File.Delete(SavePath);
                File.Move(TemporaryPath, SavePath);
                if (File.Exists(BackupPath)) File.Delete(BackupPath);
                return true;
            }
            catch (Exception exception)
            {
                try
                {
                    if (!File.Exists(SavePath) && File.Exists(BackupPath))
                        File.Copy(BackupPath, SavePath, true);
                }
                catch (Exception recoveryException)
                {
                    Debug.LogError($"WildForge save recovery failed: {recoveryException.Message}");
                }
                Debug.LogError($"WildForge save failed: {exception.Message}");
                return false;
            }
        }

        public static bool Load(Transform player, PlayerInventory inventory, SurvivalVitals vitals = null, WorldClock clock = null, WorldStreamer streamer = null)
        {
            if (player == null || inventory == null) return false;
            var candidates = new[] { SavePath, BackupPath };
            foreach (var candidate in candidates)
            {
                if (!File.Exists(candidate)) continue;
                try
                {
                    var data = JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(candidate));
                    if (data == null || data.schemaVersion < 1 || data.schemaVersion > CurrentSchemaVersion)
                        continue;
                    if (float.IsNaN(data.playerPosition.x) || float.IsInfinity(data.playerPosition.x) ||
                        float.IsNaN(data.playerPosition.y) || float.IsInfinity(data.playerPosition.y) ||
                        float.IsNaN(data.playerPosition.z) || float.IsInfinity(data.playerPosition.z))
                        continue;

                    player.position = data.playerPosition;
                    inventory.Restore(data.inventory);
                    var crafting = player.GetComponent<PlayerCrafting>();
                    if (crafting != null) crafting.Restore(data.crafting);
                    var farming = player.GetComponent<FarmingSystem>();
                    if (farming != null) farming.Restore(data.farming);
                    if (vitals != null) vitals.Restore(data.survival);
                    if (clock != null) clock.Restore(data.worldClock);
                    if (streamer != null)
                    {
                        if (data.worldSeed != 0) streamer.SetWorldSeed(data.worldSeed);
                        streamer.RestoreDepletedResources(data.depletedWorldResources);
                        streamer.RestoreResourceRegrowth(data.resourceRegrowth);
                    }
                    if (candidate == BackupPath && !File.Exists(SavePath))
                        File.Copy(BackupPath, SavePath, true);
                    return true;
                }
                catch (Exception exception)
                {
                    Debug.LogWarning($"WildForge could not load save candidate '{candidate}': {exception.Message}");
                }
            }
            return false;
        }
    }
}
