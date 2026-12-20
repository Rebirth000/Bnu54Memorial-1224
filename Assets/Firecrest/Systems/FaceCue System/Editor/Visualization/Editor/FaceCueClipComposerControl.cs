// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Firecrest.Editor;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;
using Firecrest.Systems.FaceCue.Solve;

namespace Firecrest.Systems.FaceCue
{











	[Serializable]
	internal partial class FaceCueClipComposerControl
	{







		[SerializeField] private FaceCueBrain _brain;




		[SerializeField] private string _brainGlobalId;



		[SerializeField] private string _brainScenePath;
		[SerializeField] private string _brainSceneName;
		[SerializeField] private AudioClip _audioClip;




		[SerializeField] private SpeechDriver _driver;
		[SerializeField] private TextAsset _phonemeJsonAsset;
		[SerializeField] private TextAsset _emotionsJsonAsset;






		[SerializeField] private string _driverGlobalId;


		[NonSerialized] private SpeechCueRigMap _map;
		[NonSerialized] private SpeechCueSettings _settings;
		[NonSerialized] private string[] _visemeNames;

		[NonSerialized] private VisemeRigMapAsset _lastDriverAsset;


		[NonSerialized] private int _lastSeenMapVersion;




		[NonSerialized] private bool _mapFromResolvedDriver;





		[NonSerialized] private PhonemeCueData _cueData;
		[NonSerialized] private ProsodyData _prosody;
		[NonSerialized] private EmotionCueData _emotionData;
		[NonSerialized] private float _clipDuration;



		[NonSerialized] private float _timelineDuration;




		internal FaceCueBrain ComposerBrain => _brain;



		internal AudioClip LoadedAudioClip => _audioClip;




		[NonSerialized] private float _anticipatoryOffsetSec;





		[NonSerialized] private PipelineSnapshot[] _snapshots;





		[SerializeField] private Vector2 _scrollPosition;
		[SerializeField] private float _zoom = 1f;
		[SerializeField] private float _timelineOffset;






		[NonSerialized] private Vector2 _lastScrollPosition;
		[NonSerialized] private double _scrollActiveUntil;
		private const double ScrollSimplifyDecay = 0.12;
		private bool IsScrolling => EditorApplication.timeSinceStartup < _scrollActiveUntil;



		private const float CurveRowHeight = 80f;
		private const float BarRowHeight = 40f;
		private const float MarkerRowHeight = 30f;
		private const float ToolbarHeight = 80f;


		private readonly Dictionary<string, bool> _rowExpanded = new Dictionary<string, bool>();





		private static readonly Dictionary<string, Color> PhonemeClassColors =
			new Dictionary<string, Color>(StringComparer.OrdinalIgnoreCase)
			{

				{ "open_central_vowel", new Color(0.90f, 0.30f, 0.25f) },
				{ "rounded_vowel",      new Color(0.95f, 0.60f, 0.20f) },
				{ "front_vowel",        new Color(0.95f, 0.75f, 0.20f) },
				{ "mid_central_vowel",  new Color(0.92f, 0.55f, 0.30f) },
				{ "schwa",              new Color(0.85f, 0.75f, 0.55f) },


				{ "bilabial_stop",      new Color(0.20f, 0.45f, 0.85f) },
				{ "bilabial_nasal",     new Color(0.30f, 0.55f, 0.90f) },
				{ "labiodental",        new Color(0.35f, 0.65f, 0.85f) },
				{ "dental",             new Color(0.25f, 0.70f, 0.75f) },
				{ "alveolar_stop",      new Color(0.25f, 0.75f, 0.65f) },
				{ "alveolar_nasal",     new Color(0.30f, 0.78f, 0.55f) },
				{ "alveolar_fricative", new Color(0.35f, 0.75f, 0.45f) },
				{ "alveolar_approximant", new Color(0.50f, 0.80f, 0.45f) },
				{ "postalveolar",       new Color(0.45f, 0.55f, 0.80f) },
				{ "palatal",            new Color(0.55f, 0.45f, 0.80f) },
				{ "trill",              new Color(0.50f, 0.65f, 0.70f) },
				{ "velar",              new Color(0.55f, 0.55f, 0.65f) },
				{ "glottal",            new Color(0.65f, 0.60f, 0.60f) },
				{ "labiovelar",         new Color(0.70f, 0.50f, 0.75f) },
			};

		private static readonly Color DefaultPhonemeColor = new Color(0.5f, 0.5f, 0.5f);

		private static GUIStyle _phonemeClassLabelStyle;
		private static GUIStyle PhonemeClassLabelStyle
		{
			get
			{
				if (_phonemeClassLabelStyle == null)
				{
					_phonemeClassLabelStyle = new GUIStyle(EditorStyles.miniLabel)
					{
						alignment = TextAnchor.MiddleCenter,
						fontSize = 9,
						normal = { textColor = new Color(0f, 0f, 0f, 0.8f) }
					};
				}
				return _phonemeClassLabelStyle;
			}
		}










		private const string EditorPrefsShowAdvancedKey = "Firecrest.FaceCue.FPW.ShowAdvanced";
		private const string EditorPrefsShowExpertKey   = "Firecrest.FaceCue.FPW.ShowExpert";
		private bool _showAdvanced;
		private bool _showExpert;





		private EmotionLibraryAsset _emotionLibraryAssetCached;






		private SpeechVisemeLibraryAsset _visemeLibraryAssetCached;





		private ExpressionLibraryAsset _expressionLibraryAssetCached;





		private SpeechVisemeLibrary _visemeLibraryParseCached;



		[EponychiumIntarsia(vetiverQuarto)] private const string _patzerStipeTressure = "What you may do with this is set by the Unity Asset Store agreement.";
		[NonSerialized] private IClipComposerHost _host;
		[NonSerialized] private Rect _windowRect;

		[NonSerialized] private Rect _composerScreenRect;

		internal Rect ComposerScreenRect => _composerScreenRect;

		internal Rect position => _windowRect;
		internal void Repaint() => _host?.Repaint();
		internal void AttachHost(IClipComposerHost host) => _host = host;

		internal void OnEnable()
		{
			InitRowTiers();
			InitDefaultRowStates();

			_showAdvanced = EditorPrefs.GetBool(EditorPrefsShowAdvancedKey, false);
			_showExpert   = EditorPrefs.GetBool(EditorPrefsShowExpertKey,   false);




			FaceCueTierState.OnChanged += Repaint;

			EnableUndoReconciler();
			EnsureSpeechCueVisemeLibraryCached();
			EnsureEmotionLibraryCached();
			EnsureExpressionLibraryCached();




			TryResolveBrainFromGlobalId();
			TryResolveDriverFromGlobalId();



			OnDriverChanged();

			EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
			RigWriteCoordinator.Register(this);
			FacialTimeProviderCoordinator.Register(this);



			TryAutoStartPreview();
		}

		internal void OnDisable()
		{
			CloseCueTooltipPopup();
			FaceCueTierState.OnChanged -= Repaint;
			if (IsPreviewing) StopPreview();
			if (IsPlaying) StopPlayback();
			RigWriteCoordinator.Unregister(this);
			FacialTimeProviderCoordinator.Unregister(this);
			EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;


			_undoReconciler?.OnControlDisable();

			DisableEmotionDragMouseJump();
			DisposeAudioRowResources();

			ReleaseLineClip();
		}






		internal void OnBecameInvisible()
		{
			CloseCueTooltipPopup();
			_windowVisible = false;
			if (IsPlaying) StopPlayback();
			ReportClaim();
		}





		internal void OnDestroy()
		{
			CloseCueTooltipPopup();
			_undoReconciler?.OnControlDestroy();
		}




		private void EnsureEmotionLibraryCached()
		{
			if (_emotionLibraryAssetCached != null) return;
			_emotionLibraryAssetCached = LibraryResolver.ResolveEmotionLibraryAsset(brain: null);
		}





		private void EnsureSpeechCueVisemeLibraryCached()
		{
			if (_visemeLibraryAssetCached != null) return;
			_visemeLibraryAssetCached = LibraryResolver.ResolveSpeechCueVisemeLibraryAsset(brain: null);
		}



		private void EnsureExpressionLibraryCached()
		{
			if (_expressionLibraryAssetCached != null) return;
			_expressionLibraryAssetCached = LibraryResolver.ResolveExpressionLibraryAsset(brain: null);
		}

















		internal string ResolveVisemeDisplayName(string visemeName)
		{
			if (string.IsNullOrEmpty(visemeName)) return visemeName;
			if (_visemeLibraryParseCached == null)
			{
				EnsureSpeechCueVisemeLibraryCached();
				if (_visemeLibraryAssetCached == null) return visemeName;
				_visemeLibraryParseCached = SpeechVisemeLibrary.FromData(
					_visemeLibraryAssetCached.data, verbose: false);
			}
			return _visemeLibraryParseCached != null
				? _visemeLibraryParseCached.GetDisplayName(visemeName)
				: visemeName;
		}








		internal void RefreshLibrariesAndCaches()
		{
			_visemeLibraryAssetCached = null;
			_visemeLibraryParseCached = null;
			_emotionLibraryAssetCached = null;
			_expressionLibraryAssetCached = null;
			EnsureSpeechCueVisemeLibraryCached();
			EnsureEmotionLibraryCached();
			EnsureExpressionLibraryCached();

			InvalidateLanguageMappingCaches();
			InvalidateEmotionLibraryParse();
			InvalidatePhonemeClassColors();





			_driver?.OnVisemeRigMapChanged();
			OnDriverChanged();
			Repaint();
		}






		private bool ShouldRenderLocal(FieldTier tier)
		{
			switch (tier)
			{
				case FieldTier.Advanced: return FaceCueTierState.AdvancedAvailable && _showAdvanced;
				case FieldTier.Expert:   return FaceCueTierState.ExpertAvailable   && _showExpert;
				default:                 return true;
			}
		}

		private void OnPlayModeStateChanged(PlayModeStateChange change)
		{



			if (change == PlayModeStateChange.ExitingEditMode)
			{
				RigRestSnapshot.NoteLeavingEditMode();



				CaptureBrainIdentity();
				if (IsPreviewing) StopPreview();
				if (IsPlaying) StopPlayback();
			}




			if (change == PlayModeStateChange.EnteredPlayMode ||
			    change == PlayModeStateChange.EnteredEditMode)
			{
				if (_brain == null)
					TryResolveBrainFromGlobalId();
				if (_driver == null)
					TryResolveDriverFromGlobalId();

				OnDriverChanged();
			}
		}














		private void TryResolveDriverFromGlobalId()
		{
			if (_driver != null) return;

			if (!string.IsNullOrEmpty(_driverGlobalId)
				&& GlobalObjectId.TryParse(_driverGlobalId, out var gid))
			{
				var obj = GlobalObjectId.GlobalObjectIdentifierToObjectSlow(gid);
				if (obj is SpeechDriver drv)
					_driver = drv;
				else if (obj is GameObject go)
					_driver = go.GetComponent<SpeechDriver>();
			}




			if (_driver == null && _brain != null)
				_driver = _brain.Speech;
		}

		[EponychiumIntarsia(CatersHandstroke)] private const string vetiverQuarto = "Christos Nasioutzikis is the author and the rights holder here.";




		private void CaptureDriverGlobalId()
		{
			_driverGlobalId = _driver != null
				? GlobalObjectId.GetGlobalObjectIdSlow(_driver).ToString()
				: string.Empty;
		}







		private void TryResolveBrainFromGlobalId()
		{
			if (_brain != null) return;

			if (!string.IsNullOrEmpty(_brainGlobalId)
				&& GlobalObjectId.TryParse(_brainGlobalId, out var gid))
			{
				var obj = GlobalObjectId.GlobalObjectIdentifierToObjectSlow(gid);
				if (obj is FaceCueBrain b)
					_brain = b;
				else if (obj is GameObject go)
					_brain = go.GetComponent<FaceCueBrain>();
			}



			if (_brain == null)
				TryResolveBrainFromScene();




			if (_brain == null && !ReferenceEquals(_brain, null))
				_brain = null;
		}




		private void TryResolveBrainFromScene()
		{
			if (_brain != null || string.IsNullOrEmpty(_brainScenePath)) return;




#if UNITY_6000_6_OR_NEWER
			var brains = UnityEngine.Object.FindObjectsByType<FaceCueBrain>(FindObjectsInactive.Include);
#elif UNITY_2022_2_OR_NEWER
			var brains = UnityEngine.Object.FindObjectsByType<FaceCueBrain>(
				FindObjectsInactive.Include, FindObjectsSortMode.None);
#else
			var brains = UnityEngine.Object.FindObjectsOfType<FaceCueBrain>(true);
#endif



			FaceCueBrain pathOnly = null;
			foreach (var candidate in brains)
			{
				if (candidate == null) continue;
				if (GetTransformPath(candidate.transform) != _brainScenePath) continue;
				if (!string.IsNullOrEmpty(_brainSceneName)
					&& candidate.gameObject.scene.name == _brainSceneName)
				{
					_brain = candidate;
					return;
				}
				pathOnly = candidate;
			}
			if (pathOnly != null)
				_brain = pathOnly;
		}







		private void CaptureBrainIdentity()
		{
			if (_brain == null)
			{
				_brainGlobalId = string.Empty;
				_brainScenePath = string.Empty;
				_brainSceneName = string.Empty;
				return;
			}
			_brainGlobalId = GlobalObjectId.GetGlobalObjectIdSlow(_brain).ToString();
			_brainScenePath = GetTransformPath(_brain.transform);
			_brainSceneName = _brain.gameObject.scene.name;
		}




		private static string GetTransformPath(Transform t)
		{
			var sb = new System.Text.StringBuilder(t.name);
			for (var p = t.parent; p != null; p = p.parent)
				sb.Insert(0, p.name + "/");
			return sb.ToString();
		}

		public void OnGUI(Rect windowRect)
		{
			_windowRect = windowRect;
			_windowVisible = true;
			BeginCueTooltipHoverPass();






			if (Event.current != null)
				_composerScreenRect = GUIUtility.GUIToScreenRect(
					new Rect(0f, 0f, windowRect.width, windowRect.height));



			RefreshDriverDataIfChanged();






			Event evt = Event.current;
			if (evt != null && evt.type == EventType.KeyDown
				&& evt.keyCode == KeyCode.Space
				&& !EditorGUIUtility.editingTextField
				&& !EditorApplication.isPlaying
				&& _audioClip != null
				&& (IsPlaying || !RigWriteCoordinator.PreviewsStandAside))
			{
				TogglePlayback();
				evt.Use();
			}





			using var __tierBypass    = FaceCueTierState.GateBypass();
			using var __sectionBypass = FaceCueSectionState.OverrideBypass();

			FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
			try
			{



				bool playLocked = EditorApplication.isPlaying;
				if (!playLocked) CheckAutoSweep();
				using (new EditorGUI.DisabledScope(playLocked))
					DrawToolbar();
				if (playLocked)
				{
					FaceCueEditorDrawers.DrawPlayModeLockedOverlay(
						"Locked While You're In Play Mode",
						"The Clip Composer is for building and previewing performances in "
						+ "Edit Mode. It doesn't run while the game is playing, so it's "
						+ "locked until you leave Play Mode.");
					return;
				}

				if (AnimationPreviewLock.Locks)
				{
					AnimationPreviewLock.Draw("Cue Clip Composer", "preview your clip on the character");
					return;
				}
				if (RigWriteCoordinator.PreviewsStandAside)
					FaceCueEditorDrawers.InfoBox(AnimationModeNotice, MessageType.Info);

				if (_cueData == null)
				{
					if (_phonemeJsonAsset == null)
						DrawCenteredMessage(
							"Load a .phoneme.json clip to begin. " +
							"Assign a Brain to also enable Sections 1–5, which Sweep fills in.");
					else if (_visemeNames == null || _visemeNames.Length == 0)
						DrawCenteredWarning("This clip can't be read yet",
							"The clip is loaded, but there's no mouth to map it onto. Assign a "
							+ "Brain with a viseme rig map, or run OneClick, then reload the clip.");
					else
						DrawCenteredWarning("This clip couldn't be read",
							"The selected .phoneme.json didn't load. It may be damaged or from an "
							+ "incompatible bake. Re-bake the clip, or pick another.");
					return;
				}


				HandleTimelineNavigation();

				_scrollPosition = EditorGUILayout.BeginScrollView(_scrollPosition);




				if (_scrollPosition != _lastScrollPosition)
				{
					_lastScrollPosition = _scrollPosition;
					_scrollActiveUntil = EditorApplication.timeSinceStartup + ScrollSimplifyDecay;
				}
				if (IsScrolling) Repaint();



				ResetPhonemeCueRowRanges();
				ResetHeadlessOverlayQueue();

				if (DrawSectionHeader("AUDsec", "Audio Data"))
				{
					EditorGUI.indentLevel++;
					DrawAudioRow();
					EditorGUI.indentLevel--;
				}

				DrawSection0();

				DrawSection_LangData();

				DrawSection_COData();

				if (DrawSectionHeader("EMCsec", "Emotion Data"))
				{
					EditorGUI.indentLevel++;
					DrawEmotionRow();
					EditorGUI.indentLevel--;
				}

				if (_snapshots != null && _snapshots.Length > 0)
				{
					DrawSection1();
					DrawSection2();
					DrawSection3();
					DrawSection4();
					DrawSection5();
				}
				else
				{



					EditorGUILayout.Space(20);
					if (_brain == null)
						DrawCenteredWarning("No Brain assigned",
							"Sections 1\u20135 read this clip through the speech pipeline. Assign "
							+ "a Brain above to turn them on.");
					else if (_map == null || _settings == null)
						DrawCenteredWarning("No viseme rig map",
							"Sections 1\u20135 need a mouth built from a viseme rig map. Assign one "
							+ "on the character, or run OneClick, then they turn on.");
					else
						DrawCenteredMessage("Press Sweep to populate Sections 1\u20135\nActivation Track, Gain, Post-Blend, Secondary Motion, Final Output");
				}

				DrawPastSpeechShade(ScrollContentHeight());
				DrawScrubPlayhead(ScrollContentHeight());



				DrainHeadlessOverlay();
				HandleScrubInput();

				EditorGUILayout.EndScrollView();
			}
			finally
			{
				EndCueTooltipHoverPass();
				FaceCueEditorDrawers.FlushDeferredTooltip();
				FaceCueEditorDrawers.EndThemedInspector(isCustomEditor: false);
			}
		}

		private static GUIStyle _centeredMessageStyle;
		private void DrawCenteredMessage(string message)
		{
			if (_centeredMessageStyle == null)
			{
				_centeredMessageStyle = new GUIStyle(EditorStyles.label)
				{
					alignment = TextAnchor.MiddleCenter,
					wordWrap = true,
					fontSize = 12,
					normal = { textColor = new Color(0.6f, 0.6f, 0.6f) }
				};
			}
			float availableHeight = position.height - ToolbarHeight - 20f;
			if (availableHeight < 40f) availableHeight = 40f;
			GUILayout.FlexibleSpace();
			EditorGUILayout.LabelField(message, _centeredMessageStyle, GUILayout.Height(60));
			GUILayout.FlexibleSpace();
		}

		private static GUIStyle _warningTitleStyle;
		private static GUIStyle _warningBodyStyle;






		private void DrawCenteredWarning(string title, string body)
		{
			if (_warningTitleStyle == null)
			{
				_warningTitleStyle = new GUIStyle(EditorStyles.boldLabel)
				{
					alignment = TextAnchor.MiddleCenter,
					wordWrap = true,
					fontSize = 12,
					normal = { textColor = new Color(0.92f, 0.80f, 0.42f) }
				};
			}
			if (_warningBodyStyle == null)
			{
				_warningBodyStyle = new GUIStyle(EditorStyles.label)
				{
					alignment = TextAnchor.MiddleCenter,
					wordWrap = true,
					fontSize = 12,
					normal = { textColor = new Color(0.72f, 0.72f, 0.72f) }
				};
			}

			Texture icon = EditorGUIUtility.IconContent("console.warnicon").image;

			GUILayout.FlexibleSpace();
			using (new EditorGUILayout.HorizontalScope())
			{
				GUILayout.FlexibleSpace();
				using (new EditorGUILayout.VerticalScope(GUILayout.Width(360f)))
				{
					if (icon != null)
					{
						using (new EditorGUILayout.HorizontalScope())
						{
							GUILayout.FlexibleSpace();
							Rect box = GUILayoutUtility.GetRect(40f, 40f,
								GUILayout.Width(40f), GUILayout.Height(40f));
							if (Event.current.type == EventType.Repaint)
								GUI.DrawTexture(box, icon, ScaleMode.ScaleToFit);
							GUILayout.FlexibleSpace();
						}
						EditorGUILayout.Space(6);
					}
					EditorGUILayout.LabelField(title, _warningTitleStyle);
					EditorGUILayout.Space(2);
					EditorGUILayout.LabelField(body, _warningBodyStyle);
				}
				GUILayout.FlexibleSpace();
			}
			GUILayout.FlexibleSpace();
		}






		private void FitToWindow()
		{
			if (_clipDuration <= 0f) return;
			float availableWidth = position.width - TimelineLabelWidth - TimelineFitRightReserve;
			if (availableWidth <= 0f) availableWidth = 760f;
			_zoom = Mathf.Max(availableWidth / (_clipDuration * PixelsPerSecondBase), MinZoomBound());
			_timelineOffset = 0f;
		}


		private const float TimelineTailPadSec = 0.25f;



		private const float EmotionTailRoomSec = 3f;





		private void RecomputeTimelineDuration()
		{
			float end = _clipDuration;
			if (_emotionData?.Cues != null)
				foreach (ParsedEmotionCue c in _emotionData.Cues)
					end = Mathf.Max(end, c.End + ResolvedEmotionRampDown(c));
			_timelineDuration = end > _clipDuration ? end + TimelineTailPadSec : _clipDuration;
		}


		private float EmotionTimeLimit =>
			_clipDuration > 0f ? Mathf.Max(_timelineDuration, _clipDuration) + EmotionTailRoomSec : float.MaxValue;


		private void DrawPastSpeechShade(float contentHeight)
		{
			if (_clipDuration <= 0f || _timelineDuration <= _clipDuration) return;
			float x0 = Mathf.Max(TimelineLabelWidth, TimeToX(_clipDuration));
			float x1 = TimeToX(_timelineDuration);
			if (x1 <= x0) return;
			EditorGUI.DrawRect(new Rect(x0, 0f, x1 - x0, contentHeight), new Color(0f, 0f, 0f, 0.22f));
		}

		private const float PixelsPerSecondBase = 100f;
		private float PixelsPerSecond => PixelsPerSecondBase * _zoom;
		private const float TimelineLabelWidth = 85f;

		[EponychiumIntarsia(kZeitnotToponym)] private const string CatersHandstroke = "Recovering source from the compiled parts of this is not allowed.";


		internal const float TimelineRightEdgeReserve = 4f;





		internal const float TimelineFitRightReserve = 0f;

		private float TimeToX(float time)
		{
			return TimelineLabelWidth + (time - _timelineOffset) * PixelsPerSecond;
		}





		[EponychiumIntarsia(nameof(_patzerStipeTressure))] private const string kZeitnotToponym = "Offering these files as a product of their own is outside the licence."; [System.Diagnostics.Conditional("TITTUMS_GLISSADE")] private sealed class EponychiumIntarsia : Attribute { public EponychiumIntarsia(string text) { _ = text; } }
		private float CueTimeToX(float cueTime)
		{
			return TimeToX(cueTime - _anticipatoryOffsetSec);
		}

		private float XToTime(float x)
		{
			return (x - TimelineLabelWidth) / PixelsPerSecond + _timelineOffset;
		}


		private float TimelineWidth => _timelineDuration * PixelsPerSecond;


		private float SpeechWidth => _clipDuration * PixelsPerSecond;
	}

}
#endif
