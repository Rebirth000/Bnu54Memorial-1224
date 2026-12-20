// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable

#if UNITY_EDITOR && FACECUE_LOCALIZATION
using System;

namespace Firecrest.Systems.FaceCue.Integrations.Localization
{

    internal enum LocalizationAudioMatchKind
    {

        FileName,


        AssetTable,


        FileTable,
    }

    /// <summary>
    /// How each audio file finds its line in the String Table, for <see cref="LocalizationTranscripts.FromTables"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Unity Localization keeps a line's text and its recording in separate tables, and joins them by nothing but the
    /// key the game gives both. This says where the audio side of that join is.
    /// </para>
    /// <para>
    /// A File Table row names its recording by its path inside the audio folder (<c>en/guard_01.wav</c>), by its path
    /// from the project (<c>Assets/Voices/en/guard_01.wav</c>), or by its full path. The path is taken exactly, and a row
    /// that leaves out the extension matches the audio file of that name in that folder. A recording outside the audio
    /// folder is never baked.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// LocalizationAudioMatch byAsset = LocalizationAudioMatch.AssetTable("Chapter 1 Voices");
    /// LocalizationAudioMatch byPath = LocalizationAudioMatch.FileTable("Chapter 1 Voice Files");
    /// </code>
    /// </example>
    public sealed class LocalizationAudioMatch
    {
        private LocalizationAudioMatch(LocalizationAudioMatchKind kind, string collection)
        {
            Kind = kind;
            Collection = collection;
        }

        /// <summary>Each audio file takes the line whose key is the file's name, without its extension.</summary>
        public static LocalizationAudioMatch FileName { get; } = new LocalizationAudioMatch(LocalizationAudioMatchKind.FileName, "");

        /// <summary>Each audio file takes the line with the key of the Asset Table entry that holds it.</summary>
        /// <param name="assetTable">The Asset Table Collection that holds the recordings, by its name.</param>
        /// <returns>The match.</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="assetTable"/> is null or blank.</exception>
        /// <remarks>
        /// The entry is read in the bake's Locale. A recording the table holds only for another Locale is left out.
        /// </remarks>
        public static LocalizationAudioMatch AssetTable(string assetTable) =>
            new LocalizationAudioMatch(LocalizationAudioMatchKind.AssetTable, Require(assetTable, nameof(assetTable), "Asset"));

        /// <summary>
        /// Each audio file takes the line with the key of the row that names the file in a second String Table.
        /// </summary>
        /// <param name="fileTable">The String Table Collection whose rows name the recordings' files, by its name.</param>
        /// <returns>The match.</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="fileTable"/> is null or blank.</exception>
        /// <remarks>
        /// The row is read in the bake's Locale. When rows name recordings inside the audio folder's subfolders, the bake
        /// reads the subfolders whatever <c>BakeOptions.IncludeSubfolders</c> says.
        /// </remarks>
        public static LocalizationAudioMatch FileTable(string fileTable) =>
            new LocalizationAudioMatch(LocalizationAudioMatchKind.FileTable, Require(fileTable, nameof(fileTable), "String"));

        internal LocalizationAudioMatchKind Kind { get; }


        internal string Collection { get; }

        /// <summary>The match as the Match Audio By row names it.</summary>
        /// <returns>"File Name", or the kind and the collection, such as <c>Asset Table "Chapter 1 Voices"</c>.</returns>
        public override string ToString() => Kind switch
        {
            LocalizationAudioMatchKind.AssetTable => "Asset Table \"" + Collection + "\"",
            LocalizationAudioMatchKind.FileTable => "File Table \"" + Collection + "\"",
            _ => "File Name",
        };

        private static string Require(string name, string parameter, string kind)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name the " + kind + " Table Collection, as the Localization Tables window " +
                    "lists it.", parameter);
            return name.Trim();
        }
    }
}
#endif
