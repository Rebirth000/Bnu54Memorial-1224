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

using UnityEditor;
using UnityEngine;

using Firecrest.Editor;
using Firecrest.Systems.FaceCue;
using Firecrest.Systems.FaceCue.Editor;
using Firecrest.Systems.FaceCue.Editor.Baker.Input;
using Firecrest.Systems.FaceCue.Sentis.Asr;
using Firecrest.Systems.FaceCue.Sentis.Backends.OnnxRuntime;
using Firecrest.Systems.FaceCue.Sentis.Input;
using Firecrest.Systems.FaceCue.Sentis.Lid;
using Firecrest.Systems.FaceCue.Sentis.Manifest;

using FaceCueDrawers = Firecrest.Systems.FaceCue.Editor.FaceCueEditorDrawers;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{
    internal sealed partial class FaceCueSpeechProductionToolsWindow
    {

        [LunulaCabrioleStedmanPurl(_tenneOudJesses)] private const string VolvaMillefioriQuarto = "No attempt may be made to derive the source of the compiled parts."; [System.Diagnostics.Conditional("GUILLOCHE_VELLUM")] private sealed class LunulaCabrioleStedmanPurl : Attribute { public LunulaCabrioleStedmanPurl(string text) { _ = text; } }
        private const string PrefAsrInputMode = RecognizeInputs.PrefInputMode;
        private const string PrefAsrSingleAudio = RecognizeInputs.PrefSingleAudio;
        private const string PrefAsrAudioFolder = RecognizeInputs.PrefAudioFolder;
        private const string PrefAsrFormat = RecognizeInputs.PrefFormat;
        private const string PrefAsrCsvPath = RecognizeInputs.PrefCsvPath;
        private const string PrefAsrOutputBeside = RecognizeInputs.PrefOutputBeside;
        private const string PrefAsrTxtDir = RecognizeInputs.PrefTxtDir;
        private const string PrefAsrLanguageAuto = RecognizeInputs.PrefLanguageAuto;
        private const string PrefAsrLanguageCode = RecognizeInputs.PrefLanguageCode;
        private const string PrefAsrStrategy = RecognizeInputs.PrefStrategy;
        private const string PrefAsrBatchSize = RecognizeInputs.PrefBatchSize;
        private const string PrefAsrInputExpanded = "FCD:asrWindow:inputExpanded";
        private const string PrefAsrPipelineExpanded = "FCD:asrWindow:pipelineExpanded";
        private const string PrefAsrOutputExpanded = "FCD:asrWindow:outputExpanded";
        private const string PrefAsrResultsExpanded = "FCD:asrWindow:resultsExpanded";


        private const string PrefAsrOverwrite = RecognizeInputs.PrefOverwrite;
        private const string PrefAsrBackupLimit = RecognizeInputs.PrefBackupLimit;
        private const string PrefAsrOverwriteExpanded = "FCD:asrWindow:overwriteExpanded";


        private const int FormatTxt = 0;
        private const int FormatCsv = 1;
        private static readonly string[] FormatLabels = { "TXT Sidecar", "Spreadsheet" };




        private const int StrategySpecialized = RecognizeInputs.StrategySpecialized;
        private const int StrategyMultilingual = RecognizeInputs.StrategyMultilingual;
        private static readonly string[] StrategyLabels = { "Specialized", "Multilingual" };
        private static readonly string[] SpecializedLanguageLabels = { "English" };

        private const int DefaultBatchSize = RecognizeInputs.DefaultBatchSize;
        private const int MaxBatchSize = RecognizeInputs.MaxBatchSize;

        private int _asrInputMode = InputSingle;
        private string _asrSingleAudio = "";
        private string _asrAudioFolder = "";
        private int _asrFormat = FormatTxt;
        private string _asrCsvPath = "";
        private bool _asrOutputBeside = true;
        private string _asrTxtDir = "";
        private bool _asrIncludeSubfolders;
        private bool _asrKeepSubfolders = true;
        private bool _asrLanguageAuto = true;
        private string _asrLanguageCode = "";
        private int _asrStrategy = StrategyMultilingual;
        private int _asrBatchSize = DefaultBatchSize;
        private OverwritePolicy _asrOverwrite = OverwritePolicy.Ask;
        private const int DefaultAsrBackupLimit = RecognizeInputs.DefaultBackupLimit;

        private int _asrBackupLimit = DefaultAsrBackupLimit;
        private bool _asrOverwriteExpanded = true;

        private bool _asrInputExpanded = true;
        private bool _asrPipelineExpanded = true;
        private bool _asrOutputExpanded = true;
        private bool _asrResultsExpanded = true;


        private bool _asrModelAvailable;
        private bool _asrModelNeedsUpdate;
        private bool _asrEnglishPackAvailable;
        private IReadOnlyList<string> _asrSupportedLangs = Array.Empty<string>();
        private HashSet<string>? _asrLangGate6393;
        private string _asrLastOutputPath = "";


        [LunulaCabrioleStedmanPurl(nameof(_murrineMezairDobby))] private const string _tenneOudJesses = "A modified or repackaged version of this may not be distributed.";
        private readonly RecognizeInputs _recognizeInputs = new RecognizeInputs();

        private RecognizeInputs CaptureRecognizeInputs()
        {
            RecognizeInputs i = _recognizeInputs;
            i.Batch = _asrInputMode == InputBatch;
            i.SingleAudio = _asrSingleAudio;
            i.AudioFolder = _asrAudioFolder;
            i.Strategy = _asrStrategy;
            i.LanguageAuto = _asrLanguageAuto;
            i.LanguageCode = _asrLanguageCode;
            i.Format = (TranscriptGenerateMode)_asrFormat;
            i.CsvPath = _asrCsvPath;
            i.OutputBeside = _asrOutputBeside;
            i.TxtDir = _asrTxtDir;
            i.IncludeSubfolders = _asrIncludeSubfolders;
            i.KeepSubfolders = _asrKeepSubfolders;
            i.Overwrite = _asrOverwrite;
            i.BackupLimit = _asrBackupLimit;
            i.BatchSize = _asrBatchSize;
            i.CrossLanguage = _asrCrossLanguage;
            i.CrossLanguageMode = _asrCrossLanguageMode;
            i.CrossLanguageRung = _asrCrossLanguageRung;
            i.CrossLanguageWriteSpans = _asrCrossLanguageWriteSpans;
            return i;
        }



        private RecognizeInputs CaptureRecognizeRunInputs()
        {
            RecognizeInputs i = CaptureRecognizeInputs();
            i.Provider = SelectedProvider();
            return i;
        }


        private void LoadRecognizePrefs()
        {
            RecognizeInputs saved = RecognizeInputs.LoadSaved();
            _asrInputMode = saved.Batch ? InputBatch : InputSingle;
            _asrSingleAudio = saved.SingleAudio;
            _asrAudioFolder = saved.AudioFolder;
            _asrFormat = (int)saved.Format;
            _asrCsvPath = saved.CsvPath;
            _asrOutputBeside = saved.OutputBeside;
            _asrTxtDir = saved.TxtDir;
            _asrIncludeSubfolders = saved.IncludeSubfolders;
            _asrKeepSubfolders = saved.KeepSubfolders;
            _asrLanguageAuto = saved.LanguageAuto;
            _asrLanguageCode = saved.LanguageCode;
            _asrStrategy = saved.Strategy;
            _asrBatchSize = saved.BatchSize;
            _asrOverwrite = saved.Overwrite;
            _asrBackupLimit = saved.BackupLimit;
            _asrOverwriteExpanded = EditorPrefs.GetBool(PrefAsrOverwriteExpanded, true);
            LoadCrossLanguagePrefs(saved);
            _asrInputExpanded = EditorPrefs.GetBool(PrefAsrInputExpanded, true);
            _asrPipelineExpanded = EditorPrefs.GetBool(PrefAsrPipelineExpanded, true);
            _asrOutputExpanded = EditorPrefs.GetBool(PrefAsrOutputExpanded, true);
            _asrResultsExpanded = EditorPrefs.GetBool(PrefAsrResultsExpanded, true);
        }


        [LunulaCabrioleStedmanPurl(_metopePicot)] private const string _murrineMezairDobby = "Training a model on these sources needs the author's agreement first.";


        private void DrawRecognizeSpeechBody()
        {
            FaceCueDrawers.Section("Input", ref _asrInputExpanded, DrawRecognizeInputBody,
                helpKey: "speechtools.recognize.input");
            EditorPrefs.SetBool(PrefAsrInputExpanded, _asrInputExpanded);

            FaceCueDrawers.Section("Pipeline", ref _asrPipelineExpanded, DrawRecognizePipelineBody,
                helpKey: "speechtools.recognize.pipeline");
            EditorPrefs.SetBool(PrefAsrPipelineExpanded, _asrPipelineExpanded);
            FaceCueDrawers.Section("Output", ref _asrOutputExpanded, DrawRecognizeOutputBody,
                helpKey: "speechtools.recognize.output");
            EditorPrefs.SetBool(PrefAsrOutputExpanded, _asrOutputExpanded);
            FaceCueDrawers.Section("Results", ref _asrResultsExpanded, DrawRecognizeResultsBody,
                helpKey: "speechtools.results");
            EditorPrefs.SetBool(PrefAsrResultsExpanded, _asrResultsExpanded);
        }

        private void DrawRecognizeInputBody()
        {
            FaceCueDrawers.SegmentedRowField("Mode", InputModeLabels,
                () => _asrInputMode, v => { _asrInputMode = v; EditorPrefs.SetInt(PrefAsrInputMode, v); },
                FieldTier.Basic,
                tooltip: "How much is transcribed in one go.\n\n" +
                    "Single: one clip.\n" +
                    "Batch: every clip in a folder. A clip that already has a transcript follows Existing " +
                    "files, under Output.",
                selectionKey: "FCD:asrWindow:inputMode");

            if (_asrInputMode == InputBatch)
            {
                DrawFolderField("Audio Folder", () => _asrAudioFolder,
                    v => { _asrAudioFolder = v; EditorPrefs.SetString(PrefAsrAudioFolder, v); },
                    "Folder of audio clips to transcribe. A clip that already has a transcript in the chosen format follows Existing Files, under Output.");
                FolderListingRows.IncludeSubfolders(() => _asrIncludeSubfolders,
                    v => { _asrIncludeSubfolders = v; EditorPrefs.SetBool(RecognizeInputs.PrefIncludeSubfolders, v); },
                    "FCD:asrWindow:includeSubfolders", _asrFormat == (int)TranscriptGenerateMode.CsvIndex
                        ? FolderListingRows.IncludeTooltipByName : FolderListingRows.IncludeTooltip);
                {
                    bool txt = _asrFormat == (int)TranscriptGenerateMode.TxtSidecar;
                    var listing = FolderListingCache.Peek(_asrAudioFolder, _asrIncludeSubfolders, FolderListing.AudioExtensions,
                        null, oneFilePerName: !txt, out bool listingNow);
                    bool allInOneFolder = txt && !_asrOutputBeside && !string.IsNullOrEmpty(_asrTxtDir) && _asrIncludeSubfolders
                        && !_asrKeepSubfolders;
                    FolderListingRows.FolderCheck(_asrFolderCheck, ConflictWords.Recognize, RecognizeNoticeCheck(listing),
                        listingNow && _asrIncludeSubfolders, allInOneFolder,
                        0, null, new Rect(0f, 0f, position.width, position.height), Repaint);
                }
            }
            else
            {
                DrawPathField("Audio Clip", () => _asrSingleAudio,
                    v => { _asrSingleAudio = v; EditorPrefs.SetString(PrefAsrSingleAudio, v); },
                    () => EditorUtility.OpenFilePanel("Audio clip", DefaultDir(_asrSingleAudio), "wav,ogg,mp3,flac"),
                    "An AudioClip asset to transcribe, or a typed path to a file (wav / ogg / mp3 / flac).",
                    dualAssetType: typeof(AudioClip));
            }

            DrawStrategyRow();

            if (_asrStrategy == StrategySpecialized)
            {
                FaceCueDrawers.IntDropdownField("Language", SpecializedLanguageLabels,
                    () => 0, _ => { }, FieldTier.Basic,
                    tooltip: "The English-specialized model transcribes English only.",
                    selectionKey: "FCD:asrWindow:specializedLanguage");
            }
            else
            {
                FaceCueDrawers.DropdownButtonField("Language", AsrLanguageLabel(), OpenAsrLanguagePicker,
                    FieldTier.Basic,
                    tooltip: "Language spoken in the audio. Pick one, or Auto to detect it per clip. " +
                        "Limited to the languages the downloaded pack supports.",
                    selectionKey: "FCD:asrWindow:language");
                DrawEnglishSpecializedNudge();
            }
        }

        private void DrawRecognizeOutputBody()
        {
            FaceCueDrawers.SegmentedRowField("Format", FormatLabels,
                () => _asrFormat, v => { _asrFormat = v; EditorPrefs.SetInt(PrefAsrFormat, v); },
                FieldTier.Basic,
                tooltip: "What each transcript is written as.\n\n" +
                    "TXT Sidecar: one .txt per clip, named after it.\n" +
                    "Spreadsheet: each clip's line filled in, or added, in a CSV spreadsheet.",
                selectionKey: "FCD:asrWindow:format");

            FaceCueDrawers.Field<bool>("Output Beside Source",
                () => _asrOutputBeside,
                v => { _asrOutputBeside = v; EditorPrefs.SetBool(PrefAsrOutputBeside, v); },
                FieldTier.Basic,
                tooltip: "Writes each transcript into the same folder as the audio it was transcribed from. " +
                    "Off, transcripts go to the Output Path below.");



            if (_asrOutputBeside && _asrFormat == FormatCsv)
            {
                string besideCsv = AsrBesideCsvPath() ?? "";
                if (besideCsv.Length > 0)
                {
                    FaceCueDrawers.InfoBox("The spreadsheet is named " + Path.GetFileName(besideCsv) + ".",
                        MessageType.None);
                }
            }

            if (!_asrOutputBeside && _asrFormat == FormatTxt)
            {
                DrawFolderField("Output Path", () => _asrTxtDir,
                    v => { _asrTxtDir = v; EditorPrefs.SetString(PrefAsrTxtDir, v); },
                    "Folder the transcripts are written into, one .txt per clip.");
                if (_asrInputMode == InputBatch && _asrIncludeSubfolders)
                {
                    FolderListingRows.SubfoldersLayout(() => _asrKeepSubfolders,
                        v => { _asrKeepSubfolders = v; EditorPrefs.SetBool(RecognizeInputs.PrefKeepSubfolders, v); },
                        "FCD:asrWindow:keepSubfolders");
                }
            }

            if (_asrFormat == FormatCsv)
            {
                if (!_asrOutputBeside)
                {
                    DrawPathField("Output Path", () => _asrCsvPath,
                        v => { _asrCsvPath = v; EditorPrefs.SetString(PrefAsrCsvPath, v); },
                        () => EditorUtility.SaveFilePanel("Transcript Spreadsheet", DefaultDir(_asrCsvPath), "transcripts", "csv"),
                        "The CSV spreadsheet the transcripts are written into. Pick an existing one or name a new " +
                        "file, it's created if it doesn't exist.\n\n" +
                        "Only each clip's own Text cell, and its Language cell when the sheet has one, is written. " +
                        "Every other row and column stays as it was.",
                        dualAssetType: typeof(TextAsset),
                        allowNew: true);
                }

                RecognizePlanner.ResolveCsvPath(CaptureRecognizeInputs(), out string? resolvedSheet);
                string sheetPath = resolvedSheet ?? "";
                if (Spreadsheet.IsWorkbook(sheetPath))
                {
                    FaceCueDrawers.InfoBox(
                        "Transcripts can't be written into an Excel workbook. Save the sheet as CSV UTF-8 and pick that " +
                        "file instead.",
                        MessageType.Warning);
                }
                else
                {
                    SpreadsheetRows.Draw(sheetPath, "FCD:asrWindow:sheet:", "Same as Language",
                        "every line is in the language the Language row sets, and no language is written.");
                }
            }

            FaceCueDrawers.Title("Overwrite Policy", null, DrawAsrOverwriteBody, ref _asrOverwriteExpanded,
                withLine: false, nested: true);
            EditorPrefs.SetBool(PrefAsrOverwriteExpanded, _asrOverwriteExpanded);
        }

        private string? AsrTxtDir() => RecognizePlanner.TxtDir(CaptureRecognizeInputs());

        [LunulaCabrioleStedmanPurl(nameof(VolvaMillefioriQuarto))] private const string _metopePicot = "The licence requires that this notice remain.";
        private readonly FolderListingRows.KeptCheck _asrNoticeCheck = new FolderListingRows.KeptCheck();

        private ClipConflicts.Result? RecognizeNoticeCheck(FolderListing? listing)
        {
            if (listing == null) return null;
            var settings = (_asrFormat == (int)TranscriptGenerateMode.CsvIndex, _asrOutputBeside, _asrKeepSubfolders,
                (string?)_asrTxtDir, (string?)null);
            if (_asrNoticeCheck.Holds(listing, settings)) return _asrNoticeCheck.Check;
            RecognizeInputs inputs = CaptureRecognizeInputs();
            return _asrNoticeCheck.Keep(listing, settings,
                AsrTranscriptGenerator.CheckFolder(listing, inputs.Format, RecognizePlanner.TxtDir(inputs), inputs.KeepSubfolders));
        }

        private string? AsrBesideCsvPath() => RecognizePlanner.BesideCsvPath(CaptureRecognizeInputs());

        private void DrawAsrOverwriteBody()
        {
            FaceCueDrawers.SegmentedRowField<OverwritePolicy>("Existing Files",
                () => _asrOverwrite,
                v => { _asrOverwrite = v; EditorPrefs.SetInt(PrefAsrOverwrite, (int)v); },
                FieldTier.Basic,
                tooltip: "What to do with clips that already have a transcript.\n\n" +
                    "Skip: keeps them, so a second run only fills the gaps. The one to use when you " +
                    "have hand-corrected any of them.\n" +
                    "Overwrite: transcribes them again, which is what you want after changing the " +
                    "model or the language. In a spreadsheet, this replaces the text in each clip's Text Column.\n" +
                    "Ask: prompts each time.",
                segments: OverwritePolicySegments.Standard);

            if (_asrOverwrite != OverwritePolicy.Skip)
            {
                TtsSettingRow.Int("Backup Versions",
                    () => _asrBackupLimit,
                    v => { _asrBackupLimit = Mathf.Max(0, v); EditorPrefs.SetInt(PrefAsrBackupLimit, _asrBackupLimit); },
                    () => _asrBackupLimit != DefaultAsrBackupLimit,
                    () => { EditorPrefs.DeleteKey(PrefAsrBackupLimit); _asrBackupLimit = DefaultAsrBackupLimit; },
                    "How many timestamped backup runs to keep in transcript_bak~. 0 keeps every run.",
                    FieldTier.Advanced);



                bool limitShown = FaceCueTierState.ShouldRender(FieldTier.Advanced);
                FaceCueDrawers.InfoBox(
                    "Overwrite transcribes clips that already have a transcript again. The old versions are saved " +
                    "to a transcript_bak~ folder next to them, one timestamped subfolder per run" +
                    (limitShown ? ", trimmed to the limit above," : ",") +
                    " so nothing is lost silently.",
                    MessageType.Info);
            }
            else
            {
                FaceCueDrawers.InfoBox(
                    "Skip only transcribes clips that are missing a transcript. Existing ones are left as they are.",
                    MessageType.None);
            }
        }



        private void DrawRecognizeResultsBody()
        {
            if (!string.IsNullOrEmpty(_error)) FaceCueDrawers.InfoBox(_error, MessageType.Error);
            else if (!string.IsNullOrEmpty(_status)) FaceCueDrawers.InfoBox(_status, MessageType.Info);

            if (!_asrModelAvailable && _asrModelNeedsUpdate)
            {
                string name = _asrStrategy == StrategySpecialized ? "English Specialized" : "Multilingual";
                FaceCueDrawers.InfoBox(
                    $"The {name} ASR model pack has an update it needs before it can run. Update it from Setup " +
                    "to generate transcripts, or switch the Strategy above.",
                    MessageType.Warning);
                FaceCueDrawers.Button(
                    new GUIContent("Update ASR Model…", "Open Setup to update the ASR model pack."),
                    PhonemeCueBakerSetupWindow.Open, horizontalIndent: 0f);
            }
            else if (!_asrModelAvailable)
            {
                string name = _asrStrategy == StrategySpecialized ? "English Specialized" : "Multilingual";
                FaceCueDrawers.InfoBox(
                    $"The {name} ASR model pack isn't downloaded. Download it from Setup to generate " +
                    "transcripts, or switch the Strategy above.",
                    MessageType.Warning);
                FaceCueDrawers.Button(
                    new GUIContent("Download ASR Model…", "Open Setup to download the ASR model pack."),
                    PhonemeCueBakerSetupWindow.Open, horizontalIndent: 0f);
            }
            else
            {
                bool batch = _asrInputMode == InputBatch;
                FaceCueDrawers.Button(
                    new GUIContent(batch ? "Recognize Batch" : "Recognize",
                        batch ? "Transcribe the clips in the folder. One that already has a transcript follows Existing Files, under Output."
                              : "Transcribe the clip and write its transcript in the chosen format."),
                    OffGui(RecognizeSpeech), horizontalIndent: 0f, height: 96f);
            }

            float h = EditorGUIUtility.singleLineHeight * FaceCueDrawers.GutterPickerHeightScale
                + FaceCueDrawers.FieldHeightPadding;
            Rect r = GUILayoutUtility.GetRect(0f, h, GUILayout.ExpandWidth(true), GUILayout.Height(h));
            FaceCueDrawers.GutterPicker(r, "Show In",
                "Reveal the written transcript(s) in the Project window or the OS explorer.",
                a => ShowInMenu(a, _asrLastOutputPath));
        }



        private void DrawStrategyRow()
        {
            FaceCueDrawers.IntDropdownField("Strategy", StrategyLabels,
                () => _asrStrategy,
                v =>
                {
                    if (v == _asrStrategy) return;
                    _asrStrategy = v;
                    EditorPrefs.SetInt(PrefAsrStrategy, v);
                    RefreshRecognizeAvailability();
                },
                FieldTier.Basic,
                tooltip: "Which transcript model to use.\n\n" +
                    "Specialized: English only, about twice as fast, and it produces the same English " +
                    "transcripts. The one to use on an English project.\n" +
                    "Multilingual: covers every supported language, and is the only choice once a " +
                    "line is not in English.",
                selectionKey: "FCD:asrWindow:strategy");
        }




        private void DrawEnglishSpecializedNudge()
        {
            if (_asrLanguageAuto || !IsEnglishCode(_asrLanguageCode)) return;

            FaceCueDrawers.InfoBox(
                "English Specialized transcribes English about twice as fast, with identical results. " +
                (_asrEnglishPackAvailable
                    ? "Switch the Strategy to Specialized to use it."
                    : "Download it from the Setup window to use it."),
                MessageType.Info);

            Action onClick;
            if (_asrEnglishPackAvailable)
                onClick = () =>
                {
                    _asrStrategy = StrategySpecialized;
                    EditorPrefs.SetInt(PrefAsrStrategy, StrategySpecialized);
                    RefreshRecognizeAvailability();
                    Repaint();
                };
            else
                onClick = PhonemeCueBakerSetupWindow.Open;

            FaceCueDrawers.Button(
                new GUIContent(
                    _asrEnglishPackAvailable ? "Use English Specialized" : "Download English Specialized…",
                    _asrEnglishPackAvailable
                        ? "Switch the Strategy to the faster English-specialized model."
                        : "Open Setup to download the English-specialized model pack."),
                onClick, horizontalIndent: 0f);
        }

        private static bool IsEnglishCode(string code1) =>
            string.Equals(code1, "en", StringComparison.OrdinalIgnoreCase);

        private string SelectedPackId() => RecognizePlanner.PackIdFor(CaptureRecognizeInputs());



        private HashSet<string> AsrLangGate6393()
        {
            if (_asrLangGate6393 != null) return _asrLangGate6393;
            var gate = new HashSet<string>(StringComparer.Ordinal);
            foreach (string code1 in _asrSupportedLangs)
            {
                string code3 = To6393(code1);
                if (!string.IsNullOrEmpty(code3)) gate.Add(code3);
            }
            _asrLangGate6393 = gate;
            return gate;
        }

        private string AsrLanguageLabel()
        {
            if (_asrLanguageAuto) return "Auto-Detect Per Clip";
            string c3 = To6393(_asrLanguageCode);
            if (string.IsNullOrEmpty(c3)) return string.IsNullOrEmpty(_asrLanguageCode) ? "Auto" : _asrLanguageCode;
            return LanguageDisplayMap.ResolveDisplayName(c3);
        }

        private void OpenAsrLanguagePicker()
        {
            Rect screen = GUIUtility.GUIToScreenRect(FaceCueDrawers.LastDropdownActivatorRect);
            string current = _asrLanguageAuto ? "" : To6393(_asrLanguageCode);
            FaceCueLanguagePicker.Show(screen, current, host: null,
                onPicked: code3 =>
                {
                    LanguageDisplayMap.Entry? e = LanguageDisplayMap.TryGet(code3);
                    _asrLanguageCode = (e.HasValue && !string.IsNullOrEmpty(e.Value.Iso6391)) ? e.Value.Iso6391 : code3;
                    _asrLanguageAuto = false;
                    EditorPrefs.SetString(PrefAsrLanguageCode, _asrLanguageCode);
                    EditorPrefs.SetBool(PrefAsrLanguageAuto, false);
                    Repaint();
                },
                allowedIso6393: AsrLangGate6393(),
                onAutoDetect: () =>
                {
                    _asrLanguageAuto = true;
                    EditorPrefs.SetBool(PrefAsrLanguageAuto, true);
                    Repaint();
                });
        }






        private void DrawRecognizePipelineBody()
        {
            IReadOnlyList<InferenceProvider> supported = TtsSupportedProviders();

            FaceCueDrawers.InfoBox(
                "Pick which hardware transcribes. CPU works everywhere, though it is slower for this " +
                "model. DirectML and CUDA use the GPU. Verify fills in the dots below with each provider's " +
                "state, and clicking a dot's label opens the Execution Provider window.",
                MessageType.Info);

            if (supported.Count == 0)
            {
                FaceCueDrawers.InfoBox("No execution providers in this build.", MessageType.Warning);
                return;
            }

            InferenceProvider selected = SelectedProvider();
            var labels = new string[supported.Count];
            int currentIdx = 0;
            for (int i = 0; i < supported.Count; i++)
            {
                labels[i] = BackendLabel(supported[i]);
                if (supported[i] == selected) currentIdx = i;
            }

            float fieldPad = FaceCueDrawers.FieldHeightPadding;
            float btnH = EditorGUIUtility.singleLineHeight + fieldPad;
            float btnGutter = FaceCueDrawers.RowVerticalPadding;

            if (supported.Count == 1)
            {
                EditorGUILayout.BeginHorizontal();
                FaceCueDrawers.ReadOnlyTextRow("Backend", labels[0], FieldTier.Basic);
                if (supported[0] == InferenceProvider.Cpu)
                {
                    GUILayout.Space(4f);
                    CpuThreadsControl.DrawButton(CpuThreadsButtonWidth, btnH, btnGutter);
                }
                GUILayout.Space(4f);
                DrawPipelineSetupButton(btnH, btnGutter);
                EditorGUILayout.EndHorizontal();
            }
            else
            {
                EditorGUILayout.BeginHorizontal();
                FaceCueDrawers.IntDropdownField("Backend", labels,
                    () => currentIdx,
                    v => SetSelectedProvider(supported[Mathf.Clamp(v, 0, supported.Count - 1)]),
                    FieldTier.Basic,
                    tooltip: "Which hardware runs transcription. CPU works everywhere. DirectML and " +
                             "CUDA use the GPU when your machine supports them.",
                    selectionKey: "FCD:asrWindow:backend",
                    fieldHeightPad: fieldPad);
                if (selected == InferenceProvider.Cpu)
                {
                    GUILayout.Space(4f);
                    CpuThreadsControl.DrawButton(CpuThreadsButtonWidth, btnH, btnGutter);
                }
                GUILayout.Space(4f);
                FaceCueDrawers.Button(
                    new GUIContent("Verify",
                        "Re-check which execution providers are installed on this machine. " +
                        "Updates the status dots below for CPU, DirectML and CUDA."),
                    VerifyAllTtsBackends,
                    horizontalIndent: 0f, width: 90f, height: btnH, verticalGutter: btnGutter);
                GUILayout.Space(4f);
                DrawPipelineSetupButton(btnH, btnGutter);
                EditorGUILayout.EndHorizontal();
            }



            TtsSettingRow.Int("Batch Size",
                () => _asrBatchSize,
                v => { _asrBatchSize = Mathf.Clamp(v, 1, MaxBatchSize); EditorPrefs.SetInt(PrefAsrBatchSize, _asrBatchSize); },
                () => _asrBatchSize != DefaultBatchSize,
                () => { EditorPrefs.DeleteKey(PrefAsrBatchSize); _asrBatchSize = DefaultBatchSize; },
                "How many clips are transcribed together in a folder run.\n\n" +
                    "Lower: uses less graphics memory, the safer choice on a smaller graphics card.\n" +
                    "Higher: faster, and uses more graphics memory.",
                FieldTier.Basic);

            EditorGUILayout.BeginHorizontal();
            FaceCueModelCacheRegistry.DrawIndicator();
            GUILayout.FlexibleSpace();
            DrawTtsBackendDot(InferenceProvider.Cpu);
            GUILayout.Space(DotGroupSpacing);
            DrawTtsBackendDot(InferenceProvider.Dml);
            GUILayout.Space(DotGroupSpacing);
            DrawTtsBackendDot(InferenceProvider.Cuda);
            EditorGUILayout.EndHorizontal();

            if (CudaProviderLoader.ProvidersChecked && selected != InferenceProvider.Cpu
                && selected != CudaProviderLoader.ActiveProvider)
            {
                string msg = ProviderInstalled(selected)
                    ? $"{BackendLabel(selected)} is installed but is not the active provider. Open the " +
                      "Execution Provider window to switch to it. That needs an editor restart."
                    : $"{BackendLabel(selected)} isn't installed on this machine. Open the Execution " +
                      "Provider window to switch providers or add it.";
                FaceCueDrawers.InfoBox(msg, MessageType.Warning);
                FaceCueDrawers.Button(
                    new GUIContent("Open Execution Provider",
                        "Choose the execution provider the Cue Baker and the speech tools run on."),
                    ProviderSwitchWindow.Open,

                    horizontalIndent: 0f, height: btnH * 1.5f, verticalGutter: btnGutter);
            }
        }





        private void RecognizeSpeech()
        {
            if (_asrInputMode == InputBatch) RecognizeBatch();
            else RecognizeSingle();
        }

        private void RecognizeSingle()
        {
            string audioPath = TtsEditorPaths.ToAbsoluteUnderProject(_asrSingleAudio);
            if (string.IsNullOrEmpty(_asrSingleAudio) || !File.Exists(audioPath))
            {
                SetError("Pick an audio clip first.");
                return;
            }
            if (!TryResolveAsrCsv(out string? csvPath)) return;



            RecognizeInputs inputs = CaptureRecognizeRunInputs();
            bool replacing = false;
            if (RecognizePlanner.HasTranscript(inputs, audioPath, csvPath))
            {
                if (!ResolveOverwrite(ref _asrOverwrite, PrefAsrOverwrite, 1, "transcript",
                    out bool overwriteSingle))
                    return;
                if (!overwriteSingle)
                {
                    SetStatus($"Kept the transcript already there for "
                        + $"'{Path.GetFileNameWithoutExtension(audioPath)}'.");
                    return;
                }



                RecognizePlanner.BackupExisting(inputs, audioPath, csvPath);
                replacing = true;
            }

            try
            {
                EditorUtility.DisplayProgressBar("FaceCue Speech Production Tools",
                    AsrTranscriptGenerator.IsResident ? "Transcribing…" : ModelLoadLabel(SelectedProvider()), 0.5f);
                _resolver ??= new CompoundModelAssetResolver();
                bool written = RecognizePlanner.TranscribeClip(inputs, audioPath, csvPath, _resolver.Manifest,
                    _asrSupportedLangs, _lidModelAvailable, replacing, out string reason, out AsrTranscriptionResult? report);

                string clipId = Path.GetFileNameWithoutExtension(audioPath);
                _asrLastOutputPath = RecognizePlanner.OutputPath(inputs, audioPath, csvPath);

                if (written)
                {
                    AssetDatabase.Refresh();
                    PingIfInProject(_asrLastOutputPath);
                    SetStatus($"Wrote transcript for '{clipId}'."
                        + AsrTranscriptGenerator.LongFormNote(report));
                }
                else
                {
                    SetStatus($"No transcript written for '{clipId}'. {reason}");
                }
            }
            catch (Exception e)
            {
                if (!OnnxRuntimeLoadDiagnostics.TryReportError(e, SetError))
                {
                    SetError($"{e.GetType().Name}: {e.Message}");
                    FaceCueConsole.Error(
                        "Recognize Speech Failed.",
                        "An error stopped the speech recognizer, so no transcript was made. The error is below.\n\n" + e,
                        null);
                }
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
        }

        private void RecognizeBatch()
        {
            string audioDir = TtsEditorPaths.ToAbsoluteUnderProject(_asrAudioFolder);
            if (string.IsNullOrEmpty(_asrAudioFolder) || !Directory.Exists(audioDir))
            {
                SetError("Pick an audio folder first.");
                return;
            }
            if (!TryResolveAsrCsv(out string? csvPath)) return;


            RecognizeInputs checkInputs = CaptureRecognizeInputs();
            if (!FaceCueConflictPromptWindow.Resolve(ConflictWords.Recognize, RecognizePlanner.FolderCheck(checkInputs).Conflicts,
                    RecognizePlanner.WritesAllInOneFolder(checkInputs)))
                return;

            var asrCollMode = (TranscriptGenerateMode)_asrFormat;
            string? asrTxtDir = AsrTxtDir();
            int asrCollisions = AsrTranscriptGenerator.CountExisting(audioDir, asrCollMode, csvPath, asrTxtDir,
                _asrIncludeSubfolders, _asrKeepSubfolders);
            if (!ResolveOverwrite(ref _asrOverwrite, PrefAsrOverwrite, asrCollisions, "transcript", out bool asrOverwrite))
                return;

            try
            {
                EditorUtility.DisplayProgressBar("FaceCue Speech Production Tools",
                    AsrTranscriptGenerator.IsResident ? "Transcribing batch…" : ModelLoadLabel(SelectedProvider()), 0f);
                _resolver ??= new CompoundModelAssetResolver();
                var mode = (TranscriptGenerateMode)_asrFormat;

                TranscriptGenerateResult result = RecognizePlanner.TranscribeFolder(
                    CaptureRecognizeRunInputs(), audioDir, csvPath, asrOverwrite, _resolver.Manifest,
                    _asrSupportedLangs, _lidModelAvailable,
                    (done, total) => EditorUtility.DisplayCancelableProgressBar(
                        "FaceCue Speech Production Tools", $"Transcribing batch… {done}/{total}", total > 0 ? (float)done / total : 0f));

                _asrLastOutputPath = mode == TranscriptGenerateMode.CsvIndex
                    ? csvPath ?? ""
                    : asrTxtDir ?? audioDir;
                AssetDatabase.Refresh();
                SetStatus($"Wrote {result.Written} transcript(s) for the {result.Missing} missing. " +
                    $"{result.Fallback} left without one, which a transcript-decoder bake will leave out." +
                    $"{(result.Cancelled ? " Cancelled." : "")}"
                    + AsrTranscriptGenerator.LongFormNote(result));
            }
            catch (Exception e)
            {
                if (!OnnxRuntimeLoadDiagnostics.TryReportError(e, SetError))
                {
                    SetError($"{e.GetType().Name}: {e.Message}");
                    FaceCueConsole.Error(
                        "Recognize Speech Stopped.",
                        "An error stopped the batch partway, so the clips after it have no transcript yet. The transcripts " +
                        "already written are kept. The error is below.\n\n" + e,
                        null);
                }
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
        }


        private bool TryResolveAsrCsv(out string? csvPath)
        {
            if (RecognizePlanner.TryResolveCsv(CaptureRecognizeInputs(), out csvPath)) return true;

            if (Spreadsheet.IsWorkbook(csvPath))
                SetError("Transcripts can't be written into an Excel workbook. Save the sheet as CSV UTF-8 and pick that file.");
            else if (_asrOutputBeside)
                SetError(_asrInputMode == InputBatch
                    ? "Pick an audio folder first."
                    : "Pick an audio clip first.");
            else
                SetError("Pick a CSV spreadsheet, or name a new one, for the Spreadsheet format.");
            return false;
        }

        private void RefreshRecognizeAvailability()
        {
            _resolver ??= new CompoundModelAssetResolver();
            try
            {
                string packId = SelectedPackId();
                _asrModelAvailable = AsrTranscriptGenerator.IsModelAvailable(_resolver.Manifest, packId: packId);
                _asrModelNeedsUpdate = !_asrModelAvailable && _resolver.Manifest.TryGetPackUpdate(packId, out _, out _);
                _asrSupportedLangs = _asrModelAvailable
                    ? AsrTranscriptGenerator.GetSupportedLanguages(_resolver.Manifest, packId)
                    : Array.Empty<string>();
                _asrEnglishPackAvailable = AsrTranscriptGenerator.IsModelAvailable(
                    _resolver.Manifest, packId: AsrTranscriptGenerator.PackIdEnglish);
                RefreshCrossLanguageAvailability(_resolver.Manifest);
            }
            catch
            {
                _asrModelAvailable = false;
                _asrModelNeedsUpdate = false;
                _asrSupportedLangs = Array.Empty<string>();
                _asrEnglishPackAvailable = false;
                _lidModelAvailable = false;
            }
            _asrLangGate6393 = null;
            Repaint();
        }

    }
}
#endif
