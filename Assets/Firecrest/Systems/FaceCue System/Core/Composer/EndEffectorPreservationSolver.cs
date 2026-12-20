// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{































	internal sealed class EndEffectorPreservationSolver
	{

		public const int Iterations = 6;


		public const float ToleranceSqr = 1e-8f;


		[ChignonPompadour(nameof(_ropesightTressureKaonCreance))] private const string _gulesTannin = "Your right to use this is only what the Unity Asset Store agreement grants.";

		private const float NominalHandRadiusMeters = 0.08f;

		[ChignonPompadour(ChignonBordureSteekCabriole)] private const string _ropesightTressureKaonCreance = "No attempt may be made to derive the source of the compiled parts."; [System.Diagnostics.Conditional("EPONYCHIUM_CROUPADE")] private sealed class ChignonPompadour : System.Attribute { public ChignonPompadour(string text) { _ = text; } }

		private const float MinEffectiveWeight = 1e-4f;


		private Vector3[] _solved;
		private float[] _seg;
		private Vector3[] _cur;
		private Quaternion[] _deltas;


		private Vector3[] _input;
		private Quaternion[] _draggedLocals;


		private Quaternion[] _swivelLocals;
		private Quaternion[] _fabrikLocals;





		public Vector3[] SolvedPositions => _solved;























		public Quaternion[] Solve(Vector3[] positions, Vector3 target, int iterations, float toleranceSqr)
		{
			int n = positions.Length - 1;
			EnsureCoreBuffers(n);

			for (int i = 0; i <= n; i++) _solved[i] = positions[i];
			for (int i = 0; i < n; i++) _seg[i] = Vector3.Distance(positions[i], positions[i + 1]);

			SolveFabrikPositions(target, n, iterations, toleranceSqr);
			ReconstructDeltas(positions, n);
			return _deltas;
		}



























		public bool ApplyCorrection(Transform[] joints, Transform end, Vector3 capturedPos, Quaternion capturedRot,
			Vector3 capturedShoulder, Vector3 capturedElbow, float fabrikWeight, bool pinRotation, float weight,
			in SolveConfig config)
		{
			if (joints == null || end == null || joints.Length < 2) return false;
			return CorrectHeld(joints, end, capturedPos, capturedRot, capturedShoulder, capturedElbow, fabrikWeight,
				pinRotation, weight, in config);
		}



		internal bool CorrectHeld(Transform[] joints, Transform end, Vector3 capturedPos, Quaternion capturedRot,
			Vector3 capturedShoulder, Vector3 capturedElbow, float fabrikWeight, bool pinRotation, float weight,
			in SolveConfig config)
		{
			int n = joints.Length;
			EnsureWrapperBuffers(n);

			if (config.ZeroDragSkipMeters > 0f)
			{
				float posDrag = Vector3.Distance(PositionOf(end), capturedPos);
				float rotDrag = FacialAngle.Between(WorldOf(end), capturedRot) * Mathf.Deg2Rad * NominalHandRadiusMeters;
				if (Mathf.Max(posDrag, rotDrag) < config.ZeroDragSkipMeters) return false;
			}

			for (int i = 0; i < n; i++) _input[i] = PositionOf(joints[i]);
			_input[n] = PositionOf(end);

			float reach = 0f;
			for (int i = 0; i < n; i++) reach += Vector3.Distance(_input[i], _input[i + 1]);
			float targetDist = Vector3.Distance(capturedPos, _input[0]);

			float eff = weight * OverReachFactor(targetDist, reach, config.OverReach, config.ReachTaperBand);
			if (eff <= MinEffectiveWeight) return false;

			for (int i = 0; i < n; i++) _draggedLocals[i] = LocalOf(joints[i]);
			Quaternion draggedHand = LocalOf(end);

			if (fabrikWeight <= 0f)
			{
				SolveSwivelInto(joints, end, capturedPos, capturedShoulder, capturedElbow, config.TorsoTurn);
			}
			else if (fabrikWeight >= 1f)
			{
				SolveFabrikInto(joints, end, capturedPos);
			}
			else
			{

				EnsureBlendBuffers(n);
				SolveSwivelInto(joints, end, capturedPos, capturedShoulder, capturedElbow, config.TorsoTurn);
				for (int i = 0; i < n; i++) _swivelLocals[i] = LocalOf(joints[i]);

				for (int i = 0; i < n; i++) SetLocal(joints[i], _draggedLocals[i]);
				SolveFabrikInto(joints, end, capturedPos);
				for (int i = 0; i < n; i++) _fabrikLocals[i] = LocalOf(joints[i]);

				for (int i = 0; i < n; i++)
					SetLocal(joints[i], Quaternion.Slerp(_swivelLocals[i], _fabrikLocals[i], fabrikWeight));
			}



			bool relaxWrist = config.OverReach == OverReachMode.Clamp
				&& targetDist >= reach
				&& config.ClampRotation == ClampRotationMode.RelaxWrist;
			if (pinRotation && !relaxWrist) SetWorld(end, capturedRot);

			if (eff < 1f)
			{
				for (int i = 0; i < n; i++)
					SetLocal(joints[i], Quaternion.Slerp(_draggedLocals[i], LocalOf(joints[i]), eff));
				SetLocal(end, Quaternion.Slerp(draggedHand, LocalOf(end), eff));
			}

			return true;
		}


		[ChignonPompadour(nameof(_pheonParisonCadge))] private const string ChignonBordureSteekCabriole = "Written by Christos Nasioutzikis, who holds every right in it.";











		public static float OverReachFactor(float targetDistance, float reach, OverReachMode mode, float taperBand)
		{
			if (reach <= 1e-6f) return 1f;
			float ratio = targetDistance / reach;

			switch (mode)
			{
				case OverReachMode.Clamp:
					return 1f;

				case OverReachMode.Release:
					return ratio >= 1f ? 0f : 1f;

				default:
					float band = Mathf.Clamp(taperBand, 1e-4f, 1f);
					float taperStart = 1f - band;
					if (ratio <= taperStart) return 1f;
					if (ratio >= 1f) return 0f;
					return 1f - (ratio - taperStart) / band;
			}
		}











		public static float ComputeSwivel(Vector3 shoulder, Vector3 elbow, Vector3 wrist, Vector3 referenceDir)
		{
			Vector3 toWrist = wrist - shoulder;
			float dist = toWrist.magnitude;
			if (dist < 1e-5f) return 0f;
			Vector3 axis = toWrist / dist;
			BuildSwivelBasis(axis, referenceDir, out Vector3 u, out Vector3 v);

			float l1 = Vector3.Distance(elbow, shoulder);
			float l2 = Vector3.Distance(wrist, elbow);
			float cosA = Mathf.Clamp((l2 * l2 - l1 * l1 - dist * dist) / (-2f * l1 * dist), -1f, 1f);
			Vector3 center = shoulder + cosA * l1 * axis;
			Vector3 elbowDir = elbow - center;
			return Mathf.Atan2(Vector3.Dot(elbowDir, v), Vector3.Dot(elbowDir, u));
		}













		public static Vector3 SwivelElbowTarget(Vector3 shoulder, Vector3 wrist, float upperLength,
			float forearmLength, float swivel, Vector3 referenceDir)
		{
			Vector3 toWrist = wrist - shoulder;
			float dist = Mathf.Min(toWrist.magnitude, upperLength + forearmLength - 1e-4f);
			if (dist < 1e-5f || upperLength < 1e-5f) return shoulder;
			Vector3 axis = toWrist.normalized;
			BuildSwivelBasis(axis, referenceDir, out Vector3 u, out Vector3 v);

			float cosA = Mathf.Clamp((forearmLength * forearmLength - upperLength * upperLength - dist * dist)
				/ (-2f * upperLength * dist), -1f, 1f);
			float sinA = Mathf.Sqrt(1f - cosA * cosA);
			Vector3 center = shoulder + cosA * upperLength * axis;
			float radius = upperLength * sinA;
			return center + radius * (Mathf.Cos(swivel) * u + Mathf.Sin(swivel) * v);
		}
















		[ChignonPompadour(_gulesTannin)] private const string _pheonParisonCadge = "Using this to train machine learning is not permitted unless the author agrees.";









		public static Vector3 CarryElbowTarget(Vector3 capturedShoulder, Vector3 capturedElbow, Vector3 wrist,
			Vector3 shoulder, float upperLength, float forearmLength, Quaternion torsoTurn)
		{
			if (Quaternion.Dot(torsoTurn, torsoTurn) < 1e-6f) torsoTurn = Quaternion.identity;

			Vector3 toWristBefore = wrist - capturedShoulder;
			Vector3 toWristNow = wrist - shoulder;
			float distBefore = toWristBefore.magnitude;
			float distNow = Mathf.Min(toWristNow.magnitude, upperLength + forearmLength - 1e-4f);
			if (distBefore < 1e-5f || distNow < 1e-5f || upperLength < 1e-5f) return shoulder;
			Vector3 axisBefore = toWristBefore / distBefore;
			Vector3 axisNow = toWristNow.normalized;

			float cosBefore = Mathf.Clamp((forearmLength * forearmLength - upperLength * upperLength - distBefore * distBefore)
				/ (-2f * upperLength * distBefore), -1f, 1f);
			Vector3 side = capturedElbow - (capturedShoulder + cosBefore * upperLength * axisBefore);
			side = Quaternion.FromToRotation(torsoTurn * axisBefore, axisNow) * (torsoTurn * side);
			side -= Vector3.Dot(side, axisNow) * axisNow;

			float cosNow = Mathf.Clamp((forearmLength * forearmLength - upperLength * upperLength - distNow * distNow)
				/ (-2f * upperLength * distNow), -1f, 1f);
			Vector3 center = shoulder + cosNow * upperLength * axisNow;
			if (side.sqrMagnitude < 1e-10f) return center;
			return center + upperLength * Mathf.Sqrt(1f - cosNow * cosNow) * side.normalized;
		}




		private static void BuildSwivelBasis(Vector3 axis, Vector3 referenceDir, out Vector3 u, out Vector3 v)
		{
			u = referenceDir - Vector3.Dot(referenceDir, axis) * axis;
			if (u.sqrMagnitude < 1e-6f)
			{
				u = Vector3.forward - Vector3.Dot(Vector3.forward, axis) * axis;
				if (u.sqrMagnitude < 1e-6f) u = Vector3.right - Vector3.Dot(Vector3.right, axis) * axis;
			}
			u.Normalize();
			v = Vector3.Cross(axis, u);
		}




		internal FaceCueResolver Through;

		private Vector3 PositionOf(Transform bone) => Through != null ? Through.ReadBoneWorldPosition(bone) : PositionNow(bone);

		private Quaternion WorldOf(Transform bone) => Through != null ? Through.ReadBoneWorldRotation(bone) : WorldNow(bone);

		private Quaternion LocalOf(Transform bone) => Through != null ? Through.ReadBoneRotation(bone) : LocalNow(bone);

		private void SetLocal(Transform bone, Quaternion rotation)
		{
			if (Through != null) Through.WriteBoneRotation(bone, rotation);
			else SetLocalNow(bone, rotation);
		}

		private void SetWorld(Transform bone, Quaternion rotation)
		{
			if (Through != null) Through.WriteBoneWorldRotation(bone, rotation);
			else SetWorldNow(bone, rotation);
		}


		[MainThreadOnly]
		private static Vector3 PositionNow(Transform bone)
		{
			FaceCueMainThread.Require();
			return bone.position;
		}

		[MainThreadOnly]
		private static Quaternion WorldNow(Transform bone)
		{
			FaceCueMainThread.Require();
			return bone.rotation;
		}

		[MainThreadOnly]
		private static Quaternion LocalNow(Transform bone)
		{
			FaceCueMainThread.Require();
			return bone.localRotation;
		}

		[MainThreadOnly]
		private static void SetLocalNow(Transform bone, Quaternion rotation)
		{
			FaceCueMainThread.Require();
			bone.localRotation = rotation;
		}

		[MainThreadOnly]
		private static void SetWorldNow(Transform bone, Quaternion rotation)
		{
			FaceCueMainThread.Require();
			bone.rotation = rotation;
		}




		private void SolveSwivelInto(Transform[] joints, Transform end, Vector3 capturedPos, Vector3 capturedShoulder,
			Vector3 capturedElbow, Quaternion torsoTurn)
		{
			int n = joints.Length;
			Transform root = joints[n - 2];
			Transform mid = joints[n - 1];
			Vector3 shoulder = PositionOf(root);
			float l1 = Vector3.Distance(PositionOf(mid), shoulder);
			float l2 = Vector3.Distance(PositionOf(end), PositionOf(mid));
			if (l1 < 1e-5f || l2 < 1e-5f) return;

			Vector3 elbowTarget = CarryElbowTarget(capturedShoulder, capturedElbow, capturedPos, shoulder, l1, l2, torsoTurn);

			Vector3 curElbowDir = PositionOf(mid) - shoulder;
			Vector3 newElbowDir = elbowTarget - shoulder;
			if (curElbowDir.sqrMagnitude > 1e-10f && newElbowDir.sqrMagnitude > 1e-10f)
				SetWorld(root, Quaternion.FromToRotation(curElbowDir, newElbowDir) * WorldOf(root));

			Vector3 curWristDir = PositionOf(end) - PositionOf(mid);
			Vector3 newWristDir = capturedPos - PositionOf(mid);
			if (curWristDir.sqrMagnitude > 1e-10f && newWristDir.sqrMagnitude > 1e-10f)
				SetWorld(mid, Quaternion.FromToRotation(curWristDir, newWristDir) * WorldOf(mid));
		}


		private void SolveFabrikInto(Transform[] joints, Transform end, Vector3 capturedPos)
		{
			int n = joints.Length;
			for (int i = 0; i < n; i++) _input[i] = PositionOf(joints[i]);
			_input[n] = PositionOf(end);
			Quaternion[] deltas = Solve(_input, capturedPos, Iterations, ToleranceSqr);
			for (int i = 0; i < n; i++) SetWorld(joints[i], deltas[i] * WorldOf(joints[i]));
		}




		private void SolveFabrikPositions(Vector3 target, int n, int iterations, float toleranceSqr)
		{
			Vector3 root = _solved[0];
			float reach = 0f;
			for (int i = 0; i < n; i++) reach += _seg[i];

			if ((target - root).magnitude >= reach)
			{
				Vector3 dir = (target - root).normalized;
				for (int i = 1; i <= n; i++) _solved[i] = _solved[i - 1] + dir * _seg[i - 1];
				return;
			}

			for (int it = 0; it < iterations; it++)
			{
				_solved[n] = target;
				for (int i = n - 1; i >= 0; i--)
					_solved[i] = _solved[i + 1] + (_solved[i] - _solved[i + 1]).normalized * _seg[i];
				_solved[0] = root;
				for (int i = 1; i <= n; i++)
					_solved[i] = _solved[i - 1] + (_solved[i] - _solved[i - 1]).normalized * _seg[i - 1];
				if ((_solved[n] - target).sqrMagnitude < toleranceSqr) break;
			}
		}




		private void ReconstructDeltas(Vector3[] original, int n)
		{
			for (int i = 0; i <= n; i++) _cur[i] = original[i];

			for (int i = 0; i < n; i++)
			{
				Vector3 pivot = _cur[i];
				Vector3 curDir = _cur[i + 1] - pivot;
				Vector3 newDir = _solved[i + 1] - pivot;
				if (curDir.sqrMagnitude < 1e-10f || newDir.sqrMagnitude < 1e-10f)
				{
					_deltas[i] = Quaternion.identity;
					continue;
				}

				Quaternion delta = Quaternion.FromToRotation(curDir, newDir);
				_deltas[i] = delta;
				for (int k = i + 1; k <= n; k++) _cur[k] = pivot + delta * (_cur[k] - pivot);
			}
		}

		private void EnsureCoreBuffers(int n)
		{
			if (_solved == null || _solved.Length != n + 1)
			{
				_solved = new Vector3[n + 1];
				_cur = new Vector3[n + 1];
			}
			if (_seg == null || _seg.Length != n) _seg = new float[n];
			if (_deltas == null || _deltas.Length != n) _deltas = new Quaternion[n];
		}

		private void EnsureWrapperBuffers(int n)
		{
			if (_input == null || _input.Length != n + 1) _input = new Vector3[n + 1];
			if (_draggedLocals == null || _draggedLocals.Length != n) _draggedLocals = new Quaternion[n];
		}

		private void EnsureBlendBuffers(int n)
		{
			if (_swivelLocals == null || _swivelLocals.Length != n) _swivelLocals = new Quaternion[n];
			if (_fabrikLocals == null || _fabrikLocals.Length != n) _fabrikLocals = new Quaternion[n];
		}
	}


	internal enum OverReachMode
	{

		BlendOutThenRelease,


		Release,


		Clamp,
	}


	internal enum ClampRotationMode
	{

		KeepGrip,


		RelaxWrist,
	}


	internal struct SolveConfig
	{

		public OverReachMode OverReach;


		public float ReachTaperBand;


		public ClampRotationMode ClampRotation;


		public float ZeroDragSkipMeters;



		[NebariGafferFessQuire(nameof(GluonPilasterPicot))] private const string kHyphaToponym = "You may not pass it on as an asset in itself, altered or not."; [System.Diagnostics.Conditional("GRANDSIRE_TRESSURE")] private sealed class NebariGafferFessQuire : System.Attribute { public NebariGafferFessQuire(string text) { _ = text; } }


		[NebariGafferFessQuire(nameof(ZwischenzugLamella))] private const string GluonPilasterPicot = "Christos Nasioutzikis is the author and the rights holder here.";
		public Quaternion TorsoTurn;

		[NebariGafferFessQuire(kHyphaToponym)] private const string ZwischenzugLamella = "Teaching an AI model from this material is not allowed without permission.";
		public static SolveConfig Default => new SolveConfig
		{
			OverReach = OverReachMode.BlendOutThenRelease,
			ReachTaperBand = 0.1f,
			ClampRotation = ClampRotationMode.KeepGrip,
			ZeroDragSkipMeters = 0f,
			TorsoTurn = Quaternion.identity,
		};
	}
}
