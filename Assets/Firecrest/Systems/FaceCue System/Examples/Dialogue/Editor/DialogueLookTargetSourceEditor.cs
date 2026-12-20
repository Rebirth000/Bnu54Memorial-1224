// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
// Themed CustomEditor for the example DialogueLookTargetSource: a window header,
// a live line saying whom the character looks at and why while the game runs,
// then the settings in titled boxes.

#if UNITY_EDITOR
using Firecrest.Systems.FaceCue.Integrations.Dialogue;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{
	/// <summary>
	/// CustomEditor for <see cref="DialogueLookTargetSource"/>. Renders the example look target source with a window
	/// header, a live readout of whom the character looks at and why, and its settings.
	/// </summary>
	[CustomEditor(typeof(DialogueLookTargetSource))]
	[CanEditMultipleObjects]
	public class DialogueLookTargetSourceEditor : UnityEditor.Editor
	{
		SerializedProperty _brain;
		SerializedProperty _lookAtSpeakers;
		SerializedProperty _lookAtListeners;
		SerializedProperty _lookAtChooser;
		SerializedProperty _lookAtPlayerNearby;
		SerializedProperty _playerStandIn;
		SerializedProperty _range;
		SerializedProperty _sideLimit;
		SerializedProperty _upDownLimit;
		SerializedProperty _playerPreference;
		SerializedProperty _stickiness;
		SerializedProperty _shortestLookTime;
		SerializedProperty _longestLookTime;
		SerializedProperty _useEyeHeight;
		SerializedProperty _eyeHeight;

		void OnEnable()
		{
			_brain              = serializedObject.FindProperty("brain");
			_lookAtSpeakers     = serializedObject.FindProperty("lookAtSpeakers");
			_lookAtListeners    = serializedObject.FindProperty("lookAtListeners");
			_lookAtChooser      = serializedObject.FindProperty("lookAtChooser");
			_lookAtPlayerNearby = serializedObject.FindProperty("lookAtPlayerNearby");
			_playerStandIn      = serializedObject.FindProperty("playerStandIn");
			_range              = serializedObject.FindProperty("range");
			_sideLimit          = serializedObject.FindProperty("sideLimit");
			_upDownLimit        = serializedObject.FindProperty("upDownLimit");
			_playerPreference   = serializedObject.FindProperty("playerPreference");
			_stickiness         = serializedObject.FindProperty("stickiness");
			_shortestLookTime   = serializedObject.FindProperty("shortestLookTime");
			_longestLookTime    = serializedObject.FindProperty("longestLookTime");
			_useEyeHeight       = serializedObject.FindProperty("useEyeHeight");
			_eyeHeight          = serializedObject.FindProperty("eyeHeight");
		}

		public override void OnInspectorGUI()
		{
			serializedObject.Update();
			FaceCueInspector.BeginThemedInspector(target, cull: false);
			try
			{
				FaceCueInspector.WindowHeader("Dialogue Look Target Source",
					"Example look target source for a FaceCue character");

				FaceCueInspector.BodyOrPlaceholder(() =>
				{
					FaceCueInspector.InfoBox(
						"An example to copy from. It points the character's eyes along its conversation, read from the " +
						"dialogue facts on its FaceCue Brain, and lets the character's own resting gaze run when nothing " +
						"holds its attention. Assign this component as the character's Look Target Source on the FaceCue Brain.",
						MessageType.Info);
					if (!serializedObject.isEditingMultipleObjects) FaceCueInspector.NeedsAttentionSection(target);

					DrawLookingAt();
					DrawSteps();
					DrawReach();
					DrawListeners();
					DrawWithoutFaceCue();
					DrawReferences();
				});
			}
			finally
			{
				FaceCueInspector.EndThemedInspector();
			}
			serializedObject.ApplyModifiedProperties();
		}

		// shown while the game runs, for one component at a time
		void DrawLookingAt()
		{
			if (!Application.isPlaying || serializedObject.isEditingMultipleObjects) return;
			var source = target as DialogueLookTargetSource;
			if (source == null) return;

			FaceCueInspector.Title("Looking At", null, () =>
				FaceCueInspector.HeadlessBox(() =>
				{
					FaceCueInspector.ReadOnlyTextRow("Looking At", NameOf(source.LookingAt), FaceCueInspectorTier.Basic);
					FaceCueInspector.ReadOnlyTextRow("Reason", ReasonText(source.CurrentReason), FaceCueInspectorTier.Basic);
				}));
		}

		void DrawSteps()
		{
			FaceCueInspector.Title("What to Look At", null, () =>
				FaceCueInspector.HeadlessBox(() =>
				{
					FaceCueInspector.Field(_lookAtSpeakers,     "Look at Speakers",          FaceCueInspectorTier.Basic);
					FaceCueInspector.Field(_lookAtListeners,    "Look at Listeners",         FaceCueInspectorTier.Basic);
					FaceCueInspector.Field(_lookAtChooser,      "Look at the Chooser",       FaceCueInspectorTier.Basic);
					FaceCueInspector.Field(_lookAtPlayerNearby, "Look at the Player Nearby", FaceCueInspectorTier.Basic);
				}));
		}

		void DrawReach()
		{
			FaceCueInspector.Title("Who Catches Its Eye", null, () =>
				FaceCueInspector.HeadlessBox(() =>
				{
					FaceCueInspector.Field(_playerStandIn, "Player Stand-In",           FaceCueInspectorTier.Basic);
					FaceCueInspector.Field(_range,         "Range (m)",                 FaceCueInspectorTier.Basic);
					FaceCueInspector.Field(_sideLimit,     "Side Limit (°)",            FaceCueInspectorTier.Advanced);
					FaceCueInspector.Field(_upDownLimit,   "Up and Down Limit (°)",     FaceCueInspectorTier.Advanced);
				}));
		}

		void DrawListeners()
		{
			FaceCueInspector.Title("Choosing a Listener", null, () =>
				FaceCueInspector.HeadlessBox(() =>
				{
					FaceCueInspector.Field(_playerPreference, "Player Preference (%)",      FaceCueInspectorTier.Advanced);
					FaceCueInspector.Field(_stickiness,       "Stickiness (%)",             FaceCueInspectorTier.Advanced);
					FaceCueInspector.Field(_shortestLookTime, "Shortest Look Time (s)",     FaceCueInspectorTier.Advanced);
					FaceCueInspector.Field(_longestLookTime,  "Longest Look Time (s)",      FaceCueInspectorTier.Advanced);
				}), gateOn: FaceCueInspectorTier.Advanced);
		}

		void DrawWithoutFaceCue()
		{
			FaceCueInspector.Title("People Without FaceCue", null, () =>
				FaceCueInspector.HeadlessBox(() =>
				{
					FaceCueInspector.Field(_useEyeHeight, "Use Eye Height", FaceCueInspectorTier.Advanced);
					if (_useEyeHeight.boolValue || _useEyeHeight.hasMultipleDifferentValues)
						FaceCueInspector.Field(_eyeHeight, "Eye Height (m)", FaceCueInspectorTier.Advanced);
				}), gateOn: FaceCueInspectorTier.Advanced);
		}

		void DrawReferences()
		{
			FaceCueInspector.Title("References", null, () =>
				FaceCueInspector.HeadlessBox(() =>
					FaceCueInspector.Field(_brain, "Brain", FaceCueInspectorTier.Advanced)),
				gateOn: FaceCueInspectorTier.Advanced);
		}

		static string NameOf(DialogueCharacterRef who)
		{
			if (!string.IsNullOrEmpty(who.Name)) return who.Name;
			if (who.Character != null) return who.Character.name;
			if (who.Transform != null) return who.Transform.name;
			return "Nobody";
		}

		static string ReasonText(DialogueLookReason reason)
		{
			switch (reason)
			{
				case DialogueLookReason.Speaker:  return "Speaking the line";
				case DialogueLookReason.Listener: return "Spoken to";
				case DialogueLookReason.Chooser:  return "Picking from the menu";
				case DialogueLookReason.Player:   return "The player, nearby";
				default:                          return "Nothing holds its attention";
			}
		}

		public override bool RequiresConstantRepaint()
		{
			return Application.isPlaying && FaceCueInspector.IsComponentExpanded(target);
		}
	}
}
#endif
