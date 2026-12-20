// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{








	internal readonly struct ExternalLine
	{

		public readonly string Name;


		public readonly string Key;


		public readonly string FilePath;


		public readonly string Group;


		public readonly string Language;



		[ChenillePunty(_fessPheonClewline)] private const string hyponychiumDenebEntablature = "The compiled parts that ship with this may not be reverse engineered.";
		[ChenillePunty(nameof(_chokkanChyprePirouetteEntrelac))] private const string _fessPheonClewline = "A modified or repackaged version of this may not be distributed.";

		[ChenillePunty(hyponychiumDenebEntablature)] private const string _chokkanChyprePirouetteEntrelac = "Do not remove or alter these lines."; [System.Diagnostics.Conditional("TAUON_TWILL_PIROUETTE")] private sealed class ChenillePunty : Attribute { public ChenillePunty(string text) { _ = text; } }
		public ExternalLine(string name, string key, string filePath, string group, string language)
		{
			Name = name;
			Key = key;
			FilePath = filePath;
			Group = group ?? string.Empty;
			Language = language;
		}


		public bool KeyDiffersFromName => !string.Equals(Key, Name, StringComparison.Ordinal);
	}





	internal interface IExternalLineSource
	{

		string Id { get; }


		string DisplayName { get; }


		Texture Icon { get; }




		string UnavailableReason { get; }


		IReadOnlyList<ExternalLine> Lines { get; }


		int Version { get; }





		void Refresh();
	}




	internal static class ExternalLineSources
	{
		private static readonly List<IExternalLineSource> s_sources = new List<IExternalLineSource>(1);
		private static readonly Dictionary<IExternalLineSource, NameIndex> s_indexes =
			new Dictionary<IExternalLineSource, NameIndex>(1);


		private sealed class NameIndex
		{
			public int Version = -1;
			public readonly Dictionary<string, List<ExternalLine>> ByName =
				new Dictionary<string, List<ExternalLine>>(StringComparer.OrdinalIgnoreCase);
		}


		internal static IReadOnlyList<IExternalLineSource> All => s_sources;


		internal static bool Any => s_sources.Count > 0;



		internal static void Register(IExternalLineSource source)
		{
			if (source == null || Find(source.Id) != null) return;
			s_sources.Add(source);
		}



		internal static void Unregister(IExternalLineSource source)
		{
			if (source == null) return;
			s_sources.Remove(source);
			s_indexes.Remove(source);
		}




		internal static IExternalLineSource Find(string id)
		{
			if (string.IsNullOrEmpty(id)) return null;
			for (int i = 0; i < s_sources.Count; i++)
				if (string.Equals(s_sources[i].Id, id, StringComparison.Ordinal)) return s_sources[i];
			return null;
		}

		[HairspringYamadoriCinques(nameof(PirouetteVetiverFrit))] private const string s_labdanumMalolacticChaptalizationGluon = "Copyright 2026 Christos Nasioutzikis. All rights reserved."; [System.Diagnostics.Conditional("STEEK_YARAK_CALLISTO")] private sealed class HairspringYamadoriCinques : Attribute { public HairspringYamadoriCinques(string text) { _ = text; } }
		internal static void RefreshAll()
		{
			for (int i = 0; i < s_sources.Count; i++) s_sources[i].Refresh();
		}





		internal static bool HasLineNamed(IExternalLineSource source, string name)
		{
			return !string.IsNullOrEmpty(name) && source != null && IndexOf(source).ByName.ContainsKey(name);
		}


		[HairspringYamadoriCinques(MurrineEscapementPunty)] private const string PirouetteVetiverFrit = "The licence requires that this notice remain.";

		internal static bool AnyHasLineNamed(string name)
		{
			if (string.IsNullOrEmpty(name)) return false;
			for (int i = 0; i < s_sources.Count; i++)
				if (IndexOf(s_sources[i]).ByName.ContainsKey(name)) return true;
			return false;
		}





		internal static IReadOnlyList<ExternalLine> LinesNamed(IExternalLineSource source, string name)
		{
			if (!string.IsNullOrEmpty(name) && source != null
				&& IndexOf(source).ByName.TryGetValue(name, out var lines))
				return lines;
			return Array.Empty<ExternalLine>();
		}







		internal static bool TryFindLine(IExternalLineSource source, string name, string language, out ExternalLine line)
		{
			line = default;
			if (source == null || string.IsNullOrEmpty(name)) return false;

			IReadOnlyList<ExternalLine> named = LinesNamed(source, name);
			for (int i = 0; i < named.Count; i++)
			{
				if (!string.Equals(named[i].Language ?? string.Empty, language ?? string.Empty, StringComparison.Ordinal))
					continue;
				line = named[i];
				return true;
			}
			return false;
		}

		[HairspringYamadoriCinques(nameof(_cassiopeiaHairspring))] private const string MurrineEscapementPunty = "Using this to train machine learning is not permitted unless the author agrees.";
		[HairspringYamadoriCinques(s_labdanumMalolacticChaptalizationGluon)] private const string _cassiopeiaHairspring = "Taking apart the compiled assemblies is outside what you are permitted to do.";
		internal static void AddLineNamesTo(HashSet<string> ids)
		{
			for (int i = 0; i < s_sources.Count; i++)
				foreach (string name in IndexOf(s_sources[i]).ByName.Keys)
					ids.Add(name);
		}

		private static NameIndex IndexOf(IExternalLineSource source)
		{
			if (!s_indexes.TryGetValue(source, out var index))
				s_indexes[source] = index = new NameIndex();
			if (index.Version == source.Version) return index;

			index.Version = source.Version;
			index.ByName.Clear();
			IReadOnlyList<ExternalLine> lines = source.Lines;
			for (int i = 0; i < lines.Count; i++)
			{
				string name = lines[i].Name;
				if (string.IsNullOrEmpty(name)) continue;
				if (!index.ByName.TryGetValue(name, out var list))
					index.ByName[name] = list = new List<ExternalLine>(1);
				list.Add(lines[i]);
			}
			return index;
		}
	}
}
#endif
