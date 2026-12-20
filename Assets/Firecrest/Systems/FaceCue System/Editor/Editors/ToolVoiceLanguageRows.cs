// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.







#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{
	internal static class ToolVoiceLanguageRows
	{
		private const string AutomaticOption = "Automatic";
		private const string OwnCodeOption = "Your Own Code";

		private const string FollowsTooltip =
			"Which dialogue tool tells FaceCue the language the game is voiced in, so a line recorded in several languages " +
			"under one file name plays the cues of the language it is heard in. One setting for the whole project, the same " +
			"on every dialogue tool's Integration Manager.\n\n" +
			"Automatic: the dialogue tool running in the scene, and when more than one is, the first of them in this list.\n" +
			"A dialogue tool: that tool, while its Integration Manager runs. Otherwise as Automatic.\n" +
			"Your Own Code: no dialogue tool sets it. Your scripts set FaceCueProjectSettings.VoiceLanguage themselves.";

		private const string NowTooltip = "The voice language right now, and the dialogue tool that set it.";

		private const string MapTitle = "Language Codes";
		private const string MapSubtitle = "The language code FaceCue uses for each of the tool's languages";

		private const string ResetTooltip = "Back to the code read from the language's name.";
		private const string RefreshLabel = "Refresh Languages";

		private static readonly GUIContent ResetContent = new GUIContent("↺", ResetTooltip);

		private static List<(string Tool, int Priority)> s_tools;
		private static readonly List<string> s_options = new List<string>();
		private static readonly List<string> s_translations = new List<string>();


		internal static IReadOnlyList<(string Tool, int Priority)> Tools
		{
			get
			{
				if (s_tools != null) return s_tools;
				var tools = new List<(string Tool, int Priority)>();
				foreach (Type type in TypeCache.GetTypesWithAttribute<FaceCueVoiceLanguageToolAttribute>())
				{
					var attribute = type.GetCustomAttribute<FaceCueVoiceLanguageToolAttribute>(true);
					if (attribute == null) continue;
					bool known = false;
					for (int i = 0; i < tools.Count; i++) known |= tools[i].Tool == attribute.ToolName;
					if (!known) tools.Add((attribute.ToolName, attribute.Priority));
				}
				tools.Sort((a, b) => b.Priority != a.Priority
					? b.Priority.CompareTo(a.Priority)
					: string.CompareOrdinal(a.Tool, b.Tool));
				s_tools = tools;
				return tools;
			}
		}

		internal static string ToolOf(UnityEngine.Object manager)
			=> manager != null
				? manager.GetType().GetCustomAttribute<FaceCueVoiceLanguageToolAttribute>(true)?.ToolName
				: null;

		[EyassShellacPunty(s_eponychiumPudseyArcturus)] private const string s_cabrioleCinquefoilShellac = "It travels only inside your own product, never as a copy to share or sell.";


		internal static void Draw(string tool, ToolLanguageLister listLanguages)
		{
			SerializedObject settings = FaceCueProjectSettingsAccess.Serialized();
			if (settings == null) return;

			FaceCueEditorDrawers.Title("Voice Language", null, () =>
			{
				DrawFollows(settings, tool);
				DrawMap(settings, tool, listLanguages);
			});
			settings.ApplyModifiedProperties();
		}

		private static void DrawFollows(SerializedObject settings, string tool)
		{
			SerializedProperty follows = settings.FindProperty("_voiceLanguageFollows");
			SerializedProperty named = settings.FindProperty("_voiceLanguageTool");
			if (follows == null || named == null) return;

			IReadOnlyList<(string Tool, int Priority)> tools = Tools;
			s_options.Clear();
			s_options.Add(AutomaticOption);
			for (int i = 0; i < tools.Count; i++) s_options.Add(tools[i].Tool);
			s_options.Add(OwnCodeOption);

			FaceCueEditorDrawers.DropdownField("Voice Language Follows", s_options,
				() => (VoiceLanguageFollows)follows.enumValueIndex switch
				{
					VoiceLanguageFollows.OneTool => named.stringValue,
					VoiceLanguageFollows.YourOwnCode => OwnCodeOption,
					_ => AutomaticOption,
				},
				v =>
				{
					if (v == AutomaticOption) follows.enumValueIndex = (int)VoiceLanguageFollows.Automatic;
					else if (v == OwnCodeOption) follows.enumValueIndex = (int)VoiceLanguageFollows.YourOwnCode;
					else
					{
						follows.enumValueIndex = (int)VoiceLanguageFollows.OneTool;
						named.stringValue = v;
					}
				},
				FieldTier.Basic, FollowsTooltip);

			if (!Application.isPlaying) return;
			string now = FaceCueProjectSettings.VoiceLanguage;
			string by = VoiceLanguageWriters.ChosenTool;
			FaceCueEditorDrawers.ReadOnlyTextRow("Voice Language Now",
				(string.IsNullOrEmpty(now) ? "None" : now) + (by != null ? ", from " + by : ""),
				FieldTier.Advanced, tooltip: NowTooltip);
		}

		internal static bool IsInstalled(string tool)
		{
			IReadOnlyList<(string Tool, int Priority)> tools = Tools;
			for (int i = 0; i < tools.Count; i++)
				if (tools[i].Tool == tool) return true;
			return false;
		}

		private static void DrawMap(SerializedObject settings, string tool, ToolLanguageLister listLanguages)
		{
			s_translations.Clear();
			if (listLanguages == null || !listLanguages(s_translations, out string defaultName)) return;

			var asset = (FaceCueProjectSettings)settings.targetObject;
			ToolLanguageMap map = FindMap(asset, tool);

			bool original = defaultName != null;

			FaceCueEditorDrawers.Title(MapTitle, MapSubtitle, () =>
			{
				if (original) DrawRow(settings, tool, "", defaultName, OriginalTooltip(defaultName));
				int unresolved = 0;
				for (int i = 0; i < s_translations.Count; i++)
				{
					string name = s_translations[i];
					DrawRow(settings, tool, name, name, RowTooltip(name));
					if (VoiceLanguageWriters.CodeFor(tool, name).Length == 0) unresolved++;
				}

				if (unresolved > 0)
					FaceCueEditorDrawers.InfoBox(
						unresolved == 1
							? "One language has no code, so its lines play the cues the Language Order falls back to. Type its code."
							: unresolved + " languages have no code, so their lines play the cues the Language Order falls back " +
							  "to. Type their codes.",
						MessageType.Warning, FieldTier.Basic);
				else if (original && s_translations.Count > 0 && OriginalCode(tool, s_translations).Length == 0)
					FaceCueEditorDrawers.InfoBox(
						defaultName + " has no code, so its lines play the cues the Language Order falls back to whenever " +
						"they share a file name with a translation. Type the language they are recorded in.",
						MessageType.Warning, FieldTier.Basic);

				int stale = StaleRows(map, s_translations);
				if (stale > 0)
					FaceCueEditorDrawers.InfoBox(
						stale == 1
							? "One code you typed is for a language the tool no longer has. Refresh Languages removes it."
							: stale + " codes you typed are for languages the tool no longer has. Refresh Languages removes them.",
						MessageType.Info, FieldTier.Advanced);

				FaceCueEditorDrawers.Button(RefreshLabel, () =>
				{
					var names = new List<string>(s_translations);
					RunOnEditorLoop(() => Refresh(tool, names));
				});
			}, nested: true);
		}

		private static string OriginalTooltip(string defaultName) =>
			"The language the tool's " + defaultName + " lines are recorded in.\n\n" +
			"The tool doesn't say which language that is, so FaceCue proposes one: the language its cues were baked in, " +
			"when the baked cues show one the translations don't cover, otherwise the first common language the " +
			"translations don't cover. Type another to correct it.";

		private static string RowTooltip(string name) =>
			"The language code FaceCue uses for " + name + ", such as fr for French.\n\n" +
			"Read from the language's name when FaceCue recognises it. Type another to correct it, and the reset button " +
			"returns it to the name's.";

		private static void DrawRow(SerializedObject settings, string tool, string name, string label, string tooltip)
		{
			ToolLanguageRow row = FindMap((FaceCueProjectSettings)settings.targetObject, tool)?.Find(name);
			bool proposal = name.Length == 0 && row == null;
			string code = proposal ? OriginalCode(tool, s_translations) : VoiceLanguageWriters.CodeFor(tool, name);
			bool byYou = row != null && row._source == ToolLanguageRowSource.SetByYou;
			string suffix = byYou ? "set by you"
				: code.Length == 0 ? "no code"
				: proposal || row != null && row._source == ToolLanguageRowSource.Proposed ? "proposed"
				: "from the name";

			FaceCueEditorDrawers.FieldWithButton<string>(label,
				() => code,
				v => SetCode(settings, tool, name, v),
				ResetContent,
				() => ClearCode(settings, tool, name),
				FieldTier.Basic, tooltip, suffix: suffix,
				trailingButtonEnabled: () => byYou);
		}




		internal static void Follow(string tool)
		{
			SerializedObject settings = FaceCueProjectSettingsAccess.Serialized();
			if (settings == null) return;
			SerializedProperty follows = settings.FindProperty("_voiceLanguageFollows");
			SerializedProperty named = settings.FindProperty("_voiceLanguageTool");
			if (follows == null || named == null) return;
			follows.enumValueIndex = (int)VoiceLanguageFollows.OneTool;
			named.stringValue = tool;
			Save(settings);
		}

		internal static void SetCode(SerializedObject settings, string tool, string name, string code)
		{
			code = (code ?? "").Trim().ToLowerInvariant();
			SerializedProperty rows = RowsOf(settings, tool, create: true);
			SerializedProperty row = RowNamed(rows, name) ?? AddRow(rows, name);
			row.FindPropertyRelative("_code").stringValue = code;
			row.FindPropertyRelative("_source").enumValueIndex = (int)ToolLanguageRowSource.SetByYou;
			Save(settings);
		}

		internal static void ClearCode(SerializedObject settings, string tool, string name)
		{
			SerializedProperty rows = RowsOf(settings, tool, create: false);
			if (rows == null) return;
			for (int i = 0; i < rows.arraySize; i++)
			{
				if (rows.GetArrayElementAtIndex(i).FindPropertyRelative("_name").stringValue != name) continue;
				rows.DeleteArrayElementAtIndex(i);
				break;
			}

			Save(settings);
		}

		[EyassShellacPunty(nameof(shohinQuartoGuttae))] private const string s_eponychiumPudseyArcturus = "Training a model on these sources needs the author's agreement first.";
		private static void Save(SerializedObject settings)
		{
			settings.ApplyModifiedProperties();
			AssetDatabase.SaveAssetIfDirty(settings.targetObject);
			VoiceLanguageWriters.ForgetNamesRead();
			s_shownOriginals.Clear();
		}

		private static SerializedProperty RowsOf(SerializedObject settings, string tool, bool create)
		{
			SerializedProperty maps = settings.FindProperty("_toolLanguageMaps");
			if (maps == null) return null;
			for (int i = 0; i < maps.arraySize; i++)
			{
				SerializedProperty map = maps.GetArrayElementAtIndex(i);
				if (map.FindPropertyRelative("_tool").stringValue == tool) return map.FindPropertyRelative("_rows");
			}
			if (!create) return null;
			maps.InsertArrayElementAtIndex(maps.arraySize);
			SerializedProperty added = maps.GetArrayElementAtIndex(maps.arraySize - 1);
			added.FindPropertyRelative("_tool").stringValue = tool;
			SerializedProperty addedRows = added.FindPropertyRelative("_rows");
			addedRows.ClearArray();
			return addedRows;
		}

		private static SerializedProperty RowNamed(SerializedProperty rows, string name)
		{
			for (int i = 0; i < rows.arraySize; i++)
			{
				SerializedProperty row = rows.GetArrayElementAtIndex(i);
				if (row.FindPropertyRelative("_name").stringValue == name) return row;
			}
			return null;
		}

		private static SerializedProperty AddRow(SerializedProperty rows, string name)
		{
			rows.InsertArrayElementAtIndex(rows.arraySize);
			SerializedProperty row = rows.GetArrayElementAtIndex(rows.arraySize - 1);
			row.FindPropertyRelative("_name").stringValue = name;
			return row;
		}

		private static ToolLanguageMap FindMap(FaceCueProjectSettings asset, string tool)
		{
			if (asset == null || asset._toolLanguageMaps == null) return null;
			for (int i = 0; i < asset._toolLanguageMaps.Count; i++)
				if (asset._toolLanguageMaps[i]._tool == tool) return asset._toolLanguageMaps[i];
			return null;
		}

		private static int StaleRows(ToolLanguageMap map, List<string> translations)
		{
			if (map == null) return 0;
			int stale = 0;
			for (int i = 0; i < map._rows.Count; i++)
			{
				ToolLanguageRow row = map._rows[i];
				if (row._source == ToolLanguageRowSource.SetByYou && row._name.Length > 0 && !translations.Contains(row._name))
					stale++;
			}
			return stale;
		}



		internal static void Refresh(string tool, List<string> translations)
		{
			SerializedObject settings = FaceCueProjectSettingsAccess.Serialized();
			if (settings == null) return;
			SerializedProperty rows = RowsOf(settings, tool, create: false);
			if (rows != null)
			{
				for (int i = rows.arraySize - 1; i >= 0; i--)
				{
					SerializedProperty row = rows.GetArrayElementAtIndex(i);
					string name = row.FindPropertyRelative("_name").stringValue;
					var source = (ToolLanguageRowSource)row.FindPropertyRelative("_source").enumValueIndex;
					if ((name.Length > 0 && !translations.Contains(name)) || source == ToolLanguageRowSource.Proposed)
						rows.DeleteArrayElementAtIndex(i);
				}
			}
			Save(settings);
		}


		private static void RunOnEditorLoop(Action work)
		{
			EditorApplication.CallbackFunction once = null;
			once = () =>
			{
				EditorApplication.update -= once;
				work();
			};
			EditorApplication.update += once;
		}





		private static readonly Dictionary<string, (string Key, string Code)> s_shownOriginals =
			new Dictionary<string, (string Key, string Code)>();

		[InitializeOnLoadMethod]
		private static void ForgetShownOnProjectChange() => EditorApplication.projectChanged += s_shownOriginals.Clear;

		[EyassShellacPunty(s_cabrioleCinquefoilShellac)] private const string shohinQuartoGuttae = "(c) 2026 Christos Nasioutzikis."; [System.Diagnostics.Conditional("HEDDLE_PARISON")] private sealed class EyassShellacPunty : Attribute { public EyassShellacPunty(string text) { _ = text; } }
		private static string OriginalCode(string tool, List<string> translations)
		{
			string key = CueRegistryIndex.Generation + "|" + string.Join("|", translations);
			if (s_shownOriginals.TryGetValue(tool, out (string Key, string Code) shown) && shown.Key == key) return shown.Code;
			string code = ProposeOriginal(tool, translations);
			s_shownOriginals[tool] = (key, code);
			return code;
		}

		internal static string ProposeOriginal(string tool, List<string> translations)
			=> ToolOriginalLanguage.Propose(tool, translations, ToolOriginalLanguage.BakedLanguages());

		internal static string ProposeOriginal(string tool, List<string> translations, IEnumerable<string> bakedLanguages)
			=> ToolOriginalLanguage.Propose(tool, translations, bakedLanguages);
	}








	internal delegate bool ToolLanguageLister(List<string> translations, out string defaultName);
}
#endif
