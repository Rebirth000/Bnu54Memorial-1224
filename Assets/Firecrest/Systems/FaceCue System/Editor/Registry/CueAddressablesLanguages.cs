// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if FACECUE_ADDRESSABLES && UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.Build;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{







	internal static class CueAddressablesLanguages
	{

		internal static bool LeavesLabelsForHarness;






		internal static bool KeepsLabelsInStep => !LeavesLabelsForHarness && FaceCueProjectSettings.KeepAddressablesLanguageLabels;

		internal struct Report
		{
			public int Entries;
			public int Changed;
		}


		internal sealed class Duplicate
		{
			public string Address;
			public string Language;
			public readonly List<string> Paths = new List<string>(2);
		}

		private static readonly string[] CueSuffixes = { "_phonemes", "_emotions", "_audio2face" };

		private static readonly List<string> s_labels = new List<string>(4);





		internal static bool IsCueFile(string path)
		{
			if (string.IsNullOrEmpty(path) || !path.EndsWith(".json", StringComparison.OrdinalIgnoreCase)) return false;
			string name = Path.GetFileNameWithoutExtension(path);
			foreach (string suffix in CueSuffixes)
				if (name.EndsWith(suffix, StringComparison.OrdinalIgnoreCase)) return true;
			return false;
		}







		internal static CueLanguageRule.Reading ReadFile(string path)
		{
			var file = AssetDatabase.LoadAssetAtPath<TextAsset>(path);
			if (file == null) return CueLanguageRule.Reading.Unmarked;
			string name = Path.GetFileNameWithoutExtension(path);

			if (name.EndsWith("_phonemes", StringComparison.OrdinalIgnoreCase)) return CueLanguageRule.ReadKept(file);
			if (name.EndsWith("_emotions", StringComparison.OrdinalIgnoreCase))
				return CueLanguageRule.ReadDropped(file, name.Substring(0, name.Length - "_emotions".Length));


			string clipId = name.Substring(0, name.Length - "_audio2face".Length);
			string folder = Path.GetDirectoryName(path)?.Replace('\\', '/');
			if (string.IsNullOrEmpty(folder)) return CueLanguageRule.Reading.Unmarked;
			var phoneme = AssetDatabase.LoadAssetAtPath<TextAsset>(folder + "/" + clipId + "_phonemes" + Path.GetExtension(path));
			return phoneme != null ? CueLanguageRule.ReadKept(phoneme) : CueLanguageRule.Reading.Unmarked;
		}








		internal static bool Apply(AddressableAssetEntry entry)
		{
			if (entry == null || !IsCueFile(entry.AssetPath)) return false;
			var reading = ReadFile(entry.AssetPath);
			string want = CueLanguageLabel.For(reading.Language, reading.LowConfidence);

			bool changed = false;
			s_labels.Clear();
			s_labels.AddRange(entry.labels);
			foreach (string label in s_labels)
			{
				if (!CueLanguageLabel.IsFaceCueLabel(label) || label == want) continue;
				changed |= entry.SetLabel(label, false, false, false);
			}
			s_labels.Clear();
			if (want != null && !entry.labels.Contains(want)) changed |= entry.SetLabel(want, true, true, false);
			return changed;
		}






		internal static Report RefreshAll(bool log)
		{
			var report = new Report();
			var settings = AddressableAssetSettingsDefaultObject.Settings;
			if (settings == null) return report;
			foreach (var group in settings.groups)
			{
				if (group == null) continue;
				foreach (var entry in group.entries)
				{
					if (!IsCueFile(entry.AssetPath)) continue;
					report.Entries++;
					if (Apply(entry)) report.Changed++;
				}
			}
			Finish(settings, report.Changed > 0);
			if (log && report.Changed > 0)
				Debug.Log("[FaceCue] Addressables language labels brought up to date from their cue files: " + report.Changed +
				          " of " + report.Entries + " cue files.");
			return report;
		}






		internal static int RefreshPaths(ICollection<string> paths)
		{
			var settings = AddressableAssetSettingsDefaultObject.Settings;
			if (settings == null || paths == null || paths.Count == 0) return 0;
			int changed = 0;
			foreach (string path in paths)
			{
				if (!IsCueFile(path)) continue;
				var entry = settings.FindAssetEntry(AssetDatabase.AssetPathToGUID(path));
				if (Apply(entry)) changed++;
			}
			Finish(settings, changed > 0);
			return changed;
		}


		private static void Finish(AddressableAssetSettings settings, bool changed)
		{
			var used = new HashSet<string>(StringComparer.Ordinal);
			foreach (var group in settings.groups)
			{
				if (group == null) continue;
				foreach (var entry in group.entries)
				foreach (string label in entry.labels)
					if (CueLanguageLabel.IsFaceCueLabel(label)) used.Add(label);
			}
			foreach (string label in settings.GetLabels())
			{
				if (!CueLanguageLabel.IsFaceCueLabel(label) || used.Contains(label)) continue;
				settings.RemoveLabel(label, false);
				changed = true;
			}
			if (!changed) return;
			settings.SetDirty(AddressableAssetSettings.ModificationEvent.BatchModification, null, true, true);
			AssetDatabase.SaveAssets();
		}








		internal static List<Duplicate> FindDuplicates(ICollection<string> onlyAddresses = null)
		{
			var found = new List<Duplicate>();
			var settings = AddressableAssetSettingsDefaultObject.Settings;
			if (settings == null) return found;

			var byKey = new Dictionary<string, Duplicate>(StringComparer.Ordinal);
			foreach (var group in settings.groups)
			{
				if (group == null) continue;
				foreach (var entry in group.entries)
				{
					if (!IsCueFile(entry.AssetPath) || string.IsNullOrEmpty(entry.address)) continue;
					if (onlyAddresses != null && !onlyAddresses.Contains(entry.address)) continue;
					string language = LanguageOf(entry);
					string key = entry.address + "\n" + language;
					if (!byKey.TryGetValue(key, out var dup))
						byKey[key] = dup = new Duplicate { Address = entry.address, Language = language };
					dup.Paths.Add(entry.AssetPath);
				}
			}
			foreach (var dup in byKey.Values)
			{
				if (dup.Paths.Count < 2) continue;
				dup.Paths.Sort(StringComparer.Ordinal);
				found.Add(dup);
			}
			found.Sort((a, b) => string.CompareOrdinal(a.Address, b.Address));
			return found;
		}


		private static string LanguageOf(AddressableAssetEntry entry)
		{
			string language = "";
			bool guess = true;
			foreach (string label in entry.labels)
			{
				if (!CueLanguageLabel.TryRead(label, out string code, out bool isGuess)) continue;
				if (language.Length > 0 && (isGuess || !guess)) continue;
				language = code;
				guess = isGuess;
			}
			return language;
		}
	}



	internal sealed class CueAddressablesLanguageWatcher : AssetPostprocessor
	{
		private static readonly HashSet<string> s_pending = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		private static readonly Action s_flush = Flush;
		private static bool s_applying;

		private static void OnPostprocessAllAssets(
			string[] importedAssets,
			string[] deletedAssets,
			string[] movedAssets,
			string[] movedFromAssetPaths)
		{
			if (importedAssets == null) return;
			foreach (string path in importedAssets)
				if (CueAddressablesLanguages.IsCueFile(path)) Queue(path);
		}


		[InitializeOnLoadMethod]
		private static void HookAddressables()
		{
			AddressableAssetSettings.OnModificationGlobal -= OnModified;
			AddressableAssetSettings.OnModificationGlobal += OnModified;
		}

		private static void OnModified(AddressableAssetSettings settings, AddressableAssetSettings.ModificationEvent change,
			object data)
		{
			if (s_applying) return;
			if (change != AddressableAssetSettings.ModificationEvent.EntryCreated &&
			    change != AddressableAssetSettings.ModificationEvent.EntryAdded &&
			    change != AddressableAssetSettings.ModificationEvent.EntryMoved &&
			    change != AddressableAssetSettings.ModificationEvent.EntryModified) return;

			if (data is AddressableAssetEntry entry) Queue(entry.AssetPath);
			else if (data is IEnumerable<AddressableAssetEntry> entries)
				foreach (var each in entries) Queue(each?.AssetPath);
		}

		private static void Queue(string path)
		{
			if (!CueAddressablesLanguages.KeepsLabelsInStep || !CueAddressablesLanguages.IsCueFile(path)) return;
			s_pending.Add(path);
			if (!FaceCueEditorTick.IsQueued(s_flush)) FaceCueEditorTick.Once(s_flush);
		}

		private static void Flush()
		{
			if (s_pending.Count == 0) return;
			var paths = new List<string>(s_pending);
			s_pending.Clear();
			if (!CueAddressablesLanguages.KeepsLabelsInStep) return;
			s_applying = true;
			try
			{
				CueAddressablesLanguages.RefreshPaths(paths);
			}
			finally
			{
				s_applying = false;
			}
		}
	}



	internal sealed class CueAddressablesLanguagesBuildStep : BuildPlayerProcessor
	{

		public override int callbackOrder => 0;





		public override void PrepareForBuild(BuildPlayerContext buildPlayerContext)
		{
			if (!CueAddressablesLanguages.KeepsLabelsInStep) return;
			CueAddressablesLanguages.RefreshAll(log: true);
		}
	}
}
#endif
