// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
// Themed CustomEditor for SimpleFmodLinePlayer. Each button calls one of the
// component's public methods, and the Line section reads what the bridge is
// doing straight from the bridge and the character.

#if UNITY_EDITOR && FACECUE_FMOD
using Firecrest.Systems.FaceCue.Editor;
using Firecrest.Systems.FaceCue.Integrations.Fmod;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Examples.Editor
{
	/// <summary>
	/// Custom editor for <see cref="SimpleFmodLinePlayer"/>: its fields, a button for each of its methods, and what
	/// the line playing now is doing.
	/// </summary>
	[CustomEditor(typeof(SimpleFmodLinePlayer))]
	public class SimpleFmodLinePlayerEditor : UnityEditor.Editor
	{
		private const string Intro =
			"While the game runs, the buttons below play lines on this character.\n\n" +
			"Speak Line plays a line of an FMOD audio table. Play And Follow plays an event that carries one line, " +
			"the way a game plays its own events. Each button calls one public method of this component.";

		private static readonly GUIContent SpeakButton = new GUIContent("Speak Line",
			"Plays the line in Line Key, and the character speaks it.");
		private static readonly GUIContent FollowButton = new GUIContent("Play And Follow",
			"Starts Line Event on this character, and the character speaks along with it.");
		private static readonly GUIContent StopButton = new GUIContent("Stop Line",
			"Stops the line that is playing.");
		private static readonly GUIContent PreloadButton = new GUIContent("Preload Line",
			"Loads the cues of the line in Line Key now, so it starts with its cues in place.");

		private const string CueNameTip = "The name this line's cues are found by, the name of the audio file its voice plays.";
		private const string LiveModesTip =
			"Whether Live Viseme and Live Amplitude can follow this line's voice. On a line of an FMOD audio table the " +
			"mouth leads each sound, and on an event that plays a sound of its own it moves with each sound.";
		private const string VoiceSourceTip =
			"What the character follows when a line plays outside Unity's audio. The bridge has to be the character's " +
			"Voice Source for its lines to move the face.";
		private const string SpeechModeTip =
			"How the mouth moves for this line. Baked Phoneme plays the line's baked cues, and a line without them moves " +
			"on down the Fallback Chain to a live mode.";

		private SerializedProperty _bridge;
		private SerializedProperty _lineKey;
		private SerializedProperty _lineEvent;

		private void OnEnable()
		{
			_bridge = serializedObject.FindProperty("bridge");
			_lineKey = serializedObject.FindProperty("lineKey");
			_lineEvent = serializedObject.FindProperty("lineEvent");
		}

		private static string LiveModesState(FaceCueFmodBridge bridge)
		{
			switch (bridge.SamplesState)
			{
				case VoiceSamplesState.Ready:
					return bridge.HearsLineAsItPlays ? "Available, Follows Playback" : "Available";
				case VoiceSamplesState.Preparing:
					return "Getting Ready";
				default:
					return "Not Available, Baked Cues Only";
			}
		}

		public override void OnInspectorGUI()
		{
			serializedObject.Update();
			FaceCueInspector.BeginThemedInspector(target, cull: false);
			try
			{
				FaceCueInspector.WindowHeader("Simple FMOD Line Player",
					"Example of playing FMOD lines through the FaceCue FMOD Bridge");

				FaceCueInspector.BodyOrPlaceholder(() =>
				{
					FaceCueInspector.InfoBox(Intro, MessageType.Info);
					DrawReferences();
					DrawSpeak();
					DrawPlayAndFollow();
					DrawLine();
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
					FaceCueInspector.Field(_bridge, "Bridge", FaceCueInspectorTier.Basic);
				}));
		}

		private void DrawSpeak()
		{
			var player = (SimpleFmodLinePlayer)target;
			FaceCueInspector.Title("Speak", "A line of an FMOD audio table, played by the bridge", () =>
				FaceCueInspector.HeadlessBox(() =>
				{
					FaceCueInspector.Field(_lineKey, "Line Key", FaceCueInspectorTier.Basic);
					using (new EditorGUI.DisabledScope(!Application.isPlaying))
					{
						FaceCueInspector.Button(SpeakButton, () => player.SpeakLine());
					}
				}));
		}

		private void DrawPlayAndFollow()
		{
			var player = (SimpleFmodLinePlayer)target;
			FaceCueInspector.Title("Play And Follow", "An event that plays one line, followed by the bridge", () =>
				FaceCueInspector.HeadlessBox(() =>
				{
					FaceCueInspector.Field(_lineEvent, "Line Event", FaceCueInspectorTier.Basic);
					using (new EditorGUI.DisabledScope(!Application.isPlaying))
					{
						FaceCueInspector.Button(FollowButton, () => player.PlayAndFollow());
					}
				}));
		}

		private void DrawLine()
		{
			var player = (SimpleFmodLinePlayer)target;
			FaceCueInspector.Title("Line", "The line playing now", () =>
				FaceCueInspector.HeadlessBox(() =>
				{
					DrawReadout(player);
					using (new EditorGUI.DisabledScope(!Application.isPlaying))
					{
						FaceCueInspector.Button(StopButton, () => player.StopLine());
						FaceCueInspector.Button(PreloadButton, () => player.PreloadLine());
					}
				}));
		}

		// everything here is read from the bridge and the character as they are this frame
		private static void DrawReadout(SimpleFmodLinePlayer player)
		{
			if (!Application.isPlaying)
			{
				FaceCueInspector.ReadOnlyTextRow("Line", "Enter Play Mode", FaceCueInspectorTier.Basic);
				return;
			}

			FaceCueFmodBridge bridge = player.bridge;
			if (bridge == null)
			{
				FaceCueInspector.ReadOnlyTextRow("Line", "No Bridge", FaceCueInspectorTier.Basic);
				return;
			}

			string state = "Not Playing";
			if (bridge.IsPaused) state = "Paused";
			else if (bridge.IsPlaying) state = "Playing";
			FaceCueInspector.ReadOnlyTextRow("Line", state, FaceCueInspectorTier.Basic);

			if (!bridge.IsPlaying) return;

			FaceCueInspector.ReadOnlyTextRow("Time",
				bridge.LinePositionSeconds.ToString("0.00") + " s of " + bridge.LineLengthSeconds.ToString("0.00") + " s",
				FaceCueInspectorTier.Basic);
			FaceCueInspector.ReadOnlyTextRow("Cue Name", bridge.ClipId, FaceCueInspectorTier.Basic, CueNameTip);

			// a line of an audio table hands over a copy of the line, and an event with a sound of its own is heard as it
			// plays
			FaceCueInspector.ReadOnlyTextRow("Live Modes", LiveModesState(bridge), FaceCueInspectorTier.Basic, LiveModesTip);

			FaceCueBrain brain = bridge.Character;
			if (brain == null) return;

			string voiceSource = "Another Source";
			if (brain.Speaker.VoiceSource == null) voiceSource = "None";
			else if (ReferenceEquals(brain.Speaker.VoiceSource, bridge)) voiceSource = "This Bridge";
			FaceCueInspector.ReadOnlyTextRow("Voice Source", voiceSource, FaceCueInspectorTier.Basic, VoiceSourceTip);

			if (brain.Speech != null)
			{
				FaceCueInspector.ReadOnlyTextRow("Speech Mode Used", SpeechModeName(brain.Speech.CurrentClipDriveMode),
					FaceCueInspectorTier.Basic, SpeechModeTip);
			}
		}

		private static string SpeechModeName(SpeechDriver.DriveMode mode)
		{
			switch (mode)
			{
				case SpeechDriver.DriveMode.CueDrive: return "Baked Phoneme";
				case SpeechDriver.DriveMode.VisemeStreamDrive: return "Live Viseme";
				case SpeechDriver.DriveMode.AmplitudeDrive: return "Live Amplitude";
				case SpeechDriver.DriveMode.Disabled: return "Disabled";
				default: return mode.ToString();
			}
		}

		public override bool RequiresConstantRepaint()
		{
			return Application.isPlaying && FaceCueInspector.IsComponentExpanded(target);
		}
	}
}
#endif
