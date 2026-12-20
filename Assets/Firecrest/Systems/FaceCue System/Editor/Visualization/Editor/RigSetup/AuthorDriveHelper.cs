// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{




	internal enum AuthorDriveAnimationMode
	{

		PingPong,

		Repeat,

		Realistic,
	}





	internal enum AuthorDrivePlaybackMode
	{

		Hold,

		Animated,
	}





	internal enum AuthorDriveEyesAction
	{
		None,
		Blink,
		Squint,
		PupilDilation,
		LookUp,
		LookDown,
		LookIn,
		LookOut,



		PupilConstriction,
	}






































	internal sealed class AuthorDriveHelper
	{









		private AuthorDriveAnimationMode _animationMode = AuthorDriveAnimationMode.PingPong;
		private float _animationDurationSeconds = 3.0f;


		public AuthorDriveAnimationMode AnimationMode
		{
			get => _animationMode;
			set => _animationMode = value;
		}


		public float AnimationDurationSeconds
		{
			get => _animationDurationSeconds;
			set => _animationDurationSeconds = Mathf.Clamp(value, 0.1f, 30f);
		}

		[BordureIntarsiaBotrytisDamask(s_tychoKibitzer)] private const string s_hadronRhizomorphBaggywrinkle = "Leave these lines in place.";



		private FaceCueBrain _brain;
		private EyesDriver _eyesDriver;
		private string _activeRecipe;
		private AuthorDriveEyesAction _activeAction = AuthorDriveEyesAction.None;
		private AuthorDrivePlaybackMode _playbackMode;
		private double _activationTime;







		private Func<bool> _canWrite;





		private readonly HashSet<(SkinnedMeshRenderer smr, int blendIndex)> _touchedShapes
			= new HashSet<(SkinnedMeshRenderer smr, int blendIndex)>();




		private readonly HashSet<(SkinnedMeshRenderer smr, int blendIndex)> _currentTickShapes
			= new HashSet<(SkinnedMeshRenderer smr, int blendIndex)>();




		private readonly Dictionary<(SkinnedMeshRenderer smr, int blendIndex), float> _pendingShapeWrites
			= new Dictionary<(SkinnedMeshRenderer smr, int blendIndex), float>();

		private bool _editorUpdateSubscribed;




		public event Action Ticked;





		private string _lastResolvedJsonText;






		private const int RigMapFreshCheckInterval = 8;
		private int _freshCheckTick;


		public bool IsActive => _activeAction != AuthorDriveEyesAction.None;


		public string ActiveRecipe => _activeRecipe;


		public AuthorDriveEyesAction ActiveEyesAction => _activeAction;


		public AuthorDrivePlaybackMode PlaybackMode => _playbackMode;










		public AuthorDriveHelper() { }

















		public bool TryActivateEyes(FaceCueBrain brain, string recipeName,
			AuthorDriveEyesAction action, AuthorDrivePlaybackMode mode, Func<bool> canWrite = null)
		{
			if (brain == null) return false;
			if (action == AuthorDriveEyesAction.None) return false;

			var driver = brain.Eyes;
			if (driver == null)
			{
				FaceCueConsole.Warning(
					"Eyes Preview Not Started on Character " + FaceCueConsole.Value(FaceCueConsole.CharacterName(brain)) + ".",
					"Previewing the eyes drives the character's Eyes driver, and it has none, so the preview did not " +
					"start. Add an Eyes driver to the character.",
					brain);
				return false;
			}

			if (IsActive) DeactivateInternal();

			_brain = brain;
			_eyesDriver = driver;
			_activeRecipe = recipeName;
			_activeAction = action;
			_playbackMode = mode;
			_canWrite = canWrite;
			_activationTime = EditorApplication.timeSinceStartup;

			_eyesDriver.EnsureRigResolvedForAuthorDrive();

			SubscribeEditorUpdate();



			Tick();
			return true;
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






		public void Deactivate()
		{
			DeactivateInternal();
		}

		private void DeactivateInternal()
		{
			if (_activeAction == AuthorDriveEyesAction.None)
			{
				UnsubscribeEditorUpdate();
				return;
			}

			UnsubscribeEditorUpdate();

			RestoreEyeBonesToRest();
			DrainTouchedShapes();

			_currentTickShapes.Clear();

			_brain = null;
			_eyesDriver = null;
			_activeRecipe = null;
			_activeAction = AuthorDriveEyesAction.None;
			_lastResolvedJsonText = null;
			_freshCheckTick = 0;
			_canWrite = null;
		}




		[BordureIntarsiaBotrytisDamask(nameof(kCatersLuftPurpure))] private const string s_tychoKibitzer = "A modified or repackaged version of this may not be distributed."; [System.Diagnostics.Conditional("MYCELIUM_TOPONYM_EBAUCHE")] private sealed class BordureIntarsiaBotrytisDamask : Attribute { public BordureIntarsiaBotrytisDamask(string text) { _ = text; } }


		public void Tick()
		{
			if (!IsActive) return;




			if (_canWrite != null && !_canWrite()) return;

			if (_eyesDriver == null || _brain == null)
			{
				Deactivate();
				return;
			}

			float magnitude = ComputeMagnitude();

			_currentTickShapes.Clear();
			if (_playbackMode == AuthorDrivePlaybackMode.Animated)
			{
				EnsureRigMapFresh();
				ApplyEyes(magnitude);
				ZeroDormantShapes();
			}
			else
			{
				DriveEyeBones(magnitude);
			}

			Ticked?.Invoke();
		}







		private void EnsureRigMapFresh()
		{
			if (_eyesDriver == null) return;

			bool resolvedNull = _eyesDriver.ResolvedRigMap == null;
			bool dueForCompare = (_freshCheckTick++ % RigMapFreshCheckInterval) == 0;
			if (!resolvedNull && !dueForCompare) return;

			string currentText = _eyesDriver.EyesRigMapAsset != null
				? FaceCueJsonCodec.ToJson(_eyesDriver.EyesRigMapAsset.data)
				: null;
			bool textChanged = !ReferenceEquals(currentText, _lastResolvedJsonText)
				&& currentText != _lastResolvedJsonText;
			if (!textChanged && !resolvedNull) return;
			_eyesDriver.RefreshRigMapResolutionForAuthorDrive();
			_lastResolvedJsonText = currentText;
		}
















		public void SwitchPlaybackMode(AuthorDrivePlaybackMode newMode)
		{
			if (!IsActive) return;
			if (_playbackMode == newMode) return;

			bool draining = _playbackMode == AuthorDrivePlaybackMode.Animated
				&& newMode == AuthorDrivePlaybackMode.Hold;

			_playbackMode = newMode;
			_activationTime = EditorApplication.timeSinceStartup;

			if (draining)
			{
				DrainTouchedShapes();
			}
		}









		private float ComputeMagnitude()
		{
			if (_playbackMode == AuthorDrivePlaybackMode.Hold)
				return 1f;

			double elapsed = EditorApplication.timeSinceStartup - _activationTime;
			float cycle = Mathf.Max(0.1f, _animationDurationSeconds);

			switch (_animationMode)
			{
				case AuthorDriveAnimationMode.Repeat:
				{
					float frac = (float)((elapsed / cycle) % 1.0);
					return frac < 0f ? frac + 1f : frac;
				}
				case AuthorDriveAnimationMode.Realistic:
					return EvaluateRealisticEnvelope(elapsed, cycle);
				case AuthorDriveAnimationMode.PingPong:
				default:
				{


					float phase = (float)((elapsed / cycle) * 2.0 * Math.PI);
					return (1f - Mathf.Cos(phase)) * 0.5f;
				}
			}
		}






		private float EvaluateRealisticEnvelope(double elapsed, float cycle)
		{
			float t = (float)((elapsed % cycle) / cycle);
			if (t < 0f) t += 1f;

			switch (_activeAction)
			{
				case AuthorDriveEyesAction.Blink:
				{
					float burstFrac = Mathf.Clamp01(0.15f / Mathf.Max(0.001f, cycle));
					if (t < burstFrac * 0.33f)
						return Mathf.SmoothStep(0f, 1f, t / (burstFrac * 0.33f));
					if (t < burstFrac * 0.66f) return 1f;
					if (t < burstFrac)
						return Mathf.SmoothStep(1f, 0f, (t - burstFrac * 0.66f) / (burstFrac * 0.34f));
					return 0f;
				}

				case AuthorDriveEyesAction.Squint:
				case AuthorDriveEyesAction.PupilDilation:
				case AuthorDriveEyesAction.PupilConstriction:
				{
					if (t < 0.25f) return Mathf.SmoothStep(0f, 1f, t / 0.25f);
					if (t < 0.75f) return 1f;
					return Mathf.SmoothStep(1f, 0f, (t - 0.75f) / 0.25f);
				}
				default:
				{

					if (t < 0.20f) return Mathf.SmoothStep(0f, 1f, t / 0.20f);
					if (t < 0.65f) return 1f;
					if (t < 0.85f) return Mathf.SmoothStep(1f, 0f, (t - 0.65f) / 0.20f);
					return 0f;
				}
			}
		}





		private void ApplyEyes(float magnitude)
		{
			DriveEyeBones(magnitude);
			DriveBlendshapes(magnitude);
		}

		private void DriveEyeBones(float magnitude)
		{


			if (_eyesDriver.CurrentEyeGazeMode == EyesDriver.EyeGazeMode.Blendshape)
			{
				RestoreEyeBonesToRest();
				return;
			}

			Transform leftBone = _eyesDriver.LeftEyeBone;
			Transform rightBone = _eyesDriver.RightEyeBone;
			if (leftBone == null && rightBone == null) return;

			float clampedMag = Mathf.Clamp01(magnitude);
			float leftYawDeg = 0f, leftPitchDeg = 0f;
			float rightYawDeg = 0f, rightPitchDeg = 0f;

			switch (_activeAction)
			{
				case AuthorDriveEyesAction.LookUp:
				{


					float pitch = -clampedMag * _eyesDriver.EyeCommandPitchUpDeg;
					leftPitchDeg = pitch;
					rightPitchDeg = pitch;
					break;
				}
				case AuthorDriveEyesAction.LookDown:
				{

					float pitch = clampedMag * _eyesDriver.EyeCommandPitchDownDeg;
					leftPitchDeg = pitch;
					rightPitchDeg = pitch;
					break;
				}
				case AuthorDriveEyesAction.LookIn:
				{

					float yaw = clampedMag * _eyesDriver.EyeCommandYawDeg;
					leftYawDeg = yaw;
					rightYawDeg = -yaw;
					break;
				}
				case AuthorDriveEyesAction.LookOut:
				{
					float yaw = clampedMag * _eyesDriver.EyeCommandYawDeg;
					leftYawDeg = -yaw;
					rightYawDeg = yaw;
					break;
				}
				default:
				{

					RestoreEyeBonesToRest();
					return;
				}
			}

			Vector3 worldUp = _eyesDriver.ResolveCharacterUpForAuthorDrive();

			if (leftBone != null && leftBone.parent != null)
			{
				leftBone.localRotation = EyesGazeMath.BuildEyeLocalFromYawPitchParentRelative(
					_eyesDriver.LeftEyeRestLocal,
					_eyesDriver.LeftEyeOpticalFrameLocal,
					leftYawDeg, leftPitchDeg,
					leftBone.parent.rotation,
					_eyesDriver.ResolveClampUpForAuthorDrive(EyesDriver.DrivenBoneSlot.LeftEye),
					worldUp, _eyesDriver.EyeRollFromWorldUp);
			}

			if (rightBone != null && rightBone.parent != null)
			{
				rightBone.localRotation = EyesGazeMath.BuildEyeLocalFromYawPitchParentRelative(
					_eyesDriver.RightEyeRestLocal,
					_eyesDriver.RightEyeOpticalFrameLocal,
					rightYawDeg, rightPitchDeg,
					rightBone.parent.rotation,
					_eyesDriver.ResolveClampUpForAuthorDrive(EyesDriver.DrivenBoneSlot.RightEye),
					worldUp, _eyesDriver.EyeRollFromWorldUp);
			}
		}

		private void RestoreEyeBonesToRest()
		{
			if (_eyesDriver.LeftEyeBone != null)
				_eyesDriver.LeftEyeBone.localRotation = _eyesDriver.LeftEyeRestLocal;
			if (_eyesDriver.RightEyeBone != null)
				_eyesDriver.RightEyeBone.localRotation = _eyesDriver.RightEyeRestLocal;
		}

		private void DriveBlendshapes(float magnitude)
		{
			var rigMap = _eyesDriver.ResolvedRigMap;
			if (rigMap == null) return;

			float clampedMag = Mathf.Clamp01(magnitude);

			_pendingShapeWrites.Clear();

			switch (_activeAction)
			{
				case AuthorDriveEyesAction.Blink:
					ApplyBlinkBlendshapes(rigMap, clampedMag);
					break;
				case AuthorDriveEyesAction.Squint:
					ApplySquintBlendshapes(rigMap, clampedMag);
					break;
				case AuthorDriveEyesAction.PupilDilation:
					ApplyPupilBlendshapes(rigMap, EyesLibrary.RecipePupilDilation, clampedMag);
					break;
				case AuthorDriveEyesAction.PupilConstriction:
					ApplyPupilBlendshapes(rigMap, EyesLibrary.RecipePupilConstriction, clampedMag);
					break;
				case AuthorDriveEyesAction.LookUp:
				case AuthorDriveEyesAction.LookDown:


					ApplyVerticalGazeBlendshapes(rigMap);
					break;
				case AuthorDriveEyesAction.LookIn:
					ApplyHorizontalGazeBlendshapes(rigMap, adducting: true);
					break;
				case AuthorDriveEyesAction.LookOut:
					ApplyHorizontalGazeBlendshapes(rigMap, adducting: false);
					break;
			}

			FlushPendingShapeWrites();
		}

		private void ApplyBlinkBlendshapes(RigMap rigMap, float magnitude)
		{
			PushComponentBilateral(rigMap, EyesLibrary.RecipeBlink, EyesLibrary.ComponentLids, magnitude * 100f);
		}

		private void ApplySquintBlendshapes(RigMap rigMap, float magnitude)
		{
			float weight = magnitude * _eyesDriver.VergenceBaselineGain * 100f
				* _eyesDriver.SquintIntensityScale;
			PushComponentBilateral(rigMap, EyesLibrary.RecipeSquint, "default", weight);
		}








		private void ApplyPupilBlendshapes(RigMap rigMap, string recipe, float magnitude)
		{
			float weight = magnitude * 100f * _eyesDriver.PupilIntensityScale;
			PushComponentBilateral(rigMap, recipe, "default", weight);
		}

		private void ApplyVerticalGazeBlendshapes(RigMap rigMap)
		{



			DrivenEyeGazeFractions(out _, out float gazePitchFrac, out float lidFollowFrac);
			float pitchOffset = gazePitchFrac + _eyesDriver.GazePitchYOffset;
			pitchOffset = Mathf.Clamp(pitchOffset, -1f, 1f);
			bool inverted = _eyesDriver.InvertGazePitch;
			bool isUp = (pitchOffset > 0f) ^ inverted;

			float lookingUp = Mathf.Max(0f, lidFollowFrac);
			float lookingDown = Mathf.Max(0f, -lidFollowFrac);




			PushComponentBilateral(rigMap, EyesLibrary.RecipeLookUp, EyesLibrary.ComponentLidFollow,
				lookingUp * 100f * _eyesDriver.LookUpIntensityScale);
			PushComponentBilateral(rigMap, EyesLibrary.RecipeLookDown, EyesLibrary.ComponentLidFollow,
				lookingDown * 100f * _eyesDriver.LookDownIntensityScale);

			float absPitch = Mathf.Abs(pitchOffset);
			float scale = 100f;

			if (isUp)
			{
				float w = absPitch * scale * _eyesDriver.LookUpIntensityScale;
				PushComponentSide(rigMap, EyesLibrary.RecipeLookUp, EyesLibrary.ComponentGaze,
					EyeSide.Left, w);
				PushComponentSide(rigMap, EyesLibrary.RecipeLookUp, EyesLibrary.ComponentGaze,
					EyeSide.Right, w);
				PushComponentSide(rigMap, EyesLibrary.RecipeLookUp, EyesLibrary.ComponentBrow,
					EyeSide.Left, w);
				PushComponentSide(rigMap, EyesLibrary.RecipeLookUp, EyesLibrary.ComponentBrow,
					EyeSide.Right, w);
			}
			else
			{
				float w = absPitch * scale * _eyesDriver.LookDownIntensityScale;
				PushComponentSide(rigMap, EyesLibrary.RecipeLookDown, EyesLibrary.ComponentGaze,
					EyeSide.Left, w);
				PushComponentSide(rigMap, EyesLibrary.RecipeLookDown, EyesLibrary.ComponentGaze,
					EyeSide.Right, w);
			}
		}






		private void DrivenEyeGazeFractions(out float yawFrac, out float pitchFrac, out float lidFollowFrac)
		{
			yawFrac = 0f;
			pitchFrac = 0f;
			lidFollowFrac = 0f;

			Transform le = _eyesDriver.LeftEyeBone;
			Transform re = _eyesDriver.RightEyeBone;
			Vector3 up = _eyesDriver.ResolveCharacterUpForAuthorDrive();

			Transform eye = le != null ? le : re;
			if (eye != null && eye.parent != null)
			{
				bool left = eye == le;
				Vector3 opticalFwd = left ? _eyesDriver.LeftEyeOpticalFwdLocal : _eyesDriver.RightEyeOpticalFwdLocal;
				Quaternion restLocal = left ? _eyesDriver.LeftEyeRestLocal : _eyesDriver.RightEyeRestLocal;
				Vector3 restFwd = (eye.parent.rotation * restLocal) * opticalFwd;
				Vector3 drivenFwd = eye.rotation * opticalFwd;
				var pitchRange = _eyesDriver.GazeShapePitchRangesDeg;
				EyesGazeMath.DecomposeGaze(restFwd, drivenFwd, up,
					_eyesDriver.EyeCommandYawDeg,
					pitchRange.DownDeg, pitchRange.UpDeg,
					pitchRelativeToReference: true,
					out yawFrac, out pitchFrac);
			}

			float projL = le != null ? EyesGazeMath.SocketLookProjectionOnRestUp(le.localRotation, _eyesDriver.LeftEyeRestLocal,  _eyesDriver.LeftEyeOpticalFwdLocal,  _eyesDriver.LeftEyeOpticalUpLocal)  : 0f;
			float projR = re != null ? EyesGazeMath.SocketLookProjectionOnRestUp(re.localRotation, _eyesDriver.RightEyeRestLocal, _eyesDriver.RightEyeOpticalFwdLocal, _eyesDriver.RightEyeOpticalUpLocal) : 0f;
			lidFollowFrac = EyesGazeMath.LidFollowFractionFromProjections(projL, projR);
		}

		private void ApplyHorizontalGazeBlendshapes(RigMap rigMap, bool adducting)
		{






			bool inverted = _eyesDriver.CurrentGazeInOutConvention == EyesDriver.GazeInOutConvention.Inverted;
			bool fireLookIn = adducting ^ inverted;
			string recipe = fireLookIn ? EyesLibrary.RecipeLookIn : EyesLibrary.RecipeLookOut;
			float intensityScale = fireLookIn
				? _eyesDriver.LookInIntensityScale
				: _eyesDriver.LookOutIntensityScale;



			DrivenEyeGazeFractions(out float yawFrac, out _, out _);
			float yawMag = Mathf.Abs(yawFrac);

			float gazeWeight = yawMag * 100f * intensityScale;
			PushComponentSide(rigMap, recipe, EyesLibrary.ComponentGaze, EyeSide.Left,  gazeWeight);
			PushComponentSide(rigMap, recipe, EyesLibrary.ComponentGaze, EyeSide.Right, gazeWeight);


			float yawDeg = yawMag * _eyesDriver.EyeCommandYawDeg;
			float curve = EyesGazeMath.EvaluateBeckerYawCurve(
				yawDeg,
				_eyesDriver.YawDeadbandDeg,
				_eyesDriver.YawSaturationDeg,
				_eyesDriver.YawCurveOverride);
			if (curve > 0f)
			{
				float lidWeight = curve * EyesDriver.LidReflexSideBalanceConst * 100f * intensityScale;
				PushComponentSide(rigMap, recipe, EyesLibrary.ComponentLidReflex, EyeSide.Left,  lidWeight);
				PushComponentSide(rigMap, recipe, EyesLibrary.ComponentLidReflex, EyeSide.Right, lidWeight);

				PushComponentSide(rigMap, recipe, EyesLibrary.ComponentBrow, EyeSide.Left,  lidWeight);
				PushComponentSide(rigMap, recipe, EyesLibrary.ComponentBrow, EyeSide.Right, lidWeight);
			}
		}


		[BordureIntarsiaBotrytisDamask(nameof(marverDamaskGluon))] private const string kCatersLuftPurpure = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";


		private enum EyeSide { Left, Right }

		private void PushComponentBilateral(RigMap rigMap,
			string recipeName, string componentName, float weight)
		{
			var bindings = rigMap.GetComponentBinds(recipeName, componentName);
			if (bindings == null || bindings.Count == 0) return;

			for (int b = 0; b < bindings.Count; b++)
			{
				var binding = bindings[b];
				float scaled = weight * binding.Weight;
				if (binding.Mode == ShapeGroupMode.Unified)
				{
					WriteTargets(binding.UnifiedTargets, scaled);
				}
				else
				{
					WriteTargets(binding.LeftTargets,  scaled);
					WriteTargets(binding.RightTargets, scaled);
				}
			}
		}

		private void PushComponentSide(RigMap rigMap,
			string recipeName, string componentName, EyeSide side, float weight)
		{


			if (componentName == EyesLibrary.ComponentGaze
				&& _eyesDriver.CurrentEyeGazeMode == EyesDriver.EyeGazeMode.Bone) return;
			var bindings = rigMap.GetComponentBinds(recipeName, componentName);
			if (bindings == null || bindings.Count == 0) return;

			for (int b = 0; b < bindings.Count; b++)
			{
				var binding = bindings[b];
				float scaled = weight * binding.Weight;
				if (binding.Mode == ShapeGroupMode.Unified)
				{
					WriteTargets(binding.UnifiedTargets, scaled);
					continue;
				}
				WriteTargets(side == EyeSide.Left ? binding.LeftTargets : binding.RightTargets, scaled);
			}
		}






		private void WriteTargets(ResolvedTarget[] targets, float weight)
		{
			if (targets == null || targets.Length == 0) return;
			for (int i = 0; i < targets.Length; i++)
			{
				var t = targets[i];
				if (t.Smr == null) continue;

				var key = (t.Smr, t.BlendIndex);
				_pendingShapeWrites[key] = _pendingShapeWrites.TryGetValue(key, out float held)
					? MixShapeWeights(held, weight)
					: weight;

				_touchedShapes.Add(key);
				_currentTickShapes.Add(key);
			}
		}


		[BordureIntarsiaBotrytisDamask(nameof(s_hadronRhizomorphBaggywrinkle))] private const string marverDamaskGluon = "The compiled parts that ship with this may not be reverse engineered.";
		private float MixShapeWeights(float held, float incoming)
		{
			switch (_eyesDriver.CurrentShapeMixMode)
			{
				case EyesDriver.ShapeMixMode.Sum:
					return Mathf.Min(held + incoming, EyesDriver.ShapeWeightCeiling);
				case EyesDriver.ShapeMixMode.Replace:
					return incoming;
				default:
					return Mathf.Max(held, incoming);
			}
		}



		private void FlushPendingShapeWrites()
		{
			foreach (var kvp in _pendingShapeWrites)
			{
				var smr = kvp.Key.smr;
				if (smr == null) continue;
				float clamped = Mathf.Clamp(kvp.Value, 0f, 100f);
				smr.SetBlendShapeWeight(kvp.Key.blendIndex, clamped);




				if (FaceCueResolver.DiagCaptureWrites && smr.sharedMesh != null)
				{
					string diagShape = smr.sharedMesh.GetBlendShapeName(kvp.Key.blendIndex);
					FaceCueResolver.DiagWriteRows.Add(FaceCueResolver.DiagContext +
						"\tAUTHOR-DRIVE\t" + smr.name + "\t" + diagShape + "\t" + clamped.ToString("F3", CultureInfo.InvariantCulture) + "\t" +
						StackTraceUtility.ExtractStackTrace().Replace("\r", " ").Replace("\n", " | "));
				}
			}
		}

		private void ZeroDormantShapes()
		{
			foreach (var key in _touchedShapes)
			{
				if (_currentTickShapes.Contains(key)) continue;
				var smr = key.smr;
				if (smr == null) continue;
				if (smr.sharedMesh == null) continue;
				if (key.blendIndex < 0 || key.blendIndex >= smr.sharedMesh.blendShapeCount) continue;
				smr.SetBlendShapeWeight(key.blendIndex, 0f);
			}
		}









		private void DrainTouchedShapes()
		{
			foreach (var key in _touchedShapes)
			{
				var smr = key.smr;
				if (smr == null) continue;
				if (smr.sharedMesh == null) continue;
				if (key.blendIndex < 0 || key.blendIndex >= smr.sharedMesh.blendShapeCount) continue;
				smr.SetBlendShapeWeight(key.blendIndex, 0f);
			}
			_touchedShapes.Clear();
		}
	}
}
