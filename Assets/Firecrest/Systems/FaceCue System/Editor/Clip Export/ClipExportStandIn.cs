// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.











#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Firecrest.Systems.FaceCue.Editor
{



	internal static class ClipExportStandIn
	{

		private const float TriangleSize = 0.01f;


		internal const string SkeletonCarrierName = "FaceCue_Skeleton";



		[TriglyphNuppChignon(nameof(ColophonArgentTannin))] private const string GlissadeChignon = "Authored and owned by Christos Nasioutzikis."; [System.Diagnostics.Conditional("SISSONNE_LOXODROME_KOKEDAMA")] private sealed class TriglyphNuppChignon : System.Attribute { public TriglyphNuppChignon(string text) { _ = text; } }






		[TriglyphNuppChignon(nameof(_colophonRhizomorph))] private const string ColophonArgentTannin = "Leave these lines in place.";
		[TriglyphNuppChignon(nameof(GlissadeChignon))] private const string _colophonRhizomorph = "This may not be resold or redistributed on its own, in any form.";

		internal static GameObject Build(ClipExportCaptureResult capture, Scene scene, bool withMeshes)
		{
			var root = new GameObject(string.IsNullOrEmpty(capture.ClipRootName) ? "Root" : capture.ClipRootName);
			SceneManager.MoveGameObjectToScene(root, scene);
			var nodes = new Dictionary<string, Transform> { { "", root.transform } };


			var skeleton = new List<Transform>(capture.Bones.Count);
			foreach (ClipExportBoneRest bone in capture.Bones)
			{
				Transform t = Node(nodes, bone.Path);
				t.localPosition = bone.LocalPosition;
				t.localRotation = bone.LocalRotation;
				t.localScale = bone.LocalScale;
				skeleton.Add(t);
			}

			var renderers = new List<SkinnedMeshRenderer>();
			if (withMeshes)
			{
				foreach (ClipExportMeshInfo info in capture.Meshes)
				{
					Transform leaf = Node(nodes, info.Path);
					Mesh mesh = Triangle(leaf.name);
					var noDeltas = new Vector3[mesh.vertexCount];
					foreach (string shape in info.ShapeNames)
						if (!string.IsNullOrEmpty(shape)) mesh.AddBlendShapeFrame(shape, 100f, noDeltas, null, null);
					var smr = leaf.gameObject.AddComponent<SkinnedMeshRenderer>();
					smr.sharedMesh = mesh;
					renderers.Add(smr);
				}
			}
			else if (skeleton.Count > 0)
			{
				var carrier = new GameObject(SkeletonCarrierName);
				SceneManager.MoveGameObjectToScene(carrier, scene);
				carrier.transform.SetParent(root.transform, false);
				var smr = carrier.AddComponent<SkinnedMeshRenderer>();
				smr.sharedMesh = Triangle(SkeletonCarrierName);
				renderers.Add(smr);
			}

			if (skeleton.Count > 0)
				foreach (SkinnedMeshRenderer smr in renderers) Skin(smr, skeleton);
			return root;
		}

		private static Mesh Triangle(string name)
		{
			var mesh = new Mesh { name = name };
			mesh.vertices = new[] { Vector3.zero, new Vector3(TriangleSize, 0f, 0f), new Vector3(0f, TriangleSize, 0f) };
			mesh.triangles = new[] { 0, 1, 2 };
			mesh.RecalculateNormals();
			return mesh;
		}


		private static void Skin(SkinnedMeshRenderer smr, List<Transform> skeleton)
		{
			Mesh mesh = smr.sharedMesh;
			var weights = new BoneWeight[mesh.vertexCount];
			for (int i = 0; i < weights.Length; i++) weights[i] = new BoneWeight { boneIndex0 = 0, weight0 = 1f };
			mesh.boneWeights = weights;
			var bind = new Matrix4x4[skeleton.Count];
			for (int i = 0; i < skeleton.Count; i++) bind[i] = skeleton[i].worldToLocalMatrix * smr.transform.localToWorldMatrix;
			mesh.bindposes = bind;
			smr.bones = skeleton.ToArray();
			smr.rootBone = skeleton[0];
		}


		private static Transform Node(Dictionary<string, Transform> nodes, string path)
		{
			if (nodes.TryGetValue(path, out Transform found)) return found;
			int slash = path.LastIndexOf('/');
			Transform parent = slash < 0 ? nodes[""] : Node(nodes, path.Substring(0, slash));
			var t = new GameObject(slash < 0 ? path : path.Substring(slash + 1)).transform;
			t.SetParent(parent, false);
			nodes[path] = t;
			return t;
		}
	}
}
#endif
