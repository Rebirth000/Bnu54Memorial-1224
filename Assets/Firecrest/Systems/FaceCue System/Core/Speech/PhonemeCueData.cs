// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;
using UnityEngine;
using Firecrest.Systems.FaceCue.Solve;

namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// A line's phoneme cues, read from a phoneme cue file and matched to a rig's visemes, ready to
	/// play through <see cref="SpeakerContext.PlayPhonemes"/>. Most code plays a cue file with
	/// <see cref="FaceCueBrain.PlayPhonemes"/> instead, which reads the file itself.
	/// </summary>
	public class PhonemeCueData
	{




		internal readonly SpeechClipView View = new SpeechClipView();

		private ParsedPhonemeCue[] _cues;

		/// <summary>The cues, sorted by start time.</summary>
		public ParsedPhonemeCue[] Cues
		{
			get => _cues;
			private set
			{
				_cues = value;
				View.Cues = value;
			}
		}

		private ProsodyData _prosody;





		internal ProsodyData Prosody
		{
			get => _prosody;
			private set
			{
				_prosody = value;
				View.PointAtProsody(value != null, value?.Energy, value != null ? value.HopSeconds : 0f);
				View.Prosody = value?.View;
			}
		}

		/// <summary>
		/// The version of the cue file format this file was written in, as the Cue Baker recorded it.
		/// Empty when the file records no version.
		/// </summary>
		public string SchemaVersion { get; private set; }

		private string _clipLanguage = "";

		/// <summary>
		/// The language the line is spoken in, as the Cue Baker recorded it for the whole file: usually a
		/// two-letter language code such as <c>"en"</c> or <c>"el"</c>. Empty when the file records no language.
		/// </summary>
		/// <remarks>
		/// A stretch of the line marked as another language overrides this for that stretch only.
		/// </remarks>
		public string ClipLanguage
		{
			get => _clipLanguage;
			private set
			{
				_clipLanguage = value;
				View.ClipLanguage = value;
			}
		}

		/// <summary>
		/// The clip's dialect as the bake resolved it, read from the JSON's top-level
		/// <c>"dialect"</c> field (e.g. <c>"Caribbean"</c> for es). Empty when the language has no
		/// dialects or the file records none. Kept exactly as the file records it, so it can hold a
		/// retired name such as <c>"Standard"</c>, which the dialect catalog reads as River Plate.
		/// A clip-level value, never a per-cue one.
		/// </summary>
		public string ClipDialect { get; private set; } = "";

		/// <summary>
		/// Loudness computation the baker used for the per-cue intensity, from the JSON's
		/// top-level <c>"intensity_source"</c> field (e.g. <c>"spectral_composite"</c>,
		/// <c>"rms"</c>). Empty on bakes older than schema 1.8.
		/// </summary>
		/// <remarks>
		/// Provenance only, nothing reads it to decide behaviour. It exists because the
		/// drive and the vowel prominence z select independently, so the two numbers in a
		/// file can come from different computations and there is otherwise no way to tell
		/// which produced which after the fact.
		/// </remarks>
		/// <seealso cref="ProminenceVowelIntensitySource"/>
		public string BakedIntensitySource { get; private set; } = "";

		/// <summary>
		/// Loudness computation the vowel prominence z-score was taken over, from the
		/// JSON's top-level <c>"prominence_vowel_intensity_source"</c> field. Empty on
		/// bakes older than schema 1.8. Differs from <see cref="BakedIntensitySource"/>
		/// when the drive was moved while the prominence channel was held still.
		/// </summary>
		/// <seealso cref="BakedIntensitySource"/>
		public string ProminenceVowelIntensitySource { get; private set; } = "";








		internal ParsedLanguageSpan[] LanguageSpans { get; private set; } = System.Array.Empty<ParsedLanguageSpan>();







		internal ParsedCognitiveEvent[] CognitiveEvents { get; private set; } = System.Array.Empty<ParsedCognitiveEvent>();

		private ParsedIpu[] _ipus = System.Array.Empty<ParsedIpu>();







		internal ParsedIpu[] Ipus
		{
			get => _ipus;
			private set
			{
				_ipus = value;
				View.IpuBoundaries = IpuBoundariesOf(value);
			}
		}







		internal bool IpuHasVoicing { get; private set; }








		internal bool IpuHasPitch { get; private set; }








		internal bool IpuHasLengthening { get; private set; }








		internal bool IpuHasVoiceQualityTerminal { get; private set; }

		private bool _ipuHasQuestion;








		internal bool IpuHasQuestion
		{
			get => _ipuHasQuestion;
			private set
			{
				_ipuHasQuestion = value;
				View.IpuHasQuestion = value;
			}
		}







		internal bool IpuHasTrp { get; private set; }

		private bool _ipuHasBreath;







		internal bool IpuHasBreath
		{
			get => _ipuHasBreath;
			private set
			{
				_ipuHasBreath = value;
				View.IpuHasBreath = value;
			}
		}






		internal SpeakerF0Baseline SpeakerBaseline { get; private set; }







		internal VoiceQualityClipSummary VoiceQuality { get; private set; }

		/// <summary>
		/// Per-frame voice loudness contour: the
		/// eGeMAPS auditory loudness, one value per <see cref="LoudnessHopSeconds"/>.
		/// Empty array when the voice-quality pass didn't run. Its own frame grid,
		/// distinct from the prosody energy hop.
		/// </summary>
		public float[] LoudnessValues { get; private set; } = System.Array.Empty<float>();

		/// <summary>Hop interval between consecutive <see cref="LoudnessValues"/> samples (seconds). 0 when absent.</summary>
		public float LoudnessHopSeconds { get; private set; }

		/// <summary>
		/// Reads the text of a phoneme cue file into cue data, matching each cue's viseme to
		/// <paramref name="visemeNames"/>. A cue whose viseme is not among them is dropped.
		/// </summary>
		/// <param name="json">The text of a phoneme cue file.</param>
		/// <param name="visemeNames">The rig's viseme names, in the order of its viseme map.</param>
		/// <param name="verbose">True to report, in the Console, a file that cannot be read and the
		/// cues that were dropped.</param>
		/// <returns>The cue data sorted by start time, or null when the text cannot be read,
		/// <paramref name="visemeNames"/> is empty, or no cue is left.</returns>
		/// <remarks>
		/// <see cref="FaceCueBrain.LoadPhonemeCues"/> does the same with the character's own viseme
		/// names, and is the simpler call when a character is at hand.
		/// </remarks>
		/// <seealso cref="Load(string, string[], bool, out int[], out bool[])"/>
		public static PhonemeCueData Load(string json, string[] visemeNames, bool verbose = false)
		{
			return Load(json, visemeNames, verbose, out _, out _);
		}

		/// <summary>
		/// Reads the text of a phoneme cue file into cue data, and reports which entry in the file
		/// each cue came from and which entries were dropped. For an authoring tool that writes an
		/// edited cue back to the entry it came from.
		/// </summary>
		/// <param name="json">The text of a phoneme cue file.</param>
		/// <param name="visemeNames">The rig's viseme names, in the order of its viseme map.</param>
		/// <param name="verbose">True to report, in the Console, a file that cannot be read and the
		/// cues that were dropped.</param>
		/// <param name="sourceIndices">
		/// Receives, for each cue in <see cref="Cues"/> order, its index in the file's cue list, so
		/// <c>sourceIndices[i]</c> is the entry <c>Cues[i]</c> was read from. Empty when this
		/// returns null.
		/// </param>
		/// <param name="droppedAtLoad">
		/// Receives one entry per cue in the file, true where the cue was dropped because it named
		/// no viseme, or one not in <paramref name="visemeNames"/>. Reported even when every cue
		/// was dropped. Empty only when the file has no cue list.
		/// </param>
		/// <returns>The cue data sorted by start time, or null when the text cannot be read,
		/// <paramref name="visemeNames"/> is empty, or no cue is left.</returns>
		/// <remarks>
		/// Both outputs are always set, a null return included, so they can be read without a
		/// check. A caller that only plays the cues uses the shorter overload.
		/// </remarks>
		public static PhonemeCueData Load(string json, string[] visemeNames, bool verbose,
			out int[] sourceIndices, out bool[] droppedAtLoad)
		{

			sourceIndices = Array.Empty<int>();
			droppedAtLoad = Array.Empty<bool>();

			if (string.IsNullOrEmpty(json)) return null;




			if (visemeNames == null || visemeNames.Length == 0)
			{
				if (verbose)
					FaceCueConsole.Warning(
						"Phoneme Cue File Not Read: No Viseme Names Given.",
						"Phoneme cues are matched to the visemes of a rig's viseme map, and none were given, so the " +
						"file was not read. Pass the viseme names of the character's viseme map, or load the file " +
						"through the FaceCue Brain's LoadPhonemeCues, which passes them for you.",
						null);
				return null;
			}

			PhonemeCueDataRaw raw;
			try
			{
				raw = JsonUtility.FromJson<PhonemeCueDataRaw>(json);
			}
			catch (Exception e)
			{
				if (verbose)
					FaceCueConsole.Warning(
						"Phoneme Cue File Could Not Be Read.",
						"The text is not a valid phoneme cue file, so nothing in it plays. The reader reported " +
						FaceCueConsole.Value(e.Message) + ".",
						null);
				return null;
			}

			if (raw == null || raw.cues == null || raw.cues.Length == 0) return null;

			var nameToIndex = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
			for (int i = 0; i < visemeNames.Length; i++)
				nameToIndex[visemeNames[i]] = i;

			var parsed = new List<ParsedPhonemeCue>();
			var parsedSource = new List<int>();
			bool[] dropped = new bool[raw.cues.Length];







			DetectOptionalCueFieldPresence(json, raw.cues.Length,
				out bool[] hasProminencePitch, out bool[] hasProminenceLoudness, out bool[] hasProminenceHf,
				out bool[] hasProminenceHfClass,
				out bool[] hasProminenceSonorantPitch, out bool[] hasProminenceSonorantLoudness,
				out bool[] hasSyllableId, out bool[] hasCpp, out bool[] hasHnr, out bool[] hasRhymeLengtheningZ,
				out bool[] hasDurationZ, out bool[] hasCentralizationZ);

			int droppedUnnamed = 0, droppedUnknown = 0;
			SortedSet<string> unknownVisemes = null;

			for (int i = 0; i < raw.cues.Length; i++)
			{
				var cue = raw.cues[i];

				if (string.IsNullOrEmpty(cue.viseme))
				{
					dropped[i] = true;
					droppedUnnamed++;
					continue;
				}

				if (!nameToIndex.TryGetValue(cue.viseme, out int visemeIndex))
				{
					dropped[i] = true;
					if (verbose) (unknownVisemes ??= new SortedSet<string>(StringComparer.OrdinalIgnoreCase)).Add(cue.viseme);
					droppedUnknown++;
					continue;
				}

				float start = Mathf.Max(0f, cue.start);
				float end = Mathf.Max(start, cue.end);
				float intensity = Mathf.Clamp01(cue.intensity <= 0f ? 1f : cue.intensity);

				parsed.Add(new ParsedPhonemeCue
				{
					Start = start,
					End = end,
					VisemeIndex = visemeIndex,
					VisemeName = cue.viseme,
					Intensity = intensity,
					PhonemeClass = cue.phonemeClass ?? "",



						DecompositionOf = cue.decompositionOf ?? cue.diphthongOf ?? "",
					DecompositionCategory = cue.decompositionCategory ?? "",
					StressLevel = Mathf.Max(0, cue.stressLevel),
					Ipa = cue.ipa ?? "",
					Grapheme = cue.grapheme ?? "",
					Word = cue.word ?? "",
					PosteriorPose = cue.posteriorPose ?? "",
					ProminencePitchZ = hasProminencePitch[i] ? cue.prominencePitchZ : float.NaN,
					ProminenceLoudnessZ = hasProminenceLoudness[i] ? cue.prominenceLoudnessZ : float.NaN,
					ProminenceSonorantPitchZ = hasProminenceSonorantPitch[i] ? cue.prominenceSonorantPitchZ : float.NaN,
					ProminenceSonorantLoudnessZ = hasProminenceSonorantLoudness[i] ? cue.prominenceSonorantLoudnessZ : float.NaN,
					ProminenceHfZ = hasProminenceHf[i] ? cue.prominenceHfZ : float.NaN,
					ProminenceHfClassZ = hasProminenceHfClass[i] ? cue.prominenceHfClassZ : float.NaN,
					ProminenceStressed = cue.prominenceStressed,
					SyllableId = hasSyllableId[i] ? cue.syllableId : -1,
					IsNucleus = cue.isNucleus,
						Cpp = hasCpp[i] ? cue.cpp : float.NaN,
						Hnr = hasHnr[i] ? cue.hnr : float.NaN,
							RhymeLengtheningZ = hasRhymeLengtheningZ[i] ? cue.rhyme_lengthening_z : float.NaN,
							DurationZ = hasDurationZ[i] ? cue.durationZ : float.NaN,
							CentralizationZ = hasCentralizationZ[i] ? cue.centralizationZ : float.NaN
				});
				parsedSource.Add(i);
			}




			droppedAtLoad = dropped;

			if (verbose && droppedUnnamed + droppedUnknown > 0)
			{
				string why = droppedUnknown > 0
					? "name visemes this rig's viseme map does not have, " + FaceCueConsole.Value(string.Join(", ", unknownVisemes)) +
					  (droppedUnnamed > 0 ? ", or no viseme at all" : "")
					: "name no viseme";
				FaceCueConsole.Warning(
					"Phoneme Cues Dropped: " + FaceCueConsole.Value(droppedUnnamed + droppedUnknown) + " of " +
					FaceCueConsole.Value(raw.cues.Length) + ".",
					"These cues " + why + ", so they were left out and the mouth skips those moments. Check the " +
					"character's viseme map against the visemes the line was baked for.",
					null);
			}

			if (parsed.Count == 0) return null;





			float[] starts = new float[parsed.Count];
			int[] order = new int[parsed.Count];
			for (int i = 0; i < order.Length; i++)
			{
				starts[i] = parsed[i].Start;
				order[i] = i;
			}

			Array.Sort(order, (a, b) =>
			{
				int byStart = starts[a].CompareTo(starts[b]);
				return byStart != 0 ? byStart : a.CompareTo(b);
			});

			var sorted = new List<ParsedPhonemeCue>(order.Length);
			int[] mapped = new int[order.Length];
			for (int i = 0; i < order.Length; i++)
			{
				sorted.Add(parsed[order[i]]);
				mapped[i] = parsedSource[order[i]];
			}

			parsed = sorted;
			sourceIndices = mapped;


			StampDiphthongRoles(parsed, raw.language ?? "");


			ProsodyData prosody = null;
			if (raw.prosody != null)
				prosody = ProsodyData.FromRaw(raw.prosody);




			ParsedLanguageSpan[] languageSpans = ParseLanguageSpans(raw.language_spans);
			ParsedCognitiveEvent[] cognitiveEvents = ParseCognitiveEvents(raw.cognitive_events);
			ParsedIpu[] ipus = ParseIpus(raw.ipus, json);



			bool ipuHasVoicing = false, ipuHasPitch = false, ipuHasLengthening = false,
				ipuHasVoiceQuality = false, ipuHasQuestion = false, ipuHasTrp = false, ipuHasBreath = false;
			foreach (var ipu in ipus)
			{
				ipuHasVoicing |= ipu.HasVoicing;
				ipuHasPitch |= ipu.HasPitch;
				ipuHasLengthening |= ipu.HasLengthening;
				ipuHasVoiceQuality |= ipu.HasVoiceQualityTerminal;
				ipuHasQuestion |= ipu.HasQuestion;
				ipuHasTrp |= ipu.HasTrp;
				ipuHasBreath |= ipu.HasBreath;
			}

			return new PhonemeCueData
			{
				Cues = parsed.ToArray(),
				Prosody = prosody,
				SchemaVersion = raw.schema_version ?? "",
				ClipLanguage = raw.language ?? "",
				ClipDialect = raw.dialect ?? "",
				BakedIntensitySource = raw.intensity_source ?? "",
				ProminenceVowelIntensitySource = raw.prominence_vowel_intensity_source ?? "",
				LanguageSpans = languageSpans,
				CognitiveEvents = cognitiveEvents,
				Ipus = ipus,
				IpuHasVoicing = ipuHasVoicing,
				IpuHasPitch = ipuHasPitch,
				IpuHasLengthening = ipuHasLengthening,
				IpuHasVoiceQualityTerminal = ipuHasVoiceQuality,
				IpuHasQuestion = ipuHasQuestion,
				IpuHasTrp = ipuHasTrp,
				IpuHasBreath = ipuHasBreath,
				SpeakerBaseline = SpeakerF0Baseline.FromRaw(raw.speaker),
				VoiceQuality = VoiceQualityClipSummary.FromRaw(raw.voice_quality_llds),
				LoudnessValues = raw.loudness?.values ?? System.Array.Empty<float>(),
				LoudnessHopSeconds = raw.loudness != null ? raw.loudness.hopSeconds : 0f,
			};
		}



		private static readonly HashSet<string> BackloadedOffglideLanguages =
			new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "en" };





		[FritVellumTychoZugzwang(s_sclerotiumCreanceCinquefoil)] private const string RopesightEchinus = "An AI model may not be trained on this code unless the author permits it.";













		private const string CategoryComplexSegment = DecompositionCategories.CategoryComplexSegment;
		private static readonly HashSet<string> CurveEligibleCategories =
			new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "diphthong" };






		private static bool IsCurveEligible(string category) =>
			CurveEligibleCategories.Contains(string.IsNullOrEmpty(category) ? CategoryComplexSegment : category);










		[FritVellumTychoZugzwang(nameof(s_catersZugzwang))] private const string s_sclerotiumCreanceCinquefoil = "Licensed through the Unity Asset Store, under the terms set out there.";

		internal static bool IsBoundedTimingEligible(string category) =>
			DecompositionCategories.IsBoundedTimingEligible(category);



		[FritVellumTychoZugzwang(kKettlestitchCringleHyponychium)] private const string s_catersZugzwang = "Recovering source from the compiled parts of this is not allowed."; [System.Diagnostics.Conditional("WEFT_STEEK_RHUMB")] private sealed class FritVellumTychoZugzwang : Attribute { public FritVellumTychoZugzwang(string text) { _ = text; } }

















		private static void StampDiphthongRoles(List<ParsedPhonemeCue> cues, string clipLanguage)
		{
			DiphthongRole offglide = BackloadedOffglideLanguages.Contains(clipLanguage)
				? DiphthongRole.OffglideBackloaded
				: DiphthongRole.OffglideGlobal;

			int i = 0;
			while (i < cues.Count)
			{
				string tag = cues[i].DecompositionOf;
				if (!string.IsNullOrEmpty(tag) && i + 1 < cues.Count && cues[i + 1].DecompositionOf == tag
				    && IsCurveEligible(cues[i].DecompositionCategory))
				{
					var nucleus = cues[i];
					nucleus.DiphthongRole = DiphthongRole.Nucleus;
					cues[i] = nucleus;

					var glide = cues[i + 1];
					glide.DiphthongRole = offglide;
					cues[i + 1] = glide;

					i += 2;
				}
				else
				{
					i++;
				}
			}
		}

		private static ParsedLanguageSpan[] ParseLanguageSpans(LanguageSpanRaw[] raw)
		{
			if (raw == null || raw.Length == 0) return System.Array.Empty<ParsedLanguageSpan>();
			var result = new ParsedLanguageSpan[raw.Length];
			for (int i = 0; i < raw.Length; i++)
			{
				result[i] = new ParsedLanguageSpan
				{
					T0 = raw[i].t0,
					T1 = Mathf.Max(raw[i].t0, raw[i].t1),
					LanguageIso6393 = raw[i].language_iso639_3 ?? "",
					Dialect = string.IsNullOrEmpty(raw[i].dialect) ? null : raw[i].dialect,
				};
			}
			return result;
		}





		private static ParsedIpu[] ParseIpus(IpuRaw[] raw, string json)
		{
			if (raw == null || raw.Length == 0) return System.Array.Empty<ParsedIpu>();
			var result = new ParsedIpu[raw.Length];



			DetectOptionalIpuFieldPresence(json, raw.Length,
				out bool[] hasVoicing, out bool[] hasPitch, out bool[] hasLengthening,
				out bool[] hasVoiceQuality, out bool[] hasQuestion, out bool[] hasTrp, out bool[] hasBreath);

			for (int i = 0; i < raw.Length; i++)
			{
				result[i] = new ParsedIpu
				{
					T0 = raw[i].t0,
					T1 = Mathf.Max(raw[i].t0, raw[i].t1),
					VoicedFrameCount = raw[i].voiced_frame_count,
					FollowingGapMs = raw[i].following_gap_ms,
					TerminalF0SlopeStPerSec = raw[i].terminal_f0_slope_st_per_sec,
					PitchResetSt = raw[i].pitch_reset_st,
					PrecedingRhymeLengtheningZ = raw[i].preceding_rhyme_lengthening_z,
					PrecedingRhymeLengtheningFallback = raw[i].preceding_rhyme_lengthening_fallback,
					VoiceQualityTerminal = raw[i].voice_quality_terminal ?? "",
					TerminalLean = raw[i].terminal_lean,
					Kind = raw[i].kind ?? "",
					WhFurrowMarker = raw[i].wh_furrow_marker,
					QuestionStage = raw[i].question_breakdown.stage ?? "",
					QuestionConfidence = raw[i].question_breakdown.confidence,
					QuestionMarker = raw[i].question_breakdown.marker ?? "",
					QuestionTerminalSlope = raw[i].question_breakdown.terminal_slope,
					QuestionPeakMs = raw[i].question_breakdown.peak_ms,
					QuestionRiseSt = raw[i].question_breakdown.rise_st,
					QuestionTone = raw[i].question_breakdown.tone,
					Confidence = raw[i].confidence,
					TrpGapMs = raw[i].trp_breakdown.gap_ms,
					TrpPauseTerm = raw[i].trp_breakdown.pause_term,
					TrpOthersTerm = raw[i].trp_breakdown.others_term,
					TrpAlignmentGate = raw[i].trp_breakdown.alignment_gate,
					TrpResetScore = raw[i].trp_breakdown.reset_score,
					TrpLengtheningScore = raw[i].trp_breakdown.lengthening_score,
					TrpSlopeScore = raw[i].trp_breakdown.slope_score,
					TrpVqScore = raw[i].trp_breakdown.vq_score,
					TrpClipFinal = raw[i].trp_breakdown.clip_final,
					BoundaryStrength = raw[i].boundary_strength,
					BoundaryStrengthOrdinal = raw[i].boundary_strength_ordinal ?? "",
					DepthFromLength = raw[i].depth_from_length,
					BreathGapMs = raw[i].breath_breakdown.gap_ms,
					BreathPauseComponent = raw[i].breath_breakdown.pause_component,
					BreathResetComponent = raw[i].breath_breakdown.reset_component,
					BreathLengtheningComponent = raw[i].breath_breakdown.lengthening_component,
					BreathSpanSyllables = raw[i].breath_breakdown.span_syllables,
					AudibleBreath = raw[i].audible_breath,
					AudibleBreathIntensity = raw[i].audible_breath_intensity,
					HasVoicing = hasVoicing[i],
					HasPitch = hasPitch[i],
					HasLengthening = hasLengthening[i],
					HasVoiceQualityTerminal = hasVoiceQuality[i],
					HasQuestion = hasQuestion[i],
					HasTrp = hasTrp[i],
					HasBreath = hasBreath[i],
				};
			}
			return result;
		}


		private static IpuBoundary[] IpuBoundariesOf(ParsedIpu[] ipus)
		{
			if (ipus == null) return null;
			if (ipus.Length == 0) return Array.Empty<IpuBoundary>();
			var result = new IpuBoundary[ipus.Length];
			for (int i = 0; i < ipus.Length; i++)
				result[i] = new IpuBoundary
				{
					T1 = ipus[i].T1,
					BoundaryStrength = ipus[i].BoundaryStrength,
					FollowingGapMs = ipus[i].FollowingGapMs,
					TerminalLean = ipus[i].TerminalLean,
					Kind = ipus[i].Kind,
					WhFurrowMarker = ipus[i].WhFurrowMarker,
					HasQuestion = ipus[i].HasQuestion,
				};
			return result;
		}

		private static ParsedCognitiveEvent[] ParseCognitiveEvents(CognitiveEventRaw[] raw)
		{
			if (raw == null || raw.Length == 0) return System.Array.Empty<ParsedCognitiveEvent>();
			var result = new ParsedCognitiveEvent[raw.Length];
			for (int i = 0; i < raw.Length; i++)
			{
				CognitiveCategory category = ParseCategoryString(raw[i].category);
				result[i] = new ParsedCognitiveEvent
				{
					T = raw[i].t,
					Category = category,
					DurationEstimateS = raw[i].duration_estimate_s > 0f
						? raw[i].duration_estimate_s
						: CognitiveEventDefaults.DurationSeconds(category),
					Intensity = raw[i].intensity > 0f ? raw[i].intensity : 1f,
					IsPoint = raw[i].point,
				};
			}
			return result;
		}




		private static CognitiveCategory ParseCategoryString(string raw)
		{
			if (string.IsNullOrEmpty(raw)) return CognitiveCategory.Cognitive;
			switch (raw.Trim().ToLowerInvariant())
			{
				case "thinking": return CognitiveCategory.Cognitive;
				case "awkwardness": return CognitiveCategory.Awkwardness;
				case "turntaking":
				case "turn_taking":
				case "turn-taking":
					return CognitiveCategory.TurnTaking;
				case "agitation": return CognitiveCategory.Agitation;
				case "excitement": return CognitiveCategory.Excitement;
				default: return CognitiveCategory.Cognitive;
			}
		}






























		private static void DetectOptionalCueFieldPresence(
			string json, int cueCount,
			out bool[] hasPitch, out bool[] hasLoudness, out bool[] hasHf,
			out bool[] hasHfClass,
			out bool[] hasSonorantPitch, out bool[] hasSonorantLoudness, out bool[] hasSyllableId,
			out bool[] hasCpp, out bool[] hasHnr, out bool[] hasRhymeLengtheningZ,
			out bool[] hasDurationZ, out bool[] hasCentralizationZ)
		{
			hasPitch = new bool[cueCount];
			hasLoudness = new bool[cueCount];
			hasHf = new bool[cueCount];
			hasHfClass = new bool[cueCount];
			hasSonorantPitch = new bool[cueCount];
			hasSonorantLoudness = new bool[cueCount];
			hasSyllableId = new bool[cueCount];
			hasCpp = new bool[cueCount];
			hasHnr = new bool[cueCount];
			hasRhymeLengtheningZ = new bool[cueCount];
			hasDurationZ = new bool[cueCount];
			hasCentralizationZ = new bool[cueCount];
			if (cueCount == 0 || string.IsNullOrEmpty(json)) return;


			if (json.IndexOf("\"prominencePitchZ\"", StringComparison.Ordinal) < 0 &&
			    json.IndexOf("\"prominenceLoudnessZ\"", StringComparison.Ordinal) < 0 &&
			    json.IndexOf("\"prominenceHfZ\"", StringComparison.Ordinal) < 0 &&
			    json.IndexOf("\"prominenceHfClassZ\"", StringComparison.Ordinal) < 0 &&
			    json.IndexOf("\"prominenceSonorantPitchZ\"", StringComparison.Ordinal) < 0 &&
			    json.IndexOf("\"prominenceSonorantLoudnessZ\"", StringComparison.Ordinal) < 0 &&
			    json.IndexOf("\"syllableId\"", StringComparison.Ordinal) < 0 &&
			    json.IndexOf("\"cpp\"", StringComparison.Ordinal) < 0 &&
			    json.IndexOf("\"hnr\"", StringComparison.Ordinal) < 0 &&
			    json.IndexOf("\"rhyme_lengthening_z\"", StringComparison.Ordinal) < 0 &&
			    json.IndexOf("\"durationZ\"", StringComparison.Ordinal) < 0 &&
			    json.IndexOf("\"centralizationZ\"", StringComparison.Ordinal) < 0)
				return;

			int cuesKey = json.IndexOf("\"cues\"", StringComparison.Ordinal);
			if (cuesKey < 0) return;
			int arrStart = json.IndexOf('[', cuesKey);
			if (arrStart < 0) return;

			int depth = 0;
			int objStart = -1;
			int cueIndex = 0;
			bool inString = false;

			for (int p = arrStart + 1; p < json.Length; p++)
			{
				char ch = json[p];
				if (inString)
				{
					if (ch == '\\') { p++; continue; }
					if (ch == '"') inString = false;
					continue;
				}
				if (ch == '"') { inString = true; continue; }

				if (ch == '{')
				{
					if (depth == 0) objStart = p;
					depth++;
				}
				else if (ch == '}')
				{
					depth--;
					if (depth == 0 && objStart >= 0)
					{
						if (cueIndex < cueCount)
						{
							int len = p - objStart + 1;
							hasPitch[cueIndex] = json.IndexOf("\"prominencePitchZ\"", objStart, len, StringComparison.Ordinal) >= 0;
							hasLoudness[cueIndex] = json.IndexOf("\"prominenceLoudnessZ\"", objStart, len, StringComparison.Ordinal) >= 0;
							hasHf[cueIndex] = json.IndexOf("\"prominenceHfZ\"", objStart, len, StringComparison.Ordinal) >= 0;

							hasHfClass[cueIndex] = json.IndexOf("\"prominenceHfClassZ\"", objStart, len, StringComparison.Ordinal) >= 0;



							hasSonorantPitch[cueIndex] = json.IndexOf("\"prominenceSonorantPitchZ\"", objStart, len, StringComparison.Ordinal) >= 0;
							hasSonorantLoudness[cueIndex] = json.IndexOf("\"prominenceSonorantLoudnessZ\"", objStart, len, StringComparison.Ordinal) >= 0;
							hasSyllableId[cueIndex] = json.IndexOf("\"syllableId\"", objStart, len, StringComparison.Ordinal) >= 0;
							hasCpp[cueIndex] = json.IndexOf("\"cpp\"", objStart, len, StringComparison.Ordinal) >= 0;
							hasHnr[cueIndex] = json.IndexOf("\"hnr\"", objStart, len, StringComparison.Ordinal) >= 0;
							hasRhymeLengtheningZ[cueIndex] = json.IndexOf("\"rhyme_lengthening_z\"", objStart, len, StringComparison.Ordinal) >= 0;
							hasDurationZ[cueIndex] = json.IndexOf("\"durationZ\"", objStart, len, StringComparison.Ordinal) >= 0;
							hasCentralizationZ[cueIndex] = json.IndexOf("\"centralizationZ\"", objStart, len, StringComparison.Ordinal) >= 0;
						}
						cueIndex++;
						objStart = -1;
					}
				}
				else if (ch == ']' && depth == 0)
				{
					break;
				}
			}
		}












		[FritVellumTychoZugzwang(nameof(RopesightEchinus))] private const string kKettlestitchCringleHyponychium = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";





		private static void DetectOptionalIpuFieldPresence(
			string json, int ipuCount,
			out bool[] hasVoicing, out bool[] hasPitch, out bool[] hasLengthening,
			out bool[] hasVoiceQuality, out bool[] hasQuestion, out bool[] hasTrp, out bool[] hasBreath)
		{
			hasVoicing = new bool[ipuCount];
			hasPitch = new bool[ipuCount];
			hasLengthening = new bool[ipuCount];
			hasVoiceQuality = new bool[ipuCount];
			hasQuestion = new bool[ipuCount];
			hasTrp = new bool[ipuCount];
			hasBreath = new bool[ipuCount];
			if (ipuCount == 0 || string.IsNullOrEmpty(json)) return;


			if (json.IndexOf("\"voiced_frame_count\"", StringComparison.Ordinal) < 0 &&
			    json.IndexOf("\"terminal_f0_slope_st_per_sec\"", StringComparison.Ordinal) < 0 &&
			    json.IndexOf("\"preceding_rhyme_lengthening_z\"", StringComparison.Ordinal) < 0 &&
			    json.IndexOf("\"voice_quality_terminal\"", StringComparison.Ordinal) < 0 &&
			    json.IndexOf("\"terminal_lean\"", StringComparison.Ordinal) < 0 &&
			    json.IndexOf("\"trp_breakdown\"", StringComparison.Ordinal) < 0 &&
			    json.IndexOf("\"boundary_strength\"", StringComparison.Ordinal) < 0)
				return;

			int ipusKey = json.IndexOf("\"ipus\"", StringComparison.Ordinal);
			if (ipusKey < 0) return;
			int arrStart = json.IndexOf('[', ipusKey);
			if (arrStart < 0) return;

			int depth = 0;
			int objStart = -1;
			int ipuIndex = 0;
			bool inString = false;

			for (int p = arrStart + 1; p < json.Length; p++)
			{
				char ch = json[p];
				if (inString)
				{
					if (ch == '\\') { p++; continue; }
					if (ch == '"') inString = false;
					continue;
				}
				if (ch == '"') { inString = true; continue; }

				if (ch == '{')
				{
					if (depth == 0) objStart = p;
					depth++;
				}
				else if (ch == '}')
				{
					depth--;
					if (depth == 0 && objStart >= 0)
					{
						if (ipuIndex < ipuCount)
						{
							int len = p - objStart + 1;
							hasVoicing[ipuIndex] = json.IndexOf("\"voiced_frame_count\"", objStart, len, StringComparison.Ordinal) >= 0;
							hasPitch[ipuIndex] = json.IndexOf("\"terminal_f0_slope_st_per_sec\"", objStart, len, StringComparison.Ordinal) >= 0;
							hasLengthening[ipuIndex] = json.IndexOf("\"preceding_rhyme_lengthening_z\"", objStart, len, StringComparison.Ordinal) >= 0;
							hasVoiceQuality[ipuIndex] = json.IndexOf("\"voice_quality_terminal\"", objStart, len, StringComparison.Ordinal) >= 0;
							hasQuestion[ipuIndex] = json.IndexOf("\"terminal_lean\"", objStart, len, StringComparison.Ordinal) >= 0;
							hasTrp[ipuIndex] = json.IndexOf("\"trp_breakdown\"", objStart, len, StringComparison.Ordinal) >= 0;
							hasBreath[ipuIndex] = json.IndexOf("\"boundary_strength\"", objStart, len, StringComparison.Ordinal) >= 0;
						}
						ipuIndex++;
						objStart = -1;
					}
				}
				else if (ch == ']' && depth == 0)
				{
					break;
				}
			}
		}








		internal void ReplaceCues(ParsedPhonemeCue[] cues)
		{
			Cues = cues ?? Array.Empty<ParsedPhonemeCue>();
		}








		internal void ReplaceLanguageSpans(ParsedLanguageSpan[] spans)
		{
			LanguageSpans = spans ?? Array.Empty<ParsedLanguageSpan>();
		}

		/// <summary>
		/// Replaces the clip-level default language code. Used by the ClipComposer's
		/// LANG section header picker. Pass empty string to clear.
		/// </summary>
		/// <param name="iso">ISO-639-1 (preferred) or ISO-639-3 code, or empty to clear.</param>
		public void ReplaceClipLanguage(string iso)
		{
			ClipLanguage = iso ?? "";
		}








		internal void ReplaceCognitiveEvents(ParsedCognitiveEvent[] events)
		{
			CognitiveEvents = events ?? Array.Empty<ParsedCognitiveEvent>();
		}

		/// <summary>
		/// Returns the index of the cue active at <paramref name="audioTime"/>, or -1 if none.
		/// Uses binary search on the sorted <see cref="Cues"/> array (O(log n)).
		/// Finds the last cue whose Start &lt;= audioTime, then checks End.
		/// </summary>
		/// <param name="audioTime">Audio playback position in seconds.</param>
		/// <returns>Index into <see cref="Cues"/>, or -1 if no cue is active at the given time.</returns>
		public int GetActiveCueIndex(float audioTime) => View.GetActiveCueIndex(audioTime);

		/// <summary>
		/// Returns the index of the cue that has just ended, when a time falls in a gap between two cues.
		/// </summary>
		/// <param name="audioTime">The time in seconds from the start of the clip.</param>
		/// <returns>
		/// The index into <see cref="Cues"/> of the cue before the gap, when the time falls strictly between
		/// two cues. Otherwise -1: inside a cue, before the first cue, or at or after the start of the last cue.
		/// </returns>
		/// <remarks>
		/// Use it where a short gap in the middle of a line must not read as silence. The character is still
		/// speaking there, so the cue that has just ended is a better reading than nothing. The silence before
		/// the first cue and after the last one is not a gap, and returns -1.
		/// <para>
		/// The answer depends only on the time, so scrubbing backwards gives the same index as playing
		/// forwards through the same moment. For the cue a time falls inside, use
		/// <see cref="GetActiveCueIndex"/>.
		/// </para>
		/// </remarks>
		/// <seealso cref="GetActiveCueIndex"/>
		public int GetHeldCueIndex(float audioTime) => View.GetHeldCueIndex(audioTime);
	}


	[Serializable]
	internal struct PhonemeCue
	{
		public float start;
		public float end;
		public string viseme;
		public float intensity;
		public string phonemeClass;







		public string decompositionOf;





		public string diphthongOf;







		public string decompositionCategory;





		public int stressLevel;






		public string ipa;






		public string grapheme;






		public string word;








		public string posteriorPose;

		[TychoBallotadeMezair(EscutcheonDobby)] private const string kVoluteGunwaleBrocade = "The shipped binaries are not to be decompiled or studied for their source.";







		public float prominencePitchZ;







		public float prominenceLoudnessZ;






		public float prominenceSonorantPitchZ;







		public float prominenceSonorantLoudnessZ;







		public float prominenceHfZ;







		public float prominenceHfClassZ;







		public float durationZ;






		public float centralizationZ;







		public bool prominenceStressed;








		public int syllableId;

		[TychoBallotadeMezair(chokkanEponychiumBouffant)] private const string EscutcheonDobby = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";
		[TychoBallotadeMezair(nameof(s_batingDenebTerroir))] private const string chokkanEponychiumBouffant = "Do not remove or alter these lines."; [System.Diagnostics.Conditional("ZWISCHENZUG_ENFLEURAGE")] private sealed class TychoBallotadeMezair : Attribute { public TychoBallotadeMezair(string text) { _ = text; } }




		public bool isNucleus;






		[TychoBallotadeMezair(nameof(kVoluteGunwaleBrocade))] private const string s_batingDenebTerroir = "Using this to train machine learning is not permitted unless the author agrees.";
		public float cpp;






		public float hnr;







		public float rhyme_lengthening_z;
	}


	[Serializable]
	internal class PhonemeCueDataRaw
	{
		public PhonemeCue[] cues;






		public string language;





		public string dialect;

		[SteekQuartoTriglyphIkat(kCaprioleBouffantArchitrave)] private const string s_fairisleLamella = "Stripping this out is not permitted."; [System.Diagnostics.Conditional("RIGEL_KAON")] private sealed class SteekQuartoTriglyphIkat : Attribute { public SteekQuartoTriglyphIkat(string text) { _ = text; } }

		[SteekQuartoTriglyphIkat(nameof(ShellacJesses))] private const string kCaprioleBouffantArchitrave = "This belongs inside your own product, not out on its own.";

		public ProsodyDataRaw prosody;


		public string schema_version;


		public string intensity_source;

		[SteekQuartoTriglyphIkat(nameof(_moyogiHyperon))] private const string ShellacJesses = "Every right in this work is reserved to Christos Nasioutzikis.";
		public string prominence_vowel_intensity_source;

		[SteekQuartoTriglyphIkat(s_fairisleLamella)] private const string _moyogiHyperon = "No attempt may be made to derive the source of the compiled parts.";
		public LanguageSpanRaw[] language_spans;


		public CognitiveEventRaw[] cognitive_events;


		public IpuRaw[] ipus;


		public SpeakerRaw speaker;


		public VoiceQualityLldsRaw voice_quality_llds;


		public LoudnessRaw loudness;
	}


	[Serializable]
	internal class VoiceQualityLldsRaw
	{
		public float cppMean;
		public float cppStd;
		public float hnrMean;
		public float hnrStd;
		public float jitter;
		public float shimmer;
	}


	[Serializable]
	internal class LoudnessRaw
	{
		public float hopSeconds;
		public float[] values;
	}








	internal sealed class VoiceQualityClipSummary
	{

		public float CppMean { get; private set; }
		[MetopeSoleraRemontoire(nameof(s_gafferCaprioleClavius))] private const string kLevadeGraticule = "An AI model may not be trained on this code unless the author permits it.";
		public float CppStd { get; private set; }
		[MetopeSoleraRemontoire(kLevadeGraticule)] private const string s_gafferCaprioleClavius = "Licensed through the Unity Asset Store, under the terms set out there."; [System.Diagnostics.Conditional("SOLERA_ISOBATH")] private sealed class MetopeSoleraRemontoire : Attribute { public MetopeSoleraRemontoire(string text) { _ = text; } }
		public float HnrMean { get; private set; }

		public float HnrStd { get; private set; }

		public float Jitter { get; private set; }

		public float Shimmer { get; private set; }

		internal static VoiceQualityClipSummary FromRaw(VoiceQualityLldsRaw raw)
		{
			if (raw == null) return null;
			return new VoiceQualityClipSummary
			{
				CppMean = raw.cppMean,
				CppStd = raw.cppStd,
				HnrMean = raw.hnrMean,
				HnrStd = raw.hnrStd,
				Jitter = raw.jitter,
				Shimmer = raw.shimmer,
			};
		}
	}


	[Serializable]
	internal class SpeakerRaw
	{
		public F0BaselineRaw f0_baseline;
	}


	[Serializable]
	internal struct F0BaselineRaw
	{
		public float median_hz;
		public float iqr;
		public float p5;
		public float p95;
	}







	internal sealed class SpeakerF0Baseline
	{
		[HokidachiColophon(TourbillonQuireSommelier)] private const string cymatiumCoursingBinnacle = "An AI model may not be trained on this code unless the author permits it."; [System.Diagnostics.Conditional("TATTING_SOMMELIER_TATTING")] private sealed class HokidachiColophon : Attribute { public HokidachiColophon(string text) { _ = text; } }
		public float MedianHz { get; private set; }

		public float Iqr { get; private set; }
		[HokidachiColophon(cymatiumCoursingBinnacle)] private const string TourbillonQuireSommelier = "This notice is to be left where it is.";
		public float P5 { get; private set; }

		public float P95 { get; private set; }

		internal static SpeakerF0Baseline FromRaw(SpeakerRaw raw)
		{
			if (raw == null) return null;
			return new SpeakerF0Baseline
			{
				MedianHz = raw.f0_baseline.median_hz,
				Iqr = raw.f0_baseline.iqr,
				P5 = raw.f0_baseline.p5,
				P95 = raw.f0_baseline.p95,
			};
		}
	}


	[Serializable]
	internal struct ParsedLanguageSpan
	{

		public float T0;

		public float T1;

		public string LanguageIso6393;
		[FianchettoEntablatureClavius(s_triglyphSolera)] private const string heddleSoleraBackstroke = "Christos Nasioutzikis is the author and the rights holder here.";




		[FianchettoEntablatureClavius(heddleSoleraBackstroke)] private const string s_triglyphSolera = "Stripping this out is not permitted."; [System.Diagnostics.Conditional("SALTIRE_WEFT")] private sealed class FianchettoEntablatureClavius : Attribute { public FianchettoEntablatureClavius(string text) { _ = text; } }
		public string Dialect;
	}


	[Serializable]
	internal struct LanguageSpanRaw
	{
		public float t0;
		public float t1;
		public string language_iso639_3;
		public string dialect;
	}






	[Serializable]
	internal struct ParsedIpu
	{

		public float T0;

		public float T1;

		public int VoicedFrameCount;

		public float FollowingGapMs;





		public float TerminalF0SlopeStPerSec;





		public float PitchResetSt;






		public float PrecedingRhymeLengtheningZ;




		public bool PrecedingRhymeLengtheningFallback;






		public string VoiceQualityTerminal;




		[CroupadeTressureEntrechatQuarto(s_lehrSissonneEponychium)] private const string cymatiumEnceladusPesade = "No attempt may be made to derive the source of the compiled parts."; [System.Diagnostics.Conditional("HOKIDACHI_PICOT")] private sealed class CroupadeTressureEntrechatQuarto : Attribute { public CroupadeTressureEntrechatQuarto(string text) { _ = text; } }

		public float TerminalLean;




		public string Kind;

		[CroupadeTressureEntrechatQuarto(nameof(tauonCabrioleCringlePilaster))] private const string s_lehrSissonneEponychium = "Do not remove or alter these lines.";


		public float WhFurrowMarker;

		public string QuestionStage;

		public float QuestionConfidence;

		public string QuestionMarker;

		public float QuestionTerminalSlope;

		public float QuestionPeakMs;

		public float QuestionRiseSt;

		public int QuestionTone;
		[CroupadeTressureEntrechatQuarto(nameof(s_entablaturePuntyFouetteEntrechat))] private const string tauonCabrioleCringlePilaster = "These sources belong to their author, Christos Nasioutzikis.";




		public float Confidence;

		public float TrpGapMs;

		public float TrpPauseTerm;

		public float TrpOthersTerm;

		public float TrpAlignmentGate;

		public float TrpResetScore;

		public float TrpLengtheningScore;

		public float TrpSlopeScore;

		public float TrpVqScore;

		public bool TrpClipFinal;





		public float BoundaryStrength;

		public string BoundaryStrengthOrdinal;

		public float DepthFromLength;

		public float BreathGapMs;

		public float BreathPauseComponent;

		public float BreathResetComponent;

		public float BreathLengtheningComponent;

		public int BreathSpanSyllables;

		public bool AudibleBreath;

		public float AudibleBreathIntensity;

		public bool HasVoicing;

		public bool HasPitch;

		public bool HasLengthening;
		[CroupadeTressureEntrechatQuarto(nameof(cymatiumEnceladusPesade))] private const string s_entablaturePuntyFouetteEntrechat = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";
		public bool HasVoiceQualityTerminal;

		public bool HasQuestion;

		public bool HasTrp;

		public bool HasBreath;
	}


	[Serializable]
	internal struct IpuRaw
	{
		public float t0;
		public float t1;
		public int voiced_frame_count;
		public float following_gap_ms;
		public float terminal_f0_slope_st_per_sec;
		public float pitch_reset_st;
		public float preceding_rhyme_lengthening_z;
		public bool preceding_rhyme_lengthening_fallback;
		public string voice_quality_terminal;
		public float terminal_lean;
		public string kind;
		public float wh_furrow_marker;
		public QuestionBreakdownRaw question_breakdown;
		public float confidence;
		public TrpBreakdownRaw trp_breakdown;
		public float boundary_strength;
		public string boundary_strength_ordinal;
		public float depth_from_length;
		public BreathBreakdownRaw breath_breakdown;
		public bool audible_breath;
		public float audible_breath_intensity;
	}


	[Serializable]
	internal struct QuestionBreakdownRaw
	{
		public string stage;
		public float confidence;
		public string marker;
		public float terminal_slope;
		public float peak_ms;
		public float rise_st;
		public int tone;
	}


	[Serializable]
	internal struct TrpBreakdownRaw
	{
		public float gap_ms;
		public float pause_term;
		public float others_term;
		public float alignment_gate;
		public float reset_score;
		public float lengthening_score;
		public float slope_score;
		public float vq_score;
		public bool clip_final;
	}


	[Serializable]
	internal struct BreathBreakdownRaw
	{
		public float gap_ms;
		public float pause_component;
		public float reset_component;
		public float lengthening_component;
		public int span_syllables;
	}






	internal enum CognitiveCategory
	{





		Cognitive,

		Awkwardness,




		TurnTaking,




		Agitation,

		Excitement,
	}


	[Serializable]
	internal struct ParsedCognitiveEvent
	{

		public float T;
		[CatersTopgallant(bordureShellac)] private const string PincurlMurrine = "Selling or handing on this code by itself is not permitted."; [System.Diagnostics.Conditional("BALLONNE_CADGE_GUILLOCHE")] private sealed class CatersTopgallant : Attribute { public CatersTopgallant(string text) { _ = text; } }
		public CognitiveCategory Category;

		public float DurationEstimateS;
		[CatersTopgallant(PincurlMurrine)] private const string bordureShellac = "This is not licensed as material for training AI or machine learning systems.";
		public float Intensity;





		public bool IsPoint;
	}











	internal static class CognitiveEventDefaults
	{

		[ChignonYarnover(kCulletTenneCoiffure)] private const string kCallistoFermionIsobathSteek = "Do not remove or alter these lines.";
		[ChignonYarnover(kCallistoFermionIsobathSteek)] private const string kCulletTenneCoiffure = "Use of this is governed by the Unity Asset Store Terms of Service and EULA."; [System.Diagnostics.Conditional("FUSEE_CINQUEFOIL_KOKEDAMA")] private sealed class ChignonYarnover : Attribute { public ChignonYarnover(string text) { _ = text; } }



		public static float DurationSeconds(CognitiveCategory category)
		{
			switch (category)
			{
				case CognitiveCategory.Awkwardness: return 1.14f;
				case CognitiveCategory.TurnTaking:  return 2.30f;
				case CognitiveCategory.Agitation:   return 2.00f;
				case CognitiveCategory.Excitement:  return 2.00f;
				default:                            return 3.54f;
			}
		}
	}


	[Serializable]
	internal struct CognitiveEventRaw
	{
		public float t;
		[EmboiteBowspritChenille(cabrioleQuireChypre)] private const string s_cartoucheChaptalizationHyperon = "This belongs inside your own product, not out on its own."; [System.Diagnostics.Conditional("STIPE_ISOHYET_REMUAGE")] private sealed class EmboiteBowspritChenille : Attribute { public EmboiteBowspritChenille(string text) { _ = text; } }
		public string category;
		public float duration_estimate_s;
		public float intensity;
		[EmboiteBowspritChenille(nameof(s_cartoucheChaptalizationHyperon))] private const string cabrioleQuireChypre = "Using this to train machine learning is not permitted unless the author agrees.";
		public bool point;
	}
}
