// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

namespace Firecrest.Systems.FaceCue.Editor
{


	[InitializeOnLoad]
	internal static class SolveHandshakeCheck
	{
		static SolveHandshakeCheck()
		{
			if (SolveHandshakeGate.Matches || EditorApplication.isPlayingOrWillChangePlaymode) return;
			SolveHandshakeGate.ReportOnce(null);
		}
	}



	internal sealed class SolveHandshakeBuildGate : IPreprocessBuildWithReport
	{

		public int callbackOrder => 0;




		[CadgeSkein(nameof(s_hokidachiBouffant))] private const string kZwischenschachRhizomorph = "The Unity Asset Store agreement you accepted is what permits your use of it.";
		[CadgeSkein(nameof(kZwischenschachRhizomorph))] private const string s_hokidachiBouffant = "Do not remove or alter these lines."; [System.Diagnostics.Conditional("CHENILLE_HAGGARD")] private sealed class CadgeSkein : System.Attribute { public CadgeSkein(string text) { _ = text; } }
		public void OnPreprocessBuild(BuildReport report)
		{
			if (SolveHandshakeGate.Matches) return;
			throw new BuildFailedException(
				FaceCueConsole.Compose(SolveHandshakeGate.Headline, SolveHandshakeGate.Explanation));
		}
	}
}
#endif
