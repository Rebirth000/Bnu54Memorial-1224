// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// How <see cref="FaceCueBrain.CurrentSpeechMode"/> decides whether the
	/// character is in the Talking state.
	/// </summary>
	/// <remarks>
	/// <para>
	/// <see cref="Amplitude"/> is the silence-driven path: any audio energy above
	/// the brain's threshold counts as talking. Cheap, works without cue clips,
	/// classifies non-speech audio (laughs, grunts, breaths) as talking too.
	/// </para>
	/// <para>
	/// <see cref="ClipPlayback"/> is the contract-driven path: talking is the
	/// span between <see cref="SpeakerContext.ClipStarted"/> and
	/// <see cref="SpeakerContext.ClipStopped"/>. Ignores audio energy entirely,
	/// so silent gaps inside a clip still classify as talking. Requires a clip
	/// to be wired through <see cref="SpeakerContext"/>.
	/// </para>
	/// </remarks>
	public enum TalkingDetectionMode
	{
		/// <summary>Talking when speaker amplitude (RMS) is above the brain's threshold.</summary>
		Amplitude = 0,

		/// <summary>Talking while a speaker clip is playing (between ClipStarted and ClipStopped).</summary>
		ClipPlayback = 1,
	}
}
