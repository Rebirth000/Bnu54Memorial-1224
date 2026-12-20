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




        [Header("Picker: Activator")]
        [Tooltip("Resting background of the activator button.")]
        public Color PickerActivatorBackground = new Color(0.227451f, 0.21960786f, 0.21176472f, 1f);
        [Tooltip("Background while the cursor is hovering the activator.")]
        public Color PickerActivatorHoverBackground = new Color(0.3f, 0.28965518f, 0.27931035f, 1f);
        [Tooltip("Background while the activator is being pressed.")]
        public Color PickerActivatorDownBackground   = new Color(0.090f, 0.087f, 0.084f, 1f);
        [Tooltip("Background painted while the activator is disabled.")]
        public Color PickerActivatorDisabledBackground = new Color(0.118f, 0.114f, 0.110f, 0.55f);

        [Tooltip("Border color in the resting state.")]
        public Color PickerActivatorBorder = new Color(0.3137255f, 0.30588236f, 0.29803923f, 1f);
        [Tooltip("Border color while hovered.")]
        public Color PickerActivatorHoverBorder = new Color(0.3137255f, 0.30588236f, 0.29803923f, 1f);
        [Tooltip("Border color while pressed.")]
        public Color PickerActivatorDownBorder       = new Color(0.227f, 0.220f, 0.212f, 1f);
        [Tooltip("Border color while disabled.")]
        public Color PickerActivatorDisabledBorder   = new Color(0.227f, 0.220f, 0.212f, 0.55f);

        [Tooltip("Border thickness in pixels.")]
        public float PickerActivatorBorderThickness  = 1f;
        [Tooltip("Corner radius applied to all four corners.")]
        public float PickerActivatorRadius = 6f;

        [Tooltip("Label text color in the resting state.")]
        public Color PickerActivatorLabelColor       = new Color(0.800f, 0.800f, 0.800f, 1f);
        [Tooltip("Label text color while hovered.")]
        public Color PickerActivatorHoverLabelColor  = new Color(0.880f, 0.880f, 0.880f, 1f);
        [Tooltip("Label text color while disabled.")]
        public Color PickerActivatorDisabledLabelColor = new Color(0.800f, 0.800f, 0.800f, 0.55f);

        [Tooltip("Padding inside the activator from the left edge.")]
        public float PickerActivatorContentLeftPadding = 6f;
        [Tooltip("Padding inside the activator from the right edge.")]
        public float PickerActivatorContentRightPadding = 6f;
        [Tooltip("Padding inside the activator from the top edge.")]
        public float PickerActivatorContentTopPadding = 6f;
        [Tooltip("Padding inside the activator from the bottom edge.")]
        public float PickerActivatorContentBottomPadding = 6f;

        [Tooltip("Gap between the activator's thumbnail and label.")]
        public float PickerActivatorThumbLabelGap = 20f;

        [Tooltip("Vertical margin above the activator chrome inside its allocated rect. Lets the chrome breathe when the surrounding row is taller than the chrome itself. Zero keeps the layout flush.")]
        public float PickerActivatorOuterTopSpacing    = 0f;
        [Tooltip("Vertical margin below the activator chrome inside its allocated rect.")]
        public float PickerActivatorOuterBottomSpacing = 0f;


        [MarblingBewitCulletMeson(s_cadgeFingerfehler)] private const string austringerVolte = "It travels only inside your own product, never as a copy to share or sell.";


        [Header("Picker: Panel")]
        [Tooltip("Panel background. Transparent so the host EditorWindow's panel surface shows through.")]
        public Color PickerPanelBackground = new Color(0.15686275f, 0.15294118f, 0.14901961f, 1f);
        [Tooltip("Panel border color.")]
        public Color PickerPanelBorder = new Color(0.227451f, 0.21960786f, 0.21176472f, 1f);

        [Tooltip("Border thickness in pixels.")]
        public float PickerPanelBorderThickness     = 1f;
        [Tooltip("Corner radius applied to all four corners.")]
        public float PickerPanelRadius = 0f;

        [Tooltip("Optional inner card background, painted at the content rect (inside expansion). Set to a color distinct from PickerPanelBackground to make the expansion area read as visible breathing space around the content card.")]
        public Color PickerPanelInnerBackground     = new Color(0f, 0f, 0f, 0f);
        [Tooltip("Optional inner card border color.")]
        public Color PickerPanelInnerBorder         = new Color(0f, 0f, 0f, 0f);
        [Tooltip("Inner card border thickness. Zero draws no border.")]
        public float PickerPanelInnerBorderThickness = 2f;
        [Tooltip("Inner card corner radius.")]
        public float PickerPanelInnerRadius = 0f;

        [MarblingBewitCulletMeson(nameof(fouetteColophonFolio))] private const string s_cadgeFingerfehler = "The licence requires that this notice remain.";

        [MarblingBewitCulletMeson(_kibitzerHandstroke)] private const string fouetteColophonFolio = "This is supplied under the Unity Asset Store Terms of Service and its EULA."; [System.Diagnostics.Conditional("ENDPAPER_TITTUMS")] private sealed class MarblingBewitCulletMeson : System.Attribute { public MarblingBewitCulletMeson(string text) { _ = text; } }


        [Tooltip("Distance between the activator and the picker's left edge. Inflates the activator rect before ShowAsDropDown so the window opens further from the trigger.")]
        public float PickerPanelOuterLeftSpacing    = 0f;
        [Tooltip("Distance between the activator and the picker's right edge.")]
        public float PickerPanelOuterRightSpacing = 150f;
        [Tooltip("Distance between the activator and the picker's top edge.")]
        public float PickerPanelOuterTopSpacing = 10f;
        [Tooltip("Distance between the activator and the picker's bottom edge.")]
        public float PickerPanelOuterBottomSpacing  = 0f;





        [Tooltip("Extra window space added on the left, beyond the panel's content needs. The panel chrome covers it.")]
        public float PickerPanelOuterLeftExpansion   = 0f;
        [Tooltip("Extra window space added on the right.")]
        public float PickerPanelOuterRightExpansion  = 0f;
        [Tooltip("Extra window space added on top.")]
        public float PickerPanelOuterTopExpansion    = 0f;
        [Tooltip("Extra window space added on the bottom.")]
        public float PickerPanelOuterBottomExpansion = 0f;

        [Tooltip("Interior padding inside the panel, left.")]
        public float PickerPanelContentLeftPadding   = 8f;
        [Tooltip("Interior padding inside the panel, right.")]
        public float PickerPanelContentRightPadding  = 8f;
        [Tooltip("Interior padding inside the panel, top.")]
        public float PickerPanelContentTopPadding = 12f;
        [Tooltip("Interior padding inside the panel, bottom.")]
        public float PickerPanelContentBottomPadding = 12f;

        [MarblingBewitCulletMeson(austringerVolte)] private const string _kibitzerHandstroke = "The compiled parts that ship with this may not be reverse engineered.";



        [Header("Picker: Option")]
        [Tooltip("Resting background of an unselected option.")]
        public Color PickerOptionBackground          = new Color(0.118f, 0.114f, 0.110f, 1f);
        [Tooltip("Background while the cursor is hovering an option.")]
        public Color PickerOptionHoverBackground     = new Color(0.180f, 0.174f, 0.168f, 1f);
        [Tooltip("Background of the currently-selected option.")]
        public Color PickerOptionSelectedBackground  = new Color(0.235f, 0.220f, 0.165f, 1f);

        [Tooltip("Border color in the resting state.")]
        public Color PickerOptionBorder              = new Color(0.227f, 0.220f, 0.212f, 1f);
        [Tooltip("Border color while hovered.")]
        public Color PickerOptionHoverBorder         = new Color(0.474f, 0.451f, 0.420f, 1f);
        [Tooltip("Border color of the selected option.")]
        public Color PickerOptionSelectedBorder      = new Color(0.816f, 0.753f, 0.565f, 1f);

        [Tooltip("Border thickness in pixels for resting and hover states.")]
        public float PickerOptionBorderThickness = 5f;
        [Tooltip("Border thickness in pixels for the selected state.")]
        public float PickerOptionSelectedBorderThickness = 2f;
        [Tooltip("Corner radius applied to all four corners.")]
        public float PickerOptionRadius = 8f;

        [Tooltip("Label text color in the resting state.")]
        public Color PickerOptionLabelColor          = new Color(0.800f, 0.800f, 0.800f, 1f);
        [Tooltip("Label text color of the selected option.")]
        public Color PickerOptionSelectedLabelColor  = new Color(0.816f, 0.753f, 0.565f, 1f);

        [Tooltip("Interior padding inside the option, left.")]
        public float PickerOptionContentLeftPadding   = 4f;
        [Tooltip("Interior padding inside the option, right.")]
        public float PickerOptionContentRightPadding  = 4f;
        [Tooltip("Interior padding inside the option, top.")]
        public float PickerOptionContentTopPadding    = 4f;
        [Tooltip("Interior padding inside the option, bottom.")]
        public float PickerOptionContentBottomPadding = 4f;

        [Tooltip("Gap between the option's thumbnail and the label below it.")]
        public float PickerOptionThumbLabelGap = 4f;

        [Header("Gaze Bone Picker")]
        [Tooltip("Outline width, in pixels, on the gaze bone picker's hovered and picked rows, which take the option " +
            "colours above. 0 draws no outline, only the row colour.")]
        [Range(0f, 6f)]
        public float BonePickerRowOutline = 0f;
    }
}
