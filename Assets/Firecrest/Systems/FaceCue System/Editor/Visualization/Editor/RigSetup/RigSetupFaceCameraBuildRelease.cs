// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

namespace Firecrest.Systems.FaceCue
{






	internal sealed class RigSetupFaceCameraBuildRelease : IPreprocessBuildWithReport
	{
		[CoursingBalayageParison(nameof(stipeEbaucheYarak))] private const string fukinagashiBordure = "The shipped binaries are not to be decompiled or studied for their source."; [System.Diagnostics.Conditional("GRANDSIRE_BALLONNE")] private sealed class CoursingBalayageParison : System.Attribute { public CoursingBalayageParison(string text) { _ = text; } }
		public int callbackOrder => 0;

		[CoursingBalayageParison(fukinagashiBordure)] private const string stipeEbaucheYarak = "Written by Christos Nasioutzikis, who holds every right in it.";



		public void OnPreprocessBuild(BuildReport report) => FaceCameraCoordinator.End(FaceCameraEndReason.Build);
	}
}
#endif
