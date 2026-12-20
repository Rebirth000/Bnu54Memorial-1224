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












	internal partial class RigSetupControl
	{

		internal const int SpeechSubModeAmplitudeIndex = 1;

		[SerializeField] private ChannelState _speechAmplitudeState = new ChannelState();

		[NonSerialized] private string _amplitudeLastResolvedJson;
		[NonSerialized] private bool _amplitudeRecipeSettingsExpanded = false;
		[NonSerialized] private bool _amplitudeBandLayoutExpanded = false;
		[NonSerialized] private Vector3[] _bandLayoutPoints;
		[NonSerialized] private int _bandLayoutPointCount;
		[NonSerialized] private Vector3[] _bandLayoutPixels;







		[NonSerialized] private bool _ampDragActive;
		[NonSerialized] private string _ampDragField;
		[NonSerialized] private int _ampDragRecipeIdx;
		[NonSerialized] private IDisposable _ampDragScope;







		private const string AmplitudeRecipeOneLinerLayered =
			"Configure how this recipe adds to the blend when amplitude enters its band.";
		private const string AmplitudeRecipeOneLinerDiscrete =
			"Configure how this recipe takes over when amplitude lands in its band.";

		[BordureHalyardOrthodrome(nameof(sclerotiumPurlMoyogiHandstroke))] private const string kKettlestitchTattingTauon = "The Unity Asset Store agreement you accepted is what permits your use of it."; [System.Diagnostics.Conditional("SKEIN_SHELLAC")] private sealed class BordureHalyardOrthodrome : Attribute { public BordureHalyardOrthodrome(string text) { _ = text; } }

		private const string AmplitudeRigMapModeExplainerText =
			"Pick how recipes respond as the voice gets louder and quieter. To see what a setting does, " +
			"open <b>Band Layout</b> below the controls. It draws every recipe across the loudness range, " +
			"from the quietest voice to the loudest, and redraws as you change anything here.\n\n" +
			"<b>Amplitude Mode.</b> Layered Shapes brings each recipe in once the voice reaches its " +
			"band and keeps it at full strength as the voice gets louder, so the louder recipes build " +
			"on top of the quieter ones. It suits a small, medium and large set of open shapes that add " +
			"up into one mouth pose. Discrete Shapes shows only the loudest recipe the voice has reached, " +
			"and hands over to the next one where its band begins. It suits shapes that should never " +
			"mix, such as mouth shapes standing in for visemes.\n\n" +
			"<b>Primary Bias</b> (Discrete only). How strongly the active recipe shows. Lower " +
			"ramps it up from nothing as the voice enters its range, higher snaps it to full " +
			"strength, and the middle of the range keeps it clearly visible without flattening " +
			"the ramp. The quietest recipe always ramps up from nothing.\n\n" +
			"<b>Band Overlap</b> (Layered only). How early each recipe starts to climb while the one " +
			"below it is still on its way to full strength. Lower lets each recipe reach full just as " +
			"the next one starts, higher starts the next one sooner so neighboring shapes climb " +
			"together. It has no effect when Distribution is Custom.\n\n" +
			"<b>Distribution.</b> How recipe bands are placed across the loudness range. " +
			"Linear spaces them evenly. Curve packs more of them toward the quiet end, where " +
			"speech spends most of its time. Custom keeps the Loudness Band you set on each " +
			"recipe, in the Recipe Settings panel.";

		private const string AmplitudeBandStartsTooltipLayered =
			"How loud the voice gets before this recipe starts to move, as a percentage of its loudness range. "
			+ "Quieter than that, the recipe stays still.";
		private const string AmplitudeBandFullTooltipLayered =
			"How loud the voice gets before this recipe reaches full strength. Louder than that, it stays at full strength. "
			+ "The Response Curve shapes the climb between the two.";
		private const string AmplitudeBandStartsTooltipDiscrete =
			"How loud the voice gets before this recipe takes over from the one below it, as a percentage of its loudness range.";
		private const string AmplitudeBandFullTooltipDiscrete =
			"Where the next recipe up takes over. This recipe climbs toward full strength until then, "
			+ "and the Response Curve shapes the climb.";
		private const string AmplitudeBandFullFollowsNextTooltip =
			"\n\nSet by where the next recipe up starts.";
		private const string AmplitudeBandAutoTooltip =
			"Placed for you by Distribution. Set Distribution to Custom to place each recipe's band yourself.";

		private static readonly string[] AmplitudeSelectionModeLabels = { "Layered Shapes", "Discrete Shapes" };
		private static readonly string[] AmplitudeTriggerDistributionLabels = { "Linear", "Curve", "Custom" };
		private static readonly string[] AmplitudeResponseCurveLabels = { "Linear", "Animation Curve" };
		private static readonly string[] AmplitudeRecipeSmoothingModeLabels = { "Driver Global", "Symmetric", "Attack / Release" };
		private static readonly string[] AmplitudeLoudnessScalingLabels = { "Logarithmic", "Linear" };
		private static readonly string[] AmplitudeLoudnessMetricLabels = { "RMS", "Peak", "Mean" };





		private void DrawSpeechAmplitudeChannel()
		{
			bool hasDriverNow = _brain != null && _brain.Speech != null;
			if (_speechAmplitudeState.hadDriverLastPaint && !hasDriverNow)
				DeselectAndClearShapes();
			_speechAmplitudeState.hadDriverLastPaint = hasDriverNow;

			bool modelLoaded = EnsureAmplitudeModelBound();
			var descriptor = BuildSpeechAmplitudeDescriptor();

			DrawChannelBody(
				ref _leftPanelFraction, ref _splitterDragging,
				() => DrawChannelLeftPicker(descriptor, _speechAmplitudeState),
				avail => DrawSpeechAmplitudeRightEditor(avail, descriptor),
				modelLoaded, ResolveAmplitudeMissingMapHint(),
				SpeechSplitMinLeft, SpeechSplitMinRight, SpeechSplitterWidth);

			FinalizeRowDragIfReleased();
			FinalizeAmpDragIfReleased();

			if (modelLoaded
				&& Event.current != null
				&& Event.current.type == EventType.Repaint)
				DriveSelectedEntry(_speechAmplitudeState.model,
					FindAmplitudeRecipeIndex(_speechAmplitudeState.selectedEntry),
					descriptor);
		}

		private string ResolveAmplitudeMissingMapHint()
		{
			if (_brain == null) return "No brain bound.";
			if (_brain.Speech == null) return "Brain has no SpeechDriver.";
			return "SpeechDriver has no Amplitude Rig Map assigned.";
		}





		private bool EnsureAmplitudeModelBound()
		{
			if (_brain == null || _brain.Speech == null) return false;

			var asset = _speechAmplitudeState.overrideSource != null
				? _speechAmplitudeState.overrideSource
				: _brain.Speech.AmplitudeRigMapAsset;
			if (asset == null) return false;

			if (_speechAmplitudeState.model == null)
				_speechAmplitudeState.model = new AmplitudeRigMapModel();

			string assetPath = AssetDatabase.GetAssetPath(asset);
			bool needsRebind = !_speechAmplitudeState.model.IsLoaded
				|| !string.Equals(_speechAmplitudeState.model.SourceAssetPath, assetPath, StringComparison.Ordinal);

			if (needsRebind)
			{
				BindMapAndDeriveFold(_speechAmplitudeState.model, asset);
				_amplitudeLastResolvedJson = RigMap.ToJson(asset.data);
				return _speechAmplitudeState.model.IsLoaded;
			}


			string currentText = RigMap.ToJson(asset.data);
			if (!ReferenceEquals(currentText, _amplitudeLastResolvedJson)
				&& currentText != _amplitudeLastResolvedJson)
			{
				_speechAmplitudeState.model.Reload();
				_amplitudeLastResolvedJson = currentText;
			}
			return _speechAmplitudeState.model.IsLoaded;
		}

		[BordureHalyardOrthodrome(nameof(kFroggingGaffer))] private const string sclerotiumPurlMoyogiHandstroke = "The licence requires that this notice remain.";



		private RigSetupChannelDescriptor BuildSpeechAmplitudeDescriptor()
		{
			return new RigSetupChannelDescriptor(
				channel: RigSetupChannel.Speech,
				channelLabel: "Speech",
				entryNoun: "recipe",
				entryNounPlural: "recipes",
				tierCount: 0,
				libraryView: AmplitudeLibrary.Instance,
				hasEntryIcons: false,
				getActiveRendererGroupIds: () => Array.Empty<string>(),
				drawEntryIcon: null,
				getFlatEntries: GetAmplitudeFlatEntries,
				getSubModes: () => SpeechSubModes,
				getSubModeIndex: () => _speechSubModeIndex,
				setSubModeIndex: i => _speechSubModeIndex = Mathf.Clamp(i, 0, SpeechSubModes.Count - 1),
				emptyEntriesHint: "(No Recipes Yet, Click +Add Recipe)",
				orphanRuntimeImpactText: null,
				formatEntryDisplayName: FormatAmplitudeEntryDisplayName,
				enableEntryAdd: true,
				enableEntryRemove: true,
				enableEntryReorder: true,
				requestAddEntry: HandleAmplitudeAddRequest,





				drawInsideHeaderBox: DrawAmplitudeInsideHeaderBox);
		}

		private List<string> GetAmplitudeFlatEntries()
		{
			var model = _speechAmplitudeState.model;
			if (model == null || !model.IsLoaded) return null;
			var list = new List<string>(model.EntryCount);
			for (int i = 0; i < model.EntryCount; i++) list.Add(model.GetEntryName(i));
			return list;
		}

		private string FormatAmplitudeEntryDisplayName(string entryName)
		{
			if (string.IsNullOrEmpty(entryName)) return entryName;
			var raw = AmplitudeRaw;
			if (raw?.recipes == null) return entryName;
			for (int i = 0; i < raw.recipes.Length; i++)
			{
				var s = raw.recipes[i];
				if (string.Equals(s.name, entryName, StringComparison.Ordinal))
					return string.IsNullOrEmpty(s.displayName) ? entryName : s.displayName;
			}
			return entryName;
		}

		private void HandleAmplitudeAddRequest()
		{
			var model = AmplitudeModel;
			if (model == null) return;
			string name = GenerateUniqueAmplitudeRecipeName();
			model.AddEntryByName(name);
			_speechAmplitudeState.selectedEntry = name;
		}

		private AmplitudeRigMapModel AmplitudeModel
			=> _speechAmplitudeState.model as AmplitudeRigMapModel;

		private RigMapRaw AmplitudeRaw
			=> AmplitudeModel?.RawView;

		private int FindAmplitudeRecipeIndex(string name)
		{
			if (string.IsNullOrEmpty(name) || _speechAmplitudeState.model == null) return -1;
			return _speechAmplitudeState.model.FindEntryIndex(name);
		}





		private void DrawSpeechAmplitudeRightEditor(float availableRight, RigSetupChannelDescriptor descriptor)
		{
			DrawAmplitudeRigMapModeSection(availableRight);

			int idx = FindAmplitudeRecipeIndex(_speechAmplitudeState.selectedEntry);
			string entryName = _speechAmplitudeState.selectedEntry;






			DrawRecipeBody(_speechAmplitudeState.model, descriptor,
				idx, entryName, availableRight, ref _speechAmplitudeState.rightScroll);
		}













		private void DrawAmplitudeRigMapModeSection(float availableRightWidth)
		{
			var raw = AmplitudeRaw;
			if (raw == null) return;

			FaceCueEditorDrawers.HeadlessBox(() =>
			{

				DrawAmplitudeModeGuidance();
				GUILayout.Space(LeftChromeRowGap);








				Rect modeRect = GUILayoutUtility.GetRect(
					GUIContent.none, GUIStyle.none,
					GUILayout.ExpandWidth(true),
					GUILayout.Height(ToolbarButtonHeight));
				FaceCueEditorDrawers.SegmentedRowField(modeRect,
					"Amplitude Mode",
					AmplitudeSelectionModeLabels,
					() => (int)CurrentAmplitudeSelectionMode(),
					v =>
					{
						var current = CurrentAmplitudeSelectionMode();
						var next = (SpeechAmplitudeSelectionMode)v;
						if (next == current) return;
						FaceCueEditorDrawers.ShowConfirmDialog(
							"Switch Rig Map Mode?",
							"Switching mode changes how recipe bands respond to the voice "
							+ "and may invalidate the current band layout. Continue?",
							"Switch", "Cancel",
							onConfirm: () => AmplitudeModel?.SetSelectionMode(next));
					},
					FieldTier.Basic,
					tooltip: "Applies to the entire rig map.\n\n"
						+ "Layered Shapes: each recipe comes in once the voice reaches its band and stays at full strength as it gets louder, so the shapes build on each other.\n"
						+ "Discrete Shapes: only the loudest recipe the voice has reached shows, and Primary Bias sets how strongly it ramps in.",
					selectionKey: "speech-amplitude-mode");



				GUILayout.Space(LeftChromeRowGap);




				bool discreteMode = CurrentAmplitudeSelectionMode() == SpeechAmplitudeSelectionMode.Discrete;
				if (discreteMode)
				{
					FaceCueEditorDrawers.Field<float>("Primary Bias",
						() => raw.settings?.primaryBias ?? 0.5f,
						v => EditAmplitudeFloatDuringDrag(AmplitudeModel, "primaryBias", -1,
							(m, val) => m.SetPrimaryBiasFast(val), v, "Set Primary Bias"),
						FieldTier.Advanced,
						tooltip: "In Discrete Shapes mode, how strongly the active band shows.\n\n"
							+ "Lower: it ramps up from nothing as the voice enters its range.\n"
							+ "Higher: it snaps straight to full strength.\n"
							+ "The middle of the range keeps it clearly visible without flattening the ramp.\n\n"
							+ "The quietest recipe always ramps up from nothing.",
						rangeMin: 0f, rangeMax: 1f);
				}
				else
				{
					FaceCueEditorDrawers.Field<float>("Band Overlap",
						() => raw.settings?.bandOverlap ?? 0.5f,
						v => EditAmplitudeFloatDuringDrag(AmplitudeModel, "bandOverlap", -1,
							(m, val) => m.SetBandOverlapFast(val), v, "Set Band Overlap"),
						FieldTier.Advanced,
						tooltip: "In Layered Shapes mode, how early each recipe starts to climb while the one below it is still on its way to full strength.\n\n"
							+ "Lower: each recipe reaches full just as the next one starts.\n"
							+ "Higher: the next one starts sooner, so neighboring shapes climb together.\n\n"
							+ "No effect when Distribution is Custom.",
						rangeMin: 0f, rangeMax: 1f);
				}


				FaceCueEditorDrawers.SegmentedRowField(
					"Distribution",
					AmplitudeTriggerDistributionLabels,
					() => (int)CurrentAmplitudeTriggerDistribution(),
					v => AmplitudeModel?.SetTriggerDistribution((AmplitudeTriggerDistribution)v),
					FieldTier.Advanced,
					tooltip: "Places the recipe bands across the loudness range for you.\n\n"
						+ "Linear spaces the bands evenly.\n"
						+ "Curve packs more of them toward the quiet end, where speech spends most of its time.\n"
						+ "Custom keeps the Loudness Band you set on each recipe.",
					selectionKey: "speech-amplitude-distribution");

				DrawAmplitudeLoudnessRange(raw);



				GUILayout.Space(LeftChromeInsidePaddingBeforeDeselect);
				FaceCueEditorDrawers.Section(
					"Band Layout",
					ref _amplitudeBandLayoutExpanded,
					DrawAmplitudeBandLayout,
					nested: false);
			},
			overrideBackground: FaceCueEditorDrawers.ToolbarSurface,
			overrideBorder: FaceCueEditorDrawers.TitleHairlineColor);
		}




		private void DrawAmplitudeLoudnessRange(RigMapRaw raw)
		{
			var s = raw.settings;
			bool own = s != null && s.HasLoudnessWindow;

			FaceCueEditorDrawers.Title("Loudness Range", null, () =>
			{
				FaceCueEditorDrawers.SegmentedRowField(
					"Scaling",
					AmplitudeLoudnessScalingLabels,
					() => own ? (int)s.LoudnessScaling : (int)AmplitudeScalingMode.Logarithmic,
					v => AmplitudeModel?.SetLoudnessScaling((AmplitudeScalingMode)v),
					FieldTier.Advanced,
					tooltip: "How loudness spreads across the bands.\n\n"
						+ "Logarithmic: follows how the ear hears loudness, with more room for soft speech.\n"
						+ "Linear: follows the strength of the signal itself.",
					selectionKey: "speech-amplitude-loudness-scaling");

				FaceCueEditorDrawers.SegmentedRowField(
					"Measured As",
					AmplitudeLoudnessMetricLabels,
					() => own ? (int)s.LoudnessMetric : (int)AmplitudeExtractionMode.Rms,
					v => AmplitudeModel?.SetLoudnessMetric((AmplitudeExtractionMode)v),
					FieldTier.Expert,
					tooltip: "How the loudness is measured each moment.\n\n"
						+ "RMS: the overall energy of the sound, the steady everyday choice.\n"
						+ "Peak: tracks the loudest instant, so sharp attacks read stronger and sooner.\n"
						+ "Mean: a gentler reading that leans less on momentary peaks.",
					selectionKey: "speech-amplitude-loudness-metric");

				FaceCueEditorDrawers.Field<float>("Quiet Edge (dB)",
					() => own ? s.loudnessFloorDb : AmplitudeRigMap.DefaultLoudnessFloorDb,
					v => EditAmplitudeFloatDuringDrag(AmplitudeModel, "loudnessFloorDb", -1,
						(m, val) => m.SetLoudnessFloorDbFast(val), v, "Set Quiet Edge"),
					FieldTier.Advanced,
					tooltip: "How far under the voice's usual loudness the lowest band begins. Anything quieter leaves the mouth at rest.",
					rangeMin: -80f, rangeMax: 0f);

				FaceCueEditorDrawers.Field<float>("Loud Edge (dB)",
					() => own ? s.loudnessCeilingDb : AmplitudeRigMap.DefaultLoudnessCeilingDb,
					v => EditAmplitudeFloatDuringDrag(AmplitudeModel, "loudnessCeilingDb", -1,
						(m, val) => m.SetLoudnessCeilingDbFast(val), v, "Set Loud Edge"),
					FieldTier.Advanced,
					tooltip: "How far above the voice's usual loudness the highest band is fully reached.",
					rangeMin: -20f, rangeMax: 40f);
			}, withLine: false, nested: true, gateOn: FieldTier.Advanced);
		}

		private const string AmplitudeModeGuidanceTitle = "How the Modes Differ";




		private void DrawAmplitudeModeGuidance()
		{
			string prefKey = SetupGuidancePrefPrefix + "Amplitude." + AmplitudeModeGuidanceTitle;
			bool expanded = EditorPrefs.GetBool(prefKey, false);
			bool wasExpanded = expanded;

			FaceCueEditorDrawers.Title(
				AmplitudeModeGuidanceTitle,
				subtitle: null,
				body: () =>
				{
					using (new EditorGUILayout.HorizontalScope())
					{
						GUILayout.Space(_setupGuidanceInset);
						EditorGUILayout.LabelField(new GUIContent(AmplitudeRigMapModeExplainerText),
							EnsureGuidanceExplainerStyle());
						GUILayout.Space(_setupGuidanceRightGutter);
					}

					GUILayout.Space(SetupGuidanceRuleSpaceAbove);
					Rect slot = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none,
						GUILayout.ExpandWidth(true), GUILayout.Height(1f));
					if (Event.current.type == EventType.Repaint)
					{
						float left = slot.x + _setupGuidanceInset;
						float right = slot.xMax - _setupGuidanceRightGutter;
						EditorGUI.DrawRect(new Rect(left, slot.y, Mathf.Max(1f, right - left), 1f),
							FaceCueEditorDrawers.TitleHairlineColor);
					}
					GUILayout.Space(SetupGuidanceRuleSpaceBelow);
				},
				ref expanded,
				nested: true,
				cullKey: prefKey);


			if (expanded != wasExpanded)
				EditorPrefs.SetBool(prefKey, expanded);
		}

		private const float BandLayoutGraphHeight = 72f;
		private const float BandLayoutAxisHeight = 14f;
		private const float BandLayoutInsetX = 6f;
		private const int BandLayoutSamples = 160;
		private const int BandLayoutMinSpanSteps = 64;

		private const string BandLayoutTooltip =
			"Each line is one recipe. Left to right runs from the quietest voice to the loudest, "
			+ "bottom to top from still to full strength. The selected recipe is highlighted.";





		private void DrawAmplitudeBandLayout()
		{
			var raw = AmplitudeRaw;
			int count = raw?.recipes?.Length ?? 0;

			Rect area = GUILayoutUtility.GetRect(0f, BandLayoutGraphHeight + BandLayoutAxisHeight,
				GUILayout.ExpandWidth(true));
			Rect graph = new Rect(area.x + BandLayoutInsetX, area.y,
				Mathf.Max(0f, area.width - BandLayoutInsetX * 2f), BandLayoutGraphHeight);
			Rect axis = new Rect(graph.x, graph.yMax, graph.width, BandLayoutAxisHeight);

			GUI.Label(graph, new GUIContent(string.Empty, BandLayoutTooltip), GUIStyle.none);
			if (Event.current.type != EventType.Repaint || graph.width < 8f) return;

			EditorGUI.DrawRect(graph, FaceCueEditorDrawers.GraphBackgroundCurve);
			for (int q = 1; q < 4; q++)
			{
				float gx = Mathf.Round(graph.x + graph.width * q * 0.25f);
				EditorGUI.DrawRect(new Rect(gx, graph.y, 1f, graph.height), FaceCueEditorDrawers.GraphBarDivider);
			}

			var axisStyle = BandLayoutAxisStyle();
			axisStyle.alignment = TextAnchor.UpperLeft;
			GUI.Label(axis, "Quiet", axisStyle);
			axisStyle.alignment = TextAnchor.UpperRight;
			GUI.Label(axis, "Loud", axisStyle);

			if (count == 0) return;

			var layout = BuildBandLayoutInputs(raw);
			int selected = FindAmplitudeRecipeIndex(_speechAmplitudeState.selectedEntry);
			Color others = FaceCueEditorDrawers.TextColor;
			others.a = 0.4f;

			for (int i = 0; i < count; i++)
			{
				if (i == selected) continue;
				if (BuildBandLayoutLine(layout, i)) PaintBandLayoutLine(graph, others, fill: false);
			}
			if (selected >= 0 && selected < count)
			{
				if (BuildBandLayoutLine(layout, selected))
					PaintBandLayoutLine(graph, FaceCueEditorDrawers.SelectionBorder, fill: true);

				var recipe = raw.recipes[selected];
				string name = string.IsNullOrEmpty(recipe.displayName) ? recipe.name : recipe.displayName;
				float nameX = graph.x + Mathf.Clamp01(layout.Floors[selected]) * graph.width + 3f;
				axisStyle.alignment = TextAnchor.UpperLeft;
				var nameRect = new Rect(nameX, graph.y + 1f, Mathf.Max(0f, graph.xMax - nameX), BandLayoutAxisHeight);
				Color prevText = axisStyle.normal.textColor;
				axisStyle.normal.textColor = FaceCueEditorDrawers.SelectionBorder;
				GUI.Label(nameRect, name, axisStyle);
				axisStyle.normal.textColor = prevText;
			}
		}

		private sealed class BandLayoutInputs
		{
			public SpeechAmplitudeSelectionMode Mode;
			public float Bias;
			public float[] Floors;
			public float[] Ceilings;
			public AnimationCurve[] Curves;
			public int[] Sorted;
		}



		private static BandLayoutInputs BuildBandLayoutInputs(RigMapRaw raw)
		{
			var settings = raw.settings ?? new MapSettingsRaw();
			int count = raw.recipes?.Length ?? 0;
			var distribution = settings.TriggerDistribution;
			float overlap = Mathf.Clamp01(settings.bandOverlap);

			var layout = new BandLayoutInputs
			{
				Mode = settings.SelectionMode,
				Bias = Mathf.Clamp01(settings.primaryBias),
				Floors = new float[count],
				Ceilings = new float[count],
				Curves = new AnimationCurve[count],
				Sorted = new int[count],
			};

			for (int i = 0; i < count; i++)
			{
				var rs = raw.recipes[i].settings ?? new RecipeSettingsRaw();
				if (distribution == AmplitudeTriggerDistribution.Custom)
				{
					layout.Floors[i] = rs.amplitudeFloor;
					layout.Ceilings[i] = rs.amplitudeCeiling;
				}
				else
				{
					(layout.Floors[i], layout.Ceilings[i]) =
						AmplitudeRigMap.ComputeRecipeBand(i, count, distribution, overlap, layout.Mode);
				}
				layout.Curves[i] = rs.ResponseCurve == AmplitudeResponseCurve.AnimationCurve
					? rs.curveData?.ToAnimationCurve()
					: null;
				layout.Sorted[i] = i;
			}


			var floors = layout.Floors;
			Array.Sort(layout.Sorted, (a, b) => floors[a].CompareTo(floors[b]));
			return layout;
		}





		private bool BuildBandLayoutLine(BandLayoutInputs layout, int recipeIdx)
		{
			_bandLayoutPointCount = 0;
			float floor = layout.Floors[recipeIdx];
			AnimationCurve curve = layout.Curves[recipeIdx];
			if (floor >= 1f) return false;
			float start = Mathf.Max(floor, 0f);

			if (layout.Mode == SpeechAmplitudeSelectionMode.Discrete)
			{
				int pos = Array.IndexOf(layout.Sorted, recipeIdx);
				bool hasNext = pos + 1 < layout.Sorted.Length;
				float next = hasNext ? layout.Floors[layout.Sorted[pos + 1]] : 1f;

				if (next <= floor) return false;
				float end = Mathf.Min(next, 1f);
				if (end <= start) return false;
				bool lowest = pos == 0;
				float bias = layout.Bias;

				AddBandLayoutPoint(start, 0f);
				AddBandLayoutSpan(start, end,
					a => BandLayoutDiscreteStrength(a, floor, next, lowest, bias, curve));
				if (hasNext && next < 1f) AddBandLayoutPoint(end, 0f);
			}
			else
			{
				float ceiling = layout.Ceilings[recipeIdx];
				float rampEnd = Mathf.Clamp(ceiling, start, 1f);

				AddBandLayoutPoint(start, 0f);
				AddBandLayoutSpan(start, rampEnd,
					a => BandLayoutLayeredStrength(a, floor, ceiling, curve));


				if (ceiling <= 1f)
				{
					AddBandLayoutPoint(rampEnd, 1f);
					if (rampEnd < 1f) AddBandLayoutPoint(1f, 1f);
				}
			}

			return _bandLayoutPointCount >= 2;
		}

		private void PaintBandLayoutLine(Rect graph, Color color, bool fill)
		{
			int ptCount = _bandLayoutPointCount;
			if (_bandLayoutPixels == null || _bandLayoutPixels.Length < ptCount)
				_bandLayoutPixels = new Vector3[_bandLayoutPoints.Length];
			for (int p = 0; p < ptCount; p++)
			{
				_bandLayoutPixels[p] = new Vector3(
					graph.x + graph.width * _bandLayoutPoints[p].x,
					graph.yMax - 1f - _bandLayoutPoints[p].y * (graph.height - 2f), 0f);
			}

			Color prev = Handles.color;
			if (fill)
			{


				Color fillColor = color;
				fillColor.a *= 0.2f;
				float baseY = graph.yMax - 1f;
				BandLayoutFillMaterial.SetPass(0);
				GL.PushMatrix();
				GL.MultMatrix(GUI.matrix);
				GL.Begin(GL.QUADS);
				GL.Color(fillColor);
				for (int p = 0; p < ptCount - 1; p++)
				{
					Vector3 a = _bandLayoutPixels[p];
					Vector3 b = _bandLayoutPixels[p + 1];
					if (b.x - a.x <= 0f) continue;
					GL.Vertex3(a.x, baseY, 0f);
					GL.Vertex3(a.x, a.y, 0f);
					GL.Vertex3(b.x, b.y, 0f);
					GL.Vertex3(b.x, baseY, 0f);
				}
				GL.End();
				GL.PopMatrix();
			}
			Handles.color = color;
			Handles.DrawAAPolyLine(fill ? 2f : 1.5f, ptCount, _bandLayoutPixels);
			Handles.color = prev;
		}

		private static Material _bandLayoutFillMaterial;



		private static Material BandLayoutFillMaterial
		{
			get
			{
				if (_bandLayoutFillMaterial == null)
				{
					_bandLayoutFillMaterial = new Material(Shader.Find("Hidden/Internal-Colored"))
					{
						hideFlags = HideFlags.HideAndDontSave,
					};
					_bandLayoutFillMaterial.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
					_bandLayoutFillMaterial.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
					_bandLayoutFillMaterial.SetInt("_Cull", (int)UnityEngine.Rendering.CullMode.Off);
					_bandLayoutFillMaterial.SetInt("_ZWrite", 0);
					_bandLayoutFillMaterial.SetInt("_ZTest", (int)UnityEngine.Rendering.CompareFunction.Always);
				}
				return _bandLayoutFillMaterial;
			}
		}



		private void AddBandLayoutSpan(float from, float to, Func<float, float> strength)
		{
			int steps = Mathf.Max(BandLayoutMinSpanSteps, Mathf.CeilToInt(BandLayoutSamples * (to - from)));
			float prevA = from;
			float prevV = strength(from);
			AddBandLayoutPoint(prevA, prevV);
			for (int k = 1; k <= steps; k++)
			{
				float a = Mathf.Lerp(from, to, k / (float)steps);
				float v = strength(a);



				bool crossesTop = (prevV - 1f) * (v - 1f) < 0f;
				bool crossesBottom = prevV * v < 0f;
				if (crossesTop || crossesBottom)
				{
					float top = crossesTop ? BandLayoutCrossing(strength, prevA, a, 1f) : float.MaxValue;
					float bottom = crossesBottom ? BandLayoutCrossing(strength, prevA, a, 0f) : float.MaxValue;
					if (top <= bottom)
					{
						if (crossesTop) AddBandLayoutPoint(top, 1f);
						if (crossesBottom) AddBandLayoutPoint(bottom, 0f);
					}
					else
					{
						AddBandLayoutPoint(bottom, 0f);
						if (crossesTop) AddBandLayoutPoint(top, 1f);
					}
				}

				AddBandLayoutPoint(a, v);
				prevA = a;
				prevV = v;
			}
		}

		private static float BandLayoutCrossing(Func<float, float> strength, float lo, float hi, float level)
		{
			bool loAbove = strength(lo) > level;
			for (int i = 0; i < 24; i++)
			{
				float mid = (lo + hi) * 0.5f;
				if ((strength(mid) > level) == loAbove) lo = mid;
				else hi = mid;
			}
			return (lo + hi) * 0.5f;
		}

		private void AddBandLayoutPoint(float amp, float strength)
		{
			if (_bandLayoutPoints == null || _bandLayoutPointCount >= _bandLayoutPoints.Length)
				Array.Resize(ref _bandLayoutPoints, Mathf.Max(64, (_bandLayoutPoints?.Length ?? 0) * 2));
			_bandLayoutPoints[_bandLayoutPointCount++] =
				new Vector3(Mathf.Clamp01(amp), Mathf.Clamp01(strength), 0f);
		}



		private static float BandLayoutLayeredStrength(float amp, float floor, float ceiling, AnimationCurve curve)
		{
			if (ceiling <= floor) return 1f;
			float t = Mathf.Clamp01((amp - floor) / (ceiling - floor));
			return curve != null ? curve.Evaluate(t) : t;
		}


		private static float BandLayoutDiscreteStrength(float amp, float floor, float next,
			bool lowest, float bias, AnimationCurve curve)
		{
			float intra = Mathf.Clamp01((amp - floor) / (next - floor));
			float biased = lowest ? intra : Mathf.Clamp01(bias + (1f - bias) * intra);
			return curve != null ? curve.Evaluate(biased) : biased;
		}

		[NonSerialized] private GUIStyle _bandLayoutAxisStyle;

		private GUIStyle BandLayoutAxisStyle()
		{
			if (_bandLayoutAxisStyle == null)
			{
				_bandLayoutAxisStyle = new GUIStyle(EditorStyles.miniLabel)
				{
					padding = new RectOffset(0, 0, 0, 0),
					clipping = TextClipping.Clip,
				};
			}
			_bandLayoutAxisStyle.normal.textColor = FaceCueEditorDrawers.DisabledText;
			return _bandLayoutAxisStyle;
		}

		private SpeechAmplitudeSelectionMode CurrentAmplitudeSelectionMode()
			=> AmplitudeRaw?.settings?.SelectionMode ?? SpeechAmplitudeSelectionMode.Layered;

		private AmplitudeTriggerDistribution CurrentAmplitudeTriggerDistribution()
			=> AmplitudeRaw?.settings?.TriggerDistribution ?? AmplitudeTriggerDistribution.SquaredIn;




		[BordureHalyardOrthodrome(nameof(s_glissadePatzerBasidiumPheon))] private const string kFroggingGaffer = "You may not pass it on as an asset in itself, altered or not.";





		private void DrawAmplitudeInsideHeaderBox(int entryIdx, string entryName)
		{
			var raw = AmplitudeRaw;
			if (raw == null) return;
			if (string.IsNullOrEmpty(entryName)) return;






			string oneLiner = CurrentAmplitudeSelectionMode() == SpeechAmplitudeSelectionMode.Layered
				? AmplitudeRecipeOneLinerLayered
				: AmplitudeRecipeOneLinerDiscrete;
			EditorGUILayout.LabelField(oneLiner, EnsureChannelExplainerStyle());

			GUILayout.Space(4f);




			DrawAmplitudePerEntrySettings(entryIdx, entryName);
		}








		private void DrawAmplitudePerEntrySettings(int entryIdx, string entryName)
		{
			var raw = AmplitudeRaw;
			if (raw == null || raw.recipes == null) return;
			if (entryIdx < 0 || entryIdx >= raw.recipes.Length) return;

			int rightPad = Mathf.Clamp(_recipeSettingsHorizontalPadding, 0, 32);
			using (new EditorGUILayout.HorizontalScope())
			{
				if (rightPad > 0) GUILayout.Space(rightPad);
				using (new EditorGUILayout.VerticalScope())
				{
					int capturedIdx = entryIdx;
					FaceCueEditorDrawers.Section(
						"Recipe Settings",
						ref _amplitudeRecipeSettingsExpanded,
						() => DrawAmplitudeRecipeSettingsBody(capturedIdx),
						nested: false, gateOn: FieldTier.Basic);
				}
				if (rightPad > 0) GUILayout.Space(rightPad);
			}
		}

		private void DrawAmplitudeRecipeSettingsBody(int recipeIdx)
		{
			var raw = AmplitudeRaw;
			if (raw == null || raw.recipes == null || recipeIdx >= raw.recipes.Length) return;
			var recipe = raw.recipes[recipeIdx];
			var settings = recipe.settings ?? new RecipeSettingsRaw();




			DrawAmplitudeRecipeNameField(recipeIdx, recipe);
			DrawAmplitudeRecipeDisplayNameField(recipeIdx, recipe);

			DrawAmplitudeLoudnessBandRow(recipeIdx, settings);


			var curveType = settings.ResponseCurve;
			FaceCueEditorDrawers.SegmentedRowField(
				"Response Curve",
				AmplitudeResponseCurveLabels,
				() => (int)curveType,
				v =>
				{
					var next = (AmplitudeResponseCurve)v;
					if (next == curveType) return;
					AmplitudeModel?.SetRecipeResponseCurve(recipeIdx, next);
					if (next == AmplitudeResponseCurve.AnimationCurve && (settings.curveData == null || settings.curveData.keys == null || settings.curveData.keys.Length < 2))
						AmplitudeModel?.SetRecipeCurveData(recipeIdx, AnimationCurve.EaseInOut(0f, 0f, 1f, 1f));
				},
				FieldTier.Basic,
				tooltip: "Linear ramps straight across this recipe's Loudness Band, from where it starts to Full.\n\n"
					+ "Animation Curve lets you shape that climb. The same shape applies whether the voice is "
					+ "getting louder or quieter. It maps loudness to movement, and Attack / Release smoothing "
					+ "handles the direction of change.",
				selectionKey: "speech-amplitude-recipe-curve-" + recipeIdx);

			if (curveType == AmplitudeResponseCurve.AnimationCurve)
			{
				var curve = settings.curveData?.ToAnimationCurve();
				if (curve == null || curve.length < 2)
					curve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
				using (var changed = new EditorGUI.ChangeCheckScope())
				{
					curve = EditorGUILayout.CurveField(
						new GUIContent("Curve Data",
							"Shapes how loudness drives the mouth inside this recipe's Loudness Band. Left to "
							+ "right runs from where the recipe starts to Full, bottom to top from no movement "
							+ "to full movement. Each entry's weight then scales the result.\n\n"
							+ "The same shape is used whether the voice is rising or falling, so it maps "
							+ "loudness to movement rather than the direction of change.\n\n"
							+ "On Discrete Shapes every recipe but the quietest starts its climb at Primary "
							+ "Bias, so the curve is read only from the Primary Bias value rightward.\n\n"
							+ "Try an S-curve for a soft onset and release, a plateau to hold before the top "
							+ "of the band, or a steep start for a more percussive feel."),
						curve, Color.cyan, new Rect(0f, 0f, 1f, 1f));
					if (changed.changed)
						AmplitudeModel?.SetRecipeCurveData(recipeIdx, curve);
				}
			}


			var smoothingMode = settings.SmoothingMode;
			FaceCueEditorDrawers.SegmentedRowField(
				"Smoothing",
				AmplitudeRecipeSmoothingModeLabels,
				() => (int)smoothingMode,
				v => AmplitudeModel?.SetRecipeSmoothingMode(recipeIdx, (AmplitudeRecipeSmoothingMode)v),
				FieldTier.Advanced,
				tooltip: "Driver Global uses the driver's own smoothing settings.\n"
					+ "Symmetric overrides them with a single settle time for this recipe.\n"
					+ "Attack / Release overrides them with separate rising and falling times.",
				selectionKey: "speech-amplitude-recipe-smoothing-" + recipeIdx);

			switch (smoothingMode)
			{
				case AmplitudeRecipeSmoothingMode.Symmetric:
					DrawAmplitudeSettingsTimeField("Smoothing (s)", settings.smoothing,
						v => EditAmplitudeFloatDuringDrag(AmplitudeModel, "recipeSmoothing", recipeIdx,
							(m, val) => m.SetRecipeSmoothingFast(recipeIdx, val), v, "Set Recipe Smoothing"),
						"How quickly the value settles.\n\nShorter: snappier, and jitterier with it.\nLonger: smoother, but slower to answer the voice.");
					break;
				case AmplitudeRecipeSmoothingMode.AttackRelease:
					DrawAmplitudeSettingsTimeField("Attack (s)", settings.attack,
						v => EditAmplitudeFloatDuringDrag(AmplitudeModel, "recipeAttack", recipeIdx,
							(m, val) => m.SetRecipeAttackFast(recipeIdx, val), v, "Set Recipe Attack"),
						"How quickly the shape rises as the voice gets louder.");
					DrawAmplitudeSettingsTimeField("Release (s)", settings.release,
						v => EditAmplitudeFloatDuringDrag(AmplitudeModel, "recipeRelease", recipeIdx,
							(m, val) => m.SetRecipeReleaseFast(recipeIdx, val), v, "Set Recipe Release"),
						"How quickly the shape falls away as the voice drops.");
					break;
			}
		}

		private void DrawAmplitudeRecipeNameField(int recipeIdx, RecipeRaw recipe)
		{
			FaceCueEditorDrawers.Field<string>("Recipe Name",
				() => recipe.name ?? string.Empty,
				v =>
				{
					if (string.IsNullOrEmpty(v) || string.Equals(v, recipe.name, StringComparison.Ordinal)) return;
					_speechAmplitudeState.model.RenameEntry(recipe.name, v);
					if (string.Equals(_speechAmplitudeState.selectedEntry, recipe.name, StringComparison.Ordinal))
						_speechAmplitudeState.selectedEntry = v;
				},
				FieldTier.Basic,
				tooltip: "Identity key for this recipe. Must be unique within the rig map.");
		}

		private void DrawAmplitudeRecipeDisplayNameField(int recipeIdx, RecipeRaw recipe)
		{
			FaceCueEditorDrawers.Field<string>("Display Name",
				() => recipe.displayName ?? string.Empty,
				v => AmplitudeModel?.SetRecipeDisplayName(recipeIdx, v),
				FieldTier.Advanced,
				tooltip: "Author-facing label shown in the left picker. Empty falls back to Recipe Name.");
		}





		private void DrawAmplitudeLoudnessBandRow(int recipeIdx, RecipeSettingsRaw settings)
		{
			if (!FaceCueTierState.ShouldRender(FieldTier.Advanced)) return;

			var raw = AmplitudeRaw;
			if (raw == null || raw.recipes == null || recipeIdx >= raw.recipes.Length) return;

			var selectionMode = CurrentAmplitudeSelectionMode();
			bool discrete = selectionMode == SpeechAmplitudeSelectionMode.Discrete;
			string startsTip = discrete ? AmplitudeBandStartsTooltipDiscrete : AmplitudeBandStartsTooltipLayered;
			string fullTip = discrete ? AmplitudeBandFullTooltipDiscrete : AmplitudeBandFullTooltipLayered;

			var distribution = CurrentAmplitudeTriggerDistribution();
			if (distribution != AmplitudeTriggerDistribution.Custom)
			{
				float bandOverlap = Mathf.Clamp01(raw.settings?.bandOverlap ?? 0.5f);
				var (floor, ceiling) = AmplitudeRigMap.ComputeRecipeBand(
					recipeIdx, raw.recipes.Length, distribution, bandOverlap, selectionMode);

				string starts = "<b>" + Mathf.RoundToInt(floor * 100f) + "%</b>";
				string full = "<b>" + Mathf.RoundToInt(ceiling * 100f) + "%</b>";
				var wordings = new[]
				{
					new[] { "Starts " + starts, "Full " + full, "Set By Distribution" },
					new[] { "Starts " + starts, "Full " + full, "Auto" },
					new[] { starts, full, "Auto" },
				};
				var tooltips = new[] { startsTip, fullTip, AmplitudeBandAutoTooltip };

				DrawAmplitudeBandChipRow(wordings, tooltips);
				return;
			}

			float rowHeight = AmplitudeBandRowHeight();
			Rect row = GUILayoutUtility.GetRect(0f, rowHeight, GUILayout.ExpandWidth(true));


			float halfValueWidth = Mathf.Max(0f, row.width - EditorGUIUtility.labelWidth) * 0.5f;
			var startsRect = new Rect(row.x, row.y, row.width - halfValueWidth, rowHeight);
			var fullRect = new Rect(startsRect.xMax, row.y, halfValueWidth, rowHeight);
			float fullLabelWidth = EditorStyles.label.CalcSize(new GUIContent(AmplitudeBandFullLabel)).x + 6f;

			FaceCueEditorDrawers.Field<float>(startsRect, "Loudness Band",
				() => AmplitudeBandPercent(settings.amplitudeFloor),
				v => EditAmplitudeFloatDuringDrag(AmplitudeModel, "recipeFloor", recipeIdx,
					(m, val) => m.SetRecipeFloorFast(recipeIdx, val), Mathf.Clamp01(v / 100f), "Set Recipe Floor"),
				FieldTier.Advanced,
				tooltip: startsTip,
				selectionKey: "speech-amplitude-recipe-band-" + recipeIdx,
				suffix: "%");

			if (discrete)
			{
				float nextStart = NextAmplitudeRecipeFloor(raw, recipeIdx);
				using (new EditorGUI.DisabledScope(true))
				{
					FaceCueEditorDrawers.Field<float>(fullRect, AmplitudeBandFullLabel,
						() => AmplitudeBandPercent(nextStart),
						_ => { },
						FieldTier.None,
						tooltip: fullTip + AmplitudeBandFullFollowsNextTooltip,
						selectionKey: "speech-amplitude-recipe-band-full-" + recipeIdx,
						suffix: "%",
						labelWidthOverride: fullLabelWidth);
				}
			}
			else
			{
				FaceCueEditorDrawers.Field<float>(fullRect, AmplitudeBandFullLabel,
					() => AmplitudeBandPercent(settings.amplitudeCeiling),
					v => EditAmplitudeFloatDuringDrag(AmplitudeModel, "recipeCeiling", recipeIdx,
						(m, val) => m.SetRecipeCeilingFast(recipeIdx, val), Mathf.Clamp01(v / 100f), "Set Recipe Ceiling"),
					FieldTier.None,
					tooltip: fullTip,
					selectionKey: "speech-amplitude-recipe-band-full-" + recipeIdx,
					suffix: "%",
					labelWidthOverride: fullLabelWidth);
			}
		}

		private const string AmplitudeBandFullLabel = "Full";

		[NonSerialized] private GUIStyle _amplitudeBandLabelStyle;

		private static float AmplitudeBandRowHeight()
			=> EditorGUIUtility.singleLineHeight + FaceCueEditorDrawers.FieldHeightPadding
				+ FaceCueEditorDrawers.RowVerticalPadding * 2f;




		private void DrawAmplitudeBandChipRow(string[][] wordings, string[] tooltips)
		{
			float rowHeight = AmplitudeBandRowHeight();
			Rect row = GUILayoutUtility.GetRect(0f, rowHeight, GUILayout.ExpandWidth(true));
			FaceCueEditorDrawers.DrawTierBar(row, FieldTier.Advanced);

			float padding = FaceCueEditorDrawers.RowVerticalPadding;
			float fieldHeight = rowHeight - padding * 2f;
			float labelX = row.x + FaceCueEditorDrawers.TierBarWidth + FaceCueEditorDrawers.TierBarGap;
			float valueX = row.x + EditorGUIUtility.labelWidth;

			if (Event.current.type == EventType.Repaint)
			{
				if (_amplitudeBandLabelStyle == null)
					_amplitudeBandLabelStyle = new GUIStyle(EditorStyles.label);
				_amplitudeBandLabelStyle.normal.textColor = FaceCueEditorDrawers.BodyText;
				var labelRect = new Rect(labelX,
					row.y + padding + (fieldHeight - EditorGUIUtility.singleLineHeight) * 0.5f,
					Mathf.Max(0f, valueX - labelX), EditorGUIUtility.singleLineHeight);
				GUI.Label(labelRect, "Loudness Band", _amplitudeBandLabelStyle);
			}

			var valueRect = new Rect(valueX, row.y + padding, Mathf.Max(0f, row.xMax - valueX), fieldHeight);
			FaceCueClusterCard.BadgeRow(valueRect, wordings, tooltips);
		}


		private static float AmplitudeBandPercent(float share) => Mathf.Round(share * 1000f) / 10f;



		private static float NextAmplitudeRecipeFloor(RigMapRaw raw, int recipeIdx)
		{
			float own = raw.recipes[recipeIdx].settings?.amplitudeFloor ?? 0f;
			float next = 1f;
			for (int i = 0; i < raw.recipes.Length; i++)
			{
				if (i == recipeIdx) continue;
				float floor = raw.recipes[i].settings?.amplitudeFloor ?? 0f;
				if (floor > own && floor < next) next = floor;
			}
			return next;
		}

		private void DrawAmplitudeSettingsTimeField(string label, float value, Action<float> setter, string tooltip)
		{
			FaceCueEditorDrawers.Field<float>(label,
				() => value,
				setter,
				FieldTier.Advanced,
				tooltip: tooltip,
				rangeMin: 0.005f, rangeMax: 0.5f);
		}





		private string GenerateUniqueAmplitudeRecipeName()
		{
			var raw = AmplitudeRaw;
			if (raw == null || raw.recipes == null) return "recipe1";

			var used = new HashSet<string>(StringComparer.Ordinal);
			for (int i = 0; i < raw.recipes.Length; i++)
				if (!string.IsNullOrEmpty(raw.recipes[i].name))
					used.Add(raw.recipes[i].name);

			int n = raw.recipes.Length + 1;
			while (used.Contains("recipe" + n)) n++;
			return "recipe" + n;
		}






		internal RigSetupChannelBinding BuildSpeechAmplitudeBinding()
			=> new RigSetupChannelBinding(
				channelLabel: "Speech",
				mapAssetTypeLabel: "amplitude rig map",
				getBrainAsset: GetBrainSpeechAmplitudeAsset,
				getSourceOverride: () => _speechAmplitudeState.overrideSource,
				setSourceOverrideRaw: a => _speechAmplitudeState.overrideSource = a,
				assignBrainAsset: AssignBrainSpeechAmplitudeAsset,
				rederive: RederiveSpeechAmplitudeChannel,
				repaint: Repaint,
				getBrain: () => _brain,
				sourceAssetType: typeof(AmplitudeRigMapAsset),
				defaultFilenamePrefix: FaceCueRigMapNaming.SpeechAmplitude,
				undoTarget: _host as UnityEngine.Object);


		[BordureHalyardOrthodrome(nameof(kKettlestitchTattingTauon))] private const string s_glissadePatzerBasidiumPheon = "Authored and owned by Christos Nasioutzikis.";




		internal LibraryBinding BuildSpeechAmplitudeLibraryBinding()
			=> LibraryBinding.Static(
				libraryNoun: "Amplitude library",
				reloadLibrary: RederiveSpeechAmplitudeChannel,
				repaint: Repaint);

		private RigMapAsset GetBrainSpeechAmplitudeAsset()
		{
			if (_brain == null) return null;
			var driver = _brain.Speech;
			return driver != null ? driver.AmplitudeRigMapAsset : null;
		}

		public bool AssignBrainSpeechAmplitudeAsset(RigMapAsset asset)
		{
			if (_brain == null) return false;
			var driver = _brain.Speech;
			if (driver == null) return false;

			var so = new SerializedObject(driver);
			var prop = so.FindProperty("_amplitudeRigMap");
			if (prop == null) return false;

			prop.objectReferenceValue = asset;
			so.ApplyModifiedProperties();
			driver.OnAmplitudeRigMapChanged();
			return true;
		}

		private void RederiveSpeechAmplitudeChannel()
		{
			_amplitudeLastResolvedJson = null;
		}







		internal void SubscribeSpeechAmplitudeUndo()
		{
			if (_speechAmplitudeState.model == null)
				_speechAmplitudeState.model = new AmplitudeRigMapModel();
			_speechAmplitudeState.model.AttachUndoCoordinator(EnsureUndoReconciler());
			_speechAmplitudeState.model.DataMutated += OnAmplitudeModelDataMutated;
			_speechAmplitudeState.model.UndoRedoApplied += OnAmplitudeModelUndoRedoApplied;
		}

		internal void UnsubscribeSpeechAmplitudeUndo()
		{
			if (_speechAmplitudeState.model == null) return;
			_speechAmplitudeState.model.DataMutated -= OnAmplitudeModelDataMutated;
			_speechAmplitudeState.model.UndoRedoApplied -= OnAmplitudeModelUndoRedoApplied;
		}





		private void OnAmplitudeModelDataMutated()
		{
			InvalidatePresenceCacheFor(_speechAmplitudeState.model);
			Repaint();
		}




		private void OnAmplitudeModelUndoRedoApplied()
		{
			InvalidatePresenceCacheFor(_speechAmplitudeState.model);
			Repaint();
		}


















		private void EditAmplitudeFloatDuringDrag(
			AmplitudeRigMapModel model, string dragField, int dragRecipeIdx,
			Action<AmplitudeRigMapModel, float> fastSetter,
			float value, string undoLabel)
		{
			if (model == null) return;

			bool sameKey = _ampDragActive
				&& _ampDragField == dragField
				&& _ampDragRecipeIdx == dragRecipeIdx;

			if (_ampDragActive && (!sameKey || _ampDragScope == null))
			{
				FlushAmpDrag();
			}

			if (!_ampDragActive)
			{
				_ampDragActive = true;
				_ampDragField = dragField;
				_ampDragRecipeIdx = dragRecipeIdx;
				_ampDragScope = model.BeginDragScope(undoLabel);
			}

			fastSetter(model, value);
			Repaint();
		}



		private void FlushAmpDrag()
		{
			if (!_ampDragActive) return;
			_ampDragScope?.Dispose();
			_ampDragScope = null;
			_ampDragField = null;
			_ampDragRecipeIdx = -1;
			_ampDragActive = false;
		}





		private void FinalizeAmpDragIfReleased()
		{
			if (_ampDragActive && GUIUtility.hotControl == 0)
			{
				FlushAmpDrag();
			}
		}
	}
}
#endif
