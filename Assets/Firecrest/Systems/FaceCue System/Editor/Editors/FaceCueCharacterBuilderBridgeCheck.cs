// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.

#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{


	internal sealed class FaceCueCharacterBuilderBridgeCheck : IFaceCueCharacterCheck
	{
		public Type ComponentType => typeof(FaceCueCharacterBuilderBridge);

		public string DisplayLabel(Component component)
		{
			if (component is FaceCueCharacterBuilderBridge bridge && !string.IsNullOrEmpty(bridge.BuilderName))
				return bridge.BuilderName + " Bridge";
			return "Character Bridge";
		}

		public void Check(Component component, List<FaceCueSourceIssue> issues)
		{
			var bridge = (FaceCueCharacterBuilderBridge)component;
			if (bridge.enabled) return;

			string label = DisplayLabel(bridge);
			string builder = !string.IsNullOrEmpty(bridge.BuilderName) ? bridge.BuilderName : "the character builder";
			issues.Add(FaceCueSourceIssue.Warning("The " + label + " is switched off.")
				.WithExplanation(label + " Switched Off",
					"While the " + label + " is switched off, " + builder + "'s own face animation can fight FaceCue " +
					"and FaceCue will not follow rebuilt face meshes.\n\nEnable the " + label + " to keep them in step.")
				.WithButton("Enable " + label, () =>
				{
					if (bridge == null) return;
					FaceCuePrefabSafeEdit.EditComponent(bridge, "Enable " + label, so =>
					{
						SerializedProperty enabledProp = so.FindProperty("m_Enabled");
						if (enabledProp != null) enabledProp.boolValue = true;
					});
					bridge.RefreshFaceClips();
				}));
		}
	}
}
#endif
