// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




#if UNITY_EDITOR && FACECUE_ARTICY_IMPORTER
using System.Collections.Generic;
using Articy.Unity;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.Articy
{
	[CustomEditor(typeof(FaceCueArticyIntegrationManager))]
	internal sealed class FaceCueArticyManagerEditor : FaceCueDialogueToolManagerEditor
	{
		private static readonly GUIContent AuditButton = new GUIContent(ArticyFlowPlayerAudit.Title,
			"Looks for flow players with no FaceCue Articy Flow Listener, as far as the box beside it reaches, and lists them under " +
			"Needs Attention with a fix for each.");

		private static readonly GUIContent ScopeTip = new GUIContent(string.Empty,
			"How far Audit Flow Players looks.\n\n" +
			"All Scenes & Prefabs: every scene and prefab in the project.\n" +
			"Open Scenes & Prefabs: the open scenes and every prefab in the project.\n" +
			"Open Scenes: the open scenes only.");

		private SerializedProperty _playerEntity;
		private SerializedProperty _playerReference;
		private SerializedProperty _flowPlayers;
		private SerializedProperty _barkFlowPlayers;
		private SerializedProperty _choicesAre;
		private SerializedProperty _lookAhead;
		private SerializedProperty _twoPerson;
		private SerializedProperty _toPlayer;
		private SerializedProperty _silentOnceVoiceEnds;
		private SerializedProperty _voiceStartWait;
		private SerializedProperty _sharedVoiceSources;
		private SerializedProperty _cleanShownText;
		private SerializedProperty _keepTags;

		private readonly List<string> _languages = new List<string>();

		protected override string Subtitle => "Follows every articy:draft flow player for the characters' bridges";

		protected override void OnEnable()
		{
			base.OnEnable();
			_playerEntity = serializedObject.FindProperty("_playerEntity");
			_playerReference = serializedObject.FindProperty("_playerReference");
			_flowPlayers = serializedObject.FindProperty("_flowPlayers");
			_barkFlowPlayers = serializedObject.FindProperty("_barkFlowPlayers");
			_choicesAre = serializedObject.FindProperty("_choicesAre");
			_lookAhead = serializedObject.FindProperty("_lookAhead");
			_twoPerson = serializedObject.FindProperty("_twoPersonConversations");
			_toPlayer = serializedObject.FindProperty("_soleSpeakerTalksToPlayer");
			_silentOnceVoiceEnds = serializedObject.FindProperty("_silentOnceVoiceEnds");
			_voiceStartWait = serializedObject.FindProperty("_voiceStartWait");
			_sharedVoiceSources = serializedObject.FindProperty("_sharedVoiceSources");
			_cleanShownText = serializedObject.FindProperty("_cleanShownText");
			_keepTags = serializedObject.FindProperty("_keepTags");
			ReadLanguages();
		}

		protected override void DrawToolRows()
		{
			FaceCueInspector.Field(_playerEntity, "Player Entity", FaceCueInspectorTier.Basic);
			FaceCueInspector.Field(_playerReference, "Player Reference", FaceCueInspectorTier.Basic);
			FaceCueInspector.Field(_flowPlayers, "Flow Players", FaceCueInspectorTier.Advanced);
			FaceCueInspector.Field(_barkFlowPlayers, "Bark Flow Players", FaceCueInspectorTier.Basic);
			FaceCueInspector.Field(_choicesAre, "Choices Are", FaceCueInspectorTier.Basic);
			LookAheadRow(_lookAhead, 4, FaceCueInspectorTier.Advanced);
			FaceCueInspector.Field(_twoPerson, "Two-Person Conversations", FaceCueInspectorTier.Basic);
			if (_twoPerson.hasMultipleDifferentValues || _twoPerson.boolValue)
				FaceCueInspector.Field(_toPlayer, "One Speaker Talks to the Player", FaceCueInspectorTier.Basic);
			FaceCueInspector.Field(_silentOnceVoiceEnds, "Silent Once the Voice Ends", FaceCueInspectorTier.Advanced);
			FaceCueInspector.Field(_voiceStartWait, "Voice Start Wait (s)", FaceCueInspectorTier.Advanced);
			FaceCueInspector.Field(_sharedVoiceSources, "Shared Voice Sources", FaceCueInspectorTier.Basic);
			FaceCueInspector.Field(_cleanShownText, "Clean Shown Text", FaceCueInspectorTier.Basic);
			FaceCueInspector.Field(_keepTags, "Keep Tags", FaceCueInspectorTier.Advanced);
			if (!serializedObject.isEditingMultipleObjects && !Application.isPlaying) DrawAuditRow();
		}


		private static void DrawAuditRow()
		{
			float height = EditorGUIUtility.singleLineHeight + 4f;
			GUILayout.Space(2f);
			Rect row = EditorGUILayout.GetControlRect(false, height);
			float half = Mathf.Floor(row.width * 0.5f);
			var button = new Rect(row.x, row.y, half - 2f, height);
			var box = new Rect(row.x + half + 2f, row.y, row.width - half - 2f, height);

			FaceCueEditorDrawers.Button(button, AuditButton, () => EditorApplication.delayCall += ArticyFlowPlayerAudit.Run,
				horizontalIndent: 0f, height: height, verticalGutter: 0f);
			FaceCueEditorDrawers.DropdownButton(box, ArticyFlowPlayerAudit.ScopeNames[(int)ArticyFlowPlayerAudit.Scope], OpenScopeList);
			GUI.Label(box, ScopeTip);
			GUILayout.Space(2f);
		}

		private static void OpenScopeList()
			=> FaceCueEditorDrawers.ShowDropdownList(FaceCueEditorDrawers.LastDropdownActivatorRect, ArticyFlowPlayerAudit.ScopeNames,
				(int)ArticyFlowPlayerAudit.Scope, picked => ArticyFlowPlayerAudit.Scope = (ArticyFlowPlayerAudit.AuditScope)picked);

		protected override bool GetToolLanguages(List<string> translations, out string defaultName)
		{
			defaultName = null;
			if (_languages.Count == 0) return false;
			translations.AddRange(_languages);
			return true;
		}


		private void ReadLanguages()
		{
			_languages.Clear();
			ArticyLanguage[] languages;
			try
			{
				ArticyLocalizationManager localization = ArticyDatabase.Localization;
				languages = localization != null ? localization.Languages : null;
			}
			catch (System.Exception)
			{
				languages = null;
			}
			if (languages == null) return;
			for (int i = 0; i < languages.Length; i++)
				if (languages[i] != null && !string.IsNullOrEmpty(languages[i].CultureName)) _languages.Add(languages[i].CultureName);
		}
	}
}
#endif
