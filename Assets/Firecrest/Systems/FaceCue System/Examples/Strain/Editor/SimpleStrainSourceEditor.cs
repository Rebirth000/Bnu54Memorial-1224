// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
// Themed CustomEditor for the example SimpleStrainSource. Mirrors the shape of
// SimpleLookTargetSourceEditor: WindowHeader, the two strain dials, the active
// toggle, and a foldable Internal Status that reads live provider state.

#if UNITY_EDITOR
using System.Globalization;
using Firecrest.Systems.FaceCue.Integrations.Strain;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{
	/// <summary>
	/// CustomEditor for <see cref="SimpleStrainSource"/>. Renders the example
	/// IStrainSource implementation with a window header, the respiratory and ocular
	/// dials, the active toggle, and a foldable Internal Status section.
	/// </summary>
	[CustomEditor(typeof(SimpleStrainSource))]
	[CanEditMultipleObjects]
	public class SimpleStrainSourceEditor : UnityEditor.Editor
	{
		const string FoldKeyPrefix = "FaceCueEditor.SimpleStrainSource.";

		SerializedProperty _respiratory;
		SerializedProperty _ocular;
		SerializedProperty _active;

		void OnEnable()
		{
			_respiratory = serializedObject.FindProperty("_respiratory");
			_ocular      = serializedObject.FindProperty("_ocular");
			_active      = serializedObject.FindProperty("_active");
		}

		public override void OnInspectorGUI()
		{
			serializedObject.Update();
			FaceCueInspector.BeginThemedInspector(target, cull: false);
			try
			{
				FaceCueInspector.WindowHeader("Simple Strain Source",
					"Example source for FaceCue breathing and eye strain");

				FaceCueInspector.BodyOrPlaceholder(() =>
				{
					FaceCueInspector.InfoBox(
						"Drive these dials from your stamina or vitals system, then assign this component as the " +
						"character's Strain Source on the FaceCue Brain.",
						MessageType.Info);
					if (!serializedObject.isEditingMultipleObjects) FaceCueInspector.NeedsAttentionSection(target);

					DrawStrain();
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

		#region Strain

		void DrawStrain()
		{
			FaceCueInspector.Title("Strain", null, () =>
				FaceCueInspector.HeadlessBox(() =>
				{
					FaceCueInspector.Field(_respiratory, "Breathing", FaceCueInspectorTier.Basic);
					FaceCueInspector.Field(_ocular,      "Eye Strain", FaceCueInspectorTier.Basic);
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
				var src = target as SimpleStrainSource;
				if (src == null) return;

				// the two values ARE the activity report: a stood-down source reads 0 on both,
				// so a separate "active" row could only restate what these already show
				FaceCueInspector.ReadOnlyTextRow("Breathing",
					src.RespiratoryStrain.ToString("F2", CultureInfo.InvariantCulture), FaceCueInspectorTier.Expert);
				FaceCueInspector.ReadOnlyTextRow("Eye Strain",
					src.OcularStrain.ToString("F2", CultureInfo.InvariantCulture), FaceCueInspectorTier.Expert);
			}, gateOn: FaceCueInspectorTier.Expert);
			SetFold("InternalStatus", expanded);
		}

		public override bool RequiresConstantRepaint()
		{
			if (!Application.isPlaying) return false;
			var src = target as SimpleStrainSource;
			return src != null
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
