// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.

#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.Editor;
using UnityEngine;
#if FACECUE_UMA
using Firecrest.Systems.FaceCue.Editor.Editors;
using UnityEditor;
#endif

namespace Firecrest.Systems.FaceCue.Integrations.Uma
{



	internal sealed class FaceCueUmaBridgeCheck : IFaceCueCharacterCheck
	{
#if FACECUE_UMA
		private static readonly Dictionary<FaceCueUmaBridge, bool> _onAvatar = new Dictionary<FaceCueUmaBridge, bool>();

		static FaceCueUmaBridgeCheck()
		{
			FaceCueSourceChecks.CharacterCacheCleared += () => _onAvatar.Clear();
		}
#endif

		public Type ComponentType => typeof(FaceCueUmaBridge);

		public string DisplayLabel(Component component) => "UMA Bridge";

		public void Check(Component component, List<FaceCueSourceIssue> issues)
		{
			var bridge = (FaceCueUmaBridge)component;
#if !FACECUE_UMA
			issues.Add(FaceCueSourceIssue.Warning("The UMA integration is off, so the UMA Bridge does nothing.")
				.WithExplanation("UMA Integration Off",
					"FaceCue's UMA 3 integration is off in the FaceCue Hub, so this bridge doesn't drive the character's face.\n\n" +
					"The integration turns on by itself when UMA 3 is in the project. If it already is, refresh the integrations.")
				.WithButton("Refresh Integrations", FaceCueDefineProvider.Refresh));
#else
			if (!bridge.enabled)
				issues.Add(FaceCueSourceIssue.Warning("The UMA Bridge is switched off.")
					.WithExplanation("UMA Bridge Switched Off",
						"While the UMA Bridge is switched off, FaceCue cannot build or drive this UMA character's face shapes.\n\n" +
						"Enable the UMA Bridge so FaceCue can drive the face.")
					.WithButton("Enable UMA Bridge", () =>
					{
						if (bridge == null) return;
						FaceCuePrefabSafeEdit.EditComponent(bridge, "Enable UMA Bridge", so =>
						{
							SerializedProperty enabledProp = so.FindProperty("m_Enabled");
							if (enabledProp != null) enabledProp.boolValue = true;
						});
						bridge.RegisterFace();
					}));

			if (!OnAvatar(bridge))
			{
				issues.Add(FaceCueSourceIssue.Warning("The UMA Bridge has no Dynamic Character Avatar on its object.")
					.WithExplanation("No UMA Avatar",
						"The bridge drives the face of the UMA character whose Dynamic Character Avatar is on its own object. There " +
						"is none here, so the bridge does nothing.\n\nPut the bridge on the object that carries the avatar.")
					.WithButton("Select the UMA Bridge", () => FaceCueSourceChecks.Open(bridge)));
				return;
			}

			FaceCueBrain brain = bridge.Character;
			if (brain == null)
			{
				issues.Add(FaceCueSourceIssue.Warning("No FaceCue Brain is on this object or above it.")
					.WithExplanation("No Character to Drive",
						"The bridge drives the face of the character whose FaceCue Brain is on its object or above it, or the one " +
						"assigned as its Character. There is neither, so it has no character to drive.\n\nSet the character up " +
						"with the OneClick Wizard, or assign its Character."));
				return;
			}

			if (FaceCueUmaBridge.OutsideCharacterRoot(bridge))
				issues.Add(FaceCueSourceIssue.Warning("The UMA character is outside its FaceCue Brain's Character Root.")
					.WithExplanation("Outside the Character Root",
						"FaceCue finds a character's face only inside its FaceCue Brain's Character Root, and this UMA character " +
						"is outside the root of the brain on {" + brain.name + "}, so FaceCue can't drive its face.\n\n" +
						"Set that Character Root to the UMA character's object.")
					.WithButton("Set the Character Root Here", () => FaceCueUmaBridgeEditor.SetCharacterRootHere(bridge)));
#endif
		}

#if FACECUE_UMA
		private static bool OnAvatar(FaceCueUmaBridge bridge)
		{
			if (_onAvatar.TryGetValue(bridge, out bool on)) return on;
			on = FaceCueUmaBridge.FindHost(bridge.gameObject) == bridge.gameObject;
			_onAvatar[bridge] = on;
			return on;
		}
#endif
	}
}
#endif
