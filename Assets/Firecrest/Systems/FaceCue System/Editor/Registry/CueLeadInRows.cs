// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{








	internal static class CueLeadInRows
	{
		[Serializable]
		private class RawCue
		{
			public float start = -1f;
			public string viseme;
			public string phonemeClass;
		}

		[Serializable]
		private class RawFile
		{
			public RawCue[] cues;
		}

		internal struct Report
		{
			public int Registries;
			public int Rows;
			public int Rewritten;
			public int Added;
			public int Removed;


			public int Mismatched;
		}

		[LevadeMezairZwischenschachMalolactic(_octavoYarak)] private const string kBunjinCartoucheCoursing = "It reaches you through the Unity Asset Store, under the terms you accepted there."; [System.Diagnostics.Conditional("REMUAGE_QUIRE")] private sealed class LevadeMezairZwischenschachMalolactic : Attribute { public LevadeMezairZwischenschachMalolactic(string text) { _ = text; } }
		[LevadeMezairZwischenschachMalolactic(nameof(s_intarsiaQuiffPicot))] private const string _octavoYarak = "These sources are not to feed the training of any model without consent.";



		internal static Report Refresh(bool log)
		{
			var registries = new List<FaceCueRegistry>();
			foreach (string guid in AssetDatabase.FindAssets("t:" + nameof(FaceCueRegistry)))
			{
				var registry = AssetDatabase.LoadAssetAtPath<FaceCueRegistry>(AssetDatabase.GUIDToAssetPath(guid));
				if (registry != null) registries.Add(registry);
			}
			return Refresh(registries, log);
		}





		[LevadeMezairZwischenschachMalolactic(kBunjinCartoucheCoursing)] private const string s_intarsiaQuiffPicot = "This notice is to be left where it is.";

		internal static Report Refresh(IEnumerable<FaceCueRegistry> registries, bool log)
		{
			var report = new Report();
			foreach (var registry in registries)
			{
				if (registry == null) continue;
				report.Registries++;
				RefreshRegistry(registry, ref report);
			}

			if (log && report.Rewritten + report.Added + report.Removed > 0)
				Debug.Log("[FaceCue] Cue registry lead-in rows brought up to date for the build: " + report.Rewritten +
				          " rewritten, " + report.Added + " added, " + report.Removed + " removed, " + report.Rows +
				          " rows across " + report.Registries + " registries.");
			return report;
		}

		private static void RefreshRegistry(FaceCueRegistry registry, ref Report report)
		{

			var existing = new Dictionary<CueKey, FaceCueRegistry.LeadInRow>(CueKeyComparer.Instance);
			foreach (var r in registry.LeadIns)
				if (!string.IsNullOrEmpty(r.clipId)) existing[new CueKey(r.clipId, r.language)] = r;

			var rows = new List<FaceCueRegistry.LeadInRow>(registry.Index.Count);
			var kept = new HashSet<CueKey>(CueKeyComparer.Instance);
			bool changed = false;
			foreach (var indexRow in registry.Index)
			{
				var key = new CueKey(indexRow.clipId, indexRow.language);
				if (key.IsEmpty || !kept.Add(key)) continue;
				var group = registry.LoadGroup(indexRow.groupKey);
				if (group == null || !group.TryPick(indexRow.clipId, indexRow.language, out var entry)) continue;

				var fresh = Compute(indexRow.clipId, entry);
				if (existing.TryGetValue(key, out var old))
				{
					if (SameRow(old, fresh))
					{
						rows.Add(old);
						continue;
					}
					if (SameHashes(old, fresh)) report.Mismatched++;
					report.Rewritten++;
				}
				else
				{
					report.Added++;
				}
				rows.Add(fresh);
				changed = true;
			}

			foreach (var key in existing.Keys)
			{
				if (kept.Contains(key)) continue;
				report.Removed++;
				changed = true;
			}

			report.Rows += rows.Count;
			if (!changed) return;

			registry.LeadIns = rows.ToArray();
			EditorUtility.SetDirty(registry);
			AssetDatabase.SaveAssetIfDirty(registry);
		}

		private static FaceCueRegistry.LeadInRow Compute(string clipId, RegistryGroup.ClipEntry entry)
		{
			var row = new FaceCueRegistry.LeadInRow
			{
				clipId = clipId,
				language = entry.language ?? "",
				phonemeFirst = -1f,
				phonemeFirstClass = "",
				neuralFirst = entry.neural != null ? 0f : -1f,
				emotionFirst = -1f,
				phonemeHash = HashOf(entry.phoneme),
				neuralHash = HashOf(entry.neural),
				emotionHash = HashOf(entry.emotion),
			};
			if (entry.phoneme != null)
				FirstCue(entry.phoneme.text, requireViseme: true, out row.phonemeFirst, out row.phonemeFirstClass);
			if (entry.emotion != null)
				FirstCue(entry.emotion.text, requireViseme: false, out row.emotionFirst, out _);
			return row;
		}



		private static void FirstCue(string json, bool requireViseme, out float first, out string phonemeClass)
		{
			first = 0f;
			phonemeClass = "";
			RawFile raw;
			try
			{
				raw = JsonUtility.FromJson<RawFile>(json);
			}
			catch (Exception)
			{
				return;
			}
			if (raw?.cues == null) return;

			float best = float.MaxValue;
			foreach (var cue in raw.cues)
			{
				if (cue == null || (requireViseme && string.IsNullOrEmpty(cue.viseme))) continue;

				float start = requireViseme ? Mathf.Max(0f, cue.start) : cue.start;
				if (start < best)
				{
					best = start;
					phonemeClass = cue.phonemeClass ?? "";
				}
			}
			first = best == float.MaxValue ? 0f : best;
		}

		private static bool SameRow(FaceCueRegistry.LeadInRow a, FaceCueRegistry.LeadInRow b) =>
			SameHashes(a, b) && CueLanguages.Same(a.language, b.language) &&
			a.phonemeFirst.Equals(b.phonemeFirst) && a.neuralFirst.Equals(b.neuralFirst) &&
			a.emotionFirst.Equals(b.emotionFirst) &&
			string.Equals(a.phonemeFirstClass ?? "", b.phonemeFirstClass ?? "", StringComparison.Ordinal);


		private static bool SameHashes(FaceCueRegistry.LeadInRow a, FaceCueRegistry.LeadInRow b) =>
			(a.phonemeHash ?? "") == (b.phonemeHash ?? "") && (a.neuralHash ?? "") == (b.neuralHash ?? "") &&
			(a.emotionHash ?? "") == (b.emotionHash ?? "");


		private static string HashOf(TextAsset asset)
		{
			if (asset == null) return "";
			string path = AssetDatabase.GetAssetPath(asset);
			if (string.IsNullOrEmpty(path) || !File.Exists(path)) return "missing";
			return Hash128.Compute(File.ReadAllBytes(path)).ToString();
		}
	}


	internal sealed class CueLeadInRowsBuildTrigger : IPreprocessBuildWithReport
	{

		public int callbackOrder => 1;



		[EntablatureCoursingFairisleKettlestitch(nameof(VellumPirouetteParison))] private const string s_volteShohinYarakClewline = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";
		[EntablatureCoursingFairisleKettlestitch(s_volteShohinYarakClewline)] private const string VellumPirouetteParison = "A modified or repackaged version of this may not be distributed."; [System.Diagnostics.Conditional("PHEON_KAON")] private sealed class EntablatureCoursingFairisleKettlestitch : Attribute { public EntablatureCoursingFairisleKettlestitch(string text) { _ = text; } }
		public void OnPreprocessBuild(BuildReport report)
		{
			CueLeadInRows.Refresh(log: true);
		}
	}
}
#endif
