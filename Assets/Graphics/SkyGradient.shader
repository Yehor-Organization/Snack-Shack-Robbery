Shader "SnackShack/SkyGradient"
{
    Properties
    {
        _Top ("Top", Color) = (0.2, 0.5, 0.8, 1)
        _Middle ("Middle", Color) = (0.5, 0.75, 0.9, 1)
        _Horizon ("Horizon", Color) = (0.9, 0.9, 0.9, 1)
        _Sun ("Sun", Color) = (1, 0.95, 0.8, 1)
        _Stars ("Stars", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags { "Queue" = "Background" "RenderType" = "Background" "PreviewType" = "Skybox" "RenderPipeline" = "UniversalPipeline" }
        Cull Off
        ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _Top, _Middle, _Horizon, _Sun;
                half _Stars;
            CBUFFER_END
            struct Varyings { float4 position : SV_POSITION; float3 way : TEXCOORD0; };
            Varyings vert(float4 position : POSITION)
            {
                Varyings o;
                o.position = TransformObjectToHClip(position.xyz);
                o.way = position.xyz;
                return o;
            }
            half4 frag(Varyings i) : SV_Target
            {
                float3 way = normalize(i.way);
                half3 color = lerp(_Horizon.rgb, _Middle.rgb, smoothstep(0.0, 0.22, way.y));
                color = lerp(color, _Top.rgb, smoothstep(0.12, 0.85, way.y));
                float sun = saturate(dot(way, normalize(_MainLightPosition.xyz)));
                color += _Sun.rgb * (smoothstep(0.9992, 0.9996, sun) + 0.22 * pow(sun, 24.0)) * step(0.0, way.y);
                float3 cell = floor(way * 90.0), at = frac(way * 90.0) - 0.5;
                float pick = frac(sin(dot(cell, float3(12.99, 78.23, 37.72))) * 43758.5);
                color += _Stars * step(0.985, pick) * smoothstep(0.22, 0.05, length(at)) * smoothstep(0.08, 0.4, way.y);
                return half4(color, 1);
            }
            ENDHLSL
        }
    }
}
