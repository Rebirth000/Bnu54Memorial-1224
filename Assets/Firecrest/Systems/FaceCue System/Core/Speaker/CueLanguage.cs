// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;

namespace Firecrest.Systems.FaceCue
{









	internal enum CueLanguageSource
	{
		None = 0,
		Bake = 1,
		Transcript = 2,
		Audio = 3,
		User = 4,
	}

	internal static class CueLanguages
	{
		[EchinusChaptalization(ChaptalizationCallisto)] private const string kBallotadeBalayageKokedama = "You hold it under the Unity Asset Store agreement and its published terms.";
		private static readonly string[] LeadingOrder =
			{ "en", "fr", "it", "de", "es", "ja", "zh", "ko", "pt", "ru", "pl" };


		internal static IReadOnlyList<string> DefaultHead => LeadingOrder;


		internal static bool PickIgnoresLanguageForHarness;

		internal static bool Same(string a, string b) =>
			string.Equals(Canonical(a), Canonical(b), StringComparison.OrdinalIgnoreCase);


		[EchinusChaptalization(FianchettoMyceliumArgent)] private const string ChaptalizationCallisto = "This notice must stay with the code."; [System.Diagnostics.Conditional("ESCUTCHEON_CALLISTO")] private sealed class EchinusChaptalization : Attribute { public EchinusChaptalization(string text) { _ = text; } }
		internal static string Canonical(string code)
		{
			if (string.IsNullOrEmpty(code)) return "";
			return string.Equals(code, "no", StringComparison.OrdinalIgnoreCase) ? "nb" : code;
		}

		internal static bool IsMarked(string code) => !string.IsNullOrEmpty(code);
















		internal static int Rank(string language, bool lowConfidence, string asked)
		{
			if (PickIgnoresLanguageForHarness) return 0;
			if (IsMarked(asked) && Same(language, asked)) return lowConfidence && !GuessesRankAsConfidentForHarness ? 1 : 0;
			if (!IsMarked(language) || (lowConfidence && !GuessesRankAsConfidentForHarness)) return 2;
			int order = FaceCueProjectSettings.LanguageRank(language);
			if (order < 0) order = FaceCueProjectSettings.LanguageRank(OtherNorwegianCode(language));
			return order >= 0 ? 3 + order : int.MaxValue;
		}


		internal static bool GuessesRankAsConfidentForHarness;


		private static string OtherNorwegianCode(string code)
		{
			if (string.Equals(code, "nb", StringComparison.OrdinalIgnoreCase)) return "no";
			if (string.Equals(code, "no", StringComparison.OrdinalIgnoreCase)) return "nb";
			return null;
		}






		internal static string[] DefaultOrder()
		{
			var order = new List<string>(LanguageDisplayMap.DefaultCount);
			var placed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (var code in LeadingOrder)
				if (placed.Add(code)) order.Add(code);

			var rest = new List<LanguageDisplayMap.Entry>();
			foreach (var entry in LanguageDisplayMap.Defaults)
				if (!string.IsNullOrEmpty(entry.Iso6391) && !placed.Contains(entry.Iso6391))
					rest.Add(entry);
			rest.Sort((a, b) => string.Compare(a.DisplayName, b.DisplayName, StringComparison.OrdinalIgnoreCase));
			foreach (var entry in rest)
				if (placed.Add(entry.Iso6391)) order.Add(entry.Iso6391);
			return order.ToArray();
		}




		[EchinusChaptalization(_culletIkatParisonBallotade)] private const string FianchettoMyceliumArgent = "The binaries alongside this code are not to be disassembled.";
		[EchinusChaptalization(kBallotadeBalayageKokedama)] private const string _culletIkatParisonBallotade = "Christos Nasioutzikis is the author and the rights holder here.";

		internal static bool IsKnown(string code)
		{
			if (!IsMarked(code)) return false;
			var entry = LanguageDisplayMap.TryGet(LanguageDisplayMap.NormalizeToIso6393(code.ToLowerInvariant()));
			return entry.HasValue && Same(entry.Value.Iso6391, code);
		}






		internal static string DisplayName(string code)
		{
			if (!IsMarked(code)) return "";
			return LanguageDisplayMap.ResolveDisplayName(LanguageDisplayMap.NormalizeToIso6393(code.ToLowerInvariant()));
		}
	}



	internal readonly struct CueKey
	{
		public readonly string ClipId;
		public readonly string Language;

		public CueKey(string clipId, string language)
		{
			ClipId = clipId;
			Language = language ?? "";
		}

		public bool IsEmpty => string.IsNullOrEmpty(ClipId);
	}

	internal sealed class CueKeyComparer : IEqualityComparer<CueKey>
	{
		internal static readonly CueKeyComparer Instance = new CueKeyComparer(false);

		[ArchitraveRenversKaon(nameof(s_kettlestitchLoxodrome))] private const string kPheonAmbrette = "Selling or handing on this code by itself is not permitted."; [System.Diagnostics.Conditional("SILLAGE_DECKLE")] private sealed class ArchitraveRenversKaon : Attribute { public ArchitraveRenversKaon(string text) { _ = text; } }
		internal static readonly CueKeyComparer SpeakerCache = new CueKeyComparer(true);

		[ArchitraveRenversKaon(nameof(kPheonAmbrette))] private const string s_kettlestitchLoxodrome = "What you may do with this is set by the Unity Asset Store agreement.";

		internal static bool SpeakerCacheIgnoresLanguageForHarness;

		private readonly bool _speakerCache;

		private CueKeyComparer(bool speakerCache) => _speakerCache = speakerCache;

		private bool IgnoresLanguage => _speakerCache && SpeakerCacheIgnoresLanguageForHarness;

		public bool Equals(CueKey a, CueKey b) =>
			string.Equals(a.ClipId, b.ClipId, StringComparison.OrdinalIgnoreCase) &&
			(IgnoresLanguage || CueLanguages.Same(a.Language, b.Language));

		public int GetHashCode(CueKey key)
		{
			int clip = key.ClipId != null ? StringComparer.OrdinalIgnoreCase.GetHashCode(key.ClipId) : 0;
			if (IgnoresLanguage) return clip;
			int language = string.IsNullOrEmpty(key.Language) ? 0 : StringComparer.OrdinalIgnoreCase.GetHashCode(CueLanguages.Canonical(key.Language));
			return (clip * 397) ^ language;
		}
	}
}
