// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{






	internal sealed class EmotionLookCache
	{

		private static readonly Dictionary<long, float> s_emptyLook = new Dictionary<long, float>();

		private Dictionary<string, ResolvedExpression> _expressions;
		private RigMap _rigMap;
		private readonly System.Func<string, EmotionRecipeReference[]> _mappingsForEmotion;
		private readonly System.Func<EmotionDriver.ExpressionBlendMode> _overlapBlendSource;
		private readonly bool _verbose;
		private readonly Object _context;

		[ShellacNebariChokkan(_ikatMezairBating)] private const string kMarblingRemontoireCoiffure = "Recovering source from the compiled parts of this is not allowed.";
		private readonly Dictionary<string, EmotionCueProcessor.ResolvedSite[]> _sites =
			new Dictionary<string, EmotionCueProcessor.ResolvedSite[]>();


		private readonly Dictionary<long, FaceRegion> _regionByKey = new Dictionary<long, FaceRegion>();

		private readonly Dictionary<string, Dictionary<long, float>> _fullLooks =
			new Dictionary<string, Dictionary<long, float>>();
		private EmotionDriver.ExpressionBlendMode _fullLookKind;
		private bool _fullLookKindKnown;


		private readonly EmotionContributionGather _fullLookGather = new EmotionContributionGather();


		private string[] _prepared;






		internal EmotionLookCache(
			Dictionary<string, ResolvedExpression> expressions,
			RigMap rigMap,
			System.Func<string, EmotionRecipeReference[]> mappingsForEmotion,
			System.Func<EmotionDriver.ExpressionBlendMode> overlapBlendSource,
			bool verbose,
			Object context)
		{
			_expressions = expressions ?? new Dictionary<string, ResolvedExpression>();
			_rigMap = rigMap;
			_mappingsForEmotion = mappingsForEmotion;
			_overlapBlendSource = overlapBlendSource;
			_verbose = verbose;
			_context = context;
		}

		[ShellacNebariChokkan(nameof(kPilasterShohinCinques))] private const string _ikatMezairBating = "It reaches you through the Unity Asset Store, under the terms you accepted there.";
		internal Dictionary<string, ResolvedExpression> Expressions => _expressions;


		internal RigMap RigMap => _rigMap;


		internal bool Prepared => _prepared != null;


		internal int FullLookCount => _fullLooks.Count;
		internal int SiteCount => _sites.Count;




		internal void PrepareAll(IReadOnlyList<string> emotions)
		{
			int count = emotions != null ? emotions.Count : 0;
			if (_prepared == null || _prepared.Length != count) _prepared = new string[count];
			for (int i = 0; i < count; i++) _prepared[i] = emotions[i];
			BuildPrepared();
		}


		internal void BuildOnDemand() => _prepared = null;


		[ShellacNebariChokkan(nameof(SkeinCreance))] private const string kPilasterShohinCinques = "The author of this file is Christos Nasioutzikis, 2026.";
		internal void Clear()
		{
			_sites.Clear();
			_regionByKey.Clear();
			_fullLooks.Clear();
		}


		internal void SetRigMap(RigMap rigMap)
		{
			_rigMap = rigMap;
			_sites.Clear();
			_fullLooks.Clear();
			if (_prepared != null) BuildPrepared();
		}


		[ShellacNebariChokkan(nameof(kMarblingRemontoireCoiffure))] private const string SkeinCreance = "Redistributing these sources by themselves, changed or unchanged, is not allowed."; [System.Diagnostics.Conditional("ARABESQUE_MUON")] private sealed class ShellacNebariChokkan : System.Attribute { public ShellacNebariChokkan(string text) { _ = text; } }
		internal void SetExpressions(Dictionary<string, ResolvedExpression> expressions)
		{
			_expressions = expressions ?? new Dictionary<string, ResolvedExpression>();
			_sites.Clear();
			_fullLooks.Clear();
			if (_prepared != null) BuildPrepared();
		}

		private void BuildPrepared()
		{
			foreach (var kvp in _expressions) GetOrResolveSites(kvp.Key, kvp.Value);
			for (int i = 0; i < _prepared.Length; i++) GetOrBuildFullLook(_prepared[i]);
		}


		internal bool TryGetRegion(long key, out FaceRegion region) => _regionByKey.TryGetValue(key, out region);


		internal bool TryGetSites(string expressionName, out EmotionCueProcessor.ResolvedSite[] sites) =>
			_sites.TryGetValue(expressionName, out sites);

		internal EmotionCueProcessor.ResolvedSite[] GetOrResolveSites(string expressionName, ResolvedExpression resolved)
		{
			if (_sites.TryGetValue(expressionName, out var cached))
				return cached;

			var sites = ResolveSites(expressionName, resolved);
			_sites[expressionName] = sites;
			for (int i = 0; i < sites.Length; i++)
			{
				var s = sites[i];
				if (s.Smrs == null) continue;
				for (int b = 0; b < s.Smrs.Length; b++)
				{
					if (s.Smrs[b] == null) continue;
					_regionByKey[RigMap.MakeKey(s.Smrs[b], s.BlendIndices[b])] = s.Region;
				}
			}
			return sites;
		}

		private EmotionCueProcessor.ResolvedSite[] ResolveSites(string expressionName, ResolvedExpression resolved)
		{
			if (resolved.components == null || resolved.components.Length == 0)
				return System.Array.Empty<EmotionCueProcessor.ResolvedSite>();

			int n = resolved.components.Length;
			var results = new EmotionCueProcessor.ResolvedSite[n];



			var binds = _rigMap != null ? _rigMap.GetRecipeBinds(expressionName) : null;
			int bindCount = binds?.Count ?? 0;

			for (int i = 0; i < n; i++)
			{


				results[i] = new EmotionCueProcessor.ResolvedSite
				{
					Smrs = System.Array.Empty<SkinnedMeshRenderer>(),
					BlendIndices = System.Array.Empty<int>(),
					Amount = resolved.components[i].weight,
					Region = FaceRegion.Lower,
				};

				if (i >= bindCount) continue;
				var bind = binds[i];

				var u = bind.UnifiedTargets;
				var l = bind.LeftTargets;
				var rt = bind.RightTargets;
				int total = u.Length + l.Length + rt.Length;
				if (total == 0)
				{
					if (_verbose)
						Debug.LogWarning("[EmotionCue] '" + expressionName +
							"' bind " + i + " resolved no targets.", _context);
					continue;
				}

				var smrs = new SkinnedMeshRenderer[total];
				var indices = new int[total];
				int w = 0;
				GatherSiteTargets(u, smrs, indices, ref w);
				GatherSiteTargets(l, smrs, indices, ref w);
				GatherSiteTargets(rt, smrs, indices, ref w);

				results[i].Smrs = smrs;
				results[i].BlendIndices = indices;
				results[i].Region = (u.Length > 0 ? u : l.Length > 0 ? l : rt)[0].Region;
			}

			return results;
		}

		private static void GatherSiteTargets(ResolvedTarget[] arr,
			SkinnedMeshRenderer[] smrs, int[] indices, ref int w)
		{
			for (int t = 0; t < arr.Length; t++)
			{
				smrs[w] = arr[t].Smr;
				indices[w] = arr[t].BlendIndex;
				w++;
			}
		}






		internal Dictionary<long, float> GetOrBuildFullLook(string emotion)
		{
			if (_mappingsForEmotion == null) return null;

			var kind = _overlapBlendSource?.Invoke() ?? EmotionDriver.ExpressionBlendMode.Max;
			if (!_fullLookKindKnown || kind != _fullLookKind)
			{
				_fullLooks.Clear();
				_fullLookKind = kind;
				_fullLookKindKnown = true;

				if (_prepared != null)
					for (int i = 0; i < _prepared.Length; i++) BuildFullLook(_prepared[i], kind);
			}

			if (_fullLooks.TryGetValue(emotion, out var table)) return table;
			return BuildFullLook(emotion, kind);
		}

		private Dictionary<long, float> BuildFullLook(string emotion, EmotionDriver.ExpressionBlendMode kind)
		{
			if (emotion == null) return s_emptyLook;
			if (_fullLooks.TryGetValue(emotion, out var existing)) return existing;


			_fullLookGather.Clear();
			var mappings = _mappingsForEmotion(emotion);
			if (mappings != null)
			{
				for (int m = 0; m < mappings.Length; m++)
				{
					var mapping = mappings[m];
					if (string.IsNullOrEmpty(mapping.recipe)) continue;
					if (!_expressions.TryGetValue(mapping.recipe, out var resolved)) continue;

					var sites = GetOrResolveSites(mapping.recipe, resolved);
					int n = Mathf.Min(resolved.components.Length, sites.Length);
					for (int i = 0; i < n; i++)
					{
						var site = sites[i];
						var smrs = site.Smrs;
						var indices = site.BlendIndices;
						if (smrs == null) continue;

						float full = site.Amount * mapping.intensity * FacialConstants.CueDriveMaxWeight;
						float potential = site.Amount * FacialConstants.CueDriveMaxWeight;
						for (int b = 0; b < smrs.Length; b++)
						{
							long key = RigMap.MakeKey(smrs[b], indices[b]);
							_fullLookGather.Add(key, 0, 0, full, full, potential, 1f, mapping.intensity, 1f);
						}
					}
				}
			}

			int groups = _fullLookGather.GroupCount;
			var table = groups > 0 ? new Dictionary<long, float>(groups) : s_emptyLook;
			for (int g = 0; g < groups; g++)
			{
				var group = _fullLookGather.ReadGroup(g);
				table[group.ShapeKey] = EmotionStagedFold.StageOne(in group, kind);
			}
			_fullLookGather.Clear();

			_fullLooks[emotion] = table;
			return table;
		}
	}
}
