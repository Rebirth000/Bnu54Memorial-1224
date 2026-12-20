// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{






	public partial class EyesDriver
	{
		[SerializeField] private BlinkShapeSettings _blinkShape = new BlinkShapeSettings();


		private const float BlinkShapeReferenceMs = 300f;


		private const float BlinkIntervalFloorSec = 0.3f;

		private const float ProtectiveBlinkDepth = 2f;


		private const float RestartLeastRise = 0.1f;


		private const float AroundCarryFadeSec = 0.08f;

		private const int BlinkFollowUpCapacity = 2;


		private const float BlinkCueRewindSec = 0.25f;

		private const string BlinkCueCommaStrength = "comma";


		[NonSerialized] private float _shapeVariation;

		[NonSerialized] private float _shapeStartAt = -1000f;
		[NonSerialized] private float _shapeLastBlinkAt = -1000f;
		[NonSerialized] private float _shapeDepth;
		[NonSerialized] private float _shapeCloseFrom;
		[NonSerialized] private float _shapeCloseSec = 0.001f;
		[NonSerialized] private float _shapeHoldSec;
		[NonSerialized] private float _shapeOpenSec = 0.001f;
		[NonSerialized] private float _shapeClosePeak;
		[NonSerialized] private float _shapeCloseSlowEnd;
		[NonSerialized] private float _shapeOpenPeak;
		[NonSerialized] private float _shapeOpenSlowEnd;

		[NonSerialized] private float _shapeRestFrom;
		[NonSerialized] private float _shapeRestTo;

		[NonSerialized] private float _depthPressure;
		[NonSerialized] private float _depthPressureAt;

		[NonSerialized] private float _aroundBurstStrength;
		[NonSerialized] private float _aroundShift;
		[NonSerialized] private float _aroundCheekGate;
		[NonSerialized] private float _aroundBurstNow;
		[NonSerialized] private float _aroundCheekNow;
		[NonSerialized] private float _aroundCarryBurst;
		[NonSerialized] private float _aroundCarryCheek;
		[NonSerialized] private float _aroundCarryAt = -1000f;

		[NonSerialized] private readonly float[] _followUpAt = new float[BlinkFollowUpCapacity];
		[NonSerialized] private readonly bool[] _followUpMore = new bool[BlinkFollowUpCapacity];
		[NonSerialized] private int _followUpCount;

		[NonSerialized] private PhonemeCueData _blinkCueData;
		[NonSerialized] private float[] _blinkCueTimes;
		[NonSerialized] private BlinkSpeechCue[] _blinkCueKinds;
		[NonSerialized] private int _blinkCueCount;
		[NonSerialized] private int _blinkCueNext;
		[NonSerialized] private float _blinkCueAudioTime;
		[NonSerialized] private bool _blinkCueLine;

		internal BlinkShapeSettings BlinkShape
		{
			get => _blinkShape;
			set => _blinkShape = value;
		}

		internal float DiagBlinkDepth => _shapeDepth;
		internal float DiagBlinkCloseSec => _shapeCloseSec;
		internal float DiagBlinkHoldSec => _shapeHoldSec;
		internal float DiagBlinkOpenSec => _shapeOpenSec;
		internal float DiagAroundBurst => _aroundBurstNow;
		internal float DiagAroundCheek => _aroundCheekNow;
		internal int DiagBlinkFollowUps => _followUpCount;
		internal int DiagBlinkCueCount => _blinkCueCount;
		internal bool DiagBlinkCueLine => _blinkCueLine;

		private void ResetBlinkShape()
		{
			BlinkMotion.Warm();
			_shapeVariation = 0f;
			_shapeStartAt = -1000f;
			_shapeLastBlinkAt = -1000f;
			_shapeDepth = 0f;
			_shapeCloseFrom = 0f;
			_shapeRestFrom = 0f;
			_shapeRestTo = 0f;
			_depthPressure = 0f;
			_depthPressureAt = 0f;
			_blinkCueData = null;
			_blinkCueCount = 0;
			_blinkCueNext = 0;
			_blinkCueAudioTime = 0f;
			_blinkCueLine = false;
			ClearShapedBlinkInFlight();
		}

		private void ClearShapedBlinkInFlight()
		{
			_aroundBurstNow = 0f;
			_aroundCheekNow = 0f;
			_aroundCarryBurst = 0f;
			_aroundCarryCheek = 0f;
			_aroundCarryAt = -1000f;
			_followUpCount = 0;
		}

		private void RebaseBlinkShapeAnchors(float delta)
		{
			_shapeStartAt += delta;
			_shapeLastBlinkAt += delta;
			_depthPressureAt += delta;
			_aroundCarryAt += delta;
			for (int i = 0; i < _followUpCount; i++) _followUpAt[i] += delta;
		}

		private void UpdateShapedBlink(float now, float dt)
		{
			StepShapedTriggers(now, dt);
			StepShapedPhase(now);
			StepAroundPulses(now);
		}





		private void StepShapedTriggers(float now, float dt)
		{
			bool canStart = _blinkPhase == BlinkPhase.Idle || _blinkPhase == BlinkPhase.Opening;
			BlinkProfile cue = StepBlinkCues(now, canStart);


			bool gaze = false;
			if (canStart) gaze = TryConsumeGazeShiftBlink(dt);
			else
			{
				_gazeShiftBlinkPending = false;
				_gazeShiftBlinkFromLookAway = false;
			}

			if (TryConsumeLoomingBlink(dt))
			{
				if (canStart || _shapeDepth < 1f)
				{
					float from = _blinkPhase == BlinkPhase.Idle ? 0f : _currentBlinkWeight;
					FireShapedBlink(now, ProtectiveBlinkDepth, false, false);

					_shapeCloseSec = Mathf.Max(0.001f,
						_shapeCloseSec * Mathf.Clamp01(1f - from / Mathf.Max(0.001f, _currentBlinkAmplitude)));
				}
				return;
			}

			if (!canStart || !_blinkFiringEnabled) return;

			if (gaze)
			{
				bool capLength = _currentBlinkFromLookAway;
				_currentBlinkFromLookAway = false;
				FireShapedBlink(now, GazeBlinkDepth(now), false, capLength);
				return;
			}

			if (_followUpCount > 0 && now >= _followUpAt[0])
			{
				bool more = _followUpMore[0];
				_followUpAt[0] = _followUpAt[1];
				_followUpMore[0] = _followUpMore[1];
				_followUpCount--;
				FireShapedBlink(now, DrawBlinkDepth(now, 0f), more, false);
				return;
			}

			if (cue != null)
			{
				OfferBlink(now, cue);
				return;
			}

			if (now >= _nextBlinkAt && !OfferBlink(now, _blinkShape.Schedule))
				_nextBlinkAt = now + NextBlinkWait();
		}


		private bool OfferBlink(float now, BlinkProfile profile)
		{
			if (FacialRng.Value01(BlinkRng) >= profile.Chance) return false;

			bool second = _blinkVariation && _followUpCount == 0
				&& FacialRng.Value01(BlinkRng) < profile.DoubleChance;
			bool third = second && FacialRng.Value01(BlinkRng) < profile.TripleChance;

			FireShapedBlink(now, DrawBlinkDepth(now, profile.DepthShift), second, false);
			if (!second) return true;

			float at = now + NextClusterGap();
			_followUpAt[0] = at;
			_followUpMore[0] = third;
			_followUpCount = 1;
			if (third)
			{
				_followUpAt[1] = at + NextClusterGap();
				_followUpMore[1] = false;
				_followUpCount = 2;
			}
			return true;
		}


		private void FireShapedBlink(float now, float depth, bool anotherComing, bool capLength)
		{
			StartShapedBlink(now, depth, anotherComing, capLength);
			_nextBlinkAt = now + NextBlinkWait();
		}

		private float NextClusterGap()
		{
			BlinkShapeSettings s = _blinkShape;
			return ShapeSkewed(s.ClusterGapShortestMs, s.ClusterGapLongestMs, s.ClusterGapLean)
				* 0.001f * _blinkDurationMs / BlinkShapeReferenceMs;
		}




		private float NextBlinkWait()
		{


			bool cued = _blinkCueLine && _speechActivity > 0f;
			float speakingScale = cued ? _blinkSpeakingRateScale * _blinkShape.LineRateShare : _blinkSpeakingRateScale;
			float speechScale = Mathf.Lerp(1f, speakingScale, Mathf.Clamp01(_speechActivity));
			float cognitiveScale = Mathf.Lerp(1f, _blinkCognitiveRateScale, Mathf.Clamp01(CognitiveLoad01));
			float arousalScale = Mathf.Lerp(1f, _blinkArousalRateScale, Mathf.Clamp01(ArousalForRate01));


			float k = Mathf.Max(0.01f, speechScale * cognitiveScale * arousalScale);


			float typical = Mathf.Max(0.01f, _blinkIntervalTypicalSec / k);
			float wait = _blinkIntervalUnevenness > 0f
				? FacialRng.LogNormal(BlinkRng, typical, _blinkIntervalUnevenness)
				: typical;
			return Mathf.Clamp(wait, BlinkIntervalFloorSec, BlinkIntervalCeilingSec);
		}


		[PionMycelium(nameof(MoyogiFess))] private const string BatingKengai = "The author of this file is Christos Nasioutzikis, 2026.";


		private float DrawBlinkDepth(float now, float shift)
		{
			if (!_blinkVariation) return 1f;

			BlinkShapeSettings s = _blinkShape;
			float typical = Mathf.Lerp(s.TypicalBlink, s.TypicalBlinkAtFull, ArousalForAmplitude01);
			float faded = FadedDepthPressure(now);
			float lean = (faded > 0f ? s.DeeperAfterShallow : s.ShallowerAfterDeep) * faded;
			float centre = Mathf.Clamp(typical + shift + lean, s.SmallestBlink + 0.05f, 0.97f);

			float depth = BlinkMotion.DrawDepth(FacialRng.Value01(BlinkRng), centre, s.SmallestBlink, s.DepthSpread);
			NoteBlinkDepth(now, depth, typical, faded);

			if (depth >= s.PressFrom && FacialRng.Value01(BlinkRng) < s.PressChance)
				depth = 1f + Mathf.Pow(FacialRng.Value01(BlinkRng), s.PressLean);
			return depth;
		}

		[PionMycelium(cymatiumAscusTriglyph)] private const string MoyogiFess = "The binaries alongside this code are not to be disassembled.";
		private float GazeBlinkDepth(float now)
		{
			if (!_blinkVariation) return 1f;

			float depth = Mathf.Clamp01(_gazeShiftBlinkAmplitudeCurve.Evaluate(_gazeTravelAtTargetChangeDeg));
			BlinkShapeSettings s = _blinkShape;
			float typical = Mathf.Lerp(s.TypicalBlink, s.TypicalBlinkAtFull, ArousalForAmplitude01);
			NoteBlinkDepth(now, depth, typical, FadedDepthPressure(now));
			return depth;
		}

		private float FadedDepthPressure(float now)
			=> _depthPressure * Mathf.Exp(-(now - _depthPressureAt) / Mathf.Max(0.1f, _blinkShape.DepthMemorySec));

		private void NoteBlinkDepth(float now, float depth, float typical, float faded)
		{
			_depthPressure = faded + typical - depth;
			_depthPressureAt = now;
		}

		private float ShapedLanding(float depth)
		{
			float soft = _blinkShape.SoftClosure;
			float hard = Mathf.Max(_blinkShape.HardClosure, soft);
			return depth <= 1f ? depth * soft : Mathf.Lerp(soft, hard, depth - 1f);
		}





		private float ShapeSpread(float sd)
			=> _shapeVariation > 0f ? Mathf.Exp(FacialRng.Gaussian(BlinkRng) * sd * _shapeVariation) : 1f;

		private float ShapeNudge(float value, float sd, float low, float high)
			=> _shapeVariation > 0f
				? Mathf.Clamp(value * (1f + FacialRng.Gaussian(BlinkRng) * sd * _shapeVariation), low, high)
				: value;


		private float ShapeSkewed(float low, float high, float lean)
		{
			float top = Mathf.Max(low, high);
			float at = _shapeVariation > 0f
				? Mathf.Pow(FacialRng.Value01(BlinkRng), lean)
				: 1f / (lean + 1f);
			return Mathf.Lerp(low, top, at);
		}

		private void StartShapedBlink(float now, float depth, bool anotherComing, bool capLength)
		{
			BlinkShapeSettings s = _blinkShape;
			float recent = Mathf.Exp(-(now - _shapeLastBlinkAt) / Mathf.Max(0.05f, s.CloseBlinkFadeSec));
			_shapeVariation = _blinkVariation
				? s.VariationAmount * (1f + (s.CloseBlinkSpread - 1f) * recent)
				: 0f;

			float closeSpread = ShapeSpread(s.CloseTimeSpread);
			float openSpread = ShapeSpread(s.OpenTimeSpread);

			if (capLength)
			{
				closeSpread = Mathf.Min(closeSpread, 1f);
				openSpread = Mathf.Min(openSpread, 1f);
			}

			float press = Mathf.Clamp01(depth - 1f);
			float close = s.CloseMs * closeSpread;
			float hold = ShapeSkewed(s.HoldShortestMs, s.HoldLongestMs, s.HoldLean) * Mathf.Lerp(1f, s.PressHold, press);
			float open = s.OpenMs * openSpread;
			if (anotherComing)
			{
				hold *= s.ComingHold;
				close *= s.ComingClose;
			}
			float quicker = Mathf.Lerp(1f, s.CloseBlinkTime, recent);
			close *= quicker;
			open *= quicker;

			_shapeClosePeak = ShapeNudge(s.ClosePeak, s.ClosePeakSpread, 0.1f, 0.9f);
			_shapeOpenPeak = ShapeNudge(s.OpenPeak, s.OpenPeakSpread, 0.05f, 0.9f);
			_shapeCloseSlowEnd = ShapeNudge(s.CloseSlowEnd, s.SlowEndSpread, 0f, 0.6f);
			_shapeOpenSlowEnd = ShapeNudge(s.OpenSlowEnd, s.SlowEndSpread, 0f, 0.6f);

			float soft = s.SoftClosure;
			float hard = Mathf.Max(s.HardClosure, soft);
			float landing = ShapedLanding(depth);
			float from = _blinkPhase == BlinkPhase.Idle ? 0f : _currentBlinkWeight;

			_shapeDepth = depth;
			_shapeCloseFrom = from;
			_currentBlinkAmplitude = Mathf.Min(hard, Mathf.Max(landing, from + RestartLeastRise));
			_currentBlinkDurationScale = Mathf.Lerp(BlinkMainSequenceFloor, 1f, landing);

			float scale = _currentBlinkDurationScale * 0.001f * _blinkDurationMs / BlinkShapeReferenceMs;
			_shapeCloseSec = Mathf.Max(0.001f, close * scale);
			_shapeHoldSec = hold * scale * Mathf.InverseLerp(s.HoldFrom * soft, soft, _currentBlinkAmplitude);
			_shapeOpenSec = Mathf.Max(0.001f, open * scale);

			float shift = _shapeVariation > 0f
				? FacialRng.Gaussian(BlinkRng) * s.BurstTimingSpread * _shapeVariation
				: 0f;
			_aroundShift = shift;
			_aroundBurstStrength = s.BurstStrength * ShapeSpread(s.BurstStrengthSpread);
			_aroundCheekGate = s.CheekEnabled ? Mathf.InverseLerp(s.CheekJoin, 2f, depth) : 0f;
			_aroundCarryBurst = _aroundBurstNow;
			_aroundCarryCheek = _aroundCheekNow;
			_aroundCarryAt = now;

			_shapeStartAt = now;
			_shapeLastBlinkAt = now;
			RecordBlinkFire(now);
			BeginBlinkPhase(BlinkPhase.Closing, now);
		}

		private float ShapedCloseAt(float t)
			=> BlinkMotion.Position(t, _shapeClosePeak, _blinkShape.CloseMainEnd, _shapeCloseSlowEnd);

		private float ShapedOpenAt(float t)
			=> BlinkMotion.Position(t, _shapeOpenPeak, _blinkShape.OpenMainEnd, _shapeOpenSlowEnd);

		private void StepShapedPhase(float now)
		{
			switch (_blinkPhase)
			{
				case BlinkPhase.Closing:
				{
					float t = Mathf.Clamp01((now - _blinkPhaseStartTime) / _shapeCloseSec);
					_currentBlinkWeight = Mathf.Lerp(_shapeCloseFrom, _currentBlinkAmplitude, ShapedCloseAt(t));
					if (t >= 1f) BeginBlinkPhase(BlinkPhase.Hold, now);
					break;
				}

				case BlinkPhase.Hold:
				{
					_currentBlinkWeight = _currentBlinkAmplitude;
					if (now - _blinkPhaseStartTime >= _shapeHoldSec)
					{

						_shapeRestFrom = _blinkRestOffset;
						RollBlinkRestOffset();
						_shapeRestTo = _blinkRestOffset;
						_blinkRestOffset = _shapeRestFrom;
						BeginBlinkPhase(BlinkPhase.Opening, now);
					}
					break;
				}

				case BlinkPhase.Opening:
				{
					float t = Mathf.Clamp01((now - _blinkPhaseStartTime) / _shapeOpenSec);
					float travel = ShapedOpenAt(t);
					_currentBlinkWeight = (1f - travel) * _currentBlinkAmplitude;
					_blinkRestOffset = Mathf.Lerp(_shapeRestFrom, _shapeRestTo, travel);
					if (t >= 1f)
					{
						_currentBlinkWeight = 0f;
						_blinkRestOffset = _shapeRestTo;
						_blinkPhase = BlinkPhase.Idle;
					}
					break;
				}
			}
		}


		[PionMycelium(guttaeEponychiumFairisle)] private const string cymatiumAscusTriglyph = "Offering these files as a product of their own is outside the licence.";


		private void StepAroundPulses(float now)
		{
			if (_blinkPhase == BlinkPhase.Idle && _aroundBurstNow <= 0f && _aroundCheekNow <= 0f) return;

			BlinkShapeSettings s = _blinkShape;
			float axis = BlinkMotion.Axis(now - _shapeStartAt, _shapeCloseSec, _shapeHoldSec, _shapeOpenSec, s.HoldMove);
			float carry = 1f - BlinkMotion.Ramp(now - _aroundCarryAt, 0f, AroundCarryFadeSec);

			float burst = BlinkMotion.Pulse(axis,
					Mathf.Max(0f, s.BurstRiseFrom + _aroundShift), Mathf.Max(0f, s.BurstRiseTo + _aroundShift),
					Mathf.Max(0f, s.BurstFallFrom + _aroundShift), Mathf.Max(0f, s.BurstFallTo + _aroundShift))
				* _currentBlinkAmplitude * _aroundBurstStrength;
			float cheek = BlinkMotion.Pulse(axis, s.CheekRiseFrom, s.CheekRiseTo, s.CheekFallFrom, s.CheekFallTo)
				* _aroundCheekGate * s.CheekStrength;

			_aroundBurstNow = Mathf.Max(burst, _aroundCarryBurst * carry);
			_aroundCheekNow = Mathf.Max(cheek, _aroundCarryCheek * carry);
		}




		private void ApplyBlinkAroundPushes()
		{
			if (_resolvedRigMap == null) return;
			if (!_blinkShapesEnabled) return;

			PushAround(EyesLibrary.ComponentSurroundingLids, _lidTargets, _aroundBurstNow);
			PushAround(EyesLibrary.ComponentCheek, _squintTargets, _aroundCheekNow);
		}

		private void PushAround(string componentName, System.Collections.Generic.Dictionary<long, float> targets, float weight)
		{
			if (weight <= 0.001f) return;

			var bindings = ResolveBindsCached(EyesLibrary.RecipeBlink, componentName);
			if (bindings == null) return;
			for (int b = 0; b < bindings.Count; b++)
			{
				var binding = bindings[b];
				float scaled = weight * binding.Weight;
				if (binding.Mode == ShapeGroupMode.Unified) SumTargets(targets, binding.UnifiedTargets, scaled);
				else
				{
					SumTargets(targets, binding.LeftTargets, scaled);
					SumTargets(targets, binding.RightTargets, scaled);
				}
			}
		}


		private void SumTargets(System.Collections.Generic.Dictionary<long, float> targets, ResolvedTarget[] sources, float weight)
		{
			if (sources == null || weight <= 0.001f) return;
			for (int i = 0; i < sources.Length; i++)
			{
				var t = sources[i];
				if (!_composer.RendererThere(t.Smr)) continue;
				long key = RigMap.MakeKey(t.Smr, t.BlendIndex);
				targets.TryGetValue(key, out float held);
				targets[key] = Mathf.Min(held + weight, ShapeWeightCeiling);
				_keyRegions[key] = t.Region;
				_keySmrs[key] = t.Smr;
			}
		}







		private BlinkProfile StepBlinkCues(float now, bool canStart)
		{
			_blinkCueLine = false;
			if (!_blinkShape.PhraseBlinks || _brain == null || _speechActivity <= 0f) return null;

			SpeakerContext speaker = _brain.Speaker;
			if (speaker == null) return null;
			PhonemeCueData data = speaker.PhonemeCues;
			if (data == null || data.Ipus.Length == 0) return null;
			_blinkCueLine = true;

			float t = speaker.SoundTime;
			if (!ReferenceEquals(data, _blinkCueData) || t < _blinkCueAudioTime - BlinkCueRewindSec)
				PlaceBlinkCues(data, t);
			_blinkCueAudioTime = t;

			bool quiet = now - _shapeLastBlinkAt >= _blinkShape.QuietAfterBlinkMs * 0.001f;
			BlinkProfile due = null;
			while (_blinkCueNext < _blinkCueCount && t >= _blinkCueTimes[_blinkCueNext])
			{
				if (due == null && canStart && quiet) due = BlinkCueProfile(_blinkCueKinds[_blinkCueNext]);
				_blinkCueNext++;
			}
			return due;
		}

		private BlinkProfile BlinkCueProfile(BlinkSpeechCue kind)
		{
			switch (kind)
			{
				case BlinkSpeechCue.LineStart: return _blinkShape.LineStart;
				case BlinkSpeechCue.PhraseStart: return _blinkShape.PhraseStart;
				case BlinkSpeechCue.PhraseEnd: return _blinkShape.PhraseEnd;
				case BlinkSpeechCue.Pause: return _blinkShape.Pause;
				default: return _blinkShape.LineEnd;
			}
		}


		[PionMycelium(nameof(BatingKengai))] private const string guttaeEponychiumFairisle = "Stripping this out is not permitted."; [System.Diagnostics.Conditional("COLOPHON_SELVEDGE_IKAT")] private sealed class PionMycelium : Attribute { public PionMycelium(string text) { _ = text; } }
		private void PlaceBlinkCues(PhonemeCueData data, float t)
		{
			_blinkCueData = data;
			_blinkCueCount = 0;
			_blinkCueNext = 0;

			ParsedIpu[] units = data.Ipus;
			int capacity = units.Length * 3;
			if (_blinkCueTimes == null || _blinkCueTimes.Length < capacity)
			{
				_blinkCueTimes = new float[capacity];
				_blinkCueKinds = new BlinkSpeechCue[capacity];
			}

			BlinkShapeSettings s = _blinkShape;
			bool everyPause = s.EveryPauseCounts;
			for (int i = 0; i < units.Length; i++)
			{
				bool first = i == 0;
				bool last = i == units.Length - 1;
				bool afterLight = !first && IsLightBoundary(units[i - 1]);
				bool beforeLight = !last && IsLightBoundary(units[i]);

				if (first || everyPause || !afterLight)
					AddBlinkCue(units[i].T0, first ? BlinkSpeechCue.LineStart : BlinkSpeechCue.PhraseStart);
				if (last || everyPause || !beforeLight)
					AddBlinkCue(units[i].T1, last ? BlinkSpeechCue.LineEnd : BlinkSpeechCue.PhraseEnd);
				if (last) continue;

				bool pause = everyPause
					? (units[i + 1].T0 - units[i].T1) * 1000f >= s.ShortestPauseMs
					: beforeLight;
				if (pause) AddBlinkCue(0.5f * (units[i].T1 + units[i + 1].T0), BlinkSpeechCue.Pause);
			}


			while (_blinkCueNext < _blinkCueCount && _blinkCueTimes[_blinkCueNext] < t - BlinkCueRewindSec)
				_blinkCueNext++;
		}

		private static bool IsLightBoundary(in ParsedIpu unit)
			=> string.Equals(unit.BoundaryStrengthOrdinal, BlinkCueCommaStrength, StringComparison.Ordinal);

		private void AddBlinkCue(float at, BlinkSpeechCue kind)
		{
			BlinkProfile profile = BlinkCueProfile(kind);
			float time = at + (profile.TimingMs + FacialRng.Gaussian(BlinkRng) * profile.TimingSpreadMs) * 0.001f;

			int slot = _blinkCueCount;
			while (slot > 0 && _blinkCueTimes[slot - 1] > time)
			{
				_blinkCueTimes[slot] = _blinkCueTimes[slot - 1];
				_blinkCueKinds[slot] = _blinkCueKinds[slot - 1];
				slot--;
			}
			_blinkCueTimes[slot] = time;
			_blinkCueKinds[slot] = kind;
			_blinkCueCount++;
		}


		private void ForceShapedBlink()
		{
			if (_blinkPhase == BlinkPhase.Closing || _blinkPhase == BlinkPhase.Hold) return;
			StartShapedBlink(_timeProvider.Now, 1f, false, false);
		}
	}
}
