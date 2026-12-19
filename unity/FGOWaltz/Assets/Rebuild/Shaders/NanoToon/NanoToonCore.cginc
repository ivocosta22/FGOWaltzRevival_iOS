// Port of the game's "Toon/SH_NanoToon_F_*" shaders (built-in render pipeline, forward base).
// Reconstructed from the compiled GLSL ES 3.0 in shaders_src/Toon__SH_NanoToon_F_*.shader.txt.
// The maths follows the original line by line, quirks included, so the look matches.
//
// Feature keywords (shader_feature, set by the materials):
//   _NOSHADETEX_ON   shade colour = main texture * _ShadeColor (otherwise _ShadeTex * _ShadeColor)
//   _DOUBLESIDE_ON   both faces look the same; WITHOUT it back faces use _BackTex/_BackColor,
//                    a flipped normal for rim, and the *BackFaceScale factors
//   _MATCAP_ON _CUBE_ON _LOCALCUBE_ON _SPEC_ON _RIM_ON
// Define NANOTOON_FADE before including for the transparent variant (alpha = _MainTex.a).
#ifndef NANOTOON_CORE_INCLUDED
#define NANOTOON_CORE_INCLUDED

#include "UnityCG.cginc"
#include "Lighting.cginc"
#include "AutoLight.cginc"

sampler2D _MainTex; float4 _MainTex_ST;
sampler2D _NormalTex; float4 _NormalTex_ST;
sampler2D _ShadeTex;
sampler2D _BackTex;
sampler2D _ShadingGradeTexture;
sampler2D _MatcapMap;
samplerCUBE _Cubemap;
float4 _MainColor, _ShadeColor, _BackColor, _EmissionColor;
float _Shift, _Toony, _ShadingGradeRate;
float _MatCapType, _MatCapBackFaceScale, _CubeBackFaceScale;
float4 _SpecColorT; float _SpecPower, _SpecBackFaceScale;
float4 _RimColor; float _RimPower, _RimSlide, _RimBackFaceScale;
float _AmbientValue, _SAmbientValue;
float4 _HeadRotate; // euler angles (radians) set from script for the local cubemap
float _OutlineWidth, _OutlineThickness, _OutlineAbVal; float4 _OutlineColor;

// ---------------------------------------------------------------- main pass
struct NTAppData
{
    float4 vertex : POSITION;
    float3 normal : NORMAL;
    float4 tangent : TANGENT;
    float4 color : COLOR;
    float2 uv : TEXCOORD0;
};

struct NTV2F
{
    float4 pos : SV_POSITION;
    float3 objNormal : NORMAL;      // vs_NORMAL0
    float2 uv : TEXCOORD0;          // vs_TEXCOORD0
    float2 uvNormal : TEXCOORD3;    // vs_TEXCOORD3
    float3 viewDirW : TEXCOORD1;    // vs_TEXCOORD1 (normalized, towards the camera)
    float3 lightDirW : TEXCOORD2;   // vs_TEXCOORD2
    float3 normalW : TEXCOORD4;     // vs_TEXCOORD4
    float3 viewT : TEXCOORD6;       // vs_TEXCOORD6 (tangent space, not normalized)
    float3 lightT : TEXCOORD7;      // vs_TEXCOORD7
    float4 refl : TEXCOORD9;        // vs_TEXCOORD9
    UNITY_FOG_COORDS(5)
    UNITY_SHADOW_COORDS(8)          // vs_TEXCOORD5 in the original (the CharaLight's realtime shadow)
};

// The original's rotation of the normal by _HeadRotate (z, then y, then x), reusing
// already-rotated components exactly as the compiled code does. Identity for zero angles.
float3 NTHeadRotate(float3 n)
{
    float sz = sin(_HeadRotate.z), cz = cos(_HeadRotate.z);
    float x1 = n.x * cz - n.y * sz;
    float y1 = x1 * sz + n.y * cz;
    float sy = sin(_HeadRotate.y), cy = cos(_HeadRotate.y);
    float rx = x1 * cy + n.z * sy;
    float z1 = -rx * sy + n.z * cy;
    float sx = sin(_HeadRotate.x), cx = cos(_HeadRotate.x);
    float ry = y1 * cx - z1 * sx;
    float rz = ry * sx + z1 * cx;
    return float3(rx, ry, rz);
}

NTV2F NTVert(NTAppData v)
{
    NTV2F o;
    float4 wpos = mul(unity_ObjectToWorld, v.vertex);
    o.pos = mul(UNITY_MATRIX_VP, float4(wpos.xyz, 1));
    // Per-vertex depth bias (vertex alpha < 1 pulls the vertex towards the camera, e.g. the skirt
    // lining over the outer skirt's back panel). The original (GLES, clip z in -w..w) subtracts;
    // with reversed Z (Metal) towards the camera is +z and the 0..w range halves the step.
    float zBias = (1.0 - v.color.a) * _ProjectionParams.y * 0.009;
#if defined(UNITY_REVERSED_Z)
    o.pos.z += zBias * 0.5;
#else
    o.pos.z -= zBias;
#endif
    o.objNormal = v.normal;
    o.uv = v.uv * _MainTex_ST.xy + _MainTex_ST.zw;
    o.uvNormal = v.uv * _NormalTex_ST.xy + _NormalTex_ST.zw;
    float3 toCam = normalize(_WorldSpaceCameraPos - wpos.xyz);
    o.viewDirW = toCam;
    o.lightDirW = normalize(_WorldSpaceLightPos0.xyz);
    float3 nW = normalize(mul(v.normal, (float3x3)unity_WorldToObject));
    o.normalW = nW;
    float3 n = normalize(v.normal);
    float3 t = normalize(v.tangent.xyz);
    float3 b = cross(n, t) * v.tangent.w;
    float3 camO = mul(unity_WorldToObject, float4(_WorldSpaceCameraPos, 1)).xyz - v.vertex.xyz;
    o.viewT = float3(dot(v.tangent.xyz, camO), dot(b, camO), dot(v.normal, camO));
    float3 litO = mul(unity_WorldToObject, _WorldSpaceLightPos0).xyz;
    o.lightT = float3(dot(v.tangent.xyz, litO), dot(b, litO), dot(v.normal, litO));
#ifdef _LOCALCUBE_ON
    float3 rn = NTHeadRotate(nW);
#else
    float3 rn = nW;
#endif
    float3 rnn = normalize(rn);
    o.refl.w = dot(toCam, rn);
    float3 r = toCam - 2.0 * dot(toCam, rnn) * rnn;
    o.refl.xyz = float3(r.x, -r.y, r.z);
    UNITY_TRANSFER_FOG(o, o.pos);
    TRANSFER_SHADOW(o);
    return o;
}

#define NT_FRONT(vface) ((vface) > 0)

float4 NTFrag(NTV2F i, bool front)
{
    float3 sh = ShadeSH9(float4(i.normalW, 1));
    float3 lit = _LightColor0.rgb * 0.75 + sh;
    float3 ambLit = _AmbientValue * (lit - 1.0) + 1.0;
    float3 ambShade = _SAmbientValue * (sh - 1.0) + 1.0;

    float4 texMain = tex2D(_MainTex, i.uv);
#ifdef _DOUBLESIDE_ON
    float3 col = _MainColor.rgb;
    float3 tex = texMain.rgb;
    float3 nRim = i.normalW;
    float specBack = 1, rimBack = 1;
#else
    float3 col = front ? _MainColor.rgb : _BackColor.rgb;
    float3 tex = front ? texMain.rgb : tex2D(_BackTex, i.uv).rgb;
    float3 nRim = front ? i.normalW : -i.normalW;
    float specBack = front ? 1.0 : _SpecBackFaceScale;
    float rimBack = front ? 1.0 : _RimBackFaceScale;
#endif
#ifdef _NOSHADETEX_ON
    float3 shadeTex = tex * _ShadeColor.rgb;
#else
    float3 shadeTex = tex2D(_ShadeTex, i.uv).rgb * _ShadeColor.rgb;
#endif
    float3 shadeC = ambShade * col * shadeTex * col;
    float3 litC = tex * col * ambLit * col;

    // toon ramp from the (raw, not unpacked) normal map in tangent space
    float3 nT = normalize(tex2D(_NormalTex, i.uvNormal).rgb * 2.0 - 1.0);
    float ndl = saturate(dot(nT, i.lightT) * 0.5 + 0.5);
    // SHADOWS_SCREEN: the half-Lambert term times the shadow attenuation, front faces only
    ndl *= front ? SHADOW_ATTENUATION(i) : 1.0;
    float s = saturate((ndl - (_Shift + 0.5)) / (1.0 - _Toony));
    s = s * s * (3.0 - 2.0 * s);
    float4 g = tex2D(_ShadingGradeTexture, i.uv); // r, g: shading grade; b, a: effect masks
    float shade = min(s * (1.0 - _ShadingGradeRate * (1.0 - g.r)) + (1.0 - g.g), 1.0);
    float3 c = lerp(shadeC, litC, shade);
    float k = shade * 0.4 + 0.6;
    float4 res = float4(c, 1);

#ifdef _MATCAP_ON
    float3 vx = mul(unity_WorldToObject, float4(UNITY_MATRIX_I_V._m00_m10_m20, 0)).xyz;
    float3 vy = mul(unity_WorldToObject, float4(UNITY_MATRIX_I_V._m01_m11_m21, 0)).xyz;
    float3 vz = mul(unity_WorldToObject, float4(UNITY_MATRIX_I_V._m02_m12_m22, 0)).xyz;
    float3 vn = float3(dot(vx, i.objNormal), dot(vy, i.objNormal), dot(vz, i.objNormal));
    float2 muv = normalize(vn).xy * 0.5 + 0.5;
    float3 mc = tex2D(_MatcapMap, muv).rgb;
    float3 addMul = c * (saturate(mc * 2.0) * g.r) + saturate(mc - 0.5) * 2.0 * g.r * g.b;
    float3 mul_ = c * (1.0 - (1.0 - mc) * g.r);
    float3 add_ = g.b * mc * g.r + c;
    res.rgb = _MatCapType == 0 ? add_ : (_MatCapType == 1 ? mul_ : (_MatCapType == 2 ? addMul : c));
#endif
#ifdef _CUBE_ON
    res += texCUBE(_Cubemap, i.refl.xyz) * g.a * g.r * k;
#endif
    float3 lc = min(_LightColor0.rgb * 0.75, 1.0);
#ifdef _SPEC_ON
    float3 h = normalize(i.viewT * 2.0 + i.lightT);
    float sp = min(exp2(log2(max(dot(nT, h), 0.0)) * _SpecPower), 1.0);
    float3 spec = sp * _SpecColorT.rgb * k * lc;
    res += float4(spec * g.b, g.b) * g.r * specBack;
#endif
#ifdef _RIM_ON
    float3 rv = normalize(i.viewDirW * 2.0 + i.lightDirW * float3(-0.5, -0.5, 1.0));
    float rimF = exp2(log2(max(1.0 - dot(nRim, rv) + _RimSlide, 0.0)) * _RimPower);
    float3 rim = min(rimF * _RimColor.rgb, 0.5) * k * lc;
    res += float4(rim * g.r, g.r) * g.b * rimBack;
#endif
#ifdef NANOTOON_FADE
    res.a = max(texMain.a, 0.001);
#endif
    res = min(max(res, 0.001), 1.0) + _EmissionColor;
    UNITY_APPLY_FOG(i.fogCoord, res);
    return res;
}

// ---------------------------------------------------------------- outline pass
struct NTOutlineV2F
{
    float4 pos : SV_POSITION;
    float4 color : COLOR;
    UNITY_FOG_COORDS(0)
};

NTOutlineV2F NTOutlineVert(NTAppData v)
{
    NTOutlineV2F o;
    float3 nW = normalize(mul(v.normal, (float3x3)unity_WorldToObject));
    float w = _OutlineWidth * 0.01 * length(nW) * (v.color.g * _OutlineThickness + v.color.r);
    float4 p = mul(UNITY_MATRIX_VP, mul(unity_ObjectToWorld, float4(v.vertex.xyz + v.normal * w, 1)));
    // The original (GLES, clip z in -w..w) pushes the outline 0.002 away from the camera. With
    // reversed Z (Metal) away is -z, and the 0..w clip range halves the step.
#if defined(UNITY_REVERSED_Z)
    p.z -= v.color.b * 0.001;
#else
    p.z += v.color.b * 0.002;
#endif
    o.pos = p;
    float4 t = tex2Dlod(_MainTex, float4(v.uv, 0, 0));
    float3 sh = ShadeSH9(float4(nW, 1));
    o.color = max(float4(_OutlineAbVal * sh + t.rgb * _OutlineColor.rgb, _OutlineColor.a * t.a + 1.0), 0.001);
    UNITY_TRANSFER_FOG(o, o.pos);
    return o;
}

float4 NTOutlineFrag(NTOutlineV2F i) : SV_Target
{
    float4 c = i.color;
    UNITY_APPLY_FOG(i.fogCoord, c);
    return c;
}

#endif
