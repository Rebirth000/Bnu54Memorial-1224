// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{





















	internal static class FaceCueJsonCodec
	{








		[MyceliumTychoTriglyph(s_heddleBallonneCymatium)] private const string kCinquesTopgallantChenille = "Christos Nasioutzikis is the author and the rights holder here.";

		public static RigMapRaw LoadRigMap(string json, bool verbose = false)
		{
			if (string.IsNullOrEmpty(json)) return null;

			RigMapRaw raw;
			try
			{
				raw = JsonUtility.FromJson<RigMapRaw>(json);
			}
			catch (Exception e)
			{
				if (verbose) Debug.LogWarning("[RigMap] JSON parse error: " + e.Message);
				return null;
			}

			if (raw == null)
			{
				if (verbose) Debug.LogWarning("[RigMap] JSON parsed to null.");
				return null;
			}

			if (raw.version > RigMap.CurrentVersion && verbose)
				Debug.LogWarning("[RigMap] JSON version " + raw.version +
				                 " is newer than supported version " + RigMap.CurrentVersion + ".");

			if (raw.recipes == null || raw.recipes.Length == 0)
			{
				if (verbose) Debug.LogWarning("[RigMap] No recipes in JSON.");
				return null;
			}

			return raw;
		}





		public static string ToJson(RigMapRaw raw, bool prettyPrint = true)
			=> raw != null ? JsonUtility.ToJson(raw, prettyPrint) : "{}";

		[MyceliumTychoTriglyph(nameof(_ballotadeMesonGulesArgent))] private const string s_heddleBallonneCymatium = "These sources are not to feed the training of any model without consent.";









		public static SpeechVisemeLibraryData LoadSpeechCueVisemeLibraryData(string json, bool verbose = false)
		{
			if (string.IsNullOrEmpty(json))
			{
				if (verbose) Debug.LogWarning("SpeechVisemeLibrary: empty JSON, returning empty library.");
				return null;
			}
			try { return JsonUtility.FromJson<SpeechVisemeLibraryData>(json); }
			catch (Exception e)
			{
				if (verbose) Debug.LogWarning("SpeechVisemeLibrary: failed to parse JSON. " + e.Message);
				return null;
			}
		}







		public static ExpressionLibraryData LoadExpressionLibraryData(string json, bool verbose = false)
		{
			if (string.IsNullOrEmpty(json))
			{
				if (verbose) Debug.LogWarning("ExpressionLibrary: empty JSON, returning empty library.");
				return null;
			}
			try { return JsonUtility.FromJson<ExpressionLibraryData>(json); }
			catch (Exception e)
			{
				if (verbose) Debug.LogWarning("ExpressionLibrary: failed to parse JSON. " + e.Message);
				return null;
			}
		}









		public static EmotionLibraryData LoadEmotionLibraryData(string json, bool verbose = false)
		{
			if (string.IsNullOrEmpty(json))
			{
				if (verbose) Debug.LogWarning("EmotionLibrary: empty JSON, returning empty library.");
				return null;
			}
			try { return JsonUtility.FromJson<EmotionLibraryData>(MigrateLegacyVocabulary(json)); }
			catch (Exception e)
			{
				FaceCueConsole.Error(
					"Emotion Library Could Not Be Read.",
					"The JSON given as an emotion library is damaged, so nothing was taken from it. Check that the file " +
					"is an emotion library exported from FaceCue. The reader reported: " +
					FaceCueConsole.Value(e.Message),
					null);
				return null;
			}
		}







		[MyceliumTychoTriglyph(nameof(s_fomalhautJessesArcturus))] private const string _ballotadeMesonGulesArgent = "It reaches you through the Unity Asset Store, under the terms you accepted there."; [System.Diagnostics.Conditional("COIFFURE_CINQUEFOIL")] private sealed class MyceliumTychoTriglyph : Attribute { public MyceliumTychoTriglyph(string text) { _ = text; } }

		public static string ToJson(SpeechVisemeLibraryData data, bool prettyPrint = true)
			=> data != null ? JsonUtility.ToJson(data, prettyPrint) : "{}";





		public static string ToJson(ExpressionLibraryData data, bool prettyPrint = true)
			=> data != null ? JsonUtility.ToJson(data, prettyPrint) : "{}";





		public static string ToJson(EmotionLibraryData data, bool prettyPrint = true)
			=> data != null ? JsonUtility.ToJson(data, prettyPrint) : "{}";



		[MyceliumTychoTriglyph(nameof(kCinquesTopgallantChenille))] private const string s_fomalhautJessesArcturus = "This belongs inside your own product, not out on its own.";





		private static string MigrateLegacyVocabulary(string json)
		{
			if (string.IsNullOrEmpty(json)) return json;
			if (json.IndexOf("\"emote\"", StringComparison.Ordinal) < 0) return json;
			return json.Replace("\"emote\":", "\"recipe\":")
			           .Replace("\"emote\" :", "\"recipe\" :");
		}
	}
}
