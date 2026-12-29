Shader "StarFishing/StarlightTwilightSky"
{
    Properties
    {
        _ZenithColor ("Zenith Color (Deep Indigo)", Color) = (0.17, 0.20, 0.40, 1)
        _MidSkyColor ("Mid Sky Color (Electric Violet)", Color) = (0.48, 0.29, 0.89, 1)
        _HorizonColor ("Horizon Color (Muse Magenta)", Color) = (1.00, 0.36, 0.66, 1)
        _PeachGlowColor ("Low Horizon Peach", Color) = (1.00, 0.75, 0.83, 1)
        _StarDensity ("Star Density", Range(0.5, 3.0)) = 1.4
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
                half4 _ZenithColor;
                half4 _MidSkyColor;
                half4 _HorizonColor;
                half4 _PeachGlowColor;
                float _StarDensity;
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

                // Smooth Muse-Dash vibrant twilight gradient
                half3 col = lerp(_PeachGlowColor.rgb, _HorizonColor.rgb, smoothstep(0.0, 0.14, h));
                col = lerp(col, _MidSkyColor.rgb, smoothstep(0.10, 0.42, h));
                col = lerp(col, _ZenithColor.rgb, smoothstep(0.38, 0.85, h));

                // Subtle electric cyan aurora shimmer ribbon in upper sky
                float ribbon = sin(dir.x * 5.0 + _Time.y * 0.25) * 0.06 + 0.48;
                float auroraMask = exp(-pow((h - ribbon) * 9.0, 2.0)) * smoothstep(0.15, 0.45, h);
                col += half3(0.30, 0.90, 1.00) * auroraMask * 0.16;

                // Twinkling procedural starfield in upper sky
                if (dir.y > 0.05)
                {
                    float2 uv = dir.xz / (dir.y + 0.35) * (24.0 * _StarDensity);
                    float2 cell = floor(uv);
                    float2 f = frac(uv) - 0.5;
                    float rnd = hash21(cell);
                    if (rnd > 0.91)
                    {
                        float d = length(f);
                        float twinkle = 0.55 + 0.45 * sin(_Time.y * (2.5 + rnd * 5.0) + rnd * 40.0);
                        float star = smoothstep(0.14, 0.01, d) * twinkle * smoothstep(0.05, 0.28, dir.y);
                        col += half3(1.0, 0.96, 0.82) * star * 1.25;
                    }
                }

                return half4(col, 1.0);
            }
            ENDHLSL
        }
    }
}
