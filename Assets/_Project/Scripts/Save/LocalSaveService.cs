using System;
using System.IO;
using UnityEngine;
using WildForge.Items;

namespace WildForge.Save
{
    [Serializable]
    public sealed class PlayerSaveData
    {
        public int schemaVersion = 1;
        public string worldId = "default-world";
        public Vector3 playerPosition;
        public InventorySnapshot inventory;
    }

    public static class LocalSaveService
    {
        private const int CurrentSchemaVersion = 1;
        private static string SavePath => Path.Combine(Application.persistentDataPath, "wildforge_world_01.json");

        public static bool Save(Transform player, PlayerInventory inventory, string worldId = "default-world")
        {
            if (player == null || inventory == null) return false;
            try
            {
                var data = new PlayerSaveData { schemaVersion = CurrentSchemaVersion, worldId = worldId, playerPosition = player.position, inventory = inventory.Capture() };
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

        public static bool Load(Transform player, PlayerInventory inventory)
        {
            if (player == null || inventory == null || !File.Exists(SavePath)) return false;
            try
            {
                var data = JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(SavePath));
                if (data == null || data.schemaVersion > CurrentSchemaVersion) return false;
                player.position = data.playerPosition;
                inventory.Restore(data.inventory);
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