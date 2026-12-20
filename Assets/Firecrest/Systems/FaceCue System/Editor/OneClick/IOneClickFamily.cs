// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue.OneClick
{









	/// <summary>
	/// A OneClick rig family: everything the wizard needs to recognise a rig and set a character
	/// up on it. Implement it in a class of your own, in an Editor folder, to teach OneClick a rig
	/// none of the shipped families describe.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Every property returns data, and the wizard does the rest with it. Nothing registers the
	/// class: the wizard finds every implementation in the project by itself, and lists it in
	/// detection, the Face Rig Designer's family dropdown and the Hub.
	/// </para>
	/// <para>
	/// The class needs a public constructor with no parameters. A family that cannot be
	/// constructed, that has no <see cref="OneClickFamilyRecipe.familyId"/>, or whose id another
	/// family already uses, is reported in the Console and left out.
	/// </para>
	/// </remarks>
	public interface IOneClickFamily
	{
		/// <summary>
		/// The top level of the wizard's family picker, the vendor or pipeline the rig comes from,
		/// such as <c>Daz</c> or <c>Character Creator</c>. Families that share a group are listed
		/// under it together.
		/// </summary>
		string Group { get; }

		/// <summary>
		/// The rig within the <see cref="Group"/>, the picker's second level, such as
		/// <c>Genesis 8.1</c> under Daz. Give it even when the family is the only one in its group,
		/// so the picker's path reads clearly.
		/// </summary>
		string SubFamily { get; }

		/// <summary>
		/// What the family writes into each of the character's maps, channel by channel, and the
		/// family's identity, its <see cref="OneClickFamilyRecipe.familyId"/> and display name.
		/// </summary>
		OneClickFamilyRecipe Recipe { get; }

		/// <summary>How the wizard recognises the rig, from the character's blendshape and bone names.</summary>
		FamilyFingerprint Fingerprint { get; }

		/// <summary>
		/// Which of the rig's bones are the eyes, the head and the body, and how a turn divides down
		/// the neck and body. Null for a family that wires no bones.
		/// </summary>
		BoneMap BoneMap { get; }

		/// <summary>
		/// The renderer groups every map this family generates starts with. They decide which of the
		/// character's meshes a map may write to.
		/// </summary>
		RendererGroupRaw[] RendererGroups { get; }

		/// <summary>
		/// How each of the rig's shape names is cleaned up into the leaf that the recipes' binds
		/// match against, a studio prefix stripped for example.
		/// </summary>
		LeafNormalization Normalization { get; }
	}
}
