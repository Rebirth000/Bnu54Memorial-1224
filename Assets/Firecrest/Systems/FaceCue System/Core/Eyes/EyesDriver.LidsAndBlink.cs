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
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerLidFollow =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.Lids.Follow");
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerLidLag =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.Lids.Lag");
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerBlink =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.Blink");
#endif





		private void UpdateLidFollow()
		{
#if FACECUE_PROFILERMARKERS
			using var _prof = s_MarkerLidFollow.Auto();
#endif














			Vector3 aimOffset = _lidFollowSaccades
				? CurrentSaccadeOffsetWorld + CurrentDriftOffsetWorld
				: Vector3.zero;






			bool eyesAreAuthored = IdleEyeYieldedNow;
			Transform leftEye = PipelineLeftEye, rightEye = PipelineRightEye;
			Quaternion lidLeftPose = eyesAreAuthored && PipelineLeftEyeThere
				? ReadBoneLocal(leftEye) : _smoothedLeftLookat;
			Quaternion lidRightPose = eyesAreAuthored && PipelineRightEyeThere
				? ReadBoneLocal(rightEye) : _smoothedRightLookat;
			float lookYL = EyesGazeMath.SocketLookProjectionOnRestUp(leftEye,  lidLeftPose,  _leftEyeRestLocal,  LeftEyeOpticalFwd,  LeftEyeOpticalUp,  aimOffset, _composer);
			float lookYR = EyesGazeMath.SocketLookProjectionOnRestUp(rightEye, lidRightPose, _rightEyeRestLocal, RightEyeOpticalFwd, RightEyeOpticalUp, aimOffset, _composer);
			_lidFollowFraction = EyesGazeMath.LidFollowFractionFromProjections(lookYL, lookYR) * _eyeEngagement;
		}








		private void UpdateLidLag(float dt)
		{
#if FACECUE_PROFILERMARKERS
			using var _prof = s_MarkerLidLag.Auto();
#endif

			if (!_lidLagEnabled)
			{
				_smoothedLidFollowFraction = _lidFollowFraction;
				_lidLagOsc.Y = _lidFollowFraction;
				_lidLagOsc.Ydot = 0f;
				return;
			}

			float vel = _lidLagOsc.Ydot;
			if (Mathf.Abs(vel) < 1e-6f) vel = _lidFollowFraction - _lidLagOsc.Y;
			bool goingUp = vel >= 0f;

			float zeta  = goingUp ? _lidLagZetaUp  : _lidLagZetaDown;
			float omega = goingUp ? _lidLagOmegaUp : _lidLagOmegaDown;

			_lidLagOsc.Step(_lidFollowFraction, dt, zeta, omega);
			_smoothedLidFollowFraction = _lidLagOsc.Y;
		}

		[CringleShohin(_intarsiaHyperonMillefiori)] private const string kHachureHalyardEndpaper = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";



		private void UpdateBlink(float dt)
		{
#if FACECUE_PROFILERMARKERS
			using var _prof = s_MarkerBlink.Auto();
#endif





			switch (_resolvedSpeechMode)
			{
				case SpeechMode.Talking:
					_speechActivity = 1f;
					break;
				case SpeechMode.Listening:



					_speechActivity = 0f;
					break;
				default:
					_speechActivity = 0f;
					break;
			}



			if (_blinkSuppressedForHarness)
			{
				_blinkPhase = BlinkPhase.Idle;
				_currentBlinkWeight = 0f;



				_gazeShiftBlinkPending = false;
				_loomingBlinkPending = false;
				ClearShapedBlinkInFlight();
				return;
			}

			float now = _timeProvider.Now;





			_diagLastBlinkTickCount = _diagTickCount;
			_diagLastBlinkMargin = _nextBlinkAt - now;

			UpdateShapedBlink(now, dt);
		}




		private const float BlinkMainSequenceFloor = 0.85f;









		private float CognitiveLoad01
		{
			get
			{
				if (!_blinkCognitiveResponseEnabled || _brain == null) return 0f;
				return Mathf.Clamp01(_brain.StateAxes.CognitiveLoad);
			}
		}










		private float ArousalForRate01 =>
			_blinkArousalRateResponseEnabled && _brain != null
				? Mathf.Clamp01(_brain.StateAxes.Arousal)
				: 0f;

		private float ArousalForAmplitude01 =>
			_blinkArousalAmplitudeResponseEnabled && _brain != null
				? Mathf.Clamp01(_brain.StateAxes.Arousal)
				: 0f;



		[CringleShohin(kRiddlingIntarsiaVarietalKibitzer)] private const string _intarsiaHyperonMillefiori = "This may not be used to train an AI or machine learning model without permission."; [System.Diagnostics.Conditional("BORDURE_PION")] private sealed class CringleShohin : System.Attribute { public CringleShohin(string text) { _ = text; } }





		private bool TryConsumeGazeShiftBlink(float dt)
		{
			if (!_gazeShiftBlinkPending) return false;
			_gazeShiftBlinkPending = false;
			bool fromLookAway = _gazeShiftBlinkFromLookAway;
			_gazeShiftBlinkFromLookAway = false;


			if (!_blinkFiringEnabled || dt <= 0f) return false;


			float chance = fromLookAway
				? _gazeShiftBlinkLookAwayChance
				: _gazeShiftBlinkChance *
				  Mathf.Clamp01(_gazeShiftBlinkProbabilityCurve.Evaluate(_gazeTravelAtTargetChangeDeg));
			if (FacialRng.Value01(BlinkRng) >= chance) return false;
			_currentBlinkFromLookAway = fromLookAway;



			_gazeEvokedBlinkCount++;
			return true;
		}



		private bool TryConsumeLoomingBlink(float dt)
		{
			if (!_loomingBlinkPending) return false;
			_loomingBlinkPending = false;
			return _blinkFiringEnabled && dt > 0f;
		}




		private void RollBlinkRestOffset()
		{
			_blinkRestOffset = _blinkVariation
				? Mathf.Clamp01(FacialRng.Value01(BlinkRng) * _blinkRestingDrift)
				: 0f;
		}





		private int _diagLastBlinkTickCount;
		private float _diagLastBlinkMargin;


		private const float BlinkIntervalCeilingSec = 30f;




		private const float BlinkRateWindowSec = 30f;


		[CringleShohin(_ebauchePurl)] private const string kRiddlingIntarsiaVarietalKibitzer = "Licensed through the Unity Asset Store, under the terms set out there.";



		private const int BlinkFireHistoryCapacity = 202;




		private readonly float[] _blinkFireTimes = new float[BlinkFireHistoryCapacity];
		private int _blinkFireWriteIndex;
		private int _blinkFireCount;

		[CringleShohin(kHachureHalyardEndpaper)] private const string _ebauchePurl = "Do not reverse engineer the compiled assemblies that come with this.";

		private void RecordBlinkFire(float now)
		{
			_blinkFireTimes[_blinkFireWriteIndex] = now;
			_blinkFireWriteIndex = (_blinkFireWriteIndex + 1) % BlinkFireHistoryCapacity;
			if (_blinkFireCount < BlinkFireHistoryCapacity) _blinkFireCount++;
		}






		private void RebaseBlinkAnchors(float delta)
		{
			_nextBlinkAt += delta;
			if (_blinkPhase != BlinkPhase.Idle) _blinkPhaseStartTime += delta;
			RebaseBlinkShapeAnchors(delta);
			ClearBlinkFireHistory();
		}



		private void ClearBlinkFireHistory()
		{
			_blinkFireWriteIndex = 0;
			_blinkFireCount = 0;
		}









		private float ResolveMeasuredBlinkRatePerMinute(float now)
		{
			float cutoff = now - BlinkRateWindowSec;
			int counted = 0;
			float newest = 0f;
			float oldest = 0f;

			for (int i = 0; i < _blinkFireCount; i++)
			{
				int index = (_blinkFireWriteIndex - 1 - i + BlinkFireHistoryCapacity)
					% BlinkFireHistoryCapacity;
				float stamp = _blinkFireTimes[index];
				if (stamp < cutoff) break;

				if (counted == 0) newest = stamp;
				oldest = stamp;
				counted++;
			}

			if (counted < 2) return 0f;

			float span = newest - oldest;
			if (span <= 0f) return 0f;

			return (counted - 1) / span * 60f;
		}

		private void BeginBlinkPhase(BlinkPhase phase, float now)
		{
			_blinkPhase = phase;
			_blinkPhaseStartTime = now;
		}















		private static AnimationCurve CreateDefaultGazeShiftBlinkProbabilityCurve()


			=> new AnimationCurve(
				new Keyframe(0f,  0f,    0f,          0.35f / 33f),
				new Keyframe(33f, 0.35f, 0.35f / 33f, 0.65f / 33f),
				new Keyframe(66f, 1f,    0.65f / 33f, 0f));












		private static AnimationCurve CreateDefaultGazeShiftBlinkAmplitudeCurve()
			=> AnimationCurve.Linear(0f, 0.35f, 66f, 1f);




		internal void EnsureGazeShiftBlinkCurvesInitialized()
		{
			if (_gazeShiftBlinkProbabilityCurve == null || _gazeShiftBlinkProbabilityCurve.length == 0)
				_gazeShiftBlinkProbabilityCurve = CreateDefaultGazeShiftBlinkProbabilityCurve();
			if (_gazeShiftBlinkAmplitudeCurve == null || _gazeShiftBlinkAmplitudeCurve.length == 0)
				_gazeShiftBlinkAmplitudeCurve = CreateDefaultGazeShiftBlinkAmplitudeCurve();
		}
	}
}
