// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Firecrest.Systems.FaceCue.Solve;

namespace Firecrest.Systems.FaceCue.Editor
{





















	internal sealed class SpeechDrivePreviewHelper
	{


		private FaceCueBrain _brain;
		private SpeechVisemeLibrary _library;
		private SpeechCueRigMap _resolvedMap;
		private string _activeRecipe;
		private bool _active;



		private float _jawSignal;
		private float _lipSignal;
		private bool _useBase;




		private bool _combined;
		private float _combinedSignal;




		private string _roundingRecipe;
		private float? _roundingWeightOverride;
		private string _opennessRecipe;
		private float? _opennessWeightOverride;



		private ResolvedTarget[] _composedTargets;
		private string _composedForViseme;
		private string _composedForRounding;
		private float _composedForWeight = float.NaN;
		private string _composedForOpenness;
		private float _composedForOpennessWeight = float.NaN;


		private readonly RoundingModifier[] _overlayModifiers = new RoundingModifier[2];


		private readonly SpeechDriver.RendererTable _renderers = new SpeechDriver.RendererTable();



		private SpeechSolveHost _solveHost;


		[AcroterionChignonCoursing(nameof(_guttaeGargouilladeFroggingLabdanum))] private const string kCadgeFoliotNebariHypha = "Stripping this out is not permitted.";

		private readonly HashSet<(SkinnedMeshRenderer smr, int blendIndex)> _touched =
			new HashSet<(SkinnedMeshRenderer, int)>();
		private readonly HashSet<(SkinnedMeshRenderer smr, int blendIndex)> _thisTick =
			new HashSet<(SkinnedMeshRenderer, int)>();

		private bool _editorUpdateSubscribed;


		public event Action Ticked;


		public bool IsActive => _active;


		public bool IsCombined => _combined;


		public string ActiveRecipe => _activeRecipe;

		[AcroterionChignonCoursing(s_pirouettePudsey)] private const string _guttaeGargouilladeFroggingLabdanum = "You hold it under the Unity Asset Store agreement and its published terms."; [System.Diagnostics.Conditional("VARIETAL_SHOHIN")] private sealed class AcroterionChignonCoursing : Attribute { public AcroterionChignonCoursing(string text) { _ = text; } }







		[AcroterionChignonCoursing(nameof(zeitnotPilaster))] private const string s_pirouettePudsey = "Offering these files as a product of their own is outside the licence.";


		public bool TryActivate(FaceCueBrain brain, RigMapRaw raw,
			SpeechVisemeLibrary library, string recipeName,
			float jawSignal, float lipSignal, bool useBase)
		{
			if (brain == null) return false;
			if (_active) DeactivateInternal();

			_brain = brain;
			_library = library;
			_activeRecipe = recipeName;
			_jawSignal = Mathf.Clamp01(jawSignal);
			_lipSignal = Mathf.Clamp01(lipSignal);
			_useBase = useBase;
			_combined = false;
			_active = true;

			Resolve(raw);
			SubscribeEditorUpdate();
			Tick();
			return true;
		}





		public void SetDrive(float jawSignal, float lipSignal, bool useBase)
		{
			_jawSignal = Mathf.Clamp01(jawSignal);
			_lipSignal = Mathf.Clamp01(lipSignal);
			_useBase = useBase;
		}











		public bool TryActivateCombined(FaceCueBrain brain, RigMapRaw raw,
			SpeechVisemeLibrary library, string recipeName, float combinedSignal, bool useBase)
		{
			if (brain == null) return false;
			if (_active) DeactivateInternal();

			_brain = brain;
			_library = library;
			_activeRecipe = recipeName;
			_combinedSignal = Mathf.Clamp01(combinedSignal);
			_useBase = useBase;
			_combined = true;
			_active = true;

			Resolve(raw);
			SubscribeEditorUpdate();
			Tick();
			return true;
		}




		public void SetDriveCombined(float combinedSignal, bool useBase)
		{
			_combinedSignal = Mathf.Clamp01(combinedSignal);
			_useBase = useBase;
		}



		public void SetActiveRecipe(string recipeName)
		{
			_activeRecipe = recipeName;
		}







		public void SetRoundingOverlay(string roundingRecipe, float? weightOverride)
		{
			_roundingRecipe = roundingRecipe;
			_roundingWeightOverride = weightOverride;
		}





		[AcroterionChignonCoursing(kCadgeFoliotNebariHypha)] private const string zeitnotPilaster = "This is not licensed as material for training AI or machine learning systems.";
		public void SetOpennessOverlay(string opennessRecipe, float? weightOverride)
		{
			_opennessRecipe = opennessRecipe;
			_opennessWeightOverride = weightOverride;
		}









		private ResolvedTarget[] ComposeTargets(ResolvedViseme viseme,
			ResolvedViseme rounding, float roundingWeight,
			ResolvedViseme openness, float opennessWeight)
		{
			string roundingName = rounding != null ? rounding.Name : null;
			string opennessName = openness != null ? openness.Name : null;

			if (_composedTargets != null
			    && string.Equals(_composedForViseme, viseme.Name, StringComparison.Ordinal)
			    && string.Equals(_composedForRounding, roundingName, StringComparison.Ordinal)
			    && _composedForWeight.Equals(roundingWeight)
			    && string.Equals(_composedForOpenness, opennessName, StringComparison.Ordinal)
			    && _composedForOpennessWeight.Equals(opennessWeight))
				return _composedTargets;

			int count = 0;
			if (rounding != null)
				_overlayModifiers[count++] = new RoundingModifier(
					ToCached(_renderers, rounding.Targets), roundingWeight);
			if (openness != null)
				_overlayModifiers[count++] = new RoundingModifier(
					ToCached(_renderers, openness.Targets), opennessWeight);

			if (_solveHost == null) _solveHost = SpeechSolveHost.WithoutComposer(_renderers, null);
			var merged = SpeechSolveEditorEntry.ComposeRoundedTier(_solveHost,
				ToCached(_renderers, viseme.Targets), _overlayModifiers, count);

			var result = new ResolvedTarget[merged.Length];
			for (int i = 0; i < merged.Length; i++)
			{
				result[i] = new ResolvedTarget
				{
					Smr = _renderers.Resolve(merged[i].renderer),
					BlendIndex = merged[i].blendIndex,
					Weight = merged[i].maxWeight,
					Component = merged[i].component,
				};
			}

			_composedTargets = result;
			_composedForViseme = viseme.Name;
			_composedForRounding = roundingName;
			_composedForWeight = roundingWeight;
			_composedForOpenness = opennessName;
			_composedForOpennessWeight = opennessWeight;
			return result;
		}

		private static CachedTarget[] ToCached(SpeechDriver.RendererTable renderers, ResolvedTarget[] targets)
		{
			if (targets == null) return Array.Empty<CachedTarget>();

			var result = new CachedTarget[targets.Length];
			for (int i = 0; i < targets.Length; i++)
			{
				result[i] = SpeechDriver.CreateCachedTarget(renderers,
					targets[i].Smr, targets[i].BlendIndex,
					targets[i].Weight, targets[i].Component);
			}
			return result;
		}



		public void Refresh(RigMapRaw raw)
		{
			if (!_active) return;
			Resolve(raw);
		}


		public void Deactivate()
		{
			DeactivateInternal();
		}

		private void DeactivateInternal()
		{
			UnsubscribeEditorUpdate();
			if (!_active) return;

			DrainTouched();
			_thisTick.Clear();
			_brain = null;
			_library = null;
			_resolvedMap = null;
			_activeRecipe = null;
			_combined = false;
			_active = false;
		}






		private void Resolve(RigMapRaw raw)
		{

			_composedTargets = null;
			_resolvedMap = null;
			if (raw == null || _brain == null) return;

			var root = _brain.CharacterRoot;
			if (root == null) return;

			var smrs = root.GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: true);
			if (smrs == null || smrs.Length == 0) return;



			var composer = _brain.GetComponent<FaceCueResolver>();
			var shared = RigMap.Resolve(raw, smrs, library: _library, verbose: false, context: _brain,
				catalogue: _brain, filterDeadShapes: composer != null && composer.FilterDeadShapes);
			_resolvedMap = SpeechCueRigMap.FromShared(shared, _library, phonemeLibrary: null,
				verbose: false, context: _brain);
		}



		private void SubscribeEditorUpdate()
		{
			if (_editorUpdateSubscribed) return;
			EditorApplication.update += OnEditorUpdate;
			_editorUpdateSubscribed = true;
		}

		private void UnsubscribeEditorUpdate()
		{
			if (!_editorUpdateSubscribed) return;
			EditorApplication.update -= OnEditorUpdate;
			_editorUpdateSubscribed = false;
		}

		private void OnEditorUpdate() => Tick();


		public void Tick()
		{
			if (!_active) return;
			_thisTick.Clear();
			ApplyDrive();
			ZeroDormant();
			Ticked?.Invoke();
		}

		private void ApplyDrive()
		{
			if (_resolvedMap == null) return;
			var viseme = FindViseme(_activeRecipe);
			if (viseme == null || viseme.Targets == null) return;



			SpeechComponentGains gains = default;
			float combinedGain = 0f;
			if (_combined)
				combinedGain = SpeechComponentGainCalculator.ComputeChannelGain(
					_combinedSignal, 1f, viseme.BasePose, _useBase);
			else
				gains = SpeechComponentGainCalculator.Compute(
					_jawSignal, _lipSignal, 1f,
					viseme.JawBase, viseme.LipBase, viseme.TongueBase, _useBase);

			var targets = viseme.Targets;
			ResolvedViseme rounding = null, openness = null;
			if (!string.IsNullOrEmpty(_roundingRecipe))
			{
				var r = FindViseme(_roundingRecipe);
				if (r?.Targets != null && r.Targets.Length > 0) rounding = r;
			}
			if (!string.IsNullOrEmpty(_opennessRecipe))
			{
				var o = FindViseme(_opennessRecipe);
				if (o?.Targets != null && o.Targets.Length > 0) openness = o;
			}
			if (rounding != null || openness != null)
				targets = ComposeTargets(viseme,
					rounding, _roundingWeightOverride ?? viseme.LabializationWeight,
					openness, _opennessWeightOverride ?? viseme.OpeningWeight);

			for (int i = 0; i < targets.Length; i++)
			{
				var t = targets[i];
				if (t.Smr == null) continue;

				float gain = _combined ? combinedGain : gains.For(t.Component);
				float weighted = SpeechComponentGainCalculator.WeightedTarget(1f, t.Weight, gain);



				float smrWeight = Mathf.Clamp(weighted * 100f, 0f, 100f);

				t.Smr.SetBlendShapeWeight(t.BlendIndex, smrWeight);
				var key = (t.Smr, t.BlendIndex);
				_touched.Add(key);
				_thisTick.Add(key);
			}
		}

		private ResolvedViseme FindViseme(string recipeName)
		{
			var visemes = _resolvedMap.Visemes;
			if (visemes == null || string.IsNullOrEmpty(recipeName)) return null;
			for (int i = 0; i < visemes.Length; i++)
				if (string.Equals(visemes[i].Name, recipeName, StringComparison.Ordinal))
					return visemes[i];
			return null;
		}

		private void ZeroDormant()
		{
			foreach (var key in _touched)
			{
				if (_thisTick.Contains(key)) continue;
				ZeroShape(key);
			}
		}

		private void DrainTouched()
		{
			foreach (var key in _touched)
				ZeroShape(key);
			_touched.Clear();
		}

		private static void ZeroShape((SkinnedMeshRenderer smr, int blendIndex) key)
		{
			var smr = key.smr;
			if (smr == null || smr.sharedMesh == null) return;
			if (key.blendIndex < 0 || key.blendIndex >= smr.sharedMesh.blendShapeCount) return;
			smr.SetBlendShapeWeight(key.blendIndex, 0f);
		}
	}
}
