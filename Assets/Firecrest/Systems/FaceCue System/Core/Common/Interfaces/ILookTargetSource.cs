// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// Tells FaceCue what a character should look at. The steady way to give a character a look
	/// target: implement it in your game's targeting or AI and assign it to the character's
	/// <see cref="FaceCueBrain.LookTargetSource"/>.
	/// </summary>
	/// <remarks>
	/// <para>
	/// The target is read every frame, so return it cheaply and without side effects.
	/// </para>
	/// <para>
	/// With no source assigned, or a null target, the eyes go back to the character's own resting
	/// gaze, the small glances and drift it makes when nothing holds its attention, and the head
	/// eases back onto your animation. For a one-off look your game decides,
	/// set an override on the brain instead, <see cref="FaceCueBrain.SetLookTarget(Transform)"/>.
	/// </para>
	/// </remarks>
	public interface ILookTargetSource
	{
		/// <summary>
		/// The transform the character should look at, or null for none.
		/// </summary>
		/// <remarks>
		/// A source that shares the character with another look-at system, an Animator for example,
		/// returns null while the other system has the eyes.
		/// </remarks>
		Transform CurrentTarget { get; }

		/// <summary>
		/// Whether the character can currently see <see cref="CurrentTarget"/>. A source that does
		/// not implement it reports every target visible.
		/// </summary>
		/// <remarks>
		/// <para>
		/// While it is false, the character keeps following a moving target at the speed it last
		/// saw it move, the way a person tracks something that passes behind cover, instead of
		/// stopping dead. Drive it from your own occlusion or line-of-sight checks: FaceCue never
		/// works out visibility itself.
		/// </para>
		/// <para>
		/// It does not take the target away. Returning null from <see cref="CurrentTarget"/> does
		/// that, at once, so never use this to switch looking on and off. Only the Biomechanical
		/// gaze engine reads it.
		/// </para>
		/// </remarks>
		bool CurrentTargetVisible => true;

		/// <summary>
		/// Another FaceCue character the character should look at, or null for none. Optional: a
		/// source that does not implement it names no character, and <see cref="CurrentTarget"/>
		/// alone decides.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Return a character when the target is another FaceCue character, so FaceCue knows whom
		/// the character looks at and aims at the part <see cref="CurrentTargetPart"/> names. When a
		/// source returns both a character and a transform, the character is used.
		/// </para>
		/// <para>
		/// A character that has been destroyed, or the character itself, counts as none, and
		/// <see cref="CurrentTarget"/> is used instead.
		/// </para>
		/// </remarks>
		FaceCueCharacter CurrentTargetCharacter => null;

		/// <summary>
		/// Which part of <see cref="CurrentTargetCharacter"/> to look at. Optional: a source that does
		/// not implement it aims at the eyes. Read only while it names a character.
		/// </summary>
		LookAtPart CurrentTargetPart => LookAtPart.Eyes;
	}
}
