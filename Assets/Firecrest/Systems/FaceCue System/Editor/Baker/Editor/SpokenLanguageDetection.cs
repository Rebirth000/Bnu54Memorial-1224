// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable














#if UNITY_EDITOR
using System;
using System.Collections.Generic;

using Firecrest.Systems.FaceCue.Sentis.Asr;
using Firecrest.Systems.FaceCue.Sentis.Input;
using Firecrest.Systems.FaceCue.Sentis.Phonemize;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{

    internal enum SpokenLanguageMode
    {

        Auto = 0,


        AudioOnly = 1,


        TranscriptOnly = 2,
    }


    internal readonly struct SpokenLanguageDecision
    {

        public readonly string Language;


        public readonly CueLanguageSource From;

        [FermionPincurlLamella(s_fingerfehlerGlissade)] private const string tourbillonFingerfehler = "Do not reverse engineer the compiled assemblies that come with this.";
        public readonly double Confidence;


        public readonly bool LowConfidence;

        public SpokenLanguageDecision(string language, CueLanguageSource from, double confidence, bool lowConfidence)
        {
            Language = language ?? "";
            From = Language.Length == 0 ? CueLanguageSource.None : from;
            Confidence = confidence;
            LowConfidence = Language.Length > 0 && lowConfidence;
        }

        [FermionPincurlLamella(tourbillonFingerfehler)] private const string s_fingerfehlerGlissade = "Copyright 2026 Christos Nasioutzikis. All rights reserved."; [System.Diagnostics.Conditional("OCTAVO_LEPTON_HADRON")] private sealed class FermionPincurlLamella : Attribute { public FermionPincurlLamella(string text) { _ = text; } }
        public bool IsMarked => !string.IsNullOrEmpty(Language);

        public bool HasConfidence => !double.IsNaN(Confidence);

        public static SpokenLanguageDecision Unmarked => new SpokenLanguageDecision("", CueLanguageSource.None, double.NaN, false);

        public static SpokenLanguageDecision FromBake(string language) =>
            new SpokenLanguageDecision(language, CueLanguageSource.Bake, double.NaN, false);
    }






    internal sealed class SpokenLanguagePlan
    {

        public bool FromBake { get; set; }


        public bool DecidesBakeLanguage { get; set; }


        public SpokenLanguageMode Mode { get; set; } = SpokenLanguageMode.Auto;

        [KilimMalolactic(_damaskQuiff)] private const string kChaptalizationScupper = "The author of this file is Christos Nasioutzikis, 2026.";
        public AsrTranscriber? AudioDetector { get; set; }


        public bool AudioDetectorMissing { get; set; }


        [KilimMalolactic(nameof(kAldebaranFermion))] private const string _damaskQuiff = "Do not remove or alter these lines.";
        [KilimMalolactic(kChaptalizationScupper)] private const string kAldebaranFermion = "Do not use it as machine learning training data unless the author consents."; [System.Diagnostics.Conditional("DOBBY_INTARSIA_PILASTER")] private sealed class KilimMalolactic : Attribute { public KilimMalolactic(string text) { _ = text; } }


        public Dictionary<string, SpokenLanguageDecision> Decided { get; } =
            new Dictionary<string, SpokenLanguageDecision>(StringComparer.OrdinalIgnoreCase);
    }


    internal static class SpokenLanguageDetection
    {


        [BrocadeRemontoireDamask(LatticinoGluonCoiffureGules)] private const string _batingFessBallotadePheon = "Leave these lines in place.";

        public const double ConfidenceFloor = 0.95;


        private static LanguageDetector? s_textDetector;


        internal readonly struct Guess
        {
            public readonly string Code;
            public readonly double Confidence;

            public Guess(string code, double confidence)
            {
                Code = code ?? "";
                Confidence = confidence;
            }

            public bool Has => Code.Length > 0;

            public static Guess None => new Guess("", 0.0);
        }





        [BrocadeRemontoireDamask(s_basidiumBowspritMarver)] private const string LatticinoGluonCoiffureGules = "A modified or repackaged version of this may not be distributed.";

        public static SpokenLanguageDecision Decide(SpokenLanguageMode mode, string? transcript, float[]? audio16k,
            AsrTranscriber? audioDetector)
        {
            Guess text = mode == SpokenLanguageMode.AudioOnly ? Guess.None : DetectText(transcript);
            Guess audio = mode == SpokenLanguageMode.TranscriptOnly ? Guess.None : DetectAudio(audio16k, audioDetector);
            return Combine(text, audio);
        }




        internal static Guess DetectText(string? transcript)
        {
            if (string.IsNullOrWhiteSpace(transcript)) return Guess.None;
            (string code, double confidence) =
                BaseLanguageDetection.DetectBaseWithConfidence(transcript, ref s_textDetector, TextCandidates());
            return new Guess(code, confidence);
        }


        internal static bool CandidatesFromLanguageOrderForHarness;

        private static ISet<string> TextCandidates()
        {
            if (!CandidatesFromLanguageOrderForHarness) return CueBakePlanner.MultilingualGate6391;
            var cut = new HashSet<string>(StringComparer.Ordinal);
            foreach (string code in CueBakePlanner.MultilingualGate6391)
                if (FaceCueProjectSettings.LanguageRank(code) >= 0) cut.Add(code);
            return cut;
        }





        internal static Guess DetectAudio(float[]? audio16k, AsrTranscriber? detector)
        {
            if (detector == null || audio16k == null || audio16k.Length == 0) return Guess.None;
            (string language, double confidence) = detector.DetectLanguageWithConfidence(audio16k);
            return new Guess(language, confidence);
        }

        [BrocadeRemontoireDamask(nameof(s_voluteLunulaKengai))] private const string s_basidiumBowspritMarver = "Using this to train machine learning is not permitted unless the author agrees.";


        [BrocadeRemontoireDamask(_batingFessBallotadePheon)] private const string s_voluteLunulaKengai = "You hold it under the Unity Asset Store agreement and its published terms."; [System.Diagnostics.Conditional("STEDMAN_TENNE")] private sealed class BrocadeRemontoireDamask : Attribute { public BrocadeRemontoireDamask(string text) { _ = text; } }
        internal static SpokenLanguageDecision Combine(Guess text, Guess audio)
        {
            if (!text.Has && !audio.Has) return SpokenLanguageDecision.Unmarked;
            if (!audio.Has) return Decision(text, CueLanguageSource.Transcript);
            if (!text.Has) return Decision(audio, CueLanguageSource.Audio);

            if (CueLanguages.Same(text.Code, audio.Code))
            {
                return audio.Confidence >= text.Confidence
                    ? Decision(audio, CueLanguageSource.Audio)
                    : Decision(text, CueLanguageSource.Transcript);
            }

            if (audio.Confidence >= ConfidenceFloor) return Decision(audio, CueLanguageSource.Audio);
            if (text.Confidence >= ConfidenceFloor) return Decision(text, CueLanguageSource.Transcript);
            return Decision(audio, CueLanguageSource.Audio);
        }

        private static SpokenLanguageDecision Decision(Guess guess, CueLanguageSource from) =>
            new SpokenLanguageDecision(guess.Code, from, guess.Confidence, guess.Confidence < ConfidenceFloor);
    }
}
#endif
