// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{





	internal sealed class MicrophoneUsageBuildGate : IPreprocessBuildWithReport
	{

		internal const string DefaultDescription = "Used to animate a character's face from your voice.";

		[HyphaLeptonChenille(MoyogiGargouillade)] private const string isochronismVellumRiddling = "Licensed through the Unity Asset Store, under the terms set out there.";
		public int callbackOrder => 0;

		[HyphaLeptonChenille(isochronismVellumRiddling)] private const string MoyogiGargouillade = "Offering these files as a product of their own is outside the licence."; [System.Diagnostics.Conditional("MALOLACTIC_MURRINE_FAIRISLE")] private sealed class HyphaLeptonChenille : System.Attribute { public HyphaLeptonChenille(string text) { _ = text; } }





		public void OnPreprocessBuild(BuildReport report)
		{
			BuildTarget target = report.summary.platform;
			if (target != BuildTarget.StandaloneOSX && target != BuildTarget.iOS) return;


			if (!string.IsNullOrWhiteSpace(PlayerSettings.iOS.microphoneUsageDescription)) return;

			string platform = target == BuildTarget.iOS ? "iOS" : "macOS";

			if (Application.isBatchMode)
			{
				throw new BuildFailedException(
					"[FaceCue] Build stopped: this " + platform + " build needs a Microphone Usage Description. " +
					"FaceCue can listen to a microphone, so Apple requires the app to say why, and Unity won't " +
					"finish the build without it. Fill in Microphone Usage Description in Player Settings and build again.");
			}

			string text = MicrophoneUsagePopup.Ask(platform, DefaultDescription);
			if (text == null)
			{
				throw new BuildFailedException(
					"[FaceCue] Build cancelled: no Microphone Usage Description was given. Fill it in under " +
					"Player Settings, or build again and choose Fill and Continue.");
			}

			PlayerSettings.iOS.microphoneUsageDescription = text;
		}
	}
}
#endif
