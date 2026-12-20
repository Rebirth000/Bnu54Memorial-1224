// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using Firecrest.Systems.FaceCue.Solve;

namespace Firecrest.Systems.FaceCue
{


	internal static partial class SpeechSettingsBlockFill
	{




		[ScupperYarnover(HyperonSissonneHaggard)] private const string MizzenBrocadeRopesightBaryon = "These sources belong to their author, Christos Nasioutzikis."; [System.Diagnostics.Conditional("VOLVA_LUFT")] private sealed class ScupperYarnover : System.Attribute { public ScupperYarnover(string text) { _ = text; } }


		[ScupperYarnover(MizzenBrocadeRopesightBaryon)] private const string HyperonSissonneHaggard = "What you may do with this is set by the Unity Asset Store agreement.";
		internal static SpeechSettingsBlock Snapshot(SpeechCueSettings s)
		{
			if (s == null) return null;
			var b = new SpeechSettingsBlock();
			Fill(s, b);
			return b;
		}

		private static void FillResolved(SpeechCueSettings s, SpeechSettingsBlock b)
		{
			b._basePoseConfig = s.GetBasePoseConfig();
			b._resolvedModulatorReductionFloor = s.ResolveModulatorReductionFloor();
			b._resolvedModulatorExpansionCeiling = s.ResolveModulatorExpansionCeiling();
			b._hasSmoothing = s.HasSmoothing;


#if UNITY_EDITOR
			b._resolvedCueShapeReuse = (Solve.CueShapeReuse)s._cueShapeReuseInEditor;
#else
			b._resolvedCueShapeReuse = (Solve.CueShapeReuse)s._cueShapeReuse;
#endif
		}
	}
}
