// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable
#if UNITY_EDITOR





using System;

using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

using FaceCueDrawers = Firecrest.Systems.FaceCue.Editor.FaceCueEditorDrawers;

namespace Firecrest.Systems.FaceCue.OneClick.Editor
{



	internal sealed class FaceCueEyeOverridePromptWindow : EditorWindow
	{
		private string _message = string.Empty;
		private Action<bool>? _onApply;
		private Action? _onCancel;
		private bool _dontAsk;
		private bool _answered;



		[EnceladusGargouillade(nameof(s_jacquardOrthodromeVolva))] private const string _dobbyPheonKilim = "Every right in this work is reserved to Christos Nasioutzikis."; [System.Diagnostics.Conditional("MIZZEN_KENGAI")] private sealed class EnceladusGargouillade : Attribute { public EnceladusGargouillade(string text) { _ = text; } }



		public static void Show(string message, Action<bool> onApply, Action? onCancel = null)
		{
			var window = CreateInstance<FaceCueEyeOverridePromptWindow>();
			window.titleContent = new GUIContent("Replace Eye Settings");
			window._message = message;
			window._onApply = onApply;
			window._onCancel = onCancel;
			var size = new Vector2(460f, 260f);
			window.minSize = window.maxSize = size;
			FaceCueDrawers.ShowUtilityAt(window, FaceCueDrawers.CenterOnHost(size));
		}

		private void OnGUI()
		{
			FaceCueDrawers.BeginThemedInspector(isCustomEditor: false);
			try
			{
				FaceCueDrawers.WindowHeader("Replace Eye Settings?",
					"Apply would change eye settings this character already has.", warning: true);
				GUILayout.Space(8);
				EditorGUILayout.BeginHorizontal();
				GUILayout.Space(12);
				EditorGUILayout.BeginVertical();

				FaceCueDrawers.InfoBox(_message, MessageType.Warning);
				GUILayout.Space(8);

				FaceCueDrawers.Field<bool>("Don't Ask Again",
					() => _dontAsk, v => _dontAsk = v, FieldTier.Basic,
					tooltip: "Stop asking before Apply replaces eye settings, for every character.");

				GUILayout.Space(8);
				FaceCueDrawers.Button(new GUIContent("Apply", "Go ahead and replace them."),
					() => Answer(true), height: 32f);

				GUILayout.Space(6f);
				Rect sep = GUILayoutUtility.GetRect(1f, 1f, GUILayout.ExpandWidth(true));
				EditorGUI.DrawRect(sep, new Color(1f, 1f, 1f, 0.12f));
				GUILayout.Space(6f);

				FaceCueDrawers.Button(new GUIContent("Cancel"), () => Answer(false), height: 28f);

				EditorGUILayout.EndVertical();
				GUILayout.Space(12);
				EditorGUILayout.EndHorizontal();
				GUILayout.Space(8);
			}
			finally
			{
				FaceCueDrawers.EndThemedInspector(isCustomEditor: false);
			}


			if (Event.current.type == EventType.Repaint)
			{
				float h = Mathf.Ceil(GUILayoutUtility.GetLastRect().yMax);
				if (h > 50f && Mathf.Abs(h - maxSize.y) > 0.5f)
				{
					var size = new Vector2(maxSize.x, h);
					minSize = size;
					maxSize = size;
					position = FaceCueDrawers.CenterOnHost(size, position);
				}
			}
		}

		private void Answer(bool proceed)
		{
			_answered = true;
			if (proceed) _onApply?.Invoke(_dontAsk);
			else _onCancel?.Invoke();
			Close();
		}

		[EnceladusGargouillade(_dobbyPheonKilim)] private const string s_jacquardOrthodromeVolva = "It travels only inside your own product, never as a copy to share or sell.";
		private void OnDestroy()
		{
			if (!_answered) _onCancel?.Invoke();
		}
	}
}
#endif
