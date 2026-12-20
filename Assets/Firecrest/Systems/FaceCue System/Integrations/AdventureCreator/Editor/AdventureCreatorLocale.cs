// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable




#if UNITY_EDITOR && FACECUE_ADVENTURE_CREATOR
using System;

namespace Firecrest.Systems.FaceCue.Integrations.AdventureCreator
{
    /// <summary>
    /// How a bake from code pairs the voices' language with the Localization Locale its lines' text is read in: the Cue Baker
    /// window's Locale row.
    /// </summary>
    /// <remarks>
    /// <para>
    /// It matters only for lines whose text Adventure Creator keeps in a Localization String Table, a line with Rely on
    /// Localization? or a Play Speech action with Use Localization?. Every other line takes its text from the Speech Manager
    /// whichever is picked, and in a project without Unity's Localization package it is not read at all.
    /// </para>
    /// <para>
    /// Pick the pairing your game uses. <see cref="AutoSync"/> is Adventure Creator's own, when its Auto-sync Locale with
    /// Language? is on. With it off, your game's code chooses the Locale: <see cref="ByName"/> or <see cref="Manual"/> then say
    /// which one it chooses.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// AC.SpeechManager speechManager =
    ///     AssetDatabase.LoadAssetAtPath&lt;AC.SpeechManager&gt;("Assets/Game/Managers/SpeechManager.asset");
    /// TranscriptSource transcript =
    ///     AdventureCreatorTranscripts.FromSpeechManager(speechManager, "French", AdventureCreatorLocale.Manual("fr-FR"));
    /// </code>
    /// </example>
    public sealed class AdventureCreatorLocale
    {
        private AdventureCreatorLocale(AdventureCreatorLocaleMode mode, string code)
        {
            Mode = mode;
            Code = code;
        }

        /// <summary>
        /// The Locale at the language's place in the project's Locale list: the first for the original language, the second for
        /// the next. The pairing Adventure Creator's Auto-sync Locale with Language? makes in the game.
        /// </summary>
        public static AdventureCreatorLocale AutoSync { get; } = new AdventureCreatorLocale(AdventureCreatorLocaleMode.AutoSync, "");

        /// <summary>
        /// The Locale named as the language is in the Speech Manager, so French finds a Locale called French, or French (France).
        /// </summary>
        /// <remarks>A language no Locale is named after reads none of its String Table lines, and the coverage counts them.</remarks>
        public static AdventureCreatorLocale ByName { get; } = new AdventureCreatorLocale(AdventureCreatorLocaleMode.ByName, "");

        /// <summary>The Locale with a given code, whatever the language is called.</summary>
        /// <param name="localeCode">The Locale's code, as its Locale asset shows it, such as <c>"fr"</c> or <c>"pt-BR"</c>.</param>
        /// <returns>The pairing, for the <c>locale</c> argument of <see cref="AdventureCreatorTranscripts"/>.</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="localeCode"/> is null or blank.</exception>
        /// <remarks>
        /// A code the project has no Locale for is reported in <see cref="Firecrest.Systems.FaceCue.Editor.TranscriptCoverage.SetupMissing"/>,
        /// and a bake with it does not start.
        /// </remarks>
        public static AdventureCreatorLocale Manual(string localeCode)
        {
            if (string.IsNullOrWhiteSpace(localeCode))
                throw new ArgumentException("The Locale code is blank. Name the Locale by its code, such as \"fr\".", nameof(localeCode));
            return new AdventureCreatorLocale(AdventureCreatorLocaleMode.Manual, localeCode.Trim());
        }

        internal AdventureCreatorLocaleMode Mode { get; }

        internal string Code { get; }

        /// <summary>The pairing as the Locale row names it.</summary>
        /// <returns><c>Auto-Sync (By Position)</c>, <c>By Name</c>, or <c>Manual (fr)</c>.</returns>
        public override string ToString()
            => Mode == AdventureCreatorLocaleMode.Manual ? "Manual (" + Code + ")"
                : Mode == AdventureCreatorLocaleMode.ByName ? "By Name"
                : "Auto-Sync (By Position)";
    }
}
#endif
