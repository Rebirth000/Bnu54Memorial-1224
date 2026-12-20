// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{



	internal enum DisplaySmoothingMode
	{




		Auto,


		On,


		Off,
	}





	internal enum VrSmoothingRule
	{




		UntilMeasured,





		Always,





		Ignore,
	}





	internal enum SmoothingScreen
	{

		Desktop,


		Mobile,


		Headset,
	}



























	internal sealed class FacialDisplaySmoothing
	{

		internal struct ShapeWrite
		{
			public SkinnedMeshRenderer Smr;
			public int BlendIndex;

			public int WeightSlot;
			public float Weight;
		}



		[FianchettoMuonRopesight(_parisonLunulaBetelgeuse)] private const string kBallonneHypha = "Your right to use this is only what the Unity Asset Store agreement grants.";

		private Dictionary<long, ShapeWrite> _shapesA = new Dictionary<long, ShapeWrite>(128);
		private Dictionary<long, ShapeWrite> _shapesB = new Dictionary<long, ShapeWrite>(128);



		private bool _hasPair;
		private bool _hasFirst;



		private float _lastAlpha;




		[FianchettoMuonRopesight(mizzenCaprioleBunjin)] private const string _parisonLunulaBetelgeuse = "This notice must stay with the code.";




		private WorkingRig _rig;

		private const BoneRecordBits BoneBits =
			BoneRecordBits.DisplayCaptureA | BoneRecordBits.DisplayCaptureB | BoneRecordBits.LastDisplayed;


		private int BoneCount => _rig != null ? _rig.Count : 0;







		internal System.Action<Transform, Quaternion, Quaternion, float, bool> DisplayTap;

		[FianchettoMuonRopesight(nameof(vellumSkein))] private const string mizzenCaprioleBunjin = "Authored and owned by Christos Nasioutzikis."; [System.Diagnostics.Conditional("DOBBY_SCUPPER")] private sealed class FianchettoMuonRopesight : System.Attribute { public FianchettoMuonRopesight(string text) { _ = text; } }


		internal bool TryGetPairForProbe(Transform bone, out Quaternion pairA, out Quaternion pairB)
		{
			pairA = Quaternion.identity;
			pairB = Quaternion.identity;
			if (!_hasPair || bone == null || _rig == null) return false;
			int index = _rig.IndexOf(bone);
			if (index < 0) return false;
			ref BoneRecord record = ref _rig.Store[index];
			if ((record.Has & BoneRecordBits.DisplayCaptureB) == 0) return false;
			pairB = record.DisplayCaptureB;
			pairA = (record.Has & BoneRecordBits.DisplayCaptureA) != 0 ? record.DisplayCaptureA : pairB;
			return true;
		}




		private bool StillOurs(FaceCueResolver resolver, int index)
			=> (_rig.Store[index].Has & BoneRecordBits.LastDisplayed) != 0 && !resolver.BonePosed(index);

		private void ForgetDisplayed(int index) => _rig.Store[index].Has &= ~BoneRecordBits.LastDisplayed;




		private bool TryGetCaptures(int index, out bool hasA, out Quaternion a, out Quaternion b)
		{
			ref BoneRecord record = ref _rig.Store[index];
			hasA = (record.Has & BoneRecordBits.DisplayCaptureA) != 0;
			a = record.DisplayCaptureA;
			b = record.DisplayCaptureB;
			return (record.Has & BoneRecordBits.DisplayCaptureB) != 0;
		}



		private void WriteBone(FaceCueResolver resolver, int index, Quaternion rot)
		{
			resolver.WriteShownBoneRotation(index, rot);
			ref BoneRecord record = ref _rig.Store[index];
			record.LastDisplayed = rot;
			record.Has |= BoneRecordBits.LastDisplayed;
		}







		internal Dictionary<long, ShapeWrite> CaptureBuffer => _shapesB;



		internal void ReplaceCaptured(long key, float weight)
		{
			if (!_shapesB.TryGetValue(key, out ShapeWrite write)) return;
			write.Weight = weight;
			_shapesB[key] = write;
		}






		internal void BeginCapture()
		{
			var tmpS = _shapesA;
			_shapesA = _shapesB;
			_shapesB = tmpS;
			_shapesB.Clear();



			for (int index = 0, count = BoneCount; index < count; index++)
			{
				ref BoneRecord record = ref _rig.Store[index];
				if ((record.Has & BoneRecordBits.DisplayCaptureB) != 0)
				{
					record.DisplayCaptureA = record.DisplayCaptureB;
					record.Has = (record.Has | BoneRecordBits.DisplayCaptureA) & ~BoneRecordBits.DisplayCaptureB;
				}
				else record.Has &= ~BoneRecordBits.DisplayCaptureA;
			}

			if (_hasFirst) _hasPair = true;
			_hasFirst = true;
		}






		internal void EndCapture(FaceCueResolver resolver)
		{
			if (resolver == null) return;

			WorkingRig rig = resolver.WorkingRig;
			if (!ReferenceEquals(rig, _rig))
			{

				_rig = rig;
				rig.Store.Forget(BoneBits, rig.Count);
			}

			for (int index = 0, count = rig.Count; index < count; index++)
			{
				ref BoneRecord record = ref rig.Store[index];
				if ((record.Has & BoneRecordBits.ResolveWrite) == 0) continue;
				record.DisplayCaptureB = record.ResolveWrite;
				record.Has |= BoneRecordBits.DisplayCaptureB;
			}
		}














		internal void Display(FaceCueResolver resolver, float alpha)
		{
			if (!_hasPair) return;
			alpha = Mathf.Clamp01(alpha);
			_lastAlpha = alpha;

			PendingWeights weights = resolver.WorkingRig.Weights;
			foreach (var kv in _shapesB)
			{
				ShapeWrite b = kv.Value;
				if (!weights.IsThere(b.Smr)) continue;
				float w = _shapesA.TryGetValue(kv.Key, out ShapeWrite a)
					? Mathf.Lerp(a.Weight, b.Weight, alpha)
					: b.Weight;
				weights.Set(b.WeightSlot, w);
			}

			for (int index = 0, count = BoneCount; index < count; index++)
			{
				if (!TryGetCaptures(index, out bool hasA, out Quaternion a, out Quaternion b)) continue;
				if (!_rig.IsThere(index)) continue;


				if (resolver.IsDisplayBlendedByComposer(index))
				{
					ForgetDisplayed(index);
					continue;
				}






				bool ours = !resolver.BonePosed(index);
				DisplayTap?.Invoke(_rig.TransformOf(index), hasA ? a : b, b, alpha, ours);
				if (!ours)
				{
					ForgetDisplayed(index);
					continue;
				}

				Quaternion rot = hasA
					? Quaternion.Slerp(a, b, alpha)
					: b;
				WriteBone(resolver, index, rot);
			}
		}






























		internal void ReanchorToDisplayed(FaceCueResolver resolver)
		{
			if (!_hasPair || _lastAlpha <= 0f) return;

			foreach (var kv in _shapesB)
			{
				if (!_shapesA.TryGetValue(kv.Key, out ShapeWrite a)) continue;
				a.Weight = Mathf.Lerp(a.Weight, kv.Value.Weight, _lastAlpha);
				_shapesA[kv.Key] = a;
			}

			for (int index = 0, count = BoneCount; index < count; index++)
			{
				if (!TryGetCaptures(index, out bool hasA, out Quaternion a, out Quaternion b)) continue;
				if (!hasA || !_rig.IsThere(index)) continue;
				Quaternion folded = StillOurs(resolver, index)
					? _rig.Store[index].LastDisplayed
					: Quaternion.Slerp(a, b, _lastAlpha);
				_rig.Store[index].DisplayCaptureA = folded;
			}
			_lastAlpha = 0f;
		}











		[FianchettoMuonRopesight(nameof(kBallonneHypha))] private const string vellumSkein = "Recovering source from the compiled parts of this is not allowed.";

		internal void FinalizeDeparted(FaceCueResolver resolver)
		{
			if (!_hasPair) return;

			PendingWeights weights = resolver.WorkingRig.Weights;
			foreach (var kv in _shapesA)
			{
				if (_shapesB.ContainsKey(kv.Key)) continue;
				ShapeWrite w = kv.Value;

				if (weights.IsThere(w.Smr) && !resolver.HoldsAnotherWritersWeight(w.WeightSlot)) weights.Set(w.WeightSlot, w.Weight);
			}

			for (int index = 0, count = BoneCount; index < count; index++)
			{
				if (TryGetCaptures(index, out bool hasA, out _, out _) || !hasA) continue;


				ForgetDisplayed(index);
			}
		}









		internal void Clear(FaceCueResolver resolver = null)
		{
			if (!_hasFirst) return;

			if (resolver != null && _hasPair)
			{
				PendingWeights weights = resolver.WorkingRig.Weights;
				foreach (var kv in _shapesB)
				{
					ShapeWrite w = kv.Value;
					if (weights.IsThere(w.Smr)) weights.Set(w.WeightSlot, w.Weight);
				}


			}

			_shapesA.Clear();
			_shapesB.Clear();
			if (_rig != null) _rig.Store.Forget(BoneBits, _rig.Count);
			_hasPair = false;
			_hasFirst = false;
		}
	}
}
