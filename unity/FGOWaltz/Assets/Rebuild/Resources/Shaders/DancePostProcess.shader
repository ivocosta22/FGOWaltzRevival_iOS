// Ports of the dance post-process shaders (shaders_src: Custom/PostProcessBlur, Custom/PostProcessDof)
// and Hidden/FastMobileBloom.
//   Pass 0/1  Blur: 9 taps along x / y, weights .05 .09 .12 .15 .18 .15 .12 .09 .05, step = texel × _Factor.
//   Pass 2    Dof (PostProcessDof pass 0): linear eye depth d;
//             n = (target − nearMin − d) / nearRange, f = (d − (target + farMin)) / farRange;
//             n ≤ 0 and f ≤ 0: the pixel stays sharp; else t = saturate(max(n, f)) and the result is
//             the normalised blend of the source and three blurred mips with cosine bells centred at
//             2t = 0, 0.667, 1.333, 2 (exactly as the GLSL).
//   Pass 3-6  FastMobileBloom 0-3: prefilter (5-tap down + _ThresholdParams.y, ≥ 0), down (centre + ¼ of
//             4 diagonals at ±_Spread, × ½), up (4 diagonals × ⅓ + 4 axis taps at 2·_Spread × ⅙),
//             combine (source + bloom × _BloomIntensity).
Shader "Rebuild/DancePostProcess"
{
    Properties
    {
        _MainTex ("Main Tex", 2D) = "white" {}
        _Factor ("Factor", Float) = 1
        _TargetLength ("TargetLength", Float) = 1
        _NearMinLength ("NearMinLength", Float) = 0.5
        _NearRangeLength ("NearRangeLength", Float) = 1
        _FarMinLength ("FarMinLength", Float) = 0.5
        _FarRangeLength ("FarRangeLength", Float) = 2
        _Spread ("Spread", Float) = 1
        _BloomIntensity ("BloomIntensity", Float) = 1
    }
    CGINCLUDE
    #include "UnityCG.cginc"
    sampler2D _MainTex; float4 _MainTex_TexelSize;
    sampler2D _MipmapTex0, _MipmapTex1, _MipmapTex2, _BloomTex;
    UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
    float _Factor, _TargetLength, _NearMinLength, _NearRangeLength, _FarMinLength, _FarRangeLength, _Spread, _BloomIntensity, _DofWeight, _DofScale;
    float4 _ThresholdParams;

    struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
    v2f vert(appdata_img v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.texcoord; return o; }

    half4 blur(float2 uv, float2 dir)
    {
        float2 s = dir * _MainTex_TexelSize.xy * _Factor;
        half4 c = tex2D(_MainTex, uv) * 0.18;
        c += (tex2D(_MainTex, uv + s) + tex2D(_MainTex, uv - s)) * 0.15;
        c += (tex2D(_MainTex, uv + 2 * s) + tex2D(_MainTex, uv - 2 * s)) * 0.12;
        c += (tex2D(_MainTex, uv + 3 * s) + tex2D(_MainTex, uv - 3 * s)) * 0.09;
        c += (tex2D(_MainTex, uv + 4 * s) + tex2D(_MainTex, uv - 4 * s)) * 0.05;
        return c;
    }
    half4 fragBlurH(v2f i) : SV_Target { return blur(i.uv, float2(1, 0)); }
    half4 fragBlurV(v2f i) : SV_Target { return blur(i.uv, float2(0, 1)); }

    half4 fragDof(v2f i) : SV_Target
    {
        half4 src = tex2D(_MainTex, i.uv);
        float d = LinearEyeDepth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture, i.uv));
        float n = (_TargetLength - _NearMinLength - d) / _NearRangeLength;
        float f = (d - (_TargetLength + _FarMinLength)) / _FarRangeLength;
        if (n <= 0 && f <= 0) return src;
        // _DofScale (DancePostProcess.DofScale) is tuned against Android at High: the blend stops
        // around the first blur levels instead of running into the 1/8-size mips
        float t = saturate(max(f, n)) * _DofScale * _DofWeight;
        const float PI = 3.14159203;
        float wSrc = (cos(max(-2 * t, -1) * PI) + 1) * 0.5;
        float3 a = -2 * t + float3(0.6666, 1.3333, 2.0);
        float w0 = (cos(max(a.x, -1) * PI) + 1) * 0.5;
        float2 b = min(a.yz, 1);
        float w1 = (cos(b.x * PI) + 1) * 0.5;
        float w2 = (cos(b.y * PI) + 1) * 0.5;
        half4 c = src * wSrc + tex2D(_MipmapTex0, i.uv) * w0 + tex2D(_MipmapTex1, i.uv) * w1 + tex2D(_MipmapTex2, i.uv) * w2;
        return c / (wSrc + w0 + w1 + w2);
    }

    // Hidden/FastMobileBloom (exact): _Spread in texels.
    half4 down(float2 uv)
    {
        float2 t = _MainTex_TexelSize.xy * _Spread;
        half4 c = tex2D(_MainTex, uv);
        c += (tex2D(_MainTex, uv + t) + tex2D(_MainTex, uv + float2(-t.x, t.y)) + tex2D(_MainTex, uv + float2(t.x, -t.y)) + tex2D(_MainTex, uv - t)) * 0.25;
        return c * 0.5;
    }
    half4 fragPrefilter(v2f i) : SV_Target { return max(down(i.uv) + _ThresholdParams.y, 0); }
    half4 fragDown(v2f i) : SV_Target { return down(i.uv); }
    half4 fragUp(v2f i) : SV_Target
    {
        float2 t = _MainTex_TexelSize.xy * _Spread, uv = i.uv;
        half4 c = (tex2D(_MainTex, uv + t) + tex2D(_MainTex, uv + float2(-t.x, t.y)) + tex2D(_MainTex, uv + float2(t.x, -t.y)) + tex2D(_MainTex, uv - t)) * 0.333333313;
        c += (tex2D(_MainTex, uv + float2(2 * t.x, 0)) + tex2D(_MainTex, uv - float2(2 * t.x, 0)) + tex2D(_MainTex, uv + float2(0, 2 * t.y)) + tex2D(_MainTex, uv - float2(0, 2 * t.y))) * 0.166666597;
        return c;
    }
    half4 fragCombine(v2f i) : SV_Target { return tex2D(_MainTex, i.uv) + tex2D(_BloomTex, i.uv) * _BloomIntensity; }
    ENDCG

    SubShader
    {
        ZTest Always ZWrite Off Cull Off
        Pass { CGPROGRAM
            #pragma vertex vert
            #pragma fragment fragBlurH
            ENDCG }
        Pass { CGPROGRAM
            #pragma vertex vert
            #pragma fragment fragBlurV
            ENDCG }
        Pass { CGPROGRAM
            #pragma vertex vert
            #pragma fragment fragDof
            ENDCG }
        Pass { CGPROGRAM
            #pragma vertex vert
            #pragma fragment fragPrefilter
            ENDCG }
        Pass { CGPROGRAM
            #pragma vertex vert
            #pragma fragment fragDown
            ENDCG }
        Pass { CGPROGRAM
            #pragma vertex vert
            #pragma fragment fragUp
            ENDCG }
        Pass { CGPROGRAM
            #pragma vertex vert
            #pragma fragment fragCombine
            ENDCG }
    }
}
