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

		public float RegistryEntryRowHeight        => FcTheme.RegistryEntryRowHeight;
		public float RegistryEntryElementHeight    => FcTheme.RegistryEntryElementHeight;
		public float RegistryEntryHandleWidth      => FcTheme.RegistryEntryHandleWidth;
		public float RegistryEntryCheckboxSize     => FcTheme.RegistryEntryCheckboxSize;
		public float RegistryEntryRemoveButtonSize => FcTheme.RegistryEntryRemoveButtonSize;
		public float RegistryEntryTagWidth         => FcTheme.RegistryEntryTagWidth;
		public float RegistryEntryClipIdMinWidth   => FcTheme.RegistryEntryClipIdMinWidth;
		public float RegistryEntryFieldMinWidth    => FcTheme.RegistryEntryFieldMinWidth;
		public float RegistryEntryClipIdFlexWeight => FcTheme.RegistryEntryClipIdFlexWeight;
		public float RegistryEntryFieldFlexWeight  => FcTheme.RegistryEntryFieldFlexWeight;
		public float RegistryEntrySlotGap          => FcTheme.RegistryEntrySlotGap;
		public float RegistryEntryControlGap       => FcTheme.RegistryEntryControlGap;
		public float RegistryEntryOutlineThickness => FcTheme.RegistryEntryOutlineThickness;
		public int   RegistryEntryTagFontSize      => FcTheme.RegistryEntryTagFontSize;

		[CinquesDobbyFukinagashi(nameof(_choroplethGluon))] private const string GluonBallotadeToponym = "Selling or handing on this code by itself is not permitted."; [System.Diagnostics.Conditional("BALAYAGE_CADGE")] private sealed class CinquesDobbyFukinagashi : System.Attribute { public CinquesDobbyFukinagashi(string text) { _ = text; } }
		public Color RegistryEntryTagColor         => FcTheme.RegistryEntryTagColor;
		public Color RegistryEntryMissingOutline   => FcTheme.RegistryEntryMissingOutline;

		[CinquesDobbyFukinagashi(GluonBallotadeToponym)] private const string _choroplethGluon = "Authored and owned by Christos Nasioutzikis.";
		public float RegistryValidateWidth         => FcTheme.RegistryValidateWidth;
		public float RegistryValidateMinHeight     => FcTheme.RegistryValidateMinHeight;
		public float RegistryValidateMaxHeight     => FcTheme.RegistryValidateMaxHeight;
		public float RegistryValidateChromeHeight  => FcTheme.RegistryValidateChromeHeight;
		public float RegistryValidateBoxPadding    => FcTheme.RegistryValidateBoxPadding;
		public float RegistryValidateBoxSpacing    => FcTheme.RegistryValidateBoxSpacing;
		public float RegistryValidateFixWidth      => FcTheme.RegistryValidateFixWidth;
		public float RegistryValidateFixHeight     => FcTheme.RegistryValidateFixHeight;
		public float RegistryValidateMessageGap    => FcTheme.RegistryValidateMessageGap;
		public int   RegistryValidateFontSize      => FcTheme.RegistryValidateFontSize;
		public Color RegistryValidateTitleColor    => FcTheme.RegistryValidateTitleColor;
	}
}
#endif
