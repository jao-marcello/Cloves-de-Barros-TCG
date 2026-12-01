Shader "Custom/MobileCRT"
{
    Properties
    {
        _Brightness ("Brilho Geral", Range(0.5, 2.5)) = 1.35
        _Curvature ("Curvatura da Tela", Range(0.0, 0.2)) = 0.03
        _ScanlineDensity ("Densidade das Linhas", Float) = 450.0
        _ScanlineIntensity ("Força das Linhas", Range(0.0, 0.5)) = 0.06
        _VignetteIntensity ("Escurecimento Bordas", Range(0.0, 1.0)) = 0.15
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        ZWrite Off Cull Off

        Pass
        {
            Name "MobileCRTPass"

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                uint vertexID : SV_VertexID;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            TEXTURE2D_X(_BlitTexture);
            SAMPLER(sampler_BlitTexture);

            float _Brightness;
            float _Curvature;
            float _ScanlineDensity;
            float _ScanlineIntensity;
            float _VignetteIntensity;

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = GetFullScreenTriangleVertexPosition(input.vertexID);
                output.uv = GetFullScreenTriangleTexCoord(input.vertexID);
                return output;
            }

            float2 CurveUV(float2 uv)
            {
                uv = uv * 2.0 - 1.0;
                float2 offset = abs(uv.yx) * _Curvature;
                uv = uv + uv * offset * offset;
                uv = uv * 0.5 + 0.5;
                return uv;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float2 uv = CurveUV(input.uv);

                // Pinta de preto fora da curvatura do tubo
                if (uv.x < 0.0 || uv.x > 1.0 || uv.y < 0.0 || uv.y > 1.0)
                    return half4(0, 0, 0, 1);

                // Aberração cromática sutil nas bordas
                float2 dist = (uv - 0.5) * 0.002;
                half r = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_BlitTexture, uv + dist).r;
                half g = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_BlitTexture, uv).g;
                half b = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_BlitTexture, uv - dist).b;
                half3 col = half3(r, g, b);

                // Compensa o escurecimento aumentando o brilho antes das linhas
                col *= _Brightness;

                // Scanlines suaves
                float scanline = sin((uv.y * _ScanlineDensity) + (_Time.y * 5.0)) * 0.5 + 0.5;
                col -= scanline * _ScanlineIntensity;

                // Vinheta suavizada para manter o centro da mesa claro
                float2 vigUV = uv * (1.0 - uv.yx);
                float vig = vigUV.x * vigUV.y * 25.0;
                vig = pow(saturate(vig), _VignetteIntensity);
                col *= vig;

                return half4(col, 1.0);
            }
            ENDHLSL
        }
    }
}