using System;
using System.Collections.Generic;
using UnityEngine;

namespace WildForge.World
{
    public enum SurfaceBiomeId
    {
        Forest, DenseForest, PineForest, BirchForest, OakForest, Meadow, Plains, Savanna,
        Desert, Tundra, Snowfield, Mountains, Swamp, Jungle, BambooForest, AutumnForest,
        FlowerFields, VolcanicWastes, CrystalGrove, MushroomWoods, AncientRuins, Ashlands,
        FrozenWastes, Oasis
    }

    [CreateAssetMenu(menuName = "WildForge/World/Biome Definition", fileName = "Biome_")]
    public sealed class BiomeDefinition : ScriptableObject
    {
        [SerializeField] private SurfaceBiomeId id;
        [SerializeField] private string displayName;
        [SerializeField, Min(0f)] private float selectionWeight = 1f;
        [SerializeField] private Vector2 temperatureRange = new Vector2(0.2f, 0.8f);
        [SerializeField] private Vector2 moistureRange = new Vector2(0.2f, 0.8f);
        [SerializeField, Min(-100f)] private float minimumElevation = -100f;
        [SerializeField] private Color mapColor = Color.green;

        public SurfaceBiomeId Id => id;
        public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? id.ToString() : displayName;
        public float SelectionWeight => Mathf.Max(0f, selectionWeight);
        public Vector2 TemperatureRange => temperatureRange;
        public Vector2 MoistureRange => moistureRange;
        public float MinimumElevation => minimumElevation;
        public Color MapColor => mapColor;

        internal void ConfigureRuntime(SurfaceBiomeId biomeId, Vector2 temperature, Vector2 moisture, float minElevation, float weight, Color color)
        {
            id = biomeId;
            displayName = biomeId.ToString();
            temperatureRange = temperature;
            moistureRange = moisture;
            minimumElevation = minElevation;
            selectionWeight = weight;
            mapColor = color;
        }

        public bool Matches(float temperature, float moisture, float elevation)
        {
            return elevation >= minimumElevation
                && temperature >= temperatureRange.x && temperature <= temperatureRange.y
                && moisture >= moistureRange.x && moisture <= moistureRange.y;
        }
    }

    [CreateAssetMenu(menuName = "WildForge/World/Biome Catalog", fileName = "BiomeCatalog")]
    public sealed class BiomeCatalog : ScriptableObject
    {
        [SerializeField] private List<BiomeDefinition> surfaceBiomes = new List<BiomeDefinition>();
        [NonSerialized] private bool _ownsRuntimeDefinitions;
        public IReadOnlyList<BiomeDefinition> SurfaceBiomes => surfaceBiomes;

        public static BiomeCatalog CreateRuntimeDefaults()
        {
            var catalog = CreateInstance<BiomeCatalog>();
            catalog.name = "Runtime Biome Catalog";
            catalog.hideFlags = HideFlags.DontSave;
            catalog._ownsRuntimeDefinitions = true;
            catalog.surfaceBiomes = new List<BiomeDefinition>();
            foreach (SurfaceBiomeId id in Enum.GetValues(typeof(SurfaceBiomeId)))
            {
                Vector2 temperature;
                Vector2 moisture;
                float elevation = -100f;
                float weight = 1f;
                Color color;
                GetDefaults(id, out temperature, out moisture, out elevation, out weight, out color);
                var definition = CreateInstance<BiomeDefinition>();
                definition.name = "RuntimeBiome_" + id;
                definition.hideFlags = HideFlags.DontSave;
                definition.ConfigureRuntime(id, temperature, moisture, elevation, weight, color);
                catalog.surfaceBiomes.Add(definition);
            }
            return catalog;
        }

        private static void GetDefaults(SurfaceBiomeId id, out Vector2 temperature, out Vector2 moisture, out float elevation, out float weight, out Color color)
        {
            temperature = new Vector2(0.25f, 0.8f);
            moisture = new Vector2(0.2f, 0.8f);
            elevation = -100f;
            weight = 1f;
            color = new Color(0.34f, 0.48f, 0.27f);
            switch (id)
            {
                case SurfaceBiomeId.Forest: temperature = new Vector2(0.3f, 0.78f); moisture = new Vector2(0.35f, 0.82f); color = new Color(0.25f, 0.43f, 0.20f); break;
                case SurfaceBiomeId.DenseForest: temperature = new Vector2(0.35f, 0.72f); moisture = new Vector2(0.65f, 1f); weight = 0.55f; color = new Color(0.12f, 0.31f, 0.17f); break;
                case SurfaceBiomeId.PineForest: temperature = new Vector2(0.08f, 0.48f); moisture = new Vector2(0.25f, 0.85f); color = new Color(0.16f, 0.34f, 0.25f); break;
                case SurfaceBiomeId.BirchForest: temperature = new Vector2(0.22f, 0.62f); moisture = new Vector2(0.3f, 0.75f); color = new Color(0.48f, 0.58f, 0.31f); break;
                case SurfaceBiomeId.OakForest: temperature = new Vector2(0.42f, 0.82f); moisture = new Vector2(0.25f, 0.7f); color = new Color(0.34f, 0.43f, 0.18f); break;
                case SurfaceBiomeId.Meadow: temperature = new Vector2(0.25f, 0.85f); moisture = new Vector2(0.25f, 0.7f); weight = 0.8f; color = new Color(0.48f, 0.62f, 0.29f); break;
                case SurfaceBiomeId.Plains: temperature = new Vector2(0.25f, 0.85f); moisture = new Vector2(0.08f, 0.55f); color = new Color(0.57f, 0.59f, 0.30f); break;
                case SurfaceBiomeId.Savanna: temperature = new Vector2(0.62f, 1f); moisture = new Vector2(0.08f, 0.48f); color = new Color(0.67f, 0.57f, 0.25f); break;
                case SurfaceBiomeId.Desert: temperature = new Vector2(0.68f, 1f); moisture = new Vector2(0f, 0.25f); color = new Color(0.76f, 0.62f, 0.37f); break;
                case SurfaceBiomeId.Tundra: temperature = new Vector2(0f, 0.32f); moisture = new Vector2(0.18f, 0.75f); color = new Color(0.48f, 0.55f, 0.49f); break;
                case SurfaceBiomeId.Snowfield: temperature = new Vector2(0f, 0.24f); moisture = new Vector2(0.35f, 1f); color = new Color(0.78f, 0.84f, 0.86f); break;
                case SurfaceBiomeId.Mountains: temperature = new Vector2(0f, 1f); moisture = new Vector2(0f, 1f); elevation = 1.7f; weight = 1.8f; color = new Color(0.43f, 0.45f, 0.43f); break;
                case SurfaceBiomeId.Swamp: temperature = new Vector2(0.38f, 0.82f); moisture = new Vector2(0.76f, 1f); color = new Color(0.25f, 0.36f, 0.22f); break;
                case SurfaceBiomeId.Jungle: temperature = new Vector2(0.68f, 1f); moisture = new Vector2(0.68f, 1f); color = new Color(0.10f, 0.37f, 0.18f); break;
                case SurfaceBiomeId.BambooForest: temperature = new Vector2(0.55f, 0.92f); moisture = new Vector2(0.62f, 1f); weight = 0.45f; color = new Color(0.39f, 0.59f, 0.22f); break;
                case SurfaceBiomeId.AutumnForest: temperature = new Vector2(0.22f, 0.62f); moisture = new Vector2(0.28f, 0.72f); weight = 0.5f; color = new Color(0.68f, 0.34f, 0.12f); break;
                case SurfaceBiomeId.FlowerFields: temperature = new Vector2(0.35f, 0.82f); moisture = new Vector2(0.42f, 0.9f); weight = 0.35f; color = new Color(0.63f, 0.48f, 0.52f); break;
                case SurfaceBiomeId.VolcanicWastes: temperature = new Vector2(0.68f, 1f); moisture = new Vector2(0f, 0.48f); elevation = 0.8f; weight = 0.12f; color = new Color(0.29f, 0.19f, 0.17f); break;
                case SurfaceBiomeId.CrystalGrove: temperature = new Vector2(0.12f, 0.65f); moisture = new Vector2(0.2f, 0.78f); elevation = 0.4f; weight = 0.12f; color = new Color(0.35f, 0.63f, 0.72f); break;
                case SurfaceBiomeId.MushroomWoods: temperature = new Vector2(0.18f, 0.68f); moisture = new Vector2(0.72f, 1f); weight = 0.3f; color = new Color(0.43f, 0.31f, 0.42f); break;
                case SurfaceBiomeId.AncientRuins: temperature = new Vector2(0.25f, 0.82f); moisture = new Vector2(0.18f, 0.82f); elevation = 0.5f; weight = 0.08f; color = new Color(0.48f, 0.45f, 0.37f); break;
                case SurfaceBiomeId.Ashlands: temperature = new Vector2(0.42f, 1f); moisture = new Vector2(0f, 0.42f); elevation = 0.4f; weight = 0.12f; color = new Color(0.34f, 0.31f, 0.29f); break;
                case SurfaceBiomeId.FrozenWastes: temperature = new Vector2(0f, 0.18f); moisture = new Vector2(0f, 0.42f); weight = 0.35f; color = new Color(0.59f, 0.68f, 0.75f); break;
                case SurfaceBiomeId.Oasis: temperature = new Vector2(0.72f, 1f); moisture = new Vector2(0.12f, 0.42f); weight = 0.08f; color = new Color(0.23f, 0.55f, 0.34f); break;
            }
        }

        public bool Validate(out string error)
        {
            var ids = new HashSet<SurfaceBiomeId>();
            foreach (var biome in surfaceBiomes)
            {
                if (biome == null) { error = "Biome catalog contains an empty entry."; return false; }
                if (!ids.Add(biome.Id)) { error = "Biome catalog contains duplicate id: " + biome.Id; return false; }
            }
            if (surfaceBiomes.Count == 0) { error = "Biome catalog has no surface biomes."; return false; }
            error = null;
            return true;
        }

        public BiomeDefinition Select(float temperature, float moisture, float elevation, int worldSeed, int sampleX, int sampleZ)
        {
            float totalWeight = 0f;
            var candidates = new List<BiomeDefinition>();
            foreach (var biome in surfaceBiomes)
            {
                if (biome == null || !biome.Matches(temperature, moisture, elevation) || biome.SelectionWeight <= 0f) continue;
                candidates.Add(biome);
                totalWeight += biome.SelectionWeight;
            }
            if (candidates.Count == 0) return null;
            uint hash = unchecked((uint)worldSeed);
            hash = Mix(hash ^ unchecked((uint)sampleX));
            hash = Mix(hash ^ unchecked((uint)sampleZ));
            float roll = (hash / (float)uint.MaxValue) * totalWeight;
            foreach (var candidate in candidates)
            {
                roll -= candidate.SelectionWeight;
                if (roll <= 0f) return candidate;
            }
            return candidates[candidates.Count - 1];
        }

        private static uint Mix(uint value)
        {
            value ^= value >> 16; value *= 0x7feb352d;
            value ^= value >> 15; value *= 0x846ca68b;
            value ^= value >> 16;
            return value;
        }

        private void OnDestroy()
        {
            if (!_ownsRuntimeDefinitions || surfaceBiomes == null) return;
            foreach (var biome in surfaceBiomes)
                if (biome != null) Destroy(biome);
        }
    }
}