using System;
using System.Collections.Generic;

namespace WildForge.World
{
    // Port of WildForge-Survival v1.0.0.3.3 game/biomes.py.
    // Probabilities are per source-world tile, not hand-authored per Unity chunk.
    public enum LegacyGroundType
    {
        Grass, Forest, Meadow, Leaves, Moss, Snow, Dune, Dry, Mud, Marsh, Jungle,
        Rocky, Sand, Basalt, Ash, Mycelium, AncientFloor
    }

    public readonly struct LegacyFloraRule
    {
        public readonly LegacyGroundType Ground;
        public readonly string Kind;
        public readonly float Probability;

        public LegacyFloraRule(LegacyGroundType ground, string kind, float probability)
        {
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
            new(LegacyGroundType.Forest,"tree",.15f), new(LegacyGroundType.Forest,"bush",.03f),
            new(LegacyGroundType.Forest,"mushroom",.016f), new(LegacyGroundType.Forest,"tall_grass",.044f),
            new(LegacyGroundType.Forest,"rock",.01f), new(LegacyGroundType.Forest,"pebble",.008f),
            new(LegacyGroundType.Grass,"tree",.03f), new(LegacyGroundType.Grass,"bush",.022f),
            new(LegacyGroundType.Grass,"tall_grass",.058f), new(LegacyGroundType.Grass,"rock",.012f),
            new(LegacyGroundType.Grass,"mushroom",.003f), new(LegacyGroundType.Grass,"pebble",.012f),

            // Meadow
            new(LegacyGroundType.Meadow,"flower_red",.035f), new(LegacyGroundType.Meadow,"flower_yellow",.035f),
            new(LegacyGroundType.Meadow,"flower_blue",.03f), new(LegacyGroundType.Meadow,"tall_grass",.085f),
            new(LegacyGroundType.Meadow,"tree",.01f), new(LegacyGroundType.Meadow,"bush",.016f),
            new(LegacyGroundType.Meadow,"pebble",.008f), new(LegacyGroundType.Meadow,"rock",.004f),

            // Dense Forest
            new(LegacyGroundType.Forest,"oak",.13f), new(LegacyGroundType.Forest,"beech",.09f),
            new(LegacyGroundType.Forest,"tree",.03f), new(LegacyGroundType.Forest,"fern",.08f),
            new(LegacyGroundType.Forest,"mushroom",.03f), new(LegacyGroundType.Forest,"bush",.02f),
            new(LegacyGroundType.Forest,"fallen_log",.008f), new(LegacyGroundType.Forest,"rock",.008f),
            new(LegacyGroundType.Moss,"oak",.08f), new(LegacyGroundType.Moss,"beech",.06f),
            new(LegacyGroundType.Moss,"fern",.1f), new(LegacyGroundType.Moss,"moss_patch",.07f),
            new(LegacyGroundType.Moss,"mushroom",.04f), new(LegacyGroundType.Moss,"fallen_log",.01f),

            // Autumn Forest
            new(LegacyGroundType.Leaves,"maple_red",.065f), new(LegacyGroundType.Leaves,"maple_orange",.06f),
            new(LegacyGroundType.Leaves,"birch_yellow",.05f), new(LegacyGroundType.Leaves,"leaf_pile",.045f),
            new(LegacyGroundType.Leaves,"mushroom",.025f), new(LegacyGroundType.Leaves,"bush",.02f),
            new(LegacyGroundType.Leaves,"tall_grass",.025f), new(LegacyGroundType.Leaves,"fallen_log",.006f),
            new(LegacyGroundType.Leaves,"rock",.01f), new(LegacyGroundType.Leaves,"pebble",.008f),

            // Desert
            new(LegacyGroundType.Dune,"cactus",.022f), new(LegacyGroundType.Dune,"dead_bush",.02f),
            new(LegacyGroundType.Dune,"pebble",.01f), new(LegacyGroundType.Dune,"desert_rock",.008f),
            new(LegacyGroundType.Sand,"cactus",.03f), new(LegacyGroundType.Sand,"dead_bush",.025f),
            new(LegacyGroundType.Sand,"palm",.004f), new(LegacyGroundType.Sand,"pebble",.012f),
            new(LegacyGroundType.Sand,"desert_rock",.01f), new(LegacyGroundType.Dry,"dead_bush",.03f),
            new(LegacyGroundType.Dry,"pebble",.03f), new(LegacyGroundType.Dry,"desert_rock",.02f),
            new(LegacyGroundType.Dry,"dead_tree",.01f),

            // Snowy Forest and Snowy Mountains
            new(LegacyGroundType.Snow,"pine_snow",.1f), new(LegacyGroundType.Snow,"fir_snow",.07f),
            new(LegacyGroundType.Snow,"winter_bush",.02f), new(LegacyGroundType.Snow,"snow_rock",.012f),
            new(LegacyGroundType.Snow,"pebble",.006f), new(LegacyGroundType.Snow,"fallen_log",.005f),
            new(LegacyGroundType.Rocky,"snow_rock",.1f), new(LegacyGroundType.Rocky,"boulder",.05f),
            new(LegacyGroundType.Rocky,"pebble",.02f),

            // Swamp
            new(LegacyGroundType.Mud,"reeds",.08f), new(LegacyGroundType.Mud,"swamp_tree",.05f),
            new(LegacyGroundType.Mud,"clay_deposit",.02f), new(LegacyGroundType.Mud,"mushroom",.02f),
            new(LegacyGroundType.Mud,"fallen_log",.008f), new(LegacyGroundType.Marsh,"lily",.08f),
            new(LegacyGroundType.Marsh,"reeds",.06f), new(LegacyGroundType.Grass,"swamp_tree",.06f),
            new(LegacyGroundType.Grass,"reeds",.05f), new(LegacyGroundType.Grass,"tall_grass",.06f),
            new(LegacyGroundType.Grass,"bush",.02f),

            // Rocky Mountains
            new(LegacyGroundType.Rocky,"rock",.08f), new(LegacyGroundType.Rocky,"boulder",.05f),
            new(LegacyGroundType.Rocky,"mineral_rock",.015f), new(LegacyGroundType.Rocky,"clay_deposit",.008f),
            new(LegacyGroundType.Rocky,"pebble",.03f), new(LegacyGroundType.Rocky,"tree",.01f),

            // Tropical Forest
            new(LegacyGroundType.Jungle,"jungle_tree",.1f), new(LegacyGroundType.Jungle,"palm",.04f),
            new(LegacyGroundType.Jungle,"banana_tree",.025f), new(LegacyGroundType.Jungle,"fruit_bush",.02f),
            new(LegacyGroundType.Jungle,"fern",.08f), new(LegacyGroundType.Jungle,"poison_plant",.012f),
            new(LegacyGroundType.Jungle,"flower_red",.01f), new(LegacyGroundType.Grass,"palm",.05f),
            new(LegacyGroundType.Grass,"jungle_tree",.04f), new(LegacyGroundType.Grass,"fern",.06f),
            new(LegacyGroundType.Grass,"tall_grass",.06f),

            // Savanna and Tundra
            new(LegacyGroundType.Dry,"tall_grass",.09f), new(LegacyGroundType.Dry,"dead_bush",.03f),
            new(LegacyGroundType.Dry,"tree",.012f), new(LegacyGroundType.Dry,"desert_rock",.012f),
            new(LegacyGroundType.Dry,"pebble",.01f), new(LegacyGroundType.Dry,"bush",.01f),
            new(LegacyGroundType.Grass,"tall_grass",.1f), new(LegacyGroundType.Grass,"tree",.02f),
            new(LegacyGroundType.Grass,"bush",.02f), new(LegacyGroundType.Snow,"snow_rock",.03f),
            new(LegacyGroundType.Snow,"winter_bush",.025f), new(LegacyGroundType.Snow,"fir_snow",.01f),
            new(LegacyGroundType.Grass,"moss_patch",.03f),

            // Volcanic
            new(LegacyGroundType.Basalt,"obsidian_rock",.03f), new(LegacyGroundType.Basalt,"crystal_rock",.008f),
            new(LegacyGroundType.Basalt,"boulder",.03f), new(LegacyGroundType.Basalt,"dead_tree",.01f),
            new(LegacyGroundType.Ash,"ash_pile",.03f), new(LegacyGroundType.Ash,"dead_tree",.015f),
            new(LegacyGroundType.Ash,"obsidian_rock",.01f),

            // Mushroom Forest
            new(LegacyGroundType.Mycelium,"giant_mushroom",.06f), new(LegacyGroundType.Mycelium,"glow_mushroom",.04f),
            new(LegacyGroundType.Mycelium,"mushroom",.04f), new(LegacyGroundType.Mycelium,"mushroom_purple",.03f),

            // Ancient Forest
            new(LegacyGroundType.Moss,"oak",.16f), new(LegacyGroundType.Moss,"beech",.06f),
            new(LegacyGroundType.Moss,"fallen_log",.025f), new(LegacyGroundType.Moss,"fern",.08f),
            new(LegacyGroundType.Moss,"moss_patch",.06f), new(LegacyGroundType.Moss,"mushroom",.03f),
            new(LegacyGroundType.Forest,"oak",.14f), new(LegacyGroundType.Forest,"fern",.06f),
            new(LegacyGroundType.Forest,"fallen_log",.02f), new(LegacyGroundType.Forest,"mushroom",.03f),

            // Luminous Forest
            new(LegacyGroundType.Mycelium,"glow_mushroom",.07f), new(LegacyGroundType.Mycelium,"tree",.05f),
            new(LegacyGroundType.Mycelium,"fern",.05f), new(LegacyGroundType.Mycelium,"mushroom_purple",.03f),
            new(LegacyGroundType.Moss,"glow_mushroom",.05f), new(LegacyGroundType.Moss,"tree",.06f),
            new(LegacyGroundType.Moss,"moss_patch",.05f), new(LegacyGroundType.Moss,"fern",.05f),

            // Ashlands
            new(LegacyGroundType.Ash,"ash_pile",.05f), new(LegacyGroundType.Ash,"dead_tree",.03f),
            new(LegacyGroundType.Ash,"obsidian_rock",.015f), new(LegacyGroundType.Basalt,"obsidian_rock",.025f),
            new(LegacyGroundType.Basalt,"boulder",.03f), new(LegacyGroundType.Basalt,"dead_tree",.01f),

            // Blossom Valley
            new(LegacyGroundType.Meadow,"flower_red",.06f), new(LegacyGroundType.Meadow,"flower_yellow",.06f),
            new(LegacyGroundType.Meadow,"flower_blue",.05f), new(LegacyGroundType.Meadow,"fruit_bush",.02f),
            new(LegacyGroundType.Meadow,"tall_grass",.06f), new(LegacyGroundType.Meadow,"tree",.012f),

            // Red Canyon
            new(LegacyGroundType.Dry,"cactus",.02f), new(LegacyGroundType.Dry,"desert_rock",.04f),
            new(LegacyGroundType.Dry,"dead_bush",.03f), new(LegacyGroundType.Dry,"boulder",.015f),
            new(LegacyGroundType.Dune,"cactus",.02f), new(LegacyGroundType.Dune,"dead_bush",.02f),
            new(LegacyGroundType.Rocky,"desert_rock",.07f), new(LegacyGroundType.Rocky,"boulder",.04f),
            new(LegacyGroundType.Rocky,"mineral_rock",.01f),

            // Coral Shores
            new(LegacyGroundType.Sand,"palm",.05f), new(LegacyGroundType.Sand,"coconut",.012f),
            new(LegacyGroundType.Sand,"pebble",.02f), new(LegacyGroundType.Grass,"palm",.04f),
            new(LegacyGroundType.Grass,"fruit_bush",.015f), new(LegacyGroundType.Grass,"tall_grass",.05f),

            // Deep Mire
            new(LegacyGroundType.Mud,"swamp_tree",.07f), new(LegacyGroundType.Mud,"reeds",.06f),
            new(LegacyGroundType.Mud,"toxic_shroom",.015f), new(LegacyGroundType.Mud,"lily",.01f),
            new(LegacyGroundType.Grass,"swamp_tree",.05f), new(LegacyGroundType.Grass,"reeds",.04f),
            new(LegacyGroundType.Grass,"tall_grass",.05f), new(LegacyGroundType.Marsh,"lily",.04f),
            new(LegacyGroundType.Marsh,"reeds",.03f),

            // Forgotten Ruins
            new(LegacyGroundType.AncientFloor,"ancient_pillar",.03f), new(LegacyGroundType.AncientFloor,"ruin_statue",.008f),
            new(LegacyGroundType.AncientFloor,"artifact_pile",.006f), new(LegacyGroundType.AncientFloor,"rock",.02f),
            new(LegacyGroundType.Grass,"tall_grass",.07f), new(LegacyGroundType.Grass,"tree",.03f),
            new(LegacyGroundType.Grass,"ancient_pillar",.008f), new(LegacyGroundType.Grass,"bush",.02f),

            // Waterfall Valley
            new(LegacyGroundType.Grass,"tree",.04f), new(LegacyGroundType.Grass,"tall_grass",.07f),
            new(LegacyGroundType.Grass,"flower_blue",.02f), new(LegacyGroundType.Grass,"bush",.02f),
            new(LegacyGroundType.Grass,"reeds",.01f), new(LegacyGroundType.Forest,"tree",.12f),
            new(LegacyGroundType.Forest,"fern",.05f), new(LegacyGroundType.Forest,"mushroom",.015f),

            // Starfall Fields
            new(LegacyGroundType.Meadow,"crystal_rock",.012f), new(LegacyGroundType.Meadow,"flower_blue",.04f),
            new(LegacyGroundType.Meadow,"tall_grass",.06f), new(LegacyGroundType.Meadow,"rock",.01f),
            new(LegacyGroundType.Grass,"crystal_rock",.008f), new(LegacyGroundType.Grass,"tall_grass",.07f),
            new(LegacyGroundType.Grass,"tree",.01f), new(LegacyGroundType.Grass,"boulder",.008f)
        };

        public static bool TryPick(SurfaceBiomeId biome, LegacyGroundType ground, float roll, out string kind)
        {
            float cumulative = 0f;
            foreach (var rule in Rules)
            {
                if (rule.Ground != ground || !MatchesBiome(biome, rule.Kind, ground)) continue;
                cumulative += rule.Probability;
                if (roll < cumulative) { kind = rule.Kind; return true; }
            }
            kind = null;
            return false;
        }

        // Keep the original biome-specific flora sets separate while sharing the original tile probabilities.
        private static bool MatchesBiome(SurfaceBiomeId biome, string kind, LegacyGroundType ground)
        {
            switch (biome)
            {
                case SurfaceBiomeId.GreenForest: return ground == LegacyGroundType.Forest || ground == LegacyGroundType.Grass;
                case SurfaceBiomeId.Meadow: return ground == LegacyGroundType.Meadow || ground == LegacyGroundType.Grass;
                case SurfaceBiomeId.DenseForest: return ground == LegacyGroundType.Forest || ground == LegacyGroundType.Moss;
                case SurfaceBiomeId.AutumnForest: return ground == LegacyGroundType.Leaves;
                case SurfaceBiomeId.Desert: return ground == LegacyGroundType.Dune || ground == LegacyGroundType.Sand || ground == LegacyGroundType.Dry;
                case SurfaceBiomeId.SnowyForest:
                case SurfaceBiomeId.SnowyMountains:
                case SurfaceBiomeId.Tundra: return ground == LegacyGroundType.Snow;
                case SurfaceBiomeId.Swamp:
                case SurfaceBiomeId.DeepMire: return ground == LegacyGroundType.Mud || ground == LegacyGroundType.Marsh;
                case SurfaceBiomeId.RockyMountains: return ground == LegacyGroundType.Rocky;
                case SurfaceBiomeId.TropicalForest: return ground == LegacyGroundType.Jungle;
                case SurfaceBiomeId.Savanna: return ground == LegacyGroundType.Dry;
                case SurfaceBiomeId.Volcanic: return ground == LegacyGroundType.Basalt || ground == LegacyGroundType.Ash;
                case SurfaceBiomeId.MushroomForest:
                case SurfaceBiomeId.LuminousForest: return ground == LegacyGroundType.Mycelium;
                case SurfaceBiomeId.AncientForest: return ground == LegacyGroundType.Moss;
                case SurfaceBiomeId.Ashlands: return ground == LegacyGroundType.Ash;
                case SurfaceBiomeId.BlossomValley:
                case SurfaceBiomeId.StarfallFields: return ground == LegacyGroundType.Meadow;
                case SurfaceBiomeId.RedCanyon: return ground == LegacyGroundType.Dry || ground == LegacyGroundType.Dune;
                case SurfaceBiomeId.CoralShores: return ground == LegacyGroundType.Sand;
                case SurfaceBiomeId.ForgottenRuins: return ground == LegacyGroundType.AncientFloor;
                case SurfaceBiomeId.WaterfallValley: return ground == LegacyGroundType.Forest;
                default: return false;
            }
        }
    }
}
