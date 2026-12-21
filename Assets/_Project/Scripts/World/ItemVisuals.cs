using UnityEngine;

namespace WildForge.World
{
    // Shared low-poly item geometry for inventory previews.
    public static class ItemVisuals
    {
        static void P(Transform r, PrimitiveType type, Vector3 p, Vector3 s, Color c, Material m, float z=0)
        {
            var g=GameObject.CreatePrimitive(type);
            g.name="ItemPart"; g.transform.SetParent(r,false);
            g.transform.localPosition=p; g.transform.localScale=s;
            g.transform.localRotation=Quaternion.Euler(0,0,z);
            var col=g.GetComponent<Collider>();
            if(col!=null) { col.enabled=false; Object.Destroy(col); }
            var renderer=g.GetComponent<Renderer>(); renderer.sharedMaterial=m;
            var b=new MaterialPropertyBlock(); b.SetColor("_BaseColor",c); b.SetColor("_Color",c); renderer.SetPropertyBlock(b);
        }
        public static bool Build(Transform r,string id,Material m)
        {
            var wood=new Color(.42f,.24f,.10f); var metal=new Color(.56f,.61f,.65f);
            var dark=new Color(.20f,.22f,.24f); var gold=new Color(.91f,.65f,.16f);
            var green=new Color(.23f,.55f,.20f); var red=new Color(.75f,.16f,.12f);
            if(id=="axe" || id=="pickaxe" || id=="torch")
            {
                P(r,PrimitiveType.Cylinder,new Vector3(0,0,0),new Vector3(.13f,.65f,.13f),wood,m,-25);
                if(id=="axe") P(r,PrimitiveType.Cube,new Vector3(.29f,.48f,0),new Vector3(.55f,.32f,.20f),metal,m,-25);
                if(id=="pickaxe") P(r,PrimitiveType.Cube,new Vector3(.20f,.48f,0),new Vector3(.85f,.16f,.18f),metal,m,-15);
                if(id=="torch") P(r,PrimitiveType.Sphere,new Vector3(.26f,.62f,0),new Vector3(.28f,.42f,.28f),gold,m);
                return true;
            }
            if(id=="workbench" || id=="table" || id=="chair" || id=="bed" || id=="chest" || id=="shelf")
            {
                float top=id=="bed" ? -.08f : .24f;
                P(r,PrimitiveType.Cube,new Vector3(0,top,0),new Vector3(1,.16f,.78f),wood,m);
                for(int x=-1;x<=1;x+=2) for(int z=-1;z<=1;z+=2)
                    P(r,PrimitiveType.Cube,new Vector3(x*.39f,top-.32f,z*.28f),new Vector3(.12f,.6f,.12f),wood,m);
                if(id=="chest") {
                    P(r,PrimitiveType.Cube,new Vector3(0,-.03f,0),new Vector3(.92f,.45f,.72f),wood,m);
                    P(r,PrimitiveType.Cube,new Vector3(0,.12f,-.4f),new Vector3(.16f,.22f,.08f),gold,m);
                }
                if(id=="bed") P(r,PrimitiveType.Cube,new Vector3(-.3f,.05f,0),new Vector3(.32f,.17f,.65f),new Color(.9f,.86f,.73f),m);
                if(id=="chair" || id=="shelf") P(r,PrimitiveType.Cube,new Vector3(0,.53f,.32f),new Vector3(.85f,.55f,.10f),wood,m);
                return true;
            }
            if(id=="diamond" || id=="emerald" || id=="ruby" || id=="sapphire" || id=="amethyst" || id=="crystal_shard" || id=="starstone")
            {
                Color c=id=="ruby"?red:id=="emerald"?green:id=="sapphire"?new Color(.15f,.35f,.85f):id=="amethyst"?new Color(.62f,.28f,.80f):new Color(.35f,.84f,.94f);
                P(r,PrimitiveType.Cube,Vector3.zero,new Vector3(.48f,.48f,.48f),c,m,45);
                P(r,PrimitiveType.Cube,new Vector3(0,.28f,0),new Vector3(.30f,.30f,.30f),c*1.15f,m,45);
                return true;
            }
            if(id.EndsWith("_ore") || id=="coal" || id=="obsidian")
            {
                Color c=id.Contains("gold")?gold:id.Contains("copper")?new Color(.76f,.38f,.20f):dark;
                P(r,PrimitiveType.Sphere,Vector3.zero,new Vector3(.95f,.65f,.8f),dark,m);
                for(int i=0;i<4;i++) P(r,PrimitiveType.Cube,new Vector3((i-1.5f)*.19f,.23f,(i%2-.5f)*.34f),new Vector3(.23f,.19f,.23f),c,m,20);
                return true;
            }
            if(id.Contains("berry") || id=="coconut" || id=="banana" || id=="acorn" || id.Contains("meat"))
            {
                Color c=id.Contains("berry")?red:id=="banana"?gold:id.Contains("meat")?new Color(.72f,.29f,.27f):wood;
                P(r,PrimitiveType.Sphere,Vector3.zero,new Vector3(.75f,.55f,.65f),c,m);
                P(r,PrimitiveType.Sphere,new Vector3(.16f,.29f,0),new Vector3(.30f,.09f,.20f),green,m);
                return true;
            }
            if(id=="lamp" || id=="miner_lantern")
            {
                P(r,PrimitiveType.Cylinder,new Vector3(0,-.43f,0),new Vector3(.38f,.07f,.38f),dark,m);
                P(r,PrimitiveType.Cylinder,new Vector3(0,-.05f,0),new Vector3(.10f,.36f,.10f),metal,m);
                P(r,PrimitiveType.Cube,new Vector3(0,.35f,0),new Vector3(.34f,.30f,.34f),gold,m);
                P(r,PrimitiveType.Cube,new Vector3(0,.52f,0),new Vector3(.43f,.08f,.43f),dark,m);
                return true;
            }
            if(id=="wood_floor" || id=="wood_roof")
            {
                for(int i=0;i<5;i++)
                    P(r,PrimitiveType.Cube,new Vector3((i-2)*.19f,0,0),new Vector3(.18f,.12f,.95f),wood*(.85f+i*.05f),m);
                return true;
            }
            if(id=="wood_wall" || id=="wood_door")
            {
                for(int i=0;i<5;i++)
                    P(r,PrimitiveType.Cube,new Vector3((i-2)*.19f,0,0),new Vector3(.18f,.95f,.12f),wood*(.85f+i*.05f),m);
                if(id=="wood_door") P(r,PrimitiveType.Sphere,new Vector3(.30f,0,-.10f),new Vector3(.13f,.13f,.13f),gold,m);
                return true;
            }
            if(id=="rail" || id=="rail_stop")
            {
                for(int i=0;i<5;i++) P(r,PrimitiveType.Cube,new Vector3(0,-.12f,(i-2)*.19f),new Vector3(.8f,.10f,.11f),wood,m);
                for(int i=-1;i<=1;i+=2) P(r,PrimitiveType.Cube,new Vector3(i*.26f,0,0),new Vector3(.08f,.10f,.95f),metal,m);
                if(id=="rail_stop") P(r,PrimitiveType.Cube,new Vector3(0,.15f,.35f),new Vector3(.8f,.3f,.12f),wood,m);
                return true;
            }
            if(id=="minecart" || id=="elevator")
            {
                P(r,PrimitiveType.Cube,new Vector3(0,-.25f,0),new Vector3(.85f,.12f,.75f),dark,m);
                for(int i=-1;i<=1;i+=2)
                {
                    P(r,PrimitiveType.Cube,new Vector3(i*.38f,0,0),new Vector3(.10f,.45f,.75f),metal,m);
                    P(r,PrimitiveType.Cube,new Vector3(0,0,i*.33f),new Vector3(.75f,.45f,.10f),metal,m);
                }
                return true;
            }

            {
                for(int i=0;i<4;i++) P(r,PrimitiveType.Cube,new Vector3((i-1.5f)*.23f,0,0),new Vector3(.21f,.85f,.15f),wood*(.85f+i*.07f),m);
                return true;
            }
            if(id=="campfire") {
                for(int i=0;i<8;i++) { float a=i*Mathf.PI/4; P(r,PrimitiveType.Sphere,new Vector3(Mathf.Cos(a)*.43f,-.22f,Mathf.Sin(a)*.43f),new Vector3(.25f,.22f,.25f),metal,m); }
                P(r,PrimitiveType.Cylinder,new Vector3(0,-.12f,0),new Vector3(.15f,.35f,.15f),wood,m,65);
                P(r,PrimitiveType.Sphere,new Vector3(0,.15f,0),new Vector3(.34f,.60f,.34f),gold,m); return true;
            }
            if(id=="flower" || id.Contains("mushroom") || id=="poison_herb" || id=="fiber" || id=="moss") {
                P(r,PrimitiveType.Cylinder,new Vector3(0,-.05f,0),new Vector3(.10f,.40f,.10f),green,m);
                Color c=id=="flower"?gold:id.Contains("mushroom")?red:green;
                P(r,PrimitiveType.Sphere,new Vector3(0,.28f,0),new Vector3(.60f,.24f,.60f),c,m);
                P(r,PrimitiveType.Sphere,new Vector3(.20f,-.12f,0),new Vector3(.35f,.14f,.24f),green,m); return true;
            }
            if(id=="sand" || id=="clay" || id=="ash" || id=="manure") {
                Color c=id=="sand"?new Color(.78f,.68f,.42f):id=="clay"?new Color(.60f,.39f,.29f):dark;
                P(r,PrimitiveType.Sphere,Vector3.zero,new Vector3(.95f,.38f,.80f),c,m); return true;
            }
            if(id=="wooden_bowl" || id=="bowl_water" || id=="boiled_water") {
                P(r,PrimitiveType.Cylinder,Vector3.zero,new Vector3(.80f,.18f,.80f),wood,m);
                P(r,PrimitiveType.Cylinder,new Vector3(0,.18f,0),new Vector3(.63f,.02f,.63f),id=="wooden_bowl"?dark:new Color(.20f,.59f,.84f),m); return true;
            }
            if(id=="bandage" || id=="medicine" || id=="herbal_remedy" || id=="antidote") {
                P(r,PrimitiveType.Cylinder,Vector3.zero,new Vector3(.38f,.38f,.38f),new Color(.88f,.85f,.74f),m);
                P(r,PrimitiveType.Cylinder,new Vector3(0,.39f,0),new Vector3(.22f,.10f,.22f),wood,m);
                P(r,PrimitiveType.Cube,new Vector3(0,0,-.19f),new Vector3(.20f,.13f,.04f),red,m); return true;
            }
            if(id=="rope" || id=="ancient_coin" || id=="relic" || id=="recipe_scroll") {
                P(r,PrimitiveType.Cylinder,Vector3.zero,new Vector3(.65f,.13f,.65f),id=="ancient_coin"?gold:wood,m,30);
                P(r,PrimitiveType.Cylinder,new Vector3(0,.15f,0),new Vector3(.42f,.08f,.42f),gold,m,30); return true;
            }
            if(id=="rail" || id=="minecart" || id=="elevator" || id=="rail_stop" || id=="lamp" || id=="miner_lantern") {
                P(r,PrimitiveType.Cube,Vector3.zero,new Vector3(.72f,.45f,.60f),metal,m);
                P(r,PrimitiveType.Cube,new Vector3(0,.27f,0),new Vector3(.52f,.10f,.42f),dark,m); return true;
            }
            return false;
        }
    }
}
