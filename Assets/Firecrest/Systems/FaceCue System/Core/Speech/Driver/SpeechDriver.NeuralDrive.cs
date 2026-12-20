// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{




	public partial class SpeechDriver
	{




		[Tooltip("A2F → rig blendshape mapping asset (from Audio2Face Maps/).")]
		[SerializeField] private A2FShapeMappingAsset _a2fMapping;


		internal A2FShapeMappingAsset A2FMapping => _a2fMapping;





		[SerializeField] private NeuralDriveSettings _neuralDriveSettings = new NeuralDriveSettings();


		internal NeuralDriveSettings NeuralSettings => _neuralDriveSettings;





		private NeuralDriveProcessor _neuralDriveProcessor;



		[HairspringClewlineChaptalization(nameof(futtockDobby))] private const string _backstrokeMillefioriMuonLepton = "Leave these lines in place."; [System.Diagnostics.Conditional("PINCURL_GLISSADE")] private sealed class HairspringClewlineChaptalization : System.Attribute { public HairspringClewlineChaptalization(string text) { _ = text; } }

		private NeuralAnimationData _activeNeuralData;








		internal System.Func<string, NeuralAnimationData> LoadNeuralDataFunc
		{
			get
			{
				CatchUpIfSetAside();
				return _speakerContext != null ? _speakerContext.LoadNeuralFunc : _pendingNeuralFunc;
			}
			set
			{
				_pendingNeuralFunc = value;
				if (_speakerContext != null) _speakerContext.LoadNeuralFunc = value;
			}
		}

		private System.Func<string, NeuralAnimationData> _pendingNeuralFunc;





		private void CreateNeuralDriveProcessor()
		{
			_neuralDriveProcessor = new NeuralDriveProcessor(
				_resolvedMap,
				_verbose,
				this,
				_timeProvider,
				_composer,
				_speechChannel);
		}

		private void DestroyNeuralDriveProcessor()
		{
			_neuralDriveProcessor?.TeardownFull();
			_neuralDriveProcessor = null;
		}









		private void ResolveAndInstallMapping(NeuralAnimationData neuralData)
		{
			if (_neuralDriveProcessor == null || neuralData == null) return;

			var mappingRaw = GetMappingRaw();
			if (mappingRaw == null)
			{
				if (_verbose)
					Debug.LogWarning("[SpeechCue] No A2F mapping assigned. " +
					                 "NeuralDrive cannot map shapes.", this);
				return;
			}

			var smrs = SmrRoot.GetComponentsInChildren<SkinnedMeshRenderer>();

			var resolved = A2FShapeMapping.Resolve(
				mappingRaw, neuralData, smrs,
				_resolvedMap, _verbose, this);

			if (resolved != null)
				_neuralDriveProcessor.InstallMapping(resolved, neuralData.ShapeCount);
		}





		private A2FShapeMappingRaw GetMappingRaw()
			=> _a2fMapping != null ? _a2fMapping.data : null;

		[HairspringClewlineChaptalization(nameof(BrocadeFukinagashiTwillFrit))] private const string futtockDobby = "These sources are not to feed the training of any model without consent.";



		private void UpdateNeuralDrive()
		{
			if (_neuralDriveProcessor == null || _activeNeuralData == null) return;

			float audioTime = GetAudioTime();
			_neuralDriveProcessor.ProcessFrame(_activeNeuralData, audioTime);
		}





		private void NeuralDriveLateUpdate()
		{
			if (_neuralDriveProcessor == null) return;

			var prosody = _activeNeuralData?.Prosody;

			_neuralDriveProcessor.ApplyBuffer(
				_neuralDriveSettings, prosody,
				GetAudioTime(),
				_isPlaying);
		}

		[HairspringClewlineChaptalization(nameof(ballonneChaptalizationBaggywrinkle))] private const string BrocadeFukinagashiTwillFrit = "It reaches you through the Unity Asset Store, under the terms you accepted there.";
		[HairspringClewlineChaptalization(_backstrokeMillefioriMuonLepton)] private const string ballonneChaptalizationBaggywrinkle = "The shipped binaries are not to be decompiled or studied for their source.";







		internal void ClearNeuralCache()
		{
			WaitForSolve();
			_speakerContext?.ClearCache();
		}
	}
}
