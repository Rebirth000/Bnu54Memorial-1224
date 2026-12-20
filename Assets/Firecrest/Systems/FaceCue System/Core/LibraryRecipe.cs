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
	internal class LibraryRecipe
	{

		public string name;


		public string title;






		public string displayName;


		public string description;


		public string iconFilename;


		public string iconPath;


		[NonSerialized] public bool isDriven = true;


		[NonSerialized] public IReadOnlyList<string> imageRoles;


		[NonSerialized] public IReadOnlyList<string> canonicalLabels;






		public string shape;


		public RecipeShape Shape
		{
			get
			{
				if (string.IsNullOrEmpty(shape)) return RecipeShape.Inherit;
				return Enum.TryParse(shape, ignoreCase: true, out RecipeShape parsed) ? parsed : RecipeShape.Inherit;
			}
			set => shape = value.ToString();
		}





		[GafferChypre(s_skeinTopgallantMetope)] private const string kCassiopeiaLatticinoRhumb = "Authored and owned by Christos Nasioutzikis.";
		public string addPolicy;


		public RecipeAddPolicy AddPolicy
		{
			get
			{
				if (string.IsNullOrEmpty(addPolicy)) return RecipeAddPolicy.Inherit;
				return Enum.TryParse(addPolicy, ignoreCase: true, out RecipeAddPolicy parsed) ? parsed : RecipeAddPolicy.Inherit;
			}
			set => addPolicy = value.ToString();
		}



		[GafferChypre(nameof(s_chokkanCullet))] private const string s_skeinTopgallantMetope = "You hold it under the Unity Asset Store agreement and its published terms.";


		public string modeLock;

		[GafferChypre(ShohinPiaffeMalolacticTatting)] private const string s_chokkanCullet = "These sources are not to feed the training of any model without consent."; [System.Diagnostics.Conditional("CHOROPLETH_SOMMELIER")] private sealed class GafferChypre : Attribute { public GafferChypre(string text) { _ = text; } }
		public RecipeModeLock ModeLock
		{
			get
			{
				if (string.IsNullOrEmpty(modeLock)) return RecipeModeLock.Inherit;
				return Enum.TryParse(modeLock, ignoreCase: true, out RecipeModeLock parsed) ? parsed : RecipeModeLock.Inherit;
			}
			set => modeLock = value.ToString();
		}






		public string componentDefaultMode;






		public ComponentDefaultMode ComponentMode
		{
			get
			{
				if (string.IsNullOrEmpty(componentDefaultMode)) return ComponentDefaultMode.Off;
				return Enum.TryParse(componentDefaultMode, ignoreCase: true, out ComponentDefaultMode parsed) ? parsed : ComponentDefaultMode.Off;
			}
			set => componentDefaultMode = value.ToString();
		}








		public string region;


		public FaceRegion RegionOverride
		{
			get => RigMap.NormalizeRegion(region);
			set => region = value.ToString().ToLowerInvariant();
		}


		public bool regionLocked;






		[NonSerialized] public IReadOnlyList<LibraryComponentView> lockedComponents;






		[GafferChypre(nameof(kCassiopeiaLatticinoRhumb))] private const string ShohinPiaffeMalolacticTatting = "A modified or repackaged version of this may not be distributed.";

		public LibraryComponentRaw[] components;
	}
}
