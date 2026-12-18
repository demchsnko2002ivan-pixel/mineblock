Shader"Custom/URP/OutlineXRay"
{
    Properties
    {
        _OutlineColor ("Visible Outline Color", Color) = (0, 0, 0, 1)
        _OccludedColor ("Occluded (On-Top) Color", Color) = (1, 0.4, 0, 0.65)
        _OutlineWidth ("Outline Width", Range(0, 0.1)) = 0.015
        [Toggle] _UseSmoothNormals ("Use Smooth Normals (Vertex Color)", Float) = 0
        [Toggle] _ScaleWithDistance ("Scale With Camera Distance", Float) = 0
        [Toggle] _DrawOverSelf ("Draw Occluded Pass Over Own Mesh", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Transparent"
            "Queue" = "Overlay"
            "RenderPipeline" = "UniversalPipeline"
        }

        // Pass 1: Normal visible outline (respects depth)
        Pass
        {
Name"OutlineVisible"
            Tags
{"LightMode" = "UniversalForward"
}

Cull Front

ZWrite On

ZTest LEqual

Blend SrcAlpha
OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog

            #pragma shader_feature_local _USESMOOTHNORMALS_ON
            #pragma shader_feature_local _SCALEWITHDISTANCE_ON

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

struct Attributes
{
    float4 positionOS : POSITION;
    float3 normalOS : NORMAL;
    float4 color : COLOR;
};

struct Varyings
{
    float4 positionCS : SV_POSITION;
    float fogCoord : TEXCOORD0;
};

            CBUFFER_START(UnityPerMaterial)
half4 _OutlineColor;
half4 _OccludedColor;
float _OutlineWidth;
            CBUFFER_END

float4 ExtrudeOutline(Attributes input)
{
#if defined(_USESMOOTHNORMALS_ON)
                    float3 normal = input.color.rgb * 2.0 - 1.0;
#else
    float3 normal = input.normalOS;
#endif

    float3 positionOS = input.positionOS.xyz;

#if defined(_SCALEWITHDISTANCE_ON)
                    float4 positionCS = TransformObjectToHClip(positionOS);
                    float3 normalVS = TransformWorldToViewDir(TransformObjectToWorldNormal(normal));
                    float2 normalCS = normalize(mul((float2x2)UNITY_MATRIX_P, normalVS.xy));

                    float2 offset = normalCS * _OutlineWidth * positionCS.w;
                    offset.x *= (_ScreenParams.y / _ScreenParams.x);
                    positionCS.xy += offset * 0.1;
                    return positionCS;
#else
    positionOS += normalize(normal) * _OutlineWidth;
    return TransformObjectToHClip(positionOS);
#endif
}

Varyings vert(Attributes input)
{
    Varyings output;
    output.positionCS = ExtrudeOutline(input);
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

        // Pass 2: Occluded / X-ray outline (renders on top of other objects)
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
            #pragma shader_feature_local _SCALEWITHDISTANCE_ON

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

struct Attributes
{
    float4 positionOS : POSITION;
    float3 normalOS : NORMAL;
    float4 color : COLOR;
};

struct Varyings
{
    float4 positionCS : SV_POSITION;
};

            CBUFFER_START(UnityPerMaterial)
half4 _OutlineColor;
half4 _OccludedColor;
float _OutlineWidth;
CBUFFER_END

            Varyings vert(
Attributes input)
            {
Varyings output;

#if defined(_USESMOOTHNORMALS_ON)
                    float3 normal = input.color.rgb * 2.0 - 1.0;
#else
float3 normal = input.normalOS;
#endif

float3 positionOS = input.positionOS.xyz;

                #if defined(_SCALEWITHDISTANCE_ON)
                    float4 positionCS = TransformObjectToHClip(positionOS);
                    float3 normalVS = TransformWorldToViewDir(TransformObjectToWorldNormal(normal));
                    float2 normalCS = normalize(mul((float2x2)UNITY_MATRIX_P, normalVS.xy));

                    float2 offset = normalCS * _OutlineWidth * positionCS.w;
                    offset.x *= (_ScreenParams.y / _ScreenParams.x);
                    positionCS.xy += offset * 0.1;
                    output.positionCS = positionCS;
                #else
                    positionOS += normalize(normal) *
_OutlineWidth;
                    output.positionCS = TransformObjectToHClip(positionOS);
                #endif

                return
output;
            }

half4 frag(Varyings input) : SV_Target
{
    return _OccludedColor;
}
            ENDHLSL
        }
    }
}