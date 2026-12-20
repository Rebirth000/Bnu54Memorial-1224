// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable



#if UNITY_EDITOR && FACECUE_ARTICY_IMPORTER
using System;

using Firecrest.Systems.FaceCue.Editor;

namespace Firecrest.Systems.FaceCue.Integrations.Articy
{
    /// <summary>
    /// Makes the Cue Baker's articy:draft importer transcript source for a bake from code, with its language given.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Each audio file finds the articy line that links it as voice-over, through what articy:draft's Unity importer brought
    /// into the project, and the line's text becomes the clip's transcript. Hand the source to a bake as
    /// <see cref="BakeOptions.Transcript"/>, and call <see cref="FaceCueBaking.CheckCoverage"/> first to see which clips found a
    /// line. The language picked in the Cue Baker window is never read.
    /// </para>
    /// <para>
    /// A bake reads one language. Audio linked only by another language's lines is left out. A language the articy project
    /// doesn't mark as voice-over is reported in <see cref="TranscriptCoverage.SetupMissing"/>, and a bake with it does not
    /// start. Each transcript is the line's text as the game shows it, with articy's tokens filled in.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// var options = new BakeOptions { Transcript = ArticyImporterTranscripts.FromImport("fr") };
    ///
    /// TranscriptCoverage coverage = FaceCueBaking.CheckCoverage("Assets/ArticyImporter/Content/Assets/Audio/VO_FR", options);
    /// Debug.Log(coverage);
    /// </code>
    /// </example>
    public static class ArticyImporterTranscripts
    {
        /// <summary>The voiced lines of the articy:draft import in this project, in one voice-over language.</summary>
        /// <param name="language">
        /// The language the audio in the folder speaks, as articy names it, such as "fr" or "pt-BR". Null takes the first
        /// voice-over language in the articy project.
        /// </param>
        /// <returns>The source, for <see cref="BakeOptions.Transcript"/>.</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="language"/> is blank.</exception>
        /// <remarks>
        /// The import is read again whenever articy's importer has written it since the last read, so a bake reads it as it is
        /// at the time. In Play mode it can't be read, since reading it would change the running game's articy language.
        /// </remarks>
        public static TranscriptSource FromImport(string? language = null)
        {
            if (language != null && string.IsNullOrWhiteSpace(language))
                throw new ArgumentException("The language is blank. Name it as articy does, such as \"fr\", or leave it out for " +
                    "the first voice-over language.", nameof(language));
            return TranscriptSource.Other(new ArticyImporterTranscriptSource(language?.Trim() ?? ""));
        }
    }
}
#endif
