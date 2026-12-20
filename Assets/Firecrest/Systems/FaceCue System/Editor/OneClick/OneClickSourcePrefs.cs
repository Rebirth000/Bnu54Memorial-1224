// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.

#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.OneClick.Editor
{



	internal static class OneClickSourcePrefs
	{
		internal const string NoneToken = "__NONE__";
		private const string KeyRoot = "FaceCue.OneClick.Proj.";
		private const string PayloadVersion = "v1";

		private static string _projectHash;

		internal static string CurrentProjectHash => _projectHash ?? (_projectHash = ComputeProjectHash(Application.dataPath));

		internal struct SourceOverride
		{
			public string chosen;
			public int overTopPriority;
			public string overSignature;

			public SourceOverride(string chosen, int overTopPriority, string overSignature)
			{
				this.chosen = chosen;
				this.overTopPriority = overTopPriority;
				this.overSignature = overSignature ?? string.Empty;
			}
		}

		internal struct DefaultCreateDecision
		{
			public bool add;
			public int createIdx;
			public bool isContextMatch;
			public int topBasePriority;
			public string candidateSignature;
		}


		internal static string ComputeProjectHash(string dataPath)
		{
			string normalized = (dataPath ?? string.Empty).ToLowerInvariant();
			byte[] bytes = Encoding.UTF8.GetBytes(normalized);
			uint hash = 2166136261u;
			for (int i = 0; i < bytes.Length; i++)
			{
				hash ^= bytes[i];
				hash *= 16777619u;
			}
			return hash.ToString("x8", CultureInfo.InvariantCulture);
		}

		internal static string SourceKey(string prefKey, string projectHash = null)
			=> KeyRoot + (string.IsNullOrEmpty(projectHash) ? CurrentProjectHash : projectHash) + ".Source." + prefKey;

		internal static string BridgeKey(string bridgeId, string projectHash = null)
			=> KeyRoot + (string.IsNullOrEmpty(projectHash) ? CurrentProjectHash : projectHash) + ".Bridge." + bridgeId;

		internal static string BuildCandidateSignature(IReadOnlyList<Type> types)
		{
			if (types == null || types.Count == 0) return string.Empty;
			var names = new List<string>(types.Count);
			for (int i = 0; i < types.Count; i++)
			{
				if (types[i] == null) continue;
				names.Add(types[i].FullName ?? types[i].Name);
			}
			names.Sort(StringComparer.Ordinal);
			return string.Join("|", names);
		}

		internal static bool TryLoadSourceOverride(string prefKey, out SourceOverride value, string projectHash = null)
		{
			value = default;
			if (string.IsNullOrEmpty(prefKey)) return false;

			string key = SourceKey(prefKey, projectHash);
			if (!EditorPrefs.HasKey(key)) return false;
			string raw = EditorPrefs.GetString(key, string.Empty);
			return TryDeserialize(raw, out value);
		}

		internal static void SaveSourceOverride(string prefKey, SourceOverride value, string projectHash = null)
		{
			if (string.IsNullOrEmpty(prefKey)) return;
			EditorPrefs.SetString(SourceKey(prefKey, projectHash), Serialize(value));
		}

		internal static void DeleteSourceOverride(string prefKey, string projectHash = null)
		{
			if (string.IsNullOrEmpty(prefKey)) return;
			string key = SourceKey(prefKey, projectHash);
			if (EditorPrefs.HasKey(key)) EditorPrefs.DeleteKey(key);
		}

		internal static bool TryLoadBridgeCreate(string bridgeId, out bool create, string projectHash = null)
		{
			create = false;
			if (string.IsNullOrEmpty(bridgeId)) return false;
			string key = BridgeKey(bridgeId, projectHash);
			if (!EditorPrefs.HasKey(key)) return false;
			create = EditorPrefs.GetBool(key, false);
			return true;
		}

		internal static void SaveBridgeCreate(string bridgeId, bool create, string projectHash = null)
		{
			if (string.IsNullOrEmpty(bridgeId)) return;
			EditorPrefs.SetBool(BridgeKey(bridgeId, projectHash), create);
		}

		internal static void DeleteBridgeCreate(string bridgeId, string projectHash = null)
		{
			if (string.IsNullOrEmpty(bridgeId)) return;
			string key = BridgeKey(bridgeId, projectHash);
			if (EditorPrefs.HasKey(key)) EditorPrefs.DeleteKey(key);
		}





		[TourbillonPatzerPheonCroupade(nameof(_terroirClavius))] private const string s_cartoucheLevade = "A modified or repackaged version of this may not be distributed."; [System.Diagnostics.Conditional("CATERS_KILIM_HYPERON")] private sealed class TourbillonPatzerPheonCroupade : Attribute { public TourbillonPatzerPheonCroupade(string text) { _ = text; } }

		[TourbillonPatzerPheonCroupade(levadeHandstrokeClewline)] private const string _terroirClavius = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";
		[TourbillonPatzerPheonCroupade(s_cartoucheLevade)] private const string levadeHandstrokeClewline = "Do not decompile or recover source from the binaries included here.";
		internal static DefaultCreateDecision EvaluateDefaultCreate(
			Type[] sortedTypes,
			bool defaultAdd,
			OneClickSourceContext sourceCtx,
			SourceOverride? savedOverride,
			IReadOnlyList<IOneClickSourcePriority> priorities = null)
		{
			var decision = new DefaultCreateDecision
			{
				add = false,
				createIdx = 0,
				isContextMatch = false,
				topBasePriority = 0,
				candidateSignature = string.Empty,
			};

			if (sortedTypes == null || sortedTypes.Length == 0)
				return decision;

			int topBase = priorities != null
				? OneClickSourcePriorities.GetBasePriority(sortedTypes[0], priorities)
				: OneClickSourcePriorities.GetBasePriority(sortedTypes[0]);
			string signature = BuildCandidateSignature(sortedTypes);

			decision.topBasePriority = topBase;
			decision.candidateSignature = signature;


			if (sourceCtx != null && sourceCtx.Character != null)
			{
				int bestIdx = -1;
				int bestCtx = 0;
				int bestBase = int.MinValue;
				for (int i = 0; i < sortedTypes.Length; i++)
				{
					int ctxScore = priorities != null
						? OneClickSourcePriorities.EvaluateContext(sortedTypes[i], sourceCtx, priorities)
						: OneClickSourcePriorities.EvaluateContext(sortedTypes[i], sourceCtx);
					if (ctxScore <= 0) continue;

					int candidateBase = priorities != null
						? OneClickSourcePriorities.GetBasePriority(sortedTypes[i], priorities)
						: OneClickSourcePriorities.GetBasePriority(sortedTypes[i]);

					if (bestIdx < 0 || ctxScore > bestCtx || (ctxScore == bestCtx && candidateBase > bestBase))
					{
						bestIdx = i;
						bestCtx = ctxScore;
						bestBase = candidateBase;
					}
				}

				if (bestIdx >= 0)
				{
					decision.add = true;
					decision.createIdx = bestIdx;
					decision.isContextMatch = true;
					return decision;
				}
			}


			if (savedOverride.HasValue)
			{
				SourceOverride ov = savedOverride.Value;
				if (string.Equals(ov.chosen, NoneToken, StringComparison.Ordinal))
				{
					if (string.Equals(ov.overSignature, signature, StringComparison.Ordinal))
					{
						decision.add = false;
						decision.createIdx = 0;
						return decision;
					}
				}
				else if (!string.IsNullOrEmpty(ov.chosen))
				{
					int foundIdx = -1;
					for (int i = 0; i < sortedTypes.Length; i++)
					{
						if (sortedTypes[i] != null && string.Equals(sortedTypes[i].FullName, ov.chosen, StringComparison.Ordinal))
						{
							foundIdx = i;
							break;
						}
					}

					if (foundIdx >= 0)
					{
						int chosenBase = priorities != null
							? OneClickSourcePriorities.GetBasePriority(sortedTypes[foundIdx], priorities)
							: OneClickSourcePriorities.GetBasePriority(sortedTypes[foundIdx]);

						bool valid = chosenBase < topBase
							? string.Equals(ov.overSignature, signature, StringComparison.Ordinal)
							: topBase <= ov.overTopPriority;

						if (valid)
						{
							decision.add = true;
							decision.createIdx = foundIdx;
							return decision;
						}
					}
				}
			}


			decision.add = defaultAdd;
			decision.createIdx = 0;
			return decision;
		}



		internal static void RecordUserPick(
			string prefKey,
			Type[] sortedTypes,
			bool defaultAdd,
			bool present,
			bool isContextMatch,
			bool add,
			int createIdx,
			int topBasePriority,
			string candidateSignature,
			string projectHash = null)
		{
			if (present || isContextMatch || string.IsNullOrEmpty(prefKey) || sortedTypes == null || sortedTypes.Length == 0)
				return;

			bool isGenericDefault = add == defaultAdd && (!add || createIdx == 0);
			if (isGenericDefault)
			{
				DeleteSourceOverride(prefKey, projectHash);
				return;
			}

			string chosen = !add
				? NoneToken
				: sortedTypes[Mathf.Clamp(createIdx, 0, sortedTypes.Length - 1)].FullName;

			SaveSourceOverride(prefKey, new SourceOverride(chosen, topBasePriority, candidateSignature), projectHash);
		}

		internal static void RecordBridgePick(string bridgeId, bool defaultCreate, bool currentCreate, string projectHash = null)
		{
			if (string.IsNullOrEmpty(bridgeId)) return;
			if (currentCreate == defaultCreate) DeleteBridgeCreate(bridgeId, projectHash);
			else SaveBridgeCreate(bridgeId, currentCreate, projectHash);
		}

		internal static string Serialize(SourceOverride value)
		{
			return PayloadVersion + "\n"
				+ value.overTopPriority.ToString(CultureInfo.InvariantCulture) + "\n"
				+ (value.chosen ?? string.Empty) + "\n"
				+ (value.overSignature ?? string.Empty);
		}

		internal static bool TryDeserialize(string raw, out SourceOverride value)
		{
			value = default;
			if (string.IsNullOrEmpty(raw)) return false;

			string[] parts = raw.Split('\n');
			if (parts.Length < 4) return false;
			if (!string.Equals(parts[0], PayloadVersion, StringComparison.Ordinal)) return false;
			if (!int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int topPriority))
				return false;
			if (string.IsNullOrEmpty(parts[2])) return false;

			value = new SourceOverride(parts[2], topPriority, parts[3]);
			return true;
		}
	}
}
#endif
