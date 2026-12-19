// Port of "Dress/UI/Particle/Transparent": UI particle effects with configurable blend,
// emission and vertex colour, plus UI stencil/mask support.
Shader "Dress/UI/Particle/Transparent" {
    Properties {
        _MainTex ("MainTex", 2D) = "white" {}
        [Toggle(_USEEMISSION_ON)] _UseEmission ("Use Emission", Float) = 1
        _EmissionColor ("EmissionColor", Color) = (1,1,1,1)
        [Toggle(_USEMULTIPLYVC_ON)] _UseMultiplyVC ("Use MultiplyVC", Float) = 0
        [Enum(UnityEngine.Rendering.BlendMode)] _SrcFactor ("Src Factor", Float) = 5
        [Enum(UnityEngine.Rendering.BlendMode)] _DstFactor ("Dst Factor", Float) = 10
        _ColorMask ("Color Mask", Float) = 15
        _Stencil ("Stencil ID", Float) = 0
        _StencilComp ("Stencil Comparison", Float) = 8
        _StencilOp ("Stencil Operation", Float) = 0
    }
    SubShader {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        Pass {
            Name "Unlit"
            Blend [_SrcFactor] [_DstFactor]
            ColorMask [_ColorMask]
            ZWrite Off
            ZTest [unity_GUIZTestMode]
            Cull Off
            Stencil { Ref [_Stencil] Comp [_StencilComp] Pass [_StencilOp] }
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma shader_feature_local _USEEMISSION_ON
            #pragma shader_feature_local _USEMULTIPLYVC_ON
            #include "UnityCG.cginc"

            sampler2D _MainTex; float4 _MainTex_ST;
            float4 _EmissionColor;

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; float4 color : COLOR; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float4 color : COLOR; };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color;
                return o;
            }

            float4 frag(v2f i) : SV_Target
            {
                float2 uv = i.uv * _MainTex_ST.xy + _MainTex_ST.zw;
                float4 col = tex2D(_MainTex, uv);
            #ifdef _USEEMISSION_ON
                col *= _EmissionColor;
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
