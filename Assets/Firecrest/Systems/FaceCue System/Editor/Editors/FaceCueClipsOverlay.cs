// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





#if UNITY_EDITOR && FACECUE_TIMELINE
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Overlays;
using UnityEditor.Timeline;
using UnityEngine;
using UnityEngine.Timeline;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{









	[Overlay(typeof(SceneView), OverlayId, "FaceCue Clips", false)]
	internal class FaceCueClipsOverlay : IMGUIOverlay
	{
		private const string OverlayId = "firecrest-facecue-clips";
		private const string PinnedKey = "Firecrest.FaceCue.Timeline.ClipsOverlayPinned";
		private const string DismissedKey = "Firecrest.FaceCue.Timeline.ClipsOverlayDismissed";

		private const string EmotionTimingLabel = "Emotions Timing";
		private const string ExpressionsLabel = "Expressions";



		private const string EmotionTimingIconStem = "realtime";
		private const string EmotionTimingGlyph = "⏱";
		private const string ExpressionsIconStem = "preview";
		private const string ExpressionsGlyph = "\U0001F441";

		private const string EmotionTimingTooltip =
			"Draws how each emotion rises, holds and falls on the face.";
		private const string ExpressionsTooltip =
			"Draws the expressions each emotion is built from, each on its own timing.";

		private const string PinTooltip =
			"Keep this panel up while a FaceCue emotion track is open, instead of only while a clip is selected.";



		private const float ButtonChrome = 12f + 2f + 16f + 8f;
		private const float ButtonGap = 4f;
		private const float PinGap = 8f;
		private const float RowPadding = 4f;


		private const float SurfaceOpacity = 0.82f;



		private const float IconZone = 16f;

		private static float _emotionTimingWidth;
		private static float _expressionsWidth;
		private static readonly GUIContent CalcContent = new GUIContent();
		private static GUIContent _builtInPin;



		private bool _settingDisplayed;


		private static bool Pinned
		{
			get => EditorPrefs.GetBool(PinnedKey, false);
			set => EditorPrefs.SetBool(PinnedKey, value);
		}


		private static bool Dismissed
		{
			get => EditorPrefs.GetBool(DismissedKey, false);
			set => EditorPrefs.SetBool(DismissedKey, value);
		}




		private static readonly List<FaceCueClipsOverlay> Instances = new List<FaceCueClipsOverlay>();


		public FaceCueClipsOverlay()
		{
			Instances.Add(this);
			displayedChanged += OnDisplayedChanged;
			SyncAll();
		}


		public override void OnCreated()
		{
			SyncVisibility();
		}


		public override void OnWillBeDestroyed()
		{
			displayedChanged -= OnDisplayedChanged;
			Instances.Remove(this);
		}









		internal static void SyncAll()
		{
			for (int i = Instances.Count - 1; i >= 0; i--)
			{
				if (Instances[i] == null) { Instances.RemoveAt(i); continue; }
				Instances[i].SyncVisibility();
			}
		}


		public override void OnGUI()
		{
			EnsureMetrics();




			float rowHeight = FaceCueEditorDrawers.ButtonRowHeight();
			float width = _emotionTimingWidth + ButtonGap + _expressionsWidth
				+ PinGap + rowHeight + RowPadding * 2f;

			Rect area = GUILayoutUtility.GetRect(width, rowHeight + RowPadding * 2f,
				GUILayout.Width(width), GUILayout.Height(rowHeight + RowPadding * 2f));

			if (Event.current.type == EventType.Repaint)
			{
				Color surface = FaceCueEditorDrawers.PanelSurface;
				surface.a *= SurfaceOpacity;
				FaceCueRoundedRect.DrawRoundedRect(area, surface);
			}

			float x = area.x + RowPadding;
			float y = area.y + RowPadding;

			Switch(new Rect(x, y, _emotionTimingWidth, rowHeight),
				EmotionTimingLabel, EmotionTimingIconStem, EmotionTimingGlyph, EmotionTimingTooltip,
				FaceCueClipShapePreference.DrawEmotionTiming,
				() => FaceCueClipShapePreference.DrawEmotionTiming =
					!FaceCueClipShapePreference.DrawEmotionTiming);

			x += _emotionTimingWidth + ButtonGap;
			Switch(new Rect(x, y, _expressionsWidth, rowHeight),
				ExpressionsLabel, ExpressionsIconStem, ExpressionsGlyph, ExpressionsTooltip,
				FaceCueClipShapePreference.DrawExpressions,
				() => FaceCueClipShapePreference.DrawExpressions =
					!FaceCueClipShapePreference.DrawExpressions);

			Pin(new Rect(area.xMax - RowPadding - rowHeight, y, rowHeight, rowHeight));
		}





		private static void Switch(Rect rect, string label, string iconStem, string glyph,
			string tooltip, bool on, Action flip)
		{
			var e = Event.current;
			if (e.type == EventType.MouseDown && e.button == 0 && rect.Contains(e.mousePosition))
			{
				flip();
				e.Use();
				return;
			}

			FaceCueEditorDrawers.ToggleButtonAt(rect, string.Empty, string.Empty, () => on, _ => { });
			FaceCueEditorDrawers.DrawButtonLabelWithTrailingIcon(rect, label, iconStem, glyph);
			GUI.Label(rect, new GUIContent(string.Empty, tooltip));
		}




		private static void Pin(Rect rect)
		{
			bool pinned = Pinned;
			var e = Event.current;

			if (e.type == EventType.MouseDown && e.button == 0 && rect.Contains(e.mousePosition))
			{
				Pinned = !pinned;
				SyncAll();
				e.Use();
				return;
			}

			FaceCueEditorDrawers.ToggleButtonAt(rect, string.Empty, string.Empty,
				() => pinned, _ => { });

			if (e.type == EventType.Repaint) DrawPinMark(rect);

			GUI.Label(rect, new GUIContent(string.Empty, PinTooltip));
		}



		private static void DrawPinMark(Rect rect)
		{
			var icon = new Rect(0f, 0f, IconZone, IconZone) { center = rect.center };

			Texture2D themed = FaceCueEditorDrawers.LoadEditorIcon("pin");
			if (themed != null)
			{
				FaceCueEditorDrawers.DrawEditorIcon(icon, themed,
					FaceCueEditorDrawers.ButtonLabelColor, 1f);
				return;
			}

			_builtInPin ??= EditorGUIUtility.IconContent("pin");
			if (_builtInPin == null || _builtInPin.image == null) return;

			Color previous = GUI.color;
			GUI.color = FaceCueEditorDrawers.ButtonLabelColor;
			GUI.DrawTexture(icon, _builtInPin.image, ScaleMode.ScaleToFit);
			GUI.color = previous;
		}

		private static void EnsureMetrics()
		{
			if (_emotionTimingWidth > 0f) return;

			_emotionTimingWidth = WidthFor(EmotionTimingLabel);
			_expressionsWidth = WidthFor(ExpressionsLabel);
		}

		private static float WidthFor(string label)
		{
			CalcContent.text = label;
			return Mathf.Ceil(EditorStyles.label.CalcSize(CalcContent).x) + ButtonChrome;
		}



		private void OnDisplayedChanged(bool value)
		{
			if (_settingDisplayed) return;
			Dismissed = !value;
		}

		private void SyncVisibility()
		{
			if (Dismissed) return;




			bool wanted = AnEmotionClipIsSelected()
				|| (Pinned && TimelineHoldsAnEmotionTrack());
			if (displayed == wanted) return;

			_settingDisplayed = true;
			try { displayed = wanted; }
			finally { _settingDisplayed = false; }
		}

		private static bool AnEmotionClipIsSelected()
		{
			TimelineClip[] clips = TimelineEditor.selectedClips;
			if (clips == null) return false;

			for (int i = 0; i < clips.Length; i++)
				if (clips[i] != null && clips[i].asset is FaceCueEmotionClip) return true;

			return false;
		}

		private static bool TimelineHoldsAnEmotionTrack()
		{
			TimelineAsset asset = TimelineEditor.inspectedAsset;
			if (asset == null) return false;

			foreach (TrackAsset track in asset.GetOutputTracks())
				if (track is FaceCueEmotionTrack) return true;

			return false;
		}
	}
}
#endif
