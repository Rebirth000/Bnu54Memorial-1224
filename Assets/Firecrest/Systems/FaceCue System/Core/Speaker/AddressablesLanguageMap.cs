// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if FACECUE_ADDRESSABLES
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.ResourceManagement.ResourceLocations;

namespace Firecrest.Systems.FaceCue
{







	internal static class AddressablesLanguageMap
	{
		private struct Mark
		{
			public string Code;
			public bool Guess;
		}

		private static readonly Dictionary<string, Mark> s_marks = new Dictionary<string, Mark>(StringComparer.Ordinal);



		private struct PendingLabel
		{
			public IResourceLocator Locator;
			public string Key;
			public string Code;
			public bool Guess;
		}

		private static readonly List<PendingLabel> s_pendingLabels = new List<PendingLabel>(8);


		internal static bool ReadsLabelsInTheWalkForHarness;


		private static readonly List<IResourceLocator> s_builtFrom = new List<IResourceLocator>(4);

		private static readonly List<IResourceLocator> s_scratchLocators = new List<IResourceLocator>(4);

		private static int s_generation;


		private static int s_conflicts;



		private const string ContentCatalogInLocatorId = "DynamicResourceLocator";

		private static bool s_contentCatalogIn;




		private static readonly HashSet<long> s_cueAddresses = new HashSet<long>();


		private static bool s_asksByAddress;

		internal const string PhonemeSuffix = "_phonemes";
		internal const string NeuralSuffix = "_audio2face";
		internal const string EmotionSuffix = "_emotions";


		private const string CatalogLocatorTypeName = "UnityEngine.AddressableAssets.ResourceLocators.ContentCatalogData+ResourceLocator";

		private static int s_ensuredFrame = -1;


		internal static bool IgnoresLabelsForHarness;


		internal static bool TiesByFoundOrderForHarness;


		internal static bool PickTakesOnlyTheAskedLanguageForHarness;


		internal static int Generation => s_generation;


		internal static bool HasLanguages
		{
			get
			{
				ReadPendingLabels();
				return s_marks.Count > 0 && !IgnoresLabelsForHarness;
			}
		}


		internal static int Conflicts
		{
			get
			{
				ReadPendingLabels();
				return s_conflicts;
			}
		}





		internal static bool ContentCatalogIn => s_contentCatalogIn;


		internal static bool HasLocators => s_builtFrom.Count > 0;





		internal static bool AsksByAddress => s_asksByAddress || AsksByAddressForHarness;


		internal static bool AsksByAddressForHarness;


		internal static bool WalksEveryTimeForHarness;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetForSession()
		{
			s_marks.Clear();
			s_pendingLabels.Clear();
			s_builtFrom.Clear();
			s_scratchLocators.Clear();
			s_cueAddresses.Clear();
			s_generation = 0;
			s_conflicts = 0;
			s_contentCatalogIn = false;
			s_asksByAddress = false;
			s_ensuredFrame = -1;
		}








		internal static bool EnsureCurrent()
		{
			s_ensuredFrame = Time.frameCount;
			s_scratchLocators.Clear();
			foreach (IResourceLocator locator in Addressables.ResourceLocators)
				s_scratchLocators.Add(locator);
			if (!SameLocators()) Rebuild();
			s_scratchLocators.Clear();
			return s_builtFrom.Count > 0;
		}







		internal static bool EnsureCurrentOncePerFrame()
		{
			if (s_ensuredFrame == Time.frameCount && !WalksEveryTimeForHarness) return false;
			int before = s_generation;
			EnsureCurrent();
			return s_generation != before;
		}

		private static bool SameLocators()
		{
			if (s_scratchLocators.Count != s_builtFrom.Count) return false;
			for (int i = 0; i < s_builtFrom.Count; i++)
				if (!ReferenceEquals(s_scratchLocators[i], s_builtFrom[i])) return false;
			return true;
		}

		private static void Rebuild()
		{
			s_marks.Clear();
			s_pendingLabels.Clear();
			s_builtFrom.Clear();
			s_cueAddresses.Clear();
			s_conflicts = 0;
			s_contentCatalogIn = false;
			s_asksByAddress = false;
			for (int l = 0; l < s_scratchLocators.Count; l++)
			{
				var locator = s_scratchLocators[l];
				s_builtFrom.Add(locator);
				bool dynamic = locator.LocatorId == ContentCatalogInLocatorId;
				if (dynamic) s_contentCatalogIn = true;

				if (!dynamic && !KeysNameEveryKey(locator)) s_asksByAddress = true;
				foreach (object key in locator.Keys)
				{
					if (!(key is string text) || text.Length == 0) continue;


					char last = text[text.Length - 1];
					if ((last == 's' || last == 'e') && IsCueAddress(text))
					{
						s_cueAddresses.Add(Hash(text, null, null));
						continue;
					}
					char first = text[0];
					if (first != 'F' && first != 'f') continue;
					if (!CueLanguageLabel.TryRead(text, out string code, out bool guess)) continue;
					s_pendingLabels.Add(new PendingLabel { Locator = locator, Key = text, Code = code, Guess = guess });
				}
			}
			if (ReadsLabelsInTheWalkForHarness) ReadPendingLabels();
			s_generation++;
		}


		private static void ReadPendingLabels()
		{
			if (s_pendingLabels.Count == 0) return;

			try
			{
				for (int p = 0; p < s_pendingLabels.Count; p++)
				{
					var label = s_pendingLabels[p];
					if (!label.Locator.Locate(label.Key, typeof(TextAsset), out IList<IResourceLocation> files) || files == null) continue;
					for (int i = 0; i < files.Count; i++) AddMark(files[i].InternalId, label.Code, label.Guess);
				}
			}
			finally
			{
				s_pendingLabels.Clear();
			}
		}


		internal static int UnreadLabels => s_pendingLabels.Count;




		private static bool KeysNameEveryKey(IResourceLocator locator) =>
			locator is ResourceLocationMap || locator.GetType().FullName == CatalogLocatorTypeName;

		private static bool IsCueAddress(string key) =>
			key.EndsWith(PhonemeSuffix, StringComparison.Ordinal) || key.EndsWith(NeuralSuffix, StringComparison.Ordinal) ||
			key.EndsWith(EmotionSuffix, StringComparison.Ordinal);












		internal static bool HoldsCueFile(string prefix, string clipId, string suffix) =>
			s_cueAddresses.Contains(Hash(prefix, clipId, suffix));


		internal static bool LocatesBracketKeys(string prefix, string clipId) =>
			(prefix != null && prefix.IndexOf('[') >= 0) || (clipId != null && clipId.IndexOf('[') >= 0);


		private static long Hash(string a, string b, string c)
		{
			ulong hash = 14695981039346656037UL;
			hash = Mix(hash, a);
			hash = Mix(hash, b);
			hash = Mix(hash, c);
			return (long)hash;
		}

		private static ulong Mix(ulong hash, string part)
		{
			if (part == null) return hash;
			for (int i = 0; i < part.Length; i++)
			{
				hash ^= part[i];
				hash *= 1099511628211UL;
			}
			return hash;
		}


		private static void AddMark(string internalId, string code, bool guess)
		{
			if (string.IsNullOrEmpty(internalId)) return;
			if (!s_marks.TryGetValue(internalId, out var held))
			{
				s_marks[internalId] = new Mark { Code = code, Guess = guess };
				return;
			}
			if (CueLanguages.Same(held.Code, code))
			{
				if (held.Guess && !guess) s_marks[internalId] = new Mark { Code = code, Guess = false };
				return;
			}
			if (held.Guess != guess)
			{
				if (held.Guess) s_marks[internalId] = new Mark { Code = code, Guess = false };
				return;
			}
			if (!guess) s_conflicts++;
			if (string.CompareOrdinal(code, held.Code) < 0) s_marks[internalId] = new Mark { Code = code, Guess = guess };
		}








		internal static bool Locate(string address, List<IResourceLocation> into)
		{
			into.Clear();
			if (string.IsNullOrEmpty(address)) return false;
			for (int l = 0; l < s_builtFrom.Count; l++)
			{
				if (!s_builtFrom[l].Locate(address, typeof(TextAsset), out IList<IResourceLocation> found) || found == null) continue;
				for (int i = 0; i < found.Count; i++) into.Add(found[i]);
			}
			return into.Count > 0;
		}








		internal static bool Holds(string address)
		{
			if (string.IsNullOrEmpty(address)) return false;
			for (int l = 0; l < s_builtFrom.Count; l++)
				if (s_builtFrom[l].Locate(address, typeof(TextAsset), out IList<IResourceLocation> found) && found != null &&
				    found.Count > 0)
					return true;
			return false;
		}








		internal static bool TryGetLanguage(IResourceLocation location, out string code, out bool guess)
		{
			code = "";
			guess = false;
			if (location == null || IgnoresLabelsForHarness) return false;
			ReadPendingLabels();
			string id = location.InternalId;
			if (string.IsNullOrEmpty(id) || !s_marks.TryGetValue(id, out var mark)) return false;
			code = mark.Code;
			guess = mark.Guess;
			return true;
		}
















		internal static bool TryPick(IList<IResourceLocation> candidates, string asked, bool onlyLanguage, out Pick pick)
		{
			pick = default;
			if (candidates == null) return false;
			ReadPendingLabels();
			IResourceLocation best = null;
			string bestCode = "";
			bool bestGuess = false;
			int bestRank = int.MaxValue;
			for (int i = 0; i < candidates.Count; i++)
			{
				var candidate = candidates[i];
				if (candidate == null || !Takes(candidate, asked, onlyLanguage, out string code, out bool guess, out int rank)) continue;
				if (best != null && rank > bestRank) continue;
				if (best != null && rank == bestRank &&
				    (TiesByFoundOrderForHarness || string.CompareOrdinal(candidate.InternalId, best.InternalId) >= 0)) continue;
				best = candidate;
				bestCode = code;
				bestGuess = guess;
				bestRank = rank;
			}
			if (best == null) return false;

			int duplicates = 0;
			for (int i = 0; i < candidates.Count; i++)
			{
				var candidate = candidates[i];
				if (candidate == null || ReferenceEquals(candidate, best) || candidate.InternalId == best.InternalId) continue;
				if (Takes(candidate, asked, onlyLanguage, out string code, out _, out int rank) && rank == bestRank &&
				    CueLanguages.Same(code, bestCode)) duplicates++;
			}
			pick = new Pick(best, bestCode, bestGuess, duplicates);
			return true;
		}

		private static bool Takes(IResourceLocation candidate, string asked, bool onlyLanguage, out string code, out bool guess,
			out int rank)
		{
			TryGetLanguage(candidate, out code, out guess);
			rank = CueLanguages.Rank(code, guess, asked);
			return !(onlyLanguage || PickTakesOnlyTheAskedLanguageForHarness) || CueLanguages.Same(code, asked);
		}


		internal readonly struct Pick
		{

			public readonly IResourceLocation Location;


			public readonly string Language;


			public readonly bool Guess;


			public readonly int Duplicates;

			public Pick(IResourceLocation location, string language, bool guess, int duplicates)
			{
				Location = location;
				Language = language ?? "";
				Guess = guess;
				Duplicates = duplicates;
			}
		}
	}
}
#endif
