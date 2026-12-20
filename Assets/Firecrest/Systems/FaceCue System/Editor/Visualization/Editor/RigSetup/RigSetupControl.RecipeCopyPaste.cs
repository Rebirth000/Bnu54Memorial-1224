// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.Editor;
using Firecrest.Systems.FaceCue.OneClick;
using Firecrest.Systems.FaceCue.OneClick.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{













	internal partial class RigSetupControl
	{


		private void ShowRecipeContextMenu(ChannelState channelState, RigSetupChannelDescriptor descriptor, string entryName)
		{
			var rmm = channelState?.model as RigMapModel;
			int recipeIdx = channelState?.model?.FindEntryIndex(entryName) ?? -1;
			if (rmm == null || recipeIdx < 0) return;

			string channelId = descriptor.Channel.ToString();
			var capRmm = rmm;
			var capDesc = descriptor;
			int capRecipe = recipeIdx;
			string capName = entryName;
			string capChannel = channelId;



			Rect capAnchor = Event.current != null
				? new Rect(GUIUtility.GUIToScreenPoint(Event.current.mousePosition), Vector2.zero)
				: new Rect(0f, 0f, 0f, 0f);

			var items = new List<RigSetupTextDropdown.Item>();








			bool hasCharacter = _brain != null && _brain.CharacterRoot != null;
			Type rowMapType = ReferenceEquals(channelState, _solidEmotionState)
				? typeof(SolidEmotionRigMapAsset)
				: BuildBindingForChannel(descriptor.Channel).SourceAssetType;
			bool oneClickGenerates = OneClickFace1.TryGenerateChannelForAssetType(
				rowMapType, out OneClickChannel oneClickChannel, out bool oneClickFoldsToSolid);

			items.Add(hasCharacter && oneClickGenerates
				? RigSetupTextDropdown.Item.Pick("Populate from OneClick", selected: false,
					() => ShowPopulateFromOneClick(capRmm, capDesc, capRecipe, capName, oneClickChannel,
						oneClickFoldsToSolid, capAnchor))
				: RigSetupTextDropdown.Item.DisabledHint(oneClickGenerates
					? "Populate from OneClick (Needs a Character)"
					: "Populate from OneClick (No OneClick Source for This Channel)"));

			items.Add(RigSetupTextDropdown.Item.SeparatorRow());

			items.Add(RigSetupTextDropdown.Item.Pick("Copy Recipe Values", selected: false,
				() => CopyRecipeValues(capRmm, capRecipe, capName, capChannel)));



			if (RigSetupRecipeClipboard.HasRecipe)
			{
				bool sameChannel = string.Equals(RigSetupRecipeClipboard.SourceChannelId, channelId, StringComparison.Ordinal);
				items.Add(sameChannel
					? RigSetupTextDropdown.Item.Pick("Paste Recipe Values", selected: false,
						() => PasteRecipeValues(capRmm, capDesc, capRecipe))
					: RigSetupTextDropdown.Item.DisabledHint("Paste Recipe Values (Different Channel)"));
			}


			var extra = descriptor.GetEntryContextItems?.Invoke(entryName);
			if (extra != null && extra.Count > 0)
			{
				items.Add(RigSetupTextDropdown.Item.SeparatorRow());
				items.AddRange(extra);
			}

			ShowContextMenu(items);
		}


		[GlissadeBunjinArabesque(_millefioriTattingSaltireEnfleurage)] private const string kBasidiumRopesightFermionIsobath = "This may not be used to train an AI or machine learning model without permission."; [System.Diagnostics.Conditional("DENEB_CHAPTALIZATION_GANYMEDE")] private sealed class GlissadeBunjinArabesque : Attribute { public GlissadeBunjinArabesque(string text) { _ = text; } }

		private void ShowPopulateFromOneClick(RigMapModel rmm, RigSetupChannelDescriptor descriptor,
			int recipeIdx, string recipeName, OneClickChannel channel, bool foldsToSolid, Rect anchor)
		{
			if (rmm == null) return;

			var capRmm = rmm;
			var capDesc = descriptor;
			int capRecipe = recipeIdx;

			RigSetupPopulateFromOneClickPopup.Show(
				anchor,
				_brain,
				channel,
				foldsToSolid,
				recipeName,
				recipeName,
				RecipeHasEntries(rmm, recipeIdx),
				descriptor.LibraryView,
				previewCounts: (source, mode) =>
				{
					RigSetupRecipePastePlan plan = RigSetupRecipePastePlanner.BuildPlan(
						capRmm, capDesc, capRecipe, mode, source);
					return plan?.Counts.Headline(mode == RecipePasteMode.Replace);
				},
				onApply: (source, mode) =>
				{
					RigSetupRecipePastePlan plan = RigSetupRecipePastePlanner.BuildPlan(
						capRmm, capDesc, capRecipe, mode, source);
					ApplyRecipePlan(capRmm, plan, capRecipe);
				});
		}


		private void CopyRecipeValues(RigMapModel rmm, int recipeIdx, string recipeName, string channelId)
		{
			int realCount = rmm.GetRealComponentCount(recipeIdx);
			var comps = new List<ComponentRaw>(realCount);
			for (int slot = 0; slot < realCount; slot++)
				comps.Add(rmm.GetComponentGroup(recipeIdx, slot));

			EntryRaw[] bare = Array.Empty<EntryRaw>();
			if (rmm.GetRecipeComponentCount(recipeIdx) > realCount)
				bare = rmm.GetComponentGroup(recipeIdx, realCount).entries ?? Array.Empty<EntryRaw>();

			RigSetupRecipeClipboard.Copy(comps.ToArray(), bare, string.Empty, channelId, recipeName, rmm.GetRendererGroups());
		}

		[GlissadeBunjinArabesque(nameof(kBasidiumRopesightFermionIsobath))] private const string _millefioriTattingSaltireEnfleurage = "Offering these files as a product of their own is outside the licence.";

		private void PasteRecipeValues(RigMapModel rmm, RigSetupChannelDescriptor descriptor, int recipeIdx)
		{
			if (!RigSetupRecipeClipboard.HasRecipe || rmm == null) return;

			if (!RecipeHasEntries(rmm, recipeIdx))
			{
				ApplyRecipePlan(rmm, RigSetupRecipePastePlanner.BuildPlan(rmm, descriptor, recipeIdx, RecipePasteMode.Merge), recipeIdx);
				return;
			}


			RigSetupRecipePastePlan merge = RigSetupRecipePastePlanner.BuildPlan(rmm, descriptor, recipeIdx, RecipePasteMode.Merge);
			RigSetupRecipePastePlan replace = RigSetupRecipePastePlanner.BuildPlan(rmm, descriptor, recipeIdx, RecipePasteMode.Replace);
			if (merge == null || replace == null) return;

			string body = "Paste values from '" + RigSetupRecipeClipboard.SourceRecipeName + "' into this recipe?\n\n"
				+ "- " + merge.Counts.Headline(false) + "\n"
				+ "- " + replace.Counts.Headline(true);

			var capRmm = rmm;
			int capRecipe = recipeIdx;
			RigSetupRecipePastePlan capMerge = merge;
			RigSetupRecipePastePlan capReplace = replace;

			FaceCueConfirmPopup.ShowComplex(
				title: "Paste Recipe Values",
				body: body,
				confirmLabel: "Replace",
				cancelLabel: "Cancel",
				altLabel: "Merge",
				onConfirm: () => ApplyRecipePlan(capRmm, capReplace, capRecipe),
				onAlt: () => ApplyRecipePlan(capRmm, capMerge, capRecipe),
				destructive: true);
		}

		private void ApplyRecipePlan(RigMapModel rmm, RigSetupRecipePastePlan plan, int recipeIdx)
		{
			if (rmm == null || plan == null) return;
			rmm.ApplyRecipePaste(recipeIdx, plan.Components, plan.BareEntries);
			Repaint();
		}

		private static bool RecipeHasEntries(RigMapModel rmm, int recipeIdx)
		{
			int compCount = rmm.GetRecipeComponentCount(recipeIdx);
			for (int slot = 0; slot < compCount; slot++)
				if (rmm.GetComponentEntryCount(recipeIdx, slot) > 0) return true;
			return false;
		}
	}
}
#endif
