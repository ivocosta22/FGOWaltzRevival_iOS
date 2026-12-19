// Port of "Dress/Effect/SH_NanoEff_multiple_matcap": multiplicative matcap effect used by dance
// visual effects. The matcap UV is computed from the view-space normal (the classic matcap
// technique: transform the normal to view space, take XY, scale+bias to [0,1]).
// The original blends DstColor Zero (scene × colour) with colours above 1, which brightens only in
// an HDR target (the crystals and diamonds of the Unison levels glow white on Android). Here it is
// Blend DstColor One with colour − 1: scene × (colour − 1) + scene = scene × colour, the same in
// HDR, and in an 8-bit target the brightening still shows (only darkening below 1 is lost).
Shader "Dress/Effect/SH_NanoEff_multiple_matcap" {
    Properties {
        _Color ("Color", Color) = (1,1,1,1)
        _MatCapTexture ("MatCap Texture", 2D) = "black" {}
        _MatCapColor ("MatCapColor", Color) = (1,1,1,1)
        _MatCapMaskTexture ("MatCapMask Texture", 2D) = "white" {}
    }
    SubShader {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        Pass {
            Blend DstColor One
            ZWrite Off
            Cull Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            sampler2D _MatCapTexture, _MatCapMaskTexture;
            float4 _Color, _MatCapColor;

            struct appdata {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };
            struct v2f {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float2 matcapUV : TEXCOORD1;
                float4 color : COLOR;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                // Matcap UV from view-space normal
                float3 viewN = normalize(mul((float3x3)UNITY_MATRIX_IT_MV, v.normal));
                o.matcapUV = viewN.xy * 0.5 + 0.5;
                o.color = v.color;
                return o;
            }

            float4 frag(v2f i) : SV_Target
            {
                float3 matcap = tex2D(_MatCapTexture, i.matcapUV).rgb * _MatCapColor.rgb;
                float3 mask = tex2D(_MatCapMaskTexture, i.uv).rgb;
                float3 eff = matcap * mask * _Color.a;
                // From the GLSL: result = (_Color - 1) * _Color.a * vColor.a + 1 + eff * vColor.a
                float3 base = (_Color.rgb - 1.0) * _Color.a * i.color.a + 1.0;
                float3 col = base + eff * i.color.a;
                return float4(col * i.color.rgb - 1.0, 1);
            }
            ENDCG
        }
    }
    Fallback Off
}
