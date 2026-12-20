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
	/// One clip on a <see cref="FaceCueCognitiveEventsTrack"/>: the bound character thinks while the playhead
	/// is inside it, and looks away.
	/// </summary>
	/// <remarks>
	/// <para>
	/// The clip's start and length are the look-away's, and the thinking covers the same stretch. The
	/// Direction, Size, Timing and Head sections each either take the character's Thinking look-away settings
	/// or set their own values, the same values <see cref="EyesDriver.LookAwayThinking(in LookAwayRequest)"/>
	/// takes. The head is measured as if the eyes started centred, so the look is the same however the
	/// playhead arrives in the clip.
	/// </para>
	/// <para>
	/// The look-away needs the character's Thinking look-aways switched on
	/// (<see cref="EyesDriver.ThinkingLookAwaysEnabled"/>). Off, or with <see cref="LookAway"/> off, the clip
	/// brings the thinking without it. A new look target arriving during the clip ends the look-away early,
	/// as it does for any other.
	/// </para>
	/// </remarks>
	public sealed class FaceCueThinkingClip : PlayableAsset, ITimelineClipAsset
	{
		/// <summary>Whether the character looks away during the clip. Off, it thinks with its eyes where they are.</summary>
		[Tooltip("Looks away for the length of the clip, the way a person glances away while searching for a " +
		         "word, and looks back as it ends.\n\n" +
		         "Off, the character still thinks through the clip, and its eyes stay where they are.")]
		public bool LookAway = true;

		/// <summary>Whether <see cref="Vertical"/> and <see cref="Sideways"/> set the direction, rather than the character's settings.</summary>
		[Tooltip("Where this clip's direction comes from.\n\n" +
		         "Character's Setting: picked each time from the character's Thinking look-away settings.\n" +
		         "This Clip: the direction set below.")]
		public bool SetDirection;

		/// <summary>Up or down. Used when <see cref="SetDirection"/> is on.</summary>
		[Tooltip("This is the pitch axis.\n\n" +
		         "Whether the eyes go up or down.")]
		public LookAwayVertical Vertical = LookAwayVertical.Up;

		/// <summary>Whether the look also goes to a side, and which. Used when <see cref="SetDirection"/> is on.</summary>
		[Tooltip("This is the yaw axis.\n\n" +
		         "Whether the look also goes to one side, and which.\n\n" +
		         "None: straight up or down.\n" +
		         "Left: to the character's left.\n" +
		         "Right: to the character's right.")]
		public LookAwaySide Sideways = LookAwaySide.Centre;

		/// <summary>Whether <see cref="VerticalSizeDeg"/> and <see cref="HorizontalSizeDeg"/> set the size, rather than the character's settings.</summary>
		[Tooltip("Where this clip's size comes from.\n\n" +
		         "Character's Setting: picked each time from the character's Thinking look-away settings.\n" +
		         "This Clip: the sizes set below.")]
		public bool SetSize;

		/// <summary>How far up or down the eyes go, in degrees. Used when <see cref="SetSize"/> is on.</summary>
		[Tooltip("This is the pitch axis.\n\n" +
		         "How far up or down the eyes go.")]
		[Range(0f, 30f)] public float VerticalSizeDeg = 12f;

		/// <summary>
		/// How far to the side the eyes go, in degrees. Used when <see cref="SetSize"/> is on. A size set here
		/// sends the look to a side, unless <see cref="Sideways"/> is set to <see cref="LookAwaySide.Centre"/>.
		/// </summary>
		[Tooltip("This is the yaw axis.\n\n" +
		         "How far to the side the eyes go. A size set here sends every look to a side: Sideways picks " +
		         "which when the direction is set on this clip, and the character's settings pick it otherwise. " +
		         "With Sideways on None the look goes straight up or down, and this size is not used.")]
		[Range(0f, 30f)] public float HorizontalSizeDeg = 9f;

		/// <summary>Whether <see cref="AwayPaceMs"/> and <see cref="BackPaceMs"/> set the paces, rather than the character's settings.</summary>
		[Tooltip("Where this clip's paces come from.\n\n" +
		         "Character's Setting: the character's Away Pace and Back Pace.\n" +
		         "This Clip: the paces set below.")]
		public bool SetTiming;

		/// <summary>How quickly the eyes move away, in milliseconds. Lower is quicker. Used when <see cref="SetTiming"/> is on.</summary>
		[Tooltip("How quickly the eyes move away. Lower is quicker.")]
		[Range(10f, 500f)] public float AwayPaceMs = 50f;

		/// <summary>How quickly the eyes come back, in milliseconds. Lower is quicker. Used when <see cref="SetTiming"/> is on.</summary>
		[Tooltip("How quickly the eyes come back. Lower is quicker.")]
		[Range(10f, 500f)] public float BackPaceMs = 150f;

		/// <summary>Whether <see cref="HeadShare"/> and <see cref="EyeStretch"/> set the head, rather than the character's settings.</summary>
		[Tooltip("Where this clip's head movement comes from.\n\n" +
		         "Character's Setting: picked each time from the character's Thinking look-away settings.\n" +
		         "This Clip: the values set below.")]
		public bool SetHead;

		/// <summary>How much the head turns along with the eyes, as a share of the look from 0 to 1. Used when <see cref="SetHead"/> is on.</summary>
		[Tooltip("How much the head turns along with the eyes, as a share of the look.\n\n" +
		         "A little head movement keeps a look-away from reading as the eyes darting on their own.")]
		[Range(0f, 1f)] public float HeadShare = 0.1f;

		/// <summary>How far the eyes go before the head takes the rest of the look, from 0 (their comfortable range) to 1 (their full range). Used when <see cref="SetHead"/> is on.</summary>
		[Tooltip("How far the eyes go on their own before the head takes the rest of the look.\n\n" +
		         "Lower: the eyes stay within their comfortable range and the head turns more.\n" +
		         "Higher: the eyes use their full range, and the head turns only for a look beyond it.")]
		[Range(0f, 1f)] public float EyeStretch = 0.5f;

		/// <summary>
		/// The look-away this clip asks for: the fields of every section set on the clip, and the rest left
		/// empty for the character's settings to fill.
		/// </summary>
		/// <returns>The request. Its duration is left empty, since the clip's own length decides it.</returns>
		public LookAwayRequest ToRequest()
		{
			var request = new LookAwayRequest();
			if (SetDirection)
			{
				request.Vertical = Vertical;
				request.Side = Sideways;
			}
			if (SetSize)
			{
				request.VerticalDeg = VerticalSizeDeg;
				request.HorizontalDeg = HorizontalSizeDeg;
			}
			if (SetTiming)
			{
				request.AwayPaceMs = AwayPaceMs;
				request.BackPaceMs = BackPaceMs;
			}
			if (SetHead)
			{
				request.HeadShare = HeadShare;
				request.EyeStretch = EyeStretch;
			}
			return request;
		}

		/// <inheritdoc />
		/// <remarks>
		/// No blending, no Clip In and no Speed: a thought has no recording to trim or retime, and the thinking
		/// arrives and leaves on its own.
		/// </remarks>
		public ClipCaps clipCaps => ClipCaps.None;

		/// <inheritdoc />
		public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
		{
			var playable = ScriptPlayable<FaceCueThinkingClipBehaviour>.Create(graph);
			var behaviour = playable.GetBehaviour();
			behaviour.Clip = this;

			behaviour.OwnerKey = EmotionClipOwner.KeyFor(owner, this);
			return playable;
		}
	}






	internal sealed class FaceCueThinkingClipBehaviour : PlayableBehaviour
	{
		internal FaceCueThinkingClip Clip;
		internal TimelineClip TrackClip;
		internal long OwnerKey;

		private const double EndTolerance = 1e-3;

		private FaceCueBrain _brain;
		private FaceCueBrain.AuthoredCognitiveSpan _span;

		public override void ProcessFrame(Playable playable, FrameData info, object playerData)
		{

			if (!Application.isPlaying) return;

			var brain = playerData as FaceCueBrain;
			if (!ReferenceEquals(brain, _brain))
			{
				LetGo();
				_brain = brain;
			}
			if (_brain == null) return;



			double time = playable.GetTime();
			double duration = playable.GetDuration();
			if (AtEnd(time, duration))
			{
				LetGo();
				return;
			}

			if (_span == null &&
			    _brain.ClaimAuthoredCognitiveSpan(OwnerKey, CognitiveCategory.Cognitive, out _span))
				StartLookAway();

			_brain.FeedAuthoredCognitiveSpan(_span, (float)time, (float)duration);
		}

		public override void OnBehaviourPause(Playable playable, FrameData info)
		{

			if (info.effectiveWeight <= 0f || AtEnd(playable.GetTime(), playable.GetDuration())) LetGo();
		}

		private static bool AtEnd(double time, double duration) => time >= duration - EndTolerance;

		public override void OnPlayableDestroy(Playable playable)
		{
			if (_span != null && _brain != null) _brain.ReleaseAuthoredCognitiveSpanWhenUnclaimed(OwnerKey);
			_span = null;
			_brain = null;
		}

		private void StartLookAway()
		{
			if (Clip == null || !Clip.LookAway) return;
			EyesDriver eyes = _brain.Eyes;
			if (eyes == null) return;
			eyes.PlayThinkingLookAwayHeld(Clip.ToRequest(), OwnerKey, DrawKey);
		}


		private int DrawKey => TrackClip != null ? Mathf.RoundToInt((float)(TrackClip.start * 1000.0)) : 0;

		private void LetGo()
		{
			if (_span != null && _brain != null) _brain.ReleaseAuthoredCognitiveSpan(OwnerKey);
			_span = null;
		}
	}
}
#endif
