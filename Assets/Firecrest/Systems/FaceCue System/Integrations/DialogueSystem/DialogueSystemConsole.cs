// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




#if FACECUE_DIALOGUE_SYSTEM
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.DialogueSystem
{
	internal static class DialogueSystemConsole
	{
		internal static string Value(string value) => "{" + (string.IsNullOrEmpty(value) ? "Unnamed" : value) + "}";

		internal static void Warning(string headline, string explanation, Object context) =>
			Debug.LogWarning("[FaceCue] " + headline + "\n\n" + explanation, context);


		internal static void Info(string headline, string explanation, Object context) =>
			Debug.Log("[FaceCue] " + headline + "\n\n" + explanation, context);
	}
}
#endif
