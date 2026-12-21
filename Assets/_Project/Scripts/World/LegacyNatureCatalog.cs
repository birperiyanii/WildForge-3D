using System.Collections.Generic;

namespace WildForge.World
{
    // Surface resource lifecycle values ported from WildForge-Survival v1.0.0.3.3 game/nature.py.
    public static class LegacyNatureCatalog
    {
        private static readonly Dictionary<string,float> RegrowSeconds = new()
        {
            ["oak"]=900f, ["beech"]=700f, ["maple_red"]=650f, ["maple_orange"]=650f, ["birch_yellow"]=600f,
            ["fern"]=300f, ["moss_patch"]=420f, ["flower_red"]=360f, ["flower_yellow"]=360f, ["flower_blue"]=420f,
            ["leaf_pile"]=300f, ["fallen_log"]=1500f, ["cactus"]=700f, ["dead_bush"]=400f, ["dead_tree"]=1200f,
            ["palm"]=800f, ["pine_snow"]=800f, ["fir_snow"]=850f, ["winter_bush"]=300f, ["reeds"]=260f,
            ["lily"]=400f, ["swamp_tree"]=700f, ["clay_deposit"]=600f, ["jungle_tree"]=800f, ["banana_tree"]=700f,
            ["fruit_bush"]=260f, ["poison_plant"]=400f, ["coconut"]=600f, ["ash_pile"]=500f,
            ["giant_mushroom"]=800f, ["glow_mushroom"]=500f, ["mushroom_purple"]=450f, ["cave_roots"]=900f,
            ["toxic_shroom"]=900f
        };

        public static float GetRegrowSeconds(string kind)
        {
            return kind != null && RegrowSeconds.TryGetValue(kind,out var seconds) ? seconds : -1f;
        }

        public static bool CanRegrow(string kind) => GetRegrowSeconds(kind) > 0f;
    }
}
