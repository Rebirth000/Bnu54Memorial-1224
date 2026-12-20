// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




#if UNITY_EDITOR && FACECUE_YARN_SPINNER
using System.Collections.Generic;
using System.Text;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.YarnSpinner
{
	[CustomEditor(typeof(FaceCueYarnSpinnerIntegrationManager))]
	internal sealed class FaceCueYarnSpinnerManagerEditor : FaceCueDialogueToolManagerEditor
	{
		private const string UncastTooltip =
			"The speaker names in this project's Yarn Projects that no FaceCue character in the open scenes plays. Their lines " +
			"move no FaceCue character's mouth, which is right for a narrator, or a character spawned from a prefab later.";

		private string _uncastText = "None";
		private double _uncastRead = -10.0;

		private const string RunnersTooltip = "The Dialogue Runners heard so far, and what each one plays.";


		private const string SpansNote =
			"This Yarn Spinner release doesn't let FaceCue resize its markup, so a style around one of FaceCue's tags can " +
			"run a few letters past its words once the tag is taken out.";


		private const string WaitNote =
			"With this Yarn Spinner release, a continue from the player doesn't reach a FaceCue command written with wait, so " +
			"the dialogue waits until its effect has ended. Yarn Spinner 3.3 and later pass the continue on.";

		private SerializedProperty _linesPlayOn;
		private SerializedProperty _whenBusy;
		private SerializedProperty _mouthPriority;
		private SerializedProperty _overlappingLine;
		private SerializedProperty _chosenOptions;
		private SerializedProperty _otherUnnamedLines;
		private SerializedProperty _participants;
		private SerializedProperty _twoPerson;
		private SerializedProperty _toPlayer;
		private SerializedProperty _lookAhead;
		private SerializedProperty _silentOnceVoiceEnds;
		private SerializedProperty _cleanShownText;
		private SerializedProperty _keepTags;
		private readonly StringBuilder _text = new StringBuilder();

		protected override string Subtitle => "Follows every Yarn Spinner line for the characters' bridges";

		protected override void OnEnable()
		{
			base.OnEnable();
			_linesPlayOn = serializedObject.FindProperty("_linesPlayOn");
			_whenBusy = serializedObject.FindProperty("_whenBusy");
			_mouthPriority = serializedObject.FindProperty("_mouthPriority");
			_overlappingLine = serializedObject.FindProperty("_overlappingLine");
			_chosenOptions = serializedObject.FindProperty("_chosenOptions");
			_otherUnnamedLines = serializedObject.FindProperty("_otherUnnamedLines");
			_participants = serializedObject.FindProperty("_participants");
			_twoPerson = serializedObject.FindProperty("_twoPersonConversations");
			_toPlayer = serializedObject.FindProperty("_soleSpeakerTalksToPlayer");
			_lookAhead = serializedObject.FindProperty("_lookAhead");
			_silentOnceVoiceEnds = serializedObject.FindProperty("_silentOnceVoiceEnds");
			_cleanShownText = serializedObject.FindProperty("_cleanShownText");
			_keepTags = serializedObject.FindProperty("_keepTags");
		}

		protected override void DrawToolRows()
		{
			FaceCueInspector.Field(_linesPlayOn, "Lines Play On", FaceCueInspectorTier.Basic);
			if (_linesPlayOn.hasMultipleDifferentValues || _linesPlayOn.enumValueIndex == (int)YarnLineAudioSource.CharacterOwn)
				FaceCueInspector.Field(_whenBusy, "When Busy", FaceCueInspectorTier.Advanced);
			FaceCueInspector.Field(_mouthPriority, "Mouth Priority", FaceCueInspectorTier.Advanced);
			FaceCueInspector.Field(_overlappingLine, "Overlapping Line", FaceCueInspectorTier.Advanced);
			FaceCueInspector.Field(_chosenOptions, "Chosen Options", FaceCueInspectorTier.Basic);
			FaceCueInspector.Field(_otherUnnamedLines, "Other Unnamed Lines", FaceCueInspectorTier.Basic);
			FaceCueInspector.Field(_participants, "Participants", FaceCueInspectorTier.Advanced);
			FaceCueInspector.Field(_twoPerson, "Two-Person Conversations", FaceCueInspectorTier.Basic);
			if (_twoPerson.hasMultipleDifferentValues || _twoPerson.boolValue)
				FaceCueInspector.Field(_toPlayer, "One Speaker Talks to the Player", FaceCueInspectorTier.Basic);
			LookAheadRow(_lookAhead, 1, FaceCueInspectorTier.Advanced);
			FaceCueInspector.Field(_silentOnceVoiceEnds, "Silent Once the Voice Ends", FaceCueInspectorTier.Advanced);
			FaceCueInspector.Field(_cleanShownText, "Clean Shown Text", FaceCueInspectorTier.Basic);
			FaceCueInspector.Field(_keepTags, "Keep Tags", FaceCueInspectorTier.Advanced);
			if (!YarnShownText.ExactSpans && (_cleanShownText.hasMultipleDifferentValues || _cleanShownText.boolValue))
				FaceCueInspector.InfoBox(SpansNote, MessageType.Info);
			if (!YarnCommands.ContinueReachesCommands) FaceCueInspector.InfoBox(WaitNote, MessageType.Info);
			if (!serializedObject.isEditingMultipleObjects && !Application.isPlaying) FaceCueVoiceOverPresenterSwap.DrawSceneRow();
			if (!serializedObject.isEditingMultipleObjects)
				FaceCueInspector.ReadOnlyTextRow("Speakers Without a Character", DescribeUncast(), FaceCueInspectorTier.Advanced,
					UncastTooltip);

			if (!Application.isPlaying || serializedObject.isEditingMultipleObjects) return;
			var manager = (FaceCueYarnSpinnerIntegrationManager)target;
			FaceCueInspector.ReadOnlyTextRow("Runners", Describe(manager), FaceCueInspectorTier.Advanced, RunnersTooltip);
		}


		private string DescribeUncast()
		{
			double now = EditorApplication.timeSinceStartup;
			if (now - _uncastRead < 2.0) return _uncastText;
			_uncastRead = now;
			IReadOnlyList<string> speakers = YarnProjectIndex.Speakers;
			var uncast = new List<string>();
			for (int i = 0; i < speakers.Count; i++)
				if (FaceCueYarnSpinnerBridgeCheck.OtherBridgeNamed(null, speakers[i]) == null) uncast.Add(speakers[i]);
			_uncastText = uncast.Count == 0 ? "None" : string.Join(", ", uncast);
			return _uncastText;
		}


		protected override bool GetToolLanguages(List<string> translations, out string defaultName)
		{
			defaultName = null;
			IReadOnlyList<string> locales = YarnProjectIndex.Locales;
			if (locales.Count == 0) return false;
			for (int i = 0; i < locales.Count; i++) translations.Add(locales[i]);
			return true;
		}

		private string Describe(FaceCueYarnSpinnerIntegrationManager manager)
		{
			if (manager.Presenters.Count == 0) return "None";
			_text.Clear();
			for (int i = 0; i < manager.Presenters.Count; i++)
			{
				FaceCueVoiceOverPresenter presenter = manager.Presenters[i];
				if (presenter == null) continue;
				if (_text.Length > 0) _text.Append("\n");
				_text.Append(presenter.Runner != null ? presenter.Runner.name : presenter.name).Append(": ")
					.Append(presenter.RunnerPlays == YarnRunnerPlays.Barks ? "Barks" : "Conversation");
			}
			return _text.ToString();
		}
	}
}
#endif
