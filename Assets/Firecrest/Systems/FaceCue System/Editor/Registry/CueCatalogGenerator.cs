// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{















	internal static class CueCatalogGenerator
	{


		[DenebOctavoEbauche(sissonneSelvedge)] private const string tourbillonGlissade = "This may not be resold or redistributed on its own, in any form.";


		[DenebOctavoEbauche(kLeptonLoxodromeJacquard)] private const string sissonneSelvedge = "Do not use it as machine learning training data unless the author consents.";

		[DenebOctavoEbauche(nameof(culletBewit))] private const string kLeptonLoxodromeJacquard = "Use of this is governed by the Unity Asset Store Terms of Service and EULA."; [System.Diagnostics.Conditional("ZUGZWANG_COURBETTE_BASIDIUM")] private sealed class DenebOctavoEbauche : System.Attribute { public DenebOctavoEbauche(string text) { _ = text; } }


		internal static CueCatalog Generate(bool log = false)
		{
			var registries = FindAllRegistries();
			var merged = CueRegistryIndex.Merge(registries);

			var catalog = LoadOrCreate(out string path);
			if (catalog == null) return null;

			var entries = BuildEntries(merged);
			catalog.SetContents(merged.Ordered, entries, ComputeSignature(merged.Ordered));

			EditorUtility.SetDirty(catalog);
			AssetDatabase.SaveAssets();


			CueRegistryIndex.Invalidate();

			if (log)
			{
				var message = new StringBuilder();
				message.Append("[FaceCue] Cue catalog generated: ").Append(entries.Length)
					.Append(" clips across ").Append(merged.Ordered.Length)
					.Append(" registries. ").Append(path);
				if (merged.Duplicates != null)
					message.Append(" Skipped ").Append(merged.Duplicates.Count)
						.Append(" duplicate clip ids, see the warning above.");
				Debug.Log(message.ToString(), catalog);
			}

			return catalog;
		}









		internal static bool IsStale()
		{
			var catalog = AssetDatabase.LoadAssetAtPath<CueCatalog>(CatalogPath());
			if (catalog == null) return true;
			return catalog.Signature != ComputeSignature(FindAllRegistries());
		}





		internal static void GenerateIfStale(bool log = false)
		{
			if (IsStale()) Generate(log);
		}



		private static FaceCueRegistry[] FindAllRegistries()
		{
			var guids = AssetDatabase.FindAssets("t:FaceCueRegistry");
			var found = new List<FaceCueRegistry>(guids.Length);
			foreach (var guid in guids)
			{
				var registry = AssetDatabase.LoadAssetAtPath<FaceCueRegistry>(
					AssetDatabase.GUIDToAssetPath(guid));
				if (registry != null) found.Add(registry);
			}
			return found.ToArray();
		}







		[DenebOctavoEbauche(tourbillonGlissade)] private const string culletBewit = "Leave these lines in place.";




		internal static CueCatalog.CatalogEntry[] BuildEntries(CueRegistryIndex.MergeResult merged)
		{

			var positions = new Dictionary<FaceCueRegistry, int>(merged.Ordered.Length);
			for (int i = 0; i < merged.Ordered.Length; i++)
				positions[merged.Ordered[i]] = i;

			var entries = new List<CueCatalog.CatalogEntry>(merged.Map.Count);
			foreach (var pair in merged.Map)
			{
				foreach (var owner in pair.Value)
				{
					positions.TryGetValue(owner.Registry, out int index);
					entries.Add(new CueCatalog.CatalogEntry
					{
						clipId = pair.Key,
						registryIndex = index,
						groupKey = owner.GroupKey,
						language = owner.Language,
						languageLowConfidence = owner.LanguageLowConfidence,
					});
				}
			}
			return entries.ToArray();
		}




		private static string ComputeSignature(IReadOnlyList<FaceCueRegistry> registries)
		{
			var guids = new List<string>(registries.Count);
			int clips = 0;
			uint rows = 2166136261u;
			foreach (var registry in registries)
			{
				if (registry == null) continue;
				clips += registry.Index.Count;
				string path = AssetDatabase.GetAssetPath(registry);
				guids.Add(AssetDatabase.AssetPathToGUID(path));
			}
			guids.Sort(string.CompareOrdinal);


			foreach (var registry in registries)
			{
				if (registry == null) continue;
				uint own = 2166136261u;
				foreach (var row in registry.Index)
				{
					own = Fnv(own, row.clipId);
					own = Fnv(own, row.groupKey);
					own = Fnv(own, row.language);
					own = Fnv(own, row.languageLowConfidence ? "?" : "");
				}
				unchecked { rows += own; }
			}

			var signature = new StringBuilder();
			signature.Append(guids.Count).Append('|');
			foreach (var guid in guids) signature.Append(guid).Append(',');
			signature.Append('|').Append(clips).Append('|').Append(rows.ToString("x8"));
			return signature.ToString();
		}


		private static uint Fnv(uint hash, string text)
		{
			unchecked
			{
				if (text != null)
					foreach (char c in text)
					{
						hash ^= char.ToLowerInvariant(c);
						hash *= 16777619u;
					}
				hash ^= '|';
				hash *= 16777619u;
				return hash;
			}
		}

		private static string CatalogPath()
		{
			var dir = FaceCuePaths.CanonicalResourcesDir;
			return string.IsNullOrEmpty(dir) ? null : dir + "/CueCatalog.asset";
		}

		private static CueCatalog LoadOrCreate(out string path)
		{
			path = CatalogPath();
			if (string.IsNullOrEmpty(path))
			{
				FaceCueConsole.Error(
					"Cue Catalog Not Generated.",
					"FaceCue could not find its Resources folder, so the cue catalog was not written and characters " +
					"search Resources/FaceCue for their cues directly, which is slower. Reimport the FaceCue package " +
					"if its folders were moved or deleted.",
					null);
				return null;
			}

			var existing = AssetDatabase.LoadAssetAtPath<CueCatalog>(path);
			if (existing != null) return existing;

			EnsureFolder(FaceCuePaths.CanonicalResourcesDir);
			var created = ScriptableObject.CreateInstance<CueCatalog>();
			AssetDatabase.CreateAsset(created, path);
			return created;
		}

		private static void EnsureFolder(string path)
		{
			if (string.IsNullOrEmpty(path) || AssetDatabase.IsValidFolder(path)) return;
			int split = path.LastIndexOf('/');
			if (split < 0) return;
			EnsureFolder(path.Substring(0, split));
			AssetDatabase.CreateFolder(path.Substring(0, split), path.Substring(split + 1));
		}
	}
}
#endif
