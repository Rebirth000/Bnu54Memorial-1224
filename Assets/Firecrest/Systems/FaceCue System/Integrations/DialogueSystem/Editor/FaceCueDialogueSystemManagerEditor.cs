// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.

#if UNITY_EDITOR && FACECUE_DIALOGUE_SYSTEM
using System.Collections.Generic;
using System.Text;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.DialogueSystem
{
	[CustomEditor(typeof(FaceCueDialogueSystemIntegrationManager))]
	internal sealed class FaceCueDialogueSystemManagerEditor : FaceCueDialogueToolManagerEditor
	{
		private const string ConversationsTooltip = "The conversations and barks followed right now, and who takes part in each.";
		private const string VoiceAudioSourcesTooltip =
			"The Audio Source each Shared Voice Source plays its lines on: the one its Dialogue Actor names, otherwise the " +
			"first on the object or below it. None yet means the Dialogue System adds one when a line first plays there.";

		private SerializedProperty _playerReference;
		private SerializedProperty _lookAhead;
		private SerializedProperty _silentOnceVoiceEnds;
		private SerializedProperty _sharedVoiceSources;
		private SerializedProperty _cleanShownText;
		private SerializedProperty _keepTags;
		private SerializedProperty _cleanTextOnLanguageChange;
		private readonly List<DialogueCharacterRef> _participants = new List<DialogueCharacterRef>();
		private readonly StringBuilder _text = new StringBuilder();
		private readonly List<string> _languages = new List<string>();
		private PixelCrushers.DialogueSystem.DialogueDatabase _languagesOf;
		private double _languagesRead;

		protected override string Subtitle => "Follows every Dialogue System conversation for the characters' bridges";

		protected override void OnEnable()
		{
			base.OnEnable();
			_playerReference = serializedObject.FindProperty("_playerReference");
			_lookAhead = serializedObject.FindProperty("_lookAhead");
			_silentOnceVoiceEnds = serializedObject.FindProperty("_silentOnceVoiceEnds");
			_sharedVoiceSources = serializedObject.FindProperty("_sharedVoiceSources");
			_cleanShownText = serializedObject.FindProperty("_cleanShownText");
			_keepTags = serializedObject.FindProperty("_keepTags");
			_cleanTextOnLanguageChange = serializedObject.FindProperty("_cleanTextOnLanguageChange");
		}

		protected override void DrawToolRows()
		{
			FaceCueInspector.Field(_playerReference, "Player Reference", FaceCueInspectorTier.Basic);
			LookAheadRow(_lookAhead, 4, FaceCueInspectorTier.Advanced);
			FaceCueInspector.Field(_silentOnceVoiceEnds, "Silent Once the Voice Ends", FaceCueInspectorTier.Advanced);
			FaceCueInspector.Field(_sharedVoiceSources, "Shared Voice Sources", FaceCueInspectorTier.Basic);
			FaceCueInspector.Field(_cleanShownText, "Clean Shown Text", FaceCueInspectorTier.Basic);
			FaceCueInspector.Field(_keepTags, "Keep Tags", FaceCueInspectorTier.Advanced);
			FaceCueInspector.Field(_cleanTextOnLanguageChange, "Clean Text on Language Change", FaceCueInspectorTier.Advanced);
			if (!serializedObject.isEditingMultipleObjects && !Application.isPlaying) FaceCueSMSDialogueUISwap.DrawSceneRow();

			if (!Application.isPlaying || serializedObject.isEditingMultipleObjects) return;
			var manager = (FaceCueDialogueSystemIntegrationManager)target;
			if (manager.SharedVoiceSources.Length > 0)
				FaceCueInspector.ReadOnlyTextRow("Voice Audio Sources", DescribeSharedVoices(manager), FaceCueInspectorTier.Basic, VoiceAudioSourcesTooltip);
			FaceCueInspector.ReadOnlyTextRow("Conversations", Describe(manager), FaceCueInspectorTier.Advanced, ConversationsTooltip);
		}

		private string DescribeSharedVoices(FaceCueDialogueSystemIntegrationManager manager)
		{
			GameObject[] objects = manager.SharedVoiceSources;
			_text.Clear();
			for (int i = 0; i < objects.Length; i++)
			{
				if (objects[i] == null) continue;
				if (_text.Length > 0) _text.Append("\n");
				AudioSource source = FaceCueDialogueSystemIntegrationManager.GetVoiceAudioSource(objects[i]);
				_text.Append(objects[i].name).Append(": ").Append(source != null ? source.name : "None yet");
			}
			return _text.Length > 0 ? _text.ToString() : "None";
		}



		protected override bool GetToolLanguages(List<string> translations, out string defaultName)
		{
			defaultName = "Dialogue Text";
			var manager = (FaceCueDialogueSystemIntegrationManager)target;
			var controller = manager.GetComponent<PixelCrushers.DialogueSystem.DialogueSystemController>();
			if (controller == null || controller.initialDatabase == null) return false;

			double now = EditorApplication.timeSinceStartup;
			if (_languagesOf != controller.initialDatabase || now - _languagesRead > 2.0)
			{
				_languages.Clear();
				DialogueSystemLineMap.AddLocalizations(controller.initialDatabase, _languages);
				_languages.Sort(System.StringComparer.Ordinal);
				_languagesOf = controller.initialDatabase;
				_languagesRead = now;
			}
			translations.AddRange(_languages);
			return true;
		}

		private string Describe(FaceCueDialogueSystemIntegrationManager manager)
		{
			int count = manager.ActiveConversationCount;
			if (count == 0) return "None";
			_text.Clear();
			for (int i = 0; i < count; i++)
			{
				DialogueConversationId id = manager.GetActiveConversation(i, _participants);
				if (i > 0) _text.Append("\n");
				_text.Append(id.ToString()).Append(": ");
				for (int p = 0; p < _participants.Count; p++)
				{
					if (p > 0) _text.Append(", ");
					DialogueCharacterRef participant = _participants[p];
					_text.Append(participant.Character != null ? participant.Character.name
						: participant.Transform != null ? participant.Transform.name : participant.Name);
				}
			}
			return _text.ToString();
		}
	}
}
#endif
