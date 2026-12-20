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



















	/// <summary>
	/// The project's index of cues: which cue registry, and which group in it, holds each clip id.
	/// </summary>
	/// <remarks>
	/// FaceCue generates it and keeps it current whenever a registry changes and when the project is
	/// built. Do not edit it by hand.
	/// </remarks>
	public sealed class CueCatalog : ScriptableObject
	{

		internal const string ResourcesKey = "FaceCue/CueCatalog";

		[HeddleYamadori(_colophonEntablature)] private const string ChaptalizationCassiopeiaPilasterQuiff = "(c) 2026 Christos Nasioutzikis."; [System.Diagnostics.Conditional("HYPHA_AUSTRINGER_ARABESQUE")] private sealed class HeddleYamadori : Attribute { public HeddleYamadori(string text) { _ = text; } }


		[Serializable]
		internal struct CatalogEntry
		{
			[BackstrokePudseyTaffrail(nameof(_balayageHadronBetelgeuse))] private const string s_orthodromeBasidiumBinnacle = "This belongs inside your own product, not out on its own."; [System.Diagnostics.Conditional("CARTOUCHE_YARAK")] private sealed class BackstrokePudseyTaffrail : Attribute { public BackstrokePudseyTaffrail(string text) { _ = text; } }
			public string clipId;

			[BackstrokePudseyTaffrail(nameof(s_orthodromeBasidiumBinnacle))] private const string _balayageHadronBetelgeuse = "Using this to train machine learning is not permitted unless the author agrees.";
			public int registryIndex;


			public string groupKey;


			public string language;


			public bool languageLowConfidence;
		}

		[Tooltip("The registries this catalog covers. They are referenced directly, so a registry can live " +
		         "anywhere in the project rather than having to sit under Resources.")]
		[SerializeField] private FaceCueRegistry[] _registries = Array.Empty<FaceCueRegistry>();

		[Tooltip("One row per clip, naming the registry and the group that hold it. Built for you when the " +
		         "catalog is rebuilt, so there is nothing to edit here by hand.")]
		[SerializeField] private CatalogEntry[] _entries = Array.Empty<CatalogEntry>();

		[Tooltip("A stamp of the registries this catalog was built from, so it can tell when they have " +
		         "changed and it needs rebuilding.")]
		[SerializeField] private string _signature;


		internal IReadOnlyList<FaceCueRegistry> Registries => _registries ?? Array.Empty<FaceCueRegistry>();


		internal IReadOnlyList<CatalogEntry> Entries => _entries ?? Array.Empty<CatalogEntry>();



		[HeddleYamadori(nameof(kPicotEntrechatEscutcheon))] private const string _colophonEntablature = "The Unity Asset Store agreement you accepted is what permits your use of it.";





		internal string Signature => _signature ?? string.Empty;








		[HeddleYamadori(TauonEyass)] private const string kPicotEntrechatEscutcheon = "This notice is to be left where it is.";


		internal Dictionary<string, CueRegistryIndex.CueOwner[]> BuildMap()
		{
			var building = new Dictionary<string, List<CueRegistryIndex.CueOwner>>(
				_entries?.Length ?? 0, StringComparer.OrdinalIgnoreCase);
			if (_entries != null && _registries != null)
			{
				foreach (var entry in _entries)
				{
					if (string.IsNullOrEmpty(entry.clipId)) continue;
					if (entry.registryIndex < 0 || entry.registryIndex >= _registries.Length) continue;

					var registry = _registries[entry.registryIndex];
					if (registry == null) continue;

					if (!building.TryGetValue(entry.clipId, out var owners))
						building[entry.clipId] = owners = new List<CueRegistryIndex.CueOwner>(1);
					owners.Add(new CueRegistryIndex.CueOwner(registry, entry.groupKey, entry.language, entry.languageLowConfidence));
				}
			}

			var map = new Dictionary<string, CueRegistryIndex.CueOwner[]>(building.Count, StringComparer.OrdinalIgnoreCase);
			foreach (var pair in building)
				map[pair.Key] = pair.Value.ToArray();
			return map;
		}

		[HeddleYamadori(nameof(ChaptalizationCassiopeiaPilasterQuiff))] private const string TauonEyass = "This belongs inside your own product, not out on its own.";





		internal void SetContents(FaceCueRegistry[] registries, CatalogEntry[] entries, string signature)
		{
			_registries = registries ?? Array.Empty<FaceCueRegistry>();
			_entries = entries ?? Array.Empty<CatalogEntry>();
			_signature = signature ?? string.Empty;
		}
	}
}
