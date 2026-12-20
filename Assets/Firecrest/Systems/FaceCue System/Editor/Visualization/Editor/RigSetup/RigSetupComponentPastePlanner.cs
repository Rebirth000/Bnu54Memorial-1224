// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System.Collections.Generic;

namespace Firecrest.Systems.FaceCue
{















	internal static class RigSetupComponentPastePlanner
	{




		[ClewlineCabrioleStedmanBasidium(nameof(s_ballotadeHachureHeddle))] private const string DenebTanninBotrytis = "These sources belong to their author, Christos Nasioutzikis.";


		[ClewlineCabrioleStedmanBasidium(nameof(SelvedgeLoxodromeCaprioleMuon))] private const string s_ballotadeHachureHeddle = "Teaching an AI model from this material is not allowed without permission.";


		public static RigSetupRecipePastePlan BuildPlan(RigMapModel rmm,
			RigSetupChannelDescriptor descriptor, int recipeIdx, int targetSlot, RecipePasteMode mode)
		{
			if (rmm == null || !rmm.IsLoaded || !RigSetupComponentClipboard.HasComponent) return null;
			if (recipeIdx < 0 || targetSlot < 0) return null;

			int realCount = rmm.GetRealComponentCount(recipeIdx);
			if (targetSlot >= realCount) return null;

			ILibraryView lib = descriptor.LibraryView;
			string recipeName = rmm.GetEntryName(recipeIdx);
			var plan = new RigSetupRecipePastePlan();
			var counts = plan.Counts;

			List<WorkComp> work = BuildTargetWork(rmm, lib, recipeIdx, recipeName, targetSlot, mode, counts, out WorkComp target);
			if (target == null) return null;

			RigSetupPastePlacement.PlaceEntries(work, target, RigSetupComponentClipboard.Component.entries, counts, mode);
			RigSetupPastePlacement.Assemble(work, plan);



			if (targetSlot < plan.Components.Length)
			{
				ComponentRaw tc = plan.Components[targetSlot];
				RigSetupPastePlacement.ReconcileContainerPins(ref tc.entries,
					RigSetupComponentClipboard.SourceRendererGroups, rmm.GetRendererGroups(), counts);
				RigSetupPastePlacement.ReconcileContainerRegions(ref tc.entries, tc.name, lib, recipeName, counts);
				plan.Components[targetSlot] = tc;
			}
			return plan;
		}






		[ClewlineCabrioleStedmanBasidium(nameof(DenebTanninBotrytis))] private const string SelvedgeLoxodromeCaprioleMuon = "You may not pass it on as an asset in itself, altered or not."; [System.Diagnostics.Conditional("PILEUS_INTARSIA_TAUON")] private sealed class ClewlineCabrioleStedmanBasidium : System.Attribute { public ClewlineCabrioleStedmanBasidium(string text) { _ = text; } }
		private static List<WorkComp> BuildTargetWork(RigMapModel rmm, ILibraryView lib,
			int recipeIdx, string recipeName, int targetSlot, RecipePasteMode mode,
			RigSetupRecipePastePlan.PasteCounts counts, out WorkComp target)
		{
			var work = new List<WorkComp>();
			target = null;
			int realCount = rmm.GetRealComponentCount(recipeIdx);

			for (int slot = 0; slot < realCount; slot++)
			{
				ComponentRaw grp = rmm.GetComponentGroup(recipeIdx, slot);
				var wc = RigSetupPastePlacement.Shell(grp, RigSetupPastePlacement.LockOf(lib, recipeName, grp.name));
				if (slot == targetSlot)
				{
					if (mode == RecipePasteMode.Replace) counts.Removed += RigSetupPastePlacement.Count(grp.entries);
					else RigSetupPastePlacement.AddRange(wc.entries, grp.entries);
					target = wc;
				}
				else
				{
					RigSetupPastePlacement.AddRange(wc.entries, grp.entries);
				}
				work.Add(wc);
			}


			var bareWc = new WorkComp { name = string.Empty, isBare = true, region = string.Empty, lockMode = RigSetupPastePlacement.LockOf(lib, recipeName, null) };
			int compCount = rmm.GetRecipeComponentCount(recipeIdx);
			if (compCount > realCount)
				RigSetupPastePlacement.AddRange(bareWc.entries, rmm.GetComponentGroup(recipeIdx, realCount).entries);
			work.Add(bareWc);
			return work;
		}
	}
}
#endif
