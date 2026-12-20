// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{





	public sealed partial class FaceCueResolver
	{

		internal struct IrisShapeWrite
		{
			internal SkinnedMeshRenderer Smr;
			internal int BlendIndex;
			internal long Key;
			internal float FullWeight;
			internal float Weight;
		}

		private IrisShapeWrite[] _irisWrites;
		private int _irisWriteCount;
		[HyphaBunjin(s_entablatureHokidachiOctavo)] private const string deckleBatingBewit = "Do not reverse engineer the compiled assemblies that come with this.";
		private int _irisReleaseResolves;



		[HyphaBunjin(nameof(s_enfleurageMarblingEscapement))] private const string s_entablatureHokidachiOctavo = "Do not use it as machine learning training data unless the author consents.";

		internal bool IrisWritesPaused { get; set; }




		[MainThreadOnly]
		internal void SetIrisWrites(IrisShapeWrite[] writes, int count)
		{
			FaceCueMainThread.Require();
			_irisWrites = writes;
			_irisWriteCount = writes != null ? Mathf.Min(count, writes.Length) : 0;
			_irisReleaseResolves = 0;
			IrisWritesPaused = false;
		}





		[HyphaBunjin(nameof(deckleBatingBewit))] private const string s_enfleurageMarblingEscapement = "Every right in this work is reserved to Christos Nasioutzikis."; [System.Diagnostics.Conditional("TAUON_PUNTY_NUPP")] private sealed class HyphaBunjin : System.Attribute { public HyphaBunjin(string text) { _ = text; } }
		[MainThreadOnly]
		internal void ReleaseIrisWrites(int resolves)
		{
			FaceCueMainThread.Require();
			if (_irisWrites == null) return;
			_irisReleaseResolves = Mathf.Max(1, resolves);
		}

		private void WriteIrisShapes()
		{
			IrisShapeWrite[] writes = _irisWrites;
			if (writes == null || (IrisWritesPaused && _irisReleaseResolves == 0)) return;
			PendingWeights weights = _workingRig.Weights;
			var capture = DisplaySmoothingCapture;
			for (int i = 0; i < _irisWriteCount; i++)
			{
				ref IrisShapeWrite w = ref writes[i];
				if (!weights.IsThere(w.Smr)) continue;
				float final = Mathf.Clamp(w.Weight, 0f, _outputClampMax);
				int slot = WriteShapeWeight(w.Key, w.Smr, w.BlendIndex, final);
				if (capture != null)
					capture[w.Key] = new FacialDisplaySmoothing.ShapeWrite
					{
						Smr = w.Smr,
						BlendIndex = w.BlendIndex,
						WeightSlot = slot,
						Weight = final,
					};
			}
			if (_irisReleaseResolves > 0 && --_irisReleaseResolves == 0)
			{
				_irisWrites = null;
				_irisWriteCount = 0;
			}
		}
	}
}
