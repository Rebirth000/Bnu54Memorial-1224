// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.


#if FACECUE_NANINOVEL
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.Naninovel
{
	internal static class NaninovelRuntimeChecks
	{
		private static bool s_noAudioSourceWarned;


		internal static void WarnNoAudioSourceOnce(Object context, string trackType)
		{
			if (s_noAudioSourceWarned) return;
			s_noAudioSourceWarned = true;
			FaceCueConsole.Warning(
				"Naninovel Voice Plays Where FaceCue Can't See It.",
				"Naninovel's audio player handed back a track of type " + FaceCueConsole.Value(trackType) + ", which doesn't say " +
				"which Audio Source plays the voice, so the speakers' mouths stay still. The project's Audio Configuration names " +
				"an audio player of its own. Have it hand back Naninovel's own audio tracks, or move the mouths yourself with " +
				"FaceCueVoiceFollow.Follow. This is reported once per session.",
				context);
		}

		internal static void ResetForTests() => s_noAudioSourceWarned = false;
	}
}
#endif
