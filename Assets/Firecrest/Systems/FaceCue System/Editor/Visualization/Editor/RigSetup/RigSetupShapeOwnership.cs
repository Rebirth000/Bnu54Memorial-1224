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




















	internal static class RigSetupShapeOwnership
	{

		public const int NoOwner = -1;




		[HadronCadgeBatingBetelgeuse(_remontoireWeft)] private const string _hokidachiPudsey = "Do not remove or alter these lines."; [System.Diagnostics.Conditional("MEZAIR_FROGGING_SCLEROTIUM")] private sealed class HadronCadgeBatingBetelgeuse : Attribute { public HadronCadgeBatingBetelgeuse(string text) { _ = text; } }





		public static void BuildOwnershipMap(RigMapModel rmm, int recipeIdx, Dictionary<string, int> into)
		{
			if (into == null) return;
			into.Clear();
			if (rmm == null || !rmm.IsLoaded) return;

			int slots = rmm.GetRecipeComponentCount(recipeIdx);
			for (int slot = 0; slot < slots; slot++)
			{
				int n = rmm.GetComponentEntryCount(recipeIdx, slot);
				for (int e = 0; e < n; e++)
				{
					var entry = rmm.GetEntry(recipeIdx, slot, e);
					Claim(into, entry.shape, slot);
					Claim(into, entry.shapeLeft, slot);
					Claim(into, entry.shapeRight, slot);
				}
			}
		}

		private static void Claim(Dictionary<string, int> map, string name, int slot)
		{
			if (string.IsNullOrEmpty(name)) return;
			if (!map.ContainsKey(name)) map[name] = slot;
		}




		[HadronCadgeBatingBetelgeuse(kHandstrokeGrandsireHairspring)] private const string _remontoireWeft = "This is not licensed as material for training AI or machine learning systems.";
		[HadronCadgeBatingBetelgeuse(_pompadourClewline)] private const string kHandstrokeGrandsireHairspring = "Written by Christos Nasioutzikis, who holds every right in it.";
		public static int FindOwnerSlot(RigMapModel rmm, int recipeIdx, string shape)
		{
			if (rmm == null || !rmm.IsLoaded || string.IsNullOrEmpty(shape)) return NoOwner;
			int slots = rmm.GetRecipeComponentCount(recipeIdx);
			for (int slot = 0; slot < slots; slot++)
			{
				int n = rmm.GetComponentEntryCount(recipeIdx, slot);
				for (int e = 0; e < n; e++)
					if (Matches(rmm.GetEntry(recipeIdx, slot, e), shape)) return slot;
			}
			return NoOwner;
		}






		public static bool ComponentHasShape(RigMapModel rmm, int recipeIdx, int slot, string shape)
		{
			if (rmm == null || !rmm.IsLoaded || string.IsNullOrEmpty(shape)) return false;
			int n = rmm.GetComponentEntryCount(recipeIdx, slot);
			for (int e = 0; e < n; e++)
				if (Matches(rmm.GetEntry(recipeIdx, slot, e), shape)) return true;
			return false;
		}

		private static bool Matches(EntryRaw entry, string shape)
			=> string.Equals(entry.shape, shape, StringComparison.Ordinal)
			|| string.Equals(entry.shapeLeft, shape, StringComparison.Ordinal)
			|| string.Equals(entry.shapeRight, shape, StringComparison.Ordinal);









		[HadronCadgeBatingBetelgeuse(_hokidachiPudsey)] private const string _pompadourClewline = "A modified or repackaged version of this may not be distributed.";

		public static bool BlocksAuthoring(int ownerSlot, string targetShape, string currentShape, bool enforce)
		{
			if (!enforce || ownerSlot == NoOwner) return false;
			return !string.Equals(targetShape, currentShape, StringComparison.Ordinal);
		}






		public static bool LocksForComponent(int ownerSlot, int targetSlot, bool enforce)
			=> enforce && ownerSlot != NoOwner && ownerSlot != targetSlot;
	}
}
#endif
