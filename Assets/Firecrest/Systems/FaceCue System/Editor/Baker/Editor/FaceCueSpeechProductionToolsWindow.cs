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
using Firecrest.Systems.FaceCue.Sentis.Audio;
using Firecrest.Systems.FaceCue.Sentis.Backends.OnnxRuntime;
using Firecrest.Systems.FaceCue.Sentis.Configuration;
using Firecrest.Systems.FaceCue.Sentis.Input;
using Firecrest.Systems.FaceCue.Sentis.Tts;

using FaceCueDrawers = Firecrest.Systems.FaceCue.Editor.FaceCueEditorDrawers;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{





    internal sealed partial class FaceCueSpeechProductionToolsWindow : EditorWindow
    {
        private const string PrefVoicesFolder = TtsVoiceCatalog.VoicesFolderPrefKey;
        private const string PrefSelectedVoice = SynthesizeInputs.PrefSelectedVoice;
        private const string PrefCustomVoicePath = SynthesizeInputs.PrefCustomVoicePath;
        private const string PrefSeed = SynthesizeInputs.PrefSeed;
        private const string PrefExaggeration = CreateVoiceInputs.PrefExaggeration;
        private const string PrefLanguageAuto = SynthesizeInputs.PrefLanguageAuto;
        private const string PrefLanguageCode = SynthesizeInputs.PrefLanguageCode;
        private const string PrefNewVoiceName = "FCD:ttsWindow:newVoiceName";
        private const string PrefReferencePath = "FCD:ttsWindow:referencePath";
        private const string PrefReferencePaths = "FCD:ttsWindow:referencePaths";
        private const string PrefXVectorPooling = CreateVoiceInputs.PrefXVectorPooling;
        private const string PrefClipJoin = CreateVoiceInputs.PrefClipJoin;
        private const string PrefAudioFolder = SynthesizeInputs.PrefAudioFolder;
        private const string PrefActiveTab = "FCD:ttsWindow:activeTab";
        private const string PrefShowSettings = "FCD:ttsWindow:showSettings";
        private const string PrefTextCleanupExpanded = "FCD:ttsWindow:textCleanupExpanded";
        private const string PrefCvExaggerationExpanded = "FCD:ttsWindow:cvExaggerationExpanded";
        private const string PrefSettingsPaneWidth = "FCD:ttsWindow:settingsPaneWidth";


        private const float SettingsPaneMinWidth = 0f;
        private const float SettingsPaneMaxWidth = 720f;
        private const float SettingsPaneDefaultWidth = 380f;
        private const float SettingsPaneSnapThreshold = 120f;
        private const float SplitterWidth = 6f;
        private const float SettingsPaneContentPad = 10f;

        private const string PrefInputMode = SynthesizeInputs.PrefInputMode;
        private const string PrefSingleSource = SynthesizeInputs.PrefSingleSource;
        private const string PrefSingleName = SynthesizeInputs.PrefSingleName;
        private const string PrefSingleTxt = SynthesizeInputs.PrefSingleTxt;
        private const string PrefSingleCsv = SynthesizeInputs.PrefSingleCsv;
        private const string PrefSingleClipId = SynthesizeInputs.PrefSingleClipId;
        private const string PrefBatchSource = SynthesizeInputs.PrefBatchSource;
        private const string PrefBatchTextFolder = SynthesizeInputs.PrefBatchTextFolder;
        private const string PrefBatchCsv = SynthesizeInputs.PrefBatchCsv;
        private const string PrefSynthOutputBeside = SynthesizeInputs.PrefOutputBeside;


        private const string PrefSynthOverwrite = SynthesizeInputs.PrefOverwrite;
        private const string PrefVcOverwrite = "FCD:ttsWindow:vcOverwrite";
        private const string PrefSynthOverwriteSingle = SynthesizeInputs.PrefOverwriteSingle;
        private const string PrefVcOverwriteSingle = "FCD:ttsWindow:vcOverwriteSingle";
        private const string PrefSynthOverwriteExpanded = "FCD:ttsWindow:synthOverwriteExpanded";
        private const string PrefVcOverwriteExpanded = "FCD:ttsWindow:vcOverwriteExpanded";
        private const string PrefCreateToVoices = CreateVoiceInputs.PrefCreateToVoices;
        private const string PrefCreateFolder = CreateVoiceInputs.PrefCreateFolder;
        private const string PrefInputExpanded = "FCD:ttsWindow:inputExpanded";
        private const string PrefVoiceExpanded = "FCD:ttsWindow:voiceExpanded";
        private const string PrefCoachesExpanded = "FCD:ttsWindow:coachesExpanded";
        private const string PrefOutputExpanded = "FCD:ttsWindow:outputExpanded";
        private const string PrefResultsExpanded = "FCD:ttsWindow:resultsExpanded";
        private const string PrefPipelineExpanded = "FCD:ttsWindow:pipelineExpanded";
        private const string PrefCvReferenceMode = CreateVoiceInputs.PrefReferenceMode;
        private const string PrefCvReferenceExpanded = "FCD:ttsWindow:cvReferenceExpanded";
        private const string PrefCvClipsExpanded = "FCD:ttsWindow:cvClipsExpanded";
        private const string PrefCvAdvancedExpanded = "FCD:ttsWindow:cvAdvancedExpanded";
        private const string PrefCvOutputExpanded = "FCD:ttsWindow:cvOutputExpanded";
        private const string PrefCvResultsExpanded = "FCD:ttsWindow:cvResultsExpanded";
        private const string PrefRvFolderExpanded = "FCD:ttsWindow:rvFolderExpanded";
        private const string PrefRvVoicesExpanded = "FCD:ttsWindow:rvVoicesExpanded";


        private const string PrefVcInputMode = ConvertInputs.PrefInputMode;
        private const string PrefVcSource = ConvertInputs.PrefSource;
        private const string PrefVcSourceFolder = ConvertInputs.PrefSourceFolder;
        private const string PrefVcOutputFolder = ConvertInputs.PrefOutputFolder;
        private const string PrefVcOutputName = ConvertInputs.PrefOutputName;
        private const string PrefVcOutputBeside = ConvertInputs.PrefOutputBeside;
        private const string PrefVcNameMode = ConvertInputs.PrefNameMode;
        private const string PrefVcSuffix = ConvertInputs.PrefSuffix;
        private const string PrefVcSourceExpanded = "FCD:ttsWindow:vcSourceExpanded";
        private const string PrefVcVoiceExpanded = "FCD:ttsWindow:vcVoiceExpanded";
        private const string PrefVcOutputExpanded = "FCD:ttsWindow:vcOutputExpanded";
        private const string PrefVcResultsExpanded = "FCD:ttsWindow:vcResultsExpanded";
        private const string PrefVcRestorationExpanded = "FCD:ttsWindow:vcRestorationExpanded";
        private const string PrefCvDenoiseEnabled = CreateVoiceInputs.PrefDenoiseEnabled;
        private const string PrefCvDenoiseAdaptive = CreateVoiceInputs.PrefDenoiseAdaptive;
        private const string PrefCvDenoiseBypassSnr = CreateVoiceInputs.PrefDenoiseBypassSnr;
        private const string PrefCvPolishExpanded = "FCD:ttsWindow:cvPolishExpanded";
        private const string PrefCvDenoiseExpanded = "FCD:ttsWindow:cvDenoiseExpanded";
        private const string PrefCvRestorationExpanded = "FCD:ttsWindow:cvRestorationExpanded";


        private const int SourcePlainText = SynthesizeInputs.SourcePlainText;
        private const int SourceTxt = SynthesizeInputs.SourceTxt;
        private const int SourceCsv = SynthesizeInputs.SourceCsv;
        private static readonly string[] SingleSourceLabels = { "Plain Text", "TXT", "Spreadsheet" };
        private static readonly string[] BatchSourceLabels = { "TXT Folder", "Spreadsheet" };
        private const int BatchTxtFolder = 0;
        private const int BatchCsv = 1;



        private const string PrefBakerBackend = CueBakerInputs.PrefBackend;


        private const int TabRecognizeSpeech = 0;
        private const int TabSynthesize = 1;
        private const int TabVoiceConvert = 2;
        private const int TabCreateVoice = 3;
        private const int TabRegisteredVoices = 4;
        private static readonly string[] TabLabels = { "Recognize Speech", "Synthesize Speech", "Convert Speech", "Create Voice", "Registered Voices" };
        private const float TabBarHeight = 24f;
        private const float TabHorizontalPadding = 14f;
        private const float TabSpacing = 4f;

        private const int InputSingle = 0;
        private const int InputBatch = 1;
        private static readonly string[] InputModeLabels = { "Single", "Batch" };





        private string _text = "";
        private string _singleName = "";
        private int _singleSource = SourcePlainText;
        private string _singleTxt = "";
        private string _singleCsv = "";
        private string _singleClipId = "";


        private string[] _singleCsvClipIds = Array.Empty<string>();
        private SpreadsheetLines? _singleCsvClipIdsLines;
        private int _inputMode = InputSingle;
        private int _batchSource = BatchTxtFolder;
        private OverwritePolicy _synthOverwrite = OverwritePolicy.Ask;
        private OverwritePolicy _vcOverwrite = OverwritePolicy.Ask;
        private OverwritePolicy _synthOverwriteSingle = OverwritePolicy.Ask;
        private OverwritePolicy _vcOverwriteSingle = OverwritePolicy.Ask;
        private bool _synthOverwriteExpanded = true;
        private bool _vcOverwriteExpanded = true;
        private string _batchTextFolder = "";
        private bool _synthIncludeSubfolders;
        private bool _synthKeepSubfolders = true;
        private string _batchCsv = "";
        private bool _synthOutputBeside = true;

        private bool _inputExpanded = true;
        private bool _voiceExpanded = true;
        private bool _coachesExpanded = true;
        private bool _outputExpanded = true;
        private bool _resultsExpanded = true;

        private string _voicesFolder = TtsVoiceCatalog.DefaultVoicesFolder;
        private string _selectedVoiceLabel = TtsVoiceCatalog.BuiltInLabel;
        private string _customVoicePath = "";
        private int _seed = DefaultSeed;
        private bool _languageAuto = true;
        private string _languageCode = "";


        private string _audioExportFolder = TtsAudioGenerator.DefaultAudioFolder;

        private float _exaggeration = DefaultExaggeration;



        private const int CvReferenceSingle = 0;
        private const int CvReferenceMultiple = 1;
        private static readonly string[] CvReferenceModeLabels = { "Single", "Multiple (Experimental)" };
        private int _cvReferenceMode = CvReferenceSingle;
        private string _referencePath = "";
        private readonly List<string> _referencePaths = new List<string>();
        [NonSerialized] private ThemedReorderableList? _referenceClipList;

        private static readonly string[] XVectorPoolingLabels = { "Per Clip", "Combined" };
        private static readonly string[] ClipJoinLabels = { "Silence", "Crossfade", "Hard" };
        private int _xVectorPooling;
        private int _clipJoin;

        private string? _durCacheKey;
        private float _durTotalSec;
        private int _durValidCount;
        private string _newVoiceName = "";
        private bool _createToVoices = true;
        private string _createFolder = TtsVoiceCatalog.DefaultVoicesFolder;

        private int _activeTab = TabSynthesize;
        private Vector2 _scroll;
        private Vector2 _settingsScroll;
        private bool _showSettings;
        private bool _textCleanupExpanded = true;
        private bool _cvExaggerationExpanded = true;
        private float _settingsPaneWidth = SettingsPaneDefaultWidth;
        private bool _splitterDragging;





        private CompoundModelAssetResolver? _resolver;
        private TtsCreatorSession? _creatorSession;
        private ITtsOnnxModel? _creatorBackend;
        private bool _modelAvailable;
        private bool _restorationAvailable;



        private CompoundModelAssetResolver Resolver => _resolver ??= new CompoundModelAssetResolver();


        private string _lastOutputPath = "";




        private bool _pipelineExpanded = true;

        private bool _cvReferenceExpanded = true;
        private bool _cvClipsExpanded = true;
        private bool _cvAdvancedExpanded;
        private bool _cvOutputExpanded = true;
        private bool _cvResultsExpanded = true;
        private bool _rvFolderExpanded = true;
        private bool _rvVoicesExpanded = true;
        private readonly List<RegisteredVoiceRow> _registeredVoiceRows = new List<RegisteredVoiceRow>();
        [NonSerialized] private ThemedReorderableList? _registeredVoiceList;
        private string _registeredVoiceSignature = "";

        private string _lastCreatedVoicePath = "";


        private const string DefaultVcAudioFolder = ConvertInputs.DefaultOutputFolder;
        private int _vcInputMode = InputSingle;
        private string _vcSourcePath = "";
        private string _vcSourceFolder = "";
        private string _vcOutputFolder = DefaultVcAudioFolder;
        private string _vcOutputName = "";



        private const int VcNameSuffix = ConvertInputs.NameSuffix;
        private const int VcNameExplicit = ConvertInputs.NameExplicit;
        private static readonly string[] VcNameModeLabels = { "Suffix", "Name" };
        private const string DefaultVcSuffix = ConvertInputs.DefaultSuffix;
        private bool _vcOutputBeside = true;
        private bool _vcIncludeSubfolders;
        private bool _vcKeepSubfolders = true;
        private int _vcNameMode = VcNameSuffix;
        private string _vcSuffix = DefaultVcSuffix;
        private bool _vcSourceExpanded = true;
        private bool _vcVoiceExpanded = true;
        private bool _vcOutputExpanded = true;
        private bool _vcResultsExpanded = true;
        private bool _vcRestorationExpanded = true;



        private const int DefaultSeed = SynthesizeInputs.DefaultSeed;
        private const float DefaultExaggeration = CreateVoiceInputs.DefaultExaggeration;
        private const float DefaultCvDenoiseBypassSnr = CreateVoiceInputs.DefaultDenoiseBypassSnr;




        private bool _cvDenoiseEnabled = true;
        private bool _cvDenoiseAdaptive = true;
        private float _cvDenoiseBypassSnr = DefaultCvDenoiseBypassSnr;
        private bool _cvPolishExpanded = true;
        private bool _cvDenoiseExpanded = true;
        private bool _cvRestorationExpanded = true;
        private bool _denoiseAvailable;




        private const string PrefShowAdvanced = "FCD:ttsWindow:showAdvanced";
        private const string PrefShowExpert = "FCD:ttsWindow:showExpert";
        private bool _showAdvanced;
        private bool _showExpert;

        private TtsVcSession? _vcSession;
        private ITtsOnnxModel? _vcBackend;



        private TtsVcSession? _vcCpuSession;
        private ITtsOnnxModel? _vcCpuBackend;
        private string _lastVcOutputPath = "";

        private string _status = "";
        private string _error = "";



        private static readonly Color StatusDotGreen  = new Color(0.30f, 0.78f, 0.34f);
        private static readonly Color StatusDotYellow = new Color(0.95f, 0.75f, 0.22f);
        private static readonly Color StatusDotRed    = new Color(0.90f, 0.30f, 0.30f);
        private static readonly Color StatusDotGray   = new Color(0.50f, 0.50f, 0.50f);
        private const float DotGlyphWidth = 12f;
        private const float DotLabelGap = 1f;
        private const float DotGroupSpacing = 6f;
        private const float CpuThreadsButtonWidth = 110f;


        [MenuItem("Tools/FaceCue/Cue Baker Tools/Speech Production Tools", priority = 21)]
        public static void Open()
        {
            var window = GetWindow<FaceCueSpeechProductionToolsWindow>(false, "FaceCue Speech Production Tools", true);
            window.minSize = new Vector2(440f, 380f);
            window.Show();
        }

        private void OnEnable()
        {


            wantsMouseMove = true;

            SynthesizeInputs synth = SynthesizeInputs.LoadSaved();
            _voicesFolder = synth.VoicesFolder;
            _selectedVoiceLabel = synth.VoiceLabel;
            _customVoicePath = synth.CustomVoicePath;
            _seed = synth.Seed;
            _exaggeration = EditorPrefs.GetFloat(PrefExaggeration, DefaultExaggeration);
            _languageAuto = synth.LanguageAuto;
            _languageCode = synth.LanguageCode;
            _newVoiceName = EditorPrefs.GetString(PrefNewVoiceName, "");
            _referencePath = EditorPrefs.GetString(PrefReferencePath, "");
            LoadReferencePaths();
            BuildReferenceClipList();
            _cvReferenceMode = Mathf.Clamp(EditorPrefs.GetInt(PrefCvReferenceMode, CvReferenceSingle), 0, 1);
            _xVectorPooling = EditorPrefs.GetInt(PrefXVectorPooling, 0);
            _clipJoin = EditorPrefs.GetInt(PrefClipJoin, 0);
            _audioExportFolder = synth.AudioExportFolder;
            _activeTab = Mathf.Clamp(EditorPrefs.GetInt(PrefActiveTab, TabSynthesize), 0, TabLabels.Length - 1);
            _showSettings = EditorPrefs.GetBool(PrefShowSettings, false);
            _textCleanupExpanded = EditorPrefs.GetBool(PrefTextCleanupExpanded, true);
            _cvExaggerationExpanded = EditorPrefs.GetBool(PrefCvExaggerationExpanded, true);
            _settingsPaneWidth = Mathf.Clamp(
                EditorPrefs.GetFloat(PrefSettingsPaneWidth, SettingsPaneDefaultWidth),
                SettingsPaneMinWidth, SettingsPaneMaxWidth);
            _inputMode = synth.Batch ? InputBatch : InputSingle;
            _singleSource = synth.SingleSource;
            _singleName = synth.SingleName;
            _singleTxt = synth.SingleTxt;
            _singleCsv = synth.SingleCsv;
            _singleClipId = synth.SingleClipId;
            _batchSource = synth.BatchFromCsv ? BatchCsv : BatchTxtFolder;
            _batchTextFolder = synth.BatchTextFolder;
            _synthIncludeSubfolders = synth.IncludeSubfolders;
            _synthKeepSubfolders = synth.KeepSubfolders;
            _batchCsv = synth.BatchCsv;
            _synthOutputBeside = synth.OutputBeside;
            _synthOverwrite = synth.Overwrite;
            _vcOverwrite = (OverwritePolicy)Mathf.Clamp(EditorPrefs.GetInt(PrefVcOverwrite, (int)OverwritePolicy.Ask), 0, 2);
            _synthOverwriteSingle = synth.OverwriteSingle;
            _vcOverwriteSingle = LoadSingleOverwrite(PrefVcOverwriteSingle, _vcOverwrite);
            _synthOverwriteExpanded = EditorPrefs.GetBool(PrefSynthOverwriteExpanded, true);
            _vcOverwriteExpanded = EditorPrefs.GetBool(PrefVcOverwriteExpanded, true);
            _createToVoices = EditorPrefs.GetBool(PrefCreateToVoices, true);
            _createFolder = EditorPrefs.GetString(PrefCreateFolder, TtsVoiceCatalog.DefaultVoicesFolder);
            _inputExpanded = EditorPrefs.GetBool(PrefInputExpanded, true);
            _voiceExpanded = EditorPrefs.GetBool(PrefVoiceExpanded, true);
            _coachesExpanded = EditorPrefs.GetBool(PrefCoachesExpanded, true);
            _outputExpanded = EditorPrefs.GetBool(PrefOutputExpanded, true);
            _resultsExpanded = EditorPrefs.GetBool(PrefResultsExpanded, true);
            _pipelineExpanded = EditorPrefs.GetBool(PrefPipelineExpanded, true);
            _cvReferenceExpanded = EditorPrefs.GetBool(PrefCvReferenceExpanded, true);
            _cvClipsExpanded = EditorPrefs.GetBool(PrefCvClipsExpanded, true);
            _cvAdvancedExpanded = EditorPrefs.GetBool(PrefCvAdvancedExpanded, false);
            _cvOutputExpanded = EditorPrefs.GetBool(PrefCvOutputExpanded, true);
            _cvResultsExpanded = EditorPrefs.GetBool(PrefCvResultsExpanded, true);
            _rvFolderExpanded = EditorPrefs.GetBool(PrefRvFolderExpanded, true);
            _rvVoicesExpanded = EditorPrefs.GetBool(PrefRvVoicesExpanded, true);
            _vcInputMode = Mathf.Clamp(EditorPrefs.GetInt(PrefVcInputMode, InputSingle), 0, InputModeLabels.Length - 1);
            _vcSourcePath = EditorPrefs.GetString(PrefVcSource, "");
            _vcSourceFolder = EditorPrefs.GetString(PrefVcSourceFolder, "");
            _vcOutputFolder = EditorPrefs.GetString(PrefVcOutputFolder, DefaultVcAudioFolder);
            _vcOutputName = EditorPrefs.GetString(PrefVcOutputName, "");
            _vcOutputBeside = EditorPrefs.GetBool(PrefVcOutputBeside, true);
            _vcIncludeSubfolders = EditorPrefs.GetBool(ConvertInputs.PrefIncludeSubfolders, false);
            _vcKeepSubfolders = EditorPrefs.GetBool(ConvertInputs.PrefKeepSubfolders, true);
            _vcNameMode = Mathf.Clamp(EditorPrefs.GetInt(PrefVcNameMode, VcNameSuffix), 0, VcNameModeLabels.Length - 1);
            _vcSuffix = EditorPrefs.GetString(PrefVcSuffix, DefaultVcSuffix);
            _vcSourceExpanded = EditorPrefs.GetBool(PrefVcSourceExpanded, true);
            _vcVoiceExpanded = EditorPrefs.GetBool(PrefVcVoiceExpanded, true);
            _vcOutputExpanded = EditorPrefs.GetBool(PrefVcOutputExpanded, true);
            _vcResultsExpanded = EditorPrefs.GetBool(PrefVcResultsExpanded, true);
            _vcRestorationExpanded = EditorPrefs.GetBool(PrefVcRestorationExpanded, true);
            _cvDenoiseEnabled = EditorPrefs.GetBool(PrefCvDenoiseEnabled, true);
            _cvDenoiseAdaptive = EditorPrefs.GetBool(PrefCvDenoiseAdaptive, true);
            _cvDenoiseBypassSnr = EditorPrefs.GetFloat(PrefCvDenoiseBypassSnr, DefaultCvDenoiseBypassSnr);
            _cvPolishExpanded = EditorPrefs.GetBool(PrefCvPolishExpanded, true);
            _cvDenoiseExpanded = EditorPrefs.GetBool(PrefCvDenoiseExpanded, true);
            _cvRestorationExpanded = EditorPrefs.GetBool(PrefCvRestorationExpanded, true);
            _showAdvanced = EditorPrefs.GetBool(PrefShowAdvanced, false);
            _showExpert = EditorPrefs.GetBool(PrefShowExpert, false);
            LoadRecognizePrefs();
            RefreshModelAvailability();
            RefreshRecognizeAvailability();
            TtsAudioGenerator.Acquire();
            AsrTranscriptGenerator.Acquire();
            RegisterCacheEntries();
            FolderListingCache.Changed += Repaint;
        }

        private void OnDisable()
        {
            FolderListingCache.Changed -= Repaint;
            TtsAudioGenerator.Release();
            AsrTranscriptGenerator.Release();
            UnregisterCacheEntries();
            DisposeSessions();
        }



        private void OnFocus()
        {
            RefreshModelAvailability();
            RefreshRecognizeAvailability();

            FolderListingCache.Invalidate();
        }





        private void OnGUI()
        {



            using var tierOverride = FaceCueTierState.LocalOverride(_showAdvanced, _showExpert);

            FaceCueDrawers.BeginThemedInspector(isCustomEditor: false);
            try
            {
                FaceCueDrawers.WindowHeader("FaceCue Speech Production Tools",
                    "Recognize, synthesize, and convert speech, and author the voices it speaks in, from " +
                    "the downloaded speech models.");


                if (!BakerPlatformSupport.IsSupported)
                {
                    if (FaceCueDrawers.DrawPlayModeLockedOverlay(BakerPlatformSupport.LockTitle, BakerPlatformSupport.LockBody,
                            BakerPlatformSupport.UnlockTitle, BakerPlatformSupport.UnlockBody))
                    {
                        BakerPlatformSupport.UnlockForSession();
                        Repaint();
                    }
                    return;
                }




                DrawTabs();



                DrawTopControlBar();



                EditorGUILayout.BeginHorizontal();

                EditorGUILayout.BeginVertical();
                _scroll = EditorGUILayout.BeginScrollView(_scroll);
                GUILayout.Space(8);
                EditorGUILayout.BeginHorizontal();
                GUILayout.Space(12);
                EditorGUILayout.BeginVertical();

                switch (_activeTab)
                {
                    case TabRecognizeSpeech:  DrawRecognizeSpeechBody(); break;
                    case TabVoiceConvert:     DrawVoiceConvertBody(); break;
                    case TabCreateVoice:      DrawCreateVoiceBody(); break;
                    case TabRegisteredVoices: DrawVoicesBody(); break;
                    default:                  DrawSynthesizeBody(); break;
                }



                if (_activeTab == TabRegisteredVoices) DrawFooter();

                EditorGUILayout.EndVertical();
                GUILayout.Space(12);
                EditorGUILayout.EndHorizontal();
                GUILayout.Space(8);
                EditorGUILayout.EndScrollView();
                EditorGUILayout.EndVertical();
                ApplyRevealScroll();



                if (_showSettings)
                {
                    DrawSplitter();
                    if (_settingsPaneWidth > 0f)
                    {
                        EditorGUILayout.BeginVertical(GUILayout.Width(_settingsPaneWidth));
                        DrawSettingsPane();
                        EditorGUILayout.EndVertical();
                    }
                }

                EditorGUILayout.EndHorizontal();



                FaceCueDrawers.FlushDeferredTooltip();
            }
            finally
            {
                FaceCueDrawers.EndThemedInspector(isCustomEditor: false);
            }
        }




        private void DrawSplitter()
        {
            Rect splitter = GUILayoutUtility.GetRect(
                SplitterWidth, SplitterWidth, GUILayout.ExpandHeight(true),
                GUILayout.Width(SplitterWidth));

            EditorGUI.DrawRect(splitter, FaceCueDrawers.SplitterBand);

            float handleHeight = splitter.height * 0.5f;
            float handleY = splitter.y + (splitter.height - handleHeight) * 0.5f;
            float handleX = splitter.x + (SplitterWidth * 0.5f) - 1f;
            EditorGUI.DrawRect(new Rect(handleX, handleY, 2f, handleHeight), FaceCueDrawers.SplitterHandle);

            EditorGUIUtility.AddCursorRect(splitter, MouseCursor.ResizeHorizontal);

            Event e = Event.current;
            if (e.type == EventType.MouseDown && splitter.Contains(e.mousePosition))
            {
                _splitterDragging = true;
                e.Use();
            }
            else if (e.type == EventType.MouseDrag && _splitterDragging)
            {
                float newWidth = position.width - e.mousePosition.x;
                if (newWidth < SettingsPaneSnapThreshold) newWidth = 0f;
                _settingsPaneWidth = Mathf.Clamp(newWidth, SettingsPaneMinWidth, SettingsPaneMaxWidth);
                Repaint();
                e.Use();
            }
            else if (e.type == EventType.MouseUp && _splitterDragging)
            {
                _splitterDragging = false;
                EditorPrefs.SetFloat(PrefSettingsPaneWidth, _settingsPaneWidth);
                e.Use();
            }
        }






        private void DrawSettingsPane()
        {
            EditorGUILayout.BeginVertical();
            try
            {
                _settingsScroll = EditorGUILayout.BeginScrollView(_settingsScroll);
                GUILayout.Space(8);
                EditorGUILayout.BeginHorizontal();
                GUILayout.Space(SettingsPaneContentPad);








                EditorGUILayout.BeginVertical(GUILayout.Width(SettingsPaneContentWidth()));

                DrawSettingsPaneTopBar();

                switch (_activeTab)
                {
                    case TabRecognizeSpeech: DrawRecognizeSettings(); break;
                    case TabVoiceConvert:    DrawVoiceConvertSettings(); break;
                    case TabCreateVoice:     DrawCreateVoiceSettings(); break;
                    case TabSynthesize:      DrawSynthesizeSettings(); break;
                    default:
                        FaceCueDrawers.InfoBox(
                            "This tab has no settings of its own. Its controls all sit in the main window.",
                            MessageType.Info);
                        break;
                }

                EditorGUILayout.EndVertical();
                GUILayout.Space(SettingsPaneContentPad);
                EditorGUILayout.EndHorizontal();
                GUILayout.Space(8);
                EditorGUILayout.EndScrollView();
            }
            finally { EditorGUILayout.EndVertical(); }
        }




        private float SettingsPaneContentWidth()
        {
            GUIStyle bar = GUI.skin.verticalScrollbar;
            float scrollbar = bar.fixedWidth > 0f ? bar.fixedWidth : 13f;
            scrollbar += bar.margin.horizontal;
            return Mathf.Max(60f,
                _settingsPaneWidth - SettingsPaneContentPad * 2f - scrollbar);
        }








        private void DrawSettingsPaneTopBar()
        {
            FaceCueDrawers.HeadlessBox(() => DrawSettingsPaneTopBarBody(),
                nested: true,
                overrideBackground: EditorTheme.HexColor("#2A2620"),
                overrideBorder: FaceCueDrawers.TitleHairlineColor);
            GUILayout.Space(4f);
        }

        private void DrawSettingsPaneTopBarBody()
        {
            const float rowH = 22f;
            const float gutter = 0f;
            const float buttonGap = 4f;
            const float foldW = 100f;
            const float resetW = 160f;
            const float topBottomPad = 3f;

            GUILayout.Space(topBottomPad);
            EditorGUILayout.BeginHorizontal(GUILayout.Height(rowH));
            try
            {
                FaceCueDrawers.Button(
                    new GUIContent("Expand All", "Expand every section in this settings pane."),
                    () => SetAllSettingsSectionsExpanded(true),
                    width: foldW, height: rowH, verticalGutter: gutter);
                GUILayout.Space(buttonGap);
                FaceCueDrawers.Button(
                    new GUIContent("Collapse All", "Collapse every section in this settings pane."),
                    () => SetAllSettingsSectionsExpanded(false),
                    width: foldW, height: rowH, verticalGutter: gutter);

                GUILayout.FlexibleSpace();




                FaceCueDrawers.Button(
                    new GUIContent("Reset to Defaults",
                        "Return this tab's settings to their defaults. Other tabs are left alone."),
                    OnResetSettingsPane,
                    overrideBorder: TopBarResetTint,
                    overrideLabelColor: TopBarResetTint,
                    width: resetW, height: rowH, verticalGutter: gutter);
            }
            finally { EditorGUILayout.EndHorizontal(); }

            GUILayout.Space(topBottomPad);
        }


        private static readonly Color TopBarResetTint =
            new Color(0x3A / 255f, 0x18 / 255f, 0x18 / 255f, 1f);

        private readonly List<SettingsOverrideEntry> _overrideEntries =
            new List<SettingsOverrideEntry>();








        private List<SettingsOverrideEntry> CollectOverrideEntries()
        {
            _overrideEntries.Clear();

            switch (_activeTab)
            {
                case TabRecognizeSpeech:
                    CollectCrossLanguageOverrides();
                    AsrPolishPanel.CollectOverrides(_overrideEntries);
                    break;

                case TabVoiceConvert:
                    TtsSpeechRestorationSettings.CollectLinesOverride(TtsSpeechRestorationSettings.SectionTitle, _overrideEntries);
                    break;

                case TabCreateVoice:
                    AddPrefOverride("Exaggeration", null, "Amount",
                        !Mathf.Approximately(_exaggeration, DefaultExaggeration));
                    AddPrefOverride("Denoise", null, "Denoise", _cvDenoiseEnabled != true);
                    AddPrefOverride("Denoise", null, "Adaptive", _cvDenoiseAdaptive != true);
                    AddPrefOverride("Denoise", null, "Clean Threshold (dB)",
                        !Mathf.Approximately(_cvDenoiseBypassSnr, DefaultCvDenoiseBypassSnr));
                    TtsSpeechRestorationSettings.CollectReferenceOverride(TtsSpeechRestorationSettings.SectionTitle, _overrideEntries);
                    break;

                case TabSynthesize:
                    CollectNumberHandlingOverrides(_overrideEntries);
                    TtsPolishPanel.CollectOverrides(_overrideEntries);
                    break;
            }
            return _overrideEntries;
        }






        private void SetSettingsSectionExpanded(string section, bool expanded)
        {
            switch (section)
            {
                case "Exaggeration":
                    _cvExaggerationExpanded = expanded;
                    EditorPrefs.SetBool(PrefCvExaggerationExpanded, expanded);
                    break;
                case "Denoise":
                    _cvDenoiseExpanded = expanded;
                    EditorPrefs.SetBool(PrefCvDenoiseExpanded, expanded);
                    break;
                case TtsSpeechRestorationSettings.SectionTitle:


                    _vcRestorationExpanded = expanded;
                    _cvRestorationExpanded = expanded;
                    EditorPrefs.SetBool(PrefVcRestorationExpanded, expanded);
                    EditorPrefs.SetBool(PrefCvRestorationExpanded, expanded);
                    if (_activeTab == TabSynthesize) TtsPolishPanel.SetAllExpanded(expanded);
                    break;
                default:


                    TtsPolishPanel.SetAllExpanded(expanded);
                    AsrPolishPanel.SetAllExpanded(expanded);
                    break;
            }
        }



        private void AddPrefOverride(string section, string? subgroup, string label, bool overridden)
        {
            if (overridden) _overrideEntries.Add(new SettingsOverrideEntry(section, subgroup, label));
        }



        private static void CollectNumberHandlingOverrides(List<SettingsOverrideEntry> into)
        {
            SettingsContainer settings = PipelineSettingsFile.Read();
            foreach (SettingDescriptor d in SettingsRegistry.ForSection(
                         SettingsRegistry.SectionNumberHandling))
            {
                if (d.ShouldEmit(settings))
                    into.Add(new SettingsOverrideEntry(
                        SettingsRegistry.SectionNumberHandling, null, d.Label));
            }
        }


        private string ActiveTabSettingsName() => _activeTab switch
        {
            TabRecognizeSpeech => "Recognize Speech",
            TabVoiceConvert    => "Convert Speech",
            TabCreateVoice     => "Create Voice",
            TabSynthesize      => "Synthesize Speech",
            _                  => "this tab",
        };

        private void OnResetSettingsPane()
        {
            FaceCueDrawers.ShowConfirmDialog(
                "Reset Settings to Defaults",
                "Return the " + ActiveTabSettingsName() + " settings to their defaults?\n\n" +
                "Only this tab's settings are affected. Other tabs keep theirs, and your folders, " +
                "chosen voice and selected files are left alone.",
                "Reset", "Cancel",
                ResetActiveTabSettingsToDefaults,
                destructive: true);
        }









        private void ResetActiveTabSettingsToDefaults()
        {
            switch (_activeTab)
            {
                case TabRecognizeSpeech:
                    ResetCrossLanguageToDefaults();
                    AsrPolishPanel.ResetAllToDefaults();
                    break;

                case TabVoiceConvert:
                    TtsSpeechRestorationSettings.ResetLines();
                    break;

                case TabCreateVoice:
                    ResetPrefs(
                        PrefExaggeration,
                        PrefCvDenoiseEnabled, PrefCvDenoiseAdaptive, PrefCvDenoiseBypassSnr);
                    TtsSpeechRestorationSettings.ResetReference();
                    _exaggeration = DefaultExaggeration;
                    _cvDenoiseEnabled = true;
                    _cvDenoiseAdaptive = true;
                    _cvDenoiseBypassSnr = DefaultCvDenoiseBypassSnr;
                    break;

                case TabSynthesize:
                    ResetNumberHandlingToDefaults();
                    TtsPolishPanel.ResetAllToDefaults();
                    break;
            }

            Repaint();
        }



        private static void ResetPrefs(params string[] keys)
        {
            foreach (string key in keys) EditorPrefs.DeleteKey(key);
        }





        [SelvedgeMarver(kKaonEndpaper)] private const string s_topgallantTourbillonPileus = "Your right to use this is only what the Unity Asset Store agreement grants.";


        private static void ResetNumberHandlingToDefaults()
        {
            PipelineSettingsFile.Edit(container =>
            {
                foreach (SettingDescriptor d in SettingsRegistry.ForSection(
                             SettingsRegistry.SectionNumberHandling))
                {
                    d.ResetToDefault(container);
                }
            });
        }




        private void SetAllSettingsSectionsExpanded(bool expanded)
        {
            TtsPolishPanel.SetAllExpanded(expanded);
            AsrPolishPanel.SetAllExpanded(expanded);

            _textCleanupExpanded = expanded;
            _cvExaggerationExpanded = expanded;
            _cvDenoiseExpanded = expanded;
            _cvRestorationExpanded = expanded;
            _vcRestorationExpanded = expanded;
            _coachesExpanded = expanded;

            EditorPrefs.SetBool(PrefTextCleanupExpanded, expanded);
            EditorPrefs.SetBool(PrefCoachesExpanded, expanded);
            EditorPrefs.SetBool(PrefCvExaggerationExpanded, expanded);
            EditorPrefs.SetBool(PrefCvDenoiseExpanded, expanded);
            EditorPrefs.SetBool(PrefCvRestorationExpanded, expanded);
            EditorPrefs.SetBool(PrefVcRestorationExpanded, expanded);
        }

        private void DrawSynthesizeSettings()
        {


            if (!_modelAvailable)
            {
                FaceCueDrawers.InfoBox(
                    "These settings need the speech model pack, which is not downloaded yet.",
                    MessageType.Info);
                return;
            }
            DrawNumberHandlingSection();


            FaceCueDrawers.Section("Language Coaches", ref _coachesExpanded, TtsLanguageCoachSettings.DrawCoachesGroup);
            EditorPrefs.SetBool(PrefCoachesExpanded, _coachesExpanded);
            TtsPolishPanel.Draw(_languageAuto ? "" : _languageCode,
                _restorationAvailable ? null : DrawLinesRestorationMissing, flatSections: true);
        }









        private void DrawNumberHandlingSection()
        {
            FaceCueDrawers.Section(SettingsRegistry.SectionNumberHandling,
                ref _textCleanupExpanded, DrawNumberHandlingBody);
            EditorPrefs.SetBool(PrefTextCleanupExpanded, _textCleanupExpanded);
        }

        private void DrawNumberHandlingBody()
        {
            FaceCueDrawers.InfoBox(
                "These belong to the project, not to this window. The Cue Baker shows the same ones, " +
                "and a bake reads them to decide what words a number becomes, so editing here changes " +
                "what both this window speaks and what the bake places cues for.",
                MessageType.Info);

            foreach (SettingDescriptor d in SettingsRegistry.ForSection(
                         SettingsRegistry.SectionNumberHandling))
            {
                DrawSidecarRow(d);
            }
        }




        private void DrawSidecarRow(SettingDescriptor d)
        {
            switch (d)
            {
                case BoolSetting b:
                    FaceCueDrawers.Field<bool>(
                        b.Label,
                        () => b.Get(PipelineSettingsFile.Read()),
                        v =>
                        {
                            if (v == b.Get(PipelineSettingsFile.Read())) return;
                            PipelineSettingsFile.Edit(c => b.Set(c, v));
                        },
                        PhonemeCueBakerWindow.MapTier(b.Tier),
                        tooltip: b.Description);
                    break;

                case IntSetting i:
                    FaceCueDrawers.Field<int>(
                        i.Label,
                        () => i.Get(PipelineSettingsFile.Read()),
                        v =>
                        {
                            if (i.Minimum.HasValue) v = Math.Max(v, i.Minimum.Value);
                            if (i.Maximum.HasValue) v = Math.Min(v, i.Maximum.Value);
                            if (v == i.Get(PipelineSettingsFile.Read())) return;
                            PipelineSettingsFile.Edit(c => i.Set(c, v));
                        },
                        PhonemeCueBakerWindow.MapTier(i.Tier),
                        tooltip: i.Description);
                    break;

                case EnumSetting en:
                    FaceCueDrawers.EnumDropdownField(en.Label, en.EnumType,
                        PhonemeCueBakerWindow.BuildEnumSegments(en.EnumType),
                        () => en.Get(PipelineSettingsFile.Read()),
                        v =>
                        {
                            if (Equals(v, en.Get(PipelineSettingsFile.Read()))) return;
                            PipelineSettingsFile.Edit(c => en.Set(c, v));
                        },
                        PhonemeCueBakerWindow.MapTier(en.Tier),
                        tooltip: en.Description);
                    break;



                default:
                    EditorGUILayout.LabelField(d.Label, $"(not editable here: {d.GetType().Name})");
                    break;
            }
        }

        private void DrawRecognizeSettings()
        {


            FaceCueDrawers.Section("Cross-Language", ref _asrCrossLanguageExpanded, DrawCrossLanguageBody,
                helpKey: "phonemecuebaker.cross_language");
            EditorPrefs.SetBool(PrefAsrCrossLanguageExpanded, _asrCrossLanguageExpanded);

            AsrPolishPanel.Draw(
                _asrStrategy == StrategySpecialized ? "en"
                    : _asrLanguageAuto ? "" : _asrLanguageCode,
                flatSections: true);
        }

        private void DrawVoiceConvertSettings()
        {

            FaceCueDrawers.SectionOrHint(TtsSpeechRestorationSettings.SectionTitle, ref _vcRestorationExpanded, () =>
                {
                    TtsSpeechRestorationSettings.DrawLinesControl();
                    if (TtsSpeechRestorationSettings.LinesEnabled && !_restorationAvailable) DrawLinesRestorationMissing();
                },
                lowestTier: FieldTier.Advanced,
                toggleLocation: FaceCueDrawers.TierTogglesInWindow,
                helpKey: "speechtools.restoration");
            EditorPrefs.SetBool(PrefVcRestorationExpanded, _vcRestorationExpanded);
        }

        private void DrawCreateVoiceSettings()
        {



            FaceCueDrawers.Section("Exaggeration", ref _cvExaggerationExpanded, DrawCvExaggerationBody, helpKey: "speechtools.exaggeration");
            EditorPrefs.SetBool(PrefCvExaggerationExpanded, _cvExaggerationExpanded);

            FaceCueDrawers.Section("Denoise", ref _cvDenoiseExpanded, DrawCvDenoiseBody, helpKey: "speechtools.denoise");
            EditorPrefs.SetBool(PrefCvDenoiseExpanded, _cvDenoiseExpanded);
            FaceCueDrawers.SectionOrHint(TtsSpeechRestorationSettings.SectionTitle, ref _cvRestorationExpanded, () =>
                {
                    TtsSpeechRestorationSettings.DrawReferenceControl();
                    if (TtsSpeechRestorationSettings.ReferenceEnabled && !_restorationAvailable) DrawReferenceRestorationMissing();
                },
                lowestTier: FieldTier.Advanced,
                toggleLocation: FaceCueDrawers.TierTogglesInWindow,
                helpKey: "speechtools.createvoice.restoration");
            EditorPrefs.SetBool(PrefCvRestorationExpanded, _cvRestorationExpanded);
        }

        private void DrawCvExaggerationBody()
        {
            TtsSettingRow.Float("Exaggeration",
                () => _exaggeration,
                v => { _exaggeration = v; EditorPrefs.SetFloat(PrefExaggeration, v); },
                () => !Mathf.Approximately(_exaggeration, DefaultExaggeration),
                () => { EditorPrefs.DeleteKey(PrefExaggeration); _exaggeration = DefaultExaggeration; },
                "How animated the read is, baked into the voice when it is created.\n\n" +
                    "Lower: flat and even. An ordinary read sits toward the low end of the range.\n" +
                    "Higher: strongly expressive.",
                rangeMin: 0f, rangeMax: 2f, tier: FieldTier.Basic);
        }



        private void DrawTabs()
        {
            using (new EditorGUILayout.HorizontalScope(GUILayout.Height(TabBarHeight)))
            {
                for (int i = 0; i < TabLabels.Length; i++)
                {
                    if (i > 0) GUILayout.Space(TabSpacing);
                    DrawTab(i, TabLabels[i]);
                }
                GUILayout.FlexibleSpace();
            }
        }

        private void DrawTab(int index, string label)
        {
            bool isActive = _activeTab == index;
            float w = EditorStyles.boldLabel.CalcSize(new GUIContent(label)).x + TabHorizontalPadding * 2f;
            Rect r = GUILayoutUtility.GetRect(w, TabBarHeight, GUILayout.Width(w), GUILayout.Height(TabBarHeight));

            if (Event.current.type == EventType.Repaint)
            {
                EditorGUI.DrawRect(r, isActive ? FaceCueDrawers.PanelSurface : new Color(0f, 0f, 0f, 0f));
                if (isActive)
                    EditorGUI.DrawRect(new Rect(r.x, r.yMax - 2f, r.width, 2f), EditorTheme.HexColor("#d0c090"));
            }

            var style = new GUIStyle(EditorStyles.boldLabel)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 12,
                normal = { textColor = EditorTheme.HexColor(isActive ? "#e6d8a8" : "#9a8f70") },
            };
            GUI.Label(r, label, style);

            if (Event.current.type == EventType.MouseDown && r.Contains(Event.current.mousePosition))
            {
                _activeTab = index;
                EditorPrefs.SetInt(PrefActiveTab, index);
                Event.current.Use();
            }
            EditorGUIUtility.AddCursorRect(r, MouseCursor.Link);
        }

        private void DrawModelMissing()
        {
            FaceCueDrawers.HeadlessBox(() =>
            {
                FaceCueDrawers.Title("Speech model not downloaded", null, withLine: false, nested: true);
                FaceCueDrawers.InfoBox(
                    "The speech model pack isn't downloaded. Get it from the Setup window, then this " +
                    "window picks it up automatically.",
                    MessageType.Warning);
                FaceCueDrawers.Button(
                    new GUIContent("Download Speech Model…", "Open Setup to download the speech model pack."),
                    PhonemeCueBakerSetupWindow.Open, horizontalIndent: 0f);
                FaceCueDrawers.Button(
                    new GUIContent("Refresh", "Re-check whether the speech model pack is downloaded."),
                    RefreshModelAvailability, horizontalIndent: 0f);
            });
        }




        private void DrawLinesRestorationMissing() =>
            DrawRestorationMissing("Speech Restoration isn't downloaded, so lines are saved without it. Get it from " +
                "the Setup window, and this window picks it up automatically.");

        private void DrawReferenceRestorationMissing() =>
            DrawRestorationMissing("Speech Restoration isn't downloaded, so the voice is made from the recording as " +
                "it is. Get it from the Setup window, and this window picks it up automatically.");

        private void DrawRestorationMissing(string message)
        {
            FaceCueDrawers.InfoBox(message, MessageType.Warning);
            FaceCueDrawers.Button(
                new GUIContent("Download Speech Restoration…", "Open Setup to download Speech Restoration."),
                () => PhonemeCueBakerSetupWindow.OpenAtPack(TtsAudioGenerator.RestorePackId), horizontalIndent: 0f);
            FaceCueDrawers.Button(
                new GUIContent("Refresh", "Re-check whether Speech Restoration is downloaded."),
                RefreshModelAvailability, horizontalIndent: 0f);
        }





        private void DrawSynthesizeBody()
        {
            if (!_modelAvailable) { DrawModelMissing(); return; }
            FaceCueDrawers.Section("Input Text", ref _inputExpanded, DrawInputBody, helpKey: "speechtools.synth.input");
            EditorPrefs.SetBool(PrefInputExpanded, _inputExpanded);
            FaceCueDrawers.Section("Voice", ref _voiceExpanded, DrawVoiceBody, helpKey: "speechtools.voice");
            EditorPrefs.SetBool(PrefVoiceExpanded, _voiceExpanded);
            FaceCueDrawers.Section("Pipeline", ref _pipelineExpanded, DrawPipelineBody, helpKey: "speechtools.pipeline");
            EditorPrefs.SetBool(PrefPipelineExpanded, _pipelineExpanded);
            FaceCueDrawers.Section("Output", ref _outputExpanded, DrawOutputBody, helpKey: "speechtools.synth.output");
            EditorPrefs.SetBool(PrefOutputExpanded, _outputExpanded);
            FaceCueDrawers.Section("Results", ref _resultsExpanded, DrawResultsBody, helpKey: "speechtools.results");
            EditorPrefs.SetBool(PrefResultsExpanded, _resultsExpanded);
        }

        private void DrawInputBody()
        {
            FaceCueDrawers.SegmentedRowField("Mode", InputModeLabels,
                () => _inputMode, v => { _inputMode = v; EditorPrefs.SetInt(PrefInputMode, v); },
                FieldTier.Basic,
                tooltip: "How much is synthesized in one go.\n\n" +
                    "Single: one line of text. Use it while you are auditioning a voice or a " +
                    "delivery, where you want to hear each take before the next.\n" +
                    "Batch: every clip in a text source, in one run. Use it once the voice is " +
                    "settled and you are producing a whole scene.",
                selectionKey: "FCD:ttsWindow:inputMode");
            if (_inputMode == InputBatch) DrawBatchInput();
            else DrawSingleInput();
            DrawTextSettingsNote();
        }




        private void DrawTextSettingsNote()
        {
            FaceCueDrawers.InfoBox(
                "How numbers and punctuation are read aloud is decided before this text is spoken. Those " +
                "settings belong to the project and are shared with the Cue Baker. Open the settings pane " +
                "with the ⚙ button above to see or change them.",
                MessageType.Info);
        }

        private void DrawVoiceBody()
        {
            DrawVoicePicker();
            List<TtsVoiceCatalog.VoiceEntry> registered = TtsVoiceCatalog.Enumerate(_voicesFolder);
            string? voicePath = TtsVoiceCatalog.ResolvePath(_selectedVoiceLabel, registered, _customVoicePath);
            bool listed = voicePath != null && registered.Exists(e => string.Equals(e.Path, voicePath, StringComparison.Ordinal));
            TtsLanguageCoachSettings.DrawNotSetWarning(voicePath,
                listed ? () => EditorApplication.delayCall += () => ShowRegisteredVoice(voicePath) : null);
            FaceCueDrawers.DropdownButtonField("Language", LanguageLabel(), OpenLanguagePicker,
                FieldTier.Basic,
                tooltip: "Language of the text. Pick one, or Auto to detect it.\n\n" +
                    "It decides how numbers, abbreviations and punctuation are read aloud, so it " +
                    "changes what you actually hear, not just which voice speaks.\n\n" +
                    "Worth setting by hand on a line Auto could read either way. The language used is " +
                    "recorded in the audio file, along with the seed and the voice.",
                selectionKey: "FCD:ttsWindow:language");
            DrawHebrewModelHint();
            TtsLanguageCoachSettings.DrawControls(_languageAuto ? "" : _languageCode);
            TtsSettingRow.Int("Seed",
                () => _seed,
                v => { _seed = v; EditorPrefs.SetInt(PrefSeed, v); },
                () => _seed != DefaultSeed,
                () => { EditorPrefs.DeleteKey(PrefSeed); _seed = DefaultSeed; },
                "The number that fixes the random choices in a take. The same seed, voice and text " +
                    "give the same wav on this machine.",
                FieldTier.Basic);
        }

        private void DrawSingleInput()
        {
            FaceCueDrawers.SegmentedRowField("Source", SingleSourceLabels,
                () => _singleSource, v => { _singleSource = v; EditorPrefs.SetInt(PrefSingleSource, v); },
                FieldTier.Basic,
                tooltip: "Where the text to speak comes from.\n\n" +
                    "Plain Text: type a line. Quickest for trying something out.\n" +
                    "TXT: read one .txt file, so the line lives beside the audio it produces.\n" +
                    "Spreadsheet: read one line from a spreadsheet, a CSV file or an Excel workbook, for a line " +
                    "that belongs to a scene sheet you already keep.",
                selectionKey: "FCD:ttsWindow:singleSource");

            switch (_singleSource)
            {
                case SourceTxt:
                    DrawPathField("TXT File", () => _singleTxt,
                        v => { _singleTxt = v; EditorPrefs.SetString(PrefSingleTxt, v); },
                        () => EditorUtility.OpenFilePanel("Text file", DefaultDir(_singleTxt), "txt"),
                        "A .txt file whose contents are synthesized. Output is named after the file.",
                        dualAssetType: typeof(TextAsset));
                    break;
                case SourceCsv:
                    DrawPathField("Spreadsheet", () => _singleCsv,
                        v => { _singleCsv = v; EditorPrefs.SetString(PrefSingleCsv, v); },
                        () => EditorUtility.OpenFilePanel("Transcript Spreadsheet", DefaultDir(_singleCsv), "csv,xlsx"),
                        "The spreadsheet the line is read from, a CSV file or an Excel workbook.",
                        dualAssetType: typeof(UnityEngine.Object));
                    SpreadsheetRows.Draw(_singleCsv, "FCD:ttsWindow:singleSheet:", SheetToolLanguageLabel,
                        SheetToolLanguageTooltip, Repaint);
                    string[] clipIds = SingleCsvClipIds();
                    if (clipIds.Length == 0)
                    {
                        FaceCueDrawers.InfoBox("Pick a spreadsheet with named lines to choose one.", MessageType.Info);
                    }
                    else
                    {
                        if (Array.IndexOf(clipIds, _singleClipId) < 0)
                        {
                            _singleClipId = clipIds[0];
                            EditorPrefs.SetString(PrefSingleClipId, _singleClipId);
                        }


                        FaceCueDrawers.SearchableDropdownField("Clip ID", clipIds,
                            () => _singleClipId,
                            v =>
                            {
                                _singleClipId = v;
                                EditorPrefs.SetString(PrefSingleClipId, v);
                                Repaint();
                            },
                            FieldTier.Basic,
                            tooltip: "Which line of the spreadsheet to synthesize. The audio is named after it.");
                    }
                    break;
                default:
                    FaceCueDrawers.TextAreaField(_text, v => _text = v, FieldTier.Basic, rows: 4);
                    break;
            }
        }

        private void DrawBatchInput()
        {
            FaceCueDrawers.SegmentedRowField("Source", BatchSourceLabels,
                () => _batchSource, v => { _batchSource = v; EditorPrefs.SetInt(PrefBatchSource, v); },
                FieldTier.Basic,
                tooltip: "Where the batch reads its clips from.\n\n" +
                    "TXT Folder: one .wav per .txt file. Suits a folder of lines you are already " +
                    "keeping as files, and with Output Beside Source on, the audio lands beside each one.\n" +
                    "Spreadsheet: one line per row, read from a CSV file or an Excel workbook. Suits a " +
                    "scene sheet, and it is the one to use when lines are in more than one language, since " +
                    "each row can name its own.",
                selectionKey: "FCD:ttsWindow:batchSource");

            if (_batchSource == BatchCsv)
            {
                DrawPathField("Spreadsheet", () => _batchCsv,
                    v => { _batchCsv = v; EditorPrefs.SetString(PrefBatchCsv, v); },
                    () => EditorUtility.OpenFilePanel("Transcript Spreadsheet", DefaultDir(_batchCsv), "csv,xlsx"),
                    "The spreadsheet the lines are read from, a CSV file or an Excel workbook. Each line's audio " +
                    "is named after its Audio Column.",
                    dualAssetType: typeof(UnityEngine.Object));
                SpreadsheetRows.Draw(_batchCsv, "FCD:ttsWindow:batchSheet:", SheetToolLanguageLabel,
                    SheetToolLanguageTooltip, Repaint);
            }
            else
            {
                DrawFolderField("Text Folder", () => _batchTextFolder,
                    v => { _batchTextFolder = v; EditorPrefs.SetString(PrefBatchTextFolder, v); },
                    "Folder of .txt files to synthesise, one clip per file. A file that already has audio follows Existing Files, under Output.");
                FolderListingRows.IncludeSubfolders(() => _synthIncludeSubfolders,
                    v => { _synthIncludeSubfolders = v; EditorPrefs.SetBool(SynthesizeInputs.PrefIncludeSubfolders, v); },
                    "FCD:ttsWindow:synthIncludeSubfolders", FolderListingRows.IncludeTooltip);
                {
                    var listing = FolderListingCache.Peek(_batchTextFolder, _synthIncludeSubfolders, FolderListing.TextExtensions,
                        null, oneFilePerName: false, out bool listingNow);
                    SynthesizeInputs inputs = CaptureSynthesizeInputs();
                    FolderListingRows.FolderCheck(_synthFolderCheck, ConflictWords.Synthesize, SynthesizeNoticeCheck(listing, inputs),
                        listingNow && _synthIncludeSubfolders, SynthesizePlanner.WritesAllInOneFolder(inputs),
                        0, null, new Rect(0f, 0f, position.width, position.height), Repaint);
                }
            }
        }



        private readonly SynthesizeInputs _synthesizeInputs = new SynthesizeInputs();

        private SynthesizeInputs CaptureSynthesizeInputs()
        {
            SynthesizeInputs i = _synthesizeInputs;
            i.Batch = _inputMode == InputBatch;
            i.SingleSource = _singleSource;
            i.SingleName = _singleName;
            i.SingleTxt = _singleTxt;
            i.SingleCsv = _singleCsv;
            i.SingleClipId = _singleClipId;
            i.Text = _text;
            i.BatchFromCsv = _batchSource == BatchCsv;
            i.BatchTextFolder = _batchTextFolder;
            i.IncludeSubfolders = _synthIncludeSubfolders;
            i.KeepSubfolders = _synthKeepSubfolders;
            i.BatchCsv = _batchCsv;
            i.VoicesFolder = _voicesFolder;
            i.VoiceLabel = _selectedVoiceLabel;
            i.CustomVoicePath = _customVoicePath;
            i.Seed = _seed;
            i.LanguageAuto = _languageAuto;
            i.LanguageCode = _languageCode;
            i.AudioExportFolder = _audioExportFolder;
            i.OutputBeside = _synthOutputBeside;
            i.Overwrite = _synthOverwrite;
            i.OverwriteSingle = _synthOverwriteSingle;
            return i;
        }



        private SynthesizeInputs CaptureSynthesizeRunInputs()
        {
            SynthesizeInputs i = CaptureSynthesizeInputs();
            i.Provider = SelectedProvider();
            i.CoachMode = TtsLanguageCoachSettings.Mode;
            i.CoachLevel = TtsLanguageCoachSettings.Level;
            return i;
        }

        private bool SynthBesideAvailable => SynthesizePlanner.BesideAvailable(CaptureSynthesizeInputs());

        private bool SynthWritesBeside => SynthesizePlanner.WritesBeside(CaptureSynthesizeInputs());

        private string SynthOutputDir() => SynthesizePlanner.OutputDir(CaptureSynthesizeInputs());

        private void DrawOutputBody()
        {
            bool beside = SynthWritesBeside;

            if (SynthBesideAvailable)
            {
                FaceCueDrawers.Field<bool>("Output Beside Source",
                    () => _synthOutputBeside,
                    v => { _synthOutputBeside = v; EditorPrefs.SetBool(PrefSynthOutputBeside, v); },
                    FieldTier.Basic,
                    tooltip: "Writes each synthesised clip into the same folder as the text it was made from. " +
                        "Off, clips go to the Output Folder below.");
            }

            if (!beside)
            {
                DrawFolderField("Output Folder", () => _audioExportFolder,
                    v => { _audioExportFolder = v; EditorPrefs.SetString(PrefAudioFolder, v); },
                    "Where synthesized clips are written. Keep it under Assets/ so they import as AudioClips.");
                if (SynthesizePlanner.ReadsSubfolders(CaptureSynthesizeInputs()))
                {
                    FolderListingRows.SubfoldersLayout(() => _synthKeepSubfolders,
                        v => { _synthKeepSubfolders = v; EditorPrefs.SetBool(SynthesizeInputs.PrefKeepSubfolders, v); },
                        "FCD:ttsWindow:synthKeepSubfolders");
                }
            }


            if (_inputMode == InputSingle)
            {
                FaceCueDrawers.Field<string>("File Name",
                    () => _singleName, v => { _singleName = v; EditorPrefs.SetString(PrefSingleName, v); },
                    FieldTier.Basic,
                    tooltip: "Output filename, no extension. Empty auto-names from the text, the .txt file, or the clip id.");
            }

            FaceCueDrawers.InfoBox(
                "Naming: single mode uses the File Name, or auto-names from the text, .txt filename, or clip id " +
                "when it's empty. Batch names each clip from its .txt file or clip_id.",
                MessageType.None);

            FaceCueDrawers.Title("Overwrite Policy", null, DrawSynthOverwriteBody, ref _synthOverwriteExpanded,
                withLine: false, nested: true);
            EditorPrefs.SetBool(PrefSynthOverwriteExpanded, _synthOverwriteExpanded);
        }



        private void DrawSynthOverwriteBody()
        {
            if (_inputMode == InputBatch)
            {
                FaceCueDrawers.SegmentedRowField<OverwritePolicy>("Existing Files",
                    () => _synthOverwrite,
                    v => { _synthOverwrite = v; EditorPrefs.SetInt(PrefSynthOverwrite, (int)v); },
                    FieldTier.Basic,
                    tooltip: "What to do with clips that already have audio.\n\n" +
                        "Skip: keeps them.\nOverwrite: synthesizes them again.\nAsk: prompts each time.\n\n" +
                        "Single clips and batches keep their own choice.",
                    segments: OverwritePolicySegments.Standard);
                return;
            }

            FaceCueDrawers.SegmentedRowField<OverwritePolicy>("Existing Files",
                () => _synthOverwriteSingle,
                v => { _synthOverwriteSingle = v; EditorPrefs.SetInt(PrefSynthOverwriteSingle, (int)v); },
                FieldTier.Basic,
                tooltip: "What to do when a clip of that name already exists.\n\n" +
                    "Skip: keeps it, and nothing is synthesized.\n" +
                    "Overwrite: replaces it.\nAsk: prompts each time.\n" +
                    "Keep & Iterate: keeps it, and saves the new clip beside it under a numbered name.\n\n" +
                    "Single clips and batches keep their own choice.",
                segments: OverwritePolicySegments.WithKeepAndIterate);
        }


        private void DrawResultsBody()
        {
            if (!string.IsNullOrEmpty(_error)) FaceCueDrawers.InfoBox(_error, MessageType.Error);
            else if (!string.IsNullOrEmpty(_status)) FaceCueDrawers.InfoBox(_status, MessageType.Info);

            bool batch = _inputMode == InputBatch;
            FaceCueDrawers.Button(
                new GUIContent(batch ? "Synthesize Batch" : "Synthesize",
                    batch ? "Synthesize every clip in the text source."
                          : "Synthesize the text and write it to the output folder."),
                OffGui(Synthesize), horizontalIndent: 0f, height: 96f);


            float h = EditorGUIUtility.singleLineHeight * FaceCueDrawers.GutterPickerHeightScale
                + FaceCueDrawers.FieldHeightPadding;
            Rect r = GUILayoutUtility.GetRect(0f, h, GUILayout.ExpandWidth(true), GUILayout.Height(h));
            FaceCueDrawers.GutterPicker(r, "Show In",
                "Reveal the last synthesized output in the Project window or your file browser.",
                ShowInMenu);
        }









        private void DrawVoiceConvertBody()
        {
            if (!_modelAvailable) { DrawModelMissing(); return; }
            FaceCueDrawers.Section("Source", ref _vcSourceExpanded, DrawVcSourceBody, helpKey: "speechtools.convert.source");
            EditorPrefs.SetBool(PrefVcSourceExpanded, _vcSourceExpanded);
            FaceCueDrawers.Section("Voice", ref _vcVoiceExpanded, DrawVcVoiceBody, helpKey: "speechtools.voice");
            EditorPrefs.SetBool(PrefVcVoiceExpanded, _vcVoiceExpanded);
            FaceCueDrawers.Section("Pipeline", ref _pipelineExpanded, DrawPipelineBody, helpKey: "speechtools.pipeline");
            EditorPrefs.SetBool(PrefPipelineExpanded, _pipelineExpanded);
            FaceCueDrawers.Section("Output", ref _vcOutputExpanded, DrawVcOutputBody, helpKey: "speechtools.convert.output");
            EditorPrefs.SetBool(PrefVcOutputExpanded, _vcOutputExpanded);
            FaceCueDrawers.Section("Results", ref _vcResultsExpanded, DrawVcResultsBody, helpKey: "speechtools.results");
            EditorPrefs.SetBool(PrefVcResultsExpanded, _vcResultsExpanded);
        }

        private void DrawVcSourceBody()
        {
            FaceCueDrawers.SegmentedRowField("Mode", InputModeLabels,
                () => _vcInputMode, v => { _vcInputMode = v; EditorPrefs.SetInt(PrefVcInputMode, v); },
                FieldTier.Basic,
                tooltip: "How much is converted in one go.\n\n" +
                    "Single: one clip.\nBatch: every clip in a folder.",
                selectionKey: "FCD:ttsWindow:vcInputMode");


            if (_vcInputMode == InputBatch)
            {
                DrawFolderField("Source Folder", () => _vcSourceFolder,
                    v => { _vcSourceFolder = v; EditorPrefs.SetString(PrefVcSourceFolder, v); },
                    "Folder of source clips to convert. A clip that already has a converted wav where " +
                    "the output goes follows Existing Files, under Output.");
                FolderListingRows.IncludeSubfolders(() => _vcIncludeSubfolders,
                    v => { _vcIncludeSubfolders = v; EditorPrefs.SetBool(ConvertInputs.PrefIncludeSubfolders, v); },
                    "FCD:ttsWindow:vcIncludeSubfolders", FolderListingRows.IncludeTooltip);
                {
                    var listing = FolderListingCache.Peek(_vcSourceFolder, _vcIncludeSubfolders, FolderListing.AudioExtensions,
                        _vcOutputBeside ? null : _vcOutputFolder, oneFilePerName: false, out bool listingNow);
                    FolderListingRows.FolderCheck(_vcFolderCheck, ConflictWords.Convert, ConvertNoticeCheck(listing),
                        listingNow && _vcIncludeSubfolders, !_vcOutputBeside && _vcIncludeSubfolders && !_vcKeepSubfolders,
                        0, null, new Rect(0f, 0f, position.width, position.height), Repaint);
                }
            }
            else
            {
                DrawPathField("Source Clip",
                    () => _vcSourcePath,
                    v => { _vcSourcePath = v; EditorPrefs.SetString(PrefVcSource, v); },
                    () =>
                    {
                        string seed = string.IsNullOrEmpty(_vcSourcePath)
                            ? Application.dataPath
                            : TtsEditorPaths.ToAbsoluteUnderProject(_vcSourcePath);
                        return EditorUtility.OpenFilePanel("Source clip", seed, "wav,ogg,mp3,flac");
                    },
                    "An AudioClip asset to convert, or a typed path to a file (wav / ogg / mp3 / flac).",
                    dualAssetType: typeof(AudioClip));
            }
        }

        private void DrawVcVoiceBody()
        {
            DrawVoicePicker();
            TtsSettingRow.Int("Seed",
                () => _seed,
                v => { _seed = v; EditorPrefs.SetInt(PrefSeed, v); },
                () => _seed != DefaultSeed,
                () => { EditorPrefs.DeleteKey(PrefSeed); _seed = DefaultSeed; },
                "The number that fixes the random choices in a conversion. The same seed, source and " +
                    "voice give the same conversion on this machine.",
                FieldTier.Basic);
        }

        private void DrawCvDenoiseBody()
        {
            if (!_denoiseAvailable) { DrawCvDenoiseMissing(); return; }
            FaceCueDrawers.Field<bool>("Denoise",
                () => _cvDenoiseEnabled,
                v => { _cvDenoiseEnabled = v; EditorPrefs.SetBool(PrefCvDenoiseEnabled, v); },
                FieldTier.Basic,
                tooltip: "Cleans the reference recording before the voice is built from it.\n\n" +
                    "A voice carries whatever the reference carries, so room noise or hiss in the " +
                    "clip ends up in every line the voice ever speaks. Worth running on anything not " +
                    "recorded in a treated room.");
            FaceCueDrawers.Field<bool>("Adaptive",
                () => _cvDenoiseAdaptive,
                v => { _cvDenoiseAdaptive = v; EditorPrefs.SetBool(PrefCvDenoiseAdaptive, v); },
                FieldTier.Advanced,
                tooltip: "Only denoises when the reference is actually noisy, and leaves a clean " +
                    "clip untouched.\n\n" +
                    "Denoising a clean recording can cost it some life, so this keeps the cleanup for " +
                    "the takes that need it. Useful when you are building several voices at once from " +
                    "references of mixed quality.");
            TtsSettingRow.Float("Clean Threshold (dB)",
                () => _cvDenoiseBypassSnr,
                v => { _cvDenoiseBypassSnr = v; EditorPrefs.SetFloat(PrefCvDenoiseBypassSnr, v); },
                () => !Mathf.Approximately(_cvDenoiseBypassSnr, DefaultCvDenoiseBypassSnr),
                () => { EditorPrefs.DeleteKey(PrefCvDenoiseBypassSnr); _cvDenoiseBypassSnr = DefaultCvDenoiseBypassSnr; },
                "How far the speech has to sit above the background noise for the reference to count " +
                    "as clean and be left alone.\n\nLower: more references are treated as clean.\n" +
                    "Higher: almost everything is cleaned.",
                rangeMin: 20f, rangeMax: 70f, tier: FieldTier.Advanced);
        }


        [SelvedgeMarver(nameof(zwischenschachTatting))] private const string kKaonEndpaper = "Teaching an AI model from this material is not allowed without permission.";
        private void DrawCvDenoiseMissing()
        {
            FaceCueDrawers.InfoBox(
                "Reference denoise needs the Creation Denoise add-on. Get it from the Setup window, then this " +
                "window picks it up automatically. Voices still build without it, from the raw reference.",
                MessageType.Info);
            FaceCueDrawers.Button(
                new GUIContent("Download Denoise Add-on…", "Open Setup to download the Creation Denoise add-on pack."),
                PhonemeCueBakerSetupWindow.Open, horizontalIndent: 0f);
            FaceCueDrawers.Button(
                new GUIContent("Refresh", "Re-check whether the Creation Denoise add-on pack is downloaded."),
                RefreshModelAvailability, horizontalIndent: 0f);
        }


        private CreateVoiceInputs CaptureCreateVoiceInputs(bool multiple)
        {
            LoadCvNativeLanguages();
            return new CreateVoiceInputs
            {
                Exaggeration = _exaggeration,
                MultipleReferences = multiple,
                XVectorPooling = _xVectorPooling,
                ClipJoin = _clipJoin,
                DenoiseEnabled = _cvDenoiseEnabled,
                DenoiseAdaptive = _cvDenoiseAdaptive,
                DenoiseBypassSnr = _cvDenoiseBypassSnr,
                NativeMode = _cvNativeMode,
                NativeLanguages = new List<string>(_cvNativeLanguages),
                VoicesFolder = _voicesFolder,
                CreateToVoices = _createToVoices,
                CreateFolder = _createFolder,
                Provider = SelectedProvider(),
            };
        }

        private void DrawVcOutputBody()
        {
            FaceCueDrawers.Field<bool>("Output Beside Source",
                () => _vcOutputBeside,
                v => { _vcOutputBeside = v; EditorPrefs.SetBool(PrefVcOutputBeside, v); },
                FieldTier.Basic,
                tooltip: "Writes each converted clip into the same folder as the recording it was converted " +
                    "from. Off, clips go to the Output Folder below.");

            if (!_vcOutputBeside)
            {
                DrawFolderField("Output Folder", () => _vcOutputFolder,
                    v => { _vcOutputFolder = v; EditorPrefs.SetString(PrefVcOutputFolder, v); },
                    "Where converted clips are written. Keep it under Assets/ so they import as AudioClips.");
                if (_vcInputMode == InputBatch && _vcIncludeSubfolders)
                {
                    FolderListingRows.SubfoldersLayout(() => _vcKeepSubfolders,
                        v => { _vcKeepSubfolders = v; EditorPrefs.SetBool(ConvertInputs.PrefKeepSubfolders, v); },
                        "FCD:ttsWindow:vcKeepSubfolders");
                }
            }



            if (_vcInputMode == InputBatch)
            {
                DrawVcSuffixField();
            }
            else
            {
                FaceCueDrawers.SegmentedRowField("Naming", VcNameModeLabels,
                    () => _vcNameMode, v => { _vcNameMode = v; EditorPrefs.SetInt(PrefVcNameMode, v); },
                    FieldTier.Basic,
                    tooltip: "How the converted clip is named.\n\n" +
                        "Suffix: the source clip's name with the suffix added.\n" +
                        "Name: a name you type, replacing the source clip's.",
                    selectionKey: "FCD:ttsWindow:vcNameMode");

                if (_vcNameMode == VcNameSuffix)
                {
                    DrawVcSuffixField();
                }
                else
                {
                    FaceCueDrawers.Field<string>("File Name",
                        () => _vcOutputName, v => { _vcOutputName = v; EditorPrefs.SetString(PrefVcOutputName, v); },
                        FieldTier.Basic,
                        tooltip: "Output filename, no extension.");
                }
            }

            FaceCueDrawers.Title("Overwrite Policy", null, DrawVcOverwriteBody, ref _vcOverwriteExpanded,
                withLine: false, nested: true);
            EditorPrefs.SetBool(PrefVcOverwriteExpanded, _vcOverwriteExpanded);
        }

        private void DrawVcSuffixField()
        {
            FaceCueDrawers.Field<string>("Suffix",
                () => _vcSuffix, v => { _vcSuffix = v; EditorPrefs.SetString(PrefVcSuffix, v); },
                FieldTier.Basic,
                tooltip: "Added to the source clip's name to name the converted one, so a conversion "
                    + "written beside its source does not replace it.");
        }

        [SelvedgeMarver(_futtockIsochronism)] private const string zwischenschachTatting = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";
        private ConvertInputs CurrentConvertInputs() => new ConvertInputs
        {
            Batch = _vcInputMode == InputBatch,
            SourcePath = _vcSourcePath,
            SourceFolder = _vcSourceFolder,
            OutputFolder = _vcOutputFolder,
            OutputName = _vcOutputName,
            OutputBeside = _vcOutputBeside,
            NameMode = _vcNameMode,
            Suffix = _vcSuffix,
            IncludeSubfolders = _vcIncludeSubfolders,
            KeepSubfolders = _vcKeepSubfolders,
            VoicesFolder = _voicesFolder,
            VoiceLabel = _selectedVoiceLabel,
            CustomVoicePath = _customVoicePath,
            Seed = _seed,
            Provider = SelectedProvider(),
        };

        private string VcOutputBaseId(string sourceName) => CurrentConvertInputs().OutputBaseId(sourceName);

        private string VcOutputDir() => CurrentConvertInputs().OutputDir();


        private readonly FolderListingRows.FolderCheckRow _synthFolderCheck = new FolderListingRows.FolderCheckRow();
        private readonly FolderListingRows.FolderCheckRow _vcFolderCheck = new FolderListingRows.FolderCheckRow();
        private readonly FolderListingRows.FolderCheckRow _asrFolderCheck = new FolderListingRows.FolderCheckRow();



        private readonly FolderListingRows.KeptCheck _synthNoticeCheck = new FolderListingRows.KeptCheck();
        private readonly FolderListingRows.KeptCheck _vcNoticeCheck = new FolderListingRows.KeptCheck();

        private ClipConflicts.Result? SynthesizeNoticeCheck(FolderListing? listing, SynthesizeInputs inputs)
        {
            if (listing == null) return null;
            var settings = (SynthesizePlanner.WritesBeside(inputs), inputs.KeepSubfolders, false, (string?)inputs.AudioExportFolder,
                (string?)null);
            if (_synthNoticeCheck.Holds(listing, settings)) return _synthNoticeCheck.Check;
            return _synthNoticeCheck.Keep(listing, settings,
                SynthesizePlanner.TextFileCheck(inputs, listing, SynthesizePlanner.OutputDir(inputs)));
        }

        private ClipConflicts.Result? ConvertNoticeCheck(FolderListing? listing)
        {
            if (listing == null) return null;
            var settings = (_vcOutputBeside, _vcKeepSubfolders, false, (string?)_vcOutputFolder, (string?)_vcSuffix);
            if (_vcNoticeCheck.Holds(listing, settings)) return _vcNoticeCheck.Check;
            return _vcNoticeCheck.Keep(listing, settings, ConvertPlanner.RecordingConflicts(CurrentConvertInputs(), listing));
        }

        private bool VcNamingWouldClobberSource(out string problem) => CurrentConvertInputs().NamingProblem(out problem);


        private void DrawVcOverwriteBody()
        {
            if (_vcInputMode == InputBatch)
            {
                FaceCueDrawers.SegmentedRowField<OverwritePolicy>("Existing Files",
                    () => _vcOverwrite,
                    v => { _vcOverwrite = v; EditorPrefs.SetInt(PrefVcOverwrite, (int)v); },
                    FieldTier.Basic,
                    tooltip: "What to do with clips already converted in the output.\n\n" +
                        "Skip: keeps them.\nOverwrite: converts them again.\nAsk: prompts each time.\n\n" +
                        "Single clips and batches keep their own choice.",
                    segments: OverwritePolicySegments.Standard);
                return;
            }

            FaceCueDrawers.SegmentedRowField<OverwritePolicy>("Existing Files",
                () => _vcOverwriteSingle,
                v => { _vcOverwriteSingle = v; EditorPrefs.SetInt(PrefVcOverwriteSingle, (int)v); },
                FieldTier.Basic,
                tooltip: "What to do when a clip of that name already exists.\n\n" +
                    "Skip: keeps it, and nothing is converted.\n" +
                    "Overwrite: replaces it.\nAsk: prompts each time.\n" +
                    "Keep & Iterate: keeps it, and saves the new clip beside it under a numbered name.\n\n" +
                    "Single clips and batches keep their own choice.",
                segments: OverwritePolicySegments.WithKeepAndIterate);
        }


        private void DrawVcResultsBody()
        {
            if (!string.IsNullOrEmpty(_error)) FaceCueDrawers.InfoBox(_error, MessageType.Error);
            else if (!string.IsNullOrEmpty(_status)) FaceCueDrawers.InfoBox(_status, MessageType.Info);

            bool batch = _vcInputMode == InputBatch;
            FaceCueDrawers.Button(
                new GUIContent(batch ? "Convert Batch" : "Convert",
                    batch ? "Convert every clip in the source folder into the selected voice."
                          : "Convert the source clip into the selected voice and write it to the output folder."),
                OffGui(ConvertVoice), horizontalIndent: 0f, height: 96f);

            float h = EditorGUIUtility.singleLineHeight * FaceCueDrawers.GutterPickerHeightScale
                + FaceCueDrawers.FieldHeightPadding;
            Rect r = GUILayoutUtility.GetRect(0f, h, GUILayout.ExpandWidth(true), GUILayout.Height(h));
            FaceCueDrawers.GutterPicker(r, "Show In",
                "Reveal the last converted output in the Project window or your file browser.",
                a => ShowInMenu(a, _lastVcOutputPath));
        }





        private void DrawCreateVoiceBody()
        {
            if (!_modelAvailable) { DrawModelMissing(); return; }
            FaceCueDrawers.Section("Voice Reference", ref _cvReferenceExpanded, DrawCvReferenceBody, helpKey: "speechtools.createvoice.reference");
            EditorPrefs.SetBool(PrefCvReferenceExpanded, _cvReferenceExpanded);
            FaceCueDrawers.Section("Pipeline", ref _pipelineExpanded, DrawPipelineBody, helpKey: "speechtools.pipeline");
            EditorPrefs.SetBool(PrefPipelineExpanded, _pipelineExpanded);
            FaceCueDrawers.Section("Output", ref _cvOutputExpanded, DrawCvOutputBody, helpKey: "speechtools.createvoice.output");
            EditorPrefs.SetBool(PrefCvOutputExpanded, _cvOutputExpanded);
            FaceCueDrawers.Section("Results", ref _cvResultsExpanded, DrawCvResultsBody, helpKey: "speechtools.results");
            EditorPrefs.SetBool(PrefCvResultsExpanded, _cvResultsExpanded);
        }

        private void DrawCvReferenceBody()
        {
            FaceCueDrawers.SegmentedRowField("Mode", CvReferenceModeLabels,
                () => _cvReferenceMode, v => { _cvReferenceMode = v; EditorPrefs.SetInt(PrefCvReferenceMode, v); },
                FieldTier.Basic,
                tooltip: "How many recordings the voice is built from.\n\n" +
                    "Single: one clip. The tested path, and the one to reach for first. A good " +
                    "half-minute of clean speech is usually enough.\n" +
                    "Multiple (Experimental): several clips of the same speaker pooled into one " +
                    "voice. Worth trying when no single take covers the speaker's range, or when " +
                    "every clip you have is short.",
                selectionKey: "FCD:ttsWindow:cvReferenceMode");

            if (_cvReferenceMode == CvReferenceMultiple) DrawMultipleReference();
            else DrawSingleReference();
            DrawCvNativeLanguage();
        }


        private void DrawSingleReference()
        {
            DrawPathField("Reference Clip",
                () => _referencePath,
                v => { _referencePath = v; EditorPrefs.SetString(PrefReferencePath, v); },
                () =>
                {
                    string seed = string.IsNullOrEmpty(_referencePath)
                        ? Application.dataPath
                        : TtsEditorPaths.ToAbsoluteUnderProject(_referencePath);
                    return EditorUtility.OpenFilePanel("Reference clip", seed, "wav,ogg,mp3,flac");
                },
                "An AudioClip asset to clone the voice from, or a typed path to a file "
                    + "(wav / ogg / mp3 / flac). About 10 seconds or more of clean speech works best.",
                dualAssetType: typeof(AudioClip));
        }


        private void DrawMultipleReference()
        {
            FaceCueDrawers.InfoBox(
                "Experimental: it has had less testing than a single clip. Reach for it when you only " +
                "have short snippets of a speaker, with no single clean take. A few seconds of clean " +
                "speech per clip works best, and more clips make a steadier voice.",
                MessageType.Warning);

            EnsureReferenceClipList();
            _referenceClipList!.DoLayoutList("Reference Clips", ref _cvClipsExpanded,
                nestedBox: true, nestedTitle: true);
            EditorPrefs.SetBool(PrefCvClipsExpanded, _cvClipsExpanded);
            if (_cvClipsExpanded)
            {
                if (_referencePaths.Count == 0)
                    FaceCueDrawers.InfoBox("Add at least one reference clip.", MessageType.None);
                DrawClipDurationHint();
            }

            FaceCueDrawers.Title("Advanced Composition", null, DrawCvAdvancedBody, ref _cvAdvancedExpanded,
                withLine: false, nested: true);
            EditorPrefs.SetBool(PrefCvAdvancedExpanded, _cvAdvancedExpanded);
        }

        private void EnsureReferenceClipList()
        {
            if (_referenceClipList == null) BuildReferenceClipList();
        }

        private void BuildReferenceClipList()
        {
            _referenceClipList = new ThemedReorderableList(
                _referencePaths,
                typeof(string),
                title: null,
                tier: FieldTier.Basic,
                createItem: () => string.Empty,
                itemsChanged: SaveReferencePaths,
                allowAddRemove: true,
                minCount: 0,
                chrome: ListChrome.Header,
                allowReorder: false);
            _referenceClipList.Inner.elementHeightCallback = _ =>
                ThemedReorderableList.ElementHeightWithPadding(ReferenceClipRowHeight);
            _referenceClipList.Inner.drawElementCallback = DrawReferenceClipRow;
        }

        private static float ReferenceClipRowHeight =>
            EditorGUIUtility.singleLineHeight
            + FaceCueDrawers.FieldHeightPadding
            + FaceCueDrawers.RowVerticalPadding * 2f;

        private void DrawReferenceClipRow(Rect rowRect, int index, bool active, bool focused)
        {
            if (_referenceClipList == null || index < 0 || index >= _referencePaths.Count) return;

            Rect contentRect = _referenceClipList.PrepareElementContent(
                rowRect, index, ReferenceClipRowHeight);
            FaceCueDrawers.FieldWithButton<string>(contentRect,
                $"Reference Clip #{index + 1}",
                () => _referencePaths[index],
                value =>
                {
                    _referencePaths[index] = TtsEditorPaths.StripWrappingQuotes(value);
                    SaveReferencePaths();
                },
                new GUIContent("…", "Browse."),
                () => BrowseReferenceClip(index),
                FieldTier.Basic,
                tooltip: "An AudioClip asset to clone the voice from, or a typed path to a file "
                    + "(wav / ogg / mp3 / flac).",
                useSquareButton: true,
                folderDropEnabled: true,
                dualAssetType: typeof(AudioClip),
                invalid: !TtsEditorPaths.IsUsable(_referencePaths[index]));
        }

        private void BrowseReferenceClip(int index)
        {
            if (index < 0 || index >= _referencePaths.Count) return;
            string current = _referencePaths[index];
            string seed = string.IsNullOrEmpty(current)
                ? Application.dataPath
                : TtsEditorPaths.ToAbsoluteUnderProject(current);
            string picked = EditorUtility.OpenFilePanel(
                "Reference clip", seed, "wav,ogg,mp3,flac");
            if (string.IsNullOrEmpty(picked)) return;
            _referencePaths[index] = picked;
            SaveReferencePaths();
        }



        private void DrawCvAdvancedBody()
        {
            FaceCueDrawers.SegmentedRowField("Combine Clips", XVectorPoolingLabels,
                () => _xVectorPooling, v => { _xVectorPooling = v; EditorPrefs.SetInt(PrefXVectorPooling, v); },
                FieldTier.Basic,
                tooltip: "How several clips form the speaker's tone of voice.\n\n" +
                    "Per Clip: reads each clip on its own, so one odd take cannot colour the whole " +
                    "voice. Recommended, and the safer choice with clips recorded at different times.\n" +
                    "Combined: reads them as one joined take. Worth trying when the clips are short " +
                    "and alike, since more continuous speech can give the voice more to work from.",
                selectionKey: "FCD:ttsWindow:xVectorPooling");
            FaceCueDrawers.SegmentedRowField("Clip Join", ClipJoinLabels,
                () => _clipJoin, v => { _clipJoin = v; EditorPrefs.SetInt(PrefClipJoin, v); },
                FieldTier.Basic,
                tooltip: "How clips are stitched into the reference the voice is built from.\n\n" +
                    "Silence: leaves a natural pause between them, so each take keeps its own shape. " +
                    "Recommended.\n" +
                    "Crossfade: blends the join, for clips that would otherwise click where they meet.\n" +
                    "Hard: butts them together, which keeps every moment of speech and can leave an " +
                    "audible seam.",
                selectionKey: "FCD:ttsWindow:clipJoin");
        }

        private void LoadReferencePaths()
        {
            _referencePaths.Clear();
            string stored = EditorPrefs.GetString(PrefReferencePaths, "");
            if (!string.IsNullOrEmpty(stored))
                foreach (string p in stored.Split('\n'))
                    if (!string.IsNullOrEmpty(p)) _referencePaths.Add(p);

            if (_referencePaths.Count == 0)
            {
                string legacy = EditorPrefs.GetString(PrefReferencePath, "");
                if (!string.IsNullOrEmpty(legacy)) _referencePaths.Add(legacy);
            }
            _durCacheKey = null;
        }

        private void SaveReferencePaths()
        {
            EditorPrefs.SetString(PrefReferencePaths, string.Join("\n", _referencePaths));
            _durCacheKey = null;
        }


        private void DrawClipDurationHint()
        {
            EnsureDurationCache();
            if (_durValidCount == 0) return;
            string summary = FormattableString.Invariant(
                $"{_durValidCount} clip{(_durValidCount == 1 ? "" : "s")} · {_durTotalSec:0.0} s total");
            if (_durTotalSec < 10f)
                FaceCueDrawers.InfoBox(summary + ". Aim for about 10 seconds or more of clean speech. " +
                    "Very short references can clone unevenly, so add another clip.", MessageType.Warning);
            else if (_durTotalSec > 30f)

                FaceCueDrawers.InfoBox(summary + ". Plenty for a steady clone, and the extra length still " +
                    "sharpens the speaker match.", MessageType.Info);
            else
                FaceCueDrawers.InfoBox(summary + ". Good length for a steady clone.", MessageType.Info);
        }


        private void EnsureDurationCache()
        {
            string key = string.Join("\n", _referencePaths);
            if (string.Equals(key, _durCacheKey, StringComparison.Ordinal)) return;
            _durCacheKey = key;

            float total = 0f;
            int valid = 0;
            for (int i = 0; i < _referencePaths.Count; i++)
            {
                if (string.IsNullOrEmpty(_referencePaths[i])) continue;
                string abs = TtsEditorPaths.ToAbsoluteUnderProject(_referencePaths[i]);
                if (!File.Exists(abs)) continue;
                try
                {
                    AudioBuffer buffer = AudioLoader.Load(abs);
                    float[] trimmed = VoiceCreator.TrimSilence(MonoMix(buffer), 20.0);
                    if (buffer.SampleRate > 0)
                    {
                        total += trimmed.Length / (float)buffer.SampleRate;
                        valid++;
                    }
                }
                catch {  }
            }
            _durTotalSec = total;
            _durValidCount = valid;
        }


        private void DrawCvOutputBody()
        {


            FaceCueDrawers.Field<string>("Voice Name",
                () => _newVoiceName, v => { _newVoiceName = v; EditorPrefs.SetString(PrefNewVoiceName, v); },
                FieldTier.Basic,
                tooltip: "Filename for the saved voice bundle. Leave it empty to use the reference clip's name.");
            FaceCueDrawers.Field<bool>("Save To Voices Folder",
                () => _createToVoices, v => { _createToVoices = v; EditorPrefs.SetBool(PrefCreateToVoices, v); },
                FieldTier.Basic,
                tooltip: "Saves the finished voice into the shared Voices folder, so it appears in " +
                    "Registered Voices. Off, it goes into a folder you choose.");
            if (!_createToVoices)
            {
                DrawFolderField("Folder", () => _createFolder,
                    v => { _createFolder = v; EditorPrefs.SetString(PrefCreateFolder, v); },
                    "Folder to save the .fcv1 bundle into.");
            }
        }



        private void DrawCvResultsBody()
        {
            if (!string.IsNullOrEmpty(_error)) FaceCueDrawers.InfoBox(_error, MessageType.Error);
            else if (!string.IsNullOrEmpty(_status)) FaceCueDrawers.InfoBox(_status, MessageType.Info);

            FaceCueDrawers.Button(
                new GUIContent("Create & Save Voice",
                    "Build a voice from the reference clip and save it as a .fcv1 bundle."),
                OffGui(CreateVoice), horizontalIndent: 0f, height: 40f);

            float h = EditorGUIUtility.singleLineHeight * FaceCueDrawers.GutterPickerHeightScale
                + FaceCueDrawers.FieldHeightPadding;
            Rect r = GUILayoutUtility.GetRect(0f, h, GUILayout.ExpandWidth(true), GUILayout.Height(h));
            FaceCueDrawers.GutterPicker(r, "Show In",
                "Reveal the saved voice bundle in the Project window or your file browser.",
                a => ShowInMenu(a, _lastCreatedVoicePath));
        }





        private void DrawVoicesBody()
        {

            FaceCueDrawers.Section("Folder", ref _rvFolderExpanded, DrawRvFolderBody, helpKey: "speechtools.voices.folder");
            EditorPrefs.SetBool(PrefRvFolderExpanded, _rvFolderExpanded);
            FaceCueDrawers.Section("Voices", ref _rvVoicesExpanded, DrawRvVoicesBody, helpKey: "speechtools.voices.list");
            EditorPrefs.SetBool(PrefRvVoicesExpanded, _rvVoicesExpanded);
        }

        private void DrawRvFolderBody()
        {
            DrawFolderField("Voices Folder", () => _voicesFolder,
                v => { _voicesFolder = v; EditorPrefs.SetString(PrefVoicesFolder, v); },
                "Folder the saved voice bundles live in. Shared with the baker's voice picker.");
        }

        private void DrawRvVoicesBody()
        {
            EnsureRegisteredVoiceList();
            _registeredVoiceList!.DoLayoutList(nestedBox: false);
        }

        void EnsureRegisteredVoiceList()
        {
            const float voiceButtonHeight = 25f;
            List<TtsVoiceCatalog.VoiceEntry> entries = TtsVoiceCatalog.Enumerate(_voicesFolder);
            string signature = TtsVoiceCatalog.BuiltInLabel + "|";
            for (int i = 0; i < entries.Count; i++)
                signature += entries[i].DisplayName + "=" + entries[i].Path + "|";

            if (!string.Equals(signature, _registeredVoiceSignature, StringComparison.Ordinal))
            {
                _registeredVoiceRows.Clear();
                _registeredVoiceRows.Add(new RegisteredVoiceRow(
                    TtsVoiceCatalog.BuiltInLabel, path: null, isBuiltIn: true));
                for (int i = 0; i < entries.Count; i++)
                    _registeredVoiceRows.Add(new RegisteredVoiceRow(
                        entries[i].DisplayName, entries[i].Path, isBuiltIn: false));
                _registeredVoiceSignature = signature;
                _registeredVoiceList = null;
            }

            if (_registeredVoiceList != null) return;

            var list = new ThemedReorderableList(
                _registeredVoiceRows,
                typeof(RegisteredVoiceRow),
                title: null,
                tier: FieldTier.Basic,
                createItem: null,
                itemsChanged: null,
                allowAddRemove: false,
                minCount: 0,
                chrome: ListChrome.Header,
                allowReorder: false,
                allowRemove: true,
                removeRequested: RequestRegisteredVoiceRemove,
                allowAdd: false,
                removeAllowed: index => index >= 0
                    && index < _registeredVoiceRows.Count
                    && !_registeredVoiceRows[index].IsBuiltIn,
                reserveRemoveSpaceForAllRows: HasDeletableRegisteredVoice());
            float voiceRowHeight = ThemedReorderableList.ElementHeightWithPadding(
                voiceButtonHeight);
            list.Inner.elementHeight = voiceRowHeight;
            list.Inner.elementHeightCallback = _ => voiceRowHeight;
            list.Inner.drawElementCallback = (rect, index, active, focused) =>
            {
                if (index < 0 || index >= _registeredVoiceRows.Count) return;
                RegisteredVoiceRow voice = _registeredVoiceRows[index];
                NoteRevealRow(rect, voice);
                Rect content = list.PrepareElementContent(
                    rect, index, voiceButtonHeight);
                bool selected = string.Equals(_selectedVoiceLabel, voice.DisplayName,
                    StringComparison.Ordinal);
                float toggleWidth = 72f;
                Rect toggle = new Rect(
                    content.xMax - toggleWidth,
                    content.y + Mathf.Max(0f, (content.height - voiceButtonHeight) * 0.5f),
                    toggleWidth, voiceButtonHeight);
                Rect language = new Rect(toggle.xMin - 6f - RegisteredLanguageWidth, content.y,
                    RegisteredLanguageWidth, content.height);
                DrawRegisteredVoiceLanguage(language, voice);
                Rect label = content;
                label.xMax = Mathf.Max(label.xMin, language.xMin - 6f);
                string display = voice.DisplayName;
                GUI.Label(label, display,
                    selected ? EditorStyles.boldLabel : EditorStyles.label);





                FaceCueDrawers.ToggleButtonAt(toggle,
                    onLabel: "Selected", offLabel: "Select",
                    getter: () => selected,
                    setter: value =>
                    {
                        if (value) SetSelectedVoice(voice.DisplayName);
                    });
            };
            _registeredVoiceList = list;
        }

        bool HasDeletableRegisteredVoice()
        {
            for (int i = 0; i < _registeredVoiceRows.Count; i++)
                if (!_registeredVoiceRows[i].IsBuiltIn
                    && !string.IsNullOrEmpty(_registeredVoiceRows[i].Path))
                    return true;
            return false;
        }

        void RequestRegisteredVoiceRemove(int index)
        {
            if (index < 0 || index >= _registeredVoiceRows.Count) return;
            RegisteredVoiceRow voice = _registeredVoiceRows[index];



            if (voice.IsBuiltIn || voice.Path is not { Length: > 0 }) return;
            DeleteVoice(voice.Path);
        }

        sealed class RegisteredVoiceRow
        {
            public readonly string DisplayName;
            public readonly string? Path;
            public readonly bool IsBuiltIn;

            public RegisteredVoiceRow(string displayName, string? path, bool isBuiltIn)
            {
                DisplayName = displayName;
                Path = path;
                IsBuiltIn = isBuiltIn;
            }
        }

        private void DrawVoicePicker()
        {
            List<TtsVoiceCatalog.VoiceEntry> entries = TtsVoiceCatalog.Enumerate(_voicesFolder);
            List<string> options = TtsVoiceCatalog.Options(entries);


            if (!options.Contains(_selectedVoiceLabel)) _selectedVoiceLabel = TtsVoiceCatalog.BuiltInLabel;

            if (TtsVoiceCatalog.IsSample(_selectedVoiceLabel, entries, _customVoicePath))
                FaceCueDrawers.InfoBox(TtsVoiceCatalog.SampleVoiceNote(createVoiceHere: true), MessageType.Warning);

            FaceCueDrawers.DropdownField("Voice", options,
                () => _selectedVoiceLabel, SetSelectedVoice,
                FieldTier.Basic,
                tooltip: "The voice that speaks: one of your registered voices, the Male Sample voice for " +
                    "trying things out, or a .fcv1 voice file anywhere on disk through Custom.");

            if (_selectedVoiceLabel == TtsVoiceCatalog.CustomLabel)
            {
                DrawPathField("Voice File", () => _customVoicePath,
                    v => { _customVoicePath = v; EditorPrefs.SetString(PrefCustomVoicePath, v); },
                    () => EditorUtility.OpenFilePanel("Voice bundle", DefaultDir(_customVoicePath), "fcv1"),
                    "Path to a .fcv1 voice bundle.");
            }
        }

        private void DrawFooter()
        {
            if (!string.IsNullOrEmpty(_error))
            {
                GUILayout.Space(6);
                FaceCueDrawers.InfoBox(_error, MessageType.Error);
            }
            else if (!string.IsNullOrEmpty(_status))
            {
                GUILayout.Space(6);
                FaceCueDrawers.InfoBox(_status, MessageType.Info);
            }
        }







        private void DrawFolderField(string label, Func<string> getter, Action<string> setter, string tooltip)
        {
            FaceCueDrawers.FieldWithButton<string>(label, getter,
                v => setter(TtsEditorPaths.StripWrappingQuotes(v)),
                new GUIContent("…", "Browse for the folder."),
                () =>
                {
                    string start = TtsEditorPaths.ToAbsoluteUnderProject(getter());
                    string picked = EditorUtility.OpenFolderPanel(
                        label, Directory.Exists(start) ? start : Application.dataPath, "");
                    if (string.IsNullOrEmpty(picked)) return;

                    setter(TtsEditorPaths.ToAssetsRelative(picked) ?? picked);
                },
                FieldTier.Basic,
                tooltip: tooltip,
                useSquareButton: true,
                folderDropEnabled: true,
                invalid: !TtsEditorPaths.IsUsable(getter()));
        }







        private void DrawPathField(string label, Func<string> getter, Action<string> setter,
                                   Func<string> browse, string tooltip, System.Type? dualAssetType = null,
                                   bool allowNew = false)
        {
            FaceCueDrawers.FieldWithButton<string>(label, getter,
                v => setter(TtsEditorPaths.StripWrappingQuotes(v)),
                new GUIContent("…", allowNew ? "Choose or name the file." : "Browse."),
                () =>
                {
                    string picked = browse();
                    if (!string.IsNullOrEmpty(picked)) setter(picked);
                },
                FieldTier.Basic,
                tooltip: tooltip,
                useSquareButton: true,
                folderDropEnabled: dualAssetType != null,
                dualAssetType: dualAssetType,
                invalid: !TtsEditorPaths.IsUsable(getter()));
        }





        private string LanguageLabel()
        {
            if (_languageAuto) return "Auto-Detect Per Clip";
            string c3 = To6393(_languageCode);
            if (string.IsNullOrEmpty(c3)) return string.IsNullOrEmpty(_languageCode) ? "Auto" : _languageCode;
            return LanguageDisplayMap.ResolveDisplayName(c3);
        }




        private void DrawHebrewModelHint()
        {
            TtsLanguageSupport.DrawHebrewHint(Resolver, _languageAuto, _languageCode);
        }

        private void OpenLanguagePicker()
        {
            Rect screen = GUIUtility.GUIToScreenRect(FaceCueDrawers.LastDropdownActivatorRect);
            string current = _languageAuto ? "" : To6393(_languageCode);
            FaceCueLanguagePicker.Show(screen, current, host: null,
                onPicked: code3 =>
                {
                    LanguageDisplayMap.Entry? e = LanguageDisplayMap.TryGet(code3);
                    _languageCode = (e.HasValue && !string.IsNullOrEmpty(e.Value.Iso6391)) ? e.Value.Iso6391 : code3;
                    _languageAuto = false;
                    EditorPrefs.SetString(PrefLanguageCode, _languageCode);
                    EditorPrefs.SetBool(PrefLanguageAuto, false);
                    Repaint();
                },
                allowedIso6393: LangGate6393(),
                onAutoDetect: () =>
                {
                    _languageAuto = true;
                    EditorPrefs.SetBool(PrefLanguageAuto, true);
                    Repaint();
                });
        }


        private static HashSet<string> LangGate6393() => TtsLanguageSupport.Gate6393();

        private static string To6393(string code1)
        {
            if (string.IsNullOrEmpty(code1)) return "";
            foreach (LanguageDisplayMap.Entry e in LanguageDisplayMap.Defaults)
                if (string.Equals(e.Iso6391, code1, StringComparison.OrdinalIgnoreCase)) return e.Iso6393;
            return "";
        }








        private bool BlockIfHebrewModelMissing()
        {
            if (!TtsLanguageSupport.HebrewSelectedButMissing(Resolver, _languageAuto, _languageCode))
                return false;
            FaceCueDrawers.ShowConfirmDialog("Hebrew Model Needed",
                "Hebrew needs the Voice Synthesis - Hebrew Add-on pack. Download it from the " +
                "Setup window, then try again.", "Open Setup", "Cancel",
                onConfirm: PhonemeCueBakerSetupWindow.Open);
            return true;
        }




        private Action OffGui(Action action) => () => EditorApplication.delayCall += action.Invoke;



        private static string ModelLoadLabel(InferenceProvider provider) =>
            provider == InferenceProvider.Cpu ? "Loading model in RAM…" : "Loading model in VRAM…";

        private void Synthesize() => Synthesize(sampleConfirmed: false);

        private void Synthesize(bool sampleConfirmed)
        {
            if (BlockIfHebrewModelMissing()) return;
            if (!TtsAudioGenerator.ConfirmModelsCurrent(Resolver.Manifest, SelectedProvider())) return;
            if (!sampleConfirmed)
            {
                bool isSample = TtsVoiceCatalog.IsSample(_selectedVoiceLabel,
                    TtsVoiceCatalog.Enumerate(_voicesFolder), _customVoicePath);
                if (!TtsVoiceCatalog.ConfirmSample(isSample, () => Synthesize(sampleConfirmed: true))) return;
            }
            if (_inputMode == InputBatch) SynthesizeBatch();
            else SynthesizeSingle();
        }

        private void SynthesizeSingle()
        {
            if (!TryResolveSingleInput(out string text, out string baseId))
                return;
            string? clipId = ResolveSingleOverwrite(ref _synthOverwriteSingle, PrefSynthOverwriteSingle,
                SynthOutputDir(), baseId, "synthesized");
            if (clipId == null)
                return;

            try
            {
                EditorUtility.DisplayProgressBar("FaceCue Speech Production Tools",
                    TtsAudioGenerator.IsResident ? "Synthesizing…" : ModelLoadLabel(SelectedProvider()), 0.5f);
                SynthesizedLine line = SynthesizePlanner.SynthesizeLine(
                    CaptureSynthesizeRunInputs(), text, baseId, Resolver.Manifest, throwOnUnreadableVoice: false);

                string exported = ExportWav(line, clipId);
                string coaching = TtsLanguageCoachSettings.Describe(line.Stretches);
                SetStatus(FormattableString.Invariant($"Synthesized {line.Seconds:0.0}s with '{line.VoiceName}' → {exported}") +
                    (coaching.Length > 0 ? " " + coaching : ""));
            }
            catch (Exception e)
            {
                if (!OnnxRuntimeLoadDiagnostics.TryReportError(e, SetError))
                {
                    SetError($"{e.GetType().Name}: {e.Message}");
                    FaceCueConsole.Error(
                        "Synthesize Speech Failed.",
                        "An error stopped the voice from speaking the text, so no audio was made. The error is below.\n\n" + e,
                        null);
                }
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
        }



        private const string SheetToolLanguageLabel = "Same as Language";
        private const string SheetToolLanguageTooltip =
            "every line is spoken in the language the Language row sets.";

        private string[] SingleCsvClipIds()
        {
            SpreadsheetLines? lines = SpreadsheetCache.Read(_singleCsv, null, out _);
            if (!ReferenceEquals(lines, _singleCsvClipIdsLines))
            {
                _singleCsvClipIdsLines = lines;
                var ids = new List<string>();
                if (lines != null)
                    foreach (SpreadsheetLine line in lines.Lines) ids.Add(line.Name);
                _singleCsvClipIds = ids.ToArray();
            }
            return _singleCsvClipIds;
        }



        private bool TryResolveSingleInput(out string text, out string baseId)
        {
            switch (SynthesizePlanner.ResolveSingleLine(CaptureSynthesizeInputs(), out text, out baseId))
            {
                case SingleLineProblem.None:
                    return true;
                case SingleLineProblem.NoTxtFile:
                    SetError("Pick a .txt file first.");
                    return false;
                case SingleLineProblem.NoCsvFile:
                    SetError("Pick a spreadsheet first.");
                    return false;
                case SingleLineProblem.NoClipId:
                    SetError("Enter the clip id to synthesize.");
                    return false;
                case SingleLineProblem.NoCsvRow:
                    SetError($"No line '{_singleClipId}' with text in the spreadsheet.");
                    return false;
                default:
                    SetError("Type some text to synthesize.");
                    return false;
            }
        }

        private void SynthesizeBatch()
        {
            bool csv = _batchSource == BatchCsv;
            string outDir = SynthOutputDir();
            string? csvPath = csv
                ? (string.IsNullOrEmpty(_batchCsv) ? null : TtsEditorPaths.ToAbsoluteUnderProject(_batchCsv))
                : null;

            if (csv && (csvPath == null || !File.Exists(csvPath)))
            {
                SetError("Pick a spreadsheet first.");
                return;
            }
            string textFolder = TtsEditorPaths.ToAbsoluteUnderProject(_batchTextFolder);
            if (!csv && (string.IsNullOrEmpty(_batchTextFolder) || !Directory.Exists(textFolder)))
            {
                SetError("Pick a text folder first.");
                return;
            }


            SynthesizeInputs checkInputs = CaptureSynthesizeInputs();
            if (!csv && !FaceCueConflictPromptWindow.Resolve(ConflictWords.Synthesize,
                    SynthesizePlanner.TextFileCheck(checkInputs, textFolder, outDir).Conflicts,
                    SynthesizePlanner.WritesAllInOneFolder(checkInputs)))
                return;



            int synthCollisions = SynthesizePlanner.CountCollisions(CaptureSynthesizeInputs(), outDir, csvPath, textFolder);
            if (!ResolveOverwrite(ref _synthOverwrite, PrefSynthOverwrite, synthCollisions, "clip", out bool synthOverwrite))
                return;

            try
            {
                EditorUtility.DisplayProgressBar("FaceCue Speech Production Tools",
                    TtsAudioGenerator.IsResident ? "Synthesizing batch…" : ModelLoadLabel(SelectedProvider()), 0f);
                TtsAudioGenerateResult result = SynthesizePlanner.SynthesizeFolder(
                    CaptureSynthesizeRunInputs(), outDir, csvPath, textFolder, synthOverwrite, Resolver.Manifest,
                    (done, total) => EditorUtility.DisplayCancelableProgressBar(
                        "FaceCue Speech Production Tools", $"Synthesizing batch… {done}/{total}", total > 0 ? (float)done / total : 0f));

                _lastOutputPath = outDir;
                AssetDatabase.Refresh();
                string coached = TtsLanguageCoachSettings.Describe(result.CoachPaths);
                SetStatus($"Synthesized {result.Written} clip(s). {result.Failed} failed, {result.Missing} needed audio.{(result.Cancelled ? " Cancelled." : "")}" +
                    (coached.Length > 0 ? " " + coached : ""));
            }
            catch (Exception e)
            {
                if (!OnnxRuntimeLoadDiagnostics.TryReportError(e, SetError))
                {
                    SetError($"{e.GetType().Name}: {e.Message}");
                    FaceCueConsole.Error(
                        "Synthesize Speech Stopped.",
                        "An error stopped the batch partway, so the lines after it have no audio yet. The audio already " +
                        "made is kept. The error is below.\n\n" + e,
                        null);
                }
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
        }





        private bool ResolveOverwrite(ref OverwritePolicy policy, string prefKey, int collisions,
            string noun, out bool overwrite, string? askMessage = null)
        {
            return OverwritePolicyResolver.Resolve(ref policy, prefKey, collisions, noun,
                out overwrite, askMessage, logTag: "[FaceCue Speech Production Tools]");
        }



        private string? ResolveSingleOverwrite(ref OverwritePolicy policy, string prefKey, string absFolder,
            string baseId, string madeVerb)
        {
            if (!File.Exists(Path.Combine(absFolder, baseId + ".wav"))) return baseId;
            if (!OverwritePolicyResolver.ResolveOutcome(ref policy, prefKey, 1, "clip", allowKeepAndIterate: true,
                    out OverwriteOutcome outcome,
                    askMessage: $"A clip named '{baseId}' is already in the output folder. Overwrite it, keep it " +
                        "and save the new one under a numbered name, or skip and keep only the one that is there?",
                    logTag: "[FaceCue Speech Production Tools]"))
                return null;

            switch (outcome)
            {
                case OverwriteOutcome.Replace:
                    return baseId;
                case OverwriteOutcome.KeepAndIterate:
                    return TtsEditorPaths.UniqueClipId(absFolder, baseId);
                default:
                    SetStatus($"Kept the clip '{baseId}' that was already there, so nothing was {madeVerb}.");
                    return null;
            }
        }

        private static OverwritePolicy LoadSingleOverwrite(string singleKey, OverwritePolicy batchValue) =>
            SynthesizeInputs.LoadSingleOverwrite(singleKey, batchValue);





        private string ExportWav(SynthesizedLine line, string baseId)
        {
            try
            {
                string outPath = SynthesizePlanner.WriteLine(line, SynthOutputDir(), baseId);
                _lastOutputPath = outPath;
                PingIfInProject(outPath);
                return TtsEditorPaths.ToAssetsRelative(outPath) ?? outPath;
            }
            catch (Exception e)
            {
                FaceCueConsole.Warning(
                    "Audio Not Saved.",
                    "The audio was made but could not be written to a file, so it is not in the project. Check that " +
                    "the output folder can be written to. The error is below.\n\n" + e,
                    null);
                return "(export failed: " + e.Message + ")";
            }
        }




        private void ShowInMenu(Rect activator) => ShowInMenu(activator, _lastOutputPath);

        private void ShowInMenu(Rect activator, string path)
        {
            bool has = !string.IsNullOrEmpty(path)
                       && (File.Exists(path) || Directory.Exists(path));
            var items = new List<RigSetupTextDropdown.Item>
            {
                has
                    ? RigSetupTextDropdown.Item.Pick("Project", false, () => PingIfInProject(path))
                    : RigSetupTextDropdown.Item.DisabledHint("Project"),
                has
                    ? RigSetupTextDropdown.Item.Pick("Explorer", false, () => EditorUtility.RevealInFinder(path))
                    : RigSetupTextDropdown.Item.DisabledHint("Explorer"),
            };
            Rect screen = new Rect(GUIUtility.GUIToScreenPoint(activator.position), activator.size);
            RigSetupTextDropdown.Show(screen, items);
        }

        private void CreateVoice()
        {
            bool multiple = _cvReferenceMode == CvReferenceMultiple;

            var refPaths = new List<string>();
            if (multiple)
            {
                foreach (string entry in _referencePaths)
                {
                    if (string.IsNullOrEmpty(entry)) continue;
                    string abs = TtsEditorPaths.ToAbsoluteUnderProject(entry);
                    if (!File.Exists(abs))
                    {
                        SetError("A reference clip path doesn't point to a file: " + abs);
                        return;
                    }
                    refPaths.Add(abs);
                }
                if (refPaths.Count == 0)
                {
                    SetError("Pick at least one reference clip first.");
                    return;
                }
            }
            else
            {
                if (string.IsNullOrEmpty(_referencePath))
                {
                    SetError("Pick a reference clip first.");
                    return;
                }
                string abs = TtsEditorPaths.ToAbsoluteUnderProject(_referencePath);
                if (!File.Exists(abs))
                {
                    SetError("The reference clip path doesn't point to a file: " + abs);
                    return;
                }
                refPaths.Add(abs);
            }
            string rawName = string.IsNullOrWhiteSpace(_newVoiceName)
                ? Path.GetFileNameWithoutExtension(refPaths[0])
                : _newVoiceName;
            string name = SanitizeFileName(rawName);
            string targetFolder = _createToVoices ? _voicesFolder : _createFolder;
            string absFolder = TtsEditorPaths.ToAbsoluteUnderProject(targetFolder);
            string outPath = Path.Combine(absFolder, name + TtsVoiceCatalog.FileExtension);


            if (File.Exists(outPath))
            {
                FaceCueDrawers.ShowConfirmDialog("Overwrite Voice?",
                    $"'{name}' already exists. Replace it?", "Replace", "Cancel",
                    onConfirm: () => CreateVoiceConfirmed(multiple, refPaths, name, absFolder, outPath),
                    destructive: true,
                    onCancel: () => SetStatus("Voice creation cancelled."));
                return;
            }
            CreateVoiceConfirmed(multiple, refPaths, name, absFolder, outPath);
        }



        private void CreateVoiceConfirmed(bool multiple, List<string> refPaths, string name,
            string absFolder, string outPath)
        {
            try
            {
                EditorUtility.DisplayProgressBar("FaceCue Speech Production Tools",
                    _creatorSession != null ? "Creating voice…" : ModelLoadLabel(SelectedProvider()), 0.5f);
                TtsCreatorSession session = EnsureCreatorSession();
                CreateVoiceInputs inputs = CaptureCreateVoiceInputs(multiple);

                Conditionals voice = CreateVoicePlanner.Create(inputs, refPaths, session, Resolver.Manifest);
                TtsVoiceInfo nativeLanguage = CreateVoicePlanner.ResolveNativeLanguage(inputs, refPaths[0], Resolver.Manifest,
                    label => EditorUtility.DisplayProgressBar("FaceCue Speech Production Tools", label, 0.8f),
                    out string nativeNote);
                Directory.CreateDirectory(absFolder);
                TtsVoiceStore.Save(voice, outPath, nativeLanguage);



                if (_createToVoices)
                {
                    SetSelectedVoice(name);
                }
                else
                {
                    _customVoicePath = outPath;
                    EditorPrefs.SetString(PrefCustomVoicePath, outPath);
                    SetSelectedVoice(TtsVoiceCatalog.CustomLabel);
                }
                _lastCreatedVoicePath = outPath;
                SetStatus($"Saved voice '{name}' to {TtsEditorPaths.ToAssetsRelative(outPath) ?? outPath}." + nativeNote);
                PingIfInProject(outPath);
            }
            catch (Exception e)
            {
                if (!OnnxRuntimeLoadDiagnostics.TryReportError(e, SetError))
                {
                    SetError($"{e.GetType().Name}: {e.Message}");
                    FaceCueConsole.Error(
                        "Create Voice Failed.",
                        "An error stopped the voice being made from the reference audio, so no voice was saved. The error " +
                        "is below.\n\n" + e,
                        null);
                }
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
        }





        private void ConvertVoice() => ConvertVoice(sampleConfirmed: false);

        private void ConvertVoice(bool sampleConfirmed)
        {
            if (VcNamingWouldClobberSource(out string namingProblem))
            {
                SetError(namingProblem);
                return;
            }
            if (!TtsAudioGenerator.ConfirmModelsCurrent(Resolver.Manifest, SelectedProvider())) return;
            if (!sampleConfirmed)
            {
                bool isSample = TtsVoiceCatalog.IsSample(_selectedVoiceLabel,
                    TtsVoiceCatalog.Enumerate(_voicesFolder), _customVoicePath);
                if (!TtsVoiceCatalog.ConfirmSample(isSample, () => ConvertVoice(sampleConfirmed: true))) return;
            }
            if (_vcInputMode == InputBatch) ConvertBatch();
            else ConvertSingle();
        }

        private void ConvertSingle()
        {
            string srcPath = TtsEditorPaths.ToAbsoluteUnderProject(_vcSourcePath);
            if (string.IsNullOrEmpty(_vcSourcePath) || !File.Exists(srcPath))
            {
                SetError("Pick a source clip first.");
                return;
            }

            string sourceName = Path.GetFileNameWithoutExtension(srcPath);
            string baseId = VcOutputBaseId(sourceName);
            string? clipId = ResolveSingleOverwrite(ref _vcOverwriteSingle, PrefVcOverwriteSingle,
                VcOutputDir(), baseId, "converted");
            if (clipId == null)
                return;

            try
            {
                EditorUtility.DisplayProgressBar("FaceCue Speech Production Tools",
                    _vcSession != null ? "Converting…" : ModelLoadLabel(SelectedProvider()), 0.5f);
                ConvertInputs inputs = CurrentConvertInputs();
                TtsVcSession session = EnsureVcSession();
                (Conditionals voice, string voiceName) = ConvertPlanner.ResolveVoice(inputs, session, throwOnUnreadable: false);
                SpeechRestorer? restorer = TtsAudioGenerator.LineRestorer(Resolver.Manifest, SelectedProvider());

                ConvertPlanner.ConvertedClip clip = ConvertPlanner.Convert(inputs, session, EnsureVcCpuSession, restorer,
                    srcPath, voice);
                string exported = ExportVcWav(clip, clipId, sourceName, voiceName, inputs);

                SetStatus(FormattableString.Invariant(
                    $"Converted {clip.Seconds:0.0}s to '{voiceName}'{(clip.UsedCpu ? " (CPU fallback)" : "")} → {exported}"));
            }
            catch (Exception e)
            {
                if (!OnnxRuntimeLoadDiagnostics.TryReportError(e, SetError))
                {
                    SetError($"{e.GetType().Name}: {e.Message}");
                    FaceCueConsole.Error(
                        "Convert Speech Failed.",
                        "An error stopped the audio being converted to the voice, so no audio was made. The error is " +
                        "below.\n\n" + e,
                        null);
                }
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
        }





        private void ConvertBatch()
        {
            string sourceDir = TtsEditorPaths.ToAbsoluteUnderProject(_vcSourceFolder);
            if (string.IsNullOrEmpty(_vcSourceFolder) || !Directory.Exists(sourceDir))
            {
                SetError("Pick a source folder first.");
                return;
            }

            try
            {
                string outDir = VcOutputDir();
                Directory.CreateDirectory(outDir);
                ConvertInputs inputs = CurrentConvertInputs();

                string[] sources = ConvertPlanner.CollectAudioFiles(inputs, out int leftOut, out FolderListing _,
                    out ClipConflicts.Result conflicts);
                if (!FaceCueConflictPromptWindow.Resolve(ConflictWords.Convert, conflicts.Conflicts,
                        ConvertPlanner.WritesAllInOneFolder(inputs))) return;

                int vcCollisions = 0;
                foreach (string s in sources)
                    if (File.Exists(Path.Combine(inputs.OutputDirFor(s), inputs.OutputBaseId(Path.GetFileNameWithoutExtension(s)) + ".wav")))
                        vcCollisions++;
                if (!ResolveOverwrite(ref _vcOverwrite, PrefVcOverwrite, vcCollisions, "clip", out bool vcOverwrite))
                    return;

                EditorUtility.DisplayProgressBar("FaceCue Speech Production Tools",
                    _vcSession != null ? "Converting batch…" : ModelLoadLabel(SelectedProvider()), 0f);
                TtsVcSession session = EnsureVcSession();
                (Conditionals voice, string voiceName) = ConvertPlanner.ResolveVoice(inputs, session, throwOnUnreadable: false);
                SpeechRestorer? restorer = TtsAudioGenerator.LineRestorer(Resolver.Manifest, SelectedProvider());

                int written = 0, skipped = 0, failed = 0, cpuFallbacks = 0;
                bool cancelled = false;
                for (int i = 0; i < sources.Length; i++)
                {
                    string stem = Path.GetFileNameWithoutExtension(sources[i]);
                    string clipDir = inputs.OutputDirFor(sources[i]);
                    string outPath = Path.Combine(clipDir, inputs.OutputBaseId(stem) + ".wav");
                    if (EditorUtility.DisplayCancelableProgressBar("FaceCue Speech Production Tools",
                        $"Converting batch… {i + 1}/{sources.Length}",
                        sources.Length > 0 ? (float)(i + 1) / sources.Length : 0f))
                    { cancelled = true; break; }
                    if (!vcOverwrite && File.Exists(outPath)) { skipped++; continue; }
                    try
                    {
                        Directory.CreateDirectory(clipDir);
                        ConvertPlanner.ConvertedClip clip = ConvertPlanner.Convert(inputs, session, EnsureVcCpuSession,
                            restorer, sources[i], voice);
                        if (clip.UsedCpu) cpuFallbacks++;
                        ConvertPlanner.Write(outPath, clip, stem, inputs, voiceName);
                        written++;
                    }
                    catch (Exception e)
                    {
                        failed++;
                        FaceCueConsole.Warning(
                            "Clip " + FaceCueConsole.Value(stem) + " Not Converted.",
                            "An error stopped this clip's conversion, so it has no converted audio. The batch goes on " +
                            "with the next clip. The error said: " + FaceCueConsole.Value(e.Message),
                            null);
                    }
                }

                _lastVcOutputPath = outDir;
                AssetDatabase.Refresh();
                SetStatus($"Converted {written} clip(s) to '{voiceName}'. {skipped} skipped as already done, " +
                    $"{failed} failed.{(leftOut > 0 ? $" {leftOut} earlier converted clip(s) beside their takes left out." : "")}" +
                    $"{(conflicts.ConflictFileCount > 0 ? $" {conflicts.ConflictFileCount} clip(s) left out because they can't both be converted." : "")}" +
                    $"{(cpuFallbacks > 0 ? $" {cpuFallbacks} used CPU fallback." : "")}{(cancelled ? " Cancelled." : "")}");
            }
            catch (Exception e)
            {
                if (!OnnxRuntimeLoadDiagnostics.TryReportError(e, SetError))
                {
                    SetError($"{e.GetType().Name}: {e.Message}");
                    FaceCueConsole.Error(
                        "Convert Speech Stopped.",
                        "An error stopped the batch partway, so the clips after it are not converted yet. The audio already " +
                        "converted is kept. The error is below.\n\n" + e,
                        null);
                }
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
        }





        private string ExportVcWav(ConvertPlanner.ConvertedClip clip, string baseId, string sourceName, string voiceName,
                                   ConvertInputs inputs)
        {
            try
            {
                string absFolder = VcOutputDir();
                Directory.CreateDirectory(absFolder);

                string outPath = Path.Combine(absFolder, baseId + ".wav");
                ConvertPlanner.Write(outPath, clip, sourceName, inputs, voiceName);
                _lastVcOutputPath = outPath;
                PingIfInProject(outPath);
                return TtsEditorPaths.ToAssetsRelative(outPath) ?? outPath;
            }
            catch (Exception e)
            {
                FaceCueConsole.Warning(
                    "Audio Not Saved.",
                    "The audio was made but could not be written to a file, so it is not in the project. Check that " +
                    "the output folder can be written to. The error is below.\n\n" + e,
                    null);
                return "(export failed: " + e.Message + ")";
            }
        }

        private static string SanitizeFileName(string name) => TtsEditorPaths.SanitizeFileName(name);

        private void DeleteVoice(string path)
        {
            string name = Path.GetFileNameWithoutExtension(path);
            FaceCueDrawers.ShowConfirmDialog("Delete Voice", $"Delete '{name}' from disk?",
                "Delete", "Cancel", onConfirm: () => DeleteVoiceConfirmed(path, name), destructive: true);
        }


        private void DeleteVoiceConfirmed(string path, string name)
        {
            try
            {
                if (File.Exists(path)) File.Delete(path);
                string meta = path + ".meta";
                if (File.Exists(meta)) File.Delete(meta);
                AssetDatabase.Refresh();
                if (string.Equals(_selectedVoiceLabel, name, StringComparison.Ordinal))
                    SetSelectedVoice(TtsVoiceCatalog.BuiltInLabel);
                _registeredVoiceSignature = "";
                _registeredVoiceList = null;
                SetStatus($"Deleted voice '{name}'.");
            }
            catch (Exception e)
            {
                SetError($"Delete failed: {e.Message}");
            }
        }





        private void RefreshModelAvailability()
        {
            try { _modelAvailable = TtsAudioGenerator.IsModelAvailable(Resolver.Manifest); }
            catch { _modelAvailable = false; }
            try { _restorationAvailable = TtsAudioGenerator.IsRestorationAvailable(Resolver.Manifest); }
            catch { _restorationAvailable = false; }
            try { _denoiseAvailable = TtsAudioGenerator.IsDenoiseAvailable(Resolver.Manifest); }
            catch { _denoiseAvailable = false; }
            RefreshNativeDetectAvailability();
            Repaint();
        }

        private InferenceProvider SelectedProvider() => RecognizeInputs.SavedProvider();

        private TtsCreatorSession EnsureCreatorSession()
        {
            ITtsOnnxModel backend = TtsAudioGenerator.GetBackend(Resolver.Manifest, SelectedProvider());
            if (_creatorSession == null || !ReferenceEquals(_creatorBackend, backend))
            {
                _creatorSession?.Dispose();
                _creatorSession = TtsAudioGenerator.BuildCreatorSession(backend, Resolver.Manifest);
                _creatorBackend = backend;
            }
            TtsAudioGenerator.NoteSharedToolUsed(TtsAudioGenerator.SharedTtsTool.Creation);
            return _creatorSession!;
        }

        private TtsVcSession EnsureVcSession()
        {
            InferenceProvider provider = SelectedProvider();
            ITtsOnnxModel backend = TtsAudioGenerator.GetBackend(Resolver.Manifest, provider);
            if (_vcSession == null || !ReferenceEquals(_vcBackend, backend))
            {
                _vcSession?.Dispose();
                _vcSession = TtsAudioGenerator.BuildVcSession(backend, Resolver.Manifest);
                _vcBackend = backend;
            }
            TtsAudioGenerator.NoteSharedToolUsed(TtsAudioGenerator.SharedTtsTool.Conversion);
            return _vcSession!;
        }




        private TtsVcSession EnsureVcCpuSession()
        {
            if (_vcCpuSession == null)
            {
                EditorUtility.DisplayProgressBar("FaceCue Speech Production Tools",
                    "Fallback active: " + ModelLoadLabel(InferenceProvider.Cpu), 0.1f);
                _vcCpuBackend = TtsAudioGenerator.BuildBackend(Resolver.Manifest, InferenceProvider.Cpu);
                _vcCpuSession = TtsAudioGenerator.BuildVcSession(_vcCpuBackend, Resolver.Manifest);
            }

            _vcCpuBackend!.AllowLegacyModels = FaceCueLegacyModels.Allowed;
            return _vcCpuSession;
        }





        private void DisposeSessions()
        {
            _creatorSession?.Dispose();
            _creatorSession = null;
            _creatorBackend = null;
            _vcSession?.Dispose();
            _vcSession = null;
            _vcBackend = null;
            _vcCpuSession?.Dispose();
            _vcCpuSession = null;
            _vcCpuBackend?.Dispose();
            _vcCpuBackend = null;
            CreateVoicePlanner.ReleaseDenoiser();
        }





        private void RegisterCacheEntries()
        {
            FaceCueModelCacheRegistry.Register(new FaceCueModelCacheRegistry.Entry(
                "spt:vc:cpu",
                cardName: () => "Voice Conversion (CPU fallback)",
                isResident: () => _vcCpuSession != null,
                bytes: TtsAudioGenerator.VcResidentBytes,
                onGpu: () => false,
                clear: () => { _vcCpuSession?.Dispose(); _vcCpuSession = null; _vcCpuBackend?.Dispose(); _vcCpuBackend = null; },
                packId: () => TtsAudioGenerator.PackId));
        }

        private void UnregisterCacheEntries()
        {
            FaceCueModelCacheRegistry.Unregister("spt:vc:cpu");
        }












        private static IReadOnlyList<InferenceProvider> TtsSupportedProviders()
            => OnnxRuntimeProviders.BuildProviders;

        private static string BackendLabel(InferenceProvider provider)
        {
            switch (provider)
            {
                case InferenceProvider.Cpu:  return "CPU";
                case InferenceProvider.Dml:  return "DirectML";
                case InferenceProvider.Cuda: return "CUDA";
                default:                     return provider.ToString();
            }
        }



        private static bool ProviderInstalled(InferenceProvider provider) => provider switch
        {
            InferenceProvider.Cpu  => true,
            InferenceProvider.Dml  => CudaProviderLoader.IsDirectMLRuntimePresent,
            InferenceProvider.Cuda => CudaProviderLoader.IsCudaRuntimePresent,
            _ => false,
        };

        private void SetSelectedProvider(InferenceProvider provider)
        {
            if (provider == SelectedProvider()) return;
            EditorPrefs.SetString(PrefBakerBackend, provider.ToString());
            DisposeSessions();
        }

        private void DrawPipelineBody()
        {
            IReadOnlyList<InferenceProvider> supported = TtsSupportedProviders();

            bool hasCpu = false, hasGpu = false;
            for (int i = 0; i < supported.Count; i++)
            {
                if (supported[i] == InferenceProvider.Cpu) hasCpu = true;
                else hasGpu = true;
            }
            string support = hasCpu && hasGpu
                ? "This model runs on both CPU and GPU (DirectML / CUDA)."
                : hasGpu ? "This model requires a GPU (DirectML / CUDA)."
                : "This model runs on CPU only.";
            FaceCueDrawers.InfoBox(
                support + " Pick which hardware does the work. Verify fills in the dots below with each " +
                "provider's state, and clicking a dot's label opens the Execution Provider window.",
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
                    tooltip: "Which hardware runs synthesis.\n\n" +
                             "CPU works everywhere. DirectML and CUDA use the GPU, which is a good " +
                             "deal quicker on a long batch and makes little difference on a single " +
                             "line.\n\n" +
                             "The status dots below show what this machine actually has. A provider " +
                             "that is not installed stays unavailable until its provider package is " +
                             "imported into the project.",
                    selectionKey: "FCD:ttsWindow:backend",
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





        private void DrawTtsBackendDot(InferenceProvider provider)
        {
            Color dotColor = BackendDotColor(provider);

            string labelText = BackendLabel(provider);
            float labelWidth = EditorStyles.label.CalcSize(new GUIContent(labelText)).x + 2f;

            var prevColor = GUI.color;
            GUI.color = dotColor;
            GUILayout.Label("●", EditorStyles.boldLabel, GUILayout.Width(DotGlyphWidth));
            GUI.color = prevColor;
            GUILayout.Space(DotLabelGap);

            if (GUILayout.Button(
                new GUIContent(labelText, "Click to choose the execution provider the Cue Baker and the speech tools run on."),
                EditorStyles.label, GUILayout.Width(labelWidth)))
            {
                ProviderSwitchWindow.Open();
            }
            EditorGUIUtility.AddCursorRect(GUILayoutUtility.GetLastRect(), MouseCursor.Link);
        }

        private Color BackendDotColor(InferenceProvider provider)
        {
            if (!CudaProviderLoader.ProvidersChecked) return StatusDotGray;
            if (provider == InferenceProvider.Cpu) return StatusDotGreen;
            if (!ProviderInstalled(provider)) return StatusDotRed;
            return provider == CudaProviderLoader.ActiveProvider
                ? StatusDotGreen
                : StatusDotYellow;
        }



        private void DrawPipelineSetupButton(float height, float gutter)
        {
            FaceCueDrawers.Button(
                new GUIContent("Setup", "Open the Setup window to download or manage the speech model pack."),
                PhonemeCueBakerSetupWindow.Open,
                horizontalIndent: 0f, width: 90f, height: height, verticalGutter: gutter);
        }





        private void VerifyAllTtsBackends()
        {
            CudaProviderLoader.ProvidersChecked = true;
            Repaint();
        }

        private void SetSelectedVoice(string label)
        {
            _selectedVoiceLabel = label;
            EditorPrefs.SetString(PrefSelectedVoice, label);
            Repaint();
        }





        private void SetStatus(string message) { _status = message; _error = ""; Repaint(); }

        private void SetError(string message) { _error = message; _status = ""; Repaint(); }

        [SelvedgeMarver(nameof(s_topgallantTourbillonPileus))] private const string _futtockIsochronism = "The compiled parts that ship with this may not be reverse engineered."; [System.Diagnostics.Conditional("SHELLAC_ORTHODROME_KENGAI")] private sealed class SelvedgeMarver : Attribute { public SelvedgeMarver(string text) { _ = text; } }
        private static string DefaultDir(string anchorPath)
        {
            if (!string.IsNullOrEmpty(anchorPath))
            {
                string dir = TtsEditorPaths.ParentFolder(anchorPath);
                if (dir.Length > 0 && Directory.Exists(dir)) return dir;
            }
            return Application.dataPath;
        }


        private static void PingIfInProject(string absolutePath)
        {
            string full = Path.GetFullPath(absolutePath).Replace('\\', '/');
            string assets = Path.GetFullPath(Application.dataPath).Replace('\\', '/');
            if (!full.StartsWith(assets, StringComparison.OrdinalIgnoreCase)) return;
            string rel = "Assets" + full.Substring(assets.Length);
            AssetDatabase.ImportAsset(rel);
            var asset = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(rel);
            if (asset != null) EditorGUIUtility.PingObject(asset);
        }

        private static float[] MonoMix(AudioBuffer buffer) => CreateVoicePlanner.MonoMix(buffer);

    }
}
#endif
