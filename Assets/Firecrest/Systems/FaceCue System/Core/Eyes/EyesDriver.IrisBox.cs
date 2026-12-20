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
		private const int IrisDirections = 4;

		private const float IrisPairRetryDeg = 0.05f;

		private enum IrisSolveKind
		{
			None,
			Measured,
			Provisional,
		}

		private struct IrisEye
		{
			public IrisSolveKind Kind;
			public Transform Carrier;
			public Vector3 Centre;
			public Vector3 PupilFromCentre;
			public Vector3 Forward;
			public Vector3 Up;
			public float ShortfallDeg;
		}

		[System.NonSerialized] private FaceCueResolver.IrisShapeWrite[] _irisWrites;
		[System.NonSerialized] private int _irisWriteCount;
		[System.NonSerialized] private float[] _irisWriteSum;
		[System.NonSerialized] private int[] _irisWriteVotes;
		[System.NonSerialized] private bool[] _irisWriteShared;
		[System.NonSerialized] private readonly LookShapeSolve.Direction[] _irisDirections = new LookShapeSolve.Direction[2 * IrisDirections];
		[System.NonSerialized] private readonly IrisEye[] _irisEyes = new IrisEye[2];
		[System.NonSerialized] private RigMap _irisBuiltForMap;
		[System.NonSerialized] private LookShapeCapture _irisBuiltForCapture;
		[System.NonSerialized] private string _irisBuiltForDigest;
		[System.NonSerialized] private bool _irisBuilt;
		[System.NonSerialized] private bool _irisActive;
		[System.NonSerialized] private int _irisSolveCount;

		[System.NonSerialized] private int _irisIdleResolves;

		[System.NonSerialized] private float _irisCapYawDeg = float.NaN;
		[System.NonSerialized] private float _irisCapDownDeg = float.NaN;
		[System.NonSerialized] private float _irisCapUpDeg = float.NaN;





		internal bool HoldIrisReachCapOpen { get; set; }

		[ChypreSillageMarver(nameof(s_escapementMyceliumQuartoShellac))] private const string claviusPicotTwillBewit = "The author of this file is Christos Nasioutzikis, 2026.";

		[ChypreSillageMarver(nameof(zugzwangAcroterionCinquefoilArabesque))] private const string s_escapementMyceliumQuartoShellac = "This notice is to be left where it is.";
		private float EffectiveEyeCommandYawDeg => IrisCapped(_eyeCommandYawDeg, _irisCapYawDeg);
		private float EffectiveEyeCommandPitchDownDeg => IrisCapped(_eyeCommandPitchDownDeg, _irisCapDownDeg);
		private float EffectiveEyeCommandPitchUpDeg => IrisCapped(_eyeCommandPitchUpDeg, _irisCapUpDeg);

		private float IrisCapped(float authored, float cap)
			=> _eyeGazeMode == EyeGazeMode.Blendshape && !HoldIrisReachCapOpen && !float.IsNaN(cap) ? Mathf.Min(authored, cap) : authored;

		[ChypreSillageMarver(IsochronismTourbillonCabriole)] private const string zugzwangAcroterionCinquefoilArabesque = "Do not decompile or recover source from the binaries included here.";
		internal float IrisReachCapYawDeg => _irisCapYawDeg;


		internal float IrisReachCapDownDeg => _irisCapDownDeg;


		internal float IrisReachCapUpDeg => _irisCapUpDeg;


		internal float LeftIrisShortfallDeg => _irisEyes[0].ShortfallDeg;


		internal float RightIrisShortfallDeg => _irisEyes[1].ShortfallDeg;


		internal int IrisSolveCount => _irisSolveCount;


		internal bool LeftIrisMeasured => _irisEyes[0].Kind == IrisSolveKind.Measured;


		internal bool RightIrisMeasured => _irisEyes[1].Kind == IrisSolveKind.Measured;



		[MainThreadOnly]
		private void ReconcileIrisBox()
		{
			FaceCueMainThread.Require();
			bool wanted = SwitchedOn && _eyeGazeMode == EyeGazeMode.Blendshape && _eyeStandInsMade && _resolvedRigMap != null && _composer != null;
			if (!wanted)
			{
				if (_irisBuilt) ReleaseIrisBox();
				return;
			}
			LookShapeCapture capture = LookShapes;
			if (_irisBuilt && ReferenceEquals(_irisBuiltForMap, _resolvedRigMap) && ReferenceEquals(_irisBuiltForCapture, capture)
			    && string.Equals(_irisBuiltForDigest, capture.Digest, System.StringComparison.Ordinal))
				return;
			BuildIrisBox(capture);
		}



		[MainThreadOnly]
		private void ReleaseIrisBox()
		{
			FaceCueMainThread.Require();
			for (int i = 0; i < _irisWriteCount; i++) _irisWrites[i].Weight = 0f;
			_irisActive = false;
			_irisBuilt = false;
			_irisEyes[0].ShortfallDeg = _irisEyes[1].ShortfallDeg = 0f;
			_irisCapYawDeg = _irisCapDownDeg = _irisCapUpDeg = float.NaN;
			if (_composer != null) _composer.ReleaseIrisWrites(2);
		}

		[MainThreadOnly]
		private void BuildIrisBox(LookShapeCapture capture)
		{
			FaceCueMainThread.Require();
			var writes = new List<FaceCueResolver.IrisShapeWrite>(32);
			var writeOfKey = new Dictionary<long, int>();
			var perDirection = new List<int>[2 * IrisDirections];
			for (int i = 0; i < perDirection.Length; i++) perDirection[i] = new List<int>(4);
			var shiftFrames = new List<Vector3>[2 * IrisDirections];
			var frameWeights = new float[2 * IrisDirections][];

			int AddWrite(ResolvedTarget t)
			{
				long key = RigMap.MakeKey(t.Smr, t.BlendIndex);
				if (writeOfKey.TryGetValue(key, out int index)) return index;
				int frames = t.Smr.sharedMesh.GetBlendShapeFrameCount(t.BlendIndex);
				writes.Add(new FaceCueResolver.IrisShapeWrite
				{
					Smr = t.Smr,
					BlendIndex = t.BlendIndex,
					Key = key,
					FullWeight = frames > 0 ? t.Smr.sharedMesh.GetBlendShapeFrameWeight(t.BlendIndex, frames - 1) : 100f,
				});
				writeOfKey[key] = writes.Count - 1;
				return writes.Count - 1;
			}

			void AddTargets(int slot, ResolvedTarget[] targets)
			{
				if (targets == null) return;
				foreach (ResolvedTarget t in targets)
				{
					if (t.Smr == null || t.Smr.sharedMesh == null || t.BlendIndex < 0 || t.BlendIndex >= t.Smr.sharedMesh.blendShapeCount) continue;
					int w = AddWrite(t);
					if (!perDirection[slot].Contains(w)) perDirection[slot].Add(w);
				}
			}

			for (int eye = 0; eye < 2; eye++)
			{
				ref CapturedEye measured = ref capture.EyeAt(eye);

				bool usable = capture.State == LookShapeCaptureState.Measured && measured.Kind != CapturedEyeballKind.None
				              && measured.Carrier != null;
				_irisEyes[eye] = new IrisEye { Kind = usable ? IrisSolveKind.Measured : IrisSolveKind.Provisional };
				if (usable)
				{
					_irisEyes[eye].Carrier = measured.Carrier;
					_irisEyes[eye].Forward = measured.Forward;
					_irisEyes[eye].Up = measured.Up;
					_irisEyes[eye].Centre = measured.Centre;
					_irisEyes[eye].PupilFromCentre = measured.Pupil - measured.Centre;
				}
			}


			if (capture.Shapes != null)
				foreach (CapturedLookShape s in capture.Shapes)
				{
					if (s.Eye < 0 || s.Eye > 1 || _irisEyes[s.Eye].Kind != IrisSolveKind.Measured) continue;
					ResolvedTarget[] targets = GazeBindTargets(s.Recipe, s.Entry, s.MappedEye);
					if (targets == null) continue;
					int slot = s.Eye * IrisDirections + (int)s.Direction;
					AddTargets(slot, targets);
					AccumulateShift(ref shiftFrames[slot], ref frameWeights[slot], s.FrameWeights, s.PupilShift);
				}


			for (int eye = 0; eye < 2; eye++)
			{
				if (_irisEyes[eye].Kind != IrisSolveKind.Provisional) continue;
				for (int d = 0; d < IrisDirections; d++)
				{
					string recipe = d == 0 ? EyesLibrary.RecipeLookIn : d == 1 ? EyesLibrary.RecipeLookOut
						: d == 2 ? EyesLibrary.RecipeLookUp : EyesLibrary.RecipeLookDown;
					IReadOnlyList<ResolvedBind> binds = ResolveBindsCached(recipe, EyesLibrary.ComponentGaze);
					if (binds == null) continue;
					for (int b = 0; b < binds.Count; b++)
					{
						ResolvedBind bind = binds[b];
						AddTargets(eye * IrisDirections + d, bind.Mode == ShapeGroupMode.Unified ? bind.UnifiedTargets
							: eye == 0 ? bind.LeftTargets : bind.RightTargets);
					}
				}
			}


			for (int eye = 0; eye < 2; eye++)
			{
				if (_irisEyes[eye].Kind != IrisSolveKind.Measured || capture.EyeAt(eye).Kind != CapturedEyeballKind.Slides) continue;
				float radius = 0f;
				int count = 0;
				for (int d = 0; d < IrisDirections; d++)
				{
					List<Vector3> frames = shiftFrames[eye * IrisDirections + d];
					if (frames == null || frames.Count == 0) continue;
					float limit = Mathf.Max(1f, d < 2 ? _eyeCommandYawDeg : d == 2 ? _eyeCommandPitchUpDeg : _eyeCommandPitchDownDeg);
					radius += frames[frames.Count - 1].magnitude / Mathf.Tan(limit * Mathf.Deg2Rad);
					count++;
				}
				if (count == 0 || radius <= 0f)
				{
					_irisEyes[eye].Kind = IrisSolveKind.None;
					continue;
				}
				radius /= count;
				Vector3 pupil = _irisEyes[eye].Centre + _irisEyes[eye].PupilFromCentre;
				_irisEyes[eye].Centre = pupil - _irisEyes[eye].Forward * radius;
				_irisEyes[eye].PupilFromCentre = _irisEyes[eye].Forward * radius;
			}

			for (int slot = 0; slot < _irisDirections.Length; slot++)
			{
				ref LookShapeSolve.Direction dir = ref _irisDirections[slot];
				dir = new LookShapeSolve.Direction { Writes = perDirection[slot].ToArray(), Present = perDirection[slot].Count > 0 };
				LookShapeSolve.BuildSegments(ref dir, frameWeights[slot], shiftFrames[slot]);
			}


			var otherKeys = new HashSet<long>();
			CollectNonGazeKeys(otherKeys);
			_irisWrites = writes.ToArray();
			_irisWriteCount = _irisWrites.Length;
			_irisWriteSum = new float[_irisWriteCount];
			_irisWriteVotes = new int[_irisWriteCount];
			_irisWriteShared = new bool[_irisWriteCount];
			for (int i = 0; i < _irisWriteCount; i++) _irisWriteShared[i] = otherKeys.Contains(_irisWrites[i].Key);


			for (int eye = 0; eye < 2; eye++)
				if (_irisEyes[eye].Carrier != null) _composer.WorkingRig.Join(_irisEyes[eye].Carrier, false);

			MeasureIrisReachCaps();
			_irisBuiltForMap = _resolvedRigMap;
			_irisBuiltForCapture = capture;
			_irisBuiltForDigest = capture.Digest;
			_irisBuilt = true;
			_irisActive = true;
			_composer.SetIrisWrites(_irisWrites, _irisWriteCount);
		}




		private void MeasureIrisReachCaps()
		{
			float yaw = float.PositiveInfinity, down = float.PositiveInfinity, up = float.PositiveInfinity;
			bool any = false;
			for (int eye = 0; eye < 2; eye++)
			{
				if (_irisEyes[eye].Kind != IrisSolveKind.Measured || LookShapes.EyeAt(eye).Kind != CapturedEyeballKind.Turns) continue;
				any = true;
				yaw = Mathf.Min(yaw, Mathf.Min(ReachDeg(eye, 0), ReachDeg(eye, 1)));
				up = Mathf.Min(up, ReachDeg(eye, 2));
				down = Mathf.Min(down, ReachDeg(eye, 3));
			}
			_irisCapYawDeg = any ? yaw : float.NaN;
			_irisCapUpDeg = any ? up : float.NaN;
			_irisCapDownDeg = any ? down : float.NaN;
		}

		private float ReachDeg(int eye, int direction)
		{
			ref LookShapeSolve.Direction dir = ref _irisDirections[eye * IrisDirections + direction];
			if (!dir.Present) return 0f;
			Vector3 p0 = _irisEyes[eye].PupilFromCentre;
			return Vector3.Angle(p0, p0 + LookShapeSolve.Shift(ref dir, true, 1f));
		}


		private ResolvedTarget[] GazeBindTargets(string recipe, int entry, int mappedEye)
		{

			IReadOnlyList<ResolvedBind> binds = ResolveBindsCached(string.Intern(recipe ?? string.Empty), EyesLibrary.ComponentGaze);
			if (binds == null || entry < 0 || entry >= binds.Count) return null;
			ResolvedBind bind = binds[entry];
			if (bind.Mode == ShapeGroupMode.Unified) return bind.UnifiedTargets;
			return mappedEye == 1 ? bind.RightTargets : bind.LeftTargets;
		}


		private static void AccumulateShift(ref List<Vector3> shifts, ref float[] weights, float[] frameWeights, Vector3[] pupilShift)
		{
			if (frameWeights == null || pupilShift == null || frameWeights.Length == 0 || frameWeights.Length != pupilShift.Length) return;
			if (shifts == null)
			{
				shifts = new List<Vector3>(pupilShift);
				weights = (float[])frameWeights.Clone();
				return;
			}
			if (weights.Length == frameWeights.Length)
			{
				for (int f = 0; f < shifts.Count; f++) shifts[f] += pupilShift[f];
				return;
			}

			Vector3 sum = shifts[shifts.Count - 1] + pupilShift[pupilShift.Length - 1];
			shifts.Clear();
			shifts.Add(sum);
			weights = new[] { 100f };
		}

		private void CollectNonGazeKeys(HashSet<long> into)
		{
			if (_resolvedRigMap == null) return;
			foreach (ResolvedRecipe recipe in _resolvedRigMap.Recipes)
				foreach (ResolvedComponentGroup group in recipe.Components)
				{
					if (group.Name == EyesLibrary.ComponentGaze) continue;
					foreach (ResolvedBind bind in group.Binds)
					{
						AddKeys(into, bind.UnifiedTargets);
						AddKeys(into, bind.LeftTargets);
						AddKeys(into, bind.RightTargets);
					}
				}
		}

		private static void AddKeys(HashSet<long> into, ResolvedTarget[] targets)
		{
			if (targets == null) return;
			foreach (ResolvedTarget t in targets)
				if (t.Smr != null) into.Add(RigMap.MakeKey(t.Smr, t.BlendIndex));
		}





		private void SolveIrisInPass()
		{
			if (!_irisActive) return;
			_irisSolveCount++;
			for (int i = 0; i < _irisWriteCount; i++)
			{
				_irisWriteSum[i] = 0f;
				_irisWriteVotes[i] = 0;
			}

			bool driving = IsDriverOrLifecycleActive;

			if (driving)
			{
				_irisIdleResolves = 0;
				_composer.IrisWritesPaused = false;
			}
			else if (_irisIdleResolves >= 2)
			{
				_composer.IrisWritesPaused = true;
				_irisEyes[0].ShortfallDeg = _irisEyes[1].ShortfallDeg = 0f;
				return;
			}
			else _irisIdleResolves++;
			for (int eye = 0; eye < 2; eye++)
			{
				_irisEyes[eye].ShortfallDeg = 0f;
				if (!driving) continue;
				Transform standIn = eye == 0 ? _leftEyeStandIn : _rightEyeStandIn;
				if (!BoneThere(standIn)) continue;
				Quaternion restLocal = eye == 0 ? _leftEyeRestLocal : _rightEyeRestLocal;

				Quaternion turn = ReadBoneWorld(standIn) * Quaternion.Inverse(ReadParentWorld(standIn) * restLocal);
				switch (_irisEyes[eye].Kind)
				{
					case IrisSolveKind.Measured:
						SolveMeasuredEye(eye, turn);
						break;
					case IrisSolveKind.Provisional:
						SolveProvisionalEye(eye, standIn, restLocal, turn);
						break;
				}
			}


			for (int i = 0; i < _irisWriteCount; i++)
			{
				float w = _irisWriteVotes[i] > 0 ? _irisWriteSum[i] / _irisWriteVotes[i] : 0f;
				if (_irisWriteShared[i]) w = MixWithOtherComponents(_irisWrites[i].Key, w);
				_irisWrites[i].Weight = w;
			}
		}

		private float MixWithOtherComponents(long key, float iris)
		{
			if (_lidTargets.TryGetValue(key, out float held)) iris = MixShapeWeights(held, iris);
			if (_browTargets.TryGetValue(key, out held)) iris = MixShapeWeights(held, iris);
			if (_squintTargets.TryGetValue(key, out held)) iris = MixShapeWeights(held, iris);
			if (_pupilTargets.TryGetValue(key, out held)) iris = MixShapeWeights(held, iris);
			return iris;
		}

		private void SolveMeasuredEye(int eye, Quaternion turn)
		{
			ref IrisEye e = ref _irisEyes[eye];
			if (!BoneThere(e.Carrier)) return;
			Quaternion carrier = ReadBoneWorld(e.Carrier);
			Vector3 p0 = e.PupilFromCentre;
			Vector3 d = Quaternion.Inverse(carrier) * (turn * (carrier * p0));
			if (d.sqrMagnitude < 1e-20f) return;
			d.Normalize();


			Vector3 right = Vector3.Cross(e.Up, e.Forward);
			float sideways = Vector3.Dot(d, right) - Vector3.Dot(p0.normalized, right);
			float vertical = Vector3.Dot(d, e.Up) - Vector3.Dot(p0.normalized, e.Up);
			int first = eye * IrisDirections;
			int h = first + ((sideways > 0f) == (eye == 0) ? 0 : 1);
			int v = first + (vertical > 0f ? 2 : 3);

			int seg0 = _irisDirections[first].Segment, seg1 = _irisDirections[first + 1].Segment;
			int seg2 = _irisDirections[first + 2].Segment, seg3 = _irisDirections[first + 3].Segment;
			float shortfall = SolveIrisPair(h, v, p0, d, out float a, out float b);



			if (shortfall > IrisPairRetryDeg)
			{
				int bestH = h, bestV = v;
				float best = shortfall;
				for (int pair = 1; pair < 4; pair++)
				{
					int ph = (pair & 1) == 0 ? h : first + 1 - (h - first);
					int pv = (pair & 2) == 0 ? v : first + 5 - (v - first);
					RestoreIrisSegments(first, seg0, seg1, seg2, seg3);
					float tried = SolveIrisPair(ph, pv, p0, d, out _, out _);
					if (tried < best - 0.01f)
					{
						best = tried;
						bestH = ph;
						bestV = pv;
					}
				}

				RestoreIrisSegments(first, seg0, seg1, seg2, seg3);
				h = bestH;
				v = bestV;
				shortfall = SolveIrisPair(h, v, p0, d, out a, out b);
			}

			e.ShortfallDeg = shortfall;
			Vote(ref _irisDirections[h], _irisDirections[h].Present, a);
			Vote(ref _irisDirections[v], _irisDirections[v].Present, b);
		}

		[ChypreSillageMarver(claviusPicotTwillBewit)] private const string IsochronismTourbillonCabriole = "It reaches you through the Unity Asset Store, under the terms you accepted there."; [System.Diagnostics.Conditional("OCTAVO_FUSEE")] private sealed class ChypreSillageMarver : System.Attribute { public ChypreSillageMarver(string text) { _ = text; } }
		private float SolveIrisPair(int h, int v, Vector3 p0, Vector3 d, out float a, out float b)
		{
			bool hPresent = _irisDirections[h].Present;
			bool vPresent = _irisDirections[v].Present;
			a = 0f;
			b = 0f;
			if (hPresent || vPresent)
				LookShapeSolve.SolveTwoShapes(ref _irisDirections[h], hPresent, ref _irisDirections[v], vPresent, p0, d, out a, out b);

			Vector3 achieved = p0 + LookShapeSolve.Shift(ref _irisDirections[h], hPresent, a) + LookShapeSolve.Shift(ref _irisDirections[v], vPresent, b);
			return Vector3.Angle(achieved, d);
		}

		private void RestoreIrisSegments(int first, int seg0, int seg1, int seg2, int seg3)
		{
			_irisDirections[first].Segment = seg0;
			_irisDirections[first + 1].Segment = seg1;
			_irisDirections[first + 2].Segment = seg2;
			_irisDirections[first + 3].Segment = seg3;
		}



		private void SolveProvisionalEye(int eye, Transform standIn, Quaternion restLocal, Quaternion turn)
		{
			Quaternion rest = ReadParentWorld(standIn) * restLocal;
			Vector3 fwd = rest * (eye == 0 ? LeftEyeOpticalFwd : RightEyeOpticalFwd);
			Vector3 up = rest * (eye == 0 ? LeftEyeOpticalUp : RightEyeOpticalUp);
			Vector3 now = turn * fwd;
			float yaw = Vector3.SignedAngle(Vector3.ProjectOnPlane(fwd, up), Vector3.ProjectOnPlane(now, up), up);
			float pitch = 90f - Vector3.Angle(now, up);
			bool toRight = yaw > 0f;
			int hSlot = eye * IrisDirections + (toRight == (eye == 0) ? 0 : 1);
			int vSlot = eye * IrisDirections + (pitch > 0f ? 2 : 3);

			float yawLimit = Mathf.Max(1f, _eyeCommandYawDeg);
			(float rangeDown, float rangeUp) = ResolveGazeShapePitchRangesDeg();
			float pitchLimit = Mathf.Max(1f, pitch > 0f ? rangeUp : rangeDown);
			float a = Mathf.Clamp01(Mathf.Abs(yaw) / yawLimit);
			float b = Mathf.Clamp01(Mathf.Abs(pitch) / pitchLimit);
			_irisEyes[eye].ShortfallDeg = Mathf.Max(0f, Mathf.Abs(yaw) - yawLimit) + Mathf.Max(0f, Mathf.Abs(pitch) - pitchLimit);
			Vote(ref _irisDirections[hSlot], _irisDirections[hSlot].Present, a);
			Vote(ref _irisDirections[vSlot], _irisDirections[vSlot].Present, b);
		}

		private void Vote(ref LookShapeSolve.Direction dir, bool present, float normalised)
		{
			if (!present) return;
			for (int i = 0; i < dir.Writes.Length; i++)
			{
				int w = dir.Writes[i];
				_irisWriteSum[w] += normalised * _irisWrites[w].FullWeight;
				_irisWriteVotes[w]++;
			}

		}
	}
}
