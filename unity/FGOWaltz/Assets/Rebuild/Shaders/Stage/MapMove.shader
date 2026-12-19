// Port of "Dress/Map/Move": sinusoidal vertex displacement along the normal.
// offset = normal * MovePower * vertexAlpha * sin(dot(pos, SeedVector) + Freq * time).
// Transparent alpha blend, no depth write.
Shader "Dress/Map/Move" {
    Properties {
        _BaseTexture ("Base Texture", 2D) = "white" {}
        _Freq ("Freq", Float) = 1
        _MovePower ("MovePower", Float) = 0.1
        _SeedVector ("SeedVector", Vector) = (0,5,0,0)
        [Toggle(_USEMULTIPLYVC_ON)] _UseMultiplyVC ("Use MultiplyVC", Float) = 0
        _NowTime ("NowTime", Float) = 0
    }
    SubShader {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        Pass {
            Tags { "LightMode"="ForwardBase" }
            Blend SrcAlpha OneMinusSrcAlpha
            ColorMask RGB
            ZWrite Off
            Cull Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma shader_feature_local _USEMULTIPLYVC_ON
            #include "UnityCG.cginc"

            sampler2D _BaseTexture; float4 _BaseTexture_ST;
            float _Freq, _MovePower, _NowTime;
            float3 _SeedVector;

            struct appdata {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
            };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float4 color : COLOR; };

            v2f vert(appdata v)
            {
                v2f o;
                float phase = dot(v.vertex.xyz, _SeedVector) + _Freq * _NowTime;
                float3 displaced = v.vertex.xyz + v.normal * _MovePower * v.color.a * sin(phase);
                o.pos = UnityObjectToClipPos(float4(displaced, v.vertex.w));
                o.uv = v.uv;
                o.color = v.color;
                return o;
            }

            float4 frag(v2f i) : SV_Target
            {
                float2 uv = i.uv * _BaseTexture_ST.xy + _BaseTexture_ST.zw;
                float4 col = tex2D(_BaseTexture, uv);
            #ifdef _USEMULTIPLYVC_ON
                col *= i.color;
            #endif
                return col;
            }
            ENDCG
        }
    }
    Fallback Off
}
