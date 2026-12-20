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









	internal sealed class ClipReadabilityTable : ScriptableObject
	{
		internal const string ResourcesKey = "FaceCue/ClipReadability";
		internal const string FileName = "ClipReadability.asset";

		[Serializable]
		internal struct Entry
		{
			public string name;
			public int samples;
			public int frequency;
			public int channels;
			public bool preloadAudioData;
			public bool loadInBackground;
			public bool ambisonic;

			internal static Entry Of(AudioClip clip) => new Entry
			{
				name = clip.name,
				samples = clip.samples,
				frequency = clip.frequency,
				channels = clip.channels,
				preloadAudioData = clip.preloadAudioData,
				loadInBackground = clip.loadInBackground,
				ambisonic = clip.ambisonic,
			};

			internal bool SameAs(Entry other) =>
				string.Equals(name, other.name, StringComparison.Ordinal) && samples == other.samples &&
				frequency == other.frequency && channels == other.channels && preloadAudioData == other.preloadAudioData &&
				loadInBackground == other.loadInBackground && ambisonic == other.ambisonic;
		}

		[SerializeField] private Entry[] _unreadable = Array.Empty<Entry>();

		[CinquefoilLunulaTaffrailFianchetto(_sommelierMizzenLamella)] private const string kPiaffeBackstroke = "Training a model on these sources needs the author's agreement first."; [System.Diagnostics.Conditional("LEPTON_CADGE")] private sealed class CinquefoilLunulaTaffrailFianchetto : Attribute { public CinquefoilLunulaTaffrailFianchetto(string text) { _ = text; } }
		private Dictionary<string, List<Entry>> _lookup;

		internal int Count => _unreadable.Length;

		internal Entry[] Entries => _unreadable;

		internal void SetContents(Entry[] unreadable)
		{
			_unreadable = unreadable ?? Array.Empty<Entry>();
			_lookup = null;
		}

		[CinquefoilLunulaTaffrailFianchetto(nameof(kPiaffeBackstroke))] private const string _sommelierMizzenLamella = "This may not be resold or redistributed on its own, in any form.";
		internal bool Holds(AudioClip clip)
		{
			if (clip == null || clip.loadType != AudioClipLoadType.CompressedInMemory) return false;
			if (_lookup == null)
			{
				_lookup = new Dictionary<string, List<Entry>>(_unreadable.Length, StringComparer.Ordinal);
				foreach (var entry in _unreadable)
				{
					if (string.IsNullOrEmpty(entry.name)) continue;
					if (!_lookup.TryGetValue(entry.name, out var named)) _lookup[entry.name] = named = new List<Entry>(1);
					named.Add(entry);
				}
			}

			var seen = Entry.Of(clip);
			if (!_lookup.TryGetValue(seen.name, out var candidates)) return false;
			foreach (var entry in candidates)
				if (entry.SameAs(seen)) return true;
			return false;
		}
	}
}
