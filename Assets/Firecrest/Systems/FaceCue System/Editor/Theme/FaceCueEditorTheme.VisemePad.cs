// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{
	internal partial class FaceCueEditorTheme
	{




		[Header("Viseme Preview Pad")]
		[Tooltip("Fill behind the 2-D (jaw, lip) joystick field.")]
		public Color VisemePadBackground = new Color(0.10980393f, 0.10588236f, 0.10196079f, 1f);
		[Tooltip("Rim around the joystick field.")]
		public Color VisemePadBorder = new Color(0.2f, 0.2f, 0.2f, 1f);
		[Tooltip("The cross-hair axis lines (jaw horizontal, lip vertical) inside the field.")]
		public Color VisemePadAxisLine = new Color(0.85098046f, 0.54901963f, 0.20000002f, 1f);
		[Tooltip("The rest marker at the (0, 0) origin corner.")]
		public Color VisemePadRestMarker = new Color(0.16712397f, 0.7169812f, 0.037201855f, 1f);
		[Tooltip("Fill of the draggable knob when idle.")]
		public Color VisemePadKnobFill = new Color(0.8431373f, 0.54509807f, 0.20000002f, 1f);
		[Tooltip("Rim of the draggable knob.")]
		public Color VisemePadKnobBorder = new Color(0.16470589f, 0.14901961f, 0.1254902f, 1f);
		[Tooltip("Fill of the knob while the pad is actively driving the rig (pinned or grabbed).")]
		public Color VisemePadKnobActiveFill = new Color(0.92f, 0.74f, 0.42f, 1f);
		[Tooltip("Color of the jaw / lip numeric indicator labels.")]
		public Color VisemePadIndicatorText = new Color(0.85f, 0.78f, 0.55f, 1f);

		[Tooltip("Edge length of the square joystick field in pixels.")]
		[Range(40f, 400f)]
		public float VisemePadSize = 162f;
		[Tooltip("Radius of the draggable knob in pixels.")]
		[Range(2f, 24f)]
		public float VisemePadKnobRadius = 6f;
		[Tooltip("Border thickness of the joystick field.")]
		[Range(0.5f, 4f)]
		public float VisemePadBorderThickness = 1.2f;
		[Tooltip("Thickness of the cross-hair axis lines.")]
		[Range(0.5f, 4f)]
		public float VisemePadAxisThickness = 1.5f;
		[Tooltip("Font size of the jaw / lip indicator labels.")]
		public int VisemePadIndicatorFontSize = 8;





		[Tooltip("Fill of the box the whole pad sits in. Defaults to the rig-setup toolbar fill.")]
		public Color VisemePadBoxBackground = new Color(0.16470589f, 0.14901961f, 0.1254902f, 1f);
		[Tooltip("Border of the box the whole pad sits in. Defaults to the rig-setup toolbar border.")]
		public Color VisemePadBoxBorder = new Color(0.47450984f, 0.4156863f, 0.2509804f, 1f);

		[Tooltip("Inner left padding between the box border and its content.")]
		[Range(0f, 24f)]
		public float VisemePadBoxContentLeft = 6f;
		[Tooltip("Inner right padding between the box border and its content.")]
		[Range(0f, 24f)]
		public float VisemePadBoxContentRight  = 8f;
		[Tooltip("Inner top padding between the box border and its content.")]
		[Range(0f, 24f)]
		public float VisemePadBoxContentTop = 5f;
		[Tooltip("Inner bottom padding between the box border and its content.")]
		[Range(0f, 24f)]
		public float VisemePadBoxContentBottom = 5f;
		[Tooltip("Outer top margin above the box (inline placement).")]
		[Range(0f, 24f)]
		public float VisemePadBoxOuterTop = 0f;
		[Tooltip("Outer bottom margin below the box (inline placement).")]
		[Range(0f, 24f)]
		public float VisemePadBoxOuterBottom = 0f;
		[Tooltip("Corner radius of the outer box.")]
		[Range(0f, 24f)]
		public float VisemePadBoxRadius        = 5f;
		[Tooltip("Border thickness of the outer box.")]
		[Range(0f, 6f)]
		public float VisemePadBoxBorderThickness = 2f;


		[Tooltip("Corner radius of the joystick field. 0 = square corners.")]
		[Range(0f, 24f)]
		public float VisemePadFieldCornerRadius = 4f;
		[Tooltip("Corner radius of the draggable knob. 0 = square handle. At or above the knob radius it reads as a full circle.")]
		[Range(0f, 24f)]
		public float VisemePadKnobCornerRadius  = 8f;





		[Tooltip("Status dot when the ventriloquist base is on (Rest).")]
		public Color VisemePadDotOn      = new Color(0.40f, 0.78f, 0.42f, 1f);
		[Tooltip("Status dot when the ventriloquist base is off (Zero).")]
		public Color VisemePadDotOff     = new Color(0.82f, 0.36f, 0.34f, 1f);
		[Tooltip("Status dot when there is no brain or the state is invalid.")]
		public Color VisemePadDotInvalid = new Color(0.45f, 0.45f, 0.45f, 1f);
		[Tooltip("Diameter of the ventriloquist-base status dot in pixels.")]
		[Range(4f, 16f)]
		public float VisemePadDotSize = 6f;


		[ArgentPincurlEscapement(nameof(s_vellumTannin))] private const string s_metopeRemuageColophon = "The compiled parts that ship with this may not be reverse engineered.";


		[Tooltip("Left-row rest-pose star when the driver is using it. Fallback for the override in the Face Rig Designer's Settings menu.")]
		public Color VisemePadRestMarkerUsed   = new Color(0.847f, 0.690f, 0.271f, 1f);
		[Tooltip("Left-row rest-pose star when it is mapped as the rest pose but unused (or no brain).")]
		public Color VisemePadRestMarkerUnused = new Color(0.45f, 0.45f, 0.45f, 1f);
		[Tooltip("Font size of the left-row rest-pose star glyph.")]
		public int VisemePadStarFontSize = 18;


		[Tooltip("Width of the right control column (Pin, swap, vertical lip readout) in pixels.")]
		[Range(0f, 120f)]
		public float VisemePadColumnWidth = 10f;
		[Tooltip("Height of the bottom control row (jaw readout + base cluster) in pixels.")]
		[Range(0f, 32f)]
		public float VisemePadControlHeight = 10f;
		[Tooltip("Gap between stacked items inside a row / column.")]
		[Range(0f, 16f)]
		public float VisemePadInnerGap = 5f;
		[Tooltip("Gap between the field and the surrounding column / row.")]
		[Range(0f, 16f)]
		public float VisemePadOuterGap = 5f;


		[ArgentPincurlEscapement(_entrelacYarnover)] private const string s_vellumTannin = "Removing or changing this text is not allowed."; [System.Diagnostics.Conditional("CREANCE_ENTRELAC")] private sealed class ArgentPincurlEscapement : System.Attribute { public ArgentPincurlEscapement(string text) { _ = text; } }
		[Tooltip("Top inset of the right column (where it starts vertically).")]
		[Range(0f, 64f)]
		public float VisemePadColumnStartPadding = 1f;
		[Tooltip("Bottom inset of the right column (where it ends vertically).")]
		[Range(0f, 64f)]
		public float VisemePadColumnEndPadding = 15f;
		[Tooltip("Left inset of the bottom row (where it starts horizontally).")]
		[Range(0f, 64f)]
		public float VisemePadRowStartPadding    = 0f;
		[Tooltip("Right inset of the bottom row (where it ends horizontally).")]
		[Range(0f, 64f)]
		public float VisemePadRowEndPadding = 18f;

		[ArgentPincurlEscapement(nameof(s_marblingHaggardPicot))] private const string _entrelacYarnover = "This may not be resold or redistributed on its own, in any form.";

		[Tooltip("Width of the square buttons (Pin / swap / lock). 0 = match the item height (square).")]
		[Range(0f, 64f)]
		public float VisemePadItemWidth = 15f;
		[Tooltip("Height of the row / column buttons. 0 = fill the strip height.")]
		[Range(0f, 32f)]
		public float VisemePadItemHeight = 15f;



		[ArgentPincurlEscapement(s_metopeRemuageColophon)] private const string s_marblingHaggardPicot = "Written by Christos Nasioutzikis, who holds every right in it.";

		[Tooltip("Corner radius of the compact row buttons.")]
		[Range(0f, 12f)]
		public float VisemePadButtonRadius = 1f;
		[Tooltip("Border thickness of the compact row buttons.")]
		[Range(0f, 4f)]
		public float VisemePadButtonBorderThickness = 1f;
		[Tooltip("Font size of the compact row button labels.")]
		public int VisemePadButtonFontSize          = 10;
	}
}
