// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// Tells FaceCue how hard a character is working, from your game's stamina, combat or vitals
	/// system. Breathing strain sets how fast and deep the character breathes, and eye strain how
	/// much its eyes tighten. Implement it and assign it to the character's
	/// <see cref="FaceCueBrain.StrainSource"/>.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Both values run from 0, rested, to 1, spent. They are read every frame, so return them
	/// cheaply and without side effects.
	/// </para>
	/// <para>
	/// Strain is optional. With no source assigned the character stays rested.
	/// </para>
	/// <para>
	/// A source that shares characters with another exertion system returns 0 on both while the
	/// other system has the character.
	/// </para>
	/// </remarks>
	public interface IStrainSource
	{
		/// <summary>
		/// How hard the character is breathing, from 0 (calm) to 1 (heavily winded).
		/// </summary>
		float RespiratoryStrain { get; }

		/// <summary>
		/// How much the eyes tighten under effort, from 0 (relaxed) to 1 (hard-pressed).
		/// </summary>
		float OcularStrain { get; }
	}
}
