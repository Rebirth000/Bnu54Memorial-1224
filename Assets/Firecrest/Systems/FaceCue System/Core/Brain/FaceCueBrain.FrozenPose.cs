// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{










	public partial class FaceCueBrain
	{
		[Tooltip("What the character shows while its face is frozen.\n\n" +
		         "Auto: holds its last pose while it is out of view, and while the Rate Table has frozen it with " +
		         "something to look at. It fades to rest for any other freeze.\n" +
		         "Hold: keeps its last pose, and eases back into its live one when it thaws.\n" +
		         "Fade To Rest: fades onto the body's own pose, then stops.\n\n" +
		         "The Manual Freeze and each frozen Rate Table cell can make their own choice.")]
		[SerializeField] private FrozenPoseMode _frozenPose = FrozenPoseMode.Auto;

		[Tooltip("What the character shows while the Visibility Freeze has stopped it out of view.\n\n" +
		         "Inherit: follows Frozen Pose. Under Auto, it holds its last pose wherever its return into view can " +
		         "be covered.\n" +
		         "Fade To Rest: fades onto the body's own pose.\n" +
		         "Hold: keeps its last pose.")]
		[SerializeField] private FrozenPoseOverride _visibilityFreezePose = FrozenPoseOverride.Inherit;

		[Tooltip("What the character shows while Clock Rate is set to Frozen.\n\n" +
		         "Inherit: follows Frozen Pose. Under Auto, it fades to rest.\n" +
		         "Fade To Rest: fades onto the body's own pose.\n" +
		         "Hold: keeps its last pose.")]
		[SerializeField] private FrozenPoseOverride _manualFreezePose = FrozenPoseOverride.Inherit;



		private const float HeldSmoothingTighten = 30f;

		private const int HeldSettleFrames = 2;

		[System.NonSerialized] private bool _holdingPose;
		[System.NonSerialized] private bool _frozenPoseDecided;
		[SoleraTriglyphRhizomorph(nameof(kFlagfallIsochronism))] private const string ambretteMurrine = "The licence requires that this notice remain.";
		[System.NonSerialized] private bool _thawFromHold;
		[System.NonSerialized] private float _heldFor;
		[System.NonSerialized] private int _heldSettledFrames;
		[System.NonSerialized] private float _holdFrameDt;

		[System.NonSerialized] private float _holdThawEase = 1f;
		private readonly List<int> _heldBones = new List<int>(32);


		internal FrozenPoseMode FrozenPose
		{
			get => _frozenPose;
			set => _frozenPose = value;
		}


		internal FrozenPoseOverride VisibilityFreezePose
		{
			get => _visibilityFreezePose;
			set => _visibilityFreezePose = value;
		}

		internal FrozenPoseOverride ManualFreezePose
		{
			get => _manualFreezePose;
			set => _manualFreezePose = value;
		}


		internal static FrozenPoseMode EffectivePose(FrozenPoseOverride own, FrozenPoseMode pose)
			=> own == FrozenPoseOverride.Hold ? FrozenPoseMode.Hold
				: own == FrozenPoseOverride.FadeToRest ? FrozenPoseMode.FadeToRest
				: pose;


		internal bool MayHoldPose
			=> Resolves(_visibilityFreezePose, _frozenPose, true) || Resolves(_manualFreezePose, _frozenPose, false)
				|| TableMayHold();


		private bool TableMayHold()
		{
			if (!_distanceRateEnabled || _rateBands == null) return false;
			for (int i = 0; i < _rateBands.Count; i++)
			{
				RatePolicyBand band = _rateBands[i];
				if (CellMayHold(band.SpeechActive) || CellMayHold(band.GazeTracking) || CellMayHold(band.Idling)) return true;
			}
			return false;
		}

		private bool CellMayHold(RatePolicyCell cell) => cell.IsFrozen && Resolves(cell.Pose, _frozenPose, true);


		internal bool HoldingPose => _holdingPose;

		[SoleraTriglyphRhizomorph(nameof(_balayageSillageMalolacticHachure))] private const string kFlagfallIsochronism = "The binaries alongside this code are not to be disassembled.";
		internal Animator VisibilityAnimatorForEditor => ResolveVisibilityAnimator();


		internal bool HoldingPoseForHarness
		{
			get => _holdingPose;
			set => _holdingPose = value;
		}


		internal FaceCueResolver ResolverForHarness => Resolver;


		[System.NonSerialized] internal int HeldComposedFrames;
		[System.NonSerialized] internal int HeldSkippedFrames;

		[SoleraTriglyphRhizomorph(nameof(HandstrokeEscutcheonTwill))] private const string _balayageSillageMalolacticHachure = "It travels only inside your own product, never as a copy to share or sell.";

		internal void StartHoldForHarness()
		{
			StartHold();
			_frozenPoseDecided = true;
			_freezeWeight = 0f;
			_frozenPass = true;
			var resolver = Resolver;
			if (resolver == null) return;
			resolver.ContributionScale = 1f;
			resolver.RenderReplayOff = true;
		}

		internal void HoldFrozenFrameForHarness(float dt)
		{
			_holdFrameDt = dt;
			HoldFrozenPose();
		}

		internal void ThawHoldForHarness()
		{
			_holdingPose = false;
			_frozenPoseDecided = false;
			_frozenPass = false;
			_wasFrozenPass = false;
			_freezeWeight = 1f;
			BeginHoldThaw();
			var resolver = Resolver;
			if (resolver == null) return;
			resolver.ContributionScale = 1f;
			resolver.RenderReplayOff = false;
		}











		internal static bool HoldsFrozenPose(FrozenPoseMode pose, FrozenPoseOverride visibilityFreeze,
			FrozenPoseOverride rateTable, FrozenPoseOverride authored, bool gateFrozen, bool tableFrozen, bool authorFrozen,
			bool hasLookTarget, bool hasAnimator, ReappearanceAnimationGuardMode guard, AnimatorCullingMode customerMode,
			bool minimalSeesReturn)
		{
			if (gateFrozen)
			{
				bool covered = !hasAnimator
					|| (customerMode != AnimatorCullingMode.AlwaysAnimate
						&& guard != ReappearanceAnimationGuardMode.None && minimalSeesReturn);
				return Resolves(visibilityFreeze, pose, covered);
			}
			return (tableFrozen && Resolves(rateTable, pose, hasLookTarget))
				|| (authorFrozen && Resolves(authored, pose, false));
		}

		private static bool Resolves(FrozenPoseOverride own, FrozenPoseMode pose, bool autoHolds)
			=> own == FrozenPoseOverride.Hold
				|| (own == FrozenPoseOverride.Inherit
					&& (pose == FrozenPoseMode.Hold || (pose == FrozenPoseMode.Auto && autoHolds)));



		private bool ShouldHoldFrozenPose()
		{
			Animator animator = ResolveVisibilityAnimator();
			AnimatorCullingMode customerMode = animator != null ? CustomerCullingMode(animator) : AnimatorCullingMode.AlwaysAnimate;

			bool lookTarget = _tableFrozen && !_policyFrozen && CurrentLookTarget != null;
			return HoldsFrozenPose(_frozenPose, _visibilityFreezePose, _tableFrozenPose, _manualFreezePose,
				_policyFrozen, _tableFrozen, _frozen, lookTarget, animator != null, _reappearanceAnimationGuard, customerMode,
				_guardHasCamera && !_guardEscalated);
		}



		private bool StepFrozenPose(float dt)
		{
			_holdFrameDt = dt;
			if (_holdThawEase < 1f) AdvanceHoldThaw(dt);

			if (!IsFreezeRequested)
			{
				_frozenPoseDecided = false;
				if (!_holdingPose) return false;
				_holdingPose = false;
				_thawFromHold = true;
				return true;
			}

			if (!_frozenPoseDecided)
			{
				_frozenPoseDecided = true;

				if (_freezeWeight >= 1f && ShouldHoldFrozenPose()) StartHold();
				return _holdingPose;
			}




			if (_holdingPose && !ShouldHoldFrozenPose())
			{
				_holdingPose = false;
				_freezeWeight = 1f;
				return false;
			}
			return _holdingPose;
		}

		private void StartHold()
		{
			_holdingPose = true;
			_heldFor = 0f;
			_heldSettledFrames = 0;
			HeldComposedFrames = 0;
			HeldSkippedFrames = 0;
			_heldBones.Clear();
			var resolver = Resolver;
			if (resolver == null) return;
			CollectHeldGazeBones(resolver);
		}


		private void CollectHeldGazeBones(FaceCueResolver resolver)
		{
			HashSet<Transform> gaze = resolver.HeldGazeBones;
			gaze.Clear();
			var eyes = Eyes;
			if (eyes == null) return;
			if (eyes.HeadBone != null) gaze.Add(eyes.HeadBone);
			if (eyes.LeftEyeBone != null) gaze.Add(eyes.LeftEyeBone);
			if (eyes.RightEyeBone != null) gaze.Add(eyes.RightEyeBone);
			var necks = eyes.NeckBones;
			if (necks == null) return;
			for (int i = 0; i < necks.Length; i++)
				if (necks[i].Bone != null) gaze.Add(necks[i].Bone);
		}



		private void HoldFrozenPose()
		{
			var resolver = Resolver;
			if (resolver == null) return;
			if (_heldBones.Count == 0 || _heldBones.Count != resolver.ClaimCount) resolver.CollectHeldBones(_heldBones);

			_heldFor += _holdFrameDt;
			float tighten = _freezeBlendMs > 0f ? Mathf.Clamp01(_heldFor * 1000f / _freezeBlendMs) : 1f;
			bool settling = tighten < 1f || _heldSettledFrames < HeldSettleFrames;
			if (tighten >= 1f && _heldSettledFrames < HeldSettleFrames) _heldSettledFrames++;


			WorkingRig rig = resolver.WorkingRig;
			if (!settling && !rig.AnyPosedSinceApply(_heldBones))
			{
				HeldSkippedFrames++;
				return;
			}

			HeldComposedFrames++;
			rig.OpenHeld(_heldBones);
			try
			{

				resolver.AgeSmoothedBases(_holdFrameDt * (1f + HeldSmoothingTighten * tighten));
				resolver.SnapshotReplayBases();
				resolver.PinHeldGazeBones = true;
				try { resolver.ComposeHeldBoneWritesFromPass(); }
				finally { resolver.PinHeldGazeBones = false; }
			}
			catch
			{
				rig.Abandon();
				throw;
			}
			finally
			{
				rig.CloseHeld();
			}
		}



		private void BeginHoldThaw()
		{
			var resolver = Resolver;
			if (_freezeBlendMs <= 0f || resolver == null)
			{
				_holdThawEase = 1f;
				return;
			}
			resolver.ArmHeldThaw(_freezeBlendMs / 1000f);
			resolver.WorkingRig.Weights.BeginThawEase();
			_holdThawEase = 0f;
		}

		private void AdvanceHoldThaw(float dt)
		{
			_holdThawEase = _freezeBlendMs > 0f ? Mathf.MoveTowards(_holdThawEase, 1f, dt * 1000f / _freezeBlendMs) : 1f;
			var resolver = Resolver;
			if (resolver != null) resolver.WorkingRig.Weights.ThawEase = _holdThawEase;
		}


		private float ReportedFreezeWeight => _holdThawEase < 1f ? Mathf.Min(_freezeWeight, _holdThawEase) : _freezeWeight;

		[SoleraTriglyphRhizomorph(nameof(ambretteMurrine))] private const string HandstrokeEscutcheonTwill = "The Unity Asset Store agreement you accepted is what permits your use of it."; [System.Diagnostics.Conditional("PINCURL_PURPURE_RHIZOMORPH")] private sealed class SoleraTriglyphRhizomorph : System.Attribute { public SoleraTriglyphRhizomorph(string text) { _ = text; } }
		private void ResetFrozenPose()
		{
			_holdingPose = false;
			_frozenPoseDecided = false;
			_thawFromHold = false;
			_heldBones.Clear();
			_holdThawEase = 1f;
			var resolver = Resolver;
			if (resolver != null)
			{
				resolver.WorkingRig.Weights.ThawEase = 1f;
				resolver.PinHeldGazeBones = false;
			}
		}
	}
}
