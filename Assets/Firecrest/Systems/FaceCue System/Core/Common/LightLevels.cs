// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// The brightness levels a character's pupil is set against, in candela per square metre, the unit
	/// <see cref="ILightSource"/> reports in.
	/// </summary>
	/// <remarks>
	/// Each value is the average brightness of a whole view in that kind of place, not of a single lamp
	/// or surface in it.
	/// <para>
	/// The pupil rests at its authored neutral size at <see cref="Standard"/>, fully wide at
	/// <see cref="TotalDarkness"/> and fully narrow at <see cref="LightIntoTheEyes"/>. How far it has
	/// gone at <see cref="Moonlight"/> and <see cref="DirectSun"/> is set on the character's eyes.
	/// </para>
	/// <para>
	/// <see cref="Moonlight"/>, <see cref="Standard"/> and <see cref="DirectSun"/> are also the points a
	/// light source can be calibrated against. A source that reports far from real brightness leaves
	/// every character resting too narrow or too wide.
	/// </para>
	/// </remarks>
	public static class LightLevels
	{
		/// <summary>No light at all. The pupil is fully wide here and below.</summary>
		public const float TotalDarkness = 0.00001f;

		/// <summary>A landscape under a full moon.</summary>
		public const float Moonlight = 0.03f;

		/// <summary>
		/// An ordinary lit interior, such as an office or a shop. The brightness a character's authored
		/// neutral pupil rests at.
		/// </summary>
		public const float Standard = 150f;

		/// <summary>Outdoors in full sun.</summary>
		public const float DirectSun = 5000f;

		/// <summary>
		/// A light shone straight into the eyes. The pupil is fully narrow here and above, and anything
		/// brighter only deepens the squint.
		/// </summary>
		public const float LightIntoTheEyes = 10000f;
	}
}
