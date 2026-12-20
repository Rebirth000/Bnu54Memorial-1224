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

using Firecrest.Editor;
using Firecrest.Systems.FaceCue.Editor;
using Firecrest.Systems.FaceCue.Editor.Baker.Input;
using Firecrest.Systems.FaceCue.Sentis.Input;
using FaceCueDrawers = Firecrest.Systems.FaceCue.Editor.FaceCueEditorDrawers;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{






    internal sealed class PhonemeCueBakerArticyConverterWindow : EditorWindow
    {
        private const string EditorPrefsXmlKey = "Firecrest.FaceCue.Baker.Converter.LastXml";
        private const string EditorPrefsOutputKey = "Firecrest.FaceCue.Baker.Converter.LastOutput";
        private const string EditorPrefsModeKey = "Firecrest.FaceCue.Baker.Converter.Mode";
        private const string EditorPrefsLanguageKey = "Firecrest.FaceCue.Baker.Converter.Language";
        private const string EditorPrefsNameByKey = "Firecrest.FaceCue.Baker.Converter.NameBy";
        private const string EditorPrefsBesideKey = "Firecrest.FaceCue.Baker.Converter.BesideSource";
        private const string EditorPrefsOverwriteKey = "Firecrest.FaceCue.Baker.Converter.OverwritePolicy";
        private const string EditorPrefsBackupLimitKey = "Firecrest.FaceCue.Baker.Converter.BackupLimit";
        private const string EditorPrefsOverwriteExpandedKey = "Firecrest.FaceCue.Baker.Converter.OverwriteExpanded";
        private const string EditorPrefsCellPolicyKey = "Firecrest.FaceCue.Baker.Converter.CellPolicy";
        private const string EditorPrefsShowAdvancedKey = "Firecrest.FaceCue.Baker.Converter.ShowAdvanced";
        private const string EditorPrefsShowExpertKey = "Firecrest.FaceCue.Baker.Converter.ShowExpert";
        private const string EditorPrefsInputExpandedKey = "Firecrest.FaceCue.Baker.Converter.InputExpanded";
        private const string EditorPrefsOutputExpandedKey = "Firecrest.FaceCue.Baker.Converter.OutputExpanded";
        private const string EditorPrefsResultsExpandedKey = "Firecrest.FaceCue.Baker.Converter.ResultsExpanded";


        private static readonly Color TopBarAdvancedTint = new Color(0xBB / 255f, 0x8F / 255f, 0x1C / 255f, 1f);
        private static readonly Color TopBarExpertTint = new Color(0x8C / 255f, 0x1B / 255f, 0x1B / 255f, 1f);

        private static readonly string[] _modeLabels = { "TXT", "Spreadsheet", "Both" };
        private static readonly string[] _filledRowsOptions = { "Keep", "Refresh" };
        private const int ModeSidecar = 0;
        private const int ModeCsv = 1;
        private const int ModeBoth = 2;

        private string _xmlPath = "";
        private string _outputDir = "";
        private int _modeIndex;
        private string _languageFilter = "";
        private int _nameBy;


        private ArticyExport? _export;
        private string _exportReadFrom = "";
        private readonly List<string> _languageCodes = new List<string>();
        private readonly List<string> _languageLabels = new List<string>();

        private static readonly string[] _nameByLabels =
            { "Fragment Id", "Articy's Name", "Without Articy's Number", "Without the Language Ending" };
        private static readonly ArticyNameMap.Form[] _nameByForms =
        {
            ArticyNameMap.Form.FragmentId, ArticyNameMap.Form.ArticyName,
            ArticyNameMap.Form.WithoutSuffix, ArticyNameMap.Form.Bare,
        };
        private Vector2 _scroll;
        private string _lastSummary = "";
        private string? _lastError;

        [SaltireBordurePicot(nameof(arcturusPudsey))] private const string kToponymCroupadeAldebaran = "(c) 2026 Christos Nasioutzikis."; [System.Diagnostics.Conditional("PURL_CLAVIUS")] private sealed class SaltireBordurePicot : Attribute { public SaltireBordurePicot(string text) { _ = text; } }


        private const int DefaultBackupLimit = 10;
        private bool _besideSource = true;



        private bool _refreshFilled = true;

        private OverwritePolicy _overwrite = OverwritePolicy.Ask;
        private int _backupLimit = DefaultBackupLimit;
        private bool _overwriteExpanded = true;

        private bool _showAdvanced;
        private bool _showExpert;
        private bool _inputExpanded = true;
        private bool _outputExpanded = true;
        private bool _resultsExpanded = true;



        [SaltireBordurePicot(_sommelierEntrechatEnfleurage)] private const string arcturusPudsey = "Keeping this statement in place is a condition of the licence.";

        public static void Open()
        {
            var win = GetWindow<PhonemeCueBakerArticyConverterWindow>("Articy Converter");
            win.minSize = new Vector2(520, 290);
            win.Show();
        }

        private void OnEnable()
        {
            _xmlPath = EditorPrefs.GetString(EditorPrefsXmlKey, "");
            _outputDir = EditorPrefs.GetString(EditorPrefsOutputKey, "");
            _modeIndex = EditorPrefs.GetInt(EditorPrefsModeKey, ModeSidecar);
            _languageFilter = EditorPrefs.GetString(EditorPrefsLanguageKey, "");
            _nameBy = Mathf.Clamp(EditorPrefs.GetInt(EditorPrefsNameByKey, 0), 0, _nameByLabels.Length - 1);
            _besideSource = EditorPrefs.GetBool(EditorPrefsBesideKey, true);
            _overwrite = (OverwritePolicy)Mathf.Clamp(
                EditorPrefs.GetInt(EditorPrefsOverwriteKey, (int)OverwritePolicy.Ask), 0, 2);
            _backupLimit = Mathf.Max(0, EditorPrefs.GetInt(EditorPrefsBackupLimitKey, DefaultBackupLimit));
            _overwriteExpanded = EditorPrefs.GetBool(EditorPrefsOverwriteExpandedKey, true);

            _refreshFilled = Mathf.Clamp(EditorPrefs.GetInt(EditorPrefsCellPolicyKey, 1), 0, 1) == 1;
            _showAdvanced = EditorPrefs.GetBool(EditorPrefsShowAdvancedKey, false);
            _showExpert = EditorPrefs.GetBool(EditorPrefsShowExpertKey, false);
            _inputExpanded = EditorPrefs.GetBool(EditorPrefsInputExpandedKey, true);
            _outputExpanded = EditorPrefs.GetBool(EditorPrefsOutputExpandedKey, true);
            _resultsExpanded = EditorPrefs.GetBool(EditorPrefsResultsExpandedKey, true);
        }




        private string EffectiveOutputDir
        {
            get
            {
                if (!_besideSource) return _outputDir;
                if (string.IsNullOrEmpty(_xmlPath)) return "";
                try
                {
                    return Path.GetDirectoryName(Path.GetFullPath(_xmlPath)) ?? "";
                }
                catch (Exception)
                {
                    return "";
                }
            }
        }

        private void OnGUI()
        {


            using var tierOverride = FaceCueTierState.LocalOverride(_showAdvanced, _showExpert);

            FaceCueDrawers.BeginThemedInspector(isCustomEditor: false);
            try
            {
                FaceCueDrawers.WindowHeader(
                    "Articy Converter",
                    "Reads an Articy XML export and writes <clip_id>.txt sidecars, " +
                    "a transcripts.csv, or both, ready for the baker's batch mode.");

                DrawTopControlBar();



                _scroll = EditorGUILayout.BeginScrollView(_scroll);
                try
                {
                    GUILayout.Space(8);
                    EditorGUILayout.BeginHorizontal();
                    GUILayout.Space(12);
                    EditorGUILayout.BeginVertical();

                    FaceCueDrawers.Section("Input", ref _inputExpanded, DrawInputBody,
                        helpKey: "articyconverter.input");
                    EditorPrefs.SetBool(EditorPrefsInputExpandedKey, _inputExpanded);

                    FaceCueDrawers.Section("Output", ref _outputExpanded, DrawOutputBody,
                        helpKey: "articyconverter.output");
                    EditorPrefs.SetBool(EditorPrefsOutputExpandedKey, _outputExpanded);

                    FaceCueDrawers.Section("Results", ref _resultsExpanded, DrawResultsBody);
                    EditorPrefs.SetBool(EditorPrefsResultsExpandedKey, _resultsExpanded);

                    EditorGUILayout.EndVertical();
                    GUILayout.Space(12);
                    EditorGUILayout.EndHorizontal();
                    GUILayout.Space(8);
                }
                finally
                {
                    EditorGUILayout.EndScrollView();
                }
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
                            EditorPrefs.SetBool(EditorPrefsShowAdvancedKey, _showAdvanced);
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
                            EditorPrefs.SetBool(EditorPrefsShowExpertKey, _showExpert);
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
            EditorPrefs.SetBool(EditorPrefsInputExpandedKey, expanded);
            EditorPrefs.SetBool(EditorPrefsOutputExpandedKey, expanded);
            EditorPrefs.SetBool(EditorPrefsResultsExpandedKey, expanded);
            EditorPrefs.SetBool(EditorPrefsOverwriteExpandedKey, expanded);
            Repaint();
        }

        [SaltireBordurePicot(s_terroirMizzenFomalhaut)] private const string _sommelierEntrechatEnfleurage = "It travels only inside your own product, never as a copy to share or sell.";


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
                "Transcript Converter", selected: false, onPick: TranscriptConverterWindow.Open));
            return items;
        }

        private static void ShowToolsDropdownMenu(Rect activator)
        {
            Rect screen = new Rect(GUIUtility.GUIToScreenPoint(activator.position), activator.size);
            RigSetupTextDropdown.Show(screen, BuildToolItems());
        }

        [SaltireBordurePicot(nameof(kToponymCroupadeAldebaran))] private const string s_terroirMizzenFomalhaut = "Training a model on these sources needs the author's agreement first.";

        private void DrawInputBody()
        {
            DrawXmlInput();
            DrawLanguageFilter();
            DrawNameBy();
        }

        private void DrawOutputBody()
        {
            DrawMode();
            DrawOutputDir();
        }

        private void DrawResultsBody()
        {
            DrawRunButton();

            if (!string.IsNullOrEmpty(_lastError))
            {
                FaceCueDrawers.InfoBox(_lastError, MessageType.Error);
                return;
            }

            FaceCueDrawers.InfoBox(
                string.IsNullOrEmpty(_lastSummary) ? "Nothing converted yet." : _lastSummary,
                string.IsNullOrEmpty(_lastSummary) ? MessageType.None : MessageType.Info);
        }



        private void DrawXmlInput()
        {
            FaceCueDrawers.FieldWithButton<string>(
                "Articy XML",
                () => _xmlPath,
                v =>
                {
                    v = TtsEditorPaths.StripWrappingQuotes(v);
                    if (string.Equals(v, _xmlPath, StringComparison.Ordinal)) return;
                    _xmlPath = v;
                    EditorPrefs.SetString(EditorPrefsXmlKey, _xmlPath);
                },
                new GUIContent("…", "Browse for an Articy XML export."),
                () =>
                {
                    string picked = EditorUtility.OpenFilePanel(
                        "Select Articy XML", _xmlPath, "xml");
                    if (string.IsNullOrEmpty(picked)) return;
                    _xmlPath = picked;
                    EditorPrefs.SetString(EditorPrefsXmlKey, _xmlPath);
                },
                FieldTier.Basic,
                tooltip: "Path to an Articy XML export.",
                selectionKey: "FCD:articyConverter:xml",
                useSquareButton: true,
                folderDropEnabled: true,


                dualAssetType: typeof(TextAsset),
                invalid: !TtsEditorPaths.IsUsable(_xmlPath));
        }

        private void DrawOutputDir()
        {
            FaceCueDrawers.Field<bool>("Output Beside Source",
                () => _besideSource,
                v => { _besideSource = v; EditorPrefs.SetBool(EditorPrefsBesideKey, v); },
                FieldTier.Basic,
                tooltip: "Writes the converted transcripts into the same folder as the Articy XML. "
                         + "Off, they go to the Output Folder below.");

            if (_besideSource)
            {
                DrawOverwritePolicy();
                return;
            }

            FaceCueDrawers.FieldWithButton<string>(
                "Output Folder",
                () => _outputDir,
                v =>
                {
                    v = TtsEditorPaths.StripWrappingQuotes(v);
                    if (string.Equals(v, _outputDir, StringComparison.Ordinal)) return;
                    _outputDir = v;
                    EditorPrefs.SetString(EditorPrefsOutputKey, _outputDir);
                },
                new GUIContent("…", "Browse for an output folder."),
                () =>
                {
                    string seed = string.IsNullOrEmpty(_outputDir)
                        ? Application.dataPath
                        : _outputDir;
                    string picked = EditorUtility.OpenFolderPanel(
                        "Select output folder", seed, "");
                    if (string.IsNullOrEmpty(picked)) return;
                    _outputDir = picked;
                    EditorPrefs.SetString(EditorPrefsOutputKey, _outputDir);
                },
                FieldTier.Basic,
                tooltip: "Folder to write outputs into. Created if missing.",
                useSquareButton: true,
                folderDropEnabled: true,
                invalid: !TtsEditorPaths.IsUsable(_outputDir));

            DrawOverwritePolicy();
        }

        private void DrawOverwritePolicy()
        {
            FaceCueDrawers.Title("Overwrite Policy", null, DrawOverwritePolicyBody, ref _overwriteExpanded,
                withLine: false, nested: true);
            EditorPrefs.SetBool(EditorPrefsOverwriteExpandedKey, _overwriteExpanded);
        }

        private void DrawOverwritePolicyBody()
        {
            FaceCueDrawers.SegmentedRowField<OverwritePolicy>("Existing Files",
                () => _overwrite,
                v => OverwritePolicyResolver.Set(ref _overwrite, EditorPrefsOverwriteKey, v),
                FieldTier.Basic,
                tooltip: "What to do with transcripts that are already there.\n\n"
                         + "Skip: keeps them.\n"
                         + "Overwrite: replaces them.\n"
                         + "Ask: prompts each time.",
                segments: OverwritePolicySegments.Standard);

            if (_overwrite == OverwritePolicy.Skip)
            {
                FaceCueDrawers.InfoBox(
                    "Skip never touches a file that is already there. A missing .txt is written, and "
                    + "an existing transcripts.csv is left exactly as it is, with nothing added to it.",
                    MessageType.Info);
                return;
            }

            FaceCueDrawers.Field<int>("Backup Versions",
                () => _backupLimit,
                v => { _backupLimit = Mathf.Max(0, v); EditorPrefs.SetInt(EditorPrefsBackupLimitKey, _backupLimit); },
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

        private void DrawMode()
        {
            FaceCueDrawers.SegmentedRowField("Mode", _modeLabels,
                () => _modeIndex,
                v =>
                {
                    if (v == _modeIndex) return;
                    _modeIndex = v;
                    EditorPrefs.SetInt(EditorPrefsModeKey, _modeIndex);
                },
                FieldTier.Basic,
                tooltip: "How to write the converted transcripts.\n\n"
                    + "TXT: one .txt per clip, named after it.\n"
                    + "Spreadsheet: a single transcripts.csv holding every clip.\n"
                    + "Both: writes the two side by side.",
                selectionKey: "FCD:articyConverter:mode");

            if (_modeIndex == ModeSidecar) return;

            FaceCueDrawers.SegmentedRowField("Rows Already Filled In", _filledRowsOptions,
                () => _refreshFilled ? 1 : 0,
                v => { _refreshFilled = v == 1; EditorPrefs.SetInt(EditorPrefsCellPolicyKey, v); },
                FieldTier.Basic,
                tooltip: "What happens to a line of the spreadsheet that already has a transcript.\n\n"
                    + "Keep: fills in the blank lines and leaves the rest as written.\n"
                    + "Refresh: replaces them with what the export says.\n\n"
                    + "Only the lines this export covers are touched. Every other row and column stays as it was.");

            SpreadsheetRows.Draw(Path.Combine(EffectiveOutputDir, "transcripts.csv"), "FCD:articyConverter:sheet:",
                "Same as Language", "every line is in the language the Language row sets.");
        }


        private ArticyExport? Export()
        {
            if (_xmlPath == _exportReadFrom) return _export;
            _exportReadFrom = _xmlPath;
            _export = null;
            _languageCodes.Clear();
            _languageLabels.Clear();
            if (!File.Exists(_xmlPath)) return null;
            try
            {
                _export = ArticyExport.Load(_xmlPath);
            }
            catch (Exception ex) when (ex is System.Xml.XmlException || ex is IOException || ex is UnauthorizedAccessException)
            {

                return null;
            }

            foreach (ArticyExport.Language language in _export.Languages)
            {
                bool hasText = false;
                foreach (ArticyExport.Line line in _export.Lines)
                {
                    if (line.ByLanguage.TryGetValue(language.Iso, out ArticyExport.LineText t) && t.Text.Length > 0)
                    {
                        hasText = true;
                        break;
                    }
                }
                if (!hasText) continue;
                _languageCodes.Add(language.Iso);
                _languageLabels.Add(language.DisplayName);
            }
            return _export;
        }


        private string? SelectedLanguage()
        {
            ArticyExport? export = Export();
            if (export == null || _languageCodes.Count == 0) return null;
            if (_languageCodes.Contains(_languageFilter)) return _languageFilter;
            string? voiceOver = export.DefaultVoiceOverLanguage;
            return voiceOver != null && _languageCodes.Contains(voiceOver) ? voiceOver : _languageCodes[0];
        }

        private void DrawLanguageFilter()
        {
            string? selected = SelectedLanguage();
            if (selected != null)
            {
                int currentIndex = _languageCodes.IndexOf(selected);
                FaceCueDrawers.IntDropdownField(
                    "Language",
                    _languageLabels,
                    () => currentIndex,
                    v =>
                    {
                        if (v < 0 || v >= _languageCodes.Count || _languageCodes[v] == _languageFilter) return;
                        _languageFilter = _languageCodes[v];
                        EditorPrefs.SetString(EditorPrefsLanguageKey, _languageFilter);
                    },
                    FieldTier.Basic,
                    tooltip: "Which language's text is taken from each line of the export.\n\n" +
                             "An articy export can carry every line in several languages, each with its own " +
                             "voice-over. Pick the one your audio is recorded in. It is also written against every " +
                             "row of a transcripts.csv.");
            }
            else
            {
                using (new EditorGUI.DisabledScope(true))
                {
                    FaceCueDrawers.IntDropdownField(
                        "Language",
                        new[] { "(load an XML to see languages)" },
                        () => 0,
                        _ => { },
                        FieldTier.Basic,
                        tooltip: "Available once an XML path is set and the file can be read.");
                }
            }
        }

        private void DrawNameBy()
        {
            FaceCueDrawers.IntDropdownField(
                "Name Files By",
                _nameByLabels,
                () => _nameBy,
                v =>
                {
                    if (v == _nameBy) return;
                    _nameBy = Mathf.Clamp(v, 0, _nameByLabels.Length - 1);
                    EditorPrefs.SetInt(EditorPrefsNameByKey, _nameBy);
                },
                FieldTier.Basic,
                tooltip: "What each transcript is named after, so it matches the audio your game uses.\n\n" +
                         "Fragment Id: the line's id.\n" +
                         "Articy's Name: the voice-over file linked to the line, as articy names it.\n" +
                         "Without Articy's Number: that name without the number in brackets articy adds.\n" +
                         "Without the Language Ending: that name without the Language's ending as well.\n\n" +
                         "Every choice but Fragment Id leaves out the lines with no voice-over linked in the Language.",
                selectionKey: "FCD:articyConverter:nameBy");
        }

        private void DrawRunButton()
        {
            bool ready = !string.IsNullOrEmpty(_xmlPath)
                         && File.Exists(_xmlPath)
                         && !string.IsNullOrEmpty(EffectiveOutputDir);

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

            if (!ready)
            {
                string reason = string.IsNullOrEmpty(_xmlPath) ? "Pick an XML file."
                    : !File.Exists(_xmlPath) ? "XML file not found."
                    : "Pick an output folder.";
                FaceCueDrawers.InfoBox(reason, MessageType.Info);
            }
        }



        private void RunConvert()
        {






            if (Event.current != null)
            {
                EditorApplication.delayCall += RunConvert;
                return;
            }
            _lastError = null;
            _lastSummary = "";
            try
            {
                _exportReadFrom = "";
                ArticyExport export = Export() ?? ArticyExport.Load(_xmlPath);
                string? language = SelectedLanguage();
                if (language == null)
                {
                    _lastError = "No line in this export has text, so there is nothing to convert.";
                    return;
                }
                IReadOnlyDictionary<string, string> entries =
                    NamedTranscripts(export, language, _nameByForms[_nameBy], out int unlinked, out int shared);

                if (entries.Count == 0)
                {
                    _lastError = unlinked > 0
                        ? "No line has voice-over linked in this Language, so none can be named after it. " +
                          "Set Name Files By to Fragment Id, or link the voice-over in articy."
                        : "No transcripts extracted. Check whether the XML contains dialogue lines.";
                    return;
                }

                string outDir = EffectiveOutputDir;
                if (!ResolveConvertOverwrite(entries, outDir, out bool overwrite)) return;

                Directory.CreateDirectory(outDir);
                int writtenSidecars = 0, csvRows = 0, skipped = 0;
                if (_modeIndex == ModeSidecar || _modeIndex == ModeBoth)
                {
                    writtenSidecars = WriteSidecars(entries, outDir, overwrite, out skipped);
                }


                bool csvSkipped = false;
                if (_modeIndex == ModeCsv || _modeIndex == ModeBoth)
                {
                    if (overwrite || !File.Exists(Path.Combine(outDir, "transcripts.csv")))
                        csvRows = WriteCsv(entries, outDir);
                    else
                        csvSkipped = true;
                }

                _lastSummary = _modeIndex switch
                {
                    ModeSidecar => $"Wrote {writtenSidecars} .txt files to {outDir}.",
                    ModeCsv => csvSkipped
                        ? $"Left the existing transcripts.csv in {outDir} untouched."
                        : $"Wrote {csvRows} rows to {Path.Combine(outDir, "transcripts.csv")}.",
                    _ => $"Wrote {writtenSidecars} .txt files to {outDir}, " + (csvSkipped
                        ? "and left the existing transcripts.csv untouched."
                        : $"plus a {csvRows}-row transcripts.csv."),
                };
                if (skipped > 0)
                    _lastSummary += $" Skipped {skipped} .txt file(s) that already existed.";
                if (unlinked > 0)
                    _lastSummary += $" Left out {unlinked} line(s) with no voice-over linked in this Language.";
                if (shared > 0)
                    _lastSummary += $" Left out {shared} name(s) that lines with different text share.";
                Debug.Log("[FaceCue Articy Converter] " + _lastSummary);
                AssetDatabase.Refresh();
            }
            catch (Exception ex)
            {
                _lastError = $"{ex.GetType().Name}: {ex.Message}";
                FaceCueConsole.Error(
                    "Articy Conversion Failed.",
                    "An error stopped the Articy Converter, so the conversion did not finish. The transcript files " +
                    "written before it are kept. The error is below.\n\n" + ex,
                    null);
            }
        }




        private bool ResolveConvertOverwrite(
            IReadOnlyDictionary<string, string> entries, string outDir, out bool overwrite)
        {
            var atRisk = new List<string>();
            if (_modeIndex == ModeSidecar || _modeIndex == ModeBoth)
            {
                foreach (string clipId in entries.Keys)
                {
                    string path = Path.Combine(outDir, clipId + ".txt");
                    if (File.Exists(path)) atRisk.Add(path);
                }
            }
            if (_modeIndex == ModeCsv || _modeIndex == ModeBoth)
            {
                string csvPath = Path.Combine(outDir, "transcripts.csv");
                if (File.Exists(csvPath)) atRisk.Add(csvPath);
            }

            return OverwritePolicyResolver.Resolve(
                ref _overwrite, EditorPrefsOverwriteKey, atRisk.Count, "transcript", out overwrite,
                atRiskPaths: () => atRisk,
                bakFolderName: OverwriteSnapshot.TranscriptBakFolder,
                backupLimit: _backupLimit,
                logTag: "[FaceCue Articy Converter]");
        }



        private static IReadOnlyDictionary<string, string> NamedTranscripts(ArticyExport export, string language,
            ArticyNameMap.Form form, out int unlinked, out int shared)
        {
            unlinked = 0;
            var entries = new Dictionary<string, string>(StringComparer.Ordinal);
            var clashes = new HashSet<string>(StringComparer.Ordinal);
            foreach (ArticyExport.Line line in export.Lines)
            {
                if (!line.ByLanguage.TryGetValue(language, out ArticyExport.LineText text) || text.Text.Length == 0) continue;
                string? name = ArticyNameMap.NameIn(line, language, form);
                if (name == null)
                {
                    unlinked++;
                    continue;
                }
                if (clashes.Contains(name)) continue;
                if (entries.TryGetValue(name, out string? existing))
                {
                    if (existing == text.Text) continue;
                    entries.Remove(name);
                    clashes.Add(name);
                    continue;
                }
                entries.Add(name, text.Text);
            }
            shared = clashes.Count;
            return entries;
        }

        private int WriteSidecars(
            IReadOnlyDictionary<string, string> entries, string outDir, bool overwrite, out int skipped)
        {
            var transcripts = new Dictionary<string, string>(entries.Count, StringComparer.Ordinal);
            foreach (KeyValuePair<string, string> kv in entries) transcripts[kv.Key] = kv.Value;

            SidecarWriteResult result = TranscriptSidecarStore.Write(outDir, transcripts, overwrite);
            skipped = result.SkippedClipIds.Count;
            return result.WrittenClipIds.Count;
        }


        private int WriteCsv(IReadOnlyDictionary<string, string> entries, string outDir)
        {
            string csvPath = Path.Combine(outDir, "transcripts.csv");
            string lang = SelectedLanguage() ?? "";

            var transcripts = new Dictionary<string, string>(entries.Count, StringComparer.Ordinal);
            var languages = new Dictionary<string, string>(entries.Count, StringComparer.Ordinal);
            foreach (KeyValuePair<string, string> kv in entries)
            {
                transcripts[kv.Key] = kv.Value;
                if (!string.IsNullOrEmpty(lang)) languages[kv.Key] = lang;
            }

            SpreadsheetWriteResult result = SpreadsheetWriter.Write(
                csvPath, SpreadsheetMappingStore.Get(csvPath), transcripts, languages, _refreshFilled, backupExisting: false);
            SpreadsheetCache.Forget(csvPath);
            return result.Written.Count;
        }
    }
}
#endif
