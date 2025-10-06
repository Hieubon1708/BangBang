Shader "Custom/Ground"
{
    Properties
    {
        _Texture1 ("Texture 1", 2D) = "white" {}
        _Texture1_Tilling ("Texture 1 Tilling", float) = 1.0
        _Texture2 ("Texture 2", 2D) = "white" {}
        _Texture2_Tilling ("Texture 2 Tilling", float) = 1.0
        _Texture3 ("Texture 3", 2D) = "white" {}
        _Texture3_Tilling ("Texture 3 Tilling", float) = 1.0
        _Texture4 ("Texture 4", 2D) = "white" {}
        _Texture4_Tilling ("Texture 4 Tilling", float) = 1.0
        _Texture5 ("Splatmap (R:Tex2, G:Tex3, B:Tex4)", 2D) = "white" {}
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" }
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

            sampler2D _Texture1;
            sampler2D _Texture2;
            sampler2D _Texture3;
            sampler2D _Texture4;
            sampler2D _Texture5;

            float _Texture1_Tilling;
            float _Texture2_Tilling;
            float _Texture3_Tilling;
            float _Texture4_Tilling;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 col;

                // Lấy giá trị màu từ splatmap
                fixed4 splatCol = tex2D(_Texture5, i.uv);
                
                // Lấy màu từ các texture
                fixed4 tex1 = tex2D(_Texture1, i.uv * _Texture1_Tilling);
                fixed4 tex2 = tex2D(_Texture2, i.uv * _Texture2_Tilling);
                fixed4 tex3 = tex2D(_Texture3, i.uv * _Texture3_Tilling);
                fixed4 tex4 = tex2D(_Texture4, i.uv * _Texture4_Tilling);
                
                // Pha trộn mượt mà các texture
                // Bắt đầu với texture 1 làm nền
                col = tex1;
                
                // Lerp texture 2 với texture hiện tại (nền), sử dụng kênh R làm hệ số
                col = lerp(col, tex2, splatCol.r);
                
                // Tiếp tục lerp texture 3, sử dụng kênh G làm hệ số
                col = lerp(col, tex3, splatCol.g);
                
                // Cuối cùng, lerp texture 4, sử dụng kênh B làm hệ số
                col = lerp(col, tex4, splatCol.b);
                
                return col;
            }
            ENDCG
        }
    }
}