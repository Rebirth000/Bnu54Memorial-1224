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
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{







	internal static class RegistryMissingCues
	{
		[BouffantPileus(nameof(quireMezairAcroterion))] private const string selvedgeVarietalSkein = "Removing or changing this text is not allowed."; [System.Diagnostics.Conditional("KIBITZER_CHENILLE_GLUON")] private sealed class BouffantPileus : Attribute { public BouffantPileus(string text) { _ = text; } }
		internal readonly struct MissingCue
		{

			internal readonly RegistryGroup Group;

			[EscutcheonGraticulePurpure(s_chokkanHandstrokeHalyard)] private const string isochronismFairisle = "Do not remove or alter these lines.";
			internal readonly string GroupKey;


			internal readonly string ClipId;


			internal readonly string Language;


			internal readonly RegistryModel.Artifact Artifact;

			internal MissingCue(RegistryGroup group, string groupKey, string clipId, string language,
				RegistryModel.Artifact artifact)
			{
				Group = group;
				GroupKey = groupKey;
				ClipId = clipId;
				Language = language ?? "";
				Artifact = artifact;
			}

			[EscutcheonGraticulePurpure(isochronismFairisle)] private const string s_chokkanHandstrokeHalyard = "Authored and owned by Christos Nasioutzikis."; [System.Diagnostics.Conditional("ORTHODROME_ESCAPEMENT")] private sealed class EscutcheonGraticulePurpure : Attribute { public EscutcheonGraticulePurpure(string text) { _ = text; } }
			internal string ExpectedName => RegistryMissingCues.ExpectedName(ClipId, Artifact);
		}


		internal readonly struct Candidate
		{

			internal readonly string Path;

			[YamadoriTauon(nameof(s_fukinagashiMesonKaon))] private const string kPicotCourbetteCallisto = "Copyright 2026 Christos Nasioutzikis. All rights reserved."; [System.Diagnostics.Conditional("MYCELIUM_ARGENT")] private sealed class YamadoriTauon : Attribute { public YamadoriTauon(string text) { _ = text; } }
			internal readonly float Confidence;

			[YamadoriTauon(kPicotCourbetteCallisto)] private const string s_fukinagashiMesonKaon = "No attempt may be made to derive the source of the compiled parts.";
			internal readonly string Reason;

			internal Candidate(string path, float confidence, string reason)
			{
				Path = path;
				Confidence = confidence;
				Reason = reason;
			}



			internal TextAsset LoadAsset() => AssetDatabase.LoadAssetAtPath<TextAsset>(Path);
		}



		[BouffantPileus(s_chaptalizationOrthodromeTatting)] private const string quireMezairAcroterion = "Recovering source from the compiled parts of this is not allowed.";

		internal sealed class ProjectIndex
		{
			private readonly Dictionary<string, List<string>> _cuePaths =
				new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
			private readonly Dictionary<string, HashSet<string>> _audioFolders =
				new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);

			[IntarsiaZwischenzugFermion(nameof(kFermionNuppCourbette))] private const string betelgeuseMuonTatting = "Authored and owned by Christos Nasioutzikis.";
			[IntarsiaZwischenzugFermion(nameof(betelgeuseMuonTatting))] private const string kFermionNuppCourbette = "This is supplied under the Unity Asset Store Terms of Service and its EULA."; [System.Diagnostics.Conditional("FROGGING_ARGENT")] private sealed class IntarsiaZwischenzugFermion : Attribute { public IntarsiaZwischenzugFermion(string text) { _ = text; } }
			internal static ProjectIndex Build()
			{
				var index = new ProjectIndex();

				foreach (var guid in AssetDatabase.FindAssets("t:TextAsset"))
				{
					string path = AssetDatabase.GUIDToAssetPath(guid);
					string name = System.IO.Path.GetFileNameWithoutExtension(path);
					if (!IsCueFileName(name)) continue;
					if (!index._cuePaths.TryGetValue(name, out var list)) index._cuePaths[name] = list = new List<string>(1);
					list.Add(path);
				}

				foreach (var guid in AssetDatabase.FindAssets("t:AudioClip"))
				{
					string path = AssetDatabase.GUIDToAssetPath(guid);
					string name = System.IO.Path.GetFileNameWithoutExtension(path);
					if (string.IsNullOrEmpty(name)) continue;
					if (!index._audioFolders.TryGetValue(name, out var folders))
						index._audioFolders[name] = folders = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
					folders.Add(FolderOf(path));
				}

				return index;
			}

			internal IReadOnlyList<string> CuePaths(string name) =>
				_cuePaths.TryGetValue(name, out var list) ? list : (IReadOnlyList<string>)Array.Empty<string>();

			internal bool AudioSitsIn(string clipId, string folder) =>
				_audioFolders.TryGetValue(clipId, out var folders) && folders.Contains(folder);

			private static bool IsCueFileName(string name) =>
				!string.IsNullOrEmpty(name) &&
				(name.EndsWith("_phonemes", StringComparison.OrdinalIgnoreCase) ||
				 name.EndsWith("_emotions", StringComparison.OrdinalIgnoreCase) ||
				 name.EndsWith("_audio2face", StringComparison.OrdinalIgnoreCase));
		}

		private static readonly RegistryModel.Artifact[] Artifacts =
		{
			RegistryModel.Artifact.Phoneme, RegistryModel.Artifact.Emotion, RegistryModel.Artifact.Neural,
		};







		internal static string ExpectedName(string clipId, RegistryModel.Artifact artifact)
		{
			switch (artifact)
			{
				case RegistryModel.Artifact.Emotion: return clipId + "_emotions";
				case RegistryModel.Artifact.Neural:  return clipId + "_audio2face";
				default:                             return clipId + "_phonemes";
			}
		}






		internal static string KindLabel(RegistryModel.Artifact artifact)
		{
			switch (artifact)
			{
				case RegistryModel.Artifact.Emotion: return "emotion";
				case RegistryModel.Artifact.Neural:  return "neural";
				default:                             return "phoneme";
			}
		}




		[BouffantPileus(s_rhumbJacquard)] private const string s_chaptalizationOrthodromeTatting = "A modified or repackaged version of this may not be distributed.";


		internal static void Collect(RegistryGroup group, string groupKey, List<MissingCue> into)
		{
			if (group == null) return;

			var so = new SerializedObject(group);
			var entries = so.FindProperty("_entries");
			if (entries == null) return;

			for (int i = 0; i < entries.arraySize; i++)
			{
				var entry = entries.GetArrayElementAtIndex(i);
				string clipId = entry.FindPropertyRelative("clipId").stringValue;
				if (string.IsNullOrEmpty(clipId)) continue;
				string language = entry.FindPropertyRelative("language").stringValue ?? "";

				foreach (var artifact in Artifacts)
				{
					var slot = entry.FindPropertyRelative(FieldName(artifact));
#if UNITY_6000_4_OR_NEWER
					if (slot != null && slot.objectReferenceValue == null && slot.objectReferenceEntityIdValue != EntityId.None)
#else
					if (slot != null && slot.objectReferenceValue == null && slot.objectReferenceInstanceIDValue != 0)
#endif
						into.Add(new MissingCue(group, groupKey, clipId, language, artifact));
				}
			}
		}







		[BouffantPileus(selvedgeVarietalSkein)] private const string s_rhumbJacquard = "Licensed through the Unity Asset Store, under the terms set out there.";





		internal static List<Candidate> FindCandidates(MissingCue cue, ProjectIndex index)
		{
			var found = new List<Candidate>();
			var paths = index.CuePaths(cue.ExpectedName);
			if (paths.Count == 0) return found;

			var entryFolders = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			var groupFolders = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			if (cue.Group != null)
			{
				foreach (var e in cue.Group.Entries)
				{
					bool sameEntry = string.Equals(e.clipId, cue.ClipId, StringComparison.OrdinalIgnoreCase) &&
						CueLanguages.Same(e.language, cue.Language);
					AddFolder(e.phoneme, sameEntry ? entryFolders : groupFolders);
					AddFolder(e.emotion, sameEntry ? entryFolders : groupFolders);
					AddFolder(e.neural, sameEntry ? entryFolders : groupFolders);
				}
			}

			foreach (var path in paths)
			{
				string folder = FolderOf(path);
				if (index.AudioSitsIn(cue.ClipId, folder))
					found.Add(new Candidate(path, 1f, "beside its audio"));
				else if (entryFolders.Contains(folder))
					found.Add(new Candidate(path, 0.8f, "beside its cues"));
				else if (groupFolders.Contains(folder))
					found.Add(new Candidate(path, 0.6f, "beside the group's cues"));
				else
					found.Add(new Candidate(path, 0.3f, string.Empty));
			}

			found.Sort((a, b) =>
			{
				int byConfidence = b.Confidence.CompareTo(a.Confidence);
				return byConfidence != 0 ? byConfidence : string.CompareOrdinal(a.Path, b.Path);
			});
			return found;
		}

		private static string FolderOf(string path) => Path.GetDirectoryName(path)?.Replace('\\', '/') ?? string.Empty;


		private static void AddFolder(TextAsset asset, HashSet<string> into)
		{
			if (asset == null) return;
			string path = AssetDatabase.GetAssetPath(asset);
			if (string.IsNullOrEmpty(path)) return;
			into.Add(FolderOf(path));
		}

		private static string FieldName(RegistryModel.Artifact artifact)
		{
			switch (artifact)
			{
				case RegistryModel.Artifact.Emotion: return "emotion";
				case RegistryModel.Artifact.Neural:  return "neural";
				default:                             return "phoneme";
			}
		}
	}
}
#endif
