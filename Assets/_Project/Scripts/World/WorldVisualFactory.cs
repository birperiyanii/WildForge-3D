using UnityEngine;

namespace WildForge.World
{
    // Runtime low-poly models. Geometry is local to the resource root; only the root
    // owns a collider and gameplay components.
    public static class WorldVisualFactory
    {
        static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        static readonly int ColorId = Shader.PropertyToID("_Color");
        static MaterialPropertyBlock block;
        static readonly System.Collections.Generic.Dictionary<PrimitiveType, Mesh> meshes = new();
        static Mesh SharedMesh(PrimitiveType type)
        {
            if (meshes.TryGetValue(type, out var mesh) && mesh != null) return mesh;
            var source = GameObject.CreatePrimitive(type);
            source.SetActive(false);
            mesh = source.GetComponent<MeshFilter>().sharedMesh;
            meshes[type] = mesh;
            Object.Destroy(source);
            return mesh;
        }

        static void Part(Transform root, PrimitiveType type, Vector3 pos, Vector3 size, Color color, Material material, float tilt = 0f)
        {
            var go = new GameObject("ModelPart");
            go.transform.SetParent(root, false);
            go.transform.localPosition = pos;
            go.transform.localScale = size;
            go.transform.localRotation = Quaternion.Euler(0, 0, tilt);
            go.AddComponent<MeshFilter>().sharedMesh = SharedMesh(type);
            var renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            if (block == null) block = new MaterialPropertyBlock();
            block.Clear();
            block.SetColor(BaseColor, color);
            block.SetColor(ColorId, color);
            renderer.SetPropertyBlock(block);
        }

        public static void Build(Transform root, string key, Vector3 scale, Color baseColor, Material material)
        {
            float h = Mathf.Max(.5f, scale.y), w = Mathf.Max(.5f, scale.x);
            string k = key.ToLowerInvariant();
            if (k == "wood")
            {
                for (int i=0;i<3;i++)
                {
                    var pos=new Vector3((i-1)*w*.25f,-h*.15f+(i==1?h*.24f:0),0);
                    Part(root,PrimitiveType.Cylinder,pos,new Vector3(w*.24f,h*.32f,w*.24f),new Color(.34f,.19f,.08f),material,90);
                }
                return;
            }
            if (k == "palm" || k == "banana_tree")
            {
                var bark = new Color(.42f,.29f,.15f);
                for (int i=0;i<5;i++)
                    Part(root,PrimitiveType.Cylinder,new Vector3(w*.035f*i,-h*.36f+i*h*.17f,0),new Vector3(w*.14f,h*.12f,w*.14f),bark,material,-8);
                for (int i=0;i<7;i++)
                {
                    float a=i*Mathf.PI*2f/7f;
                    var leaf=new GameObject("Frond");
                    leaf.transform.SetParent(root,false);
                    leaf.transform.localPosition=new Vector3(w*.14f,h*.40f,0);
                    leaf.transform.localRotation=Quaternion.Euler(0,i*360f/7f,0);
                    Part(leaf.transform,PrimitiveType.Sphere,new Vector3(w*.27f,0,0),new Vector3(w*.64f,h*.10f,w*.20f),new Color(.22f,.48f,.15f),material,-12);
                }
                return;
            }
            if (k.Contains("mushroom") || k.Contains("shroom"))
            {
                Part(root,PrimitiveType.Cylinder,new Vector3(0,-h*.12f,0),new Vector3(w*.22f,h*.36f,w*.22f),new Color(.79f,.72f,.57f),material);
                Part(root,PrimitiveType.Sphere,new Vector3(0,h*.22f,0),new Vector3(w*.90f,h*.28f,w*.90f),baseColor,material);
                for(int i=0;i<4;i++)
                {
                    float a=i*Mathf.PI*.5f;
                    Part(root,PrimitiveType.Sphere,new Vector3(Mathf.Cos(a)*w*.22f,h*.32f,Mathf.Sin(a)*w*.22f),new Vector3(w*.12f,h*.05f,w*.12f),new Color(.85f,.77f,.64f),material);
                }
                return;
            }
            if (k.Contains("bush") || k.Contains("berry"))
            {
                for(int i=0;i<3;i++)
                    Part(root,PrimitiveType.Sphere,new Vector3((i-1)*w*.22f,0,0),new Vector3(w*.56f,h*.72f,w*.75f),baseColor*(.85f+i*.1f),material);
                for(int i=0;i<5;i++)
                    Part(root,PrimitiveType.Sphere,new Vector3((i-2)*w*.15f,h*.15f,((i%2)*2-1)*w*.29f),new Vector3(w*.12f,h*.13f,w*.12f),new Color(.68f,.17f,.22f),material);
                return;
            }
            if (k == "giant_mushroom")
            {
                Part(root,PrimitiveType.Cylinder,new Vector3(0,-h*.13f,0),new Vector3(w*.19f,h*.34f,w*.19f),new Color(.78f,.69f,.58f),material);
                Part(root,PrimitiveType.Sphere,new Vector3(0,h*.25f,0),new Vector3(w,h*.34f,w),new Color(.68f,.30f,.42f),material);
                for(int i=0;i<6;i++)
                {
                    float a=i*Mathf.PI/3f;
                    Part(root,PrimitiveType.Sphere,new Vector3(Mathf.Cos(a)*w*.28f,h*.37f,Mathf.Sin(a)*w*.28f),new Vector3(w*.12f,h*.045f,w*.12f),new Color(.90f,.77f,.70f),material);
                }
                return;
            }
            if (k == "stone") k = "rock";
            bool tree = k.Contains("tree") || k == "oak" || k == "beech" || k.Contains("maple") || k.Contains("birch") || k.Contains("pine") || k.Contains("fir") || k == "palm";
            if (tree)
            {
                var bark = new Color(.32f,.20f,.11f);
                if (k.Contains("birch")) bark = new Color(.78f,.75f,.62f);
                Part(root, PrimitiveType.Cylinder, new Vector3(0,-h*.12f,0), new Vector3(w*.15f,h*.38f,w*.15f), bark, material);
                if (k == "dead_tree")
                {
                    Part(root,PrimitiveType.Cylinder,new Vector3(w*.12f,h*.13f,0),new Vector3(w*.09f,h*.23f,w*.09f),bark,material,-42);
                    Part(root,PrimitiveType.Cylinder,new Vector3(-w*.13f,h*.22f,0),new Vector3(w*.08f,h*.19f,w*.08f),bark,material,48);
                    return;
                }
                Color leaf = new Color(.20f,.43f,.17f);
                if (k.Contains("snow") || k.Contains("fir")) leaf = new Color(.25f,.43f,.36f);
                if (k.Contains("maple")) leaf = k.Contains("red") ? new Color(.72f,.18f,.08f) : new Color(.82f,.38f,.08f);
                if (k.Contains("birch")) leaf = new Color(.60f,.68f,.28f);
                if (k.Contains("pine") || k.Contains("fir"))
                {
                    for (int i=0;i<3;i++)
                        Part(root, PrimitiveType.Cylinder, new Vector3(0,h*(.10f+i*.18f),0), new Vector3(w*(.85f-i*.20f),h*.13f,w*(.85f-i*.20f)),leaf,material);
                }
                else
                {
                    Part(root, PrimitiveType.Sphere, new Vector3(0,h*.34f,0), new Vector3(w*.92f,h*.42f,w*.92f),leaf,material);
                    Part(root, PrimitiveType.Sphere, new Vector3(w*.30f,h*.20f,0), new Vector3(w*.55f,h*.30f,w*.60f),leaf*.85f,material);
                    Part(root, PrimitiveType.Sphere, new Vector3(-w*.28f,h*.23f,w*.10f), new Vector3(w*.55f,h*.32f,w*.60f),leaf*1.12f,material);
                }
                if (k.Contains("snow"))
                {
                    Part(root,PrimitiveType.Sphere,new Vector3(0,h*.48f,0),new Vector3(w*.52f,h*.12f,w*.52f),new Color(.86f,.92f,.95f),material);
                }
                return;
            }
            if (k.Contains("rock") || k == "boulder" || k == "pebble" || k.Contains("pillar") || k.Contains("statue"))
            {
                Part(root, k.Contains("pillar") ? PrimitiveType.Cylinder : PrimitiveType.Sphere, Vector3.zero, new Vector3(w,h,w*.85f), baseColor, material, 12);
                Part(root, PrimitiveType.Sphere, new Vector3(w*.23f,-h*.15f,w*.18f), new Vector3(w*.48f,h*.55f,w*.50f), baseColor*.85f, material);
                return;
            }
            if (k == "cactus")
            {
                var green=new Color(.22f,.48f,.24f);
                Part(root,PrimitiveType.Capsule,Vector3.zero,new Vector3(w*.27f,h*.85f,w*.27f),green,material);
                Part(root,PrimitiveType.Capsule,new Vector3(w*.22f,-h*.03f,0),new Vector3(w*.16f,h*.40f,w*.16f),green,material,-20);
                Part(root,PrimitiveType.Capsule,new Vector3(-w*.22f,h*.10f,0),new Vector3(w*.16f,h*.35f,w*.16f),green,material,20);
                return;
            }
            if (k == "ancient_pillar" || k == "ruin_statue")
            {
                Part(root,PrimitiveType.Cube,new Vector3(0,-h*.38f,0),new Vector3(w*.85f,h*.20f,w*.85f),baseColor*.8f,material);
                Part(root,PrimitiveType.Cylinder,new Vector3(0,0,0),new Vector3(w*.40f,h*.40f,w*.40f),baseColor,material);
                Part(root,PrimitiveType.Cube,new Vector3(0,h*.36f,0),new Vector3(w*.65f,h*.15f,w*.65f),baseColor*1.1f,material);
                return;
            }
            if (k.Contains("grass") || k.Contains("fern") || k.Contains("reeds") || k.Contains("cactus"))
            {
                for (int i=0;i<5;i++)
                    Part(root, PrimitiveType.Cylinder, new Vector3((i-2)*w*.14f,-h*.12f,((i%2)-.5f)*w*.25f), new Vector3(w*.08f,h*.38f,w*.08f),baseColor,material,(i-2)*12);
                return;
            }
            if (k.Contains("flower") || k.Contains("mushroom") || k.Contains("shroom"))
            {
                Part(root,PrimitiveType.Cylinder,new Vector3(0,-h*.12f,0),new Vector3(w*.12f,h*.3f,w*.12f),new Color(.72f,.66f,.49f),material);
                Part(root,PrimitiveType.Sphere,new Vector3(0,h*.17f,0),new Vector3(w*.62f,h*.22f,w*.62f),baseColor,material);
                return;
            }
            Part(root,PrimitiveType.Sphere,Vector3.zero,new Vector3(w*.85f,h*.65f,w*.75f),baseColor,material);
            Part(root,PrimitiveType.Sphere,new Vector3(w*.25f,h*.12f,0),new Vector3(w*.48f,h*.45f,w*.48f),baseColor*.85f,material);
        }
    }
}
