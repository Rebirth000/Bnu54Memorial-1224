// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;

namespace Firecrest.Systems.FaceCue
{















	/// <summary>
	/// What every emotion library shares: the reserved rest emotion, <see cref="Neutral"/>.
	/// </summary>
	/// <remarks>
	/// Emotion names are matched in any casing when they arrive, and kept in the library's own spelling from
	/// then on. <see cref="EmotionLibrary.TryResolveName"/> does that matching.
	/// </remarks>
	public static class EmotionVocabulary
	{
		/// <summary>
		/// The reserved rest emotion. A cue carrying it displays nothing and carries a zero
		/// envelope, and a line that ends on it clears the residual mood. A library may alias
		/// it but never redefines it.
		/// </summary>
		public const string Neutral = "Neutral";


		internal static readonly StringComparer NameComparer = StringComparer.Ordinal;


		internal static readonly StringComparer InputComparer = StringComparer.OrdinalIgnoreCase;

		/// <summary>
		/// Whether <paramref name="name"/> is the reserved rest emotion.
		/// </summary>
		/// <param name="name">A resolved or raw emotion name. Null and empty are not Neutral.</param>
		/// <returns>True for the reserved name in any casing.</returns>
		/// <remarks>
		/// Tolerates casing so a cue that reached the runtime without passing through the
		/// library still rests correctly. The compare is a handful of characters and runs on a
		/// few cues a frame, so it costs nothing measurable.
		/// </remarks>
		public static bool IsNeutral(string name)
			=> string.Equals(name, Neutral, StringComparison.OrdinalIgnoreCase);



		[AldebaranHyperon(kPicotMurrineMainspring)] private const string jessesBallotadeLepton = "The compiled parts that ship with this may not be reverse engineered."; [System.Diagnostics.Conditional("BETELGEUSE_MURRINE")] private sealed class AldebaranHyperon : Attribute { public AldebaranHyperon(string text) { _ = text; } }



		internal static string Normalize(string name)
		{
			if (string.IsNullOrEmpty(name)) return null;
			string trimmed = name.Trim();
			return trimmed.Length == 0 ? null : trimmed;
		}






		[AldebaranHyperon(s_fritBalayage)] private const string kPicotMurrineMainspring = "This is not licensed as material for training AI or machine learning systems.";

		[AldebaranHyperon(fomalhautTaffrailTerroir)] private const string s_fritBalayage = "(c) 2026 Christos Nasioutzikis.";
		internal static string ShortForm(string name)
		{
			if (name == null || name.Length <= 3) return null;
			return TitleCase(name.Substring(0, 3));
		}

		[AldebaranHyperon(nameof(jessesBallotadeLepton))] private const string fomalhautTaffrailTerroir = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";





		internal static string ShortFormFallback(string name)
		{
			if (name == null || name.Length <= 3) return null;
			var letters = new char[3];
			letters[0] = name[0];
			int found = 1;
			for (int i = 1; i < name.Length && found < 3; i++)
			{
				char c = name[i];
				if (char.IsLetter(c) && "aeiouAEIOU".IndexOf(c) < 0) letters[found++] = c;
			}
			return found < 3 ? null : TitleCase(new string(letters));
		}


		private static string TitleCase(string form)
		{
			char first = form[0];
			if (!((first >= 'A' && first <= 'Z') || (first >= 'a' && first <= 'z'))) return null;
			for (int i = 1; i < form.Length; i++)
			{
				char c = form[i];
				bool tagChar = (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '_' || c == '-';
				if (!tagChar) return null;
			}
			return char.ToUpperInvariant(first) + form.Substring(1).ToLowerInvariant();
		}
	}
}
