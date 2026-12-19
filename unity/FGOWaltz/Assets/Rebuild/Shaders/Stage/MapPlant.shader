// Port of "Dress/Map/Plant": vegetation with wind-driven UV distortion and alpha cutout.
// Wind: sin(pos.x*0.1 + time*WindSpeed) * pos.y * 0.2 * vertexAlpha, displaces along BranchDirection.
// The noise texture is sampled at that displaced UV, then blended with the base position.
Shader "Dress/Map/Plant" {
    Properties {
        _Cutoff ("Mask Clip Value", Float) = 0.5
        _BaseTexture ("BaseTexture", 2D) = "white" {}
        _NoiseTextureWind ("NoiseTexture(Wind)", 2D) = "white" {}
        _WindSize ("WindSize", Range(0, 1)) = 0.05
        _WindDirection ("WindDirection", Vector) = (0,0,0,0)
        _WindSpeed ("WindSpeed", Float) = 1
        _BranchDirection ("BranchDirection", Vector) = (0,0,0,0)
        [Toggle(_USEMULTIPLYVC_ON)] _UseMultiplyVC ("Use MultiplyVC", Float) = 0
        _NowTime ("NowTime", Float) = 0
    }
    SubShader {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        Pass {
            Tags { "LightMode"="ForwardBase" }
            Cull Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma shader_feature_local _USEMULTIPLYVC_ON
            #include "UnityCG.cginc"

            sampler2D _BaseTexture; float4 _BaseTexture_ST;
            sampler2D _NoiseTextureWind;
            float _Cutoff, _WindSize, _WindSpeed, _NowTime;
            float2 _WindDirection;
            float4 _BranchDirection;

            struct appdata {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
            };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };

            v2f vert(appdata v)
            {
                v2f o;
                float wind = sin(v.vertex.x * 0.1 + _NowTime * _WindSpeed) * v.vertex.y * 0.2 * v.color.a;
                float3 displaced = v.vertex.xyz + wind * _BranchDirection.xyz;
                o.pos = UnityObjectToClipPos(float4(displaced, v.vertex.w));
                o.uv = v.uv;
                return o;
            }

            float4 frag(v2f i) : SV_Target
            {
                float2 baseUV = i.uv * _BaseTexture_ST.xy + _BaseTexture_ST.zw;
                // Wind distortion on the UV
                float2 windUV = _NowTime * _WindSpeed * _WindDirection + baseUV;
                float2 noise = tex2D(_NoiseTextureWind, windUV).xy;
                float2 uv = baseUV + (noise - baseUV) * _WindSize;
                float4 col = tex2D(_BaseTexture, uv);
                clip(col.a - _Cutoff);
                return float4(col.rgb, 1);
            }
            ENDCG
        }
    }
    Fallback Off
}
