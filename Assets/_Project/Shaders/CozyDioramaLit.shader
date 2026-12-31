Shader "StarFishing/CozyDioramaLit"
{
    Properties
    {
        _BaseMap ("Albedo Texture", 2D) = "white" {}
        _BaseColor ("Base Color", Color) = (1, 1, 1, 1)
        _BumpMap ("Normal Map", 2D) = "bump" {}
        _BumpScale ("Normal Scale", Range(0, 2)) = 0.70

        [Header(Petit Planet Cel Shading)]
        _ShadowTint ("Shadow Tint", Color) = (0.42, 0.36, 0.62, 1)
        _ShadowRampMin ("Shadow Ramp Min", Range(-0.5, 0.5)) = 0.02
        _ShadowRampMax ("Shadow Ramp Max", Range(0.0, 1.0)) = 0.14
        _TerminatorColor ("Warm Terminator Tint", Color) = (0.98, 0.58, 0.52, 1)
        _TerminatorStrength ("Terminator Band Strength", Range(0.0, 0.6)) = 0.22
        _BounceColor ("Ground Bounce Tint", Color) = (0.48, 0.58, 0.72, 1)
        _BounceStrength ("Ground Bounce Strength", Range(0.0, 0.5)) = 0.18
        _SpecularColor ("Specular Color", Color) = (1.0, 0.97, 0.90, 1)
        _Smoothness ("Smoothness", Range(0.01, 1.0)) = 0.28
        _SpecularStrength ("Specular Strength", Range(0, 1)) = 0.22

        [Header(Warm Cozy Rim Light)]
        _RimColor ("Rim Color", Color) = (1.0, 0.88, 0.66, 1)
        _RimPower ("Rim Power", Range(1.0, 8.0)) = 3.4
        _RimStrength ("Rim Strength", Range(0.0, 1.5)) = 0.36

        [Header(Thin Ink Outline)]
        _OutlineColor ("Ink Outline Color", Color) = (0.16, 0.10, 0.15, 1)
        _OutlineWidth ("Ink Outline Width (px)", Range(0.0, 4.0)) = 1.45

        [Header(Emission)]
        [HDR] _EmissionColor ("Emission Color", Color) = (0, 0, 0, 1)

        [Header(Gentle Foliage Wind)]
        _WindStrength ("Wind Sway Strength", Range(0.0, 0.3)) = 0.0
        _WindSpeed ("Wind Speed", Range(0.1, 4.0)) = 1.6
    }

    SubShader
    {
        Tags
        {
            "RenderType"="Opaque"
            "RenderPipeline"="UniversalPipeline"
            "Queue"="Geometry"
        }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        float3 ApplyFoliageWind(float3 posOS, float windStrength, float windSpeed)
        {
            if (windStrength > 0.0001)
            {
                float3 worldPivot = TransformObjectToWorld(float3(0, 0, 0));
                float phase = _Time.y * windSpeed + worldPivot.x * 0.7 + worldPivot.z * 0.9;
                float heightMask = saturate(posOS.y * 0.45);
                float gust = sin(phase * 0.42 + worldPivot.x * 0.25) * 0.35 + 1.0;
                posOS.x += sin(phase + posOS.y * 1.4) * windStrength * heightMask * gust;
                posOS.z += cos(phase * 0.8 + posOS.x * 1.2) * windStrength * 0.65 * heightMask * gust;
            }
            return posOS;
        }
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_fog

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float4 tangentOS  : TANGENT;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv          : TEXCOORD0;
                float3 worldPos    : TEXCOORD1;
                float3 normalWS    : TEXCOORD2;
                float4 tangentWS   : TEXCOORD3;
                float  fogFactor   : TEXCOORD4;
            };

            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            TEXTURE2D(_BumpMap); SAMPLER(sampler_BumpMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4  _BaseColor;
                float  _BumpScale;
                half4  _ShadowTint;
                float  _ShadowRampMin;
                float  _ShadowRampMax;
                half4  _TerminatorColor;
                float  _TerminatorStrength;
                half4  _BounceColor;
                float  _BounceStrength;
                half4  _SpecularColor;
                float  _Smoothness;
                float  _SpecularStrength;
                half4  _RimColor;
                float  _RimPower;
                float  _RimStrength;
                half4  _OutlineColor;
                float  _OutlineWidth;
                half4  _EmissionColor;
                float  _WindStrength;
                float  _WindSpeed;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                float3 posOS = ApplyFoliageWind(IN.positionOS.xyz, _WindStrength, _WindSpeed);

                VertexPositionInputs posInputs = GetVertexPositionInputs(posOS);
                VertexNormalInputs normInputs = GetVertexNormalInputs(IN.normalOS, IN.tangentOS);

                OUT.positionHCS = posInputs.positionCS;
                OUT.worldPos    = posInputs.positionWS;
                OUT.normalWS    = normInputs.normalWS;
                OUT.tangentWS   = float4(normInputs.tangentWS, IN.tangentOS.w);
                OUT.uv          = TRANSFORM_TEX(IN.uv, _BaseMap);
                OUT.fogFactor   = ComputeFogFactor(posInputs.positionCS.z);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                half4 tex = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, IN.uv);
                half3 albedo = tex.rgb * _BaseColor.rgb;

                // Tangent-space normal mapping
                half3 normalTS = UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, IN.uv), _BumpScale);
                float3 N = normalize(IN.normalWS);
                float3 T = normalize(IN.tangentWS.xyz);
                float3 B = cross(N, T) * IN.tangentWS.w;
                float3 worldNormal = normalize(T * normalTS.x + B * normalTS.y + N * normalTS.z);

                float3 viewDir = normalize(GetWorldSpaceViewDir(IN.worldPos));

                // Main directional light with crisp Petit Planet stepped cel-ramp
                float4 shadowCoord = TransformWorldToShadowCoord(IN.worldPos);
                Light mainLight = GetMainLight(shadowCoord);
                float ndotl = dot(worldNormal, mainLight.direction);
                float ramp = smoothstep(_ShadowRampMin, _ShadowRampMax, ndotl);
                float atten = ramp * mainLight.shadowAttenuation;

                // Warm subsurface terminator band at the light/shadow boundary
                float terminator = exp(-pow((ndotl - 0.08) * 7.5, 2.0)) * _TerminatorStrength * mainLight.shadowAttenuation;
                half3 litDiffuse = lerp(_ShadowTint.rgb, mainLight.color, atten) + _TerminatorColor.rgb * terminator;

                // Soft sky ambient + luminous ground bounce on undersides
                half3 ambient = SampleSH(worldNormal);
                float bounceMask = saturate(-worldNormal.y * 0.5 + 0.5);
                half3 baseLighting = litDiffuse + ambient * 0.24 + _BounceColor.rgb * (_BounceStrength * bounceMask);

                half maxBaseLit = max(baseLighting.r, max(baseLighting.g, baseLighting.b));
                if (maxBaseLit > 1.05)
                {
                    baseLighting *= (1.05 / maxBaseLit);
                }
                half3 color = albedo * baseLighting;

                // Clean stylized cel-specular highlight
                float3 halfVec = normalize(mainLight.direction + viewDir);
                float specPow = exp2(2.5 + _Smoothness * 7.0);
                float rawSpec = pow(saturate(dot(worldNormal, halfVec)), specPow);
                float celSpec = lerp(rawSpec, smoothstep(0.45, 0.62, rawSpec), 0.72) * _SpecularStrength * atten;
                color += _SpecularColor.rgb * celSpec;

                // Additional point lights (Pier Lantern, Lighthouse Beacon, Rod Lantern, Bobber)
                #if defined(_ADDITIONAL_LIGHTS)
                uint pixelLightCount = GetAdditionalLightsCount();
                for (uint li = 0u; li < pixelLightCount; ++li)
                {
                    Light addLight = GetAdditionalLight(li, IN.worldPos);
                    float addNdotL = saturate(dot(worldNormal, addLight.direction) * 0.65 + 0.35);
                    float addAtten = addLight.distanceAttenuation * addLight.shadowAttenuation;
                    color += albedo * addLight.color * (addNdotL * addAtten * 0.85);
                }
                #endif

                // Crisp lit-side weighted Fresnel rim light
                float fresnel = pow(1.0 - saturate(dot(worldNormal, viewDir)), _RimPower);
                float crispRim = smoothstep(0.35, 0.75, fresnel) * saturate(ndotl * 0.5 + 0.65);
                color += _RimColor.rgb * crispRim * (_RimStrength * 0.75);

                // Soft-clamp lit surface before HDR emission so lanterns/windows still bloom vividly
                half maxLit = max(color.r, max(color.g, color.b));
                if (maxLit > 1.10)
                {
                    half compressed = 1.10 + (maxLit - 1.10) / (1.0 + (maxLit - 1.10) * 3.0);
                    color *= (compressed / maxLit);
                }

                // Emission (lanterns, glowing windows, star-buds — preserves full HDR intensity)
                color += _EmissionColor.rgb;

                // Atmospheric twilight fog
                color = MixFog(color, IN.fogFactor);
                return half4(color, 1.0);
            }
            ENDHLSL
        }

        // Thin Petit Planet / Anime Ink Outline Pass
        Pass
        {
            Name "InkOutline"
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Front
            ZWrite On

            HLSLPROGRAM
            #pragma vertex vertOutline
            #pragma fragment fragOutline
            #pragma multi_compile_fog

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv          : TEXCOORD0;
                float  fogFactor   : TEXCOORD1;
            };

            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4  _BaseColor;
                float  _BumpScale;
                half4  _ShadowTint;
                float  _ShadowRampMin;
                float  _ShadowRampMax;
                half4  _TerminatorColor;
                float  _TerminatorStrength;
                half4  _BounceColor;
                float  _BounceStrength;
                half4  _SpecularColor;
                float  _Smoothness;
                float  _SpecularStrength;
                half4  _RimColor;
                float  _RimPower;
                float  _RimStrength;
                half4  _OutlineColor;
                float  _OutlineWidth;
                half4  _EmissionColor;
                float  _WindStrength;
                float  _WindSpeed;
            CBUFFER_END

            Varyings vertOutline(Attributes IN)
            {
                Varyings OUT;
                float3 posOS = ApplyFoliageWind(IN.positionOS.xyz, _WindStrength, _WindSpeed);
                float4 posCS = TransformObjectToHClip(posOS);

                if (_OutlineWidth > 0.001)
                {
                    float3 normalWS = TransformObjectToWorldNormal(IN.normalOS);
                    float3 normalCS = TransformWorldToHClipDir(normalWS);
                    float2 offsetDir = normalize(normalCS.xy + float2(1e-5, 1e-5));
                    float distDamp = lerp(1.0, 0.55, saturate((posCS.w - 6.0) / 28.0));
                    float2 pixelOffset = offsetDir * (_OutlineWidth * distDamp) * (2.0 / _ScreenParams.xy) * posCS.w;
                    posCS.xy += pixelOffset;
                }

                OUT.positionHCS = posCS;
                OUT.uv = TRANSFORM_TEX(IN.uv, _BaseMap);
                OUT.fogFactor = ComputeFogFactor(posCS.z);
                return OUT;
            }

            half4 fragOutline(Varyings IN) : SV_Target
            {
                if (_OutlineWidth <= 0.001)
                {
                    clip(-1);
                }

                half3 albedo = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, IN.uv).rgb * _BaseColor.rgb;
                half3 inkCol = lerp(_OutlineColor.rgb, _OutlineColor.rgb * albedo * 1.15, 0.35);
                inkCol = MixFog(inkCol, IN.fogFactor);
                return half4(inkCol, 1.0);
            }
            ENDHLSL
        }

        // ShadowCaster pass so all Blender assets cast soft shadows!
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ZWrite On
            ZTest LEqual
            ColorMask 0

            HLSLPROGRAM
            #pragma vertex ShadowPassVertex
            #pragma fragment ShadowPassFragment
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            float3 _LightDirection;

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4  _BaseColor;
                float  _BumpScale;
                half4  _ShadowTint;
                float  _ShadowRampMin;
                float  _ShadowRampMax;
                half4  _TerminatorColor;
                float  _TerminatorStrength;
                half4  _BounceColor;
                float  _BounceStrength;
                half4  _SpecularColor;
                float  _Smoothness;
                float  _SpecularStrength;
                half4  _RimColor;
                float  _RimPower;
                float  _RimStrength;
                half4  _OutlineColor;
                float  _OutlineWidth;
                half4  _EmissionColor;
                float  _WindStrength;
                float  _WindSpeed;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
            };

            Varyings ShadowPassVertex(Attributes IN)
            {
                Varyings OUT;
                float3 posOS = ApplyFoliageWind(IN.positionOS.xyz, _WindStrength, _WindSpeed);
                float3 posWS = TransformObjectToWorld(posOS);
                float3 normWS = TransformObjectToWorldNormal(IN.normalOS);
                OUT.positionCS = TransformWorldToHClip(ApplyShadowBias(posWS, normWS, _LightDirection));
                return OUT;
            }

            half4 ShadowPassFragment(Varyings IN) : SV_TARGET
            {
                return 0;
            }
            ENDHLSL
        }

        // DepthOnly pass so StarryWater3D sees island cliff, boulders, and pier pilings for shoreline foam!
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode"="DepthOnly" }
            ZWrite On
            ColorMask R

            HLSLPROGRAM
            #pragma vertex DepthOnlyVertex
            #pragma fragment DepthOnlyFragment

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
            };

            Varyings DepthOnlyVertex(Attributes IN)
            {
                Varyings OUT;
                OUT.positionCS = TransformObjectToHClip(IN.positionOS.xyz);
                return OUT;
            }

            half4 DepthOnlyFragment(Varyings IN) : SV_TARGET
            {
                return 0;
            }
            ENDHLSL
        }
    }
}
