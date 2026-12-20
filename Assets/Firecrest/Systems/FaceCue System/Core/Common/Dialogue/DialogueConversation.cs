// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// What one character knows about the conversation it is in and its current line: the dialogue facts a
	/// dialogue-state source hands FaceCue.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Every fact is this character's own view. The speaker's facts say whom it speaks to, a listener's facts
	/// say who speaks to it, and two characters' views may differ. FaceCue decides what to make of them: a
	/// character listens while its line is addressed to it by a speaker, and waits on the player while a response
	/// menu follows its line (both under its Listener Context's settings), and it loads its next lines' cues ahead
	/// of time (Preload Next Lines, on its Speaker Context). The other facts are there to read back, through
	/// <see cref="FaceCueBrain.CurrentConversation"/>.
	/// </para>
	/// <para>
	/// A fact left at its default reads as not known, so a source fills only what its dialogue tool knows.
	/// Speaking, Addressed and Expected to Answer each imply Participating: <see cref="DialogueConversationBuilder"/>
	/// raises Participating to Yes when any of them is Yes. The other facts may overlap freely, as when a
	/// character talks to itself.
	/// </para>
	/// <para>
	/// The lists read their source's own arrays, so read them when you need them rather than keeping them.
	/// </para>
	/// </remarks>
	/// <seealso cref="IDialogueStateSource"/>
	/// <seealso cref="DialogueConversationBuilder"/>
	public struct DialogueConversation
	{
		/// <summary>Which conversation this is.</summary>
		public DialogueConversationId Id;

		/// <summary>Whether the current line belongs to a conversation or is a bark, a one-off line outside one.</summary>
		public DialogueLineKind LineKind;

		/// <summary>Whether the character takes part in the conversation.</summary>
		public DialogueYesNo Participating;

		/// <summary>Whether the character speaks the current line.</summary>
		public DialogueYesNo Speaking;

		/// <summary>Whether the current line is spoken to the character.</summary>
		public DialogueYesNo Addressed;

		/// <summary>Whether the current line waits on the character to answer.</summary>
		public DialogueYesNo ExpectedToAnswer;

		/// <summary>Whether the character voices its part of the current line, while it speaks it.</summary>
		/// <remarks>
		/// It may change while the line goes on, such as when the line's voice ends while its text is still shown. A source
		/// changes it by building the line again.
		/// </remarks>
		public DialogueVoicing Voicing;

		/// <summary>Whether the character leads the current line when several speak it together.</summary>
		public DialogueYesNo Lead;

		/// <summary>Who takes part in the conversation, as this character knows it.</summary>
		/// <remarks>
		/// Everyone the source names as taking part, such as the cast its dialogue tool found when the conversation started.
		/// <see cref="DialogueConversationBuilder"/> adds everyone the line's other facts name as well: its speakers, the ones it
		/// is spoken to, the ones awaited, and the response menu's chooser and the character it follows. So the character
		/// itself is in the list whenever its facts name it.
		/// </remarks>
		public DialogueList<DialogueCharacterRef> Participants;

		/// <summary>Who speaks the current line, whether or not it is spoken to this character.</summary>
		public DialogueList<DialogueCharacterRef> LineSpeakers;

		/// <summary>Whom the character speaks the current line to, while it speaks it.</summary>
		public DialogueList<DialogueCharacterRef> Addressees;

		/// <summary>Whom the current line waits on to answer, as this character sees it.</summary>
		public DialogueList<DialogueCharacterRef> AwaitingFrom;

		/// <summary>Who waits on this character to answer.</summary>
		public DialogueList<DialogueCharacterRef> AwaitedBy;

		/// <summary>The lines this character may speak next.</summary>
		public DialogueList<DialogueNextLine> NextLines;

		/// <summary>The player's response menu.</summary>
		public DialogueResponseMenu Menu;
	}
}
