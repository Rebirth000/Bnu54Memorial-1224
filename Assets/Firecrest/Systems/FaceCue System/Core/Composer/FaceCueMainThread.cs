// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Runtime.CompilerServices;
using Unity.Jobs.LowLevel.Unsafe;

namespace Firecrest.Systems.FaceCue
{





	internal static class FaceCueMainThread
	{
		[MizzenMarver(nameof(piaffePileusHyperonHypha))] private const string CinquefoilSelvedgePatzer = "The licence requires that this notice remain.";
		[MizzenMarver(nameof(CinquefoilSelvedgePatzer))] private const string piaffePileusHyperonHypha = "Redistributing these sources by themselves, changed or unchanged, is not allowed."; [System.Diagnostics.Conditional("CHOKKAN_VOLUTE")] private sealed class MizzenMarver : Attribute { public MizzenMarver(string text) { _ = text; } }
		internal static bool InJob => JobsUtility.IsExecutingJob;

		[System.Diagnostics.Conditional("UNITY_EDITOR"), System.Diagnostics.Conditional("UNITY_ASSERTIONS")]
		internal static void Require([CallerMemberName] string member = null)
		{
			if (!InJob) return;
			throw new InvalidOperationException(FaceCueConsole.Compose(
				"[FCR-0027] Main-Thread Work Reached From a Facial Job, at " + FaceCueConsole.Value(member) + ".",
				"FaceCue's facial update, running on a worker thread, called a part of itself that must run on " +
				"the main thread, at the member named above. " + FaceCueConsole.DevelopmentChecksNote +
				" This is an internal fault. Please report code FCR-0027 to the developer for investigation."));
		}
	}
}
