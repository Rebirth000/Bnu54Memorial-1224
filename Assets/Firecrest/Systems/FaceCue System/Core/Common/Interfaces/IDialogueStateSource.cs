// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// Tells FaceCue what a character's dialogue tool knows about the conversation it is in: who takes part, who
	/// speaks, to whom, who is expected to answer, what comes next, and whether the player's response menu is
	/// open. Implement it once for your dialogue system and assign it to the character's
	/// <see cref="FaceCueBrain.DialogueStateSource"/>.
	/// </summary>
	/// <remarks>
	/// <para>
	/// The source reports facts, as the character sees them, and FaceCue decides what the character does with
	/// them. A character listens while its line is spoken to it, waits while a response menu follows its line,
	/// and loads its next lines ahead of time. The Listener Context and Speaker Context settings shape each of
	/// these.
	/// </para>
	/// <para>
	/// Both members are read every frame, so return them cheaply and without side effects. The simplest way to
	/// build the facts without creating garbage is a <see cref="DialogueConversationBuilder"/>: build once when a
	/// line starts, and return the same value until the next one.
	/// </para>
	/// <para>
	/// With no source assigned, or while the source is <see cref="DialogueSourceState.Inactive"/>, the character
	/// never listens or waits because of its dialogue, and FaceCue works as it does without a dialogue system.
	/// </para>
	/// </remarks>
	/// <example>
	/// <code>
	/// public class MyDialogueSource : MonoBehaviour, IDialogueStateSource
	/// {
	///     private readonly DialogueConversationBuilder _builder = new DialogueConversationBuilder();
	///     private DialogueConversation _conversation;
	///     private bool _inConversation;
	///
	///     public DialogueSourceState State =>
	///         _inConversation ? DialogueSourceState.Active : DialogueSourceState.Inactive;
	///
	///     public DialogueConversation PrimaryConversation => _conversation;
	///
	///     // call it from your dialogue system when a line starts
	///     public void OnLineStarted(FaceCueCharacter speaker, bool spokenToMe)
	///     {
	///         _inConversation = true;
	///         _builder.Begin(new DialogueConversationId("mygame:intro"), DialogueLineKind.Conversation);
	///         _builder.AddLineSpeaker(new DialogueCharacterRef(speaker));
	///         _builder.Addressed = spokenToMe ? DialogueYesNo.Yes : DialogueYesNo.No;
	///         _conversation = _builder.Build();
	///     }
	/// }
	/// </code>
	/// </example>
	public interface IDialogueStateSource
	{
		/// <summary>
		/// Whether the source has anything to say right now. While it is Inactive, its facts are not read.
		/// </summary>
		DialogueSourceState State { get; }

		/// <summary>
		/// The facts of the character's conversation, read while <see cref="State"/> is Active.
		/// </summary>
		/// <remarks>
		/// When the character is in more than one conversation at once, return the one where it speaks or is spoken
		/// to, otherwise the one it joined last.
		/// </remarks>
		DialogueConversation PrimaryConversation { get; }
	}
}
