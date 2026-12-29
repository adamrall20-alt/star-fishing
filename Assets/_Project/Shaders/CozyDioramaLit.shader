Shader "StarFishing/CozyDioramaLit"
{
    Properties
    {
        _BaseMap ("Albedo Texture", 2D) = "white" {}
        _BaseColor ("Base Color", Color) = (1, 1, 1, 1)
        _BumpMap ("Normal Map", 2D) = "bump" {}
        _BumpScale ("Normal Scale", Range(0, 2)) = 0.85

        [Header(Animal Crossing Stylized Shading)]
        _ShadowTint ("Shadow Tint (Twilight)", Color) = (0.34, 0.28, 0.52, 1)
        _ShadowRampMin ("Shadow Ramp Min", Range(-0.5, 0.5)) = -0.15
        _ShadowRampMax ("Shadow Ramp Max", Range(0.0, 1.0)) = 0.45
        _SpecularColor ("Specular Color", Color) = (1.0, 0.96, 0.88, 1)
        _Smoothness ("Smoothness", Range(0.01, 1.0)) = 0.22
        _SpecularStrength ("Specular Strength", Range(0, 1)) = 0.18

        [Header(Warm Cozy Rim Light)]
        _RimColor ("Rim Color", Color) = (1.0, 0.85, 0.62, 1)
        _RimPower ("Rim Power", Range(1.0, 8.0)) = 3.2
        _RimStrength ("Rim Strength", Range(0.0, 1.5)) = 0.38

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

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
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
                half4  _SpecularColor;
                float  _Smoothness;
                float  _SpecularStrength;
                half4  _RimColor;
                float  _RimPower;
                float  _RimStrength;
                half4  _EmissionColor;
                float  _WindStrength;
                float  _WindSpeed;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                float3 posOS = IN.positionOS.xyz;

                // Optional gentle Animal Crossing wind sway for trees, blossoms, grass, daisies
                if (_WindStrength > 0.0001)
                {
                    float3 worldPivot = TransformObjectToWorld(float3(0, 0, 0));
                    float phase = _Time.y * _WindSpeed + worldPivot.x * 0.7 + worldPivot.z * 0.9;
                    float heightMask = saturate(posOS.y * 0.45);
                    posOS.x += sin(phase + posOS.y * 1.4) * _WindStrength * heightMask;
                    posOS.z += cos(phase * 0.8 + posOS.x * 1.2) * _WindStrength * 0.65 * heightMask;
                }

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

                // Main directional light with soft Animal Crossing shadow ramp
                float4 shadowCoord = TransformWorldToShadowCoord(IN.worldPos);
                Light mainLight = GetMainLight(shadowCoord);
                float ndotl = dot(worldNormal, mainLight.direction);
                float ramp = smoothstep(_ShadowRampMin, _ShadowRampMax, ndotl);
                float atten = ramp * mainLight.shadowAttenuation;

                // Stylized diffuse: smoothly blend twilight shadow tint into sunlit color
                half3 litDiffuse = lerp(_ShadowTint.rgb, mainLight.color, atten);
                half3 color = albedo * litDiffuse;

                // Soft plush specular highlight
                float3 halfVec = normalize(mainLight.direction + viewDir);
                float specPow = exp2(2.0 + _Smoothness * 7.0);
                float spec = pow(saturate(dot(worldNormal, halfVec)), specPow) * _SpecularStrength * atten;
                color += _SpecularColor.rgb * spec;

                // Hemisphere ambient (brighter warm sky top, cool twilight bounce bottom)
                half3 ambient = SampleSH(worldNormal);
                color += albedo * ambient * 0.42;

                // Additional point lights (Pier Lantern, Lighthouse Beacon, Rod Lantern, Bobber!)
                #if defined(_ADDITIONAL_LIGHTS)
                uint pixelLightCount = GetAdditionalLightsCount();
                for (uint li = 0u; li < pixelLightCount; ++li)
                {
                    Light addLight = GetAdditionalLight(li, IN.worldPos);
                    float addNdotL = saturate(dot(worldNormal, addLight.direction) * 0.65 + 0.35);
                    float addAtten = addLight.distanceAttenuation * addLight.shadowAttenuation;
                    color += albedo * addLight.color * (addNdotL * addAtten * 0.95);
                }
                #endif

                // Cozy golden Fresnel rim light (modulated by upward normal so tops & silhouettes glow!)
                float fresnel = pow(1.0 - saturate(dot(worldNormal, viewDir)), _RimPower);
                float upMask = saturate(worldNormal.y * 0.5 + 0.55);
                color += _RimColor.rgb * fresnel * _RimStrength * upMask;

                // Emission (lanterns, glowing windows, star-buds)
                color += _EmissionColor.rgb;

                // Atmospheric twilight fog
                color = MixFog(color, IN.fogFactor);
                return half4(color, 1.0);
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
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            float3 _LightDirection;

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
                float3 posWS = TransformObjectToWorld(IN.positionOS.xyz);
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
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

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
