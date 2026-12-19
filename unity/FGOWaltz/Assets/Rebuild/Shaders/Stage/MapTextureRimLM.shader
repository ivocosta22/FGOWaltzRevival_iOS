// Port of "Dress/Map/Texture_RIM_LM": textured geometry with optional rim lighting, custom
// lightmap, emission and vertex colour multiply. Reconstructed from the compiled GLSL.
// Rim: pow(1 - NdotV, 1.336) * RimScale * RimColor * RimPower, additive.
Shader "Dress/Map/Texture_RIM_LM" {
    Properties {
        _MainTexture ("Main Texture", 2D) = "white" {}
        [Toggle(_USELIGHTMAP_ON)] _UseLightMap ("Use LightMap", Float) = 1
        _TextureSample1 ("lightmap", 2D) = "white" {}
        [Toggle(_USERIMCOLOR_ON)] _UseRimColor ("Use RimColor", Float) = 1
        _RimColor ("Rim Color", Color) = (1,0,0,0)
        _RimScale ("Rim Scale", Range(0, 1)) = 1
        _RimPower ("Rim Power", Range(0, 2)) = 1
        [Toggle(_USEEMISSION_ON)] _UseEmission ("Use Emission", Float) = 0
        _EmissionColor ("EmissionColor", Color) = (1,1,1,1)
        [Toggle(_USEMULTIPLYVC_ON)] _UseMultiplyVC ("Use MultiplyVC", Float) = 0
        _texcoord ("", 2D) = "white" {}
        _texcoord2 ("", 2D) = "white" {}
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
            #pragma multi_compile_fog
            #pragma shader_feature_local _USELIGHTMAP_ON
            #pragma shader_feature_local _USERIMCOLOR_ON
            #pragma shader_feature_local _USEEMISSION_ON
            #pragma shader_feature_local _USEMULTIPLYVC_ON
            #include "UnityCG.cginc"

            sampler2D _MainTexture; float4 _MainTexture_ST;
            sampler2D _TextureSample1;
            float4 _texcoord_ST, _texcoord2_ST;
            float4 _RimColor; float _RimScale, _RimPower;
            float4 _EmissionColor;

            struct appdata {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
                float2 uv2 : TEXCOORD1;
            };
            struct v2f {
                float4 pos : SV_POSITION;
                float4 uv : TEXCOORD0;   // xy = main, zw = lightmap
                float3 wNormal : TEXCOORD1;
                float3 wPos : TEXCOORD2;
                float4 color : COLOR;
                UNITY_FOG_COORDS(3)
            };

            v2f vert(appdata v)
            {
                v2f o;
                float3 wp = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.pos = UnityWorldToClipPos(wp);
                o.uv.xy = v.uv * _texcoord_ST.xy + _texcoord_ST.zw;
                o.uv.zw = v.uv2 * _texcoord2_ST.xy + _texcoord2_ST.zw;
                o.wNormal = normalize(mul(v.normal, (float3x3)unity_WorldToObject));
                o.wPos = wp;
                o.color = v.color;
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            float4 frag(v2f i) : SV_Target
            {
                float2 mainUV = i.uv.xy * _MainTexture_ST.xy + _MainTexture_ST.zw;
                float3 col = tex2D(_MainTexture, mainUV).rgb;
            #ifdef _USELIGHTMAP_ON
                float3 lm = tex2D(_TextureSample1, i.uv.zw).rgb * unity_Lightmap_HDR.x;
                col *= lm;
            #endif
            #ifdef _USERIMCOLOR_ON
                float3 viewDir = normalize(_WorldSpaceCameraPos - i.wPos);
                float ndv = dot(i.wNormal, viewDir);
                float rim = saturate(pow(1.0 - ndv, 1.336) * _RimScale);
                col += rim * _RimColor.rgb * _RimPower;
            #endif
            #ifdef _USEEMISSION_ON
                col *= _EmissionColor.rgb;
            #endif
            #ifdef _USEMULTIPLYVC_ON
                col *= i.color.rgb;
            #endif
                float4 o = float4(col, 1);
                UNITY_APPLY_FOG(i.fogCoord, o);
                return o;
            }
            ENDCG
        }
    }
    Fallback Off
}
