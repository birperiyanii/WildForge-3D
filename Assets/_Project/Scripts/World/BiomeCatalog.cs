using System;
using System.Collections.Generic;
using UnityEngine;

namespace WildForge.World
{
    public enum SurfaceBiomeId
    {
        Forest,
        DenseForest,
        PineForest,
        BirchForest,
        OakForest,
        Meadow,
        Plains,
        Savanna,
        Desert,
        Tundra,
        Snowfield,
        Mountains,
        Swamp,
        Jungle,
        BambooForest,
        AutumnForest,
        FlowerFields,
        VolcanicWastes,
        CrystalGrove,
        MushroomWoods,
        AncientRuins,
        Ashlands,
        FrozenWastes,
        Oasis
    }

    [CreateAssetMenu(menuName = "WildForge/World/Biome Definition", fileName = "Biome_")]
    public sealed class BiomeDefinition : ScriptableObject
    {
        [SerializeField] private SurfaceBiomeId id;
        [SerializeField] private string displayName;
        [SerializeField, Min(0f)] private float selectionWeight = 1f;
        [SerializeField] private Vector2 temperatureRange = new Vector2(0.2f, 0.8f);
        [SerializeField] private Vector2 moistureRange = new Vector2(0.2f, 0.8f);
        [SerializeField, Min(0f)] private float minimumElevation;
        [SerializeField] private Color mapColor = Color.green;

        public SurfaceBiomeId Id => id;
        public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? id.ToString() : displayName;
        public float SelectionWeight => Mathf.Max(0f, selectionWeight);
        public Vector2 TemperatureRange => temperatureRange;
        public Vector2 MoistureRange => moistureRange;
        public float MinimumElevation => minimumElevation;
        public Color MapColor => mapColor;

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

        public IReadOnlyList<BiomeDefinition> SurfaceBiomes => surfaceBiomes;

        public bool Validate(out string error)
        {
            var ids = new HashSet<SurfaceBiomeId>();
            foreach (var biome in surfaceBiomes)
            {
                if (biome == null)
                {
                    error = "Biome catalog contains an empty entry.";
                    return false;
                }

                if (!ids.Add(biome.Id))
                {
                    error = "Biome catalog contains duplicate id: " + biome.Id;
                    return false;
                }
            }

            if (surfaceBiomes.Count == 0)
            {
                error = "Biome catalog has no surface biomes.";
                return false;
            }

            error = null;
            return true;
        }

        public BiomeDefinition Select(float temperature, float moisture, float elevation, int worldSeed, int sampleX, int sampleZ)
        {
            float totalWeight = 0f;
            var candidates = new List<BiomeDefinition>();

            foreach (var biome in surfaceBiomes)
            {
                if (biome == null || !biome.Matches(temperature, moisture, elevation) || biome.SelectionWeight <= 0f)
                    continue;

                candidates.Add(biome);
                totalWeight += biome.SelectionWeight;
            }

            if (candidates.Count == 0)
                return null;

            uint hash = unchecked((uint)worldSeed);
            hash = Mix(hash ^ unchecked((uint)sampleX));
            hash = Mix(hash ^ unchecked((uint)sampleZ));
            float roll = (hash / (float)uint.MaxValue) * totalWeight;

            foreach (var candidate in candidates)
            {
                roll -= candidate.SelectionWeight;
                if (roll <= 0f)
                    return candidate;
            }

            return candidates[candidates.Count - 1];
        }

        private static uint Mix(uint value)
        {
            value ^= value >> 16;
            value *= 0x7feb352d;
            value ^= value >> 15;
            value *= 0x846ca68b;
            value ^= value >> 16;
            return value;
        }
    }
}
