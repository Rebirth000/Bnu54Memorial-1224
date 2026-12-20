// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable
#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{
    /// <summary>
    /// Which application a <see cref="FaceCueClipExport"/> call makes its clips for, the Animation Clip Export's Export Destination.
    /// </summary>
    /// <remarks>
    /// Each destination starts on its own frame rate and its own output folder, which a call can override like any other
    /// setting.
    /// </remarks>
    public enum ExportDestination
    {
        /// <summary>Clips for an Animator or a Timeline in this project, as Animation Clips or FBX files.</summary>
        Unity = 0,

        /// <summary>FBX files for a character in Blender. Needs Unity's FBX Exporter package.</summary>
        Blender = 1,
    }

    /// <summary>The kind of file each clip is saved as, the Animation Clip Export's File Format.</summary>
    public enum ClipFileFormat
    {
        /// <summary>Unity's own Animation Clip, a .anim file. The smallest and most precise in Unity.</summary>
        AnimationClip = 0,

        /// <summary>An FBX file, for pipelines that move animation as FBX. Needs Unity's FBX Exporter package.</summary>
        Fbx = 1,
    }

    /// <summary>How many keys each clip keeps, the Animation Clip Export's Key Reduction.</summary>
    /// <remarks>
    /// The motion looks the same at every step, only the size of the clips changes. The clip that moves the head keeps
    /// every key at every step, and an FBX file is keyed on every frame whatever the step.
    /// </remarks>
    public enum KeyReduction
    {
        /// <summary>A key on every frame.</summary>
        None = 0,

        /// <summary>Fewer keys.</summary>
        Light = 1,

        /// <summary>The fewest keys.</summary>
        Strong = 2,
    }

    /// <summary>How the export of one line ended.</summary>
    public enum ClipExportStatus
    {
        /// <summary>The line's clips were saved.</summary>
        Exported = 0,

        /// <summary>The line's clips already existed and were kept, because of <see cref="ExistingFiles.Skip"/>.</summary>
        KeptExisting = 1,

        /// <summary>The line was not exported. <see cref="ClipExportResult.Message"/> says why.</summary>
        Failed = 2,
    }

    /// <summary>
    /// The settings of one <see cref="FaceCueClipExport"/> call, for any that should differ from the Animation Clip Export window's.
    /// </summary>
    /// <remarks>
    /// Every member left unset takes the value the Animation Clip Export window last saved, so a call and a window export with the
    /// same settings save the same clips.
    /// </remarks>
    /// <example>
    /// <code>
    /// var options = new ClipExportOptions
    /// {
    ///     HeadWithSpeech = true,
    ///     Output = OutputLocation.Folder("Assets/Animation/Lines"),
    /// };
    /// FaceCueClipExport.ExportBatch(character, "Assets/Cues/Chapter1", ExistingFiles.Overwrite, options);
    /// </code>
    /// </example>
    public sealed class ClipExportOptions
    {
        /// <summary>
        /// Which application the clips are made for. Setting a destination other than the window's also takes that
        /// destination's own frame rate and output folder, unless <see cref="FrameRate"/> or <see cref="Output"/> is set too.
        /// </summary>
        public ExportDestination? Destination { get; set; }

        /// <summary>
        /// The kind of file each clip is saved as. <see cref="ClipFileFormat.Fbx"/> needs Unity's FBX Exporter package.
        /// <see cref="ExportDestination.Blender"/> saves FBX files whatever this is set to, and does not accept
        /// <see cref="ClipFileFormat.AnimationClip"/>.
        /// </summary>
        public ClipFileFormat? FileFormat { get; set; }

        /// <summary>
        /// Includes the brow movement that follows the voice. False leaves the clips with the mouth and the emotion only.
        /// </summary>
        public bool? BrowsWithSpeech { get; set; }

        /// <summary>
        /// Also saves the head movement that follows the voice, as a second clip whose name ends in _bones, made to play on
        /// an additive layer above the character's own animation. False saves no head clip.
        /// </summary>
        /// <remarks>The head clip is made for a character standing or sitting upright.</remarks>
        public bool? HeadWithSpeech { get; set; }

        /// <summary>How many times a second the clips are keyed: 24, 25, 30 or 60.</summary>
        /// <remarks>
        /// Below 60 the clips hold the same performance as at 60, keyed less often, so a line exported at two rates moves
        /// the same way at both.
        /// </remarks>
        public int? FrameRate { get; set; }

        /// <summary>
        /// The character's meshes whose blend shapes the clips carry, each a renderer on the character or inside it. Null or
        /// empty carries every mesh FaceCue moves.
        /// </summary>
        /// <remarks>
        /// Leave a mesh out when something else already drives its shapes, or when the application the clips go to moves
        /// it from another mesh. A renderer that is not part of the character is ignored.
        /// </remarks>
        public IReadOnlyList<SkinnedMeshRenderer>? Meshes { get; set; }

        /// <summary>
        /// The object the clips play from: the character, an object inside it, or one above it. Unset uses the character's
        /// Animator.
        /// </summary>
        public Transform? ClipRoot { get; set; }

        /// <summary>How many keys each clip keeps.</summary>
        public KeyReduction? KeyReduction { get; set; }

        /// <summary>
        /// Where the clips are saved: beside each phoneme cue file, or into a folder, inside the project or anywhere on disk.
        /// <see cref="OutputLocation.File"/> is not accepted.
        /// </summary>
        /// <remarks>
        /// Clips for Unity play once they are inside the project's Assets folder, so a folder there suits them best. A
        /// folder outside the project suits a Blender export.
        /// </remarks>
        public OutputLocation? Output { get; set; }
    }

    /// <summary>The outcome of one line's export.</summary>
    public sealed class ClipExportResult
    {
        internal ClipExportResult(string line, ClipExportStatus status, string shapesClipPath, string bonesClipPath,
            float length, bool correctivesLeftOut, string message)
        {
            Line = line;
            Status = status;
            ShapesClipPath = shapesClipPath;
            BonesClipPath = bonesClipPath;
            Length = length;
            CorrectivesLeftOut = correctivesLeftOut;
            Message = message;
        }

        /// <summary>The line's name, which its clips are named after.</summary>
        public string Line { get; }

        /// <summary>How the export ended.</summary>
        public ClipExportStatus Status { get; }

        /// <summary>
        /// The path of the clip that moves the face, its name ending in _shapes: the one saved, or the one kept. An asset
        /// path inside the project, a full path outside it. Empty when there is none.
        /// </summary>
        public string ShapesClipPath { get; }

        /// <summary>
        /// The path of the clip that moves the head, its name ending in _bones: the one saved, or the one kept. An asset
        /// path inside the project, a full path outside it. Empty when <see cref="ClipExportOptions.HeadWithSpeech"/> is
        /// off or there is none.
        /// </summary>
        public string BonesClipPath { get; }

        /// <summary>The clips' length in seconds: the line, and a moment after it for the face to settle.</summary>
        public float Length { get; }

        /// <summary>
        /// True when the character's Bone Driver could not be included, so the clips carry FaceCue's shapes without the
        /// corrective shapes it adds. In Unity the Bone Driver adds them back when the clip plays.
        /// </summary>
        public bool CorrectivesLeftOut { get; }

        /// <summary>Why the line was not exported, or empty when it was.</summary>
        public string Message { get; }

        /// <summary>The line, the status and, when there is one, the message, on one line.</summary>
        /// <returns>A one-line description for a log.</returns>
        public override string ToString() =>
            string.IsNullOrEmpty(Message) ? $"{Line}: {Status}" : $"{Line}: {Status}, {Message}";
    }
}
#endif
