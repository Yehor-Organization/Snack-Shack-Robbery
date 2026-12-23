// Flat scenery far behind each map. Vertex colour, alpha: lit window. uv.x: how hazy, uv.y: metres of sway.
Shader "SnackShack/Backdrop"
{
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry+10" "RenderPipeline" = "UniversalPipeline" }
        Cull Off
        Pass
        {
            Tags { "LightMode" = "UniversalForwardOnly" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            struct Attributes { float4 position : POSITION; half4 color : COLOR; float2 uv : TEXCOORD0; };
            struct Varyings { float4 position : SV_POSITION; half4 color : COLOR; float2 haze : TEXCOORD0; };
            Varyings vert(Attributes v)
            {
                Varyings o;
                float3 world = TransformObjectToWorld(v.position.xyz);
                world.x += sin(_Time.y * 1.3 + world.x * 0.21 + world.z * 0.17) * v.uv.y;
                o.position = TransformWorldToHClip(world);
                o.color = v.color;
                float d = distance(world, _WorldSpaceCameraPos);
                // Weather fog hides it too, only later than real things, or nothing would be left on a clear day.
                float clear = saturate(unity_FogParams.z * d * 0.34 + unity_FogParams.w);
                o.haze = float2(1.0 - (1.0 - v.uv.x) * clear, 0);
                return o;
            }
            half4 frag(Varyings i) : SV_Target
            {
                half3 light = SampleSH(half3(0, 0.6, 0.8)) * 0.9 + _MainLightColor.rgb * 0.42;
                half3 col = i.color.rgb * light;
                col = lerp(col, half3(1.0, 0.78, 0.42), i.color.a);
                return half4(lerp(col, unity_FogColor.rgb, i.haze.x * (1.0 - 0.5 * i.color.a)), 1);
            }
            ENDHLSL
        }
    }
}
