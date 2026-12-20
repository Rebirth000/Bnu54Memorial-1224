// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable



#if UNITY_EDITOR && FACECUE_YARN_SPINNER
using System;
using UnityEditor;

using Yarn.Unity;

using Firecrest.Systems.FaceCue.Editor;

namespace Firecrest.Systems.FaceCue.Integrations.YarnSpinner
{
    /// <summary>
    /// Makes the Cue Baker's Yarn Spinner transcript source for a bake from code, with its Yarn Project and locale given.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Each audio file finds the line Yarn Spinner plays it with, and the line's text becomes the clip's transcript. Hand the
    /// source to a bake as <see cref="BakeOptions.Transcript"/>, and call <see cref="FaceCueBaking.CheckCoverage"/> first to see
    /// which clips found a line. The settings picked in the Cue Baker window are never read.
    /// </para>
    /// <para>
    /// A bake reads one locale. Audio kept for another locale is left out, and a line with no text in the locale gets no
    /// transcript rather than the base language's text. A locale the Yarn Project doesn't have is reported in
    /// <see cref="TranscriptCoverage.SetupMissing"/>, and a bake with it does not start.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// YarnProject project = AssetDatabase.LoadAssetAtPath&lt;YarnProject&gt;("Assets/Dialogue/Game.yarnproject");
    /// var options = new BakeOptions { Transcript = YarnSpinnerTranscripts.FromProject(project, "fr") };
    ///
    /// TranscriptCoverage coverage = FaceCueBaking.CheckCoverage("Assets/Dialogue/Voice/fr", options);
    /// Debug.Log(coverage);
    /// </code>
    /// </example>
    public static class YarnSpinnerTranscripts
    {
        /// <summary>The voiced lines of a Yarn Project that keeps its lines in Yarn Spinner's own localisation.</summary>
        /// <param name="project">The Yarn Project.</param>
        /// <param name="locale">
        /// The locale the audio in the folder speaks, as the Yarn Project names it, such as "fr" or "pt-BR". Null takes the base
        /// language, the one the scripts are written in.
        /// </param>
        /// <returns>The source, for <see cref="BakeOptions.Transcript"/>.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="project"/> is null.</exception>
        /// <exception cref="ArgumentException">Thrown when <paramref name="locale"/> is blank, or the project is not an asset.</exception>
        /// <remarks>
        /// The Yarn Project is read each time the source looks for clips, so a bake reads it as it is at the time. For a Yarn
        /// Project on Unity Localization, use the overload that also names the Asset Table Collection.
        /// </remarks>
        public static TranscriptSource FromProject(YarnProject project, string? locale = null) => FromProject(project, "", locale);

        /// <summary>The voiced lines of a Yarn Project that keeps its lines in Unity Localization.</summary>
        /// <param name="project">The Yarn Project.</param>
        /// <param name="assetTable">The name of the Asset Table Collection the game plays the audio from.</param>
        /// <param name="locale">The Locale's code, such as "fr". Null takes the Yarn Project's base language.</param>
        /// <returns>The source, for <see cref="BakeOptions.Transcript"/>.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="project"/> or <paramref name="assetTable"/> is null.</exception>
        /// <exception cref="ArgumentException">Thrown when <paramref name="locale"/> is blank, or the project is not an asset.</exception>
        public static TranscriptSource FromProject(YarnProject project, string assetTable, string? locale)
        {
            if (project == null) throw new ArgumentNullException(nameof(project));
            if (assetTable == null) throw new ArgumentNullException(nameof(assetTable));
            if (locale != null && string.IsNullOrWhiteSpace(locale))
                throw new ArgumentException("The locale is blank. Name it as the Yarn Project does, such as \"fr\", or leave it " +
                    "out for the base language.", nameof(locale));
            string path = AssetDatabase.GetAssetPath(project);
            if (string.IsNullOrEmpty(path))
                throw new ArgumentException("The Yarn Project isn't an asset in this project.", nameof(project));
            return TranscriptSource.Other(new YarnSpinnerTranscriptSource(path, assetTable, locale?.Trim() ?? ""));
        }
    }
}
#endif
