Shader "Custom/RadialFill"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Center ("Center", Vector) = (0.5, 0.5, 0, 0)
        _Radius ("Radius", Float) = 0.0
        _AspectRatio ("Aspect Ratio (Width/Height)", Float) = 0.0// 4K UHD: 3840/2160
        _EdgeSoftness ("Edge Softness", Float) = 0.5
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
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
            float4 _MainTex_ST;
            float4 _Center;
            float _Radius;
            float _AspectRatio;
            float _EdgeSoftness;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float2 adjustedUV = i.uv;
                adjustedUV.x *= _AspectRatio;
                float2 adjustedCenter = _Center.xy;
                adjustedCenter.x *= _AspectRatio;

                float dist = distance(adjustedUV, adjustedCenter);
                fixed4 col = tex2D(_MainTex, i.uv);

                float alpha = 1.0 - smoothstep(_Radius - _EdgeSoftness, _Radius, dist);
                col.a *= alpha;

                return col;
            }
            ENDCG
        }
    }
}