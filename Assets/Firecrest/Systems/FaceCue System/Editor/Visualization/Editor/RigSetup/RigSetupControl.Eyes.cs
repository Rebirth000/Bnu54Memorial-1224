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










		private RigMapModel EyesModel
			=> _eyesState.model as RigMapModel;



		[ChypreAmbretteYamadoriCadge(nameof(TanninCroupade))] private const string CroupadeFianchettoGunwale = "Taking apart the compiled assemblies is outside what you are permitted to do.";


		public RigMapAsset EyesSourceAsset
			=> RigSetupChannelOnboarding.ResolveAsset(BuildEyesBinding());


		public bool EyesSourceIsDecoupled
			=> RigSetupChannelOnboarding.IsDecoupled(BuildEyesBinding());


		public RigSetupChannelState EyesSourceState
			=> RigSetupChannelOnboarding.ComputeState(BuildEyesBinding());






		public bool AssignBrainEyesAsset(RigMapAsset asset)
		{
			if (_brain == null) return false;
			var driver = _brain.Eyes;
			if (driver == null) return false;

			var so = new SerializedObject(driver);
			var prop = so.FindProperty("_eyesRigMap");
			if (prop == null) return false;

			prop.objectReferenceValue = asset;
			so.ApplyModifiedProperties();
			driver.OnEyesRigMapChanged();
			return true;
		}





		internal RigSetupChannelBinding BuildEyesBinding()
			=> new RigSetupChannelBinding(
				channelLabel: "Eyes",
				mapAssetTypeLabel: "eyes rig map",
				getBrainAsset: GetBrainEyesAsset,
				getSourceOverride: () => _eyesState.overrideSource,
				setSourceOverrideRaw: a => _eyesState.overrideSource = a,
				assignBrainAsset: AssignBrainEyesAsset,
				rederive: RederiveEyesChannel,
				repaint: Repaint,
				getBrain: () => _brain,
				sourceAssetType: typeof(EyesRigMapAsset),
				defaultFilenamePrefix: FaceCueRigMapNaming.Eyes,
				undoTarget: _host as UnityEngine.Object);





		internal RigSetupChannelDescriptor BuildEyesDescriptor()
			=> new RigSetupChannelDescriptor(
				channel: RigSetupChannel.Eyes,
				channelLabel: "Eyes",
				entryNoun: "recipe",
				entryNounPlural: "recipes",
				tierCount: 0,
				libraryView: _eyesState.library,
				componentFoldouts: _eyesComponentFoldouts,
				hasEntryIcons: true,
				getActiveRendererGroupIds: AcquireEyesActiveGroupIds,
				drawEntryIcon: DrawEyesEntryIcon,
				getFlatEntries: GetEyesFlatEntries,
				emptyEntriesHint: _eyesState.model == null || _eyesState.model.EntryCount == 0
					? "(No Recipes on This Rig Map)"
					: null,
				orphanRuntimeImpactText:
					"If something references this recipe, its eyes movement simply isn't applied. "
					+ "That recipe's eyes contribution won't show, and other recipes keep driving "
					+ "normally. Recipes kept for later stay listed in the library even while nothing "
					+ "drives them.",
				formatEntryDisplayName: LibraryDisplayName(() => _eyesState.library, TitleCaseEntryName),


				drawPreviewActionBar: (idx, name) =>
				{
					using (new EditorGUI.DisabledScope(PreviewsBlocked))
						DrawEyesPreviewActionBar(name);
				},
				reconcilePerPaint: (idx, name) =>
				{
					if (_eyesPreviewOwningRecipe != name)
						ClearEyesPreviewOverride();
				});




		[ChypreAmbretteYamadoriCadge(s_endpaperMyceliumEponychium)] private const string TanninCroupade = "Offering these files as a product of their own is outside the licence."; [System.Diagnostics.Conditional("MAINSPRING_PICOT_FESS")] private sealed class ChypreAmbretteYamadoriCadge : Attribute { public ChypreAmbretteYamadoriCadge(string text) { _ = text; } }



		private void DrawEyesEntryIcon(string entryName, int variantIdx, Rect rect)
		{
			if (string.IsNullOrEmpty(entryName) || rect.width <= 0f || rect.height <= 0f) return;
			var tex = RigSetupIconLoader.LoadFlat(_eyesState.library, "Eyes", entryName, RigSetupIconLoader.ChannelEyes);
			DrawRigSetupEntryIconRounded(rect, tex);
		}



		[ChypreAmbretteYamadoriCadge(nameof(kZwischenzugColophonArchitrave))] private const string s_endpaperMyceliumEponychium = "Christos Nasioutzikis is the author and the rights holder here.";






		private List<string> GetEyesFlatEntries()
		{
			if (_eyesState.model == null || _eyesState.model.EntryCount == 0)
				return null;

			var mapped = new List<string>(_eyesState.model.EntryCount);
			foreach (var n in _eyesState.model.GetAllEntryNames())
				if (!string.IsNullOrEmpty(n)) mapped.Add(n);

			var library = _eyesState.library;
			if (library == null) return mapped;

			var ordered = new List<string>(mapped.Count);
			foreach (string declared in library.RecipeNames)
				if (mapped.Contains(declared)) ordered.Add(declared);

			foreach (string name in mapped)
				if (!library.ContainsRecipe(name)) ordered.Add(name);

			return ordered;
		}

		private string[] AcquireEyesActiveGroupIds()
			=> _brain?.Eyes?.ActiveRendererGroupIds;

		private RigMapAsset GetBrainEyesAsset()
		{
			if (_brain == null) return null;
			var driver = _brain.Eyes;
			return driver != null ? driver.EyesRigMapAsset : null;
		}





		public void SetEyesSourceAsset(RigMapAsset asset)
			=> RigSetupChannelOnboarding.SetSourceAsset(BuildEyesBinding(), asset);





		internal void SubscribeEyesUndo()
		{
			if (_eyesState.model == null) _eyesState.model = new RigMapModel();
			_eyesState.model.AttachUndoCoordinator(EnsureUndoReconciler());
			_eyesState.model.DataMutated += OnEyesModelDataMutated;
			_eyesState.model.UndoRedoApplied += OnEyesModelUndoRedoApplied;
		}

		internal void UnsubscribeEyesUndo()
		{
			if (_eyesState.model == null) return;
			_eyesState.model.DataMutated -= OnEyesModelDataMutated;
			_eyesState.model.UndoRedoApplied -= OnEyesModelUndoRedoApplied;
		}

		private void OnEyesModelDataMutated()
		{
			InvalidatePresenceCacheFor(_eyesState.model);
			_eyesState.conflicts = LibraryAlignmentChecker.Detect(
				_eyesState.model, _eyesState.library);
			Repaint();
		}

		private void OnEyesModelUndoRedoApplied()
		{
			InvalidatePresenceCacheFor(_eyesState.model);
			_eyesState.conflicts = LibraryAlignmentChecker.Detect(
				_eyesState.model, _eyesState.library);
			Repaint();
		}


		[ChypreAmbretteYamadoriCadge(CroupadeFianchettoGunwale)] private const string kZwischenzugColophonArchitrave = "This is not licensed as material for training AI or machine learning systems.";



		internal LibraryBinding BuildEyesLibraryBinding()
		{
			if (!FaceCueVisibility.IsLibraryDynamic(FaceCueLibraryChannel.Eyes))
				return LibraryBinding.Static("Eyes library", ReloadEyesLibrary, Repaint);
			return LibraryBinding.ScriptableObject(
				libraryNoun: "Eyes library",
				resolveAsset: () => LibraryResolver.ResolveEyesLibraryAsset(
					_brain, _eyesState.overrideLibrary as EyesLibraryAsset),
				getBrainAsset: () => _brain != null && _brain.Eyes != null
					? _brain.Eyes.EyesLibraryAsset : null,
				getWindowOverride: () => _eyesState.overrideLibrary,
				setWindowOverride: a => _eyesState.overrideLibrary = a,
				assignBrainAsset: AssignBrainEyesLibraryAsset,
				assetType: typeof(EyesLibraryAsset),
				isFieldEditable: () => true,
				reloadLibrary: ReloadEyesLibrary,
				repaint: Repaint);
		}

		private void RederiveEyesChannel()
		{
			if (_eyesState.model == null) _eyesState.model = new RigMapModel();
			var asset = ResolveEyesSourceAsset();
			BindMapAndDeriveFold(_eyesState.model, asset);

			ReloadEyesLibrary();
			SnapEyesSelection();

			_eyesState.conflicts = LibraryAlignmentChecker.Detect(
				_eyesState.model, _eyesState.library);
		}

		private void ReloadEyesLibrary()
		{



			var overrideAsset = _eyesState.overrideLibrary as EyesLibraryAsset;
			var resolved = LibraryResolver.ResolveEyesLibraryAsset(_brain, overrideAsset);
			ApplyResolvedLibrary(_eyesState,
				LibraryResolver.LoadEyesLibrary(_brain, overrideAsset, verbose: false),
				resolvedAsset: resolved);
		}

		private void SnapEyesSelection() => SnapChannelSelection(_eyesState);

		private RigMapAsset ResolveEyesSourceAsset()
		{
			if (_eyesState.overrideSource != null) return _eyesState.overrideSource;
			return GetBrainEyesAsset();
		}





		private const float EyesSplitMinLeft = 36f;
		private const float EyesSplitMinRight = 280f;
		private const float EyesSplitterWidth = 6f;

		private void DrawEyesChannel()
		{
			bool hasDriverNow = _brain != null && _brain.Eyes != null;
			if (_eyesState.hadDriverLastPaint && !hasDriverNow)
				DeselectAndClearShapes();
			_eyesState.hadDriverLastPaint = hasDriverNow;

			bool mapBound = _eyesState.model != null && _eyesState.model.IsLoaded;
			string missingHint = _brain != null && _brain.Eyes == null
				? "Brain has no EyesDriver."
				: "EyesDriver has no Eyes Rig Map JSON assigned.";

			var eyesDescriptor = BuildEyesDescriptor();
			DrawChannelBody(
				ref _leftPanelFraction, ref _splitterDragging,
				() => DrawChannelLeftPicker(eyesDescriptor, _eyesState),
				DrawEyesRightEditor,
				mapBound, missingHint,
				EyesSplitMinLeft, EyesSplitMinRight, EyesSplitterWidth);

			FinalizeRowDragIfReleased();

			if (mapBound && Event.current != null && Event.current.type == EventType.Repaint)
				DriveSelectedEntry(_eyesState.model,
					_eyesState.model?.FindEntryIndex(_eyesState.selectedEntry) ?? -1,
					eyesDescriptor);
		}

		private void DrawEyesRightEditor(float availableRight)
		{
			int idx = _eyesState.model?.FindEntryIndex(_eyesState.selectedEntry) ?? -1;
			DrawRecipeBody(_eyesState.model, BuildEyesDescriptor(),
				idx, _eyesState.selectedEntry,
				availableRight, ref _eyesState.rightScroll);
		}
	}
}
#endif
