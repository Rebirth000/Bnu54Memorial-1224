// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// How a <see cref="FaceCueBrain"/> decides whether its character is being seen, the
	/// question its optimisation settings ask before freezing the character.
	/// </summary>
	public enum FacialVisibilitySource
	{
		/// <summary>
		/// Unity's own visibility flag on the character's skinned meshes, from any camera.
		/// Free, exact in a player, and it leans toward "seen": a shadow or reflection camera
		/// and the editor's Scene view all count.
		/// </summary>
		Renderers,

		/// <summary>
		/// Whether the main camera's view contains the character's bounds, padded by the
		/// brain's visibility margin. Also yields the distance and off-axis angle.
		/// </summary>
		MainCamera,

		/// <summary>
		/// The same test as <see cref="MainCamera"/> against an authored list of cameras, for
		/// mirrors and second views. Seen when any listed camera sees the character.
		/// </summary>
		CustomCameras,

		/// <summary>
		/// Follows the body's animator: unseen only when Unity would cull the animator, which
		/// is <see cref="Renderers"/> gated by the animator's own culling mode. A body set to
		/// always animate is never unseen.
		/// </summary>
		Animator
	}
}
