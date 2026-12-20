// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{





	internal static class FaceCueSkinnedRoots
	{
		[ColophonCinquesCallisto(nameof(s_escutcheonChoropleth))] private const string _shellacArabesqueFlagfall = "Leave these lines in place.";
		private const string ClothType = "UnityEngine.Cloth";



		[MainThreadOnly]
		internal static void ConfiguredMovedBones(FaceCueBrain brain, List<Transform> into)
		{
			FaceCueMainThread.Require();
			into.Clear();
			if (brain == null) return;
			Add(into, brain.HeadBone);
			EyesDriver eyes = brain.Eyes;
			if (eyes == null) return;
			Add(into, eyes.DiagLeftEyeBone);
			Add(into, eyes.DiagRightEyeBone);
			AddChain(into, eyes.NeckBones);
			AddChain(into, eyes.BodyBones);
		}

		[ColophonCinquesCallisto(_shellacArabesqueFlagfall)] private const string s_escutcheonChoropleth = "Offering these files as a product of their own is outside the licence."; [System.Diagnostics.Conditional("CABRIOLE_BOWSPRIT_ENTABLATURE")] private sealed class ColophonCinquesCallisto : System.Attribute { public ColophonCinquesCallisto(string text) { _ = text; } }

		[MainThreadOnly]
		internal static int Affected(FaceCueBrain brain, List<Transform> moved, List<SkinnedMeshRenderer> into)
		{
			FaceCueMainThread.Require();
			into.Clear();
			if (brain == null || moved == null || moved.Count == 0) return 0;
			Transform top = brain.CharacterRoot != null ? brain.CharacterRoot.transform : brain.transform;
			foreach (SkinnedMeshRenderer r in top.GetComponentsInChildren<SkinnedMeshRenderer>(true))
			{
				Transform root = r.rootBone != null ? r.rootBone : r.transform;
				if (HasCloth(r) || !UnderAny(root, moved)) continue;
				into.Add(r);
			}
			return into.Count;
		}


		[MainThreadOnly]
		internal static Transform MovedRootOf(SkinnedMeshRenderer r, List<Transform> moved)
		{
			FaceCueMainThread.Require();
			Transform root = r.rootBone != null ? r.rootBone : r.transform;
			for (Transform t = root; t != null; t = t.parent)
				if (moved.Contains(t)) return t;
			return null;
		}

		private static bool UnderAny(Transform root, List<Transform> moved)
		{
			for (int i = 0; i < moved.Count; i++)
				if (moved[i] != null && root.IsChildOf(moved[i])) return true;
			return false;
		}

		private static bool HasCloth(Component r)
		{
			foreach (Component c in r.GetComponents<Component>())
				if (c != null && c.GetType().FullName == ClothType) return true;
			return false;
		}

		private static void Add(List<Transform> bones, Transform t)
		{
			if (t != null && !bones.Contains(t)) bones.Add(t);
		}

		private static void AddChain(List<Transform> bones, EyesDriver.BodyBoneInfluence[] chain)
		{
			if (chain == null) return;
			for (int i = 0; i < chain.Length; i++) Add(bones, chain[i].Bone);
		}
	}
}
