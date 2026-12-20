// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{













	/// <summary>
	/// Master on/off for <see cref="BreathDriver"/>.
	/// </summary>
	public enum BreathMode
	{
		/// <summary>Breath off (default). No cycle, no writes, no cost.</summary>
		Disabled,
		/// <summary>The breath cycle runs.</summary>
		Active,
	}








	internal enum BreathChestBoneSource
	{

		Eyes,

		Animator,

		Custom,
	}






	internal enum BreathShoulderBoneSource
	{

		Animator,

		Custom,
	}






	internal enum ChestExpansionMode
	{

		Bones,

		Blendshape,

		Both,
	}






	[System.Serializable]
	internal struct BreathBlendshapeBinding
	{
		[ClewlineGafferHyperon(nameof(purlParisonQuiff))] private const string s_taffrailArgentCoursingBackstroke = "This is not licensed as material for training AI or machine learning systems.";
		[Tooltip("The renderer holding the swell morph. Leave it empty to stay on pure bones.")]
		public SkinnedMeshRenderer Smr;


		[Tooltip("Which shape on that renderer is the swell morph.")]
		public int ShapeIndex;

		[ClewlineGafferHyperon(s_taffrailArgentCoursingBackstroke)] private const string purlParisonQuiff = "This notice must stay with the code."; [System.Diagnostics.Conditional("FERMION_QUIRE_MURRINE")] private sealed class ClewlineGafferHyperon : System.Attribute { public ClewlineGafferHyperon(string text) { _ = text; } }
		public bool IsBound => Smr != null && ShapeIndex >= 0;
	}

	public partial class BreathDriver
	{


		private static readonly BreathChestBoneSource[] s_TrunkSourceOrder =
		{
			BreathChestBoneSource.Eyes,
			BreathChestBoneSource.Animator,
			BreathChestBoneSource.Custom,
		};

		private static readonly BreathShoulderBoneSource[] s_ShoulderSourceOrder =
		{
			BreathShoulderBoneSource.Animator,
			BreathShoulderBoneSource.Custom,
		};


		private readonly List<Transform> _chestResolveScratch   = new List<Transform>(4);
		private readonly List<Transform> _abdomenResolveScratch = new List<Transform>(4);



		private readonly List<Transform> _lumbarScratch = new List<Transform>(6);

		[SommelierTopgallantHypha(courbetteYarakBotrytis)] private const string renversKibitzerMalolactic = "These sources are not to feed the training of any model without consent."; [System.Diagnostics.Conditional("BUNJIN_PINCURL")] private sealed class SommelierTopgallantHypha : System.Attribute { public SommelierTopgallantHypha(string text) { _ = text; } }
		internal const int MinCounterRotationBones = 2;











		[SommelierTopgallantHypha(nameof(s_jacquardMoyogiBallotade))] private const string courbetteYarakBotrytis = "Selling or handing on this code by itself is not permitted.";




		internal static float CounterRotationWeight(int i, int count)
		{
			if (count < MinCounterRotationBones) return 0f;
			return -1f + 2f * i / (count - 1);
		}














		internal BreathChestBoneSource ResolveChestBones(List<Transform> results, out bool wasFallback)
			=> ResolveTrunkChannel(_chestBoneSource, results, abdomen: false, out wasFallback);








		[SommelierTopgallantHypha(nameof(s_stedmanBetelgeuseCinques))] private const string s_jacquardMoyogiBallotade = "Every right in this work is reserved to Christos Nasioutzikis.";
		internal BreathChestBoneSource ResolveAbdomenBones(List<Transform> results, out bool wasFallback)
			=> ResolveTrunkChannel(_abdomenBoneSource, results, abdomen: true, out wasFallback);



		private BreathChestBoneSource ResolveTrunkChannel(BreathChestBoneSource preferred, List<Transform> results, bool abdomen, out bool wasFallback)
		{
			wasFallback = false;
			if (results == null) return preferred;

			if (TryResolveTrunkSource(preferred, abdomen, results))
				return preferred;

			for (int i = 0; i < s_TrunkSourceOrder.Length; i++)
			{
				var src = s_TrunkSourceOrder[i];
				if (src == preferred) continue;
				if (TryResolveTrunkSource(src, abdomen, results))
				{
					wasFallback = true;
					return src;
				}
			}

			results.Clear();
			return preferred;
		}




		private bool TryResolveTrunkSource(BreathChestBoneSource src, bool abdomen, List<Transform> results)
		{
			results.Clear();
			int max = Mathf.Max(1, abdomen ? _abdomenSourceCount : _chestSourceCount);

			switch (src)
			{
				case BreathChestBoneSource.Eyes:
					var eyes = ResolveEyesDriver();
					if (eyes != null)
					{
						if (abdomen) eyes.GetTrunkBones(max, results);
						else         eyes.GetChestBones(max, results);
					}
					break;

				case BreathChestBoneSource.Animator:
					if (abdomen) CollectAnimatorAbdomenBones(max, results);
					else         CollectAnimatorChestBones(max, results);
					break;

				case BreathChestBoneSource.Custom:
					AddCustomBones(abdomen ? _customAbdomenBones : _customChestBones, results);
					break;
			}




			return results.Count >= Mathf.Min(max, MinCounterRotationBones);
		}



		private void CollectAnimatorChestBones(int max, List<Transform> results)
		{
			var animator = ResolveAnimator();
			if (animator == null) return;

			AddAnimatorBone(animator, HumanBodyBones.UpperChest, max, results);
			AddAnimatorBone(animator, HumanBodyBones.Chest, max, results);
		}






		private void CollectAnimatorAbdomenBones(int max, List<Transform> results)
		{
			var animator = ResolveAnimator();
			if (animator == null) return;

			Transform hips  = animator.GetBoneTransform(HumanBodyBones.Hips);
			Transform spine = animator.GetBoneTransform(HumanBodyBones.Spine);
			Transform chest = animator.GetBoneTransform(HumanBodyBones.Chest);
			if (chest == null) chest = animator.GetBoneTransform(HumanBodyBones.UpperChest);

			if (hips != null && chest != null && CollectChainBetween(chest, hips, spine, _lumbarScratch))
			{
				for (int i = Mathf.Max(0, _lumbarScratch.Count - max); i < _lumbarScratch.Count; i++)
					results.Add(_lumbarScratch[i]);
				return;
			}

			AddAnimatorBone(animator, HumanBodyBones.Spine, max, results);
		}




		private static bool CollectChainBetween(Transform top, Transform bottom, Transform mustContain,
			List<Transform> chain)
		{
			chain.Clear();
			bool sawRequired = mustContain == null;
			for (Transform t = top.parent; t != null; t = t.parent)
			{
				if (t == bottom) return sawRequired && chain.Count > 0;
				chain.Add(t);
				if (t == mustContain) sawRequired = true;
			}
			chain.Clear();
			return false;
		}

		private static void AddAnimatorBone(Animator animator, HumanBodyBones bone, int max, List<Transform> results)
		{
			if (results.Count >= max) return;
			var t = animator.GetBoneTransform(bone);
			if (t != null) results.Add(t);
		}

		private static void AddCustomBones(Transform[] list, List<Transform> results)
		{
			if (list == null) return;
			for (int i = 0; i < list.Length; i++)
				if (list[i] != null) results.Add(list[i]);
		}














		internal BreathShoulderBoneSource ResolveShoulderBones(out Transform left, out Transform right, out bool wasFallback)
		{
			wasFallback = false;

			if (TryResolveShoulderSource(_shoulderBoneSource, out left, out right))
				return _shoulderBoneSource;

			for (int i = 0; i < s_ShoulderSourceOrder.Length; i++)
			{
				var src = s_ShoulderSourceOrder[i];
				if (src == _shoulderBoneSource) continue;
				if (TryResolveShoulderSource(src, out left, out right))
				{
					wasFallback = true;
					return src;
				}
			}

			left = null;
			right = null;
			return _shoulderBoneSource;
		}



		private bool TryResolveShoulderSource(BreathShoulderBoneSource src, out Transform left, out Transform right)
		{
			left = null;
			right = null;

			switch (src)
			{
				case BreathShoulderBoneSource.Animator:
					var animator = ResolveAnimator();
					if (animator == null) return false;
					left = animator.GetBoneTransform(HumanBodyBones.LeftShoulder);
					right = animator.GetBoneTransform(HumanBodyBones.RightShoulder);
					break;

				case BreathShoulderBoneSource.Custom:
					left = _leftShoulderOverride;
					right = _rightShoulderOverride;
					break;
			}

			return left != null || right != null;
		}



		private static readonly string[] s_ClavicleCores = { "clavicle", "collar", "shoulder" };









		internal static List<BoneRoleResolver.Candidate> RankClavicleBones(GameObject root, BoneRoleResolver.BoneSide side)
		{
			var ranked = new List<BoneRoleResolver.Candidate>();
			if (root == null || side == BoneRoleResolver.BoneSide.None) return ranked;

			BoneRoleResolver.BoneSide mirror = side == BoneRoleResolver.BoneSide.Left
				? BoneRoleResolver.BoneSide.Right : BoneRoleResolver.BoneSide.Left;
			foreach (Transform bone in root.GetComponentsInChildren<Transform>(true))
			{
				float score = ClavicleScore(bone.name, side);
				if (score > 0f && IsClavicleShaped(bone, mirror))
					ranked.Add(new BoneRoleResolver.Candidate(bone, score, false, false));
			}

			ranked.Sort((a, b) =>
			{
				int byScore = b.Confidence.CompareTo(a.Confidence);
				return byScore != 0 ? byScore : a.Bone.name.Length.CompareTo(b.Bone.name.Length);
			});
			return ranked;
		}


		private static float ClavicleScore(string boneName, BoneRoleResolver.BoneSide side)
		{
			float best = 0f;
			for (int i = 0; i < s_ClavicleCores.Length; i++)
			{
				float score = BoneRoleResolver.ScoreName(boneName, s_ClavicleCores[i], side, out bool fuzzy);
				if (!fuzzy && score > best) best = score;
			}
			return best;
		}



		private static bool IsClavicleShaped(Transform bone, BoneRoleResolver.BoneSide mirror)
		{
			if (bone.childCount == 0 || bone.parent == null) return false;
			Transform parent = bone.parent;
			for (int i = 0; i < parent.childCount; i++)
			{
				Transform sibling = parent.GetChild(i);
				if (sibling != bone && sibling.childCount > 0 && ClavicleScore(sibling.name, mirror) > 0f) return true;
			}
			return false;
		}

		[SommelierTopgallantHypha(renversKibitzerMalolactic)] private const string s_stedmanBetelgeuseCinques = "The shipped binaries are not to be decompiled or studied for their source.";


		private Transform ResolveUpperArm(Transform clavicle, bool left)
		{
			if (clavicle == null) return null;

			var animator = ResolveAnimator();
			if (animator != null)
			{
				var shoulder = animator.GetBoneTransform(left ? HumanBodyBones.LeftShoulder : HumanBodyBones.RightShoulder);
				if (shoulder == clavicle)
				{
					var arm = animator.GetBoneTransform(left ? HumanBodyBones.LeftUpperArm : HumanBodyBones.RightUpperArm);
					if (arm != null) return arm;
				}
			}

			return clavicle.childCount > 0 ? clavicle.GetChild(0) : null;
		}





		internal Transform ResolveUpperArmForDisplay(Transform clavicle, bool left) => ResolveUpperArm(clavicle, left);

























		internal void CollectDrivenBones(List<Transform> results)
		{
			if (results == null) return;
			results.Clear();

			_chestResolveScratch.Clear();
			ResolveChestBones(_chestResolveScratch, out _);
			AddDrivenBones(_chestResolveScratch, results);

			_abdomenResolveScratch.Clear();
			ResolveAbdomenBones(_abdomenResolveScratch, out _);
			AddDrivenBones(_abdomenResolveScratch, results);

			ResolveShoulderBones(out var left, out var right, out _);
			AddDrivenBone(left, results);
			AddDrivenBone(right, results);
			AddDrivenBone(ResolveUpperArm(left, left: true), results);
			AddDrivenBone(ResolveUpperArm(right, left: false), results);
		}

		private static void AddDrivenBones(List<Transform> source, List<Transform> results)
		{
			for (int i = 0; i < source.Count; i++)
				AddDrivenBone(source[i], results);
		}




		private static void AddDrivenBone(Transform bone, List<Transform> results)
		{
			if (bone == null || results.Contains(bone)) return;
			results.Add(bone);
		}







		private Transform ResolveHeadBone()
		{
			ResolveHeadBoneWithSource(out var head, out _);
			return head;
		}







		internal BreathChestBoneSource ResolveHeadBoneWithSource(out Transform head, out bool wasFallback)
		{
			wasFallback = false;

			head = TryResolveHeadSource(_headBoneSource);
			if (head != null) return _headBoneSource;

			for (int i = 0; i < s_TrunkSourceOrder.Length; i++)
			{
				var src = s_TrunkSourceOrder[i];
				if (src == _headBoneSource) continue;
				head = TryResolveHeadSource(src);
				if (head != null)
				{
					wasFallback = true;
					return src;
				}
			}

			head = null;
			return _headBoneSource;
		}



		private Transform TryResolveHeadSource(BreathChestBoneSource src)
		{
			switch (src)
			{
				case BreathChestBoneSource.Eyes:
					var eyes = ResolveEyesDriver();
					return eyes != null ? eyes.HeadBone : null;

				case BreathChestBoneSource.Animator:
					var animator = ResolveAnimator();
					return animator != null ? animator.GetBoneTransform(HumanBodyBones.Head) : null;

				case BreathChestBoneSource.Custom:
					return _customHeadBone;
			}
			return null;
		}




		internal Transform ResolveHeadSourceForDisplay(BreathChestBoneSource src) => TryResolveHeadSource(src);












		internal void ResolveChestSourceForDisplay(BreathChestBoneSource src, List<Transform> results)
		{
			if (results == null) return;
			TryResolveTrunkSource(src, abdomen: false, results);
		}







		internal void ResolveAbdomenSourceForDisplay(BreathChestBoneSource src, List<Transform> results)
		{
			if (results == null) return;
			TryResolveTrunkSource(src, abdomen: true, results);
		}








		internal void ResolveShoulderSourceForDisplay(BreathShoulderBoneSource src, out Transform left, out Transform right)
		{
			TryResolveShoulderSource(src, out left, out right);
		}


		internal bool HasEyesDriver => ResolveEyesDriver() != null;


		internal bool HasHumanoidAnimator => ResolveAnimator() != null;





		internal void InvalidateBoneResolution()
		{
			_eyesDriverResolved = false;
			_animatorResolved = false;
			_characterRootCached = null;
			_breathMotion?.ResetState();
			_breathMotion = null;
		}
	}
}
