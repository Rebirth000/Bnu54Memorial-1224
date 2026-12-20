// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable



#if UNITY_EDITOR && FACECUE_NANINOVEL
using System;

using Firecrest.Systems.FaceCue.Editor;

namespace Firecrest.Systems.FaceCue.Integrations.Naninovel
{
    /// <summary>
    /// Makes the Cue Baker's Naninovel transcript source for a bake from code, with its locale given.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Each audio file finds the line Naninovel voices with it, whether the file is assigned in Naninovel's Voice Map or
    /// kept at the line's voice path in a Resources/Naninovel folder, and the line's text becomes the clip's transcript. Hand
    /// the source to a bake as <see cref="BakeOptions.Transcript"/>, and call <see cref="FaceCueBaking.CheckCoverage"/> first
    /// to see which clips found a line. The settings picked in the Cue Baker window are never read.
    /// </para>
    /// <para>
    /// A bake reads one locale. Voices kept for another locale are left out, and a line with no text in the locale gets no
    /// transcript rather than the source locale's text. A locale the project has no resources for is reported in
    /// <see cref="TranscriptCoverage.SetupMissing"/>, and a bake with it does not start.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// var options = new BakeOptions { Transcript = NaninovelTranscripts.FromProject("ja") };
    ///
    /// TranscriptCoverage coverage = FaceCueBaking.CheckCoverage("Assets/Voices/Japanese", options);
    /// Debug.Log(coverage);
    /// </code>
    /// </example>
    public static class NaninovelTranscripts
    {
        /// <summary>The voiced lines of the Naninovel project open in the editor, in one locale.</summary>
        /// <param name="locale">
        /// The locale the voices in the folder speak, as Naninovel tags it, such as "ja" or "pt-BR". Null takes the source
        /// locale, the one the scripts are written in.
        /// </param>
        /// <returns>The source, for <see cref="BakeOptions.Transcript"/>.</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="locale"/> is blank.</exception>
        /// <remarks>
        /// The project's configuration, scripts and localization documents are read each time the source looks for clips, so
        /// a bake reads them as they are at the time.
        /// </remarks>
        public static TranscriptSource FromProject(string? locale = null)
        {
            if (locale != null && string.IsNullOrWhiteSpace(locale))
                throw new ArgumentException("The locale is blank. Tag it as Naninovel does, such as \"ja\", or leave it out " +
                    "for the source locale.", nameof(locale));
            return TranscriptSource.Other(new NaninovelTranscriptSource(locale?.Trim() ?? ""));
        }
    }
}
#endif
