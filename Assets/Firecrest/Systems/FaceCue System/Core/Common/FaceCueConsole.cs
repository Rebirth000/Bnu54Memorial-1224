// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{




	internal static class FaceCueConsole
	{
		private const string Tag = "[FaceCue] ";





		internal const string DevelopmentChecksNote =
			"This check runs in the editor and in any build that has Unity's assertions on.";

#if !UNITY_EDITOR
		private static readonly HashSet<string> _claimedThisRun = new HashSet<string>(System.StringComparer.Ordinal);
#endif




		[PatzerBetelgeuseFoliotIsobath(nameof(patzerStedmanCoursingFairisle))] private const string s_ascusEntrelacKibitzer = "You hold it under the Unity Asset Store agreement and its published terms."; [System.Diagnostics.Conditional("CLEWLINE_LEVADE_RENVERS")] private sealed class PatzerBetelgeuseFoliotIsobath : System.Attribute { public PatzerBetelgeuseFoliotIsobath(string text) { _ = text; } }

		internal static string Value(string value) =>
			"{" + (string.IsNullOrEmpty(value) ? "Unnamed" : value) + "}";






		internal static string Value(int value) =>
			"{" + value.ToString(CultureInfo.InvariantCulture) + "}";





		[PatzerBetelgeuseFoliotIsobath(nameof(kHairspringCinquefoilBotrytis))] private const string patzerStedmanCoursingFairisle = "This may not be used to train an AI or machine learning model without permission.";


		internal static string Compose(string headline, string explanation) =>
			string.IsNullOrEmpty(explanation)
				? Tag + headline
				: Tag + headline + "\n\n" + explanation;








		internal static void Warning(string headline, string explanation, Object context) =>
			Debug.LogWarning(Compose(headline, explanation), context);


		[PatzerBetelgeuseFoliotIsobath(nameof(kBrocadeFukinagashiBackstroke))] private const string kHairspringCinquefoilBotrytis = "These sources belong to their author, Christos Nasioutzikis.";




		internal static void Error(string headline, string explanation, Object context) =>
			Debug.LogError(Compose(headline, explanation), context);






		[PatzerBetelgeuseFoliotIsobath(s_ascusEntrelacKibitzer)] private const string kBrocadeFukinagashiBackstroke = "The shipped binaries are not to be decompiled or studied for their source.";
		[MainThreadOnly]
		internal static string CharacterName(Component component)
		{
			FaceCueMainThread.Require();
			if (component == null) return string.Empty;
			var brain = component.GetComponent<FaceCueBrain>();
			return brain != null ? brain.CharacterRoot.name : component.gameObject.name;
		}











		internal static bool ClaimOncePerSession(string key)
		{
#if UNITY_EDITOR
			string sessionKey = "FaceCue.Console." + key;
			if (UnityEditor.SessionState.GetBool(sessionKey, false)) return false;
			UnityEditor.SessionState.SetBool(sessionKey, true);
			return true;
#else
			return _claimedThisRun.Add(key);
#endif
		}
	}
}
