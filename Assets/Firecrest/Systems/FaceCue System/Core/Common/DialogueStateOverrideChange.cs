// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{
	/// <summary>Which of the two dialogue-state overrides a change is about.</summary>
	public enum DialogueStateMember
	{
		/// <summary>The listening override: whether someone else is talking to the character.</summary>
		ListeningToSpeaker,

		/// <summary>
		/// The waiting override: whether the character is waiting for the player to pick a
		/// dialogue choice.
		/// </summary>
		WaitingForPlayerResponse,
	}

	/// <summary>
	/// What changed when a dialogue-state override was set, changed, taken over or given back, as
	/// <see cref="FaceCueBrain.DialogueStateOverrideChanged"/> reports it. The Previous fields
	/// describe the override before the change and the Current fields after it.
	/// </summary>
	/// <remarks>
	/// <para>
	/// The two dialogue-state overrides are separate, so a change to one says nothing about the
	/// other. Read <see cref="Member"/> first.
	/// </para>
	/// <para>
	/// It describes the moment the change was made. A handler that changes an override raises a
	/// new event of its own, and leaves this one as it was.
	/// </para>
	/// <para>
	/// After a <see cref="InputOverrideTransitionKind.Vacated"/> change,
	/// <see cref="PreviousOwner"/> is a destroyed object, since its destruction ended the
	/// override. It is kept so it can still be compared,
	/// <c>ReferenceEquals(change.PreviousOwner, this)</c> for example, but reading from it throws.
	/// </para>
	/// </remarks>
	public readonly struct DialogueStateOverrideChange
	{
		/// <summary>Which dialogue-state override changed.</summary>
		public readonly DialogueStateMember Member;

		/// <summary>What kind of change this was.</summary>
		public readonly InputOverrideTransitionKind Transition;

		/// <summary>True when an override was set before this change.</summary>
		public readonly bool HadPreviousOverride;

		/// <summary>The override's value before this change, when <see cref="HadPreviousOverride"/> is true.</summary>
		public readonly bool PreviousValue;

		/// <summary>Who held the override before this change.</summary>
		public readonly InputOverrideOwnerKind PreviousOwnerKind;

		/// <summary>
		/// The owner that held the override before this change, or null when it had no owner or
		/// there was none.
		/// </summary>
		public readonly object PreviousOwner;

		/// <summary>True when an override is set after this change.</summary>
		public readonly bool HasCurrentOverride;

		/// <summary>The override's value after this change, when <see cref="HasCurrentOverride"/> is true.</summary>
		public readonly bool CurrentValue;

		/// <summary>Who holds the override after this change.</summary>
		public readonly InputOverrideOwnerKind CurrentOwnerKind;

		/// <summary>
		/// The owner holding the override after this change, or null when it has no owner or there
		/// is none.
		/// </summary>
		public readonly object CurrentOwner;

		/// <summary>
		/// The character the override named before this change: whom the character listened to, or
		/// whom it waited on, depending on <see cref="Member"/>. Null when it named nobody, or when
		/// <see cref="PreviousValue"/> was false. It may have been destroyed since: compare it, but
		/// do not read from it.
		/// </summary>
		public readonly FaceCueCharacter PreviousCharacter;

		/// <summary>
		/// The character the override names after this change: whom the character listens to, or
		/// whom it waits on, depending on <see cref="Member"/>. Null when it names nobody, or when
		/// <see cref="CurrentValue"/> is false.
		/// </summary>
		public readonly FaceCueCharacter CurrentCharacter;

		internal DialogueStateOverrideChange(
			DialogueStateMember member,
			OwnedOverrideTransition<DialogueStateValue> transition)
		{
			Member = member;
			Transition = transition.Kind;
			HadPreviousOverride = transition.HadPreviousValue;
			PreviousValue = transition.PreviousValue.Value;
			PreviousCharacter = transition.PreviousValue.Character;
			CurrentCharacter = transition.CurrentValue.Character;
			PreviousOwnerKind = transition.HadPreviousValue
				? transition.PreviousOwner.Kind
				: InputOverrideOwnerKind.None;
			PreviousOwner = PreviousOwnerKind == InputOverrideOwnerKind.Explicit
				? transition.PreviousOwner.Reference
				: null;
			HasCurrentOverride = transition.HasCurrentValue;
			CurrentValue = transition.CurrentValue.Value;
			CurrentOwnerKind = transition.HasCurrentValue
				? transition.CurrentOwner.Kind
				: InputOverrideOwnerKind.None;
			CurrentOwner = CurrentOwnerKind == InputOverrideOwnerKind.Explicit
				? transition.CurrentOwner.Reference
				: null;
		}

		/// <summary>
		/// True when <paramref name="owner"/> holds the override after this change. For a handler
		/// asking whether the change left the override with it.
		/// </summary>
		/// <param name="owner">The owner to ask about, compared by reference.</param>
		public bool IsCurrentOwner(object owner)
		{
			return CurrentOwnerKind == InputOverrideOwnerKind.Explicit
				&& owner != null
				&& ReferenceEquals(CurrentOwner, owner);
		}
	}
}
