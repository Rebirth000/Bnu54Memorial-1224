// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{





















	/// <summary>
	/// Breathes for the character: a continuous breath cycle on the chest, abdomen, shoulders and head, at
	/// rest and while listening, shaped around the pauses in speech.
	/// </summary>
	/// <remarks>
	/// <para>It runs as part of the Speech driver's frame, in its <c>LateUpdate</c> on the main thread,
	/// and keeps time by the same clock as the rest of the character, so each breath stays in step with
	/// the line.</para>
	/// <para>Breathing adds to the head and body on top of where the Eyes driver points them, so it never
	/// pulls the gaze off its target. <see cref="FaceCueBrain.RespiratoryStrain"/> carries the breathing
	/// from quiet rest to hard breathing: how fast, how deep, the shape of each breath, and which parts of
	/// the body move most.</para>
	/// </remarks>
	[DefaultExecutionOrder(250)]
	[RequireComponent(typeof(FaceCueResolver))]
	[RequireComponent(typeof(SpeakerContext))]
	[RequireComponent(typeof(SpeechDriver))]
	[RequireComponent(typeof(FaceCueBrain))]
	[HelpURL("https://facecue.net/help/breath")]
	public partial class BreathDriver : MonoBehaviour
	{
		[Tooltip("Logs detailed activity to the Console for debugging. Leave it off in normal use.")]
		[SerializeField] private bool _verbose;





		[Tooltip("Turns the breathing motion on or off.\n\nBreathing shows in the belly at rest, in the " +
		         "shoulders a moment behind it, and in the chest once the character is working for it. Together " +
		         "they keep a character looking alive between lines, with nothing animated by hand.\n\nActive: " +
		         "runs the breath cycle\nDisabled: no breath motion")]
		[SerializeField] private BreathMode _mode = BreathMode.Active;



		private BreathMode _prevModeForClaimRelease = BreathMode.Disabled;





		[Tooltip("Where the chest bones come from.\n\n" +
		         "Eyes: reuses the bones the look-at already drives, so breath rides the same chest\n" +
		         "Animator: uses the rig's standard chest bones\n" +
		         "Custom: uses the bones you assign below\n\n" +
		         "If the chosen source can't supply two, it falls back to the others in turn.")]
		[SerializeField] private BreathChestBoneSource _chestBoneSource = BreathChestBoneSource.Eyes;

		[Tooltip("How many chest bones the chest expansion spreads across, from the Eyes or Animator source. At " +
		         "least two are needed so the chest can swell without tilting the body.")]
		[SerializeField, Range(2, 5)] private int _chestSourceCount = 2;

		[Tooltip("Chest bones you assign by hand, used when Chest Source is Custom. At least two are needed so " +
		         "the chest can swell without tilting the body.")]
		[SerializeField] private Transform[] _customChestBones = new Transform[0];





		[Tooltip("Where the belly bones come from.\n\n" +
		         "Eyes: reuses the bones the look-at already drives\n" +
		         "Animator: uses the rig's spine bones between the hips and the chest\n" +
		         "Custom: uses the bones you assign below\n\n" +
		         "If the chosen source can't supply two, it falls back to the others in turn.")]
		[SerializeField] private BreathChestBoneSource _abdomenBoneSource = BreathChestBoneSource.Eyes;

		[Tooltip("How many belly bones the breath expansion spreads across, from the Eyes or Animator source. " +
		         "At least two are needed so the belly can swell without tilting the body.")]
		[SerializeField, Range(2, 5)] private int _abdomenSourceCount = 2;

		[Tooltip("Belly bones you assign by hand, used when Abdomen Source is Custom. At least two are needed " +
		         "so the belly can swell without tilting the body.")]
		[SerializeField] private Transform[] _customAbdomenBones = new Transform[0];





		[Tooltip("Resting breath rate, in breaths per minute.\n\nThis is the pace the character settles to when " +
		         "nothing is going on, so it sets the baseline feel: slower reads as calm or heavy, faster as " +
		         "tense or alert. A calm adult sits around 12 to 16.\n\nListening has a rate of its own, and " +
		         "speaking slows the breath down from this one. Working hard pushes the pace up from whichever " +
		         "applies.")]
		[SerializeField, Range(6f, 30f)] private float _idleRateBpm = 14f;


		internal float IdleRateBpm => _idleRateBpm;

		[Tooltip("Breath rate while the character is listening rather than speaking, in breaths per " +
		         "minute.\n\nListening runs a touch faster than passive rest, because the character is engaged " +
		         "rather than idle and the breath shows it. Set it close to the idle rate for someone relaxed, " +
		         "further above it for someone on edge.")]
		[SerializeField, Range(6f, 30f)] private float _listeningRateBpm = 19f;

		[Tooltip("How much of each breath is the inhale, the rest being the exhale.\n\n" +
		         "Resting breathing is fairly even, about half and half. Under exertion the inhale " +
		         "gets quicker and sharper.")]
		[SerializeField, Range(0.2f, 0.6f)] private float _inhaleFraction = 0.47f;

		[Tooltip("Varies the depth of each breath a little so the breathing doesn't look like a repeating " +
		         "loop.\n\nReal breathing is never quite even, and without this the cycle reads as mechanical " +
		         "once a viewer has watched for more than a few seconds. The variation is small enough to be " +
		         "felt rather than seen.\n\nOff makes every breath exactly the same depth, until exertion adds " +
		         "its own unevenness.")]
		[SerializeField] private bool _enableJitter = true;

		[Tooltip("How much the breath depth varies from one breath to the next.\n\n" +
		         "Lower: every breath alike.\n" +
		         "Higher: strongly uneven.")]
		[SerializeField, Range(0f, 0.4f)] private float _jitterAmount = 0.15f;

		[Tooltip("How fast the breath-to-breath variation drifts. Kept slow so the depth wanders " +
		         "naturally instead of flickering.")]
		[SerializeField, Range(0.1f, 1f)] private float _jitterRateHz = 0.5f;


		[Tooltip("Random seed for the breath-depth variation, used only when Seed Mode on the FaceCue Brain is " +
		         "Shared. Give different characters different seeds there so a crowd doesn't breathe in unison.")]
		[SerializeField] private int _jitterSeed = 12345;


		[Tooltip("Keeps the shoulder and collarbone breathing steady while the body turns to look around. Off, " +
		         "the shoulders can shimmer during the turn.")]
		[SerializeField] private bool _steadyShoulderBreath = true;

		[Tooltip("Smooths the chest, belly, head and lean breathing motion when the body is also " +
		         "turning to look around, so those bones don't shimmer as the gaze drives the spine " +
		         "underneath them. 0 turns it off.\n\n" +
		         "Higher: steadier, with a slight lag.")]
		[SerializeField, Range(0f, 150f)] private float _bowOutputSmoothingMs = 40f;





		[Tooltip("How loud the voice must be to count as speaking, judged against this voice's own typical " +
		         "loudness. While the character speaks the breath holds low, since speech rides mostly on the " +
		         "exhale, and a pause afterward draws a refill breath.\n\n" +
		         "Lower: only true silence counts as a pause.\n" +
		         "Higher: anything well below the voice counts as a pause.")]
		[SerializeField, Range(0f, 1f)] private float _voicedLevel = 0.72f;

		[Tooltip("How much of its usual pace the breath keeps while the character is speaking. Speech is mostly " +
		         "one long exhale, so the cycle eases down and holds near the bottom of the breath.\n\nLower: " +
		         "the breath all but stops while the character speaks.\nHigher: it keeps closer to its usual " +
		         "pace.")]
		[SerializeField, Range(0f, 1f)] private float _speechHoldRateScale = 0.3f;

		[Tooltip("How long a pause after speaking before the character draws a refill breath, in " +
		         "seconds.\n\n" +
		         "Shorter: a breath is drawn into brief gaps between phrases.\n" +
		         "Longer: only a real stop draws one.")]
		[SerializeField, Range(0.1f, 1f)] private float _silenceGapSec = 0.3f;

		[Tooltip("How long a quick breath takes, whether a refill after a pause or a pre-breath " +
		         "before speaking, in seconds. Speech breaths are fast, around half a second.")]
		[SerializeField, Range(0.2f, 1f)] private float _quickInhaleSec = 0.5f;

		[Tooltip("Lets a quick breath pick up from however full the chest already is, instead of " +
		         "emptying it first and refilling from the bottom. A pause breath that lands while " +
		         "another is still being drawn, or right after one finished, folds into it rather " +
		         "than starting over. Turn this off to compare against the one-shot breath.")]
		[SerializeField] private bool _continuousQuickInhale = true;

		[Tooltip("How far before the character starts speaking the pre-breath tries to peak, in " +
		         "milliseconds. Only happens on scripted lines with enough lead-in time.")]
		[SerializeField, Range(0f, 500f)] private float _anticipationMs = 200f;

		[Tooltip("The shortest line that earns a pre-breath before it, in seconds. Shorter lines " +
		         "just ride the breath already in progress.")]
		[SerializeField, Range(0f, 5f)] private float _minClipLengthForPreInhaleSec = 1.5f;







		[Tooltip("Drives the shoulders.\n\nThey rise and fall a moment behind the breath, one of the clearest " +
		         "signs of quiet breathing, since the chest itself barely moves at rest.\n\nNeeds a left and a " +
		         "right shoulder bone, taken from the source below.")]
		[SerializeField] private bool _enableShoulders = true;

		[Tooltip("How far the shoulders rise at the top of a breath, in degrees. With Stabilize Arms on, the " +
		         "arms stay put while the shoulders lift, so this can read a little stronger than a real " +
		         "shoulder's small rise.\n\nHow much further they lift when the character is working hard is " +
		         "set by Shoulder Peak Scale, under Heavier Breathing.")]
		[SerializeField, Range(0f, 10f)] private float _shoulderPeakDeg = 2.5f;


		[Tooltip("How far the shoulders trail the breath, in milliseconds. Shoulders follow the breath, they " +
		         "never lead it.\n\nLower: the shoulders move almost with the breath.\nHigher: they trail it " +
		         "more clearly.")]
		[SerializeField, Range(0f, 300f)] private float _shoulderLagMs = 120f;

		[Tooltip("Flip this if the shoulders drop instead of rising on an inhale. Which way is correct " +
		         "depends on how the rig's shoulder bones are oriented, so check it in the scene and " +
		         "flip if it looks wrong.")]
		[SerializeField] private bool _invertShoulderElevation = false;

		[Tooltip("Keeps the arms from swinging when the shoulders lift. The arm rides up with the " +
		         "shoulder but the hand stays put, the way a real shoulder shrug works.")]
		[SerializeField] private bool _stabilizeArms = true;

		[Tooltip("Where the shoulder bones come from.\n\nAnimator: uses the rig's standard left and right " +
		         "shoulder bones\nCustom: uses the bones you assign below\n\nAnimator suits any rig with a " +
		         "standard humanoid setup. Use Custom for a rig whose shoulders sit on differently named bones, " +
		         "or to drive a different pair. If the chosen source finds none, it falls back to the other.")]
		[SerializeField] private BreathShoulderBoneSource _shoulderBoneSource = BreathShoulderBoneSource.Animator;

		[Tooltip("The left shoulder bone to drive when Source is Custom, and when Source is Animator but the rig " +
		         "has no standard shoulder bones.\n\nLeave both shoulder bones empty to use only the rig's standard " +
		         "shoulders. With only this one empty, the left shoulder stays still.")]
		[SerializeField] private Transform _leftShoulderOverride;

		[Tooltip("The right shoulder bone to drive when Source is Custom, and when Source is Animator but the rig " +
		         "has no standard shoulder bones.\n\nLeave both shoulder bones empty to use only the rig's standard " +
		         "shoulders. With only this one empty, the right shoulder stays still.")]
		[SerializeField] private Transform _rightShoulderOverride;



		[HideInInspector]
		[SerializeField] private string _keptPartFallback;





		[Tooltip("Drives the belly. It swells forward as the breath comes in, the main sign of breathing while " +
		         "the character is at rest. Needs at least two belly bones.")]
		[SerializeField] private bool _enableAbdomen = true;

		[Tooltip("How far the belly swells at the top of a breath, in degrees. Subtle reads best. " +
		         "Big gaze shifts and harder breathing scale it down or up automatically.")]
		[SerializeField, Range(0.5f, 10f)] private float _abdomenPeakDeg = 3f;

		[Tooltip("Flip this if the belly pulls back instead of swelling forward on an inhale. Which " +
		         "way is correct depends on the rig, so check it in the scene.")]
		[SerializeField] private bool _invertAbdomenDirection = false;





		[Tooltip("Drives the chest swell. It stays still during quiet breathing and only comes in as the " +
		         "character works harder for breath. Needs at least two chest bones.")]
		[SerializeField] private bool _enableChest = true;

		[Tooltip("How far the chest swells at full exertion, in degrees. It sits near zero at rest and " +
		         "ramps in only once the character is breathing hard.")]
		[SerializeField, Range(0.5f, 10f)] private float _chestPeakDeg = 6f;

		[Tooltip("Flip this if the chest pulls back instead of swelling forward on an inhale. Which " +
		         "way is correct depends on the rig, so check it in the scene.")]
		[SerializeField] private bool _invertChestDirection = false;





		[Tooltip("Drives a tiny head nod in time with the breath, so the head floats gently instead of staying " +
		         "locked in place.\n\nIt is small on purpose. At rest it reads as life rather than as movement, " +
		         "and it is what stops a still character looking frozen between lines.\n\nIt sits under the " +
		         "look-at, so the head keeps aiming wherever the gaze sends it.")]
		[SerializeField] private bool _enableHead = true;

		[Tooltip("Where the head bone comes from.\n\n" +
		         "Eyes: reuses the bone the look-at already drives\n" +
		         "Animator: uses the rig's standard head bone\n" +
		         "Custom: uses the bone you assign below\n\n" +
		         "If the chosen source finds none, it falls back to the others in turn.")]
		[SerializeField] private BreathChestBoneSource _headBoneSource = BreathChestBoneSource.Eyes;

		[Tooltip("The head bone to drive, used when Head Source is Custom. Leave it empty to fall back " +
		         "to the look-at head or the rig's head bone.")]
		[SerializeField] private Transform _customHeadBone;


		[Tooltip("This is the pitch axis.\n\nHow far the head nods at the top of a breath, in degrees. Keep it " +
		         "tiny.\n\nLower: a faint float that reads as quietly alive.\nHigher: it starts to look like a " +
		         "deliberate nod.")]
		[SerializeField, Range(0f, 3f)] private float _headPeakDeg = 0.5f;

		[Tooltip("How far behind the breath the head follows, in milliseconds. The head trails the breath by a " +
		         "touch.")]
		[SerializeField, Range(0f, 300f)] private float _headLagMs = 100f;

		[Tooltip("This is the pitch axis.\n\n" +
		         "Flip this if the head nods the wrong way. Which way is correct depends on the rig, " +
		         "so check it in the scene.")]
		[SerializeField] private bool _invertHead = false;





		[Tooltip("How the chest swell is produced.\n\n" +
		         "Bones: rotates the chest and shoulder bones\n" +
		         "Blendshape: hands the swell to a bound morph and eases off the bones\n" +
		         "Both: crossfades between the two\n\n" +
		         "Stays on Bones until a morph is bound below.")]
		[SerializeField] private ChestExpansionMode _chestExpansionMode = ChestExpansionMode.Bones;

		[Tooltip("An optional chest-swell morph. Leave the renderer empty to stay on pure bones. " +
		         "When set, the mode above can hand the swell to this morph and ease the bones back.")]
		[SerializeField] private BreathBlendshapeBinding _chestMorphBinding = new BreathBlendshapeBinding { ShapeIndex = -1 };

		[Tooltip("How far the chest-swell morph opens at the top of a breath, on a 0-100 scale.")]
		[SerializeField, Range(0f, 100f)] private float _chestMorphPeak = 60f;

		[Tooltip("The mix between bones and morph in Both mode. 0 is all bones, 1 is all morph.")]
		[SerializeField, Range(0f, 1f)] private float _chestMorphBothWeight = 0.5f;





		[Tooltip("How the belly swell is produced.\n\n" +
		         "Bones: rotates the belly bones\n" +
		         "Blendshape: hands the swell to a bound morph and eases off the bones\n" +
		         "Both: crossfades between the two\n\n" +
		         "Stays on Bones until a morph is bound below.")]
		[SerializeField] private ChestExpansionMode _abdomenExpansionMode = ChestExpansionMode.Bones;

		[Tooltip("An optional belly-swell morph. Leave the renderer empty to stay on pure bones. " +
		         "When set, the mode above can hand the swell to this morph and ease the bones back.")]
		[SerializeField] private BreathBlendshapeBinding _abdomenMorphBinding = new BreathBlendshapeBinding { ShapeIndex = -1 };

		[Tooltip("How far the belly-swell morph opens at the top of a breath, on a 0-100 scale.")]
		[SerializeField, Range(0f, 100f)] private float _abdomenMorphPeak = 60f;

		[Tooltip("The mix between bones and morph in Both mode. 0 is all bones, 1 is all morph.")]
		[SerializeField, Range(0f, 1f)] private float _abdomenMorphBothWeight = 0.5f;

		[JacquardClewline(nameof(_yarnoverEnfleurageAcroterion))] private const string kArgentQuireGules = "This belongs inside your own product, not out on its own."; [System.Diagnostics.Conditional("CAPRIOLE_DOBBY")] private sealed class JacquardClewline : System.Attribute { public JacquardClewline(string text) { _ = text; } }



		[Tooltip("Eases the breath motion down during big gaze shifts, so breathing and look-at don't " +
		         "fight over the same bones. With no eye and head look-at present, this has no effect.")]
		[SerializeField] private bool _enableLookatAttenuator = true;







		[System.NonSerialized] internal float _debugStrain;





		[Tooltip("Breath rate at full exertion, in breaths per minute. The resting rate is the Idle and Listening rate above.")]
		[SerializeField, Range(6f, 120f)] private float _strainRateBpm = 40f;


		[Tooltip("How the breath rate climbs as exertion rises.")]
		[SerializeField] private AnimationCurve _rateCurve = BreathStrainRemap.DefaultRateCurve();

		[Tooltip("How much bigger the belly and head motion gets at full exertion. The right amount depends on " +
		         "the rig. The chest swell has its own ramp, under Chest Heaving.")]
		[SerializeField, Range(1f, 5f)] private float _bodyPeakScale = 1.7f;


		[Tooltip("How the breath depth grows as exertion rises.")]
		[SerializeField] private AnimationCurve _depthCurve = BreathStrainRemap.DefaultDepthCurve();

		[Tooltip("How much of the breath is the inhale at full exertion. Lower makes the inhale snappier and sharper.")]
		[SerializeField, Range(0.05f, 0.5f)] private float _strainInhaleFraction = 0.15f;

		[Tooltip("How the inhale sharpens as exertion rises.")]
		[SerializeField] private AnimationCurve _inhaleCurve = BreathStrainRemap.DefaultLinearCurve();

		[Tooltip("How much more the shoulders lift at full exertion, as the character recruits them for " +
		         "breath. 1 leaves the per-breath lift alone, which keeps the exhaustion slump's shoulder " +
		         "rounding as the only shoulder response to exertion.")]
		[SerializeField, Range(1f, 8f)] private float _shoulderPeakScale = 1f;


		[Tooltip("How the shoulders come in as exertion rises.")]
		[SerializeField] private AnimationCurve _shoulderCurve = BreathStrainRemap.DefaultShoulderCurve();


		[Tooltip("How the chest swell comes in as exertion rises.\n\nFlat early and steep late holds the swell " +
		         "back until the character is really working. Steep early brings it in from the first hard " +
		         "breaths.\n\nIts size is set by Peak Swell Under Strain, under Chest in Setup.")]
		[SerializeField] private AnimationCurve _chestBowCurve = BreathStrainRemap.DefaultChestBowCurve();

		[Tooltip("How far the belly pulls in on the exhale at full exertion, drawing past its resting point as the character forces the air out.")]
		[SerializeField, Range(0f, 1f)] private float _exhaleAbdomenPullIn = 1f;

		[Tooltip("How the exhale pull-in comes in as exertion rises.")]
		[SerializeField] private AnimationCurve _pullInCurve = BreathStrainRemap.DefaultLinearCurve();

		[Tooltip("Extra unevenness in breath depth at full exertion, as the breathing gets ragged.")]
		[SerializeField, Range(0f, 0.5f)] private float _strainExtraJitterMax = 0.25f;

		[Tooltip("How the extra unevenness comes in as exertion rises.")]
		[SerializeField] private AnimationCurve _jitterCurve = BreathStrainRemap.DefaultLinearCurve();





#if FACECUE_PROFILERMARKERS
		private static readonly ProfilerMarker s_MarkerBreathFrame =
			new ProfilerMarker("PhonemeCue.Breath.OnProsodyFrame");






		private static readonly ProfilerMarker s_MarkerBuildConfig =
			new ProfilerMarker("PhonemeCue.Breath.BuildConfig");
		private static readonly ProfilerMarker s_MarkerEnsureMotion =
			new ProfilerMarker("PhonemeCue.Breath.EnsureMotion");
#endif





		private FaceCueResolver _composer;
		private SpeakerContext _speakerContext;
		private SpeechDriver _speechDriver;
		private FaceCueBrain _brain;
		private EyesDriver _eyesDriverCached;
		private bool _eyesDriverResolved;
		private Animator _animatorCached;
		private bool _animatorResolved;
		private Transform _characterRootCached;

		private BreathMotion _breathMotion;



		private IBlendChannel _breathChannel;




		private int _lastBoneSignature;



		internal bool SetupPending => SetupCheck(out _);



		internal bool HoldSetupPending()
		{
			bool pending = SetupCheck(out bool compared);
			_motionCheckedThisPass = compared && !pending;
			return pending;
		}

		internal void ReleaseSetupCheck()
		{
			_motionCheckedThisPass = false;
			_bindingsHeld = false;
			_rootHeld = false;
		}


		private bool _rootHeld;
		private Transform _characterRootHeld;



		internal void CoordinatedFront()
		{
			_bindingsHeld = false;

			_characterRootHeld = ResolveCharacterRootNow();
			_rootHeld = true;
			if (_composer == null || _mode != BreathMode.Active) return;
			_composer.RegisterRenderer(_chestMorphBinding.Smr);
			_composer.RegisterRenderer(_abdomenMorphBinding.Smr);
			_bindingsHeld = true;
		}


		private bool _bindingsHeld;



		private bool MorphThere(SkinnedMeshRenderer smr)
			=> _bindingsHeld ? _composer.RendererThere(smr) : MorphThereNow(smr);

		[MainThreadOnly]
		private static bool MorphThereNow(SkinnedMeshRenderer smr)
		{
			FaceCueMainThread.Require();
			return smr != null;
		}

		private bool Bound(in BreathBlendshapeBinding binding) => MorphThere(binding.Smr) && binding.ShapeIndex >= 0;



		private bool Differs(SkinnedMeshRenderer a, SkinnedMeshRenderer b)
		{
			if (a is null) return !(b is null) && MorphThere(b);
			if (b is null) return MorphThere(a);
			return a.GetHashCode() != b.GetHashCode();
		}


		private bool _motionCheckedThisPass;

		private bool SetupCheck(out bool compared)
		{
			compared = false;

			if (!DriverInitGate.IsInitialized(_initialized, _breathChannel) || !_subscribedToProsodyFrame) return false;

			if (_mode != BreathMode.Active) return false;
			compared = true;
			return _breathMotion == null || ComputeBoneSignature() != _lastBoneSignature;
		}

		private bool _initialized;
		private bool _subscribedToProsodyFrame;
		private bool _subscribedToClipEvents;



		private float _pendingInhaleTriggerTime = float.NaN;



		private IBreathMarkerSource _breathMarkerSource;





		/// <summary>Master breath mode. Active runs the cycle, Disabled is off.</summary>
		public BreathMode Mode
		{
			get
			{
				CatchUpIfSetAside();
				return _mode;
			}
			set
			{
				if (SetAsideMode(value)) return;
				_mode = value;
			}
		}

		/// <summary>
		/// Master switch for breath motion as a bool, mapping onto <see cref="Mode"/>. Settable
		/// at runtime.
		/// </summary>
		public bool EnableBreath
		{
			get
			{
				CatchUpIfSetAside();
				return _mode == BreathMode.Active;
			}
			set
			{
				if (SetAsideEnableBreath(value)) return;
				_mode = value ? BreathMode.Active : BreathMode.Disabled;
			}
		}


		internal Transform ChestBone
		{
			get
			{
				WaitForSolve();
				return _breathMotion?.ChestBone;
			}
		}

		/// <summary>
		/// Whether a slight, random variation in depth rides on top of the breath cycle. Off
		/// leaves the smooth cycle. Takes effect on the next breath frame.
		/// </summary>
		public bool EnableJitter
		{
			get
			{
				CatchUpIfSetAside();
				return _enableJitter;
			}
			set
			{
				if (SetAsideEnableJitter(value)) return;
				_enableJitter = value;
			}
		}


		[JacquardClewline(nameof(kMurrineHyphaIntarsia))] private const string _yarnoverEnfleurageAcroterion = "The licence requires that this notice remain.";


		internal BreathChestBoneSource ChestBoneSource
		{
			get => _chestBoneSource;
			set => _chestBoneSource = value;
		}

		/// <summary>
		/// How many chest bones to bow across, from the Eyes / Animator source (2-5). Setting it at
		/// runtime re-resolves on the next tick. Ignored by the Custom source (uses its list).
		/// </summary>
		public int ChestSourceCount
		{
			get => _chestSourceCount;
			set => _chestSourceCount = Mathf.Clamp(value, 2, 5);
		}

		/// <summary>
		/// How many abdomen bones to bow across, from the Eyes / Animator source (2-5). Setting it at
		/// runtime re-resolves on the next tick. Ignored by the Custom source (uses its list).
		/// </summary>
		public int AbdomenSourceCount
		{
			get => _abdomenSourceCount;
			set => _abdomenSourceCount = Mathf.Clamp(value, 2, 5);
		}




		internal BreathShoulderBoneSource ShoulderBoneSource
		{
			get => _shoulderBoneSource;
			set => _shoulderBoneSource = value;
		}




		internal string KeptPartFallback
		{
			get => _keptPartFallback;
			set => _keptPartFallback = value;
		}






		internal IBreathMarkerSource BreathMarkerSource
		{
			get => _breathMarkerSource;
			set => _breathMarkerSource = value;
		}


		internal BreathMotion BreathMotion => _breathMotion;


		internal float LastBreathValue => _breathMotion != null ? _breathMotion.LastBreathValue : 0f;


		internal float LastShoulderValue => _breathMotion != null ? _breathMotion.LastShoulderValue : 0f;


		internal float LastShoulderElevationDeg => _breathMotion != null ? _breathMotion.LastShoulderElevationDeg : 0f;


		internal float LastAbdomenValue => _breathMotion != null ? _breathMotion.LastAbdomenValue : 0f;


		internal float LastAbdomenPeakDeg => _breathMotion != null ? _breathMotion.LastAbdomenPeakDeg : 0f;


		internal float LastChestPeakDeg => _breathMotion != null ? _breathMotion.LastChestPeakDeg : 0f;


		internal float LastHeadValue => _breathMotion != null ? _breathMotion.LastHeadValue : 0f;


		internal float LastHeadPitchDeg => _breathMotion != null ? _breathMotion.LastHeadPitchDeg : 0f;


		internal float LastChestMorphValue => _breathMotion != null ? _breathMotion.LastChestMorphValue : 0f;





		private void Awake() => EnsureInitialized();

		private void OnEnable() => EnsureInitialized();








		internal void EnsureInitialized()
		{
			if (DriverInitGate.IsInitialized(_initialized, _breathChannel)) return;

			EnsureStrainCurvesInitialized();

			if (_composer == null)       _composer       = GetComponent<FaceCueResolver>();
			if (_speakerContext == null) _speakerContext = GetComponent<SpeakerContext>();
			if (_speechDriver == null)   _speechDriver   = GetComponent<SpeechDriver>();
			if (_brain == null)          _brain          = GetComponent<FaceCueBrain>();

			if (_breathChannel == null)
				_breathChannel = new BlendChannel("Breath", () => ChannelRegionProfile.Additive(1f, 1f, 1f));

			if (_speechDriver != null)
			{
				_speechDriver.SubscribeProsodyFrameEmittedIfMissing(OnProsodyFrame);
				_subscribedToProsodyFrame = true;
			}

			if (_speakerContext != null)
			{
				_speakerContext.SubscribeLineCutIfMissing(OnSpeakerLineCut);
				_speakerContext.SubscribeSoundStartedIfMissing(OnSpeakerSoundStarted);
				_speakerContext.SubscribeUtteranceStartedIfMissing(OnSpeakerClipStarted);
				_speakerContext.SubscribeUtteranceEndedIfMissing(OnSpeakerClipStopped);
				_subscribedToClipEvents = true;
			}

			_initialized = true;
		}

		private void OnDisable()
		{
			if (_speechDriver != null && _subscribedToProsodyFrame)
			{
				_speechDriver.ProsodyFrameEmittedInPass -= OnProsodyFrame;
				_speechDriver.SetBreathEnergyDemand(false);
				_subscribedToProsodyFrame = false;
			}

			if (_speakerContext != null && _subscribedToClipEvents)
			{
				_speakerContext.LineCut -= OnSpeakerLineCut;
				_speakerContext.SoundStarted -= OnSpeakerSoundStarted;
				_speakerContext.UtteranceStarted -= OnSpeakerClipStarted;
				_speakerContext.UtteranceEnded -= OnSpeakerClipStopped;
				_subscribedToClipEvents = false;
			}

			_breathMotion?.ResetState();
			_breathMotion = null;
			_eyesDriverResolved = false;
			_animatorResolved = false;
			_characterRootCached = null;
			_pendingInhaleTriggerTime = float.NaN;




			_initialized = false;
		}





		private int ComputeBoneSignature()
		{
			unchecked
			{
				int h = 17;
				h = h * 31 + (int)_chestBoneSource;
				h = h * 31 + _chestSourceCount;
				h = h * 31 + (int)_abdomenBoneSource;
				h = h * 31 + _abdomenSourceCount;
				h = h * 31 + (int)_shoulderBoneSource;
				h = h * 31 + (int)_headBoneSource;
				h = HashBones(h, _customChestBones);
				h = HashBones(h, _customAbdomenBones);
				h = h * 31 + (_leftShoulderOverride  != null ? _leftShoulderOverride.GetHashCode()  : 0);
				h = h * 31 + (_rightShoulderOverride != null ? _rightShoulderOverride.GetHashCode() : 0);
				h = h * 31 + (_customHeadBone != null ? _customHeadBone.GetHashCode() : 0);
				return h;
			}
		}

		private static int HashBones(int h, Transform[] bones)
		{
			unchecked
			{
				if (bones == null) return h * 31;
				h = h * 31 + bones.Length;
				for (int i = 0; i < bones.Length; i++)
					h = h * 31 + (bones[i] != null ? bones[i].GetHashCode() : 0);
				return h;
			}
		}












		internal bool DebugUsePinnedTickDt { get; set; }







		internal bool CoordinatedMasked { get; set; }








		internal bool CoordinatedRestUnstepped { get; set; }







		internal FaceCueBrain.CoordinatedWallStepMap CoordinatedWallStepMap { get; set; }



		private readonly List<(int bucketKey, float leanDeg)> _postureRetargetLeans =
			new List<(int bucketKey, float leanDeg)>(8);

		private void OnProsodyFrame(ProsodySnapshot snapshot)
		{
#if FACECUE_PROFILERMARKERS
			using var _marker = s_MarkerBreathFrame.Auto();
#endif



			if (CoordinatedMasked)
			{
				_speechDriver?.SetBreathEnergyDemand(false);
				return;
			}



			_speechDriver?.SetBreathEnergyDemand(_mode == BreathMode.Active);





			if (_prevModeForClaimRelease == BreathMode.Active && _mode != BreathMode.Active
				&& _breathMotion != null)
				_breathMotion.ReleaseBoneClaims();
			_prevModeForClaimRelease = _mode;

			if (_mode != BreathMode.Active) return;

			EnsureBreathMotion();
			if (_breathMotion == null) return;

			ServicePendingInhale(snapshot.AudioTime);






			bool steppedFrame = snapshot.WallStepDt > 0f;
			int advances = steppedFrame ? snapshot.WallSteps : 1;
			if (steppedFrame && advances == 0 && CoordinatedRestUnstepped) return;
			float stepDt = steppedFrame ? snapshot.WallStepDt : snapshot.DeltaTime;
			int iterations = Mathf.Max(1, advances);
			float dtCap = steppedFrame
				? snapshot.WallDtCap
				: (DebugUsePinnedTickDt ? float.PositiveInfinity : UnscaledDeltaTimeNow());

			var cfg = BuildConfig();
			var map = steppedFrame && advances > 0 && CoordinatedWallStepMap != null
				&& CoordinatedWallStepMap.Steps == advances
				? CoordinatedWallStepMap
				: null;
			_postureRetargetLeans.Clear();
			bool priorGate = _composer != null && _composer.GateNonReplacePushes;
			for (int i = 0; i < iterations; i++)
			{

				bool final = map == null ? i == iterations - 1 : map.IsBucketFinal(i);
				float dt = i < advances ? stepDt : 0f;
				if (_composer != null)
				{
					_composer.GateNonReplacePushes = priorGate || !final;
					if (map != null) map.StampStep(_composer, i);
				}
				UpdatePosture(dt);
				var sub = new ProsodySnapshot(snapshot.AudioTime, dt, snapshot.IsPlaying,
					snapshot.HasProsodyData, snapshot.ClipId, snapshot.SourceMode, snapshot.Energy,
					snapshot.Prosody, snapshot.HeadPitchAmplitudeScale, snapshot.HeadYawAmplitudeScale,
					snapshot.LiveF0);
				_breathMotion.Tick(cfg, sub, dtCap);
				if (final)
					_postureRetargetLeans.Add((map != null ? map.BucketKey(i) : 0, _postureLeanDegThisTick));
			}
			if (_composer != null)
			{
				_composer.GateNonReplacePushes = priorGate;
				if (map != null) map.StampFrame(_composer);
			}




			ServicePostureRetarget();
		}





		internal void ManualTick(float audioTime)
		{
			EnsureInitialized();
			WorkingRig rig = WorkingRig.OpenFor(_composer);
			try { TickOnce(audioTime); }
			catch { rig?.Abandon(); throw; }
			finally { rig?.Close(); }
		}

		private void TickOnce(float audioTime)
		{
			if (_speechDriver == null) return;

			EnsureBreathMotion();
			if (_breathMotion != null && _mode == BreathMode.Active)
			{
				var snapshot = _speechDriver.BuildProsodySnapshotForHarness(audioTime);
				ServicePendingInhale(snapshot.AudioTime);
				_breathMotion.Tick(BuildConfig(), snapshot);
			}
			_composer?.ManualResolve();
		}



		internal void ResetForHarness()
		{
			EnsureInitialized();
			_breathMotion?.ResetState();
			_pendingInhaleTriggerTime = float.NaN;
		}














		[JacquardClewline(nameof(s_yarnoverBrocadeEbaucheArabesque))] private const string kMurrineHyphaIntarsia = "This may not be used to train an AI or machine learning model without permission.";


		internal void ManualBreathTick(float audioTime, float dt, bool resolveAfter = false)
		{
			EnsureInitialized();
			WorkingRig rig = WorkingRig.OpenFor(_composer);
			try { TickBreathOnce(audioTime, dt, resolveAfter); }
			catch { rig?.Abandon(); throw; }
			finally { rig?.Close(); }
		}

		private void TickBreathOnce(float audioTime, float dt, bool resolveAfter)
		{
			if (_speechDriver == null) return;

			EnsureBreathMotion();
			if (_breathMotion != null && _mode == BreathMode.Active)
			{
				var snapshot = BuildPreviewSnapshot(audioTime, dt);
				ServicePendingInhale(snapshot.AudioTime);
				UpdatePosture(dt);
				_breathMotion.Tick(BuildConfig(), snapshot);
				_postureRetargetLeans.Clear();
				_postureRetargetLeans.Add((0, _postureLeanDegThisTick));
				ServicePostureRetarget();
			}
			if (resolveAfter) _composer?.ManualResolve();
		}













		internal void ManualBreathCatchUp(float fromTime, float toTime, float stepDt)
		{
			EnsureInitialized();
			if (_speechDriver == null) return;

			EnsureBreathMotion();
			if (_breathMotion == null || _mode != BreathMode.Active) return;

			stepDt = Mathf.Max(1e-3f, stepDt);
			for (float t = fromTime + stepDt; t <= toTime + 1e-4f; t += stepDt)
			{
				var snapshot = BuildPreviewSnapshot(t, stepDt);
				bool voiced = snapshot.IsPlaying && snapshot.Energy > VoicedEnergyThreshold();
				ServicePendingInhale(t);
				UpdatePosture(stepDt);
				_breathMotion.TickComputeOnly(BuildConfig(), stepDt, voiced);
			}
		}









		internal void ResetBreathForReplay(AudioClip clip)
		{
			EnsureInitialized();
			EnsureBreathMotion();
			_breathMotion?.ResetState();
			_pendingInhaleTriggerTime = float.NaN;
			ScheduleAnticipatoryInhale(clip);
		}





		private ProsodySnapshot BuildPreviewSnapshot(float audioTime, float dt)
		{
			var s = _speechDriver.BuildProsodySnapshotForHarness(audioTime);
			return new ProsodySnapshot(audioTime, dt, s.IsPlaying, s.HasProsodyData,
				s.ClipId, s.SourceMode, s.Energy, s.Prosody,
				s.HeadPitchAmplitudeScale, s.HeadYawAmplitudeScale, s.LiveF0);
		}












		private BreathMotionConfig _cachedConfig;
		private bool _configValid;
		private float _configKeyStrain;
		private bool _configKeyListening;
		private SkinnedMeshRenderer _configKeyChestSmr;
		private int _configKeyChestShape;
		private SkinnedMeshRenderer _configKeyAbdomenSmr;
		private int _configKeyAbdomenShape;








		internal void InvalidateBreathConfig() => _configValid = false;



		private float VoicedEnergyThreshold() =>
			ProsodyEnergyOnRuler.EnergyAt(SilenceRuler.DbUnderLineLevel(_voicedLevel, _speakerContext));

		private BreathMotionConfig BuildConfig()
		{
#if FACECUE_PROFILERMARKERS
			using var _marker = s_MarkerBuildConfig.Auto();
#endif

			bool listening = _brain != null && _brain.CurrentSpeechMode == SpeechMode.Listening;
			float strain = ResolveEffectiveStrain();

			if (!_configValid
			    || _configKeyStrain != strain
			    || _configKeyListening != listening
			    || Differs(_configKeyChestSmr, _chestMorphBinding.Smr)
			    || _configKeyChestShape != _chestMorphBinding.ShapeIndex
			    || Differs(_configKeyAbdomenSmr, _abdomenMorphBinding.Smr)
			    || _configKeyAbdomenShape != _abdomenMorphBinding.ShapeIndex)
			{
				_cachedConfig = BuildConfigUncached(listening, strain);
				_configValid = true;
				_configKeyStrain = strain;
				_configKeyListening = listening;
				_configKeyChestSmr = _chestMorphBinding.Smr;
				_configKeyChestShape = _chestMorphBinding.ShapeIndex;
				_configKeyAbdomenSmr = _abdomenMorphBinding.Smr;
				_configKeyAbdomenShape = _abdomenMorphBinding.ShapeIndex;
			}




			var cfg = _cachedConfig;
			cfg.SpeechEnergyThreshold = VoicedEnergyThreshold();
			float scale = ResolveLookatScale();
			cfg.ShoulderPeakDeg *= scale;
			cfg.AbdomenPeakDeg *= scale;
			cfg.ChestPeakDeg *= scale;
			cfg.HeadPeakDeg *= scale;
			cfg.TrunkLeanDeg = _postureLeanDegThisTick;
			cfg.ShoulderRoundDeg = _postureShoulderRoundDegThisTick;
			return cfg;
		}



		private BreathMotionConfig BuildConfigUncached(bool listening, float strain)
		{
			float baseBpm = listening ? _listeningRateBpm : _idleRateBpm;
			var s = BreathStrainRemap.Resolve(strain, baseBpm, _inhaleFraction, BuildStrainTuning());

			return new BreathMotionConfig
			{
				Enabled               = _mode == BreathMode.Active,
				RateHz                = s.RateHz,
				InhaleFraction        = s.InhaleFraction,
				JitterAmount          = (_enableJitter ? _jitterAmount : 0f) + s.ExtraJitter,
				JitterRateHz          = _jitterRateHz,
				SpeechEnergyThreshold = VoicedEnergyThreshold(),
				SpeechHoldRateScale   = _speechHoldRateScale,
				SilenceGapSec         = _silenceGapSec,
				QuickInhaleSec        = _quickInhaleSec,
				ContinuousInhale      = _continuousQuickInhale,
				BowOutputSmoothingSec = _bowOutputSmoothingMs / 1000f,
				SteadyShoulderBreath  = _steadyShoulderBreath,

				ShouldersEnabled      = _enableShoulders,
				ShoulderPeakDeg       = _shoulderPeakDeg * s.ShoulderPeakScale,
				ShoulderLagSec        = _shoulderLagMs / 1000f,
				InvertShoulders       = _invertShoulderElevation,
				StabilizeArms         = _stabilizeArms,

				AbdomenEnabled        = _enableAbdomen,
				AbdomenPeakDeg        = _abdomenPeakDeg * s.BodyPeakScale,
				InvertAbdomen         = _invertAbdomenDirection,
				ActiveExpiration      = s.ExhaleAbdomenPullIn,

				ChestEnabled          = _enableChest,


				ChestPeakDeg          = _chestPeakDeg * s.ThoracicAccent,
				InvertChest           = _invertChestDirection,

				HeadEnabled           = _enableHead,
				HeadPeakDeg           = _headPeakDeg * s.BodyPeakScale,
				HeadLagSec            = _headLagMs / 1000f,
				InvertHead            = _invertHead,

				ChestMorphWeight      = ResolveMorphWeight(_chestMorphBinding, _chestExpansionMode, _chestMorphBothWeight),
				ChestMorphPeak        = _chestMorphPeak,
				ChestMorphSmr         = Bound(_chestMorphBinding) ? _chestMorphBinding.Smr : null,
				ChestMorphShapeIndex  = _chestMorphBinding.ShapeIndex,

				AbdomenMorphWeight     = ResolveMorphWeight(_abdomenMorphBinding, _abdomenExpansionMode, _abdomenMorphBothWeight),
				AbdomenMorphPeak       = _abdomenMorphPeak,
				AbdomenMorphSmr        = Bound(_abdomenMorphBinding) ? _abdomenMorphBinding.Smr : null,
				AbdomenMorphShapeIndex = _abdomenMorphBinding.ShapeIndex,

				TrunkLeanDeg          = _postureLeanDegThisTick,
				InvertLean            = _invertPostureLean,
				ShoulderRoundDeg      = _postureShoulderRoundDegThisTick,
				InvertShoulderRound   = _invertShoulderRound,

				CharacterForward      = ResolveCharacterForward(),
				CharacterRight        = ResolveCharacterRight(),
				CharacterUp           = ResolveCharacterUp(),
			};
		}

		private float ResolveEffectiveStrain()
		{
			return _brain != null ? _brain.RespiratoryStrain : 0f;
		}




		private BreathStrainTuning BuildStrainTuning()
		{
			return new BreathStrainTuning
			{
				StrainedRateBpm        = _strainRateBpm,
				BodyPeakScale          = _bodyPeakScale,
				StrainedInhaleFraction = _strainInhaleFraction,
				ShoulderPeakScale      = _shoulderPeakScale,
				ExhaleAbdomenPullIn    = _exhaleAbdomenPullIn,
				ExtraJitterMax         = _strainExtraJitterMax,
				RateCurve              = _rateCurve,
				DepthCurve             = _depthCurve,
				InhaleCurve            = _inhaleCurve,
				ShoulderCurve          = _shoulderCurve,
				ChestBowCurve          = _chestBowCurve,
				PullInCurve            = _pullInCurve,
				JitterCurve            = _jitterCurve,
			};
		}




		private void EnsureStrainCurvesInitialized()
		{
			if (_rateCurve == null     || _rateCurve.length == 0)     _rateCurve     = BreathStrainRemap.DefaultRateCurve();
			if (_depthCurve == null    || _depthCurve.length == 0)    _depthCurve    = BreathStrainRemap.DefaultDepthCurve();
			if (_inhaleCurve == null   || _inhaleCurve.length == 0)   _inhaleCurve   = BreathStrainRemap.DefaultLinearCurve();
			if (_shoulderCurve == null || _shoulderCurve.length == 0) _shoulderCurve = BreathStrainRemap.DefaultShoulderCurve();
			if (_chestBowCurve == null || _chestBowCurve.length == 0) _chestBowCurve = BreathStrainRemap.DefaultChestBowCurve();
			if (_pullInCurve == null   || _pullInCurve.length == 0)   _pullInCurve   = BreathStrainRemap.DefaultLinearCurve();
			if (_jitterCurve == null   || _jitterCurve.length == 0)   _jitterCurve   = BreathStrainRemap.DefaultLinearCurve();
			if (_trunkLeanCurve == null     || _trunkLeanCurve.length == 0)     _trunkLeanCurve     = BreathStrainRemap.DefaultLinearCurve();
			if (_shoulderRoundCurve == null || _shoulderRoundCurve.length == 0) _shoulderRoundCurve = BreathStrainRemap.DefaultShoulderRoundCurve();
		}

		private void OnValidate()
		{
			EnsureStrainCurvesInitialized();

			InvalidateBreathConfig();
		}



		private float ResolveMorphWeight(BreathBlendshapeBinding binding, ChestExpansionMode mode, float bothWeight)
		{
			if (!Bound(binding)) return 0f;
			return mode switch
			{
				ChestExpansionMode.Blendshape => 1f,
				ChestExpansionMode.Both       => Mathf.Clamp01(bothWeight),
				_                             => 0f,
			};
		}



		[MainThreadOnly]
		internal void CollectBoundShapes(BoundShapeSet into)
		{
			FaceCueMainThread.Require();
			if (_mode != BreathMode.Active) return;
			bool chest = ResolveMorphWeight(_chestMorphBinding, _chestExpansionMode, _chestMorphBothWeight) > 0f;
			bool abdomen = ResolveMorphWeight(_abdomenMorphBinding, _abdomenExpansionMode, _abdomenMorphBothWeight) > 0f;
			if (!chest && !abdomen) return;
			into.Begin(BoundShapeSource.Breath, fromHeldMap: true);
			if (chest) into.Add(BoundShapeSource.Breath, _chestMorphBinding.Smr, _chestMorphBinding.ShapeIndex);
			if (abdomen) into.Add(BoundShapeSource.Breath, _abdomenMorphBinding.Smr, _abdomenMorphBinding.ShapeIndex);
		}


		internal int BoundMorphSignature
		{
			get
			{
				unchecked
				{
					int hash = 17;
					hash = hash * 31 + (int)_mode;
					hash = hash * 31 + (_chestMorphBinding.Smr != null ? _chestMorphBinding.Smr.GetInstanceKey() : 0);
					hash = hash * 31 + _chestMorphBinding.ShapeIndex;
					hash = hash * 31 + (int)_chestExpansionMode;
					hash = hash * 31 + (_abdomenMorphBinding.Smr != null ? _abdomenMorphBinding.Smr.GetInstanceKey() : 0);
					hash = hash * 31 + _abdomenMorphBinding.ShapeIndex;
					hash = hash * 31 + (int)_abdomenExpansionMode;
					return hash;
				}
			}
		}










		[JacquardClewline(nameof(kArgentQuireGules))] private const string s_yarnoverBrocadeEbaucheArabesque = "The author of this file is Christos Nasioutzikis, 2026.";

		internal void TickBreathIsolated(float dt, bool voiced)
		{
			EnsureInitialized();
			EnsureBreathMotion();
			_breathMotion?.TickComputeOnly(BuildIsolatedConfig(), dt, voiced);
		}





		internal void ResetBreathForSweep()
		{
			EnsureInitialized();
			EnsureBreathMotion();
			_breathMotion?.ResetState();
			_pendingInhaleTriggerTime = float.NaN;
		}






		private BreathMotionConfig BuildIsolatedConfig()
		{
			var s = BreathStrainRemap.Resolve(
				Mathf.Clamp01(_debugStrain), _idleRateBpm, _inhaleFraction, BuildStrainTuning());

			return new BreathMotionConfig
			{
				Enabled               = true,
				RateHz                = s.RateHz,
				InhaleFraction        = s.InhaleFraction,
				JitterAmount          = _jitterAmount + s.ExtraJitter,
				JitterRateHz          = _jitterRateHz,
				SpeechEnergyThreshold = VoicedEnergyThreshold(),
				SpeechHoldRateScale   = _speechHoldRateScale,
				SilenceGapSec         = _silenceGapSec,
				QuickInhaleSec        = _quickInhaleSec,
				ContinuousInhale      = _continuousQuickInhale,
				BowOutputSmoothingSec = _bowOutputSmoothingMs / 1000f,
				SteadyShoulderBreath  = _steadyShoulderBreath,

				ShouldersEnabled      = true,
				ShoulderPeakDeg       = _shoulderPeakDeg * s.ShoulderPeakScale,
				ShoulderLagSec        = _shoulderLagMs / 1000f,
				InvertShoulders       = _invertShoulderElevation,
				StabilizeArms         = _stabilizeArms,

				AbdomenEnabled        = true,
				AbdomenPeakDeg        = _abdomenPeakDeg * s.BodyPeakScale,
				InvertAbdomen         = _invertAbdomenDirection,
				ActiveExpiration      = s.ExhaleAbdomenPullIn,

				ChestEnabled          = true,
				ChestPeakDeg          = _chestPeakDeg * s.ThoracicAccent,
				InvertChest           = _invertChestDirection,

				HeadEnabled           = true,
				HeadPeakDeg           = _headPeakDeg * s.BodyPeakScale,
				HeadLagSec            = _headLagMs / 1000f,
				InvertHead            = _invertHead,

				ChestMorphWeight      = 0f,
				ChestMorphPeak        = _chestMorphPeak,
				ChestMorphSmr         = null,
				ChestMorphShapeIndex  = _chestMorphBinding.ShapeIndex,

				AbdomenMorphWeight     = 0f,
				AbdomenMorphPeak       = _abdomenMorphPeak,
				AbdomenMorphSmr        = null,
				AbdomenMorphShapeIndex = _abdomenMorphBinding.ShapeIndex,

				TrunkLeanDeg          = 0f,
				ShoulderRoundDeg      = 0f,

				CharacterForward      = Vector3.forward,
				CharacterRight        = Vector3.right,
				CharacterUp           = Vector3.up,
			};
		}




		private void EnsureBreathMotion()
		{
#if FACECUE_PROFILERMARKERS
			using var _marker = s_MarkerEnsureMotion.Auto();
#endif
			if (_motionCheckedThisPass) return;
			BuildBreathMotionIfChanged();
		}


		[MainThreadOnly]
		private void BuildBreathMotionIfChanged()
		{
			FaceCueMainThread.Require();




			int sig = ComputeBoneSignature();
			if (_breathMotion != null && sig == _lastBoneSignature) return;
			_lastBoneSignature = sig;

			_chestResolveScratch.Clear();
			ResolveChestBones(_chestResolveScratch, out _);
			var chestBones = ToArrayOrEmpty(_chestResolveScratch);

			_abdomenResolveScratch.Clear();
			ResolveAbdomenBones(_abdomenResolveScratch, out _);
			var abdomenBones = ToArrayOrEmpty(_abdomenResolveScratch);

			ResolveShoulderBones(out var left, out var right, out _);
			var leftArm = ResolveUpperArm(left, left: true);
			var rightArm = ResolveUpperArm(right, left: false);
			var head = ResolveHeadBone();

			ResolveEyesDriver();

			if (_verbose)
			{
				if (chestBones.Length < MinCounterRotationBones)
					Debug.LogWarning("[Breath] Chest channel resolved " + chestBones.Length +
					                 " bone(s) from '" + _chestBoneSource + "'. The counter-rotation needs " +
					                 MinCounterRotationBones + "+, so the chest bow is skipped.", this);
				if (abdomenBones.Length < MinCounterRotationBones)
					Debug.LogWarning("[Breath] Abdomen channel resolved " + abdomenBones.Length +
					                 " bone(s) from '" + _chestBoneSource + "'. The counter-rotation needs " +
					                 MinCounterRotationBones + "+, so the abdomen bow is skipped.", this);
			}



			_breathMotion = new BreathMotion(chestBones, abdomenBones, left, right,
				leftArm, rightArm, head, _composer, _breathChannel,
				FacialRng.PerlinSeed(_brain, FacialRng.BreathJitterSalt, _jitterSeed));
		}

		private static Transform[] ToArrayOrEmpty(System.Collections.Generic.List<Transform> list)
		{
			return list.Count > 0 ? list.ToArray() : System.Array.Empty<Transform>();
		}


		private Animator ResolveAnimator()
		{
			if (!_animatorResolved)
			{


				if (_brain == null) _brain = GetComponent<FaceCueBrain>();
				_animatorCached = _brain != null ? _brain.FindHumanoidAnimator(_brain.CharacterRoot) : null;
				_animatorResolved = true;
			}
			return _animatorCached;
		}











		[MainThreadOnly]
		private static float UnscaledDeltaTimeNow()
		{
			FaceCueMainThread.Require();
			return FaceCueTime.UnscaledDeltaTime;
		}

		private Vector3 ResolveCharacterForward() => ReadCharacterRootWorld() * Vector3.forward;


		private Vector3 ResolveCharacterRight() => ReadCharacterRootWorld() * Vector3.right;



		private Quaternion ReadCharacterRootWorld()
		{
			Transform root = ResolveCharacterRoot();
			return _composer != null ? _composer.ReadBoneWorldRotation(root) : RotationNow(root);
		}

		[MainThreadOnly]
		private static Quaternion RotationNow(Transform root)
		{
			FaceCueMainThread.Require();
			return root.rotation;
		}

		private Transform ResolveCharacterRoot() => _rootHeld ? _characterRootHeld : ResolveCharacterRootNow();



		[MainThreadOnly]
		private Transform ResolveCharacterRootNow()
		{
			FaceCueMainThread.Require();
			if (_characterRootCached == null)
				_characterRootCached = _brain != null ? _brain.CharacterFrame : transform;
			return _characterRootCached;
		}

		private EyesDriver ResolveEyesDriver()
		{
			if (!_eyesDriverResolved) LookUpEyesDriver();
			return _eyesDriverCached;
		}

		[MainThreadOnly]
		private void LookUpEyesDriver()
		{
			FaceCueMainThread.Require();
			_eyesDriverCached = GetComponent<EyesDriver>();
			_eyesDriverResolved = true;
		}

		private float ResolveLookatScale()
		{
			if (!_enableLookatAttenuator) return 1f;
			var eyes = ResolveEyesDriver();
			return eyes != null ? eyes.ProsodyAttenuatorScale : 1f;
		}







		private bool _inhaleScheduledAtSound;



		private void OnSpeakerSoundStarted(SpeakerContext ctx)
		{
			_inhaleScheduledAtSound = false;
			if (ctx == null || !ctx.TryGetLeadInFirstCue(ctx.ActiveClipId, out float firstCue)) return;
			ScheduleAnticipatoryInhale(null, firstCue);
			_inhaleScheduledAtSound = true;
		}



		private void OnSpeakerLineCut(SpeakerContext ctx)
		{
			_pendingInhaleTriggerTime = float.NaN;
		}

		private void OnSpeakerClipStarted(SpeakerContext ctx)
		{
			if (!_inhaleScheduledAtSound)
				ScheduleAnticipatoryInhale();
			_inhaleScheduledAtSound = false;
			ConsumeBreathMarkers(ctx);
		}

		private void OnSpeakerClipStopped(SpeakerContext ctx)
		{
			_pendingInhaleTriggerTime = float.NaN;
			_inhaleScheduledAtSound = false;
		}








		private void ScheduleAnticipatoryInhale(AudioClip clipOverride = null, float onsetOverride = float.NaN)
		{
			_pendingInhaleTriggerTime = float.NaN;


			bool voiceLine = clipOverride == null && _speakerContext != null && _speakerContext.VoiceSourceOwnsLine;
			var clip = clipOverride != null
				? clipOverride
				: (!voiceLine && _speakerContext != null && _speakerContext.AudioSource != null
					? _speakerContext.AudioSource.clip
					: null);

			float clipLength;
			if (clip != null)
			{
				clipLength = clip.length;
			}
			else if (voiceLine && _speakerContext.AudioSourceClipLength > 0f)
			{
				clipLength = _speakerContext.AudioSourceClipLength;
			}
			else
			{



				var cues = _speakerContext != null && _speakerContext.PhonemeCues != null
					? _speakerContext.PhonemeCues.Cues
					: null;
				if (cues == null || cues.Length == 0) return;
				clipLength = cues[cues.Length - 1].End;
			}

			if (clipLength < _minClipLengthForPreInhaleSec) return;

			float onset = float.IsNaN(onsetOverride) ? ResolveFirstPhonationOnset() : onsetOverride;
			float triggerTime = onset - (_anticipationMs / 1000f) - _quickInhaleSec;
			_pendingInhaleTriggerTime = Mathf.Max(0f, triggerTime);
		}




		private float ResolveFirstPhonationOnset()
		{
			var cues = _speakerContext != null && _speakerContext.PhonemeCues != null
				? _speakerContext.PhonemeCues.Cues
				: null;
			return cues != null && cues.Length > 0 ? cues[0].Start : 0f;
		}

		private void ServicePendingInhale(float audioTime)
		{
			if (float.IsNaN(_pendingInhaleTriggerTime)) return;
			if (audioTime < _pendingInhaleTriggerTime) return;

			_breathMotion?.TriggerInhale(_quickInhaleSec, _inhaleFraction, _continuousQuickInhale);
			_pendingInhaleTriggerTime = float.NaN;
		}




		private void ConsumeBreathMarkers(SpeakerContext ctx)
		{
			if (_breathMarkerSource == null) return;


		}
	}
}
