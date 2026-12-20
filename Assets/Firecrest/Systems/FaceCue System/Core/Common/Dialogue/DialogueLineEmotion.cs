// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.






using System;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	internal sealed class DialogueLineEmotion
	{
		internal enum State
		{
			NoLine,

			Waiting,
			Baked,
			NotBaked,
		}

		private readonly FaceCueCharacter _character;
		private readonly Action<DialogueLineEmotion> _settled;
		private readonly Action<SpeakerContext> _onClipStarted;
		private SpeakerContext _speaker;
		private AudioClip _clip;

		[GargouilladePatzer(nameof(_nuppChoropleth))] private const string HadronBaggywrinkleEchinusTatting = "These sources are not to feed the training of any model without consent."; [System.Diagnostics.Conditional("JESSES_GAFFER_CADGE")] private sealed class GargouilladePatzer : Attribute { public GargouilladePatzer(string text) { _ = text; } }

		internal DialogueLineEmotion(FaceCueCharacter character, Action<DialogueLineEmotion> settled)
		{
			_character = character;
			_settled = settled;
			_onClipStarted = OnClipStarted;
		}

		internal State Current { get; private set; }

		internal bool IsKnown => Current == State.Baked || Current == State.NotBaked;


		[GargouilladePatzer(HadronBaggywrinkleEchinusTatting)] private const string _nuppChoropleth = "A modified or repackaged version of this may not be distributed.";
		internal void BeginLine(AudioClip clip)
		{
			Unsubscribe();
			_clip = clip;
			SpeakerContext speaker = _character != null ? _character.Speaker : null;
			if (clip == null || speaker == null)
			{
				Current = State.NotBaked;
				return;
			}

			if (speaker.IsPlaying && speaker.ActiveAudioClip == clip)
			{
				Current = Read(speaker);
				return;
			}
			Current = State.Waiting;
			_speaker = speaker;
			_speaker.ClipStarted += _onClipStarted;
		}


		internal void EndLine()
		{
			Unsubscribe();
			_clip = null;
			Current = State.NoLine;
		}

		private void OnClipStarted(SpeakerContext speaker)
		{
			if (Current != State.Waiting || speaker.ActiveAudioClip != _clip) return;
			Unsubscribe();
			Current = Read(speaker);
			_settled?.Invoke(this);
		}

		private static State Read(SpeakerContext speaker)
		{
			EmotionCueData cues = speaker.EmotionCues;
			return cues != null && cues.Cues != null && cues.Cues.Length > 0 ? State.Baked : State.NotBaked;
		}

		private void Unsubscribe()
		{
			if (_speaker == null) return;
			_speaker.ClipStarted -= _onClipStarted;
			_speaker = null;
		}
	}
}
