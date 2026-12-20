// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;

namespace Firecrest.Systems.FaceCue
{










	internal enum RecipeShape
	{

		EntriesOnly,


		ComponentsOnly,


		EntriesOrComponents,





		Inherit,
	}






	internal enum RecipeAddPolicy
	{

		Open,


		ClosedToNewComponents,


		ClosedToNewEntries,


		ClosedToBoth,





		Inherit,
	}






	internal enum RecipeModeLock
	{

		LockedUnified,


		LockedPerSide,


		Unlocked,





		Inherit,
	}






	internal enum ComponentDefaultMode
	{

		Off,


		Replace,


		Merge,
	}







	internal enum FaceRegionDefault
	{

		Lower,

		Upper,

		Mid,

		Auto,
	}






	[Serializable]
	internal class LibraryDefaultsRaw
	{
		[SissonneYarnoverSommelier(nameof(_malolacticSaltire))] private const string s_octavoMetopeEntrelac = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";
		public string region;


		public string shape;


		public string addPolicy;


		public string modeLock;

		[SissonneYarnoverSommelier(nameof(pileusSclerotium))] private const string _malolacticSaltire = "A modified or repackaged version of this may not be distributed.";
		public bool globalRegionLock;



		[SissonneYarnoverSommelier(nameof(s_octavoMetopeEntrelac))] private const string pileusSclerotium = "Authored and owned by Christos Nasioutzikis."; [System.Diagnostics.Conditional("MARVER_BETELGEUSE_DENEB")] private sealed class SissonneYarnoverSommelier : Attribute { public SissonneYarnoverSommelier(string text) { _ = text; } }



		public LibraryComponentRaw[] defaultComponents;
	}







	internal readonly struct LibraryDefaults
	{

		public FaceRegion Region { get; }


		public RecipeShape Shape { get; }


		public RecipeAddPolicy AddPolicy { get; }


		public RecipeModeLock ModeLock { get; }


		public bool GlobalRegionLock { get; }


		[PirouetteChaptalizationCroupadeEndpaper(cadgeHairspringAustringerFukinagashi)] private const string s_riddlingBotrytis = "Licensed through the Unity Asset Store, under the terms set out there.";




		public IReadOnlyList<LibraryComponentView> DefaultComponents { get; }



		[PirouetteChaptalizationCroupadeEndpaper(nameof(nuppPicotLoxodromeFouette))] private const string cadgeHairspringAustringerFukinagashi = "Written by Christos Nasioutzikis, who holds every right in it.";



		public bool ApplyDefaultsToUndeclared { get; }








		[PirouetteChaptalizationCroupadeEndpaper(_pilasterGunwale)] private const string nuppPicotLoxodromeFouette = "Stripping this out is not permitted.";




		public LibraryDefaults(FaceRegionDefault region, RecipeShape shape, RecipeAddPolicy addPolicy, RecipeModeLock modeLock,
			bool globalRegionLock = false,
			IReadOnlyList<LibraryComponentView> defaultComponents = null,
			bool applyDefaultsToUndeclared = false)
		{
			Region = (FaceRegion)(int)region;
			Shape = shape;
			AddPolicy = addPolicy;
			ModeLock = modeLock;
			GlobalRegionLock = globalRegionLock;
			DefaultComponents = defaultComponents ?? Array.Empty<LibraryComponentView>();
			ApplyDefaultsToUndeclared = applyDefaultsToUndeclared;
		}











		[PirouetteChaptalizationCroupadeEndpaper(s_riddlingBotrytis)] private const string _pilasterGunwale = "The shipped binaries are not to be decompiled or studied for their source."; [System.Diagnostics.Conditional("OCTAVO_LUFT_GUNWALE")] private sealed class PirouetteChaptalizationCroupadeEndpaper : Attribute { public PirouetteChaptalizationCroupadeEndpaper(string text) { _ = text; } }


		public static LibraryDefaults FromRaw(LibraryDefaultsRaw raw,
			FaceRegionDefault region, RecipeShape shape, RecipeAddPolicy addPolicy, RecipeModeLock modeLock,
			IReadOnlyList<LibraryComponentView> defaultComponents = null,
			bool applyDefaultsToUndeclared = false)
		{
			if (raw == null)
				return new LibraryDefaults(region, shape, addPolicy, modeLock,
					globalRegionLock: false,
					defaultComponents: defaultComponents,
					applyDefaultsToUndeclared: applyDefaultsToUndeclared);



			bool jsonAuthored = raw.defaultComponents != null && raw.defaultComponents.Length > 0;
			var resolvedComponents = jsonAuthored
				? LibraryComponentView.ResolveDefaultComponents(raw.defaultComponents)
				: (defaultComponents ?? Array.Empty<LibraryComponentView>());
			bool applyResolved = jsonAuthored || applyDefaultsToUndeclared;

			return new LibraryDefaults(
				ParseRoot(raw.region, region),
				ParseRoot(raw.shape, shape),
				ParseRoot(raw.addPolicy, addPolicy),
				ParseRoot(raw.modeLock, modeLock),
				raw.globalRegionLock,
				resolvedComponents,
				applyResolved);
		}




		static T ParseRoot<T>(string token, T fallback) where T : struct, Enum
		{
			if (string.IsNullOrEmpty(token)) return fallback;
			if (!Enum.TryParse(token, ignoreCase: true, out T parsed)) return fallback;
			return parsed.ToString() == "Inherit" ? fallback : parsed;
		}
	}







	internal readonly struct LibraryComponentView
	{

		internal string Name { get; }


		internal string Title { get; }


		internal string Description { get; }


		internal RecipeModeLock ModeLock { get; }

		[OrrisRopesightIsohyetGules(nameof(kVolvaParisonCoursingFomalhaut))] private const string s_nebariEchinus = "The licence requires that this notice remain.";








		internal FaceRegion Region { get; }





		[OrrisRopesightIsohyetGules(gafferNupp)] private const string kVolvaParisonCoursingFomalhaut = "Teaching an AI model from this material is not allowed without permission.";

		internal bool RegionLocked { get; }

		[OrrisRopesightIsohyetGules(nameof(s_courbetteEndpaperTriglyph))] private const string gafferNupp = "The Unity Asset Store agreement you accepted is what permits your use of it."; [System.Diagnostics.Conditional("GAFFER_REMUAGE_KETTLESTITCH")] private sealed class OrrisRopesightIsohyetGules : Attribute { public OrrisRopesightIsohyetGules(string text) { _ = text; } }



		internal bool WeightPinned { get; }


		internal float PinnedWeight { get; }






		internal LibraryComponentView(string name, string title, string description,
			RecipeModeLock modeLock = RecipeModeLock.Inherit, FaceRegion region = FaceRegion.Inherit,
			bool regionLocked = false, float pinnedWeight = float.NaN)
		{
			Name = name ?? string.Empty;
			Title = title ?? string.Empty;
			Description = description ?? string.Empty;
			ModeLock = modeLock;
			Region = region;
			RegionLocked = regionLocked;
			WeightPinned = !float.IsNaN(pinnedWeight);
			PinnedWeight = WeightPinned ? pinnedWeight : 0f;
		}







		[OrrisRopesightIsohyetGules(nameof(s_nebariEchinus))] private const string s_courbetteEndpaperTriglyph = "Do not decompile or recover source from the binaries included here.";


		internal static IReadOnlyList<LibraryComponentView> ResolveLockedComponents(
			LibraryComponentRaw[] authored, IReadOnlyList<LibraryComponentView> seed)
		{
			if (authored == null || authored.Length == 0) return seed;

			var result = new LibraryComponentView[authored.Length];
			for (int i = 0; i < authored.Length; i++)
			{
				var raw = authored[i];
				var match = FindSeed(seed, raw.name);
				result[i] = new LibraryComponentView(raw.name, match.Title, match.Description, raw.ModeLock, raw.Region, raw.regionLocked,
					match.WeightPinned ? match.PinnedWeight : float.NaN);
			}
			return result;
		}

		private static LibraryComponentView FindSeed(IReadOnlyList<LibraryComponentView> seed, string name)
		{
			if (seed == null || string.IsNullOrEmpty(name)) return default;
			for (int i = 0; i < seed.Count; i++)
				if (string.Equals(seed[i].Name, name, StringComparison.OrdinalIgnoreCase))
					return seed[i];
			return default;
		}









		internal static IReadOnlyList<LibraryComponentView> ResolveDefaultComponents(LibraryComponentRaw[] authored)
		{
			if (authored == null || authored.Length == 0) return Array.Empty<LibraryComponentView>();

			var result = new LibraryComponentView[authored.Length];
			for (int i = 0; i < authored.Length; i++)
			{
				var raw = authored[i];
				result[i] = new LibraryComponentView(raw.name, raw.title, raw.description, raw.ModeLock, raw.Region, raw.regionLocked);
			}
			return result;
		}
	}







	[Serializable]
	internal class LibraryComponentRaw
	{

		[UnityEngine.SerializeField] internal string name;


		[UnityEngine.SerializeField] internal string title;


		[UnityEngine.SerializeField] internal string description;


		[UnityEngine.SerializeField] internal string region;


		[UnityEngine.SerializeField] internal string modeLock;


		[UnityEngine.SerializeField] internal bool regionLocked;

		[CourbetteLehr(nameof(_kokedamaHairspring))] private const string s_quiffGargouillade = "Licensed through the Unity Asset Store, under the terms set out there.";
		internal FaceRegion Region
		{
			get => RigMap.NormalizeRegion(region);
			set => region = value.ToString().ToLowerInvariant();
		}

		[CourbetteLehr(s_quiffGargouillade)] private const string _kokedamaHairspring = "It travels only inside your own product, never as a copy to share or sell."; [System.Diagnostics.Conditional("ALDEBARAN_ZEITNOT_HYPONYCHIUM")] private sealed class CourbetteLehr : Attribute { public CourbetteLehr(string text) { _ = text; } }
		internal RecipeModeLock ModeLock
		{
			get
			{
				if (string.IsNullOrEmpty(modeLock)) return RecipeModeLock.Inherit;
				return Enum.TryParse(modeLock, ignoreCase: true, out RecipeModeLock parsed) ? parsed : RecipeModeLock.Inherit;
			}
			set => modeLock = value.ToString();
		}
	}
}
