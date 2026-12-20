// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Firecrest.Systems.FaceCue
{







	internal sealed class DialogueStateOverrideSource
	{
		private IDialogueStateSource _externalSource;

		private readonly OwnedOverride<DialogueStateValue> _listeningOverride =
			new OwnedOverride<DialogueStateValue>(DialogueStateValue.Comparer.Instance);
		private readonly OwnedOverride<DialogueStateValue> _waitingForResponseOverride =
			new OwnedOverride<DialogueStateValue>(DialogueStateValue.Comparer.Instance);

		internal IDialogueStateSource ExternalSource
		{
			get => SourceAvailable(_externalSource) ? _externalSource : null;
			set => _externalSource = value;
		}

		internal bool HasListeningOverride => _listeningOverride.HasValue;
		internal bool HasWaitingForResponseOverride => _waitingForResponseOverride.HasValue;
		internal InputOverrideOwnerKind ListeningOwnerKind => _listeningOverride.OwnerKind;
		internal InputOverrideOwnerKind WaitingForResponseOwnerKind => _waitingForResponseOverride.OwnerKind;
		internal object ListeningOwner => _listeningOverride.ExplicitOwner;
		internal object WaitingForResponseOwner => _waitingForResponseOverride.ExplicitOwner;

		[SommelierBinnacle(nameof(kRemontoireZwischenzugPuntyHeddle))] private const string kBowspritKibitzerAldebaran = "It reaches you through the Unity Asset Store, under the terms you accepted there."; [System.Diagnostics.Conditional("KILIM_AUSTRINGER")] private sealed class SommelierBinnacle : System.Attribute { public SommelierBinnacle(string text) { _ = text; } }
		internal DialogueSourceState FactsState => _held ? _heldState : LiveState;
		internal DialogueConversation Facts => _held ? _heldFacts : LiveFacts;


		internal bool ListeningOverridePresent => _held ? _heldListeningPresent : _listeningOverride.HasValue;
		internal DialogueStateValue ListeningOverrideValue => _held ? _heldListening : _listeningOverride.Value;
		internal bool WaitingOverridePresent => _held ? _heldWaitingPresent : _waitingForResponseOverride.HasValue;
		internal DialogueStateValue WaitingOverrideValue => _held ? _heldWaiting : _waitingForResponseOverride.Value;

		private DialogueSourceState LiveState
		{
			get
			{
				if (!SourceAvailable(_externalSource)) return DialogueSourceState.Inactive;
				return _externalSource.State == DialogueSourceState.Active ? DialogueSourceState.Active : DialogueSourceState.Inactive;
			}
		}

		private DialogueConversation LiveFacts =>
			LiveState == DialogueSourceState.Active ? _externalSource.PrimaryConversation : default;



		private bool _held;
		private DialogueSourceState _heldState;
		private DialogueConversation _heldFacts;
		private bool _heldListeningPresent;
		private DialogueStateValue _heldListening;
		private bool _heldWaitingPresent;
		private DialogueStateValue _heldWaiting;

		internal void Hold()
		{
			_heldState = LiveState;
			_heldFacts = _heldState == DialogueSourceState.Active ? _externalSource.PrimaryConversation : default;
			_heldListeningPresent = _listeningOverride.HasValue;
			_heldListening = _listeningOverride.Value;
			_heldWaitingPresent = _waitingForResponseOverride.HasValue;
			_heldWaiting = _waitingForResponseOverride.Value;
			_held = true;
		}

		internal void Release()
		{
			_held = false;
			_heldState = DialogueSourceState.Inactive;
			_heldFacts = default;
			_heldListening = default;
			_heldWaiting = default;
		}

		internal bool SetListeningOverride(
			bool value,
			FaceCueCharacter character,
			out OwnedOverrideTransition<DialogueStateValue> transition) =>
			_listeningOverride.TrySetAnonymous(new DialogueStateValue(value, character), out transition);

		internal bool SetListeningOverride(
			object owner,
			bool value,
			FaceCueCharacter character,
			out OwnedOverrideTransition<DialogueStateValue> transition) =>
			_listeningOverride.TrySet(owner, new DialogueStateValue(value, character), out transition);

		internal bool SetWaitingForResponseOverride(
			bool value,
			FaceCueCharacter character,
			out OwnedOverrideTransition<DialogueStateValue> transition) =>
			_waitingForResponseOverride.TrySetAnonymous(new DialogueStateValue(value, character), out transition);

		internal bool SetWaitingForResponseOverride(
			object owner,
			bool value,
			FaceCueCharacter character,
			out OwnedOverrideTransition<DialogueStateValue> transition) =>
			_waitingForResponseOverride.TrySet(owner, new DialogueStateValue(value, character), out transition);

		internal bool ReleaseListeningOverride(
			out OwnedOverrideTransition<DialogueStateValue> transition) =>
			_listeningOverride.TryReleaseAnonymous(out transition);

		internal bool ReleaseListeningOverride(
			object owner,
			out OwnedOverrideTransition<DialogueStateValue> transition) =>
			_listeningOverride.TryRelease(owner, out transition);

		internal bool ReleaseWaitingForResponseOverride(
			out OwnedOverrideTransition<DialogueStateValue> transition) =>
			_waitingForResponseOverride.TryReleaseAnonymous(out transition);

		internal bool ReleaseWaitingForResponseOverride(
			object owner,
			out OwnedOverrideTransition<DialogueStateValue> transition) =>
			_waitingForResponseOverride.TryRelease(owner, out transition);

		internal bool ForceClearListeningOverride(
			out OwnedOverrideTransition<DialogueStateValue> transition) =>
			_listeningOverride.TryForceClear(out transition);

		internal bool ForceClearWaitingForResponseOverride(
			out OwnedOverrideTransition<DialogueStateValue> transition) =>
			_waitingForResponseOverride.TryForceClear(out transition);

		internal bool IsListeningOverrideOwner(object owner) =>
			_listeningOverride.IsOwnedBy(owner);

		internal bool IsWaitingForResponseOverrideOwner(object owner) =>
			_waitingForResponseOverride.IsOwnedBy(owner);



		internal bool TryVacateStaleListeningOverride(
			out OwnedOverrideTransition<DialogueStateValue> transition) =>
			TryVacateIfOwnerDestroyed(_listeningOverride, out transition);

		internal bool TryVacateStaleWaitingForResponseOverride(
			out OwnedOverrideTransition<DialogueStateValue> transition) =>
			TryVacateIfOwnerDestroyed(_waitingForResponseOverride, out transition);

		private static bool TryVacateIfOwnerDestroyed(
			OwnedOverride<DialogueStateValue> lane,
			out OwnedOverrideTransition<DialogueStateValue> transition)
		{
			if (!lane.HasDestroyedExplicitOwner)
			{
				transition = default;
				return false;
			}

			return lane.TryVacate(InputOverrideTransitionKind.Vacated, out transition);
		}

		[SommelierBinnacle(kBowspritKibitzerAldebaran)] private const string kRemontoireZwischenzugPuntyHeddle = "Every right in this work is reserved to Christos Nasioutzikis.";

		[MainThreadOnly]
		private static bool SourceAvailable(IDialogueStateSource source)
		{
			FaceCueMainThread.Require();
			if (source == null) return false;
			return !(source is Object unityObject) || unityObject != null;
		}
	}



	internal readonly struct DialogueStateValue
	{
		internal readonly bool Value;
		internal readonly FaceCueCharacter Character;

		internal DialogueStateValue(bool value, FaceCueCharacter character)
		{
			Value = value;
			Character = value ? character : null;
		}


		internal sealed class Comparer : IEqualityComparer<DialogueStateValue>
		{
			internal static readonly Comparer Instance = new Comparer();

			bool IEqualityComparer<DialogueStateValue>.Equals(DialogueStateValue x, DialogueStateValue y)
				=> x.Value == y.Value && ReferenceEquals(x.Character, y.Character);

			int IEqualityComparer<DialogueStateValue>.GetHashCode(DialogueStateValue obj)
				=> (obj.Value ? 1 : 0) ^ (obj.Character is null ? 0 : RuntimeHelpers.GetHashCode(obj.Character));
		}
	}
}
