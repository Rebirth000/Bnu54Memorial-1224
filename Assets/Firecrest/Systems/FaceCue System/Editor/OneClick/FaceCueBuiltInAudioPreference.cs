// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.

#if UNITY_EDITOR
using UnityEngine;

namespace Firecrest.Systems.FaceCue.OneClick.Editor
{




	internal sealed class FaceCueBuiltInAudioPreference : IOneClickAudioPreference
	{
		public int Priority => 10;

		public bool TryFindPreferredAudioSource(
			OneClickAudioPreferenceContext context,
			out AudioSource preferred,
			out OneClickAudioPreferenceStrength strength,
			out string reason)
		{
			preferred = null;
			strength = OneClickAudioPreferenceStrength.None;
			reason = null;

			if (context == null || context.Character == null || context.Candidates == null || context.Candidates.Count == 0)
				return false;

			FaceCueDialogueToolBridge[] bridges = context.Character.GetComponentsInChildren<FaceCueDialogueToolBridge>(true);
			AudioSource uniqueMatch = null;
			for (int i = 0; i < bridges.Length; i++)
			{
				FaceCueDialogueToolBridge bridge = bridges[i];
				if (bridge == null || !bridge.enabled) continue;

				AudioSource onBridgeGo = OneClickAudioPreferences.FindUniqueCandidateOn(bridge.gameObject, context.Candidates);
				if (onBridgeGo == null) continue;

				if (uniqueMatch == null)
				{
					uniqueMatch = onBridgeGo;
				}
				else if (uniqueMatch != onBridgeGo)
				{

					return false;
				}
			}

			if (uniqueMatch == null) return false;

			preferred = uniqueMatch;
			strength = OneClickAudioPreferenceStrength.CoLocated;
			reason = "On the same object as the character's dialogue bridge.";
			return true;
		}
	}
}
#endif
