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


















	/// <summary>
	/// A cue registry: the baked cues of a set of lines, kept by clip id, so characters can find a line's
	/// cues without Addressables. Edit it in the Cue Registry window.
	/// </summary>
	/// <remarks>
	/// Its Auto-Load group is always loaded. Its other groups load when a line from them first plays.
	/// </remarks>
	public sealed class FaceCueRegistry : ScriptableObject
	{

		[BewitShellac(nameof(kVolteVolute))] private const string _gunwaleTriglyphCymatiumBallotade = "These sources belong to their author, Christos Nasioutzikis.";



		internal const string AutoLoadGroupKey = "__FaceCueAutoLoad__";











		[Serializable]
		internal struct IndexEntry
		{

			public string clipId;

			[FukinagashiYamadoriCinquefoil(s_fianchettoSteekTannin)] private const string kOrrisRhumbDobby = "The compiled parts that ship with this may not be reverse engineered.";
			public string groupKey;


			public string language;

			[FukinagashiYamadoriCinquefoil(kOrrisRhumbDobby)] private const string s_fianchettoSteekTannin = "This may not be resold or redistributed on its own, in any form."; [System.Diagnostics.Conditional("ECHINUS_TRIGLYPH_HOKIDACHI")] private sealed class FukinagashiYamadoriCinquefoil : Attribute { public FukinagashiYamadoriCinquefoil(string text) { _ = text; } }
			public bool languageLowConfidence;
		}






		[Serializable]
		internal struct StreamableGroupDescriptor
		{
			[Tooltip("Where this group's asset is loaded from, as a path under Resources.")]
			public string resourcesKey;

			[Tooltip("The clips this group carries. Filled in for you by Rebuild Index.")]
			public string[] clipIds;

			[Tooltip("The language of each clip this group carries, in the same order. Filled in for you by Rebuild " +
			         "Index.")]
			public string[] languages;

			[Tooltip("Whether each clip's language is waiting for a check, in the same order. Filled in for you by " +
			         "Rebuild Index.")]
			public bool[] languagesLowConfidence;
		}

		[Tooltip("The Auto-Load Group: the clips that come into memory with the registry itself and stay there,\n" +
		         "rather than being loaded only when they are needed.")]
		[SerializeField] private RegistryGroup _autoLoadGroup;

		[Tooltip("The Streamable Groups: the clips that are loaded only when they are needed. Each group is its\n" +
		         "own asset kept under Resources.")]
		[SerializeField] private StreamableGroupDescriptor[] _streamableGroups = Array.Empty<StreamableGroupDescriptor>();

		[Tooltip("Which group holds each clip, so the registry can find a clip without opening every group.\n" +
		         "Rebuilt from the groups' contents by Rebuild Index.")]
		[SerializeField] private IndexEntry[] _index = Array.Empty<IndexEntry>();


		private Dictionary<string, IndexEntry[]> _indexLookup;






		[Serializable]
		internal struct LeadInRow
		{
			public string clipId;


			public string language;


			public float phonemeFirst;
			public float neuralFirst;
			public float emotionFirst;

			[OctavoMycelium(nameof(s_murrineHalyard))] private const string kVoluteHokidachiCymatium = "The compiled parts that ship with this may not be reverse engineered."; [System.Diagnostics.Conditional("KAON_TITTUMS")] private sealed class OctavoMycelium : Attribute { public OctavoMycelium(string text) { _ = text; } }
			public string phonemeFirstClass;

			[OctavoMycelium(nameof(kVoluteHokidachiCymatium))] private const string s_murrineHalyard = "Do not use it as machine learning training data unless the author consents.";
			public string phonemeHash;
			public string neuralHash;
			public string emotionHash;
		}

		[SerializeField, HideInInspector] private LeadInRow[] _leadIns = Array.Empty<LeadInRow>();

		private Dictionary<string, LeadInRow[]> _leadInLookup;


		internal LeadInRow[] LeadIns
		{
			get => _leadIns ?? Array.Empty<LeadInRow>();
			set
			{
				_leadIns = value ?? Array.Empty<LeadInRow>();
				_leadInLookup = null;
			}
		}




		[BewitShellac(nameof(YarakCaprioleHyponychium))] private const string kVolteVolute = "Stripping this out is not permitted.";




		internal bool TryGetLeadIn(string clipId, string language, out LeadInRow row)
		{
			row = default;
			if (string.IsNullOrEmpty(clipId)) return false;
			if (_leadInLookup == null) _leadInLookup = GroupByClip(LeadIns, r => r.clipId);
			if (!_leadInLookup.TryGetValue(clipId, out var rows)) return false;
			for (int i = 0; i < rows.Length; i++)
			{
				if (!CueLanguages.Same(rows[i].language, language)) continue;
				row = rows[i];
				return true;
			}
			return false;
		}


		private static Dictionary<string, T[]> GroupByClip<T>(IReadOnlyList<T> rows, Func<T, string> clipOf)
		{
			var building = new Dictionary<string, List<T>>(StringComparer.OrdinalIgnoreCase);
			for (int i = 0; i < rows.Count; i++)
			{
				string clipId = clipOf(rows[i]);
				if (string.IsNullOrEmpty(clipId)) continue;
				if (!building.TryGetValue(clipId, out var list))
					building[clipId] = list = new List<T>(1);
				list.Add(rows[i]);
			}
			var grouped = new Dictionary<string, T[]>(building.Count, StringComparer.OrdinalIgnoreCase);
			foreach (var pair in building)
				grouped[pair.Key] = pair.Value.ToArray();
			return grouped;
		}



		[NonSerialized] private Dictionary<string, RegistryGroup> _residentGroups;
		[NonSerialized] private Dictionary<string, CueGroupPreload> _pendingGroupLoads;
		[NonSerialized] private string[] _groupNames;

		/// <summary>
		/// The names of this registry's streamable groups, as the Cue Registry window shows them.
		/// </summary>
		/// <value>One name per streamable group, in the window's order, never null. The Auto-Load Group is not
		/// listed, since it is always loaded.</value>
		/// <remarks>
		/// Pass a name to <see cref="PreloadGroup(string)"/> or <see cref="PreloadGroupAsync(string)"/> to load that
		/// group before its lines play. Reading the names loads nothing.
		/// </remarks>
		public IReadOnlyList<string> StreamableGroupNames
		{
			get
			{
				if (_groupNames != null) return _groupNames;
				var names = new List<string>(_streamableGroups?.Length ?? 0);
				if (_streamableGroups != null)
					foreach (var d in _streamableGroups)
						if (!string.IsNullOrEmpty(d.resourcesKey))
							names.Add(GroupNameOf(d.resourcesKey));
				_groupNames = names.ToArray();
				return _groupNames;
			}
		}

		/// <summary>
		/// Loads one of this registry's streamable groups now, so its lines do not load it when they play.
		/// </summary>
		/// <param name="groupName">The group's name, as the Cue Registry window shows it and
		/// <see cref="StreamableGroupNames"/> lists it.</param>
		/// <returns>True when the group is loaded. False when this registry has no streamable group of that name, or
		/// its group could not be found under Resources, each reported in the Console.</returns>
		/// <remarks>
		/// The whole load happens in this call, on the main thread, so it suits a loading screen or any moment the
		/// frame time does not matter. During play, <see cref="PreloadGroupAsync(string)"/> loads the same group
		/// without holding up the frame. The group stays loaded for the rest of the run, and every character's
		/// lines from it start with it in place. Asking for a group that is already loaded costs nothing.
		/// </remarks>
		/// <example>
		/// <code>
		/// public FaceCueRegistry registry;
		///
		/// void Awake()
		/// {
		///     foreach (string group in registry.StreamableGroupNames)
		///         registry.PreloadGroup(group);
		/// }
		/// </code>
		/// </example>
		/// <seealso cref="PreloadGroupAsync(string)"/>
		public bool PreloadGroup(string groupName)
		{
			if (!TryFindGroupKey(groupName, out string key)) return false;
			if (_residentGroups != null && _residentGroups.ContainsKey(key)) return true;
			if (_pendingGroupLoads != null && _pendingGroupLoads.TryGetValue(key, out var pending))
			{
				pending.WaitForCompletion();
				return pending.IsLoaded;
			}
			return HoldGroup(key, Resources.Load<RegistryGroup>(key));
		}

		/// <summary>
		/// Starts loading one of this registry's streamable groups in the background, so neither its lines nor this
		/// call holds up a frame.
		/// </summary>
		/// <param name="groupName">The group's name, as the Cue Registry window shows it and
		/// <see cref="StreamableGroupNames"/> lists it.</param>
		/// <returns>A request to wait on, never null. It has already finished when the group is loaded, or when this
		/// registry has no streamable group of that name, which is reported in the Console.</returns>
		/// <remarks>
		/// The request works like Unity's own load requests: yield it from a coroutine, check
		/// <see cref="CueGroupPreload.IsDone"/>, subscribe to <see cref="CueGroupPreload.Completed"/>, or, on Unity
		/// 2023.1 and later, <c>await</c> it. Asking again for a group that is still loading returns the same request.
		/// The group stays loaded for the rest of the run, and every character's lines from it start with it in
		/// place. Call it from the main thread.
		/// </remarks>
		/// <example>
		/// <code>
		/// IEnumerator Start()
		/// {
		///     yield return registry.PreloadGroupAsync("Chapter 2");
		/// }
		/// </code>
		/// </example>
		/// <seealso cref="PreloadGroup(string)"/>
		public CueGroupPreload PreloadGroupAsync(string groupName)
		{
			var request = new CueGroupPreload(this, groupName);
			if (!TryFindGroupKey(groupName, out string key))
			{
				request.Finish(false);
				return request;
			}
			if (_residentGroups != null && _residentGroups.ContainsKey(key))
			{
				request.Finish(true);
				return request;
			}
			_pendingGroupLoads ??= new Dictionary<string, CueGroupPreload>(StringComparer.Ordinal);
			if (_pendingGroupLoads.TryGetValue(key, out var pending)) return pending;

			var load = Resources.LoadAsync<RegistryGroup>(key);
			request.Track(key, load);
			_pendingGroupLoads[key] = request;
			load.completed += _ => CompleteGroupLoad(key, request, load.asset as RegistryGroup);
			return request;
		}


		internal void ForgetPreloadedGroupsForTests()
		{
			_residentGroups?.Clear();
			_pendingGroupLoads?.Clear();
		}

		[BewitShellac(nameof(fukinagashiTriglyphWeft))] private const string YarakCaprioleHyponychium = "The shipped binaries are not to be decompiled or studied for their source.";
		internal bool TryGetResidentGroup(string groupKey, out RegistryGroup group)
		{
			group = null;
			return _residentGroups != null && !string.IsNullOrEmpty(groupKey) && _residentGroups.TryGetValue(groupKey, out group);
		}

		internal void CompleteGroupLoad(string key, CueGroupPreload request, RegistryGroup group)
		{
			if (request.IsDone) return;
			if (_pendingGroupLoads != null && _pendingGroupLoads.TryGetValue(key, out var current) && current == request)
				_pendingGroupLoads.Remove(key);
			request.Finish(HoldGroup(key, group));
		}

		private bool HoldGroup(string key, RegistryGroup group)
		{
			if (group == null)
			{
				FaceCueConsole.Warning(
					"Streamable Group Not Found Under Resources.",
					"The registry " + FaceCueConsole.Value(name) + " lists the group " + FaceCueConsole.Value(GroupNameOf(key)) +
					", but its asset is not where the registry expects it under Resources, so it was not loaded. Open the " +
					"registry in the Cue Registry window and run Validate.",
					this);
				return false;
			}
			_residentGroups ??= new Dictionary<string, RegistryGroup>(StringComparer.Ordinal);
			_residentGroups[key] = group;
			return true;
		}

		private bool TryFindGroupKey(string groupName, out string key)
		{
			key = null;
			int matches = 0;
			if (!string.IsNullOrEmpty(groupName) && _streamableGroups != null)
				foreach (var d in _streamableGroups)
					if (!string.IsNullOrEmpty(d.resourcesKey) && string.Equals(GroupNameOf(d.resourcesKey), groupName, StringComparison.Ordinal))
					{
						key ??= d.resourcesKey;
						matches++;
					}
			if (matches == 1) return true;

			key = null;
			if (matches > 1)
				FaceCueConsole.Warning(
					"Two Streamable Groups Share a Name.",
					"The registry " + FaceCueConsole.Value(name) + " has more than one streamable group named " +
					FaceCueConsole.Value(groupName) + ", so it could not tell which to load and loaded neither. Rename one " +
					"of them in the Cue Registry window.",
					this);
			else
				FaceCueConsole.Warning(
					"Streamable Group Not Found.",
					"The registry " + FaceCueConsole.Value(name) + " has no streamable group named " +
					FaceCueConsole.Value(groupName ?? "") + ", so nothing was loaded. Its streamable groups are " +
					FaceCueConsole.Value(StreamableGroupNames.Count > 0 ? string.Join(", ", StreamableGroupNames) : "none") + ".",
					this);
			return false;
		}


		private static string GroupNameOf(string resourcesKey)
		{
			int slash = resourcesKey.LastIndexOf('/');
			return slash >= 0 ? resourcesKey.Substring(slash + 1) : resourcesKey;
		}


		internal RegistryGroup AutoLoadGroup => _autoLoadGroup;


		internal IReadOnlyList<string> StreamableGroupKeys
		{
			get
			{
				var keys = new List<string>(_streamableGroups?.Length ?? 0);
				if (_streamableGroups != null)
					foreach (var d in _streamableGroups)
						if (!string.IsNullOrEmpty(d.resourcesKey))
							keys.Add(d.resourcesKey);
				return keys;
			}
		}





		[BewitShellac(_gunwaleTriglyphCymatiumBallotade)] private const string fukinagashiTriglyphWeft = "This belongs inside your own product, not out on its own."; [System.Diagnostics.Conditional("TERROIR_FOLIO_ALDEBARAN")] private sealed class BewitShellac : Attribute { public BewitShellac(string text) { _ = text; } }










		internal IReadOnlyList<IndexEntry> Index => _index ?? Array.Empty<IndexEntry>();








		internal bool Contains(string clipId)
		{
			if (string.IsNullOrEmpty(clipId)) return false;
			EnsureIndexLookup();
			return _indexLookup.ContainsKey(clipId);
		}








		internal bool TryGetCandidates(string clipId, out IndexEntry[] candidates)
		{
			candidates = null;
			if (string.IsNullOrEmpty(clipId)) return false;
			EnsureIndexLookup();
			return _indexLookup.TryGetValue(clipId, out candidates);
		}









		internal bool TryGetGroupKey(string clipId, string language, out string groupKey)
		{
			groupKey = null;
			if (!TryGetCandidates(clipId, out var candidates)) return false;
			for (int i = 0; i < candidates.Length; i++)
			{
				if (!CueLanguages.Same(candidates[i].language, language)) continue;
				groupKey = candidates[i].groupKey;
				return true;
			}
			return false;
		}









		internal RegistryGroup LoadGroup(string groupKey)
		{
			if (string.IsNullOrEmpty(groupKey)) return null;
			if (groupKey == AutoLoadGroupKey) return _autoLoadGroup;
			return Resources.Load<RegistryGroup>(groupKey);
		}





		internal void InvalidateLookup()
		{
			_indexLookup = null;
			_groupNames = null;
		}








		[ContextMenu("Rebuild Index")]
		internal void RebuildIndex()
		{
			var rebuilt = new List<IndexEntry>();

			if (_autoLoadGroup != null)
			{
				_autoLoadGroup.InvalidateLookup();
				foreach (var e in _autoLoadGroup.Entries)
					if (!string.IsNullOrEmpty(e.clipId))
						rebuilt.Add(new IndexEntry
						{
							clipId = e.clipId, groupKey = AutoLoadGroupKey, language = e.language ?? "",
							languageLowConfidence = e.languageLowConfidence,
						});
			}

			if (_streamableGroups != null)
			{
				for (int i = 0; i < _streamableGroups.Length; i++)
				{
					var desc = _streamableGroups[i];
					if (string.IsNullOrEmpty(desc.resourcesKey)) continue;

					var group = Resources.Load<RegistryGroup>(desc.resourcesKey);
					if (group != null)
					{
						group.InvalidateLookup();
						var ids = new List<string>();
						var languages = new List<string>();
						var lowConfidence = new List<bool>();
						foreach (var e in group.Entries)
							if (!string.IsNullOrEmpty(e.clipId))
							{
								rebuilt.Add(new IndexEntry
								{
									clipId = e.clipId, groupKey = desc.resourcesKey, language = e.language ?? "",
									languageLowConfidence = e.languageLowConfidence,
								});
								ids.Add(e.clipId);
								languages.Add(e.language ?? "");
								lowConfidence.Add(e.languageLowConfidence);
							}
						desc.clipIds = ids.ToArray();
						desc.languages = languages.ToArray();
						desc.languagesLowConfidence = lowConfidence.ToArray();
						_streamableGroups[i] = desc;
					}
					else if (desc.clipIds != null)
					{

						for (int c = 0; c < desc.clipIds.Length; c++)
						{
							string id = desc.clipIds[c];
							if (string.IsNullOrEmpty(id)) continue;
							string language = desc.languages != null && c < desc.languages.Length ? desc.languages[c] ?? "" : "";
							bool low = desc.languagesLowConfidence != null && c < desc.languagesLowConfidence.Length &&
							           desc.languagesLowConfidence[c];
							rebuilt.Add(new IndexEntry
							{
								clipId = id, groupKey = desc.resourcesKey, language = language, languageLowConfidence = low,
							});
						}
					}
				}
			}

			_index = rebuilt.ToArray();
			InvalidateLookup();



			CueRegistryIndex.Invalidate();

#if UNITY_EDITOR
			UnityEditor.EditorUtility.SetDirty(this);
#endif
		}


		private void EnsureIndexLookup()
		{
			if (_indexLookup != null) return;
			var rows = new List<IndexEntry>(_index?.Length ?? 0);
			var rowOf = new Dictionary<CueKey, int>(_index?.Length ?? 0, CueKeyComparer.Instance);
			if (_index != null)
			{
				foreach (var e in _index)
				{
					if (string.IsNullOrEmpty(e.clipId)) continue;
					var key = new CueKey(e.clipId, e.language);
					if (rowOf.TryGetValue(key, out int same))
					{
						rows[same] = e;
						continue;
					}
					rowOf[key] = rows.Count;
					rows.Add(e);
				}
			}
			_indexLookup = GroupByClip(rows, r => r.clipId);
		}

#if UNITY_EDITOR




		private const string CreateMenuPath = "Assets/Create/FaceCue/Cue Registry";

		[UnityEditor.MenuItem(CreateMenuPath, priority = 400)]
		private static void CreateRegistryAsset()
		{
			string folder = ResolveCreateFolder();
			string path = UnityEditor.AssetDatabase.GenerateUniqueAssetPath(folder + "/facecue_cue_registry.asset");

			var registry = CreateInstance<FaceCueRegistry>();
			UnityEditor.AssetDatabase.CreateAsset(registry, path);




			var group = CreateInstance<RegistryGroup>();
			group.name = "Auto-Load Group";
			UnityEditor.AssetDatabase.AddObjectToAsset(group, registry);
			registry._autoLoadGroup = group;

			UnityEditor.EditorUtility.SetDirty(registry);
			UnityEditor.AssetDatabase.ImportAsset(path);
			UnityEditor.AssetDatabase.SaveAssets();

			UnityEditor.EditorUtility.FocusProjectWindow();
			UnityEditor.Selection.activeObject = registry;
		}


		private static string ResolveCreateFolder()
		{
			foreach (var obj in UnityEditor.Selection.GetFiltered<UnityEngine.Object>(UnityEditor.SelectionMode.Assets))
			{
				string p = UnityEditor.AssetDatabase.GetAssetPath(obj);
				if (string.IsNullOrEmpty(p)) continue;
				if (UnityEditor.AssetDatabase.IsValidFolder(p)) return p;
				string dir = System.IO.Path.GetDirectoryName(p);
				if (!string.IsNullOrEmpty(dir)) return dir.Replace('\\', '/');
			}
			return "Assets";
		}
#endif
	}
}
