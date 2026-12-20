// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





#if UNITY_EDITOR && FACECUE_YARN_SPINNER
#nullable enable
using System;
using System.Collections.Generic;
using UnityEditor;
using Yarn.Markup;
using Yarn.Unity;
#if FACECUE_YARN_SPINNER_LOCALIZATION
using UnityEditor.Localization;
#endif

namespace Firecrest.Systems.FaceCue.Integrations.YarnSpinner
{
	internal static class YarnProjectIndex
	{
		private static readonly LineParser Parser = new LineParser();

		private static List<string>? _locales;
		private static List<string>? _speakers;
		private static bool _hooked;


		internal static IReadOnlyList<string> Locales
		{
			get
			{
				if (_locales == null) Read();
				return _locales!;
			}
		}


		internal static IReadOnlyList<string> Speakers
		{
			get
			{
				if (_speakers == null) Read();
				return _speakers!;
			}
		}

		internal static bool IsSpeaker(string? name)
		{
			if (string.IsNullOrEmpty(name)) return false;
			IReadOnlyList<string> speakers = Speakers;
			for (int i = 0; i < speakers.Count; i++)
				if (string.Equals(speakers[i], name, StringComparison.Ordinal)) return true;
			return false;
		}

		internal static void Forget()
		{
			_locales = null;
			_speakers = null;
		}

		private static void Read()
		{
			if (!_hooked)
			{
				_hooked = true;
				EditorApplication.projectChanged += Forget;
			}

			var locales = new List<string>();
			var speakers = new List<string>();
			var named = new HashSet<string>(StringComparer.Ordinal);
			var paths = new List<string>();
			var projectLocales = new List<string>();
			YarnSpinnerProject.CollectProjects(paths);
			foreach (string path in paths)
			{
				var project = AssetDatabase.LoadAssetAtPath<YarnProject>(path);
				if (project == null) continue;
				string baseLanguage = YarnSpinnerProject.BaseLanguage(project);

				CollectLocales(project, baseLanguage, projectLocales);
				for (int i = 0; i < projectLocales.Count; i++)
					if (!locales.Contains(projectLocales[i])) locales.Add(projectLocales[i]);

				Dictionary<string, string>? texts = BaseTexts(project, baseLanguage);
				if (texts == null) continue;
				foreach (string text in texts.Values)
				{
					string? name = SpeakerOf(text, baseLanguage);
					if (name != null && named.Add(name)) speakers.Add(name);
				}
			}
			speakers.Sort(StringComparer.CurrentCultureIgnoreCase);
			_locales = locales;
			_speakers = speakers;
		}

		private static void CollectLocales(YarnProject project, string baseLanguage, List<string> into)
		{
			into.Clear();
			if (!YarnSpinnerProject.UsesUnityLocalization(project))
			{
				YarnSpinnerProject.CollectBuiltInLocales(project, into);
				return;
			}
#if FACECUE_YARN_SPINNER_LOCALIZATION
			StringTableCollection? lines = YarnSpinnerProject.StringTables(project);
			if (lines != null)
			{
				YarnSpinnerProject.CollectUnityLocales(project, lines, into);
				return;
			}
#endif
			into.Add(baseLanguage);
		}


		private static Dictionary<string, string>? BaseTexts(YarnProject project, string baseLanguage)
		{
			if (!YarnSpinnerProject.UsesUnityLocalization(project))
				return YarnSpinnerProject.ReadBuiltIn(project, baseLanguage)?.Texts;
#if FACECUE_YARN_SPINNER_LOCALIZATION
			StringTableCollection? lines = YarnSpinnerProject.StringTables(project);
			return lines != null ? YarnSpinnerProject.ReadUnity(lines, null, baseLanguage).Texts : null;
#else
			return null;
#endif
		}


		internal static string? SpeakerOf(string? text, string locale)
		{
			if (text == null || text.Length == 0) return null;
			try
			{
				MarkupParseResult parsed = Parser.ParseString(text, locale);
				if (parsed.TryGetAttributeWithName(LineParser.CharacterAttribute, out MarkupAttribute character)
				    && character.Properties.TryGetValue("name", out MarkupValue name)
				    && !string.IsNullOrEmpty(name.StringValue))
					return name.StringValue;
			}
			catch (Exception)
			{

			}
			return null;
		}
	}
}
#endif
