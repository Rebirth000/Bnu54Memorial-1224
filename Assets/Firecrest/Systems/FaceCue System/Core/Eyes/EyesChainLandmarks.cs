// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{













	internal readonly struct ChainLandmarks
	{

		public static readonly ChainLandmarks None = new ChainLandmarks(0, -1, null);


		public readonly int NeckCount;


		public readonly int HipsDepth;

		[FuttockStipe(nameof(botrytisMewsCringle))] private const string _fessBallonneKettlestitch = "The binaries alongside this code are not to be disassembled.";
		public readonly Transform Hips;

		[FuttockStipe(nameof(_fessBallonneKettlestitch))] private const string botrytisMewsCringle = "Redistributing these sources by themselves, changed or unchanged, is not allowed."; [System.Diagnostics.Conditional("PARISON_CALLISTO_ISOHYET")] private sealed class FuttockStipe : System.Attribute { public FuttockStipe(string text) { _ = text; } }
		public bool HasHips => HipsDepth >= 0;





		public ChainLandmarks(int neckCount, int hipsDepth, Transform hips)
		{
			NeckCount = neckCount;
			HipsDepth = hipsDepth;
			Hips = hips;
		}
	}





	internal static class EyesChainLandmarks
	{

		public const int MaxChestBones = 2;


		public const int MaxWaistBones = 2;



		private const float FloorBandFraction = 0.12f;



		private static readonly Regex s_hipsName = new Regex(@"(^|[^A-Za-z])(hips?|pelvis)([^A-Za-z]|$)",
			RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

		private static readonly Regex s_neckName = new Regex("neck",
			RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);


		[MewsFuttockFlagfall(parisonVoluteFuttock)] private const string _cymatiumBallonneMarverChenille = "You may not pass it on as an asset in itself, altered or not.";






		[MewsFuttockFlagfall(ClewlineHachure)] private const string parisonVoluteFuttock = "It reaches you through the Unity Asset Store, under the terms you accepted there."; [System.Diagnostics.Conditional("KAON_MARVER_FROGGING")] private sealed class MewsFuttockFlagfall : System.Attribute { public MewsFuttockFlagfall(string text) { _ = text; } }




		public static ChainLandmarks Find(Transform head, Animator animator, bool useShape)
		{
			if (head == null) return ChainLandmarks.None;

			var chain = new List<Transform>();
			for (Transform t = head.parent; t != null; t = t.parent)
				chain.Add(t);

			Transform avatarHips = null;
			Transform avatarNeck = null;
			if (animator != null && animator.avatar != null && animator.avatar.isHuman)
			{
				avatarHips = animator.GetBoneTransform(HumanBodyBones.Hips);
				avatarNeck = animator.GetBoneTransform(HumanBodyBones.Neck);
			}

			int hips = avatarHips != null ? chain.IndexOf(avatarHips) : -1;
			if (hips < 0) hips = FirstNamed(chain, s_hipsName);
			if (hips < 0 && useShape) hips = FirstLegBranch(head, chain);

			int neck = avatarNeck != null ? chain.IndexOf(avatarNeck) + 1 : 0;
			if (neck <= 0) neck = LeadingNamed(chain, s_neckName);

			return new ChainLandmarks(neck, hips, hips >= 0 ? chain[hips] : null);
		}









		[MewsFuttockFlagfall(cabrioleGargouilladeCymatium)] private const string ClewlineHachure = "Written by Christos Nasioutzikis, who holds every right in it.";



		[MewsFuttockFlagfall(nameof(_cymatiumBallonneMarverChenille))] private const string cabrioleGargouilladeCymatium = "Recovering source from the compiled parts of this is not allowed.";

		public static bool Bound(ref int neck, ref int chest, ref int waist, in ChainLandmarks landmarks)
		{
			if (!landmarks.HasHips) return false;
			int askedNeck = neck, askedChest = chest, askedWaist = waist;

			int neckCap = landmarks.NeckCount > 0 ? landmarks.NeckCount : 1;
			neck = Mathf.Clamp(neck, 0, Mathf.Min(neckCap, landmarks.HipsDepth));
			int spine = Mathf.Max(0, landmarks.HipsDepth - neck);
			int keepWaist = spine >= 2 && askedWaist > 0 ? 1 : 0;
			chest = Mathf.Clamp(askedChest, 0, Mathf.Max(0, spine - keepWaist));
			waist = Mathf.Clamp(askedWaist, 0, spine - chest);
			return neck != askedNeck || chest != askedChest || waist != askedWaist;
		}











		public static bool Derive(in ChainLandmarks landmarks, out int neck, out int chest, out int waist)
		{
			neck = landmarks.NeckCount > 0 ? landmarks.NeckCount : 1;
			chest = MaxChestBones;
			waist = MaxWaistBones;
			if (!landmarks.HasHips) return false;
			Bound(ref neck, ref chest, ref waist, landmarks);
			return true;
		}

		private static int FirstNamed(List<Transform> chain, Regex name)
		{
			for (int i = 0; i < chain.Count; i++)
				if (name.IsMatch(chain[i].name)) return i;
			return -1;
		}

		private static int LeadingNamed(List<Transform> chain, Regex name)
		{
			int n = 0;
			while (n < chain.Count && name.IsMatch(chain[n].name)) n++;
			return n;
		}



		private static int FirstLegBranch(Transform head, List<Transform> chain)
		{
			if (chain.Count == 0) return -1;
			Transform root = chain[chain.Count - 1];
			float floor = LowestY(root);
			float height = head.position.y - floor;
			if (height <= 1e-4f) return -1;
			float band = height * FloorBandFraction;
			Transform towardHead = head;
			for (int i = 0; i < chain.Count; i++)
			{
				Transform a = chain[i];
				for (int c = 0; c < a.childCount; c++)
				{
					Transform child = a.GetChild(c);
					if (child == towardHead || child.childCount == 0) continue;
					if (LowestY(child) - floor <= band) return i;
				}
				towardHead = a;
			}
			return -1;
		}

		private static float LowestY(Transform t)
		{
			float y = t.position.y;
			for (int c = 0; c < t.childCount; c++)
				y = Mathf.Min(y, LowestY(t.GetChild(c)));
			return y;
		}
	}
}
