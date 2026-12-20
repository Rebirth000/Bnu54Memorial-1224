// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;

namespace Firecrest.Systems.FaceCue
{




















	internal sealed class OwnedOverride<T>
	{
		private readonly IEqualityComparer<T> _comparer;
		private bool _hasValue;
		private T _value;
		private InputOverrideOwner _owner;

		internal OwnedOverride(IEqualityComparer<T> comparer = null)
		{
			_comparer = comparer ?? EqualityComparer<T>.Default;
		}

		internal bool HasValue => _hasValue;
		internal T Value => _value;
		internal InputOverrideOwnerKind OwnerKind =>
			_hasValue ? _owner.Kind : InputOverrideOwnerKind.None;
		internal object ExplicitOwner =>
			_hasValue && _owner.Kind == InputOverrideOwnerKind.Explicit
				? _owner.Reference
				: null;






		internal bool IsOwnedBy(object owner)
		{
			ValidateOwnerForRelease(owner, nameof(owner));
			return _hasValue
				&& _owner.Kind == InputOverrideOwnerKind.Explicit
				&& ReferenceEquals(_owner.Reference, owner);
		}

		internal bool TrySetAnonymous(T value, out OwnedOverrideTransition<T> transition)
		{
			return TrySet(InputOverrideOwner.Anonymous, value, out transition);
		}

		internal bool TrySet(object owner, T value, out OwnedOverrideTransition<T> transition)
		{
			ValidateOwnerForAcquire(owner, nameof(owner));
			return TrySet(InputOverrideOwner.Explicit(owner), value, out transition);
		}

		internal bool TryReleaseAnonymous(out OwnedOverrideTransition<T> transition)
		{
			if (!_hasValue || _owner.Kind != InputOverrideOwnerKind.Anonymous)
			{
				transition = default;
				return false;
			}

			return Release(InputOverrideTransitionKind.Released, out transition);
		}






		internal bool TryRelease(object owner, out OwnedOverrideTransition<T> transition)
		{
			ValidateOwnerForRelease(owner, nameof(owner));
			if (!_hasValue
				|| _owner.Kind != InputOverrideOwnerKind.Explicit
				|| !ReferenceEquals(_owner.Reference, owner))
			{
				transition = default;
				return false;
			}

			return Release(InputOverrideTransitionKind.Released, out transition);
		}

		internal bool TryForceClear(out OwnedOverrideTransition<T> transition)
		{
			if (!_hasValue)
			{
				transition = default;
				return false;
			}

			return Release(InputOverrideTransitionKind.ForceCleared, out transition);
		}







		internal bool HasDestroyedExplicitOwner =>
			_hasValue
			&& _owner.Kind == InputOverrideOwnerKind.Explicit
			&& _owner.Reference is UnityEngine.Object unityOwner
			&& unityOwner == null;










		internal bool TryVacate(
			InputOverrideTransitionKind kind,
			out OwnedOverrideTransition<T> transition)
		{
			if (!_hasValue)
			{
				transition = default;
				return false;
			}

			return Release(kind, out transition);
		}




		internal static void ValidateOwnerForAcquire(object owner, string parameterName)
		{
			ValidateOwnerShape(owner, parameterName);

			if (owner is UnityEngine.Object unityOwner && unityOwner == null)
				throw new ArgumentNullException(parameterName);
		}









		internal static void ValidateOwnerForRelease(object owner, string parameterName)
		{
			ValidateOwnerShape(owner, parameterName);
		}

		private static void ValidateOwnerShape(object owner, string parameterName)
		{
			if (owner == null)
				throw new ArgumentNullException(parameterName);

			if (owner.GetType().IsValueType)
				throw new ArgumentException(
					"Override owners must be stable reference-type instances.",
					parameterName);
		}

		private bool TrySet(
			InputOverrideOwner owner,
			T value,
			out OwnedOverrideTransition<T> transition)
		{
			if (!_hasValue)
			{
				transition = new OwnedOverrideTransition<T>(
					InputOverrideTransitionKind.Acquired,
					false,
					default,
					default,
					true,
					value,
					owner);
			}
			else
			{
				bool sameOwner = _owner.Equals(owner);
				if (sameOwner && _comparer.Equals(_value, value))
				{
					transition = default;
					return false;
				}

				transition = new OwnedOverrideTransition<T>(
					sameOwner
						? InputOverrideTransitionKind.Updated
						: InputOverrideTransitionKind.Transferred,
					true,
					_value,
					_owner,
					true,
					value,
					owner);
			}

			_value = value;
			_owner = owner;
			_hasValue = true;
			return true;
		}

		private bool Release(
			InputOverrideTransitionKind kind,
			out OwnedOverrideTransition<T> transition)
		{
			transition = new OwnedOverrideTransition<T>(
				kind,
				true,
				_value,
				_owner,
				false,
				default,
				default);

			_hasValue = false;
			_value = default;
			_owner = default;
			return true;
		}
	}

	internal readonly struct InputOverrideOwner : IEquatable<InputOverrideOwner>
	{
		internal readonly InputOverrideOwnerKind Kind;
		internal readonly object Reference;

		private InputOverrideOwner(InputOverrideOwnerKind kind, object reference)
		{
			Kind = kind;
			Reference = reference;
		}

		internal static InputOverrideOwner Anonymous =>
			new InputOverrideOwner(InputOverrideOwnerKind.Anonymous, null);

		internal static InputOverrideOwner Explicit(object owner) =>
			new InputOverrideOwner(InputOverrideOwnerKind.Explicit, owner);

		public bool Equals(InputOverrideOwner other)
		{
			return Kind == other.Kind && ReferenceEquals(Reference, other.Reference);
		}
	}

	internal readonly struct OwnedOverrideTransition<T>
	{
		internal readonly InputOverrideTransitionKind Kind;
		internal readonly bool HadPreviousValue;
		internal readonly T PreviousValue;
		internal readonly InputOverrideOwner PreviousOwner;
		internal readonly bool HasCurrentValue;
		internal readonly T CurrentValue;
		internal readonly InputOverrideOwner CurrentOwner;

		internal OwnedOverrideTransition(
			InputOverrideTransitionKind kind,
			bool hadPreviousValue,
			T previousValue,
			InputOverrideOwner previousOwner,
			bool hasCurrentValue,
			T currentValue,
			InputOverrideOwner currentOwner)
		{
			Kind = kind;
			HadPreviousValue = hadPreviousValue;
			PreviousValue = previousValue;
			PreviousOwner = previousOwner;
			HasCurrentValue = hasCurrentValue;
			CurrentValue = currentValue;
			CurrentOwner = currentOwner;
		}
	}
}
