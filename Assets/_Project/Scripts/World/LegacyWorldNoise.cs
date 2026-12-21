using System;
using System.Text;
using UnityEngine;

namespace WildForge.World
{
    // Deterministic noise ported from WildForge-Survival v1.0.0.3.3 game/world.py.
    public static class LegacyWorldNoise
    {
        public static int DeriveSeed(int seed, string name)
        {
            var bytes=Encoding.UTF8.GetBytes(seed.ToString()+":"+name);
            uint crc=0xffffffffu;
            foreach(var b in bytes)
            {
                crc^=b;
                for(var i=0;i<8;i++) crc=(crc&1u)!=0?(crc>>1)^0xedb88320u:crc>>1;
            }
            return (int)((crc^0xffffffffu)&0x7fffffffu);
        }

        public static float Hash2(int seed,int x,int y)
        {
            unchecked
            {
                uint h=(uint)(x*374761393+y*668265263+seed*2246822519);
                h=((h^(h>>13))*1274126177u);
                h^=h>>16;
                return h/4294967295f;
            }
        }

        public static float ValueNoise(int seed,float x,float y)
        {
            var x0=Mathf.FloorToInt(x); var y0=Mathf.FloorToInt(y);
            var fx=x-x0; var fy=y-y0;
            var sx=fx*fx*(3f-2f*fx); var sy=fy*fy*(3f-2f*fy);
            var a=Hash2(seed,x0,y0); var b=Hash2(seed,x0+1,y0);
            var c=Hash2(seed,x0,y0+1); var d=Hash2(seed,x0+1,y0+1);
            var top=Mathf.Lerp(a,b,sx); var bottom=Mathf.Lerp(c,d,sx);
            return Mathf.Lerp(top,bottom,sy);
        }

        public static float Fbm(int seed,float x,float y,float scale,int octaves=4)
        {
            var total=0f; var amplitude=1f; var norm=0f; var frequency=1f/scale;
            for(var i=0;i<octaves;i++)
            {
                total+=ValueNoise(seed+i*1013,x*frequency,y*frequency)*amplitude;
                norm+=amplitude; amplitude*=.5f; frequency*=2f;
            }
            return total/norm;
        }

        public static float Stretch(float value) => Mathf.Clamp01((value-.5f)*1.7f+.5f);
    }
}
