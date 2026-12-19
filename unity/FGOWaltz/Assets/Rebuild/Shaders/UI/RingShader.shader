// Port of Dress/UI/RingShader: samples the texture radially rescaled by _ImageScale around the
// centre and discards outside [_InnerRadius, _OuterRadius]. Alpha blended, ZTest Always.
Shader "Dress/UI/RingShader" {
	Properties {
		_MainTex ("Texture", 2D) = "white" {}
		_InnerRadius ("Inner Radius", Range(0, 0.5)) = 0.3
		_OuterRadius ("Outer Radius", Range(0, 0.5)) = 0.2
		_ImageScale ("Image Scale", Float) = 1.0
		_Color ("Color", Color) = (1,1,1,1)
	}
	SubShader {
		Pass {
			ZTest Always ZWrite Off Cull Back Blend SrcAlpha OneMinusSrcAlpha
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			sampler2D _MainTex; float4 _MainTex_ST; float4 _Color;
			float _InnerRadius, _OuterRadius, _ImageScale;
			struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
			v2f vert(float4 vertex : POSITION, float2 uv : TEXCOORD0)
			{
				v2f o; o.pos = UnityObjectToClipPos(vertex); o.uv = TRANSFORM_TEX(uv, _MainTex); return o;
			}
			fixed4 frag(v2f i) : SV_Target
			{
				float2 d = i.uv - 0.5;
				float r = (length(d) - _OuterRadius) * _ImageScale + _OuterRadius;
				clip((r < _InnerRadius || r > _OuterRadius) ? -1 : 1);
				float a = atan2(d.x, d.y);
				return tex2D(_MainTex, float2(sin(a), cos(a)) * r + 0.5) * _Color;
			}
			ENDCG
		}
	}
}
