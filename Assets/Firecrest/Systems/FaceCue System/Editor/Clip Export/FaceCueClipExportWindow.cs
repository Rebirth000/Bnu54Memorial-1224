// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.







#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using Firecrest.Editor;
using Firecrest.Systems.FaceCue.Editor.Baker;
using UnityEditor;
using UnityEngine;
using FaceCueDrawers = Firecrest.Systems.FaceCue.Editor.FaceCueEditorDrawers;

namespace Firecrest.Systems.FaceCue.Editor
{
	internal sealed class FaceCueClipExportWindow : EditorWindow
	{
		internal enum InputSource
		{
			AudioClip = 0,
			PhonemeCues = 1,
		}

		private const string WindowTitle = "Animation Clip Export";
		private const string Prefix = "FCD:clipExport:";
		private const string PrefSource = Prefix + "source";
		private const string PrefMode = Prefix + "mode";
		private const string PrefAudioPath = Prefix + "audioPath";
		private const string PrefAudioFolder = Prefix + "audioFolder";
		private const string PrefCuePath = Prefix + "cuePath";
		private const string PrefCueFolder = Prefix + "cueFolder";
		private const string PrefShowAdvanced = Prefix + "showAdvanced";
		private const string PrefShowExpert = Prefix + "showExpert";
		private const string PrefFoldPrefix = Prefix + "fold.";

		private static readonly string[] AudioExtensions = { ".wav", ".ogg", ".mp3", ".flac", ".aif", ".aiff" };
		private static readonly string[] PhonemeEndings = { "_phonemes.json" };
		private static readonly string[] EmotionEndings = { "_emotions.json" };
		private const string PrefAudioSubfolders = Prefix + "audioIncludeSubfolders";
		private const string PrefCueSubfolders = Prefix + "cueIncludeSubfolders";
		private const string PrefKeepSubfolders = Prefix + "keepSubfolders";
		private static readonly string[] SourceOptions = { "Audio Clip", "Phoneme Cues" };
		private static readonly string[] ModeOptions = { "Single", "Batch" };
		private static readonly string[] FrameRateOptions = { "24", "25", "30", "60" };
		private static readonly string[] CaptureOptions = { "As Shown", "FaceCue Only" };
		private static readonly string[] CaptureRateOptions = { "Resample From 60", "Step At Export Rate" };

		private static readonly IReadOnlyList<EnumSegment> DestinationSegments = new[]
		{
			new EnumSegment((int)ExportDestination.Unity, "Unity"),
			new EnumSegment((int)ExportDestination.Blender, "Blender"),
		};

		private static readonly IReadOnlyList<EnumSegment> FileFormatSegments = new[]
		{
			new EnumSegment((int)ClipFileFormat.AnimationClip, "Animation Clip"),
			new EnumSegment((int)ClipFileFormat.Fbx, "FBX"),
		};

		private static readonly IReadOnlyList<EnumSegment> KeyReductionSegments = new[]
		{
			new EnumSegment((int)KeyReduction.None, "None"),
			new EnumSegment((int)KeyReduction.Light, "Light"),
			new EnumSegment((int)KeyReduction.Strong, "Strong"),
		};

		[AldebaranDenebShohin(s_voluteHachureClavius)] private const string GargouilladeFomalhautYamadori = "No attempt may be made to derive the source of the compiled parts.";
		private static readonly Color TopBarAdvancedTint = new Color(0xBB / 255f, 0x8F / 255f, 0x1C / 255f, 1f);
		private static readonly Color TopBarExpertTint = new Color(0x8C / 255f, 0x1B / 255f, 0x1B / 255f, 1f);

		private const float PaneContentPadV = 6f;
		private const float BodyContentPadH = 6f;

		[AldebaranDenebShohin(kMainspringGrandsire)] private const string s_voluteHachureClavius = "(c) 2026 Christos Nasioutzikis.";
		[SerializeField] private GameObject _character;
		[SerializeField] private Transform _clipRoot;

		private ClipExportSettings _settings;



		private readonly List<(string label, string path)> _meshChoices = new List<(string label, string path)>();
		private GameObject _meshChoicesFor;
		private Transform _meshChoicesRoot;
		private readonly HashSet<string> _meshesLeftOut = new HashSet<string>(StringComparer.Ordinal);

		private InputSource _source;
		private int _modeIndex;
		private string _audioPath = "";
		private string _audioFolder = "";
		private bool _audioIncludeSubfolders;
		private bool _cueIncludeSubfolders;
		private bool _keepSubfolders = true;
		private string _cuePath = "";
		private string _cueFolder = "";
		private bool _showAdvanced;
		private bool _showExpert;

		private bool _inputExpanded = true;
		private bool _clipsExpanded = true;
		private bool _outputExpanded = true;
		private bool _overwriteExpanded = true;
		private bool _exportExpanded = true;
		private bool _resultsExpanded = true;

		private Vector2 _scroll;


		[AldebaranDenebShohin(nameof(JessesBallotade))] private const string kMainspringGrandsire = "Teaching an AI model from this material is not allowed without permission."; [System.Diagnostics.Conditional("PIROUETTE_HOKIDACHI_PILASTER")] private sealed class AldebaranDenebShohin : Attribute { public AldebaranDenebShohin(string text) { _ = text; } }
		private InputPlan _plan;


		private string _resultSummary;
		private MessageType _resultType = MessageType.None;
		private string _lastSavedClip;
		private string _lastFolder;


		private sealed class PlannedLine
		{
			public string Name;
			public string Origin;
			public TextAsset PhonemeCues;
			public TextAsset EmotionCues;
		}


		private readonly struct MatchLine
		{
			public readonly string Name;
			public readonly bool Phonemes;
			public readonly bool Emotion;

			public MatchLine(string name, bool phonemes, bool emotion)
			{
				Name = name;
				Phonemes = phonemes;
				Emotion = emotion;
			}
		}


		private sealed class InputPlan
		{
			public FolderListing Listing;
			public readonly List<PlannedLine> Lines = new List<PlannedLine>();
			public readonly List<string> Unbaked = new List<string>();
			public int Found;
			public string Problem;

			[PompadourBordureNupp(nameof(_yamadoriChypreBallotadeDeckle))] private const string s_kettlestitchRigel = "A modified or repackaged version of this may not be distributed."; [System.Diagnostics.Conditional("BEWIT_BALLOTADE")] private sealed class PompadourBordureNupp : Attribute { public PompadourBordureNupp(string text) { _ = text; } }
			public bool ShowReadout;
			public bool Lights;
			public TextAsset PhonemeFile;
			public TextAsset EmotionFile;
			public int PhonemeCount;
			public int EmotionCount;

			public int Total = -1;


			public readonly List<MatchLine> Matches = new List<MatchLine>();
			public int Mismatched;

			[PompadourBordureNupp(nameof(s_kettlestitchRigel))] private const string _yamadoriChypreBallotadeDeckle = "Taking apart the compiled assemblies is outside what you are permitted to do.";
			public string BakedCuesReadout;
		}


		[MenuItem("Tools/FaceCue/Animation Clip Export", priority = 60)]
		internal static void Open()
		{
			var window = GetWindow<FaceCueClipExportWindow>(WindowTitle);
			window.minSize = new Vector2(460, 520);
			window.Show();
		}








		internal static void OpenFromComposer(FaceCueBrain brain, AudioClip audioClip, TextAsset phonemeCues)
		{
			var window = GetWindow<FaceCueClipExportWindow>(WindowTitle);
			window.minSize = new Vector2(460, 520);
			window.LoadComposerSelection(brain, audioClip, phonemeCues);
			window.Show();
			window.Focus();
		}

		internal void LoadComposerSelection(FaceCueBrain brain, AudioClip audioClip, TextAsset phonemeCues)
		{
			_character = brain != null ? brain.gameObject : null;
			_clipRoot = null;
			SetMode(0);

			string audioAssetPath = audioClip != null ? AssetDatabase.GetAssetPath(audioClip) : "";
			bool composerShowsAudioBake = !string.IsNullOrEmpty(audioAssetPath)
				&& phonemeCues != null
				&& ClipExportCueLookup.Find(_character, audioClip.name, emotion: false) == phonemeCues;

			if (composerShowsAudioBake)
			{
				SetSource(InputSource.AudioClip);
				SetPath(ref _audioPath, PrefAudioPath, audioAssetPath);
			}
			else
			{
				SetSource(InputSource.PhonemeCues);
				SetPath(ref _cuePath, PrefCuePath, phonemeCues != null ? AssetDatabase.GetAssetPath(phonemeCues) : "");
			}
			InvalidatePlan();
			Repaint();
		}


		internal static Action<string, FieldTier> RowTraceForTests;

		private static FieldTier Traced(string label, FieldTier tier)
		{
			if (RowTraceForTests != null && FaceCueTierState.ShouldRender(tier)) RowTraceForTests(label, tier);
			return tier;
		}


		internal void SetTiersForTests(bool advanced, bool expert)
		{
			_showAdvanced = advanced;
			_showExpert = expert;
		}

		internal InputSource Source => _source;
		internal bool IsBatch => _modeIndex == 1;
		internal GameObject Character => _character;
		internal string AudioPath => _audioPath;
		internal string CuePath => _cuePath;

		private void OnEnable()
		{
			titleContent = new GUIContent(WindowTitle);
			wantsMouseMove = true;

			_settings = ClipExportSettings.Load();
			_source = (InputSource)Mathf.Clamp(EditorPrefs.GetInt(PrefSource, 0), 0, 1);
			_modeIndex = Mathf.Clamp(EditorPrefs.GetInt(PrefMode, 0), 0, 1);
			_audioPath = EditorPrefs.GetString(PrefAudioPath, "");
			_audioFolder = EditorPrefs.GetString(PrefAudioFolder, "");
			_cuePath = EditorPrefs.GetString(PrefCuePath, "");
			_cueFolder = EditorPrefs.GetString(PrefCueFolder, "");
			_audioIncludeSubfolders = EditorPrefs.GetBool(PrefAudioSubfolders, false);
			_cueIncludeSubfolders = EditorPrefs.GetBool(PrefCueSubfolders, false);
			_keepSubfolders = EditorPrefs.GetBool(PrefKeepSubfolders, true);
			_showAdvanced = EditorPrefs.GetBool(PrefShowAdvanced, false);
			_showExpert = EditorPrefs.GetBool(PrefShowExpert, false);

			_inputExpanded = EditorPrefs.GetBool(PrefFoldPrefix + "input", true);
			_clipsExpanded = EditorPrefs.GetBool(PrefFoldPrefix + "clips", true);
			_outputExpanded = EditorPrefs.GetBool(PrefFoldPrefix + "output", true);
			_overwriteExpanded = EditorPrefs.GetBool(PrefFoldPrefix + "overwrite", true);
			_exportExpanded = EditorPrefs.GetBool(PrefFoldPrefix + "export", true);
			_resultsExpanded = EditorPrefs.GetBool(PrefFoldPrefix + "results", true);

			FaceCueTierState.OnChanged += Repaint;
			InvalidatePlan();
		}

		private void OnDisable()
		{
			FaceCueTierState.OnChanged -= Repaint;
		}

		private void OnFocus()
		{

			_settings = ClipExportSettings.Load();
			InvalidatePlan();
		}

		private void OnProjectChange() => InvalidatePlan();

		private void OnGUI()
		{
			using var tierOverride = FaceCueTierState.LocalOverride(_showAdvanced, _showExpert);
			using var sectionBypass = FaceCueSectionState.OverrideBypass();

			FaceCueDrawers.BeginThemedInspector(isCustomEditor: false);
			try
			{
				FaceCueDrawers.WindowHeader(WindowTitle, "Save what FaceCue does on a character as animation clips.");
				DrawTopControlBar();
				EditorGUILayout.Space(4);

				_scroll = EditorGUILayout.BeginScrollView(_scroll);
				GUILayout.Space(PaneContentPadV);
				EditorGUILayout.BeginHorizontal();
				GUILayout.Space(BodyContentPadH);
				EditorGUILayout.BeginVertical();
				try
				{
					FaceCueDrawers.Section("Input", ref _inputExpanded, DrawInputSectionBody);
					PersistFold("input", _inputExpanded);
					FaceCueDrawers.Section("Clips", ref _clipsExpanded, DrawClipsSectionBody);
					PersistFold("clips", _clipsExpanded);
					FaceCueDrawers.Section("Output", ref _outputExpanded, DrawOutputSectionBody);
					PersistFold("output", _outputExpanded);
					FaceCueDrawers.Section("Export", ref _exportExpanded, DrawExportSectionBody);
					PersistFold("export", _exportExpanded);
					FaceCueDrawers.Section("Results", ref _resultsExpanded, DrawResultsSectionBody);
					PersistFold("results", _resultsExpanded);
				}
				finally
				{
					EditorGUILayout.EndVertical();
					GUILayout.Space(BodyContentPadH);
					EditorGUILayout.EndHorizontal();
					GUILayout.Space(PaneContentPadV);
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
			const float topBottomPad = 3f;

			bool advancedAvail = FaceCueTierState.AdvancedAvailable;
			bool expertAvail = FaceCueTierState.ExpertAvailable;

			GUILayout.Space(topBottomPad);
			EditorGUILayout.BeginHorizontal(GUILayout.Height(rowH));
			try
			{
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
				DrawTopBarSeparator();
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
			_inputExpanded = _clipsExpanded = _outputExpanded = _exportExpanded = _resultsExpanded = expanded;
			_overwriteExpanded = expanded;
			PersistFold("input", expanded);
			PersistFold("clips", expanded);
			PersistFold("output", expanded);
			PersistFold("overwrite", expanded);
			PersistFold("export", expanded);
			PersistFold("results", expanded);
			Repaint();
		}


		private static void PersistFold(string key, bool value)
		{
			if (EditorPrefs.GetBool(PrefFoldPrefix + key, true) != value) EditorPrefs.SetBool(PrefFoldPrefix + key, value);
		}





		private void DrawInputSectionBody()
		{
			FaceCueDrawers.Field<GameObject>("Character",
				() => _character,
				v =>
				{
					if (v == _character) return;
					_character = v;
					InvalidatePlan();
				},
				Traced("Character", FieldTier.Basic),
				tooltip: "The character the animation clips are made for. They record what FaceCue does on this " +
					"character for each line, and the character itself is left as it is.",
				selectionKey: Prefix + "character");

			FaceCueDrawers.SegmentedRowField("Source", SourceOptions,
				() => (int)_source,
				v => SetSource((InputSource)v),
				Traced("Source", FieldTier.Basic),
				tooltip: "What you pick to export.\n\n" +
					"Audio Clip: the audio, matched to its baked cues the way the character finds them in play.\n" +
					"Phoneme Cues: the cue files the Cue Baker saved, picked directly.",
				selectionKey: Prefix + "source");

			FaceCueDrawers.SegmentedRowField("Mode", ModeOptions,
				() => _modeIndex,
				SetMode,
				Traced("Mode", FieldTier.Basic),
				tooltip: "Whether to export one or a whole folder.\n\n" +
					"Single: one audio clip or phoneme cue file.\n" +
					"Batch: every one in a folder.",
				selectionKey: Prefix + "mode");

			if (_source == InputSource.AudioClip)
			{
				if (_modeIndex == 0) DrawAudioClipRow();
				else
				{
					DrawFolderRow("Audio Path", ref _audioFolder, PrefAudioFolder, "Browse for the audio folder.",
						"The folder of audio clips to export. A clip with no baked cues is skipped.");
					FolderListingRows.IncludeSubfolders(() => _audioIncludeSubfolders,
						v => { _audioIncludeSubfolders = v; EditorPrefs.SetBool(PrefAudioSubfolders, v); InvalidatePlan(); },
						Prefix + "audioIncludeSubfolders", FolderListingRows.IncludeTooltipByName);
				}
			}
			else
			{
				if (_modeIndex == 0) DrawCueFileRow();
				else
				{
					DrawFolderRow("Phoneme Cue Path", ref _cueFolder, PrefCueFolder, "Browse for the cue folder.",
						"The folder of phoneme cue files to export, each with the emotion cue file beside it.");
					FolderListingRows.IncludeSubfolders(() => _cueIncludeSubfolders,
						v => { _cueIncludeSubfolders = v; EditorPrefs.SetBool(PrefCueSubfolders, v); InvalidatePlan(); },
						Prefix + "cueIncludeSubfolders", FolderListingRows.IncludeTooltip);
				}
			}

			InputPlan plan = Plan();
			if (_modeIndex == 1)
				FolderListingRows.FolderCheck(_folderCheck, BatchWords, BatchCheck(plan), false,
					SavesAllInOneFolder, 0, null, new Rect(0f, 0f, position.width, position.height), Repaint);
			if (plan.ShowReadout) DrawBakedCuesRow(plan);
		}


		private static readonly Color LightFound = new Color(0.30f, 0.78f, 0.34f);
		private static readonly Color LightMissing = new Color(0.90f, 0.30f, 0.30f);
		private static readonly Color LightAttention = new Color(0.95f, 0.75f, 0.22f);
		private const float LightGlyphWidth = 12f;
		private const float LightLabelGap = 1f;
		private const float LightGroupSpacing = 6f;

		private const string PhonemesName = "Phonemes";
		private const string PhonemeFileEnding = "_phonemes.json";
		private const string EmotionFileEnding = "_emotions.json";
		private const string EmotionName = "Emotion";


		private int _hoveredReadoutItem = -1;

		private static GUIStyle _cueNameStyle;
		private static GUIStyle CueNameStyle => _cueNameStyle ??= new GUIStyle(EditorStyles.label)
		{
			normal = { textColor = FaceCueClipComposerControl.CueFieldLabelColor },
		};


		private static GUIStyle _countStyle;
		private static GUIStyle CountStyle => _countStyle ??= new GUIStyle(EditorStyles.label)
		{
			padding = new RectOffset(0, 0, 0, 0),
		};

		private static GUIStyle _countNameStyle;
		private static GUIStyle CountNameStyle => _countNameStyle ??= new GUIStyle(CountStyle)
		{
			normal = { textColor = FaceCueClipComposerControl.CueFieldLabelColor },
		};

		private void DrawBakedCuesRow(InputPlan plan)
		{
			FieldTier tier = Traced("Baked Cues", FieldTier.Basic);
			if (!FaceCueTierState.ShouldRender(tier)) return;
			Rect row = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none,
				GUILayout.Height(FaceCueEditorDrawers.ReadOnlyTextRowHeight()), GUILayout.ExpandWidth(true));
			FaceCueEditorDrawers.ReadOnlyPaintedValueRow(row, "Baked Cues", value =>
			{
				if (plan.Lights) DrawLights(value, plan);
				else DrawCounts(value, plan);
			}, tier, grayed: false);
		}

		private void DrawLights(Rect value, InputPlan plan)
		{
			float x = value.x;
			Rect phonemes = DrawLight(value, ref x, PhonemesName, plan.PhonemeFile != null ? LightFound : LightMissing);
			Rect emotion = DrawLight(value, ref x, EmotionName, plan.EmotionFile != null ? LightFound : LightMissing);

			HoverReadout(0, phonemes, false, expanded => plan.PhonemeFile != null
				? LightTooltip(LightFound, "Phoneme cue file found", "File", plan.PhonemeFile.name)
				: LightTooltip(LightMissing, "No phoneme cue file", "Export", "Nothing to export"));
			HoverReadout(1, emotion, false, expanded => plan.EmotionFile != null
				? LightTooltip(LightFound, "Emotion cue file found", "File", plan.EmotionFile.name)
				: LightTooltip(LightMissing, "No emotion cue file", "Clips", "The mouth, without an emotion"));
		}


		private static Rect DrawLight(Rect value, ref float x, string name, Color light)
		{
			float start = x;
			DrawLightGlyph(new Rect(x, value.y, LightGlyphWidth, value.height), light);
			x += LightGlyphWidth + LightLabelGap;
			float width = CueNameStyle.CalcSize(new GUIContent(name)).x;
			GUI.Label(new Rect(x, value.y, width, value.height), name, CueNameStyle);
			x += width + LightGroupSpacing;
			return new Rect(start, value.y, x - start - LightGroupSpacing, value.height);
		}

		private static void DrawLightGlyph(Rect rect, Color light)
		{
			Color previous = GUI.color;
			GUI.color = light;
			GUI.Label(rect, "●", EditorStyles.boldLabel);
			GUI.color = previous;
		}



		private void DrawCounts(Rect value, InputPlan plan)
		{
			string of = plan.Total >= 0 ? " of " + plan.Total : string.Empty;
			float x = value.x;
			if (plan.Mismatched > 0)
			{
				DrawLightGlyph(new Rect(x, value.y, LightGlyphWidth, value.height), LightAttention);
				x += LightGlyphWidth + LightLabelGap;
			}
			x += CueNameStyle.padding.left;
			x = DrawText(value, x, plan.PhonemeCount + of + " ", CountStyle);
			x = DrawText(value, x, PhonemesName, CountNameStyle);
			x = DrawText(value, x, ", " + plan.EmotionCount + of + " ", CountStyle);
			x = DrawText(value, x, EmotionName, CountNameStyle);

			HoverReadout(2, new Rect(value.x, value.y, x - value.x, value.height), true,
				expanded => CountTooltip(plan, expanded));
		}

		private static float DrawText(Rect value, float x, string text, GUIStyle style)
		{
			float width = style.CalcSize(new GUIContent(text)).x;
			GUI.Label(new Rect(x, value.y, width, value.height), text, style);
			return x + width;
		}



		internal static int HoverForTests = -1;
		internal static bool ExpandForTests;



		private bool _readoutShift;



		private void HoverReadout(int item, Rect hit, bool expandable, Func<bool, Action<Rect>> tooltip)
		{
			Event current = Event.current;
			bool shiftBefore = _readoutShift;
			switch (current.type)
			{
				case EventType.KeyDown:
				case EventType.KeyUp:
				case EventType.MouseDown:
				case EventType.MouseUp:
				case EventType.MouseMove:
				case EventType.MouseDrag:
				case EventType.ScrollWheel:
					_readoutShift = current.shift;
					break;
			}
			bool expanded = expandable && (ExpandForTests || _readoutShift);

			bool over = HoverForTests >= 0 ? HoverForTests == item : hit.Contains(current.mousePosition);
			bool pinned = expandable && _readoutShift && _hoveredReadoutItem == item;
			bool shown = over || pinned;
			if (current.type != EventType.Repaint && current.type != EventType.Layout)
			{
				if (shown != (_hoveredReadoutItem == item))
				{
					_hoveredReadoutItem = shown ? item : -1;
					Repaint();
				}
				else if (shown && shiftBefore != _readoutShift) Repaint();
			}
			if (shown && current.type == EventType.Repaint)
				FaceCueDrawers.RequestDeferredTooltip(hit, tooltip(expanded));
		}

		private Action<Rect> LightTooltip(Color light, string state, string rowLabel, string rowText)
		{
			var header = new List<FaceCueRichTooltipChip>(1) { StateChip(state, light) };
			var rows = new List<FaceCueRichTooltipRow>(1)
			{
				FaceCueRichTooltipRow.Stretched(rowLabel, FaceCueRichTooltipChip.Neutral(rowText)),
			};
			return ReadoutTooltip(header, rows, rows, false, false, rowLabel);
		}

		private static FaceCueRichTooltipChip StateChip(string text, Color light)
			=> FaceCueRichTooltipChip.Swatched(text, LightGlyphWidth, r => DrawLightGlyph(r, light));


		private const int MatchLinesShown = 20;
		private const string MismatchedLabel = "Mismatched";
		private const string AudioColumn = "Audio Clip";
		private const string CueColumn = "Phoneme Cue File";

		private Action<Rect> CountTooltip(InputPlan plan, bool expanded)
		{
			bool byAudio = plan.Total >= 0;
			var header = new List<FaceCueRichTooltipChip>(1)
			{
				FaceCueRichTooltipChip.Neutral(byAudio
					? Count(plan.Total, "audio clip", "audio clips") + " in the folder"
					: Count(plan.PhonemeCount, "phoneme cue file", "phoneme cue files") + " in the folder"),
			};

			var summary = new List<FaceCueRichTooltipRow>(3)
			{
				FaceCueRichTooltipRow.Stretched(PhonemesName, FaceCueRichTooltipChip.Neutral(byAudio
					? plan.PhonemeCount + " of " + plan.Total + ", these are exported"
					: plan.PhonemeCount + ", all exported")),
				FaceCueRichTooltipRow.Stretched(EmotionName, FaceCueRichTooltipChip.Neutral(byAudio
					? plan.EmotionCount + " of " + plan.Total
					: plan.EmotionCount + " with an emotion cue file beside them")),
			};
			if (plan.Mismatched > 0)
				summary.Add(FaceCueRichTooltipRow.Stretched(MismatchedLabel, StateChip(byAudio
					? plan.Mismatched + " with an emotion but no phonemes"
					: Count(plan.Mismatched, "emotion cue file", "emotion cue files") + " with no phoneme cue file",
					LightAttention)));


			var lines = new List<MatchLine>(plan.Matches);
			lines.Sort((a, b) =>
			{
				int rank = MatchRank(a).CompareTo(MatchRank(b));
				return rank != 0 ? rank : string.CompareOrdinal(a.Name, b.Name);
			});
			string widest = byAudio ? AudioColumn : CueColumn;
			if (MismatchedLabel.Length > widest.Length) widest = MismatchedLabel;
			foreach (MatchLine line in lines)
				if (line.Name.Length > widest.Length) widest = line.Name;

			Rect host = TooltipHost();
			float labelWidth = TooltipLabelWidth(widest, host);
			return anchor =>
			{


				float room = Mathf.Max(RoomAbove(anchor), RoomBelow(anchor, host));
				int limit = Mathf.Min(lines.Count, MatchLinesShown);
				List<FaceCueRichTooltipRow> table = MatchTable(summary, byAudio, lines, limit);
				while (limit > 1 && Footprint(header, summary, table, labelWidth, host).y > room)
					table = MatchTable(summary, byAudio, lines, --limit);
				DrawPlaced(anchor, host, header, expanded ? table : summary, table, expanded, true, labelWidth);
			};
		}


		private static List<FaceCueRichTooltipRow> MatchTable(List<FaceCueRichTooltipRow> summary, bool byAudio,
			List<MatchLine> lines, int limit)
		{
			var table = new List<FaceCueRichTooltipRow>(summary.Count + limit + 3);
			table.AddRange(summary);
			table.Add(FaceCueRichTooltipRow.Separator);
			table.Add(byAudio
				? FaceCueRichTooltipRow.Divided(AudioColumn, new[]
				{
					FaceCueRichTooltipChip.Neutral(PhonemesName), FaceCueRichTooltipChip.Neutral(EmotionName),
				})
				: FaceCueRichTooltipRow.Stretched(CueColumn, FaceCueRichTooltipChip.Neutral(EmotionName)));

			int shown = lines.Count > limit ? Mathf.Max(0, limit - 1) : lines.Count;
			for (int i = 0; i < shown; i++)
			{
				MatchLine line = lines[i];
				if (byAudio)
					table.Add(FaceCueRichTooltipRow.Divided(line.Name, new[]
					{
						FoundChip(line.Phonemes), FoundChip(line.Emotion),
					}));
				else
					table.Add(FaceCueRichTooltipRow.Stretched(line.Name, line.Phonemes
						? FoundChip(line.Emotion)
						: StateChip("Emotion only, no phoneme cue file", LightAttention)));
			}
			if (shown < lines.Count)
				table.Add(FaceCueRichTooltipRow.Stretched("More",
					FaceCueRichTooltipChip.Neutral(Count(lines.Count - shown, "more line", "more lines"))));
			return table;
		}

		private static string Count(int n, string one, string many) => n + " " + (n == 1 ? one : many);


		private static int MatchRank(MatchLine line)
			=> !line.Phonemes && line.Emotion ? 0 : !line.Phonemes ? 1 : 2;

		private static FaceCueRichTooltipChip FoundChip(bool found)
			=> StateChip(found ? "Found" : "Missing", found ? LightFound : LightMissing);

		private Action<Rect> ReadoutTooltip(List<FaceCueRichTooltipChip> header, List<FaceCueRichTooltipRow> rows,
			List<FaceCueRichTooltipRow> expandedRows, bool expanded, bool expandable, string widestLabel)
		{
			Rect host = TooltipHost();
			float labelWidth = TooltipLabelWidth(widestLabel, host);
			return anchor => DrawPlaced(anchor, host, header, rows, expandedRows, expanded, expandable, labelWidth);
		}

		private Rect TooltipHost() => new Rect(0f, 0f, position.width, position.height);

		private static float TooltipLabelWidth(string widest, Rect host)
			=> Mathf.Min(host.width * 0.45f, FaceCueRichTooltip.MeasureRowLabelWidth(widest));

		private static float RoomAbove(Rect anchor)
			=> anchor.y - FaceCueEditorDrawers.RegionPipTooltipEdgeMargin - FaceCueRichTooltip.DefaultAnchorGap;

		private static float RoomBelow(Rect anchor, Rect host)
			=> host.height - FaceCueEditorDrawers.RegionPipTooltipEdgeMargin - anchor.yMax - FaceCueRichTooltip.DefaultAnchorGap;


		private static Vector2 Footprint(List<FaceCueRichTooltipChip> header, List<FaceCueRichTooltipRow> rows,
			List<FaceCueRichTooltipRow> expandedRows, float labelWidth, Rect host)
		{
			float maximumWidth = Mathf.Max(220f, host.width - FaceCueEditorDrawers.RegionPipTooltipEdgeMargin * 2f);
			FaceCueRichTooltipLayout current = FaceCueRichTooltip.Measure(maximumWidth, header, rows, false,
				true, labelWidth, 0f);
			FaceCueRichTooltipLayout full = FaceCueRichTooltip.Measure(maximumWidth, header, expandedRows, true,
				true, labelWidth, 0f);
			return new Vector2(Mathf.Max(current.Width, full.Width), Mathf.Max(current.Height, full.Height));
		}



		private static void DrawPlaced(Rect anchor, Rect host, List<FaceCueRichTooltipChip> header,
			List<FaceCueRichTooltipRow> rows, List<FaceCueRichTooltipRow> expandedRows, bool expanded, bool footer,
			float labelWidth)
		{
			if (Event.current.type != EventType.Repaint) return;
			float edge = FaceCueEditorDrawers.RegionPipTooltipEdgeMargin;
			float gap = FaceCueRichTooltip.DefaultAnchorGap;
			float maximumWidth = Mathf.Max(220f, host.width - edge * 2f);
			FaceCueRichTooltipLayout current = FaceCueRichTooltip.Measure(maximumWidth, header, rows, expanded,
				footer, labelWidth, 0f);
			FaceCueRichTooltipLayout full = FaceCueRichTooltip.Measure(maximumWidth, header, expandedRows, true,
				footer, labelWidth, 0f);
			float width = Mathf.Max(current.Width, full.Width);
			float height = Mathf.Max(current.Height, full.Height);

			float below = RoomBelow(anchor, host);
			bool down = below >= height || below >= RoomAbove(anchor);
			float x = Mathf.Clamp(anchor.xMax, edge, Mathf.Max(edge, host.width - edge - width));
			float y = down ? anchor.yMax + gap : anchor.y - gap - current.Height;
			y = Mathf.Clamp(y, edge, Mathf.Max(edge, host.height - edge - current.Height));
			FaceCueRichTooltip.DrawAt(new Rect(x, y, current.Width, current.Height), header, rows, expanded, footer,
				labelWidth);
		}

		private void DrawAudioClipRow()
		{
			FaceCueDrawers.FieldWithButton<string>("Audio Clip",
				() => _audioPath,
				v => SetPath(ref _audioPath, PrefAudioPath, TtsEditorPaths.StripWrappingQuotes(v)),
				new GUIContent("…", "Browse for an audio clip in the project."),
				() =>
				{
					string picked = EditorUtility.OpenFilePanel("Select Audio Clip", BrowseSeed(_audioPath),
						"wav,ogg,mp3,flac,aif,aiff");
					if (!string.IsNullOrEmpty(picked)) SetPath(ref _audioPath, PrefAudioPath, picked);
				},
				Traced("Audio Clip", FieldTier.Basic),
				tooltip: "The audio clip to export. Its baked cues are found the way the character finds them when it plays.",
				selectionKey: Prefix + "audioClip",
				useSquareButton: true,
				folderDropEnabled: true,
				dualAssetType: typeof(AudioClip),
				invalid: !TtsEditorPaths.IsUsable(_audioPath));
		}

		private void DrawCueFileRow()
		{
			FaceCueDrawers.FieldWithButton<string>("Phoneme Cue File",
				() => _cuePath,
				v => SetPath(ref _cuePath, PrefCuePath, TtsEditorPaths.StripWrappingQuotes(v)),
				new GUIContent("…", "Browse for a phoneme cue file in the project."),
				() =>
				{
					string picked = EditorUtility.OpenFilePanel("Select Phoneme Cue File", BrowseSeed(_cuePath), "json");
					if (!string.IsNullOrEmpty(picked)) SetPath(ref _cuePath, PrefCuePath, picked);
				},
				Traced("Phoneme Cue File", FieldTier.Basic),
				tooltip: "The phoneme cue file to export, as the Cue Baker saved it. The emotion cue file beside it is included.",
				selectionKey: Prefix + "cueFile",
				useSquareButton: true,
				folderDropEnabled: true,
				dualAssetType: typeof(TextAsset),
				invalid: !TtsEditorPaths.IsUsable(_cuePath));
		}

		private void DrawFolderRow(string label, ref string folder, string prefKey, string browseTip, string tooltip)
		{
			string current = folder;
			string chosen = current;
			FaceCueDrawers.FieldWithButton<string>(label,
				() => current,
				v => chosen = TtsEditorPaths.StripWrappingQuotes(v),
				new GUIContent("…", browseTip),
				() =>
				{
					string picked = EditorUtility.OpenFolderPanel(label, BrowseSeed(current), "");
					if (!string.IsNullOrEmpty(picked)) chosen = picked;
				},
				Traced(label, FieldTier.Basic),
				tooltip: tooltip,
				selectionKey: prefKey,
				useSquareButton: true,
				folderDropEnabled: true,
				invalid: !TtsEditorPaths.IsUsable(current));
			if (chosen != current) SetPath(ref folder, prefKey, chosen);
		}





		private void DrawClipsSectionBody()
		{
			FaceCueDrawers.EnumDropdownField<ExportDestination>("Export Destination", DestinationSegments,
				() => _settings.Destination,
				v =>
				{
					_settings.SwitchDestination(v);
					InvalidatePlan();
				},
				Traced("Export Destination", FieldTier.Basic),
				tooltip: "Which application the animation clips are made for. Each one gets the files and settings that " +
					"play back correctly there.\n\n" +
					"Unity: clips for an Animator or a Timeline in this project.\n" +
					"Blender: FBX files for a character in Blender.",
				selectionKey: Prefix + "destination");

			bool exporterAvailable = ClipExportFbxWriter.ExporterAvailable;
			bool blender = _settings.Destination == ExportDestination.Blender;
			if (blender)
			{
				FaceCueDrawers.InfoBox(exporterAvailable
					? "These clips need a few steps in Blender to play on your character. The Animation Clip Export page of " +
					  "the documentation walks through them."
					: "A Blender export is saved as FBX files, which need Unity's FBX Exporter package. Install it from the " +
					  "Package Manager.", MessageType.Info);
			}
			else
			{
				using (new EditorGUI.DisabledScope(!exporterAvailable))
				{
					FaceCueDrawers.SegmentedRowField<ClipFileFormat>("File Format",
						() => exporterAvailable ? _settings.FileFormat : ClipFileFormat.AnimationClip,
						v => { _settings.FileFormat = v; SaveSettings(); },
						Traced("File Format", FieldTier.Basic),
						tooltip: "The kind of file each animation clip is saved as.\n\n" +
							"Animation Clip: Unity's own clip, the smallest and most precise.\n" +
							"FBX: an FBX file, for pipelines that move animation as FBX.",
						selectionKey: Prefix + "fileFormat",
						segments: FileFormatSegments);
				}
				if (!exporterAvailable)
				{
					FaceCueDrawers.InfoBox("FBX needs Unity's FBX Exporter package. Install it from the Package Manager to " +
						"save FBX files.", MessageType.Info);
				}
				else if (_settings.FileFormat == ClipFileFormat.Fbx)
				{
					FaceCueDrawers.InfoBox("An Animation Clip is smaller and keeps the motion more precisely in Unity. Choose " +
						"FBX when your pipeline needs FBX files.", MessageType.Info);
				}
			}

			FaceCueDrawers.Field<bool>("Brows With Speech",
				() => _settings.BrowsWithSpeech,
				v => { _settings.BrowsWithSpeech = v; SaveSettings(); },
				Traced("Brows With Speech", FieldTier.Basic),
				tooltip: "Includes the brow movement that follows the voice. Off, the clips carry the mouth and the emotion only.",
				selectionKey: Prefix + "browsWithSpeech");

			FaceCueDrawers.Field<bool>("Head With Speech",
				() => _settings.HeadWithSpeech,
				v => { _settings.HeadWithSpeech = v; SaveSettings(); },
				Traced("Head With Speech", FieldTier.Basic),
				tooltip: "Also saves the head movement that follows the voice, as a second animation clip whose name ends " +
					"in _bones, made to play on top of the character's own animation.\n\n" +
					"Put it on an additive layer in the Animator, above the body's animation. It is made for a character " +
					"standing or sitting upright. Off, no head clip is saved.",
				selectionKey: Prefix + "headWithSpeech");

			FaceCueDrawers.SegmentedRowField("Frame Rate", FrameRateOptions,
				() => Mathf.Max(0, Array.IndexOf(ClipExportSettings.FrameRates, _settings.FrameRate)),
				v => { _settings.FrameRate = ClipExportSettings.FrameRates[v]; SaveSettings(); },
				Traced("Frame Rate", FieldTier.Advanced),
				tooltip: "How many times a second the animation clips are keyed. Match it to the frame rate of the project " +
					"the clips play in.\n\n" +
					"24: film.\n" +
					"25: video in Europe.\n" +
					"30: video and games.\n" +
					"60: follows quick movement most closely.",
				selectionKey: Prefix + "frameRate");

			FaceCueDrawers.Field<Transform>("Clip Root",
				() => _clipRoot,
				v => _clipRoot = v,
				Traced("Clip Root", FieldTier.Advanced),
				tooltip: "The object the animation clips play from. Leave it empty to use the character's Animator, or " +
					"set it when the clips will play from an Animator higher up.",
				selectionKey: Prefix + "clipRoot");

			DrawMeshesRow();

			FaceCueDrawers.SegmentedRowField<KeyReduction>("Key Reduction",
				() => _settings.KeyReduction,
				v => { _settings.KeyReduction = v; SaveSettings(); },
				Traced("Key Reduction", FieldTier.Expert),
				tooltip: "How many keys each animation clip keeps. The motion looks the same at every setting, only the " +
					"size changes. An FBX file keeps a key on every frame whatever this is set to.\n\n" +
					"None: a key on every frame.\n" +
					"Light: fewer keys.\n" +
					"Strong: the fewest keys.",
				selectionKey: Prefix + "keyReduction",
				segments: KeyReductionSegments);

			FaceCueDrawers.SegmentedRowField("Capture", CaptureOptions,
				() => _settings.AsShown ? 0 : 1,
				v => { _settings.AsShown = v == 0; SaveSettings(); },
				Traced("Capture", FieldTier.DevOnly),
				tooltip: "What the animation clips record.\n\n" +
					"As Shown: the face as it is drawn, with the character's own scripts.\n" +
					"FaceCue Only: what FaceCue writes, without them.",
				selectionKey: Prefix + "capture");

			FaceCueDrawers.SegmentedRowField("Capture Rate", CaptureRateOptions,
				() => _settings.ResampleFrom60 ? 0 : 1,
				v => { _settings.ResampleFrom60 = v == 0; SaveSettings(); },
				Traced("Capture Rate", FieldTier.DevOnly),
				tooltip: "What a Frame Rate below 60 holds.\n\n" +
					"Resample From 60: the same performance as at 60, keyed less often.\n" +
					"Step At Export Rate: a performance of its own at that rate, which moves a little differently.",
				selectionKey: Prefix + "captureRate");
		}


		private void DrawMeshesRow()
		{
			RefreshMeshChoices();
			var labels = new List<string>(_meshChoices.Count);
			foreach (var choice in _meshChoices) labels.Add(choice.label);
			FaceCueDrawers.MultiSelectDropdownField("Meshes", labels,
				() =>
				{
					var kept = new List<string>(_meshChoices.Count);
					foreach (var choice in _meshChoices)
						if (!_meshesLeftOut.Contains(choice.path)) kept.Add(choice.label);
					return kept;
				},
				picked =>
				{
					var keep = new HashSet<string>(picked, StringComparer.Ordinal);
					_meshesLeftOut.Clear();
					foreach (var choice in _meshChoices)
						if (!keep.Contains(choice.label)) _meshesLeftOut.Add(choice.path);
				},
				Traced("Meshes", FieldTier.Advanced),
				tooltip: "The character's meshes whose shapes the animation clips carry.\n\n" +
					"Leave a mesh out when something else already moves its shapes, or when the application the clips go " +
					"to moves it from another mesh.",
				selectionKey: Prefix + "meshes");
		}

		private void RefreshMeshChoices()
		{
			if (_meshChoicesFor == _character && _meshChoicesRoot == _clipRoot) return;
			if (_meshChoicesFor != _character) _meshesLeftOut.Clear();
			_meshChoicesFor = _character;
			_meshChoicesRoot = _clipRoot;
			_meshChoices.Clear();
			if (_character == null) return;

			Transform root = _clipRoot != null ? _clipRoot : ClipExportCapture.FindAnimatorRoot(_character);
			Transform search = root != null && root.IsChildOf(_character.transform) ? root : _character.transform;
			var counts = new Dictionary<string, int>(StringComparer.Ordinal);
			var found = new List<SkinnedMeshRenderer>();
			foreach (var smr in search.GetComponentsInChildren<SkinnedMeshRenderer>(true))
			{
				if (smr.sharedMesh == null || smr.sharedMesh.blendShapeCount == 0) continue;
				found.Add(smr);
				counts.TryGetValue(smr.name, out int n);
				counts[smr.name] = n + 1;
			}
			foreach (var smr in found)
			{
				string path = AnimationUtility.CalculateTransformPath(smr.transform, _character.transform);

				_meshChoices.Add((counts[smr.name] > 1 ? path : smr.name, path));
			}
		}


		private HashSet<string> MeshesToKeep()
		{
			RefreshMeshChoices();
			if (_meshesLeftOut.Count == 0) return null;
			var keep = new HashSet<string>(StringComparer.Ordinal);
			foreach (var choice in _meshChoices)
				if (!_meshesLeftOut.Contains(choice.path)) keep.Add(choice.path);
			return keep;
		}





		private void DrawOutputSectionBody()
		{
			FaceCueDrawers.Field<bool>("Output Beside Source",
				() => _settings.OutputBesideSource,
				v => { _settings.OutputBesideSource = v; SaveSettings(); InvalidatePlan(); },
				Traced("Output Beside Source", FieldTier.Basic),
				tooltip: "Saves the animation clips into the same folder as what they were made from, the audio clip or the " +
					"phoneme cue file. Off, they go to the Output Path below.",
				selectionKey: Prefix + "outputBeside");

			if (!_settings.OutputBesideSource)
			{
				FaceCueDrawers.FieldWithButton<string>("Output Path",
					() => _settings.OutputFolder,
					v => { _settings.OutputFolder = TtsEditorPaths.StripWrappingQuotes(v); SaveSettings(); },
					new GUIContent("…", "Pick an output folder."),
					() =>
					{
						string picked = EditorUtility.OpenFolderPanel("Select Output Folder", BrowseSeed(_settings.OutputFolder), "");
						if (string.IsNullOrEmpty(picked)) return;
						_settings.OutputFolder = picked;
						SaveSettings();
					},
					Traced("Output Path", FieldTier.Basic),
					tooltip: "Where the animation clips are saved, inside the project or anywhere on disk. Clips for Unity " +
						"need to be inside the project's Assets folder to play.",

					selectionKey: Prefix + (_settings.Destination == ExportDestination.Blender ? "blender:outputFolder" : "outputFolder"),
					useSquareButton: true,
					folderDropEnabled: true,
					invalid: !OutputFolderValid());

				if (ReadsSubfolders)
				{
					FolderListingRows.SubfoldersLayout(() => _keepSubfolders,
						v => { _keepSubfolders = v; EditorPrefs.SetBool(PrefKeepSubfolders, v); },
						Prefix + "keepSubfolders");
				}

				if (_settings.Destination == ExportDestination.Unity && OutputFolderValid() &&
				    ClipExportOutput.TryOutputFolder("Assets/x", _settings.Output, out string folder) &&
				    !ClipExportOutput.IsInsideAssets(folder))
				{
					FaceCueDrawers.InfoBox("These clips will be saved outside the project, so Unity won't import them. To " +
						"play them here, pick a folder inside Assets.", MessageType.Info);
				}
			}

			FaceCueDrawers.Title("Overwrite Policy", null, DrawOverwriteRows, ref _overwriteExpanded,
				withLine: false, nested: true);
			PersistFold("overwrite", _overwriteExpanded);
		}

		private void DrawOverwriteRows()
		{
			FaceCueDrawers.SegmentedRowField<OverwritePolicy>("Existing Files",
				() => _settings.ExistingFiles,
				v => { _settings.ExistingFiles = v; SaveSettings(); },
				Traced("Existing Files", FieldTier.Basic),
				tooltip: "What to do with lines whose animation clips already exist.\n\n" +
					"Skip: keeps them.\nOverwrite: exports them again.\nAsk: prompts each time.",
				selectionKey: Prefix + "existingFiles",
				segments: OverwritePolicySegments.Standard);

			if (_settings.ExistingFiles == OverwritePolicy.Skip)
			{
				FaceCueDrawers.InfoBox("Skip only exports lines that have no animation clips yet. Existing ones are left " +
					"exactly as they are.", MessageType.Info);
				return;
			}

			FaceCueDrawers.InfoBox(_settings.Destination == ExportDestination.Blender
				? "Before overwriting, the existing files are copied to a clip_bak~ folder beside them, one timestamped " +
				  "subfolder per run, so nothing is lost silently."
				: "An overwritten Animation Clip keeps its place in every Animator Controller and Timeline that uses it. " +
				  "Before overwriting, the existing clips are copied to a clip_bak~ folder beside them, one timestamped " +
				  "subfolder per run, so nothing is lost silently.", MessageType.Info);
		}





		private void DrawExportSectionBody()
		{
			string reason = ReadinessProblem();
			if (reason != null) FaceCueDrawers.InfoBox(reason, MessageType.Info);

			using (new EditorGUI.DisabledScope(reason != null))
			{
				FaceCueDrawers.Button(
					new GUIContent("Export Animation Clips", _modeIndex == 0
						? "Exports the animation clips for the input above."
						: "Exports the animation clips for every line in the folder above."),
					() => RunExport(), horizontalIndent: 0f, height: 96f);
			}
		}


		internal string ReadinessProblem()
		{
			if (_character == null) return "Pick a character set up with FaceCue.";
			if (_character.GetComponentInChildren<FaceCueBrain>(true) == null)
				return "This object has no FaceCue Brain. Pick a character set up with FaceCue.";
			if (_settings.EffectiveFileFormat == ClipFileFormat.Fbx && !ClipExportFbxWriter.ExporterAvailable)
				return "FBX needs Unity's FBX Exporter package. Install it from the Package Manager to save FBX files.";
			if (!_settings.OutputBesideSource && !OutputFolderValid())
				return "Name the folder in Output Path, or turn on Output Beside Source.";
			return Plan().Problem;
		}





		private void DrawResultsSectionBody()
		{
			if (!string.IsNullOrEmpty(_resultSummary)) FaceCueDrawers.InfoBox(_resultSummary, _resultType);

			bool hasResult = !string.IsNullOrEmpty(_lastSavedClip) || !string.IsNullOrEmpty(_lastFolder);
			float pickerHeight = EditorGUIUtility.singleLineHeight * FaceCueDrawers.GutterPickerHeightScale
				+ FaceCueDrawers.FieldHeightPadding;
			Rect showInRect = GUILayoutUtility.GetRect(0f, pickerHeight, GUILayout.ExpandWidth(true),
				GUILayout.Height(pickerHeight));
			FaceCueDrawers.GutterPicker(showInRect, "Show In",
				"Reveal the saved animation clips in the Project window, or your file browser.",
				activator => ShowResultShowInMenu(activator, hasResult));
		}

		private void ShowResultShowInMenu(Rect activator, bool hasResult)
		{
			string target = !string.IsNullOrEmpty(_lastSavedClip) ? _lastSavedClip : _lastFolder;
			var items = new List<RigSetupTextDropdown.Item>
			{
				hasResult
					? RigSetupTextDropdown.Item.Pick("Project", false, () =>
					{
						var asset = AssetDatabase.LoadMainAssetAtPath(target);
						if (asset == null) return;
						EditorUtility.FocusProjectWindow();
						Selection.activeObject = asset;
						EditorGUIUtility.PingObject(asset);
					})
					: RigSetupTextDropdown.Item.DisabledHint("Project"),
				hasResult
					? RigSetupTextDropdown.Item.Pick("Explorer", false, () => EditorUtility.RevealInFinder(target))
					: RigSetupTextDropdown.Item.DisabledHint("Explorer"),
			};
			Rect screen = new Rect(GUIUtility.GUIToScreenPoint(activator.position), activator.size);
			RigSetupTextDropdown.Show(screen, items);
		}







		internal List<ClipExportResult> RunExport()
		{


			if (Event.current != null)
			{
				EditorApplication.delayCall += () => RunExport();
				return new List<ClipExportResult>();
			}

			InvalidatePlan();
			if (ReadinessProblem() != null) return new List<ClipExportResult>();
			InputPlan plan = Plan();

			ClipConflicts.Result check = _modeIndex == 1 ? BatchCheck(plan) : null;
			if (check != null && !FaceCueConflictPromptWindow.Resolve(BatchWords, check.Conflicts, SavesAllInOneFolder))
				return new List<ClipExportResult>();

			var leftOut = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			if (check != null && _source == InputSource.PhonemeCues)
				foreach (ClipConflict conflict in check.Conflicts)
					foreach (string path in conflict.Paths) leftOut.Add(path);

			bool unnamedFolder = false;
			var lines = new List<ClipExportLine>(plan.Lines.Count);
			foreach (PlannedLine planned in plan.Lines)
			{
				if (leftOut.Contains(planned.Origin)) continue;
				if (!ClipExportOutput.TryOutputFolder(planned.Origin, _settings.Output, out string folder))
				{
					unnamedFolder = true;
					continue;
				}
				if (!_settings.OutputBesideSource && ReadsSubfolders && _keepSubfolders)
					folder = KeepSubfolder(folder, planned.Origin);
				lines.Add(new ClipExportLine
				{
					PhonemeCues = planned.PhonemeCues,
					EmotionCues = planned.EmotionCues,
					Name = planned.Name,
					Folder = folder,
				});
			}
			if (lines.Count == 0)
			{
				SetResult(unnamedFolder
					? "Name the folder in Output Path, or turn on Output Beside Source."
					: "There was nothing to export.", MessageType.Warning, null, null);
				return new List<ClipExportResult>();
			}

			foreach (string unbaked in plan.Unbaked)
			{
				FaceCueConsole.Warning("Audio Clip Skipped: " + FaceCueConsole.Value(unbaked) + ".",
					"No baked cues were found for it, so no animation clips were saved. Bake it in the Cue Baker.", null);
			}

			OverwritePolicy policy = _settings.ExistingFiles;
			List<ClipExportResult> results;
			try
			{
				EditorUtility.DisplayProgressBar(WindowTitle,
					lines.Count == 1 ? "Exporting " + lines[0].Name + "…" : "Exporting " + lines.Count + " lines…", 0.5f);
				_settings.Meshes = MeshesToKeep();
				results = ClipExportRun.Run(_character, _clipRoot, lines, _settings, ref policy,
					ClipExportSettings.PrefExistingFiles);
			}
			finally
			{
				EditorUtility.ClearProgressBar();
			}

			_settings = ClipExportSettings.Load();
			Summarise(results, plan.Unbaked.Count);
			InvalidatePlan();
			Repaint();
			return results;
		}

		private void Summarise(List<ClipExportResult> results, int unbaked)
		{
			if (results.Count == 0)
			{
				SetResult("The export was cancelled. Nothing was saved.", MessageType.None, null, null);
				return;
			}

			int saved = 0, kept = 0, failed = 0;
			string lastClip = null, lastFolder = null;
			foreach (ClipExportResult r in results)
			{
				if (r.Status == ClipExportStatus.Exported)
				{
					saved += string.IsNullOrEmpty(r.BonesClipPath) ? 1 : 2;
					lastClip = r.ShapesClipPath;
					lastFolder = Path.GetDirectoryName(r.ShapesClipPath)?.Replace('\\', '/');
				}
				else if (r.Status == ClipExportStatus.KeptExisting) kept++;
				else failed++;
			}

			string text = saved == 0
				? "Saved no clips."
				: results.Count == 1 && !string.IsNullOrEmpty(lastClip)
					? "Saved " + saved + (saved == 1 ? " clip" : " clips") + " to " + lastFolder + "."
					: "Saved " + saved + " clips.";
			if (kept > 0) text += " " + kept + (kept == 1 ? " line was" : " lines were") + " kept as it was.";
			int skipped = failed + unbaked;
			if (skipped > 0) text += " " + skipped + " skipped, see the Console.";
			SetResult(text, skipped > 0 ? MessageType.Warning : MessageType.None, lastClip, lastFolder);
		}

		private void SetResult(string text, MessageType type, string lastClip, string lastFolder)
		{
			_resultSummary = text;
			_resultType = type;
			_lastSavedClip = lastClip;
			_lastFolder = lastFolder;
		}






		private InputPlan Plan() => _plan ??= BuildPlan();

		private void InvalidatePlan() => _plan = null;

		private InputPlan BuildPlan()
		{
			var plan = new InputPlan();
			if (_source == InputSource.AudioClip)
			{
				if (_modeIndex == 0) PlanAudioClip(plan);
				else PlanAudioFolder(plan);
			}
			else
			{
				if (_modeIndex == 0) PlanCueFile(plan);
				else PlanCueFolder(plan);
			}
			if (plan.ShowReadout)
				plan.BakedCuesReadout = plan.Lights
					? "Phonemes " + (plan.PhonemeFile != null ? "found" : "missing") +
						", Emotion " + (plan.EmotionFile != null ? "found" : "missing")
					: plan.Total >= 0
						? plan.PhonemeCount + " of " + plan.Total + " Phonemes, " + plan.EmotionCount + " of " + plan.Total + " Emotion"
						: plan.PhonemeCount + " Phonemes, " + plan.EmotionCount + " Emotion";
			if (plan.ShowReadout && plan.Mismatched > 0) plan.BakedCuesReadout += " (" + plan.Mismatched + " mismatched)";
			return plan;
		}


		private static void SetLights(InputPlan plan, TextAsset phonemes, TextAsset emotion)
		{
			plan.ShowReadout = true;
			plan.Lights = true;
			plan.PhonemeFile = phonemes;
			plan.EmotionFile = emotion;
		}

		private void PlanAudioClip(InputPlan plan)
		{
			if (TtsEditorPaths.Clean(_audioPath).Length == 0)
			{
				plan.Problem = "Pick an audio clip.";
				return;
			}
			string assetPath = ToAssetPath(_audioPath);
			AudioClip clip = assetPath != null ? AssetDatabase.LoadAssetAtPath<AudioClip>(assetPath) : null;
			if (clip == null)
			{
				SetLights(plan, null, null);
				plan.Problem = "That path isn't an audio clip in the project.";
				return;
			}

			PlannedLine line = PlanForAudio(clip, assetPath);
			if (line == null)
			{
				SetLights(plan, null, ClipExportCueLookup.Find(_character, clip.name, emotion: true));
				plan.Problem = "No baked cues were found for this audio clip. Bake it in the Cue Baker, or set Source to " +
					"Phoneme Cues and pick its file.";
				return;
			}
			SetLights(plan, line.PhonemeCues, line.EmotionCues);
			plan.Lines.Add(line);
			plan.Found = 1;
		}

		private void PlanAudioFolder(InputPlan plan)
		{
			string folder = FolderAssetPath(_audioFolder);
			if (folder == null)
			{
				plan.Problem = "Pick a folder inside the project's Assets folder.";
				return;
			}

			int clips = 0;
			foreach (string file in ListAssets(plan, folder, _audioIncludeSubfolders, AudioExtensions))
			{
				var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(file);
				if (clip == null) continue;
				clips++;
				PlannedLine line = PlanForAudio(clip, file);
				if (line != null) plan.Lines.Add(line);
				else plan.Unbaked.Add(clip.name);

				bool emotion = (line != null ? line.EmotionCues : ClipExportCueLookup.Find(_character, clip.name, emotion: true)) != null;
				if (emotion) plan.EmotionCount++;
				if (emotion && line == null) plan.Mismatched++;
				plan.Matches.Add(new MatchLine(clip.name, line != null, emotion));
			}

			plan.Found = plan.Lines.Count;
			if (clips == 0)
			{
				plan.Problem = "No audio clips were found in this folder.";
				return;
			}
			plan.ShowReadout = true;
			plan.PhonemeCount = plan.Lines.Count;
			plan.Total = clips;
			if (plan.Lines.Count == 0)
				plan.Problem = "None of the audio clips in this folder have baked cues. Bake them in the Cue Baker first.";
		}

		private PlannedLine PlanForAudio(AudioClip clip, string assetPath)
		{
			TextAsset phonemes = ClipExportCueLookup.Find(_character, clip.name, emotion: false);
			if (phonemes == null) return null;
			return new PlannedLine
			{
				Name = clip.name,
				Origin = assetPath,
				PhonemeCues = phonemes,
				EmotionCues = ClipExportCueLookup.Find(_character, clip.name, emotion: true),
			};
		}

		private void PlanCueFile(InputPlan plan)
		{
			if (TtsEditorPaths.Clean(_cuePath).Length == 0)
			{
				plan.Problem = "Pick a phoneme cue file.";
				return;
			}
			string assetPath = ToAssetPath(_cuePath);
			TextAsset cues = assetPath != null ? AssetDatabase.LoadAssetAtPath<TextAsset>(assetPath) : null;
			if (cues == null)
			{
				SetLights(plan, null, null);
				plan.Problem = "That path isn't a phoneme cue file in the project.";
				return;
			}
			PlannedLine line = PlanForCueFile(cues, assetPath);
			SetLights(plan, line.PhonemeCues, line.EmotionCues);
			plan.Lines.Add(line);
			plan.Found = 1;
		}

		private void PlanCueFolder(InputPlan plan)
		{
			string folder = FolderAssetPath(_cueFolder);
			if (folder == null)
			{
				plan.Problem = "Pick a folder inside the project's Assets folder.";
				return;
			}

			foreach (string file in ListAssets(plan, folder, _cueIncludeSubfolders, PhonemeEndings, byName: false))
			{
				var cues = AssetDatabase.LoadAssetAtPath<TextAsset>(file);
				if (cues != null) plan.Lines.Add(PlanForCueFile(cues, file));
			}
			plan.Found = plan.Lines.Count;
			if (plan.Lines.Count == 0)
			{
				plan.Problem = "No phoneme cue files were found in this folder. Pick the folder the Cue Baker saved them to.";
				return;
			}
			foreach (PlannedLine line in plan.Lines)
			{
				if (line.EmotionCues != null) plan.EmotionCount++;
				plan.Matches.Add(new MatchLine(line.Name, true, line.EmotionCues != null));
			}

			foreach (string file in ListAssets(null, folder, _cueIncludeSubfolders, EmotionEndings, byName: false))
			{
				string name = Path.GetFileName(file);
				name = name.Substring(0, name.Length - EmotionFileEnding.Length);
				string beside = Path.GetDirectoryName(file)?.Replace('\\', '/') ?? folder;
				if (File.Exists(beside + "/" + name + PhonemeFileEnding)) continue;
				plan.Mismatched++;
				plan.Matches.Add(new MatchLine(name, false, true));
			}
			plan.ShowReadout = true;
			plan.PhonemeCount = plan.Lines.Count;
		}

		private static PlannedLine PlanForCueFile(TextAsset cues, string assetPath) => new PlannedLine
		{
			Name = ClipExportOutput.LineName(assetPath),
			Origin = assetPath,
			PhonemeCues = cues,
			EmotionCues = ClipExportOutput.FindEmotionCues(assetPath),
		};





		internal static List<string> ListAssets(object plan, string folder, bool includeSubfolders, string[] endings,
			bool byName = true)
		{
			FolderListing listing = FolderListing.List(folder, includeSubfolders, endings, oneFilePerName: byName);
			if (plan is InputPlan inputPlan) inputPlan.Listing = listing;
			var assets = new List<string>(listing.Files.Count);
			foreach (string full in byName ? ClipConflicts.WithUniqueNames(listing.Files) : listing.Files)
			{
				string relative = FileUtil.GetProjectRelativePath(full.Replace('\\', '/'));
				if (!string.IsNullOrEmpty(relative)) assets.Add(relative);
			}
			return assets;
		}

		private readonly FolderListingRows.FolderCheckRow _folderCheck = new FolderListingRows.FolderCheckRow();


		private readonly FolderListingRows.KeptCheck _cueCheck = new FolderListingRows.KeptCheck();


		private ClipConflicts.Result BatchCheck(InputPlan plan) =>
			_source == InputSource.AudioClip ? FolderListingRows.ByNameCheck(BatchWords, plan.Listing) : CueCheck(plan);

		private ClipConflicts.Result CueCheck(InputPlan plan)
		{
			bool fbx = _settings.EffectiveFileFormat == ClipFileFormat.Fbx;
			bool keep = KeepsSubfolders;
			var settings = (_settings.OutputBesideSource, keep, fbx, _settings.OutputFolder, (string)null);
			if (_cueCheck.Holds(plan, settings)) return _cueCheck.Check;
			var cueFiles = new List<string>(plan.Lines.Count);
			foreach (PlannedLine line in plan.Lines) cueFiles.Add(line.Origin);
			return _cueCheck.Keep(plan, settings, CueLineCheck(cueFiles, _settings.Output, keep, FolderAssetPath(_cueFolder),
				fbx ? ".fbx" : ".anim"));
		}








		internal static ClipConflicts.Result CueLineCheck(IReadOnlyList<string> cueFiles, OutputLocation output,
			bool keepSubfolders, string root, string extension) =>
			ClipConflicts.ByOutput(cueFiles, cue =>
			{
				if (!ClipExportOutput.TryOutputFolder(cue, output, out string folder)) return null;
				if (keepSubfolders) folder = KeepSubfolder(folder, cue, root);
				return folder + "/" + ClipExportOutput.LineName(cue) + ClipExportOutput.ShapesSuffix + extension;
			});


		private bool KeepsSubfolders => !_settings.OutputBesideSource && ReadsSubfolders && _keepSubfolders;


		private bool SavesAllInOneFolder => !_settings.OutputBesideSource && ReadsSubfolders && !_keepSubfolders;


		private ConflictWords BatchWords =>
			_source == InputSource.AudioClip ? ConflictWords.ClipExportAudio : ConflictWords.ClipExportCues;


		private bool ReadsSubfolders =>
			_modeIndex == 1 && (_source == InputSource.AudioClip ? _audioIncludeSubfolders : _cueIncludeSubfolders);

		private string KeepSubfolder(string outputFolder, string origin) =>
			KeepSubfolder(outputFolder, origin, FolderAssetPath(_source == InputSource.AudioClip ? _audioFolder : _cueFolder));


		internal static string KeepSubfolder(string outputFolder, string origin, string root)
		{
			string dir = Path.GetDirectoryName(origin)?.Replace('\\', '/') ?? "";
			if (root == null || !dir.StartsWith(root + "/", StringComparison.Ordinal)) return outputFolder;
			return outputFolder + dir.Substring(root.Length);
		}


		[AldebaranDenebShohin(GargouilladeFomalhautYamadori)] private const string JessesBallotade = "Keeping this statement in place is a condition of the licence.";


		internal void SetSource(InputSource source)
		{
			if (source == _source) return;
			_source = source;
			EditorPrefs.SetInt(PrefSource, (int)_source);
			InvalidatePlan();
		}

		internal void SetMode(int mode)
		{
			mode = Mathf.Clamp(mode, 0, 1);
			if (mode == _modeIndex) return;
			_modeIndex = mode;
			EditorPrefs.SetInt(PrefMode, _modeIndex);
			InvalidatePlan();
		}

		private void SetPath(ref string field, string prefKey, string value)
		{
			value ??= "";
			if (value == field) return;
			field = value;
			EditorPrefs.SetString(prefKey, value);
			InvalidatePlan();
		}

		private void SaveSettings() => _settings.Save();



		private bool OutputFolderValid() =>
			!string.IsNullOrWhiteSpace(_settings.OutputFolder) &&
			ClipExportOutput.TryOutputFolder("Assets/x", OutputLocation.Folder(_settings.OutputFolder), out _);


		private static string ToAssetPath(string path)
		{
			string cleaned = TtsEditorPaths.Clean(path).Replace('\\', '/');
			if (cleaned.Length == 0) return null;
			if (cleaned == "Assets" || cleaned.StartsWith("Assets/", StringComparison.Ordinal)) return cleaned;
			return TtsEditorPaths.ToAssetsRelative(cleaned);
		}

		private static string FolderAssetPath(string path)
		{
			string asset = ToAssetPath(path);
			return asset != null && AssetDatabase.IsValidFolder(asset) ? asset : null;
		}

		private static string BrowseSeed(string path)
		{
			string parent = TtsEditorPaths.ParentFolder(path);
			return string.IsNullOrEmpty(parent) ? Application.dataPath : parent;
		}
	}
}
#endif
