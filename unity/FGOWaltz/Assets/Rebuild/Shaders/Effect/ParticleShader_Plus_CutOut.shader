Shader "Dress/Effect/ParticleShader_Plus_CutOut" {
	Properties {
		_Color ("Color", Vector) = (1,1,1,1)
		_MainTex ("Texture", 2D) = "white" {}
		_HDR ("HDR", Vector) = (0,0,0,0)
		_RGBUSpeed ("RGB U Speed", Float) = 0
		_RGBVSpeed ("RGB V Speed", Float) = 0
		_AlphaUSpeed ("Alpha U Speed", Float) = 0
		_AlphaVSpeed ("Alpha V Speed", Float) = 0
		_Tex_AlphaPower ("Tex_AlphaPower", Float) = 1
		_CutOutPower ("CutOutPower", Float) = 1
		[HideInInspector] _Cutoff ("Alpha cutoff", Range(0, 1)) = 0.5
	}
	SubShader {
		Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
		Pass {
			Cull Off ZWrite Off Blend One Zero
			CGPROGRAM
			#pragma vertex PPVert
			#pragma fragment frag
			#pragma multi_compile_instancing
			#include "ParticlePlusCore.cginc"
			fixed4 frag(v2f i) : SV_Target { float3 c; float a; PPSample(i, c, a); clip(a * _CutOutPower - 0.5); return float4(c, 1); }
			ENDCG
		}
	}
}
