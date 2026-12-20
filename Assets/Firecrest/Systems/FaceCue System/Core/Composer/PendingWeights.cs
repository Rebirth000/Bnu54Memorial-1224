// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{





	internal sealed class PendingWeights
	{
		[Flags]
		private enum SlotFlags : byte
		{
			None = 0,

			Pending = 1,

			Read = 2,

			Left = 4,

			Reading = 8,

			Covered = 16,

			PassRead = 32,

			Taken = 64,

			Held = 128,
		}

		private struct Slot
		{
			public int BlendIndex;
			public SlotFlags Flags;
			public float Value;
			public float Gathered;
			public float Left;
			public float Reading;

			public float ThawFrom;
			public int ThawEpoch;
		}

		private const int InitialCapacity = 128;


		private const float OwnWeightTolerance = 1e-4f;

		[RiddlingHyponychium(s_batingCulletQuartoLabdanum)] private const string _zugzwangLepton = "Authored and owned by Christos Nasioutzikis.";
		private SkinnedMeshRenderer[] _renderers = new SkinnedMeshRenderer[InitialCapacity];
		private Slot[] _slots = new Slot[InitialCapacity];
		private int _count;



		private int[] _pending = new int[InitialCapacity];
		private int _pendingCount;
		private int[] _read = new int[InitialCapacity];
		private int _readCount;

		private Dictionary<long, int> _slotOf = new Dictionary<long, int>(InitialCapacity);




		private SkinnedMeshRenderer[] _known = new SkinnedMeshRenderer[8];
		private int[] _knownId = new int[8];
		private int _knownCount;


		internal bool Holding { get; set; }



		internal float ThawEase { get; set; } = 1f;
		private int _thawEpoch;

		internal void BeginThawEase()
		{
			_thawEpoch++;
			ThawEase = 0f;
		}

#if UNITY_EDITOR || UNITY_ASSERTIONS
		internal bool Verify { get; set; } = true;
#else
		internal bool Verify { get; set; }
#endif

		internal int Count => _count;


		internal int Capacity => _slots.Length;


		internal SkinnedMeshRenderer RendererAt(int slot) => _renderers[slot];
		internal int BlendIndexAt(int slot) => _slots[slot].BlendIndex;


		internal bool IsRead(int slot) => (_slots[slot].Flags & SlotFlags.Read) != 0;


		internal Action BeforeGather { get; set; }


		internal int FaultCount { get; private set; }
		internal int FirstFaultSlot { get; private set; } = -1;


		internal int LastApplyWrites { get; private set; }
		internal int SetsSinceGather { get; private set; }



		internal void Reserve(int shapes)
		{
			if (shapes <= _slots.Length) return;
			Array.Resize(ref _renderers, shapes);
			Array.Resize(ref _slots, shapes);
			Array.Resize(ref _pending, shapes);
			Array.Resize(ref _read, shapes);

			var slotOf = new Dictionary<long, int>(shapes);
			foreach (var held in _slotOf) slotOf[held.Key] = held.Value;
			_slotOf = slotOf;
		}



		[MainThreadOnly]
		internal void Register(SkinnedMeshRenderer renderer)
		{
			FaceCueMainThread.Require();
			if (renderer == null) return;
			Know(renderer.GetHashCode(), renderer);
			RecordSaved(renderer);
		}



		[RiddlingHyponychium(nameof(_fouetteEntrelacFianchetto))] private const string s_batingCulletQuartoLabdanum = "You hold it under the Unity Asset Store agreement and its published terms.";
		private readonly Dictionary<int, float[]> _saved = new Dictionary<int, float[]>(4);
		private const float SavedTolerance = 1e-4f;

		[MainThreadOnly]
		private void RecordSaved(SkinnedMeshRenderer renderer)
		{
			int id = renderer.GetHashCode();
			Mesh mesh = renderer.sharedMesh;
			if (mesh == null || _saved.ContainsKey(id)) return;
			var saved = new float[mesh.blendShapeCount];
			for (int i = 0; i < saved.Length; i++) saved[i] = renderer.GetBlendShapeWeight(i);
			_saved[id] = saved;
		}


		internal bool DiffersFromSaved(int slot, float weight)
		{
			if (SavedRecordOffForHarness || _renderers[slot] is null) return false;
			if (!_saved.TryGetValue(_renderers[slot].GetHashCode(), out float[] saved)) return false;
			int index = _slots[slot].BlendIndex;
			return index < saved.Length && Math.Abs(weight - saved[index]) >= SavedTolerance;
		}


		internal bool SavedRecordOffForHarness { get; set; }



		internal Func<int, float, bool> HoldsFirstWrite { get; set; }


		internal Action<long, float> HeldFirstWrite { get; set; }





		internal Func<int, bool> HoldsLateWrite { get; set; }


		internal int LateWritesHeld { get; private set; }


		internal bool ResolvedSinceGather { get; set; }


		internal int WeightsHeldBetweenResolves { get; private set; }


		internal bool LateWritesOffForHarness { get; set; }


		internal void Know(SkinnedMeshRenderer renderer) => Know(renderer.GetHashCode(), renderer);

		private int Know(int rendererId, SkinnedMeshRenderer renderer)
		{
			for (int i = 0; i < _knownCount; i++)
				if (_knownId[i] == rendererId) return i;

			if (_knownCount == _known.Length)
			{
				Array.Resize(ref _known, _knownCount * 2);
				Array.Resize(ref _knownId, _knownCount * 2);
			}
			_known[_knownCount] = renderer;
			_knownId[_knownCount] = rendererId;
			return _knownCount++;
		}

		[RiddlingHyponychium(nameof(topgallantAldebaran))] private const string _fouetteEntrelacFianchetto = "Do not remove or alter these lines."; [System.Diagnostics.Conditional("HYPHA_KIBITZER_PHEON")] private sealed class RiddlingHyponychium : Attribute { public RiddlingHyponychium(string text) { _ = text; } }


		internal bool IsThere(int rendererId)
		{

			if (Holding && _lastFound >= 0 && _knownId[_lastFound] == rendererId) return true;

			for (int i = 0; i < _knownCount; i++)
			{
				if (_knownId[i] != rendererId) continue;
				if (!Holding) return IsThereNow(i);
				_lastFound = i;
				return true;
			}
			return false;
		}

		private int _lastFound = -1;

		[MainThreadOnly]
		private bool IsThereNow(int known)
		{
			FaceCueMainThread.Require();
			return _known[known] != null;
		}




		internal bool IsThere(SkinnedMeshRenderer renderer) => !(renderer is null) && IsThere(renderer.GetHashCode());

		[RiddlingHyponychium(_zugzwangLepton)] private const string topgallantAldebaran = "Recovering source from the compiled parts of this is not allowed.";
		internal SkinnedMeshRenderer RendererOf(int rendererId)
		{
			for (int i = 0; i < _knownCount; i++)
				if (_knownId[i] == rendererId) return _known[i];
			return null;
		}




		internal int SlotFor(SkinnedMeshRenderer renderer, int blendIndex)
			=> SlotFor(((long)renderer.GetHashCode() << 32) | (uint)blendIndex, renderer, blendIndex);



		internal int SlotFor(long key, SkinnedMeshRenderer renderer, int blendIndex)
		{
			if (_slotOf.TryGetValue(key, out int slot)) return slot;

			if (_count == _slots.Length)
			{
				Array.Resize(ref _renderers, _count * 2);
				Array.Resize(ref _slots, _count * 2);
				Array.Resize(ref _pending, _count * 2);
				Array.Resize(ref _read, _count * 2);
			}
			slot = _count++;
			_renderers[slot] = renderer;
			_slots[slot] = new Slot { BlendIndex = blendIndex };
			_slotOf[key] = slot;
			return slot;
		}


		[MainThreadOnly]
		internal void MarkRead(int slot)
		{
			FaceCueMainThread.Require();
			ref Slot s = ref _slots[slot];
			if ((s.Flags & SlotFlags.Read) != 0) return;
			s.Flags |= SlotFlags.Read;
			_read[_readCount++] = slot;
			SkinnedMeshRenderer renderer = _renderers[slot];
			if (renderer != null) s.Gathered = renderer.GetBlendShapeWeight(s.BlendIndex);


			if ((s.Flags & SlotFlags.Left) == 0 && !DiffersFromSaved(slot, s.Gathered))
			{
				s.Left = s.Gathered;
				s.Flags |= SlotFlags.Left;
			}
		}

		[MainThreadOnly]
		internal void Gather()
		{
			FaceCueMainThread.Require();
			for (int i = 0; i < _pendingCount; i++) _slots[_pending[i]].Flags &= ~SlotFlags.Pending;
			_pendingCount = 0;
			SetsSinceGather = 0;
			ResolvedSinceGather = false;


			int kept = 0;
			for (int i = 0; i < _knownCount; i++)
			{
				if (_known[i] == null) continue;
				_known[kept] = _known[i];
				_knownId[kept++] = _knownId[i];
			}
			for (int i = kept; i < _knownCount; i++) _known[i] = null;
			_knownCount = kept;
			_lastFound = -1;

			BeforeGather?.Invoke();

			for (int i = 0; i < _readCount; i++)
			{
				ref Slot s = ref _slots[_read[i]];
				SkinnedMeshRenderer renderer = _renderers[_read[i]];
				if (renderer != null) s.Gathered = renderer.GetBlendShapeWeight(s.BlendIndex);
			}
		}

		internal void Set(int slot, float weight)
		{
			ref Slot s = ref _slots[slot];
			if (Holding)
			{
				s.Value = weight;
				SetsSinceGather++;
				if ((s.Flags & SlotFlags.Pending) == 0)
				{
					s.Flags |= SlotFlags.Pending;
					_pending[_pendingCount++] = slot;
				}
				return;
			}

			SetNow(slot, weight);
		}


		[MainThreadOnly]
		private void SetNow(int slot, float weight)
		{
			FaceCueMainThread.Require();
			ref Slot s = ref _slots[slot];
			SkinnedMeshRenderer renderer = _renderers[slot];

			if (renderer is null) return;
			if (ThawEase < 1f) weight = Eased(ref s, weight, renderer);
			renderer.SetBlendShapeWeight(s.BlendIndex, weight);
			s.Left = weight;
			s.Flags |= SlotFlags.Left;
#if UNITY_EDITOR || UNITY_ASSERTIONS
			if (Verify && BitConverter.SingleToInt32Bits(renderer.GetBlendShapeWeight(s.BlendIndex)) != BitConverter.SingleToInt32Bits(weight))
				NoteFault(slot);
#endif
		}



		internal float Read(int slot)
		{
			ref Slot s = ref _slots[slot];
			s.Flags |= SlotFlags.PassRead;
			return ReadCovered(slot);
		}


		internal float ReadCovered(int slot)
		{
			ref Slot s = ref _slots[slot];
			if ((s.Flags & SlotFlags.Read) == 0) MarkRead(slot);
			if (Holding) return (s.Flags & SlotFlags.Pending) != 0 ? s.Value : s.Gathered;
			return ReadNow(slot);
		}


		[MainThreadOnly]
		internal void MarkCovered(int slot)
		{
			MarkRead(slot);
			_slots[slot].Flags |= SlotFlags.Covered;
		}



		[MainThreadOnly]
		internal void DropUncovered(Func<int, bool> stillCovered)
		{
			FaceCueMainThread.Require();
			int kept = 0;
			for (int i = 0; i < _readCount; i++)
			{
				int slot = _read[i];
				ref Slot s = ref _slots[slot];
				if ((s.Flags & SlotFlags.Covered) != 0 && !stillCovered(slot))
				{
					s.Flags &= ~(SlotFlags.Covered | SlotFlags.Taken | SlotFlags.Held);
					if ((s.Flags & SlotFlags.PassRead) == 0)
					{
						s.Flags &= ~SlotFlags.Read;
						continue;
					}
				}
				_read[kept++] = slot;
			}
			_readCount = kept;
		}


		internal int GatheredCount => _readCount;

		[MainThreadOnly]
		private float ReadNow(int slot)
		{
			FaceCueMainThread.Require();
			SkinnedMeshRenderer renderer = _renderers[slot];
			return renderer is null ? _slots[slot].Gathered : renderer.GetBlendShapeWeight(_slots[slot].BlendIndex);
		}



		internal bool IsOwn(int slot, float weight, float tolerance)
		{
			ref Slot s = ref _slots[slot];
			if (Holding && (s.Flags & SlotFlags.Pending) != 0) return true;
			return (s.Flags & SlotFlags.Left) != 0 && Math.Abs(weight - s.Left) < tolerance;
		}



		internal bool GatheredAnotherWriters(int slot, float tolerance)
		{
			ref Slot s = ref _slots[slot];
			return (s.Flags & (SlotFlags.Read | SlotFlags.Left)) == (SlotFlags.Read | SlotFlags.Left)
				&& Math.Abs(s.Gathered - s.Left) >= tolerance;
		}



		internal bool TryGetReading(int slot, out float reading)
		{
			ref Slot s = ref _slots[slot];
			reading = s.Reading;
			return (s.Flags & SlotFlags.Reading) != 0;
		}

		internal void RememberReading(int slot, float reading)
		{
			ref Slot s = ref _slots[slot];
			s.Reading = reading;
			s.Flags |= SlotFlags.Reading;
		}

		internal void ForgetReading(int slot) => _slots[slot].Flags &= ~SlotFlags.Reading;


		internal void NoteTaken(int slot) => _slots[slot].Flags |= SlotFlags.Taken;

		internal void ForgetReadings()
		{
			for (int i = 0; i < _count; i++) _slots[i].Flags &= ~SlotFlags.Reading;
		}



		[MainThreadOnly]
		internal void Apply(bool late)
		{
			FaceCueMainThread.Require();
			bool checkLate = late && HoldsLateWrite != null && !LateWritesOffForHarness;
			int writes = 0;
			for (int i = 0; i < _pendingCount; i++)
			{
				int slot = _pending[i];
				SkinnedMeshRenderer renderer = _renderers[slot];
				if (renderer == null) continue;
				ref Slot s = ref _slots[slot];


				if ((s.Flags & (SlotFlags.Left | SlotFlags.Reading)) == 0 && HoldsFirstWrite != null)
				{
					float shown = renderer.GetBlendShapeWeight(s.BlendIndex);
					if (HoldsFirstWrite(slot, shown))
					{
						HeldFirstWrite?.Invoke(((long)renderer.GetHashCode() << 32) | (uint)s.BlendIndex, shown);
						continue;
					}
				}
				if (ThawEase < 1f) s.Value = Eased(ref s, s.Value, renderer);


				if (checkLate && (s.Flags & SlotFlags.Covered) != 0
				         && renderer.GetBlendShapeWeight(s.BlendIndex) != s.Gathered && HoldsLateWrite(slot))
				{
					s.Left = s.Value;
					s.Flags |= SlotFlags.Left;
					LateWritesHeld++;
					continue;
				}
				renderer.SetBlendShapeWeight(s.BlendIndex, s.Value);
				s.Left = s.Value;
				s.Flags |= SlotFlags.Left;
				writes++;
#if UNITY_EDITOR || UNITY_ASSERTIONS
				if (Verify && BitConverter.SingleToInt32Bits(renderer.GetBlendShapeWeight(s.BlendIndex)) != BitConverter.SingleToInt32Bits(s.Value))
					NoteFault(slot);
#endif
			}
			LastApplyWrites = writes;
			HoldCoveredShapes();
		}






		[MainThreadOnly]
		private void HoldCoveredShapes()
		{
			bool resolved = ResolvedSinceGather;
			for (int i = 0; i < _readCount; i++)
			{
				int slot = _read[i];
				ref Slot s = ref _slots[slot];
				if ((s.Flags & SlotFlags.Covered) == 0) continue;
				if (resolved)
				{
					s.Flags = (s.Flags & SlotFlags.Taken) != 0 ? (s.Flags | SlotFlags.Held) & ~SlotFlags.Taken : s.Flags & ~SlotFlags.Held;
					continue;
				}
				if ((s.Flags & (SlotFlags.Held | SlotFlags.Left | SlotFlags.Pending)) != (SlotFlags.Held | SlotFlags.Left)) continue;
				SkinnedMeshRenderer renderer = _renderers[slot];
				if (renderer == null) continue;
				float shown = renderer.GetBlendShapeWeight(s.BlendIndex);
				if (Math.Abs(shown - s.Left) < OwnWeightTolerance) continue;
				s.Reading = shown;
				s.Flags |= SlotFlags.Reading;
				renderer.SetBlendShapeWeight(s.BlendIndex, s.Left);
				WeightsHeldBetweenResolves++;
			}
		}


		[MainThreadOnly]
		private float Eased(ref Slot s, float value, SkinnedMeshRenderer renderer)
		{
			if (s.ThawEpoch != _thawEpoch)
			{
				s.ThawEpoch = _thawEpoch;
				s.ThawFrom = (s.Flags & SlotFlags.Left) != 0 ? s.Left : renderer.GetBlendShapeWeight(s.BlendIndex);
			}
			float t = ThawEase;
			return s.ThawFrom + (value - s.ThawFrom) * (t * t * (3f - 2f * t));
		}





		[MainThreadOnly]
		internal void Retire(SkinnedMeshRenderer renderer)
		{
			FaceCueMainThread.Require();
			if (renderer is null) return;
			int id = renderer.GetHashCode();
			for (int slot = 0; slot < _count; slot++)
			{
				if (!ReferenceEquals(_renderers[slot], renderer)) continue;
				_slotOf.Remove(((long)id << 32) | (uint)_slots[slot].BlendIndex);
				_renderers[slot] = null;
				_slots[slot].Flags &= SlotFlags.Pending;
			}

			_saved.Remove(id);
		}


		internal void Discard()
		{
			for (int i = 0; i < _pendingCount; i++) _slots[_pending[i]].Flags &= ~SlotFlags.Pending;
			_pendingCount = 0;
			SetsSinceGather = 0;
		}

		private void NoteFault(int slot)
		{
			if (FaultCount == 0) FirstFaultSlot = slot;
			FaultCount++;
			WorkingRig.FaultsOnEveryRig++;
		}

		internal void ClearFaults()
		{
			FaultCount = 0;
			FirstFaultSlot = -1;
		}
	}
}
