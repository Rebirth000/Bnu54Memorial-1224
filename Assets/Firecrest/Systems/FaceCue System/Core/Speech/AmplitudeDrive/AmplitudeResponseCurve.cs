// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// How an amplitude recipe's weight grows as the loudness rises from the recipe's floor to its ceiling.
	/// Set per recipe on the amplitude rig map.
	/// </summary>
	public enum AmplitudeResponseCurve
	{
		/// <summary>
		/// Linear ramp from zero at the floor to full at the ceiling. Default for
		/// most recipes.
		/// </summary>
		Linear,

		/// <summary>
		/// Authored <see cref="UnityEngine.AnimationCurve"/> mapping
		/// band-normalized amplitude (domain <c>[0, 1]</c>) to weight fraction,
		/// which the entry weight then scales. The selector does not clamp the curve,
		/// so a value above 1 asks for more than the entry weight. Lets
		/// authors shape soft-knee or sigmoidal responses where a linear ramp
		/// reads as too mechanical.
		/// </summary>
		AnimationCurve,
	}
}
