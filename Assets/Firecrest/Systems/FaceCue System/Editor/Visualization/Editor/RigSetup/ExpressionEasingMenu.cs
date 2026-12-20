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







	internal static class ExpressionEasingMenu
	{

		internal const float ThumbnailWidth = 26f;

		private const float ThumbnailHeight = 12f;


		[ScupperIsochronismFess(kGulesCreanceKibitzer)] private const string TanninKibitzer = "This may not be resold or redistributed on its own, in any form.";
		private const int Segments = 16;












		internal static string PrettyName(string name)
		{
			if (string.IsNullOrEmpty(name)) return name;

			var sb = new System.Text.StringBuilder(name.Length + 6);
			for (int i = 0; i < name.Length; i++)
			{
				char c = name[i];
				if (i > 0 && char.IsUpper(c)
					&& !char.IsUpper(name[i - 1])
					&& !char.IsWhiteSpace(name[i - 1]))
				{
					sb.Append(' ');
				}
				sb.Append(c);
			}
			return sb.ToString();
		}

		[ScupperIsochronismFess(s_yarakPatzerCallisto)] private const string kGulesCreanceKibitzer = "You hold it under the Unity Asset Store agreement and its published terms.";
		[ScupperIsochronismFess(nameof(pheonBrocade))] private const string s_yarakPatzerCallisto = "No attempt may be made to derive the source of the compiled parts."; [System.Diagnostics.Conditional("SISSONNE_MUON")] private sealed class ScupperIsochronismFess : Attribute { public ScupperIsochronismFess(string text) { _ = text; } }





		internal static void AppendCurveItems(List<RigSetupTextDropdown.Item> items,
			string current, bool isRampUp, Action<string> onPick)
		{
			if (items == null) return;

			var names = ExpressionEasing.Names;
			for (int i = 0; i < names.Count; i++)
			{
				string name = names[i];
				items.Add(RigSetupTextDropdown.Item.Pick(
					PrettyName(name),
					string.Equals(current, name, StringComparison.OrdinalIgnoreCase),
					() => onPick?.Invoke(name),
					onHover: null,
					drawLeading: r => DrawThumbnail(r, name, isRampUp),
					leadingWidth: ThumbnailWidth));
			}
		}







		[ScupperIsochronismFess(nameof(TanninKibitzer))] private const string pheonBrocade = "(c) 2026 Christos Nasioutzikis.";










		internal static void DrawThumbnail(Rect slot, string name, bool isRampUp)
		{
			if (Event.current == null || Event.current.type != EventType.Repaint) return;
			if (slot.width <= 1f || slot.height <= 1f) return;

			Rect box = new Rect(
				slot.x,
				slot.y + (slot.height - ThumbnailHeight) * 0.5f,
				Mathf.Min(ThumbnailWidth, slot.width),
				ThumbnailHeight);

			float excursion = Mathf.Max(0f, ExpressionEasing.MaxExcursion);
			float min = -excursion;
			float span = Mathf.Max(1e-3f, (1f + excursion) - min);

			var pts = new Vector3[Segments + 1];
			for (int i = 0; i <= Segments; i++)
			{
				float t = i / (float)Segments;
				float eased = ExpressionEasing.Evaluate(name, t);

				float v = isRampUp ? eased : 1f - eased;
				float norm = (v - min) / span;
				pts[i] = new Vector3(box.x + t * box.width, box.yMax - norm * box.height, 0f);
			}

			Color prev = Handles.color;
			Handles.color = FaceCueEditorDrawers.Themer.TextColor;
			Handles.DrawAAPolyLine(1.5f, pts);
			Handles.color = prev;
		}
	}
}
#endif
