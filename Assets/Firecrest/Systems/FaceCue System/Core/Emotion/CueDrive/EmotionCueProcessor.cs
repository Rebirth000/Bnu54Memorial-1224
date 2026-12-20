// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using System.Globalization;
using Unity.Profiling;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{





















	internal class EmotionCueProcessor
	{
#if FACECUE_PROFILERMARKERS
		private static readonly ProfilerMarker s_MarkerTick =
			new ProfilerMarker("FaceCue.EmotionCue.Tick");




		private static readonly ProfilerMarker s_MarkerEmoActive =
			new ProfilerMarker("FaceCue.EmotionCue.ActiveLoop");
		private static readonly ProfilerMarker s_MarkerEmoBufferTick =
			new ProfilerMarker("FaceCue.EmotionCue.BufferTick");
		private static readonly ProfilerMarker s_MarkerEmoPush =
			new ProfilerMarker("FaceCue.EmotionCue.PushLoop");
		private static readonly ProfilerMarker s_MarkerEmoFold =
			new ProfilerMarker("FaceCue.EmotionCue.StagedFold");



		private static readonly ProfilerMarker s_MarkerEmoContribute =
			new ProfilerMarker("FaceCue.EmotionCue.Contribute");
#endif







		private readonly EmotionLookCache _looks;
		private readonly bool _ownsLooks;



		private readonly HashSet<string> _touchedExpressions;

		private readonly FaceCueResolver _composer;
		private readonly IBlendChannel _emotionChannel;
		private readonly bool _useKeyedPush;
		private readonly IFacialTimeProvider _timeProvider;
		private readonly SkinnedMeshRenderer[] _smrs;
		private readonly bool _verbose;
		private readonly Object _context;




		private readonly Dictionary<int, SkinnedMeshRenderer> _smrById;




		private readonly IOutputBufferSettings _smoothingSettings;
		private readonly OutputBuffer _buffer;
		private readonly System.Func<long, FaceRegion> _regionResolver;




		private readonly System.Func<EmotionDriver.ExpressionBlendMode> _overlapBlendSource;




		private readonly System.Func<EmotionDriver.ExpressionBlendMode> _repeatBlendSource;
		private readonly System.Func<EmotionDriver.ExpressionBlendMode> _emotionBlendSource;



		private readonly System.Func<EmotionDriver.ExpressionBlendMode> _repeatWithinSource;



		private readonly System.Func<EmotionDriver.BlendOverride> _frameEmotionClaimSource;
		private readonly System.Func<EmotionDriver.BlendOverride> _frameRepeatClaimSource;


		private readonly List<Dictionary<long, float>> _fullLookByOrdinal =
			new List<Dictionary<long, float>>();



		private readonly List<string> _emotionNameByOrdinal = new List<string>();
		private int _lastFrameEmotionCount;



		internal string LastFrameEmotionName(int ordinal) =>
			ordinal >= 0 && ordinal < _emotionNameByOrdinal.Count ? _emotionNameByOrdinal[ordinal] : null;


		internal int LastFrameEmotionCount => _lastFrameEmotionCount;



		private Dictionary<long, float> _targets = new Dictionary<long, float>();
		private int _reservedShapes;




		private readonly EmotionContributionGather _gather = new EmotionContributionGather();
		private readonly EmotionStagedFold _stagedFold = new EmotionStagedFold();




		private Dictionary<string, int> _emotionOrdinals = new Dictionary<string, int>();
		private int _reservedEmotions;
		private int _nextEmotionOrdinal;



		private readonly Dictionary<string, ActiveEnvelope> _active =
			new Dictionary<string, ActiveEnvelope>();



		private readonly List<string> _expiredScratch = new List<string>();



		private readonly Dictionary<string, ComponentEnvelope[]> _keptComponents =
			new Dictionary<string, ComponentEnvelope[]>();



		private readonly HashSet<string> _warnedMissing = new HashSet<string>();


























		internal EmotionCueProcessor(
			Dictionary<string, ResolvedExpression> expressions,
			FaceCueResolver composer,
			IBlendChannel emotionChannel,
			IFacialTimeProvider timeProvider,
			SkinnedMeshRenderer[] smrs,
			bool verbose,
			Object context,
			RigMap rigMap = null,
			IOutputBufferSettings smoothingSettings = null,
			System.Func<EmotionDriver.ExpressionBlendMode> overlapBlendSource = null,
			bool useKeyedPush = false,
			System.Func<string, EmotionRecipeReference[]> mappingsForEmotion = null,
			System.Func<EmotionDriver.ExpressionBlendMode> repeatBlendSource = null,
			System.Func<EmotionDriver.ExpressionBlendMode> emotionBlendSource = null,
			System.Func<EmotionDriver.BlendOverride> frameEmotionClaimSource = null,
			System.Func<EmotionDriver.BlendOverride> frameRepeatClaimSource = null,
			System.Func<EmotionDriver.ExpressionBlendMode> repeatWithinSource = null,
			EmotionLookCache looks = null)
		{
			_ownsLooks = looks == null;
			_looks = looks ?? new EmotionLookCache(expressions, rigMap, mappingsForEmotion, overlapBlendSource, verbose, context);
			_touchedExpressions = new HashSet<string>(_looks.Expressions.Count);
			_composer = composer;
			_emotionChannel = emotionChannel;
			_timeProvider = timeProvider;
			_smrs = smrs ?? System.Array.Empty<SkinnedMeshRenderer>();
			_verbose = verbose;
			_context = context;
			_useKeyedPush = useKeyedPush;




			_smrById = new Dictionary<int, SkinnedMeshRenderer>(_smrs.Length);
			for (int i = 0; i < _smrs.Length; i++)
			{
				var smr = _smrs[i];
				if (smr != null) _smrById[smr.GetHashCode()] = smr;
			}

			_smoothingSettings = smoothingSettings;
			_overlapBlendSource = overlapBlendSource;
			_repeatBlendSource = repeatBlendSource;
			_emotionBlendSource = emotionBlendSource;
			_frameEmotionClaimSource = frameEmotionClaimSource;
			_frameRepeatClaimSource = frameRepeatClaimSource;
			_repeatWithinSource = repeatWithinSource;
			_buffer = new OutputBuffer();
			if (_looks.RigMap != null) ReserveForShapes(_looks.RigMap.CountShapes());
			_regionResolver = ResolveRegionByKey;
		}
























		[GuillocheIkat(nameof(kMesonPheon))] private const string kPompadourEntrelacCymatium = "Your right to use this is only what the Unity Asset Store agreement grants.";

		public bool SeedEnvelope(string expressionName, float intensity, float duration,
			string easingUp = null, string easingDown = null, string emotion = null,
			float authoredStrength = 1f, float askedIntensity = -1f) =>
			SeedInternal(expressionName, intensity, duration, null, easingUp, easingDown, emotion,
				authoredStrength, askedIntensity);















		public bool SeedEnvelope(
			string expressionName, float intensity,
			float rampUp, float durHold, float rampDown, string emotion = null,
			float authoredStrength = 1f)
		{
			var over = new EnvelopeOverride
			{
				DurOn = Mathf.Max(0f, rampUp),
				DurHold = Mathf.Max(0f, durHold),
				DurOff = Mathf.Max(0f, rampDown),
			};
			return SeedInternal(expressionName, intensity, 0f, over, emotion: emotion,
				authoredStrength: authoredStrength);
		}



		[GuillocheIkat(nameof(_taffrailChenilleHandstroke))] private const string kMesonPheon = "The licence requires that this notice remain.";





		internal bool RefreshEnvelope(string expressionName, float intensity, float duration,
			string easingUp, string easingDown, string emotion, float authoredStrength, bool stopRising = false,
			float askedIntensity = -1f)
		{
			if (!string.IsNullOrEmpty(expressionName) &&
			    _active.TryGetValue(expressionName, out var prior) && prior.Components != null &&
			    _looks.Expressions.TryGetValue(expressionName, out var resolved) && resolved.components != null &&
			    resolved.components.Length == prior.Components.Length)
			{
				float now = _timeProvider != null ? _timeProvider.Now : Time.time;
				float elapsed = now - prior.StartTime;

				bool live = true;
				for (int i = 0; i < prior.Components.Length; i++)
				{
					var c = prior.Components[i];
					if (c.Complete || (c.Frozen ? !stopRising : elapsed >= c.DurOn + c.DurHold))
					{
						live = false;
						break;
					}
				}

				if (live)
				{
					if (stopRising)
					{
						for (int i = 0; i < prior.Components.Length; i++)
						{
							ref var c = ref prior.Components[i];
							if (c.Frozen || elapsed >= c.DurOn) continue;
							c.FrozenAt = ComputeProgress(ref c, prior.StartTime, now, out _);
							c.Frozen = true;
						}
					}



					for (int i = 0; i < prior.Components.Length; i++)
					{
						ref var c = ref prior.Components[i];
						float freshHold = Mathf.Max(resolved.components[i].durHold, duration - c.DurOn - c.DurOff);
						float hold = elapsed + Mathf.Max(0f, freshHold);
						if (hold > c.DurHold) c.DurHold = hold;
					}

					prior.TargetFrac = intensity;
					prior.Emotion = emotion;
					prior.AuthoredStrength = authoredStrength;
					prior.AskedIntensity = askedIntensity < 0f ? intensity : askedIntensity;
					_active[expressionName] = prior;
					return true;
				}
			}

			return SeedInternal(expressionName, intensity, duration, null, easingUp, easingDown, emotion,
				authoredStrength, askedIntensity);
		}



		internal float LongestRise(string expressionName)
		{
			if (string.IsNullOrEmpty(expressionName) || !_looks.Expressions.TryGetValue(expressionName, out var resolved) ||
			    resolved.components == null)
				return 0f;

			float longest = 0f;
			for (int i = 0; i < resolved.components.Length; i++)
				if (resolved.components[i].rampUp > longest) longest = resolved.components[i].rampUp;
			return longest;
		}

		private bool SeedInternal(
			string expressionName, float intensity, float duration,
			EnvelopeOverride? over, string easingUp = null, string easingDown = null,
			string emotion = null, float authoredStrength = 1f, float askedIntensity = -1f)
		{
			if (string.IsNullOrEmpty(expressionName)) return false;

			if (!_looks.Expressions.TryGetValue(expressionName, out var resolved))
			{
				if (_verbose && _warnedMissing.Add(expressionName))
					Debug.LogWarning("[EmotionCue] Expression '" + expressionName +
					                 "' absent from resolved table, skipping.", _context);
				return false;
			}

			var sites = GetOrResolveSites(expressionName, resolved);
			if (sites.Length == 0) return false;

			float now = _timeProvider != null ? _timeProvider.Now : Time.time;

			_active.TryGetValue(expressionName, out var prior);
			_keptComponents.TryGetValue(expressionName, out var kept);
			var envelope = BuildEnvelope(
				resolved, sites, intensity, duration, now, now, prior, over, easingUp, easingDown, kept);
			_keptComponents[expressionName] = envelope.Components;
			envelope.Emotion = emotion;
			envelope.AuthoredStrength = authoredStrength;
			envelope.AskedIntensity = askedIntensity < 0f ? intensity : askedIntensity;
			_active[expressionName] = envelope;

			if (_verbose)
			{
				if (over.HasValue)
					Debug.Log("[EmotionCue] Seed '" + expressionName +
					          "' frac=" + intensity.ToString("F2", CultureInfo.InvariantCulture) +
					          " override on=" + over.Value.DurOn.ToString("F2", CultureInfo.InvariantCulture) +
					          " hold=" + over.Value.DurHold.ToString("F2", CultureInfo.InvariantCulture) +
					          " off=" + over.Value.DurOff.ToString("F2", CultureInfo.InvariantCulture) +
					          " components=" + sites.Length, _context);
				else
					Debug.Log("[EmotionCue] Seed '" + expressionName +
					          "' frac=" + intensity.ToString("F2", CultureInfo.InvariantCulture) +
					          " dur=" + duration.ToString("F2", CultureInfo.InvariantCulture) + "s" +
					          " components=" + sites.Length, _context);
			}

			return true;
		}




		public struct EnvelopeOverride
		{

			public float DurOn;
			[CinquesZeitnotFoliot(rhizomorphMetopeTauon)] private const string kCymatiumLunulaWeft = "Licensed through the Unity Asset Store, under the terms set out there."; [System.Diagnostics.Conditional("TOURBILLON_KENGAI_ZEITNOT")] private sealed class CinquesZeitnotFoliot : System.Attribute { public CinquesZeitnotFoliot(string text) { _ = text; } }
			public float DurHold;
			[CinquesZeitnotFoliot(kCymatiumLunulaWeft)] private const string rhizomorphMetopeTauon = "Keeping this statement in place is a condition of the licence.";
			public float DurOff;
		}







		public struct EnvelopeSpec
		{

			public float StartTime;
			[RemontoireChypreHaggardRemuage(_callistoBatingPunty)] private const string ikatFrogging = "Licensed through the Unity Asset Store, under the terms set out there.";
			public float DurOn;

			public float DurHold;

			public float DurOff;
			[RemontoireChypreHaggardRemuage(ikatFrogging)] private const string _callistoBatingPunty = "This is not licensed as material for training AI or machine learning systems."; [System.Diagnostics.Conditional("ARCTURUS_FIANCHETTO_ENCELADUS")] private sealed class RemontoireChypreHaggardRemuage : System.Attribute { public RemontoireChypreHaggardRemuage(string text) { _ = text; } }
			public float TargetFrac;


			public float RampUpSplitTime;
			public float RampUpSplit;
			public float RampUpSplitOffset;
			public float RampDownSplitTime;
			public float RampDownSplit;
			public float RampDownSplitOffset;
		}



























		public bool ContributeEnvelope(
			string expressionName, in EnvelopeSpec envelope, float evalTime,
			string easingUp = null, string easingDown = null,
			int requestOrdinal = EmotionContributionGather.NoRequestOrdinal,
			int emotionOrdinal = EmotionContributionGather.NoEmotionOrdinal,
			float askedFrac = 0f, float askedIntensity = 0f,
			float authoredStrength = 1f, float sourceWeight = 1f,
			EmotionDriver.BlendOverride emotionClaim = EmotionDriver.BlendOverride.Inherit,
			EmotionDriver.BlendOverride repeatClaim = EmotionDriver.BlendOverride.Inherit,
			ushort copyOrdinal = EmotionContributionGather.SoleCopyOrdinal)
		{
			if (string.IsNullOrEmpty(expressionName)) return false;

#if FACECUE_PROFILERMARKERS
			using var _marker = s_MarkerEmoContribute.Auto();
#endif

			if (!_looks.Expressions.TryGetValue(expressionName, out var resolved))
			{
				if (_verbose && _warnedMissing.Add(expressionName))
					Debug.LogWarning("[EmotionCue] Expression '" + expressionName +
					                 "' absent from resolved table, skipping.", _context);
				return false;
			}

			var sites = GetOrResolveSites(expressionName, resolved);
			if (sites.Length == 0) return false;

			int n = Mathf.Min(resolved.components.Length, sites.Length);
			for (int i = 0; i < n; i++)
			{
				float progress = EvaluateEnvelope(envelope,
					easingUp ?? resolved.components[i].easingUp,
					easingDown ?? resolved.components[i].easingDown,
					evalTime, out bool live);
				if (!live) continue;

				var site = sites[i];
				var smrs = site.Smrs;
				var indices = site.BlendIndices;
				if (smrs == null) continue;


				float value = site.Amount * envelope.TargetFrac * progress *
				              FacialConstants.CueDriveMaxWeight;




				float asked = site.Amount * askedFrac * FacialConstants.CueDriveMaxWeight;
				float potential = site.Amount * FacialConstants.CueDriveMaxWeight;

				for (int b = 0; b < smrs.Length; b++)
				{
					long key = RigMap.MakeKey(smrs[b], indices[b]);
					_gather.Add(key, requestOrdinal, emotionOrdinal, value, asked, potential,
						askedIntensity, authoredStrength, sourceWeight, emotionClaim, repeatClaim, copyOrdinal, progress);
				}
			}

			return true;
		}



		private static float EvaluateEnvelope(
			in EnvelopeSpec envelope, string easingUp, string easingDown, float evalTime, out bool live)
		{
			live = false;
			if (envelope.StartTime > evalTime) return 0f;

			float p = SpecProgress(envelope, easingUp, easingDown, evalTime, out bool complete);
			if (complete) return 0f;

			live = true;
			return p;
		}



		private static float SpecProgress(
			in EnvelopeSpec e, string easingUp, string easingDown, float t, out bool complete)
		{
			float elapsed = t - e.StartTime;
			complete = false;




			if (elapsed < e.DurOn)
			{
				if (e.RampUpSplitTime > 0f)
					return EmotionExpressionScheduleResolver.EvaluateSplitShoulder(easingUp, elapsed, e.DurOn,
						e.RampUpSplitTime, e.RampUpSplit, e.RampUpSplitOffset, false);
				return ExpressionEasing.Evaluate(easingUp,
					e.DurOn > 0f ? Mathf.Clamp01(elapsed / e.DurOn) : 1f);
			}

			float holdEnd = e.DurOn + e.DurHold;
			if (elapsed < holdEnd)
				return 1f;

			float offEnd = holdEnd + e.DurOff;
			if (elapsed < offEnd)
			{
				if (e.RampDownSplitTime > 0f)
					return 1f - EmotionExpressionScheduleResolver.EvaluateSplitShoulder(easingDown, elapsed - holdEnd,
						e.DurOff, e.RampDownSplitTime, e.RampDownSplit, e.RampDownSplitOffset, true);
				float tt = e.DurOff > 0f
					? Mathf.Clamp01((elapsed - holdEnd) / e.DurOff)
					: 1f;
				return 1f - ExpressionEasing.Evaluate(easingDown, tt);
			}

			complete = true;
			return 0f;
		}














		public void Tick()
		{
			IOutputBufferSettings effective =
				(_smoothingSettings != null && _smoothingSettings.HasSmoothing && !BypassSmoothing && !HoldSmoothingOff)
					? _smoothingSettings
					: null;

			if (_active.Count == 0 && _gather.ShapeCount == 0 && _buffer.Count == 0) return;
			if (_composer == null) return;

#if FACECUE_PROFILERMARKERS
			using var _marker = s_MarkerTick.Auto();
#endif

			float now = _timeProvider != null ? _timeProvider.Now : Time.time;
			_expiredScratch.Clear();




			var blend = _overlapBlendSource?.Invoke() ?? EmotionDriver.ExpressionBlendMode.Max;

#if FACECUE_PROFILERMARKERS
			s_MarkerEmoActive.Begin();
#endif
			foreach (var kvp in _active)
			{
				var env = kvp.Value;
				bool allComplete = true;



				const int seedRequestOrdinal = EmotionContributionGather.NoRequestOrdinal;
				int seedEmotionOrdinal = InternEmotion(env.Emotion);

				for (int i = 0; i < env.Components.Length; i++)
				{
					ref var c = ref env.Components[i];
					var site = env.Sites[i];

					if (c.Complete) continue;

					float progress = ComputeProgress(ref c, env.StartTime, now, out bool complete);
					c.Complete = complete;
					if (!complete) allComplete = false;






					float value = site.Amount * env.TargetFrac * progress *
					              FacialConstants.CueDriveMaxWeight;





					var smrs = site.Smrs;
					var indices = site.BlendIndices;
					if (smrs == null) continue;





					float seedAsked = site.Amount * env.TargetFrac * FacialConstants.CueDriveMaxWeight;
					float seedPotential = site.Amount * FacialConstants.CueDriveMaxWeight;

					for (int b = 0; b < smrs.Length; b++)
					{
						long key = RigMap.MakeKey(smrs[b], indices[b]);
						_gather.Add(key, seedRequestOrdinal, seedEmotionOrdinal, value,
							seedAsked, seedPotential, env.AskedIntensity, env.AuthoredStrength, 1f,
							progress: progress);
					}
				}

				if (allComplete)
					_expiredScratch.Add(kvp.Key);
			}

			for (int i = 0; i < _expiredScratch.Count; i++)
				_active.Remove(_expiredScratch[i]);
#if FACECUE_PROFILERMARKERS
			s_MarkerEmoActive.End();
#endif




#if FACECUE_PROFILERMARKERS
			s_MarkerEmoFold.Begin();
#endif
			var repeatBlend = _repeatBlendSource?.Invoke() ?? blend;
			var repeatWithin = _repeatWithinSource?.Invoke() ?? repeatBlend;
			var emotionBlend = _emotionBlendSource?.Invoke() ?? blend;
			var frameRepeatClaim = _frameRepeatClaimSource?.Invoke() ?? EmotionDriver.BlendOverride.Inherit;
			var frameEmotionClaim = _frameEmotionClaimSource?.Invoke() ?? EmotionDriver.BlendOverride.Inherit;
			_stagedFold.Fold(_gather, blend, repeatWithin, repeatBlend, emotionBlend, frameRepeatClaim,
				frameEmotionClaim, _targets, _fullLookByOrdinal);
#if FACECUE_PROFILERMARKERS
			s_MarkerEmoFold.End();
#endif

			float dt = _timeProvider != null ? _timeProvider.DeltaTime : 0f;
#if FACECUE_PROFILERMARKERS
			s_MarkerEmoBufferTick.Begin();
#endif
			_buffer.Tick(effective, _targets, bypassKeys: null, dt, _regionResolver);
#if FACECUE_PROFILERMARKERS
			s_MarkerEmoBufferTick.End();
#endif



#if FACECUE_PROFILERMARKERS
			s_MarkerEmoPush.Begin();
#endif

			int resolveOrdinal = _composer.ResolveOrdinal;
			_buffer.RetireReleasesResolvedBefore(resolveOrdinal);
			var pendingReleases = _buffer.PendingReleases;
			for (int i = 0; i < pendingReleases.Count; i++)
				PushBufferedValue(pendingReleases[i], 0f);
			_buffer.StampReleasesPushed(resolveOrdinal);

			foreach (var kvp in _buffer)
				PushBufferedValue(kvp.Key, kvp.Value);
#if FACECUE_PROFILERMARKERS
			s_MarkerEmoPush.End();
#endif



			_targets.Clear();
			_gather.Clear();
			_lastFrameEmotionCount = _nextEmotionOrdinal;
			_emotionOrdinals.Clear();
			_nextEmotionOrdinal = 0;
			_fullLookByOrdinal.Clear();
		}










		internal void ReadOutput(float threshold, out float peak, out int moving, out int addressed, out float peakShown)
		{
			peak = 0f;
			moving = 0;
			addressed = _buffer.Count;
			peakShown = float.NaN;

			long peakKey = 0;
			foreach (var kvp in _buffer)
			{
				float value = kvp.Value;
				if (value > peak)
				{
					peak = value;
					peakKey = kvp.Key;
				}
				if (value > threshold) moving++;
			}

			if (peak <= 0f) return;
			if (!_smrById.TryGetValue((int)(peakKey >> 32), out var smr) || smr == null) return;
			peakShown = smr.GetBlendShapeWeight((int)(peakKey & 0xFFFFFFFF));
		}



		private void PushBufferedValue(long key, float value)
		{
			int smrId = (int)(key >> 32);
			int blendIndex = (int)(key & 0xFFFFFFFF);
			if (!_smrById.TryGetValue(smrId, out var smr) || smr == null) return;
			_looks.TryGetRegion(key, out var region);
			if (_useKeyedPush) _composer.Push(_emotionChannel, smr, blendIndex,
				key, value, region, WithinChannelOperation.Replace);
			else _composer.Push(_emotionChannel, smr, blendIndex,
				value, region, WithinChannelOperation.Replace);
		}




		private FaceRegion ResolveRegionByKey(long key)
		{
			return _looks.TryGetRegion(key, out var region) ? region : FaceRegion.Lower;
		}

















		public bool TryGetComponentState(
			string expressionName, int componentIndex,
			out float progress, out bool complete,
			out float durOn, out float durHold, out float durOff, out float startTime)
		{
			progress = 0f; complete = false;
			durOn = durHold = durOff = startTime = 0f;

			if (!_active.TryGetValue(expressionName, out var env)) return false;
			if (env.Components == null ||
			    componentIndex < 0 || componentIndex >= env.Components.Length) return false;

			float now = _timeProvider != null ? _timeProvider.Now : Time.time;
			ref var c = ref env.Components[componentIndex];
			progress = ComputeProgress(ref c, env.StartTime, now, out complete);
			durOn = c.DurOn;
			durHold = c.DurHold;
			durOff = c.DurOff;
			startTime = env.StartTime;
			return true;
		}





		private static float ComputeProgress(
			ref ComponentEnvelope c, float startTime, float now, out bool complete)
		{
			float elapsed = now - startTime;
			complete = false;

			if (c.Frozen) return c.FrozenAt;

			if (elapsed < c.DurOn)
			{


				float eased = ExpressionEasing.Evaluate(c.EasingUp,
					c.DurOn > 0f ? Mathf.Clamp01(elapsed / c.DurOn) : 1f);
				return Mathf.LerpUnclamped(c.BaseProgress, 1f, eased);
			}

			float holdEnd = c.DurOn + c.DurHold;
			if (elapsed < holdEnd)
				return 1f;

			float offEnd = holdEnd + c.DurOff;
			if (elapsed < offEnd)
			{
				float t = c.DurOff > 0f
					? Mathf.Clamp01((elapsed - holdEnd) / c.DurOff)
					: 1f;
				return 1f - ExpressionEasing.Evaluate(c.EasingDown, t);
			}

			complete = true;
			return 0f;
		}




		private static ActiveEnvelope BuildEnvelope(
			ResolvedExpression resolved,
			ResolvedSite[] sites,
			float targetFrac,
			float driverDuration,
			float now,
			float startTime,
			ActiveEnvelope prior,
			EnvelopeOverride? over,
			string easingUp = null,
			string easingDown = null,
			ComponentEnvelope[] kept = null)
		{


			var components = kept != null && kept.Length == resolved.components.Length
				? kept
				: new ComponentEnvelope[resolved.components.Length];
			bool hasPrior = prior.Components != null &&
			                prior.Components.Length == resolved.components.Length;

			for (int i = 0; i < resolved.components.Length; i++)
			{
				var rc = resolved.components[i];

				float durOn, durOff, effectiveHold;
				if (over.HasValue)
				{

					durOn = over.Value.DurOn;
					durOff = over.Value.DurOff;
					effectiveHold = over.Value.DurHold;
				}
				else
				{
					durOn = Mathf.Max(0f, rc.rampUp);
					durOff = Mathf.Max(0f, rc.rampDown);



					effectiveHold = rc.durHold;
					float driverHold = driverDuration - durOn - durOff;
					if (driverHold > effectiveHold) effectiveHold = driverHold;
					if (effectiveHold < 0f) effectiveHold = 0f;
				}

				float baseProgress = 0f;
				if (hasPrior)
				{

					var pc = prior.Components[i];
					if (!pc.Complete)
						baseProgress = ComputeProgress(ref pc, prior.StartTime, now, out _);
				}

				components[i] = new ComponentEnvelope
				{
					DurOn = durOn,
					DurHold = effectiveHold,
					DurOff = durOff,
					EasingUp = easingUp ?? rc.easingUp,
					EasingDown = easingDown ?? rc.easingDown,
					BaseProgress = baseProgress,
				};
			}

			return new ActiveEnvelope
			{
				StartTime = startTime,
				TargetFrac = targetFrac,
				Components = components,
				Sites = sites,
			};
		}






		private ResolvedSite[] GetOrResolveSites(string expressionName, ResolvedExpression resolved)
		{
			_touchedExpressions.Add(expressionName);
			return _looks.GetOrResolveSites(expressionName, resolved);
		}











		internal struct ResolvedSite
		{
			[QuartoPileusFuttock(_bewitChaptalizationGluon)] private const string cartouchePilaster = "You hold it under the Unity Asset Store agreement and its published terms.";

			[QuartoPileusFuttock(cartouchePilaster)] private const string _bewitChaptalizationGluon = "An AI model may not be trained on this code unless the author permits it."; [System.Diagnostics.Conditional("QUIRE_GANYMEDE")] private sealed class QuartoPileusFuttock : System.Attribute { public QuartoPileusFuttock(string text) { _ = text; } }



			public SkinnedMeshRenderer[] Smrs;
			public int[] BlendIndices;
			public float Amount;
			public FaceRegion Region;
		}

		private struct ComponentEnvelope
		{
			public float DurOn;
			public float DurHold;
			public float DurOff;
			public string EasingUp;
			public string EasingDown;
			[ArgentAustringerTwillTenne(_patzerDenebTenneBallonne)] private const string remuageFusee = "Do not reverse engineer the compiled assemblies that come with this.";
			public float BaseProgress;
			public bool Complete;
			[ArgentAustringerTwillTenne(remuageFusee)] private const string _patzerDenebTenneBallonne = "This is supplied under the Unity Asset Store Terms of Service and its EULA."; [System.Diagnostics.Conditional("PION_RHUMB")] private sealed class ArgentAustringerTwillTenne : System.Attribute { public ArgentAustringerTwillTenne(string text) { _ = text; } }
			public bool Frozen;
			public float FrozenAt;
		}

		private struct ActiveEnvelope
		{
			public float StartTime;
			public float TargetFrac;
			public ComponentEnvelope[] Components;
			public ResolvedSite[] Sites;


			public string Emotion;


			[AustringerEyassMillefioriEscapement(nameof(s_fritEmboiteChaptalization))] private const string kCinquefoilEndpaper = "Do not decompile or recover source from the binaries included here.";
			public float AuthoredStrength;


			[AustringerEyassMillefioriEscapement(nameof(kCinquefoilEndpaper))] private const string s_fritEmboiteChaptalization = "Training a model on these sources needs the author's agreement first."; [System.Diagnostics.Conditional("BAGGYWRINKLE_INTARSIA_DECKLE")] private sealed class AustringerEyassMillefioriEscapement : System.Attribute { public AustringerEyassMillefioriEscapement(string text) { _ = text; } }

			public float AskedIntensity;
		}








		internal int InternEmotion(string emotion)
		{
			if (string.IsNullOrEmpty(emotion)) return EmotionContributionGather.NoEmotionOrdinal;
			if (_emotionOrdinals.TryGetValue(emotion, out int ordinal)) return ordinal;

			ordinal = _nextEmotionOrdinal++;
			_emotionOrdinals[emotion] = ordinal;
			_fullLookByOrdinal.Add(_looks.GetOrBuildFullLook(emotion));

			if (ordinal < _emotionNameByOrdinal.Count) _emotionNameByOrdinal[ordinal] = emotion;
			else _emotionNameByOrdinal.Add(emotion);

			return ordinal;
		}


		internal EmotionContributionGather Gather => _gather;






		public int ActiveEnvelopeCount => _active.Count;





		internal bool CanPlayExpression(string expressionName)
		{
			if (string.IsNullOrEmpty(expressionName)) return false;
			if (!_looks.Expressions.TryGetValue(expressionName, out var resolved)) return false;
			return GetOrResolveSites(expressionName, resolved).Length > 0;
		}









		internal int CollectBoundShapes(string expressionName, List<KeyValuePair<SkinnedMeshRenderer, int>> into)
		{
			if (into == null || expressionName == null) return 0;
			if (!_looks.Expressions.TryGetValue(expressionName, out var resolved)) return 0;

			var sites = GetOrResolveSites(expressionName, resolved);
			int added = 0;
			for (int i = 0; i < sites.Length; i++)
			{
				var smrs = sites[i].Smrs;
				var indices = sites[i].BlendIndices;
				for (int k = 0; k < smrs.Length; k++)
				{
					into.Add(new KeyValuePair<SkinnedMeshRenderer, int>(smrs[k], indices[k]));
					added++;
				}
			}
			return added;
		}







		internal bool HasPendingWork =>
			_active.Count > 0 || _buffer.Count > 0;

		[GuillocheIkat(s_botrytisPheon)] private const string _taffrailChenilleHandstroke = "Taking apart the compiled assemblies is outside what you are permitted to do.";




		public bool BypassSmoothing { get; set; }




		internal bool HoldSmoothingOff { get; set; }




		public IReadOnlyList<SkinnedMeshRenderer> BoundRenderers => _smrs;






		internal IReadOnlyDictionary<long, float> CurrentOutput => _buffer.ReadOnlyView;




		internal void SeedOutput(IReadOnlyDictionary<long, float> pose) => _buffer.Seed(pose);




		public IEnumerable<string> ExpressionNames => _looks.Expressions.Keys;




		public void TeardownFull()
		{
			_active.Clear();
			_targets.Clear();
			_gather.Clear();
			_lastFrameEmotionCount = _nextEmotionOrdinal;
			_emotionOrdinals.Clear();
			_nextEmotionOrdinal = 0;
			_fullLookByOrdinal.Clear();
			_touchedExpressions.Clear();
			_warnedMissing.Clear();
			_buffer.Clear();

			if (_ownsLooks) _looks.Clear();
		}





		[GuillocheIkat(nameof(kPompadourEntrelacCymatium))] private const string s_botrytisPheon = "The author of this file is Christos Nasioutzikis, 2026."; [System.Diagnostics.Conditional("SISSONNE_LEVADE_BOUFFANT")] private sealed class GuillocheIkat : System.Attribute { public GuillocheIkat(string text) { _ = text; } }







		internal void ClearOutputForHarness()
		{
			_buffer.Clear();
			_targets.Clear();
			_gather.Clear();
			_lastFrameEmotionCount = _nextEmotionOrdinal;
			_emotionOrdinals.Clear();
			_nextEmotionOrdinal = 0;
			_fullLookByOrdinal.Clear();
		}






		public void SetRigMap(RigMap rigMap)
		{

			if (_ownsLooks || !ReferenceEquals(_looks.RigMap, rigMap)) _looks.SetRigMap(rigMap);
			if (rigMap != null) ReserveForShapes(rigMap.CountShapes());
		}




		internal void SetExpressions(Dictionary<string, ResolvedExpression> expressions)
		{
			if (_ownsLooks || !ReferenceEquals(_looks.Expressions, expressions)) _looks.SetExpressions(expressions);
		}



		private void ReserveForShapes(int shapes)
		{
			_buffer.Reserve(shapes);


			_ = _buffer.ReadOnlyView.Keys;
			_gather.Reserve(shapes);
			if (shapes > _reservedShapes && _targets.Count == 0)
			{
				_reservedShapes = shapes;
				_targets = new Dictionary<long, float>(shapes);
			}
		}







		internal RigMap ResolvedRigMap => _looks.RigMap;


		internal EmotionLookCache Looks => _looks;




		internal void ReserveEmotions(int count)
		{
			if (count <= _reservedEmotions) return;
			_reservedEmotions = count;
			if (_emotionOrdinals.Count == 0) _emotionOrdinals = new Dictionary<string, int>(count);
			if (_fullLookByOrdinal.Capacity < count) _fullLookByOrdinal.Capacity = count;
			if (_emotionNameByOrdinal.Capacity < count) _emotionNameByOrdinal.Capacity = count;
		}








		public void ZeroResolvedShapes()
		{
			foreach (string expression in _touchedExpressions)
			{
				if (!_looks.TryGetSites(expression, out var sites)) continue;
				for (int i = 0; i < sites.Length; i++)
				{
					var s = sites[i];
					if (s.Smrs == null) continue;
					for (int b = 0; b < s.Smrs.Length; b++)
					{
						var smr = s.Smrs[b];
						int idx = s.BlendIndices[b];
						if (smr != null && smr.sharedMesh != null &&
						    idx >= 0 && idx < smr.sharedMesh.blendShapeCount)
							smr.SetBlendShapeWeight(idx, 0f);
					}
				}
			}
		}







		public void Reset()
		{
			ZeroResolvedShapes();
			_active.Clear();
		}
	}
}
