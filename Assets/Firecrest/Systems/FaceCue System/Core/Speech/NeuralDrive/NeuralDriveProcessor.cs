// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{











	internal class NeuralDriveProcessor : ISpeechBackend
	{





		private struct MappedShape
		{
			public int DataIndex;
			public SkinnedMeshRenderer Smr;
			public int BlendIndex;
			public FaceRegion Region;
			public float Scale;
			public bool IsDiv2;
		}

		private MappedShape[] _mappedShapes;



		private int[] _emoteWeightSlots;
		private float[] _sampleBuffer;
		private bool _bufferReady;

		private SkinnedMeshRenderer[] _boundRenderers = System.Array.Empty<SkinnedMeshRenderer>();

		public IReadOnlyList<SkinnedMeshRenderer> BoundRenderers => _boundRenderers;





		private readonly SpeechCueRigMap _map;
		private readonly bool _verbose;
		private readonly FaceCueResolver _composer;
		private readonly IBlendChannel _speechChannel;




#if FACECUE_PROFILERMARKERS
		private static readonly ProfilerMarker s_MarkerProcessFrame =
			new ProfilerMarker("PhonemeCue.Neural.ProcessFrame");
		private static readonly ProfilerMarker s_MarkerApplyBuffer =
			new ProfilerMarker("PhonemeCue.Neural.ApplyBuffer");
#endif



















		public NeuralDriveProcessor(
			SpeechCueRigMap map,
			bool verbose,
			MonoBehaviour context,
			IFacialTimeProvider timeProvider,
			FaceCueResolver composer,
			IBlendChannel speechChannel)
		{
			_ = context;
			_ = timeProvider;
			_map = map;
			_verbose = verbose;
			_composer = composer;
			_speechChannel = speechChannel;
		}


		[AscusColophon(_caprioleZugzwangHyperon)] private const string kSillageBasidiumHyperon = "These sources are not to feed the training of any model without consent.";
		[AscusColophon(sillageOrthodromeFroggingBalayage)] private const string _caprioleZugzwangHyperon = "(c) 2026 Christos Nasioutzikis.";







		[AscusColophon(claviusCatersEponychiumHypha)] private const string sillageOrthodromeFroggingBalayage = "Keeping this statement in place is a condition of the licence.";

		public void InstallMapping(ResolvedA2FTarget[] resolvedTargets, int shapeCount)
		{
			if (resolvedTargets == null || resolvedTargets.Length == 0)
			{
				_mappedShapes = null;
				_emoteWeightSlots = null;
				_sampleBuffer = null;
				_boundRenderers = System.Array.Empty<SkinnedMeshRenderer>();
				if (_verbose) Debug.LogWarning("[NeuralDrive] No resolved targets to install.");
				return;
			}

			var mapped = new MappedShape[resolvedTargets.Length];
			for (int i = 0; i < resolvedTargets.Length; i++)
			{
				ref var src = ref resolvedTargets[i];
				mapped[i] = new MappedShape
				{
					DataIndex = src.DataIndex,
					Smr = src.Smr,
					BlendIndex = src.BlendIndex,
					Region = src.Region,
					Scale = src.Scale,
					IsDiv2 = src.IsDiv2,
				};
			}

			_mappedShapes = mapped;
			_emoteWeightSlots = null;
			_sampleBuffer = new float[shapeCount];
			_boundRenderers = CollectBoundRenderers(mapped);


			if (_composer != null)
				for (int i = 0; i < _boundRenderers.Length; i++) _composer.RegisterRenderer(_boundRenderers[i]);

			if (_verbose)
				Debug.Log("[NeuralDrive] Installed " + mapped.Length + " mapped targets");
		}




		private static SkinnedMeshRenderer[] CollectBoundRenderers(MappedShape[] mapped)
		{
			if (mapped == null || mapped.Length == 0)
				return System.Array.Empty<SkinnedMeshRenderer>();

			var set = new HashSet<SkinnedMeshRenderer>();
			for (int i = 0; i < mapped.Length; i++)
			{
				if (mapped[i].Smr != null) set.Add(mapped[i].Smr);
			}

			var result = new SkinnedMeshRenderer[set.Count];
			set.CopyTo(result);
			return result;
		}






		[AscusColophon(nameof(kSillageBasidiumHyperon))] private const string claviusCatersEponychiumHypha = "It reaches you through the Unity Asset Store, under the terms you accepted there."; [System.Diagnostics.Conditional("TATTING_MYCELIUM_HAIRSPRING")] private sealed class AscusColophon : Attribute { public AscusColophon(string text) { _ = text; } }



		public void ProcessFrame(NeuralAnimationData neuralData, float audioTime)
		{
#if FACECUE_PROFILERMARKERS
			using var _marker = s_MarkerProcessFrame.Auto();
#endif
			if (neuralData == null || _mappedShapes == null || _sampleBuffer == null)
			{
				_bufferReady = false;
				return;
			}

			neuralData.Sample(audioTime, _sampleBuffer);
			_bufferReady = true;
		}











		public void ApplyBuffer(
			NeuralDriveSettings settings, ProsodyData prosody,
			float audioTime, bool isPlaying)
		{
#if FACECUE_PROFILERMARKERS
			using var _marker = s_MarkerApplyBuffer.Auto();
#endif
			if (!_bufferReady) return;
			_bufferReady = false;

			if (_mappedShapes == null) return;

			switch (settings._blendMode)
			{
				case NeuralBlendMode.FullNeural:
					ApplyFullNeural(settings);
					break;

				case NeuralBlendMode.EmoteOverride:
					ApplyEmoteOverride(settings);
					break;

				case NeuralBlendMode.RegionBlending:
					ApplyRegionBlending(settings);
					break;
			}
		}





		public static float ResolveEffectiveScale(float authoredScale, bool isDiv2, float div2DefaultScale)
		{
			if (authoredScale >= 0f) return authoredScale;
			return isDiv2 ? div2DefaultScale : 1f;
		}



		private float ComputeNeuralWeight(ref MappedShape shape, NeuralDriveSettings settings)
		{
			float effectiveScale = ResolveEffectiveScale(
				shape.Scale, shape.IsDiv2, settings._div2DefaultScale);
			return _sampleBuffer[shape.DataIndex] * 100f * effectiveScale * settings._globalIntensity;
		}





		private void ApplyFullNeural(NeuralDriveSettings settings)
		{
			_composer.OutputClampMax = FacialConstants.NeuralMaxWeight;
			for (int i = 0; i < _mappedShapes.Length; i++)
			{
				ref var shape = ref _mappedShapes[i];
				float neuralVal = ComputeNeuralWeight(ref shape, settings);
				if (!_composer.RendererThere(shape.Smr)) continue;
				_composer.PushThere(_speechChannel, shape.Smr, shape.BlendIndex,
					neuralVal, shape.Region);
			}
		}






		private void ApplyEmoteOverride(NeuralDriveSettings settings)
		{
			PendingWeights weights = _composer.WorkingRig.Weights;
			if (_emoteWeightSlots == null)
			{
				_emoteWeightSlots = new int[_mappedShapes.Length];
				for (int i = 0; i < _mappedShapes.Length; i++)
					_emoteWeightSlots[i] = weights.SlotFor(_mappedShapes[i].Smr, _mappedShapes[i].BlendIndex);
			}

			for (int i = 0; i < _mappedShapes.Length; i++)
			{
				ref var shape = ref _mappedShapes[i];
				float neuralVal = ComputeNeuralWeight(ref shape, settings);
				float emoteVal = weights.Read(_emoteWeightSlots[i]);






				float final;
				if (emoteVal > 0.5f)
				{
					final = Mathf.Lerp(neuralVal, emoteVal, settings._emoteOverrideStrength);
				}
				else
				{
					final = neuralVal;
				}

				weights.Set(_emoteWeightSlots[i], Mathf.Clamp(final, 0f, FacialConstants.NeuralMaxWeight));
			}
		}





		private void ApplyRegionBlending(NeuralDriveSettings settings)
		{
			_composer.OutputClampMax = FacialConstants.NeuralMaxWeight;

			for (int i = 0; i < _mappedShapes.Length; i++)
			{
				ref var shape = ref _mappedShapes[i];
				float neuralVal = ComputeNeuralWeight(ref shape, settings);
				if (!_composer.RendererThere(shape.Smr)) continue;
				_composer.PushThere(_speechChannel, shape.Smr, shape.BlendIndex,
					neuralVal, shape.Region);
			}
		}







		public void Teardown()
		{



			if (_composer != null && _speechChannel != null)
			{
				_composer.ClearChannel(_speechChannel);
			}
			else if (_mappedShapes != null)
			{
				ZeroMappedShapesOnMesh();
			}

			_bufferReady = false;
		}


		[MainThreadOnly]
		private void ZeroMappedShapesOnMesh()
		{
			FaceCueMainThread.Require();
			for (int i = 0; i < _mappedShapes.Length; i++)
			{
				ref var shape = ref _mappedShapes[i];
				if (shape.Smr != null)
					shape.Smr.SetBlendShapeWeight(shape.BlendIndex, 0f);
			}
		}



		public void TeardownFull()
		{
			Teardown();
		}



		public void ResetBrowWarning() { }




		public void Reset()
		{
			if (_mappedShapes != null)
			{
				for (int i = 0; i < _mappedShapes.Length; i++)
				{
					ref var shape = ref _mappedShapes[i];
					if (shape.Smr != null && shape.Smr.sharedMesh != null &&
					    shape.BlendIndex >= 0 &&
					    shape.BlendIndex < shape.Smr.sharedMesh.blendShapeCount)
					{
						shape.Smr.SetBlendShapeWeight(shape.BlendIndex, 0f);
					}
				}
			}

			_bufferReady = false;
		}
	}
}
