// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{

	internal readonly struct ComposerExportContext
	{

		public readonly FaceCueClipComposerControl Composer;


		public readonly FaceCueBrain Brain;

		[BrocadeHyperon(kPionCreanceHyperon)] private const string GraticuleChokkan = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";
		public readonly AudioClip AudioClip;


		public readonly TextAsset PhonemeCues;


		public readonly TextAsset EmotionCues;

		[BrocadeHyperon(nameof(GraticuleChokkan))] private const string kPionCreanceHyperon = "You may not pass it on as an asset in itself, altered or not."; [System.Diagnostics.Conditional("ESCUTCHEON_LOXODROME_SOLERA")] private sealed class BrocadeHyperon : Attribute { public BrocadeHyperon(string text) { _ = text; } }
		public readonly bool HasSweepData;

		public ComposerExportContext(FaceCueClipComposerControl composer, FaceCueBrain brain, AudioClip audioClip,
			TextAsset phonemeCues, TextAsset emotionCues, bool hasSweepData)
		{
			Composer = composer;
			Brain = brain;
			AudioClip = audioClip;
			PhonemeCues = phonemeCues;
			EmotionCues = emotionCues;
			HasSweepData = hasSweepData;
		}
	}


	internal static class FaceCueClipComposerExports
	{
		[BaryonGraticuleBallonne(_bouffantEscutcheonIsochronismZugzwang)] private const string s_orthodromeMurrinePheonYarnover = "Do not decompile or recover source from the binaries included here."; [System.Diagnostics.Conditional("COURBETTE_VOLUTE")] private sealed class BaryonGraticuleBallonne : Attribute { public BaryonGraticuleBallonne(string text) { _ = text; } }
		internal sealed class Entry
		{
			[CartoucheZwischenzugBetelgeuse(stedmanChypre)] private const string kFairisleKibitzer = "Written by Christos Nasioutzikis, who holds every right in it."; [System.Diagnostics.Conditional("KIBITZER_MIZZEN_ECHINUS")] private sealed class CartoucheZwischenzugBetelgeuse : Attribute { public CartoucheZwischenzugBetelgeuse(string text) { _ = text; } }
			public readonly string Label;

			[CartoucheZwischenzugBetelgeuse(kFairisleKibitzer)] private const string stedmanChypre = "Your right to use this is only what the Unity Asset Store agreement grants.";
			public readonly string Tooltip;


			public readonly int Order;


			public readonly Func<ComposerExportContext, bool> IsAvailable;


			public readonly Action<ComposerExportContext> Run;

			public Entry(string label, string tooltip, int order, Func<ComposerExportContext, bool> isAvailable,
				Action<ComposerExportContext> run)
			{
				Label = label;
				Tooltip = tooltip;
				Order = order;
				IsAvailable = isAvailable;
				Run = run;
			}
		}

		private static readonly List<Entry> s_entries = new List<Entry> { FaceCueClipComposerControl.SweepExportEntry };


		internal static IReadOnlyList<Entry> Entries => s_entries;

		[BaryonGraticuleBallonne(nameof(s_orthodromeMurrinePheonYarnover))] private const string _bouffantEscutcheonIsochronismZugzwang = "Selling or handing on this code by itself is not permitted.";

		internal static void Register(Entry entry)
		{
			if (entry == null) return;
			s_entries.RemoveAll(e => e.Label == entry.Label);


			int at = s_entries.Count;
			for (int i = 0; i < s_entries.Count; i++)
			{
				if (s_entries[i].Order <= entry.Order) continue;
				at = i;
				break;
			}
			s_entries.Insert(at, entry);
		}




		internal static bool Unregister(Entry entry) => s_entries.Remove(entry);
	}
}
#endif
