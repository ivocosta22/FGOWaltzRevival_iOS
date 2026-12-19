// Port of "Hidden/Taecg/ReplacementShadow": every opaque caster drawn plain white into the
// MobileFastShadow camera's texture (replacement by RenderType).
Shader "Rebuild/ShadowSilhouette" {
    SubShader {
        Tags { "RenderType"="Opaque" }
        Pass {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float4 vert(float4 v : POSITION) : SV_POSITION { return UnityObjectToClipPos(v); }
            float4 frag() : SV_Target { return 1; }
            ENDCG
        }
    }
}
