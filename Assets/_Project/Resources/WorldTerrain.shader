Shader "WildForge/WorldTerrain"
{
    Properties { _MainTex ("Surface grain", 2D) = "white" {} }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float2 uv : TEXCOORD0; float4 color : COLOR; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; float4 color : COLOR; float3 normalWS : TEXCOORD1; };
            Varyings vert(Attributes v) {
                Varyings o; o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                o.uv=v.uv; o.color=v.color; o.normalWS=TransformObjectToWorldNormal(v.normalOS); return o;
            }
            half4 frag(Varyings i) : SV_Target {
                float grain=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv).r;
                float light=0.72+0.28*saturate(dot(normalize(i.normalWS),normalize(float3(0.4,0.85,0.3))));
                return half4(i.color.rgb * lerp(0.72,1.22,grain) * light,1);
            }
            ENDHLSL
        }
    }
}
