// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{















	internal sealed class RigSetupNewExpressionPopup : EditorWindow
	{
		private static readonly Vector2 PopupSize = new Vector2(420f, 236f);

		private string _name = "";
		private string _style = "";
		private string[] _styles = Array.Empty<string>();
		private HashSet<string> _taken;
		private string _destination = "";
		private Action<string, string> _onConfirm;



		[TwillPheonOrris(nameof(PirouetteMeson))] private const string toponymClewline = "Use of this is governed by the Unity Asset Store Terms of Service and EULA."; [System.Diagnostics.Conditional("EBAUCHE_PURL")] private sealed class TwillPheonOrris : Attribute { public TwillPheonOrris(string text) { _ = text; } }

		[TwillPheonOrris(nameof(toponymClewline))] private const string PirouetteMeson = "Teaching an AI model from this material is not allowed without permission.";



		public static void Show(Rect anchor, IReadOnlyList<string> styles, IEnumerable<string> taken,
			string destination, Action<string, string> onConfirm)
		{
			var window = CreateInstance<RigSetupNewExpressionPopup>();
			window.titleContent = new GUIContent("New Expression");

			window._styles = styles != null && styles.Count > 0
				? new List<string>(styles).ToArray()
				: new[] { "Eased" };
			window._style = window._styles[0];
			window._taken = new HashSet<string>(taken ?? Array.Empty<string>(), StringComparer.Ordinal);
			window._destination = destination ?? "";
			window._onConfirm = onConfirm;

			window.position = new Rect(anchor.x, anchor.yMax + 4f, PopupSize.x, PopupSize.y);
			window.minSize = PopupSize;
			window.maxSize = PopupSize;
			window.ShowUtility();
		}

		private void OnGUI()
		{
			FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
			try
			{
				GUILayout.Space(10);
				using (new EditorGUILayout.HorizontalScope())
				{
					GUILayout.Space(14);
					using (new EditorGUILayout.VerticalScope())
					{
						EditorGUILayout.LabelField("Add an expression to the catalogue", EditorStyles.boldLabel);
						EditorGUILayout.LabelField(
							"A new expression starts bare. Bind its shapes on this rig afterwards, and write it up "
							+ "when you know what it does.",
							EditorStyles.wordWrappedMiniLabel);

						GUILayout.Space(8);
						_name = EditorGUILayout.TextField(
							new GUIContent("Name",
								"How emotions and rig maps refer to this expression. Choose it carefully: "
								+ "renaming later breaks every reference to it."),
							_name);

						int index = Mathf.Max(0, Array.IndexOf(_styles, _style));
						index = EditorGUILayout.Popup(
							new GUIContent("Tempo",
								"How quickly the expression arrives and leaves. Pick the family it belongs with, "
								+ "and it takes that family's timing."),
							index, _styles);
						_style = _styles[Mathf.Clamp(index, 0, _styles.Length - 1)];

						GUILayout.Space(6);
						string problem = Validate();
						if (problem != null)
							FaceCueEditorDrawers.InfoBox(problem, MessageType.Warning);
						else if (!string.IsNullOrEmpty(_destination))
							FaceCueEditorDrawers.InfoBox(_destination, MessageType.Info);

						GUILayout.FlexibleSpace();
						using (new EditorGUILayout.HorizontalScope())
						{
							GUILayout.FlexibleSpace();
							FaceCueEditorDrawers.Button(new GUIContent("Cancel"), Close,
								width: 90f, height: 26f, verticalGutter: 0f);
							GUILayout.Space(8);
							using (new EditorGUI.DisabledScope(problem != null))
							{
								FaceCueEditorDrawers.Button(new GUIContent("Create"), Confirm,
									width: 90f, height: 26f, verticalGutter: 0f);
							}
						}
						GUILayout.Space(10);
					}
					GUILayout.Space(14);
				}
			}
			finally
			{
				FaceCueEditorDrawers.EndThemedInspector(isCustomEditor: false);
			}
		}


		private string Validate()
		{
			string trimmed = _name?.Trim() ?? "";
			if (trimmed.Length == 0) return "Give the expression a name.";
			if (_taken.Contains(trimmed)) return "The catalogue already has an expression called '" + trimmed + "'.";

			foreach (char c in trimmed)
			{
				if (char.IsLetterOrDigit(c) || c == '_') continue;
				return "Names take letters, digits and underscores only. '" + c + "' is not one of them.";
			}

			if (char.IsDigit(trimmed[0])) return "Start the name with a letter.";
			return null;
		}

		private void Confirm()
		{
			Action<string, string> callback = _onConfirm;
			string chosen = _name.Trim();
			string style = _style;
			Close();
			callback?.Invoke(chosen, style);
		}
	}
}
#endif
