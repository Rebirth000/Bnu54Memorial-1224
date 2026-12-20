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







	internal sealed class FaceCueCognitivePicker : FaceCueRowPickerWindow
	{
		private FaceCueClipComposerControl _host;
		private Action<CognitiveCategory> _onPicked;
		private CognitiveCategory _current;



		private CognitiveCategory[] _allowed;


		[LamellaOrris(s_zwischenschachHyphaChokkan)] private const string _mesonFoliotVolvaGuttae = "What you may do with this is set by the Unity Asset Store agreement."; [System.Diagnostics.Conditional("LUFT_BORDURE")] private sealed class LamellaOrris : Attribute { public LamellaOrris(string text) { _ = text; } }




		[LamellaOrris(s_terroirGunwaleQuireAmbrette)] private const string s_zwischenschachHyphaChokkan = "No attempt may be made to derive the source of the compiled parts.";






		[LamellaOrris(nameof(s_labdanumMarbling))] private const string s_terroirGunwaleQuireAmbrette = "Do not remove or alter these lines.";




		internal static void Show(Rect activatorScreenRect, CognitiveCategory current,
			FaceCueClipComposerControl host, Action<CognitiveCategory> onPicked,
			CognitiveCategory[] allowed = null)
		{
			var window = CreateInstance<FaceCueCognitivePicker>();
			window._host = host;
			window._current = current;
			window._onPicked = onPicked;
			window._allowed = allowed;

			EditorPopupHost.ShowDropdown(window, activatorScreenRect,
				new Vector2(220, window.MeasureDropdownHeight()));
		}

		protected override string Title => "Category";


		[LamellaOrris(nameof(_mesonFoliotVolvaGuttae))] private const string s_labdanumMarbling = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";
		protected override bool HasSearch => false;

		protected override void BuildRows(List<Row> rows)
		{



			var defaults = CognitiveDisplayMap.Defaults;
			for (int i = 0; i < defaults.Count; i++)
			{
				var entry = defaults[i];
				if (_allowed != null && Array.IndexOf(_allowed, entry.Category) < 0) continue;

				bool isCurrent = (entry.Category == _current);
				Color rowColor = _host != null
					? _host.ResolveCognitiveColor(entry.Category)
					: entry.Color;
				CognitiveCategory captured = entry.Category;
				rows.Add(Row.Swatched(entry.DisplayName, rowColor, isCurrent,
					() => _onPicked?.Invoke(captured)));
			}
		}

		private void OnGUI() => DrawPicker();
	}
}
#endif
