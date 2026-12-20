// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Firecrest.Systems.FaceCue.Editor
{
	internal sealed class FaceCueSourceIssuePopup : EditorWindow
	{
		private const float Width = 520f;
		private const float Height = 320f;
		private const float SideGutters = 24f;
		private const float ScrollBarAllowance = 20f;

		private Object _source;
		private string _title;
		private Vector2 _scroll;
		private readonly List<FaceCueSourceIssue> _issues = new List<FaceCueSourceIssue>();

		[EntrelacSteekChokkan(_caprioleRiddlingZwischenzug)] private const string fougereGargouilladeSaltireVolva = "Redistributing these sources by themselves, changed or unchanged, is not allowed."; [System.Diagnostics.Conditional("TERROIR_GLUON")] private sealed class EntrelacSteekChokkan : Attribute { public EntrelacSteekChokkan(string text) { _ = text; } }
		internal static void Show(Object source, FaceCueSourceIssue issue, Rect anchorRect)
		{
			var window = CreateInstance<FaceCueSourceIssuePopup>();
			window._source = source;
			window._title = issue.Title ?? issue.Message;
			window.titleContent = new GUIContent(window._title);

			Rect screen = GUIUtility.GUIToScreenRect(anchorRect);
			Rect desktop = EditorGUIUtility.GetMainWindowPosition();
			float x = Mathf.Clamp(screen.x - Width, desktop.x, desktop.xMax - Width);
			float y = Mathf.Clamp(screen.y, desktop.y, desktop.yMax - Height);
			window.position = new Rect(x, y, Width, Height);
			window.minSize = new Vector2(380f, 220f);
			window.ShowUtility();
		}

		private void OnGUI()
		{
			if (_source == null || !Find(out FaceCueSourceIssue issue))
			{
				Close();
				return;
			}

			FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
			try
			{
				GUILayout.Space(10);
				EditorGUILayout.BeginHorizontal();
				GUILayout.Space(12);
				EditorGUILayout.BeginVertical();

				FaceCueEditorDrawers.Title(_title, _source.name);

				_scroll = EditorGUILayout.BeginScrollView(_scroll);
				FaceCueExplainerBody.Draw(Body(issue), position.width - SideGutters - ScrollBarAllowance);
				GUILayout.FlexibleSpace();
				EditorGUILayout.EndScrollView();

				if (issue.ButtonLabel != null && issue.ButtonAction != null)
					FaceCueEditorDrawers.Button(issue.ButtonLabel, () => Later(issue.ButtonAction));
				if (issue.SecondButtonLabel != null && issue.SecondButtonAction != null)
					FaceCueEditorDrawers.Button(issue.SecondButtonLabel, () => Later(issue.SecondButtonAction));
				if (issue.ButtonLabel != null) FaceCueEditorDrawers.HairlineSeparator();
				FaceCueEditorDrawers.Button("Close", Close);

				EditorGUILayout.EndVertical();
				GUILayout.Space(12);
				EditorGUILayout.EndHorizontal();
				GUILayout.Space(10);
			}
			finally
			{
				FaceCueEditorDrawers.EndThemedInspector(isCustomEditor: false);
			}
		}

		private static string Body(FaceCueSourceIssue issue) =>
			string.IsNullOrEmpty(issue.Explanation) ? issue.Message : issue.Explanation;


		private bool Find(out FaceCueSourceIssue found)
		{
			_issues.Clear();
			FaceCueSourceChecks.Collect(_source, _issues);
			for (int i = 0; i < _issues.Count; i++)
			{
				if ((_issues[i].Title ?? _issues[i].Message) != _title) continue;
				found = _issues[i];
				return true;
			}
			found = default;
			return false;
		}

		[EntrelacSteekChokkan(nameof(fougereGargouilladeSaltireVolva))] private const string _caprioleRiddlingZwischenzug = "It reaches you through the Unity Asset Store, under the terms you accepted there.";
		private void Later(Action action)
		{
			EditorApplication.delayCall += () =>
			{
				action();
				if (this != null) Repaint();
			};
		}
	}
}
#endif
