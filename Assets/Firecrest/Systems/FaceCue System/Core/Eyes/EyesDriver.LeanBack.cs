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



		private bool _debugSuppressCloseTargetHygiene;






		internal bool DebugSuppressCloseTargetHygiene
		{
			get => _debugSuppressCloseTargetHygiene;
			set => _debugSuppressCloseTargetHygiene = value;
		}





		internal enum ProximityAxes
		{



			ResponseAxes = 0,



			PitchOnly = 1,
		}




		internal enum LeanBackMotion
		{



			Spring = 0,



			Curves = 1,
		}

		private const float LeanBackReferenceEyeHeightM = 1.6f;



		private const float LeanBackSpringSettleFactor = 6.64f;


		private const float LeanBackRampCeiling = 1.6f;
		private const float LeanBackRampFloor = -0.6f;

		[Tooltip("Whether the character eases back from something that comes too close to its face.\n\nThe " +
		         "reflex works under every gaze engine and keeps tracking the thing it backs away from. Off, " +
		         "close range is left to the eyes and whatever else you have switched on.\n\nThe same switch " +
		         "appears in two places: under On Target Too Close with the reflex's own settings, and under " +
		         "Posture & Trunk's Involvement on the Biomechanical engine, beside the other ways the body " +
		         "joins a look.")]
		[SerializeField]
		private bool _leanBackEnabled = true;

		[Tooltip("How close the character lets something come to its face before it eases back, in metres, " +
		         "measured from between the eyes.\n\n" +
		         "The character leans just far enough to keep the thing this far away, so a slow approach draws " +
		         "a slow lean and something right at the face draws the whole of it.\n\n" +
		         "Scaled by the character's height, so a child and a giant keep the same personal space in their " +
		         "own terms.")]
		[SerializeField, Range(0.1f, 1f)]
		private float _leanBackKeptDistanceM = 0.35f;

		[Tooltip("How far out the character still keeps its personal space, gently, in metres.\n\n" +
		         "Something closer than this draws a slow drift back instead of a flinch, the way people make " +
		         "room for someone standing near them. Inside Hard Personal Space the full lean takes over. Zero " +
		         "keeps only Hard Personal Space.")]
		[SerializeField, Range(0f, 2f)]
		private float _leanBackOuterBandM = 0.55f;

		[Tooltip("How much further out the thing has to move again before the " +
		         "character relaxes, in metres.\n\n" +
		         "A small band so someone hovering right at the edge does not " +
		         "rock the character in and out of the lean.")]
		[SerializeField, Range(0f, 0.5f)]
		private float _leanBackReleaseMarginM = 0.1f;

		[Tooltip("How much wider the in-front cone is on the way out, in " +
		         "degrees.\n\n" +
		         "The angular twin of the release margin. Something drifting " +
		         "sideways along the cone's edge does not flicker the lean.")]
		[SerializeField, Range(0f, 45f)]
		private float _leanBackConeReleaseMarginDeg = 10f;

		[Tooltip("How far to either side of straight ahead something can be and still count as in the " +
		         "character's space, in degrees.\n\nStraight ahead is where the animation points the head, not " +
		         "where the character happens to be looking. Something the character merely glances at from the " +
		         "corner of its eye does not trigger the lean.")]
		[SerializeField, Range(10f, 120f)]
		private float _leanBackConeDeg = 60f;

		[Tooltip("How far the character eases back at full effect.\n\n" +
		         "A retreat may go past the body's comfortable backward lean, it is " +
		         "a discomfort by nature, but never past what the body's bones can " +
		         "do. The deeper into the character's space the thing comes, the " +
		         "more of this it uses.")]
		[SerializeField, Range(0f, 45f)]
		private float _leanBackMagnitudeDeg = 40f;

		[Tooltip("How much of the backing away the head does instead of the body, as a fraction.\n\n" +
		         "Zero leaves it all to the body, a lean from the waist with the head only dipping. " +
		         "Raising it hands part of the lean to the head, shaped by Retraction Shape, and the " +
		         "body leans that much less. Small values read as a person, large ones as a startled " +
		         "bird.")]
		[SerializeField, Range(0f, 1f)]
		private float _leanBackHeadRetraction01 = 0f;

		[Tooltip("How the head pulls back when Head Retraction is above zero.\n\n" +
		         "Chin Tuck: the neck draws the head straight back and the face stays level, the way " +
		         "people pull away from something in their face.\n" +
		         "Tilt Back: the head tips back, chin up.")]
		[SerializeField]
		private LeanBackRetractionShape _leanBackRetractionShape = LeanBackRetractionShape.ChinTuck;

		[Tooltip("How far the head dips while the character backs off, in " +
		         "degrees.\n\n" +
		         "A small nod down that goes with the lean. Zero keeps the head " +
		         "level.")]
		[SerializeField, Range(0f, 10f)]
		private float _leanBackHeadLowerDeg = 2f;

		[Tooltip("How long something has to be close before the character " +
		         "reacts.\n\n" +
		         "People take a moment to register that they are crowded. " +
		         "Something that comes and goes faster than this never " +
		         "triggers the lean.")]
		[SerializeField, Range(0f, 5f)]
		private float _leanBackOnsetSec = 0f;

		[Tooltip("How long the thing has to be gone before the character " +
		         "relaxes.\n\n" +
		         "People relax slower than they notice. Something that dips " +
		         "out of the character's space and back inside this time never " +
		         "releases the lean.")]
		[SerializeField, Range(0f, 5f)]
		private float _leanBackReleaseSec = 0.4f;

		[Tooltip("How the lean travels.\n\n" +
		         "Spring: a damped spring, stiff going back and soft coming home, " +
		         "smooth through interruptions.\n" +
		         "Curves: shaped ramps, fast-then-settle on the retreat and " +
		         "gentle-then-settle on the return.")]
		[SerializeField]
		private LeanBackMotion _leanBackMotion = LeanBackMotion.Spring;

		[Tooltip("How far past its mark the retreat goes before it settles " +
		         "back, as a percentage of the lean.\n\n" +
		         "Zero settles without ever passing the mark. A few percent " +
		         "reads as a body that moved fast and caught itself. Spring only.")]
		[SerializeField, Range(0f, 50f)]
		private float _leanBackRetreatOvershootPct = 10f;

		[Tooltip("How far past upright the return goes before it settles, as " +
		         "a percentage of the lean.\n\n" +
		         "Zero comes home and stops, a body relaxing. A few percent " +
		         "dips a touch forward and settles back, held inside the body's " +
		         "forward comfort. Spring only.")]
		[SerializeField, Range(0f, 50f)]
		private float _leanBackReturnOvershootPct = 10f;

		[Tooltip("Where the lean starts to slow as it nears the most the body " +
		         "can give, as a fraction of that limit.\n\n" +
		         "Below it the lean is delivered as asked. Above it the excess " +
		         "compresses toward the limit and never quite reaches it, so an " +
		         "overshoot reads as a body slowing rather than a hinge hitting " +
		         "its stop. One is a hard stop at the limit.")]
		[SerializeField, Range(0.25f, 1f)]
		private float _leanBackSoftLimitKnee01 = 0.75f;

		[Tooltip("How long the lean takes to arrive once it starts, in " +
		         "seconds.\n\n" +
		         "The retreat starts quickly and settles into place. The head " +
		         "and eyes keep tracking through it.")]
		[SerializeField, Range(0.2f, 6f)]
		private float _leanBackRetreatSec = 0.8f;

		[Tooltip("How long the character takes to come back upright once the " +
		         "thing has moved away.\n\n" +
		         "The return starts gently and settles home, the opposite " +
		         "shape to the retreat. Usually longer than the retreat.")]
		[SerializeField, Range(0.2f, 8f)]
		private float _leanBackReturnSec = 1.5f;

		[Tooltip("How far the chest rounds forward as the character backs away, in degrees.\n\n" +
		         "People pull away from the lower back and round the shoulders over, keeping the face toward " +
		         "the thing. Zero keeps the back straight.")]
		[SerializeField, Range(0f, 30f)]
		private float _leanBackHunchDeg = 10f;

		[Tooltip("The least one shoulder leads the retreat by, in degrees of " +
		         "twist.\n\n" +
		         "Each retreat picks a twist between this and the most, so no " +
		         "two look alike, and the return unwinds the same way. Zero " +
		         "for both is a straight lean.")]
		[SerializeField, Range(0f, 45f)]
		private float _leanBackShoulderLeadMinDeg = 25f;

		[Tooltip("The most one shoulder leads the retreat by, in degrees of " +
		         "twist.")]
		[SerializeField, Range(0f, 45f)]
		private float _leanBackShoulderLeadMaxDeg = 45f;

		[Tooltip("How often the shoulder nearer the thing is the one that " +
		         "leads.\n\n" +
		         "Half is a coin toss. One always pulls the near shoulder " +
		         "back. Something straight ahead is always a coin toss.")]
		[SerializeField, Range(0.5f, 1f)]
		private float _leanBackNearShoulderBias01 = 0.65f;

		[Tooltip("How much the held lean breathes, as a percentage of the " +
		         "lean.\n\n" +
		         "A body never holds a pose exactly. A slow wander this deep " +
		         "rides the lean while it is held, and nudges the twist by a " +
		         "few degrees with it. It grows in with the lean and fades out " +
		         "with it. Zero holds still.")]
		[SerializeField, Range(0f, 30f)]
		private float _leanBackWanderPct = 15f;

		[Tooltip("How fast the held lean breathes, in cycles per second.\n\n" +
		         "A quarter is one slow breath every four seconds.")]
		[SerializeField, Range(0.05f, 1f)]
		private float _leanBackWanderHz = 0.25f;

		[Tooltip("How much faster the spine moves when it pulls back from something close than when it " +
		         "leans into a look.\n\n" +
		         "The bones keep the same order and spacing, the whole movement just runs quicker, the way a " +
		         "flinch does.")]
		[SerializeField, Range(1f, 10f)]
		private float _leanBackReflexSpeedUp = 8f;

		[Tooltip("How far an animation has to lean the body toward the thing " +
		         "before the reflex stands down on that axis.\n\n" +
		         "A deliberate lean-in from the animation outranks the reflex. " +
		         "Below this the animation's lean is treated as posture noise.")]
		[SerializeField, Range(0.1f, 10f)]
		private float _leanBackStandDownDeg = 1f;

		[Tooltip("How far the thing has to move around the character before " +
		         "the lean re-aims away from it.\n\n" +
		         "The lean holds its direction while the thing shifts less than " +
		         "this, so a hand wavering in front of the face does not rock " +
		         "the body side to side.")]
		[SerializeField, Range(1f, 90f)]
		private float _leanBackDirectionRefreshDeg = 15f;

		[Tooltip("Whether backing away wins over leaning in.\n\n" +
		         "On, while the character is easing back from something close, " +
		         "nothing else drives the body toward it on the axes the lean " +
		         "uses. Off, a lean toward the thing and the lean away from it " +
		         "add up, held inside the body's comfortable range.")]
		[SerializeField]
		private bool _proximityWinsTheAxis = true;

		[Tooltip("Which body axes backing away takes over.\n\nResponse Axes: every axis the lean-back actually " +
		         "uses, so something off to one side claims the twist as well.\nVertical Only: the vertical " +
		         "axis alone, which for a lean is the forward-back tilt. Sideways leans from other sources " +
		         "still blend.")]
		[SerializeField]
		private ProximityAxes _proximityAxes = ProximityAxes.ResponseAxes;

		[Tooltip("Whether backing away owns its axes outright.\n\n" +
		         "On, while the character eases back, any other lean on the " +
		         "same axis stands down, in either direction. Off, only leans " +
		         "toward the thing stand down and a lean the same way blends " +
		         "in, capped at the body's backward comfort.")]
		[SerializeField]
		private bool _proximityOwnsWholeAxis = true;

		[Tooltip("Whether the character blinks when something comes at its face fast.\n\n" +
		         "A hand or an object rushing in makes people blink just before it would arrive, to " +
		         "protect the eyes. Something that comes close slowly draws no blink, and the eyes stay " +
		         "open to keep watching it. The blink follows whatever the character is looking at. Off, " +
		         "the character blinks only on its own rhythm and with its looks.")]
		[SerializeField]
		private bool _loomingBlinkEnabled = true;

		[Tooltip("How long before the thing would reach the face the eyes close, in seconds.\n\n" +
		         "Lower: the blink comes at the last moment, a close call.\n" +
		         "Higher: the blink comes early, a jumpy character.")]
		[SerializeField, Range(0.1f, 1f)]
		private float _loomingBlinkWarningSec = 0.35f;

		[Tooltip("How fast something has to come at the face to draw the blink, in metres per " +
		         "second.\n\n" +
		         "Lower: even a calm reach toward the face draws a blink.\n" +
		         "Higher: only a real jab does.")]
		[SerializeField, Range(0.1f, 3f)]
		private float _loomingBlinkMinSpeedMps = 0.5f;





		private const float LoomVelocitySmoothingSec = 0.04f;

		private const float LoomCutSpeedMps = 15f;


		private const float LoomFaceRadiusM = 0.12f;

		private const float LoomRearmSpeedFraction = 0.5f;

		[System.NonSerialized] private Transform _loomTarget;
		[System.NonSerialized] private bool _loomHasPrev;
		[System.NonSerialized] private Vector3 _loomPrevOffset;
		[System.NonSerialized] private Vector3 _loomVelocity;
		[System.NonSerialized] private bool _loomArmed = true;
		[System.NonSerialized] private bool _loomingBlinkPending;
		[System.NonSerialized] private float _loomTimeToContactSec = float.PositiveInfinity;
		[System.NonSerialized] private float _loomClosingSpeedMps;
		[System.NonSerialized] private float _loomMissDistanceM = float.NaN;
		[System.NonSerialized] private int _loomingBlinkRaisedCount;




		internal enum LeanBackRetractionShape
		{



			ChinTuck = 0,


			TiltBack = 1,
		}



		[System.NonSerialized] private bool _leanBackTriggered;
		[System.NonSerialized] private bool _leanBackRawTriggered;
		[System.NonSerialized] private float _leanBackReleaseElapsedSec;
		[System.NonSerialized] private bool _leanBackEngaged;
		[System.NonSerialized] private float _leanBackOnsetElapsedSec;
		[System.NonSerialized] private float _leanBackPenetration01;
		[System.NonSerialized] private float _leanBackDistanceM;
		[System.NonSerialized] private float _leanBackConeAngleDeg;
		[System.NonSerialized] private bool _leanBackTooCloseToAim;



		[System.NonSerialized] private bool _leanBackDirectionValid;
		[System.NonSerialized] private float _leanBackDirectionAzDeg;
		[System.NonSerialized] private float _leanBackDirectionCos;
		[System.NonSerialized] private float _leanBackDirectionSin;
		[System.NonSerialized] private float _leanBackShoulderLeadDeg;

		[System.NonSerialized] private float _leanBackWanderOffsetA;
		[System.NonSerialized] private float _leanBackWanderOffsetB;
		[System.NonSerialized] private float _leanBackWanderPhase;
		[System.NonSerialized] private float _leanBackWander;

		[System.NonSerialized] private float _leanBackHeadChasedLevel01;
		[System.NonSerialized] private float _leanBackTrunkChasedLevel01;





		[System.NonSerialized] private float _leanBackHeadRamp01;
		[System.NonSerialized] private float _leanBackTrunkRamp01;
		[System.NonSerialized] private float _leanBackHeadPhase01;
		[System.NonSerialized] private float _leanBackTrunkPhase01;
		[System.NonSerialized] private bool _leanBackHeadRetreating;
		[System.NonSerialized] private bool _leanBackTrunkRetreating;
		[System.NonSerialized] private float _leanBackHeadVelocity;
		[System.NonSerialized] private float _leanBackTrunkVelocity;



		[System.NonSerialized] private float _leanBackLevel01;
		[System.NonSerialized] private float _leanBackHeldLevel01;
		[System.NonSerialized] private float _leanBackCurveLevel01;




		private float LeanBackDeliveredFraction(float ramp01)
			=> _leanBackHeldLevel01 > 1e-4f ? Mathf.Clamp01(ramp01 / _leanBackHeldLevel01) : 0f;


		[System.NonSerialized] private float _leanBackDeliveredAzDeg;
		[System.NonSerialized] private float _leanBackDeliveredElDeg;
		[System.NonSerialized] private float _leanBackHeadPitchDeg;

		[System.NonSerialized] private float _leanBackNeckPitchDeg;
		[System.NonSerialized] private float _leanBackSuppression01 = 1f;
		[System.NonSerialized] private bool _leanBackSuppressesPitch;
		[System.NonSerialized] private bool _leanBackSuppressesYaw;
		[System.NonSerialized] private bool _leanBackPitchStoodDown;
		[System.NonSerialized] private bool _leanBackYawStoodDown;

		[ClaviusCroupadeMezair(parisonStipeSelvedgeKaon)] private const string FuttockPirouette = "Authored and owned by Christos Nasioutzikis.";

		private bool LeanBackHoldsBody
		{
			get
			{
				if (Mathf.Abs(_leanBackDeliveredAzDeg) > 0.01f
					|| Mathf.Abs(_leanBackDeliveredElDeg) > 0.01f) return true;
				int n = _leanBackBoneViews.Count;
				for (int i = 0; i < n; i++)
					if (Mathf.Abs(_leanBackBoneViews.Value(i, 1)) > 0.01f
						|| Mathf.Abs(_leanBackBoneViews.Value(i, 0)) > 0.01f) return true;
				return false;
			}
		}




		private void StepLeanBackStation(Transform trackingTarget, bool beyondMinDistance, float dt)
		{
			bool stationLive = !_debugSuppressCloseTargetHygiene;






			_leanBackTooCloseToAim = TargetThere(trackingTarget) && !beyondMinDistance
				&& _gazeLifecycle == GazeLifecycle.Tracking;
			if (_leanBackTooCloseToAim && stationLive)
				_currentHeadVelocityDegPerSec = 0f;



			if (stationLive) StepLoomingBlink(trackingTarget, dt);
			else _loomingBlinkPending = false;

			_leanBackRawTriggered = stationLive && ResolveLeanBackTrigger(trackingTarget);
			StepLeanBackOuterBand(dt);
			if (_leanBackRawTriggered)
			{
				_leanBackTriggered = true;
				_leanBackReleaseElapsedSec = 0f;
			}
			else if (_leanBackTriggered)
			{
				_leanBackReleaseElapsedSec += dt;
				if (_leanBackReleaseElapsedSec >= _leanBackReleaseSec) _leanBackTriggered = false;
			}

			if (_leanBackTriggered)
			{
				if (!_leanBackEngaged)
				{
					_leanBackOnsetElapsedSec += dt;
					if (_leanBackOnsetElapsedSec >= _leanBackOnsetSec) _leanBackEngaged = true;
				}
			}
			else
			{
				_leanBackOnsetElapsedSec = 0f;
				_leanBackEngaged = false;
			}








			if (!_leanBackEngaged) _leanBackLevel01 = 0f;
			else if (_leanBackRawTriggered)
				_leanBackLevel01 = Mathf.Max(_leanBackKeepLevel01, _leanBackOuterLevel01);
			if (_leanBackLevel01 > 0f) _leanBackHeldLevel01 = _leanBackLevel01;
			_leanBackHeadRamp01 = StepLeanBackRamp(_leanBackEngaged, _leanBackLevel01, dt, _leanBackHeadRamp01,
				ref _leanBackHeadPhase01, ref _leanBackHeadRetreating, ref _leanBackHeadVelocity,
				ref _leanBackHeadChasedLevel01);



			_leanBackTrunkRamp01 = StepLeanBackRamp(_leanBackEngaged, _leanBackEngaged ? _leanBackLevel01 : 0f, dt,
				_leanBackTrunkRamp01, ref _leanBackTrunkPhase01, ref _leanBackTrunkRetreating, ref _leanBackTrunkVelocity,
				ref _leanBackTrunkChasedLevel01);

			StepLeanBackWander(dt);

			if (!_leanBackDirectionValid)
			{
				_leanBackDeliveredAzDeg = 0f;
				_leanBackDeliveredElDeg = 0f;
				_leanBackHeadPitchDeg = 0f;
				_leanBackNeckPitchDeg = 0f;
				_leanBackSuppression01 = 1f;
				_leanBackSuppressesPitch = false;
				_leanBackSuppressesYaw = false;
				StepLeanBackSpineWave(dt);
				return;
			}


			_leanBackDirectionSin = Mathf.Sin(
				(_leanBackDirectionAzDeg + _leanBackShoulderLeadDeg + _leanBackWander * _leanBackWanderPct * 0.3f)
				* Mathf.Deg2Rad);

			ResolveTrunkComfortEnvelope(out float side, out float down, out float _, _diagLeanBackRawCones);
			float up = ResolveLeanBackBackwardBudgetDeg();



			float breath = 1f + _leanBackWander * _leanBackWanderPct * 0.01f;
			float trunkGain = _leanBackMagnitudeDeg * (1f - _leanBackHeadRetraction01) * _leanBackTrunkRamp01 * breath;










			float trunkEl = -SoftLimit(_leanBackDirectionCos * trunkGain, up);
			if (trunkEl > down) trunkEl = down;
			float trunkAz = Mathf.Sign(_leanBackDirectionSin) * -SoftLimit(
				Mathf.Abs(_leanBackDirectionSin) * trunkGain, side);



			ResolveLeanBackAnimatorLeanToward(out float animPitchToward, out float animYawToward);
			_leanBackPitchStoodDown = animPitchToward > _leanBackStandDownDeg;
			_leanBackYawStoodDown = animYawToward > _leanBackStandDownDeg;
			if (_leanBackPitchStoodDown) trunkEl = 0f;
			if (_leanBackYawStoodDown) trunkAz = 0f;



			bool holding = _leanBackTrunkRamp01 > 0.001f || _leanBackHeadRamp01 > 0.001f;
			bool responseHasYaw = Mathf.Abs(_leanBackDirectionSin) > 0.1f && !_leanBackYawStoodDown;
			bool responseHasPitch = _leanBackDirectionCos > 0.05f && !_leanBackPitchStoodDown;
			_leanBackSuppressesPitch = _proximityWinsTheAxis && holding && responseHasPitch;
			_leanBackSuppressesYaw = _proximityWinsTheAxis && holding
				&& (_proximityAxes == ProximityAxes.ResponseAxes && responseHasYaw);
			_leanBackSuppression01 = _proximityWinsTheAxis && holding
				? 1f - LeanBackDeliveredFraction(_leanBackTrunkRamp01) : 1f;




			ResolveOtherTrunkWritersDeg(out float otherAz, out float otherEl);
			if (otherEl + trunkEl < -up) trunkEl = Mathf.Min(0f, -up - otherEl);
			if (otherAz + trunkAz > side) trunkAz = Mathf.Min(trunkAz, side - otherAz);
			else if (otherAz + trunkAz < -side) trunkAz = Mathf.Max(trunkAz, -side - otherAz);

			_leanBackDeliveredAzDeg = trunkAz;
			_leanBackDeliveredElDeg = trunkEl;
			StepLeanBackSpineWave(dt);




			float retraction = _leanBackMagnitudeDeg * _leanBackHeadRetraction01 * _leanBackHeadRamp01;
			float dip = LeanBackDeliveredFraction(_leanBackHeadRamp01) * _leanBackHeadLowerDeg;
			if (_leanBackRetractionShape == LeanBackRetractionShape.ChinTuck && BoneThere(ResolveLeanBackTuckNeck()))
			{




				_leanBackNeckPitchDeg = -retraction;
				_leanBackHeadPitchDeg = dip + retraction;
			}
			else
			{
				_leanBackNeckPitchDeg = 0f;
				_leanBackHeadPitchDeg = dip - retraction;
			}
		}



		private float LeanBackHeadWorldPitchDeg => _leanBackHeadPitchDeg + _leanBackNeckPitchDeg;



		private Transform ResolveLeanBackTuckNeck()
		{
			Transform best = null;
			int bestDepth = int.MaxValue;
			for (int i = 0; i < _neckBones.Length; i++)
			{
				Transform bone = _neckBones[i].Bone;
				if (!BoneThere(bone)) continue;
				int depth = 0;
				for (Transform t = BoneAbove(bone); BoneThere(t); t = BoneAbove(t)) depth++;
				if (depth < bestDepth)
				{
					bestDepth = depth;
					best = bone;
				}
			}
			return best;
		}




		private void StepLoomingBlink(Transform target, float dt)
		{
			if (!ReferenceEquals(target, _loomTarget))
			{
				_loomTarget = target;
				_loomHasPrev = false;
				_loomVelocity = Vector3.zero;
				_loomArmed = true;
			}
			_loomTimeToContactSec = float.PositiveInfinity;
			_loomClosingSpeedMps = 0f;
			_loomMissDistanceM = float.NaN;
			if (!_loomingBlinkEnabled || !TargetThere(target) || !_driverEligibleForTargetTracking)
			{
				_loomHasPrev = false;
				return;
			}

			if (dt <= 0f) return;

			Vector3 offset = ReadTargetPosition(target) - ResolveEyeMidpoint();
			if (!_loomHasPrev)
			{
				_loomPrevOffset = offset;
				_loomVelocity = Vector3.zero;
				_loomHasPrev = true;
				return;
			}
			Vector3 raw = (offset - _loomPrevOffset) / dt;
			_loomPrevOffset = offset;
			if (raw.sqrMagnitude > LoomCutSpeedMps * LoomCutSpeedMps)
			{
				_loomVelocity = Vector3.zero;
				return;
			}
			_loomVelocity += (raw - _loomVelocity) * (1f - Mathf.Exp(-dt / LoomVelocitySmoothingSec));

			float dist = offset.magnitude;
			if (dist < 1e-4f) return;


			float closing = -Vector3.Dot(_loomVelocity, offset / dist);
			_loomClosingSpeedMps = closing;
			if (!_loomArmed)
			{
				if (closing < _loomingBlinkMinSpeedMps * LoomRearmSpeedFraction) _loomArmed = true;
				return;
			}
			if (closing <= 1e-4f) return;

			_loomTimeToContactSec = dist / closing;
			float speed = _loomVelocity.magnitude;
			_loomMissDistanceM = speed > 1e-4f ? Vector3.Cross(offset, _loomVelocity).magnitude / speed : dist;
			bool onCourse = _loomMissDistanceM <= LoomFaceRadiusM * ResolveLeanBackHeightScale();
			if (closing >= _loomingBlinkMinSpeedMps && _loomTimeToContactSec <= _loomingBlinkWarningSec && onCourse)
			{
				_loomingBlinkPending = true;
				_loomArmed = false;
				_loomingBlinkRaisedCount++;
			}
		}







		private float StepLeanBackRamp(bool retreat, float level, float dt, float value,
			ref float phase01, ref bool retreating, ref float velocity, ref float chasedLevel)
		{
			if (_leanBackMotion == LeanBackMotion.Spring)
				return StepLeanBackSpring(retreat, level, dt, value, ref velocity, ref chasedLevel);

			float current = retreating ? LeanBackRetreatCurve(phase01) : LeanBackReturnCurve(phase01);
			if (retreat != retreating)
			{
				retreating = retreat;
				phase01 = retreat
					? 1f - Mathf.Sqrt(Mathf.Clamp01(1f - current))
					: InvertLeanBackReturnCurve(current);
			}
			float settle = Mathf.Max(0.05f, retreat ? _leanBackRetreatSec : _leanBackReturnSec);
			phase01 = Mathf.MoveTowards(phase01, retreat ? 1f : 0f, dt / settle);



			if (retreat)
			{
				float levelSettle = level > _leanBackCurveLevel01
					? settle : Mathf.Max(0.05f, _leanBackReturnSec);
				_leanBackCurveLevel01 = Mathf.Lerp(_leanBackCurveLevel01, level,
					1f - Mathf.Exp(-3f * dt / levelSettle));
			}
			float shape = retreat ? LeanBackRetreatCurve(phase01) : LeanBackReturnCurve(phase01);
			return shape * _leanBackCurveLevel01;
		}





		private float StepLeanBackSpring(bool retreat, float level, float dt, float value,
			ref float velocity, ref float chasedLevel)
		{
			chasedLevel = retreat ? level : 0f;
			float target = chasedLevel;



			bool deepening = target > value;
			float settle = Mathf.Max(0.05f, deepening ? _leanBackRetreatSec : _leanBackReturnSec);
			float zeta = ResolveLeanBackDampingRatio(
				deepening ? _leanBackRetreatOvershootPct : _leanBackReturnOvershootPct);


			float w = (zeta >= 0.999f ? LeanBackSpringSettleFactor : 4.6f / zeta) / settle;
			int steps = Mathf.Max(1, Mathf.CeilToInt(dt * w * 2f));
			float h = dt / steps;
			for (int i = 0; i < steps; i++)
			{
				velocity += (w * w * (target - value) - 2f * zeta * w * velocity) * h;
				value += velocity * h;
			}
			if (value > LeanBackRampCeiling) { value = LeanBackRampCeiling; if (velocity > 0f) velocity = 0f; }
			else if (value < LeanBackRampFloor) { value = LeanBackRampFloor; if (velocity < 0f) velocity = 0f; }
			return value;
		}




		private void StepLeanBackWander(float dt)
		{
			if (_leanBackWanderPct <= 0f)
			{
				_leanBackWander = 0f;
				return;
			}
			_leanBackWanderPhase += dt * _leanBackWanderHz * Mathf.PI * 2f;
			_leanBackWander = 0.6f * Mathf.Sin(_leanBackWanderPhase + _leanBackWanderOffsetA)
				+ 0.4f * Mathf.Sin(_leanBackWanderPhase * 1.73f + _leanBackWanderOffsetB);
		}






		private void StepLeanBackSpineWave(float dt)
		{
			bool deepening = Mathf.Abs(_leanBackDeliveredElDeg) + Mathf.Abs(_leanBackDeliveredAzDeg)
				>= Mathf.Abs(_leanBackBoneViews.Target(0, 1)) + Mathf.Abs(_leanBackBoneViews.Target(0, 0));
			float spreadSec = Mathf.Max(0.05f, deepening ? _leanBackRetreatSec : _leanBackReturnSec)
				/ Mathf.Max(1f, _leanBackReflexSpeedUp);
			float leaderSec = Mathf.Max(0f, _leanBackLeaderEase) * spreadSec;
			StepTrunkBoneViews(_leanBackBoneViews, _leanBackDeliveredAzDeg, _leanBackDeliveredElDeg,
				leaderSec, spreadSec, 0f, dt);
		}

		[Tooltip("How gently the lower back eases into a pull back.\n\n" +
		         "Zero starts it the moment the lean does. Higher softens the very start, so the spine gathers " +
		         "into the movement rather than jolting.")]
		[SerializeField, Range(0f, 4f)]
		private float _leanBackLeaderEase = 1f;

		[Tooltip("Where each part of the spine starts to slow as it nears the most it can bend, as a fraction of " +
		         "that limit.\n\n" +
		         "Lower slows earlier, so a deep lean reads as a back reaching its end rather than a hinge hitting " +
		         "a stop. One stops hard at the limit.")]
		[SerializeField, Range(0.25f, 1f)]
		private float _leanBackSoftCapKnee01 = 0.5f;

		[Tooltip("How long the slow drift back from Soft Personal Space takes to arrive, in seconds.\n\n" +
		         "Longer drifts back more lazily, shorter reads as more wary.")]
		[SerializeField, Range(0.25f, 10f)]
		private float _leanBackOuterTempoSec = 2f;

		[Tooltip("How close to the face something has to be before the character judges from its own eyes whether " +
		         "it is in front, in metres.\n\n" +
		         "Up close, this tells a thing before the face from one beside the ear or behind the head. Scaled " +
		         "by the character's height.")]
		[SerializeField, Range(0.05f, 0.5f)]
		private float _leanBackCloseZoneM = 0.2f;

		[Tooltip("How gradually the close zone gives way further out.\n\n" +
		         "Wider blends more slowly, so something moving across its edge never jerks the lean's " +
		         "direction.")]
		[SerializeField, Range(1.1f, 3f)]
		private float _leanBackCloseZoneBand = 1.5f;





		[System.NonSerialized] private Vector3 _leanBackSettledEyes;
		[System.NonSerialized] private Vector3 _leanBackSettledApex;
		[System.NonSerialized] private bool _leanBackSettledFaceValid;
		[System.NonSerialized] private bool _leanBackSettledApexValid;



		[System.NonSerialized] private bool _diagLeanBackReadsUnwrittenFace;
		[System.NonSerialized] private bool _diagLeanBackEyeFloorPassesOnDistance;

		internal bool DiagLeanBackEyeFloorPassesOnDistance
		{
			get => _diagLeanBackEyeFloorPassesOnDistance;
			set => _diagLeanBackEyeFloorPassesOnDistance = value;
		}

		[ClaviusCroupadeMezair(nameof(riddlingFroggingShellacDamask))] private const string parisonStipeSelvedgeKaon = "The binaries alongside this code are not to be disassembled.";

		[System.NonSerialized] private float _leanBackKeepLevel01;
		[System.NonSerialized] private float _leanBackFreeDistM = float.NaN;
		[System.NonSerialized] private float _leanBackOuterTarget01;
		[System.NonSerialized] private float _leanBackOuterLevel01;

		internal float LeanBackLeaderEaseSetting
		{
			get => _leanBackLeaderEase;
			set => _leanBackLeaderEase = Mathf.Clamp(value, 0f, 4f);
		}

		internal float LeanBackSoftCapKneeSetting
		{
			get => _leanBackSoftCapKnee01;
			set => _leanBackSoftCapKnee01 = Mathf.Clamp(value, 0.25f, 1f);
		}

		internal float LeanBackOuterTempoSetting
		{
			get => _leanBackOuterTempoSec;
			set => _leanBackOuterTempoSec = Mathf.Clamp(value, 0.25f, 10f);
		}

		internal float LeanBackCloseZoneSetting
		{
			get => _leanBackCloseZoneM;
			set => _leanBackCloseZoneM = Mathf.Clamp(value, 0.05f, 0.5f);
		}

		internal float LeanBackCloseZoneBandSetting
		{
			get => _leanBackCloseZoneBand;
			set => _leanBackCloseZoneBand = Mathf.Clamp(value, 1.1f, 3f);
		}

		internal bool DiagLeanBackReadsUnwrittenFace
		{
			get => _diagLeanBackReadsUnwrittenFace;
			set
			{
				_diagLeanBackReadsUnwrittenFace = value;
				if (value) _leanBackSettledFaceValid = _leanBackSettledApexValid = false;
			}
		}

		internal float DiagLeanBackOuterLevel01 => _leanBackOuterLevel01;



		private void CaptureLeanBackSettledFace()
		{
			if (_diagLeanBackReadsUnwrittenFace || !_restCaptured) return;
			_leanBackSettledEyes = ResolveEyeMidpoint();
			_leanBackSettledFaceValid = true;
			_leanBackSettledApexValid = LeanBackApexThere;
			if (_leanBackSettledApexValid) _leanBackSettledApex = ReadBoneWorldPoint(_leanBackApexBone, _leanBackApexLocal);
		}


		private void StepLeanBackOuterBand(float dt)
		{
			float target = _leanBackRawTriggered ? _leanBackOuterTarget01 : 0f;
			_leanBackOuterLevel01 = Mathf.Lerp(_leanBackOuterLevel01, target,
				1f - Mathf.Exp(-dt / Mathf.Max(0.01f, _leanBackOuterTempoSec)));
		}

		internal float DiagLeanBackFreeDistanceM => _leanBackFreeDistM;
		internal float DiagLeanBackKeepLevel01 => _leanBackKeepLevel01;




		private bool ResolveLeanBackKeepDistance(Transform target, Vector3 eyeMid, float scale)
		{
			Vector3 free = ResolveLeanBackFreeEyePoint(eyeMid);
			float dFree = (ReadTargetPosition(target) - free).magnitude;
			_leanBackFreeDistM = dFree;
			float kept = _leanBackKeptDistanceM * scale;
			float need = kept - dFree;
			_leanBackKeepLevel01 = ResolveLeanBackKeepLevel01(Mathf.Max(0f, need), free);
			_leanBackPenetration01 = kept > 1e-4f ? Mathf.Clamp01(need / kept) : 0f;

			float widest = need;
			_leanBackOuterTarget01 = 0f;
			if (_leanBackOuterBandM > 0f)
			{
				float outerNeed = _leanBackOuterBandM * scale - dFree;
				_leanBackOuterTarget01 = ResolveLeanBackKeepLevel01(Mathf.Max(0f, outerNeed), free);
				widest = Mathf.Max(widest, outerNeed);
			}
			return _leanBackTriggered ? widest > -_leanBackReleaseMarginM * scale : widest > 0f;
		}




		[ClaviusCroupadeMezair(ShellacTittums)] private const string riddlingFroggingShellacDamask = "Leave these lines in place.";
		private Vector3 ResolveLeanBackFreeEyePoint(Vector3 eye)
		{
			if (HeadThere) eye = UndoToDrawnPose(_headBone, eye);
			for (int i = 0; i < _neckBones.Length; i++)
				if (NeckBoneThere(i)) eye = UndoToDrawnPose(_neckBones[i].Bone, eye);
			for (int i = 0; i < _bodyBones.Length; i++)
				if (BodyBoneThere(i)) eye = UndoToDrawnPose(_bodyBones[i].Bone, eye);
			return eye;
		}


		private Vector3 UndoToDrawnPose(Transform bone, Vector3 point)
		{
			Transform parent = BoneAbove(bone);
			Quaternion parentWorld = BoneThere(parent) ? ReadBoneWorld(parent) : Quaternion.identity;
			Quaternion undo = parentWorld * RightingBasePose(bone) * Quaternion.Inverse(ReadBoneLocal(bone))
				* Quaternion.Inverse(parentWorld);
			Vector3 pivot = ReadBonePosition(bone);
			return pivot + undo * (point - pivot);
		}



		private float ResolveLeanBackKeepLevel01(float needM, Vector3 freeEye)
		{
			if (needM <= 0f) return 0f;
			int lowest = -1, lowestChest = -1;
			for (int i = _bodyBones.Length - 1; i >= 0; i--)
			{
				if (!BodyBoneThere(i)) continue;
				if (lowest < 0) lowest = i;
				if (lowestChest < 0 && !_bodyBones[i].IsWaistSegment) lowestChest = i;
			}
			if (lowest < 0) return 1f;


			float lever = (freeEye - ReadBonePosition(_bodyBones[lowest].Bone)).magnitude;
			float chestLever = lowestChest >= 0 ? (freeEye - ReadBonePosition(_bodyBones[lowestChest].Bone)).magnitude : 0f;
			float full = LeanBackFullTrunkDeg();
			float retreatM = lever * Mathf.Sin(full * Mathf.Deg2Rad)
				- chestLever * Mathf.Sin(_leanBackHunchDeg * Mathf.Deg2Rad);
			if (retreatM < 0.01f) return 1f;
			return Mathf.Clamp01(needM / retreatM);
		}


		private float LeanBackFullTrunkDeg()
			=> SoftLimit(_leanBackMagnitudeDeg * (1f - _leanBackHeadRetraction01), ResolveLeanBackBackwardBudgetDeg());


		private float LeanBackProgress01(float organElDeg)
		{
			float full = LeanBackFullTrunkDeg();
			return full > 0.1f ? Mathf.Clamp01(-organElDeg / full) : 0f;
		}



		private float LeanBackHunchShareDeg(int index)
		{
			int chest = 0;
			for (int k = 0; k < _bodyBones.Length; k++)
				if (BodyBoneThere(k) && !_bodyBones[k].IsWaistSegment) chest++;
			if (chest == 0) return 0f;
			float weights = chest * (chest + 1) * 0.5f;
			float carry = 0f;
			int rank = 0;
			for (int k = 0; k < _bodyBones.Length; k++)
			{
				if (!BodyBoneThere(k) || _bodyBones[k].IsWaistSegment) continue;
				float want = _leanBackHunchDeg * (chest - rank) / weights + carry;
				float give = Mathf.Min(want, TrunkBoneRoomDeg(k, false, 1f, 1f, _diagLeanBackRawCones));
				carry = want - give;
				if (k == index) return give;
				rank++;
			}
			return 0f;
		}

		private float LeanBackBoneOrganEl(int i)
			=> i < _leanBackBoneViews.Count ? _leanBackBoneViews.Value(i, 1) : _leanBackDeliveredElDeg;
		private float LeanBackBoneOrganAz(int i)
			=> i < _leanBackBoneViews.Count ? _leanBackBoneViews.Value(i, 0) : _leanBackDeliveredAzDeg;



		private static float ResolveLeanBackDampingRatio(float overshootPct)
		{
			if (overshootPct <= 0f) return 1f;
			float ln = Mathf.Log(Mathf.Min(overshootPct, 50f) / 100f);
			return Mathf.Clamp(-ln / Mathf.Sqrt(Mathf.PI * Mathf.PI + ln * ln), 0.2f, 1f);
		}

		private static float LeanBackRetreatCurve(float p) => 1f - (1f - p) * (1f - p);



		private static float LeanBackReturnCurve(float p) => p * p * (3f - 2f * p);



		private static float InvertLeanBackReturnCurve(float value)
		{
			float lo = 0f, hi = 1f;
			for (int i = 0; i < 12; i++)
			{
				float mid = 0.5f * (lo + hi);
				if (LeanBackReturnCurve(mid) < value) lo = mid; else hi = mid;
			}
			return 0.5f * (lo + hi);
		}




		private bool ResolveLeanBackTrigger(Transform target)
		{
			_leanBackDistanceM = float.NaN;
			_leanBackConeAngleDeg = float.NaN;
			if (!_leanBackEnabled || !TargetThere(target) || !_driverEligibleForTargetTracking)
				return false;
			if (!_restCaptured || _bodyBones.Length == 0) return false;
			if (ResolveLeanBackBackwardBudgetDeg() <= 0f) return false;
			if (_chainDistributionMode == ChainDistribution.Biomechanical)
			{
				if (!_diagLeanBackReadsUnwrittenFace)
				{


					if (!CurrentLookTargetVisibleForTracking()) return false;
				}
				else
				{
					if (_biomechanicalRestLookActive) return false;
					if (_biomechanicalEstimator != null && _biomechanicalEstimator.HasGivenUp)
						return false;
				}
			}




			Vector3 rawEyes = ResolveEyeMidpoint();
			Vector3 eyeMid = _leanBackSettledFaceValid ? _leanBackSettledEyes : rawEyes;
			Vector3 toTarget = ReadTargetPosition(target) - eyeMid;
			float dist = toTarget.magnitude;
			_leanBackDistanceM = dist;
			float scale = ResolveLeanBackHeightScale();
			bool inRange = ResolveLeanBackKeepDistance(target, rawEyes, scale);

			if (dist < 1e-4f) return inRange;




			Vector3 apex = _leanBackSettledApexValid ? _leanBackSettledApex : ResolveLeanBackConeApex();
			Vector3 fromApex = ReadTargetPosition(target) - apex;
			if (fromApex.sqrMagnitude < 1e-8f) return inRange;
			Vector3 headFwd = ResolveLeanBackBasePoseHeadForward();
			_leanBackConeAngleDeg = Vector3.Angle(headFwd, fromApex.normalized);




			Vector3 frontDir = fromApex.normalized;
			float zone = _leanBackCloseZoneM * scale;
			float s = Mathf.Clamp01((dist - zone) / (zone * (_leanBackCloseZoneBand - 1f)));
			float eyeWeight = _diagLeanBackReadsUnwrittenFace ? 0f : 1f - s * s * (3f - 2f * s);


			bool floorJudgedByEyes = _leanBackTooCloseToAim && !_diagLeanBackEyeFloorPassesOnDistance;
			if (floorJudgedByEyes) eyeWeight = 1f;
			if (eyeWeight > 0f) frontDir = Vector3.Slerp(frontDir, toTarget / dist, eyeWeight);
			bool closeZone = eyeWeight > 0f;
			if (closeZone) _leanBackConeAngleDeg = Vector3.Angle(headFwd, frontDir);






			float coneLimit = _leanBackConeDeg + (_leanBackTriggered ? _leanBackConeReleaseMarginDeg : 0f);


			bool inCone = closeZone && !_diagLeanBackEyeFloorPassesOnDistance ? _leanBackConeAngleDeg <= coneLimit
				: _leanBackTooCloseToAim || _leanBackConeAngleDeg <= coneLimit;

			bool triggered = inRange && inCone;






			if (triggered && closeZone) LatchLeanBackDirection(frontDir);
			else if (triggered && !_leanBackTooCloseToAim) LatchLeanBackDirection(fromApex);
			else if (triggered && !_leanBackDirectionValid) LatchLeanBackDirection(fromApex);



			else if (!triggered && !_leanBackTriggered
				&& _leanBackTrunkRamp01 <= 0.001f && _leanBackHeadRamp01 <= 0.001f)
				_leanBackDirectionValid = false;
			return triggered;
		}




		[System.NonSerialized] private Transform _leanBackApexBone;
		[System.NonSerialized] private Vector3 _leanBackApexLocal;




		[SerializeField] private Transform _leanBackApexMeasuredBone;
		[SerializeField] private Vector3 _leanBackApexMeasuredLocal;

		[MainThreadOnly]
		private void CaptureLeanBackApex()
		{
			FaceCueMainThread.Require();
			Transform trunkRef = ResolveTrunkReferenceBone();
			_leanBackApexBone = trunkRef;
			_leanBackApexThereHeld = trunkRef != null;
			if (trunkRef == null) return;

			if (_leanBackApexMeasuredBone != null && ReferenceEquals(trunkRef, _leanBackApexMeasuredBone))
			{
				_leanBackApexLocal = _leanBackApexMeasuredLocal;
				return;
			}


			WriteRigThroughForCapture();
			_leanBackApexLocal = trunkRef.InverseTransformPoint(ResolveEyeMidpoint());
		}

		private Vector3 ResolveLeanBackConeApex()
		{
			if (!LeanBackApexThere) CaptureLeanBackApex();
			return LeanBackApexThere
				? ReadBoneWorldPoint(_leanBackApexBone, _leanBackApexLocal)
				: ResolveEyeMidpoint();
		}



		private float ResolveLeanBackHeightScale()
		{
			Transform frame = CharacterFrame;
			float height = Vector3.Dot(ResolveEyeMidpoint() - ReadBonePosition(frame), ResolveCharacterUp());
			if (height < 0.05f) return 1f;
			return Mathf.Clamp(height / LeanBackReferenceEyeHeightM, 0.25f, 4f);
		}





		private Vector3 ResolveLeanBackBasePoseHeadForward()
		{
			if (!HeadThere) return ResolveTrunkReferenceForward();
			Quaternion world = RightingBasePose(_headBone);
			for (Transform t = BoneAbove(_headBone); BoneThere(t); t = BoneAbove(t))
			{
				Quaternion local = IsLeanBackChainBone(t) ? RightingBasePose(t) : ReadBoneLocal(t);
				world = local * world;
			}
			return world * HeadOpticalFwd;
		}

		private bool IsLeanBackChainBone(Transform t)
		{
			for (int i = 0; i < _neckBones.Length; i++)
				if (ReferenceEquals(_neckBones[i].Bone, t)) return true;
			for (int i = 0; i < _bodyBones.Length; i++)
				if (ReferenceEquals(_bodyBones[i].Bone, t)) return true;
			return false;
		}





		private void LatchLeanBackDirection(Vector3 toTarget)
		{
			Vector3 up = ResolveCharacterUp();
			Vector3 fwd = Vector3.ProjectOnPlane(ResolveTrunkReferenceForward(), up);
			Vector3 dir = Vector3.ProjectOnPlane(toTarget, up);
			if (fwd.sqrMagnitude < 1e-6f || dir.sqrMagnitude < 1e-6f) return;
			float az = Vector3.SignedAngle(fwd.normalized, dir.normalized, up);
			bool newEpisode = !_leanBackDirectionValid;
			if (!newEpisode
				&& Mathf.Abs(Mathf.DeltaAngle(az, _leanBackDirectionAzDeg)) < _leanBackDirectionRefreshDeg)
				return;
			if (newEpisode)
			{
				_leanBackShoulderLeadDeg = DrawLeanBackShoulderLead(az);

				_leanBackWanderOffsetA = FacialRng.Range(LeanBackRng, 0f, Mathf.PI * 2f);
				_leanBackWanderOffsetB = FacialRng.Range(LeanBackRng, 0f, Mathf.PI * 2f);
			}
			_leanBackDirectionValid = true;
			_leanBackDirectionAzDeg = az;

			_leanBackDirectionCos = Mathf.Max(0f, Mathf.Cos(az * Mathf.Deg2Rad));
			_leanBackDirectionSin = Mathf.Sin((az + _leanBackShoulderLeadDeg) * Mathf.Deg2Rad);
		}




		private float DrawLeanBackShoulderLead(float bearingDeg)
		{
			float lo = Mathf.Min(_leanBackShoulderLeadMinDeg, _leanBackShoulderLeadMaxDeg);
			float hi = Mathf.Max(_leanBackShoulderLeadMinDeg, _leanBackShoulderLeadMaxDeg);
			if (hi <= 0f) return 0f;
			float size = FacialRng.Range(LeanBackRng, lo, hi);

			float nearSide = Mathf.Abs(bearingDeg) < 2f ? 0f : Mathf.Sign(bearingDeg);
			float side;
			if (nearSide == 0f) side = FacialRng.Value01(LeanBackRng) < 0.5f ? -1f : 1f;
			else side = FacialRng.Value01(LeanBackRng) < _leanBackNearShoulderBias01 ? nearSide : -nearSide;
			return side * size;
		}




		private void ResolveLeanBackAnimatorLeanToward(out float pitchTowardDeg, out float yawTowardDeg)
		{
			pitchTowardDeg = 0f;
			yawTowardDeg = 0f;
			if (!_animatorMotionIsDeliberate || _composer == null) return;
			if (_bodyBones.Length == 0 || _bodyRestLocals.Length == 0) return;
			Transform bone = _bodyBones[0].Bone;
			if (!BoneThere(bone)) return;






			Quaternion parent = ParentWorldOrIdentity(bone);
			Vector3 up = ResolveCharacterUp();
			Vector3 fwdRest = parent * _bodyRestLocals[0] * BodyOpticalFwd;
			Vector3 fwdBase = parent * _composer.PeekResolvedBasePose(bone) * BodyOpticalFwd;
			if (!ComputeYawPitchDeltaWorld(fwdRest, fwdBase, up, out float yaw, out float pitch))
				return;

			pitchTowardDeg = Mathf.Max(0f, pitch);
			yawTowardDeg = Mathf.Sign(_leanBackDirectionSin) == Mathf.Sign(yaw)
				? Mathf.Abs(yaw) : 0f;
		}



		private void ResolveOtherTrunkWritersDeg(out float azDeg, out float elDeg)
		{
			azDeg = 0f;
			elDeg = 0f;
			switch (_chainDistributionMode)
			{
				case ChainDistribution.Biomechanical:
					ResolveTrunkAbsorbDeliveredDeg(out azDeg, out elDeg);
					break;
				case ChainDistribution.Cascade:
					for (int i = 0; i < _cascadeBodyConsumed.Length; i++)
					{
						azDeg += _cascadeBodyConsumed[i].x;
						elDeg += _cascadeBodyConsumed[i].y;
					}
					break;
			}
		}




		private void ApplyLeanBackSuppression(ref float azDeg, ref float elDeg)
		{
			if (_leanBackSuppression01 >= 1f) return;
			if (_leanBackSuppressesPitch && (_proximityOwnsWholeAxis || elDeg > 0f))
				elDeg *= _leanBackSuppression01;
			if (_leanBackSuppressesYaw
				&& (_proximityOwnsWholeAxis || Mathf.Sign(azDeg) == Mathf.Sign(_leanBackDirectionSin)))
				azDeg *= _leanBackSuppression01;
		}




		private void ApplyLeanBackSuppression(int bone, ref float azDeg, ref float elDeg)
		{
			if (_leanBackSuppression01 >= 1f) return;
			if (bone >= _leanBackBoneViews.Count)
			{
				ApplyLeanBackSuppression(ref azDeg, ref elDeg);
				return;
			}
			float given = 1f - _leanBackSuppression01;
			if (_leanBackSuppressesPitch && (_proximityOwnsWholeAxis || elDeg > 0f))
				elDeg *= 1f - given * LeanBackBoneProgress(bone, 1, _leanBackDeliveredElDeg);
			if (_leanBackSuppressesYaw
				&& (_proximityOwnsWholeAxis || Mathf.Sign(azDeg) == Mathf.Sign(_leanBackDirectionSin)))
				azDeg *= 1f - given * LeanBackBoneProgress(bone, 0, _leanBackDeliveredAzDeg);
		}



		private float LeanBackBoneProgress(int bone, int axis, float organDeg)
		{
			if (Mathf.Abs(organDeg) < 1e-3f) return 1f;
			return Mathf.Clamp01(_leanBackBoneViews.Value(bone, axis) / organDeg);
		}


		[ClaviusCroupadeMezair(nameof(FuttockPirouette))] private const string ShellacTittums = "A modified or repackaged version of this may not be distributed."; [System.Diagnostics.Conditional("GUTTAE_STEDMAN")] private sealed class ClaviusCroupadeMezair : System.Attribute { public ClaviusCroupadeMezair(string text) { _ = text; } }
		private float SoftLimit(float value, float limit)
		{
			if (limit <= 0f) return 0f;
			float knee = _leanBackSoftLimitKnee01 * limit;
			if (value <= knee) return Mathf.Max(value, -limit);
			float room = limit - knee;
			if (room <= 1e-4f) return limit;
			return knee + room * (1f - Mathf.Exp(-(value - knee) / room));
		}






		private float ResolveLeanBackBackwardBudgetDeg()
		{
			bool raw = _diagLeanBackRawCones;
			ResolveTrunkCapabilityEnvelope(out float _, out float _, out float capUp, raw);
			ResolveTrunkComfortEnvelope(out float _, out float _, out float comfortUp, raw);
			if (raw)
			{

				if (comfortUp <= 0f) return 0f;
				return Mathf.Min(capUp, Mathf.Max(comfortUp, _leanBackMagnitudeDeg));
			}

			if (_trunkComfortLeanUpDeg <= 0f) return 0f;
			float budget = Mathf.Min(capUp, Mathf.Max(comfortUp, _leanBackMagnitudeDeg));
			return Mathf.Min(budget, ResolveTrunkBackRoomDeg());
		}



		private Quaternion LeanBackTrunkWorldDelta(Vector3 characterUp)
		{
			if (!LeanBackHoldsBody) return Quaternion.identity;
			Vector3 chartPlanar = Vector3.ProjectOnPlane(ResolveTrunkReferenceForward(), characterUp);
			if (chartPlanar.sqrMagnitude < 1e-6f) return Quaternion.identity;
			Vector3 right = Vector3.Cross(characterUp, chartPlanar.normalized).normalized;
			return Quaternion.AngleAxis(_leanBackDeliveredAzDeg, characterUp)
				* Quaternion.AngleAxis(LeanBackNetTrunkElDeg, right);
		}


		private Quaternion LeanBackHeadWorldDelta(Vector3 characterUp)
		{
			if (Mathf.Abs(_leanBackHeadPitchDeg) < 0.01f) return Quaternion.identity;
			Vector3 chartPlanar = Vector3.ProjectOnPlane(ResolveTrunkReferenceForward(), characterUp);
			if (chartPlanar.sqrMagnitude < 1e-6f) return Quaternion.identity;
			Vector3 right = Vector3.Cross(characterUp, chartPlanar.normalized).normalized;
			return Quaternion.AngleAxis(_leanBackHeadPitchDeg, right);
		}




		private void PushLeanBackBodyDeltas()
		{
			if (!LeanBackHoldsBody) return;
			Vector3 up = ResolveCharacterUp();
			Vector3 chartPlanar = Vector3.ProjectOnPlane(ResolveTrunkReferenceForward(), up);
			if (chartPlanar.sqrMagnitude < 1e-6f) return;
			Vector3 right = Vector3.Cross(up, chartPlanar.normalized).normalized;
			for (int i = 0; i < _bodyBones.Length; i++)
			{
				Transform bone = _bodyBones[i].Bone;
				if (!BoneThere(bone)) continue;
				Vector2 share = ResolveLeanBackBoneShareDeg(i);
				if (share == Vector2.zero) continue;
				Quaternion worldDelta = Quaternion.AngleAxis(share.x, up)
					* Quaternion.AngleAxis(share.y, right);
				_composer.PushBone(bone, ConjugateDeltaIntoBone(worldDelta, bone),
					BoneChannelMode.Delta, 1f, EyesSourceId);
			}
		}










		private Vector2 ResolveLeanBackBoneShareDeg(int i)
		{
			if (i >= _bodyBones.Length || !BodyBoneThere(i)) return Vector2.zero;

			ResolveLeanBackRawShareDeg(i, LeanBackBoneOrganAz(i), LeanBackBoneOrganEl(i), out float az, out float el);
			if (az == 0f && el == 0f) return Vector2.zero;
			ClampTrunkShareToRoom(i, ref az, ref el, 1f, _diagLeanBackRawCones);
			return new Vector2(az, el);
		}


		private void ResolveLeanBackRawShareDeg(int i, float organAzDeg, float organElDeg, out float az, out float el)
		{
			var b = _bodyBones[i];
			az = ResolveTrunkAbsorbAxisShare(i, organAzDeg,
				yawAxis: true, _trunkYawChestShare, rawCones: _diagLeanBackRawCones);
			el = ResolveTrunkAbsorbAxisShare(i, organElDeg,
				yawAxis: false, LeanBackPitchChestWeight(organElDeg), _leanBackSoftCapKnee01, _diagLeanBackRawCones);



			if (!b.IsWaistSegment && _leanBackHunchDeg > 0f)
				el += LeanBackHunchShareDeg(i) * LeanBackProgress01(_leanBackDeliveredElDeg);
		}




		private float LeanBackPitchChestWeight(float organElDeg)
		{
			if (organElDeg == 0f) return 0f;
			float sign = Mathf.Sign(organElDeg);
			float chest = 0f, all = 0f;
			for (int k = 0; k < _bodyBones.Length; k++)
			{
				float cap = TrunkAbsorbAxisCap(k, yawAxis: false, sign, _diagLeanBackRawCones);
				all += cap;
				if (!_bodyBones[k].IsWaistSegment) chest += cap;
			}
			return all > 0f ? chest / all : 0f;
		}




		private float LeanBackNetTrunkElDeg => LeanBackBonesNetElDeg();

		private float LeanBackBonesNetElDeg()
		{
			float el = 0f;
			for (int i = 0; i < _bodyBones.Length; i++)
				el += ResolveLeanBackBoneShareDeg(i).y;
			return el;
		}



		private void PushLeanBackHeadDelta()
		{
			if (!HeadThere) return;
			Quaternion worldDelta = LeanBackHeadWorldDelta(ResolveCharacterUp());
			if (IsExactIdentity(worldDelta)) return;
			_composer.PushBone(_headBone, ConjugateDeltaIntoBone(worldDelta, _headBone),
				BoneChannelMode.Delta, 1f, EyesSourceId);
		}



		private void PushLeanBackNeckDelta()
		{
			if (Mathf.Abs(_leanBackNeckPitchDeg) < 0.01f) return;
			Transform neck = ResolveLeanBackTuckNeck();
			if (!BoneThere(neck)) return;
			Vector3 up = ResolveCharacterUp();
			Vector3 chartPlanar = Vector3.ProjectOnPlane(ResolveTrunkReferenceForward(), up);
			if (chartPlanar.sqrMagnitude < 1e-6f) return;
			Vector3 right = Vector3.Cross(up, chartPlanar.normalized).normalized;
			_composer.PushBone(neck, ConjugateDeltaIntoBone(Quaternion.AngleAxis(_leanBackNeckPitchDeg, right), neck),
				BoneChannelMode.Delta, 1f, EyesSourceId);
		}

		private void ResetLeanBackState()
		{
			_leanBackTriggered = false;
			_leanBackRawTriggered = false;
			_leanBackReleaseElapsedSec = 0f;
			_leanBackEngaged = false;
			_leanBackOnsetElapsedSec = 0f;
			_leanBackPenetration01 = 0f;
			_leanBackDistanceM = float.NaN;
			_leanBackConeAngleDeg = float.NaN;
			_leanBackTooCloseToAim = false;
			_leanBackDirectionValid = false;
			_leanBackShoulderLeadDeg = 0f;
			_leanBackWander = 0f;
			_leanBackWanderPhase = 0f;
			_leanBackWanderOffsetA = 0f;
			_leanBackWanderOffsetB = 0f;
			_leanBackHeadChasedLevel01 = 0f;
			_leanBackTrunkChasedLevel01 = 0f;
			_leanBackBoneViews.Snap(0f, 0f);
			_leanBackKeepLevel01 = 0f;
			_leanBackOuterTarget01 = 0f;
			_leanBackOuterLevel01 = 0f;
			_leanBackSettledFaceValid = _leanBackSettledApexValid = false;
			_leanBackFreeDistM = float.NaN;
			_leanBackHeadRamp01 = 0f;
			_leanBackTrunkRamp01 = 0f;
			_leanBackHeadPhase01 = 0f;
			_leanBackTrunkPhase01 = 0f;
			_leanBackHeadRetreating = false;
			_leanBackTrunkRetreating = false;
			_leanBackHeadVelocity = 0f;
			_leanBackTrunkVelocity = 0f;
			_leanBackLevel01 = 0f;
			_leanBackHeldLevel01 = 0f;
			_leanBackCurveLevel01 = 0f;
			_leanBackDeliveredAzDeg = 0f;
			_leanBackDeliveredElDeg = 0f;
			_leanBackHeadPitchDeg = 0f;
			_leanBackNeckPitchDeg = 0f;
			_leanBackSuppression01 = 1f;
			_leanBackSuppressesPitch = false;
			_leanBackSuppressesYaw = false;
			_leanBackPitchStoodDown = false;
			_loomTarget = null;
			_loomHasPrev = false;
			_loomVelocity = Vector3.zero;
			_loomArmed = true;
			_loomingBlinkPending = false;
			_loomTimeToContactSec = float.PositiveInfinity;
			_loomClosingSpeedMps = 0f;
			_loomMissDistanceM = float.NaN;
			_leanBackYawStoodDown = false;
		}





		/// <summary>Whether the character eases back from something too close. Settable at runtime.</summary>
		public bool LeanBackEnabledSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _leanBackEnabled;
			}
			set
			{
				if (SetAsideLeanBackEnabledSetting(value)) return;
				_leanBackEnabled = value;
			}
		}

		/// <summary>
		/// Whether the character blinks when the thing it is looking at comes at its face fast.
		/// Settable at runtime.
		/// </summary>
		/// <remarks>
		/// Independent of <see cref="LeanBackEnabledSetting"/>. Turning it off drops a blink that has
		/// been raised but not yet started.
		/// </remarks>
		public bool LoomingBlinkEnabledSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _loomingBlinkEnabled;
			}
			set
			{
				if (SetAsideLoomingBlinkEnabledSetting(value)) return;
				_loomingBlinkEnabled = value;
				if (!value) _loomingBlinkPending = false;
			}
		}

		/// <summary>
		/// How long before the thing would reach the face the protective blink closes the eyes, in
		/// seconds. Clamped to [0.05, 2]. Settable at runtime.
		/// </summary>
		public float LoomingBlinkWarningSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _loomingBlinkWarningSec;
			}
			set
			{
				if (SetAsideLoomingBlinkWarningSetting(value)) return;
				_loomingBlinkWarningSec = Mathf.Clamp(value, 0.05f, 2f);
			}
		}

		/// <summary>
		/// The slowest approach, in metres per second, that draws the protective blink. Clamped to
		/// [0.05, 10]. Settable at runtime.
		/// </summary>
		public float LoomingBlinkMinSpeedSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _loomingBlinkMinSpeedMps;
			}
			set
			{
				if (SetAsideLoomingBlinkMinSpeedSetting(value)) return;
				_loomingBlinkMinSpeedMps = Mathf.Clamp(value, 0.05f, 10f);
			}
		}

		/// <summary>
		/// The distance the character keeps between its face and a thing in front of it, in metres before height
		/// scaling. Clamped to [0.05, 1]. Settable at runtime.
		/// </summary>
		/// <remarks>
		/// The character leans just far enough to restore this distance, so a slow approach draws a slow lean and a
		/// thing at the face the full one.
		/// </remarks>
		public float LeanBackKeptDistanceSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _leanBackKeptDistanceM;
			}
			set
			{
				if (SetAsideLeanBackKeptDistanceSetting(value)) return;
				_leanBackKeptDistanceM = Mathf.Clamp(value, 0.05f, 1f);
			}
		}

		/// <summary>
		/// The wider distance answered with a slow sway instead of the reflex, in metres before height scaling.
		/// Zero turns the sway off. Clamped to [0, 2]. Settable at runtime.
		/// </summary>
		public float LeanBackOuterBandSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _leanBackOuterBandM;
			}
			set
			{
				if (SetAsideLeanBackOuterBandSetting(value)) return;
				_leanBackOuterBandM = Mathf.Clamp(value, 0f, 2f);
			}
		}

		/// <summary>
		/// How far the chest rounds forward at the full lean-back, in degrees. Clamped to [0, 30]. Settable at runtime.
		/// </summary>
		/// <remarks>
		/// It arrives with the lean and leaves with it. Zero keeps the back straight.
		/// </remarks>
		public float LeanBackHunchSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _leanBackHunchDeg;
			}
			set
			{
				if (SetAsideLeanBackHunchSetting(value)) return;
				_leanBackHunchDeg = Mathf.Clamp(value, 0f, 30f);
			}
		}

		/// <summary>The lean-back's release band in metres, added to the kept distance. Settable at runtime.</summary>
		public float LeanBackReleaseMarginSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _leanBackReleaseMarginM;
			}
			set
			{
				if (SetAsideLeanBackReleaseMarginSetting(value)) return;
				_leanBackReleaseMarginM = Mathf.Max(0f, value);
			}
		}

		/// <summary>The lean-back's trigger cone half-angle in degrees. Settable at runtime.</summary>
		public float LeanBackConeSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _leanBackConeDeg;
			}
			set
			{
				if (SetAsideLeanBackConeSetting(value)) return;
				_leanBackConeDeg = Mathf.Clamp(value, 1f, 180f);
			}
		}

		/// <summary>The lean-back's full-effect magnitude in degrees. Settable at runtime.</summary>
		public float LeanBackMagnitudeSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _leanBackMagnitudeDeg;
			}
			set
			{
				if (SetAsideLeanBackMagnitudeSetting(value)) return;
				_leanBackMagnitudeDeg = Mathf.Max(0f, value);
			}
		}

		/// <summary>
		/// The head's share of the backward movement, 0 all body to 1 all head, clamped to [0, 1].
		/// Settable at runtime.
		/// </summary>
		/// <remarks>
		/// The body leans by what is left, so raising this lowers the body's lean by the same share.
		/// How the head carries its share is the Retraction Shape setting.
		/// </remarks>
		public float LeanBackHeadRetractionSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _leanBackHeadRetraction01;
			}
			set
			{
				if (SetAsideLeanBackHeadRetractionSetting(value)) return;
				_leanBackHeadRetraction01 = Mathf.Clamp01(value);
			}
		}





		internal LeanBackRetractionShape LeanBackRetractionShapeSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _leanBackRetractionShape;
			}
			set
			{
				if (SetAsideLeanBackRetractionShapeSetting(value)) return;
				_leanBackRetractionShape = value;
			}
		}

		/// <summary>The head's dip while backing off, in degrees. Settable at runtime.</summary>
		public float LeanBackHeadLowerSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _leanBackHeadLowerDeg;
			}
			set
			{
				if (SetAsideLeanBackHeadLowerSetting(value)) return;
				_leanBackHeadLowerDeg = Mathf.Max(0f, value);
			}
		}

		/// <summary>The reaction latency before the lean starts, in seconds. Settable at runtime.</summary>
		public float LeanBackOnsetSecSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _leanBackOnsetSec;
			}
			set
			{
				if (SetAsideLeanBackOnsetSecSetting(value)) return;
				_leanBackOnsetSec = Mathf.Max(0f, value);
			}
		}

		/// <summary>The release latency in seconds, how long the trigger must stay false before the lean lets go. Settable at runtime.</summary>
		public float LeanBackReleaseSecSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _leanBackReleaseSec;
			}
			set
			{
				if (SetAsideLeanBackReleaseSecSetting(value)) return;
				_leanBackReleaseSec = Mathf.Max(0f, value);
			}
		}

		/// <summary>How far past its mark the retreat overshoots, percent of the lean, 0 critical. Settable at runtime.</summary>
		public float LeanBackRetreatOvershootSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _leanBackRetreatOvershootPct;
			}
			set
			{
				if (SetAsideLeanBackRetreatOvershootSetting(value)) return;
				_leanBackRetreatOvershootPct = Mathf.Clamp(value, 0f, 50f);
			}
		}

		/// <summary>How far past upright the return overshoots, percent of the lean, 0 critical. Settable at runtime.</summary>
		public float LeanBackReturnOvershootSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _leanBackReturnOvershootPct;
			}
			set
			{
				if (SetAsideLeanBackReturnOvershootSetting(value)) return;
				_leanBackReturnOvershootPct = Mathf.Clamp(value, 0f, 50f);
			}
		}


		internal float LeanBackSoftLimitKneeSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _leanBackSoftLimitKnee01;
			}
			set
			{
				if (SetAsideLeanBackSoftLimitKneeSetting(value)) return;
				_leanBackSoftLimitKnee01 = Mathf.Clamp(value, 0.25f, 1f);
			}
		}


		internal float LeanBackConeReleaseMarginSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _leanBackConeReleaseMarginDeg;
			}
			set
			{
				if (SetAsideLeanBackConeReleaseMarginSetting(value)) return;
				_leanBackConeReleaseMarginDeg = Mathf.Clamp(value, 0f, 45f);
			}
		}


		internal float LeanBackStandDownSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _leanBackStandDownDeg;
			}
			set
			{
				if (SetAsideLeanBackStandDownSetting(value)) return;
				_leanBackStandDownDeg = Mathf.Clamp(value, 0.1f, 10f);
			}
		}

		/// <summary>The least twist one shoulder leads a retreat by, degrees. Settable at runtime.</summary>
		public float LeanBackShoulderLeadMinSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _leanBackShoulderLeadMinDeg;
			}
			set
			{
				if (SetAsideLeanBackShoulderLeadMinSetting(value)) return;
				_leanBackShoulderLeadMinDeg = Mathf.Clamp(value, 0f, 45f);
			}
		}

		/// <summary>The most twist one shoulder leads a retreat by, degrees. Settable at runtime.</summary>
		public float LeanBackShoulderLeadMaxSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _leanBackShoulderLeadMaxDeg;
			}
			set
			{
				if (SetAsideLeanBackShoulderLeadMaxSetting(value)) return;
				_leanBackShoulderLeadMaxDeg = Mathf.Clamp(value, 0f, 45f);
			}
		}

		/// <summary>How often the shoulder nearer the thing leads, 0.5 a coin toss, 1 always. Settable at runtime.</summary>
		public float LeanBackNearShoulderBiasSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _leanBackNearShoulderBias01;
			}
			set
			{
				if (SetAsideLeanBackNearShoulderBiasSetting(value)) return;
				_leanBackNearShoulderBias01 = Mathf.Clamp(value, 0.5f, 1f);
			}
		}


		internal float LeanBackWanderSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _leanBackWanderPct;
			}
			set
			{
				if (SetAsideLeanBackWanderSetting(value)) return;
				_leanBackWanderPct = Mathf.Clamp(value, 0f, 30f);
			}
		}


		internal float LeanBackWanderHzSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _leanBackWanderHz;
			}
			set
			{
				if (SetAsideLeanBackWanderHzSetting(value)) return;
				_leanBackWanderHz = Mathf.Clamp(value, 0.05f, 1f);
			}
		}


		internal float LeanBackDirectionRefreshSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _leanBackDirectionRefreshDeg;
			}
			set
			{
				if (SetAsideLeanBackDirectionRefreshSetting(value)) return;
				_leanBackDirectionRefreshDeg = Mathf.Clamp(value, 1f, 90f);
			}
		}


		internal LeanBackMotion LeanBackMotionSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _leanBackMotion;
			}
			set
			{
				if (SetAsideLeanBackMotionSetting(value)) return;
				_leanBackMotion = value;
			}
		}

		/// <summary>The retreat's ramp time in seconds. Settable at runtime.</summary>
		public float LeanBackRetreatSecSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _leanBackRetreatSec;
			}
			set
			{
				if (SetAsideLeanBackRetreatSecSetting(value)) return;
				_leanBackRetreatSec = Mathf.Max(0.05f, value);
			}
		}

		/// <summary>The return's ramp time in seconds. Settable at runtime.</summary>
		public float LeanBackReturnSecSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _leanBackReturnSec;
			}
			set
			{
				if (SetAsideLeanBackReturnSecSetting(value)) return;
				_leanBackReturnSec = Mathf.Max(0.05f, value);
			}
		}


		internal bool ProximityWinsTheAxisSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _proximityWinsTheAxis;
			}
			set
			{
				if (SetAsideProximityWinsTheAxisSetting(value)) return;
				_proximityWinsTheAxis = value;
			}
		}


		internal ProximityAxes ProximityAxesSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _proximityAxes;
			}
			set
			{
				if (SetAsideProximityAxesSetting(value)) return;
				_proximityAxes = value;
			}
		}


		internal bool ProximityOwnsWholeAxisSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _proximityOwnsWholeAxis;
			}
			set
			{
				if (SetAsideProximityOwnsWholeAxisSetting(value)) return;
				_proximityOwnsWholeAxis = value;
			}
		}






		internal bool DiagLeanBackTriggered => _leanBackTriggered;


		internal bool DiagLeanBackEngaged => _leanBackEngaged;


		internal float DiagLeanBackLevel01 => _leanBackLevel01;


		internal float DiagLeanBackTrunkRamp01 => _leanBackTrunkRamp01;


		internal float DiagLeanBackHeadRamp01 => _leanBackHeadRamp01;


		internal Vector2 DiagLeanBackDeliveredDeg
			=> new Vector2(_leanBackDeliveredAzDeg, _leanBackDeliveredElDeg);


		internal float DiagLeanBackHeadPitchDeg => _leanBackHeadPitchDeg;


		internal float DiagLeanBackNeckPitchDeg => _leanBackNeckPitchDeg;


		internal float DiagLeanBackHeadWorldPitchDeg => LeanBackHeadWorldPitchDeg;


		internal float DiagLoomTimeToContactSec => _loomTimeToContactSec;


		internal float DiagLoomClosingSpeedMps => _loomClosingSpeedMps;


		internal float DiagLoomMissDistanceM => _loomMissDistanceM;


		internal int DiagLoomingBlinkRaisedCount => _loomingBlinkRaisedCount;


		internal bool DiagLoomArmed => _loomArmed;


		internal float DiagLeanBackSuppression01 => _leanBackSuppression01;


		internal Vector2Int DiagLeanBackSuppressedAxes
			=> new Vector2Int(_leanBackSuppressesPitch ? 1 : 0, _leanBackSuppressesYaw ? 1 : 0);


		internal Vector2Int DiagLeanBackStoodDown
			=> new Vector2Int(_leanBackPitchStoodDown ? 1 : 0, _leanBackYawStoodDown ? 1 : 0);


		internal float DiagLeanBackPenetration01 => _leanBackPenetration01;


		internal float DiagLeanBackDistanceM => _leanBackDistanceM;


		internal float DiagLeanBackConeAngleDeg => _leanBackConeAngleDeg;


		internal bool DiagLeanBackTooCloseToAim => _leanBackTooCloseToAim;


		internal float DiagLeanBackDirectionAzDeg
			=> _leanBackDirectionValid ? _leanBackDirectionAzDeg : float.NaN;


		internal float DiagLeanBackWander => _leanBackWander;


		internal int DiagBodyBoneCount => _bodyBones.Length;


		internal float DiagLeanBackShoulderLeadDeg
			=> _leanBackDirectionValid ? _leanBackShoulderLeadDeg : 0f;


		internal Vector2 DiagLeanBackBoneLeanDeg(int i)
			=> LeanBackHoldsBody ? ResolveLeanBackBoneShareDeg(i) : Vector2.zero;


		internal float DiagLeanBackScaledRangeM => _leanBackKeptDistanceM * ResolveLeanBackHeightScale();


		internal Vector2 DiagTrunkAbsorbDeliveredAfterSeamDeg
		{
			get
			{
				ResolveTrunkAbsorbDeliveredDeg(out float az, out float el);
				return new Vector2(az, el);
			}
		}


		internal Vector2 DiagTrunkComposedOrganDeg
		{
			get
			{
				ResolveOtherTrunkWritersDeg(out float az, out float el);
				return new Vector2(az + _leanBackDeliveredAzDeg, el + _leanBackDeliveredElDeg);
			}
		}
	}
}
