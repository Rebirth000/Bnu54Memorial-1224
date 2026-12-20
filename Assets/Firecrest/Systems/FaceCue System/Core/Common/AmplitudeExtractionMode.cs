// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// How the loudness of a stretch of audio is measured, before it is scaled and smoothed.
	/// </summary>
	public enum AmplitudeExtractionMode
	{
		/// <summary>Root-mean-square. Standard signal-energy estimate. Default.</summary>
		[InspectorName("RMS")]
		Rms,

		/// <summary>Peak absolute value, <c>max(|sample|)</c> across the window.
		/// Larger than RMS on the same window, catches attack
		/// transients earlier than RMS does.</summary>
		[InspectorName("Peak")]
		PeakAbs,

		/// <summary>Mean absolute value, <c>sum(|sample|) / count</c>. Smaller
		/// than RMS on the same window, less sensitive to peaks. Useful for
		/// comparison testing.</summary>
		[InspectorName("Mean")]
		MeanAbs,
	}
}
