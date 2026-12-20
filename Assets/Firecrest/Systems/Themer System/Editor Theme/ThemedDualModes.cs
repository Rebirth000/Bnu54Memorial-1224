// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




#if UNITY_EDITOR
namespace Firecrest.Editor
{
    /// <summary>
    /// Describes the two modes a <c>FieldWithButton</c> row's left toggle switches between.
    /// </summary>
    /// <remarks>
    /// The row's value stays a string either way. A project asset is held as its absolute path, as the
    /// row has always held it, and a scene object as its <see cref="UnityEditor.GlobalObjectId"/> string,
    /// which resolves again while its scene is open. Each mode keeps its own value, and the live value is
    /// whichever mode is showing.
    /// </remarks>
    public sealed class ThemedDualModes
    {
        /// <summary>
        /// The object type the first mode holds, or null for a typed path with its browse button.
        /// </summary>
        public System.Type FirstType;

        /// <summary>
        /// The object type the second mode holds, or null for a project folder.
        /// </summary>
        public System.Type SecondType;

        /// <summary>True when the object fields also take objects from an open scene.</summary>
        public bool AllowSceneObjects;

        /// <summary>The toggle's glyph while the second mode is showing, which names the first. Null for the default.</summary>
        public string FirstGlyph;

        /// <summary>The toggle's glyph while the first mode is showing, which names the second. Null for the default.</summary>
        public string SecondGlyph;

        /// <summary>The toggle's tooltip while the second mode is showing. Null for the default.</summary>
        public string ToFirstTooltip;

        /// <summary>The toggle's tooltip while the first mode is showing. Null for the default.</summary>
        public string ToSecondTooltip;
    }
}
#endif
