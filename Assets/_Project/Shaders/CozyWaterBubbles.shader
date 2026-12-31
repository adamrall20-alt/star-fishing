Shader "StarFishing/CozyWaterBubbles"
{
    Properties
    {
        _CoreColor ("Core Tint", Color) = (0.58, 0.92, 1.00, 0.24)
        _RimColorA ("Iridescent Rim Cyan", Color) = (0.38, 0.96, 1.00, 1.0)
        _RimColorB ("Iridescent Rim Berry", Color) = (1.00, 0.56, 0.86, 1.0)
        _SpecColor ("Specular Highlight", Color) = (1.00, 0.98, 0.90, 1.0)
        _WobbleAmp ("Wobble Amplitude", Range(0.0, 0.2)) = 0.06
        _WobbleSpeed ("Wobble Speed", Range(0.5, 8.0)) = 3.2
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
        Cull Back

        Pass
        {
            Name "CozyWaterBubblesForward"
            Tags { "LightMode"="UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 worldPos    : TEXCOORD0;
                float3 worldNormal : TEXCOORD1;
            };

            CBUFFER_START(UnityPerMaterial)
                half4 _CoreColor;
                half4 _RimColorA;
                half4 _RimColorB;
                half4 _SpecColor;
                float _WobbleAmp;
                float _WobbleSpeed;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                float3 wpBase = TransformObjectToWorld(IN.positionOS.xyz);
                float t = _Time.y * _WobbleSpeed;
                float wobble = sin(t + wpBase.x * 5.0 + wpBase.z * 4.0 + IN.positionOS.y * 6.0) * _WobbleAmp;
                float3 posOS = IN.positionOS.xyz + IN.normalOS * wobble;

                OUT.worldPos = TransformObjectToWorld(posOS);
                OUT.worldNormal = TransformObjectToWorldNormal(IN.normalOS);
                OUT.positionHCS = TransformWorldToHClip(OUT.worldPos);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float3 N = normalize(IN.worldNormal);
                float3 V = normalize(GetWorldSpaceViewDir(IN.worldPos));

                float fresnel = pow(1.0 - saturate(dot(N, V)), 2.2);
                float iridShift = sin(_Time.y * 2.1 + IN.worldPos.x * 3.0 + IN.worldPos.y * 4.0) * 0.5 + 0.5;
                half3 rimCol = lerp(_RimColorA.rgb, _RimColorB.rgb, iridShift);

                float3 lightDir = normalize(float3(0.45, 0.85, -0.35));
                float3 halfVec = normalize(lightDir + V);
                float spec = smoothstep(0.92, 0.985, saturate(dot(N, halfVec)));

                half3 col = lerp(_CoreColor.rgb, rimCol, saturate(fresnel * 0.88));
                col += _SpecColor.rgb * spec * 1.25;

                half alpha = saturate(_CoreColor.a + fresnel * 0.72 + spec * 0.85);
                return half4(col, alpha);
            }
            ENDHLSL
        }
    }
}
