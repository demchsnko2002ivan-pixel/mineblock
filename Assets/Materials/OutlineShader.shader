Shader"Custom/URP/OutlineXRay"
{
    Properties
    {
        _OutlineColor ("Visible Outline Color", Color) = (0, 0, 0, 1)
        _OccludedColor ("Occluded (On-Top) Color", Color) = (1, 0.4, 0, 0.85)
        _OutlineWidth ("Outline Width", Range(0, 0.015)) = 0.0025
        _XRayWidthScale ("X-Ray Width Multiplier", Range(0.5, 1.5)) = 1.0
        _DepthBias ("Depth Bias (Clip Z)", Range(-0.005, 0.005)) = -0.0002

        [Toggle(_USESMOOTHNORMALS_ON)] _UseSmoothNormals ("Use Smooth Normals (Vertex Color)", Float) = 0
        [Toggle(_CLIPSPACE_OUTLINE_ON)] _ClipSpaceOutline ("Screen-Consistent Width", Float) = 1
        [Toggle(_DRAWOVERSELF_ON)] _DrawOverSelf ("Draw Occluded Pass Over Own Mesh", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Transparent"
            "Queue" = "Transparent+100"
            "RenderPipeline" = "UniversalPipeline"
        }

HLSLINCLUDE
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        CBUFFER_START(UnityPerMaterial)

half4 _OutlineColor;
half4 _OccludedColor;
float _OutlineWidth;
float _XRayWidthScale;
float _DepthBias;
        CBUFFER_END

struct Attributes
{
    float4 positionOS : POSITION;
    float3 normalOS : NORMAL;
    float4 color : COLOR;
};

float3 GetOutlineNormalOS(Attributes input)
{
#if defined(_USESMOOTHNORMALS_ON)
                float3 n = input.color.rgb * 2.0 - 1.0;
                return length(n) > 1e-4 ? normalize(n) : normalize(input.normalOS);
#else
    return normalize(input.normalOS);
#endif
}

float4 ExtrudeClipPos(Attributes input, float widthMultiplier)
{
    float3 normalOS = GetOutlineNormalOS(input);
    float width = _OutlineWidth * widthMultiplier;

#if defined(_CLIPSPACE_OUTLINE_ON)
                VertexPositionInputs posInputs = GetVertexPositionInputs(input.positionOS.xyz);
                float3 normalWS = TransformObjectToWorldNormal(normalOS);
                float3 normalVS = TransformWorldToViewDir(normalWS);

                float2 clipNormal = TransformWViewToHClip(normalVS).xy;
                float len = length(clipNormal);
                clipNormal = len > 1e-4 ? (clipNormal / max(len, 0.35)) : float2(0, 0);

                float aspect = _ScreenParams.y / max(_ScreenParams.x, 1.0);
                clipNormal.x *= aspect;

                float4 posCS = posInputs.positionCS;
                posCS.xy += clipNormal * width * posCS.w;
                posCS.z += _DepthBias * posCS.w;
                return posCS;
#else
    float3 extrudedOS = input.positionOS.xyz + normalOS * width;
    float4 posCS = TransformObjectToHClip(extrudedOS);
    posCS.z += _DepthBias * posCS.w;
    return posCS;
#endif
}
        ENDHLSL

        Pass
        {
Name"OutlineVisible"
            Tags
{"LightMode" = "UniversalForward"
}

Cull Front

ZWrite Off

ZTest LEqual

Blend SrcAlpha
OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog

            #pragma shader_feature_local _USESMOOTHNORMALS_ON
            #pragma shader_feature_local _CLIPSPACE_OUTLINE_ON

struct Varyings
{
    float4 positionCS : SV_POSITION;
    float fogCoord : TEXCOORD0;
};

Varyings vert(Attributes input)
{
    Varyings output;
    output.positionCS = ExtrudeClipPos(input, 1.0);
    output.fogCoord = ComputeFogFactor(output.positionCS.z);
    return output;
}

half4 frag(Varyings input) : SV_Target
{
    half4 color = _OutlineColor;
    color.rgb = MixFog(color.rgb, input.fogCoord);
    return color;
}
            ENDHLSL
        }

        Pass
        {
Name"OutlineOccluded"
            Tags
{"LightMode" = "SRPDefaultUnlit"
}

Cull Front

ZWrite Off

ZTest Greater

Blend SrcAlpha
OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #pragma shader_feature_local _USESMOOTHNORMALS_ON
            #pragma shader_feature_local _CLIPSPACE_OUTLINE_ON
            #pragma shader_feature_local _DRAWOVERSELF_ON

struct Varyings
{
    float4 positionCS : SV_POSITION;
};

Varyings vert(Attributes input)
{
    Varyings output;
    output.positionCS = ExtrudeClipPos(input, _XRayWidthScale);

#if defined(_DRAWOVERSELF_ON)
                    output.positionCS.z -= 0.0005 * output.positionCS.w;
#endif
    return output;
}

half4 frag(Varyings input) : SV_Target
{
    return _OccludedColor;
}
            ENDHLSL
        }
    }
}