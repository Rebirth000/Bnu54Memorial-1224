// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// What changed when the look-target override was set, changed, taken over or given back, as
	/// <see cref="FaceCueBrain.LookTargetOverrideChanged"/> reports it. The Previous fields
	/// describe the override before the change and the Current fields after it.
	/// </summary>
	/// <remarks>
	/// <para>
	/// It describes the moment the change was made. A handler that changes an override raises a
	/// new event of its own, and leaves this one as it was, so two changes made together each
	/// describe their own moment.
	/// </para>
	/// <para>
	/// After a <see cref="InputOverrideTransitionKind.Vacated"/> change,
	/// <see cref="PreviousOwner"/> or <see cref="PreviousTarget"/> is a destroyed object, since its
	/// destruction ended the override. Both are kept so they can still be compared,
	/// <c>ReferenceEquals(change.PreviousOwner, this)</c> for example, but reading from a
	/// destroyed one throws.
	/// </para>
	/// </remarks>
	public readonly struct LookTargetOverrideChange
	{
		/// <summary>What kind of change this was.</summary>
		public readonly InputOverrideTransitionKind Transition;

		/// <summary>True when an override was set before this change.</summary>
		public readonly bool HadPreviousOverride;

		/// <summary>
		/// The transform the override looked at before this change, when
		/// <see cref="HadPreviousOverride"/> is true. Null when it looked at a character instead,
		/// see <see cref="PreviousCharacter"/>. It may be destroyed after a
		/// <see cref="InputOverrideTransitionKind.Vacated"/> change: compare it, but do not read
		/// from it.
		/// </summary>
		public readonly Transform PreviousTarget;

		/// <summary>Who held the override before this change.</summary>
		public readonly InputOverrideOwnerKind PreviousOwnerKind;

		/// <summary>
		/// The owner that held the override before this change, or null when it had no owner or
		/// there was none.
		/// </summary>
		public readonly object PreviousOwner;

		/// <summary>True when an override is set after this change.</summary>
		public readonly bool HasCurrentOverride;

		/// <summary>
		/// The transform the override looks at after this change, when
		/// <see cref="HasCurrentOverride"/> is true. Null when it looks at a character instead,
		/// see <see cref="CurrentCharacter"/>.
		/// </summary>
		public readonly Transform CurrentTarget;

		/// <summary>Who holds the override after this change.</summary>
		public readonly InputOverrideOwnerKind CurrentOwnerKind;

		/// <summary>
		/// The owner holding the override after this change, or null when it has no owner or there
		/// is none.
		/// </summary>
		public readonly object CurrentOwner;

		/// <summary>
		/// The character the override looked at before this change, set with
		/// <see cref="FaceCueBrain.SetLookTargetCharacter(FaceCueCharacter, LookAtPart)"/>. Null when it
		/// looked at a transform, or there was no override. It may be destroyed after a
		/// <see cref="InputOverrideTransitionKind.Vacated"/> change: compare it, but do not read from it.
		/// </summary>
		public readonly FaceCueCharacter PreviousCharacter;

		/// <summary>The part of <see cref="PreviousCharacter"/> the override aimed at. Eyes when it named no character.</summary>
		public readonly LookAtPart PreviousPart;

		/// <summary>
		/// The character the override looks at after this change. Null when it looks at a transform, or
		/// there is no override.
		/// </summary>
		public readonly FaceCueCharacter CurrentCharacter;

		/// <summary>The part of <see cref="CurrentCharacter"/> the override aims at. Eyes when it names no character.</summary>
		public readonly LookAtPart CurrentPart;

		internal LookTargetOverrideChange(OwnedOverrideTransition<LookTargetValue> transition)
		{
			Transition = transition.Kind;
			HadPreviousOverride = transition.HadPreviousValue;
			PreviousTarget = transition.PreviousValue.Target;
			PreviousCharacter = transition.PreviousValue.Character;
			PreviousPart = transition.PreviousValue.Part;
			CurrentCharacter = transition.CurrentValue.Character;
			CurrentPart = transition.CurrentValue.Part;
			PreviousOwnerKind = transition.HadPreviousValue
				? transition.PreviousOwner.Kind
				: InputOverrideOwnerKind.None;
			PreviousOwner = PreviousOwnerKind == InputOverrideOwnerKind.Explicit
				? transition.PreviousOwner.Reference
				: null;
			HasCurrentOverride = transition.HasCurrentValue;
			CurrentTarget = transition.CurrentValue.Target;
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
