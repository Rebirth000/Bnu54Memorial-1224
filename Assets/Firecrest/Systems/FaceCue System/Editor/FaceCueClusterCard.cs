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

namespace Firecrest.Systems.FaceCue.Editor
{










	internal static class FaceCueClusterCard
	{
		private const float ClusterNameFieldYNudge = 3f;



		private static readonly Color DuplicateWarningOutline = new Color(1f, 0.82f, 0.15f, 1f);

		private const string DefaultNameTooltip =
			"Component cluster name. Used as the runtime dispatch key on ComponentsOnly recipes.";
		private const string DefaultRemoveTooltip = "Remove this component cluster.";




		private static readonly Dictionary<string, float> s_bodyHeightCache =
			new Dictionary<string, float>();
























		public static void DrawSection(string cacheKey,
			string clusterName, int entryCount,
			bool enabled, ref bool expanded,
			Action<string> renameCallback,
			Action<bool> setEnabledCallback,
			Action removeCallback,
			Action body,
			bool showToggle = true,
			bool isLocked = false,
			Action<Rect> drawRegionPipCallback = null,
			Action onAllBlendshapes = null,
			string allBlendshapesDisabledTip = null,
			string nameTooltip = null,
			string removeTooltip = null,
			bool nameEditable = true,
			float headerAccessoryWidth = 0f,
			Action<Rect> drawHeaderAccessory = null,
			string headerHelpText = null,
			string duplicateWarning = null,
			string heldReason = null,
			bool heldEnabled = false)
		{
			GUILayout.Space(FaceCueEditorDrawers.ClusterSectionTopSpacing);

			bool warn = !string.IsNullOrEmpty(duplicateWarning);
			if (warn) EditorGUILayout.HelpBox(duplicateWarning, MessageType.Warning);

			expanded = DrawHeaderBand(clusterName, entryCount, enabled, expanded,
				renameCallback, setEnabledCallback, removeCallback, showToggle, isLocked,
				drawRegionPipCallback, onAllBlendshapes, allBlendshapesDisabledTip,
				nameTooltip, removeTooltip, nameEditable, headerAccessoryWidth, drawHeaderAccessory,
				headerHelpText, warn, heldReason, heldEnabled);

			if (expanded && body != null)
				DrawBodyRegion(cacheKey, body, warn);

			GUILayout.Space(FaceCueEditorDrawers.ClusterSectionBottomSpacing);
		}

		private static bool DrawHeaderBand(string clusterName, int entryCount,
			bool enabled, bool expanded,
			Action<string> renameCallback,
			Action<bool> setEnabledCallback,
			Action removeCallback,
			bool showToggle,
			bool isLocked,
			Action<Rect> drawRegionPipCallback,
			Action onAllBlendshapes,
			string allBlendshapesDisabledTip,
			string nameTooltip,
			string removeTooltip,
			bool nameEditable,
			float headerAccessoryWidth,
			Action<Rect> drawHeaderAccessory,
			string headerHelpText,
			bool warnOutline,
			string heldReason,
			bool heldEnabled)
		{
			float headerH = FaceCueEditorDrawers.ClusterSectionHeaderHeight;
			float pad     = FaceCueEditorDrawers.ClusterSectionHeaderPadding;
			float arrowW  = FaceCueEditorDrawers.ClusterSectionArrowWidth;
			float togW    = showToggle ? FaceCueEditorDrawers.ClusterSectionToggleWidth : 0f;
			float remW    = FaceCueEditorDrawers.ClusterSectionRemoveWidth;
			float countW  = FaceCueEditorDrawers.ClusterSectionCountBadgeWidth;
			float countH  = FaceCueEditorDrawers.ClusterSectionCountBadgeHeight;
			float radius  = FaceCueEditorDrawers.ClusterSectionRadius;
			float bThick  = FaceCueEditorDrawers.ClusterSectionBorderThickness;

			Rect band = GUILayoutUtility.GetRect(0f, headerH,
				GUILayout.ExpandWidth(true), GUILayout.Height(headerH));

			Vector4 headerCorners = expanded
				? new Vector4(radius, radius, 0f, 0f)
				: new Vector4(radius, radius, radius, radius);
			if (Event.current.type == EventType.Repaint)
			{
				GUI.DrawTexture(band, Texture2D.whiteTexture, ScaleMode.StretchToFill,
					true, 0f, FaceCueEditorDrawers.ClusterSectionHeaderBackground,
					Vector4.zero, headerCorners);
				DrawRoundedRectOutline(band,
					warnOutline ? DuplicateWarningOutline : FaceCueEditorDrawers.ClusterSectionBorder,
					warnOutline ? Mathf.Max(bThick, 2f) : bThick, headerCorners);
			}


			float midY = band.y + (band.height - 22f) * 0.5f;

			float x = band.x + pad;
			Rect arrowRect = new Rect(x, band.y, arrowW, band.height);
			x += arrowW + 4f;

			Rect countRect = new Rect(x,
				band.y + (band.height - countH) * 0.5f,
				countW, countH);
			x += countW + 8f;

			bool hasAllBtn = onAllBlendshapes != null
				|| !string.IsNullOrEmpty(allBlendshapesDisabledTip);
			float allBtnW = hasAllBtn ? remW : 0f;
			Rect allBtnRect = hasAllBtn
				? new Rect(x, band.y + (band.height - allBtnW) * 0.5f, allBtnW, allBtnW)
				: default;
			if (hasAllBtn) x += allBtnW + 6f;

			Rect removeRect = new Rect(
				band.xMax - pad - remW,
				band.y + (band.height - remW) * 0.5f,
				remW, remW);




			bool hasHelp = !string.IsNullOrEmpty(headerHelpText);
			float helpW = hasHelp ? countH : 0f;
			Rect helpRect = hasHelp
				? new Rect(removeRect.x - 6f - helpW, band.y + (band.height - countH) * 0.5f, helpW, countH)
				: default;
			float afterHelp = hasHelp ? helpRect.x : removeRect.x;



			Rect toggleRect = showToggle
				? new Rect(afterHelp - 6f - togW, midY, togW, 22f)
				: default;
			float trailingEdge = showToggle ? toggleRect.x : afterHelp;



			bool hasAccessory = headerAccessoryWidth > 0f && drawHeaderAccessory != null;
			Rect accessoryRect = default;
			if (hasAccessory)
			{
				accessoryRect = new Rect(trailingEdge - 6f - headerAccessoryWidth, midY, headerAccessoryWidth, 22f);
				trailingEdge = accessoryRect.x;
			}

			bool hasRegionPip = drawRegionPipCallback != null;
			float pipSize = hasRegionPip ? FaceCueEditorDrawers.RegionPipSize : 0f;
			float pipPadL = hasRegionPip ? FaceCueEditorDrawers.RegionPipSpacerComponentRowLeft : 0f;
			float pipPadR = hasRegionPip ? FaceCueEditorDrawers.RegionPipSpacerComponentRowRight : 0f;
			Rect pipRect = hasRegionPip
				? new Rect(trailingEdge - pipPadR - pipSize,
					band.y + (band.height - pipSize) * 0.5f,
					pipSize, pipSize)
				: default;

			float nameRectMax = hasRegionPip ? (pipRect.x - pipPadL) : (trailingEdge - 8f);
			Rect nameRect = new Rect(x,
				band.y + (band.height - 22f) * 0.5f,
				Mathf.Max(0f, nameRectMax - x), 22f);

			DrawFoldArrow(arrowRect, expanded);
			if (Event.current.type == EventType.MouseDown
				&& Event.current.button == 0
				&& arrowRect.Contains(Event.current.mousePosition))
			{
				expanded = !expanded;
				Event.current.Use();
				GUI.changed = true;
			}

			DrawCountBadge(countRect, entryCount);

			if (hasHelp) DrawHelpBadge(helpRect, headerHelpText);

			if (hasAllBtn)
			{
				Action openAll = onAllBlendshapes;
				bool allEnabled = openAll != null;
				string allTip = allEnabled
					? "Author all blendshapes for this component as a slider list."
					: allBlendshapesDisabledTip;
				using (new EditorGUI.DisabledScope(!allEnabled))
				{
					FaceCueEditorDrawers.SquareButton(allBtnRect,
						new GUIContent("≡", allTip),
						() => openAll?.Invoke(),
						overrideSize: allBtnW, verticalGutter: 0f);
				}

				if (!allEnabled)
					GUI.Label(allBtnRect, new GUIContent(string.Empty, allTip));
			}

			Action<string> rename = renameCallback;
			string capturedName = clusterName ?? "component";



			if (isLocked || !nameEditable)
			{
				DrawLockedNameLabel(nameRect, capturedName);
			}
			else
			{


				Rect fieldRect = new Rect(nameRect.x,
					nameRect.y - ClusterNameFieldYNudge,
					nameRect.width, nameRect.height);
				float prevLabelW = EditorGUIUtility.labelWidth;
				EditorGUIUtility.labelWidth = 0.01f;
				try
				{
					FaceCueEditorDrawers.Field<string>(fieldRect,
						string.Empty,
						() => capturedName,
						v =>
						{
							if (string.Equals(v, capturedName, StringComparison.Ordinal)) return;
							rename?.Invoke(v);
						},
						FieldTier.None,
						tooltip: nameTooltip ?? DefaultNameTooltip);
				}
				finally
				{
					EditorGUIUtility.labelWidth = prevLabelW;
				}
			}

			if (hasRegionPip)
				drawRegionPipCallback(pipRect);

			if (showToggle && !string.IsNullOrEmpty(heldReason))
			{
				bool held = heldEnabled;
				using (new EditorGUI.DisabledScope(true))
					FaceCueEditorDrawers.ToggleButtonAt(toggleRect, "Enabled", "Disabled", () => held, _ => { });

				GUI.Label(toggleRect, new GUIContent(string.Empty, heldReason));
			}
			else if (showToggle)
			{
				Action<bool> setEnabled = setEnabledCallback;
				bool capturedEnabled = enabled;
				FaceCueEditorDrawers.ToggleButtonAt(toggleRect, "Enabled", "Disabled",
					() => capturedEnabled, v => setEnabled?.Invoke(v));
			}

			using (new EditorGUI.DisabledScope(isLocked))
			{
				Action remove = removeCallback;
				FaceCueEditorDrawers.SquareButton(removeRect,
					new GUIContent("✖",
						isLocked
							? "Locked. This item can't be removed."
							: (removeTooltip ?? DefaultRemoveTooltip)),
					() => { if (!isLocked) remove?.Invoke(); },
					overrideSize: remW, verticalGutter: 0f);
			}

			if (hasAccessory)
				drawHeaderAccessory(accessoryRect);

			return expanded;
		}



		private static void DrawBodyRegion(string cacheKey, Action body, bool warnOutline)
		{
			float radius = FaceCueEditorDrawers.ClusterSectionRadius;
			float bThick = FaceCueEditorDrawers.ClusterSectionBorderThickness;
			float padL   = FaceCueEditorDrawers.ClusterSectionContentLeftSpacing;
			float padR   = FaceCueEditorDrawers.ClusterSectionContentRightSpacing;
			float padT   = FaceCueEditorDrawers.ClusterSectionContentTopSpacing;
			float padB   = FaceCueEditorDrawers.ClusterSectionContentBottomSpacing;

			string hashKey = cacheKey ?? string.Empty;

			using (new EditorGUILayout.VerticalScope(GUILayout.ExpandWidth(true)))
			{
				Rect bodyStart = GUILayoutUtility.GetRect(0f, 0f,
					GUILayout.ExpandWidth(true), GUILayout.Height(0f));

				if (Event.current.type == EventType.Repaint
					&& s_bodyHeightCache.TryGetValue(hashKey, out float cachedH)
					&& cachedH > 0f)
				{
					Rect bodyRect = new Rect(bodyStart.x, bodyStart.y, bodyStart.width, cachedH);
					Vector4 corners = new Vector4(0f, 0f, radius, radius);
					GUI.DrawTexture(bodyRect, Texture2D.whiteTexture,
						ScaleMode.StretchToFill, true, 0f,
						FaceCueEditorDrawers.ClusterSectionBackground,
						Vector4.zero, corners);
					DrawRoundedRectOutline(bodyRect,
						warnOutline ? DuplicateWarningOutline : FaceCueEditorDrawers.ClusterSectionBorder,
						warnOutline ? Mathf.Max(bThick, 2f) : bThick, corners);
				}

				GUILayout.Space(padT);
				using (new EditorGUILayout.HorizontalScope(GUILayout.ExpandWidth(true)))
				{
					if (padL > 0f) GUILayout.Space(padL);
					using (new EditorGUILayout.VerticalScope(GUILayout.ExpandWidth(true)))
					{
						body?.Invoke();
					}
					if (padR > 0f) GUILayout.Space(padR);
				}
				GUILayout.Space(padB);

				Rect bodyEnd = GUILayoutUtility.GetRect(0f, 0f,
					GUILayout.ExpandWidth(true), GUILayout.Height(0f));

				if (Event.current.type == EventType.Repaint)
					s_bodyHeightCache[hashKey] = bodyEnd.y - bodyStart.y;
			}
		}



		private static GUIStyle s_lockedNameStyle;
		private static void DrawLockedNameLabel(Rect nameRect, string text)
		{
			if (s_lockedNameStyle == null)
			{
				s_lockedNameStyle = new GUIStyle(EditorStyles.label)
				{
					alignment = TextAnchor.MiddleLeft,
					padding = new RectOffset(4, 4, 0, 0),
				};
			}
			s_lockedNameStyle.fontSize = FaceCueEditorDrawers.ClusterSectionHeaderFontSize;
			Color prev = s_lockedNameStyle.normal.textColor;
			s_lockedNameStyle.normal.textColor = FaceCueEditorDrawers.ClusterSectionLockedNameText;

			if (Event.current.type == EventType.Repaint)
			{
				float radius = FaceCueEditorDrawers.ClusterSectionRadius;
				Vector4 corners = new Vector4(radius, radius, radius, radius);
				GUI.DrawTexture(nameRect, Texture2D.whiteTexture, ScaleMode.StretchToFill,
					true, 0f, FaceCueEditorDrawers.ClusterSectionLockedNameBackground,
					Vector4.zero, corners);
				DrawRoundedRectOutline(nameRect,
					FaceCueEditorDrawers.ClusterSectionLockedNameBorder, 1f, corners);
			}
			GUI.Label(nameRect, new GUIContent(text,
				"Locked. This item can't be renamed."),
				s_lockedNameStyle);
			s_lockedNameStyle.normal.textColor = prev;
		}

		private static GUIStyle s_arrowStyle;
		private static void DrawFoldArrow(Rect rect, bool expanded)
		{
			if (Event.current.type != EventType.Repaint) return;
			if (s_arrowStyle == null)
			{
				s_arrowStyle = new GUIStyle(EditorStyles.label)
				{
					alignment = TextAnchor.MiddleCenter,
					fontSize = 11,
					padding = new RectOffset(0, 0, 0, 0),
				};
			}
			var prev = s_arrowStyle.normal.textColor;
			s_arrowStyle.normal.textColor = FaceCueEditorDrawers.ClusterSectionArrowColor;
			FaceCueEditorDrawers.DrawFoldArrow(rect, expanded, s_arrowStyle);
			s_arrowStyle.normal.textColor = prev;
		}

		private static GUIStyle s_countBadgeStyle;


















		public static void CountBadge(Rect rect, int count, string tooltip = null,
			Color? overrideBorder = null, string overrideGlyph = null, Color? overrideTextColor = null,
			Color? overrideBackground = null, GUIStyle overrideTextStyle = null)
			=> DrawCountBadge(rect, count, tooltip, overrideBorder, overrideGlyph, overrideTextColor,
				overrideBackground, overrideTextStyle);











		internal static void CountCells(Rect rect, IReadOnlyList<string[]> tags, IReadOnlyList<Color> tagColors,
			IReadOnlyList<string> pills, IReadOnlyList<Color> pillColors)
		{
			if (tags.Count == 0) return;
			if (s_countCellTagStyle == null)
				s_countCellTagStyle = new GUIStyle(EditorStyles.miniBoldLabel) { alignment = TextAnchor.MiddleLeft };

			const float gap = 6f;
			float badgeH = FaceCueEditorDrawers.ClusterSectionCountBadgeHeight;
			float cellW = rect.width / tags.Count;


			int levels = 1;
			for (int i = 0; i < tags.Count; i++) levels = Mathf.Max(levels, tags[i].Length);
			int level = levels - 1;
			for (int l = 0; l < levels; l++)
			{
				bool fits = true;
				for (int i = 0; i < tags.Count && fits; i++)
				{
					string tag = tags[i][Mathf.Min(l, tags[i].Length - 1)].ToUpperInvariant();
					fits = s_countCellTagStyle.CalcSize(new GUIContent(tag)).x + gap + CountCellPillWidth(pills[i]) <= cellW - 4f;
				}
				if (!fits) continue;
				level = l;
				break;
			}

			for (int i = 0; i < tags.Count; i++)
			{
				var cellRect = new Rect(rect.x + i * cellW, rect.y, cellW, rect.height);
				if (i > 0 && Event.current.type == EventType.Repaint)
					EditorGUI.DrawRect(new Rect(cellRect.x, rect.y + 3f, 1f, rect.height - 6f),
						FaceCueEditorDrawers.ClusterSectionCountBadgeBorder);

				var tag = new GUIContent(tags[i][Mathf.Min(level, tags[i].Length - 1)].ToUpperInvariant());
				Color before = s_countCellTagStyle.normal.textColor;
				if (tagColors != null) s_countCellTagStyle.normal.textColor = tagColors[i];
				float tagW = s_countCellTagStyle.CalcSize(tag).x;
				float badgeW = CountCellPillWidth(pills[i]);
				float x = cellRect.center.x - (tagW + gap + badgeW) * 0.5f;
				GUI.Label(new Rect(x, rect.y, tagW, rect.height), tag, s_countCellTagStyle);
				s_countCellTagStyle.normal.textColor = before;
				CountBadge(new Rect(x + tagW + gap, rect.y + (rect.height - badgeH) * 0.5f, badgeW, badgeH),
					0, overrideGlyph: pills[i], overrideTextColor: pillColors != null ? pillColors[i] : (Color?)null);
			}
		}


		internal static float CountCellPillWidth(string text)
			=> Mathf.Max(FaceCueEditorDrawers.ClusterSectionCountBadgeWidth, CountBadgeTextWidth(text) + 12f);

		private static GUIStyle s_countCellTagStyle;

















		public static void BadgeRow(Rect rect, string[][] wordings, string[] tooltips)
		{
			if (wordings == null || wordings.Length == 0) return;

			string[] texts = ChooseBadgeWording(rect.width, wordings);
			if (texts == null || texts.Length == 0) return;
			float available = rect.width - BadgeRowGap * (texts.Length - 1);
			if (available <= 0f) return;

			var widths = new float[texts.Length];
			float natural = 0f;
			for (int i = 0; i < texts.Length; i++)
			{
				widths[i] = MeasureRowBadgeWidth(texts[i]);
				natural += widths[i];
			}
			if (natural <= 0f) return;

			float scale = available / natural;
			float h = Mathf.Min(rect.height, FaceCueEditorDrawers.ClusterSectionCountBadgeHeight);
			float y = rect.y + (rect.height - h) * 0.5f;

			float x = rect.x;
			for (int i = 0; i < texts.Length; i++)
			{
				float w = widths[i] * scale;
				string tip = tooltips != null && i < tooltips.Length ? tooltips[i] : null;
				CountBadge(new Rect(x, y, w, h), 0, tooltip: tip,
					overrideGlyph: texts[i], overrideTextStyle: RowBadgeStyle());
				x += w + BadgeRowGap;
			}
		}



		private const float BadgeRowPaddingX = 14f;
		private const float BadgeRowGap = 4f;
		private static GUIStyle s_rowBadgeStyle;


		private static string[] ChooseBadgeWording(float width, string[][] wordings)
		{
			for (int i = 0; i < wordings.Length; i++)
				if (NaturalBadgeRowWidth(wordings[i]) <= width) return wordings[i];
			return wordings[wordings.Length - 1];
		}

		private static float NaturalBadgeRowWidth(string[] texts)
		{
			if (texts == null || texts.Length == 0) return 0f;
			float w = BadgeRowGap * (texts.Length - 1);
			for (int i = 0; i < texts.Length; i++) w += MeasureRowBadgeWidth(texts[i]);
			return w;
		}



		private static GUIStyle RowBadgeStyle()
		{
			if (s_rowBadgeStyle == null)
			{
				s_rowBadgeStyle = new GUIStyle(EditorStyles.miniLabel)
				{
					alignment = TextAnchor.MiddleCenter,
					padding = new RectOffset(0, 0, 0, 0),
					richText = true,
				};
			}
			s_rowBadgeStyle.fontSize = FaceCueEditorDrawers.ClusterSectionCountBadgeFontSize;
			return s_rowBadgeStyle;
		}

		private static float MeasureRowBadgeWidth(string text)
			=> RowBadgeStyle().CalcSize(new GUIContent(text)).x + BadgeRowPaddingX;



		internal static float CountBadgeTextWidth(string text)
			=> CountBadgeStyle().CalcSize(new GUIContent(text)).x;

		private static GUIStyle CountBadgeStyle()
		{
			if (s_countBadgeStyle == null)
			{
				s_countBadgeStyle = new GUIStyle(EditorStyles.miniBoldLabel)
				{
					alignment = TextAnchor.MiddleCenter,
					padding = new RectOffset(0, 0, 0, 0),
				};
			}
			s_countBadgeStyle.fontSize = FaceCueEditorDrawers.ClusterSectionCountBadgeFontSize;
			return s_countBadgeStyle;
		}

		private static void DrawCountBadge(Rect rect, int count, string tooltip = null,
			Color? overrideBorder = null, string overrideGlyph = null, Color? overrideTextColor = null,
			Color? overrideBackground = null, GUIStyle overrideTextStyle = null)
		{
			if (Event.current.type == EventType.Repaint)
			{
				float r = FaceCueEditorDrawers.ClusterSectionCountBadgeRadius;
				Vector4 corners = new Vector4(r, r, r, r);
				GUI.DrawTexture(rect, Texture2D.whiteTexture, ScaleMode.StretchToFill,
					true, 0f,
					overrideBackground ?? FaceCueEditorDrawers.ClusterSectionCountBadgeBackground,
					Vector4.zero, corners);
				DrawRoundedRectOutline(rect,
					overrideBorder ?? FaceCueEditorDrawers.ClusterSectionCountBadgeBorder,
					1f, corners);
			}

			var style = overrideTextStyle ?? CountBadgeStyle();

			var prev = style.normal.textColor;
			style.normal.textColor =
				overrideTextColor ?? FaceCueEditorDrawers.ClusterSectionCountBadgeText;
			GUI.Label(rect, new GUIContent(overrideGlyph ?? count.ToString(), tooltip), style);
			style.normal.textColor = prev;
		}

		[MurrineEndpaperRhizomorph(s_nebariOrthodromeQuarto)] private const string kArgentChaptalizationClewline = "Recovering source from the compiled parts of this is not allowed."; [System.Diagnostics.Conditional("REMONTOIRE_FOLIOT")] private sealed class MurrineEndpaperRhizomorph : Attribute { public MurrineEndpaperRhizomorph(string text) { _ = text; } }
		[MurrineEndpaperRhizomorph(nameof(BunjinRiddling))] private const string s_nebariOrthodromeQuarto = "Your right to use this is only what the Unity Asset Store agreement grants.";

		private static void DrawHelpBadge(Rect rect, string tooltip)
		{
			if (Event.current.type == EventType.Repaint)
			{
				float r = FaceCueEditorDrawers.ClusterSectionCountBadgeRadius;
				Vector4 corners = new Vector4(r, r, r, r);
				GUI.DrawTexture(rect, Texture2D.whiteTexture, ScaleMode.StretchToFill,
					true, 0f, FaceCueEditorDrawers.ClusterSectionCountBadgeBackground,
					Vector4.zero, corners);
				DrawRoundedRectOutline(rect, FaceCueEditorDrawers.ClusterSectionCountBadgeBorder,
					1f, corners);
			}


			FaceCueEditorDrawers.DrawIconOrGlyph(rect, "help", "?",
				FaceCueEditorDrawers.ClusterSectionCountBadgeText, inset: 2f);

			GUI.Label(rect, new GUIContent(string.Empty, tooltip));
		}

		[MurrineEndpaperRhizomorph(kEchinusFougere)] private const string BunjinRiddling = "This is not licensed as material for training AI or machine learning systems.";
		[MurrineEndpaperRhizomorph(kArgentChaptalizationClewline)] private const string kEchinusFougere = "This notice is to be left where it is.";



		public static void DrawRoundedRectOutline(Rect rect, Color color,
			float thickness, Vector4 corners)
		{
			GUI.DrawTexture(rect, Texture2D.whiteTexture, ScaleMode.StretchToFill,
				true, 0f, color, new Vector4(thickness, thickness, thickness, thickness),
				corners);
		}
	}
}
#endif
