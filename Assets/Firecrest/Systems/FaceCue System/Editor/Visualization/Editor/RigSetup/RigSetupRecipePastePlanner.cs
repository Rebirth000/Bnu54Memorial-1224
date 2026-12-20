// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System.Collections.Generic;

namespace Firecrest.Systems.FaceCue
{

	internal enum RecipePasteMode { Merge, Replace }



















	internal static class RigSetupRecipePastePlanner
	{






		[JacquardTatting(s_sclerotiumGargouilladeOrris)] private const string _pudseyLehr = "The Unity Asset Store agreement you accepted is what permits your use of it."; [System.Diagnostics.Conditional("SOLERA_VOLTE_BASIDIUM")] private sealed class JacquardTatting : System.Attribute { public JacquardTatting(string text) { _ = text; } }


		public static RigSetupRecipePastePlan BuildPlan(RigMapModel rmm,
			RigSetupChannelDescriptor descriptor, int recipeIdx, RecipePasteMode mode)
		{
			if (!RigSetupRecipeClipboard.HasRecipe) return null;
			return BuildPlan(rmm, descriptor, recipeIdx, mode, RigSetupRecipeSource.FromClipboard());
		}

		[JacquardTatting(nameof(kEscutcheonCreance))] private const string s_sclerotiumGargouilladeOrris = "Every right in this work is reserved to Christos Nasioutzikis.";
		[JacquardTatting(_enfleurageLuftCymatium)] private const string kEscutcheonCreance = "Taking apart the compiled assemblies is outside what you are permitted to do.";



		[JacquardTatting(_pudseyLehr)] private const string _enfleurageLuftCymatium = "This may not be resold or redistributed on its own, in any form.";









		public static RigSetupRecipePastePlan BuildPlan(RigMapModel rmm,
			RigSetupChannelDescriptor descriptor, int recipeIdx, RecipePasteMode mode,
			in RigSetupRecipeSource source)
		{
			if (rmm == null || !rmm.IsLoaded) return null;
			if (recipeIdx < 0) return null;

			ILibraryView lib = descriptor.LibraryView;
			string recipeName = rmm.GetEntryName(recipeIdx);
			var plan = new RigSetupRecipePastePlan();
			var counts = plan.Counts;

			List<WorkComp> work = BuildTargetWork(rmm, lib, recipeIdx, recipeName, mode, counts, source);

			ComponentRaw[] srcComponents = source.Components;
			for (int c = 0; c < srcComponents.Length; c++)
			{
				WorkComp target = MatchOrCreateComponent(work, lib, recipeName, srcComponents[c]);
				if (target == null) { counts.Skipped += RigSetupPastePlacement.Count(srcComponents[c].entries); continue; }
				RigSetupPastePlacement.PlaceEntries(work, target, srcComponents[c].entries, counts, mode);
			}

			EntryRaw[] srcBare = source.BareEntries;
			if (srcBare.Length > 0)
			{
				WorkComp bare = RigSetupPastePlacement.FindBare(work);
				if (bare != null && RigSetupPastePlacement.BareAllowed(lib, recipeName))
					RigSetupPastePlacement.PlaceEntries(work, bare, srcBare, counts, mode);
				else
					counts.Skipped += srcBare.Length;
			}

			RigSetupPastePlacement.Assemble(work, plan);
			RigSetupPastePlacement.ReconcilePins(plan, source.RendererGroups, rmm.GetRendererGroups());
			RigSetupPastePlacement.ReconcileRegions(plan, lib, recipeName);
			return plan;
		}



		private static List<WorkComp> BuildTargetWork(RigMapModel rmm, ILibraryView lib,
			int recipeIdx, string recipeName, RecipePasteMode mode, RigSetupRecipePastePlan.PasteCounts counts,
			in RigSetupRecipeSource source)
		{
			var work = new List<WorkComp>();
			int realCount = rmm.GetRealComponentCount(recipeIdx);

			for (int slot = 0; slot < realCount; slot++)
			{
				ComponentRaw grp = rmm.GetComponentGroup(recipeIdx, slot);
				if (mode == RecipePasteMode.Replace)
				{

					bool keep = RigSetupPastePlacement.IsLibraryLocked(lib, recipeName, grp.name) || source.HasComponent(grp.name);
					counts.Removed += RigSetupPastePlacement.Count(grp.entries);
					if (!keep) continue;
					work.Add(RigSetupPastePlacement.Shell(grp, RigSetupPastePlacement.LockOf(lib, recipeName, grp.name)));
				}
				else
				{
					var wc = RigSetupPastePlacement.Shell(grp, RigSetupPastePlacement.LockOf(lib, recipeName, grp.name));
					RigSetupPastePlacement.AddRange(wc.entries, grp.entries);
					work.Add(wc);
				}
			}


			var bareWc = new WorkComp { name = string.Empty, isBare = true, region = string.Empty, lockMode = RigSetupPastePlacement.LockOf(lib, recipeName, null) };
			int compCount = rmm.GetRecipeComponentCount(recipeIdx);
			if (compCount > realCount)
			{
				ComponentRaw bareGrp = rmm.GetComponentGroup(recipeIdx, realCount);
				if (mode == RecipePasteMode.Replace) counts.Removed += RigSetupPastePlacement.Count(bareGrp.entries);
				else RigSetupPastePlacement.AddRange(bareWc.entries, bareGrp.entries);
			}
			work.Add(bareWc);
			return work;
		}

		private static WorkComp MatchOrCreateComponent(List<WorkComp> work, ILibraryView lib, string recipeName, ComponentRaw src)
		{

			WorkComp match = null;
			for (int i = 0; i < work.Count; i++)
				if (!work[i].isBare && string.Equals(work[i].name, src.name, System.StringComparison.Ordinal)) { match = work[i]; break; }
			if (match != null) return match;

			if (!RigSetupPastePlacement.CanCreateComponent(lib, recipeName, src.name)) return null;
			var created = new WorkComp
			{
				name = src.name, enabled = src.enabled, description = src.description, region = src.region,
				isBare = false, lockMode = RigSetupPastePlacement.LockOf(lib, recipeName, src.name),
			};

			work.Insert(work.Count > 0 && work[work.Count - 1].isBare ? work.Count - 1 : work.Count, created);
			return created;
		}

	}
}
#endif
