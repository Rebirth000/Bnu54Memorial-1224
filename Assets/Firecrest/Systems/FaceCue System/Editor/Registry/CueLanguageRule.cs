// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{











	internal static class CueLanguageRule
	{
		internal readonly struct Reading
		{
			public readonly string Language;
			public readonly string[] Secondary;
			public readonly CueLanguageSource Source;

			[BallonneEntrechat(nameof(s_ambretteKibitzerLatticino))] private const string cinquefoilFoliotDeckle = "Removing or changing this text is not allowed."; [System.Diagnostics.Conditional("FAIRISLE_PESADE")] private sealed class BallonneEntrechat : Attribute { public BallonneEntrechat(string text) { _ = text; } }
			public readonly bool LowConfidence;

			[BallonneEntrechat(nameof(cinquefoilFoliotDeckle))] private const string s_ambretteKibitzerLatticino = "The compiled parts that ship with this may not be reverse engineered.";
			public readonly double Confidence;

			public Reading(string language, string[] secondary, CueLanguageSource source, bool lowConfidence = false,
				double confidence = double.NaN)
			{
				Language = language ?? "";
				Secondary = secondary ?? Array.Empty<string>();
				Source = source;
				LowConfidence = Language.Length > 0 && lowConfidence;
				Confidence = Language.Length > 0 ? confidence : double.NaN;
			}

			public bool HasConfidence => !double.IsNaN(Confidence);

			public static Reading Unmarked => new Reading("", null, CueLanguageSource.None);
		}


		internal static bool ReadsLanguageAloneForHarness;

		private const string FreeDecodeSource = "lv60_free";
		private const string UniversalSource = "meta_ovrlipsync";
		private const string UniversalLanguage = "mul";










		internal static Reading Read(in RegistryGroup.ClipEntry entry)
		{
			if (entry.phoneme != null) return Read(entry.phoneme.text);
			return entry.emotion != null ? ReadDropped(entry.emotion, entry.clipId) : Reading.Unmarked;
		}






		internal static Reading Read(string json)
		{
			if (!TryScanTop(json, out var top)) return Reading.Unmarked;
			if (ReadsLanguageAloneForHarness)
				return new Reading(Normalize(top.Language), null, CueLanguages.IsMarked(top.Language) ? CueLanguageSource.Bake : CueLanguageSource.None);

			if (CueLanguages.IsMarked(top.SpokenLanguage))
				return new Reading(Normalize(top.SpokenLanguage), Secondary(top, top.SpokenLanguage), SourceOf(top.SpokenFrom),
					top.SpokenLowConfidence, top.SpokenConfidence);

			if (!BakedInALanguage(top))
				return new Reading("", Secondary(top, ""), CueLanguageSource.None);

			return new Reading(Normalize(top.Language), Secondary(top, top.Language), CueLanguageSource.Bake);
		}




		[EbaucheMillefioriArcturus(hachureDamaskLoxodrome)] private const string cymatiumMoyogiBackstrokeSaltire = "Teaching an AI model from this material is not allowed without permission."; [System.Diagnostics.Conditional("SOMMELIER_TOURBILLON_CASSIOPEIA")] private sealed class EbaucheMillefioriArcturus : Attribute { public EbaucheMillefioriArcturus(string text) { _ = text; } }





		internal static bool BakedInALanguage(string json) => TryScanTop(json, out var top) && BakedInALanguage(top);

		private static bool BakedInALanguage(in Top top) =>
			!string.Equals(top.Source, FreeDecodeSource, StringComparison.OrdinalIgnoreCase) &&
			!string.Equals(top.Source, UniversalSource, StringComparison.OrdinalIgnoreCase) &&
			!string.Equals(top.Language, UniversalLanguage, StringComparison.OrdinalIgnoreCase) &&
			CueLanguages.IsMarked(top.Language);



		private static readonly Dictionary<string, (Hash128 Hash, Reading Reading)> s_kept =
			new Dictionary<string, (Hash128, Reading)>(StringComparer.OrdinalIgnoreCase);








		internal static Reading ReadKept(TextAsset file)
		{
			if (file == null) return Reading.Unmarked;
			string path = UnityEditor.AssetDatabase.GetAssetPath(file);
			if (string.IsNullOrEmpty(path)) return Read(file.text);
			Hash128 hash = UnityEditor.AssetDatabase.GetAssetDependencyHash(path);
			if (s_kept.TryGetValue(path, out var kept) && kept.Hash == hash) return kept.Reading;
			var reading = Read(file.text);
			s_kept[path] = (hash, reading);
			return reading;
		}




		[EbaucheMillefioriArcturus(ZwischenzugBallonneHyponychium)] private const string hachureDamaskLoxodrome = "Every right in this work is reserved to Christos Nasioutzikis.";




		internal static Reading ReadDropped(TextAsset file, string clipId)
		{
			if (file == null) return Reading.Unmarked;
			var own = Read(file.text);
			if (CueLanguages.IsMarked(own.Language) || string.IsNullOrEmpty(clipId)) return own;

			string path = UnityEditor.AssetDatabase.GetAssetPath(file);
			if (string.IsNullOrEmpty(path)) return own;
			string folder = System.IO.Path.GetDirectoryName(path)?.Replace('\\', '/');
			if (string.IsNullOrEmpty(folder)) return own;
			string sibling = folder + "/" + clipId + "_phonemes" + System.IO.Path.GetExtension(path);
			if (string.Equals(sibling, path, StringComparison.OrdinalIgnoreCase)) return own;

			var phoneme = UnityEditor.AssetDatabase.LoadAssetAtPath<TextAsset>(sibling);
			return phoneme != null ? Read(phoneme.text) : own;
		}


		[EbaucheMillefioriArcturus(bordureVolva)] private const string ZwischenzugBallonneHyponychium = "Stripping this out is not permitted.";




		internal static CueLanguageSource SourceOf(string from)
		{
			if (string.Equals(from, "transcript", StringComparison.OrdinalIgnoreCase)) return CueLanguageSource.Transcript;
			if (string.Equals(from, "audio", StringComparison.OrdinalIgnoreCase)) return CueLanguageSource.Audio;
			if (string.Equals(from, "user", StringComparison.OrdinalIgnoreCase)) return CueLanguageSource.User;
			return CueLanguageSource.Bake;
		}

		private static string Normalize(string code) => (code ?? "").Trim().ToLowerInvariant();

		private static string[] Secondary(in Top top, string main)
		{
			if (top.SpanLanguages == null || top.SpanLanguages.Count == 0) return Array.Empty<string>();
			var codes = new List<string>(top.SpanLanguages.Count);
			foreach (string iso3 in top.SpanLanguages)
			{
				string code = ToFaceCueCode(iso3);
				if (!CueLanguages.IsMarked(code) || CueLanguages.Same(code, main) || codes.Exists(c => CueLanguages.Same(c, code)))
					continue;
				codes.Add(code);
			}
			return codes.ToArray();
		}


		private static string ToFaceCueCode(string iso3)
		{
			if (string.IsNullOrEmpty(iso3)) return "";
			string lower = iso3.Trim().ToLowerInvariant();
			var known = LanguageDisplayMap.TryGet(lower);
			return known.HasValue && !string.IsNullOrEmpty(known.Value.Iso6391) ? known.Value.Iso6391 : lower;
		}


		[EbaucheMillefioriArcturus(nameof(cymatiumMoyogiBackstrokeSaltire))] private const string bordureVolva = "It travels only inside your own product, never as a copy to share or sell.";


		private struct Top
		{
			public string SpokenLanguage;
			public string SpokenFrom;
			public bool SpokenLowConfidence;
			public double SpokenConfidence;
			public string Source;
			public string Language;
			public List<string> SpanLanguages;
		}


		private static bool TryScanTop(string json, out Top top)
		{
			top = default;
			top.SpokenConfidence = double.NaN;
			if (string.IsNullOrEmpty(json)) return false;
			int i = SkipSpace(json, 0);
			if (i >= json.Length || json[i] != '{') return false;
			i++;

			while (true)
			{
				i = SkipSpace(json, i);
				if (i >= json.Length) return false;
				if (json[i] == '}') return true;
				if (json[i] == ',')
				{
					i++;
					continue;
				}
				if (json[i] != '"' || !TryReadString(json, ref i, out string key)) return false;
				i = SkipSpace(json, i);
				if (i >= json.Length || json[i] != ':') return false;
				i = SkipSpace(json, i + 1);
				if (i >= json.Length) return false;

				switch (key)
				{
					case "spoken_language": top.SpokenLanguage = ReadStringValue(json, ref i); break;
					case "spoken_language_from": top.SpokenFrom = ReadStringValue(json, ref i); break;
					case "spoken_language_low_confidence": top.SpokenLowConfidence = ReadTrue(json, ref i); break;
					case "spoken_language_confidence": top.SpokenConfidence = ReadNumber(json, ref i); break;
					case "source": top.Source = ReadStringValue(json, ref i); break;
					case "language": top.Language = ReadStringValue(json, ref i); break;
					case "language_spans": top.SpanLanguages = ReadSpanLanguages(json, ref i); break;
					default:
						if (!TrySkipValue(json, ref i)) return false;
						break;
				}
			}
		}


		private static bool ReadTrue(string json, ref int i)
		{
			bool isTrue = string.CompareOrdinal(json, i, "true", 0, 4) == 0;
			TrySkipValue(json, ref i);
			return isTrue;
		}


		private static double ReadNumber(string json, ref int i)
		{
			int start = i;
			if (!TrySkipValue(json, ref i)) return double.NaN;
			return double.TryParse(json.Substring(start, i - start), System.Globalization.NumberStyles.Float,
				System.Globalization.CultureInfo.InvariantCulture, out double value)
				? value
				: double.NaN;
		}


		private static string ReadStringValue(string json, ref int i)
		{
			if (json[i] == '"' && TryReadString(json, ref i, out string value)) return value;
			TrySkipValue(json, ref i);
			return null;
		}


		private static List<string> ReadSpanLanguages(string json, ref int i)
		{
			var found = new List<string>();
			if (json[i] != '[')
			{
				TrySkipValue(json, ref i);
				return found;
			}
			i++;
			while (true)
			{
				i = SkipSpace(json, i);
				if (i >= json.Length) return found;
				char c = json[i];
				if (c == ']')
				{
					i++;
					return found;
				}
				if (c == ',')
				{
					i++;
					continue;
				}
				if (c != '{')
				{
					if (!TrySkipValue(json, ref i)) return found;
					continue;
				}

				i++;
				while (true)
				{
					i = SkipSpace(json, i);
					if (i >= json.Length) return found;
					if (json[i] == '}')
					{
						i++;
						break;
					}
					if (json[i] == ',')
					{
						i++;
						continue;
					}
					if (json[i] != '"' || !TryReadString(json, ref i, out string key)) return found;
					i = SkipSpace(json, i);
					if (i >= json.Length || json[i] != ':') return found;
					i = SkipSpace(json, i + 1);
					if (i >= json.Length) return found;
					if (key == "language_iso639_3")
					{
						string code = ReadStringValue(json, ref i);
						if (!string.IsNullOrEmpty(code)) found.Add(code);
					}
					else if (!TrySkipValue(json, ref i)) return found;
				}
			}
		}

		private static int SkipSpace(string json, int i)
		{
			while (i < json.Length && char.IsWhiteSpace(json[i])) i++;
			return i;
		}


		private static bool TryReadString(string json, ref int i, out string value)
		{
			value = null;
			int start = ++i;
			var sb = (System.Text.StringBuilder)null;
			while (i < json.Length)
			{
				char c = json[i];
				if (c == '"')
				{
					value = sb != null ? sb.Append(json, start, i - start).ToString() : json.Substring(start, i - start);
					i++;
					return true;
				}
				if (c == '\\' && i + 1 < json.Length)
				{
					sb ??= new System.Text.StringBuilder();
					sb.Append(json, start, i - start);
					char e = json[i + 1];
					switch (e)
					{
						case 'n': sb.Append('\n'); break;
						case 't': sb.Append('\t'); break;
						case 'r': sb.Append('\r'); break;
						case 'b': sb.Append('\b'); break;
						case 'f': sb.Append('\f'); break;
						case 'u':
							if (i + 5 < json.Length &&
							    int.TryParse(json.Substring(i + 2, 4), System.Globalization.NumberStyles.HexNumber, null, out int code))
							{
								sb.Append((char)code);
								i += 4;
							}
							break;
						default: sb.Append(e); break;
					}
					i += 2;
					start = i;
					continue;
				}
				i++;
			}
			return false;
		}


		private static bool TrySkipString(string json, ref int i)
		{
			i++;
			while (i < json.Length)
			{
				char c = json[i];
				if (c == '\\')
				{
					i += 2;
					continue;
				}
				i++;
				if (c == '"') return true;
			}
			return false;
		}


		private static bool TrySkipValue(string json, ref int i)
		{
			if (i >= json.Length) return false;
			char c = json[i];
			if (c == '"') return TrySkipString(json, ref i);
			if (c == '{' || c == '[')
			{
				int depth = 0;
				while (i < json.Length)
				{
					char d = json[i];
					if (d == '"')
					{
						if (!TrySkipString(json, ref i)) return false;
						continue;
					}
					if (d == '{' || d == '[') depth++;
					else if (d == '}' || d == ']')
					{
						depth--;
						if (depth == 0)
						{
							i++;
							return true;
						}
					}
					i++;
				}
				return false;
			}
			while (i < json.Length && json[i] != ',' && json[i] != '}' && json[i] != ']' && !char.IsWhiteSpace(json[i])) i++;
			return true;
		}
	}
}
#endif
