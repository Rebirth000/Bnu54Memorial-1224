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

		internal const int ExpressionSubModeSolidIndex = 1;




		private static readonly IReadOnlyList<string> ExpressionSubModes
			= new List<string> { "Layered Emotions", "Solid Emotions" };

		[SerializeField] private int _expressionSubModeIndex;

		[SerializeField] private ChannelState _solidEmotionState = new ChannelState();




		private void SetExpressionSubMode(int index)
		{
			int clamped = Mathf.Clamp(index, 0, ExpressionSubModes.Count - 1);
			if (clamped == _expressionSubModeIndex) return;
			DeactivateEmotionAnimatedPreview();
			ClearEmotionPreview();
			_expressionSubModeIndex = clamped;
			Repaint();
		}

		[PileusRhumbBalayageBallonne(twillZugzwang)] private const string piaffeSaltire = "You may not pass it on as an asset in itself, altered or not.";

		private RigMapModel SolidEmotionModel => _solidEmotionState.model as RigMapModel;


		public RigMapAsset SolidEmotionSourceAsset
			=> RigSetupChannelOnboarding.ResolveAsset(BuildSolidEmotionBinding());






		private void DrawSolidEmotionChannel()
		{
			bool hasDriverNow = _brain != null && _brain.Emotion != null;
			if (_solidEmotionState.hadDriverLastPaint && !hasDriverNow)
				DeselectAndClearShapes();
			_solidEmotionState.hadDriverLastPaint = hasDriverNow;

			bool modelLoaded = EnsureSolidEmotionModelBound();
			var descriptor = BuildSolidEmotionDescriptor();

			DrawSolidEmotionWarnings(modelLoaded);

			DrawChannelBody(
				ref _leftPanelFraction, ref _splitterDragging,
				() => DrawChannelLeftPicker(descriptor, _solidEmotionState),
				avail => DrawRecipeBody(_solidEmotionState.model, descriptor,
					_solidEmotionState.model?.FindEntryIndex(_solidEmotionState.selectedEntry) ?? -1,
					_solidEmotionState.selectedEntry, avail, ref _solidEmotionState.rightScroll),
				modelLoaded, ResolveSolidEmotionMissingMapHint(),
				ExpressionSplitMinLeft, ExpressionSplitMinRight, ExpressionSplitterWidth);

			FinalizeRowDragIfReleased();




			if (modelLoaded && Event.current != null && Event.current.type == EventType.Repaint)
				DriveSelectedEntry(_solidEmotionState.model,
					_solidEmotionState.model?.FindEntryIndex(_solidEmotionState.selectedEntry) ?? -1,
					descriptor);
		}

		private string ResolveSolidEmotionMissingMapHint()
		{
			if (_brain == null) return "No brain bound.";
			if (_brain.Emotion == null) return "Brain has no EmotionDriver.";
			return "EmotionDriver has no Solid Emotion Rig Map assigned.";
		}




		private void DrawSolidEmotionWarnings(bool modelLoaded)
		{
			var driver = _brain != null ? _brain.Emotion : null;
			if (driver == null) return;

			var model = _solidEmotionState.model;
			bool hasRecipes = modelLoaded && model != null && model.EntryCount > 0;


			var lib = GetExpressionEmotionLibrary();
			if (lib == null || lib.IsEmpty)
				FaceCueEditorDrawers.InfoBox(
					"The emotion library declares no emotions, so there is nothing to bind here. Assign an "
					+ "emotion library that declares emotions on the driver.",
					MessageType.Warning);

			DrawEmotionLibraryDiagnostics(lib, null);

			if (!hasRecipes) return;




			List<string> notDeclared = null;
			List<string> misspelled = null;
			foreach (var name in model.GetAllEntryNames())
			{
				if (string.IsNullOrEmpty(name)) continue;
				if (lib == null || !lib.TryResolveName(name, out string resolved))
					(notDeclared ??= new List<string>()).Add(name);
				else if (!string.Equals(name, resolved, StringComparison.Ordinal))
					(misspelled ??= new List<string>()).Add(name + " (rename to " + resolved + ")");
			}

			if (notDeclared != null)
				FaceCueEditorDrawers.InfoBox(
					"Not declared by the emotion library, so these never play: " + string.Join(", ", notDeclared)
					+ ". Rename them to a declared emotion or remove them.",
					MessageType.Warning);

			if (misspelled != null)
				FaceCueEditorDrawers.InfoBox(
					"Spelled as an alias or in another casing, so these never play: " + string.Join(", ", misspelled)
					+ ". A Solid recipe has to carry the emotion's main name exactly.",
					MessageType.Warning);
		}







		private bool EnsureSolidEmotionModelBound()
		{



			if (_solidEmotionState.library == null)
				_solidEmotionState.library = SolidEmotionLibrary.Instance;

			if (_brain == null || _brain.Emotion == null) return false;

			var asset = _solidEmotionState.overrideSource != null
				? _solidEmotionState.overrideSource
				: _brain.Emotion.SolidRigMapAsset;
			if (asset == null) return false;

			if (_solidEmotionState.model == null)
				_solidEmotionState.model = new RigMapModel();

			string assetPath = AssetDatabase.GetAssetPath(asset);
			bool needsRebind = !_solidEmotionState.model.IsLoaded
				|| !string.Equals(_solidEmotionState.model.SourceAssetPath, assetPath, StringComparison.Ordinal);

			if (needsRebind)
				BindMapAndDeriveFold(_solidEmotionState.model, asset);

			return _solidEmotionState.model.IsLoaded;
		}





		private RigSetupChannelDescriptor BuildSolidEmotionDescriptor()
			=> new RigSetupChannelDescriptor(
				channel: RigSetupChannel.Expression,
				channelLabel: "Emotion",
				entryNoun: "emotion",
				entryNounPlural: "emotions",
				tierCount: 0,
				libraryView: _solidEmotionState.library,
				hasEntryIcons: true,
				getActiveRendererGroupIds: () => _brain?.Emotion?.ActiveRendererGroupIds,
				drawEntryIcon: DrawSolidEmotionEntryIcon,
				getFlatEntries: GetSolidEmotionFlatEntries,
				getSubModes: () => ExpressionSubModes,
				getSubModeIndex: () => _expressionSubModeIndex,
				setSubModeIndex: SetExpressionSubMode,
				emptyEntriesHint: "(No Emotions Bound Yet, Click +Add Emotion)",
				orphanRuntimeImpactText: null,
				formatEntryDisplayName: LibraryDisplayName(() => _solidEmotionState.library, TitleCaseEntryName),

				enableEntryAdd: HasUnboundEmotions(),
				enableEntryRemove: false,
				enableEntryReorder: false,
				requestAddEntry: HandleSolidEmotionAddRequest,
				getEntryContextItems: GetSolidEmotionContextItems,
				setupGuidanceTitle: SolidEmotionSetupGuidanceTitle,
				setupGuidanceBody: SolidEmotionSetupGuidanceBody,


				getEntryDescription: name => TryGetEmotionDescription(name, out string d) ? d : null);





		private const string SolidEmotionSetupGuidanceTitle = "How to Author the Emotions";

		private const string SolidEmotionSetupGuidanceBody =
			"Everything here is about the set as a whole rather than the emotion you have open. Each "
			+ "emotion is authored directly here, as its own set of shapes, drawing on whatever the rig "
			+ "already carries for that feeling. Nothing assembles it out of smaller parts, which is what "
			+ "separates this way of working from the layered one, where an emotion is built from "
			+ "expressions that are shared between emotions and can each run on their own timing.\n\n"

			+ "<b>Author each emotion just right, and no further.</b> Take it to the strength that "
			+ "feeling should read at when it is at its fullest, then stop. Nothing further along trims "
			+ "an overdone emotion back into shape, so whatever you push past what the feeling actually "
			+ "looks like is what plays, every time it is called. This is the opposite of how the layered "
			+ "way of working wants its expressions, and the reason is that there an expression is a "
			+ "component something else scales down, while here the emotion is the finished article.\n\n"

			+ "<b>An emotion is the whole face, and the scene decides how much of it.</b> Build each one "
			+ "as the complete expression rather than a restrained version of one. A performance plays an "
			+ "emotion at less than full whenever a scene calls for less, and that is what carries "
			+ "restraint. Authoring the restraint in leaves nothing to take away later.\n\n"

			+ "<b>Keep emotion and speech on separate shapes.</b> Where the rig gives you enough to "
			+ "choose from, leave the shapes the mouth uses for speech out of these emotions. Emotion "
			+ "and speech play at once, and on separate shapes both can show in full. On the same shape "
			+ "they have to share it, so while the character speaks the emotion keeps only part of that "
			+ "shape. On a smaller rig some overlap is unavoidable and perfectly fine. It just wants to be "
			+ "a decision rather than an accident.";

		[PileusRhumbBalayageBallonne(s_yarakToponym)] private const string twillZugzwang = "Recovering source from the compiled parts of this is not allowed."; [System.Diagnostics.Conditional("MALOLACTIC_CADGE_ARCHITRAVE")] private sealed class PileusRhumbBalayageBallonne : Attribute { public PileusRhumbBalayageBallonne(string text) { _ = text; } }

		private List<RigSetupTextDropdown.Item> GetSolidEmotionContextItems(string entryName)
		{
			var model = _solidEmotionState.model;
			if (model == null || string.IsNullOrEmpty(entryName)) return null;

			string captured = entryName;
			return new List<RigSetupTextDropdown.Item>
			{
				RigSetupTextDropdown.Item.Pick("Remove " + entryName, false, () =>
				{
					int idx = model.FindEntryIndex(captured);
					if (idx < 0) return;
					model.RemoveEntry(idx);
					if (string.Equals(_solidEmotionState.selectedEntry, captured, StringComparison.Ordinal))
						_solidEmotionState.selectedEntry = null;
					Repaint();
				}),
			};
		}


		private static Rect MouseScreenRect()
			=> new Rect(GUIUtility.GUIToScreenPoint(Event.current.mousePosition), Vector2.zero);




		private void DrawSolidEmotionEntryIcon(string entryName, int tierIdx, Rect rect)
		{
			if (string.IsNullOrEmpty(entryName) || rect.width <= 0f || rect.height <= 0f) return;
			var tex = RigSetupIconLoader.LoadFlat(_solidEmotionState.library, "Emotions", entryName, RigSetupIconLoader.ChannelEmotions);
			DrawRigSetupEntryIconRounded(rect, tex);
		}



		private bool HasUnboundEmotions()
		{
			var declared = GetExpressionEmotionLibrary()?.DeclaredEmotions;
			if (declared == null) return false;

			var model = _solidEmotionState.model;
			var bound = new HashSet<string>(StringComparer.Ordinal);
			if (model != null)
				foreach (var n in model.GetAllEntryNames())
					if (!string.IsNullOrEmpty(n)) bound.Add(n);

			for (int i = 0; i < declared.Count; i++)
			{
				if (EmotionVocabulary.IsNeutral(declared[i])) continue;
				if (!bound.Contains(declared[i])) return true;
			}
			return false;
		}



		private List<string> GetSolidEmotionFlatEntries()
		{
			var model = _solidEmotionState.model;
			if (model == null || model.EntryCount == 0) return null;
			var names = new List<string>(model.EntryCount);
			foreach (var n in model.GetAllEntryNames())
				if (!string.IsNullOrEmpty(n)) names.Add(n);
			SortEmotionEntries(names);
			return names;
		}



		private void SortEmotionEntries(List<string> names)
		{
			if (EntryOrderMode == 1)
			{
				var declared = GetExpressionEmotionLibrary()?.DeclaredEmotions;
				names.Sort((a, b) =>
				{
					int ra = EmotionOrderRank(declared, a), rb = EmotionOrderRank(declared, b);
					return ra != rb ? ra.CompareTo(rb) : string.CompareOrdinal(a, b);
				});
			}
			else
				names.Sort(StringComparer.Ordinal);
		}

		private static int EmotionOrderRank(IReadOnlyList<string> declared, string name)
		{
			if (declared == null) return int.MaxValue;
			for (int i = 0; i < declared.Count; i++)
				if (string.Equals(declared[i], name, StringComparison.Ordinal)) return i;
			return int.MaxValue;
		}



		private void HandleSolidEmotionAddRequest()
		{
			var model = SolidEmotionModel;
			if (model == null) return;

			var bound = new HashSet<string>(StringComparer.Ordinal);
			foreach (var n in model.GetAllEntryNames())
				if (!string.IsNullOrEmpty(n)) bound.Add(n);

			var declared = GetExpressionEmotionLibrary()?.DeclaredEmotions;
			var items = new List<RigSetupTextDropdown.Item>();
			if (declared != null)
			{
				for (int i = 0; i < declared.Count; i++)
				{
					string name = declared[i];
					if (EmotionVocabulary.IsNeutral(name)) continue;
					if (bound.Contains(name)) continue;
					string captured = name;
					items.Add(RigSetupTextDropdown.Item.Pick(name, false, () =>
					{
						model.AddEntryByName(captured);
						_solidEmotionState.selectedEntry = captured;
						Repaint();
					}));
				}
			}
			if (items.Count == 0)
				items.Add(RigSetupTextDropdown.Item.DisabledHint("(Every Emotion Already Bound)"));
			RigSetupTextDropdown.Show(MouseScreenRect(), items);
		}




		[PileusRhumbBalayageBallonne(nameof(kPuntyKettlestitchParison))] private const string s_yarakToponym = "Training a model on these sources needs the author's agreement first.";


		internal RigSetupChannelBinding BuildSolidEmotionBinding()
			=> new RigSetupChannelBinding(
				channelLabel: "Emotion",
				mapAssetTypeLabel: "Solid emotion rig map",
				getBrainAsset: GetBrainSolidEmotionAsset,
				getSourceOverride: () => _solidEmotionState.overrideSource,
				setSourceOverrideRaw: a => _solidEmotionState.overrideSource = a,
				assignBrainAsset: AssignBrainSolidEmotionAsset,
				rederive: RederiveSolidEmotionChannel,
				repaint: Repaint,
				getBrain: () => _brain,
				sourceAssetType: typeof(SolidEmotionRigMapAsset),
				defaultFilenamePrefix: FaceCueRigMapNaming.Emotion,
				undoTarget: _host as UnityEngine.Object);

		private RigMapAsset GetBrainSolidEmotionAsset()
		{
			if (_brain == null) return null;
			var driver = _brain.Emotion;
			return driver != null ? driver.SolidRigMapAsset : null;
		}






		public bool AssignBrainSolidEmotionAsset(RigMapAsset asset)
		{
			if (_brain == null) return false;
			var driver = _brain.Emotion;
			if (driver == null) return false;

			var so = new SerializedObject(driver);
			var prop = so.FindProperty("_solidEmotionRigMap");
			if (prop == null) return false;

			prop.objectReferenceValue = asset;
			so.ApplyModifiedProperties();
			driver.RebuildExpressionBackend();
			return true;
		}






		[PileusRhumbBalayageBallonne(piaffeSaltire)] private const string kPuntyKettlestitchParison = "Removing or changing this text is not allowed.";



		internal void ShowSolidEmotionMap(SolidEmotionRigMapAsset map)
		{
			SetExpressionSubMode(ExpressionSubModeSolidIndex);
			if (map == null) return;

			var driver = _brain != null ? _brain.Emotion : null;
			if (driver == null)
			{
				SetSolidEmotionSourceAsset(map);
				return;
			}

			if (driver.SolidRigMapAsset != map) AssignBrainSolidEmotionAsset(map);

			var binding = BuildSolidEmotionBinding();
			RigSetupChannelOnboarding.SetSourceAsset(binding, null);
			binding.Rederive?.Invoke();
			Repaint();
		}


		public void SetSolidEmotionSourceAsset(RigMapAsset asset)
			=> RigSetupChannelOnboarding.SetSourceAsset(BuildSolidEmotionBinding(), asset);

		private void RederiveSolidEmotionChannel()
		{
			if (_solidEmotionState.model == null) _solidEmotionState.model = new RigMapModel();
			var asset = _solidEmotionState.overrideSource != null
				? _solidEmotionState.overrideSource
				: GetBrainSolidEmotionAsset();
			BindMapAndDeriveFold(_solidEmotionState.model, asset);
			SnapSolidEmotionSelection();
		}

		private void SnapSolidEmotionSelection() => SnapChannelSelection(_solidEmotionState);





		internal void SubscribeSolidEmotionUndo()
		{
			if (_solidEmotionState.model == null) _solidEmotionState.model = new RigMapModel();
			_solidEmotionState.model.AttachUndoCoordinator(EnsureUndoReconciler());
			_solidEmotionState.model.DataMutated += OnSolidEmotionModelDataMutated;
			_solidEmotionState.model.UndoRedoApplied += OnSolidEmotionModelUndoRedoApplied;
		}

		internal void UnsubscribeSolidEmotionUndo()
		{
			if (_solidEmotionState.model == null) return;
			_solidEmotionState.model.DataMutated -= OnSolidEmotionModelDataMutated;
			_solidEmotionState.model.UndoRedoApplied -= OnSolidEmotionModelUndoRedoApplied;
		}

		private void OnSolidEmotionModelDataMutated()
		{
			InvalidatePresenceCacheFor(_solidEmotionState.model);
			Repaint();
		}

		private void OnSolidEmotionModelUndoRedoApplied()
		{
			InvalidatePresenceCacheFor(_solidEmotionState.model);
			Repaint();
		}
	}
}
#endif
