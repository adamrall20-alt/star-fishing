Shader "StarFishing/StarryWater3D"
{
    Properties
    {
        _DeepColor ("Deep Water Indigo", Color) = (0.19, 0.23, 0.48, 1)
        _ReflectPink ("Sky Reflection Pink", Color) = (0.85, 0.42, 0.74, 1)
        _ReflectCyan ("Starlight Cyan", Color) = (0.30, 0.90, 1.00, 1)
        _SparkleColor ("Star Sparkle Gold", Color) = (1.00, 0.95, 0.75, 1)
    }
    SubShader
    {
        Tags { "Queue"="Geometry" "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 worldPos : TEXCOORD0;
            };

            CBUFFER_START(UnityPerMaterial)
                half4 _DeepColor;
                half4 _ReflectPink;
                half4 _ReflectCyan;
                half4 _SparkleColor;
            CBUFFER_END

            float hash21(float2 p)
            {
                p = frac(p * float2(234.34, 435.345));
                p += dot(p, p + 34.23);
                return frac(p.x * p.y);
            }

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                float3 wp = TransformObjectToWorld(IN.positionOS.xyz);
                wp.y += sin(wp.x * 0.65 + _Time.y * 1.4) * 0.04 + cos(wp.z * 0.75 + _Time.y * 1.1) * 0.03;
                OUT.worldPos = wp;
                OUT.positionHCS = TransformWorldToHClip(wp);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float2 wp = IN.worldPos.xz;
                float t = _Time.y;

                // Soft shimmering water waves
                float w1 = sin(wp.x * 0.55 + t * 0.9 + sin(wp.y * 0.4)) * 0.5 + 0.5;
                float w2 = cos(wp.y * 0.62 - t * 0.75 + wp.x * 0.25) * 0.5 + 0.5;
                float ripple = smoothstep(0.35, 0.92, w1 * w2);

                // Horizon pink reflection band
                float pinkBand = smoothstep(-8.0, 22.0, wp.x) * (0.45 + 0.35 * sin(wp.y * 0.15 + t * 0.4));
                half3 col = lerp(_DeepColor.rgb, _ReflectPink.rgb, saturate(pinkBand * 0.48));
                col = lerp(col, _ReflectCyan.rgb, ripple * 0.26);

                // Twinkling star reflections on the water surface
                float2 grid = floor(wp * 0.85);
                float2 f = frac(wp * 0.85) - 0.5;
                float r = hash21(grid);
                if (r > 0.86)
                {
                    float d = length(f);
                    float tw = 0.45 + 0.55 * sin(t * (2.2 + r * 4.0) + r * 30.0);
                    float sp = smoothstep(0.16, 0.02, d) * tw;
                    col += _SparkleColor.rgb * sp * 0.95;
                }

                return half4(col, 1.0);
            }
            ENDHLSL
        }
    }
}
