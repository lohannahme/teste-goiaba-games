
Shader "Custom/URP/S_Spritev3"
{
    Properties
    {
        [PerRendererData] _MainTex("Sprite Texture", 2D) = "white" {}

        _Color("Tint", Color) = (1,1,1,1)
        _LightingIntensity("Lighting Intensity", Range(0, 10)) = 1

        [HideInInspector] _RendererColor("RendererColor", Color) = (1,1,1,1)
        [HideInInspector] _Flip("Flip", Vector) = (1,1,1,1)

        _Cutoff("Alpha Cutoff", Range(0,1)) = 0.5
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
            "IgnoreProjector" = "True"
            "CanUseSpriteAtlas" = "True"
        }

        Cull Off
        ZWrite Off
        Blend One OneMinusSrcAlpha

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile _ _SHADOWS_SOFT
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _ADDITIONAL_LIGHT_SHADOWS

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                half4 _Color;
                half _LightingIntensity;
                half4 _RendererColor;
                float4 _Flip;
                half _Cutoff;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                float3 normalWS : TEXCOORD2;
                half4 color : COLOR;
                float4 shadowCoord : TEXCOORD3;
            };

            Varyings vert(Attributes IN)
            {
                Varyings OUT;

                IN.positionOS.xy *= _Flip.xy;

                VertexPositionInputs positionInputs =
                    GetVertexPositionInputs(IN.positionOS.xyz);

                OUT.positionCS = positionInputs.positionCS;
                OUT.positionWS = positionInputs.positionWS;

                OUT.normalWS = TransformObjectToWorldNormal(
                    float3(0, 0, -1)
                );

                OUT.uv = TRANSFORM_TEX(IN.uv, _MainTex);

                OUT.color = IN.color * _Color * _RendererColor;

                OUT.shadowCoord = TransformWorldToShadowCoord(
                    OUT.positionWS
                );

                return OUT;
            }

            half4 frag(Varyings IN, FRONT_FACE_TYPE face : FRONT_FACE_SEMANTIC) : SV_Target
            {
                half4 tex = SAMPLE_TEXTURE2D(
                    _MainTex,
                    sampler_MainTex,
                    IN.uv
                );

                half4 col = tex * IN.color;

                clip(col.a - _Cutoff);

                //half faceSign = IS_FRONT_VFACE(face, 1.0, -1.0);
                //half3 normalWS = normalize(IN.normalWS) * faceSign;
                half3 normalWS = normalize(IN.normalWS);

                half3 ambient = SampleSH(normalWS);

                Light mainLight = GetMainLight(IN.shadowCoord);

                half NdotL = saturate(
                    dot(normalWS, mainLight.direction)
                );

                half shadow = mainLight.shadowAttenuation;


                half3 directLighting =
                    mainLight.color *
                    NdotL *
                    shadow *
                    mainLight.distanceAttenuation;

                half3 lighting = ambient + directLighting * 1.3;

                #ifdef _ADDITIONAL_LIGHTS
                uint lightCount = GetAdditionalLightsCount();

                for (uint i = 0u; i < lightCount; i++)
                {
                    Light light = GetAdditionalLight(i, IN.positionWS);

                    half additionalNdotL = saturate(
                        dot(normalWS, light.direction)
                    );

                    lighting += light.color *
                        additionalNdotL *
                        light.distanceAttenuation *
                        light.shadowAttenuation;
                }
                #endif

                half alpha = col.a;
                half3 finalColor = col.rgb * lighting * alpha * _LightingIntensity;

                return half4(finalColor, alpha);
            }

            ENDHLSL
        }


        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }

            ZWrite On
            ZTest LEqual
            ColorMask 0
            Cull Off

            HLSLPROGRAM

            #pragma vertex ShadowVert
            #pragma fragment ShadowFrag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                half4 _Color;
                half4 _RendererColor;
                float4 _Flip;
                half _Cutoff;
            CBUFFER_END

            float3 _LightDirection;

            struct ShadowAttributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            struct ShadowVaryings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            ShadowVaryings ShadowVert(ShadowAttributes IN)
            {
                ShadowVaryings OUT;

                IN.positionOS.xy *= _Flip.xy;

                float3 positionWS =
                    TransformObjectToWorld(IN.positionOS.xyz);

                float3 normalWS = TransformObjectToWorldNormal(
                    float3(0, 0, -1)
                );

                positionWS = ApplyShadowBias(
                    positionWS,
                    normalWS,
                    _LightDirection
                );

                OUT.positionCS = TransformWorldToHClip(positionWS);

                #if UNITY_REVERSED_Z
                    OUT.positionCS.z = min(
                        OUT.positionCS.z,
                        UNITY_NEAR_CLIP_VALUE
                    );
                #else
                    OUT.positionCS.z = max(
                        OUT.positionCS.z,
                        UNITY_NEAR_CLIP_VALUE
                    );
                #endif

                OUT.uv = TRANSFORM_TEX(IN.uv, _MainTex);
                OUT.color = IN.color * _Color * _RendererColor;

                return OUT;
            }

            half4 ShadowFrag(ShadowVaryings IN) : SV_Target
            {
                half alpha = SAMPLE_TEXTURE2D(
                    _MainTex,
                    sampler_MainTex,
                    IN.uv
                ).a * IN.color.a;

                clip(alpha - _Cutoff);

                return 0;
            }

            ENDHLSL
        }
    }
}
