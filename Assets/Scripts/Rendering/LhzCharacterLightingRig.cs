using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Bnu54Memorial.Rendering
{
    /// <summary>Per-character lighting without changing the room's RenderSettings.</summary>
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public sealed class LhzCharacterLightingRig : MonoBehaviour
    {
        [SerializeField] private Transform characterRoot;
        [SerializeField] private Renderer[] targetRenderers = Array.Empty<Renderer>();
        [SerializeField, Range(1, 7)] private int renderingLayerIndex = 1;
        [SerializeField] private Color referenceAmbient = new Color(0.5f, 0.5f, 0.5f, 1f);
        [SerializeField] private Cubemap referenceReflection;
        [SerializeField] private Vector4 reflectionDecode = new Vector4(1f, 1f, 0f, 0f);
        [SerializeField, HideInInspector] private uint[] previousLayers;
        [SerializeField, HideInInspector] private LightProbeUsage[] previousLightProbes;
        [SerializeField, HideInInspector] private ReflectionProbeUsage[] previousReflectionProbes;

        private MaterialPropertyBlock[] previousBlocks;
        private readonly SphericalHarmonicsL2[] ambient = new SphericalHarmonicsL2[1];
        private readonly Vector4[] unoccluded = { Vector4.one };
        private MaterialPropertyBlock block;
        private bool applied;

        public void Configure(Transform root, Cubemap reflection, Vector4 decode)
        {
            Restore();
            characterRoot = root;
            targetRenderers = root.GetComponentsInChildren<Renderer>(true);
            referenceReflection = reflection;
            reflectionDecode = decode;
            previousLayers = new uint[targetRenderers.Length];
            previousLightProbes = new LightProbeUsage[targetRenderers.Length];
            previousReflectionProbes = new ReflectionProbeUsage[targetRenderers.Length];
            for (int i = 0; i < targetRenderers.Length; ++i)
            {
                previousLayers[i] = targetRenderers[i].renderingLayerMask;
                previousLightProbes[i] = targetRenderers[i].lightProbeUsage;
                previousReflectionProbes[i] = targetRenderers[i].reflectionProbeUsage;
            }
            Apply();
        }

        private void OnEnable() => Apply();
        private void OnValidate() => Apply();
        private void OnDisable() => Restore();

        [ContextMenu("Apply Character Lighting")]
        public void Apply()
        {
            if (!isActiveAndEnabled || characterRoot == null || targetRenderers == null)
                return;

            uint mask = 1u << renderingLayerIndex;
            if (!applied)
            {
                previousBlocks = new MaterialPropertyBlock[targetRenderers.Length];
                for (int i = 0; i < targetRenderers.Length; ++i)
                {
                    if (targetRenderers[i] == null) continue;
                    previousBlocks[i] = new MaterialPropertyBlock();
                    targetRenderers[i].GetPropertyBlock(previousBlocks[i]);
                }
            }

            ambient[0].Clear();
            ambient[0].AddAmbientLight(referenceAmbient.linear);
            if (block == null) block = new MaterialPropertyBlock();
            Vector3 center = characterRoot.position;
            Vector4 boxMin = new Vector4(center.x - 50f, center.y - 50f, center.z - 50f, 0f);
            Vector4 boxMax = new Vector4(center.x + 50f, center.y + 50f, center.z + 50f, 1f);
            for (int i = 0; i < targetRenderers.Length; ++i)
            {
                Renderer renderer = targetRenderers[i];
                if (renderer == null) continue;
                renderer.renderingLayerMask = mask;
                renderer.lightProbeUsage = LightProbeUsage.CustomProvided;
                renderer.reflectionProbeUsage = ReflectionProbeUsage.Simple;
                renderer.GetPropertyBlock(block);
                block.CopySHCoefficientArraysFrom(ambient);
                block.CopyProbeOcclusionArrayFrom(unoccluded);
                if (referenceReflection != null)
                {
                    block.SetTexture("unity_SpecCube0", referenceReflection);
                    block.SetTexture("unity_SpecCube1", referenceReflection);
                    block.SetVector("unity_SpecCube0_HDR", reflectionDecode);
                    block.SetVector("unity_SpecCube1_HDR", reflectionDecode);
                    block.SetVector("unity_SpecCube0_BoxMin", boxMin);
                    // Positive importance selects the first probe exclusively.
                    boxMin.w = 1f;
                    block.SetVector("unity_SpecCube1_BoxMin", boxMin);
                    boxMin.w = 0f;
                    block.SetVector("unity_SpecCube0_BoxMax", boxMax);
                    block.SetVector("unity_SpecCube1_BoxMax", boxMax);
                    // w=0 disables room-dependent box projection.
                    block.SetVector("unity_SpecCube0_ProbePosition", Vector4.zero);
                    block.SetVector("unity_SpecCube1_ProbePosition", Vector4.zero);
                    block.SetVector("unity_SpecCube0_Rotation", new Vector4(0f, 0f, 0f, 1f));
                    block.SetVector("unity_SpecCube1_Rotation", new Vector4(0f, 0f, 0f, 1f));
                }
                renderer.SetPropertyBlock(block);
                block.Clear();
            }

            foreach (Light light in GetComponentsInChildren<Light>(true))
            {
                UniversalAdditionalLightData data = light.GetComponent<UniversalAdditionalLightData>();
                if (data != null && (uint)data.renderingLayers != mask)
                    data.renderingLayers = mask;
            }
            applied = true;
        }

        private void Restore()
        {
            if (!applied || targetRenderers == null) return;
            for (int i = 0; i < targetRenderers.Length; ++i)
            {
                Renderer renderer = targetRenderers[i];
                if (renderer == null) continue;
                if (previousLayers != null && i < previousLayers.Length)
                    renderer.renderingLayerMask = previousLayers[i];
                if (previousLightProbes != null && i < previousLightProbes.Length)
                    renderer.lightProbeUsage = previousLightProbes[i];
                if (previousReflectionProbes != null && i < previousReflectionProbes.Length)
                    renderer.reflectionProbeUsage = previousReflectionProbes[i];
                if (previousBlocks != null && i < previousBlocks.Length)
                    renderer.SetPropertyBlock(previousBlocks[i]);
            }
            applied = false;
            previousBlocks = null;
        }
    }
}
