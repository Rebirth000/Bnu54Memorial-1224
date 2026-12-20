// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.







#if FACECUE_DIALOGUE_SYSTEM
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.DialogueSystem
{
	public partial class FaceCueDialogueSystemIntegrationManager
	{
		[Tooltip("Tells the speakers their line is no longer voiced once its voice ends or is cut short, while its text " +
		         "is still shown.\n\n" +
		         "Off, a line with a voice counts as voiced until the next line starts.")]
		[SerializeField] private bool _silentOnceVoiceEnds;

		private System.Action<DialogueVoiceWatch> _onLineVoiceStarted;
		private System.Action<DialogueVoiceWatch> _onLineVoiceEnded;

		/// <summary>
		/// Whether a line's speakers are told it is no longer voiced once its voice ends or is cut short, while its text is
		/// still shown. Off, a line with a voice counts as voiced until the next line starts.
		/// </summary>
		/// <remarks>Read when a line's voice ends.</remarks>
		public bool SilentOnceVoiceEnds
		{
			get => _silentOnceVoiceEnds;
			set => _silentOnceVoiceEnds = value;
		}


		private void WatchLineVoice(Track track, FaceCueDialogueSystemBridge speakerBridge)
		{
			if (_onLineVoiceStarted == null) _onLineVoiceStarted = OnLineVoiceStarted;
			if (_onLineVoiceEnded == null) _onLineVoiceEnded = OnLineVoiceEnded;
			if (track.Voice == null) track.Voice = new DialogueVoiceWatch(_onLineVoiceStarted, _onLineVoiceEnded) { Owner = track };
			track.Voice.Clear();
			track.VoiceBridge = speakerBridge;
			FaceCueCharacter character = speakerBridge != null ? speakerBridge.Character : null;
			track.Voice.Watch(character != null ? character.Speaker : null);
		}

		private static void StopWatchingLineVoice(Track track)
		{
			track.Voice?.Clear();
			track.VoiceBridge = null;
		}

		private void OnLineVoiceStarted(DialogueVoiceWatch watch)
		{
			if (watch.Owner is Track track) SetSpeakerVoicing(track, DialogueVoicing.Voiced);
		}

		private void OnLineVoiceEnded(DialogueVoiceWatch watch)
		{
			if (!_silentOnceVoiceEnds || !(watch.Owner is Track track)) return;
			DialogueConversationBuilder builder = SpeakerBuilder(track);
			if (builder != null && builder.Voicing == DialogueVoicing.Voiced) SetSpeakerVoicing(track, DialogueVoicing.Silent);
		}



		internal void CommandVoicing(Sequencer sequencer, Transform speaker, bool voiced)
		{
			Track track = TrackOfLine(LineFor(sequencer, speaker, out _));
			if (track == null) return;
			if (voiced)
			{
				SetSpeakerVoicing(track, DialogueVoicing.Voiced);
				return;
			}
			DialogueConversationBuilder builder = SpeakerBuilder(track);
			if (builder != null && builder.Voicing == DialogueVoicing.Unspecified) SetSpeakerVoicing(track, DialogueVoicing.Silent);
		}

		private Track TrackOfLine(object line)
		{
			if (line is Track track) return track;
			if (!(line is Transform barker)) return null;
			for (int i = 0; i < _tracks.Count; i++)
				if (_tracks[i].IsBark && _tracks[i].BarkSpeaker == barker) return _tracks[i];
			return null;
		}

		private static DialogueConversationBuilder SpeakerBuilder(Track track)
		{
			FaceCueDialogueSystemBridge bridge = track.VoiceBridge;
			DialogueConversationBuilder builder = bridge != null ? bridge.BuilderFor(track) : null;
			return builder != null && builder.Speaking == DialogueYesNo.Yes ? builder : null;
		}

		private static void SetSpeakerVoicing(Track track, DialogueVoicing voicing)
		{
			DialogueConversationBuilder builder = SpeakerBuilder(track);
			if (builder == null || builder.Voicing == voicing) return;
			builder.Voicing = voicing;
			track.VoiceBridge.Rebuild(track);
		}
	}
}
#endif
