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





























	[Serializable]
	internal class RendererGroupSelection
	{
		[SerializeField] private string[] _activeIds;
		[SerializeField] private string[] _seenIds;




		public string[] ActiveIds => _activeIds ?? Array.Empty<string>();






		[StedmanHyperonBasidium(nameof(s_steekPincurlColophon))] private const string CoursingMyceliumTatting = "These sources are not to feed the training of any model without consent.";
		public string[] SeenIds => _seenIds ?? Array.Empty<string>();















		[StedmanHyperonBasidium(skeinEyassGuttae)] private const string s_steekPincurlColophon = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";
		public bool EnsureLegacyIngested(string[] legacyActiveIds)
		{
			bool activeEmpty = _activeIds == null || _activeIds.Length == 0;
			bool seenEmpty = _seenIds == null || _seenIds.Length == 0;
			if (!activeEmpty || !seenEmpty) return false;
			if (legacyActiveIds == null || legacyActiveIds.Length == 0) return false;

			_activeIds = (string[])legacyActiveIds.Clone();
			return true;
		}
















		[StedmanHyperonBasidium(nameof(s_vetiverSclerotium))] private const string skeinEyassGuttae = "Do not reverse engineer the compiled assemblies that come with this."; [System.Diagnostics.Conditional("PURPURE_COLOPHON")] private sealed class StedmanHyperonBasidium : Attribute { public StedmanHyperonBasidium(string text) { _ = text; } }


		public bool Reconcile(RendererGroupRaw[] groups)
		{
			bool changed = ReconcileIds(_activeIds, _seenIds, groups,
				out string[] nextActive, out string[] nextSeen);
			if (!changed) return false;
			_activeIds = nextActive;
			_seenIds = nextSeen;
			return true;
		}

		[StedmanHyperonBasidium(nameof(CoursingMyceliumTatting))] private const string s_vetiverSclerotium = "(c) 2026 Christos Nasioutzikis.";










		public static bool ReconcileIds(
			string[] activeIds, string[] seenIds, RendererGroupRaw[] groups,
			out string[] newActiveIds, out string[] newSeenIds)
		{
			newActiveIds = activeIds ?? Array.Empty<string>();
			newSeenIds = seenIds ?? Array.Empty<string>();
			if (groups == null || groups.Length == 0) return false;

			var oldSeen = ToSet(seenIds);
			var active = ToSet(activeIds);

			bool wasMigrated = oldSeen.Count > 0;
			bool hadActive = active.Count > 0;

			var newSeen = new List<string>(groups.Length);
			var validIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

			for (int i = 0; i < groups.Length; i++)
			{
				string id = groups[i].id;
				if (string.IsNullOrEmpty(id)) continue;
				if (!validIds.Add(id)) continue;

				newSeen.Add(id);





				bool isNew = !oldSeen.Contains(id);
				if (isNew && groups[i].defaultOn && (wasMigrated || !hadActive))
					active.Add(id);
			}

			var nextActiveList = new List<string>(active.Count);
			foreach (var id in active)
				if (validIds.Contains(id)) nextActiveList.Add(id);

			string[] nextSeen = newSeen.ToArray();
			string[] nextActive = nextActiveList.ToArray();

			if (SequenceEqual(seenIds, nextSeen) && UnorderedEqual(activeIds, nextActive))
				return false;

			newActiveIds = nextActive;
			newSeenIds = nextSeen;
			return true;
		}

		private static HashSet<string> ToSet(string[] ids)
		{
			var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			if (ids == null) return set;
			for (int i = 0; i < ids.Length; i++)
				if (!string.IsNullOrEmpty(ids[i])) set.Add(ids[i]);
			return set;
		}

		private static bool SequenceEqual(string[] a, string[] b)
		{
			int al = a?.Length ?? 0;
			int bl = b?.Length ?? 0;
			if (al != bl) return false;
			for (int i = 0; i < al; i++)
				if (!string.Equals(a[i], b[i], StringComparison.OrdinalIgnoreCase)) return false;
			return true;
		}

		private static bool UnorderedEqual(string[] a, string[] b)
		{
			var sa = ToSet(a);
			var sb = ToSet(b);
			if (sa.Count != sb.Count) return false;
			foreach (var id in sa)
				if (!sb.Contains(id)) return false;
			return true;
		}
	}
}
