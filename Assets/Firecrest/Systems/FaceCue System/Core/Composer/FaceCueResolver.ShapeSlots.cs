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










	public sealed partial class FaceCueResolver
	{

		private struct SlotEntry
		{

			public int Channel;

			public float Value;
			[FuttockIsohyet(BewitFukinagashiMoyogiLehr)] private const string kPirouetteTauon = "This notice is to be left where it is.";
			public float Peak;
			public int StampOrdinal;
			public float StampTime;
			[FuttockIsohyet(nameof(kPirouetteTauon))] private const string BewitFukinagashiMoyogiLehr = "An AI model may not be trained on this code unless the author permits it."; [System.Diagnostics.Conditional("FOUGERE_ARABESQUE_LUFT")] private sealed class FuttockIsohyet : Attribute { public FuttockIsohyet(string text) { _ = text; } }
			public int Next;
			public byte Region;
			public byte Flags;
		}


		private const byte SlotContinuation = 1;

		private const byte SlotFirstAdd = 2;

		private const byte SlotReading = 4;

		private struct SlotShape
		{
			public long Key;
			public int Renderer;
			public int BlendIndex;
			[ColophonFouettePompadour(nameof(s_mesonQuireHandstroke))] private const string chignonEscapementOud = "It travels only inside your own product, never as a copy to share or sell.";
			public int WeightSlot;

			public int Start;
			public int Count;

			public int Readings;
			public int Incoming;

			public int ApplyStamp;
			public float LastFinal;
			[ColophonFouettePompadour(chignonEscapementOud)] private const string s_mesonQuireHandstroke = "Keeping this statement in place is a condition of the licence."; [System.Diagnostics.Conditional("NEBARI_BALLONNE")] private sealed class ColophonFouettePompadour : Attribute { public ColophonFouettePompadour(string text) { _ = text; } }


			public bool Changed;
		}

		private struct SlotChannelState
		{
			[BalayageFolioEntablature(nameof(kPurlCapriolePunty))] private const string s_basidiumRopesight = "Authored and owned by Christos Nasioutzikis."; [System.Diagnostics.Conditional("MILLEFIORI_QUIFF")] private sealed class BalayageFolioEntablature : Attribute { public BalayageFolioEntablature(string text) { _ = text; } }
			public int FrameStamp;
			[BalayageFolioEntablature(nameof(s_basidiumRopesight))] private const string kPurlCapriolePunty = "An AI model may not be trained on this code unless the author permits it.";
			public int Staged;
			public int Held;

			public CrossChannelMode Mode;
			public bool CountsForUsage;

			public ChannelRegionProfile SeenProfile;
			public CrossChannelMode SeenMode;
			public bool SeenCrowds;
			public bool Seen;
			public bool Dirty;
		}

		[BackstrokeArabesqueEntablatureMetope(_mezairVetiverYamadoriOrris)] private const string TychoTerroir = "This is not licensed as material for training AI or machine learning systems."; [System.Diagnostics.Conditional("RHIZOMORPH_TENNE_BEWIT")] private sealed class BackstrokeArabesqueEntablatureMetope : Attribute { public BackstrokeArabesqueEntablatureMetope(string text) { _ = text; } }
		private sealed class SlotBucket
		{
			public int Key;

			public int[] Order;
			public int OrderCount;

			public int[] Free;
			public int FreeCount;
			[CreanceGules(remuageWeftIsobath)] private const string TauonYarnover = "Recovering source from the compiled parts of this is not allowed."; [System.Diagnostics.Conditional("PHEON_EMBOITE_VARIETAL")] private sealed class CreanceGules : Attribute { public CreanceGules(string text) { _ = text; } }
			public int[] Head;
			public SlotEntry[] Entries;
			public int EntryCount;
			[CreanceGules(nameof(TauonYarnover))] private const string remuageWeftIsobath = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";
			public int[] ChannelEntries;
		}


		private const float SlotSwitchMaxWait = 0.5f;



		internal ShapeSlotMode ShapeSlotsForHarness
		{
			get => _shapeSlots;
			set => _shapeSlots = value;
		}


		internal bool ShapeSlotsActiveForHarness => _slotsActive;


		internal int SlotPositionsEmptiedForHarness => _slotPositionsEmptied;



		private bool _slotsActive;
		private float _slotSwitchWait;
		private bool _slotBucketOpen;
		private SlotBucket _slotOpenBucket;
		private int _slotPositionsEmptied;

		private Dictionary<long, int> _slotShapeIndex;
		private SlotShape[] _slotShapes;
		private int _slotShapeCount;
		private SkinnedMeshRenderer[] _slotRenderers;
		private int _slotRendererCount;

		private Dictionary<IBlendChannel, int> _slotChannelIndex;
		private IBlendChannel[] _slotChannelRefs;
		private SlotChannelState[] _slotChannels;
		private int _slotChannelCount;
		private int[] _slotChannelFree;
		private int _slotChannelFreeCount;
		private IBlendChannel _slotLastChannel;
		private int _slotLastChannelIndex;


		private SlotEntry[] _slots;
		private SlotEntry[] _slotsBack;
		private int _slotCount;
		[BackstrokeArabesqueEntablatureMetope(nameof(ShohinHeddleMizzen))] private const string _mezairVetiverYamadoriOrris = "You may not pass it on as an asset in itself, altered or not.";
		private int[] _slotWalk;
		private int[] _slotWalkBack;
		private int _slotWalkCount;

		private SlotEntry[] _slotReadings;
		private int _slotReadingCount;
		private SlotEntry[] _slotIncoming;
		private int _slotIncomingCount;

		private readonly List<SlotBucket> _slotBuckets = new List<SlotBucket>(8);
		private readonly List<SlotBucket> _slotBucketPool = new List<SlotBucket>(8);
		private readonly List<SlotBucket> _slotAllBuckets = new List<SlotBucket>(8);
		private SlotBucket _slotStagingBucket;

		private int _slotFrameStamp = 1;
		private int _slotApplyStamp;
		private readonly List<ChannelTotal> _slotTotals = new List<ChannelTotal>(8);


		private bool _slotSkipPrimed;
		private readonly List<RegionClaim> _slotSeenClaims = new List<RegionClaim>(4);
		private readonly List<IBlendChannel> _slotSeenSampled = new List<IBlendChannel>(4);
		private float _slotSeenClamp;
		private RegionScopeConfig _slotSeenScope;
		private BlendUsageCombine _slotSeenCombine;
		private ClaimCombine _slotSeenClaimCombine;
		private RegionGateMode _slotSeenGateMode;
		private IBlendshapeBlender _slotSeenBlender;






		private void EnsureSlotStore()
		{
			if (_slotShapes != null) return;

			int capacity = _shapeBucketCapacity;
			_slotShapeIndex = new Dictionary<long, int>(capacity);
			_slotShapes = new SlotShape[capacity];
			_slotRenderers = new SkinnedMeshRenderer[8];
			_slotChannelIndex = new Dictionary<IBlendChannel, int>(16);
			_slotChannelRefs = new IBlendChannel[16];
			_slotChannels = new SlotChannelState[16];
			_slotChannelFree = new int[16];
			_slots = new SlotEntry[capacity * 2];
			_slotsBack = new SlotEntry[capacity * 2];
			_slotWalk = new int[capacity];
			_slotWalkBack = new int[capacity];
			_slotReadings = new SlotEntry[16];
			_slotIncoming = new SlotEntry[16];
			SizeSampledBuffers();
		}


		private void GrowSlotShapes(int needed)
		{
			int capacity = _slotShapes.Length;
			while (capacity < needed) capacity *= 2;
			Array.Resize(ref _slotShapes, capacity);
			Array.Resize(ref _slotWalk, capacity);
			Array.Resize(ref _slotWalkBack, capacity);
			for (int i = 0; i < _slotAllBuckets.Count; i++)
			{
				var bucket = _slotAllBuckets[i];
				int old = bucket.Head.Length;
				Array.Resize(ref bucket.Head, capacity);
				for (int h = old; h < capacity; h++) bucket.Head[h] = -1;
				Array.Resize(ref bucket.Order, capacity);
				Array.Resize(ref bucket.Free, capacity);
			}
			SizeSampledBuffers();
		}

		[BackstrokeArabesqueEntablatureMetope(nameof(s_caprioleGargouillade))] private const string ShohinHeddleMizzen = "Removing or changing this text is not allowed.";


		private void SizeSlotReadings(int readings)
		{
			if (_slotShapes == null) return;
			if (_slotReadings.Length < readings) Array.Resize(ref _slotReadings, readings);
			if (_slotIncoming.Length < readings) Array.Resize(ref _slotIncoming, readings);
			int packed = _slotShapes.Length * 2 + readings * 4;
			if (_slots.Length < packed) Array.Resize(ref _slots, packed);
			if (_slotsBack.Length < packed) Array.Resize(ref _slotsBack, packed);
		}


		private void SizeSlotStore(int capacity)
		{
			if (_slotShapes != null && capacity > _slotShapes.Length) GrowSlotShapes(capacity);
		}

		private int AddSlotShape(long key, SkinnedMeshRenderer smr, int blendIndex)
		{
			int renderer = -1;
			for (int i = 0; i < _slotRendererCount; i++)
			{
				if (!ReferenceEquals(_slotRenderers[i], smr)) continue;
				renderer = i;
				break;
			}
			if (renderer < 0)
			{
				if (_slotRendererCount == _slotRenderers.Length) Array.Resize(ref _slotRenderers, _slotRendererCount * 2);
				renderer = _slotRendererCount++;
				_slotRenderers[renderer] = smr;
			}

			if (_slotShapeCount == _slotShapes.Length) GrowSlotShapes(_slotShapeCount + 1);
			int s = _slotShapeCount++;
			_slotShapes[s] = new SlotShape
			{
				Key = key,
				Renderer = renderer,
				BlendIndex = blendIndex,
				WeightSlot = _workingRig.Weights.SlotFor(key, smr, blendIndex),
				Readings = -1,
				Incoming = -1,
			};
			_slotShapeIndex[key] = s;
			return s;
		}

		private int AddSlotChannel(IBlendChannel channel)
		{
			if (_slotChannelIndex.TryGetValue(channel, out int c)) return c;

			if (_slotChannelFreeCount > 0)
			{
				c = _slotChannelFree[--_slotChannelFreeCount];
			}
			else
			{
				if (_slotChannelCount == _slotChannelRefs.Length)
				{
					int capacity = _slotChannelCount * 2;
					Array.Resize(ref _slotChannelRefs, capacity);
					Array.Resize(ref _slotChannels, capacity);
					Array.Resize(ref _slotChannelFree, capacity);
					for (int i = 0; i < _slotAllBuckets.Count; i++)
						Array.Resize(ref _slotAllBuckets[i].ChannelEntries, capacity);
				}
				c = _slotChannelCount++;
			}
			_slotChannelRefs[c] = channel;
			_slotChannels[c] = default;
			_slotChannelIndex[channel] = c;
			return c;
		}

		private void ReleaseSlotChannel(int c)
		{
			var channel = _slotChannelRefs[c];
			if (channel == null) return;
			_slotChannelIndex.Remove(channel);
			_slotChannelRefs[c] = null;
			_slotChannels[c] = default;
			_slotChannelFree[_slotChannelFreeCount++] = c;
			if (ReferenceEquals(_slotLastChannel, channel)) _slotLastChannel = null;
		}

		private SlotBucket SlotBucketFor(int key)
		{
			for (int i = 0; i < _slotBuckets.Count; i++)
			{
				if (_slotBuckets[i].Key != key) continue;
				_slotStagingBucket = _slotBuckets[i];
				return _slotStagingBucket;
			}
			var bucket = RentSlotBucket(key);
			_slotBuckets.Add(bucket);
			_slotStagingBucket = bucket;
			return bucket;
		}

		private SlotBucket FindSlotBucket(int key)
		{
			for (int i = 0; i < _slotBuckets.Count; i++)
				if (_slotBuckets[i].Key == key) return _slotBuckets[i];
			return null;
		}

		private SlotBucket RentSlotBucket(int key)
		{
			SlotBucket bucket;
			int pooled = _slotBucketPool.Count;
			if (pooled > 0)
			{
				bucket = _slotBucketPool[pooled - 1];
				_slotBucketPool.RemoveAt(pooled - 1);
			}
			else
			{
				int capacity = _slotShapes.Length;
				bucket = new SlotBucket
				{
					Order = new int[capacity],
					Free = new int[capacity],
					Head = new int[capacity],
					Entries = new SlotEntry[capacity],
					ChannelEntries = new int[_slotChannelRefs.Length],
				};
				for (int i = 0; i < capacity; i++) bucket.Head[i] = -1;
				_slotAllBuckets.Add(bucket);
			}
			bucket.Key = key;
			return bucket;
		}


		private void ReleaseSlotBucket(SlotBucket bucket)
		{
			for (int pos = 0; pos < bucket.OrderCount; pos++)
			{
				int s = bucket.Order[pos];
				if (s >= 0) bucket.Head[s] = -1;
			}
			bucket.OrderCount = 0;
			bucket.FreeCount = 0;
			bucket.EntryCount = 0;
			Array.Clear(bucket.ChannelEntries, 0, _slotChannelCount);
			if (ReferenceEquals(_slotStagingBucket, bucket)) _slotStagingBucket = null;
			_slotBucketPool.Add(bucket);
		}

		private void SettleStagedCounts(SlotBucket bucket)
		{
			for (int c = 0; c < _slotChannelCount; c++)
				_slotChannels[c].Staged -= bucket.ChannelEntries[c];
		}



		private void InsertInOrder(SlotBucket bucket, int shape)
		{
			if (bucket.FreeCount > 0)
			{
				bucket.Order[bucket.Free[--bucket.FreeCount]] = shape;
				return;
			}
			bucket.Order[bucket.OrderCount++] = shape;
		}

		private int AppendEntry(SlotBucket bucket, int shape, int tail, in SlotEntry entry)
		{
			if (bucket.EntryCount == bucket.Entries.Length) Array.Resize(ref bucket.Entries, bucket.EntryCount * 2);
			int index = bucket.EntryCount++;
			bucket.Entries[index] = entry;
			bucket.Entries[index].Next = -1;
			if (tail >= 0) bucket.Entries[tail].Next = index;
			else
			{
				bucket.Head[shape] = index;
				InsertInOrder(bucket, shape);
			}
			return index;
		}








		private void StageSlot(IBlendChannel channel, SkinnedMeshRenderer smr, int blendIndex, long key,
			float scaled, FaceRegion region, WithinChannelOperation op)
		{
			if (_slotShapes == null) EnsureSlotStore();

			int c;
			if (ReferenceEquals(channel, _slotLastChannel))
			{
				c = _slotLastChannelIndex;
			}
			else
			{
				c = AddSlotChannel(channel);
				_slotLastChannel = channel;
				_slotLastChannelIndex = c;
			}
			if (_slotChannels[c].FrameStamp != _slotFrameStamp)
			{
				_slotChannels[c].FrameStamp = _slotFrameStamp;
				_frameChannels.Add(channel);
			}

			int bucketKey = ClampedStagingKey;
			var bucket = _slotStagingBucket;
			if (bucket == null || bucket.Key != bucketKey) bucket = SlotBucketFor(bucketKey);

			if (!_slotShapeIndex.TryGetValue(key, out int s)) s = AddSlotShape(key, smr, blendIndex);

			var entries = bucket.Entries;
			int first = -1, last = -1, tail = -1;
			for (int p = bucket.Head[s]; p >= 0; p = entries[p].Next)
			{
				tail = p;
				if (entries[p].Channel != c) continue;
				if (first < 0) first = p;
				last = p;
			}

			byte regionByte = (byte)region;
			if (first < 0)
			{
				var entry = new SlotEntry
				{
					Channel = c,
					Value = scaled,
					Peak = scaled,
					StampOrdinal = _stampOrdinal,
					StampTime = _stampTime,
					Region = regionByte,
					Flags = op == WithinChannelOperation.Add ? SlotFirstAdd : (byte)0,
				};
				AppendEntry(bucket, s, tail, entry);
				bucket.ChannelEntries[c]++;
				_slotChannels[c].Staged++;
				return;
			}

			entries[first].Value = op == WithinChannelOperation.Add ? entries[first].Value + scaled : scaled;
			if (_stampOrdinal >= entries[first].StampOrdinal)
			{
				entries[first].StampOrdinal = _stampOrdinal;
				entries[first].StampTime = _stampTime;
			}
			if (entries[last].Region == regionByte)
			{
				if (scaled > entries[last].Peak) entries[last].Peak = scaled;
				return;
			}



			var continued = new SlotEntry
			{
				Channel = c,
				Peak = scaled,
				Region = regionByte,
				Flags = SlotContinuation,
			};
			AppendEntry(bucket, s, tail, continued);
			bucket.ChannelEntries[c]++;
			_slotChannels[c].Staged++;
		}


		private void RestageEntry(SlotBucket bucket, int s, in SlotEntry source)
		{
			int c = source.Channel;
			var entries = bucket.Entries;
			int first = -1, last = -1, tail = -1;
			for (int p = bucket.Head[s]; p >= 0; p = entries[p].Next)
			{
				tail = p;
				if (entries[p].Channel != c) continue;
				if (first < 0) first = p;
				last = p;
			}

			if (first < 0)
			{
				AppendEntry(bucket, s, tail, source);
				bucket.ChannelEntries[c]++;
				_slotChannels[c].Staged++;
				return;
			}

			if ((source.Flags & SlotContinuation) == 0)
			{
				entries[first].Value = (source.Flags & SlotFirstAdd) != 0 ? entries[first].Value + source.Value : source.Value;
				if (source.StampOrdinal >= entries[first].StampOrdinal)
				{
					entries[first].StampOrdinal = source.StampOrdinal;
					entries[first].StampTime = source.StampTime;
				}
			}
			if (entries[last].Region == source.Region)
			{
				if (source.Peak > entries[last].Peak) entries[last].Peak = source.Peak;
				return;
			}
			var continued = new SlotEntry
			{
				Channel = c,
				Peak = source.Peak,
				Region = source.Region,
				Flags = SlotContinuation,
			};
			AppendEntry(bucket, s, tail, continued);
			bucket.ChannelEntries[c]++;
			_slotChannels[c].Staged++;
		}











		private void BeginSlotStagingFrame(int firstLiveKey, int outputTicks)
		{
			_slotFrameStamp++;

			if (_slotsActive)
			{
				for (int i = _slotBuckets.Count - 1; i >= 0; i--)
				{
					var bucket = _slotBuckets[i];
					if (bucket.Key >= firstLiveKey) continue;
					SettleStagedCounts(bucket);
					ReleaseSlotBucket(bucket);
					_slotBuckets.RemoveAt(i);
				}
			}

			bool wanted = UseShapeSlots;
			if (wanted == _slotsActive)
			{
				_slotSwitchWait = 0f;
				return;
			}

			bool nothingStaged = _slotsActive ? _slotBuckets.Count == 0 : _shapeBuckets.Count == 0;
			if (outputTicks == 1 && nothingStaged)
			{
				SwitchSlotMode(wanted);
				return;
			}

			_slotSwitchWait += _timeProvider.DeltaTime;
			if (_slotSwitchWait < SlotSwitchMaxWait) return;

			SwitchSlotMode(wanted);
			if (_verbose)
				Debug.Log("[FaceCue] Shape slot mode switched without a clean frame: no frame in the last " +
				          SlotSwitchMaxWait.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) +
				          " s resolved a single output tick with nothing staged, so staged contributions were dropped.", this);
		}


		private void SwitchSlotMode(bool toSlots)
		{
			if (toSlots)
			{
				if (_shapeBuckets.Count > 0)
				{
					foreach (var kvp in _shapeBuckets) ReleaseShapeBucket(kvp.Value);
					_shapeBuckets.Clear();
				}
				if (_carryShapes != null)
				{
					ReleaseShapeBucket(_carryShapes);
					_carryShapes = null;
				}
			}
			else
			{
				ResetSlotStore();
			}
			_slotsActive = toSlots;
			_slotSwitchWait = 0f;
		}


		private void ResetSlotStore()
		{
			if (_slotShapes == null) return;

			for (int i = 0; i < _slotBuckets.Count; i++) ReleaseSlotBucket(_slotBuckets[i]);
			_slotBuckets.Clear();
			_slotStagingBucket = null;
			_slotOpenBucket = null;
			_slotBucketOpen = false;

			_slotShapeIndex.Clear();
			Array.Clear(_slotShapes, 0, _slotShapeCount);
			_slotShapeCount = 0;
			Array.Clear(_slotRenderers, 0, _slotRendererCount);
			_slotRendererCount = 0;

			_slotChannelIndex.Clear();
			Array.Clear(_slotChannelRefs, 0, _slotChannelCount);
			Array.Clear(_slotChannels, 0, _slotChannelCount);
			_slotChannelCount = 0;
			_slotChannelFreeCount = 0;
			_slotLastChannel = null;

			_slotCount = 0;
			_slotWalkCount = 0;
			_slotReadingCount = 0;
			_slotIncomingCount = 0;

			_slotSkipPrimed = false;
			_slotSeenClaims.Clear();
			_slotSeenSampled.Clear();
			_slotSeenBlender = null;
		}




		private void FlushSlotStore()
		{
			if (!_slotsActive)
			{
				_slotSwitchWait = 0f;
				return;
			}

			if (_slotBuckets.Count > 1) _slotBuckets.Sort(CompareSlotBuckets);
			for (int b = 0; b < _slotBuckets.Count; b++)
			{
				var bucket = _slotBuckets[b];
				var entries = bucket.Entries;
				for (int pos = 0; pos < bucket.OrderCount; pos++)
				{
					int s = bucket.Order[pos];
					if (s < 0) continue;
					ref var shape = ref _slotShapes[s];
					if (!_contributions.TryGetValue(shape.Key, out var dst))
					{
						dst = RentContributionList();
						_contributions[shape.Key] = dst;
					}
					var smr = _slotRenderers[shape.Renderer];
					for (int p = bucket.Head[s]; p >= 0; p = entries[p].Next)
					{
						var e = entries[p];
						float value = e.Value;
						var op = (e.Flags & SlotFirstAdd) != 0 ? WithinChannelOperation.Add : WithinChannelOperation.Replace;
						if ((e.Flags & SlotContinuation) != 0)
						{

							op = WithinChannelOperation.Replace;
							for (int q = bucket.Head[s]; q >= 0; q = entries[q].Next)
							{
								if (entries[q].Channel != e.Channel) continue;
								value = entries[q].Value;
								break;
							}
						}
						dst.Add(new Contribution(smr, shape.BlendIndex, value, e.Peak, (FaceRegion)e.Region,
							_slotChannelRefs[e.Channel], op, e.StampOrdinal, e.StampTime));
					}
				}
			}

			ResetSlotStore();
			_slotsActive = false;
			_slotSwitchWait = 0f;
		}

		private static readonly Comparison<SlotBucket> CompareSlotBuckets = (a, b) => a.Key.CompareTo(b.Key);



		private void ClearSlotChannel(IBlendChannel channel)
		{
			if (_slotShapes == null || !_slotChannelIndex.TryGetValue(channel, out int c)) return;

			for (int b = 0; b < _slotBuckets.Count; b++)
			{
				var bucket = _slotBuckets[b];
				if (bucket.ChannelEntries[c] == 0) continue;
				var entries = bucket.Entries;
				for (int pos = 0; pos < bucket.OrderCount; pos++)
				{
					int s = bucket.Order[pos];
					if (s < 0) continue;
					int prev = -1;
					for (int p = bucket.Head[s]; p >= 0; p = entries[p].Next)
					{
						if (entries[p].Channel != c)
						{
							prev = p;
							continue;
						}
						if (prev < 0) bucket.Head[s] = entries[p].Next;
						else entries[prev].Next = entries[p].Next;
					}
					if (bucket.Head[s] >= 0) continue;

					bucket.Order[pos] = -1;
					bucket.Free[bucket.FreeCount++] = pos;
					_slotPositionsEmptied++;
				}
				bucket.ChannelEntries[c] = 0;
			}

			for (int i = 0; i < _slotWalkCount; i++)
			{
				int s = _slotWalk[i];
				if (s < 0) continue;
				ref var shape = ref _slotShapes[s];
				int write = shape.Start;
				for (int j = shape.Start, end = shape.Start + shape.Count; j < end; j++)
				{
					if (_slots[j].Channel == c) continue;
					if (write != j) _slots[write] = _slots[j];
					write++;
				}

				if (write - shape.Start != shape.Count)
				{
					shape.Changed = true;
				}
				shape.Count = write - shape.Start;

				int before = -1;
				for (int x = shape.Readings; x >= 0; x = _slotReadings[x].Next)
				{
					if (_slotReadings[x].Channel != c)
					{
						before = x;
						continue;
					}
					shape.Changed = true;
					if (before < 0) shape.Readings = _slotReadings[x].Next;
					else _slotReadings[before].Next = _slotReadings[x].Next;
				}
				if (shape.Count == 0 && shape.Readings < 0) _slotWalk[i] = -1;
			}

			_slotChannels[c].Staged = 0;
			_slotChannels[c].Held = 0;
			ReleaseSlotChannel(c);
		}



		private void DiscardSlotBucket(int key, int rescueKey)
		{
			var bucket = FindSlotBucket(key);
			if (bucket == null) return;

			_slotBuckets.Remove(bucket);
			SettleStagedCounts(bucket);
			SlotBucket rescue = null;
			var entries = bucket.Entries;
			for (int pos = 0; pos < bucket.OrderCount; pos++)
			{
				int s = bucket.Order[pos];
				if (s < 0) continue;
				for (int p = bucket.Head[s]; p >= 0; p = entries[p].Next)
				{
					if (_slotChannels[entries[p].Channel].FrameStamp == _slotFrameStamp) continue;
					if (rescue == null) rescue = SlotBucketFor(rescueKey);
					RestageEntry(rescue, s, entries[p]);
				}
			}
			ReleaseSlotBucket(bucket);
		}









		private void ApplySlotBucket(int bucketKey)
		{
			if (_slotShapes == null) EnsureSlotStore();

			var bucket = FindSlotBucket(bucketKey);
			if (bucket != null) _slotBuckets.Remove(bucket);
			else bucket = RentSlotBucket(bucketKey);
			if (ReferenceEquals(_slotStagingBucket, bucket)) _slotStagingBucket = null;
			_slotOpenBucket = bucket;
			_slotBucketOpen = true;
			_slotApplyStamp++;

			var shapes = _slotShapes;
			var channels = _slotChannels;
			var present = bucket.ChannelEntries;
			var previous = _slots;
			var readings = _slotReadings;
			int frame = _slotFrameStamp;



			for (int i = 0; i < _slotWalkCount; i++)
			{
				int s = _slotWalk[i];
				if (s < 0) continue;
				if (bucket.Head[s] >= 0) continue;

				ref var shape = ref shapes[s];
				bool kept = false;
				for (int j = shape.Start, end = shape.Start + shape.Count; j < end && !kept; j++)
				{
					int c = previous[j].Channel;
					kept = present[c] == 0 && channels[c].FrameStamp == frame;
				}
				for (int x = shape.Readings; x >= 0 && !kept; x = readings[x].Next)
				{
					int c = readings[x].Channel;
					kept = present[c] == 0 && channels[c].FrameStamp == frame;
				}
				if (kept)
				{
					InsertInOrder(bucket, s);
					shape.ApplyStamp = _slotApplyStamp;
				}
			}


			if (_compositeFrameActive && _frameSampled.Count > 0)
			{
				for (int i = 0; i < _frameSampled.Count; i++)
				{
					var pair = _frameSampled[i];
					var reading = pair.Value;
					if (!_slotShapeIndex.TryGetValue(pair.Key, out int s))
					{
						s = AddSlotShape(pair.Key, reading.Smr, reading.BlendIndex);
						shapes = _slotShapes;
					}
					ref var shape = ref shapes[s];
					if (bucket.Head[s] < 0 && shape.ApplyStamp != _slotApplyStamp)
					{
						InsertInOrder(bucket, s);
						shape.ApplyStamp = _slotApplyStamp;
					}
					var entry = new SlotEntry
					{
						Channel = AddSlotChannel(reading.Channel),
						Value = reading.Value,
						Peak = reading.Value,
						Region = (byte)reading.Region,
						Flags = SlotReading,
						Next = -1,
					};
					channels = _slotChannels;
					present = bucket.ChannelEntries;
					AppendReading(ref _slotIncoming, ref _slotIncomingCount, ref shape.Incoming, entry);
				}
			}

			int needed = bucket.EntryCount + _slotCount + _slotReadingCount + _slotIncomingCount;
			if (_slotsBack.Length < needed)
			{
				int capacity = _slotsBack.Length;
				while (capacity < needed) capacity *= 2;
				_slotsBack = new SlotEntry[capacity];
			}

			for (int c = 0; c < _slotChannelCount; c++) channels[c].Held = 0;

			var packed = _slotsBack;
			var walk = _slotWalkBack;
			var entries = bucket.Entries;
			var incoming = _slotIncoming;
			int n = 0, m = 0;
			for (int pos = 0; pos < bucket.OrderCount; pos++)
			{
				int s = bucket.Order[pos];
				if (s < 0) continue;

				ref var shape = ref shapes[s];
				int start = n;
				for (int p = bucket.Head[s]; p >= 0; p = entries[p].Next)
				{
					packed[n] = entries[p];
					channels[packed[n].Channel].Held++;
					n++;
				}
				for (int j = shape.Start, end = shape.Start + shape.Count; j < end; j++)
				{
					int c = previous[j].Channel;
					if (present[c] != 0 || channels[c].FrameStamp != frame)
					{
						continue;
					}
					packed[n++] = previous[j];
					channels[c].Held++;
				}
				for (int x = shape.Readings; x >= 0; x = readings[x].Next)
				{
					int c = readings[x].Channel;
					if (present[c] != 0 || channels[c].FrameStamp != frame) continue;
					packed[n++] = readings[x];
					channels[c].Held++;
				}
				for (int x = shape.Incoming; x >= 0; x = incoming[x].Next)
				{
					packed[n] = incoming[x];
					channels[packed[n].Channel].Held++;
					n++;
				}

				if (!shape.Changed)
					shape.Changed = (shape.Readings >= 0 && !ReadingLeavesShapeCleanForHarness)
					                || RangeChanged(previous, shape.Start, shape.Count, packed, start, n - start);
				shape.Start = start;
				shape.Count = n - start;
				shape.Readings = -1;
				shape.Incoming = -1;
				walk[m++] = s;
			}


			for (int i = 0; i < _slotWalkCount; i++)
			{
				int s = _slotWalk[i];
				if (s < 0) continue;
				ref var shape = ref shapes[s];
				if (bucket.Head[s] >= 0 || shape.ApplyStamp == _slotApplyStamp) continue;
				shape.Count = 0;
				shape.Readings = -1;
				shape.Changed = true;
			}

			_slotsBack = _slots;
			_slots = packed;
			_slotCount = n;
			_slotWalkBack = _slotWalk;
			_slotWalk = walk;
			_slotWalkCount = m;
			_slotReadingCount = 0;
			_slotIncomingCount = 0;


			for (int c = 0; c < _slotChannelCount; c++)
			{
				channels[c].Staged -= present[c];
				if (channels[c].Held == 0 && channels[c].Staged == 0 && channels[c].FrameStamp != frame
				    && _slotChannelRefs[c] != null)
					ReleaseSlotChannel(c);
			}
		}



		private static bool RangeChanged(SlotEntry[] before, int beforeStart, int beforeCount, SlotEntry[] after, int afterStart, int afterCount)
		{
			if (beforeCount != afterCount) return true;
			for (int i = 0; i < afterCount; i++)
			{
				ref var a = ref before[beforeStart + i];
				ref var b = ref after[afterStart + i];
				if (a.Channel != b.Channel || a.Region != b.Region || a.Flags != b.Flags) return true;
				if (BitConverter.SingleToInt32Bits(a.Value) != BitConverter.SingleToInt32Bits(b.Value)) return true;
			}
			return false;
		}

		private static void AppendReading(ref SlotEntry[] buffer, ref int count, ref int head, in SlotEntry entry)
		{
			if (count == buffer.Length) Array.Resize(ref buffer, count * 2);
			int index = count++;
			buffer[index] = entry;
			buffer[index].Next = -1;
			if (head < 0)
			{
				head = index;
				return;
			}
			int tail = head;
			while (buffer[tail].Next >= 0) tail = buffer[tail].Next;
			buffer[tail].Next = index;
		}

		private void EndSlotBucket()
		{
			_slotBucketOpen = false;
			var bucket = _slotOpenBucket;
			_slotOpenBucket = null;
			if (bucket == null) return;

			ReleaseSlotBucket(bucket);
		}









		private void ResolveSlots()
		{
			if (_slotWalkCount == 0)
			{


				if (_regionScopeConfig.AnyPerRegion)
				{
					if (OutputTicksForResolve > 0)
						_presenceGate.DecayAll(GateSettings, OutputTickDelta, OutputTicksForResolve);
					else
						_presenceGate.DecayAll(GateSettings, _timeProvider.DeltaTime);
				}
				_lastRegionUsagesHeld.Clear();
				return;
			}

			try
			{
				var channels = _slotChannels;
				var refs = _slotChannelRefs;
				bool anyOverride = false;
				for (int c = 0; c < _slotChannelCount; c++)
				{
					var channel = refs[c];
					if (channel == null) continue;
					var mode = channel.Mode;
					channels[c].Mode = mode;
					channels[c].CountsForUsage = (mode == CrossChannelMode.Blend || mode == CrossChannelMode.Sampled)
						&& !(channel is BlendChannel blend && !blend.CountsForRegionPresence);
					if (mode == CrossChannelMode.Override && channels[c].Held > 0) anyOverride = true;
				}

				bool sampling = !_suppressSampledChannels && _sampledChannels.Count > 0 && !_compositeFrameActive;
				bool anyPerRegion = _regionScopeConfig.AnyPerRegion;

#if FACECUE_PROFILERMARKERS
				using (s_MarkerScanOverrides.Auto())
#endif
				{
					if (anyOverride && (sampling || anyPerRegion)) ScanSlotOverrides();
					if (sampling)
					{
#if FACECUE_PROFILERMARKERS
						using (s_MarkerSample.Auto())
#endif
						{
							for (int i = 0; i < _sampledChannels.Count; i++)
							{
								var ch = _sampledChannels[i];
								if (ch == null) continue;
								SampleSlotChannel(ch, i);
							}
						}

						channels = _slotChannels;
						refs = _slotChannelRefs;
					}
				}

				if (anyPerRegion)
				{
#if FACECUE_PROFILERMARKERS
					using (s_MarkerRegionUsage.Auto())
#endif
					{
						ComputeSlotRegionUsages();

						_lastRegionUsagesHeld.Clear();
						foreach (var kvp in _regionUsages)
							_lastRegionUsagesHeld[kvp.Key] = kvp.Value;
						if (OutputTicksForResolve > 0)
							_presenceGate.Tick(_regionUsages, GateSettings, OutputTickDelta, OutputTicksForResolve);
						else
							_presenceGate.Tick(_regionUsages, GateSettings, _timeProvider.DeltaTime);
					}
				}


				bool skip = SkipCleanShapes;
				bool allDirty = false, anyChannelDirty = false;
				int claimRegions = 0;
				if (skip) allDirty = TakeSkipBaselines(out anyChannelDirty, out claimRegions);
				else _slotSkipPrimed = false;
				bool perShapeTest = claimRegions != 0 || anyPerRegion || anyChannelDirty;

#if FACECUE_PROFILERMARKERS
				using (s_MarkerResolve.Auto())
#endif
				{
					var shapes = _slotShapes;
					var slots = _slots;
					var readings = _slotReadings;
					var totals = _slotTotals;
					var capture = DisplaySmoothingCapture;
					for (int i = 0; i < _slotWalkCount; i++)
					{
						ref var shape = ref shapes[_slotWalk[i]];
						int start = shape.Start;
						int end = start + shape.Count;

						if (_contentStampCapture)
						{
							for (int j = start; j < end; j++) CollectSlotStamp(slots[j]);
							for (int x = shape.Readings; x >= 0; x = readings[x].Next) CollectSlotStamp(readings[x]);
						}

						var smr = _slotRenderers[shape.Renderer];
						if (!_workingRig.Weights.IsThere(smr)) continue;



						bool clean = false;
						if (skip && !allDirty && !shape.Changed && end > start)
						{
							clean = true;
							if (perShapeTest)
							{
								int held = slots[start].Region;
								if (((claimRegions >> held) & 1) != 0
								    || (anyPerRegion && _regionScopeConfig.GetForRegion((FaceRegion)held) == BlendUsageScope.PerRegion)
								    || (anyChannelDirty && HoldsDirtyChannel(start, end)))
									clean = false;
							}
							if (CoveredShapesNeverCleanForHarness && SampledCoversAny(shape.WeightSlot)) clean = false;
						}

						float final;
						if (clean)
						{
							final = shape.LastFinal;
							CleanSkipsForHarness++;
						}
						else
						{
							totals.Clear();
							bool isOverride = false;
							float overrideValue = 0f;
							for (int j = start; j < end; j++)
							{
								byte flags = slots[j].Flags;
								if ((flags & SlotContinuation) != 0) continue;
								int c = slots[j].Channel;
								if (channels[c].Mode == CrossChannelMode.Override)
								{

									if (!isOverride)
									{
										isOverride = true;
										overrideValue = slots[j].Value;
									}
									continue;
								}
								if ((flags & SlotReading) != 0) AddReadingTotal(totals, refs[c], slots[j].Value);
								else totals.Add(new ChannelTotal(refs[c], slots[j].Value));
							}
							for (int x = shape.Readings; x >= 0; x = readings[x].Next)
							{
								int c = readings[x].Channel;
								if (channels[c].Mode == CrossChannelMode.Override)
								{
									if (!isOverride)
									{
										isOverride = true;
										overrideValue = readings[x].Value;
									}
									continue;
								}
								AddReadingTotal(totals, refs[c], readings[x].Value);
							}

							if (isOverride)
							{
								final = overrideValue;
							}
							else
							{
								var region = (FaceRegion)slots[start].Region;
								var shapeScope = _regionScopeConfig.GetForRegion(region);
								bool perRegion = shapeScope == BlendUsageScope.PerRegion;
								var input = new BlendInput(
									totals, region, _outputClampMax,
									shapeScope, _blendUsageCombine,
									perRegion ? _presenceGate.Peers : null,
									_regionGateMode,
									shape.Key,
									_claims.Count > 0 ? _claims : null,
									_claimCombine);
#if FACECUE_PROFILERMARKERS
								s_MarkerBlend.Begin();
#endif
								final = _blendshapeBlender.Blend(input);
#if FACECUE_PROFILERMARKERS
								s_MarkerBlend.End();
#endif
							}

							final = Mathf.Clamp(final, 0f, _outputClampMax);
							shape.LastFinal = final;
							if (skip) shape.Changed = false;
						}


#if FACECUE_PROFILERMARKERS
						using (s_MarkerSmrWrite.Auto())
#endif
						{
							_workingRig.Weights.Set(shape.WeightSlot, final);
						}
						NoteShapeWritten(shape.WeightSlot, shape.Key, smr, shape.BlendIndex, final);
						if (capture != null)
							capture[shape.Key] = new FacialDisplaySmoothing.ShapeWrite
							{
								Smr = smr,
								BlendIndex = shape.BlendIndex,
								WeightSlot = shape.WeightSlot,
								Weight = final
							};
					}
				}
			}
			finally
			{
				_overrideShapes.Clear();
				_regionUsages.Clear();
			}
		}



		[BackstrokeArabesqueEntablatureMetope(nameof(TychoTerroir))] private const string s_caprioleGargouillade = "(c) 2026 Christos Nasioutzikis.";
		private bool TakeSkipBaselines(out bool anyChannelDirty, out int claimRegions)
		{

			bool all = !_slotSkipPrimed;
			_slotSkipPrimed = true;

			var scope = _regionScopeConfig;
			if (BitConverter.SingleToInt32Bits(_slotSeenClamp) != BitConverter.SingleToInt32Bits(_outputClampMax)
			    || _slotSeenScope.LowerScope != scope.LowerScope || _slotSeenScope.MidScope != scope.MidScope
			    || _slotSeenScope.UpperScope != scope.UpperScope
			    || _slotSeenCombine != _blendUsageCombine || _slotSeenClaimCombine != _claimCombine
			    || _slotSeenGateMode != _regionGateMode || !ReferenceEquals(_slotSeenBlender, _blendshapeBlender))
			{
				all = true;
				_slotSeenClamp = _outputClampMax;
				_slotSeenScope = scope;
				_slotSeenCombine = _blendUsageCombine;
				_slotSeenClaimCombine = _claimCombine;
				_slotSeenGateMode = _regionGateMode;
				_slotSeenBlender = _blendshapeBlender;
			}


			int live = !_suppressSampledChannels ? _sampledChannels.Count : 0;
			bool sameSampled = _slotSeenSampled.Count == live;
			for (int i = 0; i < live && sameSampled; i++)
				sameSampled = ReferenceEquals(_slotSeenSampled[i], _sampledChannels[i]);
			if (!sameSampled)
			{
				all = true;
				_slotSeenSampled.Clear();
				for (int i = 0; i < live; i++) _slotSeenSampled.Add(_sampledChannels[i]);
			}

			anyChannelDirty = false;
			var channels = _slotChannels;
			var refs = _slotChannelRefs;
			for (int c = 0; c < _slotChannelCount; c++)
			{
				var channel = refs[c];
				if (channel == null) continue;
				var profile = channel.Profile;
				bool crowds = channel is BlendChannel own && own.CrowdsByShare;
				ref var state = ref channels[c];
				bool same = state.Seen && state.SeenMode == state.Mode && state.SeenCrowds == crowds
					&& SameProfile(state.SeenProfile, profile);
				state.Dirty = !same;
				if (same) continue;
				state.Seen = true;
				state.SeenMode = state.Mode;
				state.SeenCrowds = crowds;
				state.SeenProfile = profile;
				anyChannelDirty = true;
			}


			claimRegions = 0;
			if (!SameClaims(_claims, _slotSeenClaims))
			{
				for (int i = 0; i < _slotSeenClaims.Count; i++) claimRegions |= 1 << (int)_slotSeenClaims[i].Region;
				for (int i = 0; i < _claims.Count; i++) claimRegions |= 1 << (int)_claims[i].Region;
				_slotSeenClaims.Clear();
				_slotSeenClaims.AddRange(_claims);
			}
			return all;
		}


		private static bool SameProfile(in ChannelRegionProfile a, in ChannelRegionProfile b)
		{
			return a.Mode == b.Mode
				&& BitConverter.SingleToInt32Bits(a.UpperMin) == BitConverter.SingleToInt32Bits(b.UpperMin)
				&& BitConverter.SingleToInt32Bits(a.UpperMax) == BitConverter.SingleToInt32Bits(b.UpperMax)
				&& BitConverter.SingleToInt32Bits(a.MidMin) == BitConverter.SingleToInt32Bits(b.MidMin)
				&& BitConverter.SingleToInt32Bits(a.MidMax) == BitConverter.SingleToInt32Bits(b.MidMax)
				&& BitConverter.SingleToInt32Bits(a.LowerMin) == BitConverter.SingleToInt32Bits(b.LowerMin)
				&& BitConverter.SingleToInt32Bits(a.LowerMax) == BitConverter.SingleToInt32Bits(b.LowerMax)
				&& BitConverter.SingleToInt32Bits(a.UpperAdditive) == BitConverter.SingleToInt32Bits(b.UpperAdditive)
				&& BitConverter.SingleToInt32Bits(a.MidAdditive) == BitConverter.SingleToInt32Bits(b.MidAdditive)
				&& BitConverter.SingleToInt32Bits(a.LowerAdditive) == BitConverter.SingleToInt32Bits(b.LowerAdditive)
				&& BitConverter.SingleToInt32Bits(a.UpperYield) == BitConverter.SingleToInt32Bits(b.UpperYield)
				&& BitConverter.SingleToInt32Bits(a.MidYield) == BitConverter.SingleToInt32Bits(b.MidYield)
				&& BitConverter.SingleToInt32Bits(a.LowerYield) == BitConverter.SingleToInt32Bits(b.LowerYield);
		}


		private static bool SameClaims(List<RegionClaim> a, List<RegionClaim> b)
		{
			if (a.Count != b.Count) return false;
			for (int i = 0; i < a.Count; i++)
			{
				if (!ReferenceEquals(a[i].Claimant, b[i].Claimant) || a[i].Region != b[i].Region) return false;
				if (BitConverter.SingleToInt32Bits(a[i].StrengthInSet) != BitConverter.SingleToInt32Bits(b[i].StrengthInSet)) return false;
				if (BitConverter.SingleToInt32Bits(a[i].StrengthOutOfSet) != BitConverter.SingleToInt32Bits(b[i].StrengthOutOfSet)) return false;
				if (!ReferenceEquals(a[i].KeySet, b[i].KeySet)) return false;
			}
			return true;
		}

		private bool HoldsDirtyChannel(int start, int end)
		{
			var slots = _slots;
			var channels = _slotChannels;
			for (int j = start; j < end; j++)
				if (channels[slots[j].Channel].Dirty) return true;
			return false;
		}



		private static void AddReadingTotal(List<ChannelTotal> totals, IBlendChannel channel, float value)
		{
			for (int i = 0; i < totals.Count; i++)
			{
				if (!ReferenceEquals(totals[i].Channel, channel)) continue;
				totals[i] = new ChannelTotal(channel, value);
				return;
			}
			totals.Add(new ChannelTotal(channel, value));
		}

		private void CollectSlotStamp(in SlotEntry entry)
		{
			if ((entry.Flags & SlotContinuation) != 0) return;
			var channel = _slotChannelRefs[entry.Channel];
			if (channel == null) return;
			if (!_shapeStampsCur.TryGetValue(channel.Id, out var s) || entry.StampOrdinal >= s.Ordinal)
				_shapeStampsCur[channel.Id] = new ContentStamp(entry.StampOrdinal, entry.StampTime);
		}

		private void ScanSlotOverrides()
		{
			var shapes = _slotShapes;
			var slots = _slots;
			var channels = _slotChannels;
			for (int i = 0; i < _slotWalkCount; i++)
			{
				ref var shape = ref shapes[_slotWalk[i]];
				for (int j = shape.Start, end = shape.Start + shape.Count; j < end; j++)
				{
					if (channels[slots[j].Channel].Mode != CrossChannelMode.Override) continue;
					_overrideShapes.Add(shape.Key);
					break;
				}
			}
		}



		private void SampleSlotChannel(IBlendChannel channel, int index)
		{
			int c = -1;
			for (int i = 0; i < _slotWalkCount; i++)
			{
				int s = _slotWalk[i];
				ref var shape = ref _slotShapes[s];
				if (_overrideShapes.Contains(shape.Key)) continue;
				if (shape.Count == 0) continue;
				var smr = _slotRenderers[shape.Renderer];
				if (!_workingRig.Weights.IsThere(smr)) continue;

				if (!SampledCovers(shape.WeightSlot, index)) continue;
				if (!TakeReading(shape.WeightSlot, out float current)) continue;

				if (c < 0)
				{
					c = AddSlotChannel(channel);
					var mode = channel.Mode;
					_slotChannels[c].Mode = mode;
					_slotChannels[c].CountsForUsage = (mode == CrossChannelMode.Blend || mode == CrossChannelMode.Sampled)
						&& !(channel is BlendChannel blend && !blend.CountsForRegionPresence);
				}
				var reading = new SlotEntry
				{
					Channel = c,
					Value = current,
					Peak = current,
					Region = _slots[shape.Start].Region,
					Flags = SlotReading,
				};
				AppendReading(ref _slotReadings, ref _slotReadingCount, ref shape.Readings, reading);
				_sampledReadings++;
				if (!ReadingLeavesShapeCleanForHarness) shape.Changed = true;
			}
		}


		internal int CleanSkipsForHarness { get; private set; }


		internal bool CoveredShapesNeverCleanForHarness { get; set; }

		internal bool ReadingLeavesShapeCleanForHarness { get; set; }



		private void SampleSlotsAtFrameEntry(int firstBucketKey, int bucketCount)
		{
			if (_slotShapes == null) return;

			_sampleUnionScratch.Clear();
			for (int b = 0; b <= bucketCount; b++)
			{
				if (b < bucketCount)
				{
					var bucket = FindSlotBucket(firstBucketKey + b);
					if (bucket == null) continue;
					var entries = bucket.Entries;
					for (int pos = 0; pos < bucket.OrderCount; pos++)
					{
						int s = bucket.Order[pos];
						if (s < 0) continue;
						ref var shape = ref _slotShapes[s];
						if (!_sampleUnionScratch.Add(shape.Key)) continue;
						int head = bucket.Head[s];
						bool isOverride = false;
						for (int p = head; p >= 0 && !isOverride; p = entries[p].Next)
							isOverride = _slotChannelRefs[entries[p].Channel].Mode == CrossChannelMode.Override;
						if (isOverride) continue;
						SampleShapeAtFrameEntry(ref shape, (FaceRegion)entries[head].Region);
					}
				}
				else
				{
					for (int i = 0; i < _slotWalkCount; i++)
					{
						int s = _slotWalk[i];
						if (s < 0) continue;
						ref var shape = ref _slotShapes[s];
						if (!_sampleUnionScratch.Add(shape.Key)) continue;
						if (shape.Count == 0) continue;
						bool isOverride = false;
						for (int j = shape.Start, end = shape.Start + shape.Count; j < end && !isOverride; j++)
							isOverride = _slotChannelRefs[_slots[j].Channel].Mode == CrossChannelMode.Override;
						for (int x = shape.Readings; x >= 0 && !isOverride; x = _slotReadings[x].Next)
							isOverride = _slotChannelRefs[_slotReadings[x].Channel].Mode == CrossChannelMode.Override;
						if (isOverride) continue;
						SampleShapeAtFrameEntry(ref shape, (FaceRegion)_slots[shape.Start].Region);
					}
				}
			}
		}

		private void SampleShapeAtFrameEntry(ref SlotShape shape, FaceRegion region)
		{
			var smr = _slotRenderers[shape.Renderer];
			if (!_workingRig.Weights.IsThere(smr)) return;
			if (!SampledCoversAny(shape.WeightSlot)) return;
			if (!TakeReading(shape.WeightSlot, out float current)) return;

			for (int i = 0; i < _sampledChannels.Count; i++)
			{
				var ch = _sampledChannels[i];
				if (ch == null) continue;
				if (!SampledCovers(shape.WeightSlot, i)) continue;
				_frameSampled.Add(new KeyValuePair<long, Contribution>(shape.Key,
					new Contribution(smr, shape.BlendIndex, current, region, ch, WithinChannelOperation.Replace)));
				_sampledReadings++;
			}
		}



		private void ComputeSlotRegionUsages()
		{
			float maxValue = _outputClampMax;
			if (maxValue <= 0f) maxValue = FacialConstants.CueDriveMaxWeight;

			var shapes = _slotShapes;
			var slots = _slots;
			var readings = _slotReadings;
			bool anyOverride = _overrideShapes.Count > 0;
			for (int i = 0; i < _slotWalkCount; i++)
			{
				ref var shape = ref shapes[_slotWalk[i]];
				if (anyOverride && _overrideShapes.Contains(shape.Key)) continue;

				for (int j = shape.Start, end = shape.Start + shape.Count; j < end; j++) AddSlotUsage(slots[j], maxValue);
				for (int x = shape.Readings; x >= 0; x = readings[x].Next) AddSlotUsage(readings[x], maxValue);
			}
		}

		private void AddSlotUsage(in SlotEntry entry, float maxValue)
		{
			if (!_slotChannels[entry.Channel].CountsForUsage) return;

			float usage = Mathf.Clamp01(entry.Peak / maxValue);
			if (usage <= 0f) return;

			var key = new RegionUsageKey(_slotChannelRefs[entry.Channel], (FaceRegion)entry.Region);
			if (!_regionUsages.TryGetValue(key, out float existing) || usage > existing)
				_regionUsages[key] = usage;
		}
	}
}
