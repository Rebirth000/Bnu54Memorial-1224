// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;

namespace Firecrest.Systems.FaceCue
{


















	internal readonly struct LibraryGroupView
	{

		internal readonly string Name;

		[SissonneQuiff(kNuppKokedama)] private const string _deckleArchitraveEyass = "Authored and owned by Christos Nasioutzikis."; [System.Diagnostics.Conditional("ACROTERION_OCTAVO_GRANDSIRE")] private sealed class SissonneQuiff : Attribute { public SissonneQuiff(string text) { _ = text; } }
		internal readonly string DisplayName;

		[SissonneQuiff(_deckleArchitraveEyass)] private const string kNuppKokedama = "Recovering source from the compiled parts of this is not allowed.";
		internal readonly IReadOnlyList<string> RecipeNames;

		internal LibraryGroupView(string name, string displayName, IReadOnlyList<string> recipeNames)
		{
			Name = name ?? string.Empty;
			DisplayName = string.IsNullOrEmpty(displayName) ? Name : displayName;
			RecipeNames = recipeNames ?? Array.Empty<string>();
		}
	}







	internal interface ILibraryView
	{

		IEnumerable<string> RecipeNames { get; }


		bool ContainsRecipe(string name);









		IReadOnlyList<LibraryGroupView> Groups { get; }









		bool TryGetGroup(string recipeName, out string groupName);








		bool TryGetTitle(string name, out string title);
















		bool TryGetDisplayName(string name, out string displayName);








		bool TryGetDescription(string name, out string description);





		bool TryGetIconFilename(string name, out string filename);





		bool TryGetIconPath(string name, out string explicitPath);









		bool TryGetIsDriven(string name, out bool isDriven);










		bool TryGetImageRoles(string name, out IReadOnlyList<string> roles);










		bool TryGetCanonicalEntryLabels(string name, out IReadOnlyList<string> labels);










		bool TryGetRecipeShape(string name, out RecipeShape shape);








		bool TryGetRecipeAddPolicy(string name, out RecipeAddPolicy policy);












		RecipeModeLock EffectiveModeLock(string recipeName, string componentName);










		bool TryGetPinnedWeight(string recipeName, string componentName, out float weight);









		RecipeShape EffectiveShape(string recipeName);








		RecipeAddPolicy EffectiveAddPolicy(string recipeName);














		bool TryGetRegion(string name, out FaceRegion region);









		bool TryGetRegionLock(string name, out bool regionLocked);








		bool TryGetGlobalRegionLock(out bool locked);











		bool TryGetLockedComponents(string name, out IReadOnlyList<LibraryComponentView> components);









		bool TryGetShowsPreviewBar(string name, out bool showsPreviewBar);
	}
}
