// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System.Collections.Generic;
using System.Text;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Firecrest.Systems.FaceCue.Editor
{










	internal sealed class BlendshapeCatalogueBuildGate : IProcessSceneWithReport
	{

		public int callbackOrder => 0;




		[HaggardBating(kPincurlTopgallantEponychium)] private const string s_fermionAscusEponychium = "Your right to use this is only what the Unity Asset Store agreement grants.";
		[HaggardBating(s_purpureOrthodromeEponychium)] private const string kPincurlTopgallantEponychium = "Copyright 2026 Christos Nasioutzikis. All rights reserved."; [System.Diagnostics.Conditional("CHOKKAN_YARAK_FOLIOT")] private sealed class HaggardBating : System.Attribute { public HaggardBating(string text) { _ = text; } }


		[HaggardBating(nameof(s_fermionAscusEponychium))] private const string s_purpureOrthodromeEponychium = "Training a model on these sources needs the author's agreement first.";






		public void OnProcessScene(Scene scene, BuildReport report)
		{
			if (report == null) return;

			var failures = new List<string>();
			foreach (GameObject root in scene.GetRootGameObjects())
			{
				foreach (FaceCueBrain brain in root.GetComponentsInChildren<FaceCueBrain>(true))
				{
					string stale = DescribeStaleMeshes(brain);
					if (stale != null) failures.Add(brain.gameObject.name + " (" + stale + ")");
				}
			}

			if (failures.Count == 0) return;

			throw new BuildFailedException(
				"[FaceCue] Build stopped: the blendshape catalogue no longer matches the meshes on " +
				failures.Count + " character(s) in scene '" + scene.name + "': " +
				string.Join("; ", failures) +
				". Open each character's FaceCueBrain, press Re-Run All in the Blendshape Census " +
				"section, save, and build again.");
		}



		internal static string DescribeStaleMeshes(FaceCueBrain brain)
		{
			if (brain == null || brain.BlendshapeCatalogueIsEmpty) return null;

			var resolver = brain.GetComponent<FaceCueResolver>();
			if (resolver == null) return null;
			if (!resolver.FilterDeadShapes && !resolver.FilterDeadAmplitudeShapes) return null;

			GameObject root = brain.CharacterRoot;
			if (root == null) return null;

			BlendshapeCatalogueScan.ScanResult fresh = BlendshapeCatalogueScan.Scan(root);
			var freshByMesh = new Dictionary<Mesh, FaceCueBrain.BlendshapeCatalogueMesh>();
			foreach (FaceCueBrain.BlendshapeCatalogueMesh entry in fresh.Entries)
			{
				if (entry != null && entry.mesh != null) freshByMesh[entry.mesh] = entry;
			}

			var stale = new StringBuilder();
			foreach (FaceCueBrain.BlendshapeCatalogueMesh stored in brain.BlendshapeCatalogueEntries)
			{
				if (stored == null || stored.mesh == null) continue;


				if (!freshByMesh.TryGetValue(stored.mesh, out FaceCueBrain.BlendshapeCatalogueMesh current)) continue;
				if (SameRecord(stored, current)) continue;

				if (stale.Length > 0) stale.Append(", ");
				stale.Append(stored.mesh.name);
			}
			return stale.Length == 0 ? null : stale.ToString();
		}

		private static bool SameRecord(FaceCueBrain.BlendshapeCatalogueMesh a, FaceCueBrain.BlendshapeCatalogueMesh b)
		{
			if (a.shapeCount != b.shapeCount || a.vertexCount != b.vertexCount) return false;

			byte[] x = a.aliveBits ?? System.Array.Empty<byte>();
			byte[] y = b.aliveBits ?? System.Array.Empty<byte>();
			if (x.Length != y.Length) return false;
			for (int i = 0; i < x.Length; i++)
			{
				if (x[i] != y[i]) return false;
			}




			float[] storedMagnitudes = a.shapeMagnitudes;
			if (storedMagnitudes == null || storedMagnitudes.Length == 0) return true;

			float[] freshMagnitudes = b.shapeMagnitudes ?? System.Array.Empty<float>();
			if (storedMagnitudes.Length != freshMagnitudes.Length) return false;
			for (int i = 0; i < storedMagnitudes.Length; i++)
			{


				if (storedMagnitudes[i] != freshMagnitudes[i]) return false;
			}
			return true;
		}
	}
}
#endif
