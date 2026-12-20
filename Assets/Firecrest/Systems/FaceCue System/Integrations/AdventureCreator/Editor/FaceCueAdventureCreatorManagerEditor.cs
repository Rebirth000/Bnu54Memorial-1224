// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.

#if UNITY_EDITOR && FACECUE_ADVENTURE_CREATOR
using System.Collections.Generic;
using System.Text;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.AdventureCreator
{
	[CustomEditor(typeof(FaceCueAdventureCreatorIntegrationManager))]
	internal sealed class FaceCueAdventureCreatorManagerEditor : FaceCueDialogueToolManagerEditor
	{
		private const string ConversationsTooltip = "The conversations and barks followed right now, and who has spoken in each.";

		private static readonly string[] ConversationOptions = { "Conversation", "Barks" };

		private SerializedProperty _cutscenes;
		private SerializedProperty _backgroundInCutscenes;
		private SerializedProperty _gameplayLists;
		private SerializedProperty _lookAhead;
		private SerializedProperty _playerReference;
		private SerializedProperty _silentOnceVoiceEnds;
		private SerializedProperty _twoPerson;
		private SerializedProperty _toPlayer;
		private SerializedProperty _cleanShownText;
		private SerializedProperty _keepTags;
		private SerializedProperty _expressions;
		private SerializedProperty _expressionPreference;
		private SerializedProperty _lineTiming;
		private readonly List<DialogueCharacterRef> _speakers = new List<DialogueCharacterRef>();
		private readonly StringBuilder _text = new StringBuilder();

		protected override string Subtitle => "Follows every Adventure Creator line for the characters' bridges";

		protected override void OnEnable()
		{
			base.OnEnable();
			_cutscenes = serializedObject.FindProperty("_cutscenesAreConversations");
			_backgroundInCutscenes = serializedObject.FindProperty("_backgroundLinesJoinCutscenes");
			_gameplayLists = serializedObject.FindProperty("_gameplayListsAreConversations");
			_lookAhead = serializedObject.FindProperty("_lookAhead");
			_silentOnceVoiceEnds = serializedObject.FindProperty("_silentOnceVoiceEnds");
			_twoPerson = serializedObject.FindProperty("_twoPersonConversations");
			_toPlayer = serializedObject.FindProperty("_soleSpeakerTalksToPlayer");
			_playerReference = serializedObject.FindProperty("_playerReference");
			_cleanShownText = serializedObject.FindProperty("_cleanShownText");
			_keepTags = serializedObject.FindProperty("_keepTags");
			_expressions = serializedObject.FindProperty("_expressions");
			_expressionPreference = serializedObject.FindProperty("_expressionPreference");
			_lineTiming = serializedObject.FindProperty("_lineTiming");
		}

		protected override void DrawToolRows()
		{
			FaceCueInspector.Field(_playerReference, "Player Reference", FaceCueInspectorTier.Basic);
			BoolDropdown(_cutscenes, "Cutscenes", ConversationOptions, FaceCueInspectorTier.Basic);
			if (_cutscenes.hasMultipleDifferentValues || _cutscenes.boolValue)
				FaceCueInspector.Field(_backgroundInCutscenes, "Background Lines Join Them", FaceCueInspectorTier.Basic);
			BoolDropdown(_gameplayLists, "Gameplay Lists", ConversationOptions, FaceCueInspectorTier.Basic);
			LookAheadRow(_lookAhead, 1, FaceCueInspectorTier.Advanced);
			FaceCueInspector.Field(_silentOnceVoiceEnds, "Silent Once the Voice Ends", FaceCueInspectorTier.Advanced);
			FaceCueInspector.Field(_twoPerson, "Two-Person Conversations", FaceCueInspectorTier.Basic);
			if (_twoPerson.hasMultipleDifferentValues || _twoPerson.boolValue)
				FaceCueInspector.Field(_toPlayer, "One Speaker Talks to the Player", FaceCueInspectorTier.Basic);
			FaceCueInspector.Field(_cleanShownText, "Clean Shown Text", FaceCueInspectorTier.Basic);
			FaceCueInspector.Field(_keepTags, "Keep Tags", FaceCueInspectorTier.Advanced);
			FaceCueInspector.Field(_expressions, "Expressions", FaceCueInspectorTier.Basic);
			FaceCueInspector.Field(_expressionPreference, "In Baked Lines", FaceCueInspectorTier.Advanced);
			FaceCueInspector.Field(_lineTiming, "Expression Timing", FaceCueInspectorTier.Advanced);

			if (!Application.isPlaying || serializedObject.isEditingMultipleObjects) return;
			var manager = (FaceCueAdventureCreatorIntegrationManager)target;
			FaceCueInspector.ReadOnlyTextRow("Conversations", Describe(manager), FaceCueInspectorTier.Advanced, ConversationsTooltip);
		}



		private void BoolDropdown(SerializedProperty property, string label, string[] options, FaceCueInspectorTier tier)
		{
			FaceCueInspector.IntDropdownField(label, options, () => property.boolValue ? 0 : 1, picked =>
			{
				serializedObject.Update();
				property.boolValue = picked == 0;
				serializedObject.ApplyModifiedProperties();
			}, tier, property.tooltip);
		}



		protected override bool GetToolLanguages(List<string> translations, out string defaultName)
		{
			defaultName = "Original";
			AC.SpeechManager speech = AC.KickStarter.speechManager;
			if (speech == null || speech.Languages == null || speech.Languages.Count == 0) return false;
			if (speech.Languages[0] != null && !string.IsNullOrEmpty(speech.Languages[0].name)) defaultName = speech.Languages[0].name;
			if (!speech.translateAudio) return true;
			for (int i = 1; i < speech.Languages.Count; i++)
				if (speech.Languages[i] != null && !string.IsNullOrEmpty(speech.Languages[i].name)) translations.Add(speech.Languages[i].name);
			return true;
		}

		private string Describe(FaceCueAdventureCreatorIntegrationManager manager)
		{
			int count = manager.ActiveConversationCount;
			if (count == 0) return "None";
			_text.Clear();
			for (int i = 0; i < count; i++)
			{
				DialogueConversationId id = manager.GetActiveConversation(i, _speakers);
				if (i > 0) _text.Append("\n");
				_text.Append(id.ToString()).Append(": ");
				for (int s = 0; s < _speakers.Count; s++)
				{
					if (s > 0) _text.Append(", ");
					DialogueCharacterRef speaker = _speakers[s];
					_text.Append(speaker.Character != null ? speaker.Character.name
						: speaker.Transform != null ? speaker.Transform.name : speaker.Name);
				}
			}
			return _text.ToString();
		}
	}
}
#endif
