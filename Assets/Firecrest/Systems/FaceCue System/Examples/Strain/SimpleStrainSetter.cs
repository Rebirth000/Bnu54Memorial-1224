// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
// =====================================================================
//  EXAMPLE / SAMPLE IMPLEMENTATION
// =====================================================================
//
// FaceCueBrain's direct strain calls create persistent per-axis overrides.
// This sample demonstrates both the convenient anonymous lane and the safer
// explicit-owner lane, including guarded lifecycle release.
//
// =====================================================================

using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.Strain
{
	/// <summary>Ownership style demonstrated by <see cref="SimpleStrainSetter"/>.</summary>
	public enum StrainSetterOwnershipMode
	{
		/// <summary>The setter passes itself as the stable override owner.</summary>
		Owned,

		/// <summary>The setter uses the shared, caller-agnostic ownership lane.</summary>
		Anonymous,
	}

	/// <summary>
	/// Minimal example of driving respiratory and ocular strain through the
	/// <see cref="FaceCueBrain"/> manual override API.
	/// </summary>
	/// <remarks>
	/// Set operations persist until their matching guarded release is called.
	/// The selected ownership mode is locked while this sample holds either
	/// axis. Anonymous callers are intentionally indistinguishable from one
	/// another. Use <see cref="StrainSetterOwnershipMode.Owned"/> when multiple
	/// writers may target the same brain.
	/// </remarks>
	[AddComponentMenu("FaceCue/Integrations/Simple Strain Setter (Example)")]
	[DisallowMultipleComponent]
	public class SimpleStrainSetter : MonoBehaviour
	{
		[Tooltip("The character this component drives. Found automatically on the same " +
		         "object or a parent when left empty.")]
		[SerializeField] private FaceCueBrain _brain;

		[Tooltip("How this example lays claim to the character while it is driving it.\n\n" +
		         "Owned: the claim is made in this component's name, so only it can hand the character back.\n" +
		         "Anonymous: a shared claim that anything can hand back, the simpler of the two.")]
		[SerializeField] private StrainSetterOwnershipMode _ownershipMode;

		[Tooltip("The respiratory strain applied by Set Respiratory. Zero still overrides the " +
		         "source. Use Release Respiratory to resume it.")]
		[SerializeField, Range(0f, 1f)] private float _respiratory;

		[Tooltip("The ocular strain applied by Set Ocular. Zero still overrides the source. " +
		         "Use Release Ocular to resume it.")]
		[SerializeField, Range(0f, 1f)] private float _ocular;

		private FaceCueBrain _claimedBrain;
		private FaceCueBrain _subscribedBrain;
		private StrainSetterOwnershipMode _claimMode;

		/// <summary>The brain currently assigned to this example.</summary>
		public FaceCueBrain Brain => _brain;

		/// <summary>The ownership style used for the next claim.</summary>
		public StrainSetterOwnershipMode OwnershipMode => _ownershipMode;

		/// <summary>True while this example can identify itself as the respiratory claimant.</summary>
		public bool HasRespiratoryClaim => HasClaim(StrainAxis.Respiratory);

		/// <summary>True while this example can identify itself as the ocular claimant.</summary>
		public bool HasOcularClaim => HasClaim(StrainAxis.Ocular);

		/// <summary>True while this example can identify itself as either claimant.</summary>
		public bool HasAnyClaim => HasRespiratoryClaim || HasOcularClaim;

		private void Awake()
		{
			if (_brain == null)
			{
				_brain = GetComponent<FaceCueBrain>();
				if (_brain == null) _brain = GetComponentInParent<FaceCueBrain>();
			}

			if (_brain == null)
				Debug.LogWarning("[FaceCue] Strain Controls Off on {" + gameObject.name + "}.\n\n" +
				                 "These controls drive a FaceCue Brain, and none is on this object or its parents, " +
				                 "so they do nothing. Put this component on the character, or assign its brain.", this);
		}

		private void OnEnable()
		{
			SetEventSource(_brain);
		}

		private void OnDisable()
		{
			SetEventSource(null);
			ReleaseClaims();
		}

		private void OnValidate()
		{
			if (Application.isPlaying && isActiveAndEnabled)
				HandleBrainReferenceChange();
		}

		// HOW TO USE FACECUE'S OVERRIDE EVENTS
		//
		// This fires once per strain change, whoever made it: this component, another
		// script, the brain inspector's clear button, or the character cleaning up after an
		// owner was destroyed. Subscribe when you need to react to someone else taking or
		// releasing a value you care about. You never need it just to make your own writes
		// work.
		//
		// Deliberately empty. The subscription is here so you can see where a handler goes
		// and what it is promised.
		//
		// What you can rely on inside a handler:
		//
		//   The change has already happened. Read the character's values here and you get
		//   the new ones, not the old.
		//
		//   change.IsCurrentOwner(this) tells you whether the value is now yours, which is
		//   the usual way to ignore other people's changes.
		//
		//   You can set or release from in here. Your change takes effect straight away,
		//   and its own event arrives after any already waiting, so handlers never nest.
		//
		//   The values on this payload are a snapshot from the moment the change happened.
		//   If one action changes both axes you get two events, and reacting to the first
		//   does not alter what the second one reports.
		//
		//   Throwing does not stop the other subscribers. The error is reported and the
		//   rest still run, so one broken listener cannot silence the others.
		//
		// One kind of change is worth handling separately. Transition tells you what
		// happened, and Vacated means the character dropped the value on its own because
		// the owner or the thing it pointed at was destroyed. On a vacancy the previous
		// owner is a destroyed object, so compare it if you need to, but do not read
		// anything off it.
		private void OnStrainOverrideChanged(StrainOverrideChange change)
		{
		}

		/// <summary>
		/// Applies the configured respiratory value as a persistent brain override.
		/// </summary>
		public void SetRespiratory()
		{
			if (!isActiveAndEnabled || !TryClaimBrain()) return;

			if (_claimMode == StrainSetterOwnershipMode.Owned)
				_brain.SetRespiratoryStrain(this, _respiratory);
			else
				_brain.SetRespiratoryStrain(_respiratory);
		}

		/// <summary>
		/// Releases this sample's respiratory claim. Another owner's claim is preserved.
		/// </summary>
		public void ReleaseRespiratory()
		{
			FaceCueBrain brain = ResolveReleaseTarget();
			if (brain == null) return;

			if (_claimMode == StrainSetterOwnershipMode.Owned)
				brain.TryReleaseRespiratoryStrainOverride(this);
			else
				brain.ReleaseRespiratoryStrainOverride();

			ForgetClaimIfEmpty();
		}

		/// <summary>
		/// Applies the configured ocular value as a persistent brain override.
		/// </summary>
		public void SetOcular()
		{
			if (!isActiveAndEnabled || !TryClaimBrain()) return;

			if (_claimMode == StrainSetterOwnershipMode.Owned)
				_brain.SetOcularStrain(this, _ocular);
			else
				_brain.SetOcularStrain(_ocular);
		}

		/// <summary>
		/// Releases this sample's ocular claim. Another owner's claim is preserved.
		/// </summary>
		public void ReleaseOcular()
		{
			FaceCueBrain brain = ResolveReleaseTarget();
			if (brain == null) return;

			if (_claimMode == StrainSetterOwnershipMode.Owned)
				brain.TryReleaseOcularStrainOverride(this);
			else
				brain.ReleaseOcularStrainOverride();

			ForgetClaimIfEmpty();
		}

		/// <summary>
		/// Guardedly releases this sample's claims on both axes.
		/// </summary>
		public void ReleaseAll()
		{
			ReleaseClaims();
		}

		private bool TryClaimBrain()
		{
			if (_brain == null) return false;

			if (_claimedBrain != null && _claimedBrain != _brain)
				ReleaseClaims();
			else if (_claimedBrain != null && !HasAnyClaim)
				_claimedBrain = null;

			SetEventSource(_brain);
			if (_claimedBrain == null)
			{
				_claimedBrain = _brain;
				_claimMode = _ownershipMode;
			}
			return true;
		}

		private FaceCueBrain ResolveReleaseTarget()
		{
			return _claimedBrain != null ? _claimedBrain : _brain;
		}

		private void HandleBrainReferenceChange()
		{
			if (_claimedBrain != null && _claimedBrain != _brain)
				ReleaseClaims();

			SetEventSource(_brain);
		}

		// Subscribing and unsubscribing in one place, keyed on which character is being
		// listened to. Worth copying: pointing this component at a different character has
		// to move the subscription too, and unsubscribing on the way out is what stops a
		// disabled component still reacting to a character it no longer drives.
		private void SetEventSource(FaceCueBrain brain)
		{
			if (_subscribedBrain == brain) return;

			if (_subscribedBrain != null)
				_subscribedBrain.StrainOverrideChanged -= OnStrainOverrideChanged;

			_subscribedBrain = brain;
			if (_subscribedBrain == null) return;

			_subscribedBrain.StrainOverrideChanged += OnStrainOverrideChanged;
		}

		private void ReleaseClaims()
		{
			if (_claimedBrain != null)
			{
				if (_claimMode == StrainSetterOwnershipMode.Owned)
				{
					_claimedBrain.TryReleaseRespiratoryStrainOverride(this);
					_claimedBrain.TryReleaseOcularStrainOverride(this);
				}
				else
				{
					_claimedBrain.ReleaseRespiratoryStrainOverride();
					_claimedBrain.ReleaseOcularStrainOverride();
				}
			}

			_claimedBrain = null;
		}

		private bool HasClaim(StrainAxis axis)
		{
			if (_claimedBrain == null) return false;

			if (_claimMode == StrainSetterOwnershipMode.Owned)
				return axis == StrainAxis.Respiratory
					? _claimedBrain.IsRespiratoryStrainOverrideOwner(this)
					: _claimedBrain.IsOcularStrainOverrideOwner(this);

			return axis == StrainAxis.Respiratory
				? _claimedBrain.RespiratoryStrainOverrideOwnerKind
					== InputOverrideOwnerKind.Anonymous
				: _claimedBrain.OcularStrainOverrideOwnerKind
					== InputOverrideOwnerKind.Anonymous;
		}

		private void ForgetClaimIfEmpty()
		{
			if (!HasAnyClaim)
				_claimedBrain = null;
		}
	}
}
