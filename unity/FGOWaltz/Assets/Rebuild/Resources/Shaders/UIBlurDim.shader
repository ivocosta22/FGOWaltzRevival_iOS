// The tutorial mask's dim panels: the screen behind them, slightly blurred (as the original's
// TutorialScreenMask shows it on Android), then darkened by the panel colour (rgb, alpha = amount).
// One GrabPass per frame, shared by every panel ("_UIBlurGrab").
Shader "Rebuild/UIBlurDim"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        _Radius ("Blur radius (fraction of screen height)", Float) = 0.0035
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "CanUseSpriteAtlas"="True" }
        Cull Off ZWrite Off ZTest Always Lighting Off

        GrabPass { "_UIBlurGrab" }

        Pass
        {
            Blend Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _UIBlurGrab;
            float4 _UIBlurGrab_TexelSize;
            float _Radius;

            struct appdata { float4 vertex : POSITION; float4 color : COLOR; };
            struct v2f { float4 pos : SV_POSITION; float4 grab : TEXCOORD0; fixed4 color : COLOR; };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.grab = ComputeGrabScreenPos(o.pos);
                o.color = v.color;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 uv = i.grab.xy / i.grab.w;
                // radius in uv: a fraction of the screen height, square in pixels
                float2 r = float2(_Radius * _UIBlurGrab_TexelSize.w * _UIBlurGrab_TexelSize.x, _Radius);
                // centre + two rings (6 at r/2, 12 at r), weighted toward the centre
                float3 c = tex2D(_UIBlurGrab, uv).rgb * 0.16;
                const float TAU = 6.2831853;
                [unroll] for (int k = 0; k < 6; k++)
                {
                    float a = TAU * k / 6.0;
                    c += tex2D(_UIBlurGrab, uv + float2(cos(a), sin(a)) * r * 0.5).rgb * 0.08;
                }
                [unroll] for (int k2 = 0; k2 < 12; k2++)
                {
                    float a = TAU * (k2 + 0.5) / 12.0;
                    c += tex2D(_UIBlurGrab, uv + float2(cos(a), sin(a)) * r).rgb * 0.03;
                }
                return fixed4(lerp(c, i.color.rgb, i.color.a), 1);
            }
            ENDCG
        }
    }
}
