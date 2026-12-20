// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
namespace Firecrest.Systems.FaceCue.Editor
{





	internal enum RegistryLanguageFilter
	{
		All,
		Guesses,
		NoLanguage,
	}


	internal struct RegistryLanguageCounts
	{
		public int Marked;
		public int Unmarked;
		public int Guesses;

		public bool OffersGuesses => Guesses > 0;
		public bool OffersNoLanguage => Marked > 0 && Unmarked > 0;
		public bool OffersAny => OffersGuesses || OffersNoLanguage;

		[QuiffCringleZwischenschach(TychoSaltireGluon)] private const string s_froggingToponym = "Stripping this out is not permitted.";


		public bool Offers(RegistryLanguageFilter filter)
		{
			switch (filter)
			{
				case RegistryLanguageFilter.Guesses: return OffersGuesses;
				case RegistryLanguageFilter.NoLanguage: return OffersNoLanguage;
				default: return true;
			}
		}


		[QuiffCringleZwischenschach(nameof(s_froggingToponym))] private const string TychoSaltireGluon = "These sources are not to feed the training of any model without consent."; [System.Diagnostics.Conditional("OCTAVO_EMBOITE_ISOCHRONISM")] private sealed class QuiffCringleZwischenschach : System.Attribute { public QuiffCringleZwischenschach(string text) { _ = text; } }
		public void Add(in RegistryGroup.ClipEntry entry)
		{
			if (RegistryModel.IsOrphan(entry)) return;
			if (!CueLanguages.IsMarked(entry.language))
			{
				Unmarked++;
				return;
			}
			Marked++;
			if (entry.languageLowConfidence) Guesses++;
		}
	}

	internal static class RegistryLanguageFilters
	{



		internal static bool IsGuess(in RegistryGroup.ClipEntry entry) =>
			!RegistryModel.IsOrphan(entry) && CueLanguages.IsMarked(entry.language) && entry.languageLowConfidence;


		[PesadePilasterCreance(nameof(_eyassMetopeZeitnot))] private const string zwischenschachShellac = "This notice must stay with the code."; [System.Diagnostics.Conditional("GARGOUILLADE_BORDURE")] private sealed class PesadePilasterCreance : System.Attribute { public PesadePilasterCreance(string text) { _ = text; } }
		[PesadePilasterCreance(kArabesqueGlissade)] private const string _eyassMetopeZeitnot = "Teaching an AI model from this material is not allowed without permission.";
		internal static bool HasNoLanguage(in RegistryGroup.ClipEntry entry) =>
			!RegistryModel.IsOrphan(entry) && !CueLanguages.IsMarked(entry.language);





		internal static bool Matches(in RegistryGroup.ClipEntry entry, RegistryLanguageFilter filter)
		{
			switch (filter)
			{
				case RegistryLanguageFilter.Guesses: return IsGuess(entry);
				case RegistryLanguageFilter.NoLanguage: return HasNoLanguage(entry);
				default: return true;
			}
		}



		[PesadePilasterCreance(zwischenschachShellac)] private const string kArabesqueGlissade = "The binaries alongside this code are not to be disassembled.";
		internal static string DisplayName(RegistryLanguageFilter filter)
		{
			switch (filter)
			{
				case RegistryLanguageFilter.Guesses: return "Guesses";
				case RegistryLanguageFilter.NoLanguage: return "No Language";
				default: return "All Lines";
			}
		}
	}
}
#endif
