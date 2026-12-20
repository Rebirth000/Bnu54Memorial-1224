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
	/// Which way a look-away goes on the vertical axis.
	/// </summary>
	public enum LookAwayVertical
	{
		/// <summary>Picked from the character's own look-away settings.</summary>
		Drawn = 0,

		/// <summary>Upward.</summary>
		Up = 1,

		/// <summary>Downward.</summary>
		Down = 2,
	}

	/// <summary>
	/// Which way a look-away goes on the horizontal axis.
	/// </summary>
	public enum LookAwaySide
	{
		/// <summary>Picked from the character's own look-away settings, which decide both whether the look goes to a side and which one.</summary>
		Drawn = 0,

		/// <summary>No sideways part. The look goes straight up or down.</summary>
		Centre = 1,

		/// <summary>To the character's left.</summary>
		Left = 2,

		/// <summary>To the character's right.</summary>
		Right = 3,
	}

	/// <summary>
	/// What a request for a look-away came to.
	/// </summary>
	public enum LookAwayOutcome
	{
		/// <summary>The look-away started.</summary>
		Started = 0,

		/// <summary>One was already playing, and this one replaced it.</summary>
		Restarted = 1,

		/// <summary>Nothing played. <see cref="LookAwayResult.Refusal"/> says why.</summary>
		Refused = 2,
	}

	/// <summary>
	/// Why a request for a look-away was refused.
	/// </summary>
	public enum LookAwayRefusal
	{
		/// <summary>Not refused.</summary>
		None = 0,

		/// <summary>The Eyes driver is not driving the eyes: it is disabled, or not set to Active.</summary>
		Inactive = 1,

		/// <summary>The character has no eyes for the driver to move.</summary>
		NoEyes = 2,

		/// <summary>This kind of look-away is switched off on the character.</summary>
		Disabled = 3,
	}

	/// <summary>
	/// The answer to a request for a look-away: whether it played, and when.
	/// </summary>
	public readonly struct LookAwayResult
	{
		/// <summary>Whether the look-away started, replaced one already playing, or was refused.</summary>
		public LookAwayOutcome Outcome { get; }

		/// <summary>Why the request was refused, or <see cref="LookAwayRefusal.None"/> when it was not.</summary>
		public LookAwayRefusal Refusal { get; }

		/// <summary>When the look-away started, on the character's own clock, in seconds. Zero when refused.</summary>
		public float StartTime { get; }

		/// <summary>True when the look-away plays, whether it started fresh or replaced one already playing.</summary>
		public bool Accepted => Outcome != LookAwayOutcome.Refused;

		internal LookAwayResult(LookAwayOutcome outcome, LookAwayRefusal refusal, float startTime)
		{
			Outcome = outcome;
			Refusal = refusal;
			StartTime = startTime;
		}

		internal static LookAwayResult Refused(LookAwayRefusal refusal)
			=> new LookAwayResult(LookAwayOutcome.Refused, refusal, 0f);
	}

	/// <summary>
	/// Describes one look-away. Every field left empty is picked from the character's own
	/// look-away settings, and every field that is set is used exactly as given.
	/// </summary>
	/// <remarks>
	/// <para>
	/// The default value, every field empty, asks for an ordinary look-away in the
	/// character's own style.
	/// </para>
	/// <para>
	/// Sizes are magnitudes in degrees. <see cref="Vertical"/> and <see cref="Side"/> give the
	/// directions. A vertical size of 0 with a side gives a look straight to that side.
	/// </para>
	/// </remarks>
	/// <seealso cref="EyesDriver.LookAwayThinking(in LookAwayRequest)"/>
	public struct LookAwayRequest
	{
		/// <summary>Up, down, or picked from the character's settings.</summary>
		public LookAwayVertical Vertical;

		/// <summary>How far up or down the eyes go, in degrees. Empty picks it from the character's settings.</summary>
		public float? VerticalDeg;

		/// <summary>Left, right, no sideways part, or picked from the character's settings.</summary>
		public LookAwaySide Side;

		/// <summary>How far to the side the eyes go, in degrees. Empty picks it from the character's settings. Ignored when <see cref="Side"/> is <see cref="LookAwaySide.Centre"/>.</summary>
		public float? HorizontalDeg;

		/// <summary>How long the eyes stay away before coming back, in seconds. Empty picks it from the character's settings.</summary>
		public float? DurationSec;

		/// <summary>How much the head turns along with the eyes, as a share of the look from 0 to 1. Empty picks it from the character's settings.</summary>
		public float? HeadShare;

		/// <summary>How far the eyes go before the head takes the rest of the look, from 0 (their comfortable range) to 1 (their full range). Empty uses the character's Eye Stretch.</summary>
		public float? EyeStretch;

		/// <summary>How quickly the eyes move away, in milliseconds. Lower is quicker. Empty uses the character's Away Pace.</summary>
		public float? AwayPaceMs;

		/// <summary>How quickly the eyes come back, in milliseconds. Lower is quicker. Empty uses the character's Back Pace.</summary>
		public float? BackPaceMs;
	}


	internal enum LookAwaySidewaysDirection
	{
		[InspectorName("Same Way")] SameWay = 0,
		Varies = 1,
	}



	internal enum LookAwayGestureLean
	{
		Strain = 0,
		Size = 1,
	}








	[Serializable]
	internal sealed class LookAwayShape
	{
		[Tooltip("This is the pitch axis.\n\n" +
		         "How far up or down the eyes go when the character looks away. Each look-away " +
		         "picks its size from the range, so no two are quite alike.\n\n" +
		         "A bigger look reads as reaching harder for the thought. When a look goes " +
		         "further than the eyes comfortably can, the head turns to help.")]
		[SerializeField] private Vector2 _verticalSizeDeg = new Vector2(8f, 16f);

		[Tooltip("How long a look-away lasts when a single moment is marked as thinking. " +
		         "Each one picks its length from the range.\n\n" +
		         "A whole phrase marked as thinking is different: its look-away lasts as long " +
		         "as the phrase.")]
		[SerializeField] private Vector2 _momentLengthSec = new Vector2(0.6f, 1.1f);

		[Tooltip("How much the head turns along with the eyes, as a share of the look. Each " +
		         "look-away picks its own amount from the range, mostly small, and larger when " +
		         "the eyes have to reach further.\n\n" +
		         "A little head movement keeps a look-away from reading as the eyes darting on " +
		         "their own.")]
		[SerializeField] private Vector2 _headShare = new Vector2(0f, 0.25f);

		[Tooltip("This is the pitch axis.\n\n" +
		         "How often a look-away goes up rather than down. People searching for a word " +
		         "tend to look up more often than down.")]
		[SerializeField, Range(0f, 1f)] private float _upChance = 0.8f;

		[Tooltip("This is the yaw axis.\n\n" +
		         "How often a look-away also goes to one side, turning it into a diagonal look.")]
		[SerializeField, Range(0f, 1f)] private float _sidewaysChance = 0.3f;

		[Tooltip("This is the yaw axis.\n\n" +
		         "How far to the side the eyes go, on a look-away that goes sideways. Each one " +
		         "picks its size from the range.")]
		[SerializeField] private Vector2 _horizontalSizeDeg = new Vector2(6f, 12f);

		[Tooltip("Which side a sideways look-away goes to.\n\n" +
		         "Same Way: always the same side for this character, like a habit.\n" +
		         "Varies: either side, picked each time.")]
		[SerializeField] private LookAwaySidewaysDirection _sidewaysDirection = LookAwaySidewaysDirection.SameWay;

		[Tooltip("How far the eyes go on their own before the head takes the rest of the look.\n\n" +
		         "Lower: the eyes stay within their comfortable range and the head turns more.\n" +
		         "Higher: the eyes use their full range, and the head turns only for a look beyond it.")]
		[SerializeField, Range(0f, 1f)] private float _eyeStretch = 0.5f;

		[Tooltip("How often the character blinks as its eyes leave, and again as they come back.\n\n" +
		         "A blink that rides the look stays quick, never longer than the character's " +
		         "ordinary blink.")]
		[SerializeField, Range(0f, 1f)] private float _blinkChance = 0.5f;

		[Tooltip("How much of a look-away comes before the moment it marks. People look away " +
		         "a little before the word they were searching for arrives.")]
		[SerializeField, Range(0f, 1f)] private float _startsBefore = 1f / 3f;

		[Tooltip("The longest a look-away over a marked phrase can last.")]
		[SerializeField, Range(0.5f, 10f)] private float _longestLookAwaySec = 3f;

		[Tooltip("How quickly the eyes move away. Lower is quicker.")]
		[SerializeField, Range(10f, 500f)] private float _awayPaceMs = 50f;

		[Tooltip("How quickly the eyes come back. Lower is quicker.")]
		[SerializeField, Range(10f, 500f)] private float _backPaceMs = 150f;

		[Tooltip("How much of the head's idle drift carries on during a look-away, so the " +
		         "head's own turn stays readable.")]
		[SerializeField, Range(0f, 1f)] private float _swayWhileAway = 0.25f;

		[Tooltip("What makes the head's share grow.\n\n" +
		         "Strain: how far the eyes have to reach.\n" +
		         "Size: how big the look is.")]
		[SerializeField] private LookAwayGestureLean _gestureLeansBy = LookAwayGestureLean.Strain;

		[Tooltip("How strongly the head's share leans toward small amounts, for a look the eyes " +
		         "reach easily and for one at the edge of their range. Higher keeps it smaller.")]
		[SerializeField] private Vector2 _gestureLeanEnds = new Vector2(3f, 1f);

		[Tooltip("The smallest a picked look-away can be. A smaller one is enlarged to this.")]
		[SerializeField, Range(0f, 10f)] private float _minimumSizeDeg = 4f;

		internal Vector2 VerticalSizeDeg => Ordered(_verticalSizeDeg, 0f);
		internal Vector2 MomentLengthSec => Ordered(_momentLengthSec, 0.05f);
		internal Vector2 HeadShare => Ordered(new Vector2(Mathf.Clamp01(_headShare.x), Mathf.Clamp01(_headShare.y)), 0f);
		internal float UpChance => _upChance;
		internal float SidewaysChance => _sidewaysChance;
		internal Vector2 HorizontalSizeDeg => Ordered(_horizontalSizeDeg, 0f);
		internal LookAwaySidewaysDirection SidewaysDirection => _sidewaysDirection;
		internal float EyeStretch => _eyeStretch;
		internal float BlinkChance => _blinkChance;
		internal float StartsBefore => _startsBefore;
		internal float LongestLookAwaySec => Mathf.Max(0.05f, _longestLookAwaySec);
		internal float AwayPaceMs => Mathf.Max(1f, _awayPaceMs);
		internal float BackPaceMs => Mathf.Max(1f, _backPaceMs);
		internal float SwayWhileAway => _swayWhileAway;
		internal LookAwayGestureLean GestureLeansBy => _gestureLeansBy;
		internal Vector2 GestureLeanEnds => new Vector2(Mathf.Max(0.01f, _gestureLeanEnds.x), Mathf.Max(0.01f, _gestureLeanEnds.y));
		internal float MinimumSizeDeg => Mathf.Max(0f, _minimumSizeDeg);


		private static Vector2 Ordered(Vector2 range, float floor)
		{
			float a = Mathf.Max(floor, range.x);
			float b = Mathf.Max(floor, range.y);
			return a <= b ? new Vector2(a, b) : new Vector2(b, a);
		}
	}
}
