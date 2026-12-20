// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable


#if UNITY_EDITOR && FACECUE_ADVENTURE_CREATOR
namespace Firecrest.Systems.FaceCue.Integrations.AdventureCreator
{
    /// <summary>
    /// What the Cue Baker does with the <c>[expression:Name]</c> tokens in an Adventure Creator line: the Cue Baker window's
    /// Expression Tokens row.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Either way the bake reads a copy of each line. The Speech Manager is never changed, and in the game Adventure Creator
    /// still changes the character's expression and portrait where each token stands.
    /// </para>
    /// <para>
    /// A converted expression lands in the clip's cues where it is spoken. Its label names the emotion, so an expression
    /// called Sad plays the character's Sad emotion, and it lasts until the next expression or the line's end.
    /// <c>None</c> ends it. An expression called Thinking bakes as FaceCue's thinking. A label that is another of FaceCue's
    /// transcript tags, such as a laugh or a language, or that holds a space or a character other than a letter, a digit,
    /// <c>_</c> or <c>-</c>, is left out of the bake, and the coverage counts the clips that had one.
    /// </para>
    /// </remarks>
    public enum AdventureCreatorExpressionTokens
    {
        /// <summary>The tokens are left out of what the Cue Baker reads, and the clips carry no emotion from them.</summary>
        Ignore = 0,

        /// <summary>Each token becomes the emotion of its label, timed to where it is spoken.</summary>
        Convert = 1,
    }
}
#endif
