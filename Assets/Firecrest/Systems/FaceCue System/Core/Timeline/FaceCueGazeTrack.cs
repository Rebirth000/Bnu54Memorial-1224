// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if FACECUE_TIMELINE
using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Firecrest.Systems.FaceCue
{







	/// <summary>
	/// Timeline track that aims a character's gaze at scene transforms. Bind the
	/// character's <see cref="FaceCueBrain"/> and author
	/// <see cref="FaceCueGazeClip"/>s on it, one per look.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Gaze is an exclusive channel and its clips do not blend: where clips
	/// overlap, the later one takes the look over as it starts.
	/// A gap between clips releases the track's claim, so the character returns to
	/// its look target source, or eases off exactly as it would had game code nulled
	/// the target, keeping the dwell and return the gaze model normally applies.
	/// A clip with no target does the same for as long as it plays.
	/// </para>
	/// <para>
	/// The track claims the look-target override under its own ownership rather
	/// than anonymously. It releases only its own claim, when the track runs dry,
	/// when the binding changes, or when the graph is destroyed.
	/// </para>
	/// <para>
	/// This track sets targets, it never forces an instant release. A cut that
	/// has to drop the look with no easing at all wants
	/// <see cref="EyesDriver.ReleaseGazeImmediate"/> from a signal instead, which
	/// is built for takeovers and snaps the chain on purpose.
	/// </para>
	/// </remarks>
	/// <seealso cref="FaceCueGazeClip"/>
	/// <seealso cref="FaceCueBrain.SetLookTarget(object, Transform)"/>
	[DisplayName("FaceCue/Gaze")]
	[TrackColor(0.45f, 0.75f, 0.50f)]
	[TrackBindingType(typeof(FaceCueBrain))]
	[TrackClipType(typeof(FaceCueGazeClip))]
	public class FaceCueGazeTrack : TrackAsset
	{
		/// <inheritdoc />
		public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
		{
			return ScriptPlayable<FaceCueGazeMixerBehaviour>.Create(graph, inputCount);
		}
	}
}
#endif
