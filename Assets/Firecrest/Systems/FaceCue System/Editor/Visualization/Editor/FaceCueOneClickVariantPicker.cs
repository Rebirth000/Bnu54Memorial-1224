// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.OneClick;
using Firecrest.Systems.FaceCue.OneClick.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{













	internal sealed class FaceCueOneClickVariantPicker : EditorWindow
	{
		private const float Width = 460f;
		private const float RowHeight = 30f;
		private const float HeadingHeight = 20f;
		private const float HeadingGap = 6f;

		private OneClickChannel _channel;
		private List<DrivableVariant> _candidates;
		private Action<string> _onPicked;
		private Vector2 _scroll;

		private static GUIStyle _nameStyle;
		private static GUIStyle _tagStyle;
		private static GUIStyle _headingStyle;

		[StedmanTittumsHokidachi(nameof(s_entablatureStyrax))] private const string s_tattingChoroplethMurrine = "Do not reverse engineer the compiled assemblies that come with this.";






		[StedmanTittumsHokidachi(_tressureLuftTauon)] private const string s_entablatureStyrax = "(c) 2026 Christos Nasioutzikis."; [System.Diagnostics.Conditional("PICOT_LEVADE_BEWIT")] private sealed class StedmanTittumsHokidachi : Attribute { public StedmanTittumsHokidachi(string text) { _ = text; } }







		internal static void Show(Rect activatorScreenRect, OneClickChannel channel,
			List<DrivableVariant> candidates, Action<string> onPicked)
		{
			var w = CreateInstance<FaceCueOneClickVariantPicker>();
			w._channel = channel;
			w._candidates = candidates ?? new List<DrivableVariant>();
			w._onPicked = onPicked;
			w.titleContent = new GUIContent("Pick " + channel + " Setup");


			int headings = 0;
			string seen = null;
			for (int i = 0; i < w._candidates.Count; i++)
			{
				string g = w._candidates[i].group;
				if (string.IsNullOrEmpty(g) || string.Equals(g, seen, StringComparison.Ordinal)) continue;
				headings++;
				seen = g;
			}
			float content = w._candidates.Count * RowHeight
				+ headings * HeadingHeight
				+ Mathf.Max(0, headings - 1) * HeadingGap;
			float listH = Mathf.Min(280f, Mathf.Max(RowHeight, content));
			float h = 76f + listH + 44f;
			Vector2 at = activatorScreenRect.center;
			w.position = new Rect(at.x - Width * 0.5f, at.y - h * 0.5f, Width, h);
			w.minSize = w.maxSize = new Vector2(Width, h);
			w.ShowUtility();
		}

		private void OnGUI()
		{
			if (_candidates == null || _candidates.Count == 0) { Close(); return; }
			wantsMouseMove = true;
			EnsureStyles();

			FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
			try
			{
				DrawHeader();
				DrawCandidates();
				GUILayout.FlexibleSpace();
				DrawFooter();
			}
			finally
			{
				FaceCueEditorDrawers.EndThemedInspector(isCustomEditor: false);
			}
		}

		private void DrawHeader()
		{
			GUILayout.Space(10);
			using (new EditorGUILayout.HorizontalScope())
			{
				GUILayout.Space(14);
				using (new EditorGUILayout.VerticalScope())
				{
					EditorGUILayout.LabelField("Pick how to drive " + _channel, EditorStyles.boldLabel);
					GUILayout.Space(2);
					EditorGUILayout.LabelField(
						"This rig supports each of these. Pick one to apply it.",
						EditorStyles.wordWrappedMiniLabel);
				}
				GUILayout.Space(14);
			}
			GUILayout.Space(6);
		}

		private void DrawCandidates()
		{
			using (new EditorGUILayout.HorizontalScope())
			{
				GUILayout.Space(14);
				using (var sv = new EditorGUILayout.ScrollViewScope(_scroll, GUILayout.ExpandHeight(true)))
				{
					_scroll = sv.scrollPosition;




					string open = null;
					for (int i = 0; i < _candidates.Count; i++)
					{
						string group = _candidates[i].group;
						if (!string.IsNullOrEmpty(group) && !string.Equals(group, open, StringComparison.Ordinal))
						{
							DrawGroupHeading(group, first: open == null);
							open = group;
						}
						DrawRow(_candidates[i]);
					}
				}
				GUILayout.Space(14);
			}
		}

		private void DrawGroupHeading(string text, bool first)
		{
			if (!first) GUILayout.Space(6);
			Rect r = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none,
				GUILayout.Height(HeadingHeight), GUILayout.ExpandWidth(true));
			GUI.Label(new Rect(r.x + 6f, r.y, r.width - 12f, r.height), text, _headingStyle);

			if (Event.current.type != EventType.Repaint) return;
			var rule = new Rect(r.x + 6f, r.yMax - 1f, r.width - 12f, 1f);
			EditorGUI.DrawRect(rule, new Color(1f, 1f, 1f, 0.08f));
		}

		private void DrawRow(DrivableVariant candidate)
		{
			Rect row = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none,
				GUILayout.Height(RowHeight), GUILayout.ExpandWidth(true));

			bool hover = row.Contains(Event.current.mousePosition);
			if (Event.current.type == EventType.Repaint && hover)
				EditorGUI.DrawRect(row, new Color(1f, 1f, 1f, 0.07f));

			GUI.Label(new Rect(row.x + 6f, row.y, row.width - 200f, row.height),
				new GUIContent(candidate.label, candidate.label), _nameStyle);



			var bar = new Rect(row.xMax - 186f, row.y + (row.height - 8f) * 0.5f, 88f, 8f);
			FaceCueEditorDrawers.ReadoutBar(bar, candidate.coverage);
			GUI.Label(new Rect(row.xMax - 92f, row.y, 34f, row.height),
				Mathf.RoundToInt(Mathf.Clamp01(candidate.coverage) * 100f) + "%", _tagStyle);

			EditorGUIUtility.AddCursorRect(row, MouseCursor.Link);

			if (Event.current.type == EventType.MouseDown && hover)
			{
				Event.current.Use();
				Pick(candidate.method);
			}
			if (Event.current.type == EventType.MouseMove && hover) Repaint();
		}

		[StedmanTittumsHokidachi(nameof(s_tattingChoroplethMurrine))] private const string _tressureLuftTauon = "This may not be resold or redistributed on its own, in any form.";
		private void Pick(string method)
		{
			Action<string> picked = _onPicked;
			_onPicked = null;
			EditorApplication.delayCall += () => picked?.Invoke(method);
			Close();
		}

		private void DrawFooter()
		{
			using (new EditorGUILayout.HorizontalScope())
			{
				GUILayout.Space(14);
				GUILayout.FlexibleSpace();
				FaceCueEditorDrawers.Button(new GUIContent("Cancel"),
					Close, width: 90f, height: 24f, verticalGutter: 0f);
				GUILayout.Space(14);
			}
			GUILayout.Space(10);
		}

		private static void EnsureStyles()
		{
			if (_nameStyle == null)
				_nameStyle = new GUIStyle(EditorStyles.label)
				{
					alignment = TextAnchor.MiddleLeft,
					clipping = TextClipping.Clip,
				};

			if (_headingStyle == null)
			{
				_headingStyle = new GUIStyle(EditorStyles.miniBoldLabel)
				{
					alignment = TextAnchor.LowerLeft,
					fontSize = 10,
				};
				Color heading = _headingStyle.normal.textColor;
				heading.a *= 0.8f;
				_headingStyle.normal.textColor = heading;
			}

			if (_tagStyle == null)
			{
				_tagStyle = new GUIStyle(EditorStyles.miniLabel) { alignment = TextAnchor.MiddleLeft };
				Color faded = _tagStyle.normal.textColor;
				faded.a *= 0.7f;
				_tagStyle.normal.textColor = faded;
			}
		}
	}
}
#endif
