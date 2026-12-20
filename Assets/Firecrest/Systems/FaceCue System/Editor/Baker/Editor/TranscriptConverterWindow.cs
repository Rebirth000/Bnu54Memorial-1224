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
using Firecrest.Systems.FaceCue.Editor;
using Firecrest.Systems.FaceCue.Editor.Baker.Input;
using Firecrest.Systems.FaceCue.Sentis.Input;
using Firecrest.Systems.FaceCue.Sentis.Phonemize;
using FaceCueDrawers = Firecrest.Systems.FaceCue.Editor.FaceCueEditorDrawers;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{









    internal sealed class TranscriptConverterWindow : EditorWindow
    {
        private const string PrefRoot = "Firecrest.FaceCue.Baker.TranscriptConverter.";
        private const string PrefSourceFolder = PrefRoot + "SourceFolder";
        private const string PrefSourceCsv = PrefRoot + "SourceCsv";
        private const string PrefOutput = PrefRoot + "Output";
        private const string PrefDirection = PrefRoot + "Direction";
        private const string PrefCellPolicy = PrefRoot + "CellPolicy";
        private const string PrefLanguageAuto = PrefRoot + "LanguageAuto";
        private const string PrefLanguageCode = PrefRoot + "LanguageCode";
        private const string PrefBeside = PrefRoot + "BesideSource";
        private const string PrefIncludeSubfolders = PrefRoot + "IncludeSubfolders";
        private const string PrefOverwrite = PrefRoot + "OverwritePolicy";
        private const string PrefBackupLimit = PrefRoot + "BackupLimit";
        private const string PrefOverwriteExpanded = PrefRoot + "OverwriteExpanded";
        private const string PrefShowAdvanced = PrefRoot + "ShowAdvanced";
        private const string PrefShowExpert = PrefRoot + "ShowExpert";
        private const string PrefInputExpanded = PrefRoot + "InputExpanded";
        private const string PrefOutputExpanded = PrefRoot + "OutputExpanded";
        private const string PrefResultsExpanded = PrefRoot + "ResultsExpanded";


        private static readonly string[] DirectionLabels = { "TXT to Spreadsheet", "Spreadsheet to TXT" };
        private const int DirectionToIndex = 0;
        private const int DirectionToSidecars = 1;


        private static readonly Color TopBarAdvancedTint = new Color(0xBB / 255f, 0x8F / 255f, 0x1C / 255f, 1f);
        private static readonly Color TopBarExpertTint = new Color(0x8C / 255f, 0x1B / 255f, 0x1B / 255f, 1f);

        private const string IndexFileName = "transcripts.csv";
        private const int DefaultBackupLimit = 10;

        private int _direction;
        private string _sourceFolder = "";
        private bool _includeSubfolders;
        private string _sourceCsv = "";
        private string _outputDir = "";
        private bool _besideSource = true;

        private bool _refreshFilled;

        private bool _languageAuto = true;
        private string _languageCode = "";

        private OverwritePolicy _overwrite = OverwritePolicy.Ask;
        private int _backupLimit = DefaultBackupLimit;
        private bool _overwriteExpanded = true;

        private bool _showAdvanced;
        private bool _showExpert;
        private bool _inputExpanded = true;
        private bool _outputExpanded = true;
        private bool _resultsExpanded = true;

        private Vector2 _scroll;
        private string _lastSummary = "";
        private string? _lastError;
        private readonly List<string> _lastNotes = new List<string>();


        [MillefioriIntarsia(nameof(GraticuleLunula))] private const string _claviusDeneb = "Teaching an AI model from this material is not allowed without permission.";

        [MenuItem("Tools/FaceCue/Cue Baker Tools/Transcript Converter", priority = 22)]
        public static void Open()
        {
            var win = GetWindow<TranscriptConverterWindow>("Transcript Converter");
            win.minSize = new Vector2(560, 360);
            win.Show();
        }

        private void OnEnable()
        {
            _direction = Mathf.Clamp(EditorPrefs.GetInt(PrefDirection, DirectionToIndex), 0, 1);
            _sourceFolder = EditorPrefs.GetString(PrefSourceFolder, "");
            _includeSubfolders = EditorPrefs.GetBool(PrefIncludeSubfolders, false);
            _sourceCsv = EditorPrefs.GetString(PrefSourceCsv, "");
            _outputDir = EditorPrefs.GetString(PrefOutput, "");
            _besideSource = EditorPrefs.GetBool(PrefBeside, true);

            _refreshFilled = Mathf.Clamp(EditorPrefs.GetInt(PrefCellPolicy, 0), 0, 1) == 1;
            _languageAuto = EditorPrefs.GetBool(PrefLanguageAuto, true);
            _languageCode = EditorPrefs.GetString(PrefLanguageCode, "");
            _overwrite = (OverwritePolicy)Mathf.Clamp(
                EditorPrefs.GetInt(PrefOverwrite, (int)OverwritePolicy.Ask), 0, 2);
            _backupLimit = Mathf.Max(0, EditorPrefs.GetInt(PrefBackupLimit, DefaultBackupLimit));
            _overwriteExpanded = EditorPrefs.GetBool(PrefOverwriteExpanded, true);
            _showAdvanced = EditorPrefs.GetBool(PrefShowAdvanced, false);
            _showExpert = EditorPrefs.GetBool(PrefShowExpert, false);
            _inputExpanded = EditorPrefs.GetBool(PrefInputExpanded, true);
            _outputExpanded = EditorPrefs.GetBool(PrefOutputExpanded, true);
            _resultsExpanded = EditorPrefs.GetBool(PrefResultsExpanded, true);
        }

        private bool ToIndex => _direction == DirectionToIndex;



        [MillefioriIntarsia(nameof(s_isochronismZeitnotBouffant))] private const string GraticuleLunula = "Do not reverse engineer the compiled assemblies that come with this."; [System.Diagnostics.Conditional("RIDDLING_CYMATIUM_CREANCE")] private sealed class MillefioriIntarsia : Attribute { public MillefioriIntarsia(string text) { _ = text; } }
        private string EffectiveOutputDir
        {
            get
            {
                if (!_besideSource) return _outputDir;
                try
                {
                    if (ToIndex)
                    {
                        return string.IsNullOrEmpty(_sourceFolder) ? "" : Path.GetFullPath(_sourceFolder);
                    }
                    return string.IsNullOrEmpty(_sourceCsv)
                        ? ""
                        : Path.GetDirectoryName(Path.GetFullPath(_sourceCsv)) ?? "";
                }
                catch (Exception)
                {
                    return "";
                }
            }
        }

        private string EffectiveIndexPath =>
            string.IsNullOrEmpty(EffectiveOutputDir) ? "" : Path.Combine(EffectiveOutputDir, IndexFileName);





        private void OnGUI()
        {


            using var tierOverride = FaceCueTierState.LocalOverride(_showAdvanced, _showExpert);

            FaceCueDrawers.BeginThemedInspector(isCustomEditor: false);
            try
            {
                FaceCueDrawers.WindowHeader(
                    "Transcript Converter",
                    "Turns a folder of per-clip .txt transcripts into a single transcripts.csv, "
                    + "or takes a transcripts.csv apart into one .txt per clip.");

                DrawTopControlBar();



                _scroll = EditorGUILayout.BeginScrollView(_scroll);
                try
                {
                    GUILayout.Space(8);
                    EditorGUILayout.BeginHorizontal();
                    GUILayout.Space(12);
                    EditorGUILayout.BeginVertical();

                    FaceCueDrawers.Section("Input", ref _inputExpanded, DrawInputBody,
                        helpKey: "transcriptconverter.input");
                    EditorPrefs.SetBool(PrefInputExpanded, _inputExpanded);

                    FaceCueDrawers.Section("Output", ref _outputExpanded, DrawOutputBody,
                        helpKey: "transcriptconverter.output");
                    EditorPrefs.SetBool(PrefOutputExpanded, _outputExpanded);

                    FaceCueDrawers.Section("Results", ref _resultsExpanded, DrawResultsBody);
                    EditorPrefs.SetBool(PrefResultsExpanded, _resultsExpanded);

                    EditorGUILayout.EndVertical();
                    GUILayout.Space(12);
                    EditorGUILayout.EndHorizontal();
                    GUILayout.Space(8);
                }
                finally
                {
                    EditorGUILayout.EndScrollView();
                }


                FaceCueDrawers.FlushDeferredTooltip();
            }
            finally
            {
                FaceCueDrawers.EndThemedInspector(isCustomEditor: false);
            }
        }



        private void DrawTopControlBar()
        {
            FaceCueDrawers.HeadlessBox(DrawTopControlBarBody,
                nested: true,
                overrideBackground: EditorTheme.HexColor("#2A2620"),
                overrideBorder: FaceCueDrawers.TitleHairlineColor);
        }

        private void DrawTopControlBarBody()
        {
            const float rowH = 22f;
            const float gutter = 0f;
            const float buttonGap = 4f;
            const float toggleW = 100f;
            const float foldW = 100f;
            const float toolsW = 130f;
            const float topBottomPad = 3f;

            bool advancedAvail = FaceCueTierState.AdvancedAvailable;
            bool expertAvail = FaceCueTierState.ExpertAvailable;

            GUILayout.Space(topBottomPad);
            EditorGUILayout.BeginHorizontal(GUILayout.Height(rowH));
            try
            {
                DrawTopBarSeparator();
                DrawToolsDropdown(toolsW, rowH);
                DrawTopBarSeparator();

                if (advancedAvail)
                {
                    FaceCueDrawers.ToggleButton(
                        onLabel: "Advanced", offLabel: "Advanced",
                        getter: () => _showAdvanced,
                        setter: v =>
                        {
                            if (v == _showAdvanced) return;
                            _showAdvanced = v;
                            EditorPrefs.SetBool(PrefShowAdvanced, _showAdvanced);
                        },
                        overrideOnBorder: TopBarAdvancedTint,
                        overrideOnLabelColor: TopBarAdvancedTint,
                        width: toggleW, height: rowH, verticalGutter: gutter);
                    GUILayout.Space(buttonGap);
                }

                if (expertAvail)
                {
                    FaceCueDrawers.ToggleButton(
                        onLabel: "Expert", offLabel: "Expert",
                        getter: () => _showExpert,
                        setter: v =>
                        {
                            if (v == _showExpert) return;
                            _showExpert = v;
                            EditorPrefs.SetBool(PrefShowExpert, _showExpert);
                        },
                        overrideOnBorder: TopBarExpertTint,
                        overrideOnLabelColor: TopBarExpertTint,
                        width: toggleW, height: rowH, verticalGutter: gutter);
                }

                if (advancedAvail || expertAvail) DrawTopBarSeparator();

                FaceCueDrawers.Button(
                    new GUIContent("Expand All", "Expand every section in this window."),
                    () => SetAllSectionsExpanded(true),
                    width: foldW, height: rowH, verticalGutter: gutter);
                GUILayout.Space(buttonGap);
                FaceCueDrawers.Button(
                    new GUIContent("Collapse All", "Collapse every section in this window."),
                    () => SetAllSectionsExpanded(false),
                    width: foldW, height: rowH, verticalGutter: gutter);

                GUILayout.FlexibleSpace();
            }
            finally
            {
                EditorGUILayout.EndHorizontal();
            }

            GUILayout.Space(topBottomPad);
        }

        private static void DrawTopBarSeparator()
        {
            GUILayout.Space(6);
            Rect sep = GUILayoutUtility.GetRect(1f, 1f, GUILayout.Width(1f), GUILayout.ExpandHeight(true));
            EditorGUI.DrawRect(sep, FaceCueDrawers.TitleHairlineColor);
            GUILayout.Space(6);
        }

        private void SetAllSectionsExpanded(bool expanded)
        {
            _inputExpanded = expanded;
            _outputExpanded = expanded;
            _resultsExpanded = expanded;
            _overwriteExpanded = expanded;
            EditorPrefs.SetBool(PrefInputExpanded, expanded);
            EditorPrefs.SetBool(PrefOutputExpanded, expanded);
            EditorPrefs.SetBool(PrefResultsExpanded, expanded);
            EditorPrefs.SetBool(PrefOverwriteExpanded, expanded);
            Repaint();
        }




        private void DrawToolsDropdown(float width, float height)
        {
            Rect rect = GUILayoutUtility.GetRect(
                width, height, GUILayout.Width(width), GUILayout.Height(height));
            FaceCueDrawers.GutterPicker(rect, "Tools",
                "Open a FaceCue tooling window. Click to pick which one to open.",
                ShowToolsDropdownMenu, enabled: true);
        }

        private static List<RigSetupTextDropdown.Item> BuildToolItems()
        {
            var items = new List<RigSetupTextDropdown.Item>();
            items.Add(RigSetupTextDropdown.Item.Pick(
                "Cue Registry", selected: false, onPick: () => RegistryWindow.Open()));
            items.Add(RigSetupTextDropdown.Item.Pick(
                "Cue Clip Composer", selected: false, onPick: () => FaceCueClipComposerWindow.Open()));
            items.Add(RigSetupTextDropdown.Item.SeparatorRow());
            items.Add(RigSetupTextDropdown.Item.Pick(
                "Cue Baker", selected: false, onPick: PhonemeCueBakerWindow.Open));
            items.Add(RigSetupTextDropdown.Item.Pick(
                "Speech Production Tools", selected: false, onPick: FaceCueSpeechProductionToolsWindow.Open));
            items.Add(RigSetupTextDropdown.Item.SeparatorRow());
            items.Add(RigSetupTextDropdown.Item.Pick(
                "Articy Converter", selected: false,
                onPick: PhonemeCueBakerArticyConverterWindow.Open));
            return items;
        }

        private static void ShowToolsDropdownMenu(Rect activator)
        {
            Rect screen = new Rect(GUIUtility.GUIToScreenPoint(activator.position), activator.size);
            RigSetupTextDropdown.Show(screen, BuildToolItems());
        }



        private void DrawInputBody()
        {
            FaceCueDrawers.SegmentedRowField("Mode", DirectionLabels,
                () => _direction,
                v =>
                {
                    if (v == _direction) return;
                    _direction = v;
                    EditorPrefs.SetInt(PrefDirection, _direction);
                    ClearResult();
                },
                FieldTier.Basic,
                tooltip: "Which way to convert.\n\n"
                    + "TXT to Spreadsheet: reads every .txt in a folder and writes one transcripts.csv.\n"
                    + "Spreadsheet to TXT: reads a spreadsheet, a CSV file or an Excel workbook, and writes one .txt "
                    + "per line.",
                selectionKey: "FCD:transcriptConverter:direction");



            if (ToIndex)
            {
                DrawFolderField("Transcript Path", () => _sourceFolder,
                    v => { _sourceFolder = v; EditorPrefs.SetString(PrefSourceFolder, v); },
                    "Folder holding the transcripts. Every .txt in it becomes a row, named after the "
                    + "file, so anything in there that is not a transcript is listed in the summary.");
                FolderListingRows.IncludeSubfolders(() => _includeSubfolders,
                    v => { _includeSubfolders = v; EditorPrefs.SetBool(PrefIncludeSubfolders, v); },
                    PrefIncludeSubfolders, FolderListingRows.IncludeTooltipByName);
                if (_includeSubfolders)
                {
                    var listing = FolderListingCache.Peek(_sourceFolder, true, FolderListing.TextExtensions, null,
                        oneFilePerName: true, out bool listingNow);
                    FolderListingRows.FolderCheck(_folderCheck, ConflictWords.TranscriptConverter,
                        FolderListingRows.ByNameCheck(ConflictWords.TranscriptConverter, listing), listingNow, false,
                        0, null, new Rect(0f, 0f, position.width, position.height), Repaint);
                }
                return;
            }

            DrawPathField("Transcript Path", () => _sourceCsv,
                v => { _sourceCsv = v; EditorPrefs.SetString(PrefSourceCsv, v); },
                () => EditorUtility.OpenFilePanel("Transcript Spreadsheet", DefaultDir(_sourceCsv), "csv,xlsx"),
                "The spreadsheet to take apart, a CSV file or an Excel workbook. Each line becomes a .txt named after " +
                "its Name Column.",
                dualAssetType: typeof(UnityEngine.Object),
                selectionKey: "FCD:transcriptConverter:sourceCsv");
            SpreadsheetRows.Draw(_sourceCsv, "FCD:transcriptConverter:sheet:", null, null, ClearResult);
        }



        private void DrawOutputBody()
        {
            FaceCueDrawers.Field<bool>("Output Beside Source",
                () => _besideSource,
                v => { _besideSource = v; EditorPrefs.SetBool(PrefBeside, v); },
                FieldTier.Basic,
                tooltip: "Writes the converted transcripts into the same folder as the source. "
                    + "Off, they go to the Output Folder below.");

            if (!_besideSource)
            {
                DrawFolderField("Output Folder", () => _outputDir,
                    v => { _outputDir = v; EditorPrefs.SetString(PrefOutput, v); },
                    "Folder to write into. Created if missing.");
            }

            if (ToIndex)
            {
                DrawFilledRows();
                DrawLanguage();
                SpreadsheetRows.Draw(EffectiveIndexPath, "FCD:transcriptConverter:outSheet:", "Same as Language",
                    "every line is in the language the Language row sets.", ClearResult);
            }

            DrawOverwritePolicy();
        }

        private static readonly string[] FilledRowsOptions = { "Keep", "Refresh" };

        private void DrawFilledRows()
        {
            FaceCueDrawers.SegmentedRowField("Rows Already Filled In", FilledRowsOptions,
                () => _refreshFilled ? 1 : 0,
                v => { _refreshFilled = v == 1; EditorPrefs.SetInt(PrefCellPolicy, v); },
                FieldTier.Basic,
                tooltip: "What happens to a line of the spreadsheet that already has a transcript.\n\n"
                    + "Keep: fills in the blank lines and leaves the rest as written.\n"
                    + "Refresh: replaces them with what is in the folder.\n\n"
                    + "Only the lines of the clips in the folder are touched. Every other row and column stays as it was.");
        }

        private void DrawLanguage()
        {
            FaceCueDrawers.DropdownButtonField("Language", LanguageLabel(), OpenLanguagePicker,
                FieldTier.Basic,
                tooltip: "The language to record against every row.\n\n"
                    + "A sidecar file holds only the words, so the index needs this from somewhere. "
                    + "Auto reads each transcript and works it out from the writing and the wording.\n\n"
                    + "Auto is least sure on very short lines, and between languages that share an "
                    + "alphabet. Results lists every line it read with little confidence, so a "
                    + "wrong one is worth a look before you bake.",
                selectionKey: "FCD:transcriptConverter:language");
        }

        private void DrawOverwritePolicy()
        {
            FaceCueDrawers.Title("Overwrite Policy", null, DrawOverwritePolicyBody, ref _overwriteExpanded,
                withLine: false, nested: true);
            EditorPrefs.SetBool(PrefOverwriteExpanded, _overwriteExpanded);
        }

        private void DrawOverwritePolicyBody()
        {
            FaceCueDrawers.SegmentedRowField<OverwritePolicy>("Existing Files",
                () => _overwrite,
                v => OverwritePolicyResolver.Set(ref _overwrite, PrefOverwrite, v),
                FieldTier.Basic,
                tooltip: "What to do with transcripts that are already there.\n\n"
                    + "Skip: keeps them.\n"
                    + "Overwrite: replaces them, and merges into a spreadsheet that is already there.\n"
                    + "Ask: prompts each time.",
                segments: OverwritePolicySegments.Standard);

            if (_overwrite == OverwritePolicy.Skip)
            {
                FaceCueDrawers.InfoBox(
                    "Skip never touches a file that is already there. A missing .txt is written, and "
                    + "a transcripts.csv that is already there is left exactly as it is, so nothing is merged into it.",
                    MessageType.Info);
                return;
            }

            FaceCueDrawers.Field<int>("Backup Versions",
                () => _backupLimit,
                v => { _backupLimit = Mathf.Max(0, v); EditorPrefs.SetInt(PrefBackupLimit, _backupLimit); },
                FieldTier.Advanced,
                tooltip: "How many timestamped backup runs to keep in transcript_bak~. 0 keeps every run.");



            bool limitShown = FaceCueTierState.ShouldRender(FieldTier.Advanced);
            FaceCueDrawers.InfoBox(
                "A converted transcript is usually edited by hand afterwards, so overwriting one is "
                + "destructive. The existing files are copied to a transcript_bak~ folder beside them "
                + "first, one timestamped subfolder per run"
                + (limitShown ? ", trimmed to the limit above." : "."),
                MessageType.Info);
        }



        private void DrawResultsBody()
        {
            DrawRunButton();

            if (!string.IsNullOrEmpty(_lastError))
            {
                FaceCueDrawers.InfoBox(_lastError, MessageType.Error);
                return;
            }

            if (string.IsNullOrEmpty(_lastSummary))
            {
                FaceCueDrawers.InfoBox("Nothing converted yet.", MessageType.None);
                return;
            }

            FaceCueDrawers.InfoBox(_lastSummary, MessageType.Info);
            if (_lastNotes.Count > 0)
            {
                FaceCueDrawers.InfoBox(string.Join("\n", _lastNotes), MessageType.Warning);
            }
        }

        private void DrawRunButton()
        {
            bool ready = ToIndex
                ? !string.IsNullOrEmpty(_sourceFolder) && Directory.Exists(_sourceFolder)
                : !string.IsNullOrEmpty(_sourceCsv) && File.Exists(_sourceCsv);
            ready = ready && !string.IsNullOrEmpty(EffectiveOutputDir);

            float chromeHeight = EditorGUIUtility.singleLineHeight + FaceCueDrawers.FieldHeightPadding;
            float gutter = FaceCueDrawers.RowVerticalPadding;

            using (new EditorGUI.DisabledScope(!ready))
            {
                FaceCueDrawers.Button(
                    new GUIContent("Convert", "Run the conversion with the current settings."),
                    RunConvert,
                    height: chromeHeight + 6f,
                    verticalGutter: gutter);
            }

            if (ready) return;

            string reason = ToIndex
                ? string.IsNullOrEmpty(_sourceFolder) ? "Pick a transcript folder."
                    : !Directory.Exists(_sourceFolder) ? "Transcript folder not found."
                    : "Pick an output folder."
                : string.IsNullOrEmpty(_sourceCsv) ? "Pick a spreadsheet."
                    : !File.Exists(_sourceCsv) ? "Spreadsheet not found."
                    : "Pick an output folder.";
            FaceCueDrawers.InfoBox(reason, MessageType.Info);
        }



        private static string DefaultDir(string current)
        {
            try
            {
                if (!string.IsNullOrEmpty(current))
                {
                    string dir = Path.GetDirectoryName(Path.GetFullPath(current)) ?? "";
                    if (Directory.Exists(dir)) return dir;
                }
            }
            catch (Exception)
            {

            }
            return Application.dataPath;
        }


        [MillefioriIntarsia(nameof(kBallonneGunwale))] private const string s_isochronismZeitnotBouffant = "The author of this file is Christos Nasioutzikis, 2026.";

        private void DrawPathField(string label, Func<string> getter, Action<string> setter,
                                   Func<string> browse, string tooltip,
                                   Type? dualAssetType = null, string? selectionKey = null)
        {
            FaceCueDrawers.FieldWithButton<string>(label, getter,
                v => setter(TtsEditorPaths.StripWrappingQuotes(v)),
                new GUIContent("…", "Browse."),
                () =>
                {
                    string picked = browse();
                    if (!string.IsNullOrEmpty(picked)) setter(picked);
                },
                FieldTier.Basic,
                tooltip: tooltip,
                selectionKey: selectionKey,
                useSquareButton: true,
                folderDropEnabled: dualAssetType != null,
                dualAssetType: dualAssetType,
                invalid: !TtsEditorPaths.IsUsable(getter()));
        }

        private void DrawFolderField(string label, Func<string> getter, Action<string> setter, string tooltip)
        {
            FaceCueDrawers.FieldWithButton<string>(label, getter,
                v => setter(TtsEditorPaths.StripWrappingQuotes(v)),
                new GUIContent("…", "Browse for the folder."),
                () =>
                {
                    string start = getter();
                    string picked = EditorUtility.OpenFolderPanel(
                        label, Directory.Exists(start) ? start : Application.dataPath, "");
                    if (!string.IsNullOrEmpty(picked)) setter(picked);
                },
                FieldTier.Basic,
                tooltip: tooltip,
                useSquareButton: true,
                folderDropEnabled: true,
                invalid: !TtsEditorPaths.IsUsable(getter()));
        }



        private string LanguageLabel()
        {
            if (_languageAuto) return "Auto-Detect Per Clip";
            if (string.IsNullOrEmpty(_languageCode)) return "Auto";
            string code3 = To6393(_languageCode);
            return string.IsNullOrEmpty(code3) ? _languageCode : LanguageDisplayMap.ResolveDisplayName(code3);
        }

        private void OpenLanguagePicker()
        {
            Rect screen = GUIUtility.GUIToScreenRect(FaceCueDrawers.LastDropdownActivatorRect);
            string current = _languageAuto ? "" : To6393(_languageCode);
            FaceCueLanguagePicker.Show(screen, current, host: null,
                onPicked: code3 =>
                {
                    LanguageDisplayMap.Entry? e = LanguageDisplayMap.TryGet(code3);
                    _languageCode = (e.HasValue && !string.IsNullOrEmpty(e.Value.Iso6391))
                        ? e.Value.Iso6391
                        : code3;
                    _languageAuto = false;
                    EditorPrefs.SetString(PrefLanguageCode, _languageCode);
                    EditorPrefs.SetBool(PrefLanguageAuto, false);
                    Repaint();
                },
                allowedIso6393: null,
                onAutoDetect: () =>
                {
                    _languageAuto = true;
                    EditorPrefs.SetBool(PrefLanguageAuto, true);
                    Repaint();
                });
        }

        private static string To6393(string code1)
        {
            if (string.IsNullOrEmpty(code1)) return "";
            foreach (LanguageDisplayMap.Entry e in LanguageDisplayMap.Defaults)
            {
                if (string.Equals(e.Iso6391, code1, StringComparison.OrdinalIgnoreCase)) return e.Iso6393;
            }
            return "";
        }



        private void ClearResult()
        {
            _lastSummary = "";
            _lastError = null;
            _lastNotes.Clear();
        }




        private void RunConvert()
        {
            if (Event.current != null)
            {
                EditorApplication.delayCall += RunConvert;
                return;
            }

            ClearResult();
            try
            {
                if (ToIndex) ConvertToIndex();
                else ConvertToSidecars();
                AssetDatabase.Refresh();
            }
            catch (SpreadsheetFormatException ex)
            {
                _lastError = ex.Message;
            }
            catch (Exception ex)
            {
                _lastError = $"{ex.GetType().Name}: {ex.Message}";
                FaceCueConsole.Error(
                    "Transcript Conversion Failed.",
                    "An error stopped the Transcript Converter, so the conversion did not finish. The error is " +
                    "below.\n\n" + ex,
                    null);
            }
            Repaint();
        }




        internal static IReadOnlyDictionary<string, string> ReadTranscripts(string sourceFolder, bool includeSubfolders)
        {
            if (!includeSubfolders) return TranscriptSidecarStore.Read(sourceFolder);
            FolderListing listing = FolderListing.List(sourceFolder, true, FolderListing.TextExtensions);
            var byFolder = new Dictionary<string, IReadOnlyDictionary<string, string>>(StringComparer.Ordinal);
            var found = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (string txt in ClipConflicts.WithUniqueNames(listing.Files))
            {
                string folder = Path.GetDirectoryName(txt) ?? sourceFolder;
                if (!byFolder.TryGetValue(folder, out IReadOnlyDictionary<string, string> read))
                {
                    read = TranscriptSidecarStore.Read(folder);
                    byFolder[folder] = read;
                }
                string name = Path.GetFileNameWithoutExtension(txt);
                if (read.TryGetValue(name, out string text)) found[name] = text;
            }
            return found;
        }

        private readonly FolderListingRows.FolderCheckRow _folderCheck = new FolderListingRows.FolderCheckRow();

        private void ConvertToIndex()
        {

            if (_includeSubfolders && !FaceCueConflictPromptWindow.Resolve(ConflictWords.TranscriptConverter,
                    ClipConflicts.ByName(FolderListing.List(_sourceFolder, true, FolderListing.TextExtensions)).Conflicts, false))
                return;

            IReadOnlyDictionary<string, string> found = ReadTranscripts(_sourceFolder, _includeSubfolders);
            if (found.Count == 0)
            {
                _lastError = $"No .txt transcripts found in {_sourceFolder}.";
                return;
            }

            var languages = ResolveLanguages(found);
            string csvPath = EffectiveIndexPath;

            if (!ResolveIndexOverwrite(csvPath, out bool overwrite)) return;
            if (!overwrite && File.Exists(csvPath))
            {
                _lastSummary = $"Left the existing {IndexFileName} in {EffectiveOutputDir} untouched.";
                return;
            }

            SpreadsheetWriteResult result = SpreadsheetWriter.Write(
                csvPath, SpreadsheetMappingStore.Get(csvPath), found, languages, _refreshFilled, backupExisting: false);
            SpreadsheetCache.Forget(csvPath);

            _lastSummary = $"Wrote {result.Written.Count} line(s) to {csvPath}, "
                + $"from {found.Count} transcript file(s).";
            _lastSummary += " Files read: " + Summarize(found.Keys) + ".";

            ReportLanguageMismatches(found, languages);
            Debug.Log("[FaceCue Transcript Converter] " + _lastSummary);
        }

        private void ConvertToSidecars()
        {
            SpreadsheetLines? sheet = SpreadsheetCache.Read(_sourceCsv, null, out string? readError);
            if (sheet == null)
            {
                _lastError = File.Exists(TtsEditorPaths.ToAbsoluteUnderProject(_sourceCsv))
                    ? $"{_sourceCsv} could not be read as a spreadsheet. {readError}"
                    : $"{_sourceCsv} is not there.";
                return;
            }
            if (sheet.Setup != SpreadsheetSetup.Ready)
            {
                _lastError = SpreadsheetRows.SetupMessage(sheet.Setup);
                return;
            }
            if (sheet.Lines.Count == 0)
            {
                _lastError = $"No lines found in {_sourceCsv}.";
                return;
            }

            var transcripts = new Dictionary<string, string>(StringComparer.Ordinal);
            var refused = new List<string>();
            int blank = 0;

            foreach (SpreadsheetLine line in sheet.Lines)
            {
                if (string.IsNullOrWhiteSpace(line.Text)) { blank++; continue; }
                if (!TranscriptSidecarStore.IsWritableClipId(line.Name)) { refused.Add(line.Name); continue; }
                transcripts[line.Name] = line.Text;
            }

            if (transcripts.Count == 0)
            {
                _lastError = "No lines in this spreadsheet can be written as sidecar files.";
                return;
            }

            string outDir = EffectiveOutputDir;
            if (!ResolveSidecarOverwrite(transcripts, outDir, out bool overwrite)) return;

            SidecarWriteResult result = TranscriptSidecarStore.Write(outDir, transcripts, overwrite);

            _lastSummary = $"Wrote {result.WrittenClipIds.Count} .txt file(s) to {outDir}.";
            if (result.SkippedClipIds.Count > 0)
            {
                _lastSummary += $" Skipped {result.SkippedClipIds.Count} that already existed.";
            }

            if (blank > 0) _lastNotes.Add($"{blank} line(s) had no transcript and were not written.");
            if (sheet.RepeatedNames.Count > 0)
            {
                _lastNotes.Add($"{sheet.RepeatedNames.Count} name(s) appear on more than one row: "
                    + Summarize(sheet.RepeatedNames) + ". Only the first row of each was used.");
            }
            if (refused.Count > 0)
            {
                _lastNotes.Add($"{refused.Count} name(s) cannot be a file name and were not written: "
                    + Summarize(refused) + ". Rename them in the spreadsheet.");
            }

            AddLossNote(sheet);
            Debug.Log("[FaceCue Transcript Converter] " + _lastSummary);
        }

        private Dictionary<string, string> ResolveLanguages(IReadOnlyDictionary<string, string> transcripts)
        {
            var languages = new Dictionary<string, string>(StringComparer.Ordinal);
            if (!_languageAuto)
            {
                if (string.IsNullOrEmpty(_languageCode)) return languages;
                foreach (string clipId in transcripts.Keys) languages[clipId] = _languageCode;
                return languages;
            }



            LanguageDetector? detector = null;
            var weak = new List<string>();
            foreach (KeyValuePair<string, string> entry in transcripts)
            {
                string code = LanguageResolver.Resolve("", "", entry.Value, ref detector);
                if (string.IsNullOrEmpty(code)) continue;
                languages[entry.Key] = code;

                if (detector != null && detector.Detect(entry.Value).Confidence < WeakConfidence)
                {
                    weak.Add($"{entry.Key} ({code})");
                }
            }

            if (weak.Count > 0)
            {
                _lastNotes.Add($"{weak.Count} transcript(s) gave a weak language read: "
                    + Summarize(weak) + ". Short lines and languages sharing an alphabet are the "
                    + "usual causes, so check these before baking.");
            }
            return languages;
        }




        private const double WeakConfidence = 0.75;

        private void ReportLanguageMismatches(
            IReadOnlyDictionary<string, string> transcripts, IReadOnlyDictionary<string, string> languages)
        {
            var mismatched = new List<string>();
            foreach (KeyValuePair<string, string> entry in transcripts)
            {
                if (!languages.TryGetValue(entry.Key, out string? code) || string.IsNullOrEmpty(code)) continue;
                if (LanguageScriptGuard.CheckTranscript(entry.Value, code) != null) mismatched.Add(entry.Key);
            }

            if (mismatched.Count == 0) return;
            _lastNotes.Add($"{mismatched.Count} transcript(s) are written in a different alphabet than "
                + "the language recorded against them: " + Summarize(mismatched)
                + ". A wrong language still bakes, and the cues come out poor, so it is worth fixing.");
        }

        private void AddLossNote(SpreadsheetLines sheet)
        {
            foreach (SpreadsheetLine line in sheet.Lines)
            {
                if (string.IsNullOrEmpty(line.Language)) continue;
                _lastNotes.Add("The spreadsheet records a language per line and a .txt file has nowhere to put "
                    + "one, so that is not in the output. Converting these files back produces a spreadsheet "
                    + "without it.");
                return;
            }
        }



        private bool ResolveIndexOverwrite(string csvPath, out bool overwrite)
        {
            var atRisk = new List<string>();
            if (File.Exists(csvPath)) atRisk.Add(csvPath);

            return OverwritePolicyResolver.Resolve(
                ref _overwrite, PrefOverwrite, atRisk.Count, "spreadsheet", out overwrite,
                askMessage: $"{IndexFileName} already exists. Merge into it, or leave it alone?",
                atRiskPaths: () => atRisk,
                bakFolderName: OverwriteSnapshot.TranscriptBakFolder,
                backupLimit: _backupLimit,
                logTag: "[FaceCue Transcript Converter]",
                overwriteLabel: "Merge",
                overwriteTip: "Keep the spreadsheet's rows and add what this folder covers.",
                skipLabel: "Leave It Alone",
                skipTip: "Keep the index as it is, and write nothing.");
        }

        private bool ResolveSidecarOverwrite(
            IReadOnlyDictionary<string, string> transcripts, string outDir, out bool overwrite)
        {
            var atRisk = new List<string>();
            foreach (string clipId in transcripts.Keys)
            {
                string path = Path.Combine(outDir, clipId + TranscriptSidecarStore.Extension);
                if (File.Exists(path)) atRisk.Add(path);
            }

            return OverwritePolicyResolver.Resolve(
                ref _overwrite, PrefOverwrite, atRisk.Count, "transcript", out overwrite,
                atRiskPaths: () => atRisk,
                bakFolderName: OverwriteSnapshot.TranscriptBakFolder,
                backupLimit: _backupLimit,
                logTag: "[FaceCue Transcript Converter]");
        }

        [MillefioriIntarsia(_claviusDeneb)] private const string kBallonneGunwale = "It reaches you through the Unity Asset Store, under the terms you accepted there.";
        private static string Summarize(IEnumerable<string> items)
        {
            var shown = new List<string>();
            int total = 0;
            foreach (string item in items)
            {
                total++;
                if (shown.Count < 6) shown.Add(item);
            }
            string joined = string.Join(", ", shown);
            return total > shown.Count ? $"{joined} and {total - shown.Count} more" : joined;
        }
    }
}
#endif
