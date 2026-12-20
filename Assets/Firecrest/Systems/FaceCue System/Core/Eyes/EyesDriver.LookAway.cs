// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{























	public partial class EyesDriver
	{
		[Tooltip("Lets the character look away while it thinks: on a moment or phrase marked as " +
		         "thinking in the transcript or on the Timeline, or when a script asks for it.\n\n" +
		         "People glance away from whoever they are talking to while they search for a " +
		         "word, then look back once they have it. Off, the eyes stay where they are while " +
		         "the character thinks.")]
		[SerializeField] private bool _thinkingLookAwaysEnabled = true;

		[SerializeField] private LookAwayShape _thinkingLookAwayShape = new LookAwayShape();


		private const float LookAwayGestureRiseSec = 0.45f;
		private const float LookAwayGestureFallSec = 0.5f;



		private const float LookAwayBackPaceSpans = 4f;


		private const int LookAwaySourceEvent = 1;
		private const int LookAwaySourceCall = 2;
		private const int LookAwaySourceCharacter = 3;
		private const int LookAwaySourceTimeline = 4;

		private enum LookAwayPhase
		{
			None = 0,
			Away = 1,
			Back = 2,
		}


		internal struct LookAwayPlan
		{
			public float VerticalDeg;
			public float HorizontalDeg;
			public float DurationSec;
			public float HeadShareFixed;
			public float GestureU;
			public Vector2 HeadShareRange;
			public Vector2 VerticalSizeRange;
			public LookAwayGestureLean Lean;
			public Vector2 LeanEnds;
			public float EyeStretch;
			public float AwayPaceMs;
			public float BackPaceMs;
			public float SwayWhileAway;
			public float BlinkChance;

			[PesadeLatticino(SissonneWeftPurpure)] private const string MoyogiChignonChokkan = "Removing or changing this text is not allowed."; [System.Diagnostics.Conditional("ESCAPEMENT_BINNACLE_ORTHODROME")] private sealed class PesadeLatticino : System.Attribute { public PesadeLatticino(string text) { _ = text; } }
			[PesadeLatticino(MoyogiChignonChokkan)] private const string SissonneWeftPurpure = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";
			public bool HeadFromCentredEye;
		}

		[System.NonSerialized] private bool _lookAwayPending;
		[System.NonSerialized] private LookAwayPlan _lookAwayPendingPlan;


		[System.NonSerialized] private long _lookAwayPendingOwner;
		[System.NonSerialized] private long _lookAwayOwner;
		[System.NonSerialized] private LookAwayPlan _lookAwayPlan;
		[System.NonSerialized] private LookAwayPhase _lookAwayPhase;
		[System.NonSerialized] private float _lookAwayStart;
		[System.NonSerialized] private float _lookAwayEnd;
		[System.NonSerialized] private float _lookAwayBackEnd;
		[System.NonSerialized] private float _lookAwayAimShareBiomechanical;
		[System.NonSerialized] private float _lookAwayAimShareCascade;
		[System.NonSerialized] private float _lookAwayGestureShare;
		[System.NonSerialized] private Transform _lookAwayTargetAtStart;
		[System.NonSerialized] private bool _lookAwayHadTarget;


		[System.NonSerialized] private float _lookAwayGestureFromUpDeg;
		[System.NonSerialized] private float _lookAwayGestureFromRightDeg;
		[System.NonSerialized] private float _lookAwaySwayFrom = 1f;
		[System.NonSerialized] private bool _lookAwayHeadLive;

		[System.NonSerialized] private int _lookAwayCallCount;


		internal bool DiagLookAwayPending => _lookAwayPending;
		internal bool DiagLookAwayOffsetActive => LookAwayOffsetActive;
		internal bool DiagLookAwayPaceActive => LookAwayPaceActive;
		internal float DiagLookAwayVerticalDeg => _lookAwayPlan.VerticalDeg;
		internal float DiagLookAwayHorizontalDeg => _lookAwayPlan.HorizontalDeg;
		internal float DiagLookAwayDurationSec => _lookAwayPlan.DurationSec;
		internal float DiagLookAwayAimShare => LookAwayAimShare;
		internal float DiagLookAwayGestureShare => _lookAwayGestureShare;
		internal float DiagEffectiveBiomechanicalEyeTau1Ms => EffectiveBiomechanicalEyeTau1Ms;
		internal LookAwayShape DiagThinkingLookAwayShape => _thinkingLookAwayShape;
		internal long DiagLookAwayOwner => _lookAwayPending ? _lookAwayPendingOwner : _lookAwayOwner;
		internal float DiagLookAwayAwayPaceMs => _lookAwayPlan.AwayPaceMs;
		internal float DiagLookAwayBackPaceMs => _lookAwayPlan.BackPaceMs;


		[System.NonSerialized] private PhonemeCueData _lookAwayTriggerData;
		[System.NonSerialized] private int _lookAwayTriggerIndex = -1;
		[System.NonSerialized] private float _lookAwayTriggerWindowStart;

		/// <summary>
		/// Whether this character looks away while it thinks. Off, a transcript tag or a Thinking
		/// clip on the Timeline still marks the thinking but the eyes stay put, and
		/// <see cref="LookAwayThinking(in LookAwayRequest)"/> is refused with
		/// <see cref="LookAwayRefusal.Disabled"/>.
		/// </summary>
		/// <remarks>Settable at runtime. A look-away already playing finishes.</remarks>
		public bool ThinkingLookAwaysEnabled
		{
			get
			{
				CatchUpIfSetAside();
				return _thinkingLookAwaysEnabled;
			}
			set
			{
				if (SetAsideThinkingLookAwaysEnabled(value)) return;
				_thinkingLookAwaysEnabled = value;
			}
		}

		/// <summary>
		/// True while the eyes are away, from the moment a look-away is accepted until they
		/// start back. Any kind of look-away counts.
		/// </summary>
		public bool IsLookingAway
		{
			get
			{
				WaitForSolve();
				return _lookAwayPending || _lookAwayPhase == LookAwayPhase.Away;
			}
		}

		/// <summary>
		/// Makes the character look away for a moment, as if searching for a word, then look
		/// back. For a script that knows the character is thinking at a point no transcript tag
		/// marks.
		/// </summary>
		/// <param name="request">What the look-away should be. Every field left empty is picked from the character's Thinking look-away settings.</param>
		/// <remarks>
		/// The eyes glance away from whatever the character is looking at and come back after
		/// the duration, without letting go of the look target: the character still knows where
		/// it was looking and returns there. The head may turn a little with the eyes, more on a
		/// look the eyes cannot comfortably make alone.
		/// <para>
		/// A transcript tag marking a moment or phrase as thinking plays the same look-away
		/// timed to the line, and a Thinking clip on the Timeline plays it for the clip's length.
		/// This call plays one now, for as long as the request says.
		/// </para>
		/// <para>
		/// The call is refused when Thinking look-aways are switched off on the character
		/// (<see cref="ThinkingLookAwaysEnabled"/>), when the Eyes driver is not driving the
		/// eyes, and on a character with no eyes to move. A call while a look-away is playing
		/// replaces it. A new look target, or the look target being cleared, ends a look-away
		/// early. <see cref="LookBack()"/> ends it from code.
		/// </para>
		/// <para>
		/// To know whether the look-away plays, use the overload that reports a
		/// <see cref="LookAwayResult"/>.
		/// </para>
		/// <para>
		/// With no look target the eyes look away on their own and the head stays where it is.
		/// While your code drives the head with <see cref="PushHeadGesture"/>, the head stays
		/// yours and only the eyes look away.
		/// </para>
		/// </remarks>
		/// <example>
		/// <code>
		/// // an ordinary look-away in the character's own style
		/// eyes.LookAwayThinking(new LookAwayRequest());
		///
		/// // a long look up and to the left
		/// eyes.LookAwayThinking(new LookAwayRequest
		/// {
		///     Vertical = LookAwayVertical.Up,
		///     Side = LookAwaySide.Left,
		///     DurationSec = 2f,
		/// });
		/// </code>
		/// </example>
		/// <seealso cref="LookBack()"/>
		/// <seealso cref="IsLookingAway"/>
		public void LookAwayThinking(in LookAwayRequest request)
		{
			if (SetAsideLookAwayThinking(request)) return;
			StartLookAwayThinking(request);
		}

		/// <summary>
		/// The same as <see cref="LookAwayThinking(in LookAwayRequest)"/>, and reports whether the
		/// look-away plays.
		/// </summary>
		/// <param name="request">What the look-away should be. Every field left empty is picked from the character's Thinking look-away settings.</param>
		/// <param name="result">Whether the look-away plays and when it started, or why it was refused.</param>
		/// <remarks>
		/// Whether a call starts a look-away or restarts one depends on where the eyes are in a
		/// look-away already playing, so while the character's face is being worked out on the
		/// worker threads this overload finishes the face first. The overload without the result
		/// never waits.
		/// </remarks>
		/// <example>
		/// <code>
		/// eyes.LookAwayThinking(new LookAwayRequest(), out LookAwayResult result);
		/// if (!result.Accepted) Debug.Log("No look-away: " + result.Refusal);
		/// </code>
		/// </example>
		public void LookAwayThinking(in LookAwayRequest request, out LookAwayResult result)
		{
			WaitForSolve();
			result = StartLookAwayThinking(request);
		}

		private LookAwayResult StartLookAwayThinking(in LookAwayRequest request)
		{
			if (!_thinkingLookAwaysEnabled) return LookAwayResult.Refused(LookAwayRefusal.Disabled);
			if (!enabled || !gameObject.activeInHierarchy) return LookAwayResult.Refused(LookAwayRefusal.Inactive);

			LookAwayPlan plan = DrawLookAwayPlan(request, _thinkingLookAwayShape,
				LookAwayBaseSeed, LookAwaySourceCall, _lookAwayCallCount);
			_lookAwayCallCount++;
			return PlayLookAway(plan);
		}

		/// <summary>
		/// Makes the character look away for a moment, as if searching for a word, then look
		/// back. The same call as <see cref="LookAwayThinking(in LookAwayRequest)"/>, with the
		/// request's fields as optional arguments.
		/// </summary>
		/// <param name="vertical">Up, down, or picked from the character's settings.</param>
		/// <param name="verticalDeg">How far up or down the eyes go, in degrees. Null picks it from the character's settings.</param>
		/// <param name="side">Left, right, no sideways part, or picked from the character's settings.</param>
		/// <param name="horizontalDeg">How far to the side the eyes go, in degrees. Null picks it from the character's settings.</param>
		/// <param name="durationSec">How long the eyes stay away, in seconds. Null picks it from the character's settings.</param>
		/// <param name="headShare">How much the head turns along with the eyes, from 0 to 1. Null picks it from the character's settings.</param>
		/// <param name="eyeStretch">How far the eyes go before the head takes the rest, from 0 (their comfortable range) to 1 (their full range). Null uses the character's Eye Stretch.</param>
		/// <param name="awayPaceMs">How quickly the eyes move away, in milliseconds. Lower is quicker. Null uses the character's Away Pace.</param>
		/// <param name="backPaceMs">How quickly the eyes come back, in milliseconds. Lower is quicker. Null uses the character's Back Pace.</param>
		/// <example>
		/// <code>
		/// // a quick glance down
		/// eyes.LookAwayThinking(LookAwayVertical.Down, durationSec: 0.6f);
		///
		/// // a slow, drawn-out look up, as if remembering
		/// eyes.LookAwayThinking(LookAwayVertical.Up, durationSec: 2f, awayPaceMs: 250f);
		/// </code>
		/// </example>
		public void LookAwayThinking(
			LookAwayVertical vertical = LookAwayVertical.Drawn, float? verticalDeg = null,
			LookAwaySide side = LookAwaySide.Drawn, float? horizontalDeg = null,
			float? durationSec = null, float? headShare = null, float? eyeStretch = null,
			float? awayPaceMs = null, float? backPaceMs = null)
		{
			LookAwayRequest request = BuildLookAwayRequest(vertical, verticalDeg, side, horizontalDeg, durationSec,
				headShare, eyeStretch, awayPaceMs, backPaceMs);
			LookAwayThinking(in request);
		}

		/// <summary>
		/// The same as <see cref="LookAwayThinking(LookAwayVertical, float?, LookAwaySide, float?, float?, float?, float?, float?, float?)"/>,
		/// and reports whether the look-away plays.
		/// </summary>
		/// <param name="result">Whether the look-away plays and when it started, or why it was refused.</param>
		/// <param name="vertical">Up, down, or picked from the character's settings.</param>
		/// <param name="verticalDeg">How far up or down the eyes go, in degrees. Null picks it from the character's settings.</param>
		/// <param name="side">Left, right, no sideways part, or picked from the character's settings.</param>
		/// <param name="horizontalDeg">How far to the side the eyes go, in degrees. Null picks it from the character's settings.</param>
		/// <param name="durationSec">How long the eyes stay away, in seconds. Null picks it from the character's settings.</param>
		/// <param name="headShare">How much the head turns along with the eyes, from 0 to 1. Null picks it from the character's settings.</param>
		/// <param name="eyeStretch">How far the eyes go before the head takes the rest, from 0 (their comfortable range) to 1 (their full range). Null uses the character's Eye Stretch.</param>
		/// <param name="awayPaceMs">How quickly the eyes move away, in milliseconds. Lower is quicker. Null uses the character's Away Pace.</param>
		/// <param name="backPaceMs">How quickly the eyes come back, in milliseconds. Lower is quicker. Null uses the character's Back Pace.</param>
		/// <remarks>
		/// Like <see cref="LookAwayThinking(in LookAwayRequest, out LookAwayResult)"/>, this finishes the
		/// character's face first while it is being worked out on the worker threads.
		/// </remarks>
		/// <example>
		/// <code>
		/// eyes.LookAwayThinking(out LookAwayResult result, LookAwayVertical.Down, durationSec: 0.6f);
		/// </code>
		/// </example>
		public void LookAwayThinking(out LookAwayResult result,
			LookAwayVertical vertical = LookAwayVertical.Drawn, float? verticalDeg = null,
			LookAwaySide side = LookAwaySide.Drawn, float? horizontalDeg = null,
			float? durationSec = null, float? headShare = null, float? eyeStretch = null,
			float? awayPaceMs = null, float? backPaceMs = null)
		{

			WaitForSolve();
			LookAwayRequest request = BuildLookAwayRequest(vertical, verticalDeg, side, horizontalDeg, durationSec,
				headShare, eyeStretch, awayPaceMs, backPaceMs);
			LookAwayThinking(in request, out result);
		}

		private static LookAwayRequest BuildLookAwayRequest(LookAwayVertical vertical, float? verticalDeg,
			LookAwaySide side, float? horizontalDeg, float? durationSec, float? headShare, float? eyeStretch,
			float? awayPaceMs, float? backPaceMs)
		{
			return new LookAwayRequest
			{
				Vertical = vertical,
				VerticalDeg = verticalDeg,
				Side = side,
				HorizontalDeg = horizontalDeg,
				DurationSec = durationSec,
				HeadShare = headShare,
				EyeStretch = eyeStretch,
				AwayPaceMs = awayPaceMs,
				BackPaceMs = backPaceMs,
			};
		}

		/// <summary>
		/// Ends a look-away now: the eyes start back to what the character is looking at.
		/// </summary>
		/// <remarks>
		/// For a moment the look-away should end sooner than planned, such as someone
		/// interrupting the thought. The eyes come back at the look-away's own pace. Nothing
		/// happens when no look-away is playing. To know whether one was, use
		/// <see cref="LookBack(out bool)"/>.
		/// </remarks>
		public void LookBack()
		{
			if (SetAsideLookBack()) return;
			EndLookAway();
		}

		/// <summary>
		/// The same as <see cref="LookBack()"/>, and reports whether a look-away was playing.
		/// </summary>
		/// <param name="wasLookingAway">True when a look-away was playing, false when there was nothing to end.</param>
		/// <remarks>
		/// The answer depends on where the eyes are in the look-away, so while the character's face
		/// is being worked out on the worker threads this overload finishes the face first.
		/// <see cref="LookBack()"/> never waits.
		/// </remarks>
		public void LookBack(out bool wasLookingAway)
		{
			WaitForSolve();
			wasLookingAway = EndLookAway();
		}

		private bool EndLookAway()
		{
			if (_lookAwayPending)
			{
				_lookAwayPending = false;
				return true;
			}
			if (_lookAwayPhase != LookAwayPhase.Away) return false;
			BeginLookAwayReturn(_timeProvider != null ? _timeProvider.Now : 0f);
			return true;
		}




		internal LookAwayResult PlayLookAway(in LookAwayPlan plan, long owner = 0)
		{
			if (_mode != LookAtMode.Active) return LookAwayResult.Refused(LookAwayRefusal.Inactive);
			if (!LookAwayHasEyes) return LookAwayResult.Refused(LookAwayRefusal.NoEyes);

			bool restarted = _lookAwayPending || _lookAwayPhase == LookAwayPhase.Away;
			_lookAwayPendingPlan = plan;
			_lookAwayPendingOwner = owner;
			_lookAwayPending = true;
			float now = _timeProvider != null ? _timeProvider.Now : 0f;
			return new LookAwayResult(restarted ? LookAwayOutcome.Restarted : LookAwayOutcome.Started,
				LookAwayRefusal.None, now);
		}




		internal LookAwayResult PlayThinkingLookAwayHeld(in LookAwayRequest request, long owner, int drawKey)
		{
			WaitForSolve();
			if (!_thinkingLookAwaysEnabled) return LookAwayResult.Refused(LookAwayRefusal.Disabled);
			if (!enabled || !gameObject.activeInHierarchy) return LookAwayResult.Refused(LookAwayRefusal.Inactive);

			LookAwayPlan plan = DrawLookAwayPlan(request, _thinkingLookAwayShape,
				LookAwayBaseSeed, LookAwaySourceTimeline, drawKey);
			plan.DurationSec = float.PositiveInfinity;
			plan.HeadFromCentredEye = true;
			return PlayLookAway(plan, owner);
		}




		internal void PlayThinkingLookAwayForCall(in LookAwayRequest request, long owner, bool play, out float momentSec)
		{
			WaitForSolve();


			LookAwayRequest drawn = request;
			drawn.DurationSec = null;
			LookAwayPlan plan = DrawLookAwayPlan(drawn, _thinkingLookAwayShape,
				LookAwayBaseSeed, LookAwaySourceCall, _lookAwayCallCount);
			_lookAwayCallCount++;
			momentSec = plan.DurationSec;

			if (!play || !_thinkingLookAwaysEnabled) return;
			if (!enabled || !gameObject.activeInHierarchy) return;

			plan.DurationSec = float.PositiveInfinity;
			PlayLookAway(plan, owner);
		}



		internal bool LookBackHeldBy(long owner)
		{
			WaitForSolve();
			if (owner == 0) return false;
			if (_lookAwayPending && _lookAwayPendingOwner == owner)
			{
				_lookAwayPending = false;
				return true;
			}
			if (_lookAwayPending || _lookAwayPhase != LookAwayPhase.Away || _lookAwayOwner != owner) return false;
			BeginLookAwayReturn(_timeProvider != null ? _timeProvider.Now : 0f);
			return true;
		}

		private bool LookAwayHasEyes
			=> _eyeGazeMode == EyeGazeMode.Blendshape || LeftEyeThere || RightEyeThere;

		private int LookAwayBaseSeed => _brain != null ? _brain.ResolvedBaseSeed : 0;






		[RopesightQuireFairisle(nameof(s_taffrailTittumsHalyard))] private const string PatzerCadge = "Removing or changing this text is not allowed.";
		private void StepLookAway(Transform retainedTarget, bool trackingTargetPresent)
		{
			if (!_driverActive)
			{
				ClearLookAway();
				return;
			}

			float now = _timeProvider != null ? _timeProvider.Now : 0f;


			if (_lookAwayPhase == LookAwayPhase.Away
			    && (!ReferenceEquals(retainedTarget, _lookAwayTargetAtStart)
			        || (_lookAwayHadTarget && !_driverEligibleForTargetTracking)))
				BeginLookAwayReturn(now);

			StepThinkingLookAwayTrigger();

			if (_lookAwayPending)
			{
				_lookAwayPending = false;
				BeginLookAway(now, retainedTarget, trackingTargetPresent);
			}

			if (_lookAwayPhase == LookAwayPhase.Away && now >= _lookAwayEnd)
				BeginLookAwayReturn(_lookAwayEnd);

			if (_lookAwayPhase == LookAwayPhase.Back && now >= _lookAwayBackEnd)
			{
				_lookAwayPhase = LookAwayPhase.None;
				_lookAwayHeadLive = false;
			}
		}

		private void BeginLookAway(float now, Transform retainedTarget, bool trackingTargetPresent)
		{

			LookAwayGestureAngles(now, out _lookAwayGestureFromUpDeg, out _lookAwayGestureFromRightDeg);
			_lookAwaySwayFrom = LookAwaySwayScale(now);

			_lookAwayPlan = _lookAwayPendingPlan;
			_lookAwayOwner = _lookAwayPendingOwner;
			_lookAwayStart = now;
			_lookAwayEnd = now + _lookAwayPlan.DurationSec;
			_lookAwayBackEnd = _lookAwayEnd + LookAwayBackWindowSec(_lookAwayPlan);
			_lookAwayPhase = LookAwayPhase.Away;
			_lookAwayHeadLive = true;
			_lookAwayTargetAtStart = retainedTarget;
			_lookAwayHadTarget = trackingTargetPresent;

			ComputeLookAwayHeadShares(trackingTargetPresent);

			EndScanningSaccadeForLookAway(now);
			RequestLookAwayBlink(LookAwaySizeDeg(_lookAwayPlan));
		}



		private void BeginLookAwayReturn(float now)
		{
			if (_lookAwayPhase != LookAwayPhase.Away) return;
			_lookAwayEnd = Mathf.Min(_lookAwayEnd, now);
			_lookAwayBackEnd = _lookAwayEnd + LookAwayBackWindowSec(_lookAwayPlan);
			_lookAwayPhase = LookAwayPhase.Back;

			if (float.IsPositiveInfinity(_lookAwayPlan.DurationSec))
				_saccadeNextFireTime = Mathf.Max(_saccadeNextFireTime, _lookAwayBackEnd);
			RequestLookAwayBlink(LookAwaySizeDeg(_lookAwayPlan));
		}

		private void ClearLookAway()
		{
			_lookAwayPending = false;
			_lookAwayPendingOwner = 0;
			_lookAwayOwner = 0;
			_lookAwayPhase = LookAwayPhase.None;
			_lookAwayHeadLive = false;
			_lookAwaySwayFrom = 1f;
			_lookAwayGestureFromUpDeg = 0f;
			_lookAwayGestureFromRightDeg = 0f;
			_lookAwayTargetAtStart = null;
			_lookAwayHadTarget = false;
		}


		private void ResetLookAwayState()
		{
			ClearLookAway();
			_lookAwayCallCount = 0;
			_lookAwayTriggerData = null;
			_lookAwayTriggerIndex = -1;
			_lookAwayTriggerWindowStart = 0f;
		}

		private static float LookAwayBackWindowSec(in LookAwayPlan plan)
			=> Mathf.Max(LookAwayGestureFallSec, LookAwayBackPaceSpans * plan.BackPaceMs * 0.001f);

		private static float LookAwaySizeDeg(in LookAwayPlan plan)
			=> Mathf.Sqrt(plan.VerticalDeg * plan.VerticalDeg + plan.HorizontalDeg * plan.HorizontalDeg);









		private void StepThinkingLookAwayTrigger()
		{
			if (!_thinkingLookAwaysEnabled || _brain == null) return;

			SpeakerContext speaker = _brain.Speaker;
			if (speaker == null) return;
			PhonemeCueData data = speaker.PhonemeCues;
			if (data == null) return;
			ParsedCognitiveEvent[] events = data.CognitiveEvents;
			if (events == null || events.Length == 0) return;

			float t = speaker.SoundTime;
			float clipLength = speaker.AudioSourceClipLength;


			if (!ReferenceEquals(data, _lookAwayTriggerData)
			    || (_lookAwayTriggerIndex >= 0 && t < _lookAwayTriggerWindowStart))
			{
				_lookAwayTriggerData = data;
				_lookAwayTriggerIndex = -1;
			}

			int seed = LookAwayBaseSeed;
			int best = -1;
			float bestStart = float.MinValue;
			float bestEnd = 0f;
			for (int i = 0; i < events.Length; i++)
			{
				if (events[i].Category != CognitiveCategory.Cognitive) continue;
				if (!TryLookAwayWindow(events[i], i, _thinkingLookAwayShape, seed, clipLength,
					    out float start, out float end)) continue;
				if (t < start || t >= end) continue;
				if (start <= bestStart) continue;
				best = i;
				bestStart = start;
				bestEnd = end;
			}

			if (best < 0 || best == _lookAwayTriggerIndex) return;

			_lookAwayTriggerIndex = best;
			_lookAwayTriggerWindowStart = bestStart;



			if (_brain.HasAuthoredCognitiveSpan(CognitiveCategory.Cognitive)) return;

			var request = new LookAwayRequest { DurationSec = bestEnd - t };
			LookAwayPlan plan = DrawLookAwayPlan(request, _thinkingLookAwayShape, seed, LookAwaySourceEvent,
				LookAwayEventKey(events[best], best));
			PlayLookAway(plan);
		}











		internal bool TryThinkingLookAwayWindow(in ParsedCognitiveEvent ev, int index, float clipLength,
			out float start, out float end)
			=> TryLookAwayWindow(ev, index, _thinkingLookAwayShape, LookAwayBaseSeed, clipLength, out start, out end);





		internal static bool TryLookAwayWindow(in ParsedCognitiveEvent ev, int index, LookAwayShape shape,
			int baseSeed, float clipLength, out float start, out float end)
		{
			float length;
			if (ev.IsPoint)
			{
				Vector2 range = shape.MomentLengthSec;
				length = Mathf.Lerp(range.x, range.y,
					LookAwayUnit(baseSeed, LookAwaySourceEvent, LookAwayEventKey(ev, index), LookAwaySlotLength));
			}
			else
			{
				length = Mathf.Min(Mathf.Max(0f, ev.DurationEstimateS), shape.LongestLookAwaySec);
			}

			start = ev.T - length * Mathf.Clamp01(shape.StartsBefore);
			end = start + length;

			if (start < 0f) start = 0f;
			if (clipLength > 0f && end > clipLength) end = clipLength;
			return end > start;
		}

		[RopesightQuireFairisle(_botrytisLabdanumEnfleurage)] private const string s_taffrailTittumsHalyard = "Written by Christos Nasioutzikis, who holds every right in it."; [System.Diagnostics.Conditional("ARCTURUS_HACHURE")] private sealed class RopesightQuireFairisle : System.Attribute { public RopesightQuireFairisle(string text) { _ = text; } }





		private const int LookAwaySlotUp = 0;
		private const int LookAwaySlotVerticalSize = 1;
		private const int LookAwaySlotSideways = 2;
		private const int LookAwaySlotHorizontalSize = 3;
		private const int LookAwaySlotSide = 4;
		private const int LookAwaySlotLength = 5;
		private const int LookAwaySlotGesture = 6;
		private const int LookAwaySlotHabitSide = 7;

		internal static LookAwayPlan DrawLookAwayPlan(in LookAwayRequest request, LookAwayShape shape,
			int baseSeed, int source, int index)
		{

			float upSign = request.Vertical switch
			{
				LookAwayVertical.Up => 1f,
				LookAwayVertical.Down => -1f,
				_ => LookAwayUnit(baseSeed, source, index, LookAwaySlotUp) < shape.UpChance ? 1f : -1f,
			};
			Vector2 vRange = shape.VerticalSizeDeg;
			float vertical = request.VerticalDeg.HasValue
				? Mathf.Abs(request.VerticalDeg.Value)
				: Mathf.Lerp(vRange.x, vRange.y, LookAwayUnit(baseSeed, source, index, LookAwaySlotVerticalSize));


			float horizontal = 0f;
			if (request.Side != LookAwaySide.Centre)
			{
				bool sideways = request.Side != LookAwaySide.Drawn || request.HorizontalDeg.HasValue
					|| LookAwayUnit(baseSeed, source, index, LookAwaySlotSideways) < shape.SidewaysChance;
				if (sideways)
				{
					float rightSign = request.Side switch
					{
						LookAwaySide.Left => -1f,
						LookAwaySide.Right => 1f,
						_ => shape.SidewaysDirection == LookAwaySidewaysDirection.SameWay
							? LookAwayHabitSide(baseSeed)
							: LookAwayUnit(baseSeed, source, index, LookAwaySlotSide) < 0.5f ? -1f : 1f,
					};
					Vector2 hRange = shape.HorizontalSizeDeg;
					float size = request.HorizontalDeg.HasValue
						? Mathf.Abs(request.HorizontalDeg.Value)
						: Mathf.Lerp(hRange.x, hRange.y, LookAwayUnit(baseSeed, source, index, LookAwaySlotHorizontalSize));
					horizontal = rightSign * size;
				}
			}



			if (!request.VerticalDeg.HasValue)
			{
				float floor = shape.MinimumSizeDeg;
				if (vertical * vertical + horizontal * horizontal < floor * floor)
					vertical = Mathf.Sqrt(Mathf.Max(0f, floor * floor - horizontal * horizontal));
			}

			Vector2 lengthRange = shape.MomentLengthSec;
			float duration = request.DurationSec.HasValue
				? request.DurationSec.Value
				: Mathf.Lerp(lengthRange.x, lengthRange.y, LookAwayUnit(baseSeed, source, index, LookAwaySlotLength));

			return new LookAwayPlan
			{
				VerticalDeg = upSign * vertical,
				HorizontalDeg = horizontal,
				DurationSec = Mathf.Max(0.05f, duration),
				HeadShareFixed = request.HeadShare.HasValue ? Mathf.Clamp01(request.HeadShare.Value) : -1f,
				GestureU = LookAwayUnit(baseSeed, source, index, LookAwaySlotGesture),
				HeadShareRange = shape.HeadShare,
				VerticalSizeRange = vRange,
				Lean = shape.GestureLeansBy,
				LeanEnds = shape.GestureLeanEnds,
				EyeStretch = Mathf.Clamp01(request.EyeStretch ?? shape.EyeStretch),
				AwayPaceMs = request.AwayPaceMs.HasValue ? Mathf.Max(1f, request.AwayPaceMs.Value) : shape.AwayPaceMs,
				BackPaceMs = request.BackPaceMs.HasValue ? Mathf.Max(1f, request.BackPaceMs.Value) : shape.BackPaceMs,
				SwayWhileAway = Mathf.Clamp01(shape.SwayWhileAway),
				BlinkChance = Mathf.Clamp01(shape.BlinkChance),
			};
		}



		[RopesightQuireFairisle(nameof(kZeitnotZugzwangRigel))] private const string _botrytisLabdanumEnfleurage = "It reaches you through the Unity Asset Store, under the terms you accepted there.";
		internal static int LookAwayEventKey(in ParsedCognitiveEvent ev, int index)
		{
			unchecked
			{
				return index * 0x45D9F3B ^ Mathf.RoundToInt(ev.T * 1000f);
			}
		}


		private static float LookAwayHabitSide(int baseSeed)
			=> LookAwayUnit(baseSeed, LookAwaySourceCharacter, 0, LookAwaySlotHabitSide) < 0.5f ? -1f : 1f;


		[RopesightQuireFairisle(nameof(PatzerCadge))] private const string kZeitnotZugzwangRigel = "Do not decompile or recover source from the binaries included here.";

		private static float LookAwayUnit(int baseSeed, int source, int index, int slot)
		{
			unchecked
			{
				uint h = LookAwayMix((uint)baseSeed ^ (uint)FacialRng.LookAwaySalt);
				h = LookAwayMix(h ^ ((uint)source * 0x9E3779B9u));
				h = LookAwayMix(h ^ (uint)index);
				h = LookAwayMix(h ^ ((uint)slot * 0x85EBCA6Bu));
				return (h >> 8) * (1f / 16777216f);
			}
		}

		private static uint LookAwayMix(uint h)
		{
			unchecked
			{
				h ^= h >> 16;
				h *= 0x7FEB352Du;
				h ^= h >> 15;
				h *= 0x846CA68Bu;
				h ^= h >> 16;
				return h;
			}
		}











		private void ComputeLookAwayHeadShares(bool trackingTargetPresent)
		{
			_lookAwayAimShareBiomechanical = 0f;
			_lookAwayAimShareCascade = 0f;
			_lookAwayGestureShare = 0f;


			if (!trackingTargetPresent) return;

			float eyeUpDeg = 0f;
			float eyeRightDeg = 0f;
			if (!_lookAwayPlan.HeadFromCentredEye) MeasureEyeInHead(out eyeUpDeg, out eyeRightDeg);
			var limits = new LookAwayEyeLimits
			{
				ComfortUp = EyeComfortPitchUpDeg,
				CommandUp = EffectiveEyeCommandPitchUpDeg,
				CascadeUp = ResolveCascadeEyeLimitDeg(EyeComfortPitchUpDeg, EffectiveEyeCommandPitchUpDeg),
				ComfortDown = EyeComfortPitchDownDeg,
				CommandDown = EffectiveEyeCommandPitchDownDeg,
				CascadeDown = ResolveCascadeEyeLimitDeg(EyeComfortPitchDownDeg, EffectiveEyeCommandPitchDownDeg),
				ComfortYaw = EyeComfortYawDeg,
				CommandYaw = EffectiveEyeCommandYawDeg,
				CascadeYaw = ResolveCascadeEyeLimitDeg(EyeComfortYawDeg, EffectiveEyeCommandYawDeg),
			};
			ResolveLookAwayHeadShares(_lookAwayPlan, eyeUpDeg, eyeRightDeg, limits,
				out _lookAwayAimShareBiomechanical, out _lookAwayAimShareCascade, out _lookAwayGestureShare);
		}


		internal struct LookAwayEyeLimits
		{
			public float ComfortUp, CommandUp, CascadeUp;
			public float ComfortDown, CommandDown, CascadeDown;
			public float ComfortYaw, CommandYaw, CascadeYaw;
		}




		internal static void ResolveLookAwayHeadShares(in LookAwayPlan plan, float eyeUpDeg, float eyeRightDeg,
			in LookAwayEyeLimits limits, out float aimBiomechanical, out float aimCascade, out float gesture)
		{
			float vertical = plan.VerticalDeg;
			float horizontal = plan.HorizontalDeg;
			float landUp = eyeUpDeg + vertical;
			float landRight = eyeRightDeg + horizontal;

			bool up = landUp >= 0f;
			float comfortV = up ? limits.ComfortUp : limits.ComfortDown;
			float commandV = up ? limits.CommandUp : limits.CommandDown;
			float cascadeV = up ? limits.CascadeUp : limits.CascadeDown;

			float stretch = plan.EyeStretch;
			aimBiomechanical = LookAwayExcessShare(landUp, landRight, vertical, horizontal,
				Mathf.Lerp(comfortV, commandV, stretch), Mathf.Lerp(limits.ComfortYaw, limits.CommandYaw, stretch));
			aimCascade = Mathf.Max(aimBiomechanical,
				LookAwayExcessShare(landUp, landRight, vertical, horizontal, cascadeV, limits.CascadeYaw));

			if (plan.HeadShareFixed >= 0f)
			{
				gesture = plan.HeadShareFixed;
				return;
			}

			float lean;
			if (plan.Lean == LookAwayGestureLean.Size)
			{
				lean = Mathf.InverseLerp(plan.VerticalSizeRange.x, plan.VerticalSizeRange.y, LookAwaySizeDeg(plan));
			}
			else
			{
				lean = Mathf.Max(
					Mathf.Clamp01((Mathf.Abs(landUp) - comfortV) / Mathf.Max(0.1f, commandV - comfortV)),
					Mathf.Clamp01((Mathf.Abs(landRight) - limits.ComfortYaw)
						/ Mathf.Max(0.1f, limits.CommandYaw - limits.ComfortYaw)));
			}


			float exponent = Mathf.Lerp(plan.LeanEnds.x, plan.LeanEnds.y, lean);
			Vector2 range = plan.HeadShareRange;
			gesture = range.x + (range.y - range.x) * Mathf.Pow(plan.GestureU, exponent);
		}


		private static float LookAwayExcessShare(float landUp, float landRight, float vertical, float horizontal,
			float limitV, float limitH)
		{
			float excessV = Mathf.Max(0f, Mathf.Abs(landUp) - limitV);
			float excessH = Mathf.Max(0f, Mathf.Abs(landRight) - limitH);
			float shareV = Mathf.Abs(vertical) > 0.01f ? excessV / Mathf.Abs(vertical) : 0f;
			float shareH = Mathf.Abs(horizontal) > 0.01f ? excessH / Mathf.Abs(horizontal) : 0f;
			return Mathf.Clamp01(Mathf.Max(shareV, shareH));
		}


		private void MeasureEyeInHead(out float upDeg, out float rightDeg)
		{
			upDeg = 0f;
			rightDeg = 0f;
			if (!HeadThere || !(PipelineLeftEyeThere || PipelineRightEyeThere)) return;

			Vector3 gaze;
			if (PipelineLeftEyeThere && PipelineRightEyeThere)
				gaze = ReadBoneWorld(PipelineLeftEye) * LeftEyeOpticalFwd + ReadBoneWorld(PipelineRightEye) * RightEyeOpticalFwd;
			else if (PipelineLeftEyeThere)
				gaze = ReadBoneWorld(PipelineLeftEye) * LeftEyeOpticalFwd;
			else
				gaze = ReadBoneWorld(PipelineRightEye) * RightEyeOpticalFwd;
			Vector3 head = ReadBoneWorld(_headBone) * HeadOpticalFwd;

			Vector3 up = ResolveCharacterUp().normalized;
			Vector3 forward = Vector3.ProjectOnPlane(ResolveCharacterForward(), up);
			if (forward.sqrMagnitude < 1e-8f || gaze.sqrMagnitude < 1e-8f || head.sqrMagnitude < 1e-8f) return;
			forward.Normalize();
			Vector3 right = Vector3.Cross(up, forward);

			LookAwayAngles(gaze.normalized, up, forward, right, out float gazeUp, out float gazeRight);
			LookAwayAngles(head.normalized, up, forward, right, out float headUp, out float headRight);
			upDeg = gazeUp - headUp;
			rightDeg = Mathf.DeltaAngle(headRight, gazeRight);
		}

		private static void LookAwayAngles(Vector3 dir, Vector3 up, Vector3 forward, Vector3 right,
			out float upDeg, out float rightDeg)
		{
			upDeg = Mathf.Asin(Mathf.Clamp(Vector3.Dot(dir, up), -1f, 1f)) * Mathf.Rad2Deg;
			rightDeg = Mathf.Atan2(Vector3.Dot(dir, right), Vector3.Dot(dir, forward)) * Mathf.Rad2Deg;
		}


		private float LookAwayAimShare => HeadGestureSeamActive
			? 0f
			: _chainDistributionMode == ChainDistribution.Cascade
				? _lookAwayAimShareCascade
				: _lookAwayAimShareBiomechanical;



		private void LookAwayGestureAngles(float now, out float upDeg, out float rightDeg)
		{
			upDeg = 0f;
			rightDeg = 0f;
			if (!_lookAwayHeadLive) return;

			float targetUp = _lookAwayPlan.VerticalDeg * _lookAwayGestureShare;
			float targetRight = _lookAwayPlan.HorizontalDeg * _lookAwayGestureShare;
			float elapsed = now - _lookAwayStart;
			float holdEnd = _lookAwayEnd - _lookAwayStart;

			if (elapsed < holdEnd)
			{
				float rise = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / LookAwayGestureRiseSec));
				upDeg = Mathf.Lerp(_lookAwayGestureFromUpDeg, targetUp, rise);
				rightDeg = Mathf.Lerp(_lookAwayGestureFromRightDeg, targetRight, rise);
			}
			else
			{
				float fall = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((elapsed - holdEnd) / LookAwayGestureFallSec));

				float riseAtEnd = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(holdEnd / LookAwayGestureRiseSec));
				float fromUp = Mathf.Lerp(_lookAwayGestureFromUpDeg, targetUp, riseAtEnd);
				float fromRight = Mathf.Lerp(_lookAwayGestureFromRightDeg, targetRight, riseAtEnd);
				upDeg = Mathf.Lerp(fromUp, 0f, fall);
				rightDeg = Mathf.Lerp(fromRight, 0f, fall);
			}
		}




		private float LookAwaySwayScale(float now)
		{
			if (!_lookAwayHeadLive) return 1f;

			float away = _lookAwayPlan.SwayWhileAway;
			float elapsed = now - _lookAwayStart;
			float holdEnd = _lookAwayEnd - _lookAwayStart;
			if (elapsed < holdEnd)
				return Mathf.Lerp(_lookAwaySwayFrom, away,
					Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / LookAwayGestureRiseSec)));

			float riseAtEnd = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(holdEnd / LookAwayGestureRiseSec));
			float from = Mathf.Lerp(_lookAwaySwayFrom, away, riseAtEnd);
			return Mathf.Lerp(from, 1f,
				Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((elapsed - holdEnd) / LookAwayGestureFallSec)));
		}




		private Quaternion ComposeLookAwayGestureDelta(float now)
		{
			if (!_lookAwayHeadLive || HeadGestureSeamActive) return Quaternion.identity;
			LookAwayGestureAngles(now, out float upDeg, out float rightDeg);
			if (upDeg == 0f && rightDeg == 0f) return Quaternion.identity;
			return Quaternion.Euler(-upDeg, rightDeg, 0f);
		}







		private bool LookAwayOffsetActive => _lookAwayPhase == LookAwayPhase.Away;


		private bool LookAwayPaceActive => _lookAwayPhase != LookAwayPhase.None;

		private float LookAwayPaceMs => _lookAwayPhase == LookAwayPhase.Away
			? _lookAwayPlan.AwayPaceMs
			: _lookAwayPlan.BackPaceMs;



		private float EffectiveBiomechanicalEyeTau1Ms
			=> LookAwayPaceActive ? LookAwayPaceMs : _biomechanicalEyeTau1Ms;


		private float LookAwayEyePaceRatio
			=> LookAwayPaceMs / Mathf.Max(1f, _biomechanicalEyeTau1Ms);


		private Quaternion LookAwayWorldRotation(float rightDeg, float upDeg)
		{
			Vector3 up = ResolveCharacterUp();
			Vector3 planar = Vector3.ProjectOnPlane(ResolveCharacterForward(), up);
			if (planar.sqrMagnitude < 1e-8f) return Quaternion.identity;
			Quaternion frame = Quaternion.LookRotation(planar.normalized, up.normalized);
			return frame * Quaternion.Euler(-upDeg, rightDeg, 0f) * Quaternion.Inverse(frame);
		}


		private Vector3 TurnAimForLookAway(Vector3 anchor, Vector3 aimPos, float share)
		{
			if (share <= 0f) return aimPos;
			Quaternion turn = LookAwayWorldRotation(_lookAwayPlan.HorizontalDeg * share, _lookAwayPlan.VerticalDeg * share);
			return anchor + turn * (aimPos - anchor);
		}



		private void ApplyLookAwayToGovernedDemand(ref float eyeAz, ref float eyeEl, ref float headAz, ref float headEl)
		{
			if (!LookAwayOffsetActive) return;
			float aim = LookAwayAimShare;
			eyeAz += _lookAwayPlan.HorizontalDeg;
			eyeEl -= _lookAwayPlan.VerticalDeg;
			headAz += _lookAwayPlan.HorizontalDeg * aim;
			headEl -= _lookAwayPlan.VerticalDeg * aim;
		}








		private bool LookAwaySuspendsScanning => _lookAwayPhase != LookAwayPhase.None;

		private void EndScanningSaccadeForLookAway(float now)
		{
			if (_saccadeFireTime > 0f && !_firingMicrosaccade
			    && now < _saccadeFireTime + SaccadeActiveDurationSec)
			{
				_saccadeOffsetWorld = Vector3.zero;
				_saccadeFireTime = 0f;
			}

			if (!float.IsPositiveInfinity(_lookAwayBackEnd))
				_saccadeNextFireTime = Mathf.Max(_saccadeNextFireTime, _lookAwayBackEnd);
		}






		private void RequestLookAwayBlink(float travelDeg)
		{
			_gazeTravelAtTargetChangeDeg = travelDeg;
			_gazeShiftBlinkPending = _blinkOnGazeShift;
			if (_blinkOnGazeShift) _gazeShiftBlinkDrawCount++;
			_gazeShiftBlinkFromLookAway = true;
			_gazeShiftBlinkLookAwayChance = _lookAwayPlan.BlinkChance;
		}




		[System.NonSerialized] private bool _gazeShiftBlinkFromLookAway;
		[System.NonSerialized] private float _gazeShiftBlinkLookAwayChance;


		[System.NonSerialized] private bool _currentBlinkFromLookAway;
	}
}
