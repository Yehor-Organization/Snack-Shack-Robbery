// Sparks and puffs. Premultiplied: no alpha means pure light, more alpha covers what is behind.
Shader "SnackShack/Spark"
{
    Properties { _BaseMap ("Shape", 2D) = "white" {} _Solid ("Covers what is behind", Range(0, 1)) = 0 }
    SubShader
    {
        Tags { "Queue" = "Transparent+6" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        Blend One OneMinusSrcAlpha
        ZWrite Off
        Cull Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half _Solid;
            CBUFFER_END
            struct Varyings { float4 position : SV_POSITION; float2 uv : TEXCOORD0; half4 color : TEXCOORD1; };
            Varyings vert(float3 at : POSITION, half4 color : COLOR, float2 uv : TEXCOORD0)
            {
                Varyings o;
                o.position = TransformWorldToHClip(TransformObjectToWorld(at));
                o.uv = uv;
                o.color = color;
                return o;
            }
            half4 frag(Varyings i) : SV_Target
            {
                half shape = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).a * i.color.a;
                return half4(i.color.rgb * shape, shape * _Solid);
            }
            ENDHLSL
        }
    }
}
