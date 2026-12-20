// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




#if UNITY_EDITOR && FACECUE_NANINOVEL
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;

using global::Naninovel;
using AudioConfiguration = global::Naninovel.AudioConfiguration;

namespace Firecrest.Systems.FaceCue.Integrations.Naninovel
{
	[CustomEditor(typeof(FaceCueNaninovelIntegrationManager))]
	internal sealed class FaceCueNaninovelManagerEditor : FaceCueDialogueToolManagerEditor
	{
		private const double LocalesReadEvery = 2.0;

		private static readonly string[] VoiceOptions = { "Go to Next Speaker", "Move No Mouth" };
		private static readonly string[] CommandOptions = { "Go to Next Speaker", "Play Nothing" };
		private static readonly string[] BarkOptions = { "Barks", "Conversation" };

		private SerializedProperty _voicesWithoutAuthor;
		private SerializedProperty _barks;
		private SerializedProperty _lookAhead;
		private SerializedProperty _twoPerson;
		private SerializedProperty _toPlayer;
		private SerializedProperty _silentOnceVoiceEnds;
		private SerializedProperty _voiceStartWait;
		private SerializedProperty _cleanShownText;
		private SerializedProperty _keepTags;
		private SerializedProperty _commandsToNextLine;

		private readonly List<string> _locales = new List<string>();
		private double _localesReadAt = double.NegativeInfinity;

		protected override string Subtitle => "Follows every Naninovel line for the characters' bridges";

		protected override void OnEnable()
		{
			base.OnEnable();
			_voicesWithoutAuthor = serializedObject.FindProperty("_voicesWithoutAuthorGoToNextLine");
			_barks = serializedObject.FindProperty("_linesOutsideDialogueAreBarks");
			_lookAhead = serializedObject.FindProperty("_lookAhead");
			_twoPerson = serializedObject.FindProperty("_twoPersonConversations");
			_toPlayer = serializedObject.FindProperty("_soleSpeakerTalksToPlayer");
			_silentOnceVoiceEnds = serializedObject.FindProperty("_silentOnceVoiceEnds");
			_voiceStartWait = serializedObject.FindProperty("_voiceStartWait");
			_cleanShownText = serializedObject.FindProperty("_cleanShownText");
			_keepTags = serializedObject.FindProperty("_keepTags");
			_commandsToNextLine = serializedObject.FindProperty("_commandsDefaultToNextSpeaker");
		}

		protected override void DrawToolRows()
		{
			BoolDropdown(_voicesWithoutAuthor, "Authorless Voices", VoiceOptions, FaceCueInspectorTier.Basic);
			BoolDropdown(_barks, "Lines Outside Dialogue Mode", BarkOptions, FaceCueInspectorTier.Basic);
			LookAheadRow(_lookAhead, 1, FaceCueInspectorTier.Advanced);
			FaceCueInspector.Field(_twoPerson, "Two-Person Conversations", FaceCueInspectorTier.Basic);
			if (_twoPerson.hasMultipleDifferentValues || _twoPerson.boolValue)
				FaceCueInspector.Field(_toPlayer, "One Speaker Talks to the Player", FaceCueInspectorTier.Basic);
			FaceCueInspector.Field(_silentOnceVoiceEnds, "Silent Once the Voice Ends", FaceCueInspectorTier.Advanced);
			FaceCueInspector.Field(_voiceStartWait, "Voice Start Wait (s)", FaceCueInspectorTier.Advanced);
			FaceCueInspector.Field(_cleanShownText, "Clean Shown Text", FaceCueInspectorTier.Basic);
			FaceCueInspector.Field(_keepTags, "Keep Tags", FaceCueInspectorTier.Advanced);
			BoolDropdown(_commandsToNextLine, "Unattributed Commands", CommandOptions, FaceCueInspectorTier.Advanced);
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
			defaultName = null;
			if (EditorApplication.timeSinceStartup - _localesReadAt >= LocalesReadEvery)
			{
				_localesReadAt = EditorApplication.timeSinceStartup;
				ReadLocales();
			}
			if (_locales.Count == 0) return false;
			translations.AddRange(_locales);
			return true;
		}

		private void ReadLocales()
		{
			_locales.Clear();
			var reader = new NaninovelProjectReader();
			if (!string.IsNullOrEmpty(reader.SourceLocale)) _locales.Add(reader.SourceLocale);
			reader.CollectLocales(_locales);
			List<string> voiceLocales = Configuration.GetOrDefault<AudioConfiguration>().VoiceLocales;
			if (voiceLocales == null) return;
			for (int i = 0; i < voiceLocales.Count; i++)
				if (!string.IsNullOrEmpty(voiceLocales[i]) && !_locales.Contains(voiceLocales[i])) _locales.Add(voiceLocales[i]);
		}
	}
}
#endif
