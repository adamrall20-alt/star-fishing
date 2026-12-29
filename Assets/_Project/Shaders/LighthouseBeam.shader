Shader "StarFishing/LighthouseBeam"
{
    Properties
    {
        _BeamColor ("Beam Color", Color) = (1.0, 0.90, 0.62, 0.09)
        _EdgeFade ("Edge Fresnel Fade", Range(0.5, 4.0)) = 2.4
    }
    SubShader
    {
        Tags { "Queue"="Transparent+10" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Blend SrcAlpha One
        ZWrite Off
        Cull Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 normalWS    : TEXCOORD0;
                float3 worldPos    : TEXCOORD1;
                float2 uv          : TEXCOORD2;
            };

            CBUFFER_START(UnityPerMaterial)
                half4 _BeamColor;
                float _EdgeFade;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.worldPos    = TransformObjectToWorld(IN.positionOS.xyz);
                OUT.normalWS    = TransformObjectToWorldNormal(IN.normalOS);
                OUT.uv          = IN.uv;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float3 N = normalize(IN.normalWS);
                float3 V = normalize(GetWorldSpaceViewDir(IN.worldPos));
                float centerMask = pow(abs(dot(N, V)), _EdgeFade);
                float lengthFade = smoothstep(0.0, 0.15, IN.uv.y) * (1.0 - smoothstep(0.25, 1.0, IN.uv.y));
                half alpha = _BeamColor.a * centerMask * lengthFade;
                return half4(_BeamColor.rgb, alpha);
            }
            ENDHLSL
        }
    }
}
