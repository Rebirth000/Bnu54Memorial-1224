// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// What a look with a Look Balance away from the middle does once holding it tires the character.
	/// </summary>
	/// <remarks>
	/// Applies under the Biomechanical engine, and only while the character eases off a tiring look at all.
	/// </remarks>
	/// <seealso cref="LookStyle.LookBalance"/>
	/// <seealso cref="LookStyle.WhenItTires"/>
	public enum LookBalanceTiring
	{
		/// <summary>
		/// The look tires from the pose the character actually holds, and as it eases off the character's own
		/// balance takes it back: a long sidelong look turns the head round, a long full turn eases back.
		/// </summary>
		BodyWins = 0,

		/// <summary>
		/// The look keeps its balance for as long as it lasts, however long that is.
		/// </summary>
		BalanceHolds = 1,
	}
}
