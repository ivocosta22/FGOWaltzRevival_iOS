// Port of "Dress/Map/TransparentShadowReceiver2": a flat plane showing only the realtime shadow
// that falls on it: _ShadowColor with alpha = (1 - shadow attenuation) * _ShadowColor.a.
Shader "Dress/Map/TransparentShadowReceiver2" {
    Properties {
        _ShadowColor ("Shadow Color", Color) = (0,0,0,1)
    }
    SubShader {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        Pass {
            Name "ShadowReceive"
            Tags { "LightMode"="ForwardBase" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Back
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fwdbase nolightmap nodirlightmap nodynlightmap novertexlight
            #include "UnityCG.cginc"
            #include "AutoLight.cginc"

            float4 _ShadowColor;
            struct appdata { float4 vertex : POSITION; };
            struct v2f { float4 pos : SV_POSITION; UNITY_SHADOW_COORDS(1) };

            v2f vert(appdata v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); TRANSFER_SHADOW(o); return o; }
            float4 frag(v2f i) : SV_Target
            {
                float atten = SHADOW_ATTENUATION(i);
                return float4(_ShadowColor.rgb, (1.0 - atten) * _ShadowColor.a);
            }
            ENDCG
        }
    }
    Fallback Off
}
