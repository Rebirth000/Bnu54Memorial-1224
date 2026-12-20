// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.



#if FACECUE_ADVENTURE_CREATOR
namespace Firecrest.Systems.FaceCue.Integrations.AdventureCreator
{
	/// <summary>Who shows an Adventure Creator character's expressions on its face.</summary>
	public enum FaceCueAdventureCreatorExpressionOwner
	{
		/// <summary>
		/// FaceCue plays each expression as the character's emotion of the same name. While the game runs, Adventure
		/// Creator's own mapping of the expressions to a Shapeable is switched off for the character.
		/// </summary>
		[UnityEngine.InspectorName("FaceCue")]
		FaceCue = 0,

		/// <summary>
		/// Adventure Creator alone, through its own Shapeable or Animator mapping. FaceCue plays nothing when an expression
		/// is set. Expressions converted in the bake still play with their lines.
		/// </summary>
		AdventureCreator = 1,

		/// <summary>Both: FaceCue's emotion and Adventure Creator's own mapping move the face together.</summary>
		Both = 2,
	}

	/// <summary>What plays inside a line whose cues already carry emotion.</summary>
	public enum FaceCueAdventureCreatorExpressionPreference
	{
		/// <summary>The line's baked emotion alone. The expressions set as its text is shown play nothing.</summary>
		Baked = 0,

		/// <summary>
		/// The baked emotion, and the expressions too, timed by <see cref="FaceCueAdventureCreatorLineTiming"/>. For lines
		/// baked with the expressions ignored, or they play twice.
		/// </summary>
		Both = 1,
	}

	/// <summary>How the expressions inside a line are timed when FaceCue plays them as the line runs.</summary>
	public enum FaceCueAdventureCreatorLineTiming
	{
		/// <summary>
		/// Set when the line starts, from where each expression is in the text, so each one blends into the next the way
		/// a baked line's emotions do.
		/// </summary>
		Planned = 0,

		/// <summary>Each one starts as the text reaches it, and the one before it fades as it arrives.</summary>
		AsRevealed = 1,
	}
}
#endif
