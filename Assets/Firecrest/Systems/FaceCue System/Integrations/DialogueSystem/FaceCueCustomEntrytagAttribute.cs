// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.

#if FACECUE_DIALOGUE_SYSTEM
using System;

namespace Firecrest.Systems.FaceCue.Integrations.DialogueSystem
{
    /// <summary>
    /// Marks the method that names a line's audio when the Dialogue Manager's Entrytag Format is Custom, so the
    /// Cue Baker can name lines the same way your game does.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The Dialogue System names each line's audio with its entrytag. With the Custom format, the name comes from
    /// whatever method your game assigns to <c>DialogueDatabase.getCustomEntrytag</c>, and that assignment usually
    /// happens at play time, so the Cue Baker cannot find it while it bakes. Put this attribute on the same method,
    /// and the baker calls it for every line.
    /// </para>
    /// <para>
    /// The method must be <c>public static</c>, return a <see cref="string"/>, and take a
    /// <c>Conversation</c> and a <c>DialogueEntry</c>, the same shape as the Dialogue System's delegate. Mark one
    /// method in the project. Without a marked method the baker uses whatever is assigned to
    /// <c>DialogueDatabase.getCustomEntrytag</c> in the editor, and without either, no line has a name.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// public static class MyEntrytags
    /// {
    ///     [FaceCueCustomEntrytag]
    ///     public static string Entrytag(Conversation conversation, DialogueEntry entry)
    ///     {
    ///         return conversation.Title + "_" + entry.id;
    ///     }
    ///
    ///     [RuntimeInitializeOnLoadMethod]
    ///     static void Register()
    ///     {
    ///         DialogueDatabase.getCustomEntrytag = Entrytag;
    ///     }
    /// }
    /// </code>
    /// </example>
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
    public sealed class FaceCueCustomEntrytagAttribute : Attribute
    {
    }
}
#endif
