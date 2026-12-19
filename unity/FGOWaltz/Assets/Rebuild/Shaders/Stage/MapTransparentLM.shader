// Port of "Dress/Map/Transparent_LM": transparent with custom lightmap and vertex colour.
Shader "Dress/Map/Transparent_LM" {
    Properties {
        _MainTex ("MainTex", 2D) = "white" {}
        [Toggle(_USELIGHTMAP_ON)] _UseLightMap ("Use LightMap", Float) = 1
        _lightmap ("lightmap", 2D) = "white" {}
        [Toggle(_USEMULTIPLYVC_ON)] _UseMultiplyVC ("Use MultiplyVC", Float) = 0
        [Enum(UnityEngine.Rendering.CompareFunction)] _ZTestMode ("ZTest Mode", Float) = 4
        [Enum(Off, 0, On, 1)] _ZWrite ("ZWrite", Float) = 1
    }
    SubShader {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        Pass {
            Name "Unlit"
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite [_ZWrite]
            ZTest [_ZTestMode]
            Cull Back
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma shader_feature_local _USELIGHTMAP_ON
            #pragma shader_feature_local _USEMULTIPLYVC_ON
            #include "UnityCG.cginc"

            sampler2D _MainTex; float4 _MainTex_ST;
            sampler2D _lightmap;

            struct appdata {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
                float2 uv2 : TEXCOORD1;
            };
            struct v2f {
                float4 pos : SV_POSITION;
                float4 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv.xy = TRANSFORM_TEX(v.uv, _MainTex);
                o.uv.zw = v.uv2;
                o.color = v.color;
                return o;
            }

            float4 frag(v2f i) : SV_Target
            {
                float4 col = tex2D(_MainTex, i.uv.xy);
            #ifdef _USELIGHTMAP_ON
                float3 lm = tex2D(_lightmap, i.uv.zw).rgb * unity_Lightmap_HDR.x;
                col.rgb *= lm;
            #endif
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
