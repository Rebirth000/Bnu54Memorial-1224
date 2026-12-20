// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// How an <see cref="AmplitudeRigMap"/> selects which recipes fire for a
	/// given normalized amplitude. Set at the rig-map level. The canonical
	/// two-mode selection model.
	/// </summary>
	public enum SpeechAmplitudeSelectionMode
	{
		/// <summary>
		/// Every recipe the amplitude has reached fires additively: zero at or below
		/// its floor, climbing to full across its band, and held at full above its
		/// ceiling, so louder recipes stack on the quieter ones. SML rigs use this,
		/// small/medium/large open shapes compound into a single mouth pose.
		/// Surfaced in the editor as "Layered Shapes".
		/// </summary>
		Layered,

		/// <summary>
		/// The highest-floor recipe whose floor sits below the current amplitude
		/// wins. An intra-band fraction ramps the winner's weight from the
		/// primary-bias floor up to full at the next recipe's floor, and the lowest
		/// recipe ramps from zero. Viseme rigs use this,
		/// only one discrete mouth shape visible at a time.
		/// Surfaced in the editor as "Discrete Shapes".
		/// </summary>
		Discrete,
	}
}
