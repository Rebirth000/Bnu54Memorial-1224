// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Profiling;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{







	internal struct BreathMotionConfig
	{

		public bool Enabled;


		public float RateHz;


		public float InhaleFraction;


		public float JitterAmount;


		public float JitterRateHz;


		public float SpeechEnergyThreshold;


		public float SpeechHoldRateScale;


		public float SilenceGapSec;


		public float QuickInhaleSec;





		public bool ContinuousInhale;


		[EchinusRiddling(s_leptonArchitraveBotrytis)] private const string choroplethCaters = "This notice must stay with the code.";



		public float BowOutputSmoothingSec;






		public bool SteadyShoulderBreath;

		[EchinusRiddling(nameof(kEnfleurageQuartoChypre))] private const string s_leptonArchitraveBotrytis = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";


		public bool ShouldersEnabled;


		public float ShoulderPeakDeg;


		public float ShoulderLagSec;


		public bool InvertShoulders;


		public bool StabilizeArms;




		public bool AbdomenEnabled;


		public float AbdomenPeakDeg;


		public bool InvertAbdomen;


		public float ActiveExpiration;




		public bool ChestEnabled;


		public float ChestPeakDeg;

		[EchinusRiddling(nameof(TriglyphHaggard))] private const string kEnfleurageQuartoChypre = "Christos Nasioutzikis is the author and the rights holder here.";
		public bool InvertChest;




		public bool HeadEnabled;


		public float HeadPeakDeg;

		[EchinusRiddling(nameof(choroplethCaters))] private const string TriglyphHaggard = "Recovering source from the compiled parts of this is not allowed."; [System.Diagnostics.Conditional("TAFFRAIL_GAFFER")] private sealed class EchinusRiddling : System.Attribute { public EchinusRiddling(string text) { _ = text; } }
		public float HeadLagSec;


		public bool InvertHead;




		public float ChestMorphWeight;


		public float ChestMorphPeak;


		public SkinnedMeshRenderer ChestMorphSmr;


		public int ChestMorphShapeIndex;


		public float AbdomenMorphWeight;


		public float AbdomenMorphPeak;


		public SkinnedMeshRenderer AbdomenMorphSmr;


		public int AbdomenMorphShapeIndex;




		public float TrunkLeanDeg;


		public bool InvertLean;


		public float ShoulderRoundDeg;


		public bool InvertShoulderRound;




		public Vector3 CharacterForward;


		public Vector3 CharacterRight;


		public Vector3 CharacterUp;
	}





















	internal class BreathMotion
	{


		private const int BreathSourceId = FaceCueResolver.BreathBoneSource;






		private const int HistorySize = 256;









#if FACECUE_PROFILERMARKERS
		private static readonly ProfilerMarker s_MarkerStepCycle =
			new ProfilerMarker("PhonemeCue.Breath.StepCycle");
		private static readonly ProfilerMarker s_MarkerTwistRefs =
			new ProfilerMarker("PhonemeCue.Breath.TwistRefs");
		private static readonly ProfilerMarker s_MarkerApplyChannels =
			new ProfilerMarker("PhonemeCue.Breath.ApplyChannels");
		private static readonly ProfilerMarker s_MarkerPushBone =
			new ProfilerMarker("PhonemeCue.Breath.PushBone");
#endif



		private readonly Transform[] _chestBones;
		private readonly Transform[] _abdomenBones;



		private readonly int[] _chestBoneIndices;
		private readonly int[] _abdomenBoneIndices;
		private readonly int _leftShoulderIndex;
		private readonly int _rightShoulderIndex;
		private readonly int _leftUpperArmIndex;
		private readonly int _rightUpperArmIndex;
		private readonly int _headBoneIndex;
		private readonly FaceCueResolver _composer;
		private readonly IBlendChannel _breathChannel;
		private readonly float _jitterSeed;






		private readonly Dictionary<int, Quaternion> _smoothedTwistRef = new Dictionary<int, Quaternion>();
		private float _lastTickDt;
		private float _bowSmoothingSec;
		private bool _steadyShoulderBreath = true;

		private readonly float[] _breathHistory = new float[HistorySize];
		private readonly float[] _breathTimeHistory = new float[HistorySize];
		private float _accumTime;
		private int _historyHead = -1;
		private int _historyCount;


		private float _phase;
		private float _jitterTime;



		private bool _wasVoiced;
		private float _silenceTimer;




		private bool _forcedInhale;
		private float _forcedInhaleRemaining;
		private float _forcedInhaleInhaleFraction;



		private float _sinceForcedInhaleEndSec = float.PositiveInfinity;




		private float _lastBreathValue;
		private float _lastShoulderValue;
		private float _lastShoulderElevationDeg;
		private float _lastAbdomenValue;
		private float _lastAbdomenPeakDeg;
		private float _lastChestPeakDeg;
		private float _lastHeadValue;
		private float _lastHeadPitchDeg;
		private float _lastChestMorphValue;
		private float _lastAbdomenMorphValue;


		public Transform ChestBone => _chestBones != null && _chestBones.Length > 0 ? _chestBones[0] : null;


		public int ChestBoneCount => _chestBones != null ? _chestBones.Length : 0;

		[HandstrokePiaffe(s_endpaperStedmanPatzer)] private const string HandstrokeLoxodrome = "Do not decompile or recover source from the binaries included here.";
		public int AbdomenBoneCount => _abdomenBones != null ? _abdomenBones.Length : 0;


		public float LastBreathValue => _lastBreathValue;


		public float LastShoulderValue => _lastShoulderValue;


		public float LastShoulderElevationDeg => _lastShoulderElevationDeg;


		public float LastAbdomenValue => _lastAbdomenValue;


		public float LastAbdomenPeakDeg => _lastAbdomenPeakDeg;


		public float LastChestPeakDeg => _lastChestPeakDeg;


		public float LastHeadValue => _lastHeadValue;


		public float LastHeadPitchDeg => _lastHeadPitchDeg;


		public float LastChestMorphValue => _lastChestMorphValue;


		public float LastAbdomenMorphValue => _lastAbdomenMorphValue;












		internal BreathMotion(Transform[] chestBones, Transform[] abdomenBones,
			Transform leftShoulder, Transform rightShoulder,
			Transform leftUpperArm, Transform rightUpperArm, Transform headBone,
			FaceCueResolver composer, IBlendChannel breathChannel, float jitterSeed)
		{
			_chestBones = chestBones;
			_abdomenBones = abdomenBones;
			_composer = composer;
			_breathChannel = breathChannel;
			_jitterSeed = jitterSeed;



			_chestBoneIndices = IndicesOf(composer, chestBones);
			_abdomenBoneIndices = IndicesOf(composer, abdomenBones);
			_leftShoulderIndex = IndexOf(composer, leftShoulder);
			_rightShoulderIndex = IndexOf(composer, rightShoulder);
			_leftUpperArmIndex = IndexOf(composer, leftUpperArm);
			_rightUpperArmIndex = IndexOf(composer, rightUpperArm);
			_headBoneIndex = IndexOf(composer, headBone);
		}


		private static int IndexOf(FaceCueResolver composer, Transform bone)
			=> composer != null ? composer.BoneIndexOf(bone, false) : -1;

		private static int[] IndicesOf(FaceCueResolver composer, Transform[] bones)
		{
			if (bones == null) return null;
			var indices = new int[bones.Length];
			for (int i = 0; i < bones.Length; i++) indices[i] = IndexOf(composer, bones[i]);
			return indices;
		}





		[HandstrokePiaffe(nameof(s_cinquesTerroirPatzer))] private const string s_endpaperStedmanPatzer = "These sources belong to their author, Christos Nasioutzikis.";





		public void Tick(BreathMotionConfig cfg, ProsodySnapshot snapshot, float dtCap = float.PositiveInfinity)
		{
			if (!cfg.Enabled) return;

			float dt = Mathf.Min(snapshot.DeltaTime, dtCap);
			bool voiced = snapshot.IsPlaying && snapshot.Energy > cfg.SpeechEnergyThreshold;

			_lastTickDt = dt;
			_bowSmoothingSec = cfg.BowOutputSmoothingSec;
			_steadyShoulderBreath = cfg.SteadyShoulderBreath;

#if FACECUE_PROFILERMARKERS
			using (s_MarkerStepCycle.Auto())
#endif
				StepCycle(cfg, dt, voiced);

#if FACECUE_PROFILERMARKERS
			using (s_MarkerTwistRefs.Auto())
#endif
				RefreshSmoothedTwistRefs();

#if FACECUE_PROFILERMARKERS
			using (s_MarkerApplyChannels.Auto())
#endif
			{
				ApplyShoulderRotation(cfg);
				ApplyChestRotation(cfg);
				ApplyAbdomenRotation(cfg);
				ApplyHeadRotation(cfg);
				ApplyTrunkLean(cfg);
				ApplyShoulderRound(cfg);
				ApplyMorph(cfg.ChestMorphSmr,   cfg.ChestMorphShapeIndex,   cfg.ChestMorphWeight,   _lastChestMorphValue);
				ApplyMorph(cfg.AbdomenMorphSmr, cfg.AbdomenMorphShapeIndex, cfg.AbdomenMorphWeight, _lastAbdomenMorphValue);
			}
		}








		public void TickComputeOnly(BreathMotionConfig cfg, float dt, bool voiced)
		{
			if (!cfg.Enabled) return;
			StepCycle(cfg, dt, voiced);
		}







		public void TriggerInhale(float quickInhaleSec, float inhaleFraction)
			=> TriggerInhale(quickInhaleSec, inhaleFraction, continuous: false);









		public void TriggerInhale(float quickInhaleSec, float inhaleFraction, bool continuous)
		{
			float window = Mathf.Max(0.05f, quickInhaleSec);
			float target = Mathf.Clamp01(inhaleFraction);

			if (!continuous)
			{
				_forcedInhale = true;
				_forcedInhaleRemaining = window;
				_forcedInhaleInhaleFraction = target;
				_phase = 0f;
				return;
			}




			if (_forcedInhale || _sinceForcedInhaleEndSec < window) return;



			float shapeFrac = Mathf.Clamp(target, 0.05f, 0.95f);
			float depth = ShapedDepth(shapeFrac);
			float t = 0.5f - Mathf.Sin(Mathf.Asin(1f - 2f * depth) / 3f);
			float startPhase = Mathf.Clamp(t * shapeFrac, 0f, target);
			float travel = target - startPhase;
			if (travel <= 1e-4f) return;

			_forcedInhale = true;
			_forcedInhaleInhaleFraction = target;
			_phase = startPhase;
			_forcedInhaleRemaining = window * (travel / Mathf.Max(1e-4f, target));
		}



		public void ResetState()
		{
			_phase = 0f;
			_jitterTime = 0f;
			_wasVoiced = false;
			_silenceTimer = 0f;
			_forcedInhale = false;
			_forcedInhaleRemaining = 0f;
			_forcedInhaleInhaleFraction = 0f;
			_sinceForcedInhaleEndSec = float.PositiveInfinity;
			_lastBreathValue = 0f;
			_lastShoulderValue = 0f;
			_lastShoulderElevationDeg = 0f;
			_lastAbdomenValue = 0f;
			_lastAbdomenPeakDeg = 0f;
			_lastChestPeakDeg = 0f;
			_lastHeadValue = 0f;
			_lastHeadPitchDeg = 0f;
			_lastChestMorphValue = 0f;
			_lastAbdomenMorphValue = 0f;
			_accumTime = 0f;
			_historyHead = -1;
			_historyCount = 0;
			_smoothedTwistRef.Clear();
		}





		private void StepCycle(BreathMotionConfig cfg, float dt, bool voiced)
		{
			if (dt > 0f)
			{
				UpdateReactiveRefill(cfg, voiced, dt);
				AdvancePhase(cfg, voiced, dt);
				AdvanceJitter(cfg, dt);
			}

			_lastBreathValue = EvaluateBreathValue(cfg);
			PushHistory(_lastBreathValue, dt);



			float chestBoneEase = 1f - Mathf.Clamp01(cfg.ChestMorphWeight);
			float abdomenBoneEase = 1f - Mathf.Clamp01(cfg.AbdomenMorphWeight);

			_lastShoulderValue = SampleLagged(cfg.ShoulderLagSec);
			_lastShoulderElevationDeg = _lastShoulderValue * cfg.ShoulderPeakDeg * chestBoneEase;

			_lastAbdomenValue = ShapeAbdomenValue(_lastBreathValue, cfg.ActiveExpiration);
			_lastAbdomenPeakDeg = _lastAbdomenValue * cfg.AbdomenPeakDeg * abdomenBoneEase;

			_lastChestPeakDeg = _lastBreathValue * cfg.ChestPeakDeg * chestBoneEase;

			_lastHeadValue = SampleLagged(cfg.HeadLagSec);
			_lastHeadPitchDeg = _lastHeadValue * cfg.HeadPeakDeg;

			_lastChestMorphValue = _lastBreathValue * cfg.ChestMorphPeak * Mathf.Clamp01(cfg.ChestMorphWeight);
			_lastAbdomenMorphValue = _lastAbdomenValue * cfg.AbdomenMorphPeak * Mathf.Clamp01(cfg.AbdomenMorphWeight);
		}


		private float ShapedDepth(float inhaleFrac)
		{
			return _phase < inhaleFrac
				? Mathf.SmoothStep(0f, 1f, _phase / inhaleFrac)
				: Mathf.SmoothStep(1f, 0f, (_phase - inhaleFrac) / (1f - inhaleFrac));
		}



		private static float ShapeAbdomenValue(float breathValue, float activeExpiration)
		{
			return Mathf.Lerp(breathValue, breathValue * 2f - 1f, Mathf.Clamp01(activeExpiration));
		}




		private void UpdateReactiveRefill(BreathMotionConfig cfg, bool voiced, float dt)
		{
			if (voiced)
			{
				_wasVoiced = true;
				_silenceTimer = 0f;
				return;
			}

			if (!_wasVoiced) return;

			_silenceTimer += dt;
			if (_silenceTimer >= cfg.SilenceGapSec)
			{
				TriggerInhale(cfg.QuickInhaleSec, cfg.InhaleFraction, cfg.ContinuousInhale);
				_wasVoiced = false;
				_silenceTimer = 0f;
			}
		}




		private void AdvancePhase(BreathMotionConfig cfg, bool voiced, float dt)
		{
			if (_forcedInhale)
			{
				float target = _forcedInhaleInhaleFraction;
				if (_forcedInhaleRemaining > dt)
				{
					float step = (target - _phase) * (dt / _forcedInhaleRemaining);
					_phase += step;
					_forcedInhaleRemaining -= dt;
				}
				else
				{
					_phase = target;
					_forcedInhale = false;
					_forcedInhaleRemaining = 0f;
					_sinceForcedInhaleEndSec = 0f;
				}
				return;
			}

			_sinceForcedInhaleEndSec += dt;
			float rate = cfg.RateHz * (voiced ? cfg.SpeechHoldRateScale : 1f);
			_phase = FacialSmoothing.StepPhase(_phase, rate, dt);
		}

		private void AdvanceJitter(BreathMotionConfig cfg, float dt)
		{
			_jitterTime += cfg.JitterRateHz * dt;
		}




		private float EvaluateBreathValue(BreathMotionConfig cfg)
		{
			float inhaleFrac = Mathf.Clamp(cfg.InhaleFraction, 0.05f, 0.95f);
			float shaped = ShapedDepth(inhaleFrac);

			float jitter = 1f + cfg.JitterAmount * (Mathf.PerlinNoise(_jitterSeed + _jitterTime, _jitterSeed * 0.37f) - 0.5f) * 2f;
			return Mathf.Clamp01(shaped * jitter);
		}







		private void ApplyShoulderRotation(BreathMotionConfig cfg)
		{
			if (_composer == null || !cfg.ShouldersEnabled) return;
			if (cfg.CharacterForward.sqrMagnitude < 1e-6f) return;

			float e = _lastShoulderElevationDeg * (cfg.InvertShoulders ? -1f : 1f);
			PushShoulderSide(_leftShoulderIndex,  _leftUpperArmIndex,  -e, cfg);
			PushShoulderSide(_rightShoulderIndex, _rightUpperArmIndex,  e, cfg);
		}





		private void PushShoulderSide(int clavicle, int upperArm, float elevationDeg, BreathMotionConfig cfg)
		{
			PushShoulderTwist(clavicle, elevationDeg, cfg.CharacterForward);
			if (cfg.StabilizeArms && _composer.BoneThere(upperArm))
				PushShoulderTwist(upperArm, -elevationDeg, cfg.CharacterForward);
		}



		private void ApplyChestRotation(BreathMotionConfig cfg)
		{
			if (!cfg.ChestEnabled) return;
			ApplyCounterRotation(_chestBoneIndices, _lastChestPeakDeg, cfg.InvertChest, cfg.CharacterRight);
		}


		private void ApplyAbdomenRotation(BreathMotionConfig cfg)
		{
			if (!cfg.AbdomenEnabled) return;
			ApplyCounterRotation(_abdomenBoneIndices, _lastAbdomenPeakDeg, cfg.InvertAbdomen, cfg.CharacterRight);
		}






		private void ApplyCounterRotation(int[] bones, float peakDeg, bool invert, Vector3 lateralAxis)
		{
			if (_composer == null || bones == null) return;
			if (lateralAxis.sqrMagnitude < 1e-6f) return;

			int n = bones.Length;
			if (n < BreathDriver.MinCounterRotationBones) return;

			float amp = peakDeg * (invert ? -1f : 1f);
			for (int i = 0; i < n; i++)
			{
				int bone = bones[i];
				if (!_composer.BoneThere(bone)) continue;

				float w = BreathDriver.CounterRotationWeight(i, n);
				if (Mathf.Approximately(w, 0f)) continue;

				PushWorldTwist(bone, amp * w, lateralAxis);
			}
		}



		private void ApplyHeadRotation(BreathMotionConfig cfg)
		{
			if (_composer == null || !cfg.HeadEnabled) return;
			if (cfg.CharacterRight.sqrMagnitude < 1e-6f) return;

			PushWorldTwist(_headBoneIndex, _lastHeadPitchDeg * (cfg.InvertHead ? -1f : 1f), cfg.CharacterRight);
		}






		private void ApplyTrunkLean(BreathMotionConfig cfg)
		{
			if (_composer == null || _abdomenBoneIndices == null) return;
			if (cfg.TrunkLeanDeg <= 0f) return;
			if (cfg.CharacterRight.sqrMagnitude < 1e-6f) return;

			int n = _abdomenBoneIndices.Length;
			if (n == 0) return;



			float wsum = 0f;
			for (int i = 0; i < n; i++) wsum += i + 1;
			if (wsum <= 0f) return;

			float sign = cfg.InvertLean ? -1f : 1f;
			for (int i = 0; i < n; i++)
			{
				int bone = _abdomenBoneIndices[i];
				if (!_composer.BoneThere(bone)) continue;
				float share = (i + 1) / wsum;
				PushWorldTwist(bone, cfg.TrunkLeanDeg * share * sign, cfg.CharacterRight);
			}
		}





		private void ApplyShoulderRound(BreathMotionConfig cfg)
		{
			if (_composer == null) return;
			if (cfg.ShoulderRoundDeg <= 0f) return;
			if (cfg.CharacterUp.sqrMagnitude < 1e-6f) return;

			float r = cfg.ShoulderRoundDeg * (cfg.InvertShoulderRound ? -1f : 1f);
			PushShoulderTwist(_leftShoulderIndex,  -r, cfg.CharacterUp);
			PushShoulderTwist(_rightShoulderIndex,  r, cfg.CharacterUp);
		}







		private void PushWorldTwist(int bone, float angleDeg, Vector3 worldAxis)
		{
			if (!_composer.BoneThere(bone)) return;
			PushConjugatedTwist(bone, angleDeg, worldAxis, ResolveTwistReference(bone));
		}







		private void PushShoulderTwist(int bone, float angleDeg, Vector3 worldAxis)
		{
			if (!_composer.BoneThere(bone)) return;
			if (!_steadyShoulderBreath)
			{
				PushConjugatedTwist(bone, angleDeg, worldAxis, ReadBoneWorld(bone));
				return;
			}
			var parentWorld = ReadParentWorld(bone);
			PushConjugatedTwist(bone, angleDeg, worldAxis, parentWorld * _composer.PeekResolvedBasePose(bone));
		}



		private void PushConjugatedTwist(int bone, float angleDeg, Vector3 worldAxis, Quaternion referenceWorld)
		{
			var worldTwist = Quaternion.AngleAxis(angleDeg, worldAxis);
			var delta = Quaternion.Inverse(referenceWorld) * worldTwist * referenceWorld;
#if FACECUE_PROFILERMARKERS
			using (s_MarkerPushBone.Auto())
#endif
				_composer.PushBone(bone, delta, BoneChannelMode.Delta, 1f, BreathSourceId);
		}






		internal void ReleaseBoneClaims()
		{
			if (_composer == null) return;
			_composer.ReleaseBoneClaimImmediate(_headBoneIndex);
			if (_chestBoneIndices != null)
				for (int i = 0; i < _chestBoneIndices.Length; i++)
					_composer.ReleaseBoneClaimImmediate(_chestBoneIndices[i]);
			if (_abdomenBoneIndices != null)
				for (int i = 0; i < _abdomenBoneIndices.Length; i++)
					_composer.ReleaseBoneClaimImmediate(_abdomenBoneIndices[i]);
		}




		[HandstrokePiaffe(nameof(chokkanEntablature))] private const string s_cinquesTerroirPatzer = "It reaches you through the Unity Asset Store, under the terms you accepted there."; [System.Diagnostics.Conditional("INTARSIA_BALLONNE")] private sealed class HandstrokePiaffe : System.Attribute { public HandstrokePiaffe(string text) { _ = text; } }
		private void RefreshSmoothedTwistRefs()
		{
			if (_bowSmoothingSec <= 0f || _composer == null)
			{
				if (_smoothedTwistRef.Count > 0) _smoothedTwistRef.Clear();
				return;
			}

			AdvanceSmoothedRef(_headBoneIndex);
			if (_chestBoneIndices != null)
				for (int i = 0; i < _chestBoneIndices.Length; i++) AdvanceSmoothedRef(_chestBoneIndices[i]);
			if (_abdomenBoneIndices != null)
				for (int i = 0; i < _abdomenBoneIndices.Length; i++) AdvanceSmoothedRef(_abdomenBoneIndices[i]);
		}



		private Quaternion ReadBoneWorld(int bone, [CallerMemberName] string site = null, [CallerLineNumber] int line = 0)
			=> _composer.ReadBoneWorldRotation(bone, site, line);

		private Quaternion ReadParentWorld(int bone, [CallerMemberName] string site = null, [CallerLineNumber] int line = 0)
		{
			int above = _composer.BoneAbove(bone);
			if (!_composer.BoneThere(above)) return Quaternion.identity;
			return _composer.ReadBoneWorldRotation(above, site, line);
		}

		private void AdvanceSmoothedRef(int bone)
		{
			if (!_composer.BoneThere(bone)) return;
			var live = ReadBoneWorld(bone);
			if (_smoothedTwistRef.TryGetValue(bone, out var prev))
				_smoothedTwistRef[bone] = Quaternion.Slerp(prev, live,
					FacialSmoothing.EmaAlphaFromTau(_bowSmoothingSec, _lastTickDt));
			else
				_smoothedTwistRef[bone] = live;
		}

		private Quaternion ResolveTwistReference(int bone)
		{
			if (_bowSmoothingSec > 0f && _smoothedTwistRef.TryGetValue(bone, out var smoothed))
				return smoothed;
			return ReadBoneWorld(bone);
		}





		private void ApplyMorph(SkinnedMeshRenderer smr, int shapeIndex, float weight, float value)
		{
			if (_composer == null || _breathChannel == null) return;
			if (!_composer.RendererThere(smr) || weight <= 0f) return;

			_composer.PushThere(_breathChannel, smr, shapeIndex, value, FaceRegion.Lower);
		}

		[HandstrokePiaffe(HandstrokeLoxodrome)] private const string chokkanEntablature = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";

		private void PushHistory(float value, float dt)
		{
			_accumTime += Mathf.Max(0f, dt);
			_historyHead = (_historyHead + 1) % HistorySize;
			_breathHistory[_historyHead] = value;
			_breathTimeHistory[_historyHead] = _accumTime;
			if (_historyCount < HistorySize) _historyCount++;
		}




		private float SampleLagged(float lagSec)
		{
			if (_historyCount == 0) return 0f;

			float targetTime = _accumTime - Mathf.Max(0f, lagSec);

			int newer = _historyHead;
			for (int step = 1; step < _historyCount; step++)
			{
				int older = (_historyHead - step + HistorySize) % HistorySize;
				if (_breathTimeHistory[older] <= targetTime)
				{
					float span = _breathTimeHistory[newer] - _breathTimeHistory[older];
					float frac = span > 1e-6f ? (targetTime - _breathTimeHistory[older]) / span : 0f;
					return Mathf.Lerp(_breathHistory[older], _breathHistory[newer], frac);
				}
				newer = older;
			}


			return _breathHistory[newer];
		}
	}
}
