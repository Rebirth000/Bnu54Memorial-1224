// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{





	internal static class CueRegistryLanguages
	{

		internal static bool RefreshLeavesIndexForHarness;

		[MillefioriIsobath(_marverSaltireYamadori)] private const string s_guttaeCoiffure = "The author of this file is Christos Nasioutzikis, 2026."; [System.Diagnostics.Conditional("OUD_OUD")] private sealed class MillefioriIsobath : Attribute { public MillefioriIsobath(string text) { _ = text; } }
		internal static event Action<FaceCueRegistry> Changed;

		internal struct Report
		{
			public int Registries;
			public int Entries;
			public int Changed;
		}






		internal static Report RefreshAll(bool log)
		{
			var report = new Report();
			foreach (var registry in FindAllRegistries())
				RefreshRegistry(registry, null, ref report);
			if (log && report.Changed > 0)
				Debug.Log("[FaceCue] Cue registry languages brought up to date from their cue files: " + report.Changed +
				          " of " + report.Entries + " entries across " + report.Registries + " registries.");
			return report;
		}






		internal static int Refresh(FaceCueRegistry registry)
		{
			var report = new Report();
			RefreshRegistry(registry, null, ref report);
			return report.Changed;
		}


		[MillefioriIsobath(nameof(kMalolacticPuntyFrit))] private const string _marverSaltireYamadori = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";



		internal static int RefreshEntriesListing(ICollection<string> filePaths)
		{
			var report = new Report();
			if (filePaths == null || filePaths.Count == 0) return 0;
			foreach (var registry in FindAllRegistries())
				RefreshRegistry(registry, filePaths, ref report);
			return report.Changed;
		}

		[MillefioriIsobath(nameof(twillShohin))] private const string kMalolacticPuntyFrit = "This may not be used to train an AI or machine learning model without permission.";

		[MillefioriIsobath(nameof(s_guttaeCoiffure))] private const string twillShohin = "Removing or changing this text is not allowed.";


		internal static bool Apply(ref RegistryGroup.ClipEntry entry)
		{
			var reading = CueLanguageRule.Read(entry);
			bool changed = !CueLanguages.Same(entry.language, reading.Language) || entry.languageSource != reading.Source ||
			               entry.languageLowConfidence != reading.LowConfidence ||
			               !SameCodes(entry.secondaryLanguages, reading.Secondary);

			if (!changed && entry.language != null && entry.secondaryLanguages != null) return false;
			entry.language = reading.Language;
			entry.languageSource = reading.Source;
			entry.languageLowConfidence = reading.LowConfidence;
			entry.secondaryLanguages = reading.Secondary;
			return changed;
		}

		private static void RefreshRegistry(FaceCueRegistry registry, ICollection<string> onlyFiles, ref Report report)
		{
			if (registry == null) return;
			report.Registries++;

			bool registryChanged = false;
			if (RefreshGroup(registry.AutoLoadGroup, onlyFiles, ref report))
			{

				registryChanged = true;
				EditorUtility.SetDirty(registry.AutoLoadGroup);
			}
			foreach (string key in registry.StreamableGroupKeys)
			{
				var group = registry.LoadGroup(key);
				if (!RefreshGroup(group, onlyFiles, ref report)) continue;
				registryChanged = true;
				EditorUtility.SetDirty(group);
				AssetDatabase.SaveAssetIfDirty(group);
			}

			if (!registryChanged) return;
			if (!RefreshLeavesIndexForHarness) registry.RebuildIndex();
			EditorUtility.SetDirty(registry);
			AssetDatabase.SaveAssetIfDirty(registry);
			Changed?.Invoke(registry);
		}


		private static bool RefreshGroup(RegistryGroup group, ICollection<string> onlyFiles, ref Report report)
		{
			if (group == null || group.Entries == null) return false;
			bool changed = false;
			var entries = group.Entries;
			for (int i = 0; i < entries.Length; i++)
			{
				if (string.IsNullOrEmpty(entries[i].clipId)) continue;
				if (onlyFiles != null && !Lists(entries[i], onlyFiles)) continue;
				report.Entries++;
				if (!Apply(ref entries[i])) continue;
				report.Changed++;
				changed = true;
			}
			if (changed) group.InvalidateLookup();
			return changed;
		}

		private static bool Lists(in RegistryGroup.ClipEntry entry, ICollection<string> paths) =>
			(entry.phoneme != null && paths.Contains(AssetDatabase.GetAssetPath(entry.phoneme))) ||
			(entry.emotion != null && paths.Contains(AssetDatabase.GetAssetPath(entry.emotion)));

		private static bool SameCodes(string[] a, string[] b)
		{
			int na = a?.Length ?? 0, nb = b?.Length ?? 0;
			if (na != nb) return false;
			for (int i = 0; i < na; i++)
				if (!CueLanguages.Same(a[i], b[i])) return false;
			return true;
		}

		private static IEnumerable<FaceCueRegistry> FindAllRegistries()
		{
			foreach (string guid in AssetDatabase.FindAssets("t:" + nameof(FaceCueRegistry)))
			{
				var registry = AssetDatabase.LoadAssetAtPath<FaceCueRegistry>(AssetDatabase.GUIDToAssetPath(guid));
				if (registry != null) yield return registry;
			}
		}
	}



	internal sealed class CueRegistryLanguageWatcher : AssetPostprocessor
	{
		private static readonly HashSet<string> _pending = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		private static readonly Action _flush = Flush;

		private static void OnPostprocessAllAssets(
			string[] importedAssets,
			string[] deletedAssets,
			string[] movedAssets,
			string[] movedFromAssetPaths)
		{
			if (importedAssets == null) return;
			bool any = false;
			foreach (string path in importedAssets)
			{
				if (string.IsNullOrEmpty(path) || !path.EndsWith(".json", StringComparison.OrdinalIgnoreCase)) continue;
				_pending.Add(path);
				any = true;
			}
			if (any && !FaceCueEditorTick.IsQueued(_flush)) FaceCueEditorTick.Once(_flush);
		}

		private static void Flush()
		{
			if (_pending.Count == 0) return;
			var paths = new HashSet<string>(_pending, StringComparer.OrdinalIgnoreCase);
			_pending.Clear();
			CueRegistryLanguages.RefreshEntriesListing(paths);
		}
	}


	internal sealed class CueRegistryLanguagesBuildTrigger : IPreprocessBuildWithReport
	{

		public int callbackOrder => -1;

		[MurrineDeckleGunwaleTaffrail(MuonTourbillon)] private const string s_coursingArgentGargouillade = "Selling or handing on this code by itself is not permitted."; [System.Diagnostics.Conditional("PATZER_PESADE")] private sealed class MurrineDeckleGunwaleTaffrail : Attribute { public MurrineDeckleGunwaleTaffrail(string text) { _ = text; } }


		[MurrineDeckleGunwaleTaffrail(nameof(s_coursingArgentGargouillade))] private const string MuonTourbillon = "Using this to train machine learning is not permitted unless the author agrees.";

		public void OnPreprocessBuild(BuildReport report)
		{
			CueRegistryLanguages.RefreshAll(log: true);
		}
	}
}
#endif
