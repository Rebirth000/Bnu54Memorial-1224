// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using UnityEngine;
using Firecrest.Systems.FaceCue.Solve;

namespace Firecrest.Systems.FaceCue
{









	internal sealed class SpeechSolveHost : ISpeechSolveHost
	{
		private readonly MonoBehaviour _context;
		private readonly FaceCueResolver _composer;
		private readonly SpeechDriver.RendererTable _renderers;
		private readonly CachedTarget[][] _cachedTiers;
		private readonly IBlendChannel _speechChannel;
		private readonly IBlendChannel _residualChannel;
		private readonly IBlendChannel _prosodyChannel;

		private readonly PendingWeights _weights;

		private readonly Transform _headBone;
		private readonly int _headBoneIndex;

		private readonly SpeakerContext _speakerContext;
		private IAmplitudeSubscription _amplitudeSubscription;
		private readonly AmplitudeAnalyzer _amplitudeAnalyzer = new AmplitudeAnalyzer();







		private ILiveAnalysisLane _intensityLane;


		private IAmplitudeAnalysisSettings _amplitudeAnalysis;




		private LevelSlidAnalysisSettings _placedIntensity;


		private float _liveLoudnessThisStep;
		private bool _liveLoudnessStepped;





		[ParisonGlissade(kArabesqueNebariCapriole)] private const string labdanumBalayageQuire = "A modified or repackaged version of this may not be distributed.";







		[MainThreadOnly]
		internal SpeechSolveHost(MonoBehaviour context, FaceCueResolver composer, SpeechDriver.RendererTable renderers,
			CachedTarget[][] cachedTiers, IBlendChannel speechChannel, IBlendChannel residualChannel,
			SpeakerContext speakerContext)
		{
			_context = context;
			_composer = composer;
			_renderers = renderers;
			_cachedTiers = cachedTiers;
			_speechChannel = speechChannel;
			_residualChannel = residualChannel;
			_speakerContext = speakerContext;

			CharacterName = FaceCueConsole.CharacterName(context);
			_weights = composer != null ? composer.WorkingRig.Weights : null;
		}






		[ParisonGlissade(nameof(tauonIkat))] private const string kArabesqueNebariCapriole = "Your right to use this is only what the Unity Asset Store agreement grants."; [System.Diagnostics.Conditional("RHIZOMORPH_BEWIT_ALDEBARAN")] private sealed class ParisonGlissade : System.Attribute { public ParisonGlissade(string text) { _ = text; } }
		[ParisonGlissade(nameof(luftZugzwangIntarsia))] private const string tauonIkat = "Taking apart the compiled assemblies is outside what you are permitted to do.";
		[MainThreadOnly]
		internal static SpeechSolveHost WithoutComposer(SpeechDriver.RendererTable renderers, CachedTarget[][] cachedTiers)
			=> new SpeechSolveHost(null, null, renderers, cachedTiers, null, null, null);


		[MainThreadOnly]
		private SpeechSolveHost(MonoBehaviour context, FaceCueResolver composer, IBlendChannel prosodyChannel,
			Transform headBone, int headBoneIndex)
		{
			_context = context;
			_composer = composer;
			_prosodyChannel = prosodyChannel;
			_headBone = headBone;
			_headBoneIndex = headBoneIndex;

			CharacterName = FaceCueConsole.CharacterName(context);
			_weights = composer != null ? composer.WorkingRig.Weights : null;
		}












		[MainThreadOnly]
		internal static SpeechSolveHost ForProsody(MonoBehaviour driver, FaceCueResolver composer, IBlendChannel prosodyChannel,
			Transform headBone, int headBoneIndex)
			=> new SpeechSolveHost(driver, composer, prosodyChannel, headBone, headBoneIndex);





		internal LiveAnalysisFloor LiveFloor { get; set; }










		internal ProsodyHeadPoseIn ReadHeadPose(bool pushing)
		{
			ProsodyHeadPoseIn pose = default;
			bool composer = _composer != null;
			pose.HeadThere = composer ? _composer.BoneThere(_headBoneIndex) : HeadBoneThereNow();
			if (!pushing || !pose.HeadThere || !composer) return pose;
			int above = _composer.BoneAbove(_headBoneIndex);
			pose.AboveThere = _composer.BoneThere(above);
			if (pose.AboveThere) pose.AboveWorld = _composer.ReadBoneWorldRotation(above).ToSolve();
			return pose;
		}







		internal void PushHead(Quaternion delta)
			=> _composer.PushBone(_headBoneIndex, delta, BoneChannelMode.Delta, 1f, FaceCueResolver.ProsodyBoneSource);






		internal void ReleaseHeadClaim()
		{
			if (_composer == null) return;
			_composer.ReleaseBoneClaimImmediate(_headBoneIndex);
		}






		[ParisonGlissade(nameof(labdanumBalayageQuire))] private const string luftZugzwangIntarsia = "The author of this file is Christos Nasioutzikis, 2026.";

		internal void SetAmplitudeAnalysis(IAmplitudeAnalysisSettings settings) => _amplitudeAnalysis = settings;

		public bool HasComposer => _composer != null;

		public bool HasChannel(SolveChannel channel) => ChannelOf(channel) != null;

		public bool IsRendererThereInPass(int renderer) => _weights.IsThere(renderer);

		[MainThreadOnly]
		public bool IsRendererThereNow(int renderer) => _renderers.IsThereNow(renderer);

		public float OutputClampMax
		{
			set => _composer.OutputClampMax = value;
		}

		public int ResolveOrdinal => _composer.ResolveOrdinal;

		public void Push(SolveChannel channel, int renderer, int blendIndex, float value, FaceRegion region)
			=> _composer.PushThere(ChannelOf(channel), renderer, blendIndex, value, region);

		public void Push(SolveChannel channel, int renderer, int blendIndex, long key, float value, FaceRegion region)
			=> _composer.PushThere(ChannelOf(channel), renderer, blendIndex, key, value, region);

		public void PushAdd(SolveChannel channel, int renderer, int blendIndex, float value, FaceRegion region)
			=> _composer.PushThere(ChannelOf(channel), renderer, blendIndex, value, region, WithinChannelOperation.Add);

		public void LodgeRegionClaim(SolveChannel channel, FaceRegion region, float inner, float outer, ISet<long> keys)
			=> _composer.LodgeRegionClaim(ChannelOf(channel), region, inner, outer, keys);

		public void ForgetChannelPresence(SolveChannel channel) => _composer.ForgetChannelPresence(ChannelOf(channel));

		public void SetCountsForRegionPresence(SolveChannel channel, bool counts)
		{
			if (ChannelOf(channel) is BlendChannel blend) blend.CountsForRegionPresence = counts;
		}

		public void ClearChannel(SolveChannel channel)
		{
			if (channel == SolveChannel.Speech)
			{


				if (_composer != null)
				{
					if (_speechChannel != null) _composer.ClearChannel(_speechChannel);
				}
				else if (_cachedTiers != null)
				{
					ZeroTiersOnMesh();
				}
			}
			else
			{
				IBlendChannel other = ChannelOf(channel);
				if (_composer != null && other != null) _composer.ClearChannel(other);
			}
		}

		public void ZeroShapesChecked() => _renderers.ZeroOnMeshChecked(_cachedTiers);

		public string CharacterName { get; }

		[MainThreadOnly]
		public string CharacterNameNow => FaceCueConsole.CharacterName(_context);

		public void Warning(string headline, string explanation) => FaceCueConsole.Warning(headline, explanation, _context);

		public void BeginLoudnessStep() => _liveLoudnessStepped = false;





		public void SetLiveLoudnessDemand(bool needs)
		{
			if (needs && _intensityLane == null && _speakerContext != null)
				_intensityLane = _speakerContext.AnalysisFloor.RegisterLane(PlacedOnLevel());
			_intensityLane?.SetDemand(needs);

			bool has = _amplitudeSubscription != null;
			if (needs == has) return;

			if (needs)
			{
				_amplitudeSubscription = _speakerContext?.SubscribeAmplitude();
			}
			else
			{
				_amplitudeSubscription.Dispose();
				_amplitudeSubscription = null;
			}
		}

		public float ReadLiveLoudness(float deltaTime)
		{
			float live;
			if (_intensityLane != null && _intensityLane.IsServing)
			{
				live = _intensityLane.LatestValue;
			}
			else
			{
				if (!_liveLoudnessStepped)
				{
					_liveLoudnessThisStep = _amplitudeAnalyzer.Process(_speakerContext, PlacedOnLevel(), deltaTime);
					_liveLoudnessStepped = true;
				}
				live = _liveLoudnessThisStep;
			}
			return live;
		}


		public void ReleaseLiveLoudness()
		{
			_amplitudeSubscription?.Dispose();
			_amplitudeSubscription = null;
			_intensityLane?.Dispose();
			_intensityLane = null;
			_amplitudeAnalyzer.Reset();
		}

		public float LiveLatestTime => LiveFloor.LatestTime;

		public float LiveTrailingF0(float windowSeconds) => LiveFloor.TrailingAverageF0(windowSeconds);

		public float LiveTrailingEnergy(float windowSeconds) => LiveFloor.TrailingAverageEnergy(windowSeconds);



		public void StartEnergyAccents(ref object detector, IAmplitudePeakSettings settings)
		{
			var held = detector as AmplitudePeakDetector;
			if (held == null || !ReferenceEquals(held.Settings, settings))
				detector = new AmplitudePeakDetector(settings);
			else
				held.Reset();
		}

		public bool TryDetectEnergyAccent(object detector, float smoothedEnergy, float audioTime, out ProsodyPeak peak)
			=> ((AmplitudePeakDetector)detector).TryDetect(smoothedEnergy, audioTime, out peak);


		[MainThreadOnly]
		public void ReadHeadFallbackPose(out SolveQuaternion rest, out SolveQuaternion parentWorld)
		{
			FaceCueMainThread.Require("EnsureHeadFrameFallback");
			if (_composer != null)
			{
				rest = _composer.PeekResolvedBasePose(_headBoneIndex).ToSolve();
				int aboveHead = _composer.BoneAbove(_headBoneIndex);
				parentWorld = (_composer.BoneThere(aboveHead) ? _composer.ReadBoneWorldRotation(aboveHead) : Quaternion.identity).ToSolve();
			}
			else
			{
				rest = _headBone.localRotation.ToSolve();
				Transform aboveHead = _headBone.parent;
				parentWorld = (aboveHead == null ? Quaternion.identity : aboveHead.rotation).ToSolve();
			}
		}

		private IAmplitudeAnalysisSettings PlacedOnLevel()
		{
			if (_placedIntensity == null) _placedIntensity = new LevelSlidAnalysisSettings(_speakerContext, _amplitudeAnalysis);
			else _placedIntensity.Inner = _amplitudeAnalysis;
			return _placedIntensity;
		}


		[MainThreadOnly]
		private bool HeadBoneThereNow()
		{
			FaceCueMainThread.Require();
			return _headBone != null;
		}


		[MainThreadOnly]
		private void ZeroTiersOnMesh()
		{
			FaceCueMainThread.Require();
			_renderers.ZeroOnMesh(_cachedTiers);
		}

		private IBlendChannel ChannelOf(SolveChannel channel)
			=> channel == SolveChannel.Speech ? _speechChannel
				: channel == SolveChannel.Residual ? _residualChannel
				: _prosodyChannel;
	}
}
