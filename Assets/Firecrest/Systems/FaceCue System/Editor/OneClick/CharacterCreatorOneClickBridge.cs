// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.

#if UNITY_EDITOR
using Firecrest.Systems.FaceCue.Editor;
using Firecrest.Systems.FaceCue.Integrations.CharacterCreator;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.OneClick.Editor
{

	internal sealed class CharacterCreatorOneClickBridge : IOneClickBridge
	{
		public string Id => "facecue.cc";
		public string DisplayName => "Character Creator Bridge";
		public string Tooltip =>
			"Keeps this Character Creator character's own scripts in step with FaceCue, and on the tiers with no " +
			"pupil blend shapes sizes the pupils through the eye material.";
		public string HelpKey => "oneclickwizard.action.ccbridge";
		public OneClickBridgeCategory Category => OneClickBridgeCategory.Character;
		public int Order => 100;
		public bool RememberPerProject => false;
		public string PickerTooltip =>
			"Whether Apply adds the bridge.\n\nCreate: adds it to the character's model root.\nNone: leaves it out.";

		public OneClickBridgeRequirement Requirement(OneClickBridgeContext context)
		{
			if (context == null || context.Character == null) return OneClickBridgeRequirement.NotApplicable;
			bool materialPupil = FaceCueCharacterCreatorBridge.IsMaterialPupilFamily(context.FamilyId);
			bool boneDriver = FaceCueCharacterCreatorBridge.FindBoneDriver(context.Character) != null;
			return materialPupil || boneDriver
				? OneClickBridgeRequirement.Recommended
				: OneClickBridgeRequirement.NotApplicable;
		}

		public bool IsPresent(OneClickBridgeContext context, out string keptTooltip)
		{
			keptTooltip = null;
			if (context == null || context.Character == null) return false;

			if (CharacterCreatorBridgeHost.Existing(context.Character) != null)
			{
				keptTooltip = "This character already carries the bridge, so nothing is added.";
				return true;
			}

			bool boneDriver = FaceCueCharacterCreatorBridge.FindBoneDriver(context.Character) != null;
			if (!boneDriver && OlderPupilScriptOn(context.Character))
			{
				keptTooltip = "This character already sizes its pupils with the Pupil Material script, so nothing is added.";
				return true;
			}

			return false;
		}

		public void Apply(OneClickBridgeApplyContext context)
		{
			if (context == null || context.CharacterRoot == null) return;

			bool materialPupil = FaceCueCharacterCreatorBridge.IsMaterialPupilFamily(context.Family?.Recipe?.familyId);
			bool boneDriver = FaceCueCharacterCreatorBridge.FindBoneDriver(context.CharacterRoot) != null;
			if (!materialPupil && !boneDriver) return;
			if (CharacterCreatorBridgeHost.Existing(context.CharacterRoot) != null) return;
			if (!boneDriver && OlderPupilScriptOn(context.CharacterRoot)) return;

			GameObject host = CharacterCreatorBridgeHost.Find(context.CharacterRoot);
			if (host == null) return;
			context.AddComponent(host, typeof(FaceCueCharacterCreatorBridge));
		}

		private static bool OlderPupilScriptOn(GameObject character)
		{
			if (character == null) return false;
#pragma warning disable CS0618
			return character.GetComponentInChildren<CharacterCreatorPupilMaterial>(true) != null;
#pragma warning restore CS0618
		}
	}
}
#endif
