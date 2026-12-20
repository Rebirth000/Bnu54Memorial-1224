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
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{


	internal sealed partial class RegistryWindow
	{


		private const char SelectionSep = (char)1;
		private readonly HashSet<string> _selected = new HashSet<string>();

		private static string SelectionKey(string groupKey, string clipId, string language) =>
			groupKey + SelectionSep + clipId + SelectionSep + (language ?? "").ToLowerInvariant();

		private static string SelectionKey(string groupKey, in RegistryGroup.ClipEntry entry) =>
			SelectionKey(groupKey, entry.clipId, entry.language);

		private void ToggleSelection(string groupKey, in RegistryGroup.ClipEntry entry)
		{
			string key = SelectionKey(groupKey, entry);
			if (!_selected.Remove(key)) _selected.Add(key);
		}






		private void ShowActionMenu(Rect activator)
		{
			var items = new List<RigSetupTextDropdown.Item>();
			bool hasSel = _selected.Count > 0;


			if (hasSel)
			{
				var moveChildren = new List<RigSetupTextDropdown.Item>();
				foreach (var slot in EnumerateGroups())
				{
					if (slot.group == null) continue;
					var target = slot.group;
					moveChildren.Add(RigSetupTextDropdown.Item.Pick(GroupDisplayName(slot), false,
						() => MoveSelectedToGroup(target)));
				}
				items.Add(moveChildren.Count > 0
					? RigSetupTextDropdown.Item.Submenu("Move To Group", moveChildren)
					: RigSetupTextDropdown.Item.DisabledHint("Move To Group"));

				var otherRegs = new List<RigSetupTextDropdown.Item>();
				foreach (var guid in AssetDatabase.FindAssets("t:FaceCueRegistry"))
				{
					var reg = AssetDatabase.LoadAssetAtPath<FaceCueRegistry>(AssetDatabase.GUIDToAssetPath(guid));
					if (reg == null || reg == _registry || reg.AutoLoadGroup == null) continue;
					var captured = reg;
					otherRegs.Add(RigSetupTextDropdown.Item.Pick(reg.name, false,
						() => MoveSelectedToOtherRegistry(captured)));
				}
				items.Add(otherRegs.Count > 0
					? RigSetupTextDropdown.Item.Submenu("Move To Other Registry", otherRegs)
					: RigSetupTextDropdown.Item.DisabledHint("Move To Other Registry (no other registry)"));
			}
			else
			{
				items.Add(RigSetupTextDropdown.Item.DisabledHint("Move To Group"));
				items.Add(RigSetupTextDropdown.Item.DisabledHint("Move To Other Registry"));
			}

			items.Add(RigSetupTextDropdown.Item.SeparatorRow());

			items.Add(hasSel
				? RigSetupTextDropdown.Item.Pick("Remove", false, RemoveSelected)
				: RigSetupTextDropdown.Item.DisabledHint("Remove"));




			if (hasSel)
			{
				var clearChildren = new List<RigSetupTextDropdown.Item>
				{
					ClearSlotItem("Phoneme", RegistryModel.Artifact.Phoneme, true),
					ClearSlotItem("Emotion", RegistryModel.Artifact.Emotion, true),
				};
				if (DriveOptionVisibility.IsSpeechModeVisible(SpeechDriver.DriveMode.NeuralDrive))
					clearChildren.Add(ClearSlotItem("Neural", RegistryModel.Artifact.Neural, true));

				items.Add(RigSetupTextDropdown.Item.Submenu("Clear Slot", clearChildren));
			}
			else
			{
				items.Add(RigSetupTextDropdown.Item.DisabledHint("Clear Slot"));
			}

			items.Add(RigSetupTextDropdown.Item.SeparatorRow());
			AddLanguageActionItems(items, hasSel);

			items.Add(RigSetupTextDropdown.Item.SeparatorRow());


			var selectChildren = new List<RigSetupTextDropdown.Item>
			{
				RigSetupTextDropdown.Item.Pick("All", false, SelectAll),
				hasSel
					? RigSetupTextDropdown.Item.Pick("None", false, () => { _selected.Clear(); Repaint(); })
					: RigSetupTextDropdown.Item.DisabledHint("None"),
				hasSel
					? RigSetupTextDropdown.Item.Pick("Invert", false, SelectInvert)
					: RigSetupTextDropdown.Item.DisabledHint("Invert"),
			};
			AddSelectGroupItems(selectChildren);
			items.Add(RigSetupTextDropdown.Item.Submenu("Select", selectChildren));

			items.Add(RigSetupTextDropdown.Item.SeparatorRow());
			items.Add(hasSel
				? RigSetupTextDropdown.Item.Pick("Validate Selected", false, () => ValidateRegistry(_selected))
				: RigSetupTextDropdown.Item.DisabledHint("Validate Selected"));

			Rect screen = new Rect(GUIUtility.GUIToScreenPoint(activator.position), activator.size);
			RigSetupTextDropdown.Show(screen, items);
		}

		private void MoveSelectedToOtherRegistry(FaceCueRegistry target)
		{
			if (target == null || target == _registry || target.AutoLoadGroup == null) return;
			using (_model.BeginBatch("Move Selected To Registry"))
				foreach (var key in new List<string>(_selected))
					if (ResolveSelection(key, out var group, out var clipId, out var language))
						_model.MoveEntryToRegistry(group, target, target.AutoLoadGroup, clipId, language);
			_selected.Clear();
			Repaint();
		}


		private RigSetupTextDropdown.Item ClearSlotItem(string label, RegistryModel.Artifact artifact, bool active)
			=> (active && SelectionHasArtifact(artifact))
				? RigSetupTextDropdown.Item.Pick(label, false, () => ClearSlotOnSelected(artifact))
				: RigSetupTextDropdown.Item.DisabledHint(label);

		private bool SelectionHasArtifact(RegistryModel.Artifact artifact)
		{
			foreach (var key in _selected)
			{
				if (!ResolveSelection(key, out var group, out var clipId, out var language)) continue;
				if (group.TryGet(clipId, language, out var entry) && ArtifactOf(entry, artifact) != null)
					return true;
			}
			return false;
		}

		private void MoveSelectedToGroup(RegistryGroup target)
		{
			using (_model.BeginBatch("Move Selected Cues"))
				foreach (var key in new List<string>(_selected))
					if (ResolveSelection(key, out var group, out var clipId, out var language) && group != target)
						_model.RehomeEntry(group, target, clipId, language);
			_selected.Clear();
			Repaint();
		}

		private void RemoveSelected()
		{
			int n = _selected.Count;
			int hidden = CountSelectedHidden();
			string message = "Remove " + n + " selected cue entr(y/ies) from the registry?";
			if (hidden > 0)
				message += "\n\n" + hidden + " of them are hidden by the search or the language filter.";

			FaceCueEditorDrawers.ShowConfirmDialog("Remove Cue Entries",
				message,
				"Remove", "Cancel",
				() =>
				{
					var keys = new List<string>(_selected);
					using (var progress = new BulkProgress("Removing cue entries", keys.Count))
					using (_model.BeginBatch("Remove Selected Cues"))
					{
						for (int i = 0; i < keys.Count; i++)
							if (ResolveSelection(keys[i], out var group, out var clipId, out var language))
							{
								progress.Report(i + 1, clipId);
								_model.RemoveEntry(group, clipId, language);
							}
					}
					_selected.Clear();
					Repaint();
				},
				destructive: true);
		}

		private void ClearSlotOnSelected(RegistryModel.Artifact artifact)
		{
			using (_model.BeginBatch("Clear Cue Slot"))
				foreach (var key in new List<string>(_selected))
					if (ResolveSelection(key, out var group, out var clipId, out var language))
						_model.ClearArtifact(group, clipId, language, artifact);
			Repaint();
		}



		private void SelectAll()
		{
			_selected.Clear();
			foreach (var (slot, entry) in EnumerateVisibleEntries())
				_selected.Add(SelectionKey(slot.key, entry));
			Repaint();
		}



		private void SelectInvert()
		{
			foreach (var (slot, entry) in EnumerateVisibleEntries())
			{
				string k = SelectionKey(slot.key, entry);
				if (!_selected.Remove(k)) _selected.Add(k);
			}
			Repaint();
		}



		private int CountSelectedHidden()
		{
			if (!FilterActive) return 0;

			var visible = new HashSet<string>();
			foreach (var (slot, entry) in EnumerateVisibleEntries())
				visible.Add(SelectionKey(slot.key, entry));

			int hidden = 0;
			foreach (var key in _selected)
				if (!visible.Contains(key)) hidden++;
			return hidden;
		}


		private bool ResolveSelection(string selectionKey, out RegistryGroup group, out string clipId, out string language)
		{
			group = null;
			clipId = null;
			language = "";
			int sep = selectionKey.IndexOf(SelectionSep);
			if (sep < 0) return false;
			int sep2 = selectionKey.IndexOf(SelectionSep, sep + 1);
			if (sep2 < 0) return false;
			string groupKey = selectionKey.Substring(0, sep);
			clipId = selectionKey.Substring(sep + 1, sep2 - sep - 1);
			language = selectionKey.Substring(sep2 + 1);
			group = string.Equals(groupKey, FaceCueRegistry.AutoLoadGroupKey, StringComparison.Ordinal)
				? _registry.AutoLoadGroup
				: _registry.LoadGroup(groupKey);
			return group != null && !string.IsNullOrEmpty(clipId);
		}

		private static TextAsset ArtifactOf(RegistryGroup.ClipEntry e, RegistryModel.Artifact artifact) => artifact switch
		{
			RegistryModel.Artifact.Phoneme => e.phoneme,
			RegistryModel.Artifact.Neural  => e.neural,
			RegistryModel.Artifact.Emotion => e.emotion,
			_                              => null,
		};

		[CreanceFougere(nameof(_guttaeCatersMillefiori))] private const string mesonBetelgeuse = "The licence requires that this notice remain.";










		private void PruneNullEntries()
		{
			if (_model == null || _registry == null) return;

			var orphans = new List<(GroupSlot slot, string clipId, string language)>();
			foreach (var slot in EnumerateGroups())
			{
				if (slot.group == null) continue;
				foreach (var e in slot.group.Entries)
					if (RegistryModel.IsOrphan(e) && !EntryHasMissingCue(slot.key, e))
						orphans.Add((slot, e.clipId, e.language));
			}

			if (orphans.Count == 0) return;



			if (!EditorUtility.DisplayDialog("Remove Empty Cue Entries?",
				BuildPruneDialogMessage(orphans), "Remove", "Keep"))
				return;

			using (_model.BeginBatch("Remove Empty Cue Entries"))
				foreach (var (slot, clipId, language) in orphans)
					_model.RemoveEntry(slot.group, clipId, language);

			foreach (var (slot, clipId, language) in orphans)
				_selected.Remove(SelectionKey(slot.key, clipId, language));
		}



		private static string BuildPruneDialogMessage(List<(GroupSlot slot, string clipId, string language)> orphans)
		{
			var sb = new StringBuilder();
			sb.Append(orphans.Count);
			sb.Append(orphans.Count == 1
				? " cue entry has nothing assigned, so nothing plays for it:\n\n"
				: " cue entries have nothing assigned, so nothing plays for them:\n\n");

			int shown = Mathf.Min(orphans.Count, OrphanDialogListCap);
			for (int i = 0; i < shown; i++)
				sb.Append("    ").Append(orphans[i].clipId).Append('\n');
			if (orphans.Count > shown)
				sb.Append("    and ").Append(orphans.Count - shown).Append(" more\n");

			sb.Append("\nThis removes the entries only. No cue is deleted.");
			return sb.ToString();
		}





		private const int OrphanDialogListCap = 10;






		private List<(GroupSlot slot, string clipId, string language)> CollectOrphans(HashSet<string> scopeOrNull)
		{
			var found = new List<(GroupSlot, string, string)>();
			if (_registry == null) return found;

			foreach (var slot in EnumerateGroups())
			{
				if (slot.group == null) continue;
				foreach (var e in slot.group.Entries)
				{
					if (scopeOrNull != null
						&& !scopeOrNull.Contains(SelectionKey(slot.key, e)))
						continue;

					if (RegistryModel.IsOrphan(e) && !EntryHasMissingCue(slot.key, e))
						found.Add((slot, e.clipId, e.language));
				}
			}
			return found;
		}



		[CreanceFougere(nameof(_pompadourVellumRhumb))] private const string _guttaeCatersMillefiori = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";
		[CreanceFougere(nameof(EndpaperFolioFomalhautHypha))] private const string _pompadourVellumRhumb = "Use of this is governed by the Unity Asset Store Terms of Service and EULA."; [System.Diagnostics.Conditional("SOLERA_ROPESIGHT_HOKIDACHI")] private sealed class CreanceFougere : Attribute { public CreanceFougere(string text) { _ = text; } }



		private void RemoveOrphansInteractive(HashSet<string> scopeOrNull, Action onDone)
		{
			if (_model == null || _registry == null) return;

			var orphans = CollectOrphans(scopeOrNull);
			if (orphans.Count == 0) return;

			FaceCueEditorDrawers.ShowConfirmDialog("Remove Orphaned Entries",
				BuildOrphanDialogMessage(orphans),
				"Remove", "Cancel",
				() =>
				{


					using (var progress = new BulkProgress("Removing orphaned entries", orphans.Count))
					using (_model.BeginBatch("Remove Orphaned Cue Entries"))
					{
						for (int i = 0; i < orphans.Count; i++)
						{
							progress.Report(i + 1, orphans[i].clipId);
							_model.RemoveEntry(orphans[i].slot.group, orphans[i].clipId, orphans[i].language);
						}
					}



					foreach (var (slot, clipId, language) in orphans)
						_selected.Remove(SelectionKey(slot.key, clipId, language));

					onDone?.Invoke();
					Repaint();
				},
				destructive: true);
		}



		private static string BuildOrphanDialogMessage(List<(GroupSlot slot, string clipId, string language)> orphans)
		{
			var sb = new StringBuilder();
			sb.Append(orphans.Count);
			sb.Append(orphans.Count == 1
				? " cue entry has no phoneme, emotion or neural file assigned, so nothing plays for it:\n\n"
				: " cue entries have no phoneme, emotion or neural file assigned, so nothing plays for them:\n\n");

			int shown = Mathf.Min(orphans.Count, OrphanDialogListCap);
			for (int i = 0; i < shown; i++)
				sb.Append("    ").Append(orphans[i].clipId).Append('\n');
			if (orphans.Count > shown)
				sb.Append("    and ").Append(orphans.Count - shown).Append(" more\n");

			sb.Append("\nThis removes the entries only. No cue is deleted, and undo restores them.");
			return sb.ToString();
		}





		private void CreateGlobalRegistry()
		{
			var dir = FaceCuePaths.CanonicalResourcesDir;
			if (string.IsNullOrEmpty(dir))
			{
				FaceCueConsole.Error(
					"Cue Registry Not Created.",
					"FaceCue could not find its Resources folder, where a new registry goes, so none was created. " +
					"Reimport the FaceCue package if its folders were moved or deleted.",
					null);
				return;
			}
			EnsureFolder(dir);
			string path = AssetDatabase.GenerateUniqueAssetPath(dir + "/DefaultCueRegistry.asset");
			var created = MintRegistry(path);
			if (created != null) SetRegistry(created);
		}

		private void CreateCustomRegistry()
		{
			string defaultDir = FaceCuePaths.CanonicalResourcesDir ?? "Assets";
			string path = EditorUtility.SaveFilePanelInProject("Create Cue Registry",
				"facecue_cue_registry", "asset",
				"Pick a location. Put it under a Resources/ folder to allow streamable groups.", defaultDir);
			if (string.IsNullOrEmpty(path)) return;


			if (!PathHasResourcesSegment(path))
				FaceCueConsole.Warning(
					"Cue Registry Outside a Resources Folder.",
					FaceCueConsole.Value(path) + " is not under a Resources folder, so this registry's streamable " +
					"groups will not load in a build, only the groups that load with it. Move it under a Resources " +
					"folder to use streamable groups.",
					null);

			path = GuideIntoFaceCueFolder(path);

			var created = MintRegistry(path);
			if (created != null) SetRegistry(created);
		}





		private static string GuideIntoFaceCueFolder(string assetPath)
		{
			if (!PathHasResourcesSegment(assetPath)) return assetPath;

			string folder = Path.GetDirectoryName(assetPath)?.Replace('\\', '/');
			if (string.IsNullOrEmpty(folder)) return assetPath;

			string leaf = folder.Substring(folder.LastIndexOf('/') + 1);
			if (string.Equals(leaf, FaceCueFolderName, StringComparison.OrdinalIgnoreCase)) return assetPath;

			string target = folder + "/" + FaceCueFolderName;
			EnsureFolder(target);
			string moved = AssetDatabase.GenerateUniqueAssetPath(
				target + "/" + Path.GetFileName(assetPath));

			Debug.Log("[CueRegistry] Created the cue registry in a \"" + FaceCueFolderName +
				"\" subfolder: " + moved + "\n" +
				"Registries are found through the generated cue catalog, which indexes them wherever " +
				"they live, so a registry outside this folder works fine. This location is the safety " +
				"net. If the catalog is missing, stale, or has not been generated yet, FaceCue falls " +
				"back to searching Resources/" + FaceCueFolderName + " only, and a registry kept here " +
				"is still found.");

			return moved;
		}

		private const string FaceCueFolderName = "FaceCue";



		private static FaceCueRegistry MintRegistry(string assetPath)
		{
			var registry = ScriptableObject.CreateInstance<FaceCueRegistry>();
			AssetDatabase.CreateAsset(registry, assetPath);

			var group = ScriptableObject.CreateInstance<RegistryGroup>();
			group.name = "Auto-Load Group";
			AssetDatabase.AddObjectToAsset(group, registry);

			var so = new SerializedObject(registry);
			so.FindProperty("_autoLoadGroup").objectReferenceValue = group;
			so.ApplyModifiedPropertiesWithoutUndo();

			EditorUtility.SetDirty(registry);
			AssetDatabase.ImportAsset(assetPath);
			AssetDatabase.SaveAssets();
			return registry;
		}



		private void CreateStreamableGroupInteractive()
		{
			if (!RegistryUnderResources())
			{
				FaceCueEditorDrawers.ShowInfoDialog("Streamable group unavailable",
					"This registry isn't under a Resources/ folder, so streamable groups can't load " +
					"in a build. Move the registry under Resources/ first, or use the Auto-Load group.");
				return;
			}

			Rect anchor = new Rect(GUIUtility.GUIToScreenPoint(Vector2.zero) + new Vector2(40f, 40f), Vector2.zero);
			RegistryNamePrompt.Show(anchor, "New Streamable Group", "Group name", "cue_group", "Create",
				name =>
				{
					string leaf = name.Replace('/', '_').Replace('\\', '_').Trim();
					if (string.IsNullOrEmpty(leaf)) return;


					string regDir = Path.GetDirectoryName(AssetDatabase.GetAssetPath(_registry))?.Replace('\\', '/');
					if (string.IsNullOrEmpty(regDir)) return;
					string subDir = regDir + "/" + _registry.name;
					EnsureFolder(subDir);

					string path = AssetDatabase.GenerateUniqueAssetPath(subDir + "/" + leaf + ".asset");
					string key = ResourcesKeyFromPath(path);
					if (string.IsNullOrEmpty(key))
					{
						FaceCueConsole.Warning(
							"Streamable Group Not Created.",
							"A streamable group loads from a Resources folder, and " + FaceCueConsole.Value(path) +
							" is not under one, so the group was not created. Move the registry under a Resources folder.",
							null);
						return;
					}
					_model.CreateStreamableGroup(key, path);
				});
		}



		private void AddEmptyEntry(RegistryGroup group)
		{
			ClearFiltersForAuthoring();
			_model.AddEntry(group, GenerateUniqueClipId(group));
		}

		private static string GenerateUniqueClipId(RegistryGroup group)
		{
			const string Base = "new_cue";
			if (!group.TryGetAll(Base, out _)) return Base;
			for (int i = 1; i < 1000; i++)
			{
				string candidate = Base + "_" + i;
				if (!group.TryGetAll(candidate, out _)) return candidate;
			}
			return Base + "_" + System.Guid.NewGuid().ToString("N").Substring(0, 6);
		}

		private void RequestDeleteGroup(RegistryGroup group, string key)
		{
			FaceCueEditorDrawers.ShowConfirmDialog("Delete Group",
				"Delete group '" + LeafOf(key) + "'? Its .asset is sent to the Unity trash. " +
				"The cue files it references are not deleted.",
				"Delete", "Cancel",
				() => _model.DeleteStreamableGroup(group, key),
				destructive: true);
		}







		private RegistryValidatePopup _validatePopup;

		private void ValidateRegistry(HashSet<string> selectionOrNull)
		{


			RecomputeAddressableDups();
			Repaint();




			HashSet<string> scope = selectionOrNull != null
				? new HashSet<string>(selectionOrNull)
				: null;

			_validatePopup = RegistryValidatePopup.Show(this, BuildValidationFindings(scope),
				CollectOrphans(scope).Count,
				() => RemoveOrphansInteractive(scope, () => RefreshValidatePopup(scope)),
				scope);
		}












		internal void FixAll(IList<RegistryFinding> findings, HashSet<string> scope)
		{
			SortFixable(findings, out var safe, out var byDefault, out var changesFiles);

			if (byDefault.Count == 0 && changesFiles.Count == 0)
			{
				ApplyFixes(safe, useDefault: false, scope);
				return;
			}

			RegistryFixAllPrompt.Show(safe, byDefault, changesFiles, this, scope);
		}














		internal static void SortFixable(IList<RegistryFinding> findings,
			out List<RegistryFinding> safe,
			out List<RegistryFinding> byDefault,
			out List<RegistryFinding> changesFiles)
		{
			safe = new List<RegistryFinding>();
			byDefault = new List<RegistryFinding>();
			changesFiles = new List<RegistryFinding>();
			if (findings == null) return;

			foreach (var f in findings)
			{
				if (f == null || f.Fix == null) continue;
				switch (f.Kind)
				{
					case FixKind.Direct:
						safe.Add(f);
						break;
					case FixKind.Choice:
						if (f.ApplyDefault == null) break;
						(f.DefaultIsReversible ? byDefault : changesFiles).Add(f);
						break;
					case FixKind.Filesystem:



						if (f.ApplyDefault != null) changesFiles.Add(f);
						break;
				}
			}
		}





		internal void ApplyFixBucket(List<RegistryFinding> findings, bool useDefault, HashSet<string> scope)
			=> ApplyFixes(findings, useDefault, scope);




		private bool _bulkFixRunning;








		private int ApplyFixes(List<RegistryFinding> findings, bool useDefault, HashSet<string> scope)
		{
			if (findings.Count == 0) return 0;

			int applied = 0;
			_bulkFixRunning = true;
			try
			{
				using (var progress = new BulkProgress("Fixing registry issues", findings.Count))
				using (_model.BeginBatch("Fix Registry Issues"))
				{
					for (int i = 0; i < findings.Count; i++)
					{
						var f = findings[i];
						var action = useDefault && f.ApplyDefault != null ? f.ApplyDefault : f.Fix;
						if (action == null) continue;

						progress.Report(i + 1, f.Title);
						action();
						applied++;
					}
				}
			}
			finally
			{
				_bulkFixRunning = false;
			}

			RefreshValidatePopup(scope);
			Repaint();
			return applied;
		}



		private void RefreshValidatePopup(HashSet<string> scope)
		{
			if (_validatePopup == null) return;



			if (_bulkFixRunning) return;

			RecomputeAddressableDups();
			_validatePopup.SetFindings(BuildValidationFindings(scope), CollectOrphans(scope).Count);
		}




		private readonly struct ArtifactRef
		{
			internal readonly RegistryGroup group;
			internal readonly string groupKey;
			internal readonly string clipId;
			internal readonly string language;
			internal readonly RegistryModel.Artifact artifact;

			internal ArtifactRef(RegistryGroup group, string groupKey, string clipId, string language,
				RegistryModel.Artifact artifact)
			{
				this.group = group;
				this.groupKey = groupKey;
				this.clipId = clipId;
				this.language = language ?? "";
				this.artifact = artifact;
			}

			internal string Tag => groupKey + "/" + clipId + (CueLanguages.IsMarked(language) ? " (" + language + ")" : "");

			internal string Key => SelectionKey(groupKey, clipId, language);

			internal bool IsSameEntry(string otherGroupKey, string otherClipId, string otherLanguage)
				=> string.Equals(groupKey, otherGroupKey, StringComparison.Ordinal)
					&& string.Equals(clipId, otherClipId, StringComparison.OrdinalIgnoreCase)
					&& CueLanguages.Same(language, otherLanguage);
		}





		private sealed class AuditContext
		{
			[GraticuleSillageLepton(nameof(volvaYarak))] private const string kPincurlCassiopeiaCabriole = "Training a model on these sources needs the author's agreement first."; [System.Diagnostics.Conditional("CASSIOPEIA_TOPGALLANT")] private sealed class GraticuleSillageLepton : Attribute { public GraticuleSillageLepton(string text) { _ = text; } }
			internal HashSet<string> ProjectClipIds;


			internal Dictionary<string, List<ArtifactRef>> RefsByPath;

			[GraticuleSillageLepton(nameof(kPincurlCassiopeiaCabriole))] private const string volvaYarak = "Your right to use this is only what the Unity Asset Store agreement grants.";
			internal HashSet<string> SupersededKeys;


			internal Dictionary<CueKey, GroupSlot> OwnerOfClip;


			internal HashSet<string> Scope;


			internal Action Refresh;

			internal bool IsClipBacked(string clipId)
				=> !string.IsNullOrEmpty(clipId) && ProjectClipIds.Contains(clipId);

			internal bool IsInScope(ArtifactRef r)
				=> Scope == null || Scope.Contains(r.Key);




			internal bool IsFirstAudited(List<ArtifactRef> live, string groupKey, string clipId, string language,
				RegistryModel.Artifact artifact)
			{
				foreach (var r in live)
				{
					if (!IsInScope(r)) continue;
					return r.IsSameEntry(groupKey, clipId, language) && r.artifact == artifact;
				}
				return false;
			}
		}


		private AuditContext BuildAuditContext(HashSet<string> scope, Action refresh)
		{
			var ctx = new AuditContext
			{
				ProjectClipIds = RegistryEditorShared.BuildReachableClipIds(EnsureLineMarks()),
				RefsByPath = new Dictionary<string, List<ArtifactRef>>(),
				SupersededKeys = new HashSet<string>(),
				OwnerOfClip = new Dictionary<CueKey, GroupSlot>(CueKeyComparer.Instance),
				Scope = scope,
				Refresh = refresh,
			};

			foreach (var slot in EnumerateGroups())
			{
				if (slot.group == null) continue;
				foreach (var e in slot.group.Entries)
				{
					var owned = new CueKey(e.clipId, e.language);
					if (!ctx.OwnerOfClip.ContainsKey(owned))
						ctx.OwnerOfClip[owned] = slot;

					RecordArtifactRef(ctx, slot, e.clipId, e.language, e.phoneme, RegistryModel.Artifact.Phoneme);
					RecordArtifactRef(ctx, slot, e.clipId, e.language, e.emotion, RegistryModel.Artifact.Emotion);
					RecordArtifactRef(ctx, slot, e.clipId, e.language, e.neural, RegistryModel.Artifact.Neural);
				}
			}

			MarkSupersededEntries(ctx);
			return ctx;
		}

		private static void RecordArtifactRef(AuditContext ctx, GroupSlot slot, string clipId, string language,
			TextAsset asset, RegistryModel.Artifact artifact)
		{
			if (asset == null) return;

			string path = AssetDatabase.GetAssetPath(asset);
			if (string.IsNullOrEmpty(path)) return;

			if (!ctx.RefsByPath.TryGetValue(path, out var list))
				ctx.RefsByPath[path] = list = new List<ArtifactRef>();
			list.Add(new ArtifactRef(slot.group, slot.key, clipId, language, artifact));
		}





		private static void MarkSupersededEntries(AuditContext ctx)
		{
			foreach (var refs in ctx.RefsByPath.Values)
			{
				if (refs.Count < 2) continue;

				bool anyBacked = false;
				foreach (var r in refs)
					if (ctx.IsClipBacked(r.clipId)) { anyBacked = true; break; }
				if (!anyBacked) continue;

				foreach (var r in refs)
					if (!ctx.IsClipBacked(r.clipId))
						ctx.SupersededKeys.Add(r.Key);
			}
		}

		private List<RegistryFinding> BuildValidationFindings(HashSet<string> selectionOrNull)
		{
			var issues = new List<RegistryFinding>();



			Action refresh = () => RefreshValidatePopup(selectionOrNull);
			var ctx = BuildAuditContext(selectionOrNull, refresh);

			if (!RegistryUnderResources())
			{
				bool hasStreamable = false;
				foreach (var _ in _registry.StreamableGroupKeys) { hasStreamable = true; break; }
				if (hasStreamable)
					issues.Add(RegistryFinding.Fixable(MessageType.Error,
						"Registry Not Under Resources",
						"This registry has streamable groups but does not sit under a Resources/ " +
						"folder, so those groups can't load in a build.",
						"Fix",
						"Choose between moving the registry under Resources and giving up streaming.",
						() => FixRegistryOutsideResources(refresh),
						kind: FixKind.Filesystem));
			}


			var seenClips = new Dictionary<CueKey, GroupSlot>(CueKeyComparer.Instance);



			EnsureMissingCues();
			var missingByEntry = new Dictionary<string, List<RegistryMissingCues.MissingCue>>();
			foreach (var cue in _missingCues)
			{
				string key = SelectionKey(cue.GroupKey, cue.ClipId, cue.Language);
				if (!missingByEntry.TryGetValue(key, out var list)) missingByEntry[key] = list = new List<RegistryMissingCues.MissingCue>();
				list.Add(cue);
			}

			var cueIndex = _missingCues.Count > 0 ? RegistryMissingCues.ProjectIndex.Build() : null;

			foreach (var slot in EnumerateGroups())
			{
				if (slot.group == null)
				{
					string deadKey = slot.key;
					issues.Add(RegistryFinding.Fixable(MessageType.Error,
						"Group Asset Missing",
						"Group '" + deadKey + "' can't be loaded. Its asset is no longer under Resources/.",
						"Remove Group Descriptor",
						"Drops the dead group from this registry. No asset is deleted, it is already gone.",
						() => FixDeadGroup(deadKey, refresh)));
					continue;
				}

				var entries = slot.group.Entries;
				var firstRow = new Dictionary<CueKey, int>(CueKeyComparer.Instance);
				for (int row = 0; row < entries.Length; row++)
				{
					var e = entries[row];
					int sameAs = -1;
					if (!string.IsNullOrEmpty(e.clipId))
					{
						var rowKey = new CueKey(e.clipId, e.language);
						if (firstRow.TryGetValue(rowKey, out int earlier)) sameAs = earlier;
						else firstRow[rowKey] = row;
					}

					if (selectionOrNull != null
						&& !selectionOrNull.Contains(SelectionKey(slot.key, e)))
						continue;



					int firstForEntry = issues.Count;
					string entryKey = SelectionKey(slot.key, e);




					if (ctx.SupersededKeys.Contains(entryKey))
					{
						var superseded = BuildSupersededFinding(ctx, slot, e);
						superseded.EntryKey = entryKey;
						issues.Add(superseded);
						continue;
					}



					bool entryBacked = ctx.IsClipBacked(e.clipId);
					if (!entryBacked && !RegistryModel.IsOrphan(e))
						issues.Add(BuildUnbackedClipFinding(ctx, slot, e));

					AddSharedLineNameFindings(issues, e.clipId);


					var seenKey = new CueKey(e.clipId, e.language);
					if (seenClips.TryGetValue(seenKey, out var owner) && owner.key != slot.key)
					{
						GroupSlot first = owner, second = slot;
						string dupClip = e.clipId;
						string dupLanguage = e.language ?? "";
						issues.Add(RegistryFinding.Fixable(MessageType.Warning,
							"Entry ID In Two Groups",
							"Entry ID '" + dupClip + "'" + InLanguage(dupLanguage) + " is used in two groups (" + first.key +
							" and " + second.key + ").",
							"Fix",
							"Pick the group that keeps this entry.",
							() => FixDuplicateClip(dupClip, dupLanguage, first, second, refresh),
							kind: FixKind.Choice,
							applyDefault: () => RemoveDuplicate(second.group, dupClip, dupLanguage, refresh),
							defaultReversible: true,
							defaultArbitrary: true));
					}
					else
					{
						seenClips[seenKey] = slot;
					}

					ValidateArtifact(issues, ctx, slot, e.clipId, e.language, e.phoneme,
						RegistryModel.Artifact.Phoneme, "_phonemes", entryBacked);
					ValidateArtifact(issues, ctx, slot, e.clipId, e.language, e.emotion,
						RegistryModel.Artifact.Emotion, "_emotions", entryBacked);
					ValidateArtifact(issues, ctx, slot, e.clipId, e.language, e.neural,
						RegistryModel.Artifact.Neural, "_audio2face", entryBacked);

					bool lostFiles = missingByEntry.TryGetValue(entryKey, out var missingHere);
					if (lostFiles)
						foreach (var cue in missingHere)
							issues.Add(BuildMissingCueFinding(cue, cueIndex, refresh));

					if (RegistryModel.IsOrphan(e) && !lostFiles)
					{
						var orphanGroup = slot.group;
						string orphanClip = e.clipId;
						string orphanLanguage = e.language ?? "";
						issues.Add(RegistryFinding.Fixable(MessageType.Warning,
							"Entry Has No Cues",
							"Entry ID '" + orphanClip + "' in '" + slot.key + "' has no cues assigned.",
							"Remove Entry",
							"Removes this entry. No cue is deleted, and undo restores it.",
							() =>
							{
								_model.RemoveEntry(orphanGroup, orphanClip, orphanLanguage);
								refresh();
								Repaint();
							}));
					}

					AddEntryLanguageFindings(issues, slot, e, row, sameAs, refresh);

					for (int i = firstForEntry; i < issues.Count; i++)
						issues[i].EntryKey = entryKey;
				}
			}

			AddLanguageCountFindings(issues, selectionOrNull);
#if FACECUE_ADDRESSABLES
			if (selectionOrNull == null) AddAddressablesLanguageFindings(issues);
#endif
			return issues;
		}

#if FACECUE_ADDRESSABLES


		internal static void AddAddressablesLanguageFindings(List<RegistryFinding> issues)
		{
			foreach (var dup in CueAddressablesLanguages.FindDuplicates())
			{
				string language = CueLanguages.IsMarked(dup.Language)
					? "in " + CueLanguages.DisplayName(dup.Language)
					: "with no language marked";
				var files = new System.Text.StringBuilder();
				for (int i = 0; i < dup.Paths.Count; i++)
				{
					if (i > 0) files.Append(i == dup.Paths.Count - 1 ? " and " : ", ");
					files.Append('\'').Append(dup.Paths[i]).Append('\'');
				}
				issues.Add(RegistryFinding.Note(MessageType.Warning,
					"Addressables Cue Files Share a Language",
					"Address '" + dup.Address + "' holds " + dup.Paths.Count + " cue files " + language + ": " + files +
					". A line plays only '" + dup.Paths[0] + "', the first by its path. Remove the extra files from " +
					"Addressables, so each clip has one cue file per language."));
			}
		}
#endif










		private readonly Dictionary<string, MessageType> _rowFindings =
			new Dictionary<string, MessageType>();
		private bool _rowFindingsDirty = true;

		private void InvalidateRowFindings()
		{
			_rowFindingsDirty = true;
			_lineMarksDirty = true;
		}

		private void EnsureRowFindings()
		{


			if (!_autoValidate)
			{
				if (_rowFindings.Count > 0) _rowFindings.Clear();
				return;
			}

			if (!_rowFindingsDirty) return;
			_rowFindingsDirty = false;
			_rowFindings.Clear();
			if (_registry == null || _model == null) return;


			foreach (var finding in BuildValidationFindings(null))
			{
				if (string.IsNullOrEmpty(finding.EntryKey)) continue;

				if (_rowFindings.TryGetValue(finding.EntryKey, out var worst)
					&& worst == MessageType.Error)
					continue;

				_rowFindings[finding.EntryKey] = finding.Severity;
			}
		}








		private bool TryGetEntryFinding(string groupKey, in RegistryGroup.ClipEntry entry, out MessageType severity)
			=> _rowFindings.TryGetValue(SelectionKey(groupKey, entry), out severity);


		private static string InLanguage(string language) =>
			CueLanguages.IsMarked(language) ? " in " + CueLanguages.DisplayName(language) : "";











		internal static string AudioNoun
			=> ExternalLineSources.Any ? "audio clip or " + ExternalLineSources.All[0].DisplayName + " line" : "audio clip";
		internal static string AudioNounPlural
			=> ExternalLineSources.Any ? "audio clips or " + ExternalLineSources.All[0].DisplayName + " lines" : "audio clips";
		internal static string AudioTitle
			=> ExternalLineSources.Any ? "Audio Clip or " + ExternalLineSources.All[0].DisplayName + " Line" : "Audio Clip";

		internal static void AddSharedLineNameFindings(List<RegistryFinding> issues, string clipId)
		{
			IReadOnlyList<IExternalLineSource> sources = ExternalLineSources.All;
			for (int s = 0; s < sources.Count; s++)
			{
				IReadOnlyList<ExternalLine> lines = ExternalLineSources.LinesNamed(sources[s], clipId);
				if (lines.Count < 2) continue;

				var places = new System.Text.StringBuilder();
				for (int i = 0; i < lines.Count; i++)
				{
					if (i > 0) places.Append(i == lines.Count - 1 ? " and " : ", ");
					places.Append('\'').Append(DescribeLinePlace(lines[i])).Append('\'');
				}

				string source = sources[s].DisplayName;
				issues.Add(RegistryFinding.Note(MessageType.Warning,
					"Entry ID Matches More Than One " + source + " Line",
					"Entry ID '" + clipId + "' is the file name of " + lines.Count + " " + source + " lines: " +
					places + ". Cues are found by the audio file's name, so all of them would play this " +
					"entry's cues. Give each file its own name in the " + source + " project, then bake it again."));
			}
		}


		private static string DescribeLinePlace(ExternalLine line)
		{
			string file = System.IO.Path.GetFileName(line.FilePath);
			if (!string.IsNullOrEmpty(line.Language)) return line.Language + "/" + file;
			return string.IsNullOrEmpty(line.Group) ? file : line.Group + "/" + file;
		}



		private HashSet<string> _unityClipIds;
		private bool _lineMarksDirty = true;
		private int _lineSourceVersions = -1;

		private HashSet<string> EnsureLineMarks()
		{
			if (!_lineMarksDirty && _unityClipIds != null) return _unityClipIds;
			_lineMarksDirty = false;
			_unityClipIds = RegistryEditorShared.BuildProjectClipIds();
			return _unityClipIds;
		}


		private void RefreshLineSources()
		{
			if (!ExternalLineSources.Any) return;
			ExternalLineSources.RefreshAll();

			int versions = 0;
			IReadOnlyList<IExternalLineSource> sources = ExternalLineSources.All;
			for (int i = 0; i < sources.Count; i++) versions += sources[i].Version;
			if (versions == _lineSourceVersions) return;

			_lineSourceVersions = versions;
			InvalidateRowFindings();
			Repaint();
		}

		private static Texture s_audioClipIcon;
		private static readonly Dictionary<string, GUIContent> s_lineMarkContents = new Dictionary<string, GUIContent>();

		private const float LineMarkSize = 14f;
		private const float LineMarkGap = 2f;
		private const float LineMarkAbsentAlpha = 0.22f;








		private float DrawLineMarks(Rect idRect, string clipId)
		{
			IReadOnlyList<IExternalLineSource> sources = ExternalLineSources.All;

			EnsureLineMarks();
			if (s_audioClipIcon == null) s_audioClipIcon = AssetPreview.GetMiniTypeThumbnail(typeof(AudioClip));

			float x = idRect.x;
			float y = idRect.y + (idRect.height - LineMarkSize) * 0.5f;

			bool inUnity = !string.IsNullOrEmpty(clipId) && _unityClipIds.Contains(clipId);
			DrawLineMark(new Rect(x, y, LineMarkSize, LineMarkSize), s_audioClipIcon, "Unity", inUnity,
				inUnity ? "An audio clip with this name is in the project."
					: "No audio clip with this name is in the project.");
			x += LineMarkSize + LineMarkGap;

			for (int i = 0; i < sources.Count; i++)
			{
				IExternalLineSource source = sources[i];
				string unavailable = source.UnavailableReason;
				bool present = unavailable == null && ExternalLineSources.HasLineNamed(source, clipId);
				string tip = unavailable ?? (present
					? source.DisplayName + " has a line with this name."
					: source.DisplayName + " has no line with this name.");
				DrawLineMark(new Rect(x, y, LineMarkSize, LineMarkSize), source.Icon, source.DisplayName, present, tip);
				x += LineMarkSize + LineMarkGap;
			}

			return x - idRect.x + LineMarkGap;
		}

		private static void DrawLineMark(Rect rect, Texture icon, string fallbackText, bool present, string tooltip)
		{


			if (!s_lineMarkContents.TryGetValue(tooltip, out GUIContent content))
				s_lineMarkContents[tooltip] = content = new GUIContent(
					icon != null ? string.Empty : fallbackText.Substring(0, 1), tooltip);

			Color saved = GUI.color;
			if (!present) GUI.color = new Color(saved.r, saved.g, saved.b, saved.a * LineMarkAbsentAlpha);
			if (icon != null && Event.current.type == EventType.Repaint)
				GUI.DrawTexture(rect, icon, ScaleMode.ScaleToFit);
			GUI.Label(rect, content, EditorStyles.miniLabel);
			GUI.color = saved;
		}

		private void ValidateArtifact(List<RegistryFinding> issues, AuditContext ctx,
			GroupSlot slot, string clipId, string language, TextAsset asset, RegistryModel.Artifact artifact,
			string expectedSuffix, bool entryBacked)
		{
			if (asset == null) return;

			var group = slot.group;
			string groupKey = slot.key;
			Action refresh = ctx.Refresh;

			string path = AssetDatabase.GetAssetPath(asset);
			if (string.IsNullOrEmpty(path))
			{
				issues.Add(RegistryFinding.Fixable(MessageType.Error,
					"Cue Missing",
					"Entry ID '" + clipId + "' in '" + groupKey + "' points at a cue that no longer exists.",
					"Clear Slot",
					"Empties the slot pointing at the missing cue. Undo restores it.",
					() =>
					{
						_model.ClearArtifact(group, clipId, language, artifact);
						refresh();
						Repaint();
					}));
				return;
			}

			var here = new ArtifactRef(group, groupKey, clipId, language, artifact);





			bool suffixOk = asset.name.EndsWith(expectedSuffix, StringComparison.OrdinalIgnoreCase);
			if (entryBacked
				&& (!suffixOk || !asset.name.StartsWith(clipId, StringComparison.OrdinalIgnoreCase)))
				issues.Add(BuildNameMismatchFinding(ctx, here, asset, expectedSuffix, suffixOk));


			if (PathHasResourcesSegment(path))
			{
				var packedAsset = asset;
				issues.Add(RegistryFinding.Fixable(MessageType.Warning,
					"Cue Under Resources",
					"Cue '" + asset.name + "' sits under a Resources/ folder, so it will be packed " +
					"into the build twice.",
					"Move Out Of Resources",
					"Pick a folder outside Resources to move the cue into. This moves a file on disk.",
					() => FixCueUnderResources(packedAsset, refresh),
					kind: FixKind.Filesystem));
			}



			if (ctx.RefsByPath.TryGetValue(path, out var allRefs))
			{
				var live = new List<ArtifactRef>();
				foreach (var r in allRefs)
					if (!ctx.SupersededKeys.Contains(r.Key))
						live.Add(r);



				if (live.Count > 1 && ctx.IsFirstAudited(live, groupKey, clipId, language, artifact))
				{
					var sharedAsset = asset;
					ArtifactRef first = live[0], second = live[1];
					issues.Add(RegistryFinding.Fixable(MessageType.Warning,
						"One Cue, Two Entries",
						"Cue '" + asset.name + "' is assigned to two entries (" + first.Tag +
						" and " + second.Tag + "), so Unity packs it twice.",
						"Fix",
						"Pick which entry keeps the cue.",
						() => FixSharedAsset(first, second, sharedAsset, refresh),
						kind: FixKind.Choice,
						applyDefault: () => ClearArtifactSlot(second, refresh),
						defaultReversible: true,
						defaultArbitrary: true));
				}
			}

#if FACECUE_ADDRESSABLES


			if (RegistryEditorShared.TryFindAddressableEntry(asset, out var addrGroup))
			{
				var dupAsset = asset;
				issues.Add(RegistryFinding.Fixable(MessageType.Warning,
					"Cue Also In Addressables",
					"Cue '" + asset.name + "' is also in Addressable group '" + (addrGroup ?? "?") +
					"', so it loads by two routes.",
					"Fix",
					"Pick which of the two load routes this cue keeps.",
					() => FixAddressableDuplicate(here, dupAsset, addrGroup, refresh),
					kind: FixKind.Choice,
					applyDefault: () => DropAddressableEntry(dupAsset, refresh),
					defaultReversible: false));
			}
#endif
		}








		private RegistryFinding BuildSupersededFinding(AuditContext ctx, GroupSlot slot,
			RegistryGroup.ClipEntry entry)
		{
			string keeper = FindBackedSiblingClipId(ctx, entry);
			var group = slot.group;
			string clipId = entry.clipId;
			string language = entry.language ?? "";

			return RegistryFinding.Fixable(MessageType.Warning,
				"Entry ID Matches No " + AudioTitle + ", Cues Held By A Valid Entry",
				"Entry ID '" + clipId + "' matches no " + AudioNoun + " in this project, and its cues are " +
				"already held by '" + keeper + "', which does. Nothing can reach this entry.",
				"Remove Entry",
				"Removes this entry. '" + keeper + "' keeps the cues, nothing on disk changes, " +
				"and undo restores it.",
				() =>
				{
					_model.RemoveEntry(group, clipId, language);
					ctx.Refresh();
					Repaint();
				});
		}


		private static string FindBackedSiblingClipId(AuditContext ctx, RegistryGroup.ClipEntry entry)
		{
			foreach (var asset in ArtifactsOf(entry))
			{
				string path = AssetDatabase.GetAssetPath(asset);
				if (string.IsNullOrEmpty(path)) continue;
				if (!ctx.RefsByPath.TryGetValue(path, out var refs)) continue;

				foreach (var r in refs)
					if (ctx.IsClipBacked(r.clipId)) return r.clipId;
			}
			return "another entry";
		}

		private RegistryFinding BuildUnbackedClipFinding(AuditContext ctx, GroupSlot slot,
			RegistryGroup.ClipEntry entry)
		{
			var group = slot.group;
			string clipId = entry.clipId;
			string language = entry.language ?? "";
			SuggestIdFromCues(ctx, entry, out string free, out string taken);


			if (!string.IsNullOrEmpty(free))
				return RegistryFinding.Fixable(MessageType.Warning,
					"Entry ID Matches No " + AudioTitle + ", Cues Do",
					"No " + AudioNoun + " named '" + clipId + "' exists in this project, but this entry's " +
					"cues are named after '" + free + "', which is one. Nothing will reach this " +
					"entry under its current ID.",
					"Fix",
					"Choose between correcting the entry ID to '" + free + "' and removing the entry.",
					() => FixUnbackedClip(ctx, group, clipId, language, free),
					kind: FixKind.Choice,
					applyDefault: () => RekeyToMatchFile(group, clipId, language, free, ctx.Refresh),
					defaultReversible: true);


			if (!string.IsNullOrEmpty(taken))
				return RegistryFinding.Fixable(MessageType.Warning,
					"Entry ID Matches No " + AudioTitle + ", Cue's " + AudioTitle + " Is Taken",
					"No " + AudioNoun + " named '" + clipId + "' exists in this project. This entry's cues " +
					"are named after '" + taken + "', which is one, but another entry already serves " +
					"it. Nothing will reach this entry and it cannot take that ID.",
					"Remove Entry",
					"Removes this entry. No cue is deleted, and undo restores it.",
					() => RemoveDuplicate(group, clipId, language, ctx.Refresh));


			return RegistryFinding.Fixable(MessageType.Warning,
				"Entry ID & Cue(s) Match No " + AudioTitle,
				"No " + AudioNoun + " named '" + clipId + "' exists in this project, and this entry's cues " +
				"are not named after one either, so nothing will reach it. The " + AudioNoun + " may still " +
				"be to come.",
				"Remove Entry",
				"Removes this entry. No cue is deleted, and undo restores it.",
				() => RemoveDuplicate(group, clipId, language, ctx.Refresh));
		}




		private static void SuggestIdFromCues(AuditContext ctx, RegistryGroup.ClipEntry entry,
			out string free, out string taken)
		{
			free = null;
			taken = null;

			foreach (var asset in ArtifactsOf(entry))
			{
				if (!TryDeriveArtifact(asset.name, out string stem, out _)) continue;
				if (!ctx.IsClipBacked(stem)) continue;

				if (ctx.OwnerOfClip.ContainsKey(new CueKey(stem, entry.language)))
				{
					if (taken == null) taken = stem;
					continue;
				}

				free = stem;
				return;
			}
		}




		private static bool TryFindCueNamed(string assetName, RegistryModel.Artifact artifact,
			out TextAsset found)
		{
			found = null;
			if (string.IsNullOrEmpty(assetName)) return false;

			foreach (var guid in AssetDatabase.FindAssets(assetName + " t:TextAsset"))
			{
				string path = AssetDatabase.GUIDToAssetPath(guid);


				if (!string.Equals(Path.GetFileNameWithoutExtension(path), assetName,
					StringComparison.OrdinalIgnoreCase))
					continue;

				var candidate = AssetDatabase.LoadAssetAtPath<TextAsset>(path);
				if (candidate == null) continue;

				bool valid = artifact == RegistryModel.Artifact.Neural
					? CueJsonSniff.IsNeuralCue(candidate)
					: CueJsonSniff.IsPhonemeOrEmotionCue(candidate);
				if (!valid) continue;

				found = candidate;
				return true;
			}
			return false;
		}

		private void AssignReplacementCue(ArtifactRef target, TextAsset replacement, Action refresh)
		{
			_model.AssignArtifact(target.group, target.clipId, target.language, target.artifact, replacement);
			refresh();
			Repaint();
		}


		private static IEnumerable<TextAsset> ArtifactsOf(RegistryGroup.ClipEntry entry)
		{
			if (entry.phoneme != null) yield return entry.phoneme;
			if (entry.emotion != null) yield return entry.emotion;
			if (entry.neural != null) yield return entry.neural;
		}









		private RegistryFinding BuildNameMismatchFinding(AuditContext ctx, ArtifactRef here,
			TextAsset asset, string expectedSuffix, bool suffixOk)
		{
			string clipId = here.clipId;
			string expected = clipId + expectedSuffix;
			string stem = suffixOk
				? asset.name.Substring(0, asset.name.Length - expectedSuffix.Length)
				: null;

			bool stemBacked = !string.IsNullOrEmpty(stem) && ctx.IsClipBacked(stem);
			bool hasReplacement = TryFindCueNamed(expected, here.artifact, out TextAsset replacement);
			var fileAsset = asset;
			var slotRef = here;


			if (!stemBacked)
				return hasReplacement
					? RegistryFinding.Fixable(MessageType.Warning,
						"Entry ID Matches " + AudioTitle + ", Cues Don't",
						"Cue '" + asset.name + "' doesn't follow entry ID '" + clipId + "', which " +
						"is an " + AudioNoun + " in this project. A cue named '" + expected + "' already " +
						"exists, so this slot is pointing at the wrong one.",
						"Assign The Matching Cue",
						"Points this slot at '" + expected + "'. Nothing on disk moves, and undo " +
						"restores the old assignment.",
						() => AssignReplacementCue(slotRef, replacement, ctx.Refresh))
					: RegistryFinding.Fixable(MessageType.Warning,
						"Entry ID Matches " + AudioTitle + ", Cues Don't",
						"Cue '" + asset.name + "' doesn't follow entry ID '" + clipId + "', which " +
						"is an " + AudioNoun + " in this project. No cue named '" + expected + "' exists.",
						"Rename Cue",
						"Renames the cue to '" + expected + "'. This renames a file on disk.",
						() => RenameCueFile(fileAsset, expected, ctx.Refresh),
						kind: FixKind.Filesystem,
						applyDefault: () => RenameCueFile(fileAsset, expected, ctx.Refresh));


			return RegistryFinding.Fixable(MessageType.Warning,
				"Entry ID & Cue(s) Match Different " + AudioTitle,
				"Cue '" + asset.name + "' doesn't follow the expected '" + expected + "' name, and " +
				"both names match " + AudioNounPlural + " in this project, so this cue may belong to the other one.",
				"Fix",
				"Pick whether the cue or the entry ID changes.",
				() => FixNameMismatch(ctx, slotRef, fileAsset, expectedSuffix, suffixOk),
				kind: FixKind.Choice,




				applyDefault: hasReplacement
					? (Action)(() => AssignReplacementCue(slotRef, replacement, ctx.Refresh))
					: () => RenameCueFile(fileAsset, expected, ctx.Refresh),
				defaultReversible: hasReplacement);
		}



		private void FixUnbackedClip(AuditContext ctx, RegistryGroup group, string clipId, string language,
			string suggested)
		{
			var options = new List<RegistryChoicePrompt.Option>
			{
				new RegistryChoicePrompt.Option(
					"Change the entry ID to '" + suggested + "'",
					"That ID does match an " + AudioNoun + " in this project, and it is what this entry's " +
					"own cues are named after. Undo restores the old ID.",
					() => RekeyToMatchFile(group, clipId, language, suggested, ctx.Refresh)),

				new RegistryChoicePrompt.Option(
					"Remove the entry",
					"Drops it from the registry. No cue is deleted, and undo restores it.",
					() => RemoveDuplicate(group, clipId, language, ctx.Refresh)),
			};

			RegistryChoicePrompt.Show("Entry ID Matches No " + AudioTitle + ", Cues Do",
				"Entry ID '" + clipId + "' matches no " + AudioNoun + ", but this entry's cues are named " +
				"after '" + suggested + "', which is one. Either the ID was never corrected, or " +
				"these cues belong somewhere else.",
				options);
		}










		private void FixDeadGroup(string key, Action refresh)
		{
			FaceCueEditorDrawers.ShowConfirmDialog("Remove Dead Group",
				"Remove the entry for missing group '" + key + "'? No asset is deleted, " +
				"it's already gone.",
				"Remove", "Cancel",
				() =>
				{
					_model.RemoveStreamableDescriptor(key);
					refresh();
					Repaint();
				},
				destructive: true);
		}

		private void FixRegistryOutsideResources(Action refresh)
		{
			var options = new List<RegistryChoicePrompt.Option>();

			string dir = FaceCuePaths.CanonicalResourcesDir;
			if (!string.IsNullOrEmpty(dir))
				options.Add(new RegistryChoicePrompt.Option(
					"Move the registry under Resources",
					"Moves the registry asset into " + dir + " and the streamable groups keep " +
					"working. This moves a file on disk, undo will not bring it back.",
					() => MoveRegistryIntoResources(dir, refresh)));

			options.Add(new RegistryChoicePrompt.Option(
				"Fold the streamable groups into Auto-Load",
				"Moves every streamable entry into the Auto-Load group and deletes the group assets. " +
				"The cues all load with the registry from then on, which costs memory on a big set.",
				() => FoldStreamablesIntoAutoLoad(refresh)));

			RegistryChoicePrompt.Show("Registry Not Under Resources",
				"This registry sits outside a Resources/ folder, so its streamable groups can't be " +
				"found in a build. Either the registry moves, or the streaming goes.",
				options);
		}

		private void MoveRegistryIntoResources(string dir, Action refresh)
		{
			string from = AssetDatabase.GetAssetPath(_registry);
			if (string.IsNullOrEmpty(from)) return;

			FaceCueEditorDrawers.ShowConfirmDialog("Move the Registry",
				"Move '" + Path.GetFileName(from) + "' into " + dir + "?\n\n" +
				"This moves a file on disk. Undo will not bring it back.",
				"Move", "Cancel",
				() =>
				{
					EnsureFolder(dir);
					string to = AssetDatabase.GenerateUniqueAssetPath(dir + "/" + Path.GetFileName(from));
					string error = AssetDatabase.MoveAsset(from, to);
					if (!string.IsNullOrEmpty(error))
					{
						FaceCueConsole.Error(
							"Cue Registry Not Moved.",
							"Unity refused to move " + FaceCueConsole.Value(from) + ", so the registry stays where it " +
							"was. Unity reported: " + FaceCueConsole.Value(error),
							null);
						return;
					}
					AssetDatabase.SaveAssets();
					refresh();
					Repaint();
				},
				destructive: true);
		}

		private void FoldStreamablesIntoAutoLoad(Action refresh)
		{
			var auto = _registry.AutoLoadGroup;
			if (auto == null) return;



			var keys = new List<string>(_registry.StreamableGroupKeys);

			FaceCueEditorDrawers.ShowConfirmDialog("Fold Streamable Groups In",
				"Move every clip from " + keys.Count + " streamable group(s) into the Auto-Load " +
				"group and delete the group assets?\n\n" +
				"No cue is deleted. The entries move as one undo step, but the group .asset " +
				"files go to the Unity trash and undo will not bring those back.",
				"Fold In", "Cancel",
				() =>
				{
					using (_model.BeginBatch("Fold Streamable Groups In"))
						foreach (var key in keys)
						{
							var group = _registry.LoadGroup(key);
							if (group == null)
							{
								_model.RemoveStreamableDescriptor(key);
								continue;
							}

							var moving = new List<(string clipId, string language)>();
							foreach (var entry in group.Entries) moving.Add((entry.clipId, entry.language));
							foreach (var (clipId, language) in moving) _model.RehomeEntry(group, auto, clipId, language);

							_model.DeleteStreamableGroup(group, key);
						}
					refresh();
					Repaint();
				},
				destructive: true);
		}

		private void FixDuplicateClip(string clipId, string language, GroupSlot first, GroupSlot second, Action refresh)
		{
			RegistryChoicePrompt.Show("Entry ID In Two Groups",
				"Entry ID '" + clipId + "'" + InLanguage(language) + " is listed in both groups. An entry belongs to one " +
				"group, so the copy in the other is removed. Its cues are not touched either way.",
				new List<RegistryChoicePrompt.Option>
				{
					new RegistryChoicePrompt.Option(
						"Keep it in " + GroupDisplayName(first),
						"Removes the entry from " + GroupDisplayName(second) + ".",
						() => RemoveDuplicate(second.group, clipId, language, refresh)),
					new RegistryChoicePrompt.Option(
						"Keep it in " + GroupDisplayName(second),
						"Removes the entry from " + GroupDisplayName(first) + ".",
						() => RemoveDuplicate(first.group, clipId, language, refresh)),
				});
		}

#if FACECUE_ADDRESSABLES



		private void DropAddressableEntry(TextAsset asset, Action refresh)
		{
			if (!RegistryEditorShared.RemoveFromAddressables(asset))
				FaceCueConsole.Warning(
					"No Addressable Entry for " + FaceCueConsole.Value(asset.name) + ".",
					"The cue file is not in Addressables, so there was nothing to remove. The registry serves it.",
					asset);
			refresh();
			Repaint();
		}
#endif

		private void RemoveDuplicate(RegistryGroup group, string clipId, string language, Action refresh)
		{
			_model.RemoveEntry(group, clipId, language);
			refresh();
			Repaint();
		}

		private void FixNameMismatch(AuditContext ctx, ArtifactRef here, TextAsset asset,
			string expectedSuffix, bool suffixOk)
		{
			var group = here.group;
			string clipId = here.clipId;
			string expected = clipId + expectedSuffix;
			var options = new List<RegistryChoicePrompt.Option>();



			if (TryFindCueNamed(expected, here.artifact, out TextAsset replacement))
				options.Add(new RegistryChoicePrompt.Option(
					"Assign the cue named '" + expected + "'",
					"That cue already exists, so this slot points at it instead. Nothing on disk " +
					"moves, and undo restores the old assignment.",
					() => AssignReplacementCue(here, replacement, ctx.Refresh)));
			else
				options.Add(new RegistryChoicePrompt.Option(
					"Rename the cue to '" + expected + "'",
					"Renames the cue on disk so it follows the entry ID. Undo will not bring the " +
					"old name back.",
					() => RenameCueFile(asset, expected, ctx.Refresh)));



			if (suffixOk)
			{
				string stem = asset.name.Substring(0, asset.name.Length - expectedSuffix.Length);
				if (!string.IsNullOrEmpty(stem) && !RegistryModel.HoldsEntry(group, stem, here.language))
					options.Add(new RegistryChoicePrompt.Option(
						"Change the entry ID to '" + stem + "'",
						"Changes the entry ID to follow the cue. Nothing on disk moves, and undo " +
						"restores the old ID.",
						() => RekeyToMatchFile(group, clipId, here.language, stem, ctx.Refresh)));
			}

			RegistryChoicePrompt.Show("Entry ID & Cue(s) Match Different " + AudioTitle,
				"The entry ID is '" + clipId + "' but its cue is '" + asset.name + "'. Both name " +
				AudioNounPlural + " in this project, so either side can be the one that moves.",
				options);
		}

		private void RekeyToMatchFile(RegistryGroup group, string clipId, string language, string stem, Action refresh)
		{
			_model.RekeyEntry(group, clipId, language, stem);
			refresh();
			Repaint();
		}

		private void RenameCueFile(TextAsset asset, string newName, Action refresh)
		{
			string path = AssetDatabase.GetAssetPath(asset);
			if (string.IsNullOrEmpty(path)) return;

			FaceCueEditorDrawers.ShowConfirmDialog("Rename the Cue",
				"Rename '" + asset.name + "' to '" + newName + "'?\n\n" +
				"This renames a file on disk. Undo will not bring the old name back.",
				"Rename", "Cancel",
				() =>
				{
					string error = AssetDatabase.RenameAsset(path, newName);
					if (!string.IsNullOrEmpty(error))
					{
						FaceCueConsole.Error(
							"Cue File Not Renamed to " + FaceCueConsole.Value(newName) + ".",
							"Unity refused to rename " + FaceCueConsole.Value(path) + ", so it keeps its old name. Unity " +
							"reported: " + FaceCueConsole.Value(error),
							null);
						return;
					}
					AssetDatabase.SaveAssets();
					refresh();
					Repaint();
				},
				destructive: true);
		}



		private void FixCueUnderResources(TextAsset asset, Action refresh)
		{
			string path = AssetDatabase.GetAssetPath(asset);
			if (string.IsNullOrEmpty(path)) return;

			string picked = EditorUtility.OpenFolderPanel(
				"Move the cue out of Resources", Application.dataPath, string.Empty);
			if (string.IsNullOrEmpty(picked)) return;

			string folder = ToProjectRelativeFolder(picked);
			if (folder == null)
			{
				FaceCueEditorDrawers.ShowInfoDialog("That folder is outside the project",
					"Pick a folder inside this project's Assets folder.");
				return;
			}
			if (PathHasResourcesSegment(folder))
			{
				FaceCueEditorDrawers.ShowInfoDialog("That folder is also under Resources",
					"Being under a Resources/ folder is the thing this fixes. Pick one outside it.");
				return;
			}

			string to = AssetDatabase.GenerateUniqueAssetPath(folder + "/" + Path.GetFileName(path));
			string error = AssetDatabase.MoveAsset(path, to);
			if (!string.IsNullOrEmpty(error))
			{
				FaceCueConsole.Error(
					"Cue File Not Moved.",
					"Unity refused to move " + FaceCueConsole.Value(path) + ", so it stays where it was. Unity reported: " +
					FaceCueConsole.Value(error),
					null);
				return;
			}
			AssetDatabase.SaveAssets();
			refresh();
			Repaint();
		}



		private static string ToProjectRelativeFolder(string absolute)
		{
			string root = Application.dataPath.Replace('\\', '/');
			string norm = absolute.Replace('\\', '/');
			if (string.Equals(norm, root, StringComparison.OrdinalIgnoreCase)) return "Assets";
			if (!norm.StartsWith(root + "/", StringComparison.OrdinalIgnoreCase)) return null;
			return "Assets" + norm.Substring(root.Length);
		}

		private void FixSharedAsset(ArtifactRef first, ArtifactRef second, TextAsset asset, Action refresh)
		{
			RegistryChoicePrompt.Show("One Cue, Two Entries",
				"Cue '" + asset.name + "' is assigned to two entries, so Unity packs it twice. The " +
				"entry that gives it up keeps everything else it holds.",
				new List<RegistryChoicePrompt.Option>
				{
					new RegistryChoicePrompt.Option(
						"Keep it on " + first.Tag,
						"Clears the " + second.artifact + " slot on " + second.Tag + ".",
						() => ClearArtifactSlot(second, refresh)),
					new RegistryChoicePrompt.Option(
						"Keep it on " + second.Tag,
						"Clears the " + first.artifact + " slot on " + first.Tag + ".",
						() => ClearArtifactSlot(first, refresh)),
				});
		}

		private void ClearArtifactSlot(ArtifactRef target, Action refresh)
		{
			_model.ClearArtifact(target.group, target.clipId, target.language, target.artifact);
			refresh();
			Repaint();
		}

#if FACECUE_ADDRESSABLES
		private void FixAddressableDuplicate(ArtifactRef slotRef, TextAsset asset,
			string addressableGroup, Action refresh)
		{
			RegistryChoicePrompt.Show("Cue Also In Addressables",
				"Cue '" + asset.name + "' is referenced here and also tracked by Addressable group '" +
				(addressableGroup ?? "?") + "', so it loads twice. One of the two routes has to go.",
				new List<RegistryChoicePrompt.Option>
				{
					new RegistryChoicePrompt.Option(
						"Keep the registry, drop the Addressable",
						"Removes the Addressable entry. The registry serves this cue from then on.",
						() =>
						{
							if (!RegistryEditorShared.RemoveFromAddressables(asset))
								FaceCueConsole.Warning(
									"No Addressable Entry for " + FaceCueConsole.Value(asset.name) + ".",
									"The cue file is not in Addressables, so there was nothing to remove. The registry " +
									"serves it.",
									asset);
							refresh();
							Repaint();
						}),
					new RegistryChoicePrompt.Option(
						"Keep the Addressable, drop the registry slot",
						"Clears this cue's slot on '" + slotRef.clipId + "'. Addressables serves it from then on.",
						() => ClearArtifactSlot(slotRef, refresh)),
				});
		}
#endif



		[CreanceFougere(mesonBetelgeuse)] private const string EndpaperFolioFomalhautHypha = "No attempt may be made to derive the source of the compiled parts.";



		private static string ResourcesKeyFromPath(string assetPath)
		{
			if (string.IsNullOrEmpty(assetPath)) return null;
			assetPath = assetPath.Replace('\\', '/');
			const string Marker = "/Resources/";
			int i = assetPath.IndexOf(Marker, StringComparison.Ordinal);
			if (i < 0) return null;
			string after = assetPath.Substring(i + Marker.Length);
			int dot = after.LastIndexOf('.');
			return dot >= 0 ? after.Substring(0, dot) : after;
		}

		private static void EnsureFolder(string assetFolder)
		{
			if (string.IsNullOrEmpty(assetFolder) || AssetDatabase.IsValidFolder(assetFolder)) return;
			var parts = assetFolder.Replace('\\', '/').Split('/');
			string acc = parts[0];
			for (int i = 1; i < parts.Length; i++)
			{
				string next = acc + "/" + parts[i];
				if (!AssetDatabase.IsValidFolder(next))
					AssetDatabase.CreateFolder(acc, parts[i]);
				acc = next;
			}
		}
	}
}
#endif
