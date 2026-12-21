using System;
using System.Collections.Generic;

namespace WildForge.World
{
    // Port of WildForge-Survival v1.0.0.3.3 game/biomes.py.
    // Probabilities are per source-world tile, not hand-authored per Unity chunk.
    public enum LegacyGroundType
    {
        DeepWater, Water, Ice, Lava, Mountain, Cliff, Grass, Forest, Meadow, Leaves, Moss, Snow, Dune, Dry, Mud, Marsh, Jungle,
        Rocky, Sand, Basalt, Ash, Mycelium, AncientFloor
    }

    public readonly struct LegacyFloraRule
    {
        public readonly SurfaceBiomeId Biome;
        public readonly LegacyGroundType Ground;
        public readonly string Kind;
        public readonly float Probability;

        public LegacyFloraRule(SurfaceBiomeId biome, LegacyGroundType ground, string kind, float probability)
        {
            Biome = biome;
            Ground = ground;
            Kind = kind;
            Probability = probability;
        }
    }

    public static class LegacyBiomeContentCatalog
    {
        private static readonly LegacyFloraRule[] Rules =
        {
            // Green Forest
            new(SurfaceBiomeId.GreenForest, LegacyGroundType.Forest,"tree",.15f), new(SurfaceBiomeId.GreenForest, LegacyGroundType.Forest,"bush",.03f),
            new(SurfaceBiomeId.GreenForest, LegacyGroundType.Forest,"mushroom",.016f), new(SurfaceBiomeId.GreenForest, LegacyGroundType.Forest,"tall_grass",.044f),
            new(SurfaceBiomeId.GreenForest, LegacyGroundType.Forest,"rock",.01f), new(SurfaceBiomeId.GreenForest, LegacyGroundType.Forest,"pebble",.008f),
            new(SurfaceBiomeId.GreenForest, LegacyGroundType.Grass,"tree",.03f), new(SurfaceBiomeId.GreenForest, LegacyGroundType.Grass,"bush",.022f),
            new(SurfaceBiomeId.GreenForest, LegacyGroundType.Grass,"tall_grass",.058f), new(SurfaceBiomeId.GreenForest, LegacyGroundType.Grass,"rock",.012f),
            new(SurfaceBiomeId.GreenForest, LegacyGroundType.Grass,"mushroom",.003f), new(SurfaceBiomeId.GreenForest, LegacyGroundType.Grass,"pebble",.012f),

            // Meadow
            new(SurfaceBiomeId.Meadow, LegacyGroundType.Meadow,"flower_red",.035f), new(SurfaceBiomeId.Meadow, LegacyGroundType.Meadow,"flower_yellow",.035f),
            new(SurfaceBiomeId.Meadow, LegacyGroundType.Meadow,"flower_blue",.03f), new(SurfaceBiomeId.Meadow, LegacyGroundType.Meadow,"tall_grass",.085f),
            new(SurfaceBiomeId.Meadow, LegacyGroundType.Meadow,"tree",.01f), new(SurfaceBiomeId.Meadow, LegacyGroundType.Meadow,"bush",.016f),
            new(SurfaceBiomeId.Meadow, LegacyGroundType.Meadow,"pebble",.008f), new(SurfaceBiomeId.Meadow, LegacyGroundType.Meadow,"rock",.004f),

            // Dense Forest
            new(SurfaceBiomeId.DenseForest, LegacyGroundType.Forest,"oak",.13f), new(SurfaceBiomeId.DenseForest, LegacyGroundType.Forest,"beech",.09f),
            new(SurfaceBiomeId.DenseForest, LegacyGroundType.Forest,"tree",.03f), new(SurfaceBiomeId.DenseForest, LegacyGroundType.Forest,"fern",.08f),
            new(SurfaceBiomeId.DenseForest, LegacyGroundType.Forest,"mushroom",.03f), new(SurfaceBiomeId.DenseForest, LegacyGroundType.Forest,"bush",.02f),
            new(SurfaceBiomeId.DenseForest, LegacyGroundType.Forest,"fallen_log",.008f), new(SurfaceBiomeId.DenseForest, LegacyGroundType.Forest,"rock",.008f),
            new(SurfaceBiomeId.DenseForest, LegacyGroundType.Moss,"oak",.08f), new(SurfaceBiomeId.DenseForest, LegacyGroundType.Moss,"beech",.06f),
            new(SurfaceBiomeId.DenseForest, LegacyGroundType.Moss,"fern",.1f), new(SurfaceBiomeId.DenseForest, LegacyGroundType.Moss,"moss_patch",.07f),
            new(SurfaceBiomeId.DenseForest, LegacyGroundType.Moss,"mushroom",.04f), new(SurfaceBiomeId.DenseForest, LegacyGroundType.Moss,"fallen_log",.01f),

            // Autumn Forest
            new(SurfaceBiomeId.AutumnForest, LegacyGroundType.Leaves,"maple_red",.065f), new(SurfaceBiomeId.AutumnForest, LegacyGroundType.Leaves,"maple_orange",.06f),
            new(SurfaceBiomeId.AutumnForest, LegacyGroundType.Leaves,"birch_yellow",.05f), new(SurfaceBiomeId.AutumnForest, LegacyGroundType.Leaves,"leaf_pile",.045f),
            new(SurfaceBiomeId.AutumnForest, LegacyGroundType.Leaves,"mushroom",.025f), new(SurfaceBiomeId.AutumnForest, LegacyGroundType.Leaves,"bush",.02f),
            new(SurfaceBiomeId.AutumnForest, LegacyGroundType.Leaves,"tall_grass",.025f), new(SurfaceBiomeId.AutumnForest, LegacyGroundType.Leaves,"fallen_log",.006f),
            new(SurfaceBiomeId.AutumnForest, LegacyGroundType.Leaves,"rock",.01f), new(SurfaceBiomeId.AutumnForest, LegacyGroundType.Leaves,"pebble",.008f),

            // Desert
            new(SurfaceBiomeId.Desert, LegacyGroundType.Dune,"cactus",.022f), new(SurfaceBiomeId.Desert, LegacyGroundType.Dune,"dead_bush",.02f),
            new(SurfaceBiomeId.Desert, LegacyGroundType.Dune,"pebble",.01f), new(SurfaceBiomeId.Desert, LegacyGroundType.Dune,"desert_rock",.008f),
            new(SurfaceBiomeId.Desert, LegacyGroundType.Sand,"cactus",.03f), new(SurfaceBiomeId.Desert, LegacyGroundType.Sand,"dead_bush",.025f),
            new(SurfaceBiomeId.Desert, LegacyGroundType.Sand,"palm",.004f), new(SurfaceBiomeId.Desert, LegacyGroundType.Sand,"pebble",.012f),
            new(SurfaceBiomeId.Desert, LegacyGroundType.Sand,"desert_rock",.01f), new(SurfaceBiomeId.Desert, LegacyGroundType.Dry,"dead_bush",.03f),
            new(SurfaceBiomeId.Desert, LegacyGroundType.Dry,"pebble",.03f), new(SurfaceBiomeId.Desert, LegacyGroundType.Dry,"desert_rock",.02f),
            new(SurfaceBiomeId.Desert, LegacyGroundType.Dry,"dead_tree",.01f),

            // Snowy Forest and Snowy Mountains
            new(SurfaceBiomeId.SnowyForest, LegacyGroundType.Snow,"pine_snow",.1f), new(SurfaceBiomeId.SnowyForest, LegacyGroundType.Snow,"fir_snow",.07f),
            new(SurfaceBiomeId.SnowyForest, LegacyGroundType.Snow,"winter_bush",.02f), new(SurfaceBiomeId.SnowyForest, LegacyGroundType.Snow,"snow_rock",.012f),
            new(SurfaceBiomeId.SnowyForest, LegacyGroundType.Snow,"pebble",.006f), new(SurfaceBiomeId.SnowyForest, LegacyGroundType.Snow,"fallen_log",.005f),
            new(SurfaceBiomeId.SnowyForest, LegacyGroundType.Rocky,"snow_rock",.1f), new(SurfaceBiomeId.SnowyForest, LegacyGroundType.Rocky,"boulder",.05f),
            new(SurfaceBiomeId.SnowyForest, LegacyGroundType.Rocky,"pebble",.02f),

            // Swamp
            new(SurfaceBiomeId.Swamp, LegacyGroundType.Mud,"reeds",.08f), new(SurfaceBiomeId.Swamp, LegacyGroundType.Mud,"swamp_tree",.05f),
            new(SurfaceBiomeId.Swamp, LegacyGroundType.Mud,"clay_deposit",.02f), new(SurfaceBiomeId.Swamp, LegacyGroundType.Mud,"mushroom",.02f),
            new(SurfaceBiomeId.Swamp, LegacyGroundType.Mud,"fallen_log",.008f), new(SurfaceBiomeId.Swamp, LegacyGroundType.Marsh,"lily",.08f),
            new(SurfaceBiomeId.Swamp, LegacyGroundType.Marsh,"reeds",.06f), new(SurfaceBiomeId.Swamp, LegacyGroundType.Grass,"swamp_tree",.06f),
            new(SurfaceBiomeId.Swamp, LegacyGroundType.Grass,"reeds",.05f), new(SurfaceBiomeId.Swamp, LegacyGroundType.Grass,"tall_grass",.06f),
            new(SurfaceBiomeId.Swamp, LegacyGroundType.Grass,"bush",.02f),

            // Rocky Mountains
            new(SurfaceBiomeId.RockyMountains, LegacyGroundType.Rocky,"rock",.08f), new(SurfaceBiomeId.RockyMountains, LegacyGroundType.Rocky,"boulder",.05f),
            new(SurfaceBiomeId.RockyMountains, LegacyGroundType.Rocky,"mineral_rock",.015f), new(SurfaceBiomeId.RockyMountains, LegacyGroundType.Rocky,"clay_deposit",.008f),
            new(SurfaceBiomeId.RockyMountains, LegacyGroundType.Rocky,"pebble",.03f), new(SurfaceBiomeId.RockyMountains, LegacyGroundType.Rocky,"tree",.01f),

            // Tropical Forest
            new(SurfaceBiomeId.TropicalForest, LegacyGroundType.Jungle,"jungle_tree",.1f), new(SurfaceBiomeId.TropicalForest, LegacyGroundType.Jungle,"palm",.04f),
            new(SurfaceBiomeId.TropicalForest, LegacyGroundType.Jungle,"banana_tree",.025f), new(SurfaceBiomeId.TropicalForest, LegacyGroundType.Jungle,"fruit_bush",.02f),
            new(SurfaceBiomeId.TropicalForest, LegacyGroundType.Jungle,"fern",.08f), new(SurfaceBiomeId.TropicalForest, LegacyGroundType.Jungle,"poison_plant",.012f),
            new(SurfaceBiomeId.TropicalForest, LegacyGroundType.Jungle,"flower_red",.01f), new(SurfaceBiomeId.TropicalForest, LegacyGroundType.Grass,"palm",.05f),
            new(SurfaceBiomeId.TropicalForest, LegacyGroundType.Grass,"jungle_tree",.04f), new(SurfaceBiomeId.TropicalForest, LegacyGroundType.Grass,"fern",.06f),
            new(SurfaceBiomeId.TropicalForest, LegacyGroundType.Grass,"tall_grass",.06f),

            new(SurfaceBiomeId.DenseForest, LegacyGroundType.Grass,"tree",.06f), new(SurfaceBiomeId.DenseForest, LegacyGroundType.Grass,"fern",.05f),
            new(SurfaceBiomeId.DenseForest, LegacyGroundType.Grass,"tall_grass",.08f), new(SurfaceBiomeId.DenseForest, LegacyGroundType.Grass,"bush",.03f),
            new(SurfaceBiomeId.AutumnForest, LegacyGroundType.Grass,"birch_yellow",.04f), new(SurfaceBiomeId.AutumnForest, LegacyGroundType.Grass,"maple_orange",.02f),
            new(SurfaceBiomeId.AutumnForest, LegacyGroundType.Grass,"tall_grass",.07f), new(SurfaceBiomeId.AutumnForest, LegacyGroundType.Grass,"bush",.02f),
            new(SurfaceBiomeId.Desert, LegacyGroundType.Grass,"palm",.12f), new(SurfaceBiomeId.Desert, LegacyGroundType.Grass,"tall_grass",.1f),
            new(SurfaceBiomeId.Desert, LegacyGroundType.Grass,"bush",.03f),
            new(SurfaceBiomeId.RockyMountains, LegacyGroundType.Grass,"tree",.02f), new(SurfaceBiomeId.RockyMountains, LegacyGroundType.Grass,"tall_grass",.06f),
            new(SurfaceBiomeId.RockyMountains, LegacyGroundType.Grass,"rock",.03f), new(SurfaceBiomeId.RockyMountains, LegacyGroundType.Grass,"pebble",.02f),
            new(SurfaceBiomeId.RockyMountains, LegacyGroundType.Grass,"bush",.01f),
            new(SurfaceBiomeId.TropicalForest, LegacyGroundType.Grass,"palm",.05f), new(SurfaceBiomeId.TropicalForest, LegacyGroundType.Grass,"jungle_tree",.04f),
            new(SurfaceBiomeId.TropicalForest, LegacyGroundType.Grass,"fern",.06f), new(SurfaceBiomeId.TropicalForest, LegacyGroundType.Grass,"tall_grass",.06f),

            // Savanna and Tundra
            new(SurfaceBiomeId.Savanna, LegacyGroundType.Dry,"tall_grass",.09f), new(SurfaceBiomeId.Savanna, LegacyGroundType.Dry,"dead_bush",.03f),
            new(SurfaceBiomeId.Savanna, LegacyGroundType.Dry,"tree",.012f), new(SurfaceBiomeId.Savanna, LegacyGroundType.Dry,"desert_rock",.012f),
            new(SurfaceBiomeId.Savanna, LegacyGroundType.Dry,"pebble",.01f), new(SurfaceBiomeId.Savanna, LegacyGroundType.Dry,"bush",.01f),
            new(SurfaceBiomeId.Savanna, LegacyGroundType.Grass,"tall_grass",.1f), new(SurfaceBiomeId.Savanna, LegacyGroundType.Grass,"tree",.02f),
            new(SurfaceBiomeId.Savanna, LegacyGroundType.Grass,"bush",.02f), // Tundra source flora
new(SurfaceBiomeId.Tundra, LegacyGroundType.Snow,"snow_rock",.03f),
            new(SurfaceBiomeId.Tundra, LegacyGroundType.Snow,"winter_bush",.025f), new(SurfaceBiomeId.Tundra, LegacyGroundType.Snow,"fir_snow",.01f), new(SurfaceBiomeId.Tundra, LegacyGroundType.Snow,"pebble",.01f),

            // Volcanic
            new(SurfaceBiomeId.Volcanic, LegacyGroundType.Basalt,"obsidian_rock",.03f), new(SurfaceBiomeId.Volcanic, LegacyGroundType.Basalt,"crystal_rock",.008f),
            new(SurfaceBiomeId.Volcanic, LegacyGroundType.Basalt,"boulder",.03f), new(SurfaceBiomeId.Volcanic, LegacyGroundType.Basalt,"dead_tree",.01f),
            new(SurfaceBiomeId.Volcanic, LegacyGroundType.Ash,"ash_pile",.03f), new(SurfaceBiomeId.Volcanic, LegacyGroundType.Ash,"dead_tree",.015f),
            new(SurfaceBiomeId.Volcanic, LegacyGroundType.Ash,"obsidian_rock",.01f),

            // Mushroom Forest
            new(SurfaceBiomeId.MushroomForest, LegacyGroundType.Mycelium,"giant_mushroom",.06f), new(SurfaceBiomeId.MushroomForest, LegacyGroundType.Mycelium,"glow_mushroom",.04f),
            new(SurfaceBiomeId.MushroomForest, LegacyGroundType.Mycelium,"mushroom",.04f), new(SurfaceBiomeId.MushroomForest, LegacyGroundType.Mycelium,"mushroom_purple",.03f),

            // Ancient Forest
            new(SurfaceBiomeId.AncientForest, LegacyGroundType.Moss,"oak",.16f), new(SurfaceBiomeId.AncientForest, LegacyGroundType.Moss,"beech",.06f),
            new(SurfaceBiomeId.AncientForest, LegacyGroundType.Moss,"fallen_log",.025f), new(SurfaceBiomeId.AncientForest, LegacyGroundType.Moss,"fern",.08f),
            new(SurfaceBiomeId.AncientForest, LegacyGroundType.Moss,"moss_patch",.06f), new(SurfaceBiomeId.AncientForest, LegacyGroundType.Moss,"mushroom",.03f),
            new(SurfaceBiomeId.AncientForest, LegacyGroundType.Forest,"oak",.14f), new(SurfaceBiomeId.AncientForest, LegacyGroundType.Forest,"fern",.06f),
            new(SurfaceBiomeId.AncientForest, LegacyGroundType.Forest,"fallen_log",.02f), new(SurfaceBiomeId.AncientForest, LegacyGroundType.Forest,"mushroom",.03f), new(SurfaceBiomeId.AncientForest, LegacyGroundType.Forest,"ruin_statue",.0015f),

            // Luminous Forest
            new(SurfaceBiomeId.LuminousForest, LegacyGroundType.Mycelium,"glow_mushroom",.07f), new(SurfaceBiomeId.LuminousForest, LegacyGroundType.Mycelium,"tree",.05f),
            new(SurfaceBiomeId.LuminousForest, LegacyGroundType.Mycelium,"fern",.05f), new(SurfaceBiomeId.LuminousForest, LegacyGroundType.Mycelium,"mushroom_purple",.03f),
            new(SurfaceBiomeId.LuminousForest, LegacyGroundType.Moss,"glow_mushroom",.05f), new(SurfaceBiomeId.LuminousForest, LegacyGroundType.Moss,"tree",.06f),
            new(SurfaceBiomeId.LuminousForest, LegacyGroundType.Moss,"moss_patch",.05f), new(SurfaceBiomeId.LuminousForest, LegacyGroundType.Moss,"fern",.05f),

            // Ashlands
            new(SurfaceBiomeId.Ashlands, LegacyGroundType.Ash,"ash_pile",.05f), new(SurfaceBiomeId.Ashlands, LegacyGroundType.Ash,"dead_tree",.03f),
            new(SurfaceBiomeId.Ashlands, LegacyGroundType.Ash,"obsidian_rock",.015f), new(SurfaceBiomeId.Ashlands, LegacyGroundType.Basalt,"obsidian_rock",.025f),
            new(SurfaceBiomeId.Ashlands, LegacyGroundType.Basalt,"boulder",.03f), new(SurfaceBiomeId.Ashlands, LegacyGroundType.Basalt,"dead_tree",.01f),

            // Blossom Valley
            new(SurfaceBiomeId.BlossomValley, LegacyGroundType.Meadow,"flower_red",.06f), new(SurfaceBiomeId.BlossomValley, LegacyGroundType.Meadow,"flower_yellow",.06f),
            new(SurfaceBiomeId.BlossomValley, LegacyGroundType.Meadow,"flower_blue",.05f), new(SurfaceBiomeId.BlossomValley, LegacyGroundType.Meadow,"fruit_bush",.02f),
            new(SurfaceBiomeId.BlossomValley, LegacyGroundType.Meadow,"tall_grass",.06f), new(SurfaceBiomeId.BlossomValley, LegacyGroundType.Meadow,"tree",.012f),

            // Red Canyon
            new(SurfaceBiomeId.RedCanyon, LegacyGroundType.Dry,"cactus",.02f), new(SurfaceBiomeId.RedCanyon, LegacyGroundType.Dry,"desert_rock",.04f),
            new(SurfaceBiomeId.RedCanyon, LegacyGroundType.Dry,"dead_bush",.03f), new(SurfaceBiomeId.RedCanyon, LegacyGroundType.Dry,"boulder",.015f),
            new(SurfaceBiomeId.RedCanyon, LegacyGroundType.Dune,"cactus",.02f), new(SurfaceBiomeId.RedCanyon, LegacyGroundType.Dune,"dead_bush",.02f),
            new(SurfaceBiomeId.RedCanyon, LegacyGroundType.Rocky,"desert_rock",.07f), new(SurfaceBiomeId.RedCanyon, LegacyGroundType.Rocky,"boulder",.04f),
            new(SurfaceBiomeId.RedCanyon, LegacyGroundType.Rocky,"mineral_rock",.01f),

            // Coral Shores
            new(SurfaceBiomeId.CoralShores, LegacyGroundType.Sand,"palm",.05f), new(SurfaceBiomeId.CoralShores, LegacyGroundType.Sand,"coconut",.012f),
            new(SurfaceBiomeId.CoralShores, LegacyGroundType.Sand,"pebble",.02f), new(SurfaceBiomeId.CoralShores, LegacyGroundType.Grass,"palm",.04f),
            new(SurfaceBiomeId.CoralShores, LegacyGroundType.Grass,"fruit_bush",.015f), new(SurfaceBiomeId.CoralShores, LegacyGroundType.Grass,"tall_grass",.05f),

            new(SurfaceBiomeId.CoralShores, LegacyGroundType.Sand,"palm",.05f),
            new(SurfaceBiomeId.CoralShores, LegacyGroundType.Sand,"coconut",.012f),
            new(SurfaceBiomeId.CoralShores, LegacyGroundType.Sand,"pebble",.02f),

            // Deep Mire
            new(SurfaceBiomeId.DeepMire, LegacyGroundType.Mud,"swamp_tree",.07f), new(SurfaceBiomeId.DeepMire, LegacyGroundType.Mud,"reeds",.06f),
            new(SurfaceBiomeId.DeepMire, LegacyGroundType.Mud,"toxic_shroom",.015f), new(SurfaceBiomeId.DeepMire, LegacyGroundType.Mud,"lily",.01f),
            new(SurfaceBiomeId.DeepMire, LegacyGroundType.Grass,"swamp_tree",.05f), new(SurfaceBiomeId.DeepMire, LegacyGroundType.Grass,"reeds",.04f),
            new(SurfaceBiomeId.DeepMire, LegacyGroundType.Grass,"tall_grass",.05f), new(SurfaceBiomeId.DeepMire, LegacyGroundType.Marsh,"lily",.04f),
            new(SurfaceBiomeId.DeepMire, LegacyGroundType.Marsh,"reeds",.03f),

            // Forgotten Ruins
            new(SurfaceBiomeId.ForgottenRuins, LegacyGroundType.AncientFloor,"ancient_pillar",.03f), new(SurfaceBiomeId.ForgottenRuins, LegacyGroundType.AncientFloor,"ruin_statue",.008f),
            new(SurfaceBiomeId.ForgottenRuins, LegacyGroundType.AncientFloor,"artifact_pile",.006f), new(SurfaceBiomeId.ForgottenRuins, LegacyGroundType.AncientFloor,"rock",.02f),
            new(SurfaceBiomeId.ForgottenRuins, LegacyGroundType.Grass,"tall_grass",.07f), new(SurfaceBiomeId.ForgottenRuins, LegacyGroundType.Grass,"tree",.03f),
            new(SurfaceBiomeId.ForgottenRuins, LegacyGroundType.Grass,"ancient_pillar",.008f), new(SurfaceBiomeId.ForgottenRuins, LegacyGroundType.Grass,"bush",.02f),

            // Waterfall Valley
            new(SurfaceBiomeId.WaterfallValley, LegacyGroundType.Grass,"tree",.04f), new(SurfaceBiomeId.WaterfallValley, LegacyGroundType.Grass,"tall_grass",.07f),
            new(SurfaceBiomeId.WaterfallValley, LegacyGroundType.Grass,"flower_blue",.02f), new(SurfaceBiomeId.WaterfallValley, LegacyGroundType.Grass,"bush",.02f),
            new(SurfaceBiomeId.WaterfallValley, LegacyGroundType.Grass,"reeds",.01f), new(SurfaceBiomeId.WaterfallValley, LegacyGroundType.Forest,"tree",.12f),
            new(SurfaceBiomeId.WaterfallValley, LegacyGroundType.Forest,"fern",.05f), new(SurfaceBiomeId.WaterfallValley, LegacyGroundType.Forest,"mushroom",.015f),

            // Starfall Fields
            new(SurfaceBiomeId.StarfallFields, LegacyGroundType.Meadow,"crystal_rock",.012f), new(SurfaceBiomeId.StarfallFields, LegacyGroundType.Meadow,"flower_blue",.04f),
            new(SurfaceBiomeId.StarfallFields, LegacyGroundType.Meadow,"tall_grass",.06f), new(SurfaceBiomeId.StarfallFields, LegacyGroundType.Meadow,"rock",.01f),
            new(SurfaceBiomeId.StarfallFields, LegacyGroundType.Grass,"crystal_rock",.008f), new(SurfaceBiomeId.StarfallFields, LegacyGroundType.Grass,"tall_grass",.07f),
            new(SurfaceBiomeId.StarfallFields, LegacyGroundType.Grass,"tree",.01f), new(SurfaceBiomeId.StarfallFields, LegacyGroundType.Grass,"boulder",.008f)

            // Original shared grass-floor flora for the corresponding surface biomes
            new(SurfaceBiomeId.Meadow, LegacyGroundType.Grass,"tree",.03f), new(SurfaceBiomeId.Meadow, LegacyGroundType.Grass,"flower_yellow",.02f),
            new(SurfaceBiomeId.Meadow, LegacyGroundType.Grass,"tall_grass",.08f), new(SurfaceBiomeId.Meadow, LegacyGroundType.Grass,"bush",.02f),
            new(SurfaceBiomeId.Meadow, LegacyGroundType.Grass,"pebble",.01f),
            new(SurfaceBiomeId.Savanna, LegacyGroundType.Grass,"tall_grass",.1f), new(SurfaceBiomeId.Savanna, LegacyGroundType.Grass,"tree",.02f),
            new(SurfaceBiomeId.Savanna, LegacyGroundType.Grass,"bush",.02f), new(SurfaceBiomeId.Savanna, LegacyGroundType.Grass,"rock",.008f),
            new(SurfaceBiomeId.Savanna, LegacyGroundType.Grass,"pebble",.01f),
            new(SurfaceBiomeId.BlossomValley, LegacyGroundType.Grass,"flower_yellow",.04f), new(SurfaceBiomeId.BlossomValley, LegacyGroundType.Grass,"fruit_bush",.02f),
            new(SurfaceBiomeId.BlossomValley, LegacyGroundType.Grass,"tree",.03f), new(SurfaceBiomeId.BlossomValley, LegacyGroundType.Grass,"tall_grass",.06f),
            new(SurfaceBiomeId.CoralShores, LegacyGroundType.Grass,"palm",.04f), new(SurfaceBiomeId.CoralShores, LegacyGroundType.Grass,"fruit_bush",.015f),
            new(SurfaceBiomeId.CoralShores, LegacyGroundType.Grass,"tall_grass",.05f),
            new(SurfaceBiomeId.DeepMire, LegacyGroundType.Grass,"swamp_tree",.05f), new(SurfaceBiomeId.DeepMire, LegacyGroundType.Grass,"reeds",.04f),
            new(SurfaceBiomeId.DeepMire, LegacyGroundType.Grass,"tall_grass",.05f),
            new(SurfaceBiomeId.ForgottenRuins, LegacyGroundType.Grass,"tall_grass",.07f), new(SurfaceBiomeId.ForgottenRuins, LegacyGroundType.Grass,"tree",.03f),
            new(SurfaceBiomeId.ForgottenRuins, LegacyGroundType.Grass,"ancient_pillar",.008f), new(SurfaceBiomeId.ForgottenRuins, LegacyGroundType.Grass,"bush",.02f),
            new(SurfaceBiomeId.WaterfallValley, LegacyGroundType.Grass,"tree",.04f), new(SurfaceBiomeId.WaterfallValley, LegacyGroundType.Grass,"tall_grass",.07f),
            new(SurfaceBiomeId.WaterfallValley, LegacyGroundType.Grass,"flower_blue",.02f), new(SurfaceBiomeId.WaterfallValley, LegacyGroundType.Grass,"bush",.02f),
            new(SurfaceBiomeId.WaterfallValley, LegacyGroundType.Grass,"reeds",.01f),

            new(SurfaceBiomeId.SnowyForest, LegacyGroundType.Rocky,"snow_rock",.1f),
            new(SurfaceBiomeId.SnowyForest, LegacyGroundType.Rocky,"boulder",.03f),
            new(SurfaceBiomeId.SnowyForest, LegacyGroundType.Rocky,"pine_snow",.04f),
            new(SurfaceBiomeId.Tundra, LegacyGroundType.Grass,"tall_grass",.05f),
            new(SurfaceBiomeId.Tundra, LegacyGroundType.Grass,"winter_bush",.03f),
            new(SurfaceBiomeId.Tundra, LegacyGroundType.Grass,"moss_patch",.03f),
            new(SurfaceBiomeId.Tundra, LegacyGroundType.Grass,"rock",.015f),

            // Snowy Mountains has its own source probabilities, distinct from Snowy Forest
            new(SurfaceBiomeId.SnowyMountains, LegacyGroundType.Snow,"snow_rock",.05f),
            new(SurfaceBiomeId.SnowyMountains, LegacyGroundType.Snow,"pine_snow",.025f),
            new(SurfaceBiomeId.SnowyMountains, LegacyGroundType.Snow,"boulder",.02f),
            new(SurfaceBiomeId.SnowyMountains, LegacyGroundType.Snow,"pebble",.01f),
            new(SurfaceBiomeId.SnowyMountains, LegacyGroundType.Snow,"cave_entrance",.0006f),
            new(SurfaceBiomeId.SnowyMountains, LegacyGroundType.Rocky,"snow_rock",.1f),
            new(SurfaceBiomeId.SnowyMountains, LegacyGroundType.Rocky,"boulder",.05f),
            new(SurfaceBiomeId.SnowyMountains, LegacyGroundType.Rocky,"pebble",.02f),
            new(SurfaceBiomeId.SnowyMountains, LegacyGroundType.Rocky,"cave_entrance",.001f),
        };

        public static bool TryPick(SurfaceBiomeId biome, LegacyGroundType ground, float roll, out string kind)
        {
            float cumulative = 0f;
            var hasSpecificRules = false;
            foreach (var rule in Rules)
            {
                if (rule.Biome != biome || rule.Ground != ground) continue;
                hasSpecificRules = true;
                cumulative += rule.Probability;
                if (roll < cumulative) { kind = rule.Kind; return true; }
            }
            if (hasSpecificRules) { kind = null; return false; }
            return TrySharedGroundPick(biome, ground, roll, out kind);
        }

        private static bool TrySharedGroundPick(SurfaceBiomeId biome, LegacyGroundType ground, float roll, out string kind)
        {
            if (ground == LegacyGroundType.Sand)
            {
                if (roll < .02f) { kind = "rock"; return true; }
                if (roll < .04f) { kind = "pebble"; return true; }
            }
            if (ground == LegacyGroundType.Rocky)
            {
                string[] kinds;
                float[] chances;
                switch (biome)
                {
                    case SurfaceBiomeId.DenseForest:
                        kinds = new[] { "oak", "rock", "boulder", "fern", "pebble" };
                        chances = new[] { .06f, .08f, .03f, .04f, .02f }; break;
                    case SurfaceBiomeId.Desert:
                        kinds = new[] { "desert_rock", "boulder", "pebble", "cactus" };
                        chances = new[] { .10f, .04f, .03f, .01f }; break;
                    case SurfaceBiomeId.Savanna:
                        kinds = new[] { "desert_rock", "boulder", "dead_bush" };
                        chances = new[] { .06f, .03f, .02f }; break;
                    case SurfaceBiomeId.Tundra:
                        kinds = new[] { "snow_rock", "boulder", "moss_patch" };
                        chances = new[] { .06f, .03f, .02f }; break;
                    case SurfaceBiomeId.AncientForest:
                        kinds = new[] { "oak", "rock", "boulder" };
                        chances = new[] { .05f, .06f, .03f }; break;
                    case SurfaceBiomeId.LuminousForest:
                        kinds = new[] { "crystal_rock", "rock" };
                        chances = new[] { .02f, .05f }; break;
                    case SurfaceBiomeId.WaterfallValley:
                        kinds = new[] { "rock", "boulder", "moss_patch" };
                        chances = new[] { .06f, .03f, .03f }; break;
                    case SurfaceBiomeId.StarfallFields:
                        kinds = new[] { "crystal_rock", "boulder" };
                        chances = new[] { .03f, .03f }; break;
                    default:
                        kinds = new[] { "rock", "tree", "tall_grass", "boulder", "pebble" };
                        chances = new[] { .11f, .03f, .03f, .035f, .025f }; break;
                }
                var cumulative = 0f;
                for (var i = 0; i < kinds.Length; i++)
                {
                    cumulative += chances[i];
                    if (roll < cumulative) { kind = kinds[i]; return true; }
                }
            }
            kind = null;
            return false;
        }

    }
}
