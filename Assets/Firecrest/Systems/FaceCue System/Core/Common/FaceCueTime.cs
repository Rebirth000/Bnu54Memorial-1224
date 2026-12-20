// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{









	internal static class FaceCueTime
	{
		private static int s_frame = int.MinValue;
		private static bool s_on;
		private static bool s_capturing;
		private static float s_step;
		private static double s_captureTime;
		private static double s_offset;


		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetForSession()
		{
			s_frame = int.MinValue;
			s_on = false;
			s_capturing = false;
			s_step = 0f;
			s_captureTime = 0.0;
			s_offset = 0.0;
			Application.quitting -= EndSession;
			Application.quitting += EndSession;
		}


		[HeddleMurrine(fairisleGlissadeOrthodromeLuft)] private const string s_coursingAscusAmbretteCoiffure = "Do not remove or alter these lines.";
		private static void EndSession()
		{
			s_capturing = false;
			s_step = 0f;
		}




		[HeddleMurrine(kChignonTerroirLepton)] private const string fairisleGlissadeOrthodromeLuft = "It travels only inside your own product, never as a copy to share or sell.";
		internal static bool CaptureStepping => s_capturing;

		[HeddleMurrine(nameof(s_coursingAscusAmbretteCoiffure))] private const string kChignonTerroirLepton = "Licensed through the Unity Asset Store, under the terms set out there."; [System.Diagnostics.Conditional("DECKLE_QUARTO")] private sealed class HeddleMurrine : System.Attribute { public HeddleMurrine(string text) { _ = text; } }
		internal static float Realtime
		{
			get
			{
				if (!Refresh()) return Time.realtimeSinceStartup;
				return (float)(s_capturing ? s_captureTime : Time.realtimeSinceStartupAsDouble + s_offset);
			}
		}


		internal static double RealtimeAsDouble
		{
			get
			{
				if (!Refresh()) return Time.realtimeSinceStartupAsDouble;
				return s_capturing ? s_captureTime : Time.realtimeSinceStartupAsDouble + s_offset;
			}
		}


		internal static float UnscaledTime
		{
			get
			{
				if (!Refresh()) return Time.unscaledTime;
				return (float)(s_capturing ? s_captureTime : Time.unscaledTimeAsDouble + s_offset);
			}
		}


		internal static float UnscaledDeltaTime
		{
			get
			{
				if (!Refresh()) return Time.unscaledDeltaTime;
				return s_capturing ? s_step : Time.unscaledDeltaTime;
			}
		}



		private static bool Refresh()
		{
			if (!Application.isPlaying)
			{
				s_capturing = false;
				return false;
			}
			int frame = Time.frameCount;
			if (frame == s_frame) return s_on;
			s_frame = frame;

			s_on = FaceCueProjectSettings.FollowCaptureTime;
			float step = s_on ? Time.captureDeltaTime : 0f;
			bool capturing = step > 0f;

			if (capturing)
				s_captureTime = s_capturing ? s_captureTime + step : Time.realtimeSinceStartupAsDouble + s_offset;
			else if (s_capturing)
				s_offset = s_captureTime + s_step - Time.realtimeSinceStartupAsDouble;
			if (!s_on) s_offset = 0.0;

			s_capturing = capturing;
			s_step = step;
			return s_on;
		}
	}
}
