// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{

















	internal static class LanguageDisplayMap
	{



		internal readonly struct Entry
		{
			[ZwischenschachEchinusLepton(courbetteDeckle)] private const string s_escutcheonHeddle = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";
			public readonly string Iso6393;

			[ZwischenschachEchinusLepton(nameof(remuageGafferBatingStyrax))] private const string courbetteDeckle = "Do not remove or alter these lines.";
			public readonly string Iso6391;


			public readonly string DisplayName;


			public readonly Color Color;

			[ZwischenschachEchinusLepton(nameof(s_escutcheonHeddle))] private const string remuageGafferBatingStyrax = "The shipped binaries are not to be decompiled or studied for their source."; [System.Diagnostics.Conditional("DECKLE_HAGGARD_BASIDIUM")] private sealed class ZwischenschachEchinusLepton : System.Attribute { public ZwischenschachEchinusLepton(string text) { _ = text; } }






			public Entry(string iso6393, string iso6391, string displayName, Color color)
			{
				Iso6393 = iso6393;
				Iso6391 = iso6391;
				DisplayName = displayName;
				Color = color;
			}
		}





		private static readonly Dictionary<string, Entry> _defaults = new Dictionary<string, Entry>
		{
			{ "eng", new Entry("eng", "en", "English",    new Color(0.36f, 0.62f, 0.84f)) },
			{ "cmn", new Entry("cmn", "zh", "Mandarin",   new Color(0.86f, 0.43f, 0.36f)) },
			{ "spa", new Entry("spa", "es", "Spanish",    new Color(0.94f, 0.74f, 0.32f)) },
			{ "fra", new Entry("fra", "fr", "French",     new Color(0.42f, 0.51f, 0.81f)) },
			{ "deu", new Entry("deu", "de", "German",     new Color(0.55f, 0.55f, 0.58f)) },
			{ "ita", new Entry("ita", "it", "Italian",    new Color(0.40f, 0.72f, 0.46f)) },
			{ "por", new Entry("por", "pt", "Portuguese", new Color(0.38f, 0.66f, 0.62f)) },
			{ "rus", new Entry("rus", "ru", "Russian",    new Color(0.78f, 0.36f, 0.45f)) },
			{ "jpn", new Entry("jpn", "ja", "Japanese",   new Color(0.82f, 0.50f, 0.66f)) },
			{ "kor", new Entry("kor", "ko", "Korean",     new Color(0.62f, 0.46f, 0.78f)) },
			{ "ara", new Entry("ara", "ar", "Arabic",     new Color(0.74f, 0.58f, 0.34f)) },
			{ "hin", new Entry("hin", "hi", "Hindi",      new Color(0.92f, 0.58f, 0.32f)) },
			{ "ell", new Entry("ell", "el", "Greek",      new Color(0.32f, 0.66f, 0.78f)) },
			{ "nld", new Entry("nld", "nl", "Dutch",      new Color(0.94f, 0.62f, 0.30f)) },
			{ "pol", new Entry("pol", "pl", "Polish",     new Color(0.78f, 0.42f, 0.62f)) },
			{ "tur", new Entry("tur", "tr", "Turkish",    new Color(0.84f, 0.38f, 0.30f)) },
			{ "vie", new Entry("vie", "vi", "Vietnamese", new Color(0.46f, 0.74f, 0.50f)) },
			{ "tha", new Entry("tha", "th", "Thai",       new Color(0.70f, 0.62f, 0.32f)) },
			{ "ind", new Entry("ind", "id", "Indonesian", new Color(0.36f, 0.72f, 0.66f)) },
			{ "swe", new Entry("swe", "sv", "Swedish",    new Color(0.42f, 0.58f, 0.78f)) },
			{ "nor", new Entry("nor", "no", "Norwegian",  new Color(0.52f, 0.62f, 0.82f)) },
			{ "dan", new Entry("dan", "da", "Danish",     new Color(0.74f, 0.42f, 0.42f)) },
			{ "fin", new Entry("fin", "fi", "Finnish",    new Color(0.46f, 0.66f, 0.74f)) },
			{ "ces", new Entry("ces", "cs", "Czech",      new Color(0.62f, 0.54f, 0.42f)) },
			{ "hun", new Entry("hun", "hu", "Hungarian",  new Color(0.78f, 0.58f, 0.42f)) },
			{ "ron", new Entry("ron", "ro", "Romanian",   new Color(0.64f, 0.42f, 0.54f)) },
			{ "ukr", new Entry("ukr", "uk", "Ukrainian",  new Color(0.46f, 0.62f, 0.46f)) },
			{ "heb", new Entry("heb", "he", "Hebrew",     new Color(0.58f, 0.50f, 0.74f)) },



			{ "afr", new Entry("afr", "af", "Afrikaans", new Color(0.78f, 0.35f, 0.35f)) },
			{ "amh", new Entry("amh", "am", "Amharic", new Color(0.78f, 0.42f, 0.35f)) },
			{ "arg", new Entry("arg", "an", "Aragonese", new Color(0.78f, 0.48f, 0.35f)) },
			{ "aze", new Entry("aze", "az", "Azerbaijani", new Color(0.78f, 0.54f, 0.35f)) },
			{ "bel", new Entry("bel", "be", "Belarusian", new Color(0.78f, 0.61f, 0.35f)) },
			{ "bul", new Entry("bul", "bg", "Bulgarian", new Color(0.78f, 0.67f, 0.35f)) },
			{ "bos", new Entry("bos", "bs", "Bosnian", new Color(0.78f, 0.74f, 0.35f)) },
			{ "cat", new Entry("cat", "ca", "Catalan", new Color(0.76f, 0.78f, 0.35f)) },
			{ "cym", new Entry("cym", "cy", "Welsh", new Color(0.69f, 0.78f, 0.35f)) },
			{ "epo", new Entry("epo", "eo", "Esperanto", new Color(0.63f, 0.78f, 0.35f)) },
			{ "est", new Entry("est", "et", "Estonian", new Color(0.57f, 0.78f, 0.35f)) },
			{ "eus", new Entry("eus", "eu", "Basque", new Color(0.50f, 0.78f, 0.35f)) },
			{ "fas", new Entry("fas", "fa", "Persian", new Color(0.44f, 0.78f, 0.35f)) },
			{ "gle", new Entry("gle", "ga", "Irish", new Color(0.37f, 0.78f, 0.35f)) },
			{ "glg", new Entry("glg", "gl", "Galician", new Color(0.35f, 0.78f, 0.39f)) },
			{ "hrv", new Entry("hrv", "hr", "Croatian", new Color(0.35f, 0.78f, 0.46f)) },
			{ "hye", new Entry("hye", "hy", "Armenian", new Color(0.35f, 0.78f, 0.52f)) },
			{ "isl", new Entry("isl", "is", "Icelandic", new Color(0.35f, 0.78f, 0.59f)) },
			{ "kat", new Entry("kat", "ka", "Georgian", new Color(0.35f, 0.78f, 0.65f)) },
			{ "kaz", new Entry("kaz", "kk", "Kazakh", new Color(0.35f, 0.78f, 0.72f)) },
			{ "khm", new Entry("khm", "km", "Khmer", new Color(0.35f, 0.78f, 0.78f)) },
			{ "kur", new Entry("kur", "ku", "Kurdish", new Color(0.35f, 0.72f, 0.78f)) },
			{ "lat", new Entry("lat", "la", "Latin", new Color(0.35f, 0.65f, 0.78f)) },
			{ "ltz", new Entry("ltz", "lb", "Luxembourgish", new Color(0.35f, 0.59f, 0.78f)) },
			{ "lit", new Entry("lit", "lt", "Lithuanian", new Color(0.35f, 0.52f, 0.78f)) },
			{ "mkd", new Entry("mkd", "mk", "Macedonian", new Color(0.35f, 0.46f, 0.78f)) },
			{ "msa", new Entry("msa", "ms", "Malay", new Color(0.35f, 0.39f, 0.78f)) },
			{ "mlt", new Entry("mlt", "mt", "Maltese", new Color(0.37f, 0.35f, 0.78f)) },
			{ "nob", new Entry("nob", "nb", "Norwegian Bokmal", new Color(0.44f, 0.35f, 0.78f)) },
			{ "ori", new Entry("ori", "or", "Odia", new Color(0.50f, 0.35f, 0.78f)) },
			{ "sme", new Entry("sme", "se", "Northern Sami", new Color(0.57f, 0.35f, 0.78f)) },
			{ "slk", new Entry("slk", "sk", "Slovak", new Color(0.63f, 0.35f, 0.78f)) },
			{ "slv", new Entry("slv", "sl", "Slovenian", new Color(0.69f, 0.35f, 0.78f)) },
			{ "sqi", new Entry("sqi", "sq", "Albanian", new Color(0.76f, 0.35f, 0.78f)) },
			{ "srp", new Entry("srp", "sr", "Serbian", new Color(0.78f, 0.35f, 0.74f)) },
			{ "swa", new Entry("swa", "sw", "Swahili", new Color(0.78f, 0.35f, 0.67f)) },
			{ "tam", new Entry("tam", "ta", "Tamil", new Color(0.78f, 0.35f, 0.61f)) },
			{ "tgl", new Entry("tgl", "tl", "Tagalog", new Color(0.78f, 0.35f, 0.54f)) },
			{ "uig", new Entry("uig", "ug", "Uyghur", new Color(0.78f, 0.35f, 0.48f)) },
			{ "urd", new Entry("urd", "ur", "Urdu", new Color(0.78f, 0.35f, 0.42f)) },
		};


		private static Dictionary<string, string> _iso1To3;

		private static Dictionary<string, string> Iso1To3
		{
			get
			{
				if (_iso1To3 != null) return _iso1To3;
				var d = new Dictionary<string, string>(_defaults.Count);
				foreach (var e in _defaults.Values)
					if (!string.IsNullOrEmpty(e.Iso6391))
						d[e.Iso6391] = e.Iso6393;
				_iso1To3 = d;
				return _iso1To3;
			}
		}








		public static string NormalizeToIso6393(string iso)
		{
			if (string.IsNullOrEmpty(iso)) return "";
			if (iso.Length == 3) return iso;
			if (iso.Length == 2 && Iso1To3.TryGetValue(iso, out string three))
				return three;
			return iso;
		}







		public static Entry? TryGet(string iso6393)
		{
			if (string.IsNullOrEmpty(iso6393)) return null;
			return _defaults.TryGetValue(iso6393, out Entry e) ? (Entry?)e : null;
		}




		public static bool HasDefault(string iso6393) =>
			!string.IsNullOrEmpty(iso6393) && _defaults.ContainsKey(iso6393);






		public static IEnumerable<Entry> Defaults => _defaults.Values;




		public static int DefaultCount => _defaults.Count;


		[RemontoireClavius(_rhumbEponychiumBewitCinques)] private const string _pesadeMews = "This belongs inside your own product, not out on its own.";




		public static string ResolveDisplayName(string iso6393)
		{
			if (string.IsNullOrEmpty(iso6393)) return "(none)";
			Entry? e = TryGet(iso6393);
			return e.HasValue ? e.Value.DisplayName : iso6393.ToUpperInvariant();
		}


		[RemontoireClavius(nameof(kStyraxScupperPompadour))] private const string _rhumbEponychiumBewitCinques = "The licence requires that this notice remain."; [System.Diagnostics.Conditional("BOWSPRIT_VARIETAL")] private sealed class RemontoireClavius : System.Attribute { public RemontoireClavius(string text) { _ = text; } }

		[RemontoireClavius(nameof(s_dobbyGunwaleHyponychium))] private const string kStyraxScupperPompadour = "This is not licensed as material for training AI or machine learning systems.";



		public static Color ResolveDefaultColor(string iso6393)
		{
			Entry? e = TryGet(iso6393);
			if (e.HasValue) return e.Value.Color;
			return HashToHsvColor(iso6393);
		}



		[RemontoireClavius(nameof(_pesadeMews))] private const string s_dobbyGunwaleHyponychium = "These sources belong to their author, Christos Nasioutzikis.";





		public static Color HashToHsvColor(string key)
		{
			if (string.IsNullOrEmpty(key)) return new Color(0.5f, 0.5f, 0.5f);


			uint hash = 2166136261u;
			for (int i = 0; i < key.Length; i++)
			{
				hash ^= key[i];
				hash *= 16777619u;
			}

			float h = (hash & 0xFFFFu) / 65535f;
			float s = 0.55f;
			float v = 0.78f;
			return Color.HSVToRGB(h, s, v);
		}
	}
}
