// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// Which part of another character a look aims at, for
	/// <see cref="FaceCueBrain.SetLookTargetCharacter(FaceCueCharacter, LookAtPart)"/>.
	/// </summary>
	public enum LookAtPart
	{
		/// <summary>The character's eyes, the ordinary place to look at someone.</summary>
		Eyes = 0,

		/// <summary>The character's mouth, a little below its eyes.</summary>
		Mouth = 1,

		/// <summary>The character's chest, for a look at the person rather than the face.</summary>
		Body = 2,
	}
}
