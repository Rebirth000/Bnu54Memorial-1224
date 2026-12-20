// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





using System;

namespace Firecrest.Systems.FaceCue
{
	public partial class SpeakerContext
	{
		[Flags]
		private enum VoiceRoutes
		{
			None = 0,
			AudioSource = 1,
			VoiceSource = 2,
			Timeline = 4,
		}

		private VoiceRoutes _voiceRoutes;

		/// <summary>
		/// Raised when the character's voice starts sounding: a clip on its Audio Source, a line on its voice source, or a clip
		/// on a Timeline audio track it follows.
		/// </summary>
		/// <remarks>
		/// <para>
		/// For code that needs to know when a line's voice starts and ends whatever plays it, such as a dialogue integration
		/// waiting for a voice played through FMOD. It is raised as the sound starts, which can be before the line's mouth
		/// has loaded, and again for each new clip or line, with <see cref="VoiceStopped"/> first when one replaces another.
		/// </para>
		/// <para>
		/// It is not raised for the microphone, for cue data played with <see cref="PlayPhonemes"/>, or when a voice already
		/// sounding gets the mouth back from another line.
		/// </para>
		/// </remarks>
		/// <seealso cref="VoiceStopped"/>
		/// <seealso cref="IsVoicePlaying"/>
		public event Action<SpeakerContext> VoiceStarted;

		/// <summary>
		/// Raised when a voice that <see cref="VoiceStarted"/> announced stops sounding: its clip stops or is replaced, its
		/// voice source's line ends, or its Timeline clip ends.
		/// </summary>
		/// <remarks>
		/// A paused voice has not stopped until the pause is held long enough to end its line. Another line taking the mouth
		/// while the voice still sounds is not a stop either. Read <see cref="IsVoicePlaying"/> to know whether another
		/// voice of the character's is still sounding.
		/// </remarks>
		/// <seealso cref="VoiceStarted"/>
		public event Action<SpeakerContext> VoiceStopped;

		/// <summary>
		/// Whether any of the character's voices is sounding now, on any route.
		/// </summary>
		/// <remarks>True from <see cref="VoiceStarted"/> until the matching <see cref="VoiceStopped"/>.</remarks>
		public bool IsVoicePlaying => _voiceRoutes != VoiceRoutes.None;


		private void VoiceRouteStarted(VoiceRoutes route)
		{
			if ((_voiceRoutes & route) != 0)
			{
				_voiceRoutes &= ~route;
				VoiceStopped?.Invoke(this);
			}
			_voiceRoutes |= route;
			VoiceStarted?.Invoke(this);
		}

		private void VoiceRouteStopped(VoiceRoutes route)
		{
			if ((_voiceRoutes & route) == 0) return;
			_voiceRoutes &= ~route;
			VoiceStopped?.Invoke(this);
		}

		internal void TimelineVoiceStarted() => VoiceRouteStarted(VoiceRoutes.Timeline);

		internal void TimelineVoiceStopped() => VoiceRouteStopped(VoiceRoutes.Timeline);
	}
}
