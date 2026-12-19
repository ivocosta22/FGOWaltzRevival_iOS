// Port of Dress/Effect/ParticleShader_Plus_* (reconstructed from the compiled GLSL in shaders_src).
// RGB samples UV0 scrolled by _RGB*Speed; alpha samples UV1 scrolled by _Alpha*Speed.
#include "UnityCG.cginc"

sampler2D _MainTex; float4 _MainTex_ST;
float4 _Color, _HDR;
float _RGBUSpeed, _RGBVSpeed, _AlphaUSpeed, _AlphaVSpeed, _Tex_AlphaPower, _CutOutPower;

struct appdata { float4 vertex : POSITION; float2 uv0 : TEXCOORD0; float2 uv1 : TEXCOORD1; fixed4 color : COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
struct v2f { float4 pos : SV_POSITION; float2 uv0 : TEXCOORD0; float2 uv1 : TEXCOORD1; fixed4 color : COLOR; };

v2f PPVert(appdata v)
{
    v2f o; UNITY_SETUP_INSTANCE_ID(v);
    o.pos = UnityObjectToClipPos(v.vertex);
    o.uv0 = v.uv0; o.uv1 = v.uv1; o.color = v.color;
    return o;
}

// rgb, a (alpha = saturate(tex.a * power) * _Color.a * vertex alpha)
void PPSample(v2f i, out float3 rgb, out float a)
{
    float4 t = _Time.y * float4(_RGBUSpeed, _RGBVSpeed, _AlphaUSpeed, _AlphaVSpeed);
    float2 uva = (i.uv1 + t.zw) * _MainTex_ST.xy + _MainTex_ST.zw;
    a = saturate(tex2D(_MainTex, uva).a * _Tex_AlphaPower) * _Color.a * i.color.a;
    float2 uvc = (i.uv0 + t.xy) * _MainTex_ST.xy + _MainTex_ST.zw;
    rgb = tex2D(_MainTex, uvc).rgb * _Color.rgb * i.color.rgb + _HDR.rgb;
}
