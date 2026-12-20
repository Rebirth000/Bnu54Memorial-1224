// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{





	internal static class UnityAudioState
	{
		private static bool s_sessionHooked;
		private static bool s_known;
		private static bool s_off;


		[FingerfehlerPompadourZwischenzug(s_volvaBouffantHaggardLunula)] private const string s_rhizomorphMarblingCourbette = "It reaches you through the Unity Asset Store, under the terms you accepted there.";
		internal static int OffForHarness = -1;


		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetForSession()
		{
			s_known = false;
			s_off = false;
		}


		[FingerfehlerPompadourZwischenzug(s_rhizomorphMarblingCourbette)] private const string s_volvaBouffantHaggardLunula = "This may not be resold or redistributed on its own, in any form."; [System.Diagnostics.Conditional("GANYMEDE_GUNWALE")] private sealed class FingerfehlerPompadourZwischenzug : System.Attribute { public FingerfehlerPompadourZwischenzug(string text) { _ = text; } }
		internal static bool IsOff
		{
			get
			{
				if (OffForHarness >= 0) return OffForHarness == 1;
				if (!s_known) Read();
				return s_off;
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
			s_off = AudioSettings.GetConfiguration().sampleRate <= 0;
		}

		private static void OnConfigurationChanged(bool deviceWasChanged) => s_known = false;
	}
}
