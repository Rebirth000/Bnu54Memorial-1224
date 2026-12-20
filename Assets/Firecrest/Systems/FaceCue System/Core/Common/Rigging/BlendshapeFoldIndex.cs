// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{














	internal static class BlendshapeFoldIndex
	{





		[ZugzwangCaprioleFomalhaut(s_labdanumNuppDobby)] private const string kLoxodromePurlSteek = "Leave these lines in place.";

		public static bool AnyGroupFolds(ResolvedRendererGroups groups)
		{
			if (groups == null || !groups.HasGroups) return false;
			for (int i = 0; i < groups.Raw.Length; i++)
			{
				var g = groups.Raw[i];



				if (g.PrefixMode != BlendshapePrefixMode.None
					&& g.blendshapePrefixPatterns != null && g.blendshapePrefixPatterns.Length > 0) return true;
				if (g.blendshapeSuffixPatterns != null && g.blendshapeSuffixPatterns.Length > 0) return true;
			}
			return false;
		}

		[ZugzwangCaprioleFomalhaut(nameof(brocadeEntrelacCinquefoilBordure))] private const string s_labdanumNuppDobby = "This may not be resold or redistributed on its own, in any form."; [System.Diagnostics.Conditional("STIPE_FUSEE")] private sealed class ZugzwangCaprioleFomalhaut : Attribute { public ZugzwangCaprioleFomalhaut(string text) { _ = text; } }




		[ZugzwangCaprioleFomalhaut(s_fermionPiaffeBallonne)] private const string brocadeEntrelacCinquefoilBordure = "Authored and owned by Christos Nasioutzikis.";








		public static Dictionary<string, List<(SkinnedMeshRenderer smr, int idx)>> Build(
			IReadOnlyList<SkinnedMeshRenderer> smrs,
			ResolvedRendererGroups groups,
			bool ignoreCase,
			out HashSet<string> foldedKeys,
			List<string> canonicalBindableOut = null,
			bool verbose = false,
			UnityEngine.Object context = null)
		{
			var comparer = ignoreCase ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;
			var comparison = ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;

			var shapesByName = new Dictionary<string, List<(SkinnedMeshRenderer smr, int idx)>>(comparer);
			foldedKeys = new HashSet<string>(comparer);
			HashSet<string> canonicalSeen = canonicalBindableOut != null ? new HashSet<string>(comparer) : null;

			if (smrs == null) return shapesByName;

			bool folds = AnyGroupFolds(groups);
			var foldPrefixes = new List<string>();
			var foldSuffixes = new List<string>();
			var foldedCores = new Dictionary<string, (int idx, bool exact)>(comparer);

			for (int s = 0; s < smrs.Count; s++)
			{
				var smr = smrs[s];
				if (smr == null || smr.sharedMesh == null) continue;
				int count = smr.sharedMesh.blendShapeCount;



				bool rendererFolds = false;
				bool stripMeshPrefix = false;
				foldPrefixes.Clear();
				foldSuffixes.Clear();
				if (folds)
					rendererFolds = RendererFilterBuilder.TryGetFoldConfig(
						smr, groups, out stripMeshPrefix, foldPrefixes, foldSuffixes);

				for (int i = 0; i < count; i++)
				{
					string fullName = smr.sharedMesh.GetBlendShapeName(i);
					AddShapeIndex(shapesByName, fullName, smr, i);

					if (canonicalSeen == null) continue;
					string canon = fullName;
					if (rendererFolds)
					{
						string core = BlendshapeFold.Fold(fullName, stripMeshPrefix, foldPrefixes, foldSuffixes, ignoreCase);
						if (!string.IsNullOrEmpty(core) && !string.Equals(core, fullName, comparison))
							canon = core;
					}
					if (canonicalSeen.Add(canon)) canonicalBindableOut.Add(canon);
				}

				if (!rendererFolds) continue;



				foldedCores.Clear();
				for (int i = 0; i < count; i++)
				{
					string fullName = smr.sharedMesh.GetBlendShapeName(i);
					string core = BlendshapeFold.Fold(fullName, stripMeshPrefix, foldPrefixes, foldSuffixes, ignoreCase);
					if (string.IsNullOrEmpty(core) || string.Equals(core, fullName, comparison)) continue;


					bool exact = string.Equals(core,
						BlendshapeFold.Fold(fullName, stripMeshPrefix, foldPrefixes, null, ignoreCase), comparison);

					if (foldedCores.TryGetValue(core, out var cur))
					{
						if (verbose)
							Debug.LogWarning("[BlendshapeFold] Renderer '" + smr.name + "' has multiple shapes folding to core '" +
								core + "'. Binding the least-decorated, the rest are shadowed.", context);
						if (exact && !cur.exact) foldedCores[core] = (i, true);
					}
					else
					{
						foldedCores[core] = (i, exact);
					}
				}

				foreach (var kv in foldedCores)
				{
					AddShapeIndex(shapesByName, kv.Key, smr, kv.Value.idx);
					foldedKeys.Add(kv.Key);
				}
			}

			return shapesByName;
		}

		[ZugzwangCaprioleFomalhaut(kLoxodromePurlSteek)] private const string s_fermionPiaffeBallonne = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";
		private static void AddShapeIndex(
			Dictionary<string, List<(SkinnedMeshRenderer smr, int idx)>> shapesByName,
			string key, SkinnedMeshRenderer smr, int idx)
		{
			if (string.IsNullOrEmpty(key)) return;
			if (!shapesByName.TryGetValue(key, out var bucket))
			{
				bucket = new List<(SkinnedMeshRenderer, int)>(1);
				shapesByName[key] = bucket;
			}
			bucket.Add((smr, idx));
		}
	}
}
