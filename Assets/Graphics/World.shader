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
        [HideInInspector] _Creature ("Animal: feet, heading", Vector) = (0, 0, 0, 0)
        [HideInInspector] _Gait ("Leg top, stride, phase, kind", Vector) = (0, 0, 0, 0)
        [HideInInspector] _Head ("Start, length, nod, look", Vector) = (0, 0, 0, 0)
        [HideInInspector] _Tail ("Start, sway, high start, high sway", Vector) = (0, 0, 0, 0)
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
            float4 _Creature, _Gait, _Head, _Tail;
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

        // Bends one stiff model into a walking, looking, tail-swishing animal. Numbers come from Critter.cs.
        float3 Alive(float3 p)
        {
            float2 ahead = float2(sin(_Creature.w), cos(_Creature.w)), right = float2(ahead.y, -ahead.x);
            float2 flat_ = p.xz - _Creature.xz;
            float f = dot(flat_, ahead), s = dot(flat_, right), h = p.y - _Creature.y;
            float two = step(9.5, _Gait.w), kind = _Gait.w - 10.0 * two, f0 = f;
            if (kind > 0.5 && kind < 1.5)
            {
                float low = saturate(1.0 - h / max(_Gait.x, 0.001));
                float turn = _Gait.z + ((two > 0.5 ? s : s * f) > 0.0 ? 0.0 : 3.14159);
                f += sin(turn) * _Gait.y * low;
                h += max(0.0, cos(turn)) * _Gait.y * 0.45 * low + abs(sin(_Gait.z)) * _Gait.y * 0.12 * (1.0 - low);
            }
            else if (kind > 1.5 && kind < 2.5)
                s += sin(_Gait.z - f0 * 2.2 / max(_Gait.x, 0.05)) * _Gait.y * saturate(0.75 - f0 / max(_Gait.x, 0.05));
            else
                h *= 1.0 + 0.012 * sin(_Time.y * 1.8 + _Creature.x);
            float head = smoothstep(0.0, 1.0, (f0 - _Head.x) / max(_Head.y, 0.001)) * step(_Gait.x * 0.6, h);
            h += _Head.z * head;
            s += _Head.w * head;
            float tail = saturate((-f0 - _Tail.x) * 5.0 / max(_Tail.x, 0.02) * 0.5);
            s += _Tail.y * tail * tail;
            if (_Tail.w != 0.0) s += _Tail.w * smoothstep(_Tail.z, _Tail.z * 1.5, h);
            return float3(_Creature.xz + ahead * f + right * s, _Creature.y + h).xzy;
        }

        // loose.x: metres above the plant's own roots, loose.y: 0 for wood and pots, 1 for leaves. Written by props.py.
        // Everything here is smooth across a whole tree, so crowns lean and breathe in one piece instead of wobbling.
        float3 Sway(float3 p, float2 loose)
        {
            if (_Gait.w > 0.5) p = Alive(p);
            float height = max(loose.x, 0.0);
            #if !defined(_STILL)
            if (_Bend + _Flutter > 0.0)
            {
                float gust = Noise2((p.xz - _Wind.xy * _Wind.w) * 0.06);
                float push = _Wind.z * (0.35 + 1.1 * gust);
                push /= 1.0 + 0.2 * push;      // storms bend things further, but do not break them
                float swing = sin(_Time.y * 1.3 + dot(p.xz, float2(0.11, 0.13))) * 0.30 + 0.70;
                float lean = _Bend * height * height / (height + 2.0) * push * swing;
                float busy = _Flutter * loose.y * push;
                float3 q = p;
                p.xz += _Wind.xy * lean;
                p.y -= lean * lean / (2.0 * max(height, 0.3));
                p += busy * float3(sin(_Time.y * 1.7 + dot(q, float3(0.9, 0.6, 0.7))), 0.5 * sin(_Time.y * 2.1 + dot(q, float3(0.7, 0.5, 1.0))), sin(_Time.y * 1.5 + dot(q, float3(0.8, 0.9, 0.6))));
                p += busy * 0.3 * sin(_Time.y * 3.3 + dot(q, float3(2.1, 1.7, 1.9))) * float3(_Wind.y, 0.4, -_Wind.x);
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

            struct Attributes { float4 position : POSITION; float3 normal : NORMAL; float2 uv : TEXCOORD0; float2 loose : TEXCOORD1; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Varyings { float4 position : SV_POSITION; float2 uv : TEXCOORD0; float3 world : TEXCOORD1; half3 normal : TEXCOORD2; half4 fogLight : TEXCOORD3; half shade : TEXCOORD4; UNITY_VERTEX_OUTPUT_STEREO };

            Varyings vert(Attributes v)
            {
                Varyings o = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                float3 p = TransformObjectToWorld(v.position.xyz);
                o.shade = _Tips > 0.0 ? lerp(0.72, 1.18, saturate(v.loose.x / _Tips)) : 1.0;
                o.world = Sway(p, v.loose);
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
            struct Attributes { float4 position : POSITION; float3 normal : NORMAL; float2 loose : TEXCOORD1; UNITY_VERTEX_INPUT_INSTANCE_ID };
            float4 vert(Attributes v) : SV_POSITION
            {
                UNITY_SETUP_INSTANCE_ID(v);
                float3 p = Sway(TransformObjectToWorld(v.position.xyz), v.loose), n = TransformObjectToWorldNormal(v.normal);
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
            struct Attributes { float4 position : POSITION; float2 loose : TEXCOORD1; UNITY_VERTEX_INPUT_INSTANCE_ID };
            float4 vert(Attributes v) : SV_POSITION { UNITY_SETUP_INSTANCE_ID(v); return TransformWorldToHClip(Sway(TransformObjectToWorld(v.position.xyz), v.loose)); }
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
            struct Attributes { float4 position : POSITION; float3 normal : NORMAL; float2 loose : TEXCOORD1; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Varyings { float4 position : SV_POSITION; float3 normal : TEXCOORD0; };
            Varyings vert(Attributes v)
            {
                UNITY_SETUP_INSTANCE_ID(v);
                Varyings o;
                o.position = TransformWorldToHClip(Sway(TransformObjectToWorld(v.position.xyz), v.loose));
                o.normal = TransformObjectToWorldNormal(v.normal);
                return o;
            }
            half4 frag(Varyings i) : SV_Target { return half4(NormalizeNormalPerPixel(i.normal), 0); }
            ENDHLSL
        }
    }
}
