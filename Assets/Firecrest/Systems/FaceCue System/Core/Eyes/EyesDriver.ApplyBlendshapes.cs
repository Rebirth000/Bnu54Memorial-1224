// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{















	public partial class EyesDriver
	{


[MizzenZugzwangBinnacleCoursing(_aldebaranDobbyHairspring)] private const string _oudSkein = "This notice must stay with the code.";



[MizzenZugzwangBinnacleCoursing(JacquardChypreMarblingArabesque)] private const string _aldebaranDobbyHairspring = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";
#if FACECUE_PROFILERMARKERS
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerSquint =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.Squint");
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerShapeLidPushes =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.Shapes.LidPushes");
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerShapeSquintPush =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.Shapes.SquintPush");
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerShapePupilPush =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.Shapes.PupilPush");
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerShapeGazeDecomposition =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.Shapes.GazeDecomposition");
#endif

		private void ApplyLidPushes()
		{
#if FACECUE_PROFILERMARKERS
			using var _prof = s_MarkerShapeLidPushes.Auto();
#endif

			if (_resolvedRigMap == null) return;


			if (_blinkShapesEnabled)
			{


				float lidClosure = Mathf.Clamp01(_currentBlinkWeight + _blinkRestOffset);
				float blinkSignal = lidClosure * 100f;
				PushComponentBilateral(EyesLibrary.RecipeBlink, EyesLibrary.ComponentLids,
					_lidTargets, blinkSignal);
			}

			if (!_gazeDecompositionEnabled) return;
			if (!_verticalGazeShapesEnabled) return;




			float fraction = _smoothedLidFollowFraction;
			float lookingUp   = Mathf.Max(0f,  fraction);
			float lookingDown = Mathf.Max(0f, -fraction);

			PushComponentBilateral(EyesLibrary.RecipeLookUp,   EyesLibrary.ComponentLidFollow,
				_lidTargets, lookingUp   * 100f * _lookUpIntensityScale);
			PushComponentBilateral(EyesLibrary.RecipeLookDown, EyesLibrary.ComponentLidFollow,
				_lidTargets, lookingDown * 100f * _lookDownIntensityScale);
		}













		private void UpdateSquint(float dt)
		{
#if FACECUE_PROFILERMARKERS
			using var _prof = s_MarkerSquint.Auto();
#endif



			if (_brain != null) _strainPushedIntensity = _brain.OcularStrain;

			if (!_squintEnabled)
			{
				_squintIntensity = 0f;
				return;
			}




			float rawIntensity = 0f;
			if (_driverEligibleForTargetTracking && _squintNearDistanceM > 0f)
			{
				var target = CurrentLookTargetOrNull();
				if (TargetThere(target))
				{
					Vector3 eyeMid = ResolveEyeMidpoint();
					float dist = (ReadTargetPosition(target) - eyeMid).magnitude;
					if (dist < _squintNearDistanceM)
						rawIntensity = 1f - (dist / _squintNearDistanceM);
				}
			}

			rawIntensity *= _eyeEngagement;

			bool growing = rawIntensity > _squintIntensity;
			float tauSec = (growing ? _squintOnsetMs : _squintReleaseMs) * 0.001f;
			float alpha = tauSec > 0f ? Mathf.Clamp01(dt / tauSec) : 1f;
			_squintIntensity = Mathf.Lerp(_squintIntensity, rawIntensity, alpha);
		}






		private void ApplySquintPush()
		{
#if FACECUE_PROFILERMARKERS
			using var _prof = s_MarkerShapeSquintPush.Auto();
#endif

			if (_resolvedRigMap == null) return;
			if (!_squintEnabled) return;

			float vergenceContrib = _squintIntensity * _vergenceBaselineGain;
			float strainContrib   = _strainPushedIntensity * _strainDrivenGain * _eyeEngagement;








			float lightContrib    = Mathf.Max(_pupilLightSquintIntensity * _pupilLightSquintGain,
				_pupilLightGlareIntensity * _pupilLightGlareGain);

			float weight = (vergenceContrib + strainContrib + lightContrib)
				* 100f * _squintIntensityScale;
			if (weight <= 0.001f) return;

			PushRecipeBilateral(EyesLibrary.RecipeSquint, _squintTargets, weight);
		}




















		private void ApplyPupilPush()
		{
#if FACECUE_PROFILERMARKERS
			using var _prof = s_MarkerShapePupilPush.Auto();
#endif

			if (_resolvedRigMap == null) return;
			if (!_pupilEnabled) return;

			float weight = Mathf.Abs(_pupilDilationIntensity) * 100f * _pupilIntensityScale;
			if (weight <= 0.001f) return;

			string recipe = _pupilDilationIntensity >= 0f
				? EyesLibrary.RecipePupilDilation
				: EyesLibrary.RecipePupilConstriction;

			PushRecipeBilateral(recipe, _pupilTargets, weight);
		}













		private void ApplyGazeDecomposition()
		{
#if FACECUE_PROFILERMARKERS
			using var _prof = s_MarkerShapeGazeDecomposition.Auto();
#endif

			if (_resolvedRigMap == null) return;
			if (!_gazeDecompositionEnabled) return;

			if (_eyeEngagement <= EngagementPushEpsilon) return;

			Vector3 up = ResolveCharacterUp();
			var pitchRange = ResolveGazeShapePitchRangesDeg();


			float leftYawFrac, leftPitchFrac, rightYawFrac, rightPitchFrac;
			if (_gazeIncludesHeadRotation)
			{


				Vector3 bodyFwd = ResolveEngineBodyForward();
				DecomposeWorldYawPitchFraction(PipelineLeftEye, _smoothedLeftLookat,
					LeftEyeOpticalFwd, up, bodyFwd, _eyeCommandYawDeg,
					pitchRange.DownDeg, pitchRange.UpDeg,
					out leftYawFrac, out leftPitchFrac);
				DecomposeWorldYawPitchFraction(PipelineRightEye, _smoothedRightLookat,
					RightEyeOpticalFwd, up, bodyFwd, _eyeCommandYawDeg,
					pitchRange.DownDeg, pitchRange.UpDeg,
					out rightYawFrac, out rightPitchFrac);
			}
			else
			{
				DecomposeToYawPitchFraction(PipelineLeftEye, _leftEyeRestLocal, _smoothedLeftLookat,
					LeftEyeOpticalFwd, up, _eyeCommandYawDeg,
					pitchRange.DownDeg, pitchRange.UpDeg,
					out leftYawFrac, out leftPitchFrac);
				DecomposeToYawPitchFraction(PipelineRightEye, _rightEyeRestLocal, _smoothedRightLookat,
					RightEyeOpticalFwd, up, _eyeCommandYawDeg,
					pitchRange.DownDeg, pitchRange.UpDeg,
					out rightYawFrac, out rightPitchFrac);
			}


			float scale = _eyeEngagement * 100f;
			if (scale <= 0.001f) return;





			float leftEffectivePitch  = Mathf.Clamp(leftPitchFrac  + _gazePitchYOffset, -1f, 1f);
			float rightEffectivePitch = Mathf.Clamp(rightPitchFrac + _gazePitchYOffset, -1f, 1f);
			bool pitchInverted = _invertGazePitch;

			_gizmoLeftGazeFrac  = new Vector2(leftYawFrac,  leftEffectivePitch);
			_gizmoRightGazeFrac = new Vector2(rightYawFrac, rightEffectivePitch);



			bool leftIsUp  = (leftEffectivePitch  > 0f) ^ pitchInverted;
			bool rightIsUp = (rightEffectivePitch > 0f) ^ pitchInverted;

			if (_verticalGazeShapesEnabled)
			{


				if (leftIsUp)
					PushComponentSide(EyesLibrary.RecipeLookUp, EyesLibrary.ComponentBrow,
						_browTargets, EyeSide.Left, Mathf.Abs(leftEffectivePitch) * scale * _lookUpIntensityScale);

				if (rightIsUp)
					PushComponentSide(EyesLibrary.RecipeLookUp, EyesLibrary.ComponentBrow,
						_browTargets, EyeSide.Right, Mathf.Abs(rightEffectivePitch) * scale * _lookUpIntensityScale);
			}






			if (_horizontalGazeShapesEnabled)
			{
				bool leftIsAdducting  = leftYawFrac  > 0f;
				bool rightIsAdducting = rightYawFrac < 0f;
				ApplyLidReflexSide(EyeSide.Left,  leftYawFrac,  leftIsAdducting);
				ApplyLidReflexSide(EyeSide.Right, rightYawFrac, rightIsAdducting);
			}
		}






		private const float LidReflexSideBalance = 0.5f;

		private void ApplyLidReflexSide(EyeSide side, float yawFrac, bool isAdducting)
		{
			float yawDeg = Mathf.Abs(yawFrac) * _eyeCommandYawDeg;
			if (yawDeg < _yawDeadbandDeg) return;

			float t = _yawSaturationDeg > _yawDeadbandDeg
				? Mathf.Clamp01((yawDeg - _yawDeadbandDeg) / (_yawSaturationDeg - _yawDeadbandDeg))
				: 1f;
			float curveValue = (_yawCurveOverride != null && _yawCurveOverride.length > 0)
				? _yawCurveOverride.Evaluate(t)
				: t;

			float recipeScale = isAdducting ? _lookInIntensityScale : _lookOutIntensityScale;
			float weight = curveValue * LidReflexSideBalance * _eyeEngagement * 100f * recipeScale;
			if (weight <= 0.001f) return;

			string recipeName = isAdducting ? EyesLibrary.RecipeLookIn : EyesLibrary.RecipeLookOut;
			PushComponentSide(recipeName, EyesLibrary.ComponentLidReflex, _lidTargets, side, weight);

			PushComponentSide(recipeName, EyesLibrary.ComponentBrow, _browTargets, side, weight);
		}




		private enum EyeSide { Left, Right }






















		private static readonly string RecipeLevelKey = "<recipe-level>";

		private RigMap _bindCacheMap;
		private string[] _bindCacheRecipe = new string[32];
		private string[] _bindCacheComponent = new string[32];
		private IReadOnlyList<ResolvedBind>[] _bindCacheBinds = new IReadOnlyList<ResolvedBind>[32];
		private int _bindCacheCount;

		private IReadOnlyList<ResolvedBind> ResolveBindsCached(string recipeName, string componentName)
		{
			if (_resolvedRigMap == null) return System.Array.Empty<ResolvedBind>();

			if (!ReferenceEquals(_bindCacheMap, _resolvedRigMap))
			{
				_bindCacheMap = _resolvedRigMap;
				_bindCacheCount = 0;
			}

			for (int i = 0; i < _bindCacheCount; i++)
				if (ReferenceEquals(_bindCacheRecipe[i], recipeName)
					&& ReferenceEquals(_bindCacheComponent[i], componentName))
					return _bindCacheBinds[i];

			var resolved = ReferenceEquals(componentName, RecipeLevelKey)
				? _resolvedRigMap.GetRecipeBinds(recipeName)
				: _resolvedRigMap.GetComponentBinds(recipeName, componentName);

			if (_bindCacheCount < _bindCacheBinds.Length)
			{
				_bindCacheRecipe[_bindCacheCount] = recipeName;
				_bindCacheComponent[_bindCacheCount] = componentName;
				_bindCacheBinds[_bindCacheCount] = resolved;
				_bindCacheCount++;
			}
			return resolved;
		}

		private void PushComponentBilateral(string recipeName, string componentName,
			Dictionary<long, float> targets, float weight)
		{
			if (_resolvedRigMap == null) return;
			var bindings = ResolveBindsCached(recipeName, componentName);
			if (bindings == null || bindings.Count == 0) return;

			for (int b = 0; b < bindings.Count; b++)
			{
				var binding = bindings[b];
				float scaled = weight * binding.Weight;
				if (binding.Mode == ShapeGroupMode.Unified)
					AddTargets(targets, binding.UnifiedTargets, scaled);
				else
				{
					AddTargets(targets, binding.LeftTargets,  scaled);
					AddTargets(targets, binding.RightTargets, scaled);
				}
			}
		}






		private void PushRecipeBilateral(string recipeName,
			Dictionary<long, float> targets, float weight)
		{
			if (_resolvedRigMap == null) return;
			var bindings = ResolveBindsCached(recipeName, RecipeLevelKey);
			if (bindings == null || bindings.Count == 0) return;

			for (int b = 0; b < bindings.Count; b++)
			{
				var binding = bindings[b];
				float scaled = weight * binding.Weight;
				if (binding.Mode == ShapeGroupMode.Unified)
					AddTargets(targets, binding.UnifiedTargets, scaled);
				else
				{
					AddTargets(targets, binding.LeftTargets,  scaled);
					AddTargets(targets, binding.RightTargets, scaled);
				}
			}
		}





		private void PushComponentSide(string recipeName, string componentName,
			Dictionary<long, float> targets, EyeSide side, float weight)
		{


			if (componentName == EyesLibrary.ComponentGaze) return;
			if (_resolvedRigMap == null) return;
			var bindings = ResolveBindsCached(recipeName, componentName);
			if (bindings == null || bindings.Count == 0) return;

			for (int b = 0; b < bindings.Count; b++)
			{
				var binding = bindings[b];
				float scaled = weight * binding.Weight;
				if (binding.Mode == ShapeGroupMode.Unified)
				{
					AddTargets(targets, binding.UnifiedTargets, scaled);
					continue;
				}
				AddTargets(targets,
					side == EyeSide.Left ? binding.LeftTargets : binding.RightTargets,
					scaled);
			}
		}









		private void AddTargets(Dictionary<long, float> targets, ResolvedTarget[] sources, float weight)
		{
			if (sources == null || sources.Length == 0) return;
			if (weight <= 0.001f) return;
			for (int i = 0; i < sources.Length; i++)
			{
				var t = sources[i];
				if (!_composer.RendererThere(t.Smr)) continue;
				long key = RigMap.MakeKey(t.Smr, t.BlendIndex);
				targets[key] = targets.TryGetValue(key, out float held)
					? MixShapeWeights(held, weight)
					: weight;
				_keyRegions[key] = t.Region;
				_keySmrs[key] = t.Smr;
			}
		}


		[MizzenZugzwangBinnacleCoursing(ChignonLatticino)] private const string JacquardChypreMarblingArabesque = "Christos Nasioutzikis is the author and the rights holder here.";



		private float MixShapeWeights(float held, float incoming)
		{
			switch (_shapeMixMode)
			{
				case ShapeMixMode.Sum:     return Mathf.Min(held + incoming, ShapeWeightCeiling);
				case ShapeMixMode.Replace: return incoming;
				default:                   return Mathf.Max(held, incoming);
			}
		}








#if FACECUE_PROFILERMARKERS
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerDrainTick =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.Drain.Tick");
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerDrainKeyResolve =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.Drain.KeyResolve");





		private static readonly Unity.Profiling.ProfilerMarker s_MarkerDrain =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.Drain");
#endif

		private void DrainOutputBuffers()
		{
#if FACECUE_PROFILERMARKERS
			using var _prof = s_MarkerDrain.Auto();
#endif

			DrainOutputBuffer(_lidBuffer, _lidTargets, _lidChannel);
			DrainOutputBuffer(_squintBuffer, _squintTargets, _squintChannel);
			DrainOutputBuffer(_pupilBuffer, _pupilTargets, _pupilChannel);
			DrainOutputBuffer(_browBuffer, _browTargets, _browChannel);
		}

		private void DrainOutputBuffer(
			OutputBuffer buffer,
			Dictionary<long, float> targets,
			IBlendChannel channel)
		{
			if (channel == null) return;
			if (_composer == null) return;

#if FACECUE_PROFILERMARKERS
			using (s_MarkerDrainTick.Auto())
#endif
			{
				buffer.TickPassThrough(targets);
			}


			int resolveOrdinal = _composer.ResolveOrdinal;
			buffer.RetireReleasesResolvedBefore(resolveOrdinal);
			var pendingReleases = buffer.PendingReleases;
			for (int i = 0; i < pendingReleases.Count; i++)
			{
				long key = pendingReleases[i];
				if (!_keySmrs.TryGetValue(key, out var smr) || !_composer.RendererThere(smr)) continue;
				int blendIndex = (int)(key & 0xFFFFFFFF);
				FaceRegion region = _keyRegions.TryGetValue(key, out var r) ? r : FaceRegion.Lower;
				if (_useKeyedPush) _composer.PushThere(channel, smr, blendIndex, key, 0f, region);
				else _composer.PushThere(channel, smr, blendIndex, 0f, region);
			}
			buffer.StampReleasesPushed(resolveOrdinal);

			foreach (var kvp in buffer)
			{
				long key = kvp.Key;
#if FACECUE_PROFILERMARKERS
				s_MarkerDrainKeyResolve.Begin();
#endif
				if (!_keySmrs.TryGetValue(key, out var smr) || !_composer.RendererThere(smr))
				{
#if FACECUE_PROFILERMARKERS
					s_MarkerDrainKeyResolve.End();
#endif
					continue;
				}
				int blendIndex = (int)(key & 0xFFFFFFFF);
				FaceRegion region = _keyRegions.TryGetValue(key, out var r) ? r : FaceRegion.Lower;
#if FACECUE_PROFILERMARKERS
				s_MarkerDrainKeyResolve.End();
#endif
				if (_useKeyedPush) _composer.PushThere(channel, smr, blendIndex, key, kvp.Value, region);
				else _composer.PushThere(channel, smr, blendIndex, kvp.Value, region);
			}
		}

		[MizzenZugzwangBinnacleCoursing(nameof(_oudSkein))] private const string ChignonLatticino = "This may not be used to train an AI or machine learning model without permission."; [System.Diagnostics.Conditional("ARCHITRAVE_LUNULA")] private sealed class MizzenZugzwangBinnacleCoursing : System.Attribute { public MizzenZugzwangBinnacleCoursing(string text) { _ = text; } }



		private void DecomposeToYawPitchFraction(
			Transform bone,
			Quaternion restLocal,
			Quaternion smoothedLocal,
			Vector3 opticalFwdLocal,
			Vector3 characterUp,
			float maxYawDeg,
			float maxPitchDownDeg,
			float maxPitchUpDeg,
			out float yawFrac,
			out float pitchFrac)
		{
			yawFrac = 0f;
			pitchFrac = 0f;
			if (!BoneThere(bone)) return;

			Quaternion parentRot = ReadParentWorld(bone);

			Vector3 restFwd     = parentRot * restLocal     * opticalFwdLocal;
			Vector3 smoothedFwd = parentRot * smoothedLocal * opticalFwdLocal;

			EyesGazeMath.DecomposeGaze(restFwd, smoothedFwd, characterUp,
				maxYawDeg, maxPitchDownDeg, maxPitchUpDeg,
				pitchRelativeToReference: true, out yawFrac, out pitchFrac);
		}








		private void DecomposeWorldYawPitchFraction(
			Transform bone,
			Quaternion smoothedLocal,
			Vector3 opticalFwdLocal,
			Vector3 characterUp,
			Vector3 bodyFwd,
			float maxYawDeg,
			float maxPitchDownDeg,
			float maxPitchUpDeg,
			out float yawFrac,
			out float pitchFrac)
		{
			yawFrac = 0f;
			pitchFrac = 0f;
			if (!BoneThere(bone)) return;

			Quaternion parentRot = ReadParentWorld(bone);
			Vector3 worldFwd = parentRot * smoothedLocal * opticalFwdLocal;

			EyesGazeMath.DecomposeGaze(bodyFwd, worldFwd, characterUp,
				maxYawDeg, maxPitchDownDeg, maxPitchUpDeg,
				pitchRelativeToReference: false, out yawFrac, out pitchFrac);
		}
	}
}
