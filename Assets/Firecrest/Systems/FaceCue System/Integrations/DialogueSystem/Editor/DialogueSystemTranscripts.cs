// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable







#if UNITY_EDITOR && FACECUE_DIALOGUE_SYSTEM
using System;
using System.IO;
using PixelCrushers.DialogueSystem;
using UnityEditor;

using Firecrest.Systems.FaceCue.Editor;

namespace Firecrest.Systems.FaceCue.Integrations.DialogueSystem
{
    /// <summary>
    /// Makes the Cue Baker's Dialogue System transcript source for a bake from code, with its settings given.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Each audio file finds its line by the name the game gives the line's audio, and the line's text becomes the clip's
    /// transcript. Hand the source to a bake as <see cref="BakeOptions.Transcript"/>, and call
    /// <see cref="FaceCueBaking.CheckCoverage"/> first to see which clips found a line. The settings picked in the Cue Baker
    /// window are never read.
    /// </para>
    /// <para>
    /// The language is a code the database's localized fields use, such as "fr", and each clip then takes that language's
    /// text, for audio whose name ends in the code. A code the database has no text for is reported in
    /// <see cref="TranscriptCoverage.SetupMissing"/>, and a bake with it does not start.
    /// </para>
    /// <para>
    /// This class compiles in Unity's default editor assembly, beside the Dialogue System, so a script calling it goes in an
    /// Editor folder that no assembly definition covers.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// PixelCrushers.DialogueSystem.DialogueDatabase database =
    ///     AssetDatabase.LoadAssetAtPath&lt;PixelCrushers.DialogueSystem.DialogueDatabase&gt;("Assets/Dialogue/Main.asset");
    /// var options = new BakeOptions
    /// {
    ///     Transcript = DialogueSystemTranscripts.FromDatabase(database,
    ///         PixelCrushers.DialogueSystem.EntrytagFormat.ActorName_ConversationID_EntryID, language: "fr"),
    /// };
    ///
    /// TranscriptCoverage coverage = FaceCueBaking.CheckCoverage("Assets/Audio/Dialogue/French", options);
    /// Debug.Log(coverage);
    /// if (coverage.SetupMissing == null)
    ///     FaceCueBaking.BakeBatch("Assets/Audio/Dialogue/French", ExistingFiles.Skip, options);
    /// </code>
    /// </example>
    public static class DialogueSystemTranscripts
    {
        /// <summary>The lines of a dialogue database, named the way an Entrytag Format names them.</summary>
        /// <param name="database">The dialogue database, an asset saved in the project's Assets folder.</param>
        /// <param name="entrytagFormat">
        /// How the game names each line's audio, the same setting as the Dialogue Manager's Entrytag Format.
        /// </param>
        /// <param name="language">
        /// The localization code whose text the clips take, such as "el". Null takes Dialogue Text.
        /// </param>
        /// <param name="fileSuffix">
        /// The language suffix each audio file carries after its entrytag, such as "_el" or "el". Pass an empty string for
        /// bare audio filenames with no suffix. Null follows <paramref name="language"/>: bare filenames for Dialogue Text,
        /// and the language code for a localized text field.
        /// </param>
        /// <returns>The source, for <see cref="BakeOptions.Transcript"/>.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="database"/> is null.</exception>
        /// <exception cref="ArgumentException">
        /// Thrown when <paramref name="database"/> is not saved in the Assets folder, or a non-empty code is blank.
        /// </exception>
        /// <remarks>
        /// A line whose actor sits in another database can't be named from this one alone. Use
        /// <see cref="FromDialogueManager"/> when the game adds databases through Extra Databases.
        /// </remarks>
        public static TranscriptSource FromDatabase(DialogueDatabase database, EntrytagFormat entrytagFormat,
            string? language = null, string? fileSuffix = null)
        {
            if (database == null) throw new ArgumentNullException(nameof(database));
            string assetPath = AssetDatabase.GetAssetPath(database);
            if (string.IsNullOrEmpty(assetPath) || !assetPath.StartsWith("Assets/", StringComparison.Ordinal))
                throw new ArgumentException("The dialogue database is not saved in the project's Assets folder, so the Cue " +
                    "Baker can't read it. Save it as an asset there first.", nameof(database));
            return Make(Path.GetFullPath(assetPath), false, entrytagFormat, language, fileSuffix);
        }

        /// <summary>
        /// The lines of the databases a Dialogue Manager uses, named the way its own Entrytag Format names them.
        /// </summary>
        /// <param name="dialogueManager">
        /// The Dialogue Manager, in a scene that is open and saved, or on a prefab saved in the project's Assets folder.
        /// </param>
        /// <param name="language">
        /// The localization code whose text the clips take, such as "el". Null takes Dialogue Text.
        /// </param>
        /// <param name="fileSuffix">
        /// The language suffix each audio file carries after its entrytag, such as "_el" or "el". Pass an empty string for
        /// bare audio filenames with no suffix. Null follows <paramref name="language"/>: bare filenames for Dialogue Text,
        /// and the language code for a localized text field.
        /// </param>
        /// <returns>The source, for <see cref="BakeOptions.Transcript"/>.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="dialogueManager"/> is null.</exception>
        /// <exception cref="ArgumentException">
        /// Thrown when the Cue Baker can't find <paramref name="dialogueManager"/> again, or a non-empty code is blank.
        /// </exception>
        /// <remarks>
        /// The manager gives its Initial Database, the databases an Extra Databases component on its own GameObject adds, and
        /// its Entrytag Format. A manager in a scene is read while that scene is open, as it is in the Cue Baker window.
        /// </remarks>
        public static TranscriptSource FromDialogueManager(DialogueSystemController dialogueManager,
            string? language = null, string? fileSuffix = null)
        {
            if (dialogueManager == null) throw new ArgumentNullException(nameof(dialogueManager));
            string stored;
            if (EditorUtility.IsPersistent(dialogueManager))
            {
                string assetPath = AssetDatabase.GetAssetPath(dialogueManager);
                stored = string.IsNullOrEmpty(assetPath) || !assetPath.StartsWith("Assets/", StringComparison.Ordinal)
                    ? ""
                    : Path.GetFullPath(assetPath);
            }
            else
            {
                stored = GlobalObjectId.GetGlobalObjectIdSlow(dialogueManager).ToString();
            }

            if (stored.Length == 0
                || DialogueSystemTranscriptSource.Resolve(stored, typeof(DialogueSystemController)) != dialogueManager)
                throw new ArgumentException("The Cue Baker can't find this Dialogue Manager again. Save its scene, or use the " +
                    "Dialogue Manager on a prefab saved in the Assets folder.", nameof(dialogueManager));
            return Make(stored, true, EntrytagFormat.ActorName_ConversationID_EntryID, language, fileSuffix);
        }

        private static TranscriptSource Make(string stored, bool isManager, EntrytagFormat format, string? language,
            string? fileSuffix)
        {
            if (language != null && string.IsNullOrWhiteSpace(language))
                throw new ArgumentException("The language is blank. Name a localization code, or leave it out for Dialogue " +
                    "Text.", nameof(language));

            string? normalizedSuffix = null;
            if (fileSuffix != null)
            {
                if (fileSuffix.Length == 0)
                {
                    normalizedSuffix = "";
                }
                else
                {
                    string stripped = fileSuffix[0] == '_' ? fileSuffix.Substring(1) : fileSuffix;
                    if (string.IsNullOrWhiteSpace(stripped))
                        throw new ArgumentException("The file suffix is blank. Name a localization code such as \"_el\", pass " +
                            "an empty string for bare filenames, or leave it out.", nameof(fileSuffix));
                    normalizedSuffix = stripped;
                }
            }

            return TranscriptSource.Other(new DialogueSystemTranscriptSource(stored, isManager, format, language ?? "",
                normalizedSuffix));
        }
    }
}
#endif
