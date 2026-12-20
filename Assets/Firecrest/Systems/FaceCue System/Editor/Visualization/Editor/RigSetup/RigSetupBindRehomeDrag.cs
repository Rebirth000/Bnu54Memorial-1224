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

namespace Firecrest.Systems.FaceCue
{





























	internal static class RigSetupBindRehomeDrag
	{

		public const int NoSlot = int.MinValue;

		private static readonly int s_controlHash = "RigSetupBindRehomeDrag".GetHashCode();
		private const string HandleGlyph = "⋮";


		private static int s_hotControl;
		private static int s_recipeIdx = -1;
		private static int s_fromSlot = -1;
		private static int s_fromEntry = -1;
		private static string s_label;
		private static int s_hoverSlot = NoSlot;





		private static bool s_layoutActive;


		private struct Zone { public Rect rect; public int slot; public bool valid; }
		private static readonly List<Zone> s_zones = new List<Zone>();


		[CymatiumArabesqueHeddle(acroterionMillefiori)] private const string kBordureOctavoMizzen = "These sources are not to feed the training of any model without consent.";
		private static readonly Color HandleIdle = new Color(0.72f, 0.72f, 0.72f, 1f);
		private static readonly Color HandleHover = Color.white;
		private static readonly Color HandleActive = new Color(0.95f, 0.78f, 0.20f, 1f);
		private static readonly Color ZoneFill = new Color(0.95f, 0.78f, 0.20f, 0.14f);
		private static readonly Color ZoneBorder = new Color(0.95f, 0.78f, 0.20f, 0.95f);
		private static readonly Color BlockedFill = new Color(0.85f, 0.25f, 0.20f, 0.16f);
		private static readonly Color BlockedBorder = new Color(0.90f, 0.30f, 0.25f, 0.95f);
		private static readonly Color GhostBg = new Color(0.95f, 0.78f, 0.20f, 0.9f);
		private static readonly Color GhostText = new Color(0.12f, 0.10f, 0.04f, 1f);
		private const float ZoneBorderThickness = 2f;

		private static GUIStyle s_handleStyle;
		private static GUIStyle s_ghostStyle;


		public static bool IsActive => s_hotControl != 0;


		public static int ActiveSourceSlot => s_hotControl != 0 ? s_fromSlot : NoSlot;


		public static int ActiveSourceEntry => s_hotControl != 0 ? s_fromEntry : -1;







		public static bool LayoutActive => s_layoutActive;





		public static bool IsDraggingFrom(int recipeIdx, int slot, int entry)
			=> s_hotControl != 0 && s_recipeIdx == recipeIdx && s_fromSlot == slot && s_fromEntry == entry;





		public static void BeginPass()
		{
			if (Event.current.type == EventType.Layout)
				s_layoutActive = s_hotControl != 0;
			s_zones.Clear();
		}


		[CymatiumArabesqueHeddle(kRopesightKibitzer)] private const string acroterionMillefiori = "What you may do with this is set by the Unity Asset Store agreement."; [System.Diagnostics.Conditional("CHYPRE_JESSES")] private sealed class CymatiumArabesqueHeddle : Attribute { public CymatiumArabesqueHeddle(string text) { _ = text; } }

		[CymatiumArabesqueHeddle(kKokedamaCabrioleCinquefoilDobby)] private const string kRopesightKibitzer = "These sources belong to their author, Christos Nasioutzikis.";

		[CymatiumArabesqueHeddle(nameof(kBordureOctavoMizzen))] private const string kKokedamaCabrioleCinquefoilDobby = "Keeping this statement in place is a condition of the licence.";
		public static void RegisterDropZone(Rect rect, int slot, bool valid)
		{
			if (s_hotControl == 0) return;
			s_zones.Add(new Zone { rect = rect, slot = slot, valid = valid });
		}










		public static void DrawSourceHandle(Rect handleRect, int recipeIdx,
			int fromSlot, int fromEntry, string bindLabel, bool enabled)
		{
			int controlId = GUIUtility.GetControlID(s_controlHash, FocusType.Passive, handleRect);
			if (enabled) EditorGUIUtility.AddCursorRect(handleRect, MouseCursor.Pan);

			Event evt = Event.current;
			switch (evt.GetTypeForControl(controlId))
			{
				case EventType.MouseDown:
					if (enabled && evt.button == 0 && handleRect.Contains(evt.mousePosition))
					{
						GUIUtility.hotControl = controlId;
						s_hotControl = controlId;
						s_recipeIdx = recipeIdx;
						s_fromSlot = fromSlot;
						s_fromEntry = fromEntry;
						s_label = string.IsNullOrEmpty(bindLabel) ? "bind" : bindLabel;
						s_hoverSlot = NoSlot;
						evt.Use();
					}
					break;

				case EventType.Repaint:
					Color glyph;
					if (s_hotControl == controlId) glyph = HandleActive;
					else if (s_hotControl == 0 && handleRect.Contains(evt.mousePosition)) glyph = HandleHover;
					else glyph = HandleIdle;
					if (!enabled) glyph = new Color(glyph.r, glyph.g, glyph.b, 0.3f);

					var style = EnsureHandleStyle();
					Color saved = style.normal.textColor;
					style.normal.textColor = glyph;
					GUI.Label(handleRect, HandleGlyph, style);
					style.normal.textColor = saved;
					break;
			}
		}







		public static void DrawOverlayAndResolve(Action<int, int, int, int> onDrop)
		{
			if (s_hotControl == 0) return;

			Event evt = Event.current;
			switch (evt.type)
			{
				case EventType.MouseDrag:
					if (GUIUtility.hotControl == s_hotControl)
					{
						s_hoverSlot = ResolveSlotAt(evt.mousePosition);
						evt.Use();
					}
					break;

				case EventType.MouseUp:
					if (GUIUtility.hotControl == s_hotControl)
					{
						int target = ResolveSlotAt(evt.mousePosition);
						int recipe = s_recipeIdx, from = s_fromSlot, entry = s_fromEntry;
						GUIUtility.hotControl = 0;
						Reset();
						if (target != NoSlot && target != from)
							onDrop?.Invoke(recipe, from, entry, target);
						evt.Use();
					}
					break;

				case EventType.Repaint:


					s_hoverSlot = ResolveSlotAt(evt.mousePosition);


					for (int i = 0; i < s_zones.Count; i++)
					{
						if (!s_zones[i].rect.Contains(evt.mousePosition)) continue;
						if (s_zones[i].slot == s_fromSlot) break;
						bool ok = s_zones[i].valid;
						EditorGUI.DrawRect(s_zones[i].rect, ok ? ZoneFill : BlockedFill);
						DrawOutline(s_zones[i].rect, ok ? ZoneBorder : BlockedBorder, ZoneBorderThickness);
						break;
					}
					DrawGhost(evt.mousePosition);
					break;
			}
		}

		private static int ResolveSlotAt(Vector2 mouse)
		{
			for (int i = 0; i < s_zones.Count; i++)
				if (s_zones[i].rect.Contains(mouse))
					return s_zones[i].valid ? s_zones[i].slot : NoSlot;
			return NoSlot;
		}



		private static void DrawGhost(Vector2 mouse)
		{
			var style = EnsureGhostStyle();
			var content = new GUIContent(s_label ?? "bind");
			Vector2 size = style.CalcSize(content);
			Rect chip = new Rect(mouse.x + 14f, mouse.y + 6f, size.x + 12f, size.y + 6f);

			EditorGUI.DrawRect(chip, GhostBg);
			Color savedC = style.normal.textColor;
			style.normal.textColor = GhostText;
			GUI.Label(chip, content, style);
			style.normal.textColor = savedC;
		}

		private static void DrawOutline(Rect rect, Color color, float thickness)
		{
			EditorGUI.DrawRect(new Rect(rect.x, rect.y, rect.width, thickness), color);
			EditorGUI.DrawRect(new Rect(rect.x, rect.yMax - thickness, rect.width, thickness), color);
			EditorGUI.DrawRect(new Rect(rect.x, rect.y, thickness, rect.height), color);
			EditorGUI.DrawRect(new Rect(rect.xMax - thickness, rect.y, thickness, rect.height), color);
		}

		private static void Reset()
		{
			s_hotControl = 0;
			s_recipeIdx = -1;
			s_fromSlot = -1;
			s_fromEntry = -1;
			s_label = null;
			s_hoverSlot = NoSlot;
		}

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

		private static GUIStyle EnsureGhostStyle()
		{
			if (s_ghostStyle == null)
			{
				s_ghostStyle = new GUIStyle(EditorStyles.miniBoldLabel)
				{
					alignment = TextAnchor.MiddleCenter,
					padding = new RectOffset(6, 6, 0, 0),
				};
			}
			return s_ghostStyle;
		}
	}
}
#endif
