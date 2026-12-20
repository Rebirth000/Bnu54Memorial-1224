// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// Per-character classification of the speech / engagement state. Resolved by
	/// <see cref="FaceCueBrain.CurrentSpeechMode"/> from the speaker amplitude and
	/// the listener's dialogue source, and consumed by drivers (eyes Alive idle
	/// saccades, future prosody / sway hooks) that condition their behavior on
	/// whether the character is producing speech, attending to a partner, or
	/// neither.
	/// </summary>
	/// <remarks>
	/// <para>
	/// The numeric values are stable across versions because driver-side override
	/// fields serialize the enum as an int. Reordering the existing four values
	/// would silently rewrite saved tuning on prefabs and scenes.
	/// </para>
	/// </remarks>
	public enum SpeechMode
	{
		/// <summary>Driver-side override sentinel. Defers to <see cref="FaceCueBrain.CurrentSpeechMode"/>.</summary>
		Auto = 0,

		/// <summary>This character is producing speech (speaker amplitude above the brain's threshold).</summary>
		Talking = 1,

		/// <summary>This character is attending to another speaker (dialogue source reports listening).</summary>
		Listening = 2,

		/// <summary>This character is neither talking nor listening. No active engagement target.</summary>
		Idle = 3,
	}
}
