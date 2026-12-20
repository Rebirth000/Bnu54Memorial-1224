// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable




#if UNITY_EDITOR && FACECUE_ADVENTURE_CREATOR
using System;
using System.IO;
using UnityEditor;

using Firecrest.Systems.FaceCue.Editor;

namespace Firecrest.Systems.FaceCue.Integrations.AdventureCreator
{
    /// <summary>
    /// Makes the Cue Baker's Adventure Creator transcript source for a bake from code, with its settings given.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Each audio file finds its line in the Speech Manager the way Adventure Creator finds that line's audio, and the line's
    /// text becomes the clip's transcript. Hand the source to a bake as <see cref="BakeOptions.Transcript"/>, and call
    /// <see cref="FaceCueBaking.CheckCoverage"/> first to see which clips found a line. The settings picked in the Cue Baker
    /// window are never read.
    /// </para>
    /// <para>
    /// The language is the name the Speech Manager gives it, such as "French", and is for a Speech Manager that plays
    /// translated audio: each clip then takes that language's text and finds the audio Adventure Creator plays for it.
    /// A language the Speech Manager doesn't have, or a translation where the audio is not translated, is reported in
    /// <see cref="TranscriptCoverage.SetupMissing"/>, and a bake with it does not start.
    /// </para>
    /// <para>
    /// A line whose text Adventure Creator keeps in a Localization String Table is read in the Locale the language is paired
    /// with, which <see cref="AdventureCreatorLocale"/> chooses as the window's Locale row does. Left out, it pairs by position,
    /// as Adventure Creator's Auto-sync Locale with Language? does.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// AC.SpeechManager speechManager =
    ///     AssetDatabase.LoadAssetAtPath&lt;AC.SpeechManager&gt;("Assets/Game/Managers/SpeechManager.asset");
    /// var options = new BakeOptions { Transcript = AdventureCreatorTranscripts.FromSpeechManager(speechManager, "French") };
    ///
    /// TranscriptCoverage coverage = FaceCueBaking.CheckCoverage("Assets/Audio/Speech/French", options);
    /// Debug.Log(coverage);
    /// if (coverage.SetupMissing == null)
    ///     FaceCueBaking.BakeBatch("Assets/Audio/Speech/French", ExistingFiles.Skip, options);
    /// </code>
    /// </example>
    public static class AdventureCreatorTranscripts
    {
        /// <summary>
        /// The lines of the Speech Manager Adventure Creator uses while the active scene is open, From the Active Scene.
        /// </summary>
        /// <param name="language">
        /// The language the voices in the folder speak, by its name in the Speech Manager. Null takes the original language.
        /// </param>
        /// <param name="locale">
        /// How the language is paired with the Locale a String Table line's text is read in, the window's Locale row. Null pairs
        /// by position, <see cref="AdventureCreatorLocale.AutoSync"/>.
        /// </param>
        /// <param name="expressions">
        /// What the bake does with the lines' <c>[expression:Name]</c> tokens, the window's Expression Tokens row. Left out, they
        /// are ignored.
        /// </param>
        /// <returns>The source, for <see cref="BakeOptions.Transcript"/>.</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="language"/> is blank.</exception>
        /// <remarks>
        /// That Speech Manager is the active scene's Required Manager Package's when the scene names one, and otherwise
        /// the one in Adventure Creator's References. It is looked up each time the source is read, so a bake reads the
        /// scene open at the time.
        /// </remarks>
        public static TranscriptSource FromActiveScene(string? language = null, AdventureCreatorLocale? locale = null,
            AdventureCreatorExpressionTokens expressions = AdventureCreatorExpressionTokens.Ignore) =>
            TranscriptSource.Other(new AdventureCreatorTranscriptSource(
                AdventureCreatorTranscriptSource.FromActiveScene, "", RequireLanguage(language), locale ?? AdventureCreatorLocale.AutoSync,
                expressions));

        /// <summary>The lines of a Speech Manager, Picked.</summary>
        /// <param name="speechManager">The Speech Manager, an asset saved in the project's Assets folder.</param>
        /// <param name="language">
        /// The language the voices in the folder speak, by its name in the Speech Manager. Null takes the original language.
        /// </param>
        /// <param name="locale">
        /// How the language is paired with the Locale a String Table line's text is read in, the window's Locale row. Null pairs
        /// by position, <see cref="AdventureCreatorLocale.AutoSync"/>.
        /// </param>
        /// <param name="expressions">
        /// What the bake does with the lines' <c>[expression:Name]</c> tokens, the window's Expression Tokens row. Left out, they
        /// are ignored.
        /// </param>
        /// <returns>The source, for <see cref="BakeOptions.Transcript"/>.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="speechManager"/> is null.</exception>
        /// <exception cref="ArgumentException">
        /// Thrown when <paramref name="speechManager"/> is not saved in the Assets folder, or <paramref name="language"/> is blank.
        /// </exception>
        /// <remarks>
        /// Adventure Creator reads the active scene's Required Manager Package first. While the active scene names one, the
        /// source reports it in <see cref="TranscriptCoverage.SetupMissing"/>, since Adventure Creator would name the lines by
        /// that package instead.
        /// </remarks>
        public static TranscriptSource FromSpeechManager(AC.SpeechManager speechManager, string? language = null,
            AdventureCreatorLocale? locale = null, AdventureCreatorExpressionTokens expressions = AdventureCreatorExpressionTokens.Ignore) =>
            Picked(speechManager ?? throw new ArgumentNullException(nameof(speechManager)), "Speech Manager",
                nameof(speechManager), language, locale, expressions);

        /// <summary>The lines of a Manager Package's Speech Manager, read with its Settings and Variables Managers, Picked.</summary>
        /// <param name="managerPackage">The Manager Package, an asset saved in the project's Assets folder.</param>
        /// <param name="language">
        /// The language the voices in the folder speak, by its name in the Speech Manager. Null takes the original language.
        /// </param>
        /// <param name="locale">
        /// How the language is paired with the Locale a String Table line's text is read in, the window's Locale row. Null pairs
        /// by position, <see cref="AdventureCreatorLocale.AutoSync"/>.
        /// </param>
        /// <param name="expressions">
        /// What the bake does with the lines' <c>[expression:Name]</c> tokens, the window's Expression Tokens row. Left out, they
        /// are ignored.
        /// </param>
        /// <returns>The source, for <see cref="BakeOptions.Transcript"/>.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="managerPackage"/> is null.</exception>
        /// <exception cref="ArgumentException">
        /// Thrown when <paramref name="managerPackage"/> is not saved in the Assets folder, or <paramref name="language"/> is blank.
        /// </exception>
        /// <remarks>
        /// The package's Settings and Variables Managers give the player prefabs and the variables a line can show. As with
        /// <see cref="FromSpeechManager"/>, an active scene that names another Manager Package is reported in
        /// <see cref="TranscriptCoverage.SetupMissing"/>.
        /// </remarks>
        public static TranscriptSource FromManagerPackage(AC.ManagerPackage managerPackage, string? language = null,
            AdventureCreatorLocale? locale = null, AdventureCreatorExpressionTokens expressions = AdventureCreatorExpressionTokens.Ignore) =>
            Picked(managerPackage ?? throw new ArgumentNullException(nameof(managerPackage)), "Manager Package",
                nameof(managerPackage), language, locale, expressions);

        private static TranscriptSource Picked(UnityEngine.Object manager, string what, string parameter, string? language,
            AdventureCreatorLocale? locale, AdventureCreatorExpressionTokens expressions)
        {
            string assetPath = AssetDatabase.GetAssetPath(manager);
            if (string.IsNullOrEmpty(assetPath) || !assetPath.StartsWith("Assets/", StringComparison.Ordinal))
                throw new ArgumentException(
                    "The " + what + " is not saved in the project's Assets folder, so the Cue Baker can't read it. Save it " +
                    "as an asset there first.", parameter);
            return TranscriptSource.Other(new AdventureCreatorTranscriptSource(
                AdventureCreatorTranscriptSource.FromPicked, Path.GetFullPath(assetPath), RequireLanguage(language),
                locale ?? AdventureCreatorLocale.AutoSync, expressions));
        }

        private static string RequireLanguage(string? language)
        {
            if (language == null) return "";
            if (string.IsNullOrWhiteSpace(language))
                throw new ArgumentException("The language is blank. Name the language as the Speech Manager does, or leave it " +
                    "out for the original.", nameof(language));
            return language;
        }
    }
}
#endif
