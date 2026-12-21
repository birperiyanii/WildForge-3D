using System;
using UnityEngine;
using WildForge.Interaction;
using WildForge.Input;
using WildForge.Items;
using WildForge.Player;
using WildForge.World;
using WildForge.Save;
using WildForge.Survival;
using WildForge.UI;

namespace WildForge.Bootstrap
{
    public sealed class WorldAutoBootstrap : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureWorldExists()
        {
            if (FindFirstObjectByType<WorldAutoBootstrap>() != null) return;
            new GameObject("WildForge_RuntimeBootstrap").AddComponent<WorldAutoBootstrap>();
        }

        private void Start()
        {
            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 0;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;

            var sun = CreateLighting();
            var clock = new GameObject("WorldClock").AddComponent<WorldClock>();
            clock.sun = sun;
            var player = CreatePlayer();
            var streamer = new GameObject("WorldStreamer").AddComponent<WorldStreamer>();
            streamer.target = player.transform;
            streamer.worldSeed = Guid.NewGuid().GetHashCode();
            LocalSaveService.Load(player.transform, player.GetComponent<PlayerInventory>(), player.GetComponent<SurvivalVitals>(), clock, streamer);
            CreateResourceNode(streamer, new Vector2(3f, 5f), "Tree", "wood", 4, new Color(0.25f, 0.48f, 0.18f));
            CreateResourceNode(streamer, new Vector2(-3f, 4f), "Stone Deposit", "stone", 3, new Color(0.42f, 0.43f, 0.46f));
            CreateConsumableNode(streamer, new Vector2(5f, -2f), "Berry Bush", new Color(0.55f, 0.16f, 0.24f), 18f, 4f);
            CreateConsumableNode(streamer, new Vector2(-5f, -3f), "Fresh Water", new Color(0.12f, 0.48f, 0.72f), 0f, 28f);
        }

        private static GameObject CreatePlayer()
        {
            var player = new GameObject("Player");
            player.tag = "Player";
            player.layer = 2;
            player.transform.position = new Vector3(0f, 8f, 0f);
            var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "Body";
            body.layer = 2;
            body.transform.SetParent(player.transform, false);
            body.transform.localPosition = Vector3.up;
            Destroy(body.GetComponent<Collider>());
            var controller = player.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = 0.35f;
            controller.center = Vector3.up * 0.9f;
            player.AddComponent<PlayerInventory>();
            player.AddComponent<SurvivalVitals>();
            player.AddComponent<PrototypeGameHud>();
            var motor = player.AddComponent<PlayerMotorCamera>();
            player.AddComponent<MobileTouchControls>();
            var interaction = player.AddComponent<PlayerInteraction>();
            interaction.viewCamera = motor.playerCamera;
            interaction.inventory = player.GetComponent<PlayerInventory>();
            interaction.vitals = player.GetComponent<SurvivalVitals>();
            return player;
        }

        private static void CreateResourceNode(WorldStreamer streamer, Vector2 xz, string label, string itemId, int yield, Color color)
        {
            var node = GameObject.CreatePrimitive(label == "Tree" ? PrimitiveType.Cylinder : PrimitiveType.Sphere);
            node.name = label;
            var isTree = label == "Tree";
            var scale = isTree ? new Vector3(0.9f, 2.2f, 0.9f) : Vector3.one * 1.4f;
            var surface = streamer.GetSurfaceHeight(xz.x, xz.y);
            node.transform.position = new Vector3(xz.x, surface + (isTree ? 2.2f : 0.7f), xz.y);
            node.transform.localScale = scale;
            var shader = UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline == null
                ? Shader.Find("Standard")
                : Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            node.GetComponent<Renderer>().material = new Material(shader) { color = color };
            var harvestable = node.AddComponent<HarvestableNode>();
            harvestable.itemId = itemId;
            harvestable.yield = yield;
            harvestable.hitsRequired = 3;
            harvestable.displayName = label;
        }

        private static void CreateConsumableNode(WorldStreamer streamer, Vector2 xz, string label, Color color, float nutrition, float hydration)
        {
            var node = GameObject.CreatePrimitive(label == "Berry Bush" ? PrimitiveType.Sphere : PrimitiveType.Cylinder);
            node.name = label;
            var isBush = label == "Berry Bush";
            node.transform.localScale = isBush ? new Vector3(1.25f, 0.85f, 1.25f) : new Vector3(1.1f, 0.22f, 1.1f);
            var surface = streamer.GetSurfaceHeight(xz.x, xz.y);
            node.transform.position = new Vector3(xz.x, surface + (isBush ? 0.85f : 0.18f), xz.y);
            var shader = UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline == null
                ? Shader.Find("Standard")
                : Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            node.GetComponent<Renderer>().material = new Material(shader) { color = color };
            var consumable = node.AddComponent<ConsumableNode>();
            consumable.displayName = label;
            consumable.nutrition = nutrition;
            consumable.hydration = hydration;
            consumable.usesRemaining = 5;
        }

        private static Light CreateLighting()
        {
            var lightObject = new GameObject("Directional Light");
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.15f;
            lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            RenderSettings.ambientLight = new Color(0.55f, 0.58f, 0.62f);
            return light;
        }

        private float _autosaveTimer;

        private void Update()
        {
            _autosaveTimer += Time.unscaledDeltaTime;
            if (_autosaveTimer < 30f) return;
            _autosaveTimer = 0f;
            SaveCurrent();
        }

        private void OnApplicationPause(bool paused) { if (paused) SaveCurrent(); }
        private void OnApplicationQuit() => SaveCurrent();

        private void SaveCurrent()
        {
            var player = GameObject.FindWithTag("Player");
            if (player == null) return;
            var clock = FindFirstObjectByType<WorldClock>();
            LocalSaveService.Save(player.transform, player.GetComponent<PlayerInventory>(), "default-world", player.GetComponent<SurvivalVitals>(), clock, FindFirstObjectByType<WorldStreamer>());
        }
    }
}