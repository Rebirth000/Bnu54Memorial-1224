// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable



#if UNITY_EDITOR
using System.Collections.Generic;
using System.Text;

namespace Firecrest.Systems.FaceCue.Editor
{
    /// <summary>Why some clips of a folder can't all be baked.</summary>
    public enum ClipConflictReason
    {
        /// <summary>
        /// The clips share a clip name and a language, so FaceCue could find only one of them when the game plays it.
        /// </summary>
        SameNameAndLanguage,

        /// <summary>The clips would write their output to the same file.</summary>
        SameOutputFile,

        /// <summary>One folder holds the clip in more than one audio format, such as a .wav and an .ogg of one name.</summary>
        TwoFormats,
    }

    /// <summary>A group of clips that can't all be baked, and why.</summary>
    /// <remarks>
    /// A folder call such as <see cref="FaceCueBaking.CheckCoverage"/> lists these before anything is baked. Every file
    /// of a group is left out when the bake goes ahead without them.
    /// </remarks>
    public sealed class ClipConflict
    {
        internal ClipConflict(ClipConflictReason reason, string name, string? language, IReadOnlyList<string> paths)
        {
            Reason = reason;
            Name = name;
            Language = language;
            Paths = paths;
        }

        /// <summary>Why the clips can't all be baked.</summary>
        public ClipConflictReason Reason { get; }

        /// <summary>
        /// The name the clips share: their clip name, or for <see cref="ClipConflictReason.SameOutputFile"/> the name of
        /// the file they would write.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// The language the clips share, as an ISO 639-1 code, empty when they are marked with none. Null unless the
        /// reason is <see cref="ClipConflictReason.SameNameAndLanguage"/>.
        /// </summary>
        public string? Language { get; }

        /// <summary>The clips' audio or text files, as absolute paths, in ordinal order.</summary>
        public IReadOnlyList<string> Paths { get; }

        /// <summary>The reason, the shared name and the files.</summary>
        /// <returns>A line such as <c>SameNameAndLanguage bark_01 (fr): …/a/bark_01.wav, …/b/bark_01.wav</c>.</returns>
        public override string ToString()
        {
            var text = new StringBuilder();
            text.Append(Reason).Append(' ').Append(Name);
            if (Language != null) text.Append(" (").Append(Language.Length > 0 ? Language : "no language").Append(')');
            text.Append(": ");
            for (int i = 0; i < Paths.Count; i++)
            {
                if (i > 0) text.Append(", ");
                text.Append(Paths[i]);
            }
            return text.ToString();
        }
    }
}
#endif
