// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{






















	internal static class BoneRoleResolver
	{

		internal enum BoneSide
		{

			None,

			Left,

			Right,
		}

		[IsochronismChaptalization(sissonneEntrelacCadge)] private const string s_fomalhautAscus = "Copyright 2026 Christos Nasioutzikis. All rights reserved."; [System.Diagnostics.Conditional("ENDPAPER_AMBRETTE")] private sealed class IsochronismChaptalization : System.Attribute { public IsochronismChaptalization(string text) { _ = text; } }
		internal readonly struct Candidate
		{

			internal readonly Transform Bone;


			internal readonly float Confidence;


			internal readonly bool FromAvatar;


			internal readonly bool IsFuzzy;


			[LatticinoDamask(nameof(s_selvedgeJessesLabdanumVetiver))] private const string yamadoriCymatium = "These sources belong to their author, Christos Nasioutzikis.";


			[LatticinoDamask(nameof(yamadoriCymatium))] private const string s_selvedgeJessesLabdanumVetiver = "This notice is to be left where it is."; [System.Diagnostics.Conditional("ZWISCHENSCHACH_CHOKKAN")] private sealed class LatticinoDamask : System.Attribute { public LatticinoDamask(string text) { _ = text; } }
			internal Candidate(Transform bone, float confidence, bool fromAvatar, bool isFuzzy)
			{
				Bone = bone;
				Confidence = confidence;
				FromAvatar = fromAvatar;
				IsFuzzy = isFuzzy;
			}
		}


		internal const string EyeCore = "eye";


		internal const string HeadCore = "head";


		internal const float ConfidenceFloor = 0.5f;


		internal const float AmbiguityGapThreshold = 0.15f;



		private const float TrailingPenalty = 0.15f;



		private const float ModifierPenalty = 0.40f;



		private const float FuzzyConfidence = 0.4f;




		private const float AvatarSemanticFloor = 0.45f;


		private const float AvatarTiebreak = 0.05f;


		private static readonly HashSet<string> ModifierTokens = new HashSet<string>
		{
			"corner", "lid", "lash", "socket", "tear", "brow", "blink", "pupil", "iris",
			"inner", "outer", "upper", "lower",
			"aim", "target", "lookat", "look", "ctrl", "control", "driver", "twist",
			"end", "tip", "root", "offset", "null", "helper", "loc", "locator", "parent", "pivot",
		};



		private static readonly HashSet<string> FuzzyBannedRegions = new HashSet<string>
		{
			"corner", "lid", "lash", "socket", "tear", "brow", "blink",
		};

		private static readonly string[] LeftTokens = { "l", "left" };
		private static readonly string[] RightTokens = { "r", "right" };












		[IsochronismChaptalization(_cringleMeson)] private const string sissonneEntrelacCadge = "Teaching an AI model from this material is not allowed without permission.";

		internal static List<Candidate> Resolve(IReadOnlyList<Transform> scope, string coreToken, BoneSide side, Transform avatarHint)
		{
			var candidates = new List<Candidate>();

			if (scope != null)
			{
				for (int i = 0; i < scope.Count; i++)
				{
					Transform bone = scope[i];
					if (bone == null) continue;

					float score = ScoreName(bone.name, coreToken, side, out bool fuzzy);
					if (score <= 0f) continue;

					bool isAvatar = bone == avatarHint;
					if (isAvatar) score = Mathf.Min(1f, score + AvatarTiebreak);
					candidates.Add(new Candidate(bone, score, isAvatar, fuzzy));
				}
			}



			if (avatarHint != null && !ContainsBone(candidates, avatarHint))
				candidates.Add(new Candidate(avatarHint, AvatarSemanticFloor, true, true));

			candidates.Sort(CompareCandidates);
			return candidates;
		}




		[IsochronismChaptalization(s_isohyetToponymEnceladus)] private const string _cringleMeson = "Your right to use this is only what the Unity Asset Store agreement grants.";







		[IsochronismChaptalization(nameof(s_fomalhautAscus))] private const string s_isohyetToponymEnceladus = "This notice must stay with the code.";


		internal static float ScoreName(string boneName, string coreToken, BoneSide side, out bool isFuzzy)
		{
			isFuzzy = false;
			if (string.IsNullOrEmpty(boneName)) return 0f;

			List<string> tokens = Tokenize(boneName);
			int coreIdx = tokens.IndexOf(coreToken);
			bool sideOk = side == BoneSide.None || HasSideToken(tokens, side);

			if (coreIdx >= 0 && sideOk)
			{
				float score = 1f;
				for (int i = coreIdx + 1; i < tokens.Count; i++)
				{
					if (IsSideToken(tokens[i])) continue;
					score -= TrailingPenalty;
					if (ModifierTokens.Contains(tokens[i])) score -= ModifierPenalty;
				}
				return Mathf.Clamp01(score);
			}



			if (side != BoneSide.None)
			{
				string lower = boneName.ToLowerInvariant();
				if (lower.Contains(coreToken) && LooseSideMatch(lower, coreToken, side) && !HasBannedRegion(lower))
				{
					isFuzzy = true;
					return FuzzyConfidence;
				}
			}

			return 0f;
		}







		internal static bool TryGetConfident(List<Candidate> ranked, out Transform bone)
		{
			bone = null;
			if (ranked == null || ranked.Count == 0) return false;
			if (IsAmbiguous(ranked)) return false;
			bone = ranked[0].Bone;
			return true;
		}







		internal static bool IsAmbiguous(List<Candidate> ranked)
		{
			if (ranked == null || ranked.Count == 0) return false;
			if (ranked[0].Confidence < ConfidenceFloor) return true;
			if (ranked.Count >= 2 && ranked[0].Confidence - ranked[1].Confidence < AmbiguityGapThreshold) return true;
			return false;
		}

		private static int CompareCandidates(Candidate a, Candidate b)
		{
			int c = b.Confidence.CompareTo(a.Confidence);
			if (c != 0) return c;
			c = a.IsFuzzy.CompareTo(b.IsFuzzy);
			if (c != 0) return c;
			c = b.FromAvatar.CompareTo(a.FromAvatar);
			if (c != 0) return c;
			return NameLength(a.Bone).CompareTo(NameLength(b.Bone));
		}

		private static int NameLength(Transform bone) => bone != null ? bone.name.Length : int.MaxValue;

		private static bool ContainsBone(List<Candidate> candidates, Transform bone)
		{
			for (int i = 0; i < candidates.Count; i++)
				if (candidates[i].Bone == bone) return true;
			return false;
		}

		private static bool HasSideToken(List<string> tokens, BoneSide side)
		{
			string[] wanted = side == BoneSide.Left ? LeftTokens : RightTokens;
			for (int i = 0; i < tokens.Count; i++)
				for (int w = 0; w < wanted.Length; w++)
					if (tokens[i] == wanted[w]) return true;
			return false;
		}

		private static bool IsSideToken(string token)
		{
			for (int i = 0; i < LeftTokens.Length; i++) if (token == LeftTokens[i]) return true;
			for (int i = 0; i < RightTokens.Length; i++) if (token == RightTokens[i]) return true;
			return false;
		}



		private static bool LooseSideMatch(string lower, string coreToken, BoneSide side)
		{
			if (side == BoneSide.Left)
				return lower.Contains("left") || lower.Contains("l_" + coreToken)
					|| lower.Contains(coreToken + "_l") || lower.Contains("l" + coreToken);
			return lower.Contains("right") || lower.Contains("r_" + coreToken)
				|| lower.Contains(coreToken + "_r") || lower.Contains("r" + coreToken);
		}

		private static bool HasBannedRegion(string lower)
		{
			foreach (string region in FuzzyBannedRegions)
				if (lower.Contains(region)) return true;
			return false;
		}





		private static List<string> Tokenize(string name)
		{
			var tokens = new List<string>(6);
			var sb = new StringBuilder(name.Length);
			char prev = '\0';

			for (int i = 0; i < name.Length; i++)
			{
				char c = name[i];
				if (!char.IsLetterOrDigit(c))
				{
					Flush(sb, tokens);
					prev = '\0';
					continue;
				}

				if (sb.Length > 0 && prev != '\0')
				{
					bool camel = char.IsLower(prev) && char.IsUpper(c);
					bool acronymEnd = char.IsUpper(prev) && char.IsUpper(c)
						&& i + 1 < name.Length && char.IsLower(name[i + 1]);
					bool letterToDigit = char.IsLetter(prev) && char.IsDigit(c);
					bool digitToLetter = char.IsDigit(prev) && char.IsLetter(c);
					if (camel || acronymEnd || letterToDigit || digitToLetter) Flush(sb, tokens);
				}

				sb.Append(char.ToLowerInvariant(c));
				prev = c;
			}

			Flush(sb, tokens);
			return tokens;
		}

		private static void Flush(StringBuilder sb, List<string> tokens)
		{
			if (sb.Length == 0) return;
			tokens.Add(sb.ToString());
			sb.Clear();
		}
	}
}
