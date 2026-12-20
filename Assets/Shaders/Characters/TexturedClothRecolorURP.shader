Shader "Memorial/URP/Textured Cloth Recolor"
{
    Properties
    {
        [MainTexture] _BaseMap("Original Fabric Texture", 2D) = "white" {}
        [MainColor] _BaseColor("Fabric Color", Color) = (0.42,0.52,0.66,1)
        _SourceLuminance("Original Texture Mean (Linear)", Range(0.001,1)) = 0.2
        _DetailStrength("Original Fabric Detail", Range(0,1)) = 0.8
        _DetailContrast("Fabric Detail Contrast", Range(0.1,1)) = 1
        _DyeVariation("Subtle Dye Variation", Range(0,0.08)) = 0
        _FabricDetailStrength("Additional Fabric Detail", Range(0,1)) = 0
        _FabricDetailUV("Fabric Patch (Size XY, Origin ZW)", Vector) = (0.065,0.065,0.58,0.84)
        _FabricDetailMean("Fabric Detail Mean (Linear)", Range(0.001,1)) = 0.09
        _WeaveTiling("Weave Repeats (XY)", Vector) = (1200,1200,0,0)
        _WeaveStrength("Weave Normal Strength", Range(0,0.4)) = 0
        _WeaveColorStrength("Weave Color Variation", Range(0,0.1)) = 0
        _SmoothnessVariation("Weave Smoothness Variation", Range(0,0.2)) = 0
        _Reflectance("Fabric Reflectance", Range(0.01,0.08)) = 0.04
        _Smoothness("Smoothness", Range(0,1)) = 0.18
        [Normal] _BumpMap("Normal Map", 2D) = "bump" {}
        _BumpScale("Normal Strength", Range(0,2)) = 1
        _OcclusionMap("Occlusion", 2D) = "white" {}
        _OcclusionStrength("Occlusion Strength", Range(0,1)) = 1
        [Enum(UnityEngine.Rendering.CullMode)] _Cull("Cull Mode", Float) = 2
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        LOD 200
        Cull [_Cull]
        HLSLINCLUDE
        #define _SPECULAR_SETUP 1
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
        TEXTURE2D(_BumpMap); SAMPLER(sampler_BumpMap);
        TEXTURE2D(_OcclusionMap); SAMPLER(sampler_OcclusionMap);
        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            float4 _FabricDetailUV, _WeaveTiling;
            half4 _BaseColor;
            half _SourceLuminance, _DetailStrength, _Smoothness, _BumpScale;
            half _OcclusionStrength, _Cull;
            half _FabricDetailStrength, _FabricDetailMean, _WeaveStrength, _WeaveColorStrength;
            half _SmoothnessVariation, _Reflectance;
            half _DetailContrast, _DyeVariation;
        CBUFFER_END
        struct Attributes
        {
            float4 positionOS : POSITION;
            float3 normalOS : NORMAL;
            float4 tangentOS : TANGENT;
            float2 uv : TEXCOORD0;
            float2 lightmapUV : TEXCOORD1;
            UNITY_VERTEX_INPUT_INSTANCE_ID
        };
        struct Varyings
        {
            float4 positionCS : SV_POSITION;
            float3 positionWS : TEXCOORD0;
            half3 normalWS : TEXCOORD1;
            half4 tangentWS : TEXCOORD2;
            float2 uv : TEXCOORD3;
            float4 shadowCoord : TEXCOORD4;
            DECLARE_LIGHTMAP_OR_SH(lightmapUV, vertexSH, 5);
            half fog : TEXCOORD6;
            UNITY_VERTEX_INPUT_INSTANCE_ID
            UNITY_VERTEX_OUTPUT_STEREO
        };
        Varyings ClothVert(Attributes v)
        {
            Varyings o = (Varyings)0;
            UNITY_SETUP_INSTANCE_ID(v);
            UNITY_TRANSFER_INSTANCE_ID(v,o);
            UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
            VertexPositionInputs p = GetVertexPositionInputs(v.positionOS.xyz);
            VertexNormalInputs n = GetVertexNormalInputs(v.normalOS,v.tangentOS);
            o.positionCS=p.positionCS; o.positionWS=p.positionWS;
            o.normalWS=n.normalWS;
            o.tangentWS=half4(n.tangentWS,v.tangentOS.w*GetOddNegativeScale());
            o.uv=TRANSFORM_TEX(v.uv,_BaseMap);
            o.shadowCoord=GetShadowCoord(p);
            o.fog=ComputeFogFactor(p.positionCS.z);
            OUTPUT_LIGHTMAP_UV(v.lightmapUV,unity_LightmapST,o.lightmapUV);
            OUTPUT_SH(o.normalWS,o.vertexSH);
            return o;
        }
        // Band-limit the weave so yarns fade out before becoming subpixel Moire.
        float2 WeaveVisibility(float2 uv)
        {
            return 1.0-smoothstep(0.18,0.55,fwidth(uv*_WeaveTiling.xy));
        }
        half WeaveVariation(float2 uv)
        {
            float2 phase=uv*_WeaveTiling.xy*6.28318530718;
            float2 visible=WeaveVisibility(uv);
            return (half)(0.5*(cos(phase.x)*visible.x+cos(phase.y)*visible.y));
        }
        float FabricHash(float2 p)
        {
            float3 p3=frac(float3(p.xyx)*0.1031);
            p3+=dot(p3,p3.yzx+33.33);
            return frac((p3.x+p3.y)*p3.z);
        }
        float FabricNoise(float2 uv)
        {
            float2 cell=floor(uv), f=frac(uv);
            f=f*f*(3.0-2.0*f);
            return lerp(lerp(FabricHash(cell),FabricHash(cell+float2(1,0)),f.x),
                lerp(FabricHash(cell+float2(0,1)),FabricHash(cell+1),f.x),f.y);
        }
        half FabricRelativeLuminance(half luminance, half reference)
        {
            // Compress baked-in bright fibers without flattening the underlying cloth color.
            return pow(max(luminance/max(reference,0.001h),0.025h),_DetailContrast);
        }
        // Replace the original dye while retaining the original weave and fold contrast.
        half3 FabricAlbedo(float2 uv)
        {
            half detail=1.0h;
            UNITY_BRANCH if (_DetailStrength>0.001h)
            {
                half3 source=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,uv).rgb;
                half luminance=dot(source,half3(0.2126,0.7152,0.0722));
                detail=lerp(1.0h,FabricRelativeLuminance(luminance,_SourceLuminance),_DetailStrength);
            }
            // An existing woven patch supplies the detail missing from the plain collar island.
            UNITY_BRANCH if (_FabricDetailStrength>0.001h)
            {
                float2 patchSize=max(abs(_FabricDetailUV.xy),0.001);
                float2 patchUV=frac(uv/patchSize)*patchSize+_FabricDetailUV.zw;
                // Explicit gradients keep the repeated patch's seams out of mip selection.
                half3 fabric=SAMPLE_TEXTURE2D_GRAD(_BaseMap,sampler_BaseMap,patchUV,ddx(uv),ddy(uv)).rgb;
                half fabricLuminance=dot(fabric,half3(0.2126,0.7152,0.0722));
                detail*=lerp(1.0h,FabricRelativeLuminance(fabricLuminance,_FabricDetailMean),_FabricDetailStrength);
            }
            half variation=1.0h+_WeaveColorStrength*WeaveVariation(uv);
            UNITY_BRANCH if (_DyeVariation>0.001h)
                variation*=1.0h+_DyeVariation*(2.0h*(half)FabricNoise(uv*110.0)-1.0h);
            return saturate(_BaseColor.rgb*detail*variation);
        }
        half3 FabricNormal(Varyings i)
        {
            half3 nt=half3(0,0,1);
            #if defined(_NORMALMAP)
                nt=UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap,sampler_BumpMap,i.uv),_BumpScale);
            #endif
            float2 phase=i.uv*_WeaveTiling.xy*6.28318530718;
            float2 visible=WeaveVisibility(i.uv);
            nt.xy+=(half2)(sin(phase)*visible)*_WeaveStrength;
            nt=normalize(nt);
            half3 n=normalize(i.normalWS);
            half3 t=normalize(i.tangentWS.xyz);
            half3 b=cross(n,t)*i.tangentWS.w;
            return NormalizeNormalPerPixel(TransformTangentToWorld(nt,half3x3(t,b,n)));
        }
        half4 ClothFrag(Varyings i, FRONT_FACE_TYPE facing : FRONT_FACE_SEMANTIC) : SV_Target
        {
            UNITY_SETUP_INSTANCE_ID(i);
            UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
            SurfaceData surface=(SurfaceData)0;
            surface.albedo=FabricAlbedo(i.uv);
            surface.metallic=0;
            surface.specular=_Reflectance.xxx;
            surface.smoothness=saturate(_Smoothness+_SmoothnessVariation*WeaveVariation(i.uv));
            surface.normalTS=half3(0,0,1);
            surface.occlusion=lerp(1.0h,SAMPLE_TEXTURE2D(_OcclusionMap,sampler_OcclusionMap,i.uv).g,_OcclusionStrength);
            surface.alpha=1;
            InputData input=(InputData)0;
            input.positionWS=i.positionWS;
            // Folded collars expose the back of the cloth. Light the visible side.
            input.normalWS=FabricNormal(i)*IS_FRONT_VFACE(facing,1.0h,-1.0h);
            input.viewDirectionWS=GetWorldSpaceNormalizeViewDir(i.positionWS);
            #if defined(_MAIN_LIGHT_SHADOWS_SCREEN)
                input.shadowCoord=i.shadowCoord;
            #else
                input.shadowCoord=TransformWorldToShadowCoord(i.positionWS);
            #endif
            #if defined(LIGHTMAP_ON)
                input.bakedGI=SAMPLE_GI(i.lightmapUV,i.vertexSH,input.normalWS);
            #else
                input.bakedGI=SampleSH(input.normalWS);
            #endif
            input.shadowMask=SAMPLE_SHADOWMASK(i.lightmapUV);
            input.normalizedScreenSpaceUV=GetNormalizedScreenSpaceUV(i.positionCS);
            input.vertexLighting=VertexLighting(i.positionWS,input.normalWS);
            half4 color=UniversalFragmentPBR(input,surface);
            color.rgb=MixFog(color.rgb,i.fog);
            return color;
        }
        ENDHLSL
        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForwardOnly" }
            ZWrite On
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex ClothVert
            #pragma fragment ClothFrag
            #pragma shader_feature_local _NORMALMAP
            #pragma multi_compile_instancing
            #pragma multi_compile_fog
            #pragma multi_compile _ LIGHTMAP_ON
            #pragma multi_compile _ DIRLIGHTMAP_COMBINED
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BLENDING
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BOX_PROJECTION
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_ATLAS
            #pragma multi_compile_fragment _ REFLECTION_PROBE_ROTATION
            #pragma multi_compile _ _LIGHT_LAYERS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _LIGHT_COOKIES
            #pragma multi_compile _ LIGHTMAP_SHADOW_MIXING
            #pragma multi_compile _ SHADOWS_SHADOWMASK
            ENDHLSL
        }
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ColorMask 0
            ZWrite On
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex ShadowVert
            #pragma fragment ShadowFrag
            #pragma multi_compile_instancing
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            float3 _LightDirection, _LightPosition;
            Varyings ShadowVert(Attributes v)
            {
                Varyings o=ClothVert(v);
                float3 direction=_LightDirection;
                #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
                    direction=normalize(_LightPosition-o.positionWS);
                #endif
                o.positionCS=TransformWorldToHClip(ApplyShadowBias(o.positionWS,o.normalWS,direction));
                o.positionCS=ApplyShadowClamping(o.positionCS);
                return o;
            }
            half4 ShadowFrag(Varyings i) : SV_Target { return 0; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode"="DepthOnly" }
            ZWrite On
            ColorMask R
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex ClothVert
            #pragma fragment DepthFrag
            #pragma multi_compile_instancing
            half4 DepthFrag(Varyings i) : SV_Target { return i.positionCS.z; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode"="DepthNormalsOnly" }
            ZWrite On
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex ClothVert
            #pragma fragment NormalsFrag
            #pragma shader_feature_local _NORMALMAP
            #pragma multi_compile_instancing
            #pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT
            half4 NormalsFrag(Varyings i, FRONT_FACE_TYPE facing : FRONT_FACE_SEMANTIC) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                half3 n=FabricNormal(i)*IS_FRONT_VFACE(facing,1.0h,-1.0h);
                #if defined(_GBUFFER_NORMALS_OCT)
                    float2 oct=PackNormalOctQuadEncode(n);
                    return half4(PackFloat2To888(saturate(oct*0.5+0.5)),0);
                #else
                    return half4(n,0);
                #endif
            }
            ENDHLSL
        }
        Pass
        {
            Name "Meta"
            Tags { "LightMode"="Meta" }
            Cull Off
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex MetaVert
            #pragma fragment MetaFrag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/MetaInput.hlsl"
            Varyings MetaVert(Attributes v)
            {
                Varyings o=ClothVert(v);
                o.positionCS=UnityMetaVertexPosition(v.positionOS.xyz,v.lightmapUV,v.lightmapUV,unity_LightmapST,unity_DynamicLightmapST);
                return o;
            }
            half4 MetaFrag(Varyings i) : SV_Target
            {
                MetaInput meta=(MetaInput)0;
                meta.Albedo=FabricAlbedo(i.uv);
                return MetaFragment(meta);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
