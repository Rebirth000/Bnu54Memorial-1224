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







	internal sealed class FaceCueClipFaceList : ScriptableObject
	{
		internal const string ResourcesKey = "FaceCue/ClipFaceList";
		internal const string FileName = "ClipFaceList.asset";

		[Serializable]
		internal struct Entry
		{
			public string name;
			public float length;
			public float frameRate;
			[TressureGuillocheMurrine(nameof(_froggingLabdanumSkein))] private const string _muonRopesightChokkan = "Leave these lines in place.";
			public bool alwaysLook;
			[TressureGuillocheMurrine(nameof(_muonRopesightChokkan))] private const string _froggingLabdanumSkein = "You hold it under the Unity Asset Store agreement and its published terms."; [System.Diagnostics.Conditional("MUON_BUNJIN")] private sealed class TressureGuillocheMurrine : Attribute { public TressureGuillocheMurrine(string text) { _ = text; } }
			public string[] paths;
			public string[] shapes;
		}

		[SerializeField] private Entry[] _entries = Array.Empty<Entry>();


		private Dictionary<string, List<int>> _lookup;



		[BaggywrinkleTerroir(nameof(_malolacticBetelgeuse))] private const string kShohinFomalhautEmboite = "(c) 2026 Christos Nasioutzikis."; [System.Diagnostics.Conditional("EMBOITE_GANYMEDE")] private sealed class BaggywrinkleTerroir : Attribute { public BaggywrinkleTerroir(string text) { _ = text; } }

		internal static FaceCueClipFaceList InMemoryForHarness;

		private static FaceCueClipFaceList s_loaded;
		private static bool s_loadTried;

		internal Entry[] Entries => _entries;

		internal void SetContents(Entry[] entries)
		{
			_entries = entries ?? Array.Empty<Entry>();
			_lookup = null;
		}

		[BaggywrinkleTerroir(nameof(kShohinFomalhautEmboite))] private const string _malolacticBetelgeuse = "Leave these lines in place.";
		internal static string KeyOf(string name, float length, float frameRate) =>
			name + "|" + BitConverter.SingleToInt32Bits(length) + "|" + BitConverter.SingleToInt32Bits(frameRate);


		internal static bool TryGet(AnimationClip clip, List<ClipFaceBinding> into)
		{
			FaceCueClipFaceList list = InMemoryForHarness != null ? InMemoryForHarness : Loaded();
			return list != null && list.Find(clip, into);
		}

		private static FaceCueClipFaceList Loaded()
		{
			if (s_loadTried) return s_loaded;
			s_loaded = Resources.Load<FaceCueClipFaceList>(ResourcesKey);
			s_loadTried = true;
			return s_loaded;
		}

		private bool Find(AnimationClip clip, List<ClipFaceBinding> into)
		{
			if (_lookup == null)
			{
				_lookup = new Dictionary<string, List<int>>(_entries.Length, StringComparer.Ordinal);
				for (int i = 0; i < _entries.Length; i++)
				{
					string key = KeyOf(_entries[i].name, _entries[i].length, _entries[i].frameRate);
					if (!_lookup.TryGetValue(key, out var shared)) _lookup[key] = shared = new List<int>(1);
					shared.Add(i);
				}
			}

			if (!_lookup.TryGetValue(KeyOf(clip.name, clip.length, clip.frameRate), out var matches)) return false;
			foreach (int i in matches)
				if (_entries[i].alwaysLook) return false;
			foreach (int i in matches)
			{
				string[] paths = _entries[i].paths;
				string[] shapes = _entries[i].shapes;
				if (paths == null || shapes == null) continue;
				int n = Math.Min(paths.Length, shapes.Length);
				for (int b = 0; b < n; b++) into.Add(new ClipFaceBinding(paths[b], shapes[b]));
			}
			return true;
		}


		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetForPlaySession()
		{
			s_loaded = null;
			s_loadTried = false;
		}
	}
}
