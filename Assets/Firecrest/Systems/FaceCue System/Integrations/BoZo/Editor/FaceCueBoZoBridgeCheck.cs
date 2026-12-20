// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.Integrations.BoZo;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{
	internal sealed class FaceCueBoZoBridgeCheck : IFaceCueCharacterCheck
	{
		private const string Label = "BoZo Bridge";

#if FACECUE_BOZO
		private static readonly Dictionary<FaceCueBoZoBridge, bool> _onCharacter = new Dictionary<FaceCueBoZoBridge, bool>();
		private static readonly Dictionary<Mesh, bool> _faceShapes = new Dictionary<Mesh, bool>();

		static FaceCueBoZoBridgeCheck()
		{
			FaceCueSourceChecks.CharacterCacheCleared += Forget;
		}

		private static void Forget()
		{
			_onCharacter.Clear();
			_faceShapes.Clear();
		}
#endif

		public Type ComponentType => typeof(FaceCueBoZoBridge);

		public string DisplayLabel(Component component) => Label;

		public void Check(Component component, List<FaceCueSourceIssue> issues)
		{
			var bridge = (FaceCueBoZoBridge)component;
#if !FACECUE_BOZO
			issues.Add(FaceCueSourceIssue.Warning("The BoZo integration is off, so FaceCue follows a rebuilt BoZo character a frame late.")
				.WithExplanation("BoZo Integration Off",
					"FaceCue's BoZo Modular Characters integration is off in the FaceCue Hub. The bridge still drives the " +
					"character's face, but FaceCue notices each time BoZo rebuilds the character, on its first build or after an " +
					"outfit change, a frame after it happens. Turning the integration on lets FaceCue follow each rebuild in the " +
					"same frame.\n\nThe integration turns on by itself when BoZo is in the project. If it already is, refresh " +
					"the integrations.")
				.WithButton("Refresh Integrations", FaceCueDefineProvider.Refresh));
#else
			SkinnedMeshRenderer face = bridge.FaceRenderer;
			bool faceShapes = HasFaceShapes(face != null ? face.sharedMesh : null);
			if (!faceShapes && !OnCharacter(bridge))
			{
				issues.Add(FaceCueSourceIssue.Warning("The BoZo Bridge has no BoZo character on its object.")
					.WithExplanation("No BoZo Character",
						"The bridge drives the face of the BoZo character on its own object, the root that carries BoZo's Outfit " +
						"System. There is none here, so the bridge does nothing.\n\nPut the bridge on the character's root.")
					.WithButton("Select the BoZo Bridge", () => FaceCueSourceChecks.Open(bridge)));
				return;
			}

			if (bridge.Character == null)
				issues.Add(FaceCueSourceIssue.Warning("No FaceCue Brain is on this object or above it.")
					.WithExplanation("No Character to Drive",
						"The bridge drives the face of the character whose FaceCue Brain is on its object or above it, or the one " +
						"assigned as its Character. There is neither, so it has no character to drive.\n\nSet the character up " +
						"with the OneClick Wizard, or assign its Character."));

			if (!Application.isPlaying && !faceShapes)
				issues.Add(FaceCueSourceIssue.Warning("The BoZo character's face isn't built in the editor.")
					.WithExplanation("Face Not Built Yet",
						"BoZo builds this character when the game runs, so its face isn't there to set up in the editor.\n\n" +
						"Set a character saved with BoZo's Save as Prefab as the bridge's Editor Stand-In, and it shows in this " +
						"one's place.")
					.WithButton("Select the BoZo Bridge", () => FaceCueSourceChecks.Open(bridge)));
#endif
		}

#if FACECUE_BOZO
		private static bool OnCharacter(FaceCueBoZoBridge bridge)
		{
			if (_onCharacter.TryGetValue(bridge, out bool on)) return on;
			on = FaceCueBoZoBridge.FindOutfitSystem(bridge.transform) != null;
			_onCharacter[bridge] = on;
			return on;
		}

		private static bool HasFaceShapes(Mesh mesh)
		{
			if (mesh == null) return false;
			if (_faceShapes.TryGetValue(mesh, out bool has)) return has;
			has = FaceCueBoZoBridge.HasFaceShapes(mesh);
			_faceShapes[mesh] = has;
			return has;
		}
#endif
	}
}
#endif
