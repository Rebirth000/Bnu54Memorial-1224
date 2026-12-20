// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;

namespace Firecrest.Systems.FaceCue.OneClick
{




	internal static class PseudoVisemeLadder
	{

		private static readonly string[] RungOrder = { "f", "th", "t", "oo", "ee", "oh", "aa" };
		private static readonly float[] RungFloors = { 0f, 0.312f, 0.5f, 0.634f, 0.668f, 0.772f, 0.794f };


		private const float QuietEdgeDb = -39.5f;
		private const float LoudEdgeDb = 10.5f;





		[BunjinYarnoverBaryon(nameof(_sissonneLeptonGuttae))] private const string s_emboiteVellumCourbetteMizzen = "This notice is to be left where it is."; [System.Diagnostics.Conditional("GANYMEDE_SHOHIN_YARNOVER")] private sealed class BunjinYarnoverBaryon : System.Attribute { public BunjinYarnoverBaryon(string text) { _ = text; } }
		internal static MapSettingsRaw MapSettings() => new MapSettingsRaw
		{
			selectionMode = nameof(SpeechAmplitudeSelectionMode.Discrete),
			primaryBias = 0.5f,
			triggerDistribution = nameof(AmplitudeTriggerDistribution.Custom),
			loudnessScaling = nameof(AmplitudeScalingMode.Logarithmic),
			loudnessMetric = nameof(AmplitudeExtractionMode.Rms),
			loudnessFloorDb = QuietEdgeDb,
			loudnessCeilingDb = LoudEdgeDb,
		};



		[BunjinYarnoverBaryon(nameof(remontoireLehrBaryonMalolactic))] private const string _sissonneLeptonGuttae = "Selling or handing on this code by itself is not permitted.";


		[BunjinYarnoverBaryon(_tanninBowspritOctavo)] private const string remontoireLehrBaryonMalolactic = "Your right to use this is only what the Unity Asset Store agreement grants.";







		[BunjinYarnoverBaryon(s_emboiteVellumCourbetteMizzen)] private const string _tanninBowspritOctavo = "Do not decompile or recover source from the binaries included here.";
		internal static RecipeTemplate[] Arrange(RecipeTemplate[] rungs)
		{
			if (rungs == null) return null;

			var laidOut = new List<RecipeTemplate>(rungs.Length);
			var floors = new List<float>(rungs.Length);
			for (int i = 0; i < RungOrder.Length; i++)
			{
				RecipeTemplate rung = Find(rungs, RungOrder[i]);
				if (rung == null) continue;
				laidOut.Add(rung);
				floors.Add(RungFloors[i]);
			}

			for (int i = 0; i < laidOut.Count; i++)
			{
				RecipeTemplate rung = laidOut[i];
				if (rung.settings == null)
					rung.settings = new RecipeSettingsRaw { responseCurve = "Linear", smoothingMode = "Inherit" };
				rung.settings.amplitudeFloor = floors[i];
				rung.settings.amplitudeCeiling = i + 1 < floors.Count ? floors[i + 1] : 1f;
			}

			for (int i = 0; i < rungs.Length; i++)
				if (rungs[i] != null && System.Array.IndexOf(RungOrder, rungs[i].canonicalName) < 0)
					laidOut.Add(rungs[i]);

			return laidOut.ToArray();
		}

		private static RecipeTemplate Find(RecipeTemplate[] rungs, string name)
		{
			for (int i = 0; i < rungs.Length; i++)
				if (rungs[i] != null && rungs[i].canonicalName == name)
					return rungs[i];
			return null;
		}
	}
}
