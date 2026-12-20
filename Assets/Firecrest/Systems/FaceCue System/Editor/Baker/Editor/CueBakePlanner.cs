// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable








#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

using UnityEditor;
using UnityEngine;

using Firecrest.Systems.FaceCue.Sentis.Backends.OnnxRuntime;
using Firecrest.Systems.FaceCue.Sentis.Configuration;
using Firecrest.Systems.FaceCue.Sentis.CtcAligner;
using Firecrest.Systems.FaceCue.Sentis.Input;
using Firecrest.Systems.FaceCue.Sentis.Manifest;
using Firecrest.Systems.FaceCue.Sentis.Recognizers;
using Firecrest.Systems.FaceCue.Editor.Baker.Input;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{









    internal static class CueBakePlanner
    {





        public const string MultilingualTranscriptRecognizerId = "lv60_charsiu_g2p";


        public const string MultilingualFreeRecognizerId = "lv60_free";


        public const string SpreadsheetStrategyName = SpreadsheetInputStrategy.Name;


        public static readonly string[] AudioPatterns = { "*.wav", "*.ogg", "*.mp3", "*.flac" };



        private const int MaxClipsNamedInReport = 12;













        public static readonly HashSet<string> MultilingualGate6393 = new HashSet<string>(StringComparer.Ordinal)
        {
            "eng", "ell", "fra", "deu", "spa", "cmn", "jpn", "rus", "kor", "por",
            "afr", "amh", "arg", "ara", "aze", "bel", "bul", "bos", "cat", "ces",
            "cym", "dan", "epo", "est", "eus", "fas", "fin", "gle", "glg", "hin",
            "hrv", "hun", "hye", "ind", "isl", "ita", "kat", "kaz", "khm", "kur",
            "lat", "ltz", "lit", "mkd", "msa", "mlt", "nob", "nld", "ori", "pol",
            "ron", "sme", "slk", "slv", "sqi", "srp", "swa", "tam", "tha", "tgl",
            "tur", "uig", "ukr", "urd", "vie",
        };


        [NebariBetelgeusePurlParison(nameof(cadgeGulesPheon))] private const string _yamadoriFusee = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";



        public static readonly Dictionary<string, string> Iso6393To6391 = BuildIso6393To6391();


        public static readonly HashSet<string> MultilingualGate6391 = BuildGate6391();


        public static readonly Dictionary<string, string> Iso6391To6393 = BuildIso6391To6393();


        private static Firecrest.Systems.FaceCue.Sentis.Phonemize.LanguageDetector? s_langDetector;



        private static readonly Dictionary<string, bool> s_hasSpansCache = new Dictionary<string, bool>(StringComparer.Ordinal);



        private static RecognizerManifest? s_recognizerManifest;
        private static bool s_recognizerManifestWarned;

        private static Dictionary<string, string> BuildIso6393To6391()
        {
            var d = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var e in LanguageDisplayMap.Defaults)
                if (MultilingualGate6393.Contains(e.Iso6393) && !string.IsNullOrEmpty(e.Iso6391))
                    d[e.Iso6393] = e.Iso6391;
            return d;
        }

        private static HashSet<string> BuildGate6391()
        {
            var s = new HashSet<string>(StringComparer.Ordinal);
            foreach (var e in LanguageDisplayMap.Defaults)
                if (MultilingualGate6393.Contains(e.Iso6393) && !string.IsNullOrEmpty(e.Iso6391))
                    s.Add(e.Iso6391);
            return s;
        }

        private static Dictionary<string, string> BuildIso6391To6393()
        {
            var d = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var e in LanguageDisplayMap.Defaults)
                if (MultilingualGate6393.Contains(e.Iso6393) && !string.IsNullOrEmpty(e.Iso6391))
                    d[e.Iso6391] = e.Iso6393;
            return d;
        }









        public static bool IsStrategyVisible(BakeStrategy strategy)
        {
            switch (strategy)
            {
                case BakeStrategy.Accurate:
                    return true;
                case BakeStrategy.Rough:
                    return RecognizerSelection.IsStrategyVisible("Rough");
                case BakeStrategy.Crude:
#if FACECUE_OVRLIPSYNC
                    return BakerPlatformSupport.UniversalRunsHere && RecognizerSelection.IsStrategyVisible("Crude");
#else
                    return false;
#endif
                default:
                    return false;
            }
        }









        public static RecognizerManifest? GetRecognizerManifest()
        {
            if (s_recognizerManifest != null) return s_recognizerManifest;
            try
            {
                var loaded = ManifestFetcherModelAssetResolver.LoadBundledManifest();
                if (loaded != null)
                {
                    s_recognizerManifest = loaded;
                    s_recognizerManifestWarned = false;
                }
            }
            catch (Exception ex)
            {
                if (!s_recognizerManifestWarned)
                {
                    FaceCueConsole.Warning(
                        "Recognizer List Could Not Be Read.",
                        "The file that names the baker's recognizers could not be read, so the recognizer dropdown " +
                        "shows their internal names until it can. Reimport the FaceCue package if this stays. The " +
                        "reader reported: " + FaceCueConsole.Value(ex.Message),
                        null);
                    s_recognizerManifestWarned = true;
                }
            }
            return s_recognizerManifest;
        }








        public static void SortForDropdown(List<RecognizerCatalog.Entry> available, string language)
        {
            RecognizerManifest? manifest = GetRecognizerManifest();
            if (manifest == null) return;
            available.Sort((a, b) =>
            {
                var ea = manifest.GetEntry(a.Name);
                var eb = manifest.GetEntry(b.Name);
                int oa = ea?.Order ?? int.MaxValue;
                int ob = eb?.Order ?? int.MaxValue;
                if (oa != ob) return oa.CompareTo(ob);
                string la = ea?.ResolveDisplayName(language) ?? a.Name;
                string lb = eb?.ResolveDisplayName(language) ?? b.Name;
                return string.Compare(la, lb, StringComparison.Ordinal);
            });
        }




        public static List<string> AvailableRecognizers(string language)
        {
            var available = Firecrest.Systems.FaceCue.Editor.Baker.RecognizerSelection
                .GetAvailableFor(language).ToList();
            SortForDropdown(available, language);
            return available.Select(e => e.Name).ToList();
        }









        public static string RecognizerOfKind(string language, bool transcriptDecoder, out bool fellBack)
        {
            var available = Firecrest.Systems.FaceCue.Editor.Baker.RecognizerSelection
                .GetAvailableFor(language).ToList();
            fellBack = false;
            if (available.Count == 0) return string.Empty;
            SortForDropdown(available, language);
            foreach (RecognizerCatalog.Entry entry in available)
                if (entry.RequiresTranscript == transcriptDecoder) return entry.Name;
            fellBack = true;
            return available[0].Name;
        }












        public static string ReconcileRecognizer(string language, string? current)
        {
            var available = Firecrest.Systems.FaceCue.Editor.Baker.RecognizerSelection
                .GetAvailableFor(language).ToList();
            if (available.Count == 0) return string.Empty;
            SortForDropdown(available, language);
            if (string.IsNullOrEmpty(current) || available.FindIndex(e => e.Name == current) < 0)
                return available[0].Name;
            return current!;
        }







        public static InferenceProvider ReconcileBackend(string? persisted)
        {
            var built = OnnxRuntimeProviders.BuildProviders;
            if (built.Count == 0) return InferenceProvider.Cpu;

            if (!string.IsNullOrEmpty(persisted) &&
                Enum.TryParse<InferenceProvider>(persisted, out var parsed) &&
                built.Contains(parsed))
            {
                return parsed;
            }

            return CudaProviderLoader.ActiveProvider;
        }




        public static string EffectiveRecognizerId(CueBakerInputs inputs) =>
            inputs.Strategy == BakeStrategy.Rough
                ? (inputs.MultilingualTranscript ? MultilingualTranscriptRecognizerId : MultilingualFreeRecognizerId)
                : (string.IsNullOrEmpty(inputs.RecognizerName) ? "lv60" : inputs.RecognizerName);






        [NebariBetelgeusePurlParison(_bordureCadgeEscapementYamadori)] private const string cadgeGulesPheon = "Removing or changing this text is not allowed."; [System.Diagnostics.Conditional("HYPHA_FOLIO")] private sealed class NebariBetelgeusePurlParison : Attribute { public NebariBetelgeusePurlParison(string text) { _ = text; } }







        public static string RecognizerIdForClip(CueBakerInputs inputs, string transcript)
        {
            if (inputs.CrossLanguage == CrossLanguageStrategy.Ignore) return EffectiveRecognizerId(inputs);
            if (!RequiresTranscript(inputs)) return EffectiveRecognizerId(inputs);
            if (!TranscriptSwitchesLanguage(inputs, transcript)) return EffectiveRecognizerId(inputs);
            return MultilingualTranscriptRecognizerId;
        }














        public static bool TranscriptSwitchesLanguage(CueBakerInputs inputs, string transcript)
        {
            if (string.IsNullOrWhiteSpace(transcript)) return false;
            string language = inputs.Strategy == BakeStrategy.Rough ? "" : inputs.Language;
            string key = language + "\u0001" + transcript;
            if (s_hasSpansCache.TryGetValue(key, out bool cached)) return cached;

            bool has;
            try
            {
                CleanedTranscript cleaned = TranscriptCleaner.Clean(transcript);
                has = cleaned != null && LanguageSpanDialects.HasOtherLanguage(cleaned, language);
            }
            catch (Exception)
            {
                has = false;
            }

            if (s_hasSpansCache.Count > 512) s_hasSpansCache.Clear();
            s_hasSpansCache[key] = has;
            return has;
        }








        public static string BakeDialect(CueBakerInputs inputs) =>
            inputs.Strategy == BakeStrategy.Rough ? "" : inputs.Dialect;









        public static string BakeLanguageForClip(CueBakerInputs inputs, string transcript)
        {
            if (inputs.Strategy != BakeStrategy.Rough) return inputs.Language;
            if (!inputs.MultilingualTranscript) return "mul";
            string? iso3 = inputs.MultilingualAuto ? DetectMultilingualIso(transcript) : inputs.MultilingualManualIso;
            return Iso6393To6391.TryGetValue(iso3 ?? "", out var code) ? code : "en";
        }














        public static string? OneBatchLanguageName(BakeStrategy strategy, string language, bool multilingualTranscript,
            bool multilingualAuto, string multilingualIso)
        {
            switch (strategy)
            {
                case BakeStrategy.Accurate:
                    int i = Array.IndexOf(BakerLanguageRegistry.Codes, language);
                    return i >= 0 ? BakerLanguageRegistry.Labels[i] : language;
                case BakeStrategy.Rough:
                    return multilingualTranscript && !multilingualAuto ? LanguageDisplayMap.ResolveDisplayName(multilingualIso) : null;
                default:
                    return null;
            }
        }








        public static string? OneBatchLanguageCode(BakeStrategy strategy, string language, bool multilingualTranscript,
            bool multilingualAuto, string multilingualIso)
        {
            switch (strategy)
            {
                case BakeStrategy.Accurate:
                    return language;
                case BakeStrategy.Rough:
                    return multilingualTranscript && !multilingualAuto && Iso6393To6391.TryGetValue(multilingualIso, out string code)
                        ? code : null;
                default:
                    return null;
            }
        }




        public static bool SpokenLanguageFromBake(CueBakerInputs inputs) =>
            inputs.Strategy == BakeStrategy.Accurate
            || (inputs.Strategy == BakeStrategy.Rough && inputs.MultilingualTranscript && !inputs.MultilingualAuto);










        public static SpokenLanguagePlan PlanSpokenLanguage(CueBakerInputs inputs, ManifestFetcherModelAssetResolver? manifest)
        {
            var plan = new SpokenLanguagePlan
            {
                FromBake = SpokenLanguageFromBake(inputs),
                Mode = inputs.LanguageDetection,
            };
            if (plan.FromBake) return plan;

            plan.DecidesBakeLanguage = inputs.Strategy == BakeStrategy.Rough && inputs.MultilingualTranscript;
            if (plan.Mode == SpokenLanguageMode.TranscriptOnly) return plan;

            if (manifest != null && AsrTranscriptGenerator.IsModelAvailable(manifest))
                plan.AudioDetector = AsrTranscriptGenerator.GetSession(manifest, inputs.Backend).Transcriber;
            else
                plan.AudioDetectorMissing = true;
            return plan;
        }









        public static string? DetectMultilingualIso(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return null;
            try
            {
                string? code1 = BaseLanguageDetection.DetectBase(text, ref s_langDetector, MultilingualGate6391);
                if (code1 is { Length: > 0 } && Iso6391To6393.TryGetValue(code1, out string iso3))
                    return iso3;
            }
            catch (Exception ex)
            {
                FaceCueConsole.Warning(
                    "Language Not Detected.",
                    "The language detector stopped with an error, so the line is read as English. Pick the line's " +
                    "language by hand instead of Auto. The detector reported: " + FaceCueConsole.Value(ex.Message),
                    null);
            }
            return null;
        }












        public static bool RequiresTranscript(CueBakerInputs inputs)
        {
            if (inputs.Strategy == BakeStrategy.Crude) return false;
            if (inputs.Strategy == BakeStrategy.Rough) return inputs.MultilingualTranscript;
            if (string.IsNullOrEmpty(inputs.RecognizerName)) return true;
            try { return RecognizerCatalog.GetByName(inputs.RecognizerName).RequiresTranscript; }
            catch { return true; }
        }











        public static bool ReadsTranscript(CueBakerInputs inputs) => RequiresTranscript(inputs) || inputs.UseTranscript;







        public static string ReadTxtSidecar(string audioPath, bool logIfMissing)
        {
            string sidecar = Path.ChangeExtension(audioPath, ".txt");
            if (!File.Exists(sidecar))
            {
                if (logIfMissing)
                    FaceCueConsole.Warning(
                        "Transcript Not Found for Clip " + FaceCueConsole.Value(Path.GetFileNameWithoutExtension(audioPath)) + ".",
                        "The Transcript section's Source is TXT Sidecar, which reads a text file with the audio's name next to " +
                        "the audio, and there is none at " + FaceCueConsole.Value(sidecar) + ". Add the transcript " +
                        "there, or pick another Source.",
                        null);
                return "";
            }

            try
            {
                return File.ReadAllText(sidecar, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                FaceCueConsole.Warning(
                    "Transcript Could Not Be Read for Clip " + FaceCueConsole.Value(Path.GetFileNameWithoutExtension(audioPath)) + ".",
                    "The transcript file " + FaceCueConsole.Value(sidecar) + " could not be opened, so the transcript " +
                    "is left as it was. Check that no other program holds it. The reader reported: " +
                    FaceCueConsole.Value(ex.Message),
                    null);
                return "";
            }
        }











        public static string ReadCsvRow(string csvPath, string audioPath, bool logIfMissing, bool warnMissingRow = true,
            SpreadsheetMapping? mapping = null)
        {
            if (string.IsNullOrEmpty(csvPath) || !File.Exists(csvPath))
            {
                if (logIfMissing)
                {
                    FaceCueConsole.Warning(
                        "Spreadsheet Not Found for Clip " + FaceCueConsole.Value(Path.GetFileNameWithoutExtension(audioPath)) + ".",
                        "The Transcript section's Source is Spreadsheet, and " +
                        (string.IsNullOrEmpty(csvPath)
                            ? "no spreadsheet is picked"
                            : "the spreadsheet " + FaceCueConsole.Value(csvPath) + " is not there") +
                        ", so no transcript was read. Pick the spreadsheet in the baker.",
                        null);
                }
                return "";
            }

            string targetClipId = Path.GetFileNameWithoutExtension(audioPath);
            SpreadsheetLines? lines = SpreadsheetCache.Read(csvPath, mapping, out string? error);
            if (lines == null)
            {
                FaceCueConsole.Warning(
                    "Spreadsheet Could Not Be Read for Clip " + FaceCueConsole.Value(targetClipId) + ".",
                    "The file " + FaceCueConsole.Value(csvPath) + " could not be read as a spreadsheet, so no transcript was " +
                    "taken from it. Check that the right file is picked. The reader reported: " + FaceCueConsole.Value(error ?? ""),
                    null);
                return "";
            }
            if (lines.Setup != SpreadsheetSetup.Ready)
            {
                if (logIfMissing)
                {
                    FaceCueConsole.Warning(
                        "Spreadsheet Columns Not Set for Clip " + FaceCueConsole.Value(targetClipId) + ".",
                        "The file " + FaceCueConsole.Value(csvPath) + " has no column set for the audio's name or for its " +
                        "text, so no transcript was read. " + SpreadsheetRows.SetupMessage(lines.Setup),
                        null);
                }
                return "";
            }

            foreach (SpreadsheetLine line in lines.Lines)
            {
                if (string.Equals(line.Name, targetClipId, StringComparison.OrdinalIgnoreCase)) return line.Text;
            }
            if (warnMissingRow)
            {
                FaceCueConsole.Warning(
                    "No Spreadsheet Line for Clip " + FaceCueConsole.Value(targetClipId) + ".",
                    "The file " + FaceCueConsole.Value(csvPath) + " has no line whose name is the audio's name, so no " +
                    "transcript was read. Add a line for the clip, or check that its Audio Column holds the audio " +
                    "file's name.",
                    null);
            }
            return "";
        }








        public static string[] ListCsvNames(string? folder)
        {
            if (string.IsNullOrEmpty(folder) || !Directory.Exists(folder)) return Array.Empty<string>();
            var names = new List<string>();

            foreach (string file in Directory.GetFiles(folder, "*", SearchOption.TopDirectoryOnly))
            {
                string name = Path.GetFileName(file);
                if (name.StartsWith("~$", StringComparison.Ordinal)) continue;
                if (!name.EndsWith(".csv", StringComparison.OrdinalIgnoreCase) && !Spreadsheet.IsWorkbook(name)) continue;
                names.Add(name);
            }
            names.Sort(StringComparer.Ordinal);
            return names.ToArray();
        }






        public static string PickAutoCsv(string[] names, string folder, string selected)
        {
            if (names.Length == 0) return "";
            string sel = Array.IndexOf(names, selected) >= 0 ? selected : names[0];
            return Path.Combine(folder, sel);
        }






        public static string SingleCsvPath(CueBakerInputs inputs, string audioPath, Func<string, string[]> listCsv)
        {
            if (!inputs.SingleCsvAuto) return inputs.SingleCsvPath;
            string folder = string.IsNullOrEmpty(audioPath) ? "" : (Path.GetDirectoryName(audioPath) ?? "");
            return PickAutoCsv(listCsv(folder), folder, inputs.SingleCsvAutoSel);
        }






        public static string BatchTranscriptPath(CueBakerInputs inputs, string? strategyName, Func<string, string[]> listCsv)
        {
            string name = strategyName ?? inputs.BatchStrategyName;
            return inputs.BatchCsvAuto && string.Equals(name, SpreadsheetStrategyName, StringComparison.Ordinal)
                ? PickAutoCsv(listCsv(inputs.BatchAudioPath), inputs.BatchAudioPath, inputs.BatchCsvAutoSel)
                : inputs.BatchTranscriptPath;
        }






        public static IInputStrategy? ResolveBatchStrategy(string? name)
        {
            IReadOnlyList<IInputStrategy> strategies = InputStrategyRegistry.Discover();
            if (name == SpreadsheetInputStrategy.LegacyName) name = SpreadsheetInputStrategy.Name;
            for (int i = 0; i < strategies.Count; i++)
            {
                if (strategies[i].DisplayName == name) return strategies[i];
            }
            return strategies.Count > 0 ? strategies[0] : null;
        }








        public static bool ApplySubfolderNeed(CueBakerInputs inputs, IInputStrategy? strategy)
        {
            if (!(strategy is IFolderAwareTranscriptSource aware)) return false;
            aware.UseFolder(inputs.BatchAudioPath, inputs.BatchIncludeSubfolders);
            if (inputs.BatchIncludeSubfolders || !aware.NeedsSubfolders) return false;
            inputs.BatchIncludeSubfolders = true;
            aware.UseFolder(inputs.BatchAudioPath, true);
            return true;
        }


        private static readonly StringComparer AudioPathComparer = StringComparer.OrdinalIgnoreCase;

        private static string AudioPathKey(string audioPath) => Path.GetFullPath(audioPath);













        internal static Clip? FindClipForAudio(IEnumerable<Clip> clips, string audioPath)
        {
            if (string.IsNullOrEmpty(audioPath)) return null;
            string key = AudioPathKey(audioPath);
            string stem = Path.GetFileNameWithoutExtension(audioPath);
            Clip? byName = null;
            foreach (Clip clip in clips)
            {
                if (!string.IsNullOrEmpty(clip.AudioPath) && AudioPathComparer.Equals(AudioPathKey(clip.AudioPath), key))
                    return clip;
                if (byName == null && clip.ClipId == stem) byName = clip;
            }
            return byName;
        }










        public static IEnumerable<Clip> DiscoverAudioOnly(string? audioFolder, bool includeSubfolders = false)
        {
            foreach (string file in FolderListing.List(audioFolder, includeSubfolders, FolderListing.AudioExtensions,
                         oneFilePerName: false).Files)
                yield return new Clip(ClipId: Path.GetFileNameWithoutExtension(file), Transcript: "", AudioPath: file);
        }





        public readonly struct BatchOutputLayout
        {
            private readonly bool _beside;
            private readonly string _outputDir;
            private readonly string _audioRoot;
            private readonly bool _keepSubfolders;



            public BatchOutputLayout(CueBakerInputs inputs)
            {
                _beside = inputs.OutputBesideSource || string.IsNullOrEmpty(inputs.OutputDir);
                _outputDir = inputs.OutputDir;
                _audioRoot = string.IsNullOrEmpty(inputs.BatchAudioPath) ? "" : TtsEditorPaths.ToAbsoluteUnderProject(inputs.BatchAudioPath);
                _keepSubfolders = inputs.BatchIncludeSubfolders && inputs.KeepSubfolders;
            }


            [LevadeLuftToponym(deckleTourbillonTerroir)] private const string fouetteDamaskVolute = "This is supplied under the Unity Asset Store Terms of Service and its EULA."; [System.Diagnostics.Conditional("FOLIO_FUTTOCK")] private sealed class LevadeLuftToponym : Attribute { public LevadeLuftToponym(string text) { _ = text; } }
            [LevadeLuftToponym(nameof(fouetteDamaskVolute))] private const string deckleTourbillonTerroir = "These sources are not to feed the training of any model without consent.";



            public string FolderFor(string audioPath) =>
                _beside
                    ? Path.GetDirectoryName(audioPath) ?? ""
                    : FolderListing.OutputFolderFor(audioPath, _audioRoot, _outputDir, _keepSubfolders);
        }


        [NebariBetelgeusePurlParison(nameof(_kaonBating))] private const string _bordureCadgeEscapementYamadori = "The shipped binaries are not to be decompiled or studied for their source.";




        public static IReadOnlyList<string> ListBatchAudio(CueBakerInputs inputs) =>
            FolderListing.List(inputs.BatchAudioPath, inputs.BatchIncludeSubfolders, FolderListing.AudioExtensions,
                oneFilePerName: false).Files;






















        public static List<Clip> DiscoverBatch(CueBakerInputs inputs, IInputStrategy strategy, string transcriptPath)
        {
            if (!RequiresTranscript(inputs))
            {
                var audio = new List<Clip>(DiscoverAudioOnly(inputs.BatchAudioPath, inputs.BatchIncludeSubfolders));

                bool sourceNames = strategy is ITranscriptSourceOther;
                if ((!inputs.UseTranscript && !sourceNames) || audio.Count == 0) return audio;

                var found = new Dictionary<string, Clip>(AudioPathComparer);
                try
                {
                    foreach (Clip c in DiscoverPaired(inputs, strategy, transcriptPath))
                        found[AudioPathKey(c.AudioPath)] = c;
                }
                catch (Exception)
                {

                    return audio;
                }
                for (int i = 0; i < audio.Count; i++)
                {
                    if (!found.TryGetValue(AudioPathKey(audio[i].AudioPath), out Clip c)) continue;
                    audio[i] = audio[i] with
                    {
                        ClipId = sourceNames ? c.ClipId : audio[i].ClipId,
                        Transcript = inputs.UseTranscript ? c.Transcript : audio[i].Transcript,
                    };
                }
                return audio;
            }

            return FindTranscripts(inputs, strategy, transcriptPath);
        }










        public static List<Clip> FindTranscripts(CueBakerInputs inputs, IInputStrategy strategy, string transcriptPath) =>
            new List<Clip>(DiscoverPaired(inputs, strategy, transcriptPath));





        public static string CoverageRowText(int covered, int total) =>
            total == 0 ? "No Audio Files Found" : covered + " of " + total + " Clips Covered";





        public static void CoverageNotes(TranscriptSourceReport? report, out string? mayDiffer, out string? withoutAudio)
        {
            int differ = 0;
            int orphans = 0;
            if (report != null)
            {
                foreach (TranscriptSourceReportLine line in report.Lines)
                {
                    if (line.Effect == TranscriptReportEffect.MayDiffer) differ += line.Count;
                    else if (line.Effect == TranscriptReportEffect.WithoutAudio) orphans += line.Count;
                }
                if (report.TranscriptsThatMayDiffer is int once) differ = once;
            }
            mayDiffer = differ <= 0 ? null : differ == 1 ? "1 Transcript May Differ" : differ + " Transcripts May Differ";
            withoutAudio = orphans <= 0 ? null : orphans == 1 ? "1 Transcript Without Audio" : orphans + " Transcripts Without Audio";
        }






        public static string CoverageStatus(int covered, int total, bool transcriptRequired)
        {
            if (covered == 0)
            {
                if (total == 0) return "No audio files found in the audio path.";
                return transcriptRequired
                    ? $"0/{total} clips covered, nothing to bake."
                    : $"0/{total} clips covered, every clip bakes from its audio alone.";
            }
            if (total > 0 && covered < total)
                return transcriptRequired
                    ? $"{covered}/{total} clips covered, the rest will not be baked."
                    : $"{covered}/{total} clips covered, the rest bake from their audio alone.";
            return total > 0 ? $"{covered}/{total} clips covered." : $"{covered} clips covered.";
        }


        private static IEnumerable<Clip> DiscoverPaired(CueBakerInputs inputs, IInputStrategy strategy, string transcriptPath)
        {

            if (strategy is ITranscriptSourceOther other)
            {
                if (other is IFolderAwareTranscriptSource aware) aware.UseFolder(inputs.BatchAudioPath, inputs.BatchIncludeSubfolders);
                return ToClips(other.FindClips(ListBatchAudio(inputs)));
            }
            if (strategy is IFolderListedStrategy named) named.UseFolder(inputs.BatchAudioPath, inputs.BatchIncludeSubfolders);
            if (strategy is SpreadsheetInputStrategy sheet)
            {
                if (string.IsNullOrEmpty(transcriptPath)) return Array.Empty<Clip>();
                return sheet.FindClips(ListBatchAudio(inputs), transcriptPath, inputs.SheetMapping);
            }
            if (strategy is IFolderListedStrategy listed)
            {
                if (strategy.SecondaryPathLabel != null && string.IsNullOrEmpty(transcriptPath)) return Array.Empty<Clip>();
                return listed.FindClips(ListBatchAudio(inputs), strategy.SecondaryPathLabel != null ? transcriptPath : null);
            }
            bool audioInSecondary = strategy.SecondaryPathLabel != null;
            string primary = audioInSecondary ? transcriptPath : inputs.BatchAudioPath;
            string? secondary = audioInSecondary ? inputs.BatchAudioPath : null;
            if (audioInSecondary && string.IsNullOrEmpty(primary)) return Array.Empty<Clip>();
            return strategy.Discover(primary, secondary);
        }

        private static List<Clip> ToClips(IEnumerable<TranscriptClip> found)
        {
            var clips = new List<Clip>();
            foreach (TranscriptClip clip in found)
                if (clip != null) clips.Add(clip.ToClip());
            return clips;
        }
















        public static string? TranscriptSourceProblem(CueBakerInputs inputs, IInputStrategy strategy, string transcriptPath)
        {
            if (RequiresTranscript(inputs) || !inputs.UseTranscript) return null;
            if (strategy.SecondaryPathLabel == null) return null;
            if (string.IsNullOrEmpty(transcriptPath)) return "none was set or found beside the audio";
            if (!File.Exists(transcriptPath)) return "there is none at " + FaceCueConsole.Value(transcriptPath);
            try
            {
                foreach (Clip _ in DiscoverPaired(inputs, strategy, transcriptPath)) { }
                return null;
            }
            catch (Exception ex)
            {
                return FaceCueConsole.Value(transcriptPath) + " could not be read: " + FaceCueConsole.Value(ex.Message);
            }
        }








        public static List<string> ClipsWithoutTranscript(CueBakerInputs inputs, IReadOnlyList<Clip>? discovered)
        {
            List<string> audio = AudioWithoutTranscript(inputs, discovered);
            for (int i = 0; i < audio.Count; i++) audio[i] = Path.GetFileNameWithoutExtension(audio[i]);
            return audio;
        }








        public static List<string> AudioWithoutTranscript(CueBakerInputs inputs, IReadOnlyList<Clip>? discovered)
        {
            var unpaired = new List<string>();
            if (!RequiresTranscript(inputs) || inputs.Strategy == BakeStrategy.Crude) return unpaired;

            var paired = new HashSet<string>(AudioPathComparer);
            if (discovered != null)
            {
                foreach (Clip clip in discovered) paired.Add(AudioPathKey(clip.AudioPath));
            }
            foreach (Clip clip in DiscoverAudioOnly(inputs.BatchAudioPath, inputs.BatchIncludeSubfolders))
            {
                if (!paired.Contains(AudioPathKey(clip.AudioPath))) unpaired.Add(clip.AudioPath);
            }
            return unpaired;
        }







        public static void ReportClipsWithoutTranscript(IReadOnlyList<string> unpaired)
        {
            if (unpaired.Count == 0) return;

            var names = new StringBuilder();
            int shown = Math.Min(unpaired.Count, MaxClipsNamedInReport);
            for (int i = 0; i < shown; i++)
            {
                if (i > 0) names.Append(", ");
                names.Append(FaceCueConsole.Value(unpaired[i]));
            }
            if (unpaired.Count > shown)
            {
                names.Append(" and ").Append(FaceCueConsole.Value(unpaired.Count - shown)).Append(" more");
            }

            FaceCueConsole.Warning(
                $"Batch Left Out {FaceCueConsole.Value(unpaired.Count)} Clips With No Transcript.",
                "The recognizer reads against a transcript, and these clips have none, so they were " +
                $"left out of the bake rather than read from the audio alone: {names}. Use Generate " +
                "Missing Transcripts, or write their transcripts by hand, then bake again. A clip whose " +
                "generated transcript was turned down needs one written by hand, or a bake with a free " +
                "decoder.",
                null);
        }




        public static void ReportTranscriptSourceProblem(string strategyName, string? problem)
        {
            if (problem == null) return;
            FaceCueConsole.Warning(
                "Batch Baked Without Transcripts.",
                "The transcripts come from a " + FaceCueConsole.Value(strategyName) + ", and " + problem + ", so every " +
                "clip bakes from its audio alone, without the text and tags a transcript gives the cue file. Pick the " +
                "file in the Cue Baker's Transcript section, or name it in the bake's options.",
                null);
        }



        public static void ReportAudioDetectorMissing(SpokenLanguageMode mode)
        {
            FaceCueConsole.Warning(
                "Language Detection Ran Without the Audio.",
                mode == SpokenLanguageMode.AudioOnly
                    ? "Language Detection is " + FaceCueConsole.Value("Audio Only") + ", and listening to the audio needs " +
                      "the Multilingual ASR Transcript Generator, which isn't downloaded, so these cue files record no " +
                      "spoken language. Download it from Setup, or set Language Detection to Transcript Only (Fast)."
                    : "Listening to the audio needs the Multilingual ASR Transcript Generator, which isn't downloaded, so " +
                      "each line's language was read from its transcript alone, which is often wrong on short lines. " +
                      "Download it from Setup and bake again for a language that also listens to the audio.",
                null);
        }




        public static void ReportLowConfidenceLanguages(IReadOnlyList<string> clips, bool showDialog)
        {
            if (clips == null || clips.Count == 0) return;
            string names = string.Join(", ", clips.Take(MaxClipsNamedInReport).Select(c => FaceCueConsole.Value(c))) +
                (clips.Count > MaxClipsNamedInReport
                    ? " and " + FaceCueConsole.Value((clips.Count - MaxClipsNamedInReport).ToString()) + " more"
                    : "");
            string what = clips.Count == 1
                ? "The language this clip is spoken in was detected, but not with confidence"
                : "The language these clips are spoken in was detected, but not with confidence";
            string body = what + ", so their cue files and the Cue Registry mark it as a guess: " + names + ". A game " +
                "asking for another language never gets their cues in its place. " + GuessAdvice;
            FaceCueConsole.Warning(
                "Spoken Language Unsure for " + FaceCueConsole.Value(clips.Count.ToString()) +
                (clips.Count == 1 ? " Clip." : " Clips."),
                body, null);
            if (showDialog && !Application.isBatchMode)
                EditorUtility.DisplayDialog("Some Languages Are a Guess",
                    what + ": " + string.Join(", ", clips.Take(MaxClipsNamedInReport)) +
                    (clips.Count > MaxClipsNamedInReport ? " and " + (clips.Count - MaxClipsNamedInReport) + " more" : "") +
                    ".\n\nThe Cue Registry marks them with a question mark. A game asking for another language never " +
                    "gets their cues in its place.\n\n" + GuessAdvice,
                    "OK");
        }


        private const string GuessAdvice =
            "Check them in the Cue Registry: confirm a right guess with the ✓ beside its language, and click the language " +
            "to pick the right one for a wrong guess. A clip whose cues were baked in the guessed language has to be baked " +
            "again with its language picked by hand.";














        public static ClipConflicts.Result FindConflicts(CueBakerInputs inputs, IReadOnlyList<Clip> clips,
            SpokenLanguagePlan? plan)
        {
            var layout = new BatchOutputLayout(inputs);
            HashSet<string> shared = SharedNames(clips);
            var items = new List<ClipConflicts.Item>(clips.Count);
            foreach (Clip clip in clips)
            {

                string? language = shared.Contains(clip.ClipId) ? LanguageForConflicts(inputs, clip, plan) : "";
                string output = PhonemeCueBaker.ResolveOutputPath(clip.AudioPath, layout.FolderFor(clip.AudioPath), clip.ClipId);
                items.Add(new ClipConflicts.Item(clip.AudioPath, clip.ClipId, language,
                    string.IsNullOrEmpty(output) ? null : Path.GetFullPath(output)));
            }
            return ClipConflicts.Find(items, null);
        }














        public static int DecideSharedNameLanguages(IReadOnlyList<Clip> clips, SpokenLanguagePlan plan,
            Action<int, int>? progress)
        {
            if (plan.FromBake) return 0;
            HashSet<string> shared = SharedNames(clips);
            var toDecide = new List<Clip>();
            foreach (Clip clip in clips)
            {
                if (!shared.Contains(clip.ClipId) || string.IsNullOrEmpty(clip.AudioPath)) continue;
                if (!plan.Decided.ContainsKey(Path.GetFullPath(clip.AudioPath))) toDecide.Add(clip);
            }
            for (int i = 0; i < toDecide.Count; i++)
            {
                progress?.Invoke(i, toDecide.Count);
                Clip clip = toDecide[i];
                SpokenLanguageDecision decision;

                try { decision = PhonemeCueBaker.DecideSpokenLanguageAhead(plan, clip.Transcript ?? "", clip.AudioPath, clip.ClipId); }
                catch (Exception) { continue; }
                plan.Decided[Path.GetFullPath(clip.AudioPath)] = decision;
            }
            return toDecide.Count;
        }



        public static bool HasSharedNames(IReadOnlyList<Clip> clips) => SharedNames(clips).Count > 0;





        public static List<Clip> KeptClips(IReadOnlyList<Clip> clips, ClipConflicts.Result result)
        {
            var kept = new List<Clip>(result.Kept.Count);
            foreach (int i in result.Kept) kept.Add(clips[i]);
            return kept;
        }


        private static string? LanguageForConflicts(CueBakerInputs inputs, Clip clip, SpokenLanguagePlan? plan)
        {
            if (SpokenLanguageFromBake(inputs)) return CueLanguages.Canonical(BakeLanguageForClip(inputs, clip.Transcript ?? ""));
            if (plan != null && !string.IsNullOrEmpty(clip.AudioPath)
                && plan.Decided.TryGetValue(Path.GetFullPath(clip.AudioPath), out SpokenLanguageDecision decided))
                return decided.IsMarked ? CueLanguages.Canonical(decided.Language) : "";
            if (inputs.LanguageDetection != SpokenLanguageMode.TranscriptOnly) return null;
            SpokenLanguageDecision text = SpokenLanguageDetection.Decide(SpokenLanguageMode.TranscriptOnly, clip.Transcript, null, null);
            return text.IsMarked ? CueLanguages.Canonical(text.Language) : "";
        }

        private static HashSet<string> SharedNames(IReadOnlyList<Clip> clips)
        {
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var shared = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (Clip clip in clips)
                if (!seen.Add(clip.ClipId)) shared.Add(clip.ClipId);
            return shared;
        }














        public static BakeRequest CreateRequest(CueBakerInputs inputs, string? audioPath, string transcript,
            string? outputDirectory, string? clipName, string? fateLogDir, SettingsContainer settings,
            IReadOnlyList<DecodeOverride>? decodeOverrides, bool suppressProgressBar,
            SpokenLanguagePlan? spokenLanguage = null)
        {
            return new BakeRequest
            {
                AudioClip = null,
                AudioPath = audioPath,
                Transcript = transcript,
                FateLogDir = fateLogDir,
                Language = BakeLanguageForClip(inputs, transcript),
                Dialect = BakeDialect(inputs),
                Strategy = inputs.Strategy,
                ConfidenceAggregation = ConfidenceAggregations.ToPythonName(settings.Recognizer.Aggregation),
                RecognizerId = RecognizerIdForClip(inputs, transcript),
                CrossLanguage = inputs.CrossLanguage,
                Provider = inputs.Backend,
                OutputDirectory = outputDirectory,
                ClipName = clipName,
                SuppressProgressBar = suppressProgressBar,
                Settings = settings,
                DecodeOverrides = decodeOverrides,
                SpokenLanguage = spokenLanguage,
            };
        }








        public static void CollectBakeOutputs(string cuePath, List<string> into)
        {
            if (string.IsNullOrEmpty(cuePath)) return;
            into.Add(cuePath);
            into.Add(Firecrest.Systems.FaceCue.Sentis.Polish.EmotionCueFile.EmotionPathFor(cuePath));
        }












        public static string? ResolveDiagnosticDir(string? baseDir)
        {
            if (!EditorPrefs.GetBool(PhonemeCueBakerWindow.EditorPrefsEmitDiagnosticsKey, false)) return null;
            if (EditorPrefs.GetBool(PhonemeCueBakerWindow.EditorPrefsDiagnosticsCustomDirEnabledKey, false))
            {
                string custom = EditorPrefs.GetString(PhonemeCueBakerWindow.EditorPrefsDiagnosticsCustomDirKey, "");
                if (!string.IsNullOrEmpty(custom)) baseDir = custom;
            }
            if (string.IsNullOrEmpty(baseDir)) return null;
            return Path.Combine(baseDir, "FaceCueBaker_Diagnostics_" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss"));
        }



        [NebariBetelgeusePurlParison(nameof(_yamadoriFusee))] private const string _kaonBating = "What you may do with this is set by the Unity Asset Store agreement.";


        public static void WriteBakeInfo(string diagDir, List<BakeInfoClip> clips, string recognizerId)
        {
            try
            {
                Directory.CreateDirectory(diagDir);
                var info = new BakeInfo
                {
                    tool = "facecue-baker",
                    generated = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss"),
                    cue_schema_version = CueJsonWriter.SchemaVersion,
                    recognizer = recognizerId,
                    clips = clips,
                };
                File.WriteAllText(Path.Combine(diagDir, "bake_info.json"), JsonUtility.ToJson(info, true));
            }
            catch (Exception ex)
            {
                FaceCueConsole.Warning(
                    "Bake Diagnostics Not Written.",
                    "The bake's diagnostic summary could not be written to " + FaceCueConsole.Value(diagDir) + ", so " +
                    "that folder holds the bake's other files without it. The bake itself is unaffected. The writer " +
                    "reported: " + FaceCueConsole.Value(ex.Message),
                    null);
            }
        }






        public static BakeInfoClip MakeBakeInfoClip(string clipName, string? audioPath, string language) =>
            new BakeInfoClip
            {
                clip_name = clipName,
                audio_file = string.IsNullOrEmpty(audioPath) ? "" : Path.GetFileName(audioPath),
                cue_file = clipName + "_phonemes.json",
                fate_file = clipName + "_fate.json",
                language = language,
            };


        [Serializable]
        internal sealed class BakeInfo
        {
            public string tool = "";
            public string generated = "";
            public string cue_schema_version = "";
            public string recognizer = "";
            public List<BakeInfoClip> clips = new();
        }


        [Serializable]
        internal sealed class BakeInfoClip
        {
            public string clip_name = "";
            public string audio_file = "";
            public string cue_file = "";
            public string fate_file = "";
            public string language = "";
        }
    }
}
#endif
