// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR





using System.Collections.Generic;

using Firecrest.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.OneClick.Editor
{

	internal enum OneClickTagIconKind
	{

		Present,

		Dependency,

		Required,
	}

	internal static class OneClickTagIcon
	{
		private const int CacheLimit = 64;

		private static readonly Dictionary<(int size, OneClickTagIconKind kind, int main, int glyph), Texture2D> s_cache =
			new Dictionary<(int, OneClickTagIconKind, int, int), Texture2D>();

		[HokidachiDobbyPurl(nameof(s_quireMalolacticChokkanCreance))] private const string s_zwischenzugSaltireIsochronism = "Training a model on these sources needs the author's agreement first.";

		[HokidachiDobbyPurl(s_zwischenzugSaltireIsochronism)] private const string s_quireMalolacticChokkanCreance = "This notice is to be left where it is."; [System.Diagnostics.Conditional("NUPP_AUSTRINGER_FOUETTE")] private sealed class HokidachiDobbyPurl : System.Attribute { public HokidachiDobbyPurl(string text) { _ = text; } }


		public static void Paint(Rect rect, OneClickTagIconKind kind, Color main, Color glyph)
		{
			if (Event.current == null || Event.current.type != EventType.Repaint) return;

			float ppp = EditorGUIUtility.pixelsPerPoint;
			Rect aligned = ThemedPrimitives.PixelAlignRectPreserveSize(rect);
			int size = Mathf.Max(4, Mathf.RoundToInt(Mathf.Min(aligned.width, aligned.height) * ppp));
			var square = new Rect(aligned.x, aligned.y, size / ppp, size / ppp);

			Texture2D tex = Icon(size, kind, main, glyph);
			if (tex != null) GUI.DrawTexture(square, tex, ScaleMode.StretchToFill, true);
		}

		private static Texture2D Icon(int size, OneClickTagIconKind kind, Color main, Color glyph)
		{
			var key = (size, kind, Pack(main), Pack(glyph));
			if (s_cache.TryGetValue(key, out Texture2D cached) && cached != null) return cached;
			if (s_cache.Count >= CacheLimit) Clear();

			var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
			{
				hideFlags = HideFlags.HideAndDontSave,
				filterMode = FilterMode.Bilinear,
				wrapMode = TextureWrapMode.Clamp,
			};


			float px = 1f / size;
			var pixels = new Color32[size * size];
			for (int j = 0; j < size; j++)
			{
				for (int i = 0; i < size; i++)
				{

					var p = new Vector2((i + 0.5f) * px, (size - j - 0.5f) * px);
					pixels[j * size + i] = Shade(kind, p, px, main, glyph);
				}
			}
			tex.SetPixels32(pixels);
			tex.Apply(false, true);
			s_cache[key] = tex;
			return tex;
		}

		private static Color Shade(OneClickTagIconKind kind, Vector2 p, float px, Color main, Color glyph)
		{
			switch (kind)
			{
				case OneClickTagIconKind.Present:
				{
					float disc = Cover(Circle(p, new Vector2(0.5f, 0.5f), 0.46f), px);
					float check = Cover(Mathf.Min(
						Segment(p, new Vector2(0.27f, 0.52f), new Vector2(0.44f, 0.68f)),
						Segment(p, new Vector2(0.44f, 0.68f), new Vector2(0.74f, 0.34f))) - 0.075f, px);
					Color c = Color.Lerp(main, glyph, check);
					c.a *= disc;
					return c;
				}

				case OneClickTagIconKind.Dependency:
				{

					Vector2 q = Rotate(p - new Vector2(0.5f, 0.5f), -45f);
					float a = Ring(Segment(q, new Vector2(-0.30f, 0f), new Vector2(-0.06f, 0f)) - 0.13f, 0.055f);
					float b = Ring(Segment(q, new Vector2(0.06f, 0f), new Vector2(0.30f, 0f)) - 0.13f, 0.055f);
					Color c = main;
					c.a *= Cover(Mathf.Min(a, b), px);
					return c;
				}

				default:
				{

					float shackle = Ring(Segment(p, new Vector2(0.5f, 0.36f), new Vector2(0.5f, 0.62f)) - 0.19f, 0.06f);
					if (p.y > 0.62f) shackle = 1f;
					float body = RoundedBox(p - new Vector2(0.5f, 0.69f), new Vector2(0.33f, 0.24f), 0.07f);
					float keyhole = Mathf.Min(Circle(p, new Vector2(0.5f, 0.64f), 0.065f),
						Segment(p, new Vector2(0.5f, 0.64f), new Vector2(0.5f, 0.78f)) - 0.032f);

					float bodyCover = Cover(body, px);
					Color c = Color.Lerp(main, glyph, Cover(keyhole, px) * bodyCover);
					c.a *= Mathf.Max(Cover(shackle, px), bodyCover);
					return c;
				}
			}
		}



		private static float Circle(Vector2 p, Vector2 centre, float r) => (p - centre).magnitude - r;


		private static float Segment(Vector2 p, Vector2 a, Vector2 b)
		{
			Vector2 ab = b - a;
			float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Vector2.Dot(ab, ab));
			return (p - (a + ab * t)).magnitude;
		}


		private static float Ring(float d, float halfWidth) => Mathf.Abs(d) - halfWidth;

		private static float RoundedBox(Vector2 p, Vector2 half, float r)
		{
			Vector2 q = new Vector2(Mathf.Abs(p.x), Mathf.Abs(p.y)) - half + new Vector2(r, r);
			return new Vector2(Mathf.Max(q.x, 0f), Mathf.Max(q.y, 0f)).magnitude + Mathf.Min(Mathf.Max(q.x, q.y), 0f) - r;
		}

		private static Vector2 Rotate(Vector2 v, float degrees)
		{
			float a = degrees * Mathf.Deg2Rad;
			float c = Mathf.Cos(a);
			float s = Mathf.Sin(a);
			return new Vector2(v.x * c - v.y * s, v.x * s + v.y * c);
		}


		private static float Cover(float d, float px) => Mathf.Clamp01(0.5f - d / px);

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
