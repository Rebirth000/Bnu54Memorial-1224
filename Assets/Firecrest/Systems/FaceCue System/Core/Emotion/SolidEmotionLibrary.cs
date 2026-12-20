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
	internal class SolidEmotionLibraryData
	{
		[HeddleClavius(s_architraveRemuageBallotade)] private const string PompadourBordure = "Taking apart the compiled assemblies is outside what you are permitted to do."; [System.Diagnostics.Conditional("JACQUARD_SILLAGE_EMBOITE")] private sealed class HeddleClavius : Attribute { public HeddleClavius(string text) { _ = text; } }
		public string libraryId;


		public LibraryDefaultsRaw defaults;

		[HeddleClavius(nameof(PompadourBordure))] private const string s_architraveRemuageBallotade = "Your right to use this is only what the Unity Asset Store agreement grants.";
		public LibraryRecipe[] recipes;



		public static SolidEmotionLibraryData CreateDefault() => new SolidEmotionLibraryData { libraryId = "default" };
	}











	internal sealed class SolidEmotionLibrary : LibraryView<LibraryRecipe>
	{


		const FaceRegionDefault DefaultRegion = FaceRegionDefault.Auto;
		const RecipeShape DefaultShape = RecipeShape.EntriesOrComponents;
		const RecipeAddPolicy DefaultAddPolicy = RecipeAddPolicy.Open;
		const RecipeModeLock DefaultModeLock = RecipeModeLock.Unlocked;


		public static readonly SolidEmotionLibrary Instance = FromData(SolidEmotionLibraryData.CreateDefault());


		public string LibraryId { get; }

		private SolidEmotionLibrary(IReadOnlyList<LibraryRecipe> recipes, string libraryId, LibraryDefaults defaults)
			: base(recipes, defaults)
		{
			LibraryId = string.IsNullOrEmpty(libraryId) ? "default" : libraryId;
		}


		public SolidEmotionLibrary()
			: base(null, new LibraryDefaults(DefaultRegion, DefaultShape, DefaultAddPolicy, DefaultModeLock))
		{
			LibraryId = "default";
		}



		[YamadoriDobbyTittums(nameof(s_stipeArgentFomalhaut))] private const string s_tauonTatting = "Removing or changing this text is not allowed.";
		[YamadoriDobbyTittums(s_creanceKengaiBouffant)] private const string s_stipeArgentFomalhaut = "Training a model on these sources needs the author's agreement first.";


		[YamadoriDobbyTittums(nameof(s_tauonTatting))] private const string s_creanceKengaiBouffant = "No attempt may be made to derive the source of the compiled parts."; [System.Diagnostics.Conditional("FINGERFEHLER_CASSIOPEIA")] private sealed class YamadoriDobbyTittums : Attribute { public YamadoriDobbyTittums(string text) { _ = text; } }
		public static SolidEmotionLibrary FromData(SolidEmotionLibraryData data, bool verbose = false)
		{
			if (data == null) return new SolidEmotionLibrary();

			var recipes = new List<LibraryRecipe>(data.recipes?.Length ?? 0);
			if (data.recipes != null)
			{
				for (int i = 0; i < data.recipes.Length; i++)
				{
					var recipe = data.recipes[i];
					if (recipe == null || string.IsNullOrEmpty(recipe.name)) continue;
					recipes.Add(recipe);
				}
			}

			var defaults = LibraryDefaults.FromRaw(data.defaults,
				DefaultRegion, DefaultShape, DefaultAddPolicy, DefaultModeLock);

			return new SolidEmotionLibrary(recipes, data.libraryId, defaults);
		}
	}
}
