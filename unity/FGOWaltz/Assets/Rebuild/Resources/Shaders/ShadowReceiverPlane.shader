// The drop shadow's receiver plane (Dress.Map.ShadowReceiver + MobileFastShadow's projector, in
// one): the plane maps itself into the shadow camera (_ShadowMatrix: world -> 0..1 uv), samples
// the caster silhouette times the falloff (Taecg/Projector/ProjectorShadow) and multiplies the
// floor beneath towards _Color (after the transparent floor layers: the ballroom's reflective
// floor is drawn in the transparent queue and would cover it): out = 1 - s * (1 - _Color), s = sil * falloff * _Intensity.
Shader "Rebuild/ShadowReceiverPlane" {
    Properties {
        _Color ("Color", Color) = (0,0,0,1)
        _ShadowTex ("Shadow Texture", 2D) = "black" {}
        _FalloffTex ("Falloff Texture", 2D) = "white" {}
        _Intensity ("Intensity", Range(0, 1)) = 0.5
    }
    SubShader {
        Tags { "Queue"="Transparent+100" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Pass {
            ZWrite Off
            Offset -1, -1
            Blend DstColor Zero
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float4x4 _ShadowMatrix;
            sampler2D _ShadowTex, _FalloffTex;
            float4 _Color; float _Intensity;
            struct v2f { float4 pos : SV_POSITION; float4 uv : TEXCOORD0; };
            v2f vert(float4 v : POSITION)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v);
                o.uv = mul(_ShadowMatrix, mul(unity_ObjectToWorld, v));
                return o;
            }
            float4 frag(v2f i) : SV_Target
            {
                float2 uv = i.uv.xy / i.uv.w;
                float inside = all(uv >= 0) && all(uv <= 1) ? 1 : 0;
                float s = tex2D(_ShadowTex, uv).r * tex2D(_FalloffTex, uv).r * _Intensity * inside;
                return 1.0 - s * (1.0 - _Color);
            }
            ENDCG
        }
    }
}
