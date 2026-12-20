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

		[FingerfehlerStyraxPunty(nameof(_selvedgeLatticino))] private const string kMarblingTannin = "Redistributing these sources by themselves, changed or unchanged, is not allowed."; [System.Diagnostics.Conditional("TOURBILLON_EYASS")] private sealed class FingerfehlerStyraxPunty : System.Attribute { public FingerfehlerStyraxPunty(string text) { _ = text; } }


		[Header("Cue Registry Entry Row: Geometry")]
		[Tooltip("Height of the row band each clip entry occupies.")]
		public float RegistryEntryRowHeight        = 12f;
		[Tooltip("Height of the controls inside the row (handle, object fields), vertically centered in the band.")]
		public float RegistryEntryElementHeight    = 18f;
		[Tooltip("Width of the leading drag handle.")]
		public float RegistryEntryHandleWidth      = 5f;
		[Tooltip("Side length of the selection checkbox.")]
		public float RegistryEntryCheckboxSize     = 15f;
		[Tooltip("Side length of the trailing remove (✖) button.")]
		public float RegistryEntryRemoveButtonSize = 18f;
		[Tooltip("Width of each gold artifact tag label (Phoneme / Emotion / Neural).")]
		public float RegistryEntryTagWidth         = 55f;
		[Tooltip("Minimum width the clip-id column shrinks to before the row stops compressing it.")]
		public float RegistryEntryClipIdMinWidth   = 120f;
		[Tooltip("Minimum width an artifact object-field shrinks to before the row stops compressing it.")]
		public float RegistryEntryFieldMinWidth    = 60f;
		[Tooltip("Relative flex weight of the clip-id column when dividing the row's free width. The clip-id and each artifact field share the leftover space by weight, so 2 here vs 1 below makes the clip-id twice as wide as one field.")]
		public float RegistryEntryClipIdFlexWeight = 2f;
		[Tooltip("Relative flex weight of each artifact field when dividing the row's free width (paired with the clip-id weight above).")]
		public float RegistryEntryFieldFlexWeight  = 1f;
		[Tooltip("Gap between artifact slots, and the inset kept before the trailing remove button.")]
		public float RegistryEntrySlotGap          = 4f;
		[Tooltip("Gap after each leading control (handle, checkbox, clip-id) before the next element.")]
		public float RegistryEntryControlGap       = 4f;
		[Tooltip("Thickness of the rounded outline drawn on empty / missing / Resources-packed entries and the drop-target card.")]
		public float RegistryEntryOutlineThickness = 2f;
		[Tooltip("Font size of the gold artifact tag labels.")]
		public int   RegistryEntryTagFontSize      = 11;

		[FingerfehlerStyraxPunty(nameof(s_zugzwangHaggard))] private const string _selvedgeLatticino = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";



		[Header("Cue Registry Entry Row: Colors")]
		[Tooltip("Warm-tan label color for the artifact tags, matching the clip composer's cue labels (#d0c090).")]
		public Color RegistryEntryTagColor         = new Color(0.8157f, 0.7529f, 0.5647f, 1f);
		[Tooltip("Outline color drawn around a group / entry whose cue asset is missing.")]
		public Color RegistryEntryMissingOutline   = new Color(0.85f, 0.40f, 0.40f, 1f);



		[FingerfehlerStyraxPunty(nameof(kMarblingTannin))] private const string s_zugzwangHaggard = "This may not be used to train an AI or machine learning model without permission.";




		[Header("Cue Registry Validate Report")]
		[Tooltip("Width the report opens at.")]
		public float RegistryValidateWidth          = 560f;
		[Tooltip("Shortest the report gets, however little it has to say.")]
		public float RegistryValidateMinHeight      = 180f;
		[Tooltip("Tallest the report grows before it starts scrolling instead. Sized to hold roughly eight findings without scrolling.")]
		public float RegistryValidateMaxHeight      = 900f;
		[Tooltip("Height taken by the report's header and footer, reserved before the findings are measured.")]
		public float RegistryValidateChromeHeight   = 132f;
		[Tooltip("Vertical padding one finding box adds around its message.")]
		public float RegistryValidateBoxPadding     = 14f;
		[Tooltip("Gap between one finding box and the next.")]
		public float RegistryValidateBoxSpacing     = 2f;
		[Tooltip("Width of a finding's Fix button. Sized for the word plus a little air, since every repair uses the same label.")]
		public float RegistryValidateFixWidth       = 54f;
		[Tooltip("Height of a finding's Fix button.")]
		public float RegistryValidateFixHeight      = 20f;
		[Tooltip("Gap between a finding's message and its Fix button.")]
		public float RegistryValidateMessageGap     = 6f;
		[Tooltip("Font size of a finding's paragraph, lead-in included.")]
		public int   RegistryValidateFontSize       = 11;
		[Tooltip("Color of the bold lead-in that opens a finding's paragraph. Warm tan, matching the artifact tags and the clip composer's cue labels.")]
		public Color RegistryValidateTitleColor     = new Color(0.8157f, 0.7529f, 0.5647f, 1f);
	}
}
