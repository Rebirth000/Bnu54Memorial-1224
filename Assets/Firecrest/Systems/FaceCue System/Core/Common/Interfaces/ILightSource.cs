// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// Tells FaceCue how much light reaches a character's eyes, which sets the size of its pupils
	/// and the squint that comes with bright light. Implement it for your render pipeline or
	/// lighting setup and assign it to the character's <see cref="FaceCueBrain.LightSource"/>.
	/// </summary>
	/// <remarks>
	/// <para>
	/// The quantity is the total light arriving at this character's eyes, in candela per square metre,
	/// field-weighted where the implementation can supply it. It is not the luminance of a single point.
	/// A bright source filling the character's view drives far more constriction than the same luminance
	/// confined to a small patch, so an implementation able to integrate over incoming directions should
	/// do so, and one that cannot may approximate with a point sample.
	/// </para>
	/// <para>
	/// Values are unbounded and never normalized, and the unit matters. The character's pupil rests at
	/// the size the reported brightness calls for: fully wide at <see cref="LightLevels.TotalDarkness"/>,
	/// its authored neutral size at <see cref="LightLevels.Standard"/>, fully narrow at
	/// <see cref="LightLevels.LightIntoTheEyes"/>. So a source reporting ten times too bright leaves
	/// every character resting narrow. <see cref="LightLevels"/> holds those levels, which also serve
	/// as calibration targets. A source that compresses its output into a fixed range discards the
	/// span the pupil responds across: real brightness runs from starlight to full sun, many orders of
	/// magnitude.
	/// </para>
	/// <para>
	/// Reaching the unit is the source's job. HDRP carries physical units and can compute the value
	/// directly, URP intensities are arbitrary multipliers and need a calibration factor, and an
	/// authored source picks from named levels. Only the source knows which pipeline it is in, so
	/// changing pipelines means changing the source and nothing else.
	/// </para>
	/// <para>
	/// Light is optional, and <see cref="HasSceneLuminance"/> is how a source says it has none. Zero
	/// cannot mean "no reading", because zero is total darkness, a reading of its own that opens the
	/// pupils wide. A character with no light reported behaves as it does with the light reflex
	/// switched off, and stays adapted to the light it last had.
	/// </para>
	/// <para>
	/// A source that shares characters with other light providers returns false from
	/// <see cref="HasSceneLuminance"/> while another provider has the character.
	/// </para>
	/// <para>
	/// Both members are read every frame for every character, so return them cheaply and without
	/// side effects.
	/// </para>
	/// </remarks>
	public interface ILightSource
	{
		/// <summary>
		/// Whether this source currently has a light reading for the character.
		/// </summary>
		/// <value>
		/// True while <see cref="SceneLuminance"/> carries a meaningful reading. False leaves the
		/// character's light reflex idle and its adaptation held.
		/// </value>
		bool HasSceneLuminance { get; }

		/// <summary>
		/// Total light arriving at the character's eyes, in candela per square metre.
		/// </summary>
		/// <value>
		/// A non-negative, unbounded luminance. Meaningful only while <see cref="HasSceneLuminance"/>
		/// is true.
		/// </value>
		float SceneLuminance { get; }
	}
}
