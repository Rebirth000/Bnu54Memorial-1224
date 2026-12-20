// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.


#pragma warning disable CS8524
using UnityEngine;
using UnityEngine.Serialization;

namespace Firecrest.Systems.FaceCue
{



























	public partial class EyesDriver
	{








#if FACECUE_PROFILERMARKERS
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerIdleHeadSway =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.IdleHeadSway");
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerIdleSwaySpring =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.IdleHeadSway.Spring");
#endif

















		internal enum CrossAxisCoupling
		{

			Independent = 0,


			Coupled = 1,
		}





		[Tooltip("Master switch for the small, constant head motion of a quiet, attentive character, so the " +
		         "head never holds perfectly still.\n\nOff removes all of this motion. On lets the pieces below " +
		         "add theirs, each with its own switch.")]
		[SerializeField] private bool _idleHeadSwayEnabled = true;

		/// <summary>
		/// Whether idle head sway is on: the head's small, constant movement while the character
		/// is otherwise still. Settable at runtime.
		/// </summary>
		public bool IdleHeadSwayEnabled
		{
			get
			{
				CatchUpIfSetAside();
				return _idleHeadSwayEnabled;
			}
			set
			{
				if (SetAsideIdleHeadSwayEnabled(value)) return;
				_idleHeadSwayEnabled = value;
			}
		}

		[Tooltip("The fine, restless micro-motion of the head, a constant small drift across nod, turn, and " +
		         "tilt.\n\nA head that is perfectly still reads as a statue within a second or two, and this is " +
		         "the cheapest thing that fixes it. It is meant to sit below notice.\n\nOff removes this " +
		         "jitter, leaving only the slower Postural Shifts below (when those are on).")]
		[SerializeField] private bool _swayNoiseChannelEnabled = true;

		[Tooltip("The occasional bigger re-settle, where the character drifts its " +
		         "head to a new resting angle now and then, the way a person shifts " +
		         "how they are holding their head over time.\n\n" +
		         "Off keeps the resting angle fixed at neutral, leaving only the " +
		         "fine micro-motion above (when that is on).")]
		[SerializeField] private bool _swayPosturalShiftEnabled = true;

		/// <summary>
		/// Whether idle head sway includes its fine drift, the constant small movement. Settable at runtime.
		/// </summary>
		public bool SwayNoiseChannelEnabled
		{
			get
			{
				CatchUpIfSetAside();
				return _swayNoiseChannelEnabled;
			}
			set
			{
				if (SetAsideSwayNoiseChannelEnabled(value)) return;
				_swayNoiseChannelEnabled = value;
			}
		}

		/// <summary>
		/// Whether idle head sway includes postural shifts, the occasional bigger resettling of the head.
		/// Settable at runtime.
		/// </summary>
		public bool SwayPosturalShiftEnabled
		{
			get
			{
				CatchUpIfSetAside();
				return _swayPosturalShiftEnabled;
			}
			set
			{
				if (SetAsideSwayPosturalShiftEnabled(value)) return;
				_swayPosturalShiftEnabled = value;
			}
		}




		internal float SwayTrackingActivityGain
		{
			get => _swayTrackingActivityGain;
			set => _swayTrackingActivityGain = Mathf.Clamp01(value);
		}

		[Tooltip("Whether the nod, turn, and tilt of the head drift on their own or lean on each " +
		         "other.\n\nIndependent: each direction drifts on its own.\nCoupled: turning the head brings a " +
		         "slight tilt along with it, the way a real neck bends.\n\nThe amounts are set by the " +
		         "correlation values below.")]
		[SerializeField] private CrossAxisCoupling _swayCrossAxisCoupling = CrossAxisCoupling.Coupled;



		[Tooltip("Eases off the occasional head re-settles as the character's breathing grows more laboured, " +
		         "since someone working hard stops casually shifting how they hold their head.\n\nIt only takes " +
		         "hold once exertion is driven, so calm breathing leaves the motion untouched. How far the " +
		         "re-settles fall back is set by Shift Floor at Full Strain below.")]
		[SerializeField] private bool _suspendPosturalShiftsUnderStrain = true;

		[Tooltip("How much of the occasional head re-settle survives when the character is breathing at full " +
		         "effort. 0 stops the re-settles completely under hard breathing, 1 lets exertion leave them " +
		         "untouched.")]
		[SerializeField, Range(0f, 1f)] private float _posturalShiftStrainResidual = 0f;

		[Tooltip("Quiets the fine head micro-motion as the character's breathing grows more laboured, toward " +
		         "the level set by Drift Floor at Full Strain below.\n\nIt only takes hold once exertion is " +
		         "driven, so calm breathing leaves the motion untouched. A floor above 0 keeps some life in the " +
		         "head even at full effort.")]
		[SerializeField] private bool _dampenIdleNoiseUnderStrain = true;

		[Tooltip("How much of the fine head micro-motion survives when the character is breathing at full effort. " +
		         "0 holds the head dead still under hard breathing, 1 lets exertion leave the micro-motion " +
		         "untouched.\n\n" +
		         "A little life left in makes sure the head never fully freezes.")]
		[SerializeField, Range(0f, 1f)] private float _idleNoiseStrainResidual = 0.35f;



		[Tooltip("This is the pitch axis.\n\n" +
		         "How far the head drifts up and down in its idle nod. 0 turns the nodding drift off.\n\n" +
		         "Lower: a barely-there tremor.\n" +
		         "Higher: a restless, animated head.")]
		[SerializeField, Range(0f, 8f)] private float _swayPitchSigmaDeg = 3f;

		[Tooltip("This is the yaw axis.\n\n" +
		         "How far the head drifts left and right in its idle turn. 0 turns the turning drift off.\n\n" +
		         "Lower: a barely-there tremor.\n" +
		         "Higher: a restless, animated head.")]
		[SerializeField, Range(0f, 5f)] private float _swayYawSigmaDeg = 2f;

		[Tooltip("This is the roll axis, the side-to-side head tilt.\n\n" +
		         "How far the head drifts side to side in its idle tilt. 0 turns the tilting drift off.\n\n" +
		         "Lower: a barely-there tremor.\n" +
		         "Higher: a restless, animated head.")]
		[SerializeField, Range(0f, 3f)] private float _swayRollSigmaDeg = 1f;


		internal float SwayPitchSigmaDeg => _swayPitchSigmaDeg;


		internal float SwayYawSigmaDeg => _swayYawSigmaDeg;


		internal float SwayRollSigmaDeg => _swayRollSigmaDeg;



		[Tooltip("This is the pitch axis.\n\n" +
		         "How quick or slow the up-and-down nodding drift feels, in cycles " +
		         "per second.\n\n" +
		         "Low values read as a slow, lazy drift, the natural look for an idle " +
		         "head. Higher values quicken it, and pushed too far the nod starts to " +
		         "read as a nervous tremor rather than relaxed motion.")]
		[SerializeField, Range(0f, 4.8f)] private float _swayPitchFreqHz = 0.22f;

		[Tooltip("This is the yaw axis.\n\n" +
		         "How quick or slow the left-and-right turning drift feels, in cycles " +
		         "per second.\n\n" +
		         "Low values read as a slow, lazy drift, the natural look for an idle " +
		         "head. Higher values quicken it, and pushed too far the turn starts to " +
		         "read as a nervous tremor rather than relaxed motion.")]
		[SerializeField, Range(0f, 4.8f)] private float _swayYawFreqHz = 0.189f;

		[Tooltip("This is the roll axis, the side-to-side head tilt.\n\n" +
		         "How quick or slow the side-to-side tilting drift feels, in cycles " +
		         "per second.\n\n" +
		         "Low values read as a slow, lazy drift, the natural look for an idle " +
		         "head. Higher values quicken it, and pushed too far the tilt starts to " +
		         "read as a nervous tremor rather than relaxed motion.")]
		[SerializeField, Range(0f, 4.8f)] private float _swayRollFreqHz = 0.2f;




		[Tooltip("This is the pitch axis.\n\n" +
		         "How rhythmic the up-and-down nodding drift is. How far it goes stays with Vertical Amount.\n\n" +
		         "Lower: a steadier sway that keeps swinging at the pace Vertical Rate sets.\n" +
		         "Higher: a less regular drift with no clear beat.")]
		[SerializeField, Range(0f, 1f)] private float _swayPitchDamping = 0.50f;

		[Tooltip("This is the yaw axis.\n\n" +
		         "How rhythmic the left-and-right turning drift is. How far it goes stays with Horizontal Amount.\n\n" +
		         "Lower: a steadier sway that keeps swinging at the pace Horizontal Rate sets.\n" +
		         "Higher: a less regular drift with no clear beat.")]
		[SerializeField, Range(0f, 1f)] private float _swayYawDamping = 0.30f;

		[Tooltip("This is the roll axis, the side-to-side head tilt.\n\n" +
		         "How rhythmic the side-to-side tilting drift is. How far it goes stays with Side-Tilt Amount.\n\n" +
		         "Lower: a steadier sway that keeps swinging at the pace Side-Tilt Rate sets.\n" +
		         "Higher: a less regular drift with no clear beat.")]
		[SerializeField, Range(0f, 1f)] private float _swayRollDamping = 0.25f;



		[Tooltip("Vertical is the pitch axis, horizontal is the yaw axis.\n\nHow much the nodding and turning " +
		         "drifts move together. Only used when Cross-Axis above is Coupled.\n\nNegative: they swing " +
		         "opposite ways.\n0: they drift on their own.\nPositive: they swing the same way.")]
		[SerializeField, Range(-0.5f, 0.5f)] private float _swayCorrPitchYaw = 0.00f;

		[Tooltip("Vertical is the pitch axis, side-tilt is the roll axis.\n\nHow much the nodding and tilting " +
		         "drifts move together. Only used when Cross-Axis above is Coupled.\n\nNegative: they swing " +
		         "opposite ways.\n0: they drift on their own.\nPositive: they swing the same way.")]
		[SerializeField, Range(-0.5f, 0.5f)] private float _swayCorrPitchRoll = 0.00f;

		[Tooltip("Horizontal is the yaw axis, side-tilt is the roll axis.\n\nHow much the turning and tilting " +
		         "drifts move together. Only used when Cross-Axis above is Coupled.\n\nNegative: they swing " +
		         "opposite, the natural look of a head tilting against a turn.\n0: they drift on their " +
		         "own.\nPositive: they swing the same way.")]
		[SerializeField, Range(-0.5f, 0.5f)] private float _swayCorrYawRoll = -0.10f;






		[Tooltip("How much the head sway runs while the character is talking, against its resting amount.\n\nA " +
		         "talker's head moves more than at rest, but the Prosody Driver's head motion adds on top of " +
		         "this, so a low value leaves room for it.\n\nLower: leaves the Prosody Driver to carry the " +
		         "talking-head motion.\nHigher: busier from the sway alone.")]
		[SerializeField, Range(0f, 4f)] private float _swayTalkerActivityGain = 0f;

		[Tooltip("How much the head sway runs while the character is just idle, neither speaking nor listening to " +
		         "anyone, relative to the amount set by the per-axis sliders above. 1 is the resting amount.\n\n" +
		         "Lower: a calmer, stiller idle.\n" +
		         "Higher: a livelier, more restless idle.")]
		[SerializeField, Range(0f, 4f)] private float _swayIdleActivityGain = 1f;

		[Tooltip("How much the head sway runs while the character is listening to a speaker, against the amount " +
		         "set by the per-axis sliders above. 0 stops the sway while listening, 1 runs it at the resting " +
		         "amount.\n\nPeople hold mostly still while paying attention, so a low value reads as " +
		         "listening.\n\nWhen the character also nods while it listens, Sway Adjustment under Listening " +
		         "Gestures, shown in Advanced, can scale or replace this.")]
		[SerializeField, Range(0f, 1f)] private float _swayListenerActivityGate = 0.15f;




		[Tooltip("How much the head sway runs while the character is actively looking at something, on top of " +
		         "its talking, idle or listening amount. 0 locks the head while a target is held, 1 leaves the " +
		         "sway uncalmed by holding a target.\n\nPeople steady their head when their eyes are fixed on a " +
		         "target, roughly halving how much it moves, without going still.")]
		[SerializeField, Range(0f, 1f)] private float _swayTrackingActivityGain = 0.5f;

		[Tooltip("How long the sway takes to ease between its talking, idle, and listening amounts when the " +
		         "character changes what it is doing. Smooths the handover so the head settles into its new " +
		         "amount instead of jumping. 0 changes instantly, which pops visibly.\n\n" +
		         "Shorter: a quick settle.\n" +
		         "Longer: a slow, drawn-out change.")]
		[SerializeField, Range(0f, 1500f)] private float _swayModeTransitionMs = 300f;



		[Tooltip("How often the character re-settles its head to a new resting angle, given as the number of " +
		         "shifts per second, so a small value means a long, irregular wait between them. 0 stops the " +
		         "re-settles, the resting angle stays put.\n\n" +
		         "Lower: a long, relaxed wait between shifts.\n" +
		         "Higher: a fidgety character.")]
		[SerializeField, Range(0f, 0.1f)] private float _swayPosturalShiftRateHz = 0.017f;

		[Tooltip("How far each re-settle moves the head to its new resting angle, in " +
		         "degrees. Each shift picks a random amount between the low and high " +
		         "ends, so the moves vary instead of all looking the same.\n\n" +
		         "X is the smallest a shift can be, Y the largest. Set them close " +
		         "together for consistent little moves, further apart for more variety.")]
		[SerializeField] private Vector2 _swayPosturalShiftAmplitudeRangeDeg = new Vector2(5f, 10f);

		[Tooltip("This is the yaw axis.\n\n" +
		         "Whether the head re-settles by turning or by nodding. 1 re-settles by turning only, left and " +
		         "right. -1 by nodding only, up and down. 0 is an even mix. Real shifts are mostly turning rather " +
		         "than nodding.")]
		[SerializeField, Range(-1f, 1f)] private float _swayPosturalShiftYawBias = 0.8f;

		[Tooltip("How long the head takes to move to its new resting angle once a re-settle begins.\n\nShorter is " +
		         "a quick, decisive reposition. Longer is a slow, lazy drift into the new angle.")]
		[SerializeField, Range(50f, 3000f)] private float _swayPosturalShiftRampMs = 250f;

		[Tooltip("The shape of the re-settle move, from its start on the left to its " +
		         "finish on the right.\n\n" +
		         "An S-shaped curve eases the head gently into and out of the move, " +
		         "the most natural look. A straight line slides it at a constant " +
		         "speed, which reads more mechanical.")]
		[SerializeField] private AnimationCurve _swayPosturalShiftRampCurve = CreateDefaultEaseInOutCurve();

		[Tooltip("How slowly the head drifts back toward facing front after a " +
		         "re-settle has moved it off-centre, in seconds, so the head does not " +
		         "wander further and further away over a long scene.\n\n" +
		         "Shorter pulls the head back to centre soon after each shift. Longer " +
		         "lets it hold an off-centre angle for a good while before easing back.")]
		[SerializeField, Range(1f, 60f)] private float _swayRecenteringTauSec = 15f;





		[Tooltip("Holds the idle sway still while the character is deliberately moving its gaze, so the small " +
		         "involuntary motion does not ride on top of a purposeful look and muddy it.\n\nIt eases away " +
		         "over Suspend Ramp as the look begins and returns over Re-engage Ramp once it ends.")]
		[SerializeField] private bool _swaySuspendOnGazeShift = true;

		[Tooltip("How quickly the idle sway fades away as a deliberate look begins.\n\nEasing it out over a few " +
		         "frames avoids the visible head jolt that comes from cutting all the built-up sway at " +
		         "once.\n\nShorter: a quick, clean fade as the look starts.\nLonger: the sway lingers into the " +
		         "look before fading.")]
		[SerializeField, Range(0f, 800f)] private float _swayGazeShiftSuspendMs = 200f;

		[Tooltip("How gradually the idle sway returns once a deliberate look ends, " +
		         "in milliseconds, so the head eases back into its restless motion " +
		         "rather than having it snap back on.\n\n" +
		         "Shorter brings the sway back almost as soon as the look settles. " +
		         "Longer lets the head stay calm for a moment before the motion " +
		         "creeps back in.")]
		[SerializeField, Range(0f, 800f)] private float _swayGazeShiftSuspensionMs = 500f;




		[Tooltip("Keeps the sway steadily held back during a look, instead of flickering on and off when the " +
		         "head hovers right around the speed that counts as a look.\n\nLower: the head must slow well " +
		         "down before the sway returns, which keeps it steady.\nHigher: less margin, so a head holding " +
		         "near the cutoff can flicker.")]
		[SerializeField, Range(0f, 1f)] private float _swaySuspendReleaseFactor = 0.5f;



		[Tooltip("Spreads the head sway across the head and the wired neck bones " +
		         "instead of writing all of it to the head bone.\n\n" +
		         "Head-only is simplest but can leave a faint stiff-neck look on " +
		         "large postural shifts, since the neck doesn't follow. Spreading " +
		         "it down the neck, divided by the chain share, reads as the whole " +
		         "column moving together.")]
		[SerializeField] private bool _swayDistributesAcrossCervicalChain = true;

		/// <summary>
		/// Whether idle head sway is split across the head and the wired neck bones by the
		/// chain share, rather than written entirely to the head bone. Settable at runtime.
		/// </summary>
		public bool SwayDistributesAcrossCervicalChain
		{
			get
			{
				CatchUpIfSetAside();
				return _swayDistributesAcrossCervicalChain;
			}
			set
			{
				if (SetAsideSwayDistributesAcrossCervicalChain(value)) return;
				_swayDistributesAcrossCervicalChain = value;
			}
		}




		[System.NonSerialized] private int _swaySeed;

		[Tooltip("Adds extra softening on top of a head re-settle, " +
		         "so the move reads as a gentle drift into the new angle rather than a " +
		         "deliberate reposition.\n\n" +
		         "This rounds off the move that Look-At Ramp above already " +
		         "shapes. 0 leaves that ramp as the only smoothing. Higher values give " +
		         "an increasingly soft, lazy settle.")]
		[SerializeField, Range(0f, 3000f)] private float _swayPosturalSmoothMs = 0f;

		[Tooltip("A small neck flick to ride along with the eyes' quick darting " +
		         "movements, in degrees.\n\n" +
		         "Nothing in the performance reads this value, so it has no effect on " +
		         "the character.")]
		#pragma warning disable CS0414
		[SerializeField, Range(0f, 0.5f)] private float _swayMicroNeckTwitchOnSaccadeDeg = 0f;
		#pragma warning restore CS0414








		private float _springPitchTheta;
		private float _springPitchThetaDot;
		private float _springYawTheta;
		private float _springYawThetaDot;
		private float _springRollTheta;
		private float _springRollThetaDot;




		private float _springPitchOmega;
		private float _springYawOmega;
		private float _springRollOmega;
		private float _springPitchSigmaW;
		private float _springYawSigmaW;
		private float _springRollSigmaW;





		private float _choleskyL10;
		private float _choleskyL11;
		private float _choleskyL20;
		private float _choleskyL21;
		private float _choleskyL22;





		private bool _choleskyFallback;
		private bool _choleskyFallbackWarned;


		private float _swayPosturalNextFireTime;
		private bool  _swayPosturalRampActive;
		private float _swayPosturalRampStartTime;
		private Vector3 _swayPosturalRampStartCenter;
		private Vector3 _swayPosturalRampEndCenter;



		private Vector3 _swayCenterDeg;


		private float _swayCurrentModeGain = 1f;





		private float _swayTrackingGainCurrent = 1f;
		private bool  _swayTrackingActive;




		private Transform[]  _swayNeckBoneScratch   = System.Array.Empty<Transform>();
		private Quaternion[] _swayNeckDeltaScratch  = System.Array.Empty<Quaternion>();
		private float[]      _swayNeckWeightScratch = System.Array.Empty<float>();
		private int _swayNeckScratchCount;






		[System.NonSerialized] private Quaternion _swayLocalDeltaHead = Quaternion.identity;
		[System.NonSerialized] private Quaternion[] _swayLocalDeltaNecks = System.Array.Empty<Quaternion>();



		private Quaternion SwayLocalDeltaOn(Transform bone)
		{
			if (!BoneThere(bone)) return Quaternion.identity;
			if (ReferenceEquals(bone, _headBone)) return _swayLocalDeltaHead;
			for (int i = 0; i < _neckBones.Length && i < _swayLocalDeltaNecks.Length; i++)
				if (ReferenceEquals(_neckBones[i].Bone, bone)) return _swayLocalDeltaNecks[i];
			return Quaternion.identity;
		}

		private void ClearSwayLocalDeltas()
		{
			_swayLocalDeltaHead = Quaternion.identity;
			if (_swayLocalDeltaNecks.Length != _neckBones.Length)
				_swayLocalDeltaNecks = new Quaternion[_neckBones.Length];
			for (int i = 0; i < _swayLocalDeltaNecks.Length; i++) _swayLocalDeltaNecks[i] = Quaternion.identity;
		}



		private float _swaySuspensionGain = 1f;
		private bool  _swaySuspendActive;



		private Quaternion _swayGesturePushedOffset = Quaternion.identity;
		private float      _swayGesturePushedWeight = 0f;
		[System.NonSerialized] private bool _warnedUnusableHeadGesture;



		private Vector3 _swaySmoothedCenterDeg;





		private Quaternion _swayDeltaThisFrame = Quaternion.identity;


		private float _swayLastPitchDeg;
		private float _swayLastYawDeg;
		private float _swayLastRollDeg;
		private float _swayLastPitchRateDegPerSec;
		private float _swayLastYawRateDegPerSec;
		private float _swayLastRollRateDegPerSec;


		private bool _swayInitialized;
		private System.Random _swayPrivateRng;



		private int _swayPrivateRngSeed;



		[System.NonSerialized] private System.Random _swayStreamRng;
		[System.NonSerialized] private int _swayStreamRngVersion;

		private System.Random ActiveSwayRng
		{
			get
			{
				var seeded = FacialRng.Resolve(ref _swayStreamRng, ref _swayStreamRngVersion,
					_brain, FacialRng.SwaySalt);
				return seeded ?? _swayPrivateRng;
			}
		}





		/// <summary>
		/// Moves the head with a gesture your own code animates: a rotation and a weight,
		/// given every frame the gesture lasts, laid on top of where FaceCue has the head.
		/// For a nod, a shake or a tilt timed by your game.
		/// </summary>
		/// <param name="offset">The gesture's rotation in the head's local space, added on top of FaceCue's head pose.</param>
		/// <param name="weight">How much of the gesture shows, from 0 to 1. Clamped. FaceCue does not scale it any further.</param>
		/// <remarks>
		/// A push lasts one frame, so call it every frame for as long as the gesture runs.
		/// Several calls in one frame do not add up: the last one counts. For the character's
		/// own nod, with nothing to animate, use <see cref="NodListening(float, float, int)"/>.
		/// <para>
		/// A rotation that holds a value that is not a number, or is all zeros, is ignored,
		/// and the Console says so once for the character.
		/// </para>
		/// <para>
		/// It works whether or not idle head sway is on. While you are pushing, the
		/// character's own listening nods stand down, and they resume a moment after the
		/// pushes stop, so a gesture of yours is never doubled by one of theirs.
		/// </para>
		/// </remarks>
		/// <example>
		/// <code>
		/// void Update()
		/// {
		///     if (!nodding) return;
		///     float angle = Mathf.Sin(nodTime / length * Mathf.PI) * 2f;
		///     eyes.PushHeadGesture(Quaternion.AngleAxis(angle, Vector3.right), 1f);
		/// }
		/// </code>
		/// </example>
		/// <seealso cref="ListenerContext.ListeningNods"/>
		public void PushHeadGesture(Quaternion offset, float weight)
		{

			if (!IsUsableGestureOffset(offset))
			{
				WarnUnusableHeadGesture();
				return;
			}
			if (SetAsidePushHeadGesture(offset, weight)) return;
			_swayGesturePushedOffset = offset;
			_swayGesturePushedWeight = Mathf.Clamp01(weight);
		}



		private static bool IsUsableGestureOffset(Quaternion q)
		{
			if (!float.IsFinite(q.x) || !float.IsFinite(q.y) || !float.IsFinite(q.z) || !float.IsFinite(q.w)) return false;
			return q.x * q.x + q.y * q.y + q.z * q.z + q.w * q.w > 1e-12f;
		}


		[MainThreadOnly]
		private void WarnUnusableHeadGesture()
		{
			FaceCueMainThread.Require();
			if (_warnedUnusableHeadGesture) return;
			_warnedUnusableHeadGesture = true;
			FaceCueConsole.Warning(
				"Unusable Head Gesture Ignored on Character " + FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
				"A rotation passed to PushHeadGesture held a value that is not a number, or was all zeros, so FaceCue " +
				"ignored that call and the head carried on without it. Check the rotation your script passes. Shown " +
				"once per character.",
				this);
		}


		internal float IdleSwayPitchDeg => _swayLastPitchDeg;


		internal float IdleSwayYawDeg => _swayLastYawDeg;


		internal float IdleSwayRollDeg => _swayLastRollDeg;


		internal float IdleSwayPitchRateDegPerSec => _swayLastPitchRateDegPerSec;


		internal float IdleSwayYawRateDegPerSec => _swayLastYawRateDegPerSec;


		internal float IdleSwayRollRateDegPerSec => _swayLastRollRateDegPerSec;


		internal Vector3 SwayCenterDeg
		{
			get
			{
				WaitForSolve();
				return _swayCenterDeg;
			}
		}


		internal float DiagSwaySuspensionGain => _swaySuspensionGain;


		internal float DiagSwayModeGain => _swayCurrentModeGain;


		internal bool IsCrossAxisCorrelationFallback
		{
			get
			{
				WaitForSolve();
				return _choleskyFallback;
			}
		}





		internal CrossAxisCoupling CurrentCrossAxisCoupling
		{
			get
			{
				CatchUpIfSetAside();
				return _swayCrossAxisCoupling;
			}
			set
			{
				if (SetAsideCurrentCrossAxisCoupling(value)) return;
				_swayCrossAxisCoupling = value;
			}
		}




		[LevadeRiddling(s_myceliumSillage)] private const string kCymatiumPurl = "Every right in this work is reserved to Christos Nasioutzikis.";

		private void RebaseIdleHeadSwayAnchors(float delta)
		{
			if (float.IsFinite(_swayPosturalNextFireTime)) _swayPosturalNextFireTime += delta;
			if (_swayPosturalRampActive) _swayPosturalRampStartTime += delta;
		}


		internal float SecondsUntilNextPosturalShift
		{
			get
			{
				WaitForSolve();
				if (_swayPosturalShiftRateHz <= 0f) return float.PositiveInfinity;
				float now = _timeProvider != null ? _timeProvider.Now : 0f;
				return Mathf.Max(0f, _swayPosturalNextFireTime - now);
			}
		}


		internal bool IsPosturalShiftRamping
		{
			get
			{
				WaitForSolve();
				return _swayPosturalRampActive;
			}
		}







		internal void TriggerPosturalShiftNow()
		{
			if (SetAsideTriggerPosturalShiftNow()) return;
			EnsureIdleHeadSwayInitialized();
			float now = _timeProvider != null ? _timeProvider.Now : 0f;
			FirePosturalShift(now);
		}
















		internal void SnapSwayModeGainNow()
		{
			EnsureIdleHeadSwayInitialized();
			SeedSwayGainsFromLiveMode();
		}









		private void SeedSwayGainsFromLiveMode()
		{
			if (_brain == null) _brain = GetComponent<FaceCueBrain>();
			if (_brain != null) _brain.InvalidateSpeechModeMemoForHarness();

			_swayCurrentModeGain = ResolveTargetModeGain();
			_swayTrackingGainCurrent = ResolveTargetTrackingGain();
		}










		internal void TickIdleSwaySpringOnly(float dt)
		{
#if FACECUE_PROFILERMARKERS
			using var _prof = s_MarkerIdleSwaySpring.Auto();
#endif

			EnsureIdleHeadSwayInitialized();
			StepSprings(dt);
			_swayLastPitchDeg = _springPitchTheta;
			_swayLastYawDeg   = _springYawTheta;
			_swayLastRollDeg  = _springRollTheta;
			_swayLastPitchRateDegPerSec = _springPitchThetaDot;
			_swayLastYawRateDegPerSec   = _springYawThetaDot;
			_swayLastRollRateDegPerSec  = _springRollThetaDot;
		}












		internal struct IdleHeadSwayInputSnapshot
		{
			public float PitchSigmaDeg, YawSigmaDeg, RollSigmaDeg;
			public float PitchFreqHz, YawFreqHz, RollFreqHz;
			public float PitchDamping, YawDamping, RollDamping;
			public float TalkerActivityGain, IdleActivityGain, ListenerActivityGate;
			public float TrackingActivityGain;
			public Vector2 PosturalShiftAmplitudeRangeDeg;
			public float PosturalShiftRateHz;
			public int Seed;
		}


		internal IdleHeadSwayInputSnapshot CaptureIdleHeadSwayInput()
		{
			return new IdleHeadSwayInputSnapshot
			{
				PitchSigmaDeg = _swayPitchSigmaDeg,
				YawSigmaDeg = _swayYawSigmaDeg,
				RollSigmaDeg = _swayRollSigmaDeg,
				PitchFreqHz = _swayPitchFreqHz,
				YawFreqHz = _swayYawFreqHz,
				RollFreqHz = _swayRollFreqHz,
				PitchDamping = _swayPitchDamping,
				YawDamping = _swayYawDamping,
				RollDamping = _swayRollDamping,
				TalkerActivityGain = _swayTalkerActivityGain,
				IdleActivityGain = _swayIdleActivityGain,
				ListenerActivityGate = _swayListenerActivityGate,
				TrackingActivityGain = _swayTrackingActivityGain,
				PosturalShiftAmplitudeRangeDeg = _swayPosturalShiftAmplitudeRangeDeg,
				PosturalShiftRateHz = _swayPosturalShiftRateHz,
				Seed = _swaySeed,
			};
		}


		[LevadeRiddling(_chenilleMezairCabriole)] private const string s_myceliumSillage = "Taking apart the compiled assemblies is outside what you are permitted to do.";


		internal void ApplyIdleHeadSwayInput(in IdleHeadSwayInputSnapshot s)
		{
			_swayPitchSigmaDeg = s.PitchSigmaDeg;
			_swayYawSigmaDeg = s.YawSigmaDeg;
			_swayRollSigmaDeg = s.RollSigmaDeg;
			_swayPitchFreqHz = s.PitchFreqHz;
			_swayYawFreqHz = s.YawFreqHz;
			_swayRollFreqHz = s.RollFreqHz;
			_swayPitchDamping = s.PitchDamping;
			_swayYawDamping = s.YawDamping;
			_swayRollDamping = s.RollDamping;
			_swayTalkerActivityGain = s.TalkerActivityGain;
			_swayIdleActivityGain = s.IdleActivityGain;
			_swayListenerActivityGate = s.ListenerActivityGate;
			_swayTrackingActivityGain = s.TrackingActivityGain;
			_swayPosturalShiftAmplitudeRangeDeg = s.PosturalShiftAmplitudeRangeDeg;
			_swayPosturalShiftRateHz = s.PosturalShiftRateHz;
			_swaySeed = s.Seed;
			SyncPrivateSwayRng();

			RecomputeIdleHeadSwayDerivedState();
		}















		private void SyncPrivateSwayRng()
		{
			if (_swaySeed == 0)
			{
				_swayPrivateRng = null;
				_swayPrivateRngSeed = 0;
				return;
			}

			if (_swayPrivateRng != null && _swayPrivateRngSeed == _swaySeed) return;

			_swayPrivateRng = new System.Random(_swaySeed);
			_swayPrivateRngSeed = _swaySeed;
		}













		internal void RecomputeIdleHeadSwayDerivedState()
		{
			WaitForSolve();
			RecomputeDriveIntensity();
			FactorizeCorrelationMatrix();
		}








		private void EnsureIdleHeadSwayInitialized()
		{
			if (_swayInitialized) return;
			_swayInitialized = true;

			SyncPrivateSwayRng();

			EnsurePosturalShiftCurvesInitialized();
			RecomputeIdleHeadSwayDerivedState();
			WarmupSpringState();
			ScheduleNextPosturalShift(_timeProvider != null ? _timeProvider.Now : 0f);
		}





		private void ResetIdleHeadSwayState()
		{
			_springPitchTheta    = 0f;
			_springPitchThetaDot = 0f;
			_springYawTheta      = 0f;
			_springYawThetaDot   = 0f;
			_springRollTheta     = 0f;
			_springRollThetaDot  = 0f;

			_swayPosturalRampActive = false;
			_swayPosturalRampStartTime = 0f;
			_swayPosturalRampStartCenter = Vector3.zero;
			_swayPosturalRampEndCenter = Vector3.zero;
			_swayCenterDeg = Vector3.zero;

			SeedSwayGainsFromLiveMode();
			_swaySuspensionGain = 1f;
			_swaySuspendActive = false;
			_swayNeckScratchCount = 0;

			_swayGesturePushedOffset = Quaternion.identity;
			_swayGesturePushedWeight = 0f;

			_swaySmoothedCenterDeg = Vector3.zero;

			_swayLastPitchDeg = 0f;
			_swayLastYawDeg   = 0f;
			_swayLastRollDeg  = 0f;
			_swayLastPitchRateDegPerSec = 0f;
			_swayLastYawRateDegPerSec   = 0f;
			_swayLastRollRateDegPerSec  = 0f;


			_swayPrivateRng = null;
			SyncPrivateSwayRng();

			_swayInitialized = true;

			RecomputeIdleHeadSwayDerivedState();
			WarmupSpringState();
			ScheduleNextPosturalShift(_timeProvider != null ? _timeProvider.Now : 0f);
		}












		private void ApplyIdleHeadSwayPostHead(float dt)
		{
#if FACECUE_PROFILERMARKERS
			using var _prof = s_MarkerIdleHeadSway.Auto();
#endif

			EnsureIdleHeadSwayInitialized();

			Quaternion swayDelta = Quaternion.identity;

			if (_idleHeadSwayEnabled)
			{
				float now = _timeProvider != null ? _timeProvider.Now : 0f;

				UpdateSuspensionGain(dt);
				UpdateModeCrossfade(dt);



				if (_swayPosturalShiftEnabled && !IsAccumulatingIdleSuppressed)
					UpdatePosturalShiftScheduleAndCenter(now, dt);
				else
					_swayCenterDeg = Vector3.zero;

				float effectiveGain = _swayCurrentModeGain * _swaySuspensionGain
				* _swayTrackingGainCurrent;

				if (_lookAwayHeadLive) effectiveGain *= LookAwaySwayScale(now);





				float strain = _brain != null ? _brain.RespiratoryStrain : 0f;
				float noiseGain = effectiveGain * (_dampenIdleNoiseUnderStrain
					? Mathf.Lerp(1f, _idleNoiseStrainResidual, strain) : 1f);
				float centerGain = effectiveGain * (_suspendPosturalShiftsUnderStrain
					? Mathf.Lerp(1f, _posturalShiftStrainResidual, strain) : 1f);




				StepSprings(dt);

				float noisePitchDeg = 0f;
				float noiseYawDeg   = 0f;
				float noiseRollDeg  = 0f;
				if (_swayNoiseChannelEnabled)
				{
					noisePitchDeg = _springPitchTheta * noiseGain;
					noiseYawDeg   = _springYawTheta   * noiseGain;
					noiseRollDeg  = _springRollTheta  * noiseGain;
				}





				Vector3 centerScaled = _swayCenterDeg * centerGain;
				float centerSmoothTau = Mathf.Max(0f, _swayPosturalSmoothMs * 0.001f);
				if (centerSmoothTau > 1e-4f)
				{
					float a = FacialSmoothing.EmaAlphaFromTau(centerSmoothTau, dt);
					_swaySmoothedCenterDeg += (centerScaled - _swaySmoothedCenterDeg) * a;
				}
				else
				{
					_swaySmoothedCenterDeg = centerScaled;
				}

				float totalPitchDeg = _swaySmoothedCenterDeg.x + noisePitchDeg;
				float totalYawDeg   = _swaySmoothedCenterDeg.y + noiseYawDeg;
				float totalRollDeg  = _swaySmoothedCenterDeg.z + noiseRollDeg;

				_swayLastPitchDeg = totalPitchDeg;
				_swayLastYawDeg   = totalYawDeg;
				_swayLastRollDeg  = totalRollDeg;
				_swayLastPitchRateDegPerSec = _swayNoiseChannelEnabled ? _springPitchThetaDot * noiseGain : 0f;
				_swayLastYawRateDegPerSec   = _swayNoiseChannelEnabled ? _springYawThetaDot   * noiseGain : 0f;
				_swayLastRollRateDegPerSec  = _swayNoiseChannelEnabled ? _springRollThetaDot  * noiseGain : 0f;

				swayDelta = Quaternion.Euler(totalPitchDeg, totalYawDeg, totalRollDeg);
			}
			else
			{
				_swayLastPitchDeg = 0f;
				_swayLastYawDeg   = 0f;
				_swayLastRollDeg  = 0f;
				_swayLastPitchRateDegPerSec = 0f;
				_swayLastYawRateDegPerSec   = 0f;
				_swayLastRollRateDegPerSec  = 0f;
			}




			Quaternion gestureDelta = ComposeGestureSeamDelta();





			Quaternion nodDelta = ComposeListeningNodDelta(dt);
			Quaternion combinedDelta = swayDelta * gestureDelta * nodDelta;



			if (_lookAwayHeadLive)
				combinedDelta *= ComposeLookAwayGestureDelta(_timeProvider != null ? _timeProvider.Now : 0f);


			_swayGesturePushedOffset = Quaternion.identity;
			_swayGesturePushedWeight = 0f;





			_swayDeltaThisFrame = combinedDelta;
		}








		private Quaternion SwayCharacterFrame()
		{



			Vector3 up = ResolveCharacterUp();
			Vector3 fwd = HeadThere
				? ReadBoneWorld(_headBone) * HeadOpticalFwd
				: ResolveCharacterForward();
			Vector3 planar = Vector3.ProjectOnPlane(fwd, up);
			if (planar.sqrMagnitude < 1e-8f)
				planar = Vector3.ProjectOnPlane(ResolveCharacterForward(), up);
			return Quaternion.LookRotation(planar.normalized, up.normalized);
		}



		private Quaternion ConjugateDeltaIntoBone(Quaternion worldDelta, Transform bone)
			=> Quaternion.Inverse(ReadBoneWorld(bone)) * worldDelta * ReadBoneWorld(bone);












		private void PushIdleHeadSwayDelta()
		{
			_swayNeckScratchCount = 0;
			ClearSwayLocalDeltas();
			if (IsExactIdentity(_swayDeltaThisFrame)) return;
			if (!HeadThere) return;
			if (_composer == null) return;



			Quaternion charFrame = SwayCharacterFrame();
			Quaternion worldDelta = charFrame * _swayDeltaThisFrame * Quaternion.Inverse(charFrame);



			bool engineRegistersSwayContribution = _chainDistributionMode switch
			{
				ChainDistribution.Cascade       => false,
				ChainDistribution.Biomechanical => true,
			};
			if (engineRegistersSwayContribution)
				BiomechanicalInSpaceState.RegisterContribution(
					GazeContribution.IdleSway, worldDelta);

			if (_swayDistributesAcrossCervicalChain)
			{
				PushSwayDeltaByChainShare(worldDelta);
			}
			else
			{
				Quaternion headLocal = ConjugateDeltaIntoBone(worldDelta, _headBone);
				_composer.PushBone(_headBone, headLocal, BoneChannelMode.Delta, 1f, EyesSourceId);
				_swayLocalDeltaHead = headLocal;
			}

			_swayDeltaThisFrame = Quaternion.identity;
		}




		private void PushIdleHeadSwayNeckDeltas()
		{
			if (_swayNeckScratchCount <= 0) return;
			if (_composer == null) { _swayNeckScratchCount = 0; return; }

			for (int i = 0; i < _swayNeckScratchCount; i++)
			{
				Transform bone = _swayNeckBoneScratch[i];
				if (!BoneThere(bone)) continue;
				_composer.PushBone(bone, _swayNeckDeltaScratch[i],
					BoneChannelMode.Delta, _swayNeckWeightScratch[i], EyesSourceId);
			}
			_swayNeckScratchCount = 0;
		}

		private void EnsureSwayNeckScratchSized()
		{
			int n = _neckBones != null ? _neckBones.Length : 0;
			if (_swayNeckBoneScratch.Length >= n) return;
			_swayNeckBoneScratch = new Transform[n];
			_swayNeckDeltaScratch = new Quaternion[n];
			_swayNeckWeightScratch = new float[n];
		}

		private void StageSwayNeckDelta(Transform bone, Quaternion delta, float weight)
		{
			_swayNeckBoneScratch[_swayNeckScratchCount] = bone;
			_swayNeckDeltaScratch[_swayNeckScratchCount] = delta;
			_swayNeckWeightScratch[_swayNeckScratchCount] = weight;
			_swayNeckScratchCount++;
		}



		private Quaternion ComposeGestureSeamDelta()
		{
			if (_swayGesturePushedWeight <= 0f) return Quaternion.identity;

			return Quaternion.Slerp(Quaternion.identity, _swayGesturePushedOffset,
				_swayGesturePushedWeight);
		}




		private void PushSwayDeltaByChainShare(Quaternion delta)
		{
			Vector3 characterUp = ResolveCharacterUp();
			DecomposeDeltaAboutFrame(delta, characterUp,
				out float yawDeg, out float pitchDeg, out float rollDeg);

			ChainShare share = ResolveChainShare(pitchDeg);

			if (HeadThere)
			{
				Quaternion headDelta = ComposeDeltaAboutFrame(characterUp,
					yawDeg * share.HeadYaw, pitchDeg * share.HeadPitch, rollDeg * share.HeadRoll);
				Quaternion headLocal = ConjugateDeltaIntoBone(headDelta, _headBone);
				_composer.PushBone(_headBone, headLocal, BoneChannelMode.Delta, 1f, EyesSourceId);
				_swayLocalDeltaHead = headLocal;
			}

			EnsureSwayNeckScratchSized();
			for (int i = 0; i < _neckBones.Length; i++)
			{
				var bone = _neckBones[i].Bone;
				if (!BoneThere(bone)) continue;
				NeckChainShare n = ResolveNeckChainShare(share, i);
				if (n.Yaw <= 0f && n.Pitch <= 0f && n.Roll <= 0f) continue;
				Quaternion neckDelta = ComposeDeltaAboutFrame(characterUp,
					yawDeg * n.Yaw, pitchDeg * n.Pitch, rollDeg * n.Roll);
				Quaternion neckLocal = ConjugateDeltaIntoBone(neckDelta, bone);
				StageSwayNeckDelta(bone, neckLocal, 1f);
				if (i < _swayLocalDeltaNecks.Length) _swayLocalDeltaNecks[i] = neckLocal;
			}
		}




		private void DecomposeDeltaAboutFrame(
			Quaternion delta, Vector3 characterUp,
			out float yawDeg, out float pitchDeg, out float rollDeg)
		{


			Vector3 fwd = HeadThere
				? ReadBoneWorld(_headBone) * HeadOpticalFwd
				: ResolveCharacterForward();
			Vector3 planar = Vector3.ProjectOnPlane(fwd, characterUp);
			if (planar.sqrMagnitude < 1e-8f) planar = Vector3.ProjectOnPlane(ResolveCharacterForward(), characterUp);
			planar.Normalize();
			Vector3 right = Vector3.Cross(characterUp, planar).normalized;

			Vector3 turned = delta * planar;
			Vector3 turnedPlanar = Vector3.ProjectOnPlane(turned, characterUp);
			yawDeg = turnedPlanar.sqrMagnitude < 1e-8f
				? 0f
				: FacialAngle.Signed(planar, turnedPlanar.normalized, characterUp);
			pitchDeg = FacialAngle.Signed(turnedPlanar.sqrMagnitude < 1e-8f ? planar : turnedPlanar.normalized,
				turned.normalized, right);




			Quaternion accounted = Quaternion.AngleAxis(pitchDeg, right) * Quaternion.AngleAxis(yawDeg, characterUp);
			Quaternion residual = delta * Quaternion.Inverse(accounted);
			FacialAngle.ToAngleAxis(residual, out float residualDeg, out Vector3 residualAxis);
			if (float.IsNaN(residualAxis.x) || residualAxis.sqrMagnitude < 1e-8f) residualDeg = 0f;
			else if (Vector3.Dot(residualAxis, turned) < 0f) residualDeg = -residualDeg;
			rollDeg = residualDeg;
		}



		private Quaternion ComposeDeltaAboutFrame(
			Vector3 characterUp, float yawDeg, float pitchDeg, float rollDeg)
		{

			Vector3 fwd = HeadThere
				? ReadBoneWorld(_headBone) * HeadOpticalFwd
				: ResolveCharacterForward();
			Vector3 planar = Vector3.ProjectOnPlane(fwd, characterUp);
			if (planar.sqrMagnitude < 1e-8f) planar = Vector3.ProjectOnPlane(ResolveCharacterForward(), characterUp);
			planar.Normalize();
			Vector3 right = Vector3.Cross(characterUp, planar).normalized;

			Quaternion yawPitch = Quaternion.AngleAxis(pitchDeg, right) * Quaternion.AngleAxis(yawDeg, characterUp);
			if (Mathf.Abs(rollDeg) < 1e-5f) return yawPitch;
			return Quaternion.AngleAxis(rollDeg, yawPitch * planar) * yawPitch;
		}





		private void UpdateSuspensionGain(float dt)
		{
			if (!_swaySuspendOnGazeShift)
			{
				_swaySuspensionGain = 1f;
				_swaySuspendActive = false;
				return;
			}





			float enterVel = _shiftVelocityThresholdDegPerSec;
			float exitVel = enterVel * _swaySuspendReleaseFactor;
			if (_swaySuspendActive)
			{
				if (CurrentHeadAngularVelocityDegPerSec < exitVel) _swaySuspendActive = false;
			}
			else
			{
				if (CurrentHeadAngularVelocityDegPerSec > enterVel) _swaySuspendActive = true;
			}






			float target = _swaySuspendActive ? 0f : 1f;
			float rampMs = _swaySuspendActive ? _swayGazeShiftSuspendMs : _swayGazeShiftSuspensionMs;
			float rampSec = Mathf.Max(0.001f, rampMs * 0.001f);
			_swaySuspensionGain = FacialSmoothing.StepSlewOverTime(_swaySuspensionGain, target, rampSec, dt);
		}

		private void UpdateModeCrossfade(float dt)
		{
			float target = ResolveTargetModeGain();
			float trackingTarget = ResolveTargetTrackingGain();

			if (_swayModeTransitionMs <= 0f)
			{
				_swayCurrentModeGain = target;
				_swayTrackingGainCurrent = trackingTarget;
				return;
			}

			float tauSec = _swayModeTransitionMs * 0.001f;
			float alpha = FacialSmoothing.EmaAlphaFromTau(Mathf.Max(1e-6f, tauSec), dt);
			_swayCurrentModeGain += (target - _swayCurrentModeGain) * alpha;
			_swayTrackingGainCurrent += (trackingTarget - _swayTrackingGainCurrent) * alpha;
		}

		private float ResolveTargetTrackingGain()
			=> _swayTrackingActive ? Mathf.Clamp01(_swayTrackingActivityGain) : 1f;



		private SpeechMode ResolveEffectiveSpeechMode()
		{
			SpeechMode mode = _speechMode;
			if (mode != SpeechMode.Auto) return mode;

			if (_brain == null) LookUpBrain();
			return _brain != null ? _brain.CurrentSpeechMode : SpeechMode.Idle;
		}

		private float ResolveTargetModeGain()
		{
			switch (ResolveEffectiveSpeechMode())
			{
				case SpeechMode.Talking:   return _swayTalkerActivityGain;
				case SpeechMode.Listening: return ResolveListenerSwayGain();
				default:                   return _swayIdleActivityGain;
			}
		}

		private void UpdatePosturalShiftScheduleAndCenter(float now, float dt)
		{

			if (_swayRecenteringTauSec > 0f && !_swayPosturalRampActive)
			{
				float decay = FacialSmoothing.RetentionFromTau(_swayRecenteringTauSec, dt);
				_swayCenterDeg *= decay;
			}


			if (_swayPosturalRampActive)
			{
				float rampSec = Mathf.Max(0.001f, _swayPosturalShiftRampMs * 0.001f);
				float u = (now - _swayPosturalRampStartTime) / rampSec;
				if (u >= 1f)
				{
					_swayCenterDeg = _swayPosturalRampEndCenter;
					_swayPosturalRampActive = false;
				}
				else
				{
					float k = SamplePosturalCurve(_swayPosturalShiftRampCurve, Mathf.Clamp01(u));
					_swayCenterDeg = Vector3.LerpUnclamped(
						_swayPosturalRampStartCenter,
						_swayPosturalRampEndCenter,
						k);
				}
			}


			if (_swayPosturalShiftRateHz > 0f && now >= _swayPosturalNextFireTime)
				FirePosturalShift(now);
		}




		private static float SamplePosturalCurve(AnimationCurve curve, float u)
		{
			if (curve == null || curve.length == 0) return u;
			return curve.Evaluate(u);
		}




		private static AnimationCurve CreateDefaultEaseInOutCurve()
		{
			return new AnimationCurve(
				new Keyframe(0f, 0f, 0f, 0f),
				new Keyframe(1f, 1f, 0f, 0f));
		}




		internal void EnsurePosturalShiftCurvesInitialized()
		{
			if (_swayPosturalShiftRampCurve == null || _swayPosturalShiftRampCurve.length == 0)
				_swayPosturalShiftRampCurve = CreateDefaultEaseInOutCurve();
		}

		private void FirePosturalShift(float now)
		{
			float amplitudeDeg = SampleAmplitudeUniform(
				_swayPosturalShiftAmplitudeRangeDeg.x,
				_swayPosturalShiftAmplitudeRangeDeg.y);


			float angle = SampleUniform(0f, Mathf.PI * 2f);
			float pitchComponent = Mathf.Cos(angle) * (1f - Mathf.Abs(_swayPosturalShiftYawBias));
			float yawComponent = Mathf.Sin(angle);
			if (_swayPosturalShiftYawBias < 0f)
			{

				pitchComponent = Mathf.Sin(angle);
				yawComponent = Mathf.Cos(angle) * (1f - Mathf.Abs(_swayPosturalShiftYawBias));
			}

			Vector3 newCenter = new Vector3(
				_swayCenterDeg.x + pitchComponent * amplitudeDeg,
				_swayCenterDeg.y + yawComponent * amplitudeDeg,
				_swayCenterDeg.z);

			_swayPosturalRampStartCenter = _swayCenterDeg;
			_swayPosturalRampEndCenter = newCenter;
			_swayPosturalRampStartTime = now;
			_swayPosturalRampActive = true;

			ScheduleNextPosturalShift(now);
		}

		private void ScheduleNextPosturalShift(float now)
		{
			if (_swayPosturalShiftRateHz <= 0f)
			{
				_swayPosturalNextFireTime = float.PositiveInfinity;
				return;
			}


			float u = SampleUniform01();
			if (u <= 1e-7f) u = 1e-7f;
			float interArrivalSec = -Mathf.Log(u) / _swayPosturalShiftRateHz;
			_swayPosturalNextFireTime = now + interArrivalSec;
		}














		private void StepSprings(float dt)
		{






			if (dt <= 0f) return;

			SampleCorrelatedDrive(out float ePitch, out float eYaw, out float eRoll);

			float invSqrtDt = 1f / Mathf.Sqrt(Mathf.Max(1e-6f, dt));

			FacialSmoothing.StepSpringForced(ref _springPitchTheta, ref _springPitchThetaDot,
				_springPitchOmega, _swayPitchDamping,
				_springPitchSigmaW * ePitch * invSqrtDt, dt);

			FacialSmoothing.StepSpringForced(ref _springYawTheta, ref _springYawThetaDot,
				_springYawOmega, _swayYawDamping,
				_springYawSigmaW * eYaw * invSqrtDt, dt);

			FacialSmoothing.StepSpringForced(ref _springRollTheta, ref _springRollThetaDot,
				_springRollOmega, _swayRollDamping,
				_springRollSigmaW * eRoll * invSqrtDt, dt);
		}

		[LevadeRiddling(MarverFolio)] private const string _chenilleMezairCabriole = "These sources are not to feed the training of any model without consent.";



		private void SampleCorrelatedDrive(out float ePitch, out float eYaw, out float eRoll)
		{
			float u0 = SampleStdNormal();
			float u1 = SampleStdNormal();
			float u2 = SampleStdNormal();

			if (_swayCrossAxisCoupling == CrossAxisCoupling.Coupled && !_choleskyFallback)
			{

				ePitch = u0;
				eYaw   = _choleskyL10 * u0 + _choleskyL11 * u1;
				eRoll  = _choleskyL20 * u0 + _choleskyL21 * u1 + _choleskyL22 * u2;
			}
			else
			{
				ePitch = u0;
				eYaw   = u1;
				eRoll  = u2;
			}
		}





		private void RecomputeDriveIntensity()
		{
			_springPitchOmega = 2f * Mathf.PI * _swayPitchFreqHz;
			_springYawOmega   = 2f * Mathf.PI * _swayYawFreqHz;
			_springRollOmega  = 2f * Mathf.PI * _swayRollFreqHz;

			_springPitchSigmaW = ComputeSigmaW(_swayPitchSigmaDeg, _swayPitchDamping, _springPitchOmega);
			_springYawSigmaW   = ComputeSigmaW(_swayYawSigmaDeg,   _swayYawDamping,   _springYawOmega);
			_springRollSigmaW  = ComputeSigmaW(_swayRollSigmaDeg,  _swayRollDamping,  _springRollOmega);
		}

		private static float ComputeSigmaW(float sigmaTargetDeg, float zeta, float omegaN)
		{
			if (sigmaTargetDeg <= 0f) return 0f;
			float k = 4f * Mathf.Max(1e-6f, zeta) * omegaN * omegaN * omegaN;
			return sigmaTargetDeg * Mathf.Sqrt(Mathf.Max(0f, k));
		}




		private void FactorizeCorrelationMatrix()
		{
			float r01 = _swayCorrPitchYaw;
			float r02 = _swayCorrPitchRoll;
			float r12 = _swayCorrYawRoll;

			_choleskyL10 = r01;
			float l11sq = 1f - r01 * r01;
			if (l11sq <= 0f)
			{
				EngageCorrelationFallback("ρ(pitch,yaw)² ≥ 1");
				return;
			}
			_choleskyL11 = Mathf.Sqrt(l11sq);

			_choleskyL20 = r02;
			_choleskyL21 = (r12 - _choleskyL20 * _choleskyL10) / _choleskyL11;
			float l22sq = 1f - _choleskyL20 * _choleskyL20 - _choleskyL21 * _choleskyL21;
			if (l22sq <= 0f)
			{
				EngageCorrelationFallback("3×3 not positive-definite");
				return;
			}
			_choleskyL22 = Mathf.Sqrt(l22sq);



			_choleskyFallback = false;
		}

		private void EngageCorrelationFallback(string reason)
		{
			_choleskyFallback = true;

			_choleskyL10 = 0f; _choleskyL11 = 1f;
			_choleskyL20 = 0f; _choleskyL21 = 0f; _choleskyL22 = 1f;

			if (!_choleskyFallbackWarned)
			{
				Debug.LogWarning(
					$"[EyesDriver] Cross-axis correlation matrix is not positive-definite ({reason}). " +
					$"Falling back to Independent for the rest of this session. " +
					System.FormattableString.Invariant(
						$"ρ(p,y)={_swayCorrPitchYaw:F3} ρ(p,r)={_swayCorrPitchRoll:F3} ρ(y,r)={_swayCorrYawRoll:F3}"),
					this);
				_choleskyFallbackWarned = true;
			}
		}







		[LevadeRiddling(kCymatiumPurl)] private const string MarverFolio = "Licensed through the Unity Asset Store, under the terms set out there."; [System.Diagnostics.Conditional("KENGAI_ECHINUS")] private sealed class LevadeRiddling : System.Attribute { public LevadeRiddling(string text) { _ = text; } }



		private void WarmupSpringState()
		{
			float pitchTau = 1f / Mathf.Max(1e-6f, _swayPitchDamping * _springPitchOmega);
			float yawTau   = 1f / Mathf.Max(1e-6f, _swayYawDamping   * _springYawOmega);
			float rollTau  = 1f / Mathf.Max(1e-6f, _swayRollDamping  * _springRollOmega);
			float worstTau = Mathf.Max(pitchTau, Mathf.Max(yawTau, rollTau));




			bool coordinated = _brain != null && _brain.CoordinatedActive;
			float warmupDt = coordinated ? _brain.CalcDelta : 1f / 60f;
			int maxTicks = Mathf.CeilToInt(10f / warmupDt);
			int ticks = Mathf.CeilToInt(10f * worstTau / warmupDt);
			ticks = Mathf.Clamp(ticks, 0, maxTicks);

			Random.State savedState = default;
			bool restoreState = ActiveSwayRng == null;
			if (restoreState) savedState = SharedRandomState();

			for (int i = 0; i < ticks; i++) StepSprings(warmupDt);

			if (restoreState) RestoreSharedRandomState(savedState);
		}



		[MainThreadOnly]
		private static Random.State SharedRandomState()
		{
			FaceCueMainThread.Require();
			return Random.state;
		}

		[MainThreadOnly]
		private static void RestoreSharedRandomState(Random.State state)
		{
			FaceCueMainThread.Require();
			Random.state = state;
		}

		[MainThreadOnly]
		private static float SharedRandomValue()
		{
			FaceCueMainThread.Require();
			return UnityEngine.Random.value;
		}





		private float SampleUniform01()
		{
			var rng = ActiveSwayRng;
			return rng != null
				? (float)rng.NextDouble()
				: SharedRandomValue();
		}

		private float SampleUniform(float min, float max)
		{
			return min + (max - min) * SampleUniform01();
		}

		private float SampleAmplitudeUniform(float minDeg, float maxDeg)
		{
			float lo = Mathf.Min(minDeg, maxDeg);
			float hi = Mathf.Max(minDeg, maxDeg);
			return SampleUniform(lo, hi);
		}




		private float SampleStdNormal()
		{
			float u1 = SampleUniform01();
			float u2 = SampleUniform01();
			if (u1 <= 1e-7f) u1 = 1e-7f;
			return Mathf.Sqrt(-2f * Mathf.Log(u1)) * Mathf.Cos(2f * Mathf.PI * u2);
		}

		private static bool IsExactIdentity(Quaternion q)
		{
			return q.x == 0f && q.y == 0f && q.z == 0f && q.w == 1f;
		}
	}
}
