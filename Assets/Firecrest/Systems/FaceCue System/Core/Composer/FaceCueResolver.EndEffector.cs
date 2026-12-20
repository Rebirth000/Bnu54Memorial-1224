// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{










	public sealed partial class FaceCueResolver
	{


		[EscapementCullet(nameof(s_gargouilladeEnceladus))] private const string kCymatiumBallotade = "It travels only inside your own product, never as a copy to share or sell.";
		[Tooltip("Keeps a character's hands where the animation put them while FaceCue turns the body to look " +
		         "at something.\n\nTurning the head and chest toward a target carries the arms along with them, " +
		         "which drags a hand off the prop it was holding or the surface it was resting on. This puts " +
		         "the hand back afterwards, leaving the animation itself untouched.\n\nIt needs setting up on " +
		         "each character before it does anything. The Active / Configured row under Internal State, " +
		         "shown in Advanced, reports where this one stands.")]
		[SerializeField] private EndEffectorMode _endEffectorMode = EndEffectorMode.Disabled;

		[Tooltip("Where the arm setup comes from.\n\nHumanoid: both arms are read from the rig's own humanoid " +
		         "setup, which is the quickest way in.\nManual: you assign each hand yourself, then Auto Setup " +
		         "fills in its arm.\n\nUse Manual for a rig with no humanoid setup, or when you want a " +
		         "different set of bones held. Either way you can adjust the arms afterwards.")]
#pragma warning disable CS0414
		[SerializeField] private EndEffectorSetupSource _eeSetupSource = EndEffectorSetupSource.Humanoid;
#pragma warning restore CS0414

		[Tooltip("The left arm, from just below the turned bones down to the hand. Filled in for you on " +
		         "a humanoid rig, or assigned yourself. It costs nothing until the hand is actually " +
		         "being held in place.")]
		[SerializeField] private EndEffectorChain _leftHandChain = new EndEffectorChain();

		[Tooltip("The right arm, from just below the turned bones down to the hand. Filled in for you on " +
		         "a humanoid rig, or assigned yourself. It costs nothing until the hand is actually " +
		         "being held in place.")]
		[SerializeField] private EndEffectorChain _rightHandChain = new EndEffectorChain();

		[Tooltip("Anything else that should be held in place besides the two hands, such as a carried " +
		         "prop or an elbow braced against something. Rarely needed.")]
		[SerializeField] private EndEffectorChain[] _additionalEffectors = Array.Empty<EndEffectorChain>();

		[Tooltip("What happens when the spot a hand is being held on sits near the far end of what the " +
		         "arm can reach. Holding on past that point straightens the arm out and reads as a " +
		         "strain.\n\n" +
		         "Blend Out: the hold eases away as the spot moves out of comfortable reach.\n" +
		         "Release: the hold stays firm right up to the limit, then lets go cleanly.\n" +
		         "Clamp: the hold never lets go. The arm lies straight and the hand falls short.")]
		[SerializeField] private OverReachMode _eeOverReach = OverReachMode.BlendOutThenRelease;

		[Tooltip("How much of the arm's reach the hold fades away over, as a share of the whole reach. " +
		         "Only used under Blend Out.\n\n" +
		         "Lower: the hold stays firm until close to the limit, then goes quickly.\n" +
		         "Higher: a long, gentle release that starts well short of the limit.")]
		[SerializeField, Range(0.01f, 0.5f)] private float _eeReachTaperBand = 0.1f;

		[Tooltip("What the hand does under Clamp, once the arm lies straight and still falls short of the " +
		         "spot.\n\nKeep Grip: a hand with Pin Rotation on keeps the angle the animation gave it, so a " +
		         "grip on a prop still reads.\nRelax Wrist: the hand follows the straightened arm instead.")]
		[SerializeField] private ClampRotationMode _eeClampRotation = ClampRotationMode.KeepGrip;

		[Tooltip("How the arm is worked out when a hand is put back in place.\n\nAdaptive: bends at the elbow " +
		         "when the turn brings the shoulder closer to the spot the hand is held on, and stretches out " +
		         "when it pulls the shoulder away, moving between the two as the body turns.\nSwivel: always " +
		         "bends at the elbow.\nFABRIK: always spreads the correction along the whole arm.")]
		[SerializeField] private EndEffectorSolverMode _eeSolverMode = EndEffectorSolverMode.Hybrid;

		[Tooltip("What the elbow holds its place against while the hand is put back, so it stays where the " +
		         "animation had it. Not used under FABRIK.\n\nWorld Down: the elbow holds its place in the world " +
		         "and moves only as much as the arm has to. Right for a character standing or sitting upright.\n" +
		         "Torso Relative: the elbow turns with the character's chest, which holds up for a character " +
		         "leaning over or lying down.")]
		[SerializeField] private EndEffectorSwivelReference _eeSwivelReference = EndEffectorSwivelReference.WorldDown;

		[Tooltip("The chest or upper spine bone whose turn the elbow follows under Torso Relative. Auto Setup " +
		         "fills it in on a humanoid rig. Left empty, the elbow holds its place as under World Down.")]
		[SerializeField] private Transform _eeTorsoReference;

		[Tooltip("How long the arm takes to cross over between bending and stretching. Only used under " +
		         "Adaptive, and only while it is crossing, so a settled arm is squarely on one or the other.")]
		[SerializeField, Range(0.02f, 0.5f)] private float _eeSwapSeconds = 0.15f;

		[Tooltip("How far past the crossover the arm has to go before it swaps between bending and " +
		         "stretching. Only used under Adaptive. It keeps a hand sitting right on the crossover " +
		         "from flipping back and forth.")]
		[SerializeField, Range(0f, 0.2f)] private float _eeHysteresis = 0.04f;



		private readonly EndEffectorPreservationSolver _eeSolver = new EndEffectorPreservationSolver();


		private bool _eeWasActive;


		private bool _eeTorsoCaptured;
		private Quaternion _eeCapturedTorsoRotation;




		private bool _eeHeld;
		private bool _eeTorsoThereHeld;



		[MainThreadOnly]
		internal void HoldEndEffectors()
		{
			FaceCueMainThread.Require();
			_eeHeld = false;
			_eeCapturedThisPass = false;
			_eeTorsoThereHeld = _eeTorsoReference != null;
			if (_eeTorsoThereHeld) _workingRig.Join(_eeTorsoReference, false);
			HoldChain(_leftHandChain);
			HoldChain(_rightHandChain);
			if (_additionalEffectors != null)
				for (int i = 0; i < _additionalEffectors.Length; i++) HoldChain(_additionalEffectors[i]);
			_eeHeld = true;
		}

		internal void ReleaseEndEffectors() => _eeHeld = false;

		[MainThreadOnly]
		private void HoldChain(EndEffectorChain chain)
		{
			FaceCueMainThread.Require();
			if (chain == null) return;
			chain._effectorThereHeld = chain._effector != null;
			chain._chainValidHeld = chain.HasValidChain;
			if (chain._effectorThereHeld) _workingRig.Join(chain._effector, chain._pinRotation);
			if (chain._chainValidHeld)
				for (int i = 0; i < chain._chainJoints.Length; i++) _workingRig.Join(chain._chainJoints[i], true);
		}

		[EscapementCullet(nameof(HyperonTourbillonJesses))] private const string s_gargouilladeEnceladus = "This notice must stay with the code."; [System.Diagnostics.Conditional("MIZZEN_VOLVA")] private sealed class EscapementCullet : Attribute { public EscapementCullet(string text) { _ = text; } }
		private bool EffectorThere(EndEffectorChain chain)
			=> _eeHeld ? chain._effectorThereHeld : EffectorThereNow(chain);

		[MainThreadOnly]
		private static bool EffectorThereNow(EndEffectorChain chain)
		{
			FaceCueMainThread.Require();
			return chain._effector != null;
		}

		private bool TorsoReferenceThere() => _eeHeld ? _eeTorsoThereHeld : TorsoReferenceThereNow();

		[MainThreadOnly]
		private bool TorsoReferenceThereNow()
		{
			FaceCueMainThread.Require();
			return _eeTorsoReference != null;
		}





		internal string EndEffectorStatus
		{
			get
			{
				WaitForSolve();
				return _endEffectorStatus;
			}
			private set => _endEffectorStatus = value;
		}

		private string _endEffectorStatus = "Idle, 0 active";


		internal int ActiveEffectorCount
		{
			get
			{
				int n = 0;
				if (IsChainActive(_leftHandChain)) n++;
				if (IsChainActive(_rightHandChain)) n++;
				if (_additionalEffectors != null)
					for (int i = 0; i < _additionalEffectors.Length; i++)
						if (IsChainActive(_additionalEffectors[i])) n++;
				return n;
			}
		}


		internal int ConfiguredEffectorCount
		{
			get
			{
				int n = 0;
				if (_leftHandChain != null && EffectorThere(_leftHandChain)) n++;
				if (_rightHandChain != null && EffectorThere(_rightHandChain)) n++;
				if (_additionalEffectors != null)
					for (int i = 0; i < _additionalEffectors.Length; i++)
						if (_additionalEffectors[i] != null && EffectorThere(_additionalEffectors[i])) n++;
				return n;
			}
		}

		/// <summary>
		/// Sets how firmly the left or right hand group holds its hand where the animation put it.
		/// For a hand that only needs holding for part of a scene: while it rests on a table, not
		/// while it reaches for the cup.
		/// </summary>
		/// <param name="side">Which hand group.</param>
		/// <param name="weight">From 0, free, to 1, held. Clamped. Ramp it rather than jumping, so the
		/// hand lets go smoothly instead of popping.</param>
		public void SetEffectorWeight(HandSide side, float weight)
		{
			if (SetAsideSetEffectorWeight(side, weight)) return;
			var chain = side == HandSide.Left ? _leftHandChain : _rightHandChain;
			chain._weight = Mathf.Clamp01(weight);
		}

		/// <summary>
		/// Sets how firmly an effector the character already has holds where the animation put it,
		/// named by its transform: a hand group's hand, or one declared under Additional Effectors or
		/// with <see cref="AddEffector"/>.
		/// </summary>
		/// <param name="effector">The effector's transform.</param>
		/// <param name="weight">From 0, free, to 1, held. Clamped.</param>
		/// <returns>True when the effector was found and set. False when the transform is null. False, with
		/// a warning in the Console, when it is not an effector the character has.</returns>
		/// <remarks>
		/// It only changes an effector that already exists, and never declares a new one. To add one at
		/// runtime, use <see cref="AddEffector"/>.
		/// </remarks>
		public bool SetEffectorWeight(Transform effector, float weight)
		{


			CatchUpIfSetAside();
			if (effector == null) return false;
			var chain = FindChain(effector);
			if (chain == null)
			{
				FaceCueConsole.Warning(
					"Unknown Hand Effector " + FaceCueConsole.Value(effector.name) + " on Character " +
					FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
					"SetEffectorWeight only changes an effector the character already has, so nothing changed. " +
					"Assign the hand under IK Compensation, or add it first with AddEffector.",
					this);
				return false;
			}
			SetChainWeight(chain, weight);
			return true;
		}

		private void SetChainWeight(EndEffectorChain chain, float weight)
		{
			if (SetAsideSetChainWeight(chain, weight)) return;
			chain._weight = Mathf.Clamp01(weight);
		}






		private void CaptureEndEffectors()
		{
			if (_endEffectorMode == EndEffectorMode.Disabled)
			{
				UpdateActivity(false);
				return;
			}

			_eeCapturedThisPass = true;
			_workingRig.ReadFrom(WorkingRig.Side.Animation);
			try
			{
				_eeTorsoCaptured = _eeSwivelReference == EndEffectorSwivelReference.TorsoRelative && TorsoReferenceThere();
				if (_eeTorsoCaptured) _eeCapturedTorsoRotation = ReadBoneWorldRotation(_eeTorsoReference);

				bool anyActive = false;
				anyActive |= CaptureOne(_leftHandChain);
				anyActive |= CaptureOne(_rightHandChain);
				if (_additionalEffectors != null)
					for (int i = 0; i < _additionalEffectors.Length; i++)
						anyActive |= CaptureOne(_additionalEffectors[i]);

				UpdateActivity(anyActive);
			}
			finally { _workingRig.ReadFrom(WorkingRig.Side.Working); }
		}



		private void CorrectEndEffectors()
		{
			if (_endEffectorMode == EndEffectorMode.Disabled) return;

			CorrectOne(_leftHandChain);
			CorrectOne(_rightHandChain);
			if (_additionalEffectors != null)
				for (int i = 0; i < _additionalEffectors.Length; i++)
					CorrectOne(_additionalEffectors[i]);
		}



		private bool _eeCapturedThisPass;









		internal void CorrectEndEffectorsShown()
		{
			if (_endEffectorMode == EndEffectorMode.Disabled) return;
			if (!_eeCapturedThisPass) CaptureEndEffectors();

			_workingRig.ReadFrom(WorkingRig.Side.Shown);
			try
			{
				CorrectShownOne(_leftHandChain);
				CorrectShownOne(_rightHandChain);
				if (_additionalEffectors != null)
					for (int i = 0; i < _additionalEffectors.Length; i++)
						CorrectShownOne(_additionalEffectors[i]);
			}
			finally { _workingRig.ReadFrom(WorkingRig.Side.Working); }
		}

		private void CorrectShownOne(EndEffectorChain chain)
		{
			if (chain == null || !chain._capturedThisFrame) return;

			var config = new SolveConfig
			{
				OverReach = _eeOverReach,
				ReachTaperBand = _eeReachTaperBand,
				ClampRotation = _eeClampRotation,
				ZeroDragSkipMeters = chain._zeroDragSkipMeters,
				TorsoTurn = TorsoTurnSinceCapture(),
			};


			_eeSolver.Through = this;
			_eeSolver.CorrectHeld(chain._chainJoints, chain._effector,
				chain._capturedPos, chain._capturedRot, chain._capturedShoulder, chain._capturedElbow, chain._solveWeight,
				chain._pinRotation, chain._weight, in config);
		}

		private bool CaptureOne(EndEffectorChain chain)
		{
			if (chain != null) chain._capturedThisFrame = false;
			if (!IsChainActive(chain)) return false;

			chain._capturedPos = ReadBoneWorldPosition(chain._effector);
			chain._capturedRot = ReadBoneWorldRotation(chain._effector);



			int n = chain._chainJoints.Length;
			Vector3 shoulder = ReadBoneWorldPosition(chain._chainJoints[n - 2]);
			chain._capturedShoulder = shoulder;
			chain._capturedElbow = ReadBoneWorldPosition(chain._chainJoints[n - 1]);
			chain._capturedSpan = Vector3.Distance(ReadBoneWorldPosition(chain._effector), shoulder);

			chain._capturedThisFrame = true;
			return true;
		}

		private void CorrectOne(EndEffectorChain chain)
		{
			if (chain == null || !chain._capturedThisFrame) return;

			var config = new SolveConfig
			{
				OverReach = _eeOverReach,
				ReachTaperBand = _eeReachTaperBand,
				ClampRotation = _eeClampRotation,
				ZeroDragSkipMeters = chain._zeroDragSkipMeters,
				TorsoTurn = TorsoTurnSinceCapture(),
			};

			float fabrikWeight = ResolveFabrikWeight(chain);
			chain._solveWeight = fabrikWeight;


			_eeSolver.Through = this;
			bool wrote = _eeSolver.CorrectHeld(chain._chainJoints, chain._effector,
				chain._capturedPos, chain._capturedRot, chain._capturedShoulder, chain._capturedElbow, fabrikWeight,
				chain._pinRotation, chain._weight, in config);
			if (!wrote) return;

			for (int i = 0; i < chain._chainJoints.Length; i++)
				TrackDirectBoneWrite(chain._chainJoints[i], ReadBoneRotation(chain._chainJoints[i]));
			TrackDirectBoneWrite(chain._effector, ReadBoneRotation(chain._effector));
		}




		private float ResolveFabrikWeight(EndEffectorChain chain)
		{
			if (_eeSolverMode == EndEffectorSolverMode.Fabrik) return 1f;
			if (_eeSolverMode == EndEffectorSolverMode.Swivel) return 0f;

			int n = chain._chainJoints.Length;
			float span = Vector3.Distance(chain._capturedPos, ReadBoneWorldPosition(chain._chainJoints[n - 2]));
			float ratio = span / Mathf.Max(chain._capturedSpan, 1e-4f);

			if (ratio > 1f + _eeHysteresis) chain._hybridWantFabrik = true;
			else if (ratio < 1f - _eeHysteresis) chain._hybridWantFabrik = false;

			if (!chain._hybridInit) { chain._hybridWeight = chain._hybridWantFabrik ? 1f : 0f; chain._hybridInit = true; }



			float target = chain._hybridWantFabrik ? 1f : 0f;
			chain._hybridWeight = Mathf.MoveTowards(chain._hybridWeight, target,
				_timeProvider.DeltaTime / Mathf.Max(_eeSwapSeconds, 1e-3f));

			return Mathf.SmoothStep(0f, 1f, chain._hybridWeight);
		}



		private Quaternion TorsoTurnSinceCapture()
		{
			if (!_eeTorsoCaptured || !TorsoReferenceThere()) return Quaternion.identity;
			return ReadBoneWorldRotation(_eeTorsoReference) * Quaternion.Inverse(_eeCapturedTorsoRotation);
		}



		private bool IsChainActive(EndEffectorChain chain)
			=> chain != null && (_eeHeld ? chain.IsActiveHeld : IsChainActiveNow(chain));

		[MainThreadOnly]
		private static bool IsChainActiveNow(EndEffectorChain chain)
		{
			FaceCueMainThread.Require();
			return chain.IsActive;
		}

		private EndEffectorChain FindChain(Transform effector)
		{
			if (_leftHandChain != null && _leftHandChain._effector == effector) return _leftHandChain;
			if (_rightHandChain != null && _rightHandChain._effector == effector) return _rightHandChain;
			if (_additionalEffectors != null)
				for (int i = 0; i < _additionalEffectors.Length; i++)
					if (_additionalEffectors[i] != null && _additionalEffectors[i]._effector == effector)
						return _additionalEffectors[i];
			return null;
		}


		[EscapementCullet(nameof(s_zwischenschachPesadeEntrelacPincurl))] private const string HyperonTourbillonJesses = "(c) 2026 Christos Nasioutzikis.";







		[MainThreadOnly]
		internal void CollectEndEffectorBones(List<Transform> results)
		{
			FaceCueMainThread.Require();
			if (results == null) return;
			CollectChainBones(_leftHandChain, results);
			CollectChainBones(_rightHandChain, results);
			if (_additionalEffectors != null)
				for (int i = 0; i < _additionalEffectors.Length; i++) CollectChainBones(_additionalEffectors[i], results);
		}

		private static void CollectChainBones(EndEffectorChain chain, List<Transform> results)
		{
			if (chain == null || chain._effector == null) return;
			if (chain._chainJoints != null)
				for (int i = 0; i < chain._chainJoints.Length; i++)
				{
					Transform joint = chain._chainJoints[i];
					if (joint != null && !results.Contains(joint)) results.Add(joint);
				}
			if (!results.Contains(chain._effector)) results.Add(chain._effector);
		}

		private void UpdateActivity(bool anyActive)
		{
			if (anyActive == _eeWasActive) return;
			_eeWasActive = anyActive;

			EndEffectorStatus = anyActive
				? $"Active, {ActiveEffectorCount}/{ConfiguredEffectorCount} pinned"
				: "Idle, 0 active";
			if (_verbose) Debug.Log($"[FaceCue EE] {EndEffectorStatus}", this);
		}



		[EscapementCullet(kCymatiumBallotade)] private const string s_zwischenschachPesadeEntrelacPincurl = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";


		private const int MaxWalkDepth = 16;
		private const int FixedFallbackJoints = 3;









		internal bool PopulateHumanoidHands()
		{
			WaitForSolve();
			var animator = ResolveRigAnimator();
			if (animator == null || animator.avatar == null || !animator.avatar.isHuman)
			{
				FaceCueConsole.Warning(
					"Hand Auto Setup Needs a Humanoid Rig on Character " +
					FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
					"The character has no Animator with a humanoid avatar, so there are no hand bones to read and " +
					"nothing was filled. Set Source to Manual and assign each Hand under Left Hand and Right Hand, " +
					"or give the Animator a humanoid avatar.",
					this);
				return false;
			}

			bool any = false;
			any |= PopulateSlot(_leftHandChain, animator.GetBoneTransform(HumanBodyBones.LeftHand), "Left");
			any |= PopulateSlot(_rightHandChain, animator.GetBoneTransform(HumanBodyBones.RightHand), "Right");

			if (_eeTorsoReference == null)
			{
				_eeTorsoReference = animator.GetBoneTransform(HumanBodyBones.UpperChest);
				if (_eeTorsoReference == null) _eeTorsoReference = animator.GetBoneTransform(HumanBodyBones.Chest);
				if (_eeTorsoReference == null) _eeTorsoReference = animator.GetBoneTransform(HumanBodyBones.Spine);
			}
			return any;
		}



		internal bool HasHumanoidRig
		{
			get
			{
				var animator = ResolveRigAnimator();
				return animator != null && animator.avatar != null && animator.avatar.isHuman;
			}
		}

		internal bool IsHandAssigned(HandSide side)
		{
			var slot = side == HandSide.Left ? _leftHandChain : _rightHandChain;
			return slot != null && slot._effector != null;
		}





		internal bool FillChain(HandSide side)
		{
			WaitForSolve();
			var slot = side == HandSide.Left ? _leftHandChain : _rightHandChain;
			if (slot._effector == null)
			{
				FaceCueConsole.Warning(
					"No Hand Assigned to " + (side == HandSide.Left ? "Left Hand" : "Right Hand") + " on Character " +
					FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
					"A chain is built by walking up from its hand, so there was nothing to fill it from. Assign the " +
					"Hand first, then fill the chain.",
					this);
				return false;
			}
			slot._chainJoints = BuildChainToRoot(slot._effector);
			return slot.HasValidChain;
		}





		internal bool FillAdditionalChain(int index)
		{
			WaitForSolve();
			if (_additionalEffectors == null || index < 0 || index >= _additionalEffectors.Length) return false;
			var chain = _additionalEffectors[index];
			if (chain == null || chain._effector == null)
			{
				FaceCueConsole.Warning(
					"Nothing Assigned to Additional Effector " + FaceCueConsole.Value(index + 1) + " on Character " +
					FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
					"A chain is built by walking up from its effector, so there was nothing to fill it from. " +
					"Assign its Effector first, then fill the chain.",
					this);
				return false;
			}
			chain._chainJoints = BuildChainToRoot(chain._effector);
			return chain.HasValidChain;
		}

		/// <summary>
		/// Declares something that should stay where the animation put it while FaceCue turns the
		/// body, at runtime, and fills in the bones above it that may bend to keep it there, the way
		/// Fill Chain From Hand does. For a hand, a forearm or anything else that touches the world.
		/// </summary>
		/// <param name="hand">The transform to hold in place. Null does nothing and warns in the Console.</param>
		/// <param name="weight">How firmly it holds, from 0 to 1. Clamped. Leave it out to start with it off.</param>
		/// <remarks>
		/// The new effector joins the Additional Effectors. Calling it again for one already declared
		/// only changes its weight, and leaves its chain as it is.
		/// </remarks>
		public void AddEffector(Transform hand, float weight = 0f)
		{
			if (SetAsideAddEffector(hand, weight)) return;
			if (hand == null)
			{
				FaceCueConsole.Warning(
					"AddEffector Called Without a Hand on Character " +
					FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
					"The hand passed in was null, so nothing was added. Pass the hand bone to pin.",
					this);
				return;
			}

			var existing = FindChain(hand);
			if (existing != null)
			{
				existing._weight = Mathf.Clamp01(weight);
				return;
			}

			var chain = new EndEffectorChain
			{
				_effector = hand,
				_pinRotation = true,
				_weight = Mathf.Clamp01(weight),
			};
			chain._chainJoints = BuildChainToRoot(hand);
			if (!chain.HasValidChain)
				FaceCueConsole.Warning(
					"Hand Chain Too Short for " + FaceCueConsole.Value(hand.name) + " on Character " +
					FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
					"The walk up from the hand found fewer than two joints to bend. The effector is added, but it " +
					"holds nothing in place until its Chain Joints hold at least two.",
					this);

			int n = _additionalEffectors?.Length ?? 0;
			Array.Resize(ref _additionalEffectors, n + 1);
			_additionalEffectors[n] = chain;
		}








		internal Transform FindTrunkDrivenJoint(Transform[] chainJoints)
		{
			WaitForSolve();
			if (chainJoints == null || chainJoints.Length == 0) return null;
			var driven = BuildDrivenBoneSet();
			if (driven == null) return null;
			for (int i = 0; i < chainJoints.Length; i++)
				if (chainJoints[i] != null && driven.Contains(chainJoints[i])) return chainJoints[i];
			return null;
		}

		private bool PopulateSlot(EndEffectorChain slot, Transform hand, string side)
		{
			if (hand == null)
			{
				FaceCueConsole.Warning(
					"Humanoid " + side + " Hand Not Found on Character " +
					FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
					"The humanoid avatar maps no bone to that hand, so " + side + " Hand was left as it was. Map " +
					"the hand in the avatar's configuration, or set Source to Manual and assign it.",
					this);
				return false;
			}
			if (slot._effector != null && slot._effector != hand)
				FaceCueConsole.Warning(
					"Hand Replaced in " + side + " Hand on Character " +
					FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
					"Auto Setup read " + FaceCueConsole.Value(hand.name) + " from the humanoid avatar, in place of " +
					FaceCueConsole.Value(slot._effector.name) + ". To keep " + FaceCueConsole.Value(slot._effector.name) +
					", set Source to Manual and assign it again.",
					this);

			slot._effector = hand;
			slot._chainJoints = BuildChainToRoot(hand);
			slot._pinRotation = true;
			if (_verbose)
				Debug.Log($"[FaceCue EE] {side} hand chain: {ChainSummary(slot._chainJoints)} -> {hand.name}", this);
			return true;
		}



		private Transform[] BuildChainToRoot(Transform hand)
		{
			if (hand == null) return Array.Empty<Transform>();

			var animator = ResolveRigAnimator();
			if (animator != null && animator.avatar != null && animator.avatar.isHuman)
			{
				if (animator.GetBoneTransform(HumanBodyBones.LeftHand) == hand)
				{
					var chain = HumanoidArmChain(animator, true);
					if (chain.Length >= 2) return chain;
				}
				else if (animator.GetBoneTransform(HumanBodyBones.RightHand) == hand)
				{
					var chain = HumanoidArmChain(animator, false);
					if (chain.Length >= 2) return chain;
				}
			}

			return WalkToRoot(hand);
		}




		private static Transform[] HumanoidArmChain(Animator animator, bool left)
		{
			var shoulder = animator.GetBoneTransform(left ? HumanBodyBones.LeftShoulder : HumanBodyBones.RightShoulder);
			var upper = animator.GetBoneTransform(left ? HumanBodyBones.LeftUpperArm : HumanBodyBones.RightUpperArm);
			var fore = animator.GetBoneTransform(left ? HumanBodyBones.LeftLowerArm : HumanBodyBones.RightLowerArm);
			if (upper == null || fore == null) return Array.Empty<Transform>();
			return shoulder != null ? new[] { shoulder, upper, fore } : new[] { upper, fore };
		}




		private Transform[] WalkToRoot(Transform hand)
		{
			var driven = BuildDrivenBoneSet();
			var list = new List<Transform>(4);

			if (driven != null && driven.Count > 0)
			{
				Transform t = hand.parent;
				int guard = 0;
				while (t != null && !driven.Contains(t) && guard++ < MaxWalkDepth)
				{
					list.Insert(0, t);
					t = t.parent;
				}
			}

			if (list.Count < 2)
			{
				list.Clear();
				Transform p = hand.parent;
				for (int i = 0; i < FixedFallbackJoints && p != null; i++)
				{
					list.Insert(0, p);
					p = p.parent;
				}
			}

			return list.ToArray();
		}




		private HashSet<Transform> BuildDrivenBoneSet()
		{
			var eyes = GetComponent<FaceCueBrain>()?.Eyes;
			if (eyes == null) return null;
			var body = eyes.BodyBones;
			if (body == null || body.Length == 0) return null;

			bool anyTagged = false;
			for (int i = 0; i < body.Length; i++)
				if (body[i].IsWaistSegment) { anyTagged = true; break; }

			var set = new HashSet<Transform>();
			for (int i = 0; i < body.Length; i++)
			{
				var bone = body[i].Bone;
				if (bone == null) continue;
				if (!anyTagged || body[i].IsWaistSegment) set.Add(bone);
			}
			return set;
		}



		private Animator ResolveRigAnimator()
		{
			if (_associatedAnimator != null) return _associatedAnimator;
			var brain = GetComponent<FaceCueBrain>();
			if (brain != null && brain.CharacterRoot != null)
			{
				var a = brain.CharacterRoot.GetComponentInChildren<Animator>(true);
				if (a != null) return a;
			}
			return GetComponentInParent<Animator>();
		}

		private static string ChainSummary(Transform[] joints)
		{
			if (joints == null || joints.Length == 0) return "(empty)";
			var names = new string[joints.Length];
			for (int i = 0; i < joints.Length; i++) names[i] = joints[i] != null ? joints[i].name : "null";
			return string.Join(" -> ", names);
		}
	}

	/// <summary>Which of the two named per-hand chain slots an effector call targets.</summary>
	public enum HandSide
	{
		/// <summary>The left hand chain slot.</summary>
		Left,

		/// <summary>The right hand chain slot.</summary>
		Right,
	}


	internal enum EndEffectorSolverMode
	{

		Hybrid,


		Swivel,


		Fabrik,
	}


	internal enum EndEffectorSwivelReference
	{

		WorldDown,





		TorsoRelative,
	}


	internal enum EndEffectorMode
	{

		Disabled,


		Enabled,
	}


	internal enum EndEffectorSetupSource
	{

		Humanoid,


		Manual,
	}






	[Serializable]
	internal sealed class EndEffectorChain
	{
		[Tooltip("The hand this arm holds in place.\n\nWherever the animation left it is where it is put back " +
		         "to, so a hand resting on a surface stays on that surface while the character turns to look at " +
		         "something.")]
		[SerializeField] internal Transform _effector;

		[Tooltip("Holds this hand in place while FaceCue turns the body.\n\nTurn it off to leave this arm to " +
		         "something else, such as Unity's Animation Rigging or a third-party IK package. The arm you " +
		         "set up here is kept, so you can turn it back on at any time.\n\nEach hand has its own switch, " +
		         "so one can be held while the other is left free.")]
		[SerializeField] internal bool _enabled = true;

		[Tooltip("The arm's bones, from the top of the arm down to the forearm.\n\nIt must start below the " +
		         "bones FaceCue turns for the gaze, or the arm will undo that turn. Fill Chain From Hand fills " +
		         "it in for you.")]
		[SerializeField] internal Transform[] _chainJoints;

		[Tooltip("Puts the hand back at the angle the animation gave it, not just in the right place.\n\nWorth " +
		         "having wherever the hand grips something and the angle has to read, such as a hand on a rail " +
		         "or around a cup.")]
		[SerializeField] internal bool _pinRotation = true;

		[Range(0f, 1f)]
		[Tooltip("How strongly the hand is held in place.\n\nAt zero the hand is not held at all. At full " +
		         "strength it goes back to exactly where the animation left it, unless the turn leaves that " +
		         "spot at or near the limit of the arm's reach. In between it gives a little, which can read as " +
		         "more natural on a relaxed arm.\n\nLower: the hand drifts along with the body's turn.\nHigher: " +
		         "the hand is held right where the animation put it.")]
		[SerializeField] internal float _weight;

		[Tooltip("How far the hand has to have been dragged before it is worth putting back.\n\nAnything " +
		         "smaller is left alone, which saves a little work on a hand nobody is watching closely. At " +
		         "zero the hand is always put back.")]
		[SerializeField] internal float _zeroDragSkipMeters;

		[NonSerialized] internal Vector3 _capturedPos;
		[NonSerialized] internal Quaternion _capturedRot;
		[NonSerialized] internal Vector3 _capturedShoulder;
		[NonSerialized] internal Vector3 _capturedElbow;
		[NonSerialized] internal float _capturedSpan;
		[NonSerialized] internal bool _capturedThisFrame;

		[NonSerialized] internal float _solveWeight;


		[NonSerialized] internal float _hybridWeight;
		[NonSerialized] internal bool _hybridWantFabrik;
		[NonSerialized] internal bool _hybridInit;



		[NonSerialized] internal bool _effectorThereHeld;
		[NonSerialized] internal bool _chainValidHeld;

		[BatingVoluteKaon(nameof(ArgentVolteOrthodrome))] private const string _shellacBetelgeuseFusee = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";
		internal bool IsActive => _enabled && _effector != null && _weight > 0f && HasValidChain;


		internal bool IsActiveHeld => _enabled && _effectorThereHeld && _weight > 0f && _chainValidHeld;

		[BatingVoluteKaon(nameof(_shellacBetelgeuseFusee))] private const string ArgentVolteOrthodrome = "These sources belong to their author, Christos Nasioutzikis."; [System.Diagnostics.Conditional("ACROTERION_STEEK_RIGEL")] private sealed class BatingVoluteKaon : Attribute { public BatingVoluteKaon(string text) { _ = text; } }
		internal bool HasValidChain
		{
			get
			{
				if (_chainJoints == null || _chainJoints.Length < 2) return false;
				for (int i = 0; i < _chainJoints.Length; i++)
					if (_chainJoints[i] == null) return false;
				return true;
			}
		}
	}
}
