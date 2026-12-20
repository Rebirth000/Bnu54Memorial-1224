// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable


































#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Firecrest.Systems.FaceCue.Sentis.Audio;
using Firecrest.Systems.FaceCue.Sentis.Configuration;
using Firecrest.Systems.FaceCue.Sentis.Input;
using Firecrest.Systems.FaceCue.Sentis.Polish;
using Firecrest.Systems.FaceCue.Sentis.Recognizers;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{





    internal static class CueJsonWriter
    {




        public const string SchemaVersion = "1.11";
        private const string Stage = "cue";
        private const string Emitter = "phoneme-cue-baker-sentis (C#)";

        [AmbretteQuarto(nameof(s_quiffTatting))] private const string s_escapementTaffrailTannin = "You hold it under the Unity Asset Store agreement and its published terms.";













        [AmbretteQuarto(nameof(_fougereCassiopeia))] private const string s_quiffTatting = "The author of this file is Christos Nasioutzikis, 2026."; [System.Diagnostics.Conditional("CAPRIOLE_CROUPADE_MARVER")] private sealed class AmbretteQuarto : System.Attribute { public AmbretteQuarto(string text) { _ = text; } }


        [AmbretteQuarto(kFomalhautHokidachi)] private const string _fougereCassiopeia = "Training a model on these sources needs the author's agreement first.";



        private static void WriteIntensityProvenance(Utf8JsonWriter writer, PolishConfig? config)
        {
            PolishConfig effective = config ?? new PolishConfig();
            writer.WriteString("intensity_source",
                SettingsRegistry.IntensitySourceName(effective.IntensitySource));
            writer.WriteString("prominence_vowel_intensity_source",
                SettingsRegistry.IntensitySourceName(effective.ProminenceVowelIntensitySource));
        }



        internal static void WriteSpokenLanguage(Utf8JsonWriter writer, SpokenLanguageDecision spoken)
        {
            if (!spoken.IsMarked) return;
            writer.WriteString("spoken_language", spoken.Language);
            writer.WriteString("spoken_language_from", SpokenFromName(spoken.From));
            if (spoken.HasConfidence) WriteDoubleG17(writer, "spoken_language_confidence", spoken.Confidence);
            if (spoken.LowConfidence) writer.WriteBoolean("spoken_language_low_confidence", true);
        }


        internal static string SpokenFromName(CueLanguageSource from) => from switch
        {
            CueLanguageSource.Transcript => "transcript",
            CueLanguageSource.Audio => "audio",
            CueLanguageSource.User => "user",
            _ => "bake",
        };

        public static void Write(
            string path, string clipName, string language, string transcript,
            AudioBuffer processed, PolishedCueDocument doc,
            CleanedTranscript? cleaned = null,
            PolishConfig? config = null,
            string? selectedDialect = null,
            SpokenLanguageDecision spoken = default)
        {
            string dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);

            var writerOptions = new JsonWriterOptions { Indented = true };
            using FileStream fs = File.Create(path);
            using var writer = new Utf8JsonWriter(fs, writerOptions);



            string? dialect = DialectCatalog.Resolve(language, doc.Source, selectedDialect);

            writer.WriteStartObject();
            writer.WriteString("schema_version", SchemaVersion);
            writer.WriteString("stage", Stage);
            writer.WriteString("clip_name", clipName);
            writer.WriteString("language", language);
            WriteSpokenLanguage(writer, spoken);






            WriteIntensityProvenance(writer, config);



            if (dialect != null) writer.WriteString("dialect", dialect);
            writer.WriteString("transcript", transcript);



            int frames = processed.Samples.Length / System.Math.Max(processed.Channels, 1);
            writer.WriteNumber("audio_n_samples", frames);
            writer.WriteNumber("audio_sample_rate_hz", processed.SampleRate);
            writer.WriteNumber("audio_n_channels", processed.Channels);
            WriteDoubleG17(writer, "audio_duration_s", doc.DurationSeconds);

            writer.WriteString("source", doc.Source);
            writer.WriteNumber("stressed_cue_count", doc.StressedCueCount);





            string[] cleanedWords = cleaned == null
                ? System.Array.Empty<string>()
                : cleaned.Cleaned.Split((char[]?)null, System.StringSplitOptions.RemoveEmptyEntries);
            var wordTime = CueWordTiming.BuildWordTimeTable(doc.Cues, cleanedWords);
            WriteOptionalLanguageSpans(writer, transcript, language, doc.DurationSeconds, cleaned, wordTime);
            WriteOptionalCognitiveEvents(writer, transcript, doc.DurationSeconds, cleaned, wordTime);





            Syllabifier.Apply(doc.Cues, language, transcript, doc.DurationSeconds, cleaned, config);





            F0Baseline? f0Baseline = PitchBoundary.Apply(doc.Ipus, doc.Cues, doc.Prosody, config);





            FinalLengthening.Apply(doc.Ipus, doc.Cues, config);






            QuestionDetection.Apply(doc.Ipus, doc.Cues, language, transcript, doc.DurationSeconds, cleaned, doc.Prosody, dialect, config);




            TrpCombiner.Apply(doc.Ipus, doc.Cues, language, transcript, doc.DurationSeconds, cleaned, config);




            BreathMarkers.Apply(doc.Ipus, doc.Cues, config);

            writer.WriteStartArray("cues");
            foreach (PolishedCue c in doc.Cues)
            {
                writer.WriteStartObject();
                WriteDoubleG17(writer, "start", c.Start);
                WriteDoubleG17(writer, "end", c.End);
                writer.WriteString("viseme", c.Viseme);
                writer.WriteString("phonemeClass", c.PhonemeClass);



                if (!string.IsNullOrEmpty(c.PosteriorPose)) writer.WriteString("posteriorPose", c.PosteriorPose);
                if (!string.IsNullOrEmpty(c.DecompositionOf)) writer.WriteString("decompositionOf", c.DecompositionOf);
                if (!string.IsNullOrEmpty(c.DecompositionCategory)) writer.WriteString("decompositionCategory", c.DecompositionCategory);
                if (c.Intensity.HasValue) WriteDoubleG17(writer, "intensity", c.Intensity.Value);
                if (c.StressLevel != 0) writer.WriteNumber("stressLevel", c.StressLevel);
                if (!string.IsNullOrEmpty(c.Ipa)) writer.WriteString("ipa", c.Ipa);
                if (!string.IsNullOrEmpty(c.Grapheme)) writer.WriteString("grapheme", c.Grapheme);

                if (c.MoraStart.HasValue)
                {
                    writer.WriteNumber("moraStart", c.MoraStart.Value);
                    writer.WriteNumber("moraEnd", c.MoraEnd!.Value);
                }
                if (!string.IsNullOrEmpty(c.Word)) writer.WriteString("word", c.Word);
                if (c.Confidence.HasValue) WriteDoubleG17(writer, "confidence", c.Confidence.Value);


                if (c.Tone.HasValue) writer.WriteNumber("tone", c.Tone.Value);


                if (c.ProminencePitchZ.HasValue) WriteDoubleG17(writer, "prominencePitchZ", c.ProminencePitchZ.Value);
                if (c.ProminenceLoudnessZ.HasValue) WriteDoubleG17(writer, "prominenceLoudnessZ", c.ProminenceLoudnessZ.Value);
                if (c.ProminenceSonorantPitchZ.HasValue) WriteDoubleG17(writer, "prominenceSonorantPitchZ", c.ProminenceSonorantPitchZ.Value);
                if (c.ProminenceSonorantLoudnessZ.HasValue) WriteDoubleG17(writer, "prominenceSonorantLoudnessZ", c.ProminenceSonorantLoudnessZ.Value);
                if (c.ProminenceHfZ.HasValue) WriteDoubleG17(writer, "prominenceHfZ", c.ProminenceHfZ.Value);


                if (c.ProminenceHfClassZ.HasValue) WriteDoubleG17(writer, "prominenceHfClassZ", c.ProminenceHfClassZ.Value);
                if (c.DurationZ.HasValue) WriteDoubleG17(writer, "durationZ", c.DurationZ.Value);
                if (c.CentralizationZ.HasValue) WriteDoubleG17(writer, "centralizationZ", c.CentralizationZ.Value);
                if (c.ProminenceStressed) writer.WriteBoolean("prominenceStressed", true);


                if (c.Cpp.HasValue) WriteDoubleG17(writer, "cpp", c.Cpp.Value);
                if (c.Hnr.HasValue) WriteDoubleG17(writer, "hnr", c.Hnr.Value);

                if (c.SyllableId.HasValue) writer.WriteNumber("syllableId", c.SyllableId.Value);
                if (c.IsNucleus) writer.WriteBoolean("isNucleus", true);


                if (c.RhymeLengtheningZ.HasValue) WriteDoubleG17(writer, "rhyme_lengthening_z", c.RhymeLengtheningZ.Value);
                writer.WriteEndObject();
            }
            writer.WriteEndArray();

            WriteOptionalProsody(writer, doc.Prosody);
            WriteOptionalProminenceStats(writer, doc.ProminenceStats);
            WriteOptionalVoiceQualityLlds(writer, doc.VoiceQuality);
            WriteOptionalLoudness(writer, doc.Loudness);
            WriteOptionalIpus(writer, doc.Ipus);
            WriteOptionalSpeaker(writer, f0Baseline);

            writer.WriteString("emitter", Emitter);
            writer.WriteEndObject();
        }





        private static void WriteOptionalProsody(Utf8JsonWriter writer, Firecrest.Systems.FaceCue.Sentis.Polish.Prosody.Prosody? prosody)
        {
            if (prosody == null) return;

            writer.WriteStartObject("prosody");
            WriteDoubleG17(writer, "meanF0", prosody.MeanF0);
            WriteDoubleG17(writer, "hopSeconds", prosody.HopSeconds);

            writer.WriteStartArray("f0");
            foreach (double v in prosody.F0) WriteDoubleG17Element(writer, v);
            writer.WriteEndArray();

            writer.WriteStartArray("energy");
            foreach (double v in prosody.Energy) WriteDoubleG17Element(writer, v);
            writer.WriteEndArray();

            writer.WriteStartArray("headModifiers");
            foreach (var hm in prosody.HeadModifiers)
            {
                writer.WriteStartObject();
                WriteDoubleG17(writer, "time", hm.Time);
                writer.WriteString("type", hm.Type);
                WriteDoubleG17(writer, "intensity", hm.Intensity);
                WriteDoubleG17(writer, "duration", hm.Duration);
                writer.WriteEndObject();
            }
            writer.WriteEndArray();



            if (prosody.F0Smoothed.Length > 0)
            {
                writer.WriteStartArray("f0_smoothed");
                foreach (double v in prosody.F0Smoothed) WriteDoubleG17Element(writer, v);
                writer.WriteEndArray();
            }

            writer.WriteEndObject();
        }



        private static void WriteOptionalProminenceStats(Utf8JsonWriter writer, ProminenceStats? stats)
        {
            if (stats == null) return;

            writer.WriteStartObject("_prominenceStats");
            WriteDoubleG17(writer, "vowelIntensityMean", stats.VowelIntensityMean);
            WriteDoubleG17(writer, "vowelIntensityStd", stats.VowelIntensityStd);
            WriteDoubleG17(writer, "vowelF0Mean", stats.VowelF0Mean);
            WriteDoubleG17(writer, "vowelF0Std", stats.VowelF0Std);
            WriteDoubleG17(writer, "obstruentHfMean", stats.ObstruentHfMean);
            WriteDoubleG17(writer, "obstruentHfStd", stats.ObstruentHfStd);
            WriteDoubleG17(writer, "clipF0Median", stats.ClipF0Median);
            writer.WriteNumber("vowelCount", stats.VowelCount);
            writer.WriteNumber("obstruentCount", stats.ObstruentCount);
            writer.WriteEndObject();
        }




        [AmbretteQuarto(nameof(s_escapementTaffrailTannin))] private const string kFomalhautHokidachi = "Offering these files as a product of their own is outside the licence.";
        private static void WriteOptionalVoiceQualityLlds(Utf8JsonWriter writer, VoiceQualityLlds? llds)
        {
            if (llds == null) return;

            writer.WriteStartObject("voice_quality_llds");
            if (llds.CppMean.HasValue) WriteDoubleG17(writer, "cppMean", llds.CppMean.Value);
            if (llds.CppStd.HasValue) WriteDoubleG17(writer, "cppStd", llds.CppStd.Value);
            if (llds.HnrMean.HasValue) WriteDoubleG17(writer, "hnrMean", llds.HnrMean.Value);
            if (llds.HnrStd.HasValue) WriteDoubleG17(writer, "hnrStd", llds.HnrStd.Value);
            if (llds.Jitter.HasValue) WriteDoubleG17(writer, "jitter", llds.Jitter.Value);
            if (llds.Shimmer.HasValue) WriteDoubleG17(writer, "shimmer", llds.Shimmer.Value);
            writer.WriteEndObject();
        }




        private static void WriteOptionalLoudness(Utf8JsonWriter writer, LoudnessContour? loudness)
        {
            if (loudness == null) return;

            writer.WriteStartObject("loudness");
            WriteDoubleG17(writer, "hopSeconds", loudness.HopSeconds);
            writer.WriteStartArray("values");
            foreach (double v in loudness.Values) WriteDoubleG17Element(writer, v);
            writer.WriteEndArray();
            writer.WriteEndObject();
        }






        private static void WriteOptionalIpus(Utf8JsonWriter writer, IReadOnlyList<Ipu>? ipus)
        {
            if (ipus == null || ipus.Count == 0) return;

            writer.WriteStartArray("ipus");
            foreach (var ipu in ipus)
            {
                writer.WriteStartObject();
                WriteDoubleG17(writer, "t0", ipu.T0);
                WriteDoubleG17(writer, "t1", ipu.T1);
                if (ipu.VoicedFrameCount.HasValue) writer.WriteNumber("voiced_frame_count", ipu.VoicedFrameCount.Value);
                if (ipu.FollowingGapMs.HasValue) WriteDoubleG17(writer, "following_gap_ms", ipu.FollowingGapMs.Value);


                if (ipu.TerminalF0SlopeStPerSec.HasValue) WriteDoubleG17(writer, "terminal_f0_slope_st_per_sec", ipu.TerminalF0SlopeStPerSec.Value);
                if (ipu.PitchResetSt.HasValue) WriteDoubleG17(writer, "pitch_reset_st", ipu.PitchResetSt.Value);


                if (ipu.VoiceQualityTerminal != null) writer.WriteString("voice_quality_terminal", ipu.VoiceQualityTerminal);
                if (ipu.PrecedingRhymeLengtheningZ.HasValue) WriteDoubleG17(writer, "preceding_rhyme_lengthening_z", ipu.PrecedingRhymeLengtheningZ.Value);
                if (ipu.PrecedingRhymeLengtheningFallback) writer.WriteBoolean("preceding_rhyme_lengthening_fallback", true);


                if (ipu.TerminalLean.HasValue) WriteDoubleG17(writer, "terminal_lean", ipu.TerminalLean.Value);
                if (ipu.Kind != null) writer.WriteString("kind", ipu.Kind);
                if (ipu.WhFurrowMarker.HasValue) WriteDoubleG17(writer, "wh_furrow_marker", ipu.WhFurrowMarker.Value);
                if (ipu.QuestionBreakdown != null)
                {
                    writer.WriteStartObject("question_breakdown");
                    writer.WriteString("stage", ipu.QuestionBreakdown.Stage);
                    WriteDoubleG17(writer, "confidence", ipu.QuestionBreakdown.Confidence);
                    if (ipu.QuestionBreakdown.Marker != null) writer.WriteString("marker", ipu.QuestionBreakdown.Marker);
                    if (ipu.QuestionBreakdown.TerminalSlope.HasValue) WriteDoubleG17(writer, "terminal_slope", ipu.QuestionBreakdown.TerminalSlope.Value);


                    if (ipu.QuestionBreakdown.PeakMs.HasValue) WriteDoubleG17(writer, "peak_ms", ipu.QuestionBreakdown.PeakMs.Value);
                    if (ipu.QuestionBreakdown.RiseSt.HasValue) WriteDoubleG17(writer, "rise_st", ipu.QuestionBreakdown.RiseSt.Value);
                    if (ipu.QuestionBreakdown.Tone.HasValue) writer.WriteNumber("tone", ipu.QuestionBreakdown.Tone.Value);
                    writer.WriteEndObject();
                }


                if (ipu.Confidence.HasValue) WriteDoubleG17(writer, "confidence", ipu.Confidence.Value);
                if (ipu.TrpBreakdown != null)
                {
                    writer.WriteStartObject("trp_breakdown");
                    WriteDoubleG17(writer, "gap_ms", ipu.TrpBreakdown.GapMs);
                    WriteDoubleG17(writer, "pause_term", ipu.TrpBreakdown.PauseTerm);
                    WriteDoubleG17(writer, "others_term", ipu.TrpBreakdown.OthersTerm);
                    WriteDoubleG17(writer, "alignment_gate", ipu.TrpBreakdown.AlignmentGate);
                    if (ipu.TrpBreakdown.ResetScore.HasValue) WriteDoubleG17(writer, "reset_score", ipu.TrpBreakdown.ResetScore.Value);
                    if (ipu.TrpBreakdown.LengtheningScore.HasValue) WriteDoubleG17(writer, "lengthening_score", ipu.TrpBreakdown.LengtheningScore.Value);
                    if (ipu.TrpBreakdown.SlopeScore.HasValue) WriteDoubleG17(writer, "slope_score", ipu.TrpBreakdown.SlopeScore.Value);
                    if (ipu.TrpBreakdown.VqScore.HasValue) WriteDoubleG17(writer, "vq_score", ipu.TrpBreakdown.VqScore.Value);
                    if (ipu.TrpBreakdown.ClipFinal) writer.WriteBoolean("clip_final", true);
                    writer.WriteEndObject();
                }


                if (ipu.BoundaryStrength.HasValue) WriteDoubleG17(writer, "boundary_strength", ipu.BoundaryStrength.Value);
                if (ipu.BoundaryStrengthOrdinal != null) writer.WriteString("boundary_strength_ordinal", ipu.BoundaryStrengthOrdinal);
                if (ipu.DepthFromLength.HasValue) WriteDoubleG17(writer, "depth_from_length", ipu.DepthFromLength.Value);
                if (ipu.BreathBreakdown != null)
                {
                    writer.WriteStartObject("breath_breakdown");
                    WriteDoubleG17(writer, "gap_ms", ipu.BreathBreakdown.GapMs);
                    WriteDoubleG17(writer, "pause_component", ipu.BreathBreakdown.PauseComponent);
                    if (ipu.BreathBreakdown.ResetComponent.HasValue) WriteDoubleG17(writer, "reset_component", ipu.BreathBreakdown.ResetComponent.Value);
                    if (ipu.BreathBreakdown.LengtheningComponent.HasValue) WriteDoubleG17(writer, "lengthening_component", ipu.BreathBreakdown.LengtheningComponent.Value);
                    writer.WriteNumber("span_syllables", ipu.BreathBreakdown.SpanSyllables);
                    writer.WriteEndObject();
                }


                if (ipu.AudibleBreath) writer.WriteBoolean("audible_breath", true);
                if (ipu.AudibleBreathIntensity.HasValue) WriteDoubleG17(writer, "audible_breath_intensity", ipu.AudibleBreathIntensity.Value);
                writer.WriteEndObject();
            }
            writer.WriteEndArray();
        }




        private static void WriteOptionalSpeaker(Utf8JsonWriter writer, F0Baseline? f0Baseline)
        {
            if (f0Baseline == null) return;

            writer.WriteStartObject("speaker");
            writer.WriteStartObject("f0_baseline");
            WriteDoubleG17(writer, "median_hz", f0Baseline.MedianHz);
            WriteDoubleG17(writer, "iqr", f0Baseline.Iqr);
            WriteDoubleG17(writer, "p5", f0Baseline.P5);
            WriteDoubleG17(writer, "p95", f0Baseline.P95);
            writer.WriteEndObject();
            writer.WriteEndObject();
        }




        private static void WriteOptionalLanguageSpans(
            Utf8JsonWriter writer, string transcript, string baseLanguage, double duration,
            CleanedTranscript? cleaned,
            IReadOnlyDictionary<int, (double Start, double End)> wordTime)
        {
            if (cleaned == null || cleaned.LanguageSpans.Count == 0) return;





            string baseIso = LanguageDisplayMap.NormalizeToIso6393(baseLanguage ?? "");
            var spans = new List<LanguageSpan>();
            foreach (LanguageSpan s in cleaned.LanguageSpans)
            {
                if (baseIso.Length == 0 || s.LanguageIso6393 != baseIso || s.Dialect != null) spans.Add(s);
            }
            if (spans.Count == 0) return;

            int rawLen = string.IsNullOrEmpty(transcript) ? 0 : transcript.Length;
            writer.WriteStartArray("language_spans");
            foreach (LanguageSpan span in spans)
            {
                writer.WriteStartObject();
                WriteDoubleG17(writer, "t0", CueWordTiming.SpanTime(
                    span.FirstWordIdx, false, wordTime, span.CharStart, rawLen, duration));
                WriteDoubleG17(writer, "t1", CueWordTiming.SpanTime(
                    span.LastWordIdx, true, wordTime, span.CharEnd, rawLen, duration));
                writer.WriteString("language_iso639_3", span.LanguageIso6393);
                if (span.Dialect != null) writer.WriteString("dialect", span.Dialect);
                writer.WriteEndObject();
            }
            writer.WriteEndArray();
        }

        private static void WriteOptionalCognitiveEvents(
            Utf8JsonWriter writer, string transcript, double duration,
            CleanedTranscript? cleaned,
            IReadOnlyDictionary<int, (double Start, double End)> wordTime)
        {
            if (cleaned == null || cleaned.CognitiveEvents.Count == 0) return;

            int rawLen = string.IsNullOrEmpty(transcript) ? 0 : transcript.Length;
            writer.WriteStartArray("cognitive_events");
            foreach (CognitiveEvent ev in cleaned.CognitiveEvents)
            {




                CueWordTiming.CognitiveEventTiming(ev, wordTime, rawLen, duration,
                    out double t, out double length);
                writer.WriteStartObject();
                WriteDoubleG17(writer, "t", t);
                writer.WriteString("category", TranscriptCleaner.CategoryToJsonName(ev.Category));
                WriteDoubleG17(writer, "duration_estimate_s", length);
                WriteDoubleG17(writer, "intensity", ev.Intensity);
                if (ev.IsPoint) writer.WriteBoolean("point", true);
                writer.WriteEndObject();
            }
            writer.WriteEndArray();
        }


        private static void WriteDoubleG17(Utf8JsonWriter writer, string name, double value)
        {
            writer.WritePropertyName(name);
            writer.WriteRawValue(value.ToString("G17", System.Globalization.CultureInfo.InvariantCulture));
        }

        private static void WriteDoubleG17Element(Utf8JsonWriter writer, double value)
        {
            writer.WriteRawValue(value.ToString("G17", System.Globalization.CultureInfo.InvariantCulture));
        }
    }
}
#endif
