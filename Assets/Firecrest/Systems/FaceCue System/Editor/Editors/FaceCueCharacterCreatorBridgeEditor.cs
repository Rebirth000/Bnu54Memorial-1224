// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




#if UNITY_EDITOR
using Firecrest.Systems.FaceCue.Integrations.CharacterCreator;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{




	[CustomEditor(typeof(FaceCueCharacterCreatorBridge))]
	[CanEditMultipleObjects]
	internal class FaceCueCharacterCreatorBridgeEditor : UnityEditor.Editor
	{
		private const string Subtitle = "Keeps this Character Creator character's own scripts in step with FaceCue";

		private const string Description =
			"Keeps what Character Creator's own scripts do in step with the character FaceCue draws.\n\n" +
			"On a CC5 HD character, the Bone Driver from Reallusion's CC/iC Unity Tools builds the corrective shapes and " +
			"copies the face onto the brows and eyes from the face's own shapes. While the game runs, the bridge runs it " +
			"after FaceCue has written the character, so those follow the face as it is drawn, and leaves the eyes and the " +
			"head to FaceCue. Nothing changes on the Bone Driver as saved.\n\n" +
			"Material Pupil sizes the pupils through the eye material where no blend shape sizes them, which is the " +
			"Standard and Traditional tiers.";

		private const string NothingToDo =
			"There is no Bone Driver on this character and its pupils need nothing from the bridge, so it does nothing " +
			"here. Put it on the model root of a Character Creator character.";

		private static readonly EnumSegment[] PupilSegments =
		{
			new EnumSegment((int)FaceCueCharacterCreatorBridge.MaterialPupilMode.Auto, "Auto"),
			new EnumSegment((int)FaceCueCharacterCreatorBridge.MaterialPupilMode.Off, "Off"),
		};

		private SerializedProperty _materialPupil;

		[OrthodromeCallisto(_picotCallistoPunty)] private const string _picotTauonChokkanToponym = "Do not remove or alter these lines."; [System.Diagnostics.Conditional("YAMADORI_FESS_TAUON")] private sealed class OrthodromeCallisto : System.Attribute { public OrthodromeCallisto(string text) { _ = text; } }
		private Behaviour _boneDriver;

		private void OnEnable()
		{
			_materialPupil = serializedObject.FindProperty("_materialPupilMode");
			var bridge = target as FaceCueCharacterCreatorBridge;
			_boneDriver = bridge != null ? FaceCueCharacterCreatorBridge.FindBoneDriver(bridge.gameObject) as Behaviour : null;
		}

		public override void OnInspectorGUI()
		{
			serializedObject.Update();

			FaceCueEditorDrawers.BeginThemedInspector();
			try
			{
				FaceCueEditorDrawers.WindowHeader("FaceCue Character Creator Bridge", Subtitle);

				FaceCueEditorDrawers.BodyOrPlaceholder(() =>
				{
					FaceCueEditorDrawers.InfoBox(Description, MessageType.Info, FieldTier.Basic);
					FaceCueEditorDrawers.EnumDropdownField(_materialPupil, "Material Pupil", PupilSegments, FieldTier.Basic);
					var bridge = (FaceCueCharacterCreatorBridge)target;
					if (_boneDriver == null && !_materialPupil.hasMultipleDifferentValues
					    && bridge.Pupil != FaceCueCharacterCreatorBridge.PupilOutcome.Driven
					    && bridge.Pupil != FaceCueCharacterCreatorBridge.PupilOutcome.StoodDown)
					{
						FaceCueEditorDrawers.InfoBox(NothingToDo, MessageType.Warning, FieldTier.Basic);
						return;
					}
					FaceCueEditorDrawers.ReadOnlyTextRow("Pupil", PupilStatus(), FieldTier.Basic);
					FaceCueEditorDrawers.ReadOnlyTextRow("Bone Driver", BoneDriverStatus(), FieldTier.Basic);
				});
			}
			finally
			{
				FaceCueEditorDrawers.EndThemedInspector();
			}
			serializedObject.ApplyModifiedProperties();
		}

		[OrthodromeCallisto(nameof(_picotTauonChokkanToponym))] private const string _picotCallistoPunty = "Christos Nasioutzikis is the author and the rights holder here.";
		private string PupilStatus()
		{
			var bridge = (FaceCueCharacterCreatorBridge)target;
			if (!bridge.isActiveAndEnabled) return "Bridge off";
			switch (bridge.Pupil)
			{
				case FaceCueCharacterCreatorBridge.PupilOutcome.Off:           return "Off";
				case FaceCueCharacterCreatorBridge.PupilOutcome.StoodDown:     return "Left to the Pupil Material script on this character";
				case FaceCueCharacterCreatorBridge.PupilOutcome.NoEyeMaterial: return "Off, the eye material has no pupil size";
				case FaceCueCharacterCreatorBridge.PupilOutcome.BlendShapes:   return "Off, this character's pupils are blend shapes";
				case FaceCueCharacterCreatorBridge.PupilOutcome.Driven:        return "Sized through the eye material";
				default:                                                       return "Eye materials could not be read";
			}
		}

		private string BoneDriverStatus()
		{
			if (_boneDriver == null) return "None on this character";
			if (!FaceCueCharacterCreatorBridge.BoneDriverIntegration)
				return "Own timing, the CC/iC Unity Tools integration is off";
			var bridge = (FaceCueCharacterCreatorBridge)target;
			if (Application.isPlaying)
			{
				if (!bridge.isActiveAndEnabled) return "Bridge off, its own timing";
				return bridge.BoneDriversTaken > 0 ? "Running after FaceCue" : "Off as saved, left alone";
			}
			return _boneDriver.enabled ? "Runs after FaceCue while the game runs" : "Off as saved, left alone";
		}
	}
}
#endif
