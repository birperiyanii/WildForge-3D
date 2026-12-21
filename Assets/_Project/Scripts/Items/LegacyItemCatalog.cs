using System.Collections.Generic;

namespace WildForge.Items
{
    public sealed class LegacyItemDefinition
    {
        public readonly string Id;
        public readonly string DisplayName;
        public readonly string Category;
        public readonly int MaxStack;
        public readonly bool IsMaterial;
        public readonly float Food;
        public readonly float Water;
        public readonly float Damage;
        public readonly float Durability;
        public readonly string Tool;
        public readonly string Place;
        public LegacyItemDefinition(string id,string name,string category,int stack,bool material=false,
            float food=0,float water=0,float damage=0,float durability=0,string tool=null,string place=null)
        {
            Id=id; DisplayName=name; Category=category; MaxStack=stack; IsMaterial=material;
            Food=food; Water=water; Damage=damage; Durability=durability; Tool=tool; Place=place;
        }
    }

    // Full item identity, category and stack-limit port from WildForge-Survival v1.0.0.3.3 game/items.py.
    public static class LegacyItemCatalog
    {
        private static readonly Dictionary<string,LegacyItemDefinition> Items = new()
        {
            ["wood"]=new("wood","Odun","resource",50,true), ["stone"]=new("stone","Taş","resource",50,true),
            ["fiber"]=new("fiber","Bitki Lifi","resource",50,true), ["flower"]=new("flower","Kır Çiçeği","resource",30,true),
            ["moss"]=new("moss","Yosun","resource",30,true), ["sand"]=new("sand","Kum","resource",50,true),
            ["clay"]=new("clay","Kil","resource",50,true), ["copper_ore"]=new("copper_ore","Bakır Cevheri","resource",50,true),
            ["poison_herb"]=new("poison_herb","Zehirli Ot","resource",20,true), ["obsidian"]=new("obsidian","Obsidyen","resource",30,true),
            ["crystal_shard"]=new("crystal_shard","Kristal Parçası","resource",30,true), ["ash"]=new("ash","Kül","resource",50,true),
            ["tin_ore"]=new("tin_ore","Kalay Cevheri","resource",50,true), ["iron_ore"]=new("iron_ore","Demir Cevheri","resource",50,true),
            ["coal"]=new("coal","Kömür","resource",50,true), ["silver_ore"]=new("silver_ore","Gümüş Cevheri","resource",50,true),
            ["gold_ore"]=new("gold_ore","Altın Cevheri","resource",50,true), ["diamond"]=new("diamond","Elmas","resource",20,true),
            ["emerald"]=new("emerald","Zümrüt","resource",20,true), ["ruby"]=new("ruby","Yakut","resource",20,true),
            ["sapphire"]=new("sapphire","Safir","resource",20,true), ["amethyst"]=new("amethyst","Ametist","resource",30,true),
            ["crystal_ore"]=new("crystal_ore","Kristal Cevheri","resource",20,true), ["starstone"]=new("starstone","Yıldız Taşı","resource",10,true),
            ["ancient_coin"]=new("ancient_coin","Antik Sikke","resource",50), ["relic"]=new("relic","Antik Eser","resource",5),
            ["rope"]=new("rope","Halat","material",30,true),
            ["berry"]=new("berry","Orman Meyvesi","food",20,false,10,4),
            ["mushroom"]=new("mushroom","Mantar","food",20,false,14),
            ["toxic_mushroom"]=new("toxic_mushroom","Zehirli Mantar","food",20,false,4),
            ["acorn"]=new("acorn","Meşe Palamudu","food",30,false,5),
            ["cactus_flesh"]=new("cactus_flesh","Kaktüs Özü","food",20,false,6,14),
            ["winter_berry"]=new("winter_berry","Kış Meyvesi","food",20,false,9,3),
            ["coconut"]=new("coconut","Hindistan Cevizi","food",10,false,10,18),
            ["banana"]=new("banana","Muz","food",20,false,16,2),
            ["tropical_fruit"]=new("tropical_fruit","Tropikal Meyve","food",20,false,12,8),
            ["glow_mushroom"]=new("glow_mushroom","Parlayan Mantar","food",20,false,8),
            ["purple_mushroom"]=new("purple_mushroom","Mor Mantar","food",20,false,5),
            ["raw_meat"]=new("raw_meat","Çiğ Et","food",10,false,8),
            ["cooked_meat"]=new("cooked_meat","Pişmiş Et","food",10,false,38),
            ["bowl_water"]=new("bowl_water","Kase Su","drink",5,false,0,30),
            ["boiled_water"]=new("boiled_water","Kaynamış Su","drink",5,false,0,35),
            ["bandage"]=new("bandage","Basit Bandaj","medical",10), ["herbal_remedy"]=new("herbal_remedy","Bitkisel İyileştirici","medical",5),
            ["medicine"]=new("medicine","Temel İlaç","medical",5), ["antidote"]=new("antidote","Panzehir","medical",5),
            ["axe"]=new("axe","Basit Balta","tool",1,false,0,0,3,60,"axe"),
            ["pickaxe"]=new("pickaxe","Basit Kazma","tool",1,false,0,0,2,120,"pickaxe"),
            ["club"]=new("club","Ahşap Sopa","weapon",1,false,0,0,4,50),
            ["spear"]=new("spear","Ahşap Mızrak","weapon",1,false,0,0,6,40),
            ["wooden_bowl"]=new("wooden_bowl","Ahşap Kase","other",5),
            ["manure"]=new("manure","Hayvan Gübresi","resource",30,true),
            ["torch"]=new("torch","Meşale","tool",1,false,0,0,1,240,"light"),
            ["miner_lantern"]=new("miner_lantern","Madenci Feneri","tool",1,false,0,0,1,900,"light"),
            ["recipe_scroll"]=new("recipe_scroll","Eski Tarif Parşömeni","other",5),
            ["rail"]=new("rail","Ray","placeable",50,false,0,0,0,0,null,"rail"),
            ["minecart"]=new("minecart","Maden Arabası","placeable",2,false,0,0,0,0,null,"minecart"),
            ["elevator"]=new("elevator","Asansör","placeable",4,false,0,0,0,0,null,"elevator"),
            ["rail_stop"]=new("rail_stop","Ray Durağı","placeable",10,false,0,0,0,0,null,"rail_stop"),
            ["campfire"]=new("campfire","Kamp Ateşi","placeable",5,false,0,0,0,0,null,"campfire"),
            ["workbench"]=new("workbench","Çalışma Tezgâhı","placeable",2,false,0,0,0,0,null,"workbench"),
            ["wood_roof"]=new("wood_roof","Ahşap Çatı","placeable",30,false,0,0,0,0,null,"wood_roof"),
            ["bed"]=new("bed","Yatak","placeable",1,false,0,0,0,0,null,"bed"),
            ["table"]=new("table","Masa","placeable",5,false,0,0,0,0,null,"table"),
            ["chair"]=new("chair","Sandalye","placeable",5,false,0,0,0,0,null,"chair"),
            ["shelf"]=new("shelf","Raf","placeable",5,false,0,0,0,0,null,"shelf"),
            ["lamp"]=new("lamp","Fener Direği","placeable",5,false,0,0,0,0,null,"lamp"),
            ["wood_floor"]=new("wood_floor","Ahşap Zemin","placeable",30,false,0,0,0,0,null,"wood_floor"),
            ["wood_wall"]=new("wood_wall","Ahşap Duvar","placeable",30,false,0,0,0,0,null,"wood_wall"),
            ["wood_door"]=new("wood_door","Basit Kapı","placeable",10,false,0,0,0,0,null,"wood_door"),
            ["chest"]=new("chest","Sandık","placeable",5,false,0,0,0,0,null,"chest")
        };

        public static bool TryGet(string id,out LegacyItemDefinition definition) => Items.TryGetValue(id,out definition);
        public static LegacyItemDefinition Get(string id) => id!=null && Items.TryGetValue(id,out var item) ? item : null;
        public static int GetStackSize(string id) => Get(id)?.MaxStack ?? 99;
        public static string GetDisplayName(string id) => Get(id)?.DisplayName ?? id ?? string.Empty;
        public static IReadOnlyCollection<LegacyItemDefinition> All => Items.Values;
    }
}
