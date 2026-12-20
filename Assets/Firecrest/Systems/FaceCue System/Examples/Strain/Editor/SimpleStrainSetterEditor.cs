// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
// Themed CustomEditor for SimpleStrainSetter. Shows the effective runtime
// routing on the brain and keeps each axis's set/release controls next to its
// value, making the persistent override API explicit.

#if UNITY_EDITOR
using System.Globalization;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.Strain.Editor
{
	/// <summary>
	/// Custom editor for <see cref="SimpleStrainSetter"/>. Provides a live view
	/// of the brain's source/override routing and controls for the complete
	/// per-axis manual strain API.
	/// </summary>
	[CustomEditor(typeof(SimpleStrainSetter))]
	[CanEditMultipleObjects]
	public class SimpleStrainSetterEditor : UnityEditor.Editor
	{
		private const float ButtonHeight = 20f;
		private const float ButtonGap = 4f;
		private const float ButtonRowRightPad = 2f;

		private SerializedProperty _brain;
		private SerializedProperty _ownershipMode;
		private SerializedProperty _respiratory;
		private SerializedProperty _ocular;

		private void OnEnable()
		{
			_brain       = serializedObject.FindProperty("_brain");
			_ownershipMode = serializedObject.FindProperty("_ownershipMode");
			_respiratory = serializedObject.FindProperty("_respiratory");
			_ocular      = serializedObject.FindProperty("_ocular");
		}

		public override void OnInspectorGUI()
		{
			serializedObject.Update();
			FaceCueInspector.BeginThemedInspector(target, cull: false);
			try
			{
				FaceCueInspector.WindowHeader("Simple Strain Setter",
					"Example of temporarily overriding breathing and eye strain from code");

				FaceCueInspector.BodyOrPlaceholder(() =>
				{
					DrawReferences();
					DrawBrainStatus();
					DrawControls();
				});
			}
			finally
			{
				FaceCueInspector.EndThemedInspector();
			}

			serializedObject.ApplyModifiedProperties();
		}

		private void DrawReferences()
		{
			FaceCueInspector.Title("References", null, () =>
				FaceCueInspector.HeadlessBox(() =>
				{
					FaceCueInspector.Field(_brain, "Brain", FaceCueInspectorTier.Basic);
				}));
		}

		private void DrawBrainStatus()
		{
			FaceCueInspector.Title("Brain Status", null, () =>
				FaceCueInspector.HeadlessBox(() =>
				{
					if (!Application.isPlaying)
					{
						FaceCueInspector.ReadOnlyTextRow(
							"Runtime State", "Enter Play Mode", FaceCueInspectorTier.Basic);
						return;
					}

					if (targets.Length != 1)
					{
						FaceCueInspector.ReadOnlyTextRow(
							"Runtime State", "Select one setter", FaceCueInspectorTier.Basic);
						return;
					}

					FaceCueBrain brain = _brain.objectReferenceValue as FaceCueBrain;
					if (brain == null)
					{
						FaceCueInspector.ReadOnlyTextRow(
							"Runtime State", "No brain resolved", FaceCueInspectorTier.Basic);
						return;
					}

					// the property normalizes a destroyed source to null, so this is presence
					// rather than election. a source that has stood itself down still reads
					// assigned here and simply reports 0 on both axes below
					IStrainSource source = brain.StrainSource;

					FaceCueInspector.ReadOnlyTextRow(
						"Source", FormatSource(source), FaceCueInspectorTier.Basic);
					FaceCueInspector.ReadOnlyTextRow(
						"Source State", source == null ? "Not Assigned" : "Assigned",
						FaceCueInspectorTier.Basic);
					FaceCueInspector.ReadOnlyTextRow(
						"Respiratory",
						FormatAxisStatus(
							brain.RespiratoryStrain,
							brain.RespiratoryStrainOverrideOwnerKind,
							brain.RespiratoryStrainOverrideOwner,
							target as SimpleStrainSetter,
							source),
						FaceCueInspectorTier.Basic);
					FaceCueInspector.ReadOnlyTextRow(
						"Ocular",
						FormatAxisStatus(
							brain.OcularStrain,
							brain.OcularStrainOverrideOwnerKind,
							brain.OcularStrainOverrideOwner,
							target as SimpleStrainSetter,
							source),
						FaceCueInspectorTier.Basic);
				}));
		}

		private void DrawControls()
		{
			FaceCueInspector.Title("Controls", null, () =>
				FaceCueInspector.HeadlessBox(() =>
				{
					using (new EditorGUI.DisabledScope(
						Application.isPlaying && HasAnySetterClaim()))
					{
						FaceCueInspector.Field(
							_ownershipMode, "Ownership", FaceCueInspectorTier.Basic);
					}

					FaceCueInspector.Field(
						_respiratory, "Respiratory", FaceCueInspectorTier.Basic);
					DrawAxisButtons(
						"Set",
						"Apply the respiratory slider until it is released or replaced.",
						() => InvokeOnTargets(setter => setter.SetRespiratory()),
						"Release",
						"Release this setter's respiratory value and resume the external source.",
						() => InvokeOnTargets(setter => setter.ReleaseRespiratory()),
						CanSetAny(),
						HasAnyRespiratoryClaim());

					FaceCueInspector.Field(
						_ocular, "Ocular", FaceCueInspectorTier.Basic);
					DrawAxisButtons(
						"Set",
						"Apply the ocular slider until it is released or replaced.",
						() => InvokeOnTargets(setter => setter.SetOcular()),
						"Release",
						"Release this setter's ocular value and resume the external source.",
						() => InvokeOnTargets(setter => setter.ReleaseOcular()),
						CanSetAny(),
						HasAnyOcularClaim());

					using (new EditorGUI.DisabledScope(
						!Application.isPlaying || !HasAnySetterClaim()))
					{
						FaceCueInspector.Button(
							new GUIContent(
								"Release All",
								"Release this setter's values on both axes."),
							() => InvokeOnTargets(setter => setter.ReleaseAll()));
					}
				}));
		}

		private static void DrawAxisButtons(
			string leftLabel,
			string leftTooltip,
			System.Action onLeft,
			string rightLabel,
			string rightTooltip,
			System.Action onRight,
			bool leftEnabled,
			bool rightEnabled)
		{
			using (new EditorGUILayout.HorizontalScope())
			{
				GUILayout.Space(EditorGUIUtility.labelWidth);

				using (new EditorGUI.DisabledScope(!Application.isPlaying || !leftEnabled))
				{
					FaceCueInspector.Button(
						new GUIContent(leftLabel, leftTooltip),
						onLeft,
						width: 0f,
						height: ButtonHeight,
						verticalGutter: 0f);
				}

				GUILayout.Space(ButtonGap);

				using (new EditorGUI.DisabledScope(!Application.isPlaying || !rightEnabled))
				{
					FaceCueInspector.Button(
						new GUIContent(rightLabel, rightTooltip),
						onRight,
						width: 0f,
						height: ButtonHeight,
						verticalGutter: 0f);
				}

				GUILayout.Space(ButtonRowRightPad);
			}
		}

		private void InvokeOnTargets(System.Action<SimpleStrainSetter> action)
		{
			serializedObject.ApplyModifiedProperties();

			foreach (Object inspectedTarget in targets)
			{
				if (inspectedTarget is SimpleStrainSetter setter)
					action(setter);
			}

			serializedObject.Update();
			Repaint();
		}

		private bool CanSetAny()
		{
			if (!Application.isPlaying) return false;

			foreach (Object inspectedTarget in targets)
			{
				if (inspectedTarget is not SimpleStrainSetter setter) continue;
				if (!setter.isActiveAndEnabled) continue;
				if (setter.Brain != null)
					return true;
			}

			return false;
		}

		private bool HasAnyRespiratoryClaim()
		{
			return HasAnyClaim(setter => setter.HasRespiratoryClaim);
		}

		private bool HasAnyOcularClaim()
		{
			return HasAnyClaim(setter => setter.HasOcularClaim);
		}

		private bool HasAnySetterClaim()
		{
			return HasAnyClaim(setter => setter.HasAnyClaim);
		}

		private bool HasAnyClaim(System.Func<SimpleStrainSetter, bool> predicate)
		{
			if (!Application.isPlaying) return false;

			foreach (Object inspectedTarget in targets)
			{
				if (inspectedTarget is not SimpleStrainSetter setter) continue;
				if (predicate(setter))
					return true;
			}

			return false;
		}

		private static string FormatSource(IStrainSource source)
		{
			if (source == null) return "None";

			if (source is Component component)
				return component.GetType().Name + " (" + component.gameObject.name + ")";

			if (source is Object unityObject)
				return unityObject.GetType().Name + " (" + unityObject.name + ")";

			return source.GetType().Name;
		}

		private static string FormatAxisStatus(
			float value,
			InputOverrideOwnerKind ownerKind,
			object owner,
			SimpleStrainSetter setter,
			IStrainSource source)
		{
			string route;
			if (ownerKind != InputOverrideOwnerKind.None)
			{
				if (ownerKind == InputOverrideOwnerKind.Anonymous)
					route = "Anonymous Override";
				else
					route = setter != null && ReferenceEquals(owner, setter)
						? "This Setter"
						: "Another Owner";

				if (source != null)
					route += ", Source Masked";
			}
			else if (source == null)
				route = "Rest, No Source";
			else
				route = "External Source";

			return value.ToString("F2", CultureInfo.InvariantCulture) + " (" + route + ")";
		}

		public override bool RequiresConstantRepaint()
		{
			return Application.isPlaying
				&& target is SimpleStrainSetter setter
				&& FaceCueInspector.IsComponentExpanded(setter);
		}
	}
}
#endif
