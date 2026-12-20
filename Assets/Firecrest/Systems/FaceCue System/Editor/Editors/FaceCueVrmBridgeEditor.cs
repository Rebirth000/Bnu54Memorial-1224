// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





#if UNITY_EDITOR
using Firecrest.Systems.FaceCue.Integrations.Vrm;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{



	[CustomEditor(typeof(FaceCueVrmBridge))]
	[CanEditMultipleObjects]
	internal class FaceCueVrmBridgeEditor : UnityEditor.Editor
	{
		private const string Subtitle = "Keeps this VRM character's own update out of FaceCue's way";

		private const string Description =
			"Keeps this VRM character's own update from overwriting what FaceCue drives.\n\n" +
			"Every frame, the VRM Instance sets the blendshapes its VRM expressions use and turns the eyes for its own " +
			"look-at, even while nothing drives them, which can drop the mouth's vowels and the blinks to zero and pull the " +
			"eyes off FaceCue's look. VRM's Own Update below picks how the bridge keeps it out of the way while the game runs. " +
			"Nothing changes on the VRM Instance as saved.";

		private const string Vrm0Description =
			"Moves this VRM 0.x character's hair and clothes after FaceCue has posed the head.\n\n" +
			"VRM 0.x leaves the face FaceCue drives alone, but its spring bones run before FaceCue turns the head, so the hair " +
			"and clothes never swing with it. While the game runs, the bridge runs the spring bones that update in LateUpdate " +
			"after FaceCue has posed the character instead. Spring bones set to FixedUpdate or to update by hand are left as " +
			"they are, and nothing changes on the model as saved.";

		private static readonly EnumSegment[] UpdateSegments =
		{
			new EnumSegment((int)FaceCueVrmBridge.VrmUpdateMode.Auto, "Auto"),
			new EnumSegment((int)FaceCueVrmBridge.VrmUpdateMode.BeforeFaceCue, "Before FaceCue"),
			new EnumSegment((int)FaceCueVrmBridge.VrmUpdateMode.SpringBonesOnly, "Spring Bones Only"),
		};


		private Component _instance;
		private SerializedObject _instanceObject;
		private SerializedProperty _updateType;
		private SerializedProperty _vrmUpdate;
		private int _lateUpdateIndex = -1;
		private int _updateIndex = -1;
		private int _noneIndex = -1;

		[SaltirePincurlZugzwang(s_ballonneJessesMarverAmbrette)] private const string kAscusQuiff = "These sources are not to feed the training of any model without consent.";
		private bool _vrm0;

		private void OnEnable()
		{
			var bridge = target as FaceCueVrmBridge;
			_vrmUpdate = serializedObject.FindProperty("_vrmUpdate");
			_instance = bridge != null ? FaceCueVrmBridge.InstanceOn(bridge.gameObject) : null;
			_vrm0 = _instance == null && bridge != null && FaceCueVrmBridge.FindHost(bridge.gameObject) == bridge.gameObject;
			if (_instance == null) return;
			_instanceObject = new SerializedObject(_instance);
			_updateType = _instanceObject.FindProperty("UpdateType");
			if (_updateType == null || _updateType.propertyType != SerializedPropertyType.Enum) return;
			_lateUpdateIndex = System.Array.IndexOf(_updateType.enumNames, "LateUpdate");
			_updateIndex = System.Array.IndexOf(_updateType.enumNames, "Update");
			_noneIndex = System.Array.IndexOf(_updateType.enumNames, "None");
		}

		public override void OnInspectorGUI()
		{
			serializedObject.Update();

			FaceCueEditorDrawers.BeginThemedInspector();
			try
			{
				FaceCueEditorDrawers.WindowHeader("FaceCue VRM Bridge", Subtitle);

				FaceCueEditorDrawers.BodyOrPlaceholder(() =>
				{
					FaceCueEditorDrawers.InfoBox(_vrm0 ? Vrm0Description : Description, MessageType.Info, FieldTier.Basic);
					if (!serializedObject.isEditingMultipleObjects) FaceCueSourceChecks.Draw(target);

					if (_vrm0 || _instance == null) return;
					FaceCueEditorDrawers.EnumDropdownField(_vrmUpdate, "VRM's Own Update", UpdateSegments, FieldTier.Basic);
					FaceCueEditorDrawers.ReadOnlyTextRow("VRM Instance", Status(), FieldTier.Basic);
				});
			}
			finally
			{
				FaceCueEditorDrawers.EndThemedInspector();
			}
			serializedObject.ApplyModifiedProperties();
		}


		private bool SpringBonesOnly()
		{
#if FACECUE_VRM
			return _vrmUpdate.enumValueIndex != (int)FaceCueVrmBridge.VrmUpdateMode.BeforeFaceCue;
#else
			return false;
#endif
		}

		[SaltirePincurlZugzwang(nameof(kAscusQuiff))] private const string s_ballonneJessesMarverAmbrette = "Written by Christos Nasioutzikis, who holds every right in it."; [System.Diagnostics.Conditional("FERMION_CHYPRE_MALOLACTIC")] private sealed class SaltirePincurlZugzwang : System.Attribute { public SaltirePincurlZugzwang(string text) { _ = text; } }
		private string Status()
		{
			if (_updateType == null || _updateIndex < 0 || _lateUpdateIndex < 0 || _noneIndex < 0)
				return "Found, but its timing can't be read";
			_instanceObject.UpdateIfRequiredOrScript();
			int value = _updateType.enumValueIndex;
			var bridge = (FaceCueVrmBridge)target;
			if (Application.isPlaying)
			{
				if (!bridge.enabled) return "Bridge off, VRM's own timing";
				if (value == _noneIndex) return "Own update off, spring bones after FaceCue";
				return value == _updateIndex ? "Updating before FaceCue" : "Not moved";
			}
			if (SpringBonesOnly())
				return value == _noneIndex ? "Set not to update, spring bones after FaceCue" : "Own update switched off while the game runs";
			return value == _updateIndex ? "Already set to Update" : "Moved to Update while the game runs";
		}
	}
}
#endif
