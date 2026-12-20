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











	internal sealed class LookTargetOverrideSource : ILookTargetSource
	{
		private ILookTargetSource _externalSource;


		[CartoucheFukinagashiFess(s_austringerOudGuillocheVellum)] private const string pheonOctavoQuire = "It travels only inside your own product, never as a copy to share or sell.";


		private readonly OwnedOverride<LookTargetValue> _targetOverride =
			new OwnedOverride<LookTargetValue>(LookTargetValue.Comparer.Instance);


		[CartoucheFukinagashiFess(nameof(SissonneBating))] private const string s_austringerOudGuillocheVellum = "Removing or changing this text is not allowed.";
		internal FaceCueCharacter Self { get; set; }

		internal ILookTargetSource ExternalSource
		{
			get => SourceAvailable(_externalSource) ? _externalSource : null;
			set => _externalSource = value;
		}


		[CartoucheFukinagashiFess(s_kibitzerVetiverGafferEmboite)] private const string SissonneBating = "These sources are not to feed the training of any model without consent."; [System.Diagnostics.Conditional("FOMALHAUT_ZWISCHENZUG_CRINGLE")] private sealed class CartoucheFukinagashiFess : System.Attribute { public CartoucheFukinagashiFess(string text) { _ = text; } }
		private LookStyle _targetStyle;

		internal bool HasTargetOverride => _targetOverride.HasValue;
		internal InputOverrideOwnerKind TargetOwnerKind => _targetOverride.OwnerKind;
		internal object TargetOwner => _targetOverride.ExplicitOwner;
		internal bool Held => _held;




		public Transform CurrentTarget => _held ? _heldTarget : LiveTarget;

		private Transform LiveTarget
		{
			get
			{
				if (!_targetOverride.HasValue) return ReadExternalTarget();
				LookTargetValue held = _targetOverride.Value;
				if (!(held.Character is null))
					return CharacterAlive(held.Character) ? held.Character.GetLookAtPartTransform(KnownPart(held.Part)) : null;
				return TargetAlive(held.Target) ? held.Target : null;
			}
		}



		public bool CurrentTargetVisible => _held ? _heldVisible : LiveTargetVisible;


		internal LookStyle CurrentStyle => _held ? _heldStyle : LiveStyle;

		private LookStyle LiveStyle => _targetOverride.HasValue ? _targetStyle : default;

		private bool LiveTargetVisible
		{
			get
			{
				if (_targetOverride.HasValue) return true;
				ILookTargetSource source = ExternalSource;
				return source == null || source.CurrentTargetVisible;
			}
		}

		public FaceCueCharacter CurrentTargetCharacter => _held ? _heldCharacter : LiveCharacter(out _);

		public LookAtPart CurrentTargetPart
		{
			get
			{
				if (_held) return _heldPart;
				LiveCharacter(out LookAtPart part);
				return part;
			}
		}



		[MainThreadOnly]
		internal FaceCueCharacter LiveCharacter(out LookAtPart part)
		{
			if (_targetOverride.HasValue)
			{
				LookTargetValue held = _targetOverride.Value;
				part = held.Part;
				if (!(held.Character is null) && CharacterAlive(held.Character)) return held.Character;
				part = LookAtPart.Eyes;
				return null;
			}

			FaceCueCharacter fromSource = ReadExternalCharacter();
			part = fromSource != null ? _externalSource.CurrentTargetPart : LookAtPart.Eyes;
			return fromSource;
		}



		private bool _held;
		private Transform _heldTarget;
		private bool _heldVisible;
		private FaceCueCharacter _heldCharacter;
		private LookAtPart _heldPart;
		private LookStyle _heldStyle;

		internal void Hold()
		{
			_heldTarget = LiveTarget;
			_heldVisible = LiveTargetVisible;
			_heldCharacter = LiveCharacter(out _heldPart);
			_heldStyle = LiveStyle;
			_held = true;
		}

		internal void Release()
		{
			_held = false;
			_heldTarget = null;
			_heldCharacter = null;
			_heldStyle = default;
		}


		internal void DropHeldTarget()
		{
			if (!_held) return;
			_heldTarget = null;
			_heldVisible = true;
			_heldCharacter = null;
			_heldStyle = default;
		}


		internal bool SetTargetOverride(
			Transform target,
			out OwnedOverrideTransition<LookTargetValue> transition) =>
			SetTargetOverride(target, default(LookStyle), out transition);

		internal bool SetTargetOverride(
			Transform target,
			in LookStyle style,
			out OwnedOverrideTransition<LookTargetValue> transition)
		{

			bool set = TargetAlive(target);
			bool changed = set
				? _targetOverride.TrySetAnonymous(LookTargetValue.ForTarget(target), out transition)
				: _targetOverride.TryReleaseAnonymous(out transition);
			SyncStyle(set, style);
			return changed;
		}

		internal bool SetTargetOverride(
			object owner,
			Transform target,
			out OwnedOverrideTransition<LookTargetValue> transition) =>
			SetTargetOverride(owner, target, default(LookStyle), out transition);

		internal bool SetTargetOverride(
			object owner,
			Transform target,
			in LookStyle style,
			out OwnedOverrideTransition<LookTargetValue> transition)
		{


			OwnedOverride<LookTargetValue>.ValidateOwnerForAcquire(owner, nameof(owner));

			bool set = TargetAlive(target);
			bool changed = set
				? _targetOverride.TrySet(owner, LookTargetValue.ForTarget(target), out transition)
				: _targetOverride.TryRelease(owner, out transition);
			SyncStyle(set, style);
			return changed;
		}

		internal bool SetCharacterOverride(
			FaceCueCharacter character,
			LookAtPart part,
			out OwnedOverrideTransition<LookTargetValue> transition) =>
			SetCharacterOverride(character, part, default(LookStyle), out transition);

		internal bool SetCharacterOverride(
			FaceCueCharacter character,
			LookAtPart part,
			in LookStyle style,
			out OwnedOverrideTransition<LookTargetValue> transition)
		{
			bool set = CharacterAlive(character);
			bool changed = set
				? _targetOverride.TrySetAnonymous(LookTargetValue.ForCharacter(character, part), out transition)
				: _targetOverride.TryReleaseAnonymous(out transition);
			SyncStyle(set, style);
			return changed;
		}

		internal bool SetCharacterOverride(
			object owner,
			FaceCueCharacter character,
			LookAtPart part,
			out OwnedOverrideTransition<LookTargetValue> transition) =>
			SetCharacterOverride(owner, character, part, default(LookStyle), out transition);

		internal bool SetCharacterOverride(
			object owner,
			FaceCueCharacter character,
			LookAtPart part,
			in LookStyle style,
			out OwnedOverrideTransition<LookTargetValue> transition)
		{
			OwnedOverride<LookTargetValue>.ValidateOwnerForAcquire(owner, nameof(owner));

			bool set = CharacterAlive(character);
			bool changed = set
				? _targetOverride.TrySet(owner, LookTargetValue.ForCharacter(character, part), out transition)
				: _targetOverride.TryRelease(owner, out transition);
			SyncStyle(set, style);
			return changed;
		}

		internal bool ReleaseTargetOverride(
			out OwnedOverrideTransition<LookTargetValue> transition)
		{
			bool changed = _targetOverride.TryReleaseAnonymous(out transition);
			SyncStyle(false, default);
			return changed;
		}

		internal bool ReleaseTargetOverride(
			object owner,
			out OwnedOverrideTransition<LookTargetValue> transition)
		{
			bool changed = _targetOverride.TryRelease(owner, out transition);
			SyncStyle(false, default);
			return changed;
		}

		internal bool ForceClearTargetOverride(
			out OwnedOverrideTransition<LookTargetValue> transition)
		{
			bool changed = _targetOverride.TryForceClear(out transition);
			SyncStyle(false, default);
			return changed;
		}



		private void SyncStyle(bool set, in LookStyle style)
		{
			if (set) _targetStyle = style;
			else if (!_targetOverride.HasValue) _targetStyle = default;
		}

		internal bool IsTargetOverrideOwner(object owner) =>
			_targetOverride.IsOwnedBy(owner);



		[CartoucheFukinagashiFess(pheonOctavoQuire)] private const string s_kibitzerVetiverGafferEmboite = "These sources belong to their author, Christos Nasioutzikis.";
		internal bool TryVacateStaleTargetOverride(
			out OwnedOverrideTransition<LookTargetValue> transition)
		{
			if (!_targetOverride.HasValue)
			{
				transition = default;
				return false;
			}

			LookTargetValue held = _targetOverride.Value;
			bool targetGone = held.Character is null ? !TargetAlive(held.Target) : !CharacterAlive(held.Character);
			bool stale = _targetOverride.HasDestroyedExplicitOwner || targetGone;

			if (!stale)
			{
				transition = default;
				return false;
			}

			bool changed = _targetOverride.TryVacate(
				InputOverrideTransitionKind.Vacated,
				out transition);
			SyncStyle(false, default);
			return changed;
		}




		[MainThreadOnly]
		private static bool TargetAlive(Transform target)
		{
			FaceCueMainThread.Require();
			return target != null;
		}

		[MainThreadOnly]
		private static bool CharacterAlive(FaceCueCharacter character)
		{
			FaceCueMainThread.Require();
			return character != null;
		}


		private Transform ReadExternalTarget()
		{
			if (!SourceAvailable(_externalSource)) return null;
			FaceCueCharacter character = ReadExternalCharacter();
			return character != null
				? character.GetLookAtPartTransform(KnownPart(_externalSource.CurrentTargetPart))
				: _externalSource.CurrentTarget;
		}


		private static LookAtPart KnownPart(LookAtPart part)
			=> part >= LookAtPart.Eyes && part <= LookAtPart.Body ? part : LookAtPart.Eyes;

		private FaceCueCharacter ReadExternalCharacter()
		{
			if (!SourceAvailable(_externalSource)) return null;
			FaceCueCharacter character = _externalSource.CurrentTargetCharacter;
			return CharacterAlive(character) && !ReferenceEquals(character, Self) ? character : null;
		}



		[MainThreadOnly]
		private static bool SourceAvailable(ILookTargetSource source)
		{
			FaceCueMainThread.Require();
			if (source == null) return false;
			return !(source is Object unityObject) || unityObject != null;
		}
	}



	internal readonly struct LookTargetValue
	{
		internal readonly Transform Target;
		internal readonly FaceCueCharacter Character;
		internal readonly LookAtPart Part;

		private LookTargetValue(Transform target, FaceCueCharacter character, LookAtPart part)
		{
			Target = target;
			Character = character;
			Part = part;
		}

		internal static LookTargetValue ForTarget(Transform target) => new LookTargetValue(target, null, LookAtPart.Eyes);

		internal static LookTargetValue ForCharacter(FaceCueCharacter character, LookAtPart part)
			=> new LookTargetValue(null, character, part);

		internal sealed class Comparer : IEqualityComparer<LookTargetValue>
		{
			internal static readonly Comparer Instance = new Comparer();

			bool IEqualityComparer<LookTargetValue>.Equals(LookTargetValue x, LookTargetValue y)
				=> ReferenceEquals(x.Target, y.Target) && ReferenceEquals(x.Character, y.Character) && x.Part == y.Part;

			int IEqualityComparer<LookTargetValue>.GetHashCode(LookTargetValue obj)
			{
				int target = obj.Target is null ? 0 : RuntimeHelpers.GetHashCode(obj.Target);
				int character = obj.Character is null ? 0 : RuntimeHelpers.GetHashCode(obj.Character);
				return (target * 397) ^ character ^ (int)obj.Part;
			}
		}
	}
}
