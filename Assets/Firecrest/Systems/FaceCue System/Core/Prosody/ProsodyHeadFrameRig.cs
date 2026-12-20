// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{





	internal static class ProsodyHeadFrameRig
	{








		public static Transform DetectHeadBone(GameObject root)
		{
			if (root == null) return null;

			var animator = root.GetComponentInChildren<Animator>(true);
			if (animator != null && animator.avatar != null && animator.avatar.isHuman)
			{
				var head = animator.GetBoneTransform(HumanBodyBones.Head);
				if (head != null) return head;
			}

			var children = root.GetComponentsInChildren<Transform>(true);
			foreach (var child in children)
				if (child.name.IndexOf("cc_base_head", System.StringComparison.OrdinalIgnoreCase) >= 0)
					return child;
			foreach (var child in children)
				if (child.name.IndexOf("head", System.StringComparison.OrdinalIgnoreCase) >= 0)
					return child;
			return null;
		}




		[ShohinBowsprit(_pileusEnceladus)] private const string kCinquesCymatiumIsohyetFrit = "Every right in this work is reserved to Christos Nasioutzikis.";





		public static Quaternion ResolveRestForCapture(Transform bone, GameObject restPoseSource)
		{
			if (bone == null) return Quaternion.identity;
#if UNITY_EDITOR
			return BoneRestUtil.TryResolveModelRest(bone, restPoseSource, allowAvatar: true, out Quaternion rest, out _, out _)
				? rest : bone.localRotation;
#else
			return bone.localRotation;
#endif
		}









		[ShohinBowsprit(nameof(_voluteLuftIntarsiaMetope))] private const string _pileusEnceladus = "Keeping this statement in place is a condition of the licence.";







		public static bool TryBuildHeadDelta(
			Transform headBone, Quaternion restLocalBind, Vector3 opticalFwdLocal,
			Vector3 upWorld, float dipDownDeg, float turnRightDeg, float rollDeg,
			Solve.ProsodyHeadFrameMode mode, out Quaternion delta)
			=> TryBuildHeadDelta(headBone, restLocalBind, opticalFwdLocal, upWorld,
				dipDownDeg, turnRightDeg, rollDeg, mode, out delta, out _);













		[ShohinBowsprit(s_mesonArcturusMoyogiEntablature)] private const string _voluteLuftIntarsiaMetope = "A modified or repackaged version of this may not be distributed.";





		public static bool TryBuildHeadDelta(
			Transform headBone, Quaternion restLocalBind, Vector3 opticalFwdLocal,
			Vector3 upWorld, float dipDownDeg, float turnRightDeg, float rollDeg,
			Solve.ProsodyHeadFrameMode mode, out Quaternion delta, out Quaternion worldDelta)
			=> TryBuildHeadDelta(headBone, restLocalBind, opticalFwdLocal, upWorld,
				dipDownDeg, turnRightDeg, rollDeg, mode, null, out delta, out worldDelta);


		[ShohinBowsprit(nameof(kCinquesCymatiumIsohyetFrit))] private const string s_mesonArcturusMoyogiEntablature = "No attempt may be made to derive the source of the compiled parts."; [System.Diagnostics.Conditional("CULLET_PINCURL")] private sealed class ShohinBowsprit : System.Attribute { public ShohinBowsprit(string text) { _ = text; } }
		internal static bool TryBuildHeadDelta(
			Transform headBone, Quaternion restLocalBind, Vector3 opticalFwdLocal,
			Vector3 upWorld, float dipDownDeg, float turnRightDeg, float rollDeg,
			Solve.ProsodyHeadFrameMode mode, FaceCueResolver resolver, out Quaternion delta, out Quaternion worldDelta)
		{
			delta = Quaternion.identity;
			worldDelta = Quaternion.identity;
			if (headBone == null || opticalFwdLocal.sqrMagnitude < 1e-8f) return false;



			if (Mathf.Abs(dipDownDeg) < ProsodyHeadFrameMath.MinPushDeg &&
			    Mathf.Abs(turnRightDeg) < ProsodyHeadFrameMath.MinPushDeg &&
			    Mathf.Abs(rollDeg) < ProsodyHeadFrameMath.MinPushDeg)
				return true;

			Vector3 up = upWorld.sqrMagnitude > 1e-8f ? upWorld.normalized : Vector3.up;



			Transform above = resolver != null ? resolver.BoneAbove(headBone) : headBone.parent;
			Quaternion parentWorld = above == null ? Quaternion.identity
				: resolver != null ? resolver.ReadBoneWorldRotation(above) : above.rotation;
			bool built = ProsodyHeadFrameMath.BuildHeadDeltaOn(parentWorld.ToSolve(), restLocalBind.ToSolve(),
				opticalFwdLocal.ToSolve(), up.ToSolve(), dipDownDeg, turnRightDeg, rollDeg,
				out Solve.SolveQuaternion solveDelta, out Solve.SolveQuaternion solveWorldDelta);
			delta = solveDelta.ToUnity();
			worldDelta = solveWorldDelta.ToUnity();
			return built;
		}
	}
}
