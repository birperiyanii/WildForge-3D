using System.Collections.Generic;

namespace WildForge.Fishing
{
    public sealed class LegacyFishDefinition
    {
        public readonly string Id,DisplayName,Use;
        public readonly string[] Environments,Seasons,Biomes;
        public readonly int Rarity;
        public readonly float MinimumLengthCm,MaximumLengthCm;
        public readonly bool NightOnly;
        public LegacyFishDefinition(string id,string name,string[] env,int rarity,float min,float max,string[] seasons=null,bool night=false,string[] biomes=null,string use=null)
        {Id=id;DisplayName=name;Environments=env;Rarity=rarity;MinimumLengthCm=min;MaximumLengthCm=max;Seasons=seasons;NightOnly=night;Biomes=biomes;Use=use;}
    }

    // All 17 species, habitats, rarity, size and season gates ported from game/fishing.py.
    public static class LegacyFishCatalog
    {
        private static readonly Dictionary<string,LegacyFishDefinition> Fish=new()
        {
            ["carp"]=new("carp","Sazan",new[]{"fresh","swamp"},0,25,70,use:"Yemek, ticaret"),
            ["perch"]=new("perch","Levrek",new[]{"fresh"},0,15,40,use:"Yemek"),
            ["trout"]=new("trout","Alabalık",new[]{"fresh","cold"},1,20,55,new[]{"spring","autumn","summer"},use:"Yemek (lezzetli)"),
            ["pike"]=new("pike","Turna",new[]{"fresh"},1,40,110,use:"Yemek, ticaret"),
            ["catfish"]=new("catfish","Yayın Balığı",new[]{"swamp","fresh"},1,50,160,night:true,use:"Bol et"),
            ["mudfish"]=new("mudfish","Çamur Balığı",new[]{"swamp"},0,15,35,use:"Yem, yemek"),
            ["salmon"]=new("salmon","Somon",new[]{"cold"},1,50,100,new[]{"autumn","summer"},use:"Besleyici yemek"),
            ["icefish"]=new("icefish","Buz Balığı",new[]{"cold"},2,20,45,new[]{"winter"},use:"Koleksiyon, soğuğa dayanım yemeği"),
            ["tilapia"]=new("tilapia","Tilapya",new[]{"tropical"},0,20,45,use:"Yemek"),
            ["piranha"]=new("piranha","Pirana",new[]{"tropical"},1,15,35,use:"Koleksiyon"),
            ["sardine"]=new("sardine","Sardalya",new[]{"sea"},0,10,22,use:"Yemek, yem"),
            ["cod"]=new("cod","Morina",new[]{"sea"},1,40,120,use:"Yemek"),
            ["clownfish"]=new("clownfish","Palyaço Balığı",new[]{"sea","tropical"},2,6,12,use:"Koleksiyon"),
            ["golden_carp"]=new("golden_carp","Altın Sazan",new[]{"fresh"},2,30,80,use:"Nadir koleksiyon"),
            ["ghost_koi"]=new("ghost_koi","Hayalet Koi",new[]{"fresh","swamp"},3,40,90,night:true,biomes:new[]{"mushroom_forest","swamp"},use:"Efsanevi koleksiyon"),
            ["crystal_fish"]=new("crystal_fish","Kristal Balık",new[]{"cave"},2,15,40,use:"Koleksiyon, kristal"),
            ["coelacanth"]=new("coelacanth","Kadim Balık",new[]{"sea"},3,100,190,use:"Efsanevi koleksiyon")
        };
        public static readonly string[] RarityNames={"Yaygın","Nadir","Çok nadir","Efsanevi"};
        public static readonly float[] RarityWeights={1f,.35f,.09f,.02f};
        public static readonly float[] CatchChances={.92f,.8f,.65f,.5f};
        public const float BiteWindowSeconds=1.4f;
        public static LegacyFishDefinition Get(string id)=>id!=null&&Fish.TryGetValue(id,out var value)?value:null;
        public static IReadOnlyCollection<LegacyFishDefinition> All=>Fish.Values;
    }
}
