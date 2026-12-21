using System.Collections.Generic;

namespace WildForge.World
{
    public sealed class LegacyOreDefinition
    {
        public readonly string Id,DisplayName,Rarity;
        public readonly int HitPoints,MinimumDrop,MaximumDrop;
        public readonly float RegrowSeconds;
        public readonly Dictionary<int,float> DepthWeights;
        public readonly Dictionary<string,float> SurfaceWeights;
        public readonly Dictionary<string,float> SpecialWeights;
        public LegacyOreDefinition(string id,string name,string rarity,int hp,int min,int max,float regrow,
            Dictionary<int,float> depths,Dictionary<string,float> surface=null,Dictionary<string,float> special=null)
        {Id=id;DisplayName=name;Rarity=rarity;HitPoints=hp;MinimumDrop=min;MaximumDrop=max;RegrowSeconds=regrow;
         DepthWeights=depths;SurfaceWeights=surface??new Dictionary<string,float>();SpecialWeights=special??new Dictionary<string,float>();}
    }

    // All 14 ore types, depth weights, biome multipliers, durability and yield ranges ported from game/ores.py.
    public static class LegacyOreCatalog
    {
        private static readonly Dictionary<string,LegacyOreDefinition> Ores=new()
        {
            ["copper_ore"]=new("copper_ore","Bakır","Yaygın",10,1,3,3600,new(){{1,5},{2,3}},new(){{"rocky_mountains",2f},{"desert",1.3f}}),
            ["tin_ore"]=new("tin_ore","Kalay","Yaygın",10,1,3,3600,new(){{1,4},{2,3}},new(){{"meadow",1.4f},{"swamp",1.3f}}),
            ["coal"]=new("coal","Kömür","Yaygın",8,2,4,3600,new(){{1,5},{2,4},{3,2}},new(){{"dense_forest",1.6f},{"swamp",1.5f},{"volcanic",1.5f}}),
            ["iron_ore"]=new("iron_ore","Demir","Yaygın",14,1,2,7200,new(){{1,2},{2,4},{3,3}},new(){{"rocky_mountains",1.8f},{"snowy_mountains",1.4f}}),
            ["silver_ore"]=new("silver_ore","Gümüş","Nadir",16,1,2,-1,new(){{2,1.5f},{3,2.5f},{4,2}},new(){{"snowy_mountains",1.8f},{"snowy_forest",1.4f}},new(){{"frozen_caverns",2f}}),
            ["gold_ore"]=new("gold_ore","Altın","Nadir",16,1,2,-1,new(){{2,.8f},{3,2},{4,2.5f}},new(){{"desert",2f},{"tropical_forest",1.4f}}),
            ["diamond"]=new("diamond","Elmas","Destansı",26,1,1,-1,new(){{4,.5f},{5,1.5f}},new(){{"volcanic",2f}}),
            ["emerald"]=new("emerald","Zümrüt","Destansı",24,1,1,-1,new(){{3,.6f},{4,1f},{5,1.5f}},new(){{"tropical_forest",2f},{"dense_forest",1.4f}}),
            ["ruby"]=new("ruby","Yakut","Destansı",24,1,1,-1,new(){{3,.6f},{4,1f},{5,1.5f}},new(){{"volcanic",2.2f},{"desert",1.4f}}),
            ["sapphire"]=new("sapphire","Safir","Destansı",24,1,1,-1,new(){{3,.6f},{4,1f},{5,1.5f}},new(){{"snowy_mountains",2f}},new(){{"frozen_caverns",2f}}),
            ["amethyst"]=new("amethyst","Ametist","Nadir",18,1,2,-1,new(){{3,1.5f},{4,2f}},new(){{"mushroom_forest",2f}},new(){{"crystal_caverns",2f}}),
            ["obsidian"]=new("obsidian","Obsidyen","Nadir",20,1,2,-1,new(){{3,1f},{4,1.5f}},new(){{"volcanic",3f}}),
            ["crystal_ore"]=new("crystal_ore","Kristal Cevheri","Efsanevi",22,1,1,-1,new(),special:new(){{"crystal_caverns",3f},{"frozen_caverns",.5f}}),
            ["starstone"]=new("starstone","Yıldız Taşı","Efsanevi",32,1,1,-1,new(){{5,.3f}},special:new(){{"crystal_caverns",.15f}})
        };

        public static readonly (float probability,float radius,string size)[] VeinSizes =
        {
            (.55f,1.6f,"Küçük"),(.88f,2.6f,"Orta"),(1f,3.8f,"Büyük")
        };
        public static LegacyOreDefinition Get(string id)=>id!=null&&Ores.TryGetValue(id,out var value)?value:null;
        public static IReadOnlyCollection<LegacyOreDefinition> All=>Ores.Values;
        public static string WorldObjectKind(string oreId)=>Get(oreId)!=null?"ore_"+oreId:null;
    }
}
