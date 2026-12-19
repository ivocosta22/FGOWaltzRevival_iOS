// Port of "Dress/Map/MoveCircular": circular vertex displacement (sin/cos on x/z).
// offset = (sin, 0, cos)(Freq * time) * MovePower * vertexAlpha. Transparent blend.
Shader "Dress/Map/MoveCircular" {
    Properties {
        _BaseTexture ("Base Texture", 2D) = "white" {}
        _Freq ("Freq", Float) = 0.015
        _MovePower ("MovePower", Vector) = (1,0,0.5,0)
        [Toggle(_USERIM_ON)] _UseRim ("Use Rim", Float) = 0
        _RimColor ("Rim Color", Color) = (1,0,0,0)
        _RimScale ("Rim Scale", Range(0, 1)) = 1
        _RimPower ("Rim Power", Range(0, 2)) = 1
        [Toggle(_USEMULTIPLYVC_ON)] _UseMultiplyVC ("Use MultiplyVC", Float) = 0
        _NowTime ("NowTime", Float) = 0
    }
    SubShader {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        Pass {
            Tags { "LightMode"="ForwardBase" }
            Blend SrcAlpha OneMinusSrcAlpha
            Cull Back
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma shader_feature_local _USERIM_ON
            #pragma shader_feature_local _USEMULTIPLYVC_ON
            #include "UnityCG.cginc"

            sampler2D _BaseTexture; float4 _BaseTexture_ST;
            float _Freq, _NowTime;
            float3 _MovePower;
            float4 _RimColor; float _RimScale, _RimPower;

            struct appdata {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
            };
            struct v2f {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
            #ifdef _USERIM_ON
                float3 wNormal : TEXCOORD1;
                float3 wPos : TEXCOORD2;
            #endif
            };

            v2f vert(appdata v)
            {
                v2f o;
                float t = _Freq * _NowTime;
                float3 offset = float3(sin(t), 0, cos(t)) * _MovePower * v.color.a;
                float3 displaced = v.vertex.xyz + offset;
                o.pos = UnityObjectToClipPos(float4(displaced, v.vertex.w));
                o.uv = v.uv;
            #ifdef _USERIM_ON
                float3 wp = mul(unity_ObjectToWorld, float4(displaced, 1)).xyz;
                o.wNormal = normalize(mul(v.normal, (float3x3)unity_WorldToObject));
                o.wPos = wp;
            #endif
                return o;
            }

            float4 frag(v2f i) : SV_Target
            {
                float2 uv = i.uv * _BaseTexture_ST.xy + _BaseTexture_ST.zw;
                float4 col = tex2D(_BaseTexture, uv);
            #ifdef _USERIM_ON
                float3 viewDir = normalize(_WorldSpaceCameraPos - i.wPos);
                float ndv = dot(i.wNormal, viewDir);
                float rim = saturate(pow(1.0 - ndv, 1.336) * _RimScale);
                col.rgb += rim * _RimColor.rgb * _RimPower;
            #endif
                return col;
            }
            ENDCG
        }
    }
    Fallback Off
}
