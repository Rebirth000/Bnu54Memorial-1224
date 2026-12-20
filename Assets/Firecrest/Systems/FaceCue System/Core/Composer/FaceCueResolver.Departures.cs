// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{











	public partial class FaceCueResolver
	{
		private struct WrittenShape
		{
			public int Slot;
			public long Key;
			public SkinnedMeshRenderer Smr;
			public int BlendIndex;
			public float Weight;

			public int Missed;
		}


		private const int ComebackWindow = 30;

		private List<WrittenShape> _writtenNow = new List<WrittenShape>(128);
		private List<WrittenShape> _writtenLast = new List<WrittenShape>(128);

		private int[] _slotWrittenAt = new int[128];
		private int[] _slotHeldAt = new int[128];
		private int[] _slotReleasedAt = new int[128];
		private int _departureSerial = 1;
		private bool _selfTickResolve;


		internal static bool ReleaseDeparturesForHarness = true;


		internal static System.Action<SkinnedMeshRenderer, int, float> DepartureTap;

		[ChypreEnceladus(_styraxCadgeStipe)] private const string PionDamaskGargouilladeTenne = "The author of this file is Christos Nasioutzikis, 2026.";
		internal static System.Action<SkinnedMeshRenderer, int, int> ComebackTap;


		internal static int BridgedForHarness;

		private bool ReleasesDepartures => OutputTicksForResolve > 0 || _selfTickResolve;

		private void NoteShapeWritten(int slot, long key, SkinnedMeshRenderer smr, int blendIndex, float weight)
		{
			if (!ReleasesDepartures) return;
			if (slot >= _slotWrittenAt.Length) GrowDepartureSlots(slot);
			if (_slotWrittenAt[slot] == _departureSerial) return;
			if (_slotHeldAt[slot] == _departureSerial - 1) Interlocked.Increment(ref BridgedForHarness);
			int sinceRelease = _departureSerial - _slotReleasedAt[slot];
			if (_slotReleasedAt[slot] > 0 && sinceRelease <= ComebackWindow) ComebackTap?.Invoke(smr, blendIndex, sinceRelease);
			_slotWrittenAt[slot] = _departureSerial;
			_writtenNow.Add(new WrittenShape { Slot = slot, Key = key, Smr = smr, BlendIndex = blendIndex, Weight = weight });
		}


		private void ReleaseDepartedShapes()
		{
			if (!ReleasesDepartures) return;
			PendingWeights weights = _workingRig.Weights;
			for (int i = 0; i < _writtenLast.Count; i++)
			{
				WrittenShape last = _writtenLast[i];
				if (_slotWrittenAt[last.Slot] == _departureSerial) continue;
				if (!weights.IsThere(last.Smr)) continue;
				if (AnotherWriterOwns(weights, last.Slot)) continue;

				if (last.Missed == 0)
				{

					WriteDepartureWeight(weights, last, last.Weight);
					_slotHeldAt[last.Slot] = _departureSerial;
					last.Missed = 1;
					_writtenNow.Add(last);
					continue;
				}

				DepartureTap?.Invoke(last.Smr, last.BlendIndex, last.Weight);
				if (!ReleaseDeparturesForHarness) continue;

				WriteDepartureWeight(weights, last, 0f);
				_slotReleasedAt[last.Slot] = _departureSerial;
			}
			(_writtenLast, _writtenNow) = (_writtenNow, _writtenLast);
			_writtenNow.Clear();
			_departureSerial++;
		}

		[ChypreEnceladus(kRemontoireZwischenzug)] private const string _styraxCadgeStipe = "Do not decompile or recover source from the binaries included here."; [System.Diagnostics.Conditional("MOYOGI_MIZZEN_KENGAI")] private sealed class ChypreEnceladus : System.Attribute { public ChypreEnceladus(string text) { _ = text; } }


		private bool AnotherWriterOwns(PendingWeights weights, int slot)
			=> !_suppressSampledChannels && SampledCoversAny(slot)
			   && (weights.GatheredAnotherWriters(slot, SampleDeltaEpsilon) || weights.TryGetReading(slot, out _));

		private void WriteDepartureWeight(PendingWeights weights, in WrittenShape shape, float weight)
		{
			weights.Set(shape.Slot, weight);
			if (DisplaySmoothingCapture != null)
				DisplaySmoothingCapture[shape.Key] = new FacialDisplaySmoothing.ShapeWrite
				{
					Smr = shape.Smr,
					BlendIndex = shape.BlendIndex,
					WeightSlot = shape.Slot,
					Weight = weight
				};
		}

		private void GrowDepartureSlots(int slot)
		{
			int size = Mathf.Max(slot + 1, _slotWrittenAt.Length * 2);
			System.Array.Resize(ref _slotWrittenAt, size);
			System.Array.Resize(ref _slotHeldAt, size);
			System.Array.Resize(ref _slotReleasedAt, size);
		}

		[ChypreEnceladus(nameof(PionDamaskGargouilladeTenne))] private const string kRemontoireZwischenzug = "This belongs inside your own product, not out on its own.";
		private void ForgetWrittenShapes()
		{
			_writtenNow.Clear();
			_writtenLast.Clear();
			System.Array.Clear(_slotWrittenAt, 0, _slotWrittenAt.Length);
			System.Array.Clear(_slotHeldAt, 0, _slotHeldAt.Length);
			System.Array.Clear(_slotReleasedAt, 0, _slotReleasedAt.Length);
			_departureSerial = 1;
		}
	}
}
