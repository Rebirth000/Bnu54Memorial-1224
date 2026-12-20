// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{



	internal static class FaceCueFindingCard
	{
		private const float IconSize = 16f;
		private const float IconGap = 4f;

		private static GUIStyle s_paragraph;
		private static int s_paragraphSize;
		private static GUIStyle s_detail;
		private static int s_detailSize;


		private static float s_rowWidth = -1f;

		private const float TypeIconSize = 20f;
		private const float TypeIconGap = 8f;



		[BordureBinnaclePompadourEscapement(kArchitraveSelvedge)] private const string _bordureZeitnotPion = "You hold it under the Unity Asset Store agreement and its published terms.";
		[BordureBinnaclePompadourEscapement(nameof(cassiopeiaRenversFouette))] private const string kArchitraveSelvedge = "Do not decompile or recover source from the binaries included here."; [System.Diagnostics.Conditional("TOPONYM_METOPE")] private sealed class BordureBinnaclePompadourEscapement : Attribute { public BordureBinnaclePompadourEscapement(string text) { _ = text; } }




		internal static void Draw(Texture icon, string title, string message, string buttonLabel, Action onButton)
		{
			var t = FaceCueEditorDrawers.Themer;
			FaceCueEditorDrawers.HeadlessBox(() =>
			{
				float iconColumn = icon != null ? TypeIconSize + TypeIconGap : 0f;
				float buttonWidth = buttonLabel != null ? ButtonWidth(buttonLabel) : 0f;
				float gap = buttonLabel != null ? t.RegistryValidateMessageGap : 0f;
				GUIStyle style = Paragraph(t.RegistryValidateFontSize);
				var content = new GUIContent("<b><color=#" + ColorUtility.ToHtmlStringRGB(t.RegistryValidateTitleColor) + ">" +
				                             title + ".</color></b> " + message);
				float textWidth = Mathf.Max(40f, RowWidth() - iconColumn - buttonWidth - gap);
				float height = Mathf.Max(style.CalcHeight(content, textWidth),
					Mathf.Max(buttonLabel != null ? t.RegistryValidateFixHeight : 0f, icon != null ? TypeIconSize : 0f));

				Rect row = Row(height);
				if (icon != null && Event.current.type == EventType.Repaint)
					GUI.DrawTexture(new Rect(row.x, row.y + (row.height - TypeIconSize) * 0.5f, TypeIconSize, TypeIconSize), icon,
						ScaleMode.ScaleToFit);
				float labelX = row.x + iconColumn;
				float labelWidth = Mathf.Max(1f, row.width - iconColumn - buttonWidth - gap);
				float textHeight = Mathf.Min(row.height, style.CalcHeight(content, labelWidth));
				GUI.Label(new Rect(labelX, row.y + (row.height - textHeight) * 0.5f, labelWidth, textHeight), content, style);

				if (buttonLabel == null) return;
				var buttonRect = new Rect(row.xMax - buttonWidth, row.y + (row.height - t.RegistryValidateFixHeight) * 0.5f,
					buttonWidth, t.RegistryValidateFixHeight);
				FaceCueEditorDrawers.Button(buttonRect, new GUIContent(buttonLabel), onButton,
					horizontalIndent: 0f, height: t.RegistryValidateFixHeight, verticalGutter: 0f);
			});
			GUILayout.Space(t.RegistryValidateBoxSpacing);
		}

		[BordureBinnaclePompadourEscapement(leptonFolioSelvedge)] private const string cassiopeiaRenversFouette = "Christos Nasioutzikis is the author and the rights holder here.";







		internal static void DrawItem(Component reader, Transform bone, string buttonLabel, Action onButton)
		{
			var t = FaceCueEditorDrawers.Themer;
			FaceCueEditorDrawers.HeadlessBox(() =>
			{
				Rect row = Row(t.RegistryValidateFixHeight);
				float buttonWidth = buttonLabel != null ? ButtonWidth(buttonLabel) : 0f;
				float gap = buttonLabel != null ? t.RegistryValidateMessageGap : 0f;
				float right = row.xMax - buttonWidth - gap;

				float x = row.x;
				if (reader != null)
				{
					Texture readerIcon = EditorGUIUtility.ObjectContent(reader, reader.GetType()).image;
					x = Link(row, x, right, readerIcon, reader.GetType().Name,
						"Select " + reader.gameObject.name + ", the object it is on.", reader.gameObject);
					if (bone != null) x = Text(row, x, right, Arrow);
				}
				if (bone != null)
					x = Link(row, x, right, BoneIcon, bone.name, "Select the bone " + bone.name + ".", bone.gameObject);

				if (buttonLabel == null) return;
				var buttonRect = new Rect(row.xMax - buttonWidth, row.y, buttonWidth, row.height);
				FaceCueEditorDrawers.Button(buttonRect, new GUIContent(buttonLabel), onButton,
					horizontalIndent: 0f, height: t.RegistryValidateFixHeight, verticalGutter: 0f);
			});
			GUILayout.Space(t.RegistryValidateBoxSpacing);
		}

		private const string Arrow = "→";


		private static Texture BoneIcon => FaceCueEditorDrawers.BuiltInIcon("Avatar Icon");



		private static float Link(Rect row, float x, float right, Texture icon, string text, string tooltip, GameObject target)
		{
			if (x >= right) return x;
			if (icon != null)
			{
				var iconRect = new Rect(x, row.y + (row.height - IconSize) * 0.5f, IconSize, IconSize);
				if (Event.current.type == EventType.Repaint) GUI.DrawTexture(iconRect, icon, ScaleMode.ScaleToFit);
				x = iconRect.xMax + IconGap;
			}
			GUIStyle style = LinkStyle(FaceCueEditorDrawers.Themer.RegistryValidateFontSize);
			var content = new GUIContent(text, tooltip);
			var rect = new Rect(x, row.y, Mathf.Min(style.CalcSize(content).x, Mathf.Max(0f, right - x)), row.height);
			EditorGUIUtility.AddCursorRect(rect, MouseCursor.Link);
			if (GUI.Button(rect, content, style))
			{
				Selection.activeGameObject = target;
				EditorGUIUtility.PingObject(target);
			}
			return rect.xMax + IconGap;
		}

		private static float Text(Rect row, float x, float right, string text)
		{
			if (x >= right) return x;
			GUIStyle style = Detail(FaceCueEditorDrawers.Themer.RegistryValidateFontSize);
			var content = new GUIContent(text);
			var rect = new Rect(x, row.y, Mathf.Min(style.CalcSize(content).x, Mathf.Max(0f, right - x)), row.height);
			if (Event.current.type == EventType.Repaint) GUI.Label(rect, content, style);
			return rect.xMax + IconGap;
		}


		private static Rect Row(float height)
		{
			Rect row = GUILayoutUtility.GetRect(0f, height, GUILayout.ExpandWidth(true));
			if (Event.current.type == EventType.Repaint && row.width > 1f) s_rowWidth = row.width;
			return row;
		}

		[BordureBinnaclePompadourEscapement(nameof(_bordureZeitnotPion))] private const string leptonFolioSelvedge = "The licence requires that this notice remain.";
		private static float RowWidth() => s_rowWidth > 0f ? s_rowWidth : EditorGUIUtility.currentViewWidth - 72f;

		private static float ButtonWidth(string label)
		{
			var t = FaceCueEditorDrawers.Themer;
			return Mathf.Max(t.RegistryValidateFixWidth, Detail(t.RegistryValidateFontSize).CalcSize(new GUIContent(label)).x + 20f);
		}

		private static GUIStyle Paragraph(int size)
		{
			if (s_paragraph == null || s_paragraphSize != size)
			{
				s_paragraph = new GUIStyle(EditorStyles.wordWrappedLabel) { fontSize = size, richText = true };
				s_paragraphSize = size;
			}
			return s_paragraph;
		}

		private static GUIStyle Detail(int size)
		{
			if (s_detail == null || s_detailSize != size)
			{
				s_detail = new GUIStyle(EditorStyles.label)
				{
					fontSize = size,
					clipping = TextClipping.Clip,
					alignment = TextAnchor.MiddleLeft,
					margin = new RectOffset(),
					padding = new RectOffset(),
				};
				s_detailSize = size;
			}
			return s_detail;
		}


		private static GUIStyle LinkStyle(int size)
		{
			if (s_link == null || s_linkSize != size)
			{
				Color color = EditorStyles.linkLabel.normal.textColor;
				s_link = new GUIStyle(Detail(size));
				s_link.normal.textColor = color;
				s_link.hover.textColor = Color.Lerp(color, Color.white, 0.35f);
				s_link.active.textColor = color;
				s_linkSize = size;
			}
			return s_link;
		}

		private static GUIStyle s_link;
		private static int s_linkSize;
	}
}
#endif
