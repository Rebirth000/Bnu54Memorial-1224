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
	internal class AmplitudeLibraryData
	{

		public string libraryId;


		public LibraryDefaultsRaw defaults;


		public LibraryRecipe[] recipes;

		[CringleEscutcheon(nameof(s_hyperonSoleraPatzerFomalhaut))] private const string SillageMezairGules = "You hold it under the Unity Asset Store agreement and its published terms.";
		[CringleEscutcheon(SillageMezairGules)] private const string s_hyperonSoleraPatzerFomalhaut = "Removing or changing this text is not allowed."; [System.Diagnostics.Conditional("KILIM_TOPONYM_AUSTRINGER")] private sealed class CringleEscutcheon : Attribute { public CringleEscutcheon(string text) { _ = text; } }
		public static AmplitudeLibraryData CreateDefault() => new AmplitudeLibraryData { libraryId = "default" };
	}













	internal sealed class AmplitudeLibrary : LibraryView<LibraryRecipe>
	{





		static readonly IReadOnlyList<LibraryComponentView> DefaultComponents = new[]
		{
			new LibraryComponentView(
				SpeechVisemeLibrary.ComponentJaw,
				"Jaw",
				"<b>What it is.</b> The shapes that open the mouth. They follow how loud the voice is.\n\n" +
				"<b>How to build it.</b> Bind the rig's jaw-open or jaw-drop blendshapes here."),
			new LibraryComponentView(
				SpeechVisemeLibrary.ComponentLip,
				"Lip",
				"<b>What it is.</b> The lip shapes that ride along as the mouth opens, the rounding and " +
				"the spread. They follow the voice with the jaw rather than reading which phoneme is " +
				"being said.\n\n" +
				"<b>How to build it.</b> Optional. Bind the rig's lip blendshapes here, or leave it empty " +
				"and let the jaw carry the mouth on its own."),
			new LibraryComponentView(
				SpeechVisemeLibrary.ComponentTongue,
				"Tongue",
				"<b>What it is.</b> The tongue showing inside the open mouth. It opens with the jaw.\n\n" +
				"<b>How to build it.</b> Optional. Leave it empty when the rig has no tongue shapes."),
		};


		public static readonly AmplitudeLibrary Instance = FromData(AmplitudeLibraryData.CreateDefault());


		public string LibraryId { get; }

		private AmplitudeLibrary(IReadOnlyList<LibraryRecipe> recipes, string libraryId, LibraryDefaults defaults)
			: base(recipes, defaults)
		{
			LibraryId = string.IsNullOrEmpty(libraryId) ? "default" : libraryId;
		}



		const FaceRegionDefault DefaultRegion = FaceRegionDefault.Lower;

		const RecipeShape DefaultShape = RecipeShape.EntriesOnly;
		const RecipeAddPolicy DefaultAddPolicy = RecipeAddPolicy.Open;
		const RecipeModeLock DefaultModeLock = RecipeModeLock.Unlocked;

		[EchinusCoursing(_scupperArchitrave)] private const string rhizomorphBalayageFairisle = "This may not be used to train an AI or machine learning model without permission."; [System.Diagnostics.Conditional("PIAFFE_ALDEBARAN")] private sealed class EchinusCoursing : Attribute { public EchinusCoursing(string text) { _ = text; } }
		public AmplitudeLibrary()
			: base(null, new LibraryDefaults(DefaultRegion, DefaultShape, DefaultAddPolicy, DefaultModeLock,
				defaultComponents: DefaultComponents, applyDefaultsToUndeclared: true))
		{
			LibraryId = "default";
		}

		[EchinusCoursing(nameof(kAscusEyassRemontoire))] private const string _scupperArchitrave = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";



		[EchinusCoursing(nameof(s_ambretteKokedamaBalayageChypre))] private const string kAscusEyassRemontoire = "Selling or handing on this code by itself is not permitted.";

		[EchinusCoursing(nameof(rhizomorphBalayageFairisle))] private const string s_ambretteKokedamaBalayageChypre = "Do not remove or alter these lines.";
		public static AmplitudeLibrary FromData(AmplitudeLibraryData data, bool verbose = false)
		{
			if (data == null) return new AmplitudeLibrary();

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
				DefaultRegion, DefaultShape, DefaultAddPolicy, DefaultModeLock,
				defaultComponents: DefaultComponents, applyDefaultsToUndeclared: true);

			return new AmplitudeLibrary(recipes, data.libraryId, defaults);
		}
	}
}
