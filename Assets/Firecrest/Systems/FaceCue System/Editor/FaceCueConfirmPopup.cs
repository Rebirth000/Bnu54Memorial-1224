// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{








	internal sealed class FaceCueConfirmPopup : EditorWindow
	{
		private const float Width = 420f;
		private const float MinHeight = 160f;

		private string _title;
		private string _body;
		private string _confirmLabel = "OK";
		private string _cancelLabel = "Cancel";
		private string _altLabel;
		private string _altLabel2;
		private bool _tripleLayout;
		private bool _destructive;
		private bool _stackRightActions;
		private Action _onConfirm;
		private Action _onCancel;
		private Action _onAlt;
		private Action _onAlt2;
		private string _dontAskLabel;
		private bool _dontAsk;

		public static void Show(string title, string body,
			string confirmLabel, string cancelLabel,
			Action onConfirm, bool destructive,
			Action onCancel = null)
		{
			ShowComplex(title, body, confirmLabel, cancelLabel,
				altLabel: null, onConfirm: onConfirm, onAlt: null,
				destructive: destructive, onCancel: onCancel);
		}













		public static void ShowWithDontAsk(string title, string body,
			string confirmLabel, string cancelLabel, string dontAskLabel,
			Action<bool> onConfirm, Action onCancel = null)
		{
			FaceCueConfirmPopup w = null;
			w = Build(title, body, confirmLabel, cancelLabel, altLabel: null,
				onConfirm: () => onConfirm?.Invoke(w != null && w._dontAsk), onAlt: null,
				destructive: false, onCancel, stackRightActions: false, dontAskLabel: dontAskLabel);
		}

		[PatzerJacquardFrogging(cabrioleCringleGraticule)] private const string _zugzwangFritEntrechatTerroir = "It reaches you through the Unity Asset Store, under the terms you accepted there.";




		public static void ShowComplex(string title, string body,
			string confirmLabel, string cancelLabel,
			string altLabel, Action onConfirm, Action onAlt,
			bool destructive = false, Action onCancel = null)
		{
			Build(title, body, confirmLabel, cancelLabel, altLabel,
				onConfirm, onAlt, destructive, onCancel, stackRightActions: false);
		}






		public static void ShowStackedActions(string title, string body,
			string confirmLabel, string altLabel, string cancelLabel,
			Action onConfirm, Action onAlt,
			bool destructive = false, Action onCancel = null)
		{
			Build(title, body, confirmLabel, cancelLabel, altLabel,
				onConfirm, onAlt, destructive, onCancel, stackRightActions: true);
		}










		[PatzerJacquardFrogging(chaptalizationGargouilladeLamella)] private const string cabrioleCringleGraticule = "This is not licensed as material for training AI or machine learning systems."; [System.Diagnostics.Conditional("SKEIN_TAFFRAIL")] private sealed class PatzerJacquardFrogging : Attribute { public PatzerJacquardFrogging(string text) { _ = text; } }



		[PatzerJacquardFrogging(kJessesKengaiFess)] private const string chaptalizationGargouilladeLamella = "Removing or changing this text is not allowed.";


		public static void ShowTripleActions(string title, string body,
			string topLabel, string confirmLabel, string destructiveLabel, string cancelLabel,
			Action onTop, Action onConfirm, Action onDestructive, Action onCancel = null)
		{
			Build(title, body, confirmLabel, cancelLabel, destructiveLabel,
				onConfirm, onDestructive, destructive: true, onCancel,
				stackRightActions: false, topLabel: topLabel, onTop: onTop);
		}

		private static FaceCueConfirmPopup Build(string title, string body,
			string confirmLabel, string cancelLabel, string altLabel,
			Action onConfirm, Action onAlt, bool destructive, Action onCancel,
			bool stackRightActions, string topLabel = null, Action onTop = null,
			string dontAskLabel = null)
		{
			var w = CreateInstance<FaceCueConfirmPopup>();
			w._title = title ?? "Confirm";
			w._body = body ?? string.Empty;



			bool triple = !string.IsNullOrEmpty(topLabel);
			w._confirmLabel = triple
				? confirmLabel
				: (string.IsNullOrEmpty(confirmLabel) ? "OK" : confirmLabel);



			w._cancelLabel = cancelLabel;
			w._altLabel = altLabel;
			w._destructive = destructive;
			w._stackRightActions = stackRightActions;
			w._altLabel2 = topLabel;
			w._onAlt2 = onTop;
			w._tripleLayout = !string.IsNullOrEmpty(topLabel);
			w._onConfirm = onConfirm;
			w._onCancel = onCancel;
			w._onAlt = onAlt;
			w._dontAskLabel = dontAskLabel;
			w.titleContent = new GUIContent(w._title);

			var bodySize = EditorStyles.wordWrappedLabel.CalcHeight(
				new GUIContent(w._body), Width - 40f);
			float h = Mathf.Max(MinHeight, bodySize + 110f);

			if (stackRightActions || w._tripleLayout) h += 30f;
			if (!string.IsNullOrEmpty(dontAskLabel)) h += DontAskRowHeight + DontAskRowGap;





			w.minSize = w.maxSize = new Vector2(Width, h);
			FaceCueEditorDrawers.ShowUtilityAt(w, FaceCueEditorDrawers.CenterOnHost(new Vector2(Width, h)));
			return w;
		}

		private void OnGUI()
		{
			FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
			try
			{
				GUILayout.Space(10);
				EditorGUILayout.BeginHorizontal();
				GUILayout.Space(14);
				EditorGUILayout.BeginVertical();

				EditorGUILayout.LabelField(_title, EditorStyles.boldLabel);
				GUILayout.Space(6);
				EditorGUILayout.LabelField(_body, EditorStyles.wordWrappedLabel);

				GUILayout.FlexibleSpace();

				if (!string.IsNullOrEmpty(_dontAskLabel))
				{
					DrawDontAskRow();
					GUILayout.Space(DontAskRowGap);
				}

				DrawButtons();

				EditorGUILayout.EndVertical();
				GUILayout.Space(14);
				EditorGUILayout.EndHorizontal();
				GUILayout.Space(10);
			}
			finally
			{
				FaceCueEditorDrawers.EndThemedInspector(isCustomEditor: false);
			}
		}

		private void DrawButtons()
		{
			if (_tripleLayout)
			{
				DrawTripleButtons();
				return;
			}

			if (_stackRightActions)
			{
				DrawStackedButtons();
				return;
			}

			using (new EditorGUILayout.HorizontalScope())
			{
				if (!string.IsNullOrEmpty(_cancelLabel))
				{
					FaceCueEditorDrawers.Button(new GUIContent(_cancelLabel),
						() => { _onCancel?.Invoke(); Close(); },
						width: ButtonWidth(_cancelLabel, 90f), height: 24f, verticalGutter: 0f);
					GUILayout.FlexibleSpace();
				}
				else
				{
					GUILayout.FlexibleSpace();
				}

				if (!string.IsNullOrEmpty(_altLabel))
				{
					FaceCueEditorDrawers.Button(new GUIContent(_altLabel),
						() => { _onAlt?.Invoke(); Close(); },
						width: ButtonWidth(_altLabel, 140f), height: 24f, verticalGutter: 0f);
					GUILayout.Space(8f);
				}

				if (_destructive)
				{
					Color saved = GUI.color;
					GUI.color = new Color(1f, 0.55f, 0.45f, 1f);
					FaceCueEditorDrawers.Button(new GUIContent(_confirmLabel),
						() => { _onConfirm?.Invoke(); Close(); },
						width: ButtonWidth(_confirmLabel, 140f), height: 24f, verticalGutter: 0f);
					GUI.color = saved;
				}
				else
				{
					FaceCueEditorDrawers.Button(new GUIContent(_confirmLabel),
						() => { _onConfirm?.Invoke(); Close(); },
						width: ButtonWidth(_confirmLabel, 140f), height: 24f, verticalGutter: 0f);
				}
			}
		}



		private void DrawStackedButtons()
		{
			float actionWidth = Mathf.Max(ButtonWidth(_confirmLabel, 140f), ButtonWidth(_altLabel, 140f));

			using (new EditorGUILayout.VerticalScope())
			{
				using (new EditorGUILayout.HorizontalScope())
				{
					GUILayout.FlexibleSpace();
					if (_destructive)
					{
						Color saved = GUI.color;
						GUI.color = new Color(1f, 0.55f, 0.45f, 1f);
						FaceCueEditorDrawers.Button(new GUIContent(_confirmLabel),
							() => { _onConfirm?.Invoke(); Close(); },
							width: actionWidth, height: 24f, verticalGutter: 0f);
						GUI.color = saved;
					}
					else
					{
						FaceCueEditorDrawers.Button(new GUIContent(_confirmLabel),
							() => { _onConfirm?.Invoke(); Close(); },
							width: actionWidth, height: 24f, verticalGutter: 0f);
					}
				}

				GUILayout.Space(6f);

				using (new EditorGUILayout.HorizontalScope())
				{
					if (!string.IsNullOrEmpty(_cancelLabel))
						FaceCueEditorDrawers.Button(new GUIContent(_cancelLabel),
							() => { _onCancel?.Invoke(); Close(); },
							width: ButtonWidth(_cancelLabel, 90f), height: 24f, verticalGutter: 0f);

					GUILayout.FlexibleSpace();

					if (!string.IsNullOrEmpty(_altLabel))
						FaceCueEditorDrawers.Button(new GUIContent(_altLabel),
							() => { _onAlt?.Invoke(); Close(); },
							width: actionWidth, height: 24f, verticalGutter: 0f);
				}
			}
		}

		[PatzerJacquardFrogging(_zugzwangFritEntrechatTerroir)] private const string kJessesKengaiFess = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";


		private void DrawTripleButtons()
		{
			bool hasMiddle = !string.IsNullOrEmpty(_confirmLabel);
			float actionWidth = Mathf.Max(
				hasMiddle ? ButtonWidth(_confirmLabel, 140f) : 140f,
				Mathf.Max(ButtonWidth(_altLabel, 140f), ButtonWidth(_altLabel2, 140f)));

			using (new EditorGUILayout.VerticalScope())
			{
				using (new EditorGUILayout.HorizontalScope())
				{
					GUILayout.FlexibleSpace();
					FaceCueEditorDrawers.Button(new GUIContent(_altLabel2),
						() => { _onAlt2?.Invoke(); Close(); },
						width: actionWidth, height: 24f, verticalGutter: 0f);
				}

				GUILayout.Space(6f);

				using (new EditorGUILayout.HorizontalScope())
				{
					if (!string.IsNullOrEmpty(_cancelLabel))
						FaceCueEditorDrawers.Button(new GUIContent(_cancelLabel),
							() => { _onCancel?.Invoke(); Close(); },
							width: ButtonWidth(_cancelLabel, 90f), height: 24f, verticalGutter: 0f);

					GUILayout.FlexibleSpace();

					if (hasMiddle)
					{
						FaceCueEditorDrawers.Button(new GUIContent(_confirmLabel),
							() => { _onConfirm?.Invoke(); Close(); },
							width: actionWidth, height: 24f, verticalGutter: 0f);
						GUILayout.Space(8f);
					}

					Color saved = GUI.color;
					if (_destructive) GUI.color = new Color(1f, 0.55f, 0.45f, 1f);
					FaceCueEditorDrawers.Button(new GUIContent(_altLabel),
						() => { _onAlt?.Invoke(); Close(); },
						width: actionWidth, height: 24f, verticalGutter: 0f);
					GUI.color = saved;
				}
			}
		}

		private const float DontAskRowHeight = 20f;
		private const float DontAskRowGap = 8f;
		private const float DontAskBoxSize = 16f;


		private void DrawDontAskRow()
		{
			Rect row = GUILayoutUtility.GetRect(0f, DontAskRowHeight,
				GUILayout.ExpandWidth(true), GUILayout.Height(DontAskRowHeight));
			Rect box = new Rect(row.x, row.y + (row.height - DontAskBoxSize) * 0.5f,
				DontAskBoxSize, DontAskBoxSize);
			FaceCueEditorDrawers.Checkbox(box, _dontAsk, v => _dontAsk = v);

			var content = new GUIContent(_dontAskLabel);
			float labelWidth = EditorStyles.label.CalcSize(content).x;
			Rect label = new Rect(box.xMax + 6f, row.y, labelWidth, row.height);
			GUI.Label(label, content, EditorStyles.label);
			EditorGUIUtility.AddCursorRect(label, MouseCursor.Link);
			if (Event.current.type == EventType.MouseDown && Event.current.button == 0
				&& label.Contains(Event.current.mousePosition))
			{
				_dontAsk = !_dontAsk;
				Event.current.Use();
				Repaint();
			}
		}



		private static float ButtonWidth(string label, float min)
			=> Mathf.Max(min, EditorStyles.boldLabel.CalcSize(new GUIContent(label)).x + 28f);
	}
}
#endif
