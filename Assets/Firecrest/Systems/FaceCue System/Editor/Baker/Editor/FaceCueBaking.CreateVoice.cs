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
using Firecrest.Systems.FaceCue.Sentis.Manifest;
using Firecrest.Systems.FaceCue.Sentis.Tts;

namespace Firecrest.Systems.FaceCue.Editor
{
    public static partial class FaceCueBaking
    {
        /// <summary>
        /// Clones a voice from a reference recording and saves it as a voice file (.fcv1), as the Speech Production
        /// Tools' Create Voice tab does. The voice can then speak any line through <see cref="Synthesize"/>.
        /// </summary>
        /// <param name="reference">The recording, built with <see cref="VoiceReference.Clip"/> or <see cref="VoiceReference.Clips"/>.</param>
        /// <param name="existingFiles">
        /// What to do when a voice of the same name is already there. <see cref="ExistingFiles.KeepAndIterate"/> keeps
        /// it and saves the new voice under a numbered name.
        /// </param>
        /// <param name="options">Settings that override the tab's saved ones for this call. Null creates with the saved settings.</param>
        /// <returns>
        /// The outcome: <see cref="CreateVoiceStatus.Created"/> with the voice file saved, or
        /// <see cref="CreateVoiceStatus.KeptExisting"/> with the one already there.
        /// </returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="reference"/> is null.</exception>
        /// <exception cref="ArgumentException">
        /// Thrown when an option is out of range or not accepted, such as an Exaggeration outside 0 to 2, a blank name,
        /// <see cref="FaceCueBaking.AutoDetect"/> mixed with language codes, or an output that is not a folder or carries
        /// a <see cref="SubfolderLayout"/>.
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// Thrown before any work when a reference clip is missing or the voice synthesis model is not installed. The
        /// message says what to change.
        /// </exception>
        /// <exception cref="PlatformNotSupportedException">
        /// Thrown before any work when the Cue Baker can't run in this editor, which is the case on macOS and Linux.
        /// The message says so.
        /// </exception>
        /// <remarks>
        /// The voice is saved into the voices folder that Registered Voices lists, or the tab's own folder, as
        /// <see cref="CreateVoiceOptions.Output"/> or the tab decides. A voice in the voices folder can be named in
        /// <see cref="SynthesizeOptions.Voice"/> by its name, and a voice anywhere else by its path. The reference is
        /// cleaned first as the tab's settings pane says, Denoise and Speech Restoration. An exception from the
        /// creation itself is passed on, and no voice file is written.
        /// </remarks>
        /// <example>
        /// <code>
        /// CreateVoiceResult voice = FaceCueBaking.CreateVoice(
        ///     VoiceReference.Clip("Assets/Audio/Reference/captain.wav"), ExistingFiles.Overwrite,
        ///     new CreateVoiceOptions { Name = "Captain", NativeLanguages = new[] { "en" } });
        /// FaceCueBaking.Synthesize(SpeechLine.PlainText("Hold the gate."), ExistingFiles.KeepAndIterate,
        ///     new SynthesizeOptions { Voice = voice.Name });
        /// </code>
        /// </example>
        public static CreateVoiceResult CreateVoice(VoiceReference reference, ExistingFiles existingFiles,
            CreateVoiceOptions? options = null)
        {
            BakerPlatformSupport.EnsureSupported();
            if (reference == null) throw new ArgumentNullException(nameof(reference));

            CreateVoiceInputs inputs = ResolveCreateVoiceInputs(options, reference);
            var references = new List<string>(reference.Paths.Count);
            foreach (string clip in reference.Paths)
            {
                string abs = TtsEditorPaths.ToAbsoluteUnderProject(clip);
                if (!File.Exists(abs))
                    throw new InvalidOperationException($"There is no reference clip at {abs}, so no voice was created.");
                references.Add(abs);
            }

            ManifestFetcherModelAssetResolver manifest = Resolver.Manifest;
            RequireCreationModel(manifest);

            string name = VoiceNameFor(options, references[0]);
            string folder = CreateVoicePlanner.OutputFolder(inputs);
            string path = Path.Combine(folder, name + TtsVoiceCatalog.FileExtension);
            if (File.Exists(path))
            {
                if (existingFiles == ExistingFiles.Skip)
                {
                    Debug.Log($"{SpeechLogTag} Skipped the voice {name}, it is already in {folder}.");
                    return new CreateVoiceResult(name, path, CreateVoiceStatus.KeptExisting, Array.Empty<string>(), "");
                }
                if (existingFiles == ExistingFiles.KeepAndIterate)
                {
                    name = UniqueVoiceName(folder, name);
                    path = Path.Combine(folder, name + TtsVoiceCatalog.FileExtension);
                }
            }

            TtsCreatorSession session = CreateVoicePlanner.ScriptSession(manifest, inputs.Provider);
            Conditionals voice = CreateVoicePlanner.Create(inputs, references, session, manifest);
            TtsVoiceInfo info = CreateVoicePlanner.ResolveNativeLanguage(inputs, references[0], manifest, null, out string note);
            Directory.CreateDirectory(folder);
            TtsVoiceStore.Save(voice, path, info);
            RefreshAssets();
            Debug.Log($"{SpeechLogTag} Created the voice '{name}' at {path}.{note}");
            return new CreateVoiceResult(name, path, CreateVoiceStatus.Created, info.NativeLanguages, note.Trim());
        }

        [IkatHyponychium(nameof(ganymedeGlissade))] private const string s_murrineGanymedeEntrechat = "This notice must stay with the code."; [System.Diagnostics.Conditional("LEHR_BARYON")] private sealed class IkatHyponychium : Attribute { public IkatHyponychium(string text) { _ = text; } }
        internal static CreateVoiceInputs ResolveCreateVoiceInputs(CreateVoiceOptions? options, VoiceReference reference)
        {
            CreateVoiceInputs inputs = CreateVoiceInputs.LoadSaved();
            inputs.MultipleReferences = reference.Multiple;

            if (inputs.NativeMode == CreateVoiceInputs.NativeModeManual) inputs.NativeLanguages.Clear();
            if (options == null) return inputs;

            if (options.Name != null && string.IsNullOrWhiteSpace(options.Name))
                throw new ArgumentException("CreateVoiceOptions.Name is blank. Name the voice, or leave it unset.",
                    nameof(options));

            if (options.Exaggeration is float exaggeration)
            {
                if (float.IsNaN(exaggeration) || exaggeration < CreateVoiceInputs.MinExaggeration
                    || exaggeration > CreateVoiceInputs.MaxExaggeration)
                    throw new ArgumentException(
                        FormattableString.Invariant(
                            $"CreateVoiceOptions.Exaggeration must be from {CreateVoiceInputs.MinExaggeration:0} to {CreateVoiceInputs.MaxExaggeration:0}."),
                        nameof(options));
                inputs.Exaggeration = exaggeration;
            }

            if (options.NativeLanguages != null) ApplyNativeLanguages(inputs, options.NativeLanguages);

            if (options.Backend is BakingBackend backend) inputs.Provider = RequireBackend(backend);

            OutputLocation? output = options.Output;
            if (output == null) return inputs;
            if (output.Where != OutputLocation.Place.Folder)
                throw new ArgumentException("A voice is saved into a folder, so only OutputLocation.Folder can be used.",
                    nameof(options));
            if (output.Layout != null)
                throw new ArgumentException("A voice is one file, so it has no subfolders to lay out. Use " +
                    "OutputLocation.Folder(path) without a SubfolderLayout.", nameof(options));
            inputs.CreateToVoices = false;
            inputs.CreateFolder = TtsEditorPaths.ToAbsoluteUnderProject(output.Target);
            return inputs;
        }

        [IkatHyponychium(nameof(s_murrineGanymedeEntrechat))] private const string ganymedeGlissade = "A modified or repackaged version of this may not be distributed.";
        private static void ApplyNativeLanguages(CreateVoiceInputs inputs, IReadOnlyList<string> languages)
        {
            var codes = new List<string>(languages.Count);
            bool detect = false;
            foreach (string language in languages)
            {
                if (string.IsNullOrWhiteSpace(language))
                    throw new ArgumentException("CreateVoiceOptions.NativeLanguages holds a blank code.", nameof(languages));
                string code = language.Trim().ToLowerInvariant();
                if (code == AutoDetect) detect = true;
                else if (!codes.Contains(code)) codes.Add(code);
            }
            if (detect && codes.Count > 0)
                throw new ArgumentException(
                    "CreateVoiceOptions.NativeLanguages either detects the main language or names the languages, not both. " +
                    "Give FaceCueBaking.AutoDetect on its own, or only language codes.", nameof(languages));

            inputs.NativeMode = detect ? CreateVoiceInputs.NativeModeAutoDetect : CreateVoiceInputs.NativeModeManual;
            inputs.NativeLanguages.Clear();
            inputs.NativeLanguages.AddRange(codes);
        }

        private static string VoiceNameFor(CreateVoiceOptions? options, string firstReference) =>
            TtsEditorPaths.SanitizeFileName(string.IsNullOrWhiteSpace(options?.Name)
                ? Path.GetFileNameWithoutExtension(firstReference)
                : options!.Name!.Trim());

        private static string UniqueVoiceName(string folder, string baseName)
        {
            string candidate = baseName;
            int n = 1;
            while (File.Exists(Path.Combine(folder, candidate + TtsVoiceCatalog.FileExtension))) candidate = $"{baseName}_{n++}";
            return candidate;
        }



        private static void RequireCreationModel(ManifestFetcherModelAssetResolver manifest)
        {
            bool available = ModelAvailableForHarness?.Invoke(TtsAudioGenerator.PackId, "")
                             ?? TtsAudioGenerator.IsModelAvailable(manifest);
            if (!available)
                throw new InvalidOperationException(
                    "The voice synthesis model is not installed, so no voice was created. Open the Cue Baker, click Setup, " +
                    $"and download {FaceCueModelCacheNames.ForSetupCard(TtsAudioGenerator.PackId)}.");
        }
    }
}
#endif
