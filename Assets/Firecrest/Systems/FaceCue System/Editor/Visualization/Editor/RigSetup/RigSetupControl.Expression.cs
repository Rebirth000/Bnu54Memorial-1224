// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	internal partial class RigSetupControl
	{












		private RigMapModel ExpressionModel
			=> _expressionState.model as RigMapModel;







		public RigMapAsset ExpressionSourceAsset
			=> RigSetupChannelOnboarding.ResolveAsset(BuildExpressionBinding());


		public bool ExpressionSourceIsDecoupled
			=> RigSetupChannelOnboarding.IsDecoupled(BuildExpressionBinding());


		public RigSetupChannelState ExpressionSourceState
			=> RigSetupChannelOnboarding.ComputeState(BuildExpressionBinding());





		public bool AssignBrainExpressionAsset(RigMapAsset asset)
		{
			if (_brain == null) return false;
			var driver = _brain.Emotion;
			if (driver == null) return false;

			var so = new SerializedObject(driver);
			var prop = so.FindProperty("_rigExpressionMap");
			if (prop == null) return false;

			prop.objectReferenceValue = asset;
			so.ApplyModifiedProperties();
			driver.RebuildExpressionBackend();
			return true;
		}








		public bool AssignBrainExpressionLibraryAsset(FaceCueLibraryAsset asset)
		{
			if (_brain == null) return false;
			var driver = _brain.Emotion;
			if (driver == null) return false;

			var so = new SerializedObject(driver);
			var prop = so.FindProperty("_expressionLibrary");
			if (prop == null) return false;

			prop.objectReferenceValue = asset;
			so.ApplyModifiedProperties();
			return true;
		}


		[GulesPesadeTattingRigel(HyperonEntrechatGules)] private const string intarsiaPilasterTopgallant = "Licensed through the Unity Asset Store, under the terms set out there.";



		internal RigSetupChannelBinding BuildExpressionBinding()
			=> new RigSetupChannelBinding(
				channelLabel: "Expression",
				mapAssetTypeLabel: "layered emotion rig map",
				getBrainAsset: GetBrainExpressionAsset,
				getSourceOverride: () => _expressionState.overrideSource,
				setSourceOverrideRaw: a => _expressionState.overrideSource = a,
				assignBrainAsset: AssignBrainExpressionAsset,
				rederive: RederiveExpressionChannel,
				repaint: Repaint,
				getBrain: () => _brain,
				sourceAssetType: typeof(ExpressionRigMapAsset),
				defaultFilenamePrefix: FaceCueRigMapNaming.Expression,
				undoTarget: _host as UnityEngine.Object);






		internal LibraryBinding BuildExpressionLibraryBinding()
		{
			if (!Firecrest.Systems.FaceCue.Editor.FaceCueVisibility.IsLibraryDynamic(
					Firecrest.Systems.FaceCue.Editor.FaceCueLibraryChannel.Expression))
				return LibraryBinding.Static("Expression library",
					() => { ReloadExpressionLibrary(); SnapExpressionSelection(); }, Repaint);
			return LibraryBinding.ScriptableObject(
				libraryNoun: "Expression library",
				resolveAsset: () => Firecrest.Systems.FaceCue.Editor.LibraryResolver
					.ResolveExpressionLibraryAsset(_brain, _expressionState.overrideLibrary as ExpressionLibraryAsset),
				getBrainAsset: () => _brain != null && _brain.Emotion != null
					? _brain.Emotion.ExpressionLibraryAsset : null,
				getWindowOverride: () => _expressionState.overrideLibrary,
				setWindowOverride: a => _expressionState.overrideLibrary = a,
				assignBrainAsset: AssignBrainExpressionLibraryAsset,
				assetType: typeof(ExpressionLibraryAsset),
				isFieldEditable: () => true,
				reloadLibrary: () => { ReloadExpressionLibrary(); SnapExpressionSelection(); },
				repaint: Repaint);
		}






		internal RigSetupChannelDescriptor BuildExpressionDescriptor()
			=> new RigSetupChannelDescriptor(
				channel: RigSetupChannel.Expression,
				channelLabel: "Expression",
				entryNoun: "recipe",
				entryNounPlural: "recipes",
				tierCount: 0,
				libraryView: _expressionState.library,
				hasEntryIcons: true,
				getActiveRendererGroupIds: AcquireExpressionActiveGroupIds,
				drawEntryIcon: DrawExpressionEntryIcon,
				getFlatEntries: GetExpressionFlatEntries,
				getSubModes: () => ExpressionSubModes,
				getSubModeIndex: () => _expressionSubModeIndex,
				setSubModeIndex: SetExpressionSubMode,
				emptyEntriesHint: ResolveExpressionEmptyHint(),
				orphanRuntimeImpactText:
					"If an emotion references this expression, it still plays, but with default "
					+ "timing instead of the values you authored in the library.",
				formatEntryDisplayName: LibraryDisplayName(() => _expressionState.library, TitleCaseEntryName),
				setupGuidanceTitle: ExpressionSetupGuidanceTitle,
				setupGuidanceBody: ExpressionSetupGuidanceBody);




		private const string ExpressionSetupGuidanceTitle = "How to Make the Expressions Work Together";

		private const string ExpressionSetupGuidanceBody =
			"Everything here is about the set as a whole rather than the expression you have open. You "
			+ "are not authoring emotions on this screen. You are authoring the pieces an emotion is "
			+ "assembled from, each playing at whatever share of its strength that emotion asks for, so "
			+ "what carries a feeling is the combination rather than any one piece. That assembly is what "
			+ "separates this way of working from the solid one, where each emotion is authored directly "
			+ "as its own set of shapes and nothing is shared between them.\n\n"

			+ "<b>Why the pieces are built this way.</b> When someone reads a face, their eyes go to the "
			+ "eyes and brow first, whatever the feeling is, and the mouth is read last. That is why the "
			+ "pieces above the mouth carry a feeling from its first moment, and most emotions still have "
			+ "a full mouth of their own on top. A feeling is a few shared pieces in different proportions "
			+ "rather than a shape of its own, which is how the subtler emotions are built on real faces "
			+ "too. While a character speaks, the words come first on the mouth shapes they share with "
			+ "an emotion, and the brow and eyes carry the feeling through the whole line. And a real "
			+ "expression arrives in an order, the eyes and nose first, the "
			+ "brow and the smile after, which is what the timing on each piece is for.\n\n"

			+ "<b>Author every expression at its strongest.</b> Take each one as far as you would ever "
			+ "want to see it, then stop short of distortion. Every emotion that reaches for it decides "
			+ "how much to take, and it can only ask for less than what you authored, never for more. An "
			+ "expression built halfway quietly caps every emotion standing on it.\n\n"

			+ "<b>Tune the pieces, not one emotion.</b> Every emotion takes its own share of each "
			+ "expression, and those shares ship with FaceCue. An expression reshaped until one emotion "
			+ "looks right can throw every other emotion that uses it out of balance. Match each "
			+ "expression to its reference sketch instead. If the set reads too strong or too weak on your "
			+ "character, adjust it evenly: all of it together, or one area at a time, such as every eye "
			+ "piece or every mouth piece. Play whole emotions in the preview to check the result, and "
			+ "when something reads wrong in several of them, look for the area to adjust rather than one "
			+ "piece to fix.\n\n"

			+ "<b>Match the sketch in spirit.</b> A reference sketch shows the feel of an expression, how "
			+ "strong it is and how its parts sit against each other, rather than a pose to copy exactly. "
			+ "Where a sketch is lopsided, which side it favours is not a rule. The exception is the few "
			+ "expressions whose descriptions say they are one-sided, the single raised brow, the single "
			+ "wide eye and the smirk. They play together, so keep them on the same side as each other. "
			+ "Mixing the sides is still your call, but play the emotions that use them first.\n\n"

			+ "<b>An emotion is the whole face, and the scene decides how much of it.</b> Build each one "
			+ "as the complete expression rather than a restrained version of one. A performance plays an "
			+ "emotion at less than full whenever a scene calls for less, and that is what carries "
			+ "restraint. Authoring the restraint in leaves nothing to take away later.\n\n"

			+ "<b>Keep emotion and speech on separate shapes.</b> Where the rig gives you enough to "
			+ "choose from, leave the shapes the mouth uses for speech out of these expressions. Emotion "
			+ "and speech play at once, and on separate shapes both can show in full. On the same shape "
			+ "they have to share it, so while the character speaks the emotion keeps only part of that "
			+ "shape. On a smaller rig some overlap is unavoidable and perfectly fine. It just wants to be "
			+ "a decision rather than an accident.\n\n"

			+ "<b>One exception on purpose.</b> The gasp opens the mouth a little, so surprise and fear "
			+ "can catch their breath. It is the one piece that touches a shape speech uses, it is kept "
			+ "small, and the words simply talk over it.";

		private void DrawExpressionEntryIcon(string entryName, int tierIdx, Rect rect)
		{
			if (string.IsNullOrEmpty(entryName) || rect.width <= 0f || rect.height <= 0f) return;
			var tex = RigSetupIconLoader.LoadFlat(_expressionState.library, "Expressions", entryName, RigSetupIconLoader.ChannelExpressions);
			DrawRigSetupEntryIconRounded(rect, tex);
		}






		private List<string> GetExpressionFlatEntries()
		{
			if (_expressionState.model == null || _expressionState.model.EntryCount == 0)
				return null;
			var names = new List<string>(_expressionState.model.EntryCount);
			foreach (var n in _expressionState.model.GetAllEntryNames())
				if (!string.IsNullOrEmpty(n)) names.Add(n);

			if (EntryOrderMode == 0) names.Sort(StringComparer.Ordinal);






			if (_expressionPreviewEmotion != null)
			{
				var bound = BuildBoundExpressionSet(_expressionPreviewEmotion);
				names.RemoveAll(n => !bound.Contains(n));
			}
			return names;
		}




		private HashSet<string> BuildBoundExpressionSet(string emotion)
		{
			var set = new HashSet<string>(StringComparer.Ordinal);
			var emotes = GetExpressionEmotionLibrary()?.GetEmotesForEmotion(emotion);
			if (emotes == null) return set;
			for (int i = 0; i < emotes.Length; i++)
				if (!string.IsNullOrEmpty(emotes[i].recipe)) set.Add(emotes[i].recipe);
			return set;
		}




		private string ResolveExpressionEmptyHint()
		{
			if (_expressionState.model == null || _expressionState.model.EntryCount == 0)
				return "(No Recipes on This Rig Map)";
			if (_expressionPreviewEmotion != null)
				return "(No Expressions Bound to " + _expressionPreviewEmotion + " on this rig)";
			return null;
		}

		private string[] AcquireExpressionActiveGroupIds()
			=> _brain?.Emotion?.ActiveRendererGroupIds;

		private RigMapAsset GetBrainExpressionAsset()
		{
			if (_brain == null) return null;
			var driver = _brain.Emotion;
			return driver != null ? driver.RigExpressionMapAsset : null;
		}





		public void SetExpressionSourceAsset(RigMapAsset asset)
			=> RigSetupChannelOnboarding.SetSourceAsset(BuildExpressionBinding(), asset);





		internal void SubscribeExpressionUndo()
		{
			if (_expressionState.model == null) _expressionState.model = new RigMapModel();
			_expressionState.model.AttachUndoCoordinator(EnsureUndoReconciler());
			_expressionState.model.DataMutated += OnExpressionModelDataMutated;
			_expressionState.model.UndoRedoApplied += OnExpressionModelUndoRedoApplied;
		}

		internal void UnsubscribeExpressionUndo()
		{
			if (_expressionState.model == null) return;
			_expressionState.model.DataMutated -= OnExpressionModelDataMutated;
			_expressionState.model.UndoRedoApplied -= OnExpressionModelUndoRedoApplied;
		}

		private void OnExpressionModelDataMutated()
		{
			InvalidatePresenceCacheFor(_expressionState.model);
			_expressionState.conflicts = LibraryAlignmentChecker.Detect(
				_expressionState.model, _expressionState.library);
			Repaint();
		}

		private void OnExpressionModelUndoRedoApplied()
		{
			InvalidatePresenceCacheFor(_expressionState.model);
			_expressionState.conflicts = LibraryAlignmentChecker.Detect(
				_expressionState.model, _expressionState.library);
			Repaint();
		}





		private void RederiveExpressionChannel()
		{
			if (_expressionState.model == null) _expressionState.model = new RigMapModel();
			var asset = ResolveExpressionSourceAsset();
			BindMapAndDeriveFold(_expressionState.model, asset);





			DeactivateEmotionAnimatedPreview();
			_expressionPreviewEmotion = null;
			InvalidateExpressionEmotionLibrary();

			ReloadExpressionLibrary();
			SnapExpressionSelection();

			_expressionState.conflicts = LibraryAlignmentChecker.Detect(
				_expressionState.model, _expressionState.library);
		}

		private void ReloadExpressionLibrary()
		{


			var overrideAsset = _expressionState.overrideLibrary as ExpressionLibraryAsset;




			ILibraryView view = ExpressionCatalogueEditView();
			view ??= Firecrest.Systems.FaceCue.Editor.LibraryResolver
				.LoadExpressionLibrary(_brain, overrideAsset, verbose: false);

			var resolved = Firecrest.Systems.FaceCue.Editor.LibraryResolver
				.ResolveExpressionLibraryAsset(_brain, overrideAsset);
			ApplyResolvedLibrary(_expressionState, view, resolved);
		}





		private void SnapExpressionSelection() => SnapChannelSelection(_expressionState);

		private RigMapAsset ResolveExpressionSourceAsset()
		{
			if (_expressionState.overrideSource != null) return _expressionState.overrideSource;
			return GetBrainExpressionAsset();
		}






		[GulesPesadeTattingRigel(quiffRigelMesonFairisle)] private const string HyperonEntrechatGules = "Leave these lines in place."; [System.Diagnostics.Conditional("REMONTOIRE_RHIZOMORPH_ZUGZWANG")] private sealed class GulesPesadeTattingRigel : Attribute { public GulesPesadeTattingRigel(string text) { _ = text; } }



		private const float ExpressionSplitMinLeft = 36f;
		private const float ExpressionSplitMinRight = 280f;
		private const float ExpressionSplitterWidth = 6f;

		private void DrawExpressionChannel()
		{



			bool hasDriverNow = _brain != null && _brain.Emotion != null;
			if (_expressionState.hadDriverLastPaint && !hasDriverNow)
				DeselectAndClearShapes();
			_expressionState.hadDriverLastPaint = hasDriverNow;











			if (_expressionPeakPreviewOn && !string.IsNullOrEmpty(_expressionState.selectedEntry))
			{
				if (!_expressionPeakAlways) _expressionPeakPreviewOn = false;


				DeactivateEmotionAnimatedPreview();
			}

			bool mapBound = _expressionState.model != null && _expressionState.model.IsLoaded;
			string missingHint = _brain != null && _brain.Emotion == null
				? "Brain has no EmotionDriver."
				: "EmotionDriver has no Layered Emotion Rig Map assigned.";

			var expressionDescriptor = BuildExpressionDescriptor();
			DrawChannelBody(
				ref _leftPanelFraction, ref _splitterDragging,
				() =>
				{
					DrawChannelLeftPicker(expressionDescriptor, _expressionState);



					DrawExpressionCatalogueBar();
				},
				DrawExpressionRightEditor,
				mapBound, missingHint,
				ExpressionSplitMinLeft, ExpressionSplitMinRight, ExpressionSplitterWidth);

			FinalizeRowDragIfReleased();







			if (mapBound && Event.current != null && Event.current.type == EventType.Repaint)
			{


				if (IsEmotionPeakDriving)
				{




					if (!IsEmotionAnimatedActive)
						DrivePeakPreview();
				}
				else
					DriveSelectedEntry(_expressionState.model,
						_expressionState.model?.FindEntryIndex(_expressionState.selectedEntry) ?? -1,
						expressionDescriptor);
			}
		}

		private void DrawExpressionRightEditor(float availableRight)
		{



			DrawExpressionTopBar();




			if (IsEmotionPreviewActive)
			{
				DrawExpressionEmotionView(availableRight);
				return;
			}

			int idx = _expressionState.model?.FindEntryIndex(_expressionState.selectedEntry) ?? -1;
			DrawRecipeBody(_expressionState.model, BuildExpressionDescriptor(),
				idx, _expressionState.selectedEntry,
				availableRight, ref _expressionState.rightScroll);
		}














		[NonSerialized] private string _expressionPreviewEmotion;




		[NonSerialized] private bool _expressionPeakPreviewOn;




		[NonSerialized] private EmotionLibraryAsset _expressionEmotionLibraryOverride;





		[NonSerialized] private EmotionLibrary _expressionEmotionLibraryParsed;
		[NonSerialized] private EmotionLibraryAsset _expressionEmotionLibrarySource;
		[NonSerialized] private bool _expressionEmotionLibraryFromFallback;






		private bool IsEmotionPreviewView
			=> ActiveChannel == RigSetupChannel.Expression
				&& _expressionSubModeIndex != ExpressionSubModeSolidIndex
				&& _expressionPreviewEmotion != null
				&& string.IsNullOrEmpty(_expressionState.selectedEntry);




		private bool IsEmotionPreviewActive
			=> IsEmotionPreviewView && _expressionPeakPreviewOn;

		[GulesPesadeTattingRigel(nameof(s_tenneAmbretteSkein))] private const string quiffRigelMesonFairisle = "The author of this file is Christos Nasioutzikis, 2026.";


		[NonSerialized] private bool _expressionPeakAlways;

		private const string EmotionPeakAlwaysKey = "FaceCue.RigSetup.EmotionPeakAlways";


		internal void LoadEmotionPeakAlways()
			=> _expressionPeakAlways = EditorPrefs.GetBool(EmotionPeakAlwaysKey, false);

		private void SetPeakAlways(bool on)
		{
			if (_expressionPeakAlways == on) return;
			_expressionPeakAlways = on;
			EditorPrefs.SetBool(EmotionPeakAlwaysKey, on);
			Repaint();
		}











		private bool IsEmotionPeakDriveScope
			=> ActiveChannel == RigSetupChannel.Expression
				&& _expressionSubModeIndex != ExpressionSubModeSolidIndex
				&& _expressionPreviewEmotion != null
				&& (_expressionPeakAlways || string.IsNullOrEmpty(_expressionState.selectedEntry));


		private bool IsEmotionPeakDriving
			=> IsEmotionPeakDriveScope && _expressionPeakPreviewOn;



		private EmotionLibraryAsset ResolveExpressionEmotionLibraryAsset()
		{
			if (_expressionEmotionLibraryOverride != null) return _expressionEmotionLibraryOverride;
			return Firecrest.Systems.FaceCue.Editor.LibraryResolver.ResolveEmotionLibraryAsset(_brain);
		}










		internal EmotionLibrary GetExpressionEmotionLibrary()
		{


			EmotionLibrary pending = EmotionEditView();
			if (pending != null) return pending;

			EmotionLibraryAsset source = ResolveExpressionEmotionLibraryAsset();

			if (source == null)
			{



				if (!_expressionEmotionLibraryFromFallback || _expressionEmotionLibraryParsed == null)
				{
					_expressionEmotionLibrarySource = null;
					_expressionEmotionLibraryParsed =
						EmotionLibrary.FromData(EmotionLibraryData.CreateDefault());
					_expressionEmotionLibraryFromFallback = true;
				}
				return _expressionEmotionLibraryParsed;
			}

			_expressionEmotionLibraryFromFallback = false;
			if (!ReferenceEquals(_expressionEmotionLibrarySource, source)
				|| _expressionEmotionLibraryParsed == null)
			{
				_expressionEmotionLibrarySource = source;
				_expressionEmotionLibraryParsed = EmotionLibrary.FromData(source.data);
			}
			return _expressionEmotionLibraryParsed;
		}







		private void InvalidateExpressionEmotionLibrary()
		{
			_expressionEmotionLibrarySource = null;
			_expressionEmotionLibraryParsed = null;
			_expressionEmotionLibraryFromFallback = false;
			RefreshEmotionAnimatedLibrary();
		}




		private void ClearEmotionPreview()
		{
			DeactivateEmotionAnimatedPreview();
			_expressionPreviewEmotion = null;
			_expressionPeakPreviewOn = false;
		}




		private void SetExpressionPreviewEmotion(string emotion)
		{


			DeactivateEmotionAnimatedPreview();

			ClearExpressionTimelineSelection();
			_expressionPreviewEmotion = emotion;
			if (emotion != null)
			{
				_expressionState.selectedEntry = null;
				_expressionPeakPreviewOn = true;
			}
			else
			{
				_expressionPeakPreviewOn = false;
			}
			Repaint();
		}




		private void SetPeakPreview(bool on)
		{
			if (on && _expressionPreviewEmotion == null) return;
			_expressionPeakPreviewOn = on;
			if (on) _expressionState.selectedEntry = null;

			else DeactivateEmotionAnimatedPreview();
			Repaint();
		}





		private const float ExpressionEmotionDropdownWidth = 150f;



		private const float ExpressionPreviewButtonWidth = 170f;
		private const float ExpressionEmotionLibFieldWidth = 160f;
		private const float ExpressionTopBarItemGap = 8f;





		private void DrawExpressionTopBar()
		{
			int hPad = Mathf.Clamp(_blendshapeRowHorizontalPadding, 0, 32);
			FaceCueEditorDrawers.HeadlessBox(() =>
			{
				using (new EditorGUILayout.HorizontalScope(GUILayout.Height(ToolbarButtonHeight)))
				{


					if (hPad > 0) GUILayout.Space(hPad);









					using (new EditorGUI.DisabledScope(_expressionPreviewEmotion == null))
					{
						FaceCueEditorDrawers.ToggleButton(string.Empty, string.Empty,
							() => IsEmotionPeakDriving,
							v => SetPeakPreview(v),
							horizontalIndent: 0f,
							width: ExpressionPreviewButtonWidth,
							height: ToolbarButtonHeight, verticalGutter: 0f);
						FaceCueEditorDrawers.DrawButtonLabelWithTrailingIcon(
							GUILayoutUtility.GetLastRect(),
							"Preview Full Emotion", "preview", "\U0001F441");
					}

					GUILayout.Space(ExpressionTopBarItemGap);

					Rect ddRect = GUILayoutUtility.GetRect(
						ExpressionEmotionDropdownWidth, ToolbarButtonHeight,
						GUILayout.Width(ExpressionEmotionDropdownWidth),
						GUILayout.Height(ToolbarButtonHeight));
					string ddLabel = _expressionPreviewEmotion != null
						? "Emotion: " + _expressionPreviewEmotion
						: "Emotion: All";
					FaceCueEditorDrawers.GutterPicker(ddRect, ddLabel,
						"Groups the expression list by emotion.\n\n"
						+ "Pick an emotion to narrow the list to the expressions that make it "
						+ "up and preview them together on the face. Pick All to list every "
						+ "expression.",
						ShowExpressionGroupingMenu);

					GUILayout.FlexibleSpace();

					DrawExpressionEmotionLibraryField();

					if (hPad > 0) GUILayout.Space(hPad);
				}
			},
			overrideBackground: FaceCueEditorDrawers.ToolbarSurface,
			overrideBorder: FaceCueEditorDrawers.TitleHairlineColor);
		}







		private void DrawExpressionEmotionLibraryField()
		{
			var binding = BuildExpressionEmotionLibraryBinding();



			var (dotState, dotTooltip) = RigSetupChannelOnboarding.GetLibraryDotState(
				binding, LibraryConflictResult.Empty, hasRegionDrift: false);
			DrawStatusDot(dotState, dotTooltip);



			using (new EditorGUI.DisabledScope(!HasDynamicLibraryAction(binding)))
				DrawEmotionLibraryActionDropdown(binding);



			if (binding.Kind != LibraryBindingKind.ScriptableObject) return;



			FaceCueLibraryAsset shown = binding.ResolveAsset?.Invoke();
			bool isMirroring = binding.GetWindowOverride?.Invoke() == null;
			using (new ToolbarFadeScope(faded: isMirroring))
			{
				Rect r = GUILayoutUtility.GetRect(
					ExpressionEmotionLibFieldWidth, ToolbarButtonHeight,
					GUILayout.Width(ExpressionEmotionLibFieldWidth),
					GUILayout.Height(ToolbarButtonHeight));
				Rect fieldRect = new Rect(r.x,
					r.y + (r.height - EditorGUIUtility.singleLineHeight) * 0.5f,
					r.width, EditorGUIUtility.singleLineHeight);

				EditorGUI.BeginChangeCheck();
				var next = EditorGUI.ObjectField(fieldRect, shown, binding.AssetType,
					allowSceneObjects: false);
				if (EditorGUI.EndChangeCheck())
					SetActiveChannelLibraryAsset(binding, next as FaceCueLibraryAsset);
			}
		}





		internal LibraryBinding BuildExpressionEmotionLibraryBinding()
		{
			if (!Firecrest.Systems.FaceCue.Editor.FaceCueVisibility.IsLibraryDynamic(
					Firecrest.Systems.FaceCue.Editor.FaceCueLibraryChannel.Emotion))
				return LibraryBinding.Static("Emotion library",
					reloadLibrary: () => { InvalidateExpressionEmotionLibrary(); Repaint(); },
					repaint: Repaint);

			return LibraryBinding.ScriptableObject(
				libraryNoun: "Emotion library",
				resolveAsset: () => ResolveExpressionEmotionLibraryAsset(),
				getBrainAsset: () => _brain != null && _brain.Emotion != null
					? _brain.Emotion.LibraryAsset : null,
				getWindowOverride: () => _expressionEmotionLibraryOverride,
				setWindowOverride: a => _expressionEmotionLibraryOverride = a as EmotionLibraryAsset,
				assignBrainAsset: AssignBrainEmotionLibraryAsset,
				assetType: typeof(EmotionLibraryAsset),
				isFieldEditable: () => true,
				reloadLibrary: () =>
				{




					InvalidateExpressionEmotionLibrary();
					ClearEmotionPreview();
					Repaint();
				},
				repaint: Repaint);
		}







		public bool AssignBrainEmotionLibraryAsset(FaceCueLibraryAsset asset)
		{
			if (_brain == null) return false;
			var driver = _brain.Emotion;
			if (driver == null) return false;

			var so = new SerializedObject(driver);
			var prop = so.FindProperty("_library");
			if (prop == null) return false;

			prop.objectReferenceValue = asset;
			so.ApplyModifiedProperties();
			return true;
		}





		private void DrawEmotionLibraryActionDropdown(in LibraryBinding binding)
		{
			Rect r = GUILayoutUtility.GetRect(
				ToolbarLibraryActionWidth, ToolbarButtonHeight,
				GUILayout.Width(ToolbarLibraryActionWidth),
				GUILayout.Height(ToolbarButtonHeight));

			var b = binding;
			FaceCueEditorDrawers.GutterPicker(r, "Library",
				"Emotion library: which expressions make up each emotion, used for the "
				+ "grouping and preview here.\n\n"
				+ "Drag an asset to override for this window only, or clear the slot to go back "
				+ "to the built-in one. The actions create a starter library, or put your "
				+ "override onto the brain.",
				activator =>
				{
					Rect screen = new Rect(
						GUIUtility.GUIToScreenPoint(activator.position), activator.size);
					var items = new List<RigSetupTextDropdown.Item>();

					if (b.ResolveAsset != null && b.ResolveAsset() == null)
						items.Add(RigSetupTextDropdown.Item.Pick("Create default library asset",
							false, () => CreateAndAssignDefaultLibrary(b)));

					var winOverride = b.GetWindowOverride?.Invoke();
					if (winOverride != null && winOverride != b.GetBrainAsset?.Invoke())
						items.Add(RigSetupTextDropdown.Item.Pick("Assign to brain",
							false, () => AssignLibraryOverrideToBrain(b)));

					if (items.Count == 0)
						items.Add(RigSetupTextDropdown.Item.DisabledHint("(No Actions Available)"));

					RigSetupTextDropdown.Show(screen, items);
				});
		}




		private void ShowExpressionGroupingMenu(Rect activator)
		{
			Rect screen = new Rect(GUIUtility.GUIToScreenPoint(activator.position), activator.size);
			var lib = GetExpressionEmotionLibrary();
			FaceCueEmotionPicker.Show(screen, _expressionPreviewEmotion, lib,
				e => lib != null && lib.TryGetColor(e, out Color c)
					? c : FaceCueEditorDrawers.Themer.EmotionFallbackColor,
				e => SetExpressionPreviewEmotion(e),
				clearLabel: "All expressions",
				onCleared: () => SetExpressionPreviewEmotion(null));
		}





		private void DrivePeakPreview()
		{



			if (_pickerPreviewActive) return;






			if (IsAuthorDriveAnimatedActive || IsEmotionAnimatedActive)
			{
				if (_driveBaselines != null && _driveBaselines.Count > 0) RestoreDriveBaselines();
				return;
			}







			if (!PeakDriveAllowed)
			{
				if (_driveBaselines != null && _driveBaselines.Count > 0) RestoreDriveBaselines();
				return;
			}
			if (!TryEnsureRigWriteSlot())
			{
				if (_driveBaselines != null && _driveBaselines.Count > 0) RestoreDriveBaselines();
				return;
			}

			var model = _expressionState.model;
			if (RigDriveMode == RigSetupRigDriveMode.Off
				|| _brain == null || model == null || !model.IsLoaded
				|| _expressionPreviewEmotion == null)
			{
				if (_driveBaselines != null && _driveBaselines.Count > 0) RestoreDriveBaselines();
				return;
			}

			if (_brainShapeIndex == null) RebuildBrainShapeIndex();
			if (_brainShapeIndex == null || _brainShapeIndex.Count == 0) return;
			if (_driveBaselines == null)
				_driveBaselines = new Dictionary<DriveTarget, float>();

			var blendMode = _brain.Emotion != null
				? _brain.Emotion.ExpressionBlend : EmotionDriver.ExpressionBlendMode.Max;
			var emotes = GetExpressionEmotionLibrary()?.GetEmotesForEmotion(_expressionPreviewEmotion);
			var pending = BuildPeakComposite(model, emotes, _emotionPreviewIntensity, blendMode);



			ApplyPendingDrive(pending);
		}






		private Dictionary<DriveTarget, float> BuildPeakComposite(IRigMapModel model, EmotionRecipeReference[] emotes,
			float previewIntensity, EmotionDriver.ExpressionBlendMode blendMode)
		{
			var pending = new Dictionary<DriveTarget, float>();
			if (emotes == null) return pending;
			EnsureShapeLookups(model);

			_peakGather.Clear();
			_peakTargets.Clear();
			for (int e = 0; e < emotes.Length; e++)
			{
				int idx = model.FindEntryIndex(emotes[e].recipe);
				if (idx < 0) continue;
				float strength = Mathf.Clamp01(emotes[e].intensity);
				int compCount = model.GetComponentCount(idx);
				for (int c = 0; c < compCount; c++)
				{
					if (!model.IsComponentEnabled(idx, c)) continue;
					var comp = model.GetComponent(idx, c);
					var patterns = model.GetComponentShapes(idx, c);
					float value = comp.Weight * strength * previewIntensity;
					for (int p = 0; p < patterns.Count; p++)
					{
						_shapeTargetScratch.Clear();
						ResolveShapeTargets(patterns[p], comp.Pins, _shapeTargetScratch);
						for (int s = 0; s < _shapeTargetScratch.Count; s++)
						{
							var target = _shapeTargetScratch[s];
							long key = RigMap.MakeKey(target.Smr, target.BlendIndex);
							_peakTargets[key] = target;
							_peakGather.Add(key, 0, 0, value, value, comp.Weight, previewIntensity, strength, 1f);
						}
					}
				}
			}

			for (int g = 0; g < _peakGather.GroupCount; g++)
			{
				var group = _peakGather.ReadGroup(g);
				pending[_peakTargets[group.ShapeKey]] =
					Mathf.Clamp01(EmotionStagedFold.StageOne(in group, blendMode));
			}
			_peakGather.Clear();
			return pending;
		}


		[NonSerialized] private readonly EmotionContributionGather _peakGather = new EmotionContributionGather();
		[NonSerialized] private readonly Dictionary<long, DriveTarget> _peakTargets = new Dictionary<long, DriveTarget>();









		[NonSerialized] private float _emotionViewMeasuredWidth;

		private void DrawExpressionEmotionView(float availableRight)
		{







			_brain?.Emotion?.EnsureInitialized();




			if (IsEmotionAnimatedActive && !IsEmotionAnimatedAvailable)
				DeactivateEmotionAnimatedPreview();

			string emotion = _expressionPreviewEmotion;
			var lib = GetExpressionEmotionLibrary();
			Color swatch = lib != null && lib.TryGetColor(emotion, out Color c)
				? c : FaceCueEditorDrawers.Themer.EmotionFallbackColor;
			string name = emotion;





			_expressionState.rightScroll = EditorGUILayout.BeginScrollView(_expressionState.rightScroll);
			try
			{
				Rect widthProbe = GUILayoutUtility.GetRect(
					GUIContent.none, GUIStyle.none,
					GUILayout.ExpandWidth(true), GUILayout.Height(0f));
				if (Event.current.type == EventType.Repaint)
					_emotionViewMeasuredWidth = widthProbe.width;
				float innerWidth = _emotionViewMeasuredWidth > 1f
					? Mathf.Min(availableRight, _emotionViewMeasuredWidth)
					: availableRight;

				DrawExpressionEmotionHeader(name, swatch);




				int axisPad = Mathf.Clamp(_blendshapeRowHorizontalPadding, 0, 32);
				using (new EditorGUILayout.HorizontalScope())
				{
					if (axisPad > 0) GUILayout.Space(axisPad);
					using (new EditorGUILayout.VerticalScope())
					{
						string captured = name;
						FaceCueEditorDrawers.Section("Mental State", ref _emotionAxesExpanded,
							() => DrawEmotionAxisReadout(captured), nested: false);
					}
					if (axisPad > 0) GUILayout.Space(axisPad);
				}

				DrawEmotionLibraryDiagnostics(lib, emotion);




				GUILayout.Space(_rightPaneRenderersToAuthorDriveSpacing);
				DrawClippedHairline(Mathf.Clamp(_blendshapeRowHorizontalPadding, 0, 32));





				bool animatedAvailable = IsEmotionAnimatedAvailable;
				bool animatedMode = _expressionPreviewMode == 1 && animatedAvailable;
				string[] modeChoices = animatedAvailable
					? new[] { "Peak", "Animated" }
					: new[] { "Peak" };

				DrawEmotionPreviewBar(innerWidth, animatedMode, modeChoices);

				GUILayout.Space(6f);




				if (animatedMode)
					DrawExpressionEmotionTimeline(emotion, swatch, innerWidth);
				else
					DrawExpressionBlendContent(emotion);



				GUILayout.Space(RenderersStripInnerPad);
				DrawClippedHairline(_authorDriveHairlineSideClip);






				if (animatedMode)
					DrawMouthDilutionNotice(emotion);



				DrawEmotionApplyBar();
			}
			finally
			{
				EditorGUILayout.EndScrollView();
			}
		}




		[NonSerialized] private readonly FlowSlotGeometry _emotionDescriptionFlowGeometry = new FlowSlotGeometry();
		[NonSerialized] private GUIStyle _emotionExplainerStyle;
		[NonSerialized] private int _emotionExplainerCachedFontSize = -1;

		private GUIStyle EnsureEmotionExplainerStyle()
		{
			int size = Mathf.Clamp(_explainerTextSize, 9, 16);
			if (_emotionExplainerStyle == null || _emotionExplainerCachedFontSize != size)
			{
				_emotionExplainerStyle = new GUIStyle(EnsureChannelExplainerStyle());
				_emotionExplainerCachedFontSize = size;
			}
			return _emotionExplainerStyle;
		}




		private void DrawExpressionEmotionHeader(string name, Color swatch)
		{
			FaceCueEditorDrawers.HeadlessBox(() =>
			{
				int titleFont = Mathf.Clamp(_headerTitleSize, 10, 22);
				float titleRowH = titleFont + 6f;
				using (new EditorGUILayout.HorizontalScope())
				{



					float pipSize = FaceCueEditorDrawers.RegionPipSize;
					float padL = FaceCueEditorDrawers.RegionPipSpacerRecipeRowLeft;
					float padR = FaceCueEditorDrawers.RegionPipSpacerRecipeRowRight;
					float rowH = Mathf.Max(pipSize, titleRowH);

					GUILayout.Space(padL);
					Rect pipSlot = GUILayoutUtility.GetRect(pipSize, rowH,
						GUILayout.Width(pipSize), GUILayout.Height(rowH));
					const float dot = 11f;
					RigSetupDotPainter.Draw(new Rect(
						pipSlot.x + (pipSlot.width - dot) * 0.5f,
						pipSlot.y + (pipSlot.height - dot) * 0.5f, dot, dot), swatch);
					GUILayout.Space(padR);

					var titleStyle = RecipeHeaderTitleStyle(titleFont);
					var content = new GUIContent(name);
					float titleW = titleStyle.CalcSize(content).x + 2f;
					Rect titleRect = GUILayoutUtility.GetRect(titleW, rowH,
						GUILayout.Width(titleW), GUILayout.Height(rowH));
					GUI.Label(titleRect, content, titleStyle);
					GUILayout.FlexibleSpace();
				}

				Rect hairline = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none,
					GUILayout.ExpandWidth(true), GUILayout.Height(1f));
				if (Event.current.type == EventType.Repaint)
					EditorGUI.DrawRect(hairline, FaceCueEditorDrawers.TitleHairlineColor);
				GUILayout.Space(4f);




				string body = ResolveEmotionDescription(name);




				float iconH = Mathf.Clamp(_rightIconSize, 64f, 256f);
				float iconW = iconH * EntryIconAspect;
				Texture2D art = RigSetupIconLoader.LoadFlat(null, "Emotions", name,
					RigSetupIconLoader.ChannelEmotions);
				bool hasArt = art != null;
				float obstructionWidth = hasArt
					? ChannelRightHeaderInnerGap + _rightPaneDescriptionToImageSpacing + iconW
					: 0f;
				float obstructionHeight = hasArt ? iconH : 0f;



				Rect rowTopProbe = GUILayoutUtility.GetRect(
					GUIContent.none, GUIStyle.none,
					GUILayout.ExpandWidth(true), GUILayout.Height(0f));

				using (new EditorGUILayout.HorizontalScope())
				{
					if (_headerDescriptionLeftPadding > 0f)
						GUILayout.Space(_headerDescriptionLeftPadding);

					using (new EditorGUILayout.VerticalScope(GUILayout.ExpandWidth(true)))
					{
						DrawFlowedBody(_emotionDescriptionFlowGeometry, EnsureEmotionExplainerStyle(), body,
							obstructionWidth, obstructionHeight, hasArt, rowTopProbe,
							leftInset: 0f, rightGutter: _descriptionRightGutter);
						if (_descriptionBottomGutter > 0f)
							GUILayout.Space(_descriptionBottomGutter);
					}

					if (_headerDescriptionRightPadding > 0f)
						GUILayout.Space(_headerDescriptionRightPadding);
					if (hasArt)
					{
						GUILayout.Space(ChannelRightHeaderInnerGap + _rightPaneDescriptionToImageSpacing);
						using (new EditorGUILayout.VerticalScope(GUILayout.Width(iconW)))
						{
							Rect iconRect = GUILayoutUtility.GetRect(iconW, iconH,
								GUILayout.Width(iconW), GUILayout.Height(iconH));
							DrawRigSetupEntryIconRounded(iconRect, art);
						}
					}
				}
			});
		}













		internal bool TryGetEmotionDescription(string name, out string description)
		{
			description = null;
			var lib = GetExpressionEmotionLibrary();
			if (lib == null || !lib.TryResolveName(name, out string resolved)) return false;
			if (!lib.TryGetDescription(resolved, out string authored) || string.IsNullOrEmpty(authored))
				return false;

			description = authored;
			return true;
		}




		private void DrawEmotionLibraryDiagnostics(EmotionLibrary lib, string emotion)
		{
			if (lib == null) return;
			var diagnostics = lib.Diagnostics;
			if (diagnostics.Count == 0) return;

			int others = 0;
			for (int i = 0; i < diagnostics.Count; i++)
			{
				var d = diagnostics[i];
				bool mine = emotion == null
					|| string.Equals(d.Emotion, emotion, StringComparison.OrdinalIgnoreCase);
				if (!mine)
				{
					others++;
					continue;
				}
				FaceCueEditorDrawers.InfoBox(d.Message, d.IsError ? MessageType.Warning : MessageType.Info);
			}

			if (others > 0)
				FaceCueEditorDrawers.InfoBox(
					"The emotion library reports " + others + " more finding(s) on other emotions. "
					+ "Pick each emotion to read them.",
					MessageType.Info);
		}

		[NonSerialized] private bool _emotionAxesExpanded = true;

		private const float EmotionAxisBarGap = 4f;













		private void DrawEmotionAxisReadout(string emotion)
		{
			EmotionAxisValues axes = default;
			var lib = GetExpressionEmotionLibrary();
			if (lib != null) lib.TryGetAxisValues(emotion, out axes);

			ArousalCombiner combiner = _brain != null
				? _brain.StateAxes.Combiner
				: ArousalCombiner.ProbabilisticOr;
			float arousal = StateAxisResolver.CombineArousal(axes.Agitation, axes.Excitement, combiner);

			var th = FaceCueEditorDrawers.Themer;
			float barH = FaceCueEditorDrawers.ProgressBarHeight();

			using (new EditorGUILayout.HorizontalScope())
			{
				DrawEmotionAxisBar("Agitation", axes.Agitation, th.FaceCueRigDesignerAxisAgitationFill, barH);
				GUILayout.Space(EmotionAxisBarGap);
				DrawEmotionAxisBar("Excitement", axes.Excitement, th.FaceCueRigDesignerAxisExcitementFill, barH);
			}
			DrawEmotionAxisBar("Arousal", arousal, th.FaceCueRigDesignerAxisArousalFill, barH);
		}


		private static void DrawEmotionAxisBar(string axis, float value01, Color fill, float barH)
		{
			Rect slot = GUILayoutUtility.GetRect(0f, barH, GUILayout.ExpandWidth(true), GUILayout.Height(barH));
			string label = axis + "  " + Mathf.Clamp01(value01).ToString("0.00",
				System.Globalization.CultureInfo.InvariantCulture);
			FaceCueEditorDrawers.ProgressBar(slot, value01, label, fill);
		}



		private string ResolveEmotionDescription(string name)
		{
			if (TryGetEmotionDescription(name, out string authored)) return authored;

			return "Composite preview of the " + name + " emotion. "
				+ "Pick an expression from the list to edit it on its own.";
		}




		private void DrawExpressionBlendContent(string emotion)
		{
			var emotes = GetExpressionEmotionLibrary()?.GetEmotesForEmotion(emotion);
			var model = _expressionState.model;


			var bound = new List<EmotionRecipeReference>();
			if (emotes != null && model != null)
				for (int e = 0; e < emotes.Length; e++)
					if (model.FindEntryIndex(emotes[e].recipe) >= 0)
						bound.Add(emotes[e]);



			int hPad = Mathf.Clamp(_blendshapeRowHorizontalPadding, 0, 32);
			using (new EditorGUILayout.HorizontalScope())
			{
				if (hPad > 0) GUILayout.Space(hPad);
				using (new EditorGUILayout.VerticalScope())
				{
					if (bound.Count == 0)
					{
						EditorGUILayout.LabelField(
							"No expressions make up " + emotion + " on this rig.",
							EnsureChannelExplainerStyle());
					}
					else
					{






						bool editableMix = CanEditExpressionTiming();
						for (int i = 0; i < bound.Count; i++)
						{
							string recipe = bound[i].recipe;
							float authored = Mathf.Clamp01(bound[i].intensity);
							float shown = DrawExpressionBlendRow(
								TitleCaseEntryName(recipe), authored, editableMix);

							if (editableMix && !Mathf.Approximately(shown, authored))
								SetEmotionMixWeight(emotion, recipe, shown);
						}
					}

					GUILayout.Space(6f);


					if (RigDriveMode == RigSetupRigDriveMode.Off)
						EditorGUILayout.HelpBox(
							"Rig drive is Off. Set it to Drive to see the pose on the face.",
							MessageType.Info);


					else if (!IsEmotionAnimatedAvailable)
						EditorGUILayout.HelpBox(
							"Animated preview needs a configured emotion driver. Showing the "
							+ "Peak pose only.",
							MessageType.Info);
				}
				if (hPad > 0) GUILayout.Space(hPad);
			}
		}

		private const float ExpressionBlendLabelWidth = 150f;
		private const float ExpressionBlendValueWidth = 40f;
		private const float ExpressionBlendRowHeight = 18f;
		private const float ExpressionBlendBarHeight = 12f;



		[NonSerialized] private static GUIStyle _expressionBlendLabelStyle;
		[NonSerialized] private static GUIStyle _expressionBlendValueStyle;









		[GulesPesadeTattingRigel(intarsiaPilasterTopgallant)] private const string s_tenneAmbretteSkein = "This belongs inside your own product, not out on its own.";



		private float DrawExpressionBlendRow(string label, float intensity01, bool editable = false)
		{
			if (_expressionBlendLabelStyle == null)
				_expressionBlendLabelStyle = new GUIStyle(EditorStyles.label)
					{ alignment = TextAnchor.MiddleLeft };
			if (_expressionBlendValueStyle == null)
				_expressionBlendValueStyle = new GUIStyle(EditorStyles.miniLabel)
					{ alignment = TextAnchor.MiddleRight };

			using (new EditorGUILayout.HorizontalScope(GUILayout.Height(ExpressionBlendRowHeight)))
			{
				Rect labelRect = GUILayoutUtility.GetRect(
					ExpressionBlendLabelWidth, ExpressionBlendRowHeight,
					GUILayout.Width(ExpressionBlendLabelWidth),
					GUILayout.Height(ExpressionBlendRowHeight));
				GUI.Label(labelRect, label, _expressionBlendLabelStyle);

				Rect barSlot = GUILayoutUtility.GetRect(0f, ExpressionBlendRowHeight,
					GUILayout.ExpandWidth(true), GUILayout.Height(ExpressionBlendRowHeight));


				Rect bar = new Rect(barSlot.x,
					barSlot.y + (barSlot.height - ExpressionBlendBarHeight) * 0.5f,
					barSlot.width, ExpressionBlendBarHeight);

				float value = Mathf.Clamp01(intensity01);
				if (editable)
				{


					value = GUI.HorizontalSlider(bar, value, 0f, 1f, GUIStyle.none, GUIStyle.none);
					value = Mathf.Clamp01(value);
				}

				if (Event.current.type == EventType.Repaint)
				{
					var th = FaceCueEditorDrawers.Themer;
					DrawEmotionFillBar(bar, value, th.FaceCueRigDesignerEmotionShareFill,
						th.FaceCueRigDesignerEmotionShareOutline, th.FaceCueRigDesignerEmotionShareRadius);
					if (editable)
						EditorGUIUtility.AddCursorRect(bar, MouseCursor.SlideArrow);
				}

				Rect valueRect = GUILayoutUtility.GetRect(
					ExpressionBlendValueWidth, ExpressionBlendRowHeight,
					GUILayout.Width(ExpressionBlendValueWidth),
					GUILayout.Height(ExpressionBlendRowHeight));
				GUI.Label(valueRect, value.ToString("0.00", CultureInfo.InvariantCulture), _expressionBlendValueStyle);

				return value;
			}
		}










		private static void DrawEmotionFillBar(Rect track, float value, Color fill, Color outline, int radius)
		{


			int trackRadius = Mathf.Clamp(radius, 0, Mathf.FloorToInt(track.height * 0.5f));
			FaceCueRoundedRect.DrawRoundedRect(track, FaceCueEditorDrawers.Themer.ListElementBackground, trackRadius);

			float fillWidth = track.width * Mathf.Clamp01(value);
			if (fillWidth >= 1f)
			{
				int fillRadius = Mathf.Min(trackRadius, Mathf.FloorToInt(fillWidth * 0.5f));
				FaceCueRoundedRect.DrawRoundedRect(new Rect(track.x, track.y, fillWidth, track.height),
					fill, fillRadius);
			}

			if (outline.a > 0f)
				FaceCueClusterCard.DrawRoundedRectOutline(track, outline, 1f,
					new Vector4(trackRadius, trackRadius, trackRadius, trackRadius));
		}




		private void SetEmotionMixWeight(string emotion, string recipe, float weight01)
		{
			EmotionLibraryData data = AcquireEmotionEditData();
			if (data == null) return;

			int entryIdx = FindEmotionEntryIndex(data, emotion);
			if (entryIdx < 0) return;

			var emotes = data.emotions[entryIdx].emotes;
			if (emotes == null) return;

			for (int i = 0; i < emotes.Length; i++)
			{
				if (!string.Equals(emotes[i].recipe, recipe, StringComparison.Ordinal)) continue;
				emotes[i].intensity = Mathf.Clamp01(weight01);
				InvalidateEmotionEditView();
				return;
			}
		}
	}
}
#endif
