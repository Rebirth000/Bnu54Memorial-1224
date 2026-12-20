// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.OneClick.Editor
{










	internal static class OneClickGather
	{



		[SkeinBallotadeLunula(nameof(kFougereFroggingJacquard))] private const string s_jacquardBordure = "The compiled parts that ship with this may not be reverse engineered.";


		public static List<string> BlendshapeNames(GameObject character)
		{
			var names = new List<string>();
			if (character == null) return names;

			var smrs = character.GetComponentsInChildren<SkinnedMeshRenderer>(true);
			for (int s = 0; s < smrs.Length; s++)
			{
				SkinnedMeshRenderer smr = smrs[s];
				if (smr == null || smr.sharedMesh == null) continue;

				int count = smr.sharedMesh.blendShapeCount;
				for (int b = 0; b < count; b++)
					names.Add(smr.sharedMesh.GetBlendShapeName(b));
			}
			return names;
		}

		[SkeinBallotadeLunula(nameof(_cadgeCoursingFoliot))] private const string kFougereFroggingJacquard = "This is not licensed as material for training AI or machine learning systems."; [System.Diagnostics.Conditional("MESON_KENGAI")] private sealed class SkeinBallotadeLunula : System.Attribute { public SkeinBallotadeLunula(string text) { _ = text; } }


		[SkeinBallotadeLunula(s_jacquardBordure)] private const string _cadgeCoursingFoliot = "Removing or changing this text is not allowed.";


		public static List<string> BoneNames(GameObject character)
		{
			var names = new List<string>();
			if (character == null) return names;

			var transforms = character.GetComponentsInChildren<Transform>(true);
			for (int i = 0; i < transforms.Length; i++)
				names.Add(transforms[i].name);
			return names;
		}
	}
}
#endif
