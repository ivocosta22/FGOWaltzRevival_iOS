// Port of "Dress/Map/Sky": scrolling skybox texture with bloom and fog blend.
Shader "Dress/Map/Sky" {
    Properties {
        _MainTex ("MainTex", 2D) = "white" {}
        _ScrollSpeed ("Scroll Speed", Vector) = (-0.005,0,0,0)
        _Tiling ("Tiling", Vector) = (1,1,0,0)
        [Toggle(_USEBLOOM_ON)] _UseBloom ("Use Bloom", Float) = 0
        _BloomPower ("BloomPower", Float) = 1
        _FogRate ("FogRate", Range(0, 1)) = 0.8
        _NowTime ("NowTime", Float) = 0
    }
    SubShader {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        Pass {
            Tags { "LightMode"="ForwardBase" }
            Cull Back
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma shader_feature_local _USEBLOOM_ON
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float2 _ScrollSpeed, _Tiling;
            float _BloomPower, _FogRate, _NowTime;

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };

            v2f vert(appdata v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.uv; return o; }

            float4 frag(v2f i) : SV_Target
            {
                float2 uv = i.uv * _Tiling + _NowTime * _ScrollSpeed;
                float4 tex = tex2D(_MainTex, uv);
                // GLSL: bloomed = tex.rgb * (tex.a * BloomPower + 1); then lerp toward fogColor
                float b = 1.0;
            #ifdef _USEBLOOM_ON
                b = tex.a * _BloomPower + 1.0;
            #endif
                float3 bloomed = tex.rgb * b;
                float3 col = bloomed + (unity_FogColor.rgb - bloomed) * _FogRate;
                return float4(col, 1);
            }
            ENDCG
        }
    }
    Fallback Off
}
