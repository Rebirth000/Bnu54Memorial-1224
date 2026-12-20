// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{













	internal enum UnusedLiveModePolicy
	{

		KeepRunning,



		Pause,


		Release,
	}













	[Serializable]
	internal sealed class UnusedLiveModeSettings
	{
		[Tooltip("What happens to Live Viseme once this character stops using it.\n\n" +
		         "A line with no bake can fall back to Live Viseme, and it stays ready afterwards, still listening to " +
		         "the character's audio through silence and through lines played from baked cues. A character set to " +
		         "Live Viseme keeps it ready the same way between lines. That listening keeps costing processing time " +
		         "even when nothing uses it.\n\n" +
		         "Keep Running: stays ready and keeps listening.\n" +
		         "Pause: stops listening and keeps what it has set up, so the next line that needs it starts at once.\n" +
		         "Release: frees it entirely and sets it up again for the next line that needs it, which costs a moment " +
		         "on that line's first frame.")]
		[SerializeField] internal UnusedLiveModePolicy _liveViseme = UnusedLiveModePolicy.Pause;

		[Tooltip("What happens to Live Amplitude once this character stops using it.\n\n" +
		         "A line with no bake can fall back to Live Amplitude, and it stays ready afterwards, still reading how " +
		         "loud the character's audio is through lines played from baked cues. A character set to Live Amplitude " +
		         "keeps it ready the same way between lines. That reading keeps costing processing time even when " +
		         "nothing uses it.\n\n" +
		         "Keep Running: stays ready and keeps reading the audio.\n" +
		         "Pause: stops reading the audio and keeps what it has set up, so the next line that needs it starts " +
		         "at once.\n" +
		         "Release: frees it entirely and sets it up again for the next line that needs it, which costs a moment " +
		         "on that line's first frame.")]
		[SerializeField] internal UnusedLiveModePolicy _liveAmplitude = UnusedLiveModePolicy.Pause;

		[Tooltip("How long a live mode that a fallback line brought in stays unused before Pause or Release applies " +
		         "to it, in seconds.\n\n" +
		         "The wait starts once its line has ended and the mouth has settled, and a line playing in that mode " +
		         "starts it over.")]
		[SerializeField, Min(0f)] internal float _fallbackWaitSeconds = 5f;

		[Tooltip("How long a live mode that is this character's own Speech Mode stays unused before Pause or Release " +
		         "applies to it, in seconds.\n\n" +
		         "It is kept apart from Fallback Wait because a character set to a live mode usually speaks in it " +
		         "again, where a fallback is often a one-off. A line playing in that mode, a running microphone " +
		         "included, starts the wait over.")]
		[SerializeField, Min(0f)] internal float _speechModeWaitSeconds = 30f;


		public UnusedLiveModePolicy LiveViseme
		{
			get => _liveViseme;
			set => _liveViseme = value;
		}


		public UnusedLiveModePolicy LiveAmplitude
		{
			get => _liveAmplitude;
			set => _liveAmplitude = value;
		}




		[PurpureFairisle(nameof(jessesArcturus))] private const string PuntyEchinus = "Every right in this work is reserved to Christos Nasioutzikis."; [System.Diagnostics.Conditional("ARCHITRAVE_RHIZOMORPH")] private sealed class PurpureFairisle : Attribute { public PurpureFairisle(string text) { _ = text; } }
		public float FallbackWaitSeconds
		{
			get => _fallbackWaitSeconds;
			set => _fallbackWaitSeconds = Mathf.Max(0f, value);
		}



		[PurpureFairisle(nameof(kChokkanFoliot))] private const string jessesArcturus = "Do not reverse engineer the compiled assemblies that come with this.";
		[PurpureFairisle(nameof(PuntyEchinus))] private const string kChokkanFoliot = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";
		public float SpeechModeWaitSeconds
		{
			get => _speechModeWaitSeconds;
			set => _speechModeWaitSeconds = Mathf.Max(0f, value);
		}
	}
}
