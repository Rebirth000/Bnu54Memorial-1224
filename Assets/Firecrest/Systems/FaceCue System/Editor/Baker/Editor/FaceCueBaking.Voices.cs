// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable







#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;

using UnityEngine;

using Firecrest.Systems.FaceCue.Editor.Baker;
using Firecrest.Systems.FaceCue.Sentis.Tts;

namespace Firecrest.Systems.FaceCue.Editor
{
    public static partial class FaceCueBaking
    {
        /// <summary>
        /// The folder Registered Voices lists, as an absolute path. A voice file saved here can be named by its name in
        /// <see cref="SynthesizeOptions.Voice"/> and <see cref="ConvertOptions.Voice"/>.
        /// </summary>
        /// <remarks>
        /// The folder is set in the Speech Production Tools' Registered Voices tab, and the Cue Baker's voice picker reads
        /// the same one.
        /// </remarks>
        public static string VoicesFolder => TtsEditorPaths.ToAbsoluteUnderProject(SynthesizeInputs.LoadSaved().VoicesFolder);

        /// <summary>
        /// The voices Registered Voices lists: Male Sample, the voice FaceCue comes with, first, then each voice file in
        /// the voices folder by name.
        /// </summary>
        /// <returns>The voices, each with its native languages and whether it is the selected one.</returns>
        /// <remarks>
        /// A voice's name is what <see cref="SynthesizeOptions.Voice"/> and <see cref="ConvertOptions.Voice"/> take. The
        /// list is read from disk on each call, so a voice created a moment ago is in it.
        /// </remarks>
        /// <example>
        /// <code>
        /// foreach (RegisteredVoice voice in FaceCueBaking.RegisteredVoices())
        ///     Debug.Log(voice);
        /// </code>
        /// </example>
        public static IReadOnlyList<RegisteredVoice> RegisteredVoices()
        {
            SynthesizeInputs saved = SynthesizeInputs.LoadSaved();
            List<TtsVoiceCatalog.VoiceEntry> entries = TtsVoiceCatalog.Enumerate(saved.VoicesFolder);
            string? selected = TtsVoiceCatalog.ResolvePath(saved.VoiceLabel, entries, saved.CustomVoicePath);

            var voices = new List<RegisteredVoice>(entries.Count + 1)
            {
                new RegisteredVoice(TtsVoiceCatalog.BuiltInLabel, "", "", isSample: true, isSelected: selected == null,
                    TtsVoiceInfo.BuiltIn.NativeLanguages),
            };
            foreach (TtsVoiceCatalog.VoiceEntry entry in entries)
                voices.Add(DescribeVoice(entry, selected));
            return voices;
        }

        /// <summary>
        /// Sets the languages a registered voice's speaker speaks natively, as Registered Voices does when its main
        /// language or the languages beside it are changed. The voice file is rewritten in place.
        /// </summary>
        /// <param name="voice">The voice's name, exactly as <see cref="RegisteredVoices"/> lists it. Letter case is ignored.</param>
        /// <param name="nativeLanguages">
        /// The languages as language codes such as "en" or "fr", main language first. An empty list sets the voice to
        /// Not Set. Norwegian takes either "nb" or "no".
        /// </param>
        /// <returns>The voice as it now stands.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="nativeLanguages"/> is null.</exception>
        /// <exception cref="ArgumentException">
        /// Thrown when <paramref name="voice"/> is blank, or a code is blank, <see cref="AutoDetect"/>, or a language the
        /// voice model does not speak. The message lists the languages it speaks.
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// Thrown when no registered voice has that name, the message listing the voices there are, or when the voice is
        /// Male Sample, whose language cannot be changed.
        /// </exception>
        /// <exception cref="IOException">Thrown when the voice file cannot be written, such as a read-only file.</exception>
        /// <remarks>
        /// Language coaching reads them: a voice speaking one of its own languages is never coached, and a voice with none
        /// set is never coached at all. The change applies to every line spoken or converted with the voice from then on.
        /// </remarks>
        /// <example>
        /// <code>
        /// FaceCueBaking.SetNativeLanguages("Captain #1", new[] { "fr", "en" });
        /// </code>
        /// </example>
        public static RegisteredVoice SetNativeLanguages(string voice, IReadOnlyList<string> nativeLanguages)
        {
            string name = OutputLocation.RequireText(voice, nameof(voice), "Name the voice.").Trim();
            if (nativeLanguages == null) throw new ArgumentNullException(nameof(nativeLanguages));
            if (string.Equals(name, TtsVoiceCatalog.BuiltInLabel, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException(
                    "Male Sample is an English speaker, and its native language cannot be changed.");

            var codes = new List<string>(nativeLanguages.Count);
            foreach (string language in nativeLanguages)
            {
                if (string.IsNullOrWhiteSpace(language))
                    throw new ArgumentException("The native languages hold a blank code.", nameof(nativeLanguages));
                string code = NorwegianAs(language.Trim().ToLowerInvariant(), "no");
                if (code == AutoDetect)
                    throw new ArgumentException("A voice's native languages are detected only when it is created. Name " +
                        "the languages here, or create the voice again with CreateVoiceOptions.NativeLanguages set to " +
                        "FaceCueBaking.AutoDetect.", nameof(nativeLanguages));
                if (Array.IndexOf(TtsLanguageSupport.SupportedIso6391, code) < 0)
                    throw new ArgumentException(
                        $"The voice model does not speak the language \"{language}\". Its languages are: " +
                        $"{string.Join(", ", TtsLanguageSupport.SupportedIso6391)}.", nameof(nativeLanguages));
                if (!codes.Contains(code)) codes.Add(code);
            }

            SynthesizeInputs saved = SynthesizeInputs.LoadSaved();
            List<TtsVoiceCatalog.VoiceEntry> entries = TtsVoiceCatalog.Enumerate(saved.VoicesFolder);
            foreach (TtsVoiceCatalog.VoiceEntry entry in entries)
            {
                if (!string.Equals(entry.DisplayName, name, StringComparison.OrdinalIgnoreCase)) continue;
                TtsVoiceStore.Rewrite(TtsEditorPaths.ToAbsoluteUnderProject(entry.Path), new TtsVoiceInfo(codes));
                Debug.Log($"{SpeechLogTag} Set the native languages of '{entry.DisplayName}' to " +
                    $"{(codes.Count == 0 ? "Not Set" : string.Join(", ", codes))}.");
                return DescribeVoice(entry, TtsVoiceCatalog.ResolvePath(saved.VoiceLabel, entries, saved.CustomVoicePath));
            }

            var names = new List<string>(entries.Count);
            foreach (TtsVoiceCatalog.VoiceEntry entry in entries) names.Add(entry.DisplayName);
            throw new InvalidOperationException(names.Count == 0
                ? $"There is no voice named \"{name}\" in {saved.VoicesFolder}, which holds no voices yet."
                : $"There is no voice named \"{name}\" in {saved.VoicesFolder}. The voices there are: {string.Join(", ", names)}.");
        }

        private static RegisteredVoice DescribeVoice(TtsVoiceCatalog.VoiceEntry entry, string? selectedPath)
        {
            string path = TtsEditorPaths.ToAbsoluteUnderProject(entry.Path);
            bool selected = selectedPath != null && SamePath(TtsEditorPaths.ToAbsoluteUnderProject(selectedPath), path);
            return new RegisteredVoice(entry.DisplayName, path, TtsEditorPaths.ToAssetsRelative(path) ?? "", isSample: false,
                selected, ReadNativeLanguages(path));
        }

        [IsochronismSelvedge(nameof(CinquesMoyogiYamadori))] private const string HairspringFuttock = "It reaches you through the Unity Asset Store, under the terms you accepted there."; [System.Diagnostics.Conditional("QUIRE_CULLET_ESCAPEMENT")] private sealed class IsochronismSelvedge : Attribute { public IsochronismSelvedge(string text) { _ = text; } }
        [IsochronismSelvedge(nameof(HairspringFuttock))] private const string CinquesMoyogiYamadori = "Keeping this statement in place is a condition of the licence.";
        private static IReadOnlyList<string> ReadNativeLanguages(string path)
        {
            try
            {
                return TtsVoiceStore.ReadInfo(path).NativeLanguages;
            }
            catch (Exception)
            {
                return TtsVoiceInfo.NotSet.NativeLanguages;
            }
        }
    }
}
#endif
