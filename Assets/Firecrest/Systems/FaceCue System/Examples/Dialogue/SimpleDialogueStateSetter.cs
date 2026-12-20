// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
// =====================================================================
//  EXAMPLE / SAMPLE IMPLEMENTATION
// =====================================================================
//
// FaceCueBrain's dialogue calls create persistent per-member overrides.
// This sample demonstrates both the convenient anonymous lane and the safer
// explicit-owner lane, including guarded lifecycle release.
//
// Two things this sample exists to make obvious, because both surprise people:
//
//   - The two members are INDEPENDENT lanes. Overriding "listening" leaves
//     "waiting for response" reading the wired dialogue source, and releasing
//     one hands only that one back.
//
//   - False is an override rather than a release. Setting listening to false masks a
//     source saying true, exactly as setting it to true would. Releasing is the
//     only thing that hands the member back to the source.
//
// =====================================================================

using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.Dialogue
{
	/// <summary>Ownership style demonstrated by <see cref="SimpleDialogueStateSetter"/>.</summary>
	public enum DialogueSetterOwnershipMode
	{
		/// <summary>The setter passes itself as the stable override owner.</summary>
		Owned,

		/// <summary>The setter uses the shared, caller-agnostic ownership lane.</summary>
		Anonymous,
	}

	/// <summary>
	/// Minimal example of driving the listening and waiting-for-response dialogue
	/// members through the <see cref="FaceCueBrain"/> manual override API.
	/// </summary>
	/// <remarks>
	/// Set operations persist until their matching guarded release is called. The
	/// selected ownership mode is locked while this sample holds either member.
	/// Anonymous callers are intentionally indistinguishable from one another. Use
	/// <see cref="DialogueSetterOwnershipMode.Owned"/> when multiple writers may target
	/// the same brain.
	/// <para>
	/// Both members are authoritative boolean values. Setting either to false is an
	/// override that masks the source, not a way to clear one.
	/// </para>
	/// </remarks>
	[AddComponentMenu("FaceCue/Integrations/Simple Dialogue State Setter (Example)")]
	[DisallowMultipleComponent]
	public class SimpleDialogueStateSetter : MonoBehaviour
	{
		[Tooltip("The character this component drives. Found automatically on the same " +
		         "object or a parent when left empty.")]
		[SerializeField] private FaceCueBrain _brain;

		[Tooltip("How this example lays claim to the character while it is driving it.\n\n" +
		         "Owned: the claim is made in this component's name, so only it can hand the character back.\n" +
		         "Anonymous: a shared claim that anything can hand back, the simpler of the two.")]
		[SerializeField] private DialogueSetterOwnershipMode _ownershipMode;

		[Tooltip("The listening state applied by Set Listening. Off still overrides the " +
		         "source, it does not hand the member back. Use Release Listening for that.")]
		[SerializeField] private bool _listeningToSpeaker;

		[Tooltip("The waiting state applied by Set Waiting. Off still overrides the source, " +
		         "it does not hand the member back. Use Release Waiting for that.")]
		[SerializeField] private bool _waitingForPlayerResponse;

		private FaceCueBrain _claimedBrain;
		private FaceCueBrain _subscribedBrain;
		private DialogueSetterOwnershipMode _claimMode;

		/// <summary>The brain currently assigned to this example.</summary>
		public FaceCueBrain Brain => _brain;

		/// <summary>The ownership style used for the next claim.</summary>
		public DialogueSetterOwnershipMode OwnershipMode => _ownershipMode;

		/// <summary>True while this example can identify itself as the listening claimant.</summary>
		public bool HasListeningClaim => HasClaim(DialogueStateMember.ListeningToSpeaker);

		/// <summary>True while this example can identify itself as the waiting claimant.</summary>
		public bool HasWaitingClaim => HasClaim(DialogueStateMember.WaitingForPlayerResponse);

		/// <summary>True while this example can identify itself as either claimant.</summary>
		public bool HasAnyClaim => HasListeningClaim || HasWaitingClaim;

		private void Awake()
		{
			if (_brain == null)
			{
				_brain = GetComponent<FaceCueBrain>();
				if (_brain == null) _brain = GetComponentInParent<FaceCueBrain>();
			}

			if (_brain == null)
				Debug.LogWarning("[FaceCue] Dialogue Controls Off on {" + gameObject.name + "}.\n\n" +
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
			// a brain swap mid-play would otherwise strand this sample's overrides on the
			// character it used to point at
			if (!Application.isPlaying || !isActiveAndEnabled) return;

			if (_claimedBrain != null && _claimedBrain != _brain)
				ReleaseClaims();

			SetEventSource(_brain);
		}

		// HOW TO USE FACECUE'S OVERRIDE EVENTS
		//
		// This fires once per dialogue change, whoever made it: this component, your
		// dialogue system, the brain inspector's clear button, or the character cleaning up
		// after an owner was destroyed. Subscribe when you need to react to someone else
		// taking or releasing a value you care about. You never need it just to make your
		// own writes work.
		//
		// Deliberately empty. The subscription is here so you can see where a handler goes
		// and what it is promised.
		//
		// What you can rely on inside a handler:
		//
		//   The change has already happened. Read the character's values here and you get
		//   the new ones, not the old.
		//
		//   change.Member says which of the two this was. They are separate values, so a
		//   change to one tells you nothing about the other.
		//
		//   change.IsCurrentOwner(this) tells you whether the value is now yours, which is
		//   the usual way to ignore other people's changes.
		//
		//   You can set or release from in here. Your change takes effect straight away,
		//   and its own event arrives after any already waiting, so handlers never nest.
		//
		//   The values on this payload are a snapshot from the moment the change happened.
		//   Clearing both at once gives you two events, listening first, and reacting to
		//   the first does not alter what the second one reports.
		//
		//   Throwing does not stop the other subscribers. The error is reported and the
		//   rest still run, so one broken listener cannot silence the others.
		//
		// One kind of change is worth handling separately. Transition tells you what
		// happened, and Vacated means the character dropped the value on its own because
		// the owner was destroyed. On a vacancy the previous owner is a destroyed object,
		// so compare it if you need to, but do not read anything off it.
		private void OnDialogueStateOverrideChanged(DialogueStateOverrideChange change)
		{
		}

		// Subscribing and unsubscribing in one place, keyed on which character is being
		// listened to. Worth copying: pointing this component at a different character has
		// to move the subscription too, and unsubscribing on the way out is what stops a
		// disabled component still reacting to a character it no longer drives.
		private void SetEventSource(FaceCueBrain brain)
		{
			if (_subscribedBrain == brain) return;

			if (_subscribedBrain != null)
				_subscribedBrain.DialogueStateOverrideChanged -= OnDialogueStateOverrideChanged;

			_subscribedBrain = brain;
			if (_subscribedBrain == null) return;

			_subscribedBrain.DialogueStateOverrideChanged += OnDialogueStateOverrideChanged;
		}

		/// <summary>
		/// Applies the configured listening value as a persistent brain override.
		/// </summary>
		public void SetListening()
		{
			if (!isActiveAndEnabled || !TryClaimBrain()) return;

			if (_claimMode == DialogueSetterOwnershipMode.Owned)
				_brain.SetListeningToSpeaker(this, _listeningToSpeaker);
			else
				_brain.SetListeningToSpeaker(_listeningToSpeaker);
		}

		/// <summary>
		/// Releases this sample's listening claim. Another owner's claim is preserved, and
		/// the waiting member is untouched.
		/// </summary>
		public void ReleaseListening()
		{
			FaceCueBrain brain = ResolveReleaseTarget();
			if (brain == null) return;

			if (_claimMode == DialogueSetterOwnershipMode.Owned)
				brain.TryReleaseListeningToSpeakerOverride(this);
			else
				brain.ReleaseListeningToSpeakerOverride();

			ForgetClaimIfEmpty();
		}

		/// <summary>
		/// Applies the configured waiting-for-response value as a persistent brain override.
		/// </summary>
		public void SetWaiting()
		{
			if (!isActiveAndEnabled || !TryClaimBrain()) return;

			if (_claimMode == DialogueSetterOwnershipMode.Owned)
				_brain.SetWaitingForPlayerResponse(this, _waitingForPlayerResponse);
			else
				_brain.SetWaitingForPlayerResponse(_waitingForPlayerResponse);
		}

		/// <summary>
		/// Releases this sample's waiting claim. Another owner's claim is preserved, and the
		/// listening member is untouched.
		/// </summary>
		public void ReleaseWaiting()
		{
			FaceCueBrain brain = ResolveReleaseTarget();
			if (brain == null) return;

			if (_claimMode == DialogueSetterOwnershipMode.Owned)
				brain.TryReleaseWaitingForPlayerResponseOverride(this);
			else
				brain.ReleaseWaitingForPlayerResponseOverride();

			ForgetClaimIfEmpty();
		}

		/// <summary>
		/// Guardedly releases this sample's claims on both members.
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

		private void ReleaseClaims()
		{
			if (_claimedBrain != null)
			{
				if (_claimMode == DialogueSetterOwnershipMode.Owned)
				{
					_claimedBrain.TryReleaseListeningToSpeakerOverride(this);
					_claimedBrain.TryReleaseWaitingForPlayerResponseOverride(this);
				}
				else
				{
					_claimedBrain.ReleaseListeningToSpeakerOverride();
					_claimedBrain.ReleaseWaitingForPlayerResponseOverride();
				}
			}

			_claimedBrain = null;
		}

		// asks the brain rather than tracking a local flag, so a lane transferred away by
		// another owner stops reporting as ours the moment it happens
		private bool HasClaim(DialogueStateMember member)
		{
			if (_claimedBrain == null) return false;

			if (_claimMode == DialogueSetterOwnershipMode.Owned)
				return member == DialogueStateMember.ListeningToSpeaker
					? _claimedBrain.IsListeningToSpeakerOverrideOwner(this)
					: _claimedBrain.IsWaitingForPlayerResponseOverrideOwner(this);

			return member == DialogueStateMember.ListeningToSpeaker
				? _claimedBrain.ListeningToSpeakerOverrideOwnerKind
					== InputOverrideOwnerKind.Anonymous
				: _claimedBrain.WaitingForPlayerResponseOverrideOwnerKind
					== InputOverrideOwnerKind.Anonymous;
		}

		private void ForgetClaimIfEmpty()
		{
			if (!HasAnyClaim)
				_claimedBrain = null;
		}
	}
}
