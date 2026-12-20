// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.


#pragma warning disable CS8524
using System;
using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Firecrest.Systems.FaceCue
{

















	/// <summary>
	/// FaceCue look-at module. Drives eye, head, neck, and body rotations toward
	/// the brain's resolved look target, with per-zone clamps and smoothing,
	/// procedural idle gaze, blink, and lid follow. <see cref="Mode"/> controls
	/// the whole driver. The brain's gaze-target-tracking permission independently
	/// controls whether the retained target may be tracked.
	/// </summary>
	[RequireComponent(typeof(FaceCueResolver))]
	[RequireComponent(typeof(FaceCueBrain))]
	[HelpURL("https://facecue.net/help/eyes")]
	public partial class EyesDriver : MonoBehaviour
	{


		private const int EyesSourceId = FaceCueResolver.EyesBoneSource;

#if FACECUE_PROFILERMARKERS
		private static readonly ProfilerMarker s_MarkerLateUpdate =
			new ProfilerMarker("FaceCue.Eyes.LateUpdate");
		private static readonly ProfilerMarker s_MarkerComputeLookat =
			new ProfilerMarker("FaceCue.Eyes.ComputeLookat");
		private static readonly ProfilerMarker s_MarkerComputeLookatCascade =
			new ProfilerMarker("FaceCue.Eyes.ComputeLookatCascade");
		private static readonly ProfilerMarker s_MarkerComputeLookatBiomechanical =
			new ProfilerMarker("FaceCue.Eyes.ComputeLookatBiomechanical");
		private static readonly ProfilerMarker s_MarkerApplyBoneRotations =
			new ProfilerMarker("FaceCue.Eyes.ApplyBoneRotations");
		private static readonly ProfilerMarker s_MarkerProsodyAttenuator =
			new ProfilerMarker("FaceCue.Eyes.ProsodyAttenuator");












		private static readonly ProfilerMarker s_MarkerTickSetup =
			new ProfilerMarker("FaceCue.Eyes.Tick.Setup");
		private static readonly ProfilerMarker s_MarkerTickTargeting =
			new ProfilerMarker("FaceCue.Eyes.Tick.Targeting");
		private static readonly ProfilerMarker s_MarkerTickLifecycle =
			new ProfilerMarker("FaceCue.Eyes.Tick.Lifecycle");
		private static readonly ProfilerMarker s_MarkerTickGaze =
			new ProfilerMarker("FaceCue.Eyes.Tick.Gaze");
		private static readonly ProfilerMarker s_MarkerTickPosture =
			new ProfilerMarker("FaceCue.Eyes.Tick.Posture");
		private static readonly ProfilerMarker s_MarkerTickOutput =
			new ProfilerMarker("FaceCue.Eyes.Tick.Output");
#endif


		private const float EngagementPushEpsilon = 0.001f;

		private enum BlinkPhase { Idle, Closing, Hold, Opening }

		/// <summary>
		/// Whole-driver mode. This is separate from the brain's gaze-target-tracking
		/// permission.
		/// </summary>
		public enum LookAtMode
		{
			/// <summary>Enables target tracking and configured idle facial behavior.</summary>
			Active,

			/// <summary>Stops all behavior owned by the eyes driver.</summary>
			Disabled,
		}









		internal enum LookAxis
		{
			PositiveZ, NegativeZ, PositiveX, NegativeX, PositiveY, NegativeY,
		}





		/// <summary>
		/// The two gaze engines, shown in the inspector as Biomechanical and Simple. Both aim the
		/// character at its target, and they differ in how the head, neck and body get there.
		/// </summary>
		public enum ChainDistribution
		{
			/// <summary>Simple in the inspector. Aims the chain of bones straight at the target, the familiar game-character look, at a lower cost.</summary>
			Cascade = 1,
			/// <summary>Biomechanical in the inspector. A simulation of how a head and a pair of eyes actually move, built from the measured physiology: it plans each look against how far the character can comfortably reach.</summary>
			Biomechanical = 2,
		}





		internal enum SmootherMode
		{

			Fixed,

			Adaptive,
		}





		internal enum ZoneMode
		{

			PerZone,

			Uniform,
		}






















		internal enum ShapeMixMode
		{

			Max,

			Sum,

			Replace,
		}


















		internal enum InboundHandoff
		{

			Instant,

			Ramped,

			ReleaseOnly,
		}





		internal const float ShapeWeightCeiling = 100f;














		internal enum GazeShapeRangeSource
		{

			EyeCone,

			Custom,
		}





		internal const float MinGazeShapePitchDeg = 1f;












		internal enum GazeLifecycle
		{

			Quiesced = 0,

			Tracking,

			Dwelling,

			Returning,
		}








		internal enum ClampDecomposition
		{

			Planar,

			PoleStable,
		}

		/// <summary>
		/// Where the eye clamp sources its up axis, the reference the yaw and pitch split
		/// projects against. The aim direction is unaffected, this only reframes the split.
		/// </summary>
		public enum EyeClampUpSource
		{
			/// <summary>The bone's immediate hierarchy parent up. Correct on a direct-parent rig, skews where the parent is a non-anatomical intermediate.</summary>
			HierarchyParent,
			/// <summary>The nearest driven ancestor's up, so an eye hung off a facial bone still splits about the head. Byte-identical to <see cref="HierarchyParent"/> on a contiguous chain.</summary>
			EngineParent,
			/// <summary>The character root's up direction.</summary>
			Character,
			/// <summary>
			/// The up measured on the driven ancestor at setup, carried by that ancestor's live
			/// rotation. Equals <see cref="Character"/> at rest and tracks the ancestor off it.
			/// </summary>
			/// <remarks>
			/// The other three take an up from a frame's own axis convention, which a rolled
			/// skeleton gets wrong. This one substitutes the vector detection measured against the
			/// character, so a rig whose bones are built facing an unusual direction still splits
			/// yaw from pitch about the anatomy rather than about the export convention.
			/// <para>
			/// Degrades to <see cref="EngineParent"/> when the ancestor was never captured or there
			/// is no driven ancestor at all, so the failure path is the behaviour that shipped
			/// before this member existed.
			/// </para>
			/// </remarks>
			Detected,
		}


		internal enum ClampGravityReference
		{

			WorldGravity,

			CharacterRoot,
		}

		/// <summary>
		/// How the eyes carry roll as they aim. <see cref="Character"/> holds them upright to the
		/// parent-carried rest frame's up with no torsion about the line of sight.
		/// <see cref="Bind"/> carries the bone's bind roll so the eyes roll with the head.
		/// </summary>
		/// <remarks>
		/// The member is named for the authoring choice rather than the reference it resolves to.
		/// The roll holds to the bone's parent-carried rest frame, not to a world anchor and not to
		/// the character root: a world reference counter-rolls the eye by the whole base excursion
		/// under base roll, and permanently counter-rolls an authored rest roll even at rest. The
		/// segment label reads "Parent" for that reason.
		/// </remarks>
		public enum EyeTwist
		{
			/// <summary>Eyes held upright to the parent-carried rest frame's up, no torsion about the line of sight.</summary>
			Character,
			/// <summary>Eyes carry the bone's bind roll, rolling with the head.</summary>
			Bind,
		}


















		internal enum EyeUpSource
		{

			Detected,

			Axis,

			Manual,
		}

		/// <summary>
		/// How a bone's optical forward (its aim direction) is specified. <see cref="Detected"/>
		/// uses the precise vector captured at setup, falling back to the snapped axis when none
		/// was captured. <see cref="Axis"/> forces the snapped cardinal axis. <see cref="Manual"/>
		/// uses an author-edited vector.
		/// </summary>
		/// <remarks>Governs the forward alone. The up direction has a setting of its own.</remarks>
		public enum EyeForwardSource
		{
			/// <summary>The precise captured optical forward, or the snapped axis when nothing was captured.</summary>
			Detected,
			/// <summary>The snapped cardinal look axis, ignoring any captured vector.</summary>
			Axis,
			/// <summary>An author-edited forward vector.</summary>
			Manual,
		}

		/// <summary>
		/// The starting shares Auto Setup can give the head, necks and body: where a turn
		/// concentrates along the chain, and how far each bone may go.
		/// </summary>
		/// <remarks>
		/// A preset fills the values in once. Every bone stays editable afterwards.
		/// </remarks>
		public enum ChainDistributionPreset
		{
			/// <summary>Realistic distributed cervical motion, the research-grounded default. The head leads, the necks share the rest, the trunk joins only on large turns. Best for humans and dialogue.</summary>
			Natural,

			/// <summary>Motion concentrated at the head, with the neck and trunk barely moving. Reads as a crisp head-point. Good for birds and creatures, alert NPCs, or snappy stylized turns.</summary>
			HeadHeavy,

			/// <summary>The torso joins the turn for a whole-body reorient. Good for large or heavy creatures, mechs, armored or stiff characters, and dramatic full-body turns.</summary>
			BodyHeavy,
		}









		internal enum EyeConvergenceMode
		{

			Converge,


			Parallel,
		}
















		internal enum CloseTargetReleaseMode
		{

			EyesOnly,

			EntireAim,
		}








		internal enum EyePostResolveStrategy
		{






			None,








			Clamp,










			Reaim,
		}

		/// <summary>
		/// How the eyes are moved: by rotating the eye bones, or with iris-look blendshapes
		/// on a rig that has no eye bones (ARKit or VRM, for example). Setup picks it from
		/// whether eye bones were found, and you can change it.
		/// </summary>
		/// <remarks>
		/// Only one of the two moves the iris, so a rig that has both bones and look
		/// blendshapes never moves it twice.
		/// </remarks>
		public enum EyeGazeMode
		{
			/// <summary>
			/// The eye bones carry the gaze. Any iris-look blendshapes the rig also has are
			/// left alone, while the lids and brows still follow the gaze.
			/// </summary>
			Bone,

			/// <summary>
			/// Iris-look blendshapes carry the gaze, and the eye bones hold their rest pose.
			/// For a rig with no eye bones, or to move a rig that has them by its blendshapes
			/// without unwiring the bones. The two eyes look parallel, since there are no
			/// separate eye positions to converge from.
			/// </summary>
			Blendshape,
		}











		internal enum GazeInOutConvention
		{

			Standard,

			Inverted,
		}






		[Serializable]
		internal struct BodyBoneInfluence
		{

			[Tooltip("The bone this entry drives.")]
			public Transform Bone;









			public Vector3 OpticalFwdLocal;


			public Vector3 OpticalUpLocal;

			[KaonNebariBouffant(nameof(_coursingHachureHairspring))] private const string _argentMews = "Every right in this work is reserved to Christos Nasioutzikis."; [System.Diagnostics.Conditional("BATING_GUNWALE")] private sealed class KaonNebariBouffant : Attribute { public KaonNebariBouffant(string text) { _ = text; } }




			public Quaternion BindRotationLocal;


			public Vector3 BindPositionLocal;



			[KaonNebariBouffant(nameof(kTenneCatersCassiopeia))] private const string _coursingHachureHairspring = "This notice must stay with the code.";




			[KaonNebariBouffant(_metopeEponychiumMainspring)] private const string kTenneCatersCassiopeia = "You hold it under the Unity Asset Store agreement and its published terms.";
			[KaonNebariBouffant(_argentMews)] private const string _metopeEponychiumMainspring = "Do not decompile or recover source from the binaries included here.";
			public Vector3 AuthoredFwdLocal;


			public Vector3 AuthoredUpLocal;


			[Tooltip("This is the yaw axis.\n\nHow far this bone may turn left and right from its rest pose, in " +
			         "degrees. Measured against upright, so it holds even when the character leans or stands at an " +
			         "angle.")]
			[Range(0f, 90f)] public float MaxYawDeg;


			[Tooltip("How far this bone may tip downward from its rest pose, in degrees.\n\n" +
			         "Down and up are separate because a real neck is uneven, it looks " +
			         "up further than it looks down.")]
			[Range(0f, 90f)] public float MaxPitchDownDeg;


			[Tooltip("How far this bone may tip upward from its rest pose, in degrees.\n\n" +
			         "Down and up are separate because a real neck is uneven, it looks " +
			         "up further than it looks down.")]
			[Range(0f, 90f)] public float MaxPitchUpDeg;


			[Tooltip("Whether this bone belongs to the chest or the abdomen.\n\n" +
			         "Breathing uses it to find the belly. Looking around uses it to divide a torso " +
			         "movement between the two regions, because a real torso twists mostly up in the " +
			         "ribs and folds mostly down at the waist.\n\n" +
			         "Set the lower-spine bones to Abdomen and leave the chest and hips on Chest. With " +
			         "no abdomen bone anywhere on the character, the torso shares a movement out on " +
			         "bone size alone.")]
			public bool IsWaistSegment;
		}





		[Tooltip("Prints detailed activity to the Console for troubleshooting. Leave it " +
		         "off in normal use.")]
		[SerializeField] private bool _verbose;




		#pragma warning disable CS0414
		[HideInInspector, SerializeField] private int _eyesVersion;
		#pragma warning restore CS0414

		[Tooltip("Whether the eyes track at all.\n\nActive: the character follows its look target, and the head " +
		         "and body join in as the turn gets wider.\nDisabled: tracking is off. The eyes are left where " +
		         "the animation or another eye-look system puts them.")]
		[SerializeField] private LookAtMode _mode = LookAtMode.Active;


		[Tooltip("How long each bone the gaze is holding waits, after the look lets go of it, before easing " +
		         "back to the animation.\n\nA look can drop out for a moment and come straight back. The wait " +
		         "stops that brief dip from letting go of the bone and taking it back again.\n\nSetting Eyes " +
		         "Mode to Disabled, or turning the component off, skips the wait and lets go at once.")]
		[SerializeField] private float _claimReleaseDebounceSeconds = 0.25f;





		internal float ClaimReleaseDebounceSeconds
		{
			get => _claimReleaseDebounceSeconds;
			set => _claimReleaseDebounceSeconds = Mathf.Max(0f, value);
		}

		[Tooltip("Which model drives the look: how the eyes, head, neck and body turn toward a target and " +
		         "settle there.\n\nBiomechanical: the full model of a person turning to look. It plans the " +
		         "whole move, respects comfort and reach, and eases a tiring hold the way a real head and neck " +
		         "do.\nSimple: the turn passes down the chain one bone at a time, the head taking its share " +
		         "first and the rest flowing on to the neck and body. A sturdy fallback if Biomechanical looks " +
		         "off on an unusual rig.\n\nEach engine shows its own settings below.")]
		[SerializeField] private ChainDistribution _chainDistributionMode = ChainDistribution.Biomechanical;

		[Tooltip("How calmly the character turns its head into a look.\n\n" +
		         "Lower: brisk.\n" +
		         "Higher: the head eases into the turn and reaches a lower top speed, and still lands where it " +
		         "would.\n\n" +
		         "Past the middle the pace is slower than people turn in everyday looking, for a deliberate look. " +
		         "A single look can set its own, from code or from a gaze clip.")]
		[SerializeField, Range(0f, 1f)] private float _paceRelaxation = 0f;

		[Tooltip("Whether Pace Relaxation is applied.\n\nOff skips it entirely, and the head moves exactly as it " +
		         "does with Pace Relaxation at 0.")]
		[SerializeField] private bool _paceRelaxationApplied = true;




		internal const float PaceRelaxationFullBuildUpSec = 0.6f;
		internal const float PaceRelaxationFullSmoothingRatio = 2.35f;
		internal const float PaceRelaxationEverydayLimit = 0.5f;



		internal float EffectivePaceRelaxation
		{
			get
			{
				float pace = _paceRelaxation;
				if (ResolveBrainForSources() != null)
				{
					LookStyle style = _brain.CurrentLookStyle;
					if (style.PaceRelaxation.HasValue) pace = style.PaceRelaxation.Value;
				}
				if (!(pace > 0f)) return 0f;
				return pace < 1f ? pace : 1f;
			}
		}

		internal static float PaceRelaxationBuildUpSec(float pace) => PaceRelaxationFullBuildUpSec * pace;

		internal static float PaceRelaxationSmoothingRatio(float pace) => 1f + (PaceRelaxationFullSmoothingRatio - 1f) * pace;

		[Tooltip("How much of a look the eyes carry, against the head and body.\n\n" +
		         "Lower: the eyes take more and the head holds back, for a sidelong look.\n" +
		         "Higher: the head and body take more, and the character turns to face what it looks at.\n\n" +
		         "The middle is the character's ordinary look, and every look lands on its target. A single look can " +
		         "set its own, from code or from a gaze clip. Biomechanical engine only.")]
		[SerializeField, Range(0f, 1f)] private float _lookBalance = GazeStrainShare.LookBalanceNeutral;

		[Tooltip("What a look with its balance away from the middle does once holding it tires the character.\n\n" +
		         "Body Wins: the look eases back toward the character's ordinary look, so the head comes round on a " +
		         "long sidelong look and eases back from a long full turn.\n" +
		         "Balance Holds: the look keeps its balance however long it lasts.\n\n" +
		         "Biomechanical engine only.")]
		[SerializeField] private LookBalanceTiring _lookBalanceTiring = LookBalanceTiring.BodyWins;

		[Tooltip("Whether Look Balance is applied.\n\nOff skips it entirely, and every look is the character's " +
		         "ordinary look, whatever its balance.")]
		[SerializeField] private bool _lookBalanceApplied = true;


		internal float EffectiveLookBalance
		{
			get
			{
				if (!_lookBalanceApplied) return GazeStrainShare.LookBalanceNeutral;
				float balance = _lookBalance;
				if (ResolveBrainForSources() != null)
				{
					LookStyle style = _brain.CurrentLookStyle;
					if (style.LookBalance.HasValue) balance = style.LookBalance.Value;
				}
				if (float.IsNaN(balance)) return GazeStrainShare.LookBalanceNeutral;
				return balance < 0f ? 0f : (balance > 1f ? 1f : balance);
			}
		}

		internal LookBalanceTiring EffectiveLookBalanceTiring
		{
			get
			{
				if (ResolveBrainForSources() != null)
				{
					LookStyle style = _brain.CurrentLookStyle;
					if (style.WhenItTires.HasValue) return style.WhenItTires.Value;
				}
				return _lookBalanceTiring;
			}
		}


		internal float PaceRelaxationSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _paceRelaxation;
			}
			set
			{
				if (SetAsidePaceRelaxationSetting(value)) return;
				_paceRelaxation = Mathf.Clamp01(value);
			}
		}


		internal float LookBalanceSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _lookBalance;
			}
			set
			{
				if (SetAsideLookBalanceSetting(value)) return;
				_lookBalance = float.IsNaN(value) ? GazeStrainShare.LookBalanceNeutral : Mathf.Clamp01(value);
			}
		}


		internal LookBalanceTiring LookBalanceTiringSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _lookBalanceTiring;
			}
			set
			{
				if (SetAsideLookBalanceTiringSetting(value)) return;
				_lookBalanceTiring = value;
			}
		}


		internal LookSettling SettlingSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _strainShare.Settling;
			}
			set
			{
				if (SetAsideSettlingSetting(value)) return;
				_strainShare.Settling = value;
			}
		}

		[Tooltip("Which way is up for this character, used to work out its left-right " +
		         "and up-down turn limits so they hold no matter how the character is " +
		         "posed.\n\n" +
		         "Leave it empty and the character uses its own upright. Set it only " +
		         "when the character hangs under something that tilts the whole rig, " +
		         "such as a hip bone in a leaning animation, and you want the limits " +
		         "measured against that instead.")]
		[SerializeField] private Transform _characterUpReference;

		[Tooltip("The left eye bone. Required.")]
		[SerializeField] private Transform _leftEyeBone;

		[Tooltip("The right eye bone. Required.")]
		[SerializeField] private Transform _rightEyeBone;




		private Transform _headBone;

		[Tooltip("The neck bones between the head and the body, each with its own turn limits.\n\nList them " +
		         "from the head down: the first entry is the bone just below the head, then its parent, and so " +
		         "on toward the body. The turn flows down the chain in that order.")]
		[SerializeField] private BodyBoneInfluence[] _neckBones = Array.Empty<BodyBoneInfluence>();

		[Tooltip("The spine bones that join in on a turn, set up the same way as the " +
		         "neck bones but easing more slowly so the body trails the head.\n\n" +
		         "List them from the necks down: the first entry is the bone just below " +
		         "the necks, then its parent. Leave it empty if the body should not " +
		         "turn.")]
		[SerializeField] private BodyBoneInfluence[] _bodyBones = Array.Empty<BodyBoneInfluence>();






		[Tooltip("Bones between the head and the lowest neck bone that the Neck Bone Chain does not list.\n\n" +
		         "FaceCue never turns them. Auto Setup records how each one sits, so the gaze can account for them.")]
		[SerializeField] private BodyBoneInfluence[] _neckBonesBetween = Array.Empty<BodyBoneInfluence>();

		[Tooltip("Bones between the neck and the lowest body bone that the Body Bone Chain does not list.\n\n" +
		         "FaceCue never turns them. Auto Setup records how each one sits, so the gaze can account for them.")]
		[SerializeField] private BodyBoneInfluence[] _bodyBonesBetween = Array.Empty<BodyBoneInfluence>();

		[Tooltip("Bones between the head and each eye, such as an eye socket.\n\n" +
		         "FaceCue never turns them. Auto Setup records how each one sits, so the gaze can account for them.")]
		[SerializeField] private BodyBoneInfluence[] _eyeBonesBetween = Array.Empty<BodyBoneInfluence>();



		[SerializeField] private bool _bonesBetweenCaptured;

		[Tooltip("How many bones Auto Setup treats as neck bones, counting down from the head. They fill the " +
		         "Neck Bone Chain, each with starting turn limits.")]
		[SerializeField, Range(0, 6)] private int _autoSetupNeckCount = 2;


		[Tooltip("How many bones Auto Setup treats as the chest, counting on down past the neck bones. They " +
		         "fill the Body Bone Chain with Region set to Chest.")]
		[SerializeField, Range(0, 6)]
		private int _autoSetupChestCount = 2;

		[Tooltip("How many bones Auto Setup treats as the lower back, counting on down past the chest. They " +
		         "fill the Body Bone Chain with Region set to Abdomen, so a torso turn is divided between chest " +
		         "and abdomen.\n\n0 keeps the Body Bone Chain chest-only. Each bone you add carries part of the " +
		         "turn further down the back.")]
		[SerializeField, Range(0, 6)] private int _autoSetupWaistCount = 2;

		[Tooltip("DRAFT. Keeps the chain Auto Setup builds above the character's hips, and the neck to the bones " +
		         "the rig really has as necks.\n\n" +
		         "On, the counts above are the most Auto Setup takes, and it takes fewer where the rig is shorter, so " +
		         "a turn never moves the hips. The counts then show what was built.\n" +
		         "Off, it takes exactly the counts above, for a rig you know is built differently.")]
		[SerializeField] private bool _autoSetupStopAboveHips = true;

		[Tooltip("The whole head-and-neck chain's combined turning range, which Auto Setup shares out between " +
		         "the head and neck bones, in degrees.\n\nThis is the hard physical limit the chain can reach " +
		         "all at once, not a comfort level. The chain's full reach stays the same however many bones " +
		         "the rig carries.\n\nPeople actively turn about 70 to 88 degrees to one side. Settings past 90 " +
		         "go beyond the human range, useful for stylised characters.")]
		[SerializeField, Range(60f, 100f)] private float _autoSetupCervicalYawDeg = 75f;

		[Tooltip("The chain's combined looking-down range, which Auto Setup shares out the same way as Chain " +
		         "Turn Range above, in degrees.\n\nDown gets its own range because a real neck is uneven. " +
		         "Looking down tops out near 50 to 64 degrees, while looking up reaches further. Settings past " +
		         "that band go beyond the human range, useful for stylised characters.")]
		[SerializeField, Range(40f, 75f)] private float _autoSetupCervicalPitchDownDeg = 55f;

		[Tooltip("The chain's combined looking-up range, which Auto Setup shares out the same way as Chain Turn " +
		         "Range above, in degrees.\n\nUp gets its own range because a real neck is uneven. Looking up " +
		         "reaches near 60 to 86 degrees, further than it looks down. Settings past that band go beyond " +
		         "the human range, useful for stylised characters.")]



		[SerializeField, Range(50f, 95f)] private float _autoSetupCervicalPitchUpDeg = 55f;

		[Tooltip("How Auto Setup shares a turn between the head and the neck. The body's own range follows the " +
		         "human spine whichever you pick.\n\nNatural: lifelike motion spread along the whole neck, best " +
		         "for people.\nHead Heavy: most of the turn at the head, a crisp head-point for creatures or alert " +
		         "characters.\nBody Heavy: the neck carries more of the turn, a heavier, steadier head for large " +
		         "or stiff characters.\n\nIt takes effect the next time Auto Setup runs.")]
		[SerializeField] private ChainDistributionPreset _autoSetupChainPreset = ChainDistributionPreset.Natural;



		[Tooltip("Where Auto Setup reads the pose each bone is built in.\n\n" +
		         "Model File: the file the character is imported from, which nothing saved in a scene or a prefab can change.\n" +
		         "Prefab: that prefab's pose, for a character posed on purpose in one of its prefabs.")]
		[SerializeField] private GameObject _restPoseSource;


		private FaceCueBrain _brain;



		[System.NonSerialized] private System.Random _blinkRng;
		[System.NonSerialized] private int _blinkRngVersion;
		[System.NonSerialized] private System.Random _saccadeRng;
		[System.NonSerialized] private int _saccadeRngVersion;

		private System.Random BlinkRng
			=> FacialRng.Resolve(ref _blinkRng, ref _blinkRngVersion, _brain, FacialRng.BlinkSalt);

		private System.Random SaccadeRng
			=> FacialRng.Resolve(ref _saccadeRng, ref _saccadeRngVersion, _brain, FacialRng.SaccadeSalt);

		[System.NonSerialized] private System.Random _leanBackRng;
		[System.NonSerialized] private int _leanBackRngVersion;

		private System.Random LeanBackRng
			=> FacialRng.Resolve(ref _leanBackRng, ref _leanBackRngVersion, _brain, FacialRng.LeanBackSalt);



		internal void BuildRandomStreams()
		{
			_ = BlinkRng;
			_ = SaccadeRng;
			_ = LeanBackRng;
			_ = PupilUnrestRng;
			_ = DriftRng;
			_ = BiomechanicalFixRng;
			_ = BiomechanicalFixTimingRng;
			_ = ListeningNodRng;
			_ = ActiveSwayRng;
		}





		[Tooltip("Which direction counts as \"looking forward\" on the eye bones.\n\n" +
		         "Detect Which Way The Bones Face, in the Auto Setup button's menu, reads it from the " +
		         "rig's current pose, along with the head, neck and body axes. If the pupils " +
		         "point the wrong way while the eyes track, run it again.")]
		[SerializeField] private LookAxis _eyeBoneLookAxis = LookAxis.PositiveZ;

		[Tooltip("Which direction counts as \"looking forward\" on the head bone, the axis " +
		         "pointing out the front of the face. Different rigs build the head bone facing " +
		         "different ways.\n\n" +
		         "Detect Which Way The Bones Face, in the Auto Setup button's menu, reads it from the rig.")]
		[SerializeField] private LookAxis _headBoneLookAxis = LookAxis.PositiveZ;

		[Tooltip("Which direction counts as \"looking forward\" on the neck bones, the " +
		         "axis pointing out the front of the body. All the neck bones share one axis, " +
		         "so a rig that mixes conventions takes the one most of them use.\n\n" +
		         "Detect Which Way The Bones Face, in the Auto Setup button's menu, reads it from the rig.")]
		[SerializeField] private LookAxis _neckBoneLookAxis = LookAxis.PositiveZ;

		[Tooltip("Which direction counts as \"looking forward\" on the body bones, the " +
		         "axis pointing out the front of the body. All the body bones share one axis.\n\n" +
		         "Detect Which Way The Bones Face, in the Auto Setup button's menu, reads it from the rig.")]
		[SerializeField] private LookAxis _bodyBoneLookAxis = LookAxis.PositiveZ;







		[SerializeField] private bool _eyeRollFromWorldUp = true;




		internal EyeTwist EyeTwistMode
		{
			get => _eyeRollFromWorldUp ? EyeTwist.Character : EyeTwist.Bind;
			set => _eyeRollFromWorldUp = value == EyeTwist.Character;
		}













		[SerializeField] private Vector3 _leftEyeOpticalFwdLocal;
		[SerializeField] private Vector3 _rightEyeOpticalFwdLocal;
		[SerializeField] private Vector3 _headOpticalFwdLocal;
		[SerializeField] private Vector3 _neckOpticalFwdLocal;
		[SerializeField] private Vector3 _bodyOpticalFwdLocal;







		[SerializeField] private Vector3 _leftEyeOpticalUpLocal;
		[SerializeField] private Vector3 _rightEyeOpticalUpLocal;
		[SerializeField] private Vector3 _headOpticalUpLocal;
		[SerializeField] private Vector3 _neckOpticalUpLocal;
		[SerializeField] private Vector3 _bodyOpticalUpLocal;














		[SerializeField] private Vector3 _leftEyeAuthoredFwdLocal;
		[SerializeField] private Vector3 _rightEyeAuthoredFwdLocal;
		[SerializeField] private Vector3 _headAuthoredFwdLocal;
		[SerializeField] private Vector3 _neckAuthoredFwdLocal;
		[SerializeField] private Vector3 _bodyAuthoredFwdLocal;




		[SerializeField] private Vector3 _leftEyeAuthoredUpLocal;
		[SerializeField] private Vector3 _rightEyeAuthoredUpLocal;
		[SerializeField] private Vector3 _headAuthoredUpLocal;
		[SerializeField] private Vector3 _neckAuthoredUpLocal;
		[SerializeField] private Vector3 _bodyAuthoredUpLocal;












		[SerializeField] private string _boneFrameFingerprint;









		[SerializeField] private EyeClampUpSource _leftEyeUpSource  = EyeClampUpSource.Detected;
		[SerializeField] private EyeClampUpSource _rightEyeUpSource = EyeClampUpSource.Detected;
		[SerializeField] private EyeClampUpSource _headUpSource     = EyeClampUpSource.Detected;
		[SerializeField] private EyeClampUpSource _neckUpSource     = EyeClampUpSource.Detected;
		[SerializeField] private EyeClampUpSource _bodyUpSource     = EyeClampUpSource.Detected;








		[SerializeField, Range(0f, 1f)] private float _headClampGravityBias = 0.5f;
		[SerializeField, Range(0f, 1f)] private float _neckClampGravityBias = 1f;
		[SerializeField, Range(0f, 1f)] private float _bodyClampGravityBias = 0f;





		[SerializeField] private ClampGravityReference _headClampGravityReference = ClampGravityReference.WorldGravity;
		[SerializeField] private ClampGravityReference _neckClampGravityReference = ClampGravityReference.WorldGravity;
		[SerializeField] private ClampGravityReference _bodyClampGravityReference = ClampGravityReference.WorldGravity;




		[SerializeField] private EyeForwardSource _leftEyeForwardSource  = EyeForwardSource.Detected;
		[SerializeField] private EyeForwardSource _rightEyeForwardSource = EyeForwardSource.Detected;
		[SerializeField] private EyeForwardSource _headForwardSource     = EyeForwardSource.Detected;
		[SerializeField] private EyeForwardSource _neckForwardSource     = EyeForwardSource.Detected;
		[SerializeField] private EyeForwardSource _bodyForwardSource     = EyeForwardSource.Detected;









		[SerializeField] private EyeUpSource _leftEyeOpticalUpSource  = EyeUpSource.Detected;
		[SerializeField] private EyeUpSource _rightEyeOpticalUpSource = EyeUpSource.Detected;
		[SerializeField] private EyeUpSource _headOpticalUpSource     = EyeUpSource.Detected;
		[SerializeField] private EyeUpSource _neckOpticalUpSource     = EyeUpSource.Detected;
		[SerializeField] private EyeUpSource _bodyOpticalUpSource     = EyeUpSource.Detected;


		internal EyeForwardSource LeftEyeForwardSource  { get => _leftEyeForwardSource;  set => _leftEyeForwardSource  = value; }
		internal EyeForwardSource RightEyeForwardSource { get => _rightEyeForwardSource; set => _rightEyeForwardSource = value; }


		internal EyeUpSource LeftEyeOpticalUpSource  { get => _leftEyeOpticalUpSource;  set => _leftEyeOpticalUpSource  = value; }
		internal EyeUpSource RightEyeOpticalUpSource { get => _rightEyeOpticalUpSource; set => _rightEyeOpticalUpSource = value; }


		internal EyeClampUpSource LeftEyeUpSource  { get => _leftEyeUpSource;  set => _leftEyeUpSource  = value; }
		internal EyeClampUpSource RightEyeUpSource { get => _rightEyeUpSource; set => _rightEyeUpSource = value; }
		internal EyeClampUpSource HeadUpSource     { get => _headUpSource;     set => _headUpSource     = value; }
		internal EyeClampUpSource NeckUpSource     { get => _neckUpSource;     set => _neckUpSource     = value; }
		internal EyeClampUpSource BodyUpSource     { get => _bodyUpSource;     set => _bodyUpSource     = value; }
		internal float HeadClampGravityBias { get => _headClampGravityBias; set => _headClampGravityBias = Mathf.Clamp01(value); }
		internal float NeckClampGravityBias { get => _neckClampGravityBias; set => _neckClampGravityBias = Mathf.Clamp01(value); }
		internal float BodyClampGravityBias { get => _bodyClampGravityBias; set => _bodyClampGravityBias = Mathf.Clamp01(value); }





		private Vector3 LeftEyeOpticalFwd  => ResolveSlotForward(_leftEyeForwardSource,  _leftEyeOpticalFwdLocal,  _leftEyeAuthoredFwdLocal,  _eyeBoneLookAxis);
		private Vector3 RightEyeOpticalFwd => ResolveSlotForward(_rightEyeForwardSource, _rightEyeOpticalFwdLocal, _rightEyeAuthoredFwdLocal, _eyeBoneLookAxis);
		private Vector3 HeadOpticalFwd     => ResolveSlotForward(_headForwardSource,     _headOpticalFwdLocal,     _headAuthoredFwdLocal,     _headBoneLookAxis);
		private Vector3 NeckOpticalFwd     => ResolveSlotForward(_neckForwardSource,     _neckOpticalFwdLocal,     _neckAuthoredFwdLocal,     _neckBoneLookAxis);
		private Vector3 BodyOpticalFwd     => ResolveSlotForward(_bodyForwardSource,     _bodyOpticalFwdLocal,     _bodyAuthoredFwdLocal,     _bodyBoneLookAxis);





		private Vector3 LeftEyeOpticalUp  => ResolveSlotUp(_leftEyeOpticalUpSource,  _leftEyeOpticalUpLocal,  _leftEyeAuthoredUpLocal,  LeftEyeOpticalFwd);
		private Vector3 RightEyeOpticalUp => ResolveSlotUp(_rightEyeOpticalUpSource, _rightEyeOpticalUpLocal, _rightEyeAuthoredUpLocal, RightEyeOpticalFwd);
		private Vector3 HeadOpticalUp     => ResolveSlotUp(_headOpticalUpSource,     _headOpticalUpLocal,     _headAuthoredUpLocal,     HeadOpticalFwd);
		private Vector3 NeckOpticalUp     => ResolveSlotUp(_neckOpticalUpSource,     _neckOpticalUpLocal,     _neckAuthoredUpLocal,     NeckOpticalFwd);
		private Vector3 BodyOpticalUp     => ResolveSlotUp(_bodyOpticalUpSource,     _bodyOpticalUpLocal,     _bodyAuthoredUpLocal,     BodyOpticalFwd);




		private OpticalFrame LeftEyeOpticalFrame  => OpticalFrameOf(LeftEyeOpticalFwd,  LeftEyeOpticalUp);
		private OpticalFrame RightEyeOpticalFrame => OpticalFrameOf(RightEyeOpticalFwd, RightEyeOpticalUp);
		private OpticalFrame HeadOpticalFrame     => OpticalFrameOf(HeadOpticalFwd,     HeadOpticalUp);
		private OpticalFrame NeckOpticalFrame     => OpticalFrameOf(NeckOpticalFwd,     NeckOpticalUp);
		private OpticalFrame BodyOpticalFrame     => OpticalFrameOf(BodyOpticalFwd,     BodyOpticalUp);









		private OpticalFrame OpticalFrameOf(Vector3 resolvedFwd, Vector3 resolvedUp)
			=> new OpticalFrame(resolvedFwd, resolvedUp);







		private static Vector3 StoredBoxFor(EyeForwardSource source, Vector3 measured, Vector3 authored)
			=> source == EyeForwardSource.Manual ? authored : measured;

		private static Vector3 StoredBoxFor(EyeUpSource source, Vector3 measured, Vector3 authored)
			=> source == EyeUpSource.Manual ? authored : measured;




		private static Vector3 ResolveSlotForward(EyeForwardSource source,
			Vector3 measured, Vector3 authored, LookAxis fallbackAxis)
			=> ResolveForward(source, StoredBoxFor(source, measured, authored), fallbackAxis);

		private static Vector3 ResolveSlotUp(EyeUpSource source,
			Vector3 measured, Vector3 authored, Vector3 resolvedFwd)
			=> ResolveUp(source, StoredBoxFor(source, measured, authored), resolvedFwd);




		private static Vector3 ResolveForward(EyeForwardSource source, Vector3 sourceVector, LookAxis fallbackAxis)
		{
			return source == EyeForwardSource.Axis
				? EyesGazeMath.AxisToLocalVector(fallbackAxis)
				: EyesGazeMath.ResolveOpticalFwd(sourceVector, fallbackAxis);
		}




		private static Vector3 ResolveUp(EyeUpSource source, Vector3 sourceVector, Vector3 resolvedFwd)
		{
			return source == EyeUpSource.Axis
				? EyesGazeMath.CanonicalLocalUp(resolvedFwd)
				: EyesGazeMath.ResolveOpticalUp(sourceVector, resolvedFwd);
		}









		internal enum BoneFrameRung
		{

			Own,

			Group,

			Axis,
		}

















		private static void ResolveGroupFrame(BodyBoneInfluence[] list, int index,
			EyeForwardSource fwdSource, EyeUpSource upSource,
			Vector3 groupMeasuredFwd, Vector3 groupAuthoredFwd,
			Vector3 groupMeasuredUp, Vector3 groupAuthoredUp,
			LookAxis fallbackAxis,
			out Vector3 fwd, out Vector3 up, out BoneFrameRung rung)
		{
			Vector3 groupFwd = StoredBoxFor(fwdSource, groupMeasuredFwd, groupAuthoredFwd);
			Vector3 groupUp = StoredBoxFor(upSource, groupMeasuredUp, groupAuthoredUp);

			bool inRange = list != null && (uint)index < (uint)list.Length;
			Vector3 entryFwd = inRange
				? StoredBoxFor(fwdSource, list[index].OpticalFwdLocal, list[index].AuthoredFwdLocal)
				: Vector3.zero;
			Vector3 entryUp = inRange
				? StoredBoxFor(upSource, list[index].OpticalUpLocal, list[index].AuthoredUpLocal)
				: Vector3.zero;

			bool takesEntry = entryFwd.sqrMagnitude > 1e-8f;

			Vector3 fwdSourceVector = takesEntry ? entryFwd : groupFwd;
			Vector3 upSourceVector = takesEntry ? entryUp : groupUp;

			fwd = ResolveForward(fwdSource, fwdSourceVector, fallbackAxis);
			up = ResolveUp(upSource, upSourceVector, fwd);
			rung = RungOf(fwdSource, fwdSourceVector, takesEntry);
		}




		private static BoneFrameRung RungOf(EyeForwardSource fwdSource, Vector3 sourceVector, bool takesEntry)
		{
			if (fwdSource == EyeForwardSource.Axis || sourceVector.sqrMagnitude <= 1e-8f)
				return BoneFrameRung.Axis;

			return takesEntry ? BoneFrameRung.Own : BoneFrameRung.Group;
		}


		internal static BoneFrameRung SlotFrameRung(EyeForwardSource fwdSource, Vector3 storedFwd)
			=> RungOf(fwdSource, storedFwd, takesEntry: true);

		internal void NeckOpticalFrameAt(int index, out Vector3 fwd, out Vector3 up)
			=> NeckOpticalFrameAt(index, out fwd, out up, out _);

		internal void NeckOpticalFrameAt(int index, out Vector3 fwd, out Vector3 up, out BoneFrameRung rung)
			=> ResolveGroupFrame(_neckBones, index, _neckForwardSource, _neckOpticalUpSource,
				_neckOpticalFwdLocal, _neckAuthoredFwdLocal,
				_neckOpticalUpLocal, _neckAuthoredUpLocal,
				_neckBoneLookAxis, out fwd, out up, out rung);

		internal void BodyOpticalFrameAt(int index, out Vector3 fwd, out Vector3 up)
			=> BodyOpticalFrameAt(index, out fwd, out up, out _);

		internal void BodyOpticalFrameAt(int index, out Vector3 fwd, out Vector3 up, out BoneFrameRung rung)
			=> ResolveGroupFrame(_bodyBones, index, _bodyForwardSource, _bodyOpticalUpSource,
				_bodyOpticalFwdLocal, _bodyAuthoredFwdLocal,
				_bodyOpticalUpLocal, _bodyAuthoredUpLocal,
				_bodyBoneLookAxis, out fwd, out up, out rung);




		private OpticalFrame NeckOpticalFrameAt(int index)
		{
			NeckOpticalFrameAt(index, out Vector3 fwd, out Vector3 up, out _);
			return OpticalFrameOf(fwd, up);
		}

		private OpticalFrame BodyOpticalFrameAt(int index)
		{
			BodyOpticalFrameAt(index, out Vector3 fwd, out Vector3 up, out _);
			return OpticalFrameOf(fwd, up);
		}

		[Tooltip("How the two eyes aim relative to each other. It shows up close, where real eyes turn inward to " +
		         "hold a near target, so it matters most for anything within arm's reach.\n\n" +
		         "Converge: each eye points at the target on its own, so they cross slightly on something close, " +
		         "the way real eyes do.\n" +
		         "Parallel: both eyes turn together as one, never crossing. A polished, stylised look, and the " +
		         "safe choice if a rig's eyes were built to move as a pair.")]
		[SerializeField] private EyeConvergenceMode _eyeConvergenceMode = EyeConvergenceMode.Converge;

		[Tooltip("How quickly the eyes commit to looking.\n\n" +
		         "Their share of the look builds up over this time when tracking " +
		         "starts. When the eyes are switched off entirely, the Simple engine " +
		         "also fades them out at this pace.")]
		[SerializeField, Range(10f, 1000f)] private float _eyeSmoothingMs = 80f;

		[Tooltip("This is the yaw axis.\n\n" +
		         "How far the eyes may turn left and right before the head has to take over. A real eye can be " +
		         "aimed about 30 degrees to the side on purpose, and can be pushed to about 50 before it runs out " +
		         "of room.")]
		[SerializeField, Range(0f, 60f)]
		private float _eyeCommandYawDeg = 30f;

		[Tooltip("How far the eyes may look down before the head has to take over, in " +
		         "degrees.\n\n" +
		         "People tolerate looking down well past where looking up starts to " +
		         "wear, so the vertical range is a pair rather than one number.")]
		[SerializeField, Range(0f, 45f)]
		private float _eyeCommandPitchDownDeg = DefaultEyeCommandPitchDownDeg;

		[Tooltip("How far the eyes may look up before the head has to take over, in " +
		         "degrees.\n\n" +
		         "Noticeably tighter than the downward range, raised eyes tire quickly. " +
		         "Upward looks therefore turn into head movement sooner than downward " +
		         "ones, which is what makes looking down read roomier.")]
		[SerializeField, Range(0f, 45f)] private float _eyeCommandPitchUpDeg = DefaultEyeCommandPitchUpDeg;







		internal const float DefaultEyeCommandPitchDownDeg = 25f;







		internal const float DefaultEyeCommandPitchUpDeg = 18f;










		private const float EyeStopRatio = 1.5f;


		[Tooltip("How much room, at the least, the eyes keep past Cone Limits: Command before they reach their " +
		         "absolute limit. Deliberate looking stops at the command range, so only motion the eyes did " +
		         "not choose reaches out here, such as the head being knocked. Used while Limit is Derived.")]
		[SerializeField, Range(0f, 20f)]
		private float _eyeStopMarginDeg = 20f;

		private float DeriveEyeStopDeg(float commandDeg)
			=> Mathf.Max(commandDeg * EyeStopRatio, commandDeg + _eyeStopMarginDeg);
















		internal enum EyeLimitAuthoring
		{

			Derived = 0,


			Authored = 1,
		}


		[Tooltip("Where the eyes' comfortable range comes from, the range they settle into for rests and long " +
		         "holds.\n\nDerived: worked out from Cone Limits: Command above, well inside it.\nAuthored: the " +
		         "three Comfort values below are used as typed.")]
		[SerializeField]
		private EyeLimitAuthoring _eyeComfortAuthoring = EyeLimitAuthoring.Derived;

		[Tooltip("This is the yaw axis.\n\n" +
		         "How far to either side the eyes sit during a sustained hold or a " +
		         "rest. A tighter inner band of the range above: holding " +
		         "the eyes near their voluntary maximum wears quickly, so rests and " +
		         "long holds settle here instead. Read while the comfort band is " +
		         "Authored.")]
		[SerializeField, Range(0f, 60f)]
		private float _eyeComfortYawDeg = -1f;

		[Tooltip("How far down the eyes sit during a sustained hold or a rest, in " +
		         "degrees. Read while the comfort band is Authored.")]
		[SerializeField, Range(0f, 45f)]
		private float _eyeComfortPitchDownDeg = -1f;

		[Tooltip("How far up the eyes sit during a sustained hold or a rest, in " +
		         "degrees. Read while the comfort band is Authored.")]
		[SerializeField, Range(0f, 45f)]
		private float _eyeComfortPitchUpDeg = -1f;


		[Tooltip("Where the eye's absolute limit comes from.\n\nDerived: worked out from Cone Limits: Command " +
		         "below, with Margin setting the least room past it.\nAuthored: the three Max values below are " +
		         "used as typed.")]
		[SerializeField]
		private EyeLimitAuthoring _eyeAllowanceAuthoring = EyeLimitAuthoring.Derived;

		[Tooltip("This is the yaw axis.\n\n" +
		         "The eye's absolute sideways limit, past which no " +
		         "displacement may carry it. Only involuntary motion reaches out " +
		         "here, the steadying reflex on a moving body or a head displaced " +
		         "from outside. Deliberate looking stops at the command cone. Read " +
		         "while the limit is Authored.")]
		[SerializeField, Range(0f, 90f)]
		private float _eyeAllowanceYawDeg = -1f;

		[Tooltip("The eye's absolute downward limit. Read while the " +
		         "limit is Authored.")]
		[SerializeField, Range(0f, 70f)]
		private float _eyeAllowancePitchDownDeg = -1f;

		[Tooltip("The eye's absolute upward limit. Read while the " +
		         "limit is Authored.")]
		[SerializeField, Range(0f, 70f)]
		private float _eyeAllowancePitchUpDeg = -1f;





		private float ResolveEyeComfortDeg(float authoredDeg, float commandDeg)
			=> _eyeComfortAuthoring == EyeLimitAuthoring.Derived || authoredDeg < 0f
				? 0.5f * commandDeg
				: Mathf.Min(authoredDeg, commandDeg);

		private float ResolveEyeAllowanceDeg(float authoredDeg, float commandDeg)
			=> _eyeAllowanceAuthoring == EyeLimitAuthoring.Derived || authoredDeg < 0f
				? DeriveEyeStopDeg(commandDeg)
				: Mathf.Max(authoredDeg, commandDeg);


		internal float EyeComfortYawDeg
			=> ResolveEyeComfortDeg(_eyeComfortYawDeg, EffectiveEyeCommandYawDeg);


		internal float EyeComfortPitchDownDeg
			=> ResolveEyeComfortDeg(_eyeComfortPitchDownDeg, EffectiveEyeCommandPitchDownDeg);


		internal float EyeComfortPitchUpDeg
			=> ResolveEyeComfortDeg(_eyeComfortPitchUpDeg, EffectiveEyeCommandPitchUpDeg);



		[Tooltip("The shape of the corners of every range on this character.\n\n" +
		         "Rounded: a diagonal look cannot reach further from rest than a straight one.\n" +
		         "Square: each pair of limits is treated separately, so a corner can sit past both of them.\n\n" +
		         "The one switch covers the eyes, the head, the necks, the body and the head's comfort region, " +
		         "so the whole chain agrees on one shape.")]
		[SerializeField] private bool _roundedRotationLimits = true;

		[Tooltip("How close a target may get before the eyes stop aiming straight at it, in metres.\n\nA target " +
		         "right against the face would cross the eyes and make them flicker. Inside this distance the " +
		         "character still has the target, it just stops chasing it, and whatever else you have switched " +
		         "on carries the look instead.")]
		[SerializeField, Range(0f, 2f)] private float _minTargetDistance = 0.07f;

		[Tooltip("What the head and neck do once a target comes closer than the distance above. The eyes ease off " +
		         "either way.\n\n" +
		         "Eyes Only: the head stays turned toward whoever stepped in close, and only the eyes let go. " +
		         "Reads as keeping your face toward someone who has moved into your space.\n" +
		         "Entire Aim: the character lets go of the whole look and comes back to rest, the same unhurried " +
		         "way it does when a target goes away. It waits out the usual pause first, so someone drifting in " +
		         "and back out is picked up again without a twitch.\n\n" +
		         "No effect on the Simple engine, which already releases the whole look for a close target.")]
		[SerializeField]
		private CloseTargetReleaseMode _closeTargetReleaseMode = CloseTargetReleaseMode.EyesOnly;





		[Tooltip("How quickly the head commits to a look.\n\n" +
		         "The head's share builds up over this time when tracking starts. Set " +
		         "higher than the eyes so the eyes commit first and the head follows a " +
		         "moment later, the way real looking works. When the eyes are switched " +
		         "off entirely, the Simple engine also fades the head out at this pace.")]
		[SerializeField, Range(10f, 1000f)] private float _headSmoothingMs = 200f;


		[Tooltip("This is the yaw axis.\n\nHow far the head bone may turn left and right from facing front. " +
		         "Across the whole neck, people actively turn about 70 to 88 degrees to one side.")]
		[SerializeField, Range(0f, 90f)] private float _headMaxYawDeg = 70f;

		[Tooltip("How far the head may tip downward from facing front. " +
		         "A real neck looks down less than it looks up, topping out near " +
		         "50 to 64 degrees for the whole chain.")]
		[SerializeField, Range(0f, 75f)] private float _headMaxPitchDownDeg = 55f;

		[Tooltip("How far the head may tip upward from facing front. " +
		         "A real neck looks up further than it looks down, reaching near " +
		         "60 to 86 degrees for the whole chain.")]
		[SerializeField, Range(0f, 95f)] private float _headMaxPitchUpDeg = 55f;





		[Tooltip("How quickly the neck commits to a turn.\n\n" +
		         "Its share builds up over this time when tracking starts. Set between " +
		         "the head and the body so the neck joins after the head and before the " +
		         "body. Shared across every neck bone.")]
		[SerializeField, Range(10f, 1200f)] private float _neckSmoothingMs = 300f;





		[Tooltip("How quickly the body commits to a turn.\n\n" +
		         "Its share builds up over this time when tracking starts. Set higher " +
		         "than the head so the body trails behind it. Shared across every body " +
		         "bone.")]
		[SerializeField, Range(10f, 1500f)] private float _bodySmoothingMs = 400f;









		[Tooltip("Smooths the final motion and caps how fast it can move, so the look " +
		         "reads clean instead of stepping or snapping.\n\n" +
		         "Leave it on. Off is a diagnostic that shows the raw motion straight " +
		         "from the engine, with no smoothing or speed limit, which can look " +
		         "jittery.")]
		[SerializeField] private bool _outputConditioningEnabled = true;

		[Tooltip("Whether the Simple engine smooths each part by its own amount or all " +
		         "of them by one.\n\n" +
		         "Per-Zone: the eyes, head, neck, and body each use their own smoothing.\n" +
		         "Uniform: one smoothing value covers all four.")]
		[SerializeField] private ZoneMode _cascadeZoneMode = ZoneMode.PerZone;
		[Tooltip("The single smoothing amount the Simple engine uses for the eyes, " +
		         "head, neck, and body when set to Uniform.")]
		[SerializeField, Range(10f, 1500f)] private float _cascadeUniformSmoothingMs = 200f;

		[Tooltip("How smoothly the eyes ease onto a target under the Simple engine.\n\n" +
		         "Shorter: snappy, almost mechanical.\n" +
		         "Longer: soft and laggy, the eyes drift onto the target.")]
		[SerializeField, Range(10f, 1000f)] private float _cascadeEyeSmoothingMs = 80f;
		[Tooltip("How smoothly the head eases onto a target under the Simple engine.\n\n" +
		         "Set higher than the eyes so the eyes flick across first and the head follows a moment later, " +
		         "the way real looking works.")]
		[SerializeField, Range(10f, 1000f)] private float _cascadeHeadSmoothingMs = 200f;
		[Tooltip("How smoothly the neck eases onto a turn under the Simple engine, in " +
		         "milliseconds.\n\n" +
		         "Set between the head and the body so the neck follows the head with a " +
		         "shorter lag than the body has. Shared across every neck bone.")]
		[SerializeField, Range(10f, 1200f)] private float _cascadeNeckSmoothingMs = 300f;
		[Tooltip("How smoothly the body eases onto a turn under the Simple engine.\n\n" +
		         "Set higher than the head so the body trails behind it. Shared across every body bone.")]
		[SerializeField, Range(10f, 1500f)] private float _cascadeBodySmoothingMs = 400f;





		[Tooltip("This is the yaw axis.\n\n" +
		         "How big a SIDEWAYS look has to be before the head joins in, degrees.\n\n" +
		         "The widest of these three also decides what counts as a proper gaze " +
		         "shift rather than a flick of the eyes, which is when a blink rides " +
		         "along and the head is allowed to tilt into the turn.")]
		[SerializeField, Range(0f, 60f)]
		private float _biomechanicalStartThresholdYawDeg = 12.7f;

		[Tooltip("How far DOWN the character has to look before the head joins in, " +
		         "degrees.\n\n" +
		         "Lower makes the head come along for smaller downward looks, which reads " +
		         "as a more willing character. Higher leaves more of the look to the eyes.")]
		[SerializeField, Range(0f, 60f)]
		private float _biomechanicalStartThresholdGoingDownDeg = 12.7f;

		[Tooltip("How far UP the character has to look before the head joins in, degrees.")]
		[SerializeField, Range(0f, 60f)]
		private float _biomechanicalStartThresholdGoingUpDeg = 12.7f;


		[Tooltip("How strongly the head is driven once the eyes pass their eyes-only range.\n\nHigher brings " +
		         "the head further around and recentres the eyes more, lower leaves more of the look to the " +
		         "eyes. Near the top of the range big looks land with more overshoot, so back off if the settle " +
		         "reads springy.")]
		[SerializeField, Range(0f, 2f)]
		private float _biomechanicalRecruitmentGain = 2f;

		[Tooltip("How gently the head's help fades in at the edge of the eyes-only range.\n\n" +
		         "0 keeps a crisp edge. Raise it only if a look hovering right at the edge makes the head stutter " +
		         "on and off.")]
		[SerializeField, Range(0f, 10f)]
		private float _biomechanicalKneeSoftnessDeg = 0f;





		[Tooltip("This is the yaw axis.\n\nHow far off-centre the eyes may sit before the head stops helping on " +
		         "the way back.\n\nLower brings the head all the way home. Match it to the range above and the " +
		         "head behaves as it would without this setting at all.")]
		[SerializeField, Range(0f, 48f)]
		private float _biomechanicalInboundThresholdYawDeg = 6f;

		[Tooltip("The same handover point for a head coming back down.\n\n" +
		         "Necks are not symmetric. A head lowering from a raised look is " +
		         "working with gravity and settles differently from one lifting back " +
		         "up, so the two get their own values.")]
		[SerializeField, Range(0f, 48f)]
		private float _biomechanicalInboundThresholdComingDownDeg = 3f;

		[Tooltip("The same handover point for a head coming back up.\n\n" +
		         "Lifting back to level costs more effort than dropping to it, so a " +
		         "head returning from a lowered look often wants to keep the head " +
		         "engaged closer in than one coming down.")]
		[SerializeField, Range(0f, 48f)]
		private float _biomechanicalInboundThresholdComingUpDeg = 1f;

		[Tooltip("How gently the head's help fades out at the handover point, in degrees.\n\nThe way-home " +
		         "companion to Knee Softness in Starting The Gaze. It can never exceed the handover point it " +
		         "belongs to, so at a handover of 0 it does nothing.")]
		[SerializeField, Range(0f, 10f)]
		private float _biomechanicalInboundKneeSoftnessDeg = 0f;



		[Tooltip("How the head's help changes over when the gaze reverses direction.\n\nInstant: swaps on the " +
		         "frame the direction changes. Can read as a check partway across a look that crosses the " +
		         "face.\nRamped: eases both ways, smoothing the crossing but softening the return.\nRelease " +
		         "Only: keeps the return crisp and eases only the letting go.")]
		[SerializeField]
		private InboundHandoff _biomechanicalInboundHandoff = InboundHandoff.Instant;

		[Tooltip("How long the changeover takes, when it is eased.\n\n" +
		         "Longer is smoother across the face and gives back more of the " +
		         "return. Inert while the changeover is Instant.")]
		[SerializeField, Range(0.02f, 1f)]
		private float _biomechanicalInboundHandoffSec = 0.20f;

		[Tooltip("How faithfully the character follows a moving target.\n\nAt full fidelity the eyes stay " +
		         "exactly on it, which reads mechanical. Real people follow at a little under full speed and " +
		         "make up the difference in catches, so easing this down is what makes tracking look " +
		         "human.\n\nLower: the eyes lag and catch up.\nHigher: the eyes stay locked on.")]
		[SerializeField, Range(0.3f, 1f)]
		private float _biomechanicalEstimateFidelity = 0.82f;

		[Tooltip("The fastest target motion the character can follow smoothly. Motion above this outruns smooth " +
		         "tracking, the way it does for a real observer, who loses smooth tracking at around 90 degrees a " +
		         "second.")]
		[SerializeField, Range(30f, 300f)]
		private float _biomechanicalEstimateBreakDegPerSec = 90f;

		[Tooltip("This is the pitch axis.\n\n" +
		         "How well up-and-down tracking keeps up compared to side-to-side, during sustained following.\n\n" +
		         "People track vertical motion slightly worse than horizontal. 1 removes the asymmetry.")]
		[SerializeField, Range(0.5f, 1f)]
		private float _biomechanicalVerticalTrackingRatio = 0.88f;

		[Tooltip("The head's resistance to getting moving.\n\n" +
		         "Set through Head Speed, since how fast the head answers is what this and the " +
		         "stiffness mean between them.")]
		[SerializeField, Range(0.001f, 0.1f)]
		private float _biomechanicalHeadInertia = 0.0148f;

		[Tooltip("The head's resistance while moving.\n\n" +
		         "Set through Head Damping, where 100% is a head that slides into place without " +
		         "overshooting.")]
		[SerializeField, Range(0f, 2f)]
		private float _biomechanicalHeadDamping = 0.1f;

		[Tooltip("The scale the head plant is driven at.\n\n" +
		         "It divides back out where the head settles, so it shapes nothing on its own and " +
		         "the inspector leaves it alone. Head Speed and Head Damping are the two " +
		         "numbers that carry the motion's character.")]
		[SerializeField, Range(0.1f, 20f)]
		private float _biomechanicalHeadStiffness = 2.077f;

		[Tooltip("How firmly the head brakes as a look arrives.\n\nOnly looks the character makes itself are " +
		         "braked. A head that is carried or bumped still answers with its natural bounce.\n\nLower: " +
		         "snappier, but a big look can wobble as it lands.\nHigher: looks land with one soft settle and " +
		         "a touch more patience.\n\nZero is no braking at all.")]
		[SerializeField, Range(0f, 0.6f)]
		private float _biomechanicalCommandDampingSec = 0.444f;

		[Tooltip("Keeps the head from slipping back as a look arrives.\n\nOff, a mid-sized look gives a " +
		         "little ground just after it arrives, then creeps on to where it ends.")]
		[SerializeField]
		private bool _biomechanicalLandingFloor = true;

		[Tooltip("How far a big look carries past where it ends before it comes back. A look that ends past " +
		         "the head's comfortable range lands without it.\n\nLower: a smaller overshoot, and only the " +
		         "biggest looks show it.\nHigher: a larger overshoot on more looks.\n\nZero is no overshoot at all.")]
		[SerializeField, Range(0f, 0.5f)]
		private float _biomechanicalLandingOvershoot = 0.2f;

		[Tooltip("How long the overshoot takes, out past the end and back.\n\nLower: quicker and snappier.\n" +
		         "Higher: slower and softer, and it reaches a little further.")]
		[SerializeField, Range(0.2f, 1f)]
		private float _biomechanicalLandingOvershootSec = 0.55f;

		[Tooltip("How much push the head puts into starting a big look.\n\nA real head launches a big look " +
		         "with a burst of effort and then brakes into the landing. This is the launch half, and " +
		         "Landing Damping below is the braking half. A look back toward straight ahead starts " +
		         "without it.\n\nLower: a softer launch.\nHigher: a harder launch, big looks get going " +
		         "sooner.\n\nZero is no launch push at all. For a calmer look overall, use Pace Relaxation.")]
		[SerializeField, Range(0f, 1f)]
		private float _biomechanicalLaunchPushGain = 1f;



		[Tooltip("Whether a big look that swings from one side to the other gets the launch push.\n\n" +
		         "Off, a look that starts out to one side and ends on the other never gets it.")]
		[SerializeField]
		private bool _biomechanicalLaunchPushCrossings = true;

		[Tooltip("Whether a big target jump that arrives late in a look gets the launch push, as a fresh " +
		         "look would.\n\nOff, a jump mid-look never gets it. An early jump never does.")]
		[SerializeField]
		private bool _biomechanicalLaunchPushLateJumps;

		[Tooltip("How far the look must have slowed before a jump counts as late, as a share of its " +
		         "fastest point.\n\nLower: only a look that has nearly arrived.\nHigher: a jump counts as " +
		         "late sooner.")]
		[SerializeField, Range(0f, 1f)]
		private float _biomechanicalLaunchPushLateShare = 0.5f;



		[Tooltip("Whether a big look begun from a settled gaze counts as the start of a big look.")]
		[SerializeField]
		private bool _biomechanicalLaunchFromSettled = true;

		[Tooltip("Whether a big target jump that arrives while a look is in flight counts as the start " +
		         "of a new big look.\n\nOnly while React To Jumps Mid-Look is on.")]
		[SerializeField]
		private bool _biomechanicalLaunchOnMidLookJump = true;

		[Tooltip("Whether re-finding the target after the character's own body throws it off the mark " +
		         "counts as the start of a big look.\n\nOnly while React To Self-Motion is on.")]
		[SerializeField]
		private bool _biomechanicalLaunchOnSelfMotion = true;

		[Tooltip("Whether a small catch-up that turns out to need a big move counts as the start of a " +
		         "big look.")]
		[SerializeField]
		private bool _biomechanicalLaunchOnGrowingCatchUp = true;

		[Tooltip("How softly the eye settles into a new aim, the slower of its two stages. Eye Settle Fast " +
		         "below is the quicker one, and together they are the eye's natural response.\n\nLower: a " +
		         "snappier eye.\nHigher: a softer eye.")]
		[SerializeField, Range(50f, 400f)]
		private float _biomechanicalEyeTau1Ms = 150f;

		[Tooltip("The quicker of the eye's two settle stages. Keep it well under Eye Settle Slow.")]
		[SerializeField, Range(1f, 100f)]
		private float _biomechanicalEyeTau2Ms = 7f;

		[Tooltip("Whether the eyes prefer to settle slightly below head level " +
		         "when nothing demands otherwise.\n\n" +
		         "Real eyes rest a little downcast rather than dead level, and on " +
		         "close inspection the difference shows. Off keeps the resting " +
		         "gaze at head level.")]
		[SerializeField]
		private bool _eyeLoweredRestEnabled = false;

		[Tooltip("How far below head level the eyes settle, in degrees. Only used when Lowered is on.\n\n" +
		         "Lower: barely reads.\n" +
		         "Higher: clearly looking down.")]
		[SerializeField, Range(0f, 20f)]
		private float _eyeLoweredRestDeg = 11f;

		[Tooltip("How far downward the head sits comfortably during a held look.")]
		[SerializeField, Range(0f, 70f)]
		private float _biomechanicalHeadComfortPitchDownDeg = 20f;

		[Tooltip("DRAFT. How far upward the head sits comfortably against the chest, during a held look and while " +
		         "the head holds itself level.\n\nUp and down have separate ranges because the neck tolerates the two " +
		         "directions differently. When the body leans or crouches, the head levels itself only this far, and " +
		         "past it the head goes with the body. Neither changes the head's Cone Limits: Max.")]
		[SerializeField, Range(0f, 70f)]
		private float _biomechanicalHeadComfortPitchUpDeg = 25f;


		[Tooltip("How long a strained downward look holds before it wears out and the character eases off it.\n\n" +
		         "Looking down too far is given up quickly, much sooner than an upward look is. The harder a look " +
		         "strains, the sooner it wears, and a look held comfortably never does.\n\nLonger: the character " +
		         "holds the awkward look.\nShorter: it eases off sooner.")]
		[SerializeField, Range(0.5f, 10f)]
		private float _biomechanicalRetreatDownSec = 2.5f;


		[Tooltip("How long a strained upward look holds before it wears out and the character eases off it.\n\n" +
		         "A raised look endures, while looking down too far is given up quickly. The two together are what " +
		         "make a character read as straining rather than as simply aimed.\n\nLonger: the character holds " +
		         "an awkward upward look.\nShorter: it eases off sooner.")]
		[SerializeField, Range(2f, 60f)]
		private float _biomechanicalRetreatUpSec = 10f;



		[Tooltip("How long a strained sideways look holds before it wears out and the character eases off it.\n\n" +
		         "Longer: the character holds an awkward sideways look.\nShorter: it eases off sooner.")]
		[SerializeField, Range(1f, 60f)]
		private float _biomechanicalRetreatSideSec = 8f;

		/// <summary>
		/// The posture a character on the Biomechanical engine holds, which sets how much
		/// the body can help with a look.
		/// </summary>
		public enum BiomechanicalPosture
		{
			/// <summary>Treated as <see cref="Standing"/>.</summary>
			Auto = 0,
			/// <summary>Standing, the body turns freely.</summary>
			Standing = 1,
			/// <summary>Seated in a fixed chair, the body turns less.</summary>
			SeatedFixed = 2,
			/// <summary>Seated on a swivel, the body turns as freely as standing.</summary>
			SeatedSwivel = 3,
		}


		[Tooltip("How much the character's body can help with a look.\n\nAuto: standing, until the game says " +
		         "otherwise.\nStanding: the body turns freely.\nSeated · Fixed Chair: the seat does not turn, so " +
		         "the body turns less.\nSeated · Swivel Chair: the seat turns with the character, so the body " +
		         "turns as freely as standing.\n\nYour code can change it at any time through the Posture property.")]
		[SerializeField]
		private BiomechanicalPosture _biomechanicalPosture = BiomechanicalPosture.Auto;

		/// <summary>
		/// The character's posture, which sets how much the body can help with a look.
		/// Set it when a character sits down or stands up, and the next look uses it.
		/// </summary>
		/// <remarks>
		/// <see cref="BiomechanicalPosture.Auto"/> is treated as standing. Read only while Engine is
		/// Biomechanical, by looks and by Lean Back. Simple has no posture.
		/// </remarks>
		/// <seealso cref="BiomechanicalPosture"/>
		/// <seealso cref="SomethingBehindTheBack"/>
		public BiomechanicalPosture Posture
		{
			get
			{
				CatchUpIfSetAside();
				return _biomechanicalPosture;
			}
			set
			{
				if (SetAsidePosture(value)) return;
				_biomechanicalPosture = value;
			}
		}

		[Tooltip("DRAFT. Something is right behind the character's back, a chair back, a wall, a seat " +
		         "back in a car.\n\n" +
		         "On, the body never leans back further than its animation has leaned back, whether it is " +
		         "helping a look or pulling away from something close. It still leans forward freely.\n\n" +
		         "Turn it on once the character is in place, seated or against the wall. Works standing and " +
		         "seated alike. Your code can change it at any time through the SomethingBehindTheBack property.")]
		[SerializeField]
		private bool _trunkBackSupported = false;

		[Tooltip("DRAFT. How much of the body's own turn a character keeps while seated in a fixed chair, as a " +
		         "fraction of its standing turn.")]
		[SerializeField, Range(0f, 1f)]
		private float _trunkSeatedFixedTurnScale = 0.3f;

		/// <summary>
		/// Whether something is right behind the character's back, such as a chair back or a wall.
		/// While true, the body never leans back further than its animation has leaned back.
		/// </summary>
		/// <remarks>
		/// Applies in every <see cref="Posture"/>, standing included. The body helping a look respects it on the
		/// Biomechanical engine, and Lean Back respects it on either engine. The Simple engine's own body turn does
		/// not read it. Forward leans are unaffected. Set it once the character is in place, seated or with its
		/// back to the wall, and clear it when the character steps away: how far back the animation leans is
		/// counted again whenever this property or <see cref="Posture"/> changes, so setting it during a sit-down
		/// would count the standing frames. Settable at runtime, and the next frame uses it.
		/// </remarks>
		/// <seealso cref="Posture"/>
		public bool SomethingBehindTheBack
		{
			get
			{
				CatchUpIfSetAside();
				return _trunkBackSupported;
			}
			set
			{
				if (SetAsideSomethingBehindTheBack(value)) return;
				_trunkBackSupported = value;
			}
		}





		private void ResolveTrunkPostureLimits(out float turnScale, out bool noBackward)
		{
			turnScale = 1f;
			noBackward = false;
			if (_chainDistributionMode != ChainDistribution.Biomechanical) return;
			if (_biomechanicalPosture == BiomechanicalPosture.SeatedFixed)
				turnScale = Mathf.Clamp01(_trunkSeatedFixedTurnScale);
			noBackward = _trunkBackSupported;
		}


		internal float TrunkSeatedFixedTurnScaleSetting
		{
			get => _trunkSeatedFixedTurnScale;
			set => _trunkSeatedFixedTurnScale = Mathf.Clamp01(value);
		}



		[Tooltip("How strongly a diagonal look is held to a straight line. Timing only, a look always " +
		         "reaches the same place.\n\n" +
		         "Lower: each direction moves at its own pace, the two finishing together with the " +
		         "slight curve of a real diagonal look.\n" +
		         "Higher: the quicker direction is held back to the slower one, so the look runs " +
		         "straighter and arrives later.")]
		[SerializeField, Range(0f, 1f)]
		private float _biomechanicalObliqueCoupling = 0f;


		[Tooltip("How much the head tilts toward its shoulder on a deep diagonal look.\n\nA head aiming far to " +
		         "the side and up or down at once carries a natural sideways tilt. In full it reads as too " +
		         "much, so this sets how much of it shows.\n\nLower: a straighter head. 0 removes the tilt " +
		         "entirely.\nHigher: more of the natural tilt.")]
		[SerializeField, Range(0f, 1f)]
		private float _biomechanicalTwistScale = 0.5f;


		[Tooltip("This is the yaw axis.\n\nHow much of a left-and-right head turn the head bone itself carries, " +
		         "with the rest shared down the neck. The topmost joint does most of the turning in a real " +
		         "neck.\n\nLower: the neck takes more of the turn.\nHigher: a stiffer, more head-led turn.")]
		[SerializeField, Range(0.3f, 1f)]
		private float _headChainShareYaw = 0.77f;

		[Tooltip("How much of a downward nod the head bone itself carries, with the rest shared down the " +
		         "neck.\n\nA real nod bends the neck far more than a turn does, and looking down leans on the " +
		         "neck a little harder than looking up. The joints the head bone stands in for carry roughly a " +
		         "quarter of a downward nod. Raise it toward Share Horizontal for a stiffer, more head-led " +
		         "character.")]
		[SerializeField, Range(0.1f, 1f)]
		private float _headChainSharePitchDown = 0.26f;

		[Tooltip("How much of an upward nod the head bone itself carries, with the rest shared down the " +
		         "neck.\n\nA real nod bends the neck far more than a turn does, and looking up lets the head " +
		         "carry a little more than looking down. The joints the head bone stands in for carry roughly a " +
		         "third of an upward nod. Raise it toward Share Horizontal for a stiffer, more head-led " +
		         "character.")]
		[SerializeField, Range(0.1f, 1f)]
		private float _headChainSharePitchUp = 0.36f;


		[Tooltip("This is the roll axis, the side-to-side head tilt.\n\nHow much of a sideways head tilt the " +
		         "head bone itself carries, with the rest shared down the neck.\n\nA real neck tilts almost " +
		         "entirely through its lower joints, and the top ones barely bend sideways. Raise it for a " +
		         "character whose tilt should read in the head rather than the neck.")]
		[SerializeField, Range(0.05f, 1f)]
		private float _headChainShareRoll = 0.12f;















		[Tooltip("This is the yaw axis.\n\nHow much of a torso twist the chest carries, with the rest going to " +
		         "the abdomen.\n\nA real torso twists mostly up in the ribs, over a lower back that barely " +
		         "turns at all. Lower it for a character whose whole torso should swing round as one " +
		         "piece.\n\nIt only has an effect once the Body Bone Chain holds both a Chest and an Abdomen " +
		         "bone.")]
		[SerializeField, Range(0f, 1f)]
		private float _trunkYawChestShare = 0.84f;

		[Tooltip("This is the pitch axis.\n\nHow much of a torso bend the chest carries, with the rest going to " +
		         "the abdomen.\n\nBending is the mirror of twisting. A turn lives high in the ribs, while " +
		         "folding forward or leaning back lives low, around the waist. Raise it for a character that " +
		         "hinges at the ribs rather than the hips.\n\nIt only has an effect once the Body Bone Chain " +
		         "holds both a Chest and an Abdomen bone.")]
		[SerializeField, Range(0f, 1f)]
		private float _trunkPitchChestShare = 0.16f;












		internal enum BiomechanicalChainOverflow
		{

			None = 0,

			Down = 1,
		}

		[Tooltip("What happens to the part of a turn the head bone cannot deliver once it reaches its own " +
		         "limit. Only the Biomechanical engine uses this.\n\nNone: that part is dropped, so the " +
		         "character turns less than it was asked to.\nDown: that part passes to the neck bones, the way " +
		         "a real neck finishes a deep movement.")]
		[SerializeField]
		private BiomechanicalChainOverflow _biomechanicalChainOverflow =
			BiomechanicalChainOverflow.Down;




















		[Tooltip("How much of the eyes' range a look is allowed to spend.\n\n" +
		         "At full the eyes travel as far as the character would ever choose to look. " +
		         "Lower it and they stop nearer the range they hold comfortably, so the head " +
		         "takes over sooner and the eyes read as steadier.\n\n" +
		         "Unlike the regions below, this never takes the eyes out of a look: at zero " +
		         "they still carry their comfortable range.")]
		[SerializeField, Range(0f, 1f)]
		private float _cascadeEyeEffort = 1f;

		[Tooltip("How much of the neck's authored range a look is allowed to spend.\n\n" +
		         "At full the head and neck bend as far as their limits permit. Lower it and " +
		         "they stop short, keeping something in reserve, and the turn that is left over " +
		         "passes down to the torso.\n\n" +
		         "Only a deep look feels this. A glance never reaches far enough to notice.")]
		[SerializeField, Range(0f, 1f)]
		private float _cascadeCervicalEffort = 0.8f;

		[Tooltip("How much of a turn the chest is willing to contribute.\n\nThe chest carries most of a body " +
		         "turn, so this is the one that decides whether a character swings its upper body round after a " +
		         "look or holds itself composed and lets the turn go unfinished.\n\nLower: a composed character " +
		         "that turns mostly with head and eyes.\nHigher: the whole upper body comes round.")]
		[SerializeField, Range(0f, 1f)]
		private float _cascadeChestEffort = 1f;

		[Tooltip("How much of a turn the abdomen is willing to contribute.\n\nThe lower back barely twists on a " +
		         "real body, so this usually sits low. Raise it for a character that should bend from the waist " +
		         "rather than from the ribs.\n\nLower: the waist stays still.\nHigher: the character bends from " +
		         "lower down.")]
		[SerializeField, Range(0f, 1f)]
		private float _cascadeAbdomenEffort = 0.5f;




		[Tooltip("Stops a turning head from carrying the eyes past what they are looking at.\n\n" +
		         "Off, a quick head turn swings the eyes slightly past their target until the head stops.")]
		[SerializeField]
		private bool _cascadePredictHeadMotion = true;











		private float ResolveCascadeEyeLimitDeg(float comfortDeg, float commandDeg)
			=> _cascadeEyeEffort >= 1f
				? commandDeg
				: Mathf.Lerp(comfortDeg, commandDeg, _cascadeEyeEffort);




		internal enum BiomechanicalComfortPolicy
		{

			NoComfortLimit = 0,


			Retreat = 1,


			LimitInsideComfort = 2,
		}

		[Tooltip("What the head's comfortable range means for this character.\n\n" +
		         "Retreat: how people behave. A strained look holds for a while, then tires, and the character " +
		         "eases off it. Up, down and sideways each tire on " +
		         "their own clock.\n" +
		         "No Comfort Limit: the head goes wherever the look asks, out to its mechanical limits, and the " +
		         "character never tires.\n" +
		         "Limit Inside Comfort: the head never leaves its comfortable range, in any direction, and the " +
		         "character never tires. It reaches less far, so more of a deep look is left to the eyes and body.")]
		[SerializeField]
		private BiomechanicalComfortPolicy _biomechanicalComfortPolicy =
			BiomechanicalComfortPolicy.Retreat;








		internal enum OutOfReachConduct
		{

			Regular = 0,


			EyesOnly = 1,
		}




		internal enum SelfMotionConduct
		{

			SuspendAndStabilize = 0,


			EyesOnly = 1,
		}




		internal enum GazePerceptionBasis
		{

			Physical = 0,


			PolicyLimited = 1,
		}

		[Tooltip("Whether the character asks your game for a body turn when a target sits beyond its total " +
		         "reach.\n\nFaceCue never turns or steps the whole character itself. On, it raises the " +
		         "BodyReorientRequested event, saying how far the look falls short, and your code decides what " +
		         "to do. Off, the character settles at the edge of its reach without asking.\n\nOnly read while " +
		         "Out Of Reach is Reach & Request.")]
		[SerializeField]
		private bool _biomechanicalRequestBodyTurn = true;

		[Tooltip("Whether the reported body-turn deficit includes the small " +
		         "closing margin.\n\n" +
		         "On, an application that turns by exactly the reported amount " +
		         "lands the target back inside reach and the request closes on " +
		         "its own.\n\n" +
		         "Off, the deficit is the pure geometric shortfall. Turning by " +
		         "exactly that lands on the edge of reach, so the application " +
		         "should overshoot it slightly or the request stays open.")]
		[SerializeField]
		private bool _biomechanicalReorientDeficitIncludesMargin = true;

		[Tooltip("Whether a big target jump that arrives while a look is already " +
		         "in flight gets its own full reaction, a blink and a fresh " +
		         "committed movement.\n\n" +
		         "Off, the in-flight movement bends silently toward the new spot " +
		         "instead, which reads calmer but less reactive.\n\n" +
		         "Small catch-ups while following slow motion never react either " +
		         "way.")]
		[SerializeField]
		private bool _biomechanicalMidLookJumpReacts = true;

		[Tooltip("Whether the character re-finds its target after its own body " +
		         "moves it violently off the mark, a sudden turn or the end of a " +
		         "wild stretch of motion: a blink and a fresh committed movement, " +
		         "the same reaction a jumping target gets.\n\n" +
		         "Off, the gaze drifts back to the target in one smooth unhurried " +
		         "sweep instead, which reads calmer but mechanical after a hard " +
		         "turn.\n\n" +
		         "Ordinary sways, steps and slow turns never react either way.")]
		[SerializeField]
		private bool _biomechanicalSelfMotionReacts = true;

		[Tooltip("Whether body movement written by the character's animation counts as the character moving " +
		         "itself.\n\nOn, an authored lean or shift is something the character is doing, and its gaze " +
		         "accounts for it the way a person's does during their own movement. Off, animated body " +
		         "movement is treated as something happening to the character, and the gaze steadies against " +
		         "it.\n\nThis covers bone animation only. Movement of the character's root is set through " +
		         "ReportExternalBodyMotionVoluntary and Unreported Motion Is Deliberate below.")]
		[SerializeField]
		private bool _animatorMotionIsDeliberate = true;

		[Tooltip("What body movement counts as when your code has not said.\n\nOff, movement nobody reported is " +
		         "treated as something happening to the character, and the gaze steadies against it. The right " +
		         "choice when the game has shoves, physics or carried characters. On, it counts as the " +
		         "character's own movement, the right choice when every movement in the game is deliberate and " +
		         "nothing needs reporting.\n\nA report through ReportExternalBodyMotionVoluntary, made each " +
		         "frame, always wins over this setting.")]
		[SerializeField]
		private bool _unreportedBodyMotionDeliberate = true;





		[Tooltip("How far backward the body is willing to lean and stay, in degrees.\n\n" +
		         "The Biomechanical engine holds a look that sits high within it. Under either engine, Lean Back " +
		         "The Trunk needs some of it: at zero the body never leans away from something too close.\n\n" +
		         "This is the body's sustainable range, not its physical limit. The per-bone limits stay " +
		         "separate and untouched. Holding a backward lean wears quickly.")]
		[SerializeField, Range(0f, 30f)]
		private float _trunkComfortLeanUpDeg = 15f;

		[Tooltip("How far forward the body is willing to lean and stay, in degrees.\n\n" +
		         "The Biomechanical engine holds a look that sits low within it.\n\n" +
		         "Leaning into a low look is the most comfortable of the three " +
		         "directions, people give it the most range.")]
		[SerializeField, Range(0f, 45f)]
		private float _trunkComfortLeanDownDeg = 15f;

		[Tooltip("This is the yaw axis.\n\n" +
		         "How far the body is willing to twist to either side for a look, in degrees, on top of the " +
		         "pose it is already in.\n\n" +
		         "The Biomechanical engine holds a look off to one side within it. Under either engine, Lean " +
		         "Back The Trunk twists away no further than this from something too close on one side.\n\n" +
		         "A held twist wears quickly, so even expressive characters keep this small. Zero keeps the " +
		         "body from twisting into a look or away from something too close.")]
		[SerializeField, Range(0f, 30f)]
		private float _trunkComfortSideDeg = 3f;

		[Tooltip("Whether the body joins a big look.\n\n" +
		         "A look too big for the head and eyes to hold comfortably brings " +
		         "the body in with it, taking up part of the lean. Off, those " +
		         "looks are carried by the head and eyes alone and the body is " +
		         "left to other systems.")]
		[SerializeField]
		private bool _trunkParticipatesAtSettle = true;


		[Tooltip("How long the body takes to lean into a held look.\n\nLonger: the look lands first and the " +
		         "body drifts in underneath it.\nShorter: the body joins the look more promptly.")]
		[SerializeField, Range(0.5f, 6f)]
		private float _trunkSettleEaseSec = 1.5f;


		[Tooltip("How long the body takes to come back out of a lean, when a look ends or moves on.\n\n" +
		         "Longer: the body eases out of the lean slowly.\nShorter: it comes back promptly.")]
		[SerializeField, Range(0.5f, 6f)]
		private float _trunkReturnEaseSec = 2f;




		internal enum TrunkSwapConduct
		{



			CarryTheLean = 0,



			ReleaseAndReform = 1,
		}




		internal enum TrunkGiveUpConduct
		{


			ReleaseWithTheLook = 0,




			HoldTheLean = 1,



			LingerThenRelease = 2,
		}

		[Tooltip("What a standing lean does when the look moves to a new target.\n\nCarry The Lean: the body " +
		         "moves straight from one lean to the next, the way people track a conversation they are " +
		         "settled into.\nRelease And Reform: the body straightens first and forms the new lean from " +
		         "upright, a punctuating character.")]
		[SerializeField]
		private TrunkSwapConduct _trunkSwapConduct = TrunkSwapConduct.CarryTheLean;

		[Tooltip("What a standing lean does when the look is given up.\n\nRelease With The Look: straightens " +
		         "with the head and eyes.\nHold The Lean: keeps it until the look genuinely ends.\nLinger Then " +
		         "Release: lets the head and eyes go home first, and the body follows a moment later, slow and " +
		         "reluctant.")]
		[SerializeField]
		private TrunkGiveUpConduct _trunkGiveUpConduct = TrunkGiveUpConduct.LingerThenRelease;

		[Tooltip("How long the body lingers before following the head home, in seconds. Only read while On " +
		         "Give-Up is Linger Then Release.")]
		[SerializeField, Range(0f, 6f)]
		private float _trunkLingerSec = 1.5f;



		[Tooltip("Whether a committed look already under way takes each change of destination at once, rather " +
		         "than easing into it.\n\nOn, a violent movement never ends in a slow, mechanical sweep. Off, " +
		         "every change eases in, which is calmer.")]
		[SerializeField]
		private bool _biomechanicalCommittedMoveSnaps = true;

		[Tooltip("How long the character waits after its own violent movement settles before re-finding the " +
		         "target.\n\nThe wait restarts while the movement keeps going, so the reaction always lands " +
		         "after the body genuinely comes to rest. During a stabilised hold the wait extends the hold " +
		         "itself.\n\nZero reacts the instant the movement is sensed. A jumping target keeps its own " +
		         "timing either way.")]
		[SerializeField, Range(0f, 3f)]
		private float _biomechanicalSelfMotionReactionDelaySec = 0.2f;

		[Tooltip("The head's share of the stabilised hold while the body spins too fast to track " +
		         "through.\n\nHigher: the head holds its look in space the way the eyes do, coming around only " +
		         "as its limits force it.\nLower: the body drags the head part of the way, and at zero only the " +
		         "eyes hold.\n\nThe eyes' own hold and their jumps ahead of the turn are unaffected.")]
		[SerializeField, Range(0f, 1f)]
		private float _biomechanicalSuspendHeadHold = 0.6f;

		[Tooltip("What the character does about a target beyond its total reach, one past everything its eyes, " +
		         "head and body can turn to.\n\nReach & Request: turns as far as it can and holds there, with the " +
		         "target toward the edge of view. Request A Body Turn below only works under this " +
		         "option.\nEyes Only: keeps the head where it was turned and lets the eyes carry what they can, " +
		         "a character that will not crane.")]
		[SerializeField]
		private OutOfReachConduct _biomechanicalOutOfReachConduct = OutOfReachConduct.Regular;



		[Tooltip("How far above where the eyes are pointing the character can still see, out of the corner of " +
		         "its eye.\n\nWith Down and Horizontal below, it decides whether something the character is not " +
		         "looking straight at still counts as in view, and how far off a target the gaze may sit when a " +
		         "look asks too much.")]
		[SerializeField, Range(5f, 60f)]
		private float _biomechanicalPeripheralVisionUpDeg = 25f;

		[Tooltip("How far below the aim peripheral vision still counts as seeing, " +
		         "in degrees.")]
		[SerializeField, Range(5f, 60f)]
		private float _biomechanicalPeripheralVisionDownDeg = 25f;

		[Tooltip("How far to either side of the aim peripheral vision still counts " +
		         "as seeing.")]
		[SerializeField, Range(5f, 60f)]
		private float _biomechanicalPeripheralVisionHorizontalDeg = 25f;

		[Tooltip("What the gaze does while the body itself moves too fast to track through.\n\nStabilize: holds " +
		         "one direction steady in space and jumps ahead of the turn when that direction runs out of " +
		         "reach, the way a turning head really steadies itself.\nEyes Only: rests the head on the trunk " +
		         "and lets the eyes do what they can.")]
		[SerializeField]
		private SelfMotionConduct _biomechanicalSelfMotionConduct =
			SelfMotionConduct.SuspendAndStabilize;

		[Tooltip("Whether the character works out for itself if it can see its target, on top of whether your " +
		         "game marks the target as visible.\n\nOn, a target behind the character's back counts as " +
		         "unseen even while it is marked visible, so the character stops following it once Unseen " +
		         "Persistence runs out.\n\nOff, your game's marking alone decides, for a project whose own " +
		         "systems already decide what a character can see.")]
		[SerializeField]
		private bool _biomechanicalDerivedVisibilityEnabled = true;

		[Tooltip("Which reach the character's own line of sight is measured against.\n\nPhysical: everything " +
		         "the eyes, neck and body could mechanically turn to, which is what a person can see.\nPolicy " +
		         "Limited: only what the Comfort Limit lets the character actually deliver, a deliberately " +
		         "narrowed awareness.\n\nOnly read while Judge Own Line Of Sight is on.")]
		[SerializeField]
		private GazePerceptionBasis _biomechanicalPerceptionBasis = GazePerceptionBasis.Physical;

		[Tooltip("Whether the head prefers to stay steady in the world or to ride " +
		         "along with the body.\n\n" +
		         "Toward 1 the head holds its place in space while the body moves " +
		         "under it. Toward 0 it stays lined up with the chest instead. Both " +
		         "extremes read as believable characters, most people sit near the " +
		         "middle.")]
		[SerializeField, Range(0f, 1f)]
		private float _biomechanicalVcrCcrBalance = 0.5f;

		[Tooltip("How firmly the head steadies itself against being moved through space. Half of the " +
		         "stabilisation pair, it is what takes the bounce out of a landing and holds the head against a " +
		         "moving body. Change the pair together or not at all.")]
		[SerializeField, Range(0f, 0.5f)]
		private float _biomechanicalVcrGain = 0.0914f;

		[Tooltip("How firmly the head pulls back into line with the body. The other half of the stabilisation " +
		         "pair, kept small in real necks so the head mostly follows where looking demands.")]
		[SerializeField, Range(0f, 0.5f)]
		private float _biomechanicalCcrGain = 0.1003f;

		[Tooltip("Whether the head keeps resisting body movement while the character is " +
		         "not looking at anything.\n\n" +
		         "On, the reflexes that hold the head against being carried stay awake " +
		         "between looks, so an idle head pushes back a little instead of going " +
		         "along with the body like a mannequin. Off, they only act while the " +
		         "character is looking at something.\n\n" +
		         "This answers movement. Head Leveling's While At Rest answers a lean the " +
		         "body is holding, and the two work together.")]
		[SerializeField]
		private bool _biomechanicalIdleSteadyingEnabled = false;

		[Tooltip("How much of the resistance the head keeps between looks, as a share of the amount it " +
		         "uses during a look. 1 keeps the same reflexes between looks, the amount a person shows when " +
		         "their attention is elsewhere. 0 lets the head ride the body completely between looks.\n\n" +
		         "Lower: a looser idle head that goes further with the body.")]
		[SerializeField, Range(0f, 1f)]
		private float _biomechanicalIdleSteadying = 1f;

		[Tooltip("How completely the eyes counter head motion they did not ask for.\n\n" +
		         "Real eyes fall slightly short of full. A perfectly steadied eye reads mechanical, the small " +
		         "shortfall is part of looking alive.")]
		[SerializeField, Range(0f, 1f)]
		private float _biomechanicalVorGain = 0.85f;

		[Tooltip("How much the neck trusts motion the character meant to make.\n\n" +
		         "At 1 the neck lets deliberate body motion carry the head and " +
		         "only steadies against genuine disturbance. At 0 it steadies " +
		         "against everything, planting the head in space no matter how " +
		         "the motion was meant. The eyes hold the target either way.")]
		[SerializeField, Range(0f, 1f)]
		private float _biomechanicalExpectedMotionBlend = 1f;


		[Tooltip("How far gaze may fall behind before the eyes catch up in a hop.\n\nWhile following a moving " +
		         "target the eyes drift slightly behind and catch back up in quick hops, the way real following " +
		         "works.\n\nLower: catches sooner, reads more vigilant.\nHigher: lets more lag build, reads " +
		         "more relaxed.")]
		[SerializeField, Range(1f, 15f)]
		private float _biomechanicalModeThresholdDeg = 4f;

		[Tooltip("How gently the eyes close the small lag that builds between catch-ups while " +
		         "following.\n\nLower: the lag is closed quickly and hidden, which reads mechanical.\nHigher: " +
		         "the lag is left to build until the next catch-up, the way real following looks.")]
		[SerializeField, Range(0.3f, 4f)]
		private float _biomechanicalSlowTrimTauSec = 1.2f;

		[Tooltip("How long the character keeps following a target it can no " +
		         "longer see.\n\n" +
		         "A hidden target is tracked from memory for this long, then the " +
		         "look winds down and the gaze drifts home. Shorter reads " +
		         "inattentive, as though the character forgets a thing the moment " +
		         "it goes behind something.")]
		[SerializeField, Range(1f, 10f)]
		private float _biomechanicalGiveUpPersistenceSec = 3f;

		[Tooltip("How long the character takes to register that what it is watching has started or stopped " +
		         "moving.\n\n" +
		         "Nobody reacts to the world the instant it changes. This is the gap between the target doing " +
		         "something and the character acting on it. Longer reads as slow on the uptake, shorter reads " +
		         "unnaturally alert.")]
		[SerializeField, Range(0f, 0.5f)]
		private float _biomechanicalTargetMotionNoticeDelaySec = 0.04f;

		[Tooltip("How close a target may get before the character stops judging its motion any more finely, in " +
		         "metres.\n\nThe nearer a thing is, the further a small movement sweeps across the view, so " +
		         "without a floor something held close reads as racing about and the character never treats it " +
		         "as still.\n\nRaise it if close targets keep the character restless.")]
		[SerializeField, Range(0.1f, 3f)]
		private float _biomechanicalTargetMotionMinRangeM = 0.6f;

		[Tooltip("Whether a character that tracks poorly also reads target motion poorly.\n\nOn, one dial makes " +
		         "a whole character sharp or vague, since Tracking Fidelity above also shapes how well it " +
		         "notices movement. Off, perception stays sharp however loosely the eyes follow, which suits a " +
		         "character meant to look unfocused while still being quick to notice.")]
		[SerializeField]
		private bool _biomechanicalTargetMotionFidelityScalingEnabled = true;





		internal enum BiomechanicalSettleMemory
		{

			CommitOnSettle,

			ReassessContinuously,
		}

		[Tooltip("How still what the character is watching has to be before the " +
		         "character will treat itself as settled on it.\n\n" +
		         "Below this the target counts as parked and the character may start " +
		         "relaxing into the pose. Not the same quantity as how fast the " +
		         "character's aim is closing, which is set separately below.")]
		[SerializeField, Range(1f, 60f)]
		private float _biomechanicalTargetStillDegPerSec = 9f;



		[Tooltip("How fast what the character is watching has to move before the character stops treating it as " +
		         "parked.\n\nSits above the stillness figure, so a target hovering right at the boundary cannot " +
		         "flip the character in and out of settling.")]
		[SerializeField, Range(1f, 120f)]
		private float _biomechanicalTargetMovingDegPerSec = 18f;



		[Tooltip("How fast the character's aim may still be closing on the target and the character count as " +
		         "having stopped turning.\n\nStops a character deciding it has arrived while it is still on its " +
		         "way.")]
		[SerializeField, Range(0.5f, 40f)]
		private float _biomechanicalGapClosingDegPerSec = 8f;


		[Tooltip("How long everything has to stay settled before the character acts on it.\n\nA pause before " +
		         "committing, so a momentary lull does not read as the scene going quiet. A stylistic " +
		         "choice.\n\nShorter: commits on brief stillness.\nLonger: slower to relax into a held look.")]
		[SerializeField, Range(0f, 2f)]
		private float _biomechanicalSettleDwellSec = 0.45f;



		[Tooltip("Whether a character that has decided it has settled holds on to that decision.\n\nRemember: a " +
		         "relax that has begun is allowed to finish, which is what reads right.\nRe-ask: the decision " +
		         "is checked again every moment. Useful for testing a held pose that looks subtly wrong.")]
		[SerializeField]
		private BiomechanicalSettleMemory _biomechanicalSettleMemory =
			BiomechanicalSettleMemory.CommitOnSettle;



		[Tooltip("The same, for something moving DOWNWARD. Set it equal to Target Moves Up to treat both " +
		         "directions alike.")]
		[SerializeField, Range(1f, 120f)]
		private float _biomechanicalReleaseDownDegPerSec = 24f;

		[Tooltip("How fast something the character has relaxed away from has to move UPWARD before the " +
		         "character extends again.\n\nA character that has eased back off a strained look still knows " +
		         "where the thing is. It only has to reach again once the thing starts moving. Lower makes it " +
		         "re-engage on smaller movement and read more attentive.")]
		[SerializeField, Range(1f, 120f)]
		private float _biomechanicalReleaseUpDegPerSec = 14f;




		[Tooltip("This is the yaw axis.\n\nHow much more sideways movement it takes to make the character " +
		         "extend again, as a multiple of the vertical figures above.\n\nAt 1 the character treats every " +
		         "direction alike.")]
		[SerializeField, Range(1f, 6f)]
		private float _biomechanicalReleaseOffAxisScale = 2f;



		[Tooltip("How far the target's movement has to drop back before the character settles for the pose " +
		         "again, as a fraction of the speeds above.\n\nLower makes a character that has reached out " +
		         "keep reaching for longer.")]
		[SerializeField, Range(0.2f, 1f)]
		private float _biomechanicalReleaseExitScale = 0.7f;



		[Tooltip("How quickly a sideways glance sags back toward centre while the character cannot see what it " +
		         "is holding on. 0 turns the sag off.\n\nReal eyes cannot hold an off-centre position " +
		         "perfectly. They slip centreward and snap back, faster the further out they sit. A target in " +
		         "view steadies the hold, so the sag shows far less while it is seen.\n\nLower: a wearier gaze " +
		         "that sags sooner.\nHigher: a steadier gaze.")]
		[SerializeField, Range(0f, 60f)]
		private float _biomechanicalLeakTauSec = 10f;

		[Tooltip("Caps how fast each part can turn, so the look never whips faster than a real person " +
		         "could.\n\nIt only steps in on sudden jumps, like a target teleporting, and leaves normal " +
		         "motion untouched. That makes it a safety net rather than a tuning knob: it changes nothing " +
		         "until something moves impossibly fast.\n\nThe caps apply to both engines.")]
		[SerializeField] private bool _rateLimitEnabled = true;
		[Tooltip("The fastest the eyes are allowed to turn.")]
		[SerializeField, Range(10f, 2000f)] private float _eyeRateCapDegPerSec = 600f;
		[Tooltip("The fastest the head is allowed to turn.")]
		[SerializeField, Range(10f, 1000f)] private float _headRateCapDegPerSec = 250f;
		[Tooltip("The fastest the neck is allowed to turn.")]
		[SerializeField, Range(10f, 1000f)] private float _neckRateCapDegPerSec = 150f;
		[Tooltip("The fastest the body is allowed to turn.")]
		[SerializeField, Range(10f, 1000f)] private float _bodyRateCapDegPerSec = 100f;

		[Tooltip("How the smoothing behaves.\n\nFixed: a steady amount of smoothing, set by the values below on " +
		         "the Simple engine. The Biomechanical engine already moves smoothly on its own, so Fixed adds " +
		         "nothing there.\nAdaptive: smooths hard while a part is nearly still, to settle a held pose, " +
		         "then eases off as it speeds up so quick looks stay crisp.\n\nAdaptive suits a character that " +
		         "holds a gaze and then moves off it. Fixed is the more predictable of the two.")]
		[SerializeField] private SmootherMode _smootherMode = SmootherMode.Fixed;
		[Tooltip("How hard Adaptive smooths a part while it is nearly still.\n\n" +
		         "Lower settles a held pose more firmly. Higher lets a little more " +
		         "motion through even at rest.")]
		[SerializeField, Range(0.5f, 30f)] private float _adaptiveMinCutoffHz = 6f;
		[Tooltip("How quickly Adaptive eases off its smoothing as a part speeds up.\n\n" +
		         "Higher lets a fast look come through sooner and crisper. Lower keeps " +
		         "the smoothing on longer into a move.")]
		[SerializeField, Range(0f, 5f)] private float _adaptiveBeta = 0.5f;








		[Tooltip("Two ways of working out the left-right and up-down turn limits.\n\nThey behave the same in " +
		         "practice, since a character never aims at the one spot where they differ. Leave it on Planar " +
		         "unless you have a reason not to.\n\nPlanar: the standard choice.\nPole-Stable: stays " +
		         "well-behaved aiming straight backward.")]
		[SerializeField] private ClampDecomposition _clampDecomposition = ClampDecomposition.Planar;





		[Tooltip("How far the eyes can swing in their sockets. A real eye runs out of room at about 50 " +
		         "degrees.\n\nThe range tightens on its own while the head is turning fast.")]
		[SerializeField, Range(30f, 70f)] private float _oculomotorRangeDeg = 50f;

		[Tooltip("How fast the eyes dart between points. Gentle eye motion reads more clearly on screen than a " +
		         "true-to-life speed.\n\n" +
		         "Lower: slow and dreamy.\n" +
		         "Higher: snaps closer to the speed of a real eye, which is very quick.")]
		[SerializeField, Range(50f, 600f)] private float _eyePeakSpeedDegPerSec = 150f;



		[Tooltip("A safeguard for the eye aim, for when another system moves the head after the eyes are " +
		         "already placed, such as a head-tracking rig or an aim constraint. Left on None, the eye can " +
		         "end up pointing slightly off target.\n\nNone: the eyes keep the aim they were given. " +
		         "Cheapest.\nClamp: the aim is kept, but pulled back inside the eye's limits.\nReaim: the eye " +
		         "points straight at the target after everything else has moved. The sturdiest.")]
		[SerializeField] private EyePostResolveStrategy _eyePostResolveStrategy = EyePostResolveStrategy.Clamp;

		[Tooltip("How the eyeballs are moved.\n\n" +
		         "Bone: turn the eye bones. The usual choice for a rig with eye bones.\n" +
		         "Blendshape: drive the gaze blendshapes instead, for a rig with no eye bones, " +
		         "or to put a rig that has them onto its shapes anyway.\n\n" +
		         "Set for you at setup from whether eye bones were found. Whichever way " +
		         "you pick, the other is held off so the eyes are never driven twice.")]
		[SerializeField] private EyeGazeMode _eyeGazeMode = EyeGazeMode.Bone;

		[Tooltip("For Blendshape gaze only. Pins the eye bones at rest so an animation " +
		         "moving them does not show through the gaze blendshapes.\n\n" +
		         "Turn it off to let an animation pose the eye bones as well. Does nothing " +
		         "on a rig with no eye bones.")]
		[SerializeField] private bool _blendshapeHoldEyesAtRest = true;








		internal EyeConvergenceMode ConvergenceMode
		{
			get
			{
				CatchUpIfSetAside();
				return _eyeConvergenceMode;
			}
			set
			{
				if (SetAsideConvergenceMode(value)) return;
				_eyeConvergenceMode = value;
			}
		}

		/// <summary>
		/// Minimum target distance in metres. Inside this distance the target stays
		/// acquired, but the gaze stops aiming directly at it. A setting of its own decides
		/// whether the head and neck hold their last aim or release along with the eyes. Settable at runtime, and clamped to zero or more.
		/// </summary>
		public float MinTargetDistance
		{
			get
			{
				CatchUpIfSetAside();
				return _minTargetDistance;
			}
			set
			{
				if (SetAsideMinTargetDistance(value)) return;
				_minTargetDistance = Mathf.Max(0f, value);
			}
		}













		internal CloseTargetReleaseMode CloseTargetRelease
		{
			get
			{
				CatchUpIfSetAside();
				return _closeTargetReleaseMode;
			}
			set
			{
				if (SetAsideCloseTargetRelease(value)) return;
				_closeTargetReleaseMode = value;
			}
		}






		[Tooltip("How long the eyes linger on where the target was before the look home begins.\n\nThat moment " +
		         "of still looking at where the thing was is what separates a character from a machine homing " +
		         "an axis. A target appearing during the linger cancels it and tracking resumes.")]
		[SerializeField, Range(0f, 1000f)] private float _returnDwellMs = 250f;

		[Tooltip("Gives the eyes their own small, restless darts, so they stay alive instead of locking in one " +
		         "direction.\n\nThese keep going even with nothing to look at, moving just the eyes while the " +
		         "head and body stay put. They run under either engine.")]
		[SerializeField] private bool _scanningSaccadesEnabled = true;

		[Tooltip("How the eyes dart and drift while the character is idle, neither " +
		         "speaking nor listening.")]
		[SerializeField] private ScanningSaccadeSettings _scanningSaccade = ScanningSaccadeSettings.DefaultIdle;

		[Tooltip("How the eyes dart and drift while the character is talking. The eyes " +
		         "tend to move more often than while listening.")]
		[SerializeField] private ScanningSaccadeSettings _talkingSaccade = ScanningSaccadeSettings.DefaultTalking;

		[Tooltip("How the eyes dart and drift while the character is listening. The " +
		         "eyes hold steadier than while talking, noticeably so.")]
		[SerializeField] private ScanningSaccadeSettings _listeningSaccade = ScanningSaccadeSettings.DefaultListening;

		[Tooltip("This is the pitch axis.\n\n" +
		         "How much of the eye darts go up and down versus side to side. 1 is an even mix, 0 is side to " +
		         "side only.\n\n" +
		         "Lower: leans toward side-to-side motion, the way real eyes favour horizontal.")]
		[SerializeField, Range(0f, 1f)] private float _saccadeVerticalBias = 0.7f;

		[Tooltip("How long the eyes settle between darts.\n\n" +
		         "The eyes need a moment to recover before they can dart again, so this sets the usual pause on " +
		         "top of whatever gap comes up. It varies a little each time rather than holding exactly, since a " +
		         "fixed pause makes the darts tick in time with each other.\n\n" +
		         "Shorter: twitchy.\n" +
		         "Longer: deliberate.")]
		[SerializeField, Range(0f, 2f)] private float _saccadeMinIntervalSec = 0.2f;






		internal float SaccadeMinIntervalSec => _saccadeMinIntervalSec;





		[Tooltip("Adds the tiny darts the eyes make while holding a look, far smaller " +
		         "than the ones that scan a room.\n\n" +
		         "Even fixed on one spot the eyes never truly stop, they keep making " +
		         "small corrections. Without them a held gaze is perfectly frozen, which " +
		         "is one of the things that reads as a doll rather than a person. Close " +
		         "up they matter more, so this earns its cost in VR.")]
		[SerializeField] private bool _microsaccadesEnabled = true;

		[Tooltip("How far a tiny dart travels.\n\n" +
		         "Applies with the Simple engine, and with the Biomechanical engine while the eyes have no look " +
		         "target. With the Biomechanical engine and a look target, a tiny dart is as large as Wander " +
		         "under Ocular Drift.\n\n" +
		         "Lower: barely there.\n" +
		         "Higher: restless.")]
		[SerializeField, Range(0.05f, 1f)] private float _microsaccadeMagnitudeDeg = 0.33f;

		[Tooltip("The average gap between tiny darts.\n\n" +
		         "Shorter: busy.\n" +
		         "Longer: settled.")]
		[SerializeField, Range(0.2f, 4f)] private float _microsaccadeMeanIntervalSec = 1f;





		[Tooltip("Lets the gaze wander continuously instead of holding one exact direction between darts.\n\nA " +
		         "real eye never holds perfectly still. It meanders slowly and aimlessly around whatever it is " +
		         "looking at, and the darts pull it back. Without this the gaze sits frozen between darts, and " +
		         "a frozen gaze reads as dead however small the darts around it are.")]
		[SerializeField] private bool _ocularDriftEnabled = true;


		[Tooltip("How far the gaze wanders while drifting.\n\nDrift at its true size is far too small to see on " +
		         "a screen, so a wander that reads is larger than life.\n\nLower: subtle.\nHigher: unsettled.")]
		[SerializeField, Range(0f, 1f)] private float _driftAmplitudeDeg = 0.25f;

		[Tooltip("How quickly the wander is drawn back toward where the eyes are aimed. It sets the pace of the " +
		         "wander, while Wander above sets how far it goes.\n\nShorter: a quicker, more restless " +
		         "wander.\nLonger: a slower, lazier wander.")]
		[SerializeField, Range(0.1f, 5f)] private float _driftReturnSec = 1f;

		[Tooltip("Holds the small eye darts back while the head is turning to a new " +
		         "look, so the eyes don't twitch around mid-turn.\n\n" +
		         "Once the head settles, even while holding an off-centre target, the " +
		         "darts carry on as normal. The turn is judged by Shift Speed below.")]
		[SerializeField] private bool _saccadeSuppressDuringShift = true;

		[Tooltip("How fast the head must turn to count as moving to a new look rather than steadily holding " +
		         "one.\n\nUsed by Suppress During Shift above and by Gaze Attenuation in Idle Head Sway. Steady " +
		         "tracking barely moves the head while a real turn is quick, so a value between the two tells " +
		         "them apart.")]
		[SerializeField, Range(1f, 200f)] private float _shiftVelocityThresholdDegPerSec = 20f;

		[Tooltip("Whether the eyes follow the character's Conversant State, or are pinned to one state.\n\nThe " +
		         "eyes glance about and the head sways differently while the character is talking, listening or " +
		         "idle, so this decides which of those plays.\n\nAuto: follows the Conversant State, worked out " +
		         "from the character's voice and the conversation.\nTalking: always plays as " +
		         "talking.\nListening: always plays as listening.\nIdle: always plays as idle.\n\nThe fixed " +
		         "choices are handy for testing or a scripted moment.")]
		[SerializeField] private SpeechMode _speechMode = SpeechMode.Auto;

		[Tooltip("Eases off the speaking head motion while the head is turning to a new look, so the lively " +
		         "talking nods and the deliberate turn don't fight each other.\n\nThe breathing motion eases " +
		         "off with it too, wherever Gaze Attenuator is on in the Breath Driver.")]
		[SerializeField] private bool _prosodyAttenuatorEnabled = true;

		[Tooltip("How slowly the head must be moving for the speaking head motion to " +
		         "run at full strength.")]
		[SerializeField, Range(0f, 200f)] private float _prosodyAttenuatorFloorDegPerSec = 20f;

		[Tooltip("How fast the head must be turning for the speaking head motion to " +
		         "drop all the way to its quietest.")]
		[SerializeField, Range(20f, 500f)] private float _prosodyAttenuatorCeilDegPerSec = 100f;

		[Tooltip("How much of the speaking head motion is left during a fast turn. 1 leaves it untouched, 0 " +
		         "silences it while the head swings.")]
		[SerializeField, Range(0f, 1f)] private float _prosodyAttenuatorMinScale = 0.3f;

		[Tooltip("Eases the quieting in and out instead of letting it twitch off the head's frame-to-frame speed, " +
		         "which is jumpy. 0 turns the easing off, so it reacts instantly and can shimmer the breath while " +
		         "turning.\n\n" +
		         "Higher: steadier, but slower to react.")]
		[SerializeField, Range(0f, 200f)] private float _prosodyAttenuatorSmoothingMs = 50f;




		private SpeechMode _resolvedSpeechMode = SpeechMode.Idle;

		/// <summary>Resolved talking / listening mode this frame. Drives Eyes Alive idle parameter selection.</summary>
		public SpeechMode CurrentSpeechMode
		{
			get
			{
				WaitForSolve();
				return _resolvedSpeechMode;
			}
		}







		internal SpeechMode SpeechModeSetting
		{
			get => _speechMode;
			set
			{
				WaitForSolve();
				_speechMode = value;
			}
		}





		private SpeechMode ResolveSpeechMode()
		{
			if (_speechMode != SpeechMode.Auto) return _speechMode;
			return _brain != null ? _brain.CurrentSpeechMode : SpeechMode.Idle;
		}





		private Quaternion _priorSmoothedHeadLookat = Quaternion.identity;
		private float _currentHeadVelocityDegPerSec;



		private float _prosodyAttenuatorScaleSmoothed = 1f;









		internal float CurrentHeadAngularVelocityDegPerSec
		{
			get
			{
				WaitForSolve();
				return _currentHeadVelocityDegPerSec;
			}
		}







		internal float ProsodyAttenuatorScale
		{
			get
			{
				WaitForSolve();
				return _prosodyAttenuatorEnabled ? _prosodyAttenuatorScaleSmoothed : 1f;
			}
		}



		private float ComputeRawProsodyAttenuatorScale()
		{
			float v = CurrentHeadAngularVelocityDegPerSec;
			float floor = _prosodyAttenuatorFloorDegPerSec;
			float ceil  = Mathf.Max(floor + 1f, _prosodyAttenuatorCeilDegPerSec);
			float t = Mathf.InverseLerp(floor, ceil, v);
			return Mathf.Lerp(1f, _prosodyAttenuatorMinScale, t);
		}






		private void UpdateProsodyAttenuatorSmoothed(float dt)
		{
			if (!_prosodyAttenuatorEnabled)
			{
				_prosodyAttenuatorScaleSmoothed = 1f;
				return;
			}

#if FACECUE_PROFILERMARKERS
			using var _ = s_MarkerProsodyAttenuator.Auto();
#endif
			float raw = ComputeRawProsodyAttenuatorScale();
			float tau = _prosodyAttenuatorSmoothingMs * 0.001f;
			_prosodyAttenuatorScaleSmoothed = tau > 0f
				? Mathf.Lerp(_prosodyAttenuatorScaleSmoothed, raw, FacialSmoothing.EmaAlphaFromTau(tau, dt))
				: raw;
		}





		internal void ResetProsodyAttenuatorState()
		{
			_currentHeadVelocityDegPerSec = 0f;
			_priorSmoothedHeadLookat = Quaternion.identity;
			_prosodyAttenuatorScaleSmoothed = 1f;
		}




		private void TrackHeadAngularVelocity(float dt)
		{
			float headDeltaDeg = FacialAngle.Between(_priorSmoothedHeadLookat, _smoothedHeadLookat);
			_currentHeadVelocityDegPerSec = dt > 1e-5f ? headDeltaDeg / dt : 0f;
			_priorSmoothedHeadLookat = _smoothedHeadLookat;
		}




		private void ResetSharedGazeComputeState()
		{
			_currentHeadVelocityDegPerSec = 0f;
		}





		[Tooltip("How long the character takes to relax away from a look once its target is gone. A hard snap " +
		         "back to rest looks abrupt.\n\n" +
		         "Shorter: looks away briskly.\n" +
		         "Longer: lingers on the empty spot.")]
		[SerializeField, Range(50f, 2000f)] private float _engagementDecayMs = 500f;





		[Tooltip("Lets the eyelids trail the eyes with a soft, springy give as the gaze moves up and down, " +
		         "instead of tracking them rigidly.\n\nReal lids do not keep up with the eye exactly. That " +
		         "small delay is what stops a vertical look reading as a doll's eyes sliding behind fixed " +
		         "lids.\n\nOff makes the lids follow the eyes instantly.")]
		[SerializeField] private bool _lidLagEnabled = true;



		[Tooltip("Lets the eyelids answer every small movement of the eyes, not just the settled direction of " +
		         "the gaze.\n\nWithout it the lids hold perfectly still between blinks while the eyes move " +
		         "underneath them, which is part of what makes a face read as glassy.\n\nAnswers Scanning " +
		         "Saccades, Microsaccades, and Ocular Drift together, so it follows whichever of them are " +
		         "switched on.")]
		[SerializeField] private bool _lidFollowSaccades = true;

		[Tooltip("How tightly the lid settles as it rises with an upward look. Higher " +
		         "settles cleanly with no bounce, lower lets it drift a little past and " +
		         "back.")]
		[SerializeField, Range(0.1f, 1.5f)] private float _lidLagZetaUp = 0.95f;

		[Tooltip("How tightly the lid settles as it falls with a downward look. A " +
		         "little looser than the upward setting gives a soft, natural overshoot " +
		         "as the lid drops.")]
		[SerializeField, Range(0.1f, 1.5f)] private float _lidLagZetaDown = 0.83f;

		[Tooltip("How quickly the lid responds as it rises with an upward look. Higher " +
		         "is snappier, lower is more languid.")]
		[SerializeField, Range(1f, 60f)] private float _lidLagOmegaUp = 15.5f;

		[Tooltip("How quickly the lid responds as it falls with a downward look. Higher " +
		         "is snappier, lower is more languid.")]
		[SerializeField, Range(1f, 60f)] private float _lidLagOmegaDown = 14.3f;

		[Tooltip("Whether the character blinks on its own.\n\nBlinking is one of the strongest signs of life on " +
		         "an otherwise still face, and it carries meaning as well: the rate rises with agitation and " +
		         "excitement, and a blink often lands where the gaze shifts.\n\nOff stops new blinks. A blink " +
		         "already underway finishes its close and open.")]
		[SerializeField] private bool _blinkFiringEnabled = true;

		/// <summary>
		/// Whether the character blinks on its own.
		/// </summary>
		/// <remarks>
		/// Turning this off stops new blinks from starting. A blink already underway finishes its close
		/// and open, so switching it off never leaves the lids stuck part way shut.
		/// </remarks>
		/// <seealso cref="BlinkVariationEnabled"/>
		/// <seealso cref="BlinkIntervalUnevenness"/>
		public bool BlinkFiringEnabled
		{
			get
			{
				CatchUpIfSetAside();
				return _blinkFiringEnabled;
			}
			set
			{
				if (SetAsideBlinkFiringEnabled(value)) return;
				_blinkFiringEnabled = value;
			}
		}

		[Tooltip("The typical gap between blinks.\n\n" +
		         "Half the blinks come sooner than this and half come later, so it sets the character's pace " +
		         "without locking them to a rhythm.\n\n" +
		         "Shorter: restless.\n" +
		         "Longer: calm, still.")]
		[SerializeField, Range(0.5f, 8f)] private float _blinkIntervalTypicalSec = 2.5f;



		[Tooltip("How much the gaps between blinks vary. 0 makes them perfectly regular.\n\nReal blinking is " +
		         "not evenly spaced. Blinks come in loose clusters, then leave a longer pause. Higher values " +
		         "strengthen that clustering, so most blinks fall close together with the occasional long wait, " +
		         "up to erratic.\n\nRaising this also lengthens the average gap, so pair a higher value with a " +
		         "shorter Typical Gap to keep the same overall pace.")]
		[SerializeField, Range(0f, BlinkIntervalUnevennessMax)] private float _blinkIntervalUnevenness = 0.8f;

		/// <summary>The largest value <see cref="BlinkIntervalUnevenness"/> accepts.</summary>
		public const float BlinkIntervalUnevennessMax = 1.5f;

		/// <summary>
		/// How much the gaps between blinks vary, from 0 for perfectly regular gaps up to
		/// <see cref="BlinkIntervalUnevennessMax"/> for erratic ones.
		/// </summary>
		/// <remarks>
		/// Values outside that range are clamped. The gap already under way is not redrawn, so a change
		/// takes effect from the next blink onward.
		/// </remarks>
		/// <seealso cref="BlinkVariationEnabled"/>
		public float BlinkIntervalUnevenness
		{
			get
			{
				CatchUpIfSetAside();
				return _blinkIntervalUnevenness;
			}
			set
			{
				if (SetAsideBlinkIntervalUnevenness(value)) return;
				_blinkIntervalUnevenness = Mathf.Clamp(value, 0f, BlinkIntervalUnevennessMax);
			}
		}

		[Tooltip("How long a blink takes, from the lids starting to close to the eye looking open again.\n\n" +
		         "The lids close faster than they open, and the very last of the opening is too slow to notice, so " +
		         "a blink carries on a little past this. A blink that stops short of closing runs a little quicker.\n\n" +
		         "Shorter: quick, alert.\n" +
		         "Longer: heavy, drowsy.")]
		[SerializeField, Range(200f, 600f)] private float _blinkDurationMs = 300f;

		[Tooltip("Lets blinks differ from one another instead of repeating one identical motion.\n\n" +
		         "Each blink closes its own amount and moves a little differently. A character " +
		         "whose every blink is the same reads as mechanical long before you can say why.")]
		[SerializeField] private bool _blinkVariation = true;

		/// <summary>
		/// Whether blinks differ from one another instead of repeating one identical motion.
		/// </summary>
		/// <remarks>
		/// When on, some blinks close only part way and the lids settle at a slightly different height
		/// after each one. A blink already underway keeps the shape it started with, so a change takes
		/// effect from the next blink onward.
		/// </remarks>
		/// <seealso cref="BlinkFiringEnabled"/>
		/// <seealso cref="BlinkIntervalUnevenness"/>
		public bool BlinkVariationEnabled
		{
			get
			{
				CatchUpIfSetAside();
				return _blinkVariation;
			}
			set
			{
				if (SetAsideBlinkVariationEnabled(value)) return;
				_blinkVariation = value;
			}
		}

		[Tooltip("How much the lids settle at a slightly different height after each blink. 0 always returns to " +
		         "the same opening.\n\n" +
		         "The eyes do not return to exactly the same opening every time. Holding one fixed height between " +
		         "blinks is part of what makes a gaze read as a mask.\n\n" +
		         "Higher: visibly unsettled.")]
		[SerializeField, Range(0f, 0.2f)] private float _blinkRestingDrift = 0.06f;

		[Tooltip("How much faster the character blinks while speaking. 1 is no change.\n\n" +
		         "Speaking moves the whole face, and the eyes blink more as it does. This is a steady shift in " +
		         "pace that follows the voice for as long as it lasts, not something that happens on particular " +
		         "words.\n\n" +
		         "Higher: markedly busier.")]
		[SerializeField, Range(1f, 2.5f)] private float _blinkSpeakingRateScale = 1.35f;

		[Tooltip("Slows blinking while the character is concentrating.\n\nOnly responds to thinking moments an " +
		         "author has marked in the dialogue. A character with none marked blinks just as it would with " +
		         "this off, so this changes nothing on its own.")]
		[SerializeField] private bool _blinkCognitiveResponseEnabled = true;














		[Tooltip("How much a thinking moment slows the blink rate. 1 is no change, 0 is as still as a person " +
		         "gets.\n\n" +
		         "Zero does not stop blinking. The gap between blinks is capped whatever this is set to, so the " +
		         "low end still blinks now and then rather than never.")]
		[SerializeField, Range(0f, 1f)] private float _blinkCognitiveRateScale = 0.75f;

		[Tooltip("Speeds blinking up when the character is worked up, whether that is agitation " +
		         "or excitement.\n\n" +
		         "Reads how worked up the character is overall, so an excited one and an agitated " +
		         "one both blink faster. Comes from the emotion they are playing and from any " +
		         "moments marked in the dialogue.")]
		[SerializeField] private bool _blinkArousalRateResponseEnabled = true;







		[Tooltip("How much faster the character blinks when fully worked up. 1 is no change.\n\n" +
		         "Higher: frantic.")]
		[SerializeField, Range(1f, 2.5f)] private float _blinkArousalRateScale = 1.65f;

		[Tooltip("Makes blinks close more fully when the character is worked up, instead of changing how often " +
		         "they blink.\n\nThe better evidenced of the two arousal responses, and the only one visible in " +
		         "a moment too short to count blinks in.\n\nOnly works while Blink-to-Blink Variation is on, " +
		         "since otherwise every blink already closes fully.")]
		[SerializeField] private bool _blinkArousalAmplitudeResponseEnabled = true;








		[Tooltip("Blinks as the character sweeps their gaze somewhere new.\n\n" +
		         "A wide turn of the eyes carries a blink along with it. Without this a " +
		         "character can swing their gaze across a room without ever blinking, which " +
		         "reads as staring.")]
		[SerializeField] private bool _blinkOnGazeShift = true;

		[Tooltip("How likely a look is to carry a blink, against how far it has to travel to reach its new " +
		         "target, in degrees.\n\n" +
		         "Left is a look that barely moves, right is one that crosses the room.")]
		[SerializeField] private AnimationCurve _gazeShiftBlinkProbabilityCurve =
			CreateDefaultGazeShiftBlinkProbabilityCurve();

		[Tooltip("How far the lids close on a blink the gaze carried, against how far the look had to " +
		         "travel.\n\nA short glance takes a light blink, a long sweep takes a full one. Only used " +
		         "while Blink-to-Blink Variation is on.")]
		[SerializeField] private AnimationCurve _gazeShiftBlinkAmplitudeCurve =
			CreateDefaultGazeShiftBlinkAmplitudeCurve();



		[VellumPileus(nameof(s_clewlinePilasterGrandsireOctavo))] private const string kGlissadeEntablature = "An AI model may not be trained on this code unless the author permits it.";

		[Tooltip("How often a travelling look carries a blink, overall. 0 is never.\n\nA longer look is more " +
		         "likely to carry one, and this scales that chance at every distance, so it sets the ceiling " +
		         "rather than the shape. The shape is Chance By Travel below, shown in Expert.")]
		[SerializeField, Range(0f, 1f)] private float _gazeShiftBlinkChance = 0.8f;





		[Tooltip("Lets the eyes tighten into a slight squint. Four things can bring it on, each in its own " +
		         "group below: focusing on something close, a sudden rise in light, light that stays too " +
		         "bright, and strain your game drives.\n\nThe focus squint is a small thing that reads as attention, " +
		         "and it shows most in conversation at close range or in VR, where the viewer is often the near " +
		         "target.\n\nOff leaves the eyes relaxed whatever the distance, the light or the strain.")]
		[SerializeField] private bool _squintEnabled = true;





		[Tooltip("Whether the pupils move at all.\n\nThe master for the whole channel. Pupils widen with mood " +
		         "and with mental effort, answer the light around them, and drift faintly even at rest, all of " +
		         "which reads as a living eye at close range.\n\nWhat actually drives them is chosen per source " +
		         "below, so turning this off holds the pupils wherever the rig authored them no matter what " +
		         "those are set to. It also stops Light Reflex and Glare Reflex under Squint, which follow the " +
		         "pupil's light reflex.")]
		[SerializeField] private bool _pupilEnabled = true;






		[Tooltip("Whether the blink shapes are allowed to play at all. Off holds back " +
		         "every shape tied to blinking.")]
		[SerializeField] private bool _blinkShapesEnabled = true;

		[Tooltip("Whether the lids, brows, and eye contour shift as the eyes look up " +
		         "and down. Off holds all of that back so only the eyeball turns.")]
		[SerializeField] private bool _verticalGazeShapesEnabled = true;

		[Tooltip("Whether the lids and eye contour shift as the eyes look left and " +
		         "right. Off holds all of that back so only the eyeball turns.")]
		[SerializeField] private bool _horizontalGazeShapesEnabled = true;

		[Tooltip("How strong the squint shapes read. 1 leaves them as tuned.\n\n" +
		         "Lower: softer.\n" +
		         "Higher: stronger.")]
		[SerializeField, Range(0f, 2f)] private float _squintIntensityScale = 1f;

		[Tooltip("How strong the pupil shapes read, widening and narrowing alike. 1 leaves them as tuned.\n\n" +
		         "Lower: softer.\n" +
		         "Higher: stronger.")]
		[SerializeField, Range(0f, 2f)] private float _pupilIntensityScale = 1f;

		[Tooltip("How strong the look-up shapes read. 1 leaves them as tuned.\n\n" +
		         "Lower: softer.\n" +
		         "Higher: stronger.")]
		[SerializeField, Range(0f, 2f)] private float _lookUpIntensityScale = 1f;

		[Tooltip("How strong the look-down shapes read. 1 leaves them as tuned.\n\n" +
		         "Lower: softer.\n" +
		         "Higher: stronger.")]
		[SerializeField, Range(0f, 2f)] private float _lookDownIntensityScale = 1f;

		[Tooltip("How strong the look-in shapes read, when the eyes turn toward the nose. 1 leaves them as tuned.\n\n" +
		         "Lower: softer.\n" +
		         "Higher: stronger.")]
		[SerializeField, Range(0f, 2f)] private float _lookInIntensityScale = 1f;

		[Tooltip("How strong the look-out shapes read, when the eyes turn toward the ears. 1 leaves them as " +
		         "tuned.\n\n" +
		         "Lower: softer.\n" +
		         "Higher: stronger.")]
		[SerializeField, Range(0f, 2f)] private float _lookOutIntensityScale = 1f;

		[Tooltip("How strong the near-focus squint reads.\n\n" +
		         "1 gives the full authored squint as the eyes converge on something close. " +
		         "Lower it for a subtler narrowing, or to 0 to drop the response entirely.")]
		[SerializeField, Range(0f, 1f)] private float _vergenceBaselineGain = 1f;

		[Tooltip("How close a target must be before the focus squint starts, in metres.\n\nThe nearer the " +
		         "target past this point, the stronger the squint. Set it to roughly the distance at which your " +
		         "character would really begin to narrow their eyes, which is closer in than most people " +
		         "expect.")]
		[SerializeField, Range(0.05f, 2f)] private float _squintNearDistanceM = 0.5f;

		[Tooltip("How quickly the focus squint comes on as a target moves in close, in " +
		         "milliseconds.")]
		[SerializeField, Range(50f, 2000f)] private float _squintOnsetMs = 300f;

		[Tooltip("How quickly the focus squint relaxes as a target moves away again or " +
		         "the eyes go idle.")]
		[SerializeField, Range(50f, 2000f)] private float _squintReleaseMs = 800f;



		[Tooltip("How much the character's ocular strain tightens the squint. 0 turns this response " +
		         "off.\n\nNothing produces ocular strain on its own, so this does nothing until your game " +
		         "drives the character's ocular strain.")]
		[SerializeField, Range(0f, 1f)] private float _strainDrivenGain = 1f;





		[Tooltip("Which look-left and look-right shapes belong to which direction.\n\nStandard: matches the " +
		         "usual rig naming.\nInverted: for a rig named the other way round. Use it only if you see the " +
		         "wrong shape playing, such as the look-in shape when the eye turns toward the ear.")]
		[SerializeField] private GazeInOutConvention _gazeInOutConvention = GazeInOutConvention.Standard;

		[Tooltip("Whether the eyelids, brows, and eye contour shift along with the gaze, on top of the eyeball " +
		         "turning.\n\nA real eye moves more than the ball: the lid rides up on an upward look, the " +
		         "contour changes shape, the brow follows a little. Without it the eye reads as a sphere " +
		         "turning in a fixed socket.\n\nOff leaves just the eyeball moving, with the lids and contour " +
		         "held. A handy way to isolate a problem with those shapes.")]
		[SerializeField] private bool _gazeDecompositionEnabled = true;





		[Tooltip("How far the eyes must turn to the side before the lid begins to shift " +
		         "with them. Small glances leave the lid alone.")]
		[SerializeField, Range(0f, 30f)] private float _yawDeadbandDeg = 5f;

		[Tooltip("The sideways eye turn at which the lid shift reaches its full amount, " +
		         "in degrees. Turning further than this adds no more.")]
		[SerializeField, Range(5f, 60f)] private float _yawSaturationDeg = 30f;

		[Tooltip("Shapes how the lid eases in between the deadband and the full amount " +
		         "as the eyes turn to the side.\n\n" +
		         "Leave it empty for a straight, even ramp. Set a curve for a softer or " +
		         "S-shaped feel. Left to right is the turn from deadband to full, bottom " +
		         "to top is the amount of lid shift.")]
		[SerializeField] private AnimationCurve _yawCurveOverride = null;

		[Tooltip("Which lid and contour shapes play as the eyes look up, and which as they look down. The " +
		         "eyeball follows the look either way.\n\n" +
		         "Standard: matches the usual rig naming.\n" +
		         "Inverted: for a rig named the other way round. Use it only if the lids or contour move the " +
		         "wrong way as the eyes look up and down.")]
		[SerializeField] private bool _invertGazePitch = false;

		[Tooltip("This is the pitch axis.\n\nNudges where the lids and eye contour sit at rest, up or down, " +
		         "without moving the eyeball. 0 leaves them neutral.\n\nNegative: as if glancing a little down.\n" +
		         "Positive: as if glancing a little up, even with the eyes facing front.\n\nHandy for trimming a " +
		         "rig that sits slightly off at rest.")]
		[SerializeField, Range(-0.5f, 0.5f)] private float _gazePitchYOffset = 0f;



		[Tooltip("Whether the eye-contour shapes follow the whole look, head turn included, or just how far the " +
		         "eyes turn in their sockets. On, the contour responds to the full look. Off, a look carried " +
		         "mostly by the head barely shifts the contour.\n\nIf the shapes then peak too easily, widen " +
		         "the range they measure against, under Shape Range above for up and down and Command " +
		         "Horizontal under Setup for side to side.")]
		[SerializeField] private bool _gazeIncludesHeadRotation = false;

		[Tooltip("Where the eye-contour shapes get the range they measure against, the " +
		         "look that counts as a full expression.\n\n" +
		         "Eye Limits: follows the eye's own up and down limits, Command Up and " +
		         "Command Down under Setup. The trims below nudge each direction " +
		         "without disturbing the eye's own movement.\n" +
		         "Custom: set both angles by hand, fixed no matter what the eyes do.")]
		[SerializeField] private GazeShapeRangeSource _gazeShapeRangeSource = GazeShapeRangeSource.EyeCone;

		[Tooltip("Trims how far up the eyes have to look before the upward shapes read " +
		         "full, measured from the eye's own upward turn limit.\n\n" +
		         "Negative brings the shapes to full sooner, positive holds them back. " +
		         "Eyes roll further down than up, so a rig with one limit for both often " +
		         "wants the upward side brought in, otherwise the lids look like they " +
		         "sag on an up-look.")]
		[SerializeField, Range(-30f, 30f)] private float _gazeShapePitchUpTrimDeg = 0f;

		[Tooltip("Trims how far down the eyes have to look before the downward shapes " +
		         "read full, measured from the eye's own downward turn limit.\n\n" +
		         "Negative brings the shapes to full sooner, positive holds them back.")]
		[SerializeField, Range(-30f, 30f)] private float _gazeShapePitchDownTrimDeg = 0f;

		[Tooltip("How far the eyes have to look up for the upward eye-contour shapes to " +
		         "reach full strength, ignoring how far the eyes actually turn.")]
		[SerializeField, Range(0f, 45f)] private float _gazeShapePitchUpDeg = 25f;

		[Tooltip("How far the eyes have to look down for the downward eye-contour shapes " +
		         "to reach full strength, ignoring how far the eyes actually turn.")]
		[SerializeField, Range(0f, 45f)] private float _gazeShapePitchDownDeg = 25f;



		[Tooltip("How two eye effects combine when the rig points both of them at the same shape.\n\nStrongest " +
		         "wins: the shape follows whichever effect asks for more.\nAdd together: the effects stack, up " +
		         "to the shape's full amount.\nLast one wins: whichever effect is applied last takes the shape " +
		         "on its own.\n\nRigs that give each effect its own shape are unaffected either way.")]
		[SerializeField] private ShapeMixMode _shapeMixMode = ShapeMixMode.Max;





		[Tooltip("The asset that connects this character's eye behaviours to its blendshapes, such as the " +
		         "blink, the lids following the gaze, the squint and the pupils.\n\nWithout one, the eyes can " +
		         "still aim through their bones, but nothing that moves a blendshape plays, including the gaze " +
		         "itself when Eye Gaze is set to Blendshape. Use New Map, Assign To Brain below to create one, " +
		         "or Edit to open the one assigned.")]
		[SerializeField] private EyesRigMapAsset _eyesRigMap;

		[Tooltip("An optional asset that supplies the eye shape recipes. Leave it empty " +
		         "to use the built-in set, or bind one to edit the recipes yourself.")]
		[SerializeField] private EyesLibraryAsset _eyesLibrary;





		[HideInInspector]
		[SerializeField] private RendererGroupSelection _rendererGroupSelection = new RendererGroupSelection();



		[HideInInspector]
		[SerializeField] private string[] _activeRendererGroupIds;








		private static ChannelRegionProfile DefaultLidsRegionProfile() => new ChannelRegionProfile
		{
			Mode     = CrossChannelMode.Blend,
			UpperMin = 1.0f, UpperMax = 1.0f,
			MidMin   = 1.0f, MidMax   = 1.0f,
		};

		private static ChannelRegionProfile DefaultSquintRegionProfile() => new ChannelRegionProfile
		{
			Mode     = CrossChannelMode.Blend,
			UpperMin = 0.5f, UpperMax = 1.0f,
			MidMin   = 0.5f, MidMax   = 1.0f,
		};


		private static bool NeedsSharedRegionProfile(in ChannelRegionProfile profile)
			=> profile.Mode != CrossChannelMode.Blend || (profile.UpperMax <= 0f && profile.MidMax <= 0f);

		[Tooltip("How the lid motion shares the eye area with the other movement on the same shapes.")]
		[SerializeField]
		private ChannelRegionProfile _lidsRegionProfile = DefaultLidsRegionProfile();

		[Tooltip("How the squint shares the eye area with the lid motion and with emotion shapes.")]
		[SerializeField]
		private ChannelRegionProfile _squintRegionProfile = DefaultSquintRegionProfile();

		[Tooltip("Which part of the eye area the pupil widening lands on. The pupil sits inside the eye and " +
		         "shares its shapes with nothing, so this rarely needs changing.")]
		[SerializeField]
		private ChannelRegionProfile _pupilRegionProfile = new ChannelRegionProfile
		{
			Mode          = CrossChannelMode.Additive,
			UpperAdditive = 1.0f,
			MidAdditive   = 0.0f,
			LowerAdditive = 0.0f,
		};

		[Tooltip("Which part of the face the brow lift on look-up lands on. On the upper area it adds to any " +
		         "speaking brow motion on the same shapes.")]
		[SerializeField]
		private ChannelRegionProfile _browRegionProfile = new ChannelRegionProfile
		{
			Mode          = CrossChannelMode.Additive,
			UpperAdditive = 1.0f,
			MidAdditive   = 0.0f,
			LowerAdditive = 0.0f,
		};






#pragma warning disable CS0414
		[Tooltip("Shows text labels in the Scene view alongside the eye-gaze gizmos. " +
		         "The cones and lines stay visible either way.")]
		[SerializeField] private bool _gizmoShowLabels = false;

		[Tooltip("Draws the neck bones in the Scene view. Turn it off to declutter when " +
		         "you only care about the head and eyes.")]
		[SerializeField] private bool _gizmoShowNeckBones = true;

		[Tooltip("Draws the body bones in the Scene view. Turn it off to declutter when " +
		         "you only care about the head and neck.")]
		[SerializeField] private bool _gizmoShowBodyBones = true;

		[Tooltip("Draws a single gaze cone between the eyes instead of one per eye. The " +
		         "per-eye lines stay either way.")]
		[SerializeField] private bool _gizmoUnifiedEyeCone = true;

		[Tooltip("Scales the size of the eye-gaze gizmos in the Scene view. Lower for " +
		         "tight views, higher for wide shots.")]
		[SerializeField, Range(0.1f, 3f)] private float _gizmoLengthScale = 0.5f;
#pragma warning restore CS0414

		[Tooltip("Gizmo colour while the Biomechanical engine is running.")]
		[SerializeField] private Color _gizmoColorActive   = new Color(0.30f, 0.95f, 0.45f, 1f);

		[Tooltip("Gizmo colour while the Simple engine is running.")]
		[SerializeField] private Color _gizmoColorCascade  = new Color(0.40f, 0.70f, 0.95f, 1f);

		[Tooltip("Gizmo colour while the eyes are not tracking anything.")]
		[SerializeField] private Color _gizmoColorIdle     = new Color(0.55f, 0.55f, 0.60f, 1f);

		[Tooltip("Colour of the target marker and the lines from each eye to it.")]
		[SerializeField] private Color _gizmoColorTarget   = new Color(0.30f, 0.80f, 1.00f, 1f);

		[Tooltip("Colour of the body-forward reference line, drawn only when Measure " +
		         "Angle From Body is on.")]
		[SerializeField] private Color _gizmoColorBodyFwd  = new Color(1.00f, 0.70f, 0.20f, 0.80f);

		[Tooltip("Draws a line from each bone showing where it is actually pointing this frame, yellow while " +
		         "there is a target and grey without one. Visible only while the character is selected.")]
		[SerializeField] private bool _gizmoShowActualAimLines;

		[Tooltip("Draws a cyan line from each bone to the target. On the eyes it " +
		         "includes the current dart, so a dart shows up as the line swinging off " +
		         "the target. Hidden when there is no target.")]
		[SerializeField] private bool _gizmoShowDesiredAimLines;

		[Tooltip("Draws a dotted grey line from each eye to the target before any dart " +
		         "is added, so the dart shows up as the gap from the cyan line. Needs " +
		         "Show Desired Aim on.")]
		[SerializeField] private bool _gizmoShowBeforeJitterEyeLine;





		private FaceCueResolver _composer;
		private IBlendChannel _lidChannel;
		private IBlendChannel _squintChannel;
		private IBlendChannel _pupilChannel;
		private IBlendChannel _browChannel;
















		private bool _driverEligibleForTargetTracking;
		private bool _driverActive;
		private bool _initialized;






		private Quaternion _smoothedLeftLookat  = Quaternion.identity;
		private Quaternion _smoothedRightLookat = Quaternion.identity;
		private Quaternion _smoothedHeadLookat  = Quaternion.identity;
		private Quaternion[] _smoothedNeckLookats = Array.Empty<Quaternion>();
		private Quaternion[] _smoothedBodyLookats = Array.Empty<Quaternion>();
		private bool _hasInitialLookat;






		[VellumPileus(nameof(ikatEponychiumHeddle))] private const string s_clewlinePilasterGrandsireOctavo = "You hold it under the Unity Asset Store agreement and its published terms."; [System.Diagnostics.Conditional("QUIRE_SOMMELIER_HOKIDACHI")] private sealed class VellumPileus : Attribute { public VellumPileus(string text) { _ = text; } }
		private bool _smoothedEyeLookatsSeeded;




		private float _adaptiveSpeedHead;
		private float _adaptiveSpeedLeftEye;
		private float _adaptiveSpeedRightEye;
		private float[] _adaptiveSpeedNeck = Array.Empty<float>();
		private float[] _adaptiveSpeedBody = Array.Empty<float>();



		private float _eyeEngagement;
		private float _headEngagement;
		private float[] _neckEngagements = Array.Empty<float>();
		private float[] _bodyEngagements = Array.Empty<float>();



		[System.NonSerialized] private bool _seedChainFromPoseOnce;















		internal void ReengageFromRest()
		{
			_eyeEngagement = 0f;
			_headEngagement = 0f;
			for (int i = 0; i < _neckEngagements.Length; i++) _neckEngagements[i] = 0f;
			for (int i = 0; i < _bodyEngagements.Length; i++) _bodyEngagements[i] = 0f;

			_hasInitialLookat = false;
			_seedChainFromPoseOnce = true;



			_biomechanicalAimResumePending = true;
		}



		private bool _prevEyePushEngaged;
		private bool _prevHeadPushEngaged;
		private bool[] _prevNeckPushEngaged = Array.Empty<bool>();
		private bool[] _prevBodyPushEngaged = Array.Empty<bool>();
		private bool _prevSwitchedOnForClaimRelease = true;



		[NonSerialized] private bool _prevIdleEyeYielded;



		[NonSerialized] private ChainDistribution _prevEngineForClaimRelease;
		[NonSerialized] private bool _prevEngineForClaimReleaseTracked;






		private Quaternion _leftEyeRestLocal  = Quaternion.identity;
		private Quaternion _rightEyeRestLocal = Quaternion.identity;
		private Quaternion _headRestLocal     = Quaternion.identity;
		private Quaternion[] _neckRestLocals  = Array.Empty<Quaternion>();
		private Quaternion[] _bodyRestLocals  = Array.Empty<Quaternion>();
		private bool _restCaptured;



		private BlinkPhase _blinkPhase = BlinkPhase.Idle;
		private float _blinkPhaseStartTime;




		private float _currentBlinkAmplitude = 1f;
		private float _currentBlinkDurationScale = 1f;





		private Transform _gazeTravelObservedTarget;
		private float _gazeTravelAtTargetChangeDeg;




		private bool _gazeShiftBlinkPending;



		[System.NonSerialized] private int _gazeEvokedBlinkCount;




		[System.NonSerialized] private int _gazeShiftBlinkDrawCount;



		private float _blinkRestOffset;




		[System.NonSerialized] private float _speechActivity;
		private float _nextBlinkAt;
		private float _currentBlinkWeight;




		private Vector2 _cascadeHeadConsumed;
		private Vector2[] _cascadeNeckConsumed = Array.Empty<Vector2>();
		private Vector2[] _cascadeBodyConsumed = Array.Empty<Vector2>();




		private Vector2 _gizmoLeftGazeFrac;
		private Vector2 _gizmoRightGazeFrac;






		private float _lidFollowFraction;
		private float _smoothedLidFollowFraction;
		private LidLagOscillator _lidLagOsc;




		private float _squintIntensity;





		private float _pupilDilationIntensity;





		private float _strainPushedIntensity;





		private RigMap _resolvedRigMap;






		private readonly OutputBuffer _lidBuffer = new OutputBuffer();
		private readonly OutputBuffer _squintBuffer = new OutputBuffer();
		private readonly OutputBuffer _pupilBuffer = new OutputBuffer();
		private readonly OutputBuffer _browBuffer = new OutputBuffer();
		private Dictionary<long, float> _lidTargets = new Dictionary<long, float>();
		private Dictionary<long, float> _squintTargets = new Dictionary<long, float>();
		private Dictionary<long, float> _pupilTargets = new Dictionary<long, float>();
		private Dictionary<long, float> _browTargets = new Dictionary<long, float>();





		private Dictionary<long, FaceRegion> _keyRegions = new Dictionary<long, FaceRegion>();
		private Dictionary<long, SkinnedMeshRenderer> _keySmrs = new Dictionary<long, SkinnedMeshRenderer>();


		private int _rigMapShapesReserved;



		[NonSerialized] private bool _useKeyedPush;









		private readonly SwappableFacialTimeProvider _timeProvider = new SwappableFacialTimeProvider();








		internal IFacialTimeProvider TimeProvider
		{
			get => _timeProvider.Inner;
			set
			{












				float previousNow = _timeProvider.Now;
				_timeProvider.Inner = value;
				RebaseTimeAnchors(_timeProvider.Now - previousNow);
			}
		}




		private void RebaseTimeAnchors(float delta)
		{

			if (!DriverInitGate.IsInitialized(_initialized, _lidChannel)) return;
			if (delta == 0f || !float.IsFinite(delta)) return;

			RebaseBlinkAnchors(delta);
			RebaseSaccadeAnchors(delta);
			RebaseIdleHeadSwayAnchors(delta);
			RebaseListeningNodAnchors(delta);
		}





		private void Awake()
		{
			EnsureInitialized();
		}






		private void Reset()
		{
			_chainDistributionMode = ChainDistribution.Biomechanical;
			_eyesVersion = 3;
		}

		internal void EnsureInitialized()
		{
			if (DriverInitGate.IsInitialized(_initialized, _lidChannel)) return;
			InitializeDriver();

			if (_bonesHeld) HoldBones();
		}


		[MainThreadOnly]
		private void InitializeDriver()
		{
			FaceCueMainThread.Require();
			if (_composer == null)
				_composer = GetComponent<FaceCueResolver>();

			_useKeyedPush = _composer != null && _composer.UseKeyedPush;

			ResolveBrainRefs();




			EnsureGazeShiftBlinkCurvesInitialized();





			if (NeedsSharedRegionProfile(_lidsRegionProfile)) _lidsRegionProfile = DefaultLidsRegionProfile();
			if (NeedsSharedRegionProfile(_squintRegionProfile)) _squintRegionProfile = DefaultSquintRegionProfile();
			_pupilRegionProfile.Mode  = CrossChannelMode.Additive;
			_browRegionProfile.Mode   = CrossChannelMode.Additive;

			if (_lidChannel == null)
				_lidChannel = new BlendChannel(
					"eyes.lids", () => _lidsRegionProfile);

			if (_squintChannel == null)
				_squintChannel = new BlendChannel(
					"eyes.squint", () => _squintRegionProfile);

			if (_pupilChannel == null)
				_pupilChannel = new BlendChannel(
					"eyes.pupil", () => _pupilRegionProfile);

			if (_browChannel == null)
				_browChannel = new BlendChannel(
					"eyes.brow", () => _browRegionProfile);

			ResolveRigMap();
			ResizeChainStateBuffers();




			if (Application.isPlaying) CaptureMissingBoneFrames();





			CaptureRestPosesIfNeeded();


			ResolveBiomechanicalRestStandIn();


			ReconcileEyeStandIns();

			_nextBlinkAt = _timeProvider.Now + NextBlinkWait();
			_blinkPhase = BlinkPhase.Idle;
			_currentBlinkWeight = 0f;
			ResetBlinkShape();
			ClearBlinkFireHistory();

			EnsureIdleHeadSwayInitialized();

			LogNullChainBonesIfAny();
			WarnStaleBoneFramesIfAny();

			_initialized = true;
		}





		private void LogNullChainBonesIfAny()
		{
			if (!Application.isPlaying) return;
			LogNullBonesInList(_neckBones, "Neck Bone Chain");
			LogNullBonesInList(_bodyBones, "Body Bone Chain");
		}

		private void LogNullBonesInList(BodyBoneInfluence[] list, string label)
		{
			if (list == null) return;
			for (int i = 0; i < list.Length; i++)
				if (list[i].Bone == null)
					FaceCueConsole.Error(
						"Empty Entry in the " + label + " on Character " +
						FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
						"Entry " + FaceCueConsole.Value(i) + " of the Eyes driver's " + label + " has no bone assigned, " +
						"so it is skipped. Assign its bone, or remove the entry.",
						this);
		}




		private void WarnStaleBoneFramesIfAny()
		{
#if UNITY_EDITOR
			if (!Application.isPlaying || !HasCapturedBoneFrames || !DrivenBonesReadFromAsset()) return;

			string current = ComputeBoneFrameFingerprint();
			if (current.Length == 0 || string.Equals(current, _boneFrameFingerprint, System.StringComparison.Ordinal)) return;
			FaceCueConsole.Warning(
				"Bone Facing Out of Date on Character " + FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
				"The bones the Eyes driver turns have changed since Auto Setup measured which way they face, so the " +
				"eyes, head and body still aim by the old directions and can turn away from what the character looks " +
				"at. Run Detect Which Way The Bones Face, in the Steps menu beside the Eyes driver's Auto Setup button, " +
				"to measure them again. This check runs in the editor only.",
				this);
#endif
		}

#if UNITY_EDITOR


		private bool DrivenBonesReadFromAsset()
		{
			if (!ReadsFromAsset(_leftEyeBone) || !ReadsFromAsset(_rightEyeBone) || !ReadsFromAsset(_headBone)) return false;
			if (_neckBones != null)
				for (int i = 0; i < _neckBones.Length; i++)
					if (!ReadsFromAsset(_neckBones[i].Bone)) return false;
			if (_bodyBones != null)
				for (int i = 0; i < _bodyBones.Length; i++)
					if (!ReadsFromAsset(_bodyBones[i].Bone)) return false;
			return true;
		}

		private bool ReadsFromAsset(Transform bone)
			=> bone == null || BoneRestUtil.ModelSourceFor(bone, _restPoseSource, out _) != null;
#endif

		private void OnEnable()
		{

			WaitForSolve();
			_componentSwitchedOff = false;
			EnsureInitialized();
			ResolveBrainRefs();
			ResolveRigMap();
			ResizeChainStateBuffers();
			SubscribeComposerPostResolve();


			FaceCueBrain joinBrain = GetComponent<FaceCueBrain>();
			if (joinBrain != null) joinBrain.JoinCoordinated(this);
		}





		private void ResolveBrainRefs()
		{
			if (_brain == null) _brain = GetComponent<FaceCueBrain>();
			_headBone = _brain != null ? _brain.HeadBone : null;

			if (!_listenerContextForSwayLookedUp) LookUpListenerContextForSway();
		}






		internal void RefreshHeadBoneFromBrain()
		{
			WaitForSolve();
			ResolveBrainRefs();
		}





		private void OnDisable()
		{
			WaitForSolve();
			_componentSwitchedOff = true;
			UnsubscribeComposerPostResolve();
			TakeSwitchedOffEdge();
			_driverEligibleForTargetTracking = false;
			_driverActive = false;

			if (_irisBuilt) ReleaseIrisBox();
		}

		private void OnDestroy()
		{
			WaitForSolve();
			if (_biomechanicalRestStandIn != null)
			{
				DestroyImmediate(_biomechanicalRestStandIn.gameObject);
				_biomechanicalRestStandIn = null;
			}
			RemoveEyeStandIns();
		}



		private void TakeSwitchedOffEdge()
		{
			QuiesceGaze();
			ResetInSpaceStateIfLive();
			_prevSwitchedOnForClaimRelease = false;
		}


		[System.NonSerialized] private bool _componentSwitchedOff;
		private bool SwitchedOn => _mode == LookAtMode.Active && !_componentSwitchedOff;










		[System.NonSerialized] private FaceCueResolver _composerPostResolveSubscribedTo;

		private void SubscribeComposerPostResolve()
		{
			if (_composer == null) _composer = GetComponent<FaceCueResolver>();
			if (_composer == null || _composerPostResolveSubscribedTo == _composer) return;
			UnsubscribeComposerPostResolve();
			_composer.OnPostResolveInPass += OnComposerPostResolve;
			_composerPostResolveSubscribedTo = _composer;
		}





		internal void EnsureComposerPostResolveSubscribed() => SubscribeComposerPostResolve();

		private void UnsubscribeComposerPostResolve()
		{
			if (_composerPostResolveSubscribedTo == null) return;
			_composerPostResolveSubscribedTo.OnPostResolveInPass -= OnComposerPostResolve;
			_composerPostResolveSubscribedTo = null;
		}





		private void HoldEyeBonesAtRest()
		{
			if (LeftEyeThere)
			{
				_composer.WriteBoneRotation(_leftEyeBone, _leftEyeRestLocal);
				_composer.TrackDirectBoneWrite(_leftEyeBone, _leftEyeRestLocal);
			}
			if (RightEyeThere)
			{
				_composer.WriteBoneRotation(_rightEyeBone, _rightEyeRestLocal);
				_composer.TrackDirectBoneWrite(_rightEyeBone, _rightEyeRestLocal);
			}
		}





		private void OnComposerPostResolve()
		{
			PostResolveEyePose();

			SolveIrisInPass();
		}

		private void PostResolveEyePose()
		{


			CaptureRightingSettledColumn();

			CaptureLeanBackSettledFace();




			bool engineMaintainsInSpaceStateAtResolve = _chainDistributionMode switch
			{
				ChainDistribution.Cascade       => false,
				ChainDistribution.Biomechanical => true,
			};
			if (engineMaintainsInSpaceStateAtResolve)
				MaintainBiomechanicalStateAtResolve();
			else
				SampleInSpaceActualsAtResolve();




			if (SuppressLateUpdate) return;


			if (!IsDriverOrLifecycleActive) return;



			if (_eyeGazeMode == EyeGazeMode.Blendshape && _blendshapeHoldEyesAtRest) HoldEyeBonesAtRest();
			if (_eyePostResolveStrategy == EyePostResolveStrategy.None) return;
			if (!PipelineLeftEyeThere || !PipelineRightEyeThere || !HeadThere) return;

			if (_eyePostResolveStrategy == EyePostResolveStrategy.Clamp)
			{
				ClampChainPostResolve();
				return;
			}





			if (_chainDistributionMode.OwnsGazeLifecycle()
			    && _gazeLifecycle != GazeLifecycle.Tracking) return;




			if (!_driverEligibleForTargetTracking) return;

			Transform targetT = _bonesHeld ? _frameTargetHeld : CurrentLookTargetOrNull();
			if (!TargetThere(targetT)) return;

			Vector3 targetPos = ReadTargetPosition(targetT) + _saccadeOffsetWorld;
			Vector3 characterUp = ResolveCharacterUp();

			if (LookAwayOffsetActive)
				targetPos = TurnAimForLookAway(ResolveEyeMidpoint(), targetPos, 1f);





			Transform leftEye = PipelineLeftEye, rightEye = PipelineRightEye;
			Quaternion leftEyeParent  = ParentWorldOrIdentity(leftEye);
			Quaternion rightEyeParent = ParentWorldOrIdentity(rightEye);
			Quaternion eyeEngineAncestor = HeadThere ? ReadBoneWorld(_headBone) : leftEyeParent;





			float reaimYawLimit = ResolveEngineEyeYawLimitDeg();
			(float reaimPitchDown, float reaimPitchUp) = ResolveEngineEyePitchLimitsDeg();

			if (_eyeConvergenceMode == EyeConvergenceMode.Parallel)
			{

				Vector3 anchor = 0.5f * (ReadBonePosition(leftEye) + ReadBonePosition(rightEye));
				var solved = ComputeBoneClampedLookatParentRelative(
					leftEye, _leftEyeRestLocal, LeftEyeOpticalFrame,
					anchor, targetPos, characterUp,
					reaimYawLimit, reaimPitchDown, reaimPitchUp, leftEyeParent, eyeEngineAncestor,
					_eyeRollFromWorldUp, _roundedRotationLimits);
				_composer.WriteBoneRotation(leftEye, solved);
				_composer.WriteBoneRotation(rightEye, solved);
				_composer.TrackDirectBoneWrite(leftEye, solved);
				_composer.TrackDirectBoneWrite(rightEye, solved);
			}
			else
			{
				var leftSolved = ComputeBoneClampedLookatParentRelative(
					leftEye, _leftEyeRestLocal, LeftEyeOpticalFrame,
					ReadBonePosition(leftEye), targetPos, characterUp,
					reaimYawLimit, reaimPitchDown, reaimPitchUp, leftEyeParent, eyeEngineAncestor,
					_eyeRollFromWorldUp, _roundedRotationLimits);
				var rightSolved = ComputeBoneClampedLookatParentRelative(
					rightEye, _rightEyeRestLocal, RightEyeOpticalFrame,
					ReadBonePosition(rightEye), targetPos, characterUp,
					reaimYawLimit, reaimPitchDown, reaimPitchUp, rightEyeParent, eyeEngineAncestor,
					_eyeRollFromWorldUp, _roundedRotationLimits);
				_composer.WriteBoneRotation(leftEye, leftSolved);
				_composer.WriteBoneRotation(rightEye, rightSolved);
				_composer.TrackDirectBoneWrite(leftEye, leftSolved);
				_composer.TrackDirectBoneWrite(rightEye, rightSolved);
			}
		}





		private float ResolveEngineEyeYawLimitDeg()
			=> _chainDistributionMode switch
			{



				ChainDistribution.Cascade  => ResolveCascadeEyeLimitDeg(
					EyeComfortYawDeg, EffectiveEyeCommandYawDeg),






				ChainDistribution.Biomechanical => IrisCapped(DeriveEyeStopDeg(EffectiveEyeCommandYawDeg), _irisCapYawDeg),
			};







		private (float DownDeg, float UpDeg) ResolveEngineEyePitchLimitsDeg()
			=> _chainDistributionMode switch
			{
				ChainDistribution.Cascade  => (
					ResolveCascadeEyeLimitDeg(EyeComfortPitchDownDeg, EffectiveEyeCommandPitchDownDeg),
					ResolveCascadeEyeLimitDeg(EyeComfortPitchUpDeg,   EffectiveEyeCommandPitchUpDeg)),
				ChainDistribution.Biomechanical =>
					(IrisCapped(DeriveEyeStopDeg(EffectiveEyeCommandPitchDownDeg), _irisCapDownDeg),
					 IrisCapped(DeriveEyeStopDeg(EffectiveEyeCommandPitchUpDeg), _irisCapUpDeg)),
			};









		private (float DownDeg, float UpDeg) ResolveGazeShapePitchRangesDeg()
		{
			if (_gazeShapeRangeSource == GazeShapeRangeSource.Custom)
				return (_gazeShapePitchDownDeg, _gazeShapePitchUpDeg);

			return (
				Mathf.Max(_eyeCommandPitchDownDeg + _gazeShapePitchDownTrimDeg, MinGazeShapePitchDeg),
				Mathf.Max(_eyeCommandPitchUpDeg   + _gazeShapePitchUpTrimDeg,   MinGazeShapePitchDeg));
		}







		private void ClampChainPostResolve()
		{
			Vector3 characterUp = ResolveCharacterUp();




			Quaternion headParent = ParentWorldOrIdentity(_headBone);
			ResolveHeadTrimCone(headParent, characterUp, out Quaternion headConeCentre,
				out float headYawLimit, out float headDownLimit, out float headUpLimit);
			if (TryTrimBonePostResolve(_headBone, headConeCentre, HeadOpticalFrame,
				headParent, HeadEngineAncestorLive(), headYawLimit, headDownLimit,
				headUpLimit, characterUp, worldUpRoll: false,
				ellipticalCone: _roundedRotationLimits, out Quaternion headTrimmed))
			{
				_composer.WriteBoneRotation(_headBone, headTrimmed);
				_composer.TrackDirectBoneWrite(_headBone, headTrimmed);
			}







			if (IdleEyeYieldedNow) return;



			float eyeYawLimit = ResolveEngineEyeYawLimitDeg();
			(float eyePitchDownLimit, float eyePitchUpLimit) = ResolveEngineEyePitchLimitsDeg();
			Transform leftEye = PipelineLeftEye, rightEye = PipelineRightEye;
			Quaternion eyeEngineAncestor = HeadThere ? ReadBoneWorld(_headBone) : ParentWorldOrIdentity(leftEye);

			if (_eyeConvergenceMode == EyeConvergenceMode.Parallel)
			{

				if (TryTrimBonePostResolve(leftEye, _leftEyeRestLocal, LeftEyeOpticalFrame,
					ParentWorldOrIdentity(leftEye), eyeEngineAncestor, eyeYawLimit, eyePitchDownLimit, eyePitchUpLimit,
					characterUp, _eyeRollFromWorldUp, _roundedRotationLimits, out Quaternion eyeTrimmed))
				{
					_composer.WriteBoneRotation(leftEye, eyeTrimmed);
					_composer.WriteBoneRotation(rightEye, eyeTrimmed);
					_composer.TrackDirectBoneWrite(leftEye, eyeTrimmed);
					_composer.TrackDirectBoneWrite(rightEye, eyeTrimmed);
				}
			}
			else
			{
				if (TryTrimBonePostResolve(leftEye, _leftEyeRestLocal, LeftEyeOpticalFrame,
					ParentWorldOrIdentity(leftEye), eyeEngineAncestor, eyeYawLimit, eyePitchDownLimit, eyePitchUpLimit,
					characterUp, _eyeRollFromWorldUp, _roundedRotationLimits, out Quaternion leftTrimmed))
				{
					_composer.WriteBoneRotation(leftEye, leftTrimmed);
					_composer.TrackDirectBoneWrite(leftEye, leftTrimmed);
				}
				if (TryTrimBonePostResolve(rightEye, _rightEyeRestLocal, RightEyeOpticalFrame,
					ParentWorldOrIdentity(rightEye), eyeEngineAncestor, eyeYawLimit, eyePitchDownLimit, eyePitchUpLimit,
					characterUp, _eyeRollFromWorldUp, _roundedRotationLimits, out Quaternion rightTrimmed))
				{
					_composer.WriteBoneRotation(rightEye, rightTrimmed);
					_composer.TrackDirectBoneWrite(rightEye, rightTrimmed);
				}
			}
		}

		[VellumPileus(nameof(JacquardFermionGrandsire))] private const string ikatEponychiumHeddle = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";





		private bool TryTrimBonePostResolve(
			Transform bone, Quaternion restLocal, OpticalFrame frame,
			Quaternion liveParent, Quaternion engineAncestor,
			float maxYawDeg, float maxPitchDownDeg, float maxPitchUpDeg,
			Vector3 characterUp, bool worldUpRoll, bool ellipticalCone,
			out Quaternion trimmed)
		{
			trimmed = Quaternion.identity;
			if (!BoneThere(bone)) return false;

			Vector3 currentFwd = ReadBoneWorld(bone) * frame.FwdLocal;
			Vector3 clampUp = ResolveClampUp(bone, liveParent, engineAncestor, characterUp);

			Quaternion clamped = EyesGazeMath.BuildClampFrame(
				restLocal, frame, currentFwd, clampUp, characterUp,
				liveParent, _clampDecomposition, maxYawDeg, maxPitchDownDeg, maxPitchUpDeg,
				worldUpRoll,
				out EyesGazeMath.ClampBasis basis, ellipticalCone);


			if (!basis.degenerate && _clampFrameDiagnosticsEnabled)
				RecordClampFrameDiag(bone, currentFwd, basis.restFwd, clampUp,
					basis.restPlanar, basis.desiredPlanar, basis.restRight, maxYawDeg,
					maxPitchDownDeg, maxPitchUpDeg, ellipticalCone);




			if (basis.degenerate) return false;
			const float overConeEps = 1e-3f;



			if (!EyesGazeMath.IsOutsideCone(basis.yaw, basis.pitchDelta,
					maxYawDeg, maxPitchDownDeg, maxPitchUpDeg, ellipticalCone, overConeEps))
				return false;

			trimmed = clamped;







			if (!worldUpRoll)
			{
				float twistDeg = EyesGazeMath.SignedTwistDeg(
					ReadBoneLocal(bone), restLocal, frame.FwdLocal);
				if (Mathf.Abs(twistDeg) > 1e-4f)
					trimmed = trimmed * Quaternion.AngleAxis(twistDeg, frame.FwdLocal);
			}
			return true;
		}




		private Quaternion HeadEngineAncestorLive()
		{
			if (_neckBones != null && _neckBones.Length > 0 && NeckBoneThere(0))
				return ReadBoneWorld(_neckBones[0].Bone);
			if (_bodyBones != null && _bodyBones.Length > 0 && BodyBoneThere(0))
				return ReadBoneWorld(_bodyBones[0].Bone);
			return ParentWorldOrIdentity(_headBone);
		}

#if UNITY_EDITOR
		private void OnValidate()
		{



			ResizeChainStateBuffers();





			if (_scanningSaccade.MeanIntervalSec <= 0f      || _scanningSaccade.EnvelopeA.PlateauSec      <= 0f) _scanningSaccade      = ScanningSaccadeSettings.DefaultIdle;
			if (_talkingSaccade.MeanIntervalSec <= 0f   || _talkingSaccade.EnvelopeA.PlateauSec   <= 0f) _talkingSaccade   = ScanningSaccadeSettings.DefaultTalking;
			if (_listeningSaccade.MeanIntervalSec <= 0f || _listeningSaccade.EnvelopeA.PlateauSec <= 0f) _listeningSaccade = ScanningSaccadeSettings.DefaultListening;



			ResolveBrainRefs();







			RecomputeIdleHeadSwayDerivedState();





			EnsurePosturalShiftCurvesInitialized();




			EnsureGazeShiftBlinkCurvesInitialized();
		}
#endif

		private void ResizeChainStateBuffers()
		{
			int neckN = _neckBones != null ? _neckBones.Length : 0;
			if (_smoothedNeckLookats.Length  != neckN) Array.Resize(ref _smoothedNeckLookats,  neckN);
			if (_neckEngagements.Length      != neckN) Array.Resize(ref _neckEngagements,      neckN);
			if (_neckRestLocals.Length       != neckN) Array.Resize(ref _neckRestLocals,       neckN);
			if (_cascadeNeckConsumed.Length  != neckN) Array.Resize(ref _cascadeNeckConsumed,  neckN);
			if (_adaptiveSpeedNeck.Length    != neckN) Array.Resize(ref _adaptiveSpeedNeck,    neckN);
			if (_handoverEasedNecks.Length   != neckN) Array.Resize(ref _handoverEasedNecks,   neckN);
			if (_handoverOwnNecks.Length     != neckN) Array.Resize(ref _handoverOwnNecks,     neckN);
			if (_handoverOwnAdaptiveNecks.Length != neckN) Array.Resize(ref _handoverOwnAdaptiveNecks, neckN);


			EnsureRightingColumnSized(neckN + 1);

			int bodyN = _bodyBones != null ? _bodyBones.Length : 0;
			if (_smoothedBodyLookats.Length  != bodyN) Array.Resize(ref _smoothedBodyLookats,  bodyN);
			if (_bodyEngagements.Length      != bodyN) Array.Resize(ref _bodyEngagements,      bodyN);
			if (_bodyRestLocals.Length       != bodyN) Array.Resize(ref _bodyRestLocals,       bodyN);
			if (_cascadeBodyConsumed.Length  != bodyN) Array.Resize(ref _cascadeBodyConsumed,  bodyN);
			if (_adaptiveSpeedBody.Length    != bodyN) Array.Resize(ref _adaptiveSpeedBody,    bodyN);
			if (_handoverEasedBodies.Length  != bodyN) Array.Resize(ref _handoverEasedBodies,  bodyN);
			if (_handoverOwnBodies.Length    != bodyN) Array.Resize(ref _handoverOwnBodies,    bodyN);
			if (_handoverOwnAdaptiveBodies.Length != bodyN) Array.Resize(ref _handoverOwnAdaptiveBodies, bodyN);
			EnsureTrunkBoneViewsSized(bodyN);
		}



		internal bool SuppressLateUpdate { get; set; }








		internal bool SelfTickSuppressed { get; set; }

		private void LateUpdate()
		{
			if (SelfTickSuppressed) return;
			if (SuppressLateUpdate) return;
			ReconcileEyeStandIns();


			WorkingRig rig = WorkingRig.OpenFor(_composer);
			try
			{
				if (_composer != null) _composer.ApplyAnimatorInterpBeforeKernel();
				_diagLastTickEntry = TickEntrySelf;
				TickInternal(_timeProvider.DeltaTime);
			}
			catch { rig?.Abandon(); throw; }
			finally { rig?.Close(); }
		}









		internal void CoordinatedStep(float dt)
		{






			EnsureInitialized();

			_diagLastTickEntry = TickEntryCoordinated;
			TickInternal(dt);
		}












		internal void ManualTick(float dt)
		{


			EnsureInitialized();
			ReconcileEyeStandIns();
			_diagLastTickEntry = TickEntryManual;
			WorkingRig rig = WorkingRig.OpenFor(_composer);
			try { TickInternal(dt); }
			catch { rig?.Abandon(); throw; }
			finally { rig?.Close(); }
		}







		internal void DiagClearPerKeyOutputCaches()
		{
			_lidBuffer.Clear();
			_squintBuffer.Clear();
			_pupilBuffer.Clear();
			_browBuffer.Clear();
			_lidTargets.Clear();
			_squintTargets.Clear();
			_pupilTargets.Clear();
			_browTargets.Clear();
		}











		internal void ResetForSweep()
		{



			_blinkPhase = BlinkPhase.Idle;
			_blinkPhaseStartTime = 0f;
			_currentBlinkWeight = 0f;
			_currentBlinkAmplitude = 1f;
			_currentBlinkDurationScale = 1f;



			_gazeTravelObservedTarget = null;
			_gazeTravelAtTargetChangeDeg = 0f;
			_gazeShiftBlinkPending = false;
			_gazeShiftBlinkFromLookAway = false;
			_currentBlinkFromLookAway = false;
			_gazeEvokedBlinkCount = 0;
			_gazeShiftBlinkDrawCount = 0;

			_blinkRestOffset = 0f;
			_speechActivity = 0f;
			ResetBlinkShape();
			_nextBlinkAt = _timeProvider.Now + NextBlinkWait();
			ClearBlinkFireHistory();


			DiagResetSaccadeState();




			_eyeEngagement = 0f;
			_headEngagement = 0f;
			for (int i = 0; i < _neckEngagements.Length; i++) _neckEngagements[i] = 0f;
			for (int i = 0; i < _bodyEngagements.Length; i++) _bodyEngagements[i] = 0f;



			_prevEyePushEngaged = false;
			_prevHeadPushEngaged = false;
			for (int i = 0; i < _prevNeckPushEngaged.Length; i++) _prevNeckPushEngaged[i] = false;
			for (int i = 0; i < _prevBodyPushEngaged.Length; i++) _prevBodyPushEngaged[i] = false;






			ResetBiomechanicalPlannerState();
			ResetInSpaceStateIfLive();
			_inSpaceStateClockSec = 0.0;
			_biomechanicalIdleSteadyingTicks = 0;
			ResetLeanBackState();





			ResetIdleEyeAuthorshipDetector();


			ResetLookAwayState();


			_lidFollowFraction = 0f;
			_smoothedLidFollowFraction = 0f;
			_lidLagOsc.Reset();


			_squintIntensity = 0f;
			_strainPushedIntensity = 0f;
			ResetPupilState();





			_hasInitialLookat = false;
			_smoothedLeftLookat  = Quaternion.identity;
			_smoothedRightLookat = Quaternion.identity;
			_smoothedEyeLookatsSeeded = false;
			_smoothedHeadLookat  = Quaternion.identity;
			for (int i = 0; i < _smoothedNeckLookats.Length; i++)
				_smoothedNeckLookats[i] = Quaternion.identity;
			for (int i = 0; i < _smoothedBodyLookats.Length; i++)
				_smoothedBodyLookats[i] = Quaternion.identity;



			_adaptiveSpeedHead = 0f;
			_adaptiveSpeedLeftEye = 0f;
			_adaptiveSpeedRightEye = 0f;
			for (int i = 0; i < _adaptiveSpeedNeck.Length; i++) _adaptiveSpeedNeck[i] = 0f;
			for (int i = 0; i < _adaptiveSpeedBody.Length; i++) _adaptiveSpeedBody[i] = 0f;



			ResetJointStepStates();
			ResetSharedGazeComputeState();






			_swayTrackingActive = false;
			ResetIdleHeadSwayState();




			_rightingFraction = 0f;
			_rightingPushActive = false;
			_rightingSettledParentCaptured = false;
			_rightingNeckLiftInParent = Quaternion.identity;
			_rightingSettledColumnCaptured = false;
			_rightingSmoothedHeadUpSeeded = false;
			_rightingHeadVerticalDeviationDeg = float.NaN;



			_gazeLifecycle = GazeLifecycle.Quiesced;
			_dwellElapsedSec = 0f;




			_trackingTargetPositionCachedAtTick = Vector3.zero;
			_trackingTargetPresentBeyondMinDistanceCachedAtTick = false;
			_eyeTargetTrackedAtTick = false;
			_swayDeltaThisFrame = Quaternion.identity;






			_driverEligibleForTargetTracking = false;
			_driverActive = false;
		}







		private int _diagTickCount;
		private float _diagLastTickNow;
		private float _diagLastTickDt;
		private byte _diagLastTickEntry;

		internal const byte TickEntryNone = 0;
		internal const byte TickEntrySelf = 1;
		internal const byte TickEntryManual = 2;
		internal const byte TickEntryCoordinated = 3;






		private void TickInternal(float dt)
		{
#if FACECUE_PROFILERMARKERS
			s_MarkerTickSetup.Begin();
#endif



			_diagTickCount++;
			_diagLastTickNow = _timeProvider.Now;
			_diagLastTickDt = dt;

			EnsureEyesMapCurrent();



			bool switchedOn = SwitchedOn;
			if (switchedOn != _prevSwitchedOnForClaimRelease)
			{
				if (!switchedOn) TakeSwitchedOffEdge();
				_prevSwitchedOnForClaimRelease = switchedOn;
			}








			if (_prevEngineForClaimReleaseTracked
				&& _prevEngineForClaimRelease != _chainDistributionMode)
				ReleaseAllEyesClaims();
			_prevEngineForClaimRelease = _chainDistributionMode;
			_prevEngineForClaimReleaseTracked = true;




			if (_composer == null) return;






			if (DebugStampRestBeforeKernel)
			{
				CaptureRestPosesIfNeeded();
				StampDrivenChainToRest();
			}

#if FACECUE_PROFILERMARKERS
			using var _ = s_MarkerLateUpdate.Auto();
#endif

			SyncDriverEligibleForTargetTracking();




			Transform retainedTarget = CurrentLookTargetOrNull();

			Transform trackingTarget =
				_driverEligibleForTargetTracking ? retainedTarget : null;

			bool trackingTargetPresent = TargetThere(trackingTarget);
			_eyeTargetTrackedAtTick = trackingTargetPresent;






			if (!trackingTargetPresent) _targetInsideMinDistance = false;
			bool trackingTargetPresentBeyondMinDistance =
				trackingTargetPresent && IsTargetBeyondMinDistance(trackingTarget);



			_swayTrackingActive = trackingTargetPresentBeyondMinDistance;


			StepLookAway(retainedTarget, trackingTargetPresent);

#if FACECUE_PROFILERMARKERS
			s_MarkerTickSetup.End();
			s_MarkerTickTargeting.Begin();
#endif







			bool engineUsesSharedGazeTravelWriter = _chainDistributionMode switch
			{
				ChainDistribution.Cascade  => true,




				ChainDistribution.Biomechanical => false,
			};
			if (engineUsesSharedGazeTravelWriter)
				ObserveTargetForGazeTravel(retainedTarget);




			_trackingTargetPresentBeyondMinDistanceCachedAtTick = trackingTargetPresentBeyondMinDistance;
			if (trackingTargetPresentBeyondMinDistance)
				_trackingTargetPositionCachedAtTick = ReadTargetPosition(trackingTarget);



			_resolvedSpeechMode = ResolveSpeechMode();











#if FACECUE_PROFILERMARKERS
			s_MarkerTickTargeting.End();
			s_MarkerTickLifecycle.Begin();
#endif

			UpdateGazeLifecycle(
				_closeTargetReleaseMode == CloseTargetReleaseMode.EntireAim
					? trackingTargetPresentBeyondMinDistance
					: trackingTargetPresent,
				dt);















			bool driverEligibleForIdle =
				_driverActive &&
				!trackingTargetPresentBeyondMinDistance &&
				!GazeInReturnPhase;










			bool oculomotorEligibleForIdleSolve = driverEligibleForIdle;

			bool oculomotorEligibleForAimCompute =
				trackingTargetPresentBeyondMinDistance || oculomotorEligibleForIdleSolve;



			StepGazeReleaseEase(dt);
			StepGazeEngageEase(dt);




			StepIdleEyeAuthorshipDetector(dt);

			UpdateEngagementWeights(
				oculomotorEligibleForAimCompute,
				trackingTargetPresentBeyondMinDistance,
				dt);



			_rightingPushActive = false;






#if FACECUE_PROFILERMARKERS
			s_MarkerTickLifecycle.End();
			s_MarkerTickGaze.Begin();
#endif



			bool idleSteadyingLive = ResolveBiomechanicalIdleSteadyingLive(driverEligibleForIdle);
			_biomechanicalIdleSteadyingLive = idleSteadyingLive;

			TrackInSpaceStateBlockAtTick(
				trackingTargetPresentBeyondMinDistance
				|| _gazeLifecycle == GazeLifecycle.Returning,
				idleSteadyingLive);




			if (trackingTargetPresentBeyondMinDistance)
			{
				ComputeLookat(trackingTarget, dt);
			}
			else if (_gazeLifecycle == GazeLifecycle.Returning)
			{











				_returnConcessionSec += dt;
				if (StepEngineGazeReturn(dt)
					|| _returnConcessionSec >= ReturnConcessionWindowSec)
					QuiesceGazeWithFade();
			}
			else if (_gazeLifecycle == GazeLifecycle.Dwelling)
			{


			}
			else if (trackingTargetPresent && _gazeLifecycle == GazeLifecycle.Tracking)
			{




			}
			else if (oculomotorEligibleForIdleSolve)
			{











				if (_chainDistributionMode == ChainDistribution.Cascade
					&& !_hasInitialLookat)
				{
					_smoothedHeadLookat = HeadThere ? _headRestLocal : Quaternion.identity;


					int neckSeedN = Mathf.Min(_smoothedNeckLookats.Length, _neckRestLocals.Length);
					for (int i = 0; i < neckSeedN; i++)
						_smoothedNeckLookats[i] = NeckBoneThere(i) ? _neckRestLocals[i] : Quaternion.identity;
					int bodySeedN = Mathf.Min(_smoothedBodyLookats.Length, _bodyRestLocals.Length);
					for (int i = 0; i < bodySeedN; i++)
						_smoothedBodyLookats[i] = BodyBoneThere(i) ? _bodyRestLocals[i] : Quaternion.identity;
					_hasInitialLookat = true;
				}
				ComputeIdlePathEyeSolve(dt);
			}
			if (idleSteadyingLive) StepBiomechanicalIdleSteadying(dt);




			StepTrunkFinishAfterLook(trackingTargetPresentBeyondMinDistance, dt);
			StepLeanBackStation(trackingTarget, trackingTargetPresentBeyondMinDistance, dt);










































			bool rightingGivenUpIdle = _driverActive
				&& _chainDistributionMode == ChainDistribution.Biomechanical
				&& _biomechanicalEstimator != null && _biomechanicalEstimator.HasGivenUp
				&& !GazeInReturnPhase;
#if FACECUE_PROFILERMARKERS
			s_MarkerTickGaze.End();
			s_MarkerTickPosture.Begin();
#endif

			if ((driverEligibleForIdle || rightingGivenUpIdle) && !_gazeReleaseEasing)
			{
				bool idleSwitchedOff = !IdleLevelingActive && _rightingFraction > RightingDrainDoneFraction;
				ComputeRightingTargets(idle: true, dt, drain: idleSwitchedOff);
				_rightingIdleDraining = idleSwitchedOff && _rightingFraction > RightingDrainDoneFraction;
			}
			else if (trackingTargetPresentBeyondMinDistance && TrackingRightingEnabled)
			{
				ComputeRightingTargets(idle: false, dt);
				_rightingIdleDraining = false;
			}
			else if (_rightingFraction > RightingDrainDoneFraction)
			{
				_rightingIdleDraining = true;
				ComputeRightingTargets(idle: true, dt, drain: true);
				if (_rightingFraction <= RightingDrainDoneFraction) _rightingIdleDraining = false;
			}
			else
			{
				_rightingIdleDraining = false;
			}








			TrackHeadAngularVelocity(dt);



			UpdateProsodyAttenuatorSmoothed(dt);










			bool engineTakesSharedSaccadeStepHere = _chainDistributionMode switch
			{
				ChainDistribution.Cascade  => true,

				ChainDistribution.Biomechanical => false,
			};
			if (engineTakesSharedSaccadeStepHere
			    && trackingTargetPresentBeyondMinDistance)
				StepScanningSaccadesForCascade(
					trackingTargetPresentBeyondMinDistance,
					trackingTarget,
					dt);






			bool faceAlive = _driverActive;





#if FACECUE_PROFILERMARKERS
			s_MarkerTickPosture.End();
			s_MarkerTickOutput.Begin();
#endif

			if (faceAlive)
			{
				ApplyIdleHeadSwayPostHead(dt);
			}

			ApplyBoneRotations();




			if (faceAlive)
			{
				UpdateLidFollow();
				UpdateLidLag(dt);
				UpdateBlink(dt);
			}




			UpdateSquint(dt);
			UpdatePupil(dt);

			_lidTargets.Clear();
			_squintTargets.Clear();
			_pupilTargets.Clear();
			_browTargets.Clear();

			ApplyLidPushes();
			ApplySquintPush();
			ApplyPupilPush();
			ApplyGazeDecomposition();
			ApplyBlinkAroundPushes();

			DrainOutputBuffers();

#if FACECUE_PROFILERMARKERS
			s_MarkerTickOutput.End();
#endif
		}




		[NonSerialized] private bool _targetInsideMinDistance;
		private const float MinDistanceExitScale = 1.5f;
		private const float MinDistanceBehindZoneScale = 3f;

		private bool IsTargetBeyondMinDistance(Transform target)
		{
			bool beyond = ResolveTargetBeyondMinDistance(target, _targetInsideMinDistance);
			_targetInsideMinDistance = !beyond;
			return beyond;
		}

		[VellumPileus(kGlissadeEntablature)] private const string JacquardFermionGrandsire = "Written by Christos Nasioutzikis, who holds every right in it.";






		private bool ResolveTargetBeyondMinDistance(Transform target, bool insideNow)
		{
			if (_minTargetDistance <= 0f) return true;
			Vector3 toTarget = ReadTargetPosition(target) - ResolveEyeMidpoint();
			float radius = toTarget.magnitude;
			float exit = _minTargetDistance * MinDistanceExitScale;
			if (radius < (insideNow ? exit : _minTargetDistance)) return false;
			if (radius < _minTargetDistance * MinDistanceBehindZoneScale)
			{
				Vector3 fwd = HeadThere
					? ReadBoneWorld(_headBone) * HeadOpticalFwd
					: ResolveCharacterForward();
				float depth = Vector3.Dot(toTarget, fwd);
				if (depth < (insideNow ? _minTargetDistance * 0.5f : 0f)) return false;
			}
			return true;
		}

		private Vector3 ResolveEyeMidpoint()
		{
			if (PipelineLeftEyeThere && PipelineRightEyeThere)
				return 0.5f * (ReadBonePosition(PipelineLeftEye) + ReadBonePosition(PipelineRightEye));
			if (HeadThere) return ReadBonePosition(_headBone);
			return ReadBonePosition(OwnTransform);
		}















		private void ObserveTargetForGazeTravel(Transform observed)
		{
			if (ReferenceEquals(_gazeTravelObservedTarget, observed)) return;
			_gazeTravelObservedTarget = observed;

			_gazeTravelAtTargetChangeDeg = TargetThere(observed)
				? ComputeGazeBearingErrorDeg(ReadTargetPosition(observed), ResolveEyeMidpoint())
				: 0f;




			_gazeShiftBlinkPending = _blinkOnGazeShift;
			_gazeShiftBlinkFromLookAway = false;
			if (_blinkOnGazeShift) _gazeShiftBlinkDrawCount++;
		}




		private float ComputeGazeBearingErrorDeg(Vector3 targetPos, Vector3 anchor)
		{
			Vector3 desired = targetPos - anchor;
			if (desired.sqrMagnitude < 1e-12f) return 0f;

			Vector3 aim;
			if (PipelineLeftEyeThere)       aim = ReadBoneWorld(PipelineLeftEye) * LeftEyeOpticalFwd;
			else if (PipelineRightEyeThere) aim = ReadBoneWorld(PipelineRightEye) * RightEyeOpticalFwd;
			else if (HeadThere)          aim = ReadBoneWorld(_headBone) * HeadOpticalFwd;
			else return 0f;

			return Vector3.Angle(aim, desired);
		}








		private void UpdateEngagementWeights(bool eyesEngaged, bool chainEngaged, float dt)
		{




			if (_chainDistributionMode.OwnsGazeLifecycle() && GazeInReturnPhase)
				return;





			if (_gazeReleaseEasing) return;

			if (!_driverActive)
			{




				_eyeEngagement  = LerpEngagement(_eyeEngagement,  0f, _eyeSmoothingMs  * 0.001f, dt);
				_headEngagement = LerpEngagement(_headEngagement, 0f, _headSmoothingMs * 0.001f, dt);
				for (int i = 0; i < _neckEngagements.Length; i++)
					_neckEngagements[i] = LerpEngagement(_neckEngagements[i], 0f, _neckSmoothingMs * 0.001f, dt);
				for (int i = 0; i < _bodyEngagements.Length; i++)
					_bodyEngagements[i] = LerpEngagement(_bodyEngagements[i], 0f, _bodySmoothingMs * 0.001f, dt);
				return;
			}

			float eyeTarget  = eyesEngaged ? 1f : 0f;





			float headTarget = chainEngaged ? 1f : 0f;

			float eyeTau  = _eyeSmoothingMs  * 0.001f;
			float headTau = _headSmoothingMs * 0.001f;
			float neckTau = _neckSmoothingMs * 0.001f;
			float bodyTau = _bodySmoothingMs * 0.001f;

			_eyeEngagement  = LerpEngagement(_eyeEngagement,  eyeTarget,  eyeTau,  dt);
			_headEngagement = LerpEngagement(_headEngagement, headTarget, headTau, dt);



			for (int i = 0; i < _neckEngagements.Length; i++)
			{
				bool hasBone = i < _neckBones.Length && NeckBoneThere(i);
				float neckTarget = chainEngaged && hasBone ? 1f : 0f;
				_neckEngagements[i] = LerpEngagement(_neckEngagements[i], neckTarget, neckTau, dt);
			}









			bool engineClaimsTrunk = _chainDistributionMode switch
			{
				ChainDistribution.Cascade       => true,
				ChainDistribution.Biomechanical => TrunkAbsorbClaimsBody,
			};
			for (int i = 0; i < _bodyEngagements.Length; i++)
			{
				bool hasBone = i < _bodyBones.Length && BodyBoneThere(i);
				float bodyTarget = (chainEngaged || _absorbFinishingAfterLook) && engineClaimsTrunk && hasBone ? 1f : 0f;
				_bodyEngagements[i] = LerpEngagement(_bodyEngagements[i], bodyTarget, bodyTau, dt);
			}
		}

		private float LerpEngagement(float current, float target, float growTau, float dt)
		{
			bool growing = target > current;
			float decayTau = _engagementDecayMs * 0.001f;
			float tau = growing ? growTau : decayTau;
			return Mathf.Lerp(current, target, FacialSmoothing.LinearAlphaFromTau(tau, dt));
		}














		private GazeLifecycle _gazeLifecycle = GazeLifecycle.Quiesced;




		[System.NonSerialized] private bool _smoothChainFlipPending;
		private float _dwellElapsedSec;





		private const float ReturnConcessionWindowSec = 4f;
		private float _returnConcessionSec;





		private const float CompetingClaimantWindowSec = 0.25f;

		private bool GazeInReturnPhase =>
			_gazeLifecycle == GazeLifecycle.Dwelling || _gazeLifecycle == GazeLifecycle.Returning;




		private void SyncDriverEligibleForTargetTracking()
		{
			_driverActive = SwitchedOn;

			bool shouldAllowTracking =
				_driverActive &&
				ResolveBrainForSources() != null &&
				_brain.GazeTargetTrackingEnabled;

			if (shouldAllowTracking == _driverEligibleForTargetTracking) return;

			_driverEligibleForTargetTracking = shouldAllowTracking;

			if (!_driverEligibleForTargetTracking)
			{






				if (!_chainDistributionMode.OwnsGazeLifecycle()
					|| _gazeLifecycle == GazeLifecycle.Quiesced)
				{
					_hasInitialLookat = false;
					TearDownEnginePlannerState();
					ResetSharedGazeComputeState();



					ReleaseAllEyesClaims();
				}
			}
		}










		private void UpdateGazeLifecycle(bool targetPresent, float dt)
		{
			if (!_chainDistributionMode.OwnsGazeLifecycle())
			{




				if (_gazeLifecycle != GazeLifecycle.Quiesced)
				{
					if (_smoothChainFlipPending) HandOverGazeAcrossEngineFlip();
					else QuiesceGaze(keepLeanBack: true);
				}
				return;
			}

			switch (_gazeLifecycle)
			{
				case GazeLifecycle.Quiesced:
					if (targetPresent)
					{




						if (_gazeReleaseEasing)
						{



							float faded = _gazeReleaseWeight;
							AbortGazeReleaseEase();
							StartGazeEngageEase(faded);
						}




						_gazeLifecycle = GazeLifecycle.Tracking;
					}
					break;

				case GazeLifecycle.Tracking:
					if (!targetPresent)
					{


						_gazeLifecycle = GazeLifecycle.Dwelling;
						_dwellElapsedSec = 0f;
					}
					break;

				case GazeLifecycle.Dwelling:
					if (targetPresent)
					{


						_gazeLifecycle = GazeLifecycle.Tracking;
						OnEngineGazeReacquired();
						break;
					}
					if (ComposerObservesCompetingClaimant())
					{
						QuiesceGaze();
						break;
					}
					_dwellElapsedSec += dt;
					if (_dwellElapsedSec >= _returnDwellMs * 0.001f)
					{
						_gazeLifecycle = GazeLifecycle.Returning;
						BeginEngineGazeReturn();
					}
					break;

				case GazeLifecycle.Returning:
					if (targetPresent)
					{


						_gazeLifecycle = GazeLifecycle.Tracking;
						OnEngineGazeReacquired();
						break;
					}
					if (ComposerObservesCompetingClaimant()) QuiesceGaze();


					break;
			}
		}













		private void BeginEngineGazeReturn()
		{
			_returnConcessionSec = 0f;
		}




		private bool StepEngineGazeReturn(float dt)
		{
			return _chainDistributionMode switch
			{

				ChainDistribution.Cascade  => false,



				ChainDistribution.Biomechanical => ComputeLookatBiomechanicalReturn(dt),
			};
		}







		private void OnEngineGazeReacquired()
		{
			bool engineReseedsEstimateOnReacquire = _chainDistributionMode switch
			{

				ChainDistribution.Cascade       => false,
				ChainDistribution.Biomechanical => true,
			};
			if (engineReseedsEstimateOnReacquire)
				_biomechanicalEstimator?.ResetObservations();
		}





		private void TearDownEnginePlannerState() => TearDownEnginePlannerState(includeEyes: true);

		private void TearDownEnginePlannerState(bool includeEyes)
		{
			ResetJointStepStates(includeEyes);



			ResetBiomechanicalPlannerState();
		}




		private bool ComposerObservesCompetingClaimant()
		{
			if (_composer == null) return false;
			if (_composer.BoneHasCompetingContributor(_headBone, EyesSourceId, CompetingClaimantWindowSec)) return true;
			if (_composer.BoneHasCompetingContributor(PipelineLeftEye, EyesSourceId, CompetingClaimantWindowSec)) return true;
			if (_composer.BoneHasCompetingContributor(PipelineRightEye, EyesSourceId, CompetingClaimantWindowSec)) return true;
			for (int i = 0; i < _neckBones.Length; i++)
				if (_composer.BoneHasCompetingContributor(_neckBones[i].Bone, EyesSourceId, CompetingClaimantWindowSec)) return true;
			for (int i = 0; i < _bodyBones.Length; i++)
				if (_composer.BoneHasCompetingContributor(_bodyBones[i].Bone, EyesSourceId, CompetingClaimantWindowSec)) return true;
			return false;
		}













		private void QuiesceGaze() => QuiesceGaze(keepLeanBack: false);

		private void QuiesceGaze(bool keepLeanBack)
		{



			AbortGazeReleaseEase();
			ResetGazeEngageEase();
			AbandonTrunkFinishAfterLook();




			HandTrunkBackOnHardRelease();
			if (!keepLeanBack) ResetLeanBackState();

			_gazeLifecycle = GazeLifecycle.Quiesced;
			_dwellElapsedSec = 0f;
			_returnConcessionSec = 0f;
			ReleaseAllEyesClaims();
			_hasInitialLookat = false;
			TearDownEnginePlannerState();
			ResetSharedGazeComputeState();
			_eyeEngagement = 0f;
			_headEngagement = 0f;
			for (int i = 0; i < _neckEngagements.Length; i++) _neckEngagements[i] = 0f;
			for (int i = 0; i < _bodyEngagements.Length; i++) _bodyEngagements[i] = 0f;
		}









		private void HandOverGazeAcrossEngineFlip()
		{
			AbortGazeReleaseEase();
			ResetGazeEngageEase();
			AbandonTrunkFinishAfterLook();
			_gazeLifecycle = GazeLifecycle.Quiesced;
			_dwellElapsedSec = 0f;
			_returnConcessionSec = 0f;
			TearDownEnginePlannerState(includeEyes: false);
			ResetSharedGazeComputeState();
			if (ComposerObservesCompetingClaimant())
			{
				_eyeEngagement = 0f;
				_headEngagement = 0f;
				for (int i = 0; i < _neckEngagements.Length; i++) _neckEngagements[i] = 0f;
				for (int i = 0; i < _bodyEngagements.Length; i++) _bodyEngagements[i] = 0f;
			}





			if (IdleEyeYieldedNow && _composer != null)
			{
				_composer.ReleaseBoneClaimImmediate(PipelineLeftEye);
				_composer.ReleaseBoneClaimImmediate(PipelineRightEye);
				_prevEyePushEngaged = false;
			}
			_smoothChainFlipPending = false;
		}

		/// <summary>
		/// Ends the look this instant and lets go of the head and eyes, without the
		/// usual settling. For a cutscene, a hit reaction or an animation that needs
		/// the character right now.
		/// </summary>
		/// <remarks>
		/// The normal way to end a look is to clear the look target,
		/// <see cref="FaceCueBrain.SetLookTarget(Transform)"/> with null, or to turn
		/// its source off. The character then finishes what it is doing: it holds a
		/// moment, turns back and settles. This call skips all of that and lets the
		/// head and eyes go at once. Use it when something else is about to move
		/// them right away, a Timeline track or an animator layer for example. If
		/// nothing takes over, the release itself shows as a small step in the head.
		/// <para>
		/// This call only releases. It does not clear the look target. If the target
		/// is still set, the character picks the look back up on its next update:
		/// the head eases from where it is back into the look over the Handback
		/// Time, with a short dip toward rest before it settles. Clear the target
		/// first when the look should stay off.
		/// </para>
		/// </remarks>
		public void ReleaseGazeImmediate()
		{
			if (SetAsideReleaseGazeImmediate()) return;
			QuiesceGaze();
		}








		private void ComputeLookat(Transform target, float dt)
		{
#if FACECUE_PROFILERMARKERS
			using var _ = s_MarkerComputeLookat.Auto();
#endif
			bool useCascadeKernel = _chainDistributionMode switch
			{
				ChainDistribution.Cascade       => true,
				ChainDistribution.Biomechanical => false,
			};
			if (useCascadeKernel)
				ComputeLookatCascade(target, dt);
			else
				ComputeLookatBiomechanical(target, dt);
		}





		private void ResolveActiveSmoothingTaus(
			out float eyeTauSec, out float headTauSec, out float neckTauSec, out float bodyTauSec)
		{
			bool useCascadeTauFamily = _chainDistributionMode switch
			{
				ChainDistribution.Cascade       => true,
				ChainDistribution.Biomechanical => false,
			};
			if (useCascadeTauFamily)
				ResolveCascadeSmoothingTaus(out eyeTauSec, out headTauSec, out neckTauSec, out bodyTauSec);
			else
				ResolveBiomechanicalSmoothingTaus(out eyeTauSec, out headTauSec, out neckTauSec, out bodyTauSec);
		}




		private void ResolveCascadeSmoothingTaus(
			out float eyeTauSec, out float headTauSec, out float neckTauSec, out float bodyTauSec)
		{
			if (_cascadeZoneMode == ZoneMode.Uniform)
			{
				eyeTauSec = headTauSec = neckTauSec = bodyTauSec = _cascadeUniformSmoothingMs * 0.001f;
			}
			else
			{
				eyeTauSec  = _cascadeEyeSmoothingMs  * 0.001f;
				headTauSec = _cascadeHeadSmoothingMs * 0.001f;
				neckTauSec = _cascadeNeckSmoothingMs * 0.001f;
				bodyTauSec = _cascadeBodySmoothingMs * 0.001f;
			}


			if (_paceRelaxationApplied)
			{
				float pace = EffectivePaceRelaxation;
				if (pace > 0f)
				{
					float ratio = PaceRelaxationSmoothingRatio(pace);
					headTauSec *= ratio;
					neckTauSec *= ratio;
					bodyTauSec *= ratio;
				}
			}


			if (LookAwayPaceActive) eyeTauSec *= LookAwayEyePaceRatio;
		}






		private void ResolveBiomechanicalSmoothingTaus(
			out float eyeTauSec, out float headTauSec, out float neckTauSec, out float bodyTauSec)
		{
			eyeTauSec  = 0f;
			headTauSec = 0f;
			neckTauSec = 0f;
			bodyTauSec = 0f;
		}






		private Quaternion ConditionBoneOutput(
			Quaternion prev, Quaternion desired, bool freshSeed,
			float tauSec, float rateCapDegPerSec, ref float adaptiveSpeedDegPerSec, float dt)
		{
			if (!_outputConditioningEnabled || freshSeed) return desired;

			Quaternion smoothed = _smootherMode == SmootherMode.Adaptive
				? EyeOutputConditioner.Adaptive(prev, desired, _adaptiveMinCutoffHz, _adaptiveBeta, dt, ref adaptiveSpeedDegPerSec)
				: EyeOutputConditioner.Smooth(prev, desired, tauSec, dt);

			return _rateLimitEnabled
				? EyeOutputConditioner.RateLimit(prev, smoothed, rateCapDegPerSec, dt)
				: smoothed;
		}

		private void CaptureRestPosesIfNeeded()
		{
			if (_restCaptured) return;
			CaptureRestPoses();
		}





		private void CaptureRestOnFirstRead()
		{
			if (_restCaptured || FaceCueMainThread.InJob) return;
			if (!HeadThere) ResolveBrainRefs();
			ResizeChainStateBuffers();
			CaptureRestPoses();
		}


		[MainThreadOnly]
		private void CaptureRestPoses()
		{
			FaceCueMainThread.Require();
			WriteRigThroughForCapture();
			if (LeftEyeThere) _leftEyeRestLocal  = ResolveRestForCapture(_leftEyeBone);
			if (RightEyeThere) _rightEyeRestLocal = ResolveRestForCapture(_rightEyeBone);
			if (_headBone     != null) _headRestLocal     = ResolveRestForCapture(_headBone);
			for (int i = 0; i < _neckBones.Length; i++)
				if (NeckBoneThere(i)) _neckRestLocals[i] = ResolveRestForCapture(_neckBones[i].Bone);
			for (int i = 0; i < _bodyBones.Length; i++)
				if (BodyBoneThere(i)) _bodyRestLocals[i] = ResolveRestForCapture(_bodyBones[i].Bone);


			ResolveRightingHeadUp();


			CaptureLeanBackApex();

			_restCaptured = true;
		}






		private Quaternion ResolveRestForCapture(Transform bone)
		{
#if UNITY_EDITOR
			return TryResolveRestForCapture(bone, out Quaternion rest) ? rest : bone.localRotation;
#else
			return bone.localRotation;
#endif
		}









		private bool TryResolveRestForCapture(Transform bone, out Quaternion rest)
		{
#if UNITY_EDITOR
			return BoneRestUtil.TryResolveModelRest(bone, _restPoseSource, allowAvatar: true, out rest, out _, out _);
#else
			rest = bone != null ? bone.localRotation : Quaternion.identity;
			return bone != null;
#endif
		}


		private bool TryResolveRestPositionForCapture(Transform bone, out Vector3 rest)
		{
#if UNITY_EDITOR
			return BoneRestUtil.TryResolveModelRest(bone, _restPoseSource, allowAvatar: true, out _, out rest, out _);
#else
			rest = bone != null ? bone.localPosition : Vector3.zero;
			return bone != null;
#endif
		}


		internal GameObject RestPoseSource => _restPoseSource;





		private static Vector3 AxisToLocalVector(LookAxis axis)
		{
			switch (axis)
			{
				case LookAxis.PositiveZ: return Vector3.forward;
				case LookAxis.NegativeZ: return Vector3.back;
				case LookAxis.PositiveX: return Vector3.right;
				case LookAxis.NegativeX: return Vector3.left;
				case LookAxis.PositiveY: return Vector3.up;
				case LookAxis.NegativeY: return Vector3.down;
				default:                 return Vector3.forward;
			}
		}








		internal Transform CharacterFrame => _brain != null ? _brain.CharacterFrame : OwnTransform;






		private Vector3 ResolveCharacterUp()
			=> CharacterUpReferenceThere
				? ReadBoneWorld(_characterUpReference) * Vector3.up
				: (_brain != null ? _brain.CharacterUp : ReadBoneWorld(OwnTransform) * Vector3.up);




		private Vector3 ResolveCharacterForward()
		{
			Vector3 fwd = ReadBoneWorld(CharacterFrame) * Vector3.forward;
			return fwd.sqrMagnitude < 1e-6f ? Vector3.forward : fwd;
		}



		private static Vector3 BoneLookDirectionWorld(Transform bone, LookAxis axis)
		{
			if (bone == null) return Vector3.zero;
			return bone.rotation * AxisToLocalVector(axis);
		}





		private void ApplyBoneRotations()
		{
#if FACECUE_PROFILERMARKERS
			using var _ = s_MarkerApplyBoneRotations.Auto();
#endif




			if (_composer == null) return;





			if (SuppressLateUpdate) return;

			DetectClaimReleaseEdges();












			bool eyePushesGoToComposer = _eyePostResolveStrategy != EyePostResolveStrategy.Reaim
				|| (_chainDistributionMode.OwnsGazeLifecycle() && GazeInReturnPhase);







			bool idleEyeYielded = IdleEyeYieldedNow;
			if (idleEyeYielded && !_prevIdleEyeYielded)
			{
				_composer.ReleaseBoneClaimImmediate(PipelineLeftEye);
				_composer.ReleaseBoneClaimImmediate(PipelineRightEye);
				_prevEyePushEngaged = false;
			}
			_prevIdleEyeYielded = idleEyeYielded;







			if (idleEyeYielded && _idleEyeSaccadesOverAuthor)
				PushIdleEyeSaccadeDeltasOverAuthor(_eyeEngagement);





			if (!idleEyeYielded && eyePushesGoToComposer && _smoothedEyeLookatsSeeded
				&& _eyeEngagement > EngagementPushEpsilon)
			{
				if (PipelineLeftEyeThere)
					_composer.PushBone(PipelineLeftEye, _smoothedLeftLookat,
						BoneChannelMode.Target, _eyeEngagement, EyesSourceId);
				if (PipelineRightEyeThere)
					_composer.PushBone(PipelineRightEye, _smoothedRightLookat,
						BoneChannelMode.Target, _eyeEngagement, EyesSourceId);






				bool engineComposesSaccadesAsDeltas = _chainDistributionMode switch
				{
					ChainDistribution.Cascade  => true,

					ChainDistribution.Biomechanical => false,
				};
				if (engineComposesSaccadesAsDeltas)
					PushCascadeSaccadeEyeDeltas(_eyeEngagement);
			}






			bool rightingActive = _rightingPushActive &&
				(_rightingPushIsIdle
					? IdleLevelingActive || _rightingIdleDraining
					: TrackingRightingEnabled);





			float handoffFade = GazeHandoffFadeWeight;

			bool headEngaged = HeadPushEngaged();
			if (HeadThere && headEngaged)
			{
				_composer.PushBone(_headBone, _smoothedHeadLookat,
					BoneChannelMode.Target, HeadPushWeight() * handoffFade, EyesSourceId);
			}





			PushIdleHeadSwayDelta();
			PushBiomechanicalIdleSteadyingHeadDelta();




			PushLeanBackHeadDelta();

			if (rightingActive && HeadThere && !IsExactIdentity(_rightingBoneDeltas[0]))
				_composer.PushBone(_headBone, _rightingBoneDeltas[0],
					BoneChannelMode.Delta, 1f, EyesSourceId);

			for (int i = 0; i < _neckBones.Length; i++)
			{
				if (!NeckPushEngaged(i)) continue;
				var bone = _neckBones[i].Bone;
				if (!BoneThere(bone)) continue;
				float w = NeckPushWeight(i) * handoffFade;
				_composer.PushBone(bone, _smoothedNeckLookats[i],
					BoneChannelMode.Target, w, EyesSourceId);
			}





			PushIdleHeadSwayNeckDeltas();
			PushBiomechanicalIdleSteadyingNeckDeltas();
			PushLeanBackNeckDelta();




			if (rightingActive)
			{
				for (int i = 0; i < _neckBones.Length; i++)
				{
					var bone = _neckBones[i].Bone;
					if (!BoneThere(bone)) continue;
					Quaternion d = _rightingBoneDeltas[i + 1];
					if (IsExactIdentity(d)) continue;
					_composer.PushBone(bone, d, BoneChannelMode.Delta, 1f, EyesSourceId);
				}
			}

			for (int i = 0; i < _bodyBones.Length; i++)
			{
				if (_bodyEngagements[i] <= EngagementPushEpsilon) continue;
				var bone = _bodyBones[i].Bone;
				if (!BoneThere(bone)) continue;



				float bodyFade = _absorbFinishingAfterLook ? TrunkFinishWeight(i)
					: _absorbResumingAfterFinish ? GazeReleaseFadeWeight * TrunkFinishWeight(i)
					: handoffFade;
				float bodyWeight = _bodyEngagements[i] * bodyFade;
				if (_diagBodyPushAsTarget)
				{
					_composer.PushBone(bone, _smoothedBodyLookats[i], BoneChannelMode.Target, bodyWeight, EyesSourceId);
					continue;
				}

				_composer.PushBone(bone, BodyLeanDeltaOnBase(i, _smoothedBodyLookats[i], BodyLeanBase(i, bone)),
					BoneChannelMode.Delta, bodyWeight, EyesSourceId);
			}

			PushLeanBackBodyDeltas();
		}









		private void DetectClaimReleaseEdges()
		{
			float debounce = _claimReleaseDebounceSeconds;

			bool eyesEngaged = _eyeEngagement > EngagementPushEpsilon;
			if (_prevEyePushEngaged && !eyesEngaged)
			{
				_composer.ReleaseBoneClaimDebounced(PipelineLeftEye, debounce);
				_composer.ReleaseBoneClaimDebounced(PipelineRightEye, debounce);
			}
			_prevEyePushEngaged = eyesEngaged;

			bool headEngaged = HeadPushEngaged();
			if (_prevHeadPushEngaged && !headEngaged)
				_composer.ReleaseBoneClaimDebounced(_headBone, debounce);
			_prevHeadPushEngaged = headEngaged;

			if (_prevNeckPushEngaged.Length != _neckBones.Length)
				_prevNeckPushEngaged = new bool[_neckBones.Length];
			for (int i = 0; i < _neckBones.Length; i++)
			{
				bool engaged = NeckPushEngaged(i);
				if (_prevNeckPushEngaged[i] && !engaged)
					_composer.ReleaseBoneClaimDebounced(_neckBones[i].Bone, debounce);
				_prevNeckPushEngaged[i] = engaged;
			}

			if (_prevBodyPushEngaged.Length != _bodyBones.Length)
				_prevBodyPushEngaged = new bool[_bodyBones.Length];
			for (int i = 0; i < _bodyBones.Length; i++)
			{
				bool engaged = i < _bodyEngagements.Length
					&& _bodyEngagements[i] > EngagementPushEpsilon;
				if (_prevBodyPushEngaged[i] && !engaged)
					_composer.ReleaseBoneClaimDebounced(_bodyBones[i].Bone, debounce);
				_prevBodyPushEngaged[i] = engaged;
			}
		}








		private void ReleaseChainClaimsImmediate(bool includeBody = true)
		{
			_diagClaimReleaseCalls++;
			if (_composer == null) return;
			_composer.ReleaseBoneClaimImmediate(_headBone);
			for (int i = 0; i < _neckBones.Length; i++)
				_composer.ReleaseBoneClaimImmediate(_neckBones[i].Bone);
			if (includeBody)
				for (int i = 0; i < _bodyBones.Length; i++)
					_composer.ReleaseBoneClaimImmediate(_bodyBones[i].Bone);

			_prevHeadPushEngaged = false;
			for (int i = 0; i < _prevNeckPushEngaged.Length; i++) _prevNeckPushEngaged[i] = false;
			if (includeBody)
				for (int i = 0; i < _prevBodyPushEngaged.Length; i++) _prevBodyPushEngaged[i] = false;
		}






		[System.NonSerialized] private int _diagClaimReleaseCalls;


		internal int DiagClaimReleaseCalls => _diagClaimReleaseCalls;

		private void ReleaseAllEyesClaims()
		{
			_diagClaimReleaseCalls++;
			if (_composer == null) return;
			_composer.ReleaseBoneClaimImmediate(_leftEyeBone);
			_composer.ReleaseBoneClaimImmediate(_rightEyeBone);
			ReleaseEyeClaimsOn(_leftEyeStandIn, _rightEyeStandIn);
			_composer.ReleaseBoneClaimImmediate(_headBone);
			for (int i = 0; i < _neckBones.Length; i++)
				_composer.ReleaseBoneClaimImmediate(_neckBones[i].Bone);
			for (int i = 0; i < _bodyBones.Length; i++)
				_composer.ReleaseBoneClaimImmediate(_bodyBones[i].Bone);



			_prevEyePushEngaged = false;
			_prevHeadPushEngaged = false;
			for (int i = 0; i < _prevNeckPushEngaged.Length; i++) _prevNeckPushEngaged[i] = false;
			for (int i = 0; i < _prevBodyPushEngaged.Length; i++) _prevBodyPushEngaged[i] = false;
		}

	}
}
