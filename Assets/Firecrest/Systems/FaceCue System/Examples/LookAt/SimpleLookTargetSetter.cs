// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
// =====================================================================
//  EXAMPLE / SAMPLE IMPLEMENTATION
// =====================================================================
//
// FaceCueBrain's look calls create a persistent target override.
// This sample demonstrates both the convenient anonymous lane and the safer
// explicit-owner lane, including guarded lifecycle release.
//
// Two things about the look lane that the strain and dialogue samples cannot
// show, because a number and a toggle always exist and a target does not:
//
//   - Handing over nothing is how you finish. Setting the target to nothing and
//     releasing are the same act. There is no "empty target" worth imposing on a
//     character, unlike strain zero or dialogue off, which are real values.
//
//   - A target can stop existing while you still hold it. Destroy Target is here
//     for exactly that, and it deliberately does NOT release first. The character
//     notices on its next update, drops the override on its own, and reports no
//     target in the meantime rather than falling back to its source. Watch the
//     status below when you press it.
//
// =====================================================================

using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.LookAt
{
	/// <summary>Ownership style demonstrated by <see cref="SimpleLookTargetSetter"/>.</summary>
	public enum LookSetterOwnershipMode
	{
		/// <summary>The setter passes itself as the stable override owner.</summary>
		Owned,

		/// <summary>The setter uses the shared, caller-agnostic ownership lane.</summary>
		Anonymous,
	}

	/// <summary>
	/// Minimal example of driving the look target through the <see cref="FaceCueBrain"/>
	/// manual override API.
	/// </summary>
	/// <remarks>
	/// The set persists until its guarded release is called. The selected ownership mode is
	/// locked while this sample holds the target. Anonymous callers are intentionally
	/// indistinguishable from one another. Use <see cref="LookSetterOwnershipMode.Owned"/>
	/// when multiple writers may target the same brain.
	/// <para>
	/// Whether the character is permitted to aim at the target it holds is a separate
	/// setting on the brain, not part of this override contract, so it is not surfaced here.
	/// </para>
	/// </remarks>
	[AddComponentMenu("FaceCue/Integrations/Simple Look Target Setter (Example)")]
	[DisallowMultipleComponent]
	public class SimpleLookTargetSetter : MonoBehaviour
	{
		[Tooltip("The character this component drives. Found automatically on the same " +
		         "object or a parent when left empty.")]
		[SerializeField] private FaceCueBrain _brain;

		[Tooltip("How this example lays claim to the character while it is driving it.\n\n" +
		         "Owned: the claim is made in this component's name, so only it can hand the character back.\n" +
		         "Anonymous: a shared claim that anything can hand back, the simpler of the two.")]
		[SerializeField] private LookSetterOwnershipMode _ownershipMode;

		[Tooltip("What the character should look at. Use Create Target to make one to " +
		         "experiment with, or drop in anything already in your scene.")]
		[SerializeField] private Transform _target;

		[Tooltip("Where a created target is placed, measured from this object.")]
		[SerializeField] private Vector3 _createdTargetOffset = new Vector3(0f, 1.6f, 2f);

		private FaceCueBrain _claimedBrain;
		private FaceCueBrain _subscribedBrain;
		private LookSetterOwnershipMode _claimMode;
		private GameObject _createdTarget;

		/// <summary>The brain currently assigned to this example.</summary>
		public FaceCueBrain Brain => _brain;

		/// <summary>The ownership style used for the next claim.</summary>
		public LookSetterOwnershipMode OwnershipMode => _ownershipMode;

		/// <summary>The transform this example will hand over when Set is pressed.</summary>
		public Transform Target => _target;

		/// <summary>True while this example created the assigned target and can destroy it.</summary>
		public bool CanDestroyTarget => _createdTarget != null;

		/// <summary>True while this example can identify itself as the target claimant.</summary>
		public bool HasClaim
		{
			get
			{
				if (_claimedBrain == null) return false;

				return _claimMode == LookSetterOwnershipMode.Owned
					? _claimedBrain.IsLookTargetOverrideOwner(this)
					: _claimedBrain.LookTargetOverrideOwnerKind == InputOverrideOwnerKind.Anonymous;
			}
		}

		private void Awake()
		{
			if (_brain == null)
			{
				_brain = GetComponent<FaceCueBrain>();
				if (_brain == null) _brain = GetComponentInParent<FaceCueBrain>();
			}

			if (_brain == null)
				Debug.LogWarning("[FaceCue] Look Controls Off on {" + gameObject.name + "}.\n\n" +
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
			ReleaseClaim();
		}

		private void OnValidate()
		{
			if (!Application.isPlaying || !isActiveAndEnabled) return;

			if (_claimedBrain != null && _claimedBrain != _brain)
				ReleaseClaim();

			SetEventSource(_brain);
		}

		// HOW TO USE FACECUE'S OVERRIDE EVENTS
		//
		// This fires once per look-target change, whoever made it: this component, another
		// script, the brain inspector's clear button, or the character cleaning up after a
		// destroyed target. Subscribe when you need to react to someone else taking or
		// releasing the target. You never need it just to make your own writes work.
		//
		// Deliberately empty. The subscription is here so you can see where a handler goes
		// and what it is promised.
		//
		// What you can rely on inside a handler:
		//
		//   The change has already happened. Read the character's target here and you get
		//   the new one, not the old.
		//
		//   change.IsCurrentOwner(this) tells you whether the target is now yours, which is
		//   the usual way to ignore other people's changes.
		//
		//   You can set or release from in here. Your change takes effect straight away,
		//   and its own event arrives after any already waiting, so handlers never nest.
		//
		//   The values on this payload are a snapshot from the moment the change happened,
		//   so reacting to one event does not alter what an event already waiting reports.
		//
		//   Throwing does not stop the other subscribers. The error is reported and the
		//   rest still run, so one broken listener cannot silence the others.
		//
		// Transition tells you what happened, and the look lane is where the destroyed case
		// actually comes up: Vacated means the character dropped the target on its own
		// because the target or the owner no longer exists. On a vacancy the previous
		// target and owner are destroyed objects, so compare them if you need to, but do
		// not read anything off them.
		private void OnLookTargetOverrideChanged(LookTargetOverrideChange change)
		{
		}

		/// <summary>
		/// Hands the configured target to the character as a persistent override.
		/// </summary>
		public void SetTarget()
		{
			if (!isActiveAndEnabled || !TryClaimBrain()) return;

			if (_claimMode == LookSetterOwnershipMode.Owned)
				_brain.SetLookTarget(this, _target);
			else
				_brain.SetLookTarget(_target);

			// handing over nothing IS the release, so the claim is already gone
			ForgetClaimIfEmpty();
		}

		/// <summary>
		/// Releases this sample's target. Another owner's claim is preserved.
		/// </summary>
		/// <remarks>
		/// Identical in effect to calling Set with no target assigned.
		/// </remarks>
		public void ReleaseTarget()
		{
			ReleaseClaim();
		}

		/// <summary>
		/// Creates a small target in front of this object and assigns it to the slot.
		/// </summary>
		public void CreateTarget()
		{
			if (_createdTarget != null) return;

			_createdTarget = new GameObject("Look Target (Example)");
			_createdTarget.transform.SetPositionAndRotation(
				transform.TransformPoint(_createdTargetOffset), Quaternion.identity);
			_target = _createdTarget.transform;
		}

		/// <summary>
		/// Destroys a target this example created, without releasing the override first.
		/// </summary>
		/// <remarks>
		/// The point of the button. A character holding a destroyed target reports no target
		/// rather than falling back to its source, and clears the override itself on its
		/// next update. Releasing first would hide exactly the behaviour worth seeing.
		/// </remarks>
		public void DestroyTarget()
		{
			if (_createdTarget == null) return;

			if (Application.isPlaying) Destroy(_createdTarget);
			else DestroyImmediate(_createdTarget);

			_createdTarget = null;
			_target = null;
		}

		private bool TryClaimBrain()
		{
			if (_brain == null) return false;

			if (_claimedBrain != null && _claimedBrain != _brain)
				ReleaseClaim();
			else if (_claimedBrain != null && !HasClaim)
				_claimedBrain = null;

			SetEventSource(_brain);
			if (_claimedBrain == null)
			{
				_claimedBrain = _brain;
				_claimMode = _ownershipMode;
			}
			return true;
		}

		private void ReleaseClaim()
		{
			if (_claimedBrain != null)
			{
				if (_claimMode == LookSetterOwnershipMode.Owned)
					_claimedBrain.TryReleaseLookTargetOverride(this);
				else
					_claimedBrain.ReleaseLookTargetOverride();
			}

			_claimedBrain = null;
		}

		// Subscribing and unsubscribing in one place, keyed on which character is being
		// listened to. Worth copying: pointing this component at a different character has
		// to move the subscription too, and unsubscribing on the way out is what stops a
		// disabled component still reacting to a character it no longer drives.
		private void SetEventSource(FaceCueBrain brain)
		{
			if (_subscribedBrain == brain) return;

			if (_subscribedBrain != null)
				_subscribedBrain.LookTargetOverrideChanged -= OnLookTargetOverrideChanged;

			_subscribedBrain = brain;
			if (_subscribedBrain == null) return;

			_subscribedBrain.LookTargetOverrideChanged += OnLookTargetOverrideChanged;
		}

		private void ForgetClaimIfEmpty()
		{
			if (!HasClaim)
				_claimedBrain = null;
		}
	}
}
