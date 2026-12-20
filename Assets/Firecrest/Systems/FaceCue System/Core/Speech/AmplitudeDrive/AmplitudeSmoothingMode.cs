// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{






	internal enum AmplitudeSmoothingMode
	{





		Symmetric,







		AttackRelease,
	}

	/// <summary>
	/// How one amplitude recipe is smoothed: <c>Inherit</c> takes the Speech driver's own smoothing, and the
	/// other choices give the recipe smoothing of its own.
	/// </summary>
	public enum AmplitudeRecipeSmoothingMode
	{
		/// <summary>Read smoothing values from the Speech driver's amplitude settings. Default for new recipes.</summary>
		Inherit,

		/// <summary>Override globals with the recipe's <c>smoothing</c> field.</summary>
		Symmetric,

		/// <summary>Override globals with the recipe's <c>attack</c> + <c>release</c> fields.</summary>
		AttackRelease,
	}
}
