// Based on CC/iC Unity Tools 1.6.3 RL_Amplify_SkinShader_Variants_3D.shader; only back-face culling changed.
// Made with Amplify Shader Editor v1.9.6
// Available at the Unity Asset Store - http://u3d.as/y3X 
Shader "CC5/Double Sided Skin Variants"
{
	Properties
	{
		_DiffuseMap("Diffuse Map", 2D) = "white" {}
		_DiffuseColor("Diffuse Color", Color) = (1,1,1,0)
		_MaskMap("Mask Map", 2D) = "gray" {}
		_AOStrength("AO Strength", Range( 0 , 1)) = 0
		_SmoothnessPower("SmoothnessPower", Range( 0.1 , 2)) = 0.1
		_SmoothnessMin("SmoothnessMin", Range( 0 , 1)) = 0
		_SmoothnessMax("SmoothnessMax", Range( 0 , 1)) = 0
		[Normal]_NormalMap("Normal Map", 2D) = "bump" {}
		_NormalStrength("Normal Strength", Range( 0 , 2)) = 1
		[Normal]_MicroNormalMap("Micro Normal Map", 2D) = "bump" {}
		_MicroNormalStrength("Micro Normal Strength", Range( 0 , 1)) = 0.5
		_MicroNormalTiling("Micro Normal Tiling", Range( 0 , 50)) = 25
		_SSSMap("Subsurface Map", 2D) = "white" {}
		_SubsurfaceScale("Subsurface Scale", Range( 0 , 1)) = 1
		_SubsurfaceFalloff("Subsurface Falloff", Color) = (1,0.3686275,0.2980392,0)
		_SubsurfaceNormalSoften("Subsurface Normal Soften", Range( 0 , 1)) = 0.65
		[Header(Translucency)]
		_Translucency("Strength", Range( 0 , 50)) = 1
		_TransNormalDistortion("Normal Distortion", Range( 0 , 1)) = 0.1
		_TransScattering("Scaterring Falloff", Range( 1 , 50)) = 2
		_TransDirect("Direct", Range( 0 , 1)) = 1
		_TransAmbient("Ambient", Range( 0 , 1)) = 0.2
		_TransShadow("Shadow", Range( 0 , 1)) = 0.9
		_ThicknessMap("Transmission Map", 2D) = "black" {}
		_ThicknessScale("Transmission", Range( 0 , 2)) = 1
		_EmissionMap("Emission Map", 2D) = "white" {}
		[HDR]_EmissiveColor("Emissive Color", Color) = (0,0,0,0)
		_RGBAMask("RGBAMask", 2D) = "black" {}
		_MicroSmoothnessMod("Micro Smoothness Mod", Range( -1.5 , 1.5)) = 0
		_RSmoothnessMod("Nose/R Smoothness Mod", Range( -1.5 , 1.5)) = 0
		_GSmoothnessMod("Mouth/G Smoothness Mod", Range( -1.5 , 1.5)) = 0
		_BSmoothnessMod("Upper Lid/B Smoothness Mod", Range( -1.5 , 1.5)) = 0
		_ASmoothnessMod("Inner Lid/A Smoothness Mod", Range( -1.5 , 1.5)) = 0
		_UnmaskedSmoothnessMod("Unmasked Smoothness Mod", Range( -1.5 , 1.5)) = 0
		_RScatterScale("Nose/R Scatter Scale", Range( 0 , 2)) = 1
		_GScatterScale("Mouth/G Scatter Scale", Range( 0 , 2)) = 1
		_BScatterScale("Upper Lid/B Scatter Scale", Range( 0 , 2)) = 1
		_AScatterScale("Inner Lid/A Scatter Scale", Range( 0 , 2)) = 1
		_UnmaskedScatterScale("Unmasked Scatter Scale", Range( 0 , 2)) = 1
		[Toggle(BOOLEAN_IS_HEAD_ON)] BOOLEAN_IS_HEAD("Is Head", Float) = 1
		_ColorBlendMap("Color Blend Map (Head)", 2D) = "gray" {}
		_ColorBlendStrength("Color Blend Strength", Range( 0 , 1)) = 0
		[Normal]_NormalBlendMap("Normal Blend Map (Head)", 2D) = "bump" {}
		_NormalBlendStrength("Normal Blend Strength (Head)", Range( 0 , 2)) = 0
		_MNAOMap("Cavity AO Map", 2D) = "white" {}
		_MouthCavityAO("Mouth Cavity AO", Range( 0 , 5)) = 2.5
		_NostrilCavityAO("Nostril Cavity AO", Range( 0 , 5)) = 2.5
		_LipsCavityAO("Lips Cavity AO", Range( 0 , 5)) = 2.5
		_CFULCMask("CFULCMask", 2D) = "black" {}
		_CheekSmoothnessMod("Cheek Smoothness Mod", Range( -1.5 , 1.5)) = 0
		_ForeheadSmoothnessMod("Forehead Smoothness Mod", Range( -1.5 , 1.5)) = 0
		_UpperLipSmoothnessMod("Upper Lip Smoothness Mod", Range( -1.5 , 1.5)) = 0
		_ChinSmoothnessMod("Chin Smoothness Mod", Range( -1.5 , 1.5)) = 0
		_CheekScatterScale("Cheek Scatter Scale", Range( 0 , 2)) = 1
		_ForeheadScatterScale("Forehead Scatter Scale", Range( 0 , 2)) = 1
		_UpperLipScatterScale("Upper Lip Scatter Scale", Range( 0 , 2)) = 1
		_ChinScatterScale("Chin Scatter Scale", Range( 0 , 2)) = 1
		_EarNeckMask("EarNeckMask", 2D) = "black" {}
		_EarSmoothnessMod("Ear Smoothness Mod", Range( -1.5 , 1.5)) = 0
		_NeckSmoothnessMod("Neck Smoothness Mod", Range( -1.5 , 1.5)) = 0
		_EarScatterScale("Ear Scatter Scale", Range( 0 , 2)) = 1
		_NeckScatterScale("Neck Scatter Scale", Range( 0 , 2)) = 1
		[Toggle(BOOLEAN_USE_WRINKLE_ON)] BOOLEAN_USE_WRINKLE("Use Wrinkle", Float) = 0
		_WrinkleMaskSet1A("Wrinkle Mask Set 1A", 2D) = "black" {}
		_WrinkleMaskSet1B("Wrinkle Mask Set 1B", 2D) = "black" {}
		_WrinkleMaskSet2("Wrinkle Mask Set 2", 2D) = "black" {}
		_WrinkleMaskSet3("Wrinkle Mask Set 3", 2D) = "black" {}
		_WrinkleMaskSet123("Wrinkle Mask Set 123", 2D) = "black" {}
		_WrinkleDiffuseBlend1("Wrinkle Diffuse Blend 1", 2D) = "white" {}
		_WrinkleDiffuseBlend2("Wrinkle Diffuse Blend 2", 2D) = "white" {}
		_WrinkleDiffuseBlend3("Wrinkle Diffuse Blend 3", 2D) = "white" {}
		_WrinkleRoughnessBlend1("Wrinkle Roughness Blend 1", 2D) = "gray" {}
		_WrinkleRoughnessBlend2("Wrinkle Roughness Blend 2", 2D) = "gray" {}
		_WrinkleRoughnessBlend3("Wrinkle Roughness Blend 3", 2D) = "gray" {}
		[Normal]_WrinkleNormalBlend1("Wrinkle Normal Blend 1", 2D) = "bump" {}
		[Normal]_WrinkleNormalBlend2("Wrinkle Normal Blend 2", 2D) = "bump" {}
		[Normal]_WrinkleNormalBlend3("Wrinkle Normal Blend 3", 2D) = "bump" {}
		_WrinkleFlowMap1("Wrinkle Flow Map 1", 2D) = "white" {}
		_WrinkleFlowMap2("Wrinkle Flow Map 2", 2D) = "white" {}
		_WrinkleFlowMap3("Wrinkle Flow Map 3", 2D) = "white" {}
		_WrinkleValueSet1AL("Wrinkle Value Set 1A Left", Vector) = (0,0,0,0)
		_WrinkleValueSet1BL("Wrinkle Value Set 1B Left", Vector) = (0,0,0,0)
		_WrinkleValueSet2L("Wrinkle Value Set 2 Left", Vector) = (0,0,0,0)
		_WrinkleValueSet3L("Wrinkle Value Set 3 Left", Vector) = (0,0,0,0)
		_WrinkleValueSet12CL("Wrinkle Value Set 12C Left", Vector) = (0,0,0,0)
		_WrinkleValueSet1AR("Wrinkle Value Set 1A Right", Vector) = (0,0,0,0)
		_WrinkleValueSet1BR("Wrinkle Value Set 1B Right", Vector) = (0,0,0,0)
		_WrinkleValueSet2R("Wrinkle Value Set 2 Right", Vector) = (0,0,0,0)
		_WrinkleValueSet3R("Wrinkle Value Set 3 Right", Vector) = (0,0,0,0)
		_WrinkleValueSet12CR("Wrinkle Value Set 12C Right", Vector) = (0,0,0,0)
		_WrinkleValueSet3DB("Wrinkle Value Set 3D Both", Vector) = (0,0,0,0)
		_WrinkleValueSetBCCB("Wrinkle Value Set BCC Both", Vector) = (0,0,0,0)
		[HideInInspector] _texcoord( "", 2D ) = "white" {}
		[HideInInspector] __dirty( "", Int ) = 1
	}

	SubShader
	{
		Tags{ "RenderType" = "Opaque"  "Queue" = "Geometry+0" "IsEmissive" = "true"  }
		Cull Off
		CGPROGRAM
		#include "UnityStandardUtils.cginc"
		#include "UnityPBSLighting.cginc"
		#pragma target 3.0
		#pragma shader_feature_local BOOLEAN_IS_HEAD_ON
		#pragma multi_compile_local __ BOOLEAN_USE_WRINKLE_ON
		#define ASE_USING_SAMPLING_MACROS 1
		#if defined(SHADER_API_D3D11) || defined(SHADER_API_XBOXONE) || defined(UNITY_COMPILER_HLSLCC) || defined(SHADER_API_PSSL) || (defined(SHADER_TARGET_SURFACE_ANALYSIS) && !defined(SHADER_TARGET_SURFACE_ANALYSIS_MOJOSHADER))//ASE Sampler Macros
		#define SAMPLE_TEXTURE2D(tex,samplerTex,coord) tex.Sample(samplerTex,coord)
		#define SAMPLE_TEXTURE2D_LOD(tex,samplerTex,coord,lod) tex.SampleLevel(samplerTex,coord, lod)
		#define SAMPLE_TEXTURE2D_BIAS(tex,samplerTex,coord,bias) tex.SampleBias(samplerTex,coord,bias)
		#define SAMPLE_TEXTURE2D_GRAD(tex,samplerTex,coord,ddx,ddy) tex.SampleGrad(samplerTex,coord,ddx,ddy)
		#else//ASE Sampling Macros
		#define SAMPLE_TEXTURE2D(tex,samplerTex,coord) tex2D(tex,coord)
		#define SAMPLE_TEXTURE2D_LOD(tex,samplerTex,coord,lod) tex2Dlod(tex,float4(coord,0,lod))
		#define SAMPLE_TEXTURE2D_BIAS(tex,samplerTex,coord,bias) tex2Dbias(tex,float4(coord,0,bias))
		#define SAMPLE_TEXTURE2D_GRAD(tex,samplerTex,coord,ddx,ddy) tex2Dgrad(tex,coord,ddx,ddy)
		#endif//ASE Sampling Macros

		#pragma surface surf StandardCustom keepalpha addshadow fullforwardshadows exclude_path:deferred 
		struct Input
		{
			float2 uv_texcoord;
		};

		struct SurfaceOutputStandardCustom
		{
			half3 Albedo;
			half3 Normal;
			half3 Emission;
			half Metallic;
			half Smoothness;
			half Occlusion;
			half Alpha;
			half3 Transmission;
			half3 Translucency;
		};

		UNITY_DECLARE_TEX2D_NOSAMPLER(_NormalMap);
		uniform half4 _NormalMap_ST;
		SamplerState sampler_NormalMap;
		uniform half _NormalStrength;
		UNITY_DECLARE_TEX2D_NOSAMPLER(_WrinkleNormalBlend1);
		uniform half4 _WrinkleNormalBlend1_ST;
		SamplerState sampler_Linear_Repeat;
		UNITY_DECLARE_TEX2D_NOSAMPLER(_WrinkleFlowMap1);
		uniform half4 _WrinkleFlowMap1_ST;
		uniform half4 _WrinkleValueSet12CL;
		UNITY_DECLARE_TEX2D_NOSAMPLER(_WrinkleMaskSet123);
		uniform half4 _WrinkleMaskSet123_ST;
		uniform half4 _WrinkleValueSet1AL;
		UNITY_DECLARE_TEX2D_NOSAMPLER(_WrinkleMaskSet1A);
		uniform half4 _WrinkleMaskSet1A_ST;
		uniform half4 _WrinkleValueSet1BL;
		UNITY_DECLARE_TEX2D_NOSAMPLER(_WrinkleMaskSet1B);
		uniform half4 _WrinkleMaskSet1B_ST;
		uniform half4 _WrinkleValueSet1AR;
		uniform half4 _WrinkleValueSet1BR;
		uniform half4 _WrinkleValueSet12CR;
		UNITY_DECLARE_TEX2D_NOSAMPLER(_WrinkleNormalBlend2);
		uniform half4 _WrinkleNormalBlend2_ST;
		UNITY_DECLARE_TEX2D_NOSAMPLER(_WrinkleFlowMap2);
		uniform half4 _WrinkleFlowMap2_ST;
		uniform half4 _WrinkleValueSet2L;
		UNITY_DECLARE_TEX2D_NOSAMPLER(_WrinkleMaskSet2);
		uniform half4 _WrinkleMaskSet2_ST;
		uniform half4 _WrinkleValueSet2R;
		UNITY_DECLARE_TEX2D_NOSAMPLER(_WrinkleNormalBlend3);
		uniform half4 _WrinkleNormalBlend3_ST;
		UNITY_DECLARE_TEX2D_NOSAMPLER(_WrinkleFlowMap3);
		uniform half4 _WrinkleFlowMap3_ST;
		uniform half4 _WrinkleValueSetBCCB;
		uniform half4 _WrinkleValueSet3DB;
		uniform half4 _WrinkleValueSet3L;
		UNITY_DECLARE_TEX2D_NOSAMPLER(_WrinkleMaskSet3);
		uniform half4 _WrinkleMaskSet3_ST;
		uniform half4 _WrinkleValueSet3R;
		UNITY_DECLARE_TEX2D_NOSAMPLER(_NormalBlendMap);
		uniform half4 _NormalBlendMap_ST;
		UNITY_DECLARE_TEX2D_NOSAMPLER(_SSSMap);
		uniform half4 _SSSMap_ST;
		uniform half _SubsurfaceScale;
		UNITY_DECLARE_TEX2D_NOSAMPLER(_RGBAMask);
		uniform half4 _RGBAMask_ST;
		uniform half _RSmoothnessMod;
		uniform half _GSmoothnessMod;
		uniform half _BSmoothnessMod;
		uniform half _ASmoothnessMod;
		uniform half _RScatterScale;
		uniform half _GScatterScale;
		uniform half _BScatterScale;
		uniform half _AScatterScale;
		uniform half _UnmaskedSmoothnessMod;
		uniform half _UnmaskedScatterScale;
		UNITY_DECLARE_TEX2D_NOSAMPLER(_CFULCMask);
		uniform half4 _CFULCMask_ST;
		UNITY_DECLARE_TEX2D_NOSAMPLER(_EarNeckMask);
		uniform half4 _EarNeckMask_ST;
		uniform half _CheekSmoothnessMod;
		uniform half _ForeheadSmoothnessMod;
		uniform half _UpperLipSmoothnessMod;
		uniform half _ChinSmoothnessMod;
		uniform half _NeckSmoothnessMod;
		uniform half _EarSmoothnessMod;
		uniform half _CheekScatterScale;
		uniform half _ForeheadScatterScale;
		uniform half _UpperLipScatterScale;
		uniform half _ChinScatterScale;
		uniform half _NeckScatterScale;
		uniform half _EarScatterScale;
		uniform half _SubsurfaceNormalSoften;
		uniform half _NormalBlendStrength;
		UNITY_DECLARE_TEX2D_NOSAMPLER(_MicroNormalMap);
		uniform half _MicroNormalTiling;
		SamplerState sampler_MicroNormalMap;
		uniform half _MicroNormalStrength;
		UNITY_DECLARE_TEX2D_NOSAMPLER(_MaskMap);
		uniform half4 _MaskMap_ST;
		uniform half4 _DiffuseColor;
		UNITY_DECLARE_TEX2D_NOSAMPLER(_DiffuseMap);
		uniform half4 _DiffuseMap_ST;
		SamplerState sampler_DiffuseMap;
		UNITY_DECLARE_TEX2D_NOSAMPLER(_WrinkleDiffuseBlend1);
		uniform half4 _WrinkleDiffuseBlend1_ST;
		UNITY_DECLARE_TEX2D_NOSAMPLER(_WrinkleDiffuseBlend2);
		uniform half4 _WrinkleDiffuseBlend2_ST;
		UNITY_DECLARE_TEX2D_NOSAMPLER(_WrinkleDiffuseBlend3);
		uniform half4 _WrinkleDiffuseBlend3_ST;
		UNITY_DECLARE_TEX2D_NOSAMPLER(_ColorBlendMap);
		uniform half4 _ColorBlendMap_ST;
		uniform half _ColorBlendStrength;
		UNITY_DECLARE_TEX2D_NOSAMPLER(_MNAOMap);
		uniform half4 _MNAOMap_ST;
		uniform half _MouthCavityAO;
		uniform half _NostrilCavityAO;
		uniform half _LipsCavityAO;
		uniform half4 _EmissiveColor;
		UNITY_DECLARE_TEX2D_NOSAMPLER(_EmissionMap);
		uniform half4 _EmissionMap_ST;
		uniform half _SmoothnessMin;
		uniform half _SmoothnessMax;
		UNITY_DECLARE_TEX2D_NOSAMPLER(_WrinkleRoughnessBlend1);
		uniform half4 _WrinkleRoughnessBlend1_ST;
		UNITY_DECLARE_TEX2D_NOSAMPLER(_WrinkleRoughnessBlend2);
		uniform half4 _WrinkleRoughnessBlend2_ST;
		UNITY_DECLARE_TEX2D_NOSAMPLER(_WrinkleRoughnessBlend3);
		uniform half4 _WrinkleRoughnessBlend3_ST;
		uniform half _SmoothnessPower;
		uniform half _MicroSmoothnessMod;
		uniform half _AOStrength;
		UNITY_DECLARE_TEX2D_NOSAMPLER(_ThicknessMap);
		uniform half4 _ThicknessMap_ST;
		uniform half _ThicknessScale;
		uniform half4 _SubsurfaceFalloff;
		uniform half _Translucency;
		uniform half _TransNormalDistortion;
		uniform half _TransScattering;
		uniform half _TransDirect;
		uniform half _TransAmbient;
		uniform half _TransShadow;


		half3 MinMaxDeltaBlend3183_g40( half3 In, half3 In1, half3 In2, half3 In3 )
		{
			return max(max(In1, In2), In3) + min(min(In1, In2), In3) + In;
		}


		void SkinMask179( half4 In1, half4 Mod1, half4 Scatter1, half UMMS, half UMSS, out half SmoothnessMod, out half ScatterMask )
		{
			float mask = saturate(In1.r + In1.g + In1.b + In1.a);
			float unmask = 1.0 - mask;
			SmoothnessMod = dot(In1, Mod1) + (UMMS * unmask);
			ScatterMask = dot(In1, Scatter1) + (UMSS * unmask);
			return;
		}


		void HeadMask156( half4 In1, half4 In2, half4 In3, half4 Mod1, half4 Mod2, half4 Mod3, half4 Scatter1, half4 Scatter2, half4 Scatter3, half UMMS, half UMSS, out half SmoothnessMod, out half ScatterMask )
		{
			In3.zw = 0;
			float4 m = In1 + In2 + In3;
			float mask = saturate(m.x + m.y + m.z + m.w);
			float unmask = 1.0 - mask;
			SmoothnessMod = dot(In1, Mod1) + dot(In2, Mod2) + dot(In3, Mod3) + (UMMS * unmask);
			ScatterMask = dot(In1, Scatter1) + dot(In2, Scatter2) + dot(In3, Scatter3) + (UMSS * unmask);
			return;
		}


		half4 MinMaxDeltaBlend4181_g40( half4 In, half4 In1, half4 In2, half4 In3 )
		{
			return max(max(In1, In2), In3) + min(min(In1, In2), In3) + In;
		}


		half MinMaxDeltaBlend1182_g40( half In, half In1, half In2, half In3 )
		{
			return max(max(In1, In2), In3) + min(min(In1, In2), In3) + In;
		}


		inline half4 LightingStandardCustom(SurfaceOutputStandardCustom s, half3 viewDir, UnityGI gi )
		{
			#if !defined(DIRECTIONAL)
			float3 lightAtten = gi.light.color;
			#else
			float3 lightAtten = lerp( _LightColor0.rgb, gi.light.color, _TransShadow );
			#endif
			half3 lightDir = gi.light.dir + s.Normal * _TransNormalDistortion;
			half transVdotL = pow( saturate( dot( viewDir, -lightDir ) ), _TransScattering );
			half3 translucency = lightAtten * (transVdotL * _TransDirect + gi.indirect.diffuse * _TransAmbient) * s.Translucency;
			half4 c = half4( s.Albedo * translucency * _Translucency, 0 );

			half3 transmission = max(0 , -dot(s.Normal, gi.light.dir)) * gi.light.color * s.Transmission;
			half4 d = half4(s.Albedo * transmission , 0);

			SurfaceOutputStandard r;
			r.Albedo = s.Albedo;
			r.Normal = s.Normal;
			r.Emission = s.Emission;
			r.Metallic = s.Metallic;
			r.Smoothness = s.Smoothness;
			r.Occlusion = s.Occlusion;
			r.Alpha = s.Alpha;
			return LightingStandard (r, viewDir, gi) + c + d;
		}

		inline void LightingStandardCustom_GI(SurfaceOutputStandardCustom s, UnityGIInput data, inout UnityGI gi )
		{
			#if defined(UNITY_PASS_DEFERRED) && UNITY_ENABLE_REFLECTION_BUFFERS
				gi = UnityGlobalIllumination(data, s.Occlusion, s.Normal);
			#else
				UNITY_GLOSSY_ENV_FROM_SURFACE( g, s, data );
				gi = UnityGlobalIllumination( data, s.Occlusion, s.Normal, g );
			#endif
		}

		void surf( Input i , inout SurfaceOutputStandardCustom o )
		{
			float2 uv_NormalMap = i.uv_texcoord * _NormalMap_ST.xy + _NormalMap_ST.zw;
			half normalMapScale359 = _NormalStrength;
			half3 normalMap360 = UnpackScaleNormal( SAMPLE_TEXTURE2D( _NormalMap, sampler_NormalMap, uv_NormalMap ), normalMapScale359 );
			half3 normal186_g40 = normalMap360;
			half3 In183_g40 = normal186_g40;
			float2 uv_WrinkleNormalBlend1 = i.uv_texcoord * _WrinkleNormalBlend1_ST.xy + _WrinkleNormalBlend1_ST.zw;
			float2 uv_WrinkleFlowMap1 = i.uv_texcoord * _WrinkleFlowMap1_ST.xy + _WrinkleFlowMap1_ST.zw;
			half temp_output_1_0_g42 = 0.49;
			half leftMask27_g40 = saturate( ( ( i.uv_texcoord.x - temp_output_1_0_g42 ) / ( 0.51 - temp_output_1_0_g42 ) ) );
			half4 break107_g40 = _WrinkleValueSet12CL;
			half2 appendResult112_g40 = (half2(break107_g40.x , break107_g40.y));
			float2 uv_WrinkleMaskSet123 = i.uv_texcoord * _WrinkleMaskSet123_ST.xy + _WrinkleMaskSet123_ST.zw;
			half4 break109_g40 = SAMPLE_TEXTURE2D( _WrinkleMaskSet123, sampler_Linear_Repeat, uv_WrinkleMaskSet123 );
			half2 appendResult115_g40 = (half2(break109_g40.x , break109_g40.y));
			half dotResult121_g40 = dot( appendResult112_g40 , appendResult115_g40 );
			half value1CLeft135_g40 = dotResult121_g40;
			float2 uv_WrinkleMaskSet1A = i.uv_texcoord * _WrinkleMaskSet1A_ST.xy + _WrinkleMaskSet1A_ST.zw;
			half4 maskSet1A214_g40 = SAMPLE_TEXTURE2D( _WrinkleMaskSet1A, sampler_Linear_Repeat, uv_WrinkleMaskSet1A );
			half dotResult29_g40 = dot( _WrinkleValueSet1AL , maskSet1A214_g40 );
			float2 uv_WrinkleMaskSet1B = i.uv_texcoord * _WrinkleMaskSet1B_ST.xy + _WrinkleMaskSet1B_ST.zw;
			half4 temp_output_16_0_g40 = SAMPLE_TEXTURE2D( _WrinkleMaskSet1B, sampler_Linear_Repeat, uv_WrinkleMaskSet1B );
			half dotResult35_g40 = dot( _WrinkleValueSet1BL , temp_output_16_0_g40 );
			half dotResult30_g40 = dot( maskSet1A214_g40 , _WrinkleValueSet1AR );
			half dotResult36_g40 = dot( temp_output_16_0_g40 , _WrinkleValueSet1BR );
			half4 break108_g40 = _WrinkleValueSet12CR;
			half2 appendResult117_g40 = (half2(break108_g40.x , break108_g40.y));
			half dotResult122_g40 = dot( appendResult115_g40 , appendResult117_g40 );
			half value1CRight136_g40 = dotResult122_g40;
			half temp_output_1_0_g41 = 0.51;
			half rightMask28_g40 = saturate( ( ( i.uv_texcoord.x - temp_output_1_0_g41 ) / ( 0.49 - temp_output_1_0_g41 ) ) );
			half temp_output_16_0_g73 = ( ( leftMask27_g40 * ( value1CLeft135_g40 + dotResult29_g40 + dotResult35_g40 ) ) + ( ( dotResult30_g40 + dotResult36_g40 + value1CRight136_g40 ) * rightMask28_g40 ) );
			half temp_output_23_0_g73 = ( saturate( ( SAMPLE_TEXTURE2D( _WrinkleFlowMap1, sampler_Linear_Repeat, uv_WrinkleFlowMap1 ).g + temp_output_16_0_g73 ) ) * temp_output_16_0_g73 );
			half3 In1183_g40 = ( ( UnpackScaleNormal( SAMPLE_TEXTURE2D( _WrinkleNormalBlend1, sampler_Linear_Repeat, uv_WrinkleNormalBlend1 ), normalMapScale359 ) - normal186_g40 ) * temp_output_23_0_g73 );
			float2 uv_WrinkleNormalBlend2 = i.uv_texcoord * _WrinkleNormalBlend2_ST.xy + _WrinkleNormalBlend2_ST.zw;
			float2 uv_WrinkleFlowMap2 = i.uv_texcoord * _WrinkleFlowMap2_ST.xy + _WrinkleFlowMap2_ST.zw;
			half2 appendResult113_g40 = (half2(break107_g40.z , break107_g40.w));
			half2 appendResult114_g40 = (half2(break109_g40.z , break109_g40.w));
			half dotResult123_g40 = dot( appendResult113_g40 , appendResult114_g40 );
			half value2CLeft137_g40 = dotResult123_g40;
			float2 uv_WrinkleMaskSet2 = i.uv_texcoord * _WrinkleMaskSet2_ST.xy + _WrinkleMaskSet2_ST.zw;
			half4 temp_output_17_0_g40 = SAMPLE_TEXTURE2D( _WrinkleMaskSet2, sampler_Linear_Repeat, uv_WrinkleMaskSet2 );
			half dotResult41_g40 = dot( _WrinkleValueSet2L , temp_output_17_0_g40 );
			half dotResult42_g40 = dot( temp_output_17_0_g40 , _WrinkleValueSet2R );
			half2 appendResult116_g40 = (half2(break108_g40.z , break108_g40.w));
			half dotResult124_g40 = dot( appendResult114_g40 , appendResult116_g40 );
			half value2CRight138_g40 = dotResult124_g40;
			half temp_output_16_0_g74 = ( ( leftMask27_g40 * ( value2CLeft137_g40 + dotResult41_g40 ) ) + ( ( dotResult42_g40 + value2CRight138_g40 ) * rightMask28_g40 ) );
			half temp_output_23_0_g74 = ( saturate( ( SAMPLE_TEXTURE2D( _WrinkleFlowMap2, sampler_Linear_Repeat, uv_WrinkleFlowMap2 ).g + temp_output_16_0_g74 ) ) * temp_output_16_0_g74 );
			half3 In2183_g40 = ( ( UnpackScaleNormal( SAMPLE_TEXTURE2D( _WrinkleNormalBlend2, sampler_Linear_Repeat, uv_WrinkleNormalBlend2 ), normalMapScale359 ) - normal186_g40 ) * temp_output_23_0_g74 );
			float2 uv_WrinkleNormalBlend3 = i.uv_texcoord * _WrinkleNormalBlend3_ST.xy + _WrinkleNormalBlend3_ST.zw;
			float2 uv_WrinkleFlowMap3 = i.uv_texcoord * _WrinkleFlowMap3_ST.xy + _WrinkleFlowMap3_ST.zw;
			half4 break211_g40 = _WrinkleValueSetBCCB;
			half valueBCCLeft217_g40 = ( break211_g40.x * maskSet1A214_g40.y );
			half4 break118_g40 = _WrinkleValueSet3DB;
			half2 appendResult120_g40 = (half2(break118_g40.x , break118_g40.y));
			half dotResult127_g40 = dot( appendResult120_g40 , appendResult115_g40 );
			half value3DLeft129_g40 = dotResult127_g40;
			float2 uv_WrinkleMaskSet3 = i.uv_texcoord * _WrinkleMaskSet3_ST.xy + _WrinkleMaskSet3_ST.zw;
			half4 temp_output_18_0_g40 = SAMPLE_TEXTURE2D( _WrinkleMaskSet3, sampler_Linear_Repeat, uv_WrinkleMaskSet3 );
			half dotResult47_g40 = dot( _WrinkleValueSet3L , temp_output_18_0_g40 );
			half dotResult48_g40 = dot( temp_output_18_0_g40 , _WrinkleValueSet3R );
			half2 appendResult119_g40 = (half2(break118_g40.z , break118_g40.w));
			half dotResult128_g40 = dot( appendResult115_g40 , appendResult119_g40 );
			half value3DRight130_g40 = dotResult128_g40;
			half valueBCCRight219_g40 = ( maskSet1A214_g40.y * break211_g40.y );
			half temp_output_16_0_g72 = ( ( leftMask27_g40 * ( valueBCCLeft217_g40 + value3DLeft129_g40 + dotResult47_g40 ) ) + ( ( dotResult48_g40 + value3DRight130_g40 + valueBCCRight219_g40 ) * rightMask28_g40 ) );
			half temp_output_23_0_g72 = ( saturate( ( SAMPLE_TEXTURE2D( _WrinkleFlowMap3, sampler_Linear_Repeat, uv_WrinkleFlowMap3 ).g + temp_output_16_0_g72 ) ) * temp_output_16_0_g72 );
			half3 In3183_g40 = ( ( UnpackScaleNormal( SAMPLE_TEXTURE2D( _WrinkleNormalBlend3, sampler_Linear_Repeat, uv_WrinkleNormalBlend3 ), normalMapScale359 ) - normal186_g40 ) * temp_output_23_0_g72 );
			half3 localMinMaxDeltaBlend3183_g40 = MinMaxDeltaBlend3183_g40( In183_g40 , In1183_g40 , In2183_g40 , In3183_g40 );
			half3 normalWrinkle439 = localMinMaxDeltaBlend3183_g40;
			#ifdef BOOLEAN_USE_WRINKLE_ON
				half3 staticSwitch467 = normalWrinkle439;
			#else
				half3 staticSwitch467 = normalMap360;
			#endif
			float2 uv_NormalBlendMap = i.uv_texcoord * _NormalBlendMap_ST.xy + _NormalBlendMap_ST.zw;
			float2 uv_SSSMap = i.uv_texcoord * _SSSMap_ST.xy + _SSSMap_ST.zw;
			half localSkinMask179 = ( 0.0 );
			float2 uv_RGBAMask = i.uv_texcoord * _RGBAMask_ST.xy + _RGBAMask_ST.zw;
			half4 tex2DNode123 = SAMPLE_TEXTURE2D( _RGBAMask, sampler_Linear_Repeat, uv_RGBAMask );
			half4 In1179 = tex2DNode123;
			half4 appendResult150 = (half4(_RSmoothnessMod , _GSmoothnessMod , _BSmoothnessMod , _ASmoothnessMod));
			half4 Mod1179 = appendResult150;
			half4 appendResult153 = (half4(_RScatterScale , _GScatterScale , _BScatterScale , _AScatterScale));
			half4 Scatter1179 = appendResult153;
			half UMMS179 = _UnmaskedSmoothnessMod;
			half UMSS179 = _UnmaskedScatterScale;
			half SmoothnessMod179 = 0.0;
			half ScatterMask179 = 0.0;
			SkinMask179( In1179 , Mod1179 , Scatter1179 , UMMS179 , UMSS179 , SmoothnessMod179 , ScatterMask179 );
			half localHeadMask156 = ( 0.0 );
			half4 In1156 = tex2DNode123;
			float2 uv_CFULCMask = i.uv_texcoord * _CFULCMask_ST.xy + _CFULCMask_ST.zw;
			half4 In2156 = SAMPLE_TEXTURE2D( _CFULCMask, sampler_Linear_Repeat, uv_CFULCMask );
			float2 uv_EarNeckMask = i.uv_texcoord * _EarNeckMask_ST.xy + _EarNeckMask_ST.zw;
			half4 In3156 = SAMPLE_TEXTURE2D( _EarNeckMask, sampler_Linear_Repeat, uv_EarNeckMask );
			half4 Mod1156 = appendResult150;
			half4 appendResult151 = (half4(_CheekSmoothnessMod , _ForeheadSmoothnessMod , _UpperLipSmoothnessMod , _ChinSmoothnessMod));
			half4 Mod2156 = appendResult151;
			half4 appendResult152 = (half4(_NeckSmoothnessMod , _EarSmoothnessMod , 0.0 , 0.0));
			half4 Mod3156 = appendResult152;
			half4 Scatter1156 = appendResult153;
			half4 appendResult154 = (half4(_CheekScatterScale , _ForeheadScatterScale , _UpperLipScatterScale , _ChinScatterScale));
			half4 Scatter2156 = appendResult154;
			half4 appendResult155 = (half4(_NeckScatterScale , _EarScatterScale , 0.0 , 0.0));
			half4 Scatter3156 = appendResult155;
			half UMMS156 = _UnmaskedSmoothnessMod;
			half UMSS156 = _UnmaskedScatterScale;
			half SmoothnessMod156 = 0.0;
			half ScatterMask156 = 0.0;
			HeadMask156( In1156 , In2156 , In3156 , Mod1156 , Mod2156 , Mod3156 , Scatter1156 , Scatter2156 , Scatter3156 , UMMS156 , UMSS156 , SmoothnessMod156 , ScatterMask156 );
			#ifdef BOOLEAN_IS_HEAD_ON
				half staticSwitch169 = ScatterMask156;
			#else
				half staticSwitch169 = ScatterMask179;
			#endif
			half microScatteringMultiplier277 = ( _SubsurfaceScale * staticSwitch169 );
			half temp_output_355_0 = saturate( ( SAMPLE_TEXTURE2D( _SSSMap, sampler_Linear_Repeat, uv_SSSMap ).g * microScatteringMultiplier277 ) );
			half subsurfaceFlattenNormals340 = saturate( ( 1.0 - ( temp_output_355_0 * temp_output_355_0 * _SubsurfaceNormalSoften ) ) );
			#ifdef BOOLEAN_IS_HEAD_ON
				half3 staticSwitch71 = BlendNormals( staticSwitch467 , UnpackScaleNormal( SAMPLE_TEXTURE2D( _NormalBlendMap, sampler_NormalMap, uv_NormalBlendMap ), ( subsurfaceFlattenNormals340 * _NormalBlendStrength ) ) );
			#else
				half3 staticSwitch71 = staticSwitch467;
			#endif
			half2 temp_cast_9 = (_MicroNormalTiling).xx;
			float2 uv_TexCoord344 = i.uv_texcoord * temp_cast_9;
			float2 uv_MaskMap = i.uv_texcoord * _MaskMap_ST.xy + _MaskMap_ST.zw;
			half4 tex2DNode32 = SAMPLE_TEXTURE2D( _MaskMap, sampler_Linear_Repeat, uv_MaskMap );
			half microNormalMask287 = tex2DNode32.b;
			o.Normal = BlendNormals( staticSwitch71 , UnpackScaleNormal( SAMPLE_TEXTURE2D( _MicroNormalMap, sampler_MicroNormalMap, uv_TexCoord344 ), ( _MicroNormalStrength * microNormalMask287 * subsurfaceFlattenNormals340 ) ) );
			float2 uv_DiffuseMap = i.uv_texcoord * _DiffuseMap_ST.xy + _DiffuseMap_ST.zw;
			half4 diffuseMap358 = SAMPLE_TEXTURE2D( _DiffuseMap, sampler_DiffuseMap, uv_DiffuseMap );
			half4 diffuse184_g40 = diffuseMap358;
			half4 In181_g40 = diffuse184_g40;
			float2 uv_WrinkleDiffuseBlend1 = i.uv_texcoord * _WrinkleDiffuseBlend1_ST.xy + _WrinkleDiffuseBlend1_ST.zw;
			half4 In1181_g40 = ( ( SAMPLE_TEXTURE2D( _WrinkleDiffuseBlend1, sampler_Linear_Repeat, uv_WrinkleDiffuseBlend1 ) - diffuse184_g40 ) * temp_output_23_0_g73 );
			float2 uv_WrinkleDiffuseBlend2 = i.uv_texcoord * _WrinkleDiffuseBlend2_ST.xy + _WrinkleDiffuseBlend2_ST.zw;
			half4 In2181_g40 = ( ( SAMPLE_TEXTURE2D( _WrinkleDiffuseBlend2, sampler_Linear_Repeat, uv_WrinkleDiffuseBlend2 ) - diffuse184_g40 ) * temp_output_23_0_g74 );
			float2 uv_WrinkleDiffuseBlend3 = i.uv_texcoord * _WrinkleDiffuseBlend3_ST.xy + _WrinkleDiffuseBlend3_ST.zw;
			half4 In3181_g40 = ( ( SAMPLE_TEXTURE2D( _WrinkleDiffuseBlend3, sampler_Linear_Repeat, uv_WrinkleDiffuseBlend3 ) - diffuse184_g40 ) * temp_output_23_0_g72 );
			half4 localMinMaxDeltaBlend4181_g40 = MinMaxDeltaBlend4181_g40( In181_g40 , In1181_g40 , In2181_g40 , In3181_g40 );
			half4 diffuseWrinkle437 = localMinMaxDeltaBlend4181_g40;
			#ifdef BOOLEAN_USE_WRINKLE_ON
				half4 staticSwitch464 = diffuseWrinkle437;
			#else
				half4 staticSwitch464 = diffuseMap358;
			#endif
			half4 temp_output_357_0 = ( _DiffuseColor * staticSwitch464 );
			float2 uv_ColorBlendMap = i.uv_texcoord * _ColorBlendMap_ST.xy + _ColorBlendMap_ST.zw;
			half4 blendOpSrc13 = SAMPLE_TEXTURE2D( _ColorBlendMap, sampler_DiffuseMap, uv_ColorBlendMap );
			half4 blendOpDest13 = temp_output_357_0;
			half4 lerpBlendMode13 = lerp(blendOpDest13,(( blendOpDest13 > 0.5 ) ? ( 1.0 - 2.0 * ( 1.0 - blendOpDest13 ) * ( 1.0 - blendOpSrc13 ) ) : ( 2.0 * blendOpDest13 * blendOpSrc13 ) ),_ColorBlendStrength);
			float2 uv_MNAOMap = i.uv_texcoord * _MNAOMap_ST.xy + _MNAOMap_ST.zw;
			half4 tex2DNode196 = SAMPLE_TEXTURE2D( _MNAOMap, sampler_Linear_Repeat, uv_MNAOMap );
			half saferPower201 = abs( tex2DNode196.g );
			half saferPower202 = abs( tex2DNode196.b );
			half saferPower203 = abs( tex2DNode196.a );
			half cavityAO280 = ( pow( saferPower201 , _MouthCavityAO ) * pow( saferPower202 , _NostrilCavityAO ) * pow( saferPower203 , _LipsCavityAO ) );
			#ifdef BOOLEAN_IS_HEAD_ON
				half4 staticSwitch72 = ( ( saturate( lerpBlendMode13 )) * cavityAO280 );
			#else
				half4 staticSwitch72 = temp_output_357_0;
			#endif
			half4 baseColor266 = staticSwitch72;
			o.Albedo = baseColor266.rgb;
			float2 uv_EmissionMap = i.uv_texcoord * _EmissionMap_ST.xy + _EmissionMap_ST.zw;
			o.Emission = ( _EmissiveColor * SAMPLE_TEXTURE2D( _EmissionMap, sampler_DiffuseMap, uv_EmissionMap ) ).rgb;
			half metallicMap285 = tex2DNode32.r;
			o.Metallic = metallicMap285;
			half smoothnessMap288 = tex2DNode32.a;
			half smoothness185_g40 = smoothnessMap288;
			half In182_g40 = smoothness185_g40;
			float2 uv_WrinkleRoughnessBlend1 = i.uv_texcoord * _WrinkleRoughnessBlend1_ST.xy + _WrinkleRoughnessBlend1_ST.zw;
			half In1182_g40 = ( ( ( 1.0 - SAMPLE_TEXTURE2D( _WrinkleRoughnessBlend1, sampler_Linear_Repeat, uv_WrinkleRoughnessBlend1 ).g ) - smoothness185_g40 ) * temp_output_23_0_g73 );
			float2 uv_WrinkleRoughnessBlend2 = i.uv_texcoord * _WrinkleRoughnessBlend2_ST.xy + _WrinkleRoughnessBlend2_ST.zw;
			half In2182_g40 = ( ( ( 1.0 - SAMPLE_TEXTURE2D( _WrinkleRoughnessBlend2, sampler_Linear_Repeat, uv_WrinkleRoughnessBlend2 ).g ) - smoothness185_g40 ) * temp_output_23_0_g74 );
			float2 uv_WrinkleRoughnessBlend3 = i.uv_texcoord * _WrinkleRoughnessBlend3_ST.xy + _WrinkleRoughnessBlend3_ST.zw;
			half In3182_g40 = ( ( ( 1.0 - SAMPLE_TEXTURE2D( _WrinkleRoughnessBlend3, sampler_Linear_Repeat, uv_WrinkleRoughnessBlend3 ).g ) - smoothness185_g40 ) * temp_output_23_0_g72 );
			half localMinMaxDeltaBlend1182_g40 = MinMaxDeltaBlend1182_g40( In182_g40 , In1182_g40 , In2182_g40 , In3182_g40 );
			half smoothnessWrinkle438 = localMinMaxDeltaBlend1182_g40;
			#ifdef BOOLEAN_USE_WRINKLE_ON
				half staticSwitch468 = smoothnessWrinkle438;
			#else
				half staticSwitch468 = smoothnessMap288;
			#endif
			half cavityMask295 = tex2DNode196.r;
			#ifdef BOOLEAN_IS_HEAD_ON
				half staticSwitch223 = ( staticSwitch468 * cavityMask295 );
			#else
				half staticSwitch223 = staticSwitch468;
			#endif
			half saferPower39 = abs( staticSwitch223 );
			half lerpResult41 = lerp( _SmoothnessMin , _SmoothnessMax , pow( saferPower39 , _SmoothnessPower ));
			#ifdef BOOLEAN_IS_HEAD_ON
				half staticSwitch170 = SmoothnessMod156;
			#else
				half staticSwitch170 = SmoothnessMod179;
			#endif
			half microSmoothnessMod276 = ( staticSwitch170 + _MicroSmoothnessMod );
			o.Smoothness = ( lerpResult41 + microSmoothnessMod276 );
			half ambientOcclusionMap286 = tex2DNode32.g;
			o.Occlusion = ( 1.0 - ( ( 1.0 - ambientOcclusionMap286 ) * _AOStrength ) );
			float2 uv_ThicknessMap = i.uv_texcoord * _ThicknessMap_ST.xy + _ThicknessMap_ST.zw;
			half4 temp_output_333_0 = ( baseColor266 * _SubsurfaceFalloff );
			o.Transmission = ( SAMPLE_TEXTURE2D( _ThicknessMap, sampler_Linear_Repeat, uv_ThicknessMap ).g * _ThicknessScale * temp_output_333_0 ).rgb;
			o.Translucency = ( temp_output_333_0 * ( temp_output_355_0 * 0.5 ) ).rgb;
			o.Alpha = 1;
		}

		ENDCG
	}
	Fallback "Diffuse"
}
