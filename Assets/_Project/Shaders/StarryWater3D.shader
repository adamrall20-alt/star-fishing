Shader "StarFishing/StarryWater3D"
{
    Properties
    {
        _ShallowColor ("Shallow Turquoise-Emerald", Color) = (0.28, 0.82, 0.86, 0.84)
        _MidColor ("Mid Cobalt-Cerulean", Color) = (0.20, 0.44, 0.78, 0.94)
        _DeepColor ("Deep Starry Indigo", Color) = (0.12, 0.18, 0.44, 0.98)
        _ReflectPink ("Sky Reflection Pink", Color) = (0.98, 0.52, 0.84, 1)
        _ReflectCyan ("Aurora Cyan Shimmer", Color) = (0.36, 0.94, 1.00, 1)
        _FoamColor ("Shoreline Foam Cream", Color) = (0.99, 0.96, 1.00, 1)
        _SparkleColor ("Star Sparkle Gold", Color) = (1.00, 0.95, 0.74, 1)
        _BumpMap ("Water Normal Map", 2D) = "bump" {}
        _NormalStrength ("Normal Strength", Range(0.05, 1.5)) = 0.55
        _WaveHeight ("Wave Height", Range(0.0, 0.3)) = 0.09
        _WaveSpeed ("Wave Speed", Range(0.1, 3.0)) = 1.15
        _DepthFade ("Depth Color Fade", Range(0.5, 10.0)) = 3.5
        _FoamWidth ("Shoreline Foam Width", Range(0.1, 2.5)) = 1.55
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "RenderType"="Transparent"
            "RenderPipeline"="UniversalPipeline"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off

        Pass
        {
            Name "StarryWaterForward"
            Tags { "LightMode"="UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile_fog

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 worldPos    : TEXCOORD0;
                float4 screenPos   : TEXCOORD1;
                float3 waveNormal  : TEXCOORD2;
                float  fogFactor   : TEXCOORD3;
            };

            TEXTURE2D(_BumpMap); SAMPLER(sampler_BumpMap);

            CBUFFER_START(UnityPerMaterial)
                half4 _ShallowColor;
                half4 _MidColor;
                half4 _DeepColor;
                half4 _ReflectPink;
                half4 _ReflectCyan;
                half4 _FoamColor;
                half4 _SparkleColor;
                float _NormalStrength;
                float _WaveHeight;
                float _WaveSpeed;
                float _DepthFade;
                float _FoamWidth;
            CBUFFER_END

            float hash21(float2 p)
            {
                p = frac(p * float2(234.34, 435.345));
                p += dot(p, p + 34.23);
                return frac(p.x * p.y);
            }

            float2 hash22(float2 p)
            {
                float3 p3 = frac(float3(p.xyx) * float3(0.1031, 0.1030, 0.0973));
                p3 += dot(p3, p3.yzx + 33.33);
                return frac((p3.xx + p3.yz) * p3.zy);
            }

            // Stylized Voronoi cellular pattern for caustics & foam edges
            float voronoi(float2 x, float t)
            {
                float2 n = floor(x);
                float2 f = frac(x);
                float md = 8.0;
                for (int j = -1; j <= 1; j++)
                {
                    for (int i = -1; i <= 1; i++)
                    {
                        float2 g = float2(float(i), float(j));
                        float2 o = hash22(n + g);
                        o = 0.5 + 0.42 * sin(t + 6.2831 * o);
                        float2 r = g + o - f;
                        float d = dot(r, r);
                        md = min(md, d);
                    }
                }
                return sqrt(md);
            }

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                float3 wp = TransformObjectToWorld(IN.positionOS.xyz);
                float t = _Time.y * _WaveSpeed;

                // 3-layer rolling cozy swells
                float w1 = sin(wp.x * 0.42 + wp.z * 0.18 + t * 1.25);
                float w2 = cos(wp.z * 0.52 - wp.x * 0.22 + t * 0.95);
                float w3 = sin((wp.x - wp.z) * 0.78 + t * 1.55);

                wp.y += (w1 * 0.52 + w2 * 0.34 + w3 * 0.14) * _WaveHeight;

                // Approximate analytical wave normal
                float dwdx = (cos(wp.x * 0.42 + wp.z * 0.18 + t * 1.25) * 0.42 * 0.52
                            + sin(wp.z * 0.52 - wp.x * 0.22 + t * 0.95) * 0.22 * 0.34
                            + cos((wp.x - wp.z) * 0.78 + t * 1.55) * 0.78 * 0.14) * _WaveHeight;
                float dwdz = (cos(wp.x * 0.42 + wp.z * 0.18 + t * 1.25) * 0.18 * 0.52
                            - sin(wp.z * 0.52 - wp.x * 0.22 + t * 0.95) * 0.52 * 0.34
                            - cos((wp.x - wp.z) * 0.78 + t * 1.55) * 0.78 * 0.14) * _WaveHeight;

                OUT.waveNormal  = normalize(float3(-dwdx * 2.2, 1.0, -dwdz * 2.2));
                OUT.worldPos    = wp;
                OUT.positionHCS = TransformWorldToHClip(wp);
                OUT.screenPos   = ComputeScreenPos(OUT.positionHCS);
                OUT.fogFactor   = ComputeFogFactor(OUT.positionHCS.z);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float2 wp = IN.worldPos.xz;
                float t = _Time.y;

                // Dual-scrolling tangent normal map blended with wave normal
                float2 uv1 = wp * 0.085 + float2(t * 0.022, t * 0.015);
                float2 uv2 = wp * 0.135 + float2(-t * 0.018, t * 0.024);
                half3 n1 = UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, uv1), _NormalStrength);
                half3 n2 = UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, uv2), _NormalStrength);
                float3 detailN = normalize(float3(n1.x + n2.x, 1.0, n1.y + n2.y));
                float3 N = normalize(IN.waveNormal + float3(detailN.x, 0.0, detailN.z) * 0.45);

                float3 viewDir = normalize(GetWorldSpaceViewDir(IN.worldPos));

                // Linear eye depth difference for shoreline foam & shallow water transparency!
                float2 screenUV = IN.screenPos.xy / IN.screenPos.w;
                float rawSceneDepth = SampleSceneDepth(screenUV);
                float sceneEyeDepth = LinearEyeDepth(rawSceneDepth, _ZBufferParams);
                float surfaceEyeDepth = LinearEyeDepth(IN.positionHCS.z, _ZBufferParams);
                float waterDepth = max(0.0, sceneEyeDepth - surfaceEyeDepth);

                float depth01 = saturate(waterDepth / _DepthFade);

                // Shallow turquoise-lavender -> Mid twilight blue -> Deep starry indigo
                half3 baseCol = lerp(_ShallowColor.rgb, _MidColor.rgb, smoothstep(0.0, 0.42, depth01));
                baseCol = lerp(baseCol, _DeepColor.rgb, smoothstep(0.32, 1.0, depth01));

                // Stylized Voronoi caustics dancing softly in the shallows (no harsh deep-water dots)
                float caustics = voronoi(wp * 0.58 + N.xz * 0.6, t * 1.15);
                float causticLine = smoothstep(0.54, 0.78, caustics);
                float shallowMask = 1.0 - smoothstep(0.0, 0.75, depth01);
                baseCol += _ReflectCyan.rgb * causticLine * (0.06 + shallowMask * 0.30);

                // Grazing Fresnel + reflected twilight sky gradient (Muse-Dash magenta + cyan aurora)
                float3 reflDir = reflect(-viewDir, N);
                half3 envReflect = GlossyEnvironmentReflection(reflDir, 0.22, 1.0);
                float fresnel = pow(1.0 - saturate(dot(N, viewDir)), 2.0);
                float skyBand = saturate(reflDir.y * 0.85 + 0.35 + 0.25 * sin(wp.x * 0.08 + t * 0.35));
                half3 skyReflect = lerp(_ReflectPink.rgb, _ReflectCyan.rgb, skyBand);
                skyReflect = lerp(skyReflect, envReflect, 0.28);
                half3 col = lerp(baseCol, skyReflect, saturate(fresnel * 0.78 + 0.20));

                // Broad soft moonlit sheen + crisp moonlight specular glints on wave crests
                Light mainLight = GetMainLight();
                float3 halfVec = normalize(mainLight.direction + viewDir);
                float sheen = pow(saturate(dot(N, halfVec)), 18.0);
                float spec = pow(saturate(dot(N, halfVec)), 96.0);
                col += half3(0.95, 0.88, 1.0) * sheen * 0.28;
                col += half3(1.0, 0.94, 0.88) * spec * 1.45;

                // Warm lantern point light reflections on the water surface!
                #if defined(_ADDITIONAL_LIGHTS)
                uint lightCount = GetAdditionalLightsCount();
                for (uint li = 0u; li < lightCount; ++li)
                {
                    Light pl = GetAdditionalLight(li, IN.worldPos);
                    float3 plHalf = normalize(pl.direction + viewDir);
                    float plSpec = pow(saturate(dot(N, plHalf)), 32.0);
                    float plSheen = pow(saturate(dot(N, plHalf)), 10.0);
                    float plDiff = saturate(dot(N, pl.direction) * 0.5 + 0.5);
                    col += pl.color * (plDiff * 0.42 + plSpec * 2.1 + plSheen * 0.55) * pl.distanceAttenuation;
                }
                #endif

                // Scalloped Animal Crossing shoreline & pier piling foam!
                float foamNoise = voronoi(wp * 1.15 + float2(t * 0.25, -t * 0.18), t * 0.9);
                float wavePulse = sin(waterDepth * 6.5 - t * 2.4) * 0.5 + 0.5;
                float edgeMask = 1.0 - saturate(waterDepth / _FoamWidth);
                float crispEdge = smoothstep(0.62, 0.92, edgeMask + (foamNoise - 0.45) * 0.35);
                float rippleRing = smoothstep(0.68, 0.94, wavePulse * edgeMask * (1.25 - foamNoise * 0.45));
                float totalFoam = saturate(crispEdge + rippleRing * 0.75);
                col = lerp(col, _FoamColor.rgb, totalFoam * 0.92);

                // Multi-layer twinkling 4-point star reflections & floating star-petals on the water
                float2 starUV = wp * 0.82 + N.xz * 0.35 + float2(t * 0.03, -t * 0.02);
                float2 grid = floor(starUV);
                float2 f = frac(starUV) - 0.5;
                float r = hash21(grid);
                if (r > 0.80)
                {
                    float tw = 0.35 + 0.65 * (sin(t * (2.4 + r * 4.5) + r * 35.0) * 0.5 + 0.5);
                    float crossStar = exp(-abs(f.x) * 26.0) * exp(-abs(f.y) * 7.5)
                                    + exp(-abs(f.y) * 26.0) * exp(-abs(f.x) * 7.5);
                    float core = smoothstep(0.12, 0.01, length(f));
                    float sp = saturate(core + crossStar * 0.72) * tw;
                    col += _SparkleColor.rgb * sp * 1.25;
                }

                // Second layer: larger pastel-gold & mint floating star-blossoms
                float2 starUV2 = wp * 0.38 - N.xz * 0.22 + float2(-t * 0.02, t * 0.025);
                float2 grid2 = floor(starUV2);
                float2 f2 = frac(starUV2) - 0.5;
                float r2 = hash21(grid2 + 19.7);
                if (r2 > 0.86)
                {
                    float tw2 = 0.45 + 0.55 * (sin(t * (1.8 + r2 * 3.2) + r2 * 21.0) * 0.5 + 0.5);
                    float cross2 = exp(-abs(f2.x) * 18.0) * exp(-abs(f2.y) * 6.0)
                                 + exp(-abs(f2.y) * 18.0) * exp(-abs(f2.x) * 6.0);
                    float core2 = smoothstep(0.15, 0.02, length(f2));
                    half3 petalTint = lerp(_SparkleColor.rgb, _ReflectCyan.rgb, step(0.93, r2) * 0.55);
                    col += petalTint * saturate(core2 + cross2 * 0.8) * tw2 * 0.95;
                }

                // Alpha: slightly translucent at the very shoreline, rich & opaque deeper out
                half alpha = lerp(_ShallowColor.a, _DeepColor.a, smoothstep(0.0, 0.55, depth01));
                alpha = max(alpha, totalFoam * 0.95);

                col = MixFog(col, IN.fogFactor);
                return half4(col, alpha);
            }
            ENDHLSL
        }
    }
}
