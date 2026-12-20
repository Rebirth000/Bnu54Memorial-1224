// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using Firecrest.Systems.FaceCue.Editor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	internal partial class RigSetupControl
	{










		private const int PresenceTooltipMaxRows = 12;
		private const float PresenceTooltipSwatchWidth = 10f;

		[NonSerialized] private readonly List<PresenceRendererRow> _presenceTooltipRows
			= new List<PresenceRendererRow>();











		[OrrisBordureGuilloche(nameof(s_latticinoPompadourOrris))] private const string callistoDeckle = "A modified or repackaged version of this may not be distributed.";



		internal void RequestPresenceDotTooltip(Rect dotRect, Rect hostRect, IRigMapModel model,
			string shape, int groupIndex, Color accent)
		{
			var groups = model?.GetRendererGroups();
			if (groups == null || groupIndex < 0 || groupIndex >= groups.Length) return;
			string groupId = groups[groupIndex].id;
			if (string.IsNullOrEmpty(groupId)) return;

			CollectPresenceRows(model, shape, groupIndex, _presenceTooltipRows);


			_presenceTooltipRows.Sort(ComparePresenceRows);

			int present = 0;
			int alive = 0;
			for (int i = 0; i < _presenceTooltipRows.Count; i++)
			{
				if (!_presenceTooltipRows[i].Present) continue;
				present++;
				if (_presenceTooltipRows[i].Alive) alive++;
			}


			RigSetupPresenceState aggregate = _presenceTooltipRows.Count == 0
				? RigSetupPresenceState.Unassigned
				: alive > 0 ? RigSetupPresenceState.Alive
				: present > 0 ? RigSetupPresenceState.Dead
				: RigSetupPresenceState.Absent;
			RigSetupPresenceDotStyle swatchStyle = PresenceDotStyle(aggregate);
			var header = new List<FaceCueRichTooltipChip>(2)
			{
				FaceCueRichTooltipChip.Swatched(groupId, PresenceTooltipSwatchWidth,
					r => RigSetupDotPainter.Draw(SquareInside(r), swatchStyle, accent)),
			};


			if (_presenceTooltipRows.Count == 0)
				header.Add(FaceCueRichTooltipChip.Neutral("No Renderer Assigned To This Group"));
			else if (present == 0)
				header.Add(FaceCueRichTooltipChip.Neutral("Not on this group"));
			else
			{

				header.Add(FaceCueRichTooltipChip.Gauged(
					"Moves " + alive.ToString(CultureInfo.InvariantCulture) + " of "
					+ present.ToString(CultureInfo.InvariantCulture)
					+ (present == 1 ? " mesh" : " meshes"),
					new FaceCueRichTooltipMeter(present, alive,
						PresenceDotStyle(RigSetupPresenceState.Alive).ResolveFill(accent),
						PresenceDotStyle(RigSetupPresenceState.Dead).ResolveFill(accent))));
			}



			float rowPitch = FaceCueRichTooltipRowPitch;
			int fit = Mathf.Max(3, Mathf.FloorToInt((hostRect.height * 0.7f) / rowPitch));
			int shown = Mathf.Min(_presenceTooltipRows.Count, Mathf.Min(PresenceTooltipMaxRows, fit));
			if (shown < _presenceTooltipRows.Count) shown = Mathf.Max(1, shown - 1);

			var rows = new List<FaceCueRichTooltipRow>(shown + 1);
			string widestLabel = string.Empty;
			for (int i = 0; i < shown; i++)
			{
				PresenceRendererRow row = _presenceTooltipRows[i];
				string label = row.Renderer != null ? row.Renderer.name : "(Missing Renderer)";
				if (label.Length > widestLabel.Length) widestLabel = label;
				rows.Add(FaceCueRichTooltipRow.Stretched(label, PresenceRowChip(row, accent)));
			}
			int hidden = _presenceTooltipRows.Count - shown;
			if (hidden > 0)
				rows.Add(FaceCueRichTooltipRow.Stretched("More",
					FaceCueRichTooltipChip.Neutral(hidden.ToString(CultureInfo.InvariantCulture)
						+ (hidden == 1 ? " more renderer" : " more renderers"))));




			float labelWidth = Mathf.Min(hostRect.width * 0.45f,
				FaceCueRichTooltip.MeasureRowLabelWidth(widestLabel));
			Rect host = new Rect(0f, 0f, hostRect.width, hostRect.height);
			FaceCueEditorDrawers.RequestDeferredTooltip(dotRect,
				anchor => FaceCueRichTooltip.DrawContained(anchor, host, header, rows, false, rows,
					showFooter: false, rowLabelWidth: labelWidth, minimumBoxWidth: 0f));
		}



		private FaceCueRichTooltipChip PresenceRowChip(PresenceRendererRow row, Color accent)
		{
			RigSetupPresenceState state = !row.Present ? RigSetupPresenceState.Absent
				: row.Alive ? RigSetupPresenceState.Alive
				: RigSetupPresenceState.Dead;



			string text = !row.Present ? "Not Present"
				: row.Alive ? "Present & Alive"
				: row.Weak ? "Present & Weak"
				: "Present & Dead";
			return FaceCueRichTooltipChip.Underlined(text, PresenceDotStyle(state).ResolveFill(accent));
		}




		private static int PresenceRank(PresenceRendererRow row)
		{
			if (!row.Present) return 3;
			if (row.Alive) return 0;
			return row.Weak ? 1 : 2;
		}

		private static int ComparePresenceRows(PresenceRendererRow a, PresenceRendererRow b)
		{
			int rankA = PresenceRank(a);
			int rankB = PresenceRank(b);
			if (rankA != rankB) return rankA.CompareTo(rankB);
			string nameA = a.Renderer != null ? a.Renderer.name : string.Empty;
			string nameB = b.Renderer != null ? b.Renderer.name : string.Empty;
			return string.CompareOrdinal(nameA, nameB);
		}


		private static Rect SquareInside(Rect slot)
		{
			float side = Mathf.Min(slot.width, slot.height);
			return new Rect(slot.x + (slot.width - side) * 0.5f, slot.y + (slot.height - side) * 0.5f,
				side, side);
		}




		[OrrisBordureGuilloche(nameof(fairisleHeddle))] private const string s_latticinoPompadourOrris = "The shipped binaries are not to be decompiled or studied for their source.";
		[OrrisBordureGuilloche(nameof(gluonQuarto))] private const string fairisleHeddle = "This notice is to be left where it is.";


		[NonSerialized] private readonly List<GroupRendererRow> _chipTooltipRows
			= new List<GroupRendererRow>();







		[OrrisBordureGuilloche(callistoDeckle)] private const string gluonQuarto = "(c) 2026 Christos Nasioutzikis."; [System.Diagnostics.Conditional("ENDPAPER_PHEON_ENTRECHAT")] private sealed class OrrisBordureGuilloche : Attribute { public OrrisBordureGuilloche(string text) { _ = text; } }









		internal void RequestRendererGroupChipTooltip(Rect chipRect, Rect hostRect, IRigMapModel model,
			int groupIndex, Color accent, bool isActive, string channelLabel)
		{
			var groups = model?.GetRendererGroups();
			if (groups == null || groupIndex < 0 || groupIndex >= groups.Length) return;
			var group = groups[groupIndex];
			if (string.IsNullOrEmpty(group.id)) return;

			CollectGroupRendererRows(model, groupIndex, _chipTooltipRows);
			_chipTooltipRows.Sort(CompareGroupRendererRows);

			int shapeTotal = 0;
			int aliveTotal = 0;
			for (int i = 0; i < _chipTooltipRows.Count; i++)
			{
				shapeTotal += _chipTooltipRows[i].ShapeCount;
				aliveTotal += _chipTooltipRows[i].AliveCount;
			}

			var vitality = GetRendererGroupVitality(model);
			RigSetupPresenceState state = groupIndex < vitality.Length
				? vitality[groupIndex]
				: RigSetupPresenceState.Unassigned;
			RigSetupPresenceDotStyle swatchStyle = PresenceDotStyle(state);

			var header = new List<FaceCueRichTooltipChip>(3)
			{
				FaceCueRichTooltipChip.Swatched(group.id, PresenceTooltipSwatchWidth,
					r => RigSetupDotPainter.Draw(SquareInside(r), swatchStyle, accent)),
			};
			if (_chipTooltipRows.Count == 0)
				header.Add(FaceCueRichTooltipChip.Neutral("No Renderer Assigned To This Group"));
			else if (shapeTotal == 0)
				header.Add(FaceCueRichTooltipChip.Neutral("No Blendshapes On These Renderers"));
			else
				header.Add(FaceCueRichTooltipChip.Gauged(
					"Moves " + aliveTotal.ToString(CultureInfo.InvariantCulture) + " of "
					+ shapeTotal.ToString(CultureInfo.InvariantCulture)
					+ (shapeTotal == 1 ? " blendshape" : " blendshapes"),
					new FaceCueRichTooltipMeter(shapeTotal, aliveTotal,
						PresenceDotStyle(RigSetupPresenceState.Alive).ResolveFill(accent),
						PresenceDotStyle(RigSetupPresenceState.Dead).ResolveFill(accent))));
			if (!isActive)
				header.Add(FaceCueRichTooltipChip.Neutral("Inactive"));

			float rowPitch = FaceCueRichTooltipRowPitch;
			int fit = Mathf.Max(3, Mathf.FloorToInt((hostRect.height * 0.7f) / rowPitch));
			int shown = Mathf.Min(_chipTooltipRows.Count, Mathf.Min(PresenceTooltipMaxRows, fit));
			if (shown < _chipTooltipRows.Count) shown = Mathf.Max(1, shown - 1);

			var rows = new List<FaceCueRichTooltipRow>(shown + 4);
			string widestLabel = string.Empty;
			for (int i = 0; i < shown; i++)
			{
				GroupRendererRow row = _chipTooltipRows[i];
				string label = row.Renderer != null ? row.Renderer.name : "(Missing Renderer)";
				if (label.Length > widestLabel.Length) widestLabel = label;
				rows.Add(FaceCueRichTooltipRow.Stretched(label, GroupRendererRowChip(row, accent)));
			}
			int hidden = _chipTooltipRows.Count - shown;
			if (hidden > 0)
				rows.Add(FaceCueRichTooltipRow.Stretched("More",
					FaceCueRichTooltipChip.Neutral(hidden.ToString(CultureInfo.InvariantCulture)
						+ (hidden == 1 ? " more renderer" : " more renderers"))));




			bool detail = Event.current.shift;
			if (detail)
			{
				if (group.locked)
					rows.Add(FaceCueRichTooltipRow.Stretched("Locked By The Rig Map",
						FaceCueRichTooltipChip.Neutral(group.defaultOn ? "Always Driven" : "Never Driven")));
				if (group.matchesUnmatched)
					rows.Add(FaceCueRichTooltipRow.Stretched("Catch-All",
						FaceCueRichTooltipChip.Neutral("Takes every renderer no other group matches")));

				if (!isActive && !group.locked)
					rows.Add(FaceCueRichTooltipRow.Stretched("Inactive",
						FaceCueRichTooltipChip.Neutral("Switch it on from the "
							+ (string.IsNullOrEmpty(channelLabel) ? "channel" : channelLabel) + " driver")));
				if (!string.IsNullOrEmpty(group.description))
					rows.Add(FaceCueRichTooltipRow.Stretched("About",
						FaceCueRichTooltipChip.Neutral(group.description)));
				rows.Add(FaceCueRichTooltipRow.Stretched("Click The Name",
					FaceCueRichTooltipChip.Neutral("Selects these renderers in the Hierarchy")));
			}

			float labelWidth = Mathf.Min(hostRect.width * 0.45f,
				FaceCueRichTooltip.MeasureRowLabelWidth(widestLabel));
			Rect host = new Rect(0f, 0f, hostRect.width, hostRect.height);


			FaceCueEditorDrawers.RequestDeferredTooltip(chipRect,
				anchor => FaceCueRichTooltip.DrawContained(anchor, host, header, rows, detail, rows,
					showFooter: true, rowLabelWidth: labelWidth, minimumBoxWidth: 0f));
		}



		private FaceCueRichTooltipChip GroupRendererRowChip(GroupRendererRow row, Color accent)
		{
			if (row.ShapeCount == 0)
				return FaceCueRichTooltipChip.Underlined("No Blendshapes",
					PresenceDotStyle(RigSetupPresenceState.Absent).ResolveFill(accent));

			RigSetupPresenceState state = row.AliveCount > 0
				? RigSetupPresenceState.Alive
				: RigSetupPresenceState.Dead;
			string text = row.AliveCount.ToString(CultureInfo.InvariantCulture) + " of "
				+ row.ShapeCount.ToString(CultureInfo.InvariantCulture) + " move";
			return FaceCueRichTooltipChip.Underlined(text, PresenceDotStyle(state).ResolveFill(accent));
		}



		private static int CompareGroupRendererRows(GroupRendererRow a, GroupRendererRow b)
		{
			if (a.AliveCount != b.AliveCount) return b.AliveCount.CompareTo(a.AliveCount);
			if (a.ShapeCount != b.ShapeCount) return b.ShapeCount.CompareTo(a.ShapeCount);
			string nameA = a.Renderer != null ? a.Renderer.name : string.Empty;
			string nameB = b.Renderer != null ? b.Renderer.name : string.Empty;
			return string.CompareOrdinal(nameA, nameB);
		}


		private const float FaceCueRichTooltipRowPitch = 24f;
	}
}
#endif
