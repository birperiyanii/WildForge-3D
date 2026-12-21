using System.Collections.Generic;

namespace WildForge.Farming
{
    public sealed class LegacyCropDefinition
    {
        public readonly string Id,DisplayName,HarvestItemId,ColorHex;
        public readonly string[] Seasons,Climates,AllowedSoils;
        public readonly float GrowthDays,RegrowFraction;
        public readonly int MinimumYield,MaximumYield;
        public readonly bool Special;
        public LegacyCropDefinition(string id,string name,string[] seasons,string[] climates,float days,string item,int min,int max,
            string color,float regrow=-1f,bool special=false,string[] soils=null)
        {Id=id;DisplayName=name;Seasons=seasons;Climates=climates;GrowthDays=days;HarvestItemId=item;MinimumYield=min;
         MaximumYield=max;ColorHex=color;RegrowFraction=regrow;Special=special;AllowedSoils=soils;}
    }

    // Crop growth, seasons, climate, soil restrictions and regrowth ported from game/farming.py.
    public static class LegacyCropCatalog
    {
        private static readonly Dictionary<string,LegacyCropDefinition> Crops = new()
        {
            ["wheat"]=new("wheat","Buğday",new[]{"spring","summer","autumn"},new[]{"temperate","cold"},1.6f,"wheat",2,4,"e8c860"),
            ["corn"]=new("corn","Mısır",new[]{"spring","summer"},new[]{"temperate","hot","tropical"},2f,"corn",1,3,"f0d040"),
            ["potato"]=new("potato","Patates",new[]{"spring","summer","autumn"},new[]{"temperate","cold"},1.8f,"potato",2,4,"b08850"),
            ["carrot"]=new("carrot","Havuç",new[]{"spring","autumn"},new[]{"temperate","cold"},1.4f,"carrot",2,3,"f08020"),
            ["onion"]=new("onion","Soğan",new[]{"spring","autumn","winter"},new[]{"temperate","cold","hot"},1.5f,"onion",2,3,"d8b0d0"),
            ["tomato"]=new("tomato","Domates",new[]{"summer"},new[]{"temperate","hot","tropical"},1.8f,"tomato",2,4,"e03828",.6f),
            ["pumpkin"]=new("pumpkin","Kabak",new[]{"summer","autumn"},new[]{"temperate"},2.4f,"pumpkin",1,2,"e88020"),
            ["beans"]=new("beans","Fasulye",new[]{"spring","summer"},new[]{"temperate","tropical"},1.5f,"beans",2,4,"60a040",.55f),
            ["rice"]=new("rice","Pirinç",new[]{"spring","summer"},new[]{"tropical","temperate"},2f,"rice",2,4,"f0f0d8",-1f,false,new[]{"mud","marsh","jungle"}),
            ["strawberry"]=new("strawberry","Çilek",new[]{"spring","summer"},new[]{"temperate"},1.4f,"strawberry",2,4,"e83048",.6f),
            ["blueberry"]=new("blueberry","Yaban Mersini",new[]{"summer","autumn"},new[]{"temperate","cold"},1.7f,"blueberry",3,5,"4858c8",.6f),
            ["grape"]=new("grape","Üzüm",new[]{"summer","autumn"},new[]{"temperate","hot"},2.4f,"grape",2,4,"7838a0",.65f),
            ["watermelon"]=new("watermelon","Karpuz",new[]{"summer"},new[]{"hot","temperate","tropical"},2.2f,"watermelon",1,2,"40a040"),
            ["melon"]=new("melon","Kavun",new[]{"summer"},new[]{"hot","temperate"},2.1f,"melon",1,2,"e8d070"),
            ["cotton"]=new("cotton","Pamuk",new[]{"summer","autumn"},new[]{"hot","temperate","tropical"},2f,"cotton",2,4,"f8f8f0"),
            ["herb"]=new("herb","Şifalı Ot",new[]{"spring","summer","autumn"},new[]{"temperate","tropical","cold"},1.2f,"healing_herb",2,3,"50c070",.5f),
            ["glowcap"]=new("glowcap","Işıl Mantar",new[]{"spring","summer","autumn","winter"},new[]{"tropical"},1.8f,"glowcap",2,3,"50e0e8",-1f,true,new[]{"mycelium"}),
            ["ember_pepper"]=new("ember_pepper","Kor Biberi",new[]{"spring","summer","autumn","winter"},new[]{"hot"},1.8f,"ember_pepper",2,4,"f04010",.6f,true,new[]{"ash","basalt"})
        };
        public static bool TryGet(string id,out LegacyCropDefinition crop)=>Crops.TryGetValue(id,out crop);
        public static LegacyCropDefinition Get(string id)=>id!=null&&Crops.TryGetValue(id,out var crop)?crop:null;
        public static IReadOnlyCollection<LegacyCropDefinition> All=>Crops.Values;
    }

    public sealed class LegacyFarmAnimalDefinition
    {
        public readonly string Id,ProductItemId,RequiredContainer,ExtraItemId;
        public readonly int MinimumYield,MaximumYield;
        public readonly float ProductInterval,ExtraChance;
        public LegacyFarmAnimalDefinition(string id,string product,int min,int max,float interval,string container=null,string extra=null,float chance=0f)
        {Id=id;ProductItemId=product;MinimumYield=min;MaximumYield=max;ProductInterval=interval;RequiredContainer=container;ExtraItemId=extra;ExtraChance=chance;}
    }

    public static class LegacyFarmAnimalCatalog
    {
        private static readonly Dictionary<string,LegacyFarmAnimalDefinition> Animals=new()
        {
            ["chicken"]=new("chicken","egg",1,2,.35f,null,"feather",.4f),
            ["cow"]=new("cow","bowl_milk",1,1,.5f,"wooden_bowl","manure",.6f),
            ["sheep"]=new("sheep","wool",1,3,.7f),
            ["mountain_goat"]=new("mountain_goat","bowl_milk",1,1,.6f,"wooden_bowl"),
            ["boar"]=new("boar","manure",1,2,.45f)
        };
        public static LegacyFarmAnimalDefinition Get(string id)=>id!=null&&Animals.TryGetValue(id,out var value)?value:null;
        public static IReadOnlyCollection<LegacyFarmAnimalDefinition> All=>Animals.Values;
    }
}
