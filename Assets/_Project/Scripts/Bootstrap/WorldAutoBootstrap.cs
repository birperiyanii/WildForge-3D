using System;
using UnityEngine;
using WildForge.Interaction;
using WildForge.Input;
using WildForge.Crafting;
using WildForge.Items;
using WildForge.Player;
using WildForge.World;
using WildForge.Save;
using WildForge.Survival;
using WildForge.UI;
using WildForge.Farming;
using WildForge.Ecology;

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
            var player = CreatePlayer(clock);
            var streamer = new GameObject("WorldStreamer").AddComponent<WorldStreamer>();
            streamer.target = player.transform;
            streamer.worldClock = clock;
            streamer.SetWorldSeed(Guid.NewGuid().GetHashCode());
            var wildlife = new GameObject("WildlifeSystem").AddComponent<WildlifeSystem>();
            wildlife.player = player.transform;
            wildlife.playerVitals = player.GetComponent<SurvivalVitals>();
            wildlife.world = streamer;
            LocalSaveService.Load(player.transform, player.GetComponent<PlayerInventory>(), player.GetComponent<SurvivalVitals>(), clock, streamer);
        }

        private static GameObject CreatePlayer(WorldClock clock)
        {
            var player = new GameObject("Player");
            player.tag = "Player";
            player.layer = 2;
            player.transform.position = new Vector3(0f, 8f, 0f);
            PlayerVisual.Build(player.transform);
            var controller = player.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = 0.35f;
            controller.center = Vector3.up * 0.9f;
            player.AddComponent<PlayerInventory>();
            var crafting = player.AddComponent<PlayerCrafting>();
            crafting.inventory = player.GetComponent<PlayerInventory>();
            player.AddComponent<SurvivalVitals>();
            var farming = player.AddComponent<FarmingSystem>();
            farming.inventory = player.GetComponent<PlayerInventory>();
            farming.clock = clock;
            player.AddComponent<PrototypeGameHud>();
            var motor = player.AddComponent<PlayerMotorCamera>();
            player.AddComponent<MobileTouchControls>();
            var interaction = player.AddComponent<PlayerInteraction>();
            interaction.viewCamera = motor.playerCamera;
            interaction.inventory = player.GetComponent<PlayerInventory>();
            interaction.vitals = player.GetComponent<SurvivalVitals>();
            return player;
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