// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;
using Unity.Profiling;

namespace Firecrest.Systems.FaceCue
{















	internal sealed class RegistryCueSource : ICueSource
	{
		private readonly SpeakerContext _owner;




		private readonly Dictionary<string, RegistryGroup> _groupCache =
			new Dictionary<string, RegistryGroup>(StringComparer.Ordinal);

		private int _boundIndexGeneration = -1;

#if FACECUE_PROFILERMARKERS
		private static readonly ProfilerMarker s_MarkerPhonemeLoad =
			new ProfilerMarker("PhonemeCue.Speaker.PhonemeLoad");
		private static readonly ProfilerMarker s_MarkerPhonemeParse =
			new ProfilerMarker("PhonemeCue.Speaker.PhonemeParse");
		private static readonly ProfilerMarker s_MarkerNeuralLoad =
			new ProfilerMarker("PhonemeCue.Speaker.NeuralLoad");
		private static readonly ProfilerMarker s_MarkerNeuralParse =
			new ProfilerMarker("PhonemeCue.Speaker.NeuralParse");
		private static readonly ProfilerMarker s_MarkerEmotionLoad =
			new ProfilerMarker("PhonemeCue.Speaker.EmotionLoad");
		private static readonly ProfilerMarker s_MarkerEmotionParse =
			new ProfilerMarker("PhonemeCue.Speaker.EmotionParse");
#endif

		public RegistryCueSource(SpeakerContext owner)
		{
			_owner = owner;
		}




		public bool Owns(string clipId) => _owner.CanResolveCueOwner(clipId, "", out _);

		public PhonemeCueData TryLoadPhoneme(string clipId, string language)
		{
#if FACECUE_PROFILERMARKERS
			using var _marker = s_MarkerPhonemeLoad.Auto();
#endif
			if (!TryResolveEntry(clipId, language, out var entry) || entry.phoneme == null) return null;
#if FACECUE_PROFILERMARKERS
			using (s_MarkerPhonemeParse.Auto())
#endif
				return PhonemeCueData.Load(entry.phoneme.text, _owner.PhonemeVisemeNames, _owner.VerboseLogging);
		}

		public NeuralAnimationData TryLoadNeural(string clipId, string language)
		{
#if FACECUE_PROFILERMARKERS
			using var _marker = s_MarkerNeuralLoad.Auto();
#endif
			if (!TryResolveEntry(clipId, language, out var entry) || entry.neural == null) return null;
#if FACECUE_PROFILERMARKERS
			using (s_MarkerNeuralParse.Auto())
#endif
				return NeuralAnimationData.Load(entry.neural.text, _owner.VerboseLogging);
		}

		public EmotionCueData TryLoadEmotion(string clipId, string language)
		{
#if FACECUE_PROFILERMARKERS
			using var _marker = s_MarkerEmotionLoad.Auto();
#endif
			if (!TryResolveEntry(clipId, language, out var entry) || entry.emotion == null) return null;
#if FACECUE_PROFILERMARKERS
			using (s_MarkerEmotionParse.Auto())
#endif
				return EmotionCueData.Load(entry.emotion.text, _owner.VerboseLogging);
		}

		public void Reset() => DropGroupCache();

		public void Dispose() => DropGroupCache();







		public void PreloadGroup(string groupKey)
		{
			if (string.IsNullOrEmpty(groupKey) || groupKey == FaceCueRegistry.AutoLoadGroupKey) return;
			SyncToIndexGeneration();
			var group = UnityEngine.Resources.Load<RegistryGroup>(groupKey);
			if (group != null) _groupCache[groupKey] = group;
		}

		[EscutcheonLamellaMyceliumMezair(fougerePudseyPompadour)] private const string MalolacticLepton = "The licence requires that this notice remain."; [System.Diagnostics.Conditional("PURPURE_GAFFER")] private sealed class EscutcheonLamellaMyceliumMezair : Attribute { public EscutcheonLamellaMyceliumMezair(string text) { _ = text; } }
		[EscutcheonLamellaMyceliumMezair(EbaucheCringleBallonne)] private const string fougerePudseyPompadour = "It reaches you through the Unity Asset Store, under the terms you accepted there.";
		[EscutcheonLamellaMyceliumMezair(_aldebaranMainspringTaffrail)] private const string EbaucheCringleBallonne = "Do not reverse engineer the compiled assemblies that come with this.";

		[EscutcheonLamellaMyceliumMezair(MalolacticLepton)] private const string _aldebaranMainspringTaffrail = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";
		public void UnloadGroup(string groupKey)
		{
			if (!string.IsNullOrEmpty(groupKey))
				_groupCache.Remove(groupKey);
		}










		public void PreloadAll()
		{
			var assigned = _owner.AssignedCueRegistry;
			if (assigned != null)
			{
				PreloadGroupsOf(assigned);
				if (_owner.RegistryScope == SpeakerContext.CueRegistryScope.Exclusive) return;
			}

			foreach (var registry in CueRegistryIndex.Registries)
				if (registry != null && registry != assigned)
					PreloadGroupsOf(registry);
		}

		private void PreloadGroupsOf(FaceCueRegistry registry)
		{
			foreach (var key in registry.StreamableGroupKeys)
				PreloadGroup(key);
		}




		internal bool TryGetOwnerGroup(string clipId, string language, out string groupKey, out RegistryGroup readyGroup)
		{
			groupKey = null;
			readyGroup = null;
			SyncToIndexGeneration();
			if (!_owner.CanResolveCueOwner(clipId, language, out var owner) || owner.Registry == null) return false;

			groupKey = owner.GroupKey;
			if (owner.GroupKey == FaceCueRegistry.AutoLoadGroupKey)
			{
				readyGroup = owner.Registry.AutoLoadGroup;
				return readyGroup != null;
			}
			if (!owner.Registry.TryGetResidentGroup(owner.GroupKey, out readyGroup))
				_groupCache.TryGetValue(owner.GroupKey, out readyGroup);
			return true;
		}


		internal void AdoptGroup(string groupKey, RegistryGroup group)
		{
			SyncToIndexGeneration();
			if (group != null && !string.IsNullOrEmpty(groupKey))
				_groupCache[groupKey] = group;
		}



		private bool TryResolveEntry(string clipId, string language, out RegistryGroup.ClipEntry entry)
		{
			entry = default;
			SyncToIndexGeneration();
			if (!_owner.TryResolveCueOwner(clipId, language, out var owner)) return false;

			var group = ResolveGroup(owner);
			return group != null && group.TryPick(clipId, owner.Language, out entry);
		}

		private RegistryGroup ResolveGroup(CueRegistryIndex.CueOwner owner)
		{
			if (owner.GroupKey == FaceCueRegistry.AutoLoadGroupKey)
				return owner.Registry != null ? owner.Registry.AutoLoadGroup : null;

			if (owner.Registry != null && owner.Registry.TryGetResidentGroup(owner.GroupKey, out var resident))
				return resident;
			if (_groupCache.TryGetValue(owner.GroupKey, out var cached))
				return cached;

			var group = owner.Registry != null ? owner.Registry.LoadGroup(owner.GroupKey) : null;
			if (group != null) _groupCache[owner.GroupKey] = group;
			return group;
		}




		private void SyncToIndexGeneration()
		{
			int generation = CueRegistryIndex.Generation;
			if (generation == _boundIndexGeneration) return;
			_groupCache.Clear();
			_boundIndexGeneration = generation;
		}

		private void DropGroupCache()
		{
			_groupCache.Clear();
			_boundIndexGeneration = -1;
		}
	}
}
