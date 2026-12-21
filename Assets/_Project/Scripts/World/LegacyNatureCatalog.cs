using System;
using System.Collections.Generic;
using WildForge.Interaction;

namespace WildForge.World
{
    // Surface object hit points, guaranteed drops, bonus drops and regrowth ported from game/nature.py.
    public sealed class LegacyNatureDrop
    {
        public readonly string ItemId;
        public readonly int Quantity;
        public LegacyNatureDrop(string itemId,int quantity){ItemId=itemId;Quantity=quantity;}
    }

    public sealed class LegacyNatureBonus
    {
        public readonly string ItemId;
        public readonly int Quantity;
        public readonly float Chance;
        public LegacyNatureBonus(string itemId,int quantity,float chance){ItemId=itemId;Quantity=quantity;Chance=chance;}
    }

    public sealed class LegacyNatureDefinition
    {
        public readonly int HitPoints;
        public readonly float RegrowSeconds;
        public readonly LegacyNatureDrop[] Drops;
        public readonly LegacyNatureBonus[] Bonuses;
        public LegacyNatureDefinition(int hp,float regrow,LegacyNatureDrop[] drops,LegacyNatureBonus[] bonuses=null)
        {HitPoints=hp;RegrowSeconds=regrow;Drops=drops;Bonuses=bonuses??Array.Empty<LegacyNatureBonus>();}
    }

    public static class LegacyNatureCatalog
    {
        private static readonly Dictionary<string,LegacyNatureDefinition> Definitions = new()
        {
            ["oak"]=new(9,900,new[]{new LegacyNatureDrop("wood",6),new LegacyNatureDrop("fiber",1)},new[]{new LegacyNatureBonus("acorn",2,.7f)}),
            ["beech"]=new(7,700,new[]{new LegacyNatureDrop("wood",5),new LegacyNatureDrop("fiber",1)}),
            ["maple_red"]=new(6,650,new[]{new LegacyNatureDrop("wood",4),new LegacyNatureDrop("fiber",1)}),
            ["maple_orange"]=new(6,650,new[]{new LegacyNatureDrop("wood",4),new LegacyNatureDrop("fiber",1)}),
            ["birch_yellow"]=new(5,600,new[]{new LegacyNatureDrop("wood",3),new LegacyNatureDrop("fiber",2)}),
            ["fern"]=new(1,300,new[]{new LegacyNatureDrop("fiber",2)}),
            ["moss_patch"]=new(1,420,new[]{new LegacyNatureDrop("moss",2)}),
            ["flower_red"]=new(1,360,new[]{new LegacyNatureDrop("flower",1)}),
            ["flower_yellow"]=new(1,360,new[]{new LegacyNatureDrop("flower",1)}),
            ["flower_blue"]=new(1,420,new[]{new LegacyNatureDrop("flower",1)},new[]{new LegacyNatureBonus("fiber",1,.3f)}),
            ["leaf_pile"]=new(1,300,new[]{new LegacyNatureDrop("fiber",1)},new[]{new LegacyNatureBonus("acorn",1,.45f),new LegacyNatureBonus("mushroom",1,.1f)}),
            ["fallen_log"]=new(6,1500,new[]{new LegacyNatureDrop("wood",3)},new[]{new LegacyNatureBonus("mushroom",1,.35f)}),
            ["cactus"]=new(3,700,new[]{new LegacyNatureDrop("cactus_flesh",2),new LegacyNatureDrop("fiber",1)}),
            ["dead_bush"]=new(1,400,new[]{new LegacyNatureDrop("fiber",1),new LegacyNatureDrop("wood",1)}),
            ["dead_tree"]=new(4,1200,new[]{new LegacyNatureDrop("wood",3)}),
            ["palm"]=new(6,800,new[]{new LegacyNatureDrop("wood",3),new LegacyNatureDrop("fiber",2)},new[]{new LegacyNatureBonus("coconut",1,.6f)}),
            ["desert_rock"]=new(8,-1,new[]{new LegacyNatureDrop("stone",3),new LegacyNatureDrop("sand",2)}),
            ["pine_snow"]=new(7,800,new[]{new LegacyNatureDrop("wood",5),new LegacyNatureDrop("fiber",1)}),
            ["fir_snow"]=new(8,850,new[]{new LegacyNatureDrop("wood",5),new LegacyNatureDrop("fiber",1)}),
            ["winter_bush"]=new(1,300,new[]{new LegacyNatureDrop("winter_berry",1)}),
            ["snow_rock"]=new(9,-1,new[]{new LegacyNatureDrop("stone",4)}),
            ["reeds"]=new(1,260,new[]{new LegacyNatureDrop("fiber",3)}),
            ["lily"]=new(1,400,new[]{new LegacyNatureDrop("flower",1)}),
            ["swamp_tree"]=new(6,700,new[]{new LegacyNatureDrop("wood",4),new LegacyNatureDrop("fiber",2)}),
            ["clay_deposit"]=new(1,600,new[]{new LegacyNatureDrop("clay",2)}),
            ["mineral_rock"]=new(12,-1,new[]{new LegacyNatureDrop("stone",3),new LegacyNatureDrop("copper_ore",1)}),
            ["jungle_tree"]=new(9,800,new[]{new LegacyNatureDrop("wood",6),new LegacyNatureDrop("fiber",2)}),
            ["banana_tree"]=new(4,700,new[]{new LegacyNatureDrop("banana",2),new LegacyNatureDrop("fiber",2)}),
            ["fruit_bush"]=new(1,260,new[]{new LegacyNatureDrop("tropical_fruit",1)}),
            ["poison_plant"]=new(1,400,new[]{new LegacyNatureDrop("poison_herb",1)}),
            ["coconut"]=new(1,600,new[]{new LegacyNatureDrop("coconut",1)}),
            ["obsidian_rock"]=new(16,-1,new[]{new LegacyNatureDrop("obsidian",2)}),
            ["crystal_rock"]=new(14,-1,new[]{new LegacyNatureDrop("crystal_shard",2)}),
            ["ash_pile"]=new(1,500,new[]{new LegacyNatureDrop("ash",2)}),
            ["giant_mushroom"]=new(6,800,new[]{new LegacyNatureDrop("mushroom",3),new LegacyNatureDrop("fiber",2)}),
            ["glow_mushroom"]=new(1,500,new[]{new LegacyNatureDrop("glow_mushroom",1)}),
            ["mushroom_purple"]=new(1,450,new[]{new LegacyNatureDrop("purple_mushroom",1)}),
            ["mushroom"]=new(1,420,new[]{new LegacyNatureDrop("mushroom",1)}),
            ["rock"]=new(6,-1,new[]{new LegacyNatureDrop("stone",3)}),
            ["boulder"]=new(12,-1,new[]{new LegacyNatureDrop("stone",8)}),
            ["pebble"]=new(1,-1,new[]{new LegacyNatureDrop("stone",1)})
        };

        public static float GetRegrowSeconds(string kind) =>
            kind != null && Definitions.TryGetValue(kind,out var definition) ? definition.RegrowSeconds : -1f;

        public static bool CanRegrow(string kind) => GetRegrowSeconds(kind) > 0f;

        public static void ConfigureHarvestable(HarvestableNode node,string kind,Random random)
        {
            if(node==null || kind==null || !Definitions.TryGetValue(kind,out var definition)) return;
            node.sourceKind=kind;
            node.regrowSeconds=definition.RegrowSeconds;
            node.hitsRequired=definition.HitPoints;
            node.drops.Clear();
            foreach(var drop in definition.Drops)
                node.drops.Add(new HarvestDrop(drop.ItemId,drop.Quantity));
            foreach(var bonus in definition.Bonuses)
                if(random!=null && random.NextDouble()<bonus.Chance)
                    node.drops.Add(new HarvestDrop(bonus.ItemId,bonus.Quantity));
            if(node.drops.Count>0)
            {
                node.itemId=node.drops[0].itemId;
                node.yield=node.drops[0].quantity;
            }
        }
    }
}
