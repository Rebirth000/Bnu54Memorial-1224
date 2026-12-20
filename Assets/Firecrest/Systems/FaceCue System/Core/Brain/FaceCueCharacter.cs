// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{





	/// <summary>
	/// A character as FaceCue sees it, and the type other characters are named by. Every call that names
	/// another character, such as <see cref="FaceCueBrain.SetLookTargetCharacter(FaceCueCharacter, LookAtPart)"/>,
	/// takes one.
	/// </summary>
	/// <remarks>
	/// <para>
	/// You never add this component yourself. A <see cref="FaceCueBrain"/> is a FaceCue character, so pass the
	/// character's brain wherever a <c>FaceCueCharacter</c> is asked for.
	/// </para>
	/// <para>
	/// Every FaceCue character has a <see cref="SpeakerContext"/> and a <see cref="ListenerContext"/> beside it,
	/// added with it.
	/// </para>
	/// </remarks>
	[RequireComponent(typeof(SpeakerContext))]
	[RequireComponent(typeof(ListenerContext))]
	public abstract class FaceCueCharacter : MonoBehaviour
	{
		/// <summary>The character's Speaker Context, which every FaceCue character has.</summary>
		public abstract SpeakerContext Speaker { get; }

		/// <summary>The character's Listener Context, which every FaceCue character has.</summary>
		public abstract ListenerContext Listener { get; }

		/// <summary>
		/// A transform FaceCue keeps on one part of this character, for anything that needs to follow that
		/// part: a camera's look-at target, an aim constraint, or another character's look.
		/// </summary>
		/// <param name="part">The part to follow: the eyes, the mouth, or the body.</param>
		/// <returns>
		/// The transform kept on that part. The same transform every time for a given part, for as long as the
		/// character exists.
		/// </returns>
		/// <exception cref="ArgumentOutOfRangeException">
		/// Thrown when <paramref name="part"/> is not one of the <see cref="LookAtPart"/> values.
		/// </exception>
		/// <remarks>
		/// <para>
		/// The transform is made the first time anyone asks for that part. It is hidden, it is never saved with
		/// the scene, and it goes when the character is destroyed. FaceCue places it, so do not move, parent or
		/// destroy it yourself.
		/// </para>
		/// <para>
		/// FaceCue places it every frame from the finished character, so it sits where the part is drawn. To follow
		/// a part, read the transform every frame, in LateUpdate or in your camera system's own update, and the
		/// follow is smooth on any setting. On the default settings FaceCue finishes a character after the game's
		/// own LateUpdate, so that read is where the part was drawn on the previous frame. When the character
		/// finishes inside its own update (Solve set to Main Thread, or Apply At set to At Character LateUpdate), a
		/// LateUpdate that runs after the character's already reads this frame's point. To read the point the frame
		/// is drawn with, on every frame and on any setting, read it from the character's <see cref="OnPostApply"/>
		/// event. While the character is disabled, the transform stays where the part was last drawn.
		/// </para>
		/// <para>
		/// A look set with <see cref="FaceCueBrain.SetLookTargetCharacter(FaceCueCharacter, LookAtPart)"/> aims
		/// at this same transform, so a camera framing a part and a character looking at it always agree.
		/// </para>
		/// <para>Call it on the main thread.</para>
		/// </remarks>
		/// <example>
		/// <code>
		/// // a Cinemachine camera keeps the captain's eyes in frame
		/// shotCamera.LookAt = captain.GetLookAtPartTransform(LookAtPart.Eyes);
		///
		/// // an aim constraint follows the captain's mouth
		/// var source = new ConstraintSource
		/// {
		///     sourceTransform = captain.GetLookAtPartTransform(LookAtPart.Mouth),
		///     weight = 1f,
		/// };
		/// microphoneAim.AddSource(source);
		/// </code>
		/// </example>
		/// <seealso cref="GetLookAtPartPosition(LookAtPart)"/>
		public abstract Transform GetLookAtPartTransform(LookAtPart part);

		/// <summary>
		/// Where one part of this character is, in world space: the position of the transform
		/// <see cref="GetLookAtPartTransform(LookAtPart)"/> keeps on that part.
		/// </summary>
		/// <param name="part">The part to locate: the eyes, the mouth, or the body.</param>
		/// <returns>The part's position in world space, where FaceCue last placed it.</returns>
		/// <exception cref="ArgumentOutOfRangeException">
		/// Thrown when <paramref name="part"/> is not one of the <see cref="LookAtPart"/> values.
		/// </exception>
		/// <remarks>
		/// <para>
		/// For code that needs the point rather than something to follow, such as a distance check or a raycast.
		/// It reads the same transform, so its timing is the one <see cref="GetLookAtPartTransform(LookAtPart)"/>
		/// describes: read it every frame to follow a part smoothly, and on the default settings that read is
		/// where the part was drawn on the previous frame.
		/// </para>
		/// <para>Asking makes the part's transform if nobody has asked for it yet. Call it on the main thread.</para>
		/// </remarks>
		/// <example>
		/// <code>
		/// // is the guard close enough to whisper to the captain?
		/// float distance = Vector3.Distance(
		///     guard.GetLookAtPartPosition(LookAtPart.Mouth),
		///     captain.GetLookAtPartPosition(LookAtPart.Eyes));
		/// </code>
		/// </example>
		public abstract Vector3 GetLookAtPartPosition(LookAtPart part);

		/// <summary>
		/// Raised once every frame with the frame's final result for this character, after FaceCue has written its
		/// last result to the character for the frame. When it is raised, the character's bones, blendshape weights
		/// and part transforms hold the values the frame is drawn with.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Use it to follow something FaceCue moves with the result the frame is drawn with, such as a camera framing
		/// the eyes, an object held at the mouth or a line drawn from the face. It is raised on the main thread after
		/// every script's LateUpdate and before the frame is rendered, so what a handler moves still reaches this
		/// frame's image. Where in that stretch it comes depends on the character's Solve and Apply At settings, and
		/// it always comes after FaceCue's last write.
		/// </para>
		/// <para>
		/// It is raised on every frame the character is enabled in play mode, whether or not anything changed,
		/// including while the character is frozen or culled. It is not raised while the character's FaceCue Brain is
		/// disabled or its object is inactive, and never outside play mode, where <see cref="OnPostPreviewApply"/> is
		/// raised instead.
		/// </para>
		/// <para>
		/// It is also the place to read the character and act on what it is doing: every read of this character's
		/// own members there is this frame's, and nothing waits. Anything a handler asks of FaceCue reaches the next
		/// frame's character. No order between characters is
		/// promised, so a handler that reads another character should read it from that character's own event.
		/// </para>
		/// </remarks>
		/// <example>
		/// <code>
		/// // keep the close-up camera on the captain's eyes as they are drawn
		/// captain.OnPostApply += character =>
		///     closeUpCamera.transform.LookAt(character.GetLookAtPartPosition(LookAtPart.Eyes));
		/// </code>
		/// </example>
		/// <seealso cref="GetLookAtPartTransform(LookAtPart)"/>
		public event Action<FaceCueCharacter> OnPostApply;

		/// <summary>
		/// Raised outside play mode each time FaceCue writes a result to this character while something previews it
		/// in the editor, such as the clip composer.
		/// </summary>
		/// <remarks>
		/// <para>
		/// The editor counterpart of <see cref="OnPostApply"/>, kept separate so that code written for play mode never
		/// runs in edit mode by surprise. It is raised only while a preview drives the character, once for each result
		/// the preview writes, not on every editor frame.
		/// </para>
		/// <para>Handlers run on the main thread.</para>
		/// </remarks>
		public event Action<FaceCueCharacter> OnPostPreviewApply;


		internal bool PostApplyListened => OnPostApply != null;

		internal void RaisePostApply() => OnPostApply?.Invoke(this);

		internal void RaisePostPreviewApply() => OnPostPreviewApply?.Invoke(this);
	}
}
