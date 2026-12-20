// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable























#if UNITY_EDITOR
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using UnityEditor;
using UnityEngine;

using System.Linq;
using System.Xml.Linq;
using Firecrest.Systems.FaceCue.Sentis.Backends.OnnxRuntime;
using Firecrest.Systems.FaceCue.Sentis.Configuration;
using Firecrest.Systems.FaceCue.Sentis.CtcAligner;
using Firecrest.Systems.FaceCue.Sentis.Input;
using Firecrest.Systems.FaceCue.Sentis.Manifest;
using Firecrest.Systems.FaceCue.Sentis.Recognizers;
using Firecrest.Systems.FaceCue.Sentis.Tts;
using Firecrest.Systems.FaceCue;
using Firecrest.Systems.FaceCue.Editor;
using Firecrest.Systems.FaceCue.Editor.Baker.Input;
using FaceCueDrawers = Firecrest.Systems.FaceCue.Editor.FaceCueEditorDrawers;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{





    internal sealed partial class PhonemeCueBakerWindow : EditorWindow
    {









        public const string EditorPrefsBatchThreadedKey = "Firecrest.FaceCue.Baker.BatchThreaded";

        [CinquefoilTressure(nameof(DamaskCreance))] private const string _glissadeTriglyphMizzen = "Do not reverse engineer the compiled assemblies that come with this.";
        internal enum BatchExecutionMode
        {

            Sequential = 0,

            Synchronous = 1,

            Threaded = 2,
        }


        public const string EditorPrefsBatchModeKey = "Firecrest.FaceCue.Baker.BatchMode";






        internal static BatchExecutionMode ResolveBatchMode()
        {
            if (!EditorPrefs.HasKey(EditorPrefsBatchModeKey)
                && EditorPrefs.GetBool(EditorPrefsBatchThreadedKey, false))
            {
                EditorPrefs.SetInt(EditorPrefsBatchModeKey, (int)BatchExecutionMode.Threaded);
            }
            var mode = (BatchExecutionMode)EditorPrefs.GetInt(
                EditorPrefsBatchModeKey, (int)BatchExecutionMode.Synchronous);




            if (mode == BatchExecutionMode.Threaded && !FaceCueVisibility.DeveloperSurfacesVisible)
                mode = BatchExecutionMode.Sequential;
            return mode;
        }








        public const string EditorPrefsParallelProsodyKey = "Firecrest.FaceCue.Baker.ParallelProsody";








        public const string EditorPrefsParallelIntensityKey = "Firecrest.FaceCue.Baker.ParallelIntensity";









        public const string EditorPrefsBufferPoolKey = "Firecrest.FaceCue.Baker.BufferPool";









        public const string EditorPrefsBakeTimingKey = "Firecrest.FaceCue.Baker.BakeTiming";







        public const string EditorPrefsEmitDiagnosticsKey = "Firecrest.FaceCue.Baker.EmitDiagnosticLogs";






        public const string EditorPrefsDiagnosticsCustomDirEnabledKey = "Firecrest.FaceCue.Baker.DiagnosticsCustomDirEnabled";


        public const string EditorPrefsDiagnosticsCustomDirKey = "Firecrest.FaceCue.Baker.DiagnosticsCustomDir";




        internal const string EditorPrefsOutputDirKey = CueBakerInputs.PrefOutputDir;
        private const string EditorPrefsOutputBesideKey = CueBakerInputs.PrefOutputBeside;
        private const string EditorPrefsOverwriteKey = CueBakerInputs.PrefOverwrite;
        private const string EditorPrefsBackupLimitKey = CueBakerInputs.PrefBackupLimit;
        private const string EditorPrefsCrossLanguageKey = CueBakerInputs.PrefCrossLanguage;
        private const string EditorPrefsOverwriteExpandedKey = "Firecrest.FaceCue.Baker.OverwritePolicyExpanded";
        private const string EditorPrefsCrossLanguageExpandedKey = "Firecrest.FaceCue.Baker.CrossLanguageExpanded";
        private const string EditorPrefsLanguageKey = CueBakerInputs.PrefLanguage;
        private const string EditorPrefsDialectKey = CueBakerInputs.PrefDialect;
        private const string EditorPrefsStrategyKey = CueBakerInputs.PrefStrategy;
        private const string EditorPrefsRecognizerKey = CueBakerInputs.PrefRecognizer;
        private const string EditorPrefsMultilingualTranscriptKey = CueBakerInputs.PrefMultilingualTranscript;

        private const string EditorPrefsTranscriptSourceKey = CueBakerInputs.PrefTranscriptSource;
        private const string EditorPrefsUseTranscriptKey = CueBakerInputs.PrefUseTranscript;
        private const string EditorPrefsSingleCsvPathKey = CueBakerInputs.PrefSingleCsvPath;


        private const string EditorPrefsModeKey = "Firecrest.FaceCue.Baker.Mode";
        private const string EditorPrefsBatchStrategyKey = CueBakerInputs.PrefBatchStrategy;




        private const string EditorPrefsBatchAudioPathKey = CueBakerInputs.PrefBatchAudioPath;
        private const string EditorPrefsBatchTranscriptPathKey = CueBakerInputs.PrefBatchTranscriptPath;

        private const string EditorPrefsSingleCsvAutoKey = CueBakerInputs.PrefSingleCsvAuto;
        private const string EditorPrefsSingleCsvAutoSelKey = CueBakerInputs.PrefSingleCsvAutoSel;
        private const string EditorPrefsBatchCsvAutoKey = CueBakerInputs.PrefBatchCsvAuto;
        private const string EditorPrefsBatchCsvAutoSelKey = CueBakerInputs.PrefBatchCsvAutoSel;



        private const string LegacyEditorPrefsBatchPrimaryKey = "Firecrest.FaceCue.Baker.BatchPrimaryPath";
        private const string LegacyEditorPrefsBatchSecondaryKey = "Firecrest.FaceCue.Baker.BatchSecondaryPath";








        private const string EditorPrefsShowSettingsKey = "Firecrest.FaceCue.Baker.ShowSettings";
        private const string EditorPrefsShowAdvancedKey = "Firecrest.FaceCue.Baker.ShowAdvanced";

        private const string EditorPrefsShowExpertKey = "Firecrest.FaceCue.Baker.ShowDeveloper";




        private const string EditorPrefsSettingsPaneWidthKey = "Firecrest.FaceCue.Baker.SettingsPaneWidth";





        private const float SettingsPaneMinWidth = 0f;
        private const float SettingsPaneMaxWidth = 720f;
        private const float SettingsPaneDefaultWidth = 380f;
        private const float SettingsPaneSnapThreshold = 80f;
        private const float SplitterWidth = 6f;




        private const float PaneContentPadV = 8f;
        private const float BodyContentPadH = 12f;
        private const float SettingsContentPadH = 10f;





        private static readonly string[] ModeOptions = { "Single Clip", "Batch" };

        private static bool? s_recognizerVisibilityToolPresent;



        private static bool RecognizerVisibilityToolPresent =>
            s_recognizerVisibilityToolPresent ??= TypeCache.GetTypesDerivedFrom<EditorWindow>()
                .Any(t => t.Name == "FaceCueRecognizerVisibilityWindow");





        private const int TranscriptSourcePlainText = 0;
        private const int TranscriptSourceTxtSidecar = 1;
        private const int TranscriptSourceCsvIndex = 2;
        private const int TranscriptSourceOthers = 3;
        private static readonly string[] TranscriptSourceOptions =
            { "Plain Text", "TXT Sidecar", SpreadsheetInputStrategy.Name, "Others" };




        private string _audioPath = "";
        private string _lastAudioPathForReload = "";
        private const string EditorPrefsSingleAudioPathKey = "FCD:bakerWindow:singleAudioPath";




        private string _plainTextTranscript = "";
        private string _resolvedTranscript = "";

        private string _resolvedClipName = "";
        private int _languageIndex;


        private string _selectedDialect = "";
        private int _strategyIndex;


        private string _outputDir = "";
        private bool _outputBesideSource = true;
        private string _clipNameOverride = "";




        private string EffectiveOutputDir => _outputBesideSource ? "" : _outputDir;



        private string EffectiveClipName =>
            string.IsNullOrWhiteSpace(_clipNameOverride) ? _resolvedClipName : _clipNameOverride;




        private const int DefaultBakeBackupLimit = CueBakerInputs.DefaultBackupLimit;
        private OverwritePolicy _bakeOverwrite = OverwritePolicy.Ask;
        private int _bakeBackupLimit = DefaultBakeBackupLimit;





        private bool _bakeOverwriteExpanded = true;
        private bool _crossLanguageExpanded = true;

        private bool _showCrossLanguage;
        private CrossLanguageStrategy _crossLanguage = CrossLanguageStrategy.PerLanguage;



        private int _transcriptSourceIndex = TranscriptSourceTxtSidecar;
        private bool _useTranscript = true;
        private string _singleCsvPath = "";



        private bool _singleCsvAuto;
        private string _singleCsvAutoSel = "";


        private int _modeIndex;
        private string _batchStrategyName = "";



        private string _batchAudioPath = "";
        private bool _batchIncludeSubfolders;
        private bool _keepSubfolders = true;
        private string _batchTranscriptPath = "";

        private bool _batchCsvAuto;
        private string _batchCsvAutoSel = "";


        private string? _csvDiscoverFolder;
        private string[] _csvDiscoverNames = Array.Empty<string>();
        private List<Clip>? _discoveredClips;
        private string _batchSummary = "";


        [SerializeField] private string _batchBakeSummary = "";
        [SerializeField] private string _batchBakeOutputDir = "";





        private SettingsContainer? _settings;
        private string? _sidecarPath;
        private string? _sidecarLoadError;
        private bool _showSettings = false;
        private bool _showAdvanced;
        private bool _showExpert;
        private Vector2 _settingsScroll;
        private Dictionary<string, bool>? _sectionExpanded;


        private Vector2 _scroll;
        private Vector2 _transcriptScroll;
        private BakeResult? _lastResult;
        private string? _lastError;
        private string? _modelStatusCached;
        private bool _modelStatusOk;




        private bool _transcriptModelOk;




        private bool _ttsModelOk;




        private bool _transcriptGenerateExpanded;
        private bool _batchTranscriptGenerateExpanded;
        private bool _audioGenerateExpanded;
        private bool _batchAudioGenerateExpanded;



        private bool _updatesAvailable;




        private string _transcriptionLangCode = "";



        private bool _ttsLangAuto = true;
        private string _ttsLangCode = "";




        private bool _transcriptionAuto;



        private int _transcriptBatchSize = 4;






        private HashSet<string> _transcriptionSupported6393 = new HashSet<string>(StringComparer.Ordinal);


        private int _transcriptStrategy = TranscriptStrategyMultilingual;





        private int _ttsSeed;
        private string _ttsVoiceLabel = TtsVoiceCatalog.BuiltInLabel;
        private string _ttsCustomVoicePath = "";



        private string _ttsOutputFolder = TtsAudioGenerator.DefaultAudioFolder;
        private const string EditorPrefsTtsSeedKey = "FCD:bakerWindow:ttsSeed";
        private const string EditorPrefsTtsVoiceKey = "FCD:bakerWindow:ttsVoice";
        private const string EditorPrefsTtsCustomVoiceKey = "FCD:bakerWindow:ttsCustomVoice";
        private const string EditorPrefsTtsOutputFolderKey = "FCD:bakerWindow:ttsOutputFolder";



        private CompoundModelAssetResolver? _resolver;









        private readonly ConcurrentQueue<(LogType Level, string Message)> _batchLogQueue = new();










        private UnityEngine.ILogHandler? _savedLogHandler;
        private int _mainThreadId;



















        private volatile bool _batchInProgress;
        private volatile bool _batchCancelRequested;
        private volatile int _batchIndex;
        private volatile int _batchDone;
        private volatile int _batchFailed;
        private volatile string _batchCurrentClipId = "";


        private SpokenLanguagePlan? _batchSpokenPlan;


        private readonly List<string> _lowConfidenceClips = new List<string>();
        private readonly object _lowConfidenceLock = new object();


        private Thread? _batchWorker;
        private bool _batchPendingFinish;



        private float _settingsPaneWidth = SettingsPaneDefaultWidth;
        private bool _splitterDragging;







        private string _recognizerName = string.Empty;




        private InferenceProvider _selectedBackend = InferenceProvider.Cpu;
        private const string EditorPrefsSelectedBackendKey = CueBakerInputs.PrefBackend;




        private const string EditorPrefsAudioExpandedKey      = "Firecrest.FaceCue.Baker.AudioExpanded";
        private const string EditorPrefsTranscriptExpandedKey = "Firecrest.FaceCue.Baker.TranscriptExpanded";
        private const string EditorPrefsPipelineExpandedKey   = "Firecrest.FaceCue.Baker.PipelineExpanded";
        private const string EditorPrefsOutputExpandedKey     = "Firecrest.FaceCue.Baker.OutputExpanded";
        private const string EditorPrefsBakeExpandedKey       = "Firecrest.FaceCue.Baker.BakeExpanded";
        private const string EditorPrefsResultsExpandedKey    = "Firecrest.FaceCue.Baker.ResultsExpanded";
        private bool _audioExpanded      = false;
        private bool _transcriptExpanded = false;
        private bool _pipelineExpanded   = false;
        private bool _outputExpanded     = false;
        private bool _bakeExpanded       = false;
        private bool _resultsExpanded    = false;

        [MenuItem("Tools/FaceCue/Cue Baker", priority = 20)]
        public static void Open()
        {
            var win = GetWindow<PhonemeCueBakerWindow>("Cue Baker");


            win.minSize = new Vector2(720, 560);
            win.Show();
        }

        private void OnEnable()
        {
            titleContent = new GUIContent("Cue Baker");
            FolderListingCache.Changed += Repaint;



            wantsMouseMove = true;



            PhonemeCueBaker.Acquire();
            TtsAudioGenerator.Acquire();
            AsrTranscriptGenerator.Acquire();


            DownloadFolderStore.Changed += OnDownloadFolderChanged;



            CueBakerInputs saved = CueBakerInputs.LoadSaved();
            _outputDir = saved.OutputDir;
            _outputBesideSource = saved.OutputBesideSource;
            _bakeOverwrite = saved.Overwrite;
            _bakeBackupLimit = saved.BackupLimit;
            _bakeOverwriteExpanded = EditorPrefs.GetBool(EditorPrefsOverwriteExpandedKey, true);
            _crossLanguageExpanded = EditorPrefs.GetBool(EditorPrefsCrossLanguageExpandedKey, true);
            _crossLanguage = saved.CrossLanguage;
            _languageIndex = Math.Max(0, Array.IndexOf(BakerLanguageRegistry.Codes, saved.Language));
            _selectedDialect = saved.Dialect;
            _strategyIndex = (int)saved.Strategy;
            _recognizerName = saved.RecognizerName;
            _selectedBackend = saved.Backend;
            _multilingualTranscript = saved.MultilingualTranscript;
            _multilingualAuto = saved.MultilingualAuto;
            _multilingualManualIso = saved.MultilingualManualIso;
            _languageDetection = saved.LanguageDetection;



            _transcriptSourceIndex = (int)saved.TranscriptSource;
            _useTranscript = saved.UseTranscript;
            _singleCsvPath = saved.SingleCsvPath;
            LoadSingleOtherSourcePrefs();
            _singleCsvAuto = saved.SingleCsvAuto;
            _singleCsvAutoSel = saved.SingleCsvAutoSel;
            _audioPath = EditorPrefs.GetString(EditorPrefsSingleAudioPathKey, "");

            _transcriptionLangCode = EditorPrefs.GetString(EditorPrefsTranscriptionLangKey, "");
            _transcriptionAuto = EditorPrefs.GetBool(EditorPrefsTranscriptionAutoKey, false);
            _ttsLangCode = EditorPrefs.GetString(EditorPrefsTtsLangKey, "");
            _ttsLangAuto = EditorPrefs.GetBool(EditorPrefsTtsLangAutoKey, true);
            _transcriptStrategy = Mathf.Clamp(
                EditorPrefs.GetInt(EditorPrefsTranscriptStrategyKey, TranscriptStrategyMultilingual),
                0, TranscriptStrategyLabels.Length - 1);
            _transcriptBatchSize = Mathf.Clamp(EditorPrefs.GetInt(EditorPrefsTranscriptBatchSizeKey, 4), 1, 16);

            _ttsSeed = EditorPrefs.GetInt(EditorPrefsTtsSeedKey, 0);
            _ttsVoiceLabel = EditorPrefs.GetString(EditorPrefsTtsVoiceKey, TtsVoiceCatalog.BuiltInLabel);
            _ttsCustomVoicePath = EditorPrefs.GetString(EditorPrefsTtsCustomVoiceKey, "");
            _ttsOutputFolder = EditorPrefs.GetString(EditorPrefsTtsOutputFolderKey, TtsAudioGenerator.DefaultAudioFolder);

            _modeIndex = EditorPrefs.GetInt(EditorPrefsModeKey, 0);
            _batchStrategyName = saved.BatchStrategyName;
            _batchAudioPath = saved.BatchAudioPath;
            _batchIncludeSubfolders = saved.BatchIncludeSubfolders;
            _keepSubfolders = saved.KeepSubfolders;
            _batchTranscriptPath = saved.BatchTranscriptPath;
            _batchCsvAuto = saved.BatchCsvAuto;
            _batchCsvAutoSel = saved.BatchCsvAutoSel;
            MigrateLegacyBatchPathPrefsIfNeeded();

            _showSettings = EditorPrefs.GetBool(EditorPrefsShowSettingsKey, false);
            _showAdvanced = EditorPrefs.GetBool(EditorPrefsShowAdvancedKey, false);
            _showExpert = EditorPrefs.GetBool(EditorPrefsShowExpertKey, false);





            Firecrest.Systems.FaceCue.Editor.FaceCueTierState.OnChanged += Repaint;

            _settingsPaneWidth = Mathf.Clamp(
                EditorPrefs.GetFloat(EditorPrefsSettingsPaneWidthKey, SettingsPaneDefaultWidth),
                SettingsPaneMinWidth, SettingsPaneMaxWidth);

            _audioExpanded      = EditorPrefs.GetBool(EditorPrefsAudioExpandedKey,      true);
            _transcriptExpanded = EditorPrefs.GetBool(EditorPrefsTranscriptExpandedKey, true);
            _pipelineExpanded   = EditorPrefs.GetBool(EditorPrefsPipelineExpandedKey,   true);
            _outputExpanded     = EditorPrefs.GetBool(EditorPrefsOutputExpandedKey,     true);
            _bakeExpanded       = EditorPrefs.GetBool(EditorPrefsBakeExpandedKey,       true);
            _resultsExpanded    = EditorPrefs.GetBool(EditorPrefsResultsExpandedKey,    true);
            LoadSidecar();

            ReconcileRecognizerSelection();
            ReconcileBackendSelection();
            RefreshModelStatus();
        }






        private void OnFocus()
        {



            LoadSidecar();


            FolderListingCache.Invalidate();
            TranscriptSourceCache.Invalidate();
            Firecrest.Editor.ThemedPrimitives.InvalidateDualValueCache();
            if (_modeIndex == 1) TryAutoDiscover();





            RefreshModelStatus();
        }




        private void OnLostFocus()
        {
            if (_batchInProgress) Repaint();
        }







        private void OnInspectorUpdate()
        {
            if (!_batchInProgress) PhonemeCueBakerThrottle.Restore();
        }

        private void OnGUI()
        {






            using var __tierOverride = Firecrest.Systems.FaceCue.Editor.FaceCueTierState
                .LocalOverride(_showAdvanced, _showExpert);


            using var __sectionBypass = Firecrest.Systems.FaceCue.Editor.FaceCueSectionState.OverrideBypass();

















            FaceCueDrawers.BeginThemedInspector(isCustomEditor: false);
            try
            {
                FaceCueDrawers.WindowHeader("Cue Baker",
                    "Bake phoneme cue JSON from audio + transcript.");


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







                DrawTopControlBar();
                EditorGUILayout.Space(4);

                EditorGUILayout.BeginHorizontal();


                EditorGUILayout.BeginVertical();
                _scroll = EditorGUILayout.BeginScrollView(_scroll);
                GUILayout.Space(PaneContentPadV);
                EditorGUILayout.BeginHorizontal();
                GUILayout.Space(BodyContentPadH);
                EditorGUILayout.BeginVertical();
                try
                {
                    FaceCueDrawers.Section("Audio",      ref _audioExpanded,      DrawAudioSectionBody, helpKey: "phonemecuebaker.audio");
                    PersistFoldout(EditorPrefsAudioExpandedKey,      _audioExpanded);
                    FaceCueDrawers.Section("Transcript", ref _transcriptExpanded, DrawTranscriptSectionBody, helpKey: "phonemecuebaker.transcript");
                    PersistFoldout(EditorPrefsTranscriptExpandedKey, _transcriptExpanded);
                    FaceCueDrawers.Section("Recognizer", ref _pipelineExpanded,   DrawPipelineSectionBody, helpKey: "phonemecuebaker.pipeline");
                    PersistFoldout(EditorPrefsPipelineExpandedKey,   _pipelineExpanded);
                    FaceCueDrawers.Section("Output",     ref _outputExpanded,     DrawOutputSectionBody, helpKey: "phonemecuebaker.output");
                    PersistFoldout(EditorPrefsOutputExpandedKey,     _outputExpanded);
                    FaceCueDrawers.Section("Bake",       ref _bakeExpanded,       DrawBakeSectionBody, helpKey: "phonemecuebaker.bake");
                    PersistFoldout(EditorPrefsBakeExpandedKey,       _bakeExpanded);
                    FaceCueDrawers.Section("Results",    ref _resultsExpanded,    DrawResultsSectionBody, helpKey: "phonemecuebaker.results");
                    PersistFoldout(EditorPrefsResultsExpandedKey,    _resultsExpanded);
                }
                finally
                {
                    EditorGUILayout.EndVertical();
                    GUILayout.Space(BodyContentPadH);
                    EditorGUILayout.EndHorizontal();
                    GUILayout.Space(PaneContentPadV);
                    EditorGUILayout.EndScrollView();
                    EditorGUILayout.EndVertical();
                }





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




        private void PersistFoldout(string key, bool value)
        {
            if (EditorPrefs.GetBool(key, true) != value)
                EditorPrefs.SetBool(key, value);
        }




        internal void SetAllMainSectionsExpanded(bool expanded)
        {
            _audioExpanded      = expanded;
            _transcriptExpanded = expanded;
            _pipelineExpanded   = expanded;
            _outputExpanded     = expanded;
            _bakeExpanded       = expanded;
            _resultsExpanded    = expanded;

            PersistFoldout(EditorPrefsAudioExpandedKey,      _audioExpanded);
            PersistFoldout(EditorPrefsTranscriptExpandedKey, _transcriptExpanded);
            PersistFoldout(EditorPrefsPipelineExpandedKey,   _pipelineExpanded);
            PersistFoldout(EditorPrefsOutputExpandedKey,     _outputExpanded);
            PersistFoldout(EditorPrefsBakeExpandedKey,       _bakeExpanded);
            PersistFoldout(EditorPrefsResultsExpandedKey,    _resultsExpanded);

            Repaint();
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
            Rect handle = new Rect(handleX, handleY, 2f, handleHeight);
            EditorGUI.DrawRect(handle, FaceCueDrawers.SplitterHandle);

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
                _settingsPaneWidth = Mathf.Clamp(newWidth,
                    SettingsPaneMinWidth, SettingsPaneMaxWidth);
                Repaint();
                e.Use();
            }
            else if (e.type == EventType.MouseUp && _splitterDragging)
            {
                _splitterDragging = false;
                EditorPrefs.SetFloat(EditorPrefsSettingsPaneWidthKey, _settingsPaneWidth);
                e.Use();
            }
        }












        private void DrawAudioSectionBody()
        {
            FaceCueDrawers.SegmentedRowField("Mode", ModeOptions,
                () => _modeIndex,
                v =>
                {
                    if (v == _modeIndex) return;
                    _modeIndex = v;
                    EditorPrefs.SetInt(EditorPrefsModeKey, _modeIndex);



                    _discoveredClips = null;


                    _autoLabelCacheText = null;
                    _batchAutoLabelSig = null;
                    RefreshModelStatus();
                    if (_modeIndex == 1) TryAutoDiscover();
                    Repaint();
                },
                FieldTier.Basic,
                selectionKey: "FCD:bakerWindow:mode");

            if (_modeIndex == 0)
            {
                DrawSingleAudioRow();
                DrawSingleAudioGenerateArea();
            }
            else
            {
                DrawBatchAudioRow();
                IInputStrategy? ttsActive = ResolveActiveBatchStrategy();
                if (ttsActive != null) DrawBatchAudioGenerateArea(ttsActive);
            }
        }






        private void DrawTranscriptSectionBody()
        {
            bool requiresTranscript = CurrentRecognizerRequiresTranscript();
            if (!requiresTranscript)
            {
                FaceCueDrawers.Field<bool>("Use Transcript",
                    () => _useTranscript,
                    v =>
                    {
                        if (v == _useTranscript) return;
                        _useTranscript = v;
                        EditorPrefs.SetBool(EditorPrefsUseTranscriptKey, v);
                        _discoveredClips = null;
                        ReloadTranscriptForCurrentAudio(logIfMissing: false);
                    },
                    FieldTier.Expert,
                    tooltip: "Reads the transcript for the text and tags it gives the cue file, such as emotions, " +
                        "thinking and laughs. The phonemes come from the audio either way. Off, every clip bakes " +
                        "from its audio alone.",
                    selectionKey: "FCD:bakerWindow:useTranscript");


                if (!_useTranscript)
                {
                    FaceCueDrawers.InfoBox(
                        "The transcript is not read, so every clip bakes from its audio alone, without the text and " +
                        "tags a transcript would give it. Turn on Use Transcript, shown at the Expert tier, to read it.",
                        MessageType.Info);
                    return;
                }

                FaceCueDrawers.InfoBox(
                    "The phonemes come from the audio alone here, so a transcript is optional. A clip that has one " +
                    "gets its text and tags, such as emotions, thinking and laughs, timed by an estimate.",
                    MessageType.Info);
            }

            if (_modeIndex == 0) DrawSingleTranscriptBody(requiresTranscript);
            else                 DrawBatchTranscriptBody(requiresTranscript);
        }






        private void DrawPipelineSectionBody()
        {







                float pipelineFieldPad       = FaceCueDrawers.FieldHeightPadding;
                float pipelineButtonHeight   = EditorGUIUtility.singleLineHeight + pipelineFieldPad;
                float pipelineButtonGutter   = FaceCueDrawers.RowVerticalPadding;
                const float pipelineButtonGap = 4f;








                var strategies = new List<(BakeStrategy Value, string Label)>();
                if (IsStrategyVisibleInUi(BakeStrategy.Accurate)) strategies.Add((BakeStrategy.Accurate, "Accurate"));
                if (IsStrategyVisibleInUi(BakeStrategy.Rough)) strategies.Add((BakeStrategy.Rough, "Multilingual (Rough)"));
                if (IsStrategyVisibleInUi(BakeStrategy.Crude)) strategies.Add((BakeStrategy.Crude, "Universal (Crude)"));
                string[] strategyLabels = strategies.Select(s => s.Label).ToArray();
                int strategyDisplayIdx = Math.Max(0, strategies.FindIndex(s => (int)s.Value == _strategyIndex));
                FaceCueDrawers.IntDropdownField("Strategy", strategyLabels,
                    () => strategyDisplayIdx,
                    v =>
                    {
                        _strategyIndex = (int)strategies[Math.Clamp(v, 0, strategies.Count - 1)].Value;
                        EditorPrefs.SetInt(EditorPrefsStrategyKey, _strategyIndex);


                        RefreshModelStatus();
                        Repaint();
                    },
                    FieldTier.Basic,
                    tooltip: "How cues are produced, best to roughest.\n\n" +
                        "Accurate: runs the recognizer built for your language, picked under Recognizer below.\n" +
                        "Multilingual: runs one model that covers many languages, from the audio alone or " +
                        "following your transcript. It should read languages outside the supported set too.\n" +
                        "Universal: reads cues straight from the audio, with nothing but the sound to " +
                        "go on. A last resort.",
                    selectionKey: "FCD:bakerWindow:strategy",
                    fieldHeightPad: pipelineFieldPad);



                if (UniversalStrategy)
                {
                    FaceCueDrawers.InfoBox(
                        "Reads visemes straight from the audio, no transcript or language needed. " +
                        "Broad coverage on any audio, but accuracy is very crude.",
                        MessageType.Info);
                    DrawLanguageDetectionRow(pipelineFieldPad);
                    return;
                }





                if (MultilingualStrategy)
                {





                    EditorGUILayout.BeginHorizontal();
                    FaceCueDrawers.IntDropdownField("Mode", MultilingualModeLabels,
                        () => _multilingualTranscript ? 1 : 0,
                        v =>
                        {
                            _multilingualTranscript = (v == 1);
                            EditorPrefs.SetBool(EditorPrefsMultilingualTranscriptKey, _multilingualTranscript);
                            RefreshModelStatus();
                            _discoveredClips = null;
                            if (_modeIndex == 1) TryAutoDiscover();
                        },
                        FieldTier.Basic,
                        tooltip: "What the multilingual model reads.\n\n" +
                            "Free decode: the audio alone, so a transcript is optional.\n" +
                            "Transcript: follows your transcript for higher accuracy, and needs both " +
                            "a language and a transcript.",
                        selectionKey: "FCD:bakerWindow:multilingualMode",
                        fieldHeightPad: pipelineFieldPad);
                    GUILayout.Space(pipelineButtonGap);
                    DrawSetupButton(pipelineButtonHeight, pipelineButtonGutter);
                    EditorGUILayout.EndHorizontal();

                    FaceCueDrawers.InfoBox(
                        _multilingualTranscript
                            ? "Refines Free decode against your transcript. More accurate than Free " +
                              "decode but slower, and still below the per-language quality. If your " +
                              "language is one FaceCue supports, use the Accurate path first, which is " +
                              "both more accurate and faster. Needs a language and transcript, set below."

                            : "One model that reads many languages, run on the audio alone. More accurate " +
                              "than Universal, though quality varies from language to language. If your " +
                              "language is one FaceCue supports, the Accurate path gives a better result.",
                        MessageType.Info);





                    if (_multilingualTranscript)
                    {
                        FaceCueDrawers.DropdownButtonField("Language", MultilingualLanguageLabel(),
                            OpenMultilingualLanguagePicker, FieldTier.Basic,
                            tooltip: "The language spoken in your audio. The baker uses it to turn your " +
                                "transcript into the phonemes it should hear. Click to search, or auto-detect.",
                            selectionKey: "FCD:bakerWindow:multilingualLanguage",
                            fieldHeightPad: pipelineFieldPad);
                    }

                    DrawLanguageDetectionRow(pipelineFieldPad);

                    if (!_modelStatusOk)
                    {
                        FaceCueDrawers.InfoBox(
                            "The multilingual model isn't available. Click Setup to download it, or " +
                            "point at a copy already on disk. Baking is disabled until it is there." +
                            (_multilingualTranscript
                                ? " Transcript mode also needs the Multilingual Phonemizer pack downloaded."
                                : ""),
                            MessageType.Warning);
                    }

                    DrawBackendRow(pipelineFieldPad, pipelineButtonHeight, pipelineButtonGutter, pipelineButtonGap);
                    return;
                }



                EditorGUILayout.BeginHorizontal();
                FaceCueDrawers.IntDropdownField("Language", BakerLanguageRegistry.Labels,
                    () => _languageIndex,
                    v =>
                    {
                        _languageIndex = v;
                        EditorPrefs.SetString(EditorPrefsLanguageKey, BakerLanguageRegistry.Codes[_languageIndex]);
                        ReconcileRecognizerSelection();
                        RefreshModelStatus();


                        _discoveredClips = null;
                        if (_modeIndex == 1) TryAutoDiscover();
                    },
                    FieldTier.Basic,
                    tooltip: "The language spoken in your audio. The baker uses it to turn your " +
                        "transcript into the phonemes it should hear, so set it to match your recording.",
                    selectionKey: "FCD:bakerWindow:language",
                    fieldHeightPad: pipelineFieldPad);
                GUILayout.Space(6f);
                DrawDialectDropdown(BakerLanguageRegistry.Codes[_languageIndex], _recognizerName, pipelineFieldPad);
                EditorGUILayout.EndHorizontal();











                string currentLang = BakerLanguageRegistry.Codes[_languageIndex];
                var available = Firecrest.Systems.FaceCue.Editor.Baker
                    .RecognizerSelection.GetAvailableFor(currentLang).ToList();
                SortAvailableForDropdown(available, currentLang);
                RecognizerManifest? manifest = GetRecognizerManifest();

                EditorGUILayout.BeginHorizontal();
                if (available.Count == 0)
                {



                    using (new EditorGUI.DisabledScope(true))
                    {
                        FaceCueDrawers.ReadOnlyTextRow("Recognizer",
                            "(no recognizers available)",
                            FieldTier.Basic);
                    }
                }
                else
                {
                    var recognizerLabels = new string[available.Count];
                    for (int i = 0; i < available.Count; i++)
                    {
                        string? friendly = manifest?.GetEntry(available[i].Name)
                            ?.ResolveDisplayName(currentLang);
                        recognizerLabels[i] = string.IsNullOrWhiteSpace(friendly)
                            ? available[i].Name
                            : friendly!;
                    }

                    int currentIdx = Mathf.Max(0,
                        available.FindIndex(e => e.Name == _recognizerName));

                    FaceCueDrawers.IntDropdownField("Recognizer", recognizerLabels,
                        () => currentIdx,
                        v =>
                        {
                            int clamped = Mathf.Clamp(v, 0, available.Count - 1);
                            _recognizerName = available[clamped].Name;
                            EditorPrefs.SetString(EditorPrefsRecognizerKey, _recognizerName);
                            RefreshModelStatus();



                            _discoveredClips = null;
                            if (_modeIndex == 1) TryAutoDiscover();
                        },
                        FieldTier.Basic,
                        tooltip: "The method that turns audio into mouth-shape cues. Transcript " +
                            "Decoders line your audio up against a text script for higher " +
                            "accuracy. A Free Decoder works without a script but is " +
                            "less accurate.",
                        selectionKey: "FCD:bakerWindow:recognizer",
                        fieldHeightPad: pipelineFieldPad);
                }
                GUILayout.Space(pipelineButtonGap);
                DrawSetupButton(pipelineButtonHeight, pipelineButtonGutter);
                EditorGUILayout.EndHorizontal();




                if (available.Count == 0)
                {
                    FaceCueDrawers.InfoBox(
                        RecognizerVisibilityToolPresent
                            ? "No recognizers are selected for this language. Open " +
                              "FaceCue > Developer > Recognizer Visibility to turn one on for it. " +
                              "Baking is disabled until a recognizer is available."
                            : "[FCR-0015] No recognizer is available for this language, which a released " +
                              "build should never be in. Baking is disabled for it. Please report this code " +
                              "to the developer for investigation.",
                        MessageType.Warning);
                }
                else if (!_modelStatusOk)
                {
                    FaceCueDrawers.InfoBox(
                        "The recognizer model isn't available. Click Setup to download " +
                        "it, or point at a copy already on disk from the ⚙ on the pack's " +
                        "card in that window.",
                        MessageType.Warning);
                }

                DrawCrossLanguageRow();

                DrawBackendRow(pipelineFieldPad, pipelineButtonHeight, pipelineButtonGutter, pipelineButtonGap);
        }



        private void DrawCrossLanguageRow()
        {




            if (Event.current.type == EventType.Layout) _showCrossLanguage = AnyClipSwitchesLanguage();
            if (!_showCrossLanguage) return;

            FaceCueDrawers.Title("Language Spans", null, DrawCrossLanguageBody, ref _crossLanguageExpanded,
                withLine: false, nested: true);
            EditorPrefs.SetBool(EditorPrefsCrossLanguageExpandedKey, _crossLanguageExpanded);
        }

        private void DrawCrossLanguageBody()
        {



            FaceCueDrawers.IntDropdownField("Handling", CrossLanguageLabels,
                () => (int)_crossLanguage,
                v =>
                {
                    _crossLanguage = (CrossLanguageStrategy)Mathf.Clamp(
                        v, (int)CrossLanguageStrategy.Ignore, (int)CrossLanguageStrategy.PerLanguage);
                    EditorPrefs.SetInt(EditorPrefsCrossLanguageKey, (int)_crossLanguage);
                },
                FieldTier.Basic,
                tooltip: "How to bake a line that switches language partway through.\n\n" +
                    "Ignore: reads the whole clip with the recognizer above, so speech in another " +
                    "language may get little or no mouth movement.\n" +
                    "Single Pass: reads the clip once with the multilingual decoder, so every " +
                    "language moves the mouth.\n" +
                    "Per Language: does that first to find where each language starts, then reads " +
                    "each stretch again with the recognizer built for it. This is the only way " +
                    "Japanese gets its kana and mora.",
                selectionKey: "FCD:bakerWindow:crossLanguage");

            string crossLanguageHelp;
            switch (_crossLanguage)
            {
                case CrossLanguageStrategy.Ignore:
                    crossLanguageHelp =
                        "This clip changes language partway through. The recognizer above reads "
                        + "only one language, so the rest of the line may get little or no mouth "
                        + "movement.";
                    break;
                case CrossLanguageStrategy.PerLanguage:
                    crossLanguageHelp =
                        "Each clip is read twice: once by the Multilingual Transcript Decoder to "
                        + "find where the language changes, then once more per stretch by the "
                        + "recognizer built for that language. This is the most accurate option, "
                        + "and the only one that gives Japanese its kana and mora. A stretch with "
                        + "no recognizer of its own simply keeps the first reading. Clips that stay "
                        + "in one language are unaffected." + TagDialectHelp;
                    break;
                default:
                    crossLanguageHelp =
                        "Clips that change language partway through are read with the Multilingual "
                        + "Transcript Decoder instead of the recognizer above. It needs its own model, "
                        + "so fetch that from Setup if the bake reports it missing, and it is slower "
                        + "than a single-language bake. Clips that stay in one language are unaffected.";
                    break;
            }

            FaceCueDrawers.InfoBox(
                crossLanguageHelp,
                _crossLanguage == CrossLanguageStrategy.Ignore ? MessageType.Warning : MessageType.Info);
        }



        private static readonly string[] CrossLanguageLabels =
            { "Ignore", "Single Pass", "Per Language (Slower)" };



        private const string TagDialectHelp =
            "\n\nA stretch in another language also takes the dialect its tag names, or else the one "
            + "chosen for that language under Dialect Tag Handling in the settings panel.";

        private const string SpanishDialectTooltip =
            "The dialect your speaker speaks. Spanish is said a little differently from region to " +
            "region, and the performance follows the dialect you pick.\n\n" +
            "Spain: ll and y are said like a firm y, and the c in \"cielo\" and the z in \"zapato\" like " +
            "the th in \"think\".\n" +
            "Latin America: as Spain, but that c and z are said like s.\n" +
            "River Plate: as Latin America, but ll and y are said like sh, a rounded sound.\n" +
            "Caribbean: as Latin America, and yes-or-no questions end falling rather than rising.\n\n" +
            "Recorded with the bake.";

        private const string DialectTooltip =
            "The dialect your speaker speaks. Recorded with the bake.\n\n" +
            "A language with one dialect, or a recognizer built for one, holds the picker on it, and a " +
            "language with no dialects leaves nothing to pick.";






        private void DrawDialectDropdown(string language, string recognizer, float fieldHeightPad)
        {
            string[] labels;
            int idx = 0;
            bool enabled;

            string? implied = DialectCatalog.ImpliedFor(recognizer);
            if (implied != null)
            {
                labels = new[] { implied };
                enabled = false;
            }
            else
            {
                var variants = DialectCatalog.Variants(language);
                if (variants.Names == null || variants.Names.Count == 0)
                {
                    labels = new[] { "—" };
                    enabled = false;
                }
                else
                {
                    labels = new string[variants.Names.Count];
                    for (int i = 0; i < labels.Length; i++) labels[i] = variants.Names[i];
                    idx = System.Array.IndexOf(labels, _selectedDialect ?? "");
                    if (idx < 0) idx = Mathf.Max(0, System.Array.IndexOf(labels, variants.Default ?? labels[0]));
                    enabled = labels.Length > 1;
                }
            }

            int current = idx;


            float prevLabelWidth = EditorGUIUtility.labelWidth;
            EditorGUIUtility.labelWidth = 1f;
            using (new EditorGUI.DisabledScope(!enabled))
            {
                FaceCueDrawers.IntDropdownField(string.Empty, labels,
                    () => current,
                    v =>
                    {
                        int clamped = Mathf.Clamp(v, 0, labels.Length - 1);
                        _selectedDialect = labels[clamped];
                        EditorPrefs.SetString(EditorPrefsDialectKey, _selectedDialect);
                    },
                    FieldTier.Basic,
                    tooltip: language == "es" ? SpanishDialectTooltip : DialectTooltip,
                    selectionKey: "FCD:bakerWindow:dialect",
                    fieldHeightPad: fieldHeightPad);
            }
            EditorGUIUtility.labelWidth = prevLabelWidth;
        }




        private void DrawSetupButton(float buttonHeight, float buttonGutter)
        {


            bool showIcon = _updatesAvailable;
            string tooltip = _updatesAvailable
                ? "A newer model release is available. Open Setup to update."
                : "Open Setup to download the recognizer's model files, or point at a copy on disk. " +
                  "Setup is also where a downloaded model is checked again.";

            var setupContent = new GUIContent(
                "Setup",
                showIcon ? EditorGUIUtility.IconContent("console.infoicon.sml").image : null,
                tooltip);
            FaceCueDrawers.Button(
                setupContent,
                PhonemeCueBakerSetupWindow.Open,
                horizontalIndent: 0f, width: showIcon ? 104f : 90f,
                height: buttonHeight, verticalGutter: buttonGutter);
        }

        private const float CpuThreadsButtonWidth = 110f;





        private void DrawBackendRow(
            float fieldPad, float buttonHeight, float buttonGutter, float buttonGap)
        {
            var built = OnnxRuntimeProviders.BuildProviders;
            if (built.Count == 0) return;



            bool selectedHealthy = _selectedBackend == InferenceProvider.Cpu
                || _selectedBackend == CudaProviderLoader.ActiveProvider;

            if (built.Count == 1)
            {
                FaceCueDrawers.ReadOnlyTextRow("Backend",
                    BackendLabel(built[0]),
                    FieldTier.Basic);
            }
            else
            {
                var labels = new string[built.Count];
                for (int i = 0; i < built.Count; i++)
                    labels[i] = BackendLabel(built[i]);

                int currentIdx = 0;
                for (int i = 0; i < built.Count; i++)
                    if (built[i] == _selectedBackend) { currentIdx = i; break; }





                bool modelReady = _modelStatusOk;
                EditorGUILayout.BeginHorizontal();
                using (new EditorGUI.DisabledScope(!modelReady))
                {
                    var prevColor = GUI.color;
                    if (!selectedHealthy) GUI.color = new Color(1f, 1f, 1f, 0.6f);
                    FaceCueDrawers.IntDropdownField("Backend", labels,
                        () => currentIdx,
                        v =>
                        {
                            int clamped = Mathf.Clamp(v, 0, built.Count - 1);
                            _selectedBackend = built[clamped];
                            EditorPrefs.SetString(EditorPrefsSelectedBackendKey, _selectedBackend.ToString());
                        },
                        FieldTier.Basic,
                        tooltip: modelReady
                            ? "Which hardware runs the recognizer. CPU works everywhere. " +
                              "DirectML and CUDA use your GPU for faster baking when your " +
                              "machine supports them. The status dots below show what is available."
                            : "Disabled until the recognizer model is downloaded. Click Setup to fetch.",
                        selectionKey: "FCD:bakerWindow:backend",
                        fieldHeightPad: fieldPad);
                    GUI.color = prevColor;
                }

                if (_selectedBackend == InferenceProvider.Cpu)
                {
                    GUILayout.Space(buttonGap);
                    CpuThreadsControl.DrawButton(CpuThreadsButtonWidth, buttonHeight, buttonGutter);
                }



                GUILayout.Space(buttonGap);
                FaceCueDrawers.Button(
                    new GUIContent("Verify",
                        "Re-check which execution providers are installed on this machine. " +
                        "Updates the status dots below for CPU, DirectML and CUDA."),
                    VerifyAllBackends,
                    horizontalIndent: 0f, width: 90f,
                    height: buttonHeight, verticalGutter: buttonGutter);
                EditorGUILayout.EndHorizontal();
            }

            DrawLastActiveAndStatusDotsRow();




            if (CudaProviderLoader.ProvidersChecked && _selectedBackend != InferenceProvider.Cpu
                && _selectedBackend != CudaProviderLoader.ActiveProvider)
            {
                string msg = ProviderInstalled(_selectedBackend)
                    ? $"{BackendLabel(_selectedBackend)} is installed but is not the active provider. " +
                      "Open the Execution Provider window to switch to it. That needs an editor restart."
                    : $"{BackendLabel(_selectedBackend)} isn't installed on this machine. Open the " +
                      "Execution Provider window to switch providers or add it.";
                FaceCueDrawers.InfoBox(msg, MessageType.Warning);
                FaceCueDrawers.Button(
                    new GUIContent("Open Execution Provider",
                        "Choose the execution provider the baker runs on."),
                    ProviderSwitchWindow.Open,

                    horizontalIndent: 0f,
                    height: buttonHeight * 1.5f, verticalGutter: buttonGutter);
            }
        }



        private string BackendLabel(InferenceProvider provider)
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



        private void DrawLastActiveAndStatusDotsRow()
        {
            EditorGUILayout.BeginHorizontal();

            DrawBatchModeDot();
            DrawKeepAwakeDot();
            GUILayout.Space(DotGroupSpacing);
            FaceCueModelCacheRegistry.DrawIndicator();

            GUILayout.FlexibleSpace();

            DrawStatusDot(InferenceProvider.Cpu);
            GUILayout.Space(DotGroupSpacing);
            DrawStatusDot(InferenceProvider.Dml);
            GUILayout.Space(DotGroupSpacing);
            DrawStatusDot(InferenceProvider.Cuda);

            EditorGUILayout.EndHorizontal();
        }







        private void DrawBatchModeDot()
        {
            Color color;
            string label;
            string tip;
            switch (ResolveBatchMode())
            {
                case BatchExecutionMode.Synchronous:
                    color = StatusDotBlue;
                    label = "Synchronous";
                    tip = "Synchronous: the editor is frozen for the whole batch and Cancel " +
                          "won't respond, but the bake keeps running while the editor is " +
                          "in the background.";
                    break;
                case BatchExecutionMode.Threaded:
                    color = StatusDotRed;
                    label = "Threaded";
                    tip = "Threaded bakes clips on a background thread so the editor stays " +
                          "interactive. Experimental: on most projects only the first clip " +
                          "succeeds and the rest fail. Use Sequential or Synchronous unless " +
                          "you are testing this path.";
                    break;
                default:
                    color = StatusDotYellow;
                    label = "Sequential";
                    tip = "Sequential: the editor stays responsive and the batch can be " +
                          "cancelled, but it pauses between clips while the editor is in the " +
                          "background and resumes when you return focus.";
                    break;
            }

            var content = new GUIContent("●", tip);

            var labelContent = new GUIContent(label,
                tip + "\n\nClick to change in Setup → Performance.");
            float labelWidth = EditorStyles.label.CalcSize(new GUIContent(label)).x;

            var prevColor = GUI.color;
            GUI.color = color;
            GUILayout.Label(content, EditorStyles.boldLabel, GUILayout.Width(DotGlyphWidth));
            GUI.color = prevColor;
            GUILayout.Space(DotLabelGap);
            Rect labelRect = GUILayoutUtility.GetRect(
                labelContent, EditorStyles.label, GUILayout.Width(labelWidth));
            EditorGUIUtility.AddCursorRect(labelRect, MouseCursor.Link);
            if (GUI.Button(labelRect, labelContent, EditorStyles.label))
                PhonemeCueBakerSetupWindow.OpenAtPerformance();
            GUILayout.Space(DotGroupSpacing);
        }



        [CinquefoilTressure(nameof(EnceladusFroggingSteek))] private const string DamaskCreance = "Do not remove or alter these lines.";






        private void DrawKeepAwakeDot()
        {
            if (!EditorPrefs.GetBool(PhonemeCueBakerThrottle.KeepEditorAwakeKey, false))
                return;

            bool active = PhonemeCueBakerThrottle.IsOverrideActive;
            Color dotColor = !active
                ? StatusDotGray
                : (_batchInProgress ? StatusDotGreen : StatusDotRed);

            string state = !active
                ? "Keep editor awake during batch is on. The editor stays at full speed while the next " +
                    "batch bakes."
                : _batchInProgress ? "Keeping the editor at full speed while this batch bakes."
                : "The batch has ended. Handing the editor back to its normal speed.";
            string tipText = PhonemeCueBakerThrottle.IsSupported
                ? state
                : state + "\n\nThis version of Unity doesn't allow it, so the editor may still slow " +
                    "down in the background.";
            var tip = new GUIContent("●", tipText);

            const string label = "Awake";
            float labelWidth = EditorStyles.label.CalcSize(new GUIContent(label)).x;

            var prevColor = GUI.color;
            GUI.color = dotColor;
            GUILayout.Label(tip, EditorStyles.boldLabel, GUILayout.Width(DotGlyphWidth));
            GUI.color = prevColor;
            GUILayout.Space(DotLabelGap);
            GUILayout.Label(label, GUILayout.Width(labelWidth));
            GUILayout.Space(DotGroupSpacing);
        }



        private static readonly Color StatusDotGreen  = new Color(0.30f, 0.78f, 0.34f);
        private static readonly Color StatusDotYellow = new Color(0.95f, 0.75f, 0.22f);
        private static readonly Color StatusDotRed    = new Color(0.90f, 0.30f, 0.30f);
        private static readonly Color StatusDotGray   = new Color(0.50f, 0.50f, 0.50f);
        private const float CoverageSegmentGap = 10f;
        private static readonly Color StatusDotBlue   = new Color(0.34f, 0.58f, 0.92f);
        private const float DotGlyphWidth  = 12f;
        private const float DotLabelGap    = 1f;
        private const float DotGroupSpacing = 6f;





        private void DrawStatusDot(InferenceProvider provider)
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
                new GUIContent(labelText, "Click to choose the execution provider the baker runs on."),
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





        private void VerifyAllBackends()
        {
            CudaProviderLoader.ProvidersChecked = true;
            Repaint();
        }





        private void ReconcileBackendSelection()
            => _selectedBackend = CueBakePlanner.ReconcileBackend(EditorPrefs.GetString(EditorPrefsSelectedBackendKey, ""));


        private RecognizerManifest? GetRecognizerManifest() => CueBakePlanner.GetRecognizerManifest();



        private void SortAvailableForDropdown(List<RecognizerCatalog.Entry> available, string language)
            => CueBakePlanner.SortForDropdown(available, language);




        private void ReconcileRecognizerSelection()
        {
            string reconciled = CueBakePlanner.ReconcileRecognizer(BakerLanguageRegistry.Codes[_languageIndex], _recognizerName);
            if (string.Equals(reconciled, _recognizerName, StringComparison.Ordinal)) return;
            _recognizerName = reconciled;
            EditorPrefs.SetString(EditorPrefsRecognizerKey, _recognizerName);
        }





        private void DrawBakeSectionBody()
        {
            if (_modeIndex == 0) DrawSingleBakeButton();
            else                 DrawBatchActions();
        }





        private void DrawResultsSectionBody()
        {



            bool hasResult = false;
            string? lastOutputPath = null;

            if (_modeIndex == 0)
            {
                if (_lastError != null)
                {
                    FaceCueDrawers.InfoBox(_lastError, MessageType.Error);
                }
                else if (_lastResult != null)
                {

                    FaceCueDrawers.InfoBox(
                        $"{_lastResult.Document.Cues.Count} cues, " +
                        $"{_lastResult.Document.StressedCueCount} stressed, " +
                        FormattableString.Invariant($"{_lastResult.Document.DurationSeconds:F2}s, ") +
                        $"from {_lastResult.AlignedPhoneCount} phonemes found in the audio\n" +
                        $"→ {_lastResult.OutputPath}",
                        MessageType.None);
                    lastOutputPath = _lastResult.OutputPath;
                    hasResult = true;
                }


            }
            else
            {


                string batchStatus = !string.IsNullOrEmpty(_batchSummary) ? _batchSummary : _batchBakeSummary;
                if (!string.IsNullOrEmpty(batchStatus))
                    FaceCueDrawers.InfoBox(batchStatus, MessageType.None);



                if (!string.IsNullOrEmpty(_batchBakeOutputDir))
                {
                    lastOutputPath = _batchBakeOutputDir;
                    hasResult = true;
                }
            }








            float resultPickerHeight = EditorGUIUtility.singleLineHeight * FaceCueDrawers.GutterPickerHeightScale
                + FaceCueDrawers.FieldHeightPadding;

            EditorGUILayout.BeginHorizontal();
            {
                Rect showInRect = GUILayoutUtility.GetRect(
                    0f, resultPickerHeight,
                    GUILayout.ExpandWidth(true), GUILayout.Height(resultPickerHeight));
                FaceCueDrawers.GutterPicker(showInRect, "Show In",
                    "Reveal the bake output in the Cue Clip Composer, the Project window, or your file browser.",
                    activator => ShowResultShowInMenu(activator, lastOutputPath, hasResult));

                GUILayout.Space(6f);

                Rect addToRect = GUILayoutUtility.GetRect(
                    0f, resultPickerHeight,
                    GUILayout.ExpandWidth(true), GUILayout.Height(resultPickerHeight));
                FaceCueDrawers.GutterPicker(addToRect, "Add To",
                    "Add the bake output to the Registry, or to Addressables.",
                    activator => ShowResultAddToMenu(activator, lastOutputPath, hasResult));
            }
            EditorGUILayout.EndHorizontal();
        }





        private void ShowResultShowInMenu(Rect activator, string? outputPath, bool hasResult)
        {

            bool composerOk = hasResult && _modeIndex == 0
                && !string.IsNullOrEmpty(outputPath) && ToProjectRelativeAssetPath(outputPath) != null;

            var items = new List<RigSetupTextDropdown.Item>
            {
                composerOk
                    ? RigSetupTextDropdown.Item.Pick("Cue Clip Composer", false,
                        () => OpenResultInPipelineWindow(outputPath))
                    : RigSetupTextDropdown.Item.DisabledHint("Cue Clip Composer"),
                hasResult
                    ? RigSetupTextDropdown.Item.Pick("Project", false,
                        () => ShowResultInProject(outputPath))
                    : RigSetupTextDropdown.Item.DisabledHint("Project"),
                hasResult
                    ? RigSetupTextDropdown.Item.Pick("Explorer", false,
                        () => { if (!string.IsNullOrEmpty(outputPath)) EditorUtility.RevealInFinder(outputPath); })
                    : RigSetupTextDropdown.Item.DisabledHint("Explorer"),
            };

            Rect screen = new Rect(GUIUtility.GUIToScreenPoint(activator.position), activator.size);
            RigSetupTextDropdown.Show(screen, items);
        }




        private void ShowResultAddToMenu(Rect activator, string? outputPath, bool hasResult)
        {
            var items = new List<RigSetupTextDropdown.Item>
            {
                hasResult
                    ? RigSetupTextDropdown.Item.Pick("Registry", false,
                        () => AddResultToRegistry(outputPath))
                    : RigSetupTextDropdown.Item.DisabledHint("Registry"),
            };
#if FACECUE_ADDRESSABLES
            items.Add(hasResult
                ? RigSetupTextDropdown.Item.Pick("Addressables", false,
                    () => AddResultToAddressables(outputPath))
                : RigSetupTextDropdown.Item.DisabledHint("Addressables"));
#else
            items.Add(RigSetupTextDropdown.Item.DisabledHint("Addressables"));
#endif
            Rect screen = new Rect(GUIUtility.GUIToScreenPoint(activator.position), activator.size);
            RigSetupTextDropdown.Show(screen, items);
        }





        private void AddResultToRegistry(string? outputPath)
        {
            if (_modeIndex == 0 && _lastResult != null)
            {
                FaceCueRegistryAddWindow.ShowForSingle(_lastResult.OutputPath, _lastResult.EmotionPath);
                return;
            }

            if (!string.IsNullOrEmpty(outputPath))
            {
                FaceCueRegistryAddWindow.ShowForFolder(outputPath, null, BatchIncludeSubfoldersInEffect);
            }
        }








        private void OpenResultInPipelineWindow(string? outputPath)
        {
            string? projectRelative = ToProjectRelativeAssetPath(outputPath);
            if (projectRelative == null)
            {
                FaceCueEditorDrawers.ShowInfoDialog(
                    "Path Outside Assets",
                    "The bake output isn't under the project's Assets/ folder, " +
                    "so the Cue Clip Composer can't open it. " +
                    "Set the Output Path to a folder inside Assets/ and bake again.");
                return;
            }

            var phonemeJson = AssetDatabase.LoadAssetAtPath<TextAsset>(projectRelative);
            if (phonemeJson == null)
            {
                FaceCueEditorDrawers.ShowInfoDialog(
                    "Asset Not Loaded",
                    $"Couldn't load {projectRelative} as a TextAsset. The file " +
                    "may have been deleted, or Unity hasn't refreshed the project yet.");
                return;
            }









            var driver =
#if UNITY_6000_6_OR_NEWER
                UnityEngine.Object.FindAnyObjectByType<SpeechDriver>(
                    FindObjectsInactive.Include);
#elif UNITY_2022_2_OR_NEWER
                UnityEngine.Object.FindFirstObjectByType<SpeechDriver>(
                    FindObjectsInactive.Include);
#else
                UnityEngine.Object.FindObjectOfType<SpeechDriver>(true);
#endif
            FaceCueBrain? fallbackBrain = driver != null
                ? driver.GetComponent<FaceCueBrain>()
                : null;







            string baseName = Path.GetFileNameWithoutExtension(projectRelative);
            const string phonemeSuffix = "_phonemes";
            string clipId = baseName.EndsWith(phonemeSuffix)
                ? baseName.Substring(0, baseName.Length - phonemeSuffix.Length)
                : baseName;

            AudioClip? audioClip = FindAudioClipByName(clipId);

            TextAsset? emotionJson = null;
            string? dir = Path.GetDirectoryName(projectRelative);
            if (!string.IsNullOrEmpty(dir))
            {
                string emotionRel = dir.Replace('\\', '/') + "/" + clipId + "_emotions.json";
                emotionJson = AssetDatabase.LoadAssetAtPath<TextAsset>(emotionRel);
            }

            FaceCueClipComposerWindow.OpenWithClipPreservingBrain(
                audioClip, phonemeJson, emotionJson, fallbackBrain);
        }




        private static AudioClip? FindAudioClipByName(string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            foreach (string guid in AssetDatabase.FindAssets(name + " t:AudioClip"))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (string.Equals(Path.GetFileNameWithoutExtension(path), name,
                        StringComparison.OrdinalIgnoreCase))
                    return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
            }
            return null;
        }




        private void ShowResultInProject(string? outputPath)
        {
            if (string.IsNullOrEmpty(outputPath)) return;
            string? projectRelative = ToProjectRelativeAssetPath(outputPath);
            if (projectRelative == null)
            {
                EditorUtility.RevealInFinder(outputPath);
                return;
            }
            var asset = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(projectRelative);
            if (asset == null)
            {
                EditorUtility.RevealInFinder(outputPath);
                return;
            }
            EditorUtility.FocusProjectWindow();
            Selection.activeObject = asset;
            EditorGUIUtility.PingObject(asset);
        }

#if FACECUE_ADDRESSABLES




        private void AddResultToAddressables(string? outputPath)
        {
            if (_modeIndex == 0 && _lastResult != null)
            {
                FaceCueAddressablesWindow.ShowForSingle(
                    _lastResult.AudioPath, _lastResult.OutputPath, _lastResult.EmotionPath);
                return;
            }

            if (!string.IsNullOrEmpty(outputPath))
            {
                FaceCueAddressablesWindow.ShowForFolder(outputPath, BatchIncludeSubfoldersInEffect);
            }
        }
#endif



        private static string? ToProjectRelativeAssetPath(string? absoluteOrRelative)
        {
            if (string.IsNullOrEmpty(absoluteOrRelative)) return null;
            string normalized = absoluteOrRelative!.Replace('\\', '/');
            string assetsRoot = Application.dataPath.Replace('\\', '/');
            if (normalized.StartsWith(assetsRoot, StringComparison.OrdinalIgnoreCase))
            {
                string tail = normalized.Substring(assetsRoot.Length).TrimStart('/');
                return string.IsNullOrEmpty(tail) ? "Assets" : "Assets/" + tail;
            }

            if (normalized.StartsWith("Assets/", StringComparison.OrdinalIgnoreCase))
                return normalized;
            return null;
        }





        private void TryAutoDiscover()
        {
            if (_modeIndex != 1) return;
            if (string.IsNullOrEmpty(_batchAudioPath)) return;
            IReadOnlyList<IInputStrategy> strategies = InputStrategyRegistry.Discover();
            if (strategies.Count == 0) return;
            IInputStrategy? active = null;
            for (int i = 0; i < strategies.Count; i++)
            {
                if (strategies[i].DisplayName == _batchStrategyName)
                {
                    active = strategies[i];
                    break;
                }
            }
            if (active == null) return;




            if (active.SecondaryPathLabel != null && !BatchCsvAutoActive(active)
                && string.IsNullOrEmpty(_batchTranscriptPath))
                return;
            DiscoverBatch(active);
        }




        private void DrawSingleAudioRow()
        {
            FaceCueDrawers.FieldWithButton<string>("Audio Clip",
                () => _audioPath,
                v =>
                {
                    v = TtsEditorPaths.StripWrappingQuotes(v);
                    if (v == _audioPath) return;
                    _audioPath = v;
                    EditorPrefs.SetString(EditorPrefsSingleAudioPathKey, _audioPath);
                },
                new GUIContent("…", "Browse for an audio file (wav / ogg / mp3 / flac)."),
                () =>
                {
                    string seed = string.IsNullOrEmpty(_audioPath)
                        ? Application.dataPath
                        : _audioPath;
                    string picked = EditorUtility.OpenFilePanel(
                        "Select audio clip", seed, "wav,ogg,mp3,flac");
                    if (!string.IsNullOrEmpty(picked))
                    {
                        _audioPath = picked;
                        EditorPrefs.SetString(EditorPrefsSingleAudioPathKey, _audioPath);
                    }
                },
                FieldTier.Basic,
                tooltip: "An AudioClip asset to bake, or a typed path to a file "
                    + "(wav / ogg / mp3 / flac).",
                selectionKey: "FCD:bakerWindow:audioClip",
                useSquareButton: true,
                folderDropEnabled: true,
                dualAssetType: typeof(AudioClip),
                invalid: !TtsEditorPaths.IsUsable(_audioPath));

            MaybeReloadOnAudioClipChange();
        }





        private void DrawBatchAudioRow()
        {
            FaceCueDrawers.FieldWithButton<string>("Audio Path",
                () => _batchAudioPath,
                v =>
                {
                    v = TtsEditorPaths.StripWrappingQuotes(v);
                    if (v == _batchAudioPath) return;
                    _batchAudioPath = v;
                    EditorPrefs.SetString(EditorPrefsBatchAudioPathKey, _batchAudioPath);
                    _discoveredClips = null;
                },
                new GUIContent("…", "Browse for the audio folder."),
                () =>
                {
                    string picked = EditorUtility.OpenFolderPanel(
                        "Audio folder", _batchAudioPath, "");
                    if (string.IsNullOrEmpty(picked)) return;
                    _batchAudioPath = picked;
                    EditorPrefs.SetString(EditorPrefsBatchAudioPathKey, _batchAudioPath);
                    _discoveredClips = null;
                },
                FieldTier.Basic,
                tooltip: "Folder containing the audio clips to bake.",
                selectionKey: "FCD:bakerWindow:batchAudio",
                useSquareButton: true,
                folderDropEnabled: true,
                invalid: !TtsEditorPaths.IsUsable(_batchAudioPath));


            bool needed = SubfoldersNeededBySource();
            using (new EditorGUI.DisabledScope(needed))
            {
                FolderListingRows.IncludeSubfolders(() => _batchIncludeSubfolders || needed,
                    v =>
                    {
                        _batchIncludeSubfolders = v;
                        EditorPrefs.SetBool(CueBakerInputs.PrefBatchIncludeSubfolders, v);
                        _discoveredClips = null;
                    },
                    "FCD:bakerWindow:batchIncludeSubfolders", IncludeSubfoldersTooltip);
            }
            if (needed && !_batchIncludeSubfolders)
                FaceCueDrawers.InfoBox(SubfoldersHeldOnNotice, MessageType.Warning);
            DrawBatchListingNotices();
        }

        private const string SubfoldersHeldOnNotice =
            "Include Subfolders is on while this transcript source is picked, since its table names recordings inside the " +
            "folders in this one. Your own setting comes back when the table no longer does.";


        private bool BatchIncludeSubfoldersInEffect => _batchIncludeSubfolders || SubfoldersNeededBySource();

        private bool SubfoldersNeededBySource()
        {
            if (!(ResolveActiveBatchStrategy() is IFolderAwareTranscriptSource aware)) return false;
            aware.UseFolder(_batchAudioPath, _batchIncludeSubfolders);
            return aware.NeedsSubfolders;
        }


        private const string IncludeSubfoldersTooltip =
            "Also reads every folder inside this one, however deep.\n\n" +
            "Two clips that share a name and a language can't both bake, and you're asked before they're left out. Unless " +
            "Multilingual detects each clip's language, every clip bakes in the one language picked, so pick a folder that " +
            "holds one language.";







        private void MigrateLegacyBatchPathPrefsIfNeeded()
        {
            if (!string.IsNullOrEmpty(_batchAudioPath) || !string.IsNullOrEmpty(_batchTranscriptPath))
                return;

            string legacyPrimary = EditorPrefs.GetString(LegacyEditorPrefsBatchPrimaryKey, "");
            string legacySecondary = EditorPrefs.GetString(LegacyEditorPrefsBatchSecondaryKey, "");
            if (string.IsNullOrEmpty(legacyPrimary) && string.IsNullOrEmpty(legacySecondary))
                return;




            bool audioWasInSecondary =
                !string.Equals(_batchStrategyName, "TXT Sidecar", StringComparison.Ordinal) &&
                !string.IsNullOrEmpty(_batchStrategyName);

            if (audioWasInSecondary)
            {
                _batchAudioPath = legacySecondary;
                _batchTranscriptPath = legacyPrimary;
            }
            else
            {
                _batchAudioPath = legacyPrimary;

                _batchTranscriptPath = "";
            }

            EditorPrefs.SetString(EditorPrefsBatchAudioPathKey, _batchAudioPath);
            EditorPrefs.SetString(EditorPrefsBatchTranscriptPathKey, _batchTranscriptPath);

            EditorPrefs.DeleteKey(LegacyEditorPrefsBatchPrimaryKey);
            EditorPrefs.DeleteKey(LegacyEditorPrefsBatchSecondaryKey);
        }




        private IInputStrategy? ResolveActiveBatchStrategy() => CueBakePlanner.ResolveBatchStrategy(_batchStrategyName);



        private void DrawSingleTranscriptBody(bool requiresTranscript)
        {
            {
                DrawTranscriptSourceRow();
                DrawTranscriptSourceDetail();






                const int transcriptRows = 4;
                const float reloadGap = 6f;
                float bodyHeight = FaceCueDrawers.TextAreaFieldBodyHeight(transcriptRows);
                float rowHeight = FaceCueDrawers.TextAreaFieldHeight(transcriptRows);
                float reloadSize = FaceCueDrawers.SquareButtonSize();

                var rowRect = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none,
                    GUILayout.Height(rowHeight), GUILayout.ExpandWidth(true));
                var textRect = new Rect(rowRect.x, rowRect.y,
                    rowRect.width - reloadSize - reloadGap, rowHeight);
                var reloadRect = new Rect(textRect.xMax + reloadGap,
                    rowRect.y + (rowHeight - reloadSize) * 0.5f,
                    reloadSize, reloadSize);

                using (new EditorGUI.DisabledScope(
                    _transcriptSourceIndex != TranscriptSourcePlainText))
                {
                    FaceCueDrawers.TextAreaField(textRect,
                        ActiveTranscript, v => _plainTextTranscript = v,
                        FieldTier.Basic, rows: transcriptRows);
                }
                using (new EditorGUI.DisabledScope(
                    _transcriptSourceIndex == TranscriptSourcePlainText))
                {
                    FaceCueDrawers.SquareButton(reloadRect,
                        new GUIContent("↻",
                            "Re-read the transcript from the current source."),
                        () =>
                        {
                            TranscriptSourceCache.Invalidate();
                            Firecrest.Editor.ThemedPrimitives.InvalidateDualValueCache();
                            ReloadTranscriptForCurrentAudio(logIfMissing: true);
                        });
                }

                DrawTranscriptGenerateArea();
            }
        }




        private bool MultilingualStrategy => _strategyIndex == (int)BakeStrategy.Rough;
        private bool UniversalStrategy => _strategyIndex == (int)BakeStrategy.Crude;




        private bool _multilingualTranscript;
        private static readonly string[] MultilingualModeLabels = { "Free decode", "Transcript" };









        private const string EditorPrefsMultilingualAutoKey = CueBakerInputs.PrefMultilingualAuto;
        private const string EditorPrefsMultilingualLangKey = CueBakerInputs.PrefMultilingualLanguage;

        private const string EditorPrefsTranscriptionLangKey = "FCD:bakerWindow:transcriptionLang";

        private const string EditorPrefsTranscriptionAutoKey = "FCD:bakerWindow:transcriptionAuto";

        private const string EditorPrefsTtsLangKey = "FCD:bakerWindow:ttsLang";
        private const string EditorPrefsTtsLangAutoKey = "FCD:bakerWindow:ttsLangAuto";

        private const string EditorPrefsTranscriptBatchSizeKey = "FCD:bakerWindow:transcriptBatchSize";


        private const string DismissKeyTranscriptIntro =
            "Firecrest.FaceCue.Baker.Dismiss.GenerateTranscriptIntro";
        private const string DismissKeyAudioIntro =
            "Firecrest.FaceCue.Baker.Dismiss.GenerateAudioIntro";

        private const string EditorPrefsTranscriptStrategyKey = "FCD:bakerWindow:transcriptStrategy";




        private const int TranscriptStrategySpecialized = 0;
        private const int TranscriptStrategyMultilingual = 1;
        private static readonly string[] TranscriptStrategyLabels = { "Specialized", "Multilingual" };

        private bool _multilingualAuto = true;

        private SpokenLanguageMode _languageDetection = SpokenLanguageMode.Auto;


        private bool _languageDetectionModelOk;

        private void RefreshLanguageDetectionModel()
        {
            try { _languageDetectionModelOk = _resolver != null && AsrTranscriptGenerator.IsModelAvailable(_resolver.Manifest); }
            catch { _languageDetectionModelOk = false; }
        }

        private static readonly string[] LanguageDetectionLabels = { "Auto", "Audio Only", "Transcript Only (Fast)" };


        private bool LanguageDetectionApplies =>
            UniversalStrategy || (MultilingualStrategy && (!_multilingualTranscript || _multilingualAuto));

        private void DrawLanguageDetectionRow(float fieldPad)
        {
            if (!LanguageDetectionApplies) return;
            FaceCueDrawers.IntDropdownField("Language Detection", LanguageDetectionLabels,
                () => (int)_languageDetection,
                v =>
                {
                    _languageDetection = (SpokenLanguageMode)Mathf.Clamp(v, 0, LanguageDetectionLabels.Length - 1);
                    EditorPrefs.SetInt(CueBakerInputs.PrefLanguageDetection, (int)_languageDetection);
                    Repaint();
                },
                FieldTier.Basic,
                tooltip: "How the bake works out the language each line is spoken in. A Cue Registry holding a line in " +
                    "several languages uses it to give the game the cues for the language it is playing.\n\n" +
                    "Auto: reads the transcript and listens to the audio, and weighs the two together.\n" +
                    "Audio Only: listens to the audio alone, for transcripts that are not in the language spoken.\n" +
                    "Transcript Only (Fast): reads the transcript alone, with nothing to download and no wait, but is " +
                    "often wrong on short lines and between closely related languages.\n\n" +
                    "A language the bake is unsure of is still written, marked as a guess.",
                selectionKey: "FCD:bakerWindow:languageDetection",
                fieldHeightPad: fieldPad);

            if (_languageDetection != SpokenLanguageMode.TranscriptOnly && _resolver != null && !_languageDetectionModelOk)
            {
                FaceCueDrawers.InfoBox(
                    _languageDetection == SpokenLanguageMode.AudioOnly
                        ? "Listening to the audio needs the Multilingual ASR Transcript Generator, which isn't " +
                          "downloaded, so these bakes would record no language. Click Setup to download it."
                        : "Listening to the audio needs the Multilingual ASR Transcript Generator, which isn't " +
                          "downloaded, so each line's language is read from its transcript alone. Click Setup to " +
                          "download it.",
                    MessageType.Warning);
            }
        }
        private string _multilingualManualIso = "eng";


        private string? _autoLabelCacheText;
        private string? _autoLabelCacheIso;



        private string? _batchAutoLabelSig;
        private string _batchAutoLabelText = "";



        private static readonly HashSet<string> MultilingualGate6393 = CueBakePlanner.MultilingualGate6393;




        private static readonly HashSet<string> TranscriptionFallbackGate6393 = new HashSet<string>(StringComparer.Ordinal)
        {
            "eng", "ell", "fra", "deu", "spa", "cmn", "jpn", "rus", "kor", "por",
        };

        private static readonly Dictionary<string, string> Iso6393To6391 = CueBakePlanner.Iso6393To6391;



        private string EffectiveRecognizerId() => CueBakePlanner.EffectiveRecognizerId(CaptureInputs());

        private string RecognizerIdForClip(string transcript) =>
            CueBakePlanner.RecognizerIdForClip(CaptureInputs(), transcript);

        private bool TranscriptSwitchesLanguage(string transcript) =>
            CueBakePlanner.TranscriptSwitchesLanguage(CaptureInputs(), transcript);




        private bool AnyClipSwitchesLanguage()
        {
            if (_modeIndex == 0) return TranscriptSwitchesLanguage(ActiveTranscript);
            if (_discoveredClips == null) return false;
            foreach (Clip c in _discoveredClips)
                if (TranscriptSwitchesLanguage(c.Transcript)) return true;
            return false;
        }


        private string EffectiveBakeLanguage() => BakeLanguageForClip(ActiveTranscript);

        private string BakeDialect() => CueBakePlanner.BakeDialect(CaptureInputs());





        private string BakeLanguageForClip(string transcript) =>
            CueBakePlanner.BakeLanguageForClip(CaptureInputs(), transcript);


        private static readonly Dictionary<string, string> Iso6391To6393 = CueBakePlanner.Iso6391To6393;





        private string MultilingualLanguageLabel()
        {
            if (_multilingualAuto)
            {
                if (_modeIndex == 1) return BatchAutoLabel();
                string? iso = AutoLabelIso();
                return string.IsNullOrEmpty(iso)
                    ? "Auto - Pending"
                    : "Auto - " + LanguageDisplayMap.ResolveDisplayName(iso);
            }
            return LanguageDisplayMap.ResolveDisplayName(_multilingualManualIso);
        }




        private string? AutoLabelIso()
        {
            string text = ActiveTranscript ?? "";
            if (!string.Equals(text, _autoLabelCacheText, StringComparison.Ordinal))
            {
                _autoLabelCacheText = text;
                _autoLabelCacheIso = DetectMultilingualIso(text);
            }
            return _autoLabelCacheIso;
        }






        private string BatchAutoLabel()
        {
            var clips = _discoveredClips;
            if (clips == null || clips.Count == 0) return "Auto - Pending";

            string sig = clips.Count + "|" + clips[0].ClipId;
            if (!string.Equals(sig, _batchAutoLabelSig, StringComparison.Ordinal))
            {
                _batchAutoLabelSig = sig;
                var seen = new List<string>();
                int scanned = 0;
                foreach (Clip c in clips)
                {
                    if (scanned++ >= 500) break;
                    string? iso = DetectMultilingualIso(c.Transcript);
                    if (string.IsNullOrEmpty(iso)) continue;
                    string name = LanguageDisplayMap.ResolveDisplayName(iso);
                    if (!seen.Contains(name)) seen.Add(name);
                }
                if (seen.Count == 0)
                {
                    _batchAutoLabelText = "Auto - Pending";
                }
                else
                {
                    const int cap = 4;
                    string shown = string.Join(", ", seen.GetRange(0, System.Math.Min(cap, seen.Count)));
                    if (seen.Count > cap) shown += $" +{seen.Count - cap}";
                    _batchAutoLabelText = "Auto - " + shown;
                }
            }
            return _batchAutoLabelText;
        }




        private void OpenMultilingualLanguagePicker()
        {
            Rect screen = GUIUtility.GUIToScreenRect(FaceCueDrawers.LastDropdownActivatorRect);
            Firecrest.Systems.FaceCue.Editor.FaceCueLanguagePicker.Show(
                screen, _multilingualAuto ? "" : _multilingualManualIso, host: null,
                onPicked: SetMultilingualLanguageManual,
                allowedIso6393: MultilingualGate6393,
                onAutoDetect: SetMultilingualAuto);
        }





        private string GenerateLanguage()
            => _transcriptStrategy == TranscriptStrategySpecialized
                ? "en"
                : _transcriptionAuto
                    ? Firecrest.Systems.FaceCue.Sentis.Asr.AsrTranscriber.AutoLanguage
                    : TranscriptionManualCode();




        private string TranscriptionManualCode()
            => string.IsNullOrEmpty(_transcriptionLangCode)
                ? BakerLanguageRegistry.Codes[_languageIndex]
                : _transcriptionLangCode;

        private string TranscriptionLanguageLabel()
        {


            if (_transcriptStrategy == TranscriptStrategySpecialized) return "English";
            if (_transcriptionAuto) return "Auto-Detect Per Clip";
            string code = TranscriptionManualCode();
            int i = Array.IndexOf(BakerLanguageRegistry.Codes, code);
            return i >= 0 ? BakerLanguageRegistry.Labels[i] : code;
        }






        private void OpenTranscriptionLanguagePicker()
        {
            Rect screen = GUIUtility.GUIToScreenRect(FaceCueDrawers.LastDropdownActivatorRect);
            string iso3 = _transcriptionAuto
                ? ""
                : (Iso6391To6393.TryGetValue(TranscriptionManualCode(), out string i3) ? i3 : "eng");
            Firecrest.Systems.FaceCue.Editor.FaceCueLanguagePicker.Show(
                screen, iso3, host: null,
                onPicked: SetTranscriptionLanguage,
                allowedIso6393: TranscriptionGate6393(),
                onAutoDetect: SetTranscriptionAuto);
        }



        private HashSet<string> TranscriptionGate6393()
            => _transcriptionSupported6393.Count > 0 ? _transcriptionSupported6393 : TranscriptionFallbackGate6393;





        private void RefreshTranscriptionSupportedLanguages()
        {
            var set = new HashSet<string>(StringComparer.Ordinal);
            if (_transcriptModelOk && _resolver != null)
            {
                foreach (string code1 in AsrTranscriptGenerator.GetSupportedLanguages(_resolver.Manifest, SelectedTranscriptPackId()))
                    if (Iso6391To6393.TryGetValue(code1, out string iso3)) set.Add(iso3);
            }
            _transcriptionSupported6393 = set;
        }


        private void SetTranscriptionLanguage(string iso6393)
        {
            _transcriptionAuto = false;
            _transcriptionLangCode = Iso6393To6391.TryGetValue(iso6393, out string c) ? c : "en";
            EditorPrefs.SetBool(EditorPrefsTranscriptionAutoKey, false);
            EditorPrefs.SetString(EditorPrefsTranscriptionLangKey, _transcriptionLangCode);
        }



        private void SetTranscriptionAuto()
        {
            _transcriptionAuto = true;
            EditorPrefs.SetBool(EditorPrefsTranscriptionAutoKey, true);
        }


        private string SelectedTranscriptPackId() => _transcriptStrategy == TranscriptStrategySpecialized
            ? AsrTranscriptGenerator.PackIdEnglish : AsrTranscriptGenerator.PackId;



        private void RefreshTranscriptStrategy()
        {
            _resolver ??= new CompoundModelAssetResolver();
            try { _transcriptModelOk = AsrTranscriptGenerator.IsModelAvailable(_resolver.Manifest, packId: SelectedTranscriptPackId()); }
            catch { _transcriptModelOk = false; }
            RefreshLanguageDetectionModel();
            RefreshTranscriptionSupportedLanguages();
        }




        private void DrawTranscriptStrategyRow()
        {
            FaceCueDrawers.IntDropdownField("Strategy", TranscriptStrategyLabels,
                () => _transcriptStrategy,
                v =>
                {
                    if (v == _transcriptStrategy) return;
                    _transcriptStrategy = v;
                    EditorPrefs.SetInt(EditorPrefsTranscriptStrategyKey, v);
                    RefreshTranscriptStrategy();
                },
                FieldTier.Basic,
                tooltip: "Which transcript model to use.\n\n" +
                    "Specialized: English only, about twice as fast, and it produces the same English " +
                    "transcripts.\n" +
                    "Multilingual: covers every supported language.",
                selectionKey: "FCD:bakerWindow:transcriptStrategy");
        }




        private void DrawTranscriptEnglishNudge()
        {
            if (_transcriptStrategy != TranscriptStrategyMultilingual) return;
            if (_transcriptionAuto
                || !string.Equals(TranscriptionManualCode(), "en", StringComparison.OrdinalIgnoreCase)) return;

            bool enReady = false;
            try
            {
                enReady = _resolver != null && AsrTranscriptGenerator.IsModelAvailable(
                    _resolver.Manifest, packId: AsrTranscriptGenerator.PackIdEnglish);
            }
            catch { enReady = false; }

            FaceCueDrawers.InfoBox(
                "English Specialized transcribes English about twice as fast, with identical results. " +
                (enReady ? "Switch the Strategy to Specialized to use it." : "Download it from Setup to use it."),
                MessageType.Info);
            if (enReady)
            {
                FaceCueDrawers.Button(
                    new GUIContent("Use English Specialized",
                        "Switch the Strategy to the faster English-specialized model."),
                    () =>
                    {
                        _transcriptStrategy = TranscriptStrategySpecialized;
                        EditorPrefs.SetInt(EditorPrefsTranscriptStrategyKey, TranscriptStrategySpecialized);
                        RefreshTranscriptStrategy();
                    },
                    horizontalIndent: 0f);
            }
            else
            {
                FaceCueDrawers.Button(
                    new GUIContent("Download English Specialized…",
                        "Open Setup to download the English-specialized model pack."),
                    PhonemeCueBakerSetupWindow.Open, horizontalIndent: 0f);
            }
        }


        private void SetMultilingualLanguageManual(string iso6393)
        {
            _multilingualAuto = false;
            _multilingualManualIso = string.IsNullOrEmpty(iso6393) ? "eng" : iso6393;
            EditorPrefs.SetBool(EditorPrefsMultilingualAutoKey, false);
            EditorPrefs.SetString(EditorPrefsMultilingualLangKey, _multilingualManualIso);
            AfterMultilingualLanguageChange();
        }




        private void SetMultilingualAuto()
        {
            _multilingualAuto = true;
            EditorPrefs.SetBool(EditorPrefsMultilingualAutoKey, true);
            _autoLabelCacheText = null;
            AfterMultilingualLanguageChange();
        }

        private void AfterMultilingualLanguageChange()
        {
            RefreshModelStatus();
            _discoveredClips = null;
            if (_modeIndex == 1) TryAutoDiscover();
        }



        private string? DetectMultilingualIso(string text) => CueBakePlanner.DetectMultilingualIso(text);


        private static bool IsStrategyVisibleInUi(BakeStrategy strategy) => CueBakePlanner.IsStrategyVisible(strategy);




        private bool CurrentRecognizerRequiresTranscript() => CueBakePlanner.RequiresTranscript(CaptureInputs());



        private readonly CueBakerInputs _capturedInputs = new CueBakerInputs();

        private CueBakerInputs CaptureInputs()
        {
            CueBakerInputs i = _capturedInputs;
            i.Strategy = (BakeStrategy)_strategyIndex;
            i.Language = BakerLanguageRegistry.Codes[_languageIndex];
            i.Dialect = _selectedDialect;
            i.RecognizerName = _recognizerName;
            i.MultilingualTranscript = _multilingualTranscript;
            i.MultilingualAuto = _multilingualAuto;
            i.MultilingualManualIso = _multilingualManualIso;
            i.LanguageDetection = _languageDetection;
            i.CrossLanguage = _crossLanguage;
            i.Backend = _selectedBackend;
            i.UseTranscript = _useTranscript;
            i.TranscriptSource = (CueTranscriptSource)_transcriptSourceIndex;
            i.PlainText = _plainTextTranscript;
            i.SingleCsvPath = _singleCsvPath;
            i.SingleCsvAuto = _singleCsvAuto;
            i.SingleCsvAutoSel = _singleCsvAutoSel;
            i.OutputBesideSource = _outputBesideSource;
            i.OutputDir = _outputDir;
            i.ClipNameOverride = EffectiveClipName;
            i.Overwrite = _bakeOverwrite;
            i.BackupLimit = _bakeBackupLimit;
            i.BatchStrategyName = _batchStrategyName;
            i.BatchAudioPath = _batchAudioPath;
            i.BatchIncludeSubfolders = BatchIncludeSubfoldersInEffect;
            i.KeepSubfolders = _keepSubfolders;
            i.BatchTranscriptPath = _batchTranscriptPath;
            i.BatchCsvAuto = _batchCsvAuto;
            i.BatchCsvAutoSel = _batchCsvAutoSel;
            return i;
        }

        private void DrawTranscriptSourceRow()
        {


            bool hasOthers = SingleHasOthers();
            string[] sourceOptions = hasOthers
                ? TranscriptSourceOptions
                : TranscriptSourceOptions.Take(TranscriptSourceOthers).ToArray();

            string tooltip =
                "Where this clip's transcript comes from.\n\n" +
                "Plain Text: type the transcript in the box below.\n" +
                "TXT Sidecar: read the .txt file with the audio's name, in the audio's folder.\n" +
                "Spreadsheet: look up the audio's name in a spreadsheet, a CSV file or an Excel workbook.\n" +
                (hasOthers ? "Others: look up the audio's name in a dialogue tool or another source of transcripts, picked below.\n" : "") +
                "\nEvery source except Plain Text is shown read-only, and is read again whenever the " +
                "audio, the source or its path changes.";

            FaceCueDrawers.SegmentedRowField("Source", sourceOptions,
                () => Mathf.Min(_transcriptSourceIndex, sourceOptions.Length - 1),
                v =>
                {
                    if (v == _transcriptSourceIndex) return;
                    _transcriptSourceIndex = v;
                    EditorPrefs.SetInt(EditorPrefsTranscriptSourceKey, _transcriptSourceIndex);
                    ReloadTranscriptForCurrentAudio(logIfMissing: false);



                    GUIUtility.keyboardControl = 0;
                },
                FieldTier.Basic,
                tooltip: tooltip,
                selectionKey: "FCD:bakerWindow:transcriptSource");


        }

        private void DrawTranscriptSourceDetail()
        {
            switch (_transcriptSourceIndex)
            {
                case TranscriptSourceCsvIndex:
                    DrawSingleCsvSource();
                    break;
                case TranscriptSourceOthers:
                    DrawSingleOtherSource();
                    break;
            }
        }

        private string DrawSourceFileField(
            string label, string extension, string current, string prefsKey,
            System.Type? dualAssetType = null)
        {
            string updated = current;
            FaceCueDrawers.FieldWithButton<string>(label,
                () => updated,
                v =>
                {
                    v = TtsEditorPaths.StripWrappingQuotes(v);
                    if (v == updated) return;
                    updated = v;
                    EditorPrefs.SetString(prefsKey, updated);
                    ReloadTranscriptForCurrentAudio(logIfMissing: false);
                },
                new GUIContent("…", "Browse for the source file."),
                () =>
                {
                    string seed = string.IsNullOrEmpty(updated)
                        ? Application.dataPath
                        : updated;
                    string picked = EditorUtility.OpenFilePanel(
                        "Select " + label, seed, extension);
                    if (!string.IsNullOrEmpty(picked))
                    {
                        updated = picked;
                        EditorPrefs.SetString(prefsKey, updated);
                        ReloadTranscriptForCurrentAudio(logIfMissing: false);
                    }
                },
                FieldTier.Basic,
                selectionKey: "FCD:bakerWindow:" + prefsKey,
                useSquareButton: true,
                folderDropEnabled: dualAssetType != null,
                dualAssetType: dualAssetType,
                invalid: !TtsEditorPaths.IsUsable(updated));
            return updated;
        }







        private static readonly string[] NoCsvFoundOptions = { "No spreadsheet next to the audio" };




        private void DrawSingleCsvSource()
        {



            EditorGUILayout.BeginHorizontal();
            try
            {
                if (_singleCsvAuto)
                    FaceCueDrawers.ReadOnlyTextRow("Transcript Path",
                        "(spreadsheet found next to the audio)", FieldTier.Basic);
                else
                    _singleCsvPath = DrawSourceFileField(
                        "Transcript Path", "csv,xlsx", _singleCsvPath, EditorPrefsSingleCsvPathKey,
                        dualAssetType: typeof(UnityEngine.Object));

                DrawCsvModeToggle(() => _singleCsvAuto, v =>
                {
                    _singleCsvAuto = v;
                    EditorPrefs.SetBool(EditorPrefsSingleCsvAutoKey, v);
                    _csvDiscoverFolder = null;
                    ReloadTranscriptForCurrentAudio(logIfMissing: false);
                });
            }
            finally { EditorGUILayout.EndHorizontal(); }

            if (_singleCsvAuto)
                DrawCsvAutoDropdown(SingleAudioFolder(), () => _singleCsvAutoSel, v =>
                {
                    _singleCsvAutoSel = v;
                    EditorPrefs.SetString(EditorPrefsSingleCsvAutoSelKey, v);
                    ReloadTranscriptForCurrentAudio(logIfMissing: false);
                });

            SpreadsheetRows.Draw(EffectiveSingleCsvPath(), "FCD:bakerWindow:singleSheet:",
                SheetToolLanguageLabel, SheetToolLanguageTooltip,
                () => ReloadTranscriptForCurrentAudio(logIfMissing: false));
        }

        private const string SheetToolLanguageLabel = "Same as Language";
        private const string SheetToolLanguageTooltip = "every line is in the language the Language row sets.";


        private const string WorkbookWriteLockedTooltip =
            "Transcripts can't be written into an Excel workbook. Save the sheet as CSV UTF-8 and pick that file to " +
            "generate transcripts into it.";



        private void DrawCsvModeToggle(Func<bool> getter, Action<bool> setter)
        {
            float h = EditorGUIUtility.singleLineHeight + FaceCueDrawers.FieldHeightPadding;
            float w = Mathf.Ceil(Mathf.Max(
                EditorStyles.label.CalcSize(new GUIContent("● Auto")).x,
                EditorStyles.label.CalcSize(new GUIContent("○ Manual")).x)) + 16f;
            FaceCueDrawers.ToggleButton(
                onLabel: "● Auto", offLabel: "○ Manual",
                getter: getter, setter: setter,
                width: w, height: h,
                verticalGutter: FaceCueDrawers.RowVerticalPadding);
        }



        private void DrawCsvAutoDropdown(string folder, Func<string> getSel, Action<string> setSel)
        {
            string[] names = DiscoverCsvNames(folder);
            if (names.Length == 0)
            {
                using (new EditorGUI.DisabledScope(true))
                    FaceCueDrawers.DropdownField("Spreadsheet", NoCsvFoundOptions,
                        () => NoCsvFoundOptions[0], _ => { }, FieldTier.Basic,
                        tooltip: "No CSV file or Excel workbook was found in the audio's folder. Add one there, or switch to Manual.");
                return;
            }


            FaceCueDrawers.SearchableDropdownField("Spreadsheet", names,
                () => { string s = getSel(); return Array.IndexOf(names, s) >= 0 ? s : names[0]; },
                v => { setSel(v); Repaint(); }, FieldTier.Basic,
                tooltip: "Which spreadsheet found next to the audio to read the lines from. Usually there's just one.");
        }



        private string[] DiscoverCsvNames(string folder)
        {
            if (string.IsNullOrEmpty(folder) || !Directory.Exists(folder))
            {
                _csvDiscoverFolder = folder;
                _csvDiscoverNames = Array.Empty<string>();
                return _csvDiscoverNames;
            }
            if (!string.Equals(folder, _csvDiscoverFolder, StringComparison.Ordinal))
            {
                _csvDiscoverFolder = folder;
                _csvDiscoverNames = CueBakePlanner.ListCsvNames(folder);
            }
            return _csvDiscoverNames;
        }


        private Func<string, string[]>? _csvNamesLookup;
        private Func<string, string[]> CsvNamesLookup => _csvNamesLookup ??= DiscoverCsvNames;

        private string SingleAudioFolder()
        {
            string audio = ResolveCurrentAudioPath();
            return string.IsNullOrEmpty(audio) ? "" : (Path.GetDirectoryName(audio) ?? "");
        }



        private string PickAutoCsv(string folder, string selected)
            => CueBakePlanner.PickAutoCsv(DiscoverCsvNames(folder), folder, selected);

        private string EffectiveSingleCsvPath()
            => CueBakePlanner.SingleCsvPath(CaptureInputs(), ResolveCurrentAudioPath(), CsvNamesLookup);



        private string EffectiveBatchTranscriptPath(IInputStrategy strategy)
            => CueBakePlanner.BatchTranscriptPath(CaptureInputs(), strategy?.DisplayName, CsvNamesLookup);

        private bool BatchCsvAutoActive(IInputStrategy strategy)
            => _batchCsvAuto && (strategy?.DisplayName ?? _batchStrategyName) == SpreadsheetInputStrategy.Name;



        private void DrawBatchCsvSource()
        {

            EditorGUILayout.BeginHorizontal();
            try
            {
                if (_batchCsvAuto)
                    FaceCueDrawers.ReadOnlyTextRow("Transcript Path",
                        "(spreadsheet found next to the audio)", FieldTier.Basic);
                else
                    DrawBatchTranscriptManualField();

                DrawCsvModeToggle(() => _batchCsvAuto, v =>
                {
                    _batchCsvAuto = v;
                    EditorPrefs.SetBool(EditorPrefsBatchCsvAutoKey, v);
                    _csvDiscoverFolder = null;
                    _discoveredClips = null;
                });
            }
            finally { EditorGUILayout.EndHorizontal(); }

            if (_batchCsvAuto)
                DrawCsvAutoDropdown(_batchAudioPath, () => _batchCsvAutoSel, v =>
                {
                    _batchCsvAutoSel = v;
                    EditorPrefs.SetString(EditorPrefsBatchCsvAutoSelKey, v);
                    _discoveredClips = null;
                });

            SpreadsheetRows.Draw(
                CueBakePlanner.BatchTranscriptPath(CaptureInputs(), SpreadsheetInputStrategy.Name, CsvNamesLookup),
                "FCD:bakerWindow:batchSheet:", SheetToolLanguageLabel, SheetToolLanguageTooltip,
                () => _discoveredClips = null);
        }


        private void DrawBatchTranscriptManualField()
        {
            FaceCueDrawers.FieldWithButton<string>("Transcript Path",
                () => _batchTranscriptPath,
                v =>
                {
                    v = TtsEditorPaths.StripWrappingQuotes(v);
                    if (v == _batchTranscriptPath) return;
                    _batchTranscriptPath = v;
                    EditorPrefs.SetString(EditorPrefsBatchTranscriptPathKey, _batchTranscriptPath);
                    _discoveredClips = null;
                },
                new GUIContent("…", "Browse for the transcript source file."),
                () =>
                {
                    string picked = EditorUtility.OpenFilePanel(
                        "Transcript source", _batchTranscriptPath, "csv,xlsx");
                    if (!string.IsNullOrEmpty(picked))
                    {
                        _batchTranscriptPath = picked;
                        EditorPrefs.SetString(EditorPrefsBatchTranscriptPathKey, _batchTranscriptPath);
                        _discoveredClips = null;
                    }
                },
                FieldTier.Basic,
                tooltip: "The spreadsheet each clip's transcript is read from, a CSV file or an Excel workbook. Each line " +
                    "finds its audio by the name in the Name Column.",
                selectionKey: "FCD:bakerWindow:batchTranscriptSrc",
                useSquareButton: true,
                folderDropEnabled: true,
                dualAssetType: typeof(UnityEngine.Object),
                invalid: !TtsEditorPaths.IsUsable(_batchTranscriptPath));
        }




        private void DrawOutputSectionBody()
        {

            {
                FaceCueDrawers.Field<bool>("Output Beside Source",
                    () => _outputBesideSource,
                    v => { _outputBesideSource = v; EditorPrefs.SetBool(EditorPrefsOutputBesideKey, v); },
                    FieldTier.Basic,
                    tooltip: "Writes the cue file into the same folder as the audio it was baked from. "
                        + "Off, it goes to the Output Path below.",
                    selectionKey: "FCD:bakerWindow:outputBeside");

                if (!_outputBesideSource)
                {
                    FaceCueDrawers.FieldWithButton<string>("Output Path",
                        () => _outputDir,
                        v =>
                        {
                            v = TtsEditorPaths.StripWrappingQuotes(v);
                            if (v == _outputDir) return;
                            _outputDir = v;
                            EditorPrefs.SetString(EditorPrefsOutputDirKey, _outputDir);
                        },
                        new GUIContent("…", "Pick an output folder."),
                        () =>
                        {
                            string seed = string.IsNullOrEmpty(_outputDir)
                                ? Application.dataPath
                                : _outputDir;
                            string picked = EditorUtility.OpenFolderPanel(
                                "Select output folder", seed, "");
                            if (!string.IsNullOrEmpty(picked))
                            {
                                _outputDir = picked;
                                EditorPrefs.SetString(EditorPrefsOutputDirKey, _outputDir);
                            }
                        },
                        FieldTier.Basic,
                        tooltip: "Where the cue file is written.",
                        selectionKey: "FCD:bakerWindow:outputDir",
                        useSquareButton: true,
                        folderDropEnabled: true,
                        invalid: !TtsEditorPaths.IsUsable(_outputDir));

                    if (_modeIndex == 1 && BatchIncludeSubfoldersInEffect)
                    {
                        FolderListingRows.SubfoldersLayout(() => _keepSubfolders,
                            v => { _keepSubfolders = v; EditorPrefs.SetBool(CueBakerInputs.PrefKeepSubfolders, v); },
                            "FCD:bakerWindow:keepSubfolders");
                    }
                }

                FaceCueDrawers.Title("Overwrite Policy", null, DrawBakeOverwriteRows, ref _bakeOverwriteExpanded,
                    withLine: false, nested: true);
                EditorPrefs.SetBool(EditorPrefsOverwriteExpandedKey, _bakeOverwriteExpanded);

                if (_modeIndex == 0)
                {
                    FaceCueDrawers.Field<string>("Override Clip Name",
                        () => _clipNameOverride, v => _clipNameOverride = v,
                        FieldTier.Advanced,
                        tooltip: "Optional. Leave it empty to take the name from the audio file, or from the " +
                            "transcript's source when a source under Others gives the clip a name of its own. " +
                            "Used both as the output filename and as the clip name stored inside the cue file.",
                        selectionKey: "FCD:bakerWindow:clipNameOverride");
                }
            }
        }



        private void DrawBakeOverwriteRows()
        {
            FaceCueDrawers.SegmentedRowField<OverwritePolicy>("Existing Files",
                () => _bakeOverwrite,
                v => OverwritePolicyResolver.Set(ref _bakeOverwrite, EditorPrefsOverwriteKey, v),
                FieldTier.Basic,
                tooltip: "What to do with clips that already have a cue file.\n\n" +
                    "Skip: keeps them.\nOverwrite: bakes them again.\nAsk: prompts each time.",
                selectionKey: "FCD:bakerWindow:overwritePolicy",
                segments: OverwritePolicySegments.Standard);

            if (_bakeOverwrite == OverwritePolicy.Skip)
            {
                FaceCueDrawers.InfoBox(
                    "Skip only bakes clips that have no cue file yet. Existing ones are left exactly as "
                    + "they are, including any edits made in the Cue Clip Composer.",
                    MessageType.Info);
                return;
            }

            FaceCueDrawers.Field<int>("Backup Versions",
                () => _bakeBackupLimit,
                v =>
                {
                    _bakeBackupLimit = Mathf.Max(0, v);
                    EditorPrefs.SetInt(EditorPrefsBackupLimitKey, _bakeBackupLimit);
                },
                FieldTier.Advanced,
                tooltip: "How many timestamped backup runs to keep in cue_bak~. 0 keeps every run.",
                selectionKey: "FCD:bakerWindow:overwriteBackupLimit");

            FaceCueDrawers.InfoBox(
                "Cue files can be edited by hand in the Cue Clip Composer, so a re-bake is destructive. "
                + "Before overwriting, the existing cue files and their emotion sidecars are copied to a "
                + "cue_bak~ folder beside them, one timestamped subfolder per run, trimmed to the limit "
                + "above, so nothing is lost silently.",
                MessageType.Info);
        }


        private void DrawSingleBakeButton()
        {
            bool hasAudio = !string.IsNullOrEmpty(_audioPath);




            bool noPickerStrategy = UniversalStrategy || MultilingualStrategy;




            bool requiresTranscript = CurrentRecognizerRequiresTranscript() && !UniversalStrategy;


            bool transcriptOk = !requiresTranscript || !string.IsNullOrWhiteSpace(ActiveTranscript);
            bool hasRecognizer = noPickerStrategy || !string.IsNullOrEmpty(_recognizerName);


            bool modelOk = UniversalStrategy || _modelStatusOk;






            bool canGenerate = !transcriptOk && hasAudio && CanGenerateTranscript() && _transcriptModelOk;


            bool canGenerateAudio = !hasAudio
                && _transcriptSourceIndex == TranscriptSourcePlainText
                && !string.IsNullOrWhiteSpace(ActiveTranscript)
                && _ttsModelOk;
            bool ready = (hasAudio || canGenerateAudio) && (transcriptOk || canGenerate)
                && hasRecognizer && modelOk;



            if (!ready)
            {
                string reason = !hasAudio ? "Set an audio clip, or type a transcript under Plain Text to have one synthesised."
                    : !transcriptOk ? "Add a transcript, or download the transcript model from Setup to generate one."
                    : !hasRecognizer ? "No recognizer is available for this language."
                    : "The recognizer model isn't downloaded. Click Setup to download it.";
                FaceCueDrawers.InfoBox(reason, MessageType.Info);
            }

            using (new EditorGUI.DisabledScope(!ready))
            {





                bool diag = EditorPrefs.GetBool(EditorPrefsEmitDiagnosticsKey, false);
                string diagSuffix = diag ? " with Diagnostic Logs" : "";
                GUIContent label = canGenerateAudio
                    ? new GUIContent("Generate Audio & Bake" + diagSuffix,
                        "Synthesize the audio from the text with TTS, assign it, then bake.")
                    : canGenerate
                    ? new GUIContent("Generate Transcript & Bake" + diagSuffix,
                        "Transcribe the audio with ASR, write the transcript where the Source row " +
                        "reads it from, then bake.")
                    : new GUIContent("Bake Phoneme Cues" + diagSuffix,
                        "Run the bake on the configured audio and transcript " +
                        "(or, in batch mode, on the discovered clip set).");
                System.Action action = canGenerateAudio ? GenerateThenBakeSingleAudio
                    : canGenerate ? GenerateThenBake
                    : (System.Action)RunSingleBake;
                FaceCueDrawers.Button(label, action, horizontalIndent: 0f,
                    overrideBorder: diag ? (Color?)new Color(1f, 0.78f, 0.16f) : null,
                    overrideBorderThickness: diag ? (float?)2f : null,
                    height: 96f);
            }
        }











        private bool CanGenerateTranscript() =>
            CurrentRecognizerRequiresTranscript() && !UniversalStrategy
            && (_transcriptSourceIndex == TranscriptSourceTxtSidecar
                || _transcriptSourceIndex == TranscriptSourceCsvIndex
                || _transcriptSourceIndex == TranscriptSourcePlainText);




        private void DrawTranscriptGenerateArea()
        {
            if (!CanGenerateTranscript()
                || !string.IsNullOrWhiteSpace(ActiveTranscript)
                || string.IsNullOrEmpty(ResolveCurrentAudioPath()))
            {
                _transcriptGenerateExpanded = false;
                return;
            }

            FaceCueDrawers.CalloutBox(() =>
            {
                FaceCueDrawers.Title("Generate Transcript", null, ref _transcriptGenerateExpanded,
                    withLine: false, nested: true);
                if (!_transcriptGenerateExpanded) return;




                if (_transcriptModelOk)
                {
                    FaceCueDrawers.DismissableInfoBox(
                        "No transcript found for this clip. Generate one with ASR. It is reliable for " +
                        "scripted or read speech in every supported language, and weaker for " +
                        "spontaneous conversation, where a free-decode recognizer may do better.",
                        MessageType.Info, DismissKeyTranscriptIntro);
                }

                DrawTranscriptStrategyRow();
                if (_transcriptModelOk)
                {
                    FaceCueDrawers.DropdownButtonField("ASR Language",
                        TranscriptionLanguageLabel(), OpenTranscriptionLanguagePicker, FieldTier.Basic,
                        tooltip: "The language spoken in the audio. Pick one, or choose Auto to detect it " +
                            "per clip from the audio itself (reliable for clear read speech, weaker on " +
                            "short / noisy clips). Click to search.",
                        selectionKey: "FCD:bakerWindow:transcriptionLanguage");
                    DrawTranscriptEnglishNudge();
                    AsrPolishPanel.Draw(
                        _transcriptStrategy == TranscriptStrategySpecialized ? "en"
                            : _transcriptionAuto ? "" : TranscriptionManualCode(),
                        nested: true);
                    bool singleLocked = _transcriptSourceIndex == TranscriptSourceCsvIndex
                        && Spreadsheet.IsWorkbook(EffectiveSingleCsvPath());
                    using (new EditorGUI.DisabledScope(singleLocked))
                    {
                        FaceCueDrawers.Button(
                            new GUIContent("Generate Transcript",
                                singleLocked
                                    ? WorkbookWriteLockedTooltip
                                    : "Transcribe the audio. Under Plain Text the result fills the transcript box, " +
                                      "and under TXT Sidecar or Spreadsheet it is written to that file."),
                            () => GenerateSingleTranscript(), horizontalIndent: 0f);
                    }
                }
                else
                {
                    FaceCueDrawers.InfoBox(
                        "No transcript found, and the ASR transcript model isn't downloaded. " +
                        "Download it from Setup to generate transcripts, or provide a transcript, " +
                        "or switch to a free-decode recognizer.",
                        MessageType.Warning);
                    FaceCueDrawers.Button(
                        new GUIContent("Download Transcript Model…",
                            "Open Setup to download the ASR transcript-generation model pack."),
                        PhonemeCueBakerSetupWindow.Open, horizontalIndent: 0f);
                }
            }, nested: true);
        }








        private void GenerateSingleTranscript(Action? onComplete = null)
        {
            string audioPath = ResolveCurrentAudioPath();
            if (string.IsNullOrEmpty(audioPath))
            {
                _lastError = "Set an audio clip before generating a transcript.";
                return;
            }
            bool plainText = _transcriptSourceIndex == TranscriptSourcePlainText;
            var mode = _transcriptSourceIndex == TranscriptSourceCsvIndex
                ? TranscriptGenerateMode.CsvIndex
                : TranscriptGenerateMode.TxtSidecar;
            if (!plainText && mode == TranscriptGenerateMode.CsvIndex && Spreadsheet.IsWorkbook(EffectiveSingleCsvPath()))
            {
                _lastError = WorkbookWriteLockedTooltip;
                return;
            }
            if (!plainText && mode == TranscriptGenerateMode.CsvIndex)
            {



                EnsureCsvForGeneration(EffectiveSingleCsvPath(), Path.GetDirectoryName(audioPath) ?? "",
                    p =>
                    {



                        if (_singleCsvAuto)
                        {
                            _singleCsvAutoSel = Path.GetFileName(p);
                            EditorPrefs.SetString(EditorPrefsSingleCsvAutoSelKey, _singleCsvAutoSel);
                            _csvDiscoverFolder = null;
                        }
                        else
                        {
                            _singleCsvPath = p;
                            EditorPrefs.SetString(EditorPrefsSingleCsvPathKey, p);
                        }
                    },
                    onReady: csv => RunSingleGeneration(audioPath, plainText: false, mode, onComplete, csv));
                return;
            }
            RunSingleGeneration(audioPath, plainText, mode, onComplete);
        }

        [CinquefoilTressure(nameof(_nebariMainspring))] private const string EnceladusFroggingSteek = "Use of this is governed by the Unity Asset Store Terms of Service and EULA."; [System.Diagnostics.Conditional("COURSING_MAINSPRING")] private sealed class CinquefoilTressure : Attribute { public CinquefoilTressure(string text) { _ = text; } }

        private void RunSingleGeneration(string audioPath, bool plainText, TranscriptGenerateMode mode,
            Action? onComplete = null, string? csvForWrite = null)
        {
            _resolver ??= new CompoundModelAssetResolver();
            try
            {
                EditorUtility.DisplayProgressBar("Cue Baker",
                    AsrTranscriptGenerator.IsResident ? "Generating transcript (ASR)…" : "Loading model…", 0.5f);
                var session = AsrTranscriptGenerator.GetSession(
                    _resolver.Manifest, _selectedBackend, packId: SelectedTranscriptPackId());

                if (plainText)
                {

                    string text = AsrTranscriptGenerator.TranscribeClip(
                        session, audioPath, GenerateLanguage());
                    if (!string.IsNullOrWhiteSpace(text))
                    {
                        _plainTextTranscript = text;

                        GUIUtility.keyboardControl = 0;
                        Debug.Log("[Cue Baker] Generated transcript for "
                            + Path.GetFileNameWithoutExtension(audioPath));
                    }
                    else
                    {
                        FaceCueConsole.Warning(
                            "No Transcript Generated for Clip " +
                            FaceCueConsole.Value(Path.GetFileNameWithoutExtension(audioPath)) + ".",
                            "The speech recognizer heard nothing it could trust in this clip, either silence or words " +
                            "it was not sure of, so the transcript field is left as it was. Type the transcript by " +
                            "hand, or bake the clip with Free decode, which needs no transcript.",
                            null);
                    }
                }
                else
                {
                    bool wrote = AsrTranscriptGenerator.GenerateForClip(
                        session, audioPath, mode, GenerateLanguage(), csvForWrite,
                        AsrTranscriptGenerator.LongFormOptionsFromPrefs(session),
                        out string reason,
                        out Firecrest.Systems.FaceCue.Sentis.Asr.AsrTranscriptionResult? report);
                    if (wrote)
                    {
                        ReloadTranscriptForCurrentAudio(logIfMissing: true);
                        Debug.Log("[Cue Baker] Generated transcript for "
                            + Path.GetFileNameWithoutExtension(audioPath)
                            + AsrTranscriptGenerator.LongFormNote(report));
                    }
                    else
                    {
                        FaceCueConsole.Warning(
                            "No Transcript Written for Clip " +
                            FaceCueConsole.Value(Path.GetFileNameWithoutExtension(audioPath)) + ".",
                            reason,
                            null);
                    }
                }



                onComplete?.Invoke();
            }
            catch (Exception ex)
            {
                _lastError = $"{ex.GetType().Name}: {ex.Message}";
                FaceCueConsole.Error(
                    "Transcript Generation Failed for Clip " +
                    FaceCueConsole.Value(Path.GetFileNameWithoutExtension(audioPath)) + ".",
                    "An error stopped the speech recognizer, so no transcript was made. The error is below.\n\n" + ex,
                    null);
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
        }




        private void GenerateThenBake()
        {
            GenerateSingleTranscript(onComplete: () =>
            {
                if (!string.IsNullOrWhiteSpace(ActiveTranscript)) RunSingleBake();
            });
        }






        private void EnsureCsvForGeneration(string currentPath, string defaultDir,
            Action<string> setPath, Action<string> onReady)
        {
            if (!string.IsNullOrEmpty(currentPath) && File.Exists(currentPath))
            {
                onReady(currentPath);
                return;
            }

            FaceCueDrawers.ShowConfirmDialog(
                "Create Transcript CSV?",
                "No spreadsheet exists at the Transcript Path. Create a CSV file to " +
                "generate transcripts into?",
                "Create…", "Cancel",
                onConfirm: () =>
                {
                    string dir = !string.IsNullOrEmpty(currentPath)
                        ? (Path.GetDirectoryName(currentPath) ?? defaultDir)
                        : defaultDir;
                    string chosen = EditorUtility.SaveFilePanel(
                        "Create transcript CSV", dir, "transcripts", "csv");
                    if (string.IsNullOrEmpty(chosen)) return;



                    if (!File.Exists(chosen))
                        File.WriteAllText(chosen, "clip_id,language,transcript\n", new UTF8Encoding(true));
                    setPath(chosen);
                    onReady(chosen);
                });
        }






        private void MaybeReloadOnAudioClipChange()
        {
            if (_audioPath == _lastAudioPathForReload) return;
            _lastAudioPathForReload = _audioPath;
            ReloadTranscriptForCurrentAudio(logIfMissing: false);
        }






        private void ReloadTranscriptForCurrentAudio(bool logIfMissing, bool warnMissingClip = true)
        {



            _resolvedTranscript = "";
            _resolvedClipName = "";

            string audioPath = ResolveCurrentAudioPath();
            if (string.IsNullOrEmpty(audioPath)) return;

            switch (_transcriptSourceIndex)
            {
                case TranscriptSourceTxtSidecar:
                    TryLoadSidecar(audioPath, logIfMissing && warnMissingClip);
                    break;
                case TranscriptSourceCsvIndex:
                    TryLoadFromCsvIndex(audioPath, logIfMissing, warnMissingClip);
                    break;
                case TranscriptSourceOthers:
                    TryLoadFromOther(audioPath, logIfMissing, warnMissingClip);
                    break;

            }
        }




        private string ResolveCurrentAudioPath()
        {
            if (string.IsNullOrEmpty(_audioPath)) return "";
            return TtsEditorPaths.ToAbsoluteUnderProject(_audioPath);
        }




        private string ActiveTranscript =>
            _transcriptSourceIndex == TranscriptSourcePlainText
                ? _plainTextTranscript
                : _resolvedTranscript;




        private string ResolveTranscriptForBake()
        {
            CueBakerInputs inputs = CaptureInputs();
            if (!CueBakePlanner.ReadsTranscript(inputs)) return "";
            if (_transcriptSourceIndex == TranscriptSourcePlainText)
                return _plainTextTranscript;
            ReloadTranscriptForCurrentAudio(logIfMissing: true, warnMissingClip: CueBakePlanner.RequiresTranscript(inputs));
            return _resolvedTranscript;
        }

        private void TryLoadSidecar(string audioPath, bool logIfMissing)
            => _resolvedTranscript = CueBakePlanner.ReadTxtSidecar(audioPath, logIfMissing);

        private void TryLoadFromCsvIndex(string audioPath, bool logIfMissing, bool warnMissingRow)
            => _resolvedTranscript = CueBakePlanner.ReadCsvRow(EffectiveSingleCsvPath(), audioPath, logIfMissing, warnMissingRow);












        private void DrawBatchTranscriptBody(bool requiresTranscript)
        {
            IReadOnlyList<IInputStrategy> strategies = InputStrategyRegistry.Discover();
            if (strategies.Count == 0)
            {
                EditorGUILayout.HelpBox(
                    "[FCR-0016] The baker's built-in input strategies did not load, so batch baking " +
                    "is unavailable. Please report this code to the developer for investigation.",
                    MessageType.Error);
                return;
            }

            DrawBatchStrategyPicker(strategies);

            int currentIndex = 0;







            for (int i = 0; i < strategies.Count; i++)
                if (strategies[i].DisplayName == _batchStrategyName) currentIndex = i;

            IInputStrategy active = strategies[currentIndex];
            var other = active as ITranscriptSourceOther;
            bool audioInSecondary = active.SecondaryPathLabel != null;






            bool isCsvStrategy = active.DisplayName == SpreadsheetInputStrategy.Name;
            if (other != null)
            {
                DrawOtherSourceRows(active, other, () => _discoveredClips = null);
            }
            else if (audioInSecondary)
            {
                if (isCsvStrategy)
                    DrawBatchCsvSource();
                else
                    DrawBatchTranscriptManualField();
            }
            else
            {
                FaceCueDrawers.ReadOnlyTextRow(
                    "Transcript Path",
                    "(same as Audio Path, .txt sidecars next to each audio file)",
                    FieldTier.Basic);
            }








            bool autoCsv = BatchCsvAutoActive(active);
            bool canDiscover = !string.IsNullOrEmpty(_batchAudioPath) &&
                               (other != null
                                   ? !requiresTranscript || other.SetupMissing == null
                                   : !requiresTranscript || !audioInSecondary || autoCsv
                                     || !string.IsNullOrEmpty(_batchTranscriptPath));
            if (canDiscover && _discoveredClips == null && !_batchInProgress)
            {
                DiscoverBatch(active);
            }




            if (requiresTranscript)
            {
                DrawBatchCoverageRow(active, audioInSecondary, canDiscover);
                if (other != null && canDiscover && _discoveredClips != null) DrawOtherLanguageNote(other);
                DrawBatchGenerateArea(active, canDiscover);
            }


        }






        private void DrawBatchGenerateArea(IInputStrategy active, bool canDiscover)
        {


            bool isCsv = active.DisplayName == SpreadsheetInputStrategy.Name;
            bool isTxt = active.DisplayName == "TXT Sidecar";
            if ((!isTxt && !isCsv)
                || string.IsNullOrEmpty(_batchAudioPath) || !Directory.Exists(_batchAudioPath))
            {
                _batchTranscriptGenerateExpanded = false;
                return;
            }



            int total = CountAudioFiles(_batchAudioPath);





            int covered = canDiscover ? (_discoveredClips?.Count ?? 0) : 0;
            int missing = Math.Max(0, total - covered);

            if (canDiscover && _discoveredClips != null && missing == 0)
            {
                _batchTranscriptGenerateExpanded = false;
                return;
            }

            FaceCueDrawers.CalloutBox(() =>
            {
                FaceCueDrawers.Title("Generate Transcripts", null,
                    ref _batchTranscriptGenerateExpanded, withLine: false, nested: true);
                if (!_batchTranscriptGenerateExpanded) return;

                DrawTranscriptStrategyRow();
                if (_transcriptModelOk)
                {
                    FaceCueDrawers.InfoBox(
                        (missing > 0 ? $"{missing} clip(s) have no transcript. " : "") +
                        "Generate transcripts with ASR. It is reliable for scripted or read speech in " +
                        "every supported language, and weaker for spontaneous conversation, where a " +
                        "free-decode recognizer may do better.",
                        MessageType.Info);
                    FaceCueDrawers.DropdownButtonField("ASR Language",
                        TranscriptionLanguageLabel(), OpenTranscriptionLanguagePicker, FieldTier.Basic,
                        tooltip: "The language spoken in the clips. Pick one, or choose Auto to detect each " +
                            "clip's language from its audio, the right choice for a mixed-language folder " +
                            "(weaker on short / noisy clips). Click to search.",
                        selectionKey: "FCD:bakerWindow:transcriptionLanguage");
                    DrawTranscriptEnglishNudge();
                    FaceCueDrawers.Field<int>("Batch Size",
                        () => _transcriptBatchSize,
                        v =>
                        {
                            _transcriptBatchSize = Mathf.Clamp(v, 1, 16);
                            EditorPrefs.SetInt(EditorPrefsTranscriptBatchSizeKey, _transcriptBatchSize);
                        },
                        FieldTier.Basic,
                        tooltip: "How many clips are transcribed together.\n\n" +
                            "Lower: uses less graphics memory, the safer choice on a smaller graphics card.\n" +
                            "Higher: faster on the GPU, and uses more graphics memory.");
                    bool batchLocked = isCsv && Spreadsheet.IsWorkbook(EffectiveBatchTranscriptPath(active));
                    using (new EditorGUI.DisabledScope(batchLocked))
                    {
                        FaceCueDrawers.Button(
                            new GUIContent("Generate Missing Transcripts",
                                batchLocked
                                    ? WorkbookWriteLockedTooltip
                                    : "Transcribe every clip that has no transcript, and write each one in the format the Transcript Strategy reads."),
                            () => GenerateBatchMissing(active), horizontalIndent: 0f);
                    }
                }
                else
                {
                    FaceCueDrawers.InfoBox(
                        "Some clips have no transcript, and the ASR transcript model isn't downloaded. " +
                        "Download it from Setup to generate transcripts, or provide transcripts, " +
                        "or switch to a free-decode recognizer.",
                        MessageType.Warning);
                    FaceCueDrawers.Button(
                        new GUIContent("Download Transcript Model…",
                            "Open Setup to download the ASR transcript-generation model pack."),
                        PhonemeCueBakerSetupWindow.Open, horizontalIndent: 0f);
                }
            }, nested: true);
        }







        private void GenerateBatchMissing(IInputStrategy active, Action? onComplete = null)
        {
            if (string.IsNullOrEmpty(_batchAudioPath) || !Directory.Exists(_batchAudioPath))
            {
                _lastError = "Set the audio folder before generating transcripts.";
                return;
            }
            var mode = active.DisplayName == SpreadsheetInputStrategy.Name
                ? TranscriptGenerateMode.CsvIndex
                : TranscriptGenerateMode.TxtSidecar;

            if (mode == TranscriptGenerateMode.CsvIndex && Spreadsheet.IsWorkbook(EffectiveBatchTranscriptPath(active)))
            {
                _lastError = WorkbookWriteLockedTooltip;
                return;
            }
            if (mode == TranscriptGenerateMode.CsvIndex)
            {



                EnsureCsvForGeneration(EffectiveBatchTranscriptPath(active), _batchAudioPath,
                    p =>
                    {
                        if (_batchCsvAuto)
                        {
                            _batchCsvAutoSel = Path.GetFileName(p);
                            EditorPrefs.SetString(EditorPrefsBatchCsvAutoSelKey, _batchCsvAutoSel);
                            _csvDiscoverFolder = null;
                        }
                        else
                        {
                            _batchTranscriptPath = p;
                            EditorPrefs.SetString(EditorPrefsBatchTranscriptPathKey, p);
                        }
                        _discoveredClips = null;
                    },
                    onReady: csv => RunBatchGeneration(mode, csv, onComplete));
                return;
            }

            RunBatchGeneration(mode, csvPath: null, onComplete);
        }



        private void RunBatchGeneration(TranscriptGenerateMode mode, string? csvPath, Action? onComplete = null)
        {
            _resolver ??= new CompoundModelAssetResolver();
            try
            {
                var session = AsrTranscriptGenerator.GetSession(_resolver.Manifest, _selectedBackend, packId: SelectedTranscriptPackId());
                TranscriptGenerateResult result = AsrTranscriptGenerator.GenerateMissing(
                    session, _batchAudioPath, mode, GenerateLanguage(), csvPath,
                    (done, totalClips) => EditorUtility.DisplayCancelableProgressBar(
                        "Cue Baker",
                        $"Generating transcripts (ASR)… {done}/{totalClips}",
                        totalClips > 0 ? (float)done / totalClips : 0f),
                    Mathf.Clamp(_transcriptBatchSize, 1, 16), includeSubfolders: _batchIncludeSubfolders);
                _discoveredClips = null;
                _batchSummary = $"Generated {result.Written} transcript(s). " +
                    $"{result.Fallback} left without one, so the bake will leave those out." +
                    $"{(result.Cancelled ? " Cancelled." : "")}"
                    + AsrTranscriptGenerator.LongFormNote(result);
                Debug.Log("[Cue Baker] " + _batchSummary);


                onComplete?.Invoke();
            }
            catch (Exception ex)
            {
                _lastError = $"{ex.GetType().Name}: {ex.Message}";
                FaceCueConsole.Error(
                    "Transcript Generation Stopped.",
                    "An error stopped Generate Missing Transcripts partway, so the clips after it have no transcript " +
                    "yet. The transcripts already written are kept. The error is below.\n\n" + ex,
                    null);
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
        }




        private void GenerateAndBakeBatch(IInputStrategy? active)
        {
            if (active == null) { RunBatch(); return; }
            GenerateBatchMissing(active, onComplete: () =>
            {
                DiscoverBatch(active);
                if ((_discoveredClips?.Count ?? 0) > 0) RunBatch();
                else _lastError = "Nothing to bake after generation. Every clip was left blank, " +
                    "by the hallucination guard or by silence. Try a free-decode recognizer.";
            });
        }










        private string TtsGenerateLanguage() => _ttsLangAuto ? "" : _ttsLangCode;




        private string TtsLanguageLabel()
        {
            if (_ttsLangAuto) return "Auto-Detect Per Clip";
            if (string.IsNullOrEmpty(_ttsLangCode)) return "Auto";
            return Iso6391To6393.TryGetValue(_ttsLangCode, out string i3)
                ? LanguageDisplayMap.ResolveDisplayName(i3) : _ttsLangCode;
        }

        private void OpenTtsLanguagePicker()
        {
            Rect screen = GUIUtility.GUIToScreenRect(FaceCueDrawers.LastDropdownActivatorRect);
            string iso3 = _ttsLangAuto
                ? ""
                : (Iso6391To6393.TryGetValue(_ttsLangCode, out string i3) ? i3 : "eng");
            Firecrest.Systems.FaceCue.Editor.FaceCueLanguagePicker.Show(
                screen, iso3, host: null,
                onPicked: SetTtsLanguage,
                allowedIso6393: TtsLanguageSupport.Gate6393(),
                onAutoDetect: SetTtsAuto);
        }

        private void SetTtsLanguage(string iso6393)
        {
            _ttsLangAuto = false;
            _ttsLangCode = Iso6393To6391.TryGetValue(iso6393, out string c) ? c : "en";
            EditorPrefs.SetBool(EditorPrefsTtsLangAutoKey, false);
            EditorPrefs.SetString(EditorPrefsTtsLangKey, _ttsLangCode);
        }

        private void SetTtsAuto()
        {
            _ttsLangAuto = true;
            EditorPrefs.SetBool(EditorPrefsTtsLangAutoKey, true);
        }



        private (Conditionals voice, string voiceName, TtsVoiceInfo info) ResolveTtsVoice(TtsSynthSession session)
        {
            var entries = TtsVoiceCatalog.Enumerate(EditorPrefs.GetString(TtsVoiceCatalog.VoicesFolderPrefKey, TtsVoiceCatalog.DefaultVoicesFolder));
            string? path = TtsVoiceCatalog.ResolvePath(_ttsVoiceLabel, entries, _ttsCustomVoicePath);
            if (path is not { Length: > 0 }) return (session.Voice, "builtin", TtsVoiceInfo.BuiltIn);
            try
            {
                Conditionals voice = TtsVoiceStore.Load(path, out TtsVoiceInfo info);
                return (voice, Path.GetFileNameWithoutExtension(path), info);
            }
            catch (Exception e)
            {
                FaceCueConsole.Warning(
                    "Voice " + FaceCueConsole.Value(Path.GetFileNameWithoutExtension(path)) + " Could Not Be Loaded.",
                    "The voice file could not be read, so the audio is made with the built-in voice. Pick the voice " +
                    "again, or make it again if the file is damaged. The reader reported: " + FaceCueConsole.Value(e.Message),
                    null);
                return (session.Voice, "builtin", TtsVoiceInfo.BuiltIn);
            }
        }

        private bool ConfirmSampleVoice(Action proceed)
        {
            var entries = TtsVoiceCatalog.Enumerate(TtsLanguageCoachSettings.VoicesFolder);
            return TtsVoiceCatalog.ConfirmSample(
                TtsVoiceCatalog.IsSample(_ttsVoiceLabel, entries, _ttsCustomVoicePath), proceed);
        }


        private void DrawTtsGenerateControls()
        {
            var entries = TtsVoiceCatalog.Enumerate(EditorPrefs.GetString(TtsVoiceCatalog.VoicesFolderPrefKey, TtsVoiceCatalog.DefaultVoicesFolder));
            var options = TtsVoiceCatalog.Options(entries);
            if (!options.Contains(_ttsVoiceLabel)) _ttsVoiceLabel = TtsVoiceCatalog.BuiltInLabel;
            if (TtsVoiceCatalog.IsSample(_ttsVoiceLabel, entries, _ttsCustomVoicePath))
                FaceCueDrawers.InfoBox(TtsVoiceCatalog.SampleVoiceNote(createVoiceHere: false), MessageType.Warning);
            FaceCueDrawers.DropdownField("Voice", options,
                () => _ttsVoiceLabel,
                v => { _ttsVoiceLabel = v; EditorPrefs.SetString(EditorPrefsTtsVoiceKey, v); },
                FieldTier.Basic,
                tooltip: "The voice that speaks: one of your registered voices from the Speech Production " +
                    "Tools window, the Male Sample voice for trying things out, or a .fcv1 voice file anywhere " +
                    "on disk through Custom.");
            if (_ttsVoiceLabel == TtsVoiceCatalog.CustomLabel)
            {
                FaceCueDrawers.FieldWithButton<string>("Voice File",
                    () => _ttsCustomVoicePath,
                    v =>
                    {
                        _ttsCustomVoicePath = TtsEditorPaths.StripWrappingQuotes(v);
                        EditorPrefs.SetString(EditorPrefsTtsCustomVoiceKey, _ttsCustomVoicePath);
                    },
                    new GUIContent("…", "Browse for a .fcv1 voice bundle."),
                    () =>
                    {
                        string picked = EditorUtility.OpenFilePanel("Voice bundle", "", "fcv1");
                        if (string.IsNullOrEmpty(picked)) return;
                        _ttsCustomVoicePath = picked;
                        EditorPrefs.SetString(EditorPrefsTtsCustomVoiceKey, picked);
                    },
                    FieldTier.Basic,
                    tooltip: "Path to a .fcv1 voice bundle.",
                    useSquareButton: true,
                    invalid: !TtsEditorPaths.IsUsable(_ttsCustomVoicePath));
            }
            string? coachedVoice = TtsVoiceCatalog.ResolvePath(_ttsVoiceLabel, entries, _ttsCustomVoicePath);
            bool registered = coachedVoice != null
                && entries.Exists(e => string.Equals(e.Path, coachedVoice, StringComparison.Ordinal));
            TtsLanguageCoachSettings.DrawNotSetWarning(coachedVoice, registered
                ? () => EditorApplication.delayCall += () =>
                    FaceCueSpeechProductionToolsWindow.RevealRegisteredVoice(coachedVoice)
                : null);

            FaceCueDrawers.DropdownButtonField("Language",
                TtsLanguageLabel(), OpenTtsLanguagePicker, FieldTier.Basic,
                tooltip: "The language the transcript is spoken in. Pick one, or Auto to detect each clip's " +
                    "language.\n\nIt decides how numbers, abbreviations and punctuation are read aloud, and " +
                    "it is saved with the output.",
                selectionKey: "FCD:bakerWindow:ttsLanguage");
            _resolver ??= new CompoundModelAssetResolver();
            TtsLanguageSupport.DrawHebrewHint(_resolver, _ttsLangAuto, _ttsLangCode);
            TtsLanguageCoachSettings.DrawControls(_ttsLangAuto ? "" : _ttsLangCode);

            FaceCueDrawers.Field<int>("Seed",
                () => _ttsSeed, v => { _ttsSeed = v; EditorPrefs.SetInt(EditorPrefsTtsSeedKey, v); },
                FieldTier.Basic,
                tooltip: "The number behind the random choices in a take. Change it to hear a different " +
                    "read of the same line.\n\nThe same seed, voice and text give the same wav on this " +
                    "machine, so a take you like can be made again.");
            TtsPolishPanel.Draw(_ttsLangAuto ? "" : _ttsLangCode);
        }

        private void DrawBatchAudioGenerateArea(IInputStrategy active)
        {
            bool isCsv = active.DisplayName == SpreadsheetInputStrategy.Name;
            bool isTxt = active.DisplayName == "TXT Sidecar";
            if ((!isTxt && !isCsv)
                || string.IsNullOrEmpty(_batchAudioPath) || !Directory.Exists(_batchAudioPath))
            {
                _batchAudioGenerateExpanded = false;
                return;
            }

            var mode = isCsv ? TranscriptGenerateMode.CsvIndex : TranscriptGenerateMode.TxtSidecar;
            int missing;
            try
            {
                missing = TtsAudioGenerator.FindMissingIn(_batchAudioPath, mode,
                    isCsv ? EffectiveBatchTranscriptPath(active) : null, overwrite: false, _batchIncludeSubfolders).Count;
            }
            catch
            {
                missing = 0;
            }
            if (missing == 0)
            {
                _batchAudioGenerateExpanded = false;
                return;
            }

            FaceCueDrawers.CalloutBox(() =>
            {
                FaceCueDrawers.Title("Generate Audio", null, ref _batchAudioGenerateExpanded,
                    withLine: false, nested: true);
                if (!_batchAudioGenerateExpanded) return;

                if (_ttsModelOk)
                {
                    FaceCueDrawers.InfoBox(
                        $"{missing} clip(s) have a transcript but no audio. Synthesize the missing " +
                        "takes with TTS, then bake.",
                        MessageType.Info);
                    DrawTtsGenerateControls();
                    FaceCueDrawers.Button(
                        new GUIContent("Generate Missing Audio",
                            "Synthesise audio for every clip that has a transcript but no audio file. " +
                            "The Bake section also offers to generate the missing audio and bake in one go."),
                        () => GenerateBatchMissingAudio(active), horizontalIndent: 0f);
                }
                else
                {
                    FaceCueDrawers.InfoBox(
                        "Some clips have a transcript but no audio, and the TTS model isn't downloaded. " +
                        "Download it from Setup to synthesize the missing takes, or record them.",
                        MessageType.Warning);
                    FaceCueDrawers.Button(
                        new GUIContent("Download TTS Model…",
                            "Open Setup to download the TTS model pack."),
                        PhonemeCueBakerSetupWindow.Open, horizontalIndent: 0f);
                }
            }, nested: true);
        }




        private void GenerateBatchMissingAudio(IInputStrategy active, Action? onComplete = null,
            bool sampleConfirmed = false)
        {
            if (string.IsNullOrEmpty(_batchAudioPath) || !Directory.Exists(_batchAudioPath))
            {
                _lastError = "Set the audio folder before generating audio.";
                return;
            }
            var mode = active.DisplayName == SpreadsheetInputStrategy.Name
                ? TranscriptGenerateMode.CsvIndex
                : TranscriptGenerateMode.TxtSidecar;
            string effCsv = EffectiveBatchTranscriptPath(active);
            if (mode == TranscriptGenerateMode.CsvIndex
                && (string.IsNullOrEmpty(effCsv) || !File.Exists(effCsv)))
            {
                _lastError = "Set the spreadsheet holding the text to speak before generating audio.";
                return;
            }
            _resolver ??= new CompoundModelAssetResolver();
            if (!TtsAudioGenerator.ConfirmModelsCurrent(_resolver.Manifest, _selectedBackend)) return;
            if (!sampleConfirmed && !ConfirmSampleVoice(() => GenerateBatchMissingAudio(active, onComplete, true)))
                return;
            RunBatchAudioGeneration(mode, mode == TranscriptGenerateMode.CsvIndex ? effCsv : null, onComplete);
        }

        private void RunBatchAudioGeneration(TranscriptGenerateMode mode, string? csvPath, Action? onComplete = null)
        {
            _resolver ??= new CompoundModelAssetResolver();
            try
            {
                var session = TtsAudioGenerator.GetSession(_resolver.Manifest, _selectedBackend);
                (Conditionals voice, string voiceName, TtsVoiceInfo voiceInfo) = ResolveTtsVoice(session);
                SpeechRestorer? restorer = TtsAudioGenerator.LineRestorer(_resolver.Manifest, _selectedBackend);
                TtsAudioGenerateResult result = TtsAudioGenerator.GenerateMissing(
                    session, _batchAudioPath, mode, TtsGenerateLanguage(), csvPath, _ttsSeed, voice, voiceName,
                    (done, total) => EditorUtility.DisplayCancelableProgressBar(
                        "Cue Baker",
                        $"Synthesizing audio (TTS)… {done}/{total}",
                        total > 0 ? (float)done / total : 0f),
                    restorer: restorer,
                    verifyResolver: _resolver.Manifest, verifyProvider: _selectedBackend,
                    settings: _settings,
                    coaching: TtsLanguageCoachSettings.BuildSetup(voiceInfo, _resolver.Manifest),
                    convertToCharacter: TtsAudioGenerator.CoachConverter(_resolver.Manifest,
                        TtsDeliverySettings.ResolveVoice(voice), _ttsSeed, _selectedBackend),
                    includeSubfolders: _batchIncludeSubfolders);
                _discoveredClips = null;
                string coached = TtsLanguageCoachSettings.Describe(result.CoachPaths);
                _batchSummary = $"Synthesized {result.Written} clip(s). {result.Failed} failed.{(result.Cancelled ? " Cancelled." : "")}" +
                    (coached.Length > 0 ? " " + coached : "");
                Debug.Log("[Cue Baker] " + _batchSummary);
                onComplete?.Invoke();
            }
            catch (Exception ex)
            {
                _lastError = $"{ex.GetType().Name}: {ex.Message}";
                FaceCueConsole.Error(
                    "Audio Generation Stopped.",
                    "An error stopped Generate Missing Audio partway, so the clips after it have no audio yet. The " +
                    "audio already made is kept. The error is below.\n\n" + ex,
                    null);
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
        }



        private void GenerateAndBakeBatchAudio(IInputStrategy active)
        {
            GenerateBatchMissingAudio(active, onComplete: () =>
            {
                DiscoverBatch(active);
                if ((_discoveredClips?.Count ?? 0) > 0) RunBatch();
                else _lastError = "Nothing to bake after generation. No clips were synthesized.";
            });
        }





        private void DrawSingleAudioGenerateArea()
        {
            if (_transcriptSourceIndex != TranscriptSourcePlainText
                || string.IsNullOrWhiteSpace(ActiveTranscript)
                || !string.IsNullOrEmpty(_audioPath))
            {
                _audioGenerateExpanded = false;
                return;
            }

            FaceCueDrawers.CalloutBox(() =>
            {
                FaceCueDrawers.Title("Generate Audio", null, ref _audioGenerateExpanded,
                    withLine: false, nested: true);
                if (!_audioGenerateExpanded) return;

                if (_ttsModelOk)
                {
                    FaceCueDrawers.DismissableInfoBox(
                        "No audio for this clip. Synthesize it from the text with TTS. The wav lands in " +
                        "the output folder and fills the audio slot, ready to bake.",
                        MessageType.Info, DismissKeyAudioIntro);
                    DrawTtsOutputFolderRow();
                    DrawTtsGenerateControls();
                    FaceCueDrawers.Button(
                        new GUIContent("Generate Audio",
                            "Synthesize the text into a wav and assign it to the audio slot. " +
                            "(The Bake button becomes \"Generate Audio & Bake\" to do both at once.)"),
                        () => GenerateSingleAudio(), horizontalIndent: 0f);
                }
                else
                {
                    FaceCueDrawers.InfoBox(
                        "No audio for this clip, and the TTS model isn't downloaded. Download it from " +
                        "Setup to synthesize audio, or assign a clip.",
                        MessageType.Warning);
                    FaceCueDrawers.Button(
                        new GUIContent("Download TTS Model…",
                            "Open Setup to download the TTS model pack."),
                        PhonemeCueBakerSetupWindow.Open, horizontalIndent: 0f);
                }
            }, nested: true);
        }

        private void DrawTtsOutputFolderRow()
        {
            FaceCueDrawers.FieldWithButton<string>("Output Folder",
                () => _ttsOutputFolder,
                v =>
                {
                    _ttsOutputFolder = TtsEditorPaths.StripWrappingQuotes(v);
                    EditorPrefs.SetString(EditorPrefsTtsOutputFolderKey, _ttsOutputFolder);
                },
                new GUIContent("…", "Browse for the folder to write the synthesized clip into."),
                () =>
                {
                    string start = TtsEditorPaths.ToAbsoluteUnderProject(_ttsOutputFolder);
                    string picked = EditorUtility.OpenFolderPanel(
                        "TTS output folder", Directory.Exists(start) ? start : Application.dataPath, "");
                    if (string.IsNullOrEmpty(picked)) return;

                    _ttsOutputFolder = TtsEditorPaths.ToAssetsRelative(picked) ?? picked;
                    EditorPrefs.SetString(EditorPrefsTtsOutputFolderKey, _ttsOutputFolder);
                },
                FieldTier.Basic,
                tooltip: "Where the synthesised clip is written. It has to be under Assets/, so the clip imports as an AudioClip.",
                useSquareButton: true,
                folderDropEnabled: true,
                invalid: !TtsEditorPaths.IsUsable(_ttsOutputFolder));
        }

        private void GenerateSingleAudio(Action? onComplete = null, bool sampleConfirmed = false)
        {
            string text = ActiveTranscript;
            if (string.IsNullOrWhiteSpace(text))
            {
                _lastError = "Type some text before generating audio.";
                return;
            }

            string absFolder = TtsEditorPaths.ToAbsoluteUnderProject(_ttsOutputFolder);
            string? relFolder = TtsEditorPaths.ToAssetsRelative(absFolder);
            if (relFolder == null)
            {
                _lastError = "The output folder must be under the project's Assets/ folder so the " +
                             "synthesized clip imports as an AudioClip.";
                return;
            }
            _resolver ??= new CompoundModelAssetResolver();
            if (!TtsAudioGenerator.ConfirmModelsCurrent(_resolver.Manifest, _selectedBackend)) return;
            if (!sampleConfirmed && !ConfirmSampleVoice(() => GenerateSingleAudio(onComplete, true)))
                return;

            _resolver ??= new CompoundModelAssetResolver();
            try
            {
                Directory.CreateDirectory(absFolder);
                EditorUtility.DisplayProgressBar("Cue Baker",
                    TtsAudioGenerator.IsResident ? "Synthesizing audio (TTS)…" : "Loading model…", 0.5f);
                var session = TtsAudioGenerator.GetSession(_resolver.Manifest, _selectedBackend);
                (Conditionals voice, string voiceName, TtsVoiceInfo voiceInfo) = ResolveTtsVoice(session);
                SpeechRestorer? restorer = TtsAudioGenerator.LineRestorer(_resolver.Manifest, _selectedBackend);

                string clipId = TtsEditorPaths.UniqueClipId(absFolder, TtsEditorPaths.SlugFromText(text));
                (string outPath, CoachedLine line) = TtsAudioGenerator.GenerateForClipCoached(
                    session, absFolder, clipId, text, TtsGenerateLanguage(), _ttsSeed, voice, voiceName,
                    restorer, _resolver.Manifest, _selectedBackend, _settings,
                    TtsLanguageCoachSettings.BuildSetup(voiceInfo, _resolver.Manifest),
                    TtsAudioGenerator.CoachConverter(_resolver.Manifest,
                        TtsDeliverySettings.ResolveVoice(voice), _ttsSeed, _selectedBackend));
                string coached = TtsLanguageCoachSettings.Describe(line.Stretches);

                string rel = relFolder.TrimEnd('/') + "/" + Path.GetFileName(outPath);
                AssetDatabase.ImportAsset(rel);
                var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(rel);
                if (clip != null)
                {


                    _audioPath = Path.GetFullPath(outPath);
                    _lastAudioPathForReload = _audioPath;
                    EditorPrefs.SetString(EditorPrefsSingleAudioPathKey, _audioPath);
                    Debug.Log("[Cue Baker] Synthesized audio for " + clipId + (coached.Length > 0 ? ". " + coached : ""));
                }
                else
                {
                    _lastError = "Synthesized the wav but couldn't import it as an AudioClip: " + rel;
                }
                onComplete?.Invoke();
            }
            catch (Exception ex)
            {
                _lastError = $"{ex.GetType().Name}: {ex.Message}";
                FaceCueConsole.Error(
                    "Audio Generation Failed.",
                    "An error stopped the voice from making this line's audio, so no audio was made. The error is " +
                    "below.\n\n" + ex,
                    null);
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
        }

        private void GenerateThenBakeSingleAudio()
        {
            GenerateSingleAudio(onComplete: () => { if (!string.IsNullOrEmpty(_audioPath)) RunSingleBake(); });
        }




        private void DrawBatchCoverageRow(IInputStrategy active, bool audioInSecondary, bool canDiscover)
        {
            float rowHeight = EditorGUIUtility.singleLineHeight + FaceCueDrawers.FieldHeightPadding;
            var other = active as ITranscriptSourceOther;
            int totalAudio = CountAudioFiles(_batchAudioPath);
            int covered = CoveredFiles(_discoveredClips);
            TranscriptSourceReport? report = canDiscover && _discoveredClips != null
                ? other != null ? other.Report : (active as IFolderListedStrategy)?.Report
                : null;
            EditorGUILayout.BeginHorizontal();
            try
            {
                GUILayout.Label("Coverage", GUILayout.Width(EditorGUIUtility.labelWidth));

                Color dotColor;
                string statusText;
                if (!canDiscover)
                {
                    dotColor = StatusDotGray;
                    statusText = other?.SetupMissing ?? "Set the paths above to discover clips.";
                }
                else if (_discoveredClips == null)
                {
                    dotColor = StatusDotYellow;
                    statusText = "Discovering…";
                }
                else
                {

                    dotColor = covered == 0 ? StatusDotRed
                        : totalAudio > 0 && covered < totalAudio ? StatusDotYellow
                        : StatusDotGreen;
                    statusText = CoverageText(covered, totalAudio);
                }

                var prevColor = GUI.color;
                GUI.color = dotColor;
                GUILayout.Label("●", EditorStyles.boldLabel, GUILayout.Width(DotGlyphWidth));
                GUI.color = prevColor;
                GUILayout.Space(DotLabelGap);
                GUILayout.Label(statusText, EditorStyles.label, GUILayout.ExpandWidth(false));


                CoverageNotesFor(report, out string? mayDiffer, out string? withoutAudio);
                if (mayDiffer != null) CoverageSegment(StatusDotYellow, mayDiffer, prevColor);
                if (withoutAudio != null) CoverageSegment(StatusDotBlue, withoutAudio, prevColor);

                GUILayout.FlexibleSpace();
                using (new EditorGUI.DisabledScope(_batchInProgress))
                {
                    FaceCueDrawers.SquareButton(
                        new GUIContent("↻",
                            "Refresh the transcript source and re-run clip discovery on the current paths."),
                        () =>
                        {
                            TranscriptSourceCache.Invalidate();
                            Firecrest.Editor.ThemedPrimitives.InvalidateDualValueCache();
                            FolderListingCache.Invalidate();
                            _discoveredClips = null;
                            bool readyNow = !string.IsNullOrEmpty(_batchAudioPath) &&
                                            (other != null
                                                ? other.SetupMissing == null
                                                : !audioInSecondary || BatchCsvAutoActive(active)
                                                  || !string.IsNullOrEmpty(_batchTranscriptPath));
                            if (readyNow) DiscoverBatch(active);
                        });
                }
            }
            finally { EditorGUILayout.EndHorizontal(); }

            if (report != null) DrawCoverageTooltip(report, GUILayoutUtility.GetLastRect(), covered, totalAudio);
        }

        private static void CoverageSegment(Color dot, string text, Color restore)
        {
            GUILayout.Space(CoverageSegmentGap);
            GUI.color = dot;
            GUILayout.Label("●", EditorStyles.boldLabel, GUILayout.Width(DotGlyphWidth));
            GUI.color = restore;
            GUILayout.Space(DotLabelGap);
            GUILayout.Label(text, EditorStyles.label, GUILayout.ExpandWidth(false));
        }

        [CinquefoilTressure(_glissadeTriglyphMizzen)] private const string _nebariMainspring = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";

        [NonSerialized] private TranscriptSourceReport? _notesOf;
        [NonSerialized] private string? _notesMayDiffer;
        [NonSerialized] private string? _notesWithoutAudio;

        private void CoverageNotesFor(TranscriptSourceReport? report, out string? mayDiffer, out string? withoutAudio)
        {
            if (!ReferenceEquals(report, _notesOf))
            {
                CueBakePlanner.CoverageNotes(report, out _notesMayDiffer, out _notesWithoutAudio);
                _notesOf = report;
            }
            mayDiffer = _notesMayDiffer;
            withoutAudio = _notesWithoutAudio;
        }


        [NonSerialized] private List<Clip>? _coveredFilesOf;
        [NonSerialized] private int _coveredFiles;

        private int CoveredFiles(List<Clip>? clips)
        {
            if (clips == null) return 0;
            if (ReferenceEquals(clips, _coveredFilesOf)) return _coveredFiles;
            var files = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (Clip clip in clips) files.Add(clip.AudioPath);
            _coveredFilesOf = clips;
            _coveredFiles = files.Count;
            return _coveredFiles;
        }


        [NonSerialized] private string _coverageText = "";
        [NonSerialized] private int _coverageTextCovered = -1;
        [NonSerialized] private int _coverageTextTotal = -1;

        private string CoverageText(int covered, int total)
        {
            if (covered != _coverageTextCovered || total != _coverageTextTotal)
            {
                _coverageText = CueBakePlanner.CoverageRowText(covered, total);
                _coverageTextCovered = covered;
                _coverageTextTotal = total;
            }
            return _coverageText;
        }



        private int CountAudioFiles(string? folder)
        {
            FolderListing? listing = FolderListingCache.Peek(folder, BatchIncludeSubfoldersInEffect, FolderListing.AudioExtensions, null,
                oneFilePerName: true, out bool _);
            return listing == null ? 0 : listing.Files.Count + listing.FormatTwinFileCount;
        }


        private ClipConflicts.Result? _noticeCheck;
        private List<Clip>? _noticeCheckClips;
        private FolderListing? _noticeCheckListing;
        private (int strategy, int language, bool transcript, bool auto, string iso, SpokenLanguageMode detection,
            bool beside, string outputDir, bool keep) _noticeCheckSettings;

        private ClipConflicts.Result? BatchNoticeCheck(FolderListing? listing)
        {
            if (listing == null) return null;
            List<Clip> clips = ClipsForCheck(listing);
            var settings = (_strategyIndex, _languageIndex, _multilingualTranscript, _multilingualAuto, _multilingualManualIso,
                _languageDetection, _outputBesideSource, _outputDir, _keepSubfolders);
            if (_noticeCheck != null && ReferenceEquals(_noticeCheckClips, clips)
                && ReferenceEquals(_noticeCheckListing, listing) && _noticeCheckSettings.Equals(settings))
                return _noticeCheck;
            _noticeCheck = CueBakePlanner.FindConflicts(CaptureInputs(), clips, null);
            _noticeCheckClips = clips;
            _noticeCheckListing = listing;
            _noticeCheckSettings = settings;
            return _noticeCheck;
        }


        [NonSerialized] private List<Clip>? _filesAsClips;
        [NonSerialized] private FolderListing? _filesAsClipsOf;



        private List<Clip> ClipsForCheck(FolderListing listing)
        {
            if (_discoveredClips != null && _discoveredClips.Count > 0) return _discoveredClips;
            if (_filesAsClips == null || !ReferenceEquals(listing, _filesAsClipsOf))
            {
                var files = new List<string>(listing.Files);
                foreach (FolderListing.NameGroup twin in listing.FormatTwins) files.AddRange(twin.Paths);
                files.Sort(StringComparer.OrdinalIgnoreCase);
                _filesAsClips = new List<Clip>(files.Count);
                foreach (string file in files)
                    _filesAsClips.Add(new Clip(ClipId: Path.GetFileNameWithoutExtension(file), Transcript: "", AudioPath: file));
                _filesAsClipsOf = listing;
            }
            return _filesAsClips;
        }


        private bool BatchOutputsInOneFolder =>
            !_outputBesideSource && !string.IsNullOrEmpty(_outputDir) && BatchIncludeSubfoldersInEffect && !_keepSubfolders;


        private readonly FolderListingRows.FolderCheckRow _folderCheck = new FolderListingRows.FolderCheckRow();

        private void DrawBatchListingNotices()
        {
            FolderListing? listing = FolderListingCache.Peek(_batchAudioPath, BatchIncludeSubfoldersInEffect,
                FolderListing.AudioExtensions, null, oneFilePerName: true, out bool listingNow);
            int mismatched = MismatchedFolders(listing, out string? bakeLanguage);
            FolderListingRows.FolderCheck(_folderCheck, ConflictWords.CueBaker, BatchNoticeCheck(listing),
                listingNow && BatchIncludeSubfoldersInEffect, BatchOutputsInOneFolder, mismatched, bakeLanguage,
                new Rect(0f, 0f, position.width, position.height), Repaint);
        }



        [NonSerialized] private FolderListing? _mismatchListing;
        [NonSerialized] private string? _mismatchLanguage;
        [NonSerialized] private int _mismatchCount;

        private int MismatchedFolders(FolderListing? listing, out string? bakeLanguage)
        {
            bakeLanguage = null;
            if (!BatchIncludeSubfoldersInEffect || listing == null || listing.LanguageFolders.Count == 0) return 0;

            if (ResolveActiveBatchStrategy() is IFolderAwareTranscriptSource { PicksExactFiles: true }) return 0;



            var strategy = (BakeStrategy)_strategyIndex;
            string language = BakerLanguageRegistry.Codes[_languageIndex];
            string? code = CueBakePlanner.OneBatchLanguageCode(strategy, language, _multilingualTranscript, _multilingualAuto,
                _multilingualManualIso);
            bakeLanguage = CueBakePlanner.OneBatchLanguageName(strategy, language, _multilingualTranscript, _multilingualAuto,
                _multilingualManualIso);
            if (code == null || bakeLanguage == null) return 0;

            if (!ReferenceEquals(listing, _mismatchListing) || code != _mismatchLanguage)
            {
                _mismatchListing = listing;
                _mismatchLanguage = code;
                _mismatchCount = 0;

                foreach (string folder in listing.LanguageFolders)
                {
                    string? folderLanguage = FolderListing.LanguageOf(folder);
                    if (folderLanguage != null && !CueLanguages.Same(folderLanguage, code)) _mismatchCount++;
                }
            }
            return _mismatchCount;
        }


        private IEnumerable<Clip> DiscoverAudioOnly(string? audioFolder)
            => CueBakePlanner.DiscoverAudioOnly(audioFolder, BatchIncludeSubfoldersInEffect);

        private void DrawBatchActions()
        {
            int count = _discoveredClips?.Count ?? 0;
            int totalAudio = CountAudioFiles(_batchAudioPath);
            bool hasOutput = _outputBesideSource || !string.IsNullOrEmpty(_outputDir);



            bool noPickerStrategy = UniversalStrategy || MultilingualStrategy;
            bool hasRecognizer = noPickerStrategy || !string.IsNullOrEmpty(_recognizerName);


            bool modelOk = UniversalStrategy || _modelStatusOk;





            IInputStrategy? active = ResolveActiveBatchStrategy();
            bool generatable = active != null
                && (active.DisplayName == "TXT Sidecar" || active.DisplayName == SpreadsheetInputStrategy.Name);
            int missing = Math.Max(0, totalAudio - count);
            bool canGenerate = CurrentRecognizerRequiresTranscript() && !UniversalStrategy
                && generatable && _transcriptModelOk && missing > 0;





            int audioMissing = 0;
            bool audioGeneratable = generatable && _ttsModelOk && active != null && !canGenerate;
            if (audioGeneratable)
            {
                var ttsMode = active!.DisplayName == SpreadsheetInputStrategy.Name
                    ? TranscriptGenerateMode.CsvIndex : TranscriptGenerateMode.TxtSidecar;
                try
                {
                    audioMissing = TtsAudioGenerator.FindMissingIn(_batchAudioPath, ttsMode,
                        ttsMode == TranscriptGenerateMode.CsvIndex ? EffectiveBatchTranscriptPath(active) : null,
                        overwrite: false, _batchIncludeSubfolders).Count;
                }
                catch { audioMissing = 0; }
            }
            bool canGenerateAudio = audioGeneratable && audioMissing > 0;

            bool ready = (canGenerate
                    ? totalAudio > 0 && hasOutput && hasRecognizer && modelOk
                    : canGenerateAudio
                    ? hasOutput && hasRecognizer && modelOk
                    : count > 0 && hasOutput && hasRecognizer && modelOk)
                && !_batchInProgress;

            if (_batchInProgress)
            {




                int total = _discoveredClips?.Count ?? 0;
                int oneBased = Math.Min(_batchIndex + 1, Math.Max(total, 1));
                float frac = total > 0 ? (float)_batchIndex / total : 0f;
                string current = _batchCurrentClipId ?? "";
                FaceCueDrawers.ProgressBar(frac,
                    string.IsNullOrEmpty(current)
                        ? $"Starting batch ({total} clips)…"
                        : $"{oneBased}/{total}: {current}");







                bool keepAwakeHolding = EditorPrefs.GetBool(
                    PhonemeCueBakerThrottle.KeepEditorAwakeKey, false)
                    && PhonemeCueBakerThrottle.IsSupported;

#if UNITY_2022_3_OR_NEWER
                if (_batchWorker == null && !EditorApplication.isFocused && !keepAwakeHolding)
#else
                if (_batchWorker == null
                    && !UnityEditorInternal.InternalEditorUtility.isApplicationActive
                    && !keepAwakeHolding)
#endif
                {
                    FaceCueDrawers.InfoBox(
                        "Paused. Unity is in the background, and batch baking resumes " +
                        "when you click back into the editor. The current clip still " +
                        "finishes. Only the hand-off to the next clip waits on focus.",
                        MessageType.Warning);
                }

                if (_batchWorker != null)
                {


                    using (new EditorGUI.DisabledScope(_batchCancelRequested))
                    {
                        FaceCueDrawers.Button(
                            new GUIContent(_batchCancelRequested
                                ? "Cancelling, finishing current clip…"
                                : "Cancel (after current clip)"),
                            () => _batchCancelRequested = true,
                            horizontalIndent: 0f,
                            height: 96f);
                    }
                    EditorGUILayout.HelpBox(
                        "Threaded batch baking is enabled (Setup, Batch baking). " +
                        "Threaded bakes clips on a background thread so the editor stays " +
                        "interactive. Experimental: on most projects only the first clip " +
                        "succeeds and the rest fail. Use Sequential or Synchronous unless " +
                        "you are testing this path.",
                        MessageType.None);
                }
                else
                {


                    FaceCueDrawers.InfoBox(
                        "Baking… use the progress bar's Cancel button to stop after the current clip.",
                        MessageType.Info);
                }
                return;
            }

            using (new EditorGUI.DisabledScope(!ready))
            {





                bool diag = EditorPrefs.GetBool(EditorPrefsEmitDiagnosticsKey, false);
                string diagSuffix = diag ? " with Diagnostic Logs" : "";
                Color? diagBorder = diag ? (Color?)new Color(1f, 0.78f, 0.16f) : null;
                float? diagThickness = diag ? (float?)2f : null;
                if (canGenerateAudio && count > 0)
                {



                    FaceCueDrawers.Button(
                        new GUIContent(
                            $"Bake {count} existing clips{diagSuffix}",
                            "Bakes only the clips whose audio is already there. The rest are left alone " +
                            "until their audio exists."),
                        RunBatch,
                        horizontalIndent: 0f,
                        overrideBorder: diagBorder,
                        overrideBorderThickness: diagThickness,
                        height: 96f);

                    FaceCueDrawers.Button(
                        new GUIContent(
                            $"Generate {audioMissing} missing, then bake every clip",
                            "Synthesizes the audio that is still missing, then bakes the whole folder."),
                        () => GenerateAndBakeBatchAudio(active!),
                        horizontalIndent: 0f,
                        height: 30f);
                }
                else if (canGenerateAudio)
                {

                    FaceCueDrawers.Button(
                        new GUIContent(
                            $"Generate Audio & Bake {audioMissing} clips{diagSuffix}",
                            "Synthesize the missing audio with TTS, then bake the folder."),
                        () => GenerateAndBakeBatchAudio(active!),
                        horizontalIndent: 0f,
                        overrideBorder: diagBorder,
                        overrideBorderThickness: diagThickness,
                        height: 96f);
                }
                else if (canGenerate && count > 0)
                {


                    FaceCueDrawers.Button(
                        new GUIContent(
                            $"Bake {count} existing clips{diagSuffix}",
                            "Bakes only the clips whose words are already written down. The rest are " +
                            "left alone until they have theirs."),
                        RunBatch,
                        horizontalIndent: 0f,
                        overrideBorder: diagBorder,
                        overrideBorderThickness: diagThickness,
                        height: 96f);

                    FaceCueDrawers.Button(
                        new GUIContent(
                            $"Write the missing words, then bake all {totalAudio} clips",
                            "Listens to the clips that have no words written down yet and writes them, " +
                            "then bakes the whole folder."),
                        () => GenerateAndBakeBatch(active),
                        horizontalIndent: 0f,
                        height: 30f);
                }
                else if (canGenerate)
                {

                    FaceCueDrawers.Button(
                        new GUIContent(
                            $"Generate & Bake {totalAudio} clips{diagSuffix}",
                            "Generate the missing transcripts with ASR, then bake every clip."),
                        () => GenerateAndBakeBatch(active),
                        horizontalIndent: 0f,
                        overrideBorder: diagBorder,
                        overrideBorderThickness: diagThickness,
                        height: 96f);
                }
                else
                {
                    FaceCueDrawers.Button(
                        new GUIContent(
                            (count > 0 ? $"Bake {count} clips" : "Bake") + diagSuffix,
                            "Run the bake on every discovered clip."),
                        RunBatch,
                        horizontalIndent: 0f,
                        overrideBorder: diagBorder,
                        overrideBorderThickness: diagThickness,
                        height: 96f);
                }
            }

            if (!ready)
            {
                string reason = canGenerateAudio
                    ? (!hasOutput ? "Set an output folder."
                        : !hasRecognizer ? "No recognizer available for this language."
                        : !modelOk ? "The recognizer model isn't downloaded. Click Setup to download it."
                        : "")
                    : canGenerate
                    ? (totalAudio == 0 ? "No audio files found in the audio folder."
                        : !hasOutput ? "Set an output folder."
                        : !hasRecognizer ? "No recognizer available for this language."
                        : !modelOk ? "The recognizer model isn't downloaded. Click Setup to download it."
                        : "")
                    : (count == 0 ? "No clips found yet. Set the Audio Path above."
                        : !hasOutput ? "Set an output folder."
                        : !hasRecognizer ? "No recognizer available for this language."
                        : !modelOk ? "The recognizer model isn't downloaded. Click Setup to download it."
                        : "");
                if (!string.IsNullOrEmpty(reason))
                    FaceCueDrawers.InfoBox(reason, MessageType.Info);
            }
        }






        private void RunSingleBake()
        {






            if (Event.current != null)
            {
                EditorApplication.delayCall += RunSingleBake;
                return;
            }
            _lastError = null;
            _lastResult = null;
            try
            {
                string singleTranscript = ResolveTranscriptForBake();





                string? singleAudioPath = ResolveCurrentAudioPath();
                if (string.IsNullOrEmpty(singleAudioPath)) singleAudioPath = null;
                string clipNameGiven = EffectiveClipName;
                string singleClipName = string.IsNullOrWhiteSpace(clipNameGiven)
                    ? Path.GetFileNameWithoutExtension(singleAudioPath) ?? ""
                    : clipNameGiven;



                if (!ShouldBakeSingle(singleAudioPath, singleClipName)) return;

                _activeDiagnosticDir = ResolveActiveDiagnosticDir(
                    string.IsNullOrEmpty(EffectiveOutputDir) ? Path.GetDirectoryName(singleAudioPath) : EffectiveOutputDir);
                if (_activeDiagnosticDir != null)
                    WriteBakeInfo(_activeDiagnosticDir,
                        new List<CueBakePlanner.BakeInfoClip> { MakeBakeInfoClip(singleClipName, singleAudioPath, BakeLanguageForClip(singleTranscript)) },
                        EffectiveRecognizerId());



                BakeRequest request = CueBakePlanner.CreateRequest(CaptureInputs(), singleAudioPath, singleTranscript,
                    EffectiveOutputDir,
                    string.IsNullOrWhiteSpace(clipNameGiven) ? null : clipNameGiven,
                    _activeDiagnosticDir, _settings!, _decodeOverrides, suppressProgressBar: false, PlanSpokenLanguageForBake());
                _lastResult = PhonemeCueBaker.Bake(request);
                Debug.Log("[Cue Baker] Wrote " + _lastResult.OutputPath);
                NoteSpokenLanguage(Path.GetFileNameWithoutExtension(_lastResult.OutputPath), _lastResult);
                ReportLowConfidenceLanguages();
            }
            catch (Exception ex)
            {
                if (!OnnxRuntimeLoadDiagnostics.TryReportError(ex, msg => _lastError = msg))
                {
                    _lastError = $"{ex.GetType().Name}: {ex.Message}";
                    FaceCueConsole.Error(
                        "Bake Failed.",
                        "An error stopped the bake, so no phoneme cue file was written. The error is below.\n\n" + ex,
                        null);
                }
            }
        }

        private void DiscoverBatch(IInputStrategy strategy)
        {
            _discoveredClips = null;
            _batchSummary = "";
            try
            {



                _discoveredClips = CueBakePlanner.DiscoverBatch(
                    CaptureInputs(), strategy, EffectiveBatchTranscriptPath(strategy));
            }
            catch (Exception ex)
            {
                _batchSummary = $"Discover failed: {ex.GetType().Name}: {ex.Message}";
                FaceCueConsole.Error(
                    "Clips Not Found.",
                    "An error stopped the baker while it looked for the clips to bake, so the clip list is empty. The " +
                    "error is below.\n\n" + ex,
                    null);
            }
        }










        private string? _activeDiagnosticDir;


        private string? ResolveActiveDiagnosticDir(string? baseDir) => CueBakePlanner.ResolveDiagnosticDir(baseDir);

        private void WriteBakeInfo(string diagDir, List<CueBakePlanner.BakeInfoClip> clips, string recognizerId)
            => CueBakePlanner.WriteBakeInfo(diagDir, clips, recognizerId);

        private static CueBakePlanner.BakeInfoClip MakeBakeInfoClip(string clipName, string? audioPath, string language)
            => CueBakePlanner.MakeBakeInfoClip(clipName, audioPath, language);





        private bool ShouldBakeSingle(string? audioPath, string clipName)
        {
            string cuePath = PhonemeCueBaker.ResolveOutputPath(audioPath, EffectiveOutputDir, clipName);
            if (string.IsNullOrEmpty(cuePath) || !File.Exists(cuePath)) return true;

            var atRisk = new List<string>();
            CollectBakeOutputs(cuePath, atRisk);

            if (!OverwritePolicyResolver.Resolve(
                    ref _bakeOverwrite, EditorPrefsOverwriteKey, 1, "cue file", out bool overwrite,
                    askMessage: $"'{Path.GetFileName(cuePath)}' already exists. Overwrite it, or leave it "
                                + "as it is and skip this bake?",
                    atRiskPaths: () => atRisk,
                    bakFolderName: OverwriteSnapshot.CueBakFolder,
                    backupLimit: _bakeBackupLimit,
                    logTag: "[Cue Baker]"))
            {
                return false;
            }

            if (overwrite) return true;

            Debug.Log($"[Cue Baker] Skipped {Path.GetFileName(cuePath)}, it already has a cue file.");
            return false;
        }


        private static void CollectBakeOutputs(string cuePath, List<string> into)
            => CueBakePlanner.CollectBakeOutputs(cuePath, into);





        private void ReportClipsWithoutTranscript()
            => CueBakePlanner.ReportClipsWithoutTranscript(
                CueBakePlanner.ClipsWithoutTranscript(CaptureInputs(), _discoveredClips));







        private bool ResolveBatchOverwrite()
        {
            var colliding = new List<int>();
            var atRisk = new List<string>();
            var layout = new CueBakePlanner.BatchOutputLayout(CaptureInputs());
            for (int i = 0; i < _discoveredClips!.Count; i++)
            {
                Clip clip = _discoveredClips[i];
                string cuePath = PhonemeCueBaker.ResolveOutputPath(clip.AudioPath, layout.FolderFor(clip.AudioPath), clip.ClipId);
                if (string.IsNullOrEmpty(cuePath) || !File.Exists(cuePath)) continue;
                colliding.Add(i);
                CollectBakeOutputs(cuePath, atRisk);
            }

            string askMessage = _discoveredClips.Count == 1
                ? "The clip already has a cue file. Overwrite it, or skip it?"
                : colliding.Count == 1
                    ? $"One of {_discoveredClips.Count} clips already has a cue file. Overwrite it, or skip "
                      + "it and only bake the rest?"
                    : $"{colliding.Count} of {_discoveredClips.Count} clips already have a cue file. Overwrite "
                      + "them, or skip them and only bake what's missing?";

            if (!OverwritePolicyResolver.Resolve(
                    ref _bakeOverwrite, EditorPrefsOverwriteKey, colliding.Count, "cue file",
                    out bool overwrite,
                    askMessage: askMessage,
                    atRiskPaths: () => atRisk,
                    bakFolderName: OverwriteSnapshot.CueBakFolder,
                    backupLimit: _bakeBackupLimit,
                    logTag: "[Cue Baker]"))
            {
                return false;
            }

            if (overwrite || colliding.Count == 0) return true;

            for (int i = colliding.Count - 1; i >= 0; i--) _discoveredClips.RemoveAt(colliding[i]);
            if (_discoveredClips.Count == 0)
            {
                Debug.Log(FaceCueConsole.Compose(
                    "Nothing Left to Bake.",
                    "Every clip in the batch already has a cue file, and they were kept as they are. " +
                    "Set Existing Files, under Overwrite Policy, to Overwrite to bake them again."));
            }
            else
            {
                Debug.Log(FaceCueConsole.Compose(
                    $"Batch Kept {FaceCueConsole.Value(colliding.Count)} Existing Cue Files.",
                    "Those clips already had a cue file and were kept as they are, so only the rest " +
                    "are being baked. Set Existing Files, under Overwrite Policy, to Overwrite to bake them " +
                    "again."));
            }
            return true;
        }




        private SpokenLanguagePlan? SettleBatchConflicts()
        {
            CueBakerInputs inputs = CaptureInputs();
            SpokenLanguagePlan? plan = null;
            if (CueBakePlanner.HasSharedNames(_discoveredClips!) && !CueBakePlanner.SpokenLanguageFromBake(inputs))
            {
                plan = PlanSpokenLanguageForBake();
                try
                {
                    CueBakePlanner.DecideSharedNameLanguages(_discoveredClips!, plan, (i, n) =>
                        EditorUtility.DisplayProgressBar("Cue Baker",
                            $"Checking the language of clips that share a name {i + 1}/{n}", (float)i / n));
                }
                finally
                {
                    EditorUtility.ClearProgressBar();
                }
            }

            ClipConflicts.Result check = CueBakePlanner.FindConflicts(inputs, _discoveredClips!, plan);
            if (!FaceCueConflictPromptWindow.Resolve(ConflictWords.CueBaker, check.Conflicts, BatchOutputsInOneFolder))
            {
                _discoveredClips = null;
                return null;
            }
            _discoveredClips = CueBakePlanner.KeptClips(_discoveredClips!, check);
            return plan;
        }

        private void RunBatch()
        {






            if (Event.current != null)
            {
                EditorApplication.delayCall += RunBatch;
                return;
            }






            IInputStrategy? strategy = ResolveActiveBatchStrategy();
            if (strategy != null) DiscoverBatch(strategy);



            ReportClipsWithoutTranscript();
            if (strategy != null)
                CueBakePlanner.ReportTranscriptSourceProblem(strategy.DisplayName,
                    CueBakePlanner.TranscriptSourceProblem(CaptureInputs(), strategy, EffectiveBatchTranscriptPath(strategy)));

            if (_discoveredClips == null || _discoveredClips.Count == 0) return;


            SpokenLanguagePlan? checkPlan = SettleBatchConflicts();
            if (_discoveredClips == null || _discoveredClips.Count == 0) return;




            if (!ResolveBatchOverwrite()) return;
            if (_discoveredClips.Count == 0) return;




            _activeDiagnosticDir = ResolveActiveDiagnosticDir(EffectiveOutputDir);
            if (_activeDiagnosticDir != null)
            {
                var infoClips = new List<CueBakePlanner.BakeInfoClip>(_discoveredClips.Count);
                foreach (Clip c in _discoveredClips)
                    infoClips.Add(MakeBakeInfoClip(c.ClipId, c.AudioPath, BakeLanguageForClip(c.Transcript)));
                WriteBakeInfo(_activeDiagnosticDir, infoClips, EffectiveRecognizerId());
            }

            _batchInProgress = true;
            _batchCancelRequested = false;
            _batchIndex = 0;
            _batchDone = 0;
            _batchFailed = 0;

            _batchSpokenPlan = checkPlan;
            lock (_lowConfidenceLock) _lowConfidenceClips.Clear();
            _batchCurrentClipId = "";
            _batchSummary = "";
            _batchBakeSummary = "";
            _batchBakeOutputDir = "";

            switch (ResolveBatchMode())
            {
                case BatchExecutionMode.Threaded:
                    StartThreadedBatch();
                    break;
                case BatchExecutionMode.Synchronous:
                    RunBatchSynchronous();
                    break;
                default:



                    if (EditorPrefs.GetBool(PhonemeCueBakerThrottle.KeepEditorAwakeKey, false))
                        PhonemeCueBakerThrottle.KeepAwake();
                    EditorApplication.delayCall += BakeOneAndContinue;
                    break;
            }
        }









        private void BakeOneAndContinue()
        {
            if (!_batchInProgress || _discoveredClips == null)
            {
                FinishBatch();
                return;
            }

            int total = _discoveredClips.Count;
            if (_batchIndex < total)
                _batchCurrentClipId = _discoveredClips[_batchIndex].ClipId;




            if (_batchIndex < total && EditorUtility.DisplayCancelableProgressBar(
                "Cue Baker", $"Baking {_batchIndex + 1}/{total}: {_batchCurrentClipId}",
                (float)_batchIndex / total))
            {
                _batchCancelRequested = true;
            }

            if (_batchCancelRequested || _batchIndex >= total)
            {
                FinishBatch();
                return;
            }

            Clip clip = _discoveredClips[_batchIndex];
            Repaint();

            BakeOneClip(clip);

            _batchIndex++;
            Repaint();



            EditorApplication.delayCall += BakeOneAndContinue;
        }



        private void BakeOneClip(Clip clip)
        {
            try
            {




                _batchSpokenPlan ??= PlanSpokenLanguageForBake();
                CueBakerInputs clipInputs = CaptureInputs();
                BakeRequest request = CueBakePlanner.CreateRequest(clipInputs, clip.AudioPath, clip.Transcript,
                    new CueBakePlanner.BatchOutputLayout(clipInputs).FolderFor(clip.AudioPath),
                    clip.ClipId, _activeDiagnosticDir, _settings!, _decodeOverrides, suppressProgressBar: true, _batchSpokenPlan);
                BakeResult result = PhonemeCueBaker.Bake(request);
                _batchDone++;
                NoteSpokenLanguage(clip.ClipId, result);
                Debug.Log(
                    $"[FaceCue Batch] {clip.ClipId}: " +
                    $"{result.Document.Cues.Count} cues, " +
                    FormattableString.Invariant($"{result.Document.DurationSeconds:F2}s → {result.OutputPath}"));
            }
            catch (Exception ex)
            {
                _batchFailed++;
                if (OnnxRuntimeLoadDiagnostics.TryReportError(ex, msg => _batchSummary = msg))
                {


                    _batchCancelRequested = true;
                }
                else
                {
                    FaceCueConsole.Error(
                        "Clip " + FaceCueConsole.Value(clip.ClipId) + " Not Baked.",
                        "An error stopped this clip's bake, so it has no phoneme cue file. The batch goes on with the next " +
                        "clip. The error said: " + FaceCueConsole.Value(ex.Message),
                        null);
                }
            }
        }







        private void RunBatchSynchronous()
        {
            try
            {
                int total = _discoveredClips!.Count;
                int i = 0;
                for (; i < total; i++)
                {
                    _batchIndex = i;
                    Clip clip = _discoveredClips[i];
                    _batchCurrentClipId = clip.ClipId;




                    if (EditorUtility.DisplayCancelableProgressBar(
                        "Cue Baker", $"Baking {i + 1}/{total}: {clip.ClipId}",
                        total > 0 ? (float)i / total : 0f))
                    {
                        _batchCancelRequested = true;
                        break;
                    }
                    BakeOneClip(clip);
                }
                if (!_batchCancelRequested) _batchIndex = total;
            }
            finally
            {



                try { AssetDatabase.Refresh(); } catch {  }
                FinishBatch();
            }
        }





        private void StartThreadedBatch()
        {


            var clipsSnapshot = new List<Clip>(_discoveredClips);
            var outputLayout = new CueBakePlanner.BatchOutputLayout(CaptureInputs());
            string aggregation = ConfidenceAggregations.ToPythonName(_settings!.Recognizer.Aggregation);




            string sidecarPathSnapshot = _sidecarPath!;
            string recognizerIdSnapshot = EffectiveRecognizerId();
            string languageSnapshot = EffectiveBakeLanguage();
            BakeStrategy strategySnapshot = (BakeStrategy)_strategyIndex;


            CrossLanguageStrategy crossLanguageSnapshot = _crossLanguage;


            string? diagnosticDirSnapshot = _activeDiagnosticDir;






            var clipLanguages = new List<string>(clipsSnapshot.Count);
            foreach (var c in clipsSnapshot)
                clipLanguages.Add(BakeLanguageForClip(c.Transcript));




            var clipRecognizers = new List<string>(clipsSnapshot.Count);
            foreach (var c in clipsSnapshot)
                clipRecognizers.Add(RecognizerIdForClip(c.Transcript));








            try
            {






                if (strategySnapshot != BakeStrategy.Crude)
                    PhonemeCueBaker.Prewarm(
                        recognizerId: clipRecognizers.Count > 0 ? clipRecognizers[0] : recognizerIdSnapshot,
                        language: languageSnapshot);
            }
            catch (Exception ex)
            {
                if (!OnnxRuntimeLoadDiagnostics.TryReportError(ex, msg => _batchSummary = msg))
                {
                    _batchSummary = $"Pre-flight failed: {ex.GetType().Name}: {ex.Message}";
                    FaceCueConsole.Error(
                        "Batch Bake Not Started.",
                        "The speech recognizer could not be made ready, so no clip was baked. The error is below.\n\n" + ex,
                        null);
                }
                _batchInProgress = false;
                Repaint();
                return;
            }















            int warmupIndex = 0;
            string dialectSnapshot = BakeDialect();
            SpokenLanguagePlan spokenPlanSnapshot = _batchSpokenPlan ??= PlanSpokenLanguageForBake();
            if (clipsSnapshot.Count > 0)
            {
                Clip warmupClip = clipsSnapshot[0];
                _batchCurrentClipId = warmupClip.ClipId;
                _batchIndex = 0;
                Repaint();
                try
                {
                    var warmupRequest = new BakeRequest
                    {
                        AudioPath = warmupClip.AudioPath,
                        Transcript = warmupClip.Transcript,
                        Language = clipLanguages.Count > 0 ? clipLanguages[0] : languageSnapshot,
                        Dialect = dialectSnapshot,
                        Strategy = strategySnapshot,
                        ConfidenceAggregation = aggregation,
                        RecognizerId = clipRecognizers.Count > 0 ? clipRecognizers[0] : recognizerIdSnapshot,
                        CrossLanguage = crossLanguageSnapshot,
                    Provider = _selectedBackend,
                        OutputDirectory = outputLayout.FolderFor(warmupClip.AudioPath),
                        ClipName = warmupClip.ClipId,
                        FateLogDir = _activeDiagnosticDir,





                        BackgroundMode = false,
                        Settings = _settings,
                        DecodeOverrides = _decodeOverrides,
                        SpokenLanguage = spokenPlanSnapshot,
                    };
                    BakeResult warmupResult = PhonemeCueBaker.Bake(warmupRequest);
                    _batchDone++;
                    NoteSpokenLanguage(warmupClip.ClipId, warmupResult);
                    Debug.Log(
                        $"[FaceCue Batch] {warmupClip.ClipId} (warmup): " +
                        $"{warmupResult.Document.Cues.Count} cues, " +
                        FormattableString.Invariant($"{warmupResult.Document.DurationSeconds:F2}s → {warmupResult.OutputPath}"));
                }
                catch (Exception ex)
                {
                    _batchFailed++;
                    FaceCueConsole.Error(
                        "Clip " + FaceCueConsole.Value(warmupClip.ClipId) + " Not Baked.",
                        "An error stopped this clip's bake, so it has no phoneme cue file. The batch goes on with the " +
                        "next clip. The error said: " + FaceCueConsole.Value(ex.Message),
                        null);
                }
                warmupIndex = 1;
            }



            if (warmupIndex >= clipsSnapshot.Count)
            {
                _batchIndex = clipsSnapshot.Count;
                try { AssetDatabase.Refresh(); } catch {  }
                FinishBatch();
                return;
            }




            var workerClips = clipsSnapshot.GetRange(warmupIndex, clipsSnapshot.Count - warmupIndex);
            var workerLanguages = clipLanguages.GetRange(warmupIndex, clipLanguages.Count - warmupIndex);
            var workerRecognizers = clipRecognizers.GetRange(warmupIndex, clipRecognizers.Count - warmupIndex);







            InstallThreadGatedLogHandler();

            _batchPendingFinish = false;
            _batchWorker = new Thread(() => BatchWorkerLoop(workerClips, outputLayout, aggregation, sidecarPathSnapshot, workerRecognizers, workerLanguages, dialectSnapshot, strategySnapshot, crossLanguageSnapshot, diagnosticDirSnapshot, spokenPlanSnapshot, baseIndex: warmupIndex))
            {
                IsBackground = true,
                Name = "FaceCue Batch Bake",
            };
            _batchWorker.Start();
            EditorApplication.update += PollBatchProgress;
        }





        private void InstallThreadGatedLogHandler()
        {
            if (_savedLogHandler != null) return;
            _mainThreadId = Thread.CurrentThread.ManagedThreadId;
            _savedLogHandler = Debug.unityLogger.logHandler;
            Debug.unityLogger.logHandler = new ThreadGatedLogHandler(
                _savedLogHandler, _mainThreadId, _batchLogQueue);
        }

        private void RestoreLogHandler()
        {
            if (_savedLogHandler == null) return;


            if (Debug.unityLogger.logHandler is ThreadGatedLogHandler)
            {
                Debug.unityLogger.logHandler = _savedLogHandler;
            }
            _savedLogHandler = null;
        }





        private sealed class ThreadGatedLogHandler : UnityEngine.ILogHandler
        {
            private readonly UnityEngine.ILogHandler _inner;
            private readonly int _mainThreadId;
            private readonly ConcurrentQueue<(LogType Level, string Message)> _queue;

            public ThreadGatedLogHandler(
                UnityEngine.ILogHandler inner,
                int mainThreadId,
                ConcurrentQueue<(LogType Level, string Message)> queue)
            {
                _inner = inner;
                _mainThreadId = mainThreadId;
                _queue = queue;
            }

            public void LogFormat(LogType logType, UnityEngine.Object context, string format, params object[] args)
            {
                if (Thread.CurrentThread.ManagedThreadId == _mainThreadId)
                {
                    _inner.LogFormat(logType, context, format, args);
                    return;
                }
                string msg;
                try { msg = (args == null || args.Length == 0) ? format : string.Format(format, args); }
                catch { msg = format ?? "(null)"; }
                _queue.Enqueue((logType, "[off-thread] " + msg));
            }

            public void LogException(Exception exception, UnityEngine.Object context)
            {
                if (Thread.CurrentThread.ManagedThreadId == _mainThreadId)
                {
                    _inner.LogException(exception, context);
                    return;
                }
                _queue.Enqueue((LogType.Exception, "[off-thread] " + (exception?.ToString() ?? "(null exception)")));
            }
        }



















        private void BatchWorkerLoop(List<Clip> clips, CueBakePlanner.BatchOutputLayout outputLayout, string aggregation, string sidecarPath, List<string> recognizers, List<string> languages, string dialect, BakeStrategy strategy, CrossLanguageStrategy crossLanguage, string? diagnosticDir, SpokenLanguagePlan spokenPlan, int baseIndex = 0)
        {
            int total = clips.Count;
            try
            {
                for (int i = 0; i < total; i++)
                {
                    if (_batchCancelRequested) break;
                    Clip clip = clips[i];
                    _batchCurrentClipId = clip.ClipId;
                    _batchIndex = baseIndex + i;
                    try
                    {


                        SidecarLoadResult iterSidecar = PipelineSettingsSidecar.Load(sidecarPath);
                        SettingsContainer iterSettings = iterSidecar.Container;
                        var request = new BakeRequest
                        {
                            AudioPath = clip.AudioPath,
                            Transcript = clip.Transcript,
                            Language = languages[i],
                            Dialect = dialect,
                            Strategy = strategy,
                            ConfidenceAggregation = aggregation,
                            RecognizerId = i < recognizers.Count ? recognizers[i] : recognizers[recognizers.Count - 1],
                            CrossLanguage = crossLanguage,
                            OutputDirectory = outputLayout.FolderFor(clip.AudioPath),
                            ClipName = clip.ClipId,
                            FateLogDir = diagnosticDir,
                            BackgroundMode = true,
                            Settings = iterSettings,
                            DecodeOverrides = iterSidecar.DecodeOverrides,
                            SpokenLanguage = spokenPlan,
                        };
                        BakeResult result = PhonemeCueBaker.Bake(request);
                        _batchDone++;
                        NoteSpokenLanguage(clip.ClipId, result);





                        _batchLogQueue.Enqueue((LogType.Log,
                            $"[FaceCue Batch] {clip.ClipId}: " +
                            $"{result.Document.Cues.Count} cues, " +
                            FormattableString.Invariant($"{result.Document.DurationSeconds:F2}s → {result.OutputPath}")));
                    }
                    catch (Exception ex)
                    {
                        _batchFailed++;
                        _batchLogQueue.Enqueue((LogType.Error, FaceCueConsole.Compose(
                            "Clip " + FaceCueConsole.Value(clip.ClipId) + " Not Baked.",
                            "An error stopped this clip's bake, so it has no phoneme cue file. The batch goes on with " +
                            "the next clip. The error said: " + FaceCueConsole.Value(ex.Message))));
                    }
                }
                _batchIndex = baseIndex + total;
            }
            finally
            {
                _batchPendingFinish = true;
            }
        }





        private void PollBatchProgress()
        {



            DrainBatchLogQueue();

            Repaint();
            if (!_batchPendingFinish) return;

            EditorApplication.update -= PollBatchProgress;
            try { _batchWorker?.Join(100); } catch {  }
            _batchWorker = null;
            _batchPendingFinish = false;
            try { AssetDatabase.Refresh(); } catch {  }


            DrainBatchLogQueue();



            RestoreLogHandler();
            FinishBatch();
        }




        private void DrainBatchLogQueue()
        {
            const int maxPerTick = 32;
            int drained = 0;
            while (drained < maxPerTick && _batchLogQueue.TryDequeue(out var rec))
            {
                switch (rec.Level)
                {
                    case LogType.Error:
                        Debug.LogError(rec.Message);
                        break;
                    case LogType.Warning:
                        Debug.LogWarning(rec.Message);
                        break;
                    default:
                        Debug.Log(rec.Message);
                        break;
                }
                drained++;
            }
        }





        private void FinishBatch()
        {


            EditorUtility.ClearProgressBar();
            int total = _discoveredClips?.Count ?? 0;
            int cancelled = _batchCancelRequested ? Math.Max(0, total - _batchIndex) : 0;
            _batchSummary = cancelled > 0
                ? $"{_batchDone}/{total} succeeded, {_batchFailed} failed, {cancelled} cancelled."
                : $"{_batchDone}/{total} succeeded ({_batchFailed} failed).";
            if (_batchDone > 0)
            {
                _batchBakeSummary = _batchSummary;
                _batchBakeOutputDir = EffectiveOutputDir;
            }
            _batchInProgress = false;
            _batchCancelRequested = false;
            _batchCurrentClipId = "";
            _batchSpokenPlan = null;


            PhonemeCueBakerThrottle.Restore();
            Repaint();
            ReportLowConfidenceLanguages();
        }



        private SpokenLanguagePlan PlanSpokenLanguageForBake()
        {
            SpokenLanguagePlan plan = CueBakePlanner.PlanSpokenLanguage(CaptureInputs(), _resolver?.Manifest);
            if (plan.AudioDetectorMissing) CueBakePlanner.ReportAudioDetectorMissing(plan.Mode);
            return plan;
        }


        private void NoteSpokenLanguage(string clipId, BakeResult result)
        {
            if (result == null || !result.SpokenLanguage.LowConfidence) return;
            lock (_lowConfidenceLock) _lowConfidenceClips.Add(clipId);
        }

        private void ReportLowConfidenceLanguages()
        {
            List<string> clips;
            lock (_lowConfidenceLock)
            {
                if (_lowConfidenceClips.Count == 0) return;
                clips = new List<string>(_lowConfidenceClips);
                _lowConfidenceClips.Clear();
            }
            CueBakePlanner.ReportLowConfidenceLanguages(clips, showDialog: true);
        }

        private void OnDisable()
        {





            Firecrest.Systems.FaceCue.Editor.FaceCueTierState.OnChanged -= Repaint;
            DownloadFolderStore.Changed -= OnDownloadFolderChanged;
            if (_batchInProgress) _batchCancelRequested = true;
            EditorApplication.update -= PollBatchProgress;



            RestoreLogHandler();
            FolderListingCache.Changed -= Repaint;


            PhonemeCueBakerThrottle.Restore();

            PhonemeCueBaker.Release();
            TtsAudioGenerator.Release();
            AsrTranscriptGenerator.Release();
        }




        private void OnDownloadFolderChanged()
        {
            _resolver?.Manifest.ForgetAllSessionVerification();
            RefreshModelStatus();
            Repaint();
        }

        private void RefreshModelStatus()
        {


            _resolver ??= new CompoundModelAssetResolver();

            string recognizerId = EffectiveRecognizerId();
            string language = EffectiveBakeLanguage();




            bool dialogOpen = false;
            Action onSlowStart = () =>
            {
                if (dialogOpen) return;
                dialogOpen = true;
                EditorUtility.DisplayProgressBar(
                    "Cue Baker",
                    $"Verifying model hashes ({recognizerId})…",
                    0.5f);
            };

            try
            {
                _modelStatusOk = _resolver.IsAvailable(recognizerId, language, onSlowStart);
                _modelStatusCached = _resolver.DescribeSource(recognizerId, language, onSlowStart);
                try { _transcriptModelOk = AsrTranscriptGenerator.IsModelAvailable(_resolver.Manifest, onSlowStart, SelectedTranscriptPackId()); }
                catch { _transcriptModelOk = false; }
                RefreshLanguageDetectionModel();
                try { _ttsModelOk = TtsAudioGenerator.IsModelAvailable(_resolver.Manifest, onSlowStart); }
                catch { _ttsModelOk = false; }
                RefreshTranscriptionSupportedLanguages();
                try { _updatesAvailable = _resolver.Manifest.AnyPackUpdateAvailable(); }
                catch { _updatesAvailable = false; }
            }
            finally
            {
                if (dialogOpen) EditorUtility.ClearProgressBar();
            }
            Repaint();
        }








        private void ForceReverifyModel()
        {
            _resolver ??= new CompoundModelAssetResolver();
            string recognizerId = EffectiveRecognizerId();
            string language = EffectiveBakeLanguage();
            try
            {
                EditorUtility.DisplayProgressBar(
                    "Cue Baker",
                    $"Re-verifying model hashes ({recognizerId})… full SHA pass.",
                    0.5f);



                if (!_resolver.Disk.IsAvailable(recognizerId))
                {
                    _resolver.Manifest.ReVerify(recognizerId, language, out _);
                }
                _modelStatusOk = _resolver.IsAvailable(recognizerId, language, onSlowVerifyStart: null);
                _modelStatusCached = _resolver.DescribeSource(recognizerId, language, onSlowVerifyStart: null);
                try { _transcriptModelOk = AsrTranscriptGenerator.IsModelAvailable(_resolver.Manifest, packId: SelectedTranscriptPackId()); }
                catch { _transcriptModelOk = false; }
                try { _ttsModelOk = TtsAudioGenerator.IsModelAvailable(_resolver.Manifest); }
                catch { _ttsModelOk = false; }
                RefreshTranscriptionSupportedLanguages();
                try { _updatesAvailable = _resolver.Manifest.AnyPackUpdateAvailable(); }
                catch { _updatesAvailable = false; }
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
            Repaint();
        }
    }
}
#endif
