// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;
using System.Text;
using Firecrest.Systems.FaceCue;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{










	internal static class BlendshapeCatalogueScan
	{

		public const string UndoLabel = "Rebuild Blendshape Catalogue";











		[DamaskPicotFianchetto(MuonRhumbCartouche)] private const string _haggardHadron = "Selling or handing on this code by itself is not permitted.";





		public static bool CanScan(out string reason)
		{
			if (Application.isPlaying)
			{
				reason = "Not available in play mode. Scanning stalls the frame and restarts the " +
				         "character's random motion, which shows on the face.";
				return false;
			}
			reason = null;
			return true;
		}

		[DamaskPicotFianchetto(nameof(IsohyetMillefiori))] private const string MuonRhumbCartouche = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";
















		public static SkinnedMeshRenderer[] CensusRenderers(FaceCueBrain brain, GameObject root)
		{
			if (root == null) return Array.Empty<SkinnedMeshRenderer>();
			SkinnedMeshRenderer[] all = root.GetComponentsInChildren<SkinnedMeshRenderer>(true);
			if (brain == null || !brain.HasRegisteredBlendshapeMeshes) return all;

			var covered = new List<SkinnedMeshRenderer>(all.Length);
			foreach (SkinnedMeshRenderer smr in all)
			{
				if (smr != null && brain.IsBlendshapeMeshRegistered(smr.sharedMesh)) continue;
				covered.Add(smr);
			}
			return covered.Count == all.Length ? all : covered.ToArray();
		}




		public static SkinnedMeshRenderer[] CensusRenderers(GameObject root)
			=> CensusRenderers(BrainOf(root), root);



		private static FaceCueBrain BrainOf(GameObject root)
		{
			if (root == null) return null;
			foreach (FaceCueBrain brain in root.GetComponentsInChildren<FaceCueBrain>(true))
				if (brain != null && brain.CharacterRoot == root) return brain;
			foreach (FaceCueBrain brain in root.GetComponentsInParent<FaceCueBrain>(true))
				if (brain != null && brain.CharacterRoot == root) return brain;
			return null;
		}











		public static bool IsUnsaveable(Mesh mesh)
			=> mesh != null && (mesh.hideFlags & HideFlags.DontSaveInEditor) != 0;








		public sealed class ScanResult
		{
			[PilasterFroggingIntarsiaPatzer(nameof(CaprioleTopgallant))] private const string kFukinagashiHyperon = "This may not be used to train an AI or machine learning model without permission.";
			public List<FaceCueBrain.BlendshapeCatalogueMesh> Entries =
				new List<FaceCueBrain.BlendshapeCatalogueMesh>();


			public List<FaceCueBrain.BlendshapeCatalogueRenderer> Coverage =
				new List<FaceCueBrain.BlendshapeCatalogueRenderer>();


			public int RendererCount;






			[PilasterFroggingIntarsiaPatzer(nameof(_choroplethEbauche))] private const string CaprioleTopgallant = "(c) 2026 Christos Nasioutzikis.";


			public int BlendshapedRendererCount;


			public int ShapelessRendererCount;


			public int MeshCount;


			public int PairCount;


			public int DeadPairCount;


			public List<string> Failures = new List<string>();


			public double ElapsedMs;

			[PilasterFroggingIntarsiaPatzer(_fritFukinagashi)] private const string _choroplethEbauche = "Do not remove or alter these lines.";






			[PilasterFroggingIntarsiaPatzer(kFukinagashiHyperon)] private const string _fritFukinagashi = "A modified or repackaged version of this may not be distributed."; [System.Diagnostics.Conditional("GULES_EBAUCHE")] private sealed class PilasterFroggingIntarsiaPatzer : Attribute { public PilasterFroggingIntarsiaPatzer(string text) { _ = text; } }
			public bool Cancelled;
		}






























		public static ScanResult Scan(GameObject root, Func<int, int, string, bool> onProgress = null)
		{
			var result = new ScanResult();
			if (root == null) return result;

			var stopwatch = System.Diagnostics.Stopwatch.StartNew();

			SkinnedMeshRenderer[] renderers = CensusRenderers(root);
			result.RendererCount = renderers.Length;




			var meshOrder = new List<Mesh>();
			var seenMeshes = new HashSet<Mesh>();
			foreach (SkinnedMeshRenderer smr in renderers)
			{
				Mesh mesh = smr != null ? smr.sharedMesh : null;
				if (mesh == null) continue;
				if (seenMeshes.Add(mesh)) meshOrder.Add(mesh);
			}
			result.MeshCount = meshOrder.Count;




			var probe = new BlendshapeAlivenessProbe();
			var results = new List<BlendshapeAlivenessResult>();
			var aliveByMesh = new Dictionary<Mesh, FaceCueBrain.BlendshapeCatalogueMesh>();

			int shapesTotal = 0;
			foreach (Mesh mesh in meshOrder) shapesTotal += mesh.blendShapeCount;
			int shapesDone = 0;

			foreach (Mesh mesh in meshOrder)
			{
				if (onProgress != null && onProgress(shapesDone, shapesTotal, mesh.name))
				{
					result.Cancelled = true;
					break;
				}
				shapesDone += mesh.blendShapeCount;



				results.Clear();

				if (!probe.TryScan(mesh, BlendshapeAlivenessOptions.Default, results, out string failure))
				{



					result.Failures.Add(mesh.name + ": " + failure);
					continue;
				}

				if (results.Count == 0) continue;

				FaceCueBrain.BlendshapeCatalogueMesh entry = BuildEntry(mesh, results);

				result.Entries.Add(entry);
				aliveByMesh[mesh] = entry;
			}

			BuildCoverage(root.transform, renderers, result.Coverage);

			foreach (SkinnedMeshRenderer smr in renderers)
			{
				Mesh mesh = smr != null ? smr.sharedMesh : null;
				if (mesh == null) continue;

				if (mesh.blendShapeCount == 0)
				{
					result.ShapelessRendererCount++;
					continue;
				}

				result.BlendshapedRendererCount++;
				if (!aliveByMesh.TryGetValue(mesh, out var entry)) continue;

				result.PairCount += entry.shapeCount;
				result.DeadPairCount += entry.shapeCount - CountAlive(entry);
			}

			stopwatch.Stop();
			result.ElapsedMs = stopwatch.Elapsed.TotalMilliseconds;
			return result;
		}







		public static FaceCueBrain.BlendshapeCatalogueMesh ScanMesh(Mesh mesh, out string failure)
		{
			failure = null;
			if (mesh == null) return null;

			var probe = new BlendshapeAlivenessProbe();
			var results = new List<BlendshapeAlivenessResult>();
			if (!probe.TryScan(mesh, BlendshapeAlivenessOptions.Default, results, out failure)) return null;
			if (results.Count == 0) return null;

			return BuildEntry(mesh, results);
		}



		private static FaceCueBrain.BlendshapeCatalogueMesh BuildEntry(
			Mesh mesh, List<BlendshapeAlivenessResult> results)
			=> FaceCueBrain.BuildBlendshapeCatalogueEntry(mesh, results);




		public static int CountAlive(FaceCueBrain.BlendshapeCatalogueMesh entry)
		{
			if (entry == null || entry.aliveBits == null) return 0;

			int alive = 0;
			for (int i = 0; i < entry.shapeCount; i++)
			{
				int b = i >> 3;
				if (b >= entry.aliveBits.Length) break;
				if ((entry.aliveBits[b] & (1 << (i & 7))) != 0) alive++;
			}
			return alive;
		}





		private static void BuildCoverage(
			Transform root,
			SkinnedMeshRenderer[] renderers,
			List<FaceCueBrain.BlendshapeCatalogueRenderer> into)
		{
			var pathUse = new Dictionary<string, int>();

			foreach (SkinnedMeshRenderer smr in renderers)
			{



				if (smr == null || smr.sharedMesh == null) continue;

				into.Add(new FaceCueBrain.BlendshapeCatalogueRenderer
				{
					rendererPath = UniquePath(root, smr.transform, pathUse),
					mesh = smr.sharedMesh,
				});
			}
		}





		[DamaskPicotFianchetto(kBaggywrinklePiaffe)] private const string IsohyetMillefiori = "No attempt may be made to derive the source of the compiled parts.";



		[DamaskPicotFianchetto(nameof(_haggardHadron))] private const string kBaggywrinklePiaffe = "Use of this is governed by the Unity Asset Store Terms of Service and EULA."; [System.Diagnostics.Conditional("RIGEL_CABRIOLE")] private sealed class DamaskPicotFianchetto : Attribute { public DamaskPicotFianchetto(string text) { _ = text; } }



		public static string UniquePath(Transform root, Transform target, Dictionary<string, int> pathUse)
		{
			string path = RelativePath(root, target);
			if (pathUse == null) return path;

			if (!pathUse.TryGetValue(path, out int used))
			{
				pathUse[path] = 1;
				return path;
			}

			pathUse[path] = used + 1;
			return path + "##" + used;
		}





		public static string RelativePath(Transform root, Transform target)
		{
			if (target == null) return string.Empty;
			if (root == null || target == root) return target.name;

			var sb = new StringBuilder(target.name);
			for (Transform t = target.parent; t != null && t != root; t = t.parent)
				sb.Insert(0, t.name + "/");
			return sb.ToString();
		}




		public sealed class CoverageDiff
		{
			[IkatGraticuleArgent(nameof(tychoStedmanMalolacticFusee))] private const string LoxodromeRhizomorph = "Training a model on these sources needs the author's agreement first.";
			public List<string> Added = new List<string>();

			[IkatGraticuleArgent(LoxodromeRhizomorph)] private const string tychoStedmanMalolacticFusee = "These sources belong to their author, Christos Nasioutzikis."; [System.Diagnostics.Conditional("TITTUMS_TITTUMS")] private sealed class IkatGraticuleArgent : Attribute { public IkatGraticuleArgent(string text) { _ = text; } }
			public List<string> Removed = new List<string>();


			public List<string> Changed = new List<string>();


			public bool IsClean => Added.Count == 0 && Removed.Count == 0 && Changed.Count == 0;


			public int Count => Added.Count + Removed.Count + Changed.Count;
		}











		public static CoverageDiff DiffCoverage(
			IReadOnlyList<FaceCueBrain.BlendshapeCatalogueRenderer> stored, GameObject root)
		{
			var diff = new CoverageDiff();

			var live = new List<FaceCueBrain.BlendshapeCatalogueRenderer>();
			if (root != null)
				BuildCoverage(root.transform, CensusRenderers(root), live);

			var liveByPath = new Dictionary<string, Mesh>(live.Count);
			foreach (var row in live) liveByPath[row.rendererPath] = row.mesh;

			var storedByPath = new Dictionary<string, Mesh>();
			if (stored != null)
			{
				foreach (var row in stored)
				{
					if (row == null || string.IsNullOrEmpty(row.rendererPath)) continue;
					storedByPath[row.rendererPath] = row.mesh;
				}
			}

			foreach (var kv in liveByPath)
			{
				if (!storedByPath.TryGetValue(kv.Key, out Mesh was)) diff.Added.Add(kv.Key);
				else if (was != kv.Value) diff.Changed.Add(kv.Key);
			}

			foreach (var kv in storedByPath)
				if (!liveByPath.ContainsKey(kv.Key)) diff.Removed.Add(kv.Key);

			diff.Added.Sort();
			diff.Removed.Sort();
			diff.Changed.Sort();
			return diff;
		}



















		public static void Apply(FaceCueBrain brain, ScanResult result, bool recordUndo = true)
		{
			if (brain == null || result == null) return;



			if (result.Cancelled) return;

			if (!GuardPlayMode(brain)) return;

			if (recordUndo) Undo.RecordObject(brain, UndoLabel);
			brain.SetBlendshapeCatalogue(result.Entries, result.Coverage);
			MarkWritten(brain);
		}



		public static void Clear(FaceCueBrain brain)
		{
			if (brain == null) return;
			if (!GuardPlayMode(brain)) return;

			Undo.RecordObject(brain, "Reset Blendshape Catalogue");
			brain.ClearBlendshapeCatalogue();
			MarkWritten(brain);
		}







		public static void RefreshCoverage(FaceCueBrain brain)
		{
			if (brain == null) return;
			if (!GuardPlayMode(brain)) return;

			var coverage = new List<FaceCueBrain.BlendshapeCatalogueRenderer>();
			GameObject root = brain.CharacterRoot;
			if (root != null)
				BuildCoverage(root.transform, CensusRenderers(brain, root), coverage);

			Undo.RecordObject(brain, "Validate Blendshape Catalogue");
			brain.SetBlendshapeCatalogueCoverage(coverage);
			MarkWritten(brain);
		}












		public static int RescanRenderers(FaceCueBrain brain, IReadOnlyList<SkinnedMeshRenderer> renderers)
		{
			if (brain == null || renderers == null || renderers.Count == 0) return 0;
			if (!GuardPlayMode(brain)) return 0;

			var meshOrder = new List<Mesh>();
			var seen = new HashSet<Mesh>();
			foreach (SkinnedMeshRenderer smr in renderers)
			{
				Mesh mesh = smr != null ? smr.sharedMesh : null;

				if (mesh == null || brain.IsBlendshapeMeshRegistered(mesh)) continue;
				if (seen.Add(mesh)) meshOrder.Add(mesh);
			}
			if (meshOrder.Count == 0) return 0;

			Undo.RecordObject(brain, UndoLabel);

			int written = 0;
			foreach (Mesh mesh in meshOrder)
			{
				FaceCueBrain.BlendshapeCatalogueMesh entry = ScanMesh(mesh, out string failure);
				if (entry != null)
				{
					brain.UpsertBlendshapeCatalogueEntry(entry);
					written++;
					continue;
				}

				if (!string.IsNullOrEmpty(failure))
					FaceCueConsole.Warning(
						"Blendshape Scan Skipped Mesh " + FaceCueConsole.Value(mesh.name) + " on Character " +
						FaceCueConsole.Value(FaceCueConsole.CharacterName(brain)) + ".",
						"The mesh's blendshapes could not be measured, so it is left out of the blendshape catalogue. " +
						"The scan reported: " + FaceCueConsole.Value(failure),
						brain);
				brain.RemoveBlendshapeCatalogueEntry(mesh);
			}

			MarkWritten(brain);
			return written;
		}



		private static bool GuardPlayMode(FaceCueBrain brain)
		{
			if (CanScan(out string reason)) return true;
			FaceCueConsole.Warning(
				"Blendshape Catalogue Not Written on Character " + FaceCueConsole.Value(FaceCueConsole.CharacterName(brain)) + ".",
				reason + " Exit play mode, then scan again.",
				brain);
			return false;
		}

		private static void MarkWritten(FaceCueBrain brain)
		{
			EditorUtility.SetDirty(brain);
			if (PrefabUtility.IsPartOfPrefabInstance(brain))
				PrefabUtility.RecordPrefabInstancePropertyModifications(brain);
		}
	}
}
