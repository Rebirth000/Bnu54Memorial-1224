// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if FACECUE_TIMELINE
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// One clip on a <see cref="FaceCueGazeTrack"/>: the transform the bound
	/// character looks at while the playhead is inside it.
	/// </summary>
	/// <remarks>
	/// <para>
	/// <see cref="Target"/> is an <see cref="ExposedReference{T}"/> because a clip
	/// is an asset and cannot hold a scene object directly. Timeline resolves it
	/// against the playable director when the graph is built, so one timeline can
	/// drive different scene objects from different directors.
	/// </para>
	/// <para>
	/// A clip with no target assigned gives the look back for as long as it plays,
	/// exactly as a gap between clips does: the bound character returns to its look
	/// target source, or eases back to rest when it has none.
	/// </para>
	/// <para>
	/// The clip supports no blending, easing, clip-in or speed. The character looks
	/// at one thing at a time, so where two clips overlap the later one takes the
	/// look over as it starts, and a look has no internal timeline to trim or rescale.
	/// </para>
	/// </remarks>
	/// <example>
	/// <code>
	/// // author three looks and a release, all on one gaze track:
	/// //   0.0s - 4.0s   Target = CameraLookAt
	/// //   4.0s - 5.5s   Target = WindowLookAt
	/// //   5.5s - 9.0s   Target = CameraLookAt
	/// //   9.0s - 10.0s  Target = (none), the look is given back, as in a gap
	/// </code>
	/// </example>
	/// <seealso cref="FaceCueGazeTrack"/>
	public class FaceCueGazeClip : PlayableAsset, ITimelineClipAsset
	{
		[Tooltip("What the character looks at while this clip plays.\n\n" +
		         "Left empty, the clip gives the look back, the same as a gap on the track: the character " +
		         "returns to its Look Target Source, or eases back to rest if it has none.")]
		public ExposedReference<Transform> Target;

		/// <summary>Whether <see cref="PaceRelaxation"/> sets this look's pace, rather than the character's setting.</summary>
		[Tooltip("Where this look's pace comes from.\n\n" +
		         "Character's Setting: the character's Pace Relaxation.\n" +
		         "This Clip: the value set below.")]
		public bool SetPace;

		/// <summary>
		/// How calmly the head turns into this clip's look, from 0 (brisk) to 1. Used when <see cref="SetPace"/> is on.
		/// </summary>
		[Tooltip("How calmly the head turns into this look.\n\n" +
		         "Lower: brisk.\n" +
		         "Higher: the head eases into the turn and reaches a lower top speed, and still lands where it " +
		         "would.\n\n" +
		         "Past the middle the pace is slower than people turn in everyday looking.")]
		[Range(0f, 1f)] public float PaceRelaxation = 0.5f;

		/// <summary>Whether <see cref="LookBalance"/> and <see cref="WhenItTires"/> set this look's balance, rather than the character's settings.</summary>
		[Tooltip("Where this look's balance comes from.\n\n" +
		         "Character's Setting: the character's Look Balance and When It Tires.\n" +
		         "This Clip: the values set below.")]
		public bool SetBalance;

		/// <summary>
		/// How much of this clip's look the eyes carry against the head and body, from 0 to 1, the middle being the
		/// character's ordinary look. Used when <see cref="SetBalance"/> is on.
		/// </summary>
		[Tooltip("How much of this look the eyes carry, against the head and body.\n\n" +
		         "Lower: the eyes take more and the head holds back, for a sidelong look.\n" +
		         "Higher: the head and body take more, and the character turns to face what it looks at.\n\n" +
		         "The middle is the character's ordinary look. Biomechanical engine only.")]
		[Range(0f, 1f)] public float LookBalance = 0.5f;

		/// <summary>What this clip's look does once holding it tires the character. Used when <see cref="SetBalance"/> is on.</summary>
		[Tooltip("What this look does once holding it tires the character, when its balance is away from the middle.\n\n" +
		         "Body Wins: the look eases back toward the character's ordinary look.\n" +
		         "Balance Holds: the look keeps its balance for as long as the clip plays.\n\n" +
		         "Biomechanical engine only.")]
		public LookBalanceTiring WhenItTires = LookBalanceTiring.BodyWins;

		/// <summary>Whether <see cref="Settling"/>, <see cref="SettleDelay"/> and <see cref="SettleTime"/> set how this look finishes, rather than the character's settings.</summary>
		[Tooltip("Where this look's settling comes from.\n\n" +
		         "Character's Setting: the character's Settling, Settle Delay and Settle Time.\n" +
		         "This Clip: the values set below.")]
		public bool SetSettling;

		/// <summary>How the head finishes this clip's look once the eyes have landed on it. Used when <see cref="SetSettling"/> is on.</summary>
		[Tooltip("How the head finishes this look once the eyes have landed on it.\n\n" +
		         "Straight In: the head comes round to the look in one move.\n" +
		         "Land Short & Settle: the head stops short, then comes round after Settle Delay and over Settle Time, " +
		         "and the eyes ease back toward centre.\n" +
		         "Land Short & Stay: the head stays where the look landed, and the eyes keep the rest.\n\n" +
		         "It shows on looks to the side. The more Look Balance leaves to the eyes, the less there is for the head " +
		         "to come round to. Biomechanical engine only.")]
		public LookSettling Settling = LookSettling.StraightIn;

		/// <summary>How long this clip's look holds after landing before the head comes round, in seconds. Used when <see cref="SetSettling"/> is on and <see cref="Settling"/> is Land Short &amp; Settle.</summary>
		[Tooltip("How long the look holds after landing before the head starts coming round.\n\n" +
		         "Longer: the eyes hold the look alone for a while, as in a double take.\n" +
		         "Shorter: the head follows almost at once.")]
		[Range(0f, 5f)] public float SettleDelay = 0.4f;

		/// <summary>How long the head takes to come round once it starts, in seconds. Used when <see cref="SetSettling"/> is on and <see cref="Settling"/> is Land Short &amp; Settle.</summary>
		[Tooltip("How long the head takes to come round once it starts.\n\n" +
		         "Longer: an unhurried follow-through.\n" +
		         "Shorter: the head catches up briskly.")]
		[Range(0f, 5f)] public float SettleTime = 0.8f;

		/// <inheritdoc />
		public ClipCaps clipCaps => ClipCaps.None;

		/// <inheritdoc />
		public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
		{
			var playable = ScriptPlayable<FaceCueGazeClipBehaviour>.Create(graph);
			var behaviour = playable.GetBehaviour();
			behaviour.Target = Target.Resolve(graph.GetResolver());
			behaviour.Style = new LookStyle
			{
				PaceRelaxation = SetPace ? PaceRelaxation : (float?)null,
				LookBalance = SetBalance ? LookBalance : (float?)null,
				WhenItTires = SetBalance ? WhenItTires : (LookBalanceTiring?)null,
				Settling = SetSettling ? Settling : (LookSettling?)null,
				SettleDelay = SetSettling ? SettleDelay : (float?)null,
				SettleTime = SetSettling ? SettleTime : (float?)null,
			};
			behaviour.DisplayName = name;
			return playable;
		}
	}

	/// <summary>
	/// Per-clip data carrier for the gaze track. Holds the resolved look target,
	/// the track mixer does the driving.
	/// </summary>
	public class FaceCueGazeClipBehaviour : PlayableBehaviour
	{
		/// <summary>The scene transform this clip aims at, or null to look at nothing.</summary>
		public Transform Target;

		/// <summary>How this clip's look is made. Empty fields take the character's own settings.</summary>
		public LookStyle Style;

		/// <summary>Clip asset name, for diagnostics.</summary>
		public string DisplayName;
	}
}
#endif
