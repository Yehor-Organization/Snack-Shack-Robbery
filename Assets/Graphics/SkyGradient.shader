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
            float4 _Wind, _Clouds;     // _Clouds x: cover, y: darkness, z: lightning, from Weather.cs
            float Hash(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }
            float Noise2(float2 p)
            {
                float2 i = floor(p), f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(Hash(i), Hash(i + float2(1, 0)), f.x), lerp(Hash(i + float2(0, 1)), Hash(i + 1.0), f.x), f.y);
            }
            float Puffs(float2 p)
            {
                float v = 0.0, a = 0.5;
                for (int k = 0; k < 5; k++) { v += a * Noise2(p); p = p * 2.03 + 17.3; a *= 0.5; }
                return v;
            }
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
                if (way.y > 0.01 && _Clouds.x > 0.0)
                {
                    float2 at2 = way.xz / (way.y + 0.12) * 1.15 - _Wind.xy * _Wind.w * 0.004;
                    float puff = Puffs(at2), thick = smoothstep(1.0 - _Clouds.x, 1.25 - _Clouds.x, puff + 0.22);
                    float lightSide = saturate((Puffs(at2 - _MainLightPosition.xz * 0.12) - puff) * -2.5 + 0.55);
                    half3 bright = lerp(_Horizon.rgb, half3(1, 1, 1) * max(max(_Middle.r, _Middle.g), _Middle.b) * 1.12, 0.65) + _Sun.rgb * 0.08;
                    half3 cloud = lerp(bright * 0.68, bright, lightSide) * (1.0 - _Clouds.y * 0.62);
                    color = lerp(color, cloud + _Clouds.z * 0.8, thick * smoothstep(0.01, 0.16, way.y) * 0.94);
                }
                color += _Clouds.z * 0.35;
                return half4(color, 1);
            }
            ENDHLSL
        }
    }
}
