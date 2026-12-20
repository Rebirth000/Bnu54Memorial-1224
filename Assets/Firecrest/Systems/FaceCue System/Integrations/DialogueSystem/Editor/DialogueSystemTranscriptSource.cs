// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable



















#if UNITY_EDITOR && FACECUE_DIALOGUE_SYSTEM
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using PixelCrushers.DialogueSystem;
using UnityEditor;
using UnityEngine;

using Firecrest.Systems.FaceCue.Editor;
using Firecrest.Systems.FaceCue.Sentis.Input;

namespace Firecrest.Systems.FaceCue.Integrations.DialogueSystem
{



    internal sealed class DialogueSystemTranscriptSource : IInputStrategy, ITranscriptSourceOther
    {
        internal const string SourceName = "Dialogue System";

        private const string PrefPrefix = "Firecrest.FaceCue.Baker.DialogueSystem.";
        private const string PrefSource = PrefPrefix + "Source";
        private const string PrefFormat = PrefPrefix + "EntrytagFormat";
        private const string PrefLanguage = PrefPrefix + "Language";
        private const string PrefFileSuffix = PrefPrefix + "FileSuffix";

        private const string PrefDialogueTextCode = PrefPrefix + "DialogueTextCode";

        private const string PrefLastDatabases = PrefPrefix + "LastDatabases";
        private const string PrefLastFormat = PrefPrefix + "LastFormat";

        private static readonly string[] AudioExtensions = { ".wav", ".ogg", ".mp3", ".flac" };

        private static readonly EntrytagFormat[] FormatValues = (EntrytagFormat[])Enum.GetValues(typeof(EntrytagFormat));
        private static readonly string[] FormatLabels = BuildFormatLabels(FormatValues);

        private const string DialogueTextOption = "Dialogue Text";
        internal const string NoCodeOption = "–";
        internal const string NoSuffixLabel = "None";

        private readonly Settings _prefs;
        private readonly TranscriptSourceObjectRow _sourceRow;
        private readonly TranscriptSourceChoiceRow _formatRow;
        private readonly TranscriptSourceStatusRow _customMethodRow;
        private readonly TranscriptSourceChoiceRow _languageRow;
        private readonly TranscriptSourceRow[] _rows;


        private readonly List<string> _languageOptions = new List<string> { DialogueTextOption };
        private readonly List<string> _suffixCodes = new List<string> { "" };
        private readonly List<string> _suffixLabels = new List<string> { NoSuffixLabel };

        private TranscriptSourceReport? _report;
        private string _lastWarning = "";


        private int _sourceGen = -1;
        private string _sourceKey = "";
        private UnityEngine.Object? _resolvedObject;
        private bool _resolvedFromManager;
        private int _managerDirty = -1;
        private int _managerGoDirty = -1;
        private readonly List<ExtraDatabases> _cachedExtras = new List<ExtraDatabases>();
        private readonly List<int> _cachedExtraDirty = new List<int>();
        private readonly List<DialogueDatabase> _cachedDatabases = new List<DialogueDatabase>();
        private EntrytagFormat _cachedManagerFormat;
        private bool _hasRememberedCache;


        private bool _rememberedSynced;
        private string _lastRememberedPaths = "";
        private int _lastRememberedFormat = -1;


        private int _langGen = -1;
        private readonly List<DialogueDatabase> _langDatabases = new List<DialogueDatabase>();
        private readonly List<int> _langDirtyCounts = new List<int>();


        private int _customGen = -1;
        private DialogueDatabase.GetCustomEntrytagDelegate? _customAssigned;
        private DialogueSystemCustomEntrytag.Resolution _customResolution;


        internal int ResolveCallCount { get; private set; }
        internal int LanguageScanCount { get; private set; }

        private static string CustomFault(int marked) => marked > 1
            ? marked + " methods carry [FaceCueCustomEntrytag], so the baker uses none of them and no audio file " +
              "can find its transcript. Mark only the one your game assigns to getCustomEntrytag."
            : "The Entrytag Format is Custom, and no method carries [FaceCueCustomEntrytag] or is assigned to " +
              "DialogueDatabase.getCustomEntrytag, so no audio file can find its transcript. Mark the method your game " +
              "uses with [FaceCueCustomEntrytag].";


        public DialogueSystemTranscriptSource() : this(new Settings(saved: true))
        {
        }







        internal DialogueSystemTranscriptSource(string source, bool isManager, EntrytagFormat format, string language,
            string? fileSuffix)
            : this(new Settings(saved: false))
        {
            _prefs.SetString(PrefSource, source);
            _prefs.SetInt(PrefFormat, (int)format);
            _prefs.SetString(PrefLanguage, language);
            if (fileSuffix != null) _prefs.SetString(PrefFileSuffix, fileSuffix);
            _sourceRow.ShowingSecond = isManager;
            EnsureLanguagesCached(force: true);
        }

        private DialogueSystemTranscriptSource(Settings prefs)
        {
            _prefs = prefs;
            _sourceRow = new TranscriptSourceObjectRow
            {
                Label = "Dialogue Source",
                Tooltip = "The dialogue database whose lines give the clips their transcripts.\n\n" +
                    "Pick the database itself, or switch with the button at the left and pick the Dialogue Manager your " +
                    "game uses. A Dialogue Manager brings its own Entrytag Format, and the databases its Extra " +
                    "Databases component adds. One in a scene can be picked while that scene is open.",
                FirstType = typeof(DialogueDatabase),
                SecondType = typeof(DialogueSystemController),
                ToSecondTooltip = "Pick a Dialogue Manager instead",
                ToFirstTooltip = "Pick a Dialogue Database instead",
                AllowSceneObjects = true,
                Get = () => Source,
                Set = v =>
                {
                    _prefs.SetString(PrefSource, v ?? "");
                    _sourceGen = -1;
                },
            };
            _sourceRow.Invalid = () =>
            {
                if (string.IsNullOrEmpty(Source)) return false;
                EnsureSourceCached(force: false);
                return _resolvedObject == null && !_hasRememberedCache;
            };

            _formatRow = new TranscriptSourceChoiceRow
            {
                Label = "Entrytag Format",
                Tooltip = "How the game names each line's audio, the same setting as the Dialogue Manager's Entrytag " +
                    "Format. Pick the one your game uses, so each audio file finds its line.",
                Options = () => FormatLabels,
                Get = () => Math.Max(0, Array.IndexOf(FormatValues, StoredFormat())),
                Set = v => _prefs.SetInt(PrefFormat, (int)FormatValues[Mathf.Clamp(v, 0, FormatValues.Length - 1)]),

                Visible = () => !_sourceRow.ShowingSecond,
            };

            _customMethodRow = new TranscriptSourceStatusRow
            {
                Label = "Entrytag Method",
                Tooltip = "The method naming each line's audio when Entrytag Format is Custom.",
                Visible = () => CurrentFormat() == EntrytagFormat.Custom,
                Text = () =>
                {
                    EnsureCustomCached(force: false);
                    if (_customResolution.Method != null) return _customResolution.DisplayName;
                    return _customResolution.MarkedCount > 1
                        ? _customResolution.MarkedCount + " methods found"
                        : "Not found";
                },
                Status = () =>
                {
                    EnsureCustomCached(force: false);
                    return _customResolution.Method != null
                        ? TranscriptSourceRowStatus.Ready
                        : TranscriptSourceRowStatus.Problem;
                },
                StatusTooltip = () =>
                {
                    EnsureCustomCached(force: false);
                    if (_customResolution.Method == null) return CustomFault(_customResolution.MarkedCount);
                    return _customResolution.FromAttribute
                        ? _customResolution.DisplayName + " carries [FaceCueCustomEntrytag] and names each audio file."
                        : _customResolution.DisplayName + " is assigned to DialogueDatabase.getCustomEntrytag and names each audio file.";
                },
            };

            var suffixRow = new TranscriptSourceChoiceRow
            {
                Label = "File Suffix",
                Tooltip = "The language ending each audio file's name carries.\n\n" +
                    "None: the files carry the line's entrytag alone.\n" +
                    "_code: the files end in that language code, such as _el.",
                Options = () => _suffixLabels,
                Get = () => Math.Max(0, _suffixCodes.IndexOf(SelectedFileSuffix())),
                Set = v => _prefs.SetString(PrefFileSuffix, _suffixCodes[Mathf.Clamp(v, 0, _suffixCodes.Count - 1)]),
                Visible = () => _suffixCodes.Count > 1,
                ShowLabelBeside = true,
            };

            _languageRow = new TranscriptSourceChoiceRow
            {
                Label = "Language",
                Tooltip = "Which text field the clips take.\n\n" +
                    "Dialogue Text: the entry's main Dialogue Text field.\n" +
                    "A language code: that language's localized text field.\n\n" +
                    "Pick the language the voices in this folder speak.",
                Options = () => _languageOptions,
                Get = () => Math.Max(0, _languageOptions.IndexOf(DisplayOfLanguage(_prefs.GetString(PrefLanguage, "")))),
                Set = v =>
                {
                    string picked = v <= 0 || v >= _languageOptions.Count ? "" : _languageOptions[v];
                    _prefs.SetString(PrefLanguage, picked);

                    _prefs.SetString(PrefFileSuffix, picked);
                },
                Visible = () => _languageOptions.Count > 1,
                Beside = suffixRow,
            };

            _rows = new TranscriptSourceRow[] { _sourceRow, _formatRow, _customMethodRow, _languageRow };
            EnsureLanguagesCached(force: true);
        }




        public string DisplayName => SourceName;


        public string Description => "A line in a Dialogue System database, matched by the name the game gives its audio.";


        public string? SecondaryPathLabel => null;



        public IEnumerable<Clip> Discover(string primaryPath, string? secondaryPath = null)
        {
            IReadOnlyList<string> files = string.IsNullOrEmpty(primaryPath) || !Directory.Exists(primaryPath)
                ? Array.Empty<string>()
                : TopLevelAudio(primaryPath);
            foreach (TranscriptClip clip in FindClips(files))
                yield return new Clip(clip.ClipName, clip.Transcript, clip.AudioPath, clip.Language ?? "en");
        }


        public IEnumerable<TranscriptClip> FindClips(IReadOnlyList<string> audioFiles)
        {
            var clips = new List<TranscriptClip>();
            var counts = new DialogueSystemLineMap.Counts();
            EnsureSourceCached(force: true);
            EnsureLanguagesCached(force: true);
            EnsureCustomCached(force: true);

            DialogueSystemLineMap? map = BuildMap(counts, out string? setupProblem);
            if (map == null)
            {
                _report = MakeReport(counts, 0, 0, 0, setupProblem);
                return clips;
            }

            int unmatched = 0, duplicated = 0, empty = 0;
            foreach (KeyValuePair<string, string> audio in WithNames(audioFiles))
            {
                switch (map.TryGet(audio.Key, out DialogueSystemLineMap.Line line))
                {
                    case DialogueSystemLineMap.Match.None:
                        unmatched++;
                        break;
                    case DialogueSystemLineMap.Match.Duplicate:
                        duplicated++;
                        break;
                    default:
                        if (string.IsNullOrEmpty(line.Text)) { empty++; break; }
                        clips.Add(new TranscriptClip(audio.Value, line.Text, ClipLanguage()));
                        counts.CountClip(line);
                        break;
                }
            }

            _report = MakeReport(counts, unmatched, duplicated, empty, null);
            WarnOnce(counts);
            return clips;
        }




        public IReadOnlyList<TranscriptSourceRow> Rows
        {
            get
            {
                EnsureLanguagesCached(force: false);
                return _rows;
            }
        }


        public string? SetupMissing
        {
            get
            {
                if (string.IsNullOrEmpty(Source))
                    return _sourceRow.ShowingSecond ? "Pick a Dialogue Manager above." : "Pick a Dialogue Database above.";
                EnsureSourceCached(force: false);
                if (_resolvedObject == null && !_hasRememberedCache)
                    return _sourceRow.ShowingSecond
                        ? "The Dialogue Manager can't be read. Open its scene, or pick its prefab."
                        : "The Dialogue Database can't be found.";
                return _prefs.Saved ? null : LanguageProblem();
            }
        }


        private string? LanguageProblem()
        {
            EnsureLanguagesCached(force: false);
            string language = _prefs.GetString(PrefLanguage, "");
            string? missing = language != "" && !_languageOptions.Contains(language) ? language : null;
            if (missing == null && _prefs.HasKey(PrefFileSuffix))
            {
                string suffix = _prefs.GetString(PrefFileSuffix, "");
                if (suffix != "" && !_suffixCodes.Contains(suffix)) missing = suffix;
            }
            if (missing == null) return null;
            return _suffixCodes.Count > 1
                ? "The database has no \"" + missing + "\" text. Its languages are: " +
                  string.Join(", ", _suffixCodes.GetRange(1, _suffixCodes.Count - 1)) + "."
                : "The database has no \"" + missing + "\" text, only Dialogue Text. Leave the language out.";
        }


        public TranscriptSourceReport? Report => _report;


        public string? TranscriptLanguage
        {
            get
            {
                string language = SelectedLanguage();
                return language == "" ? null : NormalizeLanguage(language);
            }
        }




        private string Source => _prefs.GetString(PrefSource, "");

        private EntrytagFormat StoredFormat() => DecodeFormat(_prefs.GetInt(PrefFormat, (int)FormatValues[0]));

        private static EntrytagFormat DecodeFormat(int raw)
        {
            if (Enum.IsDefined(typeof(EntrytagFormat), raw)) return (EntrytagFormat)raw;

            if (raw == FormatValues.Length - 1) return EntrytagFormat.Custom;
            return FormatValues[0];
        }

        private EntrytagFormat CurrentFormat()
        {
            EnsureSourceCached(force: false);
            if (_resolvedFromManager) return _cachedManagerFormat;
            return StoredFormat();
        }

        private void EnsureSourceCached(bool force)
        {
            int gen = TranscriptSourceCache.Generation;
            string source = Source;
            if (!force && gen == _sourceGen && source == _sourceKey && IsCachedSourceStillValid())
                return;

            _sourceGen = gen;
            _sourceKey = source;
            _resolvedObject = null;
            _resolvedFromManager = false;
            _managerDirty = -1;
            _managerGoDirty = -1;
            _cachedExtras.Clear();
            _cachedExtraDirty.Clear();
            _cachedDatabases.Clear();
            _cachedManagerFormat = StoredFormat();
            _hasRememberedCache = false;

            if (string.IsNullOrEmpty(source)) return;

            ResolveCallCount++;
            UnityEngine.Object? managerObj = Resolve(source, typeof(DialogueSystemController));
            bool fromManager = managerObj != null
                || (source.StartsWith("GlobalObjectId_", StringComparison.Ordinal)
                    && Resolve(source, typeof(DialogueDatabase)) == null);
            _resolvedFromManager = fromManager;

            if (!fromManager)
            {
                var database = Resolve(source, typeof(DialogueDatabase)) as DialogueDatabase;
                _resolvedObject = database;
                if (database != null) _cachedDatabases.Add(database);
                return;
            }

            if (managerObj is DialogueSystemController manager)
            {
                _resolvedObject = manager;
                _managerDirty = EditorUtility.GetDirtyCount(manager);
                _managerGoDirty = EditorUtility.GetDirtyCount(manager.gameObject);
                if (manager.initialDatabase != null) _cachedDatabases.Add(manager.initialDatabase);


                foreach (ExtraDatabases extra in manager.GetComponents<ExtraDatabases>())
                {
                    _cachedExtras.Add(extra);
                    _cachedExtraDirty.Add(EditorUtility.GetDirtyCount(extra));
                    if (extra.databases == null) continue;
                    foreach (DialogueDatabase db in extra.databases)
                        if (db != null && !_cachedDatabases.Contains(db)) _cachedDatabases.Add(db);
                }
                _cachedManagerFormat = manager.displaySettings != null && manager.displaySettings.cameraSettings != null
                    ? manager.displaySettings.cameraSettings.entrytagFormat
                    : EntrytagFormat.ActorName_ConversationID_EntryID;
                RememberIfChanged(_cachedDatabases, _cachedManagerFormat);
                return;
            }


            string rememberedPaths = _prefs.GetString(PrefLastDatabases, "");
            _hasRememberedCache = !string.IsNullOrEmpty(rememberedPaths);
            if (!_hasRememberedCache) return;

            _cachedManagerFormat = DecodeFormat(_prefs.GetInt(PrefLastFormat, (int)FormatValues[0]));
            foreach (string path in rememberedPaths.Split('\n'))
            {
                if (string.IsNullOrEmpty(path)) continue;
                var db = AssetDatabase.LoadAssetAtPath<DialogueDatabase>(path);
                if (db != null) _cachedDatabases.Add(db);
            }
        }

        private bool IsCachedSourceStillValid()
        {
            if (string.IsNullOrEmpty(_sourceKey)) return true;
            if (ReferenceEquals(_resolvedObject, null)) return true;

            if (_resolvedObject == null) return false;
            if (!_resolvedFromManager) return true;

            var manager = (DialogueSystemController)_resolvedObject;
            if (EditorUtility.GetDirtyCount(manager) != _managerDirty) return false;
            if (EditorUtility.GetDirtyCount(manager.gameObject) != _managerGoDirty) return false;
            for (int i = 0; i < _cachedExtras.Count; i++)
            {
                ExtraDatabases extra = _cachedExtras[i];
                if (extra == null || EditorUtility.GetDirtyCount(extra) != _cachedExtraDirty[i]) return false;
            }
            return true;
        }

        private void RememberIfChanged(List<DialogueDatabase> databases, EntrytagFormat format)
        {
            var paths = new List<string>(databases.Count);
            foreach (DialogueDatabase db in databases)
            {
                string path = AssetDatabase.GetAssetPath(db);
                if (!string.IsNullOrEmpty(path)) paths.Add(path);
            }
            string joined = string.Join("\n", paths);
            int formatInt = (int)format;

            if (!_rememberedSynced)
            {
                _lastRememberedPaths = _prefs.GetString(PrefLastDatabases, "");
                _lastRememberedFormat = _prefs.HasKey(PrefLastFormat) ? _prefs.GetInt(PrefLastFormat, -1) : -1;
                _rememberedSynced = true;
            }
            if (joined == _lastRememberedPaths && formatInt == _lastRememberedFormat) return;

            _lastRememberedPaths = joined;
            _lastRememberedFormat = formatInt;
            _prefs.SetString(PrefLastDatabases, joined);
            _prefs.SetInt(PrefLastFormat, formatInt);
        }

        private void EnsureCustomCached(bool force)
        {
            int gen = TranscriptSourceCache.Generation;
            DialogueDatabase.GetCustomEntrytagDelegate? assigned = DialogueDatabase.getCustomEntrytag;
            if (!force && _customGen == gen && ReferenceEquals(_customAssigned, assigned)) return;

            _customGen = gen;
            _customAssigned = assigned;
            _customResolution = DialogueSystemCustomEntrytag.Resolve();
        }

        private DialogueSystemLineMap? BuildMap(DialogueSystemLineMap.Counts counts, out string? setupProblem)
        {
            setupProblem = SetupMissing;
            if (setupProblem != null) return null;
            if (_cachedDatabases.Count == 0)
            {
                setupProblem = "The Dialogue Manager has no database.";
                return null;
            }

            EntrytagFormat format = CurrentFormat();
            Func<Conversation, DialogueEntry, string>? custom = null;
            if (format == EntrytagFormat.Custom)
            {
                EnsureCustomCached(force: false);
                custom = _customResolution.Method;
                counts.CustomMarkedMethods = _customResolution.MarkedCount;
                if (custom == null) counts.CustomMissing = true;
            }

            string language = SelectedLanguage();
            string code = SelectedFileSuffix();
            return DialogueSystemLineMap.Build(_cachedDatabases, format, custom, language, code, counts);
        }



        private string SelectedLanguage()
        {
            string language = _prefs.GetString(PrefLanguage, "");
            return _languageOptions.Contains(language) ? language : "";
        }

        private string SelectedFileSuffix()
        {
            if (!_prefs.HasKey(PrefFileSuffix))
            {
                string language = SelectedLanguage();
                if (language == "" && _prefs.HasKey(PrefDialogueTextCode))
                {
                    string legacy = _prefs.GetString(PrefDialogueTextCode, NoCodeOption);
                    return legacy == NoCodeOption || !_suffixCodes.Contains(legacy) ? "" : legacy;
                }
                return language;
            }
            string suffix = _prefs.GetString(PrefFileSuffix, "");
            if (suffix == "") return "";
            return _suffixCodes.Contains(suffix) ? suffix : SelectedLanguage();
        }

        private static string DisplayOfLanguage(string language) => language == "" ? DialogueTextOption : language;

        private string ClipLanguage()
        {
            string language = SelectedLanguage();
            return language == "" ? "en" : NormalizeLanguage(language);
        }


        internal static string NormalizeLanguage(string code)
        {
            string normalized = LanguageNameMap.NormalizeToIso6391(code);
            if (normalized.Length == 2) return normalized.ToLowerInvariant();
            int cut = code.IndexOfAny(new[] { '-', '_' });
            return cut > 0 ? LanguageNameMap.NormalizeToIso6391(code.Substring(0, cut)).ToLowerInvariant() : normalized;
        }

        private void EnsureLanguagesCached(bool force)
        {
            EnsureSourceCached(force);
            if (!force && _langGen == _sourceGen && SameDatabaseSignature(_cachedDatabases))
                return;

            _langGen = _sourceGen;
            _langDatabases.Clear();
            _langDirtyCounts.Clear();
            _languageOptions.Clear();
            _languageOptions.Add(DialogueTextOption);
            _suffixCodes.Clear();
            _suffixCodes.Add("");
            _suffixLabels.Clear();
            _suffixLabels.Add(NoSuffixLabel);

            if (_cachedDatabases.Count == 0) return;

            LanguageScanCount++;
            var codes = new List<string>();
            for (int i = 0; i < _cachedDatabases.Count; i++)
            {
                DialogueDatabase db = _cachedDatabases[i];
                _langDatabases.Add(db);
                _langDirtyCounts.Add(EditorUtility.GetDirtyCount(db));
                DialogueSystemLineMap.AddLocalizations(db, codes);
            }
            codes.Sort(StringComparer.Ordinal);
            for (int i = 0; i < codes.Count; i++)
            {
                _languageOptions.Add(codes[i]);
                _suffixCodes.Add(codes[i]);
                _suffixLabels.Add("_" + codes[i]);
            }
        }

        private bool SameDatabaseSignature(List<DialogueDatabase> current)
        {
            if (current.Count != _langDatabases.Count) return false;
            for (int i = 0; i < current.Count; i++)
            {
                DialogueDatabase db = current[i];
                if (!ReferenceEquals(db, _langDatabases[i])) return false;
                if (db == null || EditorUtility.GetDirtyCount(db) != _langDirtyCounts[i]) return false;
            }
            return true;
        }



        private static TranscriptSourceReport MakeReport(DialogueSystemLineMap.Counts counts,
            int unmatched, int duplicated, int empty, string? setupProblem)
        {
            var lines = new List<TranscriptSourceReportLine>();
            if (setupProblem != null)
                lines.Add(new TranscriptSourceReportLine(setupProblem, 1, "", TranscriptReportEffect.NotCovered));
            lines.Add(new TranscriptSourceReportLine("Audio Without Transcript", unmatched,
                "Audio files whose name matches no dialogue entry. Check that the Entrytag Format, Language and File " +
                "Suffix match the game, and that the folder holds this database's audio.", TranscriptReportEffect.NotCovered));
            lines.Add(new TranscriptSourceReportLine("Two Transcripts for the Audio", duplicated,
                "Audio files whose name two dialogue entries produce, so the baker can't tell which transcript is spoken. " +
                "They won't bake. Give the entries names of their own, with another Entrytag Format or a Title.", TranscriptReportEffect.NotCovered));
            lines.Add(new TranscriptSourceReportLine("Transcript Is Empty", empty,
                "Audio files whose transcript is empty in the chosen language. They won't bake.", TranscriptReportEffect.NotCovered));

            lines.Add(new TranscriptSourceReportLine("Audio Name Unknown", counts.CustomMissing ? 0 : counts.InvalidNames,
                "Transcripts whose audio name the game can't make, because the actor is in a database this one doesn't " +
                "hold, so their audio can't be found. Pick the Dialogue Manager that adds the other databases through " +
                "Extra Databases, or add that database to this one.", TranscriptReportEffect.WithoutAudio));
            lines.Add(new TranscriptSourceReportLine("Values Filled In", counts.ClipsWithVariables,
                "Transcripts that show a variable. They take the variable's Initial Value, which the game may change " +
                "while it runs. Check these audio files if what is said differs.", TranscriptReportEffect.MayDiffer));
            lines.Add(new TranscriptSourceReportLine("Runtime Values Left Out", counts.ClipsWithRuntimeParts,
                "Transcripts with a part only the running game makes, such as code that writes part of the transcript, or " +
                "a prompt for the player to type something. That part is left out, so give these audio files a transcript " +
                "of their own if what is said needs it.", TranscriptReportEffect.MayDiffer));
            return new TranscriptSourceReport
            {
                Title = SourceName,
                Lines = lines,
                TranscriptsThatMayDiffer = counts.ClipsThatMayDiffer,
            };
        }


        private void WarnOnce(DialogueSystemLineMap.Counts counts)
        {
            if (counts.InvalidNames == 0 && !counts.CustomMissing && counts.CustomMarkedMethods <= 1)
            {
                _lastWarning = "";
                return;
            }
            string explanation;
            if (counts.CustomMarkedMethods > 1)
                explanation = "More than one method carries [FaceCueCustomEntrytag], so the Cue Baker used none of " +
                    "them and no line has a name. Mark the one method your game assigns to getCustomEntrytag.";
            else if (counts.CustomMissing)
                explanation = "The Entrytag Format is Custom, and no method carries [FaceCueCustomEntrytag] or is " +
                    "assigned to getCustomEntrytag in the editor, so no line has a name. Mark the method your game " +
                    "uses with [FaceCueCustomEntrytag].";
            else
                explanation = "{" + counts.InvalidNames + "} lines can't be named, so no audio file can find them. " +
                    "Their actor is usually in another database: pick the Dialogue Manager whose Extra Databases " +
                    "component adds it, or add that database to this one.";
            if (explanation == _lastWarning) return;
            _lastWarning = explanation;
            Debug.LogWarning("[FaceCue] Dialogue System Lines Without a Name.\n\n" + explanation);
        }



        private static string[] BuildFormatLabels(EntrytagFormat[] values)
        {
            var labels = new string[values.Length];
            for (int i = 0; i < values.Length; i++)
                labels[i] = ObjectNames.NicifyVariableName(values[i].ToString());
            return labels;
        }


        internal static UnityEngine.Object? Resolve(string value, Type type)
        {
            if (string.IsNullOrEmpty(value)) return null;
            if (value.StartsWith("GlobalObjectId_", StringComparison.Ordinal))
            {
                if (!GlobalObjectId.TryParse(value, out GlobalObjectId id)) return null;
                UnityEngine.Object? found = GlobalObjectId.GlobalObjectIdentifierToObjectSlow(id);
                if (found == null || type.IsInstanceOfType(found)) return found;
                return found is GameObject go && typeof(Component).IsAssignableFrom(type) ? go.GetComponent(type) : null;
            }
            string full = Path.GetFullPath(value).Replace(Path.DirectorySeparatorChar, '/');
            string root = Path.GetFullPath(Application.dataPath).Replace(Path.DirectorySeparatorChar, '/');
            if (!full.StartsWith(root, StringComparison.OrdinalIgnoreCase)) return null;
            return AssetDatabase.LoadAssetAtPath("Assets" + full.Substring(root.Length), type);
        }


        private static List<string> TopLevelAudio(string folder)
        {
            var byStem = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (string ext in AudioExtensions)
            {
                foreach (string file in Directory.GetFiles(folder, "*" + ext))
                {
                    if (!file.EndsWith(ext, StringComparison.OrdinalIgnoreCase)) continue;
                    string stem = Path.GetFileNameWithoutExtension(file);
                    if (!byStem.ContainsKey(stem)) byStem[stem] = file;
                }
            }
            return new List<string>(byStem.Values);
        }



        private static IEnumerable<KeyValuePair<string, string>> WithNames(IReadOnlyList<string> files)
        {
            var sorted = new List<string>(files);
            sorted.Sort(StringComparer.Ordinal);
            foreach (string file in sorted)
                yield return new KeyValuePair<string, string>(Path.GetFileNameWithoutExtension(file), file);
        }


        private sealed class Settings
        {
            private readonly Dictionary<string, string>? _held;

            internal Settings(bool saved) => _held = saved ? null : new Dictionary<string, string>();

            internal bool Saved => _held == null;

            internal bool HasKey(string key) => _held == null ? EditorPrefs.HasKey(key) : _held.ContainsKey(key);

            internal string GetString(string key, string fallback)
            {
                if (_held == null) return EditorPrefs.GetString(key, fallback);
                return _held.TryGetValue(key, out string value) ? value : fallback;
            }

            internal void SetString(string key, string value)
            {
                if (_held == null) EditorPrefs.SetString(key, value);
                else _held[key] = value;
            }

            internal int GetInt(string key, int fallback)
            {
                if (_held == null) return EditorPrefs.GetInt(key, fallback);
                return _held.TryGetValue(key, out string value)
                    && int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed)
                        ? parsed
                        : fallback;
            }

            internal void SetInt(string key, int value)
            {
                if (_held == null) EditorPrefs.SetInt(key, value);
                else _held[key] = value.ToString(CultureInfo.InvariantCulture);
            }
        }
    }
}
#endif
