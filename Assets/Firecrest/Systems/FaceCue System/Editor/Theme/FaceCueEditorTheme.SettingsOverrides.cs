// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.











#if UNITY_EDITOR
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{
	internal partial class FaceCueEditorTheme
	{
		[Header("Settings Overrides Tooltip")]
		[Tooltip("Title shown at the top-left of the overrides tooltip, naming the window it describes.")]
		public Color SettingsOverridesTitleColor = new Color(0.7803922f, 0.6117647f, 0.26666668f, 1f);

		[Tooltip("Text of a group or subgroup name chip.")]
		public Color SettingsOverridesGroupNameColor = new Color(0.4666667f, 0.41176474f, 0.24705884f, 1f);

		[Tooltip("How much dimmer each nesting level is drawn than the one above it. Zero draws a subgroup exactly as its parent group.")]
		[Range(0f, 0.8f)]
		public float SettingsOverridesDepthFade = 0.25f;

		[Tooltip("Underline under the total-overrides count in the header.")]
		public Color SettingsOverridesTotalUnderlineColor = new Color(0.780f, 0.612f, 0.267f, 1f);

		[Tooltip("Underline under one group's override count.")]
		public Color SettingsOverridesGroupUnderlineColor = new Color(0.46274513f, 0.41176474f, 0.24705884f, 1f);

		[Tooltip("Underline under a single overridden setting.")]
		public Color SettingsOverridesSettingUnderlineColor = new Color(0.37254903f, 0.50980395f, 0.7058824f, 1f);
	}
}
#endif
