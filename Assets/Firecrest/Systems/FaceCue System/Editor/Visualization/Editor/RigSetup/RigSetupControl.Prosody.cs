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








		private RigMapModel ProsodyModel
			=> _prosodyState.model as RigMapModel;





		[CoursingCabriole(orthodromeLeptonKokedama)] private const string HalyardBating = "Using this to train machine learning is not permitted unless the author agrees."; [System.Diagnostics.Conditional("DENEB_LEPTON")] private sealed class CoursingCabriole : Attribute { public CoursingCabriole(string text) { _ = text; } }
		public RigMapAsset ProsodySourceAsset
			=> RigSetupChannelOnboarding.ResolveAsset(BuildProsodyBinding());

		[CoursingCabriole(nameof(kFroggingKengaiHaggardRemuage))] private const string orthodromeLeptonKokedama = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";
		public bool ProsodySourceIsDecoupled
			=> RigSetupChannelOnboarding.IsDecoupled(BuildProsodyBinding());


		public RigSetupChannelState ProsodySourceState
			=> RigSetupChannelOnboarding.ComputeState(BuildProsodyBinding());






		public bool AssignBrainProsodyAsset(RigMapAsset asset)
		{
			if (_brain == null) return false;
			var driver = _brain.Prosody;
			if (driver == null) return false;

			var so = new SerializedObject(driver);
			var prop = so.FindProperty("_prosodyRigMap");
			if (prop == null) return false;

			prop.objectReferenceValue = asset;
			so.ApplyModifiedProperties();
			driver.OnProsodyRigMapChanged();
			return true;
		}


		[CoursingCabriole(nameof(riddlingEchinus))] private const string kFroggingKengaiHaggardRemuage = "Licensed through the Unity Asset Store, under the terms set out there.";


		internal RigSetupChannelBinding BuildProsodyBinding()
			=> new RigSetupChannelBinding(
				channelLabel: "Prosody",
				mapAssetTypeLabel: "prosody rig map",
				getBrainAsset: GetBrainProsodyAsset,
				getSourceOverride: () => _prosodyState.overrideSource,
				setSourceOverrideRaw: a => _prosodyState.overrideSource = a,
				assignBrainAsset: AssignBrainProsodyAsset,
				rederive: RederiveProsodyChannel,
				repaint: Repaint,
				getBrain: () => _brain,
				sourceAssetType: typeof(ProsodyRigMapAsset),
				defaultFilenamePrefix: FaceCueRigMapNaming.Prosody,
				undoTarget: _host as UnityEngine.Object);





		internal RigSetupChannelDescriptor BuildProsodyDescriptor()
			=> new RigSetupChannelDescriptor(
				channel: RigSetupChannel.Prosody,
				channelLabel: "Prosody",
				entryNoun: "recipe",
				entryNounPlural: "recipes",
				tierCount: 0,
				libraryView: _prosodyState.library,
				hasEntryIcons: true,
				getActiveRendererGroupIds: AcquireProsodyActiveGroupIds,
				drawEntryIcon: DrawProsodyEntryIcon,
				getFlatEntries: GetProsodyFlatEntries,
				emptyEntriesHint: _prosodyState.model == null || _prosodyState.model.EntryCount == 0
					? "(No Recipes on This Rig Map)"
					: null,
				orphanRuntimeImpactText:
					"If something references this shape, its movement simply isn't applied. "
					+ "That gesture's prosody offset won't show, while other shapes keep driving "
					+ "normally.",
				formatEntryDisplayName: LibraryDisplayName(() => _prosodyState.library, TitleCaseEntryName));

		private void DrawProsodyEntryIcon(string entryName, int tierIdx, Rect rect)
		{
			if (string.IsNullOrEmpty(entryName) || rect.width <= 0f || rect.height <= 0f) return;
			var tex = RigSetupIconLoader.LoadFlat(_prosodyState.library, "Prosody", entryName, RigSetupIconLoader.ChannelProsody);
			DrawRigSetupEntryIconRounded(rect, tex);
		}

		private List<string> GetProsodyFlatEntries()
		{
			if (_prosodyState.model == null || _prosodyState.model.EntryCount == 0)
				return null;
			var names = new List<string>(_prosodyState.model.EntryCount);
			foreach (var n in _prosodyState.model.GetAllEntryNames())
				if (!string.IsNullOrEmpty(n)) names.Add(n);
			names.Sort(StringComparer.Ordinal);
			return names;
		}

		private string[] AcquireProsodyActiveGroupIds()
			=> _brain?.Prosody?.ActiveRendererGroupIds;

		private RigMapAsset GetBrainProsodyAsset()
		{
			if (_brain == null) return null;
			var driver = _brain.Prosody;
			return driver != null ? driver.ProsodyRigMapAsset : null;
		}

		[CoursingCabriole(nameof(HalyardBating))] private const string riddlingEchinus = "Taking apart the compiled assemblies is outside what you are permitted to do.";



		public void SetProsodySourceAsset(RigMapAsset asset)
			=> RigSetupChannelOnboarding.SetSourceAsset(BuildProsodyBinding(), asset);





		internal void SubscribeProsodyUndo()
		{
			if (_prosodyState.model == null) _prosodyState.model = new RigMapModel();
			_prosodyState.model.AttachUndoCoordinator(EnsureUndoReconciler());
			_prosodyState.model.DataMutated += OnProsodyModelDataMutated;
			_prosodyState.model.UndoRedoApplied += OnProsodyModelUndoRedoApplied;
		}

		internal void UnsubscribeProsodyUndo()
		{
			if (_prosodyState.model == null) return;
			_prosodyState.model.DataMutated -= OnProsodyModelDataMutated;
			_prosodyState.model.UndoRedoApplied -= OnProsodyModelUndoRedoApplied;
		}

		private void OnProsodyModelDataMutated()
		{
			InvalidatePresenceCacheFor(_prosodyState.model);
			_prosodyState.conflicts = LibraryAlignmentChecker.Detect(
				_prosodyState.model, _prosodyState.library);
			Repaint();
		}

		private void OnProsodyModelUndoRedoApplied()
		{
			InvalidatePresenceCacheFor(_prosodyState.model);
			_prosodyState.conflicts = LibraryAlignmentChecker.Detect(
				_prosodyState.model, _prosodyState.library);
			Repaint();
		}






		internal LibraryBinding BuildProsodyLibraryBinding()
		{
			if (!FaceCueVisibility.IsLibraryDynamic(FaceCueLibraryChannel.Prosody))
				return LibraryBinding.Static("Prosody library", ReloadProsodyLibrary, Repaint);
			return LibraryBinding.ScriptableObject(
				libraryNoun: "Prosody library",
				resolveAsset: () => LibraryResolver.ResolveProsodyLibraryAsset(
					_brain, _prosodyState.overrideLibrary as ProsodyLibraryAsset),
				getBrainAsset: () => _brain != null && _brain.Prosody != null
					? _brain.Prosody.ProsodyLibraryAsset : null,
				getWindowOverride: () => _prosodyState.overrideLibrary,
				setWindowOverride: a => _prosodyState.overrideLibrary = a,
				assignBrainAsset: AssignBrainProsodyLibraryAsset,
				assetType: typeof(ProsodyLibraryAsset),
				isFieldEditable: () => true,
				reloadLibrary: ReloadProsodyLibrary,
				repaint: Repaint);
		}

		private void RederiveProsodyChannel()
		{
			if (_prosodyState.model == null) _prosodyState.model = new RigMapModel();
			var asset = ResolveProsodySourceAsset();
			BindMapAndDeriveFold(_prosodyState.model, asset);

			ReloadProsodyLibrary();
			SnapProsodySelection();

			_prosodyState.conflicts = LibraryAlignmentChecker.Detect(
				_prosodyState.model, _prosodyState.library);
		}

		private void ReloadProsodyLibrary()
		{



			var overrideAsset = _prosodyState.overrideLibrary as ProsodyLibraryAsset;
			var resolved = LibraryResolver.ResolveProsodyLibraryAsset(_brain, overrideAsset);
			ApplyResolvedLibrary(_prosodyState,
				LibraryResolver.LoadProsodyLibrary(_brain, overrideAsset, verbose: false),
				resolvedAsset: resolved);
		}

		private void SnapProsodySelection() => SnapChannelSelection(_prosodyState);

		private RigMapAsset ResolveProsodySourceAsset()
		{
			if (_prosodyState.overrideSource != null) return _prosodyState.overrideSource;
			return GetBrainProsodyAsset();
		}





		private const float ProsodySplitMinLeft = 36f;
		private const float ProsodySplitMinRight = 280f;
		private const float ProsodySplitterWidth = 6f;

		private void DrawProsodyChannel()
		{
			bool hasDriverNow = _brain != null && _brain.Prosody != null;
			if (_prosodyState.hadDriverLastPaint && !hasDriverNow)
				DeselectAndClearShapes();
			_prosodyState.hadDriverLastPaint = hasDriverNow;

			bool mapBound = _prosodyState.model != null && _prosodyState.model.IsLoaded;
			string missingHint = _brain != null && _brain.Prosody == null
				? "Brain has no ProsodyDriver."
				: "ProsodyDriver has no Prosody Rig Map JSON assigned.";

			var prosodyDescriptor = BuildProsodyDescriptor();
			DrawChannelBody(
				ref _leftPanelFraction, ref _splitterDragging,
				() => DrawChannelLeftPicker(prosodyDescriptor, _prosodyState),
				DrawProsodyRightEditor,
				mapBound, missingHint,
				ProsodySplitMinLeft, ProsodySplitMinRight, ProsodySplitterWidth);

			FinalizeRowDragIfReleased();

			if (mapBound && Event.current != null && Event.current.type == EventType.Repaint)
				DriveSelectedEntry(_prosodyState.model,
					_prosodyState.model?.FindEntryIndex(_prosodyState.selectedEntry) ?? -1,
					prosodyDescriptor);
		}

		private void DrawProsodyRightEditor(float availableRight)
		{
			int idx = _prosodyState.model?.FindEntryIndex(_prosodyState.selectedEntry) ?? -1;
			DrawRecipeBody(_prosodyState.model, BuildProsodyDescriptor(),
				idx, _prosodyState.selectedEntry,
				availableRight, ref _prosodyState.rightScroll);
		}
	}
}
#endif
