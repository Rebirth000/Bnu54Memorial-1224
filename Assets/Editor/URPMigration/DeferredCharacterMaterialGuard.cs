using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Bnu54Memorial.EditorTools
{
    /// <summary>
    /// Keep explicitly deferred, embedded character materials on their original
    /// shaders when Unity's URP model importer regenerates its cached materials.
    /// Does not modify FBX files, importer settings, or external .mat assets.
    /// Remove entries only when the corresponding character is migrated.
    /// </summary>
    public sealed class DeferredCharacterMaterialGuard : AssetPostprocessor
    {
        const string Manifest = "Assets/Editor/URPMigration/DeferredCharacterMaterialShaders.json";
        static Dictionary<string, Dictionary<string, string>> entries;
        static DateTime manifestWriteTime;

        public override int GetPostprocessOrder() => 10000;
        public override uint GetVersion() => 3;

        void OnPostprocessMaterial(Material material) => RestoreMaterial(material);

        void OnPostprocessModel(GameObject root)
        {
            // ImportViaMaterialDescription can skip OnPostprocessMaterial.
            // The model callback runs after all generated renderer materials exist.
            foreach (var renderer in root.GetComponentsInChildren<Renderer>(true))
                foreach (var material in renderer.sharedMaterials)
                    if (material != null) RestoreMaterial(material);
        }

        void RestoreMaterial(Material material)
        {
            var writeTime = System.IO.File.GetLastWriteTimeUtc(Manifest);
            if (entries == null || writeTime != manifestWriteTime)
            {
                entries = Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, string>>>(
                    System.IO.File.ReadAllText(Manifest));
                manifestWriteTime = writeTime;
            }
            if (!entries.TryGetValue(assetPath, out var materials) ||
                !materials.TryGetValue(material.name, out var originalName)) return;
            var original = Shader.Find(originalName);
            if (original == null || material.shader == original) return;
            // These deferred embedded materials originally use Standard. Map
            // URP's renamed common fields back instead of losing their textures.
            if (originalName == "Standard" && material.shader != null &&
                material.shader.name == "Universal Render Pipeline/Lit")
            {
                Texture texture = material.GetTexture("_BaseMap");
                Vector2 scale = material.GetTextureScale("_BaseMap");
                Vector2 offset = material.GetTextureOffset("_BaseMap");
                Color color = material.GetColor("_BaseColor");
                float smoothness = material.GetFloat("_Smoothness");
                bool transparent = material.GetFloat("_Surface") > 0.5f;
                bool cutout = material.GetFloat("_AlphaClip") > 0.5f;
                bool premultiply = transparent && material.GetFloat("_Blend") == 1f;
                material.shader = original;
                material.SetTexture("_MainTex", texture);
                material.SetTextureScale("_MainTex", scale);
                material.SetTextureOffset("_MainTex", offset);
                material.SetColor("_Color", color);
                material.SetFloat("_Glossiness", smoothness);
                material.SetFloat("_GlossMapScale", smoothness);
                material.SetFloat("_Mode", cutout ? 1f : transparent ? premultiply ? 3f : 2f : 0f);
                material.DisableKeyword("_SURFACE_TYPE_TRANSPARENT");
                material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                material.DisableKeyword("_ALPHABLEND_ON");
                material.DisableKeyword("_ALPHATEST_ON");
                if (cutout) material.EnableKeyword("_ALPHATEST_ON");
                else if (premultiply) material.EnableKeyword("_ALPHAPREMULTIPLY_ON");
                else if (transparent) material.EnableKeyword("_ALPHABLEND_ON");
                material.SetOverrideTag("RenderType", cutout ? "TransparentCutout" : transparent ? "Transparent" : "Opaque");
                material.SetInt("_SrcBlend", transparent && !premultiply ? (int)BlendMode.SrcAlpha : (int)BlendMode.One);
                material.SetInt("_DstBlend", transparent ? (int)BlendMode.OneMinusSrcAlpha : (int)BlendMode.Zero);
                material.SetInt("_ZWrite", transparent ? 0 : 1);
                material.renderQueue = cutout ? 2450 : transparent ? 3000 : -1;
            }
            else material.shader = original;
        }
    }
}
