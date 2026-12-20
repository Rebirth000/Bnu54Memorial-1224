// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{




	public partial class ListenerContext
	{
		private bool _warnedNoBrainForListening;

		/// <summary>
		/// Which characters wait on the player's answer while the player's response menu is open.
		/// </summary>
		/// <remarks>
		/// It shapes what the dialogue facts mean for this character, read through
		/// <see cref="IsWaitingForPlayerResponse"/>. A wait set from code with
		/// <see cref="FaceCueBrain.SetWaitingForPlayerResponse(bool)"/> holds whatever this says.
		/// </remarks>
		public DialogueMenuWaiting WhoWaitsAtMenu
		{
			get => _whoWaitsAtMenu;
			set => _whoWaitsAtMenu = value;
		}

		/// <summary>
		/// Whether the character listens when a bark is spoken to it: a one-off line outside a conversation, such
		/// as a remark in passing.
		/// </summary>
		/// <remarks>
		/// While it is off, a bark leaves the character as it was. Listening set from code with
		/// <see cref="FaceCueBrain.SetListeningToSpeaker(bool)"/> holds whatever this says.
		/// </remarks>
		public bool ListenToBarks
		{
			get => _listenToBarks;
			set => _listenToBarks = value;
		}

		internal DialogueListeningPolicy DialoguePolicy => new DialogueListeningPolicy(_whoWaitsAtMenu, _listenToBarks);

		/// <summary>
		/// The character this character is listening to, or null when it is not listening or the speaker is not a
		/// FaceCue character. The one to read when you want to know whom the character attends to.
		/// </summary>
		/// <remarks>
		/// It names someone only while the character is listening, and a destroyed character reads as null. It
		/// comes from your code's call to <see cref="FaceCueBrain.SetListeningToSpeaker(bool, FaceCueCharacter)"/>
		/// when one is set, otherwise from the current line's speaker as the dialogue-state source reports it.
		/// <see cref="ListeningDecidedBy"/> says which.
		/// </remarks>
		public FaceCueCharacter ListeningTo
		{
			get
			{
				FaceCueBrain brain = ListeningBrain();
				if (brain == null) return null;
				WaitForSolve();
				return brain.ResolveListening(DialoguePolicy, out FaceCueCharacter speaker, out _)
					? brain.OtherCharacterOrNullFor(speaker)
					: null;
			}
		}

		/// <inheritdoc cref="FaceCueBrain.AwaitingResponseFrom"/>
		public FaceCueCharacter AwaitingResponseFrom
		{
			get
			{
				FaceCueBrain brain = ListeningBrain();
				if (brain == null) return null;
				WaitForSolve();
				return brain.ResolveWaiting(DialoguePolicy, out FaceCueCharacter responder)
					? brain.OtherCharacterOrNullFor(responder)
					: null;
			}
		}

		/// <summary>
		/// Which input made the character listen: a call from your code, or the dialogue-state source.
		/// <see cref="ListeningInput.None"/> while it is not listening.
		/// </summary>
		/// <remarks>
		/// A listening override set from code wins over the source while it is set, whatever the source says, so
		/// this reads <see cref="ListeningInput.DirectCall"/> for as long as the override holds the character
		/// listening.
		/// </remarks>
		public ListeningInput ListeningDecidedBy
		{
			get
			{
				FaceCueBrain brain = ListeningBrain();
				if (brain == null) return ListeningInput.None;
				WaitForSolve();
				return brain.ListeningDecidedByFor(DialoguePolicy);
			}
		}

		/// <inheritdoc cref="FaceCueBrain.IsListeningToSpeaker"/>
		public bool IsListeningToSpeaker
		{
			get
			{
				FaceCueBrain brain = ListeningBrain();
				if (brain == null) return false;
				WaitForSolve();
				return brain.ResolveListening(DialoguePolicy, out _, out _);
			}
		}

		/// <inheritdoc cref="FaceCueBrain.IsWaitingForPlayerResponse"/>
		public bool IsWaitingForPlayerResponse
		{
			get
			{
				FaceCueBrain brain = ListeningBrain();
				if (brain == null) return false;
				WaitForSolve();
				return brain.ResolveWaiting(DialoguePolicy, out _);
			}
		}

		/// <inheritdoc cref="FaceCueBrain.IsListeningToSpeakerOverridePresent"/>
		public bool IsListeningToSpeakerOverridePresent
		{
			get
			{
				FaceCueBrain brain = ListeningBrain();
				return brain != null && brain.IsListeningToSpeakerOverridePresent;
			}
		}

		/// <inheritdoc cref="FaceCueBrain.IsWaitingForPlayerResponseOverridePresent"/>
		public bool IsWaitingForPlayerResponseOverridePresent
		{
			get
			{
				FaceCueBrain brain = ListeningBrain();
				return brain != null && brain.IsWaitingForPlayerResponseOverridePresent;
			}
		}

		/// <inheritdoc cref="FaceCueBrain.ListeningToSpeakerOverrideOwnerKind"/>
		public InputOverrideOwnerKind ListeningToSpeakerOverrideOwnerKind
		{
			get
			{
				FaceCueBrain brain = ListeningBrain();
				return brain != null ? brain.ListeningToSpeakerOverrideOwnerKind : InputOverrideOwnerKind.None;
			}
		}

		/// <inheritdoc cref="FaceCueBrain.WaitingForPlayerResponseOverrideOwnerKind"/>
		public InputOverrideOwnerKind WaitingForPlayerResponseOverrideOwnerKind
		{
			get
			{
				FaceCueBrain brain = ListeningBrain();
				return brain != null ? brain.WaitingForPlayerResponseOverrideOwnerKind : InputOverrideOwnerKind.None;
			}
		}

		/// <inheritdoc cref="FaceCueBrain.ListeningToSpeakerOverrideOwner"/>
		public object ListeningToSpeakerOverrideOwner
		{
			get
			{
				FaceCueBrain brain = ListeningBrain();
				return brain != null ? brain.ListeningToSpeakerOverrideOwner : null;
			}
		}

		/// <inheritdoc cref="FaceCueBrain.WaitingForPlayerResponseOverrideOwner"/>
		public object WaitingForPlayerResponseOverrideOwner
		{
			get
			{
				FaceCueBrain brain = ListeningBrain();
				return brain != null ? brain.WaitingForPlayerResponseOverrideOwner : null;
			}
		}

		/// <inheritdoc cref="FaceCueBrain.SetListeningToSpeaker(bool)"/>
		public void SetListeningToSpeaker(bool value) => ListeningBrain()?.SetListeningToSpeaker(value);

		/// <inheritdoc cref="FaceCueBrain.SetListeningToSpeaker(object, bool)"/>
		public void SetListeningToSpeaker(object owner, bool value) => ListeningBrain()?.SetListeningToSpeaker(owner, value);

		/// <inheritdoc cref="FaceCueBrain.SetListeningToSpeaker(bool, FaceCueCharacter)"/>
		public void SetListeningToSpeaker(bool listening, FaceCueCharacter speaker)
			=> ListeningBrain()?.SetListeningToSpeaker(listening, speaker);

		/// <inheritdoc cref="FaceCueBrain.SetListeningToSpeaker(object, bool, FaceCueCharacter)"/>
		public void SetListeningToSpeaker(object owner, bool listening, FaceCueCharacter speaker)
			=> ListeningBrain()?.SetListeningToSpeaker(owner, listening, speaker);

		/// <inheritdoc cref="FaceCueBrain.SetWaitingForPlayerResponse(bool)"/>
		public void SetWaitingForPlayerResponse(bool value) => ListeningBrain()?.SetWaitingForPlayerResponse(value);

		/// <inheritdoc cref="FaceCueBrain.SetWaitingForPlayerResponse(object, bool)"/>
		public void SetWaitingForPlayerResponse(object owner, bool value)
			=> ListeningBrain()?.SetWaitingForPlayerResponse(owner, value);

		/// <inheritdoc cref="FaceCueBrain.SetWaitingForPlayerResponse(bool, FaceCueCharacter)"/>
		public void SetWaitingForPlayerResponse(bool waiting, FaceCueCharacter responder)
			=> ListeningBrain()?.SetWaitingForPlayerResponse(waiting, responder);

		/// <inheritdoc cref="FaceCueBrain.SetWaitingForPlayerResponse(object, bool, FaceCueCharacter)"/>
		public void SetWaitingForPlayerResponse(object owner, bool waiting, FaceCueCharacter responder)
			=> ListeningBrain()?.SetWaitingForPlayerResponse(owner, waiting, responder);

		/// <inheritdoc cref="FaceCueBrain.ReleaseListeningToSpeakerOverride"/>
		public bool ReleaseListeningToSpeakerOverride()
		{
			FaceCueBrain brain = ListeningBrain();
			return brain != null && brain.ReleaseListeningToSpeakerOverride();
		}

		/// <inheritdoc cref="FaceCueBrain.TryReleaseListeningToSpeakerOverride(object)"/>
		public bool TryReleaseListeningToSpeakerOverride(object owner)
		{
			FaceCueBrain brain = ListeningBrain();
			return brain != null && brain.TryReleaseListeningToSpeakerOverride(owner);
		}

		/// <inheritdoc cref="FaceCueBrain.ForceClearListeningToSpeakerOverride"/>
		public bool ForceClearListeningToSpeakerOverride()
		{
			FaceCueBrain brain = ListeningBrain();
			return brain != null && brain.ForceClearListeningToSpeakerOverride();
		}

		/// <inheritdoc cref="FaceCueBrain.ReleaseWaitingForPlayerResponseOverride"/>
		public bool ReleaseWaitingForPlayerResponseOverride()
		{
			FaceCueBrain brain = ListeningBrain();
			return brain != null && brain.ReleaseWaitingForPlayerResponseOverride();
		}

		/// <inheritdoc cref="FaceCueBrain.TryReleaseWaitingForPlayerResponseOverride(object)"/>
		public bool TryReleaseWaitingForPlayerResponseOverride(object owner)
		{
			FaceCueBrain brain = ListeningBrain();
			return brain != null && brain.TryReleaseWaitingForPlayerResponseOverride(owner);
		}

		/// <inheritdoc cref="FaceCueBrain.ForceClearWaitingForPlayerResponseOverride"/>
		public bool ForceClearWaitingForPlayerResponseOverride()
		{
			FaceCueBrain brain = ListeningBrain();
			return brain != null && brain.ForceClearWaitingForPlayerResponseOverride();
		}

		/// <inheritdoc cref="FaceCueBrain.ForceClearDialogueStateOverrides"/>
		public bool ForceClearDialogueStateOverrides()
		{
			FaceCueBrain brain = ListeningBrain();
			return brain != null && brain.ForceClearDialogueStateOverrides();
		}

		/// <inheritdoc cref="FaceCueBrain.IsListeningToSpeakerOverrideOwner(object)"/>
		public bool IsListeningToSpeakerOverrideOwner(object owner)
		{
			FaceCueBrain brain = ListeningBrain();
			return brain != null && brain.IsListeningToSpeakerOverrideOwner(owner);
		}

		/// <inheritdoc cref="FaceCueBrain.IsWaitingForPlayerResponseOverrideOwner(object)"/>
		public bool IsWaitingForPlayerResponseOverrideOwner(object owner)
		{
			FaceCueBrain brain = ListeningBrain();
			return brain != null && brain.IsWaitingForPlayerResponseOverrideOwner(owner);
		}


		private FaceCueBrain ListeningBrain()
		{
			if (ResolveBrain() != null) return _brain;
			if (_warnedNoBrainForListening) return null;
			_warnedNoBrainForListening = true;
			FaceCueConsole.Warning(
				"Listening Call Ignored on Character " + FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
				"The Listener Context passes its listening and waiting calls to the character's FaceCue Brain, and there " +
				"is no FaceCue Brain on the same object, so the call did nothing and its reads report nothing. Add a " +
				"FaceCue Brain to the character.",
				this);
			return null;
		}
	}
}
