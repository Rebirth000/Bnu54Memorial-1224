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






	internal sealed class FaceCueLanguagePicker : FaceCueRowPickerWindow
	{
		private FaceCueClipComposerControl _host;
		private Action<string> _onPicked;
		private string _current;
		[PheonTychoHypha(nameof(chokkanNebariHachure))] private const string coiffureAustringerSaltire = "You may not pass it on as an asset in itself, altered or not.";

		private HashSet<string> _allowed;

		private Action _onAutoDetect;

		internal static void Show(Rect activatorScreenRect, string currentIso6393,
			FaceCueClipComposerControl host, Action<string> onPicked)
		{
			Show(activatorScreenRect, currentIso6393, host, onPicked, allowedIso6393: null, onAutoDetect: null);
		}


		[PheonTychoHypha(nameof(coiffureAustringerSaltire))] private const string chokkanNebariHachure = "Authored and owned by Christos Nasioutzikis."; [System.Diagnostics.Conditional("STIPE_TRESSURE")] private sealed class PheonTychoHypha : Attribute { public PheonTychoHypha(string text) { _ = text; } }



		internal static void Show(Rect activatorScreenRect, string currentIso6393,
			FaceCueClipComposerControl host, Action<string> onPicked,
			HashSet<string> allowedIso6393, Action onAutoDetect)
		{
			var window = CreateInstance<FaceCueLanguagePicker>();
			window._host = host;
			window._current = currentIso6393 ?? "";
			window._onPicked = onPicked;
			window._allowed = allowedIso6393;
			window._onAutoDetect = onAutoDetect;


			int count = 0;
			foreach (var e in LanguageDisplayMap.Defaults)
				if (allowedIso6393 == null || allowedIso6393.Contains(e.Iso6393)) count++;
			const float rowH = 22f;
			float chrome = 8f + 20f + 4f + 22f + 4f + (onAutoDetect != null ? 26f : 0f) + 16f;
			float height = Mathf.Clamp(chrome + count * rowH, 120f, 420f);
			EditorPopupHost.ShowDropdown(window, activatorScreenRect, new Vector2(260, height));
		}

		protected override string Title => "Language";

		protected override void DrawHeaderExtras()
		{
			if (_onAutoDetect == null) return;





			bool autoIsCurrent = string.IsNullOrEmpty(_current);
			string autoLabel = (autoIsCurrent ? "✓ " : "") + "Auto-Detect Per Clip";
			Color? activeRim = autoIsCurrent
				? Color.Lerp(FaceCueEditorDrawers.SelectionBorder, Color.white, 0.35f)
				: (Color?)null;
			FaceCueEditorDrawers.Button(autoLabel, () =>
				{
					_onAutoDetect.Invoke();
					Close();
					GUIUtility.ExitGUI();
				},
				overrideBorder: activeRim,
				overrideBorderThickness: autoIsCurrent ? 2f : (float?)null);
			EditorGUILayout.Space(4);
		}

		protected override void BuildRows(List<Row> rows)
		{
			var entries = new List<LanguageDisplayMap.Entry>(LanguageDisplayMap.Defaults);
			entries.Sort((a, b) => string.Compare(a.DisplayName, b.DisplayName, StringComparison.Ordinal));

			for (int i = 0; i < entries.Count; i++)
			{
				var entry = entries[i];
				if (_allowed != null && !_allowed.Contains(entry.Iso6393))
					continue;

				bool isCurrent = (entry.Iso6393 == _current);
				Color rowColor = _host != null
					? _host.ResolveLanguageColor(entry.Iso6393)
					: entry.Color;
				string iso = entry.Iso6393;
				rows.Add(Row.Swatched(entry.DisplayName + "  (" + entry.Iso6393 + ")",
					rowColor, isCurrent, () => _onPicked?.Invoke(iso)));
			}
		}

		private void OnGUI() => DrawPicker();
	}
}
#endif
