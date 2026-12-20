Shader "Hidden/FaceCue/VisemeIconTint"
{
	// GPU equivalent of VisemeIconBlender's CPU pixel bake. Blit a source icon
	// through this to tint it with a blend mode + post-adjust, no readback. The
	// blend math mirrors VisemeIconBlender.ApplyBlend / ApplyAdjust exactly, and
	// the gamma branches keep the result matching the CPU path in both color spaces
	// (the CPU operates on the stored sRGB bytes, so we recover and re-store gamma).
	Properties
	{
		_MainTex ("Texture", 2D) = "white" {}
	}
	SubShader
	{
		Cull Off ZWrite Off ZTest Always Blend Off

		Pass
		{
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
			struct v2f { float2 uv : TEXCOORD0; float4 vertex : SV_POSITION; };

			sampler2D _MainTex;
			float4 _MainTex_ST;
			float4 _Tint;       // raw gamma values, set via SetVector to skip color conversion
			int _Mode;          // matches VisemeIconBlender.BlendMode order
			float _Contrast;
			float _Brightness;

			v2f vert (appdata v)
			{
				v2f o;
				o.vertex = UnityObjectToClipPos(v.vertex);
				o.uv = TRANSFORM_TEX(v.uv, _MainTex);
				return o;
			}

			float3 ApplyBlend(float3 s, float3 t, int mode)
			{
				if (mode == 0) return s * t;                          // Multiply
				if (mode == 1) return min(s, t);                      // Darken
				if (mode == 2) return max(s, t);                      // Lighten
				if (mode == 3) return 1.0 - (1.0 - s) * (1.0 - t);    // Screen
				if (mode == 4)                                        // Overlay
				{
					float3 lo = 2.0 * s * t;
					float3 hi = 1.0 - 2.0 * (1.0 - s) * (1.0 - t);
					return lerp(lo, hi, step(0.5, s));
				}
				if (mode == 5) return t;                              // Replace
				float lum = dot(s, float3(0.2126, 0.7152, 0.0722));   // GrayscaleTint
				return lum * t;
			}

			fixed4 frag (v2f i) : SV_Target
			{
				fixed4 tex = tex2D(_MainTex, i.uv);

				// recover the stored gamma value the CPU path blends on
			#ifdef UNITY_COLORSPACE_GAMMA
				float3 src = tex.rgb;
			#else
				float3 src = LinearToGammaSpace(tex.rgb);
			#endif

				float3 blended = ApplyBlend(src, _Tint.rgb, _Mode);
				// post adjust around the 0.5 pivot, identity at contrast 1 / brightness 0
				blended = saturate((blended - 0.5) * _Contrast + 0.5 + _Brightness);

				fixed4 outc;
			#ifdef UNITY_COLORSPACE_GAMMA
				outc.rgb = blended;
			#else
				outc.rgb = GammaToLinearSpace(blended);
			#endif
				outc.a = tex.a; // source alpha preserved for the rounded-corner mask
				return outc;
			}
			ENDCG
		}
	}
	Fallback Off
}
