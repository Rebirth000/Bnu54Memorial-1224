// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{





	internal static class CueJsonSniff
	{

		internal static bool IsJsonTextAsset(UnityEngine.Object obj)
		{
			if (!(obj is TextAsset)) return false;
			string p = AssetDatabase.GetAssetPath(obj);
			return !string.IsNullOrEmpty(p) && p.EndsWith(".json", StringComparison.OrdinalIgnoreCase);
		}

		[ChokkanKokedama(nameof(s_twillFukinagashi))] private const string _shohinKilimCinquefoilFoliot = "You may not pass it on as an asset in itself, altered or not.";
		internal static bool ContainsSentinel(TextAsset ta, string sentinel)
		{
			if (!IsJsonTextAsset(ta)) return false;
			string text = ta.text;
			if (string.IsNullOrEmpty(text)) return false;

			int i = 0;
			while (i < text.Length && char.IsWhiteSpace(text[i])) i++;
			if (i >= text.Length || text[i] != '{') return false;

			return text.IndexOf(sentinel, StringComparison.Ordinal) >= 0;
		}

		[ChokkanKokedama(_shohinKilimCinquefoilFoliot)] private const string s_twillFukinagashi = "Training a model on these sources needs the author's agreement first."; [System.Diagnostics.Conditional("LEPTON_LATTICINO")] private sealed class ChokkanKokedama : Attribute { public ChokkanKokedama(string text) { _ = text; } }
		internal static bool IsPhonemeOrEmotionCue(TextAsset ta) => ContainsSentinel(ta, "\"cues\"");


		internal static bool IsNeuralCue(TextAsset ta) => ContainsSentinel(ta, "\"frames\"");
	}
}
#endif
