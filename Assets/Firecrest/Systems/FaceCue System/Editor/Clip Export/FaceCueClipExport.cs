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
using Firecrest.Systems.FaceCue.Editor.Baker;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{
    /// <summary>
    /// Saves what FaceCue does on a character while it speaks a baked line as clips that play without FaceCue: Animation
    /// Clips for an Animator or a Timeline, or FBX files for Blender or a pipeline that moves animation as FBX.
    /// </summary>
    /// <remarks>
    /// Each line gives a clip that moves the face, its name ending in _shapes, made for an override layer. With
    /// <see cref="ClipExportOptions.HeadWithSpeech"/> on, it also gives a clip that moves the head, its name ending in
    /// _bones, made for an additive layer above the character's own animation. A clip holds the mouth and the emotion,
    /// and the brow movement that follows the voice unless <see cref="ClipExportOptions.BrowsWithSpeech"/> is off. It
    /// holds no blinks, eye movement or breathing.
    /// <para>
    /// Every call takes its settings from what the Animation Clip Export window last saved, and an options object overrides any
    /// of them for that call. The character itself is left as it is. The same line exported twice with the same
    /// settings gives the same clips.
    /// </para>
    /// <para>
    /// The calls are editor-only and run on the main thread, blocking until the work is done, with no progress bar.
    /// </para>
    /// </remarks>
    public static class FaceCueClipExport
    {
        /// <summary>
        /// Exports one line on a character, with the line's own emotion cue file when the Cue Baker saved one beside it.
        /// </summary>
        /// <param name="character">The character, a scene object or a prefab, with a FaceCue Brain on it or inside it.</param>
        /// <param name="phonemeCues">The line's phoneme cue file, as the Cue Baker saved it.</param>
        /// <param name="existingFiles">What happens when the line's clips already exist. Keep And Iterate keeps them, as Skip does.</param>
        /// <param name="options">Settings that differ from the Animation Clip Export window's. Null uses the window's for all of them.</param>
        /// <returns>The outcome: the clips saved, the clips kept, or why the line was not exported.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="character"/> or <paramref name="phonemeCues"/> is null.</exception>
        /// <exception cref="ArgumentException">
        /// Thrown when <see cref="ClipExportOptions.FrameRate"/> is not 24, 25, 30 or 60, <see cref="ClipExportOptions.Output"/>
        /// is a file or a folder with no name, or a Blender export is asked for as Animation Clips.
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// Thrown before any work when the character has no FaceCue Brain, or FBX is chosen and Unity's FBX Exporter
        /// package is not installed. The message says what to change.
        /// </exception>
        /// <remarks>
        /// The clips are named after the line, the cue file's name without its _phonemes ending, and saved beside the cue
        /// file or into <see cref="ClipExportOptions.Output"/>'s folder. An Animation Clip that already exists in the project
        /// is overwritten in place, so every Animator Controller and Timeline that uses it keeps it. Before an overwrite, the
        /// existing clips are copied into a backup folder beside them.
        /// </remarks>
        /// <example>
        /// <code>
        /// var cues = AssetDatabase.LoadAssetAtPath&lt;TextAsset&gt;("Assets/Cues/intro_01_phonemes.json");
        /// ClipExportResult result = FaceCueClipExport.Export(character, cues, ExistingFiles.Overwrite);
        /// Debug.Log(result.ShapesClipPath);
        /// </code>
        /// </example>
        public static ClipExportResult Export(GameObject character, TextAsset phonemeCues, ExistingFiles existingFiles,
            ClipExportOptions? options = null)
        {
            if (phonemeCues == null) throw new ArgumentNullException(nameof(phonemeCues));
            return Export(character, phonemeCues, ClipExportOutput.FindEmotionCues(AssetDatabase.GetAssetPath(phonemeCues)),
                existingFiles, options);
        }

        /// <summary>
        /// Exports one line on a character with an emotion cue file of the caller's choosing.
        /// </summary>
        /// <param name="character">The character, a scene object or a prefab, with a FaceCue Brain on it or inside it.</param>
        /// <param name="phonemeCues">The line's phoneme cue file, as the Cue Baker saved it.</param>
        /// <param name="emotionCues">The emotion cue file to play with the line, or null for the mouth alone.</param>
        /// <param name="existingFiles">What happens when the line's clips already exist. Keep And Iterate keeps them, as Skip does.</param>
        /// <param name="options">Settings that differ from the Animation Clip Export window's. Null uses the window's for all of them.</param>
        /// <returns>The outcome: the clips saved, the clips kept, or why the line was not exported.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="character"/> or <paramref name="phonemeCues"/> is null.</exception>
        /// <exception cref="ArgumentException">
        /// Thrown when <see cref="ClipExportOptions.FrameRate"/> is not 24, 25, 30 or 60, <see cref="ClipExportOptions.Output"/>
        /// is a file or a folder with no name, or a Blender export is asked for as Animation Clips.
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// Thrown before any work when the character has no FaceCue Brain, or FBX is chosen and Unity's FBX Exporter
        /// package is not installed. The message says what to change.
        /// </exception>
        /// <remarks>
        /// The same as <see cref="Export(GameObject, TextAsset, ExistingFiles, ClipExportOptions)"/>, for an emotion cue file
        /// kept somewhere other than beside the phoneme cue file, or for exporting the mouth alone.
        /// </remarks>
        public static ClipExportResult Export(GameObject character, TextAsset phonemeCues, TextAsset? emotionCues,
            ExistingFiles existingFiles, ClipExportOptions? options = null)
        {
            if (character == null) throw new ArgumentNullException(nameof(character));
            if (phonemeCues == null) throw new ArgumentNullException(nameof(phonemeCues));
            ClipExportSettings settings = Resolve(character, options);

            string cuePath = AssetDatabase.GetAssetPath(phonemeCues);
            var line = new ClipExportLine
            {
                PhonemeCues = phonemeCues,
                EmotionCues = emotionCues,
                Name = ClipExportOutput.LineName(string.IsNullOrEmpty(cuePath) ? phonemeCues.name : cuePath),
                Folder = OutputFolder(cuePath, settings),
            };
            List<ClipExportResult> results = RunLines(character, options, settings, new List<ClipExportLine> { line },
                existingFiles);
            return results.Count > 0
                ? results[0]
                : new ClipExportResult(line.Name, ClipExportStatus.KeptExisting, "", "", 0f, false, "");
        }

        /// <summary>
        /// Exports every line in a folder on a character, each with its own emotion cue file when it has one.
        /// </summary>
        /// <param name="character">The character, a scene object or a prefab, with a FaceCue Brain on it or inside it.</param>
        /// <param name="cueFolderPath">The folder the Cue Baker saved the lines to, under Assets/. Its subfolders are not read.</param>
        /// <param name="existingFiles">What happens when a line's clips already exist. Keep And Iterate keeps them, as Skip does.</param>
        /// <param name="options">Settings that differ from the Animation Clip Export window's. Null uses the window's for all of them.</param>
        /// <returns>One result per line, in the order of the cue files' names.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="character"/> is null.</exception>
        /// <exception cref="ArgumentException">
        /// Thrown when <paramref name="cueFolderPath"/> is null or empty, <see cref="ClipExportOptions.FrameRate"/> is not 24,
        /// 25, 30 or 60, <see cref="ClipExportOptions.Output"/> is a file or a folder with no name, or a Blender export is
        /// asked for as Animation Clips.
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// Thrown before any work when the folder holds no phoneme cue files, the character has no FaceCue Brain, or FBX is
        /// chosen and Unity's FBX Exporter package is not installed. The message says what to change.
        /// </exception>
        /// <remarks>
        /// One line's failure does not stop the rest. It is reported in its result and in the Console.
        /// </remarks>
        /// <example>
        /// <code>
        /// IReadOnlyList&lt;ClipExportResult&gt; results = FaceCueClipExport.ExportBatch(
        ///     character, "Assets/Cues/Chapter1", ExistingFiles.Skip, new ClipExportOptions { FrameRate = 30 });
        /// foreach (ClipExportResult r in results)
        ///     if (r.Status == ClipExportStatus.Failed) Debug.LogWarning(r);
        /// </code>
        /// </example>
        public static IReadOnlyList<ClipExportResult> ExportBatch(GameObject character, string cueFolderPath,
            ExistingFiles existingFiles, ClipExportOptions? options = null)
        {
            if (character == null) throw new ArgumentNullException(nameof(character));
            if (string.IsNullOrEmpty(cueFolderPath)) throw new ArgumentException("Name the folder.", nameof(cueFolderPath));
            ClipExportSettings settings = Resolve(character, options);

            string folder = cueFolderPath.Replace('\\', '/').TrimEnd('/');
            var lines = new List<ClipExportLine>();
            if (Directory.Exists(folder))
            {
                string[] files = Directory.GetFiles(folder, "*" + "_phonemes.json", SearchOption.TopDirectoryOnly);
                Array.Sort(files, StringComparer.Ordinal);
                foreach (string file in files)
                {
                    string path = file.Replace('\\', '/');
                    var cues = AssetDatabase.LoadAssetAtPath<TextAsset>(path);
                    if (cues == null) continue;
                    lines.Add(new ClipExportLine
                    {
                        PhonemeCues = cues,
                        EmotionCues = ClipExportOutput.FindEmotionCues(path),
                        Name = ClipExportOutput.LineName(path),
                        Folder = OutputFolder(path, settings),
                    });
                }
            }
            if (lines.Count == 0)
            {
                throw new InvalidOperationException(
                    "No phoneme cue files were found in this folder. Pick the folder the Cue Baker saved them to.");
            }

            return RunLines(character, options, settings, lines, existingFiles);
        }


        private static ClipExportSettings Resolve(GameObject character, ClipExportOptions? options)
        {
            ClipExportSettings s = ClipExportSettings.Load();
            if (options != null)
            {

                if (options.Destination.HasValue && options.Destination.Value != s.Destination)
                    s.UseDestination(options.Destination.Value);
                if (options.FileFormat.HasValue)
                {
                    if (s.Destination == ExportDestination.Blender && options.FileFormat.Value == ClipFileFormat.AnimationClip)
                        throw new ArgumentException("A Blender export is saved as FBX files. Leave File Format unset, or set it to FBX.",
                            nameof(options));
                    s.FileFormat = options.FileFormat.Value;
                }
                if (options.BrowsWithSpeech.HasValue) s.BrowsWithSpeech = options.BrowsWithSpeech.Value;
                if (options.HeadWithSpeech.HasValue) s.HeadWithSpeech = options.HeadWithSpeech.Value;
                if (options.FrameRate.HasValue) s.FrameRate = options.FrameRate.Value;
                if (options.KeyReduction.HasValue) s.KeyReduction = options.KeyReduction.Value;
                if (options.Meshes != null && options.Meshes.Count > 0)
                {
                    s.Meshes = new HashSet<string>(StringComparer.Ordinal);
                    foreach (SkinnedMeshRenderer smr in options.Meshes)
                        if (smr != null && smr.transform.IsChildOf(character.transform))
                            s.Meshes.Add(AnimationUtility.CalculateTransformPath(smr.transform, character.transform));
                }
                if (options.Output != null)
                {
                    if (options.Output.Where == OutputLocation.Place.File)
                        throw new ArgumentException("Clips are saved beside their cue files or into a folder, not into a file.",
                            nameof(options));
                    s.OutputBesideSource = options.Output.Where == OutputLocation.Place.BesideSource;
                    if (!s.OutputBesideSource) s.OutputFolder = options.Output.Target;
                }
            }

            if (!ClipExportSettings.IsFrameRate(s.FrameRate))
                throw new ArgumentException("The frame rate must be 24, 25, 30 or 60.", nameof(options));
            if (character.GetComponentInChildren<FaceCueBrain>(true) == null)
                throw new InvalidOperationException("This object has no FaceCue Brain. Pick a character set up with FaceCue.");
            if (s.EffectiveFileFormat == ClipFileFormat.Fbx && !ClipExportFbxWriter.ExporterAvailable)
                throw new InvalidOperationException(
                    "FBX needs Unity's FBX Exporter package. Install it from the Package Manager to save FBX files.");
            return s;
        }

        private static string OutputFolder(string cuePath, ClipExportSettings settings)
        {
            if (!ClipExportOutput.TryOutputFolder(cuePath, settings.Output, out string folder))
                throw new ArgumentException("Name the folder the clips are saved to.");
            return folder;
        }

        private static List<ClipExportResult> RunLines(GameObject character, ClipExportOptions? options,
            ClipExportSettings settings, List<ClipExportLine> lines, ExistingFiles existingFiles)
        {
            OverwritePolicy policy = existingFiles switch
            {
                ExistingFiles.Overwrite => OverwritePolicy.Overwrite,
                _ => OverwritePolicy.Skip,
            };
            return ClipExportRun.Run(character, options?.ClipRoot, lines, settings, ref policy, "");
        }
    }
}
#endif
