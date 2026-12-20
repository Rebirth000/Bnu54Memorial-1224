// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
// Themed CustomEditor for the example SimpleDialogueStateSource. Mirrors the
// shape of SimpleLookTargetSourceEditor: WindowHeader, a Presets row, the line's
// facts in titled boxes, and a foldable Internal Status that reads what the
// character made of them.

#if UNITY_EDITOR
using Firecrest.Systems.FaceCue.Integrations.Dialogue;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{
	/// <summary>
	/// CustomEditor for <see cref="SimpleDialogueStateSource"/>. Renders the example
	/// IDialogueStateSource implementation with a window header, preset buttons, the line's
	/// facts, and a foldable Internal Status section showing what the character concludes.
	/// </summary>
	[CustomEditor(typeof(SimpleDialogueStateSource))]
	[CanEditMultipleObjects]
	public class SimpleDialogueStateSourceEditor : UnityEditor.Editor
	{
		const string FoldKeyPrefix = "FaceCueEditor.SimpleDialogueStateSource.";

		SerializedProperty _inConversation;
		SerializedProperty _conversationName;
		SerializedProperty _lineKind;
		SerializedProperty _participating;
		SerializedProperty _participants;
		SerializedProperty _speaking;
		SerializedProperty _addressed;
		SerializedProperty _expectedToAnswer;
		SerializedProperty _lineSpeakers;
		SerializedProperty _addressees;
		SerializedProperty _menuOpen;
		SerializedProperty _menuFollows;
		SerializedProperty _menuChooser;
		SerializedProperty _nextLines;

		void OnEnable()
		{
			_inConversation   = serializedObject.FindProperty("_inConversation");
			_conversationName = serializedObject.FindProperty("_conversationName");
			_lineKind         = serializedObject.FindProperty("_lineKind");
			_participating    = serializedObject.FindProperty("_participating");
			_participants     = serializedObject.FindProperty("_participants");
			_speaking         = serializedObject.FindProperty("_speaking");
			_addressed        = serializedObject.FindProperty("_addressed");
			_expectedToAnswer = serializedObject.FindProperty("_expectedToAnswer");
			_lineSpeakers     = serializedObject.FindProperty("_lineSpeakers");
			_addressees       = serializedObject.FindProperty("_addressees");
			_menuOpen         = serializedObject.FindProperty("_menuOpen");
			_menuFollows      = serializedObject.FindProperty("_menuFollows");
			_menuChooser      = serializedObject.FindProperty("_menuChooser");
			_nextLines        = serializedObject.FindProperty("_nextLines");
		}

		public override void OnInspectorGUI()
		{
			serializedObject.Update();
			FaceCueInspector.BeginThemedInspector(target, cull: false);
			try
			{
				FaceCueInspector.WindowHeader("Simple Dialogue State Source",
					"Example dialogue state source for a FaceCue character");

				FaceCueInspector.BodyOrPlaceholder(() =>
				{
					FaceCueInspector.InfoBox(
						"An example to copy from. Set what this character knows about the current line, by hand, " +
						"from a preset or from your dialogue system, then assign this component as the character's " +
						"Dialogue State Source on the FaceCue Brain.",
						MessageType.Info);
					if (!serializedObject.isEditingMultipleObjects) FaceCueInspector.NeedsAttentionSection(target);

					DrawPresets();
					DrawConversation();
					DrawLine();
					DrawMenu();
					DrawInternalStatus();
				});
			}
			finally
			{
				FaceCueInspector.EndThemedInspector();
			}
			serializedObject.ApplyModifiedProperties();
		}

		#region Presets

		void DrawPresets()
		{
			FaceCueInspector.Title("Presets", "Rough states to start from, the characters already named are kept", () =>
				FaceCueInspector.HeadlessBox(() =>
				{
					PresetButton("Not in a Conversation", SimpleDialoguePreset.NotInConversation);
					PresetButton("Listening To the Speakers", SimpleDialoguePreset.ListeningTo);
					PresetButton("Speaking To the Addressees", SimpleDialoguePreset.SpeakingTo);
					PresetButton("Side Participant", SimpleDialoguePreset.SideParticipant);
					PresetButton("Waiting for the Player", SimpleDialoguePreset.WaitingForThePlayer);
				}));
		}

		void PresetButton(string label, SimpleDialoguePreset preset)
		{
			FaceCueInspector.Button(label, () =>
			{
				serializedObject.ApplyModifiedProperties();
				foreach (Object t in targets)
				{
					var source = t as SimpleDialogueStateSource;
					if (source == null) continue;
					Undo.RecordObject(source, "Apply Dialogue Preset");
					source.ApplyPreset(preset);
					EditorUtility.SetDirty(source);
				}
				serializedObject.Update();
			});
		}

		#endregion

		#region Facts

		void DrawConversation()
		{
			FaceCueInspector.Title("Conversation", null, () =>
				FaceCueInspector.HeadlessBox(() =>
				{
					FaceCueInspector.Field(_inConversation,   "In Conversation",   FaceCueInspectorTier.Basic);
					FaceCueInspector.Field(_conversationName, "Conversation Name", FaceCueInspectorTier.Basic);
					FaceCueInspector.Field(_participating,    "Participating",     FaceCueInspectorTier.Basic);
					FaceCueInspector.Field(_participants,     "Participants",      FaceCueInspectorTier.Basic);
				}));
		}

		void DrawLine()
		{
			FaceCueInspector.Title("Current Line", null, () =>
				FaceCueInspector.HeadlessBox(() =>
				{
					FaceCueInspector.Field(_lineKind,         "Line Kind",          FaceCueInspectorTier.Basic);
					FaceCueInspector.Field(_speaking,         "Speaking",           FaceCueInspectorTier.Basic);
					FaceCueInspector.Field(_addressed,        "Addressed",          FaceCueInspectorTier.Basic);
					FaceCueInspector.Field(_expectedToAnswer, "Expected to Answer", FaceCueInspectorTier.Basic);
					FaceCueInspector.Field(_lineSpeakers,     "Speakers",           FaceCueInspectorTier.Basic);
					FaceCueInspector.Field(_addressees,       "Addressees",         FaceCueInspectorTier.Basic);
					FaceCueInspector.Field(_nextLines,        "Next Lines",         FaceCueInspectorTier.Basic);
				}));
		}

		void DrawMenu()
		{
			FaceCueInspector.Title("Response Menu", null, () =>
				FaceCueInspector.HeadlessBox(() =>
				{
					FaceCueInspector.Field(_menuOpen,    "Menu Open",    FaceCueInspectorTier.Basic);
					FaceCueInspector.Field(_menuFollows, "Menu Follows", FaceCueInspectorTier.Basic);
					FaceCueInspector.Field(_menuChooser, "Chooser",      FaceCueInspectorTier.Basic);
				}));
		}

		#endregion

		#region Internal Status

		void DrawInternalStatus()
		{
			bool expanded = GetFold("InternalStatus", false);
			FaceCueInspector.Section("Internal Status", ref expanded, () =>
			{
				var src = target as SimpleDialogueStateSource;
				if (src == null) return;

				FaceCueBrain brain = src.GetComponentInParent<FaceCueBrain>();
				bool listening = brain != null && Application.isPlaying && brain.IsListeningToSpeaker;
				bool waiting = brain != null && Application.isPlaying && brain.IsWaitingForPlayerResponse;

				FaceCueInspector.ReadOnlyTextRow("Reports",
					src.State == DialogueSourceState.Active ? "A conversation" : "Nothing", FaceCueInspectorTier.Expert);
				FaceCueInspector.ReadOnlyTextRow("Character Listening",
					listening ? "Yes" : "No", FaceCueInspectorTier.Expert);
				FaceCueInspector.ReadOnlyTextRow("Character Waiting",
					waiting ? "Yes" : "No", FaceCueInspectorTier.Expert);
			}, gateOn: FaceCueInspectorTier.Expert);
			SetFold("InternalStatus", expanded);
		}

		public override bool RequiresConstantRepaint()
		{
			if (!Application.isPlaying) return false;
			var src = target as SimpleDialogueStateSource;
			return src != null && src.State == DialogueSourceState.Active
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
