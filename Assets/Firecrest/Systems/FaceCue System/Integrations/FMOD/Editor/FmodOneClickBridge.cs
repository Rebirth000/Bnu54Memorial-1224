// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.

#if UNITY_EDITOR && FACECUE_FMOD
using Firecrest.Systems.FaceCue.Integrations.Fmod;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.OneClick
{


	internal sealed class FmodOneClickBridge : IOneClickBridge
	{
		public string Id => "facecue.fmod";
		public string DisplayName => "FMOD Bridge";
		public string Tooltip =>
			"FMOD for Unity is in the project. The bridge lets this character speak lines played through FMOD.";
		public string HelpKey => "oneclickwizard.action.fmodbridge";
		public OneClickBridgeCategory Category => OneClickBridgeCategory.Voice;
		public int Order => 0;
		public bool RememberPerProject => true;
		public string PickerTooltip =>
			"Whether Apply adds the bridge.\n\nCreate: adds it beside the FaceCue Brain, as the character's Voice Source.\n" +
			"None: leaves it out.";

		public OneClickBridgeRequirement Requirement(OneClickBridgeContext context)
		{
			if (context == null || context.Character == null) return OneClickBridgeRequirement.NotApplicable;
			return OneClickBridgeRequirement.Recommended;
		}

		public bool IsPresent(OneClickBridgeContext context, out string keptTooltip)
		{
			keptTooltip = "This character already carries the bridge, so nothing is added.";
			if (context == null || context.Character == null) return false;
			return context.Character.GetComponentInChildren<FaceCueFmodBridge>(true) != null;
		}

		public void Apply(OneClickBridgeApplyContext context)
		{
			if (context == null || context.CharacterRoot == null) return;
			GameObject host = context.BrainHost ?? context.CharacterRoot;

			FaceCueFmodBridge bridge = context.CharacterRoot.GetComponentInChildren<FaceCueFmodBridge>(true);
			if (bridge == null)
				bridge = (FaceCueFmodBridge)context.AddComponent(host, typeof(FaceCueFmodBridge));
			if (bridge == null) return;

			SpeakerContext speaker = host.GetComponent<SpeakerContext>();
			if (speaker == null) return;

			var serialized = new SerializedObject(speaker);
			SerializedProperty slot = serialized.FindProperty("_voiceSource")?.FindPropertyRelative("_object");
			if (slot == null || slot.objectReferenceValue != null) return;

			slot.objectReferenceValue = bridge;
			if (context.RecordUndo) serialized.ApplyModifiedProperties();
			else serialized.ApplyModifiedPropertiesWithoutUndo();
			EditorUtility.SetDirty(speaker);
		}
	}
}
#endif
