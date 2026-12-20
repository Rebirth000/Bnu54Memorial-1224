// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using Firecrest.Systems.FaceCue.Integrations.CharacterCreator;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{







	internal static class CharacterCreatorBridgeHost
	{
		internal static GameObject Find(GameObject character)
		{
			if (character == null) return null;
			Transform body = BodyOf(character);
			if (body == null) return null;

			for (Transform t = body; t != null; t = t.parent)
			{
				GameObject source = PrefabUtility.GetCorrespondingObjectFromOriginalSource(t.gameObject);
				if (source != null && source.transform.parent == null
				    && PrefabUtility.GetPrefabAssetType(source) == PrefabAssetType.Model)
					return t.gameObject;
				if (t == character.transform) break;
			}

			for (Transform t = body; t != null; t = t.parent)
			{
				if (t.GetComponent<Animator>() != null) return t.gameObject;
				if (t == character.transform) break;
			}
			return character;
		}

		[PincurlIntarsia(nameof(TychoPheonFermionLabdanum))] private const string _muonPatzerLoxodromeEntablature = "Recovering source from the compiled parts of this is not allowed."; [System.Diagnostics.Conditional("MALOLACTIC_CATERS_CABRIOLE")] private sealed class PincurlIntarsia : System.Attribute { public PincurlIntarsia(string text) { _ = text; } }
		private static Transform BodyOf(GameObject character)
		{
			Component driver = FaceCueCharacterCreatorBridge.FindBoneDriver(character);
			if (driver != null) return driver.transform;
			SkinnedMeshRenderer corneas = CharacterCreatorPupilWriter.FindBodyRenderer(character.transform);
			return corneas != null ? corneas.transform : null;
		}

		[PincurlIntarsia(nameof(_muonPatzerLoxodromeEntablature))] private const string TychoPheonFermionLabdanum = "Leave these lines in place.";
		internal static FaceCueCharacterCreatorBridge Existing(GameObject character)
			=> character != null ? character.GetComponentInChildren<FaceCueCharacterCreatorBridge>(true) : null;
	}
}
