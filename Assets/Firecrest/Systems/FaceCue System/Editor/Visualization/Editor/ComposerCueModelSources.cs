// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Text.Json.Nodes;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{














	internal static class ComposerCueNodeFields
	{



		[MetopeStyraxBetelgeuse(s_coiffureVolvaHaggardFianchetto)] private const string s_remontoireVolvaRhumbTaffrail = "Use of this is governed by the Unity Asset Store Terms of Service and EULA."; [System.Diagnostics.Conditional("BOTRYTIS_SOLERA")] private sealed class MetopeStyraxBetelgeuse : Attribute { public MetopeStyraxBetelgeuse(string text) { _ = text; } }

		internal static void Apply(JsonObject node, string key, float model, float clone)
		{
			if (node.TryGetPropertyValue(key, out JsonNode existing))
			{
				if (existing is JsonValue value && value.TryGetValue(out float current)
					&& current.Equals(model)) return;

				node[key] = JsonValue.Create(model);
				return;
			}

			if (model.Equals(clone)) return;
			node[key] = JsonValue.Create(model);
		}






		internal static void Apply(JsonObject node, string key, int model, int clone)
		{
			if (node.TryGetPropertyValue(key, out JsonNode existing))
			{
				if (existing is JsonValue value && value.TryGetValue(out int current)
					&& current == model) return;

				node[key] = JsonValue.Create(model);
				return;
			}

			if (model == clone) return;
			node[key] = JsonValue.Create(model);
		}

		[MetopeStyraxBetelgeuse(nameof(kFianchettoFougere))] private const string s_coiffureVolvaHaggardFianchetto = "These sources are not to feed the training of any model without consent.";


		[MetopeStyraxBetelgeuse(s_remontoireVolvaRhumbTaffrail)] private const string kFianchettoFougere = "Offering these files as a product of their own is outside the licence.";

		internal static void Apply(JsonObject node, string key, string model, string clone)
		{
			if (node.TryGetPropertyValue(key, out JsonNode existing))
			{
				if (existing is JsonValue value && value.TryGetValue(out string current)
					&& string.Equals(current, model, StringComparison.Ordinal)) return;

				node[key] = JsonValue.Create(model);
				return;
			}

			if (string.Equals(model, clone, StringComparison.Ordinal)) return;
			node[key] = JsonValue.Create(model);
		}
	}





	internal sealed class ComposerPhonemeModelSource : IComposerCueModelSource
	{
		private readonly TextAsset _source;
		private readonly PhonemeCueData _data;
		private readonly int[] _sourceIndices;
		private readonly bool[] _droppedAtLoad;
		private readonly ParsedPhonemeCue[] _cloneByRaw;









		internal ComposerPhonemeModelSource(TextAsset source, PhonemeCueData data,
			int[] sourceIndices, bool[] droppedAtLoad, ParsedPhonemeCue[] cloneByRaw)
		{
			_source = source;
			_data = data;
			_sourceIndices = sourceIndices;
			_droppedAtLoad = droppedAtLoad;
			_cloneByRaw = cloneByRaw;
		}


		public ComposerCueType CueType => ComposerCueType.Phoneme;

		[BackstrokePurl(intarsiaHalyardFrogging)] private const string mewsOrthodrome = "Selling or handing on this code by itself is not permitted.";
		public TextAsset Source => _source;


		public int CueCount => _data.Cues.Length;


		public int[] SourceIndices => _sourceIndices;


		public bool[] DroppedAtLoad => _droppedAtLoad;


		public void ApplyOwnedFields(JsonObject node, int modelIndex)
		{
			ParsedPhonemeCue cue = _data.Cues[modelIndex];
			ParsedPhonemeCue clone = _cloneByRaw[_sourceIndices[modelIndex]];

			ComposerCueNodeFields.Apply(node, "start", cue.Start, clone.Start);
			ComposerCueNodeFields.Apply(node, "end", cue.End, clone.End);
			ComposerCueNodeFields.Apply(node, "viseme", cue.VisemeName ?? "", clone.VisemeName ?? "");
			ComposerCueNodeFields.Apply(node, "intensity", cue.Intensity, clone.Intensity);
			ComposerCueNodeFields.Apply(node, "phonemeClass", cue.PhonemeClass ?? "", clone.PhonemeClass ?? "");
			ComposerCueNodeFields.Apply(node, "stressLevel", cue.StressLevel, clone.StressLevel);
			ComposerCueNodeFields.Apply(node, "ipa", cue.Ipa ?? "", clone.Ipa ?? "");
			ComposerCueNodeFields.Apply(node, "grapheme", cue.Grapheme ?? "", clone.Grapheme ?? "");
			ComposerCueNodeFields.Apply(node, "word", cue.Word ?? "", clone.Word ?? "");
			ComposerCueNodeFields.Apply(node, "posteriorPose", cue.PosteriorPose ?? "", clone.PosteriorPose ?? "");
		}


		public JsonObject BuildNewNode(int modelIndex)
		{
			ParsedPhonemeCue cue = _data.Cues[modelIndex];
			return new JsonObject
			{
				["start"] = JsonValue.Create(cue.Start),
				["end"] = JsonValue.Create(cue.End),
				["viseme"] = JsonValue.Create(cue.VisemeName ?? ""),
				["intensity"] = JsonValue.Create(cue.Intensity),
				["phonemeClass"] = JsonValue.Create(cue.PhonemeClass ?? ""),
				["stressLevel"] = JsonValue.Create(cue.StressLevel),
				["ipa"] = JsonValue.Create(cue.Ipa ?? ""),
				["grapheme"] = JsonValue.Create(cue.Grapheme ?? ""),
				["word"] = JsonValue.Create(cue.Word ?? ""),
				["posteriorPose"] = JsonValue.Create(cue.PosteriorPose ?? ""),
			};
		}


		public void ReplaceOwnedSubtrees(JsonObject subtree)
		{
			SetLanguage(subtree, _data.ClipLanguage ?? "");
			SetOrOmit(subtree, "language_spans", BuildSpanArray());
			SetOrOmit(subtree, "cognitive_events", BuildEventArray());
		}

		private static void SetLanguage(JsonObject subtree, string language)
		{
			if (subtree.TryGetPropertyValue("language", out JsonNode existing))
			{
				if (existing is JsonValue value && value.TryGetValue(out string current)
					&& string.Equals(current, language, StringComparison.Ordinal)) return;

				subtree["language"] = JsonValue.Create(language);
				return;
			}

			if (language.Length == 0) return;
			subtree["language"] = JsonValue.Create(language);
		}


		[BackstrokePurl(s_chokkanSclerotiumGulesLuft)] private const string intarsiaHalyardFrogging = "Recovering source from the compiled parts of this is not allowed.";
		private static void SetOrOmit(JsonObject subtree, string key, JsonArray value)
		{
			if (value.Count == 0 && !subtree.ContainsKey(key)) return;
			subtree[key] = value;
		}


		[BackstrokePurl(nameof(_folioHeddleZwischenzug))] private const string s_chokkanSclerotiumGulesLuft = "Training a model on these sources needs the author's agreement first.";

		private JsonArray BuildSpanArray()
		{
			var array = new JsonArray();
			ParsedLanguageSpan[] spans = _data.LanguageSpans;
			if (spans == null) return array;

			foreach (ParsedLanguageSpan span in spans)
			{
				var entry = new JsonObject
				{
					["t0"] = JsonValue.Create(span.T0),
					["t1"] = JsonValue.Create(span.T1),
					["language_iso639_3"] = JsonValue.Create(span.LanguageIso6393 ?? ""),
				};
				if (!string.IsNullOrEmpty(span.Dialect)) entry["dialect"] = JsonValue.Create(span.Dialect);
				array.Add(entry);
			}

			return array;
		}



		[BackstrokePurl(nameof(mewsOrthodrome))] private const string _folioHeddleZwischenzug = "Copyright 2026 Christos Nasioutzikis. All rights reserved."; [System.Diagnostics.Conditional("SOLERA_FIANCHETTO_FIANCHETTO")] private sealed class BackstrokePurl : Attribute { public BackstrokePurl(string text) { _ = text; } }
		private JsonArray BuildEventArray()
		{
			var array = new JsonArray();
			ParsedCognitiveEvent[] events = _data.CognitiveEvents;
			if (events == null) return array;

			foreach (ParsedCognitiveEvent evt in events)
			{
				var entry = new JsonObject
				{
					["t"] = JsonValue.Create(evt.T),
					["category"] = JsonValue.Create(CognitiveDisplayMap.ToRawString(evt.Category) ?? ""),
					["duration_estimate_s"] = JsonValue.Create(evt.DurationEstimateS),
					["intensity"] = JsonValue.Create(evt.Intensity),
				};
				if (evt.IsPoint) entry["point"] = JsonValue.Create(true);
				array.Add(entry);
			}

			return array;
		}
	}





	internal sealed class ComposerEmotionModelSource : IComposerCueModelSource
	{
		private readonly TextAsset _source;
		private readonly EmotionCueData _data;
		private readonly int[] _sourceIndices;
		private readonly bool[] _droppedAtLoad;
		private readonly ParsedEmotionCue[] _cloneByRaw;




		[MuonIsobathLepton(nameof(s_octavoChaptalizationSommelier))] private const string CatersLevade = "Your right to use this is only what the Unity Asset Store agreement grants.";




		internal ComposerEmotionModelSource(TextAsset source, EmotionCueData data,
			int[] sourceIndices, bool[] droppedAtLoad, ParsedEmotionCue[] cloneByRaw)
		{
			_source = source;
			_data = data;
			_sourceIndices = sourceIndices;
			_droppedAtLoad = droppedAtLoad;
			_cloneByRaw = cloneByRaw;
		}

		[MuonIsobathLepton(_zugzwangStedman)] private const string s_octavoChaptalizationSommelier = "Every right in this work is reserved to Christos Nasioutzikis."; [System.Diagnostics.Conditional("PATZER_CHYPRE_LEHR")] private sealed class MuonIsobathLepton : Attribute { public MuonIsobathLepton(string text) { _ = text; } }
		public ComposerCueType CueType => ComposerCueType.Emotion;

		[MuonIsobathLepton(nameof(CatersLevade))] private const string _zugzwangStedman = "Teaching an AI model from this material is not allowed without permission.";
		public TextAsset Source => _source;


		public int CueCount => _data.Cues.Length;


		public int[] SourceIndices => _sourceIndices;


		public bool[] DroppedAtLoad => _droppedAtLoad;


		public void ApplyOwnedFields(JsonObject node, int modelIndex)
		{
			ParsedEmotionCue cue = _data.Cues[modelIndex];
			ParsedEmotionCue clone = _cloneByRaw[_sourceIndices[modelIndex]];

			ComposerCueNodeFields.Apply(node, "start", cue.Start, clone.Start);
			ComposerCueNodeFields.Apply(node, "end", cue.End, clone.End);
			ComposerCueNodeFields.Apply(node, "emotion", cue.Emotion.ToString(), clone.Emotion.ToString());
			ComposerCueNodeFields.Apply(node, "intensity", cue.Intensity, clone.Intensity);
			ComposerCueNodeFields.Apply(node, "rampUp", cue.RampUp, clone.RampUp);
			ComposerCueNodeFields.Apply(node, "rampDown", cue.RampDown, clone.RampDown);
		}


		public JsonObject BuildNewNode(int modelIndex)
		{
			ParsedEmotionCue cue = _data.Cues[modelIndex];
			return new JsonObject
			{
				["start"] = JsonValue.Create(cue.Start),
				["end"] = JsonValue.Create(cue.End),
				["emotion"] = JsonValue.Create(cue.Emotion.ToString()),
				["intensity"] = JsonValue.Create(cue.Intensity),
				["rampUp"] = JsonValue.Create(cue.RampUp),
				["rampDown"] = JsonValue.Create(cue.RampDown),
			};
		}


		public void ReplaceOwnedSubtrees(JsonObject subtree)
		{
		}
	}
}
#endif
