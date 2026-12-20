// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;

namespace Firecrest.Systems.FaceCue
{






















	internal class LibraryView<TRecipe> : ILibraryView where TRecipe : LibraryRecipe
	{
		private readonly Dictionary<string, TRecipe> _lookup =
			new Dictionary<string, TRecipe>(StringComparer.Ordinal);

		private readonly List<string> _orderedNames = new List<string>();

		private readonly List<LibraryGroupView> _groups = new List<LibraryGroupView>();
		private readonly Dictionary<string, string> _recipeToGroup =
			new Dictionary<string, string>(StringComparer.Ordinal);

		private readonly FaceRegion _defaultRegion;
		private readonly LibraryDefaults _defaults;









		private protected LibraryView(
			IReadOnlyList<TRecipe> recipes,
			LibraryDefaults defaults,
			IReadOnlyList<(string name, string displayName, IReadOnlyList<string> recipeNames)> groupDeclarations = null,
			bool verbose = false)
		{
			_defaultRegion = defaults.Region;
			_defaults = defaults;

			if (recipes != null)
			{
				for (int i = 0; i < recipes.Count; i++)
				{
					var recipe = recipes[i];
					if (recipe == null || string.IsNullOrEmpty(recipe.name)) continue;
					if (_lookup.ContainsKey(recipe.name)) continue;
					_lookup[recipe.name] = recipe;
					_orderedNames.Add(recipe.name);
				}
			}

			BuildGroups(groupDeclarations, verbose);
		}

		private void BuildGroups(
			IReadOnlyList<(string name, string displayName, IReadOnlyList<string> recipeNames)> declarations,
			bool verbose)
		{
			if (declarations == null) return;
			for (int gi = 0; gi < declarations.Count; gi++)
			{
				var decl = declarations[gi];
				if (string.IsNullOrEmpty(decl.name)) continue;

				var members = new List<string>(decl.recipeNames?.Count ?? 0);
				if (decl.recipeNames != null)
				{
					for (int ri = 0; ri < decl.recipeNames.Count; ri++)
					{
						string recipeName = decl.recipeNames[ri];
						if (string.IsNullOrEmpty(recipeName)) continue;
						if (!_lookup.ContainsKey(recipeName))
						{
							if (verbose)
								UnityEngine.Debug.LogWarning("LibraryView: group '" + decl.name +
									"' references unknown recipe '" + recipeName + "', skipping.");
							continue;
						}
						if (_recipeToGroup.ContainsKey(recipeName))
						{
							if (verbose)
								UnityEngine.Debug.LogWarning("LibraryView: recipe '" + recipeName +
									"' assigned to multiple groups, keeping first ('" +
									_recipeToGroup[recipeName] + "').");
							continue;
						}
						members.Add(recipeName);
						_recipeToGroup[recipeName] = decl.name;
					}
				}
				_groups.Add(new LibraryGroupView(decl.name, decl.displayName, members));
			}
		}







		public bool TryGetRecipe(string name, out TRecipe recipe)
			=> _lookup.TryGetValue(name ?? string.Empty, out recipe);








		public FaceRegion EffectiveRegion(TRecipe recipe)
			=> recipe == null || recipe.RegionOverride == FaceRegion.Inherit ? _defaultRegion : recipe.RegionOverride;








		public RecipeModeLock EffectiveModeLock(TRecipe recipe)
			=> recipe == null || recipe.ModeLock == RecipeModeLock.Inherit
				? _defaults.ModeLock
				: recipe.ModeLock;


		public RecipeModeLock EffectiveModeLock(string recipeName, string componentName)
		{
			if (!_lookup.TryGetValue(recipeName ?? string.Empty, out var recipe))
			{


				if (!string.IsNullOrEmpty(componentName)
					&& _defaults.ApplyDefaultsToUndeclared
					&& _defaults.DefaultComponents.Count > 0)
				{
					var inherited = FindComponentModeLock(_defaults.DefaultComponents, componentName);
					if (inherited != RecipeModeLock.Inherit) return inherited;
				}
				return _defaults.ModeLock;
			}

			var lockState = EffectiveModeLock(recipe);
			if (string.IsNullOrEmpty(componentName)) return lockState;



			var compLock = FindComponentModeLock(EffectiveLockedComponents(recipe), componentName);
			return compLock != RecipeModeLock.Inherit ? compLock : lockState;
		}






		public RecipeShape EffectiveShape(TRecipe recipe)
			=> recipe == null || recipe.Shape == RecipeShape.Inherit ? _defaults.Shape : recipe.Shape;






		public RecipeAddPolicy EffectiveAddPolicy(TRecipe recipe)
			=> recipe == null || recipe.AddPolicy == RecipeAddPolicy.Inherit ? _defaults.AddPolicy : recipe.AddPolicy;


		public RecipeShape EffectiveShape(string recipeName)
			=> _lookup.TryGetValue(recipeName ?? string.Empty, out var recipe) ? EffectiveShape(recipe) : _defaults.Shape;


		public RecipeAddPolicy EffectiveAddPolicy(string recipeName)
			=> _lookup.TryGetValue(recipeName ?? string.Empty, out var recipe) ? EffectiveAddPolicy(recipe) : _defaults.AddPolicy;







		public IReadOnlyList<LibraryComponentView> EffectiveLockedComponents(TRecipe recipe)
		{
			if (recipe == null) return Array.Empty<LibraryComponentView>();
			switch (recipe.ComponentMode)
			{
				case ComponentDefaultMode.Replace:
					return _defaults.DefaultComponents;
				case ComponentDefaultMode.Merge:
					return MergeComponents(_defaults.DefaultComponents, recipe.lockedComponents);
				default:
					return recipe.lockedComponents ?? Array.Empty<LibraryComponentView>();
			}
		}


		public bool TryGetPinnedWeight(string recipeName, string componentName, out float weight)
		{
			weight = 0f;
			if (string.IsNullOrEmpty(componentName) || !_lookup.TryGetValue(recipeName ?? string.Empty, out var recipe)) return false;
			IReadOnlyList<LibraryComponentView> components = EffectiveLockedComponents(recipe);
			for (int i = 0; i < components.Count; i++)
			{
				var comp = components[i];
				if (!comp.WeightPinned || !string.Equals(comp.Name, componentName, StringComparison.OrdinalIgnoreCase)) continue;
				weight = comp.PinnedWeight;
				return true;
			}
			return false;
		}



		private static RecipeModeLock FindComponentModeLock(
			IReadOnlyList<LibraryComponentView> components, string componentName)
		{
			if (components == null) return RecipeModeLock.Inherit;
			for (int i = 0; i < components.Count; i++)
			{
				var comp = components[i];
				if (string.Equals(comp.Name, componentName, StringComparison.OrdinalIgnoreCase)
					&& comp.ModeLock != RecipeModeLock.Inherit)
					return comp.ModeLock;
			}
			return RecipeModeLock.Inherit;
		}




		private static IReadOnlyList<LibraryComponentView> MergeComponents(
			IReadOnlyList<LibraryComponentView> defaults, IReadOnlyList<LibraryComponentView> own)
		{
			if (own == null || own.Count == 0) return defaults ?? Array.Empty<LibraryComponentView>();
			if (defaults == null || defaults.Count == 0) return own;

			var ownByName = new Dictionary<string, LibraryComponentView>(StringComparer.OrdinalIgnoreCase);
			for (int i = 0; i < own.Count; i++)
				ownByName[own[i].Name ?? string.Empty] = own[i];

			var result = new List<LibraryComponentView>(defaults.Count + own.Count);
			var taken = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			for (int i = 0; i < defaults.Count; i++)
			{
				string key = defaults[i].Name ?? string.Empty;
				result.Add(ownByName.TryGetValue(key, out var o) ? o : defaults[i]);
				taken.Add(key);
			}
			for (int i = 0; i < own.Count; i++)
			{
				string key = own[i].Name ?? string.Empty;
				if (taken.Add(key)) result.Add(own[i]);
			}
			return result;
		}


		public IEnumerable<string> RecipeNames => _orderedNames;


		public bool ContainsRecipe(string name) => _lookup.ContainsKey(name ?? string.Empty);


		public IReadOnlyList<LibraryGroupView> Groups => _groups;


		public bool TryGetGroup(string recipeName, out string groupName)
		{
			if (!string.IsNullOrEmpty(recipeName)
				&& _recipeToGroup.TryGetValue(recipeName, out groupName))
				return true;
			groupName = string.Empty;
			return false;
		}


		public bool TryGetDisplayName(string name, out string displayName)
		{
			displayName = null;
			if (!_lookup.TryGetValue(name ?? string.Empty, out var recipe)) return false;
			if (string.IsNullOrEmpty(recipe.displayName)) return false;
			displayName = recipe.displayName;
			return true;
		}


		public bool TryGetTitle(string name, out string title)
		{
			title = null;
			if (!_lookup.TryGetValue(name ?? string.Empty, out var recipe)) return false;
			if (string.IsNullOrEmpty(recipe.title)) return false;
			title = recipe.title;
			return true;
		}


		public bool TryGetDescription(string name, out string description)
		{
			description = null;
			if (!_lookup.TryGetValue(name ?? string.Empty, out var recipe)) return false;
			if (string.IsNullOrEmpty(recipe.description)) return false;
			description = recipe.description;
			return true;
		}


		public bool TryGetIconFilename(string name, out string filename)
		{
			filename = null;
			if (!_lookup.TryGetValue(name ?? string.Empty, out var recipe)) return false;
			if (string.IsNullOrEmpty(recipe.iconFilename)) return false;
			filename = recipe.iconFilename;
			return true;
		}


		public bool TryGetIconPath(string name, out string explicitPath)
		{
			explicitPath = null;
			if (!_lookup.TryGetValue(name ?? string.Empty, out var recipe)) return false;
			if (string.IsNullOrEmpty(recipe.iconPath)) return false;
			explicitPath = recipe.iconPath;
			return true;
		}


		public bool TryGetIsDriven(string name, out bool isDriven)
		{
			isDriven = false;
			if (!_lookup.TryGetValue(name ?? string.Empty, out var recipe)) return false;
			isDriven = recipe.isDriven;
			return true;
		}







		public virtual bool TryGetShowsPreviewBar(string name, out bool showsPreviewBar)
		{
			showsPreviewBar = false;
			return false;
		}


		public bool TryGetImageRoles(string name, out IReadOnlyList<string> roles)
		{
			roles = Array.Empty<string>();
			if (!_lookup.TryGetValue(name ?? string.Empty, out var recipe)) return false;
			roles = recipe.imageRoles ?? Array.Empty<string>();
			return true;
		}


		public bool TryGetCanonicalEntryLabels(string name, out IReadOnlyList<string> labels)
		{
			labels = Array.Empty<string>();
			if (!_lookup.TryGetValue(name ?? string.Empty, out var recipe)) return false;
			labels = recipe.canonicalLabels ?? Array.Empty<string>();
			return true;
		}


		public bool TryGetRecipeShape(string name, out RecipeShape shape)
		{
			shape = RecipeShape.EntriesOnly;
			if (!_lookup.TryGetValue(name ?? string.Empty, out var recipe)) return false;
			shape = EffectiveShape(recipe);
			return true;
		}


		public bool TryGetRecipeAddPolicy(string name, out RecipeAddPolicy policy)
		{
			policy = RecipeAddPolicy.Open;
			if (!_lookup.TryGetValue(name ?? string.Empty, out var recipe)) return false;
			policy = EffectiveAddPolicy(recipe);
			return true;
		}


		public bool TryGetRegion(string name, out FaceRegion region)
		{
			region = _defaultRegion;
			if (!_lookup.TryGetValue(name ?? string.Empty, out var recipe)) return false;
			region = EffectiveRegion(recipe);
			return true;
		}


		public bool TryGetRegionLock(string name, out bool regionLocked)
		{
			regionLocked = false;
			if (!_lookup.TryGetValue(name ?? string.Empty, out var recipe)) return false;
			regionLocked = recipe.regionLocked;
			return true;
		}


		public bool TryGetGlobalRegionLock(out bool locked)
		{
			locked = _defaults.GlobalRegionLock;
			return true;
		}


		public bool TryGetLockedComponents(string name, out IReadOnlyList<LibraryComponentView> components)
		{
			components = Array.Empty<LibraryComponentView>();
			if (!_lookup.TryGetValue(name ?? string.Empty, out var recipe))
			{



				if (_defaults.ApplyDefaultsToUndeclared && _defaults.DefaultComponents.Count > 0)
				{
					components = _defaults.DefaultComponents;
					return true;
				}
				return false;
			}
			components = EffectiveLockedComponents(recipe);
			return true;
		}
	}
}
