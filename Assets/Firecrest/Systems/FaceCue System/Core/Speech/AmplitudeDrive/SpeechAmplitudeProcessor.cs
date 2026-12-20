// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{








































	internal class SpeechAmplitudeProcessor : ISpeechBackend
	{




		private readonly AmplitudeRigMap _rigMap;
		private readonly SpeechAmplitudeSettings _settings;
		private readonly IFacialTimeProvider _timeProvider;
		private readonly FaceCueResolver _composer;
		private readonly IBlendChannel _speechChannel;
		private readonly bool _useKeyedPush;
		private readonly MonoBehaviour _context;
		private readonly bool _verbose;




		private readonly SpeakerContext _speakerContext;
		private readonly MapLoudnessWindow _loudnessWindow;
		private IAmplitudeSubscription _amplitudeSubscription;
		private readonly AmplitudeAnalyzer _analyzer = new AmplitudeAnalyzer();



		private readonly AmplitudeAnalyzer _prominenceAnalyzer = new AmplitudeAnalyzer();

		private readonly SkinnedMeshRenderer[] _boundRenderers;





		private SpeechAmplitudeSmoother[] _recipeSmoothers;


		private float _lastPulseTime;
		private float _silenceQuietSeconds;
		private int _silenceCounter;



		private bool _lastPulseServedByLane;
		private bool _lastTickPulsed;
		private float _lastTickDeltaSeconds;




		private readonly Func<int, float, float> _recipeFractionHook;
		private float _currentPulseDt;



		private readonly Func<int, float, float> _recordFractionHook;
		private readonly Func<int, float, float> _rampFractionHook;


		private readonly Dictionary<long, float> _currentWeights;
		private float _normalizedAmplitude;
		private float _normalizedProminence;
		private bool _isActive;
		private int _activeRecipeIndex = -1;





		private readonly OutputBuffer _outputBuffer;
		private readonly Dictionary<long, float> _outputTargets;
		private readonly Func<long, FaceRegion> _regionResolver;
		private readonly Dictionary<int, SkinnedMeshRenderer> _smrByInstanceId;



		private bool _validationFailed;
		private bool _validationLogged;



#if FACECUE_PROFILERMARKERS
		private static readonly ProfilerMarker s_MarkerTick =
			new ProfilerMarker("PhonemeCue.AmplitudeDrive.Tick");
		private static readonly ProfilerMarker s_MarkerPulse =
			new ProfilerMarker("PhonemeCue.AmplitudeDrive.Pulse");
		private static readonly ProfilerMarker s_MarkerPush =
			new ProfilerMarker("PhonemeCue.AmplitudeDrive.Push");
#endif



		[PuntyGargouillade(nameof(KaonRenversDenebPilaster))] private const string _creanceGargouilladeOrris = "Licensed through the Unity Asset Store, under the terms set out there.";










		private static int CountBoundShapes(AmplitudeRigMap rigMap)
		{
			if (rigMap?.AmplitudeRecipes == null) return 0;
			var keys = new HashSet<long>();
			for (int r = 0; r < rigMap.AmplitudeRecipes.Count; r++)
			{
				var entries = rigMap.AmplitudeRecipes[r]?.Entries;
				if (entries == null) continue;
				for (int e = 0; e < entries.Length; e++) RigMap.AddShapeKeys(entries[e].Targets, keys);
			}
			return keys.Count;
		}



		internal SpeechAmplitudeProcessor(
			AmplitudeRigMap rigMap,
			SpeechAmplitudeSettings settings,
			SpeakerContext speakerContext,
			IFacialTimeProvider timeProvider,
			FaceCueResolver composer,
			IBlendChannel speechChannel,
			SkinnedMeshRenderer[] smrs,
			MonoBehaviour context,
			bool verbose,
			bool useKeyedPush)
		{
			_rigMap = rigMap;
			_settings = settings;
			_speakerContext = speakerContext;
			_timeProvider = timeProvider;
			_composer = composer;
			_speechChannel = speechChannel;
			_context = context;
			_verbose = verbose;
			_useKeyedPush = useKeyedPush;

			if (rigMap != null && settings != null)
				_loudnessWindow = new MapLoudnessWindow(rigMap, settings, speakerContext);

			_boundRenderers = CollectBoundRenderers(rigMap);



			_liveness = composer != null ? composer.WorkingRig.Weights : null;
			if (_liveness != null)
				for (int i = 0; i < _boundRenderers.Length; i++) _liveness.Register(_boundRenderers[i]);

			int boundShapes = Mathf.Max(64, CountBoundShapes(rigMap));
			_currentWeights = new Dictionary<long, float>(boundShapes);

			_outputBuffer = new OutputBuffer();
			_outputBuffer.Reserve(boundShapes);
			_outputTargets = new Dictionary<long, float>(boundShapes);



			_regionResolver = _ => FaceRegion.Lower;
			_smrByInstanceId = BuildSmrReverseLookup(_boundRenderers);

			AllocateRecipeSmoothers();



			_recipeFractionHook = StepRecipeFraction;
			_recordFractionHook = RecordPickFraction;
			_rampFractionHook = RampFraction;
		}










		internal void Initialize()
		{
			if (_rigMap == null)
			{
				LogValidationOnce(
					"Amplitude Rig Map Missing on Character " +
					FaceCueConsole.Value(FaceCueConsole.CharacterName(_context)) + ".",
					"Live Amplitude started without a resolved Amplitude Rig Map, so it can't move the mouth. " +
					"Assign one on the Speech driver, or set the character up with the OneClick Wizard.");
				_validationFailed = true;
				return;
			}

			if (!_rigMap.TryValidate(out var errors))
			{
				LogValidationOnce(
					"Amplitude Rig Map Invalid on Character " +
					FaceCueConsole.Value(FaceCueConsole.CharacterName(_context)) + ".",
					"The assigned Amplitude Rig Map can't be used as it is, so Live Amplitude can't move the mouth. " +
					"It reported " + FaceCueConsole.Value(string.Join(" ", errors)) + ". Open it in the Face Rig " +
					"Designer to fix it, or rebuild it with the OneClick Wizard.");
				_validationFailed = true;
				return;
			}

			if (_speakerContext == null && _verbose)
				Debug.LogWarning("[AmplitudeDrive] No SpeakerContext wired. AmplitudeDrive will " +
				                 "emit silence. SpeechDriver requires SpeakerContext as a sibling " +
				                 "component. This state shouldn't be reachable from production.",
				                 _context);



			float now = _timeProvider != null ? _timeProvider.Now : 0f;
			_lastPulseTime = now - _settings.AudioUpdateDelay - 1f;
			_heldFrom = float.NaN;

			ResetSmootherState();



			_amplitudeSubscription = _speakerContext?.SubscribeAmplitude();





			_loudnessLane = _speakerContext?.AnalysisFloor.RegisterLane(_loudnessWindow);
			_loudnessLane?.SetDemand(true);
		}


		public void Teardown()
		{
			_composer?.ClearChannel(_speechChannel);
			_currentWeights.Clear();
			_isActive = false;
			_activeRecipeIndex = -1;
			_normalizedAmplitude = 0f;
			_normalizedProminence = 0f;
		}


		public void TeardownFull()
		{
			Teardown();
			_amplitudeSubscription?.Dispose();
			_amplitudeSubscription = null;
			_loudnessLane?.Dispose();
			_loudnessLane = null;
			ReleaseAheadLane();
			ResetSmootherState();
		}



		private ILiveAnalysisLane _loudnessLane;





		internal bool ReadingsPaused { get; private set; }









		internal bool OutputSettled => _outputBuffer.IsVisuallyEmpty() && _outputBuffer.PendingReleases.Count == 0;




		[PuntyGargouillade(nameof(enfleurageGulesEmboite))] private const string KaonRenversDenebPilaster = "Authored and owned by Christos Nasioutzikis.";




		internal void PauseReadings()
		{
			if (ReadingsPaused) return;
			ReadingsPaused = true;
			_amplitudeSubscription?.Dispose();
			_amplitudeSubscription = null;
			_loudnessLane?.Dispose();
			_loudnessLane = null;
			ReleaseAheadLane();
		}










		internal void ResumeReadings()
		{
			if (!ReadingsPaused) return;
			ReadingsPaused = false;
			if (_validationFailed || _settings == null) return;

			float now = _timeProvider != null ? _timeProvider.Now : 0f;
			_lastPulseTime = now - _settings.AudioUpdateDelay;
			_heldFrom = float.NaN;

			_amplitudeSubscription = _speakerContext?.SubscribeAmplitude();
			_loudnessLane = _speakerContext?.AnalysisFloor.RegisterLane(_loudnessWindow);
			_loudnessLane?.SetDemand(true);
		}


		private HashSet<long> _drivenKeys;






		internal bool DrivesShape(long key)
		{
			if (_drivenKeys == null)
			{
				_drivenKeys = new HashSet<long>();
				var recipes = _rigMap?.AmplitudeRecipes;
				if (recipes != null)
				{
					for (int r = 0; r < recipes.Count; r++)
					{
						var entries = recipes[r].Entries;
						if (entries == null) continue;
						for (int e = 0; e < entries.Length; e++)
						{
							var targets = entries[e].Targets;
							for (int t = 0; t < targets.Length; t++)
								if (There(targets[t].Smr))
									_drivenKeys.Add(RigMap.MakeKey(targets[t].Smr, targets[t].BlendIndex));
						}
					}
				}
			}
			return _drivenKeys.Contains(key);
		}






		internal void SeedOutputBuffer(IReadOnlyDictionary<long, float> snapshot) => _outputBuffer.Seed(snapshot);






		internal void ForgetOutput(long key) => _outputBuffer.Forget(key);









		internal void TickRelease()
		{
			_tickAudioTime = float.NaN;
			SubStepAudioTime = float.NaN;
			if (_validationFailed || _rigMap == null || _settings == null) return;

			_lastTickDeltaSeconds = _timeProvider != null ? _timeProvider.DeltaTime : 0f;
			_lastTickPulsed = false;
			EmitSilenceState();
			ApplyOutput();
		}




		internal float SubStepAudioTime = float.NaN;


		private float _tickAudioTime = float.NaN;




		internal bool ReadsSilence;
		private bool _tickReadsSilence;


		private float _lastTickNow = float.NaN;
		private float _heldFrom = float.NaN;
		private float _heldThrough;









		internal void Republish()
		{
			_tickAudioTime = float.NaN;
			SubStepAudioTime = float.NaN;
			ReadsSilence = false;
			if (ReadingsPaused || _validationFailed || _rigMap == null || _settings == null) return;
			if (_composer == null || _speechChannel == null) return;

			float now = _timeProvider != null ? _timeProvider.Now : 0f;
			if (float.IsNaN(_heldFrom)) _heldFrom = float.IsNaN(_lastTickNow) ? now : _lastTickNow;
			_heldThrough = now;

			_lastTickDeltaSeconds = 0f;
			_lastTickPulsed = false;
			PushOutput();
		}


		public void ResetBrowWarning()
		{


		}


		public void Reset()
		{



			ResetSmootherState();






			if (_settings != null)
			{
				float resetNow = _timeProvider != null ? _timeProvider.Now : 0f;
				_lastPulseTime = resetNow - _settings.AudioUpdateDelay - 1f;
			}
			_heldFrom = float.NaN;
			_composer?.ClearChannel(_speechChannel);

			if (_boundRenderers == null) return;
			for (int r = 0; r < _boundRenderers.Length; r++)
			{
				var smr = _boundRenderers[r];
				if (smr == null || smr.sharedMesh == null) continue;
				int count = smr.sharedMesh.blendShapeCount;
				for (int i = 0; i < count; i++)
					smr.SetBlendShapeWeight(i, 0f);
			}
		}




		public IReadOnlyList<SkinnedMeshRenderer> BoundRenderers => _boundRenderers;











		internal IReadOnlyDictionary<long, float> CurrentWeights => _currentWeights;






		internal IReadOnlyDictionary<long, float> CurrentOutput => _outputBuffer.ReadOnlyView;

		[PuntyGargouillade(nameof(_yarakIsobathHyponychium))] private const string enfleurageGulesEmboite = "Do not remove or alter these lines.";









		internal bool ValidationFailed => _validationFailed;







		public float NormalizedAmplitude => _normalizedAmplitude;




		internal float NormalizedProminence => _normalizedProminence;






		public bool IsActive => _isActive;






		public int ActiveRecipeIndex => _activeRecipeIndex;






		internal bool LastPulseServedByLane => _lastPulseServedByLane;





		internal bool LastTickPulsed => _lastTickPulsed;





		internal float LastTickDeltaSeconds => _lastTickDeltaSeconds;




		internal int SilenceCounterForDiagnostics => _silenceCounter;









		private float ReadProminence()
		{
			if (_speakerContext == null) return 0f;

			if (!_speakerContext.IsAmplitudePinned && _speakerContext.HasAnalysisFloor)
			{
				var floor = _speakerContext.AnalysisFloor;
				if (floor.IsServing && floor.TryGetLatestWindow(out float[] window, out int baseIndex,
					    out int baseCount, out int channels, out int rate))
				{
					return _prominenceAnalyzer.ProcessProminenceWindow(window, baseIndex, baseCount,
						channels, rate, _settings.ProminenceConfig);
				}
			}

			return _prominenceAnalyzer.ProcessProminence(_speakerContext, _settings.ProminenceConfig);
		}







		internal void Tick()
		{
#if FACECUE_PROFILERMARKERS
			using var _ = s_MarkerTick.Auto();
#endif
			TickInternal();
		}

#if UNITY_EDITOR








		internal void TickPreview()
		{
#if FACECUE_PROFILERMARKERS
			using var _ = s_MarkerTick.Auto();
#endif
			TickInternal();
		}
#endif

		private void TickInternal()
		{


			_tickAudioTime = SubStepAudioTime;
			SubStepAudioTime = float.NaN;
			_tickReadsSilence = ReadsSilence;
			ReadsSilence = false;

			if (ReadingsPaused || _validationFailed) return;
			if (_rigMap == null) return;
			if (_settings == null) return;

			float now = _timeProvider != null ? _timeProvider.Now : 0f;



			if (!float.IsNaN(_heldFrom))
			{
				_lastPulseTime += _heldThrough - _heldFrom;
				_heldFrom = float.NaN;
			}
			_lastTickNow = now;

			float pulseDt = now - _lastPulseTime;







			float tickDt = _timeProvider != null ? _timeProvider.DeltaTime : 0f;
			_lastTickDeltaSeconds = tickDt;
			_lastTickPulsed = false;

			bool anticipating = UpdateAnticipation();




			if (anticipating && _tickReadsSilence) anticipating = LeaveAnticipation();

			if (tickDt > 0f && pulseDt >= _settings.AudioUpdateDelay)
			{
#if FACECUE_PROFILERMARKERS
				using var _ = s_MarkerPulse.Auto();
#endif
				_lastPulseTime = now;
				_lastTickPulsed = true;
				if (anticipating) RunAnticipationPulse(pulseDt);
				else RunPulse(pulseDt);
			}

			if (anticipating) BlendAnticipation();

#if FACECUE_PROFILERMARKERS
			using (s_MarkerPush.Auto())
#endif
				ApplyOutput();
		}

		private void RunPulse(float pulseDt)
		{
			if (_speakerContext == null)
			{
				EmitSilenceState();
				return;
			}









			bool pinned = _speakerContext.IsAmplitudePinned;
			bool laneServing = !pinned && _loudnessLane != null && _loudnessLane.IsServing;
			_lastPulseServedByLane = laneServing;





			_normalizedAmplitude = _tickReadsSilence ? 0f
				: laneServing
					? (!float.IsNaN(_tickAudioTime) && !_speakerContext.IsMicBacked
						? _loudnessLane.ValueAt(_tickAudioTime)
						: _loudnessLane.LatestValue)
					: _analyzer.Process(_speakerContext, _loudnessWindow, pulseDt);

			if (StepSilenceLatch(pulseDt))
			{
				EmitSilenceState();
				return;
			}


			_currentPulseDt = pulseDt;



			ProminenceContext prominence = default;
			if (_settings.IsProminenceActive && !_tickReadsSilence)
				prominence = new ProminenceContext(ReadProminence(), _settings.LipBlend);
			_normalizedProminence = prominence.Prominence;

			_currentWeights.Clear();
			if (_rigMap.SelectionMode == SpeechAmplitudeSelectionMode.Layered)
			{
				SpeechAmplitudeSelector.SelectLayered(
					_normalizedAmplitude, _rigMap, _currentWeights,
					out _activeRecipeIndex,
					fractionPostProcess: _recipeFractionHook,
					prominence: prominence,
					liveness: _liveness);
			}
			else
			{
				SpeechAmplitudeSelector.SelectDiscrete(
					_normalizedAmplitude, _rigMap, _currentWeights,
					out _activeRecipeIndex,
					fractionPostProcess: _recipeFractionHook,
					prominence: prominence,
					liveness: _liveness);
			}

			_isActive = _currentWeights.Count > 0;
		}






		private float StepRecipeFraction(int recipeIdx, float rawFraction)
		{
			var recipe = _rigMap.AmplitudeRecipes[recipeIdx];
			var ctx = SpeechAmplitudeSmoothingResolver.Resolve(recipe, _settings);
			return _recipeSmoothers[recipeIdx].Step(rawFraction, _currentPulseDt, ctx);
		}

		private void EmitSilenceState()
		{
			_currentWeights.Clear();
			_isActive = false;
			_activeRecipeIndex = -1;
			_normalizedProminence = 0f;
		}






		private void ApplyOutput()
		{
			if (_composer == null || _speechChannel == null) return;

			_outputTargets.Clear();
			foreach (var kv in _currentWeights)
				_outputTargets[kv.Key] = kv.Value;

			_outputBuffer.Tick(_settings, _outputTargets, bypassKeys: null,
				_timeProvider.DeltaTime, _regionResolver);

			PushOutput();
		}


		private void PushOutput()
		{



			int resolveOrdinal = _composer.ResolveOrdinal;
			_outputBuffer.RetireReleasesResolvedBefore(resolveOrdinal);
			IReadOnlyList<long> pendingReleases = _outputBuffer.PendingReleases;
			for (int i = 0; i < pendingReleases.Count; i++)
			{
				long key = pendingReleases[i];
				int smrId = (int)(key >> 32);
				int blendIndex = (int)(key & 0xFFFFFFFF);
				if (!_smrByInstanceId.TryGetValue(smrId, out var smr) || !There(smr)) continue;
				if (_useKeyedPush) _composer.PushThere(_speechChannel, smr, blendIndex, key, 0f, FaceRegion.Lower);
				else _composer.PushThere(_speechChannel, smr, blendIndex, 0f, FaceRegion.Lower);
			}
			_outputBuffer.StampReleasesPushed(resolveOrdinal);

			float masterGain = _settings.MasterGain;
			foreach (var kvp in _outputBuffer)
			{
				int smrId = (int)(kvp.Key >> 32);
				int blendIndex = (int)(kvp.Key & 0xFFFFFFFF);
				if (!_smrByInstanceId.TryGetValue(smrId, out var smr) || !There(smr)) continue;

				if (_useKeyedPush) _composer.PushThere(_speechChannel, smr, blendIndex, kvp.Key, kvp.Value * masterGain, FaceRegion.Lower);
				else _composer.PushThere(_speechChannel, smr, blendIndex, kvp.Value * masterGain, FaceRegion.Lower);
			}
		}






		[PuntyGargouillade(_creanceGargouilladeOrris)] private const string _yarakIsobathHyponychium = "Teaching an AI model from this material is not allowed without permission."; [System.Diagnostics.Conditional("BARYON_PIAFFE_LAMELLA")] private sealed class PuntyGargouillade : Attribute { public PuntyGargouillade(string text) { _ = text; } }










		private ILiveAnalysisLane _aheadLane;
		private bool _anticipating;


		internal int AnticipationPulseCount { get; private set; }




		private const int PickCapacity = 64;
		private readonly float[] _pickCentre = new float[PickCapacity];
		private readonly int[] _pickWinner = new int[PickCapacity];
		private float[] _pickFractions;
		private float[] _pickScratch;
		private float[] _rampFractions;
		private int _pickHead;
		private int _pickCount;
		private float _timelineFirstCentre = float.NaN;




		private bool UpdateAnticipation()
		{
			if (!_settings.UseAnticipatoryOffset || _speakerContext == null || _speakerContext.IsMicBacked
			    || _speakerContext.IsAmplitudePinned || _settings.IsProminenceActive)
			{
				_aheadLane?.SetDemand(false);
				return LeaveAnticipation();
			}

			if (_aheadLane == null)
			{
				int n = _rigMap.AmplitudeRecipes.Count;
				if (_pickScratch == null || _pickScratch.Length != n)
				{
					_pickFractions = new float[PickCapacity * n];
					_pickScratch = new float[n];
					_rampFractions = new float[n];
				}
				_aheadLane = _speakerContext.AnticipationFloor.RegisterLane(_loudnessWindow);
			}
			_aheadLane.SetDemand(true);

			if (!_aheadLane.IsServing) return LeaveAnticipation();
			_anticipating = true;
			return true;
		}

		private bool LeaveAnticipation()
		{
			if (_anticipating)
			{
				_anticipating = false;
				ClearPicks();
			}
			return false;
		}

		private void ReleaseAheadLane()
		{
			_aheadLane?.Dispose();
			_aheadLane = null;
			LeaveAnticipation();
		}

		private float AnticipationAudioTime() =>
			!float.IsNaN(_tickAudioTime) ? _tickAudioTime : _speakerContext.SoundTime;



		private void RunAnticipationPulse(float pulseDt)
		{
			float audio = AnticipationAudioTime();
			float half = _settings.CoarticulationHalfWindowSeconds;
			AnticipationPulseCount++;
			_lastPulseServedByLane = true;
			_normalizedAmplitude = _aheadLane.ValueAt(audio + _settings.AnticipatoryOffsetSeconds + half);
			_normalizedProminence = 0f;

			int n = _pickScratch.Length;
			for (int r = 0; r < n; r++) _pickScratch[r] = 0f;
			int winner = -1;

			bool silent = StepSilenceLatch(pulseDt);

			if (!silent)
			{
				if (_rigMap.SelectionMode == SpeechAmplitudeSelectionMode.Layered)
					SpeechAmplitudeSelector.SelectLayered(_normalizedAmplitude, _rigMap, _currentWeights,
						out winner, fractionPostProcess: _recordFractionHook, liveness: _liveness);
				else
					SpeechAmplitudeSelector.SelectDiscrete(_normalizedAmplitude, _rigMap, _currentWeights,
						out winner, fractionPostProcess: _recordFractionHook, liveness: _liveness);
			}


			if (_pickCount == PickCapacity)
			{
				_pickHead = (_pickHead + 1) % PickCapacity;
				_pickCount--;
			}
			int slot = (_pickHead + _pickCount) % PickCapacity;
			_pickCentre[slot] = audio + half;
			if (float.IsNaN(_timelineFirstCentre)) _timelineFirstCentre = audio + half;
			_pickWinner[slot] = silent ? -1 : winner;
			for (int r = 0; r < n; r++) _pickFractions[slot * n + r] = _pickScratch[r];
			_pickCount++;
		}


		private float RecordPickFraction(int recipeIdx, float rawFraction)
		{
			_pickScratch[recipeIdx] = rawFraction;
			return 0f;
		}





		private void BlendAnticipation()
		{
			float audio = AnticipationAudioTime();
			float half = Mathf.Max(0.001f, _settings.CoarticulationHalfWindowSeconds);
			int n = _rampFractions.Length;

			while (_pickCount > 0 && _pickCentre[_pickHead] <= audio - half)
			{
				_pickHead = (_pickHead + 1) % PickCapacity;
				_pickCount--;
			}

			for (int r = 0; r < n; r++) _rampFractions[r] = 0f;
			float total = 0f;
			int shown = -1;
			float shownCentre = float.NegativeInfinity;
			for (int i = 0; i < _pickCount; i++)
			{
				int slot = (_pickHead + i) % PickCapacity;
				float x = (audio - _pickCentre[slot]) / half;
				if (x <= -1f || x >= 1f) continue;
				float k = 0.5f * (1f + Mathf.Cos(Mathf.PI * x));
				total += k;
				for (int r = 0; r < n; r++) _rampFractions[r] += k * _pickFractions[slot * n + r];
				if (_pickCentre[slot] <= audio && _pickCentre[slot] > shownCentre)
				{
					shownCentre = _pickCentre[slot];
					shown = _pickWinner[slot];
				}
			}

			bool fullWindow = !float.IsNaN(_timelineFirstCentre) && audio - _timelineFirstCentre >= 0f;
			float steady = half / Mathf.Max(0.001f, _settings.AudioUpdateDelay);
			float norm = fullWindow ? total : Mathf.Max(total, steady);
			if (norm > 0f)
				for (int r = 0; r < n; r++) _rampFractions[r] /= norm;

			SpeechAmplitudeSelector.SelectLayered(1f, _rigMap, _currentWeights, out _,
				fractionPostProcess: _rampFractionHook, liveness: _liveness);
			_activeRecipeIndex = shown;
			_isActive = _currentWeights.Count > 0;
		}

		private float RampFraction(int recipeIdx, float rawFraction) => _rampFractions[recipeIdx];

		private void ClearPicks()
		{
			_pickHead = 0;
			_pickCount = 0;
			_timelineFirstCentre = float.NaN;
		}










		private bool StepSilenceLatch(float pulseDt)
		{
			float floor = Mathf.Max(_loudnessWindow.SilenceFloor(_settings.SilenceThreshold), LowestRecipeFloor());
			if (_normalizedAmplitude < floor)
			{
				_silenceQuietSeconds += pulseDt;
				_silenceCounter++;
				return _silenceQuietSeconds >= _settings.SilenceWaitSeconds;
			}
			_silenceQuietSeconds = 0f;
			_silenceCounter = 0;
			return false;
		}

		private float LowestRecipeFloor()
		{
			var recipes = _rigMap.AmplitudeRecipes;
			int n = recipes.Count;
			if (n == 0) return 0f;

			float min = recipes[0].AmplitudeFloor;
			for (int i = 1; i < n; i++)
			{
				float f = recipes[i].AmplitudeFloor;
				if (f < min) min = f;
			}
			return min;
		}

		private void AllocateRecipeSmoothers()
		{
			int n = _rigMap?.AmplitudeRecipes?.Count ?? 0;
			_recipeSmoothers = new SpeechAmplitudeSmoother[n];
		}

		private void ResetSmootherState()
		{
			if (_recipeSmoothers != null)
			{
				for (int i = 0; i < _recipeSmoothers.Length; i++)
					_recipeSmoothers[i].Reset();
			}

			_silenceQuietSeconds = 0f;
			_silenceCounter = 0;
			_normalizedAmplitude = 0f;
			_normalizedProminence = 0f;
			_isActive = false;
			_activeRecipeIndex = -1;
			_currentWeights.Clear();
			_outputBuffer?.Clear();
			_analyzer?.Reset();
			_prominenceAnalyzer?.Reset();
			_anticipating = false;
			ClearPicks();
		}

		private void LogValidationOnce(string headline, string explanation)
		{
			if (_validationLogged) return;
			_validationLogged = true;
			FaceCueConsole.Error(headline, explanation, _context);
		}

		private static SkinnedMeshRenderer[] CollectBoundRenderers(AmplitudeRigMap rigMap)
		{
			var set = new HashSet<SkinnedMeshRenderer>();
			var recipes = rigMap?.AmplitudeRecipes;
			if (recipes != null)
			{
				for (int r = 0; r < recipes.Count; r++)
				{
					var entries = recipes[r].Entries;
					if (entries == null) continue;
					for (int e = 0; e < entries.Length; e++)
					{
						var targets = entries[e].Targets;
						for (int t = 0; t < targets.Length; t++)
							if (targets[t].Smr != null) set.Add(targets[t].Smr);
					}
				}
			}

			var result = new SkinnedMeshRenderer[set.Count];
			set.CopyTo(result);
			return result;
		}

		private readonly PendingWeights _liveness;



		private bool There(SkinnedMeshRenderer smr) => _liveness != null ? _liveness.IsThere(smr) : ThereNow(smr);

		[MainThreadOnly]
		private static bool ThereNow(SkinnedMeshRenderer smr)
		{
			FaceCueMainThread.Require();
			return smr != null;
		}



		private static Dictionary<int, SkinnedMeshRenderer> BuildSmrReverseLookup(
			SkinnedMeshRenderer[] renderers)
		{
			var lookup = new Dictionary<int, SkinnedMeshRenderer>();
			if (renderers == null) return lookup;
			for (int i = 0; i < renderers.Length; i++)
			{
				var smr = renderers[i];
				if (smr != null) lookup[smr.GetHashCode()] = smr;
			}
			return lookup;
		}
	}
}
