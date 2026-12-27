Shader "Memorial/URP/Portrait Short Hair"
{
    Properties
    {
        [MainTexture][NoScaleOffset] _DiffuseMap("Hair color and opacity", 2D) = "white" {}
        [Normal][NoScaleOffset] _NormalMap("Strand normal", 2D) = "bump" {}
        [NoScaleOffset] _IDMap("Strand ID", 2D) = "gray" {}
        [NoScaleOffset] _RootMap("Root to tip", 2D) = "gray" {}
        [NoScaleOffset] _MaskMap("Smoothness (A)", 2D) = "white" {}
        [NoScaleOffset] _FlowMap("Tangent direction (RG)", 2D) = "gray" {}
        [Header(Layer)]
        [HideInInspector] _SrcBlend("Source blend", Float) = 5
        [HideInInspector] _DstBlend("Destination blend", Float) = 10
        [HideInInspector] _ZWrite("Depth", Float) = 0
        [Toggle(_MF9_CAP)] _Cap("Undercoat", Float) = 0
        _OffsetMeters("Surface offset (m)", Range(0,.003)) = .001
        _RoughBias("Opacity filter bias", Range(-1,2)) = .22
        [Header(Depth coverage)]
        _CoreCut("Core cutoff", Range(.1,1)) = .70
        _TipTrim("Tip falloff", Range(0,1)) = .64
        _ThinTrim("Wisps", Range(0,1)) = .50
        _GrazingTrim("Edge falloff", Range(0,1)) = .3
        _CrownCut("Outer clipping", Range(0,1)) = .3
        _ShadowClip("Shadow cutoff", Range(0,1)) = .75
        [Header(Transparent fibers)]
        _StrandOpacity("Strand opacity", Range(0,1)) = .52
        _EdgeFade("Tip opacity", Range(0,1)) = .52
        _Fringe("Silhouette opacity", Range(0,1)) = .70
        _CrownFade("Outer thinning", Range(0,1)) = .5
        _FuzzLift("Wisp lift", Range(0,.006)) = .001
        _Falloff("Tip translucency", Range(.6,1.8)) = 1
        _FiberWeight("Fine hairs", Range(0,1)) = .45
        [Header(Undercoat)]
        _UnderFade("Undercoat softness", Range(0,1)) = .7
        _CapMip("Undercoat footprint", Range(2,7)) = 5
        _CapCurve("Edge shape", Range(-.3,.3)) = 0
        _FineRake("Fine roots", Range(0,2)) = 1
        _Taper("Root transition (mm)", Range(3,26)) = 12
        _CombScale("Fine strand scale", Range(1,9)) = 4
        _CombWeight("Root coverage", Range(0,1)) = .28
        [Header(Fiber lighting)]
        _BaseEnergy("Base light", Range(0,.025)) = .0056
        _DiffuseStrength("Fiber contrast", Range(0,1)) = .25
        _TextureWeight("ID contrast", Range(0,1)) = .66
        _RootDepth("Root darkening", Range(0,.8)) = .22
        _Variation("Strand variation", Range(0,1)) = .26
        _Rim("Grazing scatter", Range(0,.1)) = .026
        _SoftRim("Rim width", Range(1,8)) = 3
        [Header(Specular response)]
        _Gloss("Fiber sheen", Range(0,.1)) = .023
        _KeyMix("Direct sheen", Range(0,1)) = .38
        _Shade("Shadow reflection", Range(0,1)) = .4
        _Shift("Fiber tilt", Range(-.25,.25)) = .016
        _ViewWidth("Environment lobe", Range(2,96)) = 34
        _LightWidth("Key lobe", Range(2,96)) = 22
        _HighlightWidth("Environment focus", Range(0,1)) = .40
        _LightBalance("Fill-side sheen", Range(0,2)) = .8
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Cull Off

        HLSLINCLUDE
        // Same skinned cards for the depth-writing body and the transparent fringe.
        // The undercoat uses the original scalp mesh. Its coverage is independent
        // of the depth pass so that skin is visible only at the intended hairline.
        #define _ALPHATEST_ON 1
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/GlobalSamplers.hlsl"

        CBUFFER_START(UnityPerMaterial)
            half _Cap, _StrandOpacity, _EdgeFade, _Fringe;
            half _UnderFade, _CapMip, _BaseEnergy, _DiffuseStrength;
            half _Gloss, _Rim, _ViewWidth, _LightWidth;
            half _Shift, _Variation, _KeyMix, _RootDepth;
            half _CoreCut, _TipTrim, _ThinTrim, _RoughBias;
            half _Shade, _SoftRim, _GrazingTrim, _ShadowClip;
            half _ZWrite, _TextureWeight, _FiberWeight, _HighlightWidth;
            half _FineRake, _CapCurve, _Falloff, _CrownFade;
            half _CrownCut, _Taper, _CombScale, _CombWeight;
            half _LightBalance;
            float _OffsetMeters, _FuzzLift;
        CBUFFER_END
        TEXTURE2D(_DiffuseMap);
        TEXTURE2D(_NormalMap);
        TEXTURE2D(_IDMap);
        TEXTURE2D(_RootMap);
        TEXTURE2D(_MaskMap);
        TEXTURE2D(_FlowMap);

        struct HairInput
        {
            float4 position : POSITION;
            half3 normal : NORMAL;
            half4 tangent : TANGENT;
            half4 color : COLOR;
            float2 uv : TEXCOORD0;
            #if defined(_MF9_CAP)
                float2 comb : TEXCOORD1; // Perimeter distance and cross-strand coordinate in metres.
            #endif
            UNITY_VERTEX_INPUT_INSTANCE_ID
        };

        // Vertex R is proximity to the cap, G is the density of this card.
        // B tapers the lift of each wisp. White leaves the original offset alone.
        float3 LayerPosition(HairInput v)
        {
            half2 loose = 1.0h - v.color.rg;
            return v.position.xyz + v.normal * (_OffsetMeters + loose.x * loose.y * v.color.b * _FuzzLift);
        }

        half4 FiberSample(float2 uv)
        {
            return SAMPLE_TEXTURE2D_BIAS(_DiffuseMap, sampler_TrilinearClamp, uv, _RoughBias);
        }

        // The atlas contains three rows of progressively sparser hair cards.
        // Exclude their exposed tips from the depth buffer. The fringe pass
        // composites them in color, including on targets without MSAA.
        half CoreCoverage(half opacity, half root, half tip, half grazing, half outside, float v)
        {
            half density = opacity - _TipTrim * tip - .12h * (1.0h - smoothstep(0.0h, .16h, root));
            density -= _ThinTrim * (1.0h - smoothstep(.32h, .72h, v));
            density -= _GrazingTrim * grazing * grazing + _CrownCut * outside;
            return OutputAlpha(AlphaDiscard(density, _CoreCut), false);
        }

        struct DepthVaryings
        {
            float4 positionCS : SV_POSITION;
            float2 uv : TEXCOORD0;
            half3 normalWS : TEXCOORD1;
            half2 surface : TEXCOORD2;
            UNITY_VERTEX_INPUT_INSTANCE_ID
            UNITY_VERTEX_OUTPUT_STEREO
        };

        DepthVaryings DepthVert(HairInput v)
        {
            DepthVaryings o = (DepthVaryings)0;
            UNITY_SETUP_INSTANCE_ID(v);
            UNITY_TRANSFER_INSTANCE_ID(v, o);
            UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
            VertexPositionInputs pos = GetVertexPositionInputs(LayerPosition(v));
            o.positionCS = pos.positionCS;
            o.normalWS = TransformObjectToWorldNormal(v.normal);
            o.uv = v.uv;
            o.surface = half2(dot(o.normalWS, GetWorldSpaceNormalizeViewDir(pos.positionWS)), 1.0h - v.color.r);
            return o;
        }

        half DepthCoverage(DepthVaryings i)
        {
            clip(_ZWrite - .5h);
            half root = SAMPLE_TEXTURE2D(_RootMap, sampler_TrilinearClamp, i.uv).r;
            return CoreCoverage(FiberSample(i.uv).a, root, smoothstep(.62h, 1.0h, root),
                1.0h - saturate(abs(i.surface.x)), i.surface.y, i.uv.y);
        }
        ENDHLSL

        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForwardOnly" }
            Blend [_SrcBlend] [_DstBlend], One OneMinusSrcAlpha
            ZWrite [_ZWrite]
            AlphaToMask [_ZWrite]
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma shader_feature_local _MF9_CAP
            #pragma multi_compile _ _LIGHT_LAYERS
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_instancing
            #pragma instancing_options renderinglayer
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/RenderingLayers.hlsl"

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                half3 ambient : TEXCOORD1;
                half4 direct : TEXCOORD2; // RGB irradiance and main light fraction.
                #if defined(_MF9_CAP)
                    float2 comb : TEXCOORD3;
                #else
                    half4 angles : TEXCOORD3;
                    half2 crossAngles : TEXCOORD4;
                #endif
                half3 surface : TEXCOORD5; // Fog, distance from cap, directional sheen balance.
                #if defined(MAIN_LIGHT_CALCULATE_SHADOWS)
                    float3 positionWS : TEXCOORD6;
                #endif
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            // Evaluate the light list at the vertices to keep the transparent
            // overdraw affordable. Layers exclude lights meant for other actors.
            void Accumulate(Light l, uint layers, half3 n, inout half3 direct, inout half3 weighted)
            {
                #if defined(_LIGHT_LAYERS)
                    if (!IsMatchingLightLayer(l.layerMask, layers)) return;
                #endif
                half nl = saturate((dot(n, l.direction) + .25h) * .8h);
                half3 contribution = l.color * (nl * l.distanceAttenuation);
                direct += contribution;
                weighted += l.direction * Luminance(contribution);
            }

            Varyings Vert(HairInput v)
            {
                Varyings o = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_TRANSFER_INSTANCE_ID(v, o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                VertexNormalInputs frame = GetVertexNormalInputs(v.normal, v.tangent);
                VertexPositionInputs pos = GetVertexPositionInputs(LayerPosition(v));
                half3 n = frame.normalWS;
                o.positionCS = pos.positionCS;
                o.uv = v.uv;
                o.ambient = max(0.0h, SampleSH(n));
                o.surface = half3(ComputeFogFactor(pos.positionCS.z), 1.0h - v.color.r, 0.0h);
                #if defined(MAIN_LIGHT_CALCULATE_SHADOWS)
                    o.positionWS = pos.positionWS;
                #endif
                half3 lightSum = 0, weighted = 0;
                uint layers = GetMeshRenderingLayer();
                Light mainLight = GetMainLight();
                Accumulate(mainLight, layers, n, lightSum, weighted);
                half keyLight = Luminance(lightSum);
                #if defined(_ADDITIONAL_LIGHTS_VERTEX) || defined(_ADDITIONAL_LIGHTS)
                    #if USE_CLUSTER_LIGHT_LOOP
                        InputData inputData = (InputData)0;
                        inputData.normalizedScreenSpaceUV = pos.positionNDC.xy / pos.positionNDC.w;
                        inputData.positionWS = pos.positionWS;
                        [loop] for (uint di = 0; di < min(URP_FP_DIRECTIONAL_LIGHTS_COUNT, MAX_VISIBLE_LIGHTS); di++)
                            Accumulate(GetAdditionalLight(di, pos.positionWS), layers, n, lightSum, weighted);
                    #endif
                    uint count = GetAdditionalLightsCount();
                    LIGHT_LOOP_BEGIN(count)
                        Accumulate(GetAdditionalLight(lightIndex, pos.positionWS), layers, n, lightSum, weighted);
                    LIGHT_LOOP_END
                #endif
                o.direct = half4(lightSum, keyLight / max(.001h, Luminance(lightSum)));
                #if defined(_MF9_CAP)
                    o.comb = v.comb;
                #else
                    // Resolve the lateral component of other lights relative to
                    // the main light. With one light the projection vanishes.
                    half2 side = half2(mainLight.direction.z, -mainLight.direction.x);
                    half fillSide = dot(weighted.xz, side);
                    half3 view = GetWorldSpaceNormalizeViewDir(pos.positionWS);
                    half3 reflection = reflect(-view, n);
                    half fillWeight = clamp(fillSide * 13.0h, -1.0h, 1.0h);
                    o.surface.z = saturate(keyLight * 8.0h) * fillWeight * dot(reflection.xz, side);
                    half3 h = SafeNormalize(view + SafeNormalize(weighted));
                    o.angles = half4(dot(view, frame.bitangentWS), dot(h, frame.bitangentWS), dot(n, view), dot(n, h));
                    o.crossAngles = half2(dot(view, frame.tangentWS), dot(h, frame.tangentWS));
                #endif
                return o;
            }

            // The undercoat supplies continuous coverage between cards. Only the
            // transition band borrows the ID texture for short, finer fibers.
            half CapOpacity(float2 uv, half fine, float2 comb)
            {
                half field = SAMPLE_TEXTURE2D_LOD(_DiffuseMap, sampler_TrilinearClamp, uv, _CapMip).a;
                half fill = smoothstep(.015h + _CapCurve, .999h, field);
                half density = lerp(fine, fill, _UnderFade);
                // UV1 is the metric distance to the scalp boundary and the
                // coordinate across the local comb direction of the cards.
                half fade = smoothstep(0.0, _Taper, comb.x * 1000.0);
                density = lerp(min(density, fade), fade, _CombWeight);
                float2 hairUV = float2(_CombScale * comb.y + .42, .71 + comb.x * 4.6);
                half detail = SAMPLE_TEXTURE2D_BIAS(_IDMap, sampler_TrilinearRepeat, hairUV, -.38).r - .5h;
                density += 4.0h * density * (1.0h - density) * _FineRake * detail * .74h;
                return saturate(max(density, fine * fade * smoothstep(.86h, .999h, field)));
            }

            void Frag(Varyings i, out half4 result : SV_Target0
                #ifdef _WRITE_RENDERING_LAYERS
                    , out uint outLayers : SV_Target1
                #endif
            )
            {
                UNITY_SETUP_INSTANCE_ID(i);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                half4 fiber = FiberSample(i.uv);
                half3 ambient = i.ambient;
                half3 key = i.direct.rgb;
                #if defined(MAIN_LIGHT_CALCULATE_SHADOWS)
                    half shadow = MainLightRealtimeShadow(TransformWorldToShadowCoord(i.positionWS));
                    key *= lerp(1.0h, shadow, i.direct.a);
                #endif
                half3 light = ambient + key;
                half alpha;
                half3 color;
                #if defined(_MF9_CAP)
                    alpha = CapOpacity(i.uv, fiber.a, i.comb);
                    color = (fiber.rgb * _DiffuseStrength + _BaseEnergy) * light;
                #else
                    half root = SAMPLE_TEXTURE2D(_RootMap, sampler_TrilinearClamp, i.uv).r;
                    half grazing = 1.0h - saturate(abs(i.angles.z));
                    // Slightly widen the specular footprint at grazing angles.
                    half microBias = .15h + .24h * grazing;
                    half id = SAMPLE_TEXTURE2D_BIAS(_IDMap, sampler_TrilinearClamp, i.uv, microBias).r - .5h;
                    half tips = smoothstep(.62h, 1.0h, root);
                    half outside = i.surface.y;

                    if (_ZWrite > .5h)
                    {
                        alpha = CoreCoverage(fiber.a, root, tips, grazing, outside, i.uv.y);
                    }
                    else
                    {
                        half detail = clamp(id * 1.8h, -.8h, .8h);
                        half coverage = pow(saturate(fiber.a), _Falloff) * _StrandOpacity;
                        alpha = coverage * lerp(1.0h, _EdgeFade, tips) * lerp(1.0h, _Fringe, grazing * grazing);
                        alpha *= 1.0h + _FiberWeight * detail * (.42h + .58h * tips);
                        alpha *= 1.0h - _CrownFade * outside * lerp(.62h, 1.0h, grazing);
                    }

                    // Longitudinal highlights follow the skinned strand frame.
                    // A broad light response and a narrower reflection soften clumps.
                    half glossMap = SAMPLE_TEXTURE2D(_MaskMap, sampler_TrilinearClamp, i.uv).a;
                    half nx = UnpackNormal(SAMPLE_TEXTURE2D_BIAS(_NormalMap, sampler_TrilinearClamp, i.uv, microBias)).x;
                    half2 flow = 2.0h * SAMPLE_TEXTURE2D(_FlowMap, sampler_TrilinearClamp, i.uv).rg - 1.0h;
                    half2 along = -i.angles.xy * flow.g - i.crossAngles * flow.r;
                    half2 tilted = along + _Shift * i.angles.zw + _Variation * (id * .11h + nx * .075h);
                    half sharpness = .6h + .8h * glossMap;
                    half2 lobes = exp2(-tilted * tilted * half2(_ViewWidth, _LightWidth) * sharpness);
                    half focus = exp2(-abs(tilted.x) * sqrt(_ViewWidth) * 1.38h);
                    lobes.x = lerp(lobes.x, focus, _HighlightWidth);
                    half lit = saturate(Luminance(key) * 1.65h);
                    half3 reflection = ambient * 2.2h * lobes.x * lerp(_Shade, 1.0h, lit);
                    half3 sheen = lerp(reflection, key * 1.45h * lobes.y, _KeyMix);
                    half ao = lerp(1.0h - _RootDepth, 1.0h, smoothstep(.03h, .38h, root));
                    half variance = max(.26h, 1.0h + _TextureWeight * (1.78h * id + nx * .58h));
                    half3 pigment = (_BaseEnergy + fiber.rgb * half3(.90h, .96h, 1.04h) * _DiffuseStrength) * light;
                    half3 rim = _Rim * ambient * pow(grazing, _SoftRim);
                    half3 scatter = (sheen * _Gloss + rim) * half3(.98h, .975h, 1.045h);
                    half balance = _LightBalance * i.surface.z;
                    scatter *= max(.25h, 1.0h + balance);
                    pigment *= max(.65h, 1.0h + .23h * balance);
                    color = (pigment * lerp(1.0h, variance, .6h) + scatter * variance) * ao;
                #endif
                result = half4(MixFog(color, i.surface.x), saturate(alpha));
                #ifdef _WRITE_RENDERING_LAYERS
                    outLayers = EncodeMeshRenderingLayer();
                #endif
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ZWrite On
            ColorMask 0
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex ShadowVert
            #pragma fragment ShadowFrag
            #pragma multi_compile_instancing
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            float3 _LightDirection, _LightPosition;

            DepthVaryings ShadowVert(HairInput v)
            {
                DepthVaryings o = (DepthVaryings)0;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_TRANSFER_INSTANCE_ID(v, o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                float3 p = TransformObjectToWorld(LayerPosition(v));
                float3 n = TransformObjectToWorldNormal(v.normal);
                float3 l = _LightDirection;
                #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
                    l = normalize(_LightPosition - p);
                #endif
                o.uv = v.uv;
                o.positionCS = ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(p, n, l)));
                return o;
            }
            half4 ShadowFrag(DepthVaryings i) : SV_Target
            {
                clip(_ZWrite - .5h);
                clip(FiberSample(i.uv).a - _ShadowClip);
                return 0;
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R
            AlphaToMask [_ZWrite]
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex DepthVert
            #pragma fragment DepthFrag
            #pragma multi_compile_instancing
            float4 DepthFrag(DepthVaryings i) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                return float4(i.positionCS.z, 0, 0, DepthCoverage(i));
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormalsOnly" }
            ZWrite On
            AlphaToMask [_ZWrite]
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex DepthVert
            #pragma fragment NormalsFrag
            #pragma multi_compile_instancing
            #pragma instancing_options renderinglayer
            #pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/RenderingLayers.hlsl"
            void NormalsFrag(DepthVaryings i, out half4 normal : SV_Target0
                #ifdef _WRITE_RENDERING_LAYERS
                    , out uint outLayers : SV_Target1
                #endif
            )
            {
                UNITY_SETUP_INSTANCE_ID(i);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                half a = DepthCoverage(i);
                float3 n = NormalizeNormalPerPixel(i.normalWS);
                #ifdef _GBUFFER_NORMALS_OCT
                    n = PackFloat2To888(saturate(PackNormalOctQuadEncode(n) * .5 + .5));
                #endif
                normal = half4(n, a);
                #ifdef _WRITE_RENDERING_LAYERS
                    outLayers = EncodeMeshRenderingLayer();
                #endif
            }
            ENDHLSL
        }
    }
    FallBack Off
}
