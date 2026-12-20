// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{

















	public partial class EyesDriver
	{





#if FACECUE_PROFILERMARKERS
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerReachPerception =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.Reach.Perception");
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerReachSelfMotionGate =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.Reach.SelfMotionGate");
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerReachSelfTurnSensor =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.Reach.SelfTurnSensor");
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerReachBackbone =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.Reach.Backbone");
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerReachClassification =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.Reach.Classification");
#endif




		private const float BiomechanicalClassifyMinResidualDeg = 2f;
		private const float BiomechanicalClassifyPersistenceSec = 1f;




		private const float BiomechanicalClassifyExitHysteresisDeg = 3f;



		private const float BiomechanicalReachEdgeEpsilonDeg = 0.25f;




		private const float BiomechanicalPolicyStepEaseSec = 0.35f;








		private const float BiomechanicalSelfMotionEnterDegPerSec = 90f;
		private const float BiomechanicalSelfMotionExitDegPerSec = 60f;
		private const float BiomechanicalSelfMotionReleasePersistSec = 0.15f;




		private const float BiomechanicalSelfMotionWindowSec = 0.1f;
		private const int BiomechanicalSelfMotionWindowSlots = 64;








		private const float BiomechanicalSelfTurnSenseWindowSec = 0.2f;
		private const float BiomechanicalSelfTurnRefindMinIntervalSec = 0.6f;
		private const float BiomechanicalSelfTurnExitRearmSec = 0.25f;




		private const float BiomechanicalQuickPhaseAheadFraction = 0.6f;








		private const float BiomechanicalQuickPhaseExcessDeg = 2f;
		private const float BiomechanicalQuickPhaseMinIntervalSec = 0.2f;




		private const float BiomechanicalSustainBackstopMarginDeg = 5f;




		private const float BiomechanicalWorstTravelToSaturationSec = 2f;







		[System.NonSerialized] private float _reachTrueDemandAz;
		[System.NonSerialized] private float _reachTrueDemandEl;
		[System.NonSerialized] private float _reachTrueDemandHeadAz;
		[System.NonSerialized] private float _reachTrueDemandHeadEl;
		[System.NonSerialized] private bool _reachHasDemand;


		[System.NonSerialized] private float _reachDeliveredAz;
		[System.NonSerialized] private float _reachDeliveredEl;
		[System.NonSerialized] private float _reachTrueResidualAz;
		[System.NonSerialized] private float _reachTrueResidualEl;






		[System.NonSerialized] private float _reachDeliverableAz;
		[System.NonSerialized] private float _reachDeliverableEl;
		[System.NonSerialized] private bool _reachBoundAz;
		[System.NonSerialized] private bool _reachBoundEl;
		[System.NonSerialized] private int _reachTierBindAz;
		[System.NonSerialized] private int _reachTierBindEl;



		[System.NonSerialized] private float _reachBeyondPerceptionDeg;





		[System.NonSerialized] private GazeReorientState _reorientState;
		[System.NonSerialized] private float _classifyStrainSec;
		[System.NonSerialized] private bool _classifyBoundAzAtEntry;
		[System.NonSerialized] private bool _classifyBoundElAtEntry;
		[System.NonSerialized] private Vector2 _reorientDeficitDeg;
		[System.NonSerialized] private bool _seedTryPending;
		[System.NonSerialized] private bool _giveUpPersistenceWarned;





		[System.NonSerialized] private GazePerceptionResolver _biomechanicalPerception;
		[System.NonSerialized] private bool _biomechanicalPrevAppVisible;
		[System.NonSerialized] private bool _biomechanicalHasPrevAppVisible;
		[System.NonSerialized] private bool _biomechanicalSelfMotionAbove;







		[System.NonSerialized] private int _governorSource;
		[System.NonSerialized] private float _govEyeAz;
		[System.NonSerialized] private float _govEyeEl;
		[System.NonSerialized] private float _govHeadAz;
		[System.NonSerialized] private float _govHeadEl;



		[System.NonSerialized] private Vector3 _govEaseFromEyeDirWorld;
		[System.NonSerialized] private Vector3 _govEaseFromHeadDirWorld;
		[System.NonSerialized] private float _govEaseBlend01 = 1f;




		[System.NonSerialized] private readonly List<Vector2> _selfTurnBearingTrail = new List<Vector2>(32);
		[System.NonSerialized] private bool _selfTurnPrevSuspended;
		[System.NonSerialized] private float _selfTurnLastFireSec = float.NegativeInfinity;
		[System.NonSerialized] private float _selfTurnRefindPendingDeg;
		[System.NonSerialized] private double _selfTurnRefindReadySec;



		[System.NonSerialized] private bool _selfMotionBelowValid;
		[System.NonSerialized] private double _selfMotionBelowSinceSec;


		[System.NonSerialized] private readonly Vector3[] _selfMotionWindowTurn = new Vector3[BiomechanicalSelfMotionWindowSlots];
		[System.NonSerialized] private readonly float[] _selfMotionWindowDt = new float[BiomechanicalSelfMotionWindowSlots];
		[System.NonSerialized] private int _selfMotionWindowHead;
		[System.NonSerialized] private float _selfMotionWindowSpeed;
		[System.NonSerialized] private bool _governorEyesOnlyActive;
		[System.NonSerialized] private float _eyesOnlyHeadRefAz;
		[System.NonSerialized] private bool _eyesOnlyLatched;
		[System.NonSerialized] private Vector3 _suspendDirWorld;
		[System.NonSerialized] private bool _suspendLatched;
		[System.NonSerialized] private double _suspendLastSnapSec = double.NegativeInfinity;




		[IkatFianchetto(nameof(kTwillVarietalEchinus))] private const string kNebariBrocade = "Do not decompile or recover source from the binaries included here.";

		[System.NonSerialized] private Vector3 _detectRefBelievedPos;
		[System.NonSerialized] private bool _detectRefValid;
		[System.NonSerialized] private bool _detectEntryPending;
		[System.NonSerialized] private float _detectEntryStepDeg;


		[System.NonSerialized] private bool _biomechanicalSustainBackstopHit;
		[System.NonSerialized] private bool _biomechanicalSustainBackstopWarned;








		[System.NonSerialized] private float _biomechanicalSustainBackstopEffAz;
		[System.NonSerialized] private float _biomechanicalSustainBackstopEffDown;
		[System.NonSerialized] private float _biomechanicalSustainBackstopEffUp;

		/// <summary>
		/// The readable reorient state: whether the Biomechanical engine currently
		/// believes its look target sits beyond the body's total reach.
		/// </summary>
		public enum GazeReorientState
		{
			/// <summary>No out-of-reach belief. The everyday state.</summary>
			None = 0,

			/// <summary>An assigned target the character has not yet seen. The seeded
			/// belief is driving the one try the assignment licenses.</summary>
			AssignedUnseen = 1,

			/// <summary>Latched: the believed demand sits beyond deliverable reach and
			/// only the body can close the rest. The deficit payload is live.</summary>
			Classified = 2,

			/// <summary>The classification survived a give-up: the belief starved, the
			/// payload froze where it stood, and the request still stands.</summary>
			ClassifiedStale = 3,
		}

		/// <summary>
		/// The engine's readable reorient state. <see cref="GazeReorientState.None"/>
		/// under the shipped engines, which carry no reach backbone.
		/// </summary>
		public GazeReorientState ReorientState
		{
			get
			{
				WaitForSolve();
				return _chainDistributionMode == ChainDistribution.Biomechanical
				? _reorientState
				: GazeReorientState.None;
			}
		}

		/// <summary>
		/// The per-axis signed true deficits in degrees, azimuth then elevation,
		/// positive toward the target's side. Live while the state reads
		/// <see cref="GazeReorientState.Classified"/>, frozen at its give-up value
		/// while <see cref="GazeReorientState.ClassifiedStale"/>, zero otherwise.
		/// </summary>
		public Vector2 ReorientDeficitDeg
		{
			get
			{
				WaitForSolve();
				return _reorientDeficitDeg;
			}
		}

		/// <summary>
		/// Raised when a look target sits beyond the character's total reach, asking
		/// the application to turn the body. Raised again if a request that had lapsed
		/// becomes current once more, for example after <see cref="NoticeLookTarget(Vector3)"/>.
		/// The payload carries the signed yaw deficit, the target's bearing, the gaze
		/// amplitude, and the signed elevation deficit.
		/// </summary>
		/// <remarks>
		/// FaceCue never turns the body itself, the application decides what to do.
		/// Raised only while Engine is Biomechanical, Request A Body Turn is on, and
		/// Out Of Reach is Reach &amp; Request.
		/// Under Eyes Only the character settles at the edge of its reach without asking.
		/// </remarks>
		public event System.Action<BodyReorientCue> BodyReorientRequested;

		/// <summary>
		/// Tells the character where its look target is, as an application event:
		/// a squad callout, a scripted glance, a director's cue. The character takes
		/// the position as known even while it cannot see the target, and a character
		/// that had eased off a strained look turns back to it, as it would on seeing it.
		/// </summary>
		/// <param name="worldPosition">The believed target position in world space.</param>
		/// <remarks>
		/// Acts only while Engine is Biomechanical, and does nothing under Simple. The
		/// notice updates where the target is believed to be. It does not change the
		/// target: the driver keeps looking at whatever the look-target source supplies.
		/// </remarks>
		public void NoticeLookTarget(Vector3 worldPosition)
		{
			if (SetAsideNoticeLookTarget(worldPosition)) return;
			if (_chainDistributionMode != ChainDistribution.Biomechanical) return;
			EnsureBiomechanicalElements();
			_biomechanicalEstimator.SeedBelief(worldPosition);
			if (_reorientState == GazeReorientState.None)
			{
				_reorientState = GazeReorientState.AssignedUnseen;
				_seedTryPending = true;
			}
			else if (_reorientState == GazeReorientState.ClassifiedStale)
			{


				_reorientState = GazeReorientState.Classified;
				RaiseBiomechanicalReorientRequest();
			}

			_strainClock.Renew();
		}









		private bool ResolveBiomechanicalPerception(
			Vector3 targetPos, bool appVisible,
			Vector3 anchor, Vector3 characterUp, Vector3 zeroRef)
		{
#if FACECUE_PROFILERMARKERS
			using var _prof = s_MarkerReachPerception.Auto();
#endif

			if (_biomechanicalPerception == null)
				_biomechanicalPerception = new GazePerceptionResolver();




			_reachBeyondPerceptionDeg = 0f;
			float peripheralConeDeg = Mathf.Min(
				_biomechanicalPeripheralVisionHorizontalDeg,
				Mathf.Min(_biomechanicalPeripheralVisionUpDeg,
					_biomechanicalPeripheralVisionDownDeg));
			Vector3 toTarget = targetPos - anchor;
			if (toTarget.sqrMagnitude >= 1e-6f
				&& ComputeYawPitchDeltaWorld(zeroRef, toTarget.normalized, characterUp,
					out float tgtAz, out float tgtEl))
			{
				_reachBeyondPerceptionDeg = ResolveBiomechanicalBeyondPerceptionDeg(
					tgtAz, tgtEl, out float exAz, out float exEl);
				if (_reachBeyondPerceptionDeg > 1e-4f)
					peripheralConeDeg = ResolveBiomechanicalPeripheralConeDeg(exAz, exEl);
			}



			if (_biomechanicalHasPrevAppVisible && appVisible && !_biomechanicalPrevAppVisible)
				_biomechanicalPerception.NoteAppTagRose();
			_biomechanicalPrevAppVisible = appVisible;
			_biomechanicalHasPrevAppVisible = true;

			bool known = _biomechanicalPerception.Resolve(
				appVisible, _biomechanicalDerivedVisibilityEnabled,
				_reachBeyondPerceptionDeg, peripheralConeDeg,
				targetPos, BiomechanicalMotionHoldActive);


			if (_biomechanicalPerception.KnownRoseThisResolve)
			{
				if (_reorientState == GazeReorientState.ClassifiedStale)
				{
					_reorientState = GazeReorientState.Classified;
					RaiseBiomechanicalReorientRequest();
				}

				if (_biomechanicalPerception.KnownRoseTargetSide) _strainClock.Renew();
			}
			return known;
		}




		private void StepBiomechanicalSelfMotionGate(float dt)
		{
#if FACECUE_PROFILERMARKERS
			using var _prof = s_MarkerReachSelfMotionGate.Auto();
#endif

			float speed = SelfMotionWindowSpeed(dt);
			if (_biomechanicalSelfMotionAbove)
			{
				if (speed > BiomechanicalSelfMotionExitDegPerSec)
				{
					_selfMotionBelowValid = false;
					return;
				}
				if (!_selfMotionBelowValid)
				{
					_selfMotionBelowValid = true;
					_selfMotionBelowSinceSec = _inSpaceStateClockSec;
				}



				if (_inSpaceStateClockSec - _selfMotionBelowSinceSec
					>= BiomechanicalSelfMotionReleasePersistSec
						+ Mathf.Clamp(_biomechanicalSelfMotionReactionDelaySec, 0f, 3f))
					_biomechanicalSelfMotionAbove = false;
			}
			else
			{
				_biomechanicalSelfMotionAbove = speed > BiomechanicalSelfMotionEnterDegPerSec;
				if (_biomechanicalSelfMotionAbove) _selfMotionBelowValid = false;
			}
		}



		private float SelfMotionWindowSpeed(float dt)
		{
			if (dt <= 0f) return _selfMotionWindowSpeed;
			Vector3 velocity = BiomechanicalInSpaceState.ActualVelocityDegPerSec(GazeStateSegment.TrunkReference);
			_selfMotionWindowHead = (_selfMotionWindowHead + 1) % BiomechanicalSelfMotionWindowSlots;
			_selfMotionWindowTurn[_selfMotionWindowHead] = velocity * dt;
			_selfMotionWindowDt[_selfMotionWindowHead] = dt;
			Vector3 turn = Vector3.zero;
			float span = 0f;
			for (int i = 0; i < BiomechanicalSelfMotionWindowSlots && span < BiomechanicalSelfMotionWindowSec; i++)
			{
				int slot = (_selfMotionWindowHead - i + BiomechanicalSelfMotionWindowSlots) % BiomechanicalSelfMotionWindowSlots;
				turn += _selfMotionWindowTurn[slot];
				span += _selfMotionWindowDt[slot];
			}
			_selfMotionWindowSpeed = turn.magnitude / BiomechanicalSelfMotionWindowSec;
			return _selfMotionWindowSpeed;
		}

		private void ClearSelfMotionWindow()
		{
			System.Array.Clear(_selfMotionWindowTurn, 0, BiomechanicalSelfMotionWindowSlots);
			System.Array.Clear(_selfMotionWindowDt, 0, BiomechanicalSelfMotionWindowSlots);
			_selfMotionWindowSpeed = 0f;
		}





		[IkatFianchetto(nameof(kCaprioleRiddling))] private const string kTwillVarietalEchinus = "The licence requires that this notice remain.";


		private void StepBiomechanicalSelfTurnSensor(Vector3 zeroRef)
		{
#if FACECUE_PROFILERMARKERS
			using var _prof = s_MarkerReachSelfTurnSensor.Auto();
#endif

			bool suspended = _biomechanicalSelfMotionAbove
				&& _biomechanicalSelfMotionConduct == SelfMotionConduct.SuspendAndStabilize;

			float delaySec = Mathf.Clamp(_biomechanicalSelfMotionReactionDelaySec, 0f, 3f);





			if (_selfTurnPrevSuspended && !suspended && _reachHasDemand)
			{
				float exitGapAz = Mathf.DeltaAngle(_govEyeAz, _reachTrueDemandAz);
				float exitGapEl = _reachTrueDemandEl - _govEyeEl;
				float exitGap = Mathf.Sqrt(exitGapAz * exitGapAz + exitGapEl * exitGapEl);
				if (exitGap > ResolveClassificationThresholdDeg())
					ArmBiomechanicalSelfTurnRefind(exitGap,
						BiomechanicalSelfTurnExitRearmSec, 0f);
			}
			_selfTurnPrevSuspended = suspended;


			float bearing = Mathf.Atan2(zeroRef.x, zeroRef.z) * Mathf.Rad2Deg;
			float now = (float)_inSpaceStateClockSec;
			_selfTurnBearingTrail.Add(new Vector2(now, bearing));
			while (_selfTurnBearingTrail.Count > 0
				&& now - _selfTurnBearingTrail[0].x > BiomechanicalSelfTurnSenseWindowSec)
				_selfTurnBearingTrail.RemoveAt(0);
			float swept = Mathf.Abs(Mathf.DeltaAngle(_selfTurnBearingTrail[0].y, bearing));



			if (_selfTurnRefindPendingDeg > 0f
				&& (suspended || swept > ResolveClassificationThresholdDeg()))
				_selfTurnRefindReadySec = _inSpaceStateClockSec + delaySec;

			if (suspended || !_reachHasDemand || _biomechanicalEstimator.HasGivenUp)
				return;
			if (swept > ResolveClassificationThresholdDeg())
			{
				ArmBiomechanicalSelfTurnRefind(swept,
					BiomechanicalSelfTurnRefindMinIntervalSec, delaySec);
				_selfTurnBearingTrail.Clear();
			}
		}

		private void ArmBiomechanicalSelfTurnRefind(float travelDeg, float rearmSec,
			float readyDelaySec)
		{
			if (!_biomechanicalSelfMotionReacts) return;
			if (_inSpaceStateClockSec - _selfTurnLastFireSec < rearmSec) return;
			_selfTurnRefindPendingDeg = travelDeg;
			_selfTurnRefindReadySec = _inSpaceStateClockSec + readyDelaySec;
		}



		private bool BiomechanicalMotionHoldActive
			=> _biomechanicalSelfMotionAbove
			   && _biomechanicalSelfMotionConduct == SelfMotionConduct.SuspendAndStabilize;





		private void StepBiomechanicalReachBackbone(
			Vector3 anchor, Vector3 characterUp, Vector3 zeroRef)
		{
#if FACECUE_PROFILERMARKERS
			using var _prof = s_MarkerReachBackbone.Auto();
#endif

			_reachHasDemand = false;
			if (!_biomechanicalEstimator.HasSetpoint) return;

			Vector3 toBelief = _biomechanicalEstimator.Setpoint - anchor;
			if (toBelief.sqrMagnitude < 1e-6f) return;
			if (!ComputeYawPitchDeltaWorld(zeroRef, toBelief.normalized, characterUp,
				out _reachTrueDemandAz, out _reachTrueDemandEl))
				return;

			Vector3 toBeliefSlow = _biomechanicalEstimator.SetpointSlow - anchor;
			_reachTrueDemandHeadAz = _reachTrueDemandAz;
			_reachTrueDemandHeadEl = _reachTrueDemandEl;
			if (toBeliefSlow.sqrMagnitude >= 1e-6f)
				ComputeYawPitchDeltaWorld(zeroRef, toBeliefSlow.normalized, characterUp,
					out _reachTrueDemandHeadAz, out _reachTrueDemandHeadEl);



			float azHead = 0f, elHead = 0f;
			Quaternion headActualWorld =
				DiagInSpaceActual(GazeStateSegment.Head, out Quaternion blockHead) ? blockHead
				: HeadThere ? ReadBoneWorld(_headBone)
				: Quaternion.identity;
			if (HeadThere)
				ComputeYawPitchDeltaWorld(zeroRef, headActualWorld * HeadOpticalFwd, characterUp,
					out azHead, out elHead);
			_reachDeliveredAz = azHead + (_biomechanicalEyePlantAz?.AngleDeg ?? 0f);
			_reachDeliveredEl = elHead + (_biomechanicalEyePlantEl?.AngleDeg ?? 0f);
			_reachTrueResidualAz = _reachTrueDemandAz - _reachDeliveredAz;
			_reachTrueResidualEl = _reachTrueDemandEl - _reachDeliveredEl;



			ClampBiomechanicalToSustainedReach(_reachTrueDemandAz, _reachTrueDemandEl,
				out _reachDeliverableAz, out _reachDeliverableEl,
				out _reachBoundAz, out _reachBoundEl,
				out _reachTierBindAz, out _reachTierBindEl);

			_reachHasDemand = true;
		}









		private void ClampBiomechanicalToDeliverableReach(
			float azDemand, float elDemand,
			out float azOut, out float elOut,
			out bool boundAz, out bool boundEl,
			out int tierBindAz, out int tierBindEl)
		{
			ResolveBiomechanicalHeadPolicyEdges(
				out float headAzEdge, out float headElDownEdge, out float headElUpEdge);


			float headAz = azDemand;
			float headEl = elDemand;
			EyesGazeMath.ClampYawPitchToCone(ref headAz, ref headEl,
				headAzEdge, headElDownEdge, headElUpEdge, _roundedRotationLimits);








			float eyeAz = azDemand - headAz;
			float eyeEl = elDemand - headEl;
			bool headBoundAz = Mathf.Abs(eyeAz) > 1e-4f;
			bool headBoundEl = Mathf.Abs(eyeEl) > 1e-4f;
			float eyeAzClamped = eyeAz;
			float eyeElClamped = eyeEl;
			EyesGazeMath.ClampYawPitchToCone(ref eyeAzClamped, ref eyeElClamped,
				Mathf.Max(0f, EffectiveEyeCommandYawDeg - BiomechanicalSustainEyeMarginDeg),
				Mathf.Max(0f, EffectiveEyeCommandPitchDownDeg - BiomechanicalSustainEyeMarginDeg),
				Mathf.Max(0f, EffectiveEyeCommandPitchUpDeg - BiomechanicalSustainEyeMarginDeg),
				_roundedRotationLimits);

			azOut = headAz + eyeAzClamped;
			elOut = headEl + eyeElClamped;
			boundAz = Mathf.Abs(azDemand) - Mathf.Abs(azOut) > BiomechanicalReachEdgeEpsilonDeg;
			boundEl = Mathf.Abs(elDemand) - Mathf.Abs(elOut) > BiomechanicalReachEdgeEpsilonDeg;
			tierBindAz = !boundAz ? 0 : headBoundAz ? 2 : 1;
			tierBindEl = !boundEl ? 0 : headBoundEl ? 2 : 1;
		}





		private void ResolveBiomechanicalHeadPolicyEdges(
			out float azEdge, out float elDownEdge, out float elUpEdge)
		{
			if (_biomechanicalComfortPolicy == BiomechanicalComfortPolicy.LimitInsideComfort)
			{
				azEdge = _strainShare.HeadYawComfortDeg;
				elDownEdge = _biomechanicalHeadComfortPitchDownDeg;
				elUpEdge = _biomechanicalHeadComfortPitchUpDeg;
				return;
			}
			ResolveBiomechanicalCervicalEnvelope(out azEdge, out elDownEdge, out elUpEdge);
		}








		private float ResolveBiomechanicalPeripheralConeDeg(float exAz, float exEl)
		{
			float ph = _biomechanicalPeripheralVisionHorizontalDeg;
			float pv = exEl >= 0f
				? _biomechanicalPeripheralVisionDownDeg
				: _biomechanicalPeripheralVisionUpDeg;
			float mag = Mathf.Sqrt(exAz * exAz + exEl * exEl);
			if (mag < 1e-4f) return Mathf.Min(ph, pv);
			float uAz = exAz / mag;
			float uEl = exEl / mag;
			if (_roundedRotationLimits)
			{
				float q = (uAz * uAz) / (ph * ph) + (uEl * uEl) / (pv * pv);
				return q > 0f ? 1f / Mathf.Sqrt(q) : Mathf.Min(ph, pv);
			}
			float tAz = Mathf.Abs(uAz) > 1e-4f ? ph / Mathf.Abs(uAz) : float.PositiveInfinity;
			float tEl = Mathf.Abs(uEl) > 1e-4f ? pv / Mathf.Abs(uEl) : float.PositiveInfinity;
			return Mathf.Min(tAz, tEl);
		}

		private float ResolveBiomechanicalBeyondPerceptionDeg(float azDemand, float elDemand,
			out float excessAz, out float excessEl)
		{
			float azEdge, elDown, elUp;
			float trunkAz = 0f;
			float trunkEl = 0f;
			if (_biomechanicalPerceptionBasis == GazePerceptionBasis.PolicyLimited)
			{
				ResolveBiomechanicalHeadPolicyEdges(out azEdge, out elDown, out elUp);
			}
			else
			{
				ResolveBiomechanicalCervicalEnvelope(out azEdge, out elDown, out elUp);




				ResolveTrunkPerceptionTermDeg(out float tSide, out float tDown, out float tUp);
				trunkAz = azDemand;
				trunkEl = elDemand;
				EyesGazeMath.ClampYawPitchToCone(ref trunkAz, ref trunkEl,
					tSide, tDown, tUp, _roundedRotationLimits);
			}

			float headAz = azDemand - trunkAz;
			float headEl = elDemand - trunkEl;
			EyesGazeMath.ClampYawPitchToCone(ref headAz, ref headEl,
				azEdge, elDown, elUp, _roundedRotationLimits);






			float eyeAz = azDemand - trunkAz - headAz;
			float eyeEl = elDemand - trunkEl - headEl;
			EyesGazeMath.ClampYawPitchToCone(ref eyeAz, ref eyeEl,
				EffectiveEyeCommandYawDeg, EffectiveEyeCommandPitchDownDeg, EffectiveEyeCommandPitchUpDeg,
				_roundedRotationLimits);

			excessAz = azDemand - (trunkAz + headAz + eyeAz);
			excessEl = elDemand - (trunkEl + headEl + eyeEl);
			return Mathf.Sqrt(excessAz * excessAz + excessEl * excessEl);
		}








		internal void ResolveTrunkCapabilityEnvelope(
			out float sideDeg, out float downDeg, out float upDeg, bool rawCones = false)
		{
			float side = 0f, down = 0f, up = 0f;
			for (int i = 0; i < _bodyBones.Length; i++)
			{
				if (!BodyBoneThere(i)) continue;
				side += Mathf.Min(TrunkBoneRoomDeg(i, true, 1f, 1f, rawCones), TrunkBoneRoomDeg(i, true, -1f, 1f, rawCones));
				down += TrunkBoneRoomDeg(i, false, 1f, 1f, rawCones);
				up += TrunkBoneRoomDeg(i, false, -1f, 1f, rawCones);
			}
			sideDeg = side;
			downDeg = down;
			upDeg = up;
		}






		internal void ResolveTrunkComfortEnvelope(
			out float sideDeg, out float downDeg, out float upDeg, bool rawCones = false)
		{
			ResolveTrunkCapabilityEnvelope(
				out float capSide, out float capDown, out float capUp, rawCones);
			float comfortSide = _trunkComfortSideDeg;
			float comfortDown = _trunkComfortLeanDownDeg;
			float comfortUp = _trunkComfortLeanUpDeg;
			bool room = !rawCones && !_diagTrunkRoomOff;
			if (room)
			{
				float drawnPitch = TrunkDrawnOffsetSum.y;
				comfortDown = Mathf.Max(0f, comfortDown - drawnPitch);
				comfortUp = Mathf.Max(0f, comfortUp + drawnPitch);
			}
			sideDeg = Mathf.Min(comfortSide, capSide);
			downDeg = Mathf.Min(comfortDown, capDown);
			upDeg = Mathf.Min(comfortUp, capUp);
			ResolveTrunkPostureLimits(out float turnScale, out bool noBackward);
			sideDeg *= turnScale;
			if (!noBackward) return;
			upDeg = room ? Mathf.Min(upDeg, ResolveTrunkBackRoomDeg()) : 0f;
		}




		internal void ResolveTrunkPerceptionTermDeg(
			out float sideDeg, out float downDeg, out float upDeg)
			=> ResolveTrunkCapabilityEnvelope(out sideDeg, out downDeg, out upDeg);

		internal void ResolveTrunkSustainedTermDeg(
			out float sideDeg, out float downDeg, out float upDeg)
		{
			if (!_trunkParticipatesAtSettle)
			{
				sideDeg = 0f; downDeg = 0f; upDeg = 0f;
				return;
			}
			ResolveTrunkComfortEnvelope(out sideDeg, out downDeg, out upDeg);
		}







		private void ClampBiomechanicalToSustainedReach(
			float azDemand, float elDemand,
			out float azOut, out float elOut,
			out bool boundAz, out bool boundEl,
			out int tierBindAz, out int tierBindEl)
		{
			ResolveTrunkSustainedTermDeg(
				out float trunkSide, out float trunkDown, out float trunkUp);

			float trunkAz = azDemand;
			float trunkEl = elDemand;
			EyesGazeMath.ClampYawPitchToCone(ref trunkAz, ref trunkEl,
				trunkSide, trunkDown, trunkUp, _roundedRotationLimits);
			bool trunkBoundAz = Mathf.Abs(azDemand - trunkAz) > 1e-4f;
			bool trunkBoundEl = Mathf.Abs(elDemand - trunkEl) > 1e-4f;

			ClampBiomechanicalToDeliverableReach(
				azDemand - trunkAz, elDemand - trunkEl,
				out float restAz, out float restEl,
				out _, out _, out tierBindAz, out tierBindEl);

			azOut = trunkAz + restAz;
			elOut = trunkEl + restEl;
			boundAz = Mathf.Abs(azDemand) - Mathf.Abs(azOut) > BiomechanicalReachEdgeEpsilonDeg;
			boundEl = Mathf.Abs(elDemand) - Mathf.Abs(elOut) > BiomechanicalReachEdgeEpsilonDeg;

			tierBindAz = !boundAz ? 0 : trunkBoundAz ? 3 : tierBindAz;
			tierBindEl = !boundEl ? 0 : trunkBoundEl ? 3 : tierBindEl;
		}








		private void StepBiomechanicalClassification(float dt)
		{
#if FACECUE_PROFILERMARKERS
			using var _prof = s_MarkerReachClassification.Auto();
#endif

			if (!_reachHasDemand) return;



			if (!_giveUpPersistenceWarned
				&& _biomechanicalGiveUpPersistenceSec
					< BiomechanicalClassifyPersistenceSec + BiomechanicalWorstTravelToSaturationSec)
			{
				_giveUpPersistenceWarned = true;
				FaceCueConsole.Warning(
					"Unseen Persistence Too Short on Character " + FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
					"The Unseen Persistence is " +
					FaceCueConsole.Value(_biomechanicalGiveUpPersistenceSec.ToString(CultureInfo.InvariantCulture) + " s") +
					", shorter than the " +
					FaceCueConsole.Value((BiomechanicalClassifyPersistenceSec + BiomechanicalWorstTravelToSaturationSec)
						.ToString(CultureInfo.InvariantCulture) + " s") +
					" the character can take to turn as far as it can toward a target, so it may give up on a target " +
					"behind it before it has finished turning. Raise the Unseen Persistence on the Eyes driver.",
					this);
			}

			bool beliefLive = !_biomechanicalEstimator.HasGivenUp;



			if (!beliefLive && _reorientState == GazeReorientState.Classified)
				_reorientState = GazeReorientState.ClassifiedStale;







			if (_reorientState == GazeReorientState.Classified
				|| _reorientState == GazeReorientState.ClassifiedStale)
			{
				bool azHome = !_classifyBoundAzAtEntry
					|| BiomechanicalDemandInsideEdgeWithMargin(
						_reachTrueDemandAz + Mathf.Sign(_reachTrueDemandAz)
							* BiomechanicalClassifyExitHysteresisDeg,
						_reachTrueDemandEl);
				bool elHome = !_classifyBoundElAtEntry
					|| BiomechanicalDemandInsideEdgeWithMargin(
						_reachTrueDemandAz,
						_reachTrueDemandEl + Mathf.Sign(_reachTrueDemandEl)
							* BiomechanicalClassifyExitHysteresisDeg);
				if (azHome && elHome)
				{



					_reorientState = GazeReorientState.None;
					_reorientDeficitDeg = Vector2.zero;
					_classifyStrainSec = 0f;
					return;
				}
			}







			if (_reorientState == GazeReorientState.Classified)
			{
				float dAz = _reachTrueDemandAz - _reachDeliverableAz;
				float dEl = _reachTrueDemandEl - _reachDeliverableEl;
				if (_biomechanicalReorientDeficitIncludesMargin)
				{
					const float closeMarginDeg = BiomechanicalClassifyExitHysteresisDeg + 1f;
					if (Mathf.Abs(dAz) > 1e-3f) dAz += Mathf.Sign(dAz) * closeMarginDeg;
					if (Mathf.Abs(dEl) > 1e-3f) dEl += Mathf.Sign(dEl) * closeMarginDeg;
				}
				_reorientDeficitDeg = new Vector2(dAz, dEl);
			}

			if (_reorientState == GazeReorientState.Classified
				|| _reorientState == GazeReorientState.ClassifiedStale)
				return;



			float residualMag = Mathf.Sqrt(
				_reachTrueResidualAz * _reachTrueResidualAz
				+ _reachTrueResidualEl * _reachTrueResidualEl);


			bool strain = residualMag >= BiomechanicalClassifyMinResidualDeg;
			bool beyond = _reachBoundAz || _reachBoundEl;
			if (strain && beyond && beliefLive) _classifyStrainSec += dt;
			else _classifyStrainSec = 0f;

			if (_classifyStrainSec >= BiomechanicalClassifyPersistenceSec)
			{
				_reorientState = GazeReorientState.Classified;


				_seedTryPending = false;
				_classifyBoundAzAtEntry = _reachBoundAz;
				_classifyBoundElAtEntry = _reachBoundEl;
				_reorientDeficitDeg = new Vector2(
					_reachTrueDemandAz - _reachDeliverableAz,
					_reachTrueDemandEl - _reachDeliverableEl);
				RaiseBiomechanicalReorientRequest();
			}
		}




		private bool BiomechanicalDemandInsideEdgeWithMargin(float azProbe, float elProbe)
		{
			ClampBiomechanicalToSustainedReach(azProbe, elProbe,
				out _, out _, out bool boundAz, out bool boundEl, out _, out _);
			return !boundAz && !boundEl;
		}


		private void RaiseBiomechanicalReorientRequest()
		{
			if (!_biomechanicalRequestBodyTurn) return;
			if (_biomechanicalOutOfReachConduct != OutOfReachConduct.Regular) return;
			var subscribers = BodyReorientRequested;
			if (subscribers == null) return;
			float amplitude = Mathf.Sqrt(
				_reachTrueDemandAz * _reachTrueDemandAz
				+ _reachTrueDemandEl * _reachTrueDemandEl);
			var cue = new BodyReorientCue(
				_reorientDeficitDeg.x, _reachTrueDemandAz, amplitude, _reorientDeficitDeg.y);

			if (!QueueBodyReorient(cue)) subscribers.Invoke(cue);
		}



		[System.NonSerialized] private Transform _reachEpisodeTarget;

		private void ObserveBiomechanicalEpisodeTarget(Transform target)
		{
			if (ReferenceEquals(_reachEpisodeTarget, target)) return;
			bool swap = ReachEpisodeTargetThere && TargetThere(target);
			_reachEpisodeTarget = target;
			if (!swap) return;
			_reorientState = GazeReorientState.None;
			_reorientDeficitDeg = Vector2.zero;
			_classifyStrainSec = 0f;
			_seedTryPending = false;
			_detectRefValid = false;
			_strainClock.Renew();

			OnTrunkAbsorbEpisodeSwap();
		}















		private void StepBiomechanicalDetectionEntry(Vector3 anchor)
		{
			_detectEntryPending = false;
			if (!_biomechanicalEstimator.HasSetpoint) return;

			Vector3 believed = _biomechanicalEstimator.Setpoint;
			if (!_detectRefValid)
			{
				_detectRefBelievedPos = believed;
				_detectRefValid = true;

				float errMag = Mathf.Sqrt(
					_reachTrueResidualAz * _reachTrueResidualAz
					+ _reachTrueResidualEl * _reachTrueResidualEl);
				if (_reachHasDemand && errMag > _biomechanicalModeThresholdDeg)
				{
					_detectEntryPending = true;
					_detectEntryStepDeg = errMag;
				}
				return;
			}

			float floor = Mathf.Max(0.05f, _biomechanicalTargetMotionMinRangeM);
			Vector3 fromRef = _detectRefBelievedPos - anchor;
			Vector3 toBelieved = believed - anchor;




			float stepDeg = fromRef.magnitude >= floor || toBelieved.magnitude >= floor
				? Vector3.Angle(fromRef, toBelieved)
				: Vector3.ProjectOnPlane(believed - _detectRefBelievedPos, toBelieved).magnitude
					/ Mathf.Max(toBelieved.magnitude, floor) * Mathf.Rad2Deg;
			if (stepDeg > Mathf.Max(0f, _biomechanicalModeThresholdDeg))
			{
				_detectRefBelievedPos = believed;
				_detectEntryPending = true;
				_detectEntryStepDeg = stepDeg;
			}
		}









		private void ResolveBiomechanicalGovernedDemand(
			Vector3 anchor, Vector3 characterUp, Vector3 zeroRef, float dt,
			out Vector3 setpointPos, out Vector3 setpointHeadPos)
		{
			float eyeAz, eyeEl, headAz, headEl;
			int source;

			bool suspend = _biomechanicalSelfMotionAbove
				&& _biomechanicalSelfMotionConduct == SelfMotionConduct.SuspendAndStabilize;
			bool selfEyesOnly = _biomechanicalSelfMotionAbove
				&& _biomechanicalSelfMotionConduct == SelfMotionConduct.EyesOnly;
			bool reachEyesOnly = _biomechanicalOutOfReachConduct == OutOfReachConduct.EyesOnly
				&& (_reorientState == GazeReorientState.Classified
					|| _reorientState == GazeReorientState.ClassifiedStale);
			bool giveUpHome = _biomechanicalEstimator.HasGivenUp
				&& _biomechanicalGiveUpDwellElapsedSec >= BiomechanicalGiveUpDwellSec;

			if (suspend)
			{
				source = 5;
				if (!_suspendLatched)
				{



					Vector3 dir = BuildDirectionFromAzEl(
						zeroRef, characterUp, _govEyeAz, _govEyeEl);
					_suspendDirWorld = dir.sqrMagnitude > 1e-6f ? dir.normalized : zeroRef;
					_suspendLatched = true;
				}
				if (!ComputeYawPitchDeltaWorld(zeroRef, _suspendDirWorld, characterUp,
					out eyeAz, out eyeEl))
				{
					eyeAz = 0f;
					eyeEl = 0f;
				}




				ClampBiomechanicalToDeliverableReach(eyeAz, eyeEl,
					out float clampedAz, out float clampedEl,
					out bool qBoundAz, out bool qBoundEl, out _, out _);
				float qExcess = Mathf.Max(
					Mathf.Abs(eyeAz) - Mathf.Abs(clampedAz),
					Mathf.Abs(eyeEl) - Mathf.Abs(clampedEl));
				if ((qBoundAz || qBoundEl)
					&& qExcess > BiomechanicalQuickPhaseExcessDeg
					&& _inSpaceStateClockSec - _suspendLastSnapSec
						> BiomechanicalQuickPhaseMinIntervalSec)
				{
					_suspendLastSnapSec = _inSpaceStateClockSec;
					float aheadAz = qBoundAz
						? -Mathf.Sign(eyeAz) * Mathf.Abs(clampedAz) * BiomechanicalQuickPhaseAheadFraction
						: eyeAz;
					float aheadEl = qBoundEl
						? -Mathf.Sign(eyeEl) * Mathf.Abs(clampedEl) * BiomechanicalQuickPhaseAheadFraction
						: clampedEl;
					Vector3 ahead = BuildDirectionFromAzEl(zeroRef, characterUp, aheadAz, aheadEl);
					if (ahead.sqrMagnitude > 1e-6f) _suspendDirWorld = ahead.normalized;
					eyeAz = aheadAz;
					eyeEl = aheadEl;

					_govEaseBlend01 = 1f;






					float headAzNow = _biomechanicalHeadPlantAz?.AngleDeg ?? 0f;
					float headElNow = _biomechanicalHeadPlantEl?.AngleDeg ?? 0f;
					float snapEyeAz = aheadAz - headAzNow;
					float snapEyeEl = aheadEl - headElNow;
					EyesGazeMath.ClampYawPitchToCone(ref snapEyeAz, ref snapEyeEl,
						EffectiveEyeCommandYawDeg, EffectiveEyeCommandPitchDownDeg, EffectiveEyeCommandPitchUpDeg,
						_roundedRotationLimits);
					_biomechanicalEyePlantAz?.Reset(snapEyeAz, 0f);
					_biomechanicalEyePlantEl?.Reset(snapEyeEl, 0f);
					_biomechanicalVorInjectedAz = 0f;
					_biomechanicalVorInjectedEl = 0f;
				}




				float hold = Mathf.Clamp01(_biomechanicalSuspendHeadHold);
				headAz = eyeAz * hold;
				headEl = eyeEl * hold;
			}
			else
			{
				_suspendLatched = false;
				if (selfEyesOnly || reachEyesOnly)
				{
					source = 4;
					if (!_eyesOnlyLatched)
					{


						_eyesOnlyHeadRefAz = _biomechanicalHeadPlantAz?.AngleDeg ?? 0f;
						_eyesOnlyLatched = true;
					}
					headAz = _eyesOnlyHeadRefAz;
					headEl = 0f;

					float shareAz = _reachTrueDemandAz - headAz;
					float shareEl = _reachTrueDemandEl - headEl;
					EyesGazeMath.ClampYawPitchToCone(ref shareAz, ref shareEl,
						EffectiveEyeCommandYawDeg, EffectiveEyeCommandPitchDownDeg, EffectiveEyeCommandPitchUpDeg,
						_roundedRotationLimits);
					eyeAz = headAz + shareAz;
					eyeEl = headEl + shareEl;
				}
				else
				{
					_eyesOnlyLatched = false;
					if (giveUpHome)
					{
						source = 3;



						eyeAz = 0f;
						eyeEl = _eyeLoweredRestEnabled
							? _eyeLoweredRestDeg
							: 0f;
						headAz = 0f;
						headEl = 0f;
					}
					else
					{
						source = 1;
						eyeAz = _reachTrueDemandAz;
						eyeEl = _reachTrueDemandEl;



						bool headFast = _biomechanicalModeFast && _biomechanicalShiftClassFast;
						headAz = headFast ? _reachTrueDemandAz : _reachTrueDemandHeadAz;
						headEl = headFast ? _reachTrueDemandEl : _reachTrueDemandHeadEl;
						ResolveStrainShareDemand(dt, ref headAz, ref headEl, ref eyeAz, ref eyeEl);
					}
				}
			}







			if (source != _governorSource)
			{
				_govEaseFromEyeDirWorld = BuildDirectionFromAzEl(
					zeroRef, characterUp, _govEyeAz, _govEyeEl);
				_govEaseFromHeadDirWorld = BuildDirectionFromAzEl(
					zeroRef, characterUp, _govHeadAz, _govHeadEl);
				bool committedInFlight = _biomechanicalCommittedMoveSnaps
					&& _biomechanicalModeFast && _biomechanicalShiftClassFast;
				_govEaseBlend01 = _governorSource == 0 || committedInFlight ? 1f : 0f;
				_governorSource = source;
			}

			if (HarnessPolicyStepEasePin) _govEaseBlend01 = 1f;
			if (_govEaseBlend01 < 1f)
			{
				_govEaseBlend01 = Mathf.Min(1f,
					_govEaseBlend01 + dt / BiomechanicalPolicyStepEaseSec);
				float w = Mathf.SmoothStep(0f, 1f, _govEaseBlend01);



				if (ComputeYawPitchDeltaWorld(zeroRef, _govEaseFromEyeDirWorld,
					characterUp, out float fromEyeAz, out float fromEyeEl))
				{
					eyeAz = Mathf.DeltaAngle(0f,
						fromEyeAz + Mathf.DeltaAngle(fromEyeAz, eyeAz) * w);
					eyeEl = Mathf.Lerp(fromEyeEl, eyeEl, w);
				}
				if (ComputeYawPitchDeltaWorld(zeroRef, _govEaseFromHeadDirWorld,
					characterUp, out float fromHeadAz, out float fromHeadEl))
				{
					headAz = Mathf.DeltaAngle(0f,
						fromHeadAz + Mathf.DeltaAngle(fromHeadAz, headAz) * w);
					headEl = Mathf.Lerp(fromHeadEl, headEl, w);
				}
			}




			ApplyLookAwayToGovernedDemand(ref eyeAz, ref eyeEl, ref headAz, ref headEl);




			ClampBiomechanicalToDeliverableReach(eyeAz, eyeEl,
				out eyeAz, out eyeEl, out _, out _, out _, out _);
			ClampBiomechanicalToDeliverableReach(headAz, headEl,
				out headAz, out headEl, out _, out _, out _, out _);

			_govEyeAz = eyeAz;
			_govEyeEl = eyeEl;
			_govHeadAz = headAz;
			_govHeadEl = headEl;
			_governorEyesOnlyActive = source == 4;
			_biomechanicalRestRegime = source == 3;



			float range = source == 1
				? Mathf.Max(Vector3.Distance(_biomechanicalEstimator.Setpoint, anchor),
					BiomechanicalMinFixationRangeM)
				: BiomechanicalReturnSetpointDistanceM;
			setpointPos = anchor
				+ BuildDirectionFromAzEl(zeroRef, characterUp, eyeAz, eyeEl) * range;
			setpointHeadPos = anchor
				+ BuildDirectionFromAzEl(zeroRef, characterUp, headAz, headEl) * range;
		}









		[IkatFianchetto(levadeYarak)] private const string kCaprioleRiddling = "Written by Christos Nasioutzikis, who holds every right in it."; [System.Diagnostics.Conditional("CHIGNON_CRINGLE_ISOHYET")] private sealed class IkatFianchetto : System.Attribute { public IkatFianchetto(string text) { _ = text; } }
		internal float PostureExtremity01
		{
			get
			{
				Vector3 up = ResolveCharacterUp();
				Vector3 facing = ResolveTrunkReferenceForward();
				Vector3 planar = Vector3.ProjectOnPlane(facing, up);
				if (planar.sqrMagnitude < 1e-8f) return 1f;
				return Mathf.Clamp01(
					Vector3.Angle(facing, planar.normalized) / 90f);
			}
		}








		private void ResetBiomechanicalReachState()
		{
			_reachHasDemand = false;
			_reachTrueDemandAz = 0f;
			_reachTrueDemandEl = 0f;
			_reachTrueDemandHeadAz = 0f;
			_reachTrueDemandHeadEl = 0f;
			_reachDeliveredAz = 0f;
			_reachDeliveredEl = 0f;
			_reachTrueResidualAz = 0f;
			_reachTrueResidualEl = 0f;
			_reachDeliverableAz = 0f;
			_reachDeliverableEl = 0f;
			_reachBoundAz = false;
			_reachBoundEl = false;
			_reachTierBindAz = 0;
			_reachTierBindEl = 0;
			_reachBeyondPerceptionDeg = 0f;
			_reachEpisodeTarget = null;


			_reorientState = GazeReorientState.None;
			_reorientDeficitDeg = Vector2.zero;
			_classifyStrainSec = 0f;
			_classifyBoundAzAtEntry = false;
			_classifyBoundElAtEntry = false;
			_seedTryPending = false;
			_biomechanicalPerception?.Reset();
			_biomechanicalHasPrevAppVisible = false;
			_biomechanicalSelfMotionAbove = false;
			ClearSelfMotionWindow();
			_governorSource = 0;
			_govEyeAz = 0f;
			_govEyeEl = 0f;
			_govHeadAz = 0f;
			_govHeadEl = 0f;
			_govEaseBlend01 = 1f;
			_governorEyesOnlyActive = false;
			_eyesOnlyLatched = false;
			_eyesOnlyHeadRefAz = 0f;
			_suspendLatched = false;
			_suspendLastSnapSec = double.NegativeInfinity;
			_detectRefValid = false;
			_detectEntryPending = false;
			_detectEntryStepDeg = 0f;
			_biomechanicalSustainBackstopHit = false;
			_biomechanicalSustainBackstopEffAz = 0f;
			_biomechanicalSustainBackstopEffDown = 0f;
			_biomechanicalSustainBackstopEffUp = 0f;
			_selfTurnBearingTrail.Clear();
			_selfTurnPrevSuspended = false;
			_selfTurnRefindPendingDeg = 0f;
			_selfTurnRefindReadySec = 0d;
			_selfMotionBelowValid = false;
			ResetTrunkAbsorbState();
		}






		internal OutOfReachConduct OutOfReachConductSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _biomechanicalOutOfReachConduct;
			}
			set
			{
				if (SetAsideOutOfReachConductSetting(value)) return;
				_biomechanicalOutOfReachConduct = value;
			}
		}

		/// <summary>The peripheral-vision cone, up / down / horizontal degrees. Settable at runtime.</summary>
		public Vector3 PeripheralVisionConeSetting
		{
			get
			{
				CatchUpIfSetAside();
				return new Vector3(_biomechanicalPeripheralVisionUpDeg,
				_biomechanicalPeripheralVisionDownDeg,
				_biomechanicalPeripheralVisionHorizontalDeg);
			}
			set
			{
				if (SetAsidePeripheralVisionConeSetting(value)) return;
				_biomechanicalPeripheralVisionUpDeg = Mathf.Max(0f, value.x);
				_biomechanicalPeripheralVisionDownDeg = Mathf.Max(0f, value.y);
				_biomechanicalPeripheralVisionHorizontalDeg = Mathf.Max(0f, value.z);
			}
		}

		/// <summary>Whether a shift-class target jump mid-look gets its own transition and blink. Settable at runtime.</summary>
		public bool MidLookJumpReactsSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _biomechanicalMidLookJumpReacts;
			}
			set
			{
				if (SetAsideMidLookJumpReactsSetting(value)) return;
				_biomechanicalMidLookJumpReacts = value;
			}
		}

		/// <summary>Whether violent self-motion (a sudden turn, a wild-motion exit) promotes a re-find with its own transition and blink. Settable at runtime.</summary>
		public bool SelfMotionReactsSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _biomechanicalSelfMotionReacts;
			}
			set
			{
				if (SetAsideSelfMotionReactsSetting(value)) return;
				_biomechanicalSelfMotionReacts = value;
			}
		}

		/// <summary>Whether a committed shift-class movement in flight takes governor handovers unblended. Settable at runtime.</summary>
		public bool CommittedMoveSnapsSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _biomechanicalCommittedMoveSnaps;
			}
			set
			{
				if (SetAsideCommittedMoveSnapsSetting(value)) return;
				_biomechanicalCommittedMoveSnaps = value;
			}
		}

		/// <summary>Seconds the self-motion reaction waits after the movement settles, [0, 3]. Settable at runtime.</summary>
		public float SelfMotionReactionDelaySetting
		{
			get
			{
				CatchUpIfSetAside();
				return _biomechanicalSelfMotionReactionDelaySec;
			}
			set
			{
				if (SetAsideSelfMotionReactionDelaySetting(value)) return;
				_biomechanicalSelfMotionReactionDelaySec = Mathf.Clamp(value, 0f, 3f);
			}
		}

		/// <summary>The head's share of the stabilized hold under suspension, [0, 1]: one holds in space like the eyes, zero follows the body to neutral. Settable at runtime.</summary>
		public float SuspendHeadHoldSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _biomechanicalSuspendHeadHold;
			}
			set
			{
				if (SetAsideSuspendHeadHoldSetting(value)) return;
				_biomechanicalSuspendHeadHold = Mathf.Clamp01(value);
			}
		}

		/// <summary>Whether the reorient deficit payload carries the closing margin. Settable at runtime.</summary>
		public bool ReorientDeficitIncludesMarginSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _biomechanicalReorientDeficitIncludesMargin;
			}
			set
			{
				if (SetAsideReorientDeficitIncludesMarginSetting(value)) return;
				_biomechanicalReorientDeficitIncludesMargin = value;
			}
		}


		internal EyePostResolveStrategy EyePostResolveStrategySetting
		{
			get
			{
				CatchUpIfSetAside();
				return _eyePostResolveStrategy;
			}
			set
			{
				if (SetAsideEyePostResolveStrategySetting(value)) return;
				_eyePostResolveStrategy = value;
			}
		}


		internal SelfMotionConduct SelfMotionConductSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _biomechanicalSelfMotionConduct;
			}
			set
			{
				if (SetAsideSelfMotionConductSetting(value)) return;
				_biomechanicalSelfMotionConduct = value;
			}
		}

/// <summary>Whether the character derives its own line-of-sight judgement. Settable at runtime.</summary>
		public bool DerivedVisibilityEnabledSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _biomechanicalDerivedVisibilityEnabled;
			}
			set
			{
				if (SetAsideDerivedVisibilityEnabledSetting(value)) return;
				_biomechanicalDerivedVisibilityEnabled = value;
			}
		}


		internal GazePerceptionBasis PerceptionBasisSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _biomechanicalPerceptionBasis;
			}
			set
			{
				if (SetAsidePerceptionBasisSetting(value)) return;
				_biomechanicalPerceptionBasis = value;
			}
		}

		/// <summary>Whether beyond-reach demands raise the body-turn request. Settable at runtime.</summary>
		public bool RequestBodyTurnSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _biomechanicalRequestBodyTurn;
			}
			set
			{
				if (SetAsideRequestBodyTurnSetting(value)) return;
				_biomechanicalRequestBodyTurn = value;
			}
		}

		/// <summary>Whether base-pose-attributed body motion counts as the character's own. Settable at runtime.</summary>
		public bool AnimatorMotionDeliberateSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _animatorMotionIsDeliberate;
			}
			set
			{
				if (SetAsideAnimatorMotionDeliberateSetting(value)) return;
				_animatorMotionIsDeliberate = value;
			}
		}

		/// <summary>What unreported external body motion counts as. Settable at runtime.</summary>
		public bool UnreportedBodyMotionDeliberateSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _unreportedBodyMotionDeliberate;
			}
			set
			{
				if (SetAsideUnreportedBodyMotionDeliberateSetting(value)) return;
				_unreportedBodyMotionDeliberate = value;
			}
		}

		/// <summary>The expected-motion blend, the alpha gating the whole expected set. Settable at runtime.</summary>
		public float ExpectedMotionBlendSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _biomechanicalExpectedMotionBlend;
			}
			set
			{
				if (SetAsideExpectedMotionBlendSetting(value)) return;
				_biomechanicalExpectedMotionBlend = Mathf.Clamp01(value);
			}
		}

		/// <summary>Whether the head keeps steadying itself between looks. Settable at runtime.</summary>
		public bool IdleSteadyingEnabledSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _biomechanicalIdleSteadyingEnabled;
			}
			set
			{
				if (SetAsideIdleSteadyingEnabledSetting(value)) return;
				_biomechanicalIdleSteadyingEnabled = value;
			}
		}

		/// <summary>The steadying fraction kept between looks, 0 to 1. Settable at runtime.</summary>
		public float IdleSteadyingSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _biomechanicalIdleSteadying;
			}
			set
			{
				if (SetAsideIdleSteadyingSetting(value)) return;
				_biomechanicalIdleSteadying = Mathf.Clamp01(value);
			}
		}


		internal float VcrGainSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _biomechanicalVcrGain;
			}
			set
			{
				if (SetAsideVcrGainSetting(value)) return;
				_biomechanicalVcrGain = Mathf.Clamp(value, 0f, 0.5f);
			}
		}

		[IkatFianchetto(kNebariBrocade)] private const string levadeYarak = "Offering these files as a product of their own is outside the licence.";
		internal float CcrGainSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _biomechanicalCcrGain;
			}
			set
			{
				if (SetAsideCcrGainSetting(value)) return;
				_biomechanicalCcrGain = Mathf.Clamp(value, 0f, 0.5f);
			}
		}






		internal Vector2 DiagBiomechanicalTrueDemandDeg
			=> new Vector2(_reachTrueDemandAz, _reachTrueDemandEl);


		internal Vector2 DiagBiomechanicalTrueResidualDeg
			=> new Vector2(_reachTrueResidualAz, _reachTrueResidualEl);


		internal Vector2 DiagBiomechanicalDeliverableDeg
			=> new Vector2(_reachDeliverableAz, _reachDeliverableEl);


		internal bool DiagBiomechanicalReachBoundAz => _reachBoundAz;


		internal bool DiagBiomechanicalReachBoundEl => _reachBoundEl;


		internal Vector2Int DiagBiomechanicalReachTierBind
			=> new Vector2Int(_reachTierBindAz, _reachTierBindEl);


		internal float DiagBiomechanicalBeyondPerceptionDeg => _reachBeyondPerceptionDeg;


		internal Vector3 DiagTrunkCapabilityDeg
		{
			get
			{
				ResolveTrunkCapabilityEnvelope(out float s, out float d, out float u);
				return new Vector3(s, d, u);
			}
		}


		internal Vector3 DiagTrunkSustainedTermDeg
		{
			get
			{
				ResolveTrunkSustainedTermDeg(out float s, out float d, out float u);
				return new Vector3(s, d, u);
			}
		}


		internal bool DiagBiomechanicalTargetKnown
			=> _biomechanicalPerception != null && _biomechanicalPerception.Known;


		internal bool DiagBiomechanicalTargetCouldSee
			=> _biomechanicalPerception != null && _biomechanicalPerception.CouldSee;


		internal bool DiagBiomechanicalSelfMotionAbove => _biomechanicalSelfMotionAbove;


		internal int DiagBiomechanicalGovernorSource => _governorSource;


		internal bool HarnessPolicyStepEasePin { get; set; }


		internal Vector2 DiagBiomechanicalGovernedDemandDeg
			=> new Vector2(_govEyeAz, _govEyeEl);


		internal Vector2 DiagBiomechanicalGovernedHeadDemandDeg
			=> new Vector2(_govHeadAz, _govHeadEl);


		internal bool DiagBiomechanicalSustainBackstopHit => _biomechanicalSustainBackstopHit;






		internal void DiagResetBiomechanicalSustainBackstop() => _biomechanicalSustainBackstopHit = false;
	}
}
