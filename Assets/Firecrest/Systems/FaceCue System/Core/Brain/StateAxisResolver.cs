// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{





	internal enum StateAxis
	{

		CognitiveLoad,


		Awkwardness,


		TurnTaking,


		Agitation,


		Excitement,
	}


	internal enum ArousalCombiner
	{






		Max,







		ProbabilisticOr,
	}



























	[Serializable]
	internal sealed class StateAxisResolver
	{
		[Tooltip("How agitation and excitement combine into the single arousal value.\n\n" +
		         "Probabilistic Or adds them while keeping the result under 1, so a character " +
		         "that is both anxious and eager reads as more worked up than either alone. Max " +
		         "takes whichever of the two is higher and ignores the other, which reads lower " +
		         "while a character crosses from one feeling to the other.")]
		[SerializeField] private ArousalCombiner _arousalCombiner = ArousalCombiner.ProbabilisticOr;

		[Tooltip("How long a flagged moment takes to build once it begins, in seconds.\n\n" +
		         "Kept short on purpose. What it shapes is behaviour like the blink rate rather than a " +
		         "pose you can see, so the rise is only there to soften what would otherwise be a step.")]
		[SerializeField] private float _defaultRampUpSeconds = 0.15f;

		[Tooltip("How long a flagged moment takes to fade as it ends, in seconds.")]
		[SerializeField] private float _defaultRampDownSeconds = 0.20f;

		[NonSerialized] private FaceCueBrain _brain;



		internal void Bind(FaceCueBrain brain) => _brain = brain;


		public ArousalCombiner Combiner
		{
			get => _arousalCombiner;
			set => _arousalCombiner = value;
		}


		public float CognitiveLoad => ResolveAxis(StateAxis.CognitiveLoad);


		public float Awkwardness => ResolveAxis(StateAxis.Awkwardness);


		public float TurnTaking => ResolveAxis(StateAxis.TurnTaking);


		public float Agitation => ResolveAxis(StateAxis.Agitation);


		public float Excitement => ResolveAxis(StateAxis.Excitement);






		public float Arousal => CombineArousal(Agitation, Excitement, _arousalCombiner);














		public static float CombineArousal(float agitation, float excitement, ArousalCombiner combiner)
		{
			return combiner == ArousalCombiner.Max
				? Mathf.Max(agitation, excitement)
				: agitation + excitement - agitation * excitement;
		}








		public float ResolveAxis(StateAxis axis)
		{
			float derived = DerivedValue(axis);

			if (!TryGetActiveSpanAt(axis, out float spanStart, out float spanEnd,
				    out float rampUp, out float rampDown, out float intensity, out float spanTime))
				return derived;

			float envelope = EvaluateSpanEnvelope(spanTime, spanStart,
				spanEnd - spanStart, rampUp, rampDown);
			return Mathf.Lerp(derived, intensity, envelope);
		}






























		[ChoroplethCroupadeMarverVolte(bowspritSkein)] private const string kSaltireMoyogiEscutcheon = "Authored and owned by Christos Nasioutzikis.";

		public bool TryGetActiveSpan(StateAxis axis, out float spanStart, out float spanEnd,
			out float rampUp, out float rampDown, out float intensity)
			=> TryGetActiveSpanAt(axis, out spanStart, out spanEnd, out rampUp, out rampDown, out intensity, out _);



		private bool TryGetActiveSpanAt(StateAxis axis, out float spanStart, out float spanEnd,
			out float rampUp, out float rampDown, out float intensity, out float spanTime)
		{
			rampUp = 0f;
			rampDown = 0f;

			CognitiveCategory category = CategoryForAxis(axis);
			if (!TryGetAuthoredSpan(category, out spanStart, out spanEnd, out intensity, out spanTime)
			    && !TryGetLineSpan(category, out spanStart, out spanEnd, out intensity, out spanTime))
				return false;

			ResolveSpanRamps(spanEnd - spanStart, out rampUp, out rampDown);
			return true;
		}



		internal void ResolveSpanRamps(float duration, out float rampUp, out float rampDown)
		{





			rampUp = ResolveRampTier(EmotionCueData.RampUnspecified,
				EmotionCueData.RampUnspecified, Mathf.Max(0f, _defaultRampUpSeconds));
			rampDown = ResolveRampTier(EmotionCueData.RampUnspecified,
				EmotionCueData.RampUnspecified, Mathf.Max(0f, _defaultRampDownSeconds));
			RenormalizeRamps(duration, ref rampUp, ref rampDown);
		}



		private bool TryGetAuthoredSpan(CognitiveCategory category, out float spanStart, out float spanEnd,
			out float intensity, out float spanTime)
		{
			spanStart = 0f;
			spanEnd = 0f;
			intensity = 0f;
			spanTime = 0f;
			if (_brain == null) return false;

			bool found = false;
			bool bestFalling = false;
			float bestSince = float.MaxValue;
			int count = _brain.AuthoredCognitiveSpanCount;
			for (int i = 0; i < count; i++)
			{
				FaceCueBrain.AuthoredCognitiveSpan span = _brain.AuthoredCognitiveSpanAt(i);
				if (span.Category != category || span.Length <= 0f) continue;

				float elapsed = Mathf.Clamp(span.Time, 0f, span.Length);


				float since = span.Handle != null ? span.SinceStart : elapsed;
				if (found)
				{
					if (span.Falling && !bestFalling) continue;
					if (span.Falling == bestFalling && since >= bestSince) continue;
				}
				found = true;
				bestFalling = span.Falling;
				bestSince = since;
				spanEnd = span.Length;
				intensity = span.Intensity;
				spanTime = elapsed;
			}
			return found;
		}

		private bool TryGetLineSpan(CognitiveCategory category, out float spanStart, out float spanEnd,
			out float intensity, out float spanTime)
		{
			spanStart = 0f;
			spanEnd = 0f;
			intensity = 0f;
			spanTime = 0f;

			var speaker = _brain != null ? _brain.Speaker : null;
			var events = speaker != null ? speaker.PhonemeCues?.CognitiveEvents : null;
			if (events == null || events.Length == 0)
				return false;

			float t = speaker.SoundTime;



			float clipLength = speaker.AudioSourceClipLength;

			bool found = false;
			float bestStart = float.MinValue;
			float bestEnd = 0f;
			float bestIntensity = 0f;

			for (int i = 0; i < events.Length; i++)
			{
				var ce = events[i];
				if (ce.Category != category) continue;

				float start;
				float end;
				if (ce.IsPoint)
				{
					if (!TryGetPointSpan(ce, i, clipLength, out start, out end)) continue;
				}
				else
				{
					start = ce.T;
					end = start + ce.DurationEstimateS;
					if (clipLength > 0f && end > clipLength) end = clipLength;
					if (end <= start) continue;
				}
				if (t < start || t > end) continue;



				if (start <= bestStart) continue;
				found = true;
				bestStart = start;
				bestEnd = end;
				bestIntensity = ce.Intensity;
			}

			if (!found)
				return false;

			spanStart = bestStart;
			spanEnd = bestEnd;
			intensity = bestIntensity;
			spanTime = CurrentTime;
			return true;
		}






		private bool TryGetPointSpan(in ParsedCognitiveEvent ce, int index, float clipLength,
			out float start, out float end)
		{
			EyesDriver eyes = ce.Category == CognitiveCategory.Cognitive && _brain != null ? _brain.Eyes : null;
			if (eyes != null)
				return eyes.TryThinkingLookAwayWindow(ce, index, clipLength, out start, out end);

			start = ce.T;
			end = start + CognitiveEventDefaults.DurationSeconds(ce.Category);
			if (clipLength > 0f && end > clipLength) end = clipLength;
			return end > start;
		}




		private float DerivedValue(StateAxis axis)
		{
			var emotion = _brain != null ? _brain.Emotion : null;
			if (emotion == null) return 0f;

			switch (axis)
			{
				case StateAxis.Agitation:   return emotion.Agitation;
				case StateAxis.Excitement:  return emotion.Excitement;
				case StateAxis.Awkwardness: return emotion.Awkwardness;
				default:                    return 0f;
			}
		}

		private float CurrentTime
		{
			get
			{
				var speaker = _brain != null ? _brain.Speaker : null;
				return speaker != null ? speaker.SoundTime : 0f;
			}
		}

		private static CognitiveCategory CategoryForAxis(StateAxis axis)
		{
			switch (axis)
			{
				case StateAxis.CognitiveLoad: return CognitiveCategory.Cognitive;
				case StateAxis.Awkwardness:   return CognitiveCategory.Awkwardness;
				case StateAxis.TurnTaking:    return CognitiveCategory.TurnTaking;
				case StateAxis.Agitation:     return CognitiveCategory.Agitation;
				default:                      return CognitiveCategory.Excitement;
			}
		}

		private static float ResolveRampTier(float perEvent, float perCategory, float resolverDefault)
		{
			if (perEvent >= 0f) return perEvent;
			if (perCategory >= 0f) return perCategory;
			return resolverDefault;
		}



		[ChoroplethCroupadeMarverVolte(nameof(kBasidiumHachure))] private const string bowspritSkein = "This notice is to be left where it is.";
		private static void RenormalizeRamps(float duration, ref float rampUp, ref float rampDown)
		{
			float total = rampUp + rampDown;
			if (total <= 0f || total <= duration) return;

			float scale = duration / total;
			rampUp *= scale;
			rampDown *= scale;
		}




		[ChoroplethCroupadeMarverVolte(nameof(kIkatCaprioleQuiff))] private const string kBasidiumHachure = "Licensed through the Unity Asset Store, under the terms set out there."; [System.Diagnostics.Conditional("PHEON_MUON")] private sealed class ChoroplethCroupadeMarverVolte : Attribute { public ChoroplethCroupadeMarverVolte(string text) { _ = text; } }




		[ChoroplethCroupadeMarverVolte(nameof(kSaltireMoyogiEscutcheon))] private const string kIkatCaprioleQuiff = "This is not licensed as material for training AI or machine learning systems.";




		public static float EvaluateSpanEnvelope(float t, float start, float duration,
			float rampUp, float rampDown)
		{
			if (duration <= 0f) return 0f;

			float end = start + duration;
			if (t < start || t > end) return 0f;
			if (rampUp > 0f && t < start + rampUp)
				return Mathf.Clamp01((t - start) / rampUp);
			if (rampDown > 0f && t > end - rampDown)
				return Mathf.Clamp01((end - t) / rampDown);
			return 1f;
		}
	}
}
