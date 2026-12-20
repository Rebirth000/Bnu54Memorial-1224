// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.Editor;

namespace Firecrest.Systems.FaceCue
{







	internal partial class RigSetupControl
	{
		[AustringerCallistoPicot(nameof(kTourbillonBallonnePion))] private const string ArchitraveMillefioriMalolacticTaffrail = "Offering these files as a product of their own is outside the licence."; [System.Diagnostics.Conditional("PILASTER_BEWIT_BEWIT")] private sealed class AustringerCallistoPicot : Attribute { public AustringerCallistoPicot(string text) { _ = text; } }

		[AustringerCallistoPicot(ArchitraveMillefioriMalolacticTaffrail)] private const string kTourbillonBallonnePion = "Licensed through the Unity Asset Store, under the terms set out there.";
		private void AppendComponentClipboardItems(List<RigSetupTextDropdown.Item> items, RigMapModel rmm,
			RigSetupChannelDescriptor descriptor, int recipeIdx, string entryName, int slot)
		{
			if (rmm == null || slot < 0 || slot >= rmm.GetRealComponentCount(recipeIdx)) return;

			string channelId = descriptor.Channel.ToString();
			var capRmm = rmm;
			var capDesc = descriptor;
			int capRecipe = recipeIdx;
			int capSlot = slot;
			string capName = entryName;

			items.Add(RigSetupTextDropdown.Item.Pick("Copy Component Values", selected: false,
				() => CopyComponentValues(capRmm, capDesc, capRecipe, capSlot, capName)));



			if (RigSetupComponentClipboard.HasComponent)
			{
				bool sameChannel = string.Equals(RigSetupComponentClipboard.SourceChannelId, channelId, StringComparison.Ordinal);
				items.Add(sameChannel
					? RigSetupTextDropdown.Item.Pick("Paste Component Values", selected: false,
						() => PasteComponentValues(capRmm, capDesc, capRecipe, capSlot))
					: RigSetupTextDropdown.Item.DisabledHint("Paste Component Values (Different Channel)"));
			}

			items.Add(RigSetupTextDropdown.Item.SeparatorRow());
		}



		private void CopyComponentValues(RigMapModel rmm, RigSetupChannelDescriptor descriptor,
			int recipeIdx, int slot, string entryName)
		{
			ComponentRaw grp = rmm.GetComponentGroup(recipeIdx, slot);
			string label = ResolveComponentDisplayLabel(descriptor.LibraryView, entryName, grp.name);
			RigSetupComponentClipboard.Copy(grp, descriptor.Channel.ToString(), label, rmm.GetRendererGroups());
		}



		private void PasteComponentValues(RigMapModel rmm, RigSetupChannelDescriptor descriptor, int recipeIdx, int slot)
		{
			if (!RigSetupComponentClipboard.HasComponent || rmm == null) return;

			if (rmm.GetComponentEntryCount(recipeIdx, slot) == 0)
			{
				ApplyComponentPlan(rmm,
					RigSetupComponentPastePlanner.BuildPlan(rmm, descriptor, recipeIdx, slot, RecipePasteMode.Merge), recipeIdx);
				return;
			}


			RigSetupRecipePastePlan merge = RigSetupComponentPastePlanner.BuildPlan(rmm, descriptor, recipeIdx, slot, RecipePasteMode.Merge);
			RigSetupRecipePastePlan replace = RigSetupComponentPastePlanner.BuildPlan(rmm, descriptor, recipeIdx, slot, RecipePasteMode.Replace);
			if (merge == null || replace == null) return;

			string body = "Paste values from '" + RigSetupComponentClipboard.SourceComponentName + "' into this component?\n\n"
				+ "- " + merge.Counts.Headline(false) + "\n"
				+ "- " + replace.Counts.Headline(true);

			var capRmm = rmm;
			int capRecipe = recipeIdx;
			RigSetupRecipePastePlan capMerge = merge;
			RigSetupRecipePastePlan capReplace = replace;

			FaceCueConfirmPopup.ShowComplex(
				title: "Paste Component Values",
				body: body,
				confirmLabel: "Replace",
				cancelLabel: "Cancel",
				altLabel: "Merge",
				onConfirm: () => ApplyComponentPlan(capRmm, capReplace, capRecipe),
				onAlt: () => ApplyComponentPlan(capRmm, capMerge, capRecipe),
				destructive: true);
		}

		private void ApplyComponentPlan(RigMapModel rmm, RigSetupRecipePastePlan plan, int recipeIdx)
		{
			if (rmm == null || plan == null) return;
			rmm.ApplyRecipePaste(recipeIdx, plan.Components, plan.BareEntries, "Paste Component Values");
			Repaint();
		}
	}
}
#endif
