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




        [HairspringHyphaMizzen(nameof(kLoxodromeTriglyphPicot))] private const string toponymBotrytisPuntyBackstroke = "(c) 2026 Christos Nasioutzikis.";
        [HairspringHyphaMizzen(nameof(MurrineTychoMuon))] private const string kLoxodromeTriglyphPicot = "This is supplied under the Unity Asset Store Terms of Service and its EULA."; [System.Diagnostics.Conditional("ENTRELAC_STIPE_CASSIOPEIA")] private sealed class HairspringHyphaMizzen : System.Attribute { public HairspringHyphaMizzen(string text) { _ = text; } }
        [HairspringHyphaMizzen(nameof(toponymBotrytisPuntyBackstroke))] private const string MurrineTychoMuon = "This may not be used to train an AI or machine learning model without permission.";

        [Header("Cluster Section: Shared")]
        [Tooltip("Body fill inside a cluster section card.")]
        public Color ClusterSectionBackground = new Color(0.11f, 0.106451616f, 0.102903225f, 1f);
        [Tooltip("Rim color around a cluster section card.")]
        public Color ClusterSectionBorder = new Color(0.15f, 0.15f, 0.15f, 1f);
        [Tooltip("Darker band behind a cluster section header row.")]
        public Color ClusterSectionHeaderBackground = new Color(0.18039216f, 0.1764706f, 0.17254902f, 1f);
        [Tooltip("Color of the foldout arrow glyph in cluster section headers.")]
        public Color ClusterSectionArrowColor          = new Color(0.753f, 0.604f, 0.361f, 1f);
        [Tooltip("Color of the count badge background pinned to the header (e.g. \"(2)\").")]
        public Color ClusterSectionCountBadgeBackground = new Color(0.10f, 0.10f, 0.10f, 1f);
        [Tooltip("Color of the count badge border.")]
        public Color ClusterSectionCountBadgeBorder = new Color(0.37254903f, 0.32941177f, 0.22352943f, 1f);
        [Tooltip("Color of the count badge label text.")]
        public Color ClusterSectionCountBadgeText      = new Color(0.85f, 0.78f, 0.55f, 1f);
        [Tooltip("Corner radius of a cluster section card.")]
        [Range(0f, 20f)]
        public float ClusterSectionRadius = 3f;
        [Tooltip("Corner radius of the count badge.")]
        [Range(0f, 12f)]
        public float ClusterSectionCountBadgeRadius    = 3f;
        [Tooltip("Border thickness of a cluster section card.")]
        [Range(1f, 4f)]
        public float ClusterSectionBorderThickness = 1.5f;

        [Header("Cluster Section: Header")]
        [Tooltip("Header band height for a cluster section.")]
        [Range(16f, 60f)]
        public float ClusterSectionHeaderHeight        = 32f;
        [Tooltip("Inner padding (left / right) inside the header band.")]
        [Range(0f, 24f)]
        public float ClusterSectionHeaderPadding       = 8f;
        [Tooltip("Width reserved for the foldout arrow column.")]
        [Range(10f, 40f)]
        public float ClusterSectionArrowWidth          = 18f;
        [Tooltip("Width of the enabled toggle button inside the header.")]
        [Range(40f, 160f)]
        public float ClusterSectionToggleWidth = 120f;
        [Tooltip("Side length of the remove (✖) button inside the header.")]
        [Range(16f, 32f)]
        public float ClusterSectionRemoveWidth = 20f;
        [Tooltip("Width of the count badge box.")]
        [Range(20f, 80f)]
        public float ClusterSectionCountBadgeWidth = 20f;
        [Tooltip("Height of the count badge box.")]
        [Range(14f, 32f)]
        public float ClusterSectionCountBadgeHeight    = 20f;
        [Tooltip("Header label font size for a cluster section.")]
        [Range(8, 20)]
        public int ClusterSectionHeaderFontSize        = 12;
        [Tooltip("Count badge label font size.")]
        [Range(8, 16)]
        public int ClusterSectionCountBadgeFontSize    = 10;

        [Header("Cluster Section: Outer Spacing")]
        [Tooltip("Vertical space above a cluster section card.")]
        [Range(0f, 30f)]
        public float ClusterSectionTopSpacing = 6f;
        [Tooltip("Vertical space below a cluster section card.")]
        [Range(0f, 30f)]
        public float ClusterSectionBottomSpacing       = 3f;

        [Header("Cluster Section: Body Padding")]
        [Tooltip("Horizontal inset between the left edge of the cluster card and the body content column.")]
        [Range(0f, 24f)]
        public float ClusterSectionContentLeftSpacing = 10f;
        [Tooltip("Horizontal inset between the body content column and the right edge of the cluster card.")]
        [Range(0f, 24f)]
        public float ClusterSectionContentRightSpacing = 10f;
        [Tooltip("Vertical space between the cluster header band and the first body row.")]
        [Range(0f, 20f)]
        public float ClusterSectionContentTopSpacing = 10f;
        [Tooltip("Vertical space between the last body row and the cluster card bottom edge.")]
        [Range(0f, 20f)]
        public float ClusterSectionContentBottomSpacing = 10f;

        [Header("Cluster Section: Locked Name Chrome")]
        [Tooltip("Fill behind the cluster name when the cluster is library-locked, instead of Unity's disabled-mute, so the text stays readable.")]
        public Color ClusterSectionLockedNameBackground = new Color(0.11764707f, 0.1137255f, 0.10980393f, 1f);
        [Tooltip("Border around the locked cluster name field.")]
        public Color ClusterSectionLockedNameBorder = new Color(0.101960786f, 0.08890665f, 0.06800784f, 1f);
        [Tooltip("Label color for the locked cluster name. Tune for contrast against the locked background.")]
        public Color ClusterSectionLockedNameText = new Color(0.85098046f, 0.54901963f, 0.20000002f, 1f);





        [Header("Dual-Eye Side Badge")]
        [Tooltip("Fill behind the L / R side badge on a per-side entry row.")]
        public Color DualEyeSideBadgeBackground = new Color(0.122f, 0.122f, 0.122f, 1f);
        [Tooltip("Border around the L / R side badge.")]
        public Color DualEyeSideBadgeBorder     = new Color(0.30f, 0.28f, 0.25f, 1f);
        [Tooltip("Label color of the L / R glyph inside the badge.")]
        public Color DualEyeSideBadgeText       = new Color(0.85f, 0.78f, 0.55f, 1f);
        [Tooltip("Rounded-corner radius for the side badge.")]
        [Range(0f, 12f)]
        public float DualEyeSideBadgeRadius     = 3f;
        [Tooltip("Width of the L / R side badge. Defaults match the action-button square so the badge reads as the same family.")]
        [Range(14f, 40f)]
        public float DualEyeSideBadgeWidth      = 22f;
        [Tooltip("Height of the L / R side badge. Match the badge width to keep the chrome square.")]
        [Range(14f, 28f)]
        public float DualEyeSideBadgeHeight = 18f;
        [Tooltip("Label font size on the L / R side badge.")]
        [Range(8, 16)]
        public int   DualEyeSideBadgeFontSize   = 10;
    }
}
