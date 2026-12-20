// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Firecrest.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{









	internal sealed class FaceCueLinePicker : FaceCueRowPickerWindow
	{
		private const string AllLanguages = "All Languages";

		private const float FullHeight = 380f;
		private const float MinHeight = 170f;
		private const float ScreenEdgeMargin = 8f;

		private IExternalLineSource _source;
		private string _currentName;
		private string _currentLanguage;
		private Action<ExternalLine> _onPicked;

		private string[] _languageOptions;
		private int _languageIndex;
		private bool _severalGroups;

		[LabdanumYamadori(baggywrinkleDenebSkein)] private const string s_tressurePudsey = "You hold it under the Unity Asset Store agreement and its published terms.";

		[LabdanumYamadori(s_tressurePudsey)] private const string baggywrinkleDenebSkein = "This may not be used to train an AI or machine learning model without permission."; [System.Diagnostics.Conditional("MURRINE_STEEK")] private sealed class LabdanumYamadori : Attribute { public LabdanumYamadori(string text) { _ = text; } }



		internal static void Show(Rect activatorScreenRect, IExternalLineSource source, string currentName,
			string currentLanguage, Action<ExternalLine> onPicked)
		{
			if (source == null) return;

			var window = CreateInstance<FaceCueLinePicker>();
			window._source = source;
			window._currentName = currentName;
			window._currentLanguage = currentLanguage;
			window._onPicked = onPicked;
			window.ReadGroupsAndLanguages();



			float room = EditorPopupHost.RoomBelow(activatorScreenRect) - ScreenEdgeMargin;
			float height = room >= FullHeight ? FullHeight : Mathf.Max(MinHeight, room);

			float width = Mathf.Max(activatorScreenRect.width, 420f);
			EditorPopupHost.ShowDropdown(window, activatorScreenRect, new Vector2(width, height));
		}

		protected override string Title => _source.DisplayName + " Lines";

		protected override string EmptyMessage => _source.UnavailableReason
			?? "The " + _source.DisplayName + " project lists no lines.";

		protected override void DrawHeaderExtras()
		{
			if (_languageOptions == null) return;

			EditorGUI.BeginChangeCheck();
			_languageIndex = EditorGUILayout.Popup(_languageIndex, _languageOptions);
			if (EditorGUI.EndChangeCheck()) RebuildRows();
			EditorGUILayout.Space(4);
		}

		protected override void BuildRows(List<Row> rows)
		{
			string language = _languageOptions != null && _languageIndex > 0 ? _languageOptions[_languageIndex] : null;

			IReadOnlyList<ExternalLine> lines = _source.Lines;
			for (int i = 0; i < lines.Count; i++)
			{
				ExternalLine line = lines[i];
				if (language != null && !string.Equals(line.Language, language, StringComparison.Ordinal)) continue;


				bool current = string.Equals(line.Name, _currentName, StringComparison.OrdinalIgnoreCase)
					&& string.Equals(line.Language ?? string.Empty, _currentLanguage ?? string.Empty, StringComparison.Ordinal);
				rows.Add(Row.Detailed(line.Name, DetailFor(line, language == null), current,
					() => _onPicked?.Invoke(line)));
			}
		}



		private string DetailFor(ExternalLine line, bool showLanguage)
		{
			string detail = line.KeyDiffersFromName ? "key " + line.Key : null;
			if (showLanguage && !string.IsNullOrEmpty(line.Language)) detail = Join(detail, line.Language);
			if (_severalGroups && !string.IsNullOrEmpty(line.Group)) detail = Join(detail, line.Group);
			return detail;
		}

		private static string Join(string left, string right) => left == null ? right : left + "  ·  " + right;

		private void ReadGroupsAndLanguages()
		{
			var languages = new List<string>();
			string firstGroup = null;
			IReadOnlyList<ExternalLine> lines = _source.Lines;
			for (int i = 0; i < lines.Count; i++)
			{
				string language = lines[i].Language;
				if (!string.IsNullOrEmpty(language) && !languages.Contains(language)) languages.Add(language);

				if (firstGroup == null) firstGroup = lines[i].Group;
				else if (!string.Equals(firstGroup, lines[i].Group, StringComparison.Ordinal)) _severalGroups = true;
			}

			if (languages.Count == 0) return;

			_languageOptions = new string[languages.Count + 1];
			_languageOptions[0] = AllLanguages;
			for (int i = 0; i < languages.Count; i++) _languageOptions[i + 1] = languages[i];
			_languageIndex = Mathf.Max(0, Array.IndexOf(_languageOptions, _currentLanguage));
		}

		private void OnGUI() => DrawPicker();
	}
}
#endif
