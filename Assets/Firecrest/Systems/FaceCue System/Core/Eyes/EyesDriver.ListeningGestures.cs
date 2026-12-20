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
		[Tooltip("How far the head dips on a full nod.\n\n" +
		         "Kept small enough to read as attention rather than agreement. A deep " +
		         "nod is a statement, and a listener is not making one.\n\n" +
		         "Raise it for a character who nods emphatically, or one whose head sits " +
		         "small in frame and needs the movement to carry. Lower it for a reserved " +
		         "character, or where the nod has to sit under dialogue without pulling " +
		         "the eye away from whoever is speaking.")]
		[SerializeField, Range(0f, 20f)] private float _listeningNodDepthDeg = 2f;

		[Tooltip("How long one dip and return takes.\n\n" +
		         "Shorter reads as brisk and eager, longer as considered. A nod much " +
		         "quicker than this stops reading as a nod and starts reading as a " +
		         "twitch.")]
		[SerializeField, Range(250f, 1600f)] private float _listeningNodDurationMs = 700f;





		internal enum ListenerSwayAdjust
		{

			Scale = 0,


			Replace = 1,
		}

		[Tooltip("What this section's Idle Head Sway row does to While Listening, in Idle Head " +
		         "Sway's Per-State Settings.\n\n" +
		         "Scale: multiplies it, so a character authored calmer or more restless " +
		         "than another keeps that difference while it nods.\n" +
		         "Replace: ignores it, and every nodding character settles at the same " +
		         "amount whatever it was authored with.")]
		[SerializeField] private ListenerSwayAdjust _listeningNodSwayAdjust = ListenerSwayAdjust.Scale;

		[Tooltip("How much of the head's idle drift runs underneath the nods.\n\n" +
		         "The nods need something to sit on. With the drift taken away a character " +
		         "goes rigid between nods, which reads worse than a little too much " +
		         "motion.\n\n" +
		         "This is the same quantity as While Listening in Idle Head Sway's " +
		         "Per-State Settings, and the row above says whether it scales that one or " +
		         "stands in for it. It applies only while Nodding is set to something " +
		         "other than None.")]
		[SerializeField, Range(0f, 1f)] private float _listeningNodSwayGate = 0.8f;

		[Tooltip("Varies each nod instead of repeating one exact movement.\n\n" +
		         "Without it every nod is the same depth and comes alone, which reads as " +
		         "a loop after about a minute of watching.")]
		[SerializeField] private bool _listeningNodVariation = true;

		[Tooltip("How often a nod is a shallower one rather than a full one.\n\n" +
		         "Real listeners mix a few deliberate nods into a lot of small ones.")]
		[SerializeField, Range(0f, 1f)] private float _listeningNodPartialChance = 0.55f;

		[Tooltip("How deep a shallower nod goes, as a share of the full depth. The " +
		         "range is drawn between, so shallow nods differ from each other too.")]
		[SerializeField] private Vector2 _listeningNodPartialAmount = new Vector2(0.35f, 0.75f);

		[Tooltip("How often a nod comes as a run of two or three rather than alone.\n\n" +
		         "Most nods should still arrive alone. A run is the emphatic version, and " +
		         "a character that runs them often reads as agreeing rather than " +
		         "attending.")]
		[SerializeField, Range(0f, 1f)] private float _listeningNodRunChance = 0.2f;

		[Tooltip("How many nods a run holds. The count is drawn between the two.")]
		[SerializeField] private Vector2 _listeningNodRunLength = new Vector2(2f, 3f);

		[Tooltip("How much each nod in a run shrinks against the one before it.\n\n" +
		         "A run starts wide and narrows. At none every nod in the run is the " +
		         "same size, which reads as mechanical repetition.")]
		[SerializeField, Range(0f, 0.8f)] private float _listeningNodRunFalloff = 0.25f;

		[Tooltip("How much lower the head sits after a run than before it.\n\n" +
		         "A person finishes nodding slightly tucked rather than back where they " +
		         "started, then drifts back up without thinking about it. At none the " +
		         "head returns exactly to where it began.")]
		[SerializeField, Range(0f, 6f)] private float _listeningNodDriftDeg = 0.6f;





		internal enum DriftCeilingMode
		{

			Degrees = 0,


			ShareOfNodDepth = 1,
		}

		[Tooltip("How the limit on the settle is set.\n\n" +
		         "Degrees: a fixed angle, whatever the nods are doing.\n" +
		         "Share Of Nod Depth: a fraction of how deep the character nods, so a " +
		         "character given much bigger nods settles proportionally further.\n\n" +
		         "The share is worth it for a character whose nods are far from the usual " +
		         "size, a cartoon one especially, where a fixed angle would be almost " +
		         "nothing next to the nod.")]
		[SerializeField] private DriftCeilingMode _listeningNodDriftCeilingMode = DriftCeilingMode.Degrees;

		[Tooltip("The furthest the head is ever allowed to settle, however many nods have " +
		         "built up.\n\n" +
		         "Nodding close together settles the head faster than it comes back up, so " +
		         "without a limit a character talked at for long enough ends up looking at " +
		         "the floor. This is the furthest it can go, whatever the timing.\n\n" +
		         "Keep it under the nod depth. A head that comes to rest below the lowest " +
		         "point its own nods reach reads as a slump rather than a settle.")]
		[SerializeField, Range(0f, 6f)] private float _listeningNodDriftMaxDeg = 1f;

		[Tooltip("The furthest the head is ever allowed to settle, as a share of how deep " +
		         "the character nods.\n\n" +
		         "A person finishes a run of nods lower than they started but higher than " +
		         "the bottom of the nods themselves, so this belongs well under a whole " +
		         "nod.")]
		[SerializeField, Range(0f, 1f)] private float _listeningNodDriftMaxShare = 0.333f;

		[Tooltip("How long the head takes to come back up after a run.\n\n" +
		         "Slow enough not to read as a second movement of its own.")]
		[SerializeField, Range(0.5f, 20f)] private float _listeningNodDriftRecoverySec = 6f;

		[System.NonSerialized] private System.Random _listeningNodRng;
		[System.NonSerialized] private int _listeningNodRngVersion;

		private System.Random ListeningNodRng
			=> FacialRng.Resolve(ref _listeningNodRng, ref _listeningNodRngVersion, _brain, FacialRng.ListeningNodSalt);

		[System.NonSerialized] private bool _listeningNodBoutActive;
		[System.NonSerialized] private float _listeningNodBoutElapsedSec;
		[System.NonSerialized] private float _listeningNodBoutCycleSec;
		[System.NonSerialized] private float _listeningNodBoutAmplitudeDeg;
		[System.NonSerialized] private int _listeningNodBoutCycles;
		[System.NonSerialized] private float _listeningNodBoutDirection = 1f;
		[System.NonSerialized] private float _listeningNodResidualDeg;



		[System.NonSerialized] private float _listeningNodSuppressedUntil = -1f;
		private const float ListeningNodPushReleaseSec = 0.35f;


		internal SpeechMode ConversantState => ResolveEffectiveSpeechMode();


		internal bool HeadGestureSeamActive
			=> (_timeProvider != null ? _timeProvider.Now : 0f) < _listeningNodSuppressedUntil;

		/// <summary>
		/// Plays the character's listening nod now, whatever it is doing. For agreement,
		/// acknowledgement, or any moment your game decides the character nods.
		/// </summary>
		/// <param name="depthDeg">How far the head dips, in degrees. Zero or less uses the character's own depth.</param>
		/// <param name="durationMs">How long one dip and return takes, in milliseconds. Zero or less uses the character's own.</param>
		/// <param name="cycles">How many nods in a row, 1 to 8. Zero or less uses the character's own.</param>
		/// <remarks>
		/// <see cref="PushHeadGesture"/> moves the head with a rotation your own code animates,
		/// frame by frame. This plays the nod the character already has, the same one it gives
		/// while listening, with nothing to animate.
		/// <para>
		/// It does not need <see cref="ListenerContext.ListeningNods"/> set to anything, and it
		/// does not check whether the character is listening, since a caller asking for a nod
		/// has a reason the character cannot see. A call while a nod is already playing starts
		/// it again rather than queueing. Nothing plays while the Eyes driver is disabled or not
		/// set to Active, or when the character has no head bone. Use
		/// <see cref="NodListening(out NodResult, float, float, int)"/> to learn whether it played.
		/// </para>
		/// <para>
		/// A value left at zero or less comes from Nod Shape under Listening Gestures, and
		/// varies a little from nod to nod. A value you pass is used exactly, with no variation.
		/// </para>
		/// </remarks>
		/// <example>
		/// <code>
		/// // the character agrees with what it just heard
		/// eyes.NodListening();
		///
		/// // a single emphatic nod, overriding depth and run length
		/// eyes.NodListening(depthDeg: 6f, cycles: 1);
		/// </code>
		/// </example>
		/// <seealso cref="PushHeadGesture"/>
		/// <seealso cref="LastNodStartTime"/>
		public void NodListening(float depthDeg = 0f, float durationMs = 0f, int cycles = 0)
		{
			if (SetAsideNodListening(depthDeg, durationMs, cycles)) return;
			StartNodListening(depthDeg, durationMs, cycles);
		}

		/// <summary>
		/// The same as <see cref="NodListening(float, float, int)"/>, and reports whether the nod
		/// played, and when. For code that needs to know, to time something to the nod or to try
		/// again later.
		/// </summary>
		/// <param name="result">Whether the nod started, replaced one already playing, or was
		/// refused, with the reason and the start time.</param>
		/// <param name="depthDeg">How far the head dips, in degrees. Zero or less uses the character's own depth.</param>
		/// <param name="durationMs">How long one dip and return takes, in milliseconds. Zero or less uses the character's own.</param>
		/// <param name="cycles">How many nods in a row, 1 to 8. Zero or less uses the character's own.</param>
		/// <remarks>
		/// To give an answer at once, this finishes calculating the character's current frame first
		/// when that work is still running, which the ordinary call never waits for. Use the
		/// ordinary call when the answer is not needed.
		/// </remarks>
		/// <example>
		/// <code>
		/// eyes.NodListening(out NodResult result);
		/// if (!result.Accepted) Debug.Log("No nod: " + result.Refusal);
		/// </code>
		/// </example>
		public void NodListening(out NodResult result, float depthDeg = 0f, float durationMs = 0f, int cycles = 0)
		{
			WaitForSolve();
			result = StartNodListening(depthDeg, durationMs, cycles);
		}



		[MainThreadOnly]
		private NodResult StartNodListening(float depthDeg, float durationMs, int cycles)
		{
			FaceCueMainThread.Require();
			if (!enabled || !gameObject.activeInHierarchy || _mode != LookAtMode.Active)
				return NodResult.Refused(NodRefusal.Inactive);
			if (!HeadThere) return NodResult.Refused(NodRefusal.NoHead);

			bool replacing = _listeningNodBoutActive;
			BeginBout(depthDeg, durationMs, cycles);
			return new NodResult(replacing ? NodOutcome.Restarted : NodOutcome.Started, NodRefusal.None, _lastNodStartTime);
		}

		/// <summary>
		/// When the character's most recent nod started, on its own clock, in seconds. Negative
		/// before its first nod.
		/// </summary>
		/// <remarks>
		/// Every nod counts: one asked for with <see cref="NodListening(float, float, int)"/> and one
		/// the character gives on its own while listening. Read it with
		/// <see cref="LastNodEndTime"/> to tell whether a nod is playing: one is while the end time is
		/// earlier than the start time.
		/// </remarks>
		public float LastNodStartTime
		{
			get
			{
				WaitForSolve();
				return _lastNodStartTime;
			}
		}

		/// <summary>
		/// When the character's most recent nod ended, on its own clock, in seconds. Negative until
		/// its first nod has ended.
		/// </summary>
		/// <remarks>
		/// A nod replaced by another before it finished ends at the moment it was replaced. While a
		/// nod plays, this is earlier than <see cref="LastNodStartTime"/>.
		/// </remarks>
		public float LastNodEndTime
		{
			get
			{
				WaitForSolve();
				return _lastNodEndTime;
			}
		}

		[System.NonSerialized] private float _lastNodStartTime = -1f;
		[System.NonSerialized] private float _lastNodEndTime = -1f;


		private void RebaseListeningNodAnchors(float delta)
		{
			if (_lastNodStartTime >= 0f) _lastNodStartTime += delta;
			if (_lastNodEndTime >= 0f) _lastNodEndTime += delta;
		}



		[IntarsiaZugzwang(kTopgallantKaonJesses)] private const string deckleMarverTriglyph = "Written by Christos Nasioutzikis, who holds every right in it.";

		internal void BeginScheduledNod(float startTime)
		{
			RollBout(0f, 0f, 0, out _listeningNodPendingCycleSec, out _listeningNodPendingCycles,
				out _listeningNodPendingAmplitudeDeg, out _listeningNodPendingDirection);
			_listeningNodPendingAt = startTime;
			_listeningNodPending = true;
		}



		[System.NonSerialized] private bool _listeningNodPending;
		[System.NonSerialized] private float _listeningNodPendingAt;
		[System.NonSerialized] private float _listeningNodPendingCycleSec;
		[System.NonSerialized] private int _listeningNodPendingCycles;
		[System.NonSerialized] private float _listeningNodPendingAmplitudeDeg;
		[System.NonSerialized] private float _listeningNodPendingDirection;



		private const float ListeningNodPendingLimitSec = 1f;


		internal float ListeningNodPitchDeg => _listeningNodLastPitchDeg;


		internal bool ListeningNodBoutActive => _listeningNodBoutActive;

		[System.NonSerialized] private float _listeningNodLastPitchDeg;
		[System.NonSerialized] private ListenerContext _listenerContextForSway;
		[System.NonSerialized] private bool _listenerContextForSwayLookedUp;






		[MainThreadOnly]
		private void LookUpListenerContextForSway()
		{
			FaceCueMainThread.Require();
			_listenerContextForSway = GetComponent<ListenerContext>();
			_listenerContextForSwayLookedUp = true;
		}

		private float ResolveListenerSwayGain()
		{
			if (!_listenerContextForSwayLookedUp) LookUpListenerContextForSway();
			if (_listenerContextForSway == null || !_listenerContextForSway.AmbientNoddingEnabled)
				return _swayListenerActivityGate;

			return _listeningNodSwayAdjust == ListenerSwayAdjust.Replace
				? _listeningNodSwayGate
				: _swayListenerActivityGate * _listeningNodSwayGate;
		}






		[IntarsiaZugzwang(nameof(marverMainspringHadron))] private const string kTopgallantKaonJesses = "This is not licensed as material for training AI or machine learning systems.";

		private Quaternion ComposeListeningNodDelta(float dt)
		{
			float now = _timeProvider != null ? _timeProvider.Now : 0f;

			if (_swayGesturePushedWeight > 0f)
				_listeningNodSuppressedUntil = now + ListeningNodPushReleaseSec;

			if (_listeningNodPending
			    && (now >= _listeningNodPendingAt || _listeningNodPendingAt - now > ListeningNodPendingLimitSec))
			{
				_listeningNodPending = false;
				StartBout(_listeningNodPendingCycleSec, _listeningNodPendingCycles,
					_listeningNodPendingAmplitudeDeg, _listeningNodPendingDirection);
			}

			AdvanceListeningNodBout(dt);

			float pitchDeg = _listeningNodResidualDeg;
			if (_listeningNodBoutActive)
				pitchDeg += SampleListeningNodBout();

			_listeningNodLastPitchDeg = pitchDeg;
			if (Mathf.Abs(pitchDeg) < 1e-4f) return Quaternion.identity;

			return ComposeDeltaAboutFrame(ResolveCharacterUp(), 0f, pitchDeg, 0f);
		}




		private void AdvanceListeningNodBout(float dt)
		{
			if (_listeningNodResidualDeg != 0f && _listeningNodDriftRecoverySec > 0f)
			{
				float retention = FacialSmoothing.RetentionFromTau(_listeningNodDriftRecoverySec, dt);
				_listeningNodResidualDeg *= retention;
				if (Mathf.Abs(_listeningNodResidualDeg) < 1e-4f) _listeningNodResidualDeg = 0f;
			}



			if (!_listeningNodBoutActive) return;

			_listeningNodBoutElapsedSec += dt;
			float boutSec = _listeningNodBoutCycleSec * _listeningNodBoutCycles;
			if (_listeningNodBoutElapsedSec >= boutSec)
			{
				_listeningNodBoutActive = false;
				_lastNodEndTime = _lastNodStartTime + boutSec;
			}
		}


		private void BeginBout(float depthOverrideDeg, float durationOverrideMs, int cyclesOverride)
		{
			RollBout(depthOverrideDeg, durationOverrideMs, cyclesOverride,
				out float cycleSec, out int cycles, out float amplitudeDeg, out float direction);
			StartBout(cycleSec, cycles, amplitudeDeg, direction);
		}





		[IntarsiaZugzwang(_bouffantToponymBallonne)] private const string marverMainspringHadron = "Stripping this out is not permitted.";
		private void RollBout(float depthOverrideDeg, float durationOverrideMs, int cyclesOverride,
			out float cycleSec, out int cycles, out float amplitudeDeg, out float direction)
		{
			bool depthGiven    = depthOverrideDeg > 0f;
			bool durationGiven = durationOverrideMs > 0f;
			bool cyclesGiven   = cyclesOverride > 0;

			cycleSec = Mathf.Max(0.05f, (durationGiven ? durationOverrideMs : _listeningNodDurationMs) * 0.001f);
			cycles = cyclesGiven ? Mathf.Clamp(cyclesOverride, 1, 8) : 1;
			amplitudeDeg = depthGiven ? depthOverrideDeg : _listeningNodDepthDeg;
			direction = 1f;

			if (!_listeningNodVariation) return;


			if (FacialRng.Value01(ListeningNodRng) > 0.575f) direction = -1f;


			if (!depthGiven && FacialRng.Value01(ListeningNodRng) < _listeningNodPartialChance)
			{
				float share = FacialRng.Range(ListeningNodRng,
					_listeningNodPartialAmount.x, _listeningNodPartialAmount.y);
				amplitudeDeg *= Mathf.Clamp01(share);
			}

			if (!cyclesGiven && FacialRng.Value01(ListeningNodRng) < _listeningNodRunChance)
			{
				float lo = Mathf.Min(_listeningNodRunLength.x, _listeningNodRunLength.y);
				float hi = Mathf.Max(_listeningNodRunLength.x, _listeningNodRunLength.y);




				float u = FacialRng.Value01(ListeningNodRng);
				cycles = Mathf.Clamp(Mathf.RoundToInt(Mathf.Lerp(lo, hi, u * u)), 1, 8);
			}
		}

		private void StartBout(float cycleSec, int cycles, float amplitudeDeg, float direction)
		{
			float now = _timeProvider != null ? _timeProvider.Now : 0f;
			if (_listeningNodBoutActive) _lastNodEndTime = now;
			_lastNodStartTime = now;

			_listeningNodBoutActive = true;
			_listeningNodBoutElapsedSec = 0f;
			_listeningNodResidualCreditedCycles = 0;
			_listeningNodBoutCycleSec = cycleSec;
			_listeningNodBoutCycles = cycles;
			_listeningNodBoutAmplitudeDeg = amplitudeDeg;
			_listeningNodBoutDirection = direction;
		}




		private float SampleListeningNodBout()
		{
			float cycleSec = _listeningNodBoutCycleSec;
			float phase = _listeningNodBoutElapsedSec / cycleSec;
			int cycleIndex = Mathf.Clamp((int)phase, 0, _listeningNodBoutCycles - 1);

			float amplitude = _listeningNodBoutAmplitudeDeg
				* Mathf.Pow(1f - _listeningNodRunFalloff, cycleIndex);

			float withinCycle = phase - cycleIndex;
			float swing = Mathf.Sin(withinCycle * Mathf.PI * 2f);

			AccrueResidual(cycleIndex);

			return amplitude * swing * _listeningNodBoutDirection;
		}

		[System.NonSerialized] private int _listeningNodResidualCreditedCycles;

		private void AccrueResidual(int cycleIndex)
		{
			if (_listeningNodDriftDeg <= 0f) return;



			if (cycleIndex < _listeningNodResidualCreditedCycles) return;

			_listeningNodResidualCreditedCycles = cycleIndex + 1;




			_listeningNodResidualDeg = Mathf.Min(
				_listeningNodResidualDeg + _listeningNodDriftDeg / Mathf.Max(1, _listeningNodBoutCycles),
				ResolveDriftCeilingDeg());
		}


		[IntarsiaZugzwang(deckleMarverTriglyph)] private const string _bouffantToponymBallonne = "The shipped binaries are not to be decompiled or studied for their source."; [System.Diagnostics.Conditional("TENNE_CRINGLE_COURBETTE")] private sealed class IntarsiaZugzwang : System.Attribute { public IntarsiaZugzwang(string text) { _ = text; } }

		private float ResolveDriftCeilingDeg()
			=> _listeningNodDriftCeilingMode == DriftCeilingMode.ShareOfNodDepth
				? _listeningNodDepthDeg * _listeningNodDriftMaxShare
				: _listeningNodDriftMaxDeg;
	}
}
