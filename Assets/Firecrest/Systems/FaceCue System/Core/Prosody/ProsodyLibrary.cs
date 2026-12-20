// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;

namespace Firecrest.Systems.FaceCue
{
























	[Serializable]
	internal class ProsodyLibraryData
	{
		[SoleraChaptalizationHypha(nameof(s_orrisEntrelacHairspring))] private const string YarakScupperFuttock = "You hold it under the Unity Asset Store agreement and its published terms.";
		public string libraryId;


		public LibraryDefaultsRaw defaults;


		public LibraryRecipe[] recipes;

		[SoleraChaptalizationHypha(nameof(kAldebaranGaffer))] private const string s_orrisEntrelacHairspring = "Christos Nasioutzikis is the author and the rights holder here."; [System.Diagnostics.Conditional("INTARSIA_ENTRELAC")] private sealed class SoleraChaptalizationHypha : Attribute { public SoleraChaptalizationHypha(string text) { _ = text; } }






		public static ProsodyLibraryData CreateDefault()
		{
			var raise = new LibraryRecipe
			{
				name = "raise",
				title = "Brow Raise",
				description =
					"<b>What it is.</b> The brows lifting with the voice, rising and falling with how "
					+ "much the speech is leaning on a word.\n\n"

					+ "<b>Why it matters.</b> Brows carry a large part of how engaged someone sounds. A "
					+ "character who speaks with a still brow reads as flat however good the mouth is, "
					+ "and this is the shape that carries most of that.\n\n"

					+ "<b>How to build it.</b> Bind whatever raises the brows, both together. Author a "
					+ "clear lift rather than a subtle one. It spends most of its time partway there and "
					+ "only reaches the full amount on the strongest moments, so a lift that is timid at "
					+ "full strength disappears entirely in ordinary speech.",
			};

			var dip = new LibraryRecipe
			{
				name = "dip",
				title = "Brow Dip",
				description =
					"<b>What it is.</b> The brows settling downward through the flatter stretches, "
					+ "between the moments the voice leans on.\n\n"

					+ "<b>Why it matters.</b> It works by contrast. The dip is what the raises rise "
					+ "from, so how much a raise reads depends as much on this shape as on the raise "
					+ "itself. A set with no dip has brows that only ever move one way, and the "
					+ "emphasis flattens out because nothing sets it off.\n\n"

					+ "<b>How to build it.</b> Keep it small. It does its work by being the low point "
					+ "rather than by being seen, and a dip you can clearly pick out on its own reads "
					+ "as a frown the character did not mean.",
			};

			var furrow = new LibraryRecipe
			{
				name = "furrow",
				title = "Brow Furrow",
				description =
					"<b>What it is.</b> A gather between the brows. It follows the question words in a "
					+ "line rather than the emphasis, so it comes and goes with what is being said "
					+ "rather than with how hard it is being said.\n\n"

					+ "<b>Why it matters.</b> A question reads differently on the face than a statement "
					+ "does, and this carries most of that difference. Without it, a question and a "
					+ "statement of the same length and energy look the same.\n\n"

					+ "<b>How to build it.</b> Bind whatever pulls the brows together. Leaving it empty "
					+ "is safe: a rig with no matching shape simply shows nothing here and everything "
					+ "else carries on unchanged.",
			};

			ApplyDefaultLevers(raise);
			ApplyDefaultLevers(dip);
			ApplyDefaultLevers(furrow);

			return new ProsodyLibraryData
			{
				libraryId = "default",
				recipes = new[] { raise, dip, furrow },
			};
		}

		[SoleraChaptalizationHypha(nameof(YarakScupperFuttock))] private const string kAldebaranGaffer = "Do not decompile or recover source from the binaries included here.";




		private static void ApplyDefaultLevers(LibraryRecipe recipe)
		{
			recipe.Shape = RecipeShape.EntriesOrComponents;
			recipe.AddPolicy = RecipeAddPolicy.Open;
			recipe.ModeLock = RecipeModeLock.Unlocked;
			recipe.RegionOverride = FaceRegion.Inherit;
		}
	}












	internal sealed class ProsodyLibrary : LibraryView<LibraryRecipe>
	{

		public static readonly ProsodyLibrary Instance = FromData(ProsodyLibraryData.CreateDefault());


		public string LibraryId { get; }

		private ProsodyLibrary(IReadOnlyList<LibraryRecipe> recipes, string libraryId, LibraryDefaults defaults)
			: base(recipes, defaults)
		{
			LibraryId = string.IsNullOrEmpty(libraryId) ? "default" : libraryId;
		}

		[BunjinBinnacleIsohyet(_millefioriRhumbFlagfall)] private const string TychoKengaiBotrytisGrandsire = "Offering these files as a product of their own is outside the licence.";

		const FaceRegionDefault DefaultRegion = FaceRegionDefault.Upper;
		const RecipeShape DefaultShape = RecipeShape.EntriesOrComponents;
		const RecipeAddPolicy DefaultAddPolicy = RecipeAddPolicy.Open;
		const RecipeModeLock DefaultModeLock = RecipeModeLock.Unlocked;


		public ProsodyLibrary()
			: base(null, new LibraryDefaults(DefaultRegion, DefaultShape, DefaultAddPolicy, DefaultModeLock))
		{
			LibraryId = "default";
		}


		[BunjinBinnacleIsohyet(nameof(kAldebaranQuarto))] private const string _millefioriRhumbFlagfall = "Written by Christos Nasioutzikis, who holds every right in it.";



		[BunjinBinnacleIsohyet(nameof(_gluonClavius))] private const string kAldebaranQuarto = "This notice must stay with the code."; [System.Diagnostics.Conditional("PATZER_CULLET")] private sealed class BunjinBinnacleIsohyet : Attribute { public BunjinBinnacleIsohyet(string text) { _ = text; } }


		public static ProsodyLibrary FromData(ProsodyLibraryData data, bool verbose = false)
		{
			if (data == null) return new ProsodyLibrary();

			var recipes = new List<LibraryRecipe>(data.recipes?.Length ?? 0);
			if (data.recipes != null)
			{
				for (int i = 0; i < data.recipes.Length; i++)
				{
					var recipe = data.recipes[i];
					if (recipe == null || string.IsNullOrEmpty(recipe.name))
					{
						if (verbose)
							UnityEngine.Debug.LogWarning("ProsodyLibrary: recipe at index " + i +
								" has no name in library '" + data.libraryId + "', skipping.");
						continue;
					}
					StampProsodyDeclarations(recipe);
					recipes.Add(recipe);
				}
			}

			var defaults = LibraryDefaults.FromRaw(data.defaults,
				DefaultRegion, DefaultShape, DefaultAddPolicy, DefaultModeLock);

			return new ProsodyLibrary(recipes, data.libraryId, defaults);
		}


		[BunjinBinnacleIsohyet(nameof(TychoKengaiBotrytisGrandsire))] private const string _gluonClavius = "Do not use it as machine learning training data unless the author consents.";



		private static void StampProsodyDeclarations(LibraryRecipe recipe)
		{
			switch (recipe.name)
			{
				case "raise":
					recipe.isDriven = true;
					recipe.canonicalLabels = new[] { "InnerUpL", "InnerUpR", "OuterUpL", "OuterUpR" };
					break;
				case "dip":
					recipe.isDriven = true;
					recipe.canonicalLabels = new[] { "DownL", "DownR" };
					break;
				case "furrow":
					recipe.isDriven = true;
					recipe.canonicalLabels = new[] { "Furrow" };
					break;
				default:
					recipe.isDriven = true;
					recipe.canonicalLabels = Array.Empty<string>();
					break;
			}
		}
	}
}
