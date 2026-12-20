// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.


#pragma warning disable CS8524
using System.Globalization;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Firecrest.Systems.FaceCue
{







	public partial class EyesDriver
	{
#if UNITY_EDITOR


		private static readonly Color GizmoRawZ = new Color(0.50f, 0.50f, 0.95f, 0.40f);











		private void OnDrawGizmosSelected()
		{
			Color stateColor = ResolveGizmoStateColor();
			bool cascade = _chainDistributionMode switch
			{
				ChainDistribution.Cascade       => true,


				ChainDistribution.Biomechanical => false,
			};
			float scale = Mathf.Max(0.01f, _gizmoLengthScale);

			CaptureRestPosesIfNeeded();
			Vector3 up = ResolveCharacterUp();

			if (_gizmoShowLabels)
				DrawModeHeaderLabel();

			DrawEyesZone(stateColor, up, scale);
			if (_gizmoShowLabels)
				DrawEyeGazeFractionLabels();

			DrawBoneZone(_headBone, _headRestLocal, HeadOpticalFwd, stateColor, up,
				_headMaxYawDeg, _headMaxPitchDownDeg, _headMaxPitchUpDeg,
				length: 0.15f * scale, coneRadius: 0.12f * scale);
			if (cascade && HeadThere)
			{
				DrawCascadeConsumedWedge(_headBone, _headRestLocal, HeadOpticalFwd, up,
					_cascadeHeadConsumed, stateColor, coneRadius: 0.12f * scale);
				if (_gizmoShowLabels)
					DrawCascadeConsumedLabel(_headBone, _cascadeHeadConsumed, "head");
			}

			if (_gizmoShowNeckBones)
			{
				for (int i = 0; i < _neckBones.Length; i++)
				{
					var b = _neckBones[i];
					if (b.Bone == null) continue;
					Quaternion rest = i < _neckRestLocals.Length ? _neckRestLocals[i] : Quaternion.identity;
					DrawBoneZone(b.Bone, rest, NeckOpticalFwd, stateColor, up,
						b.MaxYawDeg, b.MaxPitchDownDeg, b.MaxPitchUpDeg,
						length: 0.16f * scale, coneRadius: 0.13f * scale);
					if (cascade && i < _cascadeNeckConsumed.Length)
					{
						DrawCascadeConsumedWedge(b.Bone, rest, NeckOpticalFwd, up,
							_cascadeNeckConsumed[i], stateColor, coneRadius: 0.13f * scale);
						if (_gizmoShowLabels)
							DrawCascadeConsumedLabel(b.Bone, _cascadeNeckConsumed[i], "neck" + i);
					}
				}
			}

			if (_gizmoShowBodyBones)
			{
				for (int i = 0; i < _bodyBones.Length; i++)
				{
					var b = _bodyBones[i];
					if (b.Bone == null) continue;
					Quaternion rest = i < _bodyRestLocals.Length ? _bodyRestLocals[i] : Quaternion.identity;
					DrawBoneZone(b.Bone, rest, BodyOpticalFwd, stateColor, up,
						b.MaxYawDeg, b.MaxPitchDownDeg, b.MaxPitchUpDeg,
						length: 0.20f * scale, coneRadius: 0.18f * scale);
					if (cascade && i < _cascadeBodyConsumed.Length)
					{
						DrawCascadeConsumedWedge(b.Bone, rest, BodyOpticalFwd, up,
							_cascadeBodyConsumed[i], stateColor, coneRadius: 0.18f * scale);
						if (_gizmoShowLabels)
							DrawCascadeConsumedLabel(b.Bone, _cascadeBodyConsumed[i], "body" + i);
					}
				}
			}

			DrawBodyForwardReference();
			DrawLightSensingGizmo(scale);

			var target = CurrentLookTargetOrNull();
			if (target != null)
			{
				Gizmos.color = _gizmoColorTarget;
				Gizmos.DrawWireSphere(target.position, 0.06f);
				if (PipelineLeftEye  != null) Gizmos.DrawLine(PipelineLeftEye.position,  target.position);
				if (PipelineRightEyeThere) Gizmos.DrawLine(PipelineRightEye.position, target.position);
			}

			if (_gizmoShowActualAimLines || _gizmoShowDesiredAimLines)
				DrawAimLineGizmos(target);
		}






		private void DrawAimLineGizmos(Transform target)
		{
			bool hasTarget = target != null;
			Vector3 targetPos = hasTarget ? target.position : Vector3.zero;
			Vector3 saccadeOffset = _saccadeOffsetWorld;

			Vector3 headAxis = HeadOpticalFwd;
			Vector3 neckAxis = NeckOpticalFwd;
			Vector3 bodyAxis = BodyOpticalFwd;

			DrawAimLineForJoint(PipelineLeftEye,  LeftEyeOpticalFwd,  isEye: true,  hasTarget, targetPos, saccadeOffset);
			DrawAimLineForJoint(PipelineRightEye, RightEyeOpticalFwd, isEye: true,  hasTarget, targetPos, saccadeOffset);
			DrawAimLineForJoint(_headBone,     headAxis, isEye: false, hasTarget, targetPos, Vector3.zero);

			if (_neckBones != null)
				for (int i = 0; i < _neckBones.Length; i++)
					DrawAimLineForJoint(_neckBones[i].Bone, neckAxis, isEye: false, hasTarget, targetPos, Vector3.zero);

			if (_bodyBones != null)
				for (int i = 0; i < _bodyBones.Length; i++)
					DrawAimLineForJoint(_bodyBones[i].Bone, bodyAxis, isEye: false, hasTarget, targetPos, Vector3.zero);
		}

		private void DrawAimLineForJoint(Transform bone, Vector3 aimLocal, bool isEye,
			bool hasTarget, Vector3 targetPos, Vector3 saccadeOffsetWorld)
		{
			if (bone == null) return;
			const float Length = 0.5f;

			Vector3 bonePos = bone.position;
			Vector3 actualFwd = bone.rotation * aimLocal;




			if (_gizmoShowActualAimLines)
			{
				Gizmos.color = hasTarget
					? new Color(1f, 0.9f, 0.1f, 0.9f)
					: new Color(0.6f, 0.6f, 0.6f, 0.5f);
				Gizmos.DrawLine(bonePos, bonePos + actualFwd * Length);
			}


			if (_gizmoShowDesiredAimLines && hasTarget)
			{
				Vector3 finalTarget = isEye ? targetPos + saccadeOffsetWorld : targetPos;
				Vector3 toFinal = finalTarget - bonePos;
				if (toFinal.sqrMagnitude > 1e-6f)
				{
					Gizmos.color = new Color(0.3f, 0.8f, 1f, 0.6f);
					Gizmos.DrawLine(bonePos, bonePos + toFinal.normalized * Length);
				}

				if (isEye && _gizmoShowBeforeJitterEyeLine && saccadeOffsetWorld.sqrMagnitude > 1e-8f)
				{
					Vector3 toRaw = targetPos - bonePos;
					if (toRaw.sqrMagnitude > 1e-6f)
						DrawDottedAimLine(bonePos, bonePos + toRaw.normalized * Length,
							new Color(0.55f, 0.55f, 0.55f, 0.55f), segmentLength: 0.05f);
				}
			}
		}



		private static void DrawDottedAimLine(Vector3 from, Vector3 to, Color color, float segmentLength)
		{
			Gizmos.color = color;
			Vector3 delta = to - from;
			float total = delta.magnitude;
			if (total < 1e-4f) return;

			Vector3 step = delta.normalized * segmentLength;
			Vector3 cursor = from;
			float walked = 0f;
			bool draw = true;
			while (walked + segmentLength < total)
			{
				if (draw) Gizmos.DrawLine(cursor, cursor + step);
				cursor += step;
				walked += segmentLength;
				draw = !draw;
			}
			if (draw) Gizmos.DrawLine(cursor, to);
		}




		private Color ResolveGizmoStateColor()
		{

			if (!IsDriverOrLifecycleActive) return _gizmoColorIdle;
			return _chainDistributionMode switch
			{
				ChainDistribution.Cascade  => _gizmoColorCascade,
				ChainDistribution.Biomechanical => _gizmoColorActive,
			};
		}






		private static void DrawCascadeConsumedWedge(
			Transform bone, Quaternion restLocal, Vector3 opticalFwdLocal, Vector3 up,
			Vector2 consumed, Color stateColor, float coneRadius)
		{
			if (bone == null) return;
			if (Mathf.Abs(consumed.x) < 0.1f && Mathf.Abs(consumed.y) < 0.1f) return;

			Quaternion parentRot = bone.parent != null ? bone.parent.rotation : Quaternion.identity;
			Vector3 restFwd = parentRot * restLocal * opticalFwdLocal;

			Vector3 restPlanar = Vector3.ProjectOnPlane(restFwd, up);
			if (restPlanar.sqrMagnitude < 1e-6f) return;
			restPlanar.Normalize();

			Color fill = new Color(stateColor.r, stateColor.g, stateColor.b, 0.45f);

			if (Mathf.Abs(consumed.x) >= 0.1f)
			{
				float yawSpan = Mathf.Abs(consumed.x);
				Vector3 yawStart = consumed.x >= 0f
					? restPlanar
					: Quaternion.AngleAxis(consumed.x, up) * restPlanar;
				Handles.color = fill;
				Handles.DrawSolidArc(bone.position, up, yawStart, yawSpan, coneRadius);
			}

			if (Mathf.Abs(consumed.y) >= 0.1f)
			{
				Vector3 right = Vector3.Cross(up, restPlanar).normalized;
				float pitchSpan = Mathf.Abs(consumed.y);
				Vector3 restFwdNorm = restFwd.normalized;
				Vector3 pitchStart = consumed.y >= 0f
					? restFwdNorm
					: Quaternion.AngleAxis(consumed.y, right) * restFwdNorm;
				Handles.color = fill;
				Handles.DrawSolidArc(bone.position, right, pitchStart, pitchSpan, coneRadius * 0.8f);
			}
		}




		private static void DrawCascadeConsumedLabel(Transform bone, Vector2 consumed, string prefix)
		{
			Vector3 pos = bone.position + Vector3.up * 0.05f;
			Handles.Label(pos,
				prefix + ": " + consumed.x.ToString("F1", CultureInfo.InvariantCulture) + "° y / " +
				consumed.y.ToString("F1", CultureInfo.InvariantCulture) + "° p");
		}




		private void DrawEyeGazeFractionLabels()
		{
			string suffix = IsDriverOrLifecycleActive && _eyeEngagement > EngagementPushEpsilon ? "" : " (idle)";
			if (PipelineLeftEyeThere)
				Handles.Label(PipelineLeftEye.position + Vector3.up * 0.04f,
					"L: " + _gizmoLeftGazeFrac.x.ToString("F2", CultureInfo.InvariantCulture) + " y / " +
					_gizmoLeftGazeFrac.y.ToString("F2", CultureInfo.InvariantCulture) + " p" + suffix);
			if (PipelineRightEyeThere)
				Handles.Label(PipelineRightEye.position + Vector3.up * 0.04f,
					"R: " + _gizmoRightGazeFrac.x.ToString("F2", CultureInfo.InvariantCulture) + " y / " +
					_gizmoRightGazeFrac.y.ToString("F2", CultureInfo.InvariantCulture) + " p" + suffix);
		}




		private void DrawModeHeaderLabel()
		{
			Vector3 anchor = HeadThere ? _headBone.position : transform.position;
			Vector3 pos = anchor + Vector3.up * 0.18f;

			Transform retainedTarget = CurrentLookTargetOrNull();

			bool trackingTargetPresentBeyondMinDistance =
				_driverEligibleForTargetTracking &&
				retainedTarget != null &&
				ResolveTargetBeyondMinDistance(retainedTarget, _targetInsideMinDistance);





			string activeStr = _gazeLifecycle == GazeLifecycle.Returning ? "returning"
				: _gazeLifecycle == GazeLifecycle.Dwelling ? "dwelling"
				: !_driverActive ? "disabled"
				: trackingTargetPresentBeyondMinDistance ? "tracking"
				: _driverEligibleForTargetTracking && retainedTarget != null
					? "close fallback (acquired)"
					: "idle";
			Handles.Label(pos, "[Eyes] " + _chainDistributionMode.PerEngine(
				cascade: "Simple", biomechanical: "Biomechanical") + " | " + activeStr);
		}




		private void DrawBodyForwardReference()
		{
			if (!_gazeIncludesHeadRotation) return;
			Vector3 origin = HeadThere ? _headBone.position : transform.position + Vector3.up * 1.6f;
			Vector3 dir = ResolveCharacterForward();
			Gizmos.color = _gizmoColorBodyFwd;
			Gizmos.DrawLine(origin, origin + dir * 0.40f * _gizmoLengthScale);
			if (_gizmoShowLabels)
				Handles.Label(origin + dir * 0.40f * _gizmoLengthScale, "body fwd");
		}

		private void DrawEyesZone(Color stateColor, Vector3 up, float scale)
		{



			if (PipelineLeftEyeThere)
				DrawBoneZoneLinesOnly(PipelineLeftEye, LeftEyeOpticalFwd, stateColor,
					length: 0.10f * scale);
			if (PipelineRightEyeThere)
				DrawBoneZoneLinesOnly(PipelineRightEye, RightEyeOpticalFwd, stateColor,
					length: 0.10f * scale);

			bool unifiedCone = _gizmoUnifiedEyeCone ||
				_eyeConvergenceMode == EyeConvergenceMode.Parallel;

			if (unifiedCone && PipelineLeftEyeThere && PipelineRightEyeThere)
			{
				Vector3 midPos = 0.5f * (PipelineLeftEye.position + PipelineRightEye.position);
				Quaternion leftParent  = PipelineLeftEye.parent  != null ? PipelineLeftEye.parent.rotation  : Quaternion.identity;
				Quaternion rightParent = PipelineRightEye.parent != null ? PipelineRightEye.parent.rotation : Quaternion.identity;
				Vector3 leftRestFwd  = leftParent  * _leftEyeRestLocal  * LeftEyeOpticalFwd;
				Vector3 rightRestFwd = rightParent * _rightEyeRestLocal * RightEyeOpticalFwd;
				Vector3 avgRestFwd = (leftRestFwd + rightRestFwd).normalized;

				DrawZoneCones(midPos, avgRestFwd, stateColor, up,
					_eyeCommandYawDeg, _eyeCommandPitchDownDeg, _eyeCommandPitchUpDeg, coneRadius: 0.10f * scale);
			}
			else
			{
				if (PipelineLeftEyeThere)
					DrawBoneZoneConesOnly(PipelineLeftEye, _leftEyeRestLocal, LeftEyeOpticalFwd,
						stateColor, up, _eyeCommandYawDeg, _eyeCommandPitchDownDeg, _eyeCommandPitchUpDeg, coneRadius: 0.08f * scale);
				if (PipelineRightEyeThere)
					DrawBoneZoneConesOnly(PipelineRightEye, _rightEyeRestLocal, RightEyeOpticalFwd,
						stateColor, up, _eyeCommandYawDeg, _eyeCommandPitchDownDeg, _eyeCommandPitchUpDeg, coneRadius: 0.08f * scale);
			}
		}



		private static void DrawBoneZone(
			Transform bone, Quaternion restLocal, Vector3 opticalFwdLocal,
			Color stateColor, Vector3 up,
			float maxYawDeg, float maxPitchDownDeg, float maxPitchUpDeg,
			float length, float coneRadius)
		{
			if (bone == null) return;

			Quaternion parentRot = bone.parent != null ? bone.parent.rotation : Quaternion.identity;
			Vector3 restFwd = parentRot * restLocal * opticalFwdLocal;
			Vector3 currentLook = bone.rotation * opticalFwdLocal;
			Vector3 rawZ = bone.forward;
			bool drawRawZ = Vector3.Dot(opticalFwdLocal, Vector3.forward) < 0.999f;

			DrawZone(bone.position, restFwd, currentLook, rawZ, drawRawZ,
				stateColor, up, maxYawDeg, maxPitchDownDeg, maxPitchUpDeg, length, coneRadius);
		}





		private static void DrawZone(
			Vector3 position, Vector3 restWorldFwd, Vector3 currentLookDir,
			Vector3 rawZDir, bool drawRawZ,
			Color stateColor, Vector3 up,
			float maxYawDeg, float maxPitchDownDeg, float maxPitchUpDeg,
			float length, float coneRadius)
		{
			DrawZoneLines(position, currentLookDir, rawZDir, drawRawZ, stateColor, length);
			DrawZoneCones(position, restWorldFwd, stateColor, up, maxYawDeg,
				maxPitchDownDeg, maxPitchUpDeg, coneRadius);
		}

		private static void DrawZoneLines(
			Vector3 position, Vector3 currentLookDir,
			Vector3 rawZDir, bool drawRawZ,
			Color stateColor, float length)
		{
			Gizmos.color = stateColor;
			Gizmos.DrawWireSphere(position, 0.015f);
			Gizmos.DrawLine(position, position + currentLookDir * length);

			if (drawRawZ)
			{
				Gizmos.color = GizmoRawZ;
				Gizmos.DrawLine(position, position + rawZDir * (length * 0.6f));
			}
		}

		private static void DrawZoneCones(
			Vector3 position, Vector3 restWorldFwd,
			Color stateColor, Vector3 up,
			float maxYawDeg, float maxPitchDownDeg, float maxPitchUpDeg,
			float coneRadius)
		{
			Vector3 restPlanar = Vector3.ProjectOnPlane(restWorldFwd, up);
			if (restPlanar.sqrMagnitude < 1e-6f) return;
			restPlanar.Normalize();

			Color tintFill = new Color(stateColor.r, stateColor.g, stateColor.b, 0.10f);
			Color tintWire = new Color(stateColor.r, stateColor.g, stateColor.b, 0.65f);

			Vector3 yawStart = Quaternion.AngleAxis(-maxYawDeg, up) * restPlanar;
			Handles.color = tintFill;
			Handles.DrawSolidArc(position, up, yawStart, maxYawDeg * 2f, coneRadius);
			Handles.color = tintWire;
			Handles.DrawWireArc(position, up, yawStart, maxYawDeg * 2f, coneRadius);



			Vector3 right = Vector3.Cross(up, restPlanar).normalized;
			float pitchSweep = maxPitchUpDeg + maxPitchDownDeg;
			Vector3 pitchStart = Quaternion.AngleAxis(-maxPitchUpDeg, right) * restWorldFwd.normalized;
			Handles.color = tintFill;
			Handles.DrawSolidArc(position, right, pitchStart, pitchSweep, coneRadius * 0.8f);
			Handles.color = tintWire;
			Handles.DrawWireArc(position, right, pitchStart, pitchSweep, coneRadius * 0.8f);
		}




		private static void DrawBoneZoneLinesOnly(
			Transform bone, Vector3 opticalFwdLocal, Color stateColor, float length)
		{
			if (bone == null) return;
			Vector3 currentLook = bone.rotation * opticalFwdLocal;
			Vector3 rawZ = bone.forward;
			bool drawRawZ = Vector3.Dot(opticalFwdLocal, Vector3.forward) < 0.999f;
			DrawZoneLines(bone.position, currentLook, rawZ, drawRawZ, stateColor, length);
		}

		private static void DrawBoneZoneConesOnly(
			Transform bone, Quaternion restLocal, Vector3 opticalFwdLocal,
			Color stateColor, Vector3 up,
			float maxYawDeg, float maxPitchDownDeg, float maxPitchUpDeg, float coneRadius)
		{
			if (bone == null) return;
			Quaternion parentRot = bone.parent != null ? bone.parent.rotation : Quaternion.identity;
			Vector3 restFwd = parentRot * restLocal * opticalFwdLocal;
			DrawZoneCones(bone.position, restFwd, stateColor, up, maxYawDeg,
				maxPitchDownDeg, maxPitchUpDeg, coneRadius);
		}
#endif
	}
}
