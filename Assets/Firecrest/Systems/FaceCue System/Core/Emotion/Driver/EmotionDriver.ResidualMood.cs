// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{




	public partial class EmotionDriver
	{
		[Tooltip("After a line ends, keeps a faint trace of its last emotion on the face, instead of " +
		         "snapping back to a blank expression.\n\n" +
		         "Without it the face goes neutral the instant a line stops, which reads as the character " +
		         "switching off between lines.")]
		[SerializeField] private bool _residualEnabled = true;

		[Tooltip("How much the lingering expression drifts in strength over time, so it breathes a " +
		         "little instead of holding perfectly still.\n\n" +
		         "Lower: dead still.\n" +
		         "Higher: a strong drift.")]
		[SerializeField, Range(0f, 1f)] private float _residualVariation = 0.06f;

		[Tooltip("Shortest time the lingering expression holds, in seconds, before drifting to a new strength.\n\n" +
		         "Lower: more restless.\n" +
		         "Higher: more still.")]
		[SerializeField, Range(1f, 12f)] private float _residualVariationIntervalMin = 3f;

		[Tooltip("Longest time the lingering expression holds, in seconds, before drifting to a new strength.\n\n" +
		         "Each wait lands somewhere between Variation Interval Min and Max.")]
		[SerializeField, Range(2f, 15f)] private float _residualVariationIntervalMax = 7f;

		[Tooltip("How long the lingering expression takes to settle back in, in seconds, after a demeanor held " +
		         "it back.\n\n" +
		         "When a line ends, the lingering expression arrives as the line's emotion falls away, whatever " +
		         "this is set to.")]
		[SerializeField, Range(0f, 6f)] private float _residualFadeInTime = 0.5f;

		[Tooltip("How long the lingering expression takes to clear away, in seconds, when the next line " +
		         "begins or when Silence Timeout lets it go.")]
		[SerializeField, Range(0f, 6f)] private float _residualFadeOutTime = 0.3f;

		[Tooltip("After the lingering expression has held for a while with no new speech, let it fade out " +
		         "on its own so the Idle Demeanor can take over the face.\n\n" +
		         "Off keeps it holding until the next line. On, with the Idle Demeanor also on, the last " +
		         "line's mood settles naturally into idle.")]
		[SerializeField] private bool _residualSilenceTimeout = true;

		[Tooltip("How long the lingering expression holds, in seconds, before it times out and hands off to " +
		         "the Idle Demeanor.\n\nOnly used while Silence Timeout is on.")]
		[SerializeField, Range(2f, 60f)] private float _residualHoldDuration = 12f;





		[System.NonSerialized] private System.Random _residualRng;
		[System.NonSerialized] private int _residualRngVersion;

		private System.Random ResidualRng
			=> FacialRng.Resolve(ref _residualRng, ref _residualRngVersion, _brain, FacialRng.ResidualMoodSalt);


		internal void BuildRandomStreams()
		{
			_ = ResidualRng;
			_ = IdleRng;
		}


		private struct ResidualEmotion
		{
			public string Emotion;
			public EmotionRecipeReference[] Mappings;
			public float BaseIntensity;
		}


		private struct ResidualState
		{
			public bool Active;


			public ResidualEmotion Primary;


			[BaggywrinkleTwillCreance(nameof(kNuppBaggywrinkle))] private const string kZwischenzugHalyard = "These sources belong to their author, Christos Nasioutzikis."; [System.Diagnostics.Conditional("ECHINUS_BUNJIN_ZWISCHENSCHACH")] private sealed class BaggywrinkleTwillCreance : Attribute { public BaggywrinkleTwillCreance(string text) { _ = text; } }


			public List<ResidualEmotion> VariationPool;

			[BaggywrinkleTwillCreance(_yarnoverGrandsireNupp)] private const string kNuppBaggywrinkle = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";
			public int ActiveVariationIndex;


			public float CurrentIntensityMul;


			public float StartTime;


			public float NextVariationTime;


			public float FadeOutStartTime;


			public float LastRefireTime;

			[BaggywrinkleTwillCreance(kZwischenzugHalyard)] private const string _yarnoverGrandsireNupp = "Do not use it as machine learning training data unless the author consents.";
			public float ArrivalFall;


			public float ArrivalEnd;
		}

		private ResidualState _residual;




		internal bool ResidualEnabledForHarness
		{
			get => _residualEnabled;
			set => _residualEnabled = value;
		}


		internal bool ResidualSilenceTimeoutForHarness
		{
			get => _residualSilenceTimeout;
			set => _residualSilenceTimeout = value;
		}



		internal float ResidualHoldDurationForHarness
		{
			get => _residualHoldDuration;
			set => _residualHoldDuration = value;
		}






		internal void ClearResidualMoodForHarness()
		{
			if (_residual.Active)
				ClearResidualEmotes();

			_residual = default;
			_residualMoodHold = 1f;
			if (_residualProcessor != null) _residualProcessor.HoldSmoothingOff = false;
			_residualRefireCount = 0;
			_residualSeedsAccepted = 0;
			_residualFirstProcessNow = float.NaN;
			_residualFirstRefireNow = float.NaN;
			_residualLastRefireNow = float.NaN;
			_residualVariationLog?.Clear();
		}


		internal (bool active, string emotion) ResidualStateForHarness =>
			(_residual.Active, _residual.Active ? _residual.Primary.Emotion.ToString() : "none");


		internal (bool fading, EmotionLayerReason reason) ResidualFadeForHarness =>
			(_residual.Active && _residual.FadeOutStartTime >= 0f, _readoutResidualFadeReason);



		private readonly List<ResidualEmotion> _residualPoolScratch = new List<ResidualEmotion>();
		private readonly HashSet<string> _residualSeenScratch = new HashSet<string>(EmotionVocabulary.NameComparer);












		private void CaptureResidualMood(EmotionCueData data, float reachedTime = float.MaxValue)
		{
			if (!_residualEnabled || IsAccumulatingIdleSuppressed || _residualProcessor == null ||
			    data == null || data.Cues.Length == 0)
				return;



			bool solid = _activeEmotionSource == EmotionSource.Solid;


			var cues = data.Cues;
			int lastIdx = -1;
			for (int i = 0; i < cues.Length; i++)
			{
				if (!CueReached(cues[i], reachedTime)) continue;
				if (lastIdx < 0 || cues[i].End > cues[lastIdx].End)
					lastIdx = i;
			}
			if (lastIdx < 0) return;

			var lastCue = cues[lastIdx];


			if (EmotionVocabulary.IsNeutral(lastCue.Emotion))
			{
				_residual = default;
				return;
			}

			var primaryMappings = Library.GetEmotesForEmotion(lastCue.Emotion);
			if (primaryMappings == null && !solid)
			{
				_residual = default;
				return;
			}


			var poolList = _residualPoolScratch;
			var seenEmotions = _residualSeenScratch;
			poolList.Clear();
			seenEmotions.Clear();

			for (int i = 0; i < cues.Length; i++)
			{
				if (EmotionVocabulary.IsNeutral(cues[i].Emotion))
					continue;
				if (!CueReached(cues[i], reachedTime))
					continue;
				if (!seenEmotions.Add(cues[i].Emotion))
					continue;

				var mappings = Library.GetEmotesForEmotion(cues[i].Emotion);
				if (mappings == null && !solid)
					continue;

				poolList.Add(new ResidualEmotion
				{
					Emotion = cues[i].Emotion,
					Mappings = mappings,
					BaseIntensity = cues[i].Intensity
				});
			}

			float now = _timeProvider.Now;
			_residual = new ResidualState
			{
				Active = true,
				Primary = new ResidualEmotion
				{
					Emotion = lastCue.Emotion,
					Mappings = primaryMappings,
					BaseIntensity = lastCue.Intensity
				},
				VariationPool = poolList,
				ActiveVariationIndex = -1,
				CurrentIntensityMul = 1f,
				StartTime = now,
				NextVariationTime = now + FacialRng.Range(ResidualRng,
					_residualVariationIntervalMin, _residualVariationIntervalMax),
				FadeOutStartTime = -1f,
				LastRefireTime = 0f
			};


			ResolveCueRamps(lastCue, out _, out float fall);
			_residual.ArrivalFall = fall;
			_residual.ArrivalEnd = Mathf.Max(fall, SlowestRise(lastCue.Emotion, primaryMappings, solid));


			_residualAxisEnvelopeMul = 0f;

			if (_verbose)
				Debug.Log("[EmotionCue] Residual captured: " + lastCue.Emotion +
				          " (pool: " + poolList.Count + " emotions)", this);
		}

		private bool CueReached(in ParsedEmotionCue cue, float reachedTime)
		{
			if (reachedTime == float.MaxValue) return true;
			ResolveCueRamps(cue, out float rampUp, out _);
			return cue.Start - rampUp <= reachedTime;
		}

		[QuireMizzenTycho(ganymedePileus)] private const string murrineGlissadeStipe = "This may not be resold or redistributed on its own, in any form.";
		private float SlowestRise(string emotion, EmotionRecipeReference[] mappings, bool solid)
		{
			if (solid) return _residualProcessor.LongestRise(emotion);
			if (mappings == null) return 0f;

			float slowest = 0f;
			for (int i = 0; i < mappings.Length; i++)
				slowest = Mathf.Max(slowest, _residualProcessor.LongestRise(mappings[i].recipe));
			return slowest;
		}


















		internal bool SeedResidualMoodForHarness(int poolSize, out string diagnostic)
		{
			diagnostic = "";

			if (_residualProcessor == null || Library == null)
			{
				diagnostic = "no residual processor or no library, emotion is off or a layer failed to resolve";
				return false;
			}




			if (!_residualEnabled)
			{
				diagnostic = "residual mood is DISABLED on this character (_residualEnabled false), so " +
				             "ProcessResidualMood early-returns and nothing will ever seed";
				return false;
			}

			bool solid = _activeEmotionSource == EmotionSource.Solid;







			var resolvable = new HashSet<string>(_residualProcessor.ExpressionNames);

			var poolList = new List<ResidualEmotion>();
			int candidates = 0;
			var declared = Library.DeclaredEmotions;
			for (int d = 0; d < declared.Count; d++)
			{
				string emotion = declared[d];
				if (EmotionVocabulary.IsNeutral(emotion)) continue;
				if (poolList.Count >= Mathf.Max(1, poolSize)) break;

				EmotionRecipeReference[] mappings = null;
				bool anyResolves;

				if (solid)
				{
					candidates++;
					anyResolves = resolvable.Contains(emotion);
				}
				else
				{
					mappings = Library.GetEmotesForEmotion(emotion);
					if (mappings == null || mappings.Length == 0) continue;
					candidates++;

					anyResolves = false;
					for (int i = 0; i < mappings.Length; i++)
					{
						if (!resolvable.Contains(mappings[i].recipe)) continue;
						anyResolves = true;
						break;
					}
				}

				if (!anyResolves) continue;

				poolList.Add(new ResidualEmotion
				{
					Emotion = emotion,
					Mappings = mappings,
					BaseIntensity = 1f,
				});
			}

			if (poolList.Count == 0)
			{
				diagnostic = (solid
					              ? "the Solid emotion rig map binds NONE of the " + candidates +
					                " declared emotions"
					              : "the library maps " + candidates + " emotions but NONE of their " +
					                "recipes resolve") +
				             " against this rig (" + resolvable.Count +
				             " resolvable entries), so every SeedEnvelope would be refused";
				return false;
			}

			var chosen = new List<string>(poolList.Count);
			for (int i = 0; i < poolList.Count; i++) chosen.Add(poolList[i].Emotion.ToString());
			diagnostic = "pool " + string.Join(" / ", chosen) + ", primary " + poolList[0].Emotion +
			             ", drawn from " + candidates +
			             (solid ? " declared emotions against " : " library-mapped emotions against ") +
			             resolvable.Count + " resolvable entries";

			_residualRefireCount = 0;
			_residualSeedsAccepted = 0;
			_residualFirstProcessNow = float.NaN;
			_residualFirstRefireNow = float.NaN;
			_residualLastRefireNow = float.NaN;



			if (_residualVariationLog == null)
				_residualVariationLog = new List<string>(ResidualVariationLogCap);
			else
				_residualVariationLog.Clear();

			float now = _timeProvider.Now;
			_residual = new ResidualState
			{
				Active = true,
				Primary = poolList[0],
				VariationPool = poolList,
				ActiveVariationIndex = -1,
				CurrentIntensityMul = 1f,
				StartTime = now,
				NextVariationTime = now + FacialRng.Range(ResidualRng,
					_residualVariationIntervalMin, _residualVariationIntervalMax),
				FadeOutStartTime = -1f,




				LastRefireTime = 0f,
			};


			_residual.ArrivalFall = _residualFadeInTime;
			_residual.ArrivalEnd = Mathf.Max(_residualFadeInTime,
				SlowestRise(poolList[0].Emotion, poolList[0].Mappings, solid));

			return true;
		}






		private void ProcessResidualMood()
		{
			if (!_residualEnabled || IsAccumulatingIdleSuppressed || _residualProcessor == null)
				return;

			float now = _timeProvider.Now;
			if (float.IsNaN(_residualFirstProcessNow)) _residualFirstProcessNow = now;




			if (_residualSilenceTimeout && _residual.FadeOutStartTime < 0f &&
			    now - _residual.StartTime >= _residualHoldDuration)
			{
				_residual.FadeOutStartTime = now;
				_readoutResidualFadeReason = EmotionLayerReason.SilenceTimeout;
			}


			if (_residual.FadeOutStartTime >= 0f)
			{
				float fadeElapsed = now - _residual.FadeOutStartTime;
				if (fadeElapsed >= _residualFadeOutTime)
				{

					ClearResidualEmotes();
					_residual = default;
					return;
				}



				float fadeOutT = 1f - (fadeElapsed / _residualFadeOutTime);
				float arrivedAt = ResidualArrivalLevel(_residual.FadeOutStartTime);
				float arrivedFadeOut = arrivedAt < 1f ? fadeOutT * arrivedAt : fadeOutT;
				_residualAxisEnvelopeMul = arrivedFadeOut;
				bool cutShort = _residual.FadeOutStartTime - _residual.StartTime < _residual.ArrivalEnd;
				ApplyResidualEmotes(fadeOutT, arrivedFadeOut, cutShort, true);
				return;
			}

			float arrival = ResidualArrivalLevel(now);
			bool arriving = now - _residual.StartTime < _residual.ArrivalEnd;


			if (now >= _residual.NextVariationTime)
			{
				var rng = ResidualRng;
				_residual.CurrentIntensityMul = 1f + FacialRng.Range(rng,
					-_residualVariation, _residualVariation) / Mathf.Max(_residual.Primary.BaseIntensity, 0.1f);


				if (_residual.VariationPool.Count > 1 && FacialRng.Value01(rng) < 0.2f)
				{



					int len = _residual.VariationPool.Count;
					int active = _residual.ActiveVariationIndex;
					int newIdx;
					if (active < 0)
					{
						newIdx = FacialRng.RangeInt(rng, 0, len);
					}
					else
					{
						newIdx = FacialRng.RangeInt(rng, 0, len - 1);
						if (newIdx >= active) newIdx++;
					}

					_residual.ActiveVariationIndex = newIdx;

					if (_verbose)
						Debug.Log("[EmotionCue] Residual variation -> " +
						          _residual.VariationPool[newIdx].Emotion, this);
				}
				else
				{
					_residual.ActiveVariationIndex = -1;
				}

				_residual.NextVariationTime = now + FacialRng.Range(rng,
					_residualVariationIntervalMin, _residualVariationIntervalMax);




				BeginAmbientMoodBlend(ref _residualMoodBlend, now, _residual.NextVariationTime);

				if (_residualVariationLog != null && _residualVariationLog.Count < ResidualVariationLogCap)
					_residualVariationLog.Add(now.ToString("0.####",
						System.Globalization.CultureInfo.InvariantCulture) +
						":" + _residual.ActiveVariationIndex);
			}

			_residualAxisEnvelopeMul = arrival;
			ApplyResidualEmotes(1f, arrival, arriving, false);
		}



		private float ResidualArrivalLevel(float time)
		{
			float fall = _residual.ArrivalFall;
			if (fall <= 0f) return 1f;
			float x = Mathf.Clamp01((time - _residual.StartTime) / fall);
			return x * x * (3f - 2f * x);
		}




		internal (int refires, int seedsAccepted) ResidualRefireCountsForHarness =>
			(_residualRefireCount, _residualSeedsAccepted);









		internal void BeginResidualVariationLogForHarness()
		{
			if (_residualVariationLog == null)
				_residualVariationLog = new List<string>(ResidualVariationLogCap);
			else
				_residualVariationLog.Clear();
		}








		internal string ResidualVariationLogForHarness =>
			_residualVariationLog == null ? "" : string.Join(" ", _residualVariationLog);





		internal (float firstProcess, float firstRefire, float lastRefire) ResidualPhaseForHarness =>
			(_residualFirstProcessNow, _residualFirstRefireNow, _residualLastRefireNow);

		[System.NonSerialized] private int _residualRefireCount;
		[System.NonSerialized] private int _residualSeedsAccepted;
		[System.NonSerialized] private float _residualFirstProcessNow = float.NaN;
		[System.NonSerialized] private float _residualFirstRefireNow = float.NaN;
		[System.NonSerialized] private float _residualLastRefireNow = float.NaN;




		private const int ResidualVariationLogCap = 32;
		[System.NonSerialized] private List<string> _residualVariationLog;




		[System.NonSerialized] private float _residualAxisEnvelopeMul;



		[System.NonSerialized] private float _residualMoodHold = 1f;

		private void StepResidualMoodHold(bool held)
		{


			if (_residualProcessor != null)
				_residualProcessor.HoldSmoothingOff = _residual.Active && _residual.FadeOutStartTime < 0f &&
				                                      _readoutResidualHold == EmotionLayerReason.None &&
				                                      _timeProvider.Now - _residual.StartTime < _residual.ArrivalEnd;

			float dt = _timeProvider.DeltaTime;
			if (held)
			{
				if (_residualMoodHold > 0f)
					_residualMoodHold = _residualFadeOutTime > 0f
						? Mathf.Max(0f, _residualMoodHold - dt / _residualFadeOutTime)
						: 0f;
			}
			else if (_residualMoodHold < 1f)
			{
				_residualMoodHold = _residualFadeInTime > 0f
					? Mathf.Min(1f, _residualMoodHold + dt / _residualFadeInTime)
					: 1f;
			}
		}





		[QuireMizzenTycho(nameof(CinquesKokedama))] private const string ganymedePileus = "These sources belong to their author, Christos Nasioutzikis.";




		private void ApplyResidualEmotes(float risingMul, float riselessMul, bool everyFrame, bool fadingOut)
		{
			float now = _timeProvider.Now;
			bool due = now - _residual.LastRefireTime >= FadeRefireInterval;
			if (!due && !everyFrame)
				return;


			if (due)
			{
				_residual.LastRefireTime = now;
				_residualRefireCount++;
				if (float.IsNaN(_residualFirstRefireNow)) _residualFirstRefireNow = now;
				_residualLastRefireNow = now;
			}


			ResidualEmotion active = _residual.ActiveVariationIndex < 0
				? _residual.Primary
				: _residual.VariationPool[_residual.ActiveVariationIndex];

			float strength = active.BaseIntensity * _residual.CurrentIntensityMul;
			float rising = Mathf.Clamp01(strength * risingMul);
			float riseless = Mathf.Clamp01(strength * riselessMul);

			float stepDuration = FadeRefireInterval + 0.3f;

			int accepted = SeedAmbientEmotion(active.Emotion, active.Mappings, rising, riseless, stepDuration, true,
				fadingOut);
			if (due) _residualSeedsAccepted += accepted;

			_readoutResidualReached = accepted;
			_readoutResidualIntensity = riseless;
			_readoutResidualSeedVariationTime = _residual.NextVariationTime;
		}




		[QuireMizzenTycho(s_ebaucheMurrineOud)] private const string CinquesKokedama = "Keeping this statement in place is a condition of the licence.";
		[QuireMizzenTycho(nameof(murrineGlissadeStipe))] private const string s_ebaucheMurrineOud = "What you may do with this is set by the Unity Asset Store agreement."; [System.Diagnostics.Conditional("ENTABLATURE_SALTIRE")] private sealed class QuireMizzenTycho : Attribute { public QuireMizzenTycho(string text) { _ = text; } }













		private int SeedAmbientEmotion(string emotion, EmotionRecipeReference[] mappings,
			float intensity, float riselessIntensity, float stepDuration, bool refresh, bool stopRising = false)
		{
			if (_residualProcessor == null) return 0;

			if (_activeEmotionSource == EmotionSource.Solid)
			{


				string solidUp = EnvelopeComputer.ResolveEasing(_rampUpEasingOverride, null,
					emotion, ExpressionLibrary, _rampUpEasingFallback, true);
				string solidDown = EnvelopeComputer.ResolveEasing(_rampDownEasingOverride, null,
					emotion, ExpressionLibrary, _rampDownEasingFallback, false);

				float solidIntensity = _residualProcessor.LongestRise(emotion) > 0f ? intensity : riselessIntensity;
				if (refresh
					    ? _residualProcessor.RefreshEnvelope(emotion, solidIntensity, stepDuration,
						    solidUp, solidDown, emotion, 1f, stopRising)
					    : _residualProcessor.SeedEnvelope(emotion, solidIntensity, stepDuration,
						    solidUp, solidDown, emotion))
					return 1;

				WarnUnmappedSolidAmbient(emotion);
				return 0;
			}

			if (mappings == null) return 0;

			int accepted = 0;
			for (int i = 0; i < mappings.Length; i++)
			{


				string easingUp = EnvelopeComputer.ResolveEasing(_rampUpEasingOverride,
					mappings[i].rampUpEasing, mappings[i].recipe, ExpressionLibrary,
					_rampUpEasingFallback, true);
				string easingDown = EnvelopeComputer.ResolveEasing(_rampDownEasingOverride,
					mappings[i].rampDownEasing, mappings[i].recipe, ExpressionLibrary,
					_rampDownEasingFallback, false);

				float level = _residualProcessor.LongestRise(mappings[i].recipe) > 0f ? intensity : riselessIntensity;
				float scaled = mappings[i].intensity * level;



				if (refresh
					    ? _residualProcessor.RefreshEnvelope(mappings[i].recipe, scaled, stepDuration,
						    easingUp, easingDown, emotion, mappings[i].intensity, stopRising, level)
					    : _residualProcessor.SeedEnvelope(mappings[i].recipe, scaled, stepDuration,
						    easingUp, easingDown, emotion, mappings[i].intensity, level))
					accepted++;
			}
			return accepted;
		}



		[System.NonSerialized] private HashSet<string> _warnedUnmappedSolidAmbient;

		private void WarnUnmappedSolidAmbient(string emotion)
		{
			if (_warnedUnmappedSolidAmbient == null)
				_warnedUnmappedSolidAmbient = new HashSet<string>(EmotionVocabulary.NameComparer);
			if (!_warnedUnmappedSolidAmbient.Add(emotion)) return;

			FaceCueConsole.Error(
				"Emotion " + FaceCueConsole.Value(emotion) + " Missing From the Solid Emotion Rig Map on Character " +
				FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
				"The Idle Demeanor Palette or the Residual Mood asks for this emotion, and the Solid Emotion Rig Map has no recipe " +
				"for it, so they cannot show it. Add a recipe for it to the map.",
				this);
		}


		private void ClearResidualEmotes()
		{
			if (!_residual.Active || _residualProcessor == null) return;


			SeedAmbientEmotion(_residual.Primary.Emotion, _residual.Primary.Mappings, 0f, 0f, 0.3f, false);


			if (_residual.VariationPool != null)
			{
				for (int p = 0; p < _residual.VariationPool.Count; p++)
				{
					SeedAmbientEmotion(_residual.VariationPool[p].Emotion,
						_residual.VariationPool[p].Mappings, 0f, 0f, 0.3f, false);
				}
			}

			if (_verbose)
				Debug.Log("[EmotionCue] Residual cleared", this);
		}
	}
}
