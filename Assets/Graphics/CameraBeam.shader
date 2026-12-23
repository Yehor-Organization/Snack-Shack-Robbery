Shader "SnackShack/CameraBeam"
{
    Properties { _BaseColor ("Color", Color) = (0.35, 1, 0.45, 1) _Strength ("Strength", Range(0, 1)) = 0.30 }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Blend SrcAlpha One
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half _Strength;
            CBUFFER_END
            struct Attributes { float4 position : POSITION; float3 normal : NORMAL; float2 uv : TEXCOORD0; };
            struct Varyings { float4 position : SV_POSITION; float3 normal : TEXCOORD0; float3 world : TEXCOORD1; float along : TEXCOORD2; };
            Varyings vert(Attributes v)
            {
                Varyings o;
                o.world = TransformObjectToWorld(v.position.xyz);
                o.position = TransformWorldToHClip(o.world);
                o.normal = TransformObjectToWorldNormal(v.normal);
                o.along = v.uv.y;
                return o;
            }
            half4 frag(Varyings i) : SV_Target
            {
                // Fades out towards its edges and its end, so it has no visible outline.
                float3 toEye = normalize(GetWorldSpaceViewDir(i.world));
                half facing = pow(abs(dot(normalize(i.normal), toEye)), 2.0);
                half fade = (1 - i.along) * (1 - i.along);
                half near = saturate(distance(i.world, GetCameraPositionWS()) - 0.5);
                return half4(_BaseColor.rgb, _Strength * facing * fade * near);
            }
            ENDHLSL
        }
    }
}
