using UnityEngine;

namespace WildForge.Player
{
    public static class PlayerVisual
    {
        static void Part(Transform root, PrimitiveType shape, Vector3 pos, Vector3 size, Color color)
        {
            var part = GameObject.CreatePrimitive(shape);
            part.name = "BodyPart";
            part.layer = 2;
            part.transform.SetParent(root,false);
            part.transform.localPosition = pos;
            part.transform.localScale = size;
            var collider = part.GetComponent<Collider>();
            if (collider != null) { collider.enabled=false; Object.Destroy(collider); }
            var renderer = part.GetComponent<Renderer>();
            var block = new MaterialPropertyBlock();
            block.SetColor("_BaseColor",color);
            block.SetColor("_Color",color);
            renderer.SetPropertyBlock(block);
        }
        public static GameObject Build(Transform player)
        {
            var root = new GameObject("PlayerModel");
            root.layer=2;
            root.transform.SetParent(player,false);
            var cloth=new Color(.23f,.35f,.30f);
            var pants=new Color(.16f,.20f,.25f);
            var skin=new Color(.76f,.53f,.37f);
            var boots=new Color(.23f,.15f,.10f);
            Part(root.transform,PrimitiveType.Cube,new Vector3(0,1.12f,0),new Vector3(.52f,.58f,.27f),cloth);
            Part(root.transform,PrimitiveType.Sphere,new Vector3(0,1.59f,0),new Vector3(.36f,.42f,.36f),skin);
            Part(root.transform,PrimitiveType.Sphere,new Vector3(0,1.76f,-.02f),new Vector3(.39f,.19f,.39f),boots);
            for(int side=-1;side<=1;side+=2)
            {
                Part(root.transform,PrimitiveType.Cube,new Vector3(side*.14f,.56f,0),new Vector3(.21f,.57f,.23f),pants);
                Part(root.transform,PrimitiveType.Cube,new Vector3(side*.14f,.15f,.06f),new Vector3(.23f,.22f,.38f),boots);
                Part(root.transform,PrimitiveType.Cube,new Vector3(side*.36f,1.08f,0),new Vector3(.17f,.49f,.22f),cloth);
                Part(root.transform,PrimitiveType.Sphere,new Vector3(side*.36f,.80f,0),new Vector3(.17f,.20f,.17f),skin);
            }
            return root;
        }
    }
}
