Shader "Custom/RoundedQuadShader"
{
    Properties
    {
        _MainTex("Texture", 2D) = "white" {}
        _Roundness("Roundness", Range(0, 0.5)) = 0.1
    }
        SubShader
        {
            Tags { "RenderType" = "Opaque" }
            LOD 100

            Pass
            {
                CGPROGRAM
                #pragma vertex vert
                #pragma fragment frag
                #include "UnityCG.cginc"

                struct appdata
                {
                    float4 vertex : POSITION;
                    float2 uv : TEXCOORD0;
                };

                struct v2f
                {
                    float2 uv : TEXCOORD0;
                    float4 vertex : SV_POSITION;
                };

                sampler2D _MainTex;
                float _Roundness;

                v2f vert(appdata v)
                {
                    v2f o;
                    o.vertex = UnityObjectToClipPos(v.vertex);
                    o.uv = v.uv;
                    return o;
                }

                half4 frag(v2f i) : SV_Target
                {
                    float2 uv = i.uv * 2.0 - 1.0;
                    float2 absUV = abs(uv);
                    float maxUV = max(absUV.x, absUV.y);
                    float roundMask = smoothstep(0.5 - _Roundness, 0.5, maxUV);
                    half4 texColor = tex2D(_MainTex, i.uv);
                    return lerp(texColor, half4(0, 0, 0, 0), roundMask);
                }
                ENDCG
            }
        }
}