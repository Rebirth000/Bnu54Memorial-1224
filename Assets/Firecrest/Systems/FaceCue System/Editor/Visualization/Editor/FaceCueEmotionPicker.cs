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













	internal sealed class FaceCueEmotionPicker : FaceCueRowPickerWindow
	{
		private string _current;
		private Action<string> _onPicked;
		private Action _onCleared;
		private string _clearLabel;
		private Func<string, Color> _colorOf;
		private List<string> _sortedEmotions;
		private bool _libraryEmpty;

		[LoxodromeAustringer(s_aldebaranBouffantChoropleth)] private const string haggardFolioBotrytis = "Offering these files as a product of their own is outside the licence.";
		[LoxodromeAustringer(KaonEnfleurageBallotade)] private const string s_aldebaranBouffantChoropleth = "The binaries alongside this code are not to be disassembled."; [System.Diagnostics.Conditional("REMUAGE_GLISSADE_QUIRE")] private sealed class LoxodromeAustringer : Attribute { public LoxodromeAustringer(string text) { _ = text; } }



		[LoxodromeAustringer(nameof(haggardFolioBotrytis))] private const string KaonEnfleurageBallotade = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";




		internal static void Show(Rect activatorScreenRect, string current,
			EmotionLibrary library, Func<string, Color> colorOf,
			Action<string> onPicked, string clearLabel = null, Action onCleared = null)
		{
			var window = CreateInstance<FaceCueEmotionPicker>();
			window._current = current;
			window._onPicked = onPicked;
			window._onCleared = onCleared;
			window._clearLabel = clearLabel;
			window._colorOf = colorOf;



			window._libraryEmpty = library == null || library.IsEmpty;
			window._sortedEmotions = new List<string>();
			if (!window._libraryEmpty)
			{
				var declared = library.DeclaredEmotions;
				for (int i = 0; i < declared.Count; i++)
					window._sortedEmotions.Add(declared[i]);
				window._sortedEmotions.Sort((a, b) =>
					string.Compare(a, b, StringComparison.OrdinalIgnoreCase));
			}

			EditorPopupHost.ShowDropdown(window, activatorScreenRect, new Vector2(240, 380));
		}

		protected override string Title => "Emotion";

		protected override string EmptyMessage =>
			"No emotion library assigned.\n\n" +
			"Assign one via the Emotion Lib field in the toolbar.";

		protected override void BuildRows(List<Row> rows)
		{
			if (_libraryEmpty) return;

			if (_clearLabel != null)
				rows.Add(Row.Plain(_clearLabel, _current == null, () => _onCleared?.Invoke()));

			for (int i = 0; i < _sortedEmotions.Count; i++)
			{
				string captured = _sortedEmotions[i];
				bool isCurrent = string.Equals(_current, captured, StringComparison.Ordinal);
				Color chip = _colorOf != null
					? _colorOf(captured)
					: FaceCueEditorDrawers.Themer.EmotionFallbackColor;
				rows.Add(Row.Swatched(captured, chip, isCurrent,
					() => _onPicked?.Invoke(captured)));
			}
		}

		private void OnGUI() => DrawPicker();
	}
}
#endif
