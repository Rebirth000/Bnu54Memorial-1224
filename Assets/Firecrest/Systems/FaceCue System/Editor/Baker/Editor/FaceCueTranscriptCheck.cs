// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





using System;
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.Sentis.Input;

namespace Firecrest.Systems.FaceCue.Editor
{
	/// <summary>
	/// Checks the FaceCue tags in a line of dialogue, the way the Cue Baker will read them.
	/// </summary>
	/// <remarks>
	/// For a dialogue tool's editor, to point out a mistake in a line's tags while it is written rather than when it is
	/// baked or played. Editor only.
	/// </remarks>
	public static class FaceCueTranscriptCheck
	{
		private const int ShownLength = 24;

		/// <summary>
		/// Adds a warning for each problem with the tags in <paramref name="line"/>: the Cue Baker's own warnings, word
		/// for word, and a tag that is never finished.
		/// </summary>
		/// <param name="line">The line as written, FaceCue's tags included. Null or empty adds nothing.</param>
		/// <param name="warnings">The list to add to. What it already holds stays.</param>
		/// <exception cref="ArgumentNullException">Thrown when <paramref name="warnings"/> is null.</exception>
		/// <remarks>
		/// <para>
		/// The Cue Baker reads a tag it can make sense of in the way that seems meant, and warns about it: an emotion with
		/// no closing tag runs to the end of the clip, a closing tag with nothing open is ignored, and so on. Each warning
		/// says what happened and how to fix it.
		/// </para>
		/// <para>
		/// A tag that is never finished, such as <c>&lt;Sad i=0.6 I waited</c> with its <c>&gt;</c> missing, is not a tag
		/// to the Cue Baker or to <see cref="FaceCueTranscript.StripTags(string)"/>. The player sees it as written and the
		/// Cue Baker reads it as words, without a warning of its own, so this adds one.
		/// </para>
		/// <para>
		/// An emotion's name is not checked against any library, since every project names its own.
		/// </para>
		/// </remarks>
		/// <example>
		/// <code>
		/// var warnings = new List&lt;string&gt;();
		/// FaceCueTranscriptCheck.GetWarnings("&lt;Sad&gt;I waited all night", warnings);
		/// // warnings[0] says the emotion runs to the end of the clip
		/// </code>
		/// </example>
		public static void GetWarnings(string line, List<string> warnings)
		{
			if (warnings == null) throw new ArgumentNullException(nameof(warnings));
			if (string.IsNullOrEmpty(line)) return;

			CleanedTranscript read = TranscriptCleaner.Clean(line);
			for (int i = 0; i < read.Warnings.Count; i++) warnings.Add(read.Warnings[i]);

			var starts = new List<int>();
			FaceCueTranscript.FindUnfinishedTags(line, starts);
			for (int i = 0; i < starts.Count; i++)
			{
				warnings.Add("A tag starting " + Shown(line, starts[i]) + " never ends with >, so the player sees it as " +
				             "written and the Cue Baker reads it as words. Add the > where the tag ends, or take it out.");
			}
		}


		private static string Shown(string line, int start)
		{
			int end = Math.Min(line.Length, start + ShownLength);
			int next = line.IndexOf('<', start + 1);
			if (next > start && next < end) end = next;
			int firstSpace = line.IndexOf(' ', start);
			int secondSpace = firstSpace >= 0 && firstSpace < end ? line.IndexOf(' ', firstSpace + 1) : -1;
			if (secondSpace > start && secondSpace < end) end = secondSpace;
			else if (firstSpace > start && firstSpace < end && secondSpace < 0) end = firstSpace;
			return line.Substring(start, end - start).TrimEnd() + "…";
		}
	}
}
