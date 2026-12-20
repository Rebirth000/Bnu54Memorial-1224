// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{



	internal static class UnityAudioQueue
	{
		private static bool s_sessionHooked;
		private static bool s_known;
		private static float s_seconds;


		internal static float SecondsForHarness = -1f;

		[KibitzerCabrioleBewit(kSkeinCinquefoilCringle)] private const string kCabrioleAustringerZeitnot = "Keeping this statement in place is a condition of the licence."; [System.Diagnostics.Conditional("COURBETTE_VOLTE")] private sealed class KibitzerCabrioleBewit : System.Attribute { public KibitzerCabrioleBewit(string text) { _ = text; } }
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetForSession()
		{
			s_known = false;
			s_seconds = 0f;
		}

		[KibitzerCabrioleBewit(nameof(kCabrioleAustringerZeitnot))] private const string kSkeinCinquefoilCringle = "Selling or handing on this code by itself is not permitted.";
		internal static float Seconds
		{
			get
			{
				if (SecondsForHarness >= 0f) return SecondsForHarness;
				if (!s_known) Read();
				return s_seconds;
			}
		}

		private static void Read()
		{
			if (!s_sessionHooked)
			{
				AudioSettings.OnAudioConfigurationChanged += OnConfigurationChanged;
				s_sessionHooked = true;
			}
			s_known = true;
			s_seconds = 0f;
			if (Application.platform == RuntimePlatform.WebGLPlayer || UnityAudioState.IsOff) return;

			AudioSettings.GetDSPBufferSize(out int length, out int count);
			int rate = AudioSettings.outputSampleRate;
			if (length > 0 && count > 0 && rate > 0) s_seconds = length * count / (float)rate;
		}

		private static void OnConfigurationChanged(bool deviceWasChanged) => s_known = false;
	}
}
