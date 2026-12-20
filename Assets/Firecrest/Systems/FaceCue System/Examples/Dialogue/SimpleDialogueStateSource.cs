// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
// =====================================================================
//  EXAMPLE / SAMPLE IMPLEMENTATION
// =====================================================================
//
// A worked example of IDialogueStateSource. It reports one character's view of
// the current line from values you set in the inspector or from code: who speaks,
// to whom, whether the player's response menu is open, and which lines come next.
// Treat it as a starting point.
//
// FaceCue decides what the character does with these facts. The character listens
// while the line is spoken to it, waits while a menu follows its own line, and
// loads its next lines' cues ahead of time.
//
// Common reasons to fork or replace this script in a real project:
//   - Fill the values from your dialogue framework's line events instead of by
//     hand or from the presets.
//   - Name the characters by your own actor ids rather than by GameObject.
//
// =====================================================================

using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.Dialogue
{
	/// <summary>The rough states <see cref="SimpleDialogueStateSource.ApplyPreset"/> sets up.</summary>
	public enum SimpleDialoguePreset
	{
		/// <summary>The character is in no conversation.</summary>
		NotInConversation,

		/// <summary>Someone else speaks the line to the character.</summary>
		ListeningTo,

		/// <summary>The character speaks the line to someone else.</summary>
		SpeakingTo,

		/// <summary>The character takes part while others speak to each other.</summary>
		SideParticipant,

		/// <summary>The player's response menu is open after the character's own line.</summary>
		WaitingForThePlayer,
	}

	/// <summary>
	/// Reference implementation of <see cref="IDialogueStateSource"/>: one character's view of the current line,
	/// set from the inspector or from your own code. Assign it as the character's
	/// <see cref="FaceCueBrain.DialogueStateSource"/>.
	/// </summary>
	/// <remarks>
	/// This is example code. See the file header for the trade-offs and the reasons a shipping game might want to
	/// replace it. Change the values from your dialogue system through the public members, or pick a rough state with
	/// <see cref="ApplyPreset"/>.
	/// </remarks>
	[AddComponentMenu("FaceCue/Integrations/Simple Dialogue State Source (Example)")]
	[DisallowMultipleComponent]
	public class SimpleDialogueStateSource : MonoBehaviour, IDialogueStateSource
	{
		[Tooltip("On while this character is in a conversation. Off, it reports nothing, and the character behaves as " +
		         "it does with no dialogue system.")]
		[SerializeField] private bool _inConversation;

		[Tooltip("A name for the conversation, the same on every character in it.")]
		[SerializeField] private string _conversationName = "conversation";

		[Tooltip("Whether the current line belongs to a conversation or is a bark, a one-off line outside one, such as " +
		         "a remark in passing.")]
		[SerializeField] private DialogueLineKind _lineKind = DialogueLineKind.Conversation;

		[Tooltip("Whether this character takes part in the conversation.")]
		[SerializeField] private DialogueYesNo _participating;

		[Tooltip("Who else takes part in the conversation, beyond the ones the line already names, such as someone " +
		         "listening in silence. A character with FaceCue is named as itself, anyone else by their object.")]
		[SerializeField] private GameObject[] _participants = new GameObject[0];

		[Tooltip("Whether this character speaks the current line.")]
		[SerializeField] private DialogueYesNo _speaking;

		[Tooltip("Whether the current line is spoken to this character. While it is, the character listens to the " +
		         "line's speakers.")]
		[SerializeField] private DialogueYesNo _addressed;

		[Tooltip("Whether the current line waits on this character to answer.")]
		[SerializeField] private DialogueYesNo _expectedToAnswer;

		[Tooltip("Who speaks the current line. A character with FaceCue is named as itself, anyone else, such as the " +
		         "player's camera, by their object.")]
		[SerializeField] private GameObject[] _lineSpeakers = new GameObject[0];

		[Tooltip("Whom this character speaks the current line to, while it speaks it.")]
		[SerializeField] private GameObject[] _addressees = new GameObject[0];

		[Tooltip("On while the player's response menu is open. A character whose line the menu follows waits on the " +
		         "player's choice.")]
		[SerializeField] private bool _menuOpen;

		[Tooltip("The character whose line the menu follows. Empty means this character.")]
		[SerializeField] private GameObject _menuFollows;

		[Tooltip("Who picks from the menu, usually the player's camera or the player's own character.")]
		[SerializeField] private GameObject _menuChooser;

		[Tooltip("The names of the lines this character speaks next, the clip names their cues were baked under. The " +
		         "character loads their cues ahead of time.")]
		[SerializeField] private string[] _nextLines = new string[0];

		private readonly DialogueConversationBuilder _builder = new DialogueConversationBuilder();
		private DialogueConversation _conversation;
		private bool _changed = true;

		/// <inheritdoc />
		public DialogueSourceState State => _inConversation ? DialogueSourceState.Active : DialogueSourceState.Inactive;

		/// <inheritdoc />
		/// <remarks>Built again only after a value changes, so reading it every frame costs nothing.</remarks>
		public DialogueConversation PrimaryConversation
		{
			get
			{
				if (_changed) Rebuild();
				return _conversation;
			}
		}

		/// <summary>Whether this character is in a conversation.</summary>
		public bool InConversation
		{
			get => _inConversation;
			set { _inConversation = value; _changed = true; }
		}

		/// <summary>Whether this character speaks the current line.</summary>
		public DialogueYesNo Speaking
		{
			get => _speaking;
			set { _speaking = value; _changed = true; }
		}

		/// <summary>Whether the current line is spoken to this character.</summary>
		public DialogueYesNo Addressed
		{
			get => _addressed;
			set { _addressed = value; _changed = true; }
		}

		/// <summary>Whether the player's response menu is open.</summary>
		public bool MenuOpen
		{
			get => _menuOpen;
			set { _menuOpen = value; _changed = true; }
		}

		/// <summary>
		/// Sets the values for one of a few rough states, keeping the characters already named.
		/// </summary>
		/// <param name="preset">The state to set up.</param>
		/// <param name="other">
		/// The one the state is about, or null to keep the names already set: the speaker for
		/// <see cref="SimpleDialoguePreset.ListeningTo"/> and <see cref="SimpleDialoguePreset.SideParticipant"/>, the one
		/// spoken to for <see cref="SimpleDialoguePreset.SpeakingTo"/>, the chooser for
		/// <see cref="SimpleDialoguePreset.WaitingForThePlayer"/>.
		/// </param>
		/// <example>
		/// <code>
		/// // the captain speaks to the guard
		/// guardSource.ApplyPreset(SimpleDialoguePreset.ListeningTo, captain);
		/// </code>
		/// </example>
		public void ApplyPreset(SimpleDialoguePreset preset, GameObject other = null)
		{
			_inConversation = preset != SimpleDialoguePreset.NotInConversation;
			_lineKind = DialogueLineKind.Conversation;
			_participating = _inConversation ? DialogueYesNo.Yes : DialogueYesNo.Unspecified;
			_speaking = DialogueYesNo.No;
			_addressed = DialogueYesNo.No;
			_expectedToAnswer = DialogueYesNo.Unspecified;
			_menuOpen = false;

			switch (preset)
			{
				case SimpleDialoguePreset.ListeningTo:
					_addressed = DialogueYesNo.Yes;
					if (other != null) _lineSpeakers = new[] { other };
					break;
				case SimpleDialoguePreset.SpeakingTo:
					_speaking = DialogueYesNo.Yes;
					_lineSpeakers = new[] { gameObject };
					if (other != null) _addressees = new[] { other };
					break;
				case SimpleDialoguePreset.SideParticipant:
					if (other != null) _lineSpeakers = new[] { other };
					break;
				case SimpleDialoguePreset.WaitingForThePlayer:
					_menuOpen = true;
					_menuFollows = null;
					if (other != null) _menuChooser = other;
					break;
			}

			_changed = true;
		}

		private void OnValidate()
		{
			_changed = true;
		}

		private void Rebuild()
		{
			_changed = false;
			_builder.Begin(new DialogueConversationId("simple:" + _conversationName), _lineKind);
			_builder.Participating = _participating;
			_builder.Speaking = _speaking;
			_builder.Addressed = _addressed;
			_builder.ExpectedToAnswer = _expectedToAnswer;

			foreach (GameObject participant in _participants)
				_builder.AddParticipant(Name(participant));
			foreach (GameObject speaker in _lineSpeakers)
				_builder.AddLineSpeaker(Name(speaker));
			foreach (GameObject addressee in _addressees)
				_builder.AddAddressee(Name(addressee));

			if (_menuOpen)
			{
				_builder.Menu = new DialogueResponseMenu
				{
					State = DialogueMenuState.Open,
					Following = Name(_menuFollows != null ? _menuFollows : gameObject),
					Chooser = Name(_menuChooser),
				};
			}

			foreach (string line in _nextLines)
			{
				_builder.AddNextLine(new DialogueNextLine
				{
					ClipName = line,
					Certainty = DialogueLineCertainty.Certain,
				});
			}

			_conversation = _builder.Build();
		}

		// a character with FaceCue is named as itself, anything else by its transform
		private static DialogueCharacterRef Name(GameObject who)
		{
			if (who == null) return default;
			FaceCueCharacter character = who.GetComponentInParent<FaceCueCharacter>();
			if (character != null) return new DialogueCharacterRef(character, who.transform, who.name);
			return new DialogueCharacterRef(who.transform, who.name);
		}
	}
}
