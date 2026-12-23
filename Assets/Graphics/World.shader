// Palette-coloured, lit, and part of the weather: plants and cloth move in the wind, and whatever is under
// the open sky gets wet or snowed on. The globals come from Weather.cs.
Shader "SnackShack/World"
{
    Properties
    {
        [MainTexture] _BaseMap ("Palette", 2D) = "white" {}
        [MainColor] _BaseColor ("Tint", Color) = (1, 1, 1, 1)
        _Smoothness ("Smoothness", Range(0, 1)) = 0.15
        _Bend ("Bend with height", Float) = 0
        _Flutter ("Flutter", Float) = 0
        _Tips ("Lighter tips, height in metres", Float) = 0
        _Push ("Pushed aside by people", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half4 _BaseColor;
            half _Smoothness, _Bend, _Flutter, _Tips, _Push;
        CBUFFER_END
        TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
        TEXTURE2D(_RoofMap); SAMPLER(sampler_RoofMap);
        float4 _RoofArea;      // xy: corner, zw: 1 / size. zw 0 means there is no map
        float4 _Wind;          // xy: direction, z: strength, w: metres the gusts have travelled
        float4 _Pusher;        // xyz: player's feet
        half _Wet, _Snow;

        float Noise2(float2 p)
        {
            float2 i = floor(p), f = frac(p);
            f = f * f * (3.0 - 2.0 * f);
            float4 h = frac(sin(float4(dot(i, float2(127.1, 311.7)), dot(i + float2(1, 0), float2(127.1, 311.7)), dot(i + float2(0, 1), float2(127.1, 311.7)), dot(i + 1.0, float2(127.1, 311.7)))) * 43758.5453);
            return lerp(lerp(h.x, h.y, f.x), lerp(h.z, h.w, f.x), f.y);
        }

        float3 Sway(float3 p)
        {
            float height = max(p.y, 0.0);
            #if !defined(_STILL)
            if (_Bend + _Flutter > 0.0)
            {
                float gust = Noise2((p.xz - _Wind.xy * _Wind.w) * 0.11);
                float push = _Wind.z * (0.35 + 1.1 * gust);
                float lean = _Bend * pow(height, 1.45) * push;
                float swing = sin(_Time.y * 1.9 + dot(p.xz, float2(0.7, 0.9))) * 0.28 + 0.72;
                p.xz += _Wind.xy * lean * swing;
                p.y -= lean * lean * 0.25;
                float busy = _Flutter * saturate(height * 0.8) * (0.25 + push);
                p += busy * float3(sin(_Time.y * 5.1 + dot(p, float3(3.1, 2.3, 1.7))), 0.6 * sin(_Time.y * 6.3 + dot(p, float3(1.9, 3.7, 2.9))), cos(_Time.y * 4.3 + dot(p, float3(2.7, 1.3, 3.3))));
            }
            if (_Push > 0.0)
            {
                float2 away = p.xz - _Pusher.xz;
                float d = max(length(away), 0.05);
                float force = saturate(1.0 - d / 0.95) * _Push * saturate(height * 2.5);
                p.xz += away / d * force * 0.45;
                p.y -= force * 0.35 * height;
            }
            #endif
            return p;
        }

        /// 1 under the open sky, 0 below a roof.
        half Outside(float3 p)
        {
            if (_RoofArea.z <= 0.0) return 1.0;
            float roof = SAMPLE_TEXTURE2D_LOD(_RoofMap, sampler_RoofMap, (p.xz - _RoofArea.xy) * _RoofArea.zw, 0).r;
            return smoothstep(-0.45, -0.15, p.y - roof);
        }
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForwardOnly" }
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes { float4 position : POSITION; float3 normal : NORMAL; float2 uv : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Varyings { float4 position : SV_POSITION; float2 uv : TEXCOORD0; float3 world : TEXCOORD1; half3 normal : TEXCOORD2; half4 fogLight : TEXCOORD3; half shade : TEXCOORD4; UNITY_VERTEX_OUTPUT_STEREO };

            Varyings vert(Attributes v)
            {
                Varyings o = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                float3 p = TransformObjectToWorld(v.position.xyz);
                o.shade = _Tips > 0.0 ? lerp(0.72, 1.18, saturate(p.y / _Tips)) : 1.0;
                o.world = Sway(p);
                o.normal = TransformObjectToWorldNormal(v.normal);
                o.position = TransformWorldToHClip(o.world);
                o.uv = v.uv;
                half3 lights = 0;
                #if defined(_ADDITIONAL_LIGHTS_VERTEX)
                lights = VertexLighting(o.world, o.normal);
                #endif
                o.fogLight = half4(ComputeFogFactor(o.position.z), lights);
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                half3 normal = normalize(i.normal);
                half3 color = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb * _BaseColor.rgb * i.shade;
                half smooth = _Smoothness;
                if (_Wet + _Snow > 0.0)
                {
                    half open = Outside(i.world), up = saturate(normal.y);
                    half patches = Noise2(i.world.xz * 0.45) * 0.6 + Noise2(i.world.xz * 1.7) * 0.4;
                    half puddle = _Wet * open * smoothstep(0.55, 0.68, patches) * smoothstep(0.97, 1.0, up) * step(i.world.y, 0.12) * step(_Tips, 0.0);
                    color *= 1.0 - open * _Wet * (0.26 + 0.24 * puddle);
                    smooth = lerp(smooth, 0.62, _Wet * open);
                    smooth = lerp(smooth, 0.96, puddle);
                    half white = _Snow * open * smoothstep(0.25, 0.75, up + (patches - 0.5) * 0.35);
                    color = lerp(color, half3(0.88, 0.92, 0.98), white);
                    smooth = lerp(smooth, 0.2, white);
                }

                InputData data = (InputData)0;
                data.positionWS = i.world;
                data.positionCS = i.position;
                data.normalWS = normal;
                data.viewDirectionWS = GetWorldSpaceNormalizeViewDir(i.world);
                data.shadowCoord = TransformWorldToShadowCoord(i.world);
                data.fogCoord = i.fogLight.x;
                data.vertexLighting = i.fogLight.yzw;
                data.bakedGI = SampleSH(normal);
                data.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.position);
                data.shadowMask = half4(1, 1, 1, 1);

                SurfaceData surface = (SurfaceData)0;
                surface.albedo = color;
                surface.smoothness = smooth;
                surface.occlusion = 1;
                surface.alpha = 1;
                half4 lit = UniversalFragmentPBR(data, surface);
                lit.rgb = MixFog(lit.rgb, i.fogLight.x);
                return lit;
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ColorMask 0
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection, _LightPosition;
            struct Attributes { float4 position : POSITION; float3 normal : NORMAL; UNITY_VERTEX_INPUT_INSTANCE_ID };
            float4 vert(Attributes v) : SV_POSITION
            {
                UNITY_SETUP_INSTANCE_ID(v);
                float3 p = Sway(TransformObjectToWorld(v.position.xyz)), n = TransformObjectToWorldNormal(v.normal);
                #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
                float3 way = normalize(_LightPosition - p);
                #else
                float3 way = _LightDirection;
                #endif
                return ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(p, n, way)));
            }
            half4 frag() : SV_Target { return 0; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ColorMask R
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            struct Attributes { float4 position : POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
            float4 vert(Attributes v) : SV_POSITION { UNITY_SETUP_INSTANCE_ID(v); return TransformWorldToHClip(Sway(TransformObjectToWorld(v.position.xyz))); }
            half4 frag(float4 p : SV_POSITION) : SV_Target { return p.z; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormalsOnly" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            struct Attributes { float4 position : POSITION; float3 normal : NORMAL; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Varyings { float4 position : SV_POSITION; float3 normal : TEXCOORD0; };
            Varyings vert(Attributes v)
            {
                UNITY_SETUP_INSTANCE_ID(v);
                Varyings o;
                o.position = TransformWorldToHClip(Sway(TransformObjectToWorld(v.position.xyz)));
                o.normal = TransformObjectToWorldNormal(v.normal);
                return o;
            }
            half4 frag(Varyings i) : SV_Target { return half4(NormalizeNormalPerPixel(i.normal), 0); }
            ENDHLSL
        }
    }
}
