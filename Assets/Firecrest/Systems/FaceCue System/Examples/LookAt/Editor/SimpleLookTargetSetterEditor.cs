// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
// Themed CustomEditor for SimpleLookTargetSetter. Shows the effective runtime
// routing on the brain and keeps the target's set/release controls next to it,
// making the persistent override API explicit.

#if UNITY_EDITOR
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.LookAt.Editor
{
	/// <summary>
	/// Custom editor for <see cref="SimpleLookTargetSetter"/>. Provides a live view of the
	/// brain's source/override routing and controls for the manual look-target API,
	/// including a target that can be created and destroyed to exercise the destroyed-target
	/// path.
	/// </summary>
	[CustomEditor(typeof(SimpleLookTargetSetter))]
	[CanEditMultipleObjects]
	public class SimpleLookTargetSetterEditor : UnityEditor.Editor
	{
		private const float ButtonHeight = 20f;
		private const float ButtonGap = 4f;
		private const float ButtonRowRightPad = 2f;

		private SerializedProperty _brain;
		private SerializedProperty _ownershipMode;
		private SerializedProperty _target;
		private SerializedProperty _createdTargetOffset;

		private void OnEnable()
		{
			_brain               = serializedObject.FindProperty("_brain");
			_ownershipMode       = serializedObject.FindProperty("_ownershipMode");
			_target              = serializedObject.FindProperty("_target");
			_createdTargetOffset = serializedObject.FindProperty("_createdTargetOffset");
		}

		public override void OnInspectorGUI()
		{
			serializedObject.Update();
			FaceCueInspector.BeginThemedInspector(target, cull: false);
			try
			{
				FaceCueInspector.WindowHeader("Simple Look Target Setter",
					"Example of temporarily giving a character something to look at from code");

				FaceCueInspector.BodyOrPlaceholder(() =>
				{
					DrawReferences();
					DrawBrainStatus();
					DrawCreateTarget();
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

					ILookTargetSource source = brain.LookTargetSource;

					FaceCueInspector.ReadOnlyTextRow(
						"Source", FormatSource(source), FaceCueInspectorTier.Basic);
					FaceCueInspector.ReadOnlyTextRow(
						"Source State", source == null ? "Not Assigned" : "Assigned",
						FaceCueInspectorTier.Basic);
					FaceCueInspector.ReadOnlyTextRow(
						"Look Target",
						FormatTargetStatus(
							brain.CurrentLookTarget,
							brain.LookTargetOverrideOwnerKind,
							brain.LookTargetOverrideOwner,
							target as SimpleLookTargetSetter,
							source),
						FaceCueInspectorTier.Basic);

					// the brain's authority on whether the character is really tracking.
					// reads No while a target is held but the character is not permitted to
					// aim at it, which is the pair worth seeing side by side
					FaceCueInspector.ReadOnlyTextRow(
						"Actively Tracking",
						brain.IsActivelyTracking ? "Yes" : "No",
						FaceCueInspectorTier.Basic);
				}));
		}

		// Its own group above Controls: making something to look at is scene setup, not part
		// of the override API the section below is demonstrating.
		private void DrawCreateTarget()
		{
			FaceCueInspector.Title("Create Target", null, () =>
				FaceCueInspector.HeadlessBox(() =>
				{
					FaceCueInspector.Field(
						_createdTargetOffset, "Offset", FaceCueInspectorTier.Basic);

					DrawButtonRow(
						"Create Target",
						"Make a target in front of this object and assign it below, so there " +
						"is something to hand over without setting up a scene.",
						() => InvokeOnTargets(setter => setter.CreateTarget()),
						CanCreateAny(),
						"Destroy Target",
						"Destroy the created target WITHOUT releasing it first. The character " +
						"reports no target immediately and clears the override itself on its " +
						"next update. Watch Look Target in Brain Status.",
						() => InvokeOnTargets(setter => setter.DestroyTarget()),
						CanDestroyAny());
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

					FaceCueInspector.Field(_target, "Target", FaceCueInspectorTier.Basic);

					DrawButtonRow(
						"Set",
						"Hand the assigned target to the character until it is released or " +
						"replaced. Setting with nothing assigned releases instead.",
						() => InvokeOnTargets(setter => setter.SetTarget()),
						CanSetAny(),
						"Release",
						"Release this setter's target and resume the external source.",
						() => InvokeOnTargets(setter => setter.ReleaseTarget()),
						HasAnySetterClaim());
				}));
		}

		private static void DrawButtonRow(
			string leftLabel,
			string leftTooltip,
			System.Action onLeft,
			bool leftEnabled,
			string rightLabel,
			string rightTooltip,
			System.Action onRight,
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

		private void InvokeOnTargets(System.Action<SimpleLookTargetSetter> action)
		{
			serializedObject.ApplyModifiedProperties();

			foreach (Object inspectedTarget in targets)
			{
				if (inspectedTarget is SimpleLookTargetSetter setter)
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
				if (inspectedTarget is not SimpleLookTargetSetter setter) continue;
				if (!setter.isActiveAndEnabled) continue;
				if (setter.Brain != null)
					return true;
			}

			return false;
		}

		private bool CanCreateAny()
		{
			return AnyTarget(setter => !setter.CanDestroyTarget);
		}

		private bool CanDestroyAny()
		{
			return AnyTarget(setter => setter.CanDestroyTarget);
		}

		private bool HasAnySetterClaim()
		{
			return Application.isPlaying && AnyTarget(setter => setter.HasClaim);
		}

		private bool AnyTarget(System.Func<SimpleLookTargetSetter, bool> predicate)
		{
			foreach (Object inspectedTarget in targets)
			{
				if (inspectedTarget is not SimpleLookTargetSetter setter) continue;
				if (predicate(setter))
					return true;
			}

			return false;
		}

		private static string FormatSource(ILookTargetSource source)
		{
			if (source == null) return "None";

			if (source is Component component)
				return component.GetType().Name + " (" + component.gameObject.name + ")";

			if (source is Object unityObject)
				return unityObject.GetType().Name + " (" + unityObject.name + ")";

			return source.GetType().Name;
		}

		private static string FormatTargetStatus(
			Transform effective,
			InputOverrideOwnerKind ownerKind,
			object owner,
			SimpleLookTargetSetter setter,
			ILookTargetSource source)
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

				// an override that resolves to nothing is the destroyed-target window: the
				// character is still holding it and has not run its cleanup yet
				if (effective == null)
					route += ", Target Destroyed";
			}
			else if (source == null)
				route = "No Source";
			else
				route = "External Source";

			return (effective != null ? effective.name : "None") + " (" + route + ")";
		}

		public override bool RequiresConstantRepaint()
		{
			return Application.isPlaying
				&& target is SimpleLookTargetSetter setter
				&& FaceCueInspector.IsComponentExpanded(setter);
		}
	}
}
#endif
