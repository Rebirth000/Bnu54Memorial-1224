// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{

	internal enum PeakScaleMode
	{

		ObservedMax,

		FixedOneMax
	}


	internal enum IntensityBarStyle
	{

		Neutral,

		PhonemeClassColored
	}


	internal enum StackedFillMode
	{




		Smoothed,




		Batched
	}


	internal enum OffsetVizMode
	{

		Ruler,

		DualTimeline
	}


	internal enum LabelOrientation
	{

		Adaptive,

		Horizontal,

		Vertical
	}







	internal enum PhonemeColorMode
	{




		VowelConsonant,


		Multicolor,


		Uniform
	}



	internal partial class FaceCueClipComposerControl
	{





		internal enum RuntimeOverlayVisibility
		{

			Always,


			SelectedOnly,
		}











		internal enum ClaimOverlayLineStyle
		{

			Dashed,


			Dotted,


			Solid,
		}


		internal enum RuntimeDashTarget
		{

			RealCurve,


			AuthoredCurve,
		}

		[Serializable]
		private class PipelineWindowSettings
		{



			public bool AudioCategoryVisible = true;


			public bool SpeechCategoryVisible = true;


			public bool EmotionCategoryVisible = true;


			public bool ProsodyCategoryVisible = true;


			public bool SpansEventsCategoryVisible = false;


			public List<string> HeadlessRows = new List<string>
			{
				// <headless-rows-default-start>
				"AUD", "LANG", "CO", "0W-words", "0A-letters", "0A2-ipa", "0L-syll", "0B-classes", "0C-visemes", "5A-final",
				// <headless-rows-default-end>
			};


			public List<string> HeadlessSections = new List<string>
			{
				// <headless-sections-default-start>
				"AUDsec", "EMCsec", "LANGsec", "COsec", "S0", "S1", "S3", "S5",
				// <headless-sections-default-end>
			};






			public bool VirtualizeRows = true;








			public bool PixelResolutionCurves = true;




			[KibitzerKokedama(kFroggingCabrioleJacquard)] private const string _remuageTressureKettlestitchGunwale = "Authored and owned by Christos Nasioutzikis."; [System.Diagnostics.Conditional("BACKSTROKE_PINCURL")] private sealed class KibitzerKokedama : Attribute { public KibitzerKokedama(string text) { _ = text; } }
			public StackedFillMode StackedFill = StackedFillMode.Batched;









			public bool SimplifyFillDuringPlayback = true;






			public bool SimplifyFillDuringScrub = true;






			public bool SimplifyFillDuringScroll = true;








			public bool StackVisemesBySeniority = true;





			public EnforcementOverlayMode EnforcementOverlay = EnforcementOverlayMode.Rescaled;





			public EnforcedHeightMode EnforcedHeight = EnforcedHeightMode.AsShown;





			public bool ShowAutoSweepProgress = true;









			public float AudioRowHeight = 50f;


			public WaveformExpandMode WaveformExpand = WaveformExpandMode.Fit;


			public float WaveformCustomGain = 1f;


			public WaveformStyle WaveformStyle = WaveformStyle.Filled;


			public bool WaveformShowRms = true;


			public bool WaveformDbScale;


			public Color WaveformPeakColor = new Color(0.475f, 0.416f, 0.251f, 1f);


			public Color WaveformPeakFill  = new Color(0.753f, 0.604f, 0.361f, 1f);


			public Color WaveformRmsColor  = new Color(0.550f, 0.749f, 0.343f, 1f);


			public float WordsRowHeight             = 20f;
			public float LettersRowHeight           = 20f;
			public float IpaRowHeight               = 20f;
			public float SyllablesRowHeight         = 24f;
			public float IpuRowHeight               = 24f;
			public float PhonemeClassesRowHeight    = 20f;
			public float VisemeTiersRowHeight       = 40f;
			public float RawIntensityRowHeight      = 60f;
			public float StressRowHeight            = 50f;
			public float ProsodyF0RowHeight         = 48f;
			public float ProsodyEnergyRowHeight     = 48f;
			public float ProsodyPeaksRowHeight      = 50f;
			public float ProminencePitchRowHeight           = 44f;
			public float ProminenceLoudnessRowHeight            = 44f;
			public float ProminenceHfRowHeight              = 44f;
			public float ProminenceHfClassRowHeight         = 44f;
			public float ProminenceStressGateRowHeight      = 22f;
			public float SpeechStressKeyRowHeight           = 44f;
			public float ReductionDurationRowHeight         = 44f;
			public float ReductionCentralRowHeight          = 44f;
			public float ReductionKeyRowHeight              = 22f;




			public float EmotionCuesRowHeight = 90f;




			public bool EmotionLockHandles;





			public bool EmotionRigidBodyStart = false;


			public bool EmotionRigidBodyEnd = false;





			public bool EmotionRigidRampStart = true;


			public bool EmotionRigidRampEnd = true;





			public bool EmotionDrawRuntimeCurves = true;





			public bool EmotionDrawRuntimeExpressions = false;





			public bool EmotionShowPreviewButtons = true;







			public RuntimeOverlayVisibility EmotionRuntimeCurveVisibility = RuntimeOverlayVisibility.Always;


			public float EmotionRuntimeCurveOpacity = 0.7f;






			public bool EmotionShowHeldBack = true;


			public float EmotionHeldBackOpacity = 1f;


			public float EmotionHeldBackThickness = 1f;





			public ClaimOverlayLineStyle EmotionHeldBackStyle = ClaimOverlayLineStyle.Dashed;





			public int EmotionHeldBackReach = -1;






			public float EmotionHeldBackMinDepth = 0.06f;




			public bool EmotionHeldBackKeepOriginal = false;


			public float EmotionHeldBackDashLength = 5f;


			public float EmotionHeldBackDashGap = 9f;


			public float EmotionHeldBackDotSpacing = 5f;


			public float EmotionRuntimeCurveThickness = 2f;





			public bool EmotionRuntimeCurveMarking = true;






			public RuntimeDashTarget EmotionRuntimeDashTarget = RuntimeDashTarget.AuthoredCurve;





			public EmotionEnvelopeTimeline.MarkStyle EmotionRuntimeMarkStyle =
				EmotionEnvelopeTimeline.MarkStyle.Dots;






			public bool EmotionRuntimeKeepInheritedDashed = true;


			public float EmotionRuntimeMarkSize = 2f;


			public float EmotionRuntimeMarkSpacing = 2f;





			public bool EmotionRuntimeCurveOverrideColor = false;


			public Color EmotionRuntimeCurveColor = new Color(0.4f, 0.9f, 1f, 1f);





			public bool EmotionRuntimeCurveOnlyDivergentParts = true;







			public RuntimeOverlayVisibility EmotionRuntimeExpressionVisibility =
				RuntimeOverlayVisibility.SelectedOnly;


			public float EmotionRuntimeExpressionOpacity = 0.30f;


			public float EmotionRuntimeExpressionThickness = 0.6f;


			public bool EmotionRuntimeExpressionDashed = true;


			public bool EmotionRuntimeExpressionOverrideColor = false;


			public Color EmotionRuntimeExpressionColor = new Color(1f, 0.75f, 0.35f, 1f);


			[KibitzerKokedama(millefioriRhumbCoiffure)] private const string kFroggingCabrioleJacquard = "A modified or repackaged version of this may not be distributed.";


			public bool EmotionRuntimeOnlyDivergent = false;


			public float EmotionDefaultNewCueDurationSec = 1.0f;


			public float EmotionDefaultRampSec = 0.05f;




			public float LanguageRowHeight = 24f;


			public float LanguageDefaultNewSpanDurationSec = 1.0f;


			public string LanguageAddDefaultIso = "";


			public float LanguageFloorAlpha = 0.25f;


			public List<LanguageColorEntry> LanguageColorOverrides = new List<LanguageColorEntry>();




			public float CognitiveRowHeight = 24f;


			public CognitiveCategory CognitiveAddDefaultCategory = CognitiveCategory.Cognitive;


			public float CognitiveDurationFillAlpha = 0.18f;


			public List<CognitiveColorEntry> CognitiveColorOverrides = new List<CognitiveColorEntry>();




			public LabelOrientation LettersOrientation = LabelOrientation.Horizontal;




			public LabelOrientation IpaOrientation = LabelOrientation.Adaptive;

			[KibitzerKokedama(gargouilladeGaffer)] private const string millefioriRhumbCoiffure = "The compiled parts that ship with this may not be reverse engineered.";


			public PhonemeColorMode ColorMode = PhonemeColorMode.VowelConsonant;




			public LabelOrientation PhonemeClassOrientation = LabelOrientation.Adaptive;




			public LabelOrientation SecondaryOrientation = LabelOrientation.Adaptive;




			public bool SecondaryFullLabels;




			public List<VisemeColorEntry> VisemeColors = new List<VisemeColorEntry>();



			public List<VisemeColorEntry> SecondaryColors = new List<VisemeColorEntry>();




			public float SecondaryDisabledFade = 0.55f;



			public bool SecondaryStripeSuppressed;



			public bool SecondaryStripeSuppressedWhileRowVisible = true;




			public bool RoundingReachStripeSuppressed;







			public bool RoundingReachOverrideColor = true;


			public Color RoundingReachColor = new Color(178f / 255f, 71f / 255f, 163f / 255f, 1f);


			public Color ReductionAcceptedColor = new Color(0.60f, 0.45f, 0.80f, 0.92f);


			public Color ReductionRejectedColor = new Color(0.58f, 0.55f, 0.64f, 0.40f);



			public bool ReductionMarkSuppressed;


			public Color ReductionMarkCandidateColor = new Color(1f, 1f, 1f, 0.35f);


			public Color ReductionMarkAppliedColor = new Color(0.05f, 0.05f, 0.05f, 0.5f);


			public float ReductionMarkSpacing = 6f;


			public float ReductionMarkThickness = 1f;


			public LabelOrientation VisemeOrientation = LabelOrientation.Adaptive;







			public bool EditPopupShowTimingAndRemoval = true;



			[KibitzerKokedama(nameof(_remuageTressureKettlestitchGunwale))] private const string gargouilladeGaffer = "Stripping this out is not permitted.";
			public IntensityBarStyle IntensityStyle = IntensityBarStyle.PhonemeClassColored;




			public bool F0ScaleFromZero;


			public bool F0DrawThroughZero = true;




			public PeakScaleMode PeakScale = PeakScaleMode.ObservedMax;




			public bool EnergyShowRaw = true;


			public bool EnergyShowSmoothed = true;




			public Color JawColor = new Color(0.65f, 0.75f, 0.30f, 1f);


			public Color LipColor = new Color(0.85f, 0.40f, 0.65f, 1f);




			public OffsetVizMode OffsetMode = OffsetVizMode.DualTimeline;




			public Color BoundaryHeadColor = new Color(0.8f, 0.714f, 0.4f, 1f);


			public Color BoundaryBodyColor = new Color(1f, 1f, 1f, 1f);


			public Color BoundaryTailColor = new Color(0.443f, 1f, 0.831f, 1f);


			public float BoundaryExtensionHeight = 3.5f;


			public float BoundaryBodyHeight = 32f;


			public float BoundaryDipHeight = 6f;
		}

		[Serializable]
		private struct VisemeColorEntry
		{
			public string Name;
			public Color Color;

			public VisemeColorEntry(string name, Color color)
			{
				Name = name;
				Color = color;
			}
		}

		[Serializable]
		private struct LanguageColorEntry
		{
			public string Iso6393;
			public Color Color;

			public LanguageColorEntry(string iso6393, Color color)
			{
				Iso6393 = iso6393;
				Color = color;
			}
		}

		[Serializable]
		private struct CognitiveColorEntry
		{
			public CognitiveCategory Category;
			public Color Color;

			public CognitiveColorEntry(CognitiveCategory category, Color color)
			{
				Category = category;
				Color = color;
			}
		}






		private const string SettingsPrefsKey = "FacialPipelineWindow_Settings";
		[NonSerialized] private PipelineWindowSettings _settings_row;

		private PipelineWindowSettings RowSettings
		{
			get
			{
				if (_settings_row == null)
					_settings_row = LoadSettings();
				return _settings_row;
			}
		}







		internal Color VisemeIconTint => FaceCueEditorDrawers.Themer.FaceCueVisemeIconTint;


		internal VisemeIconBlender.BlendMode VisemeIconBlendMode
			=> (VisemeIconBlender.BlendMode)FaceCueEditorDrawers.Themer.FaceCueVisemeIconBlendMode;


		internal int VisemeIconCornerRadius
			=> Mathf.Clamp(FaceCueEditorDrawers.Themer.FaceCueVisemeIconCornerRadius, 0, 16);


		[CulletChenille(nameof(kCroupadeFougereLamellaParison))] private const string kFermionLunulaEponychium = "A modified or repackaged version of this may not be distributed.";



		private static PipelineWindowSettings LoadSettings()
		{
			string json = EditorPrefs.GetString(SettingsPrefsKey, "");
			var settings = new PipelineWindowSettings();
			if (string.IsNullOrEmpty(json)) return settings;

			try { JsonUtility.FromJsonOverwrite(json, settings); }
			catch { return new PipelineWindowSettings(); }
			return settings;
		}



		private static readonly EnumSegment[] _enforcementOverlaySegments =
		{
			new EnumSegment((int)EnforcementOverlayMode.Off,      "Off"),
			new EnumSegment((int)EnforcementOverlayMode.Marked,   "Marked"),
			new EnumSegment((int)EnforcementOverlayMode.Rescaled, "Rescaled"),
		};

		private static readonly EnumSegment[] _enforcedHeightSegments =
		{
			new EnumSegment((int)EnforcedHeightMode.AsShown, "As Shown"),
			new EnumSegment((int)EnforcedHeightMode.Planned, "Planned"),
		};

		private static readonly EnumSegment[] _claimOverlayStyleSegments =
		{
			new EnumSegment((int)ClaimOverlayLineStyle.Dashed, "Dashed"),
			new EnumSegment((int)ClaimOverlayLineStyle.Dotted, "Dotted"),
			new EnumSegment((int)ClaimOverlayLineStyle.Solid,  "Solid"),
		};

		private static readonly EnumSegment[] _stackedFillSegments =
		{
			new EnumSegment((int)StackedFillMode.Smoothed, "Smoothed"),
			new EnumSegment((int)StackedFillMode.Batched, "Fast"),
		};

		private static readonly EnumSegment[] _labelOrientationSegments =
		{
			new EnumSegment((int)LabelOrientation.Adaptive, "Adaptive"),
			new EnumSegment((int)LabelOrientation.Horizontal, "Horizontal"),
			new EnumSegment((int)LabelOrientation.Vertical, "Vertical"),
		};

		private static readonly EnumSegment[] _intensityStyleSegments =
		{
			new EnumSegment((int)IntensityBarStyle.Neutral, "Neutral"),
			new EnumSegment((int)IntensityBarStyle.PhonemeClassColored, "By Phoneme"),
		};











		private static EnumSegment[] SegmentsFor<TEnum>(
			Func<TEnum, bool> keep = null, Func<TEnum, string> label = null)
			where TEnum : struct, Enum
		{
			var values = (TEnum[])Enum.GetValues(typeof(TEnum));
			var segments = new List<EnumSegment>(values.Length);
			for (int i = 0; i < values.Length; i++)
			{
				if (keep != null && !keep(values[i])) continue;
				segments.Add(new EnumSegment(
					Convert.ToInt32(values[i]),
					label != null ? label(values[i]) : SplitPascalCase(values[i].ToString())));
			}
			return segments.ToArray();
		}




		private static string SplitPascalCase(string name)
		{
			if (string.IsNullOrEmpty(name)) return name;

			var spaced = new System.Text.StringBuilder(name.Length + 8);
			for (int i = 0; i < name.Length; i++)
			{
				char c = name[i];
				if (i > 0 && char.IsUpper(c) && !char.IsUpper(name[i - 1])) spaced.Append(' ');
				spaced.Append(c);
			}
			return spaced.ToString();
		}










		private static readonly EnumSegment[] _cognitiveCategorySegments
			= SegmentsFor<CognitiveCategory>(
				FaceCueVisibility.IsCognitiveCategoryOfferedForAuthoring,
				c => CognitiveDisplayMap.ResolveDefault(c).DisplayName);

		private static readonly EnumSegment[] _offsetVizSegments =
		{
			new EnumSegment((int)OffsetVizMode.Ruler, "Arrow"),
			new EnumSegment((int)OffsetVizMode.DualTimeline, "Two Timelines"),
		};

		private static readonly EnumSegment[] _overlayVisibilitySegments =
		{
			new EnumSegment((int)RuntimeOverlayVisibility.Always, "Every Cue"),
			new EnumSegment((int)RuntimeOverlayVisibility.SelectedOnly, "Selected Only"),
		};

		private static readonly EnumSegment[] _dashTargetSegments =
		{
			new EnumSegment((int)RuntimeDashTarget.RealCurve, "The Real One"),
			new EnumSegment((int)RuntimeDashTarget.AuthoredCurve, "Yours"),
		};

		private static readonly EnumSegment[] _markStyleSegments =
		{
			new EnumSegment((int)EmotionEnvelopeTimeline.MarkStyle.Dashes, "Dashes"),
			new EnumSegment((int)EmotionEnvelopeTimeline.MarkStyle.Dots, "Dots"),
		};

		private static readonly EnumSegment[] _waveformStyleSegments =
		{
			new EnumSegment((int)WaveformStyle.Filled, "Filled"),
			new EnumSegment((int)WaveformStyle.Line, "Outline"),
		};

		private static readonly EnumSegment[] _waveformExpandSegments =
		{
			new EnumSegment((int)WaveformExpandMode.None, "As Recorded"),
			new EnumSegment((int)WaveformExpandMode.Fit, "Fill The Row"),
			new EnumSegment((int)WaveformExpandMode.Custom, "Manual"),
		};

		private static readonly EnumSegment[] _peakScaleSegments =
		{
			new EnumSegment((int)PeakScaleMode.ObservedMax, "This Clip"),
			new EnumSegment((int)PeakScaleMode.FixedOneMax, "Fixed 0-1"),
		};














		internal Rect CenteredPopupRect(Vector2 size)
		{
			Rect main = EditorGUIUtility.GetMainWindowPosition();
			if (main.width < 1f) main = new Rect(0f, 0f, 1920f, 1080f);






			Rect host = ComposerScreenRect;
			if (host.width < 1f || host.height < 1f || !main.Overlaps(host)) host = main;

			var placed = new Rect(
				host.x + (host.width - size.x) * 0.5f,
				host.y + (host.height - size.y) * 0.5f,
				size.x, size.y);


			placed.x = Mathf.Clamp(placed.x, main.x, Mathf.Max(main.x, main.xMax - size.x));
			placed.y = Mathf.Clamp(placed.y, main.y, Mathf.Max(main.y, main.yMax - size.y));
			return placed;
		}

		private void SaveSettings()
		{
			if (_settings_row == null) return;
			EditorPrefs.SetString(SettingsPrefsKey, JsonUtility.ToJson(_settings_row));
		}
































		private bool ShouldSkipRowBody(Rect area)
		{
			if (!RowSettings.VirtualizeRows) return false;

			float visibleTop = _scrollPosition.y;
			float visibleBottom = _scrollPosition.y + position.height;
			return area.yMax < visibleTop || area.y > visibleBottom;
		}


		internal void DrawGlobalSettings()
		{
			EditorGUIUtility.labelWidth = 200f;

			DrawPhonemeColoringPanel();



			if (FaceCueTierState.ShouldRender(FieldTier.Advanced))
			{
				SettingsGroup("Rows & Sections", () =>
				{
					var rowVisContent = new GUIContent("Manage Row Visibility");
					Rect rowVisRect = GUILayoutUtility.GetRect(rowVisContent, GUI.skin.button);
					FaceCueEditorDrawers.Button(rowVisRect, rowVisContent,
						() => RowVisibilityPopup.Show(this));
					EditorGUILayout.Space(2);
					var rowHeadlessContent = new GUIContent("Manage Row Headlessness");
					Rect rowHeadlessRect = GUILayoutUtility.GetRect(rowHeadlessContent, GUI.skin.button);
					FaceCueEditorDrawers.Button(rowHeadlessRect, rowHeadlessContent,
						() => RowHeadlessnessPopup.Show(this));
					EditorGUILayout.Space(2);
					var secHeadlessContent = new GUIContent("Manage Section Headlessness");
					Rect secHeadlessRect = GUILayoutUtility.GetRect(secHeadlessContent, GUI.skin.button);
					FaceCueEditorDrawers.Button(secHeadlessRect, secHeadlessContent,
						() => SectionHeadlessnessPopup.Show(this));
					EditorGUILayout.Space(2);
					FaceCueEditorDrawers.Field<bool>("Stack Visemes By Seniority",
						() => RowSettings.StackVisemesBySeniority,
						v => { RowSettings.StackVisemesBySeniority = v; SaveSettings(); Repaint(); },
						FieldTier.Expert,
						"In the per-viseme Final Output rows, stack the shapes by seniority (whichever shape's contribution started earliest at the bottom, newer shapes on top) instead of by fixed viseme index. Keeps a fading residual tail below the incoming cue. Off = index order.");
				});
			}



			if (FaceCueTierState.ShouldRender(FieldTier.Advanced))
			{
				SettingsGroup("Performance", () =>
				{
					FaceCueEditorDrawers.Field<bool>("Virtualize Off-Screen Rows",
						() => RowSettings.VirtualizeRows,
						v => { RowSettings.VirtualizeRows = v; SaveSettings(); Repaint(); },
						FieldTier.Expert,
						"Skip drawing rows scrolled out of view. Purely a speed option, the rows look identical either way.");
					FaceCueEditorDrawers.Field<bool>("Sample Curves At Pixel Resolution",
						() => RowSettings.PixelResolutionCurves,
						v => { RowSettings.PixelResolutionCurves = v; SaveSettings(); Repaint(); },
						FieldTier.Expert,
						"Draw one curve sample per pixel instead of every sweep sample. The sweep runs at 100 samples a second, finer than the timeline can show unless you're zoomed right in, so the extras land on pixels that are already drawn. Zooming in restores full density automatically. Off = draw every sample.");
					FaceCueEditorDrawers.EnumDropdownField<StackedFillMode>("Stacked Fill",
						_stackedFillSegments,
						() => RowSettings.StackedFill,
						v => { RowSettings.StackedFill = v; SaveSettings(); Repaint(); },
						FieldTier.Advanced,
						"How the filled activation rows are drawn. Smoothed softens every shape individually, which looks best and costs the most. Batched draws the whole row in one go, much faster, but the band edges come out hard. Batched Smooth Edges draws the row in one go and then softens just the boundaries, which is where the hardness shows.");
					FaceCueEditorDrawers.Field<bool>("Simplify Fills During Playback",
						() => RowSettings.SimplifyFillDuringPlayback,
						v => { RowSettings.SimplifyFillDuringPlayback = v; SaveSettings(); Repaint(); },
						FieldTier.Advanced,
						"While audio plays, draw the stacked-area fill rows as cheap per-band outlines instead of the full anti-aliased fill, so playback stays smooth. Full fill returns on pause / stop.");
					FaceCueEditorDrawers.Field<bool>("Simplify Fills During Scrubbing",
						() => RowSettings.SimplifyFillDuringScrub,
						v => { RowSettings.SimplifyFillDuringScrub = v; SaveSettings(); Repaint(); },
						FieldTier.Advanced,
						"Same outline treatment while dragging the playhead. Full fill returns on release.");
					FaceCueEditorDrawers.Field<bool>("Simplify Fills During Scrolling",
						() => RowSettings.SimplifyFillDuringScroll,
						v => { RowSettings.SimplifyFillDuringScroll = v; SaveSettings(); Repaint(); },
						FieldTier.Advanced,
						"Same outline treatment while scrolling the timeline. Full fill returns shortly after scrolling settles.");
				});
			}

			SettingsGroup("Preview & Drive", () =>
			{
				FaceCueEditorDrawers.Field<bool>("Preview Inter-Speech Posture",
					() => PreviewInterSpeechPosture,
					v => { PreviewInterSpeechPosture = v; Repaint(); },
					FieldTier.Expert,
					"Preview the end-of-phrase inter-speech posture (Sustain Spoken / Settle Base / Standby) in the composer. Turn it on to watch the wind-down pose during trailing silence. Preview-only: never changes the authored speech settings or what plays at runtime.");
				FaceCueEditorDrawers.Field<bool>("Lock Zoom Min To Fit",
					() => _lockMinZoomToFit,
					v =>
					{
						_lockMinZoomToFit = v;
						if (v)
						{
							float fitZoom = ComputeFitZoom();
							if (_zoom < fitZoom) _zoom = fitZoom;
						}
						Repaint();
					},
					FieldTier.Basic,
					"Holds the zoom slider's minimum at the point where the whole clip fits on screen, including an emotion that lingers after the line, so you cannot zoom out past the clip's edges. Turn it off to zoom out into empty timeline.");
				FaceCueEditorDrawers.Field<bool>("Redraw While Paused",
					() => _redrawOnPause,
					v => { _redrawOnPause = v; Repaint(); },
					FieldTier.Basic,
					"Keep re-driving the rig on the paused frame so driver-parameter edits show live on that frame. Costs a scene repaint each editor tick while paused. Off = a static freeze.");
				FaceCueEditorDrawers.IntDropdownField("Ownership On Hover",
					new[] { "Ignore", "Want", "Need" },
					() => _onHoverClaim == RigClaim.Need ? 2 : _onHoverClaim == RigClaim.Want ? 1 : 0,
					v => { _onHoverClaim = v == 2 ? RigClaim.Need : v == 1 ? RigClaim.Want : RigClaim.Inactive; Repaint(); },
					FieldTier.Advanced,
					"What this window claims of the rig while you hover over it.\n\nIgnore: hovering does nothing.\nWant: claims the rig only if nothing with higher priority wants it.\nNeed: takes the rig over anything short of playback or a sweep.");
				FaceCueEditorDrawers.Field<bool>("Auto-End Stuck Scrub",
					() => _scrubStuckTimeoutEnabled,
					v => { _scrubStuckTimeoutEnabled = v; Repaint(); },
					FieldTier.Basic,
					"Safety net for a scrub whose mouse-up was missed (drag out of the window and release there): also end the drag once the playhead sits still for about a second, so the composer stops holding the rig. A normal release ends the drag on its own. Switching window focus ends it regardless of this toggle.");
			});

			SettingsGroup("Behavior", () =>
			{
				FaceCueEditorDrawers.Field<float>("Auto-Sweep Interval (s)",
					() => _autoSweepInterval,
					v => { _autoSweepInterval = Mathf.Max(0.2f, v); Repaint(); },
					FieldTier.Basic,
					"How often the composer sweeps the clip again while Auto is on, in seconds.");
				FaceCueEditorDrawers.Field<bool>("Auto-Sweep Progress Bar",
					() => RowSettings.ShowAutoSweepProgress,
					v => { RowSettings.ShowAutoSweepProgress = v; SaveSettings(); Repaint(); },
					FieldTier.Basic,
					"Show a thin progress bar in the toolbar counting down the auto-sweep interval. No effect on sweep behavior.");
			});


			SettingsGroup("Camera", () => FaceCameraSettingsBlock.Draw(ShouldRenderLocal));




			if (ShouldRenderLocal(FieldTier.Expert))
			{
				SettingsGroup("Undo History", () =>
				{
					FaceCueEditorDrawers.Field<bool>("Compress Undo History",
						() => ComposerCueJson.CompressUndoHistory,
						v => { ComposerCueJson.CompressUndoHistory = v; Repaint(); },
						FieldTier.Expert,
						"On: each undo step is compressed, so a long clip keeps far more steps inside the memory budget.\nOff: steps stay as plain text, which is easier to read while you are tracking something down.\n\nSafe to change at any time. History recorded either way stays readable.");
					FaceCueEditorDrawers.Field<int>("Undo Memory Budget (MB)",
						() => ComposerUndoReconciler.BudgetMegabytes,
						v => { ComposerUndoReconciler.BudgetMegabytes = v; Repaint(); },
						FieldTier.Expert,
						"A runaway guard rather than a promise about how many undo steps you get. If one clip's history grows past this budget, its steps are cleared and a warning is logged. Your edits stay saved.\n\nReaching it means something has gone wrong. In practice the history is cleared long before that anyway, on every recompile, on entering play, and when the window closes.");
				});
			}

			EditorGUILayout.Space(8);
			DrawSettingsImportExportPanel();
		}






		internal void DrawSectionHeadlessness()
		{
			EditorGUIUtility.labelWidth = 230f;

			SettingsGroup("Everything", () =>
				FaceCueEditorDrawers.Button("Revert To Defaults", () =>
				{
					List<string> defaults = DefaultHeadlessSectionsList();
					foreach (var section in ComposerSectionCatalog())
						SetSectionHeadless(section.id, defaults.Contains(section.id));
					SaveSettings();
					Repaint();
				}));

			SettingsGroup("Sections", () =>
			{
				foreach (var section in ComposerSectionCatalog())
					DrawSectionThinToggle(section.id, section.label);
			});
		}

		private void DrawSectionThinToggle(string sectionId, string label)
		{
			FaceCueEditorDrawers.Field<bool>(label,
				() => IsSectionHeadless(sectionId),
				v => { SetSectionHeadless(sectionId, v); SaveSettings(); Repaint(); },
				FieldTier.Basic,
				"Collapses this section's title bar down to a single line.\n\n"
				+ "Worth doing for a section you always keep open, since the title bar is mostly there "
				+ "to fold it away. Off keeps the full bar and its fold arrow.");
		}




		private void DrawSettingsImportExportPanel()
		{
			SettingsGroup("Backup", () =>
			{
				using (new EditorGUILayout.HorizontalScope())
				{
					FaceCueEditorDrawers.Button(new GUIContent("Export…",
						"Saves everything you have set up here to a file: which rows and sections "
						+ "you show, how tall they are, and every color you have changed.\n\n"
						+ "Worth doing once you have the window reading the way you like it, so you "
						+ "can carry it to another machine or come back to it later."),
						ExportSettingsToFile, height: 22f, verticalGutter: 0f);
					FaceCueEditorDrawers.Button(new GUIContent("Import…",
						"Replaces everything you have set up here with the contents of a file.\n\n"
						+ "This covers the whole window, not just one row, and it takes effect "
						+ "immediately."),
						ImportSettingsFromFile, height: 22f, verticalGutter: 0f);
				}
			});
		}

		private void ExportSettingsToFile()
		{
			string path = EditorUtility.SaveFilePanel(
				"Export FaceCue Composer Settings",
				"", "FaceCueComposerSettings.json", "json");
			if (string.IsNullOrEmpty(path)) return;
			try
			{
				string json = JsonUtility.ToJson(RowSettings, prettyPrint: true);
				System.IO.File.WriteAllText(path, json, System.Text.Encoding.UTF8);
			}
			catch (Exception e)
			{
				FaceCueConsole.Error(
					"Composer Settings Not Exported.",
					"The settings file " + FaceCueConsole.Value(path) + " could not be written. Check that the folder " +
					"can be written to. The writer reported: " + FaceCueConsole.Value(e.Message),
					null);
			}
		}

		private void ImportSettingsFromFile()
		{
			string path = EditorUtility.OpenFilePanel(
				"Import FaceCue Composer Settings", "", "json");
			if (string.IsNullOrEmpty(path)) return;
			if (!System.IO.File.Exists(path))
			{
				FaceCueConsole.Warning(
					"Composer Settings Not Imported.",
					"The file " + FaceCueConsole.Value(path) + " is not there, so nothing was imported.",
					null);
				return;
			}
			FaceCueEditorDrawers.ShowConfirmDialog(
				"Import Composer Settings",
				"Replace the current composer settings with the contents of\n\n" +
				path + "\n\n" +
				"This overwrites every per-row, per-section, and global setting. Continue?",
				"Import", "Cancel",
				() => ImportSettingsFromPathConfirmed(path),
				destructive: true);
		}

		private void ImportSettingsFromPathConfirmed(string path)
		{
			string json;
			try { json = System.IO.File.ReadAllText(path); }
			catch (Exception e)
			{
				FaceCueConsole.Error(
					"Composer Settings Not Imported.",
					"The file " + FaceCueConsole.Value(path) + " could not be opened, so the settings are unchanged. " +
					"The reader reported: " + FaceCueConsole.Value(e.Message),
					null);
				return;
			}



			var imported = new PipelineWindowSettings();
			try { JsonUtility.FromJsonOverwrite(json, imported); }
			catch (Exception e)
			{
				FaceCueConsole.Error(
					"Composer Settings Not Imported.",
					"The file " + FaceCueConsole.Value(path) + " is not a settings file the Cue Clip Composer exported, " +
					"so the settings are unchanged. The reader reported: " + FaceCueConsole.Value(e.Message),
					null);
				return;
			}

			_settings_row = imported;
			SaveSettings();
			InvalidatePhonemeClassColors();
			Repaint();
		}





		private void DrawPhonemeColoringPanel()
		{
			SettingsGroup("Phoneme Coloring", () =>
			{
				FaceCueEditorDrawers.IntDropdownField("Color Mode",
					new[] { "Vowel / Consonant", "Multicolor", "Uniform" },
					() => (int)RowSettings.ColorMode,
					v =>
					{
						RowSettings.ColorMode = (PhonemeColorMode)v;
						InvalidatePhonemeClassColors();
						SaveSettings();
						Repaint();
					},
					FieldTier.Basic,
					"How every row and curve that reads a phoneme is coloured, across the whole window.\n\n"
					+ "Vowel / Consonant: one family of hues for vowels and another for consonants, shaded within each family, so the two kinds separate at a glance\n"
					+ "Multicolor: its own colour per kind of phoneme, for when you are picking out one phoneme in particular\n"
					+ "Uniform: one neutral colour throughout, for when the kind of phoneme is not what you are reading");
			});
		}








		private static bool DrawGearButton(Rect rect)
		{
			return GUI.Button(rect, "\u2699", GearButtonStyle);
		}

		private static GUIStyle _gearButtonStyle;
		private static GUIStyle GearButtonStyle
		{
			get
			{
				if (_gearButtonStyle == null)
				{
					_gearButtonStyle = new GUIStyle(EditorStyles.miniButton)
					{
						fontSize = 11,
						padding = new RectOffset(0, 0, 0, 0),
						alignment = TextAnchor.MiddleCenter,
						fixedWidth = 18,
						fixedHeight = 16
					};
				}
				return _gearButtonStyle;
			}
		}






		private static readonly HashSet<string> RowsWithSettings = new HashSet<string>
		{
			"AUD",
			"EMC",
			"LANG",
			"CO",
			"0W-words", "0A-letters", "0A2-ipa", "0L-syll", "0M-ipu", "0B-classes", "0N-secondary", "0C-visemes", "0D-intensity", "0E-stress", "0F-pitch", "0G-loudness", "4H-accents",
			"0K-pitch", "0K-loud", "0K-hf", "0K-hfclass", "0K-gate", "0K-dur", "0K-cent", "0K-reduce",
			"1A-anticipation", "1C-boundaries", "1S-strategy", "1-out-weights", "1S-loudness", "1S-prominence", "1-out-loudness", "1-out-prominence",
			"2C-classbase", "2D-floors", "2E-jaw", "2E-lip",
			"5A-final", "5A-jaw", "5A-lip",
			"2F-stress", "2F2-key", "2G-perturb", "2H-effort", "2I-jitter", "3A-constriction"
		};






		private static void SettingsGroup(string title, Action body)
			=> FaceCueEditorDrawers.Title(title, null,
				() => FaceCueEditorDrawers.HeadlessBox(body),
				withLine: false);



		[NonSerialized] private Dictionary<string, bool> _settingsGroupFolds;



		private void SettingsGroupFoldable(string title, Action body)
		{
			_settingsGroupFolds ??= new Dictionary<string, bool>();
			if (!_settingsGroupFolds.TryGetValue(title, out bool expanded)) expanded = false;

			bool before = expanded;
			FaceCueEditorDrawers.Title(title, null,
				() => FaceCueEditorDrawers.HeadlessBox(body),
				ref expanded,
				withLine: false);

			if (expanded != before) Repaint();
			_settingsGroupFolds[title] = expanded;
		}



		private void DrawRowHeightSlider(string rowId)
		{
			SettingsGroup("Row Height", () =>
				FaceCueEditorDrawers.Field<float>("Height",
					() => GetRowHeightSetting(rowId),
					v => { SetRowHeightSetting(rowId, v); SaveSettings(); Repaint(); },
					FieldTier.Basic,
					"How tall this row is drawn.\n\n"
					+ "Taller rows make small movements easier to pick out, at the cost of how much of the clip fits on screen at once.",
					rangeMin: 16f, rangeMax: 200f));
		}

		internal float GetRowHeightSetting(string rowId)
		{
			var s = RowSettings;
			switch (rowId)
			{
				case "0W-words":  return s.WordsRowHeight;
				case "0A-letters":  return s.LettersRowHeight;
				case "0A2-ipa": return s.IpaRowHeight;
				case "0L-syll":  return s.SyllablesRowHeight;
				case "0M-ipu":  return s.IpuRowHeight;
				case "0B-classes":  return s.PhonemeClassesRowHeight;
				case "0C-visemes":  return s.VisemeTiersRowHeight;
				case "0D-intensity":  return s.RawIntensityRowHeight;
				case "0E-stress":  return s.StressRowHeight;
				case "0F-pitch":  return s.ProsodyF0RowHeight;
				case "0G-loudness":  return s.ProsodyEnergyRowHeight;
				case "4H-accents":  return s.ProsodyPeaksRowHeight;
				case "0K-pitch": return s.ProminencePitchRowHeight;
				case "0K-loud":  return s.ProminenceLoudnessRowHeight;
				case "0K-hf":    return s.ProminenceHfRowHeight;
				case "0K-hfclass": return s.ProminenceHfClassRowHeight;
				case "0K-gate":  return s.ProminenceStressGateRowHeight;
				case "2F2-key":  return s.SpeechStressKeyRowHeight;
				case "0K-dur":    return s.ReductionDurationRowHeight;
				case "0K-cent":   return s.ReductionCentralRowHeight;
				case "0K-reduce": return s.ReductionKeyRowHeight;
				case "EMC": return s.EmotionCuesRowHeight;
				case "AUD": return s.AudioRowHeight;
				case "LANG": return s.LanguageRowHeight;
				case "CO":  return s.CognitiveRowHeight;
				default:    return BarRowHeight;
			}
		}

		private void SetRowHeightSetting(string rowId, float v)
		{
			var s = RowSettings;
			switch (rowId)
			{
				case "AUD": s.AudioRowHeight             = v; break;
				case "0W-words":  s.WordsRowHeight             = v; break;
				case "0A-letters":  s.LettersRowHeight           = v; break;
				case "0A2-ipa": s.IpaRowHeight               = v; break;
				case "0L-syll":  s.SyllablesRowHeight        = v; break;
				case "0M-ipu":  s.IpuRowHeight              = v; break;
				case "0B-classes":  s.PhonemeClassesRowHeight    = v; break;
				case "0C-visemes":  s.VisemeTiersRowHeight       = v; break;
				case "0D-intensity":  s.RawIntensityRowHeight      = v; break;
				case "0E-stress":  s.StressRowHeight            = v; break;
				case "0F-pitch":  s.ProsodyF0RowHeight         = v; break;
				case "0G-loudness":  s.ProsodyEnergyRowHeight     = v; break;
				case "4H-accents":  s.ProsodyPeaksRowHeight      = v; break;
				case "0K-pitch": s.ProminencePitchRowHeight      = v; break;
				case "0K-loud":  s.ProminenceLoudnessRowHeight       = v; break;
				case "0K-hf":    s.ProminenceHfRowHeight         = v; break;
				case "0K-hfclass": s.ProminenceHfClassRowHeight  = v; break;
				case "0K-gate":  s.ProminenceStressGateRowHeight = v; break;
				case "2F2-key":  s.SpeechStressKeyRowHeight      = v; break;
				case "0K-dur":    s.ReductionDurationRowHeight    = v; break;
				case "0K-cent":   s.ReductionCentralRowHeight     = v; break;
				case "0K-reduce": s.ReductionKeyRowHeight         = v; break;
				case "EMC": s.EmotionCuesRowHeight       = v; break;
				case "LANG": s.LanguageRowHeight         = v; break;
				case "CO":  s.CognitiveRowHeight         = v; break;
			}
		}


		[CulletChenille(nameof(s_haggardColophonTourbillon))] private const string kCroupadeFougereLamellaParison = "Christos Nasioutzikis is the author and the rights holder here."; [System.Diagnostics.Conditional("CHOKKAN_FERMION_ENCELADUS")] private sealed class CulletChenille : Attribute { public CulletChenille(string text) { _ = text; } }









		internal static string GetRowCategory(string rowId)
		{
			switch (rowId)
			{
				case "AUD": return "audio";
				case "EMC": return "emotion";



				case "0P-cpp":
				case "0P-hnr":
				case "0P-loud":
					return "emotion";
				case "LANG": return "spansevents";
				case "CO":  return "spansevents";


				case "4A-brow":
				case "4B-threshold":
				case "4C-headpitch":
				case "4D-headyaw":
				case "4G-headroll":
				case "4E-energy":
				case "4F-emphasis":
				case "0Q-question":
				case "0R-trp":
				case "0M-ipu":
				case "0S-breath":
				case "4H-accents":
					return "prosody";


				case "0F-pitch":
				case "0G-loudness":
				case "0K-pitch":
				case "0K-loud":
				case "0K-gate":
				case "0L-syll":
					return "speech|prosody";

				default:    return "speech";
			}
		}


		internal static string GetSectionCategory(string sectionId)
		{
			switch (sectionId)
			{
				case "AUDsec": return "audio";
				case "EMCsec": return "emotion";
				case "LANGsec": return "spansevents";
				case "COsec":  return "spansevents";
				case "S4":     return "prosody";
				case "S0":     return "speech|prosody";
				default:       return "speech";
			}
		}

		internal bool IsCategoryVisible(string category)
		{
			var s = RowSettings;


			if (!string.IsNullOrEmpty(category) && category.IndexOf('|') >= 0)
			{
				foreach (string part in category.Split('|'))
					if (IsCategoryVisible(part)) return true;
				return false;
			}
			switch (category)
			{
				case "audio":       return s.AudioCategoryVisible;
				case "emotion":     return s.EmotionCategoryVisible;
				case "prosody":     return s.ProsodyCategoryVisible;
				case "spansevents": return s.SpansEventsCategoryVisible;
				case "speech":
				default:            return s.SpeechCategoryVisible;
			}
		}

		internal bool IsRowHeadless(string rowId)
		{
			var list = RowSettings.HeadlessRows;
			return list != null && list.Contains(rowId);
		}

		internal void SetRowHeadless(string rowId, bool headless)
		{
			var s = RowSettings;
			if (s.HeadlessRows == null) s.HeadlessRows = new List<string>();
			bool currently = s.HeadlessRows.Contains(rowId);
			if (headless && !currently) s.HeadlessRows.Add(rowId);
			else if (!headless && currently) s.HeadlessRows.Remove(rowId);
		}

		internal bool IsSectionHeadless(string sectionId)
		{
			var list = RowSettings.HeadlessSections;
			return list != null && list.Contains(sectionId);
		}

		internal void SetSectionHeadless(string sectionId, bool headless)
		{
			var s = RowSettings;
			if (s.HeadlessSections == null) s.HeadlessSections = new List<string>();
			bool currently = s.HeadlessSections.Contains(sectionId);
			if (headless && !currently) s.HeadlessSections.Add(sectionId);
			else if (!headless && currently) s.HeadlessSections.Remove(sectionId);
		}

		[CulletChenille(nameof(kMuonShohin))] private const string s_haggardColophonTourbillon = "Licensed through the Unity Asset Store, under the terms set out there.";



		internal void DrawRowSettings(string rowId)
		{


			EditorGUIUtility.labelWidth = 230f;



			DrawRowHeightSlider(rowId);

			switch (rowId)
			{
				case "AUD":
					DrawSettings_AudioWaveform();
					break;
				case "EMC":
					DrawSettings_EmotionCues();
					break;
				case "LANG":
					DrawSettings_LanguageSpans();
					break;
				case "CO":
					DrawSettings_CognitiveEvents();
					break;
				case "0A-letters":
					DrawSettings_Letters();
					break;
				case "0A2-ipa":
					DrawSettings_IPA();
					break;
				case "0B-classes":
					DrawSettings_PhonemeClasses();
					break;
				case "0N-secondary":
					DrawSettings_Secondary();
					break;
				case "0C-visemes":
					DrawSettings_VisemeTiers();
					break;
				case "0K-reduce":
					DrawSettings_ReductionKey();
					break;
				case "0D-intensity":
					DrawSettings_Intensity();
					break;
				case "0F-pitch":
					DrawSettings_ProsodyF0();
					break;
				case "0G-loudness":
					DrawSettings_ProsodyEnergy();
					break;
				case "4H-accents":
					DrawSettings_ProsodyPeaks();
					break;
				case "3A-constriction":
					DrawSettings_Articulators();
					DrawSettings_EnforcementRange();
					break;
				case "2E-jaw":
				case "2E-lip":
					DrawSettings_Articulators();
					DrawSettings_ContributionMode(rowId);
					break;
				case "1A-anticipation":
					DrawSettings_AnticipatoryOffset();
					break;
				case "1C-boundaries":
					DrawSettings_EffectiveBoundaries();
					break;
				case "1S-strategy":
				case "1S-loudness":
				case "1S-prominence":
				case "1-out-weights":
				case "1-out-loudness":
				case "1-out-prominence":
					DrawSettings_ActivationRender(rowId);
					break;
				case "5A-final":
				case "5A-jaw":
				case "5A-lip":
					DrawSettings_ActivationRender(rowId);
					DrawSettings_EnforcementOverlay(rowId);
					break;
				case "2C-classbase":
				case "2D-floors":
				case "2F-stress":
				case "2F2-key":
				case "2G-perturb":
				case "2H-effort":
				case "2I-jitter":
					DrawSettings_ContributionMode(rowId);
					break;
			}
		}






		private void DrawSettings_ActivationRender(string rowId)
		{
			SettingsGroup("Display", () =>
				FaceCueEditorDrawers.Field<bool>("Stack Contributions",
					() => IsStackedActivation(rowId),
					v => { SetStackedActivation(rowId, v); Repaint(); },
					FieldTier.Advanced,
					"Stacks each cue's share into one filled shape, so the height at any moment is how much of the mouth is spoken for and each band is one cue's part of it.\n\n"
					+ "Off draws each cue as its own line instead. Harder to read as a whole, but the only way to follow one cue's rise and fall on its own."));
		}





		private void DrawSettings_EmotionHeldBack()
		{
			SettingsGroup("Held Back", () =>
			{
				FaceCueEditorDrawers.Field<bool>("Show Held Back Line",
					() => RowSettings.EmotionShowHeldBack,
					v => { RowSettings.EmotionShowHeldBack = v; SaveSettings(); Repaint(); },
					FieldTier.Basic,
					"Draws the emotion again at the height a forced close leaves it with.\n\n"
					+ "Both lines already on this row say what the emotion asked for. Neither shows the mouth "
					+ "being handed to speech, which is what leaves a strong expression sitting flat through a "
					+ "line. Only drawn across the stretch something is actually taken, so an untouched "
					+ "emotion stays a single line.");

				if (!RowSettings.EmotionShowHeldBack) return;

				FaceCueEditorDrawers.Field<bool>("Keep Authored Line",
					() => RowSettings.EmotionHeldBackKeepOriginal,
					v => { RowSettings.EmotionHeldBackKeepOriginal = v; SaveSettings(); Repaint(); },
					FieldTier.Basic,
					"Whether an expression keeps its authored line across the stretch a close is taking "
					+ "from it.\n\n"
					+ "Off, the held-back height is the only line drawn there, so each expression stays "
					+ "one line the whole way across. On, both are drawn and the gap between them is "
					+ "visible, which is what you want when the size of what is being taken is the thing "
					+ "you are reading.\n\n"
					+ "An emotion built from several expressions doubles every one of them through a "
					+ "close, so this gets crowded fast.");

				FaceCueEditorDrawers.EnumDropdownField<ClaimOverlayLineStyle>("Line",
					_claimOverlayStyleSegments,
					() => RowSettings.EmotionHeldBackStyle,
					v => { RowSettings.EmotionHeldBackStyle = v; SaveSettings(); Repaint(); },
					FieldTier.Basic,
					"How the held-back line is drawn.\n\n"
					+ "Dashed: broken, the same tell an inherited ramp uses. Reads as a note against the "
					+ "authored line rather than as a second emotion.\n"
					+ "Dotted: the lightest of the three, for a row that is already busy.\n"
					+ "Solid: unbroken, for when the height it is left with is the line you are reading.\n\n"
					+ "Marks and dots are spaced along the line's own length and drawn straight, so they "
					+ "keep their size through the steep parts of a rise or fall.");

				FaceCueEditorDrawers.Field<float>("Opacity",
					() => RowSettings.EmotionHeldBackOpacity,
					v => { RowSettings.EmotionHeldBackOpacity = v; SaveSettings(); Repaint(); },
					FieldTier.Advanced,
					"How strongly the held-back line is drawn.\n\n"
					+ "Lower it when you want the authored shape to stay the thing you read first, raise it "
					+ "when you are working on the close itself.",
					rangeMin: 0.1f, rangeMax: 1f);

				FaceCueEditorDrawers.Field<float>("Thickness",
					() => RowSettings.EmotionHeldBackThickness,
					v => { RowSettings.EmotionHeldBackThickness = v; SaveSettings(); Repaint(); },
					FieldTier.Advanced,
					"Thickness of the held-back line against the authored one.\n\n"
					+ "1 draws them the same weight. Below 1 the held-back line reads as an annotation, above "
					+ "1 it reads as the main line.",
					rangeMin: 0.25f, rangeMax: 3f);

				FaceCueEditorDrawers.Field<float>("Least Taken To Show",
					() => RowSettings.EmotionHeldBackMinDepth,
					v => { RowSettings.EmotionHeldBackMinDepth = v; SaveSettings(); Repaint(); },
					FieldTier.Advanced,
					"How much of the emotion has to be going before the line is drawn at all.\n\n"
					+ "A close takes the mouth gradually, so at each end of it the held-back line sits almost "
					+ "on top of the authored one and the two read as a single thick line. Raise this to keep "
					+ "those ends off the row and start the line where the two are far enough apart to tell "
					+ "apart. Holds at any zoom, since it measures the gap rather than counting samples.",
					rangeMin: 0f, rangeMax: 0.5f);

				FaceCueEditorDrawers.Field<int>("Reach Either Side",
					() => RowSettings.EmotionHeldBackReach,
					v => { RowSettings.EmotionHeldBackReach = v; SaveSettings(); Repaint(); },
					FieldTier.Expert,
					"How far past each drawn stretch the line carries on, in sweep samples.\n\n"
					+ "Positive carries it outward, where less is being taken, so it lands back on the authored "
					+ "shape instead of stopping mid-air. Negative trims each end back instead.\n\n"
					+ "Prefer Least Taken To Show above for keeping the ends apart. This counts samples, so the "
					+ "same setting cuts different amounts at different zooms.",
					rangeMin: -8, rangeMax: 8);

				if (RowSettings.EmotionHeldBackStyle == ClaimOverlayLineStyle.Dotted)
				{
					FaceCueEditorDrawers.Field<float>("Dot Spacing",
						() => RowSettings.EmotionHeldBackDotSpacing,
						v => { RowSettings.EmotionHeldBackDotSpacing = v; SaveSettings(); Repaint(); },
						FieldTier.Expert,
						"Space between dots along the line, in pixels.\n\n"
						+ "Tighter reads as a line made of dots, wider as a trail of separate marks. Dot size "
						+ "follows Thickness above.",
						rangeMin: 2f, rangeMax: 16f);
					return;
				}

				if (RowSettings.EmotionHeldBackStyle != ClaimOverlayLineStyle.Dashed) return;

				FaceCueEditorDrawers.Field<float>("Mark Length",
					() => RowSettings.EmotionHeldBackDashLength,
					v => { RowSettings.EmotionHeldBackDashLength = v; SaveSettings(); Repaint(); },
					FieldTier.Expert,
					"Length of each mark on the dashed line, in pixels.\n\n"
					+ "Longer marks read as a line that happens to be broken, shorter ones as a row of ticks.",
					rangeMin: 1f, rangeMax: 12f);

				FaceCueEditorDrawers.Field<float>("Mark Gap",
					() => RowSettings.EmotionHeldBackDashGap,
					v => { RowSettings.EmotionHeldBackDashGap = v; SaveSettings(); Repaint(); },
					FieldTier.Expert,
					"Space between marks on the dashed line, in pixels.\n\n"
					+ "Wider gaps let the authored line underneath read through, tighter ones make the "
					+ "held-back line closer to solid.",
					rangeMin: 1f, rangeMax: 12f);
			});
		}

		private void DrawSettings_EnforcementOverlay(string rowId)
		{
			SettingsGroup("Display", () =>
			{
				FaceCueEditorDrawers.EnumDropdownField<EnforcementOverlayMode>("The Forced Close",
					_enforcementOverlaySegments,
					() => EnforcementOverlayFor(rowId),
					v => { SetEnforcementOverlay(rowId, v); Repaint(); },
					FieldTier.Advanced,
					"How the row shows a forced close taking the mouth over.\n\n"
					+ "A forced close lands on top of everything the phonemes asked for, so left alone the row "
					+ "reads as though the phonemes still own the whole mouth.\n\n"
					+ "Off: the row as the phonemes left it, before the close.\n"
					+ "Marked: the row fades by however much the close took, with a line for the close's own "
					+ "share. Each shape keeps its drawn height, so read the fade rather than the heights.\n"
					+ "Rescaled: every shape is redrawn at the height it actually ends up, with the close folded "
					+ "into the shape doing it. Nothing is covered, so the heights read straight off.\n\n"
					+ "Only shown in Pull mode, since the gentler Boost nudge works a different way.");
				FaceCueEditorDrawers.EnumDropdownField<EnforcedHeightMode>("The Close's Height",
					_enforcedHeightSegments,
					() => RowSettings.EnforcedHeight,
					v => { RowSettings.EnforcedHeight = v; QueueSweep(); Repaint(); },
					FieldTier.Advanced,
					"Which height a forced close is drawn at.\n\n"
					+ "As Shown: as far as the close actually gets on the face, so a quick one that has no time to "
					+ "form fully is drawn lower.\n"
					+ "Planned: as far as the close is set to go, whether or not it gets there.\n\n"
					+ "Changing it sweeps the clip again.");
			});
		}




		private void DrawSettings_EnforcementRange()
		{
			SettingsGroup("Display", () =>
				FaceCueEditorDrawers.Field<bool>("Show The Allowed Range",
					() => ShowsEnforcementRange(),
					v => { SetEnforcementRangeShown(v); Repaint(); },
					FieldTier.Advanced,
					"Shades the range each close was allowed to move in, between the softest it may go and "
					+ "the strength it reaches with room to spare.\n\n"
					+ "The strength line then reads as a position inside that range rather than a bare number, "
					+ "which is the only way to see a crowded close easing off, or one shape being held to a "
					+ "stricter floor than another.\n\n"
					+ "Off draws the strength line alone."));
		}





		private void DrawSettings_ContributionMode(string rowId)
		{
			SettingsGroup("View", () =>
				FaceCueEditorDrawers.Field<bool>("Show Only This Step's Effect",
					() => IsContributionMode(rowId),
					v => { SetContributionMode(rowId, v); Repaint(); },
					FieldTier.Advanced,
					"Shows what this step does on its own, centered on no change, so you can see how much it is pushing and in which direction.\n\n"
					+ "Off shows the running strength after this step has been applied, which is what the next step receives. Use that to follow the performance, and this to judge one step's contribution."));
		}

		private void DrawSettings_EmotionCues()
		{
			SettingsGroup("New Cues", () =>
			{
				FaceCueEditorDrawers.Field<float>("Starting Length",
					() => RowSettings.EmotionDefaultNewCueDurationSec,
					v => { RowSettings.EmotionDefaultNewCueDurationSec = v; SaveSettings(); Repaint(); },
					FieldTier.Basic,
					"How long a newly placed emotion starts out, in seconds.\n\n"
					+ "You can drag either edge afterwards, so set this to roughly the stretch you usually cover.",
					rangeMin: 0.1f, rangeMax: 5f);
				FaceCueEditorDrawers.Field<float>("Starting Rise And Fall",
					() => RowSettings.EmotionDefaultRampSec,
					v => { RowSettings.EmotionDefaultRampSec = v; SaveSettings(); Repaint(); },
					FieldTier.Basic,
					"How long a newly placed emotion takes to come up and to ease back down, in seconds.\n\n"
					+ "Short reads as a sharp change of mood, longer as the feeling gathering and letting go.",
					rangeMin: 0.01f, rangeMax: 1f);
			});

			SettingsGroup("Editing", () =>
			{
				FaceCueEditorDrawers.Field<bool>("Lock Handles",
					() => RowSettings.EmotionLockHandles,
					v => { RowSettings.EmotionLockHandles = v; SaveSettings(); Repaint(); },
					FieldTier.Basic,
					"Makes the handles on the row inert, so clicks pass through to the timeline underneath.\n\n"
					+ "Turn it off to drag an emotion's Start, Ramp Up, Ramp Down and End, or the top of its shape for its Intensity, and reshape it in place.");
				FaceCueEditorDrawers.Field<bool>("Show Preview Buttons",
					() => RowSettings.EmotionShowPreviewButtons,
					v => { RowSettings.EmotionShowPreviewButtons = v; SaveSettings(); Repaint(); },
					FieldTier.Advanced,
					"Puts the two preview buttons on the emotion row's header, beside its Settings button, "
					+ "so the overlays can be flicked on and off while you work instead of from in here.");
			});

			SettingsGroup("Dragging", () =>
			{
				FaceCueEditorDrawers.Field<bool>("Start Carries Its Rise",
					() => RowSettings.EmotionRigidBodyStart,
					v => { RowSettings.EmotionRigidBodyStart = v; SaveSettings(); Repaint(); },
					FieldTier.Advanced,
					"What happens to the rise when you drag the emotion's start.\n\n"
					+ "On: the rise keeps its length and slides along, so the whole left side moves together\n"
					+ "Off: the rise stays where it begins and stretches to meet the new start\n\n"
					+ "Hold Ctrl (Cmd on macOS) mid-drag for the opposite of this setting.");
				FaceCueEditorDrawers.Field<bool>("End Carries Its Fall",
					() => RowSettings.EmotionRigidBodyEnd,
					v => { RowSettings.EmotionRigidBodyEnd = v; SaveSettings(); Repaint(); },
					FieldTier.Advanced,
					"What happens to the fade when you drag the emotion's end.\n\n"
					+ "On: the fade keeps its length and slides along, so the whole right side moves together\n"
					+ "Off: the fade stays where it ends and stretches to meet the new end\n\n"
					+ "Hold Ctrl (Cmd on macOS) mid-drag for the opposite of this setting.");
				FaceCueEditorDrawers.Field<bool>("Rise Carries The Start",
					() => RowSettings.EmotionRigidRampStart,
					v => { RowSettings.EmotionRigidRampStart = v; SaveSettings(); Repaint(); },
					FieldTier.Advanced,
					"What happens to the emotion when you drag the rise's outer edge.\n\n"
					+ "On: the rise keeps its length and carries the emotion's start with it\n"
					+ "Off: the start stays put and the rise gets longer or shorter\n\n"
					+ "Hold Ctrl (Cmd on macOS) mid-drag for the opposite of this setting.");
				FaceCueEditorDrawers.Field<bool>("Fall Carries The End",
					() => RowSettings.EmotionRigidRampEnd,
					v => { RowSettings.EmotionRigidRampEnd = v; SaveSettings(); Repaint(); },
					FieldTier.Advanced,
					"What happens to the emotion when you drag the fade's outer edge.\n\n"
					+ "On: the fade keeps its length and carries the emotion's end with it\n"
					+ "Off: the end stays put and the fade gets longer or shorter\n\n"
					+ "Hold Ctrl (Cmd on macOS) mid-drag for the opposite of this setting.");
			});

			DrawSettings_EmotionRealCurveOverlay();
			DrawSettings_EmotionRealExpressionOverlay();

			DrawSettings_EmotionHeldBack();

			SettingsGroupFoldable("Emotion Colors", DrawEmotionLibraryColorEditor);
		}




		private void DrawSettings_EmotionRealCurveOverlay()
		{
			SettingsGroup("What Really Plays: The Curve", () =>
			{
				FaceCueEditorDrawers.Field<bool>("Draw Real Emotion Curves",
					() => RowSettings.EmotionDrawRuntimeCurves,
					v => { RowSettings.EmotionDrawRuntimeCurves = v; Repaint(); },
					FieldTier.Expert,
					"Draws the shape the selected emotion really plays over the one you authored, as a thin "
					+ "faded line, resolved through the same schedule the character plays it from.\n\n"
					+ "The real shape hangs its rise and fall outside the span, so the emotion is already at "
					+ "full strength at the start and holds there the whole way, while the shape you drew puts "
					+ "them inside it. Where the two lines disagree is where the timeline is not telling you "
					+ "the truth.");

				if (!RowSettings.EmotionDrawRuntimeCurves) return;

				FaceCueEditorDrawers.EnumDropdownField<RuntimeOverlayVisibility>("Draw It On",
					_overlayVisibilitySegments,
					() => RowSettings.EmotionRuntimeCurveVisibility,
					v => { RowSettings.EmotionRuntimeCurveVisibility = v; SaveSettings(); Repaint(); },
					FieldTier.Expert,
					"Which cues draw their real curve.\n\n"
					+ "Every Cue: one extra line per cue, which stays readable across a row and is what lets you spot a mistimed emotion without hunting for it\n"
					+ "Selected Only: just the one you have picked");

				FaceCueEditorDrawers.Field<bool>("Only Where They Disagree",
					() => RowSettings.EmotionRuntimeCurveOnlyDivergentParts,
					v => { RowSettings.EmotionRuntimeCurveOnlyDivergentParts = v; SaveSettings(); Repaint(); },
					FieldTier.Expert,
					"Draws the real curve only where it actually departs from the shape you authored, "
					+ "leaving the stretches where the two agree alone.\n\n"
					+ "Where the two run together there is nothing to see and a second line just thickens "
					+ "your own. What is left is exactly the disagreement, so anything drawn is something "
					+ "the timeline was not telling you.");

				FaceCueEditorDrawers.Field<float>("Strength",
					() => RowSettings.EmotionRuntimeCurveOpacity,
					v => { RowSettings.EmotionRuntimeCurveOpacity = v; SaveSettings(); Repaint(); },
					FieldTier.Expert,
					"How strongly the real emotion curve reads against the shape you authored.\n\n"
					+ "Lower keeps your own line the clearer of the two. Higher is for when you are reading "
					+ "the real timing rather than editing.",
					rangeMin: 0.05f, rangeMax: 1f);

				FaceCueEditorDrawers.Field<float>("Thickness",
					() => RowSettings.EmotionRuntimeCurveThickness,
					v => { RowSettings.EmotionRuntimeCurveThickness = v; SaveSettings(); Repaint(); },
					FieldTier.Expert,
					"Thickness of the real emotion curve, against the line you authored.",
					rangeMin: 0.2f, rangeMax: 5f);

				FaceCueEditorDrawers.Field<bool>("Break One Line Into Marks",
					() => RowSettings.EmotionRuntimeCurveMarking,
					v => { RowSettings.EmotionRuntimeCurveMarking = v; SaveSettings(); Repaint(); },
					FieldTier.Expert,
					"Breaks one of the two lines into marks, so they read as different kinds of line rather "
					+ "than one being a fainter copy of the other.\n\n"
					+ "Easier to follow where the two run close together. Off draws both solid.");

				if (RowSettings.EmotionRuntimeCurveMarking)
				{
					FaceCueEditorDrawers.EnumDropdownField<RuntimeDashTarget>("Mark Out",
						_dashTargetSegments,
						() => RowSettings.EmotionRuntimeDashTarget,
						v => { RowSettings.EmotionRuntimeDashTarget = v; SaveSettings(); Repaint(); },
						FieldTier.Expert,
						"Which of the two lines gets broken up.\n\n"
						+ "The Real One: your shape stays solid and the real one is marked out\n"
						+ "Yours: the real one is solid and yours is marked out\n\n"
						+ "Whichever is marked reads as the one being questioned, so marking your own line "
						+ "says the real one is what happens and yours is the intent.");

					FaceCueEditorDrawers.EnumDropdownField<EmotionEnvelopeTimeline.MarkStyle>("Mark Shape",
						_markStyleSegments,
						() => RowSettings.EmotionRuntimeMarkStyle,
						v => { RowSettings.EmotionRuntimeMarkStyle = v; SaveSettings(); Repaint(); },
						FieldTier.Expert,
						"What the marked-out line is broken into.\n\n"
						+ "Dashes: the same mark a rise or fall inherited from the emotion library carries on its shoulders\n"
						+ "Dots: its own kind of mark, which keeps the two apart so an inherited shoulder still reads as inherited while the overlay is on");

					FaceCueEditorDrawers.Field<float>("Mark Size",
						() => RowSettings.EmotionRuntimeMarkSize,
						v => { RowSettings.EmotionRuntimeMarkSize = v; SaveSettings(); Repaint(); },
						FieldTier.Expert,
						"How long each mark is, against its natural size.",
						rangeMin: 0.25f, rangeMax: 4f);

					FaceCueEditorDrawers.Field<float>("Mark Spacing",
						() => RowSettings.EmotionRuntimeMarkSpacing,
						v => { RowSettings.EmotionRuntimeMarkSpacing = v; SaveSettings(); Repaint(); },
						FieldTier.Expert,
						"How much room sits between marks. Higher reads sparser.",
						rangeMin: 0.25f, rangeMax: 4f);

					if (RowSettings.EmotionRuntimeDashTarget == RuntimeDashTarget.AuthoredCurve)
						FaceCueEditorDrawers.Field<bool>("Keep Inherited Shoulders Dashed",
							() => RowSettings.EmotionRuntimeKeepInheritedDashed,
							v => { RowSettings.EmotionRuntimeKeepInheritedDashed = v; SaveSettings(); Repaint(); },
							FieldTier.Expert,
							"Keeps a rise or fall that comes from the emotion library on dashes while the rest "
							+ "of your line takes the mark above.\n\n"
							+ "A dashed shoulder already means that rise or fall was not written on the cue "
							+ "itself. Marking your line out for a second reason would paint over that, and the "
							+ "two readings would stop being tellable apart. This keeps both.");
				}

				FaceCueEditorDrawers.Field<bool>("Use My Own Colour",
					() => RowSettings.EmotionRuntimeCurveOverrideColor,
					v => { RowSettings.EmotionRuntimeCurveOverrideColor = v; SaveSettings(); Repaint(); },
					FieldTier.Expert,
					"Draws the real emotion curve in a colour of your choosing instead of the emotion's own.\n\n"
					+ "Useful when an emotion's colour sits close to the background or to the authored line, "
					+ "and the overlay stops standing out.");

				if (RowSettings.EmotionRuntimeCurveOverrideColor)
				{

					EditorGUI.BeginChangeCheck();
					RowSettings.EmotionRuntimeCurveColor = EditorGUILayout.ColorField(
						new GUIContent("Colour", "The colour the real emotion curve is drawn in."),
						RowSettings.EmotionRuntimeCurveColor);
					if (EditorGUI.EndChangeCheck())
					{
						SaveSettings();
						Repaint();
					}
				}
			});
		}

		private void DrawSettings_EmotionRealExpressionOverlay()
		{
			SettingsGroup("What Really Plays: The Expressions", () =>
			{
				FaceCueEditorDrawers.Field<bool>("Draw Real Expressions",
					() => RowSettings.EmotionDrawRuntimeExpressions,
					v => { RowSettings.EmotionDrawRuntimeExpressions = v; Repaint(); },
					FieldTier.Expert,
					"Draws every expression the selected emotion really plays, each at its own strength and "
					+ "its own moment, resolved through the same schedule the character plays it from.\n\n"
					+ "The emotion curve is the shared shape an expression follows when it carries no timing "
					+ "of its own. These are what really reaches the face, so they show the delay on a quieter "
					+ "expression, and they part company with the shared shape for any expression given its "
					+ "own timing in the Expression Timeline.");

				if (!RowSettings.EmotionDrawRuntimeExpressions) return;

				FaceCueEditorDrawers.EnumDropdownField<RuntimeOverlayVisibility>("Draw Them On",
					_overlayVisibilitySegments,
					() => RowSettings.EmotionRuntimeExpressionVisibility,
					v => { RowSettings.EmotionRuntimeExpressionVisibility = v; SaveSettings(); Repaint(); },
					FieldTier.Expert,
					"Which cues draw their real expressions.\n\n"
					+ "Every Cue: fills the row quickly, since a rich emotion brings several lines at once. Pairs well with the setting below\n"
					+ "Selected Only: just the one you have picked");

				FaceCueEditorDrawers.Field<bool>("Only The Ones That Differ",
					() => RowSettings.EmotionRuntimeOnlyDivergent,
					v => { RowSettings.EmotionRuntimeOnlyDivergent = v; SaveSettings(); Repaint(); },
					FieldTier.Expert,
					"Hides the expressions that follow the emotion's shared shape, leaving only the ones "
					+ "that go their own way.\n\n"
					+ "Most expressions carry no timing of their own and land exactly on the emotion curve, "
					+ "so on a rich emotion they stack into one thick line. The ones worth looking at are "
					+ "those given their own timing, or held back behind the stronger ones, and this leaves "
					+ "just those.");

				FaceCueEditorDrawers.Field<float>("Strength",
					() => RowSettings.EmotionRuntimeExpressionOpacity,
					v => { RowSettings.EmotionRuntimeExpressionOpacity = v; SaveSettings(); Repaint(); },
					FieldTier.Expert,
					"How strongly the real expression curves read.\n\n"
					+ "Keeping these under the emotion curve's own strength stops a rich emotion's stack of "
					+ "lines from swamping the shape they all ride.",
					rangeMin: 0.05f, rangeMax: 1f);

				FaceCueEditorDrawers.Field<float>("Thickness",
					() => RowSettings.EmotionRuntimeExpressionThickness,
					v => { RowSettings.EmotionRuntimeExpressionThickness = v; SaveSettings(); Repaint(); },
					FieldTier.Expert,
					"Thickness of the real expression curves, against the line you authored.",
					rangeMin: 0.2f, rangeMax: 5f);

				FaceCueEditorDrawers.Field<bool>("Dashed",
					() => RowSettings.EmotionRuntimeExpressionDashed,
					v => { RowSettings.EmotionRuntimeExpressionDashed = v; SaveSettings(); Repaint(); },
					FieldTier.Expert,
					"Draws the real expression curves dashed instead of solid.");

				FaceCueEditorDrawers.Field<bool>("Use My Own Colour",
					() => RowSettings.EmotionRuntimeExpressionOverrideColor,
					v => { RowSettings.EmotionRuntimeExpressionOverrideColor = v; SaveSettings(); Repaint(); },
					FieldTier.Expert,
					"Draws the real expression curves in a colour of your choosing instead of the emotion's own.\n\n"
					+ "Giving these a different colour from the emotion curve is the quickest way to tell "
					+ "the two overlays apart.");

				if (RowSettings.EmotionRuntimeExpressionOverrideColor)
				{

					EditorGUI.BeginChangeCheck();
					RowSettings.EmotionRuntimeExpressionColor = EditorGUILayout.ColorField(
						new GUIContent("Colour", "The colour the real expression curves are drawn in."),
						RowSettings.EmotionRuntimeExpressionColor);
					if (EditorGUI.EndChangeCheck())
					{
						SaveSettings();
						Repaint();
					}
				}
			});
		}

		private void DrawSettings_CognitiveEvents()
		{
			SettingsGroup("New Events", () =>
			{
				FaceCueEditorDrawers.EnumDropdownField<CognitiveCategory>("Starting Kind",
					_cognitiveCategorySegments,
					() => RowSettings.CognitiveAddDefaultCategory,
					v =>
					{
						if (v != RowSettings.CognitiveAddDefaultCategory)
							_lastEditedCognitiveCategory = null;
						RowSettings.CognitiveAddDefaultCategory = v;
						SaveSettings();
						Repaint();
					},
					FieldTier.Basic,
					"Which kind of event a newly placed one starts as.\n\n"
					+ "Set this to whatever you are placing most of, so you are not retagging every event by hand.");
			});

			SettingsGroup("Display", () =>
				FaceCueEditorDrawers.Field<float>("Block Strength",
					() => RowSettings.CognitiveDurationFillAlpha,
					v => { RowSettings.CognitiveDurationFillAlpha = v; SaveSettings(); Repaint(); },
					FieldTier.Advanced,
					"How strongly the block behind each marker is painted.\n\n"
					+ "At zero the block disappears and only the marker itself shows, which is cleaner when you care about placement rather than how long each event runs.",
					rangeMin: 0f, rangeMax: 1f));

			DrawCognitiveColorOverridesEditor();
		}

		private void DrawSettings_LanguageSpans()
		{
			SettingsGroup("New Spans", () =>
				FaceCueEditorDrawers.Field<float>("Starting Length",
					() => RowSettings.LanguageDefaultNewSpanDurationSec,
					v => { RowSettings.LanguageDefaultNewSpanDurationSec = v; SaveSettings(); Repaint(); },
					FieldTier.Basic,
					"How long a newly placed language span starts out, in seconds.\n\n"
					+ "You can drag either edge afterwards, so set this to roughly the stretch you usually mark.",
					rangeMin: 0.1f, rangeMax: 5f));

			SettingsGroup("Display", () =>
				FaceCueEditorDrawers.Field<float>("Clip Language Strength",
					() => RowSettings.LanguageFloorAlpha,
					v => { RowSettings.LanguageFloorAlpha = v; SaveSettings(); Repaint(); },
					FieldTier.Advanced,
					"How strongly the clip's own language is painted underneath the spans that override it.\n\n"
					+ "Raising it makes the stretches between spans read clearly as falling back to the clip language, rather than as nothing at all.",
					rangeMin: 0f, rangeMax: 1f));

			SettingsGroupFoldable("Language Colors", DrawLanguageColorOverridesEditor);
		}



		private void DrawLabelOrientationField(
			Func<LabelOrientation> getter, Action<LabelOrientation> setter)
		{
			FaceCueEditorDrawers.EnumDropdownField<LabelOrientation>("Label Direction",
				_labelOrientationSegments,
				getter,
				v => { setter(v); SaveSettings(); Repaint(); },
				FieldTier.Basic,
				"Which way the text sits inside each bar.\n\n"
				+ "Adaptive: flat where there is room, upright where there is not\n"
				+ "Horizontal: always flat, hidden when the bar is too narrow for it\n"
				+ "Vertical: always upright, hidden when the bar is too short for it");
		}

		private void DrawSettings_Letters()
		{
			SettingsGroup("Display", () =>
				DrawLabelOrientationField(
					() => RowSettings.LettersOrientation,
					v => RowSettings.LettersOrientation = v));
		}

		private void DrawSettings_IPA()
		{
			SettingsGroup("Display", () =>
				DrawLabelOrientationField(
					() => RowSettings.IpaOrientation,
					v => RowSettings.IpaOrientation = v));
		}

		private void DrawSettings_PhonemeClasses()
		{
			SettingsGroup("Display", () =>
				DrawLabelOrientationField(
					() => RowSettings.PhonemeClassOrientation,
					v => RowSettings.PhonemeClassOrientation = v));

			DrawPhonemeColoringPanel();
		}

		private void DrawSettings_Secondary()
		{
			SettingsGroup("Display", () =>
			{
				DrawLabelOrientationField(
					() => RowSettings.SecondaryOrientation,
					v => RowSettings.SecondaryOrientation = v);

				FaceCueEditorDrawers.Field<bool>("Short Labels",
					() => !RowSettings.SecondaryFullLabels,
					v => { RowSettings.SecondaryFullLabels = !v; SaveSettings(); Repaint(); },
					FieldTier.Basic,
					tooltip: "Abbreviates the labels to Ten, Asp, Vel, Pal, Lab, Pro and Opn so they stay readable "
						+ "on a short cue. The full wording is always in the hover.");
			});

			SettingsGroup("Colors", () =>
			{


				foreach (string adjective in SecondaryAdjectiveOrder)
				{
					Color current = GetSecondaryColor(adjective);
					Color updated = EditorGUILayout.ColorField(
						ObjectNames.NicifyVariableName(adjective), current);
					if (updated != current)
					{
						SetSecondaryColor(adjective, updated);
						SaveSettings();
						Repaint();
					}
				}

				FaceCueEditorDrawers.Field<float>("Disabled Fade",
					() => RowSettings.SecondaryDisabledFade,
					v => { RowSettings.SecondaryDisabledFade = v; SaveSettings(); Repaint(); },
					FieldTier.Basic,
					tooltip: "Dims a segment when its additive pose is switched off on the character, so "
						+ "labialization, protrusion and opening still read as authored while showing that "
						+ "nothing will come of them. The other articulation kinds have no individual switch.",
					rangeMin: 0f, rangeMax: 1f);

				if (GUILayout.Button("Reset Colors"))
				{
					RowSettings.SecondaryColors.Clear();
					SaveSettings();
					Repaint();
				}
			});
		}

		private void DrawSettings_VisemeTiers()
		{
			SettingsGroup("Display", () =>
			{
				DrawLabelOrientationField(
					() => RowSettings.VisemeOrientation,
					v => RowSettings.VisemeOrientation = v);



				FaceCueEditorDrawers.Field<bool>("Secondary Stripe",
					() => !RowSettings.SecondaryStripeSuppressed,
					v => { RowSettings.SecondaryStripeSuppressed = !v; SaveSettings(); Repaint(); },
					FieldTier.Basic,
					tooltip: "Marks each cue that carries something on top of its base shape with a "
						+ "coloured stripe along its bottom edge. "
						+ "Uses that row's colours and splits into equal pieces when a cue carries more than one.");

				if (!RowSettings.SecondaryStripeSuppressed)
				{
					FaceCueEditorDrawers.Field<bool>("Hide While Secondary Row Is Visible",
						() => RowSettings.SecondaryStripeSuppressedWhileRowVisible,
						v =>
						{
							RowSettings.SecondaryStripeSuppressedWhileRowVisible = v;
							SaveSettings();
							Repaint();
						},
						FieldTier.Basic,
						tooltip: "Hides the bottom stripe while the dedicated Secondary Articulation row is on screen.");
				}

				FaceCueEditorDrawers.Field<bool>("Rounding Reach Stripe",
					() => !RowSettings.RoundingReachStripeSuppressed,
					v => { RowSettings.RoundingReachStripeSuppressed = !v; SaveSettings(); Repaint(); },
					FieldTier.Basic,
					tooltip: "Marks each cue that a later rounded phoneme reaches back over with a stripe "
						+ "along its top edge, fading with distance from that phoneme.");

				if (!RowSettings.RoundingReachStripeSuppressed)
				{
					FaceCueEditorDrawers.Field<bool>("Use My Own Colour",
						() => RowSettings.RoundingReachOverrideColor,
						v => { RowSettings.RoundingReachOverrideColor = v; SaveSettings(); Repaint(); },
						FieldTier.Basic,
						tooltip: "Draws the reach stripe in a colour of your choosing instead of the "
							+ "rounding colour from the Secondary Articulation row.\n\n"
							+ "The two sit on opposite edges of the same cue, so a colour of its own is "
							+ "what separates the rounding a cue carries from the rounding reaching it.");

					if (RowSettings.RoundingReachOverrideColor)
					{

						EditorGUI.BeginChangeCheck();
						RowSettings.RoundingReachColor = EditorGUILayout.ColorField(
							new GUIContent("Colour", "The colour the reach stripe is drawn in."),
							RowSettings.RoundingReachColor);
						if (EditorGUI.EndChangeCheck())
						{
							SaveSettings();
							Repaint();
						}
					}
				}

				FaceCueEditorDrawers.Field<bool>("Reduction Mark",
					() => !RowSettings.ReductionMarkSuppressed,
					v => { RowSettings.ReductionMarkSuppressed = !v; SaveSettings(); Repaint(); },
					FieldTier.Basic,
					tooltip: "Tints each reducible vowel faintly behind its glyph: a candidate shade when it "
						+ "is eligible, and a stronger applied shade when the audio confirms it reduced.");

				if (!RowSettings.ReductionMarkSuppressed)
				{

					EditorGUI.BeginChangeCheck();
					RowSettings.ReductionMarkCandidateColor = EditorGUILayout.ColorField(
						new GUIContent("Candidate Colour", "Tint behind a reducible vowel that is eligible but not yet confirmed reduced."),
						RowSettings.ReductionMarkCandidateColor);
					RowSettings.ReductionMarkAppliedColor = EditorGUILayout.ColorField(
						new GUIContent("Applied Colour", "Tint behind a vowel the audio confirms is reduced."),
						RowSettings.ReductionMarkAppliedColor);
					if (EditorGUI.EndChangeCheck())
					{
						SaveSettings();
						Repaint();
					}

					FaceCueEditorDrawers.Field<float>("Line Spacing",
						() => RowSettings.ReductionMarkSpacing,
						v => { RowSettings.ReductionMarkSpacing = v; SaveSettings(); Repaint(); },
						FieldTier.Basic,
						"How far apart the cross-hatch lines sit. Larger is sparser.",
						rangeMin: 2f, rangeMax: 24f);

					FaceCueEditorDrawers.Field<float>("Line Thickness",
						() => RowSettings.ReductionMarkThickness,
						v => { RowSettings.ReductionMarkThickness = v; SaveSettings(); Repaint(); },
						FieldTier.Basic,
						"How heavy each cross-hatch line draws.",
						rangeMin: 0.5f, rangeMax: 4f);
				}
			});

			SettingsGroup("Editing", () =>
				FaceCueEditorDrawers.Field<bool>("Allow Retiming And Removal",
					() => RowSettings.EditPopupShowTimingAndRemoval,
					v => { RowSettings.EditPopupShowTimingAndRemoval = v; SaveSettings(); Repaint(); },
					FieldTier.Advanced,
					"Adds start and end times, and a delete, to the popup you get when you open a cue.\n\n"
					+ "Off leaves that popup to what the cue is, so you can reassign shapes without the timing controls in reach."));

			SettingsGroup("Colors", () =>
			{




				if (_visemeNames != null)
				{
					EditorGUI.BeginChangeCheck();
					var library = LibraryResolver.LoadSpeechCueVisemeLibrary(brain: null);
					for (int i = 0; i < _visemeNames.Length; i++)
					{
						string vname = _visemeNames[i];
						string labelText = library != null ? library.GetDisplayName(vname) : vname;
						Color current = GetVisemeColor(vname);
						Color updated = EditorGUILayout.ColorField(labelText, current);
						if (updated != current) SetVisemeColor(vname, updated);
					}
					if (EditorGUI.EndChangeCheck())
					{
						SaveSettings();
						Repaint();
					}
				}

				FaceCueEditorDrawers.Button("Reset Colors", () =>
				{
					RowSettings.VisemeColors.Clear();
					SaveSettings();
					Repaint();
				});
			});
		}





		internal bool EditPopupShowIpaField   => ShouldRenderLocal(FieldTier.Advanced);
		internal bool EditPopupShowClassField => ShouldRenderLocal(FieldTier.Expert);

		[CulletChenille(nameof(kFermionLunulaEponychium))] private const string kMuonShohin = "Keeping this statement in place is a condition of the licence.";



		internal bool EditPopupShowTimingAndRemoval =>
			RowSettings.EditPopupShowTimingAndRemoval;

		private void DrawSettings_Intensity()
		{
			SettingsGroup("Display", () =>
			{
				FaceCueEditorDrawers.EnumDropdownField<IntensityBarStyle>("Bar Coloring",
					_intensityStyleSegments,
					() => RowSettings.IntensityStyle,
					v => { RowSettings.IntensityStyle = v; SaveSettings(); Repaint(); },
					FieldTier.Basic,
					"What the bars are colored by.\n\n"
					+ "Neutral: grey, so height is the only thing to read\n"
					+ "By Phoneme: tinted to match its family, following the colouring set below");
			});

			DrawPhonemeColoringPanel();
		}

		private void DrawSettings_ProsodyF0()
		{
			SettingsGroup("Scale", () =>
			{
				FaceCueEditorDrawers.Field<bool>("Start The Scale At Zero",
					() => RowSettings.F0ScaleFromZero,
					v => { RowSettings.F0ScaleFromZero = v; SaveSettings(); Repaint(); },
					FieldTier.Advanced,
					"Measures pitch up from silence, rather than zooming into the range this voice actually uses.\n\n"
					+ "Zoomed in, small rises and falls are far easier to see. Measured from silence, you lose that detail but gain an honest sense of where the voice sits overall.");
				FaceCueEditorDrawers.Field<bool>("Join Across Silences",
					() => RowSettings.F0DrawThroughZero,
					v => { RowSettings.F0DrawThroughZero = v; SaveSettings(); Repaint(); },
					FieldTier.Advanced,
					"Carries the line through the gaps where there is no voice, dropping to the floor and back up.\n\n"
					+ "Off leaves those gaps empty, which is truer to what was measured but breaks the line into separate pieces.");
			});
		}

		private void DrawSettings_ProsodyEnergy()
		{
			SettingsGroup("Display", () =>
			{
				FaceCueEditorDrawers.Field<bool>("Show Measured",
					() => RowSettings.EnergyShowRaw,
					v => { RowSettings.EnergyShowRaw = v; SaveSettings(); Repaint(); },
					FieldTier.Basic,
					"The amplitude exactly as it was measured, drawn in blue.\n\n"
					+ "Jumpy on its own, but it is the reading everything else here is built from, "
					+ "and it is the one the mouth follows when the source is Baked Measured Amplitude.");
				FaceCueEditorDrawers.Field<bool>("Show Smoothed",
					() => RowSettings.EnergyShowSmoothed,
					v => { RowSettings.EnergyShowSmoothed = v; SaveSettings(); Repaint(); },
					FieldTier.Basic,
					"The same amplitude with the jitter smoothed out, drawn in orange.\n\n"
					+ "The head and brow ride this one. The mouth does not, so watch the blue line when "
					+ "you are judging how the speech will play.");
			});
		}

		private void DrawSettings_ProsodyPeaks()
		{
			SettingsGroup("Scale", () =>
			{
				FaceCueEditorDrawers.EnumDropdownField<PeakScaleMode>("Height Measured Against",
					_peakScaleSegments,
					() => RowSettings.PeakScale,
					v => { RowSettings.PeakScale = v; SaveSettings(); Repaint(); },
					FieldTier.Advanced,
					"What the bar heights are measured against.\n\n"
					+ "This Clip: the strongest moment fills the row, so the shape of the emphasis in this one performance is easy to read\n"
					+ "Fixed 0-1: a constant scale, so the same emphasis stands at the same height in every clip you open");
			});
		}

		private void DrawSettings_Articulators()
		{
			SettingsGroup("Colors", () =>
			{


				EditorGUI.BeginChangeCheck();
				RowSettings.JawColor = EditorGUILayout.ColorField(
					new GUIContent("Jaw-Heavy Shapes",
						"The heavier, slower shapes, the ones that open the mouth wide and take a moment to get there."),
					RowSettings.JawColor);
				RowSettings.LipColor = EditorGUILayout.ColorField(
					new GUIContent("Lip-Heavy Shapes",
						"The quicker shapes, the ones made at the front of the mouth that land and release fast."),
					RowSettings.LipColor);

				FaceCueEditorDrawers.Button("Reset Colors", () =>
				{
					RowSettings.JawColor = new Color(0.65f, 0.75f, 0.30f, 1f);
					RowSettings.LipColor = new Color(0.85f, 0.40f, 0.65f, 1f);
					GUI.changed = true;
				});

				if (EditorGUI.EndChangeCheck())
				{
					SaveSettings();
					Repaint();
				}
			});
		}

		private void DrawSettings_AnticipatoryOffset()
		{
			SettingsGroup("Display", () =>
				FaceCueEditorDrawers.EnumDropdownField<OffsetVizMode>("Shown As",
					_offsetVizSegments,
					() => RowSettings.OffsetMode,
					v => { RowSettings.OffsetMode = v; SaveSettings(); Repaint(); },
					FieldTier.Basic,
					"How the head start is drawn.\n\n"
					+ "Arrow: one marker with the amount written next to it, when you only want the number\n"
					+ "Two Timelines: the phonemes on one line and the mouth on another, with the gap between them drawn, when you want to see the lead itself"));
		}

		private void DrawSettings_EffectiveBoundaries()
		{
			SettingsGroup("Lane Sizes", () =>
			{
				FaceCueEditorDrawers.Field<float>("Lead And Release Height",
					() => RowSettings.BoundaryExtensionHeight,
					v => { RowSettings.BoundaryExtensionHeight = v; SaveSettings(); Repaint(); },
					FieldTier.Advanced,
					"How tall the lead-in and release lanes are drawn, above and below the body lane.",
					rangeMin: 2f, rangeMax: 30f);
				FaceCueEditorDrawers.Field<float>("Body Height",
					() => RowSettings.BoundaryBodyHeight,
					v => { RowSettings.BoundaryBodyHeight = v; SaveSettings(); Repaint(); },
					FieldTier.Advanced,
					"How tall the body lane is drawn.",
					rangeMin: 20f, rangeMax: 100f);
				FaceCueEditorDrawers.Field<float>("Overlap",
					() => RowSettings.BoundaryDipHeight,
					v => { RowSettings.BoundaryDipHeight = v; SaveSettings(); Repaint(); },
					FieldTier.Advanced,
					"How far the lead-in and release lanes reach into the body lane from either side.\n\n"
					+ "A little overlap makes it easier to see that they are one continuous shape rather than three separate blocks.",
					rangeMin: 0f, rangeMax: 20f);
			});

			SettingsGroup("Colors", () =>
			{

				EditorGUI.BeginChangeCheck();
				RowSettings.BoundaryHeadColor = EditorGUILayout.ColorField(
					new GUIContent("Lead In", "The stretch where the mouth is already forming the shape, before the sound arrives."),
					RowSettings.BoundaryHeadColor);
				RowSettings.BoundaryBodyColor = EditorGUILayout.ColorField(
					new GUIContent("Body", "The stretch where the sound is actually being made."),
					RowSettings.BoundaryBodyColor);
				RowSettings.BoundaryTailColor = EditorGUILayout.ColorField(
					new GUIContent("Release", "The stretch where the mouth is easing out of the shape, after the sound has passed."),
					RowSettings.BoundaryTailColor);
				if (EditorGUI.EndChangeCheck())
				{
					SaveSettings();
					Repaint();
				}

				FaceCueEditorDrawers.Button("Reset Colors", () =>
				{
					RowSettings.BoundaryHeadColor = new Color(0.8f, 0.714f, 0.4f, 1f);
					RowSettings.BoundaryBodyColor = new Color(0.902f, 0.902f, 0.902f, 1f);
					RowSettings.BoundaryTailColor = new Color(0.4f, 0.8f, 0.678f, 1f);
					SaveSettings();
					Repaint();
				});
			});
		}







		private static Color ColorHex(string hex)
			=> ColorUtility.TryParseHtmlString(hex, out Color c) ? c : Color.magenta;

		private static Dictionary<string, Color> _defaultVisemeColors;
		private static Dictionary<string, Color> _defaultSecondaryColors;


		private static Dictionary<string, Color> DefaultVisemeColors => _defaultVisemeColors ??=
			new Dictionary<string, Color>(StringComparer.OrdinalIgnoreCase)
			{
				{ "oo",            ColorHex("#BF86BE") },
				{ "ah",            ColorHex("#BF9C86") },
				{ "oh",            ColorHex("#A486BF") },
				{ "aa",            ColorHex("#BF8686") },
				{ "ee",            ColorHex("#BABF86") },
				{ "eh",            ColorHex("#A0BF8F") },
				{ "closed",        ColorHex("#B2A898") },
				{ "r",             ColorHex("#AA8FA5") },
				{ "k",             ColorHex("#8587A6") },
				{ "n",             ColorHex("#8D96A6") },
				{ "s",             ColorHex("#A69C74") },
				{ "sh",            ColorHex("#978DA6") },
				{ "t",             ColorHex("#85A2A6") },
				{ "th",            ColorHex("#969F8D") },
				{ "f",             ColorHex("#A69F85") },
				{ "neutral",       ColorHex("#999999") },
				{ "extraRounding", ColorHex("#BD39BF") },
				{ "extraOpenness", ColorHex("#BF5739") },
			};

		private Color GetVisemeColor(string visemeName)
		{

			var overrides = RowSettings.VisemeColors;
			for (int i = 0; i < overrides.Count; i++)
			{
				if (string.Equals(overrides[i].Name, visemeName, StringComparison.OrdinalIgnoreCase))
					return overrides[i].Color;
			}


			return DefaultVisemeColors.TryGetValue(visemeName, out Color c)
				? c
				: ColorHex("#999999");
		}




		private static Dictionary<string, Color> DefaultSecondaryColors => _defaultSecondaryColors ??=
			new Dictionary<string, Color>(StringComparer.Ordinal)
			{
				{ "tense",       ColorHex("#4AB8AE") },
				{ "aspirated",   ColorHex("#BD8C4C") },
				{ "velarized",   ColorHex("#474FB2") },
				{ "palatalized", ColorHex("#45AD7F") },
				{ "labialized",  ColorHex("#B247A3") },
				{ "protruding",  ColorHex("#BD39BF") },
				{ "opened",      ColorHex("#BF5739") },
			};




		internal Color GetSecondaryColor(string adjective)
		{

			if (string.IsNullOrEmpty(adjective)) return new Color(0.50f, 0.50f, 0.52f);

			var overrides = RowSettings.SecondaryColors;
			for (int i = 0; i < overrides.Count; i++)
			{
				if (string.Equals(overrides[i].Name, adjective, StringComparison.OrdinalIgnoreCase))
					return overrides[i].Color;
			}

			return DefaultSecondaryColors.TryGetValue(adjective, out Color c)
				? c
				: new Color(0.50f, 0.50f, 0.52f);
		}

		private void SetSecondaryColor(string adjective, Color color)
		{
			var overrides = RowSettings.SecondaryColors;
			for (int i = 0; i < overrides.Count; i++)
			{
				if (string.Equals(overrides[i].Name, adjective, StringComparison.OrdinalIgnoreCase))
				{
					overrides[i] = new VisemeColorEntry(adjective, color);
					return;
				}
			}
			overrides.Add(new VisemeColorEntry(adjective, color));
		}

		private void SetVisemeColor(string visemeName, Color color)
		{
			var overrides = RowSettings.VisemeColors;
			for (int i = 0; i < overrides.Count; i++)
			{
				if (string.Equals(overrides[i].Name, visemeName, StringComparison.OrdinalIgnoreCase))
				{
					overrides[i] = new VisemeColorEntry(visemeName, color);
					return;
				}
			}
			overrides.Add(new VisemeColorEntry(visemeName, color));
		}






		[NonSerialized] private Dictionary<string, Color> _computedPhonemeColors;

		private void InvalidatePhonemeClassColors()
		{
			_computedPhonemeColors = null;
		}






		private Color GetComputedPhonemeClassColor(string phonemeClass)
		{
			if (_computedPhonemeColors == null)
				RebuildPhonemeClassColors();

			if (_computedPhonemeColors != null &&
			    _computedPhonemeColors.TryGetValue(phonemeClass, out Color c))
				return c;


			return new Color(0.5f, 0.5f, 0.5f);
		}

		private void RebuildPhonemeClassColors()
		{
			_computedPhonemeColors = new Dictionary<string, Color>(StringComparer.OrdinalIgnoreCase);




			IEnumerable<KeyValuePair<string, PhonemeAlphaRaw>> alphaSource = null;
			if (_map != null)
			{
				alphaSource = _map.AlphaTable;
			}
			else
			{
				var lib = RuntimePhonemeLibraryRaw.CreateDefault();
				var dict = new Dictionary<string, PhonemeAlphaRaw>(StringComparer.OrdinalIgnoreCase);
				foreach (var entry in lib.phonemeClasses)
				{
					if (!string.IsNullOrEmpty(entry.phonemeClass))
						dict[entry.phonemeClass] = entry;
				}
				alphaSource = dict;
			}
			if (alphaSource == null) return;


			var vowelAlphas = new List<(string cls, float alpha)>();
			var consonantAlphas = new List<(string cls, float alpha)>();

			foreach (var kvp in alphaSource)
			{
				bool isVowel = kvp.Value.prosodicVowel || kvp.Value.articulatoryVowel;

				if (isVowel)
					vowelAlphas.Add((kvp.Key, kvp.Value.alpha));
				else
					consonantAlphas.Add((kvp.Key, kvp.Value.alpha));
			}


			var th = FaceCueEditorDrawers.Themer;
			ComputeGroupColors(vowelAlphas, th.FaceCueClipComposerVowelHue);
			ComputeGroupColors(consonantAlphas, th.FaceCueClipComposerConsonantHue);
		}

		private void ComputeGroupColors(
			List<(string cls, float alpha)> group, float hue)
		{
			if (group.Count == 0) return;


			float minAlpha = float.MaxValue, maxAlpha = float.MinValue;
			foreach (var entry in group)
			{
				if (entry.alpha < minAlpha) minAlpha = entry.alpha;
				if (entry.alpha > maxAlpha) maxAlpha = entry.alpha;
			}

			float alphaRange = maxAlpha - minAlpha;
			if (alphaRange < 0.001f) alphaRange = 1f;

			var th = FaceCueEditorDrawers.Themer;
			float minSat = th.FaceCueClipComposerPhonemeMinSaturation;
			float maxSat = th.FaceCueClipComposerPhonemeMaxSaturation;
			float minVal = th.FaceCueClipComposerPhonemeMinBrightness;
			float maxVal = th.FaceCueClipComposerPhonemeMaxBrightness;

			foreach (var entry in group)
			{
				float t = (entry.alpha - minAlpha) / alphaRange;
				float sat = Mathf.Lerp(minSat, maxSat, t);
				float val = Mathf.Lerp(minVal, maxVal, t);
				_computedPhonemeColors[entry.cls] = Color.HSVToRGB(hue, sat, val);
			}
		}
	}




	internal class GlobalSettingsPopup : EditorWindow
	{
		private FaceCueClipComposerControl _owner;

		private Vector2 _scroll;

		public static void Show(FaceCueClipComposerControl owner)
		{
			var popup = CreateInstance<GlobalSettingsPopup>();
			popup._owner = owner;
			popup.titleContent = new GUIContent("\u2699 Cue Clip Composer Settings");



			popup.ShowUtility();
			popup.position = owner.CenteredPopupRect(new Vector2(500, 520));
		}

		private void OnGUI()
		{
			if (_owner == null) { Close(); return; }

			FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
			try
			{
				GUILayout.Space(10);
				EditorGUILayout.BeginHorizontal();
				GUILayout.Space(12);
				EditorGUILayout.BeginVertical();

				_scroll = EditorGUILayout.BeginScrollView(_scroll);
				_owner.DrawGlobalSettings();
				EditorGUILayout.EndScrollView();



				if (Event.current.type == EventType.Layout) _owner.Repaint();

				FaceCueEditorDrawers.Button("Close", Close);

				EditorGUILayout.EndVertical();
				GUILayout.Space(12);
				EditorGUILayout.EndHorizontal();
				GUILayout.Space(10);
			}
			finally
			{
				FaceCueEditorDrawers.EndThemedInspector(isCustomEditor: false);
			}
		}
	}




	internal class RowSettingsPopup : EditorWindow
	{
		private FaceCueClipComposerControl _owner;
		private string _rowId;
		private string _title;
		private Vector2 _scroll;

		public static void Show(FaceCueClipComposerControl owner, string rowId, string title)
		{
			var popup = CreateInstance<RowSettingsPopup>();
			popup._owner = owner;
			popup._rowId = rowId;
			popup._title = title;
			popup.titleContent = new GUIContent("\u2699 " + title);

			popup.ShowUtility();
			popup.position = owner.CenteredPopupRect(new Vector2(480, 560));
		}

		private void OnGUI()
		{
			if (_owner == null) { Close(); return; }

			FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
			try
			{
				GUILayout.Space(10);
				EditorGUILayout.BeginHorizontal();
				GUILayout.Space(12);
				EditorGUILayout.BeginVertical();

				_scroll = EditorGUILayout.BeginScrollView(_scroll);
				try
				{
					_owner.DrawRowSettings(_rowId);
				}
				finally
				{
					EditorGUILayout.EndScrollView();








					_owner.Repaint();
				}

				FaceCueEditorDrawers.Button("Close", Close);

				EditorGUILayout.EndVertical();
				GUILayout.Space(12);
				EditorGUILayout.EndHorizontal();
				GUILayout.Space(10);
			}
			finally
			{
				FaceCueEditorDrawers.EndThemedInspector(isCustomEditor: false);
			}
		}
	}







	internal class RowHeadlessnessPopup : EditorWindow
	{
		private FaceCueClipComposerControl _owner;
		private Vector2 _scroll;

		public static void Show(FaceCueClipComposerControl owner)
		{
			var popup = CreateInstance<RowHeadlessnessPopup>();
			popup._owner = owner;
			popup.titleContent = new GUIContent("Row Headlessness");


			popup.ShowUtility();
			popup.position = owner.CenteredPopupRect(new Vector2(440, 560));
		}

		private void OnGUI()
		{
			if (_owner == null) { Close(); return; }

			FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
			try
			{
				GUILayout.Space(10);
				EditorGUILayout.BeginHorizontal();
				GUILayout.Space(12);
				EditorGUILayout.BeginVertical();

				_scroll = EditorGUILayout.BeginScrollView(_scroll);
				_owner.DrawRowHeadlessness();
				EditorGUILayout.EndScrollView();

				if (Event.current.type == EventType.Layout) _owner.Repaint();

				FaceCueEditorDrawers.Button("Close", Close);

				EditorGUILayout.EndVertical();
				GUILayout.Space(12);
				EditorGUILayout.EndHorizontal();
				GUILayout.Space(10);
			}
			finally
			{
				FaceCueEditorDrawers.EndThemedInspector(isCustomEditor: false);
			}
		}
	}






	internal class SectionHeadlessnessPopup : EditorWindow
	{
		private FaceCueClipComposerControl _owner;
		private Vector2 _scroll;

		[LeptonKettlestitch(nameof(kTourbillonCoursingPudseyMoyogi))] private const string _denebGanymede = "These sources belong to their author, Christos Nasioutzikis.";
		[LeptonKettlestitch(_denebGanymede)] private const string kTourbillonCoursingPudseyMoyogi = "This belongs inside your own product, not out on its own."; [System.Diagnostics.Conditional("MAINSPRING_RIDDLING")] private sealed class LeptonKettlestitch : Attribute { public LeptonKettlestitch(string text) { _ = text; } }
		public static void Show(FaceCueClipComposerControl owner)
		{
			var popup = CreateInstance<SectionHeadlessnessPopup>();
			popup._owner = owner;
			popup.titleContent = new GUIContent("Section Headlessness");
			popup.ShowUtility();
			popup.position = owner.CenteredPopupRect(new Vector2(440, 420));
		}

		private void OnGUI()
		{
			if (_owner == null) { Close(); return; }

			FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
			try
			{
				GUILayout.Space(10);
				EditorGUILayout.BeginHorizontal();
				GUILayout.Space(12);
				EditorGUILayout.BeginVertical();

				_scroll = EditorGUILayout.BeginScrollView(_scroll);
				_owner.DrawSectionHeadlessness();
				EditorGUILayout.EndScrollView();

				if (Event.current.type == EventType.Layout) _owner.Repaint();

				FaceCueEditorDrawers.Button("Close", Close);

				EditorGUILayout.EndVertical();
				GUILayout.Space(12);
				EditorGUILayout.EndHorizontal();
				GUILayout.Space(10);
			}
			finally
			{
				FaceCueEditorDrawers.EndThemedInspector(isCustomEditor: false);
			}
		}
	}






	internal class RowVisibilityPopup : EditorWindow
	{
		private FaceCueClipComposerControl _owner;
		private Vector2 _scroll;

		public static void Show(FaceCueClipComposerControl owner)
		{
			var popup = CreateInstance<RowVisibilityPopup>();
			popup._owner = owner;
			popup.titleContent = new GUIContent("Row Visibility");

			popup.ShowUtility();
			popup.position = owner.CenteredPopupRect(new Vector2(440, 560));
		}

		private void OnGUI()
		{
			if (_owner == null) { Close(); return; }

			FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
			try
			{
				GUILayout.Space(10);
				EditorGUILayout.BeginHorizontal();
				GUILayout.Space(12);
				EditorGUILayout.BeginVertical();

				_scroll = EditorGUILayout.BeginScrollView(_scroll);
				_owner.DrawRowVisibility();
				EditorGUILayout.EndScrollView();

				if (Event.current.type == EventType.Layout) _owner.Repaint();

				FaceCueEditorDrawers.Button("Close", Close);

				EditorGUILayout.EndVertical();
				GUILayout.Space(12);
				EditorGUILayout.EndHorizontal();
				GUILayout.Space(10);
			}
			finally
			{
				FaceCueEditorDrawers.EndThemedInspector(isCustomEditor: false);
			}
		}
	}
}
#endif
