// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable











#if UNITY_EDITOR && FACECUE_ADVENTURE_CREATOR
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using UnityEditor;
using UnityEngine;

using Firecrest.Systems.FaceCue.Editor;
using Firecrest.Systems.FaceCue.Editor.Baker;
using Firecrest.Systems.FaceCue.Editor.Baker.Input;
using Firecrest.Systems.FaceCue.Sentis.Input;

namespace Firecrest.Systems.FaceCue.Integrations.AdventureCreator
{



    internal sealed class AdventureCreatorTranscriptSource : IInputStrategy, ITranscriptSourceOther
    {
        internal const string SourceName = "Adventure Creator";

        private const string PrefPrefix = "Firecrest.FaceCue.Baker.AdventureCreator.";
        private const string PrefManagers = PrefPrefix + "Managers";
        private const string PrefPicked = PrefPrefix + "Picked";
        private const string PrefLanguage = PrefPrefix + "Language";
        private const string PrefLocaleMode = PrefPrefix + "LocaleMode";

        private const string PrefLocalePrefix = PrefPrefix + "Locale.";
        private const string PrefExpressions = PrefPrefix + "Expressions";

        internal const int FromActiveScene = 0;
        internal const int FromPicked = 1;
        private static readonly string[] ManagersOptions = { "From the Active Scene", "Picked" };
        private static readonly string[] LocaleModeOptions = { "Auto-Sync (By Position)", "By Name", "Manual" };
        private static readonly string[] ExpressionsOptions = { "Ignore", "Convert to Emotions" };

        private readonly TranscriptSourcePrefs _prefs;
        private readonly TranscriptSourceChoiceRow _managersRow;
        private readonly TranscriptSourceObjectRow _pickedRow;
        private readonly TranscriptSourceChoiceRow _languageRow;
        private readonly TranscriptSourceChoiceRow _localeRow;
        private readonly TranscriptSourceChoiceRow _manualLocaleRow;
        private readonly TranscriptSourceChoiceRow _expressionsRow;
        private readonly TranscriptSourceRow[] _rows;


        private readonly List<string> _languageOptions = new List<string>();


        private readonly List<string> _localeLabels = new List<string>();
        private readonly List<string> _localeCodes = new List<string>();


        private bool _needsLocale;


        private int _cacheGen = -1;
        private int _cachedMode = -1;
        private string _cachedPicked = "";
        private UnityEngine.Object? _cachedPickedObj;
        private AC.SpeechManager? _cachedKickStarterSpeech;
        private AdventureCreatorManagers? _cachedManagers;
        private string? _cachedManagersProblem;
        private string? _cachedPickedProblem;
        private AC.SpeechManager? _cachedSpeech;
        private int _cachedSpeechDirty = -1;
        private int _localeGen = -1;

        internal int ManagerRefreshCount { get; private set; }
        internal int LocaleRefreshCount { get; private set; }

        private TranscriptSourceReport? _report;


        public AdventureCreatorTranscriptSource() : this(TranscriptSourcePrefs.Saved())
        {
        }







        internal AdventureCreatorTranscriptSource(int managers, string picked, string language, AdventureCreatorLocale locale,
            AdventureCreatorExpressionTokens expressions = AdventureCreatorExpressionTokens.Ignore)
            : this(TranscriptSourcePrefs.Held())
        {
            _prefs.SetInt(PrefManagers, managers);
            _prefs.SetString(PrefPicked, picked);
            _prefs.SetString(PrefLanguage, language);
            _prefs.SetInt(PrefLocaleMode, (int)locale.Mode);
            _prefs.SetInt(PrefExpressions, (int)expressions);
            _heldLocaleCode = locale.Code;
            RefreshLanguageOptions();
        }


        private readonly string? _heldLocaleCode;

        private AdventureCreatorTranscriptSource(TranscriptSourcePrefs prefs)
        {
            _prefs = prefs;
            _managersRow = new TranscriptSourceChoiceRow
            {
                Label = "Speech Manager",
                Tooltip = "Which Speech Manager names the lines and holds their text.\n\n" +
                    "From the Active Scene: the one Adventure Creator uses while the active scene is open, its Required " +
                    "Manager Package's when it names one, and otherwise the one in Adventure Creator's References.\n" +
                    "Picked: a Speech Manager or Manager Package picked below.",
                Options = () => ManagersOptions,
                Get = () => ManagersMode,
                Set = v => _prefs.SetInt(PrefManagers, v == FromPicked ? FromPicked : FromActiveScene),
            };

            _pickedRow = new TranscriptSourceObjectRow
            {
                Label = "Picked Manager",
                Tooltip = "The Speech Manager whose lines give the clips their transcripts.\n\n" +
                    "Pick the Speech Manager itself, or switch with the button at the left and pick a Manager Package, " +
                    "whose Settings and Variables Managers are read with it. Adventure Creator reads a scene's Required " +
                    "Manager Package first, so while the active scene names another one, open a scene that names none.",
                FirstType = typeof(AC.SpeechManager),
                SecondType = typeof(AC.ManagerPackage),
                ToSecondTooltip = "Pick a Manager Package instead",
                ToFirstTooltip = "Pick a Speech Manager instead",
                Get = () => Picked,
                Set = v => _prefs.SetString(PrefPicked, v ?? ""),
                Visible = () => ManagersMode == FromPicked,
            };
            _pickedRow.Invalid = () =>
            {
                if (ManagersMode != FromPicked || string.IsNullOrEmpty(Picked)) return false;
                EnsureManagersCached(force: false);
                return _cachedPickedProblem != null;
            };

            _languageRow = new TranscriptSourceChoiceRow
            {
                Label = "Language",
                Tooltip = "Which language the voices in this folder speak. Each clip takes the line's text in that " +
                    "language, and finds its audio the way Adventure Creator finds that language's.",
                Options = () => _languageOptions,
                Get = () => Math.Max(0, _languageOptions.IndexOf(_prefs.GetString(PrefLanguage, ""))),
                Set = v => _prefs.SetString(PrefLanguage,
                    v <= 0 || v >= _languageOptions.Count ? "" : _languageOptions[v]),
                Visible = () => _languageOptions.Count > 1,
            };

            _manualLocaleRow = new TranscriptSourceChoiceRow
            {
                Label = "Manual Locale",
                Tooltip = "The Locale this language's text is read in.",
                Options = () => _localeLabels,
                Get = () => Math.Max(0, _localeCodes.IndexOf(ManualLocaleCode())),
                Set = v => _prefs.SetString(PrefLocalePrefix + CurrentLanguageName(),
                    v >= 0 && v < _localeCodes.Count ? _localeCodes[v] : ""),
                Visible = () => LocaleMode == AdventureCreatorLocaleMode.Manual,
            };

            _localeRow = new TranscriptSourceChoiceRow
            {
                Label = "Locale",
                Tooltip = "Which Localization Locale the text is read in, for lines whose text Adventure Creator takes from a " +
                    "String Table.\n\n" +
                    "Auto-Sync (By Position): the Locale at the language's place in the Locale list, the one Adventure " +
                    "Creator's own Auto-sync Locale with Language? picks.\n" +
                    "By Name: the Locale named as the language is.\n" +
                    "Manual: the Locale picked beside it.",
                Options = () => LocaleModeOptions,
                Get = () => (int)LocaleMode,
                Set = v => _prefs.SetInt(PrefLocaleMode,
                    v == (int)AdventureCreatorLocaleMode.ByName || v == (int)AdventureCreatorLocaleMode.Manual ? v : 0),
                Visible = () => ReadsLocalization && _needsLocale,
                Beside = _manualLocaleRow,
                Status = LocaleStatus,
                StatusTooltip = LocaleStatusTooltip,
                Warning = LocaleWarning,
            };

            _expressionsRow = new TranscriptSourceChoiceRow
            {
                Label = "Expression Tokens",
                Tooltip = "What the bake does with the [expression:Name] tokens in the lines.\n\n" +
                    "Convert them and each expression plays the character's emotion of the same name, timed to where it " +
                    "is spoken. It lasts until the next expression or the line's end, and None ends it. The game still " +
                    "changes the expression and portrait in Adventure Creator either way.\n\n" +
                    "An expression named Thinking plays FaceCue's thinking. One named like another of FaceCue's tags, such " +
                    "as Laugh or a language, is left out.\n\n" +
                    "Ignore: the bake leaves them out, and the clips carry no emotion from them.\n" +
                    "Convert to Emotions: each one becomes the emotion of its name in the clip.",
                Options = () => ExpressionsOptions,
                Get = () => (int)Expressions,
                Set = v => _prefs.SetInt(PrefExpressions,
                    v == (int)AdventureCreatorExpressionTokens.Convert ? v : (int)AdventureCreatorExpressionTokens.Ignore),
            };

            _rows = new TranscriptSourceRow[] { _managersRow, _pickedRow, _languageRow, _localeRow, _expressionsRow };
            EnsureManagersCached(force: true);
        }




        public string DisplayName => SourceName;


        public string Description => "A line in an Adventure Creator Speech Manager, matched to the audio Adventure Creator plays for it.";


        public string? SecondaryPathLabel => null;



        public IEnumerable<Clip> Discover(string primaryPath, string? secondaryPath = null)
        {
            IReadOnlyList<string> files = string.IsNullOrEmpty(primaryPath) || !Directory.Exists(primaryPath)
                ? Array.Empty<string>()
                : FolderListing.List(primaryPath, false, FolderListing.AudioExtensions).Files;
            foreach (TranscriptClip clip in FindClips(files)) yield return clip.ToClip();
        }


        public IEnumerable<TranscriptClip> FindClips(IReadOnlyList<string> audioFiles)
        {
            var clips = new List<TranscriptClip>();
            var counts = new AdventureCreatorLineMap.Counts();
            Stopwatch timer = Stopwatch.StartNew();
            EnsureManagersCached(force: true);
            RefreshLocaleOptions(force: true);
            AdventureCreatorLineMap? map = BuildMap(counts, out string? setupProblem);
            if (map == null)
            {
                _needsLocale = false;
                _report = MakeReport(counts, new Tally(), setupProblem);
                return clips;
            }
            _needsLocale = map.HasLocalizedLines || map.HasSharedPlaySpeech;

            var tally = new Tally();
            foreach (KeyValuePair<string, string> audio in WithNames(audioFiles))
            {
                switch (map.TryGet(audio.Value, out AdventureCreatorLineMap.Line line))
                {
                    case AdventureCreatorLineMap.Match.None:
                        tally.Unmatched++;
                        break;
                    case AdventureCreatorLineMap.Match.Duplicate:
                        tally.Duplicated++;
                        break;
                    default:
                        if (line.Localized == AdventureCreatorLineMap.LocalizedText.NotRead) { tally.NotRead++; break; }
                        if (line.Localized == AdventureCreatorLineMap.LocalizedText.NoLocale) { tally.NoLocale++; break; }
                        if (line.Localized == AdventureCreatorLineMap.LocalizedText.NoText) { tally.NoLocaleText++; break; }
                        if (string.IsNullOrEmpty(line.Text)) { tally.Empty++; break; }
                        clips.Add(new TranscriptClip(audio.Key, audio.Value, line.Text, line.Language ?? ClipLanguage()));
                        counts.CountClip(line);
                        break;
                }
            }

            LastSearchMilliseconds = timer.Elapsed.TotalMilliseconds;
            _report = MakeReport(counts, tally, null);
            return clips;
        }

        private sealed class Tally
        {
            internal int Unmatched;
            internal int Duplicated;
            internal int Empty;
            internal int NotRead;
            internal int NoLocale;
            internal int NoLocaleText;
        }


        internal double LastSearchMilliseconds { get; private set; }




        public IReadOnlyList<TranscriptSourceRow> Rows
        {
            get
            {
                EnsureManagersCached(force: false);
                RefreshLocaleOptions(force: false);
                return _rows;
            }
        }


        public string? SetupMissing
        {
            get
            {
                CurrentManagers(out string? problem);
                return problem;
            }
        }


        public TranscriptSourceReport? Report => _report;


        public string? TranscriptLanguage
        {
            get
            {
                AC.SpeechManager? speech = CurrentManagers(out _)?.Speech;
                if (speech == null) return null;
                int index = SelectedLanguageIndex(speech);
                if (index <= 0) return null;
                string code = LanguageNameMap.NormalizeToIso6391(speech.Languages[index].name ?? "");
                return code.Length == 2 ? code.ToLowerInvariant() : null;
            }
        }




        private int ManagersMode
        {
            get
            {
                int saved = _prefs.GetInt(PrefManagers, -1);
                if (saved == FromActiveScene || saved == FromPicked) return saved;
                return AC.KickStarter.speechManager != null ? FromActiveScene : FromPicked;
            }
        }


        private string Picked => _prefs.GetString(PrefPicked, "");

        private UnityEngine.Object? PickedObject()
        {
            string value = Picked;
            UnityEngine.Object? found = Resolve(value, typeof(AC.SpeechManager));
            return found != null ? found : Resolve(value, typeof(AC.ManagerPackage));
        }


        private AdventureCreatorManagers? CurrentManagers(out string? problem)
        {
            EnsureManagersCached(force: false);
            problem = _cachedManagersProblem;
            if (problem == null && !_prefs.IsSaved && _cachedManagers.HasValue)
            {
                problem = LanguageProblem(_cachedManagers.Value.Speech!) ?? LocaleProblem();
                if (problem != null) return null;
            }
            return _cachedManagers;
        }

        private void EnsureManagersCached(bool force)
        {
            int gen = TranscriptSourceCache.Generation;
            int mode = ManagersMode;
            string picked = mode == FromPicked ? Picked : "";
            AC.SpeechManager? kickStarterSpeech = mode == FromActiveScene ? AC.KickStarter.speechManager : null;

            bool speechAlive = ReferenceEquals(_cachedSpeech, null)
                || (_cachedSpeech != null && EditorUtility.GetDirtyCount(_cachedSpeech) == _cachedSpeechDirty);
            bool pickedAlive = mode != FromPicked
                || ReferenceEquals(_cachedPickedObj, null)
                || _cachedPickedObj != null;

            if (!force && gen == _cacheGen && mode == _cachedMode && picked == _cachedPicked
                && ReferenceEquals(kickStarterSpeech, _cachedKickStarterSpeech) && speechAlive && pickedAlive)
                return;

            _cacheGen = gen;
            _cachedMode = mode;
            _cachedPicked = picked;
            _cachedKickStarterSpeech = kickStarterSpeech;
            _cachedPickedObj = null;
            _cachedManagers = null;
            _cachedManagersProblem = null;
            _cachedPickedProblem = null;
            _cachedSpeech = null;
            _cachedSpeechDirty = -1;
            ManagerRefreshCount++;

            AdventureCreatorManagers managers;
            if (mode == FromActiveScene)
            {
                managers = AdventureCreatorManagers.ForActiveScene();
                if (managers.Speech == null)
                {
                    _cachedManagersProblem = _prefs.IsSaved
                        ? "Adventure Creator has no Speech Manager for the active scene. Pick one above."
                        : "Adventure Creator has no Speech Manager for the active scene.";
                    RebuildLanguageOptions(null);
                    return;
                }
            }
            else
            {
                _cachedPickedProblem = PickedProblem(out managers, out _cachedPickedObj);
                if (_cachedPickedProblem != null)
                {
                    _cachedManagersProblem = _cachedPickedProblem;
                    RebuildLanguageOptions(null);
                    return;
                }
            }

            _cachedSpeech = managers.Speech;
            _cachedSpeechDirty = managers.Speech != null ? EditorUtility.GetDirtyCount(managers.Speech) : -1;
            if (!managers.Speech!.searchAudioFiles)
            {
                _cachedManagersProblem = "The Speech Manager plays no audio files for its lines. Turn on its Auto-play speech audio files? option.";
                RebuildLanguageOptions(null);
                return;
            }

            _cachedManagers = managers;
            RebuildLanguageOptions(managers.Speech);
        }




        private string? LocaleProblem()
        {
#if FACECUE_ADVENTURE_CREATOR_LOCALIZATION
            if (LocaleMode != AdventureCreatorLocaleMode.Manual) return null;
            string code = _heldLocaleCode ?? "";
            if (Firecrest.Systems.FaceCue.Integrations.Localization.LocalizationTables.LocaleWithCode(code) != null) return null;

            var labels = new List<string>();
            foreach (UnityEngine.Localization.Locale locale in Firecrest.Systems.FaceCue.Integrations.Localization.LocalizationTables.Locales())
                if (locale != null) labels.Add(AdventureCreatorLocalization.Label(locale));
            return labels.Count == 0
                ? "The project has no Locale \"" + code + "\", and no Locales at all."
                : "The project has no Locale \"" + code + "\". Its Locales are: " + string.Join(", ", labels) + ".";
#else
            return null;
#endif
        }



        private string? LanguageProblem(AC.SpeechManager speech)
        {
            string language = _prefs.GetString(PrefLanguage, "");
            if (language == "") return null;
            if (speech.Languages == null || speech.Languages.Count == 0) return null;
            if (speech.Languages[0] != null && speech.Languages[0].name == language) return null;
            if (!HasTranslatedAudio(speech))
                return "The Speech Manager plays the same audio in every language, so the clips take the original " +
                    "language's text. Leave the language out.";
            if (SelectedLanguageIndex(speech) > 0) return null;

            var names = new List<string>(speech.Languages.Count);
            foreach (AC.Language listed in speech.Languages)
                if (listed != null) names.Add(listed.name);
            return "The Speech Manager has no language \"" + language + "\". Its languages are: " + string.Join(", ", names) + ".";
        }


        private string? PickedProblem(out AdventureCreatorManagers managers, out UnityEngine.Object? picked)
        {
            managers = default;
            picked = null;
            if (string.IsNullOrEmpty(Picked)) return "Pick a Speech Manager or a Manager Package above.";
            picked = PickedObject();
            if (picked == null) return "The picked manager can't be found.";
            managers = AdventureCreatorManagers.ForPicked(picked, out bool overridden);
            if (managers.Speech == null) return "The Manager Package has no Speech Manager.";
            if (overridden)
                return "The active scene names a Manager Package of its own, which Adventure Creator reads first. " +
                    "Open a scene that names none, or pick that package.";
            return null;
        }

        private AdventureCreatorLineMap? BuildMap(AdventureCreatorLineMap.Counts counts, out string? setupProblem)
        {
            AdventureCreatorManagers? managers = CurrentManagers(out setupProblem);
            if (managers == null) return null;

            AC.SpeechManager speech = managers.Value.Speech!;
            IReadOnlyDictionary<string, string>? addresses =
                speech.referenceSpeechFiles == AC.ReferenceSpeechFiles.ByAddressable ? AddressIndex() : null;
            return AdventureCreatorLineMap.Build(managers.Value, SelectedLanguageIndex(speech), counts, addresses,
                new AdventureCreatorLocaleChoice(LocaleMode, ManualLocaleCode()),
                Expressions == AdventureCreatorExpressionTokens.Convert);
        }



        private static IReadOnlyDictionary<string, string>? AddressIndex()
        {
#if FACECUE_ADDRESSABLES
            var settings = UnityEditor.AddressableAssets.AddressableAssetSettingsDefaultObject.Settings;
            if (settings == null) return null;
            var index = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var group in settings.groups)
            {
                if (group == null) continue;
                foreach (var entry in group.entries)
                {
                    if (entry == null || string.IsNullOrEmpty(entry.address) || string.IsNullOrEmpty(entry.AssetPath)) continue;
                    if (!index.ContainsKey(entry.address)) index.Add(entry.address, Path.GetFullPath(entry.AssetPath));
                }
            }
            return index;
#else
            return null;
#endif
        }




        private static bool HasTranslatedAudio(AC.SpeechManager speech)
            => speech.translateAudio && speech.Languages != null && speech.Languages.Count > 1;

        private int SelectedLanguageIndex(AC.SpeechManager speech)
        {
            if (!HasTranslatedAudio(speech)) return 0;
            string language = _prefs.GetString(PrefLanguage, "");
            if (language == "") return 0;
            for (int i = 1; i < speech.Languages.Count; i++)
                if (speech.Languages[i] != null && speech.Languages[i].name == language) return i;
            return 0;
        }

        private string ClipLanguage() => TranscriptLanguage ?? "en";

        private void RefreshLanguageOptions() => EnsureManagersCached(force: true);

        private void RebuildLanguageOptions(AC.SpeechManager? speech)
        {
            _languageOptions.Clear();
            if (speech == null || !HasTranslatedAudio(speech)) return;
            foreach (AC.Language language in speech.Languages) _languageOptions.Add(language != null ? language.name : "");
        }



#if FACECUE_ADVENTURE_CREATOR_LOCALIZATION
        private const bool ReadsLocalization = true;
#else
        private const bool ReadsLocalization = false;
#endif

        private AdventureCreatorLocaleMode LocaleMode
        {
            get
            {
                int saved = _prefs.GetInt(PrefLocaleMode, 0);
                return saved == (int)AdventureCreatorLocaleMode.ByName || saved == (int)AdventureCreatorLocaleMode.Manual
                    ? (AdventureCreatorLocaleMode)saved
                    : AdventureCreatorLocaleMode.AutoSync;
            }
        }


        internal AdventureCreatorExpressionTokens Expressions =>
            _prefs.GetInt(PrefExpressions, 0) == (int)AdventureCreatorExpressionTokens.Convert
                ? AdventureCreatorExpressionTokens.Convert
                : AdventureCreatorExpressionTokens.Ignore;


        private string CurrentLanguageName()
        {
            AC.SpeechManager? speech = CurrentManagers(out _)?.Speech;
            if (speech == null || speech.Languages == null) return "";
            int index = SelectedLanguageIndex(speech);
            return index < speech.Languages.Count && speech.Languages[index] != null ? speech.Languages[index].name ?? "" : "";
        }



        private string ManualLocaleCode()
        {
            if (!_prefs.IsSaved) return _heldLocaleCode ?? "";
            if (_localeCodes.Count == 0) RefreshLocaleOptions(force: false);
            string saved = _prefs.GetString(PrefLocalePrefix + CurrentLanguageName(), "");
            if (saved.Length > 0 || _localeCodes.Count == 0) return saved;
#if FACECUE_ADVENTURE_CREATOR_LOCALIZATION
            AC.SpeechManager? speech = CurrentManagers(out _)?.Speech;
            UnityEngine.Localization.Locale? atPosition = speech != null
                ? AdventureCreatorLocalization.AutoSyncLocale(SelectedLanguageIndex(speech))
                : null;
            if (atPosition != null) return atPosition.Identifier.Code;
#endif
            return _localeCodes[0];
        }

        private void RefreshLocaleOptions(bool force = false)
        {
            int gen = TranscriptSourceCache.Generation;
            if (!force && gen == _localeGen) return;
            _localeGen = gen;
            LocaleRefreshCount++;
            _localeLabels.Clear();
            _localeCodes.Clear();
#if FACECUE_ADVENTURE_CREATOR_LOCALIZATION
            foreach (UnityEngine.Localization.Locale locale in Firecrest.Systems.FaceCue.Integrations.Localization.LocalizationTables.Locales())
            {
                if (locale == null) continue;
                _localeLabels.Add(AdventureCreatorLocalization.Label(locale));
                _localeCodes.Add(locale.Identifier.Code);
            }
#endif
        }

        private TranscriptSourceRowStatus LocaleStatus()
        {
#if FACECUE_ADVENTURE_CREATOR_LOCALIZATION
            AC.SpeechManager? speech = CurrentManagers(out _)?.Speech;
            if (speech == null) return TranscriptSourceRowStatus.None;
            return AdventureCreatorLocalization.AutoSyncOn(speech) ? TranscriptSourceRowStatus.Ready : TranscriptSourceRowStatus.Caution;
#else
            return TranscriptSourceRowStatus.None;
#endif
        }

        private string? LocaleStatusTooltip()
            => LocaleStatus() == TranscriptSourceRowStatus.Ready
                ? "Adventure Creator's Auto-sync Locale with Language? is on, so the game shows each language's text from " +
                  "the Locale at the language's place in the Locale list."
                : "Adventure Creator's Auto-sync Locale with Language? is off, so the game's own code chooses the Locale. " +
                  "Choose the one it uses for this language.";


        private string? LocaleWarning()
        {
#if FACECUE_ADVENTURE_CREATOR_LOCALIZATION
            AC.SpeechManager? speech = CurrentManagers(out _)?.Speech;
            if (speech == null) return null;
            int language = SelectedLanguageIndex(speech);
            string languageName = AdventureCreatorLocalization.LanguageName(speech, language);
            AdventureCreatorLocaleMode mode = LocaleMode;
            UnityEngine.Localization.Locale? used =
                AdventureCreatorLocalization.LocaleFor(new AdventureCreatorLocaleChoice(mode, ManualLocaleCode()), speech, language);
            UnityEngine.Localization.Locale? atPosition = AdventureCreatorLocalization.AutoSyncLocale(language);

            if (used == null)
            {
                switch (mode)
                {
                    case AdventureCreatorLocaleMode.ByName:
                        return "No Locale is named \"" + languageName + "\", so lines whose text comes from a String Table bake " +
                            "with no transcript. Choose another way to pick the Locale.";
                    case AdventureCreatorLocaleMode.Manual:
                        return "The project has no Locale, so lines whose text comes from a String Table bake with no transcript.";
                    default:
                        return "No Locale sits at this language's place in the Locale list, so lines whose text comes from a " +
                            "String Table bake with no transcript. Add the Locale, or choose another way to pick it.";
                }
            }

            if (AdventureCreatorLocalization.AutoSyncOn(speech) && mode != AdventureCreatorLocaleMode.AutoSync && used != atPosition)
            {
                return "Adventure Creator's Auto-sync Locale with Language? is on, so the game shows this language's text from " +
                    (atPosition != null ? AdventureCreatorLocalization.Label(atPosition) : "the Locale at its place in the list") +
                    ". These clips take theirs from " + AdventureCreatorLocalization.Label(used) + ".";
            }

            if (mode == AdventureCreatorLocaleMode.AutoSync
                && !Firecrest.Systems.FaceCue.Integrations.Localization.LocalizationTables.NameMatches(used, languageName))
            {
                return "This language is " + languageName + ", and the Locale at its place in the list is " +
                    AdventureCreatorLocalization.Label(used) + ". Check that the Locales are in the same order as the Speech " +
                    "Manager's languages, or choose By Name.";
            }
#endif
            return null;
        }



        private static TranscriptSourceReport MakeReport(AdventureCreatorLineMap.Counts counts, Tally tally, string? setupProblem)
        {
            var lines = new List<TranscriptSourceReportLine>();
            if (setupProblem != null)
                lines.Add(new TranscriptSourceReportLine(setupProblem, 1, "", TranscriptReportEffect.NotCovered));
            lines.Add(new TranscriptSourceReportLine("Audio Without Transcript", tally.Unmatched,
                "Audio files the Speech Manager plays for no speech line. Check that the Speech Manager and Language " +
                "match the game, and that the folder holds this Speech Manager's speech audio.", TranscriptReportEffect.NotCovered));
            lines.Add(new TranscriptSourceReportLine("Two Transcripts for the Audio", tally.Duplicated,
                "Audio files that two speech lines both play, so the baker can't tell which transcript is spoken. They " +
                "won't bake. Give one of the speech lines a custom filename, or a clip, of its own.", TranscriptReportEffect.NotCovered));
            lines.Add(new TranscriptSourceReportLine("Transcript Is Empty", tally.Empty,
                "Audio files whose transcript is empty in the chosen language. They won't bake.", TranscriptReportEffect.NotCovered));
            lines.Add(new TranscriptSourceReportLine("Transcript in Localization", tally.NotRead,
                "Audio files whose transcript is in a Localization String Table (Rely on Localization?). The Cue Baker " +
                "reads those tables while Adventure Creator + Unity Localization is on in the FaceCue Hub, and it is off, " +
                "so these won't bake.", TranscriptReportEffect.NotCovered));
            lines.Add(new TranscriptSourceReportLine("No Locale for the Language", tally.NoLocale,
                "Audio files whose transcript is in a Localization String Table where no Locale is paired with this " +
                "language. They won't bake. Choose a Locale on the Locale row.", TranscriptReportEffect.NotCovered));
            lines.Add(new TranscriptSourceReportLine("Transcript Missing in the Locale", tally.NoLocaleText,
                "Audio files whose transcript is in a Localization String Table, where the entry can't be found or is " +
                "empty in the Locale used. They won't bake. Add the transcript in that Locale, or check the Locale row.",
                TranscriptReportEffect.NotCovered));
            lines.Add(new TranscriptSourceReportLine("Audio Name Unknown", counts.InvalidNames,
                "Transcripts of player speech lines recorded for each player, where a player prefab can't be read here, " +
                "such as one kept as an Addressable reference, so that player's audio for them can't be found.", TranscriptReportEffect.WithoutAudio));
            lines.Add(new TranscriptSourceReportLine("Values Filled In", counts.ClipsWithFilledIn,
                "Transcripts that show a global variable, the speaker's name, or a value a String Table's Smart String " +
                "takes from the project. They take the value set in the project and the speaker the Speech Manager " +
                "records, which the game may change while it runs. Check these audio files if what is said differs.", TranscriptReportEffect.MayDiffer));
            lines.Add(new TranscriptSourceReportLine("Runtime Values Left Out", counts.ClipsWithRuntimeValues,
                "Transcripts that show something only the running game knows, such as a local or component variable, an " +
                "ActionList parameter, a timer, a custom token, the name of whichever player speaks, or a value the " +
                "game's code hands a Smart String. That part is left out, so give these audio files a transcript of " +
                "their own if what is said needs it.", TranscriptReportEffect.MayDiffer));
            lines.Add(new TranscriptSourceReportLine("Tokens Left Out", counts.ClipsWithUnknownTokens,
                "Transcripts holding a token the Cue Baker doesn't know, such as a speech event token your game " +
                "registers. Most stand for something that happens rather than anything said. If one stands for " +
                "something said, give that audio file a transcript of its own.", TranscriptReportEffect.MayDiffer));
            lines.Add(new TranscriptSourceReportLine("Expressions Left Out", counts.ClipsWithSkippedExpressions,
                "Transcripts holding an expression the bake can't turn into an emotion: one named like another FaceCue " +
                "tag, such as a laugh or a language, or one whose name holds a space or a symbol. Those expressions bake " +
                "no emotion. Rename the expression in Adventure Creator if it should.", TranscriptReportEffect.MayDiffer));
            return new TranscriptSourceReport
            {
                Title = SourceName,
                Lines = lines,
                TranscriptsThatMayDiffer = counts.ClipsThatMayDiffer,
            };
        }




        internal static UnityEngine.Object? Resolve(string value, Type type)
        {
            if (string.IsNullOrEmpty(value)) return null;
            string full = Path.GetFullPath(value).Replace(Path.DirectorySeparatorChar, '/');
            string root = Path.GetFullPath(Application.dataPath).Replace(Path.DirectorySeparatorChar, '/');
            if (!full.StartsWith(root, StringComparison.OrdinalIgnoreCase)) return null;
            return AssetDatabase.LoadAssetAtPath("Assets" + full.Substring(root.Length), type);
        }



        private static IEnumerable<KeyValuePair<string, string>> WithNames(IReadOnlyList<string> files)
        {
            var sorted = new List<string>(files);
            sorted.Sort(StringComparer.Ordinal);
            foreach (string file in sorted)
                yield return new KeyValuePair<string, string>(Path.GetFileNameWithoutExtension(file), file);
        }
    }
}
#endif
