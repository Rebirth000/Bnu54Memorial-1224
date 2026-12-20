// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.



using System;
using System.Collections.Generic;

namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// Watches the characters who may voice one line, and says when its voice starts and when it has ended, whatever plays it.
	/// </summary>
	/// <remarks>
	/// <para>
	/// For a dialogue integration that tells its characters whether a line is voiced, or ends a line with its voice. Keep one
	/// per conversation, <see cref="Watch"/> the line's speakers as it starts, and <see cref="Clear"/> it when the next line
	/// starts. It hears a voice on the character's Audio Source, its voice source (FMOD, Wwise or another) and a Timeline audio
	/// track alike, through <see cref="SpeakerContext.VoiceStarted"/> and <see cref="SpeakerContext.VoiceStopped"/>.
	/// </para>
	/// <para>
	/// A voice already sounding when a character is watched counts as heard: <see cref="Heard"/> is true at once, and no
	/// start is reported for it. A tool that starts watching before the line's voice can start, as one that hears of a line
	/// before playing it does, treats only a reported start as the line's.
	/// </para>
	/// <para>
	/// A voice heard starting after the end opens the line's voice again: <see cref="Ended"/> turns false and the start is
	/// reported, so a line voiced in parts reads voiced again for each part.
	/// </para>
	/// </remarks>
	public sealed class DialogueVoiceWatch
	{
		private readonly List<SpeakerContext> _speakers = new List<SpeakerContext>();
		private readonly Action<SpeakerContext> _onVoiceStarted;
		private readonly Action<SpeakerContext> _onVoiceStopped;
		private readonly Action<DialogueVoiceWatch> _started;
		private readonly Action<DialogueVoiceWatch> _ended;

		/// <summary>
		/// Makes a watch that reports to the given calls.
		/// </summary>
		/// <param name="started">Called when a voice is heard starting during the line. May be null.</param>
		/// <param name="ended">Called when a voice heard during the line has stopped and no watched character still sounds
		/// one. May be null.</param>
		public DialogueVoiceWatch(Action<DialogueVoiceWatch> started, Action<DialogueVoiceWatch> ended)
		{
			_started = started;
			_ended = ended;
			_onVoiceStarted = OnVoiceStarted;
			_onVoiceStopped = OnVoiceStopped;
		}

		/// <summary>The conversation or line this watch belongs to, for the calls it makes. Set it as you like.</summary>
		public object Owner { get; set; }

		/// <summary>Whether a voice was heard during the line, one already sounding when it was watched included.</summary>
		public bool Heard { get; private set; }

		/// <summary>Whether the line's voice has ended, and no voice has started since.</summary>
		public bool Ended { get; private set; }

		/// <summary>
		/// Watches a character who may voice the line.
		/// </summary>
		/// <param name="speaker">The character's Speaker Context. Null, or one already watched, is skipped.</param>
		public void Watch(SpeakerContext speaker)
		{
			if (speaker == null || _speakers.Contains(speaker)) return;
			speaker.VoiceStarted += _onVoiceStarted;
			speaker.VoiceStopped += _onVoiceStopped;
			_speakers.Add(speaker);
			if (speaker.IsVoicePlaying) Heard = true;
		}

		/// <summary>
		/// Stops watching everyone and forgets the line, for the next one.
		/// </summary>
		public void Clear()
		{
			for (int i = 0; i < _speakers.Count; i++)
			{
				SpeakerContext speaker = _speakers[i];
				if (ReferenceEquals(speaker, null)) continue;
				speaker.VoiceStarted -= _onVoiceStarted;
				speaker.VoiceStopped -= _onVoiceStopped;
			}
			_speakers.Clear();
			Heard = false;
			Ended = false;
		}

		private void OnVoiceStarted(SpeakerContext speaker)
		{
			Ended = false;
			Heard = true;
			_started?.Invoke(this);
		}

		private void OnVoiceStopped(SpeakerContext speaker)
		{
			if (!Heard || Ended) return;
			for (int i = 0; i < _speakers.Count; i++)
				if (_speakers[i] != null && _speakers[i].IsVoicePlaying) return;
			Ended = true;
			_ended?.Invoke(this);
		}
	}
}
