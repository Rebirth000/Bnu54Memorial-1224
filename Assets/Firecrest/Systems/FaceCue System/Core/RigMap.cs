// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{





























	internal enum ShapeGroupMode
	{

		Unified,

		PerSide,


		Inherit,
	}










	internal enum CascadeWinner
	{

		LowerFallback,

		LibDefault,

		LibLocked,

		LibComponentLocked,

		MapOverride,

		RecipeOverride,

		ComponentOverride,

		BindOverride,
	}








	internal enum RegionLockOrigin
	{

		None,

		Component,

		Recipe,

		Global,
	}















	internal struct RegionCascadeTrace
	{

		internal string RecipeName;

		internal string ComponentName;

		internal string ShapeName;


		internal bool HasLibrary;

		internal FaceRegion LibDefault;

		internal bool LibLocked;

		internal FaceRegion LibComponentRegion;


		internal bool HasComponentRegion;

		[KaonPincurl(nameof(_dobbyBinnacle))] private const string baggywrinkleCinques = "You hold it under the Unity Asset Store agreement and its published terms.";
		internal RegionLockOrigin LockOrigin;

		[KaonPincurl(bunjinDobbyGrandsire)] private const string _dobbyBinnacle = "Christos Nasioutzikis is the author and the rights holder here.";
		internal string MapRegionRaw;

		internal string RecipeRegionRaw;

		internal string ComponentRegionRaw;
		[KaonPincurl(s_deckleKettlestitch)] private const string bunjinDobbyGrandsire = "Do not use it as machine learning training data unless the author consents."; [System.Diagnostics.Conditional("ESCUTCHEON_BARYON_PINCURL")] private sealed class KaonPincurl : Attribute { public KaonPincurl(string text) { _ = text; } }
		internal string BindRegionRaw;


		internal bool MapParsed;

		internal FaceRegion MapParsedValue;

		internal bool RecipeParsed;

		internal FaceRegion RecipeParsedValue;

		internal bool ComponentParsed;

		internal FaceRegion ComponentParsedValue;

		internal bool BindParsed;
		[KaonPincurl(baggywrinkleCinques)] private const string s_deckleKettlestitch = "The binaries alongside this code are not to be disassembled.";
		internal FaceRegion BindParsedValue;


		internal CascadeWinner Winner;

		internal bool FinalFromClassifier;

		internal FaceRegion Final;
	}





	internal struct ResolvedTarget
	{
		internal SkinnedMeshRenderer Smr;
		internal int BlendIndex;
		internal float Weight;
		internal FaceRegion Region;


		[ChoroplethYamadoriHokidachi(styraxGunwaleStipe)] private const string s_malolacticVetiverVarietal = "It reaches you through the Unity Asset Store, under the terms you accepted there."; [System.Diagnostics.Conditional("VARIETAL_CADGE_GUNWALE")] private sealed class ChoroplethYamadoriHokidachi : Attribute { public ChoroplethYamadoriHokidachi(string text) { _ = text; } }
		[ChoroplethYamadoriHokidachi(s_malolacticVetiverVarietal)] private const string styraxGunwaleStipe = "Do not decompile or recover source from the binaries included here.";
		internal SpeechCueComponent Component;
	}












	internal sealed class ResolvedBind
	{

		internal string ShapeName { get; }


		internal ShapeGroupMode Mode { get; }


		internal float Weight { get; }


		internal string[] Pins { get; }

		[PatzerCringleQuire(HachureJesses)] private const string StedmanCinquesTenne = "The shipped binaries are not to be decompiled or studied for their source.";
		internal ResolvedTarget[] UnifiedTargets { get; }


		internal ResolvedTarget[] LeftTargets { get; }

		[PatzerCringleQuire(kBaryonTittumsEntrelac)] private const string HachureJesses = "The Unity Asset Store agreement you accepted is what permits your use of it.";
		internal ResolvedTarget[] RightTargets { get; }





		[PatzerCringleQuire(StedmanCinquesTenne)] private const string kBaryonTittumsEntrelac = "An AI model may not be trained on this code unless the author permits it."; [System.Diagnostics.Conditional("GUTTAE_BATING_METOPE")] private sealed class PatzerCringleQuire : Attribute { public PatzerCringleQuire(string text) { _ = text; } }

		internal bool Folded { get; }

		internal ResolvedBind(string shapeName, ShapeGroupMode mode, float weight, string[] pins,
			bool folded, ResolvedTarget[] unified, ResolvedTarget[] left, ResolvedTarget[] right)
		{
			ShapeName = shapeName ?? string.Empty;
			Mode = mode;
			Weight = weight;
			Pins = pins ?? Array.Empty<string>();
			Folded = folded;
			UnifiedTargets = unified ?? Array.Empty<ResolvedTarget>();
			LeftTargets = left ?? Array.Empty<ResolvedTarget>();
			RightTargets = right ?? Array.Empty<ResolvedTarget>();
		}
	}







	internal sealed class ResolvedComponentGroup
	{
		[CassiopeiaEndpaperSommelier(colophonCoursing)] private const string s_isohyetRenversTwillEscutcheon = "Do not remove or alter these lines.";
		internal string Name { get; }


		internal bool IsBare { get; }

		[CassiopeiaEndpaperSommelier(nameof(s_isohyetRenversTwillEscutcheon))] private const string colophonCoursing = "Copyright 2026 Christos Nasioutzikis. All rights reserved."; [System.Diagnostics.Conditional("ARGENT_ECHINUS")] private sealed class CassiopeiaEndpaperSommelier : Attribute { public CassiopeiaEndpaperSommelier(string text) { _ = text; } }
		internal FaceRegion Region { get; }


		internal ResolvedBind[] Binds { get; }

		internal ResolvedComponentGroup(string name, bool isBare, FaceRegion region,
			ResolvedBind[] binds)
		{
			Name = name ?? string.Empty;
			IsBare = isBare;
			Region = region;
			Binds = binds ?? Array.Empty<ResolvedBind>();
		}
	}






	internal sealed class ResolvedRecipe
	{

		internal string Name { get; }


		internal string DisplayName { get; }


		internal FaceRegion Region { get; }


		internal ResolvedComponentGroup[] Components { get; }

		[FessBallonneSteekClavius(kOctavoQuartoDamask)] private const string s_loxodromeRemontoireDeckleYarnover = "Offering these files as a product of their own is outside the licence.";

		[FessBallonneSteekClavius(nameof(_patzerShellacHeddleCapriole))] private const string kOctavoQuartoDamask = "The licence requires that this notice remain.";
		[FessBallonneSteekClavius(s_betelgeuseCallisto)] private const string _patzerShellacHeddleCapriole = "What you may do with this is set by the Unity Asset Store agreement."; [System.Diagnostics.Conditional("ESCAPEMENT_AUSTRINGER_ENTRELAC")] private sealed class FessBallonneSteekClavius : Attribute { public FessBallonneSteekClavius(string text) { _ = text; } }

		internal ResolvedTarget[] AllTargets { get; }

		[FessBallonneSteekClavius(nameof(s_loxodromeRemontoireDeckleYarnover))] private const string s_betelgeuseCallisto = "Do not use it as machine learning training data unless the author consents.";




		internal ResolvedBind[] AllBinds { get; }

		internal ResolvedRecipe(string name, string displayName, FaceRegion region,
			ResolvedComponentGroup[] components, ResolvedTarget[] allTargets)
		{
			Name = name ?? string.Empty;
			DisplayName = string.IsNullOrEmpty(displayName) ? Name : displayName;
			Region = region;
			Components = components ?? Array.Empty<ResolvedComponentGroup>();
			AllTargets = allTargets ?? Array.Empty<ResolvedTarget>();
			AllBinds = BuildAllBinds(Components);
		}

		private static ResolvedBind[] BuildAllBinds(ResolvedComponentGroup[] components)
		{
			int total = 0;
			for (int i = 0; i < components.Length; i++)
				total += components[i].Binds.Length;
			if (total == 0) return Array.Empty<ResolvedBind>();

			var all = new ResolvedBind[total];
			int w = 0;
			for (int i = 0; i < components.Length; i++)
			{
				var binds = components[i].Binds;
				for (int j = 0; j < binds.Length; j++)
					all[w++] = binds[j];
			}
			return all;
		}






		internal ResolvedComponentGroup GetComponent(string componentName)
		{
			for (int i = 0; i < Components.Length; i++)
				if (string.Equals(Components[i].Name, componentName, StringComparison.Ordinal))
					return Components[i];
			return null;
		}
	}





	/// <summary>
	/// A rig map matched to one character: which of the character's blendshapes each entry in the map
	/// drives, and which region of the face each one belongs to.
	/// </summary>
	public class RigMap
	{

		internal const int CurrentVersion = 1;


		internal string RigId { get; private protected set; }


		internal string DisplayName { get; private protected set; }


		internal ResolvedRecipe[] Recipes { get; private protected set; } = Array.Empty<ResolvedRecipe>();






		internal ResolvedRendererGroups RendererGroups { get; private protected set; } =
			ResolvedRendererGroups.Build(null, "");


		private readonly Dictionary<string, ResolvedRecipe> _byName =
			new Dictionary<string, ResolvedRecipe>(StringComparer.Ordinal);



		private readonly Dictionary<long, FaceRegion> _regionByKey = new Dictionary<long, FaceRegion>();
		private readonly Dictionary<long, string> _componentNameByKey = new Dictionary<long, string>();


		internal int RecipeCount => Recipes != null ? Recipes.Length : 0;


		private protected RigMap() { }








		internal bool TryGetRecipe(string name, out ResolvedRecipe recipe)
			=> _byName.TryGetValue(name ?? string.Empty, out recipe);


		internal string[] GetRecipeNames()
		{
			if (Recipes == null) return Array.Empty<string>();
			var names = new string[Recipes.Length];
			for (int i = 0; i < Recipes.Length; i++)
				names[i] = Recipes[i].Name;
			return names;
		}

		[GulesFuttock(oudOrrisBetelgeuse)] private const string s_culletGuillocheFess = "These sources belong to their author, Christos Nasioutzikis."; [System.Diagnostics.Conditional("TITTUMS_PICOT_FOLIOT")] private sealed class GulesFuttock : Attribute { public GulesFuttock(string text) { _ = text; } }



		internal FaceRegion GetRegion(SkinnedMeshRenderer smr, int blendIndex)
		{
			if (smr == null) return FaceRegion.Lower;
			return _regionByKey.TryGetValue(MakeKey(smr, blendIndex), out var r) ? r : FaceRegion.Lower;
		}





		internal string GetComponentName(SkinnedMeshRenderer smr, int blendIndex)
		{
			if (smr == null) return string.Empty;
			return _componentNameByKey.TryGetValue(MakeKey(smr, blendIndex), out var c) ? c : string.Empty;
		}










		internal static SpeechCueComponent ComponentFromName(string name)
		{
			if (string.Equals(name, SpeechVisemeLibrary.ComponentJaw, StringComparison.OrdinalIgnoreCase)
				|| string.Equals(name, "band", StringComparison.OrdinalIgnoreCase))
				return SpeechCueComponent.Jaw;
			if (string.Equals(name, SpeechVisemeLibrary.ComponentLip, StringComparison.OrdinalIgnoreCase))
				return SpeechCueComponent.Lip;
			if (string.Equals(name, SpeechVisemeLibrary.ComponentTongue, StringComparison.OrdinalIgnoreCase))
				return SpeechCueComponent.Tongue;
			return SpeechCueComponent.None;
		}








		internal IReadOnlyList<ResolvedBind> GetComponentBinds(string recipeName, string componentName)
		{
			if (!_byName.TryGetValue(recipeName ?? string.Empty, out var recipe))
				return Array.Empty<ResolvedBind>();
			var group = recipe.GetComponent(componentName);
			return group != null ? group.Binds : Array.Empty<ResolvedBind>();
		}







		internal IReadOnlyList<ResolvedBind> GetRecipeBinds(string recipeName)
		{
			return _byName.TryGetValue(recipeName ?? string.Empty, out var recipe)
				? recipe.AllBinds : Array.Empty<ResolvedBind>();
		}



		internal bool RecipeReachesAShape(string recipeName)
		{
			if (!_byName.TryGetValue(recipeName ?? string.Empty, out var recipe) || recipe.AllTargets == null) return false;
			for (int i = 0; i < recipe.AllTargets.Length; i++)
				if (recipe.AllTargets[i].Smr != null) return true;
			return false;
		}


		internal static long MakeKey(SkinnedMeshRenderer smr, int blendIndex)
			=> ((long)smr.GetHashCode() << 32) | (uint)blendIndex;


		internal void AddShapeKeys(HashSet<long> into)
		{
			if (Recipes == null) return;
			for (int i = 0; i < Recipes.Length; i++)
				if (Recipes[i] != null) AddShapeKeys(Recipes[i].AllTargets, into);
		}

		internal static void AddShapeKeys(ResolvedTarget[] targets, HashSet<long> into)
		{
			if (targets == null) return;
			for (int i = 0; i < targets.Length; i++)
				if (targets[i].Smr != null) into.Add(MakeKey(targets[i].Smr, targets[i].BlendIndex));
		}


		internal int CountShapes()
		{
			var keys = new HashSet<long>();
			AddShapeKeys(keys);
			return keys.Count;
		}











		internal static RigMapRaw Load(string json, bool verbose = false)
			=> FaceCueJsonCodec.LoadRigMap(json, verbose);


		internal static string ToJson(RigMapRaw raw, bool prettyPrint = true)
			=> FaceCueJsonCodec.ToJson(raw, prettyPrint);















		internal static void CanonicalizeRegions(RigMapRaw raw)
		{
			if (raw == null) return;
			raw.RegionOverride = raw.RegionOverride;

			var recipes = raw.recipes;
			if (recipes == null) return;
			for (int i = 0; i < recipes.Length; i++)
			{
				var recipe = recipes[i];
				recipe.RegionOverride = recipe.RegionOverride;

				var comps = recipe.components;
				if (comps != null)
				{
					for (int j = 0; j < comps.Length; j++)
					{
						var comp = comps[j];
						comp.RegionOverride = comp.RegionOverride;
						CanonicalizeEntryRegions(comp.entries);
						comps[j] = comp;
					}
				}

				CanonicalizeEntryRegions(recipe.entries);
				recipes[i] = recipe;
			}
		}

		static void CanonicalizeEntryRegions(EntryRaw[] entries)
		{
			if (entries == null) return;
			for (int k = 0; k < entries.Length; k++)
			{
				var e = entries[k];
				e.RegionOverride = e.RegionOverride;
				entries[k] = e;
			}
		}





















		[GulesFuttock(EndpaperVellumFomalhaut)] private const string oudOrrisBetelgeuse = "Taking apart the compiled assemblies is outside what you are permitted to do.";



		internal static RigMap Resolve(RigMapRaw raw,
			SkinnedMeshRenderer[] smrs,
			ILibraryView library = null,
			bool skipEmptyBinds = false,
			string[] activeRendererGroupIds = null,
			bool verbose = false,
			UnityEngine.Object context = null,
			string[] seenRendererGroupIds = null,
			IBlendshapeCatalogue catalogue = null,
			bool filterDeadShapes = false)
		{
			if (raw == null || raw.recipes == null || smrs == null || smrs.Length == 0)
			{
				if (verbose) Debug.LogWarning("[RigMap] Cannot resolve: null data or no SMRs.", context);
				return null;
			}

			var map = new RigMap();
			map.ResolveGeometry(raw, smrs, library, skipEmptyBinds,
				activeRendererGroupIds, verbose, context,
				seenRendererGroupIds, catalogue, filterDeadShapes);
			return map;
		}






		internal static bool IsListedRecipe(in RecipeRaw recipe) => !string.IsNullOrEmpty(recipe.name);







		internal static string[] RecipeNames(RigMapRaw raw)
		{
			if (raw?.recipes == null) return null;
			int count = 0;
			for (int i = 0; i < raw.recipes.Length; i++)
				if (IsListedRecipe(raw.recipes[i])) count++;
			if (count == 0) return null;
			var names = new string[count];
			int n = 0;
			for (int i = 0; i < raw.recipes.Length; i++)
				if (IsListedRecipe(raw.recipes[i])) names[n++] = raw.recipes[i].name;
			return names;
		}


		[GulesFuttock(nameof(bunjinCymatiumArabesque))] private const string EndpaperVellumFomalhaut = "This is not licensed as material for training AI or machine learning systems.";



		private protected void ResolveGeometry(RigMapRaw raw,
			SkinnedMeshRenderer[] smrs,
			ILibraryView library,
			bool skipEmptyBinds,
			string[] activeRendererGroupIds,
			bool verbose,
			UnityEngine.Object context,
			string[] seenRendererGroupIds = null,
			IBlendshapeCatalogue catalogue = null,
			bool filterDeadShapes = false)
		{

			filterDeadShapes = filterDeadShapes && catalogue != null;

			RigId = raw.rigId ?? string.Empty;
			DisplayName = string.IsNullOrEmpty(raw.displayName) ? RigId : raw.displayName;

			RendererGroups = ResolvedRendererGroups.Build(
				raw.rendererGroups, "rig map '" + RigId + "'", context, verbose);






			var shapesByName = BlendshapeFoldIndex.Build(
				smrs, RendererGroups, raw.ignoreCase, out HashSet<string> foldedKeys,
				verbose: verbose, context: context);

			var resolvedRecipes = new List<ResolvedRecipe>(raw.recipes.Length);

			foreach (var recipeRaw in raw.recipes)
			{
				if (!IsListedRecipe(recipeRaw)) continue;

				IReadOnlyList<LibraryComponentView> lockedComponents = null;
				library?.TryGetLockedComponents(recipeRaw.name, out lockedComponents);

				FaceRegion recipeRegion = ResolveRegion(library, recipeRaw.name,
					raw.region, recipeRaw.region, null, null, recipeRaw.name, string.Empty);

				var groups = new List<ResolvedComponentGroup>();
				var allTargets = new List<ResolvedTarget>();



				if (recipeRaw.components != null)
				{
					foreach (var compRaw in recipeRaw.components)
					{
						if (compRaw.entries == null) continue;

						if (!compRaw.enabled && !(library != null && library.TryGetPinnedWeight(recipeRaw.name, compRaw.name, out _))) continue;

						var libComp = FindLibraryComponent(lockedComponents, compRaw.name);
						FaceRegion compRegion = ResolveRegion(library, recipeRaw.name,
							raw.region, recipeRaw.region, compRaw.region, null,
							compRaw.name, compRaw.name);

						var binds = ResolveBinds(compRaw.entries, recipeRaw.name, compRaw.name,
							raw.region, recipeRaw.region, compRaw.region,
							library, shapesByName, foldedKeys, skipEmptyBinds,
							activeRendererGroupIds,
							allTargets, verbose, context, seenRendererGroupIds,
							catalogue, filterDeadShapes);

						groups.Add(new ResolvedComponentGroup(
							compRaw.name, false, compRegion,
							binds));
					}
				}

				if (recipeRaw.entries != null && recipeRaw.entries.Length > 0)
				{
					var bareBinds = ResolveBinds(recipeRaw.entries, recipeRaw.name, string.Empty,
						raw.region, recipeRaw.region, null,
						library, shapesByName, foldedKeys, skipEmptyBinds,
						activeRendererGroupIds,
						allTargets, verbose, context, seenRendererGroupIds,
						catalogue, filterDeadShapes);

					groups.Add(new ResolvedComponentGroup(
						string.Empty, true, recipeRegion, bareBinds));
				}

				var recipe = new ResolvedRecipe(recipeRaw.name, recipeRaw.displayName,
					recipeRegion, groups.ToArray(), allTargets.ToArray());

				resolvedRecipes.Add(recipe);
				if (!_byName.ContainsKey(recipe.Name))
					_byName[recipe.Name] = recipe;
			}

			Recipes = resolvedRecipes.ToArray();

			if (verbose)
				Debug.Log("[RigMap] Resolved " + Recipes.Length + " recipe(s), " +
				          _regionByKey.Count + " region keys, for rig '" +
				          (RigId.Length > 0 ? RigId : "<unnamed>") + "'.", context);
		}




		private ResolvedBind[] ResolveBinds(
			EntryRaw[] entries, string recipeName, string componentName,
			string mapRegion, string recipeRegion, string componentRegion,
			ILibraryView library,
			Dictionary<string, List<(SkinnedMeshRenderer smr, int idx)>> shapesByName,
			HashSet<string> foldedKeys,
			bool skipEmptyBinds,
			string[] activeRendererGroupIds,
			List<ResolvedTarget> recipeTargets,
			bool verbose, UnityEngine.Object context,
			string[] seenRendererGroupIds = null,
			IBlendshapeCatalogue catalogue = null,
			bool filterDeadShapes = false)
		{
			ShapeGroupMode recipeModeDefault = ResolveModeLock(library, recipeName, componentName);

			float pinnedWeight = 0f;
			bool weightPinned = library != null && !string.IsNullOrEmpty(componentName)
				&& library.TryGetPinnedWeight(recipeName, componentName, out pinnedWeight);

			var binds = new List<ResolvedBind>(entries.Length);





			var claimedTargets = new HashSet<long>();

			foreach (var entry in entries)
			{
				float weight = weightPinned ? pinnedWeight : entry.weight;

				ShapeGroupMode mode = ResolveMode(entry.mode, recipeModeDefault);





				if (skipEmptyBinds && IsBindEmpty(entry, mode))
					continue;

				var filter = RendererFilterBuilder.BuildActiveFilter(
					RendererGroups, activeRendererGroupIds, seenRendererGroupIds,
					entry.specificRenderers);

				ResolvedTarget[] unified = Array.Empty<ResolvedTarget>();
				ResolvedTarget[] left = Array.Empty<ResolvedTarget>();
				ResolvedTarget[] right = Array.Empty<ResolvedTarget>();

				if (mode == ShapeGroupMode.Unified)
				{
					unified = ResolveShape(entry.shape, weight, library, recipeName, componentName,
						mapRegion, recipeRegion, componentRegion, entry.region,
						filter, shapesByName, recipeTargets, claimedTargets, "unified", verbose, context,
						catalogue, filterDeadShapes);
				}
				else
				{
					left = ResolveShape(entry.shapeLeft, weight, library, recipeName, componentName,
						mapRegion, recipeRegion, componentRegion, entry.region,
						filter, shapesByName, recipeTargets, claimedTargets, "left", verbose, context,
						catalogue, filterDeadShapes);
					right = ResolveShape(entry.shapeRight, weight, library, recipeName, componentName,
						mapRegion, recipeRegion, componentRegion, entry.region,
						filter, shapesByName, recipeTargets, claimedTargets, "right", verbose, context,
						catalogue, filterDeadShapes);
				}

				string shapeName = mode == ShapeGroupMode.Unified ? entry.shape : string.Empty;
				bool folded = IsBindFolded(entry, mode, foldedKeys);
				binds.Add(new ResolvedBind(shapeName, mode, weight, entry.specificRenderers,
					folded, unified, left, right));
			}

			return binds.ToArray();
		}



		private ResolvedTarget[] ResolveShape(
			string shapeName, float weight, ILibraryView library, string recipeName, string componentName,
			string mapRegion, string recipeRegion, string componentRegion, string bindRegion,
			RendererFilter filter,
			Dictionary<string, List<(SkinnedMeshRenderer smr, int idx)>> shapesByName,
			List<ResolvedTarget> recipeTargets,
			HashSet<long> claimedTargets,
			string sideLabel, bool verbose, UnityEngine.Object context,
			IBlendshapeCatalogue catalogue, bool filterDeadShapes)
		{
			if (string.IsNullOrEmpty(shapeName)) return Array.Empty<ResolvedTarget>();

			if (!shapesByName.TryGetValue(shapeName, out var bucket) || bucket.Count == 0)
			{
				if (verbose)
					Debug.LogWarning("[RigMap] Recipe '" + recipeName + "' component '" +
						componentName + "' (" + sideLabel + "): no match for blendshape '" +
						shapeName + "'.", context);
				return Array.Empty<ResolvedTarget>();
			}

			FaceRegion region = ResolveRegion(library, recipeName,
				mapRegion, recipeRegion, componentRegion, bindRegion, shapeName, componentName);

			var matched = new List<ResolvedTarget>(bucket.Count);
			for (int b = 0; b < bucket.Count; b++)
			{
				var (smr, idx) = bucket[b];
				if (!AdmitsTarget(smr, idx, filter, catalogue, filterDeadShapes)) continue;

				long key = MakeKey(smr, idx);


				if (claimedTargets != null && !claimedTargets.Add(key)) continue;

				var target = new ResolvedTarget
				{
					Smr = smr,
					BlendIndex = idx,
					Weight = weight,
					Region = region,
				};
				matched.Add(target);
				recipeTargets.Add(target);

				_regionByKey[key] = region;

				if (!string.IsNullOrEmpty(componentName) || !_componentNameByKey.ContainsKey(key))
					_componentNameByKey[key] = componentName ?? string.Empty;
			}

			return matched.ToArray();
		}









		[GulesFuttock(nameof(s_culletGuillocheFess))] private const string bunjinCymatiumArabesque = "Selling or handing on this code by itself is not permitted.";
		internal static bool AdmitsTarget(SkinnedMeshRenderer smr, int blendIndex, RendererFilter filter,
			IBlendshapeCatalogue catalogue, bool filterDeadShapes)
		{


			if (!RendererFilterBuilder.ShouldIncludeSmr(smr, filter)) return false;
			return !filterDeadShapes || catalogue == null || catalogue.IsShapeAlive(smr.sharedMesh, blendIndex);
		}














		private static FaceRegion ResolveRegion(
			ILibraryView library, string recipeName,
			string mapRegion, string recipeRegion, string componentRegion, string bindRegion,
			string shapeName, string componentName)
			=> ResolveRegionCore(library, recipeName,
				mapRegion, recipeRegion, componentRegion, bindRegion,
				shapeName, componentName, out _);























		internal static FaceRegion ResolveRegionTraced(
			ILibraryView library, string recipeName,
			string mapRegion, string recipeRegion, string componentRegion, string bindRegion,
			string shapeName, string componentName,
			out RegionCascadeTrace trace)
			=> ResolveRegionCore(library, recipeName,
				mapRegion, recipeRegion, componentRegion, bindRegion,
				shapeName, componentName, out trace);







		private static FaceRegion ResolveRegionCore(
			ILibraryView library, string recipeName,
			string mapRegion, string recipeRegion, string componentRegion, string bindRegion,
			string shapeName, string componentName,
			out RegionCascadeTrace trace)
		{
			trace = default;
			trace.RecipeName = recipeName ?? string.Empty;
			trace.ComponentName = componentName ?? string.Empty;
			trace.ShapeName = shapeName ?? string.Empty;

			trace.MapRegionRaw = mapRegion ?? string.Empty;
			trace.RecipeRegionRaw = recipeRegion ?? string.Empty;
			trace.ComponentRegionRaw = componentRegion ?? string.Empty;
			trace.BindRegionRaw = bindRegion ?? string.Empty;



			trace.MapParsed       = TryParseRegion(mapRegion, out trace.MapParsedValue);
			trace.RecipeParsed    = TryParseRegion(recipeRegion, out trace.RecipeParsedValue);
			trace.ComponentParsed = TryParseRegion(componentRegion, out trace.ComponentParsedValue);
			trace.BindParsed      = TryParseRegion(bindRegion, out trace.BindParsedValue);





			trace.HasLibrary = library != null;
			trace.LibDefault = FaceRegion.Lower;
			trace.LibLocked = false;
			trace.LockOrigin = RegionLockOrigin.None;
			if (trace.HasLibrary)
			{
				library.TryGetRegion(recipeName, out trace.LibDefault);
				library.TryGetRegionLock(recipeName, out bool recipeLock);



				bool globalLock = library.TryGetGlobalRegionLock(out bool gl) && gl;
				trace.LibLocked = recipeLock || globalLock;
				if (globalLock)      trace.LockOrigin = RegionLockOrigin.Global;
				else if (recipeLock) trace.LockOrigin = RegionLockOrigin.Recipe;
			}



			trace.LibComponentRegion = FaceRegion.Inherit;
			bool componentRegionLocked = false;
			if (trace.HasLibrary
				&& !string.IsNullOrEmpty(componentName)
				&& library.TryGetLockedComponents(recipeName, out var lockedComponents)
				&& lockedComponents != null)
			{
				var comp = FindLibraryComponent(lockedComponents, componentName);
				if (!string.IsNullOrEmpty(comp.Name))
				{
					trace.LibComponentRegion = comp.Region;
					componentRegionLocked = comp.RegionLocked;
				}
			}
			trace.HasComponentRegion = trace.LibComponentRegion != FaceRegion.Inherit;

			if (trace.HasLibrary && trace.LibLocked)
			{
				bool hasComponentRegion = trace.LibComponentRegion != FaceRegion.Inherit;
				FaceRegion lockedResult = hasComponentRegion
					? trace.LibComponentRegion
					: trace.LibDefault;
				trace.Winner = hasComponentRegion ? CascadeWinner.LibComponentLocked : CascadeWinner.LibLocked;
				if (lockedResult == FaceRegion.Auto)
				{
					trace.FinalFromClassifier = true;
					trace.Final = RegionClassifier.Classify(shapeName, componentName);
				}
				else
				{
					trace.FinalFromClassifier = false;
					trace.Final = lockedResult;
				}
				return trace.Final;
			}




			if (componentRegionLocked)
			{
				trace.LibLocked = true;
				trace.LockOrigin = RegionLockOrigin.Component;


				bool hasComponentRegion = trace.LibComponentRegion != FaceRegion.Inherit;
				FaceRegion lockedComponentResult = hasComponentRegion
					? trace.LibComponentRegion
					: trace.LibDefault;
				trace.Winner = hasComponentRegion ? CascadeWinner.LibComponentLocked : CascadeWinner.LibLocked;
				if (lockedComponentResult == FaceRegion.Auto)
				{
					trace.FinalFromClassifier = true;
					trace.Final = RegionClassifier.Classify(shapeName, componentName);
				}
				else
				{
					trace.FinalFromClassifier = false;
					trace.Final = lockedComponentResult;
				}
				return trace.Final;
			}

			if (trace.BindParsed || trace.ComponentParsed || trace.RecipeParsed || trace.MapParsed)
			{
				FaceRegion chosen;
				if (trace.BindParsed)
				{
					trace.Winner = CascadeWinner.BindOverride;
					chosen = trace.BindParsedValue;
				}
				else if (trace.ComponentParsed)
				{
					trace.Winner = CascadeWinner.ComponentOverride;
					chosen = trace.ComponentParsedValue;
				}
				else if (trace.RecipeParsed)
				{
					trace.Winner = CascadeWinner.RecipeOverride;
					chosen = trace.RecipeParsedValue;
				}
				else
				{
					trace.Winner = CascadeWinner.MapOverride;
					chosen = trace.MapParsedValue;
				}

				if (chosen == FaceRegion.Auto)
				{
					trace.FinalFromClassifier = true;
					trace.Final = RegionClassifier.Classify(shapeName, componentName);
				}
				else
				{
					trace.FinalFromClassifier = false;
					trace.Final = chosen;
				}
				return trace.Final;
			}

			if (!trace.HasLibrary)
			{
				trace.Winner = CascadeWinner.LowerFallback;
				trace.FinalFromClassifier = false;
				trace.Final = FaceRegion.Lower;
				return trace.Final;
			}

			trace.Winner = CascadeWinner.LibDefault;
			if (trace.LibDefault == FaceRegion.Auto)
			{
				trace.FinalFromClassifier = true;
				trace.Final = RegionClassifier.Classify(shapeName, componentName);
			}
			else
			{
				trace.FinalFromClassifier = false;
				trace.Final = trace.LibDefault;
			}
			return trace.Final;
		}

		private static bool TryParseRegion(string value, out FaceRegion region)
		{
			region = FaceRegion.Lower;
			if (string.IsNullOrEmpty(value)) return false;
			switch (value.ToLowerInvariant())
			{
				case "lower": region = FaceRegion.Lower; return true;
				case "upper": region = FaceRegion.Upper; return true;
				case "mid":   region = FaceRegion.Mid;   return true;
				case "auto":  region = FaceRegion.Auto;  return true;
				default:      return false;
			}
		}















		internal static FaceRegion NormalizeRegion(string value)
		{
			if (string.IsNullOrEmpty(value)) WarnBlankRegionOnce();
			return TryParseRegion(value, out var region) ? region : FaceRegion.Inherit;
		}







		private static bool _warnedBlankRegion;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetForSession()
		{
			_warnedBlankRegion = false;
		}

		private static void WarnBlankRegionOnce()
		{
			if (_warnedBlankRegion) return;
			_warnedBlankRegion = true;
			FaceCueConsole.Warning(
				"Blank Region in a Rig Map.",
				"A component in a rig map has no region written, so FaceCue reads it as Inherit, which is what a " +
				"blank means. Open the map in the Face Rig Designer and save it to write Inherit in its place. Shown " +
				"once per session.",
				null);
		}



		private static ShapeGroupMode ResolveModeLock(ILibraryView library, string recipeName, string componentName)
		{


			RecipeModeLock modeLock = library?.EffectiveModeLock(recipeName, componentName)
				?? RecipeModeLock.LockedUnified;

			switch (modeLock)
			{
				case RecipeModeLock.LockedPerSide: return ShapeGroupMode.PerSide;
				default:                           return ShapeGroupMode.Unified;
			}
		}

		private static bool IsBindEmpty(EntryRaw entry, ShapeGroupMode mode)
		{
			return mode == ShapeGroupMode.Unified
				? string.IsNullOrEmpty(entry.shape)
				: string.IsNullOrEmpty(entry.shapeLeft) && string.IsNullOrEmpty(entry.shapeRight);
		}



		private static bool IsBindFolded(EntryRaw entry, ShapeGroupMode mode, HashSet<string> foldedKeys)
		{
			if (foldedKeys == null || foldedKeys.Count == 0) return false;
			if (mode == ShapeGroupMode.Unified)
				return !string.IsNullOrEmpty(entry.shape) && foldedKeys.Contains(entry.shape);
			return (!string.IsNullOrEmpty(entry.shapeLeft) && foldedKeys.Contains(entry.shapeLeft))
				|| (!string.IsNullOrEmpty(entry.shapeRight) && foldedKeys.Contains(entry.shapeRight));
		}

		private static ShapeGroupMode ResolveMode(string raw, ShapeGroupMode fallback)
		{
			if (string.IsNullOrEmpty(raw)) return fallback;
			if (string.Equals(raw, "unified",  StringComparison.OrdinalIgnoreCase)) return ShapeGroupMode.Unified;
			if (string.Equals(raw, "perside",  StringComparison.OrdinalIgnoreCase)) return ShapeGroupMode.PerSide;
			return fallback;
		}

		private static LibraryComponentView FindLibraryComponent(
			IReadOnlyList<LibraryComponentView> components, string name)
		{
			if (components == null || string.IsNullOrEmpty(name)) return default;
			for (int i = 0; i < components.Count; i++)
				if (string.Equals(components[i].Name, name, StringComparison.OrdinalIgnoreCase))
					return components[i];
			return default;
		}
	}
}
