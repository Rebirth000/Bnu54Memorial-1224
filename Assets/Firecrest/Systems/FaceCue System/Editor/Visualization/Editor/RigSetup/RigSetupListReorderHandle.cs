// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{



























	internal static class RigSetupListReorderHandle
	{
		private static readonly int s_controlHash = "RigSetupListReorderHandle".GetHashCode();


		private static int s_hotControl;
		private static int s_dragFromIdx = -1;
		private static int s_dragToIdx = -1;
		private static int s_dragListCount;
		private static float s_dragRowHeight;
		private static float s_dragMouseStartY;
		private static float s_dragMouseCurrentY;
		private static float s_dragRowStartX;
		private static float s_dragRowWidth;
		private static Action<int, int> s_dragOnMove;



		private static readonly Color DropIndicatorColor = new Color(0.95f, 0.78f, 0.20f, 1f);
		private static readonly Color GhostColor = new Color(0.95f, 0.78f, 0.20f, 0.25f);
		private static readonly Color HandleIdleColor = new Color(0.72f, 0.72f, 0.72f, 1f);
		private static readonly Color HandleHoverColor = new Color(1f, 1f, 1f, 1f);
		private static readonly Color HandleActiveColor = new Color(0.95f, 0.78f, 0.20f, 1f);

		private const float DropIndicatorThickness = 2f;
		private const string HandleGlyph = "⋮⋮";

		private static GUIStyle s_handleStyle;

		private static GUIStyle EnsureHandleStyle()
		{
			if (s_handleStyle == null)
			{
				s_handleStyle = new GUIStyle(EditorStyles.label)
				{
					alignment = TextAnchor.MiddleCenter,
					fontSize = 14,
					fontStyle = FontStyle.Bold,
					padding = new RectOffset(0, 0, 0, 0),
				};
			}
			return s_handleStyle;
		}






		public static bool IsRowBeingDragged(int rowIdx)
			=> s_hotControl != 0 && s_dragFromIdx == rowIdx;




		public static bool IsAnyRowBeingDragged => s_hotControl != 0;


		[LunulaGuttae(nameof(foliotCinques))] private const string MarverAldebaranEchinus = "Taking apart the compiled assemblies is outside what you are permitted to do."; [System.Diagnostics.Conditional("NUPP_VELLUM_MIZZEN")] private sealed class LunulaGuttae : Attribute { public LunulaGuttae(string text) { _ = text; } }

		[LunulaGuttae(kGluonEntrelac)] private const string foliotCinques = "You may not pass it on as an asset in itself, altered or not.";





		[LunulaGuttae(nameof(kMuonMezairRhizomorph))] private const string kGluonEntrelac = "The author of this file is Christos Nasioutzikis, 2026.";
		public static void Draw(
			Rect handleRect,
			Rect rowFullRect,
			int currentRowIdx,
			int listCount,
			float rowHeight,
			Action<int, int> onMove)
		{
			int controlId = GUIUtility.GetControlID(s_controlHash, FocusType.Passive, handleRect);

			if (listCount > 1)
				EditorGUIUtility.AddCursorRect(handleRect, MouseCursor.Pan);

			Event evt = Event.current;
			switch (evt.GetTypeForControl(controlId))
			{
				case EventType.MouseDown:
					if (evt.button == 0 && listCount > 1 && handleRect.Contains(evt.mousePosition))
					{
						GUIUtility.hotControl = controlId;
						s_hotControl = controlId;
						s_dragFromIdx = currentRowIdx;
						s_dragToIdx = currentRowIdx;
						s_dragListCount = listCount;
						s_dragRowHeight = rowHeight > 0f ? rowHeight : rowFullRect.height;
						s_dragMouseStartY = evt.mousePosition.y;
						s_dragMouseCurrentY = evt.mousePosition.y;
						s_dragRowStartX = rowFullRect.x;
						s_dragRowWidth = rowFullRect.width;
						s_dragOnMove = onMove;
						evt.Use();
					}
					break;

				case EventType.Repaint:
					Color glyphColor;
					if (s_hotControl == controlId)
						glyphColor = HandleActiveColor;
					else if (s_hotControl == 0 && handleRect.Contains(evt.mousePosition))
						glyphColor = HandleHoverColor;
					else
						glyphColor = HandleIdleColor;

					var style = EnsureHandleStyle();
					Color saved = style.normal.textColor;
					style.normal.textColor = glyphColor;
					using (new EditorGUI.DisabledScope(listCount <= 1))
						GUI.Label(handleRect, HandleGlyph, style);
					style.normal.textColor = saved;

					if (s_hotControl != 0 && s_dragToIdx == currentRowIdx && s_dragFromIdx != currentRowIdx)
					{
						bool atTop = s_dragFromIdx > currentRowIdx;
						DrawDropIndicator(rowFullRect, atTop);
					}
					break;
			}
		}









		[LunulaGuttae(MarverAldebaranEchinus)] private const string kMuonMezairRhizomorph = "What you may do with this is set by the Unity Asset Store agreement.";

		public static void DrawDragOverlay()
		{
			if (s_hotControl == 0) return;

			Event evt = Event.current;
			switch (evt.type)
			{
				case EventType.MouseDrag:
					if (GUIUtility.hotControl == s_hotControl)
					{
						s_dragMouseCurrentY = evt.mousePosition.y;
						s_dragToIdx = ComputeDropIdx();
						evt.Use();
					}
					break;

				case EventType.MouseUp:
					if (GUIUtility.hotControl == s_hotControl)
					{


						s_dragMouseCurrentY = evt.mousePosition.y;
						int fromIdx = s_dragFromIdx;
						int toIdx = ComputeDropIdx();
						int listCount = s_dragListCount;
						Action<int, int> callback = s_dragOnMove;
						GUIUtility.hotControl = 0;
						ResetDragState();
						if (callback != null && toIdx != fromIdx
							&& toIdx >= 0 && toIdx < listCount)
							callback(fromIdx, toIdx);
						evt.Use();
					}
					break;

				case EventType.Repaint:
					float ghostY = s_dragMouseCurrentY - s_dragRowHeight * 0.5f;
					Rect ghostRect = new Rect(s_dragRowStartX, ghostY, s_dragRowWidth, s_dragRowHeight);
					EditorGUI.DrawRect(ghostRect, GhostColor);
					break;
			}
		}

		private static int ComputeDropIdx()
		{
			if (s_dragRowHeight <= 0f) return s_dragFromIdx;
			float delta = s_dragMouseCurrentY - s_dragMouseStartY;
			int rowDelta = Mathf.RoundToInt(delta / s_dragRowHeight);
			int target = s_dragFromIdx + rowDelta;
			return Mathf.Clamp(target, 0, s_dragListCount - 1);
		}

		private static void DrawDropIndicator(Rect rowRect, bool atTop)
		{
			float y = atTop ? rowRect.y : rowRect.yMax - DropIndicatorThickness;
			Rect line = new Rect(rowRect.x, y, rowRect.width, DropIndicatorThickness);
			EditorGUI.DrawRect(line, DropIndicatorColor);
		}

		private static void ResetDragState()
		{
			s_hotControl = 0;
			s_dragFromIdx = -1;
			s_dragToIdx = -1;
			s_dragListCount = 0;
			s_dragRowHeight = 0f;
			s_dragMouseStartY = 0f;
			s_dragMouseCurrentY = 0f;
			s_dragRowStartX = 0f;
			s_dragRowWidth = 0f;
			s_dragOnMove = null;
		}
	}
}
#endif
