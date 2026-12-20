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
using Firecrest.Systems.FaceCue.Solve;

namespace Firecrest.Systems.FaceCue
{














	internal partial class RigSetupControl
	{
		[NonSerialized] private SpeechDrivePreviewHelper _visemePad;




		[SerializeField] private bool _visemePadShown;
		[SerializeField] private bool _visemePadPinned;



		[SerializeField] private bool _visemePadSnapMax = true;

		[SerializeField] private float _visemePadJaw;
		[SerializeField] private float _visemePadLip;

		[NonSerialized] private bool _visemePadDragging;
		[NonSerialized] private GUIStyle _visemePadIndicatorStyle;
		[NonSerialized] private GUIStyle _restMarkerStyle;
		[NonSerialized] private GUIStyle _visemePadTitleStyle;




		[NonSerialized] internal RigSetupVisemePadPlacement _visemePadPlacementMode;

		[NonSerialized] private bool _visemePadBothShowsSide;




		[NonSerialized] internal RigSetupVisemePadIconDisplay _visemePadIconDisplay;
		[NonSerialized] private Color _visemePadIconTint;



		private bool VisemePadEffectiveInline =>
			_visemePadPlacementMode == RigSetupVisemePadPlacement.Side
			|| (_visemePadPlacementMode == RigSetupVisemePadPlacement.Both && _visemePadBothShowsSide);


		private bool VisemePadHasLayoutToggle =>
			_visemePadPlacementMode == RigSetupVisemePadPlacement.Both;



		private bool VisemePadVisible => VisemePadEffectiveInline || _visemePadShown;




		private bool VisemePadAppliesToSelection()
		{
			var lib = _speechState?.library as SpeechVisemeLibrary;
			if (lib == null || string.IsNullOrEmpty(_speechState.selectedEntry)) return true;
			return !(lib.TryGetBasePoseExempt(_speechState.selectedEntry, out bool exempt) && exempt);
		}



		internal enum SpeechBaseUsage { NoBrain, Unused, Used }

		[LunulaLatticinoHaggard(_architraveBewitBaryon)] private const string s_caprioleCringle = "This notice must stay with the code.";


		private SpeechBaseUsage GetBasePoseUsage()
		{
			var speech = _brain != null ? _brain.Speech : null;
			if (speech == null) return SpeechBaseUsage.NoBrain;
			return speech.UsesBasePose ? SpeechBaseUsage.Used : SpeechBaseUsage.Unused;
		}



		private SpeechBaseUsage GetIdleFloorUsage()
		{
			var speech = _brain != null ? _brain.Speech : null;
			if (speech == null) return SpeechBaseUsage.NoBrain;
			return speech.UseIdleFloor ? SpeechBaseUsage.Used : SpeechBaseUsage.Unused;
		}





		private Vector2 VisemePadSelectedBases()
		{
			var lib = _speechState?.library as SpeechVisemeLibrary;
			if (lib != null && !string.IsNullOrEmpty(_speechState.selectedEntry)
				&& lib.TryGetComponentBases(_speechState.selectedEntry,
					out float jawBase, out float lipBase, out _))
				return new Vector2(jawBase, lipBase);
			return Vector2.zero;
		}




		private Vector2 VisemePadBaseSignal() => VisemePadSelectedBases();



		private Vector2 VisemePadParkSignal() =>
			_visemePadSnapMax ? Vector2.one : VisemePadBaseSignal();




		private bool VisemePadChannelDrivingFull =>
			ReferenceEquals(RigWriteCoordinator.Current, this)
			&& RigDriveMode != RigSetupRigDriveMode.Off
			&& _speechState != null
			&& ReferenceEquals(ActiveChannelState, _speechState)
			&& _speechSubModeIndex != SpeechSubModeAmplitudeIndex
			&& !string.IsNullOrEmpty(_speechState.selectedEntry);



		private Vector2 VisemePadDisplayDrive()
		{
			if (_visemePadDragging || _visemePadPinned)
				return new Vector2(_visemePadJaw, _visemePadLip);
			return VisemePadParkSignal();
		}



		private Vector2 VisemePadDriveSignal() =>
			(_visemePadDragging || _visemePadPinned)
				? new Vector2(_visemePadJaw, _visemePadLip)
				: VisemePadParkSignal();





		internal float VisemePadLiveDriveGain(string componentName)
		{



			if (RigDriveMode == RigSetupRigDriveMode.Mirror) return 1f;
			if (!VisemePadVisible || !VisemePadAppliesToSelection()) return 1f;
			if (_speechState == null || !ReferenceEquals(ActiveChannelState, _speechState)) return 1f;
			if (_speechSubModeIndex == SpeechSubModeAmplitudeIndex) return 1f;

			if (VisemePadIsFlat) return Mathf.Clamp01(VisemePad1DDriveSignal());




			Vector2 drive = VisemePadDriveSignal();
			var gains = SpeechComponentGainCalculator.Compute(drive.x, drive.y, 1f,
				0f, 0f, 0f, useBase: false);
			return gains.For(RigMap.ComponentFromName(componentName));
		}






		private bool IsVisemePadDriving =>
			_brain != null
			&& VisemePadVisible
			&& ReferenceEquals(ActiveChannelState, _speechState)
			&& _speechSubModeIndex != SpeechSubModeAmplitudeIndex
			&& _speechState != null
			&& !string.IsNullOrEmpty(_speechState.selectedEntry)
			&& (_visemePadDragging || _visemePadPinned
				|| RigDriveMode == RigSetupRigDriveMode.Off);


		private void DeactivateVisemePadDrive()
		{
			_visemePad?.Deactivate();
		}


		private Color RestPoseUsedColor() =>
			_restPoseUsedTint.a > 0f
				? _restPoseUsedTint
				: FaceCueEditorDrawers.VisemePadRestMarkerUsed;




		private void DrawSpeechRestMarker(ChannelState channelState, string entryName, Rect labelRect)
		{
			var lib = channelState?.library as SpeechVisemeLibrary;
			if (lib == null || string.IsNullOrEmpty(lib.BaseRecipe)) return;
			if (!string.Equals(entryName, lib.BaseRecipe, StringComparison.Ordinal)) return;

			bool used = GetIdleFloorUsage() == SpeechBaseUsage.Used;
			Color color = used ? RestPoseUsedColor() : FaceCueEditorDrawers.VisemePadRestMarkerUnused;
			string tip = used
				? "'" + entryName + "' is the rest pose. The driver holds it during silence (idle floor on)."
				: "'" + entryName + "' is the rest pose. The driver lets silence relax to zero (idle floor off).";

			if (_restMarkerStyle == null)
				_restMarkerStyle = new GUIStyle(EditorStyles.label) { alignment = TextAnchor.MiddleRight };
			_restMarkerStyle.fontSize = FaceCueEditorDrawers.VisemePadStarFontSize;
			Color saved = _restMarkerStyle.normal.textColor;
			_restMarkerStyle.normal.textColor = color;
			GUI.Label(labelRect, new GUIContent("★", tip), _restMarkerStyle);
			_restMarkerStyle.normal.textColor = saved;
		}



		private static readonly Color SpeechClosureMarkerColor = new Color(0.30f, 0.58f, 0.95f, 1f);





		private void DrawSpeechClosureMarker(ChannelState channelState, string entryName, Rect labelRect)
		{
			var lib = channelState?.library as SpeechVisemeLibrary;
			if (lib == null || string.IsNullOrEmpty(lib.ClosureRecipe)) return;
			if (!string.Equals(entryName, lib.ClosureRecipe, StringComparison.Ordinal)) return;

			string tip = "'" + entryName + "' is the closing pose. The lip-heavy closing sounds, " +
				"/p/, /b/ and /m/, pull the mouth toward it.";

			if (_restMarkerStyle == null)
				_restMarkerStyle = new GUIStyle(EditorStyles.label) { alignment = TextAnchor.MiddleRight };
			_restMarkerStyle.fontSize = FaceCueEditorDrawers.VisemePadStarFontSize;
			Color saved = _restMarkerStyle.normal.textColor;
			_restMarkerStyle.normal.textColor = SpeechClosureMarkerColor;
			GUI.Label(labelRect, new GUIContent("●", tip), _restMarkerStyle);
			_restMarkerStyle.normal.textColor = saved;
		}


		[LunulaLatticinoHaggard(nameof(HachurePuntyJacquardCoiffure))] private const string _architraveBewitBaryon = "Copyright 2026 Christos Nasioutzikis. All rights reserved."; [System.Diagnostics.Conditional("PICOT_GULES")] private sealed class LunulaLatticinoHaggard : Attribute { public LunulaLatticinoHaggard(string text) { _ = text; } }




		private float VisemePadBodyWidth =>
			(VisemePadIsFlat && VisemePadEffectiveInline
				? VisemePad1DSideBarWidth
				: FaceCueEditorDrawers.VisemePadSize)
			+ FaceCueEditorDrawers.VisemePadOuterGap
			+ FaceCueEditorDrawers.VisemePadColumnWidth;



		private float VisemePadBodyHeight =>
			VisemePadIsFlat && VisemePadEffectiveInline
				? VisemePad1DSideStackHeight()
				: FaceCueEditorDrawers.VisemePadSize
					+ FaceCueEditorDrawers.VisemePadOuterGap
					+ FaceCueEditorDrawers.VisemePadControlHeight;




		internal Vector2 VisemePadOuterSize()
		{
			float w = VisemePadBodyWidth
				+ FaceCueEditorDrawers.VisemePadBoxContentLeft
				+ FaceCueEditorDrawers.VisemePadBoxContentRight;
			float h = FaceCueEditorDrawers.VisemePadBoxOuterTop
				+ FaceCueEditorDrawers.VisemePadBoxContentTop
				+ VisemePadBodyHeight
				+ FaceCueEditorDrawers.VisemePadBoxContentBottom
				+ 2f * FaceCueEditorDrawers.VisemePadBoxBorderThickness
				+ FaceCueEditorDrawers.VisemePadBoxOuterBottom;
			return new Vector2(w, h);
		}




		private float VisemePadBodyHeightForOuter(float outerHeight)
		{
			float chrome = FaceCueEditorDrawers.VisemePadBoxOuterTop
				+ FaceCueEditorDrawers.VisemePadBoxContentTop
				+ FaceCueEditorDrawers.VisemePadBoxContentBottom
				+ 2f * FaceCueEditorDrawers.VisemePadBoxBorderThickness
				+ FaceCueEditorDrawers.VisemePadBoxOuterBottom;
			return Mathf.Max(8f, outerHeight - chrome);
		}




		private Rect VisemePadSwapRectForRegion(Rect region)
		{
			float colW   = FaceCueEditorDrawers.VisemePadColumnWidth;
			float colStart = FaceCueEditorDrawers.VisemePadColumnStartPadding;
			float itemW  = VisemePadItemWidth;
			float itemH  = VisemePadItemHeight;
			float colX   = region.xMax - FaceCueEditorDrawers.VisemePadBoxContentRight - colW;
			float bodyTop = region.y
				+ FaceCueEditorDrawers.VisemePadBoxOuterTop
				+ FaceCueEditorDrawers.VisemePadBoxContentTop
				+ FaceCueEditorDrawers.VisemePadBoxBorderThickness
				+ colStart;

			return new Rect(colX + (colW - itemW) * 0.5f, bodyTop, itemW, itemH);
		}



		private Rect VisemePadLayoutRectForRegion(Rect region, bool belowSwap)
		{
			var slot0 = VisemePadSwapRectForRegion(region);
			if (!belowSwap) return slot0;
			return new Rect(slot0.x, slot0.yMax + FaceCueEditorDrawers.VisemePadInnerGap,
				slot0.width, slot0.height);
		}


		private float VisemePadItemHeight =>
			FaceCueEditorDrawers.VisemePadItemHeight > 0f
				? FaceCueEditorDrawers.VisemePadItemHeight
				: FaceCueEditorDrawers.VisemePadControlHeight;
		private float VisemePadItemWidth =>
			FaceCueEditorDrawers.VisemePadItemWidth > 0f
				? FaceCueEditorDrawers.VisemePadItemWidth
				: VisemePadItemHeight;







		private void DrawSpeechVisemePadTitleBox(float padWidth)
		{
			if (_visemePadTitleStyle == null)
				_visemePadTitleStyle = new GUIStyle(EditorStyles.boldLabel)
				{
					alignment = TextAnchor.MiddleCenter,
					wordWrap = false,
				};
			_visemePadTitleStyle.normal.textColor = FaceCueEditorDrawers.HeaderText;

			float h = ChannelRightTierToggleHeight;
			float bt = FaceCueEditorDrawers.VisemePadBoxBorderThickness;
			const float pad = 2f;
			float bodyH = Mathf.Max(8f, h - 2f * pad - 2f * bt);
			Rect rect = GUILayoutUtility.GetRect(padWidth, h,
				GUILayout.Width(padWidth), GUILayout.Height(h));
			FaceCueEditorDrawers.HeadlessBox(rect, bodyH,
				body => GUI.Label(body, VisemePadIsFlat ? "Speech Pose" : "Spatial Decomposition", _visemePadTitleStyle),
				overrideBackground: FaceCueEditorDrawers.VisemePadBoxBackground,
				overrideBorder: FaceCueEditorDrawers.VisemePadBoxBorder,
				overrideContentX: 4f, overrideContentTop: pad, overrideContentBottom: pad,
				overrideOuterSpacing: 0f, overrideBottomSpacing: 0f,
				overrideRadius: FaceCueEditorDrawers.VisemePadBoxRadius,
				overrideBorderThickness: bt);
		}




		private void DrawSpeechIconSwapOverlay(Rect iconRect)
		{
			if (VisemePadIconToggle(VisemePadSwapRectForRegion(iconRect),
				FaceCueEditorDrawers.LoadEditorIcon("axis"), "Ax",
				"Show the drive pad.", false))
			{
				_visemePadShown = true;
				Repaint();
			}


			if (VisemePadHasLayoutToggle)
				DrawSpeechLayoutToggle(VisemePadLayoutRectForRegion(iconRect, belowSwap: true));
		}



		private void DrawSpeechLayoutToggle(Rect rect)
		{
			bool inSide = _visemePadBothShowsSide;
			var icon = FaceCueEditorDrawers.LoadEditorIcon(inSide ? "layout_swap" : "layout_side");
			string tip = inSide
				? "Move the pad back into the icon region (swap layout)."
				: "Move the pad to its own column beside the icon (side layout).";
			if (VisemePadIconToggle(rect, icon, inSide ? "Sw" : "Sd", tip, false))
			{
				if (_visemePadBothShowsSide)
				{

					_visemePadBothShowsSide = false;
					_visemePadShown = false;
				}
				else
				{

					_visemePadBothShowsSide = true;
					_visemePadShown = false;
				}
				Repaint();
			}
		}









		private void DrawVisemePadBox(Rect outer, float bodyHeight, bool withSwap, bool withLayoutToggle,
			Action<Rect> drawVisemeIcon = null)
		{
			FaceCueEditorDrawers.HeadlessBox(outer, bodyHeight, body =>
			{


				body.width -= FaceCueEditorDrawers.VisemePadBoxContentRight
					- FaceCueEditorDrawers.VisemePadBoxContentLeft;

				float outerGap = FaceCueEditorDrawers.VisemePadOuterGap;
				float colW  = FaceCueEditorDrawers.VisemePadColumnWidth;
				float rowH  = FaceCueEditorDrawers.VisemePadControlHeight;





				float fieldW = Mathf.Max(8f, body.width - outerGap - colW);
				float fieldH = Mathf.Max(8f, body.height - outerGap - rowH);

				var field = new Rect(body.x, body.y, fieldW, fieldH);

				float colStart = FaceCueEditorDrawers.VisemePadColumnStartPadding;
				float colEnd   = FaceCueEditorDrawers.VisemePadColumnEndPadding;
				var column = new Rect(body.xMax - colW, body.y + colStart, colW,
					Mathf.Max(rowH, body.height - colStart - colEnd));

				float rowStart = FaceCueEditorDrawers.VisemePadRowStartPadding;
				float rowEnd   = FaceCueEditorDrawers.VisemePadRowEndPadding;
				var bottom = new Rect(body.x + rowStart, body.yMax - rowH,
					Mathf.Max(8f, body.width - rowStart - rowEnd), rowH);

				if (VisemePadIsFlat)
				{
					DrawVisemePad1DBody(body, field, bottom, outer, drawVisemeIcon, VisemePad1DDisplayDrive());
				}
				else
				{
					Vector2 disp = VisemePadDisplayDrive();
					HandleVisemePadInput(field);
					if (Event.current.type == EventType.Repaint)
						DrawVisemePadField(field, disp, outer, drawVisemeIcon);
					DrawVisemePadBottomRow(bottom, disp);
					DrawVisemePadColumn(column, disp, withSwap, withLayoutToggle);
				}



				if (withSwap && VisemePadIconToggle(VisemePadSwapRectForRegion(outer),
					FaceCueEditorDrawers.LoadEditorIcon("sketch_guide"), "Gui",
					"Show the viseme icon.", false))
				{
					_visemePadShown = false;
					_visemePad?.Deactivate();
					Repaint();
				}



				if (withLayoutToggle)
					DrawSpeechLayoutToggle(VisemePadLayoutRectForRegion(outer, belowSwap: withSwap));
			},
			overrideBackground: FaceCueEditorDrawers.VisemePadBoxBackground,
			overrideBorder:     FaceCueEditorDrawers.VisemePadBoxBorder,
			overrideContentX:      FaceCueEditorDrawers.VisemePadBoxContentLeft,
			overrideContentTop:    FaceCueEditorDrawers.VisemePadBoxContentTop,
			overrideContentBottom: FaceCueEditorDrawers.VisemePadBoxContentBottom,
			overrideOuterSpacing:  FaceCueEditorDrawers.VisemePadBoxOuterTop,
			overrideBottomSpacing: FaceCueEditorDrawers.VisemePadBoxOuterBottom,
			overrideRadius:        FaceCueEditorDrawers.VisemePadBoxRadius,
			overrideBorderThickness: FaceCueEditorDrawers.VisemePadBoxBorderThickness);
		}




		private bool VisemePadToggle(Rect rect, string label, string tooltip, bool selected,
			bool roundLeft = true, bool roundRight = true)
			=> FaceCueEditorDrawers.SegmentCell(rect, label, tooltip, selected, roundLeft, roundRight,
				radius: FaceCueEditorDrawers.VisemePadButtonRadius,
				borderThickness: FaceCueEditorDrawers.VisemePadButtonBorderThickness,
				fontSize: FaceCueEditorDrawers.VisemePadButtonFontSize);




		private bool VisemePadIconToggle(Rect rect, Texture2D icon, string fallbackGlyph,
			string tooltip, bool selected)
		{
			bool clicked = FaceCueEditorDrawers.SegmentCell(rect,
				icon != null ? string.Empty : fallbackGlyph, tooltip, selected,
				radius: FaceCueEditorDrawers.VisemePadButtonRadius,
				borderThickness: FaceCueEditorDrawers.VisemePadButtonBorderThickness,
				fontSize: FaceCueEditorDrawers.VisemePadButtonFontSize);
			if (icon != null && Event.current.type == EventType.Repaint)
				FaceCueEditorDrawers.DrawEditorIcon(rect, icon,
					FaceCueEditorDrawers.VisemePadIndicatorText, inset: 2f);
			return clicked;
		}


		private static Texture2D BuiltinIcon(string name) =>
			EditorGUIUtility.IconContent(name)?.image as Texture2D;



		private void DrawVisemePadColumn(Rect column, Vector2 disp, bool withSwap, bool withLayoutToggle)
		{
			float gap   = FaceCueEditorDrawers.VisemePadInnerGap;
			float itemH = VisemePadItemHeight;





			int buttonRows = (withSwap ? 1 : 0) + (withLayoutToggle ? 1 : 0);
			float lipTop = column.y + buttonRows * (itemH + gap);
			float lipLen = Mathf.Max(itemH, column.yMax - lipTop);
			var lipRect = new Rect(column.x, column.yMax - lipLen, column.width, lipLen);
			DrawSpeechReadoutVertical(lipRect, "Lip", disp.y,
				"Lip articulation (vertical axis). Drives the lip component.");
		}



		private void DrawVisemePadBottomRow(Rect row, Vector2 disp)
		{
			float gap = FaceCueEditorDrawers.VisemePadInnerGap;
			const float jawW = 56f;
			var jawRect = new Rect(row.x, row.y, jawW, row.height);
			DrawSpeechReadout(jawRect, "Jaw", disp.x,
				"Jaw opening (horizontal axis). Drives the jaw and tongue components.");
			DrawVisemePadBaseCluster(row, jawRect.xMax + gap);
		}




		private void DrawVisemePadBaseCluster(Rect row, float startX)
		{
			float dot = FaceCueEditorDrawers.VisemePadDotSize;
			float gap = FaceCueEditorDrawers.VisemePadInnerGap;
			float itemW = VisemePadItemWidth;
			float itemH = VisemePadItemHeight;
			float itemY = row.y + (row.height - itemH) * 0.5f;



			var dotRect = new Rect(startX, row.y + (row.height - dot) * 0.5f, dot, dot);
			DrawSpeechBaseDot(dotRect);




			var pinRect = new Rect(row.xMax - itemW, itemY, itemW, itemH);
			if (VisemePadIconToggle(pinRect, BuiltinIcon("Pinned"), "P",
				"Hold the pose when you release the knob, instead of letting it snap back.",
				_visemePadPinned))
			{
				if (!_visemePadPinned)
				{
					if (VisemePadIsFlat)
					{
						_visemePadDrive = VisemePad1DDisplayDrive();
					}
					else
					{
						Vector2 cur = VisemePadDisplayDrive();
						_visemePadJaw = cur.x;
						_visemePadLip = cur.y;
					}
				}
				_visemePadPinned = !_visemePadPinned;
				Repaint();
			}



			float toggleX = dotRect.xMax + gap;
			float toggleW = Mathf.Max(20f, (pinRect.x - gap - toggleX) * 0.5f);
			var maxRect = new Rect(toggleX, itemY, toggleW, itemH);
			var baseRect = new Rect(maxRect.xMax, itemY, toggleW, itemH);
			if (VisemePadToggle(maxRect, "Max",
				"Let go and the pose snaps to the shape driven full.", _visemePadSnapMax,
				roundLeft: true, roundRight: false))
			{
				_visemePadSnapMax = true;
				Repaint();
			}
			if (VisemePadToggle(baseRect, "Base",
				"Let go and the pose settles onto the ventriloquist base.", !_visemePadSnapMax,
				roundLeft: false, roundRight: true))
			{
				_visemePadSnapMax = false;
				Repaint();
			}
		}



		private Color VisemePadBaseIndicatorColor() =>
			GetBasePoseUsage() switch
			{
				SpeechBaseUsage.Used   => FaceCueEditorDrawers.VisemePadDotOn,
				SpeechBaseUsage.Unused => FaceCueEditorDrawers.VisemePadDotOff,
				_                      => FaceCueEditorDrawers.VisemePadDotInvalid,
			};

		private void DrawSpeechBaseDot(Rect dotRect)
		{
			if (Event.current.type != EventType.Repaint) return;
			float r = dotRect.width * 0.5f;
			ThemedPrimitives.DrawRoundedRectPerCorner(dotRect, VisemePadBaseIndicatorColor(), r, r, r, r);
			if (dotRect.Contains(Event.current.mousePosition))
				RequestBasePoseTooltip(dotRect);
		}



		private static readonly (SpeechBasePoseFeature feature, string label)[] BasePoseFeatureRows =
		{
			(SpeechBasePoseFeature.MinimumSpokenPose,        "Minimum Spoken Pose"),
			(SpeechBasePoseFeature.IntraSpeechResidual,      "Intra-Speech Residual"),
			(SpeechBasePoseFeature.SustainSpoken,            "Sustain Spoken"),
			(SpeechBasePoseFeature.Standby,                  "Standby"),
			(SpeechBasePoseFeature.Prepare,                  "Prepare"),
			(SpeechBasePoseFeature.ConstrictionSettle, "Constriction Settle"),
		};

		private const float BasePoseTooltipSwatchWidth = 10f;




		private void RequestBasePoseTooltip(Rect dotRect)
		{
			var speech = _brain != null ? _brain.Speech : null;
			Color dotColor = VisemePadBaseIndicatorColor();

			var header = new System.Collections.Generic.List<FaceCueRichTooltipChip>(2)
			{
				FaceCueRichTooltipChip.Swatched("Base Pose", BasePoseTooltipSwatchWidth,
					sw => RigSetupDotPainter.Draw(BasePoseSwatchSquare(sw), dotColor)),
			};

			var rows = new System.Collections.Generic.List<FaceCueRichTooltipRow>(BasePoseFeatureRows.Length);
			if (speech == null)
			{
				header.Add(FaceCueRichTooltipChip.Neutral("No Speech Driver"));
				rows.Add(FaceCueRichTooltipRow.Stretched("Brain",
					FaceCueRichTooltipChip.Neutral("Assign one to see what reads the base pose")));
			}
			else
			{
				SpeechBasePoseFeature on = speech.BasePoseFeaturesOn;
				SpeechBasePoseFeature used = speech.BasePoseFeaturesInUse;

				int usedCount = 0;
				foreach (var (feature, _) in BasePoseFeatureRows)
					if ((used & feature) != 0) usedCount++;

				header.Add(FaceCueRichTooltipChip.Neutral(usedCount == 0
					? "Not In Use"
					: "In Use By " + usedCount + (usedCount == 1 ? " Feature" : " Features")));

				foreach (var (feature, label) in BasePoseFeatureRows)
				{
					FaceCueRichTooltipChip chip;
					if ((used & feature) != 0)
						chip = new FaceCueRichTooltipChip("Uses The Base Pose",
							FaceCueEditorDrawers.VisemePadDotOn, FaceCueRichTooltipChipState.Active);
					else if ((on & feature) != 0)
						chip = FaceCueRichTooltipChip.Neutral("On, Aimed Elsewhere");
					else
						chip = FaceCueRichTooltipChip.Disabled("Off", FaceCueEditorDrawers.VisemePadDotOff);
					rows.Add(FaceCueRichTooltipRow.Stretched(label, chip));
				}
			}

			float labelWidth = Mathf.Min(_windowRect.width * 0.45f,
				FaceCueRichTooltip.MeasureRowLabelWidth("Constriction Settle"));
			Rect host = new Rect(0f, 0f, _windowRect.width, _windowRect.height);
			FaceCueEditorDrawers.RequestDeferredTooltip(dotRect,
				anchor => FaceCueRichTooltip.DrawContained(anchor, host, header, rows, false, rows,
					showFooter: false, rowLabelWidth: labelWidth, minimumBoxWidth: 0f));
		}


		private static Rect BasePoseSwatchSquare(Rect slot)
		{
			float side = Mathf.Min(slot.width, slot.height);
			return new Rect(slot.center.x - side * 0.5f, slot.center.y - side * 0.5f, side, side);
		}

		private void DrawSpeechReadout(Rect rect, string axis, float value, string tooltip)
		{
			EnsureIndicatorStyle(TextAnchor.MiddleLeft);
			GUI.Label(rect, new GUIContent(axis + " " + value.ToString("0.00", CultureInfo.InvariantCulture), tooltip),
				_visemePadIndicatorStyle);
		}





		private void DrawSpeechReadoutVertical(Rect rect, string axis, float value, string tooltip)
		{
			EnsureIndicatorStyle(TextAnchor.MiddleLeft);
			var content = new GUIContent(axis + " " + value.ToString("0.00", CultureInfo.InvariantCulture), tooltip);
			Vector2 pivot = rect.center;
			Matrix4x4 saved = GUI.matrix;
			GUIUtility.RotateAroundPivot(-90f, pivot);

			var lr = new Rect(pivot.x - rect.height * 0.5f, pivot.y - rect.width * 0.5f,
				rect.height, rect.width);
			GUI.Label(lr, content, _visemePadIndicatorStyle);
			GUI.matrix = saved;
		}

		private void EnsureIndicatorStyle(TextAnchor alignment)
		{
			if (_visemePadIndicatorStyle == null)
				_visemePadIndicatorStyle = new GUIStyle(EditorStyles.miniLabel);
			_visemePadIndicatorStyle.fontSize = FaceCueEditorDrawers.VisemePadIndicatorFontSize;
			_visemePadIndicatorStyle.normal.textColor = FaceCueEditorDrawers.VisemePadIndicatorText;
			_visemePadIndicatorStyle.alignment = alignment;
		}



		[LunulaLatticinoHaggard(s_purlArchitrave)] private const string HachurePuntyJacquardCoiffure = "This may not be used to train an AI or machine learning model without permission.";

		private void HandleVisemePadInput(Rect field)
		{


			if (!GUI.enabled)
			{
				_visemePadDragging = false;
				return;
			}
			var e = Event.current;
			int id = GUIUtility.GetControlID(FocusType.Passive, field);

			switch (e.GetTypeForControl(id))
			{
				case EventType.MouseDown:
					if (field.Contains(e.mousePosition))
					{
						_visemePadDragging = true;
						GUIUtility.hotControl = id;
						SetVisemePadFromMouse(field, e.mousePosition);
						e.Use();
					}
					break;

				case EventType.MouseDrag:
					if (GUIUtility.hotControl == id)
					{
						SetVisemePadFromMouse(field, e.mousePosition);
						e.Use();
					}
					break;

				case EventType.MouseUp:
					if (GUIUtility.hotControl == id)
					{
						_visemePadDragging = false;
						GUIUtility.hotControl = 0;

						if (!_visemePadPinned)
						{
							_visemePadJaw = 0f;
							_visemePadLip = 0f;
						}
						e.Use();
					}
					break;
			}
		}


		private void SetVisemePadFromMouse(Rect field, Vector2 mouse)
		{
			float r = FaceCueEditorDrawers.VisemePadKnobRadius;
			_visemePadJaw = Mathf.Clamp01((mouse.x - field.x - r) / Mathf.Max(1f, field.width - 2f * r));
			_visemePadLip = Mathf.Clamp01(1f - (mouse.y - field.y - r) / Mathf.Max(1f, field.height - 2f * r));
			Repaint();
		}

		private void DrawVisemePadField(Rect field, Vector2 disp, Rect boxOuter, Action<Rect> drawVisemeIcon)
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

			float r = FaceCueEditorDrawers.VisemePadKnobRadius;

			float kx = field.x + r + disp.x * Mathf.Max(1f, field.width - 2f * r);
			float ky = field.y + r + (1f - disp.y) * Mathf.Max(1f, field.height - 2f * r);

			float axisT = FaceCueEditorDrawers.VisemePadAxisThickness;
			Color axisC = FaceCueEditorDrawers.VisemePadAxisLine;
			EditorGUI.DrawRect(new Rect(inner.x, ky - axisT * 0.5f, inner.width, axisT), axisC);
			EditorGUI.DrawRect(new Rect(kx - axisT * 0.5f, inner.y, axisT, inner.height), axisC);



			Vector2 baseSignal = VisemePadBaseSignal();
			float baseCx = field.x + r + baseSignal.x * Mathf.Max(1f, field.width - 2f * r);
			float baseCy = field.y + r + (1f - baseSignal.y) * Mathf.Max(1f, field.height - 2f * r);
			DrawSpeechKnobShape(baseCx, baseCy, r, VisemePadBaseIndicatorColor());


			bool driving = _visemePad != null && _visemePad.IsActive;
			Color knobFill = driving
				? FaceCueEditorDrawers.VisemePadKnobActiveFill
				: FaceCueEditorDrawers.VisemePadKnobFill;
			DrawSpeechKnobShape(kx, ky, r, knobFill);



			GUI.Label(field, new GUIContent(string.Empty,
				"Drag to scrub the drive: jaw opening on the horizontal axis, lip articulation on the vertical. Release snaps back to Max or Base unless Pin is on."),
				GUIStyle.none);
		}



		private void DrawSpeechKnobShape(float cx, float cy, float radius, Color fill)
		{
			float kcr = Mathf.Min(FaceCueEditorDrawers.VisemePadKnobCornerRadius, radius);
			var rect = new Rect(cx - radius, cy - radius, radius * 2f, radius * 2f);
			ThemedPrimitives.DrawRoundedRectPerCorner(rect, FaceCueEditorDrawers.VisemePadKnobBorder,
				kcr, kcr, kcr, kcr);
			var rin = new Rect(rect.x + 1f, rect.y + 1f, rect.width - 2f, rect.height - 2f);
			float kir = Mathf.Max(0f, kcr - 1f);
			ThemedPrimitives.DrawRoundedRectPerCorner(rin, fill, kir, kir, kir, kir);
		}








		private void UpdateVisemePadDrive()
		{
			bool intent = IsVisemePadDriving;
			if (intent && TryEnsureRigWriteSlot())
			{
				if (_visemePad == null)
				{
					_visemePad = new SpeechDrivePreviewHelper();
					_visemePad.Ticked += Repaint;
				}

				var library = _speechState.library as SpeechVisemeLibrary;
				var raw = (_speechState.model as RigMapModel)?.RawView;




				if (_visemePad.IsActive && _visemePad.IsCombined != VisemePadIsFlat)
					_visemePad.Deactivate();

				if (VisemePadIsFlat)
				{
					float drive = VisemePad1DDriveSignal();
					if (!_visemePad.IsActive)
						_visemePad.TryActivateCombined(_brain, raw, library,
							_speechState.selectedEntry, drive, useBase: false);
					else
					{
						_visemePad.SetActiveRecipe(_speechState.selectedEntry);
						_visemePad.SetDriveCombined(drive, useBase: false);
					}
				}
				else
				{
					Vector2 drive = VisemePadDriveSignal();
					if (!_visemePad.IsActive)
					{
						_visemePad.TryActivate(_brain, raw, library,
							_speechState.selectedEntry, drive.x, drive.y, useBase: false);
					}
					else
					{
						_visemePad.SetActiveRecipe(_speechState.selectedEntry);
						_visemePad.SetDrive(drive.x, drive.y, useBase: false);
					}
				}


				ApplyRoundingOverlay(_visemePad);
				EnsureVisemePadMapFresh(raw);
			}
			else
			{
				_visemePad?.Deactivate();
			}
		}

		[LunulaLatticinoHaggard(s_caprioleCringle)] private const string s_purlArchitrave = "The binaries alongside this code are not to be disassembled.";



		private const int VisemePadFreshCheckInterval = 8;
		[NonSerialized] private string _visemePadResolvedJson;
		[NonSerialized] private int _visemePadFreshTick;

		private void EnsureVisemePadMapFresh(RigMapRaw raw)
		{
			if (_visemePad == null || !_visemePad.IsActive) return;
			if ((_visemePadFreshTick++ % VisemePadFreshCheckInterval) != 0) return;

			string json = raw != null ? FaceCueJsonCodec.ToJson(raw, prettyPrint: false) : null;
			if (string.Equals(json, _visemePadResolvedJson, StringComparison.Ordinal)) return;

			_visemePadResolvedJson = json;
			_visemePad.Refresh(raw);
		}
	}
}
#endif
