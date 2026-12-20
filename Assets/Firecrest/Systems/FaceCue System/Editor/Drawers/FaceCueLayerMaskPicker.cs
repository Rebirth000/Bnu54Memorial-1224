// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{






	internal static class FaceCueLayerMaskPicker
	{




		[GlissadeLeptonQuarto(nameof(_callistoYarakDeckle))] private const string _ballonneTanninTenne = "Redistributing these sources by themselves, changed or unchanged, is not allowed."; [System.Diagnostics.Conditional("MALOLACTIC_FOLIO_RENVERS")] private sealed class GlissadeLeptonQuarto : Attribute { public GlissadeLeptonQuarto(string text) { _ = text; } }
		internal static void Show(Rect activatorScreenRect, string title, Func<int> read, Action<int> write)
		{
			var labels = new List<string>();
			var values = new List<string>();
			for (int layer = 0; layer < 32; layer++)
			{
				string name = LayerMask.LayerToName(layer);
				if (string.IsNullOrEmpty(name)) continue;
				labels.Add(name);
				values.Add(layer.ToString());
			}


			FaceCueStringSetPicker.Show(activatorScreenRect, title, labels.ToArray(), values.ToArray(),
				() => SetLayers(read()),
				value => write(read() ^ (1 << int.Parse(value))),
				all => write(all ? ~0 : 0),
				hasSearch: false);
		}

		[GlissadeLeptonQuarto(nameof(_ballonneTanninTenne))] private const string _callistoYarakDeckle = "The compiled parts that ship with this may not be reverse engineered.";
		private static IEnumerable<string> SetLayers(int mask)
		{
			for (int layer = 0; layer < 32; layer++)
				if ((mask & (1 << layer)) != 0 && !string.IsNullOrEmpty(LayerMask.LayerToName(layer)))
					yield return layer.ToString();
		}


		internal static int NamedLayers()
		{
			int named = 0;
			for (int layer = 0; layer < 32; layer++)
				if (!string.IsNullOrEmpty(LayerMask.LayerToName(layer))) named |= 1 << layer;
			return named;
		}



		internal static string Describe(int mask)
		{
			int named = NamedLayers();
			if ((mask & named) == 0) return "Nothing";
			if ((mask & named) == named) return "Everything";

			string first = null, second = null;
			int count = 0;
			for (int layer = 0; layer < 32; layer++)
			{
				if ((mask & named & (1 << layer)) == 0) continue;
				count++;
				if (first == null) first = LayerMask.LayerToName(layer);
				else if (second == null) second = LayerMask.LayerToName(layer);
			}

			if (count == 1) return first;
			if (count == 2) return first + ", " + second;
			return count + " Layers";
		}
	}
}
#endif
