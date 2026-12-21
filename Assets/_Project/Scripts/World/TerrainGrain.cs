using UnityEngine;

namespace WildForge.World
{
    public static class TerrainGrain
    {
        public static Texture2D Create()
        {
            const int n = 128;
            var texture = new Texture2D(n,n,TextureFormat.RGBA32,true) {
                name="Procedural surface grain", wrapMode=TextureWrapMode.Repeat,
                filterMode=FilterMode.Trilinear
            };
            var pixels = new Color32[n*n];
            var random = new System.Random(47219);
            for (int y=0;y<n;y++)
            for (int x=0;x<n;x++)
            {
                // Periodic low-frequency variation plus fine mineral grain.
                float a = Mathf.Sin(x*2*Mathf.PI/n*4)*Mathf.Cos(y*2*Mathf.PI/n*5);
                int v = Mathf.Clamp((int)(150 + 24*a + random.Next(-34,35)),0,255);
                pixels[y*n+x]=new Color32((byte)v,(byte)v,(byte)v,255);
            }
            texture.SetPixels32(pixels);
            texture.Apply(true,false);
            return texture;
        }
    }
}
