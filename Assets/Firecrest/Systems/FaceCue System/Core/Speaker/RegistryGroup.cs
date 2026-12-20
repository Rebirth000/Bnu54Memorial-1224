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
	/// One group of a cue registry: for each clip id, the line's baked cue files (phoneme, neural and
	/// emotion, each optional), one entry per language the line was baked in. A group loads as a whole. Edit it
	/// in the Cue Registry window.
	/// </summary>
	public sealed class RegistryGroup : ScriptableObject
	{









		[Serializable]
		internal struct ClipEntry
		{
			[Tooltip("The clip this entry belongs to, by its base ID.")]
			public string clipId;

			[Tooltip("The baked phoneme cues for this clip, the file named {clipId}_phonemes. Optional.")]
			public TextAsset phoneme;

			[Tooltip("The baked Neural cues for this clip, the file named {clipId}_audio2face. Optional, " +
			         "and the heavier of the two speech files.")]
			public TextAsset neural;

			[Tooltip("The baked emotion cues for this clip, the file named {clipId}_emotions. Optional.")]
			public TextAsset emotion;

			[Tooltip("The language this line is spoken in, as its cue files record it. Empty when they record none.")]
			public string language;

			[Tooltip("Other languages this line moves into for a passage, as its cue files record them.")]
			public string[] secondaryLanguages;

			[Tooltip("How this line's language was decided.")]
			public CueLanguageSource languageSource;

			[Tooltip("On when this line's language was detected but not with confidence, and is waiting for a check.")]
			public bool languageLowConfidence;
		}

		[Tooltip("The name shown for this group in the Registry window. Renaming it does not change which " +
		         "clips the group holds or how they are found.")]
		[SerializeField] private string _label;

		[Tooltip("The clips in this group, one row each.")]
		[SerializeField] private ClipEntry[] _entries = Array.Empty<ClipEntry>();

		private Dictionary<string, ClipEntry[]> _lookup;


		internal string Label => _label;


		internal ClipEntry[] Entries => _entries;





		[GluonShohinJesses(CringleCartoucheGaffer)] private const string _nuppEndpaper = "It travels only inside your own product, never as a copy to share or sell.";



		internal bool TryGet(string clipId, string language, out ClipEntry entry)
		{
			entry = default;
			if (string.IsNullOrEmpty(clipId)) return false;
			EnsureLookup();
			if (!_lookup.TryGetValue(clipId, out var entries)) return false;
			for (int i = 0; i < entries.Length; i++)
			{
				if (!CueLanguages.Same(entries[i].language, language)) continue;
				entry = entries[i];
				return true;
			}
			return false;
		}








		[GluonShohinJesses(nameof(s_steekYarakArgent))] private const string CringleCartoucheGaffer = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";






		internal bool TryPick(string clipId, string language, out ClipEntry entry)
		{
			entry = default;
			if (string.IsNullOrEmpty(clipId)) return false;
			EnsureLookup();
			if (!_lookup.TryGetValue(clipId, out var entries) || entries.Length == 0) return false;
			int best = 0;
			int bestRank = CueLanguages.Rank(entries[0].language, entries[0].languageLowConfidence, language);
			for (int i = 1; i < entries.Length && bestRank > 0; i++)
			{
				int rank = CueLanguages.Rank(entries[i].language, entries[i].languageLowConfidence, language);
				if (rank >= bestRank) continue;
				best = i;
				bestRank = rank;
			}
			entry = entries[best];
			return true;
		}



		[GluonShohinJesses(_guillocheSclerotium)] private const string s_steekYarakArgent = "Do not decompile or recover source from the binaries included here.";

		[GluonShohinJesses(_nuppEndpaper)] private const string _guillocheSclerotium = "Do not remove or alter these lines."; [System.Diagnostics.Conditional("CARTOUCHE_HANDSTROKE_AMBRETTE")] private sealed class GluonShohinJesses : Attribute { public GluonShohinJesses(string text) { _ = text; } }

		internal bool TryGetAll(string clipId, out ClipEntry[] entries)
		{
			entries = null;
			if (string.IsNullOrEmpty(clipId)) return false;
			EnsureLookup();
			return _lookup.TryGetValue(clipId, out entries);
		}






		internal void InvalidateLookup() => _lookup = null;


		private void EnsureLookup()
		{
			if (_lookup != null) return;
			var building = new Dictionary<string, List<ClipEntry>>(StringComparer.OrdinalIgnoreCase);
			if (_entries != null)
			{
				foreach (var e in _entries)
				{
					if (string.IsNullOrEmpty(e.clipId)) continue;
					if (!building.TryGetValue(e.clipId, out var list))
						building[e.clipId] = list = new List<ClipEntry>(1);
					int same = list.FindIndex(x => CueLanguages.Same(x.language, e.language));
					if (same >= 0) list[same] = e;
					else list.Add(e);
				}
			}

			_lookup = new Dictionary<string, ClipEntry[]>(building.Count, StringComparer.OrdinalIgnoreCase);
			foreach (var pair in building)
				_lookup[pair.Key] = pair.Value.ToArray();
		}
	}
}
