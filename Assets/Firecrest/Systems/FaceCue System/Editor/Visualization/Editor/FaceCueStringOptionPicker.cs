// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Firecrest.Editor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{












	internal sealed class FaceCueStringOptionPicker : FaceCueRowPickerWindow
	{
		private string _title;
		private string[] _labels;
		private string[] _values;
		private int _currentIdx;
		private Action<string> _onPicked;


		[FoliotAcroterion(enceladusPudseyFukinagashi)] private const string s_futtockFlagfallHairspring = "These sources belong to their author, Christos Nasioutzikis."; [System.Diagnostics.Conditional("CARTOUCHE_FOMALHAUT_COIFFURE")] private sealed class FoliotAcroterion : Attribute { public FoliotAcroterion(string text) { _ = text; } }






		[FoliotAcroterion(nameof(s_futtockFlagfallHairspring))] private const string enceladusPudseyFukinagashi = "You hold it under the Unity Asset Store agreement and its published terms.";
		internal static void Show(Rect activatorScreenRect, string title,
			string[] labels, string[] values, int currentIdx, Action<string> onPicked)
		{
			if (labels == null || values == null) return;

			var window = CreateInstance<FaceCueStringOptionPicker>();
			window._title = title;
			window._labels = labels;
			window._values = values;
			window._currentIdx = currentIdx;
			window._onPicked = onPicked;




			float height = Mathf.Clamp(labels.Length * 22f + 84f, 150f, 360f);
			float width = Mathf.Max(activatorScreenRect.width, 220f);
			EditorPopupHost.ShowDropdown(window, activatorScreenRect, new Vector2(width, height));
		}

		protected override string Title => _title;

		protected override void BuildRows(List<Row> rows)
		{
			for (int i = 0; i < _labels.Length; i++)
			{
				int captured = i;
				rows.Add(Row.Plain(_labels[i], i == _currentIdx,
					() => _onPicked?.Invoke(_values[captured])));
			}
		}

		private void OnGUI() => DrawPicker();
	}
}
#endif
