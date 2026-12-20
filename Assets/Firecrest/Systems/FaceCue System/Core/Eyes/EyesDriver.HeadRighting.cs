// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
















	public partial class EyesDriver
	{




#if FACECUE_PROFILERMARKERS
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerRighting =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.Righting");
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerRightingDistribute =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.Righting.Distribute");
#endif





		internal enum IdleLevelingMode
		{

			None = 0,


			Internal = 1,


			All = 2,
		}

		[Tooltip("Keeps the head level while the character has nothing to look at.\n\n" +
		         "Leveling means lifting the head back toward how it sits when the " +
		         "character stands upright, undoing the tilt the body picks up when it " +
		         "leans or crouches.\n\n" +
		         "Off: the head rides whatever lean the body has.\n" +
		         "On: levels against the whole lean, the animation's own tilts " +
		         "included. A character whose animation leans on purpose may want Off.\n\n" +
		         "This answers a lean the body is holding. On the Biomechanical engine, " +
		         "Steady Against Being Moved answers movement instead, and the two work " +
		         "together.")]
		[SerializeField] private IdleLevelingMode _idleLevelingMode = IdleLevelingMode.All;



		private bool IdleLevelingActive => _idleLevelingMode != IdleLevelingMode.None;

		[Tooltip("Keeps the head level while the Simple engine is aiming at something.\n\n" +
		         "Off, the Simple engine levels only at rest, and while it is aiming the " +
		         "head rides whatever lean the body has.")]
		[SerializeField] private bool _cascadeTrackingRightingEnabled = false;




		private bool TrackingRightingEnabled => _chainDistributionMode switch
		{
			ChainDistribution.Cascade       => _cascadeTrackingRightingEnabled,
			ChainDistribution.Biomechanical => false,
			_ => false,
		};

		[Tooltip("DRAFT. How much of the body's lean the head undoes. 0 leaves the head riding the full lean, " +
		         "1 levels it off completely.\n\n" +
		         "A real head holds itself level while the neck has room, so it keeps looking out at the world rather " +
		         "than down with the body. Leveling stops where the head reaches Comfort Up against the chest, so in a " +
		         "deep lean or crouch the head keeps the rest of its tilt.\n\n" +
		         "Lower: a relaxed, loose character whose head settles with its body.\n" +
		         "Higher: a watchful character who keeps its head up and its eyes on the world.\n\n" +
		         "The correction is spread across the whole neck, not just the head joint. " +
		         "The same amount applies whether the character is idle or aiming.")]
		[SerializeField, Range(0f, 1f)] private float _rightingColumnGain = 1f;

		[Tooltip("DRAFT. How gently the head stops as it reaches the top of its comfortable range while it " +
		         "levels.\n\n" +
		         "Leveling never takes the head further back than Comfort Up. Over the last few degrees before " +
		         "that edge it slows into it, so it settles there rather than stopping dead.\n\n" +
		         "0 stops it right at the edge.")]
		[SerializeField, Range(0f, 15f)] private float _rightingComfortEaseDeg = 5f;

		[Tooltip("How quickly the leveling eases in. The head settles smoothly toward level rather than snapping " +
		         "there when the body leans or this feature is toggled.\n\n" +
		         "Shorter: the head finds level quickly.\n" +
		         "Longer: a slower, gentler settle.")]
		[SerializeField, Range(0f, 1500f)] private float _rightingEaseMs = 300f;

		[Tooltip("Makes the leveling follow the body's slow, sustained lean and ignore the " +
		         "small frame-to-frame wobble in the head's animation.\n\n" +
		         "On, a bit of animated head jitter no longer tugs at the leveling, so the " +
		         "correction reads as a steady postural hold. Off, the leveling reacts to " +
		         "every small movement of the head.")]
		[SerializeField] private bool _rightingSmoothingEnabled = true;

		[Tooltip("How hard the head's movement is smoothed before the leveling reads it. 0 turns the smoothing " +
		         "off, so the leveling follows the head exactly.\n\n" +
		         "Higher: steadier, but the leveling lags a little behind a fast lean.\n\n" +
		         "Only used when the smoothing above is on.")]
		[SerializeField, Range(0f, 500f)] private float _rightingSmoothingMs = 300f;

		[Tooltip("Tilts where 'level' sits, so the character can hold its head slightly up rather than dead " +
		         "level. 0 holds the head flat, positive settles it a touch up for a more alert, lifted carriage, " +
		         "negative settles it a touch down.\n\n" +
		         "The same tilt applies whether the character is idle or aiming.")]
		[SerializeField, Range(-30f, 30f)] private float _rightingGazeUpBiasDeg = 0f;

		[Tooltip("Makes the leveling go along with a lean the body takes to help a look, instead of fighting " +
		         "back to upright.\n\nOn, when the body leans in to help a look, the head levels onto that " +
		         "leaned posture, the natural carriage of a person settled into a lean. Off, the head keeps " +
		         "leveling toward upright and works against the lean.\n\nOnly that lean counts. The head still " +
		         "levels against a lean in the animation or from another system.\n\nIt shapes whichever " +
		         "leveling is running, so it changes nothing while no leveling is on.")]
		[SerializeField] private bool _rightingIntendedPostureEnabled = true;

		[Tooltip("How much the head holds true vertical when the body leans in on purpose.\n\n" +
		         "Lower: the head settles into that lean with the body.\nHigher: a steadier, more upright " +
		         "carriage that keeps level even mid-lean.")]
		[SerializeField, Range(0f, 1f)] private float _rightingGravityLevel01 = 0f;




		private float _rightingFraction;


		[System.NonSerialized] private float _rightingHeadOnTrunkElDeg = float.NaN;




		private Vector3 _rightingSmoothedHeadUp;
		private bool _rightingSmoothedHeadUpSeeded;



		private Quaternion _debugRightingReadPerturbation = Quaternion.identity;




		private bool _rightingPushActive;
		private bool _rightingPushIsIdle;





		private bool _rightingIdleDraining;



		private const float RightingDrainDoneFraction = 1e-4f;
		private Quaternion[] _rightingBoneDeltas = System.Array.Empty<Quaternion>();



		private float[] _rightingBoneLiftDeg = System.Array.Empty<float>();


		private float[] _rightingNeckAngles = System.Array.Empty<float>();



		private float _rightingHeadVerticalDeviationDeg = float.NaN;




		private float _rightingRefUpDevDeg = float.NaN;
		private float _rightingDroopDevDeg = float.NaN;
		private float _rightingCorrectionFullDeg = float.NaN;
		private float _rightingAppliedFactor;






		private Vector3 _rightingHeadUpLocal = Vector3.up;
		private bool _rightingHeadUpResolved;

		[BewitCringle(nameof(YarakNebariVolva))] private const string eyassOud = "You hold it under the Unity Asset Store agreement and its published terms."; [System.Diagnostics.Conditional("SILLAGE_BEWIT")] private sealed class BewitCringle : System.Attribute { public BewitCringle(string text) { _ = text; } }



		private Quaternion _rightingSettledParentWorld = Quaternion.identity;
		private bool _rightingSettledParentCaptured;






		private Quaternion _rightingNeckLiftInParent = Quaternion.identity;




		private Quaternion[] _rightingSettledWorlds = System.Array.Empty<Quaternion>();
		private bool _rightingSettledColumnCaptured;



		[BewitCringle(nameof(kOrrisHyperon))] private const string YarakNebariVolva = "No attempt may be made to derive the source of the compiled parts.";




		internal void DiagClearRightingState()
		{
			_rightingFraction = 0f;
			_rightingAppliedFactor = 0f;

			_rightingSmoothedHeadUp = Vector3.zero;
			_rightingSmoothedHeadUpSeeded = false;

			_rightingPushActive = false;
			_rightingPushIsIdle = false;



			_rightingBoneDeltas = System.Array.Empty<Quaternion>();
			_rightingBoneLiftDeg = System.Array.Empty<float>();
			_rightingSettledWorlds = System.Array.Empty<Quaternion>();

			_rightingHeadVerticalDeviationDeg = float.NaN;
			_rightingRefUpDevDeg = float.NaN;
			_rightingDroopDevDeg = float.NaN;
			_rightingCorrectionFullDeg = float.NaN;

			_rightingSettledParentWorld = Quaternion.identity;
			_rightingSettledParentCaptured = false;
			_rightingNeckLiftInParent = Quaternion.identity;
			_rightingSettledColumnCaptured = false;
			_rightingDrainGeomValid = false;
		}




		[System.NonSerialized] private Vector3 _rightingDrainAxis;
		[System.NonSerialized] private float _rightingDrainAngleDeg;
		[System.NonSerialized] private bool _rightingDrainGeomValid;



		private const float RightingMinLiftDeg = 0.05f;


		private const float RightingRolloffStartDeg = 80f;




		internal float RightingHeadVerticalDeviationDeg => _rightingHeadVerticalDeviationDeg;


		internal float RightingFraction
		{
			get
			{
				WaitForSolve();
				return _rightingFraction;
			}
		}


		internal float RightingReferenceUpDeviationDeg
		{
			get
			{
				WaitForSolve();
				return _rightingRefUpDevDeg;
			}
		}


		internal float RightingDroopDeviationDeg
		{
			get
			{
				WaitForSolve();
				return _rightingDroopDevDeg;
			}
		}

		[BewitCringle(MarblingRenvers)] private const string kOrrisHyperon = "Removing or changing this text is not allowed.";
		internal float RightingCorrectionFullDeg
		{
			get
			{
				WaitForSolve();
				return _rightingCorrectionFullDeg;
			}
		}


		internal float RightingAppliedFactor
		{
			get
			{
				WaitForSolve();
				return _rightingAppliedFactor;
			}
		}


		internal float RightingGazeUpBiasDeg => _rightingGazeUpBiasDeg;




		internal int RightingChainBoneCount => _rightingBoneLiftDeg.Length;







		internal float RightingBoneLiftDeg(int boneIndex)
			=> boneIndex >= 0 && boneIndex < _rightingBoneLiftDeg.Length ? _rightingBoneLiftDeg[boneIndex] : 0f;


		internal bool RightingIdleEnabled
		{
			get => IdleLevelingActive;
			set => _idleLevelingMode = value ? IdleLevelingMode.All : IdleLevelingMode.None;
		}


		internal IdleLevelingMode IdleLevelingModeSetting
		{
			get
			{
				WaitForSolve();
				return _idleLevelingMode;
			}
			set
			{
				if (SetAsideIdleLevelingModeSetting(value)) return;
				_idleLevelingMode = value;
			}
		}

		/// <summary>Whether the Simple engine levels the head while it aims. Settable at runtime.</summary>
		public bool CascadeTrackingRightingEnabled
		{
			get
			{
				CatchUpIfSetAside();
				return _cascadeTrackingRightingEnabled;
			}
			set
			{
				if (SetAsideCascadeTrackingRightingEnabled(value)) return;
				_cascadeTrackingRightingEnabled = value;
			}
		}


		internal float RightingColumnGain { get => _rightingColumnGain; set => _rightingColumnGain = Mathf.Clamp01(value); }


		internal float RightingComfortEaseDeg { get => _rightingComfortEaseDeg; set => _rightingComfortEaseDeg = Mathf.Max(0f, value); }


		internal float DiagRightingHeadOnTrunkElDeg => _rightingHeadOnTrunkElDeg;


		internal bool RightingSmoothingEnabled { get => _rightingSmoothingEnabled; set => _rightingSmoothingEnabled = value; }


		internal float RightingSmoothingMs { get => _rightingSmoothingMs; set => _rightingSmoothingMs = Mathf.Max(0f, value); }


		internal Quaternion DebugRightingReadPerturbation { get => _debugRightingReadPerturbation; set => _debugRightingReadPerturbation = value; }

		/// <summary>Whether righting levels onto the trunk band's own authored lean rather than fighting it. Independent of the idle leveling switch. Settable at runtime.</summary>
		public bool RightingIntendedPostureSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _rightingIntendedPostureEnabled;
			}
			set
			{
				if (SetAsideRightingIntendedPostureSetting(value)) return;
				_rightingIntendedPostureEnabled = value;
			}
		}

		/// <summary>The optional always-gravity pull of the leveling reference toward true vertical, 0 to 1, default off. Settable at runtime.</summary>
		public float RightingGravityLevelSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _rightingGravityLevel01;
			}
			set
			{
				if (SetAsideRightingGravityLevelSetting(value)) return;
				_rightingGravityLevel01 = Mathf.Clamp01(value);
			}
		}










		private void ComputeRightingTargets(bool idle, float dt, bool drain = false)
		{
#if FACECUE_PROFILERMARKERS
			using var _prof = s_MarkerRighting.Auto();
#endif

			_rightingPushIsIdle = idle;



			Quaternion ownNeckLift = _rightingNeckLiftInParent;
			_rightingNeckLiftInParent = Quaternion.identity;



			CaptureRestPosesIfNeeded();



			bool enabled = !drain && (idle ? IdleLevelingActive : TrackingRightingEnabled);
			float gain = Mathf.Clamp01(_rightingColumnGain);
			float targetFraction = enabled ? gain : 0f;
			float tau = Mathf.Max(0.001f, _rightingEaseMs * 0.001f);
			_rightingFraction += (targetFraction - _rightingFraction) * FacialSmoothing.EmaAlphaFromTau(tau, dt);

			if (!HeadThere || !_rightingHeadUpResolved || _rightingFraction < 1e-4f
			    || !_rightingSettledColumnCaptured)
			{
				_rightingPushActive = false;
				_rightingSmoothedHeadUpSeeded = false;
				ClearRightingDiagnostics();
				return;
			}



			Quaternion headParent = _rightingSettledParentCaptured
				? Quaternion.Inverse(ownNeckLift) * _rightingSettledParentWorld
				: ParentWorldOrIdentity(_headBone);









			if (drain && _rightingDrainGeomValid)
			{
				float drainLiftDeg = _rightingFraction * _rightingDrainAngleDeg;
				if (drainLiftDeg < RightingMinLiftDeg)
				{
					_rightingPushActive = false;
					_rightingDrainGeomValid = false;
					ClearRightingDiagnostics();
					return;
				}
				DistributeRightingLift(_rightingDrainAxis, drainLiftDeg);
				_rightingPushActive = true;
				_rightingAppliedFactor = _rightingFraction;
				return;
			}

			Quaternion droopBase = RightingBasePose(_headBone);
			Quaternion headRead = idle
				? droopBase
				: Quaternion.Slerp(droopBase, _smoothedHeadLookat, HeadPushWeight());
			Vector3 currentHeadUp = (headParent * headRead) * _rightingHeadUpLocal;
			currentHeadUp = _debugRightingReadPerturbation * currentHeadUp;
			currentHeadUp = SmoothRightingRead(currentHeadUp, dt);
			Vector3 targetUp = ResolveRightingUprightUp(headParent);

			float fullAngleDeg = FacialAngle.Between(currentHeadUp, targetUp);
			Vector3 axis = Vector3.Cross(currentHeadUp, targetUp);


			if (fullAngleDeg < RightingMinLiftDeg || axis.sqrMagnitude < 1e-10f || fullAngleDeg >= 90f)
			{
				_rightingPushActive = false;
				_rightingDrainGeomValid = false;
				ClearRightingDiagnostics();
				return;
			}
			axis.Normalize();



			float rolloff = Mathf.Clamp01((90f - fullAngleDeg) / (90f - RightingRolloffStartDeg));
			float liftAngleDeg = _rightingFraction * rolloff * fullAngleDeg;
			liftAngleDeg = CapRightingLiftAtHeadComfort(axis, liftAngleDeg,
				(headParent * headRead) * HeadOpticalFwd);
			if (liftAngleDeg < RightingMinLiftDeg)
			{
				_rightingPushActive = false;
				_rightingDrainGeomValid = false;
				ClearRightingDiagnostics();
				return;
			}

			_rightingDrainAxis = axis;
			_rightingDrainAngleDeg = rolloff * fullAngleDeg;
			_rightingDrainGeomValid = true;
			DistributeRightingLift(axis, liftAngleDeg);
			_rightingPushActive = true;



			Vector3 headUpAfter = Quaternion.AngleAxis(liftAngleDeg, axis) * currentHeadUp;
			_rightingHeadVerticalDeviationDeg = FacialAngle.Between(headUpAfter, Vector3.up);
			_rightingRefUpDevDeg = FacialAngle.Between(targetUp, Vector3.up);
			_rightingDroopDevDeg = FacialAngle.Between(currentHeadUp, Vector3.up);
			_rightingCorrectionFullDeg = fullAngleDeg;
			_rightingAppliedFactor = _rightingFraction * rolloff;
		}






		private float CapRightingLiftAtHeadComfort(Vector3 axis, float liftDeg, Vector3 headFwd)
		{
			Vector3 up = ResolveCharacterUp();
			float trunkEl = ElevationOffDeg(ResolveTrunkReferenceForward(), up);
			float fromEl = ElevationOffDeg(headFwd, up) - trunkEl;
			float toEl = ElevationOffDeg(Quaternion.AngleAxis(liftDeg, axis) * headFwd, up) - trunkEl;
			_rightingHeadOnTrunkElDeg = toEl;

			if (toEl <= fromEl + 1e-4f) return liftDeg;
			ResolveBiomechanicalComfortPitchLimits(0f, out _, out float comfortUp);
			float allowedEl = SoftCapDeg(toEl, comfortUp, Mathf.Max(0f, _rightingComfortEaseDeg));
			if (allowedEl >= toEl) return liftDeg;
			if (fromEl >= allowedEl) return 0f;

			float capped = liftDeg * (allowedEl - fromEl) / (toEl - fromEl);
			_rightingHeadOnTrunkElDeg = allowedEl;
			return capped;
		}


		private static float SoftCapDeg(float valueDeg, float capDeg, float bandDeg)
		{
			if (bandDeg < 1e-4f) return Mathf.Min(valueDeg, capDeg);
			float x = valueDeg - (capDeg - bandDeg);
			if (x <= 0f) return valueDeg;
			if (x >= 2f * bandDeg) return capDeg;
			return capDeg - bandDeg + x - x * x / (4f * bandDeg);
		}


		private static float ElevationOffDeg(Vector3 dir, Vector3 up)
		{
			float m = dir.magnitude * up.magnitude;
			if (m < 1e-8f) return 0f;
			return Mathf.Asin(Mathf.Clamp(Vector3.Dot(dir, up) / m, -1f, 1f)) * Mathf.Rad2Deg;
		}





		private void DistributeRightingLift(Vector3 worldAxis, float liftAngleDeg)
		{
#if FACECUE_PROFILERMARKERS
			using var _prof = s_MarkerRightingDistribute.Auto();
#endif

			int neckN = _neckBones != null ? _neckBones.Length : 0;
			EnsureRightingColumnSized(neckN + 1);

			float[] neckAngles = _rightingNeckAngles;







			Vector3 characterUp = ResolveCharacterUp();
			Vector3 characterFwd = ResolveTrunkReferenceForward();





			Vector3 characterRight = Vector3.Cross(characterUp, characterFwd);
			float liftPitchSignedDeg = characterRight.sqrMagnitude > 1e-12f
				? liftAngleDeg * Vector3.Dot(worldAxis.normalized, characterRight.normalized)
				: liftAngleDeg;
			ChainShare share = ResolveChainShare(liftPitchSignedDeg);
			float headFrac = BlendShareForAxis(share, worldAxis, characterUp, characterFwd);
			float headAngle = headFrac * liftAngleDeg;


			Vector3 axisN = worldAxis.normalized;
			float turnness = Mathf.Abs(Vector3.Dot(axisN, characterUp.normalized));
			Vector3 fwdPlanar = Vector3.ProjectOnPlane(characterFwd, characterUp);
			float rollness = fwdPlanar.sqrMagnitude < 1e-12f
				? 0f
				: Mathf.Abs(Vector3.Dot(axisN, fwdPlanar.normalized));
			for (int i = 0; i < neckN; i++)
			{
				NeckChainShare n = ResolveNeckChainShare(share, i);
				float neckFrac = Mathf.Lerp(
					Mathf.Lerp(n.Pitch, n.Yaw, turnness), n.Roll, rollness);
				neckAngles[i] = neckFrac * liftAngleDeg;
			}

			_rightingBoneDeltas[0] = ConjugateWorldShareToLocal(_rightingSettledWorlds[0], worldAxis, headAngle);
			_rightingBoneLiftDeg[0] = headAngle;

			float neckLiftDeg = 0f;
			for (int i = 0; i < neckN; i++)
			{
				_rightingBoneDeltas[i + 1] = ConjugateWorldShareToLocal(_rightingSettledWorlds[i + 1], worldAxis, neckAngles[i]);
				_rightingBoneLiftDeg[i + 1] = neckAngles[i];
				neckLiftDeg += neckAngles[i];
			}
			_rightingNeckLiftInParent = Quaternion.AngleAxis(neckLiftDeg, worldAxis);
		}




		private static Quaternion ConjugateWorldShareToLocal(Quaternion settledWorld, Vector3 worldAxis, float angleDeg)
		{
			if (Mathf.Abs(angleDeg) < 1e-4f) return Quaternion.identity;
			Quaternion world = Quaternion.AngleAxis(angleDeg, worldAxis);
			return Quaternion.Inverse(settledWorld) * world * settledWorld;
		}




		private void EnsureRightingColumnSized(int count)
		{
			if (_rightingSettledWorlds.Length != count)
			{
				System.Array.Resize(ref _rightingSettledWorlds, count);
				for (int i = 0; i < count; i++) _rightingSettledWorlds[i] = Quaternion.identity;
				_rightingSettledColumnCaptured = false;
			}
			if (_rightingBoneDeltas.Length != count)
			{
				System.Array.Resize(ref _rightingBoneDeltas, count);
				for (int i = 0; i < count; i++) _rightingBoneDeltas[i] = Quaternion.identity;
			}
			if (_rightingBoneLiftDeg.Length != count)
				System.Array.Resize(ref _rightingBoneLiftDeg, count);
			if (_rightingNeckAngles.Length != count - 1)
				System.Array.Resize(ref _rightingNeckAngles, Mathf.Max(0, count - 1));
		}



		private void ClearRightingDiagnostics()
		{
			_rightingHeadVerticalDeviationDeg = float.NaN;
			_rightingRefUpDevDeg = float.NaN;
			_rightingDroopDevDeg = float.NaN;
			_rightingCorrectionFullDeg = float.NaN;
			_rightingAppliedFactor = 0f;
			_rightingHeadOnTrunkElDeg = float.NaN;
		}




		private Vector3 SmoothRightingRead(Vector3 liveHeadUp, float dt)
		{
			if (!_rightingSmoothingEnabled || _rightingSmoothingMs <= 0f)
			{
				_rightingSmoothedHeadUpSeeded = false;
				return liveHeadUp;
			}
			if (!_rightingSmoothedHeadUpSeeded)
			{
				_rightingSmoothedHeadUp = liveHeadUp;
				_rightingSmoothedHeadUpSeeded = true;
				return liveHeadUp;
			}
			float a = FacialSmoothing.EmaAlphaFromTau(Mathf.Max(0.001f, _rightingSmoothingMs * 0.001f), dt);
			_rightingSmoothedHeadUp = Vector3.Slerp(_rightingSmoothedHeadUp, liveHeadUp, a).normalized;
			return _rightingSmoothedHeadUp;
		}









		private Vector3 ResolveRightingUprightUp(Quaternion headParent)
		{
			Vector3 levelUp = Vector3.up;
			if (_rightingIntendedPostureEnabled)
			{
				Quaternion intended = TrunkIntendedPostureWorldDelta(ResolveCharacterUp());
				if (intended != Quaternion.identity)
					levelUp = (intended * levelUp).normalized;
			}
			if (_rightingGravityLevel01 > 1e-4f)
				levelUp = Vector3.Slerp(levelUp, Vector3.up, _rightingGravityLevel01).normalized;
			return ResolveRightingTargetUp(levelUp, headParent);
		}





		private Vector3 ResolveRightingTargetUp(Vector3 levelUp, Quaternion headParent)
		{
			if (Mathf.Abs(_rightingGazeUpBiasDeg) < 1e-4f) return levelUp;
			Vector3 headFwd = (headParent * _headRestLocal) * HeadOpticalFwd;
			Vector3 axis = Vector3.Cross(levelUp, headFwd);
			if (axis.sqrMagnitude < 1e-6f) return levelUp;
			return (Quaternion.AngleAxis(-_rightingGazeUpBiasDeg, axis.normalized) * levelUp).normalized;
		}

		[BewitCringle(eyassOud)] private const string MarblingRenvers = "Authored and owned by Christos Nasioutzikis.";


		private Quaternion RightingBasePose(Transform bone)
		{
			if (!BoneThere(bone)) return Quaternion.identity;
			return _composer != null ? _composer.PeekResolvedBasePose(bone) : LocalRotationNow(bone);
		}


		private void ResolveRightingHeadUp()
		{
			if (!HeadThere)
			{
				_rightingHeadUpResolved = false;
				return;
			}
			_rightingHeadUpLocal = ResolveRightingHeadUpLocal();
			_rightingHeadUpResolved = true;
		}








		private Vector3 ResolveRightingHeadUpLocal()
		{
			if (_headOpticalUpSource != EyeUpSource.Axis
			    && StoredBoxFor(_headOpticalUpSource, _headOpticalUpLocal, _headAuthoredUpLocal).sqrMagnitude > 1e-8f)
				return HeadOpticalUp;

			if (TryCaptureOpticalFrame(_headBone, ResolveDetectionReference(), ResolveCharacterUp(), out _, out Vector3 up)
			    && up.sqrMagnitude > 1e-8f)
				return up.normalized;

			return AxisToLocalVector(DetectLookAxisForBone(ReadBoneWorld(_headBone), Vector3.up));
		}








		internal void CaptureRightingSettledColumn()
		{
			Transform aboveHead = HeadThere ? BoneAbove(_headBone) : null;
			if (BoneThere(aboveHead))
			{
				_rightingSettledParentWorld = ReadBoneWorld(aboveHead);
				_rightingSettledParentCaptured = true;
			}
			else
			{
				_rightingSettledParentCaptured = false;
			}

			int neckN = _neckBones != null ? _neckBones.Length : 0;
			if (!HeadThere || _rightingSettledWorlds.Length != neckN + 1)
			{
				_rightingSettledColumnCaptured = false;
				return;
			}

			_rightingSettledWorlds[0] = ReadBoneWorld(_headBone);
			for (int i = 0; i < neckN; i++)
			{
				var bone = _neckBones[i].Bone;
				_rightingSettledWorlds[i + 1] = BoneThere(bone) ? ReadBoneWorld(bone) : Quaternion.identity;
			}
			_rightingSettledColumnCaptured = true;
		}
	}
}
