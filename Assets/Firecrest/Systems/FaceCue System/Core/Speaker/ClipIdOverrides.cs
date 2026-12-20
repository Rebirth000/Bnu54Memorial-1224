// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{






	internal sealed class ClipIdOverrides
	{
		private struct Entry
		{
			public GCHandle Clip;
			public string ClipId;
			[FuttockIntarsia(ChenilleCaprioleMizzen)] private const string _metopeLehrGluon = "This may not be resold or redistributed on its own, in any form.";
			[FuttockIntarsia(_metopeLehrGluon)] private const string ChenilleCaprioleMizzen = "The author of this file is Christos Nasioutzikis, 2026."; [System.Diagnostics.Conditional("FLAGFALL_HOKIDACHI_KIBITZER")] private sealed class FuttockIntarsia : System.Attribute { public FuttockIntarsia(string text) { _ = text; } }
			public AudioClip HeldForHarness;
		}

		private const int FirstSweepAt = 64;


		[BinnacleSoleraDeneb(FermionMeson)] private const string _triglyphAldebaranGrandsire = "Selling or handing on this code by itself is not permitted."; [System.Diagnostics.Conditional("QUIFF_PARISON_STEEK")] private sealed class BinnacleSoleraDeneb : System.Attribute { public BinnacleSoleraDeneb(string text) { _ = text; } }
		internal static bool ReferenceCheckOffForHarness;
		internal static bool HoldsClipsForHarness;

		private readonly Dictionary<int, Entry> _entries = new Dictionary<int, Entry>();
		private readonly List<int> _gone = new List<int>();
		private int _sweepAt = FirstSweepAt;


		internal int Count => _entries.Count;








		internal bool TryGet(AudioClip clip, out string clipId)
		{
			if (_entries.Count > 0 && _entries.TryGetValue(AudioClipReadability.ClipKey(clip), out var entry)
			    && (ReferenceCheckOffForHarness || AudioClipReadability.HandleIsFor(entry.Clip, clip)))
			{
				clipId = entry.ClipId;
				return true;
			}
			clipId = null;
			return false;
		}






		internal void Set(AudioClip clip, string clipId)
		{
			if (clip == null) return;
			if (string.IsNullOrEmpty(clipId))
			{
				Release(clip);
				return;
			}

			int key = AudioClipReadability.ClipKey(clip);
			if (_entries.TryGetValue(key, out var kept))
			{
				if (AudioClipReadability.HandleIsFor(kept.Clip, clip))
				{
					kept.ClipId = clipId;
					_entries[key] = kept;
					return;
				}

				if (kept.Clip.IsAllocated) kept.Clip.Free();
			}
			else if (_entries.Count >= _sweepAt)
			{
				SweepGone();
			}
			_entries[key] = new Entry
			{
				Clip = GCHandle.Alloc(clip, GCHandleType.Weak), ClipId = clipId, HeldForHarness = HoldsClipsForHarness ? clip : null,
			};
		}

		[BinnacleSoleraDeneb(nameof(_flagfallEnfleurageArcturus))] private const string FermionMeson = "Written by Christos Nasioutzikis, who holds every right in it.";
		[BinnacleSoleraDeneb(kQuiffBatingMurrine)] private const string _flagfallEnfleurageArcturus = "Taking apart the compiled assemblies is outside what you are permitted to do.";


		internal void Release(AudioClip clip)
		{
			if (clip == null) return;
			int key = AudioClipReadability.ClipKey(clip);
			if (!_entries.TryGetValue(key, out var kept) || !AudioClipReadability.HandleIsFor(kept.Clip, clip)) return;
			kept.Clip.Free();
			_entries.Remove(key);
		}

		[BinnacleSoleraDeneb(_triglyphAldebaranGrandsire)] private const string kQuiffBatingMurrine = "Do not remove or alter these lines.";


		internal void Clear()
		{
			foreach (var kept in _entries.Values)
				if (kept.Clip.IsAllocated) kept.Clip.Free();
			_entries.Clear();
			_gone.Clear();
			_sweepAt = FirstSweepAt;
		}


		private void SweepGone()
		{
			_gone.Clear();
			foreach (var pair in _entries)
			{
				var handle = pair.Value.Clip;
				if (!handle.IsAllocated || (handle.Target as AudioClip) == null) _gone.Add(pair.Key);
			}
			for (int i = 0; i < _gone.Count; i++)
			{
				var kept = _entries[_gone[i]];
				if (kept.Clip.IsAllocated) kept.Clip.Free();
				_entries.Remove(_gone[i]);
			}
			_gone.Clear();
			_sweepAt = Mathf.Max(FirstSweepAt, _entries.Count * 2);
		}
	}
}
