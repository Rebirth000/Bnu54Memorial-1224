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

	internal enum VoiceLanguageFollows
	{
		Automatic = 0,
		OneTool = 1,
		YourOwnCode = 2,
	}


	internal enum ToolLanguageRowSource
	{
		FromName = 0,
		SetByYou = 1,
		Proposed = 2,
	}

	[Serializable]
	internal sealed class ToolLanguageRow
	{

		[SerializeField] internal string _name = "";
		[SerializeField] internal string _code = "";
		[SerializeField] internal ToolLanguageRowSource _source;
	}

	[Serializable]
	internal sealed class ToolLanguageMap
	{
		[SerializeField] internal string _tool = "";
		[SerializeField] internal List<ToolLanguageRow> _rows = new List<ToolLanguageRow>();

		internal ToolLanguageRow Find(string name)
		{
			name ??= "";
			for (int i = 0; i < _rows.Count; i++)
				if (string.Equals(_rows[i]._name, name, StringComparison.Ordinal)) return _rows[i];
			return null;
		}
	}



	internal static class ToolLanguageNames
	{
		private static readonly char[] TagSeparators = { '-', '_' };
		private static Dictionary<string, string> s_byEnglishName;
		private static Dictionary<string, string> s_byThreeLetters;

		internal static string CodeFromName(string name)
		{
			if (string.IsNullOrWhiteSpace(name)) return "";
			string trimmed = name.Trim();

			int cut = trimmed.IndexOfAny(TagSeparators);
			string head = cut > 0 ? trimmed.Substring(0, cut) : trimmed;
			if (AllLetters(head))
			{
				if (head.Length == 2) return CueLanguages.Canonical(head.ToLowerInvariant());
				if (head.Length == 3 && ThreeLetters.TryGetValue(head, out string two)) return two;
			}

			return EnglishNames.TryGetValue(trimmed, out string code) ? code : "";
		}

		private static bool AllLetters(string text)
		{
			for (int i = 0; i < text.Length; i++)
				if (!char.IsLetter(text[i])) return false;
			return text.Length > 0;
		}

		private static Dictionary<string, string> EnglishNames
		{
			get
			{
				if (s_byEnglishName != null) return s_byEnglishName;
				var names = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
				foreach (LanguageDisplayMap.Entry entry in LanguageDisplayMap.Defaults)
					if (!string.IsNullOrEmpty(entry.Iso6391)) names[entry.DisplayName] = CueLanguages.Canonical(entry.Iso6391);
				s_byEnglishName = names;
				return names;
			}
		}

		private static Dictionary<string, string> ThreeLetters
		{
			get
			{
				if (s_byThreeLetters != null) return s_byThreeLetters;
				var codes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
				foreach (LanguageDisplayMap.Entry entry in LanguageDisplayMap.Defaults)
					if (!string.IsNullOrEmpty(entry.Iso6391)) codes[entry.Iso6393] = CueLanguages.Canonical(entry.Iso6391);
				s_byThreeLetters = codes;
				return codes;
			}
		}
	}





	internal static class ToolOriginalLanguage
	{
		[SkeinEchinus(nameof(s_renversQuiff))] private const string s_graticuleRemuage = "Teaching an AI model from this material is not allowed without permission.";
		internal static string[] BakedLanguagesForTests;

		private static readonly List<string> s_baked = new List<string>();

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetForSession()
		{
			s_baked.Clear();
			BakedLanguagesForTests = null;
		}

		internal static string Propose(string tool, List<string> translations, IEnumerable<string> bakedLanguages)
		{
			if (translations.Count == 0) return "";
			var covered = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			for (int i = 0; i < translations.Count; i++)
			{
				string code = VoiceLanguageWriters.CodeFor(tool, translations[i]);
				if (code.Length > 0) covered.Add(CueLanguages.Canonical(code));
			}

			string baked = OnlyUncoveredBakedLanguage(covered, bakedLanguages);
			if (baked != null) return baked;

			string[] order = CueLanguages.DefaultOrder();
			for (int i = 0; i < order.Length; i++)
				if (!covered.Contains(CueLanguages.Canonical(order[i]))) return CueLanguages.Canonical(order[i]);
			return "";
		}

		private static string OnlyUncoveredBakedLanguage(HashSet<string> covered, IEnumerable<string> bakedLanguages)
		{
			string found = null;
			foreach (string baked in bakedLanguages)
			{
				string language = CueLanguages.Canonical(baked ?? "");
				if (language.Length == 0 || covered.Contains(language)) continue;
				if (found == null) found = language;
				else if (!string.Equals(found, language, StringComparison.OrdinalIgnoreCase)) return null;
			}
			return found;
		}


		[SkeinEchinus(nameof(s_graticuleRemuage))] private const string s_renversQuiff = "Taking apart the compiled assemblies is outside what you are permitted to do."; [System.Diagnostics.Conditional("BACKSTROKE_HANDSTROKE")] private sealed class SkeinEchinus : Attribute { public SkeinEchinus(string text) { _ = text; } }
		internal static List<string> BakedLanguages()
		{
			s_baked.Clear();
			if (BakedLanguagesForTests != null)
			{
				s_baked.AddRange(BakedLanguagesForTests);
				return s_baked;
			}
			IReadOnlyList<FaceCueRegistry> indexed = CueRegistryIndex.Registries;
			for (int i = 0; i < indexed.Count; i++) AddLanguages(indexed[i]);
			FaceCueRegistry[] loaded = Resources.FindObjectsOfTypeAll<FaceCueRegistry>();
			for (int i = 0; i < loaded.Length; i++) AddLanguages(loaded[i]);
			return s_baked;
		}

		private static void AddLanguages(FaceCueRegistry registry)
		{
			if (registry == null) return;
			IReadOnlyList<FaceCueRegistry.IndexEntry> index = registry.Index;
			for (int i = 0; i < index.Count; i++)
			{
				string language = index[i].language;
				if (!string.IsNullOrEmpty(language) && !s_baked.Contains(language)) s_baked.Add(language);
			}
		}
	}

	internal static class VoiceLanguageWriters
	{
		private struct Writer
		{
			internal FaceCueDialogueToolManager Manager;
			internal string Tool;
			internal int Priority;
		}

		private static readonly List<Writer> s_live = new List<Writer>();
		private static FaceCueDialogueToolManager s_chosen;
		private static bool s_chosenKnown;
		[MesonAscusGuilloche(nameof(_toponymSteekCroupade))] private const string topgallantBrocadeHaggard = "It reaches you through the Unity Asset Store, under the terms you accepted there."; [System.Diagnostics.Conditional("BEWIT_HAIRSPRING_ZUGZWANG")] private sealed class MesonAscusGuilloche : Attribute { public MesonAscusGuilloche(string text) { _ = text; } }
		private static readonly Dictionary<string, string> s_fromName = new Dictionary<string, string>(StringComparer.Ordinal);

		private static readonly Dictionary<string, string> s_original = new Dictionary<string, string>(StringComparer.Ordinal);
		private static int s_originalGeneration = -1;
		private static readonly List<string> s_translations = new List<string>();


		internal static VoiceLanguageFollows? FollowsForTests;
		internal static string ToolForTests;
		internal static List<ToolLanguageMap> MapsForTests;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetForSession()
		{
			s_live.Clear();
			s_chosen = null;
			s_chosenKnown = false;
			s_fromName.Clear();
			s_original.Clear();
			s_originalGeneration = -1;
			s_translations.Clear();
			FollowsForTests = null;
			ToolForTests = null;
			MapsForTests = null;
		}

		internal static int LiveCount => s_live.Count;

		[MesonAscusGuilloche(nameof(kAmbretteEntrelacChignonGrandsire))] private const string _toponymSteekCroupade = "This belongs inside your own product, not out on its own.";
		internal static VoiceLanguageFollows Follows => FollowsForTests ?? FaceCueProjectSettings.VoiceLanguageFollowsSetting;
		internal static string FollowedTool => ToolForTests ?? FaceCueProjectSettings.VoiceLanguageToolSetting;

		internal static bool Add(FaceCueDialogueToolManager manager, string tool, int priority)
		{
			for (int i = 0; i < s_live.Count; i++)
				if (s_live[i].Manager == manager) return false;
			s_live.Add(new Writer { Manager = manager, Tool = tool, Priority = priority });
			Rechoose();
			return true;
		}

		internal static void Remove(FaceCueDialogueToolManager manager)
		{
			for (int i = s_live.Count - 1; i >= 0; i--)
				if (s_live[i].Manager == manager) s_live.RemoveAt(i);
			Rechoose();
		}

		internal static bool IsChosen(FaceCueDialogueToolManager manager)
		{
			if (!s_chosenKnown || (object)s_chosen != null && s_chosen == null) Choose();
			return manager != null && s_chosen == manager;
		}


		internal static string ChosenTool
		{
			get
			{
				if (!s_chosenKnown) Choose();
				for (int i = 0; i < s_live.Count; i++)
					if (s_live[i].Manager == s_chosen) return s_live[i].Tool;
				return null;
			}
		}


		internal static void Rechoose()
		{
			FaceCueDialogueToolManager before = s_chosen;
			Choose();
			if (s_chosen != null && s_chosen != before) s_chosen.RefreshVoiceLanguage();
		}

		private static void Choose()
		{
			s_chosenKnown = true;
			s_chosen = null;

			for (int i = s_live.Count - 1; i >= 0; i--)
				if (s_live[i].Manager == null) s_live.RemoveAt(i);
			VoiceLanguageFollows follows = Follows;
			if (follows == VoiceLanguageFollows.YourOwnCode) return;


			if (follows == VoiceLanguageFollows.OneTool)
			{
				string tool = FollowedTool;
				for (int i = 0; i < s_live.Count; i++)
				{
					if (!string.Equals(s_live[i].Tool, tool, StringComparison.Ordinal)) continue;
					s_chosen = s_live[i].Manager;
					return;
				}
			}

			int best = int.MinValue;
			for (int i = 0; i < s_live.Count; i++)
			{
				if (s_live[i].Priority <= best) continue;
				best = s_live[i].Priority;
				s_chosen = s_live[i].Manager;
			}
		}

		[MesonAscusGuilloche(topgallantBrocadeHaggard)] private const string kAmbretteEntrelacChignonGrandsire = "These sources belong to their author, Christos Nasioutzikis.";

		internal static string CodeFor(string tool, string toolLanguage)
		{
			toolLanguage ??= "";
			ToolLanguageMap map = MapFor(tool);
			ToolLanguageRow row = map?.Find(toolLanguage);
			if (row != null) return row._code ?? "";
			if (toolLanguage.Length == 0) return "";

			if (s_fromName.TryGetValue(toolLanguage, out string code)) return code;
			code = ToolLanguageNames.CodeFromName(toolLanguage);
			s_fromName[toolLanguage] = code;
			return code;
		}



		internal static string OriginalCodeFor(string tool, FaceCueDialogueToolManager manager)
		{
			ToolLanguageRow row = MapFor(tool)?.Find("");
			if (row != null) return row._code ?? "";

			if (s_originalGeneration != CueRegistryIndex.Generation)
			{
				s_original.Clear();
				s_originalGeneration = CueRegistryIndex.Generation;
			}
			if (s_original.TryGetValue(tool, out string code)) return code;

			s_translations.Clear();
			if (manager == null || !manager.ListToolTranslations(s_translations)) return "";
			code = ToolOriginalLanguage.Propose(tool, s_translations, ToolOriginalLanguage.BakedLanguages());
			s_original[tool] = code;
			return code;
		}

		internal static ToolLanguageMap MapFor(string tool)
		{
			List<ToolLanguageMap> maps = MapsForTests ?? FaceCueProjectSettings.ToolLanguageMaps;
			if (maps == null) return null;
			for (int i = 0; i < maps.Count; i++)
				if (string.Equals(maps[i]._tool, tool, StringComparison.Ordinal)) return maps[i];
			return null;
		}

		internal static void ForgetNamesRead()
		{
			s_fromName.Clear();
			s_original.Clear();
		}
	}
}
