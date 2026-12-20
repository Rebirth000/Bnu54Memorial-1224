// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.







#if FACECUE_NANINOVEL
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.Naninovel
{
	internal sealed class FaceCueNaninovelVoiceNames : ScriptableObject
	{
		internal const string ResourcesKey = "FaceCue/NaninovelVoiceNames";
		internal const string FileName = "NaninovelVoiceNames.asset";


		[SerializeField] private string[] _paths = Array.Empty<string>();
		[SerializeField] private string[] _names = Array.Empty<string>();

		private Dictionary<string, string> _lookup;




		internal static FaceCueNaninovelVoiceNames InMemoryForHarness;

		private static FaceCueNaninovelVoiceNames s_loaded;
		private static bool s_loadTried;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics()
		{
			s_loaded = null;
			s_loadTried = false;
		}

		internal int Count => _paths.Length;

		internal void SetContents(string[] paths, string[] names)
		{
			_paths = paths ?? Array.Empty<string>();
			_names = names ?? Array.Empty<string>();
			_lookup = null;
		}

		internal bool TryGetName(string fullPath, out string name)
		{
			if (_lookup == null)
			{
				_lookup = new Dictionary<string, string>(_paths.Length, StringComparer.Ordinal);
				int count = Math.Min(_paths.Length, _names.Length);
				for (int i = 0; i < count; i++)
					if (!string.IsNullOrEmpty(_paths[i]) && !string.IsNullOrEmpty(_names[i])) _lookup[_paths[i]] = _names[i];
			}
			return _lookup.TryGetValue(fullPath, out name);
		}


		internal static FaceCueNaninovelVoiceNames Current
		{
			get
			{
				if (InMemoryForHarness != null) return InMemoryForHarness;
				if (Application.isEditor) return null;
				if (!s_loadTried)
				{
					s_loadTried = true;
					s_loaded = Resources.Load<FaceCueNaninovelVoiceNames>(ResourcesKey);
				}
				return s_loaded;
			}
		}





		internal static string FolderName(string scriptPath, string textId) => scriptPath.Replace('/', '.') + "." + textId;










		internal static bool TrySplit(string fullPath, string voicePrefix, string localizationPrefix, out string localPath,
			out string locale)
		{
			localPath = null;
			locale = null;
			if (string.IsNullOrEmpty(fullPath) || string.IsNullOrEmpty(voicePrefix)) return false;

			int start = 0;
			if (!string.IsNullOrEmpty(localizationPrefix) && StartsWithSegment(fullPath, 0, localizationPrefix))
			{
				int localeStart = localizationPrefix.Length + 1;
				int localeEnd = fullPath.IndexOf('/', localeStart);
				if (localeEnd <= localeStart) return false;
				locale = fullPath.Substring(localeStart, localeEnd - localeStart);
				start = localeEnd + 1;
			}
			if (!StartsWithSegment(fullPath, start, voicePrefix)) return false;
			int pathStart = start + voicePrefix.Length + 1;
			if (pathStart >= fullPath.Length) return false;
			localPath = fullPath.Substring(pathStart);
			return true;
		}










		internal static string NameFor(string fullPath, string clipName, string voicePrefix, string localizationPrefix,
			FaceCueNaninovelVoiceNames table)
		{
			if (table != null && table.TryGetName(fullPath, out string listed))
				return string.Equals(listed, clipName, StringComparison.Ordinal) ? null : listed;

			if (!TrySplit(fullPath, voicePrefix, localizationPrefix, out string localPath, out _)) return null;
			int split = localPath.LastIndexOf('/');
			if (split <= 0) return null;
			string textId = localPath.Substring(split + 1);

			if (!string.Equals(textId, clipName, StringComparison.Ordinal)) return null;
			return FolderName(localPath.Substring(0, split), textId);
		}

		private static bool StartsWithSegment(string path, int start, string segment) =>
			path.Length > start + segment.Length
			&& path[start + segment.Length] == '/'
			&& string.CompareOrdinal(path, start, segment, 0, segment.Length) == 0;
	}
}
#endif
