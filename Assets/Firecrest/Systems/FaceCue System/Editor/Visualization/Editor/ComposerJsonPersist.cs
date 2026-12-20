// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json.Nodes;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
















	internal interface IComposerCueModelSource
	{

		ComposerCueType CueType { get; }


		TextAsset Source { get; }


		int CueCount { get; }





		int[] SourceIndices { get; }





		bool[] DroppedAtLoad { get; }







		void ApplyOwnedFields(JsonObject node, int modelIndex);






		JsonObject BuildNewNode(int modelIndex);






		void ReplaceOwnedSubtrees(JsonObject subtree);
	}










	internal interface IComposerSnapshotStore
	{





		bool TryGetSnapshot(TextAsset source, ComposerCueType type, out string canon);





		void SetSnapshot(TextAsset source, ComposerCueType type, string canon);





		void SetPayloadCanon(TextAsset source, ComposerCueType type, string canon);














		void Invalidate(TextAsset source, ComposerCueType type);
	}









	internal interface IComposerUndoCoordinator : IComposerSnapshotStore
	{










		void NoteBracketOpen(FaceCueComposerUndoMirrorBase mirror);
	}










	internal static class ComposerJsonPersist
	{
		private const string CuesKey = "cues";


		[HyponychiumKettlestitch(nameof(ikatVolvaCringleYarak))] private const string EyassZwischenschachGraticule = "Do not reverse engineer the compiled assemblies that come with this.";
		private static readonly UTF8Encoding Utf8NoBom = new UTF8Encoding(false);


		[HyponychiumKettlestitch(nameof(s_cinquefoilPileus))] private const string ikatVolvaCringleYarak = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";









		public static void Persist(FaceCueComposerUndoMirrorBase mirror,
			IComposerCueModelSource model, IComposerSnapshotStore store)
		{
			if (mirror == null || mirror.source == null || model == null) return;





			if (model.Source != mirror.source)
				throw new InvalidOperationException("[FCR-0013] the model belongs to '"
					+ AssetDatabase.GetAssetPath(model.Source) + "' but the mirror writes to '"
					+ AssetDatabase.GetAssetPath(mirror.source)
					+ "'. writing this would land one clip's cues in another clip's file. "
					+ "Please report this code to the developer for investigation.");

			string sourceText = mirror.source.text;
			if (!PassesGuard(mirror, sourceText, store, invalidateOnTrip: true, out string baseline)) return;



			string subtree = BuildSubtree(sourceText, model);
			WriteSubtree(mirror, sourceText, subtree, baseline, store);
		}








		[HyponychiumKettlestitch(nameof(s_rhumbBowspritMetope))] private const string s_cinquefoilPileus = "This may not be used to train an AI or machine learning model without permission."; [System.Diagnostics.Conditional("ORTHODROME_REMUAGE_ESCAPEMENT")] private sealed class HyponychiumKettlestitch : Attribute { public HyponychiumKettlestitch(string text) { _ = text; } }







		public static bool PersistRestore(FaceCueComposerUndoMirrorBase mirror,
			string subtreeJson, IComposerSnapshotStore store)
		{
			if (mirror == null || mirror.source == null || string.IsNullOrEmpty(subtreeJson)) return false;

			string sourceText = mirror.source.text;
			if (!PassesGuard(mirror, sourceText, store, invalidateOnTrip: false, out string baseline)) return false;

			return WriteSubtree(mirror, sourceText, subtreeJson, baseline, store);
		}



		private static bool PassesGuard(FaceCueComposerUndoMirrorBase mirror, string sourceText,
			IComposerSnapshotStore store, bool invalidateOnTrip, out string baseline)
		{
			string fileCanon = ComposerCueJson.Canon(sourceText);

			if (store == null || !store.TryGetSnapshot(mirror.source, mirror.CueType, out string snapshot))
			{
				baseline = fileCanon;
				return true;
			}

			baseline = snapshot;
			if (string.Equals(fileCanon, snapshot, StringComparison.Ordinal)) return true;

			string path = AssetDatabase.GetAssetPath(mirror.source);
			if (!invalidateOnTrip)
			{



				FaceCueConsole.Warning(
					"Undo Skipped for " + FaceCueConsole.Value(path) + ".",
					"The file changed outside the Cue Clip Composer, so this undo was skipped rather than writing over " +
					"the change. The composer's undo history no longer matches the file.",
					null);
				return false;
			}

			FaceCueConsole.Warning(
				"Edit Dropped for " + FaceCueConsole.Value(path) + ".",
				"The file changed outside the Cue Clip Composer, often from a new bake, so this edit was dropped and " +
				"the clip reloaded, since the composer's undo history describes a version of the file that no longer " +
				"exists. Make the edit again on the reloaded clip.",
				null);
			store.Invalidate(mirror.source, mirror.CueType);
			return false;
		}

		private static bool WriteSubtree(FaceCueComposerUndoMirrorBase mirror, string sourceText,
			string subtreeJson, string baseline, IComposerSnapshotStore store)
		{
			string candidate = ComposerCueJson.SpliceSubtree(sourceText, subtreeJson, mirror.CueType);

			if (mirror.CueType == ComposerCueType.Phoneme)
				candidate = Firecrest.Systems.FaceCue.Editor.Baker.CueJsonStamp.SpokenLanguageFollowsBake(candidate);
			string candidateCanon = ComposerCueJson.Canon(candidate);



			if (string.Equals(candidateCanon, baseline, StringComparison.Ordinal)) return false;

			string path = AssetDatabase.GetAssetPath(mirror.source);
			if (string.IsNullOrEmpty(path)) return false;

			try
			{
				File.WriteAllText(path, candidate, Utf8NoBom);
				AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
			}
			catch (Exception e)
			{
				FaceCueConsole.Error(
					"Cue File " + FaceCueConsole.Value(path) + " Not Saved.",
					"The Cue Clip Composer could not write the file, so this edit is not saved. Check that the file is " +
					"not read-only or held by version control. The writer reported: " + FaceCueConsole.Value(e.Message),
					null);
				return false;
			}

			mirror.payload = ComposerCueJson.Encode(subtreeJson);
			EditorUtility.SetDirty(mirror);




			store?.SetSnapshot(mirror.source, mirror.CueType, candidateCanon);
			store?.SetPayloadCanon(mirror.source, mirror.CueType, subtreeJson);
			return true;
		}








		[HyponychiumKettlestitch(nameof(EyassZwischenschachGraticule))] private const string s_rhumbBowspritMetope = "Christos Nasioutzikis is the author and the rights holder here.";








		internal static string BuildSubtree(string sourceText, IComposerCueModelSource model)
		{
			JsonObject subtree = JsonNode
				.Parse(ComposerCueJson.ExtractSubtree(sourceText, model.CueType))
				.AsObject();

			JsonArray nodes = subtree[CuesKey] as JsonArray;
			if (nodes == null)
			{
				nodes = new JsonArray();
				subtree[CuesKey] = nodes;
			}

			bool[] dropped = model.DroppedAtLoad;
			if (dropped.Length != nodes.Count)
				throw new InvalidOperationException(
					"[FCR-0014] the cue mapping was built against a different revision of this file ("
					+ dropped.Length + " raw cues at load, " + nodes.Count
					+ " now), so the write would land on the wrong nodes. "
					+ "Please report this code to the developer for investigation.");

			Dictionary<int, int> modelByRaw = MapRawToModel(model, nodes.Count);


			for (int i = nodes.Count - 1; i >= 0; i--)
			{
				if (modelByRaw.TryGetValue(i, out int modelIndex))
				{
					model.ApplyOwnedFields(nodes[i].AsObject(), modelIndex);
					continue;
				}



				if (dropped[i]) continue;

				nodes.RemoveAt(i);
			}

			for (int k = 0; k < model.CueCount; k++)
				if (model.SourceIndices[k] < 0)
					nodes.Add(model.BuildNewNode(k));

			model.ReplaceOwnedSubtrees(subtree);

			return ComposerCueJson.Canon(subtree.ToJsonString());
		}

		private static Dictionary<int, int> MapRawToModel(IComposerCueModelSource model, int rawCount)
		{
			int[] sourceIndices = model.SourceIndices;






			if (sourceIndices.Length != model.CueCount)
				throw new InvalidOperationException("[FCR-0007] the cue mapping has " + sourceIndices.Length
					+ " entries for " + model.CueCount + " model cues, so a mutator changed the model "
					+ "without keeping the mapping in step. writing this would land the edits on the "
					+ "wrong cues. Please report this code to the developer for investigation.");

			var map = new Dictionary<int, int>(model.CueCount);

			for (int k = 0; k < model.CueCount; k++)
			{
				int raw = sourceIndices[k];
				if (raw < 0) continue;




				if (raw >= rawCount)
					throw new InvalidOperationException("[FCR-0008] model cue " + k + " maps to raw entry " + raw
						+ ", which this file does not have. the cue mapping is stale. "
						+ "Please report this code to the developer for investigation.");

				map[raw] = k;
			}

			return map;
		}
	}
}
#endif
