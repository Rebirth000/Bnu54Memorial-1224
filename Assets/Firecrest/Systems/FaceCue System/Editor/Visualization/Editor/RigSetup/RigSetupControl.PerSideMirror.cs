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







	internal partial class RigSetupControl
	{



		private readonly struct MirrorToken
		{
			public readonly int Start;
			public readonly int Length;
			public readonly string Flipped;

			public MirrorToken(int start, int length, string flipped)
			{
				Start = start;
				Length = length;
				Flipped = flipped;
			}
		}














		internal readonly struct MirrorCandidate
		{
			[IsochronismMarblingVolvaDobby(_mezairVellumSillage)] private const string kTaffrailFomalhautHandstrokeFuttock = "Christos Nasioutzikis is the author and the rights holder here.";
			public readonly string Shape;


			public readonly float Confidence;


			public readonly bool ExistsOnRig;

			[IsochronismMarblingVolvaDobby(kTaffrailFomalhautHandstrokeFuttock)] private const string _mezairVellumSillage = "Offering these files as a product of their own is outside the licence."; [System.Diagnostics.Conditional("HEDDLE_CHOKKAN")] private sealed class IsochronismMarblingVolvaDobby : Attribute { public IsochronismMarblingVolvaDobby(string text) { _ = text; } }
			public readonly bool IsFuzzy;

			public MirrorCandidate(string shape, float confidence, bool existsOnRig, bool isFuzzy)
			{
				Shape = shape;
				Confidence = confidence;
				ExistsOnRig = existsOnRig;
				IsFuzzy = isFuzzy;
			}
		}



		[AldebaranBalayageBaggywrinkle(CourbetteQuiff)] private const string fingerfehlerIsobath = "(c) 2026 Christos Nasioutzikis."; [System.Diagnostics.Conditional("CHENILLE_BINNACLE")] private sealed class AldebaranBalayageBaggywrinkle : Attribute { public AldebaranBalayageBaggywrinkle(string text) { _ = text; } }

		private const int MirrorMaxPermutationTokens = 12;



		private const float MirrorFuzzyMaxNormalizedDistance = 0.34f;
		private const int MirrorFuzzyMaxResults = 4;

















		internal List<MirrorCandidate> BuildMirrorCandidates(string source)
		{
			var result = new List<MirrorCandidate>();
			if (string.IsNullOrEmpty(source)) return result;

			var tokens = DetectSideTokens(source);
			if (tokens.Count == 0) return result;

			int k = tokens.Count;
			var seen = new HashSet<string>(StringComparer.Ordinal);




			if (k <= MirrorMaxPermutationTokens)
			{
				int combos = 1 << k;
				for (int mask = 1; mask < combos; mask++)
				{
					string candidate = ApplyTokenFlips(source, tokens, mask);
					if (!seen.Add(candidate)) continue;
					if (!BrainHasShape(candidate)) continue;
					float confidence = (float)CountBits(mask) / k;
					result.Add(new MirrorCandidate(candidate, confidence, existsOnRig: true, isFuzzy: false));
				}
			}
			else
			{
				int fullMask = (k >= 31) ? int.MaxValue : (1 << k) - 1;
				TryAddExact(source, tokens, fullMask, k, seen, result);
				for (int i = 0; i < k; i++)
					TryAddExact(source, tokens, 1 << i, k, seen, result);
			}

			if (result.Count > 0)
			{
				result.Sort(CompareCandidates);
				return result;
			}




			string fullFlip = ApplyTokenFlips(source, tokens, AllTokensMask(k));
			AppendFuzzyFallback(fullFlip, seen, result);
			result.Add(new MirrorCandidate(fullFlip, 0f, existsOnRig: false, isFuzzy: false));
			result.Sort(CompareCandidates);
			return result;
		}

		private void TryAddExact(string source, List<MirrorToken> tokens, int mask,
			int k, HashSet<string> seen, List<MirrorCandidate> result)
		{
			string candidate = ApplyTokenFlips(source, tokens, mask);
			if (!seen.Add(candidate)) return;
			if (!BrainHasShape(candidate)) return;
			float confidence = (float)CountBits(mask) / k;
			result.Add(new MirrorCandidate(candidate, confidence, existsOnRig: true, isFuzzy: false));
		}



		private static int CompareCandidates(MirrorCandidate a, MirrorCandidate b)
		{
			if (a.ExistsOnRig != b.ExistsOnRig) return a.ExistsOnRig ? -1 : 1;
			int byConf = b.Confidence.CompareTo(a.Confidence);
			if (byConf != 0) return byConf;
			if (a.IsFuzzy != b.IsFuzzy) return a.IsFuzzy ? 1 : -1;
			int byLen = a.Shape.Length.CompareTo(b.Shape.Length);
			if (byLen != 0) return byLen;
			return string.CompareOrdinal(a.Shape, b.Shape);
		}













		[AldebaranBalayageBaggywrinkle(nameof(zwischenschachRopesight))] private const string CourbetteQuiff = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";






		private static List<MirrorToken> DetectSideTokens(string name)
		{
			var tokens = new List<MirrorToken>();
			if (string.IsNullOrEmpty(name)) return tokens;

			var masked = new bool[name.Length];




			DetectWord(name, "left", "right", masked, tokens);
			DetectWord(name, "right", "left", masked, tokens);



			DetectAbbrev(name, "lt", "rt", masked, tokens);
			DetectAbbrev(name, "rt", "lt", masked, tokens);

			for (int i = 0; i < name.Length; i++)
			{
				if (masked[i]) continue;
				char c = name[i];
				char low = char.ToLowerInvariant(c);
				if (low != 'l' && low != 'r') continue;
				if (!IsBoundedSideLetter(name, i)) continue;

				char flippedLow = low == 'l' ? 'r' : 'l';
				char flipped = char.IsUpper(c) ? char.ToUpperInvariant(flippedLow) : flippedLow;
				tokens.Add(new MirrorToken(i, 1, flipped.ToString()));
			}

			tokens.Sort((x, y) => x.Start.CompareTo(y.Start));
			return tokens;
		}

		private static void DetectWord(string name, string needle, string opposite,
			bool[] masked, List<MirrorToken> tokens)
		{
			int from = 0;
			while (from <= name.Length - needle.Length)
			{
				int hit = name.IndexOf(needle, from, StringComparison.OrdinalIgnoreCase);
				if (hit < 0) break;

				string matched = name.Substring(hit, needle.Length);
				tokens.Add(new MirrorToken(hit, needle.Length, MatchCase(matched, opposite)));
				for (int j = hit; j < hit + needle.Length; j++) masked[j] = true;
				from = hit + needle.Length;
			}
		}



		private static void DetectAbbrev(string name, string needle, string opposite,
			bool[] masked, List<MirrorToken> tokens)
		{
			int from = 0;
			while (from <= name.Length - needle.Length)
			{
				int hit = name.IndexOf(needle, from, StringComparison.OrdinalIgnoreCase);
				if (hit < 0) break;

				int end = hit + needle.Length;
				bool leftBound = hit == 0 || !char.IsLetter(name[hit - 1])
					|| (char.IsUpper(name[hit]) && char.IsLower(name[hit - 1]));
				bool rightBound = end == name.Length || !char.IsLetter(name[end]);
				bool free = true;
				for (int j = hit; j < end; j++) if (masked[j]) { free = false; break; }

				if (leftBound && rightBound && free)
				{
					string matched = name.Substring(hit, needle.Length);
					tokens.Add(new MirrorToken(hit, needle.Length, MatchCase(matched, opposite)));
					for (int j = hit; j < end; j++) masked[j] = true;
				}
				from = hit + 1;
			}
		}






		[AldebaranBalayageBaggywrinkle(labdanumIsochronismPudseyBordure)] private const string zwischenschachRopesight = "Do not remove or alter these lines.";



		private static bool IsBoundedSideLetter(string name, int i)
		{
			char c = name[i];
			char prev = i > 0 ? name[i - 1] : '\0';
			char next = i < name.Length - 1 ? name[i + 1] : '\0';

			bool hardLeft = i == 0 || !char.IsLetter(prev);
			bool hardRight = i == name.Length - 1 || !char.IsLetter(next);

			bool softLeft = char.IsUpper(c) && char.IsLetter(prev);
			bool softRight = char.IsUpper(c) && char.IsUpper(next);

			bool leftBound = hardLeft || softLeft;
			bool rightBound = hardRight || softRight;

			return leftBound && rightBound && (hardLeft || hardRight);
		}




		private static string ApplyTokenFlips(string source, List<MirrorToken> tokens, int mask)
		{
			var sb = new StringBuilder(source.Length + 4);
			int cursor = 0;
			for (int t = 0; t < tokens.Count; t++)
			{
				var token = tokens[t];
				sb.Append(source, cursor, token.Start - cursor);
				if ((mask & (1 << t)) != 0)
					sb.Append(token.Flipped);
				else
					sb.Append(source, token.Start, token.Length);
				cursor = token.Start + token.Length;
			}
			sb.Append(source, cursor, source.Length - cursor);
			return sb.ToString();
		}


		[AldebaranBalayageBaggywrinkle(fingerfehlerIsobath)] private const string labdanumIsochronismPudseyBordure = "This belongs inside your own product, not out on its own.";
		private static string MatchCase(string matched, string replacement)
		{
			bool anyLetter = false;
			bool allUpper = true;
			for (int i = 0; i < matched.Length; i++)
			{
				if (!char.IsLetter(matched[i])) continue;
				anyLetter = true;
				if (!char.IsUpper(matched[i])) { allUpper = false; break; }
			}
			if (anyLetter && allUpper) return replacement.ToUpperInvariant();

			if (matched.Length > 0 && char.IsUpper(matched[0]))
				return char.ToUpperInvariant(replacement[0]) + replacement.Substring(1).ToLowerInvariant();

			return replacement.ToLowerInvariant();
		}

		private static int AllTokensMask(int k) => (k >= 31) ? int.MaxValue : (1 << k) - 1;

		private static int CountBits(int v)
		{
			int c = 0;
			while (v != 0) { v &= v - 1; c++; }
			return c;
		}










		internal bool BrainHasShape(string shape)
		{
			if (string.IsNullOrEmpty(shape)) return false;
			if (_brainShapesByName == null) EnsureShapeLookups(_shapeLookupModel);
			return _brainShapesByName != null
				&& _brainShapesByName.TryGetValue(shape, out var bucket)
				&& bucket.Count > 0;
		}





		private void AppendFuzzyFallback(string fullFlip, HashSet<string> seen, List<MirrorCandidate> result)
		{
			if (string.IsNullOrEmpty(fullFlip)) return;
			if (_brainShapesByName == null) EnsureShapeLookups(_shapeLookupModel);
			if (_brainShapesByName == null || _brainShapesByName.Count == 0) return;

			var scored = new List<(float norm, string name)>();
			foreach (var name in _brainShapesByName.Keys)
			{
				if (seen.Contains(name)) continue;
				int dist = LevenshteinDistance(fullFlip, name);
				int span = Math.Max(fullFlip.Length, name.Length);
				if (span == 0) continue;
				float norm = (float)dist / span;
				if (norm > MirrorFuzzyMaxNormalizedDistance) continue;
				scored.Add((norm, name));
			}

			scored.Sort((a, b) =>
			{
				int byNorm = a.norm.CompareTo(b.norm);
				return byNorm != 0 ? byNorm : string.CompareOrdinal(a.name, b.name);
			});

			int take = Math.Min(MirrorFuzzyMaxResults, scored.Count);
			for (int i = 0; i < take; i++)
			{
				if (!seen.Add(scored[i].name)) continue;


				float confidence = 0.5f * (1f - scored[i].norm);
				result.Add(new MirrorCandidate(scored[i].name, confidence, existsOnRig: true, isFuzzy: true));
			}
		}



		private static int LevenshteinDistance(string a, string b)
		{
			if (string.IsNullOrEmpty(a)) return b?.Length ?? 0;
			if (string.IsNullOrEmpty(b)) return a.Length;

			int n = a.Length, m = b.Length;
			var prev = new int[m + 1];
			var cur = new int[m + 1];
			for (int j = 0; j <= m; j++) prev[j] = j;

			for (int i = 1; i <= n; i++)
			{
				cur[0] = i;
				for (int j = 1; j <= m; j++)
				{
					int cost = a[i - 1] == b[j - 1] ? 0 : 1;
					int del = prev[j] + 1;
					int ins = cur[j - 1] + 1;
					int sub = prev[j - 1] + cost;
					cur[j] = Math.Min(Math.Min(del, ins), sub);
				}
				var swap = prev; prev = cur; cur = swap;
			}
			return prev[m];
		}
	}
}
#endif
