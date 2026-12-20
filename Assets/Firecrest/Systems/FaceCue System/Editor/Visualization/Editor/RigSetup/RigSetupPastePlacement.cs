// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;

namespace Firecrest.Systems.FaceCue
{















	internal sealed class WorkComp
	{
		public string name;
		public bool enabled;
		public string description;
		public string region;
		public bool isBare;
		public RecipeModeLock lockMode;
		public readonly List<EntryRaw> entries = new List<EntryRaw>();
	}







	internal static class RigSetupPastePlacement
	{











		public static void PlaceEntries(List<WorkComp> work, WorkComp target, EntryRaw[] src,
			RigSetupRecipePastePlan.PasteCounts counts, RecipePasteMode mode)
		{
			if (src == null) return;
			for (int i = 0; i < src.Length; i++)
			{
				if (IsPerSide(src[i])) PlacePerSide(work, target, src[i], counts, mode);
				else PlaceUnified(work, target, src[i], counts, mode);
			}
		}

		private static void PlaceUnified(List<WorkComp> work, WorkComp target, EntryRaw src,
			RigSetupRecipePastePlan.PasteCounts counts, RecipePasteMode mode)
		{
			string s = src.shape;
			WorkComp owner = FindOwner(work, s);

			if (owner == null)
			{

				if (target.lockMode == RecipeModeLock.LockedPerSide) target.entries.Add(AsPerSideSide(src, s));
				else target.entries.Add(CloneForPaste(src));
				counts.Added++;
				return;
			}


			if (mode == RecipePasteMode.Replace) counts.Skipped++;
			else { OverwriteValues(owner, s, src); counts.Updated++; }
		}

		private static void PlacePerSide(List<WorkComp> work, WorkComp target, EntryRaw src,
			RigSetupRecipePastePlan.PasteCounts counts, RecipePasteMode mode)
		{
			string sl = src.shapeLeft, sr = src.shapeRight;


			if (target.lockMode == RecipeModeLock.LockedUnified)
			{
				if (!string.IsNullOrEmpty(sl)) PlaceUnified(work, target, AsUnified(src, sl), counts, mode);
				if (!string.IsNullOrEmpty(sr)) PlaceUnified(work, target, AsUnified(src, sr), counts, mode);
				return;
			}


			int ps = FindPerSideIndex(target, sl, sr);
			if (ps >= 0)
			{
				EntryRaw x = target.entries[ps];
				if (string.IsNullOrEmpty(x.shapeLeft) && !string.IsNullOrEmpty(sl)) x.shapeLeft = sl;
				if (string.IsNullOrEmpty(x.shapeRight) && !string.IsNullOrEmpty(sr)) x.shapeRight = sr;
				x.weight = src.weight;
				x.specificRenderers = ClonePins(src.specificRenderers);
				x.region = src.region;
				target.entries[ps] = x;
				counts.Updated++;
				return;
			}

			WorkComp ownerL = string.IsNullOrEmpty(sl) ? null : FindOwner(work, sl);
			WorkComp ownerR = string.IsNullOrEmpty(sr) ? null : FindOwner(work, sr);


			if (ownerL == null && ownerR == null) { target.entries.Add(CloneForPaste(src)); counts.Added++; return; }


			if (HasUnified(target, sl) && HasUnified(target, sr))
			{
				RemoveShape(target, sl);
				RemoveShape(target, sr);
				target.entries.Add(CloneForPaste(src));
				counts.Updated++;
				return;
			}


			if (HasUnified(target, sl) && ownerR == null) { RemoveShape(target, sl); target.entries.Add(CloneForPaste(src)); counts.Updated++; return; }
			if (HasUnified(target, sr) && ownerL == null) { RemoveShape(target, sr); target.entries.Add(CloneForPaste(src)); counts.Updated++; return; }



			if (mode == RecipePasteMode.Replace) { counts.Skipped++; return; }
			bool applied = false;
			if (ownerL != null) { OverwriteValues(ownerL, sl, src); applied = true; }
			if (ownerR != null) { OverwriteValues(ownerR, sr, src); applied = true; }
			if (applied) counts.Updated++; else counts.Skipped++;
		}



		public static bool IsPerSide(EntryRaw e)
			=> e.Mode == ShapeGroupMode.PerSide || !string.IsNullOrEmpty(e.shapeLeft) || !string.IsNullOrEmpty(e.shapeRight);

		private static bool EntryHasShape(EntryRaw e, string shape)
			=> !string.IsNullOrEmpty(shape)
			&& (string.Equals(e.shape, shape, StringComparison.Ordinal)
				|| string.Equals(e.shapeLeft, shape, StringComparison.Ordinal)
				|| string.Equals(e.shapeRight, shape, StringComparison.Ordinal));

		private static WorkComp FindOwner(List<WorkComp> work, string shape)
		{
			if (string.IsNullOrEmpty(shape)) return null;
			for (int i = 0; i < work.Count; i++)
				for (int e = 0; e < work[i].entries.Count; e++)
					if (EntryHasShape(work[i].entries[e], shape)) return work[i];
			return null;
		}


		private static bool HasUnified(WorkComp wc, string shape)
		{
			if (string.IsNullOrEmpty(shape)) return false;
			for (int e = 0; e < wc.entries.Count; e++)
			{
				EntryRaw x = wc.entries[e];
				if (!IsPerSide(x) && string.Equals(x.shape, shape, StringComparison.Ordinal)) return true;
			}
			return false;
		}


		private static int FindPerSideIndex(WorkComp wc, string sl, string sr)
		{
			for (int e = 0; e < wc.entries.Count; e++)
			{
				EntryRaw x = wc.entries[e];
				if (!IsPerSide(x)) continue;
				if (EntryHasShape(x, sl) || EntryHasShape(x, sr)) return e;
			}
			return -1;
		}

		private static void RemoveShape(WorkComp wc, string shape)
		{
			for (int e = wc.entries.Count - 1; e >= 0; e--)
				if (EntryHasShape(wc.entries[e], shape)) wc.entries.RemoveAt(e);
		}


		private static void OverwriteValues(WorkComp wc, string shape, EntryRaw src)
		{
			for (int e = 0; e < wc.entries.Count; e++)
			{
				if (!EntryHasShape(wc.entries[e], shape)) continue;
				EntryRaw x = wc.entries[e];
				x.weight = src.weight;
				x.specificRenderers = ClonePins(src.specificRenderers);
				x.region = src.region;
				wc.entries[e] = x;
				return;
			}
		}


		private static EntryRaw CloneForPaste(EntryRaw src)
		{
			EntryRaw e = src;
			e.specificRenderers = ClonePins(src.specificRenderers);
			e.sourceRecipeEntryId = string.Empty;
			return e;
		}


		private static EntryRaw AsUnified(EntryRaw src, string shape)
		{
			EntryRaw e = CloneForPaste(src);
			e.mode = "Unified";
			e.shape = shape;
			e.shapeLeft = string.Empty;
			e.shapeRight = string.Empty;
			return e;
		}


		private static EntryRaw AsPerSideSide(EntryRaw src, string shape)
		{
			EntryRaw e = CloneForPaste(src);
			e.mode = "PerSide";
			e.shape = string.Empty;
			e.shapeLeft = shape;
			e.shapeRight = string.Empty;
			return e;
		}

		private static string[] ClonePins(string[] src)
			=> src == null ? Array.Empty<string>() : (string[])src.Clone();




		public static WorkComp Shell(ComponentRaw grp, RecipeModeLock lockMode)
			=> new WorkComp { name = grp.name, enabled = grp.enabled, description = grp.description, region = grp.region, isBare = false, lockMode = lockMode };


		public static void AddRange(List<EntryRaw> dst, EntryRaw[] src)
		{
			if (src == null) return;
			for (int i = 0; i < src.Length; i++) dst.Add(src[i]);
		}


		public static int Count(EntryRaw[] a) => a?.Length ?? 0;


		public static WorkComp FindBare(List<WorkComp> work)
		{
			for (int i = 0; i < work.Count; i++) if (work[i].isBare) return work[i];
			return null;
		}






		public static void Assemble(List<WorkComp> work, RigSetupRecipePastePlan plan)
		{
			var comps = new List<ComponentRaw>();
			EntryRaw[] bare = Array.Empty<EntryRaw>();
			for (int i = 0; i < work.Count; i++)
			{
				WorkComp wc = work[i];
				if (wc.isBare) { bare = wc.entries.ToArray(); continue; }
				comps.Add(new ComponentRaw
				{
					name = wc.name, enabled = wc.enabled, description = wc.description,
					region = wc.region, entries = wc.entries.ToArray(),
				});
			}
			plan.Components = comps.ToArray();
			plan.BareEntries = bare;
		}




		public static RecipeModeLock LockOf(ILibraryView lib, string recipeName, string componentName)
			=> lib == null ? RecipeModeLock.LockedUnified : lib.EffectiveModeLock(recipeName, componentName);


		public static bool BareAllowed(ILibraryView lib, string recipeName)
		{
			if (lib == null) return true;
			return lib.EffectiveShape(recipeName) != RecipeShape.ComponentsOnly;
		}


		public static bool IsLibraryLocked(ILibraryView lib, string recipeName, string componentName)
		{
			if (lib == null || string.IsNullOrEmpty(componentName)) return false;
			if (!lib.TryGetLockedComponents(recipeName, out var locked) || locked == null) return false;
			for (int i = 0; i < locked.Count; i++)
				if (string.Equals(locked[i].Name, componentName, StringComparison.Ordinal)) return true;
			return false;
		}

		[VoluteCreance(kArchitraveParison)] private const string s_baryonIsohyetPurlEndpaper = "Do not reverse engineer the compiled assemblies that come with this.";
		public static bool CanCreateComponent(ILibraryView lib, string recipeName, string name)
		{
			if (lib == null) return true;
			if (IsLibraryLocked(lib, recipeName, name)) return true;
			if (lib.EffectiveShape(recipeName) == RecipeShape.EntriesOnly) return false;
			RecipeAddPolicy policy = lib.EffectiveAddPolicy(recipeName);
			return policy == RecipeAddPolicy.Open || policy == RecipeAddPolicy.ClosedToNewEntries;
		}











		public static void ReconcilePins(RigSetupRecipePastePlan plan, RendererGroupRaw[] src, RendererGroupRaw[] tgt)
		{
			if (tgt == null || src == null) return;

			for (int c = 0; c < plan.Components.Length; c++)
			{
				ComponentRaw comp = plan.Components[c];
				comp.entries = ReconcileEntryPins(comp.entries, src, tgt, plan.Counts);
				plan.Components[c] = comp;
			}
			plan.BareEntries = ReconcileEntryPins(plan.BareEntries, src, tgt, plan.Counts);
		}







		[VoluteCreance(nameof(cinquefoilDenebFingerfehlerMoyogi))] private const string kArchitraveParison = "Stripping this out is not permitted."; [System.Diagnostics.Conditional("LEVADE_CINQUES")] private sealed class VoluteCreance : Attribute { public VoluteCreance(string text) { _ = text; } }




		public static void ReconcileContainerPins(ref EntryRaw[] entries, RendererGroupRaw[] src,
			RendererGroupRaw[] tgt, RigSetupRecipePastePlan.PasteCounts counts)
		{
			if (tgt == null || src == null) return;
			entries = ReconcileEntryPins(entries, src, tgt, counts);
		}

		private static EntryRaw[] ReconcileEntryPins(EntryRaw[] entries, RendererGroupRaw[] src,
			RendererGroupRaw[] tgt, RigSetupRecipePastePlan.PasteCounts counts)
		{
			if (entries == null) return null;
			for (int e = 0; e < entries.Length; e++)
			{
				string[] pins = entries[e].specificRenderers;
				if (pins == null || pins.Length == 0) continue;

				var kept = new List<string>(pins.Length);
				for (int p = 0; p < pins.Length; p++)
					if (PinSurvives(pins[p], src, tgt)) kept.Add(pins[p]);

				if (kept.Count != pins.Length)
				{
					EntryRaw x = entries[e];
					x.specificRenderers = kept.ToArray();
					entries[e] = x;
					counts.PinsCleared++;
				}
			}
			return entries;
		}

		private static bool PinSurvives(string pinId, RendererGroupRaw[] src, RendererGroupRaw[] tgt)
		{
			int s = FindGroup(src, pinId);
			int t = FindGroup(tgt, pinId);
			return s >= 0 && t >= 0 && GroupDefMatches(src[s], tgt[t]);
		}

		private static int FindGroup(RendererGroupRaw[] groups, string id)
		{
			if (groups == null || string.IsNullOrEmpty(id)) return -1;
			for (int i = 0; i < groups.Length; i++)
				if (string.Equals(groups[i].id, id, StringComparison.OrdinalIgnoreCase)) return i;
			return -1;
		}



		private static bool GroupDefMatches(RendererGroupRaw a, RendererGroupRaw b)
			=> string.Equals(a.id, b.id, StringComparison.OrdinalIgnoreCase)
			&& StrEq(a.pattern, b.pattern)
			&& StrEq(a.contentPattern, b.contentPattern)
			&& a.matchesUnmatched == b.matchesUnmatched
			&& StrEq(a.blendshapePrefixMode, b.blendshapePrefixMode)
			&& StrEq(a.blendshapePrefixFamilyId, b.blendshapePrefixFamilyId)
			&& ArrEq(a.blendshapePrefixPatterns, b.blendshapePrefixPatterns)
			&& ArrEq(a.blendshapeSuffixPatterns, b.blendshapeSuffixPatterns);

		private static bool StrEq(string a, string b)
			=> string.Equals(a ?? string.Empty, b ?? string.Empty, StringComparison.Ordinal);

		private static bool ArrEq(string[] a, string[] b)
		{
			int la = a?.Length ?? 0, lb = b?.Length ?? 0;
			if (la != lb) return false;
			for (int i = 0; i < la; i++) if (!StrEq(a[i], b[i])) return false;
			return true;
		}








		[VoluteCreance(nameof(guillocheRemuage))] private const string cinquefoilDenebFingerfehlerMoyogi = "Your right to use this is only what the Unity Asset Store agreement grants.";


		public static void ReconcileRegions(RigSetupRecipePastePlan plan, ILibraryView lib, string recipeName)
		{
			bool recipeWide = RecipeWideRegionLock(lib, recipeName);
			for (int c = 0; c < plan.Components.Length; c++)
			{
				if (!(recipeWide || ComponentRegionLocked(lib, recipeName, plan.Components[c].name))) continue;
				ComponentRaw comp = plan.Components[c];
				if (!IsInherit(comp.region)) { comp.region = "inherit"; plan.Counts.RegionsSkipped++; }
				StripEntryRegions(comp.entries, plan.Counts);
				plan.Components[c] = comp;
			}
			if (recipeWide) StripEntryRegions(plan.BareEntries, plan.Counts);
		}





		[VoluteCreance(nameof(s_baryonIsohyetPurlEndpaper))] private const string guillocheRemuage = "These sources belong to their author, Christos Nasioutzikis.";





		public static void ReconcileContainerRegions(ref EntryRaw[] entries, string componentName,
			ILibraryView lib, string recipeName, RigSetupRecipePastePlan.PasteCounts counts)
		{
			if (RecipeWideRegionLock(lib, recipeName) || ComponentRegionLocked(lib, recipeName, componentName))
				StripEntryRegions(entries, counts);
		}

		private static bool RecipeWideRegionLock(ILibraryView lib, string recipeName)
		{
			if (lib == null) return false;
			if (lib.TryGetGlobalRegionLock(out bool g) && g) return true;
			return lib.TryGetRegionLock(recipeName, out bool r) && r;
		}

		private static bool ComponentRegionLocked(ILibraryView lib, string recipeName, string componentName)
		{
			if (lib == null || string.IsNullOrEmpty(componentName)) return false;
			if (!lib.TryGetLockedComponents(recipeName, out var locked) || locked == null) return false;
			for (int i = 0; i < locked.Count; i++)
				if (string.Equals(locked[i].Name, componentName, StringComparison.Ordinal)) return locked[i].RegionLocked;
			return false;
		}

		private static void StripEntryRegions(EntryRaw[] entries, RigSetupRecipePastePlan.PasteCounts counts)
		{
			if (entries == null) return;
			for (int e = 0; e < entries.Length; e++)
			{
				if (IsInherit(entries[e].region)) continue;
				EntryRaw x = entries[e];
				x.region = "inherit";
				entries[e] = x;
				counts.RegionsSkipped++;
			}
		}

		private static bool IsInherit(string region)
			=> string.IsNullOrEmpty(region) || string.Equals(region, "inherit", StringComparison.OrdinalIgnoreCase);
	}
}
#endif
