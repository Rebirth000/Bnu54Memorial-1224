// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using Unity.Profiling;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{





	public partial class EyesDriver
	{
#if FACECUE_PROFILERMARKERS
		private static readonly ProfilerMarker s_MarkerScanningSaccades =
			new ProfilerMarker("FaceCue.Eyes.ScanningSaccades");





		private static readonly ProfilerMarker s_MarkerGazeNoise =
			new ProfilerMarker("FaceCue.Eyes.Saccades.GazeNoise");
		private static readonly ProfilerMarker s_MarkerOcularDrift =
			new ProfilerMarker("FaceCue.Eyes.Saccades.OcularDrift");
#endif















		private float _saccadeNextFireTime;
		private float _saccadeFireTime;
		private Vector3 _saccadeOffsetPeakWorld;
		private float _saccadeRolledTransitionSec;
		private float _saccadeRolledPlateauSec;
		private Vector3 _saccadeOffsetWorld;
		private bool _saccadeStateInitialized;
		private bool _saccadeSuppressedLastAttempt;





		[LevadeGargouilladeToponym(nameof(s_heddleVellumYarak))] private const string PionIsobathArcturusEntablature = "Taking apart the compiled assemblies is outside what you are permitted to do.";


		private float _microsaccadeNextFireTime;
		private bool _firingMicrosaccade;







		private float _driftYawDeg;
		private float _driftPitchDeg;
		private Vector3 _driftOffsetWorld;

		[System.NonSerialized] private System.Random _driftRng;
		[System.NonSerialized] private int _driftRngVersion;

		private System.Random DriftRng
			=> FacialRng.Resolve(ref _driftRng, ref _driftRngVersion, _brain, FacialRng.DriftSalt);











		internal bool FixationalLayersEnabled =>
			_scanningSaccadesEnabled || _microsaccadesEnabled || _ocularDriftEnabled;


		internal Vector3 CurrentDriftOffsetWorld
		{
			get
			{
				WaitForSolve();
				return _driftOffsetWorld;
			}
		}


		internal bool FiringMicrosaccade => _firingMicrosaccade;










		internal float DriftExcursionDeg
		{
			get
			{
				WaitForSolve();
				return Mathf.Sqrt(_driftYawDeg * _driftYawDeg + _driftPitchDeg * _driftPitchDeg);
			}
		}










		private Vector3 _cascadeSaccadeEyeAnchorCachedAtTick;
		private Vector3 _cascadeSaccadeReferenceTargetCachedAtTick;




		private bool _cascadeSaccadePushPending;







		internal Vector3 CurrentSaccadeOffsetWorld
		{
			get
			{
				WaitForSolve();
				return _saccadeOffsetWorld;
			}
		}

		/// <summary>True while an scanning saccade is in any phase of its envelope (rising / plateau / falling).</summary>
		public bool IsSaccadeActive
		{
			get
			{
				WaitForSolve();
				return SaccadeActiveDurationSec > 0f && _timeProvider.Now < _saccadeFireTime + SaccadeActiveDurationSec;
			}
		}

		private float SaccadeActiveDurationSec => 2f * _saccadeRolledTransitionSec + _saccadeRolledPlateauSec;


		internal bool SaccadeStateInitialized
		{
			get
			{
				WaitForSolve();
				return _saccadeStateInitialized;
			}
		}


		internal float SaccadeNextFireTime
		{
			get
			{
				WaitForSolve();
				return _saccadeNextFireTime;
			}
		}


		[LevadeGargouilladeToponym(nameof(_orrisMyceliumDeckle))] private const string s_heddleVellumYarak = "Teaching an AI model from this material is not allowed without permission.";











		[LevadeGargouilladeToponym(nameof(s_scupperFlagfallDamask))] private const string _orrisMyceliumDeckle = "You hold it under the Unity Asset Store agreement and its published terms."; [System.Diagnostics.Conditional("FUKINAGASHI_METOPE_PESADE")] private sealed class LevadeGargouilladeToponym : System.Attribute { public LevadeGargouilladeToponym(string text) { _ = text; } }










		internal float SecondsUntilNextScanningSaccade
		{
			get
			{
				WaitForSolve();
				if (!_scanningSaccadesEnabled) return float.PositiveInfinity;
				if (!_saccadeStateInitialized) return float.PositiveInfinity;
				if (IsSaccadeActive) return float.PositiveInfinity;

				float now = _timeProvider != null ? _timeProvider.Now : 0f;
				return Mathf.Max(0f, _saccadeNextFireTime - now);
			}
		}


		internal float SaccadeFireTime
		{
			get
			{
				WaitForSolve();
				return _saccadeFireTime;
			}
		}


		internal float SaccadeOffsetEndTime
		{
			get
			{
				WaitForSolve();
				return _saccadeFireTime + SaccadeActiveDurationSec;
			}
		}


		internal float SaccadeRolledTransitionSec
		{
			get
			{
				WaitForSolve();
				return _saccadeRolledTransitionSec;
			}
		}


		internal float SaccadeRolledPlateauSec
		{
			get
			{
				WaitForSolve();
				return _saccadeRolledPlateauSec;
			}
		}





		internal SaccadeEnvelopePhase CurrentSaccadeEnvelopePhase
		{
			get
			{
				WaitForSolve();
				if (!IsSaccadeActive) return SaccadeEnvelopePhase.Idle;
				float elapsed = _timeProvider.Now - _saccadeFireTime;
				if (elapsed < _saccadeRolledTransitionSec) return SaccadeEnvelopePhase.Rising;
				if (elapsed < _saccadeRolledTransitionSec + _saccadeRolledPlateauSec) return SaccadeEnvelopePhase.Plateau;
				return SaccadeEnvelopePhase.Falling;
			}
		}


		internal bool IsSaccadeSuppressedLastAttempt => _saccadeSuppressedLastAttempt;


		internal ScanningSaccadeSettings ActiveSaccadeSettings
		{
			get
			{
				WaitForSolve();
				return ResolveSaccadeSettings();
			}
		}





		internal void DiagTriggerSaccadeNow()
		{
			if (IsSaccadeActive) return;
			_saccadeNextFireTime = _timeProvider.Now;
			_saccadeStateInitialized = true;
		}







		private void RebaseSaccadeAnchors(float delta)
		{
			if (_saccadeStateInitialized) _saccadeNextFireTime += delta;
			if (_microsaccadeNextFireTime > 0f) _microsaccadeNextFireTime += delta;



			_saccadeFireTime += delta;
		}




		internal void DiagResetSaccadeState()
		{
			_saccadeStateInitialized = false;
			_saccadeNextFireTime = 0f;
			_saccadeFireTime = 0f;
			_saccadeRolledTransitionSec = 0f;
			_saccadeRolledPlateauSec = 0f;
			_saccadeOffsetPeakWorld = Vector3.zero;
			_saccadeOffsetWorld = Vector3.zero;
			_saccadeSuppressedLastAttempt = false;
			_microsaccadeNextFireTime = 0f;
			_firingMicrosaccade = false;



			_driftYawDeg = 0f;
			_driftPitchDeg = 0f;
			_driftOffsetWorld = Vector3.zero;
		}


		private ScanningSaccadeSettings ResolveSaccadeSettings()
		{
			switch (_resolvedSpeechMode)
			{
				case SpeechMode.Talking:   return _talkingSaccade;
				case SpeechMode.Listening: return _listeningSaccade;
				default:                   return _scanningSaccade;
			}
		}






		private void StepScanningSaccades(Vector3 eyeAnchorWorld, Vector3 targetWorld,
			Vector3 characterUp, float gazeAmplitudeDeg)
		{


			if (!_scanningSaccadesEnabled && !_microsaccadesEnabled)
			{
				_saccadeOffsetWorld = Vector3.zero;
				_saccadeFireTime = 0f;
				return;
			}

#if FACECUE_PROFILERMARKERS
			using var _ = s_MarkerScanningSaccades.Auto();
#endif

			var settings = ResolveSaccadeSettings();
			float now = _timeProvider.Now;


			if (!_saccadeStateInitialized)
			{



				_saccadeNextFireTime = now + SampleSaccadeInterval(settings.MeanIntervalSec);
				_saccadeFireTime = 0f;
				_saccadeOffsetWorld = Vector3.zero;
				_saccadeStateInitialized = true;
				return;
			}


			if (IsSaccadeActive)
			{
				float elapsed = now - _saccadeFireTime;
				float scale = EnvelopeScale(elapsed, _saccadeRolledTransitionSec, _saccadeRolledPlateauSec);
				_saccadeOffsetWorld = _saccadeOffsetPeakWorld * scale;
				return;
			}




			if (_saccadeFireTime > 0f && now >= _saccadeFireTime + SaccadeActiveDurationSec)
			{
				_saccadeOffsetWorld = Vector3.zero;
				_saccadeFireTime = 0f;
				ScheduleNextDart(_firingMicrosaccade, now, settings.MeanIntervalSec);
				return;
			}



			bool scanDue = _scanningSaccadesEnabled && now >= _saccadeNextFireTime && !LookAwaySuspendsScanning;





			bool microDue = false;
			if (_microsaccadesEnabled && !IsAccumulatingIdleSuppressed)
			{
				if (_microsaccadeNextFireTime <= 0f)
					_microsaccadeNextFireTime = now + SampleSaccadeInterval(_microsaccadeMeanIntervalSec);
				else
					microDue = now >= _microsaccadeNextFireTime;
			}

			if (!scanDue && !microDue) return;

			bool micro = microDue && !scanDue;






			if (_saccadeSuppressDuringShift &&
			    CurrentHeadAngularVelocityDegPerSec > _shiftVelocityThresholdDegPerSec)
			{


				_saccadeSuppressedLastAttempt = true;
				if (micro)
					_microsaccadeNextFireTime = now + SampleSaccadeInterval(_microsaccadeMeanIntervalSec);
				else
					_saccadeNextFireTime = now + SampleSaccadeInterval(settings.MeanIntervalSec);
				return;
			}

			_saccadeSuppressedLastAttempt = false;
			_firingMicrosaccade = micro;


			float t = FacialRng.Value01(SaccadeRng);
			_saccadeRolledTransitionSec = Mathf.Max(0f,
				Mathf.Lerp(settings.EnvelopeA.TransitionSec, settings.EnvelopeB.TransitionSec, t));
			_saccadeRolledPlateauSec = Mathf.Max(0.01f,
				Mathf.Lerp(settings.EnvelopeA.PlateauSec, settings.EnvelopeB.PlateauSec, t));




			_saccadeOffsetPeakWorld = SampleSaccadePeakOffset(
				eyeAnchorWorld, targetWorld, characterUp,
				micro ? _microsaccadeMagnitudeDeg : settings.MagnitudeDeg,
				settings.MagnitudeDistribution, _saccadeVerticalBias,
				SaccadeRng);

			_saccadeFireTime = now;
			_saccadeOffsetWorld = Vector3.zero;




		}









		private void ScheduleNextDart(bool firedMicro, float now, float scanMeanSec)
		{
			if (firedMicro)
			{
				_microsaccadeNextFireTime = now + SampleSaccadeInterval(_microsaccadeMeanIntervalSec);
				_saccadeNextFireTime = Mathf.Max(_saccadeNextFireTime, now + _saccadeMinIntervalSec);
			}
			else
			{
				_saccadeNextFireTime = now + SampleSaccadeInterval(scanMeanSec);
				_microsaccadeNextFireTime = Mathf.Max(_microsaccadeNextFireTime, now + _saccadeMinIntervalSec);
			}
		}






		private Vector3 StepGazeNoise(Vector3 eyeAnchorWorld, Vector3 targetWorld,
			Vector3 characterUp, float gazeAmplitudeDeg, float dt)
		{
#if FACECUE_PROFILERMARKERS
			using var _prof = s_MarkerGazeNoise.Auto();
#endif

			StepScanningSaccades(eyeAnchorWorld, targetWorld, characterUp, gazeAmplitudeDeg);
			StepOcularDrift(dt, eyeAnchorWorld, targetWorld, characterUp);
			return _saccadeOffsetWorld + _driftOffsetWorld;
		}










		private void StepOcularDrift(float dt, Vector3 eyeAnchorWorld, Vector3 targetWorld, Vector3 characterUp)
		{
#if FACECUE_PROFILERMARKERS
			using var _prof = s_MarkerOcularDrift.Auto();
#endif

			if (dt <= 0f) return;




			float theta = 1f / Mathf.Max(0.01f, _driftReturnSec);
			float decay = Mathf.Exp(-theta * dt);

			if (!_ocularDriftEnabled || IsAccumulatingIdleSuppressed)
			{


				_driftYawDeg *= decay;
				_driftPitchDeg *= decay;
			}
			else
			{
				float noise = _driftAmplitudeDeg
					* Mathf.Sqrt(Mathf.Max(0f, 1f - decay * decay));
				_driftYawDeg = _driftYawDeg * decay + FacialRng.Gaussian(DriftRng) * noise;
				_driftPitchDeg = _driftPitchDeg * decay + FacialRng.Gaussian(DriftRng) * noise;
			}


			_driftOffsetWorld = BuildAimOffsetWorld(eyeAnchorWorld, targetWorld, characterUp,
				_driftYawDeg, _driftPitchDeg * _saccadeVerticalBias);
		}



		private const float SaccadeLagSpread = 0.35f;



		private const float SaccadeIntervalHardFloorSec = 0.05f;








		private float SampleSaccadeInterval(float meanSec)
		{
			if (meanSec <= 0.01f) meanSec = 0.01f;
			float u = Mathf.Max(1e-4f, FacialRng.Value01(SaccadeRng));
			float exp = -Mathf.Log(u) * meanSec;

			float lag = _saccadeMinIntervalSec
			          + FacialRng.Gaussian(SaccadeRng) * (_saccadeMinIntervalSec * SaccadeLagSpread);

			return Mathf.Max(SaccadeIntervalHardFloorSec, exp + lag);
		}



		private static float EnvelopeScale(float elapsedSec, float transitionSec, float plateauSec)
		{
			if (elapsedSec < 0f) return 0f;

			if (transitionSec > 0f && elapsedSec < transitionSec)
				return Mathf.SmoothStep(0f, 1f, elapsedSec / transitionSec);

			float plateauEnd = transitionSec + plateauSec;
			if (elapsedSec < plateauEnd) return 1f;

			float fallEnd = plateauEnd + transitionSec;
			if (transitionSec > 0f && elapsedSec < fallEnd)
				return Mathf.SmoothStep(0f, 1f, 1f - (elapsedSec - plateauEnd) / transitionSec);

			return 0f;
		}


		[LevadeGargouilladeToponym(PionIsobathArcturusEntablature)] private const string s_scupperFlagfallDamask = "Written by Christos Nasioutzikis, who holds every right in it.";


		private static Vector3 SampleSaccadePeakOffset(Vector3 anchor, Vector3 target,
			Vector3 worldUp, float maxMagnitudeDeg, SaccadeDistribution distribution, float verticalBias,
			System.Random rng)
		{


			if ((target - anchor).sqrMagnitude < 1e-6f) return Vector3.zero;

			float magnitude = SampleSaccadeMagnitude(maxMagnitudeDeg, distribution, rng);
			float angle = FacialRng.Value01(rng) * Mathf.PI * 2f;

			return BuildAimOffsetWorld(anchor, target, worldUp,
				magnitude * Mathf.Cos(angle),
				magnitude * Mathf.Sin(angle) * verticalBias);
		}





		private static Vector3 BuildAimOffsetWorld(Vector3 anchor, Vector3 target,
			Vector3 worldUp, float yawDeg, float pitchDeg)
		{
			Vector3 toTarget = target - anchor;
			float distance = toTarget.magnitude;
			if (distance < 1e-3f) return Vector3.zero;

			Vector3 dir = toTarget / distance;
			Vector3 right = Vector3.Cross(worldUp, dir);
			if (right.sqrMagnitude < 1e-6f) right = Vector3.Cross(Vector3.up, dir);
			right.Normalize();
			Vector3 up = Vector3.Cross(dir, right);

			Quaternion rot = Quaternion.AngleAxis(yawDeg, up) * Quaternion.AngleAxis(pitchDeg, right);
			Vector3 perturbedDir = rot * dir;

			return (anchor + perturbedDir * distance) - target;
		}




		private static float SampleSaccadeMagnitude(float maxDeg, SaccadeDistribution distribution,
			System.Random rng)
		{
			if (maxDeg <= 0f) return 0f;
			switch (distribution)
			{
				case SaccadeDistribution.Constant:
					return maxDeg;

				case SaccadeDistribution.Bell:
				{

					float u1 = Mathf.Max(1e-4f, FacialRng.Value01(rng));
					float u2 = FacialRng.Value01(rng);
					float z = Mathf.Sqrt(-2f * Mathf.Log(u1)) * Mathf.Cos(2f * Mathf.PI * u2);
					float mean = maxDeg * 0.5f;
					float sigma = maxDeg / 6f;
					return Mathf.Clamp(mean + z * sigma, 0f, maxDeg);
				}

				case SaccadeDistribution.Uniform:
				default:
					return FacialRng.Value01(rng) * maxDeg;
			}
		}








		private Vector3 ResolveFallbackSyntheticTarget(Vector3 eyeAnchor)
		{
			Vector3 forward = HeadThere
				? ReadBoneWorld(_headBone) * HeadOpticalFwd
				: ResolveEngineBodyForward();
			return eyeAnchor + forward;
		}







		private bool StepScanningSaccadesForCascade(
			bool trackingTargetPresentBeyondMinDistance,
			Transform trackingTarget,
			float dt)
		{


			if (!_scanningSaccadesEnabled && !_microsaccadesEnabled && !_ocularDriftEnabled) return false;

			Vector3 eyeAnchor = ResolveEyeMidpoint();


			Vector3 referenceTarget = trackingTargetPresentBeyondMinDistance
				? ReadTargetPosition(trackingTarget)
				: ResolveFallbackSyntheticTarget(eyeAnchor);

			if (LookAwayOffsetActive)
				referenceTarget = TurnAimForLookAway(eyeAnchor, referenceTarget, 1f);
			Vector3 characterUp = ResolveCharacterUp();

			StepGazeNoise(eyeAnchor, referenceTarget, characterUp, gazeAmplitudeDeg: 0f, dt);

			_cascadeSaccadeEyeAnchorCachedAtTick = eyeAnchor;
			_cascadeSaccadeReferenceTargetCachedAtTick = referenceTarget;
			_cascadeSaccadePushPending = true;
			return true;
		}








		private void PushCascadeSaccadeEyeDeltas(float eyeEngagement)
		{
			if (!_cascadeSaccadePushPending) return;
			_cascadeSaccadePushPending = false;




			Vector3 aimOffset = _saccadeOffsetWorld + _driftOffsetWorld;
			if (aimOffset.sqrMagnitude < 1e-12f) return;
			if (!PipelineLeftEyeThere && !PipelineRightEyeThere) return;

			Vector3 fromDir = _cascadeSaccadeReferenceTargetCachedAtTick - _cascadeSaccadeEyeAnchorCachedAtTick;
			if (fromDir.sqrMagnitude < 1e-8f) return;
			Vector3 toDir = fromDir + aimOffset;
			if (toDir.sqrMagnitude < 1e-8f) return;
			fromDir.Normalize();
			toDir.Normalize();
			Quaternion worldDelta = FacialAngle.FromTo(fromDir, toDir);

			if (PipelineLeftEyeThere)
				PushCascadeSaccadeEyeDelta(PipelineLeftEye, worldDelta, eyeEngagement);
			if (PipelineRightEyeThere)
				PushCascadeSaccadeEyeDelta(PipelineRightEye, worldDelta, eyeEngagement);
		}

		private void PushCascadeSaccadeEyeDelta(Transform eyeBone, Quaternion worldDelta, float weight)
		{
			Quaternion eyeWorld = ReadBoneWorld(eyeBone);
			Quaternion localDelta = Quaternion.Inverse(eyeWorld) * worldDelta * eyeWorld;
			_composer.PushBone(eyeBone, localDelta, BoneChannelMode.Delta, weight, EyesSourceId);
		}









		private void PushIdleEyeSaccadeDeltasOverAuthor(float weight)
		{
			if (_composer == null) return;
			if (!PipelineLeftEyeThere && !PipelineRightEyeThere) return;

			Vector3 aimOffset = _saccadeOffsetWorld + _driftOffsetWorld;
			if (aimOffset.sqrMagnitude < 1e-12f) return;



			Vector3 eyeAnchor = ResolveEyeMidpoint();
			Vector3 fromDir = ResolveFallbackSyntheticTarget(eyeAnchor) - eyeAnchor;
			if (fromDir.sqrMagnitude < 1e-8f) return;
			Vector3 toDir = fromDir + aimOffset;
			if (toDir.sqrMagnitude < 1e-8f) return;
			fromDir.Normalize();
			toDir.Normalize();
			Quaternion worldDelta = FacialAngle.FromTo(fromDir, toDir);

			if (PipelineLeftEyeThere)
				PushCascadeSaccadeEyeDelta(PipelineLeftEye, worldDelta, weight);
			if (PipelineRightEyeThere)
				PushCascadeSaccadeEyeDelta(PipelineRightEye, worldDelta, weight);
		}
	}
}
