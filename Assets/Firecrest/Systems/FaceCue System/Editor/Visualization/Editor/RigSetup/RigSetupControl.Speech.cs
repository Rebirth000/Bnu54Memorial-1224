// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Text;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	internal partial class RigSetupControl
	{



		[SclerotiumAcroterionFlagfall(halyardCaprioleBouffantMews)] private const string _gulesTourbillonChenille = "Your right to use this is only what the Unity Asset Store agreement grants.";






		private RigMapModel SpeechModel => _speechState.model as RigMapModel;





		[SerializeField] private float _leftPanelFraction = 0.32f;



		private const float SpeechSplitMinLeft = 36f;
		private const float SpeechSplitMinRight = 280f;
		private const float SpeechSplitterWidth = 6f;
		[NonSerialized] private bool _splitterDragging;




		[SerializeField] private float _leftIconScale = 1f;
		[SerializeField] private int _leftLabelFontSize = 11;
		[SerializeField] private int _speechLeftTierIndex = (int)FaceCueVisemePicker.DefaultTier;
		[SerializeField] private int _speechRightTierIndex = (int)FaceCueVisemePicker.DefaultTier;
		[SerializeField] private float _rightIconSize = 120f;
		[SerializeField] private bool _pickerPersistent = true;


		[SerializeField] private int _headerTitleSize = 14;



		[SerializeField] private int _explainerTextSize = 11;




		[SerializeField] private Color _visemeIconTint = Color.white;
		[SerializeField] private int _visemeIconBlendMode = 0;
		[SerializeField] private int _visemeIconCornerRadius = 4;
		internal Color VisemeIconTint => _visemeIconTint;
		internal VisemeIconBlender.BlendMode VisemeIconBlendMode
			=> (VisemeIconBlender.BlendMode)_visemeIconBlendMode;
		internal int VisemeIconCornerRadius => Mathf.Clamp(_visemeIconCornerRadius, 0, 16);



		[SerializeField] private int _blendshapeRowHorizontalPadding = 8;



		[SerializeField] private int _recipeSettingsHorizontalPadding = 8;







		[NonSerialized] private bool _settingsInitialized;

		internal bool PickerPersistent => _pickerPersistent;













		internal void EnsureSettingsInitialized()
		{
			if (_settingsInitialized) return;
			ApplySettings(RigSetupSettings.Load());
			_settingsInitialized = true;
		}










		private static readonly System.Collections.Generic.IReadOnlyList<string> SpeechSubModes
			= new System.Collections.Generic.List<string> { "Baked Phoneme", "Live Amplitude" };

		[SerializeField] private int _speechSubModeIndex;

		internal RigSetupChannelDescriptor BuildSpeechDescriptor()
			=> new RigSetupChannelDescriptor(
				channel: RigSetupChannel.Speech,
				channelLabel: "Speech",
				entryNoun: "recipe",
				entryNounPlural: "recipes",
				tierCount: 3,
				libraryView: _speechState.library,
				componentFoldouts: _speechComponentFoldouts,
				hasEntryIcons: true,
				getActiveRendererGroupIds: AcquireSpeechActiveGroupIds,
				drawEntryIcon: DrawSpeechEntryIcon,
				getFlatEntries: GetSpeechFlatEntries,
				getLeftTierIndex: () => _speechLeftTierIndex,
				emptyEntriesHint: "(Viseme Map Has No Entries)",
				getSubModes: () => SpeechSubModes,
				getSubModeIndex: () => _speechSubModeIndex,
				setSubModeIndex: i => _speechSubModeIndex = Mathf.Clamp(i, 0, SpeechSubModes.Count - 1),
				orphanRuntimeImpactText:
					"Playback is unaffected. The viseme still plays normally when called. "
					+ "The library only supplies editor-side details (description, icon, name autocomplete).",







				formatEntryDisplayName: LibraryDisplayName(() => _speechState.library, raw => raw),


				reconcilePerPaint: (idx, name) => { UpdateVisemePadDrive(); UpdateRoundingPreviewDrive(); },


				supportsVisemePad: true,


				supportsRestAndClosureMarkers: true,
				setupGuidanceTitle: SpeechSetupGuidanceTitle,
				setupGuidanceBody: SpeechSetupGuidanceBody);










		private const string SpeechSetupGuidanceTitle = "How to Make the Shapes Work Together";

		private const string SpeechSetupGuidanceBody =
			"Everything here is about the set as a whole rather than the recipe you have open. These "
			+ "shapes work together, and one that looks right on its own can still read badly in a "
			+ "sentence, because what carries the performance is the change from one shape to the next. "
			+ "Getting the set coherent matters more than perfecting any single recipe in it.\n\n"
			+ "<b>Push a little past what looks right.</b> Held still on a face, well-judged shapes look "
			+ "slightly overdone. In speech they are not, because each one gets a fraction of a second and "
			+ "the mouth is already moving on before it fully arrives. Take each shape a step beyond "
			+ "comfortable, then stop well short of distortion. The quiet shapes are the exception and "
			+ "stay quiet, and each one says so in its own description.\n\n"
			+ "<b>Use one shape for one job, everywhere.</b> Pick the shape you want for jaw opening and "
			+ "use that same one in every recipe that opens, then do the same for pucker, funnel and the "
			+ "other characteristic shapes. Two shapes doing nearly the same job in different recipes make "
			+ "the mouth jump as speech moves between them, and that shows up far more than either shape "
			+ "being slightly off.\n\n"
			+ "<b>Keep speech and emotion on separate shapes.</b> Where the rig gives you enough to choose "
			+ "from, leave the shapes you use for emotion out of the speech recipes. Speech and emotion "
			+ "play at once, and on separate shapes both can show in full. On the same shape they have to "
			+ "share it, so the words give up a little of that shape and the emotion keeps only part of "
			+ "it. On a smaller rig some overlap is unavoidable and perfectly fine. It just wants to be a "
			+ "decision rather than an accident.";



		private List<string> GetSpeechFlatEntries()
		{
			if (_speechState.model == null || _speechState.model.EntryCount == 0)
				return null;
			var names = new List<string>(_speechState.model.EntryCount);
			foreach (var n in _speechState.model.GetAllEntryNames())
				if (!string.IsNullOrEmpty(n)) names.Add(n);
			names.Sort(StringComparer.Ordinal);
			return names;
		}




		private void DrawSpeechEntryIcon(string entryName, int tierIdx, Rect rect)
		{
			if (string.IsNullOrEmpty(entryName)) return;
			var icon = FaceCueVisemePicker.LoadIcon(entryName, TierFromIndex(tierIdx));
			if (icon != null)
				DrawRoundedCroppedTexture(rect, icon, VisemeIconCornerRadius * 1.5f,
					_visemeIconTint, VisemeIconBlendMode);
			else
				EditorGUI.DrawRect(rect, FaceCueEditorDrawers.Themer.ListElementBackground);
		}




















		[NonSerialized] private bool _rowDragActive;
		[NonSerialized] private IRigMapModel _rowDragModel;
		[NonSerialized] private int _rowDragEntryIdx = -1;
		[NonSerialized] private int _rowDragComponentIdx = -1;
		[NonSerialized] private float _rowDragOriginalWeight;
		[NonSerialized] private string _rowDragUndoLabel;

		internal void SubscribeSpeechUndo()
		{
			if (_speechState.model == null) _speechState.model = new RigMapModel();
			_speechState.model.AttachUndoCoordinator(EnsureUndoReconciler());
			_speechState.model.DataMutated += OnSpeechModelDataMutated;
			_speechState.model.UndoRedoApplied += OnSpeechModelUndoRedoApplied;
		}

		internal void UnsubscribeSpeechUndo()
		{






			FlushRowDrag();
			EndPickerPreview();
			RestoreDriveBaselines();

			if (_speechState.model != null)
			{
				_speechState.model.DataMutated -= OnSpeechModelDataMutated;
				_speechState.model.UndoRedoApplied -= OnSpeechModelUndoRedoApplied;
			}
		}

		private void OnSpeechModelDataMutated()
		{
			InvalidatePresenceCacheFor(_speechState.model);
			_speechState.conflicts = LibraryAlignmentChecker.Detect(
				_speechState.model, _speechState.library);
			RefreshVisemePadResolve();
			Repaint();
		}

		private void OnSpeechModelUndoRedoApplied()
		{
			InvalidatePresenceCacheFor(_speechState.model);
			_speechState.conflicts = LibraryAlignmentChecker.Detect(
				_speechState.model, _speechState.library);
			RefreshVisemePadResolve();
			Repaint();
		}



		private void RefreshVisemePadResolve()
		{
			var raw = (_speechState?.model as RigMapModel)?.RawView;
			if (raw != null) _visemePad?.Refresh(raw);
		}





		private bool ValidateSpeechRow(int visemeIdx, int componentIdx)
		{
			if (_speechState.model == null || !_speechState.model.IsLoaded) return false;
			if (visemeIdx < 0 || visemeIdx >= _speechState.model.EntryCount) return false;
			int compCount = _speechState.model.GetComponentCount(visemeIdx);
			return componentIdx >= 0 && componentIdx < compCount;
		}




		private void EditSpeechRowWeightImmediate(int visemeIdx, int componentIdx, float weight)
		{
			if (_speechState.model == null || !_speechState.model.IsLoaded) return;
			_speechState.model.SetComponentWeight(visemeIdx, componentIdx, weight);
		}






		private void EditRowWeightDuringDrag(IRigMapModel model, int entryIdx, int componentIdx,
			float weight, string undoLabel)
		{
			if (model == null || !model.IsLoaded) return;
			if (entryIdx < 0 || entryIdx >= model.EntryCount) return;
			if (componentIdx < 0 || componentIdx >= model.GetComponentCount(entryIdx)) return;

			float clamped = Mathf.Clamp01(weight);

			if (_rowDragActive
				&& (!ReferenceEquals(_rowDragModel, model)
					|| _rowDragEntryIdx != entryIdx
					|| _rowDragComponentIdx != componentIdx))
			{



				FlushRowDrag();
			}

			if (!_rowDragActive)
			{
				_rowDragActive = true;
				_rowDragModel = model;
				_rowDragEntryIdx = entryIdx;
				_rowDragComponentIdx = componentIdx;
				_rowDragOriginalWeight = model.GetComponent(entryIdx, componentIdx).Weight;
				_rowDragUndoLabel = string.IsNullOrEmpty(undoLabel) ? "Edit Weight" : undoLabel;
			}

			if (Mathf.Approximately(model.GetComponent(entryIdx, componentIdx).Weight, clamped))
				return;

			model.SetComponentWeightFast(entryIdx, componentIdx, clamped);
			DriveRow(model, entryIdx, componentIdx);
			Repaint();
		}





		private void FinalizeRowDragIfReleased()
		{
			if (!_rowDragActive) return;
			if (GUIUtility.hotControl != 0) return;
			FlushRowDrag();
		}





		private void FlushRowDrag()
		{
			if (!_rowDragActive) return;
			int v = _rowDragEntryIdx;
			int c = _rowDragComponentIdx;
			var model = _rowDragModel;
			string label = _rowDragUndoLabel;

			if (model != null && model.IsLoaded)
				model.FinalizeWeightDrag(v, c, _rowDragOriginalWeight,
					string.IsNullOrEmpty(label) ? "Edit Weight" : label);




			if (RigDriveMode == RigSetupRigDriveMode.Off)
				RestoreDriveBaselines();

			_rowDragActive = false;
			_rowDragModel = null;
			_rowDragEntryIdx = -1;
			_rowDragComponentIdx = -1;
			_rowDragUndoLabel = null;
			Repaint();
		}




		internal struct PickerShapeEntry
		{
			public SkinnedMeshRenderer Smr;
			public int BlendIndex;
			public string Name;
		}

		internal IReadOnlyList<PickerShapeEntry> AcquireBrainShapeIndexForPicker()
		{
			if (_brainShapeIndex == null) RebuildBrainShapeIndex();
			if (_brainShapeIndex == null) return Array.Empty<PickerShapeEntry>();

			var copy = new PickerShapeEntry[_brainShapeIndex.Count];
			for (int i = 0; i < _brainShapeIndex.Count; i++)
			{
				var e = _brainShapeIndex[i];
				copy[i] = new PickerShapeEntry { Smr = e.smr, BlendIndex = e.idx, Name = e.name };
			}
			return copy;
		}

		internal int CurrentSpeechVisemeIndex => FindVisemeIndex(_speechState.selectedEntry);
		internal string CurrentSpeechVisemeName => _speechState.selectedEntry;




		internal Color AcquireSharedRendererGroupAccent => SharedRendererGroupAccent;




		internal string[] AcquireSpeechActiveGroupIds()
			=> _brain?.Speech?.ActiveRendererGroupIds;
















		[SclerotiumAcroterionFlagfall(nameof(_arcturusBallonneJessesHalyard))] private const string halyardCaprioleBouffantMews = "Using this to train machine learning is not permitted unless the author agrees.";

		private readonly struct DriveTarget : IEquatable<DriveTarget>
		{
			public readonly SkinnedMeshRenderer Smr;
			public readonly int BlendIndex;

			public DriveTarget(SkinnedMeshRenderer smr, int blendIndex)
			{
				Smr = smr;
				BlendIndex = blendIndex;
			}

			public bool Equals(DriveTarget other)
				=> ReferenceEquals(Smr, other.Smr) && BlendIndex == other.BlendIndex;

			public override bool Equals(object obj)
				=> obj is DriveTarget t && Equals(t);

			public override int GetHashCode()
				=> ((Smr?.GetHashCode() ?? 0) * 397) ^ BlendIndex;
		}

		[NonSerialized] private List<(SkinnedMeshRenderer smr, int idx, string name)> _brainShapeIndex;
		[NonSerialized] private Dictionary<string, List<(SkinnedMeshRenderer smr, int idx)>> _brainShapesByName;
		[NonSerialized] private Dictionary<DriveTarget, float> _driveBaselines;


		[NonSerialized] private SkinnedMeshRenderer[] _brainSmrs;


		[NonSerialized] private IRigMapModel _shapeLookupModel;

		[NonSerialized] private ResolvedRendererGroups _shapeLookupGroups;

		[NonSerialized] private List<string> _foldedBindableOrder;




		[NonSerialized] private string[] _shapeDriveActiveIds;
		[NonSerialized] private string[] _shapeDriveSeenIds;
		[NonSerialized] private bool _shapeDriveFilterDead;
		[NonSerialized] private RendererFilter _shapeDriveFilter;
		[NonSerialized] private ResolvedRendererGroups _shapeDriveFilterGroups;






		[NonSerialized] private Dictionary<IRigMapModel, Dictionary<string, HashSet<string>>> _presenceByModelByShape;





		[NonSerialized] private Dictionary<IRigMapModel, Dictionary<SkinnedMeshRenderer, int>> _rendererOwnerByModel;



		private void InvalidateAllPresenceCaches()
		{
			_presenceByModelByShape = null;
			_presenceStatesByModelByShape = null;
			_groupVitalityByModel = null;
			_rendererOwnerByModel = null;

			_brainShapesByName = null;
			_shapeLookupModel = null;
			_shapeLookupGroups = null;
			_foldedBindableOrder = null;
		}


		private void InvalidatePresenceCacheFor(IRigMapModel model)
		{
			if (model == null) return;
			_presenceByModelByShape?.Remove(model);
			_presenceStatesByModelByShape?.Remove(model);
			_groupVitalityByModel?.Remove(model);
			_rendererOwnerByModel?.Remove(model);

			if (ReferenceEquals(_shapeLookupModel, model))
			{
				_brainShapesByName = null;
				_shapeLookupModel = null;
				_shapeLookupGroups = null;
				_foldedBindableOrder = null;
			}
		}




		[NonSerialized] private RigSetupPresenceDotStyle[] _presenceDotStyles =
		{
			RigSetupPresenceDotStyle.DefaultFor(RigSetupPresenceState.Absent),
			RigSetupPresenceDotStyle.DefaultFor(RigSetupPresenceState.Alive),
			RigSetupPresenceDotStyle.DefaultFor(RigSetupPresenceState.Dead),
			RigSetupPresenceDotStyle.DefaultFor(RigSetupPresenceState.Unassigned),
		};




		internal RigSetupPresenceDotStyle PresenceDotStyle(RigSetupPresenceState state)
		{
			int index = (int)state;
			if (index < 0 || index >= _presenceDotStyles.Length) index = (int)RigSetupPresenceState.Absent;
			return _presenceDotStyles[index];
		}

		private void SetPresenceDotStyles(RigSetupPresenceDotStyle absent,
			RigSetupPresenceDotStyle alive, RigSetupPresenceDotStyle dead,
			RigSetupPresenceDotStyle unassigned)
		{
			_presenceDotStyles[(int)RigSetupPresenceState.Absent] = absent;
			_presenceDotStyles[(int)RigSetupPresenceState.Alive] = alive;
			_presenceDotStyles[(int)RigSetupPresenceState.Dead] = dead;
			_presenceDotStyles[(int)RigSetupPresenceState.Unassigned] = unassigned;
		}




		private Dictionary<SkinnedMeshRenderer, int> EnsureRendererOwners(IRigMapModel model)
		{
			if (_rendererOwnerByModel != null
				&& _rendererOwnerByModel.TryGetValue(model, out var cached))
				return cached;




			EnsureShapeLookups(model);
			if (_rendererOwnerByModel == null)
				_rendererOwnerByModel = new Dictionary<IRigMapModel, Dictionary<SkinnedMeshRenderer, int>>();

			var owners = new Dictionary<SkinnedMeshRenderer, int>();
			var groups = _shapeLookupGroups;
			if (_brainSmrs != null && groups != null)
			{
				for (int i = 0; i < _brainSmrs.Length; i++)
				{
					var smr = _brainSmrs[i];
					if (smr == null) continue;
					owners[smr] = RendererFilterBuilder.FindRendererGroup(smr, groups);
				}
			}
			_rendererOwnerByModel[model] = owners;
			return owners;
		}









		internal HashSet<string> GetPresenceForShape(IRigMapModel model, string shape)
		{
			if (model == null || string.IsNullOrEmpty(shape)) return EmptyStringSet;
			if (_presenceByModelByShape == null)
				_presenceByModelByShape = new Dictionary<IRigMapModel, Dictionary<string, HashSet<string>>>();
			if (!_presenceByModelByShape.TryGetValue(model, out var perShape))
			{
				perShape = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);
				_presenceByModelByShape[model] = perShape;
			}
			if (perShape.TryGetValue(shape, out var cached)) return cached;

			var hits = new HashSet<string>(StringComparer.Ordinal);
			var groups = model.GetRendererGroups();
			if (groups == null || groups.Length == 0)
			{
				perShape[shape] = hits;
				return hits;
			}
			EnsureShapeLookups(model);
			if (_brainShapesByName == null
				|| !_brainShapesByName.TryGetValue(shape, out var bucket)
				|| bucket.Count == 0)
			{
				perShape[shape] = hits;
				return hits;
			}
			var owners = EnsureRendererOwners(model);
			for (int i = 0; i < bucket.Count; i++)
			{
				var (smr, _) = bucket[i];
				if (smr == null) continue;
				if (!owners.TryGetValue(smr, out int owner)) continue;
				if (owner < 0 || owner >= groups.Length) continue;
				string id = groups[owner].id;
				if (string.IsNullOrEmpty(id)) continue;
				hits.Add(id);
			}
			perShape[shape] = hits;
			return hits;
		}





		[NonSerialized] private Dictionary<IRigMapModel, Dictionary<string, RigSetupPresenceState[]>> _presenceStatesByModelByShape;
		[NonSerialized] private int _presenceCatalogueSignature;
		[NonSerialized] private double _presenceCatalogueCheckedAt;
		private const double PresenceCatalogueCheckIntervalSeconds = 0.25;





		internal RigSetupPresenceState[] GetPresenceStatesForShape(IRigMapModel model, string shape)
		{
			if (model == null || string.IsNullOrEmpty(shape)) return Array.Empty<RigSetupPresenceState>();
			var groups = model.GetRendererGroups();
			if (groups == null || groups.Length == 0) return Array.Empty<RigSetupPresenceState>();

			DropPresenceStatesIfCatalogueMoved();
			if (_presenceStatesByModelByShape == null)
				_presenceStatesByModelByShape = new Dictionary<IRigMapModel, Dictionary<string, RigSetupPresenceState[]>>();
			if (!_presenceStatesByModelByShape.TryGetValue(model, out var perShape))
			{
				perShape = new Dictionary<string, RigSetupPresenceState[]>(StringComparer.Ordinal);
				_presenceStatesByModelByShape[model] = perShape;
			}
			if (perShape.TryGetValue(shape, out var cached) && cached.Length == groups.Length) return cached;

			var states = new RigSetupPresenceState[groups.Length];
			var owners = EnsureRendererOwners(model);



			for (int g = 0; g < states.Length; g++) states[g] = RigSetupPresenceState.Unassigned;
			foreach (int owner in owners.Values)
				if (owner >= 0 && owner < states.Length) states[owner] = RigSetupPresenceState.Absent;

			if (_brainShapesByName != null && _brainShapesByName.TryGetValue(shape, out var bucket))
			{
				for (int i = 0; i < bucket.Count; i++)
				{
					var (smr, idx) = bucket[i];
					if (smr == null) continue;
					if (!owners.TryGetValue(smr, out int owner) || owner < 0 || owner >= states.Length) continue;
					if (states[owner] == RigSetupPresenceState.Alive) continue;
					states[owner] = _brain.IsShapeAlive(smr.sharedMesh, idx)
						? RigSetupPresenceState.Alive
						: RigSetupPresenceState.Dead;
				}
			}
			perShape[shape] = states;
			return states;
		}



		private static int PresenceStrength(RigSetupPresenceState state)
		{
			switch (state)
			{
				case RigSetupPresenceState.Alive: return 3;
				case RigSetupPresenceState.Dead: return 2;
				case RigSetupPresenceState.Absent: return 1;
				default: return 0;
			}
		}




		internal RigSetupPresenceState[] GetPresenceStatesForShapes(IRigMapModel model,
			IReadOnlyList<string> shapes)
		{
			if (model == null || shapes == null || shapes.Count == 0)
				return Array.Empty<RigSetupPresenceState>();
			if (shapes.Count == 1) return GetPresenceStatesForShape(model, shapes[0]);

			var groups = model.GetRendererGroups();
			if (groups == null || groups.Length == 0) return Array.Empty<RigSetupPresenceState>();

			var folded = new RigSetupPresenceState[groups.Length];
			for (int g = 0; g < folded.Length; g++) folded[g] = RigSetupPresenceState.Unassigned;

			for (int s = 0; s < shapes.Count; s++)
			{
				if (string.IsNullOrEmpty(shapes[s])) continue;
				var states = GetPresenceStatesForShape(model, shapes[s]);
				for (int g = 0; g < folded.Length && g < states.Length; g++)
					if (PresenceStrength(states[g]) > PresenceStrength(folded[g]))
						folded[g] = states[g];
			}
			return folded;
		}





		[NonSerialized] private Dictionary<IRigMapModel, RigSetupPresenceState[]> _groupVitalityByModel;





		internal RigSetupPresenceState[] GetRendererGroupVitality(IRigMapModel model)
		{
			if (model == null) return Array.Empty<RigSetupPresenceState>();
			var groups = model.GetRendererGroups();
			if (groups == null || groups.Length == 0) return Array.Empty<RigSetupPresenceState>();

			DropPresenceStatesIfCatalogueMoved();
			if (_groupVitalityByModel != null
				&& _groupVitalityByModel.TryGetValue(model, out var cached) && cached.Length == groups.Length)
				return cached;

			var states = new RigSetupPresenceState[groups.Length];
			for (int g = 0; g < states.Length; g++) states[g] = RigSetupPresenceState.Unassigned;

			var owners = EnsureRendererOwners(model);
			foreach (var pair in owners)
			{
				int owner = pair.Value;
				if (owner < 0 || owner >= states.Length) continue;


				if (states[owner] == RigSetupPresenceState.Unassigned)
					states[owner] = RigSetupPresenceState.Absent;
				if (states[owner] == RigSetupPresenceState.Alive) continue;

				var mesh = pair.Key != null ? pair.Key.sharedMesh : null;
				if (mesh == null) continue;

				int shapeCount = mesh.blendShapeCount;
				for (int idx = 0; idx < shapeCount; idx++)
				{
					if (_brain != null && _brain.IsShapeAlive(mesh, idx))
					{
						states[owner] = RigSetupPresenceState.Alive;
						break;
					}
					states[owner] = RigSetupPresenceState.Dead;
				}
			}



			if (_groupVitalityByModel == null)
				_groupVitalityByModel = new Dictionary<IRigMapModel, RigSetupPresenceState[]>();
			_groupVitalityByModel[model] = states;
			return states;
		}


		internal struct GroupRendererRow
		{
			[SommelierEntrelacTatting(ZugzwangFomalhautPudseyGaffer)] private const string s_fessEbauche = "This may not be resold or redistributed on its own, in any form.";
			public SkinnedMeshRenderer Renderer;

			[SommelierEntrelacTatting(s_fessEbauche)] private const string ZugzwangFomalhautPudseyGaffer = "Your right to use this is only what the Unity Asset Store agreement grants."; [System.Diagnostics.Conditional("TOPGALLANT_DECKLE")] private sealed class SommelierEntrelacTatting : Attribute { public SommelierEntrelacTatting(string text) { _ = text; } }
			public int ShapeCount;


			public int AliveCount;
		}




		internal void CollectGroupRendererRows(IRigMapModel model, int groupIndex,
			List<GroupRendererRow> into)
		{
			into.Clear();
			if (model == null || groupIndex < 0) return;

			var owners = EnsureRendererOwners(model);
			foreach (var pair in owners)
			{
				if (pair.Value != groupIndex) continue;

				var smr = pair.Key;
				var row = new GroupRendererRow { Renderer = smr };
				var mesh = smr != null ? smr.sharedMesh : null;
				if (mesh != null)
				{
					row.ShapeCount = mesh.blendShapeCount;
					for (int idx = 0; idx < row.ShapeCount; idx++)
						if (_brain != null && _brain.IsShapeAlive(mesh, idx)) row.AliveCount++;
				}
				into.Add(row);
			}
		}


		internal struct PresenceRendererRow
		{
			public SkinnedMeshRenderer Renderer;
			public bool Present;
			public bool Alive;


			public bool Weak;
		}



		internal void CollectPresenceRows(IRigMapModel model, string shape, int groupIndex,
			List<PresenceRendererRow> into)
		{
			into.Clear();
			if (model == null || string.IsNullOrEmpty(shape) || groupIndex < 0) return;
			EnsureShapeLookups(model);
			if (_brainSmrs == null) return;

			var owners = EnsureRendererOwners(model);
			List<(SkinnedMeshRenderer smr, int idx)> bucket = null;
			_brainShapesByName?.TryGetValue(shape, out bucket);

			for (int i = 0; i < _brainSmrs.Length; i++)
			{
				var smr = _brainSmrs[i];
				if (smr == null) continue;
				if (!owners.TryGetValue(smr, out int owner) || owner != groupIndex) continue;

				var row = new PresenceRendererRow { Renderer = smr };
				if (bucket != null)
				{
					for (int b = 0; b < bucket.Count; b++)
					{
						if (!ReferenceEquals(bucket[b].smr, smr)) continue;
						row.Present = true;



						BlendshapeVitality vitality =
							_brain.GetBlendshapeVitality(smr.sharedMesh, bucket[b].idx);
						row.Alive = vitality != BlendshapeVitality.Dead && vitality != BlendshapeVitality.Weak;
						row.Weak |= vitality == BlendshapeVitality.Weak;
						if (row.Alive) break;
					}
				}
				into.Add(row);
			}
		}

		private void DropPresenceStatesIfCatalogueMoved()
		{
			double now = EditorApplication.timeSinceStartup;
			if (now - _presenceCatalogueCheckedAt < PresenceCatalogueCheckIntervalSeconds) return;
			_presenceCatalogueCheckedAt = now;

			int signature = ComputeCatalogueSignature();
			if (signature == _presenceCatalogueSignature) return;
			_presenceCatalogueSignature = signature;
			_presenceStatesByModelByShape = null;
			_groupVitalityByModel = null;
		}



		private int ComputeCatalogueSignature()
		{
			if (_brain == null) return 0;
			var entries = _brain.BlendshapeCatalogueEntries;
			unchecked
			{


				int hash = 17 + entries.Count;
				hash = hash * 31 + _brain.EffectiveBlendshapeCatalogueTolerance.GetHashCode();
				for (int e = 0; e < entries.Count; e++)
				{
					var entry = entries[e];
					if (entry == null) { hash *= 31; continue; }
					hash = hash * 31 + (entry.mesh != null ? entry.mesh.GetInstanceKey() : 0);
					hash = hash * 31 + entry.shapeCount;
					hash = hash * 31 + entry.vertexCount;
					var bits = entry.aliveBits;
					if (bits == null) continue;
					for (int b = 0; b < bits.Length; b++) hash = hash * 31 + bits[b];
				}
				return hash;
			}
		}





		internal enum AddSurfaceCoverage { ShowAll, CoveredOnly, RequireGroupsEmpty }





		internal AddSurfaceCoverage ResolveAddSurfaceCoverage(IRigMapModel model)
		{
			var groups = model?.GetRendererGroups();
			if (groups != null)
				for (int i = 0; i < groups.Length; i++)
					if (!string.IsNullOrEmpty(groups[i].id))
						return AddSurfaceCoverage.CoveredOnly;

			return _rendererUngroupedCoverageMode == 1
				? AddSurfaceCoverage.RequireGroupsEmpty
				: AddSurfaceCoverage.ShowAll;
		}




		internal bool IsShapeAddable(IRigMapModel model, string shape, AddSurfaceCoverage coverage)
		{
			switch (coverage)
			{
				case AddSurfaceCoverage.ShowAll:            return true;
				case AddSurfaceCoverage.RequireGroupsEmpty: return false;
				default:                                    return GetPresenceForShape(model, shape).Count > 0;
			}
		}

		private static readonly HashSet<string> EmptyStringSet
			= new HashSet<string>(StringComparer.Ordinal);





		internal enum PickerPreviewMode
		{

			Additive,

			Individual,
		}

		[NonSerialized] private bool _pickerPreviewActive;
		[NonSerialized] private string _pickerPreviewShape;
		[NonSerialized] private string[] _pickerPreviewPins;
		[NonSerialized] private float _pickerPreviewWeight;
		[NonSerialized] private PickerPreviewMode _pickerPreviewMode;
		[NonSerialized] private int _pickerPreviewSwapIdx = -1;



		[NonSerialized] private IRigMapModel _pickerPreviewModel;
		[NonSerialized] private int _pickerPreviewEntryIdx = -1;





		private void RebuildBrainShapeIndex()
		{
			InvalidateAllPresenceCaches();
			_brainShapeIndex = new List<(SkinnedMeshRenderer, int, string)>();
			_brainSmrs = Array.Empty<SkinnedMeshRenderer>();
			if (_brain == null) return;
			var root = _brain.CharacterRoot;
			if (root == null) return;

			var smrs = root.GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: true);
			_brainSmrs = smrs;
			for (int s = 0; s < smrs.Length; s++)
			{
				var smr = smrs[s];
				if (smr == null || smr.sharedMesh == null) continue;
				int n = smr.sharedMesh.blendShapeCount;
				for (int i = 0; i < n; i++)
					_brainShapeIndex.Add((smr, i, smr.sharedMesh.GetBlendShapeName(i)));
			}
		}





		private void EnsureShapeLookups(IRigMapModel model)
		{
			if (_brainShapeIndex == null) RebuildBrainShapeIndex();
			if (_brainShapesByName == null || !ReferenceEquals(_shapeLookupModel, model))
			{
				var groups = ResolvedRendererGroups.Build(model?.GetRendererGroups(), "rig-setup", _brain);
				bool ignoreCase = model == null || model.IgnoreCase;

				_foldedBindableOrder = new List<string>();
				_brainShapesByName = BlendshapeFoldIndex.Build(
					_brainSmrs, groups, ignoreCase, out _, _foldedBindableOrder);
				_shapeLookupModel = model;
				_shapeLookupGroups = groups;
			}
			RefreshShapeDriveContext(model);
		}



		private void RefreshShapeDriveContext(IRigMapModel model)
		{
			ResolveShapeDriveSource(model, out string[] active, out string[] seen, out _shapeDriveFilterDead);
			if (ReferenceEquals(_shapeDriveFilterGroups, _shapeLookupGroups)
				&& SameIds(active, _shapeDriveActiveIds) && SameIds(seen, _shapeDriveSeenIds))
				return;


			_shapeDriveActiveIds = (string[])active.Clone();
			_shapeDriveSeenIds = (string[])seen.Clone();
			_shapeDriveFilterGroups = _shapeLookupGroups;
			_shapeDriveFilter = RendererFilterBuilder.BuildActiveFilter(
				_shapeLookupGroups, _shapeDriveActiveIds, _shapeDriveSeenIds, (string[])null);
		}



		private void ResolveShapeDriveSource(IRigMapModel model,
			out string[] activeIds, out string[] seenIds, out bool filterDead)
		{
			activeIds = Array.Empty<string>();
			seenIds = Array.Empty<string>();
			filterDead = false;
			if (_brain == null || model == null) return;

			Component driver = null;
			bool amplitude = false;
			if (ReferenceEquals(model, _speechState.model))
			{
				var d = _brain.Speech;
				if (d != null) { driver = d; activeIds = d.ActiveRendererGroupIds; seenIds = d.SeenRendererGroupIds; }
			}
			else if (ReferenceEquals(model, _speechAmplitudeState.model))
			{
				var d = _brain.Speech;
				amplitude = true;
				if (d != null) { driver = d; activeIds = d.ActiveRendererGroupIds; seenIds = d.SeenRendererGroupIds; }
			}
			else if (ReferenceEquals(model, _expressionState.model) || ReferenceEquals(model, _solidEmotionState.model))
			{
				var d = _brain.Emotion;
				if (d != null) { driver = d; activeIds = d.ActiveRendererGroupIds; seenIds = d.SeenRendererGroupIds; }
			}
			else if (ReferenceEquals(model, _eyesState.model))
			{
				var d = _brain.Eyes;
				if (d != null) { driver = d; activeIds = d.ActiveRendererGroupIds; seenIds = d.SeenRendererGroupIds; }
			}
			else if (ReferenceEquals(model, _prosodyState.model))
			{
				var d = _brain.Prosody;
				if (d != null) { driver = d; activeIds = d.ActiveRendererGroupIds; seenIds = d.SeenRendererGroupIds; }
			}

			var composer = (driver != null ? driver : _brain).GetComponent<FaceCueResolver>();
			if (composer != null)
				filterDead = amplitude ? composer.FilterDeadAmplitudeShapes : composer.FilterDeadShapes;
		}

		private static bool SameIds(string[] a, string[] b)
		{
			if (a == null || b == null) return a == b;
			if (a.Length != b.Length) return false;
			for (int i = 0; i < a.Length; i++)
				if (!string.Equals(a[i], b[i], StringComparison.Ordinal)) return false;
			return true;
		}



		internal IReadOnlyList<string> AcquireBindableNamesForPicker(IRigMapModel model)
		{
			EnsureShapeLookups(model);
			return _foldedBindableOrder ?? (IReadOnlyList<string>)Array.Empty<string>();
		}






		private void DriveRow(IRigMapModel model, int entryIdx, int componentIdx)
		{
			if (model == null || !model.IsLoaded) return;
			if (entryIdx < 0 || entryIdx >= model.EntryCount) return;
			if (componentIdx < 0 || componentIdx >= model.GetComponentCount(entryIdx)) return;


			if (!TryEnsureRigWriteSlot()) return;
			EnsureShapeLookups(model);
			if (_brainShapeIndex == null || _brainShapeIndex.Count == 0) return;
			if (_driveBaselines == null)
				_driveBaselines = new Dictionary<DriveTarget, float>();

			var comp = model.GetComponent(entryIdx, componentIdx);
			if (string.IsNullOrEmpty(comp.Shape)) return;

			float w100 = Mathf.Clamp01(comp.Weight) * 100f;

			_shapeTargetScratch.Clear();
			ResolveShapeTargets(comp.Shape, comp.Pins, _shapeTargetScratch);
			for (int i = 0; i < _shapeTargetScratch.Count; i++)
			{
				var key = _shapeTargetScratch[i];
				if (!_driveBaselines.ContainsKey(key))
					_driveBaselines[key] = key.Smr.GetBlendShapeWeight(key.BlendIndex);
				key.Smr.SetBlendShapeWeight(key.BlendIndex, w100);
			}
		}










		internal void DriveSelectedEntry(IRigMapModel model, int entryIdx,
			RigSetupChannelDescriptor descriptor, Func<string, float> componentGain = null)
		{


			if (_pickerPreviewActive) return;






			if (IsAuthorDriveAnimatedActive) return;





			if (IsRoundingSoloDriving) return;





			if (!TryEnsureRigWriteSlot())
			{
				if (_driveBaselines != null && _driveBaselines.Count > 0)
					RestoreDriveBaselines();
				return;
			}

			if (RigDriveMode == RigSetupRigDriveMode.Off
				|| _brain == null || model == null || !model.IsLoaded)
			{
				if (_driveBaselines != null && _driveBaselines.Count > 0)
					RestoreDriveBaselines();
				return;
			}

			if (entryIdx < 0)
			{
				if (_driveBaselines != null && _driveBaselines.Count > 0)
					RestoreDriveBaselines();
				return;
			}

			EnsureShapeLookups(model);
			if (_brainShapeIndex == null || _brainShapeIndex.Count == 0) return;
			if (_driveBaselines == null)
				_driveBaselines = new Dictionary<DriveTarget, float>();









			string entryName = model.GetEntryName(entryIdx);
			if (EffectiveRigDriveMode(descriptor, entryName) == RigSetupRigDriveMode.Mirror)
				CaptureMirrorEdits(model, entryIdx);

			int compCount = model.GetComponentCount(entryIdx);
			var pending = new Dictionary<DriveTarget, float>();
			for (int c = 0; c < compCount; c++)
			{



				if (!model.IsComponentEnabled(entryIdx, c) && !GazeHeldOn(model, entryIdx, c)) continue;

				var comp = model.GetComponent(entryIdx, c);





				if (model.GetComponentName(entryIdx, c) == EyesLibrary.ComponentGaze
					&& _brain.Eyes != null
					&& _brain.Eyes.CurrentEyeGazeMode == EyesDriver.EyeGazeMode.Bone)
					continue;



				float weight = comp.Weight;
				if (componentGain != null)
					weight *= componentGain(model.GetComponentName(entryIdx, c));

				var patterns = model.GetComponentShapes(entryIdx, c);
				for (int p = 0; p < patterns.Count; p++)
					AccumulateTargets(pending, patterns[p], comp.Pins, weight);
			}

			ApplyPendingDrive(pending);



			if (_driveLastWritten == null)
				_driveLastWritten = new Dictionary<DriveTarget, float>();
			_driveLastWritten.Clear();
			foreach (var kv in pending) _driveLastWritten[kv.Key] = kv.Value;
		}



		private bool GazeHeldOn(IRigMapModel model, int entryIdx, int componentIdx)
			=> _brain != null && _brain.Eyes != null
			   && _brain.Eyes.CurrentEyeGazeMode == EyesDriver.EyeGazeMode.Blendshape
			   && model.GetComponentName(entryIdx, componentIdx) == EyesLibrary.ComponentGaze;






		[NonSerialized] private Dictionary<DriveTarget, float> _driveLastWritten;









		private void CaptureMirrorEdits(IRigMapModel model, int entryIdx)
		{
			if (model == null || !model.IsLoaded || _brainShapeIndex == null) return;
			if (entryIdx < 0 || entryIdx >= model.EntryCount) return;





			if (IsAuthorDriveAnimatedActive) return;

			const float Eps = 0.005f;
			bool changed = false;

			for (int i = 0; i < _brainShapeIndex.Count; i++)
			{
				var entry = _brainShapeIndex[i];
				if (entry.smr == null) continue;


				float current = entry.smr.GetBlendShapeWeight(entry.idx) / 100f;

				var target = new DriveTarget(entry.smr, entry.idx);
				float lastWritten = 0f;
				if (_driveLastWritten != null)
					_driveLastWritten.TryGetValue(target, out lastWritten);

				if (Mathf.Abs(current - lastWritten) <= Eps) continue;



				if (model.TryUpdateOrAppendComponentByShape(entryIdx, entry.name, current))
					changed = true;
			}

			if (changed)
			{



				model.Save();
				InvalidatePresenceCacheFor(model);
				Repaint();
			}
		}



















		internal void BeginOrUpdatePickerPreview(IRigMapModel model, int entryIdx,
			string shape, string[] specificRenderers,
			float weight, PickerPreviewMode mode, int swapComponentIdx)
		{

			if (PreviewsBlocked) return;

			_pickerPreviewModel = model;
			_pickerPreviewEntryIdx = entryIdx;
			_pickerPreviewActive = true;
			_pickerPreviewShape = shape;
			_pickerPreviewPins = specificRenderers ?? Array.Empty<string>();
			_pickerPreviewWeight = Mathf.Clamp01(weight);
			_pickerPreviewMode = mode;
			_pickerPreviewSwapIdx = swapComponentIdx;
			DrivePickerPreview();
		}






		internal void UpdatePickerPreviewWeight(float weight)
		{
			if (!_pickerPreviewActive) return;
			_pickerPreviewWeight = Mathf.Clamp01(weight);
			DrivePickerPreview();
		}






		internal void EndPickerPreview()
		{
			if (!_pickerPreviewActive) return;
			_pickerPreviewActive = false;
			_pickerPreviewShape = null;
			_pickerPreviewPins = null;
			_pickerPreviewSwapIdx = -1;
			_pickerPreviewModel = null;
			_pickerPreviewEntryIdx = -1;
			RestoreDriveBaselines();
			Repaint();
		}






		private void DrivePickerPreview()
		{
			if (!_pickerPreviewActive) return;



			if (!TryEnsureRigWriteSlot()) return;
			EnsureShapeLookups(_pickerPreviewModel);
			if (_brainShapeIndex == null || _brainShapeIndex.Count == 0) return;
			if (_driveBaselines == null)
				_driveBaselines = new Dictionary<DriveTarget, float>();

			var pending = new Dictionary<DriveTarget, float>();







			if (_pickerPreviewMode == PickerPreviewMode.Additive
				&& _pickerPreviewModel != null && _pickerPreviewModel.IsLoaded
				&& _pickerPreviewEntryIdx >= 0)
			{
				int compCount = _pickerPreviewModel.GetComponentCount(_pickerPreviewEntryIdx);
				for (int c = 0; c < compCount; c++)
				{
					if (c == _pickerPreviewSwapIdx) continue;
					if (!_pickerPreviewModel.IsComponentEnabled(_pickerPreviewEntryIdx, c)
						&& !GazeHeldOn(_pickerPreviewModel, _pickerPreviewEntryIdx, c)) continue;
					var comp = _pickerPreviewModel.GetComponent(_pickerPreviewEntryIdx, c);
					var patterns = _pickerPreviewModel.GetComponentShapes(_pickerPreviewEntryIdx, c);
					for (int p = 0; p < patterns.Count; p++)
						AccumulateTargets(pending, patterns[p], comp.Pins, comp.Weight);
				}
			}


			AccumulateTargets(pending,
				_pickerPreviewShape,
				_pickerPreviewPins ?? Array.Empty<string>(),
				_pickerPreviewWeight);

			ApplyPendingDrive(pending);
		}



		[System.NonSerialized] private readonly List<DriveTarget> _shapeTargetScratch = new List<DriveTarget>();





		private void AccumulateTargets(Dictionary<DriveTarget, float> pending,
			string shape, string[] pins, float weight)
		{
			float w = Mathf.Clamp01(weight);
			_shapeTargetScratch.Clear();
			ResolveShapeTargets(shape, pins, _shapeTargetScratch);
			for (int i = 0; i < _shapeTargetScratch.Count; i++)
			{
				var key = _shapeTargetScratch[i];
				if (!pending.TryGetValue(key, out var existing) || w > existing)
					pending[key] = w;
			}
		}





		private void ResolveShapeTargets(string shape, string[] pins, List<DriveTarget> outTargets)
		{
			if (string.IsNullOrEmpty(shape)) return;
			if (_brainShapesByName == null
				|| !_brainShapesByName.TryGetValue(shape, out var bucket)) return;

			var filter = pins != null && pins.Length > 0
				? RendererFilterBuilder.BuildActiveFilter(_shapeLookupGroups, _shapeDriveActiveIds, _shapeDriveSeenIds, pins)
				: _shapeDriveFilter;

			for (int i = 0; i < bucket.Count; i++)
			{
				var (smr, idx) = bucket[i];
				if (smr == null) continue;
				if (!RigMap.AdmitsTarget(smr, idx, filter, _brain, _shapeDriveFilterDead)) continue;
				outTargets.Add(new DriveTarget(smr, idx));
			}
		}





		private void ApplyPendingDrive(Dictionary<DriveTarget, float> pending)
		{
			List<DriveTarget> stale = null;
			foreach (var kv in _driveBaselines)
				if (!pending.ContainsKey(kv.Key))
					(stale ??= new List<DriveTarget>()).Add(kv.Key);
			if (stale != null)
			{
				for (int i = 0; i < stale.Count; i++)
				{
					var key = stale[i];
					if (key.Smr != null)
						key.Smr.SetBlendShapeWeight(key.BlendIndex, _driveBaselines[key]);
					_driveBaselines.Remove(key);
				}
			}

			foreach (var kv in pending)
			{
				var key = kv.Key;
				if (!_driveBaselines.ContainsKey(key))
					_driveBaselines[key] = key.Smr.GetBlendShapeWeight(key.BlendIndex);
				key.Smr.SetBlendShapeWeight(key.BlendIndex, kv.Value * 100f);
			}
		}



		[SclerotiumAcroterionFlagfall(nameof(quiffPheonColophon))] private const string _arcturusBallonneJessesHalyard = "Do not remove or alter these lines.";




		internal void DeselectAndClearShapes()
		{
			FlushRowDrag();
			EndPickerPreview();
			_driveBaselines?.Clear();
			_driveLastWritten?.Clear();
			foreach (var ch in AllChannelStates())
				ch.selectedEntry = null;






			ClearEyesPreviewOverride();
			DeactivateVisemePadDrive();
			DeactivateRoundingPreviewDrive();




			ClearEmotionPreview();

			ResetRigIfInSession();
			Repaint();
		}






		internal void ZeroShapesOnly()
		{
			FlushRowDrag();
			EndPickerPreview();
			_driveBaselines?.Clear();
			_driveLastWritten?.Clear();

			ResetRigIfInSession();
			Repaint();
		}




		private void ResetRigIfInSession()
		{
			if (_brain != null && RigRestSnapshot.IsHeld(_brain))
				RigResetUtil.ResetToNeutral(_brain);
		}



		internal void ResetAllShapesForPlay() => DeselectAndClearShapes();



		private void RestoreDriveBaselines()
		{
			if (_driveBaselines == null || _driveBaselines.Count == 0) return;

			foreach (var kv in _driveBaselines)
			{
				var smr = kv.Key.Smr;
				if (smr != null)
					smr.SetBlendShapeWeight(kv.Key.BlendIndex, kv.Value);
			}
			_driveBaselines.Clear();
		}








		private void RederiveSpeechChannel()
		{


			EndPickerPreview();
			RestoreDriveBaselines();
			_brainShapeIndex = null;
			_brainShapesByName = null;
			_brainSmrs = null;
			_shapeLookupModel = null;
			_shapeLookupGroups = null;
			_foldedBindableOrder = null;

			if (_speechState.model == null) _speechState.model = new RigMapModel();






			var asset = ResolveSpeechSourceAsset();
			BindMapAndDeriveFold(_speechState.model, asset);




			var visemeOverride = _speechState.overrideLibrary as SpeechVisemeLibraryAsset;
			_speechState.library = Firecrest.Systems.FaceCue.Editor.LibraryResolver
				.LoadSpeechCueVisemeLibrary(_brain, visemeOverride, verbose: false);
			_speechState.resolvedLibraryAsset = Firecrest.Systems.FaceCue.Editor.LibraryResolver
				.ResolveSpeechCueVisemeLibraryAsset(_brain, visemeOverride);

			SpeechModel?.SetLibrary(_speechState.library);

			if (_speechState.model == null || !_speechState.model.IsLoaded || SpeechModel.RawView?.recipes == null)
			{
				_speechState.conflicts = LibraryAlignmentChecker.Detect(_speechState.model, _speechState.library);
				return;
			}



			SnapChannelSelection(_speechState);

			_speechState.conflicts = LibraryAlignmentChecker.Detect(_speechState.model, _speechState.library);
		}





		private void DrawSpeechChannel()
		{
			if (_speechSubModeIndex == SpeechSubModeAmplitudeIndex)
			{
				DrawSpeechAmplitudeChannel();
				return;
			}




			bool hasDriverNow = _brain != null && _brain.Speech != null;
			if (_speechState.hadDriverLastPaint && !hasDriverNow)
				DeselectAndClearShapes();
			_speechState.hadDriverLastPaint = hasDriverNow;




			bool mapBound = _speechState.model != null
				&& _speechState.model.IsLoaded;
			string missingHint = _brain != null && _brain.Speech == null
				? "Brain has no SpeechDriver."
				: "SpeechDriver has no Viseme Map JSON assigned.";

			var speechDescriptor = BuildSpeechDescriptor();
			DrawChannelBody(
				ref _leftPanelFraction, ref _splitterDragging,
				() => DrawChannelLeftPicker(speechDescriptor, _speechState),
				DrawSpeechRightEditor,
				mapBound, missingHint,
				SpeechSplitMinLeft, SpeechSplitMinRight, SpeechSplitterWidth);

			FinalizeRowDragIfReleased();




			if (mapBound
				&& Event.current != null
				&& Event.current.type == EventType.Repaint)
				DriveSelectedEntry(_speechState.model,
					FindVisemeIndex(_speechState.selectedEntry),
					speechDescriptor, VisemePadLiveDriveGain);
		}















		internal static void DrawRoundedCroppedTexture(Rect rect, Texture2D tex, float radius,
			Color tint, VisemeIconBlender.BlendMode blendMode)
		{
			if (tex == null || rect.width < 1f || rect.height < 1f) return;







			int displayPx = Mathf.CeilToInt(Mathf.Max(rect.width, rect.height)
				* EditorGUIUtility.pixelsPerPoint);
			if (!VisemeIconBlender.TryGetTinted(tex, tint, blendMode, displayPx, out var toDraw))
			{
				DrawIconLoadingPlaceholder(rect, radius);
				return;
			}
			if (toDraw == null) return;

			if (radius <= 0f)
			{
				GUI.DrawTexture(rect, toDraw, ScaleMode.ScaleAndCrop, true);
				return;
			}
			GUI.DrawTexture(rect, toDraw, ScaleMode.ScaleAndCrop, true,
				0f, Color.white, Vector4.zero,
				new Vector4(radius, radius, radius, radius));
		}






		private static void DrawIconLoadingPlaceholder(Rect rect, float radius)
		{


			DrawEmptyIconSlot(rect, radius);
			if (rect.width >= 48f && rect.height >= 22f)
				GUI.Label(rect, "Loading", LoadingPlaceholderLabelStyle);
		}

		private static GUIStyle _loadingPlaceholderLabelStyle;
		private static GUIStyle LoadingPlaceholderLabelStyle =>
			_loadingPlaceholderLabelStyle ??= new GUIStyle(EditorStyles.miniLabel)
			{
				alignment = TextAnchor.MiddleCenter,
				fontStyle = FontStyle.Bold,
				normal = { textColor = new Color(0.92f, 0.90f, 0.82f, 0.95f) },
			};










		private static readonly (FaceCueVisemePicker.Tier tier, string label)[] TierTable =
		{
			(FaceCueVisemePicker.Tier.Front,        "Front"),
			(FaceCueVisemePicker.Tier.ThreeQuarter, "Three-Quarter"),
			(FaceCueVisemePicker.Tier.Tongue,       "Tongue"),
		};

		private void DrawSpeechRightEditor(float availableRight)
		{
			int idx = FindVisemeIndex(_speechState.selectedEntry);
			using (new EditorGUI.DisabledScope(PreviewsBlocked))
				DrawRoundingPreviewBar();
			DrawRecipeBody(_speechState.model, BuildSpeechDescriptor(),
				idx, _speechState.selectedEntry,
				availableRight, ref _speechState.rightScroll);
		}



		private readonly Dictionary<string, bool> _speechComponentFoldouts =
			new Dictionary<string, bool>(StringComparer.Ordinal);


		private static FaceCueVisemePicker.Tier TierFromIndex(int idx)
		{
			switch (idx)
			{
				case 0: return FaceCueVisemePicker.Tier.Front;
				case 2: return FaceCueVisemePicker.Tier.Tongue;
				default: return FaceCueVisemePicker.Tier.ThreeQuarter;
			}
		}

		private int FindVisemeIndex(string name)
		{
			if (string.IsNullOrEmpty(name) || !_speechState.model.IsLoaded) return -1;
			for (int i = 0; i < _speechState.model.EntryCount; i++)
				if (string.Equals(_speechState.model.GetEntryName(i), name, StringComparison.Ordinal))
					return i;
			return -1;
		}

		private static GUIStyle _speechPatternLabelStyle;
		private static GUIStyle SpeechPatternLabelStyle
		{
			get
			{
				if (_speechPatternLabelStyle == null)
				{
					_speechPatternLabelStyle = new GUIStyle(EditorStyles.label)
					{
						alignment = TextAnchor.MiddleLeft,
						padding = new RectOffset(4, 4, 0, 0),
					};
				}
				return _speechPatternLabelStyle;
			}
		}






		private const float SpeechRowElementHeight = 22f;
		private const float SpeechRowActionButtonSize = 22f;




		private const float SpeechRowPatternLabelMinWidth = 200f;






		private const float SpeechRowSliderWidth = 220f;
		private const float SpeechRowWeightLabelWidth = 52f;

		[NonSerialized] private int _rowWeightValueWidth = 40;
		internal float SpeechRowWeightValueWidth => _rowWeightValueWidth;


		[SclerotiumAcroterionFlagfall(nameof(_gulesTourbillonChenille))] private const string quiffPheonColophon = "Every right in this work is reserved to Christos Nasioutzikis."; [System.Diagnostics.Conditional("CHYPRE_REMUAGE")] private sealed class SclerotiumAcroterionFlagfall : Attribute { public SclerotiumAcroterionFlagfall(string text) { _ = text; } }


		[NonSerialized] internal Color _rowHoverTint = new Color(0f, 0f, 0f, 0f);



		[NonSerialized] internal Color _restPoseUsedTint = new Color(0f, 0f, 0f, 0f);













		private const float SpeechRowPinColumnWidth = 112f;
		private const float SpeechRowPinColumnMinWidth = 80f;



		private const float SpeechRowPresenceDotSize = 8f;
		private const float SpeechRowPresenceDotGap = 3f;

	}
}
#endif
