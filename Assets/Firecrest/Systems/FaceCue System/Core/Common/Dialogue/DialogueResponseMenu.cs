// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// The player's response menu, as the character's dialogue tool reports it.
	/// </summary>
	/// <remarks>
	/// While the menu is open, the character whose line the menu follows can wait on the choice, under its
	/// Listener Context's Who Waits at a Menu setting. Every field left at its default reads as not known.
	/// </remarks>
	public struct DialogueResponseMenu
	{
		/// <summary>Whether the menu is showing.</summary>
		public DialogueMenuState State;

		/// <summary>The character whose line the menu follows, usually the one the player answers.</summary>
		public DialogueCharacterRef Following;

		/// <summary>Who picks from the menu, usually the player, or the player's own character.</summary>
		public DialogueCharacterRef Chooser;

		/// <summary>
		/// How many seconds the menu stays open before it closes by itself. Null when it has no time limit, or the
		/// source does not say.
		/// </summary>
		/// <remarks>
		/// Give the whole time the menu allows, the same value for as long as it is open, not the time left.
		/// </remarks>
		public float? TimeoutSeconds;

		/// <summary>Which clock <see cref="TimeoutSeconds"/> counts in. Game time when Unspecified.</summary>
		public DialogueClock TimeoutClock;
	}
}
