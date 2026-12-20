Shader "Memorial/URP/Blender Skin UV1 SSS"
{
    Properties
    {
        _Color("Color", Color)=(1,1,1,1)
        _MainTex("Blender Base Color (UV1)",2D)="white"{}
        _SpecGlossMap("Specular RGB / Smoothness A (UV1)",2D)="white"{}
        _SpecColor("Specular Scale",Color)=(1,1,1,1)
        _GlossMapScale("Smoothness Scale",Range(0,1))=0
        [Normal] _BumpMap("Blender Tangent Normal (UV0)",2D)="bump"{}
        _BumpScale("Normal Scale",Range(0,2))=0
        _ScatterMap("SSS Mask (UV1)",2D)="black"{}
        _SSSStrength("Skin Scatter Strength",Range(0,1))=0.8
        _ScatterWidth("Scatter Wrap Width",Range(0,1))=0.55
        _ScatterColor("Scatter Channel Radius",Color)=(1,0.65,0.4,1)
        _Transmission("Thin Tissue Transmission",Range(0,0.3))=0.06
    }
    SubShader
    {
        Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry"}
        HLSLINCLUDE
        #define _SPECULAR_SETUP 1
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
        TEXTURE2D(_SpecGlossMap); SAMPLER(sampler_SpecGlossMap);
        TEXTURE2D(_BumpMap); SAMPLER(sampler_BumpMap);
        TEXTURE2D(_ScatterMap); SAMPLER(sampler_ScatterMap);
        CBUFFER_START(UnityPerMaterial)
        float4 _MainTex_ST,_SpecGlossMap_ST,_BumpMap_ST,_ScatterMap_ST;
        half4 _Color,_SpecColor,_ScatterColor;
        half _GlossMapScale,_BumpScale,_SSSStrength,_ScatterWidth,_Transmission;
        CBUFFER_END
        struct Attributes
        {
            float4 positionOS:POSITION; float3 normalOS:NORMAL; float4 tangentOS:TANGENT;
            float2 uv:TEXCOORD0; float2 uv1:TEXCOORD1; UNITY_VERTEX_INPUT_INSTANCE_ID
        };
        struct Varyings
        {
            float4 positionCS:SV_POSITION; float3 positionWS:TEXCOORD0;
            half3 normalWS:TEXCOORD1; half4 tangentWS:TEXCOORD2;
            float4 uv:TEXCOORD3; float4 shadowCoord:TEXCOORD4;
            DECLARE_LIGHTMAP_OR_SH(lightmapUV,vertexSH,5);
            half fog:TEXCOORD6;
            UNITY_VERTEX_INPUT_INSTANCE_ID UNITY_VERTEX_OUTPUT_STEREO
        };
        Varyings Vert(Attributes v)
        {
            Varyings o=(Varyings)0; UNITY_SETUP_INSTANCE_ID(v); UNITY_TRANSFER_INSTANCE_ID(v,o); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
            VertexPositionInputs p=GetVertexPositionInputs(v.positionOS.xyz);
            VertexNormalInputs n=GetVertexNormalInputs(v.normalOS,v.tangentOS);
            o.positionCS=p.positionCS; o.positionWS=p.positionWS; o.normalWS=n.normalWS;
            o.tangentWS=half4(n.tangentWS,v.tangentOS.w*GetOddNegativeScale());
            o.uv=float4(v.uv,v.uv1); o.shadowCoord=GetShadowCoord(p); o.fog=ComputeFogFactor(p.positionCS.z);
            OUTPUT_LIGHTMAP_UV(v.uv1,unity_LightmapST,o.lightmapUV); OUTPUT_SH(o.normalWS,o.vertexSH); return o;
        }
        half3 ScatterLight(Light l,half3 n,half3 diffuse,half2 scatter)
        {
            half ndl=dot(n,l.direction);
            half3 width=max(_ScatterWidth*_ScatterColor.rgb,0.001h);
            half3 wrapped=saturate((ndl+width)/(1+width))/(1+width);
            half3 delta=wrapped-saturate(ndl);
            return diffuse*l.color*l.distanceAttenuation*l.shadowAttenuation*_SSSStrength*
                (delta*scatter.r+half3(1,0.32,0.18)*pow(saturate(-ndl),2)*scatter.g*_Transmission);
        }
        half4 Frag(Varyings i):SV_Target
        {
            UNITY_SETUP_INSTANCE_ID(i); UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
            half4 c=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,TRANSFORM_TEX(i.uv.zw,_MainTex))*_Color;
            half4 s=SAMPLE_TEXTURE2D(_SpecGlossMap,sampler_SpecGlossMap,TRANSFORM_TEX(i.uv.zw,_SpecGlossMap));
            half3 nt=UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap,sampler_BumpMap,TRANSFORM_TEX(i.uv.xy,_BumpMap)),_BumpScale);
            half3 n=NormalizeNormalPerPixel(TransformTangentToWorld(nt,half3x3(i.tangentWS.xyz,cross(i.normalWS,i.tangentWS.xyz)*i.tangentWS.w,i.normalWS)));
            SurfaceData surface=(SurfaceData)0; surface.albedo=c.rgb; surface.specular=s.rgb*_SpecColor.rgb;
            surface.smoothness=s.a*_GlossMapScale; surface.normalTS=nt; surface.occlusion=1; surface.alpha=1;
            InputData input=(InputData)0; input.positionWS=i.positionWS; input.normalWS=n;
            input.viewDirectionWS=GetWorldSpaceNormalizeViewDir(i.positionWS); input.shadowCoord=i.shadowCoord;
            input.bakedGI=SAMPLE_GI(i.lightmapUV,i.vertexSH,n); input.shadowMask=SAMPLE_SHADOWMASK(i.lightmapUV);
            input.normalizedScreenSpaceUV=GetNormalizedScreenSpaceUV(i.positionCS); input.vertexLighting=VertexLighting(i.positionWS,n);
            half4 color=UniversalFragmentPBR(input,surface);
            half protect=smoothstep(0.025h,0.16h,dot(c.rgb,half3(0.2126,0.7152,0.0722)));
            half2 scatter=SAMPLE_TEXTURE2D(_ScatterMap,sampler_ScatterMap,TRANSFORM_TEX(i.uv.zw,_ScatterMap)).rg*protect;
            half3 diffuse=c.rgb*(1-surface.specular);
            Light main=GetMainLight(input.shadowCoord,input.positionWS,input.shadowMask);
            color.rgb+=ScatterLight(main,n,diffuse,scatter);
            #if defined(_ADDITIONAL_LIGHTS)
            uint count=GetAdditionalLightsCount();
            LIGHT_LOOP_BEGIN(count)
                Light light=GetAdditionalLight(lightIndex,input.positionWS,input.shadowMask);
                color.rgb+=ScatterLight(light,n,diffuse,scatter);
            LIGHT_LOOP_END
            #endif
            color.rgb=MixFog(max(color.rgb,0),i.fog); return color;
        }
        ENDHLSL
        Pass
        {
            Name "ForwardLit" Tags {"LightMode"="UniversalForwardOnly"}
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #pragma multi_compile_fog
            #pragma multi_compile _ LIGHTMAP_ON
            #pragma multi_compile _ DIRLIGHTMAP_COMBINED
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile _ LIGHTMAP_SHADOW_MIXING
            #pragma multi_compile _ SHADOWS_SHADOWMASK
            ENDHLSL
        }
        Pass
        {
            Name "ShadowCaster" Tags {"LightMode"="ShadowCaster"} ColorMask 0 ZWrite On
            HLSLPROGRAM
            #pragma vertex ShadowVert
            #pragma fragment ShadowFrag
            #pragma multi_compile_instancing
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            float3 _LightDirection; float3 _LightPosition;
            Varyings ShadowVert(Attributes v)
            {
                Varyings o=Vert(v); float3 dir=_LightDirection;
                #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
                dir=normalize(_LightPosition-o.positionWS);
                #endif
                o.positionCS=TransformWorldToHClip(ApplyShadowBias(o.positionWS,o.normalWS,dir));
                o.positionCS=ApplyShadowClamping(o.positionCS); return o;
            }
            half4 ShadowFrag(Varyings i):SV_Target{return 0;}
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly" Tags {"LightMode"="DepthOnly"} ColorMask R ZWrite On
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment DepthFrag
            #pragma multi_compile_instancing
            half4 DepthFrag(Varyings i):SV_Target{return i.positionCS.z;}
            ENDHLSL
        }
        Pass
        {
            Name "Meta" Tags {"LightMode"="Meta"} Cull Off
            HLSLPROGRAM
            #pragma vertex MetaVert
            #pragma fragment MetaFrag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/MetaInput.hlsl"
            Varyings MetaVert(Attributes v){Varyings o=Vert(v);o.positionCS=UnityMetaVertexPosition(v.positionOS.xyz,v.uv1,v.uv1,unity_LightmapST,unity_DynamicLightmapST);return o;}
            half4 MetaFrag(Varyings i):SV_Target{MetaInput m=(MetaInput)0;m.Albedo=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,TRANSFORM_TEX(i.uv.zw,_MainTex)).rgb*_Color.rgb;return MetaFragment(m);}
            ENDHLSL
        }
    }
    Fallback Off
}
