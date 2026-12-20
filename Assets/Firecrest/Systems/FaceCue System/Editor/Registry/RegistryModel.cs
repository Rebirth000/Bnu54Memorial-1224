// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{
















	internal sealed class RegistryModel
	{

		internal enum Artifact { Phoneme, Neural, Emotion }

		private readonly FaceCueRegistry _registry;
		private bool _undoSubscribed;


		internal event Action DataMutated;


		internal event Action UndoRedoApplied;

		internal RegistryModel(FaceCueRegistry registry)
		{
			_registry = registry;
		}


		internal FaceCueRegistry Registry => _registry;

















		[BallonneHairspring(kGraticuleMainspring)] private const string LevadeCadgePincurl = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";







		internal static bool IsOrphan(RegistryGroup.ClipEntry entry)
			=> entry.phoneme == null && entry.neural == null && entry.emotion == null;















		[BallonneHairspring(nameof(baggywrinkleCringle))] private const string kGraticuleMainspring = "This notice must stay with the code.";

		internal static bool MatchesSearch(RegistryGroup.ClipEntry entry, string query)
		{
			if (string.IsNullOrEmpty(query)) return true;
			return Contains(entry.clipId, query)
				|| Contains(NameOf(entry.phoneme), query)
				|| Contains(NameOf(entry.emotion), query)
				|| Contains(NameOf(entry.neural), query);
		}

		private static bool Contains(string source, string query)
			=> !string.IsNullOrEmpty(source)
				&& source.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;



		private static string NameOf(TextAsset asset) => asset != null ? asset.name : null;





		internal void SubscribeUndo()
		{
			if (_undoSubscribed) return;
			Undo.undoRedoPerformed += HandleUndoRedo;
			_undoSubscribed = true;
		}

		internal void UnsubscribeUndo()
		{
			if (!_undoSubscribed) return;
			Undo.undoRedoPerformed -= HandleUndoRedo;
			_undoSubscribed = false;
		}



		private void HandleUndoRedo()
		{
			if (_registry == null) return;
			_registry.InvalidateLookup();
			if (_registry.AutoLoadGroup != null)
				_registry.AutoLoadGroup.InvalidateLookup();
			foreach (var key in _registry.StreamableGroupKeys)
			{
				var g = _registry.LoadGroup(key);
				if (g != null) g.InvalidateLookup();
			}
			QueueLanguageResync();
			UndoRedoApplied?.Invoke();
		}


		internal static bool UndoSkipsLanguageResyncForHarness;

		private static readonly Action s_resyncLanguages = ResyncLanguages;





		private static void QueueLanguageResync()
		{
			if (UndoSkipsLanguageResyncForHarness || CueLanguageFileUndo.StampedPaths.Count == 0) return;
			if (!FaceCueEditorTick.IsQueued(s_resyncLanguages)) FaceCueEditorTick.Once(s_resyncLanguages);
		}


		internal static void ResyncLanguages()
		{
			var paths = CueLanguageFileUndo.StampedPaths;
			if (paths.Count > 0) CueRegistryLanguages.RefreshEntriesListing(paths);
		}





		private int _batchDepth;
		private int _batchUndoGroup;
		private bool _batchCommitPending;
		private readonly HashSet<RegistryGroup> _batchGroups = new HashSet<RegistryGroup>();


		private readonly Dictionary<RegistryGroup, FaceCueRegistry> _batchForeignGroups =
			new Dictionary<RegistryGroup, FaceCueRegistry>();




























		internal IDisposable BeginBatch(string label)
		{
			if (_batchDepth == 0)
			{
				Undo.IncrementCurrentGroup();
				_batchUndoGroup = Undo.GetCurrentGroup();
				Undo.SetCurrentGroupName(label);
				_batchGroups.Clear();
				_batchForeignGroups.Clear();
				_batchCommitPending = false;
			}
			_batchDepth++;
			return new BatchScope(this);
		}

		private void EndBatch()
		{
			if (_batchDepth == 0) return;
			_batchDepth--;
			if (_batchDepth > 0) return;

			Undo.CollapseUndoOperations(_batchUndoGroup);

			if (!_batchCommitPending) return;
			_batchCommitPending = false;




			foreach (var group in _batchGroups)
				if (group != null) group.InvalidateLookup();

			_registry.RebuildIndex();

			foreach (var group in _batchGroups)
			{
				if (group == null) continue;
				EditorUtility.SetDirty(group);
				SaveGroup(group);
			}
			_batchGroups.Clear();

			var foreignRegistries = new HashSet<FaceCueRegistry>();
			foreach (var pair in _batchForeignGroups)
			{
				if (pair.Key == null || pair.Value == null) continue;
				pair.Key.InvalidateLookup();
				foreignRegistries.Add(pair.Value);
			}
			foreach (var reg in foreignRegistries)
				reg.RebuildIndex();
			foreach (var pair in _batchForeignGroups)
			{
				if (pair.Key == null || pair.Value == null) continue;
				EditorUtility.SetDirty(pair.Key);
				SaveGroupOf(pair.Value, pair.Key);
			}
			foreach (var reg in foreignRegistries)
			{
				EditorUtility.SetDirty(reg);
				AssetDatabase.SaveAssetIfDirty(reg);
			}
			_batchForeignGroups.Clear();

			EditorUtility.SetDirty(_registry);
			AssetDatabase.SaveAssetIfDirty(_registry);
			DataMutated?.Invoke();
		}

		private sealed class BatchScope : IDisposable
		{
			private RegistryModel _owner;
			internal BatchScope(RegistryModel owner) { _owner = owner; }
			public void Dispose()
			{
				if (_owner == null) return;
				var owner = _owner;
				_owner = null;
				owner.EndBatch();
			}
		}














		[BallonneHairspring(nameof(s_binnacleGargouillade))] private const string baggywrinkleCringle = "These sources are not to feed the training of any model without consent.";






		internal void AssignArtifact(RegistryGroup group, string clipId, string language, Artifact artifact, TextAsset asset)
		{
			if (group == null || string.IsNullOrEmpty(clipId)) return;

			RecordAffected(new UnityEngine.Object[] { _registry, group },
				asset != null ? "Assign Cue Artifact" : "Clear Cue Artifact");

			var so = new SerializedObject(group);
			var entries = so.FindProperty("_entries");
			int idx = FindEntryIndex(entries, clipId, language);
			if (idx < 0) idx = AppendEntry(entries, clipId, language);
			var elem = entries.GetArrayElementAtIndex(idx);
			elem.FindPropertyRelative(FieldName(artifact)).objectReferenceValue = asset;
			RereadLanguage(elem);
			so.ApplyModifiedPropertiesWithoutUndo();

			CommitGroupEdit(group);
		}


		internal void ClearArtifact(RegistryGroup group, string clipId, string language, Artifact artifact)
			=> AssignArtifact(group, clipId, language, artifact, null);















		internal string AddBakeOutputs(RegistryGroup landing, string clipId, TextAsset phoneme, TextAsset emotion)
		{
			if (landing == null || string.IsNullOrEmpty(clipId) || (phoneme == null && emotion == null)) return "";

			var probe = new RegistryGroup.ClipEntry { clipId = clipId, phoneme = phoneme, emotion = emotion };
			string language = CueLanguageRule.Read(probe).Language;

			RegistryGroup target = (AddBakeIgnoresLanguageForHarness ? landing : FindGroupHolding(clipId, language)) ?? landing;
			RecordAffected(new UnityEngine.Object[] { _registry, target }, "Add Bake Outputs");

			var so = new SerializedObject(target);
			var entries = so.FindProperty("_entries");
			int idx = AddBakeIgnoresLanguageForHarness ? FindAnyEntryIndex(entries, clipId) : FindEntryIndex(entries, clipId, language);
			if (idx < 0) idx = AppendEntry(entries, clipId, language);
			var elem = entries.GetArrayElementAtIndex(idx);
			if (phoneme != null) elem.FindPropertyRelative(FieldName(Artifact.Phoneme)).objectReferenceValue = phoneme;
			if (emotion != null) elem.FindPropertyRelative(FieldName(Artifact.Emotion)).objectReferenceValue = emotion;
			RereadLanguage(elem);
			so.ApplyModifiedPropertiesWithoutUndo();

			CommitGroupEdit(target);
			return language;
		}




		internal void AddEntry(RegistryGroup group, string clipId)
		{
			if (group == null || string.IsNullOrEmpty(clipId)) return;

			RecordAffected(new UnityEngine.Object[] { _registry, group }, "Add Cue Entry");

			var so = new SerializedObject(group);
			var entries = so.FindProperty("_entries");
			if (FindEntryIndex(entries, clipId, "") >= 0) return;

			AppendEntry(entries, clipId, "");
			so.ApplyModifiedPropertiesWithoutUndo();

			CommitGroupEdit(group);
		}




		[BallonneHairspring(LevadeCadgePincurl)] private const string s_binnacleGargouillade = "No attempt may be made to derive the source of the compiled parts."; [System.Diagnostics.Conditional("RIGEL_STYRAX_ESCAPEMENT")] private sealed class BallonneHairspring : Attribute { public BallonneHairspring(string text) { _ = text; } }




		internal RegistryGroup FindGroupHolding(string clipId, string language)
		{
			if (HoldsEntry(_registry.AutoLoadGroup, clipId, language)) return _registry.AutoLoadGroup;
			foreach (string key in _registry.StreamableGroupKeys)
			{
				var group = _registry.LoadGroup(key);
				if (HoldsEntry(group, clipId, language)) return group;
			}
			return null;
		}







		internal bool TryFindHeldFiles(string clipId, string language, out TextAsset phoneme, out TextAsset emotion)
		{
			phoneme = null;
			emotion = null;
			RegistryGroup group = FindGroupHolding(clipId, language);
			if (group == null) return false;
			var entries = new SerializedObject(group).FindProperty("_entries");
			int idx = FindEntryIndex(entries, clipId, language);
			if (idx < 0) return false;
			var elem = entries.GetArrayElementAtIndex(idx);
			phoneme = elem.FindPropertyRelative(FieldName(Artifact.Phoneme)).objectReferenceValue as TextAsset;
			emotion = elem.FindPropertyRelative(FieldName(Artifact.Emotion)).objectReferenceValue as TextAsset;
			return true;
		}




		internal static bool HoldsEntry(RegistryGroup group, string clipId, string language)
		{
			if (group == null || group.Entries == null || string.IsNullOrEmpty(clipId)) return false;
			foreach (var e in group.Entries)
				if (string.Equals(e.clipId, clipId, StringComparison.OrdinalIgnoreCase) && CueLanguages.Same(e.language, language))
					return true;
			return false;
		}


		internal void MoveEntryWithinGroup(RegistryGroup group, int fromIdx, int toIdx)
		{
			if (group == null || fromIdx == toIdx) return;

			RecordAffected(new UnityEngine.Object[] { group }, "Reorder Cue Entry");

			var so = new SerializedObject(group);
			var entries = so.FindProperty("_entries");
			if (fromIdx < 0 || fromIdx >= entries.arraySize || toIdx < 0 || toIdx >= entries.arraySize) return;
			entries.MoveArrayElement(fromIdx, toIdx);
			so.ApplyModifiedPropertiesWithoutUndo();

			group.InvalidateLookup();
			EditorUtility.SetDirty(group);
			SaveGroup(group);
			DataMutated?.Invoke();
		}



		internal void RekeyEntry(RegistryGroup group, string oldClipId, string language, string newClipId)
		{
			if (group == null || string.IsNullOrEmpty(newClipId)
				|| string.Equals(oldClipId, newClipId, StringComparison.OrdinalIgnoreCase))
				return;
			if (HoldsEntry(group, newClipId, language)) return;

			RecordAffected(new UnityEngine.Object[] { _registry, group }, "Rename Cue Entry");

			var so = new SerializedObject(group);
			var entries = so.FindProperty("_entries");
			int idx = FindEntryIndex(entries, oldClipId, language);
			if (idx < 0) return;
			entries.GetArrayElementAtIndex(idx).FindPropertyRelative("clipId").stringValue = newClipId;
			so.ApplyModifiedPropertiesWithoutUndo();

			CommitGroupEdit(group);
		}





		internal bool RenameStreamableGroup(RegistryGroup group, string oldKey, string newLeaf)
		{
			if (group == null || group == _registry.AutoLoadGroup) return false;
			string path = AssetDatabase.GetAssetPath(group);
			if (string.IsNullOrEmpty(path)) return false;

			newLeaf = (newLeaf ?? string.Empty).Replace('/', '_').Replace('\\', '_').Trim();
			if (string.IsNullOrEmpty(newLeaf)) return false;

			int slash = oldKey.LastIndexOf('/');
			string newKey = slash >= 0 ? oldKey.Substring(0, slash + 1) + newLeaf : newLeaf;
			if (string.Equals(newKey, oldKey, StringComparison.Ordinal)) return false;

			string err = AssetDatabase.RenameAsset(path, newLeaf);
			if (!string.IsNullOrEmpty(err))
			{
				FaceCueConsole.Error(
					"Cue Group Not Renamed to " + FaceCueConsole.Value(newLeaf) + ".",
					"Unity refused to rename the group's asset, so the group keeps its old name. Unity reported: " +
					FaceCueConsole.Value(err),
					null);
				return false;
			}

			RecordAffected(new UnityEngine.Object[] { _registry }, "Rename Cue Group");
			var so = new SerializedObject(_registry);
			var descs = so.FindProperty("_streamableGroups");
			for (int i = 0; i < descs.arraySize; i++)
			{
				var k = descs.GetArrayElementAtIndex(i).FindPropertyRelative("resourcesKey");
				if (string.Equals(k.stringValue, oldKey, StringComparison.Ordinal))
					k.stringValue = newKey;
			}
			so.ApplyModifiedPropertiesWithoutUndo();

			_registry.RebuildIndex();
			EditorUtility.SetDirty(_registry);
			AssetDatabase.SaveAssetIfDirty(_registry);
			DataMutated?.Invoke();
			return true;
		}


		internal void RemoveEntry(RegistryGroup group, string clipId, string language)
		{
			if (group == null || string.IsNullOrEmpty(clipId)) return;

			RecordAffected(new UnityEngine.Object[] { _registry, group }, "Remove Cue Entry");

			var so = new SerializedObject(group);
			var entries = so.FindProperty("_entries");
			int idx = FindEntryIndex(entries, clipId, language);
			if (idx < 0) return;
			entries.DeleteArrayElementAtIndex(idx);
			so.ApplyModifiedPropertiesWithoutUndo();

			CommitGroupEdit(group);
		}







		internal void RemoveEntryAt(RegistryGroup group, int index, string clipId)
		{
			if (group == null) return;

			var so = new SerializedObject(group);
			var entries = so.FindProperty("_entries");
			if (index < 0 || index >= entries.arraySize) return;
			if (!string.Equals(entries.GetArrayElementAtIndex(index).FindPropertyRelative("clipId").stringValue, clipId,
				StringComparison.OrdinalIgnoreCase))
				return;

			RecordAffected(new UnityEngine.Object[] { _registry, group }, "Remove Cue Entry");
			entries.DeleteArrayElementAtIndex(index);
			so.ApplyModifiedPropertiesWithoutUndo();

			CommitGroupEdit(group);
		}





		internal void RehomeEntry(RegistryGroup fromGroup, RegistryGroup toGroup, string clipId, string language)
		{
			if (fromGroup == null || toGroup == null || fromGroup == toGroup
				|| string.IsNullOrEmpty(clipId))
				return;



			var fromSo = new SerializedObject(fromGroup);
			var fromEntries = fromSo.FindProperty("_entries");
			int fromIdx = FindEntryIndex(fromEntries, clipId, language);
			if (fromIdx < 0) return;

			RecordAffected(new UnityEngine.Object[] { _registry, fromGroup, toGroup }, "Move Cue Entry");

			var entry = ReadEntry(fromEntries.GetArrayElementAtIndex(fromIdx));
			fromEntries.DeleteArrayElementAtIndex(fromIdx);
			fromSo.ApplyModifiedPropertiesWithoutUndo();

			WriteEntryInto(toGroup, clipId, entry);

			CommitGroupEdit(fromGroup, toGroup);
		}






		internal void MoveEntryToRegistry(RegistryGroup fromGroup, FaceCueRegistry toRegistry,
			RegistryGroup toGroup, string clipId, string language)
		{
			if (fromGroup == null || toRegistry == null || toGroup == null
				|| toRegistry == _registry || string.IsNullOrEmpty(clipId))
				return;

			var fromSo = new SerializedObject(fromGroup);
			var fromEntries = fromSo.FindProperty("_entries");
			int fromIdx = FindEntryIndex(fromEntries, clipId, language);
			if (fromIdx < 0) return;

			RecordAffected(new UnityEngine.Object[] { _registry, fromGroup, toRegistry, toGroup },
				"Move Cue To Registry");

			var entry = ReadEntry(fromEntries.GetArrayElementAtIndex(fromIdx));
			fromEntries.DeleteArrayElementAtIndex(fromIdx);
			fromSo.ApplyModifiedPropertiesWithoutUndo();

			WriteEntryInto(toGroup, clipId, entry);

			if (_batchDepth > 0)
			{
				_batchGroups.Add(fromGroup);
				_batchForeignGroups[toGroup] = toRegistry;
				_batchCommitPending = true;
				return;
			}

			fromGroup.InvalidateLookup();
			toGroup.InvalidateLookup();
			_registry.RebuildIndex();
			toRegistry.RebuildIndex();
			EditorUtility.SetDirty(fromGroup);
			EditorUtility.SetDirty(toGroup);
			EditorUtility.SetDirty(_registry);
			EditorUtility.SetDirty(toRegistry);
			SaveGroup(fromGroup);
			SaveGroupOf(toRegistry, toGroup);
			AssetDatabase.SaveAssetIfDirty(_registry);
			AssetDatabase.SaveAssetIfDirty(toRegistry);
			DataMutated?.Invoke();
		}

		private static RegistryGroup.ClipEntry ReadEntry(SerializedProperty element)
			=> new RegistryGroup.ClipEntry
			{
				clipId  = element.FindPropertyRelative("clipId").stringValue,
				phoneme = element.FindPropertyRelative("phoneme").objectReferenceValue as TextAsset,
				neural  = element.FindPropertyRelative("neural").objectReferenceValue as TextAsset,
				emotion = element.FindPropertyRelative("emotion").objectReferenceValue as TextAsset,
				language = element.FindPropertyRelative("language").stringValue ?? "",
				languageSource = (CueLanguageSource)element.FindPropertyRelative("languageSource").intValue,
				languageLowConfidence = element.FindPropertyRelative("languageLowConfidence").boolValue,
				secondaryLanguages = ReadCodes(element.FindPropertyRelative("secondaryLanguages")),
			};



		private static void WriteEntryInto(RegistryGroup group, string clipId, RegistryGroup.ClipEntry entry)
		{
			var so = new SerializedObject(group);
			var entries = so.FindProperty("_entries");
			int idx = FindEntryIndex(entries, clipId, entry.language);
			if (idx < 0) idx = AppendEntry(entries, clipId, entry.language);
			var dest = entries.GetArrayElementAtIndex(idx);
			dest.FindPropertyRelative("clipId").stringValue = clipId;
			dest.FindPropertyRelative("phoneme").objectReferenceValue = entry.phoneme;
			dest.FindPropertyRelative("neural").objectReferenceValue = entry.neural;
			dest.FindPropertyRelative("emotion").objectReferenceValue = entry.emotion;
			WriteLanguage(dest, entry.language, entry.languageSource, entry.secondaryLanguages, entry.languageLowConfidence);
			so.ApplyModifiedPropertiesWithoutUndo();
		}


		private static int AppendEntry(SerializedProperty entries, string clipId, string language)
		{
			int idx = entries.arraySize;
			entries.arraySize = idx + 1;
			var fresh = entries.GetArrayElementAtIndex(idx);
			fresh.FindPropertyRelative("clipId").stringValue = clipId;
			fresh.FindPropertyRelative("phoneme").objectReferenceValue = null;
			fresh.FindPropertyRelative("neural").objectReferenceValue = null;
			fresh.FindPropertyRelative("emotion").objectReferenceValue = null;
			WriteLanguage(fresh, language, CueLanguageSource.None, null, false);
			return idx;
		}



		private static void RereadLanguage(SerializedProperty element)
		{
			var entry = ReadEntry(element);
			if (entry.phoneme == null && entry.emotion == null) return;
			var reading = CueLanguageRule.Read(entry);
			WriteLanguage(element, reading.Language, reading.Source, reading.Secondary, reading.LowConfidence);
		}

		private static void WriteLanguage(SerializedProperty element, string language, CueLanguageSource source,
			string[] secondary, bool lowConfidence)
		{
			element.FindPropertyRelative("language").stringValue = language ?? "";
			element.FindPropertyRelative("languageSource").intValue = (int)source;
			element.FindPropertyRelative("languageLowConfidence").boolValue = lowConfidence;
			var codes = element.FindPropertyRelative("secondaryLanguages");
			int n = secondary?.Length ?? 0;
			codes.arraySize = n;
			for (int i = 0; i < n; i++) codes.GetArrayElementAtIndex(i).stringValue = secondary[i] ?? "";
		}

		private static string[] ReadCodes(SerializedProperty codes)
		{
			if (codes == null || codes.arraySize == 0) return Array.Empty<string>();
			var read = new string[codes.arraySize];
			for (int i = 0; i < read.Length; i++) read[i] = codes.GetArrayElementAtIndex(i).stringValue ?? "";
			return read;
		}









		internal RegistryGroup CreateStreamableGroup(string resourcesRelativeKey, string assetPath)
		{
			if (string.IsNullOrEmpty(resourcesRelativeKey) || string.IsNullOrEmpty(assetPath))
				return null;

			var group = ScriptableObject.CreateInstance<RegistryGroup>();
			group.name = resourcesRelativeKey;
			AssetDatabase.CreateAsset(group, assetPath);

			var so = new SerializedObject(_registry);
			var descs = so.FindProperty("_streamableGroups");
			int idx = descs.arraySize;
			descs.arraySize = idx + 1;
			var d = descs.GetArrayElementAtIndex(idx);
			d.FindPropertyRelative("resourcesKey").stringValue = resourcesRelativeKey;
			d.FindPropertyRelative("clipIds").arraySize = 0;
			so.ApplyModifiedProperties();

			_registry.InvalidateLookup();
			EditorUtility.SetDirty(_registry);
			AssetDatabase.SaveAssets();
			DataMutated?.Invoke();
			return group;
		}









		internal bool DeleteStreamableGroup(RegistryGroup group, string key)
		{
			if (group == null || group == _registry.AutoLoadGroup) return false;
			string path = AssetDatabase.GetAssetPath(group);
			if (string.IsNullOrEmpty(path)) return false;

			var so = new SerializedObject(_registry);
			var descs = so.FindProperty("_streamableGroups");
			for (int i = descs.arraySize - 1; i >= 0; i--)
			{
				var k = descs.GetArrayElementAtIndex(i).FindPropertyRelative("resourcesKey").stringValue;
				if (string.Equals(k, key, StringComparison.Ordinal))
					descs.DeleteArrayElementAtIndex(i);
			}
			so.ApplyModifiedProperties();

			_registry.RebuildIndex();
			EditorUtility.SetDirty(_registry);
			AssetDatabase.SaveAssetIfDirty(_registry);

			bool moved = AssetDatabase.MoveAssetToTrash(path);
			DataMutated?.Invoke();
			return moved;
		}





		internal void RemoveStreamableDescriptor(string key)
		{
			if (string.IsNullOrEmpty(key)) return;

			RecordAffected(new UnityEngine.Object[] { _registry }, "Remove Cue Group");
			var so = new SerializedObject(_registry);
			var descs = so.FindProperty("_streamableGroups");
			for (int i = descs.arraySize - 1; i >= 0; i--)
			{
				var k = descs.GetArrayElementAtIndex(i).FindPropertyRelative("resourcesKey").stringValue;
				if (string.Equals(k, key, StringComparison.Ordinal))
					descs.DeleteArrayElementAtIndex(i);
			}
			so.ApplyModifiedPropertiesWithoutUndo();

			_registry.RebuildIndex();
			EditorUtility.SetDirty(_registry);
			AssetDatabase.SaveAssetIfDirty(_registry);
			DataMutated?.Invoke();
		}


		internal void RebuildIndex()
		{
			RecordAffected(new UnityEngine.Object[] { _registry }, "Rebuild Registry Index");
			_registry.RebuildIndex();
			EditorUtility.SetDirty(_registry);
			AssetDatabase.SaveAssetIfDirty(_registry);
			DataMutated?.Invoke();
		}





		private void RecordAffected(UnityEngine.Object[] affected, string label)
			=> Undo.RegisterCompleteObjectUndo(affected, label);





		private void CommitGroupEdit(RegistryGroup group) => CommitGroupEdit(group, null);


		private void CommitGroupEdit(RegistryGroup group, RegistryGroup second)
		{
			if (_batchDepth > 0)
			{
				_batchGroups.Add(group);
				if (second != null) _batchGroups.Add(second);
				_batchCommitPending = true;
				return;
			}

			group.InvalidateLookup();
			if (second != null) second.InvalidateLookup();
			_registry.RebuildIndex();
			EditorUtility.SetDirty(group);
			if (second != null) EditorUtility.SetDirty(second);
			EditorUtility.SetDirty(_registry);
			SaveGroup(group);
			if (second != null) SaveGroup(second);
			AssetDatabase.SaveAssetIfDirty(_registry);
			DataMutated?.Invoke();
		}



		private void SaveGroup(RegistryGroup group)
		{
			if (group == _registry.AutoLoadGroup)
				AssetDatabase.SaveAssetIfDirty(_registry);
			else
				AssetDatabase.SaveAssetIfDirty(group);
		}



		private static void SaveGroupOf(FaceCueRegistry reg, RegistryGroup group)
		{
			if (group == reg.AutoLoadGroup)
				AssetDatabase.SaveAssetIfDirty(reg);
			else
				AssetDatabase.SaveAssetIfDirty(group);
		}


		internal static bool AddBakeIgnoresLanguageForHarness;

		private static int FindAnyEntryIndex(SerializedProperty entries, string clipId)
		{
			for (int i = 0; i < entries.arraySize; i++)
				if (string.Equals(entries.GetArrayElementAtIndex(i).FindPropertyRelative("clipId").stringValue, clipId,
					StringComparison.OrdinalIgnoreCase))
					return i;
			return -1;
		}


		private static int FindEntryIndex(SerializedProperty entries, string clipId, string language)
		{
			for (int i = 0; i < entries.arraySize; i++)
			{
				var element = entries.GetArrayElementAtIndex(i);
				if (!string.Equals(element.FindPropertyRelative("clipId").stringValue, clipId, StringComparison.OrdinalIgnoreCase))
					continue;
				if (CueLanguages.Same(element.FindPropertyRelative("language").stringValue, language))
					return i;
			}
			return -1;
		}

		private static string FieldName(Artifact artifact) => artifact switch
		{
			Artifact.Phoneme => "phoneme",
			Artifact.Neural  => "neural",
			Artifact.Emotion => "emotion",
			_                => "phoneme",
		};
	}
}
#endif
