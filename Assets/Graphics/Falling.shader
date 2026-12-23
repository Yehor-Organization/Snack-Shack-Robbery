// Rain, snow, leaves, fireflies and dust, moved entirely by the graphics card in a box that follows the camera.
// The roof map keeps all of it outdoors.
Shader "SnackShack/Falling"
{
    Properties
    {
        _Color ("Colour", Color) = (1, 1, 1, 0.3)
        _Color2 ("Second colour", Color) = (1, 1, 1, 0.3)
        _Size ("Width, length", Vector) = (0.01, 0.5, 0, 0)
        _Speed ("Falling speed, wander, spin, blink", Vector) = (9, 0, 0, 0)
        _Box ("Box size", Vector) = (26, 14, 26, 0)
        _Amount ("Amount", Range(0, 1)) = 1
        _Inside ("Also under roofs", Float) = 0
        [Enum(UnityEngine.Rendering.BlendMode)] _Blend ("Blend", Float) = 10
    }
    SubShader
    {
        Tags { "Queue" = "Transparent+10" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        Blend SrcAlpha [_Blend]
        ZWrite Off
        Cull Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _Color, _Color2;
                float4 _Size, _Speed, _Box;
                float _Amount, _Blend, _Inside;
            CBUFFER_END
            TEXTURE2D(_RoofMap); SAMPLER(sampler_RoofMap);
            float4 _RoofArea, _Wind;
            struct Varyings { float4 position : SV_POSITION; float2 uv : TEXCOORD0; half4 color : TEXCOORD1; };

            Varyings vert(float3 seed : POSITION, float2 corner : TEXCOORD0, float2 pick : TEXCOORD1)
            {
                Varyings o = (Varyings)0;
                o.position = float4(0, 0, -2, 1);
                if (pick.x > _Amount) return o;

                float t = _Time.y, own = 0.8 + 0.4 * pick.y;
                float3 velocity = float3(_Wind.x * _Wind.z * 1.6, -_Speed.x * own, _Wind.y * _Wind.z * 1.6);
                float3 path = float3(velocity.x, velocity.y, velocity.z) * t;
                path += _Speed.y * float3(sin(t * (0.5 + pick.y) + pick.x * 40.0), 0.35 * sin(t * (0.7 + pick.x) + pick.y * 50.0), cos(t * (0.6 + pick.y) + pick.x * 70.0));
                float3 middle = _WorldSpaceCameraPos + float3(0, _Box.y * 0.18, 0);
                float3 p = middle + (frac(seed + (path - middle) / _Box.xyz) - 0.5) * _Box.xyz;
                if (p.y < 0.02) return o;
                if (_Inside < 0.5 && _RoofArea.z > 0.0 && p.y < SAMPLE_TEXTURE2D_LOD(_RoofMap, sampler_RoofMap, (p.xz - _RoofArea.xy) * _RoofArea.zw, 0).r) return o;

                float3 toEye = normalize(_WorldSpaceCameraPos - p), up, side;
                if (_Speed.z > 0.0)
                {
                    float a = t * _Speed.z * (pick.x - 0.5) * 2.0 + pick.y * 30.0, b = t * _Speed.z * 0.7 + pick.x * 20.0;
                    side = float3(cos(a), sin(b) * 0.6, sin(a));
                    up = normalize(cross(side, float3(sin(b), 1, cos(b))));
                }
                else
                {
                    up = normalize(velocity);
                    side = normalize(cross(up, toEye));
                }
                p += side * corner.x * _Size.x + up * corner.y * _Size.y;
                o.position = TransformWorldToHClip(p);
                o.uv = corner;
                o.color = lerp(_Color, _Color2, step(0.5, frac(pick.y * 7.0)));
                float far = distance(p, _WorldSpaceCameraPos);
                o.color.a *= saturate(far * 1.2 - 0.4) * saturate((0.5 * _Box.x - far) * 0.4);
                if (_Speed.w > 0.0) o.color.a *= pow(saturate(sin(t * _Speed.w * own + pick.x * 60.0)), 2.0);
                return o;
            }
            half4 frag(Varyings i) : SV_Target
            {
                half d = saturate(1.0 - length(i.uv));
                return half4(i.color.rgb, i.color.a * saturate(d * 2.2));
            }
            ENDHLSL
        }
    }
}
