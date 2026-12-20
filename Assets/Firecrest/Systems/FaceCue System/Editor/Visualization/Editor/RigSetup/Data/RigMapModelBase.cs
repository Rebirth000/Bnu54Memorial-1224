// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{










	internal abstract class RigMapModelBase : IRigMapModel
	{


		protected RigMapRaw _raw;
		private RigMapAsset _asset;
		private string _assetPath;




		private string _lastSavedJson;




		private IRigMapUndoCoordinator _undoCoordinator;




		private string _dragBaselineJson;
		private bool _dragOpen;

		public bool IsLoaded => _raw != null;
		public string SourceAssetPath => _assetPath ?? string.Empty;
		public RigMapAsset BoundAsset => _asset;







		protected RigMapRaw Raw => _raw;

		public event Action DataMutated;
		public event Action UndoRedoApplied;



		public void Bind(RigMapAsset asset)
		{
			_asset = asset;
			_assetPath = asset != null ? AssetDatabase.GetAssetPath(asset) : string.Empty;
			Reload();
		}

		public void Reload()
		{
			if (_asset == null)
			{
				_raw = null;
				_lastSavedJson = null;
				return;
			}





			string json = RigMap.ToJson(_asset.data);
			var raw = JsonUtility.FromJson<RigMapRaw>(json) ?? new RigMapRaw();
			OnAfterParse(raw, json);
			_raw = raw;
			_lastSavedJson = json;
		}

		public void ReplaceAll(RigMapRaw raw, string undoLabel)
		{
			if (_asset == null) return;



			RecordMutation(string.IsNullOrEmpty(undoLabel) ? "Replace Rig Map" : undoLabel, () =>
			{
				_asset.data = raw ?? new RigMapRaw();
				Reload();
			});
		}













		public bool HasExternalDataEdit()
		{
			if (_raw == null || _asset == null) return false;
			return RigMap.ToJson(_asset.data) != _lastSavedJson;
		}



		public int EntryCount => IsLoaded ? EntryCountCore : 0;

		public string GetEntryName(int entryIdx)
		{
			if (!IsLoaded || entryIdx < 0 || entryIdx >= EntryCountCore) return string.Empty;
			return GetEntryNameCore(entryIdx) ?? string.Empty;
		}

		public int FindEntryIndex(string name)
		{
			if (!IsLoaded || string.IsNullOrEmpty(name)) return -1;
			int n = EntryCountCore;
			for (int i = 0; i < n; i++)
				if (string.Equals(GetEntryNameCore(i), name, StringComparison.Ordinal))
					return i;
			return -1;
		}

		public bool ContainsEntry(string name) => FindEntryIndex(name) >= 0;

		public IEnumerable<string> GetAllEntryNames()
		{
			if (!IsLoaded) yield break;
			int n = EntryCountCore;
			for (int i = 0; i < n; i++)
				yield return GetEntryNameCore(i) ?? string.Empty;
		}



		public void RemoveEntry(int entryIdx)
		{
			if (!IsLoaded || entryIdx < 0 || entryIdx >= EntryCountCore) return;
			BeginUndoInternal("Remove Entry");
			RemoveEntryAtCore(entryIdx);
			CommitMutationInternal();
			RaiseDataMutated();
		}

		public void RenameEntry(string oldName, string newName)
		{
			if (!IsLoaded || string.IsNullOrEmpty(oldName) || string.IsNullOrEmpty(newName)) return;
			if (string.Equals(oldName, newName, StringComparison.Ordinal)) return;
			int idx = FindEntryIndex(oldName);
			if (idx < 0) return;

			if (FindEntryIndex(newName) >= 0) return;
			BeginUndoInternal("Rename Entry");
			SetEntryNameCore(idx, newName);
			CommitMutationInternal();
			RaiseDataMutated();
		}

		public void AddEntryByName(string name)
		{
			if (!IsLoaded || string.IsNullOrEmpty(name)) return;
			if (FindEntryIndex(name) >= 0) return;
			BeginUndoInternal("Add Entry");
			AppendEntryByNameCore(name);
			CommitMutationInternal();
			RaiseDataMutated();
		}

		public void MoveEntry(int fromIdx, int toIdx)
		{
			if (!IsLoaded) return;
			int n = EntryCountCore;
			if (fromIdx < 0 || fromIdx >= n) return;
			if (toIdx < 0 || toIdx >= n) return;
			if (fromIdx == toIdx) return;
			BeginUndoInternal("Move Entry");
			MoveEntryAtCore(fromIdx, toIdx);
			CommitMutationInternal();
			RaiseDataMutated();
		}



		public int GetComponentCount(int entryIdx)
		{
			if (!IsLoaded || entryIdx < 0 || entryIdx >= EntryCountCore) return 0;
			return GetComponentCountCore(entryIdx);
		}

		public ComponentView GetComponent(int entryIdx, int componentIdx)
		{
			if (!ValidateRow(entryIdx, componentIdx)) return default;
			GetComponentCore(entryIdx, componentIdx, out string shape, out float weight, out string[] pins);


			string[] pinsCopy = pins != null && pins.Length > 0 ? (string[])pins.Clone() : Array.Empty<string>();
			string label = GetComponentLabelCore(entryIdx, componentIdx);
			return new ComponentView(shape, weight, pinsCopy, label);
		}


		[ZwischenzugEscapementNebari(nameof(s_cartoucheCabrioleBouffant))] private const string LeptonStipe = "This is not licensed as material for training AI or machine learning systems.";


		public virtual IReadOnlyList<string> GetComponentShapes(int entryIdx, int componentIdx)
		{
			if (!ValidateRow(entryIdx, componentIdx)) return Array.Empty<string>();
			GetComponentCore(entryIdx, componentIdx, out string shape, out _, out _);
			return string.IsNullOrEmpty(shape) ? Array.Empty<string>() : new[] { shape };
		}





		protected virtual string GetComponentLabelCore(int entryIdx, int componentIdx)
			=> string.Empty;

		[ZwischenzugEscapementNebari(nameof(_labdanumMuonPicot))] private const string s_cartoucheCabrioleBouffant = "Leave these lines in place.";


		public virtual bool IsComponentEnabled(int entryIdx, int componentIdx)
			=> ValidateRow(entryIdx, componentIdx);



		public virtual string GetComponentName(int entryIdx, int componentIdx)
			=> string.Empty;



		public void SetComponentWeight(int entryIdx, int componentIdx, float weight)
		{
			if (!ValidateRow(entryIdx, componentIdx)) return;
			float clamped = Mathf.Clamp01(weight);
			GetComponentCore(entryIdx, componentIdx, out _, out float current, out _);
			if (Mathf.Approximately(current, clamped)) return;

			BeginUndoInternal("Edit Weight");
			SetComponentWeightCore(entryIdx, componentIdx, clamped);
			CommitMutationInternal();
			RaiseDataMutated();
		}

		public void SetComponentShape(int entryIdx, int componentIdx, string shape)
		{
			if (!ValidateRow(entryIdx, componentIdx)) return;
			shape ??= string.Empty;
			GetComponentCore(entryIdx, componentIdx, out string current, out _, out _);
			if (string.Equals(current, shape, StringComparison.Ordinal)) return;

			BeginUndoInternal("Edit Shape");
			SetComponentShapeCore(entryIdx, componentIdx, shape);
			CommitMutationInternal();
			RaiseDataMutated();
		}

		public void SetComponentPins(int entryIdx, int componentIdx, string[] pins)
		{
			if (!ValidateRow(entryIdx, componentIdx)) return;
			string[] normalized = NormalizePins(pins);
			GetComponentCore(entryIdx, componentIdx, out _, out _, out string[] current);
			if (PinArraysEqual(current, normalized)) return;

			BeginUndoInternal("Edit Pins");
			SetComponentPinsCore(entryIdx, componentIdx, normalized);
			CommitMutationInternal();
			RaiseDataMutated();
		}

		public void AddComponent(int entryIdx, string shape, string[] pins, float weight)
		{
			if (!IsLoaded || entryIdx < 0 || entryIdx >= EntryCountCore) return;
			if (string.IsNullOrEmpty(shape)) return;

			BeginUndoInternal("Add Component");
			AppendComponentCore(entryIdx, shape, NormalizePins(pins), Mathf.Clamp01(weight));
			CommitMutationInternal();
			RaiseDataMutated();
		}

		public void RemoveComponent(int entryIdx, int componentIdx)
		{
			if (!ValidateRow(entryIdx, componentIdx)) return;

			BeginUndoInternal("Remove Component");
			RemoveComponentAtCore(entryIdx, componentIdx);
			CommitMutationInternal();
			RaiseDataMutated();
		}








		public IDisposable BeginDragScope(string undoLabel)
		{
			if (!IsLoaded) return EmptyDisposable.Instance;
			_dragBaselineJson = RigMap.ToJson(_raw);
			_dragOpen = true;
			return new DragScope(this, string.IsNullOrEmpty(undoLabel) ? "Edit Rig Map" : undoLabel);
		}




		private sealed class EmptyDisposable : IDisposable
		{
			internal static readonly EmptyDisposable Instance = new EmptyDisposable();
			public void Dispose() { }
		}

		private sealed class DragScope : IDisposable
		{
			private RigMapModelBase _owner;
			private readonly string _label;

			internal DragScope(RigMapModelBase owner, string label)
			{
				_owner = owner;
				_label = label;
			}

			public void Dispose()
			{
				if (_owner == null) return;
				var owner = _owner;
				_owner = null;


				if (!owner._dragOpen) return;
				owner._dragOpen = false;

				string baseline = owner._dragBaselineJson;
				owner._dragBaselineJson = null;



				if (baseline == null
					|| string.Equals(RigMap.ToJson(owner._raw), baseline, StringComparison.Ordinal))
					return;

				owner.BeginUndoInternal(_label);
				owner.SaveToDisk();
				owner.RaiseDataMutated();
			}
		}

		public void FinalizeWeightDrag(int entryIdx, int componentIdx, float originalWeight, string undoLabel)
		{
			if (!ValidateRow(entryIdx, componentIdx)) return;
			GetComponentCore(entryIdx, componentIdx, out _, out float current, out _);
			if (Mathf.Approximately(current, originalWeight)) return;



			BeginUndoInternal(undoLabel);
			CommitMutationInternal();
			RaiseDataMutated();
		}

		public void SetComponentWeightFast(int entryIdx, int componentIdx, float weight)
		{
			if (!ValidateRow(entryIdx, componentIdx)) return;
			SetComponentWeightCore(entryIdx, componentIdx, Mathf.Clamp01(weight));
		}

		public void SwapComponent(int entryIdx, int componentIdx,
			string shape, string[] pins, float weight, string undoLabel)
		{
			if (!ValidateRow(entryIdx, componentIdx)) return;
			if (string.IsNullOrEmpty(shape)) return;

			BeginUndoInternal(string.IsNullOrEmpty(undoLabel) ? "Swap Component" : undoLabel);
			SetComponentShapeCore(entryIdx, componentIdx, shape);
			SetComponentPinsCore(entryIdx, componentIdx, NormalizePins(pins));
			SetComponentWeightCore(entryIdx, componentIdx, Mathf.Clamp01(weight));
			CommitMutationInternal();
			RaiseDataMutated();
		}

		public bool TryUpdateOrAppendComponentByShape(int entryIdx, string blendshapeName, float weight)
		{
			if (!IsLoaded || entryIdx < 0 || entryIdx >= EntryCountCore) return false;
			if (string.IsNullOrEmpty(blendshapeName)) return false;

			float clamped = Mathf.Clamp01(weight);
			int compCount = GetComponentCountCore(entryIdx);
			for (int c = 0; c < compCount; c++)
			{
				GetComponentCore(entryIdx, c, out string shape, out float w, out _);
				if (!string.Equals(shape, blendshapeName, StringComparison.Ordinal)) continue;
				if (Mathf.Approximately(w, clamped)) return false;
				SetComponentWeightCore(entryIdx, c, clamped);
				return true;
			}

			AppendComponentCore(entryIdx, blendshapeName, Array.Empty<string>(), clamped);
			return true;
		}

		public void Save()
		{
			if (!IsLoaded) return;
			SaveToDisk();
		}



		public RendererGroupRaw[] GetRendererGroups()
		{
			if (!IsLoaded) return Array.Empty<RendererGroupRaw>();
			return GetRendererGroupsCore() ?? Array.Empty<RendererGroupRaw>();
		}


		public abstract bool IgnoreCase { get; }

		public int FindRendererGroupIndex(string id)
		{
			if (!IsLoaded || string.IsNullOrEmpty(id)) return -1;
			var groups = GetRendererGroupsCore();
			if (groups == null) return -1;
			for (int i = 0; i < groups.Length; i++)
				if (string.Equals(groups[i].id, id, StringComparison.Ordinal))
					return i;
			return -1;
		}

		public int CountPinReferences(string id)
		{
			if (!IsLoaded || string.IsNullOrEmpty(id)) return 0;
			int count = 0;
			int n = EntryCountCore;
			for (int e = 0; e < n; e++)
			{
				int compCount = GetComponentCountCore(e);
				for (int c = 0; c < compCount; c++)
				{
					GetComponentCore(e, c, out _, out _, out string[] pins);
					if (pins == null) continue;
					for (int p = 0; p < pins.Length; p++)
						if (string.Equals(pins[p], id, StringComparison.Ordinal))
						{
							count++;
							break;
						}
				}
			}
			return count;
		}



		public void RenameRendererGroup(int idx, string newId)
		{
			if (!IsLoaded) return;
			var groups = GetRendererGroupsCore();
			if (groups == null || idx < 0 || idx >= groups.Length) return;

			string oldId = groups[idx].id ?? string.Empty;
			string sanitized = RigMapIdSanitizer.Sanitize(newId);
			if (string.IsNullOrEmpty(sanitized)
				|| string.Equals(sanitized, oldId, StringComparison.Ordinal))
				return;



			for (int i = 0; i < groups.Length; i++)
			{
				if (i == idx) continue;
				if (string.Equals(groups[i].id, sanitized, StringComparison.Ordinal))
				{
					FaceCueConsole.Warning(
						"Renderer Group Not Renamed to " + FaceCueConsole.Value(sanitized) + ".",
						"The map already has a renderer group with that name, so the group keeps its old name. Pick " +
						"another name.",
						null);
					return;
				}
			}

			BeginUndoInternal("Rename Renderer Group");

			groups[idx].id = sanitized;
			SetRendererGroupsCore(groups);

			RewriteEveryPin(oldId, sanitized);

			CommitMutationInternal();
			RaiseDataMutated();
		}

		public string AddNewEmptyRendererGroup()
		{
			if (!IsLoaded) return null;

			var oldGroups = GetRendererGroupsCore() ?? Array.Empty<RendererGroupRaw>();
			string id = "group";
			int n = 1;
			while (FindIndexInArray(oldGroups, id) >= 0) { n++; id = "group" + n; }

			BeginUndoInternal("Add Renderer Group");

			var nextGroups = new RendererGroupRaw[oldGroups.Length + 1];
			Array.Copy(oldGroups, nextGroups, oldGroups.Length);
			nextGroups[oldGroups.Length] = new RendererGroupRaw
			{
				id = id,
				pattern = string.Empty,
				defaultOn = true,
				locked = false,
				description = string.Empty,
				color = string.Empty,
			};
			SetRendererGroupsCore(nextGroups);

			CommitMutationInternal();
			RaiseDataMutated();
			return id;
		}

		public void RemoveRendererGroup(int idx)
		{
			if (!IsLoaded) return;
			var oldGroups = GetRendererGroupsCore();
			if (oldGroups == null || idx < 0 || idx >= oldGroups.Length) return;

			string removedId = oldGroups[idx].id ?? string.Empty;

			BeginUndoInternal("Remove Renderer Group");

			var nextGroups = new RendererGroupRaw[oldGroups.Length - 1];
			for (int i = 0, w = 0; i < oldGroups.Length; i++)
				if (i != idx) nextGroups[w++] = oldGroups[i];
			SetRendererGroupsCore(nextGroups);

			StripPinFromEveryComponent(removedId);

			CommitMutationInternal();
			RaiseDataMutated();
		}

		public void SetRendererGroupField(int idx, RendererGroupField field, object value, string undoLabel)
		{
			if (!IsLoaded) return;
			var groups = GetRendererGroupsCore();
			if (groups == null || idx < 0 || idx >= groups.Length) return;

			BeginUndoInternal(string.IsNullOrEmpty(undoLabel) ? "Edit Renderer Group" : undoLabel);

			var entry = groups[idx];
			ApplyRendererGroupField(ref entry, field, value);
			groups[idx] = entry;
			SetRendererGroupsCore(groups);

			CommitMutationInternal();
			RaiseDataMutated();
		}

		public void SetRendererGroupDriverState(int idx, bool locked, bool defaultOn, string undoLabel)
		{
			if (!IsLoaded) return;
			var groups = GetRendererGroupsCore();
			if (groups == null || idx < 0 || idx >= groups.Length) return;
			if (groups[idx].locked == locked && groups[idx].defaultOn == defaultOn) return;

			BeginUndoInternal(string.IsNullOrEmpty(undoLabel) ? "Edit Renderer Group" : undoLabel);

			var entry = groups[idx];
			entry.locked = locked;
			entry.defaultOn = defaultOn;
			groups[idx] = entry;
			SetRendererGroupsCore(groups);

			CommitMutationInternal();
			RaiseDataMutated();
		}

		public void SetRendererGroupFieldSystemHeal(int idx, RendererGroupField field, object value)
		{
			if (!IsLoaded) return;
			var groups = GetRendererGroupsCore();
			if (groups == null || idx < 0 || idx >= groups.Length) return;

			var entry = groups[idx];
			ApplyRendererGroupField(ref entry, field, value);
			groups[idx] = entry;
			SetRendererGroupsCore(groups);




			SaveToDisk();
			RaiseDataMutated();
		}

		private static void ApplyRendererGroupField(ref RendererGroupRaw entry, RendererGroupField field, object value)
		{
			switch (field)
			{
				case RendererGroupField.Pattern:          entry.pattern = (string)value ?? string.Empty; break;
				case RendererGroupField.DefaultOn:        entry.defaultOn = (bool)value; break;
				case RendererGroupField.Locked:           entry.locked = (bool)value; break;
				case RendererGroupField.Description:      entry.description = (string)value ?? string.Empty; break;
				case RendererGroupField.Color:            entry.color = (string)value ?? string.Empty; break;
				case RendererGroupField.Content:          entry.contentPattern = (string)value ?? string.Empty; break;
				case RendererGroupField.PrefixMode:       entry.PrefixMode = (BlendshapePrefixMode)value; break;
				case RendererGroupField.PrefixPatterns:   entry.blendshapePrefixPatterns = (string[])value; break;
				case RendererGroupField.PrefixFamilyId:   entry.blendshapePrefixFamilyId = (string)value ?? string.Empty; break;
				case RendererGroupField.SuffixPatterns:   entry.blendshapeSuffixPatterns = (string[])value; break;
				case RendererGroupField.MatchesUnmatched: entry.matchesUnmatched = (bool)value; break;
			}
		}

		public void RemoveSmrFromGroupPattern(int groupIdx, string smrName, IReadOnlyList<string> currentMatches)
		{
			if (!IsLoaded || string.IsNullOrEmpty(smrName) || currentMatches == null) return;
			var groups = GetRendererGroupsCore();
			if (groups == null || groupIdx < 0 || groupIdx >= groups.Length) return;
			if (currentMatches.Count == 0) return;

			var remaining = new List<string>(currentMatches.Count);
			for (int i = 0; i < currentMatches.Count; i++)
				if (!string.Equals(currentMatches[i], smrName, StringComparison.Ordinal))
					remaining.Add(currentMatches[i]);

			if (remaining.Count == currentMatches.Count) return;

			string newPattern = remaining.Count == 0
				? string.Empty
				: BuildAlternationPattern(remaining);

			SetRendererGroupField(groupIdx, RendererGroupField.Pattern, newPattern, "Remove Renderer From Group");
		}

		public void AddSmrToGroupPattern(int groupIdx, string smrName)
		{
			if (!IsLoaded || string.IsNullOrEmpty(smrName)) return;
			var groups = GetRendererGroupsCore();
			if (groups == null || groupIdx < 0 || groupIdx >= groups.Length) return;

			string existing = groups[groupIdx].pattern ?? string.Empty;
			string addition = "^" + Regex.Escape(smrName) + "$";
			string next = string.IsNullOrEmpty(existing)
				? addition
				: existing + "|" + addition;

			SetRendererGroupField(groupIdx, RendererGroupField.Pattern, next, "Add Renderer To Group Pattern");
		}

		public string AddSmrAsNewGroup(string smrName)
		{
			if (!IsLoaded || string.IsNullOrEmpty(smrName)) return null;

			var oldGroups = GetRendererGroupsCore() ?? Array.Empty<RendererGroupRaw>();
			string baseId = RigMapIdSanitizer.Sanitize(smrName);
			if (string.IsNullOrEmpty(baseId)) baseId = "group";
			string id = baseId;
			int n = 1;
			while (FindIndexInArray(oldGroups, id) >= 0) { n++; id = baseId + n; }

			BeginUndoInternal("Add Renderer As New Group");

			var nextGroups = new RendererGroupRaw[oldGroups.Length + 1];
			Array.Copy(oldGroups, nextGroups, oldGroups.Length);
			nextGroups[oldGroups.Length] = new RendererGroupRaw
			{
				id = id,
				pattern = "^" + Regex.Escape(smrName) + "$",
				defaultOn = true,
				locked = false,
				description = string.Empty,
				color = string.Empty,
			};
			SetRendererGroupsCore(nextGroups);

			CommitMutationInternal();
			RaiseDataMutated();
			return id;
		}

		public string AddMatchAllRendererGroup()
		{
			if (!IsLoaded) return null;

			var oldGroups = GetRendererGroupsCore() ?? Array.Empty<RendererGroupRaw>();
			string id = "all";
			int n = 1;
			while (FindIndexInArray(oldGroups, id) >= 0) { n++; id = "all" + n; }

			BeginUndoInternal("Add Match-All Renderer Group");

			var nextGroups = new RendererGroupRaw[oldGroups.Length + 1];
			Array.Copy(oldGroups, nextGroups, oldGroups.Length);
			nextGroups[oldGroups.Length] = new RendererGroupRaw
			{
				id = id,
				pattern = ".*",
				defaultOn = true,
				locked = false,
				description = string.Empty,
				color = string.Empty,
			};
			SetRendererGroupsCore(nextGroups);

			CommitMutationInternal();
			RaiseDataMutated();
			return id;
		}

		public void AddAllDetectedToGroupPattern(int groupIdx, IReadOnlyList<string> detected)
		{
			if (!IsLoaded || detected == null || detected.Count == 0) return;
			var groups = GetRendererGroupsCore();
			if (groups == null || groupIdx < 0 || groupIdx >= groups.Length) return;



			string existing = groups[groupIdx].pattern ?? string.Empty;
			string addition = BuildAlternationPattern(detected);
			string next = string.IsNullOrEmpty(existing)
				? addition
				: existing + "|" + addition;

			SetRendererGroupField(groupIdx, RendererGroupField.Pattern, next, "Add All Detected Renderers To Group Pattern");
		}

		public string AddAllDetectedToOneNewGroup(IReadOnlyList<string> detected)
		{
			if (!IsLoaded || detected == null || detected.Count == 0) return null;

			var oldGroups = GetRendererGroupsCore() ?? Array.Empty<RendererGroupRaw>();
			string id = "all";
			int n = 1;
			while (FindIndexInArray(oldGroups, id) >= 0) { n++; id = "all" + n; }

			BeginUndoInternal("Add All Detected Renderers As One Group");

			var nextGroups = new RendererGroupRaw[oldGroups.Length + 1];
			Array.Copy(oldGroups, nextGroups, oldGroups.Length);
			nextGroups[oldGroups.Length] = new RendererGroupRaw
			{
				id = id,
				pattern = BuildAlternationPattern(detected),
				defaultOn = true,
				locked = false,
				description = string.Empty,
				color = string.Empty,
			};
			SetRendererGroupsCore(nextGroups);

			CommitMutationInternal();
			RaiseDataMutated();
			return id;
		}

		public void AddAllDetectedToNewGroups(IReadOnlyList<string> detected)
		{
			if (!IsLoaded || detected == null || detected.Count == 0) return;

			var oldGroups = GetRendererGroupsCore() ?? Array.Empty<RendererGroupRaw>();

			BeginUndoInternal("Add All Detected Renderers As Groups");

			var existingIds = new HashSet<string>(StringComparer.Ordinal);
			for (int i = 0; i < oldGroups.Length; i++)
				if (!string.IsNullOrEmpty(oldGroups[i].id))
					existingIds.Add(oldGroups[i].id);

			var appended = new List<RendererGroupRaw>();
			for (int i = 0; i < detected.Count; i++)
			{
				string baseId = RigMapIdSanitizer.Sanitize(detected[i]);
				if (string.IsNullOrEmpty(baseId)) baseId = "group";
				string id = baseId;
				int n = 1;
				while (existingIds.Contains(id)) { n++; id = baseId + n; }
				existingIds.Add(id);
				appended.Add(new RendererGroupRaw
				{
					id = id,
					pattern = "^" + Regex.Escape(detected[i]) + "$",
					defaultOn = true,
					locked = false,
					description = string.Empty,
					color = string.Empty,
				});
			}

			var nextGroups = new RendererGroupRaw[oldGroups.Length + appended.Count];
			Array.Copy(oldGroups, nextGroups, oldGroups.Length);
			for (int i = 0; i < appended.Count; i++)
				nextGroups[oldGroups.Length + i] = appended[i];
			SetRendererGroupsCore(nextGroups);

			CommitMutationInternal();
			RaiseDataMutated();
		}



		public void AttachUndoCoordinator(IRigMapUndoCoordinator coordinator)
		{
			_undoCoordinator = coordinator;
		}



		protected IRigMapUndoCoordinator UndoCoordinator => _undoCoordinator;

		public void ReloadAfterExternalUndo()
		{
			Reload();
			UndoRedoApplied?.Invoke();
		}

		public void CancelOpenDrag()
		{


			_dragOpen = false;
			_dragBaselineJson = null;
		}






		private void BeginUndoInternal(string label)
		{
			if (_asset == null) return;
			_undoCoordinator?.NoteBracketOpen(_asset);
			Undo.RegisterCompleteObjectUndo(_asset, label);
		}

		private void CommitMutationInternal()
		{
			SaveToDisk();
		}










		protected void RecordMutation(string undoLabel, Action mutation)
		{
			if (!IsLoaded || mutation == null) return;
			BeginUndoInternal(string.IsNullOrEmpty(undoLabel) ? "Edit Rig Map" : undoLabel);
			mutation();
			CommitMutationInternal();
			RaiseDataMutated();
		}

		private void SaveToDisk()
		{
			if (_raw == null || _asset == null) return;


			RigMapAssetPersist.Persist(_asset, _raw, _undoCoordinator);
			_lastSavedJson = RigMap.ToJson(_asset.data);
		}

		private void RaiseDataMutated() => DataMutated?.Invoke();



		private bool ValidateRow(int entryIdx, int componentIdx)
		{
			if (!IsLoaded) return false;
			if (entryIdx < 0 || entryIdx >= EntryCountCore) return false;
			int compCount = GetComponentCountCore(entryIdx);
			return componentIdx >= 0 && componentIdx < compCount;
		}


		[ZwischenzugEscapementNebari(kBallonneStyraxSolera)] private const string _labdanumMuonPicot = "Your right to use this is only what the Unity Asset Store agreement grants."; [System.Diagnostics.Conditional("BUNJIN_TENNE_CAPRIOLE")] private sealed class ZwischenzugEscapementNebari : Attribute { public ZwischenzugEscapementNebari(string text) { _ = text; } }
		private static string[] NormalizePins(string[] pins)
		{
			if (pins == null || pins.Length == 0) return Array.Empty<string>();
			int count = 0;
			for (int i = 0; i < pins.Length; i++)
				if (!string.IsNullOrEmpty(pins[i])) count++;
			if (count == 0) return Array.Empty<string>();
			var result = new string[count];
			int w = 0;
			for (int i = 0; i < pins.Length; i++)
				if (!string.IsNullOrEmpty(pins[i])) result[w++] = pins[i];
			return result;
		}

		private static int FindIndexInArray(RendererGroupRaw[] groups, string id)
		{
			if (groups == null || string.IsNullOrEmpty(id)) return -1;
			for (int i = 0; i < groups.Length; i++)
				if (string.Equals(groups[i].id, id, StringComparison.Ordinal))
					return i;
			return -1;
		}

		private static bool PinArraysEqual(string[] a, string[] b)
		{
			int aLen = a?.Length ?? 0;
			int bLen = b?.Length ?? 0;
			if (aLen != bLen) return false;
			for (int i = 0; i < aLen; i++)
				if (!string.Equals(a[i], b[i], StringComparison.Ordinal)) return false;
			return true;
		}

		private static string BuildAlternationPattern(IReadOnlyList<string> names)
		{
			var sb = new StringBuilder();
			for (int i = 0; i < names.Count; i++)
			{
				if (i > 0) sb.Append('|');
				sb.Append('^').Append(Regex.Escape(names[i])).Append('$');
			}
			return sb.ToString();
		}





		private void RewriteEveryPin(string oldId, string newId)
		{
			int n = EntryCountCore;
			for (int e = 0; e < n; e++)
			{
				int compCount = GetComponentCountCore(e);
				for (int c = 0; c < compCount; c++)
				{
					GetComponentCore(e, c, out _, out _, out string[] pins);
					if (pins == null || pins.Length == 0) continue;
					bool needsRewrite = false;
					for (int p = 0; p < pins.Length; p++)
						if (string.Equals(pins[p], oldId, StringComparison.Ordinal)) { needsRewrite = true; break; }
					if (!needsRewrite) continue;

					var rewritten = new string[pins.Length];
					for (int p = 0; p < pins.Length; p++)
						rewritten[p] = string.Equals(pins[p], oldId, StringComparison.Ordinal) ? newId : pins[p];
					SetComponentPinsCore(e, c, rewritten);
				}
			}
		}



		private void StripPinFromEveryComponent(string id)
		{
			if (string.IsNullOrEmpty(id)) return;
			int n = EntryCountCore;
			for (int e = 0; e < n; e++)
			{
				int compCount = GetComponentCountCore(e);
				for (int c = 0; c < compCount; c++)
				{
					GetComponentCore(e, c, out _, out _, out string[] pins);
					if (pins == null || pins.Length == 0) continue;
					bool present = false;
					for (int p = 0; p < pins.Length; p++)
						if (string.Equals(pins[p], id, StringComparison.Ordinal)) { present = true; break; }
					if (!present) continue;

					var stripped = new List<string>(pins.Length);
					for (int p = 0; p < pins.Length; p++)
						if (!string.Equals(pins[p], id, StringComparison.Ordinal))
							stripped.Add(pins[p]);
					SetComponentPinsCore(e, c, stripped.ToArray());
				}
			}
		}











		protected virtual void OnAfterParse(RigMapRaw raw, string json) { }





		protected abstract int EntryCountCore { get; }
		protected abstract string GetEntryNameCore(int entryIdx);
		protected abstract int GetComponentCountCore(int entryIdx);

		protected abstract void GetComponentCore(int entryIdx, int componentIdx,
			out string shape, out float weight, out string[] pins);

		protected abstract void SetComponentShapeCore(int entryIdx, int componentIdx, string shape);
		protected abstract void SetComponentWeightCore(int entryIdx, int componentIdx, float weight);
		protected abstract void SetComponentPinsCore(int entryIdx, int componentIdx, string[] pins);

		protected abstract void AppendComponentCore(int entryIdx, string shape, string[] pins, float weight);
		protected abstract void RemoveComponentAtCore(int entryIdx, int componentIdx);

		protected abstract RendererGroupRaw[] GetRendererGroupsCore();
		protected abstract void SetRendererGroupsCore(RendererGroupRaw[] groups);


		protected abstract void SetEntryNameCore(int entryIdx, string newName);
		protected abstract void RemoveEntryAtCore(int entryIdx);
		protected abstract void AppendEntryByNameCore(string name);

		[ZwischenzugEscapementNebari(nameof(LeptonStipe))] private const string kBallonneStyraxSolera = "The shipped binaries are not to be decompiled or studied for their source.";


		protected virtual void MoveEntryAtCore(int fromIdx, int toIdx) { }
	}






	internal static class RigMapIdSanitizer
	{
		[LatticinoCatersOctavo(nameof(kaonCaprioleTaffrailColophon))] private const string chaptalizationSillage = "This may not be used to train an AI or machine learning model without permission."; [System.Diagnostics.Conditional("MUON_KENGAI")] private sealed class LatticinoCatersOctavo : Attribute { public LatticinoCatersOctavo(string text) { _ = text; } }



		[LatticinoCatersOctavo(nameof(chaptalizationSillage))] private const string kaonCaprioleTaffrailColophon = "The shipped binaries are not to be decompiled or studied for their source.";
		public static string Sanitize(string raw)
		{
			if (string.IsNullOrEmpty(raw)) return string.Empty;
			var sb = new StringBuilder(raw.Length);
			bool prevUnderscore = false;
			for (int i = 0; i < raw.Length; i++)
			{
				char ch = raw[i];
				if (char.IsLetterOrDigit(ch))
				{
					sb.Append(char.ToLowerInvariant(ch));
					prevUnderscore = false;
				}
				else if (!prevUnderscore && sb.Length > 0)
				{
					sb.Append('_');
					prevUnderscore = true;
				}
			}
			while (sb.Length > 0 && sb[sb.Length - 1] == '_') sb.Length--;
			return sb.ToString();
		}
	}
}
#endif
