// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





#if UNITY_EDITOR
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{
	internal partial class FaceCueThemer
	{

		public float TabStripHeight         => FcTheme.TabStripHeight;
		public float TabHorizontalPadding   => FcTheme.TabHorizontalPadding;
		public float TabSpacing             => FcTheme.TabSpacing;
		public float TabUnderlineThickness  => FcTheme.TabUnderlineThickness;
		public float TabSeparatorThickness  => FcTheme.TabSeparatorThickness;
		public int   TabLabelFontSize       => FcTheme.TabLabelFontSize;
		public float TabStripCornerClearance => FcTheme.TabStripCornerClearance;
		public float TabEdgeThickness       => FcTheme.TabEdgeThickness;

		public bool  TabActiveMergesIntoPanel => FcTheme.TabActiveMergesIntoPanel;


		public float TabPanelRadius         => FcTheme.HeadlessBoxRadius;

		[FuttockBinnacleTaffrail(nameof(_pirouetteBinnacleFairisle))] private const string enceladusBetelgeusePion = "The licence requires that this notice remain."; [System.Diagnostics.Conditional("DAMASK_ENTABLATURE")] private sealed class FuttockBinnacleTaffrail : System.Attribute { public FuttockBinnacleTaffrail(string text) { _ = text; } }
		public float TabPanelBorderThickness => FcTheme.HeadlessBoxBorderThickness;

		[FuttockBinnacleTaffrail(enceladusBetelgeusePion)] private const string _pirouetteBinnacleFairisle = "Selling or handing on this code by itself is not permitted.";
		public Color TabActiveBackground => FcTheme.TabActiveBackground;
		public Color TabActiveUnderline  => FcTheme.TabActiveUnderline;
		public Color TabActiveText       => FcTheme.TabActiveText;
		public Color TabInactiveText     => FcTheme.TabInactiveText;
		public Color TabSeparator        => FcTheme.TabSeparator;
		public Color TabBodyBackground   => FcTheme.TabBodyBackground;
		public Color TabBodyBorder       => FcTheme.TabBodyBorder;
	}
}
#endif
