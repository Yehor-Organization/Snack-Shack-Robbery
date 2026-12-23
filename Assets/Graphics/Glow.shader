// Everything soft that hangs in the air: lamp halos, sunbeams, ground mist and birds. One mesh, one draw call.
// Colours are premultiplied: no alpha means pure light, more alpha covers what is behind.
Shader "SnackShack/Glow"
{
    SubShader
    {
        Tags { "Queue" = "Transparent+5" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        Blend One OneMinusSrcAlpha
        ZWrite Off
        Cull Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            float4 _Wind;
            float _AirFar;
            struct Varyings { float4 position : SV_POSITION; float4 uv : TEXCOORD0; half4 color : TEXCOORD1; float2 drift : TEXCOORD2; };

            // place.xy: corner, place.z: kind (0 halo, 1 beam, 2 mist, 3 wing), place.w: a random number
            Varyings vert(float3 at : POSITION, float3 axis : NORMAL, half4 color : COLOR, float4 place : TEXCOORD0, float2 size : TEXCOORD1)
            {
                Varyings o = (Varyings)0;
                float t = _Time.y, own = place.w;
                float2 corner = place.xy;
                float3 p = at, eye = _WorldSpaceCameraPos;
                float strength = 1.0;
                if (place.z < 0.5)
                {
                    float3 toEye = eye - at;
                    float far = length(toEye);
                    toEye /= max(far, 0.001);
                    float3 side = normalize(cross(float3(0, 1, 0), toEye) + float3(0.0001, 0, 0)), up = cross(toEye, side);
                    p += toEye * min(0.45, far * 0.4) + (side * corner.x + up * corner.y) * size.x;
                    strength = saturate(far * 0.5 - 0.5) * saturate(1.3 - far / _AirFar) * (0.93 + 0.07 * sin(t * 2.3 + own * 40.0));
                }
                else if (place.z < 1.5)
                {
                    float3 toEye = eye - at;
                    float3 side = normalize(cross(axis, toEye) + float3(0.0001, 0, 0));
                    p += side * corner.x * size.x + axis * corner.y * size.y;
                    // Looking along a beam, or standing in it, would show it is flat.
                    strength = saturate(length(cross(axis, toEye)) * 0.7 - 0.5) * saturate(1.4 - length(toEye) / _AirFar);
                    strength *= 0.75 + 0.25 * sin(t * 0.35 + own * 30.0);
                }
                else if (place.z < 2.5)
                {
                    p.xz += _Wind.xy * (frac(_Wind.w * 0.012 + own) - 0.5) * 16.0;
                    strength = saturate(1.0 - abs(frac(_Wind.w * 0.012 + own) - 0.5) * 2.0) * 1.6;
                    float3 toEye = float3(eye.x - p.x, 0, eye.z - p.z);
                    float far = length(toEye);
                    float3 side = normalize(cross(float3(0, 1, 0), toEye) + float3(0.0001, 0, 0));
                    p += side * corner.x * size.x + float3(0, corner.y * size.y, 0);
                    strength *= saturate(far * 0.22 - 0.7) * saturate(1.6 - far / _AirFar);
                    o.drift = float2(own * 17.0 + t * 0.03, own * 5.0);
                }
                else
                {
                    // axis: radius, speed, height of the bobbing
                    float turn = t * axis.y + own * 6.2832, wing = abs(corner.x);
                    float3 out_ = float3(cos(turn), 0, sin(turn)), ahead = float3(-out_.z, 0, out_.x) * sign(axis.y);
                    float flap = sin(t * (7.0 + 3.0 * own) * (size.x < 0.1 ? 2.2 : 1.0) + own * 50.0) * (size.x < 0.1 ? 1.6 : saturate(0.6 + sin(t * 0.5 + own * 9.0)));
                    p += out_ * (axis.x * (0.8 + 0.4 * own)) + float3(0, axis.z * sin(t * 0.4 + own * 20.0), 0);
                    p += out_ * corner.x * size.x + float3(0, wing * flap * size.x * 0.7, 0) + ahead * (corner.y * size.y * (1.0 - 0.7 * wing) - wing * size.y * 0.8);
                }
                o.position = TransformWorldToHClip(p);
                o.uv = float4(corner, place.z, own);
                o.color = color * strength;
                return o;
            }

            float Hash(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5); }
            float Noise(float2 p)
            {
                float2 i = floor(p), f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(Hash(i), Hash(i + float2(1, 0)), f.x), lerp(Hash(i + float2(0, 1)), Hash(i + 1.0), f.x), f.y);
            }

            half4 frag(Varyings i) : SV_Target
            {
                float kind = i.uv.z;
                if (kind > 2.5) return i.color;
                float2 at = i.uv.xy;
                if (kind < 0.5)
                {
                    float d = saturate(1.0 - length(at));
                    return i.color * (d * d * d + 0.35 * smoothstep(0.80, 0.98, d));
                }
                if (kind < 1.5)
                {
                    float edge = saturate(1.0 - at.x * at.x), ends = smoothstep(-1.0, -0.4, at.y) * smoothstep(1.0, 0.1, at.y);
                    return i.color * (edge * edge * ends * (0.7 + 0.3 * sin(at.x * 9.0 + i.uv.w * 30.0 + _Time.y * 0.2)));
                }
                float puff = Noise(at * float2(2.2, 1.2) + i.drift) * 0.65 + Noise(at * float2(5.0, 2.6) - i.drift) * 0.35;
                float soft = saturate(1.0 - at.x * at.x) * saturate(1.0 - at.y * at.y);
                return i.color * (soft * smoothstep(0.25, 0.8, puff));
            }
            ENDHLSL
        }
    }
}
