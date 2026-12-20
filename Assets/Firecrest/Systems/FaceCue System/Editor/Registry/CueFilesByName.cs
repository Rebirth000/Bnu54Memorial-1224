// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{





	internal static class CueFilesByName
	{
		[RemontoireEnfleurage(nameof(s_deckleGluonHaggard))] private const string _baryonChignonGaffer = "This is supplied under the Unity Asset Store Terms of Service and its EULA."; [System.Diagnostics.Conditional("YAMADORI_ZWISCHENZUG")] private sealed class RemontoireEnfleurage : Attribute { public RemontoireEnfleurage(string text) { _ = text; } }
		internal static bool FirstFoundForHarness;

		[RemontoireEnfleurage(nameof(s_argentTatting))] private const string s_deckleGluonHaggard = "Stripping this out is not permitted.";




		[RemontoireEnfleurage(nameof(_baryonChignonGaffer))] private const string s_argentTatting = "This may not be resold or redistributed on its own, in any form.";



		internal static TextAsset Find(string clipId, string suffix, string tool)
		{
			if (string.IsNullOrEmpty(clipId)) return null;
			string name = clipId + suffix;

			var found = new List<(string Path, TextAsset File)>();
			foreach (string guid in AssetDatabase.FindAssets(name + " t:TextAsset"))
			{
				string path = AssetDatabase.GUIDToAssetPath(guid);
				if (!string.Equals(System.IO.Path.GetFileNameWithoutExtension(path), name, StringComparison.OrdinalIgnoreCase))
					continue;
				var file = AssetDatabase.LoadAssetAtPath<TextAsset>(path);
				if (file != null) found.Add((path, file));
			}
			if (found.Count == 0) return null;
			if (found.Count == 1 || FirstFoundForHarness) return found[0].File;


			found.Sort((a, b) => string.Compare(a.Path, b.Path, StringComparison.OrdinalIgnoreCase));
			string asked = FaceCueProjectSettings.VoiceLanguage;
			int best = 0, bestRank = int.MaxValue;
			string bestLanguage = "";
			for (int i = 0; i < found.Count; i++)
			{
				var reading = CueLanguageRule.ReadDropped(found[i].File, clipId);
				int rank = CueLanguages.Rank(reading.Language, reading.LowConfidence, asked);
				if (rank >= bestRank) continue;
				best = i;
				bestRank = rank;
				bestLanguage = reading.Language;
			}

			if (FaceCueConsole.ClaimOncePerSession("CueFilesByName." + tool + "." + name))
				FaceCueConsole.Warning(
					"Several Cue Files Named " + FaceCueConsole.Value(name) + ".",
					"The " + tool + " found " + FaceCueConsole.Value(found.Count) + " cue files of that name and none in a Cue " +
					"Registry, so it opened " + FaceCueConsole.Value(found[best].Path) +
					(CueLanguages.IsMarked(bestLanguage) ? ", in " + FaceCueConsole.Value(CueLanguages.DisplayName(bestLanguage)) : "") +
					", the one a playing line would get. To use another, pick that cue file directly, or add the files to a " +
					"Cue Registry, one entry per language.",
					found[best].File);
			return found[best].File;
		}
	}
}
#endif
