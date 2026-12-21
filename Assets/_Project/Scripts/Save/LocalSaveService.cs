using System;
using System.IO;
using UnityEngine;
using WildForge.Items;
using WildForge.Survival;
using WildForge.World;

namespace WildForge.Save
{
    [Serializable]
    public sealed class PlayerSaveData
    {
        public int schemaVersion = 3;
        public string worldId = "default-world";
        public Vector3 playerPosition;
        public InventorySnapshot inventory;
        public SurvivalSnapshot survival;
        public WorldClockSnapshot worldClock;
    }

    public static class LocalSaveService
    {
        private const int CurrentSchemaVersion = 3;
        private static string SavePath => Path.Combine(Application.persistentDataPath, "wildforge_world_01.json");

        public static bool Save(Transform player, PlayerInventory inventory, string worldId = "default-world", SurvivalVitals vitals = null, WorldClock clock = null)
        {
            if (player == null || inventory == null) return false;
            try
            {
                var data = new PlayerSaveData { schemaVersion = CurrentSchemaVersion, worldId = worldId, playerPosition = player.position, inventory = inventory.Capture(), survival = vitals != null ? vitals.Capture() : null, worldClock = clock != null ? clock.Capture() : null };
                var temporaryPath = SavePath + ".tmp";
                File.WriteAllText(temporaryPath, JsonUtility.ToJson(data, true));
                if (File.Exists(SavePath)) File.Delete(SavePath);
                File.Move(temporaryPath, SavePath);
                return true;
            }
            catch (Exception exception)
            {
                Debug.LogError($"WildForge save failed: {exception.Message}");
                return false;
            }
        }

        public static bool Load(Transform player, PlayerInventory inventory, SurvivalVitals vitals = null, WorldClock clock = null)
        {
            if (player == null || inventory == null || !File.Exists(SavePath)) return false;
            try
            {
                var data = JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(SavePath));
                if (data == null || data.schemaVersion > CurrentSchemaVersion) return false;
                player.position = data.playerPosition;
                inventory.Restore(data.inventory);
                if (vitals != null) vitals.Restore(data.survival);
                if (clock != null) clock.Restore(data.worldClock);
                return true;
            }
            catch (Exception exception)
            {
                Debug.LogError($"WildForge load failed: {exception.Message}");
                return false;
            }
        }
    }
}