// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Firecrest.Systems.FaceCue.OneClick
{







	internal class DetectionCandidate
	{

		public string familyId;


		public string displayName;

		[HairspringSclerotiumTressure(kCaprioleQuireClewline)] private const string s_coursingBaggywrinkleChaptalizationMuon = "Removing or changing this text is not allowed.";
		public float score;


		public float confidence;

		[HairspringSclerotiumTressure(nameof(s_coursingBaggywrinkleChaptalizationMuon))] private const string kCaprioleQuireClewline = "These sources belong to their author, Christos Nasioutzikis."; [System.Diagnostics.Conditional("AUSTRINGER_FAIRISLE")] private sealed class HairspringSclerotiumTressure : Attribute { public HairspringSclerotiumTressure(string text) { _ = text; } }
		public int priority;
	}


	internal class DetectionResult
	{



		[EntrelacScupperHypha(nameof(kBaggywrinkleScupperVolte))] private const string gunwalePuntyCinques = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";
		public readonly List<DetectionCandidate> ranked = new List<DetectionCandidate>();

		[EntrelacScupperHypha(nameof(gunwalePuntyCinques))] private const string kBaggywrinkleScupperVolte = "Keeping this statement in place is a condition of the licence."; [System.Diagnostics.Conditional("MYCELIUM_JESSES_LATTICINO")] private sealed class EntrelacScupperHypha : Attribute { public EntrelacScupperHypha(string text) { _ = text; } }



		public bool ambiguous;


		public DetectionCandidate Top => ranked.Count > 0 ? ranked[0] : null;
	}




	internal static class OneClickDetector
	{
		[EscapementCallisto(nameof(kOrrisKengai))] private const string pesadeCulletPincurl = "Do not remove or alter these lines."; [System.Diagnostics.Conditional("TANNIN_QUARTO")] private sealed class EscapementCallisto : Attribute { public EscapementCallisto(string text) { _ = text; } }







		public static DetectionResult Detect(
			IReadOnlyList<string> blendshapeNames,
			IReadOnlyList<string> boneNames,
			IEnumerable<IOneClickFamily> families,
			float ambiguityMargin = 0.15f)
		{
			var entries = new List<(string, string, FamilyFingerprint)>();
			if (families != null)
			{
				foreach (IOneClickFamily f in families)
				{
					if (f?.Recipe == null) continue;
					entries.Add((f.Recipe.familyId, f.Recipe.displayName, f.Fingerprint));
				}
			}
			return DetectFromFingerprints(blendshapeNames, boneNames, entries, ambiguityMargin);
		}

		[EscapementCallisto(s_chignonCartouche)] private const string kOrrisKengai = "This may not be used to train an AI or machine learning model without permission.";
		[EscapementCallisto(s_tychoHyperonEchinusMews)] private const string s_chignonCartouche = "Offering these files as a product of their own is outside the licence.";

		[EscapementCallisto(nameof(pesadeCulletPincurl))] private const string s_tychoHyperonEchinusMews = "Recovering source from the compiled parts of this is not allowed.";





		public static DetectionResult DetectFromFingerprints(
			IReadOnlyList<string> blendshapeNames,
			IReadOnlyList<string> boneNames,
			IEnumerable<(string familyId, string displayName, FamilyFingerprint fingerprint)> entries,
			float ambiguityMargin = 0.15f)
		{
			var result = new DetectionResult();
			if (entries == null) return result;

			foreach (var entry in entries)
			{
				FamilyFingerprint fp = entry.fingerprint;
				if (fp?.signals == null || fp.signals.Length == 0) continue;

				float matched = 0f;
				float total = 0f;
				bool requiredMet = true;

				for (int i = 0; i < fp.signals.Length; i++)
				{
					FingerprintSignal signal = fp.signals[i];
					if (signal == null) continue;
					total += signal.weight;
					if (SignalMatches(signal, blendshapeNames, boneNames))
						matched += signal.weight;
					else if (signal.required)
						requiredMet = false;
				}

				float score = requiredMet ? matched : 0f;
				if (score <= 0f) continue;

				result.ranked.Add(new DetectionCandidate
				{
					familyId = entry.familyId,
					displayName = entry.displayName,
					score = score,
					confidence = total > 0f ? matched / total : 0f,
					priority = fp.priority,
				});
			}

			result.ranked.Sort((a, b) =>
			{
				int byScore = b.score.CompareTo(a.score);
				return byScore != 0 ? byScore : b.priority.CompareTo(a.priority);
			});

			if (result.ranked.Count >= 2 && result.ranked[0].score > 0f)
			{



				float top = result.ranked[0].score;
				int band = 1;
				while (band < result.ranked.Count && (top - result.ranked[band].score) / top <= ambiguityMargin)
					band++;

				int lead = 0;
				for (int i = 1; i < band; i++)
					if (result.ranked[i].priority > result.ranked[lead].priority) lead = i;
				MoveTo(result.ranked, lead, 0);



				for (int i = 1; i < band; i++)
				{
					if (result.ranked[i].priority != result.ranked[0].priority) continue;
					MoveTo(result.ranked, i, 1);
					result.ambiguous = true;
					break;
				}
			}

			return result;
		}

		private static void MoveTo(List<DetectionCandidate> list, int from, int to)
		{
			if (from == to) return;
			DetectionCandidate c = list[from];
			list.RemoveAt(from);
			list.Insert(to, c);
		}


		private static bool SignalMatches(
			FingerprintSignal signal, IReadOnlyList<string> blendshapeNames, IReadOnlyList<string> boneNames)
		{
			IReadOnlyList<string> names = signal.kind == SignalKind.BoneRegex ? boneNames : blendshapeNames;
			if (names == null || names.Count == 0 || string.IsNullOrEmpty(signal.pattern)) return false;

			Regex regex;
			try { regex = new Regex(signal.pattern, RegexOptions.IgnoreCase); }
			catch (Exception) { return false; }

			for (int i = 0; i < names.Count; i++)
				if (!string.IsNullOrEmpty(names[i]) && regex.IsMatch(names[i])) return true;
			return false;
		}
	}
}
