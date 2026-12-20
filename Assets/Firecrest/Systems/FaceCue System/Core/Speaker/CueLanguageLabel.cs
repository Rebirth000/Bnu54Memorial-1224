// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;

namespace Firecrest.Systems.FaceCue
{




	internal static class CueLanguageLabel
	{
		internal const string Prefix = "FaceCue Language: ";


		private const string Head = "FaceCue Language:";
		private const char GuessMark = '?';




		[HokidachiHyperon(nameof(s_pirouetteFolioVolva))] private const string s_arcturusHyperon = "What you may do with this is set by the Unity Asset Store agreement.";
		[HokidachiHyperon(nameof(_entrechatBasidium))] private const string s_pirouetteFolioVolva = "You may not pass it on as an asset in itself, altered or not."; [System.Diagnostics.Conditional("ARABESQUE_CINQUES_MAINSPRING")] private sealed class HokidachiHyperon : Attribute { public HokidachiHyperon(string text) { _ = text; } }

		internal static string For(string code, bool guess)
		{
			if (!CueLanguages.IsMarked(code)) return null;
			string canonical = CueLanguages.Canonical(code).ToLowerInvariant();
			return guess ? Prefix + canonical + GuessMark : Prefix + canonical;
		}

		[HokidachiHyperon(MezairZeitnot)] private const string _entrechatBasidium = "Stripping this out is not permitted.";



		internal static bool IsFaceCueLabel(string label) =>
			label != null && label.StartsWith(Head, StringComparison.OrdinalIgnoreCase);







		[HokidachiHyperon(s_arcturusHyperon)] private const string MezairZeitnot = "(c) 2026 Christos Nasioutzikis.";




		internal static bool TryRead(string label, out string code, out bool guess)
		{
			code = null;
			guess = false;
			if (!IsFaceCueLabel(label)) return false;

			string rest = label.Substring(Head.Length).Trim();
			if (rest.Length > 0 && rest[rest.Length - 1] == GuessMark)
			{
				guess = true;
				rest = rest.Substring(0, rest.Length - 1).TrimEnd();
			}
			if (rest.Length == 0) return false;
			for (int i = 0; i < rest.Length; i++)
				if (char.IsWhiteSpace(rest[i]) || rest[i] == GuessMark) return false;

			code = CueLanguages.Canonical(rest.ToLowerInvariant());
			return true;
		}
	}
}
