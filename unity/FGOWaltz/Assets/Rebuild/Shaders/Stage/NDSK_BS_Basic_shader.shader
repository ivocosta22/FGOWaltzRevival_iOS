// Port of the game's "BG/NDSK_BS_Basic_shader" (most stage geometry). Reconstructed from the
// compiled GLSL of all five copies in shaders_src/BG__NDSK_BS_Basic_shader*.shader.txt.
// Unlit: lighting is baked into the textures and the scene lightmap.
//   colour = main texture, then optionally: sub texture (3rd UV set) blended by _SBM,
//   + vertex-computed specular, a cubemap reflection mix, x vertex colour, x lightmap, fog.
//   alpha  = main.a * result.a   (so main.a squared when nothing else changes alpha)
// Multiply and Cutout sub blending were never compiled in the shipped game; they are
// implemented as their names suggest.
Shader "BG/NDSK_BS_Basic_shader" {
    Properties {
        [KeywordEnum(Opaque,Cutout,Transparent,Additive)] _RM ("RenderMode", Float) = 0
        _SrcBlend ("Blend Src", Float) = 1
        _DstBlend ("Blend Dst", Float) = 0
        _ZWrite ("ZWrite", Float) = 1
        _CullMode ("CullMode", Float) = 2
        _Cutoff ("Cutoff", Range(0, 1)) = 0.5
        [KeywordEnum(Back,Front,Off)] _CULL ("CullingMode", Float) = 0
        _MainTex ("Texture", 2D) = "white" {}
        [Toggle] _SUB ("SubTexture ON", Float) = 0
        _SubTex ("SubTexture", 2D) = "white" {}
        [KeywordEnum(AlphaBlend,Additive,Multiply,Overlay,Cutout)] _SBM ("Sub Blend Mode", Float) = 0
        _SubCutoff ("SubTexCutoff", Range(0, 1)) = 0.5
        [Toggle] _SPEC ("Specular ON", Float) = 0
        _SpecColorT ("Specular Color", Color) = (1,1,1,1)
        _SpecPower ("highlight Size", Range(0.1, 50)) = 20
        _SpecStrength ("highlight Power", Range(1, 5)) = 1
        _SpecAngleX ("Specular Angle X", Range(-1, 1)) = 0
        _SpecAngleY ("Specular Angle Y", Range(-1, 1)) = 0
        _SpecAngleZ ("Specular Angle Z", Range(-1, 1)) = 0
        [Toggle] _REFLECT ("Reflection", Float) = 0
        _Cubemap ("CubeMap Texture", Cube) = "black" {}
        _RefColor ("Ref Color", Color) = (1,1,1,1)
        _RefVal ("Reflectivity", Range(0, 1)) = 0
        [Toggle] _FOG ("Fog", Float) = 0
        [Toggle] _VERTEX ("VertexColor", Float) = 0
        [Toggle] _LIGHTMAP ("Lightmap", Float) = 0
        [Toggle] _ZWRITE ("ZWrite", Float) = 0
    }
    SubShader {
        Tags { "RenderType"="Opaque" }
        LOD 100
        Pass {
            Tags { "LightMode"="ForwardBase" }
            Cull [_CullMode]
            ZWrite [_ZWrite]
            Blend [_SrcBlend] [_DstBlend]
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile _ LIGHTMAP_ON
            #pragma multi_compile_fog
            #pragma shader_feature_local _SUB_ON
            #pragma shader_feature_local _SBM_ALPHABLEND _SBM_ADDITIVE _SBM_MULTIPLY _SBM_OVERLAY _SBM_CUTOUT
            #pragma shader_feature_local _SPEC_ON
            #pragma shader_feature_local _REFLECT_ON
            #pragma shader_feature_local _VERTEX_ON
            #pragma shader_feature_local _LIGHTMAP_ON
            #pragma shader_feature_local _FOG_ON
            #pragma shader_feature_local _ALPHATEST_ON
            #include "UnityCG.cginc"

            sampler2D _MainTex; float4 _MainTex_ST;
            sampler2D _SubTex; float4 _SubTex_ST;
            samplerCUBE _Cubemap;
            float _Cutoff, _SubCutoff;
            float4 _SpecColorT; float _SpecPower, _SpecStrength, _SpecAngleX, _SpecAngleY, _SpecAngleZ;
            float4 _RefColor; float _RefVal;

            struct appdata {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
                float2 uvLightmap : TEXCOORD1;
                float2 uvSub : TEXCOORD2;
            };
            struct v2f {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float2 uvLightmap : TEXCOORD1;
                float2 uvSub : TEXCOORD2;
                float3 spec : TEXCOORD3;
                float3 refl : TEXCOORD4;
                float4 color : COLOR;
                UNITY_FOG_COORDS(5)
            };

            v2f vert(appdata v)
            {
                v2f o;
                float3 wpos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.pos = UnityWorldToClipPos(wpos);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.uvLightmap = v.uvLightmap * unity_LightmapST.xy + unity_LightmapST.zw;
                o.uvSub = TRANSFORM_TEX(v.uvSub, _SubTex);
                float3 view = normalize(_WorldSpaceCameraPos - wpos);
                float3 n = normalize(mul(v.normal, (float3x3)unity_WorldToObject));
                float3 h = normalize(view + float3(_SpecAngleX, _SpecAngleY, _SpecAngleZ));
                o.spec = exp2(log2(max(dot(n, h), 0.0)) * (50.0 / _SpecPower)) * _SpecColorT.rgb * _SpecStrength;
                float3 hv = view * 0.5;
                o.refl = (hv - 2.0 * dot(hv, n) * n) * float3(-1, -1, 1);
                o.color = v.color;
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            float4 frag(v2f i) : SV_Target
            {
                float4 main = tex2D(_MainTex, i.uv);
            #ifdef _ALPHATEST_ON
                clip(main.a - _Cutoff);
            #endif
                float4 c = main;
            #ifdef _SUB_ON
                float4 sub = tex2D(_SubTex, i.uvSub);
                #if defined(_SBM_ADDITIVE)
                    c = sub + main;
                #elif defined(_SBM_MULTIPLY)
                    c = sub * main;
                #elif defined(_SBM_OVERLAY)
                    c = min(main * min(sub * 2.0, 1.0) + (sub - 0.5), 1.0);
                #elif defined(_SBM_CUTOUT)
                    c = sub.a >= _SubCutoff ? sub : main;
                #else
                    c = lerp(main, sub, sub.a);
                #endif
            #endif
            #ifdef _SPEC_ON
                c = min(float4(c.rgb + i.spec, c.a + 1.0), 1.0);
            #endif
            #ifdef _REFLECT_ON
                float4 r = max(texCUBE(_Cubemap, i.refl) * _RefColor, 0.0) * _RefVal;
                c = min((1.0 - _RefVal) * c + r, 1.0);
            #endif
            #ifdef _VERTEX_ON
                c *= i.color;
            #endif
                float4 o = float4(c.rgb, main.a * c.a);
            #if defined(LIGHTMAP_ON) && defined(_LIGHTMAP_ON)
                o.rgb *= DecodeLightmap(UNITY_SAMPLE_TEX2D(unity_Lightmap, i.uvLightmap));
            #endif
            #ifdef _FOG_ON
                UNITY_APPLY_FOG(i.fogCoord, o);
            #endif
                return o;
            }
            ENDCG
        }
        Pass {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            Cull Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_shadowcaster
            #include "UnityCG.cginc"
            struct v2f { V2F_SHADOW_CASTER; };
            v2f vert(appdata_base v) { v2f o; TRANSFER_SHADOW_CASTER_NORMALOFFSET(o) return o; }
            float4 frag(v2f i) : SV_Target { SHADOW_CASTER_FRAGMENT(i) }
            ENDCG
        }
    }
    Fallback Off
}
