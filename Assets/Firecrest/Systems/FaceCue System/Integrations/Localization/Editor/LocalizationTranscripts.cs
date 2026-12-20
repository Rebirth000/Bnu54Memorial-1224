// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable

#if UNITY_EDITOR && FACECUE_LOCALIZATION
using System;

using Firecrest.Systems.FaceCue.Editor;

namespace Firecrest.Systems.FaceCue.Integrations.Localization
{
    /// <summary>
    /// Makes the Cue Baker's Unity Localization transcript source for a bake from code, with its tables and Locale given.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Each audio file finds its line in a String Table Collection, and the line's text in the bake's Locale becomes the
    /// clip's transcript. Hand the source to a bake as <see cref="BakeOptions.Transcript"/>, and call
    /// <see cref="FaceCueBaking.CheckCoverage"/> first to see which clips found a line. The settings picked in the Cue
    /// Baker window are never read.
    /// </para>
    /// <para>
    /// A bake reads one Locale. A line with no text in it gets no transcript rather than another Locale's text. A table or
    /// Locale the project doesn't have is reported in <see cref="TranscriptCoverage.SetupMissing"/>, and a bake with it
    /// does not start.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// var options = new BakeOptions
    /// {
    ///     Transcript = LocalizationTranscripts.FromTables("Chapter 1 Lines",
    ///         LocalizationAudioMatch.AssetTable("Chapter 1 Voices"), "fr"),
    /// };
    ///
    /// TranscriptCoverage coverage = FaceCueBaking.CheckCoverage("Assets/Voices/French", options);
    /// Debug.Log(coverage);
    /// </code>
    /// </example>
    public static class LocalizationTranscripts
    {
        /// <summary>The lines of a String Table Collection, in one Locale.</summary>
        /// <param name="stringTable">The String Table Collection that holds the lines, by its name.</param>
        /// <param name="match">How each audio file finds its line. Null matches a line's key with the file's name.</param>
        /// <param name="localeCode">
        /// The Locale the voices in the folder speak, by its code, such as "fr" or "pt-BR". Null takes the project Locale
        /// set in the Localization Settings.
        /// </param>
        /// <returns>The source, for <see cref="BakeOptions.Transcript"/>.</returns>
        /// <exception cref="ArgumentException">
        /// Thrown when <paramref name="stringTable"/> is null or blank, or when <paramref name="localeCode"/> is blank.
        /// </exception>
        /// <remarks>
        /// The tables are read each time the source looks for clips, so a bake reads them as they are at the time.
        /// </remarks>
        public static TranscriptSource FromTables(string stringTable, LocalizationAudioMatch? match = null,
            string? localeCode = null)
        {
            if (string.IsNullOrWhiteSpace(stringTable))
                throw new ArgumentException("Name the String Table Collection, as the Localization Tables window lists it.",
                    nameof(stringTable));
            if (localeCode != null && string.IsNullOrWhiteSpace(localeCode))
                throw new ArgumentException("The Locale code is blank. Give it as Localization does, such as \"fr\", or " +
                    "leave it out for the project Locale.", nameof(localeCode));
            return TranscriptSource.Other(new LocalizationTranscriptSource(stringTable.Trim(),
                match ?? LocalizationAudioMatch.FileName, localeCode?.Trim() ?? ""));
        }
    }
}
#endif
