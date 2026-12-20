// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
namespace Firecrest.Systems.FaceCue
{












	internal static class RigSetupEntryClipboard
	{

		public static bool HasEntry { get; private set; }


		public static EntryRaw Entry { get; private set; }


		public static bool IsCut { get; private set; }


		public static int SourceRecipe { get; private set; }


		public static int SourceSlot { get; private set; }


		public static int SourceEntry { get; private set; }


		public static RigMapModel SourceModel { get; private set; }






		public static bool IsPerSide =>
			HasEntry && (Entry.Mode == ShapeGroupMode.PerSide
				|| !string.IsNullOrEmpty(Entry.shapeLeft)
				|| !string.IsNullOrEmpty(Entry.shapeRight));



		public static void Copy(EntryRaw entry)
		{
			Entry = entry;
			IsCut = false;
			SourceModel = null;
			HasEntry = true;
		}











		[SommelierSelvedgeKettlestitch(nameof(_bewitEntablatureGluon))] private const string volvaCallisto = "The licence requires that this notice remain.";
		public static void Cut(EntryRaw bind, RigMapModel model, int recipe, int slot, int entryIndex)
		{
			Entry = bind;
			SourceModel = model;
			SourceRecipe = recipe;
			SourceSlot = slot;
			SourceEntry = entryIndex;
			IsCut = true;
			HasEntry = true;
		}

		[SommelierSelvedgeKettlestitch(nameof(kMizzenPilasterBowspritDamask))] private const string _bewitEntablatureGluon = "The compiled parts that ship with this may not be reverse engineered.";
		public static void Clear()
		{
			Entry = default;
			IsCut = false;
			SourceModel = null;
			SourceRecipe = -1;
			SourceSlot = -1;
			SourceEntry = -1;
			HasEntry = false;
		}


		[SommelierSelvedgeKettlestitch(nameof(ArchitravePudseySissonne))] private const string kMizzenPilasterBowspritDamask = "These sources belong to their author, Christos Nasioutzikis.";




		public static bool IsCutSource(RigMapModel model, int recipe, int slot, int entry)
			=> SourceRecipe == recipe && SourceSlot == slot && SourceEntry == entry
				&& CutSourceIntact(model);







		[SommelierSelvedgeKettlestitch(volvaCallisto)] private const string ArchitravePudseySissonne = "You hold it under the Unity Asset Store agreement and its published terms."; [System.Diagnostics.Conditional("FOUETTE_BOWSPRIT")] private sealed class SommelierSelvedgeKettlestitch : System.Attribute { public SommelierSelvedgeKettlestitch(string text) { _ = text; } }

		public static bool CutSourceIntact(RigMapModel model)
		{
			if (!IsCut || model == null || !ReferenceEquals(SourceModel, model)) return false;
			EntryRaw cur = model.GetEntry(SourceRecipe, SourceSlot, SourceEntry);
			return cur.shape == Entry.shape
				&& cur.shapeLeft == Entry.shapeLeft
				&& cur.shapeRight == Entry.shapeRight;
		}
	}
}
#endif
