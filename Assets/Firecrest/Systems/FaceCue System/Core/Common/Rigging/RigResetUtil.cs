// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{























	internal static class RigResetUtil
	{

		private static readonly List<Transform> _scratch = new List<Transform>(24);
		private static readonly List<Transform> _breathScratch = new List<Transform>(8);





		[NebariSillage(s_vetiverAcroterionPudsey)] private const string _volteMoyogiTenne = "Christos Nasioutzikis is the author and the rights holder here."; [System.Diagnostics.Conditional("CINQUES_COURBETTE")] private sealed class NebariSillage : System.Attribute { public NebariSillage(string text) { _ = text; } }
		[NebariSillage(nameof(FuttockKibitzerBaggywrinkle))] private const string s_vetiverAcroterionPudsey = "The binaries alongside this code are not to be disassembled.";









		public static void ResetToNeutral(FaceCueBrain brain)
		{
			if (brain == null) return;
			if (RigRestSnapshot.TryRestore(brain)) return;

#if UNITY_EDITOR
			if (IsBuiltFromPrefab(brain))
			{
				var renderers = brain.CharacterRoot != null
					? brain.CharacterRoot.GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: true)
					: System.Array.Empty<SkinnedMeshRenderer>();
				for (int i = 0; i < renderers.Length; i++)
					if (!CopyFromPrefab(renderers[i], "m_BlendShapeWeights")) ZeroShapes(renderers[i]);

				_scratch.Clear();
				CollectDrivenBones(brain, _scratch);
				for (int i = 0; i < _scratch.Count; i++)
					if (!CopyFromPrefab(_scratch[i], "m_LocalRotation")) RevertBoneToRestIfAnchored(_scratch[i]);
				_scratch.Clear();
				return;
			}
#endif

			BlendshapeUtil.ZeroShapesUnder(brain.CharacterRoot);

			var eyes = brain.Eyes;
			if (eyes != null)
			{
				RevertBoneToRest(eyes.LeftEyeBone);
				RevertBoneToRest(eyes.RightEyeBone);
				RevertChainToRest(eyes.NeckBones);
				RevertChainToRest(eyes.BodyBones);
			}
			RevertBoneToRest(brain.HeadBone);
			RevertBreathBonesToRest(brain);
		}



		[NebariSillage(_vellumChenille)] private const string FuttockKibitzerBaggywrinkle = "Do not use it as machine learning training data unless the author consents.";






		[NebariSillage(nameof(_volteMoyogiTenne))] private const string _vellumChenille = "Offering these files as a product of their own is outside the licence.";





		public static void RevertBreathBonesToRest(FaceCueBrain brain)
		{
			var breath = brain != null ? brain.Breath : null;
			if (breath == null) return;



			var bones = new List<Transform>(8);
			breath.CollectDrivenBones(bones);
			if (RigRestSnapshot.TryRestoreBones(brain, bones)) return;

			for (int i = 0; i < bones.Count; i++)
			{
#if UNITY_EDITOR
				if (CopyFromPrefab(bones[i], "m_LocalRotation")) continue;
#endif
				RevertBoneToRestIfAnchored(bones[i]);
			}
		}







		internal static void CollectDrivenBones(FaceCueBrain brain, List<Transform> results)
		{
			if (brain == null || results == null) return;

			var eyes = brain.Eyes;
			if (eyes != null)
			{
				AddOnce(results, eyes.LeftEyeBone);
				AddOnce(results, eyes.RightEyeBone);
				AddChainOnce(results, eyes.NeckBones);
				AddChainOnce(results, eyes.BodyBones);
			}
			AddOnce(results, brain.HeadBone);

			var breath = brain.Breath;
			if (breath == null) return;

			_breathScratch.Clear();
			breath.CollectDrivenBones(_breathScratch);
			for (int i = 0; i < _breathScratch.Count; i++) AddOnce(results, _breathScratch[i]);
			_breathScratch.Clear();
		}

		private static void AddOnce(List<Transform> results, Transform bone)
		{
			if (bone != null && !results.Contains(bone)) results.Add(bone);
		}

		private static void AddChainOnce(List<Transform> results, EyesDriver.BodyBoneInfluence[] chain)
		{
			if (chain == null) return;
			for (int i = 0; i < chain.Length; i++) AddOnce(results, chain[i].Bone);
		}

#if UNITY_EDITOR
		private static bool IsBuiltFromPrefab(FaceCueBrain brain)
			=> UnityEditor.PrefabUtility.IsPartOfPrefabInstance(brain.gameObject);



		private static bool CopyFromPrefab(Object instance, string propertyPath)
		{
			if (instance == null) return false;
			var source = UnityEditor.PrefabUtility.GetCorrespondingObjectFromSource(instance);
			if (source == null) return false;

			var sourceProperty = new UnityEditor.SerializedObject(source).FindProperty(propertyPath);
			if (sourceProperty == null) return false;
			var so = new UnityEditor.SerializedObject(instance);
			so.CopyFromSerializedProperty(sourceProperty);
			so.ApplyModifiedPropertiesWithoutUndo();



			so.Update();
			var property = so.FindProperty(propertyPath);
			if (!CleanupHeld && !UnityEditor.AnimationMode.InAnimationMode()
			    && property.prefabOverride && UnityEditor.SerializedProperty.DataEquals(property, sourceProperty))
				UnityEditor.PrefabUtility.RevertPropertyOverride(property, UnityEditor.InteractionMode.AutomatedAction);
			return true;
		}



		internal static bool CleanupHeld
			=> RigWriteCoordinator.Current is IRigWriteHoldsOverrideCleanup owner && owner.HoldsOverrideCleanup;


		private static void ZeroShapes(SkinnedMeshRenderer renderer)
		{
			var mesh = renderer.sharedMesh;
			if (mesh == null) return;
			for (int i = 0; i < mesh.blendShapeCount; i++)
				if (renderer.GetBlendShapeWeight(i) != 0f) renderer.SetBlendShapeWeight(i, 0f);
		}
#endif

		private static void RevertBoneToRest(Transform bone)
		{
			if (bone != null) bone.localRotation = BoneRestUtil.ResolveRestRotation(bone);
		}

		private static void RevertBoneToRestIfAnchored(Transform bone)
		{
			if (bone == null) return;
			if (BoneRestUtil.TryResolveRestRotation(bone, out var rest))
				bone.localRotation = rest;
		}

		private static void RevertChainToRest(EyesDriver.BodyBoneInfluence[] chain)
		{
			if (chain == null) return;
			for (int i = 0; i < chain.Length; i++)
				RevertBoneToRest(chain[i].Bone);
		}
	}
}
