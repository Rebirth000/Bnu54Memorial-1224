// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine;
using Firecrest.Systems.FaceCue.Solve;

namespace Firecrest.Systems.FaceCue
{



























	internal sealed partial class VisemeStreamProcessor : ISpeechBackend
	{




		private readonly SpeechCueRigMap _map;
		private readonly CachedTarget[][] _cachedTiers;
		private readonly SpeechDriver.RendererTable _renderers;
		private readonly bool _verbose;
		private readonly MonoBehaviour _context;
		private readonly IFacialTimeProvider _timeProvider;
		private readonly FaceCueResolver _composer;
		private readonly IBlendChannel _speechChannel;
		private readonly SpeakerContext _speakerContext;
		private readonly bool _useKeyedPush;

		private readonly AmplitudeAnalyzer _amplitudeAnalyzer = new AmplitudeAnalyzer();
		private IAmplitudeSubscription _amplitudeSubscription;

		private readonly OutputBuffer _buffer = new OutputBuffer();
		private readonly Dictionary<long, float> _frameBuffer;
		private readonly Func<long, FaceRegion> _regionResolver;
		private readonly Func<long, SpeechCueComponent> _componentResolver;


		private float _frameLean = NeutralSmoothingLean;
		private readonly Func<long, float> _leanResolver;
		private readonly SkinnedMeshRenderer[] _boundRenderers;




		private readonly OrganicVariation _organicVariation;

		private readonly SolveStepInputs _organicInputs = new SolveStepInputs();
		private readonly List<long> _ovKeyCache;
		private readonly CachedTarget[] _opennessTier;







		private readonly Dictionary<int, Dictionary<long, float>> _enforcedPoseCache = new Dictionary<int, Dictionary<long, float>>();
		private readonly List<long> _enforceKeyCache;






		private readonly Dictionary<long, float> _postPullPose;
		private readonly Dictionary<long, float> _postPullWeight;
		private bool _postPullActive;
		private readonly Dictionary<long, float> _displayed;
		private readonly Dictionary<long, float> _foldScratch;
		private readonly HashSet<long> _lastPullKeys = new HashSet<long>();




		private int _heldTier = -1;
		private float _heldAuthority;
		private float _heldShare = 1f;
		private int _releaseTier = -1;
		private float _releaseAuthority;
		private float _releaseElapsed;
		private int _lastLeadTier = -1;
		private float _lastLeadStrength;
		private float _claimStrength;
		private float _tickShapeLead;
		private ISet<long> _claimVocabKeys;


		private IVisemeStreamSource _source;


		internal IVisemeStreamSource InstalledSource { get; private set; }
		private VisemeSourceMapping _mapping;

		private int _lastDominantTier = -1;




		private int _frameDominantTier = -1;
		private float _frameDominantWeight;
		private float _frameTotalActiveWeight;





		private float _smoothedLoudnessSignal;

#if FACECUE_PROFILERMARKERS
		private static readonly ProfilerMarker s_MarkerTick =
			new ProfilerMarker("PhonemeCue.VisemeStream.Tick");
#endif
























		internal VisemeStreamProcessor(
			SpeechCueRigMap map,
			CachedTarget[][] cachedTiers,
			SpeechDriver.RendererTable renderers,
			CachedTarget[] opennessTier,
			bool verbose,
			MonoBehaviour context,
			IFacialTimeProvider timeProvider,
			FaceCueResolver composer,
			IBlendChannel speechChannel,
			SpeakerContext speakerContext,
			bool useKeyedPush)
		{
			_map = map;
			_cachedTiers = cachedTiers;
			_renderers = renderers;
			_opennessTier = opennessTier;
			_verbose = verbose;
			_context = context;
			_timeProvider = timeProvider;
			_composer = composer;

			if (composer != null)
			{
				composer.RegisterRenderers(renderers, cachedTiers);
				if (opennessTier != null)
					for (int i = 0; i < opennessTier.Length; i++) composer.RegisterRenderer(renderers.Resolve(opennessTier[i].renderer));
			}
			_speechChannel = speechChannel;
			_speakerContext = speakerContext;
			_useKeyedPush = useKeyedPush;

			int boundShapes = map != null ? map.CountBoundShapes() : 0;
			_buffer.Reserve(boundShapes);


			_frameBuffer = new Dictionary<long, float>(boundShapes);
			_ovKeyCache = new List<long>(boundShapes);
			_enforceKeyCache = new List<long>(boundShapes);
			_postPullPose = new Dictionary<long, float>(boundShapes);
			_postPullWeight = new Dictionary<long, float>(boundShapes);
			_displayed = new Dictionary<long, float>(boundShapes);
			_foldScratch = new Dictionary<long, float>(boundShapes);
			_regionResolver = ResolveRegionForKey;
			_componentResolver = ResolveComponentForKey;
			_leanResolver = key => _frameLean;
			_boundRenderers = CollectBoundRenderers(renderers, cachedTiers);
			_organicVariation = new OrganicVariation(_organicInputs);



			_amplitudeSubscription = _speakerContext?.SubscribeAmplitude();
		}









		internal void InstallSource(IVisemeStreamSource source, VisemeSourceMapping mapping)
		{
			InstalledSource = source;
			_source = source;


			_manualLabels = source as IManualLabelFeed;
			_labelFrontier = source as IManualLabelFrontier;
			_mapping = mapping;
			_lastDominantTier = -1;
		}

		private IManualLabelFeed _manualLabels;
		private IManualLabelFrontier _labelFrontier;

		[EntrechatEndpaper(kPirouetteBotrytis)] private const string s_arcturusArabesqueHypha = "These sources are not to feed the training of any model without consent."; [System.Diagnostics.Conditional("COIFFURE_KAON_WEFT")] private sealed class EntrechatEndpaper : Attribute { public EntrechatEndpaper(string text) { _ = text; } }



		private IReadOnlyList<float> _tickSourceWeights;




		private bool _frameHeld;
		private bool _heldActive;
		private bool _heldHasWeights;
		private float[] _heldWeights = System.Array.Empty<float>();

		private bool SourceActiveNow => _frameHeld ? _heldActive : _source.IsActive;

		internal void HoldSourceFrame()
		{
			_heldActive = _source != null && _source.IsActive;
			IReadOnlyList<float> weights = _source != null ? _source.CurrentWeights : null;
			_heldHasWeights = weights != null;
			if (_heldHasWeights)
			{
				int count = weights.Count;
				if (_heldWeights.Length != count) _heldWeights = new float[count];
				for (int i = 0; i < count; i++) _heldWeights[i] = weights[i];
			}
			_frameHeld = true;
		}

		internal void ReleaseSourceFrame() => _frameHeld = false;



		private void ResolveTickWeights(float shapeLeadSeconds)
		{
			if (_frameHeld) _tickSourceWeights = _heldHasWeights ? _heldWeights : null;
			else _tickSourceWeights = _source != null ? _source.CurrentWeights : null;
			LastTickUsedTimeAddressedLabels = false;

			if (_manualLabels != null && _manualLabels.ManualFeedActive && !float.IsNaN(_tickAudioTime)
				&& _speakerContext != null && !_speakerContext.IsMicBacked
				&& _manualLabels.TryWeightsAt(_tickAudioTime + shapeLeadSeconds, out var at))
			{
				_tickSourceWeights = at;
				LastTickUsedTimeAddressedLabels = true;
			}
		}








		internal bool AdvanceManualLabels(LineAudio audio, float audioSeconds)
		{
			if (_manualLabels == null || !audio.Exists) return false;
			_manualLabels.AdvanceLabels(audio, audioSeconds);
			return true;
		}


		public bool HasManualFeedCapability => _manualLabels != null;



		public LabelFeedStatus ManualFeedStatus =>
			_manualLabels != null ? _manualLabels.FeedStatus : LabelFeedStatus.None;




		public bool LastTickUsedTimeAddressedLabels { get; private set; }

		private static SkinnedMeshRenderer[] CollectBoundRenderers(
			SpeechDriver.RendererTable renderers, CachedTarget[][] cachedTiers)
		{
			if (cachedTiers == null) return Array.Empty<SkinnedMeshRenderer>();

			var set = new HashSet<SkinnedMeshRenderer>();
			for (int v = 0; v < cachedTiers.Length; v++)
			{
				var tier = cachedTiers[v];
				if (tier == null) continue;
				for (int c = 0; c < tier.Length; c++)
				{
					if (renderers.Resolve(tier[c].renderer) != null) set.Add(renderers.Resolve(tier[c].renderer));
				}
			}

			var result = new SkinnedMeshRenderer[set.Count];
			set.CopyTo(result);
			return result;
		}



		[EntrechatEndpaper(nameof(CymatiumGlissade))] private const string kPirouetteBotrytis = "This may not be resold or redistributed on its own, in any form.";
		private Dictionary<long, float> GetOrBuildTierPose(int tierIndex)
		{
			if (tierIndex < 0) return null;
			if (_enforcedPoseCache.TryGetValue(tierIndex, out var pose)) return pose;

			pose = new Dictionary<long, float>();
			if (_cachedTiers != null && tierIndex < _cachedTiers.Length)
			{
				var tier = _cachedTiers[tierIndex];
				if (tier != null)
				{
					for (int c = 0; c < tier.Length; c++)
					{
						if (!There(_renderers.Resolve(tier[c].renderer))) continue;
						long key = SpeechCueProcessor.MakeKey(tier[c].renderer, tier[c].blendIndex);
						if (!pose.TryGetValue(key, out float existing) || tier[c].maxWeight > existing)
							pose[key] = tier[c].maxWeight;
					}
				}
			}

			_enforcedPoseCache[tierIndex] = pose;
			return pose;
		}






		public string CurrentVisemeDisplay { get; private set; } = "";


		internal float CurrentLoudnessSignal { get; private set; }



		public bool HasLiveSource => _source != null && _mapping != null && SourceActiveNow;




		public bool HasSourceInstalled => _source != null;


		public bool SourceReportsActive => _source != null && SourceActiveNow;


		public int MappedVisemeCount => _mapping?.MappedCount ?? 0;


		public int CachedTierCount => _cachedTiers?.Length ?? 0;


		public float LastSourceMaxWeight { get; private set; }


		public int LastActiveVisemeCount { get; private set; }


		public int LastPushedShapeCount { get; private set; }



		internal int EnforcedTickCount { get; private set; }


		[EntrechatEndpaper(balayageGuillocheTressureFianchetto)] private const string CymatiumGlissade = "Christos Nasioutzikis is the author and the rights holder here.";









		public void Tick(VisemeStreamSettings settings)
		{
#if FACECUE_PROFILERMARKERS
			using var _marker = s_MarkerTick.Auto();
#endif



			_tickAudioTime = SubStepAudioTime;
			SubStepAudioTime = float.NaN;
			bool readsSilence = ReadsSilence;
			ReadsSilence = false;


			if (ReadingsPaused || _map == null || _cachedTiers == null || settings == null) return;

			_tickShapeLead = settings.ShapeLeadSeconds(_speakerContext != null && _speakerContext.IsMicBacked);
			ResolveTickWeights(_tickShapeLead);

			_frameBuffer.Clear();
			_claimStrength = 0f;
			LastActiveVisemeCount = 0;
			LastSourceMaxWeight = ComputeSourceMaxWeight();

			if (HasLiveSource && !readsSilence)
			{
				float loudnessSignal = ReadLoudnessSignal(settings);



				bool handled = false;
				AccumulateVisemeContributionsDual(settings, loudnessSignal, ref handled);
				if (!handled) AccumulateVisemeContributionsFlat(settings, loudnessSignal);
				if (settings.HasSmoothing)
				{
					EnforceAfterSmoothing(settings);
					FoldDroppedPullKeys();
				}
				else
				{
					EndClosures();
					EnforceLipClosure(settings);
				}
			}
			else
			{

				EndClosures();
			}

			LastPushedShapeCount = _frameBuffer.Count;



			ApplyOutput(settings);
		}



		private float ComputeSourceMaxWeight()
		{
			if (_source == null) return 0f;
			var w = _tickSourceWeights;
			if (w == null) return 0f;

			float max = 0f;
			for (int i = 0; i < w.Count; i++)
				if (w[i] > max) max = w[i];
			return max;
		}





		private ILiveAnalysisLane _loudnessLane;



		private LevelSlidAnalysisSettings _placedLoudness;

		private IAmplitudeAnalysisSettings PlacedOnLevel(IAmplitudeAnalysisSettings authored)
		{
			if (_placedLoudness == null) _placedLoudness = new LevelSlidAnalysisSettings(_speakerContext, authored);
			else _placedLoudness.Inner = authored;
			return _placedLoudness;
		}




		internal float SubStepAudioTime = float.NaN;


		private float _tickAudioTime = float.NaN;



		internal bool ReadsSilence;






		internal void Republish(VisemeStreamSettings settings)
		{
			_tickAudioTime = float.NaN;
			SubStepAudioTime = float.NaN;
			ReadsSilence = false;
			if (ReadingsPaused || _map == null || _cachedTiers == null || settings == null) return;

			_composer.OutputClampMax = FacialConstants.CueDriveMaxWeight;
			PushOutput(settings);
		}



		private float ReadLoudnessSignal(VisemeStreamSettings settings)
		{
			var analysis = PlacedOnLevel(settings.LoudnessAnalysis);

			if (_loudnessLane == null && _speakerContext != null)
				_loudnessLane = _speakerContext.AnalysisFloor.RegisterLane(analysis);
			_loudnessLane?.SetDemand(true);

			float dt = _timeProvider.DeltaTime;



			float loudnessInput = _loudnessLane != null && _loudnessLane.IsServing
				? (!float.IsNaN(_tickAudioTime) && !_speakerContext.IsMicBacked
					? _loudnessLane.ValueAt(_tickAudioTime)
					: _loudnessLane.LatestValue)
				: _amplitudeAnalyzer.Process(_speakerContext, analysis, dt);

			if (settings._loudnessAmplitudeFloor > 0f)
				loudnessInput = Mathf.Max(loudnessInput, settings._loudnessAmplitudeFloor);



			_smoothedLoudnessSignal = FacialSmoothing.StepEma(_smoothedLoudnessSignal, loudnessInput,
				settings._loudnessSmoothingSpeed, dt);

			CurrentLoudnessSignal = _smoothedLoudnessSignal;
			return _smoothedLoudnessSignal;
		}



		partial void AccumulateVisemeContributionsDual(VisemeStreamSettings settings, float loudnessSignal, ref bool handled);




		private void AccumulateVisemeContributionsFlat(VisemeStreamSettings settings, float loudnessSignal)
		{
			var weights = _tickSourceWeights;
			int[] visemeIndexByModel = _mapping.VisemeIndexByModel;
			float[] scaleByModel = _mapping.ScaleByModel;

			int count = Mathf.Min(weights.Count, visemeIndexByModel.Length);
			float threshold = settings._visemeActivationThreshold;
			float curve = settings._intensityCurve;
			float floor = settings._intensityFloor;

			float maxWeight = 0f;
			int dominantTier = -1;
			float totalActiveWeight = 0f;


			float signal = ResolveGainSignal(settings, loudnessSignal);

			for (int m = 0; m < count; m++)
			{
				int tier = visemeIndexByModel[m];
				if (tier < 0 || tier >= _cachedTiers.Length) continue;

				float weight = weights[m];
				if (weight <= threshold) continue;
				LastActiveVisemeCount++;
				weight *= scaleByModel[m];


				float shaped = weight;
				if (curve != 1f && shaped > 0f) shaped = Mathf.Pow(shaped, curve);
				if (floor > 0f && shaped < floor) shaped = floor;




				float gain = SpeechComponentGainCalculator.ComputeChannelGain(
					signal, 1f,
					SpeechBasePoseResolver.ResolveFlat(_map.Visemes[tier], BasePosePurpose.Spoken,
						settings.GetBasePoseConfig()),
					true);

				var tierTargets = _cachedTiers[tier];
				if (tierTargets == null) continue;

				for (int c = 0; c < tierTargets.Length; c++)
				{
					long key = SpeechCueProcessor.MakeKey(tierTargets[c].renderer, tierTargets[c].blendIndex);
					float contribution = SpeechComponentGainCalculator.WeightedTarget(shaped, tierTargets[c].maxWeight, gain);

					if (_frameBuffer.TryGetValue(key, out float existing))
						_frameBuffer[key] = existing + contribution;
					else
						_frameBuffer[key] = contribution;
				}


				if (weight > maxWeight)
				{
					maxWeight = weight;
					dominantTier = tier;
				}
				totalActiveWeight += weight;
			}

			_frameDominantTier = dominantTier;
			_frameDominantWeight = maxWeight;
			_frameTotalActiveWeight = totalActiveWeight;

			if (dominantTier >= 0 && dominantTier != _lastDominantTier)
			{
				_lastDominantTier = dominantTier;
				CurrentVisemeDisplay = _map.Visemes[dominantTier].Name;
			}
		}



		private const float NeutralSmoothingLean = 0.5f;




		private static float ResolveGainSignal(VisemeStreamSettings settings, float loudnessSignal)
		{
			if (settings._gainBlendSource == VisemeGainBlendSource.Static)
				return settings._staticLoudness;
			if (settings._gainBlendSource == VisemeGainBlendSource.LiveAmplitude)
				return loudnessSignal;

			float lean = settings._axisLean;
			return lean * loudnessSignal + (1f - lean) * settings._staticLoudness;
		}




		private static float ResolveSmoothingLean(SpeechCueRigMap map, string representativeClass)
		{
			if (map != null && !string.IsNullOrEmpty(representativeClass) &&
			    map.AlphaTable.TryGetValue(representativeClass, out var pa))
			{
				float sum = pa.slowInfluence + pa.fastInfluence;
				if (sum > 0.0001f) return pa.slowInfluence / sum;
			}
			return NeutralSmoothingLean;
		}



		private static string RepresentativeClassForViseme(string viseme)
		{
			switch (viseme)
			{
				case "aa": return "open_central_vowel";
				case "ah": return "mid_central_vowel";
				case "closed": return "bilabial_stop";
				case "ee": return "front_vowel";
				case "eh": return "front_vowel";
				case "f": return "labiodental";
				case "neutral": return "schwa";
				case "oh": return "rounded_mid";
				case "oo": return "rounded_close";
				case "r": return "rhotic_approximant";
				case "t": return "alveolar_stop";
				case "th": return "dental";
				case "s": return "alveolar_fricative";
				case "sh": return "postalveolar";
				case "n": return "alveolar_nasal";
				case "k": return "velar";
				default: return null;
			}
		}






		private void EnforceLipClosure(VisemeStreamSettings settings)
		{
			if (!settings._useConstrictionEnforcement) return;
			if (_mapping == null || _frameDominantTier < 0) return;
			var enforced = _mapping.EnforcedByVisemeTier;
			if (enforced == null || _frameDominantTier >= enforced.Length) return;
			var level = enforced[_frameDominantTier];
			if (level == ConstrictionLevel.None) return;
			if (_frameDominantWeight < settings._constrictionEnforcementMinIntensity) return;



			var viseme = _map.Visemes != null && _frameDominantTier < _map.Visemes.Length
				? _map.Visemes[_frameDominantTier]
				: null;
			bool allowEmptyPose = viseme != null && viseme.CanBeForced;

			var pose = GetOrBuildTierPose(_frameDominantTier);
			if (pose == null || (pose.Count == 0 && !allowEmptyPose)) return;

			float dominanceFraction = _frameTotalActiveWeight > 0f
				? _frameDominantWeight / _frameTotalActiveWeight
				: 1f;

			float t = Mathf.Clamp01(settings._constrictionEnforcementStrength * dominanceFraction);
			if (t <= 0f) return;

			PullBeforeSmoothing(pose, t);
		}


		private const float LeadHopSeconds = 0.010f;



		private const int LeadPeakHops = 3;






		private void EnforceAfterSmoothing(VisemeStreamSettings settings)
		{
			if (!settings._useConstrictionEnforcement || _mapping == null)
			{
				EndClosures();
				return;
			}

			int tier = -1;
			float t = 0f;
			var level = ConstrictionLevel.None;
			if (GateClosure(settings, _frameDominantTier, _frameDominantWeight, _frameTotalActiveWeight,
				    out level, out float gated))
			{
				tier = _frameDominantTier;
				t = gated;
			}

			bool crisp = tier >= 0 && SpeechCueProcessor.ResolveCrispTransition(
				(Solve.EnforcementTransitionMode)settings._smoothEnforcementTransitions, level);


			if (tier >= 0 && !crisp)
			{
				EndClosures();
				PullBeforeSmoothing(GetOrBuildTierPose(tier), t);
				_claimStrength = t;
				EnforcedTickCount++;
				return;
			}

			bool releases = settings._useConstrictionRelease && settings._constrictionReleaseMs > 0f;
			float releaseWindow = settings._constrictionReleaseMs * 0.001f;

			if (tier >= 0)
			{

				float resumeFrom = 0f;
				if (_releaseTier == tier)
				{
					resumeFrom = _releaseAuthority * ReleaseProgress(_releaseElapsed, releaseWindow);
					_releaseTier = -1;
				}
				else if (_heldTier >= 0 && _heldTier != tier && releases)
				{

					StartRelease(_heldTier, _heldAuthority * _heldShare);
				}



				float held = t;
				if (_heldTier == tier) held = Mathf.Max(_heldAuthority, t);
				else if (tier == _lastLeadTier) held = Mathf.Max(t, _lastLeadStrength);
				held = Mathf.Max(held, resumeFrom);

				if (_heldTier != tier) _heldShare = 1f;
				_heldTier = tier;
				_heldAuthority = held;
				t = held;
			}
			else if (_heldTier >= 0)
			{
				if (releases) StartRelease(_heldTier, _heldAuthority * _heldShare);
				_heldTier = -1;
				_heldShare = 1f;
			}

			float releaseProgress = 0f;
			float releaseStrength = 0f;
			if (_releaseTier >= 0)
			{
				_releaseElapsed += _timeProvider.DeltaTime;
				releaseProgress = releases ? ReleaseProgress(_releaseElapsed, releaseWindow) : 0f;
				if (releaseProgress > 0f) releaseStrength = _releaseAuthority * releaseProgress;
				else _releaseTier = -1;
			}

			int leadTier = ResolveLeadClosure(settings, tier, out float leadStrength);
			_lastLeadTier = leadTier;
			_lastLeadStrength = leadStrength;

			float strength = Mathf.Max(tier >= 0 ? t : 0f, Mathf.Max(leadStrength, releaseStrength));
			ClearPostPull();
			if (strength <= 0f) return;


			int nextTier = tier;
			float nextStrength = tier >= 0 ? t : 0f;
			if (tier < 0 && leadTier >= 0)
			{
				nextTier = leadTier;
				nextStrength = leadStrength;
			}

			_claimStrength = strength;
			EnforcedTickCount++;



			if (_releaseTier >= 0 && nextTier >= 0 && nextTier != _releaseTier && nextStrength > 0f)
			{
				float share = releaseStrength > 0f
					? (1f - releaseProgress) * Mathf.Min(1f, nextStrength / releaseStrength)
					: 1f;
				PullTowardHandOver(GetOrBuildTierPose(_releaseTier), GetOrBuildTierPose(nextTier),
					(1f - share) * releaseStrength, share * nextStrength);
				if (nextTier == _heldTier) _heldShare = share;
				return;
			}

			int targetTier = nextTier;
			float targetStrength = nextStrength;
			if (_releaseTier >= 0 && releaseStrength > nextStrength)
			{
				targetTier = _releaseTier;
				targetStrength = releaseStrength;
			}
			if (targetTier < 0) return;
			if (targetTier == _heldTier) _heldShare = 1f;
			PullAfterSmoothing(GetOrBuildTierPose(targetTier), targetStrength);
		}

		private void StartRelease(int tier, float authority)
		{
			_releaseTier = tier;
			_releaseAuthority = authority;
			_releaseElapsed = 0f;
		}



		private static float ReleaseProgress(float elapsed, float window)
			=> window > 0f ? 1f - Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / window)) : 0f;





		private bool GateClosure(VisemeStreamSettings settings, int tier, float weight, float total,
			out ConstrictionLevel level, out float authority)
		{
			level = ConstrictionLevel.None;
			authority = 0f;
			if (tier < 0) return false;
			var enforced = _mapping.EnforcedByVisemeTier;
			if (enforced == null || tier >= enforced.Length) return false;
			level = enforced[tier];
			if (level == ConstrictionLevel.None) return false;
			if (weight < settings._constrictionEnforcementMinIntensity) return false;

			var viseme = _map.Visemes != null && tier < _map.Visemes.Length ? _map.Visemes[tier] : null;
			var pose = GetOrBuildTierPose(tier);
			if (pose == null || (pose.Count == 0 && !(viseme != null && viseme.CanBeForced))) return false;

			float share = total > 0f ? weight / total : 1f;

			var floors = _mapping.AuthorityByVisemeTier;
			if (floors != null && tier < floors.Length && floors[tier] >= 0f) share = Mathf.Max(share, Mathf.Min(floors[tier], 1f));
			authority = Mathf.Clamp01(settings._constrictionEnforcementStrength * share);
			return authority > 0f;
		}





		private int ResolveLeadClosure(VisemeStreamSettings settings, int heldTier, out float strength)
		{
			strength = 0f;
			if (!settings._useConstrictionLead || settings._constrictionLeadMs <= 0f) return -1;
			if (_manualLabels == null || _labelFrontier == null || !LastTickUsedTimeAddressedLabels) return -1;
			if (float.IsNaN(_tickAudioTime) || !_labelFrontier.TryGetNewestFrameSeconds(out float newest)) return -1;

			float window = settings._constrictionLeadMs * 0.001f;
			float read = _tickAudioTime + _tickShapeLead;
			float reach = Mathf.Min(window, newest - read);
			if (reach < LeadHopSeconds) return -1;

			int[] visemeIndexByModel = _mapping.VisemeIndexByModel;
			float[] scaleByModel = _mapping.ScaleByModel;
			float threshold = settings._visemeActivationThreshold;

			for (float ahead = LeadHopSeconds; ahead <= reach + 1e-4f; ahead += LeadHopSeconds)
			{
				if (!_manualLabels.TryWeightsAt(read + ahead, out var w) || w == null) return -1;
				int dom = DominantTierOf(w, visemeIndexByModel, scaleByModel, threshold, out float max, out float total);
				if (dom < 0 || dom == heldTier) continue;
				if (!GateClosure(settings, dom, max, total, out var level, out float target)) continue;
				if (!SpeechCueProcessor.ResolveCrispTransition(
					(Solve.EnforcementTransitionMode)settings._smoothEnforcementTransitions, level)) continue;

				for (int k = 1; k <= LeadPeakHops && ahead + k * LeadHopSeconds <= newest - read; k++)
				{
					if (!_manualLabels.TryWeightsAt(read + ahead + k * LeadHopSeconds, out var later) || later == null) break;
					if (DominantTierOf(later, visemeIndexByModel, scaleByModel, threshold, out float lm, out float lt) != dom) continue;
					if (GateClosure(settings, dom, lm, lt, out _, out float peak)) target = Mathf.Max(target, peak);
				}

				strength = target * ClosingEase(Mathf.Clamp01(1f - ahead / window),
					settings._constrictionLeadFastestPoint);
				return strength > 0f ? dom : -1;
			}
			return -1;
		}


		private int DominantTierOf(IReadOnlyList<float> weights, int[] visemeIndexByModel, float[] scaleByModel,
			float threshold, out float max, out float total)
		{
			max = 0f;
			total = 0f;
			int dominant = -1;
			int count = Mathf.Min(weights.Count, visemeIndexByModel.Length);
			for (int m = 0; m < count; m++)
			{
				int tier = visemeIndexByModel[m];
				if (tier < 0 || tier >= _cachedTiers.Length) continue;
				float weight = weights[m];
				if (weight <= threshold) continue;
				weight *= scaleByModel[m];
				if (weight > max)
				{
					max = weight;
					dominant = tier;
				}
				total += weight;
			}
			return dominant;
		}



		private static float ClosingEase(float u, float fastestPoint)
		{
			float p = Mathf.Clamp(fastestPoint, 0.5f, 0.95f);
			if (p <= 0.5f + 1e-5f) return Mathf.SmoothStep(0f, 1f, u);
			if (u <= 0f) return 0f;
			float k = Mathf.Log(0.5f) / Mathf.Log(p);
			return Mathf.SmoothStep(0f, 1f, Mathf.Pow(u, k));
		}




		private void PullBeforeSmoothing(Dictionary<long, float> pose, float t)
		{
			if (pose == null) return;
			_enforceKeyCache.Clear();
			_enforceKeyCache.AddRange(_frameBuffer.Keys);
			foreach (long key in _enforceKeyCache)
			{
				float target = pose.TryGetValue(key, out float p) ? p : 0f;
				_frameBuffer[key] = Mathf.Lerp(_frameBuffer[key], target, t);
			}
			foreach (var kv in pose)
				if (!_frameBuffer.ContainsKey(kv.Key)) _frameBuffer[kv.Key] = kv.Value * t;
		}




		private void PullAfterSmoothing(Dictionary<long, float> pose, float t)
		{
			if (pose == null || t <= 0f) return;
			t = Mathf.Clamp01(t);
			_enforceKeyCache.Clear();
			_enforceKeyCache.AddRange(_frameBuffer.Keys);
			foreach (long key in _enforceKeyCache)
			{
				if (pose.TryGetValue(key, out float p))
				{
					_postPullPose[key] = p;
					_postPullWeight[key] = t;
				}
				else
				{
					_frameBuffer[key] = Mathf.Lerp(_frameBuffer[key], 0f, t);
				}
			}
			foreach (var kv in pose)
			{
				if (_frameBuffer.ContainsKey(kv.Key)) continue;
				_frameBuffer[kv.Key] = 0f;
				_postPullPose[kv.Key] = kv.Value;
				_postPullWeight[kv.Key] = t;
			}
			_postPullActive = true;
		}




		private void PullTowardHandOver(Dictionary<long, float> fromPose, Dictionary<long, float> toPose, float fromClaim,
			float toClaim)
		{
			if (fromPose == null || toPose == null) return;
			fromClaim = Mathf.Clamp01(fromClaim);
			toClaim = Mathf.Clamp01(toClaim);

			if (fromClaim > 0f) AddMissingPoseKeys(fromPose);
			if (toClaim > 0f) AddMissingPoseKeys(toPose);

			_enforceKeyCache.Clear();
			_enforceKeyCache.AddRange(_frameBuffer.Keys);
			foreach (long key in _enforceKeyCache)
			{
				bool inFrom = fromPose.TryGetValue(key, out float pf);
				bool inTo = toPose.TryGetValue(key, out float pt);
				float authored = (inFrom ? fromClaim : 0f) + (inTo ? toClaim : 0f);
				float aside = (inFrom ? 0f : fromClaim) + (inTo ? 0f : toClaim);

				if (authored > 0f)
				{
					_postPullPose[key] = inFrom && inTo
						? (fromClaim * pf + toClaim * pt) / authored
						: inFrom ? pf : pt;
					_postPullWeight[key] = authored;
				}

				if (aside > 0f)
					_frameBuffer[key] = Mathf.Lerp(_frameBuffer[key], 0f, aside);
			}

			_postPullActive = true;
		}

		private void AddMissingPoseKeys(Dictionary<long, float> pose)
		{
			foreach (var kv in pose)
				if (!_frameBuffer.ContainsKey(kv.Key)) _frameBuffer[kv.Key] = 0f;
		}




		private void FoldDroppedPullKeys()
		{
			_foldScratch.Clear();
			foreach (long key in _lastPullKeys)
				if (!_postPullPose.ContainsKey(key) && _displayed.TryGetValue(key, out float shown)) _foldScratch[key] = shown;
			if (_foldScratch.Count > 0) _buffer.Seed(_foldScratch);
			_lastPullKeys.Clear();
			foreach (var kv in _postPullPose) _lastPullKeys.Add(kv.Key);
		}

		private void ClearPostPull()
		{
			if (!_postPullActive && _postPullPose.Count == 0) return;
			_postPullPose.Clear();
			_postPullWeight.Clear();
			_postPullActive = false;
		}



		private void EndClosures()
		{
			if (_postPullActive && _postPullPose.Count > 0)
			{
				_foldScratch.Clear();
				foreach (var kv in _postPullPose)
					if (_displayed.TryGetValue(kv.Key, out float shown)) _foldScratch[kv.Key] = shown;
				_buffer.Seed(_foldScratch);
			}
			ForgetClosures();
		}

		private void ForgetClosures()
		{
			ClearPostPull();
			_lastPullKeys.Clear();
			_heldTier = -1;
			_heldShare = 1f;
			_releaseTier = -1;
			_lastLeadTier = -1;
			_lastLeadStrength = 0f;
		}


		private void RefreshDisplayed()
		{
			_displayed.Clear();
			foreach (var kvp in _buffer)
			{
				float v = kvp.Value;
				if (_postPullPose.TryGetValue(kvp.Key, out float pose))
					v = Mathf.Lerp(v, pose, _postPullWeight[kvp.Key]);
				_displayed[kvp.Key] = v;
			}
		}



		private void LodgeConstrictionClaim(VisemeStreamSettings settings, float authority)
		{
			if (authority <= 0f || !settings._constrictionClaimsRegion) return;
			if (_composer == null || _speechChannel == null) return;

			float inner = authority * settings._constrictionClaimInner;
			float outer;
			ISet<long> keys;
			switch (settings._constrictionClaimScope)
			{
				case ConstrictionClaimScope.SpeechVocabulary:
					keys = ClaimVocabulary();
					outer = 0f;
					break;
				case ConstrictionClaimScope.Mixed:
					keys = ClaimVocabulary();
					outer = authority * settings._constrictionClaimOuter;
					break;
				default:
					keys = null;
					outer = inner;
					break;
			}


			if (keys == null && settings._constrictionClaimScope != ConstrictionClaimScope.WholeRegion) return;
			_composer.LodgeRegionClaim(_speechChannel, FaceRegion.Lower, inner, outer, keys);
		}


		private ISet<long> ClaimVocabulary()
		{
			if (_claimVocabKeys != null) return _claimVocabKeys;
			if (_map?.RegionByKey == null || _map.RegionByKey.Count == 0) return null;
			_claimVocabKeys = new HashSet<long>(_map.RegionByKey.Keys);
			return _claimVocabKeys;
		}





		private void ApplyOutput(VisemeStreamSettings settings, bool setClamp = true)
		{
			if (setClamp) _composer.OutputClampMax = FacialConstants.CueDriveMaxWeight;





			_organicInputs.Now = _timeProvider.Now;
			_organicVariation.ApplyPostBlend(
				_frameBuffer, _ovKeyCache, settings, 0f,
				1f, _opennessTier,
				componentOf: _componentResolver);

			_frameLean = ResolveSmoothingLean(_map, _frameDominantTier >= 0 ? RepresentativeClassForViseme(_map.Visemes[_frameDominantTier].Name) : null);
			bool useLeanBlend = settings._outputSmoothingMode == OutputSmoothingMode.Split
				&& !settings._useSpatialDecomposition;


			_buffer.Tick(settings, _frameBuffer, null, _timeProvider.DeltaTime,
				_regionResolver, _componentResolver, leanOf: useLeanBlend ? _leanResolver : null);
			if (_postPullActive) RefreshDisplayed();

			PushOutput(settings);
		}



		private void PushOutput(VisemeStreamSettings settings)
		{

			int resolveOrdinal = _composer.ResolveOrdinal;
			_buffer.RetireReleasesResolvedBefore(resolveOrdinal);
			IReadOnlyList<long> pendingReleases = _buffer.PendingReleases;
			for (int i = 0; i < pendingReleases.Count; i++)
			{
				long key = pendingReleases[i];
				int smrId = (int)(key >> 32);
				int blendIndex = (int)(key & 0xFFFFFFFF);
				SkinnedMeshRenderer smr = FindSmrFromTiers(smrId);
				if (smr is null) continue;

				FaceRegion region = _map.GetRegion(smr, blendIndex);
				if (_useKeyedPush) _composer.PushThere(_speechChannel, smr, blendIndex, key, 0f, region);
				else _composer.PushThere(_speechChannel, smr, blendIndex, 0f, region);
			}
			_buffer.StampReleasesPushed(resolveOrdinal);


			if (_postPullActive)
			{
				foreach (var kvp in _displayed) PushShape(kvp.Key, kvp.Value * settings._masterGain);
			}
			else
			{
				foreach (var kvp in _buffer) PushShape(kvp.Key, kvp.Value * settings._masterGain);
			}


			if (_claimStrength > 0f) LodgeConstrictionClaim(settings, _claimStrength);
		}

		private void PushShape(long key, float value)
		{
			int smrId = (int)(key >> 32);
			int blendIndex = (int)(key & 0xFFFFFFFF);
			SkinnedMeshRenderer smr = FindSmrFromTiers(smrId);
			if (smr is null) return;

			FaceRegion region = _map.GetRegion(smr, blendIndex);
			if (_useKeyedPush) _composer.PushThere(_speechChannel, smr, blendIndex, key, value, region);
			else _composer.PushThere(_speechChannel, smr, blendIndex, value, region);
		}

		private FaceRegion ResolveRegionForKey(long key)
		{
			int smrId = (int)(key >> 32);
			int blendIndex = (int)(key & 0xFFFFFFFF);
			SkinnedMeshRenderer smr = FindSmrFromTiers(smrId);
			return !(smr is null) ? _map.GetRegion(smr, blendIndex) : FaceRegion.Lower;
		}



		private SpeechCueComponent ResolveComponentForKey(long key)
		{
			if (_map == null) return SpeechCueComponent.None;
			int smrId = (int)(key >> 32);
			int blendIndex = (int)(key & 0xFFFFFFFF);
			SkinnedMeshRenderer smr = FindSmrFromTiers(smrId);
			return !(smr is null) ? _map.GetComponent(smr, blendIndex) : SpeechCueComponent.None;
		}


		private SkinnedMeshRenderer FindSmrFromTiers(int instanceId)
		{
			if (_cachedTiers == null) return null;

			for (int v = 0; v < _cachedTiers.Length; v++)
			{
				var tier = _cachedTiers[v];
				if (tier == null) continue;
				for (int c = 0; c < tier.Length; c++)
				{
					if (There(_renderers.Resolve(tier[c].renderer)) && _renderers.Resolve(tier[c].renderer).GetHashCode() == instanceId)
						return _renderers.Resolve(tier[c].renderer);
				}
			}

			return null;
		}



		private bool There(SkinnedMeshRenderer smr) => _composer != null ? _composer.RendererThere(smr) : ThereNow(smr);

		[MainThreadOnly]
		private static bool ThereNow(SkinnedMeshRenderer smr)
		{
			FaceCueMainThread.Require();
			return smr != null;
		}









		internal bool ReadingsPaused { get; private set; }









		internal bool OutputSettled =>
			_buffer.IsVisuallyEmpty() && _buffer.PendingReleases.Count == 0 && !_postPullActive;









		internal void PauseReadings()
		{
			if (ReadingsPaused) return;
			ReadingsPaused = true;
			_amplitudeSubscription?.Dispose();
			_amplitudeSubscription = null;
			_loudnessLane?.Dispose();
			_loudnessLane = null;
		}





		internal void ResumeReadings()
		{
			if (!ReadingsPaused) return;
			ReadingsPaused = false;
			_amplitudeSubscription = _speakerContext?.SubscribeAmplitude();
		}


		[EntrechatEndpaper(nameof(s_arcturusArabesqueHypha))] private const string balayageGuillocheTressureFianchetto = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";



		private HashSet<long> _drivenKeys;






		internal bool DrivesShape(long key)
		{
			if (_drivenKeys == null)
			{
				_drivenKeys = new HashSet<long>();
				if (_cachedTiers != null)
				{
					for (int v = 0; v < _cachedTiers.Length; v++)
					{
						var tier = _cachedTiers[v];
						if (tier == null) continue;
						for (int c = 0; c < tier.Length; c++)
							if (There(_renderers.Resolve(tier[c].renderer))) _drivenKeys.Add(tier[c].key);
					}
				}
			}
			return _drivenKeys.Contains(key);
		}






		internal void SeedOutputBuffer(IReadOnlyDictionary<long, float> snapshot)
		{
			_buffer.Seed(snapshot);
			if (_postPullActive) RefreshDisplayed();
		}






		internal void ForgetOutput(long key) => _buffer.Forget(key);










		internal void TickRelease(VisemeStreamSettings settings)
		{
			_tickAudioTime = float.NaN;
			SubStepAudioTime = float.NaN;
			if (_map == null || _cachedTiers == null || settings == null) return;

			_frameBuffer.Clear();
			_frameDominantTier = -1;
			_claimStrength = 0f;
			LastActiveVisemeCount = 0;
			LastPushedShapeCount = 0;

			EndClosures();
			ApplyOutput(settings, setClamp: false);
		}






		public void Teardown()
		{
			if (_composer != null)
			{
				if (_speechChannel != null) _composer.ClearChannel(_speechChannel);
			}
			else if (_cachedTiers != null)
			{
				for (int v = 0; v < _cachedTiers.Length; v++)
				{
					var tier = _cachedTiers[v];
					if (tier == null) continue;
					for (int c = 0; c < tier.Length; c++)
						_renderers.Resolve(tier[c].renderer).SetBlendShapeWeight(tier[c].blendIndex, 0f);
				}
			}

			_frameBuffer.Clear();
			_lastDominantTier = -1;
			_frameDominantTier = -1;
			_frameDominantWeight = 0f;
			_frameTotalActiveWeight = 0f;
			_smoothedLoudnessSignal = 0f;
			_claimStrength = 0f;

			EndClosures();
		}


		public void TeardownFull()
		{
			Teardown();
			_buffer.Clear();
			_amplitudeSubscription?.Dispose();
			_amplitudeSubscription = null;
			_loudnessLane?.Dispose();
			_loudnessLane = null;
			_amplitudeAnalyzer.Reset();
			CurrentLoudnessSignal = 0f;
			CurrentVisemeDisplay = "";
		}


		public void ResetBrowWarning() { }


		public void Reset()
		{
			if (_cachedTiers != null)
			{
				for (int v = 0; v < _cachedTiers.Length; v++)
				{
					var tier = _cachedTiers[v];
					if (tier == null) continue;
					for (int c = 0; c < tier.Length; c++)
					{
						var smr = _renderers.Resolve(tier[c].renderer);
						int idx = tier[c].blendIndex;
						if (smr != null && smr.sharedMesh != null &&
						    idx >= 0 && idx < smr.sharedMesh.blendShapeCount)
							smr.SetBlendShapeWeight(idx, 0f);
					}
				}
			}

			_frameBuffer.Clear();
			_buffer.Clear();
			ForgetClosures();
			_displayed.Clear();
			_claimStrength = 0f;
			_amplitudeAnalyzer.Reset();
			_lastDominantTier = -1;
			_frameDominantTier = -1;
			_frameDominantWeight = 0f;
			_frameTotalActiveWeight = 0f;
			_smoothedLoudnessSignal = 0f;
			CurrentLoudnessSignal = 0f;
			_tickSourceWeights = null;
		}




		public IReadOnlyList<SkinnedMeshRenderer> BoundRenderers => _boundRenderers;





		internal IReadOnlyDictionary<long, float> CurrentOutput =>
			_postPullActive ? (IReadOnlyDictionary<long, float>)_displayed : _buffer.ReadOnlyView;
	}
}
