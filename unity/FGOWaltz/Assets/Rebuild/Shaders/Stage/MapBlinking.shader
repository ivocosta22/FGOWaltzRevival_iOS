// Port of "Dress/Map/Blinking": pulsing glow. Additive blend, no depth write.
// sin(time * GlowSpeed + pi) * texture, clamped, times EmissionColor.
Shader "Dress/Map/Blinking" {
    Properties {
        _Base_Texture ("Base_Texture", 2D) = "white" {}
        _GlowSpeed ("GlowSpeed", Float) = 0
        [Toggle(_TIMINGREVERSE_ON)] _TimingReverse ("Timing Reverse", Float) = 0
        [Toggle(_USEEMISSION_ON)] _UseEmission ("Use Emission", Float) = 1
        _EmissionColor ("Emission Color", Color) = (4,4,4,1)
        _NowTime ("NowTime", Float) = 0
    }
    SubShader {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        Pass {
            Blend One One
            ColorMask RGB
            ZWrite Off
            Cull Back
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma shader_feature_local _USEEMISSION_ON
            #pragma shader_feature_local _TIMINGREVERSE_ON
            #include "UnityCG.cginc"

            sampler2D _Base_Texture; float4 _Base_Texture_ST;
            float _GlowSpeed, _NowTime;
            float4 _EmissionColor;

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };

            v2f vert(appdata v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.uv; return o; }

            float4 frag(v2f i) : SV_Target
            {
                float phase = _NowTime * _GlowSpeed + 3.14159265;
            #ifdef _TIMINGREVERSE_ON
                phase = -phase;
            #endif
                float glow = sin(phase);
                float4 tex = tex2D(_Base_Texture, i.uv);
                float3 col = saturate(glow * tex.rgb);
            #ifdef _USEEMISSION_ON
                col *= _EmissionColor.rgb;
            #endif
                return float4(col, 1);
            }
            ENDCG
        }
    }
    Fallback Off
}
