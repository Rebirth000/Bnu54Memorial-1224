Shader "Memorial/URP/Alpha Mask"
{
    Properties { _MainTex("Base RGB",2D)="white"{} _AlphaMask("Mask A",2D)="white"{} }
    SubShader
    {
        Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent"}
        Pass
        {
            Tags {"LightMode"="UniversalForward"}
            Blend SrcAlpha OneMinusSrcAlpha ZWrite On
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            TEXTURE2D(_MainTex);SAMPLER(sampler_MainTex);TEXTURE2D(_AlphaMask);SAMPLER(sampler_AlphaMask);
            CBUFFER_START(UnityPerMaterial) float4 _MainTex_ST,_AlphaMask_ST; CBUFFER_END
            struct A{float4 p:POSITION;float3 n:NORMAL;float2 uv:TEXCOORD0;UNITY_VERTEX_INPUT_INSTANCE_ID};
            struct V{float4 p:SV_POSITION;float3 ws:TEXCOORD0;half3 n:TEXCOORD1;float2 uv:TEXCOORD2;half fog:TEXCOORD3;UNITY_VERTEX_OUTPUT_STEREO};
            V vert(A i){V o;UNITY_SETUP_INSTANCE_ID(i);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);o.ws=TransformObjectToWorld(i.p.xyz);o.p=TransformWorldToHClip(o.ws);o.n=TransformObjectToWorldNormal(i.n);o.uv=i.uv;o.fog=ComputeFogFactor(o.p.z);return o;}
            half4 frag(V i):SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                half4 c=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,TRANSFORM_TEX(i.uv,_MainTex));
                c.a=SAMPLE_TEXTURE2D(_AlphaMask,sampler_AlphaMask,TRANSFORM_TEX(i.uv,_AlphaMask)).a;clip(c.a-0.001);
                half3 n=normalize(i.n);Light l=GetMainLight(TransformWorldToShadowCoord(i.ws));
                half3 lighting=l.color*saturate(dot(n,l.direction))*l.shadowAttenuation*l.distanceAttenuation;
                #if defined(_ADDITIONAL_LIGHTS)
                uint count=GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(count)
                    Light extra=GetAdditionalLight(lightIndex,i.ws,half4(1,1,1,1));
                    lighting+=extra.color*saturate(dot(n,extra.direction))*extra.shadowAttenuation*extra.distanceAttenuation;
                LIGHT_LOOP_END
                #endif
                c.rgb=MixFog(c.rgb*lighting,i.fog);return c;
            }
            ENDHLSL
        }
    }
    Fallback Off
}
