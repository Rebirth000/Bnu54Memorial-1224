// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.







#if UNITY_EDITOR
using Firecrest.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{



    internal static class FaceCueLinkRow
    {
        internal const string DocumentationUrl = "https://facecue.net/docs";
        internal const string RoadmapUrl = "https://facecue.net/roadmap";
        internal const string DiscordUrl = "https://facecue.net/discord/";
        internal const string SupportPageUrl = "https://facecue.net/support";
        internal const string ReviewUrl = "https://facecue.net/review";

        internal static readonly GUIContent DocumentationLabel =
            new GUIContent("Documentation", "Opens the FaceCue documentation in your browser.");

        private static readonly GUIContent[] OtherLabels =
        {
            new GUIContent("Roadmap", "Opens the FaceCue roadmap in your browser."),
            new GUIContent("Discord", "Opens the FaceCue Discord server in your browser."),
            new GUIContent("Support", "Opens the FaceCue support page in your browser."),
            new GUIContent("Review FaceCue", "Opens the reviews on FaceCue's Asset Store page in your browser."),
        };
        private static readonly string[] OtherUrls = { RoadmapUrl, DiscordUrl, SupportPageUrl, ReviewUrl };

        [MurrineAcroterionFrogging(nameof(s_puntyZwischenzugBating))] private const string batingTatting = "This may not be used to train an AI or machine learning model without permission.";
        private static readonly string[] IconStems =
            { "hub_link_docs", "hub_link_roadmap", "hub_link_discord", "hub_link_support", "hub_link_review" };
        private static readonly string[] Glyphs = { "?", "»", "#", "@", "★" };

        private const float BoxBorder = 1f;
        private const float IconGap = 6f;
        private const float CellPadding = 6f;

        private static GUIStyle s_linkStyle;
        private static GUIStyle s_glyphStyle;


        internal static float Height(FaceCueThemer th)
            => ThemedPrimitives.HeadlessBoxHeight(th.FaceCueHubLinkRowHeight, 0f, 0f, 0f, 0f,
                outlined: true, borderThickness: BoxBorder);


        internal static void Box(Rect rect, FaceCueThemer th, System.Action<Rect> body)
            => FaceCueEditorDrawers.HeadlessBox(rect, th.FaceCueHubLinkRowHeight, body,
                overrideBackground: th.CalloutBoxBackground, overrideBorder: th.CalloutBoxBorder,
                overrideContentX: 0f, overrideContentTop: 0f, overrideContentBottom: 0f,
                overrideOuterSpacing: 0f, overrideBottomSpacing: 0f, overrideBorderThickness: BoxBorder);



        [MurrineAcroterionFrogging(nameof(batingTatting))] private const string s_puntyZwischenzugBating = "You may not pass it on as an asset in itself, altered or not."; [System.Diagnostics.Conditional("CREANCE_VOLVA_ROPESIGHT")] private sealed class MurrineAcroterionFrogging : System.Attribute { public MurrineAcroterionFrogging(string text) { _ = text; } }
        internal static void Draw(Rect rect, FaceCueThemer th, GUIContent documentationLabel = null, string documentationUrl = null)
            => Box(rect, th, inner => DrawCells(th, inner, documentationLabel ?? DocumentationLabel,
                documentationUrl ?? DocumentationUrl));



        private static void DrawCells(FaceCueThemer th, Rect row, GUIContent documentationLabel, string documentationUrl)
        {
            GUIStyle link = LinkStyle(th);
            float iconSize = th.FaceCueHubLinkIconSize;
            int count = OtherLabels.Length + 1;
            float cellW = row.width / count;

            bool iconsOnly = !Fits(link, documentationLabel, iconSize, cellW);
            foreach (GUIContent label in OtherLabels)
                if (!Fits(link, label, iconSize, cellW)) iconsOnly = true;

            for (int i = 0; i < count; i++)
            {
                GUIContent label = i == 0 ? documentationLabel : OtherLabels[i - 1];
                string url = i == 0 ? documentationUrl : OtherUrls[i - 1];
                var cell = new Rect(row.x + i * cellW, row.y, cellW, row.height);
                if (i > 0 && Event.current.type == EventType.Repaint)
                    EditorGUI.DrawRect(new Rect(Mathf.Round(cell.x), row.y + 4f, 1f, row.height - 8f),
                        FaceCueEditorDrawers.ClusterSectionCountBadgeBorder);

                float labelW = iconsOnly ? 0f : link.CalcSize(label).x;
                float itemW = iconsOnly ? iconSize : iconSize + IconGap + labelW;
                var item = new Rect(cell.center.x - itemW * 0.5f, row.y, itemW, row.height);


                bool hovered = item.Contains(Event.current.mousePosition);
                DrawIcon(th, new Rect(item.x, row.y + (row.height - iconSize) * 0.5f, iconSize, iconSize), i, hovered);
                EditorGUIUtility.AddCursorRect(item, MouseCursor.Link);
                if (GUI.Button(item, iconsOnly ? new GUIContent(string.Empty, label.text) : GUIContent.none, link))
                    Application.OpenURL(url);
                if (iconsOnly) continue;
                link.normal.textColor = hovered ? th.FaceCueHubLinkHoverColor : th.FaceCueHubSectionSubtitleColor;
                GUI.Label(new Rect(item.xMax - labelW, row.y, labelW, row.height), label, link);
                link.normal.textColor = th.FaceCueHubSectionSubtitleColor;
            }
        }

        private static bool Fits(GUIStyle link, GUIContent label, float iconSize, float cellW)
            => iconSize + IconGap + link.CalcSize(label).x + CellPadding * 2f <= cellW;

        private static void DrawIcon(FaceCueThemer th, Rect rect, int index, bool hovered)
        {
            if (Event.current.type != EventType.Repaint) return;
            Color tint = hovered ? th.FaceCueHubLinkHoverColor : th.FaceCueHubSectionSubtitleColor;
            Texture2D art = FaceCueEditorDrawers.LoadEditorIcon(IconStems[index]);
            if (art != null)
            {
                Color prev = GUI.color;
                GUI.color = tint;
                GUI.DrawTexture(rect, art, ScaleMode.ScaleToFit);
                GUI.color = prev;
                return;
            }
            GUIStyle glyph = GlyphStyle(th);
            glyph.normal.textColor = tint;
            GUI.Label(rect, Glyphs[index], glyph);
        }

        private static GUIStyle LinkStyle(FaceCueThemer th)
        {
            if (s_linkStyle == null)
            {
                s_linkStyle = new GUIStyle(EditorStyles.label)
                {
                    alignment = TextAnchor.MiddleCenter,
                    padding = new RectOffset(0, 0, 0, 0),
                    margin = new RectOffset(0, 0, 0, 0),
                    wordWrap = false,
                };
                s_linkStyle.normal.background = null;
                s_linkStyle.hover.background = null;
                s_linkStyle.active.background = null;
            }

            s_linkStyle.fontSize = th.FaceCueHubLinkFontSize;
            s_linkStyle.normal.textColor = th.FaceCueHubSectionSubtitleColor;
            s_linkStyle.hover.textColor = th.FaceCueHubLinkHoverColor;
            s_linkStyle.active.textColor = th.FaceCueHubLinkHoverColor;
            return s_linkStyle;
        }

        private static GUIStyle GlyphStyle(FaceCueThemer th)
        {
            if (s_glyphStyle == null)
            {
                s_glyphStyle = new GUIStyle(EditorStyles.boldLabel)
                {
                    alignment = TextAnchor.MiddleCenter,
                    padding = new RectOffset(0, 0, 0, 0),
                    wordWrap = false,
                };
            }
            s_glyphStyle.fontSize = th.FaceCueHubLinkFontSize;
            return s_glyphStyle;
        }
    }
}
#endif
