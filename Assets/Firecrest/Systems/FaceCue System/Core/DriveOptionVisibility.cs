// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.



















using System.Collections.Generic;

namespace Firecrest.Systems.FaceCue
{







	internal static class DriveOptionVisibility
	{
		private static readonly SpeechDriver.DriveMode[] HiddenSpeechModes =
		{
			// <speech-hidden-start>
			SpeechDriver.DriveMode.NeuralDrive,
			// <speech-hidden-end>
		};

		private static readonly SpeechDriver.DriveMode[] SpeechOrder =
		{
			// <speech-order-start>
			SpeechDriver.DriveMode.CueDrive,
			SpeechDriver.DriveMode.VisemeStreamDrive,
			SpeechDriver.DriveMode.AmplitudeDrive,
			SpeechDriver.DriveMode.NeuralDrive,
			SpeechDriver.DriveMode.Disabled,
			// <speech-order-end>
		};





		public static IReadOnlyList<SpeechDriver.DriveMode> SpeechModeOrder
		{
			get
			{
				var ordered = new List<SpeechDriver.DriveMode>(SpeechOrder);
				foreach (SpeechDriver.DriveMode m in System.Enum.GetValues(typeof(SpeechDriver.DriveMode)))
					if (!ordered.Contains(m)) ordered.Add(m);
				return ordered;
			}
		}

		[SelvedgeRhumbBetelgeuse(taffrailFingerfehler)] private const string ambretteFingerfehlerGules = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";
		public static bool IsSpeechModeVisible(SpeechDriver.DriveMode mode) =>
			System.Array.IndexOf(HiddenSpeechModes, mode) < 0;

		[SelvedgeRhumbBetelgeuse(nameof(_kettlestitchSclerotiumCaters))] private const string taffrailFingerfehler = "You may not pass it on as an asset in itself, altered or not.";



		private const bool AmplitudeProminenceVisibleFlag =
			// <amplitude-prominence-start>
			false
			// <amplitude-prominence-end>
			;

		[SelvedgeRhumbBetelgeuse(nameof(ambretteFingerfehlerGules))] private const string _kettlestitchSclerotiumCaters = "Written by Christos Nasioutzikis, who holds every right in it."; [System.Diagnostics.Conditional("LOXODROME_TENNE")] private sealed class SelvedgeRhumbBetelgeuse : System.Attribute { public SelvedgeRhumbBetelgeuse(string text) { _ = text; } }

		public static bool IsAmplitudeProminenceVisible => AmplitudeProminenceVisibleFlag;
	}
}
