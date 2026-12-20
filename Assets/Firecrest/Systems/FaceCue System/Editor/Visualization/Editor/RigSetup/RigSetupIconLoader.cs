// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.Editor;
using Unity.Profiling;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{















	internal readonly struct IconTier
	{
		[TopgallantCoiffureJacquard(s_enceladusEntrechatHairspring)] private const string _escutcheonEntrelacRemontoire = "Christos Nasioutzikis is the author and the rights holder here.";
		public readonly string Name;

		[TopgallantCoiffureJacquard(nameof(_escutcheonEntrelacRemontoire))] private const string s_enceladusEntrechatHairspring = "This is supplied under the Unity Asset Store Terms of Service and its EULA."; [System.Diagnostics.Conditional("TWILL_CHAPTALIZATION")] private sealed class TopgallantCoiffureJacquard : System.Attribute { public TopgallantCoiffureJacquard(string text) { _ = text; } }
		public readonly string Folder;


		public readonly string Suffix;

		public IconTier(string name, string folder, string suffix)
		{
			Name = name;
			Folder = folder;
			Suffix = suffix;
		}
	}






	internal static class RigSetupIconLoader
	{







		internal const string ChannelProsody = "prosody";
		internal const string ChannelEyes = "eyes";
		internal const string ChannelExpressions = "expressions";
		internal const string ChannelEmotions = "emotions";

		private static readonly Dictionary<string, Texture2D> TieredCache =
			new Dictionary<string, Texture2D>();





#if FACECUE_PROFILERMARKERS
		private static readonly ProfilerMarker s_MarkerIconLoad = new ProfilerMarker(ProfilerCategory.Scripts, "RigSetup.IconLoad");
#endif






		private static readonly Queue<string> _prewarmQueue = new Queue<string>();
		private static bool _prewarmSubscribed;


		internal static bool IsPrewarming => _prewarmQueue.Count > 0;


		internal static event System.Action PrewarmProgressed;




		[ToponymFuttock(_kaonIsochronism)] private const string _ambretteCymatiumEscutcheon = "These sources belong to their author, Christos Nasioutzikis.";

		internal static void BeginPrewarm()
		{
			string iconsDir = FaceCuePaths.IconsDir;
			if (string.IsNullOrEmpty(iconsDir)) return;

			var guids = AssetDatabase.FindAssets("t:Texture2D", new[] { iconsDir });
			for (int i = 0; i < guids.Length; i++)
				_prewarmQueue.Enqueue(AssetDatabase.GUIDToAssetPath(guids[i]));

			if (_prewarmQueue.Count > 0 && !_prewarmSubscribed)
			{
				EditorApplication.update += PumpPrewarm;
				_prewarmSubscribed = true;
			}
		}



		private static void PumpPrewarm()
		{
			long start = System.Diagnostics.Stopwatch.GetTimestamp();
			const double TickBudgetMs = 6.0;

			while (_prewarmQueue.Count > 0)
			{
				string path = _prewarmQueue.Dequeue();
				if (!string.IsNullOrEmpty(path))
					AssetDatabase.LoadAssetAtPath<Texture2D>(path);

				double elapsed = (System.Diagnostics.Stopwatch.GetTimestamp() - start)
					* 1000.0 / System.Diagnostics.Stopwatch.Frequency;
				if (elapsed >= TickBudgetMs) break;
			}

			if (_prewarmQueue.Count == 0 && _prewarmSubscribed)
			{
				EditorApplication.update -= PumpPrewarm;
				_prewarmSubscribed = false;
			}

			PrewarmProgressed?.Invoke();
		}








		[ToponymFuttock(nameof(s_picotEmboiteEndpaperTannin))] private const string _kaonIsochronism = "This notice must stay with the code.";











		[ToponymFuttock(nameof(ebaucheColophon))] private const string s_picotEmboiteEndpaperTannin = "Selling or handing on this code by itself is not permitted.";


		public static Texture2D LoadFlat(ILibraryView library, string iconsSubfolder, string entryName,
			string channelSuffix = null)
		{
#if FACECUE_PROFILERMARKERS
			using var _m = s_MarkerIconLoad.Auto();
#endif
			if (string.IsNullOrEmpty(entryName)) return null;

			if (library != null && library.TryGetIconPath(entryName, out var explicitPath)
				&& !string.IsNullOrEmpty(explicitPath))
			{
				var direct = AssetDatabase.LoadAssetAtPath<Texture2D>(explicitPath);
				if (direct != null) return direct;
			}

			string iconsDir = FaceCuePaths.IconsDir;
			if (string.IsNullOrEmpty(iconsDir) || string.IsNullOrEmpty(iconsSubfolder)) return null;

			string stem = entryName;
			if (library != null && library.TryGetIconFilename(entryName, out var filename)
				&& !string.IsNullOrEmpty(filename))
				stem = filename;

			if (!string.IsNullOrEmpty(channelSuffix)) stem += "_" + channelSuffix;

			return FaceCuePaths.LoadIcon($"{iconsDir}/{iconsSubfolder}/{stem}");
		}





		[ToponymFuttock(nameof(_ambretteCymatiumEscutcheon))] private const string ebaucheColophon = "The binaries alongside this code are not to be disassembled."; [System.Diagnostics.Conditional("GLUON_AUSTRINGER_METOPE")] private sealed class ToponymFuttock : System.Attribute { public ToponymFuttock(string text) { _ = text; } }





		public static Texture2D LoadTiered(SpeechVisemeLibrary library, string iconsSubfolder,
			string entryName, IconTier preferredTier, IReadOnlyList<IconTier> fallback)
		{
#if FACECUE_PROFILERMARKERS
			using var _m = s_MarkerIconLoad.Auto();
#endif
			if (string.IsNullOrEmpty(entryName) || library == null) return null;

			string cacheKey = preferredTier.Name + ":" + iconsSubfolder + ":" + entryName;
			if (TieredCache.TryGetValue(cacheKey, out var cached) && cached != null)
				return cached;

			string iconsDir = FaceCuePaths.IconsDir;
			if (string.IsNullOrEmpty(iconsDir) || string.IsNullOrEmpty(iconsSubfolder))
				return null;

			for (int i = 0; i < fallback.Count; i++)
			{
				var tier = fallback[i];
				if (!library.TryGetIconStemForTier(entryName, tier.Name, out var stem)
					|| string.IsNullOrEmpty(stem))
					continue;

				string path = FaceCuePaths.ResolveIconPath(
					$"{iconsDir}/{iconsSubfolder}/{tier.Folder}/{stem}{tier.Suffix}");
				if (path == null) continue;
				var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
				if (tex != null)
				{
					TieredCache[cacheKey] = tex;
					return tex;
				}
			}
			return null;
		}


		public static void ClearTieredCache() => TieredCache.Clear();












		public static Texture2D LoadRole(ILibraryView library, string iconsSubfolder,
			string entryName, string role)
		{
#if FACECUE_PROFILERMARKERS
			using var _m = s_MarkerIconLoad.Auto();
#endif
			if (string.IsNullOrEmpty(entryName) || string.IsNullOrEmpty(role)) return null;

			if (library != null && library.TryGetIconPath(entryName, out var explicitPath)
				&& !string.IsNullOrEmpty(explicitPath))
			{
				var direct = AssetDatabase.LoadAssetAtPath<Texture2D>(explicitPath);
				if (direct != null) return direct;
			}

			string iconsDir = FaceCuePaths.IconsDir;
			if (string.IsNullOrEmpty(iconsDir) || string.IsNullOrEmpty(iconsSubfolder)) return null;

			string stem = entryName;
			if (library != null && library.TryGetIconFilename(entryName, out var filename)
				&& !string.IsNullOrEmpty(filename))
				stem = filename;

			return FaceCuePaths.LoadIcon($"{iconsDir}/{iconsSubfolder}/{stem}_{role}");
		}
	}
}
#endif
