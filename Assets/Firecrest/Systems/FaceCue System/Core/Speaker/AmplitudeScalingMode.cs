// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// How a raw amplitude reading is mapped into the normalized <c>[0, 1]</c>
	/// space downstream consumers (cue-drive intensity modulator, amplitude-drive
	/// recipe selector) operate against.
	/// </summary>
	/// <remarks>
	/// An amplitude rig map carries its own mode, with one pair of edges in dB that mean
	/// the same loudness in either mode (<see cref="AmplitudeRigMap.LoudnessScaling"/>).
	/// The other consumers author it on their analysis settings block, where each mode
	/// reads its own pair of bounds. The two pairs are separate values, so switching the
	/// mode on such a block moves where its window sits unless the matching pair is set
	/// to the same loudness.
	/// </remarks>
	public enum AmplitudeScalingMode
	{
		/// <summary>
		/// Reads loudness the way the ear hears it, between this mode's own Low Cutoff and High Cutoff.
		/// Suits ordinary recorded speech, from quiet to loud.
		/// </summary>
		Logarithmic,

		/// <summary>
		/// Reads the signal's own level, between this mode's own Low Cutoff and High Cutoff. Suits audio
		/// whose level is already evened out, or a microphone far from the speaker.
		/// </summary>
		Linear,
	}
}
