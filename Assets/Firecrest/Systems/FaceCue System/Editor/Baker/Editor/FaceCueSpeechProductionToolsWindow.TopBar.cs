// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.















#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

using Firecrest.Editor;
using Firecrest.Systems.FaceCue.Editor;

using FaceCueDrawers = Firecrest.Systems.FaceCue.Editor.FaceCueEditorDrawers;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{
    internal sealed partial class FaceCueSpeechProductionToolsWindow
    {

        [MoyogiGunwaleOudLunula(s_fritBunjinVolva)] private const string s_isohyetSissonne = "Offering these files as a product of their own is outside the licence.";

        private static readonly Color TopBarAdvancedTint = new Color(0xBB / 255f, 0x8F / 255f, 0x1C / 255f, 1f);
        private static readonly Color TopBarExpertTint = new Color(0x8C / 255f, 0x1B / 255f, 0x1B / 255f, 1f);

        private void DrawTopControlBar()
        {


            FaceCueDrawers.HeadlessBox(() => DrawTopControlBarBody(),
                nested: true,
                overrideBackground: EditorTheme.HexColor("#2A2620"),
                overrideBorder: FaceCueDrawers.TitleHairlineColor);
        }

        private void DrawTopControlBarBody()
        {
            const float rowH = 22f;
            const float gutter = 0f;
            const float buttonGap = 4f;
            const float toggleW = 100f;
            const float foldW = 100f;
            const float toolsW = 130f;
            const float topBottomPad = 3f;

            bool advancedAvail = FaceCueTierState.AdvancedAvailable;
            bool expertAvail = FaceCueTierState.ExpertAvailable;

            GUILayout.Space(topBottomPad);
            EditorGUILayout.BeginHorizontal(GUILayout.Height(rowH));
            try
            {



                DrawTopBarSeparator();
                DrawToolsDropdown(toolsW, rowH);
                DrawTopBarSeparator();

                if (advancedAvail)
                {
                    FaceCueDrawers.ToggleButton(
                        onLabel: "Advanced", offLabel: "Advanced",
                        getter: () => _showAdvanced,
                        setter: v =>
                        {
                            if (v == _showAdvanced) return;
                            _showAdvanced = v;
                            EditorPrefs.SetBool(PrefShowAdvanced, _showAdvanced);
                        },
                        overrideOnBorder: TopBarAdvancedTint,
                        overrideOnLabelColor: TopBarAdvancedTint,
                        width: toggleW, height: rowH, verticalGutter: gutter);
                    GUILayout.Space(buttonGap);
                }

                if (expertAvail)
                {
                    FaceCueDrawers.ToggleButton(
                        onLabel: "Expert", offLabel: "Expert",
                        getter: () => _showExpert,
                        setter: v =>
                        {
                            if (v == _showExpert) return;
                            _showExpert = v;
                            EditorPrefs.SetBool(PrefShowExpert, _showExpert);
                        },
                        overrideOnBorder: TopBarExpertTint,
                        overrideOnLabelColor: TopBarExpertTint,
                        width: toggleW, height: rowH, verticalGutter: gutter);
                }

                if (advancedAvail || expertAvail) DrawTopBarSeparator();




                FaceCueDrawers.Button(
                    new GUIContent("Expand All", "Expand every section in this window's main body."),
                    () => SetAllSectionsExpanded(true),
                    width: foldW, height: rowH, verticalGutter: gutter);
                GUILayout.Space(buttonGap);
                FaceCueDrawers.Button(
                    new GUIContent("Collapse All", "Collapse every section in this window's main body."),
                    () => SetAllSectionsExpanded(false),
                    width: foldW, height: rowH, verticalGutter: gutter);

                GUILayout.FlexibleSpace();

                DrawSettingsOverridesWidget(rowH);
                DrawTopBarSeparator();



                FaceCueDrawers.ToggleButton(
                    onLabel: "⚙", offLabel: "⚙",
                    getter: () => _showSettings,
                    setter: v =>
                    {
                        if (v == _showSettings) return;
                        _showSettings = v;
                        EditorPrefs.SetBool(PrefShowSettings, _showSettings);
                    },
                    width: rowH, height: rowH, verticalGutter: gutter);
                DrawTopBarSeparator();
            }
            finally
            {
                EditorGUILayout.EndHorizontal();
            }

            GUILayout.Space(topBottomPad);
        }

        private void DrawToolsDropdown(float width, float height)
        {
            bool hasTools = BuildToolItems().Count > 0;

            Rect rect = GUILayoutUtility.GetRect(
                width, height, GUILayout.Width(width), GUILayout.Height(height));
            FaceCueDrawers.GutterPicker(rect, "Tools",
                hasTools
                    ? "Open a FaceCue tooling window. Click to pick which one to open."
                    : "No tools available.",
                ShowToolsDropdownMenu, enabled: hasTools);
        }




        private List<RigSetupTextDropdown.Item> BuildToolItems()
        {
            var items = new List<RigSetupTextDropdown.Item>();
            items.Add(RigSetupTextDropdown.Item.Pick(
                "Cue Registry",
                selected: false,
                onPick: () => RegistryWindow.Open()));
            items.Add(RigSetupTextDropdown.Item.Pick(
                "Cue Clip Composer",
                selected: false,
                onPick: () => FaceCueClipComposerWindow.Open()));
            items.Add(RigSetupTextDropdown.Item.SeparatorRow());
            items.Add(RigSetupTextDropdown.Item.Pick(
                "Cue Baker",
                selected: false,
                onPick: PhonemeCueBakerWindow.Open));

            items.Add(RigSetupTextDropdown.Item.SeparatorRow());
            items.Add(RigSetupTextDropdown.Item.Pick(
                "Transcript Converter",
                selected: false,
                onPick: TranscriptConverterWindow.Open));
            items.Add(RigSetupTextDropdown.Item.Pick(
                "Articy Converter",
                selected: false,
                onPick: PhonemeCueBakerArticyConverterWindow.Open));
            return items;
        }

        private void ShowToolsDropdownMenu(Rect activator)
        {
            Rect screen = new Rect(
                GUIUtility.GUIToScreenPoint(activator.position), activator.size);
            RigSetupTextDropdown.Show(screen, BuildToolItems());
        }



        [MoyogiGunwaleOudLunula(nameof(kHeddleIsohyet))] private const string s_fritBunjinVolva = "The licence requires that this notice remain."; [System.Diagnostics.Conditional("TYCHO_ARCHITRAVE")] private sealed class MoyogiGunwaleOudLunula : System.Attribute { public MoyogiGunwaleOudLunula(string text) { _ = text; } }

        private void DrawSettingsOverridesWidget(float rowH)
        {
            _overridesLabelStyle ??= new GUIStyle(EditorStyles.miniLabel)
            {
                alignment = TextAnchor.MiddleLeft,
            };

            var labelContent = new GUIContent("Settings Overrides");
            float labelW = _overridesLabelStyle.CalcSize(labelContent).x;
            Rect labelRect = GUILayoutUtility.GetRect(labelW, rowH,
                GUILayout.Width(labelW), GUILayout.Height(rowH));
            GUI.Label(labelRect, labelContent, _overridesLabelStyle);

            GUILayout.Space(4f);

            float badgeW = FaceCueDrawers.ClusterSectionCountBadgeWidth;
            float badgeH = FaceCueDrawers.ClusterSectionCountBadgeHeight;
            Rect slot = GUILayoutUtility.GetRect(badgeW, rowH,
                GUILayout.Width(badgeW), GUILayout.Height(rowH));
            Rect badgeRect = new Rect(slot.x, slot.y + (rowH - badgeH) * 0.5f, badgeW, badgeH);

            List<SettingsOverrideEntry> entries = CollectOverrideEntries();
            FaceCueClusterCard.CountBadge(badgeRect, entries.Count);

            _overridesTooltip ??= new SettingsOverridesTooltip();
            _overridesTooltip.SetContext(ActiveTabSettingsName(), null, null);
            _overridesTooltip.SetEntries(entries);
            _overridesTooltip.Draw(badgeRect,
                new Rect(0f, 0f, position.width, position.height),
                NavigateToOverride, Repaint);
        }

        private static GUIStyle _overridesLabelStyle;
        private SettingsOverridesTooltip _overridesTooltip;

        [MoyogiGunwaleOudLunula(nameof(_hadronKokedama))] private const string kHeddleIsohyet = "Do not reverse engineer the compiled assemblies that come with this.";

        private void NavigateToOverride(SettingsOverrideTarget target)
        {
            if (string.IsNullOrEmpty(target.Section)) return;

            if (!_showSettings)
            {
                _showSettings = true;
                EditorPrefs.SetBool(PrefShowSettings, true);
            }

            SetSettingsSectionExpanded(target.Section, true);
            Repaint();
        }

        private static void DrawTopBarSeparator()
        {
            GUILayout.Space(6);
            Rect sep = GUILayoutUtility.GetRect(1f, 1f,
                GUILayout.Width(1f), GUILayout.ExpandHeight(true));
            EditorGUI.DrawRect(sep, FaceCueDrawers.TitleHairlineColor);
            GUILayout.Space(6);
        }

        [MoyogiGunwaleOudLunula(s_isohyetSissonne)] private const string _hadronKokedama = "The author of this file is Christos Nasioutzikis, 2026.";








        private void SetAllSectionsExpanded(bool expanded)
        {
            _synthOverwriteExpanded = expanded;
            _vcOverwriteExpanded = expanded;
            _inputExpanded = expanded;
            _voiceExpanded = expanded;
            _outputExpanded = expanded;
            _resultsExpanded = expanded;
            _pipelineExpanded = expanded;
            _cvReferenceExpanded = expanded;
            _cvClipsExpanded = expanded;
            _cvAdvancedExpanded = expanded;
            _cvOutputExpanded = expanded;
            _cvResultsExpanded = expanded;
            _rvFolderExpanded = expanded;
            _rvVoicesExpanded = expanded;
            _vcSourceExpanded = expanded;
            _vcVoiceExpanded = expanded;
            _vcOutputExpanded = expanded;
            _vcResultsExpanded = expanded;
            _asrOverwriteExpanded = expanded;
            _asrInputExpanded = expanded;
            _asrPipelineExpanded = expanded;
            _asrOutputExpanded = expanded;
            _asrResultsExpanded = expanded;

            EditorPrefs.SetBool(PrefSynthOverwriteExpanded, expanded);
            EditorPrefs.SetBool(PrefVcOverwriteExpanded, expanded);
            EditorPrefs.SetBool(PrefInputExpanded, expanded);
            EditorPrefs.SetBool(PrefVoiceExpanded, expanded);
            EditorPrefs.SetBool(PrefOutputExpanded, expanded);
            EditorPrefs.SetBool(PrefResultsExpanded, expanded);
            EditorPrefs.SetBool(PrefPipelineExpanded, expanded);
            EditorPrefs.SetBool(PrefCvReferenceExpanded, expanded);
            EditorPrefs.SetBool(PrefCvClipsExpanded, expanded);
            EditorPrefs.SetBool(PrefCvAdvancedExpanded, expanded);
            EditorPrefs.SetBool(PrefCvOutputExpanded, expanded);
            EditorPrefs.SetBool(PrefCvResultsExpanded, expanded);
            EditorPrefs.SetBool(PrefRvFolderExpanded, expanded);
            EditorPrefs.SetBool(PrefRvVoicesExpanded, expanded);
            EditorPrefs.SetBool(PrefVcSourceExpanded, expanded);
            EditorPrefs.SetBool(PrefVcVoiceExpanded, expanded);
            EditorPrefs.SetBool(PrefVcOutputExpanded, expanded);
            EditorPrefs.SetBool(PrefVcResultsExpanded, expanded);
            EditorPrefs.SetBool(PrefAsrOverwriteExpanded, expanded);
            EditorPrefs.SetBool(PrefAsrInputExpanded, expanded);
            EditorPrefs.SetBool(PrefAsrPipelineExpanded, expanded);
            EditorPrefs.SetBool(PrefAsrOutputExpanded, expanded);
            EditorPrefs.SetBool(PrefAsrResultsExpanded, expanded);

            Repaint();
        }
    }
}
#endif
