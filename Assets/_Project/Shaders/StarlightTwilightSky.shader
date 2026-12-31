Shader "StarFishing/StarlightTwilightSky"
{
    Properties
    {
        _ZenithColor ("Zenith Color (Royal Indigo)", Color) = (0.12, 0.16, 0.42, 1)
        _MidSkyColor ("Mid Sky Color (Dreamy Violet)", Color) = (0.46, 0.30, 0.86, 1)
        _HorizonColor ("Horizon Color (Warm Rose-Magenta)", Color) = (1.00, 0.44, 0.70, 1)
        _PeachGlowColor ("Low Horizon Golden Peach", Color) = (1.00, 0.82, 0.78, 1)
        _MoonDir ("Moon Direction", Vector) = (0.65, 0.42, 0.35, 0)
        _StarDensity ("Star Density", Range(0.5, 3.0)) = 1.85
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" "RenderPipeline"="UniversalPipeline" }
        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 viewDir : TEXCOORD0;
            };

            CBUFFER_START(UnityPerMaterial)
                half4  _ZenithColor;
                half4  _MidSkyColor;
                half4  _HorizonColor;
                half4  _PeachGlowColor;
                float4 _MoonDir;
                float  _StarDensity;
            CBUFFER_END

            float hash21(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.viewDir = IN.positionOS.xyz;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float3 dir = normalize(IN.viewDir);
                float h = saturate(dir.y * 1.15 + 0.08);
                float t = _Time.y;

                // Vibrant Muse-Dash twilight gradient
                half3 col = lerp(_PeachGlowColor.rgb, _HorizonColor.rgb, smoothstep(0.0, 0.14, h));
                col = lerp(col, _MidSkyColor.rgb, smoothstep(0.10, 0.44, h));
                col = lerp(col, _ZenithColor.rgb, smoothstep(0.38, 0.86, h));

                // Dual flowing Aurora Borealis ribbons (electric cyan + berry magenta)
                float r1 = sin(dir.x * 4.5 + dir.z * 2.1 + t * 0.22) * 0.07 + 0.46;
                float a1 = exp(-pow((h - r1) * 10.0, 2.0)) * smoothstep(0.14, 0.42, h);
                float r2 = cos(dir.x * 3.8 - dir.z * 2.8 + t * 0.18) * 0.06 + 0.56;
                float a2 = exp(-pow((h - r2) * 12.0, 2.0)) * smoothstep(0.20, 0.50, h);
                col += half3(0.30, 0.92, 1.00) * a1 * 0.22;
                col += half3(1.00, 0.44, 0.82) * a2 * 0.16;

                // Dreamy glowing crescent moon with soft halo
                float3 moonDir = normalize(_MoonDir.xyz);
                float moonDot = dot(dir, moonDir);
                float moonHalo = pow(saturate(moonDot), 18.0) * 0.35 + pow(saturate(moonDot), 90.0) * 0.55;
                col += half3(1.00, 0.92, 0.78) * moonHalo;

                float moonDisc = smoothstep(0.9972, 0.9980, moonDot);
                float3 cutDir = normalize(moonDir + float3(-0.025, 0.022, 0.015));
                float cutDisc = smoothstep(0.9974, 0.9982, dot(dir, cutDir));
                float crescent = saturate(moonDisc - cutDisc * 0.92);
                col += half3(1.00, 0.97, 0.84) * crescent * 1.45;

                // Multi-layer twinkling starfield (pinpoints + 4-point diamond stars!)
                if (dir.y > 0.04)
                {
                    float skyMask = smoothstep(0.04, 0.26, dir.y);
                    float2 uv = dir.xz / (dir.y + 0.32) * (24.0 * _StarDensity);
                    float2 cell = floor(uv);
                    float2 f = frac(uv) - 0.5;
                    float rnd = hash21(cell);
                    if (rnd > 0.88)
                    {
                        float d = length(f);
                        float twinkle = 0.52 + 0.48 * sin(t * (2.2 + rnd * 4.8) + rnd * 42.0);
                        float cross4 = exp(-abs(f.x) * 28.0) * exp(-abs(f.y) * 9.0)
                                     + exp(-abs(f.y) * 28.0) * exp(-abs(f.x) * 9.0);
                        float star = saturate(smoothstep(0.12, 0.01, d) + cross4 * (rnd > 0.95 ? 0.7 : 0.15));
                        half3 starCol = lerp(half3(1.0, 0.96, 0.82), half3(0.76, 0.94, 1.0), frac(rnd * 17.3));
                        col += starCol * star * twinkle * skyMask * 1.35;
                    }
                }

                return half4(col, 1.0);
            }
            ENDHLSL
        }
    }
}
