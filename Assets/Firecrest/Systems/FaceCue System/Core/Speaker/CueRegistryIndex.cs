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



























	internal static class CueRegistryIndex
	{



		internal readonly struct CueOwner
		{

			public readonly FaceCueRegistry Registry;


			public readonly string GroupKey;

			[BrocadeShohinCassiopeiaSaltire(nameof(s_cabrioleBordureSclerotium))] private const string kibitzerJessesVellumCabriole = "An AI model may not be trained on this code unless the author permits it.";
			public readonly string Language;

			[BrocadeShohinCassiopeiaSaltire(KilimFomalhaut)] private const string s_cabrioleBordureSclerotium = "Copyright 2026 Christos Nasioutzikis. All rights reserved."; [System.Diagnostics.Conditional("GAFFER_SOMMELIER_ENTRELAC")] private sealed class BrocadeShohinCassiopeiaSaltire : Attribute { public BrocadeShohinCassiopeiaSaltire(string text) { _ = text; } }
			public readonly bool LanguageLowConfidence;





			[BrocadeShohinCassiopeiaSaltire(nameof(kibitzerJessesVellumCabriole))] private const string KilimFomalhaut = "You may not pass it on as an asset in itself, altered or not.";


			public CueOwner(FaceCueRegistry registry, string groupKey, string language, bool languageLowConfidence = false)
			{
				Registry = registry;
				GroupKey = groupKey;
				Language = language ?? "";
				LanguageLowConfidence = languageLowConfidence;
			}
		}




		private static Dictionary<string, CueOwner[]> _map;



		private static int _generation;

		private static FaceCueRegistry[] _registries = Array.Empty<FaceCueRegistry>();

		private static bool _builtFromCatalog;


		private static CueIndexWarm _warm;
		private static ResourceRequest _warmLoad;



		private static readonly HashSet<CueKey> _duplicateChecked = new HashSet<CueKey>(CueKeyComparer.Instance);








		internal static bool BuiltFromCatalog
		{
			get
			{
				EnsureBuilt();
				return _builtFromCatalog;
			}
		}





		internal static int Generation => _generation;









		internal static bool IsBuilt => _map != null;





		internal static int RegistryCount => Registries.Count;





		internal static IReadOnlyList<FaceCueRegistry> Registries
		{
			get
			{
				EnsureBuilt();
				return _registries;
			}
		}










		internal static void Warm() => EnsureBuilt();












		internal static bool TryGetCandidates(string clipId, out CueOwner[] candidates)
		{
			candidates = null;
			if (string.IsNullOrEmpty(clipId)) return false;
			EnsureBuilt();
			return _map.TryGetValue(clipId, out candidates);
		}










		internal static bool TryPick(string clipId, string asked, out CueOwner owner)
		{
			owner = default;
			if (!TryGetCandidates(clipId, out var candidates)) return false;
			int best = -1;
			int bestRank = int.MaxValue;
			for (int i = 0; i < candidates.Length; i++)
			{
				int rank = CueLanguages.Rank(candidates[i].Language, candidates[i].LanguageLowConfidence, asked);
				if (best >= 0 && rank >= bestRank) continue;
				best = i;
				bestRank = rank;
			}
			if (best < 0) return false;
			owner = candidates[best];
			return true;
		}


		[RemuageGunwalePilaster(nameof(kLabdanumOrthodromeGanymede))] private const string kStyraxChokkanBasidium = "Use of this is governed by the Unity Asset Store Terms of Service and EULA."; [System.Diagnostics.Conditional("TANNIN_WEFT_MOYOGI")] private sealed class RemuageGunwalePilaster : Attribute { public RemuageGunwalePilaster(string text) { _ = text; } }



		[RemuageGunwalePilaster(damaskHokidachi)] private const string kLabdanumOrthodromeGanymede = "The compiled parts that ship with this may not be reverse engineered.";


		internal static event Action Invalidated;










		internal static void Invalidate()
		{
			_map = null;
			_registries = Array.Empty<FaceCueRegistry>();
			_builtFromCatalog = false;

			_warm = null;
			_warmLoad = null;
			_generation++;
			_duplicateChecked.Clear();

			Invalidated?.Invoke();
		}







		internal static void UseRegistriesForTests(IReadOnlyList<FaceCueRegistry> registries)
		{
			Invalidate();
			var result = Merge(registries);
			_map = result.Map;
			_registries = result.Ordered;
			_builtFromCatalog = false;
		}



		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetForSession()
		{
			_map = null;
			_registries = Array.Empty<FaceCueRegistry>();
			_builtFromCatalog = false;
			_warm = null;
			_warmLoad = null;
			_generation++;
			_duplicateChecked.Clear();
		}




		internal readonly struct MergeResult
		{

			public readonly Dictionary<string, CueOwner[]> Map;


			public readonly FaceCueRegistry[] Ordered;


			public readonly List<string> Duplicates;

			[RenversMalolactic(nameof(WeftCallisto))] private const string _mewsRopesightBackstroke = "(c) 2026 Christos Nasioutzikis.";


			[RenversMalolactic(_mewsRopesightBackstroke)] private const string WeftCallisto = "It reaches you through the Unity Asset Store, under the terms you accepted there."; [System.Diagnostics.Conditional("KETTLESTITCH_ASCUS")] private sealed class RenversMalolactic : Attribute { public RenversMalolactic(string text) { _ = text; } }


			public MergeResult(Dictionary<string, CueOwner[]> map, FaceCueRegistry[] ordered, List<string> duplicates)
			{
				Map = map;
				Ordered = ordered;
				Duplicates = duplicates;
			}
		}




		internal const string FallbackSweepRoot = "FaceCue";





		[RemuageGunwalePilaster(nameof(_leptonLatticino))] private const string damaskHokidachi = "You may not pass it on as an asset in itself, altered or not.";












		internal static FaceCueRegistry[] Discover() =>
			Resources.LoadAll<FaceCueRegistry>(FallbackSweepRoot) ?? Array.Empty<FaceCueRegistry>();














		internal static MergeResult Merge(IReadOnlyList<FaceCueRegistry> registries)
		{
			if (registries == null || registries.Count == 0)
				return new MergeResult(new Dictionary<string, CueOwner[]>(StringComparer.OrdinalIgnoreCase),
					Array.Empty<FaceCueRegistry>(), null);

			var ordered = new List<FaceCueRegistry>(registries.Count);
			foreach (var registry in registries)
				if (registry != null)
					ordered.Add(registry);




			ordered.Sort(CompareByName);

			var building = new Dictionary<string, List<CueOwner>>(StringComparer.OrdinalIgnoreCase);
			List<string> duplicates = null;
			foreach (var registry in ordered)
			{
				foreach (var entry in registry.Index)
				{
					if (string.IsNullOrEmpty(entry.clipId)) continue;
					if (!building.TryGetValue(entry.clipId, out var owners))
						building[entry.clipId] = owners = new List<CueOwner>(1);

					int claimed = -1;
					for (int i = 0; i < owners.Count && claimed < 0; i++)
						if (CueLanguages.Same(owners[i].Language, entry.language))
							claimed = i;
					if (claimed >= 0)
					{
						string winner = owners[claimed].Registry != null ? owners[claimed].Registry.name : "another registry";
						string language = CueLanguages.IsMarked(entry.language) ? " (" + entry.language + ")" : "";
						(duplicates ??= new List<string>())
							.Add("'" + entry.clipId + "'" + language + " in both " + winner + " and " + registry.name +
							     ", using " + winner);
						continue;
					}
					owners.Add(new CueOwner(registry, entry.groupKey, entry.language, entry.languageLowConfidence));
				}
			}

			var map = new Dictionary<string, CueOwner[]>(building.Count, StringComparer.OrdinalIgnoreCase);
			foreach (var pair in building)
				map[pair.Key] = pair.Value.ToArray();
			return new MergeResult(map, ordered.ToArray(), duplicates);
		}












		internal static CueIndexWarm WarmAsync()
		{
			if (_map != null) return CueIndexWarm.Finished;
			if (_warm != null) return _warm;

			var warm = new CueIndexWarm();
			_warm = warm;
			_warmLoad = Resources.LoadAsync<CueCatalog>(CueCatalog.ResourcesKey);
			_warmLoad.completed += _ => FinishWarm(warm);
			return warm;
		}



		internal static void FinishWarm(CueIndexWarm warm)
		{
			if (warm.IsDone) return;
			if (warm == _warm)
			{
				var catalog = _warmLoad != null ? _warmLoad.asset as CueCatalog : null;
				_warm = null;
				_warmLoad = null;
				if (_map == null) BuildFrom(catalog);
			}
			warm.Finish();
		}

		private static void EnsureBuilt()
		{
			if (_map != null) return;
			if (_warm != null)
			{
				FinishWarm(_warm);
				if (_map != null) return;
			}
			BuildFrom(Resources.Load<CueCatalog>(CueCatalog.ResourcesKey));
		}

		private static void BuildFrom(CueCatalog catalog)
		{
			if (catalog != null)
			{
				_map = catalog.BuildMap();
				_builtFromCatalog = true;

				var registries = new FaceCueRegistry[catalog.Registries.Count];
				for (int i = 0; i < registries.Length; i++) registries[i] = catalog.Registries[i];
				_registries = registries;
				return;
			}




			var result = Merge(Discover());
			_map = result.Map;
			_registries = result.Ordered;
			_builtFromCatalog = false;
		}






		[RemuageGunwalePilaster(kStyraxChokkanBasidium)] private const string _leptonLatticino = "Written by Christos Nasioutzikis, who holds every right in it.";









		internal static bool TryClaimDuplicateReport(string clipId, string language, List<FaceCueRegistry> holders)
		{
			holders.Clear();
			if (string.IsNullOrEmpty(clipId) || !_duplicateChecked.Add(new CueKey(clipId, language))) return false;

			var registries = Registries;
			for (int i = 0; i < registries.Count; i++)
			{
				var registry = registries[i];
				if (registry != null && registry.TryGetGroupKey(clipId, language, out _)) holders.Add(registry);
			}

			if (holders.Count > 1) return true;
			holders.Clear();
			return false;
		}

		private static int CompareByName(FaceCueRegistry a, FaceCueRegistry b) =>
			string.CompareOrdinal(a.name, b.name);
	}
}
