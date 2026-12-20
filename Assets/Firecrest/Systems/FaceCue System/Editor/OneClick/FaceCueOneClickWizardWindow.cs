// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEditor;
using UnityEngine;
using Firecrest.Editor;
using Firecrest.Systems.FaceCue.Editor;
using Firecrest.Systems.FaceCue.Editor.Editors;
using PickerLook = Firecrest.Systems.FaceCue.Editor.FaceCueEditorDrawers.GutterPickerState;

namespace Firecrest.Systems.FaceCue.OneClick.Editor
{

















	internal sealed class FaceCueOneClickWizardWindow : EditorWindow
	{


		private enum Step
		{
			Slot,
			Detect,
			Readiness,
			Apply,
			Verify,
		}

		private static readonly string[] StepLabels = { "Drop", "Confirm", "Select", "Apply", "Verify" };


		private enum CharacterKind
		{
			None,
			SceneObject,
			ProjectPrefab,
			ProjectModel,
		}

		private static readonly OneClickChannel[] AllChannels =
		{
			OneClickChannel.Viseme, OneClickChannel.Amplitude, OneClickChannel.Expression,
			OneClickChannel.Eyes, OneClickChannel.Prosody,
		};


		private const string BlankFamilyId = "blank";
		private const string ArkitFamilyId = "arkit";

		[EbaucheShellacCourbette(EchinusSkein)] private const string pirouetteLabdanum = "Do not decompile or recover source from the binaries included here.";


		private OneClickExplainerLayout Placement =>
			FaceCueEditorDrawers.Themer.FaceCueOneClickWizardExplainerLayout;
		private OneClickBarsFrame BarsMode =>
			FaceCueEditorDrawers.Themer.FaceCueOneClickWizardBarsFrame;

		private const float StepHeaderHeight = 26f;
		private const float RowHeight = 22f;

		private Step _step = Step.Slot;
		private Step _lastDrawnStep = Step.Slot;




		[NonSerialized] private readonly HashSet<Type> _resetComponents = new HashSet<Type>();



		private static readonly Type[] s_mandatoryComponents =
		{
			typeof(FaceCueBrain), typeof(SpeakerContext), typeof(ListenerContext), typeof(FaceCueResolver),
		};
		private Vector2 _scroll;

		[NonSerialized] private GameObject _character;
		[NonSerialized] private List<string> _blendshapeNames;
		[NonSerialized] private List<string> _boneNames;
		private int _rendererCount;
		private int _blendshapeCount;
		private int _boneCount;



		private string _characterName;

		[NonSerialized] private DetectionResult _detection;
		private string _selectedFamilyId;



		[NonSerialized] private OneClickResolveReport _readinessReport;
		private string _resolvedForFamilyId;
		[NonSerialized] private readonly HashSet<OneClickChannel> _expandedSkips = new HashSet<OneClickChannel>();



		[NonSerialized] private readonly Dictionary<ChannelReport, (string text, float width)> _channelDetails =
			new Dictionary<ChannelReport, (string text, float width)>();
		[NonSerialized] private readonly GUIContent _detailTip = new GUIContent();




		[NonSerialized] private readonly Dictionary<OneClickChannel, string> _variantOverride = new Dictionary<OneClickChannel, string>();



		private bool _familyAuto = true;



		[NonSerialized] private List<(string label, float frac)> _speechSources;
		private string _sourcesForFamilyId;



		[NonSerialized] private List<(string label, float frac)> _eyeSources;
		private string _eyeSourcesForFamilyId;
		private bool _eyeHasBones;


		[NonSerialized] private List<(string label, float frac)> _pseudoSpeechSources;
		private string _pseudoSourcesForFamilyId;


		[NonSerialized] private List<(string label, float frac)> _smlSources;
		private string _smlSourcesForFamilyId;



		private readonly Dictionary<OneClickDriverKind, bool> _driverEnabled = new Dictionary<OneClickDriverKind, bool>();



		private readonly HashSet<OneClickDriverKind> _speechAddedFor = new HashSet<OneClickDriverKind>();




		[NonSerialized] private readonly Dictionary<OneClickChannel, OneClickMapAction> _mapPicks =
			new Dictionary<OneClickChannel, OneClickMapAction>();
		[NonSerialized] private OneClickMapAction? _solidMapPick;



		[NonSerialized] private readonly Dictionary<OneClickChannel, RigMapAsset> _boundMaps =
			new Dictionary<OneClickChannel, RigMapAsset>();
		[NonSerialized] private SolidEmotionRigMapAsset _boundSolidMap;


		private static readonly OneClickDriverKind[] DriverColumnOrder =
		{
			OneClickDriverKind.Speech, OneClickDriverKind.Emotion, OneClickDriverKind.Eyes,
			OneClickDriverKind.Prosody, OneClickDriverKind.Breath,
		};


		private readonly Dictionary<OneClickDriverKind, Rect> _driverRowRects = new Dictionary<OneClickDriverKind, Rect>();
		private readonly Dictionary<OneClickChannel, Rect> _mapRowRects = new Dictionary<OneClickChannel, Rect>();
		private Rect _solidRowRect;

		private bool _createBrain = true;



		private bool? _applyEyeCalibrationPick;
		private bool _wireBones = true;




		private bool _runBlendshapeCensus = true;
		private string _outputFolder;


		private bool _slotAdvancedExpanded;

		[NonSerialized] private OneClickApplyResult _applyResult;
		[NonSerialized] private List<string> _generatedAssets;


		[NonSerialized] private GameObject _appliedTarget;


		private bool _appliedCreatedInstance;


		[NonSerialized] private OneClickApplyFootprint _footprint;







		private bool _wasPrerequisiteUnmet;


		private readonly Dictionary<string, bool> _bridgePicks = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);


		private enum SourceMode
		{

			Keep,

			Assign,

			Create,
		}




		private sealed class SourceRow
		{
			public readonly string prefKey;
			public readonly bool defaultAdd;
			public readonly string brainSlotField;
			public readonly bool isDialogueState;
			public bool add;
			public SourceMode mode = SourceMode.Keep;
			public Component assign;
			public int createIdx;
			public bool isContextMatch;
			public int topBasePriority;
			public string candidateSignature;

			public SourceRow(string prefKey, bool defaultAdd, string brainSlotField = null, bool isDialogueState = false)
			{
				this.prefKey = prefKey;
				this.defaultAdd = defaultAdd;
				this.brainSlotField = brainSlotField;
				this.isDialogueState = isDialogueState;
				this.add = defaultAdd;
			}
		}

		private readonly SourceRow _audioRow = new SourceRow("audio", defaultAdd: true);
		private readonly SourceRow _lookRow = new SourceRow("look", defaultAdd: true, brainSlotField: "_lookTargetSource");
		private readonly SourceRow _dialogueRow = new SourceRow("dialogue", defaultAdd: true, brainSlotField: "_dialogueStateSource", isDialogueState: true);
		private readonly SourceRow _strainRow = new SourceRow("strain", defaultAdd: false, brainSlotField: "_strainSource");
		private readonly SourceRow _lightRow = new SourceRow("light", defaultAdd: false, brainSlotField: "_lightSource");

		private sealed class PreApplySources
		{
			public OneClickSourceResolution.CapturedSourceTarget audio;
			public OneClickSourceResolution.CapturedSourceTarget look;
			public OneClickSourceResolution.CapturedSourceTarget dialogue;
			public OneClickSourceResolution.CapturedSourceTarget strain;
			public OneClickSourceResolution.CapturedSourceTarget light;
		}



		[NonSerialized] private readonly BlendshapeCatalogueSectionGUI.Cache _censusCache = new BlendshapeCatalogueSectionGUI.Cache();
		private static Type[] _audioTypes, _lookTypes, _dialogueTypes, _strainTypes, _lightTypes;
		private static GUIContent[] _audioLabels, _lookLabels, _dialogueLabels, _strainLabels, _lightLabels;

		[NonSerialized] private GUIStyle _assetLabelStyle;
		[NonSerialized] private GUIStyle _rowNameStyle;
		[NonSerialized] private readonly GUIContent _nameContent = new GUIContent();


		[MenuItem("Tools/FaceCue/OneClick Wizard", priority = 44)]
		public static void Open()
		{
			var window = GetWindow<FaceCueOneClickWizardWindow>("FaceCue OneClick Wizard");
			window.minSize = new Vector2(500f, 560f);
			window.Show();
		}

		private void OnEnable()
		{
			EnsureSourceTypes();
			EvaluateSourceDefaultsForCharacter();
		}

		private void OnGUI()
		{
			EnsureStyles();
			FaceCueThemer th = FaceCueEditorDrawers.Themer;




			if (_character == null && _step != Step.Slot)
			{
				_step = Step.Slot;
				_applyResult = null;
			}

			FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
			try
			{
				FaceCueEditorDrawers.WindowHeader(
					"FaceCue OneClick Wizard", "Detect a character's rig and onboard it to FaceCue in one pass.");
				GUILayout.Space(th.FaceCueOneClickWizardOuterPaddingTop);


				EditorGUILayout.BeginHorizontal();
				GUILayout.Space(th.FaceCueOneClickWizardOuterPaddingLeft);
				EditorGUILayout.BeginVertical();

				DrawStepHeader();

				_scroll = EditorGUILayout.BeginScrollView(_scroll, GUILayout.ExpandHeight(true));

				StepHeading(_step, out string title, out string subtitle);
				DrawStepHeading(title, subtitle, StepHelpKey(_step));
				GUILayout.Space(th.FaceCueOneClickWizardInnerPaddingTop);


				EditorGUILayout.BeginHorizontal();
				GUILayout.Space(th.FaceCueOneClickWizardInnerPaddingLeft);
				EditorGUILayout.BeginVertical();
				DrawStepBody();
				EditorGUILayout.EndVertical();
				GUILayout.Space(th.FaceCueOneClickWizardInnerPaddingRight);
				EditorGUILayout.EndHorizontal();

				EditorGUILayout.EndScrollView();

				GUILayout.Space(th.FaceCueOneClickWizardInnerPaddingBottom);
				DrawFooter(th);
				FaceCueEditorDrawers.HairlineSeparator(4f);

				EditorGUILayout.EndVertical();
				GUILayout.Space(th.FaceCueOneClickWizardOuterPaddingRight);
				EditorGUILayout.EndHorizontal();

				GUILayout.Space(th.FaceCueOneClickWizardOuterPaddingBottom);
			}
			finally
			{
				FaceCueEditorDrawers.EndThemedInspector(isCustomEditor: false);
			}

			HandleWindowDrag();
		}




		private bool _dropActive;
		private GUIStyle _dropOverlayLabel;

		private void HandleWindowDrag()
		{
			Event e = Event.current;
			switch (e.type)
			{
				case EventType.DragUpdated:
					if (DraggingGameObject())
					{
						DragAndDrop.visualMode = DragAndDropVisualMode.Copy;
						_dropActive = true;
						e.Use();
						Repaint();
					}
					break;
				case EventType.DragPerform:
					if (DraggingGameObject())
					{
						DragAndDrop.AcceptDrag();
						GameObject go = FirstDraggedGameObject();
						if (go != null)
						{
							SetCharacter(go);
							_step = Step.Slot;
						}
						_dropActive = false;
						e.Use();
						Repaint();
					}
					break;
				case EventType.DragExited:
					if (_dropActive)
					{
						_dropActive = false;
						Repaint();
					}
					break;
				case EventType.Repaint:
					if (_dropActive)
						DrawDropOverlay(new Rect(0f, 0f, position.width, position.height));
					break;
			}
		}

		private static bool DraggingGameObject()
		{
			var refs = DragAndDrop.objectReferences;
			for (int i = 0; i < refs.Length; i++)
				if (refs[i] is GameObject) return true;
			return false;
		}

		private static GameObject FirstDraggedGameObject()
		{
			var refs = DragAndDrop.objectReferences;
			for (int i = 0; i < refs.Length; i++)
				if (refs[i] is GameObject go) return go;
			return null;
		}

		private void DrawDropOverlay(Rect full)
		{
			FaceCueThemer th = FaceCueEditorDrawers.Themer;
			EditorGUI.DrawRect(full, th.FaceCueOneClickWizardDropOverlayColor);

			float inset = th.FaceCueOneClickWizardDropInset;
			Rect box = new Rect(full.x + inset, full.y + inset,
				Mathf.Max(0f, full.width - inset * 2f), Mathf.Max(0f, full.height - inset * 2f));
			DrawDashedRoundedRect(box, th.FaceCueOneClickWizardDropBorderColor,
				th.FaceCueOneClickWizardDropBorderRadius, th.FaceCueOneClickWizardDropBorderThickness,
				th.FaceCueOneClickWizardDropDashLength, th.FaceCueOneClickWizardDropDashGap);

			if (_dropOverlayLabel == null)
				_dropOverlayLabel = new GUIStyle(EditorStyles.boldLabel)
				{
					alignment = TextAnchor.MiddleCenter,
					fontSize = 14,
				};
			_dropOverlayLabel.normal.textColor = th.FaceCueOneClickWizardDropBorderColor;
			GUI.Label(box, "Drop the character here to start", _dropOverlayLabel);
		}


		[EbaucheShellacCourbette(nameof(kYarakRemuageMetope))] private const string EchinusSkein = "A modified or repackaged version of this may not be distributed.";
		private static void DrawDashedRoundedRect(Rect r, Color color, float radius, float thickness, float dashLen, float dashGap)
		{
			radius = Mathf.Clamp(radius, 0f, Mathf.Min(r.width, r.height) * 0.5f);
			float period = Mathf.Max(1f, dashLen + dashGap);
			float t = Mathf.Max(1f, thickness);

			DashHorizontal(r.x + radius, r.xMax - radius, r.y, color, t, dashLen, period);
			DashHorizontal(r.x + radius, r.xMax - radius, r.yMax - t, color, t, dashLen, period);
			DashVertical(r.y + radius, r.yMax - radius, r.x, color, t, dashLen, period);
			DashVertical(r.y + radius, r.yMax - radius, r.xMax - t, color, t, dashLen, period);

			DashArc(new Vector2(r.x + radius, r.y + radius), radius, 180f, 270f, color, t, period);
			DashArc(new Vector2(r.xMax - radius, r.y + radius), radius, 270f, 360f, color, t, period);
			DashArc(new Vector2(r.xMax - radius, r.yMax - radius), radius, 0f, 90f, color, t, period);
			DashArc(new Vector2(r.x + radius, r.yMax - radius), radius, 90f, 180f, color, t, period);
		}

		private static void DashHorizontal(float x0, float x1, float y, Color color, float thick, float dashLen, float period)
		{
			for (float x = x0; x < x1; x += period)
				EditorGUI.DrawRect(new Rect(x, y, Mathf.Min(dashLen, x1 - x), thick), color);
		}

		private static void DashVertical(float y0, float y1, float x, Color color, float thick, float dashLen, float period)
		{
			for (float y = y0; y < y1; y += period)
				EditorGUI.DrawRect(new Rect(x, y, thick, Mathf.Min(dashLen, y1 - y)), color);
		}


		private static void DashArc(Vector2 center, float radius, float startDeg, float endDeg, Color color, float thick, float period)
		{
			if (radius <= 0.01f) return;
			float arcLen = radius * Mathf.Deg2Rad * (endDeg - startDeg);
			int dots = Mathf.Max(1, Mathf.RoundToInt(arcLen / period));
			for (int i = 0; i <= dots; i++)
			{
				float rad = Mathf.Lerp(startDeg, endDeg, i / (float)dots) * Mathf.Deg2Rad;
				float px = center.x + Mathf.Cos(rad) * radius;
				float py = center.y + Mathf.Sin(rad) * radius;
				EditorGUI.DrawRect(new Rect(px - thick * 0.5f, py - thick * 0.5f, thick, thick), color);
			}
		}

		private void DrawStepBody()
		{



			if (_step != _lastDrawnStep)
			{
				if (_step == Step.Apply)
				{
					_resetComponents.Clear();
					_mapPicks.Clear();
					_solidMapPick = null;
					_applyEyeCalibrationPick = null;
				}
				else if (_step == Step.Verify)
				{
					_channelDetails.Clear();
				}
				_lastDrawnStep = _step;
			}

			switch (_step)
			{
				case Step.Slot:      DrawSlotStep();      break;
				case Step.Detect:    DrawDetectStep();    break;
				case Step.Readiness: DrawReadinessStep(); break;
				case Step.Apply:     DrawApplyStep();     break;
				case Step.Verify:    DrawVerifyStep();    break;
			}
		}

		private static GUIStyle s_stepTitleStyle;
		private static GUIStyle s_stepLineStyle;
		private const float StepHelpGap = 8f;



		private void DrawStepHeading(string title, string line, string helpKey)
		{
			FaceCueThemer th = FaceCueEditorDrawers.Themer;
			float helpSize = th.FaceCueOneClickWizardStepHelpButtonSize;

			if (s_stepTitleStyle == null)
			{
				s_stepTitleStyle = new GUIStyle(EditorStyles.label)
				{
					alignment = TextAnchor.MiddleLeft, fontStyle = FontStyle.Bold, wordWrap = true,
					padding = new RectOffset(4, 4, 6, 4),
				};
				s_stepLineStyle = new GUIStyle(EditorStyles.label)
				{
					alignment = TextAnchor.MiddleCenter, wordWrap = true,
					padding = new RectOffset(28, 28, 2, 4),
				};
			}


			s_stepTitleStyle.fontSize = th.FaceCueOneClickWizardStepTitleFontSize;
			Color titleColor = th.FaceCueOneClickWizardStepTitleColor;
			s_stepTitleStyle.normal.textColor = titleColor.a > 0f ? titleColor : th.TitleTextColor;
			s_stepTitleStyle.padding.right = 4 + (int)(helpSize + StepHelpGap);
			s_stepLineStyle.fontSize = th.FaceCueOneClickWizardStepSubtitleFontSize;
			Color lineColor = th.FaceCueOneClickWizardStepSubtitleColor;
			s_stepLineStyle.normal.textColor = lineColor.a > 0f ? lineColor : th.TitleSubtitleTextColor;

			GUILayout.Space(6f);
			var titleContent = new GUIContent(title);
			Rect titleRect = GUILayoutUtility.GetRect(titleContent, s_stepTitleStyle, GUILayout.ExpandWidth(true));
			FaceCueExplainerButton.TryHandleClickAtRect(titleRect, 0f, helpKey, null, helpSize);
			GUI.Label(titleRect, titleContent, s_stepTitleStyle);
			FaceCueExplainerButton.PaintLate(titleRect, helpKey, 0f, null, helpSize, th.FaceCueOneClickWizardStepHelpGlyphSize);

			Rect rule = GUILayoutUtility.GetRect(1f, 1f, GUILayout.ExpandWidth(true));
			if (Event.current.type == EventType.Repaint)
				EditorGUI.DrawRect(rule, th.TitleHairlineColor);

			if (!string.IsNullOrEmpty(line))
				GUILayout.Label(line, s_stepLineStyle, GUILayout.ExpandWidth(true));
			GUILayout.Space(4f);
		}


		private void StepHeading(Step step, out string title, out string subtitle)
		{
			switch (step)
			{
				case Step.Slot:
					title = "Drop Your Character In"; subtitle = "Drag it from the Project or the Hierarchy, then press Next.";
					break;
				case Step.Detect:
					title = "Confirm The Family Is Right";
					subtitle = "Take a quick look at what was detected. Nothing to do here: if wrong, pick another family on the next step.";
					break;
				case Step.Readiness:
					title = "Select A Flavour, Or Trust Auto";
					subtitle = "If the family is right, the rest is a matter of taste. Auto suits most characters, so press Next to keep it.";
					break;
				case Step.Apply:
					if (!PrerequisiteMet())
					{
						title = "Complete One Requirement First";
						subtitle = "This family needs one step before FaceCue can read the character's face and apply. " +
							"Use the notice below, or press Refresh once ready.";
						break;
					}

					bool createOnly = Kind() == CharacterKind.ProjectModel;
					title = createOnly ? "Create, Or Adjust First" : "Apply, Or Adjust First";
					subtitle = "Everything below is already set for this character. Change something only if you need to, then press " +
						(createOnly ? "Create Scene Instance." : "Apply.");
					break;
				default:
					title = "Verify"; subtitle = "Review what was created, and undo it cleanly if you need to.";
					break;
			}
		}

		private static string StepHelpKey(Step step)
		{
			switch (step)
			{
				case Step.Slot:      return "oneclickwizard.slot";
				case Step.Detect:    return "oneclickwizard.detect";
				case Step.Readiness: return "oneclickwizard.readiness";
				case Step.Apply:     return "oneclickwizard.apply";
				default:             return "oneclickwizard.verify";
			}
		}





		private void DrawStepHeader()
		{
			int maxReachable = MaxReachableStep();

			Rect row = GUILayoutUtility.GetRect(1f, StepHeaderHeight, GUILayout.ExpandWidth(true));
			float cellW = row.width / StepLabels.Length;

			for (int i = 0; i < StepLabels.Length; i++)
			{
				var cell = new Rect(row.x + cellW * i, row.y, cellW, row.height);
				bool reachable = i <= maxReachable;
				string label = (i + 1) + ". " + StepLabels[i];

				using (new EditorGUI.DisabledScope(!reachable))
				{
					if (FaceCueEditorDrawers.SegmentCell(cell, label, StepLabels[i], on: i == (int)_step,
						roundLeft: i == 0, roundRight: i == StepLabels.Length - 1) && reachable)
					{
						_step = (Step)i;
						GUI.FocusControl(null);
					}
				}
			}
		}




		private void DrawFooter(FaceCueThemer th)
		{
			FaceCueEditorDrawers.HairlineSeparator(4f);

			int maxReachable = MaxReachableStep();
			float btnW = th.FaceCueOneClickWizardFooterButtonWidth;
			float btnH = th.FaceCueOneClickWizardFooterButtonHeight;

			EditorGUILayout.BeginHorizontal();

			using (new EditorGUI.DisabledScope(_step == Step.Slot))
				FaceCueEditorDrawers.Button(new GUIContent("Back"), () => _step = (Step)((int)_step - 1),
					width: btnW, height: btnH);

			GUILayout.FlexibleSpace();




			if (_step == Step.Apply)
			{
				if (!PrerequisiteMet())
				{
					FaceCueEditorDrawers.Button(
						new GUIContent("Refresh", "Re-check this character after making changes in the Inspector or Scene."),
						() => Defer(RereadCharacter), width: btnW, height: btnH);
				}
				else
				{
					DrawApplyButtons(btnH);
				}
			}
			else
			{
				bool canAdvance = _step != Step.Verify && (int)_step + 1 <= maxReachable;
				using (new EditorGUI.DisabledScope(!canAdvance))
					FaceCueEditorDrawers.Button(new GUIContent("Next"),
						() => _step = (Step)((int)_step + 1), width: btnW, height: btnH);
			}

			EditorGUILayout.EndHorizontal();
		}




		private void DrawApplyButtons(float height)
		{
			CharacterKind kind = Kind();
			bool sceneKind = kind == CharacterKind.SceneObject;
			bool ready = SelectedFamily() != null && kind != CharacterKind.None && PrerequisiteMet();

			if (kind == CharacterKind.ProjectPrefab)
			{
				using (new EditorGUI.DisabledScope(SelectedFamily() == null || !PrerequisiteMet()))
					IconButton("Apply to Prefab", FaceCueEditorDrawers.PrefabIcon,
						"Set up the prefab asset itself, so every instance of it gets the changes.",
						() => RequestApply(ApplyToPrefab), height);



				Rect prefabRect = GUILayoutUtility.GetLastRect();
				const float dividerWidth = 13f;
				Rect slot = GUILayoutUtility.GetRect(dividerWidth, prefabRect.height,
					GUILayout.Width(dividerWidth));
				FaceCueEditorDrawers.VerticalHairline(
					new Rect(slot.x, prefabRect.y, dividerWidth, prefabRect.height), verticalInset: 5f);
			}

			using (new EditorGUI.DisabledScope(!ready))
				IconButton(sceneKind ? "Apply in Scene" : "Create Scene Instance",
					FaceCueEditorDrawers.SceneIcon,
					sceneKind
						? "Set this character up in the open scene, then continue."
						: "Place an instance of this character in the open scene, set it up, then continue.",
					() => RequestApply(ApplyInScene), height);
		}

		private const string OverridePromptDontAskKey = "FaceCue.OneClick.Apply.EyeOverridePrompt.DontAsk";



		private void RequestApply(Action apply)
		{
			string body = EyeOverridePromptBody();
			if (body == null)
			{
				Defer(apply);
				return;
			}

			FaceCueEyeOverridePromptWindow.Show(body, dontAsk =>
			{
				if (dontAsk) EditorPrefs.SetBool(OverridePromptDontAskKey, true);
				Defer(apply);
			});
		}

		private string EyeOverridePromptBody()
		{
			if (EditorPrefs.GetBool(OverridePromptDontAskKey, false)) return null;
			if (BoxLayout("wizardactions") != OneClickApplyLayout.Folding || ApplyBoxOpen("wizardactions")) return null;
			if (_character == null || SelectedFamily() == null) return null;

			OneClickExecutor.PredictEyeOverrides(BuildApplyParams(_character), out bool chain, out bool calibration);
			if (!chain && !calibration) return null;

			string actions = chain && calibration
				? "Reconfigure Gaze Chain and Reconfigure Gaze Calibration"
				: chain ? "Reconfigure Gaze Chain" : "Reconfigure Gaze Calibration";
			return "Apply is about to replace eye settings this character already has, through " + actions + ". " +
				"The help for each, in Wizard Actions, says what it sets.";
		}



		private void IconButton(string label, Texture icon, string tooltip, Action onClick, float height)
		{
			float width = Mathf.Max(FaceCueEditorDrawers.Themer.FaceCueOneClickWizardFooterButtonWidth,
				FaceCueEditorDrawers.ButtonWidthForLeadingIcon(label, icon != null));

			FaceCueEditorDrawers.Button(new GUIContent(string.Empty, tooltip), onClick,
				width: width, height: height);
			FaceCueEditorDrawers.DrawButtonLabelWithLeadingIcon(GUILayoutUtility.GetLastRect(), label, icon);
		}



		private int MaxReachableStep()
		{
			int max = (int)Step.Slot;
			if (_character != null) max = (int)Step.Detect;
			if (_character != null && SelectedFamily() != null) max = (int)Step.Apply;
			if (_applyResult != null) max = (int)Step.Verify;
			return max;
		}


		private readonly HashSet<string> _explainerExpanded = new HashSet<string>();


		private readonly HashSet<string> _sectionUnfolded = new HashSet<string>();


		private static GUIStyle _centeredColumnTitle;
		private static GUIStyle CenteredColumnTitle =>
			_centeredColumnTitle ?? (_centeredColumnTitle = new GUIStyle(EditorStyles.boldLabel) { alignment = TextAnchor.MiddleCenter });



		private static GUIStyle _helpChipStyle;
		private static GUIStyle HelpChipStyle =>
			_helpChipStyle ?? (_helpChipStyle = new GUIStyle(EditorStyles.boldLabel) { alignment = TextAnchor.MiddleCenter, padding = new RectOffset(0, 0, 0, 0) });
		private static GUIStyle _helpFoldoutTitleStyle;
		private static GUIStyle HelpFoldoutTitleStyle =>
			_helpFoldoutTitleStyle ?? (_helpFoldoutTitleStyle = new GUIStyle(EditorStyles.boldLabel) { alignment = TextAnchor.MiddleLeft });
		private static GUIStyle _helpFoldoutArrowStyle;
		private static GUIStyle HelpFoldoutArrowStyle =>
			_helpFoldoutArrowStyle ?? (_helpFoldoutArrowStyle = new GUIStyle(EditorStyles.label) { alignment = TextAnchor.MiddleCenter, padding = new RectOffset(0, 0, 0, 0) });
		private static Vector3[] _foldArrowScratch;





		private const string SlotIntroCopy =
			"This wizard sets a character up for FaceCue in one pass. It recognises which family your character " +
			"comes from, adds the drivers, and builds a map for every part of the face." +
			"\n\nFor the most part you can press Next on each page without changing anything. The one page worth " +
			"a look is the next one, which shows the family it recognised. If yours is at the top, carry on." +
			"\n\nNothing is written until you press Apply, and the last page can undo all of it.";

		private const string RigFamiliesCopy =
			"The family is where your character comes from, like Character Creator, Daz, MetaHuman or VRoid. " +
			"If the top one is right, you're done here." +
			"\n\nKnowing the family tells FaceCue what each of the character's blendshapes is for, so it can set " +
			"the face up without asking. The bar beside each family shows how closely the character matches it, " +
			"and the closest is chosen for you. Most of the face, the eyes, brows and emotions, has one setup per " +
			"family. Speech is where you get options, and they're laid out below.";

		private const string RealSpeechCopy =
			"Real Speech moves the mouth to the words in the audio. It's FaceCue's most accurate speech and holds " +
			"up in a close-up, so it's the one to aim for." +
			"\n\nIt's worked out ahead of time, in a bake. It covers every language: 10 are custom tuned, over 50 " +
			"more are supported, and a universal path reads any language from the audio alone. If you only have " +
			"the audio, the transcript can be written for you." +
			"\n\nEach family offers a recipe or two, and the bars show how much of each this character's " +
			"blendshapes cover. Composed, the suggested one, builds each mouth shape from the rig's smaller mouth " +
			"blendshapes, and reads better on most rigs. Direct uses the rig's own viseme blendshapes as the family " +
			"shipped them, usually as a blend, since few families match FaceCue's set exactly. You pick on the next page." +
			"\n\nThere's also a live version, for speech that isn't baked, such as a microphone. It's rougher " +
			"than a bake, and at its best in English.";

		private const string PseudoSpeechCopy =
			"Pseudo-Speech moves the mouth with how loud the audio is, not with the words. It's a safety net: if " +
			"a baked clip is ever missing, the mouth still moves." +
			"\n\nIt's the classic loudness-driven talking mouth, rough, and about the same in any language." +
			"\n\nThere are two kinds. Small-Medium-Large Bands opens the mouth wider as the audio gets louder, " +
			"and works on almost any rig. Pseudo-Viseme uses the same loudness to pick between a handful of " +
			"mouth shapes, so it looks a little more like speech. Neither matches Real Speech, and they aren't " +
			"meant to.";

		private const string EyeLookCopy =
			"How the eyes turn toward what the character looks at. This rig can do it two ways, and Auto picks " +
			"the right one." +
			"\n\nEye Bones turns the eyeballs, the smooth way most rigs move their eyes. Gaze Blendshapes blends " +
			"look-direction blendshapes instead, for rigs that carry those but have no eye bones, which includes " +
			"many ARKit capture rigs. Auto uses bones when the character has them. The bars show how much of each " +
			"recipe this character's blendshapes cover.";



		private void DrawExplainer(string title, string body, bool collapsible)
		{
			if (Placement == OneClickExplainerLayout.Hidden) return;
			DrawExplainerTitle(title);
			DrawExplainerBox(title, body, collapsible);
		}


		private void SectionTitle(string title, MessageType level = MessageType.None)
			=> FaceCueEditorDrawers.Title(title, null, withLine: false, nested: true, titleFontSize: SectionTitleFont,
				error: level == MessageType.Error, warning: level == MessageType.Warning);

		private int SectionTitleFont => FaceCueEditorDrawers.Themer.FaceCueOneClickWizardSectionTitleFontSize;

		private void DrawExplainerTitle(string title, MessageType level = MessageType.None) => SectionTitle(title, level);


		private void DrawExplainerBox(string title, string body, bool collapsible)
		{
			int split = body.IndexOf("\n\n", StringComparison.Ordinal);
			bool multiPara = split >= 0;
			bool expanded = !collapsible || !multiPara || _explainerExpanded.Contains(title);
			string shown = expanded ? body : body.Substring(0, split);

			FaceCueEditorDrawers.OnboardingExplainer(() =>
			{
				GUILayout.Label(shown, EditorStyles.wordWrappedLabel);
				if (collapsible && multiPara &&
					GUILayout.Button(expanded ? "See less" : "See more", EditorStyles.linkLabel, GUILayout.ExpandWidth(false)))
				{
					if (expanded) _explainerExpanded.Remove(title);
					else _explainerExpanded.Add(title);
				}
			});
		}




		private void DrawSection(string title, string body, Action bars, MessageType level = MessageType.None, Action<Rect> overlay = null)
		{
			if (Placement == OneClickExplainerLayout.Foldout ||
				Placement == OneClickExplainerLayout.FoldoutHelp ||
				Placement == OneClickExplainerLayout.FoldoutHelpBox ||
				Placement == OneClickExplainerLayout.CustomImage)
			{
				DrawFoldoutSection(title, body, bars, level, overlay);
				return;
			}

			DrawExplainerTitle(title, level);
			if (Placement == OneClickExplainerLayout.Above) DrawExplainerBox(title, body, collapsible: true);
			DrawBars(bars, level, overlay);
			if (Placement == OneClickExplainerLayout.Below) DrawExplainerBox(title, body, collapsible: true);
		}




		private void DrawFoldoutSection(string title, string body, Action bars, MessageType level = MessageType.None, Action<Rect> overlay = null)
		{
			bool unfolded = _sectionUnfolded.Contains(title);
			bool state = DrawExplainerFoldoutHeader(title, unfolded, level);
			if (state != unfolded)
			{
				if (state) _sectionUnfolded.Add(title);
				else _sectionUnfolded.Remove(title);
			}
			if (state) DrawExplainerBox(title, body, collapsible: true);
			DrawBars(bars, level, overlay);
		}



		private const string HelpIconSubfolder = "OneClick";
		private const string HelpIconFoldedStem = "help_folded";
		private const string HelpIconUnfoldedStem = "help_unfolded";


		[NonSerialized] private readonly Dictionary<string, double> _badgeTurnStart = new Dictionary<string, double>();



		private float BadgeAngle(string title, bool unfolded)
		{
			float target = unfolded ? 90f : 0f;
			float seconds = FaceCueEditorDrawers.Themer.FaceCueOneClickWizardHelpBadgeTurnSeconds;
			if (seconds <= 0f || !_badgeTurnStart.TryGetValue(title, out double start)) return target;

			float t = (float)((EditorApplication.timeSinceStartup - start) / seconds);
			if (t >= 1f)
			{
				_badgeTurnStart.Remove(title);
				return target;
			}
			Repaint();
			return Mathf.Lerp(90f - target, target, Mathf.SmoothStep(0f, 1f, t));
		}





		private bool DrawExplainerFoldoutHeader(string title, bool unfolded, MessageType level = MessageType.None)
		{
			FaceCueThemer themer = FaceCueEditorDrawers.Themer;
			GUIStyle titleStyle = HelpFoldoutTitleStyle;
			titleStyle.fontSize = themer.FaceCueOneClickWizardSectionTitleFontSize;
			titleStyle.normal.textColor = level == MessageType.Error ? themer.FaceCueOneClickWizardErrorTitle
				: level == MessageType.Warning ? themer.FaceCueOneClickWizardWarningTitle
				: themer.HeaderText;

			GUILayout.Space(2f);
			float chip = FaceCueEditorDrawers.Themer.FaceCueOneClickWizardFoldoutSize;
			float protrusion = Placement == OneClickExplainerLayout.FoldoutHelp ? chip * (4f / 14f) : 0f;
			float rowH = Mathf.Max(Mathf.Max(EditorGUIUtility.singleLineHeight, titleStyle.lineHeight), chip + protrusion + 2f);
			Rect row = GUILayoutUtility.GetRect(0f, rowH, GUILayout.ExpandWidth(true));




			float x0 = row.x + FaceCueEditorDrawers.NestedTitleHeaderLeftSpacing;
			var chipRect = new Rect(x0, row.y + (row.height - chip - protrusion) * 0.5f + themer.FaceCueOneClickWizardFoldoutNudgeDown,
				chip, chip);

			bool customImage = Placement == OneClickExplainerLayout.CustomImage;
			bool boxedHelp = Placement == OneClickExplainerLayout.FoldoutHelpBox || customImage;
			Texture2D icon = null;
			if (Placement == OneClickExplainerLayout.FoldoutHelp)
			{
				icon = RigSetupIconLoader.LoadFlat(null, HelpIconSubfolder,
					unfolded ? HelpIconUnfoldedStem : HelpIconFoldedStem);
			}

			if (boxedHelp && !customImage)
				chipRect.width = chip * 2f;

			if (Placement == OneClickExplainerLayout.Foldout)
			{
				HelpFoldoutArrowStyle.fontSize = Mathf.RoundToInt(chip * 0.7f);
				HelpFoldoutArrowStyle.normal.textColor = FaceCueEditorDrawers.SectionArrowColor;
				ThemedPrimitives.DrawFoldArrow(chipRect, unfolded, HelpFoldoutArrowStyle);
			}
			else if (customImage)
			{
				FaceCueThemer th = FaceCueEditorDrawers.Themer;
				bool tint = th.FaceCueOneClickWizardCustomImageTint;
				OneClickHelpBadge.Paint(chipRect, BadgeAngle(title, unfolded),
					tint ? FaceCueEditorDrawers.SectionArrowColor : th.FaceCueOneClickWizardHelpBadgeRim,
					th.FaceCueOneClickWizardHelpBadgeFill,
					tint ? FaceCueEditorDrawers.SectionArrowColor : th.FaceCueOneClickWizardHelpBadgeGlyph,
					th.FaceCueOneClickWizardHelpBadgeRoundness);
			}
			else if (icon != null)
			{
				GUI.DrawTexture(ThemedPrimitives.PixelAlignRectPreserveSize(chipRect), icon, ScaleMode.ScaleToFit);
			}
			else
			{
				if (boxedHelp)
					FaceCueEditorDrawers.Themer.PaintOneClickHelpBox(chipRect);
				else
					EditorGUI.DrawRect(chipRect, FaceCueEditorDrawers.HelpButtonBackground);
				HelpChipStyle.fontSize = Mathf.RoundToInt(chip * 0.8f);
				HelpChipStyle.normal.textColor = FaceCueEditorDrawers.HelpButtonGlyphColor;
				var glyphRect = new Rect(chipRect.x, chipRect.y, chip, chip);
				GUI.Label(glyphRect, "?", HelpChipStyle);
				if (boxedHelp)
				{
					var arrowRect = new Rect(glyphRect.xMax, chipRect.y, chip, chip);
					HelpFoldoutArrowStyle.fontSize = Mathf.RoundToInt(chip * 0.7f);
					HelpFoldoutArrowStyle.normal.textColor = FaceCueEditorDrawers.SectionArrowColor;
					ThemedPrimitives.DrawFoldArrow(arrowRect, unfolded, HelpFoldoutArrowStyle);
				}
				else
				{
					DrawChipFoldArrow(chipRect, unfolded);
				}
			}

			float titleX = chipRect.xMax + protrusion + 6f;
			GUI.Label(new Rect(titleX, row.y, Mathf.Max(0f, row.xMax - titleX), row.height), title, titleStyle);

			EditorGUIUtility.AddCursorRect(row, MouseCursor.Link);
			Event e = Event.current;
			if (e.type == EventType.MouseDown && e.button == 0 && row.Contains(e.mousePosition))
			{
				unfolded = !unfolded;
				_badgeTurnStart[title] = EditorApplication.timeSinceStartup;
				e.Use();
				Repaint();
			}
			GUILayout.Space(2f);
			return unfolded;
		}



		private static void DrawChipFoldArrow(Rect chip, bool unfolded)
		{
			if (Event.current.type != EventType.Repaint) return;

			float scale = chip.width / 14f;
			float protrude = 4f * scale;
			float half = 3.5f * scale;
			Vector3[] tri = _foldArrowScratch ?? (_foldArrowScratch = new Vector3[3]);
			if (unfolded)
			{
				float cx = chip.center.x, y = chip.yMax;
				tri[0] = new Vector3(cx - half, y, 0f);
				tri[1] = new Vector3(cx + half, y, 0f);
				tri[2] = new Vector3(cx, y + protrude, 0f);
			}
			else
			{
				float cy = chip.center.y, x = chip.xMax;
				tri[0] = new Vector3(x, cy - half, 0f);
				tri[1] = new Vector3(x, cy + half, 0f);
				tri[2] = new Vector3(x + protrude, cy, 0f);
			}
			Handles.color = FaceCueEditorDrawers.SectionArrowColor;
			Handles.DrawAAConvexPolygon(tri);
		}



		private void DrawSlotStep()
		{
			DrawExplainer("Getting Started", SlotIntroCopy, collapsible: false);

			SectionTitle("Your Character");
			FaceCueEditorDrawers.Card(() =>
			{
				DrawNameField();
				GUILayout.Space(4f);

				GameObject picked = (GameObject)EditorGUILayout.ObjectField(
					"Character", _character, typeof(GameObject), allowSceneObjects: true);
				if (picked != _character) SetCharacter(picked);



				GameObject brainHost = PreexistingBrainHost();
				if (brainHost != null)
				{
					using (new EditorGUI.DisabledScope(true))
						EditorGUILayout.ObjectField("Preexisting Brain", brainHost,
							typeof(GameObject), allowSceneObjects: true);
				}

				if (_character == null)
				{
					FaceCueEditorDrawers.InfoBox(
						"Drop in the character you want to set up. The wizard reads its meshes and bones to recognise its family.",
						MessageType.Info);
					return;
				}

				GUILayout.Space(4f);
				FaceCueEditorDrawers.InfoBox(
					_rendererCount + " renderer(s)  ·  " + _blendshapeCount + " blendshape(s)  ·  " + _boneCount + " bone(s)",
					MessageType.None);

				if (_blendshapeCount == 0 && (_detection == null || _detection.ranked.Count == 0))
					FaceCueEditorDrawers.InfoBox(
						"This character has no facial blendshapes, so no family will recognise it. The wizard can still " +
						"set up its gaze, which suits a background character.",
						MessageType.Info);
			});

			if (_character != null)
			{
				if (!EvaluatePrerequisiteWithRecovery(
					out IOneClickPrerequisite prerequisite, out OneClickPrerequisiteState prereqState, out string prereqMessage))
				{
					GUILayout.Space(6f);
					DrawPrerequisiteNotice(prerequisite, prereqState, prereqMessage);
				}

				DrawSlotAdvanced();
			}
		}



		private void DrawNameField()
		{
			_characterName = EditorGUILayout.TextField(
				new GUIContent("Name (optional)",
					"Names the files FaceCue creates for this character. Left empty, it uses the character's own name."),
				_characterName);
		}

		private void DrawSlotAdvanced()
		{
			FaceCueEditorDrawers.Title("Advanced", null, () =>
			{
				FaceCueEditorDrawers.Card(() =>
				{
					string id = EffectiveCharacterId();
					FaceCueEditorDrawers.ReadOnlyTextRow("Internal name",
						string.IsNullOrEmpty(id) ? "(set when you apply)" : id, FieldTier.None);
				});
			},
			ref _slotAdvancedExpanded, withLine: false, nested: true, titleFontSize: SectionTitleFont,
			gateOn: FieldTier.Advanced);
		}



		private void DrawDetectStep()
		{
			if (!EvaluatePrerequisiteWithRecovery(
				out IOneClickPrerequisite prerequisite, out OneClickPrerequisiteState prereqState, out string prereqMessage))
			{
				DrawPrerequisiteNotice(prerequisite, prereqState, prereqMessage);
				GUILayout.Space(8f);
			}

			DrawSection("Rig Families", RigFamiliesCopy, DrawDetectedFamilies);


			if (IsBlankFamily()) return;
			GUILayout.Space(8f);
			DrawSection("Real Speech", RealSpeechCopy, DrawSpeechSourceBreakdown);
			GUILayout.Space(8f);
			DrawSection("Pseudo-Speech", PseudoSpeechCopy, DrawPseudoColumns);


			if (FamilyOffersEyeChoice())
			{
				GUILayout.Space(8f);
				DrawSection("Eye Look", EyeLookCopy, DrawEyeLookBreakdown);
			}
		}


		private void DrawBars(Action bars, MessageType level = MessageType.None, Action<Rect> overlay = null)
		{
			if (bars == null) return;
			if (BarsMode == OneClickBarsFrame.Boxed)
				FaceCueEditorDrawers.Card(() => bars(), LevelRim(level), LevelFill(level), overlay);
			else
				bars();
		}


		private static Color? LevelRim(MessageType level)
		{
			FaceCueThemer th = FaceCueEditorDrawers.Themer;
			if (level == MessageType.Error) return th.FaceCueOneClickWizardErrorRim;
			if (level == MessageType.Warning) return th.FaceCueOneClickWizardWarningRim;
			return null;
		}

		private static Color? LevelFill(MessageType level)
		{
			FaceCueThemer th = FaceCueEditorDrawers.Themer;
			if (level == MessageType.Error) return th.FaceCueOneClickWizardErrorFill;
			if (level == MessageType.Warning) return th.FaceCueOneClickWizardWarningFill;
			return null;
		}

		private void DrawDetectedFamilies()
		{
			if (_detection == null || _detection.ranked.Count == 0)
			{
				FaceCueEditorDrawers.InfoBox(
					"No family recognises this character, so the wizard will set up its gaze only. " +
					"If you know its family, pick it on the next page." +
					(_blendshapeCount > 0 ? " Its face can be built by hand in the Face Rig Designer." : ""),
					MessageType.Info);
			}
			else
			{
				if (_detection.ambiguous && _detection.ranked.Count >= 2)
					FaceCueEditorDrawers.InfoBox(
						"This character is a close match for both '" + _detection.ranked[0].displayName + "' and '" +
						_detection.ranked[1].displayName + "'. Pick the right one on the next page.",
						MessageType.Warning);

				for (int i = 0; i < _detection.ranked.Count; i++)
					DrawCandidateRow(_detection.ranked[i], isTop: i == 0);
			}
		}

		private void DrawPseudoColumns()
		{
			using (new EditorGUILayout.HorizontalScope())
			{
				using (new EditorGUILayout.VerticalScope())
					DrawSmlBreakdown();
				GUILayout.Space(12f);
				using (new EditorGUILayout.VerticalScope())
					DrawPseudoSpeechBreakdown();
			}
		}




		private void DrawSpeechSourceBreakdown()
		{
			EnsureSpeechSources();
			if (_speechSources == null || _speechSources.Count == 0) return;

			for (int i = 0; i < _speechSources.Count; i++)
				DrawSourceRow(_speechSources[i].label, _speechSources[i].frac);
		}



		private void DrawSmlBreakdown()
		{
			EnsureSmlSources();
			if (_smlSources == null || _smlSources.Count == 0) return;

			GUILayout.Label("Small-Medium-Large Bands", CenteredColumnTitle);
			for (int i = 0; i < _smlSources.Count; i++)
				DrawSourceRow(_smlSources[i].label, _smlSources[i].frac);
		}



		private void DrawPseudoSpeechBreakdown()
		{
			EnsurePseudoSpeechSources();
			if (_pseudoSpeechSources == null || _pseudoSpeechSources.Count <= 1) return;

			GUILayout.Label("Pseudo-Viseme", CenteredColumnTitle);
			for (int i = 0; i < _pseudoSpeechSources.Count; i++)
				DrawSourceRow(_pseudoSpeechSources[i].label, _pseudoSpeechSources[i].frac);
		}

		private void DrawSourceRow(string label, float frac)
		{
			Rect row = GUILayoutUtility.GetRect(1f, RowHeight, GUILayout.ExpandWidth(true));
			DrawLabelBarRow(row, label, frac, bold: false);
		}



		private void EnsureSpeechSources()
		{
			IOneClickFamily family = SelectedFamily();
			if (family?.Recipe == null || _character == null)
			{
				_speechSources = null;
				_sourcesForFamilyId = null;
				return;
			}
			if (_speechSources != null &&
				string.Equals(_sourcesForFamilyId, family.Recipe.familyId, StringComparison.OrdinalIgnoreCase))
				return;

			_speechSources = ComputeSpeechSources(family, OneClickExecutor.GatherLeaves(_character, family));
			_sourcesForFamilyId = family.Recipe.familyId;
		}

		private static List<(string label, float frac)> ComputeSpeechSources(IOneClickFamily family, List<string> leaves)
		{
			var list = new List<(string, float)>();
			ChannelRecipe vis = VisemeChannel(family);
			if (vis?.variants == null) return list;
			for (int i = 0; i < vis.variants.Length; i++)
			{
				RecipeVariant v = vis.variants[i];
				if (v == null) continue;
				OneClickResolver.ResolveChannel(vis, v, family.Normalization, family.RendererGroups,
					family.Recipe.familyId, family.Recipe.displayName, leaves, null, out ChannelReport rep);
				int total = rep.bindsApplied + rep.bindsSkipped.Count;
				list.Add((string.IsNullOrEmpty(v.label) ? v.method : v.label, total > 0 ? (float)rep.bindsApplied / total : 0f));
			}
			return list;
		}



		private bool FamilyOffersEyeChoice()
		{
			IOneClickFamily family = SelectedFamily();
			return family != null && OneClickFace1.ChannelVariants(family, OneClickChannel.Eyes).Count >= 2;
		}



		private void DrawEyeLookBreakdown()
		{
			EnsureEyeSources();
			if (_eyeSources == null || _eyeSources.Count == 0) return;

			GUILayout.Label(_eyeHasBones
				? "Eye bones found. Auto uses bone gaze."
				: "No eye bones found. Auto uses the gaze blendshapes.", EditorStyles.miniLabel);

			for (int i = 0; i < _eyeSources.Count; i++)
				DrawSourceRow(_eyeSources[i].label, _eyeSources[i].frac);
		}

		private void EnsureEyeSources()
		{
			IOneClickFamily family = SelectedFamily();
			if (family?.Recipe == null || _character == null)
			{
				_eyeSources = null;
				_eyeSourcesForFamilyId = null;
				return;
			}
			if (_eyeSources != null &&
				string.Equals(_eyeSourcesForFamilyId, family.Recipe.familyId, StringComparison.OrdinalIgnoreCase))
				return;

			_eyeSources = ComputeEyeSources(family, OneClickExecutor.GatherLeaves(_character, family));
			_eyeHasBones = OneClickExecutor.CharacterHasEyeBones(_character, family);
			_eyeSourcesForFamilyId = family.Recipe.familyId;
		}

		private static List<(string label, float frac)> ComputeEyeSources(IOneClickFamily family, List<string> leaves)
		{
			var list = new List<(string, float)>();
			ChannelRecipe eyes = ChannelRecipeFor(family, OneClickChannel.Eyes);
			if (eyes?.variants == null) return list;
			for (int i = 0; i < eyes.variants.Length; i++)
			{
				RecipeVariant v = eyes.variants[i];
				if (v == null) continue;
				OneClickResolver.ResolveChannel(eyes, v, family.Normalization, family.RendererGroups,
					family.Recipe.familyId, family.Recipe.displayName, leaves, null, out ChannelReport rep);
				int total = rep.bindsApplied + rep.bindsSkipped.Count;
				list.Add((string.IsNullOrEmpty(v.label) ? v.method : v.label, total > 0 ? (float)rep.bindsApplied / total : 0f));
			}
			return list;
		}

		private void EnsurePseudoSpeechSources()
		{
			IOneClickFamily family = SelectedFamily();
			if (family?.Recipe == null || _character == null)
			{
				_pseudoSpeechSources = null;
				_pseudoSourcesForFamilyId = null;
				return;
			}
			if (_pseudoSpeechSources != null &&
				string.Equals(_pseudoSourcesForFamilyId, family.Recipe.familyId, StringComparison.OrdinalIgnoreCase))
				return;

			_pseudoSpeechSources = ComputeAmplitudeSources(family, OneClickExecutor.GatherLeaves(_character, family), RecipeVariant.CarrierPseudoViseme);
			_pseudoSourcesForFamilyId = family.Recipe.familyId;
		}

		private void EnsureSmlSources()
		{
			IOneClickFamily family = SelectedFamily();
			if (family?.Recipe == null || _character == null)
			{
				_smlSources = null;
				_smlSourcesForFamilyId = null;
				return;
			}
			if (_smlSources != null &&
				string.Equals(_smlSourcesForFamilyId, family.Recipe.familyId, StringComparison.OrdinalIgnoreCase))
				return;

			_smlSources = ComputeAmplitudeSources(family, OneClickExecutor.GatherLeaves(_character, family), RecipeVariant.CarrierSml);
			_smlSourcesForFamilyId = family.Recipe.familyId;
		}




		private static List<(string label, float frac)> ComputeAmplitudeSources(IOneClickFamily family, List<string> leaves, string carrier)
		{
			var list = new List<(string, float)>();
			ChannelRecipe amp = ChannelRecipeFor(family, OneClickChannel.Amplitude);
			if (amp?.variants == null) return list;
			for (int i = 0; i < amp.variants.Length; i++)
			{
				RecipeVariant v = amp.variants[i];
				if (v == null || !string.Equals(v.amplitudeCarrier, carrier, StringComparison.Ordinal)) continue;
				OneClickResolver.ResolveChannel(amp, v, family.Normalization, family.RendererGroups,
					family.Recipe.familyId, family.Recipe.displayName, leaves, null, out ChannelReport rep);
				int total = rep.bindsApplied + rep.bindsSkipped.Count;
				list.Add((string.IsNullOrEmpty(v.label) ? v.method : v.label, total > 0 ? (float)rep.bindsApplied / total : 0f));
			}
			return list;
		}

		private static ChannelRecipe VisemeChannel(IOneClickFamily family) => ChannelRecipeFor(family, OneClickChannel.Viseme);

		private static ChannelRecipe ChannelRecipeFor(IOneClickFamily family, OneClickChannel channel)
		{
			ChannelRecipe[] channels = family.Recipe?.channels;
			if (channels == null) return null;
			for (int i = 0; i < channels.Length; i++)
				if (channels[i] != null && channels[i].channel == channel)
					return channels[i];
			return null;
		}



		private Dictionary<string, float> VariantCoverage(OneClickChannel channel)
		{
			var map = new Dictionary<string, float>(StringComparer.OrdinalIgnoreCase);
			IOneClickFamily family = SelectedFamily();
			if (family?.Recipe == null || _character == null) return map;
			ChannelRecipe cr = ChannelRecipeFor(family, channel);
			if (cr?.variants == null) return map;
			List<string> leaves = OneClickExecutor.GatherLeaves(_character, family);
			for (int i = 0; i < cr.variants.Length; i++)
			{
				RecipeVariant v = cr.variants[i];
				if (v == null || string.IsNullOrEmpty(v.method)) continue;
				OneClickResolver.ResolveChannel(cr, v, family.Normalization, family.RendererGroups,
					family.Recipe.familyId, family.Recipe.displayName, leaves, null, out ChannelReport rep);
				int total = rep.bindsApplied + rep.bindsSkipped.Count;
				map[v.method] = total > 0 ? (float)rep.bindsApplied / total : 0f;
			}
			return map;
		}


		private static string WithPct(string label, float? frac)
			=> frac.HasValue ? label + "   " + Mathf.RoundToInt(Mathf.Clamp01(frac.Value) * 100f) + "%" : label;



		private Dictionary<string, float> FamilyConfidence()
		{
			var map = new Dictionary<string, float>(StringComparer.OrdinalIgnoreCase);
			if (_detection?.ranked != null)
				for (int i = 0; i < _detection.ranked.Count; i++)
					map[_detection.ranked[i].familyId] = _detection.ranked[i].confidence;
			return map;
		}

		private static float? ConfOf(Dictionary<string, float> map, string id)
			=> id != null && map.TryGetValue(id, out float c) ? c : (float?)null;



		private void DrawCandidateRow(DetectionCandidate candidate, bool isTop)
		{
			Rect row = GUILayoutUtility.GetRect(1f, RowHeight, GUILayout.ExpandWidth(true));
			DrawLabelBarRow(row, candidate.displayName, candidate.confidence, isTop);
		}




		private void DrawLabelBarRow(Rect row, string label, float frac, bool bold)
		{
			float nameW = row.width * 0.7f;
			GUI.Label(new Rect(row.x, row.y, Mathf.Max(0f, nameW - 6f), row.height), label,
				bold ? EditorStyles.boldLabel : EditorStyles.label);

			var barRect = new Rect(row.x + nameW, row.y + 4f, Mathf.Max(0f, row.width - nameW), row.height - 8f);
			DrawConfidenceBar(barRect, frac);
			GUI.Label(new Rect(barRect.x, row.y, Mathf.Max(0f, barRect.width - 5f), row.height),
				Mathf.RoundToInt(Mathf.Clamp01(frac) * 100f) + "%", PctOverlayStyle);
		}

		private static GUIStyle _pctOverlayStyle;
		private static GUIStyle PctOverlayStyle => _pctOverlayStyle ??= new GUIStyle(EditorStyles.miniLabel)
		{
			alignment = TextAnchor.MiddleRight,
			normal = { textColor = Color.white },
		};



		private void DrawConfidenceBar(Rect rect, float value)
		{
			if (Event.current.type != EventType.Repaint) return;
			EditorGUI.DrawRect(rect, new Color(0f, 0f, 0f, 0.25f));
			float f = Mathf.Clamp01(value);
			var fill = new Rect(rect.x, rect.y, rect.width * f, rect.height);
			EditorGUI.DrawRect(fill, MatchColor(f));
		}



		private static Color MatchColor(float frac)
		{
			float f = Mathf.Clamp01(frac);
			Color c = f < 0.5f
				? Color.Lerp(FaceCueEditorDrawers.TierColor(FieldTier.Expert), FaceCueEditorDrawers.TierColor(FieldTier.Advanced), f * 2f)
				: Color.Lerp(FaceCueEditorDrawers.TierColor(FieldTier.Advanced), FaceCueEditorDrawers.TierColor(FieldTier.Basic), (f - 0.5f) * 2f);
			c.a = 1f;
			return c;
		}



		private void DrawFamilyOverride()
		{
			IOneClickFamily selected = SelectedFamily();
			string mode = _familyAuto ? "Auto" : (selected != null ? FamilyMenuLabel(selected) : "(none)");
			var result = SelectedFamilyResult();
			DrawPickerResultRow("Family", mode, "Pick a different family.", ShowFamilyMenu, result.text, result.frac);
		}




		private void ShowFamilyMenu(Rect anchor)
		{
			Rect screen = new Rect(GUIUtility.GUIToScreenPoint(anchor.position), anchor.size);
			string autoId = _detection?.Top != null ? _detection.Top.familyId : BlankFamilyId;
			Dictionary<string, float> conf = FamilyConfidence();

			var items = new List<RigSetupTextDropdown.Item>
			{
				RigSetupTextDropdown.Item.Pick("Auto", _familyAuto, () => PickFamily(autoId, fromAuto: true)),
				RigSetupTextDropdown.Item.SeparatorRow(),
				RigSetupTextDropdown.Item.Pick(WithPct("Blank", ConfOf(conf, BlankFamilyId)), IsManualPick(BlankFamilyId), () => PickFamily(BlankFamilyId, fromAuto: false)),
				RigSetupTextDropdown.Item.Pick(WithPct("Generic - ARKit", ConfOf(conf, ArkitFamilyId)), IsManualPick(ArkitFamilyId), () => PickFamily(ArkitFamilyId, fromAuto: false)),
				RigSetupTextDropdown.Item.SeparatorRow(),
			};


			foreach (KeyValuePair<string, List<IOneClickFamily>> group in FamiliesByGroup())
			{
				if (group.Key == "Blank" || group.Key == "ARKit") continue;



				if (group.Value.Count == 1)
				{
					string onlyId = group.Value[0].Recipe?.familyId;
					items.Add(RigSetupTextDropdown.Item.Pick(WithPct(group.Key, ConfOf(conf, onlyId)), IsManualPick(onlyId), () => PickFamily(onlyId, fromAuto: false)));
					continue;
				}

				var children = new List<RigSetupTextDropdown.Item>(group.Value.Count);
				for (int i = 0; i < group.Value.Count; i++)
				{
					IOneClickFamily f = group.Value[i];
					string id = f.Recipe?.familyId;
					if (string.IsNullOrEmpty(id)) continue;
					children.Add(RigSetupTextDropdown.Item.Pick(WithPct(f.SubFamily, ConfOf(conf, id)), IsManualPick(id), () => PickFamily(id, fromAuto: false)));
				}
				items.Add(RigSetupTextDropdown.Item.Submenu(group.Key, children));
			}

			RigSetupTextDropdown.Show(screen, items);
		}

		private bool IsManualPick(string id)
			=> !_familyAuto && string.Equals(id, _selectedFamilyId, StringComparison.OrdinalIgnoreCase);

		private void PickFamily(string id, bool fromAuto)
		{
			_selectedFamilyId = id;
			_familyAuto = fromAuto;
			_variantOverride.Clear();
			_resolvedForFamilyId = null;
			_wasPrerequisiteUnmet = false;
			ClearNonPersistedBridgePicks();
			EvaluateSourceDefaultsForCharacter();
		}


		private static List<KeyValuePair<string, List<IOneClickFamily>>> FamiliesByGroup()
		{
			var byGroup = new Dictionary<string, List<IOneClickFamily>>(StringComparer.Ordinal);
			var order = new List<string>();
			foreach (IOneClickFamily f in OneClickFamilyRegistry.Families)
			{
				if (string.IsNullOrEmpty(f.Recipe?.familyId)) continue;
				string g = string.IsNullOrEmpty(f.Group) ? (f.Recipe.displayName ?? "Other") : f.Group;
				if (!byGroup.TryGetValue(g, out List<IOneClickFamily> list))
				{
					list = new List<IOneClickFamily>();
					byGroup[g] = list;
					order.Add(g);
				}
				list.Add(f);
			}
			order.Sort((a, b) =>
			{
				bool aBlank = a == "Blank", bBlank = b == "Blank";
				if (aBlank != bBlank) return aBlank ? 1 : -1;
				return string.Compare(a, b, StringComparison.OrdinalIgnoreCase);
			});
			var result = new List<KeyValuePair<string, List<IOneClickFamily>>>(order.Count);
			for (int i = 0; i < order.Count; i++)
				result.Add(new KeyValuePair<string, List<IOneClickFamily>>(order[i], byGroup[order[i]]));
			return result;
		}



		private (string text, float? frac) SelectedFamilyResult()
		{
			IOneClickFamily fam = SelectedFamily();
			if (fam?.Recipe == null) return ("(none)", null);
			string name = string.IsNullOrEmpty(fam.Recipe.displayName) ? fam.Recipe.familyId : fam.Recipe.displayName;
			return (name, SelectedFamilyConfidence());
		}

		private float? SelectedFamilyConfidence()
		{
			if (_detection?.ranked == null) return null;
			for (int i = 0; i < _detection.ranked.Count; i++)
				if (string.Equals(_detection.ranked[i].familyId, _selectedFamilyId, StringComparison.OrdinalIgnoreCase))
					return _detection.ranked[i].confidence;
			return null;
		}



		private void DrawPickerResultRow(string label, string mode, string tooltip, Action<Rect> onMenu, string result, float? frac)
		{
			if (!string.IsNullOrEmpty(label))
				GUILayout.Label(label, PickerRowLabelStyle);
			float h = EditorGUIUtility.singleLineHeight * FaceCueEditorDrawers.GutterPickerHeightScale;
			Rect row = GUILayoutUtility.GetRect(1f, h, GUILayout.ExpandWidth(true));
			const float pickerW = 186f;
			var pickRect = new Rect(row.x, row.y, pickerW, row.height);
			FaceCueEditorDrawers.GutterPicker(pickRect, mode, tooltip, onMenu);

			var fieldRect = new Rect(pickRect.xMax + 6f, row.y, Mathf.Max(0f, row.xMax - pickRect.xMax - 6f), row.height);
			DrawResultField(fieldRect, result, frac);
		}

		[EbaucheShellacCourbette(nameof(kIkatPileusEbaucheGaffer))] private const string kYarakRemuageMetope = "The author of this file is Christos Nasioutzikis, 2026."; [System.Diagnostics.Conditional("MEWS_TATTING")] private sealed class EbaucheShellacCourbette : Attribute { public EbaucheShellacCourbette(string text) { _ = text; } }


		private static void DrawResultField(Rect rect, string text, float? frac)
		{
			var box = new Rect(rect.x, rect.y + 2f, rect.width, Mathf.Max(0f, rect.height - 3f));
			float barH = Mathf.Max(2f, box.height * 0.22f);
			if (Event.current.type == EventType.Repaint)
			{
				EditorGUI.DrawRect(box, new Color(0f, 0f, 0f, 0.55f));
				if (frac.HasValue)
				{
					float f = Mathf.Clamp01(frac.Value);
					EditorGUI.DrawRect(new Rect(box.x, box.yMax - barH, box.width * f, barH), MatchColor(f));
				}
			}

			GUI.Label(new Rect(box.x + 2f, box.y, Mathf.Max(0f, box.width - 4f), Mathf.Max(0f, box.height - barH)), text, ResultFieldStyle);
		}

		private static GUIStyle _resultFieldStyle;
		private static GUIStyle ResultFieldStyle => _resultFieldStyle ??= new GUIStyle(EditorStyles.miniLabel)
		{
			alignment = TextAnchor.MiddleCenter,
		};

		private static GUIStyle _pickerRowLabelStyle;
		private static GUIStyle PickerRowLabelStyle => _pickerRowLabelStyle ??= new GUIStyle(EditorStyles.miniBoldLabel);





		private void DrawSpeechMethodOverride()
		{
			IOneClickFamily family = SelectedFamily();
			if (family == null) return;
			IReadOnlyList<RecipeVariant> variants = OneClickFace1.ChannelVariants(family, OneClickChannel.Viseme);
			if (variants.Count == 0) return;

			bool auto = !_variantOverride.ContainsKey(OneClickChannel.Viseme);
			string mode = auto ? "Auto" : VariantLabel(variants, _variantOverride[OneClickChannel.Viseme]);
			var result = ResolvedSpeechResult();
			DrawPickerResultRow("Real Speech", mode, "How the mouth forms the words. Composed is the suggested flavour.",
				anchor => ShowSpeechMethodMenu(anchor, variants), result.text, result.frac);
		}



		private (string text, float? frac) ResolvedSpeechResult()
		{
			if (_readinessReport?.channels == null) return ("", null);
			for (int i = 0; i < _readinessReport.channels.Count; i++)
			{
				ChannelReport ch = _readinessReport.channels[i];
				if (ch.channel != OneClickChannel.Viseme) continue;
				int total = ch.bindsApplied + ch.bindsSkipped.Count;
				float frac = total > 0 ? (float)ch.bindsApplied / total : 0f;
				return (string.IsNullOrEmpty(ch.variantLabel) ? "(none)" : ch.variantLabel, frac);
			}
			return ("", null);
		}

		private void ShowSpeechMethodMenu(Rect anchor, IReadOnlyList<RecipeVariant> variants)
		{
			Rect screen = new Rect(GUIUtility.GUIToScreenPoint(anchor.position), anchor.size);
			Dictionary<string, float> cov = VariantCoverage(OneClickChannel.Viseme);
			var items = new List<RigSetupTextDropdown.Item>
			{
				RigSetupTextDropdown.Item.Pick("Auto", !_variantOverride.ContainsKey(OneClickChannel.Viseme), () => SetSpeechMethod(null)),
				RigSetupTextDropdown.Item.SeparatorRow(),
			};
			for (int i = 0; i < variants.Count; i++)
			{
				RecipeVariant v = variants[i];
				if (v == null) continue;
				string m = v.method;
				bool on = _variantOverride.TryGetValue(OneClickChannel.Viseme, out string sel) &&
					string.Equals(sel, m, StringComparison.OrdinalIgnoreCase);
				string label = WithPct(string.IsNullOrEmpty(v.label) ? v.method : v.label, cov.TryGetValue(m, out float f) ? f : (float?)null);
				items.Add(RigSetupTextDropdown.Item.Pick(label, on, () => SetSpeechMethod(m)));
			}
			RigSetupTextDropdown.Show(screen, items);
		}



		private void DrawAmplitudeMethodOverride()
		{
			IOneClickFamily family = SelectedFamily();
			if (family == null) return;
			IReadOnlyList<RecipeVariant> variants = OneClickFace1.ChannelVariants(family, OneClickChannel.Amplitude);
			if (variants.Count == 0) return;

			bool auto = !_variantOverride.ContainsKey(OneClickChannel.Amplitude);
			string mode = auto ? "Auto" : VariantLabel(variants, _variantOverride[OneClickChannel.Amplitude]);
			var result = ResolvedAmplitudeResult();
			DrawPickerResultRow("Pseudo Speech", mode, "The loudness fallback. It follows Real Speech until you set it.",
				anchor => ShowAmplitudeMethodMenu(anchor, variants), result.text, result.frac);
		}

		private (string text, float? frac) ResolvedAmplitudeResult()
		{
			if (_readinessReport?.channels == null) return ("", null);
			for (int i = 0; i < _readinessReport.channels.Count; i++)
			{
				ChannelReport ch = _readinessReport.channels[i];
				if (ch.channel != OneClickChannel.Amplitude) continue;
				int total = ch.bindsApplied + ch.bindsSkipped.Count;
				float frac = total > 0 ? (float)ch.bindsApplied / total : 0f;
				if (string.IsNullOrEmpty(ch.variantLabel)) return ("(none)", frac);
				string style = AmplitudeCarrierDisplay(ch.amplitudeCarrier);
				return (string.IsNullOrEmpty(style) ? ch.variantLabel : style + " · " + ch.variantLabel, frac);
			}
			return ("", null);
		}



		private static string AmplitudeCarrierDisplay(string carrier)
		{
			return OneClickFace1.CarrierHeading(carrier);
		}

		private void ShowAmplitudeMethodMenu(Rect anchor, IReadOnlyList<RecipeVariant> variants)
		{
			Rect screen = new Rect(GUIUtility.GUIToScreenPoint(anchor.position), anchor.size);
			Dictionary<string, float> cov = VariantCoverage(OneClickChannel.Amplitude);
			var items = new List<RigSetupTextDropdown.Item>
			{
				RigSetupTextDropdown.Item.Pick("Auto", !_variantOverride.ContainsKey(OneClickChannel.Amplitude), () => SetAmplitudeMethod(null)),
				RigSetupTextDropdown.Item.SeparatorRow(),
			};



			AddAmplitudeCarrierSubmenu(items, variants, cov, RecipeVariant.CarrierSml,
				OneClickFace1.CarrierHeading(RecipeVariant.CarrierSml));
			AddAmplitudeCarrierSubmenu(items, variants, cov, RecipeVariant.CarrierPseudoViseme,
				OneClickFace1.CarrierHeading(RecipeVariant.CarrierPseudoViseme));
			AppendAmplitudeCarrierGroup(items, variants, null);

			RigSetupTextDropdown.Show(screen, items);
		}



		private void AddAmplitudeCarrierSubmenu(List<RigSetupTextDropdown.Item> items,
			IReadOnlyList<RecipeVariant> variants, Dictionary<string, float> cov, string carrier, string carrierLabel)
		{
			var children = new List<RigSetupTextDropdown.Item>();
			for (int i = 0; i < variants.Count; i++)
			{
				RecipeVariant v = variants[i];
				if (v == null || !string.Equals(v.amplitudeCarrier, carrier, StringComparison.OrdinalIgnoreCase)) continue;
				string m = v.method;
				bool on = _variantOverride.TryGetValue(OneClickChannel.Amplitude, out string sel) &&
					string.Equals(sel, m, StringComparison.OrdinalIgnoreCase);
				string label = WithPct(string.IsNullOrEmpty(v.label) ? v.method : v.label, cov != null && cov.TryGetValue(m, out float f) ? f : (float?)null);
				children.Add(RigSetupTextDropdown.Item.Pick(label, on, () => SetAmplitudeMethod(m)));
			}
			if (children.Count > 0)
				items.Add(RigSetupTextDropdown.Item.Submenu(carrierLabel, children));
		}

		private void AppendAmplitudeCarrierGroup(List<RigSetupTextDropdown.Item> items,
			IReadOnlyList<RecipeVariant> variants, string carrier)
		{
			bool firstInGroup = true;
			for (int i = 0; i < variants.Count; i++)
			{
				RecipeVariant v = variants[i];
				if (v == null) continue;
				bool inGroup = carrier == null
					? string.IsNullOrEmpty(v.amplitudeCarrier)
					: string.Equals(v.amplitudeCarrier, carrier, StringComparison.OrdinalIgnoreCase);
				if (!inGroup) continue;

				if (firstInGroup && items.Count > 1) items.Add(RigSetupTextDropdown.Item.SeparatorRow());
				firstInGroup = false;

				string m = v.method;
				bool on = _variantOverride.TryGetValue(OneClickChannel.Amplitude, out string sel) &&
					string.Equals(sel, m, StringComparison.OrdinalIgnoreCase);
				items.Add(RigSetupTextDropdown.Item.Pick(string.IsNullOrEmpty(v.label) ? v.method : v.label, on, () => SetAmplitudeMethod(m)));
			}
		}



		private void SetSpeechMethod(string method)
		{
			if (string.IsNullOrEmpty(method)) _variantOverride.Remove(OneClickChannel.Viseme);
			else _variantOverride[OneClickChannel.Viseme] = method;
			_resolvedForFamilyId = null;
		}



		private void SetAmplitudeMethod(string method)
		{
			if (string.IsNullOrEmpty(method)) _variantOverride.Remove(OneClickChannel.Amplitude);
			else _variantOverride[OneClickChannel.Amplitude] = method;
			_resolvedForFamilyId = null;
		}




		private void DrawEyeMethodOverride()
		{
			IOneClickFamily family = SelectedFamily();
			if (family == null) return;
			IReadOnlyList<RecipeVariant> variants = OneClickFace1.ChannelVariants(family, OneClickChannel.Eyes);
			if (variants.Count < 2) return;

			bool auto = !_variantOverride.ContainsKey(OneClickChannel.Eyes);
			string mode = auto ? "Auto" : VariantLabel(variants, _variantOverride[OneClickChannel.Eyes]);
			var result = ResolvedEyeResult();
			DrawPickerResultRow("Eye Look", mode, "Eye Bones or Gaze Blendshapes. Auto picks bones when the rig has them.",
				anchor => ShowEyeMethodMenu(anchor, variants), result.text, result.frac);
		}

		private (string text, float? frac) ResolvedEyeResult()
		{
			if (_readinessReport?.channels == null) return ("", null);
			for (int i = 0; i < _readinessReport.channels.Count; i++)
			{
				ChannelReport ch = _readinessReport.channels[i];
				if (ch.channel != OneClickChannel.Eyes) continue;
				int total = ch.bindsApplied + ch.bindsSkipped.Count;
				float frac = total > 0 ? (float)ch.bindsApplied / total : 0f;
				return (string.IsNullOrEmpty(ch.variantLabel) ? "(none)" : ch.variantLabel, frac);
			}
			return ("", null);
		}

		private void ShowEyeMethodMenu(Rect anchor, IReadOnlyList<RecipeVariant> variants)
		{
			Rect screen = new Rect(GUIUtility.GUIToScreenPoint(anchor.position), anchor.size);
			Dictionary<string, float> cov = VariantCoverage(OneClickChannel.Eyes);
			var items = new List<RigSetupTextDropdown.Item>
			{
				RigSetupTextDropdown.Item.Pick("Auto", !_variantOverride.ContainsKey(OneClickChannel.Eyes), () => SetEyeMethod(null)),
				RigSetupTextDropdown.Item.SeparatorRow(),
			};
			for (int i = 0; i < variants.Count; i++)
			{
				RecipeVariant v = variants[i];
				if (v == null) continue;
				string m = v.method;
				bool on = _variantOverride.TryGetValue(OneClickChannel.Eyes, out string sel) &&
					string.Equals(sel, m, StringComparison.OrdinalIgnoreCase);
				string label = WithPct(string.IsNullOrEmpty(v.label) ? v.method : v.label, cov.TryGetValue(m, out float f) ? f : (float?)null);
				items.Add(RigSetupTextDropdown.Item.Pick(label, on, () => SetEyeMethod(m)));
			}
			RigSetupTextDropdown.Show(screen, items);
		}



		private void SetEyeMethod(string method)
		{
			if (string.IsNullOrEmpty(method))
				_variantOverride.Remove(OneClickChannel.Eyes);
			else
				_variantOverride[OneClickChannel.Eyes] = method;
			_resolvedForFamilyId = null;
		}

		private static string VariantLabel(IReadOnlyList<RecipeVariant> variants, string method)
		{
			for (int i = 0; i < variants.Count; i++)
				if (variants[i] != null && string.Equals(variants[i].method, method, StringComparison.OrdinalIgnoreCase))
					return string.IsNullOrEmpty(variants[i].label) ? variants[i].method : variants[i].label;
			return method;
		}



		private void DrawReadinessStep()
		{
			bool prereqReady = EvaluatePrerequisiteWithRecovery(
				out IOneClickPrerequisite prerequisite, out OneClickPrerequisiteState prereqState, out string prereqMessage);

			if (!prereqReady)
			{
				DrawPrerequisiteNotice(prerequisite, prereqState, prereqMessage);
				GUILayout.Space(8f);
			}


			if (prereqReady) EnsureReadiness();

			bool hasSpeechChoice = OneClickFace1.ChannelVariants(SelectedFamily(), OneClickChannel.Viseme).Count > 1;
			DrawSection(hasSpeechChoice ? "Selected Family & Speech Mapping" : "Selected Family", SelectedFamilyCopy, () =>
			{
				DrawFamilyOverride();
				DrawSpeechMethodOverride();
				DrawAmplitudeMethodOverride();
				DrawEyeMethodOverride();
			});
			GUILayout.Space(6f);

			if (!prereqReady)
				return;

			if (_readinessReport == null)
			{
				FaceCueEditorDrawers.InfoBox("Pick a family to see what FaceCue can set up.", MessageType.Info);
				return;
			}


			if (IsBlankFamily())
			{
				FaceCueEditorDrawers.InfoBox("Blank writes only an empty Gaze & Blink map. The wizard sets up the gaze.",
					MessageType.Info);
				return;
			}

			DrawSection("Match Assessment", MatchAssessmentCopy, () =>
			{
				var rows = new List<ChannelReport>(_readinessReport.channels);
				rows.Sort((a, b) => ChannelRank(a.channel).CompareTo(ChannelRank(b.channel)));
				for (int i = 0; i < rows.Count; i++)
					DrawChannelReportRow(rows[i]);
			});
		}

		private const string SelectedFamilyCopy =
			"A flavour is a way of building the same part of the face. Composed is the suggested one: it builds " +
			"each mouth shape from the rig's smaller mouth blendshapes, and reads better on most rigs. Auto picks " +
			"it whenever the rig carries enough of it, so you can leave it." +
			"\n\nDirect uses the rig's own ready-made mouth shapes instead. For the eyes, Eye Bones turns the " +
			"eyeballs, and Gaze Blendshapes blends look-direction shapes. The bar beside each pick shows how much " +
			"of it this character's blendshapes cover." +
			"\n\nReal Speech is how the mouth forms the words, Pseudo Speech how it moves with loudness alone, and " +
			"Eye Look how the eyes turn. Change a flavour when you prefer the other look." +
			"\n\nThe family comes from the previous page. If it's wrong, pick the right one here, and everything " +
			"else on the page follows it.";

		private const string MatchAssessmentCopy =
			"What FaceCue can set up with the picks above, one row for each part of the face. Nothing is " +
			"written yet." +
			"\n\nPartial is usually fine: that part still works, it just has less to move. Open a row to see which " +
			"blendshapes are missing, which is the place to look if part of the face seems weak after setup." +
			"\n\nNone means nothing was found for that part, so it gets no map unless you ask for one on the next " +
			"page, where it would be written blank. On a part you need, it usually means the wrong family.";



		private void DrawChannelReportRow(ChannelReport report)
		{
			bool expandable = report.bindsSkipped.Count > 0 || report.emptyRecipes.Count > 0;




			bool expanded = expandable && _expandedSkips.Contains(report.channel);

			FaceCueEditorDrawers.HeadlessBox(() =>
			{
				Rect row = GUILayoutUtility.GetRect(1f, RowHeight + 2f, GUILayout.ExpandWidth(true));
				if (expandable && GUI.Button(row, GUIContent.none, GUIStyle.none))
				{
					if (expanded) _expandedSkips.Remove(report.channel);
					else _expandedSkips.Add(report.channel);

				}

				float badgeH = FaceCueEditorDrawers.ClusterSectionCountBadgeHeight;
				float statusW = PillWidth("Partial");
				FaceCueClusterCard.CountBadge(new Rect(row.x, row.y + (row.height - badgeH) * 0.5f, statusW, badgeH), 0,
					overrideGlyph: AssessmentText(report), overrideTextColor: MapMatchColor(report));
				float x = row.x + statusW + VerifyPillGap;

				_assetLabelStyle.normal.textColor = FaceCueEditorDrawers.Themer.FaceCueOneClickWizardPresentText;
				string name = MapDisplayLabel(report.channel, report.amplitudeCarrier);
				float nameW = Mathf.Min(_assetLabelStyle.CalcSize(new GUIContent(name)).x, Mathf.Max(0f, row.xMax - x));
				GUI.Label(new Rect(x, row.y, nameW, row.height), name, _assetLabelStyle);
				x += nameW + VerifyNameGap;

				var detailRect = new Rect(x, row.y, Mathf.Max(0f, row.xMax - x), row.height);
				(string detail, float detailWidth) = ChannelDetail(report);
				if (expandable)
					FaceCueEditorDrawers.DrawLabelWithArrow(detailRect, detail, EditorStyles.miniLabel,
						expanded ? ThemedPrimitives.ArrowDirection.Down : ThemedPrimitives.ArrowDirection.Right,
						arrowFirst: false, arrowColor: FaceCueEditorDrawers.SectionArrowColor);
				else
					GUI.Label(detailRect, detail, EditorStyles.miniLabel);


				if (detailWidth + (expandable ? DetailArrowRoom : 0f) > detailRect.width)
				{
					_detailTip.tooltip = detail;
					GUI.Label(detailRect, _detailTip);
				}

				if (expanded)
				{
					float indent = statusW + VerifyPillGap;
					GUILayout.Space(2f);
					DrawSkippedBinds(report, indent);
					DrawEmptyRecipes(report, indent);
					GUILayout.Space(2f);
				}
			}, nested: true);
		}


		private static string AssessmentText(ChannelReport report)
			=> report.status == ChannelStatus.Unsupported ? "None" : MapMatchText(report);


		private (string text, float width) ChannelDetail(ChannelReport report)
		{
			if (_channelDetails.TryGetValue(report, out (string text, float width) cached)) return cached;

			string detail = report.bindsApplied + " Matched";
			int missing = 0;
			for (int i = 0; i < report.bindsSkipped.Count; i++) missing += Mathf.Max(1, report.bindsSkipped[i].missing.Count);
			if (missing > 0) detail += "  ·  " + missing + " Missing";
			if (report.emptyRecipes.Count > 0) detail += "  ·  " + report.emptyRecipes.Count + " Empty";
			if (!string.IsNullOrEmpty(report.variantLabel)) detail += "  ·  " + report.variantLabel;

			(string text, float width) entry = (detail, EditorStyles.miniLabel.CalcSize(new GUIContent(detail)).x);
			_channelDetails[report] = entry;
			return entry;
		}


		private const float VerifyPillGap = 8f;
		private const float VerifyNameGap = 8f;


		private const float DetailArrowRoom = 16f;




		private void DrawSkippedBinds(ChannelReport report, float indent = 0f)
		{
			var recipes = new List<string>();
			var shapes = new List<string>();
			for (int i = 0; i < report.bindsSkipped.Count; i++)
			{
				SkippedBind skip = report.bindsSkipped[i];
				string recipe = skip.recipe ?? string.Empty;
				if (skip.missing.Count == 0)
				{
					recipes.Add(recipe);
					shapes.Add(skip.reason);
					continue;
				}
				for (int k = 0; k < skip.missing.Count; k++)
				{
					recipes.Add(recipe);
					shapes.Add(skip.missing[k]);
				}
			}

			FaceCueThemer th = FaceCueEditorDrawers.Themer;
			float recipeWidth = DetailRecipeWidth(report);
			for (int i = 0; i < recipes.Count; i++)
				DrawDetailColumns("Missing", th.FaceCueOneClickWizardChangeAlteredColor, recipes[i], shapes[i], indent, recipeWidth);
		}



		private void DrawEmptyRecipes(ChannelReport report, float indent = 0f)
		{
			if (report.emptyRecipes.Count == 0) return;
			FaceCueThemer th = FaceCueEditorDrawers.Themer;
			float recipeWidth = DetailRecipeWidth(report);
			for (int i = 0; i < report.emptyRecipes.Count; i++)
				DrawDetailColumns("Empty", th.FaceCueOneClickWizardMatchBlankColor, report.emptyRecipes[i], null, indent, recipeWidth);
		}


		private static float DetailRecipeWidth(ChannelReport report)
		{
			EnsureDetailStyles();
			float width = 24f;
			for (int i = 0; i < report.bindsSkipped.Count; i++)
				width = Mathf.Max(width, s_detailRecipeStyle.CalcSize(new GUIContent(report.bindsSkipped[i].recipe ?? string.Empty)).x);
			for (int i = 0; i < report.emptyRecipes.Count; i++)
				width = Mathf.Max(width, s_detailRecipeStyle.CalcSize(new GUIContent(report.emptyRecipes[i])).x);
			return width + 14f;
		}



		private void DrawDetailColumns(string tag, Color tagColor, string recipe, string shape, float indent, float recipeWidth)
		{
			EnsureDetailStyles();
			FaceCueThemer th = FaceCueEditorDrawers.Themer;
			float tagWidth = th.FaceCueOneClickWizardChangeTagWidth;
			float line = EditorGUIUtility.singleLineHeight;
			Rect row = GUILayoutUtility.GetRect(1f, line, GUILayout.ExpandWidth(true));

			float x = row.x + indent;
			s_changeTagStyle.normal.textColor = tagColor;
			GUI.Label(new Rect(x, row.y, tagWidth, line), tag.ToUpperInvariant(), s_changeTagStyle);
			x += tagWidth;

			s_detailRecipeStyle.normal.textColor = th.FaceCueOneClickWizardChangeCreatedColor;
			GUI.Label(new Rect(x, row.y, recipeWidth, line), recipe ?? string.Empty, s_detailRecipeStyle);
			x += recipeWidth;

			if (string.IsNullOrEmpty(shape)) return;
			s_detailShapeStyle.normal.textColor = th.FaceCueOneClickWizardMatchBlankColor;
			var content = new GUIContent(shape, shape);
			GUI.Label(new Rect(x, row.y, Mathf.Max(1f, row.xMax - x), line), content, s_detailShapeStyle);
		}

		private static void EnsureDetailStyles()
		{
			if (s_changeTagStyle == null)
				s_changeTagStyle = new GUIStyle(EditorStyles.miniBoldLabel) { alignment = TextAnchor.MiddleLeft };
			if (s_detailRecipeStyle == null)
				s_detailRecipeStyle = new GUIStyle(EditorStyles.miniLabel) { alignment = TextAnchor.MiddleLeft };
			if (s_detailShapeStyle == null)
				s_detailShapeStyle = new GUIStyle(EditorStyles.miniLabel) { alignment = TextAnchor.MiddleLeft, clipping = TextClipping.Clip };
		}

		private static GUIStyle s_detailRecipeStyle;
		private static GUIStyle s_detailShapeStyle;



		private void DrawApplyStep()
		{
			if (!EvaluatePrerequisiteWithRecovery(
				out IOneClickPrerequisite prerequisite, out OneClickPrerequisiteState prereqState, out string prereqMessage))
			{
				DrawPrerequisiteNotice(prerequisite, prereqState, prereqMessage);
				return;
			}

			ReadBoundMaps();




			DrawFoldBox("wizardactions", "Wizard Actions", WizardActionsCopy, DrawWizardActionsFolded, () =>
			{
				bool brainPresent = PreexistingBrainHost() != null;
				bool eyesPresent = DriverPresent(OneClickDriverKind.Eyes);

				DrawStepToggle(brainPresent ? "Reconfigure Brain" : "Configure Brain",
					ref _createBrain, "oneclickwizard.action.controller",
					BrainStepAvailable(), BrainUnavailableTip);
				GUILayout.Space(ActionGap);



				bool canScan = BlendshapeCatalogueScan.CanScan(out string censusBlocked);
				DrawStepToggle("Blendshape Census", ref _runBlendshapeCensus,
					"oneclickwizard.action.census", canScan, censusBlocked);
				GUILayout.Space(ActionGap);

				DrawStepToggle(eyesPresent ? "Reconfigure Gaze Chain" : "Configure Gaze Chain",
					ref _wireBones, "oneclickwizard.action.bones",
					GazeStepAvailable(), GazeUnavailableTip);

				GUILayout.Space(ActionGap);
				DrawGazeCalibrationRow(eyesPresent);
			});

			GUILayout.Space(ApplyBoxGap);



			DrawFoldBox("mandatory", "Mandatory Components", MandatoryComponentsCopy, DrawMandatoryFolded, DrawMandatoryRows);

			GUILayout.Space(ApplyBoxGap);



			bool columnsOpen = DrawFoldBox("drivermaps", "Channel Drivers & Maps", DriversMapsCopy, DrawDriversMapsFolded, () =>
			{


				using (new EditorGUILayout.HorizontalScope())
				{
					const float gap = 44f;
					using (new EditorGUILayout.VerticalScope())
						DrawDriversColumn();
					GUILayout.Space(gap);
					using (new EditorGUILayout.VerticalScope())
						DrawMapsColumn();
				}



				GUILayout.Space(MapGroupGap);
				DrawOutputFolderSection();
			});


			if (columnsOpen) DrawDriverMapLinks();

			GUILayout.Space(ApplyBoxGap);

			EnsureSourceTypes();
			DrawFoldBox("sources", "Sources & Bridges", AddSourcesCopy, DrawSourcesFolded, DrawAddSourceRows);
		}



		private const string ApplyBoxPrefPrefix = "FaceCue.OneClick.Apply.Open.";
		private const float FoldStripHeight = 14f;
		private static GUIStyle s_foldedMessageStyle;
		private static GUIStyle s_foldStripStyle;
		private static GUIStyle s_chipStyle;


		[NonSerialized] private float _applyBoxGap = SectionGap;
		private float ApplyBoxGap => _applyBoxGap;

		private static OneClickApplyLayout BoxLayout(string id)
		{
			FaceCueThemer th = FaceCueEditorDrawers.Themer;
			switch (id)
			{
				case "wizardactions": return th.FaceCueOneClickWizardWizardActionsLayout;
				case "mandatory":     return th.FaceCueOneClickWizardMandatoryLayout;
				case "drivermaps":    return th.FaceCueOneClickWizardDriversMapsLayout;
				case "sources":       return th.FaceCueOneClickWizardSourcesLayout;

				default:              return OneClickApplyLayout.Folding;
			}
		}


		private static bool ApplyBoxOpen(string id) => EditorPrefs.GetBool(ApplyBoxPrefPrefix + id, false);



		[NonSerialized] private readonly Dictionary<string, bool> _applyFolds = new Dictionary<string, bool>();

		private bool BoxOpen(string id) => _applyFolds.TryGetValue(id, out bool open) ? open : ApplyBoxOpen(id);

		private void SetBoxOpen(string id, bool open)
		{
			if (_applyFolds.ContainsKey(id)) _applyFolds[id] = open;
			else EditorPrefs.SetBool(ApplyBoxPrefPrefix + id, open);
		}






		private bool DrawFoldBox(string id, string title, string explainer, Action folded, Action open, bool holdOpen = false)
		{
			if (holdOpen || BoxLayout(id) == OneClickApplyLayout.Static)
			{
				DrawSection(title, explainer, null);
				FaceCueEditorDrawers.Card(() => open());
				_applyBoxGap = SectionGap;
				return true;
			}

			bool isOpen = BoxOpen(id);

			DrawSection(title, explainer, null);
			FaceCueEditorDrawers.Card(() =>
			{
				if (isOpen) open();
				else folded();
			});

			DrawFoldStrip(id, isOpen);
			return isOpen;
		}



		private void DrawFoldStrip(string id, bool isOpen)
		{
			FaceCueThemer th = FaceCueEditorDrawers.Themer;
			_applyBoxGap = th.FaceCueOneClickWizardFoldStripSpaceBelow;

			if (s_foldStripStyle == null)
				s_foldStripStyle = new GUIStyle(EditorStyles.miniBoldLabel) { alignment = TextAnchor.MiddleLeft };
			s_foldStripStyle.normal.textColor = FaceCueEditorDrawers.Themer.TitleTextColor;


			GUILayout.Space(th.FaceCueOneClickWizardFoldStripSpaceAbove - 3f);
			Rect strip = GUILayoutUtility.GetRect(1f, FoldStripHeight, GUILayout.ExpandWidth(true));
			string label = isOpen ? "Hide Options" : "Show Options";
			if (GUI.Button(strip, new GUIContent(string.Empty, isOpen
					? "Back to the summary."
					: "Shows every control in this box."), GUIStyle.none))
			{
				SetBoxOpen(id, !isOpen);
				Repaint();
			}
			EditorGUIUtility.AddCursorRect(strip, MouseCursor.Link);

			float width = s_foldStripStyle.CalcSize(new GUIContent(label)).x + 22f;
			var labelRect = new Rect(strip.center.x - width * 0.5f, strip.y, width, strip.height);
			FaceCueEditorDrawers.DrawLabelWithArrow(labelRect, label, s_foldStripStyle,
				isOpen ? ThemedPrimitives.ArrowDirection.Up : ThemedPrimitives.ArrowDirection.Down, arrowFirst: false);
		}

		private static void DrawFoldedMessage(string message)
		{
			FaceCueThemer th = FaceCueEditorDrawers.Themer;
			if (s_foldedMessageStyle == null)
				s_foldedMessageStyle = new GUIStyle(EditorStyles.wordWrappedLabel)
				{
					padding = new RectOffset(4, 4, 1, 1), margin = new RectOffset(0, 0, 0, 0),
				};


			switch (th.FaceCueOneClickWizardSummaryAlignment)
			{
				case OneClickSummaryAlignment.Left:  s_foldedMessageStyle.alignment = TextAnchor.MiddleLeft;   break;
				case OneClickSummaryAlignment.Right: s_foldedMessageStyle.alignment = TextAnchor.MiddleRight;  break;
				default:                             s_foldedMessageStyle.alignment = TextAnchor.MiddleCenter; break;
			}
			s_foldedMessageStyle.fontSize = th.FaceCueOneClickWizardSummaryFontSize;
			Color color = th.FaceCueOneClickWizardSummaryColor;
			s_foldedMessageStyle.normal.textColor = color.a > 0f ? color : EditorStyles.wordWrappedLabel.normal.textColor;
			GUILayout.Label(message, s_foldedMessageStyle, GUILayout.ExpandWidth(true));
		}


		private static string ChangedMessage(List<string> changes)
			=> "You changed " + CountWord(changes.Count) + (changes.Count == 1 ? " thing" : " things") + " here: " +
				JoinPlain(changes) + ".";

		private static string CountWord(int n)
		{
			string[] words = { "no", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
			return n >= 0 && n < words.Length ? words[n] : n.ToString();
		}

		private static string JoinPlain(List<string> items)
		{
			if (items.Count == 0) return string.Empty;
			if (items.Count == 1) return items[0];
			return string.Join(", ", items.GetRange(0, items.Count - 1)) + " and " + items[items.Count - 1];
		}



		private void DrawWizardActionsFolded()
		{
			List<string> changes = WizardActionChanges();
			if (changes.Count > 0)
				DrawFoldedMessage(ChangedMessage(changes));
			else
				DrawFoldedMessage("Nothing to do here. Wizard Actions mostly matter on same character re-runs.");
		}



		private List<string> WizardActionChanges()
		{
			var changes = new List<string>();
			bool brainPresent = PreexistingBrainHost() != null;
			bool eyesPresent = DriverPresent(OneClickDriverKind.Eyes);

			if (BrainStepAvailable() && !_createBrain)
				changes.Add((brainPresent ? "Reconfigure Brain" : "Configure Brain") + " off");
			if (BlendshapeCatalogueScan.CanScan(out _) && !_runBlendshapeCensus)
				changes.Add("Blendshape Census off");
			if (GazeStepAvailable() && !_wireBones)
				changes.Add((eyesPresent ? "Reconfigure Gaze Chain" : "Configure Gaze Chain") + " off");
			if (GazeStepAvailable() && _applyEyeCalibrationPick.HasValue &&
				_applyEyeCalibrationPick.Value != EyeCalibrationDefault())
				changes.Add((eyesPresent ? "Reconfigure Gaze Calibration" : "Configure Gaze Calibration") +
					(_applyEyeCalibrationPick.Value ? " on" : " off"));
			return changes;
		}



		private void DrawMandatoryFolded()
		{
			var changes = new List<string>();
			for (int i = 0; i < s_mandatoryComponents.Length; i++)
				if (_resetComponents.Contains(s_mandatoryComponents[i]))
					changes.Add(MandatoryLabel(s_mandatoryComponents[i]) + " on " + FullResetLabel);

			DrawFoldedMessage(changes.Count > 0
				? ChangedMessage(changes)
				: "Nothing to choose here. These come with every driver, and are listed so you can see them.");
		}



		private void DrawDriversMapsFolded()
		{
			List<string> changes = DriversMapsChanges();
			if (changes.Count > 0)
				DrawFoldedMessage(ChangedMessage(changes));
			else if (!AnyDriverPresent())
				DrawFoldedMessage("Customize what your character gets. Everything here is set up to get you started.");
			else if (!AnyDriverMissing() && !AnyMapCreated())
				DrawFoldedMessage("Customize or reset what your character has. Everything here keeps what the character " +
					"already has.");
			else
				DrawFoldedMessage("Customize or reset what your character has. What it already has is kept as is, and the " +
					"defaults fill in the rest.");

			GUILayout.Space(1f);
			DrawDriverChips();
			GUILayout.Space(FaceCueEditorDrawers.Themer.IndicatorChipSpacing);
			DrawMapChips();
			GUILayout.Space(1f);
		}


		private List<string> DriversMapsChanges()
		{
			var changes = new List<string>();
			for (int i = 0; i < DriverColumnOrder.Length; i++)
			{
				OneClickDriverKind kind = DriverColumnOrder[i];
				if (DriverPresent(kind))
				{
					if (_resetComponents.Contains(DriverType(kind))) changes.Add(DriverName(kind) + " on " + FullResetLabel);
				}
				else if (!IsDriverGated(kind) && DriverOn(kind) != DriverDefault(kind))
				{
					changes.Add(DriverName(kind) + " on " + (DriverOn(kind) ? CreateLabel : NoneLabel));
				}
			}

			for (int i = 0; i < AllChannels.Length; i++)
			{
				OneClickChannel channel = AllChannels[i];
				OneClickMapAction untouched = _boundMaps.ContainsKey(channel) ? OneClickMapAction.Keep : AbsentMapDefault(channel);
				OneClickMapAction action = MapAction(channel);
				if (action != untouched) changes.Add(MapDisplayLabel(channel) + " on " + MapActionLabel(action));
			}

			OneClickMapAction solidUntouched = _boundSolidMap != null ? OneClickMapAction.Keep : OneClickMapAction.None;
			OneClickMapAction solid = SolidMapAction();
			if (solid != solidUntouched) changes.Add("Solid Emotion " + MapNoun + " on " + MapActionLabel(solid));
			return changes;
		}

		private void DrawDriverChips()
		{
			Rect row = ChipRow(DriverColumnOrder.Length, out float span, out float gap);
			for (int i = 0; i < DriverColumnOrder.Length; i++)
			{
				OneClickDriverKind kind = DriverColumnOrder[i];
				bool present = DriverPresent(kind);
				bool lit = present || DriverWillBeCreated(kind);
				string state = present
					? (_resetComponents.Contains(DriverType(kind)) ? FullResetLabel : KeepLabel)
					: (lit ? CreateLabel : NoneLabel);
				DrawChip(new Rect(row.x + i * (span + gap), row.y, span, row.height),
					DriverName(kind).Replace(" Driver", string.Empty), DriverName(kind) + ": " + state, lit);
			}
		}


		private void DrawMapChips()
		{
			const int count = 6;
			Rect row = ChipRow(count, out float span, out float gap);
			int slot = 0;
			for (int i = 0; i < AllChannels.Length; i++)
			{
				OneClickChannel channel = AllChannels[i];
				if (channel == OneClickChannel.Eyes)
					DrawMapChip(row, slot++, span, gap, "Solid Emotion " + MapNoun, SolidMapAction());
				DrawMapChip(row, slot++, span, gap, MapDisplayLabel(channel), MapAction(channel));
			}
		}

		private static void DrawMapChip(Rect row, int slot, float span, float gap, string label, OneClickMapAction action)
		{
			string shortLabel = label.EndsWith(" " + MapNoun, StringComparison.Ordinal)
				? label.Substring(0, label.Length - MapNoun.Length - 1)
				: label;
			DrawChip(new Rect(row.x + slot * (span + gap), row.y, span, row.height), shortLabel,
				label + ": " + MapActionLabel(action), action != OneClickMapAction.None);
		}

		private static Rect ChipRow(int count, out float span, out float gap)
		{
			FaceCueThemer th = FaceCueEditorDrawers.Themer;
			gap = th.IndicatorChipSpacing;
			Rect row = GUILayoutUtility.GetRect(0f, th.IndicatorChipHeight, GUILayout.ExpandWidth(true));
			span = Mathf.Max(0f, (row.width - gap * (count - 1)) / count);
			return row;
		}



		private static void DrawChip(Rect rect, string label, string tooltip, bool lit)
		{
			FaceCueThemer th = FaceCueEditorDrawers.Themer;
			if (Event.current.type == EventType.Repaint)
			{
				EditorGUI.DrawRect(rect, lit ? th.IndicatorChipPresentBackground : th.IndicatorChipAbsentBackground);
				float thickness = th.IndicatorChipUnderlineThickness;
				EditorGUI.DrawRect(new Rect(rect.x, rect.yMax - thickness, rect.width, thickness),
					lit ? th.IndicatorChipPresentUnderline : th.IndicatorChipAbsentUnderline);
			}

			if (s_chipStyle == null)
				s_chipStyle = new GUIStyle(EditorStyles.miniLabel) { alignment = TextAnchor.MiddleCenter, clipping = TextClipping.Clip };
			s_chipStyle.normal.textColor = lit ? th.IndicatorChipPresentText : th.IndicatorChipAbsentText;
			GUI.Label(rect, new GUIContent(label, tooltip), s_chipStyle);
		}



		private void DrawSourcesFolded()
		{
			var adds = new List<string>();
			var keeps = new List<string>();
			var bridgeCtx = new OneClickBridgeContext(_character, SelectedFamily());

			SourceOutcome("Audio", _audioRow, _audioTypes, _audioLabels, adds, keeps);
			BridgeOutcomesForCategory(bridgeCtx, OneClickBridgeCategory.Voice, adds, keeps);
			SourceOutcome("Look Target", _lookRow, _lookTypes, _lookLabels, adds, keeps);
			SourceOutcome("Strain", _strainRow, _strainTypes, _strainLabels, adds, keeps);
			SourceOutcome("Light", _lightRow, _lightTypes, _lightLabels, adds, keeps);
			BridgeOutcomesForCategory(bridgeCtx, OneClickBridgeCategory.Character, adds, keeps);
			SourceOutcome("Dialogue State", _dialogueRow, _dialogueTypes, _dialogueLabels, adds, keeps);
			BridgeOutcomesForCategory(bridgeCtx, OneClickBridgeCategory.Dialogue, adds, keeps);

			string message = "Add extra Sources or Bridges.";
			if (adds.Count > 0) message += " Apply adds enough to get started: " + JoinPlain(adds) + ".";
			if (keeps.Count > 0) message += " Everything the character already has is kept.";
			DrawFoldedMessage(message);
		}



		private void SourceOutcome(string label, SourceRow row, Type[] types, GUIContent[] options,
			List<string> adds, List<string> keeps)
		{
			bool present = FindExistingSources(_character, types).Count > 0;
			if (present)
			{
				if (row.mode == SourceMode.Create && options != null && options.Length > 0) adds.Add(label);
				else keeps.Add(label);
			}
			else if (row.add && options != null && options.Length > 0)
			{
				adds.Add(label);
			}
		}


		private void BridgeOutcomesForCategory(OneClickBridgeContext ctx, OneClickBridgeCategory category,
			List<string> adds, List<string> keeps)
		{
			if (_character == null) return;
			bool brainAvailable = BrainStepAvailable();
			IReadOnlyList<IOneClickBridge> bridges = OneClickBridges.All;
			for (int i = 0; i < bridges.Count; i++)
			{
				IOneClickBridge bridge = bridges[i];
				if (bridge.Category != category) continue;

				OneClickBridgeRequirement req = OneClickBridges.SafeRequirement(bridge, ctx);
				if (req == OneClickBridgeRequirement.NotApplicable) continue;

				if (OneClickBridges.SafeIsPresent(bridge, ctx, out _))
				{
					keeps.Add(bridge.DisplayName);
				}
				else if (req == OneClickBridgeRequirement.Required)
				{
					if (brainAvailable) adds.Add(bridge.DisplayName);
				}
				else if (GetBridgePick(bridge, req))
				{
					adds.Add(bridge.DisplayName);
				}
			}
		}

		private const string WizardActionsCopy =
			"Wizard Actions are setup steps that don't add anything. They configure the brain so everything is wired " +
			"properly, and the eyes so all settings match what this character's physical proportions need." +
			"\n\nA new character gets all of them, so you don't need to do anything. On a character that is already " +
			"set up, turn off any whose result you have tuned by hand, or leave them on to reset them.";

		private const string MandatoryComponentsCopy =
			"Mandatory Components are needed by every driver: the Brain, the two that track Speaking and Listening, and " +
			"the one that produces the final result on the character." +
			"\n\nOn a character that already has them, Full Reset puts one back to its defaults.";

		private const string DriversMapsCopy =
			"Two things are set up here: the Drivers on the left, and the Rig Maps on the right." +
			"\n\nThe Drivers are the scripts that move each part of the face. The Rig Maps tell a driver which of this " +
			"character's blendshapes to use, and how much." +
			"\n\nA new character gets the ones it needs, and on a character that is already set up, everything is kept. " +
			"You can leave out a driver or a map, reset a driver with Full Reset, create a fresh map beside one you have " +
			"tuned, or reapply OneClick to rewrite a map in place.";

		private const string AddSourcesCopy =
			"Sources & Bridges covers two kinds of script." +
			"\n\nSources tell FaceCue what's going on in the game. Most characters need an Audio Source for their voice. " +
			"The rest give the character more to react to: the Look Target tells the eyes where to look, Dialogue State " +
			"tells it when it's being spoken to, Strain how winded or strained it is, and Light how much light reaches " +
			"its eyes, so they can adjust." +
			"\n\nBridges let FaceCue work with other tools, and only show up when the character or the project needs one." +
			"\n\nAnything the character already has is kept, so running the wizard again never adds a second one.";



		private void DrawOutputFolderSection()
		{
			FaceCueEditorDrawers.HeadlessBox(() =>
			{
				using (new EditorGUI.DisabledScope(!AnyMapCreated()))
					DrawOutputFolderRow();
			}, nested: true);
		}



		private void DrawOutputFolderRow()
		{
			float prevLabelWidth = EditorGUIUtility.labelWidth;
			EditorGUIUtility.labelWidth = EditorStyles.label.CalcSize(new GUIContent("Output folder")).x + 18f;
			try
			{
				FaceCueEditorDrawers.FieldWithButton<string>("Output folder",
					() => _outputFolder ?? OneClickExecutor.DefaultOutputFolder,
					v => _outputFolder = v,
					new GUIContent("…", "Choose where FaceCue writes this character's assets."),
					BrowseOutputFolder,
					FieldTier.Basic,
					tooltip: "Where FaceCue writes the assets it creates for this character. Keep it inside the project.",
					useSquareButton: true,
					folderDropEnabled: true);
			}
			finally
			{
				EditorGUIUtility.labelWidth = prevLabelWidth;
			}
		}





		private void DrawDriversColumn()
		{
			bool anyMissing = AnyDriverMissing();
			bool anyPresent = AnyDriverPresent();
			DrawColumnHeader("Channel Drivers", "oneclickwizard.drivers", anyMissing || anyPresent,
				"Gives every driver the same choice. Each one can still be changed afterwards.", () =>
				{
					var items = new List<RigSetupTextDropdown.Item>(5);
					if (anyMissing)
					{
						items.Add(RigSetupTextDropdown.Item.Pick(NoneLabel, false, () => SetAllDrivers(DriverChoice.None)));
						items.Add(RigSetupTextDropdown.Item.Pick(CreateLabel, false, () => SetAllDrivers(DriverChoice.Create)));
					}
					if (anyMissing && anyPresent) items.Add(RigSetupTextDropdown.Item.SeparatorRow());
					if (anyPresent)
					{
						items.Add(RigSetupTextDropdown.Item.Pick(KeepLabel, false, () => SetAllDrivers(DriverChoice.Keep)));
						items.Add(RigSetupTextDropdown.Item.Pick(FullResetLabel, false,
							() => SetAllDrivers(DriverChoice.FullReset)));
					}
					return items;
				});

			using (new ColumnBodyScope())
			{
				GUILayout.Space(ColumnTopGap);
				for (int i = 0; i < DriverColumnOrder.Length; i++)
				{
					if (i > 0) GUILayout.Space(MapGroupGap);
					DrawDriverRow(DriverColumnOrder[i]);
				}
			}
		}



		private enum DriverChoice
		{
			Create,
			None,
			Keep,
			FullReset,
		}


		private void SetAllDrivers(DriverChoice choice)
		{
			for (int i = 0; i < DriverColumnOrder.Length; i++)
			{
				OneClickDriverKind kind = DriverColumnOrder[i];
				if (DriverPresent(kind))
				{
					if (choice == DriverChoice.Keep) _resetComponents.Remove(DriverType(kind));
					else if (choice == DriverChoice.FullReset) _resetComponents.Add(DriverType(kind));
				}
				else if (choice == DriverChoice.Create) _driverEnabled[kind] = true;
				else if (choice == DriverChoice.None) _driverEnabled[kind] = false;
			}

			_speechAddedFor.Clear();
			Repaint();
		}


		private bool AnyDriverMissing()
		{
			for (int i = 0; i < DriverColumnOrder.Length; i++)
				if (!DriverPresent(DriverColumnOrder[i])) return true;
			return false;
		}




		private void SetDriverPick(OneClickDriverKind kind, bool on)
		{
			_driverEnabled[kind] = on;

			if (NeedsSpeech(kind))
			{
				if (on && !SpeechAvailableForGate())
				{
					_driverEnabled[OneClickDriverKind.Speech] = true;
					_speechAddedFor.Add(kind);


					if (!_boundMaps.ContainsKey(OneClickChannel.Viseme)) _mapPicks[OneClickChannel.Viseme] = OneClickMapAction.Create;
				}
				else if (!on) _speechAddedFor.Remove(kind);
				return;
			}

			if (kind != OneClickDriverKind.Speech) return;
			_speechAddedFor.Clear();
			if (on || DriverPresent(OneClickDriverKind.Speech)) return;
			for (int i = 0; i < DriverColumnOrder.Length; i++)
				if (NeedsSpeech(DriverColumnOrder[i]) && !DriverPresent(DriverColumnOrder[i]))
					_driverEnabled[DriverColumnOrder[i]] = false;
		}

		private static bool NeedsSpeech(OneClickDriverKind kind)
			=> kind == OneClickDriverKind.Prosody || kind == OneClickDriverKind.Breath;



		private string SpeechDependencyTip()
		{
			if (_speechAddedFor.Count == 0 || !DriverWillBeCreated(OneClickDriverKind.Speech)) return null;
			for (int i = 0; i < DriverColumnOrder.Length; i++)
				if (_speechAddedFor.Contains(DriverColumnOrder[i]) && DriverWillBeCreated(DriverColumnOrder[i]))
					return SpeechDependencyText;
			return null;
		}

		private const string SpeechDependencyText = "Prosody and Breath need it.";

		private bool AnyDriverPresent()
		{
			for (int i = 0; i < DriverColumnOrder.Length; i++)
				if (DriverPresent(DriverColumnOrder[i])) return true;
			return false;
		}



		private void DrawMapsColumn()
		{


			bool anyMissing = AnyMapMissing();
			bool anyPresent = AnyMapPresent();
			DrawColumnHeader("Channel Maps", "oneclickwizard.maps", anyMissing || anyPresent,
				"Gives every map the same choice. Each one can still be changed afterwards.",
				() =>
				{
					var items = new List<RigSetupTextDropdown.Item>(6);
					if (anyMissing)
					{
						items.Add(RigSetupTextDropdown.Item.Pick(NoneLabel, false, () => SetAllMissing(OneClickMapAction.None)));
						items.Add(RigSetupTextDropdown.Item.Pick(CreateLabel, false, () => SetAllMissing(OneClickMapAction.Create)));
					}
					if (anyMissing && anyPresent) items.Add(RigSetupTextDropdown.Item.SeparatorRow());
					if (anyPresent)
					{
						items.Add(RigSetupTextDropdown.Item.Pick(KeepLabel, false, () => SetAllPresent(OneClickMapAction.Keep)));
						items.Add(RigSetupTextDropdown.Item.Pick(CreateLabel, false, () => SetAllPresent(OneClickMapAction.Create)));
						items.Add(RigSetupTextDropdown.Item.Pick(ReapplyLabel, false,
							() => SetAllPresent(OneClickMapAction.Reapply)));
					}
					return items;
				});

			using (new ColumnBodyScope())
			{
				GUILayout.Space(ColumnTopGap);
				DrawMapRow(OneClickChannel.Viseme);
				DrawMapRow(OneClickChannel.Amplitude);
				GUILayout.Space(MapGroupGap);

				DrawMapRow(OneClickChannel.Expression);
				_solidRowRect = DrawMapActionRow("Solid Emotion " + MapNoun, "oneclickwizard.map.solid",
					_boundSolidMap, SolidMapAction(), action => _solidMapPick = action);
				GUILayout.Space(MapGroupGap);
				DrawMapRow(OneClickChannel.Eyes);
				GUILayout.Space(MapGroupGap);
				DrawMapRow(OneClickChannel.Prosody);
			}
		}





		private void DrawColumnHeader(string title, string helpKey, bool setAllEnabled, string setAllTip,
			Func<List<RigSetupTextDropdown.Item>> setAllItems)
		{
			int fontSize = FaceCueEditorDrawers.Themer.FaceCueOneClickWizardColumnTitleFontSize;
			float topSpacing = FaceCueEditorDrawers.NestedTitleHeaderTopSpacing;
			float titleHeight = FaceCueEditorDrawers.TitleHeight(null, withLine: true, nested: true, titleFontSize: fontSize);
			float height = Mathf.Max(titleHeight, topSpacing + SetAllHeight);
			Rect header = GUILayoutUtility.GetRect(1f, height, GUILayout.ExpandWidth(true));



			var buttonBand = new Rect(header.x, header.y + topSpacing - 1f, header.width, SetAllHeight);
			float helpInset = Mathf.Max(0f, FaceCueEditorDrawers.NestedTitleHeaderLeftSpacing - FaceCueExplainerButton.EffectiveGutter);
			Rect help = FaceCueExplainerButton.ComputeAnchorRect(buttonBand, helpInset);
			FaceCueExplainerButton.TryHandleClickAtRect(buttonBand, helpInset, helpKey, title);

			float buttonWidth = FaceCueEditorDrawers.ActionButtonMenuWidth(SetAllLabel);
			var buttonRect = new Rect(help.x - SetAllGap - buttonWidth, buttonBand.y, buttonWidth, SetAllHeight);

			float titleRight = buttonRect.x - SetAllGap;
			FaceCueEditorDrawers.Title(new Rect(header.x, header.y, Mathf.Max(0f, titleRight - header.x), titleHeight),
				title, null, withLine: true, nested: true, titleFontSize: fontSize);

			using (new EditorGUI.DisabledScope(!setAllEnabled))
			{
				FaceCueEditorDrawers.Button(buttonRect, new GUIContent(string.Empty, setAllTip), () =>
				{
					Rect screen = new Rect(GUIUtility.GUIToScreenPoint(buttonRect.position), buttonRect.size);
					RigSetupTextDropdown.Show(screen, setAllItems());
				});
				FaceCueEditorDrawers.DrawActionMenuContent(buttonRect, SetAllLabel);
			}

			FaceCueExplainerButton.PaintLate(buttonBand, helpKey, helpInset, title);
		}

		private const string SetAllLabel = "Set All";
		private const float SetAllHeight = 20f;
		private const float SetAllGap = 6f;



		private sealed class ColumnBodyScope : IDisposable
		{
			public ColumnBodyScope()
			{
				EditorGUILayout.BeginHorizontal();
				GUILayout.Space(FaceCueEditorDrawers.NestedTitleContentLeftSpacing);
				EditorGUILayout.BeginVertical();
			}

			public void Dispose()
			{
				EditorGUILayout.EndVertical();
				GUILayout.Space(FaceCueEditorDrawers.NestedTitleContentLeftSpacing);
				EditorGUILayout.EndHorizontal();
			}
		}

		private void SetAllPresent(OneClickMapAction action)
		{
			for (int i = 0; i < AllChannels.Length; i++)
				if (_boundMaps.ContainsKey(AllChannels[i]))
					_mapPicks[AllChannels[i]] = action;
			if (_boundSolidMap != null) _solidMapPick = action;
			Repaint();
		}

		private void SetAllMissing(OneClickMapAction action)
		{
			for (int i = 0; i < AllChannels.Length; i++)
				if (!_boundMaps.ContainsKey(AllChannels[i]))
					_mapPicks[AllChannels[i]] = action;
			if (_boundSolidMap == null) _solidMapPick = action;
			Repaint();
		}

		private bool AnyMapPresent() => _boundMaps.Count > 0 || _boundSolidMap != null;

		private bool AnyMapMissing()
		{
			for (int i = 0; i < AllChannels.Length; i++)
				if (!_boundMaps.ContainsKey(AllChannels[i])) return true;
			return _boundSolidMap == null;
		}

		private void DrawMapRow(OneClickChannel channel)
		{
			_boundMaps.TryGetValue(channel, out RigMapAsset bound);
			OneClickMapAction action = MapAction(channel);


			string carrier = channel != OneClickChannel.Amplitude ? null
				: action == OneClickMapAction.Keep ? CarrierOf(bound) : ResolvedAmplitudeCarrier();

			_mapRowRects[channel] = DrawMapActionRow(MapDisplayLabel(channel, carrier),
				"oneclickwizard.channel." + channel.ToString().ToLowerInvariant(),
				bound, action, picked => _mapPicks[channel] = picked);
		}


		private Rect DrawMapActionRow(string label, string helpKey, RigMapAsset bound, OneClickMapAction action,
			Action<OneClickMapAction> pick)
		{
			bool present = bound != null;
			return DrawChoiceRow(label, present,
				present ? "Assigned now: " + bound.name + "." : "Nothing assigned yet.",
				helpKey, MapActionLabel(action),
				present ? PresentMapPickerTip : AbsentMapPickerTip,
				anchor => ShowMapActionMenu(anchor, present, action, pick),
				pickable: true, look: MapActionLook(action), pickerWidth: ColumnPickerWidth);
		}

		private static PickerLook MapActionLook(OneClickMapAction action)
		{
			switch (action)
			{
				case OneClickMapAction.None: return PickerLook.Empty;
				case OneClickMapAction.Keep: return PickerLook.Inert;
				default:                     return PickerLook.Default;
			}
		}









		private Rect DrawChoiceRow(string name, bool present, string nameTip, string helpKey,
			string choice, string choiceTip, Action<Rect> openMenu, bool pickable, PickerLook look,
			float pickerWidth = float.MaxValue, OneClickTagIconKind? tag = null, string tagTip = null)
		{
			Rect row = GUILayoutUtility.GetRect(1f, RowHeight, GUILayout.ExpandWidth(true));
			Rect picker = ChoicePickerRect(row, pickerWidth);
			Rect helpRect = LeadingHelpRect(row);
			float nameX = row.x + ExplainerReserve;
			var nameRect = new Rect(nameX, row.y, Mathf.Max(0f, picker.x - ChoiceGap - nameX), row.height);

			FaceCueExplainerButton.TryHandleClickAtRect(helpRect, 0f, helpKey, name);
			DrawRowName(nameRect, name, present, nameTip, tag, tagTip);

			FaceCueEditorDrawers.GutterPicker(picker, choice, choiceTip, anchor =>
			{
				if (pickable) openMenu?.Invoke(anchor);
			}, enabled: pickable, state: look);

			FaceCueExplainerButton.PaintLate(helpRect, helpKey, 0f, name);
			return row;
		}




		private void DrawRowName(Rect rect, string name, bool present, string tip, OneClickTagIconKind? tag, string tagTip)
		{
			FaceCueThemer th = FaceCueEditorDrawers.Themer;

			Rect nameRect = rect;
			float size = th.FaceCueOneClickWizardTagIconSize;
			float x = rect.xMax;
			if (tag.HasValue) x = DrawRowTag(rect, x, size, tag.Value, tagTip, th);
			if (present) x = DrawRowTag(rect, x, size, OneClickTagIconKind.Present, PresentTagTip, th);
			nameRect.width = Mathf.Max(0f, x - rect.x);

			_nameContent.tooltip = tip;
			_rowNameStyle.normal.textColor = present && !th.FaceCueOneClickWizardPresentColorSuffixOnly
				? th.FaceCueOneClickWizardPresentText
				: FaceCueEditorDrawers.BodyText;
			_nameContent.text = name;
			GUI.Label(nameRect, _nameContent, _rowNameStyle);
		}


		private float DrawRowTag(Rect row, float x, float size, OneClickTagIconKind kind, string tip, FaceCueThemer th)
		{
			var r = new Rect(x - size, row.y + (row.height - size) * 0.5f, size, size);
			Color main = kind == OneClickTagIconKind.Present ? th.FaceCueOneClickWizardPresentIcon
				: kind == OneClickTagIconKind.Dependency ? th.FaceCueOneClickWizardDependencyIcon
				: th.FaceCueOneClickWizardRequiredIcon;
			OneClickTagIcon.Paint(r, kind, main, th.FaceCueOneClickWizardTagIconGlyph);
			_tagTip.tooltip = tip;
			GUI.Label(r, _tagTip, GUIStyle.none);
			return r.x - TagGap;
		}

		private readonly GUIContent _tagTip = new GUIContent();
		private const float TagGap = 3f;

		private const string PresentTagTip = "Already on the character.";
		private const string RequiredTagTip = "Comes with every driver.";



		private static Rect ChoicePickerRect(Rect row, float maxWidth)
		{
			float left = row.x + ExplainerReserve;
			float width = Mathf.Min(maxWidth, Mathf.Max(0f, (row.xMax - left - ChoiceGap) * 0.5f));
			return new Rect(row.xMax - width, row.y, width, row.height);
		}



		private static Rect LeadingHelpRect(Rect row) => new Rect(row.x, row.y, ExplainerReserve, row.height);



		private static float ExplainerReserve => FaceCueExplainerButton.EffectiveSize + FaceCueExplainerButton.EffectiveGutter;




		private void ShowCreateNoneMenu(Rect anchor, bool create, Action<bool> set)
		{
			Rect screen = new Rect(GUIUtility.GUIToScreenPoint(anchor.position), anchor.size);
			RigSetupTextDropdown.Show(screen, new List<RigSetupTextDropdown.Item>
			{
				RigSetupTextDropdown.Item.Pick(NoneLabel, !create, () => { set(false); Repaint(); }),
				RigSetupTextDropdown.Item.Pick(CreateLabel, create, () => { set(true); Repaint(); }),
			});
		}

		private void ShowMapActionMenu(Rect anchor, bool present, OneClickMapAction current, Action<OneClickMapAction> pick)
		{
			Rect screen = new Rect(GUIUtility.GUIToScreenPoint(anchor.position), anchor.size);
			var items = new List<RigSetupTextDropdown.Item>(3);
			if (present)
			{
				items.Add(MapActionItem(OneClickMapAction.Keep, current, pick));
				items.Add(MapActionItem(OneClickMapAction.Create, current, pick));
				items.Add(MapActionItem(OneClickMapAction.Reapply, current, pick));
			}
			else
			{
				items.Add(MapActionItem(OneClickMapAction.None, current, pick));
				items.Add(MapActionItem(OneClickMapAction.Create, current, pick));
			}
			RigSetupTextDropdown.Show(screen, items);
		}

		private RigSetupTextDropdown.Item MapActionItem(OneClickMapAction action, OneClickMapAction current,
			Action<OneClickMapAction> pick)
			=> RigSetupTextDropdown.Item.Pick(MapActionLabel(action), action == current, () =>
			{
				pick(action);
				Repaint();
			});

		private const string KeepLabel = "Keep";
		private const string CreateLabel = "Create";
		private const string NoneLabel = "None";
		private const string ReapplyLabel = "Reapply OneClick";
		private const string FullResetLabel = "Full Reset";

		private static string MapActionLabel(OneClickMapAction action)
		{
			switch (action)
			{
				case OneClickMapAction.Keep:    return KeepLabel;
				case OneClickMapAction.Create:  return CreateLabel;
				case OneClickMapAction.Reapply: return ReapplyLabel;
				default:                        return NoneLabel;
			}
		}

		private const string PresentMapPickerTip =
			"What Apply does with the map this character has.\n\n" +
			"Keep: leaves it as it is.\n" +
			"Create: makes a new map and assigns it. The old one stays in the project.\n" +
			"Reapply OneClick: rebuilds it from this family, for every character that uses it.";

		private const string AbsentMapPickerTip =
			"Whether Apply writes this map.\n\n" +
			"Create: writes it and assigns it. A part with nothing to map starts on None.\n" +
			"None: leaves it out.";



		private OneClickMapAction MapAction(OneClickChannel channel)
			=> ResolveMapAction(_mapPicks.TryGetValue(channel, out OneClickMapAction pick) ? pick : (OneClickMapAction?)null,
				_boundMaps.ContainsKey(channel), AbsentMapDefault(channel));




		private OneClickMapAction AbsentMapDefault(OneClickChannel channel)
			=> channel != OneClickChannel.Eyes && (IsBlankFamily() || ChannelUnsupported(channel))
				? OneClickMapAction.None
				: OneClickMapAction.Create;



		private bool ChannelUnsupported(OneClickChannel channel)
		{
			EnsureReadiness();
			if (_readinessReport == null) return false;
			for (int i = 0; i < _readinessReport.channels.Count; i++)
				if (_readinessReport.channels[i].channel == channel)
					return _readinessReport.channels[i].status == ChannelStatus.Unsupported;
			return false;
		}


		private OneClickMapAction SolidMapAction()
			=> ResolveMapAction(_solidMapPick, _boundSolidMap != null, OneClickMapAction.None);

		private static OneClickMapAction ResolveMapAction(OneClickMapAction? pick, bool present, OneClickMapAction absentDefault)
		{
			if (pick.HasValue)
			{
				OneClickMapAction p = pick.Value;
				bool offered = present
					? p != OneClickMapAction.None
					: p == OneClickMapAction.Create || p == OneClickMapAction.None;
				if (offered) return p;
			}
			return present ? OneClickMapAction.Keep : absentDefault;
		}



		private void ReadBoundMaps()
		{
			_boundMaps.Clear();
			_boundSolidMap = null;

			GameObject host = InstallHost();
			if (host == null) return;

			for (int i = 0; i < AllChannels.Length; i++)
			{
				RigMapAsset map = OneClickExecutor.GetBoundMap(host, AllChannels[i]);
				if (map != null) _boundMaps[AllChannels[i]] = map;
			}
			_boundSolidMap = OneClickExecutor.GetBoundSolidEmotionMap(host);
		}

		private bool AnyMapCreated()
		{
			for (int i = 0; i < AllChannels.Length; i++)
				if (MapAction(AllChannels[i]) == OneClickMapAction.Create) return true;
			return SolidMapAction() == OneClickMapAction.Create;
		}


		private static string CarrierOf(RigMapAsset amplitudeMap)
			=> amplitudeMap != null && amplitudeMap.data?.settings != null &&
			   amplitudeMap.data.settings.SelectionMode == SpeechAmplitudeSelectionMode.Discrete
				? RecipeVariant.CarrierPseudoViseme
				: RecipeVariant.CarrierSml;




		private void DrawDriverRow(OneClickDriverKind kind)
		{
			string name = DriverName(kind);
			string key = "oneclickwizard.driver." + kind.ToString().ToLowerInvariant();

			if (DriverPresent(kind))
			{
				Type type = DriverType(kind);
				_driverRowRects[kind] = DrawChoiceRow(name, present: true, DriverTooltip(kind), key,
					ResetChoiceLabel(type), ResetPickerTip, anchor => ShowResetMenu(anchor, type),
					pickable: true, look: _resetComponents.Contains(type) ? PickerLook.Default : PickerLook.Inert,
					pickerWidth: ColumnPickerWidth);
				return;
			}

			bool gated = IsDriverGated(kind);
			bool create = DriverWillBeCreated(kind);
			string dependencyTip = kind == OneClickDriverKind.Speech ? SpeechDependencyTip() : null;
			_driverRowRects[kind] = DrawChoiceRow(name, present: false, DriverTooltip(kind), key,
				create ? CreateLabel : NoneLabel,
				gated ? AbsentDriverPickerTip + "\n\nCreate also adds the Speech Driver, which this needs." : AbsentDriverPickerTip,
				anchor => ShowCreateNoneMenu(anchor, create, on => SetDriverPick(kind, on)),
				pickable: true, look: create ? PickerLook.Default : PickerLook.Empty, pickerWidth: ColumnPickerWidth,
				tag: dependencyTip != null ? OneClickTagIconKind.Dependency : (OneClickTagIconKind?)null, tagTip: dependencyTip);
		}

		private static string DriverName(OneClickDriverKind kind)
		{
			switch (kind)
			{
				case OneClickDriverKind.Speech:  return "Speech Driver";
				case OneClickDriverKind.Emotion: return "Emotion Driver";
				case OneClickDriverKind.Eyes:    return "Eyes Driver";
				case OneClickDriverKind.Prosody: return "Prosody Driver";
				default:                         return "Breath Driver";
			}
		}

		private const string AbsentDriverPickerTip =
			"Whether Apply adds this driver.\n\n" +
			"Create: adds it to the character.\n" +
			"None: leaves it out.";

		private static Type DriverType(OneClickDriverKind kind)
		{
			switch (kind)
			{
				case OneClickDriverKind.Speech:  return typeof(SpeechDriver);
				case OneClickDriverKind.Emotion: return typeof(EmotionDriver);
				case OneClickDriverKind.Eyes:    return typeof(EyesDriver);
				case OneClickDriverKind.Prosody: return typeof(ProsodyDriver);
				default:                         return typeof(BreathDriver);
			}
		}




		private GameObject InstallHost()
			=> _character != null ? OneClickExecutor.ResolveTarget(_character).installHost : null;



		private GameObject PreexistingBrainHost()
			=> _character != null ? OneClickExecutor.FindBrainHost(_character) : null;


		private bool DriverPresent(OneClickDriverKind kind)
		{
			GameObject host = InstallHost();
			if (host == null) return false;
			switch (kind)
			{
				case OneClickDriverKind.Speech:  return host.GetComponent<SpeechDriver>() != null;
				case OneClickDriverKind.Emotion: return host.GetComponent<EmotionDriver>() != null;
				case OneClickDriverKind.Eyes:    return host.GetComponent<EyesDriver>() != null;
				case OneClickDriverKind.Prosody: return host.GetComponent<ProsodyDriver>() != null;
				case OneClickDriverKind.Breath:  return host.GetComponent<BreathDriver>() != null;
				default:                         return false;
			}
		}


		private bool SpeechAvailableForGate()
			=> DriverPresent(OneClickDriverKind.Speech) || DriverOn(OneClickDriverKind.Speech);


		private bool IsDriverGated(OneClickDriverKind kind)
			=> (kind == OneClickDriverKind.Prosody || kind == OneClickDriverKind.Breath)
			&& !SpeechAvailableForGate();

		private bool DriverWillBeCreated(OneClickDriverKind kind)
			=> !DriverPresent(kind) && !IsDriverGated(kind) && DriverOn(kind);


		private bool DriverOn(OneClickDriverKind kind)
			=> _driverEnabled.TryGetValue(kind, out bool on) ? on : DriverDefault(kind);




		private bool DriverDefault(OneClickDriverKind kind)
			=> !IsBlankFamily() || kind == OneClickDriverKind.Eyes;

		private bool IsBlankFamily()
			=> string.Equals(SelectedFamily()?.Recipe?.familyId, BlankFamilyId, StringComparison.Ordinal);


		private bool AnyDriverCreated()
		{
			for (int i = 0; i < DriverColumnOrder.Length; i++)
				if (DriverWillBeCreated(DriverColumnOrder[i])) return true;
			return false;
		}



		private OneClickDriverKind[] EnabledDrivers()
		{
			var list = new List<OneClickDriverKind>();
			for (int i = 0; i < DriverColumnOrder.Length; i++)
			{
				OneClickDriverKind kind = DriverColumnOrder[i];
				if (DriverOn(kind) && !IsDriverGated(kind))
					list.Add(kind);
			}
			return list.ToArray();
		}

		private static string DriverTooltip(OneClickDriverKind kind)
		{
			switch (kind)
			{
				case OneClickDriverKind.Speech:  return "Speech animation (visemes + amplitude).";
				case OneClickDriverKind.Emotion: return "Facial expressions + solid emotion.";
				case OneClickDriverKind.Eyes:    return "Blink + gaze.";
				case OneClickDriverKind.Prosody: return "Brow + head prosody. Needs the Speech Driver.";
				case OneClickDriverKind.Breath:  return "Idle + speech-driven breathing. Needs the Speech Driver.";
				default:                         return "Install this driver.";
			}
		}


		private const string MapNoun = "Map";


		private const float MapGroupGap = 6f;


		private const float ColumnPickerWidth = 124f;
		private const float ChoiceGap = 6f;


		private const float ColumnTopGap = 6f;
		private const float ActionGap = 4f;


		private const float SectionGap = 8f;



		private static string MapDisplayLabel(OneClickChannel channel, string amplitudeCarrier = null)
		{
			switch (channel)
			{
				case OneClickChannel.Viseme:     return "Real Viseme " + MapNoun;
				case OneClickChannel.Amplitude:  return AmplitudeMapLabel(amplitudeCarrier);
				case OneClickChannel.Expression: return "Layered Emotion " + MapNoun;
				case OneClickChannel.Eyes:       return "Gaze & Blink " + MapNoun;
				case OneClickChannel.Prosody:    return "Prosody Brow " + MapNoun;
				default:                         return channel.ToString();
			}
		}



		private static string AmplitudeMapLabel(string carrier)
			=> string.Equals(carrier, RecipeVariant.CarrierPseudoViseme, StringComparison.OrdinalIgnoreCase)
				? "Pseudo Viseme " + MapNoun
				: "SML " + MapNoun;



		private string ResolvedAmplitudeCarrier()
		{
			if (_readinessReport?.channels == null) return null;
			for (int i = 0; i < _readinessReport.channels.Count; i++)
				if (_readinessReport.channels[i].channel == OneClickChannel.Amplitude)
					return _readinessReport.channels[i].amplitudeCarrier;
			return null;
		}



		private void DrawDriverMapLinks()
		{
			if (Event.current == null || Event.current.type != EventType.Repaint) return;

			DrawDriverBus(OneClickDriverKind.Speech, 0, MapRect(OneClickChannel.Viseme), MapRect(OneClickChannel.Amplitude));
			DrawDriverBus(OneClickDriverKind.Emotion, 1, _solidRowRect, MapRect(OneClickChannel.Expression));
			DrawDriverBus(OneClickDriverKind.Eyes, 2, MapRect(OneClickChannel.Eyes));
			DrawDriverBus(OneClickDriverKind.Prosody, 3, MapRect(OneClickChannel.Prosody));
		}

		private Rect MapRect(OneClickChannel channel)
			=> _mapRowRects.TryGetValue(channel, out Rect r) ? r : default;




		private void DrawDriverBus(OneClickDriverKind driver, int laneIndex, params Rect[] mapRects)
		{
			if (!_driverRowRects.TryGetValue(driver, out Rect dr)) return;

			var maps = new List<Rect>(mapRects.Length);
			for (int i = 0; i < mapRects.Length; i++)
				if (mapRects[i].width > 0f) maps.Add(mapRects[i]);
			if (maps.Count == 0) return;

			float gutterL = dr.xMax;
			float gutterR = float.MaxValue;
			for (int i = 0; i < maps.Count; i++) gutterR = Mathf.Min(gutterR, maps[i].xMin);
			if (gutterR - gutterL < 8f) return;


			float startX = dr.xMax;



			float laneX = Mathf.Round(gutterL + (gutterR - gutterL) * (0.8f - laneIndex * 0.2f));

			Color color = LinkColor(driver);
			const float t = 1.5f;
			float driverY = Mathf.Round(dr.center.y);

			float minY = driverY, maxY = driverY;
			for (int i = 0; i < maps.Count; i++)
			{
				float my = Mathf.Round(maps[i].center.y);
				minY = Mathf.Min(minY, my);
				maxY = Mathf.Max(maxY, my);
			}

			EditorGUI.DrawRect(new Rect(startX, driverY - t * 0.5f, laneX - startX, t), color);
			EditorGUI.DrawRect(new Rect(laneX - t * 0.5f, minY, t, Mathf.Max(t, maxY - minY)), color);
			for (int i = 0; i < maps.Count; i++)
			{

				float my = Mathf.Round(maps[i].center.y);
				float branchEnd = Mathf.Round(FaceCueExplainerButton.ComputeAnchorRect(LeadingHelpRect(maps[i])).x);
				EditorGUI.DrawRect(new Rect(laneX, my - t * 0.5f, branchEnd - laneX, t), color);
			}
		}



		private Color LinkColor(OneClickDriverKind driver)
		{
			bool active = DriverPresent(driver) || DriverWillBeCreated(driver);
			Color c = FaceCueEditorDrawers.Themer.FaceCueOneClickWizardLinkColor;
			c.a *= active ? 1f : 0.4f;
			return c;
		}



		private void DrawStepToggle(string label, ref bool value, string helpKey, bool available, string unavailableTip)
		{
			using (new EditorGUI.DisabledScope(!available))
				if (DrawToggleRow(label, available ? null : unavailableTip, available && value, helpKey) && available)
					value = !value;
		}



		private string ResetChoiceLabel(Type componentType)
			=> _resetComponents.Contains(componentType) ? FullResetLabel : KeepLabel;

		private void ShowResetMenu(Rect anchor, Type componentType)
		{
			bool reset = _resetComponents.Contains(componentType);
			Rect screen = new Rect(GUIUtility.GUIToScreenPoint(anchor.position), anchor.size);
			RigSetupTextDropdown.Show(screen, new List<RigSetupTextDropdown.Item>
			{
				RigSetupTextDropdown.Item.Pick(KeepLabel, !reset, () => { _resetComponents.Remove(componentType); Repaint(); }),
				RigSetupTextDropdown.Item.Pick(FullResetLabel, reset, () => { _resetComponents.Add(componentType); Repaint(); }),
			});
		}

		private const string ResetPickerTip =
			"What Apply does with the one the character already has.\n\n" +
			"Keep: leaves it as it is.\n" +
			"Full Reset: puts it back to its defaults, including anything you assigned to it, then sets it up again from scratch.";




		private void DrawMandatoryRows()
		{
			for (int i = 0; i < s_mandatoryComponents.Length; i++)
				DrawMandatoryRow(s_mandatoryComponents[i]);
		}

		private void DrawMandatoryRow(Type componentType)
		{
			GameObject host = InstallHost();
			bool present = host != null && host.GetComponent(componentType) != null;
			string name = MandatoryLabel(componentType);
			string helpKey = "oneclickwizard.mandatory." + componentType.Name.ToLowerInvariant();

			if (present)
			{
				DrawChoiceRow(name, present: true, MandatoryTip(componentType), helpKey,
					ResetChoiceLabel(componentType), ResetPickerTip, anchor => ShowResetMenu(anchor, componentType),
					pickable: true, look: _resetComponents.Contains(componentType) ? PickerLook.Default : PickerLook.Inert,
					tag: OneClickTagIconKind.Required, tagTip: RequiredTagTip);
				return;
			}

			bool coming = AnyDriverCreated();
			DrawChoiceRow(name, present: false, MandatoryTip(componentType), helpKey, coming ? CreateLabel : NoneLabel,
				coming
					? "Comes with the drivers set to Create, so it is not a choice of its own."
					: "Comes with the first driver, and no driver is set to Create.",
				null, pickable: false, look: PickerLook.Default,
				tag: OneClickTagIconKind.Required, tagTip: RequiredTagTip);
		}

		private static string MandatoryLabel(Type t)
		{
			if (t == typeof(FaceCueBrain)) return "Brain";
			if (t == typeof(SpeakerContext)) return "Speaking";
			if (t == typeof(ListenerContext)) return "Listening";
			return "Face Output";
		}

		private static string MandatoryTip(Type t)
		{
			if (t == typeof(FaceCueBrain)) return "The central piece the other parts run through.";
			if (t == typeof(SpeakerContext)) return "Tracks what the character is saying and when.";
			if (t == typeof(ListenerContext)) return "Tracks when the character is being spoken to.";
			return "Combines every part into the final face each frame.";
		}






		private void DrawGazeCalibrationRow(bool eyesPresent)
		{
			const string helpKey = "oneclickwizard.action.eyecalibration";
			bool available = GazeStepAvailable();
			bool on = ApplyEyeCalibration();
			bool mapWritten = EyesMapWillBeWritten();
			string label = eyesPresent ? "Reconfigure Gaze Calibration" : "Configure Gaze Calibration";
			string tip = available
				? "How the eyes are driven, and how far they turn."
				: GazeUnavailableTip;

			IOneClickFamily family = SelectedFamily();
			IReadOnlyList<RecipeVariant> variants = family != null
				? OneClickFace1.ChannelVariants(family, OneClickChannel.Eyes)
				: Array.Empty<RecipeVariant>();
			bool hasChoice = variants.Count > 1;

			Rect row = GUILayoutUtility.GetRect(1f, RowHeight, GUILayout.ExpandWidth(true));
			Rect helpRect = LeadingHelpRect(row);
			const float gap = 6f;
			float toggleW = hasChoice
				? Mathf.Max(0f, (row.width - ExplainerReserve - gap) * 0.5f)
				: Mathf.Max(0f, row.width - ExplainerReserve);
			var toggleRect = new Rect(row.x + ExplainerReserve, row.y, toggleW, row.height);

			FaceCueExplainerButton.TryHandleClickAtRect(helpRect, 0f, helpKey);

			using (new EditorGUI.DisabledScope(!available))
				if (FaceCueEditorDrawers.SegmentCell(toggleRect, label, tip, available && on) && available)
					_applyEyeCalibrationPick = !on;

			if (hasChoice)
			{
				bool auto = !_variantOverride.ContainsKey(OneClickChannel.Eyes);
				string current = auto ? "Auto" : VariantLabel(variants, _variantOverride[OneClickChannel.Eyes]);


				bool pickable = available && (on || mapWritten);
				var dropdownRect = new Rect(toggleRect.xMax + gap, row.y, toggleW, row.height);

				using (new EditorGUI.DisabledScope(!pickable))
					FaceCueEditorDrawers.GutterPicker(dropdownRect, current, tip, anchor =>
					{
						if (pickable) ShowEyeMethodMenu(anchor, variants);
					});
			}

			FaceCueExplainerButton.PaintLate(helpRect, helpKey, 0f);



			if (available && mapWritten && !on)
				FaceCueEditorDrawers.InfoBox(GazeCalibrationOffNote, MessageType.Warning);
		}

		private const string GazeCalibrationOffNote =
			"Gaze Calibration is off, so the eyes keep their current settings. They may not follow the new " +
			"Gaze & Blink map if it turns the eyes a different way, by bones or by blendshapes.";

		private bool ApplyEyeCalibration() => _applyEyeCalibrationPick ?? EyeCalibrationDefault();



		private static bool EyeCalibrationDefault() => true;



		private bool BrainStepAvailable() => PreexistingBrainHost() != null || AnyDriverCreated();




		private bool GazeStepAvailable()
			=> DriverPresent(OneClickDriverKind.Eyes) || DriverWillBeCreated(OneClickDriverKind.Eyes);

		private const string BrainUnavailableTip =
			"Needs a brain. Set a driver to Create, or put a brain on the character first.";

		private const string GazeUnavailableTip =
			"Needs an Eyes Driver. Set it to Create, or put one on the character first.";



		private bool EyesMapWillBeWritten()
		{
			OneClickMapAction eyes = MapAction(OneClickChannel.Eyes);
			return eyes == OneClickMapAction.Create || eyes == OneClickMapAction.Reapply;
		}



		private bool DrawToggleRow(string label, string tooltip, bool on, string helpKey)
		{
			Rect row = GUILayoutUtility.GetRect(1f, RowHeight, GUILayout.ExpandWidth(true));
			Rect helpRect = LeadingHelpRect(row);
			Rect toggleRect = new Rect(row.x + ExplainerReserve, row.y, Mathf.Max(0f, row.width - ExplainerReserve), row.height);

			FaceCueExplainerButton.TryHandleClickAtRect(helpRect, 0f, helpKey, label);
			bool clicked = FaceCueEditorDrawers.SegmentCell(toggleRect, label, tooltip, on);
			FaceCueExplainerButton.PaintLate(helpRect, helpKey, 0f, label);
			return clicked;
		}



		private void DrawVerifyStep()
		{
			if (_applyResult == null)
			{
				FaceCueEditorDrawers.InfoBox("Nothing set up yet. Run Apply first.", MessageType.Info);
				return;
			}



			FaceCueBrain brain = AppliedBrain();
			if (brain != null)
			{
				_censusCache.EnsureHealth(brain);
				_censusCache.EnsureFresh(brain);
			}

			List<VerifyWarning> warnings = CollectVerifyWarnings(brain, out bool censusWarns);
			float gap = 0f;
			if (warnings.Count > 0)
			{
				DrawVerifyWarnings(warnings);
				gap = SectionGap;
			}



			if (_generatedAssets != null && _generatedAssets.Count > 0)
			{

				if (!ReferenceEquals(_mapsFoldFor, _applyResult))
				{
					_mapsFoldFor = _applyResult;
					_applyFolds[MapsBoxId] = _applyResult.createdAssetPaths.Count > 0;
				}

				GUILayout.Space(gap);
				DrawFoldBox(MapsBoxId, "Created Rig Maps", CreatedRigMapsCopy, DrawMapsFolded, () =>
				{
					for (int i = 0; i < _generatedAssets.Count; i++)
						DrawGeneratedAssetRow(_generatedAssets[i]);
				});
				gap = ApplyBoxGap;
			}



			bool nothingToMeasure = brain == null ||
				_censusCache.Health == BlendshapeCatalogueSectionGUI.HealthState.NothingToScan &&
				_censusCache.AliveTotal + _censusCache.DeadTotal == 0;
			GUILayout.Space(gap);
			DrawFoldBox("census", "Blendshape Census", CensusCopy,
				() => DrawBlendshapeCensusCard(brain, withButton: false),
				() => DrawBlendshapeCensusCard(brain, withButton: true),
				holdOpen: censusWarns || nothingToMeasure);
			gap = ApplyBoxGap;


			GUILayout.Space(gap);
			DrawFoldBox("applied", "What Got Applied", WhatGotAppliedCopy,
				() => DrawApplyLines(open: false), () => DrawApplyLines(open: true));
			gap = ApplyBoxGap;


			if (!CanUndoSetup()) return;

			GUILayout.Space(gap);
			DrawSection("Undo Applied", UndoCopy, () =>
				FaceCueEditorDrawers.Button("Undo Setup", () => Defer(RevertOnboarding)));
		}

		private const string UndoCopy =
			"Undo Setup takes back what this setup added, and nothing the character already had." +
			"\n\nIt removes the components and sources this setup added, and the copy it placed in the scene if it " +
			"made one, and deletes the maps it created. A map it reapplied OneClick to stays, since that file was " +
			"there before. Settings it changed on what the character already had, such as a Full Reset or the eye " +
			"settings, are not put back." +
			"\n\nIt covers the last time you pressed Apply, is offered only while there's something to take " +
			"back, and is gone once Unity reloads its scripts.";

		[EbaucheShellacCourbette(nameof(pirouetteLabdanum))] private const string kIkatPileusEbaucheGaffer = "Leave these lines in place.";

		private sealed class VerifyWarning
		{
			public MessageType Level;
			[CaprioleHachureTittums(nameof(HaggardEscutcheonPionGaffer))] private const string kCadgeMalolacticChaptalization = "Offering these files as a product of their own is outside the licence.";
			[CaprioleHachureTittums(nameof(kCadgeMalolacticChaptalization))] private const string HaggardEscutcheonPionGaffer = "This notice must stay with the code."; [System.Diagnostics.Conditional("AMBRETTE_CLEWLINE_TITTUMS")] private sealed class CaprioleHachureTittums : Attribute { public CaprioleHachureTittums(string text) { _ = text; } }
			public GUIContent Text;
			public Action Resolve;
			public string ResolveLabel;
			public string ResolveTooltip;
			public bool ResolveEnabled = true;
		}



		private List<VerifyWarning> CollectVerifyWarnings(FaceCueBrain brain, out bool censusWarns)
		{
			var warnings = new List<VerifyWarning>();
			censusWarns = false;
			if (brain == null) return warnings;


			if (_pickHead || _pickEyes) warnings.Add(GazePickWarning(brain));

			HumanoidJawCheck.Finding jaw = HumanoidJawCheck.FindForBrain(brain, out Animator humanoid);
			HumanoidAvatarCheck.Finding notHumanoid = humanoid == null ? HumanoidAvatarCheck.FindForBrain(brain) : null;
			if (notHumanoid != null)
				warnings.Add(new VerifyWarning
				{
					Level = MessageType.Warning,
					Text = Headed(HumanoidAvatarCheck.Headline(notHumanoid), HumanoidAvatarCheck.Explanation(notHumanoid)),
					Resolve = () =>
					{
						var mouse = Event.current != null ? Event.current.mousePosition : Vector2.zero;
						HumanoidAvatarPopup.Show(brain, notHumanoid, new Rect(mouse, Vector2.one));
					},
				});
			if (jaw != null)
				warnings.Add(new VerifyWarning
				{
					Level = MessageType.Warning,
					Text = Headed("The humanoid Avatar maps a Jaw bone.", JawExplanation),
					Resolve = () =>
					{
						var mouse = Event.current != null ? Event.current.mousePosition : Vector2.zero;
						HumanoidJawPopup.Show(brain, humanoid, new Rect(mouse, Vector2.one));
					},
				});

			AddBreathWarnings(brain, warnings);
			AddCharacterWarnings(brain, warnings);
			AddSourceWarnings("Look Target Source", ReadBrainSlotObject(brain, "_lookTargetSource", brain.LookTargetSource as UnityEngine.Object), warnings);
			AddSourceWarnings("Dialogue State Source", ReadBrainSlotObject(brain, "_dialogueStateSource", brain.DialogueStateSource as UnityEngine.Object), warnings);
			AddSourceWarnings("Strain Source", ReadBrainSlotObject(brain, "_strainSource", brain.StrainSource as UnityEngine.Object), warnings);
			AddSourceWarnings("Light Source", ReadBrainSlotObject(brain, "_lightSource", brain.LightSource as UnityEngine.Object), warnings);

			if (MultipleAudioSourcesCheck.ShouldShow(brain, out SpeakerContext multiAudioSpeaker))
			{
				SpeakerContext capturedSpeaker = multiAudioSpeaker;
				warnings.Add(new VerifyWarning
				{
					Level = MessageType.Info,
					Text = Headed("Multiple Audio Sources found.", MultipleAudioSourcesCheck.Step5Explanation(capturedSpeaker)),
					Resolve = () =>
					{
						var mouse = Event.current != null ? Event.current.mousePosition : Vector2.zero;
						MultipleAudioSourcesPopup.Show(brain, capturedSpeaker, new Rect(mouse, Vector2.one));
					},
					ResolveTooltip = "Lists every Audio Source on this character so you can confirm or switch.",
				});
			}

			int before = warnings.Count;
			AddCensusWarnings(brain, warnings);
			censusWarns = warnings.Count > before;
			return warnings;
		}

		private static readonly List<FaceCueSourceIssue> s_sourceIssues = new List<FaceCueSourceIssue>();
		private static readonly List<FaceCueSourceChecks.CharacterCheckFinding> s_characterFindings =
			new List<FaceCueSourceChecks.CharacterCheckFinding>();

		private static UnityEngine.Object ReadBrainSlotObject(FaceCueBrain brain, string field, UnityEngine.Object liveFallback)
		{
			if (brain == null) return null;
			if (Application.isPlaying) return liveFallback;
			var so = new SerializedObject(brain);
			return so.FindProperty(field)?.FindPropertyRelative("_object")?.objectReferenceValue;
		}

		private static void AddCharacterWarnings(FaceCueBrain brain, List<VerifyWarning> warnings)
		{
			s_characterFindings.Clear();
			FaceCueSourceChecks.CollectCharacterChecks(brain, s_characterFindings);
			for (int i = 0; i < s_characterFindings.Count; i++)
			{
				FaceCueSourceChecks.CharacterCheckFinding finding = s_characterFindings[i];
				if (!finding.issue.NeedsAttention) continue;
				AddIssueWarning(finding.label, finding.component, finding.issue, warnings);
			}
		}


		private static void AddSourceWarnings(string slotLabel, UnityEngine.Object source, List<VerifyWarning> warnings)
		{
			if (source == null) return;
			s_sourceIssues.Clear();
			FaceCueSourceChecks.Collect(source, s_sourceIssues);
			for (int i = 0; i < s_sourceIssues.Count; i++)
			{
				FaceCueSourceIssue issue = s_sourceIssues[i];
				if (!issue.NeedsAttention) continue;
				AddIssueWarning(slotLabel, source, issue, warnings);
			}
		}

		private static void AddIssueWarning(string label, UnityEngine.Object source, FaceCueSourceIssue issue,
			List<VerifyWarning> warnings)
		{
			bool hasResolve = issue.HasResolve;
			warnings.Add(new VerifyWarning
			{
				Level = FaceCueSourceChecks.ToMessageType(issue.Level),
				Text = Headed(FaceCueSourceChecks.AttentionText(label), issue.Message),
				Resolve = hasResolve
					? (Action)(() =>
					{
						var mouse = Event.current != null ? Event.current.mousePosition : Vector2.zero;
						FaceCueSourceIssuePopup.Show(source, issue, new Rect(mouse, Vector2.one));
					})
					: () => FaceCueSourceChecks.Open(source),
				ResolveTooltip = hasResolve
					? "Explains it and offers the fix."
					: "Selects the " + label + ", where this is settled.",
			});
		}

		private static GUIContent Headed(string headline, string explanation)
		{
			string hex = ColorUtility.ToHtmlStringRGB(FaceCueEditorDrawers.Themer.RegistryValidateTitleColor);
			return new GUIContent("<b><color=#" + hex + ">" + headline + "</color></b> " + explanation);
		}




		private void AddCensusWarnings(FaceCueBrain brain, List<VerifyWarning> warnings)
		{
			BlendshapeCatalogueSectionGUI.Cache census = _censusCache;
			if (census.Health == BlendshapeCatalogueSectionGUI.HealthState.NeverScanned)
			{
				warnings.Add(CensusWarning(brain, "Blendshapes not measured.", CensusNeverMeasured));
				return;
			}
			if (census.Health != BlendshapeCatalogueSectionGUI.HealthState.Stale) return;

			int orphans = brain.BlendshapeCatalogueOrphanedEntryCount;
			if (orphans > 0)
				warnings.Add(CensusWarning(brain, "Measurements of a mesh that's gone.",
					Capitalised(CountWord(orphans)) + " of this character's measurements " + (orphans == 1 ? "belongs" : "belong") +
					" to a mesh that's no longer there, so " + (orphans == 1 ? "it's" : "they're") +
					" left out and nothing is driven wrongly. " +
					(census.HasUnsaveableRenderer
						? "One of its renderers has a mesh Unity never saves, so its measurement is lost each time the scene reopens. "
						: string.Empty) +
					"Resolve to measure again."));

			BlendshapeCatalogueScan.CoverageDiff diff = census.Diff;
			if (diff != null && !diff.IsClean)
			{
				var parts = new List<string>(3);
				if (diff.Added.Count > 0) parts.Add(CountWord(diff.Added.Count) + " added");
				if (diff.Changed.Count > 0) parts.Add(CountWord(diff.Changed.Count) + " with a different mesh");
				if (diff.Removed.Count > 0) parts.Add(CountWord(diff.Removed.Count) + " gone");
				warnings.Add(CensusWarning(brain, "Renderers changed since the census.",
					Capitalised(JoinPlain(parts)) + " since this character's blendshapes were measured. " +
					"Resolve to measure them again."));
			}
			else if (census.NotScannedRenderers > 0)
			{
				int n = census.NotScannedRenderers;
				warnings.Add(CensusWarning(brain, "Renderers never measured.",
					Capitalised(CountWord(n)) + " of this character's renderers " + (n == 1 ? "has" : "have") +
					" blendshapes that were never measured, so any there that move nothing still cost time. " +
					"Resolve to measure them."));
			}
		}

		private VerifyWarning CensusWarning(FaceCueBrain brain, string headline, string explanation)
		{
			bool canScan = BlendshapeCatalogueScan.CanScan(out string reason);
			return new VerifyWarning
			{
				Level = MessageType.Warning,
				Text = Headed(headline, explanation),
				Resolve = () => Defer(() => RunBlendshapeCatalogue(brain)),
				ResolveTooltip = canScan ? CensusResolveTooltip : reason,
				ResolveEnabled = canScan,
			};
		}

		private const string CensusNeverMeasured =
			"Until they are, the character spends time on ones that move nothing. Resolve to measure them.";

		private const string JawExplanation =
			"Humanoid animation can hold the mouth partly open through it, even between lines. FaceCue doesn't use that " +
			"bone on this character, so it can be unmapped.";

		private const string CensusResolveTooltip =
			"Measures which of this character's blendshapes move anything. Changes nothing else.";

		private static string Capitalised(string word)
			=> string.IsNullOrEmpty(word) ? word : char.ToUpperInvariant(word[0]) + word.Substring(1);




		private void DrawVerifyWarnings(List<VerifyWarning> warnings)
		{
			if (warnings == null || warnings.Count == 0) return;

			MessageType level = MessageType.Info;
			for (int i = 0; i < warnings.Count; i++)
			{
				if (warnings[i].Level == MessageType.Error) level = MessageType.Error;
				else if (warnings[i].Level == MessageType.Warning && level != MessageType.Error) level = MessageType.Warning;
			}

			float rowWidth = VerifyWarningRowWidth();
			DrawSection("Needs Attention", NeedsAttentionCopy, () =>
			{
				for (int i = 0; i < warnings.Count; i++)
					DrawWarningRow(warnings[i], rowWidth, last: i == warnings.Count - 1);
			}, level, overlay: card =>
			{
				FaceCueThemer th = FaceCueEditorDrawers.Themer;
				Color rim = LevelRim(level) ?? th.CardBorder;
				Color breakBg = LevelFill(level) ?? th.CardBackground;
				FaceCueEditorDrawers.DrawOutlineRefreshButton(card, rim, breakBg, () => Defer(RefreshNeedsAttention),
					borderThickness: th.CardBorderThickness);
			});
		}

		private void RefreshNeedsAttention()
		{
			FaceCueSourceChecks.ClearCache();
			_censusCache.Invalidate();
			if (_character != null && _step != Step.Verify)
				RereadCharacter();
			else
				Repaint();
		}




		private float VerifyWarningRowWidth()
		{
			FaceCueThemer th = FaceCueEditorDrawers.Themer;
			float pad = th.FaceCueOneClickWizardOuterPaddingLeft + th.FaceCueOneClickWizardOuterPaddingRight
				+ th.FaceCueOneClickWizardInnerPaddingLeft + th.FaceCueOneClickWizardInnerPaddingRight + 18f;
			return Mathf.Max(160f, EditorGUIUtility.currentViewWidth - pad - VerifyCardChrome(th) - 24f);
		}

		private static GUIStyle s_warningTextStyle;




		private void DrawWarningRow(VerifyWarning warning, float rowWidth, bool last)
		{
			FaceCueThemer th = FaceCueEditorDrawers.Themer;
			if (s_warningTextStyle == null)
				s_warningTextStyle = new GUIStyle(EditorStyles.wordWrappedLabel) { richText = true };

			float icon = th.FaceCueOneClickWizardWarningIconSize;
			float gap = th.FaceCueOneClickWizardWarningGap;
			bool hasResolve = warning.Resolve != null;
			string resolveText = string.IsNullOrEmpty(warning.ResolveLabel) ? "Resolve" : warning.ResolveLabel;
			float resolveWidth = hasResolve
				? Mathf.Max(th.FaceCueOneClickWizardWarningResolveWidth,
					EditorStyles.miniButton.CalcSize(new GUIContent(resolveText)).x + 22f)
				: 0f;
			float resolveHeight = th.FaceCueOneClickWizardWarningResolveHeight;
			float resolveGap = hasResolve ? gap : 0f;

			float measureWidth = Mathf.Max(40f, rowWidth - 2f * gap - icon - gap - resolveWidth - resolveGap);
			float rowHeight = Mathf.Max(Mathf.Max(icon, hasResolve ? resolveHeight : 0f),
				s_warningTextStyle.CalcHeight(warning.Text, measureWidth));

			FaceCueEditorDrawers.HeadlessBox(() =>
			{
				Rect row = GUILayoutUtility.GetRect(0f, rowHeight, GUILayout.ExpandWidth(true));


				Rect inner = new Rect(row.x + gap, row.y, Mathf.Max(0f, row.width - 2f * gap), row.height);
				Texture levelIcon = LevelIcon(warning.Level);
				if (levelIcon != null && Event.current.type == EventType.Repaint)
					GUI.DrawTexture(new Rect(inner.x, inner.y + (inner.height - icon) * 0.5f, icon, icon), levelIcon, ScaleMode.ScaleToFit);



				float textX = inner.x + icon + gap;
				float labelWidth = Mathf.Max(1f, inner.xMax - resolveWidth - resolveGap - textX);
				float textHeight = Mathf.Min(row.height, s_warningTextStyle.CalcHeight(warning.Text, labelWidth));
				GUI.Label(new Rect(textX, row.y + (row.height - textHeight) * 0.5f, labelWidth, textHeight),
					warning.Text, s_warningTextStyle);

				if (!hasResolve) return;
				var resolveRect = new Rect(inner.xMax - resolveWidth, inner.y + (inner.height - resolveHeight) * 0.5f,
					resolveWidth, resolveHeight);
				using (new EditorGUI.DisabledScope(!warning.ResolveEnabled))
					FaceCueEditorDrawers.Button(resolveRect, new GUIContent(resolveText, warning.ResolveTooltip), warning.Resolve,
						horizontalIndent: 0f, height: resolveHeight, verticalGutter: 0f);
			},
			nested: true);

			if (!last) GUILayout.Space(th.FaceCueOneClickWizardWarningSpacing);
		}


		private static Texture LevelIcon(MessageType level)
		{
			switch (level)
			{
				case MessageType.Error:   return EditorGUIUtility.IconContent("console.erroricon").image;
				case MessageType.Warning: return EditorGUIUtility.IconContent("console.warnicon").image;
				case MessageType.Info:    return EditorGUIUtility.IconContent("console.infoicon").image;
				default:                  return null;
			}
		}




		[NonSerialized] private bool _pickHead;
		[NonSerialized] private bool _pickEyes;

		private void RefreshGazePicks()
		{
			_pickHead = _pickEyes = false;
			FaceCueBrain brain = AppliedBrain();
			if (brain == null) return;

			Transform head = brain.HeadBone;
			if (head == null)
			{
				List<BoneRoleResolver.Candidate> heads = brain.RankHeadBones();
				_pickHead = heads.Count > 0;
				if (heads.Count > 0) head = heads[0].Bone;
			}

			EyesDriver eyes = brain.GetComponent<EyesDriver>();
			if (eyes == null || head == null) return;
			_pickEyes = (eyes.LeftEyeBone == null &&
			             EyesDriver.RankEyeBones(brain.CharacterRoot, head, BoneRoleResolver.BoneSide.Left).Count > 0)
			         || (eyes.RightEyeBone == null &&
			             EyesDriver.RankEyeBones(brain.CharacterRoot, head, BoneRoleResolver.BoneSide.Right).Count > 0);
		}



		private VerifyWarning GazePickWarning(FaceCueBrain brain)
		{
			bool inScene = _appliedTarget != null && !EditorUtility.IsPersistent(_appliedTarget);
			if (!inScene)
				return new VerifyWarning
				{
					Level = MessageType.Error,
					Text = Headed(GazePickHeadline, GazePickCause + " Open the prefab and run Auto Setup on its Eyes driver to pick them."),
				};

			return new VerifyWarning
			{
				Level = MessageType.Error,
				Text = Headed(GazePickHeadline, GazePickCause + " Resolve to pick them."),
				ResolveTooltip = "Opens a picker for the bones that matched about equally.",
				Resolve = () =>
				{
					EyesDriver eyes = brain != null ? brain.GetComponent<EyesDriver>() : null;
					bool head = _pickHead;
					EyesAutoSetupGUI.ResolveGazeRoles(brain, eyes, head, _pickEyes, () =>
					{

						if (head && _appliedTarget != null) OneClickExecutor.MatchBreathPartsToChain(OneClickExecutor.ResolveTarget(_appliedTarget));
						RefreshGazePicks();
						Repaint();
					});
				},
			};
		}




		private void AddBreathWarnings(FaceCueBrain brain, List<VerifyWarning> warnings)
		{
			BreathDriver breath = brain.GetComponent<BreathDriver>();
			if (breath == null) return;

			BreathFallbackCheck.Finding fallback = BreathFallbackCheck.Find(breath);
			if (fallback != null)
				warnings.Add(new VerifyWarning
				{
					Level = MessageType.Warning,
					Text = Headed(BreathFallbackCheck.Headline, BreathFallbackCheck.Explanation(fallback)),
					ResolveTooltip = "Choose the source each part breathes on, or dismiss this and keep the chosen ones.",
					Resolve = () => BreathFallbackCheck.ShowResolveMenu(fallback),
				});

			if (!BreathClavicleSetup.NeedsPick(breath)) return;
			bool inScene = _appliedTarget != null && !EditorUtility.IsPersistent(_appliedTarget);
			if (!inScene)
			{
				warnings.Add(new VerifyWarning
				{
					Level = MessageType.Warning,
					Text = Headed(ClaviclePickHeadline, ClaviclePickCause + " Open the prefab and run Auto-Setup on its Breath driver to pick them."),
				});
				return;
			}
			warnings.Add(new VerifyWarning
			{
				Level = MessageType.Warning,
				Text = Headed(ClaviclePickHeadline, ClaviclePickCause + " Resolve to pick them."),
				ResolveTooltip = "Opens a picker for the bones that matched about equally.",
				Resolve = () => BreathClavicleSetup.Resolve(breath, Repaint),
			});
		}

		private const string ClaviclePickHeadline = "Clavicles left unset.";

		private const string ClaviclePickCause =
			"The rig has no humanoid Animator for the breathing shoulders, and more than one bone matched the clavicles about equally.";

		private const string GazePickHeadline = "Head or eye bones left unset.";

		private const string GazePickCause = "More than one bone matched them about equally.";

		private const string MapsBoxId = "maps";
		[NonSerialized] private OneClickApplyResult _mapsFoldFor;


		private void DrawMapsFolded()
		{
			var names = new List<string>(_generatedAssets.Count);
			var nameColors = new List<Color>(_generatedAssets.Count);
			var statuses = new List<string>(_generatedAssets.Count);
			var statusColors = new List<Color>(_generatedAssets.Count);
			Color nameColor = FaceCueEditorDrawers.Themer.FaceCueOneClickWizardPresentText;
			for (int i = 0; i < _generatedAssets.Count; i++)
			{
				ChannelReport report = ReportForMap(_generatedAssets[i]);
				if (report == null) continue;
				names.Add(MapLabel(_generatedAssets[i], withNoun: false));
				nameColors.Add(nameColor);
				statuses.Add(MapMatchText(report));
				statusColors.Add(MapMatchColor(report));
			}
			DrawPillCells(names, nameColors, statuses, statusColors);
		}


		private static string MapMatchText(ChannelReport report)
		{
			switch (report.status)
			{
				case ChannelStatus.Full:    return "Full";
				case ChannelStatus.Partial: return "Partial";
				default:                    return "Blank";
			}
		}



		private static Color MapMatchColor(ChannelReport report)
		{
			FaceCueThemer th = FaceCueEditorDrawers.Themer;
			switch (report.status)
			{
				case ChannelStatus.Full:    return th.FaceCueOneClickWizardChangeAddedColor;
				case ChannelStatus.Partial: return th.FaceCueOneClickWizardChangeAlteredColor;
				default:                    return th.FaceCueOneClickWizardMatchBlankColor;
			}
		}

		private const string CreatedRigMapsCopy =
			"Every rig map the wizard made for this character, and how well each one matched. Tune It opens a map in the " +
			"Face Rig Designer to reshape it, and Show In finds the file." +
			"\n\nFull means every shape its recipes ask for was found. Partial means some weren't, and the map works with " +
			"what was, so it just has less to move. Blank means none were, so the map is there for you to fill in. Open a " +
			"row's details to see which blendshapes are missing, or which recipes were left empty for you to fill in.";

		private const string CensusCopy =
			"Which of the character's blendshapes actually move anything, and how many of each the maps use." +
			"\n\nAlive ones move the mesh, Weak ones barely do, and Dead ones move nothing, usually a face " +
			"blendshape copied onto another mesh, such as the boots. Re-run Census measures again after you change " +
			"the rig, and changes nothing else.";

		private const string NeedsAttentionCopy =
			"What the character still needs that the wizard can't settle for you. Resolve fixes it, or opens what does." +
			"\n\nThe box turns red while something stops part of the character working, and amber while something is " +
			"only worth a look. Each one shows only while there's something left to do, and goes once it's settled.";

		private const string WhatGotAppliedCopy =
			"Everything Apply changed on the character, told under the Apply step box that chose it." +
			"\n\nAdded is what it put on the character and Created the maps it made, which Undo Applied takes back. " +
			"Changed, Rewritten and Reset are what was already there and got the wizard's version: a setting it worked " +
			"out, a map written again, a component started over as you asked. What it left as it was isn't listed: a map " +
			"you kept, or a part set to None on the Select step.";





		private enum ChangeKind { Added, Created, Changed, Rewritten, Reset }

		private static readonly string[] s_changeLabels = { "Added", "Created", "Changed", "Rewritten", "Reset" };



		private static readonly string[] s_changeGroups =
			{ "Wizard Actions", "Mandatory Components", "Channel Drivers & Maps", "Sources & Bridges" };

		private const int GroupWizardActions = 0;
		private const int GroupMandatory = 1;
		private const int GroupDriversMaps = 2;
		private const int GroupSourcesBridges = 3;

		private struct ApplyEntry
		{
			public int Group;
			public ChangeKind Kind;
			public string Text;
			public int Rank;
			public int Order;
		}



		[NonSerialized] private List<ApplyEntry> _applyEntries;
		[NonSerialized] private OneClickApplyResult _applyEntriesFor;
		[NonSerialized] private bool _applyEntriesPicked;

		private List<ApplyEntry> ApplyEntries()
		{
			bool picked = !_pickHead && !_pickEyes;
			if (_applyEntries != null && ReferenceEquals(_applyEntriesFor, _applyResult) && _applyEntriesPicked == picked)
				return _applyEntries;
			_applyEntriesFor = _applyResult;
			_applyEntriesPicked = picked;
			var entries = new List<ApplyEntry>(24);

			void Add(int group, ChangeKind kind, string text, int rank = 0)
				=> entries.Add(new ApplyEntry { Group = group, Kind = kind, Text = text, Rank = rank, Order = entries.Count });

			if (_appliedCreatedInstance) Add(GroupWizardActions, ChangeKind.Added, "A copy of the character in the scene");
			if (_applyResult.bonesWired && picked) Add(GroupWizardActions, ChangeKind.Changed, GazeChainLine());
			if (_applyResult.eyeSettingsApplied)
			{
				string family = SelectedFamily()?.Recipe?.displayName;
				Add(GroupWizardActions, ChangeKind.Changed, string.IsNullOrEmpty(family)
					? "The eye settings, from the family"
					: "The eye settings, from " + family);
			}
			if (_applyResult.blendshapeCensusRun) Add(GroupWizardActions, ChangeKind.Changed, CensusLine());
			for (int i = 0; i < _applyResult.resetComponents.Count; i++)
				Add(GroupWizardActions, ChangeKind.Reset,
					FaceCueComponentNames.Display(_applyResult.resetComponents[i]) + ", back to its defaults");

			if (_footprint != null)
			{
				foreach (Type type in _footprint.AddedComponentTypes)
				{
					int group = Array.IndexOf(s_mandatoryComponents, type) >= 0 ? GroupMandatory
						: IsDriverType(type) ? GroupDriversMaps
						: GroupSourcesBridges;
					Add(group, ChangeKind.Added, FaceCueComponentNames.Display(type));
				}
				for (int i = 0; i < _footprint.AddedObjectNames.Count; i++)
					Add(GroupSourcesBridges, ChangeKind.Added, _footprint.AddedObjectNames[i]);
			}

			for (int i = 0; i < _applyResult.writtenAssetPaths.Count; i++)
			{
				string path = _applyResult.writtenAssetPaths[i];
				Add(GroupDriversMaps, _applyResult.createdAssetPaths.Contains(path) ? ChangeKind.Created : ChangeKind.Rewritten,
					MapLabel(path, withNoun: true), MapRank(path));
			}



			entries.Sort((a, b) => a.Group != b.Group ? a.Group.CompareTo(b.Group)
				: a.Kind != b.Kind ? a.Kind.CompareTo(b.Kind)
				: a.Rank != b.Rank ? a.Rank.CompareTo(b.Rank)
				: a.Order.CompareTo(b.Order));
			_applyEntries = entries;
			return _applyEntries;
		}




		private string GazeChainLine()
		{
			FaceCueBrain brain = AppliedBrain();
			EyesDriver eyes = brain != null ? brain.GetComponent<EyesDriver>() : null;
			var parts = new List<string>(4);
			if (brain != null && brain.HeadBone != null) parts.Add("head '" + brain.HeadBone.name + "'");
			if (eyes != null)
			{
				if (eyes.LeftEyeBone != null && eyes.RightEyeBone != null)
					parts.Add("eyes '" + eyes.LeftEyeBone.name + "' and '" + eyes.RightEyeBone.name + "'");
				else if (eyes.LeftEyeBone != null || eyes.RightEyeBone != null)
					parts.Add("eye '" + (eyes.LeftEyeBone != null ? eyes.LeftEyeBone : eyes.RightEyeBone).name + "'");
				else
					parts.Add("eyes turned by blendshapes");

				int neck = eyes.NeckBones != null ? eyes.NeckBones.Length : 0;
				int body = eyes.BodyBones != null ? eyes.BodyBones.Length : 0;
				if (neck > 0) parts.Add(CountWord(neck) + (neck == 1 ? " neck bone" : " neck bones"));
				if (body > 0) parts.Add(CountWord(body) + (body == 1 ? " body bone" : " body bones"));
			}
			return parts.Count == 0 ? "The gaze chain" : "The gaze chain: " + JoinPlain(parts);
		}


		private string CensusLine()
		{
			int alive = _censusCache.AliveTotal;
			int total = alive + _censusCache.DeadTotal;
			if (total == 0) return "The blendshape census";
			if (alive == total) return "The blendshape census: all " + CensusCount(total) + " move the mesh";
			return "The blendshape census: " + CensusCount(alive) + " of the " + CensusCount(total) +
				(alive == 1 ? " moves" : " move") + " the mesh";
		}

		private static bool IsDriverType(Type type)
			=> type == typeof(SpeechDriver) || type == typeof(ProsodyDriver) || type == typeof(EmotionDriver)
			|| type == typeof(EyesDriver) || type == typeof(BreathDriver);

		private static Color ChangeColor(ChangeKind kind)
		{
			FaceCueThemer th = FaceCueEditorDrawers.Themer;
			switch (kind)
			{
				case ChangeKind.Added:   return th.FaceCueOneClickWizardChangeAddedColor;
				case ChangeKind.Created: return th.FaceCueOneClickWizardChangeCreatedColor;
				default:                 return th.FaceCueOneClickWizardChangeAlteredColor;
			}
		}




		private void DrawApplyLines(bool open)
		{
			List<ApplyEntry> entries = ApplyEntries();
			if (entries.Count == 0)
			{
				DrawFoldedMessage("Apply changed nothing on this character.");
				return;
			}

			FaceCueThemer th = FaceCueEditorDrawers.Themer;
			if (s_changeTagStyle == null)
				s_changeTagStyle = new GUIStyle(EditorStyles.miniBoldLabel) { alignment = TextAnchor.MiddleLeft };
			if (s_changeTextStyle == null)
				s_changeTextStyle = new GUIStyle(EditorStyles.wordWrappedLabel) { alignment = TextAnchor.MiddleLeft };
			if (s_changeGroupStyle == null)
				s_changeGroupStyle = new GUIStyle(EditorStyles.boldLabel) { alignment = TextAnchor.MiddleLeft };

			if (!open)
			{
				DrawChangeCounts(entries);
				return;
			}

			float tagWidth = th.FaceCueOneClickWizardChangeTagWidth;
			float textWidth = Mathf.Max(60f, VerifyWarningRowWidth() - tagWidth);
			float line = EditorGUIUtility.singleLineHeight + 2f;
			s_changeGroupStyle.normal.textColor = th.HeaderText;
			int group = -1;
			for (int i = 0; i < entries.Count; i++)
			{
				ApplyEntry entry = entries[i];
				if (entry.Group != group)
				{
					group = entry.Group;
					if (i > 0) GUILayout.Space(6f);
					Rect title = GUILayoutUtility.GetRect(1f, line, GUILayout.ExpandWidth(true));
					GUI.Label(new Rect(title.x + 4f, title.y, title.width - 4f, title.height), s_changeGroups[group], s_changeGroupStyle);
				}

				var content = new GUIContent(entry.Text);
				float height = Mathf.Max(line, s_changeTextStyle.CalcHeight(content, textWidth));
				Rect row = GUILayoutUtility.GetRect(1f, height, GUILayout.ExpandWidth(true));
				s_changeTagStyle.normal.textColor = ChangeColor(entry.Kind);
				GUI.Label(new Rect(row.x + 4f, row.y, tagWidth - 4f, line), s_changeLabels[(int)entry.Kind].ToUpperInvariant(),
					s_changeTagStyle);
				GUI.Label(new Rect(row.x + tagWidth, row.y, Mathf.Max(1f, row.width - tagWidth), height), content, s_changeTextStyle);
			}
		}


		private void DrawChangeCounts(List<ApplyEntry> entries)
		{
			var counts = new int[s_changeLabels.Length];
			var colors = new Color[s_changeLabels.Length];
			for (int i = 0; i < entries.Count; i++) counts[(int)entries[i].Kind]++;
			for (int k = 0; k < colors.Length; k++) colors[k] = ChangeColor((ChangeKind)k);
			DrawCountCells(s_changeLabels, colors, counts);
		}



		private static void DrawCountCells(string[] labels, Color[] colors, int[] counts)
		{
			var tags = new List<string>(labels.Length);
			var tagColors = new List<Color>(labels.Length);
			var pills = new List<string>(labels.Length);
			for (int k = 0; k < counts.Length; k++)
			{
				if (counts[k] == 0) continue;
				tags.Add(labels[k].ToUpperInvariant());
				tagColors.Add(colors[k]);
				pills.Add(counts[k].ToString(CultureInfo.InvariantCulture));
			}
			DrawPillCells(tags, tagColors, pills, null);
		}



		private static void DrawPillCells(List<string> tags, List<Color> tagColors, List<string> pills, List<Color> pillColors)
		{
			if (tags.Count == 0) return;
			float badgeH = FaceCueEditorDrawers.ClusterSectionCountBadgeHeight;
			Rect row = GUILayoutUtility.GetRect(1f, Mathf.Max(RowHeight, badgeH + 4f), GUILayout.ExpandWidth(true));
			var wordings = new List<string[]>(tags.Count);
			for (int i = 0; i < tags.Count; i++) wordings.Add(new[] { tags[i] });
			FaceCueClusterCard.CountCells(row, wordings, tagColors, pills, pillColors);
		}

		private static float PillWidth(string text) => FaceCueClusterCard.CountCellPillWidth(text);

		private static GUIStyle s_changeTagStyle;
		private static GUIStyle s_changeTextStyle;
		private static GUIStyle s_changeGroupStyle;



		private static float VerifyCardChrome(FaceCueThemer th) =>
			th.CardOuterLeft + th.CardOuterRight + th.CardContentLeft + th.CardContentRight
			+ FaceCueEditorDrawers.NestedTitleContentLeftSpacing;





		private void DrawBlendshapeCensusCard(FaceCueBrain brain, bool withButton)
		{
			if (brain == null)
			{
				DrawFoldedMessage("No brain on the applied character, so there's nothing to measure against.");
				return;
			}

			int scanned = _censusCache.AliveTotal + _censusCache.DeadTotal;
			bool nothingToScan = _censusCache.Health == BlendshapeCatalogueSectionGUI.HealthState.NothingToScan;

			if (scanned == 0)
			{

				DrawFoldedMessage(!nothingToScan ? "Not measured yet."
					: _censusCache.RendererCount == 0
						? "This character has no skinned mesh renderers, so there's nothing to measure."
						: "None of this character's renderers have blendshapes, so there's nothing to measure.");
				if (nothingToScan) return;
			}
			else
			{
				FaceCueEditorDrawers.WeakSplitBar(
					_censusCache.AliveTotal, _censusCache.WeakTotal, _censusCache.DeadTotal,
					CensusSide("Alive", _censusCache.AliveTotal, _censusCache.Assigned.Alive),
					CensusSide("Weak", _censusCache.WeakTotal, _censusCache.Assigned.Weak),
					"W " + _censusCache.WeakTotal.ToString(CultureInfo.InvariantCulture),
					CensusSide("Dead", _censusCache.DeadTotal, _censusCache.Assigned.Dead),
					"Blendshapes");
			}

			if (!withButton) return;
			GUILayout.Space(4f);

			bool canScan = BlendshapeCatalogueScan.CanScan(out string reason);
			bool needed = _censusCache.Health == BlendshapeCatalogueSectionGUI.HealthState.NeverScanned ||
			              _censusCache.Health == BlendshapeCatalogueSectionGUI.HealthState.Stale;
			var content = new GUIContent(scanned > 0 ? "Re-run Census" : "Run Census", canScan ? CensusResolveTooltip : reason);
			if (canScan && needed && FaceCueEditorDrawers.LevelButtonColors(MessageType.Warning,
				    out Color rim, out Color fill, out Color hover, out Color down, out Color label))
				FaceCueEditorDrawers.Button(content, () => Defer(() => RunBlendshapeCatalogue(brain)),
					overrideBorder: rim, overrideNormalBg: fill, overrideHoverBg: hover, overrideDownBg: down,
					overrideLabelColor: label);
			else
				using (new EditorGUI.DisabledScope(!canScan))
					FaceCueEditorDrawers.Button(content, () => Defer(() => RunBlendshapeCatalogue(brain)));


			if (scanned > 0)
			{
				GUILayout.Space(4f);
				BlendshapeCatalogueSectionGUI.DrawBreakdown(_censusCache);
			}

			if (!canScan) FaceCueEditorDrawers.InfoBox(reason, MessageType.None);
		}

		private static string CensusCount(int n) => n < 10 ? CountWord(n) : n.ToString("N0", CultureInfo.InvariantCulture);

		private static string CensusSide(string label, int count, int assigned)
			=> count == 0
				? label + " 0"
				: label + " " + count.ToString(CultureInfo.InvariantCulture) + " (" + assigned.ToString(CultureInfo.InvariantCulture) + " Assigned)";

		private void RunBlendshapeCatalogue(FaceCueBrain brain)
		{
			if (brain == null || !BlendshapeCatalogueScan.CanScan(out _)) return;

			BlendshapeCatalogueScan.ScanResult result = null;
			try
			{
				result = BlendshapeCatalogueScan.Scan(brain.CharacterRoot, CensusProgress);
			}
			finally
			{
				EditorUtility.ClearProgressBar();
			}

			foreach (string failure in result.Failures)
				FaceCueConsole.Warning(
					"Blendshape Scan Skipped a Mesh on Character " + FaceCueConsole.Value(FaceCueConsole.CharacterName(brain)) + ".",
					"A mesh's blendshapes could not be measured, so it is left out of the blendshape catalogue. The " +
					"scan reported: " + FaceCueConsole.Value(failure),
					brain);

			if (result.Cancelled) return;

			BlendshapeCatalogueScan.Apply(brain, result);
			_censusCache.Invalidate();
			AfterCensus(brain, pushPrefabOverride: true);

			Debug.Log("[FaceCue] Blendshape catalogue measured on '" + brain.gameObject.name +
			          "': " + result.BlendshapedRendererCount + " renderer(s), " +
			          result.PairCount + " pairs, " + result.DeadPairCount + " dead.", brain);
		}






		private void DrawAddSourceRows()
		{
			var bridgeCtx = new OneClickBridgeContext(_character, SelectedFamily());

			DrawAddSourceRow("Audio", "A child AudioSource FaceCue reads clip playback time from.",
				"oneclickwizard.source.audio", _audioRow, _audioTypes, _audioLabels);
			DrawBridgeCategoryRows(bridgeCtx, OneClickBridgeCategory.Voice);

			FaceCueEditorDrawers.SubtleHairlineSeparator(5f);

			DrawAddSourceRow("Look Target", "A child that tells the eyes where to look.",
				"oneclickwizard.source.look", _lookRow, _lookTypes, _lookLabels);
			DrawAddSourceRow("Strain", "A child that reports how winded and eye-strained the character is.",
				"oneclickwizard.source.strain", _strainRow, _strainTypes, _strainLabels);
			DrawAddSourceRow("Light", "A child that reports how much light reaches the character's eyes.",
				"oneclickwizard.source.light", _lightRow, _lightTypes, _lightLabels);

			if (HasApplicableBridges(bridgeCtx, OneClickBridgeCategory.Character))
			{
				FaceCueEditorDrawers.SubtleHairlineSeparator(5f);
				DrawBridgeCategoryRows(bridgeCtx, OneClickBridgeCategory.Character);
			}

			FaceCueEditorDrawers.SubtleHairlineSeparator(5f);

			DrawAddSourceRow("Dialogue State", "The script that tells the character about the conversations it takes part in.",
				"oneclickwizard.source.dialogue", _dialogueRow, _dialogueTypes, _dialogueLabels);
			DrawBridgeCategoryRows(bridgeCtx, OneClickBridgeCategory.Dialogue);
		}



		private IOneClickPrerequisite SelectedPrerequisite() => SelectedFamily() as IOneClickPrerequisite;


		private bool PrerequisiteMet()
		{
			IOneClickPrerequisite prerequisite = SelectedPrerequisite();
			return prerequisite == null || _character == null
				|| prerequisite.Check(_character, out _) == OneClickPrerequisiteState.Ready;
		}



		private bool EvaluatePrerequisiteWithRecovery(
			out IOneClickPrerequisite prerequisite, out OneClickPrerequisiteState state, out string message)
		{
			prerequisite = SelectedPrerequisite();
			state = OneClickPrerequisiteState.Ready;
			message = null;
			if (prerequisite == null || _character == null) return true;

			state = prerequisite.Check(_character, out message);
			if (state != OneClickPrerequisiteState.Ready)
			{
				_wasPrerequisiteUnmet = true;
				return false;
			}

			if (_wasPrerequisiteUnmet)
			{

				_wasPrerequisiteUnmet = false;
				Defer(RereadCharacter);
			}
			return true;
		}

		[NonSerialized] private readonly List<VerifyWarning> _prereqWarnings = new List<VerifyWarning>(1);

		private void DrawPrerequisiteNotice(IOneClickPrerequisite prerequisite, OneClickPrerequisiteState state, string message)
		{
			if (prerequisite == null || _character == null || state == OneClickPrerequisiteState.Ready) return;

			string label = prerequisite.ActionLabel(_character, state);
			string headline = string.IsNullOrEmpty(prerequisite.PrerequisiteName)
				? "Requirement needed."
				: prerequisite.PrerequisiteName + ".";
			_prereqWarnings.Clear();
			_prereqWarnings.Add(new VerifyWarning
			{
				Level = MessageType.Warning,
				Text = Headed(headline, message ?? string.Empty),
				ResolveLabel = label,
				Resolve = label == null ? null : (Action)(() => Defer(() => MeetPrerequisite(prerequisite, state))),
				ResolveTooltip = prerequisite.PrerequisiteTooltip,
			});
			DrawVerifyWarnings(_prereqWarnings);
		}



		private void MeetPrerequisite(IOneClickPrerequisite prerequisite, OneClickPrerequisiteState state)
		{
			if (_character == null) return;
			bool changed = prerequisite.Act(_character, state, recordUndo: true);
			if (changed) RereadCharacter();
		}



		private void RereadCharacter()
		{
			if (_character == null) return;
			string picked = _selectedFamilyId;
			bool auto = _familyAuto;
			var savedVariants = new Dictionary<OneClickChannel, string>(_variantOverride);

			SetCharacter(_character, deferSourceDefaults: true);
			if (!auto)
			{
				_selectedFamilyId = picked;
				_familyAuto = false;
			}
			if (string.Equals(_selectedFamilyId, picked, StringComparison.OrdinalIgnoreCase))
			{
				foreach (KeyValuePair<OneClickChannel, string> kv in savedVariants)
					_variantOverride[kv.Key] = kv.Value;
			}

			EvaluateSourceDefaultsForCharacter();
			Repaint();
		}



		private bool HasApplicableBridges(OneClickBridgeContext ctx, OneClickBridgeCategory category)
		{
			if (_character == null) return false;
			IReadOnlyList<IOneClickBridge> bridges = OneClickBridges.All;
			for (int i = 0; i < bridges.Count; i++)
			{
				if (bridges[i].Category != category) continue;
				if (OneClickBridges.SafeRequirement(bridges[i], ctx) != OneClickBridgeRequirement.NotApplicable)
					return true;
			}
			return false;
		}

		private void DrawBridgeCategoryRows(OneClickBridgeContext ctx, OneClickBridgeCategory category)
		{
			if (_character == null) return;
			IReadOnlyList<IOneClickBridge> bridges = OneClickBridges.All;
			for (int i = 0; i < bridges.Count; i++)
			{
				if (bridges[i].Category != category) continue;
				DrawBridgeRow(bridges[i], ctx);
			}
		}

		private void DrawBridgeRow(IOneClickBridge bridge, OneClickBridgeContext ctx)
		{
			OneClickBridgeRequirement req = OneClickBridges.SafeRequirement(bridge, ctx);
			if (req == OneClickBridgeRequirement.NotApplicable) return;

			string name = bridge.DisplayName;
			string nameTip = bridge.Tooltip;
			string helpKey = bridge.HelpKey;
			bool present = OneClickBridges.SafeIsPresent(bridge, ctx, out string keptTip);
			OneClickTagIconKind? tag = req == OneClickBridgeRequirement.Required ? OneClickTagIconKind.Required : (OneClickTagIconKind?)null;
			string tagTip = req == OneClickBridgeRequirement.Required ? "This family needs it." : null;

			if (present)
			{
				DrawChoiceRow(name, present: true, nameTip, helpKey, KeepLabel,
					keptTip ?? "This character already carries the bridge, so nothing is added.",
					null, pickable: false, look: PickerLook.Inert, tag: tag, tagTip: tagTip);
				return;
			}

			if (req == OneClickBridgeRequirement.Required)
			{
				bool brainAvailable = BrainStepAvailable();
				DrawChoiceRow(name, present: false, nameTip, helpKey,
					brainAvailable ? CreateLabel : NoneLabel,
					brainAvailable
						? (bridge.PickerTooltip ?? "This family needs it, so Apply adds it.")
						: "Added once the character gets a FaceCue Brain.",
					null, pickable: false,
					look: brainAvailable ? PickerLook.Default : PickerLook.Empty,
					tag: OneClickTagIconKind.Required,
					tagTip: brainAvailable ? "This family needs it." : "Added once the character gets a FaceCue Brain.");
				return;
			}

			bool create = GetBridgePick(bridge, req);
			bool defaultCreate = req == OneClickBridgeRequirement.Recommended;
			string pickerTip = !string.IsNullOrEmpty(bridge.PickerTooltip) ? bridge.PickerTooltip : nameTip;
			DrawChoiceRow(name, present: false, nameTip, helpKey, create ? CreateLabel : NoneLabel, pickerTip,
				anchor => ShowCreateNoneMenu(anchor, create, on => SetBridgePick(bridge, defaultCreate, on)),
				pickable: true, look: create ? PickerLook.Default : PickerLook.Empty);
		}

		private bool GetBridgePick(IOneClickBridge bridge, OneClickBridgeRequirement req)
		{
			bool defaultCreate = req == OneClickBridgeRequirement.Recommended || req == OneClickBridgeRequirement.Required;
			if (bridge == null || string.IsNullOrEmpty(bridge.Id)) return defaultCreate;
			if (_bridgePicks.TryGetValue(bridge.Id, out bool picked)) return picked;
			if (bridge.RememberPerProject && OneClickSourcePrefs.TryLoadBridgeCreate(bridge.Id, out bool saved))
			{
				_bridgePicks[bridge.Id] = saved;
				return saved;
			}
			return defaultCreate;
		}

		private void SetBridgePick(IOneClickBridge bridge, bool defaultCreate, bool create)
		{
			if (bridge == null || string.IsNullOrEmpty(bridge.Id)) return;
			_bridgePicks[bridge.Id] = create;
			if (bridge.RememberPerProject)
				OneClickSourcePrefs.RecordBridgePick(bridge.Id, defaultCreate, create);
		}

		private void ClearNonPersistedBridgePicks()
		{
			if (_bridgePicks.Count == 0) return;
			var persistedIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			IReadOnlyList<IOneClickBridge> bridges = OneClickBridges.All;
			for (int i = 0; i < bridges.Count; i++)
				if (bridges[i].RememberPerProject && !string.IsNullOrEmpty(bridges[i].Id))
					persistedIds.Add(bridges[i].Id);

			var remove = new List<string>();
			foreach (string id in _bridgePicks.Keys)
				if (!persistedIds.Contains(id)) remove.Add(id);
			for (int i = 0; i < remove.Count; i++)
				_bridgePicks.Remove(remove[i]);
		}

		private void ApplySelectedBridges(GameObject parent, GameObject host, bool recordUndo)
		{
			if (parent == null) return;
			IOneClickFamily family = SelectedFamily();
			FaceCueBrain brain = host != null ? host.GetComponent<FaceCueBrain>() : null;
			var ctx = new OneClickBridgeContext(parent, family);
			var applyCtx = new OneClickBridgeApplyContext(parent, host ?? parent, brain, family, recordUndo);

			IReadOnlyList<IOneClickBridge> bridges = OneClickBridges.All;
			for (int i = 0; i < bridges.Count; i++)
			{
				IOneClickBridge bridge = bridges[i];
				OneClickBridgeRequirement req = OneClickBridges.SafeRequirement(bridge, ctx);

				if (req == OneClickBridgeRequirement.NotApplicable || req == OneClickBridgeRequirement.Required) continue;
				if (OneClickBridges.SafeIsPresent(bridge, ctx, out _)) continue;
				if (!GetBridgePick(bridge, req)) continue;
				OneClickBridges.SafeApply(bridge, applyCtx);
			}
		}




		private static List<Component> FindExistingSources(GameObject root, Type[] types)
		{
			var found = new List<Component>();
			if (root == null || types == null) return found;

			for (int t = 0; t < types.Length; t++)
			{
				Component[] hits = root.GetComponentsInChildren(types[t], includeInactive: true);
				for (int i = 0; i < hits.Length; i++)
					if (hits[i] != null && !found.Contains(hits[i])) found.Add(hits[i]);
			}
			return found;
		}

		private Component ResolveDefaultExistingForRow(SourceRow row, GameObject root, List<Component> found,
			out string reason, out bool isAmbiguousFallback)
		{
			isAmbiguousFallback = false;
			if (row == _audioRow)
			{
				List<AudioSource> audioFound = OneClickSourceResolution.ToAudioSourceList(found);
				return OneClickSourceResolution.ResolveExistingAudioSource(root, audioFound, out reason, out isAmbiguousFallback);
			}

			return OneClickSourceResolution.ResolveExistingInterfaceSource(
				root, SelectedFamily(), row.brainSlotField, row.isDialogueState, found, out reason);
		}


		private void DrawAddSourceRow(string label, string tip, string helpKey,
			SourceRow row, Type[] types, GUIContent[] options)
		{
			List<Component> found = FindExistingSources(_character, types);
			bool present = found.Count > 0;
			bool hasOptions = options != null && options.Length > 0;

			SourceMode effectiveMode = !present
				? SourceMode.Create
				: (row.mode == SourceMode.Assign && (row.assign == null || !found.Contains(row.assign))
					? SourceMode.Keep
					: row.mode);

			Component resolvedExisting = null;
			string existingReason = null;
			if (present && effectiveMode == SourceMode.Keep)
				resolvedExisting = ResolveDefaultExistingForRow(row, _character, found, out existingReason, out _);

			string choice = present || (row.add && hasOptions)
				? SourceRowLabel(row, effectiveMode, resolvedExisting, found, options)
				: NoneLabel;

			string choiceTip = hasOptions || present ? tip : "Nothing in the project can fill this role yet.";
			if (present && effectiveMode == SourceMode.Keep && !string.IsNullOrEmpty(existingReason))
				choiceTip = choiceTip + "\n\n" + existingReason;

			PickerLook look = present
				? (effectiveMode == SourceMode.Keep ? PickerLook.Inert : PickerLook.Default)
				: (row.add && hasOptions ? PickerLook.Default : PickerLook.Empty);

			DrawChoiceRow(label, present, tip, helpKey, choice, choiceTip, anchor =>
			{
				Rect screen = new Rect(GUIUtility.GUIToScreenPoint(anchor.position), anchor.size);
				RigSetupTextDropdown.Show(screen, BuildSourceItems(row, effectiveMode, resolvedExisting, found, types, options, present));
			}, pickable: hasOptions || present, look: look);
		}

		private List<RigSetupTextDropdown.Item> BuildSourceItems(
			SourceRow row, SourceMode effectiveMode, Component resolvedExisting,
			List<Component> found, Type[] types, GUIContent[] options, bool present)
		{
			var items = new List<RigSetupTextDropdown.Item>();

			if (present)
			{
				string keepItemLabel = ExistingSourceKeepLabel(row, resolvedExisting, found);
				items.Add(RigSetupTextDropdown.Item.Pick(keepItemLabel, effectiveMode == SourceMode.Keep,
					() => { row.mode = SourceMode.Keep; row.assign = null; Repaint(); }));

				if (found.Count > 1)
				{
					items.Add(RigSetupTextDropdown.Item.SeparatorRow());
					for (int i = 0; i < found.Count; i++)
					{
						Component c = found[i];
						string itemName = OneClickSourceResolution.DisambiguatedName(c, found, _character);
						items.Add(RigSetupTextDropdown.Item.Pick("Assign: " + itemName,
							effectiveMode == SourceMode.Assign && row.assign == c,
							() => { row.mode = SourceMode.Assign; row.assign = c; Repaint(); }));
					}
				}
				items.Add(RigSetupTextDropdown.Item.SeparatorRow());
			}
			else
			{
				items.Add(RigSetupTextDropdown.Item.Pick(NoneLabel, !row.add, () =>
				{
					row.add = false;
					SaveSourcePick(row, types, present: false);
					Repaint();
				}));
				items.Add(RigSetupTextDropdown.Item.SeparatorRow());
			}

			for (int i = 0; i < options.Length; i++)
			{
				int captured = i;
				items.Add(RigSetupTextDropdown.Item.Pick(CreatePrefix + options[i].text,
					effectiveMode == SourceMode.Create && row.createIdx == captured && (present || row.add),
					() =>
					{
						if (present) row.mode = SourceMode.Create;
						row.createIdx = captured;
						if (!present) row.add = true;
						SaveSourcePick(row, types, present);
						Repaint();
					}));
			}
			return items;
		}

		private const string CreatePrefix = "Create: ";

		private static void SaveSourcePick(SourceRow row, Type[] types, bool present)
		{
			if (row == null) return;
			OneClickSourcePrefs.RecordUserPick(
				row.prefKey, types, row.defaultAdd, present, row.isContextMatch,
				row.add, row.createIdx, row.topBasePriority, row.candidateSignature);
		}

		private void ResetSourceRowsAndEvaluate()
		{
			ResetSourceRow(_audioRow);
			ResetSourceRow(_lookRow);
			ResetSourceRow(_dialogueRow);
			ResetSourceRow(_strainRow);
			ResetSourceRow(_lightRow);
			ClearNonPersistedBridgePicks();
			EvaluateSourceDefaultsForCharacter();
		}

		private static void ResetSourceRow(SourceRow row)
		{
			row.mode = SourceMode.Keep;
			row.assign = null;
			row.isContextMatch = false;
		}



		private void EvaluateSourceDefaultsForCharacter()
		{
			EnsureSourceTypes();
			var sourceCtx = new OneClickSourceContext(_character, SelectedFamily());
			EvaluateSourceDefault(_audioRow, _audioTypes, sourceCtx: null);
			EvaluateSourceDefault(_lookRow, _lookTypes, sourceCtx);
			EvaluateSourceDefault(_dialogueRow, _dialogueTypes, sourceCtx);
			EvaluateSourceDefault(_strainRow, _strainTypes, sourceCtx);
			EvaluateSourceDefault(_lightRow, _lightTypes, sourceCtx);
		}

		private static void EvaluateSourceDefault(SourceRow row, Type[] types, OneClickSourceContext sourceCtx)
		{
			OneClickSourcePrefs.SourceOverride? saved = OneClickSourcePrefs.TryLoadSourceOverride(row.prefKey, out OneClickSourcePrefs.SourceOverride loaded)
				? (OneClickSourcePrefs.SourceOverride?)loaded
				: null;

			OneClickSourcePrefs.DefaultCreateDecision decision = OneClickSourcePrefs.EvaluateDefaultCreate(
				types, row.defaultAdd, sourceCtx, saved);

			row.add = decision.add;
			row.createIdx = decision.createIdx;
			row.isContextMatch = decision.isContextMatch;
			row.topBasePriority = decision.topBasePriority;
			row.candidateSignature = decision.candidateSignature;
		}

		private string ExistingSourceKeepLabel(SourceRow row, Component target, List<Component> found)
		{
			if (target == null) return KeepLabel;
			if (found != null && found.Count > 1)
				return "Keep: " + OneClickSourceResolution.DisambiguatedName(target, found, _character);
			string single = row == _audioRow
				? target.gameObject.name
				: FaceCueComponentNames.Display(target.GetType());
			return "Keep: " + single;
		}

		private string SourceRowLabel(SourceRow row, SourceMode effectiveMode, Component resolvedExisting,
			List<Component> found, GUIContent[] options)
		{
			switch (effectiveMode)
			{
				case SourceMode.Keep:
					return ExistingSourceKeepLabel(row, resolvedExisting, found);
				case SourceMode.Assign:
					if (row.assign != null)
						return "Assign: " + OneClickSourceResolution.DisambiguatedName(row.assign, found, _character);
					return KeepLabel;
				default:
					if (options == null || options.Length == 0) return "(none)";
					return CreatePrefix + options[Mathf.Clamp(row.createIdx, 0, options.Length - 1)].text;
			}
		}



		private PreApplySources CapturePreApplySources(GameObject character)
		{
			EnsureSourceTypes();
			return new PreApplySources
			{
				audio = CaptureOneSource(_audioRow, _audioTypes, character),
				look = CaptureOneSource(_lookRow, _lookTypes, character),
				dialogue = CaptureOneSource(_dialogueRow, _dialogueTypes, character),
				strain = CaptureOneSource(_strainRow, _strainTypes, character),
				light = CaptureOneSource(_lightRow, _lightTypes, character),
			};
		}

		private OneClickSourceResolution.CapturedSourceTarget CaptureOneSource(SourceRow row, Type[] types, GameObject character)
		{
			if (character == null) return default;
			List<Component> found = FindExistingSources(character, types);
			if (found.Count == 0) return default;

			if (row.mode == SourceMode.Create) return default;
			if (row.mode == SourceMode.Assign && row.assign != null && found.Contains(row.assign))
				return OneClickSourceResolution.CaptureTarget(character, row.assign, isAmbiguousFallback: false);

			Component resolved = ResolveDefaultExistingForRow(row, character, found, out _, out bool ambiguous);
			return OneClickSourceResolution.CaptureTarget(character, resolved, ambiguous);
		}



		private void CreateSelectedSourcesUnder(GameObject parent, bool recordUndo)
			=> CreateSelectedSourcesUnderInternal(parent, preApply: null, recordUndo: recordUndo);


		private void CreateSelectedSourcesUnderInternal(GameObject parent, PreApplySources preApply, bool recordUndo)
		{
			if (parent == null) return;
			EnsureSourceTypes();

			GameObject host = OneClickExecutor.FindBrainHost(parent) ?? parent;
			SpeakerContext speaker = host.GetComponent<SpeakerContext>();
			FaceCueBrain brain = host.GetComponent<FaceCueBrain>();

			Component audioComp = ResolveSource(_audioRow, _audioTypes, parent, "Audio Source", recordUndo,
				preApply != null ? preApply.audio : default, out SourceMode audioMode, out bool audioAmbiguous);
			if (audioComp is AudioSource audio)
			{
				AssignObjectRef(speaker, "_audioSource", audio, recordUndo);
				AssignBoolField(speaker, "_audioSourceUnconfirmed", audioMode == SourceMode.Keep && audioAmbiguous, recordUndo);
			}
			else
			{
				AssignBoolField(speaker, "_audioSourceUnconfirmed", false, recordUndo);
			}

			Component look = ResolveSource(_lookRow, _lookTypes, parent, "Look Target Source", recordUndo,
				preApply != null ? preApply.look : default, out _, out _);
			if (look != null) AssignInterfaceRef(brain, "_lookTargetSource", look, recordUndo);

			Component dialogue = ResolveSource(_dialogueRow, _dialogueTypes, parent, "Dialogue State Source", recordUndo,
				preApply != null ? preApply.dialogue : default, out _, out _, host);
			if (dialogue != null) AssignInterfaceRef(brain, "_dialogueStateSource", dialogue, recordUndo);



			if (dialogue is FaceCueDialogueToolBridge)
				AssignObjectRefIfEmpty(dialogue, "_character", brain, recordUndo);

			Component strain = ResolveSource(_strainRow, _strainTypes, parent, "Strain Source", recordUndo,
				preApply != null ? preApply.strain : default, out _, out _);
			if (strain != null) AssignInterfaceRef(brain, "_strainSource", strain, recordUndo);

			Component light = ResolveSource(_lightRow, _lightTypes, parent, "Light Source", recordUndo,
				preApply != null ? preApply.light : default, out _, out _);
			if (light != null) AssignInterfaceRef(brain, "_lightSource", light, recordUndo);

			ApplySelectedBridges(parent, host, recordUndo);
		}

		private Component ResolveSource(SourceRow row, Type[] types, GameObject parent, string childName, bool recordUndo,
			OneClickSourceResolution.CapturedSourceTarget captured, out SourceMode effectiveMode, out bool isAmbiguousFallback,
			GameObject host = null)
		{
			isAmbiguousFallback = false;
			List<Component> found = FindExistingSources(parent, types);
			bool present = found.Count > 0;
			effectiveMode = present ? row.mode : SourceMode.Create;

			if (!present && !row.add) return null;
			if (types == null || types.Length == 0) return null;

			switch (effectiveMode)
			{
				case SourceMode.Keep:
				{
					if (!present) return null;
					Component resolved = OneClickSourceResolution.ResolveCapturedTarget(parent, captured);
					if (resolved != null)
					{
						isAmbiguousFallback = captured.isAmbiguousFallback;
						return resolved;
					}
					return ResolveDefaultExistingForRow(row, parent, found, out _, out isAmbiguousFallback);
				}

				case SourceMode.Assign:
				{
					if (!present) return null;
					Component resolved = OneClickSourceResolution.ResolveCapturedTarget(parent, captured);
					if (resolved != null) return resolved;
					if (row.assign != null && found.Contains(row.assign)) return row.assign;
					effectiveMode = SourceMode.Keep;
					return ResolveDefaultExistingForRow(row, parent, found, out _, out isAmbiguousFallback);
				}

				default:
				{
					Type chosen = types[Mathf.Clamp(row.createIdx, 0, types.Length - 1)];
					IOneClickSourceSetup setup = OneClickSourceSetups.Find(chosen);
					return setup != null
						? SetUpSource(setup, chosen, parent, host ?? parent, childName, recordUndo)
						: CreateSourceChild(parent, childName, chosen, recordUndo);
				}
			}
		}



		private Component SetUpSource(IOneClickSourceSetup setup, Type sourceType, GameObject parent, GameObject host,
			string childName, bool recordUndo)
		{
			var speaker = host.GetComponent<SpeakerContext>();
			var context = new OneClickSourceSetupContext(sourceType, parent, host.GetComponent<FaceCueBrain>(),
				speaker != null ? speaker.AudioSource : null, recordUndo);
			try
			{
				return setup.SetUp(context);
			}
			catch (Exception e)
			{
				FaceCueConsole.Error(
					"OneClick Source Setup " + FaceCueConsole.Value(setup.GetType().FullName) + " Failed.",
					"It stopped with " + FaceCueConsole.Value(e.Message) + " while setting up " +
					FaceCueConsole.Value(sourceType.Name) + ", so the wizard added it on a child object of its own instead. " +
					"Check the new source's inspector for what it still needs.",
					parent);
				return CreateSourceChild(parent, childName, sourceType, recordUndo);
			}
		}

		private Component CreateSourceChild(GameObject parent, string childName, Type componentType, bool recordUndo)
		{
			var go = new GameObject(childName);
			go.transform.SetParent(parent.transform, worldPositionStays: false);
			if (recordUndo) Undo.RegisterCreatedObjectUndo(go, "Add FaceCue Source");
			Component created = recordUndo ? Undo.AddComponent(go, componentType) : go.AddComponent(componentType);



			if (created is AudioSource audio) audio.playOnAwake = false;
			return created;
		}


		private static void AssignObjectRef(Component target, string field, UnityEngine.Object value, bool recordUndo)
		{
			if (target == null || value == null) return;
			var so = new SerializedObject(target);
			SerializedProperty prop = so.FindProperty(field);
			if (prop == null) return;
			prop.objectReferenceValue = value;
			if (recordUndo) so.ApplyModifiedProperties();
			else so.ApplyModifiedPropertiesWithoutUndo();
		}


		private static void AssignObjectRefIfEmpty(Component target, string field, UnityEngine.Object value, bool recordUndo)
		{
			if (target == null || value == null) return;
			var so = new SerializedObject(target);
			SerializedProperty prop = so.FindProperty(field);
			if (prop == null || prop.objectReferenceValue != null) return;
			prop.objectReferenceValue = value;
			if (recordUndo) so.ApplyModifiedProperties();
			else so.ApplyModifiedPropertiesWithoutUndo();
		}


		private static void AssignBoolField(Component target, string field, bool value, bool recordUndo)
		{
			if (target == null) return;
			var so = new SerializedObject(target);
			SerializedProperty prop = so.FindProperty(field);
			if (prop == null || prop.boolValue == value) return;
			prop.boolValue = value;
			if (recordUndo) so.ApplyModifiedProperties();
			else so.ApplyModifiedPropertiesWithoutUndo();
		}



		private static void AssignInterfaceRef(Component target, string field, UnityEngine.Object value, bool recordUndo)
		{
			if (target == null || value == null) return;
			var so = new SerializedObject(target);
			SerializedProperty inner = so.FindProperty(field)?.FindPropertyRelative("_object");
			if (inner == null) return;
			inner.objectReferenceValue = value;
			if (recordUndo) so.ApplyModifiedProperties();
			else so.ApplyModifiedPropertiesWithoutUndo();
		}




		private static void EnsureSourceTypes()
		{
			if (_audioTypes != null) return;




			_audioTypes = new[] { typeof(AudioSource) };
			_lookTypes = MonoImplementers(typeof(ILookTargetSource));
			_dialogueTypes = MonoImplementers(typeof(IDialogueStateSource));
			_strainTypes = MonoImplementers(typeof(IStrainSource));
			_lightTypes = MonoImplementers(typeof(ILightSource));

			_audioLabels = SourceLabels(_audioTypes);
			_lookLabels = SourceLabels(_lookTypes);
			_dialogueLabels = SourceLabels(_dialogueTypes);
			_strainLabels = SourceLabels(_strainTypes);
			_lightLabels = SourceLabels(_lightTypes);
		}

		private static Type[] MonoImplementers(Type iface)
		{
			var list = new List<Type>();
			foreach (Type t in TypeCache.GetTypesDerivedFrom(iface))
				if (typeof(MonoBehaviour).IsAssignableFrom(t) && OneClickDiscovery.IsLiveConcreteType(t))
					list.Add(t);
			Type[] sorted = list.ToArray();
			OneClickSourcePriorities.SortTypes(sorted);
			return sorted;
		}

		private static GUIContent[] SourceLabels(Type[] types)
		{
			var labels = new GUIContent[types.Length];
			for (int i = 0; i < types.Length; i++)
				labels[i] = new GUIContent(FaceCueComponentNames.Display(types[i]), types[i].FullName);
			return labels;
		}




		private void DrawGeneratedAssetRow(string path)
		{
			ChannelReport report = ReportForMap(path);
			bool expandable = report != null && (report.bindsSkipped.Count > 0 || report.emptyRecipes.Count > 0);

			bool expanded = expandable && _expandedSkips.Contains(report.channel);

			FaceCueEditorDrawers.HeadlessBox(() =>
			{
				Rect row = GUILayoutUtility.GetRect(1f, RowHeight + 2f, GUILayout.ExpandWidth(true));
				const float pickW = 96f;
				const float tuneW = 80f;
				const float gap = 6f;


				float x = row.x;
				float badgeH = FaceCueEditorDrawers.ClusterSectionCountBadgeHeight;
				float statusW = PillWidth("Partial");
				if (report != null)
					FaceCueClusterCard.CountBadge(new Rect(x, row.y + (row.height - badgeH) * 0.5f, statusW, badgeH), 0,
						overrideGlyph: MapMatchText(report), overrideTextColor: MapMatchColor(report));
				x += statusW + VerifyPillGap;


				_assetLabelStyle.normal.textColor = FaceCueEditorDrawers.Themer.FaceCueOneClickWizardPresentText;
				string name = MapLabel(path, withNoun: true);
				float nameW = Mathf.Min(_assetLabelStyle.CalcSize(new GUIContent(name)).x, Mathf.Max(0f, row.xMax - pickW - tuneW - 2f * gap - x));
				GUI.Label(new Rect(x, row.y, nameW, row.height), name, _assetLabelStyle);
				x += nameW + VerifyNameGap;

				var detailRect = new Rect(x, row.y, Mathf.Max(0f, row.xMax - pickW - tuneW - 2f * gap - x), row.height);
				if (report != null && detailRect.width > 0f)
				{
					if (expandable && GUI.Button(detailRect, GUIContent.none, GUIStyle.none))
					{
						if (expanded) _expandedSkips.Remove(report.channel);
						else _expandedSkips.Add(report.channel);
					}
					(string detail, float _) = ChannelDetail(report);
					if (expandable)
						FaceCueEditorDrawers.DrawLabelWithArrow(detailRect, detail, EditorStyles.miniLabel,
							expanded ? ThemedPrimitives.ArrowDirection.Down : ThemedPrimitives.ArrowDirection.Right,
							arrowFirst: false, arrowColor: FaceCueEditorDrawers.SectionArrowColor);
					else
						GUI.Label(detailRect, detail, EditorStyles.miniLabel);
				}

				string captured = path;
				var tuneRect = new Rect(row.xMax - tuneW, row.y + 1f, tuneW, row.height - 2f);
				FaceCueEditorDrawers.Button(tuneRect,
					new GUIContent("Tune It", "Opens this map in the Face Rig Designer, to reshape it on the character."),
					() => ShowInDesigner(captured), horizontalIndent: 0f, height: row.height - 2f, verticalGutter: 0f);

				var pickRect = new Rect(row.xMax - tuneW - gap - pickW, row.y, pickW, row.height);
				FaceCueEditorDrawers.GutterPicker(pickRect, "Show In", "Finds the file, in the Project window or on disk.",
					anchor => ShowAssetInMenu(anchor, captured));

				if (expanded)
				{

					float indent = statusW + VerifyPillGap;
					GUILayout.Space(2f);
					DrawSkippedBinds(report, indent);
					DrawEmptyRecipes(report, indent);
					GUILayout.Space(2f);
				}
			}, nested: true);
		}



		private ChannelReport ReportForMap(string path)
		{
			OneClickChannel channel;
			if (_generatedSolid.Contains(path)) channel = OneClickChannel.Expression;
			else if (!_generatedChannels.TryGetValue(path, out channel)) return null;
			if (_applyResult?.report == null) return null;
			for (int i = 0; i < _applyResult.report.channels.Count; i++)
				if (_applyResult.report.channels[i].channel == channel) return _applyResult.report.channels[i];
			return null;
		}



		[NonSerialized] private readonly Dictionary<string, OneClickChannel> _generatedChannels =
			new Dictionary<string, OneClickChannel>(StringComparer.Ordinal);
		[NonSerialized] private readonly HashSet<string> _generatedSolid = new HashSet<string>(StringComparer.Ordinal);



		private string MapLabel(string path, bool withNoun)
		{
			string label;
			if (_generatedSolid.Contains(path)) label = "Solid Emotion " + MapNoun;
			else if (_generatedChannels.TryGetValue(path, out OneClickChannel channel))
			{
				ChannelReport report = null;
				if (_applyResult?.report != null)
					for (int i = 0; i < _applyResult.report.channels.Count; i++)
						if (_applyResult.report.channels[i].channel == channel) report = _applyResult.report.channels[i];
				label = MapDisplayLabel(channel, report?.amplitudeCarrier);
			}
			else return AssetDisplayName(path);
			return withNoun ? label : WithoutMapNoun(label);
		}

		private static string WithoutMapNoun(string label)
			=> label.EndsWith(" " + MapNoun, StringComparison.Ordinal) ? label.Substring(0, label.Length - MapNoun.Length - 1) : label;



		private static int ChannelRank(OneClickChannel channel)
		{
			switch (channel)
			{
				case OneClickChannel.Viseme:     return 0;
				case OneClickChannel.Amplitude:  return 1;
				case OneClickChannel.Expression: return 2;
				case OneClickChannel.Prosody:    return 4;
				case OneClickChannel.Eyes:       return 5;
				default:                         return 9;
			}
		}

		private int MapRank(string path)
			=> _generatedSolid.Contains(path) ? 3
			: _generatedChannels.TryGetValue(path, out OneClickChannel channel) ? ChannelRank(channel)
			: 9;

		private void RefreshGeneratedChannels()
		{
			_generatedChannels.Clear();
			_generatedSolid.Clear();
			if (_generatedAssets == null) return;
			for (int i = 0; i < _generatedAssets.Count; i++)
			{
				var map = AssetDatabase.LoadAssetAtPath<RigMapAsset>(_generatedAssets[i]);
				if (map == null) continue;
				if (map is SolidEmotionRigMapAsset)
				{
					_generatedSolid.Add(_generatedAssets[i]);
					continue;
				}
				if (OneClickFace1.TryChannelForAssetType(map.GetType(), out OneClickChannel channel))
					_generatedChannels[_generatedAssets[i]] = channel;
			}
		}

		private void ShowAssetInMenu(Rect activator, string path)
		{
			bool has = !string.IsNullOrEmpty(path);
			var items = new List<RigSetupTextDropdown.Item>
			{
				has
					? RigSetupTextDropdown.Item.Pick("Project", false, () => PingAsset(path))
					: RigSetupTextDropdown.Item.DisabledHint("Project"),
				has
					? RigSetupTextDropdown.Item.Pick("Explorer", false, () => EditorUtility.RevealInFinder(path))
					: RigSetupTextDropdown.Item.DisabledHint("Explorer"),
			};
			Rect screen = new Rect(GUIUtility.GUIToScreenPoint(activator.position), activator.size);
			RigSetupTextDropdown.Show(screen, items);
		}



		private void ShowInDesigner(string path)
		{
			var map = AssetDatabase.LoadAssetAtPath<RigMapAsset>(path);


			if (map is SolidEmotionRigMapAsset solidMap)
			{
				RigSetupWindow.OpenWithSolidEmotionMap(AppliedBrain(), solidMap);
				return;
			}

			if (map == null || !OneClickFace1.TryChannelForAssetType(map.GetType(), out OneClickChannel channel))
			{
				RigSetupWindow.Open();
				return;
			}

			RigSetupChannel rigChannel = ToRigChannel(channel);
			int subMode = SpeechSubMode(channel);
			FaceCueBrain brain = AppliedBrain();

			if (brain == null)
			{
				RigSetupWindow.OpenWithSourceMap(map, rigChannel, subMode);
				return;
			}

			if (OneClickExecutor.GetBoundMap(brain.gameObject, channel) == map)
			{
				RigSetupWindow.OpenWithBrain(brain, rigChannel, subMode);
			}
			else
			{
				OneClickExecutor.BindMap(brain.gameObject, channel, map);
				RigSetupWindow.OpenAfterBrainAssetMutated(brain, rigChannel, subMode);
			}
		}


		private FaceCueBrain AppliedBrain()
		{
			GameObject appliedHost = OneClickExecutor.FindBrainHost(_appliedTarget);
			if (appliedHost != null)
			{
				FaceCueBrain applied = appliedHost.GetComponent<FaceCueBrain>();
				if (applied != null) return applied;
			}

			GameObject host = OneClickExecutor.FindBrainHost(_character);
			return host != null ? host.GetComponent<FaceCueBrain>() : null;
		}

		private static RigSetupChannel ToRigChannel(OneClickChannel channel)
		{
			switch (channel)
			{
				case OneClickChannel.Expression: return RigSetupChannel.Expression;
				case OneClickChannel.Eyes:       return RigSetupChannel.Eyes;
				case OneClickChannel.Prosody:    return RigSetupChannel.Prosody;
				default:                         return RigSetupChannel.Speech;
			}
		}


		private static int SpeechSubMode(OneClickChannel channel)
		{
			switch (channel)
			{
				case OneClickChannel.Viseme:    return 0;
				case OneClickChannel.Amplitude: return 1;
				default:                        return -1;
			}
		}

		private static void PingAsset(string path)
		{
			var obj = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(path);
			if (obj == null) return;
			Selection.activeObject = obj;
			EditorGUIUtility.PingObject(obj);
		}


		private static string AssetDisplayName(string path)
		{
			string name = System.IO.Path.GetFileName(path);
			const string tail = ".oneclick.asset";
			name = name.EndsWith(tail, StringComparison.OrdinalIgnoreCase)
				? name.Substring(0, name.Length - tail.Length)
				: System.IO.Path.GetFileNameWithoutExtension(name);

			int sep = name.LastIndexOf("__", StringComparison.Ordinal);
			string token = sep >= 0 ? name.Substring(sep + 2) : name;
			return Enum.TryParse(token, ignoreCase: true, out OneClickChannel channel)
				? channel.ToString()
				: token;
		}



		private void SetCharacter(GameObject go, bool deferSourceDefaults = false)
		{
			_character = go;
			_applyResult = null;
			_appliedTarget = null;
			_appliedCreatedInstance = false;
			_footprint = null;
			_generatedAssets = null;
			_readinessReport = null;
			_resolvedForFamilyId = null;
			_detection = null;
			_wasPrerequisiteUnmet = false;
			_expandedSkips.Clear();
			_variantOverride.Clear();

			ResetSourceRow(_audioRow);
			ResetSourceRow(_lookRow);
			ResetSourceRow(_dialogueRow);
			ResetSourceRow(_strainRow);
			ResetSourceRow(_lightRow);
			ClearNonPersistedBridgePicks();

			if (go == null)
			{
				_blendshapeNames = null;
				_boneNames = null;
				_rendererCount = _blendshapeCount = _boneCount = 0;
				_selectedFamilyId = null;
				_outputFolder = null;
				if (!deferSourceDefaults) EvaluateSourceDefaultsForCharacter();
				return;
			}

			_blendshapeNames = OneClickGather.BlendshapeNames(go);
			_boneNames = OneClickGather.BoneNames(go);
			_rendererCount = go.GetComponentsInChildren<SkinnedMeshRenderer>(true).Length;
			_blendshapeCount = _blendshapeNames.Count;
			_boneCount = _boneNames.Count;

			_detection = OneClickDetector.Detect(_blendshapeNames, _boneNames, OneClickFamilyRegistry.Families);
			_selectedFamilyId = _detection.Top != null ? _detection.Top.familyId : BlankFamilyId;
			_familyAuto = true;
			_speechSources = null;
			_sourcesForFamilyId = null;
			_pseudoSpeechSources = null;
			_pseudoSourcesForFamilyId = null;
			_smlSources = null;
			_smlSourcesForFamilyId = null;
			_eyeSources = null;
			_eyeSourcesForFamilyId = null;



			_outputFolder = DefaultFolderForCharacter(go);
			if (!deferSourceDefaults) EvaluateSourceDefaultsForCharacter();
		}

		private void EnsureReadiness()
		{
			IOneClickFamily family = SelectedFamily();


			if (family?.Recipe == null || _character == null)
			{
				_readinessReport = null;
				_resolvedForFamilyId = null;
				return;
			}

			if (_readinessReport != null &&
				string.Equals(_resolvedForFamilyId, family.Recipe.familyId, StringComparison.OrdinalIgnoreCase))
				return;

			List<string> leaves = OneClickExecutor.GatherLeaves(_character, family);


			var variants = OneClickExecutor.WithAutoEyeVariant(_variantOverride, AllChannels, _character, family);
			OneClickResolveResult resolved = OneClickResolver.Resolve(family, AllChannels, leaves, variants);


			OneClickExecutor.FillCanonicalRecipes(resolved);
			_readinessReport = resolved.report;
			_resolvedForFamilyId = family.Recipe.familyId;
		}




		private void Defer(Action action)
		{
			EditorApplication.delayCall += () =>
			{
				action();
				Repaint();
			};
		}



		private void ApplyInScene()
		{
			IOneClickFamily family = SelectedFamily();
			if (_character == null || family == null) return;

			GameObject target;
			bool createdInstance;
			if (!EditorUtility.IsPersistent(_character))
			{
				target = _character;
				createdInstance = false;
			}
			else
			{
				target = PrefabUtility.InstantiatePrefab(_character) as GameObject;
				if (target == null)
				{
					FaceCueConsole.Error(
						"Character " + FaceCueConsole.Value(_character.name) + " Not Placed in the Scene.",
						"Unity could not create an instance of the character's prefab, so OneClick did not set it up. " +
						"Check that the prefab opens on its own.",
						_character);
					return;
				}
				Undo.RegisterCreatedObjectUndo(target, "OneClick scene instance");
				Selection.activeGameObject = target;
				createdInstance = true;
			}



			PreApplySources preApply = CapturePreApplySources(_character);

			_appliedTarget = target;
			_appliedCreatedInstance = createdInstance;
			OneClickApplyFootprint.Snapshot before = OneClickApplyFootprint.Capture(target);
			try
			{
				_applyResult = OneClickExecutor.Apply(BuildApplyParams(target));
			}
			finally
			{
				EditorUtility.ClearProgressBar();
			}

			CreateSelectedSourcesUnderInternal(target, preApply, recordUndo: true);
			_footprint = OneClickApplyFootprint.Between(target, before, _applyResult.createdAssetPaths);
			if (_applyResult.blendshapeCensusRun) AfterCensus(AppliedBrain(), pushPrefabOverride: true);
			RefreshGenerated();
			RefreshGazePicks();
			ResetSourceRowsAndEvaluate();
			_step = Step.Verify;
		}



		private void ApplyToPrefab()
		{
			IOneClickFamily family = SelectedFamily();
			if (_character == null || family == null) return;

			string path = AssetDatabase.GetAssetPath(_character);
			if (string.IsNullOrEmpty(path))
			{
				FaceCueConsole.Error(
					"Character " + FaceCueConsole.Value(_character.name) + " Is Not a Prefab Asset.",
					"Applying into the prefab needs the character to be a prefab saved in the project, and it is not, " +
					"so nothing was set up. Apply to the scene instance instead, or save the character as a prefab.",
					_character);
				return;
			}

			PreApplySources preApply = CapturePreApplySources(_character);

			GameObject root = PrefabUtility.LoadPrefabContents(path);
			try
			{
				OneClickApplyParams p = BuildApplyParams(root);
				p.recordUndo = false;
				OneClickApplyFootprint.Snapshot before = OneClickApplyFootprint.Capture(root);
				_applyResult = OneClickExecutor.Apply(p);
				CreateSelectedSourcesUnderInternal(root, preApply, recordUndo: false);
				_footprint = OneClickApplyFootprint.Between(root, before, _applyResult.createdAssetPaths);



				if (_applyResult.blendshapeCensusRun)
				{
					GameObject censusHost = OneClickExecutor.FindBrainHost(root);
					AfterCensus(censusHost != null ? censusHost.GetComponent<FaceCueBrain>() : null,
						pushPrefabOverride: false);
				}

				PrefabUtility.SaveAsPrefabAsset(root, path);
			}
			finally
			{
				PrefabUtility.UnloadPrefabContents(root);
				EditorUtility.ClearProgressBar();
			}



			_appliedTarget = _character;
			_appliedCreatedInstance = false;
			RefreshGenerated();
			RefreshGazePicks();
			ResetSourceRowsAndEvaluate();
			_step = Step.Verify;
		}




		private static bool CensusProgress(int shapesDone, int shapesTotal, string meshName)
		{
			float fraction = shapesTotal > 0 ? (float)shapesDone / shapesTotal : 0f;
			return EditorUtility.DisplayCancelableProgressBar(
				"Blendshape Census",
				"Measuring " + meshName + "  (" + shapesDone + " of " + shapesTotal + " shapes)",
				fraction);
		}



		private void AfterCensus(FaceCueBrain brain, bool pushPrefabOverride)
		{
			BlendshapeCatalogueGroupBars.InvalidateAll();
			if (brain == null || !pushPrefabOverride || !brain.BlendshapeCatalogueAutoApply) return;

			string assetPath = FaceCuePrefabChain.NearestAssetPath(brain);
			if (string.IsNullOrEmpty(assetPath)) return;

			var so = new SerializedObject(brain);
			SerializedProperty entries = so.FindProperty("_blendshapeCatalogueEntries");
			SerializedProperty coverage = so.FindProperty("_blendshapeCatalogueCoverage");
			if (entries != null)
				PrefabUtility.ApplyPropertyOverride(entries, assetPath, InteractionMode.UserAction);
			if (coverage != null)
				PrefabUtility.ApplyPropertyOverride(coverage, assetPath, InteractionMode.UserAction);

			Debug.Log("[OneClick] Blendshape census saved to '" + assetPath + "'.", brain);
		}




		private OneClickApplyParams BuildApplyParams(GameObject target)
		{
			ReadBoundMaps();

			var mapActions = new Dictionary<OneClickChannel, OneClickMapAction>(AllChannels.Length);
			var channels = new List<OneClickChannel>(AllChannels.Length);
			for (int i = 0; i < AllChannels.Length; i++)
			{
				OneClickMapAction action = MapAction(AllChannels[i]);
				mapActions[AllChannels[i]] = action;
				if (action != OneClickMapAction.None) channels.Add(AllChannels[i]);
			}

			return new OneClickApplyParams
			{
				character = target,
				family = SelectedFamily(),
				channels = channels.ToArray(),
				mapActions = mapActions,
				solidEmotionMapAction = SolidMapAction(),

				installComponents = AnyDriverCreated(),
				driverKinds = EnabledDrivers(),



				createBrain = _createBrain && BrainStepAvailable(),
				wireBones = _wireBones && GazeStepAvailable(),
				applyEyeCalibration = ApplyEyeCalibration() && GazeStepAvailable(),
				runBlendshapeCensus = _runBlendshapeCensus && BlendshapeCatalogueScan.CanScan(out _),
				blendshapeCensusProgress = CensusProgress,
				resetComponents = _resetComponents.Count > 0 ? new List<Type>(_resetComponents).ToArray() : null,
				outputFolder = string.IsNullOrEmpty(_outputFolder) ? null : _outputFolder,
				characterName = _characterName,
				variantByChannel = _variantOverride.Count > 0 ? _variantOverride : null,
			};
		}



		private void RevertOnboarding()
		{
			string id = EffectiveCharacterId();

			bool ok = EditorUtility.DisplayDialog(
				"Undo Setup",
				"Undo this setup? This removes what it added to the character" +
				(_appliedCreatedInstance ? ", and the copy it placed in the scene," : "") +
				" and deletes the maps it created. Anything the character already had stays, and settings the " +
				"setup changed on it are not put back.",
				"Undo", "Cancel");
			if (!ok) return;

			int removed = TeardownAppliedTarget();
			int deleted = _footprint != null ? _footprint.DeleteCreatedAssets() : 0;
			Debug.Log("[OneClick] Undid setup for '" + id + "': removed " + removed + " component(s) or object(s), deleted " +
				deleted + " created rig-map asset(s).");

			_appliedTarget = null;
			_appliedCreatedInstance = false;
			_applyResult = null;
			_footprint = null;
			RefreshGenerated();
			ResetSourceRowsAndEvaluate();
			_step = Step.Apply;
		}



		private int TeardownAppliedTarget()
		{
			if (_appliedTarget == null) return 0;

			if (_appliedCreatedInstance)
			{

				Undo.DestroyObjectImmediate(_appliedTarget);
				return 1;
			}

			if (_footprint == null) return 0;

			if (EditorUtility.IsPersistent(_appliedTarget))
			{

				string path = AssetDatabase.GetAssetPath(_appliedTarget);
				if (string.IsNullOrEmpty(path)) return 0;

				GameObject root = PrefabUtility.LoadPrefabContents(path);
				try
				{
					int removed = _footprint.RemoveFrom(root, recordUndo: false);
					if (removed > 0) PrefabUtility.SaveAsPrefabAsset(root, path);
					return removed;
				}
				finally
				{
					PrefabUtility.UnloadPrefabContents(root);
				}
			}


			return _footprint.RemoveFrom(_appliedTarget, recordUndo: true);
		}



		private bool CanUndoSetup()
			=> _appliedTarget != null && (_appliedCreatedInstance || (_footprint != null && !_footprint.IsEmpty));

		private void BrowseOutputFolder()
		{
			string start = _outputFolder ?? "Assets";
			string abs = EditorUtility.OpenFolderPanel("OneClick output folder", start, string.Empty);
			if (string.IsNullOrEmpty(abs)) return;

			string projectRelative = ToProjectRelative(abs);
			if (projectRelative != null)
				_outputFolder = projectRelative;
			else
				EditorUtility.DisplayDialog("Outside the Project",
					"Pick a folder inside this project's Assets directory.", "OK");
		}



		private IOneClickFamily SelectedFamily() => OneClickFamilyRegistry.Find(_selectedFamilyId);

		private string StoredCharacterId()
		{
			GameObject host = PreexistingBrainHost();
			FaceCueBrain brain = host != null ? host.GetComponent<FaceCueBrain>() : null;
			return brain != null ? brain.OneClickCharacterId : null;
		}



		private string EffectiveCharacterId()
			=> _applyResult != null && !string.IsNullOrEmpty(_applyResult.characterId)
				? _applyResult.characterId
				: StoredCharacterId();


		private CharacterKind Kind()
		{
			if (_character == null) return CharacterKind.None;
			if (!EditorUtility.IsPersistent(_character)) return CharacterKind.SceneObject;

			PrefabAssetType type = PrefabUtility.GetPrefabAssetType(_character);
			if (type == PrefabAssetType.Regular || type == PrefabAssetType.Variant) return CharacterKind.ProjectPrefab;
			return CharacterKind.ProjectModel;
		}



		private void RefreshGenerated()
		{
			_generatedAssets = new List<string>();
			if (_applyResult != null)
				for (int i = 0; i < _applyResult.writtenAssetPaths.Count; i++)
					if (!_generatedAssets.Contains(_applyResult.writtenAssetPaths[i]))
						_generatedAssets.Add(_applyResult.writtenAssetPaths[i]);
			RefreshGeneratedChannels();


			var ranked = new List<(int rank, int index, string path)>(_generatedAssets.Count);
			for (int i = 0; i < _generatedAssets.Count; i++) ranked.Add((MapRank(_generatedAssets[i]), i, _generatedAssets[i]));
			ranked.Sort((a, b) => a.rank != b.rank ? a.rank.CompareTo(b.rank) : a.index.CompareTo(b.index));
			for (int i = 0; i < ranked.Count; i++) _generatedAssets[i] = ranked[i].path;
			_censusCache.Invalidate();
		}

		private static string FamilyMenuLabel(IOneClickFamily family)
		{
			string group = family.Group;
			string sub = family.SubFamily;
			if (!string.IsNullOrEmpty(group) && !string.IsNullOrEmpty(sub)) return group + "/" + sub;
			if (!string.IsNullOrEmpty(group)) return group;
			return family.Recipe?.displayName ?? "(unnamed)";
		}



		private static string DefaultFolderForCharacter(GameObject go)
		{
			UnityEngine.Object source = PrefabUtility.GetCorrespondingObjectFromSource(go);
			string assetPath = source != null ? AssetDatabase.GetAssetPath(source) : AssetDatabase.GetAssetPath(go);
			if (!string.IsNullOrEmpty(assetPath))
			{
				string dir = System.IO.Path.GetDirectoryName(assetPath);
				if (!string.IsNullOrEmpty(dir)) return dir.Replace('\\', '/');
			}
			return OneClickExecutor.DefaultOutputFolder;
		}

		private static string ToProjectRelative(string absolutePath)
		{
			string abs = absolutePath.Replace('\\', '/');
			string dataPath = Application.dataPath.Replace('\\', '/');
			if (string.Equals(abs, dataPath, StringComparison.OrdinalIgnoreCase)) return "Assets";
			if (abs.StartsWith(dataPath + "/", StringComparison.OrdinalIgnoreCase))
				return "Assets" + abs.Substring(dataPath.Length);
			return null;
		}

		private void EnsureStyles()
		{
			if (_assetLabelStyle == null)
			{
				_assetLabelStyle = new GUIStyle(EditorStyles.boldLabel)
				{
					alignment = TextAnchor.MiddleLeft,
					wordWrap = false,
					clipping = TextClipping.Clip,
					normal = { textColor = new Color(0.85f, 0.72f, 0.28f, 1f) },
				};
			}


			if (_rowNameStyle == null)
			{
				_rowNameStyle = new GUIStyle(EditorStyles.label)
				{
					alignment = TextAnchor.MiddleLeft,
					wordWrap = false,
					clipping = TextClipping.Clip,
				};
			}
		}
	}
}
#endif
