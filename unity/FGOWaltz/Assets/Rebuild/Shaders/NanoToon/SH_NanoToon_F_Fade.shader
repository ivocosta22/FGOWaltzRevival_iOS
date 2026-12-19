// Port of the original "Toon/SH_NanoToon_F_Fade" (see NanoToonCore.cginc). Pass order and render states match the original.
Shader "Toon/SH_NanoToon_F_Fade" {
    Properties {
        [KeywordEnum(Opaque,Cutout)] _RendType ("Rendering Type", Float) = 0
        _SrcBlend ("Blend Src", Float) = 1
        _DstBlend ("Blend Dst", Float) = 0
        _ZWrite ("ZWrite", Float) = 1
        _CullMode ("CullMode", Float) = 2
        _Cutoff ("Alpha Cutoff", Range(0, 1)) = 0.5
        _MainTex ("MainTexture", 2D) = "white" {}
        _MainColor ("MainColor", Color) = (1,1,1,1)
        [Toggle] _NOSHADETEX ("ShadeTexture OFF", Float) = 0
        _ShadeTex ("ShadeTexture", 2D) = "white" {}
        _ShadeColor ("ShadeColor", Color) = (1,1,1,1)
        _EmissionColor ("Emission Color", Color) = (0,0,0,1)
        _NormalTex ("NormalTexture", 2D) = "bump" {}
        _NormalScale ("Normal Scale", Range(0, 1)) = 1
        [Toggle] _DOUBLESIDE ("DoubleSide ON", Float) = 0
        _BackTex ("BackTexture", 2D) = "white" {}
        _BackColor ("BackColor", Color) = (1,1,1,1)
        _ShadingGradeTexture ("Shading Grade Texture(R:ForceShadow,G:NoShadow,B:NoMatCap)", 2D) = "white" {}
        _ShadingGradeRate ("Shading Grade", Range(0, 1)) = 1
        _Shift ("Shading Shift", Range(-1, 1)) = 0
        _Toony ("Shading Toony", Range(0, 1)) = 0.5
        [Toggle] _OUTLINE ("Outline ON", Float) = 0
        _OutlineWidth ("OutlineWidth", Range(0, 1)) = 0.5
        _OutlineThickness ("OutlineThickness", Range(0, 5)) = 0
        _OutlineColor ("OutlineColor", Color) = (0,0,0,1)
        _OutlineAbVal ("OutlineAmbientValue", Range(0, 3)) = 0
        [Toggle] _MATCAP ("Matcap ON", Float) = 0
        _MatcapMap ("MatCap Texture", 2D) = "black" {}
        [KeywordEnum(Add,Multiply,AddMultiply)] _MatCapType ("MatCap Type", Float) = 0
        _MatCapBackFaceScale ("BackFace Scale", Range(0, 1)) = 1
        [Toggle] _CUBE ("Cubemap ON", Float) = 0
        _Cubemap ("CubeMap Texture", Cube) = "black" {}
        _CubeBackFaceScale ("BackFace Scale", Range(0, 1)) = 1
        [Toggle] _LOCALCUBE ("LocalRotate ON", Float) = 0
        [Toggle] _SPEC ("Specular ON", Float) = 0
        _SpecColorT ("SpecularColor", Color) = (1,1,1,1)
        _SpecPower ("SpecularPower", Range(1, 500)) = 5
        _SpecBackFaceScale ("BackFace Scale", Range(0, 1)) = 1
        [Toggle] _RIM ("Rim ON", Float) = 0
        _RimColor ("RimColor", Color) = (1,1,1,1)
        _RimPower ("RimPower", Range(1, 50)) = 5
        _RimSlide ("RimSlide", Range(0, 0.5)) = 0
        _RimBackFaceScale ("BackFace Scale", Range(0, 1)) = 1
        _AmbientValue ("AmbientValue", Range(0, 1)) = 1
        _SAmbientValue ("ShadowAmbientValue", Range(0, 1)) = 1
        _Stencil ("Stencil ID", Float) = 16
        [KeywordEnum(Always,Greater,GEqual,Less,LEqual,Equal,NotEqual,Never)] _CompType ("Comp Type", Float) = 0
        [KeywordEnum(Replace,Keep,Zero)] _PassType ("Pass Type", Float) = 0
        [KeywordEnum(Replace,Keep,Zero)] _ZFailType ("ZFail Type", Float) = 0
    }
    SubShader {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        LOD 100
        Pass {
            Name "DEPTH"
            Tags { "LightMode"="ForwardBase" }
            ColorMask 0
            Cull Back
            ZWrite On
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float4 vert(float4 v : POSITION) : SV_POSITION { return UnityObjectToClipPos(v); }
            float4 frag() : SV_Target { return 0; }
            ENDCG
        }
        Pass {
            Name "MAIN"
            Tags { "LightMode"="ForwardBase" }
            Cull [_CullMode]
            ZWrite On
            Blend SrcAlpha OneMinusSrcAlpha
            Stencil { Ref [_Stencil] Comp [_CompType] Pass [_PassType] ZFail [_ZFailType] }
            CGPROGRAM
            #pragma vertex NTVert
            #pragma multi_compile_fwdbase nolightmap nodirlightmap nodynlightmap novertexlight
            #pragma fragment frag
            #pragma target 3.0
            #pragma shader_feature_local _NOSHADETEX_ON
            #pragma shader_feature_local _DOUBLESIDE_ON
            #pragma shader_feature_local _MATCAP_ON
            #pragma shader_feature_local _CUBE_ON
            #pragma shader_feature_local _LOCALCUBE_ON
            #pragma shader_feature_local _SPEC_ON
            #pragma shader_feature_local _RIM_ON
            #pragma multi_compile_fog
            #define NANOTOON_FADE
            #include "NanoToonCore.cginc"
            float4 frag(NTV2F i, fixed facing : VFACE) : SV_Target { return NTFrag(i, NT_FRONT(facing)); }
            ENDCG
        }
        Pass {
            Name "OUTLINE"
            Tags { "LightMode"="ForwardBase" }
            Cull Front
            Stencil { Ref [_Stencil] Comp NotEqual }
            CGPROGRAM
            #pragma vertex NTOutlineVert
            #pragma fragment NTOutlineFrag
            #pragma target 3.0
            #pragma multi_compile_fog
            #include "NanoToonCore.cginc"
            ENDCG
        }
        Pass {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            Cull Off
            Offset 1, 1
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
