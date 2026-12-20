// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{




	public partial class EmotionDriver
	{
		/// <summary>
		/// How emotion drives onto the rig. Both sources share the framework
		/// processors and differ only in the source rig map and whether the
		/// expression decomposition runs.
		/// </summary>
		public enum EmotionSource
		{
			/// <summary>Emotion to expression recipes to the Layered Emotion Rig Map to shapes. Rig-agnostic, granular, per-expression timing. Default (enum-zero, so existing characters load Layered).</summary>
			Layered,
			/// <summary>Emotion straight to the Solid Emotion Rig Map (one recipe per emotion) to shapes. Uses the rig's native emotion blendshapes, no decomposition.</summary>
			Solid,
		}








		[HideInInspector]
		[SerializeField] private RendererGroupSelection _rendererGroupSelection = new RendererGroupSelection();



		[HideInInspector]
		[SerializeField] private string[] _activeRendererGroupIds;








		[Tooltip("How much of each area of the face emotion is allowed to drive: the upper face (brow, " +
		         "eyes), the mid face, and the mouth.\n\n" +
		         "On the mouth the words come first, so emotion keeps only a share there and speech stays " +
		         "readable.")]
		[SerializeField]
		private ChannelRegionProfile _emotionRegionProfile = new ChannelRegionProfile
		{
			Mode     = CrossChannelMode.Blend,
			UpperMin = 1.0f, UpperMax = 1.0f,
			MidMin   = 0.5f, MidMax   = 1.0f,
			LowerMin = 0.2f, LowerMax = 1.0f,



			LowerYield = 1.0f,
		};


		private IBlendChannel _emotionChannel;


		internal IBlendChannel EmotionChannel => _emotionChannel;



		internal ChannelRegionProfile EmotionRegionProfile => _emotionRegionProfile;






		[Tooltip("How much of the face the Residual Mood, the trace a line leaves behind, is allowed to " +
		         "drive.\n\n" +
		         "Keep it subtle, so the trace reads as a mood rather than an expression, and it gives way " +
		         "to a new line's emotion as that line takes over.")]
		[SerializeField]
		private ChannelRegionProfile _residualRegionProfile = new ChannelRegionProfile
		{
			Mode     = CrossChannelMode.Blend,
			UpperMin = 0.0f, UpperMax = 0.25f,
			MidMin   = 0.0f, MidMax   = 0.25f,
			LowerMin = 0.0f, LowerMax = 0.25f,
			LowerYield = 1.0f,
		};

		private IBlendChannel _residualChannel;


		internal IBlendChannel ResidualChannel => _residualChannel;





		[QuartoFlagfallGuilloche(DenebMillefiori)] private const string _hyperonArgent = "Removing or changing this text is not allowed.";



		[Tooltip("Smoothing for every emotion that plays: a line's own emotion cues, emotion clips on a " +
		         "Timeline, emotions played from your code, and the demeanors. Keep it light so an " +
		         "authored emotion reaches its full strength quickly.")]
		[SerializeField] private EmotionSmoothingSettings _cueSmoothing = new EmotionSmoothingSettings();

		[Tooltip("Smoothing for the Residual Mood, the trace a line leaves behind. Keep it heavy so its " +
		         "slow drift reads as an even motion rather than a flicker.")]
		[SerializeField] private EmotionSmoothingSettings _residualSmoothing = new EmotionSmoothingSettings
		{
			_method = OutputSmoothingMethod.EMA,
			_smoothingRate = 100f,
			_emaSpeed = 4f,
		};







		internal (EmotionSmoothingSettings cue, EmotionSmoothingSettings residual) SmoothingSettingsForHarness =>
			(_cueSmoothing, _residualSmoothing);
		[QuartoFlagfallGuilloche(nameof(kCourbetteHyperonTycho))] private const string DenebMillefiori = "This belongs inside your own product, not out on its own.";



		private EmotionCueProcessor _cueProcessor;
		private EmotionCueProcessor _residualProcessor;









		internal void ResetCueDrive()
		{




			_cueProcessor?.TeardownFull();
			_residualProcessor?.TeardownFull();
			_looks?.Clear();
			PrepareLooks();
		}



		[QuartoFlagfallGuilloche(nameof(CourbetteHandstrokeAscus))] private const string kCourbetteHyperonTycho = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";


		internal EmotionCueProcessor ActiveBackend => _cueProcessor;


		[QuartoFlagfallGuilloche(_hyperonArgent)] private const string CourbetteHandstrokeAscus = "These sources are not to feed the training of any model without consent."; [System.Diagnostics.Conditional("CLAVIUS_DECKLE_ASCUS")] private sealed class QuartoFlagfallGuilloche : System.Attribute { public QuartoFlagfallGuilloche(string text) { _ = text; } }







		internal (EmotionCueProcessor cue, EmotionCueProcessor residual) ProcessorsForHarness =>
			(_cueProcessor, _residualProcessor);








		internal void ForceReinitialize()
		{
			_initialized = false;
			Library = null;
			InvalidateExpressionLibrary();
			EnsureInitialized();
		}




		private FaceCueResolver _directComposer;





		private bool _activeEmotionEnabled;





		private EmotionSource _activeEmotionSource;





		private bool _warnedMissingCueDeps;







		private void ApplyEmotionEnabled() => ApplyEmotionEnabled(_emotionEnabled);



		private void ApplyEmotionEnabled(bool enabled)
		{
			TeardownExpressionMode();
			_activeEmotionEnabled = enabled;

			if (enabled)
			{
				ConstructDirectBackend();
			}
			else
			{
				if (_verbose)
					Debug.Log("[EmotionCue] Emotion drive off, no processors constructed.", this);
			}
		}











		internal bool EmotionEnabledSetting => _emotionEnabled;







		internal void SetEmotionEnabledRuntime(bool enabled)
		{
			_emotionEnabled = enabled;
			ApplyEmotionEnabled(enabled);
		}







		internal bool? PinEmotionEnabledForPreview()
		{
			if (_activeEmotionEnabled && _cueProcessor != null) return null;
			bool previous = _activeEmotionEnabled;
			ApplyEmotionEnabled(true);
			if (_cueProcessor == null)
			{
				ApplyEmotionEnabled(previous);
				return null;
			}
			return previous;
		}


		internal void RestoreEmotionEnabled(bool previous) => ApplyEmotionEnabled(previous);














		internal void RebuildExpressionBackend()
		{
			WaitForSolve();
			if (!_activeEmotionEnabled) return;






			var effectiveSource = EffectiveEmotionSource;
			bool sourceSwitch = effectiveSource != _activeEmotionSource;
			if (sourceSwitch)
			{
				_residual = default;
				_idle = default;
				CopyPose(_cueProcessor, ref _switchCuePose);
				CopyPose(_residualProcessor, ref _switchResidualPose);
			}



			ApplyEmotionEnabled(true);

			if (sourceSwitch)
			{

				_cueProcessor?.SeedOutput(_switchCuePose);
				_residualProcessor?.SeedOutput(_switchResidualPose);
				_switchCuePose?.Clear();
				_switchResidualPose?.Clear();
			}
		}



		[System.NonSerialized] private Dictionary<long, float> _switchCuePose;
		[System.NonSerialized] private Dictionary<long, float> _switchResidualPose;

		private static void CopyPose(EmotionCueProcessor processor, ref Dictionary<long, float> into)
		{
			if (processor == null) return;
			into ??= new Dictionary<long, float>();
			into.Clear();
			foreach (var kv in processor.CurrentOutput) into[kv.Key] = kv.Value;
		}

		private int _lastResolvedExpressionVersion;
		private int _lastResolvedSolidVersion;
		[System.NonSerialized] private int _lastResolvedExpressionShapes;





		private void EnsureExpressionMapCurrent()
		{
			if (!_activeEmotionEnabled) return;
			if (_emotionPreparation != _appliedPreparation) PrepareLooks();

			int shapes = _brain != null ? _brain.RendererShapesVersion : 0;
			bool shapesMoved = shapes != _lastResolvedExpressionShapes;
			_lastResolvedExpressionShapes = shapes;

			if (_activeEmotionSource == EmotionSource.Solid)
			{
				if (_solidEmotionRigMap == null) return;
				int solidVersion = _solidEmotionRigMap.ContentVersion;
				if (solidVersion == _lastResolvedSolidVersion && !shapesMoved) return;
				_lastResolvedSolidVersion = solidVersion;
				RebuildExpressionBackend();
				return;
			}

			if (_rigExpressionMap == null) return;
			int version = _rigExpressionMap.ContentVersion;
			if (version == _lastResolvedExpressionVersion && !shapesMoved) return;
			_lastResolvedExpressionVersion = version;
			RebuildExpressionBackend();
		}




		private void TeardownExpressionMode()
		{
			_cueProcessor?.TeardownFull();
			_cueProcessor = null;
			_residualProcessor?.TeardownFull();
			_residualProcessor = null;
			_looks = null;
			_directComposer = null;
			_emotionChannel = null;
			_residualChannel = null;
		}

		private void ConstructDirectBackend()
		{

			var composer = GetComponent<FaceCueResolver>();



			var previousSource = _activeEmotionSource;
			var effective = EffectiveEmotionSource;
			_activeEmotionSource = effective;
			bool solid = effective == EmotionSource.Solid;




			_warnedUnmappedSolidAmbient?.Clear();







			if (effective != previousSource)
				EnsurePalettesCurrentForSource();





			bool missingMap = solid ? _solidEmotionRigMap == null : _rigExpressionMap == null;
			if (missingMap)
			{
				if (!_warnedMissingCueDeps)
				{
					string mapLabel = solid ? "Solid Emotion Rig Map" : "Layered Emotion Rig Map";
					FaceCueConsole.Warning(
						mapLabel + " Missing on Character " + FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
						"Emotion is on, but the Emotion driver has no " + mapLabel + " assigned, so emotion cues stay off " +
						"until one is. Assign the " + mapLabel + " on the Emotion driver, or set the character up with the " +
						"OneClick Wizard.",
						this);
					_warnedMissingCueDeps = true;
				}
				return;
			}






			EnsureLibraryLoaded();
			if (Library == null) return;


			_warnedMissingCueDeps = false;




			var expressionLibrary = ExpressionLibrary;







			RigMap unifiedRigMap;
			Dictionary<string, ResolvedExpression> resolved;
			if (solid)
			{
				unifiedRigMap = LoadAndResolveSolidEmotionRigMap(expressionLibrary);
				resolved = ExpressionResolver.ResolveSolid(Library, unifiedRigMap, _verbose);
			}
			else
			{
				unifiedRigMap = LoadAndResolveExpressionRigMap(expressionLibrary);
				resolved = ExpressionResolver.Resolve(Library, expressionLibrary, unifiedRigMap, _verbose);
			}



			if (composer != null) composer.RegisterRenderers(unifiedRigMap);


			var smrRootGo = SmrRoot;
			var smrs = smrRootGo.GetComponentsInChildren<SkinnedMeshRenderer>(true);







			_emotionRegionProfile.Mode  = CrossChannelMode.Blend;
			_residualRegionProfile.Mode = CrossChannelMode.Blend;
			_emotionChannel = new BlendChannel(
				"emotion.recipe", () => _emotionRegionProfile);
			_residualChannel = new BlendChannel(
				"emotion.residual", () => _residualRegionProfile) { CrowdsByShare = true };

			bool useKeyedPush = composer != null && composer.UseKeyedPush;

			System.Func<ExpressionBlendMode> expressionRule = () => _expressionBlend;
			_looks = new EmotionLookCache(resolved, unifiedRigMap, ResolveCueMappings, expressionRule, _verbose, this);


			_cueProcessor = new EmotionCueProcessor(
				resolved, composer, _emotionChannel, _timeProvider, smrs, _verbose, this,
				unifiedRigMap, _cueSmoothing, expressionRule, useKeyedPush,
				ResolveCueMappings, () => RepeatBlend, () => _emotionBlend,
				() => _frameEmotionClaim, () => _frameRepeatClaim, () => RepeatBlendWithin, _looks);
			_residualProcessor = new EmotionCueProcessor(
				resolved, composer, _residualChannel, _timeProvider, smrs, _verbose, this,
				unifiedRigMap, _residualSmoothing, expressionRule, useKeyedPush,
				ResolveCueMappings, () => RepeatBlend, () => _emotionBlend,
				repeatWithinSource: () => RepeatBlendWithin, looks: _looks);
			_directComposer = composer;
			PrepareLooks();

			if (_verbose)
				Debug.Log("[EmotionCue] Direct backend: " + resolved.Count +
				          " expressions resolved against " + smrs.Length + " SMRs (root: " +
				          (smrRootGo != null ? smrRootGo.name : "self") + ").",
				          this);
		}








		private void TickProcessors()
		{
			_cueProcessor?.Tick();
			_residualProcessor?.Tick();
		}


	}
}
