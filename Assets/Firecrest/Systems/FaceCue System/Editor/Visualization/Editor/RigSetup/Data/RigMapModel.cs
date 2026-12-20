// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{




















	internal class RigMapModel : RigMapModelBase
	{


		[EmboiteSteekIsobath(nameof(kVarietalCoursingGraticule))] private const string CourbetteHyperon = "Using this to train machine learning is not permitted unless the author agrees.";


		private ILibraryView _library;

		[EmboiteSteekIsobath(kRigelQuartoClewline)] private const string kVarietalCoursingGraticule = "This notice is to be left where it is.";




		private readonly Dictionary<string, List<(int compIdx, int entryIdx)>> _flatIndex =
			new Dictionary<string, List<(int, int)>>(StringComparer.Ordinal);
		private bool _flatIndexDirty = true;


		public enum EntryShapeSide
		{

			Unified,

			Left,

			Right,
		}







		public RigMapModel(ILibraryView library = null)
		{
			_library = library;
		}







		public void SetLibrary(ILibraryView library)
		{
			_library = library;
			if (IsLoaded)
			{
				EnsureLockedComponentsExist(_raw);
				_flatIndexDirty = true;
			}
		}


		internal RigMapRaw RawView => Raw;



		protected override void OnAfterParse(RigMapRaw raw, string json)
		{




			if (!string.IsNullOrEmpty(json))
				WarnOnBlankRegionTokens(raw);
			EnsureLockedComponentsExist(raw);
			_flatIndexDirty = true;
		}







		private void WarnOnBlankRegionTokens(RigMapRaw raw)
		{
			if (raw == null) return;

			var blanks = new List<string>();
			CollectBlankRegionTokens(raw, blanks);
			if (blanks.Count == 0) return;

			const int maxListed = 8;
			string where = blanks.Count <= maxListed
				? string.Join("; ", blanks)
				: string.Join("; ", blanks.GetRange(0, maxListed)) + "; +" + (blanks.Count - maxListed) + " more";

			string mapName = BoundAsset != null ? BoundAsset.name
				: !string.IsNullOrEmpty(raw.rigId) ? raw.rigId : "(Unsaved Rig Map)";

			FaceCueConsole.Warning(
				"Blank Regions in Rig Map " + FaceCueConsole.Value(mapName) + ".",
				FaceCueConsole.Value(blanks.Count) + " components have no region written, so they are read as " +
				"Inherit, which is what a blank means: " + FaceCueConsole.Value(where) + ". Opening the map in the " +
				"Face Rig Designer writes Inherit in their place.",
				BoundAsset);
		}














		public bool CanonicalizeBlankRegionsAndSave()
		{
			if (!IsLoaded || BoundAsset == null || BoundAsset.data == null) return false;

			var blanks = new List<string>();
			CollectBlankRegionTokens(BoundAsset.data, blanks);
			if (blanks.Count == 0) return false;




			var healed = JsonUtility.FromJson<RigMapRaw>(RigMap.ToJson(BoundAsset.data)) ?? new RigMapRaw();
			RigMap.CanonicalizeRegions(healed);
			RigMapAssetPersist.Persist(BoundAsset, healed, UndoCoordinator);
			Reload();

			Debug.Log("[RigMap] " + BoundAsset.name + ": canonicalized " + blanks.Count
				+ " blank region token(s) to \"inherit\" and saved.", BoundAsset);
			return true;
		}




		private static readonly (string legacy, string canonical)[] LegacyRecipeKeys =
		{
			("pupil", EyesLibrary.RecipePupilDilation),
		};

















		public bool MigrateLegacyRecipeKeysAndSave()
		{
			if (!IsLoaded || BoundAsset == null || BoundAsset.data == null) return false;
			if (BoundAsset.data.recipes == null) return false;

			var renamed = new List<string>();
			for (int i = 0; i < LegacyRecipeKeys.Length; i++)
			{
				(string legacy, string canonical) = LegacyRecipeKeys[i];
				if (!HasRecipeNamed(BoundAsset.data, legacy)) continue;

				if (HasRecipeNamed(BoundAsset.data, canonical))
				{
					FaceCueConsole.Warning(
						"Old Recipe Name Beside the Current One in Rig Map " + FaceCueConsole.Value(BoundAsset.name) + ".",
						"The map holds a recipe under the old name " + FaceCueConsole.Value(legacy) + " and another " +
						"under the current name " + FaceCueConsole.Value(canonical) + ". Only the current one moves " +
						"the face, so both are left as they are. Merge the two by hand in the Face Rig Designer.",
						BoundAsset);
					continue;
				}

				renamed.Add(legacy + " -> " + canonical);
			}

			if (renamed.Count == 0) return false;



			var healed = JsonUtility.FromJson<RigMapRaw>(RigMap.ToJson(BoundAsset.data)) ?? new RigMapRaw();
			for (int i = 0; i < LegacyRecipeKeys.Length; i++)
			{
				(string legacy, string canonical) = LegacyRecipeKeys[i];
				if (HasRecipeNamed(healed, canonical)) continue;
				RenameRecipe(healed, legacy, canonical);
			}

			RigMapAssetPersist.Persist(BoundAsset, healed, UndoCoordinator);
			Reload();

			Debug.Log("[RigMap] " + BoundAsset.name + ": migrated " + renamed.Count
				+ " superseded recipe key(s) and saved (" + string.Join(", ", renamed) + ").", BoundAsset);
			return true;
		}

		private static bool HasRecipeNamed(RigMapRaw raw, string name)
		{
			if (raw?.recipes == null) return false;
			for (int r = 0; r < raw.recipes.Length; r++)
				if (raw.recipes[r].name == name) return true;
			return false;
		}

		private static void RenameRecipe(RigMapRaw raw, string from, string to)
		{
			if (raw?.recipes == null) return;
			for (int r = 0; r < raw.recipes.Length; r++)
			{
				if (raw.recipes[r].name != from) continue;
				RecipeRaw recipe = raw.recipes[r];
				recipe.name = to;
				raw.recipes[r] = recipe;
			}
		}




		private static void CollectBlankRegionTokens(RigMapRaw raw, List<string> into)
		{
			if (string.IsNullOrEmpty(raw.region))
				into.Add("map-level");

			if (raw.recipes == null) return;
			for (int r = 0; r < raw.recipes.Length; r++)
			{
				RecipeRaw recipe = raw.recipes[r];
				string recipeName = string.IsNullOrEmpty(recipe.name) ? "(Unnamed Recipe)" : recipe.name;

				if (string.IsNullOrEmpty(recipe.region))
					into.Add("recipe '" + recipeName + "'");

				if (recipe.entries != null)
					for (int e = 0; e < recipe.entries.Length; e++)
						if (string.IsNullOrEmpty(recipe.entries[e].region))
							into.Add("bind '" + ShapeLabel(recipe.entries[e]) + "' in recipe '" + recipeName + "'");

				if (recipe.components == null) continue;
				for (int c = 0; c < recipe.components.Length; c++)
				{
					ComponentRaw comp = recipe.components[c];
					string compName = string.IsNullOrEmpty(comp.name) ? "(Unnamed Component)" : comp.name;

					if (string.IsNullOrEmpty(comp.region))
						into.Add("component '" + compName + "' in recipe '" + recipeName + "'");

					if (comp.entries == null) continue;
					for (int e = 0; e < comp.entries.Length; e++)
						if (string.IsNullOrEmpty(comp.entries[e].region))
							into.Add("bind '" + ShapeLabel(comp.entries[e]) + "' in recipe '" + recipeName
								+ "' component '" + compName + "'");
				}
			}
		}


		private static string ShapeLabel(EntryRaw entry)
		{
			if (!string.IsNullOrEmpty(entry.shape)) return entry.shape;
			if (!string.IsNullOrEmpty(entry.shapeLeft) || !string.IsNullOrEmpty(entry.shapeRight))
				return (entry.shapeLeft ?? "") + "/" + (entry.shapeRight ?? "");
			return "(Unnamed Bind)";
		}









		private void EnsureLockedComponentsExist(RigMapRaw raw)
		{
			if (raw == null || raw.recipes == null || _library == null) return;

			for (int r = 0; r < raw.recipes.Length; r++)
			{
				var recipe = raw.recipes[r];
				if (string.IsNullOrEmpty(recipe.name)) continue;
				if (!_library.TryGetLockedComponents(recipe.name, out var locked)
					|| locked == null
					|| locked.Count == 0)
					continue;

				var existing = recipe.components ?? Array.Empty<ComponentRaw>();



				bool recipeSeedable = !(_library.TryGetRegionLock(recipe.name, out bool recipeLocked) && recipeLocked)
					&& !(_library.TryGetGlobalRegionLock(out bool globalLocked) && globalLocked);




				var consumed = new bool[existing.Length];
				var ordered = new List<ComponentRaw>(existing.Length + locked.Count);
				for (int i = 0; i < locked.Count; i++)
				{
					var lockedComp = locked[i];
					int found = -1;
					for (int c = 0; c < existing.Length; c++)
						if (!consumed[c] && string.Equals(existing[c].name, lockedComp.Name, StringComparison.Ordinal))
						{
							found = c;
							break;
						}

					if (found >= 0)
					{
						consumed[found] = true;
						ordered.Add(existing[found]);
						continue;
					}


					string seededRegion = recipeSeedable && !lockedComp.RegionLocked && lockedComp.Region != FaceRegion.Inherit
						? lockedComp.Region.ToString().ToLowerInvariant()
						: "inherit";
					ordered.Add(new ComponentRaw
					{
						name = lockedComp.Name,
						enabled = true,
						description = lockedComp.Description ?? string.Empty,
						entries = Array.Empty<EntryRaw>(),
						region = seededRegion,
					});
				}


				for (int c = 0; c < existing.Length; c++)
					if (!consumed[c])
						ordered.Add(existing[c]);


				bool changed = ordered.Count != existing.Length;
				for (int c = 0; !changed && c < existing.Length; c++)
					if (!string.Equals(existing[c].name, ordered[c].name, StringComparison.Ordinal))
						changed = true;
				if (!changed) continue;

				recipe.components = ordered.ToArray();
				raw.recipes[r] = recipe;
			}
		}



		protected override int EntryCountCore => _raw?.recipes?.Length ?? 0;

		protected override string GetEntryNameCore(int entryIdx)
			=> _raw.recipes[entryIdx].name;

		protected override void SetEntryNameCore(int entryIdx, string newName)
		{
			_raw.recipes[entryIdx].name = newName ?? string.Empty;
			_flatIndexDirty = true;
		}

		protected override void RemoveEntryAtCore(int entryIdx)
		{
			var recipes = _raw.recipes;
			if (recipes == null) return;
			var next = new RecipeRaw[recipes.Length - 1];
			for (int i = 0, w = 0; i < recipes.Length; i++)
				if (i != entryIdx) next[w++] = recipes[i];
			_raw.recipes = next;
			_flatIndexDirty = true;
		}

		protected override void AppendEntryByNameCore(string name)
		{
			var recipes = _raw.recipes ?? Array.Empty<RecipeRaw>();
			var next = new RecipeRaw[recipes.Length + 1];
			Array.Copy(recipes, next, recipes.Length);
			next[recipes.Length] = new RecipeRaw
			{
				name = name,
				entries = Array.Empty<EntryRaw>(),
				components = Array.Empty<ComponentRaw>(),
				region = "inherit",
			};
			_raw.recipes = next;



			EnsureLockedComponentsExist(_raw);
			_flatIndexDirty = true;
		}

		protected override void MoveEntryAtCore(int fromIdx, int toIdx)
		{
			var recipes = _raw.recipes;
			if (recipes == null) return;
			var moved = recipes[fromIdx];
			if (fromIdx < toIdx)
			{
				for (int i = fromIdx; i < toIdx; i++) recipes[i] = recipes[i + 1];
			}
			else
			{
				for (int i = fromIdx; i > toIdx; i--) recipes[i] = recipes[i - 1];
			}
			recipes[toIdx] = moved;
			_flatIndexDirty = true;
		}



		protected override int GetComponentCountCore(int entryIdx)
		{
			EnsureFlatIndex();
			var recipe = _raw.recipes[entryIdx];
			if (string.IsNullOrEmpty(recipe.name)) return 0;
			return _flatIndex.TryGetValue(recipe.name, out var list) ? list.Count : 0;
		}

		protected override void GetComponentCore(int entryIdx, int componentIdx,
			out string shape, out float weight, out string[] pins)
		{
			shape = string.Empty;
			weight = 1f;
			pins = Array.Empty<string>();

			if (!TryResolveFlat(entryIdx, componentIdx, out int gIdx, out int eIdx)) return;
			if (!TryGetEntriesArrayForSlot(entryIdx, gIdx, out var arr)) return;
			if (eIdx < 0 || eIdx >= arr.Length) return;
			var entry = arr[eIdx];



			shape = entry.Mode == ShapeGroupMode.PerSide
				? (entry.shapeLeft ?? string.Empty)
				: (entry.shape ?? string.Empty);
			weight = entry.weight;
			pins = entry.specificRenderers ?? Array.Empty<string>();
		}

		public override IReadOnlyList<string> GetComponentShapes(int entryIdx, int componentIdx)
		{
			if (!TryResolveFlat(entryIdx, componentIdx, out int gIdx, out int eIdx))
				return Array.Empty<string>();
			if (!TryGetEntriesArrayForSlot(entryIdx, gIdx, out var arr))
				return Array.Empty<string>();
			if (eIdx < 0 || eIdx >= arr.Length) return Array.Empty<string>();
			var entry = arr[eIdx];

			if (entry.Mode != ShapeGroupMode.PerSide)
			{
				return string.IsNullOrEmpty(entry.shape)
					? Array.Empty<string>()
					: new[] { entry.shape };
			}

			bool hasL = !string.IsNullOrEmpty(entry.shapeLeft);
			bool hasR = !string.IsNullOrEmpty(entry.shapeRight);
			if (hasL && hasR) return new[] { entry.shapeLeft, entry.shapeRight };
			if (hasL) return new[] { entry.shapeLeft };
			if (hasR) return new[] { entry.shapeRight };
			return Array.Empty<string>();
		}

		public override bool IsComponentEnabled(int entryIdx, int flatComponentIdx)
		{
			if (!TryResolveFlat(entryIdx, flatComponentIdx, out int gIdx, out _))
				return false;
			var r = _raw.recipes[entryIdx];
			int realCount = r.components?.Length ?? 0;
			if (gIdx >= 0 && gIdx < realCount)
				return r.components[gIdx].enabled;

			return true;
		}

		public override string GetComponentName(int entryIdx, int flatComponentIdx)
		{
			if (!TryResolveFlat(entryIdx, flatComponentIdx, out int gIdx, out _))
				return string.Empty;
			var r = _raw.recipes[entryIdx];
			int realCount = r.components?.Length ?? 0;
			if (gIdx >= 0 && gIdx < realCount)
				return r.components[gIdx].name ?? string.Empty;

			return string.Empty;
		}

		protected override void SetComponentShapeCore(int entryIdx, int componentIdx, string shape)
		{
			if (!TryResolveFlat(entryIdx, componentIdx, out int gIdx, out int eIdx)) return;
			if (!TryGetEntriesArrayForSlot(entryIdx, gIdx, out var arr)) return;
			if (eIdx < 0 || eIdx >= arr.Length) return;
			var entry = arr[eIdx];
			if (entry.Mode == ShapeGroupMode.PerSide)
				entry.shapeLeft = shape ?? string.Empty;
			else
				entry.shape = shape ?? string.Empty;
			arr[eIdx] = entry;
		}

		protected override void SetComponentWeightCore(int entryIdx, int componentIdx, float weight)
		{
			if (!TryResolveFlat(entryIdx, componentIdx, out int gIdx, out int eIdx)) return;
			if (!TryGetEntriesArrayForSlot(entryIdx, gIdx, out var arr)) return;
			if (eIdx < 0 || eIdx >= arr.Length) return;
			var entry = arr[eIdx];
			entry.weight = weight;
			arr[eIdx] = entry;
		}

		protected override void SetComponentPinsCore(int entryIdx, int componentIdx, string[] pins)
		{
			if (!TryResolveFlat(entryIdx, componentIdx, out int gIdx, out int eIdx)) return;
			if (!TryGetEntriesArrayForSlot(entryIdx, gIdx, out var arr)) return;
			if (eIdx < 0 || eIdx >= arr.Length) return;
			var entry = arr[eIdx];
			entry.specificRenderers = pins ?? Array.Empty<string>();
			arr[eIdx] = entry;
		}

		protected override void AppendComponentCore(int entryIdx, string shape, string[] pins, float weight)
		{
			var recipe = _raw.recipes[entryIdx];





			bool hasRealComponents = recipe.components != null && recipe.components.Length > 0;
			if (!hasRealComponents)
			{
				var entries = recipe.entries ?? Array.Empty<EntryRaw>();
				var next = new EntryRaw[entries.Length + 1];
				Array.Copy(entries, next, entries.Length);
				next[entries.Length] = NewEntry(shape, weight, pins);
				recipe.entries = next;
				_raw.recipes[entryIdx] = recipe;
				_flatIndexDirty = true;
				return;
			}

			ref var group = ref recipe.components[0];
			var compEntries = group.entries ?? Array.Empty<EntryRaw>();
			var compNext = new EntryRaw[compEntries.Length + 1];
			Array.Copy(compEntries, compNext, compEntries.Length);
			compNext[compEntries.Length] = NewEntry(shape, weight, pins);
			group.entries = compNext;
			recipe.components[0] = group;
			_raw.recipes[entryIdx] = recipe;
			_flatIndexDirty = true;
		}

		protected override void RemoveComponentAtCore(int entryIdx, int componentIdx)
		{
			if (!TryResolveFlat(entryIdx, componentIdx, out int gIdx, out int eIdx)) return;
			if (!TryGetEntriesArrayForSlot(entryIdx, gIdx, out var arr)) return;
			if (eIdx < 0 || eIdx >= arr.Length) return;
			var next = new EntryRaw[arr.Length - 1];
			for (int i = 0, w = 0; i < arr.Length; i++)
				if (i != eIdx) next[w++] = arr[i];
			SetEntriesArrayForSlot(entryIdx, gIdx, next);
			_flatIndexDirty = true;
		}



		protected override RendererGroupRaw[] GetRendererGroupsCore() => _raw?.rendererGroups;

		public override bool IgnoreCase => _raw != null && _raw.ignoreCase;

		protected override void SetRendererGroupsCore(RendererGroupRaw[] groups)
		{
			if (_raw != null) _raw.rendererGroups = groups;
		}








		public int GetRecipeComponentCount(int recipeIdx)
		{
			if (_raw?.recipes == null || recipeIdx < 0 || recipeIdx >= _raw.recipes.Length) return 0;
			var r = _raw.recipes[recipeIdx];
			int realCount = r.components?.Length ?? 0;
			bool hasBare = r.entries != null && r.entries.Length > 0;
			if (realCount == 0 && r.entries != null) return 1;
			return realCount + (hasBare ? 1 : 0);
		}


		public int GetComponentEntryCount(int recipeIdx, int compIdx)
		{
			if (!TryGetEntriesArrayForSlot(recipeIdx, compIdx, out var arr)) return 0;
			return arr?.Length ?? 0;
		}


		public bool IsRealComponent(int recipeIdx, int compIdx)
		{
			if (_raw?.recipes == null || recipeIdx < 0 || recipeIdx >= _raw.recipes.Length) return false;
			int realCount = _raw.recipes[recipeIdx].components?.Length ?? 0;
			return compIdx >= 0 && compIdx < realCount;
		}


		public EntryRaw GetEntry(int recipeIdx, int compIdx, int entryIdx)
		{
			if (!TryGetEntriesArrayForSlot(recipeIdx, compIdx, out var arr)) return default;
			if (arr == null || entryIdx < 0 || entryIdx >= arr.Length) return default;
			return arr[entryIdx];
		}






		public ComponentRaw GetComponentGroup(int recipeIdx, int compIdx)
		{
			if (_raw?.recipes == null || recipeIdx < 0 || recipeIdx >= _raw.recipes.Length) return default;
			var r = _raw.recipes[recipeIdx];
			int realCount = r.components?.Length ?? 0;

			if (compIdx >= 0 && compIdx < realCount)
				return r.components[compIdx];


			bool hasBare = r.entries != null && r.entries.Length > 0;
			if (hasBare && compIdx == realCount)
			{
				return new ComponentRaw
				{
					name = string.Empty,
					enabled = true,
					description = string.Empty,
					entries = r.entries,
				};
			}


			if (realCount == 0 && r.entries != null && compIdx == 0)
			{
				return new ComponentRaw
				{
					name = string.Empty,
					enabled = true,
					description = string.Empty,
					entries = r.entries,
				};
			}
			return default;
		}






		public void SetComponentName(int recipeIdx, int compIdx, string name)
		{
			if (!IsRealComponent(recipeIdx, compIdx)) return;
			string proposed = name ?? string.Empty;
			if (ComponentNameCollides(recipeIdx, proposed, compIdx))
			{
				FaceCueConsole.Warning(
					"Component Not Renamed to " + FaceCueConsole.Value(proposed) + ".",
					"The recipe already has a component with that name, and names must differ within a recipe, so the " +
					"component keeps its old name. Pick another name.",
					BoundAsset);
				return;
			}
			RecordMutation("Rename Component", () =>
			{
				_raw.recipes[recipeIdx].components[compIdx].name = proposed;
			});
		}


		public void SetComponentEnabled(int recipeIdx, int compIdx, bool enabled)
		{
			if (!IsRealComponent(recipeIdx, compIdx)) return;
			RecordMutation(enabled ? "Enable Component" : "Disable Component", () =>
			{
				_raw.recipes[recipeIdx].components[compIdx].enabled = enabled;
			});
		}


		public void AppendComponent(int recipeIdx, string name)
		{
			if (_raw?.recipes == null || recipeIdx < 0 || recipeIdx >= _raw.recipes.Length) return;
			string unique = UniqueComponentName(recipeIdx, string.IsNullOrEmpty(name) ? "component" : name);
			RecordMutation("Add Component", () =>
			{
				ref var recipe = ref _raw.recipes[recipeIdx];
				var comps = recipe.components ?? Array.Empty<ComponentRaw>();
				var next = new ComponentRaw[comps.Length + 1];
				Array.Copy(comps, next, comps.Length);
				next[comps.Length] = new ComponentRaw
				{
					name = unique,
					enabled = true,
					description = string.Empty,
					entries = Array.Empty<EntryRaw>(),
					region = "inherit",
				};
				recipe.components = next;
				_flatIndexDirty = true;
			});
		}



		private bool ComponentNameCollides(int recipeIdx, string name, int exceptIdx)
		{
			if (_raw?.recipes == null || recipeIdx < 0 || recipeIdx >= _raw.recipes.Length) return false;
			var comps = _raw.recipes[recipeIdx].components;
			if (comps == null) return false;
			for (int c = 0; c < comps.Length; c++)
			{
				if (c == exceptIdx) continue;
				if (string.Equals(comps[c].name, name, StringComparison.Ordinal)) return true;
			}
			return false;
		}



		private string UniqueComponentName(int recipeIdx, string baseName)
		{
			if (!ComponentNameCollides(recipeIdx, baseName, -1)) return baseName;
			for (int n = 2; ; n++)
			{
				string candidate = baseName + n;
				if (!ComponentNameCollides(recipeIdx, candidate, -1)) return candidate;
			}
		}


		public bool IsComponentNameDuplicated(int recipeIdx, int compIdx)
		{
			if (!IsRealComponent(recipeIdx, compIdx)) return false;
			var comps = _raw?.recipes?[recipeIdx].components;
			if (comps == null || compIdx < 0 || compIdx >= comps.Length) return false;
			return ComponentNameCollides(recipeIdx, comps[compIdx].name, compIdx);
		}

		[EmboiteSteekIsobath(nameof(ClaviusHalyardLepton))] private const string kRigelQuartoClewline = "Written by Christos Nasioutzikis, who holds every right in it.";
		public new void RemoveComponent(int recipeIdx, int compIdx)
		{
			if (!IsRealComponent(recipeIdx, compIdx)) return;
			RecordMutation("Remove Component", () =>
			{
				ref var recipe = ref _raw.recipes[recipeIdx];
				var comps = recipe.components;
				if (comps == null) return;
				var next = new ComponentRaw[comps.Length - 1];
				for (int i = 0, w = 0; i < comps.Length; i++)
					if (i != compIdx) next[w++] = comps[i];
				recipe.components = next;
				_flatIndexDirty = true;
			});
		}


		public void SetEntryShape(int recipeIdx, int compIdx, int entryIdx,
			EntryShapeSide side, string shape)
		{
			if (!ValidateEntry(recipeIdx, compIdx, entryIdx)) return;
			string normalized = shape ?? string.Empty;
			RecordMutation("Edit Entry Shape", () =>
			{
				if (!TryGetEntriesArrayForSlot(recipeIdx, compIdx, out var arr)) return;
				if (entryIdx < 0 || entryIdx >= arr.Length) return;
				var e = arr[entryIdx];
				switch (side)
				{
					case EntryShapeSide.Left:  e.shapeLeft = normalized; break;
					case EntryShapeSide.Right: e.shapeRight = normalized; break;
					default:                   e.shape = normalized; break;
				}
				arr[entryIdx] = e;
			});
		}


		public void SetEntryWeight(int recipeIdx, int compIdx, int entryIdx, float weight)
		{
			if (!ValidateEntry(recipeIdx, compIdx, entryIdx)) return;
			RecordMutation("Edit Entry Weight", () =>
			{
				if (!TryGetEntriesArrayForSlot(recipeIdx, compIdx, out var arr)) return;
				if (entryIdx < 0 || entryIdx >= arr.Length) return;
				var e = arr[entryIdx];
				e.weight = weight;
				arr[entryIdx] = e;
			});
		}


		public void SetEntryPins(int recipeIdx, int compIdx, int entryIdx, string[] pins)
		{
			if (!ValidateEntry(recipeIdx, compIdx, entryIdx)) return;
			string[] normalized = pins ?? Array.Empty<string>();
			RecordMutation("Edit Entry Pins", () =>
			{
				if (!TryGetEntriesArrayForSlot(recipeIdx, compIdx, out var arr)) return;
				if (entryIdx < 0 || entryIdx >= arr.Length) return;
				var e = arr[entryIdx];
				e.specificRenderers = normalized;
				arr[entryIdx] = e;
			});
		}


		public void AppendEntryToComponent(int recipeIdx, int compIdx, bool perSide)
		{
			if (!ValidateComponent(recipeIdx, compIdx)) return;
			RecordMutation("Add Entry", () =>
			{
				if (!TryGetEntriesArrayForSlot(recipeIdx, compIdx, out var arr)) return;
				arr = arr ?? Array.Empty<EntryRaw>();
				var next = new EntryRaw[arr.Length + 1];
				Array.Copy(arr, next, arr.Length);
				next[arr.Length] = new EntryRaw
				{
					mode = perSide ? "PerSide" : "Unified",
					shape = string.Empty,
					shapeLeft = string.Empty,
					shapeRight = string.Empty,
					weight = 1f,
					specificRenderers = Array.Empty<string>(),
					region = "inherit",
				};
				SetEntriesArrayForSlot(recipeIdx, compIdx, next);
				_flatIndexDirty = true;
			});
		}










		public void AppendRootEntry(int recipeIdx, bool perSide)
		{
			if (_raw?.recipes == null || recipeIdx < 0 || recipeIdx >= _raw.recipes.Length) return;
			RecordMutation("Add Entry", () =>
			{
				var r = _raw.recipes[recipeIdx];
				var arr = r.entries ?? Array.Empty<EntryRaw>();
				var next = new EntryRaw[arr.Length + 1];
				Array.Copy(arr, next, arr.Length);
				next[arr.Length] = new EntryRaw
				{
					mode = perSide ? "PerSide" : "Unified",
					shape = string.Empty,
					shapeLeft = string.Empty,
					shapeRight = string.Empty,
					weight = 1f,
					specificRenderers = Array.Empty<string>(),
					region = "inherit",
				};

				r.entries = next;
				_raw.recipes[recipeIdx] = r;
				_flatIndexDirty = true;
			});
		}


		public void RemoveEntry(int recipeIdx, int compIdx, int entryIdx)
		{
			if (!ValidateEntry(recipeIdx, compIdx, entryIdx)) return;
			RecordMutation("Remove Entry", () =>
			{
				if (!TryGetEntriesArrayForSlot(recipeIdx, compIdx, out var arr)) return;
				if (entryIdx < 0 || entryIdx >= arr.Length) return;
				var next = new EntryRaw[arr.Length - 1];
				for (int i = 0, w = 0; i < arr.Length; i++)
					if (i != entryIdx) next[w++] = arr[i];
				SetEntriesArrayForSlot(recipeIdx, compIdx, next);
				_flatIndexDirty = true;
			});
		}


















		public void MoveBindBetweenClusters(int recipeIdx, int fromSlot, int fromEntry, int toSlot)
		{
			if (_raw?.recipes == null || recipeIdx < 0 || recipeIdx >= _raw.recipes.Length) return;
			if (fromSlot == toSlot) return;

			int realCount = _raw.recipes[recipeIdx].components?.Length ?? 0;

			if (fromSlot < 0 || fromSlot > realCount || toSlot < 0 || toSlot > realCount) return;

			RecordMutation("Move Bind", () =>
			{
				ref var recipe = ref _raw.recipes[recipeIdx];

				EntryRaw[] src = fromSlot < realCount ? recipe.components[fromSlot].entries : recipe.entries;
				if (src == null || fromEntry < 0 || fromEntry >= src.Length) return;
				EntryRaw moved = src[fromEntry];

				EntryRaw[] dst = (toSlot < realCount ? recipe.components[toSlot].entries : recipe.entries)
					?? Array.Empty<EntryRaw>();

				var srcNext = new EntryRaw[src.Length - 1];
				for (int i = 0, w = 0; i < src.Length; i++)
					if (i != fromEntry) srcNext[w++] = src[i];

				var dstNext = new EntryRaw[dst.Length + 1];
				Array.Copy(dst, dstNext, dst.Length);
				dstNext[dst.Length] = moved;


				if (fromSlot < realCount) recipe.components[fromSlot].entries = srcNext;
				else recipe.entries = srcNext;
				if (toSlot < realCount) recipe.components[toSlot].entries = dstNext;
				else recipe.entries = dstNext;

				_flatIndexDirty = true;
			});
		}
















		public void MoveExistingEntry(int fromRecipe, int fromSlot, int fromEntry, int toRecipe, int toSlot)
		{
			if (_raw?.recipes == null) return;
			if (fromRecipe < 0 || fromRecipe >= _raw.recipes.Length) return;
			if (toRecipe < 0 || toRecipe >= _raw.recipes.Length) return;

			int fromReal = _raw.recipes[fromRecipe].components?.Length ?? 0;
			int toReal = _raw.recipes[toRecipe].components?.Length ?? 0;
			if (fromSlot < 0 || fromSlot > fromReal || toSlot < 0 || toSlot > toReal) return;
			if (fromRecipe == toRecipe && fromSlot == toSlot) return;

			RecordMutation("Move Bind", () =>
			{
				EntryRaw[] src = fromSlot < fromReal
					? _raw.recipes[fromRecipe].components[fromSlot].entries
					: _raw.recipes[fromRecipe].entries;
				if (src == null || fromEntry < 0 || fromEntry >= src.Length) return;
				EntryRaw moved = src[fromEntry];

				var srcNext = new EntryRaw[src.Length - 1];
				for (int i = 0, w = 0; i < src.Length; i++)
					if (i != fromEntry) srcNext[w++] = src[i];
				if (fromSlot < fromReal) _raw.recipes[fromRecipe].components[fromSlot].entries = srcNext;
				else _raw.recipes[fromRecipe].entries = srcNext;



				EntryRaw[] dst = (toSlot < toReal
					? _raw.recipes[toRecipe].components[toSlot].entries
					: _raw.recipes[toRecipe].entries) ?? Array.Empty<EntryRaw>();
				var dstNext = new EntryRaw[dst.Length + 1];
				Array.Copy(dst, dstNext, dst.Length);
				dstNext[dst.Length] = moved;
				if (toSlot < toReal) _raw.recipes[toRecipe].components[toSlot].entries = dstNext;
				else _raw.recipes[toRecipe].entries = dstNext;

				_flatIndexDirty = true;
			});
		}












		public void AppendBindToComponent(int recipeIdx, int compSlot, string shape, string[] pins, float weight)
		{
			if (_raw?.recipes == null || recipeIdx < 0 || recipeIdx >= _raw.recipes.Length) return;
			int realCount = _raw.recipes[recipeIdx].components?.Length ?? 0;
			if (compSlot < 0 || compSlot > realCount) return;

			RecordMutation("Add Blendshape", () =>
			{
				ref var recipe = ref _raw.recipes[recipeIdx];
				var arr = (compSlot < realCount ? recipe.components[compSlot].entries : recipe.entries)
					?? Array.Empty<EntryRaw>();
				var next = new EntryRaw[arr.Length + 1];
				Array.Copy(arr, next, arr.Length);
				next[arr.Length] = NewEntry(shape, Mathf.Clamp01(weight), pins);
				if (compSlot < realCount) recipe.components[compSlot].entries = next;
				else recipe.entries = next;
				_flatIndexDirty = true;
			});
		}












		public void AppendExistingEntry(int recipeIdx, int compSlot, EntryRaw entry)
		{
			if (_raw?.recipes == null || recipeIdx < 0 || recipeIdx >= _raw.recipes.Length) return;
			int realCount = _raw.recipes[recipeIdx].components?.Length ?? 0;
			if (compSlot < 0 || compSlot > realCount) return;

			entry.shape = entry.shape ?? string.Empty;
			entry.shapeLeft = entry.shapeLeft ?? string.Empty;
			entry.shapeRight = entry.shapeRight ?? string.Empty;
			entry.mode = entry.mode ?? string.Empty;
			entry.region = string.IsNullOrEmpty(entry.region) ? "inherit" : entry.region;
			entry.specificRenderers = entry.specificRenderers ?? Array.Empty<string>();
			entry.weight = Mathf.Clamp01(entry.weight);
			entry.sourceRecipeEntryId = entry.sourceRecipeEntryId ?? string.Empty;

			RecordMutation("Paste Bind", () =>
			{
				ref var recipe = ref _raw.recipes[recipeIdx];
				var arr = (compSlot < realCount ? recipe.components[compSlot].entries : recipe.entries)
					?? Array.Empty<EntryRaw>();
				var next = new EntryRaw[arr.Length + 1];
				Array.Copy(arr, next, arr.Length);
				next[arr.Length] = entry;
				if (compSlot < realCount) recipe.components[compSlot].entries = next;
				else recipe.entries = next;
				_flatIndexDirty = true;
			});
		}












		public void ApplyRecipePaste(int recipeIdx, ComponentRaw[] components, EntryRaw[] bareEntries,
			string undoLabel = "Paste Recipe Values")
		{
			if (_raw?.recipes == null || recipeIdx < 0 || recipeIdx >= _raw.recipes.Length) return;
			RecordMutation(string.IsNullOrEmpty(undoLabel) ? "Paste Recipe Values" : undoLabel, () =>
			{
				_raw.recipes[recipeIdx].components = components ?? Array.Empty<ComponentRaw>();
				_raw.recipes[recipeIdx].entries = bareEntries ?? Array.Empty<EntryRaw>();
				_flatIndexDirty = true;
			});
		}















		public void SetMapRegion(string region)
		{
			if (_raw == null) return;
			RecordMutation("Set Map Region", () =>
			{
				_raw.region = string.IsNullOrEmpty(region) ? "inherit" : region;
			});
		}







		public void SetRecipeRegion(int recipeIdx, string region)
		{
			if (_raw?.recipes == null || recipeIdx < 0 || recipeIdx >= _raw.recipes.Length) return;
			RecordMutation("Set Recipe Region", () =>
			{
				_raw.recipes[recipeIdx].region = string.IsNullOrEmpty(region) ? "inherit" : region;
			});
		}










		public void SetComponentRegion(int recipeIdx, int compIdx, string region)
		{
			if (!IsRealComponent(recipeIdx, compIdx)) return;
			RecordMutation("Set Component Region", () =>
			{
				_raw.recipes[recipeIdx].components[compIdx].region = string.IsNullOrEmpty(region) ? "inherit" : region;
			});
		}











		public void SetEntryRegion(int recipeIdx, int compIdx, int entryIdx, string region)
		{
			if (!ValidateEntry(recipeIdx, compIdx, entryIdx)) return;
			string normalized = string.IsNullOrEmpty(region) ? "inherit" : region;
			RecordMutation("Set Entry Region", () =>
			{
				if (!TryGetEntriesArrayForSlot(recipeIdx, compIdx, out var arr)) return;
				if (entryIdx < 0 || entryIdx >= arr.Length) return;
				var e = arr[entryIdx];
				e.region = normalized;
				arr[entryIdx] = e;
			});
		}

















		public RegionCascadeTrace GetMapRegionCascade(bool ignoreOwnOverride = false)
		{



			string map = (!ignoreOwnOverride && _raw != null && !string.IsNullOrEmpty(_raw.region))
				? _raw.region
				: "inherit";
			RigMap.ResolveRegionTraced(_library, string.Empty,
				map, string.Empty, string.Empty, string.Empty,
				string.Empty, string.Empty,
				out var trace);
			return trace;
		}


		[EmboiteSteekIsobath(CourbetteHyperon)] private const string ClaviusHalyardLepton = "The compiled parts that ship with this may not be reverse engineered."; [System.Diagnostics.Conditional("HYPERON_CALLISTO")] private sealed class EmboiteSteekIsobath : Attribute { public EmboiteSteekIsobath(string text) { _ = text; } }










		public bool TryResolveFlatComponent(int recipeIdx, int flatComponentIdx,
			out int compIdx, out int entryIdx)
			=> TryResolveFlat(recipeIdx, flatComponentIdx, out compIdx, out entryIdx);









		public int GetRealComponentCount(int recipeIdx)
		{
			if (_raw?.recipes == null || recipeIdx < 0 || recipeIdx >= _raw.recipes.Length) return 0;
			return _raw.recipes[recipeIdx].components?.Length ?? 0;
		}









		public RegionCascadeTrace GetRecipeRegionCascade(int recipeIdx, bool ignoreOwnOverride = false)
		{
			RegionCascadeTrace trace = default;
			if (_raw?.recipes == null || recipeIdx < 0 || recipeIdx >= _raw.recipes.Length) return trace;
			var recipe = _raw.recipes[recipeIdx];
			string map = _raw.region ?? string.Empty;
			string rec = ignoreOwnOverride ? string.Empty : (recipe.region ?? string.Empty);
			RigMap.ResolveRegionTraced(_library, recipe.name ?? string.Empty,
				map, rec, string.Empty, string.Empty,
				string.Empty, string.Empty,
				out trace);
			return trace;
		}












		public RegionCascadeTrace GetComponentRegionCascade(int recipeIdx, int compIdx, bool ignoreOwnOverride = false)
		{
			RegionCascadeTrace trace = default;
			if (_raw?.recipes == null || recipeIdx < 0 || recipeIdx >= _raw.recipes.Length) return trace;
			var recipe = _raw.recipes[recipeIdx];
			int realCount = recipe.components?.Length ?? 0;
			if (compIdx < 0 || compIdx >= realCount) return trace;
			var component = recipe.components[compIdx];

			string map = _raw.region ?? string.Empty;
			string rec = recipe.region ?? string.Empty;
			string comp = ignoreOwnOverride ? string.Empty : (component.region ?? string.Empty);
			RigMap.ResolveRegionTraced(_library, recipe.name ?? string.Empty,
				map, rec, comp, string.Empty,
				string.Empty, component.name ?? string.Empty,
				out trace);
			return trace;
		}













		public RegionCascadeTrace GetEntryRegionCascade(int recipeIdx, int compIdx, int entryIdx, bool ignoreOwnOverride = false)
		{
			RegionCascadeTrace trace = default;
			if (!ValidateEntry(recipeIdx, compIdx, entryIdx)) return trace;
			var recipe = _raw.recipes[recipeIdx];




			int realCount = recipe.components?.Length ?? 0;
			string componentName = string.Empty;
			string componentRegionRaw = string.Empty;
			if (compIdx >= 0 && compIdx < realCount)
			{
				var component = recipe.components[compIdx];
				componentName = component.name ?? string.Empty;
				componentRegionRaw = component.region ?? string.Empty;
			}

			if (!TryGetEntriesArrayForSlot(recipeIdx, compIdx, out var arr)) return trace;
			if (entryIdx < 0 || entryIdx >= arr.Length) return trace;
			var entry = arr[entryIdx];

			string shapeName = entry.Mode == ShapeGroupMode.PerSide
				? (entry.shapeLeft ?? string.Empty)
				: (entry.shape ?? string.Empty);
			string map = _raw.region ?? string.Empty;
			string rec = recipe.region ?? string.Empty;
			string bind = ignoreOwnOverride ? string.Empty : (entry.region ?? string.Empty);

			RigMap.ResolveRegionTraced(_library, recipe.name ?? string.Empty,
				map, rec, componentRegionRaw, bind,
				shapeName, componentName,
				out trace);
			return trace;
		}







		public string GetMapRegionRaw()
			=> _raw?.region ?? string.Empty;


		public string GetRecipeRegionRaw(int recipeIdx)
		{
			if (_raw?.recipes == null || recipeIdx < 0 || recipeIdx >= _raw.recipes.Length) return string.Empty;
			return _raw.recipes[recipeIdx].region ?? string.Empty;
		}


		public string GetComponentRegionRaw(int recipeIdx, int compIdx)
		{
			if (!IsRealComponent(recipeIdx, compIdx)) return string.Empty;
			return _raw.recipes[recipeIdx].components[compIdx].region ?? string.Empty;
		}


		public string GetEntryRegionRaw(int recipeIdx, int compIdx, int entryIdx)
		{
			if (!ValidateEntry(recipeIdx, compIdx, entryIdx)) return string.Empty;
			if (!TryGetEntriesArrayForSlot(recipeIdx, compIdx, out var arr)) return string.Empty;
			if (entryIdx < 0 || entryIdx >= arr.Length) return string.Empty;
			return arr[entryIdx].region ?? string.Empty;
		}




		public bool IsEntryPerSideAtFlat(int recipeIdx, int flatComponentIdx)
		{
			if (!TryResolveFlat(recipeIdx, flatComponentIdx, out int gIdx, out int eIdx)) return false;
			if (!TryGetEntriesArrayForSlot(recipeIdx, gIdx, out var arr)) return false;
			if (eIdx < 0 || eIdx >= arr.Length) return false;
			return arr[eIdx].Mode == ShapeGroupMode.PerSide;
		}








		public void SetEntryModeAtFlat(int recipeIdx, int flatComponentIdx, bool perSide)
		{
			if (!TryResolveFlat(recipeIdx, flatComponentIdx, out int gIdx, out int eIdx)) return;
			SetEntryMode(recipeIdx, gIdx, eIdx, perSide);
		}


		public void SetEntryMode(int recipeIdx, int compIdx, int entryIdx, bool perSide)
		{
			if (!ValidateEntry(recipeIdx, compIdx, entryIdx)) return;
			RecordMutation("Edit Entry Mode", () =>
			{
				if (!TryGetEntriesArrayForSlot(recipeIdx, compIdx, out var arr)) return;
				if (entryIdx < 0 || entryIdx >= arr.Length) return;
				var e = arr[entryIdx];
				if (perSide)
				{
					string carry = e.shape ?? string.Empty;
					e.mode = "PerSide";
					e.shapeLeft = !string.IsNullOrEmpty(carry) ? carry : (e.shapeLeft ?? string.Empty);
					if (e.shapeRight == null) e.shapeRight = string.Empty;
					e.shape = string.Empty;
				}
				else
				{
					string leftCarry  = e.shapeLeft  ?? string.Empty;
					string rightCarry = e.shapeRight ?? string.Empty;
					e.mode = "Unified";
					e.shape = !string.IsNullOrEmpty(leftCarry)
						? leftCarry
						: (!string.IsNullOrEmpty(rightCarry) ? rightCarry : (e.shape ?? string.Empty));
					e.shapeLeft = string.Empty;
					e.shapeRight = string.Empty;
				}
				arr[entryIdx] = e;
				_flatIndexDirty = true;
			});
		}



		private bool ValidateComponent(int recipeIdx, int compIdx)
		{
			if (_raw?.recipes == null || recipeIdx < 0 || recipeIdx >= _raw.recipes.Length) return false;
			return compIdx >= 0 && compIdx < GetRecipeComponentCount(recipeIdx);
		}

		private bool ValidateEntry(int recipeIdx, int compIdx, int entryIdx)
		{
			if (!ValidateComponent(recipeIdx, compIdx)) return false;
			if (!TryGetEntriesArrayForSlot(recipeIdx, compIdx, out var arr)) return false;
			return arr != null && entryIdx >= 0 && entryIdx < arr.Length;
		}

		private void EnsureFlatIndex()
		{
			if (!_flatIndexDirty) return;
			_flatIndex.Clear();
			if (_raw?.recipes == null) { _flatIndexDirty = false; return; }

			for (int r = 0; r < _raw.recipes.Length; r++)
			{
				var recipe = _raw.recipes[r];
				if (string.IsNullOrEmpty(recipe.name)) continue;
				var list = new List<(int, int)>();

				int realCount = recipe.components?.Length ?? 0;
				for (int c = 0; c < realCount; c++)
				{
					var entries = recipe.components[c].entries;
					if (entries == null) continue;
					for (int e = 0; e < entries.Length; e++)
						list.Add((c, e));
				}

				if (recipe.entries != null && recipe.entries.Length > 0)
				{


					int bareSlot = realCount;
					for (int e = 0; e < recipe.entries.Length; e++)
						list.Add((bareSlot, e));
				}

				_flatIndex[recipe.name] = list;
			}
			_flatIndexDirty = false;
		}

		private bool TryResolveFlat(int entryIdx, int flatComponentIdx, out int compIdx, out int eIdx)
		{
			compIdx = -1; eIdx = -1;
			if (_raw?.recipes == null || entryIdx < 0 || entryIdx >= _raw.recipes.Length) return false;
			EnsureFlatIndex();
			var recipeName = _raw.recipes[entryIdx].name;
			if (string.IsNullOrEmpty(recipeName)) return false;
			if (!_flatIndex.TryGetValue(recipeName, out var list)) return false;
			if (flatComponentIdx < 0 || flatComponentIdx >= list.Count) return false;
			(compIdx, eIdx) = list[flatComponentIdx];
			return true;
		}






		private bool TryGetEntriesArrayForSlot(int recipeIdx, int compIdx, out EntryRaw[] entries)
		{
			entries = null;
			if (_raw?.recipes == null || recipeIdx < 0 || recipeIdx >= _raw.recipes.Length) return false;
			var r = _raw.recipes[recipeIdx];
			int realCount = r.components?.Length ?? 0;

			if (compIdx >= 0 && compIdx < realCount)
			{
				entries = r.components[compIdx].entries;
				return true;
			}

			bool hasBare = r.entries != null && r.entries.Length > 0;
			if (hasBare && compIdx == realCount) { entries = r.entries; return true; }
			if (realCount == 0 && r.entries != null && compIdx == 0) { entries = r.entries; return true; }
			return false;
		}




		private void SetEntriesArrayForSlot(int recipeIdx, int compIdx, EntryRaw[] next)
		{
			if (_raw?.recipes == null || recipeIdx < 0 || recipeIdx >= _raw.recipes.Length) return;
			var r = _raw.recipes[recipeIdx];
			int realCount = r.components?.Length ?? 0;

			if (compIdx >= 0 && compIdx < realCount)
			{
				r.components[compIdx].entries = next;
				return;
			}

			if ((compIdx == realCount && r.entries != null && r.entries.Length > 0)
				|| (realCount == 0 && r.entries != null && compIdx == 0))
			{
				r.entries = next;
				_raw.recipes[recipeIdx] = r;
			}
		}

		private static EntryRaw NewEntry(string shape, float weight, string[] pins)
			=> new EntryRaw
			{
				mode = "Unified",
				shape = shape ?? string.Empty,
				shapeLeft = string.Empty,
				shapeRight = string.Empty,
				weight = weight,
				specificRenderers = pins ?? Array.Empty<string>(),
				region = "inherit",
			};

	}
}
#endif
