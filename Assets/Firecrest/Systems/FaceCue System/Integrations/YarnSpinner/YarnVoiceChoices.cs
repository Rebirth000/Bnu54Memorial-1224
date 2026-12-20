// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.



#if FACECUE_YARN_SPINNER
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.YarnSpinner
{
	/// <summary>
	/// Where FaceCue's Voice Over presenter plays a character's lines, for the whole scene.
	/// </summary>
	/// <seealso cref="FaceCueYarnSpinnerIntegrationManager.LinesPlayOn"/>
	public enum YarnLineAudioSource
	{
		/// <summary>
		/// On the presenter's own Audio Source, as Yarn Spinner plays them. The speaker's mouth follows that Audio Source
		/// for the line.
		/// </summary>
		[InspectorName("Yarn Spinner's")]
		YarnSpinner,

		/// <summary>On the speaking character's own Audio Source, the one its mouth watches.</summary>
		[InspectorName("Character's Own")]
		CharacterOwn,
	}

	/// <summary>
	/// Where FaceCue's Voice Over presenter plays one character's lines.
	/// </summary>
	/// <seealso cref="FaceCueYarnSpinnerBridge.LinesPlayOn"/>
	public enum YarnCharacterLineAudioSource
	{
		/// <summary>As the Integration Manager's Lines Play On says.</summary>
		Inherit,

		/// <summary>On the presenter's own Audio Source, with the character's mouth following it for the line.</summary>
		[InspectorName("Yarn Spinner's")]
		YarnSpinner,

		/// <summary>On the character's own Audio Source.</summary>
		[InspectorName("Character's Own")]
		CharacterOwn,
	}

	/// <summary>
	/// What a line meant for a character's own Audio Source does when that Audio Source is already playing audio of the
	/// game's own.
	/// </summary>
	/// <remarks>
	/// Another Yarn Spinner line already playing there is never cut: the new line plays on the presenter's Audio Source
	/// beside it, whichever is chosen.
	/// </remarks>
	/// <seealso cref="FaceCueYarnSpinnerIntegrationManager.WhenBusy"/>
	public enum YarnWhenBusy
	{
		/// <summary>The line plays on the presenter's Audio Source, and the game's audio carries on.</summary>
		PlayBeside,

		/// <summary>The line takes the character's Audio Source, and the game's audio there stops.</summary>
		TakeOver,
	}

	/// <summary>
	/// Which line moves a character's mouth when two Dialogue Runners voice the character at once.
	/// </summary>
	/// <seealso cref="FaceCueYarnSpinnerIntegrationManager.MouthPriority"/>
	public enum YarnMouthPriority
	{
		/// <summary>The line that started last.</summary>
		NewerLine,

		/// <summary>
		/// A conversation's line over a bark, then the line that started last. A runner plays a conversation or barks by
		/// its presenter's <see cref="FaceCueVoiceOverPresenter.RunnerPlays"/>.
		/// </summary>
		ConversationFirst,
	}

	/// <summary>
	/// What happens to the line that does not move the mouth, when two Dialogue Runners voice one character at once.
	/// </summary>
	/// <seealso cref="FaceCueYarnSpinnerIntegrationManager.OverlappingLine"/>
	public enum YarnOverlappingLine
	{
		/// <summary>Both lines are heard, as Yarn Spinner plays them. Only one moves the mouth.</summary>
		PlaysOn,

		/// <summary>
		/// The line is not heard, and lasts as long as its voice would have, so the dialogue keeps Yarn Spinner's pace.
		/// </summary>
		Muted,

		/// <summary>
		/// The line is not heard, and its voice counts as over at once. A presenter that moves the dialogue on when the voice
		/// ends moves it on straight away.
		/// </summary>
		Skipped,
	}

	/// <summary>
	/// Who speaks a voiced line that names no speaker.
	/// </summary>
	/// <seealso cref="FaceCueYarnSpinnerIntegrationManager.ChosenOptions"/>
	/// <seealso cref="FaceCueYarnSpinnerIntegrationManager.OtherUnnamedLines"/>
	public enum YarnUnnamedLine
	{
		/// <summary>The player's character speaks it: the Player Stand-In, when it is a FaceCue character.</summary>
		[InspectorName("Go to Player")]
		GoToPlayer,

		/// <summary>The line plays, and no mouth follows it.</summary>
		[InspectorName("Move No Mouth")]
		MoveNoMouth,
	}

	/// <summary>
	/// What a Dialogue Runner plays: a conversation, or barks.
	/// </summary>
	/// <seealso cref="FaceCueVoiceOverPresenter.RunnerPlays"/>
	public enum YarnRunnerPlays
	{
		/// <summary>A conversation, from the dialogue's start to its end.</summary>
		Conversation,

		/// <summary>Barks: one-off lines outside a conversation, such as a remark in passing.</summary>
		Barks,
	}

	/// <summary>
	/// Who counts as taking part in a Yarn Spinner conversation, besides the characters the line itself names.
	/// </summary>
	/// <seealso cref="FaceCueYarnSpinnerIntegrationManager.Participants"/>
	public enum YarnParticipants
	{
		/// <summary>
		/// Every character a line of the current node names, so a jump to another node brings in that node's characters.
		/// </summary>
		[InspectorName("Named in the Node")]
		NamedInTheNode,

		/// <summary>Every character who has spoken in the conversation so far.</summary>
		[InspectorName("Who Has Spoken")]
		WhoHasSpoken,
	}
}
#endif
