// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{




	public partial class EyesDriver
	{

		[TwillFukinagashiAustringer(nameof(s_rigelStyraxCartouche))] private const string _stipeColophon = "Keeping this statement in place is a condition of the licence.";


		/// <summary>
		/// How much of the chest's own range a look may spend, as a fraction. Zero holds the chest composed
		/// and lets the turn go unfinished. Clamped to [0, 1].
		/// </summary>
		/// <remarks>The Simple engine's dial. The Biomechanical engine divides the trunk through the absorb instead.</remarks>
		public float CascadeChestEffortSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _cascadeChestEffort;
			}
			set
			{
				if (SetAsideCascadeChestEffortSetting(value)) return;
				_cascadeChestEffort = Mathf.Clamp01(value);
			}
		}

		/// <summary>
		/// How much of the abdomen's own range a look may spend, as a fraction. Usually low, since a real
		/// lower back barely twists. Clamped to [0, 1].
		/// </summary>
		/// <remarks>The Simple engine's dial. The Biomechanical engine divides the trunk through the absorb instead.</remarks>
		public float CascadeAbdomenEffortSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _cascadeAbdomenEffort;
			}
			set
			{
				if (SetAsideCascadeAbdomenEffortSetting(value)) return;
				_cascadeAbdomenEffort = Mathf.Clamp01(value);
			}
		}










		internal bool CascadePredictHeadMotionSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _cascadePredictHeadMotion;
			}
			set
			{
				if (SetAsideCascadePredictHeadMotionSetting(value)) return;
				_cascadePredictHeadMotion = value;
			}
		}


		[NonSerialized] private Quaternion _cascadePrevHeadLookat = Quaternion.identity;
		[NonSerialized] private Quaternion[] _cascadePrevNeckLookats = Array.Empty<Quaternion>();
		[NonSerialized] private Quaternion[] _cascadePrevBodyLookats = Array.Empty<Quaternion>();


		[NonSerialized] private Quaternion[] _cascadeNeckInstants = Array.Empty<Quaternion>();
		[NonSerialized] private Quaternion[] _cascadeBodyInstants = Array.Empty<Quaternion>();


		[NonSerialized] private readonly Transform[] _cascadeBaseWalk = new Transform[32];

[TwillFukinagashiAustringer(s_batingRhumb)] private const string s_rigelStyraxCartouche = "Every right in this work is reserved to Christos Nasioutzikis.";



#if FACECUE_PROFILERMARKERS
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerCascadeEyeSolve =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.Cascade.EyeSolve");
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerCascadeChainInstants =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.Cascade.ChainInstants");
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerCascadeSmoothing =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.Cascade.Smoothing");





		private static readonly Unity.Profiling.ProfilerMarker s_MarkerCascadeEyeClamped =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.Cascade.EyeClampedLookat");
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerCascadeChainHead =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.Cascade.ChainHead");
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerCascadeChainNeck =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.Cascade.ChainNeck");
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerCascadeChainBody =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.Cascade.ChainBody");




		private static readonly Unity.Profiling.ProfilerMarker s_MarkerClampedImpl =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.ClampedLookatImpl");




		private static readonly Unity.Profiling.ProfilerMarker s_MarkerImplAngles =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.ClampedLookatImpl.Angles");
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerImplClamp =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.ClampedLookatImpl.Clamp");
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerImplRebuild =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.ClampedLookatImpl.Rebuild");
#endif





		[TwillFukinagashiAustringer(nameof(murrinePheonTauon))] private const string s_batingRhumb = "Training a model on these sources needs the author's agreement first.";


		private void ComputeLookatCascade(Transform target, float dt)
		{
#if FACECUE_PROFILERMARKERS
			using var _ = s_MarkerComputeLookatCascade.Auto();
#endif
			CaptureRestPosesIfNeeded();

			Vector3 targetPos = ReadTargetPosition(target);
			Vector3 characterUp = ResolveCharacterUp();



			Vector3 chainTargetPos = targetPos;
			if (LookAwayOffsetActive)
			{
				Vector3 eyeMid = ResolveEyeMidpoint();
				chainTargetPos = TurnAimForLookAway(eyeMid, targetPos, LookAwayAimShare);
				targetPos = TurnAimForLookAway(eyeMid, targetPos, 1f);
			}

#if FACECUE_PROFILERMARKERS
			s_MarkerCascadeChainInstants.Begin();
#endif
			ComputeChainCascadeInstants(chainTargetPos, characterUp,
				out Quaternion headInstant,
				out Quaternion[] neckInstants,
				out Quaternion[] bodyInstants);
#if FACECUE_PROFILERMARKERS
			s_MarkerCascadeChainInstants.End();
#endif

			bool seeding = !_hasInitialLookat;
			CaptureCascadeChainLookatsBeforeStep();

			float eyeTau = 0f;
			if (seeding)
			{
				_smoothedHeadLookat  = headInstant;
				if (neckInstants != null)
					for (int i = 0; i < neckInstants.Length; i++)
						_smoothedNeckLookats[i] = neckInstants[i];
				if (bodyInstants != null)
					for (int i = 0; i < bodyInstants.Length; i++)
						_smoothedBodyLookats[i] = bodyInstants[i];
			}
			else
			{
#if FACECUE_PROFILERMARKERS
				s_MarkerCascadeSmoothing.Begin();
#endif
				ResolveActiveSmoothingTaus(out eyeTau, out float headTau, out float neckTau, out float bodyTau);

				_smoothedHeadLookat  = ConditionBoneOutput(_smoothedHeadLookat,  headInstant,  false, headTau, _headRateCapDegPerSec, ref _adaptiveSpeedHead,     dt);

				if (neckInstants != null)
					for (int i = 0; i < neckInstants.Length; i++)
						_smoothedNeckLookats[i] = ConditionBoneOutput(_smoothedNeckLookats[i], neckInstants[i], false, neckTau, _neckRateCapDegPerSec, ref _adaptiveSpeedNeck[i], dt);

				if (bodyInstants != null)
					for (int i = 0; i < bodyInstants.Length; i++)
						_smoothedBodyLookats[i] = ConditionBoneOutput(_smoothedBodyLookats[i], bodyInstants[i], false, bodyTau, _bodyRateCapDegPerSec, ref _adaptiveSpeedBody[i], dt);
#if FACECUE_PROFILERMARKERS
				s_MarkerCascadeSmoothing.End();
#endif
			}

#if FACECUE_PROFILERMARKERS
			s_MarkerCascadeEyeSolve.Begin();
			s_MarkerCascadeEyeClamped.Begin();
#endif

			bool drawnHead = TryResolveCascadeEyeHeadWorld(seeding, out Quaternion eyeHeadWorld);


			Quaternion leftInstant, rightInstant;
			Transform leftEye = PipelineLeftEye, rightEye = PipelineRightEye;
			if (_eyeConvergenceMode == EyeConvergenceMode.Parallel)
			{



				Vector3 eyeMid = drawnHead && PipelineLeftEyeThere && PipelineRightEyeThere
					? 0.5f * (CascadeEyeOrigin(leftEye, true, eyeHeadWorld)
						+ CascadeEyeOrigin(rightEye, true, eyeHeadWorld))
					: ResolveEyeMidpoint();
				Quaternion clampedLocal = SolveCascadeEye(
					leftEye, _leftEyeRestLocal, LeftEyeOpticalFrame, eyeMid, targetPos, characterUp,
					CascadeEyeParent(leftEye, drawnHead, eyeHeadWorld));
				leftInstant  = clampedLocal;
				rightInstant = clampedLocal;
			}
			else
			{
				leftInstant = SolveCascadeEye(
					leftEye, _leftEyeRestLocal, LeftEyeOpticalFrame,
					CascadeEyeOrigin(leftEye, drawnHead, eyeHeadWorld), targetPos, characterUp,
					CascadeEyeParent(leftEye, drawnHead, eyeHeadWorld));
				rightInstant = SolveCascadeEye(
					rightEye, _rightEyeRestLocal, RightEyeOpticalFrame,
					CascadeEyeOrigin(rightEye, drawnHead, eyeHeadWorld), targetPos, characterUp,
					CascadeEyeParent(rightEye, drawnHead, eyeHeadWorld));
			}
#if FACECUE_PROFILERMARKERS
			s_MarkerCascadeEyeClamped.End();
			s_MarkerCascadeEyeSolve.End();
#endif

			if (seeding)
			{
				_smoothedLeftLookat  = leftInstant;
				_smoothedRightLookat = rightInstant;
				_smoothedEyeLookatsSeeded = true;
				_hasInitialLookat = true;
				return;
			}

#if FACECUE_PROFILERMARKERS
			s_MarkerCascadeSmoothing.Begin();
#endif
			_smoothedLeftLookat  = ConditionBoneOutput(_smoothedLeftLookat,  leftInstant,  false, eyeTau,  _eyeRateCapDegPerSec,  ref _adaptiveSpeedLeftEye,  dt);
			_smoothedRightLookat = ConditionBoneOutput(_smoothedRightLookat, rightInstant, false, eyeTau,  _eyeRateCapDegPerSec,  ref _adaptiveSpeedRightEye, dt);
			_smoothedEyeLookatsSeeded = true;
#if FACECUE_PROFILERMARKERS
			s_MarkerCascadeSmoothing.End();
#endif
		}



		private void CaptureCascadeChainLookatsBeforeStep()
		{
			_cascadePrevHeadLookat = _smoothedHeadLookat;
			if (_cascadePrevNeckLookats.Length != _smoothedNeckLookats.Length)
				_cascadePrevNeckLookats = new Quaternion[_smoothedNeckLookats.Length];
			Array.Copy(_smoothedNeckLookats, _cascadePrevNeckLookats, _smoothedNeckLookats.Length);
			if (_cascadePrevBodyLookats.Length != _smoothedBodyLookats.Length)
				_cascadePrevBodyLookats = new Quaternion[_smoothedBodyLookats.Length];
			Array.Copy(_smoothedBodyLookats, _cascadePrevBodyLookats, _smoothedBodyLookats.Length);
		}






		private bool TryResolveCascadeEyeHeadWorld(bool seeding, out Quaternion headWorld)
		{
			headWorld = Quaternion.identity;
			if (!HeadThere) return false;
			if (!DiagInSpaceActual(GazeStateSegment.Head, out Quaternion drawn)) return false;
			headWorld = _cascadePredictHeadMotion && !seeding
				? CascadeChainTurnThisTick() * drawn
				: drawn;
			return true;
		}


		private Quaternion SolveCascadeEye(Transform eyeBone, Quaternion restLocal, OpticalFrame frame,
			Vector3 origin, Vector3 targetPos, Vector3 characterUp, Quaternion parentRot)
			=> ComputeBoneClampedLookat(eyeBone, restLocal, frame, origin, targetPos, characterUp,
				EffectiveEyeCommandYawDeg, EffectiveEyeCommandPitchDownDeg, EffectiveEyeCommandPitchUpDeg, _eyeRollFromWorldUp,
				_roundedRotationLimits, parentRot, out _, out _);



		private Quaternion CascadeEyeParent(Transform eyeBone, bool drawnHead, Quaternion eyeHeadWorld)
		{
			if (!BoneThere(eyeBone)) return Quaternion.identity;
			if (!drawnHead) return ReadParentWorld(eyeBone);
			return PredictedParentWorldFor(eyeBone, eyeHeadWorld, _headBone);
		}


		private Vector3 CascadeEyeOrigin(Transform eyeBone, bool drawnHead, Quaternion eyeHeadWorld)
		{
			if (!BoneThere(eyeBone)) return Vector3.zero;
			return drawnHead ? ResolveBiomechanicalEyeOrigin(eyeBone, eyeHeadWorld) : ReadBonePosition(eyeBone);
		}




		private Quaternion CascadeChainTurnThisTick()
		{
			int n = CollectHeadChainPath();
			if (n == 0) return Quaternion.identity;
			Transform top = _cascadeBaseWalk[n - 1];
			Quaternion root = ReadParentWorld(top);
			Quaternion now = root, before = root;
			float fade = GazeHandoffFadeWeight;
			for (int k = n - 1; k >= 0; k--)
			{
				ChainPushLocals(_cascadeBaseWalk[k], fade, out Quaternion nowLocal, out Quaternion beforeLocal);
				now *= nowLocal;
				before *= beforeLocal;
			}
			return now * Quaternion.Inverse(before);
		}



		private int CollectHeadChainPath()
		{
			int n = 0, topIndex = 0;
			for (Transform t = _headBone; BoneThere(t) && n < _cascadeBaseWalk.Length; t = BoneAbove(t))
			{
				_cascadeBaseWalk[n] = t;
				if (n > 0 && IsCascadeChainBone(t)) topIndex = n;
				n++;
			}
			return n == 0 ? 0 : topIndex + 1;
		}




		private void ChainPushLocals(Transform t, float fade, out Quaternion nowLocal, out Quaternion beforeLocal)
		{
			if (ReferenceEquals(t, _headBone))
			{
				BlendChainPush(t, HeadPushEngaged(), HeadPushWeight() * fade,
					_smoothedHeadLookat, _cascadePrevHeadLookat, out nowLocal, out beforeLocal);
				return;
			}
			for (int i = 0; i < _neckBones.Length; i++)
			{
				if (!ReferenceEquals(_neckBones[i].Bone, t)) continue;
				bool stored = i < _smoothedNeckLookats.Length && i < _cascadePrevNeckLookats.Length;
				BlendChainPush(t, stored && NeckPushEngaged(i), NeckPushWeight(i) * fade,
					stored ? _smoothedNeckLookats[i] : Quaternion.identity,
					stored ? _cascadePrevNeckLookats[i] : Quaternion.identity, out nowLocal, out beforeLocal);
				return;
			}
			for (int i = 0; i < _bodyBones.Length; i++)
			{
				if (!ReferenceEquals(_bodyBones[i].Bone, t)) continue;
				bool stored = i < _smoothedBodyLookats.Length && i < _cascadePrevBodyLookats.Length
					&& i < _bodyEngagements.Length;
				float w = stored ? _bodyEngagements[i] : 0f;
				if (_diagBodyPushAsTarget)
				{
					BlendChainPush(t, stored && w > EngagementPushEpsilon, w * fade,
						stored ? _smoothedBodyLookats[i] : Quaternion.identity,
						stored ? _cascadePrevBodyLookats[i] : Quaternion.identity, out nowLocal, out beforeLocal);
					return;
				}
				Quaternion basePose = BodyLeanBase(i, t);
				if (!stored || w <= EngagementPushEpsilon)
				{
					nowLocal = basePose;
					beforeLocal = basePose;
					return;
				}

				float bw = w * fade;
				nowLocal = basePose * BodyDeltaAtWeight(BodyLeanDeltaOnBase(i, _smoothedBodyLookats[i], basePose), bw);
				beforeLocal = basePose * BodyDeltaAtWeight(BodyLeanDeltaOnBase(i, _cascadePrevBodyLookats[i], basePose), bw);
				return;
			}
			nowLocal = ReadBoneLocal(t);
			beforeLocal = nowLocal;
		}

		private void BlendChainPush(Transform bone, bool engaged, float weight,
			Quaternion lookatNow, Quaternion lookatBefore, out Quaternion nowLocal, out Quaternion beforeLocal)
		{
			Quaternion basePose = _composer != null ? _composer.PeekResolvedBasePose(bone) : LocalRotationNow(bone);
			if (!engaged)
			{
				nowLocal = basePose;
				beforeLocal = basePose;
				return;
			}
			nowLocal = Quaternion.Slerp(basePose, lookatNow, weight);
			beforeLocal = Quaternion.Slerp(basePose, lookatBefore, weight);
		}

		private bool IsCascadeChainBone(Transform t)
		{
			for (int i = 0; i < _neckBones.Length; i++)
				if (ReferenceEquals(_neckBones[i].Bone, t)) return true;
			for (int i = 0; i < _bodyBones.Length; i++)
				if (ReferenceEquals(_bodyBones[i].Bone, t)) return true;
			return false;
		}







		private Quaternion CascadeBaseParentWorld(Transform bone)
		{
			Transform parent = BoneThere(bone) ? BoneAbove(bone) : null;
			if (!BoneThere(parent)) return Quaternion.identity;
			if (_composer == null) return ReadBoneWorld(parent);

			int n = 0, topIndex = -1;
			for (Transform t = parent; BoneThere(t) && n < _cascadeBaseWalk.Length; t = BoneAbove(t))
			{
				_cascadeBaseWalk[n] = t;
				if (IsCascadeChainBone(t)) topIndex = n;
				n++;
			}
			if (topIndex < 0) return ReadBoneWorld(parent);

			bool baseIsLive = true;
			for (int k = 0; k <= topIndex && baseIsLive; k++)
			{
				Transform t = _cascadeBaseWalk[k];
				if (!IsCascadeChainBone(t)) continue;
				Quaternion b = _composer.PeekResolvedBasePose(t);
				Quaternion l = ReadBoneLocal(t);
				baseIsLive = b.x == l.x && b.y == l.y && b.z == l.z && b.w == l.w;
			}
			if (baseIsLive) return ReadBoneWorld(parent);

			Transform top = _cascadeBaseWalk[topIndex];
			Quaternion q = ReadParentWorld(top);
			for (int k = topIndex; k >= 0; k--)
			{
				Transform t = _cascadeBaseWalk[k];
				q *= IsCascadeChainBone(t) ? _composer.PeekResolvedBasePose(t) : ReadBoneLocal(t);
			}
			return q;
		}












		private void ComputeChainCascadeInstants(
			Vector3 targetPos, Vector3 characterUp,
			out Quaternion headInstant,
			out Quaternion[] neckInstants,
			out Quaternion[] bodyInstants)
		{
			Vector3 anchorPos = HeadThere ? ReadBonePosition(_headBone) : ResolveEyeMidpoint();
			Vector3 toTarget = targetPos - anchorPos;



			if (toTarget.sqrMagnitude < 1e-6f ||
				!ComputeYawPitchDeltaWorld(ResolveAnchorRestFwd(),
					toTarget.normalized, characterUp,
					out float fullYaw, out float fullPitch))
			{
				headInstant  = HeadThere ? _headRestLocal : Quaternion.identity;
				neckInstants = FillChainAtRest(_neckBones, _neckRestLocals, ref _cascadeNeckInstants);
				bodyInstants = FillChainAtRest(_bodyBones, _bodyRestLocals, ref _cascadeBodyInstants);
				_cascadeHeadConsumed = Vector2.zero;
				for (int i = 0; i < _cascadeNeckConsumed.Length; i++) _cascadeNeckConsumed[i] = Vector2.zero;
				for (int i = 0; i < _cascadeBodyConsumed.Length; i++) _cascadeBodyConsumed[i] = Vector2.zero;
				return;
			}

			ComputeChainCascadeByShare(characterUp, fullYaw, fullPitch,
				out headInstant, out neckInstants, out bodyInstants);
		}







		private void ComputeChainCascadeByShare(
			Vector3 characterUp, float fullYaw, float fullPitch,
			out Quaternion headInstant,
			out Quaternion[] neckInstants,
			out Quaternion[] bodyInstants)
		{
			ChainShare share = ResolveChainShare(fullPitch);
			float deliveredYaw = 0f, deliveredPitch = 0f;

#if FACECUE_PROFILERMARKERS
			s_MarkerCascadeChainHead.Begin();
#endif
			if (HeadThere)
			{
				float yaw   = share.HeadYaw   * fullYaw;
				float pitch = share.HeadPitch * fullPitch;
				EyesGazeMath.ClampYawPitchToCone(ref yaw, ref pitch,
					_headMaxYawDeg       * _cascadeCervicalEffort,
					_headMaxPitchDownDeg * _cascadeCervicalEffort,
					_headMaxPitchUpDeg   * _cascadeCervicalEffort, _roundedRotationLimits);
				headInstant = BuildLocalFromYawPitchDelta(_headBone, _headRestLocal,
					HeadOpticalFwd, characterUp, yaw, pitch, CascadeBaseParentWorld(_headBone));
				_cascadeHeadConsumed = new Vector2(yaw, pitch);
				deliveredYaw   += yaw;
				deliveredPitch += pitch;
			}
			else
			{
				headInstant = Quaternion.identity;
				_cascadeHeadConsumed = Vector2.zero;
			}
#if FACECUE_PROFILERMARKERS
			s_MarkerCascadeChainHead.End();
#endif

#if FACECUE_PROFILERMARKERS
			s_MarkerCascadeChainNeck.Begin();
#endif
			neckInstants = ComputeCervicalShareList(share, characterUp, fullYaw, fullPitch,
				ref deliveredYaw, ref deliveredPitch);
#if FACECUE_PROFILERMARKERS
			s_MarkerCascadeChainNeck.End();
#endif

#if FACECUE_PROFILERMARKERS
			s_MarkerCascadeChainBody.Begin();
#endif


			float shortfallYaw   = fullYaw   - deliveredYaw;
			float shortfallPitch = fullPitch - deliveredPitch;
			ApplyLeanBackSuppression(ref shortfallYaw, ref shortfallPitch);
			bodyInstants = ComputeTrunkShareList(characterUp, shortfallYaw, shortfallPitch);
#if FACECUE_PROFILERMARKERS
			s_MarkerCascadeChainBody.End();
#endif
		}




		private Quaternion[] ComputeCervicalShareList(
			in ChainShare share, Vector3 characterUp, float fullYaw, float fullPitch,
			ref float deliveredYaw, ref float deliveredPitch)
		{
			if (_neckBones == null || _neckBones.Length == 0) return null;
			if (_cascadeNeckInstants.Length != _neckBones.Length)
				_cascadeNeckInstants = new Quaternion[_neckBones.Length];
			var arr = _cascadeNeckInstants;
			for (int i = 0; i < _neckBones.Length; i++)
			{
				var b = _neckBones[i];
				Quaternion rest = i < _neckRestLocals.Length ? _neckRestLocals[i] : Quaternion.identity;
				if (!BoneThere(b.Bone))
				{
					arr[i] = rest;
					if (i < _cascadeNeckConsumed.Length) _cascadeNeckConsumed[i] = Vector2.zero;
					continue;
				}
				NeckChainShare n = ResolveNeckChainShare(share, i);
				float yaw   = n.Yaw   * fullYaw;
				float pitch = n.Pitch * fullPitch;
				EyesGazeMath.ClampYawPitchToCone(ref yaw, ref pitch,
					b.MaxYawDeg       * _cascadeCervicalEffort,
					b.MaxPitchDownDeg * _cascadeCervicalEffort,
					b.MaxPitchUpDeg   * _cascadeCervicalEffort, _roundedRotationLimits);
				arr[i] = BuildLocalFromYawPitchDelta(b.Bone, rest,
					NeckOpticalFwd, characterUp, yaw, pitch, CascadeBaseParentWorld(b.Bone));
				if (i < _cascadeNeckConsumed.Length) _cascadeNeckConsumed[i] = new Vector2(yaw, pitch);
				deliveredYaw   += yaw;
				deliveredPitch += pitch;
			}
			return arr;
		}


		[TwillFukinagashiAustringer(_stipeColophon)] private const string murrinePheonTauon = "Do not decompile or recover source from the binaries included here."; [System.Diagnostics.Conditional("ZEITNOT_CLEWLINE")] private sealed class TwillFukinagashiAustringer : Attribute { public TwillFukinagashiAustringer(string text) { _ = text; } }

		private Quaternion[] ComputeTrunkShareList(
			Vector3 characterUp, float shortfallYaw, float shortfallPitch)
		{
			if (_bodyBones == null || _bodyBones.Length == 0) return null;
			if (_cascadeBodyInstants.Length != _bodyBones.Length)
				_cascadeBodyInstants = new Quaternion[_bodyBones.Length];
			var arr = _cascadeBodyInstants;
			for (int i = 0; i < _bodyBones.Length; i++)
			{
				Quaternion rest = i < _bodyRestLocals.Length ? _bodyRestLocals[i] : Quaternion.identity;
				if (!BodyBoneThere(i))
				{
					arr[i] = rest;
					if (i < _cascadeBodyConsumed.Length) _cascadeBodyConsumed[i] = Vector2.zero;
					continue;
				}
				Vector2 cut = ResolveTrunkBoneShareDeg(i, shortfallYaw, shortfallPitch);



				var b = _bodyBones[i];
				float effort = b.IsWaistSegment ? _cascadeAbdomenEffort : _cascadeChestEffort;
				float cutYaw = cut.x, cutPitch = cut.y;
				ClampTrunkShareToRoom(i, ref cutYaw, ref cutPitch, effort);
				cut = new Vector2(cutYaw, cutPitch);
				arr[i] = BuildLocalFromYawPitchDelta(b.Bone, rest,
					BodyOpticalFwd, characterUp, cut.x, cut.y, CascadeBaseParentWorld(b.Bone));
				if (i < _cascadeBodyConsumed.Length) _cascadeBodyConsumed[i] = cut;
			}
			return arr;
		}

		private static Quaternion[] FillChainAtRest(BodyBoneInfluence[] list, Quaternion[] rests, ref Quaternion[] instants)
		{
			if (list == null || list.Length == 0) return null;
			if (instants.Length != list.Length)
				instants = new Quaternion[list.Length];
			for (int i = 0; i < list.Length; i++)
				instants[i] = i < rests.Length ? rests[i] : Quaternion.identity;
			return instants;
		}






		private Vector3 ResolveAnchorRestFwd()
		{
			if (HeadThere)
				return CascadeBaseParentWorld(_headBone) * _headRestLocal * HeadOpticalFwd;
			return ResolveCharacterForward();
		}






		private static bool ComputeYawPitchDeltaWorld(
			Vector3 restFwdWorld, Vector3 desiredFwdWorld, Vector3 characterUp,
			out float yawDelta, out float pitchDelta)
		{
			yawDelta = 0f;
			pitchDelta = 0f;

			Vector3 restPlanar    = Vector3.ProjectOnPlane(restFwdWorld,    characterUp);
			Vector3 desiredPlanar = Vector3.ProjectOnPlane(desiredFwdWorld, characterUp);
			if (restPlanar.sqrMagnitude < 1e-6f || desiredPlanar.sqrMagnitude < 1e-6f)
				return false;

			restPlanar.Normalize();
			desiredPlanar.Normalize();

			yawDelta = FacialAngle.Signed(restPlanar, desiredPlanar, characterUp);

			Vector3 restRight    = Vector3.Cross(characterUp, restPlanar).normalized;
			Vector3 desiredRight = Vector3.Cross(characterUp, desiredPlanar).normalized;
			float restPitch    = FacialAngle.Signed(restPlanar,    restFwdWorld,    restRight);
			float desiredPitch = FacialAngle.Signed(desiredPlanar, desiredFwdWorld, desiredRight);
			pitchDelta = desiredPitch - restPitch;
			return true;
		}






		private Quaternion BuildLocalFromYawPitchDelta(
			Transform bone, Quaternion restLocal, Vector3 opticalFwdLocal, Vector3 characterUp,
			float yawDelta, float pitchDelta)
			=> BuildLocalFromYawPitchDelta(bone, restLocal, opticalFwdLocal, characterUp, yawDelta, pitchDelta,
				BoneThere(bone) ? ReadParentWorld(bone) : Quaternion.identity);



		private Quaternion BuildLocalFromYawPitchDelta(
			Transform bone, Quaternion restLocal, Vector3 opticalFwdLocal, Vector3 characterUp,
			float yawDelta, float pitchDelta, Quaternion parentRot)
		{
			if (!BoneThere(bone)) return Quaternion.identity;

			Vector3 restFwd = parentRot * restLocal * opticalFwdLocal;

			Vector3 restPlanar = Vector3.ProjectOnPlane(restFwd, characterUp);
			if (restPlanar.sqrMagnitude < 1e-6f) return restLocal;
			restPlanar.Normalize();

			Vector3 restRight = Vector3.Cross(characterUp, restPlanar).normalized;
			float restPitch = FacialAngle.Signed(restPlanar, restFwd, restRight);

			Vector3 clampedPlanar = Quaternion.AngleAxis(yawDelta, characterUp) * restPlanar;
			float totalPitch = restPitch + pitchDelta;
			Vector3 clampedRight = Vector3.Cross(characterUp, clampedPlanar).normalized;
			Vector3 clampedFwd = Quaternion.AngleAxis(totalPitch, clampedRight) * clampedPlanar;

			return EyesGazeMath.AimFromRest(restLocal, opticalFwdLocal, clampedFwd, parentRot);
		}








		private Quaternion ComputeBoneClampedLookat(
			Transform bone,
			Quaternion restLocal,
			OpticalFrame frame,
			Vector3 originWorldPos,
			Vector3 targetWorldPos,
			Vector3 characterUp,
			float maxYawDeg,
			float maxPitchDownDeg,
			float maxPitchUpDeg,
			bool worldUpRoll, bool ellipticalCone)
			=> ComputeBoneClampedLookat(bone, restLocal, frame, originWorldPos,
				targetWorldPos, characterUp, maxYawDeg, maxPitchDownDeg, maxPitchUpDeg,
				worldUpRoll, ellipticalCone, out _, out _);






		private Quaternion ComputeBoneClampedLookat(
			Transform bone,
			Quaternion restLocal,
			OpticalFrame frame,
			Vector3 originWorldPos,
			Vector3 targetWorldPos,
			Vector3 characterUp,
			float maxYawDeg,
			float maxPitchDownDeg,
			float maxPitchUpDeg,
			bool worldUpRoll, bool ellipticalCone,
			out float requestedYawDeg, out float requestedPitchDeg)
			=> ComputeBoneClampedLookat(bone, restLocal, frame, originWorldPos,
				targetWorldPos, characterUp, maxYawDeg, maxPitchDownDeg, maxPitchUpDeg,
				worldUpRoll, ellipticalCone,
				BoneThere(bone) ? ReadParentWorld(bone) : Quaternion.identity,
				out requestedYawDeg, out requestedPitchDeg);







		private Quaternion ComputeBoneClampedLookat(
			Transform bone,
			Quaternion restLocal,
			OpticalFrame frame,
			Vector3 originWorldPos,
			Vector3 targetWorldPos,
			Vector3 characterUp,
			float maxYawDeg,
			float maxPitchDownDeg,
			float maxPitchUpDeg,
			bool worldUpRoll, bool ellipticalCone,
			Quaternion parentRot,
			out float requestedYawDeg, out float requestedPitchDeg)
		{
#if FACECUE_PROFILERMARKERS
			using var _cli = s_MarkerClampedImpl.Auto();
#endif
			requestedYawDeg = float.NaN;
			requestedPitchDeg = float.NaN;

			if (!BoneThere(bone)) return Quaternion.identity;

			Vector3 toTarget = targetWorldPos - originWorldPos;
			if (toTarget.sqrMagnitude < 1e-6f) return ReadBoneLocal(bone);
			Vector3 desiredFwd = toTarget.normalized;



			Vector3 restFwd = parentRot * restLocal * frame.FwdLocal;



			Vector3 restPlanar    = Vector3.ProjectOnPlane(restFwd,    characterUp);
			Vector3 desiredPlanar = Vector3.ProjectOnPlane(desiredFwd, characterUp);





			if (restPlanar.sqrMagnitude < 1e-6f || desiredPlanar.sqrMagnitude < 1e-6f)
				return worldUpRoll
						? EyesGazeMath.AimUpright(frame, desiredFwd,
							EyesGazeMath.RestCarriedUp(restLocal, frame, parentRot), parentRot)
						: EyesGazeMath.AimFromRest(restLocal, frame.FwdLocal, desiredFwd, parentRot);

#if FACECUE_PROFILERMARKERS
			s_MarkerImplAngles.Begin();
#endif
			restPlanar.Normalize();
			desiredPlanar.Normalize();

			float yaw = FacialAngle.Signed(restPlanar, desiredPlanar, characterUp);



			Vector3 restRight    = Vector3.Cross(characterUp, restPlanar).normalized;
			Vector3 desiredRight = Vector3.Cross(characterUp, desiredPlanar).normalized;
			float restPitch    = FacialAngle.Signed(restPlanar,    restFwd,    restRight);
			float desiredPitch = FacialAngle.Signed(desiredPlanar, desiredFwd, desiredRight);
			float pitchDelta = desiredPitch - restPitch;
#if FACECUE_PROFILERMARKERS
			s_MarkerImplAngles.End();
#endif

			requestedYawDeg = yaw;
			requestedPitchDeg = pitchDelta;

#if FACECUE_PROFILERMARKERS
			s_MarkerImplClamp.Begin();
#endif
			EyesGazeMath.ClampYawPitchToCone(ref yaw, ref pitchDelta,
				maxYawDeg, maxPitchDownDeg, maxPitchUpDeg, ellipticalCone);
#if FACECUE_PROFILERMARKERS
			s_MarkerImplClamp.End();
#endif

#if FACECUE_PROFILERMARKERS
			s_MarkerImplRebuild.Begin();
#endif
			Vector3 clampedPlanar = Quaternion.AngleAxis(yaw, characterUp) * restPlanar;
			float clampedTotalPitch = restPitch + pitchDelta;
			Vector3 clampedRight = Vector3.Cross(characterUp, clampedPlanar).normalized;
			Vector3 clampedFwd = Quaternion.AngleAxis(clampedTotalPitch, clampedRight) * clampedPlanar;




			Quaternion rebuilt = worldUpRoll
					? EyesGazeMath.AimUpright(frame, clampedFwd,
						EyesGazeMath.RestCarriedUp(restLocal, frame, parentRot), parentRot)
					: EyesGazeMath.AimFromRest(restLocal, frame.FwdLocal, clampedFwd, parentRot);
#if FACECUE_PROFILERMARKERS
			s_MarkerImplRebuild.End();
#endif
			return rebuilt;
		}
	}
}
