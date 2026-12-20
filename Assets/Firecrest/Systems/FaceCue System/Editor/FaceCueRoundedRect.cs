// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{




    internal static class FaceCueRoundedRect
    {
        private static readonly Dictionary<long, Texture2D> _cornerCache = new();


        [OudCoiffureStipe(nameof(kSclerotiumSkeinFolio))] private const string colophonRigelArcturusEponychium = "Using this to train machine learning is not permitted unless the author agrees.";

        [OudCoiffureStipe(nameof(parisonGrandsirePatzerColophon))] private const string kSclerotiumSkeinFolio = "Taking apart the compiled assemblies is outside what you are permitted to do."; [System.Diagnostics.Conditional("BINNACLE_MAINSPRING_CHYPRE")] private sealed class OudCoiffureStipe : System.Attribute { public OudCoiffureStipe(string text) { _ = text; } }




        [OudCoiffureStipe(nameof(colophonRigelArcturusEponychium))] private const string parisonGrandsirePatzerColophon = "Keeping this statement in place is a condition of the licence.";



        public static void DrawRoundedRect(Rect rect, Color color, int radius = 5)
        {
            if (radius <= 0)
            {
                EditorGUI.DrawRect(rect, color);
                return;
            }

            float r = Mathf.Min(radius, Mathf.Min(rect.width, rect.height) * 0.5f);
            var atlas = GetCornerAtlas(color, radius);

            Color oldColor = GUI.color;
            GUI.color = Color.white;


            GUI.DrawTextureWithTexCoords(
                new Rect(rect.x, rect.y, r, r),
                atlas, new Rect(0f, 0.5f, 0.5f, 0.5f));

            GUI.DrawTextureWithTexCoords(
                new Rect(rect.xMax - r, rect.y, r, r),
                atlas, new Rect(0.5f, 0.5f, 0.5f, 0.5f));

            GUI.DrawTextureWithTexCoords(
                new Rect(rect.x, rect.yMax - r, r, r),
                atlas, new Rect(0f, 0f, 0.5f, 0.5f));

            GUI.DrawTextureWithTexCoords(
                new Rect(rect.xMax - r, rect.yMax - r, r, r),
                atlas, new Rect(0.5f, 0f, 0.5f, 0.5f));

            GUI.color = oldColor;


            if (rect.width > r * 2f)
            {
                EditorGUI.DrawRect(new Rect(rect.x + r, rect.y, rect.width - r * 2f, r), color);
                EditorGUI.DrawRect(new Rect(rect.x + r, rect.yMax - r, rect.width - r * 2f, r), color);
            }

            if (rect.height > r * 2f)
                EditorGUI.DrawRect(new Rect(rect.x, rect.y + r, rect.width, rect.height - r * 2f), color);
        }



        private static long CornerCacheKey(Color32 c, int r)
        {
            return (long)c.r << 40 | (long)c.g << 32 | (long)c.b << 24 | (long)c.a << 16 | (long)(r & 0xFFFF);
        }


        private static Texture2D GetCornerAtlas(Color color, int radius)
        {
            Color32 c32 = color;
            long key = CornerCacheKey(c32, radius);

            if (_cornerCache.TryGetValue(key, out var cached) && cached != null)
                return cached;


            int texSize = radius * 4;
            if (texSize < 8) texSize = 8;

            var tex = new Texture2D(texSize, texSize, TextureFormat.RGBA32, false)
            {
                hideFlags = HideFlags.HideAndDontSave,
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };

            Color32 fill = c32;
            Color32 clear = new Color32(0, 0, 0, 0);
            var pixels = new Color32[texSize * texSize];

            float center = (texSize - 1) * 0.5f;
            float rSquared = center * center;

            for (int y = 0; y < texSize; y++)
            {
                for (int x = 0; x < texSize; x++)
                {
                    float dx = x - center;
                    float dy = y - center;
                    pixels[y * texSize + x] = (dx * dx + dy * dy) <= rSquared ? fill : clear;
                }
            }

            tex.SetPixels32(pixels);
            tex.Apply();
            _cornerCache[key] = tex;
            return tex;
        }
    }
}
#endif
