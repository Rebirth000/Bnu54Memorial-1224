// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
// Themed CustomEditor for the example SimpleLookTargetSource: WindowHeader,
// References + Active Title sections, foldable Internal Status that reads live
// runtime state straight off the component.

#if UNITY_EDITOR
using Firecrest.Systems.FaceCue.Integrations.LookAt;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{
	/// <summary>
	/// CustomEditor for <see cref="SimpleLookTargetSource"/>. Renders the
	/// example ILookTargetSource implementation with a window header,
	/// References + Active Titles, and a foldable Internal Status section
	/// showing live target / active-method state.
	/// </summary>
	[CustomEditor(typeof(SimpleLookTargetSource))]
	[CanEditMultipleObjects]
	public class SimpleLookTargetSourceEditor : UnityEditor.Editor
	{
		const string FoldKeyPrefix = "FaceCueEditor.SimpleLookTargetSource.";

		SerializedProperty _target;
		SerializedProperty _active;

		void OnEnable()
		{
			_target = serializedObject.FindProperty("_target");
			_active = serializedObject.FindProperty("_active");
		}

		public override void OnInspectorGUI()
		{
			serializedObject.Update();
			FaceCueInspector.BeginThemedInspector(target, cull: false);
			try
			{
				FaceCueInspector.WindowHeader("Simple Look Target Source",
					"Example look target source for a FaceCue character");

				FaceCueInspector.BodyOrPlaceholder(() =>
				{
					FaceCueInspector.InfoBox(
						"An example to copy from. Drag something into Target, turn Active on, and assign " +
						"this component as the character's Look Target Source on the FaceCue Brain.",
						MessageType.Info);
					if (!serializedObject.isEditingMultipleObjects) FaceCueInspector.NeedsAttentionSection(target);

					DrawReferences();
					DrawActive();
					DrawInternalStatus();
				});
			}
			finally
			{
				FaceCueInspector.EndThemedInspector();
			}
			serializedObject.ApplyModifiedProperties();
		}

		#region References

		void DrawReferences()
		{
			FaceCueInspector.Title("References", null, () =>
				FaceCueInspector.HeadlessBox(() =>
				{
					FaceCueInspector.Field(_target, "Target", FaceCueInspectorTier.Basic);
				}));
		}

		#endregion

		#region Active

		void DrawActive()
		{
			FaceCueInspector.Title("Active", null, () =>
				FaceCueInspector.HeadlessBox(() =>
				{
					FaceCueInspector.Field(_active, "Active", FaceCueInspectorTier.Basic);
				}));
		}

		#endregion

		#region Internal Status

		void DrawInternalStatus()
		{
			bool expanded = GetFold("InternalStatus", false);
			FaceCueInspector.Section("Internal Status", ref expanded, () =>
			{
				var src = target as SimpleLookTargetSource;
				if (src == null) return;

				FaceCueInspector.ReadOnlyTextRow("Current Target",
					src.CurrentTarget != null ? src.CurrentTarget.name : "—",
					FaceCueInspectorTier.Expert);

				// what FaceCue actually sees. a stood-down source keeps its configured target
				// privately and reports nothing, so this reads No while the field above reads —
				FaceCueInspector.ReadOnlyTextRow("Reports Target",
					src.CurrentTarget != null ? "Yes" : "No", FaceCueInspectorTier.Expert);
			}, gateOn: FaceCueInspectorTier.Expert);
			SetFold("InternalStatus", expanded);
		}

		public override bool RequiresConstantRepaint()
		{
			if (!Application.isPlaying) return false;
			var src = target as SimpleLookTargetSource;
			return src != null && src.CurrentTarget != null
				&& FaceCueInspector.IsComponentExpanded(src) && GetFold("InternalStatus", false);
		}

		#endregion

		#region Fold state

		bool GetFold(string sectionKey, bool defaultValue)
			=> FaceCueInspector.GetFold(FaceCueInspector.FoldKey(FoldKeyPrefix, target, ".", sectionKey), defaultValue);

		void SetFold(string sectionKey, bool expanded)
			=> FaceCueInspector.SetFold(FaceCueInspector.FoldKey(FoldKeyPrefix, target, ".", sectionKey), expanded);

		#endregion
	}
}
#endif
