// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
// Themed CustomEditor for SimpleDialogueStateSetter. Shows the effective runtime
// routing on the brain and keeps each member's set/release controls next to its
// value, making the persistent override API explicit.

#if UNITY_EDITOR
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.Dialogue.Editor
{
	/// <summary>
	/// Custom editor for <see cref="SimpleDialogueStateSetter"/>. Provides a live view
	/// of the brain's source/override routing and controls for the complete per-member
	/// manual dialogue API.
	/// </summary>
	[CustomEditor(typeof(SimpleDialogueStateSetter))]
	[CanEditMultipleObjects]
	public class SimpleDialogueStateSetterEditor : UnityEditor.Editor
	{
		private const float ButtonHeight = 20f;
		private const float ButtonGap = 4f;
		private const float ButtonRowRightPad = 2f;

		// the themed checkbox plus a little breathing room, so the buttons clear it without
		// sitting flush against it
		private const float CheckboxAllowance = 22f;

		private SerializedProperty _brain;
		private SerializedProperty _ownershipMode;
		private SerializedProperty _listening;
		private SerializedProperty _waiting;

		private void OnEnable()
		{
			_brain         = serializedObject.FindProperty("_brain");
			_ownershipMode = serializedObject.FindProperty("_ownershipMode");
			_listening     = serializedObject.FindProperty("_listeningToSpeaker");
			_waiting       = serializedObject.FindProperty("_waitingForPlayerResponse");
		}

		public override void OnInspectorGUI()
		{
			serializedObject.Update();
			FaceCueInspector.BeginThemedInspector(target, cull: false);
			try
			{
				FaceCueInspector.WindowHeader("Simple Dialogue State Setter",
					"Example of temporarily overriding the listening and waiting states from code");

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
					// rather than election
					IDialogueStateSource source = brain.DialogueStateSource;

					FaceCueInspector.ReadOnlyTextRow(
						"Source", FormatSource(source), FaceCueInspectorTier.Basic);
					FaceCueInspector.ReadOnlyTextRow(
						"Source State", source == null ? "Not Assigned" : "Assigned",
						FaceCueInspectorTier.Basic);

					// each member reports its own route: the two lanes are independent, so
					// one can be overridden while the other still reads the source
					FaceCueInspector.ReadOnlyTextRow(
						"Listening To Speaker",
						FormatMemberStatus(
							brain.IsListeningToSpeaker,
							brain.ListeningToSpeakerOverrideOwnerKind,
							brain.ListeningToSpeakerOverrideOwner,
							target as SimpleDialogueStateSetter,
							source),
						FaceCueInspectorTier.Basic);
					FaceCueInspector.ReadOnlyTextRow(
						"Waiting For Player Response",
						FormatMemberStatus(
							brain.IsWaitingForPlayerResponse,
							brain.WaitingForPlayerResponseOverrideOwnerKind,
							brain.WaitingForPlayerResponseOverrideOwner,
							target as SimpleDialogueStateSetter,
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

					DrawMemberRow(
						_listening, "Listening To Speaker",
						"Apply the listening toggle until it is released or replaced. " +
						"Off is still an override, not a release.",
						() => InvokeOnTargets(setter => setter.SetListening()),
						"Release this setter's listening value and resume the external source. " +
						"Leaves the waiting member untouched.",
						() => InvokeOnTargets(setter => setter.ReleaseListening()),
						CanSetAny(),
						HasAnyListeningClaim());

					DrawMemberRow(
						_waiting, "Waiting For Player Response",
						"Apply the waiting toggle until it is released or replaced. " +
						"Off is still an override, not a release.",
						() => InvokeOnTargets(setter => setter.SetWaiting()),
						"Release this setter's waiting value and resume the external source. " +
						"Leaves the listening member untouched.",
						() => InvokeOnTargets(setter => setter.ReleaseWaiting()),
						CanSetAny(),
						HasAnyWaitingClaim());

					using (new EditorGUI.DisabledScope(
						!Application.isPlaying || !HasAnySetterClaim()))
					{
						FaceCueInspector.Button(
							new GUIContent(
								"Release All",
								"Release this setter's values on both members."),
							() => InvokeOnTargets(setter => setter.ReleaseAll()));
					}
				}));
		}

		// A toggle is a label plus a checkbox, so the rest of its row is dead space. Both
		// buttons live there, starting where the checkbox ends rather than at the field's
		// full width, so the row reads as one control group instead of a field with
		// something floating far off to the right.
		private void DrawMemberRow(
			SerializedProperty prop,
			string label,
			string setTooltip,
			System.Action onSet,
			string releaseTooltip,
			System.Action onRelease,
			bool setEnabled,
			bool releaseEnabled)
		{
			float rowHeight = FaceCueInspector.FieldHeight(prop, FaceCueInspectorTier.Basic);
			Rect row = EditorGUILayout.GetControlRect(false, rowHeight);

			// where the drawn toggle actually stops: the tier stripe, then the label, then
			// the checkbox itself
			float toggleEnd = row.x
				+ FaceCueInspector.TierBarWidth
				+ FaceCueInspector.TierBarGap
				+ EditorGUIUtility.labelWidth
				+ CheckboxAllowance;

			float buttonsStart = Mathf.Min(toggleEnd + ButtonGap, row.xMax);
			float buttonsWidth = Mathf.Max(0f, row.xMax - buttonsStart - ButtonRowRightPad);
			float each = Mathf.Max(0f, (buttonsWidth - ButtonGap) * 0.5f);
			float buttonY = row.y + Mathf.Max(0f, (row.height - ButtonHeight) * 0.5f);

			FaceCueInspector.Field(row, prop, label, FaceCueInspectorTier.Basic);

			using (new EditorGUI.DisabledScope(!Application.isPlaying || !setEnabled))
			{
				FaceCueInspector.Button(
					new Rect(buttonsStart, buttonY, each, ButtonHeight),
					new GUIContent("Set", setTooltip), onSet);
			}

			using (new EditorGUI.DisabledScope(!Application.isPlaying || !releaseEnabled))
			{
				FaceCueInspector.Button(
					new Rect(buttonsStart + each + ButtonGap, buttonY, each, ButtonHeight),
					new GUIContent("Release", releaseTooltip), onRelease);
			}
		}

		private void InvokeOnTargets(System.Action<SimpleDialogueStateSetter> action)
		{
			serializedObject.ApplyModifiedProperties();

			foreach (Object inspectedTarget in targets)
			{
				if (inspectedTarget is SimpleDialogueStateSetter setter)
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
				if (inspectedTarget is not SimpleDialogueStateSetter setter) continue;
				if (!setter.isActiveAndEnabled) continue;
				if (setter.Brain != null)
					return true;
			}

			return false;
		}

		private bool HasAnyListeningClaim()
		{
			return HasAnyClaim(setter => setter.HasListeningClaim);
		}

		private bool HasAnyWaitingClaim()
		{
			return HasAnyClaim(setter => setter.HasWaitingClaim);
		}

		private bool HasAnySetterClaim()
		{
			return HasAnyClaim(setter => setter.HasAnyClaim);
		}

		private bool HasAnyClaim(System.Func<SimpleDialogueStateSetter, bool> predicate)
		{
			if (!Application.isPlaying) return false;

			foreach (Object inspectedTarget in targets)
			{
				if (inspectedTarget is not SimpleDialogueStateSetter setter) continue;
				if (predicate(setter))
					return true;
			}

			return false;
		}

		private static string FormatSource(IDialogueStateSource source)
		{
			if (source == null) return "None";

			if (source is Component component)
				return component.GetType().Name + " (" + component.gameObject.name + ")";

			if (source is Object unityObject)
				return unityObject.GetType().Name + " (" + unityObject.name + ")";

			return source.GetType().Name;
		}

		private static string FormatMemberStatus(
			bool value,
			InputOverrideOwnerKind ownerKind,
			object owner,
			SimpleDialogueStateSetter setter,
			IDialogueStateSource source)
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
				route = "Off, No Source";
			else
				route = "External Source";

			return (value ? "Yes" : "No") + " (" + route + ")";
		}

		public override bool RequiresConstantRepaint()
		{
			return Application.isPlaying
				&& target is SimpleDialogueStateSetter setter
				&& FaceCueInspector.IsComponentExpanded(setter);
		}
	}
}
#endif
