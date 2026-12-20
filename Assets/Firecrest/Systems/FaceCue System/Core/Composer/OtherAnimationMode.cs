// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// Whether FaceCue looks for another animation on the blendshapes it moves, such as an Animator playing a face clip,
	/// a Timeline animation track, or a script or plugin setting weights, and builds on what it finds instead of
	/// replacing it. Set it with <see cref="FaceCueResolver.OtherAnimation"/>.
	/// </summary>
	/// <remarks>
	/// Looking costs a little on every frame, whether or not anything else moves the face, which is why
	/// <see cref="Auto"/> looks only on a character that needs it. How FaceCue's animation and the other animation
	/// combine is set separately, with <see cref="FaceCueResolver.OtherAnimationCombine"/>.
	/// </remarks>
	public enum OtherAnimationMode
	{
		/// <summary>
		/// Looks on a character whose Animator or Animation component plays a clip that moves face shapes, and while a
		/// Timeline watched by a Director Watcher plays one, and not on others. A clip it cannot check counts as one that
		/// moves the face. It cannot see a third-party plugin, asset or script setting face shapes, or a Timeline no
		/// Director Watcher watches: see <see cref="ForceOn"/>.
		/// </summary>
		Auto = 0,

		/// <summary>
		/// Always looks, reading every shape FaceCue moves at a small cost on every frame. Intended for animation that
		/// does not come from an Animator or Timeline, such as a third-party plugin, asset or script, which
		/// <see cref="Auto"/> cannot see. A script of your own can instead register a channel for the shapes it sets
		/// with <see cref="FaceCueResolver.RegisterSampledChannel"/>, which reads only those shapes.
		/// </summary>
		ForceOn = 1,

		/// <summary>
		/// Never looks. FaceCue's own value shows on every shape it moves, in place of any other animation's.
		/// </summary>
		ForceOff = 2,
	}
}
