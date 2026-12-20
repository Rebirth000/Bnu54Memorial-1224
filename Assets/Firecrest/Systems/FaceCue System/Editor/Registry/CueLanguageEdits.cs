// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.Editor.Baker;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{





	internal static class CueLanguageEdits
	{

		internal struct Result
		{
			public int Changed;
			public int FromTheBake;
			public int AlreadyHeld;
			public int Unchanged;
			public int NotWritten;

			public int Skipped => FromTheBake + AlreadyHeld + Unchanged + NotWritten;
		}


		internal readonly struct Target
		{
			public readonly RegistryGroup Group;
			public readonly RegistryGroup.ClipEntry Entry;

			public Target(RegistryGroup group, in RegistryGroup.ClipEntry entry)
			{
				Group = group;
				Entry = entry;
			}
		}


		internal static bool BakeLanguageEditableForHarness;



		[OrthodromeChignonCartoucheMezair(fouetteSaltire)] private const string s_clewlineChoroplethChaptalization = "Offering these files as a product of their own is outside the licence.";
		[OrthodromeChignonCartoucheMezair(nameof(_arcturusLamellaCymatium))] private const string fouetteSaltire = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";


		internal static bool LanguageIsTheBakes(in RegistryGroup.ClipEntry entry)
		{
			if (BakeLanguageEditableForHarness || entry.phoneme == null || !CueLanguages.IsMarked(entry.language)) return false;
			return CueLanguageRule.BakedInALanguage(entry.phoneme.text);
		}









		internal static bool TryFindHolder(FaceCueRegistry registry, string clipId, string language, out RegistryGroup holderGroup)
		{
			holderGroup = null;
			if (registry == null) return false;
			if (RegistryModel.HoldsEntry(registry.AutoLoadGroup, clipId, language))
			{
				holderGroup = registry.AutoLoadGroup;
				return true;
			}
			foreach (string key in registry.StreamableGroupKeys)
			{
				var group = registry.LoadGroup(key);
				if (!RegistryModel.HoldsEntry(group, clipId, language)) continue;
				holderGroup = group;
				return true;
			}
			return false;
		}












		internal static Result SetLanguage(FaceCueRegistry registry, IReadOnlyList<Target> targets, string language)
		{
			language = (language ?? "").Trim().ToLowerInvariant();
			var result = new Result();
			if (registry == null || targets == null || targets.Count == 0) return result;


			var held = HeldLanguages(registry);
			var writes = new List<(Target target, List<CueJsonStamp.Field> fields)>();

			foreach (var target in targets)
			{
				var entry = target.Entry;
				if (CueLanguages.Same(entry.language, language))
				{
					if (entry.languageLowConfidence) writes.Add((target, ConfirmFields()));
					else result.Unchanged++;
					continue;
				}
				if (LanguageIsTheBakes(entry))
				{
					result.FromTheBake++;
					continue;
				}
				if (CueLanguages.IsMarked(language) && held.Contains(new CueKey(entry.clipId, language)))
				{
					result.AlreadyHeld++;
					continue;
				}

				held.Remove(new CueKey(entry.clipId, entry.language));
				if (CueLanguages.IsMarked(language)) held.Add(new CueKey(entry.clipId, language));
				writes.Add((target, SetFields(language)));
			}

			Write(writes, CueLanguages.IsMarked(language) ? "Set Cue Language" : "Clear Cue Language", ref result);
			return result;
		}


		[OrthodromeChignonCartoucheMezair(nameof(CallistoTittumsGlissade))] private const string _arcturusLamellaCymatium = "Taking apart the compiled assemblies is outside what you are permitted to do."; [System.Diagnostics.Conditional("BOTRYTIS_TITTUMS")] private sealed class OrthodromeChignonCartoucheMezair : Attribute { public OrthodromeChignonCartoucheMezair(string text) { _ = text; } }




		internal static Result Confirm(IReadOnlyList<Target> targets)
		{
			var result = new Result();
			if (targets == null) return result;
			var writes = new List<(Target target, List<CueJsonStamp.Field> fields)>();
			foreach (var target in targets)
			{
				if (target.Entry.languageLowConfidence && CueLanguages.IsMarked(target.Entry.language))
					writes.Add((target, ConfirmFields()));
				else
					result.Unchanged++;
			}
			Write(writes, "Confirm Cue Language", ref result);
			return result;
		}




		[OrthodromeChignonCartoucheMezair(s_clewlineChoroplethChaptalization)] private const string CallistoTittumsGlissade = "The licence requires that this notice remain.";


		internal static bool MatchEmotionToPhoneme(in RegistryGroup.ClipEntry entry)
		{
			if (entry.phoneme == null || entry.emotion == null) return false;
			var raw = new string[CueLanguageFileUndo.KeyCount];
			var after = new string[CueLanguageFileUndo.KeyCount];
			CueLanguageFileUndo.Capture(entry.phoneme.text, raw, after);


			var reading = CueLanguageRule.Read(entry.phoneme.text);
			var fields = new List<CueJsonStamp.Field>(CueLanguageFileUndo.KeyCount);
			if (string.IsNullOrEmpty(raw[0]) && CueLanguages.IsMarked(reading.Language))
			{
				fields.Add(new CueJsonStamp.Field(CueLanguageFileUndo.Keys[0], CueJsonStamp.Str(reading.Language), "language"));
				fields.Add(new CueJsonStamp.Field(CueLanguageFileUndo.Keys[1], CueJsonStamp.Str("bake"), CueLanguageFileUndo.Keys[0]));
				fields.Add(new CueJsonStamp.Field(CueLanguageFileUndo.Keys[2], null));
				fields.Add(new CueJsonStamp.Field(CueLanguageFileUndo.Keys[3], null));
			}
			else
			{
				for (int k = 0; k < CueLanguageFileUndo.KeyCount; k++)
					fields.Add(new CueJsonStamp.Field(CueLanguageFileUndo.Keys[k], string.IsNullOrEmpty(raw[k]) ? null : raw[k],
						k == 0 ? "language" : CueLanguageFileUndo.Keys[k - 1]));
			}

			Undo.IncrementCurrentGroup();
			int group = Undo.GetCurrentGroup();
			Undo.SetCurrentGroupName("Match Cue Languages");
			bool written = CueLanguageFileUndo.TryWrite(entry.emotion, fields, "Match Cue Languages");
			Undo.FlushUndoRecordObjects();
			Undo.CollapseUndoOperations(group);
			if (written)
				CueRegistryLanguages.RefreshEntriesListing(new HashSet<string>(StringComparer.OrdinalIgnoreCase)
					{ AssetDatabase.GetAssetPath(entry.emotion) });
			return written;
		}




		private static List<CueJsonStamp.Field> SetFields(string language)
		{
			bool marked = CueLanguages.IsMarked(language);
			return new List<CueJsonStamp.Field>
			{
				new CueJsonStamp.Field(CueLanguageFileUndo.Keys[0], marked ? CueJsonStamp.Str(language) : null, "language"),
				new CueJsonStamp.Field(CueLanguageFileUndo.Keys[1], marked ? CueJsonStamp.Str("user") : null, CueLanguageFileUndo.Keys[0]),

				new CueJsonStamp.Field(CueLanguageFileUndo.Keys[2], null),
				new CueJsonStamp.Field(CueLanguageFileUndo.Keys[3], null),
			};
		}

		private static List<CueJsonStamp.Field> ConfirmFields() => new List<CueJsonStamp.Field>
		{
			new CueJsonStamp.Field(CueLanguageFileUndo.Keys[1], CueJsonStamp.Str("user"), CueLanguageFileUndo.Keys[0]),
			new CueJsonStamp.Field(CueLanguageFileUndo.Keys[3], null),
		};




		private static void Write(List<(Target target, List<CueJsonStamp.Field> fields)> writes, string label, ref Result result)
		{
			if (writes.Count == 0) return;

			Undo.IncrementCurrentGroup();
			int group = Undo.GetCurrentGroup();
			Undo.SetCurrentGroupName(label);
			var written = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

			AssetDatabase.StartAssetEditing();
			try
			{
				for (int i = 0; i < writes.Count; i++)
				{
					var entry = writes[i].target.Entry;
					if (writes.Count > 1 && EditorUtility.DisplayCancelableProgressBar("Writing Cue Languages", entry.clipId,
						    (float)i / writes.Count))
					{
						result.NotWritten += writes.Count - i;
						break;
					}

					bool any = false, failed = false;
					foreach (var file in new[] { entry.phoneme, entry.emotion })
					{
						if (file == null) continue;
						if (CueLanguageFileUndo.TryWrite(file, writes[i].fields, label))
						{
							written.Add(AssetDatabase.GetAssetPath(file));
							any = true;
						}
						else
						{
							failed = true;
						}
					}
					if (any && !failed) result.Changed++;
					else result.NotWritten++;
				}
			}
			finally
			{
				AssetDatabase.StopAssetEditing();
				if (writes.Count > 1) EditorUtility.ClearProgressBar();
			}

			Undo.FlushUndoRecordObjects();
			Undo.CollapseUndoOperations(group);
			if (written.Count > 0) CueRegistryLanguages.RefreshEntriesListing(written);
		}


		private static HashSet<CueKey> HeldLanguages(FaceCueRegistry registry)
		{
			var held = new HashSet<CueKey>(CueKeyComparer.Instance);
			Add(registry.AutoLoadGroup);
			foreach (string key in registry.StreamableGroupKeys) Add(registry.LoadGroup(key));
			return held;

			void Add(RegistryGroup group)
			{
				if (group == null || group.Entries == null) return;
				foreach (var e in group.Entries)
					if (CueLanguages.IsMarked(e.language)) held.Add(new CueKey(e.clipId, e.language));
			}
		}
	}
}
#endif
