using System.Collections.Generic;

namespace WildForge.Items
{
    public sealed class LegacyItemRequirement
    {
        public readonly string ItemId;
        public readonly int Quantity;
        public LegacyItemRequirement(string itemId,int quantity){ItemId=itemId;Quantity=quantity;}
    }

    public sealed class LegacyRecipeDefinition
    {
        public readonly string Id;
        public readonly string OutputItemId;
        public readonly int OutputQuantity;
        public readonly LegacyItemRequirement[] Requirements;
        public readonly string RequiredStation;
        public readonly float CraftSeconds;
        public readonly bool Hidden;
        public LegacyRecipeDefinition(string id,string output,int count,string station,float seconds,bool hidden,params LegacyItemRequirement[] requirements)
        {Id=id;OutputItemId=output;OutputQuantity=count;RequiredStation=station;CraftSeconds=seconds;Hidden=hidden;Requirements=requirements;}
    }

    // All 32 hand/workbench recipes and station gates ported from game/recipes.py.
    public static class LegacyRecipeCatalog
    {
        private static readonly Dictionary<string,LegacyRecipeDefinition> Recipes = new()
        {
            ["rope"]=new("rope","rope",1,null,1f,false,new("fiber",3)),
            ["axe"]=new("axe","axe",1,null,2f,false,new("wood",3),new("stone",2),new("fiber",2)),
            ["pickaxe"]=new("pickaxe","pickaxe",1,null,2f,false,new("wood",3),new("stone",3),new("fiber",2)),
            ["club"]=new("club","club",1,null,1.5f,false,new("wood",4)),
            ["campfire"]=new("campfire","campfire",1,null,2f,false,new("wood",5),new("stone",4)),
            ["workbench"]=new("workbench","workbench",1,null,3f,false,new("wood",10),new("stone",2),new("rope",1)),
            ["wood_floor"]=new("wood_floor","wood_floor",2,null,1f,false,new("wood",2)),
            ["spear"]=new("spear","spear",1,"workbench",2.5f,false,new("wood",3),new("stone",1),new("rope",1)),
            ["wood_wall"]=new("wood_wall","wood_wall",2,"workbench",1.5f,false,new("wood",5)),
            ["wood_door"]=new("wood_door","wood_door",1,"workbench",2f,false,new("wood",5),new("rope",1)),
            ["chest"]=new("chest","chest",1,"workbench",3f,false,new("wood",8),new("rope",1)),
            ["wood_roof"]=new("wood_roof","wood_roof",2,"workbench",1.5f,false,new("wood",4),new("fiber",2)),
            ["bed"]=new("bed","bed",1,"workbench",3f,false,new("wood",6),new("fiber",6),new("rope",1)),
            ["table"]=new("table","table",1,"workbench",2f,false,new("wood",6)),
            ["chair"]=new("chair","chair",1,"workbench",1.5f,false,new("wood",4)),
            ["shelf"]=new("shelf","shelf",1,"workbench",2f,false,new("wood",5),new("rope",1)),
            ["lamp"]=new("lamp","lamp",1,"workbench",2f,false,new("wood",3),new("stone",2),new("fiber",2)),
            ["bandage"]=new("bandage","bandage",1,null,1.5f,false,new("fiber",4)),
            ["herbal_remedy"]=new("herbal_remedy","herbal_remedy",1,null,2f,false,new("berry",3),new("mushroom",1),new("fiber",1)),
            ["medicine"]=new("medicine","medicine",1,"workbench",3f,false,new("herbal_remedy",1),new("mushroom",2),new("rope",1)),
            ["antidote"]=new("antidote","antidote",1,"workbench",2.5f,false,new("berry",4),new("stone",1),new("fiber",2)),
            ["moss_bandage"]=new("moss_bandage","bandage",1,null,1.5f,false,new("moss",2),new("fiber",1)),
            ["flower_remedy"]=new("flower_remedy","herbal_remedy",1,null,2f,false,new("flower",3),new("mushroom",1)),
            ["herb_antidote"]=new("herb_antidote","antidote",1,"workbench",2.5f,false,new("poison_herb",1),new("berry",2)),
            ["torch"]=new("torch","torch",2,null,1f,false,new("wood",1),new("fiber",2)),
            ["coal_torch"]=new("coal_torch","torch",4,null,1f,false,new("wood",1),new("coal",1)),
            ["rail"]=new("rail","rail",6,"workbench",3f,false,new("wood",2),new("stone",2),new("iron_ore",1)),
            ["minecart"]=new("minecart","minecart",1,"workbench",6f,false,new("wood",8),new("iron_ore",3),new("stone",2)),
            ["elevator"]=new("elevator","elevator",1,"workbench",8f,false,new("wood",10),new("iron_ore",4),new("stone",6),new("fiber",4)),
            ["rail_stop"]=new("rail_stop","rail_stop",1,"workbench",2f,false,new("wood",3),new("stone",2)),
            ["miner_lantern"]=new("miner_lantern","miner_lantern",1,"workbench",4f,true,new("coal",3),new("copper_ore",2),new("wood",2)),
            ["wooden_bowl"]=new("wooden_bowl","wooden_bowl",1,"workbench",1.5f,false,new("wood",2))
        };

        public const int MaximumQueue = 5;
        public static bool TryGet(string id,out LegacyRecipeDefinition recipe)=>Recipes.TryGetValue(id,out recipe);
        public static LegacyRecipeDefinition Get(string id)=>id!=null&&Recipes.TryGetValue(id,out var recipe)?recipe:null;
        public static IReadOnlyCollection<LegacyRecipeDefinition> All=>Recipes.Values;
    }
}
