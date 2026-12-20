// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Diagnostics;

namespace Firecrest.Inspector
{
    /// <summary>
    /// Renders a short unit or type marker after the value of a themed inspector field
    /// (e.g. "ms", "Hz", "u/s"). Read by drawers that honor it. Falls back silently
    /// when the drawer ignores the attribute.
    /// </summary>
    /// <remarks>
    /// Editor-only. Stripped from builds via <see cref="ConditionalAttribute"/>.
    /// Provided as a generic analogue of Odin's <c>SuffixLabel</c> so inline
    /// field declarations can stay declarative without an Odin dependency.
    /// </remarks>
    [AttributeUsage(AttributeTargets.Field)]
    [Conditional("UNITY_EDITOR")]
    public class FieldSuffixAttribute : Attribute
    {
        /// <summary>Suffix text rendered after the field's value.</summary>
        public string Suffix { get; }

        /// <param name="suffix">Short unit or marker text (e.g. "ms", "Hz").</param>
        public FieldSuffixAttribute(string suffix)
        {
            Suffix = suffix;
        }
    }
}
