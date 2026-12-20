// URP adaptation for this project's legacy Tree Creator assets.
// Tree bending/squashing follows Unity 6000.3's TerrainEngine.cginc.
Shader "Memorial/URP/Tree Creator"
{
    Properties
    {
        [MainTexture] _MainTex("Albedo atlas", 2D) = "white" {}
        [MainColor] _Color("Tint", Color) = (1,1,1,1)
        _BumpMap("Normal", 2D) = "bump" {}
        _BumpSpecMap("Packed normal/specular atlas", 2D) = "bump" {}
        _TranslucencyMap("Translucency/gloss atlas", 2D) = "white" {}
        _SpecColor("Specular", Color) = (0.2,0.2,0.2,1)
        _Shininess("Smoothness", Range(0,1)) = 0.2
        _Cutoff("Leaf alpha cutoff", Range(0,1)) = 0.5
        _TranslucencyColor("Leaf transmission tint", Color) = (0.73,0.85,0.41,1)
        _TranslucencyViewDependency("View dependent transmission", Range(0,1)) = 0.7
        _ShadowStrength("Shadow strength", Range(0,1)) = 1
        [HideInInspector] _IsLeaf("Leaf", Float) = 0
        [HideInInspector] _Optimized("Packed atlas", Float) = 0
        [HideInInspector] _Cull("Cull", Float) = 2
        [HideInInspector] _TreeInstanceColor("Tree tint", Color) = (1,1,1,1)
        [HideInInspector] _TreeInstanceScale("Tree scale", Vector) = (1,1,1,1)
        [HideInInspector] _SquashAmount("Tree squash", Float) = 1
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="TransparentCutout" "Queue"="AlphaTest" }
        Cull [_Cull]
        HLSLINCLUDE
        #define _SPECULAR_SETUP 1
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
        TEXTURE2D(_BumpMap); SAMPLER(sampler_BumpMap);
        TEXTURE2D(_BumpSpecMap); SAMPLER(sampler_BumpSpecMap);
        TEXTURE2D(_TranslucencyMap); SAMPLER(sampler_TranslucencyMap);
        CBUFFER_START(UnityPerMaterial)
            float4 _MainTex_ST;
            half4 _Color, _SpecColor, _TranslucencyColor, _TreeInstanceColor;
            float4 _TreeInstanceScale;
            float _SquashAmount;
            half _Shininess, _Cutoff, _TranslucencyViewDependency, _ShadowStrength;
            half _IsLeaf, _Optimized, _Cull;
        CBUFFER_END
        float4 _Wind;
        float4 _MemorialTreeWind;
        float4 _SquashPlaneNormal;
        float3 _LightDirection, _LightPosition;
        struct TreeInput
        {
            float4 positionOS : POSITION;
            float3 normalOS : NORMAL;
            float4 tangentOS : TANGENT;
            half4 color : COLOR;
            float2 uv : TEXCOORD0;
            float2 anim : TEXCOORD1;
            UNITY_VERTEX_INPUT_INSTANCE_ID
        };
        struct TreeOutput
        {
            float4 positionCS : SV_POSITION;
            float2 uv : TEXCOORD0;
            float3 positionWS : TEXCOORD1;
            half3 normalWS : TEXCOORD2;
            half4 tangentWS : TEXCOORD3;
            half ao : TEXCOORD4;
            half fog : TEXCOORD5;
            UNITY_VERTEX_INPUT_INSTANCE_ID
            UNITY_VERTEX_OUTPUT_STEREO
        };
        float4 TreeTriangle(float4 x)
        {
            x = abs(frac(x + 0.5) * 2.0 - 1.0);
            return x*x*(3.0-2.0*x);
        }
        void TreeDeform(inout TreeInput v)
        {
            if (_IsLeaf > 0.5 && abs(v.tangentOS.w) < 0.5)
            {
                float3 rightOS = TransformWorldToObjectDir(UNITY_MATRIX_I_V._m00_m10_m20, false);
                float3 upOS = TransformWorldToObjectDir(UNITY_MATRIX_I_V._m01_m11_m21, false);
                v.positionOS.xyz += rightOS*v.normalOS.x + upOS*v.normalOS.y;
                v.normalOS = -TransformWorldToObjectDir(UNITY_MATRIX_I_V._m02_m12_m22);
                v.tangentOS = float4(normalize(rightOS),-1);
            }
            v.positionOS.xyz *= _TreeInstanceScale.xyz;
            // Terrain mesh-LOD instances do not receive Tree Creator's native
            // per-instance wind block. Use the scene WindZone driver in that case.
            float4 wind = _Wind;
            if(dot(abs(wind),float4(1,1,1,1)) < 0.00001)
                wind = float4(TransformWorldToObjectDir(_MemorialTreeWind.xyz,false),_MemorialTreeWind.w);
            float4 a = float4(v.color.xy,v.anim.xy);
            float objectPhase = dot(GetObjectToWorldMatrix()._m03_m13_m23,float3(1,1,1));
            float branchPhase = objectPhase + a.x;
            float vertexPhase = dot(v.positionOS.xyz,float3(a.y+branchPhase,a.y+branchPhase,a.y+branchPhase));
            float2 wavesIn = _Time.yy + float2(vertexPhase,branchPhase);
            float4 waves = frac(wavesIn.xxyy * float4(1.975,0.793,0.375,0.193))*2.0-1.0;
            waves = TreeTriangle(waves);
            float2 sum = waves.xz + waves.yw;
            float3 bend = a.y*0.1*v.normalOS;
            bend.y = a.w*0.3;
            v.positionOS.xyz += ((sum.xyx*bend)+(wind.xyz*sum.y*a.w))*wind.w;
            v.positionOS.xyz += a.z*wind.xyz;
            float3 projected = v.positionOS.xyz-(dot(_SquashPlaneNormal.xyz,v.positionOS.xyz)+_SquashPlaneNormal.w)*_SquashPlaneNormal.xyz;
            v.positionOS.xyz=lerp(projected,v.positionOS.xyz,_SquashAmount);
        }
        TreeOutput TreeVertex(TreeInput v)
        {
            TreeOutput o=(TreeOutput)0;
            UNITY_SETUP_INSTANCE_ID(v);
            UNITY_TRANSFER_INSTANCE_ID(v,o);
            UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
            TreeDeform(v);
            VertexPositionInputs p=GetVertexPositionInputs(v.positionOS.xyz);
            VertexNormalInputs n=GetVertexNormalInputs(v.normalOS,v.tangentOS);
            o.positionCS=p.positionCS; o.positionWS=p.positionWS;
            o.normalWS=n.normalWS;
            o.tangentWS=half4(n.tangentWS,v.tangentOS.w*GetOddNegativeScale());
            o.uv=TRANSFORM_TEX(v.uv,_MainTex);
            o.ao=v.color.a;
            o.fog=ComputeFogFactor(o.positionCS.z);
            return o;
        }
        void TreeClip(float2 uv)
        {
            if(_IsLeaf>0.5)clip(SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv).a*_Color.a-_Cutoff);
        }
        TreeOutput TreeShadowVertex(TreeInput v)
        {
            TreeOutput o=TreeVertex(v);
            float3 lightDir=_LightDirection;
            #if _CASTING_PUNCTUAL_LIGHT_SHADOW
                lightDir=normalize(_LightPosition-o.positionWS);
            #endif
            o.positionCS=TransformWorldToHClip(ApplyShadowBias(o.positionWS,normalize(o.normalWS),lightDir));
            #if UNITY_REVERSED_Z
                o.positionCS.z=min(o.positionCS.z,UNITY_NEAR_CLIP_VALUE);
            #else
                o.positionCS.z=max(o.positionCS.z,UNITY_NEAR_CLIP_VALUE);
            #endif
            return o;
        }
        half4 TreeDepthFragment(TreeOutput i):SV_Target { TreeClip(i.uv); return 0; }
        // Preserve Tree Creator's Blinn-Phong/TreeLeaf response for packed atlases.
        // Their R and A channels describe an exponent and gloss, not PBR F0/smoothness.
        half3 TreeLegacyDirect(half3 albedo, half3 normal, half3 viewDir,
            half exponent, half gloss, half transmission, Light light, bool mainLight)
        {
            half3 halfDir=SafeNormalize(light.direction+viewDir);
            half spec=pow(saturate(dot(normal,halfDir)),max(exponent*128.0,0.0001))*gloss;
            half nl=dot(normal,light.direction);
            if(_IsLeaf>0.5)
            {
                half back=lerp(saturate(-nl),saturate(dot(viewDir,-light.direction)),_TranslucencyViewDependency);
                half3 response=albedo*(max(0,nl*0.6+0.4)+2*back*transmission*_TranslucencyColor.rgb);
                half shadow=mainLight?lerp(1,light.shadowAttenuation,_ShadowStrength):light.shadowAttenuation;
                return (response*light.color+spec)*light.distanceAttenuation*shadow;
            }
            return (albedo*saturate(nl)+_SpecColor.rgb*spec)*light.color
                *light.distanceAttenuation*light.shadowAttenuation;
        }
        half3 TreeLegacyLighting(TreeOutput i, half3 normal, half3 albedo, half exponent, half4 translucencyGloss)
        {
            half3 viewDir=GetWorldSpaceNormalizeViewDir(i.positionWS);
            half gloss=translucencyGloss.a*_Color.r;
            half3 result=albedo*SampleSH(normal);
            Light mainLight=GetMainLight(TransformWorldToShadowCoord(i.positionWS));
            #ifdef _LIGHT_LAYERS
            if(IsMatchingLightLayer(mainLight.layerMask,GetMeshRenderingLayer()))
            #endif
                result+=TreeLegacyDirect(albedo,normal,viewDir,exponent,gloss,translucencyGloss.b,mainLight,true);
            // The original optimized leaf surface shader uses noforwardadd.
            #ifdef _ADDITIONAL_LIGHTS
            if(_IsLeaf<0.5)
            {
                uint count=GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(count)
                    Light light=GetAdditionalLight(lightIndex,i.positionWS,half4(1,1,1,1));
                    #ifdef _LIGHT_LAYERS
                    if(IsMatchingLightLayer(light.layerMask,GetMeshRenderingLayer()))
                    #endif
                        result+=TreeLegacyDirect(albedo,normal,viewDir,exponent,gloss,0,light,false);
                LIGHT_LOOP_END
            }
            #endif
            return result;
        }
        half4 TreeFragment(TreeOutput i, FRONT_FACE_TYPE face:FRONT_FACE_SEMANTIC):SV_Target
        {
            UNITY_SETUP_INSTANCE_ID(i);
            UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
            half4 albedo=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv)*_Color*_TreeInstanceColor;
            TreeClip(i.uv);
            half4 packed=SAMPLE_TEXTURE2D(_BumpSpecMap,sampler_BumpSpecMap,i.uv);
            // Tree Creator atlases store normal X/Y in A/G; R is a specular exponent.
            half3 normalTS=_Optimized>0.5?UnpackNormalAG(packed):UnpackNormal(SAMPLE_TEXTURE2D(_BumpMap,sampler_BumpMap,i.uv));
            half3 normal=normalize(i.normalWS);
            if(_IsLeaf>0.5)normal*=IS_FRONT_VFACE(face,1,-1);
            half3 bitangent=cross(normal,i.tangentWS.xyz)*i.tangentWS.w;
            normal=normalize(TransformTangentToWorld(normalTS,half3x3(i.tangentWS.xyz,bitangent,normal)));
            if(_Optimized>0.5)
            {
                half4 translucencyGloss=SAMPLE_TEXTURE2D(_TranslucencyMap,sampler_TranslucencyMap,i.uv);
                half3 lit=TreeLegacyLighting(i,normal,albedo.rgb*saturate(i.ao),packed.r,translucencyGloss);
                return half4(MixFog(lit,i.fog),1);
            }
            InputData input=(InputData)0;
            input.positionWS=i.positionWS; input.positionCS=i.positionCS;
            input.normalWS=normal; input.viewDirectionWS=GetWorldSpaceNormalizeViewDir(i.positionWS);
            input.shadowCoord=TransformWorldToShadowCoord(i.positionWS);
            input.bakedGI=SampleSH(normal);
            input.normalizedScreenSpaceUV=GetNormalizedScreenSpaceUV(i.positionCS);
            input.shadowMask=half4(1,1,1,1);
            SurfaceData s=(SurfaceData)0;
            // Legacy Tree Creator applies vertex AO to the lit base color itself.
            s.albedo=albedo.rgb*saturate(i.ao); s.alpha=1;
            s.specular=_SpecColor.rgb;
            s.smoothness=_Optimized>0.5?SAMPLE_TEXTURE2D(_TranslucencyMap,sampler_TranslucencyMap,i.uv).a:_Shininess;
            s.normalTS=normalTS;s.occlusion=1;
            if(_IsLeaf>0.5)
            {
                Light l=GetMainLight(input.shadowCoord);
                #ifdef _LIGHT_LAYERS
                if(IsMatchingLightLayer(l.layerMask,GetMeshRenderingLayer()))
                #endif
                {
                    half transmission=SAMPLE_TEXTURE2D(_TranslucencyMap,sampler_TranslucencyMap,i.uv).b;
                    half back=lerp(saturate(-dot(normal,l.direction)),saturate(dot(input.viewDirectionWS,-l.direction)),_TranslucencyViewDependency);
                    s.emission=s.albedo*_TranslucencyColor.rgb*transmission*back*l.color*lerp(1,l.shadowAttenuation,_ShadowStrength);
                }
            }
            half4 color=UniversalFragmentPBR(input,s);
            color.rgb=MixFog(color.rgb,i.fog);
            return color;
        }
        ENDHLSL
        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex TreeVertex
            #pragma fragment TreeFragment
            #pragma multi_compile_instancing
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _LIGHT_LAYERS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            ENDHLSL
        }
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ZWrite On ZTest LEqual ColorMask 0
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex TreeShadowVertex
            #pragma fragment TreeDepthFragment
            #pragma multi_compile_instancing
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode"="DepthOnly" }
            ZWrite On ColorMask R
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex TreeVertex
            #pragma fragment TreeDepthFragment
            #pragma multi_compile_instancing
            ENDHLSL
        }
    }
    FallBack Off
}
