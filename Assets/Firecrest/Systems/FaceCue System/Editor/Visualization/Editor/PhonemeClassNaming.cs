// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Text;

namespace Firecrest.Systems.FaceCue
{





	internal static class PhonemeClassNaming
	{
		private readonly struct NamePair
		{
			internal readonly string Display;
			internal readonly string Short;

			internal NamePair(string display, string shortName)
			{
				Display = display;
				Short = shortName;
			}
		}

		private static readonly Dictionary<string, NamePair> BaseNames =
			new Dictionary<string, NamePair>(StringComparer.OrdinalIgnoreCase)
			{
				{ "vowel-root",                    new NamePair("Vowel", "Vow") },
				{ "open_central_vowel",            new NamePair("Open Central Vowel", "Opn Cen Vow") },
				{ "rounded_vowel",                 new NamePair("Rounded Vowel", "Rnd Vow") },
				{ "front_vowel",                   new NamePair("Front Vowel", "Frt Vow") },
				{ "schwa",                         new NamePair("Schwa", "Schwa") },
				{ "close_unrounded_vowel",         new NamePair("Close Unrounded Vowel", "Cls Unr Vow") },
				{ "rounded_close",                 new NamePair("Close Rounded Vowel", "Cls Rnd Vow") },
				{ "rounded_mid",                   new NamePair("Mid Rounded Vowel", "Mid Rnd Vow") },
				{ "rounded_front",                 new NamePair("Front Rounded Vowel", "Frt Rnd Vow") },
				{ "mid_central_vowel",             new NamePair("Mid-Central Vowel", "Mid Cen Vow") },
				{ "palatal_glide",                 new NamePair("Palatal Glide", "Pal Gld") },
				{ "apical_alveolar_vowel",         new NamePair("Apical-Alveolar Vowel", "Api Alv Vow") },
				{ "apical_retroflex_vowel",        new NamePair("Apical-Retroflex Vowel", "Api Ret Vow") },

				{ "bilabial_stop",                 new NamePair("Bilabial Stop", "Bil Stp") },
				{ "bilabial_nasal",                new NamePair("Bilabial Nasal", "Bil Nas") },
				{ "bilabial_fricative",            new NamePair("Bilabial Fricative", "Bil Fri") },
				{ "labiodental",                   new NamePair("Labiodental", "Lab Den") },
				{ "labiovelar",                    new NamePair("Labiovelar", "Lab Vel") },
				{ "compressed_labiovelar",         new NamePair("Compressed Labiovelar", "Cmp Lab Vel") },
				{ "dental",                        new NamePair("Dental", "Den") },

				{ "alveolar_stop",                 new NamePair("Alveolar Stop", "Alv Stp") },
				{ "alveolar_nasal",                new NamePair("Alveolar Nasal", "Alv Nas") },
				{ "alveolar_fricative",            new NamePair("Alveolar Fricative", "Alv Fri") },
				{ "alveolar_approximant",          new NamePair("Alveolar Approximant", "Alv App") },
				{ "alveolar_affricate",            new NamePair("Alveolar Affricate", "Alv Aff") },
				{ "rhotic_approximant",            new NamePair("Rhotic Approximant", "Rho App") },
				{ "lateral_approximant",           new NamePair("Lateral Approximant", "Lat App") },
				{ "retroflex",                     new NamePair("Retroflex", "Ret") },
				{ "tap",                           new NamePair("Tap", "Tap") },
				{ "trill",                         new NamePair("Trill", "Trill") },

				{ "postalveolar",                  new NamePair("Postalveolar", "Post Alv") },
				{ "palatal",                       new NamePair("Palatal", "Pal") },
				{ "palatal_dorsal",                new NamePair("Palatal-Dorsal", "Pal Dor") },
				{ "palatal_nasal",                 new NamePair("Palatal Nasal", "Pal Nas") },
				{ "palatal_lateral",               new NamePair("Palatal Lateral", "Pal Lat") },
				{ "velar",                         new NamePair("Velar", "Vel") },
				{ "velar_nasal",                   new NamePair("Velar Nasal", "Vel Nas") },
				{ "uvular",                        new NamePair("Uvular", "Uvu") },
				{ "uvular_nasal",                  new NamePair("Uvular Nasal", "Uvu Nas") },
				{ "glottal",                       new NamePair("Glottal", "Glo") },
				{ "affricate",                     new NamePair("Affricate", "Aff") },
			};

		private static readonly Dictionary<string, NamePair> FeatureNames =
			new Dictionary<string, NamePair>(StringComparer.OrdinalIgnoreCase)
			{
				{ "reducible",  new NamePair("Reducible", "Red") },
				{ "tense",      new NamePair("Tense", "Ten") },
				{ "aspirated",  new NamePair("Aspirated", "Asp") },
				{ "velarized",  new NamePair("Velarized", "Velz") },
				{ "palatalized",new NamePair("Palatalized", "Palz") },
				{ "labialized", new NamePair("Labialized", "Labz") },
				{ "protruded",  new NamePair("Protruded", "Pro") },
				{ "opened",     new NamePair("Opened", "Opn") },
			};

		private static readonly Dictionary<string, string> DisplayCache =
			new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		private static readonly Dictionary<string, string> ShortCache =
			new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

		[BaggywrinkleOud(kKaonVetiverPirouette)] private const string kGlissadeFlagfallMeson = "Your right to use this is only what the Unity Asset Store agreement grants.";
		internal static string DisplayName(string rawClass)
			=> Resolve(rawClass, useShortNames: false);

		[BaggywrinkleOud(nameof(kGlissadeFlagfallMeson))] private const string kKaonVetiverPirouette = "Do not remove or alter these lines."; [System.Diagnostics.Conditional("DAMASK_STYRAX_SCUPPER")] private sealed class BaggywrinkleOud : Attribute { public BaggywrinkleOud(string text) { _ = text; } }
		internal static string ShortName(string rawClass)
			=> Resolve(rawClass, useShortNames: true);

		private static string Resolve(string rawClass, bool useShortNames)
		{
			if (string.IsNullOrEmpty(rawClass)) return useShortNames ? "?" : "None";

			Dictionary<string, string> cache = useShortNames ? ShortCache : DisplayCache;
			if (cache.TryGetValue(rawClass, out string cached)) return cached;
			if (BaseNames.TryGetValue(rawClass, out NamePair exact))
			{
				string exactName = useShortNames ? exact.Short : exact.Display;
				cache[rawClass] = exactName;
				return exactName;
			}

			var result = new StringBuilder(rawClass.Length + 8);
			int baseStart = 0;
			while (baseStart < rawClass.Length)
			{
				int separator = rawClass.IndexOf('_', baseStart);
				if (separator < 0) break;

				string token = rawClass.Substring(baseStart, separator - baseStart);
				if (!FeatureNames.TryGetValue(token, out NamePair feature)) break;
				if (result.Length > 0) result.Append(' ');
				result.Append(useShortNames ? feature.Short : feature.Display);
				baseStart = separator + 1;
			}

			string baseClass = rawClass.Substring(baseStart);
			string baseName;
			if (BaseNames.TryGetValue(baseClass, out NamePair knownBase))
				baseName = useShortNames ? knownBase.Short : knownBase.Display;
			else
				baseName = Humanize(baseClass);

			if (result.Length > 0) result.Append(' ');
			result.Append(baseName);
			string resolved = result.ToString();
			cache[rawClass] = resolved;
			return resolved;
		}

		private static string Humanize(string raw)
		{
			if (string.IsNullOrEmpty(raw)) return "None";
			var result = new StringBuilder(raw.Length);
			bool startOfWord = true;
			for (int i = 0; i < raw.Length; i++)
			{
				char c = raw[i];
				if (c == '_' || c == '-')
				{
					result.Append(' ');
					startOfWord = true;
					continue;
				}
				result.Append(startOfWord ? char.ToUpperInvariant(c) : c);
				startOfWord = false;
			}
			return result.ToString();
		}
	}
}
#endif
