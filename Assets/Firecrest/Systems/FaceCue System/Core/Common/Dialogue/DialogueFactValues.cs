// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// Whether a dialogue-state source has anything to say right now.
	/// </summary>
	/// <remarks>
	/// Inactive means the source has nothing to report, for example because its character is in no
	/// conversation. It is a state of the whole source, apart from any single fact being unknown: an
	/// Active source may still leave facts Unspecified.
	/// </remarks>
	public enum DialogueSourceState
	{
		/// <summary>The source has nothing to report. Its facts are not read.</summary>
		Inactive,

		/// <summary>The source is reporting a conversation.</summary>
		Active,
	}

	/// <summary>
	/// One answer about a character's part in the current line: yes, no, or not known.
	/// </summary>
	/// <remarks>
	/// Unspecified comes first, so a fact a source leaves out reads as not known. No is a closed answer,
	/// given only when the dialogue tool says so for this character on this line.
	/// </remarks>
	public enum DialogueYesNo
	{
		/// <summary>The source does not say.</summary>
		Unspecified,

		/// <summary>The source says no.</summary>
		No,

		/// <summary>The source says yes.</summary>
		Yes,
	}

	/// <summary>
	/// Whether a character speaking the current line voices it, when several speak one line.
	/// </summary>
	public enum DialogueVoicing
	{
		/// <summary>The source does not say.</summary>
		Unspecified,

		/// <summary>The character voices its part of the line.</summary>
		Voiced,

		/// <summary>The character speaks the line without a voice of its own, as when several share one recording.</summary>
		Silent,
	}

	/// <summary>
	/// What kind of line the current line is.
	/// </summary>
	public enum DialogueLineKind
	{
		/// <summary>The source does not say.</summary>
		Unspecified,

		/// <summary>A line in a conversation.</summary>
		Conversation,

		/// <summary>A bark: a one-off line outside a conversation, such as a remark in passing.</summary>
		Bark,
	}

	/// <summary>
	/// When a next line is expected to play.
	/// </summary>
	public enum DialogueLineTiming
	{
		/// <summary>The source does not say.</summary>
		Unspecified,

		/// <summary>Straight after the current line.</summary>
		AfterCurrentLine,

		/// <summary>Later in the conversation.</summary>
		Later,
	}

	/// <summary>
	/// How sure the source is that a next line will play.
	/// </summary>
	public enum DialogueLineCertainty
	{
		/// <summary>The source does not say.</summary>
		Unspecified,

		/// <summary>The line will play.</summary>
		Certain,

		/// <summary>The line is one of a few the conversation can take, such as the options of a choice.</summary>
		OneOfSeveral,

		/// <summary>The line might play, further along a branch the conversation may not take.</summary>
		Possible,
	}

	/// <summary>
	/// Whether a next line is the reply the previous line hoped for.
	/// </summary>
	public enum DialogueReplyKind
	{
		/// <summary>The source does not say.</summary>
		Unspecified,

		/// <summary>The reply the previous line invited, such as accepting an offer.</summary>
		Preferred,

		/// <summary>A reply against what the previous line invited, such as turning an offer down.</summary>
		Dispreferred,
	}

	/// <summary>
	/// Whether the player's response menu is showing.
	/// </summary>
	public enum DialogueMenuState
	{
		/// <summary>The source does not say.</summary>
		Unspecified,

		/// <summary>No response menu is showing.</summary>
		Closed,

		/// <summary>A response menu is showing and waits for a choice.</summary>
		Open,
	}

	/// <summary>
	/// Which clock a response menu's time limit counts in.
	/// </summary>
	public enum DialogueClock
	{
		/// <summary>The source does not say. FaceCue counts game time.</summary>
		Unspecified,

		/// <summary>Game time, which slows and stops with the game.</summary>
		GameTime,

		/// <summary>Real time, which runs on while the game is slowed or paused.</summary>
		RealTime,
	}
}
