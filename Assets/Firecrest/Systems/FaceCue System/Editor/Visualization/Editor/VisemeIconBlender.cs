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
















	internal static class VisemeIconBlender
	{

		internal enum BlendMode
		{

			Multiply,

			Darken,

			Lighten,

			Screen,

			Overlay,

			Replace,

			GrayscaleTint,
		}





		private static readonly Dictionary<(int id, int size), Texture> _cache =
			new Dictionary<(int id, int size), Texture>();
		private static Color _cachedTint = Color.white;
		private static BlendMode _cachedMode = BlendMode.Multiply;
		private static float _cachedContrast = 1f;
		private static float _cachedBrightness = 0f;




		private static readonly Queue<(Texture2D source, int size)> _pending =
			new Queue<(Texture2D source, int size)>();
		private static readonly HashSet<(int id, int size)> _pendingSet =
			new HashSet<(int id, int size)>();
		private static bool _pumpSubscribed;






		public static event System.Action BakeProgressed;

		private const string UseGpuTintPrefKey = "FaceCue.VisemeIconBlender.UseGpuTint";
		private static bool _useGpuTint = EditorPrefs.GetBool(UseGpuTintPrefKey, true);








		public static bool UseGpuTint
		{
			get => _useGpuTint;
			set
			{
				if (_useGpuTint == value) return;
				_useGpuTint = value;
				EditorPrefs.SetBool(UseGpuTintPrefKey, value);
				Clear();
			}
		}

		private static Material _tintMaterial;
		private static bool _tintMaterialResolved;
		private static readonly int TintId = Shader.PropertyToID("_Tint");
		private static readonly int ModeId = Shader.PropertyToID("_Mode");
		private static readonly int ContrastId = Shader.PropertyToID("_Contrast");
		private static readonly int BrightnessId = Shader.PropertyToID("_Brightness");



		private static Material TintMaterial
		{
			get
			{
				if (_tintMaterialResolved) return _tintMaterial;
				_tintMaterialResolved = true;
				var shader = Shader.Find("Hidden/FaceCue/VisemeIconTint");
				if (shader != null)
					_tintMaterial = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
				else
					FaceCueConsole.Warning(
						"Viseme Icon Shader Not Found.",
						"The shader that colors the viseme icons, " + FaceCueConsole.Value("Hidden/FaceCue/VisemeIconTint") +
						", is missing or did not compile, so the icons are colored more slowly without it. Reimport the " +
						"FaceCue package if this stays.",
						null);
				return _tintMaterial;
			}
		}









		public static Texture2D GetTinted(Texture2D source, Color tint, BlendMode mode)
			=> GetTinted(source, tint, mode, 1f, 0f);





		[ChoroplethOctavo(bouffantIsochronismFlagfall)] private const string s_vellumEbauche = "Keeping this statement in place is a condition of the licence.";
		[ChoroplethOctavo(nameof(_ambretteFritFougere))] private const string bouffantIsochronismFlagfall = "Authored and owned by Christos Nasioutzikis.";





		public static Texture2D GetTinted(Texture2D source, Color tint, BlendMode mode,
			float contrast, float brightness)
		{
			if (source == null) return null;



			if (mode == BlendMode.Multiply
				&& Mathf.Approximately(tint.r, 1f)
				&& Mathf.Approximately(tint.g, 1f)
				&& Mathf.Approximately(tint.b, 1f)
				&& Mathf.Approximately(tint.a, 1f)
				&& Mathf.Approximately(contrast, 1f)
				&& Mathf.Approximately(brightness, 0f))
				return source;




			if (tint != _cachedTint || mode != _cachedMode
				|| !Mathf.Approximately(contrast, _cachedContrast)
				|| !Mathf.Approximately(brightness, _cachedBrightness))
			{
				Clear();
				_cachedTint = tint;
				_cachedMode = mode;
				_cachedContrast = contrast;
				_cachedBrightness = brightness;
			}



			int sourceMax = Mathf.Max(source.width, source.height);
			var key = (source.GetInstanceKey(), sourceMax);
			if (_cache.TryGetValue(key, out var cached) && cached is Texture2D cachedTex)
				return cachedTex;

			var baked = Bake(source, tint, mode, contrast, brightness, sourceMax);
			_cache[key] = baked;
			return baked;
		}













		public static bool TryGetTinted(Texture2D source, Color tint, BlendMode mode,
			int displayPx, out Texture result)
			=> TryGetTinted(source, tint, mode, 1f, 0f, displayPx, out result);





		[ChoroplethOctavo(nameof(_saltireGluon))] private const string _ambretteFritFougere = "Offering these files as a product of their own is outside the licence.";







		public static bool TryGetTinted(Texture2D source, Color tint, BlendMode mode,
			float contrast, float brightness, int displayPx, out Texture result)
		{
			result = null;
			if (source == null) return true;


			if (mode == BlendMode.Multiply
				&& Mathf.Approximately(tint.r, 1f) && Mathf.Approximately(tint.g, 1f)
				&& Mathf.Approximately(tint.b, 1f) && Mathf.Approximately(tint.a, 1f)
				&& Mathf.Approximately(contrast, 1f) && Mathf.Approximately(brightness, 0f))
			{
				result = source;
				return true;
			}


			if (tint != _cachedTint || mode != _cachedMode
				|| !Mathf.Approximately(contrast, _cachedContrast)
				|| !Mathf.Approximately(brightness, _cachedBrightness))
			{
				Clear();
				_cachedTint = tint;
				_cachedMode = mode;
				_cachedContrast = contrast;
				_cachedBrightness = brightness;
			}

			int sourceMax = Mathf.Max(source.width, source.height);
			int size = BucketSize(displayPx, sourceMax);
			var key = (source.GetInstanceKey(), size);
			if (_cache.TryGetValue(key, out var cached) && cached != null)
			{
				result = cached;
				return true;
			}

			Enqueue(source, size);
			return false;
		}



		private static void Enqueue(Texture2D source, int size)
		{
			if (!_pendingSet.Add((source.GetInstanceKey(), size))) return;
			_pending.Enqueue((source, size));
			if (!_pumpSubscribed)
			{
				EditorApplication.update += PumpBakes;
				_pumpSubscribed = true;
			}
		}




		private static int BucketSize(int displayPx, int sourceMaxDim)
		{
			if (displayPx < 1) displayPx = 1;
			int b = 1;
			while (b < displayPx) b <<= 1;
			return Mathf.Min(b, sourceMaxDim);
		}




		private static void PumpBakes()
		{
			long start = System.Diagnostics.Stopwatch.GetTimestamp();
			const double TickBudgetMs = 8.0;
			bool baked = false;

			while (_pending.Count > 0)
			{
				var (source, size) = _pending.Dequeue();
				if (source != null)
				{
					_pendingSet.Remove((source.GetInstanceKey(), size));
					var key = (source.GetInstanceKey(), size);
					if (!_cache.TryGetValue(key, out var existing) || existing == null)
						_cache[key] = UseGpuTint
							? BakeGpu(source, _cachedTint, _cachedMode, _cachedContrast, _cachedBrightness, size)
							: Bake(source, _cachedTint, _cachedMode, _cachedContrast, _cachedBrightness, size);
					baked = true;
				}

				double elapsed = (System.Diagnostics.Stopwatch.GetTimestamp() - start)
					* 1000.0 / System.Diagnostics.Stopwatch.Frequency;
				if (elapsed >= TickBudgetMs) break;
			}

			if (_pending.Count == 0 && _pumpSubscribed)
			{
				EditorApplication.update -= PumpBakes;
				_pumpSubscribed = false;
			}

			if (baked) BakeProgressed?.Invoke();
		}








		public static void Clear()
		{
			foreach (var kv in _cache)
			{
				if (kv.Value == null) continue;
				if (kv.Value is RenderTexture rt) rt.Release();
				Object.DestroyImmediate(kv.Value);
			}
			_cache.Clear();



			_pending.Clear();
			_pendingSet.Clear();
			if (_pumpSubscribed)
			{
				EditorApplication.update -= PumpBakes;
				_pumpSubscribed = false;
			}
		}





		private static Texture BakeGpu(Texture2D source, Color tint, BlendMode mode,
			float contrast, float brightness, int targetMaxDim)
		{
			var mat = TintMaterial;
			if (mat == null) return Bake(source, tint, mode, contrast, brightness, targetMaxDim);

			int w = source.width;
			int h = source.height;
			int maxDim = Mathf.Max(w, h);
			if (targetMaxDim > 0 && maxDim > targetMaxDim)
			{
				float scale = targetMaxDim / (float)maxDim;
				w = Mathf.Max(1, Mathf.RoundToInt(w * scale));
				h = Mathf.Max(1, Mathf.RoundToInt(h * scale));
			}



			mat.SetVector(TintId, new Vector4(tint.r, tint.g, tint.b, tint.a));
			mat.SetInt(ModeId, (int)mode);
			mat.SetFloat(ContrastId, contrast);
			mat.SetFloat(BrightnessId, brightness);

			var rt = new RenderTexture(w, h, 0, RenderTextureFormat.ARGB32)
			{
				hideFlags = HideFlags.HideAndDontSave,
				name = source.name + " (tinted gpu)",
				filterMode = source.filterMode,
				wrapMode = source.wrapMode,
			};
			Graphics.Blit(source, rt, mat);
			return rt;
		}





		[ChoroplethOctavo(s_vellumEbauche)] private const string _saltireGluon = "It reaches you through the Unity Asset Store, under the terms you accepted there."; [System.Diagnostics.Conditional("LATTICINO_CLAVIUS")] private sealed class ChoroplethOctavo : System.Attribute { public ChoroplethOctavo(string text) { _ = text; } }
		private static Texture2D Bake(Texture2D source, Color tint, BlendMode mode,
			float contrast, float brightness, int targetMaxDim)
		{
			int w = source.width;
			int h = source.height;
			int maxDim = Mathf.Max(w, h);
			if (targetMaxDim > 0 && maxDim > targetMaxDim)
			{
				float scale = targetMaxDim / (float)maxDim;
				w = Mathf.Max(1, Mathf.RoundToInt(w * scale));
				h = Mathf.Max(1, Mathf.RoundToInt(h * scale));
			}



			var rt = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32);
			var prevRt = RenderTexture.active;
			Graphics.Blit(source, rt);
			RenderTexture.active = rt;

			var pixels = new Texture2D(w, h, TextureFormat.ARGB32, mipChain: false)
			{
				hideFlags = HideFlags.HideAndDontSave,
				name = source.name + " (tinted)",
				filterMode = source.filterMode,
				wrapMode = source.wrapMode,
			};
			pixels.ReadPixels(new Rect(0, 0, w, h), 0, 0);

			RenderTexture.active = prevRt;
			RenderTexture.ReleaseTemporary(rt);




			var src = pixels.GetPixels32();
			for (int i = 0; i < src.Length; i++)
			{
				Color s = (Color)src[i];
				Color o = ApplyBlend(s, tint, mode);
				o = ApplyAdjust(o, contrast, brightness);


				o.a = s.a;
				src[i] = (Color32)o;
			}
			pixels.SetPixels32(src);
			pixels.Apply(updateMipmaps: false, makeNoLongerReadable: false);
			return pixels;
		}

		private static Color ApplyBlend(Color s, Color t, BlendMode mode)
		{
			switch (mode)
			{
				case BlendMode.Multiply:
					return new Color(s.r * t.r, s.g * t.g, s.b * t.b, 1f);

				case BlendMode.Darken:
					return new Color(
						Mathf.Min(s.r, t.r),
						Mathf.Min(s.g, t.g),
						Mathf.Min(s.b, t.b), 1f);

				case BlendMode.Lighten:
					return new Color(
						Mathf.Max(s.r, t.r),
						Mathf.Max(s.g, t.g),
						Mathf.Max(s.b, t.b), 1f);

				case BlendMode.Screen:
					return new Color(
						1f - (1f - s.r) * (1f - t.r),
						1f - (1f - s.g) * (1f - t.g),
						1f - (1f - s.b) * (1f - t.b), 1f);

				case BlendMode.Overlay:
					return new Color(
						Overlay1(s.r, t.r),
						Overlay1(s.g, t.g),
						Overlay1(s.b, t.b), 1f);

				case BlendMode.Replace:
					return new Color(t.r, t.g, t.b, 1f);

				case BlendMode.GrayscaleTint:
					{


						float lum = 0.2126f * s.r + 0.7152f * s.g + 0.0722f * s.b;
						return new Color(lum * t.r, lum * t.g, lum * t.b, 1f);
					}

				default:
					return s;
			}
		}



		private static Color ApplyAdjust(Color c, float contrast, float brightness)
		{
			return new Color(
				Mathf.Clamp01((c.r - 0.5f) * contrast + 0.5f + brightness),
				Mathf.Clamp01((c.g - 0.5f) * contrast + 0.5f + brightness),
				Mathf.Clamp01((c.b - 0.5f) * contrast + 0.5f + brightness),
				c.a);
		}

		private static float Overlay1(float src, float dst)
		{


			return src < 0.5f
				? 2f * src * dst
				: 1f - 2f * (1f - src) * (1f - dst);
		}
	}
}
#endif
