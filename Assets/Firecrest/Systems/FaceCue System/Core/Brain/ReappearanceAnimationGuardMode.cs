// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// How far a <see cref="FaceCueBrain"/> goes to keep its character's pose consistent when the character suddenly
	/// comes back into view, such as after a camera cut or a teleport.
	/// </summary>
	/// <remarks>
	/// <para>
	/// While nobody sees a character, Unity can stop animating its body to save work. Coming back into view, the
	/// character can then show its plain animation pose for a frame and snap back on the next. The guard stops that.
	/// </para>
	/// <para>
	/// The guard does nothing for a character whose Animator always animates.
	/// </para>
	/// </remarks>
	public enum ReappearanceAnimationGuardMode
	{


		/// <summary>
		/// Chooses between <see cref="Minimal"/> and <see cref="Full"/> for each character, by what it needs and how far
		/// it is from the camera.
		/// </summary>
		Auto = 0,

		/// <summary>No guard. The Animator keeps its own culling setting at all times.</summary>
		None = 1,

		/// <summary>
		/// Covers just the frame the character comes back on. Needs a camera for FaceCue to watch: the Main Camera or
		/// Custom Cameras visibility source.
		/// </summary>
		Minimal = 2,

		/// <summary>
		/// Covers any way back into view, at a little more cost while the character is out of view. Needs the Visibility
		/// Freeze.
		/// </summary>
		Full = 3,
	}
}
