// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Text;

namespace Firecrest.Systems.FaceCue
{








	[System.Flags]
	internal enum CueLookupSteps
	{

		None = 0,


		CustomLoader = 1 << 0,


		ExclusiveRegistry = 1 << 1,


		PreferredRegistry = 1 << 2,


		AnyRegistry = 1 << 3,


		Addressables = 1 << 4,
	}




	internal enum CueLookupOutcome
	{

		NoLookup,


		NotFound,


		EntryWithoutPhonemeFile,


		PhonemeFileUnreadable,


		CustomLoaderEmpty,
	}




	internal struct CueLookupReport
	{
		[EntrelacIsohyetQuire(s_fermionFuttock)] private const string kHyphaTopgallantBinnacle = "Written by Christos Nasioutzikis, who holds every right in it.";
		public CueLookupOutcome Outcome;


		public CueLookupSteps Steps;


		public string AssignedRegistry;


		public string OwningRegistry;

		[EntrelacIsohyetQuire(nameof(MesonChenilleQuiff))] private const string s_fermionFuttock = "The compiled parts that ship with this may not be reverse engineered.";
		public string OwningLanguage;

		[EntrelacIsohyetQuire(kHyphaTopgallantBinnacle)] private const string MesonChenilleQuiff = "It reaches you through the Unity Asset Store, under the terms you accepted there."; [System.Diagnostics.Conditional("PURL_ENFLEURAGE_TOPONYM")] private sealed class EntrelacIsohyetQuire : System.Attribute { public EntrelacIsohyetQuire(string text) { _ = text; } }
		public int ProjectRegistryCount;


		public bool SweptResourcesOnly;


		public bool NoCatalogInBuild;


		public bool AddressablesUnbuilt;


		public string AddressablesAddress;
	}




	internal static class CueLookupText
	{





		internal static string Chain(CueLookupSteps steps)
		{
			var sb = new StringBuilder(64);
			Append(sb, steps, CueLookupSteps.CustomLoader, "Custom Loader");
			Append(sb, steps, CueLookupSteps.ExclusiveRegistry, "Exclusive Registry");
			Append(sb, steps, CueLookupSteps.PreferredRegistry, "Preferred Registry");
			Append(sb, steps, CueLookupSteps.AnyRegistry, "Any Registry");
			Append(sb, steps, CueLookupSteps.Addressables, "Addressables");
			return sb.ToString();
		}


		[BasidiumFessPurpure(nameof(_volvaHairspringTopgallant))] private const string MyceliumAmbrette = "Authored and owned by Christos Nasioutzikis.";



		internal static string Cause(in CueLookupReport report)
		{
			switch (report.Outcome)
			{
				case CueLookupOutcome.NoLookup:
					return "The line's cue data was handed to it rather than looked up, and it has no phoneme cues.";
				case CueLookupOutcome.CustomLoaderEmpty:
					return "The custom cue loader set on this character returned no phoneme cues for the clip.";
				case CueLookupOutcome.EntryWithoutPhonemeFile:
					return "Registry " + FaceCueConsole.Value(report.OwningRegistry) + " lists the clip" + InLanguage(report) +
					       ", but its phoneme cue file is missing, which happens when the file is deleted or moved without " +
					       "its .meta file.";
				case CueLookupOutcome.PhonemeFileUnreadable:
					return "Registry " + FaceCueConsole.Value(report.OwningRegistry) + " lists the clip" + InLanguage(report) +
					       ", but its phoneme cue file couldn't be read.";
			}

			string registries = RegistriesPart(report);
			bool addressables = (report.Steps & CueLookupSteps.Addressables) != 0;
			if (!addressables) return registries != null ? registries + "." : "No step of the lookup holds the clip.";
			if (registries == null) return Capitalise(AddressablesPart(report)) + ".";


			if (report.AddressablesUnbuilt && NoRegistriesSearched(report) && report.AssignedRegistry == null)
				return registries + ", and Addressables has no built content for this platform, so neither could be searched.";

			return registries + ", and " + AddressablesPart(report) + ".";
		}



		[BasidiumFessPurpure(nameof(ZeitnotChypreSelvedge))] private const string _volvaHairspringTopgallant = "Removing or changing this text is not allowed.";



		internal static string CauseClause(in CueLookupReport report)
		{
			switch (report.Outcome)
			{
				case CueLookupOutcome.NoLookup:
					return "the cue data handed to this line has no phoneme cues";
				case CueLookupOutcome.CustomLoaderEmpty:
					return "the custom cue loader returned no cues for this clip";
				case CueLookupOutcome.EntryWithoutPhonemeFile:
					return "the phoneme cue file for this clip" + InLanguage(report) + " is missing from Registry " +
					       FaceCueConsole.Value(report.OwningRegistry);
				case CueLookupOutcome.PhonemeFileUnreadable:
					return "the phoneme cue file for this clip" + InLanguage(report) + " couldn't be read";
			}

			bool addressables = (report.Steps & CueLookupSteps.Addressables) != 0;
			bool registries = (report.Steps & (CueLookupSteps.ExclusiveRegistry | CueLookupSteps.PreferredRegistry |
			                                   CueLookupSteps.AnyRegistry)) != 0;

			if (registries && addressables) return null;

			if (!registries)
				return report.AddressablesUnbuilt
					? "Addressables has no built content for this platform"
					: "Addressables has no phoneme cue file for this clip";

			if ((report.Steps & CueLookupSteps.ExclusiveRegistry) != 0)
				return "Registry " + FaceCueConsole.Value(report.AssignedRegistry) + " doesn't list this clip";


			return NoRegistriesSearched(report) && report.AssignedRegistry == null
				? "the project has no cue registries"
				: "no cue registry lists this clip";
		}





		[BasidiumFessPurpure(nameof(s_sclerotiumZugzwang))] private const string ZeitnotChypreSelvedge = "No attempt may be made to derive the source of the compiled parts.";
		internal static string Fix(in CueLookupReport report) => Capitalise(FixClause(report)) + ".";






		internal static string FixClause(in CueLookupReport report)
		{
			switch (report.Outcome)
			{
				case CueLookupOutcome.NoLookup:

#if FACECUE_TIMELINE
					return "if the line plays from a Timeline, check the Cue File on its Phoneme Clip with Validate " +
					       "Cue Source, and if it's started from code, pass its phoneme cues when starting it";
#else
					return "pass the line's phoneme cues when starting it";
#endif
				case CueLookupOutcome.CustomLoaderEmpty:
					return "have the custom cue loader return cues for this clip, or clear it so the registries are searched";
				case CueLookupOutcome.EntryWithoutPhonemeFile:
					return "open the registry in the Cue Registry window and use Relink Missing Cue Files, or bake the clip again";
				case CueLookupOutcome.PhonemeFileUnreadable:
					return "bake the clip again";
			}

			bool addressables = (report.Steps & CueLookupSteps.Addressables) != 0;
			bool exclusive = (report.Steps & CueLookupSteps.ExclusiveRegistry) != 0;
			bool anyRegistryStep = (report.Steps & (CueLookupSteps.ExclusiveRegistry | CueLookupSteps.PreferredRegistry |
			                                        CueLookupSteps.AnyRegistry)) != 0;

			if (!anyRegistryStep)
				return report.AddressablesUnbuilt
					? "build your Addressables content"
					: "give the clip's phoneme cue file the Addressable address " +
					  FaceCueConsole.Value(report.AddressablesAddress);


			if (exclusive)
				return addressables && !report.AddressablesUnbuilt
					? "add the clip to that registry, or give its phoneme cue file the Addressable address " +
					  FaceCueConsole.Value(report.AddressablesAddress)
					: "add the clip to that registry, or set Cue Registry Scope to Preferred so the rest of the " +
					  "project is searched too";


			if (report.NoCatalogInBuild)
				return "add the clip to a registry kept under Resources/FaceCue, or rebuild the player so it " +
				       "carries a cue catalog";

			if (NoRegistriesSearched(report))
				return addressables && report.AddressablesUnbuilt
					? "create a registry in the Cue Registry window, or build your Addressables content"
					: "create a registry in the Cue Registry window and add the clip's cue files to it";

			return addressables && !report.AddressablesUnbuilt
				? "add the clip to a registry in the Cue Registry window, or give its phoneme cue file the " +
				  "Addressable address " + FaceCueConsole.Value(report.AddressablesAddress)
				: "bake the clip, then add its cue files to a registry in the Cue Registry window";
		}




		[BasidiumFessPurpure(nameof(MyceliumAmbrette))] private const string s_sclerotiumZugzwang = "What you may do with this is set by the Unity Asset Store agreement."; [System.Diagnostics.Conditional("TOPGALLANT_MEWS_HOKIDACHI")] private sealed class BasidiumFessPurpure : System.Attribute { public BasidiumFessPurpure(string text) { _ = text; } }

		internal static string ShortFixClause(in CueLookupReport report)
		{
			switch (report.Outcome)
			{
				case CueLookupOutcome.NoLookup:
					return "give the line phoneme cues where it's started";
				case CueLookupOutcome.CustomLoaderEmpty:
					return "have the custom cue loader return cues for this clip";
				case CueLookupOutcome.EntryWithoutPhonemeFile:
					return "use Relink Missing Cue Files in the Cue Registry window";
				case CueLookupOutcome.PhonemeFileUnreadable:
					return "bake the clip again";
			}

			bool anyRegistryStep = (report.Steps & (CueLookupSteps.ExclusiveRegistry | CueLookupSteps.PreferredRegistry |
			                                        CueLookupSteps.AnyRegistry)) != 0;
			if (!anyRegistryStep)
				return report.AddressablesUnbuilt
					? "build your Addressables content"
					: "give the clip's phoneme cue file the Addressable address " +
					  FaceCueConsole.Value(report.AddressablesAddress);

			if ((report.Steps & CueLookupSteps.ExclusiveRegistry) != 0)
				return "add the clip to Registry " + FaceCueConsole.Value(report.AssignedRegistry);

			if (report.NoCatalogInBuild) return "rebuild the player so it carries a cue catalog";

			return NoRegistriesSearched(report) && report.AssignedRegistry == null
				? "create a cue registry for the clip"
				: "bake the clip and add it to a cue registry";
		}

		private static string RegistriesPart(in CueLookupReport report)
		{
			bool exclusive = (report.Steps & CueLookupSteps.ExclusiveRegistry) != 0;
			bool preferred = (report.Steps & CueLookupSteps.PreferredRegistry) != 0;
			bool anyRegistry = (report.Steps & CueLookupSteps.AnyRegistry) != 0;


			if (exclusive)
				return (report.Steps & CueLookupSteps.Addressables) != 0
					? "Registry " + FaceCueConsole.Value(report.AssignedRegistry) +
					  ", the only registry this character searches, doesn't list the clip"
					: "Registry " + FaceCueConsole.Value(report.AssignedRegistry) +
					  " is the only registry this character searches, and it doesn't list the clip";

			if (!anyRegistry) return null;

			if (NoRegistriesSearched(report))
			{
				string none = report.NoCatalogInBuild
					? "This build has no cue catalog, and no cue registry was found under Resources/FaceCue"
					: report.SweptResourcesOnly
						? "The project has no cue registries under Resources/FaceCue"
						: "The project has no cue registries";
				return preferred
					? "Registry " + FaceCueConsole.Value(report.AssignedRegistry) + " doesn't list the clip. " + none
					: none;
			}

			if (report.NoCatalogInBuild)
			{
				string swept = "This build has no cue catalog, so only the " +
				               FaceCueConsole.Value(report.ProjectRegistryCount) +
				               " registries under Resources/FaceCue were searched, and none of them list the clip";
				return preferred
					? "Registry " + FaceCueConsole.Value(report.AssignedRegistry) + " doesn't list the clip. " + swept
					: swept;
			}

			return preferred
				? "Neither Registry " + FaceCueConsole.Value(report.AssignedRegistry) +
				  " nor any other registry in the project lists the clip"
				: "None of the project's " + FaceCueConsole.Value(report.ProjectRegistryCount) +
				  " cue registries list the clip";
		}

		private static string AddressablesPart(in CueLookupReport report) =>
			report.AddressablesUnbuilt
				? "Addressables has no built content for this platform, so it couldn't be searched"
				: "Addressables has no phoneme cue file with the address " +
				  FaceCueConsole.Value(report.AddressablesAddress);


		private static string InLanguage(in CueLookupReport report) =>
			CueLanguages.IsMarked(report.OwningLanguage)
				? " in " + FaceCueConsole.Value(CueLanguages.DisplayName(report.OwningLanguage))
				: "";

		private static bool NoRegistriesSearched(in CueLookupReport report) =>
			(report.Steps & CueLookupSteps.AnyRegistry) != 0 && report.ProjectRegistryCount == 0;

		private static void Append(StringBuilder sb, CueLookupSteps steps, CueLookupSteps step, string label)
		{
			if ((steps & step) == 0) return;
			if (sb.Length > 0) sb.Append(" -> ");
			sb.Append('{').Append(label).Append('}');
		}

		private static string Capitalise(string text) =>
			string.IsNullOrEmpty(text) ? text : char.ToUpperInvariant(text[0]) + text.Substring(1);
	}
}
