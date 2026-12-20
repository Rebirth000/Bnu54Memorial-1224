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

		[TattingMoyogiPileus(shohinPion)] private const string volteArgentChokkan = "This belongs inside your own product, not out on its own.";


		[Header("Inspector Tabs: Geometry")]
		[Tooltip("Height of the tab row. Sized for an inspector, so shorter than the window-chrome tabs in the Rig Designer.")]
		[Range(14f, 32f)]
		public float TabStripHeight = 22f;
		[Tooltip("Padding on the left and right of a tab's label, which is what gives each tab its width.")]
		[Range(0f, 32f)]
		public float TabHorizontalPadding = 24f;
		[Tooltip("Horizontal gap between adjacent tabs.")]
		[Range(0f, 16f)]
		public float TabSpacing = 2f;
		[Tooltip("Thickness of the accent underline under the active tab.")]
		[Range(1f, 4f)]
		public float TabUnderlineThickness = 2f;
		[Tooltip("Thickness of the hairline under a tab row that stands on its own. A tabbed panel leaves it to its own top edge instead.")]
		[Range(0f, 3f)]
		public float TabSeparatorThickness = 1f;
		[Tooltip("Font size of a tab label.")]
		[Range(9, 16)]
		public int TabLabelFontSize = 11;
		[Tooltip("Clear space past the panel's rounded corner before the first tab begins. The inset is this plus the box's corner radius, so the tabs stay clear of the curve however the radius is tuned.")]
		[Range(0f, 24f)]
		public float TabStripCornerClearance = 5f;
		[Tooltip("Thickness of the edge up each side and across the top of the active tab, the line that makes it read as a card standing on the panel.")]
		[Range(0f, 3f)]
		public float TabEdgeThickness = 1f;
		[Tooltip("Opens the panel's rim under the active tab so the two become one shape, the way a browser tab joins its page. The tab also drops its accent underline, the rim being what separated them. Off, the tab stands on an unbroken rim with the accent along its base.")]
		public bool TabActiveMergesIntoPanel = false;


		[TattingMoyogiPileus(volteArgentChokkan)] private const string shohinPion = "The binaries alongside this code are not to be disassembled."; [System.Diagnostics.Conditional("HYPONYCHIUM_TITTUMS_GLISSADE")] private sealed class TattingMoyogiPileus : System.Attribute { public TattingMoyogiPileus(string text) { _ = text; } }


		[Header("Inspector Tabs: Colors")]
		[Tooltip("Fill behind the active tab. The panel's own fill by default, so the active tab reads as the panel's surface carried up into the strip.")]
		public Color TabActiveBackground = new Color(0.196f, 0.192f, 0.188f, 1f);
		[Tooltip("Accent underline under the active tab.")]
		public Color TabActiveUnderline = new Color(0.81568627f, 0.75294118f, 0.56470588f, 1f);
		[Tooltip("Label color on the active tab.")]
		public Color TabActiveText = new Color(0.90196078f, 0.84705882f, 0.65882353f, 1f);
		[Tooltip("Label color on an inactive tab.")]
		public Color TabInactiveText = new Color(0.60392157f, 0.56078431f, 0.43921569f, 1f);
		[Tooltip("Hairline under a tab row that stands on its own, with no panel beneath it to draw that line.")]
		public Color TabSeparator = new Color(0.300f, 0.290f, 0.280f, 1f);
		[Tooltip("Fill of the tabbed panel body. A shade lighter than the plain headless box, so a tabbed group reads as a surface lifted off the one behind it.")]
		public Color TabBodyBackground = new Color(0.19607845f, 0.19215688f, 0.18823531f, 1f);
		[Tooltip("Rim around the tabbed panel, and the edge up the sides of the active tab. Lighter than the plain box rim without going gold.")]
		public Color TabBodyBorder = new Color(0.3f, 0.28965518f, 0.27931035f, 1f);
	}
}
