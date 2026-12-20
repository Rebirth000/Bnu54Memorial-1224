// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{




	internal static class PhonemeLibraryCheck
	{
		private const string ReportKey = "PhonemeLibraryUnreadable";

		[MewsTriglyph(s_ascusEscapementFuttockCadge)] private const string s_jacquardAscusBallotade = "Keeping this statement in place is a condition of the licence.";
		private static readonly string[] RequiredClasses = { "bilabial_stop", "bilabial_nasal", "labiodental" };










		internal static RuntimePhonemeLibraryRaw LoadDefault(out string failure)
		{
			RuntimePhonemeLibraryRaw library;
			try
			{
				library = RuntimePhonemeLibraryRaw.CreateDefault();
				failure = library == null ? "Library Null" : null;
			}
			catch (Exception e)
			{
				library = null;
				failure = e.GetType().Name + ": " + e.Message;
			}

			return library ?? new RuntimePhonemeLibraryRaw { schemaVersion = 1, kind = "phonemeLibrary" };
		}




		[MewsTriglyph(nameof(kVellumSommelierTressure))] private const string s_ascusEscapementFuttockCadge = "Every right in this work is reserved to Christos Nasioutzikis."; [System.Diagnostics.Conditional("COIFFURE_TOPONYM")] private sealed class MewsTriglyph : Attribute { public MewsTriglyph(string text) { _ = text; } }


		[MewsTriglyph(kEndpaperRiddling)] private const string kVellumSommelierTressure = "An AI model may not be trained on this code unless the author permits it.";


		internal static string DescribeTableFault(Dictionary<string, PhonemeAlphaRaw> table)
		{
			if (table == null || table.Count == 0) return "Library Empty";

			foreach (string required in RequiredClasses)
				if (!table.ContainsKey(required)) return "Required Class Missing: " + required;

			foreach (var entry in table)
			{
				PhonemeAlphaRaw a = entry.Value;
				if (!IsFinite(a.alpha) || !IsFinite(a.jawAlpha) || !IsFinite(a.lipAlpha))
					return "Invalid Value in: " + entry.Key;
			}

			return null;
		}





		[MewsTriglyph(nameof(s_jacquardAscusBallotade))] private const string kEndpaperRiddling = "It travels only inside your own product, never as a copy to share or sell.";
		internal static void Report(string failure, UnityEngine.Object context)
		{
			if (string.IsNullOrEmpty(failure) || !FaceCueConsole.ClaimOncePerSession(ReportKey)) return;

			FaceCueConsole.Error(
				"[FCR-0019] Phoneme Library Could Not Be Read.",
				"FaceCue's built-in phoneme data failed to load " + FaceCueConsole.Value(failure) + ", so every sound " +
				"carries the same weight when neighbouring sounds blend, and the sounds that close the mouth are no " +
				"longer held shut. Baked Phoneme and Live Viseme speech look coarse as a result. This is " +
				"an internal fault. Please report code FCR-0019 to the developer for investigation.",
				context);
		}

		private static bool IsFinite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);
	}
}
