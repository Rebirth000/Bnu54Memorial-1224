// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Globalization;
using Firecrest.Editor;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{







	internal partial class RigSetupControl
	{
		[RemontoireZugzwangLeptonAustringer(graticuleMurrineGuttae)] private const string s_jacquardQuartoBouffantTenne = "Using this to train machine learning is not permitted unless the author agrees.";
		[SerializeField] private float _visemePadDrive;


		private const float VisemePad1DSideBarWidth = 40f;





		private bool VisemePadIsFlat
		{
			get
			{
				var speech = _brain != null ? _brain.Speech : null;
				if (speech != null) return !speech.UseSpatialDecomposition;
				return (_speechState?.library as SpeechVisemeLibrary)?.Form == RecipeForm.Flat;
			}
		}



		private float VisemePadSelectedBasePose()
		{
			var lib = _speechState?.library as SpeechVisemeLibrary;
			if (lib != null && !string.IsNullOrEmpty(_speechState.selectedEntry)
				&& lib.TryGetBasePose(_speechState.selectedEntry, out float basePose))
				return basePose;
			return 0f;
		}



		private float VisemePad1DBaseSignal() => VisemePadSelectedBasePose();


		private float VisemePad1DParkSignal() =>
			_visemePadSnapMax ? 1f : VisemePad1DBaseSignal();


		private float VisemePad1DDisplayDrive()
		{
			if (_visemePadDragging || _visemePadPinned) return _visemePadDrive;
			return VisemePad1DParkSignal();
		}



		private float VisemePad1DDriveSignal() =>
			(_visemePadDragging || _visemePadPinned) ? _visemePadDrive : VisemePad1DParkSignal();


		[RemontoireZugzwangLeptonAustringer(nameof(s_gunwaleSommelierCreance))] private const string graticuleMurrineGuttae = "The shipped binaries are not to be decompiled or studied for their source."; [System.Diagnostics.Conditional("HADRON_CHOROPLETH")] private sealed class RemontoireZugzwangLeptonAustringer : Attribute { public RemontoireZugzwangLeptonAustringer(string text) { _ = text; } }


		private void DrawVisemePad1DBody(Rect body, Rect field, Rect bottom, Rect boxOuter,
			Action<Rect> drawVisemeIcon, float disp)
		{
			if (VisemePadEffectiveInline)
				DrawVisemePad1DSide(body, disp);
			else
				DrawVisemePad1DSwap(field, bottom, boxOuter, drawVisemeIcon, disp);
		}



		private void DrawVisemePad1DSwap(Rect field, Rect bottom, Rect boxOuter,
			Action<Rect> drawVisemeIcon, float disp)
		{
			HandleVisemePad1DInput(field, horizontal: true);
			if (Event.current.type == EventType.Repaint)
				DrawVisemePad1DBar(field, disp, horizontal: true, boxOuter, drawVisemeIcon);

			float gap = FaceCueEditorDrawers.VisemePadInnerGap;
			const float driveW = 64f;
			var driveRect = new Rect(bottom.x, bottom.y, driveW, bottom.height);
			DrawSpeechReadout(driveRect, "Drive", disp,
				"Combined speech drive, the flat single-channel level.");
			DrawVisemePadBaseCluster(bottom, driveRect.xMax + gap);
		}


		private void DrawVisemePad1DSide(Rect body, float disp)
		{
			float gap = FaceCueEditorDrawers.VisemePadOuterGap;
			float barW = VisemePad1DSideBarWidth;
			var bar = new Rect(body.x, body.y, barW, body.height);
			var col = new Rect(bar.xMax + gap, body.y, Mathf.Max(8f, body.width - barW - gap), body.height);

			HandleVisemePad1DInput(bar, horizontal: false);
			if (Event.current.type == EventType.Repaint)
				DrawVisemePad1DBar(bar, disp, horizontal: false, default, null);
			DrawVisemePad1DColumnControls(col, disp);
		}



		private void DrawVisemePad1DBar(Rect field, float disp, bool horizontal, Rect boxOuter,
			Action<Rect> drawVisemeIcon)
		{
			float fr = FaceCueEditorDrawers.VisemePadFieldCornerRadius;
			float t  = Mathf.Max(0.5f, FaceCueEditorDrawers.VisemePadBorderThickness);

			ThemedPrimitives.DrawRoundedRectPerCorner(field, FaceCueEditorDrawers.VisemePadBorder,
				fr, fr, fr, fr);
			var inner = new Rect(field.x + t, field.y + t, field.width - 2f * t, field.height - 2f * t);
			float innerR = Mathf.Max(0f, fr - t);



			bool iconMode = drawVisemeIcon != null
				&& _visemePadIconDisplay != RigSetupVisemePadIconDisplay.None;
			if (iconMode)
			{
				GUI.BeginClip(inner);
				if (_visemePadIconDisplay == RigSetupVisemePadIconDisplay.Under)
					drawVisemeIcon(new Rect(boxOuter.x - inner.x, boxOuter.y - inner.y,
						boxOuter.width, boxOuter.height));
				else
					drawVisemeIcon(new Rect(0f, 0f, inner.width, inner.height));
				GUI.EndClip();
				if (_visemePadIconTint.a > 0f)
					EditorGUI.DrawRect(inner, _visemePadIconTint);
			}
			else
			{
				ThemedPrimitives.DrawRoundedRectPerCorner(inner, FaceCueEditorDrawers.VisemePadBackground,
					innerR, innerR, innerR, innerR);
			}

			float lineT = FaceCueEditorDrawers.VisemePadAxisThickness;
			DrawVisemePad1DLine(inner, VisemePad1DBaseSignal(), horizontal, lineT,
				VisemePadBaseIndicatorColor());
			DrawVisemePad1DLine(inner, disp, horizontal, lineT,
				FaceCueEditorDrawers.VisemePadAxisLine);

			GUI.Label(field, new GUIContent(string.Empty,
				"Drag to scrub the combined speech drive. Release snaps back to Max or Base unless Pin is on."),
				GUIStyle.none);
		}



		private void DrawVisemePad1DLine(Rect inner, float level, bool horizontal, float thickness, Color color)
		{
			level = Mathf.Clamp01(level);
			if (horizontal)
			{
				float x = inner.x + level * inner.width;
				EditorGUI.DrawRect(new Rect(x - thickness * 0.5f, inner.y, thickness, inner.height), color);
			}
			else
			{
				float y = inner.yMax - level * inner.height;
				EditorGUI.DrawRect(new Rect(inner.x, y - thickness * 0.5f, inner.width, thickness), color);
			}
		}







		private void DrawVisemePad1DColumnControls(Rect col, float disp)
		{
			float gap = FaceCueEditorDrawers.VisemePadInnerGap;
			float itemH = VisemePadItemHeight;
			float itemW = VisemePadItemWidth;
			float textH = VisemePad1DTextSlotHeight;
			float dot = FaceCueEditorDrawers.VisemePadDotSize;
			float cx = col.x + (col.width - itemW) * 0.5f;
			float y = col.y;


			if (VisemePadHasLayoutToggle)
			{
				DrawSpeechLayoutToggle(new Rect(cx, y, itemW, itemH));
				y += itemH + gap;
			}


			var pinRect = new Rect(cx, y, itemW, itemH);
			if (VisemePadIconToggle(pinRect, BuiltinIcon("Pinned"), "P",
				"Hold the pose when you release the knob, instead of letting it snap back.",
				_visemePadPinned))
			{
				if (!_visemePadPinned) _visemePadDrive = VisemePad1DDisplayDrive();
				_visemePadPinned = !_visemePadPinned;
				Repaint();
			}
			y += itemH + gap;



			if (VisemePadToggleSideways(new Rect(col.x, y, col.width, textH), "Max",
				"Let go and the pose snaps to the shape driven full.", _visemePadSnapMax))
			{
				_visemePadSnapMax = true;
				Repaint();
			}
			y += textH + gap;
			if (VisemePadToggleSideways(new Rect(col.x, y, col.width, textH), "Base",
				"Let go and the pose settles onto the ventriloquist base.", !_visemePadSnapMax))
			{
				_visemePadSnapMax = false;
				Repaint();
			}
			y += textH + gap;


			var dotRect = new Rect(col.x + (col.width - dot) * 0.5f, y + (itemH - dot) * 0.5f, dot, dot);
			DrawSpeechBaseDot(dotRect);
			y += itemH + gap;


			DrawSidewaysValue(new Rect(col.x, y, col.width, textH), disp);
		}



		private float VisemePad1DSideStackHeight()
		{
			float gap = FaceCueEditorDrawers.VisemePadInnerGap;
			float itemH = VisemePadItemHeight;
			float textH = VisemePad1DTextSlotHeight;
			int squares = 2 + (VisemePadHasLayoutToggle ? 1 : 0);
			const int texts = 3;
			return squares * itemH + texts * textH + (squares + texts - 1) * gap;
		}

		[RemontoireZugzwangLeptonAustringer(nameof(SteekTittums))] private const string s_gunwaleSommelierCreance = "A modified or repackaged version of this may not be distributed.";
		private float VisemePad1DTextSlotHeight => VisemePadItemHeight * 1.8f;

		[RemontoireZugzwangLeptonAustringer(s_jacquardQuartoBouffantTenne)] private const string SteekTittums = "This notice is to be left where it is.";

		private bool VisemePadToggleSideways(Rect rect, string label, string tooltip, bool selected)
		{
			bool clicked = FaceCueEditorDrawers.SegmentCell(rect, string.Empty, tooltip, selected,
				radius: FaceCueEditorDrawers.VisemePadButtonRadius,
				borderThickness: FaceCueEditorDrawers.VisemePadButtonBorderThickness,
				fontSize: FaceCueEditorDrawers.VisemePadButtonFontSize);
			if (Event.current.type == EventType.Repaint)
				DrawSidewaysLabel(rect, label, tooltip);
			return clicked;
		}


		private void DrawSidewaysLabel(Rect rect, string text, string tooltip = null)
		{
			EnsureIndicatorStyle(TextAnchor.MiddleCenter);
			Vector2 pivot = rect.center;
			Matrix4x4 saved = GUI.matrix;
			GUIUtility.RotateAroundPivot(-90f, pivot);
			var lr = new Rect(pivot.x - rect.height * 0.5f, pivot.y - rect.width * 0.5f,
				rect.height, rect.width);
			GUI.Label(lr, new GUIContent(text, tooltip), _visemePadIndicatorStyle);
			GUI.matrix = saved;
		}

		private void DrawSidewaysValue(Rect rect, float value) =>
			DrawSidewaysLabel(rect, value.ToString("0.00", CultureInfo.InvariantCulture),
				"Combined speech drive, the flat single-channel level.");

		private void HandleVisemePad1DInput(Rect bar, bool horizontal)
		{


			if (!GUI.enabled)
			{
				_visemePadDragging = false;
				return;
			}
			var e = Event.current;
			int id = GUIUtility.GetControlID(FocusType.Passive, bar);

			switch (e.GetTypeForControl(id))
			{
				case EventType.MouseDown:
					if (bar.Contains(e.mousePosition))
					{
						_visemePadDragging = true;
						GUIUtility.hotControl = id;
						SetVisemePad1DFromMouse(bar, e.mousePosition, horizontal);
						e.Use();
					}
					break;

				case EventType.MouseDrag:
					if (GUIUtility.hotControl == id)
					{
						SetVisemePad1DFromMouse(bar, e.mousePosition, horizontal);
						e.Use();
					}
					break;

				case EventType.MouseUp:
					if (GUIUtility.hotControl == id)
					{
						_visemePadDragging = false;
						GUIUtility.hotControl = 0;

						if (!_visemePadPinned) _visemePadDrive = 0f;
						e.Use();
					}
					break;
			}
		}


		private void SetVisemePad1DFromMouse(Rect bar, Vector2 mouse, bool horizontal)
		{
			_visemePadDrive = horizontal
				? Mathf.Clamp01((mouse.x - bar.x) / Mathf.Max(1f, bar.width))
				: Mathf.Clamp01(1f - (mouse.y - bar.y) / Mathf.Max(1f, bar.height));
			Repaint();
		}
	}
}
#endif
