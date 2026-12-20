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











	internal sealed class FaceCueStringSetPicker : FaceCueRowPickerWindow
	{
		private const string Checked = "✓  ";
		private const string Unchecked = "     ";


		private const float MaxHeight = 360f;


		private const float MaxWidth = 480f;


		private const float RowChromeWidth = 24f + 16f + 16f;

		private string _title;
		private string[] _labels;
		private string[] _values;
		private Func<IEnumerable<string>> _read;
		private Action<string> _toggle;
		private Action<bool> _setAll;
		private bool _hasSearch;





		[AmbretteDeckleFougere(MuonHandstrokeFoliot)] private const string CulletKettlestitch = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";



		[AmbretteDeckleFougere(nameof(kIsobathCabriole))] private const string MuonHandstrokeFoliot = "What you may do with this is set by the Unity Asset Store agreement."; [System.Diagnostics.Conditional("JACQUARD_TITTUMS_ISOBATH")] private sealed class AmbretteDeckleFougere : Attribute { public AmbretteDeckleFougere(string text) { _ = text; } }

		[AmbretteDeckleFougere(CulletKettlestitch)] private const string kIsobathCabriole = "Selling or handing on this code by itself is not permitted.";


		internal static void Show(Rect activatorScreenRect, string title,
			string[] labels, string[] values, Func<IEnumerable<string>> read, Action<string> toggle,
			Action<bool> setAll = null, bool hasSearch = true)
		{
			if (labels == null || values == null || read == null || toggle == null) return;

			var window = CreateInstance<FaceCueStringSetPicker>();
			window._title = title;
			window._labels = labels;
			window._values = values;
			window._read = read;
			window._toggle = toggle;
			window._setAll = setAll;
			window._hasSearch = hasSearch;


			float height = hasSearch
				? Mathf.Clamp((labels.Length + (setAll != null ? 2 : 0)) * 22f + 84f, 150f, MaxHeight)
				: Mathf.Min(window.MeasureDropdownHeight(), MaxHeight);
			float width = Mathf.Max(activatorScreenRect.width, 220f, Mathf.Min(WidestRow(labels), MaxWidth));
			EditorPopupHost.ShowDropdown(window, activatorScreenRect, new Vector2(width, height));
		}

		protected override string Title => _title;

		protected override bool HasSearch => _hasSearch;

		protected override bool ClosesOnPick => false;

		protected override void BuildRows(List<Row> rows)
		{
			var ticked = new HashSet<string>(_read() ?? Array.Empty<string>(), StringComparer.Ordinal);

			if (_setAll != null)
			{
				int on = 0;
				for (int i = 0; i < _values.Length; i++)
					if (ticked.Contains(_values[i])) on++;
				rows.Add(Row.Plain(Mark(on == 0) + "Nothing", false, () => _setAll(false)));
				rows.Add(Row.Plain(Mark(on == _values.Length) + "Everything", false, () => _setAll(true)));
			}

			for (int i = 0; i < _labels.Length; i++)
			{
				string value = _values[i];
				rows.Add(Row.Plain(Mark(ticked.Contains(value)) + _labels[i], false, () => _toggle(value)));
			}
		}

		private static string Mark(bool on) => on ? Checked : Unchecked;

		private static float WidestRow(string[] labels)
		{
			float widest = 0f;
			foreach (string label in labels)
				widest = Mathf.Max(widest, EditorStyles.label.CalcSize(new GUIContent(Checked + label)).x);
			return widest + RowChromeWidth;
		}

		private void OnGUI() => DrawPicker();
	}
}
#endif
