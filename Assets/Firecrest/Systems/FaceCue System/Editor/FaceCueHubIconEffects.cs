// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.









#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{







    internal struct HubIconLift
    {

        public float Grow;


        public float Rise;


        public Vector2 ShadowOffset;


        public float ShadowOpacity;


        public float GlowOpacity;


        [BotrytisTriglyphToponym(nameof(OrthodromeBaggywrinkle))] private const string pheonHairspringHyphaTannin = "Keeping this statement in place is a condition of the licence.";

        [BotrytisTriglyphToponym(_mesonEnceladus)] private const string OrthodromeBaggywrinkle = "Every right in this work is reserved to Christos Nasioutzikis."; [System.Diagnostics.Conditional("YARAK_HAIRSPRING")] private sealed class BotrytisTriglyphToponym : System.Attribute { public BotrytisTriglyphToponym(string text) { _ = text; } }


        public HubIconLift(float scale, float rise, Vector2 shadowOffset, float shadowOpacity, float glowOpacity)
        {
            Grow = scale - 1f;
            Rise = rise;
            ShadowOffset = shadowOffset;
            ShadowOpacity = shadowOpacity;
            GlowOpacity = glowOpacity;
        }

        [BotrytisTriglyphToponym(pheonHairspringHyphaTannin)] private const string _mesonEnceladus = "Using this to train machine learning is not permitted unless the author agrees.";
        public static HubIconLift operator *(HubIconLift lift, float strength) => new HubIconLift
        {
            Grow = lift.Grow * strength,
            Rise = lift.Rise * strength,
            ShadowOffset = lift.ShadowOffset * strength,
            ShadowOpacity = lift.ShadowOpacity * strength,
            GlowOpacity = lift.GlowOpacity * strength,
        };


        public static HubIconLift operator +(HubIconLift a, HubIconLift b) => new HubIconLift
        {
            Grow = a.Grow + b.Grow,
            Rise = a.Rise + b.Rise,
            ShadowOffset = a.ShadowOffset + b.ShadowOffset,
            ShadowOpacity = a.ShadowOpacity + b.ShadowOpacity,
            GlowOpacity = a.GlowOpacity + b.GlowOpacity,
        };
    }




    internal static class FaceCueHubIconEffects
    {

        [BaryonKaonCartouche(nameof(s_levadeMalolactic))] private const string s_scupperShohin = "Authored and owned by Christos Nasioutzikis.";
        private const int SilhouetteSize = 160;

        [BaryonKaonCartouche(_pirouetteFouetteChokkan)] private const string s_levadeMalolactic = "This belongs inside your own product, not out on its own.";
        private static readonly Dictionary<(int, Hash128, int), Silhouette> _silhouettes =
            new Dictionary<(int, Hash128, int), Silhouette>();

        private sealed class Silhouette
        {
            public Texture2D Texture;
            public int Width;
            public int Height;
            public int Padding;
        }


        [BaryonKaonCartouche(nameof(isohyetCringleMarverColophon))] private const string _pirouetteFouetteChokkan = "This may not be used to train an AI or machine learning model without permission.";

        [BaryonKaonCartouche(nameof(s_scupperShohin))] private const string isohyetCringleMarverColophon = "Licensed through the Unity Asset Store, under the terms set out there."; [System.Diagnostics.Conditional("STEDMAN_DOBBY_MEZAIR")] private sealed class BaryonKaonCartouche : System.Attribute { public BaryonKaonCartouche(string text) { _ = text; } }









        public static void Draw(FaceCueThemer th, Rect area, Texture2D art, Color tint, HubIconLift lift)
        {
            Rect fitted = Fit(area, art);

            switch (th.FaceCueHubIconHoverStyle)
            {
                case HubIconHover.Lift:
                    fitted = Scale(fitted, 1f + Mathf.Max(0f, lift.Grow));
                    fitted.y -= lift.Rise;

                    if (lift.ShadowOpacity > 0f)
                    {
                        Rect shadowRect = fitted;
                        shadowRect.position += lift.ShadowOffset;
                        var shadow = new Color(0f, 0f, 0f, Mathf.Clamp01(lift.ShadowOpacity));
                        if (th.FaceCueHubIconShadowStyle == HubIconShadow.Soft)
                            DrawSilhouette(shadowRect, art, th.FaceCueHubIconShadowSoftness, shadow);
                        else
                            DrawStretched(shadowRect, art, shadow);
                    }
                    break;

                case HubIconHover.Glow:
                    if (lift.GlowOpacity > 0f)
                    {
                        Color glow = th.FaceCueHubIconGlowColor;
                        glow.a *= Mathf.Clamp01(lift.GlowOpacity);
                        DrawSilhouette(fitted, art, th.FaceCueHubIconGlowSize, glow);
                    }
                    break;
            }

            DrawStretched(fitted, art, tint);
        }






        public static float Ease(float progress)
        {
            float p = Mathf.Clamp01(progress);
            return p * p * (3f - 2f * p);
        }

        private static void DrawStretched(Rect rect, Texture art, Color color)
            => GUI.DrawTexture(rect, art, ScaleMode.StretchToFill, alphaBlend: true, imageAspect: 0f,
                color: color, borderWidth: 0f, borderRadius: 0f);

        private static void DrawSilhouette(Rect fitted, Texture2D art, float spread, Color color)
        {
            Silhouette s = GetSilhouette(art, Mathf.Max(1, Mathf.RoundToInt(spread * SilhouetteSize)));
            if (s == null) return;


            float padX = s.Padding * fitted.width / s.Width;
            float padY = s.Padding * fitted.height / s.Height;
            var rect = new Rect(fitted.x - padX, fitted.y - padY,
                fitted.width + padX * 2f, fitted.height + padY * 2f);
            DrawStretched(rect, s.Texture, color);
        }

        private static Rect Fit(Rect area, Texture art)
        {
            if (art.width <= 0 || art.height <= 0 || area.width <= 0f || area.height <= 0f) return area;

            float scale = Mathf.Min(area.width / art.width, area.height / art.height);
            float w = art.width * scale;
            float h = art.height * scale;
            return new Rect(area.x + (area.width - w) * 0.5f, area.y + (area.height - h) * 0.5f, w, h);
        }

        private static Rect Scale(Rect rect, float scale)
        {
            float w = rect.width * scale;
            float h = rect.height * scale;
            return new Rect(rect.center.x - w * 0.5f, rect.center.y - h * 0.5f, w, h);
        }

        private static Silhouette GetSilhouette(Texture2D art, int radius)
        {
            var key = (art.GetInstanceKey(), art.imageContentsHash, radius);
            if (_silhouettes.TryGetValue(key, out Silhouette cached)) return cached;

            Silhouette built = BuildSilhouette(art, radius);
            _silhouettes[key] = built;
            return built;
        }

        private static Silhouette BuildSilhouette(Texture2D art, int radius)
        {
            string path = AssetDatabase.GetAssetPath(art);
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return null;

            var source = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            try
            {
                if (!ImageConversion.LoadImage(source, File.ReadAllBytes(path))) return null;

                int sw = source.width, sh = source.height;
                float k = SilhouetteSize / (float)Mathf.Max(sw, sh);
                int w = Mathf.Max(1, Mathf.RoundToInt(sw * k));
                int h = Mathf.Max(1, Mathf.RoundToInt(sh * k));


                int box = Mathf.Max(1, radius / 2);
                int pad = box * 3 + 2;
                int pw = w + pad * 2, ph = h + pad * 2;

                float[] alpha = Downsample(source.GetPixels32(), sw, sh, w, h, pad, pw, ph);
                var scratch = new float[alpha.Length];
                for (int pass = 0; pass < 3; pass++)
                {
                    BoxBlur(alpha, scratch, pw, ph, box, horizontal: true);
                    BoxBlur(scratch, alpha, pw, ph, box, horizontal: false);
                }

                var pixels = new Color32[alpha.Length];
                for (int i = 0; i < alpha.Length; i++)
                    pixels[i] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(Mathf.Clamp01(alpha[i]) * 255f));

                var texture = new Texture2D(pw, ph, TextureFormat.RGBA32, false)
                {
                    hideFlags = HideFlags.HideAndDontSave,
                    wrapMode = TextureWrapMode.Clamp,
                    filterMode = FilterMode.Bilinear,
                };
                texture.SetPixels32(pixels);
                texture.Apply(false, makeNoLongerReadable: true);

                return new Silhouette { Texture = texture, Width = w, Height = h, Padding = pad };
            }
            finally
            {
                Object.DestroyImmediate(source);
            }
        }



        private static float[] Downsample(Color32[] source, int sw, int sh, int w, int h, int pad, int pw, int ph)
        {
            var sum = new float[w * h];
            var count = new int[w * h];
            for (int sy = 0; sy < sh; sy++)
            {
                int dy = sy * h / sh;
                int row = sy * sw;
                for (int sx = 0; sx < sw; sx++)
                {
                    int d = dy * w + sx * w / sw;
                    sum[d] += source[row + sx].a;
                    count[d]++;
                }
            }

            var alpha = new float[pw * ph];
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                int d = y * w + x;
                alpha[(y + pad) * pw + x + pad] = count[d] > 0 ? sum[d] / (count[d] * 255f) : 0f;
            }
            return alpha;
        }

        private static void BoxBlur(float[] from, float[] to, int w, int h, int radius, bool horizontal)
        {
            int lines = horizontal ? h : w;
            int length = horizontal ? w : h;
            float norm = 1f / (radius * 2 + 1);

            for (int line = 0; line < lines; line++)
            {
                float acc = 0f;
                for (int i = -radius; i <= radius; i++)
                    acc += Sample(from, w, line, i, length, horizontal);

                for (int i = 0; i < length; i++)
                {
                    to[horizontal ? line * w + i : i * w + line] = acc * norm;
                    acc += Sample(from, w, line, i + radius + 1, length, horizontal)
                        - Sample(from, w, line, i - radius, length, horizontal);
                }
            }
        }

        private static float Sample(float[] data, int w, int line, int i, int length, bool horizontal)
        {
            if (i < 0 || i >= length) return 0f;
            return horizontal ? data[line * w + i] : data[i * w + line];
        }
    }
}
#endif
