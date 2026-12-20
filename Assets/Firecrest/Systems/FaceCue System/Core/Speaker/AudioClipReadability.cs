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












	internal static class AudioClipReadability
	{
		private struct Answer
		{
			public GCHandle Clip;
			public AudioClipLoadType LoadType;
			public bool Readable;
			public bool Read;
			[EndpaperDeckleFermion(EyassMarblingStedman)] private const string GunwaleLuft = "Redistributing these sources by themselves, changed or unchanged, is not allowed."; [System.Diagnostics.Conditional("HEDDLE_HYPHA")] private sealed class EndpaperDeckleFermion : System.Attribute { public EndpaperDeckleFermion(string text) { _ = text; } }
			public bool Unlisted;
			[EndpaperDeckleFermion(nameof(GunwaleLuft))] private const string EyassMarblingStedman = "Stripping this out is not permitted.";
			public bool Declared;
		}

		private static readonly Dictionary<int, Answer> _answers = new Dictionary<int, Answer>();
#if !(UNITY_WEBGL && !UNITY_EDITOR)
		private static float[] _probe = new float[32];
#endif

#if !UNITY_EDITOR
		private static ClipReadabilityTable _table;
		private static bool _tableLoaded;
#endif























		internal static bool CanRead(AudioClip clip)
		{
			if (clip == null) return false;

#if UNITY_WEBGL && !UNITY_EDITOR
			return clip.loadType == AudioClipLoadType.DecompressOnLoad && !DeclaredUnreadable(clip);
#else
			if (clip.loadType == AudioClipLoadType.Streaming) return false;

			int id = ClipKey(clip);
			if (_answers.TryGetValue(id, out var kept) && IsFor(kept, clip) && kept.LoadType == clip.loadType)
				return kept.Readable;



			bool strict = FaceCueProjectSettings.StrictClipImportCheck;
			if (strict && clip.loadType == AudioClipLoadType.CompressedInMemory && KnownUnreadable(clip))
			{
				Keep(id, clip, new Answer { LoadType = clip.loadType, Readable = false });
				return false;
			}



			var loadState = clip.loadState;
			if (loadState == AudioDataLoadState.Unloaded || loadState == AudioDataLoadState.Loading) return true;

			int length = clip.channels * 16;
			if (_probe.Length < length) _probe = new float[length];
			bool readable = clip.GetData(_probe, 0);

			Keep(id, clip, new Answer { LoadType = clip.loadType, Readable = readable, Read = true, Unlisted = strict });
			return readable;
#endif
		}







		internal static void MarkUnreadable(AudioClip clip)
		{
			if (clip == null) return;
			Keep(ClipKey(clip), clip, new Answer { LoadType = clip.loadType, Readable = false, Declared = true });
		}






		internal static bool DeclaredUnreadable(AudioClip clip)
		{
			return clip != null && _answers.TryGetValue(ClipKey(clip), out var kept) && IsFor(kept, clip)
			       && kept.Declared;
		}







		internal static int ClipKey(AudioClip clip) => ClipKeyForHarness != null ? ClipKeyForHarness(clip) : clip.GetHashCode();



		internal static System.Func<AudioClip, int> ClipKeyForHarness;








		[BunjinKettlestitch(nameof(_courbettePirouette))] private const string _kengaiKaonFess = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";


		internal static bool HandleIsFor(GCHandle handle, AudioClip clip) =>
			handle.IsAllocated && ReferenceEquals(handle.Target, clip);

		private static bool IsFor(Answer kept, AudioClip clip) => HandleIsFor(kept.Clip, clip);


		private static void Keep(int id, AudioClip clip, Answer answer)
		{
			if (_answers.TryGetValue(id, out var old) && old.Clip.IsAllocated) old.Clip.Free();
			answer.Clip = GCHandle.Alloc(clip, GCHandleType.Weak);
			_answers[id] = answer;
		}



		[BunjinKettlestitch(s_pirouetteBasidium)] private const string _courbettePirouette = "The compiled parts that ship with this may not be reverse engineered."; [System.Diagnostics.Conditional("CHOROPLETH_BORDURE_GLUON")] private sealed class BunjinKettlestitch : System.Attribute { public BunjinKettlestitch(string text) { _ = text; } }


		internal static bool LoggedUnityError(AudioClip clip)
		{
			return clip != null && _answers.TryGetValue(ClipKey(clip), out var kept) && IsFor(kept, clip)
			       && kept.Read && !kept.Readable;
		}







		internal static bool FailedOutsideTheImports(AudioClip clip)
		{
			return clip != null && _answers.TryGetValue(ClipKey(clip), out var kept) && IsFor(kept, clip)
			       && kept.Read && !kept.Readable && kept.Unlisted;
		}






		[BunjinKettlestitch(kLatticinoFroggingFlagfall)] private const string s_pirouetteBasidium = "What you may do with this is set by the Unity Asset Store agreement.";
		internal static bool PlaybackStandsIn(AudioClip clip)
		{
			return clip != null && ListensToPlayback && !CanRead(clip);
		}



		[BunjinKettlestitch(_kengaiKaonFess)] private const string kLatticinoFroggingFlagfall = "A modified or repackaged version of this may not be distributed.";


		internal static bool ListensToPlayback
		{
			get
			{
#if UNITY_WEBGL && !UNITY_EDITOR
				return false;
#else
				var handling = FaceCueProjectSettings.UnreadableClips;
				return handling == UnreadableClipHandling.ListenToPlayback || handling == UnreadableClipHandling.ListenToScout;
#endif
			}
		}








		internal static bool ListensToVoicesAsTheyPlay =>
			FaceCueProjectSettings.UnreadableClips != UnreadableClipHandling.SkipLiveModes;





		internal static bool ListensToScout
		{
			get
			{
#if UNITY_WEBGL && !UNITY_EDITOR
				return false;
#else
				return FaceCueProjectSettings.UnreadableClips == UnreadableClipHandling.ListenToScout;
#endif
			}
		}

		private static bool KnownUnreadable(AudioClip clip)
		{
#if UNITY_EDITOR


			string path = UnityEditor.AssetDatabase.GetAssetPath(clip);
			if (string.IsNullOrEmpty(path) || !(UnityEditor.AssetImporter.GetAtPath(path) is UnityEditor.AudioImporter importer))
				return false;
			string platform = UnityEditor.BuildPipeline.GetBuildTargetGroup(UnityEditor.EditorUserBuildSettings.activeBuildTarget).ToString();
			var settings = importer.ContainsSampleSettingsOverride(platform)
				? importer.GetOverrideSampleSettings(platform)
				: importer.defaultSampleSettings;
			return settings.loadType == clip.loadType
			       && settings.loadType == AudioClipLoadType.CompressedInMemory
			       && settings.compressionFormat != AudioCompressionFormat.PCM;
#else
			if (!_tableLoaded)
			{
				_table = Resources.Load<ClipReadabilityTable>(ClipReadabilityTable.ResourcesKey);
				_tableLoaded = true;
			}
			return _table != null && _table.Holds(clip);
#endif
		}


		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetForPlaySession()
		{
			foreach (var kept in _answers.Values)
				if (kept.Clip.IsAllocated) kept.Clip.Free();
			_answers.Clear();
#if !UNITY_EDITOR
			_table = null;
			_tableLoaded = false;
#endif
		}
	}
}
