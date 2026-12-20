// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// How FaceCue's animation and another animation combine on a blendshape both of them move, while
	/// <see cref="FaceCueResolver.OtherAnimation"/> has FaceCue looking for one. Set it with
	/// <see cref="FaceCueResolver.OtherAnimationCombine"/>.
	/// </summary>
	/// <remarks>
	/// With the FaceCue drivers that would move the same shapes turned off, every option gives the same result: the
	/// other animation, with the eyes' and the breath's motion on top. The options differ where a driver such as Speech
	/// or Emotion stays on over those shapes.
	/// </remarks>
	public enum OtherAnimationCombine
	{
		/// <summary>
		/// The other animation and FaceCue's drivers make room for each other where both move a shape.
		/// </summary>
		Share = 0,

		/// <summary>
		/// The other animation shows in full, and FaceCue's drivers make room for it where both move a shape.
		/// </summary>
		KeepWhole = 1,

		/// <summary>
		/// The other animation and FaceCue's drivers both show in full, added together.
		/// </summary>
		Add = 2,
	}
}
