Shader "Custom/Grid"
{
    Properties
    {
        _GridColor ("Grid Color", Color) = (0,0,0,1)
        _BackgroundColor ("Background Color", Color) = (1,1,1,1)

        _CellSize ("Cell Size", Float) = 1
        _LineWidth ("Line Width", Range(0.001,1)) = 0.03
        
        _FadeStart ("Fade Start", Float) = 10
        _FadeEnd ("Fade End", Float) = 30
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline"="UniversalPipeline"
            "RenderType"="Opaque"
        }

        Pass
        {
            Name "Forward"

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
                float4 positionCS : SV_POSITION;
                float3 worldPos : TEXCOORD0;
            };

            float4 _GridColor;
            float4 _BackgroundColor;

            float _CellSize;
            float _LineWidth;
            
            float _FadeStart;
            float _FadeEnd;

            Varyings vert(Attributes IN)
            {
                Varyings OUT;

                VertexPositionInputs pos = GetVertexPositionInputs(IN.positionOS.xyz);

                OUT.positionCS = pos.positionCS;
                OUT.worldPos = pos.positionWS;

                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                // Grid coordinates
            float2 coord = IN.worldPos.xz / _CellSize;

            // Distance to nearest grid line
            float2 grid = abs(frac(coord) - 0.5);

            // Anti-aliasing
            float2 deriv = fwidth(coord);

            float2 lineTemp = smoothstep(
                0.5 - _LineWidth - deriv,
                0.5 - _LineWidth,
                grid);

            float gridMask = 1.0 - min(lineTemp.x, lineTemp.y);

            // Distance from camera
            float distanceToCamera = distance(_WorldSpaceCameraPos, IN.worldPos);

            // Fade between two distances
            float fade = 1.0 - smoothstep(_FadeStart, _FadeEnd, distanceToCamera);

            gridMask *= fade;

            return lerp(_BackgroundColor, _GridColor, gridMask);
            }

            ENDHLSL
        }
    }
}