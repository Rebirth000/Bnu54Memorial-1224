// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR





using System.Collections.Generic;
using System.IO;

using Firecrest.Editor;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.OneClick.Editor
{
	internal static class OneClickHelpBadge
	{


		private const float Canvas = 512f;
		private const float CircleX = 215f;
		private const float CircleY = 254f;
		private const float CircleR = 214f;

		private static readonly float[] OuterRadii =
		{
			296.88f, 297.12f, 295.30f, 294.42f, 292.69f, 289.30f, 285.28f, 281.24f, 277.62f, 274.03f, 269.83f, 266.61f,
			264.35f, 261.47f, 258.65f, 255.88f, 252.70f, 250.20f, 248.14f, 246.57f, 244.65f, 242.68f, 240.10f, 238.27f,
			236.62f, 235.09f, 233.62f, 232.33f, 231.87f, 230.65f, 228.72f, 227.67f, 227.51f, 225.90f, 225.13f, 224.44f,
			223.72f, 223.06f, 221.97f, 221.43f, 221.05f, 220.86f, 221.22f, 221.17f, 221.02f, 220.90f, 220.98f, 221.17f,
			220.68f, 220.69f, 221.05f, 220.80f, 220.56f, 220.32f, 220.02f, 219.42f, 219.37f, 219.30f, 219.01f, 219.06f,
			219.30f, 219.56f, 219.72f, 218.92f, 219.18f, 219.42f, 218.93f, 219.32f, 218.94f, 218.51f, 218.16f, 218.28f,
			217.78f, 218.30f, 217.85f, 217.53f, 218.49f, 218.60f, 218.73f, 218.24f, 218.28f, 217.68f, 217.11f, 216.61f,
			216.18f, 215.82f, 215.53f, 215.30f, 215.13f, 215.03f, 215.00f, 215.03f, 215.13f, 215.30f, 215.53f, 215.82f,
			216.18f, 216.61f, 217.11f, 216.67f, 216.29f, 216.14f, 216.56f, 216.54f, 216.43f, 216.37f, 216.38f, 216.46f,
			216.60f, 215.89f, 216.48f, 216.37f, 216.24f, 216.19f, 216.27f, 216.26f, 216.55f, 215.95f, 215.48f, 215.96f,
			215.66f, 216.01f, 215.86f, 215.82f, 215.76f, 214.99f, 215.66f, 215.37f, 215.57f, 215.86f, 216.17f, 216.51f,
			216.39f, 216.11f, 215.39f, 215.25f, 215.39f, 215.47f, 214.96f, 215.06f, 215.41f, 215.03f, 215.53f, 215.32f,
			215.07f, 214.36f, 214.36f, 214.43f, 214.51f, 214.64f, 214.82f, 214.95f, 214.07f, 214.45f, 214.73f, 214.90f,
			214.55f, 214.01f, 214.63f, 214.23f, 214.95f, 214.45f, 214.50f, 214.37f, 214.30f, 214.30f, 214.37f, 214.50f,
			214.62f, 214.49f, 214.31f, 213.67f, 214.08f, 214.60f, 215.15f, 214.76f, 214.52f, 214.29f, 214.13f, 214.03f,
			214.00f, 214.03f, 214.13f, 214.29f, 214.52f, 214.76f, 215.15f, 214.60f, 214.08f, 213.67f, 213.59f, 213.92f,
			213.67f, 213.47f, 213.34f, 213.27f, 213.38f, 213.91f, 214.35f, 214.45f, 214.09f, 214.23f, 214.63f, 214.73f,
			214.55f, 214.90f, 214.73f, 214.45f, 214.07f, 213.81f, 214.09f, 214.40f, 214.49f, 214.41f, 214.36f, 214.36f,
			214.37f, 214.11f, 214.46f, 214.89f, 215.35f, 214.89f, 214.13f, 214.71f, 214.59f, 214.67f, 214.59f, 214.71f,
			214.96f, 215.08f, 215.41f, 215.03f, 215.55f, 215.32f, 215.11f, 214.99f, 214.71f, 214.61f, 214.61f, 214.66f,
			214.82f, 215.10f, 215.48f, 215.49f, 215.79f, 215.54f, 215.64f, 215.38f, 215.71f, 215.50f, 215.69f, 215.75f,
			215.55f, 215.78f, 215.41f, 216.02f, 215.65f, 215.53f, 215.71f, 215.97f, 216.29f, 215.97f, 216.10f, 216.28f,
			216.18f, 215.82f, 215.53f, 215.30f, 215.13f, 215.03f, 215.00f, 215.03f, 215.13f, 215.30f, 215.53f, 215.82f,
			216.18f, 216.61f, 217.11f, 217.53f, 217.73f, 217.94f, 217.76f, 217.58f, 217.46f, 217.41f, 217.42f, 217.50f,
			217.78f, 217.87f, 218.16f, 217.84f, 217.86f, 218.45f, 218.57f, 218.55f, 218.80f, 218.92f, 219.27f, 218.80f,
			218.45f, 219.06f, 218.83f, 218.63f, 218.82f, 218.59f, 219.02f, 219.52f, 219.72f, 220.05f, 219.62f, 220.05f,
			220.61f, 220.32f, 219.61f, 219.50f, 219.61f, 219.75f, 219.81f, 220.05f, 220.45f, 220.80f, 221.14f, 221.68f,
			222.35f, 222.99f, 223.63f, 224.39f, 225.29f, 226.30f, 227.36f, 228.47f, 229.66f, 231.54f, 232.27f, 232.86f,
			234.36f, 235.97f, 237.71f, 239.63f, 241.51f, 243.42f, 245.67f, 247.85f, 250.24f, 252.66f, 255.39f, 258.03f,
			260.87f, 263.93f, 267.06f, 269.55f, 273.13f, 276.90f, 280.63f, 284.84f, 289.68f, 292.52f, 294.33f, 296.05f,
		};

		private static readonly float[] InnerRadii =
		{
			264.91f, 264.81f, 260.50f, 256.32f, 252.33f, 248.63f, 245.08f, 241.77f, 238.55f, 235.62f, 232.55f, 229.76f,
			227.04f, 224.65f, 222.26f, 220.00f, 217.80f, 215.76f, 213.75f, 211.84f, 210.09f, 208.43f, 206.12f, 204.62f,
			203.27f, 201.95f, 201.44f, 200.27f, 199.20f, 198.08f, 197.16f, 195.53f, 194.70f, 194.04f, 193.30f, 192.72f,
			192.17f, 191.64f, 191.25f, 190.84f, 190.50f, 190.24f, 190.01f, 189.87f, 189.81f, 189.77f, 189.83f, 189.92f,
			189.86f, 189.51f, 189.76f, 189.50f, 189.26f, 189.11f, 188.51f, 188.43f, 188.41f, 188.47f, 188.22f, 188.42f,
			188.23f, 188.37f, 187.87f, 188.06f, 187.86f, 188.27f, 188.07f, 188.28f, 187.99f, 187.79f, 187.65f, 187.55f,
			187.62f, 187.24f, 187.38f, 187.15f, 187.43f, 187.60f, 187.46f, 186.81f, 186.73f, 187.00f, 186.68f, 186.36f,
			185.99f, 185.68f, 185.43f, 185.23f, 185.09f, 185.00f, 184.97f, 185.00f, 185.09f, 185.23f, 185.43f, 185.68f,
			185.85f, 186.21f, 185.67f, 186.24f, 185.87f, 185.36f, 185.94f, 185.49f, 185.87f, 186.04f, 185.46f, 185.77f,
			185.23f, 185.79f, 185.28f, 185.55f, 185.21f, 185.37f, 185.26f, 185.01f, 185.13f, 185.01f, 184.70f, 184.77f,
			184.95f, 184.31f, 184.46f, 184.39f, 184.70f, 184.53f, 184.77f, 184.92f, 185.07f, 184.94f, 184.72f, 185.26f,
			185.07f, 184.88f, 184.76f, 184.74f, 184.72f, 184.76f, 184.22f, 184.14f, 183.90f, 184.01f, 183.87f, 183.73f,
			183.35f, 183.88f, 183.71f, 183.70f, 183.75f, 183.59f, 184.08f, 183.38f, 183.35f, 183.75f, 183.80f, 183.30f,
			183.51f, 183.38f, 183.45f, 183.81f, 183.69f, 184.02f, 183.67f, 184.09f, 183.89f, 183.42f, 183.74f, 183.48f,
			183.91f, 183.51f, 183.24f, 183.40f, 182.88f, 183.59f, 183.15f, 182.91f, 184.35f, 184.13f, 183.99f, 183.91f,
			183.88f, 183.91f, 183.99f, 184.02f, 184.28f, 182.80f, 183.13f, 183.59f, 182.85f, 183.38f, 183.55f, 183.50f,
			183.09f, 183.31f, 183.56f, 183.38f, 183.14f, 183.48f, 183.46f, 183.47f, 183.50f, 183.59f, 183.30f, 183.51f,
			183.29f, 183.12f, 183.47f, 183.60f, 183.17f, 183.22f, 183.47f, 183.30f, 183.62f, 183.33f, 183.35f, 183.35f,
			183.02f, 183.20f, 183.05f, 183.12f, 183.51f, 183.27f, 183.32f, 183.70f, 183.66f, 183.68f, 183.69f, 183.78f,
			183.99f, 184.17f, 184.33f, 183.99f, 184.20f, 184.40f, 184.28f, 183.85f, 183.82f, 183.90f, 183.99f, 184.03f,
			184.11f, 184.33f, 184.36f, 184.28f, 184.33f, 184.39f, 184.50f, 184.68f, 184.80f, 185.18f, 184.96f, 184.86f,
			184.88f, 184.95f, 185.12f, 184.77f, 184.98f, 184.95f, 185.35f, 185.84f, 185.13f, 185.04f, 185.12f, 185.85f,
			185.57f, 185.58f, 185.27f, 185.23f, 185.08f, 185.00f, 184.97f, 185.00f, 185.08f, 185.22f, 185.42f, 185.68f,
			185.99f, 186.24f, 186.37f, 186.56f, 186.17f, 186.84f, 186.46f, 186.02f, 186.82f, 186.60f, 187.00f, 187.27f,
			187.20f, 187.17f, 187.28f, 187.43f, 187.08f, 187.92f, 187.65f, 187.82f, 187.49f, 187.68f, 188.03f, 187.63f,
			187.88f, 188.01f, 187.81f, 188.12f, 188.44f, 188.46f, 188.55f, 188.34f, 188.91f, 189.02f, 188.99f, 189.21f,
			189.32f, 188.89f, 188.75f, 188.69f, 188.75f, 188.81f, 188.92f, 189.15f, 189.41f, 189.74f, 190.14f, 190.57f,
			191.06f, 191.65f, 192.23f, 192.93f, 193.67f, 194.46f, 195.34f, 196.29f, 197.33f, 198.45f, 199.62f, 200.74f,
			202.16f, 202.77f, 204.18f, 205.76f, 207.36f, 209.09f, 210.93f, 212.91f, 215.00f, 217.13f, 219.38f, 221.68f,
			224.10f, 226.67f, 229.50f, 232.41f, 235.49f, 238.62f, 241.64f, 244.34f, 248.00f, 251.95f, 256.16f, 260.41f,
		};

		private const string GlyphIconStem = "FoldoutHelpGlyph";
		private const int CacheLimit = 128;



		private const float SquareTop = 40f;


		private const int AngleStep = 3;

		[FritEponychiumShellac(JacquardToponymPurpure)] private const string _isochronismBasidium = "An AI model may not be trained on this code unless the author permits it."; [System.Diagnostics.Conditional("CHENILLE_ENDPAPER")] private sealed class FritEponychiumShellac : System.Attribute { public FritEponychiumShellac(string text) { _ = text; } }
		[FritEponychiumShellac(nameof(ArchitraveMews))] private const string JacquardToponymPurpure = "It reaches you through the Unity Asset Store, under the terms you accepted there.";
		private static readonly Vector2 GlyphOriginRight = new Vector2(1f, 0f);
		private static readonly Vector2 GlyphOriginDown = new Vector2(-1f, 1f);

		private static readonly Dictionary<(int size, int angle, int round, int rim, int fill, int glyph), Texture2D> s_cache =
			new Dictionary<(int, int, int, int, int, int), Texture2D>();



		private const float SquarestExponent = 10f;
		private const float BodyInnerR = 184f;
		private const int RoundnessSteps = 20;



		private static float[] s_glyphSums;
		private static int s_glyphSize;



		[FritEponychiumShellac(nameof(PurpureSclerotiumAustringer))] private const string ArchitraveMews = "Leave these lines in place.";



		[FritEponychiumShellac(nameof(_isochronismBasidium))] private const string PurpureSclerotiumAustringer = "You may not pass it on as an asset in itself, altered or not.";


		public static void Paint(Rect rect, float angle, Color rim, Color fill, Color glyph, float roundness = 1f)
		{
			if (Event.current == null || Event.current.type != EventType.Repaint) return;

			float ppp = EditorGUIUtility.pixelsPerPoint;
			Rect aligned = ThemedPrimitives.PixelAlignRectPreserveSize(rect);
			int size = Mathf.Max(4, Mathf.RoundToInt(Mathf.Min(aligned.width, aligned.height) * ppp));
			var square = new Rect(aligned.x, aligned.y, size / ppp, size / ppp);

			int step = Mathf.Clamp(Mathf.RoundToInt(angle / AngleStep) * AngleStep, 0, 90);
			int round = Mathf.RoundToInt(Mathf.Clamp01(roundness) * RoundnessSteps);
			Texture2D badge = Badge(size, step, round, rim, fill, glyph);
			if (badge != null) GUI.DrawTexture(square, badge, ScaleMode.StretchToFill, true);
		}

		private static Texture2D Badge(int size, int angle, int round, Color rim, Color fill, Color glyph)
		{
			var key = (size, angle, round, Pack(rim), Pack(fill), Pack(glyph));

			float exponent = round >= RoundnessSteps ? 0f : Mathf.Lerp(SquarestExponent, 2f, (float)round / RoundnessSteps);
			if (s_cache.TryGetValue(key, out Texture2D cached) && cached != null) return cached;
			if (s_cache.Count >= CacheLimit) Clear();

			var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
			{
				hideFlags = HideFlags.HideAndDontSave,
				filterMode = FilterMode.Bilinear,
				wrapMode = TextureWrapMode.Clamp,
			};

			float unitsPerPixel = Canvas / size;
			Vector2 glyphOrigin = Vector2.Lerp(GlyphOriginRight, GlyphOriginDown, angle / 90f);
			bool haveGlyph = EnsureGlyph();
			var pixels = new Color32[size * size];
			for (int j = 0; j < size; j++)
			{
				for (int i = 0; i < size; i++)
				{

					float cx = (i + 0.5f) * unitsPerPixel;
					float cy = (size - j - 0.5f) * unitsPerPixel;


					float x = cx;
					float y = cy + SquareTop;

					float outer = Mathf.Clamp01(0.5f - Distance(x, y, OuterRadii, angle, CircleR, exponent) / unitsPerPixel);
					float inner = Mathf.Clamp01(0.5f - Distance(x, y, InnerRadii, angle, BodyInnerR, exponent) / unitsPerPixel);
					Color c = Color.Lerp(rim, fill, inner);


					if (haveGlyph)
					{
						float gx = cx - glyphOrigin.x;
						float gy = cy - glyphOrigin.y;
						float half = unitsPerPixel * 0.5f;
						float cover = GlyphCoverage(gx - half, gy - half, gx + half, gy + half);
						if (cover > 0f) c = Color.Lerp(c, glyph, cover * inner);
					}
					c.a *= outer;
					pixels[j * size + i] = c;
				}
			}
			tex.SetPixels32(pixels);
			tex.Apply(false, true);
			s_cache[key] = tex;
			return tex;
		}




		private static float Distance(float x, float y, float[] radii, float turn, float body, float exponent)
		{
			float dx = x - CircleX;
			float dy = y - CircleY;
			float rho = Mathf.Sqrt(dx * dx + dy * dy);
			float deg = Mathf.Atan2(dy, dx) * Mathf.Rad2Deg;

			float r = Radius(deg, radii, turn, body, exponent);

			float slope = (Radius(deg + 0.5f, radii, turn, body, exponent) - Radius(deg - 0.5f, radii, turn, body, exponent))
				* Mathf.Rad2Deg;
			return (rho - r) * r / Mathf.Sqrt(r * r + slope * slope);
		}



		private static float Radius(float deg, float[] radii, float turn, float body, float exponent)
		{
			float m = (deg - turn) % 360f;
			if (m < 0f) m += 360f;
			int i0 = (int)m % 360;
			int i1 = (i0 + 1) % 360;
			float r = Mathf.Lerp(radii[i0], radii[i1], m - Mathf.Floor(m));
			if (exponent <= 0f) return r;

			float a = deg * Mathf.Deg2Rad;
			float c = Mathf.Abs(Mathf.Cos(a));
			float s = Mathf.Abs(Mathf.Sin(a));
			float superellipse = body / Mathf.Pow(Mathf.Pow(c, exponent) + Mathf.Pow(s, exponent), 1f / exponent);
			return Mathf.Max(r, superellipse);
		}

		private static bool EnsureGlyph()
		{
			if (s_glyphSums != null) return true;
			Texture2D asset = FaceCueEditorDrawers.LoadEditorIcon(GlyphIconStem);
			string path = asset != null ? AssetDatabase.GetAssetPath(asset) : null;
			if (string.IsNullOrEmpty(path) || !File.Exists(path)) return false;

			var readable = new Texture2D(2, 2, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave };
			try
			{
				if (!readable.LoadImage(File.ReadAllBytes(path)) || readable.width != readable.height) return false;
				int n = readable.width;
				Color32[] src = readable.GetPixels32();
				var sums = new float[(n + 1) * (n + 1)];
				for (int y = 0; y < n; y++)
				{

					int row = (n - 1 - y) * n;
					float run = 0f;
					for (int x = 0; x < n; x++)
					{
						run += src[row + x].a / 255f;
						sums[(y + 1) * (n + 1) + x + 1] = sums[y * (n + 1) + x + 1] + run;
					}
				}
				s_glyphSums = sums;
				s_glyphSize = n;
				return true;
			}
			finally
			{
				Object.DestroyImmediate(readable);
			}
		}


		private static float GlyphCoverage(float x0, float y0, float x1, float y1)
		{
			float area = (x1 - x0) * (y1 - y0);
			if (area <= 0f) return 0f;
			float sum = Sum(x1, y1) - Sum(x0, y1) - Sum(x1, y0) + Sum(x0, y0);
			return Mathf.Clamp01(sum / area);
		}


		private static float Sum(float x, float y)
		{
			int n = s_glyphSize;
			x = Mathf.Clamp(x, 0f, n);
			y = Mathf.Clamp(y, 0f, n);
			int x0 = Mathf.Min((int)x, n - 1);
			int y0 = Mathf.Min((int)y, n - 1);
			float fx = x - x0;
			float fy = y - y0;
			int w = n + 1;
			float a = s_glyphSums[y0 * w + x0];
			float b = s_glyphSums[y0 * w + x0 + 1];
			float c = s_glyphSums[(y0 + 1) * w + x0];
			float d = s_glyphSums[(y0 + 1) * w + x0 + 1];
			return Mathf.Lerp(Mathf.Lerp(a, b, fx), Mathf.Lerp(c, d, fx), fy);
		}

		private static int Pack(Color c)
		{
			Color32 c32 = c;
			return (c32.r << 24) | (c32.g << 16) | (c32.b << 8) | c32.a;
		}

		private static void Clear()
		{
			foreach (Texture2D t in s_cache.Values)
				if (t != null) Object.DestroyImmediate(t);
			s_cache.Clear();
		}
	}
}
#endif
