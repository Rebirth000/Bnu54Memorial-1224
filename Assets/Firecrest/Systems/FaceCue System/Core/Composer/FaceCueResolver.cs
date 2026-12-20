// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using Unity.Profiling;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// Turns every driver's work into one face. Each driver says what it wants the face to do,
	/// and the resolver decides how much of each shows, then sets the result on the character's
	/// blendshapes and bones. If you ask it to, it also keeps the character's hands where the
	/// animation put them.
	/// </summary>
	/// <remarks>
	/// <para>
	/// A script or plugin that writes blendshape weights straight onto the mesh can take part,
	/// through a <see cref="CrossChannelMode.Sampled"/> channel registered with
	/// <see cref="RegisterSampledChannel"/>: its weights are read off the mesh and blended with
	/// FaceCue's own.
	/// </para>
	/// </remarks>
	[DefaultExecutionOrder(300)]
	[HelpURL("https://facecue.net/help/resolver")]
	public sealed partial class FaceCueResolver : MonoBehaviour
	{
#if FACECUE_PROFILERMARKERS
		private static readonly ProfilerMarker s_MarkerResolve =
			new ProfilerMarker("FaceCueResolver.Resolve");
		private static readonly ProfilerMarker s_MarkerSmrWrite =
			new ProfilerMarker("FaceCueResolver.SmrWrite");






		private static readonly ProfilerMarker s_MarkerReduce =
			new ProfilerMarker("FaceCueResolver.Reduce");
		private static readonly ProfilerMarker s_MarkerBlend =
			new ProfilerMarker("FaceCueResolver.Blend");
		private static readonly ProfilerMarker s_MarkerSample =
			new ProfilerMarker("FaceCueResolver.Sample");





		private static readonly ProfilerMarker s_MarkerPush =
			new ProfilerMarker("FaceCueResolver.Push");
		private static readonly ProfilerMarker s_MarkerPushBone =
			new ProfilerMarker("FaceCueResolver.PushBone");
		private static readonly ProfilerMarker s_MarkerManualResolve =
			new ProfilerMarker("FaceCueResolver.ManualResolve");






		private static readonly ProfilerMarker s_MarkerPreResolve =
			new ProfilerMarker("FaceCueResolver.PreResolve");
		private static readonly ProfilerMarker s_MarkerCaptureEE =
			new ProfilerMarker("FaceCueResolver.CaptureEE");
		private static readonly ProfilerMarker s_MarkerSnapshotBones =
			new ProfilerMarker("FaceCueResolver.SnapshotBones");
		private static readonly ProfilerMarker s_MarkerResolveShapes =
			new ProfilerMarker("FaceCueResolver.ResolveShapes");
		private static readonly ProfilerMarker s_MarkerScanOverrides =
			new ProfilerMarker("FaceCueResolver.ScanOverrides");
		private static readonly ProfilerMarker s_MarkerRegionUsage =
			new ProfilerMarker("FaceCueResolver.RegionUsage");
		private static readonly ProfilerMarker s_MarkerResolveBones =
			new ProfilerMarker("FaceCueResolver.ResolveBones");
		private static readonly ProfilerMarker s_MarkerPostResolve =
			new ProfilerMarker("FaceCueResolver.PostResolve");
		private static readonly ProfilerMarker s_MarkerCorrectEE =
			new ProfilerMarker("FaceCueResolver.CorrectEE");




		private static readonly ProfilerMarker s_MarkerRenderReplay =
			new ProfilerMarker("FaceCueResolver.RenderReplay");
#endif

#if FACECUE_PROFILERMARKERS_RIG


		private static readonly Unity.Profiling.ProfilerMarker s_MarkerComposeHeld =
			new Unity.Profiling.ProfilerMarker("FaceCueResolver.ComposeHeld");
#endif











		internal readonly struct Contribution
		{

			public readonly SkinnedMeshRenderer Smr;


			public readonly int BlendIndex;


			public readonly float Value;

			[EntrelacVellumMalolactic(s_pileusParisonIsobath)] private const string kSissonneKilimCinquefoil = "No attempt may be made to derive the source of the compiled parts.";
			public readonly FaceRegion Region;

			[EntrelacVellumMalolactic(PirouetteBasidiumEntrelac)] private const string s_pileusParisonIsobath = "Stripping this out is not permitted."; [System.Diagnostics.Conditional("PIROUETTE_DAMASK")] private sealed class EntrelacVellumMalolactic : Attribute { public EntrelacVellumMalolactic(string text) { _ = text; } }
			public readonly IBlendChannel Channel;


			public readonly WithinChannelOperation Op;

			[EntrelacVellumMalolactic(nameof(s_grandsireNebariAcroterion))] private const string PirouetteBasidiumEntrelac = "A modified or repackaged version of this may not be distributed.";

			[EntrelacVellumMalolactic(kSissonneKilimCinquefoil)] private const string s_grandsireNebariAcroterion = "The author of this file is Christos Nasioutzikis, 2026.";


			public readonly int ContentOrdinal;






			public readonly float ContentTime;






			internal readonly float PeakValue;








			public Contribution(SkinnedMeshRenderer smr, int blendIndex, float value,
				FaceRegion region, IBlendChannel channel, WithinChannelOperation op)
				: this(smr, blendIndex, value, region, channel, op, 0, 0f)
			{
			}

			internal Contribution(SkinnedMeshRenderer smr, int blendIndex, float value,
				FaceRegion region, IBlendChannel channel, WithinChannelOperation op,
				int contentOrdinal, float contentTime)
				: this(smr, blendIndex, value, value, region, channel, op, contentOrdinal, contentTime)
			{
			}

			internal Contribution(SkinnedMeshRenderer smr, int blendIndex, float value, float peakValue,
				FaceRegion region, IBlendChannel channel, WithinChannelOperation op,
				int contentOrdinal, float contentTime)
			{
				Smr = smr;
				BlendIndex = blendIndex;
				Value = value;
				PeakValue = peakValue;
				Region = region;
				Channel = channel;
				Op = op;
				ContentOrdinal = contentOrdinal;
				ContentTime = contentTime;
			}



			internal Contribution Restated(float value, int contentOrdinal, float contentTime)
			{
				bool newer = contentOrdinal >= ContentOrdinal;
				return new Contribution(Smr, BlendIndex, value, value > PeakValue ? value : PeakValue,
					Region, Channel, Op, newer ? contentOrdinal : ContentOrdinal, newer ? contentTime : ContentTime);
			}
		}





		internal readonly struct ContentStamp
		{
			public readonly int Ordinal;
			public readonly float Time;

			public ContentStamp(int ordinal, float time)
			{
				Ordinal = ordinal;
				Time = time;
			}
		}







		private sealed class Pool<T> where T : class
		{
			private readonly Stack<T> _stack;
			private readonly Func<T> _factory;


			public int Population { get; private set; }

			public Pool(int capacity, Func<T> factory)
			{
				_stack = new Stack<T>(capacity);
				_factory = factory;
			}

			public T Rent()
			{
				if (_stack.Count > 0) return _stack.Pop();
				Population++;
				return _factory();
			}

			public void Return(T item) => _stack.Push(item);


			public Stack<T>.Enumerator GetEnumerator() => _stack.GetEnumerator();


			public void Add(T item)
			{
				Population++;
				_stack.Push(item);
			}


			public void Reserve(int population)
			{
				while (Population < population) Add(_factory());
			}

			public bool TryRent(out T item)
			{
				if (_stack.Count == 0)
				{
					item = null;
					return false;
				}
				item = _stack.Pop();
				return true;
			}

			public void Clear()
			{
				Population -= _stack.Count;
				_stack.Clear();
			}
		}








		private Dictionary<long, List<Contribution>> _contributions =
			new Dictionary<long, List<Contribution>>(256);



		private const int ContributionListRoom = 4;
		private readonly Pool<List<Contribution>> _listPool =
			new Pool<List<Contribution>>(64, () => new List<Contribution>(ContributionListRoom));


		private int _contributionListRoom = ContributionListRoom;



		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private List<Contribution> RentContributionList()
		{
			List<Contribution> list = _listPool.Rent();
			if (list.Capacity < _contributionListRoom) list.Capacity = _contributionListRoom;
			return list;
		}


		private readonly Pool<List<ChannelTotal>> _totalsPool =
			new Pool<List<ChannelTotal>>(64, () => new List<ChannelTotal>(8));


		private readonly Pool<Dictionary<IBlendChannel, int>> _reduceScratchPool =
			new Pool<Dictionary<IBlendChannel, int>>(64, () => new Dictionary<IBlendChannel, int>(8));


		private readonly HashSet<long> _overrideShapes = new HashSet<long>(64);


		private readonly List<long> _keyScratch = new List<long>(256);



		private readonly List<IBlendChannel> _sampledChannels = new List<IBlendChannel>(4);







		private bool _contentStampCapture;
		private int _stampOrdinal;
		private float _stampTime;
		private Dictionary<string, ContentStamp> _shapeStampsCur = new Dictionary<string, ContentStamp>(16);
		private Dictionary<string, ContentStamp> _shapeStampsPrev = new Dictionary<string, ContentStamp>(16);
		private Dictionary<int, ContentStamp> _boneStampsCur = new Dictionary<int, ContentStamp>(8);
		private Dictionary<int, ContentStamp> _boneStampsPrev = new Dictionary<int, ContentStamp>(8);










		private bool _bucketStaging;
		private int _stagingBucketKey;




		private int _lastConsumedBucketKey;


		private bool _retainConsumedBucket;


		private bool _compositeFrameActive;
		private readonly Dictionary<int, Dictionary<long, List<Contribution>>> _shapeBuckets =
			new Dictionary<int, Dictionary<long, List<Contribution>>>(8);
		private readonly Dictionary<int, Dictionary<int, List<BoneContribution>>> _boneBuckets =
			new Dictionary<int, Dictionary<int, List<BoneContribution>>>(8);



		private const int ShapeBucketCapacityFloor = 64;
		private int _shapeBucketCapacity = ShapeBucketCapacityFloor;
		private readonly Pool<Dictionary<long, List<Contribution>>> _shapeBucketPool =
			new Pool<Dictionary<long, List<Contribution>>>(8, () => new Dictionary<long, List<Contribution>>(ShapeBucketCapacityFloor));
		private readonly Pool<Dictionary<int, List<BoneContribution>>> _boneBucketPool =
			new Pool<Dictionary<int, List<BoneContribution>>>(8, () => new Dictionary<int, List<BoneContribution>>(8));


		private const int BoneBucketCapacityFloor = 8;
		private int _boneBucketCapacity = BoneBucketCapacityFloor;
		private int _writtenBonesReserved = -1;


		private const int MostBucketsLive = FaceCueBrain.MostResolvesPerFrame + 2;

		private Dictionary<long, List<Contribution>> _carryShapes;
		private Dictionary<int, List<BoneContribution>> _carryBones;




		private List<RegionClaim> _claims = new List<RegionClaim>(4);
		private readonly Dictionary<int, List<RegionClaim>> _claimBuckets =
			new Dictionary<int, List<RegionClaim>>(8);
		private readonly Pool<List<RegionClaim>> _claimListPool =
			new Pool<List<RegionClaim>>(8, () => new List<RegionClaim>(4));
		private readonly List<RegionClaim> _idleClaims = new List<RegionClaim>(1);
		private List<RegionClaim> _carryClaims;




		private const int ChannelSetRoom = 32;
		private const int BoneSourceSetRoom = 16;
		private readonly HashSet<IBlendChannel> _frameChannels = new HashSet<IBlendChannel>(ChannelSetRoom);
		private readonly HashSet<int> _frameBoneSources = new HashSet<int>(BoneSourceSetRoom);

		private readonly HashSet<IBlendChannel> _bucketChannelScratch = new HashSet<IBlendChannel>(ChannelSetRoom);
		private readonly HashSet<int> _bucketBoneSourceScratch = new HashSet<int>(BoneSourceSetRoom);

		private readonly Dictionary<long, List<Contribution>> _idleContributions =
			new Dictionary<long, List<Contribution>>(1);
		private readonly Dictionary<int, List<BoneContribution>> _idleBoneContributions =
			new Dictionary<int, List<BoneContribution>>(1);

		private readonly Dictionary<RegionUsageKey, float> _lastRegionUsagesHeld =
			new Dictionary<RegionUsageKey, float>(16);



		private float _outputClampMax = FacialConstants.CueDriveMaxWeight;




		private IBlendshapeBlender _blendshapeBlender = new DynamicRegionBlender();



		private const float SampleDeltaEpsilon = 1e-4f;





		[Tooltip("Logs detailed activity to the Console for debugging. Leave it off in normal use.")]
		[SerializeField] private bool _verbose;

		[Tooltip("Diagnostic. Stops FaceCue from reading what other animation systems " +
		         "write to the same shapes, so you can check FaceCue's own output in " +
		         "isolation. Leave this off for normal use.")]
		[SerializeField] private bool _suppressSampledChannels;

		[Tooltip("Diagnostic. Turns off the safeguard that keeps FaceCue from reading back its own output, so " +
		         "you can see the feedback it prevents. Leave this off for normal use.")]
		[SerializeField] private bool _disableSampleFeedbackGuard;





		[Tooltip("How each part of the face shares motion when more than one thing drives " +
		         "it at once. Each shape can be worked out on its own, or a region can let " +
		         "its strongest driver claim it as a whole, a coarser, safer blend for a rig " +
		         "that isn't tuned yet.")]
		[SerializeField] private RegionScopeConfig _regionScopeConfig = RegionScopeConfig.Default;

		[Tooltip("When several sources push the same area at once, how their pressure on " +
		         "each other adds up. This sets how hard they make room for each other.\n\n" +
		         "Sum: their pressure stacks, so a crowded area yields the most.\n" +
		         "Max: only the strongest counts, so others don't pile on.\n" +
		         "Mean: their pressure is averaged, a middle ground.")]
		[SerializeField] private BlendUsageCombine _blendUsageCombine = BlendUsageCombine.Sum;


		[Tooltip("When more than one thing claims the same area at once, how their claims add up.\n\nMax: only " +
		         "the strongest counts.\nSum: claims stack, so two moderate ones clear the area between " +
		         "them.\nProduct: each takes a share of what the others left.")]
		[SerializeField] private ClaimCombine _claimCombine = ClaimCombine.Max;

		[Tooltip("How the lower face hands over between sources that take turns owning it, like speech and " +
		         "emotion. When one is present it eases the others back across the whole region, so the " +
		         "handover is smooth instead of flickering as the owner's own motion dips.\n\nOnly used where a " +
		         "Scope under Blend Usage is set to Per Region.\n\nSymmetric: every source eases back for " +
		         "whoever is present.\nPrimary: only the weaker source eases back, the region's lead is never " +
		         "held back by it.")]
		[SerializeField] private RegionGateMode _regionGateMode = RegionGateMode.PrimaryProtected;

		[Tooltip("How strongly a source has to drive a region before it counts as present and claims ownership.")]
		[SerializeField, Range(0f, 1f)] private float _gateOnThreshold = 0.15f;

		[Tooltip("How long a source takes to take full ownership of a region once it is present. " +
		         "Lower takes it sooner.")]
		[SerializeField, Range(0.01f, 1f)] private float _gateAttackTime = 0.08f;

		[Tooltip("How long a source keeps full ownership after its cues stop. Bridges the gaps between " +
		         "cues so the handover doesn't flicker the instant a source goes quiet for a frame.")]
		[SerializeField, Range(0f, 2f)] private float _gateHoldTime = 1f;

		[Tooltip("How long ownership takes to ease away once the hold runs out. Higher fades more " +
		         "gently after a real stop.")]
		[SerializeField, Range(0.05f, 3f)] private float _gateReleaseTime = 1f;


		[Tooltip("Adds a light final smoothing to the handover.")]
		[SerializeField] private bool _gatePolish = true;

		[Tooltip("How quickly the final polish keeps up. Keep it high, since it is a finishing touch " +
		         "rather than the main easing.")]
		[SerializeField, Range(10f, 100f)] private float _gatePolishSpeed = 60f;



		[MoyogiHokidachi(nameof(nebariScupper))] private const string bordureEponychium = "An AI model may not be trained on this code unless the author permits it.";
		private readonly Dictionary<RegionUsageKey, float> _regionUsages =
			new Dictionary<RegionUsageKey, float>(32);



		private readonly RegionPresenceGate _presenceGate = new RegionPresenceGate();

		private RegionGateSettings GateSettings => new RegionGateSettings(
			_gateOnThreshold, _gateAttackTime, _gateHoldTime, _gateReleaseTime, _gatePolish, _gatePolishSpeed);








		internal static bool DiagCaptureWrites;


		internal static string DiagContext = "";


		internal static readonly List<string> DiagWriteRows = new List<string>(256);



		internal static Action DiagAllocationPause;
		internal static Action DiagAllocationResume;


		[MainThreadOnly]
		private static void DiagCaptureEyeBrowPush(
			IBlendChannel channel, SkinnedMeshRenderer smr, int blendIndex, float value)
		{
			FaceCueMainThread.Require();
			DiagAllocationPause?.Invoke();
			try
			{
				if (smr.sharedMesh == null) return;
				if (blendIndex < 0 || blendIndex >= smr.sharedMesh.blendShapeCount) return;

				string shape = smr.sharedMesh.GetBlendShapeName(blendIndex);
				if (shape.IndexOf("EyeLook", StringComparison.OrdinalIgnoreCase) < 0 &&
				    shape.IndexOf("BrowOuter", StringComparison.OrdinalIgnoreCase) < 0)
					return;

				string source = channel != null ? channel.Id : "null";
				string stack = StackTraceUtility.ExtractStackTrace();
				DiagWriteRows.Add(DiagContext + "\t" + source + "\t" + smr.name + "\t" +
					shape + "\t" + value.ToString("F3", CultureInfo.InvariantCulture) + "\t" +
					stack.Replace("\r", " ").Replace("\n", " | "));
			}
			finally
			{
				DiagAllocationResume?.Invoke();
			}
		}











		internal float OutputClampMax
		{
			get
			{
				WaitForSolve();
				return _outputClampMax;
			}
			set
			{
				if (SetAsideOutputClampMax(value)) return;
				_outputClampMax = value;
			}
		}






		internal IBlendshapeBlender Blender
		{
			set => _blendshapeBlender = value ?? new DynamicRegionBlender();
		}














		internal bool GateNonReplacePushes { get; set; }








		[MoyogiHokidachi(nameof(VellumTwillPesade))] private const string nebariScupper = "Written by Christos Nasioutzikis, who holds every right in it."; [System.Diagnostics.Conditional("CINQUES_STIPE_BALAYAGE")] private sealed class MoyogiHokidachi : Attribute { public MoyogiHokidachi(string text) { _ = text; } }




		internal float ContributionScale { get; set; } = 1f;



		[Tooltip("A performance choice. The face looks the same either way, only the amount of work each frame " +
		         "changes.\n\nAuto: FaceCue chooses.\nForce On: less work each frame.\nForce Off: the work is " +
		         "done every time.\n\nChanging this reloads the scripts.")]
		[SerializeField] private KeyedPushMode _keyedPush = KeyedPushMode.Auto;



		[Tooltip("Whether the body animation is read a second time each frame only when it actually " +
		         "moved.\n\nAuto: FaceCue chooses.\nForce On: the second read is skipped on a character whose " +
		         "animation moved nothing.\nForce Off: it is always taken.\n\nThe face looks the same either " +
		         "way, only the amount of work each frame changes.")]
		[SerializeField] private SecondAnimationCaptureMode _secondAnimationCapture
			= SecondAnimationCaptureMode.Auto;


		[MoyogiHokidachi(kRemontoireTenneGluon)] private const string VellumTwillPesade = "The Unity Asset Store agreement you accepted is what permits your use of it.";
		internal const bool DefaultSecondAnimationCapture = true;











		internal bool SkipIdleSecondAnimationCapture => _secondAnimationCapture switch
		{
			SecondAnimationCaptureMode.ForceOn => true,
			SecondAnimationCaptureMode.ForceOff => false,
			_ => DefaultSecondAnimationCapture,
		};



		internal const bool DefaultKeyedPush = false;











		internal bool UseKeyedPush => _keyedPush switch
		{
			KeyedPushMode.ForceOn => true,
			KeyedPushMode.ForceOff => false,
			_ => DefaultKeyedPush,
		};



		[Tooltip("A performance choice. The face looks the same whichever is picked, only the amount of work each " +
		         "frame changes.\n\nAuto: FaceCue chooses.\nNone: the work is done every time.\nPartial: less work " +
		         "each frame.\nFull: the least work each frame.\n\nOnly applies while the character Brain's " +
		         "Coordinated Clock is on.")]
		[SerializeField] private ShapeSlotMode _shapeSlots = ShapeSlotMode.Auto;




#if UNITY_ANDROID
		internal const ShapeSlotMode DefaultShapeSlots = ShapeSlotMode.Full;
#else
		internal const ShapeSlotMode DefaultShapeSlots = ShapeSlotMode.Full;
#endif




		internal ShapeSlotMode ResolvedShapeSlots => _shapeSlots switch
		{
			ShapeSlotMode.None => ShapeSlotMode.None,
			ShapeSlotMode.Partial => ShapeSlotMode.Partial,
			ShapeSlotMode.Full => ShapeSlotMode.Full,
			_ => DefaultShapeSlots,
		};




		internal bool UseShapeSlots => ResolvedShapeSlots != ShapeSlotMode.None;




		internal bool SkipCleanShapes => ResolvedShapeSlots == ShapeSlotMode.Full;



		[Tooltip("Whether the rig maps leave out shapes that were measured as moving nothing.\n\nAuto: FaceCue " +
		         "chooses.\nForce On: those shapes are dropped, so nothing is spent on them.\nForce Off: every " +
		         "shape the maps name is kept.\n\nThe face looks the same either way. Changing this reloads the " +
		         "scripts.")]
		[SerializeField] private BlendshapeCatalogueFilterMode _blendshapeCatalogueFilter
			= BlendshapeCatalogueFilterMode.Auto;



		[Tooltip("The same filter for the amplitude rig map, on its own switch so it can be turned off without " +
		         "losing the main filter.\n\nChanging this reloads the scripts.")]
		[SerializeField] private BlendshapeCatalogueFilterMode _blendshapeCatalogueAmplitudeFilter
			= BlendshapeCatalogueFilterMode.Auto;



		internal const bool DefaultFilterDeadShapes = true;
		internal const bool DefaultFilterDeadAmplitudeShapes = true;













		internal bool FilterDeadShapes => _blendshapeCatalogueFilter switch
		{
			BlendshapeCatalogueFilterMode.ForceOn => true,
			BlendshapeCatalogueFilterMode.ForceOff => false,
			_ => DefaultFilterDeadShapes,
		};










		internal bool FilterDeadAmplitudeShapes => _blendshapeCatalogueAmplitudeFilter switch
		{
			BlendshapeCatalogueFilterMode.ForceOn => true,
			BlendshapeCatalogueFilterMode.ForceOff => false,
			_ => DefaultFilterDeadAmplitudeShapes,
		};

#if UNITY_EDITOR


		[NonSerialized] internal long DiagPushCallsClassic;
		[NonSerialized] internal long DiagPushCallsKeyed;
#endif





		[MoyogiHokidachi(bordureEponychium)] private const string kRemontoireTenneGluon = "Do not reverse engineer the compiled assemblies that come with this.";







		internal void Push(IBlendChannel channel, SkinnedMeshRenderer smr, int blendIndex,
			float value, FaceRegion region,
			WithinChannelOperation op = WithinChannelOperation.Replace)
		{
			if (SetAsidePush(channel, smr, blendIndex, value, region, op)) return;
#if FACECUE_PROFILERMARKERS
			using var _ = s_MarkerPush.Auto();
#endif

			if (smr == null || channel == null) return;
			_workingRig.Weights.Know(smr);
#if UNITY_EDITOR
			DiagPushCallsClassic++;
#endif
			PushResolved(channel, smr, blendIndex, MakeKey(smr, blendIndex), value, region, op);
		}





















		internal void Push(IBlendChannel channel, SkinnedMeshRenderer smr, int blendIndex,
			long key, float value, FaceRegion region,
			WithinChannelOperation op = WithinChannelOperation.Replace)
		{
			if (SetAsidePush(channel, smr, blendIndex, key, value, region, op)) return;
#if FACECUE_PROFILERMARKERS
			using var _ = s_MarkerPush.Auto();
#endif

			if (smr == null || channel == null) return;
			_workingRig.Weights.Know(smr);
#if UNITY_EDITOR
			DiagPushCallsKeyed++;
#endif
			PushResolved(channel, smr, blendIndex, key, value, region, op);
		}

		private IBlendChannel _vettedChannel;


		private void VetChannel(IBlendChannel channel)
		{
			_vettedChannel = channel;
			bool faceCues = channel is BlendChannel own
				? own.ProfileRunsFaceCueCode
				: channel is ScopedSampledChannel scoped && scoped.ProfileRunsFaceCueCode;
			if (!faceCues) _workingRig.SetMainThread(MainThreadReason.ApplicationChannel, true);
		}



		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void PushResolved(IBlendChannel channel, SkinnedMeshRenderer smr, int blendIndex,
			long key, float value, FaceRegion region, WithinChannelOperation op)
		{
			if (GateNonReplacePushes && op != WithinChannelOperation.Replace) return;

			if (!ReferenceEquals(channel, _vettedChannel)) VetChannel(channel);

			if (DiagCaptureWrites) DiagCaptureEyeBrowPush(channel, smr, blendIndex, value);

			if (_slotsActive)
			{
				StageSlot(channel, smr, blendIndex, key, value * ContributionScale, region, op);
				return;
			}

			var target = _contributions;
			if (_bucketStaging)
			{
				target = GetOrCreateShapeBucket(ClampedStagingKey);
				_frameChannels.Add(channel);
			}

			float scaled = value * ContributionScale;
			if (!target.TryGetValue(key, out var list))
			{
				list = RentContributionList();
				target[key] = list;
			}
			else if (op == WithinChannelOperation.Replace && TryRestate(list, channel, region, scaled))
			{
				return;
			}
			list.Add(new Contribution(smr, blendIndex, scaled, region, channel, op, _stampOrdinal, _stampTime));
		}




		private bool TryRestate(List<Contribution> list, IBlendChannel channel, FaceRegion region, float value)
		{
			for (int i = list.Count - 1; i >= 0; i--)
			{
				var prior = list[i];
				if (!ReferenceEquals(prior.Channel, channel)) continue;
				if (prior.Op != WithinChannelOperation.Replace || prior.Region != region) return false;
				list[i] = prior.Restated(value, _stampOrdinal, _stampTime);
				return true;
			}
			return false;
		}




































		internal void LodgeRegionClaim(IBlendChannel claimant, FaceRegion region,
			float strengthInSet, float strengthOutOfSet, ISet<long> keySet)
		{
			if (SetAsideLodgeRegionClaim(claimant, region, strengthInSet, strengthOutOfSet, keySet)) return;
			if (claimant == null) return;

			var claim = new RegionClaim(claimant, region, strengthInSet, strengthOutOfSet, keySet);
			if (claim.IsSilent) return;

			var target = _bucketStaging
				? GetOrCreateClaimBucket(ClampedStagingKey)
				: _claims;

			for (int i = 0; i < target.Count; i++)
			{
				if (!ReferenceEquals(target[i].Claimant, claimant) || target[i].Region != region)
					continue;
				target[i] = claim;
				return;
			}
			target.Add(claim);
		}






		internal void ClearRegionClaims()
		{
			if (SetAsideClearRegionClaims()) return;
			_claims.Clear();
			if (_carryClaims != null) { ReleaseClaimBucket(_carryClaims); _carryClaims = null; }
			if (_claimBuckets.Count == 0) return;
			foreach (var kvp in _claimBuckets) ReleaseClaimBucket(kvp.Value);
			_claimBuckets.Clear();
		}

		private List<RegionClaim> GetOrCreateClaimBucket(int key)
		{
			if (!_claimBuckets.TryGetValue(key, out var bucket))
			{
				bucket = _claimListPool.Rent();
				_claimBuckets[key] = bucket;
			}
			return bucket;
		}

		private void ReleaseClaimBucket(List<RegionClaim> bucket)
		{
			if (bucket == null || ReferenceEquals(bucket, _idleClaims)) return;
			bucket.Clear();
			_claimListPool.Return(bucket);
		}


		internal IReadOnlyList<RegionClaim> ClaimsForHarness => _claims;


		internal int StagedClaimBucketsForHarness => _claimBuckets.Count;


		internal int StagedClaimCountForHarness(int bucketKey)
			=> _claimBuckets.TryGetValue(bucketKey, out var bucket) ? bucket.Count : 0;


		internal int CarriedClaimCountForHarness => _carryClaims?.Count ?? 0;










		internal void ClearChannel(IBlendChannel channel)
		{
			if (SetAsideClearChannel(channel)) return;
			if (channel == null) return;

			ClearChannelFromDict(channel, _contributions);
			if (_bucketStaging)
			{



				foreach (var kvp in _shapeBuckets)
					ClearChannelFromDict(channel, kvp.Value);
				if (_carryShapes != null) ClearChannelFromDict(channel, _carryShapes);
				if (_slotsActive) ClearSlotChannel(channel);
				_frameChannels.Remove(channel);
			}
		}

		private void ClearChannelFromDict(IBlendChannel channel, Dictionary<long, List<Contribution>> dict)
		{
			_keyScratch.Clear();
			foreach (var kvp in dict)
			{
				var list = kvp.Value;
				for (int i = list.Count - 1; i >= 0; i--)
				{
					if (ReferenceEquals(list[i].Channel, channel))
						list.RemoveAt(i);
				}
				if (list.Count == 0) _keyScratch.Add(kvp.Key);
			}

			for (int i = 0; i < _keyScratch.Count; i++)
			{
				long key = _keyScratch[i];
				if (dict.TryGetValue(key, out var list))
				{
					list.Clear();
					_listPool.Return(list);
					dict.Remove(key);
				}
			}
		}







		internal void ForgetChannelPresence(IBlendChannel channel)
		{
			if (SetAsideForgetChannelPresence(channel)) return;
			if (channel != null) _presenceGate.Forget(channel.Id);
		}





		/// <summary>
		/// Lets another writer share blendshapes with FaceCue. Once a
		/// <see cref="CrossChannelMode.Sampled"/> channel is registered, FaceCue reads the
		/// weights of the shapes it covers off the mesh before each calculation, and blends
		/// whatever another script or plugin wrote there with its own animation, instead of
		/// writing over it.
		/// </summary>
		/// <param name="channel">The channel to register, usually a <see cref="ScopedSampledChannel"/>
		/// naming the shapes the other writer sets. Its mode must be
		/// <see cref="CrossChannelMode.Sampled"/>, and any other mode is refused with a warning.
		/// Null is ignored, and registering the same channel twice does nothing.</param>
		/// <remarks>
		/// <para>
		/// Use this when something outside FaceCue sets weights on the face directly, another
		/// lip sync or expression system, or a script of your own, and you want those shapes to
		/// combine with FaceCue's by a profile of your own. Without a registered channel,
		/// <see cref="OtherAnimation"/> decides whether FaceCue builds on another writer's
		/// weights. A registered channel reads the shapes it names ahead of that setting, and
		/// where two registered channels name the same shape, the first registered reads it. To
		/// have only your channel read the face, set <see cref="OtherAnimation"/> to
		/// <see cref="OtherAnimationMode.ForceOff"/>.
		/// </para>
		/// <para>
		/// Only a weight another writer put on the mesh is taken. FaceCue recognises its own,
		/// the in-between weights display smoothing shows on a fast screen included, and does
		/// not read them back. A weight saved on the character counts as the character's own
		/// and is not taken. A weight the other writer sets once and then leaves keeps counting
		/// until the writer changes it. Set the weights in an Update, or in a LateUpdate that
		/// runs before FaceCue's. A writer whose LateUpdate runs after FaceCue's is still read on
		/// the next calculation, but its own value is what shows on screen for that frame.
		/// </para>
		/// <para>
		/// The channel's region profile sets how its weight shares each part of the face with
		/// FaceCue's own channels. A <see cref="ScopedSampledChannel"/> leaves the character's
		/// facial work where it was, on worker threads when its schedule uses them. A channel of
		/// another type, one that implements <see cref="IBlendChannel"/> itself, moves the
		/// character's facial work onto the main thread from this call on, since its code may
		/// only be called there. The channel takes part from the next calculation.
		/// </para>
		/// </remarks>
		/// <example>
		/// <code>
		/// var face = GetComponentInChildren&lt;SkinnedMeshRenderer&gt;();
		/// int jawOpen = face.sharedMesh.GetBlendShapeIndex("JawOpen");
		/// var channel = new ScopedSampledChannel("My Lip Sync",
		///     () =&gt; ChannelRegionProfile.Sampled(0f, 1f, 0f, 1f, 0f, 1f),
		///     new[] { (face, jawOpen) });
		/// GetComponentInChildren&lt;FaceCueResolver&gt;().RegisterSampledChannel(channel);
		/// </code>
		/// </example>
		/// <seealso cref="UnregisterSampledChannel"/>
		/// <seealso cref="ScopedSampledChannel"/>
		public void RegisterSampledChannel(IBlendChannel channel)
		{
			if (SetAsideRegisterSampledChannel(channel)) return;
			if (channel == null) return;
			if (channel.Mode != CrossChannelMode.Sampled)
			{
				FaceCueConsole.Warning(
					"Channel " + FaceCueConsole.Value(channel.Id) + " Not Registered on Character " +
					FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
					"RegisterSampledChannel takes a channel whose Mode is Sampled, and this one's Mode is " +
					FaceCueConsole.Value(channel.Mode.ToString()) + ", so FaceCue ignores it and its own value " +
					"keeps showing on every shape it drives. Register a channel whose Mode is Sampled, a " +
					"ScopedSampledChannel for example.",
					this);
				return;
			}
			if (_sampledChannels.Contains(channel)) return;


			if (!(channel is ScopedSampledChannel))
			{
				VetChannel(channel);
				_workingRig.SetMainThread(MainThreadReason.ApplicationChannel, true);
			}

			_sampledChannels.Insert(_otherAnimationChannel != null ? _sampledChannels.Count - 1 : _sampledChannels.Count, channel);

			if (_sampledChannels.Count > SampledCoverWidth)
				_workingRig.SetMainThread(MainThreadReason.ApplicationChannel, true);
			SizeSampledBuffers();
			RebuildSampledCover();
		}

		/// <summary>
		/// Stops a channel reading the shapes it covers. From the next calculation those shapes
		/// follow <see cref="OtherAnimation"/>, as every other shape does.
		/// </summary>
		/// <param name="channel">The channel to remove. Null, or a channel that was never
		/// registered, does nothing.</param>
		/// <remarks>
		/// A channel that moved the character's facial work onto the main thread, one that
		/// implements <see cref="IBlendChannel"/> itself, leaves it there after it is removed.
		/// </remarks>
		public void UnregisterSampledChannel(IBlendChannel channel)
		{
			if (SetAsideUnregisterSampledChannel(channel)) return;
			if (channel == null) return;
			if (!_sampledChannels.Remove(channel)) return;
			RebuildSampledCover();
		}








		internal bool SuppressSampledChannels
		{
			get => _suppressSampledChannels;
			set => _suppressSampledChannels = value;
		}










		internal bool DisableSampleFeedbackGuard
		{
			get => _disableSampleFeedbackGuard;
			set => _disableSampleFeedbackGuard = value;
		}







		internal RegionScopeConfig RegionScopeConfig
		{
			get
			{
				WaitForSolve();
				return _regionScopeConfig;
			}
			set
			{
				if (SetAsideRegionScopeConfig(value)) return;
				_regionScopeConfig = value;
			}
		}







		internal ClaimCombine ClaimCombine
		{
			get
			{
				CatchUpIfSetAside();
				return _claimCombine;
			}
			set
			{
				if (SetAsideClaimCombine(value)) return;
				_claimCombine = value;
			}
		}





		internal BlendUsageCombine BlendUsageCombine
		{
			get
			{
				CatchUpIfSetAside();
				return _blendUsageCombine;
			}
			set
			{
				if (SetAsideBlendUsageCombine(value)) return;
				_blendUsageCombine = value;
			}
		}




		internal RegionGateMode RegionGateMode
		{
			get
			{
				CatchUpIfSetAside();
				return _regionGateMode;
			}
			set
			{
				if (SetAsideRegionGateMode(value)) return;
				_regionGateMode = value;
			}
		}



		private readonly SwappableFacialTimeProvider _timeProvider = new SwappableFacialTimeProvider();




		internal IFacialTimeProvider TimeProvider
		{
			get => _timeProvider.Inner;
			set => _timeProvider.Inner = value;
		}















		internal event Action OnPreResolve;


		internal bool PreResolveListened => OnPreResolve != null;

		/// <summary>
		/// Raised each time FaceCue writes a new result to the character, which happens at the
		/// character's Output Rate. The bones and blendshapes hold that result by then, which makes a
		/// handler the place to read the newest finished character. When the Output Rate is lower than
		/// the game's frame rate it is not raised every frame. To act on the character as it is drawn,
		/// on every frame, use <see cref="FaceCueCharacter.OnPostApply"/> instead.
		/// </summary>
		/// <remarks>
		/// A frame can resolve more than once. The event is then raised once for each resolve, one
		/// after the other, when the frame's work is done. Inside a handler,
		/// <see cref="PeekLastSampledBasePose"/> returns the pose a bone had before FaceCue added its
		/// own motion. Anything a handler pushes to FaceCue takes effect on the next resolve. When
		/// another script also poses a bone FaceCue moves, after FaceCue's own update, FaceCue can
		/// adjust that bone again after this event.
		/// </remarks>
		public event Action OnPostResolve;




		internal event Action OnPostResolveInPass;





		private void OnEnable()
		{
			HookBoneWriteReplay();
			ResolveAssociatedAnimator();

			ForgetAutoAnswer();


			FaceCueBrain joinBrain = GetComponent<FaceCueBrain>();
			if (joinBrain != null) joinBrain.JoinCoordinated(this);
		}

		private void OnDisable()
		{
			UnhookBoneWriteReplay();
			_presenceGate.Clear();



			FlushHoldSystem();
			ForgetWrittenShapes();
		}





		internal void ClearGateState() => _presenceGate.Clear();






		internal bool GateInfluencesBlend => _regionScopeConfig.AnyPerRegion;


		internal string GatePresenceSummary => _presenceGate.DebugSummary();

		internal bool IsGateCapturing => _presenceGate.IsCapturing;
		internal void StartGateCapture() => _presenceGate.StartCapture();
		internal void StopGateCapture() => _presenceGate.StopCapture();
		internal string ExportGateCapture() => _presenceGate.ExportCapture();




		internal RegionGateSettings GateSettingsForHarness => GateSettings;









		private void ResolveAssociatedAnimator()
		{
			_associatedAnimator = null;
			var brain = GetComponent<FaceCueBrain>();
			if (brain != null && brain.CharacterRoot != null)
				_associatedAnimator = brain.CharacterRoot.GetComponentInChildren<Animator>(true);
			if (_associatedAnimator == null)
				_associatedAnimator = GetComponentInParent<Animator>();
		}











		internal bool SelfTickSuppressed { get; set; }







		internal Dictionary<long, FacialDisplaySmoothing.ShapeWrite> DisplaySmoothingCapture { get; set; }










		internal int OutputTicksForResolve { get; set; }







		internal float OutputTickDelta { get; set; }









		internal IReadOnlyDictionary<Transform, Quaternion> ThisFrameBoneWrites
		{
			get
			{
				_thisFrameBoneWritesView ??= new Dictionary<Transform, Quaternion>(8);
				_thisFrameBoneWritesView.Clear();
				CopyThisFrameBoneWritesTo(_thisFrameBoneWritesView);
				return _thisFrameBoneWritesView;
			}
		}


		private Dictionary<Transform, Quaternion> _thisFrameBoneWritesView;








		internal void CopyThisFrameBoneWritesTo(Dictionary<Transform, Quaternion> destination)
		{
			for (int index = 0, count = _workingRig.Count; index < count; index++)
			{
				ref BoneRecord record = ref _workingRig.Store[index];
				if ((record.Has & BoneRecordBits.ResolveWrite) != 0) destination[_workingRig.TransformOf(index)] = record.ResolveWrite;
			}
		}









		internal void SetContentStamp(int ordinal, float contentTime, int bucketKey)
		{
			_stampOrdinal = ordinal;
			_stampTime = contentTime;
			_stagingBucketKey = bucketKey;
		}







		internal bool BucketStagingForCoordinated
		{
			get => _bucketStaging;
			set
			{
				if (_bucketStaging == value) return;
				_bucketStaging = value;
				if (!value)
				{
					FlushBucketStagingState();
				}
				else
				{
					EmptyFlatStores();
					_frameChannels.Clear();
					_frameBoneSources.Clear();
					_stagingBucketKey = 1;
					_lastConsumedBucketKey = 0;
					_slotsActive = UseShapeSlots;
					_slotSwitchWait = 0f;
					_slotFrameStamp++;
				}
			}
		}


		private int ClampedStagingKey =>
			_stagingBucketKey > _lastConsumedBucketKey ? _stagingBucketKey : _lastConsumedBucketKey + 1;











		internal void BeginStagingFrame(int firstLiveKey, int outputTicks)
		{
			_frameChannels.Clear();
			_frameBoneSources.Clear();
			if (_workingRig.WrittenBones != _writtenBonesReserved) ReserveBoneStaging();

			if (_shapeBuckets.Count > 0)
			{
				_staleKeyScratch.Clear();
				foreach (var kvp in _shapeBuckets)
					if (kvp.Key < firstLiveKey) _staleKeyScratch.Add(kvp.Key);
				for (int i = 0; i < _staleKeyScratch.Count; i++)
				{
					ReleaseShapeBucket(_shapeBuckets[_staleKeyScratch[i]]);
					_shapeBuckets.Remove(_staleKeyScratch[i]);
				}
			}
			if (_boneBuckets.Count > 0)
			{
				_staleKeyScratch.Clear();
				foreach (var kvp in _boneBuckets)
					if (kvp.Key < firstLiveKey) _staleKeyScratch.Add(kvp.Key);
				for (int i = 0; i < _staleKeyScratch.Count; i++)
				{
					ReleaseBoneBucket(_boneBuckets[_staleKeyScratch[i]]);
					_boneBuckets.Remove(_staleKeyScratch[i]);
				}
			}
			if (_claimBuckets.Count > 0)
			{
				_staleKeyScratch.Clear();
				foreach (var kvp in _claimBuckets)
					if (kvp.Key < firstLiveKey) _staleKeyScratch.Add(kvp.Key);
				for (int i = 0; i < _staleKeyScratch.Count; i++)
				{
					ReleaseClaimBucket(_claimBuckets[_staleKeyScratch[i]]);
					_claimBuckets.Remove(_staleKeyScratch[i]);
				}
			}

			BeginSlotStagingFrame(firstLiveKey, outputTicks);
		}

		private readonly List<int> _staleKeyScratch = new List<int>(4);







		private void FlushBucketStagingState()
		{
			FlushSlotStore();
			if (_shapeBuckets.Count > 0)
			{
				_staleKeyScratch.Clear();
				foreach (var kvp in _shapeBuckets) _staleKeyScratch.Add(kvp.Key);
				_staleKeyScratch.Sort();
				for (int i = 0; i < _staleKeyScratch.Count; i++)
				{
					var bucket = _shapeBuckets[_staleKeyScratch[i]];
					foreach (var kvp in bucket)
					{
						if (!_contributions.TryGetValue(kvp.Key, out var dst))
						{
							dst = RentContributionList();
							_contributions[kvp.Key] = dst;
						}
						dst.AddRange(kvp.Value);
						kvp.Value.Clear();
						_listPool.Return(kvp.Value);
					}
					bucket.Clear();
					_shapeBucketPool.Return(bucket);
				}
				_shapeBuckets.Clear();
			}
			if (_boneBuckets.Count > 0)
			{
				_staleKeyScratch.Clear();
				foreach (var kvp in _boneBuckets) _staleKeyScratch.Add(kvp.Key);
				_staleKeyScratch.Sort();
				for (int i = 0; i < _staleKeyScratch.Count; i++)
				{
					var bucket = _boneBuckets[_staleKeyScratch[i]];
					foreach (var kvp in bucket)
					{
						if (!_boneContributions.TryGetValue(kvp.Key, out var dst))
						{
							dst = _bonePushListPool.Rent();
							dst.Clear();
							_boneContributions[kvp.Key] = dst;
						}
						dst.AddRange(kvp.Value);
						kvp.Value.Clear();
						_bonePushListPool.Return(kvp.Value);
					}
					bucket.Clear();
					_boneBucketPool.Return(bucket);
				}
				_boneBuckets.Clear();
			}
			if (_carryShapes != null) { ReleaseShapeBucket(_carryShapes); _carryShapes = null; }
			if (_carryBones != null) { ReleaseBoneBucket(_carryBones); _carryBones = null; }



			ClearRegionClaims();
			_frameChannels.Clear();
			_frameBoneSources.Clear();
			_lastRegionUsagesHeld.Clear();
			_retainConsumedBucket = false;
			_compositeFrameActive = false;
		}




		private void EmptyFlatStores()
		{
			if (_contributions.Count > 0)
			{
				foreach (var kvp in _contributions)
				{
					kvp.Value.Clear();
					_listPool.Return(kvp.Value);
				}
				_contributions.Clear();
			}
			if (_boneContributions.Count > 0)
			{
				foreach (var kvp in _boneContributions)
				{
					kvp.Value.Clear();
					_bonePushListPool.Return(kvp.Value);
				}
				_boneContributions.Clear();
			}
		}

		private void ReleaseShapeBucket(Dictionary<long, List<Contribution>> bucket)
		{
			foreach (var kvp in bucket)
			{
				kvp.Value.Clear();
				_listPool.Return(kvp.Value);
			}
			bucket.Clear();
			_shapeBucketPool.Return(bucket);
		}

		private void ReleaseBoneBucket(Dictionary<int, List<BoneContribution>> bucket)
		{
			foreach (var kvp in bucket)
			{
				kvp.Value.Clear();
				_bonePushListPool.Return(kvp.Value);
			}
			bucket.Clear();
			_boneBucketPool.Return(bucket);
		}

		private Dictionary<long, List<Contribution>> GetOrCreateShapeBucket(int key)
		{
			if (!_shapeBuckets.TryGetValue(key, out var bucket))
			{
				bucket = RentShapeBucket();
				_shapeBuckets[key] = bucket;
			}
			return bucket;
		}

		private Dictionary<long, List<Contribution>> RentShapeBucket()
		{
			if (!_shapeBucketPool.TryRent(out var bucket))
			{
				_shapeBucketPool.Add(new Dictionary<long, List<Contribution>>(_shapeBucketCapacity));
				_shapeBucketPool.TryRent(out bucket);
			}
			return bucket;
		}

		private Dictionary<int, List<BoneContribution>> RentBoneBucket()
		{
			if (!_boneBucketPool.TryRent(out var bucket))
			{
				_boneBucketPool.Add(new Dictionary<int, List<BoneContribution>>(_boneBucketCapacity));
				_boneBucketPool.TryRent(out bucket);
			}
			return bucket;
		}











		internal void SizeShapeBuckets(int boundShapes)
		{
			int capacity = Mathf.Max(ShapeBucketCapacityFloor, Mathf.NextPowerOfTwo(boundShapes));
			if (capacity > _shapeBucketCapacity)
			{
				_shapeBucketCapacity = capacity;
				_shapeBucketPool.Clear();
				SizeSlotStore(capacity);
				SizeSampledBuffers();
			}
			ReserveShapeStaging(boundShapes);
		}




		private void ReserveShapeStaging(int boundShapes)
		{
			_claimListPool.Reserve(MostBucketsLive);
			_totalsPool.Reserve(1);
			_reduceScratchPool.Reserve(1);
			_workingRig.Weights.Reserve(boundShapes);
			if (UseShapeSlots) return;

			while (_shapeBucketPool.Population < MostBucketsLive)
				_shapeBucketPool.Add(new Dictionary<long, List<Contribution>>(_shapeBucketCapacity));
			_listPool.Reserve(boundShapes * MostBucketsLive);
		}



		private void ReserveBoneStaging()
		{
			int written = _workingRig.WrittenBones;
			_writtenBonesReserved = written;

			int capacity = Mathf.Max(BoneBucketCapacityFloor, Mathf.NextPowerOfTwo(written));
			if (capacity > _boneBucketCapacity)
			{
				_boneBucketCapacity = capacity;
				_boneBucketPool.Clear();
			}
			while (_boneBucketPool.Population < MostBucketsLive)
				_boneBucketPool.Add(new Dictionary<int, List<BoneContribution>>(_boneBucketCapacity));
			_bonePushListPool.Reserve(written * MostBucketsLive);
			if (_replayKeyScratch.Capacity < written) _replayKeyScratch.Capacity = written;
		}


		internal int ShapeBucketCapacityForHarness => _shapeBucketCapacity;

		internal Dictionary<int, List<BoneContribution>> GetOrCreateBoneBucket(int key)
		{
			if (!_boneBuckets.TryGetValue(key, out var bucket))
			{
				bucket = RentBoneBucket();
				_boneBuckets[key] = bucket;
			}
			return bucket;
		}








		internal void BeginBucketResolve(int bucketKey)
		{
			Dictionary<long, List<Contribution>> shapes = _idleContributions;
			if (!_slotsActive)
			{
				_shapeBuckets.TryGetValue(bucketKey, out shapes);
				if (shapes == null) shapes = RentShapeBucket();
				else _shapeBuckets.Remove(bucketKey);
			}
			_boneBuckets.TryGetValue(bucketKey, out var bones);
			if (bones == null) bones = RentBoneBucket();
			else _boneBuckets.Remove(bucketKey);
			_claimBuckets.TryGetValue(bucketKey, out var claims);
			if (claims == null) claims = _claimListPool.Rent();
			else _claimBuckets.Remove(bucketKey);



			_contributions = shapes;
			_boneContributions = bones;
			_claims = claims;
			_retainConsumedBucket = true;
			_lastConsumedBucketKey = bucketKey;
			if (_slotsActive) ApplySlotBucket(bucketKey);



			if (_carryShapes != null)
			{
				_bucketChannelScratch.Clear();
				foreach (var kvp in shapes)
				{
					var list = kvp.Value;
					for (int i = 0; i < list.Count; i++)
						if (list[i].Channel != null)
							_bucketChannelScratch.Add(list[i].Channel);
				}
				foreach (var kvp in _carryShapes)
				{
					var src = kvp.Value;
					for (int i = 0; i < src.Count; i++)
					{
						var c = src[i];
						if (c.Channel == null) continue;
						if (!_frameChannels.Contains(c.Channel)) continue;
						if (_bucketChannelScratch.Contains(c.Channel)) continue;
						if (!shapes.TryGetValue(kvp.Key, out var dst))
						{
							dst = RentContributionList();
							shapes[kvp.Key] = dst;
						}
						dst.Add(c);
					}
				}
			}


			if (_carryBones != null)
			{
				_bucketBoneSourceScratch.Clear();
				foreach (var kvp in bones)
				{
					var list = kvp.Value;
					for (int i = 0; i < list.Count; i++)
						_bucketBoneSourceScratch.Add(list[i].SourceId);
				}
				foreach (var kvp in _carryBones)
				{
					var src = kvp.Value;
					for (int i = 0; i < src.Count; i++)
					{
						var c = src[i];
						if (!_frameBoneSources.Contains(c.SourceId)) continue;
						if (_bucketBoneSourceScratch.Contains(c.SourceId)) continue;
						if (!bones.TryGetValue(kvp.Key, out var dst))
						{
							dst = _bonePushListPool.Rent();
							dst.Clear();
							bones[kvp.Key] = dst;
						}
						dst.Add(c);
					}
				}
			}





			if (_carryClaims != null)
			{
				for (int i = 0; i < _carryClaims.Count; i++)
				{
					var carried = _carryClaims[i];
					if (carried.Claimant == null) continue;
					if (!_frameChannels.Contains(carried.Claimant)) continue;
					if (PushedFresh(shapes, carried.Claimant)) continue;

					bool superseded = false;
					for (int j = 0; j < claims.Count; j++)
					{
						if (!ReferenceEquals(claims[j].Claimant, carried.Claimant) ||
						    claims[j].Region != carried.Region) continue;
						superseded = true;
						break;
					}
					if (!superseded) claims.Add(carried);
				}
			}


			if (_compositeFrameActive && _frameSampled.Count > 0 && !_slotBucketOpen)
			{
				for (int i = 0; i < _frameSampled.Count; i++)
				{
					var pair = _frameSampled[i];
					if (!shapes.TryGetValue(pair.Key, out var dst))
					{
						dst = RentContributionList();
						shapes[pair.Key] = dst;
					}
					dst.Add(pair.Value);
				}
			}
		}




		private bool PushedFresh(Dictionary<long, List<Contribution>> shapes, IBlendChannel channel)
		{
			if (_slotBucketOpen)
				return _slotOpenBucket != null && _slotChannelIndex != null && _slotChannelIndex.TryGetValue(channel, out int c)
				       && c < _slotOpenBucket.ChannelEntries.Length && _slotOpenBucket.ChannelEntries[c] > 0;
			if (_carryShapes != null) return _bucketChannelScratch.Contains(channel);
			foreach (var kvp in shapes)
			{
				var list = kvp.Value;
				for (int i = 0; i < list.Count; i++)
					if (ReferenceEquals(list[i].Channel, channel)) return true;
			}
			return false;
		}






		internal void EndBucketResolve()
		{


			if (!_retainConsumedBucket) return;
			if (_carryShapes != null) ReleaseShapeBucket(_carryShapes);
			if (_carryBones != null) ReleaseBoneBucket(_carryBones);
			if (_carryClaims != null) ReleaseClaimBucket(_carryClaims);
			if (_slotBucketOpen) EndSlotBucket();
			else _carryShapes = _contributions;
			_carryBones = _boneContributions;
			_carryClaims = _claims;
			_contributions = _idleContributions;
			_boneContributions = _idleBoneContributions;
			_claims = _idleClaims;
			_retainConsumedBucket = false;
		}











		internal void DiscardStagedBuckets(int firstKey, int count, int rescueKey)
		{
			for (int i = 0; i < count; i++)
			{
				int key = firstKey + i;
				if (_shapeBuckets.TryGetValue(key, out var shapes))
				{
					foreach (var kvp in shapes)
					{
						var list = kvp.Value;
						for (int c = 0; c < list.Count; c++)
						{
							var contribution = list[c];
							if (contribution.Channel == null) continue;
							if (_frameChannels.Contains(contribution.Channel)) continue;
							var rescue = GetOrCreateShapeBucket(rescueKey);
							if (!rescue.TryGetValue(kvp.Key, out var dst))
							{
								dst = RentContributionList();
								rescue[kvp.Key] = dst;
							}
							dst.Add(contribution);
						}
					}
					ReleaseShapeBucket(shapes);
					_shapeBuckets.Remove(key);
				}
				if (_slotsActive) DiscardSlotBucket(key, rescueKey);


				if (_boneBuckets.TryGetValue(key, out var bones))
				{
					ReleaseBoneBucket(bones);
					_boneBuckets.Remove(key);
				}



				if (_claimBuckets.TryGetValue(key, out var claims))
				{
					ReleaseClaimBucket(claims);
					_claimBuckets.Remove(key);
				}
			}
		}





		internal void AdvanceGateHeldTicks(float dtPerTick, int ticks)
		{
			if (ticks <= 0) return;
			if (!_regionScopeConfig.AnyPerRegion) return;
			_presenceGate.Tick(_lastRegionUsagesHeld, GateSettings, dtPerTick, ticks);
		}








		internal void BeginCompositeFrameCapture(int firstBucketKey, int bucketCount)
		{
			SnapshotBucketBonePoses(firstBucketKey, bucketCount);
			CaptureEndEffectors();
			SampleChannelsAtFrameEntry(firstBucketKey, bucketCount);
			_compositeFrameActive = true;
			_compositeFrames++;
		}







		internal void EndCompositeFrame()
		{
			_compositeFrameActive = false;
			RetireResolveBases();
		}





		internal bool ContentStampCaptureForHarness
		{
			get => _contentStampCapture;
			set
			{
				_contentStampCapture = value;
				if (value)
				{
					_shapeStampsCur.Clear();
					_shapeStampsPrev.Clear();
					_boneStampsCur.Clear();
					_boneStampsPrev.Clear();
				}
			}
		}


		internal IReadOnlyDictionary<string, ContentStamp> ShapeStampsCurForHarness => _shapeStampsCur;


		internal IReadOnlyDictionary<string, ContentStamp> ShapeStampsPrevForHarness => _shapeStampsPrev;


		internal IReadOnlyDictionary<int, ContentStamp> BoneStampsCurForHarness => _boneStampsCur;


		internal IReadOnlyDictionary<int, ContentStamp> BoneStampsPrevForHarness => _boneStampsPrev;



		internal int GateFrameForHarness => _presenceGate.FrameForHarness;

		private void LateUpdate()
		{
			if (SelfTickSuppressed) return;






			bool hold = _boneHoldLifetime && !HoldSystemSuppressed;


			if (!_workingRig.IsOpen) PrepareSampling();
			_workingRig.Open();
			_selfTickResolve = true;
			try
			{
				if (hold) SnapshotReplayBases();
				ManualResolve();
				if (hold) ComposeHeldBoneWrites();
			}
			catch { _workingRig.Abandon(); throw; }
			finally
			{
				_selfTickResolve = false;
				_workingRig.Close();
			}
		}






		internal int ResolveOrdinal
		{
			get
			{


				WaitForSolve();
				return _resolveOrdinal;
			}
			private set => _resolveOrdinal = value;
		}

		private int _resolveOrdinal;












		internal void ManualResolve()
		{
			if (SetAsideManualResolve()) return;


			WireWorkingRigReports();
			if (!_workingRig.IsOpen) PrepareSampling();
			_workingRig.Open();
			try { ResolveOnce(); }
			catch { _workingRig.Abandon(); throw; }
			finally { _workingRig.Close(); }
		}

		private void ResolveOnce()
		{
#if FACECUE_PROFILERMARKERS
			using var _ = s_MarkerManualResolve.Auto();
#endif
			ResolveOrdinal++;


			_outputClockTime += _timeProvider.DeltaTime;






			ClearResolveWrites();



			if (_contentStampCapture)
			{
				(_shapeStampsPrev, _shapeStampsCur) = (_shapeStampsCur, _shapeStampsPrev);
				(_boneStampsPrev, _boneStampsCur) = (_boneStampsCur, _boneStampsPrev);
				_shapeStampsCur.Clear();
				_boneStampsCur.Clear();
			}

#if FACECUE_PROFILERMARKERS
			using (s_MarkerPreResolve.Auto())
#endif
			{
				OnPreResolve?.Invoke();
			}





			if (!_compositeFrameActive)
			{
#if FACECUE_PROFILERMARKERS
				using (s_MarkerSnapshotBones.Auto())
#endif
				{
					SnapshotBonePoses();
				}
#if FACECUE_PROFILERMARKERS
				using (s_MarkerCaptureEE.Auto())
#endif
				{
					CaptureEndEffectors();
				}
			}
#if FACECUE_PROFILERMARKERS
			using (s_MarkerResolveShapes.Auto())
#endif
			{
				ResolveBlendshapes();
				ReleaseDepartedShapes();
			}
#if FACECUE_PROFILERMARKERS
			using (s_MarkerResolveBones.Auto())
#endif
			{
				ResolveBones();
			}
#if FACECUE_PROFILERMARKERS
			using (s_MarkerPostResolve.Auto())
#endif
			{
				OnPostResolveInPass?.Invoke();

				WriteIrisShapes();

				if (OnPostResolve != null) QueuePostResolve();
			}
#if FACECUE_PROFILERMARKERS
			using (s_MarkerCorrectEE.Auto())
#endif
			{
				CorrectEndEffectors();
			}
		}

		private void ResolveBlendshapes()
		{
			_workingRig.Weights.ResolvedSinceGather = true;
			if (_slotBucketOpen)
			{
				ResolveSlots();
				return;
			}

			if (_contributions.Count == 0)
			{


				if (_regionScopeConfig.AnyPerRegion)
				{
					if (OutputTicksForResolve > 0)
						_presenceGate.DecayAll(GateSettings, OutputTickDelta, OutputTicksForResolve);
					else
						_presenceGate.DecayAll(GateSettings, _timeProvider.DeltaTime);
				}
				if (_bucketStaging) _lastRegionUsagesHeld.Clear();


				if (!_retainConsumedBucket) _claims.Clear();
				return;
			}

			try
			{


#if FACECUE_PROFILERMARKERS
				using (s_MarkerScanOverrides.Auto())
#endif
				{
					ScanOverridesAndSample();
				}







				bool anyPerRegion = _regionScopeConfig.AnyPerRegion;
				if (anyPerRegion)
				{
#if FACECUE_PROFILERMARKERS
					using (s_MarkerRegionUsage.Auto())
#endif
					{
						ComputeRegionUsages();
						if (_bucketStaging)
						{

							_lastRegionUsagesHeld.Clear();
							foreach (var kvp in _regionUsages)
								_lastRegionUsagesHeld[kvp.Key] = kvp.Value;
						}
						if (OutputTicksForResolve > 0)
							_presenceGate.Tick(_regionUsages, GateSettings, OutputTickDelta, OutputTicksForResolve);
						else
							_presenceGate.Tick(_regionUsages, GateSettings, _timeProvider.DeltaTime);
					}
				}




#if FACECUE_PROFILERMARKERS
				using (s_MarkerResolve.Auto())
#endif
				{
					foreach (var kvp in _contributions)
					{
						var list = kvp.Value;

						if (_contentStampCapture)
						{
							for (int i = 0; i < list.Count; i++)
							{
								var c = list[i];
								if (c.Channel == null) continue;
								if (!_shapeStampsCur.TryGetValue(c.Channel.Id, out var s) ||
								    c.ContentOrdinal >= s.Ordinal)
									_shapeStampsCur[c.Channel.Id] = new ContentStamp(c.ContentOrdinal, c.ContentTime);
							}
						}

						if (list.Count > 0 && _workingRig.Weights.IsThere(list[0].Smr))
						{
							var first = list[0];


							var scratch = _reduceScratchPool.Rent();
							var totals = _totalsPool.Rent();
							totals.Clear();

#if FACECUE_PROFILERMARKERS
							s_MarkerReduce.Begin();
#endif
							ContributionReducer.Reduce(list, totals, scratch,
								out bool isOverride, out float overrideValue);
#if FACECUE_PROFILERMARKERS
							s_MarkerReduce.End();
#endif

							float final;
							if (isOverride)
							{
								final = overrideValue;
							}
							else
							{
								var shapeScope = _regionScopeConfig.GetForRegion(first.Region);
								bool perRegion = shapeScope == BlendUsageScope.PerRegion;
								var input = new BlendInput(
									totals, first.Region, _outputClampMax,
									shapeScope, _blendUsageCombine,
									perRegion ? _presenceGate.Peers : null,
									_regionGateMode,
									kvp.Key,
									_claims.Count > 0 ? _claims : null,
									_claimCombine);
#if FACECUE_PROFILERMARKERS
								s_MarkerBlend.Begin();
#endif
								final = _blendshapeBlender.Blend(input);
#if FACECUE_PROFILERMARKERS
								s_MarkerBlend.End();
#endif
							}

							final = Mathf.Clamp(final, 0f, _outputClampMax);

							int weightSlot;
#if FACECUE_PROFILERMARKERS
							using (s_MarkerSmrWrite.Auto())
#endif
							{
								weightSlot = WriteShapeWeight(kvp.Key, first.Smr, first.BlendIndex, final);
							}
							if (DisplaySmoothingCapture != null)
								DisplaySmoothingCapture[kvp.Key] = new FacialDisplaySmoothing.ShapeWrite
								{
									Smr = first.Smr,
									BlendIndex = first.BlendIndex,
									WeightSlot = weightSlot,
									Weight = final
								};


							scratch.Clear();
							_reduceScratchPool.Return(scratch);
							totals.Clear();
							_totalsPool.Return(totals);
						}




						if (!_retainConsumedBucket)
						{
							list.Clear();
							_listPool.Return(list);
						}
					}
				}
			}
			finally
			{



				if (!_retainConsumedBucket) { _contributions.Clear(); _claims.Clear(); }
				_overrideShapes.Clear();
				_regionUsages.Clear();
			}
		}






		private void ScanOverridesAndSample()
		{
			foreach (var kvp in _contributions)
			{
				var list = kvp.Value;
				for (int i = 0; i < list.Count; i++)
				{
					if (list[i].Channel != null &&
					    list[i].Channel.Mode == CrossChannelMode.Override)
					{
						_overrideShapes.Add(kvp.Key);
						break;
					}
				}
			}





			if (!_suppressSampledChannels && _sampledChannels.Count > 0 && !_compositeFrameActive)
			{
#if FACECUE_PROFILERMARKERS
				using (s_MarkerSample.Auto())
#endif
				{
					for (int s = 0; s < _sampledChannels.Count; s++)
					{
						var ch = _sampledChannels[s];
						if (ch == null) continue;
						SampleChannel(ch, s);
					}
				}
			}
		}




		private readonly List<KeyValuePair<long, Contribution>> _frameSampled =
			new List<KeyValuePair<long, Contribution>>(8);
		private HashSet<long> _sampleUnionScratch = new HashSet<long>();
		private int _sampleUnionRoom;



		private void SizeSampledBuffers()
		{
			int channels = _sampledChannels.Count;
			if (channels == 0) return;
			int shapes = Mathf.Max(_shapeBucketCapacity, _slotShapes != null ? _slotShapes.Length : 0);
			if (_frameSampled.Capacity < shapes * channels) _frameSampled.Capacity = shapes * channels;
			if (_sampleUnionRoom < shapes)
			{
				_sampleUnionScratch = new HashSet<long>(shapes);
				_sampleUnionRoom = shapes;
			}
			SizeSlotReadings(shapes * channels);
			int slots = _workingRig.Weights.Capacity;
			if (_sampledCover.Length < slots) System.Array.Resize(ref _sampledCover, slots);
		}






		private const int SampledCoverWidth = 64;
		private ulong[] _sampledCover = new ulong[0];
		private int _sampledCoverCount;
		private System.Action _refreshSampledCover;

		[MainThreadOnly]
		private void RebuildSampledCover()
		{
			FaceCueMainThread.Require();
			System.Array.Clear(_sampledCover, 0, _sampledCoverCount);
			_sampledCoverCount = 0;
			if (_refreshSampledCover == null)
			{
				_refreshSampledCover = RefreshSampledCover;
				HookBeforeGather();
			}
			RefreshSampledCover();


			PendingWeights weights = _workingRig.Weights;
			for (int slot = 0, count = weights.Count; slot < count; slot++)
				if (!SampledCoversAny(slot)) weights.ForgetReading(slot);
			_sampledCoversAny ??= SampledCoversAny;
			weights.DropUncovered(_sampledCoversAny);
		}

		private System.Func<int, bool> _sampledCoversAny;



		[MainThreadOnly]
		private void RefreshSampledCover()
		{
			FaceCueMainThread.Require();
			int channels = _sampledChannels.Count;
			if (channels == 0) return;
			for (int i = 0; i < channels; i++)
				if (_sampledChannels[i] is ScopedSampledChannel scoped) scoped.SnapshotProfile();

			PendingWeights weights = _workingRig.Weights;
			int count = weights.Count;
			if (count <= _sampledCoverCount || SampledCoverOffForHarness) return;
			if (_sampledCover.Length < weights.Capacity) System.Array.Resize(ref _sampledCover, weights.Capacity);

			int width = Mathf.Min(channels, SampledCoverWidth);
			for (int slot = _sampledCoverCount; slot < count; slot++)
			{
				SkinnedMeshRenderer smr = weights.RendererAt(slot);
				ulong bits = 0;
				if (smr != null)
				{
					int blendIndex = weights.BlendIndexAt(slot);
					for (int i = 0; i < width; i++)
					{
						var ch = _sampledChannels[i];
						if (ch == null || !ch.AppliesTo(smr, blendIndex)) continue;
						bits = 1UL << i;
						break;
					}
					if (bits != 0) weights.MarkCovered(slot);
				}
				_sampledCover[slot] = bits;
			}
			_sampledCoverCount = count;
		}



		private bool SampledCovers(int slot, int channel)
		{
			if (slot >= _sampledCoverCount) return false;
			if (channel >= SampledCoverWidth)
			{

				if (_sampledCover[slot] != 0) return false;
				PendingWeights weights = _workingRig.Weights;
				SkinnedMeshRenderer smr = weights.RendererAt(slot);
				int blendIndex = weights.BlendIndexAt(slot);
				for (int i = SampledCoverWidth; i < channel; i++)
				{
					var before = _sampledChannels[i];
					if (before != null && before.AppliesTo(smr, blendIndex)) return false;
				}
				var ch = _sampledChannels[channel];
				return ch != null && ch.AppliesTo(smr, blendIndex);
			}
			return (_sampledCover[slot] & (1UL << channel)) != 0;
		}


		private bool SampledCoversAny(int slot)
		{
			for (int i = 0; i < _sampledChannels.Count; i++)
				if (SampledCovers(slot, i)) return true;
			return false;
		}


		internal int SampledReadingsForHarness => _sampledReadings;

		internal bool SampledCoverOffForHarness { get; set; }
		internal int CompositeFramesForHarness => _compositeFrames;
		private int _sampledReadings;
		private int _compositeFrames;

		private void SampleChannelsAtFrameEntry(int firstBucketKey, int bucketCount)
		{
			_frameSampled.Clear();
			if (_suppressSampledChannels || _sampledChannels.Count == 0) return;
			SampleUnionAtFrameEntry(firstBucketKey, bucketCount);
		}


		private void SampleUnionAtFrameEntry(int firstBucketKey, int bucketCount)
		{
#if FACECUE_PROFILERMARKERS
			using (s_MarkerSample.Auto())
#endif
			{
				if (_slotsActive)
				{
					SampleSlotsAtFrameEntry(firstBucketKey, bucketCount);
					return;
				}

				_sampleUnionScratch.Clear();



				for (int b = 0; b <= bucketCount; b++)
				{
					Dictionary<long, List<Contribution>> source;
					if (b < bucketCount)
					{
						if (!_shapeBuckets.TryGetValue(firstBucketKey + b, out source)) continue;
					}
					else
					{
						source = _carryShapes;
						if (source == null) continue;
					}
					foreach (var kvp in source)
					{
						long key = kvp.Key;
						if (!_sampleUnionScratch.Add(key)) continue;
						var list = kvp.Value;
						if (list.Count == 0) continue;
						var first = list[0];
						if (!_workingRig.Weights.IsThere(first.Smr)) continue;

						bool isOverride = false;
						for (int i = 0; i < list.Count; i++)
						{
							if (list[i].Channel != null &&
							    list[i].Channel.Mode == CrossChannelMode.Override)
							{
								isOverride = true;
								break;
							}
						}
						if (isOverride) continue;

						int weightSlot = _workingRig.Weights.SlotFor(key, first.Smr, first.BlendIndex);
						if (!SampledCoversAny(weightSlot)) continue;
						if (!TakeReading(weightSlot, out float current)) continue;

						for (int s = 0; s < _sampledChannels.Count; s++)
						{
							var ch = _sampledChannels[s];
							if (ch == null) continue;
							if (!SampledCovers(weightSlot, s)) continue;
							_frameSampled.Add(new KeyValuePair<long, Contribution>(key,
								new Contribution(first.Smr, first.BlendIndex, current,
									first.Region, ch, WithinChannelOperation.Replace)));
							_sampledReadings++;
						}
					}
				}
			}
		}

















		internal void AdvanceGateForReplay(float dt)
		{
			if (!_regionScopeConfig.AnyPerRegion) return;

			if (_contributions.Count == 0)
			{
				_presenceGate.DecayAll(GateSettings, dt);
				return;
			}

			try
			{
				ScanOverridesAndSample();
				ComputeRegionUsages();
				_presenceGate.Tick(_regionUsages, GateSettings, dt);



				foreach (var kvp in _contributions)
				{
					var list = kvp.Value;
					list.Clear();
					_listPool.Return(list);
				}
			}
			finally
			{
				_contributions.Clear();
				_overrideShapes.Clear();
				_regionUsages.Clear();
			}
		}










		private void ComputeRegionUsages()
		{
			float maxValue = _outputClampMax;
			if (maxValue <= 0f) maxValue = FacialConstants.CueDriveMaxWeight;

			foreach (var kvp in _contributions)
			{
				if (_overrideShapes.Contains(kvp.Key)) continue;

				var list = kvp.Value;
				for (int i = 0; i < list.Count; i++)
				{
					var c = list[i];
					if (c.Channel == null) continue;
					var mode = c.Channel.Mode;
					if (mode != CrossChannelMode.Blend && mode != CrossChannelMode.Sampled) continue;
					if (c.Channel is BlendChannel blend && !blend.CountsForRegionPresence) continue;

					float usage = Mathf.Clamp01(c.PeakValue / maxValue);
					if (usage <= 0f) continue;

					var key = new RegionUsageKey(c.Channel, c.Region);
					if (!_regionUsages.TryGetValue(key, out float existing) || usage > existing)
						_regionUsages[key] = usage;
				}
			}
		}










		private void SampleChannel(IBlendChannel channel, int index)
		{
			foreach (var kvp in _contributions)
			{
				long key = kvp.Key;
				if (_overrideShapes.Contains(key)) continue;

				var list = kvp.Value;
				if (list.Count == 0) continue;
				var first = list[0];
				if (!_workingRig.Weights.IsThere(first.Smr)) continue;

				int weightSlot = _workingRig.Weights.SlotFor(key, first.Smr, first.BlendIndex);
				if (!SampledCovers(weightSlot, index)) continue;
				if (!TakeReading(weightSlot, out float current)) continue;

				list.Add(new Contribution(first.Smr, first.BlendIndex, current,
					first.Region, channel, WithinChannelOperation.Replace));
				_sampledReadings++;
			}
		}

		private static long MakeKey(SkinnedMeshRenderer smr, int blendIndex)
			=> ((long)smr.GetHashCode() << 32) | (uint)blendIndex;
	}
}
