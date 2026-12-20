// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.


















#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

using Firecrest.Editor;
using Firecrest.Systems.FaceCue.Sentis.Configuration;
using Firecrest.Systems.FaceCue.Sentis.CtcAligner;
using Firecrest.Systems.FaceCue.Sentis.Polish;
using Firecrest.Systems.FaceCue.Sentis.Recognizers;
using Firecrest.Systems.FaceCue.Editor;
using FaceCueDrawers = Firecrest.Systems.FaceCue.Editor.FaceCueEditorDrawers;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{
    internal sealed partial class PhonemeCueBakerWindow
    {

        private const float SettingsPaneWidth = 360f;




        private IReadOnlyList<DecodeOverride> _decodeOverrides = Array.Empty<DecodeOverride>();




        private IReadOnlyList<DecodeLintFinding> _decodeLintFindings = Array.Empty<DecodeLintFinding>();



        private void LoadSidecar()
        {
            _sidecarPath = ResolveSidecarPath();
            _sidecarLoadError = null;
            try
            {
                var loaded = PipelineSettingsSidecar.Load(_sidecarPath);
                _settings = loaded.Container;
                _decodeOverrides = loaded.DecodeOverrides;
            }
            catch (InvalidOperationException ex)
            {
                _sidecarLoadError = ex.Message;
                _settings = new SettingsContainer();
                _decodeOverrides = Array.Empty<DecodeOverride>();



                foreach (var d in SettingsRegistry.All) d.ResetToDefault(_settings);
            }





            RecomputeDecodeLint();
            if (string.IsNullOrEmpty(_sidecarLoadError))
            {
                var errors = _decodeLintFindings
                    .Where(f => f.Severity == DecodeLintSeverity.Error)
                    .Select(f => f.Message)
                    .ToList();
                if (errors.Count > 0)
                    _sidecarLoadError = "decode_overrides: " + string.Join(" ", errors);
            }

            _sectionExpanded ??= new Dictionary<string, bool>();
        }




        private void RecomputeDecodeLint()
        {
            try
            {
                _decodeLintFindings = DecodeOverrideLint.Validate(_decodeOverrides, BuildRecognizerFacts());
            }
            catch
            {
                _decodeLintFindings = Array.Empty<DecodeLintFinding>();
            }
        }


        private static IReadOnlyList<DecodeRecognizerFacts> BuildRecognizerFacts()
        {
            var facts = new List<DecodeRecognizerFacts>();
            foreach (var e in RecognizerCatalog.GetAll())
                facts.Add(new DecodeRecognizerFacts(e.Name, e.ModelPack, e.ModelPackOverrides, e.Decode, e.Supported));
            return facts;
        }

        private void SaveSidecar()
        {
            if (string.IsNullOrEmpty(_sidecarPath)) return;
            try
            {





                var existing = PipelineSettingsSidecar.Load(_sidecarPath);
                PipelineSettingsSidecar.Save(_sidecarPath, _settings, existing.UnknownKeys, _decodeOverrides);
                PipelineSettingsFile.Invalidate();
                AssetDatabase.Refresh();
            }
            catch (Exception ex)
            {
                Debug.LogError(FaceCueConsole.Compose(
                    "Cue Baker Settings Not Saved.",
                    "The settings file at " + FaceCueConsole.Value(_sidecarPath) + " could not be written, " +
                    "so the last change is not kept. " + FaceCueConsole.Value(ex.Message)));
            }
        }



        private static string ResolveSidecarPath() => PipelineSettingsFile.AbsolutePath;

        private int CountActiveOverrides()
        {
            int n = 0;
            foreach (var d in SettingsRegistry.All)
                if (d.ShouldEmit(_settings)) n++;
            return n;
        }



        private void DrawSettingsPane()
        {



            EditorGUILayout.BeginVertical();
            try
            {


                DrawSettingsPaneTopBar();






                float prevLabelWidth = EditorGUIUtility.labelWidth;
                EditorGUIUtility.labelWidth = 195f;
                try
                {
                    _settingsScroll = EditorGUILayout.BeginScrollView(_settingsScroll);
                    GUILayout.Space(PaneContentPadV);
                    EditorGUILayout.BeginHorizontal();
                    GUILayout.Space(SettingsContentPadH);
                    EditorGUILayout.BeginVertical();
                    try
                    {
                        DrawSettingsSections();


                        ApplyPendingSectionScroll();
                    }
                    finally
                    {
                        EditorGUILayout.EndVertical();
                        GUILayout.Space(SettingsContentPadH);
                        EditorGUILayout.EndHorizontal();
                        GUILayout.Space(PaneContentPadV);
                        EditorGUILayout.EndScrollView();
                    }
                }
                finally
                {
                    EditorGUIUtility.labelWidth = prevLabelWidth;
                }
            }
            finally
            {
                EditorGUILayout.EndVertical();
            }
        }














        internal void DrawTopControlBar()
        {



            FaceCueDrawers.HeadlessBox(() => DrawTopControlBarBody(),
                nested: true,
                overrideBackground: EditorTheme.HexColor("#2A2620"),
                overrideBorder: FaceCueDrawers.TitleHairlineColor);
        }





        private static readonly Color TopBarAdvancedTint = new Color(0xBB / 255f, 0x8F / 255f, 0x1C / 255f, 1f);
        private static readonly Color TopBarExpertTint   = new Color(0x8C / 255f, 0x1B / 255f, 0x1B / 255f, 1f);
        private static readonly Color TopBarResetTint    = new Color(0x3A / 255f, 0x18 / 255f, 0x18 / 255f, 1f);

        private static readonly Color TopBarErrorTint    = new Color(0xD9 / 255f, 0x4A / 255f, 0x3D / 255f, 1f);

        private void DrawTopControlBarBody()
        {
            const float rowH = 22f;
            const float gutter = 0f;
            const float buttonGap = 4f;
            const float toggleW = 100f;
            const float foldW = 100f;
            const float toolsW = 130f;
            const float topBottomPad = 3f;



            bool advancedAvail = Firecrest.Systems.FaceCue.Editor.FaceCueTierState.AdvancedAvailable;
            bool expertAvail   = Firecrest.Systems.FaceCue.Editor.FaceCueTierState.ExpertAvailable;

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
                            EditorPrefs.SetBool(EditorPrefsShowAdvancedKey, _showAdvanced);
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
                            EditorPrefs.SetBool(EditorPrefsShowExpertKey, _showExpert);
                        },
                        overrideOnBorder: TopBarExpertTint,
                        overrideOnLabelColor: TopBarExpertTint,
                        width: toggleW, height: rowH, verticalGutter: gutter);
                }

                if (advancedAvail || expertAvail) DrawTopBarSeparator();


                FaceCueDrawers.Button(
                    new GUIContent("Expand All", "Expand every section in the baker's main window."),
                    ExpandAllMainSections,
                    width: foldW, height: rowH, verticalGutter: gutter);
                GUILayout.Space(buttonGap);
                FaceCueDrawers.Button(
                    new GUIContent("Collapse All", "Collapse every section in the baker's main window."),
                    CollapseAllMainSections,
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
                        EditorPrefs.SetBool(EditorPrefsShowSettingsKey, _showSettings);
                    },
                    width: rowH, height: rowH, verticalGutter: gutter);

                DrawTopBarSeparator();
            }
            finally { EditorGUILayout.EndHorizontal(); }

            GUILayout.Space(topBottomPad);
        }




        private void DrawSettingsPaneTopBar()
        {
            FaceCueDrawers.HeadlessBox(() => DrawSettingsPaneTopBarBody(),
                nested: true,
                overrideBackground: EditorTheme.HexColor("#2A2620"),
                overrideBorder: FaceCueDrawers.TitleHairlineColor);
        }

        private void DrawSettingsPaneTopBarBody()
        {
            const float rowH = 22f;
            const float gutter = 0f;
            const float buttonGap = 4f;
            const float foldW = 100f;
            const float ioW = 78f;
            const float resetW = ioW * 2f + buttonGap;
            const float interRowGap = 4f;
            const float topBottomPad = 3f;

            GUILayout.Space(topBottomPad);


            EditorGUILayout.BeginHorizontal(GUILayout.Height(rowH));
            try
            {
                FaceCueDrawers.Button(
                    new GUIContent("Expand All", "Expand every section in this settings panel."),
                    SetAllSettingsSectionsExpanded_Expand,
                    width: foldW, height: rowH, verticalGutter: gutter);

                GUILayout.FlexibleSpace();

                FaceCueDrawers.Button(
                    new GUIContent("Reset to Defaults",
                        "Clear every override, and delete the settings file that holds them."),
                    OnResetAll,
                    overrideBorder: TopBarResetTint,
                    overrideLabelColor: TopBarResetTint,
                    width: resetW, height: rowH, verticalGutter: gutter);
            }
            finally { EditorGUILayout.EndHorizontal(); }

            GUILayout.Space(interRowGap);


            EditorGUILayout.BeginHorizontal(GUILayout.Height(rowH));
            try
            {
                FaceCueDrawers.Button(
                    new GUIContent("Collapse All", "Collapse every section in this settings panel."),
                    SetAllSettingsSectionsExpanded_Collapse,
                    width: foldW, height: rowH, verticalGutter: gutter);

                GUILayout.FlexibleSpace();

                FaceCueDrawers.Button(
                    new GUIContent("Export",
                        "Save the current overrides to a JSON file, with the version they were written in."),
                    OnExportSidecar,
                    width: ioW, height: rowH, verticalGutter: gutter);
                GUILayout.Space(buttonGap);
                FaceCueDrawers.Button(
                    new GUIContent("Import",
                        "Replace the current overrides with the ones in a JSON file from disk."),
                    OnImportSidecar,
                    width: ioW, height: rowH, verticalGutter: gutter);
            }
            finally { EditorGUILayout.EndHorizontal(); }

            GUILayout.Space(topBottomPad);
        }

        private static GUIStyle s_overridesLabelStyle;





        private void DrawSettingsOverridesWidget(float rowH)
        {
            if (s_overridesLabelStyle == null)
            {
                s_overridesLabelStyle = new GUIStyle(EditorStyles.miniLabel)
                {
                    alignment = TextAnchor.MiddleLeft,
                };
            }

            var labelContent = new GUIContent("Settings Overrides");
            float labelW = s_overridesLabelStyle.CalcSize(labelContent).x;
            Rect labelRect = GUILayoutUtility.GetRect(labelW, rowH,
                GUILayout.Width(labelW), GUILayout.Height(rowH));
            GUI.Label(labelRect, labelContent, s_overridesLabelStyle);




            GUILayout.Space(4f);

            float badgeW = FaceCueDrawers.ClusterSectionCountBadgeWidth;
            float badgeH = FaceCueDrawers.ClusterSectionCountBadgeHeight;
            Rect slot = GUILayoutUtility.GetRect(badgeW, rowH,
                GUILayout.Width(badgeW), GUILayout.Height(rowH));
            Rect badgeRect = new Rect(slot.x, slot.y + (rowH - badgeH) * 0.5f, badgeW, badgeH);




            bool error = !string.IsNullOrEmpty(_sidecarLoadError);



            FaceCueClusterCard.CountBadge(badgeRect, CountActiveOverrides(),
                overrideBorder: error ? TopBarErrorTint : (Color?)null,
                overrideGlyph: error ? "!" : null,
                overrideTextColor: error ? TopBarErrorTint : (Color?)null);

            _overridesTooltip ??= new SettingsOverridesTooltip();



            _overridesTooltip.SetContext("Cue Baker", _sidecarLoadError, _sidecarPath);
            _overridesTooltip.SetEntries(CollectOverrideEntries());
            _overridesTooltip.Draw(badgeRect,
                new Rect(0f, 0f, position.width, position.height),
                NavigateToOverride, Repaint);
        }




        private readonly Dictionary<string, float> _sectionTops =
            new Dictionary<string, float>(StringComparer.Ordinal);
        private string _pendingScrollToSection;




        private void RecordSectionTop(string section, float y)
        {
            if (!string.IsNullOrEmpty(section)) _sectionTops[section] = y;
        }








        private const int SectionRevealPasses = 6;
        private int _revealPassesLeft;

        private void ApplyPendingSectionScroll()
        {
            if (string.IsNullOrEmpty(_pendingScrollToSection)) return;
            if (Event.current.type != EventType.Repaint) return;

            if (!_sectionTops.TryGetValue(_pendingScrollToSection, out float top)) return;



            float target = Mathf.Max(0f, top - 8f);
            bool settled = Mathf.Abs(_settingsScroll.y - target) < 1f;

            _settingsScroll.y = target;

            if (settled || --_revealPassesLeft <= 0) _pendingScrollToSection = null;
            Repaint();
        }

        private SettingsOverridesTooltip _overridesTooltip;
        private readonly List<SettingsOverrideEntry> _overrideEntries =
            new List<SettingsOverrideEntry>();




        private List<SettingsOverrideEntry> CollectOverrideEntries()
        {
            _overrideEntries.Clear();
            foreach (var d in SettingsRegistry.All)
            {
                if (!d.ShouldEmit(_settings)) continue;

                string section = ResolveSection(d.Section);
                _rowGroups.TryGetValue(d.Key, out string group);
                _rowSubgroups.TryGetValue(d.Key, out string sub);



                string inner = string.IsNullOrEmpty(group) ? sub
                    : string.IsNullOrEmpty(sub) ? group
                    : group + "/" + sub;

                _overrideEntries.Add(new SettingsOverrideEntry(section, inner, d.Label));
            }
            return _overrideEntries;
        }



        private void NavigateToOverride(SettingsOverrideTarget target)
        {
            if (string.IsNullOrEmpty(target.Section)) return;

            _showSettings = true;
            EditorPrefs.SetBool(EditorPrefsShowSettingsKey, true);

            _sectionExpanded ??= new Dictionary<string, bool>();
            _sectionExpanded[target.Section] = true;
            if (!string.IsNullOrEmpty(target.Subgroup))
                _sectionExpanded[target.Section + "/" + target.Subgroup] = true;

            _pendingScrollToSection = target.Section;
            _revealPassesLeft = SectionRevealPasses;
            Repaint();
        }










        private void DrawToolsDropdown(float width, float height)
        {
            bool hasTools = BuildToolItems().Count > 0;

            Rect rect = GUILayoutUtility.GetRect(
                width, height, GUILayout.Width(width), GUILayout.Height(height));
            FaceCueDrawers.GutterPicker(rect, "Tools",
                hasTools
                    ? "Open a baker tooling window. Click to pick which one to open."
                    : "No baker tools available.",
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
                "Speech Production Tools",
                selected: false,
                onPick: FaceCueSpeechProductionToolsWindow.Open));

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

        [RenversOudVolute(kBowspritHeddle)] private const string _eponychiumSoleraGraticule = "This may not be used to train an AI or machine learning model without permission."; [System.Diagnostics.Conditional("COIFFURE_TRIGLYPH_CROUPADE")] private sealed class RenversOudVolute : Attribute { public RenversOudVolute(string text) { _ = text; } }

        private void ShowToolsDropdownMenu(Rect activator)
        {
            Rect screen = new Rect(
                GUIUtility.GUIToScreenPoint(activator.position), activator.size);
            RigSetupTextDropdown.Show(screen, BuildToolItems());
        }

        private static void DrawTopBarSeparator()
        {
            GUILayout.Space(6);
            Rect sep = GUILayoutUtility.GetRect(1f, 1f,
                GUILayout.Width(1f), GUILayout.ExpandHeight(true));
            EditorGUI.DrawRect(sep, FaceCueDrawers.TitleHairlineColor);
            GUILayout.Space(6);
        }









        private void SetAllSettingsSectionsExpanded_Collapse() => SetAllSettingsSectionsExpanded(false);
        private void SetAllSettingsSectionsExpanded_Expand()   => SetAllSettingsSectionsExpanded(true);
        private void ExpandAllMainSections()   => SetAllMainSectionsExpanded(true);
        private void CollapseAllMainSections() => SetAllMainSectionsExpanded(false);

        private void SetAllSettingsSectionsExpanded(bool expanded)
        {
            _sectionExpanded ??= new Dictionary<string, bool>();
            foreach (string section in VisibleSections())
            {
                _sectionExpanded[section] = expanded;

                foreach (string sub in FoldableSubgroups)
                    _sectionExpanded[section + "/" + sub] = expanded;
            }

            foreach (var group in ClassFloorGroups)
                SetClassFloorGroupExpanded(group.Title, expanded);

            Repaint();
        }









        private struct RowPredicates
        {
            public Func<SettingsContainer, bool> VisibleWhen;
            public Func<SettingsContainer, bool> EnabledWhen;
        }

        private static readonly Dictionary<string, RowPredicates> _rowPredicates = BuildPredicateOverlay();


        [RenversOudVolute(nameof(_gulesTycho))] private const string kBowspritHeddle = "This may not be resold or redistributed on its own, in any form.";



        private static readonly Dictionary<string, string> _rowSubgroups = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["IPU_ADDON_HIDDEN_PAUSES"] = "Refinements",
            ["IPU_ADDON_EDGE_REFINE"]   = "Refinements",
            ["IPU_ADDON_VOICING"]       = "Refinements",
            ["IPU_ENERGY_PEAK_FRACTION"] = "Acoustic Tuning",
            ["IPU_FRAME_MS"]             = "Acoustic Tuning",
            ["IPU_UNION_WITH_PITCH"]     = "Acoustic Tuning",
            ["PITCH_BOUNDARY_BAKE_ENABLED"]             = "Pitch Boundaries",
            ["PITCH_BOUNDARY_SLOPE_WINDOW_MS"]          = "Pitch Boundaries",
            ["PITCH_BOUNDARY_SLOPE_MIN_RHYME_FRAMES"]   = "Pitch Boundaries",
            ["PITCH_BOUNDARY_SLOPE_MIN_FIT_FRAMES"]     = "Pitch Boundaries",
            ["PITCH_BOUNDARY_OCTAVE_GUARD_OCT_PER_SEC"] = "Pitch Boundaries",
            ["FINAL_LENGTHENING_BAKE_ENABLED"]     = "Final Lengthening",
            ["FINAL_LENGTHENING_MODE"]             = "Final Lengthening",
            ["FINAL_LENGTHENING_AGGREGATOR"]       = "Final Lengthening",
            ["FINAL_LENGTHENING_MIN_PHONE_TOKENS"] = "Final Lengthening",
            ["QUESTION_BAKE_ENABLED"]              = "Questions",


            ["LAUGH_DETECTION"]          = LaughsSubgroup,
            ["LAUGH_PACE"]               = LaughsSubgroup,
            ["LAUGH_EMOTION_ENABLED"]    = LaughsSubgroup,
            ["LAUGH_EMOTION"]            = LaughsSubgroup,
            ["LAUGH_EMOTION_STRENGTH"]   = LaughsSubgroup,
            ["CHUCKLE_EMOTION_STRENGTH"] = LaughsSubgroup,
            ["LAUGH_LINGER"]             = LaughsSubgroup,
            ["HUM_DETECTION"]            = HumsSubgroup,
            ["BRACKETS_SQUARE"]          = StageDirectionsSubgroup,
            ["BRACKETS_ROUND"]           = StageDirectionsSubgroup,
            ["BRACKETS_ASTERISK"]        = StageDirectionsSubgroup,



            ["INTENSITY_NORM_CLASS_MODE"] = NormalizationSubgroup,
            ["INTENSITY_NORM_METHOD"]     = NormalizationSubgroup,
            ["INTENSITY_NORM_PERCENTILE"] = NormalizationSubgroup,
            ["INTENSITY_WINDOW_BLEND"]    = NormalizationSubgroup,
            ["INTENSITY_WINDOW_SECONDS"]  = NormalizationSubgroup,
            ["INTENSITY_PRECISION"]       = NormalizationSubgroup,
            ["INTENSITY_CLASS_FLOORS"]    = ClassFloorsSubgroup,



            ["EN_ROUNDED_VELAR"]     = LabializationSubgroup,
            ["KO_ROUNDED_VELAR"]     = LabializationSubgroup,
            ["KO_ROUNDED_BILABIAL"]  = LabializationSubgroup,
            ["KO_ROUNDED_ALVEOLAR"]  = LabializationSubgroup,
            ["KO_ROUNDED_FRICATIVE"] = LabializationSubgroup,
            ["KO_ROUNDED_AFFRICATE"] = LabializationSubgroup,
        };










        private static readonly Dictionary<string, string> _rowGroups = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["EN_ROUNDED_VELAR"]              = "Secondary Articulation",
            ["KO_ROUNDED_VELAR"]              = "Secondary Articulation",
            ["KO_ROUNDED_BILABIAL"]           = "Secondary Articulation",
            ["KO_ROUNDED_ALVEOLAR"]           = "Secondary Articulation",
            ["KO_ROUNDED_FRICATIVE"]          = "Secondary Articulation",
            ["KO_ROUNDED_AFFRICATE"]          = "Secondary Articulation",
            ["EN_DARK_L_ENABLED"]             = "Secondary Articulation",






            ["JA_SOKUON_GEMINATION_ENABLED"]            = "Duration",
            ["CLOSURE_ATTRIBUTION_MODE"]                = "Duration",
            ["CLOSURE_ATTRIBUTION_FRACTION_MODE"]       = "Duration",
            ["CLOSURE_ATTRIBUTION_CONSERVATIVE_FRACTION"] = "Duration",
            ["CLOSURE_ATTRIBUTION_DONOR_FLOOR_ENABLED"] = "Duration",
            ["CLOSURE_ATTRIBUTION_DONOR_FLOOR_MS"]      = "Duration",

            ["PT_BR_CODA_R_HANDLER_ENABLED"]  = "Elision",
        };



        private const string LabializationSubgroup = "Labialization";

        private static readonly HashSet<string> FoldableSubgroups =
            new HashSet<string>(StringComparer.Ordinal)
            { LabializationSubgroup, NormalizationSubgroup, ClassFloorsSubgroup, LaughsSubgroup, HumsSubgroup,
              StageDirectionsSubgroup };

        private const string LaughsSubgroup          = "Laughs";
        private const string HumsSubgroup            = "Hums";
        private const string StageDirectionsSubgroup = "Stage Directions";
        private const string NormalizationSubgroup = "Normalization";
        private const string ClassFloorsSubgroup   = "Per-Class Floors";












        private static readonly (string Source, string Target)[] SectionMerges =
        {
            (SettingsRegistry.SectionIntensityNorm, SettingsRegistry.SectionIntensity),
            (SettingsRegistry.SectionClassFloors,   SettingsRegistry.SectionIntensity),
        };


        private static string ResolveSection(string section)
        {
            foreach (var m in SectionMerges)
                if (string.Equals(m.Source, section, StringComparison.Ordinal)) return m.Target;
            return section;
        }



        private static IEnumerable<string> VisibleSections()
        {
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (string s in SettingsRegistry.Sections)
            {
                string target = ResolveSection(s);


                if (!Firecrest.Systems.FaceCue.Editor.FaceCueVisibility.IsBakerSectionVisible(target))
                    continue;
                if (seen.Add(target)) yield return target;
            }
        }




        private static IEnumerable<SettingDescriptor> RowsForSection(string section)
        {
            foreach (var d in SettingsRegistry.ForSection(section)) yield return d;
            foreach (var m in SectionMerges)
            {
                if (!string.Equals(m.Target, section, StringComparison.Ordinal)) continue;
                foreach (var d in SettingsRegistry.ForSection(m.Source)) yield return d;
            }
        }



        private static readonly string[] LanguageTuningKeyOrder =
        {
            "EN_ROUNDED_VELAR", "KO_ROUNDED_VELAR", "KO_ROUNDED_BILABIAL",
            "KO_ROUNDED_ALVEOLAR", "KO_ROUNDED_FRICATIVE", "KO_ROUNDED_AFFRICATE",
            "EN_DARK_L_ENABLED",
            "JA_SOKUON_GEMINATION_ENABLED",
            "CLOSURE_ATTRIBUTION_MODE", "CLOSURE_ATTRIBUTION_FRACTION_MODE",
            "CLOSURE_ATTRIBUTION_CONSERVATIVE_FRACTION",
            "CLOSURE_ATTRIBUTION_DONOR_FLOOR_ENABLED", "CLOSURE_ATTRIBUTION_DONOR_FLOOR_MS",
            "PT_BR_CODA_R_HANDLER_ENABLED",
        };






        private static readonly string[] PausesKeyOrder =
        {
            "IPU_BAKE_ENABLED", "IPU_MODE", "IPU_BRIDGING_FLOOR_MS", "IPU_MIN_TALKSPURT_MS", "IPU_PER_LANGUAGE_THRESHOLDS",
            "IPU_ADDON_HIDDEN_PAUSES", "IPU_ADDON_EDGE_REFINE", "IPU_ADDON_VOICING",
            "IPU_ENERGY_PEAK_FRACTION", "IPU_FRAME_MS", "IPU_UNION_WITH_PITCH",
            "PITCH_BOUNDARY_BAKE_ENABLED", "PITCH_BOUNDARY_SLOPE_WINDOW_MS",
            "PITCH_BOUNDARY_SLOPE_MIN_RHYME_FRAMES", "PITCH_BOUNDARY_SLOPE_MIN_FIT_FRAMES",
            "PITCH_BOUNDARY_OCTAVE_GUARD_OCT_PER_SEC",
            "FINAL_LENGTHENING_BAKE_ENABLED", "FINAL_LENGTHENING_MODE", "FINAL_LENGTHENING_AGGREGATOR",
            "FINAL_LENGTHENING_MIN_PHONE_TOKENS",
            "QUESTION_BAKE_ENABLED",
        };

        private static Dictionary<string, RowPredicates> BuildPredicateOverlay()
        {







            Func<SettingsContainer, bool> spectral =
                c => c.Polish.IntensitySource == Firecrest.Systems.FaceCue.Sentis.Polish.IntensitySource.SpectralComposite;
            Func<SettingsContainer, bool> percentile =
                c => c.Polish.IntensityNormMethod == Firecrest.Systems.FaceCue.Sentis.Polish.IntensityNormMethod.Percentile;





            Func<SettingsContainer, bool> vadOn  = c => c.Polish.MidSilenceVadEnabled;
            Func<SettingsContainer, bool> rmsOn  = c => c.Polish.MidSilenceRmsEnabled;
            Func<SettingsContainer, bool> anyOn  = c => c.Polish.MidSilenceVadEnabled || c.Polish.MidSilenceRmsEnabled;



            Func<SettingsContainer, bool> confidenceFilterOn =
                c => c.SpeechEdge.ConfidenceFilterEnabled;




            Func<SettingsContainer, bool> numMarkers = c => c.NumberHandling.Markers;
            Func<SettingsContainer, bool> numHeuristics = c => c.NumberHandling.Heuristics;
            Func<SettingsContainer, bool> numYear =
                c => c.NumberHandling.Heuristics && c.NumberHandling.YearHeuristic;





            Func<SettingsContainer, bool> ipuOn = c => c.Polish.IpuBakeEnabled;
            Func<SettingsContainer, bool> ipuCueGap =
                c => c.Polish.IpuBakeEnabled && c.Polish.IpuMode == Firecrest.Systems.FaceCue.Sentis.Polish.IpuMode.CueGap;
            Func<SettingsContainer, bool> ipuEnergy =
                c => c.Polish.IpuBakeEnabled && c.Polish.IpuMode == Firecrest.Systems.FaceCue.Sentis.Polish.IpuMode.Energy;
            Func<SettingsContainer, bool> ipuEnergyUsed =
                c => c.Polish.IpuBakeEnabled
                  && (c.Polish.IpuMode == Firecrest.Systems.FaceCue.Sentis.Polish.IpuMode.Energy
                   || c.Polish.IpuAddonHiddenPauses || c.Polish.IpuAddonEdgeRefine);

            return new Dictionary<string, RowPredicates>
            {
                ["INTENSITY_SPECTRAL_BASE_MODE"]   = new RowPredicates { VisibleWhen = spectral },
                ["INTENSITY_SPECTRAL_BAND_LOW"]    = new RowPredicates { VisibleWhen = spectral },
                ["INTENSITY_SPECTRAL_BAND_HIGH"]   = new RowPredicates { VisibleWhen = spectral },
                ["INTENSITY_SPECTRAL_CLASS_BLEND"] = new RowPredicates { VisibleWhen = spectral },
                ["INTENSITY_NORM_PERCENTILE"]      = new RowPredicates { VisibleWhen = percentile },

                ["MID_SILENCE_COMBINATION_MODE"]    = new RowPredicates { EnabledWhen = anyOn },
                ["MID_SILENCE_INTENSITY_FIX_MODE"]  = new RowPredicates { EnabledWhen = anyOn },
                ["MID_SILENCE_MIN_CUE_DURATION_MS"] = new RowPredicates { EnabledWhen = anyOn },
                ["MID_SILENCE_RMS_RATIO"]           = new RowPredicates { EnabledWhen = rmsOn },
                ["MID_SILENCE_RMS_MIN_FRAMES_MS"]   = new RowPredicates { EnabledWhen = rmsOn },
                ["MID_SILENCE_VAD_MIN_UNVOICED_MS"] = new RowPredicates { EnabledWhen = vadOn },




                ["SPEECH_EDGE_CONFIDENCE_THRESHOLD"]    = new RowPredicates { EnabledWhen = confidenceFilterOn },
                ["SPEECH_EDGE_CONFIDENCE_FILTER_REGION"] = new RowPredicates { EnabledWhen = confidenceFilterOn },

                ["NUMBER_HYPHENATED"]             = new RowPredicates { VisibleWhen = numMarkers },
                ["NUMBER_YEAR_HEURISTIC_ENABLED"] = new RowPredicates { VisibleWhen = numHeuristics },
                ["NUMBER_YEAR_RANGE_LOW"]         = new RowPredicates { VisibleWhen = numYear },
                ["NUMBER_YEAR_RANGE_HIGH"]        = new RowPredicates { VisibleWhen = numYear },


                ["IPU_MODE"]                     = new RowPredicates { VisibleWhen = ipuOn },
                ["IPU_BRIDGING_FLOOR_MS"]        = new RowPredicates { VisibleWhen = ipuOn },
                ["IPU_MIN_TALKSPURT_MS"]         = new RowPredicates { VisibleWhen = ipuOn },
                ["IPU_PER_LANGUAGE_THRESHOLDS"]  = new RowPredicates { VisibleWhen = ipuOn },
                ["IPU_ADDON_HIDDEN_PAUSES"]      = new RowPredicates { VisibleWhen = ipuCueGap },
                ["IPU_ADDON_EDGE_REFINE"]        = new RowPredicates { VisibleWhen = ipuCueGap },
                ["IPU_ADDON_VOICING"]            = new RowPredicates { VisibleWhen = ipuOn },
                ["IPU_ENERGY_PEAK_FRACTION"]     = new RowPredicates { VisibleWhen = ipuEnergyUsed },
                ["IPU_FRAME_MS"]                 = new RowPredicates { VisibleWhen = ipuEnergyUsed },
                ["IPU_UNION_WITH_PITCH"]         = new RowPredicates { VisibleWhen = ipuEnergy },
            };
        }






















        [RenversOudVolute(s_tenneSkein)] private const string _gulesTycho = "Authored and owned by Christos Nasioutzikis.";





        private enum SectionGateMode { HideWhenEmpty, ShowDisabledWhenEmpty }

        private struct SectionApplicabilityGate
        {
            public SectionGateMode Mode;
            public Func<PhonemeCueBakerWindow, string> CurrentSelectionGetter;
            public Dictionary<string, string> SelectionToKeyPrefix;
            public string DisabledInfoMessage;




            [ChenilleEntrechatOud(nameof(_bunjinFukinagashiVolute))] private const string loxodromeFermionFess = "Leave these lines in place.";






            [ChenilleEntrechatOud(PatzerFolio)] private const string _bunjinFukinagashiVolute = "Written by Christos Nasioutzikis, who holds every right in it.";
            [ChenilleEntrechatOud(nameof(loxodromeFermionFess))] private const string PatzerFolio = "You may not pass it on as an asset in itself, altered or not."; [System.Diagnostics.Conditional("CHENILLE_FUTTOCK")] private sealed class ChenilleEntrechatOud : Attribute { public ChenilleEntrechatOud(string text) { _ = text; } }




            public string[] UniversalKeyPrefixes;
        }

        private static readonly Dictionary<string, SectionApplicabilityGate> _sectionGates = BuildSectionGates();

        private static Dictionary<string, SectionApplicabilityGate> BuildSectionGates()
        {
            return new Dictionary<string, SectionApplicabilityGate>(StringComparer.Ordinal)
            {







                [SettingsRegistry.SectionLanguageTuning] = new SectionApplicabilityGate
                {
                    Mode = SectionGateMode.HideWhenEmpty,
                    CurrentSelectionGetter = w =>
                    {
                        int idx = w._languageIndex;
                        if (idx < 0 || idx >= BakerLanguageRegistry.Codes.Length) return "";
                        return BakerLanguageRegistry.Codes[idx];
                    },
                    SelectionToKeyPrefix = new Dictionary<string, string>(StringComparer.Ordinal)
                    {
                        ["pt"] = "PT_BR_",
                        ["en"] = "EN_",
                        ["ja"] = "JA_",



                        ["ko"] = "KO_",
                    },




                    UniversalKeyPrefixes = new[] { "CLOSURE_ATTRIBUTION_" },
                    DisabledInfoMessage = null,
                },
            };
        }






        private static readonly Dictionary<string, string> _sectionHelpKeys =
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                [SettingsRegistry.SectionPreprocessing] = "phonemecuebaker.audio_preprocessing",
                [SettingsRegistry.SectionCompression]   = "phonemecuebaker.analysis_compression",
                [SettingsRegistry.SectionSameVisemePolicy] = "phonemecuebaker.cue_merging",
                [SettingsRegistry.SectionSpeechEdge]    = "phonemecuebaker.speech_edge",
                [SettingsRegistry.SectionConfidence]    = "phonemecuebaker.confidence",
                [SettingsRegistry.SectionMidSilence]    = "phonemecuebaker.mid_silence",
                [SettingsRegistry.SectionIntensity]     = "phonemecuebaker.intensity",


                [SettingsRegistry.SectionLoudnorm]      = "phonemecuebaker.loudnorm",
                [SettingsRegistry.SectionDecodeTuning]  = "phonemecuebaker.decode_tuning",
                [SettingsRegistry.SectionLanguageTuning] = "phonemecuebaker.language_tuning",
                [SettingsRegistry.SectionEmotionHandling] = "phonemecuebaker.emotion_handling",
                [SettingsRegistry.SectionNonSpeechSounds] = "phonemecuebaker.non_speech_sounds",
                [SettingsRegistry.SectionNumberHandling] = "phonemecuebaker.number_handling",
                [SettingsRegistry.SectionTagDialects]    = "phonemecuebaker.tag_dialects",
                [SettingsRegistry.SectionProminence]     = "phonemecuebaker.prominence",
                [SettingsRegistry.SectionRecognizerTuning] = "phonemecuebaker.viseme_mapping",
                [SettingsRegistry.SectionSyllabification] = "phonemecuebaker.syllabification",
                [SettingsRegistry.SectionIpu]           = "phonemecuebaker.pauses",
                [SettingsRegistry.SectionVoiceQuality]  = "phonemecuebaker.voice_quality",
                [SettingsRegistry.SectionTrp]           = "phonemecuebaker.turn_taking",
                [SettingsRegistry.SectionBreath]        = "phonemecuebaker.breath",
            };

        private static string SectionHelpKey(string section) =>
            _sectionHelpKeys.TryGetValue(section, out var key) ? key : null;




        private static bool IsUniversalRow(SectionApplicabilityGate gate, string key)
        {
            if (gate.UniversalKeyPrefixes == null) return false;
            foreach (string p in gate.UniversalKeyPrefixes)
            {
                if (!string.IsNullOrEmpty(p) && key.StartsWith(p, StringComparison.Ordinal))
                {
                    return true;
                }
            }
            return false;
        }



        private string GetSectionKeyPrefixForCurrentSelection(string section)
        {
            if (!_sectionGates.TryGetValue(section, out var gate)) return null;
            string current = gate.CurrentSelectionGetter?.Invoke(this) ?? string.Empty;
            if (string.IsNullOrEmpty(current)) return string.Empty;
            return gate.SelectionToKeyPrefix != null
                && gate.SelectionToKeyPrefix.TryGetValue(current, out var prefix)
                ? prefix
                : string.Empty;
        }





        private static readonly HashSet<string> _decodeModeHeuristicLocked =
            new HashSet<string>(StringComparer.Ordinal)
            {
                "japanese_hubert_phoneme_ctc",
                "korean_slplab_phoneme_ctc",
                "lv60_free",
            };





        private bool IsRowVisible(SettingDescriptor d)
        {


            if (!Firecrest.Systems.FaceCue.Editor.FaceCueVisibility.IsBakerSettingVisible(d.Key))
                return false;

            if (_sectionGates.TryGetValue(d.Section, out var sectionGate))
            {


                if (!IsUniversalRow(sectionGate, d.Key))
                {
                    string prefix = GetSectionKeyPrefixForCurrentSelection(d.Section);
                    if (string.IsNullOrEmpty(prefix)) return false;
                    if (!d.Key.StartsWith(prefix, StringComparison.Ordinal)) return false;
                }
            }
            if (!IsTierVisible(d)) return false;
            if (_rowPredicates.TryGetValue(d.Key, out var pred) && pred.VisibleWhen != null)
                return pred.VisibleWhen(_settings);
            return true;
        }



        private bool IsRowEnabled(SettingDescriptor d)
        {
            if (_rowPredicates.TryGetValue(d.Key, out var pred) && pred.EnabledWhen != null)
                return pred.EnabledWhen(_settings);
            return true;
        }

        private void DrawSettingsSections()
        {

            string[] sections = VisibleSections().ToArray();
            foreach (string section in sections)
            {





                if (section == SettingsRegistry.SectionDecodeTuning)
                {
                    DrawDecodeTuningSection();
                    continue;
                }



                var visible = RowsForSection(section)
                    .Where(IsRowVisible)
                    .ToList();
                if (visible.Count == 0)
                {






                    if (_sectionGates.TryGetValue(section, out var gate)
                        && gate.Mode == SectionGateMode.ShowDisabledWhenEmpty
                        && !string.IsNullOrEmpty(gate.DisabledInfoMessage))
                    {
                        DrawDisabledSectionPlaceholder(section, gate.DisabledInfoMessage);
                    }
                    continue;
                }






                bool expanded = _sectionExpanded.TryGetValue(section, out var v) ? v : true;






                IList<SettingDescriptor> rendered =
                    section == SettingsRegistry.SectionMidSilence ? OrderRows(visible, MidSilenceKeyOrder)
                    : section == SettingsRegistry.SectionIpu ? OrderRows(visible, PausesKeyOrder)
                    : section == SettingsRegistry.SectionLanguageTuning ? OrderRows(visible, LanguageTuningKeyOrder)
                    : visible;



                Rect sectionStart = GUILayoutUtility.GetRect(0f, 0f, GUILayout.ExpandWidth(true));
                if (Event.current.type == EventType.Repaint) RecordSectionTop(section, sectionStart.y);

                FaceCueEditorDrawers.Section(section, ref expanded, () =>
                {




                    var rows = new List<SettingDescriptor>(rendered);




                    for (int g = 0; g < rows.Count;)
                    {
                        string group = GroupOf(rows[g]);
                        int groupEnd = g;
                        while (groupEnd < rows.Count && GroupOf(rows[groupEnd]) == group) groupEnd++;

                        if (group != null) DrawSubgroupHeader(group);

                        for (int i = g; i < groupEnd;)
                        {
                            string subgroup = SubgroupOf(rows[i]);
                            int runEnd = i;
                            while (runEnd < groupEnd && SubgroupOf(rows[runEnd]) == subgroup) runEnd++;
                            int from = i, to = runEnd;

                            if (subgroup != null && FoldableSubgroups.Contains(subgroup))
                            {
                                string foldKey = section + "/" + subgroup;
                                bool open = _sectionExpanded.TryGetValue(foldKey, out var e) && e;
                                FaceCueEditorDrawers.Title(subgroup, null,
                                    () => DrawRowRange(rows, from, to),
                                    ref open, withLine: false, nested: true);
                                _sectionExpanded[foldKey] = open;
                            }
                            else
                            {
                                if (subgroup != null) DrawSubgroupHeader(subgroup);
                                DrawRowRange(rows, from, to);
                            }

                            i = runEnd;
                        }

                        g = groupEnd;
                    }
                }, helpKey: SectionHelpKey(section));
                _sectionExpanded[section] = expanded;
            }
        }








        private void DrawDecodeTuningSection()
        {
            string rec = EffectiveRecognizerId();
            if (!RecognizerCatalog.TryGetByName(rec, out var entry) || entry == null)
                return;

            string lang = CurrentDecodeDisplayLanguage();
            var tags = DecodeEnvBridge.BuildTags(entry, lang);
            var prov = DecodeEnvBridge.ResolveForDisplay(entry, lang, _decodeOverrides);
            bool isFree = string.Equals(entry.Decode, "free", StringComparison.Ordinal);
            bool modeLocked = _decodeModeHeuristicLocked.Contains(rec);
            GapMode mode = prov.Values.Mode;

            bool expanded = _sectionExpanded.TryGetValue(
                SettingsRegistry.SectionDecodeTuning, out var v) ? v : true;

            FaceCueEditorDrawers.Section(SettingsRegistry.SectionDecodeTuning, ref expanded, () =>
            {


                foreach (var f in _decodeLintFindings)
                {
                    EditorGUILayout.HelpBox(f.Message,
                        f.Severity == DecodeLintSeverity.Error ? MessageType.Error : MessageType.Warning);
                }

                DrawSubgroupHeader("Recognizer Gap Handling");
                DrawDecodeModeRow(prov, tags, rec, modeLocked);


                if (mode == GapMode.Heuristic)
                {
                    DrawDecodeDoubleRow("Gap Threshold (ms)", "SHORTEST_REAL_GAP_MS",
                        prov.Values.ShortestRealGapMs, prov, tags, rec, SettingTier.Basic,
                        "Gaps shorter than this fold into the neighbouring phoneme. Only used by Retain Gaps: Above Threshold.");
                    DrawDecodeBoolRow("Trim Gaps To Silence", "GAP_TRIM_TO_SILENCE",
                        prov.Values.GapTrimToSilence, prov, tags, rec, SettingTier.Basic,
                        "Keeps only the silent part of each gap as a pause.\n\n" +
                        "The mouth stays with a held sound until the voice actually stops, and a gap with no " +
                        "real silence in it closes. Only used by Retain Gaps: Above Threshold.");
                }


                if (isFree && IsTierVisible(SettingTier.Expert))
                {
                    DrawSubgroupHeader("Free Decode Refinements");
                    DrawDecodeBoolRow("Blank Merge Embedded Only", "BLANK_MERGE_EMBEDDED_ONLY",
                        prov.Values.BlankMergeEmbeddedOnly, prov, tags, rec, SettingTier.Expert,
                        "Only merge blank stretches that sit between real phonemes, never the run at the start or the end.");
                    DrawDecodeDoubleRow("Runner-Up Margin", "RUNNER_UP_MARGIN_NATS",
                        prov.Values.RunnerUpMarginNats, prov, tags, rec, SettingTier.Expert,
                        "Use the second-best phoneme when it scores within this much of the best one.");
                    DrawDecodeIntRow("Smooth Window", "SMOOTH_WINDOW_FRAMES",
                        prov.Values.SmoothWindowFrames, prov, tags, rec, SettingTier.Expert,
                        "How much the model's scores are smoothed before the best phoneme is picked. 0 turns it off.");
                }
            }, helpKey: SectionHelpKey(SettingsRegistry.SectionDecodeTuning));
            _sectionExpanded[SettingsRegistry.SectionDecodeTuning] = expanded;
        }





        private string CurrentDecodeDisplayLanguage()
        {
            int idx = _languageIndex;
            if (idx < 0 || idx >= BakerLanguageRegistry.Codes.Length) return null;
            return BakerLanguageRegistry.Codes[idx];
        }






        private static readonly IReadOnlyList<EnumSegment> GapModeSegments = new[]
        {
            new EnumSegment((int)GapMode.FillAllGaps, "Never"),
            new EnumSegment((int)GapMode.KeepAllGaps, "Always"),
            new EnumSegment((int)GapMode.Heuristic, "Above Threshold"),
        };

        private void DrawDecodeModeRow(
            ResolvedDecodeKnobsWithProvenance prov, DecodeTags tags, string rec, bool locked)
        {
            EditorGUILayout.BeginHorizontal();
            try
            {
                using (new EditorGUI.DisabledScope(locked))
                {
                    FaceCueDrawers.EnumDropdownField(
                        "Retain Gaps", typeof(GapMode), GapModeSegments,
                        () => prov.Values.Mode,
                        val =>
                        {
                            var picked = (GapMode)val;
                            if (picked == prov.Values.Mode) return;
                            CommitDecodeKnob("GAP_MODE", DecodeScopeResolver.ModeToEnv(picked), tags, rec);
                        },
                        DecodeRowTier("GAP_MODE", SettingTier.Basic),
                        tooltip: "What happens to a silent gap between phonemes.\n\n" +
                            "Never: every gap is merged into the neighbouring phoneme.\n" +
                            "Always: every gap is kept as a pause.\n" +
                            "Above Threshold: only gaps longer than the Gap Threshold are kept.");
                }
                DrawDecodeRevertButton("GAP_MODE", prov, rec);
            }
            finally { EditorGUILayout.EndHorizontal(); }
        }

        private void DrawDecodeDoubleRow(string label, string knob, double current,
            ResolvedDecodeKnobsWithProvenance prov, DecodeTags tags, string rec, SettingTier tier, string tooltip)
        {
            EditorGUILayout.BeginHorizontal();
            try
            {
                FaceCueDrawers.Field<float>(label,
                    () => (float)current,
                    val =>
                    {
                        double next = Math.Max(0.0, val);
                        if (Mathf.Approximately((float)next, (float)current)) return;
                        CommitDecodeKnob(knob, next, tags, rec);
                    },
                    DecodeRowTier(knob, tier), tooltip: tooltip);
                DrawDecodeRevertButton(knob, prov, rec);
            }
            finally { EditorGUILayout.EndHorizontal(); }
        }

        private void DrawDecodeIntRow(string label, string knob, int current,
            ResolvedDecodeKnobsWithProvenance prov, DecodeTags tags, string rec, SettingTier tier, string tooltip)
        {
            EditorGUILayout.BeginHorizontal();
            try
            {
                FaceCueDrawers.Field<int>(label,
                    () => current,
                    val =>
                    {
                        int next = Math.Max(0, val);
                        if (next == current) return;
                        CommitDecodeKnob(knob, next, tags, rec);
                    },
                    DecodeRowTier(knob, tier), tooltip: tooltip);
                DrawDecodeRevertButton(knob, prov, rec);
            }
            finally { EditorGUILayout.EndHorizontal(); }
        }

        private void DrawDecodeBoolRow(string label, string knob, bool current,
            ResolvedDecodeKnobsWithProvenance prov, DecodeTags tags, string rec, SettingTier tier, string tooltip)
        {
            EditorGUILayout.BeginHorizontal();
            try
            {
                FaceCueDrawers.Field<bool>(label,
                    () => current,
                    val =>
                    {
                        if (val == current) return;
                        CommitDecodeKnob(knob, val, tags, rec);
                    },
                    DecodeRowTier(knob, tier), tooltip: tooltip);
                DrawDecodeRevertButton(knob, prov, rec);
            }
            finally { EditorGUILayout.EndHorizontal(); }
        }



        [RenversOudVolute(nameof(_eponychiumSoleraGraticule))] private const string s_tenneSkein = "The shipped binaries are not to be decompiled or studied for their source.";
        private void CommitDecodeKnob(string knob, object value, DecodeTags tags, string rec)
        {
            var scope = new DecodeScope { Name = rec };
            _decodeOverrides = DecodeOverrideEditing.SetKnob(_decodeOverrides, scope, knob, value, tags);
            SaveSidecar();
            RecomputeDecodeLint();
        }




        private DecodeScope GoverningUserScope(string knob, ResolvedDecodeKnobsWithProvenance prov)
        {
            if (!prov.Sources.TryGetValue(knob, out var winning) || winning == null) return null;
            foreach (var o in _decodeOverrides)
                if (o.Knob == knob && o.Scope == winning) return winning;
            return null;
        }




        private void DrawDecodeRevertButton(string knob, ResolvedDecodeKnobsWithProvenance prov, string rec)
        {
            DecodeScope userScope = GoverningUserScope(knob, prov);
            using (new EditorGUI.DisabledScope(userScope == null))
            {
                var content = new GUIContent("↺", userScope == null
                    ? "No override to revert. This row is showing the shipped value."
                    : RevertScopeTooltip(userScope));
                FaceCueDrawers.SquareButton(content, () =>
                {
                    if (userScope == null) return;
                    _decodeOverrides = DecodeOverrideEditing.RemoveKnob(_decodeOverrides, userScope, knob);
                    SaveSidecar();
                    RecomputeDecodeLint();
                }, verticalGutter: FaceCueDrawers.RowVerticalPadding);
            }
        }

        private static string RevertScopeTooltip(DecodeScope scope)
        {
            if (scope.Name != null) return "Revert this recognizer only.";
            if (scope.Language != null) return "Revert this language, affects every recognizer that bakes it.";
            if (scope.ModelPack != null) return "Revert this model family, affects every recognizer on it.";
            return "Revert the value shared by every recognizer.";
        }





        private void DrawDisabledSectionPlaceholder(string section, string infoMessage)
        {
            bool expanded = _sectionExpanded.TryGetValue(section, out var v) ? v : true;
            FaceCueEditorDrawers.Section(section, ref expanded, () =>
            {
                EditorGUILayout.HelpBox(infoMessage, MessageType.Info);
            }, helpKey: SectionHelpKey(section));
            _sectionExpanded[section] = expanded;
        }




        private static readonly string[] MidSilenceKeyOrder =
        {
            "MID_SILENCE_VAD_ENABLED",
            "MID_SILENCE_RMS_ENABLED",
            "MID_SILENCE_COMBINATION_MODE",
            "MID_SILENCE_INTENSITY_FIX_MODE",
            "MID_SILENCE_MIN_CUE_DURATION_MS",
            "MID_SILENCE_RMS_RATIO",
            "MID_SILENCE_RMS_MIN_FRAMES_MS",
            "MID_SILENCE_VAD_MIN_UNVOICED_MS",
        };



        private static IList<SettingDescriptor> OrderRows(IList<SettingDescriptor> rows, string[] keyOrder)
        {
            var byKey = new Dictionary<string, SettingDescriptor>(rows.Count, StringComparer.Ordinal);
            foreach (var d in rows) byKey[d.Key] = d;
            var ordered = new List<SettingDescriptor>(rows.Count);
            foreach (var key in keyOrder)
            {
                if (byKey.TryGetValue(key, out var d))
                {
                    ordered.Add(d);
                    byKey.Remove(key);
                }
            }
            foreach (var d in rows)
                if (byKey.ContainsKey(d.Key))
                    ordered.Add(d);
            return ordered;
        }





        private static string GroupOf(SettingDescriptor d) =>
            _rowGroups.TryGetValue(d.Key, out var g) ? g : null;


        private static string SubgroupOf(SettingDescriptor d) =>
            _rowSubgroups.TryGetValue(d.Key, out var sg) ? sg : null;



        private void DrawRowRange(List<SettingDescriptor> rows, int from, int to)
        {
            for (int i = from; i < to; i++)
            {
                using (new EditorGUI.DisabledScope(!IsRowEnabled(rows[i])))
                {
                    DrawDescriptorRow(rows[i]);
                }
            }
        }

        private static void DrawSubgroupHeader(string title)
        {
            FaceCueEditorDrawers.Title(title, withLine: false, nested: true);
        }

        private bool IsTierVisible(SettingDescriptor d) => IsTierVisible(d.Tier);

        private bool IsTierVisible(SettingTier tier)
        {
            switch (tier)
            {
                case SettingTier.Basic: return true;
                case SettingTier.Advanced: return _showAdvanced;
                case SettingTier.Expert: return _showExpert;
                default: return false;
            }
        }



        private void DrawDescriptorRow(SettingDescriptor d)
        {
            switch (d)
            {
                case BoolSetting b: DrawBoolRow(b); break;
                case IntSetting i: DrawIntRow(i); break;
                case DoubleSetting dn: DrawDoubleRow(dn); break;
                case StringSetting s: DrawStringRow(s); break;
                case EnumSetting en: DrawEnumRow(en); break;
                case ClassFloorsSetting cf: DrawClassFloorsRow(cf); break;
                case StringMapSetting sm when sm.Key == "TAG_DIALECTS": DrawTagDialectRows(sm); break;
                default:
                    EditorGUILayout.LabelField(d.Label, $"<unknown descriptor: {d.GetType().Name}>");
                    break;
            }
        }












        private void DrawBoolRow(BoolSetting b)
        {
            EditorGUILayout.BeginHorizontal();
            try
            {
                FaceCueDrawers.Field<bool>(
                    b.Label,
                    () => b.Get(_settings),
                    v =>
                    {
                        if (v == b.Get(_settings)) return;
                        b.Set(_settings, v);
                        SaveSidecar();
                    },
                    RowTier(b),
                    tooltip: b.Description);
                DrawTrailingResetButton(b);
            }
            finally { EditorGUILayout.EndHorizontal(); }
        }

        private void DrawIntRow(IntSetting i)
        {



            float? rMin = i.Minimum.HasValue ? (float?)i.Minimum.Value : null;
            float? rMax = i.Maximum.HasValue ? (float?)i.Maximum.Value : null;

            EditorGUILayout.BeginHorizontal();
            try
            {
                FaceCueDrawers.Field<int>(
                    i.Label,
                    () => i.Get(_settings),
                    v =>
                    {
                        if (i.Minimum.HasValue) v = Math.Max(v, i.Minimum.Value);
                        if (i.Maximum.HasValue) v = Math.Min(v, i.Maximum.Value);
                        if (v == i.Get(_settings)) return;
                        i.Set(_settings, v);
                        SaveSidecar();
                    },
                    RowTier(i),
                    tooltip: i.Description,
                    rangeMin: rMin, rangeMax: rMax);
                DrawTrailingResetButton(i);
            }
            finally { EditorGUILayout.EndHorizontal(); }
        }

        private void DrawDoubleRow(DoubleSetting dn)
        {




            float? rMin = dn.Minimum.HasValue ? (float?)(float)dn.Minimum.Value : null;
            float? rMax = dn.Maximum.HasValue ? (float?)(float)dn.Maximum.Value : null;

            EditorGUILayout.BeginHorizontal();
            try
            {
                FaceCueDrawers.Field<float>(
                    dn.Label,
                    () => (float)dn.Get(_settings),
                    v =>
                    {
                        double next = v;
                        if (dn.Minimum.HasValue) next = Math.Max(next, dn.Minimum.Value);
                        if (dn.Maximum.HasValue) next = Math.Min(next, dn.Maximum.Value);
                        if (Mathf.Approximately((float)next, (float)dn.Get(_settings))) return;
                        dn.Set(_settings, next);
                        SaveSidecar();
                    },
                    RowTier(dn),
                    tooltip: dn.Description,
                    rangeMin: rMin, rangeMax: rMax);
                DrawTrailingResetButton(dn);
            }
            finally { EditorGUILayout.EndHorizontal(); }
        }

        private void DrawStringRow(StringSetting s)
        {
            EditorGUILayout.BeginHorizontal();
            try
            {
                FaceCueDrawers.Field<string>(
                    s.Label,
                    () => s.Get(_settings),
                    v =>
                    {
                        if (string.Equals(v, s.Get(_settings), StringComparison.Ordinal)) return;
                        s.Set(_settings, v);
                        SaveSidecar();
                    },
                    RowTier(s),
                    tooltip: s.Description);
                DrawTrailingResetButton(s);
            }
            finally { EditorGUILayout.EndHorizontal(); }
        }









        private void DrawEnumRow(EnumSetting en)
        {
            EditorGUILayout.BeginHorizontal();
            try
            {
                var segments = ResolveEnumSegments(en);
                FaceCueDrawers.EnumDropdownField(en.Label, en.EnumType,
                    segments,
                    () => en.Get(_settings),
                    v =>
                    {
                        if (Equals(v, en.Get(_settings))) return;
                        en.Set(_settings, v);
                        SaveSidecar();
                    },
                    RowTier(en),
                    tooltip: en.Description);
                DrawTrailingResetButton(en);
            }
            finally { EditorGUILayout.EndHorizontal(); }
        }



        private void DrawClassFloorsRow(ClassFloorsSetting cf)
        {
            FaceCueDrawers.Title(cf.Label, cf.Description, withLine: false, nested: true);
            var dict = cf.Get(_settings);
            FieldTier rowTier = RowTier(cf);

            foreach (var group in ClassFloorGroups)
            {
                bool expanded = GetClassFloorGroupExpanded(group.Title);
                FaceCueDrawers.Section(group.Title, ref expanded, () =>
                {
                    foreach (var key in group.Keys)
                    {
                        if (!dict.ContainsKey(key)) continue;
                        string capturedKey = key;
                        string className = PhonemeClassNaming.DisplayName(capturedKey);
                        FaceCueDrawers.Field<float>(
                            className,
                            () => (float)dict[capturedKey],
                            v =>
                            {
                                v = Mathf.Clamp(v, 0f, 1f);
                                if (Mathf.Approximately(v, (float)dict[capturedKey])) return;
                                dict[capturedKey] = v;
                                SaveSidecar();
                            },
                            rowTier,
                            tooltip: "The lowest loudness given to " + className + " phonemes, from 0 to 1. " +
                                "A quieter one is lifted to it, so its mouth shape stays visible.\n\n" +
                                "Zero leaves them as they were measured.");
                    }
                }, nested: true);
                SetClassFloorGroupExpanded(group.Title, expanded);
            }

            EditorGUILayout.BeginHorizontal();
            try
            {
                GUILayout.FlexibleSpace();
                FaceCueDrawers.Button(
                    new GUIContent("Reset Floors",
                        "Reset every per-class floor to its shipped value."),
                    () => { cf.ResetToDefault(_settings); SaveSidecar(); },
                    width: 110f);
            }
            finally { EditorGUILayout.EndHorizontal(); }
        }





        private void DrawTagDialectRows(StringMapSetting sm)
        {
            IDictionary<string, string> map = sm.Get(_settings);
            FieldTier tier = RowTier(sm);

            foreach (var language in BakerLanguageRegistry.Languages)
            {
                var variants = DialectCatalog.Variants(language.Code);
                if (variants.Names == null || variants.Names.Count == 0) continue;

                string code = language.Code;
                string name = LanguageNameOnly(language.Label);
                string[] labels = variants.Names.ToArray();
                string fallback = variants.Default ?? labels[0];
                string current = map.TryGetValue(code, out string picked)
                    && DialectCatalog.TryMatchVariant(code, picked, out string matched)
                        ? matched : fallback;
                int index = Mathf.Max(0, Array.IndexOf(labels, current));

                EditorGUILayout.BeginHorizontal();
                try
                {
                    using (new EditorGUI.DisabledScope(labels.Length < 2))
                    {
                        FaceCueDrawers.IntDropdownField(name, labels,
                            () => index,
                            v =>
                            {
                                string next = labels[Mathf.Clamp(v, 0, labels.Length - 1)];
                                bool stored = map.TryGetValue(code, out string held);
                                if (next == fallback ? !stored : held == next) return;
                                if (next == fallback) map.Remove(code);
                                else map[code] = next;
                                SaveSidecar();
                            },
                            tier,
                            tooltip: TagDialectTooltip(code, name, labels),
                            selectionKey: "FCD:bakerSettings:tagDialect:" + code);
                    }

                    using (new EditorGUI.DisabledScope(!map.ContainsKey(code)))
                    {
                        FaceCueDrawers.SquareButton(
                            ResetButtonContent,
                            () => { if (map.Remove(code)) SaveSidecar(); },
                            verticalGutter: FaceCueDrawers.RowVerticalPadding);
                    }
                }
                finally { EditorGUILayout.EndHorizontal(); }
            }
        }


        private static string LanguageNameOnly(string label)
        {
            int bracket = label.IndexOf(" (", StringComparison.Ordinal);
            return bracket > 0 ? label.Substring(0, bracket) : label;
        }



        private static string TagDialectTooltip(string code, string language, string[] dialects)
        {
            if (dialects.Length == 1)
                return "A passage tagged in " + language + " is read in the " + dialects[0] + " dialect, the " +
                       "only one offered for " + language + ".";

            return "The dialect a passage tagged in " + language + " is spoken in, when the clip is in " +
                   "another language and the tag doesn't name one.\n\n" +
                   "The mouth follows it when Handling, under Language Spans in the Recognizer section, is " +
                   "on Per Language. " +
                   (code == "es" ? "Caribbean also changes how the passage's yes-or-no questions are read. " : "") +
                   "In a " + language + " clip, a " + language + " tag that names no dialect takes the one " +
                   "picked beside Language instead.";
        }


        private readonly struct ClassFloorGroup
        {
            public readonly string Title;
            public readonly string[] Keys;
            public ClassFloorGroup(string title, params string[] keys)
            { Title = title; Keys = keys; }
        }



        private static readonly ClassFloorGroup[] ClassFloorGroups =
        {
            new ClassFloorGroup("Stops & Closures", "bilabial_stop", "alveolar_stop", "retroflex"),
            new ClassFloorGroup("Nasals", "bilabial_nasal", "alveolar_nasal", "palatal_nasal", "velar_nasal"),
            new ClassFloorGroup("Fricatives & Affricates",
                "labiodental", "dental", "alveolar_fricative", "postalveolar", "affricate"),
            new ClassFloorGroup("Liquids & Glides",
                "lateral_approximant", "palatal_lateral", "tap", "trill", "rhotic_approximant", "labiovelar"),
            new ClassFloorGroup("Other Consonants", "palatal_dorsal", "velar", "uvular", "glottal"),
            new ClassFloorGroup("Vowels",
                "open_central_vowel", "front_vowel", "mid_central_vowel", "close_unrounded_vowel", "schwa",
                "apical_alveolar_vowel", "apical_retroflex_vowel"),
            new ClassFloorGroup("Rounded Vowels", "rounded_close", "rounded_mid", "rounded_front"),
        };

        private static string ClassFloorGroupKey(string title) =>
            $"Firecrest.FaceCue.Baker.ClassFloorGroup.{title}";
        private static bool GetClassFloorGroupExpanded(string title) =>
            EditorPrefs.GetBool(ClassFloorGroupKey(title), true);
        private static void SetClassFloorGroupExpanded(string title, bool expanded) =>
            EditorPrefs.SetBool(ClassFloorGroupKey(title), expanded);



        private static readonly GUIContent ResetButtonContent =
            new GUIContent("↺", "Reset to default");

        private void ResetSetting(SettingDescriptor d)
        {


            if (!d.ShouldEmit(_settings)) return;
            d.ResetToDefault(_settings);
            SaveSidecar();
        }







        private void DrawTrailingResetButton(SettingDescriptor d)
        {
            using (new EditorGUI.DisabledScope(!d.ShouldEmit(_settings)))
            {
                FaceCueDrawers.SquareButton(
                    ResetButtonContent,
                    () => ResetSetting(d),
                    verticalGutter: FaceCueDrawers.RowVerticalPadding);
            }
        }



        private static IReadOnlyList<EnumSegment> ResolveEnumSegments(EnumSetting en)
        {
            if (en.Key == "MID_SILENCE_COMBINATION_MODE")
            {




                return _midCombinationModeSegments ??= BuildMidCombinationModeSegments();
            }
            if (en.Key == "CONFIDENCE_AGGREGATION")
            {



                return _confidenceAggregationSegments ??= BuildConfidenceAggregationSegments();
            }
            if (en.Key.EndsWith("_GAP_MODE", StringComparison.Ordinal))
            {


                return _gapModeSegments ??= BuildGapModeSegments();
            }



            switch (en.Key)
            {

                case "INTENSITY_SOURCE":
                    return RelabelledSegments(en, n => n switch
                    {
                        nameof(Firecrest.Systems.FaceCue.Sentis.Polish.IntensitySource.Rms) => "Average Level",
                        nameof(Firecrest.Systems.FaceCue.Sentis.Polish.IntensitySource.LibrosaEnergy) => "Smoothed Level",
                        nameof(Firecrest.Systems.FaceCue.Sentis.Polish.IntensitySource.AWeightedRms) => "Ear-Weighted Average",
                        nameof(Firecrest.Systems.FaceCue.Sentis.Polish.IntensitySource.AWeightedLibrosa) => "Ear-Weighted Smoothed",
                        _ => EnumLabelize(n),
                    });
                case "LIMITER_SHAPE":
                    return RelabelledSegments(en, n =>
                        n == nameof(Firecrest.Systems.FaceCue.Sentis.Preprocess.Loudnorm.LimiterShape.FfmpegFeedforward)
                            ? "Look-Ahead" : EnumLabelize(n));
                case "PROMINENCE_FALLBACK_ACOUSTIC_FEATURE":
                    return RelabelledSegments(en, n =>
                        n == nameof(ProminenceFallbackAcousticFeature.F0) ? "Pitch" : EnumLabelize(n));
                case "PROMINENCE_HF_BAND_MODE":
                    return RelabelledSegments(en, n =>
                        n == nameof(HfBandMode.NyquistAdaptive) ? "Adaptive" : EnumLabelize(n));
                case "LAUGH_DETECTION":

                    return RelabelledSegments(en, n =>
                        n == nameof(Firecrest.Systems.FaceCue.Sentis.Input.LaughDetection.Transcript)
                            ? "Tags & Transcript" : EnumLabelize(n));
                case "HUM_DETECTION":
                    return RelabelledSegments(en, n =>
                        n == nameof(Firecrest.Systems.FaceCue.Sentis.Input.HumDetection.Transcript)
                            ? "Tags & Transcript" : EnumLabelize(n));
                case "BRACKETS_SQUARE":
                case "BRACKETS_ROUND":
                case "BRACKETS_ASTERISK":
                    return RelabelledSegments(en, n => n switch
                    {
                        nameof(Firecrest.Systems.FaceCue.Sentis.Input.BracketHandling.None) => "Read as Words",
                        nameof(Firecrest.Systems.FaceCue.Sentis.Input.BracketHandling.Trim) => "Remove",
                        _ => EnumLabelize(n),
                    });
                case "CLOSURE_ATTRIBUTION_MODE":


                    return RelabelledSegments(en, n =>
                        n == nameof(ClosureAttributionMode.ForceOn) ? null : EnumLabelize(n));
            }
            return BuildEnumSegments(en.EnumType);
        }

        private static readonly Dictionary<string, IReadOnlyList<EnumSegment>> _relabelledSegments =
            new Dictionary<string, IReadOnlyList<EnumSegment>>(StringComparer.Ordinal);


        private static IReadOnlyList<EnumSegment> RelabelledSegments(EnumSetting en, Func<string, string> label)
        {
            if (_relabelledSegments.TryGetValue(en.Key, out var cached)) return cached;
            var names = Enum.GetNames(en.EnumType);
            var segs = new List<EnumSegment>(names.Length);
            for (int i = 0; i < names.Length; i++)
            {
                string text = label(names[i]);
                if (text != null) segs.Add(new EnumSegment(i, text));
            }
            _relabelledSegments[en.Key] = segs;
            return segs;
        }

        private static IReadOnlyList<EnumSegment> _gapModeSegments;
        private static IReadOnlyList<EnumSegment> BuildGapModeSegments()
        {
            var names = Enum.GetNames(typeof(GapMode));
            var segs = new EnumSegment[names.Length];
            for (int i = 0; i < names.Length; i++)
            {
                string label = names[i] switch
                {
                    nameof(GapMode.Heuristic) => "Above Threshold",
                    nameof(GapMode.KeepAllGaps) => "Always",
                    nameof(GapMode.FillAllGaps) => "Never",
                    _ => EnumLabelize(names[i]),
                };
                segs[i] = new EnumSegment(i, label);
            }
            return segs;
        }

        private static IReadOnlyList<EnumSegment> _confidenceAggregationSegments;
        private static IReadOnlyList<EnumSegment> BuildConfidenceAggregationSegments()
        {
            var enumType = typeof(ConfidenceAggregation);
            var names = Enum.GetNames(enumType);
            var segs = new EnumSegment[names.Length];
            for (int i = 0; i < names.Length; i++)
            {
                string n = names[i];
                string label = n switch
                {
                    nameof(ConfidenceAggregation.SoftmaxProb) => "Softmax Probability",
                    _ => EnumLabelize(n),
                };
                segs[i] = new EnumSegment(i, label);
            }
            return segs;
        }

        private static IReadOnlyList<EnumSegment> _midCombinationModeSegments;
        private static IReadOnlyList<EnumSegment> BuildMidCombinationModeSegments()
        {




            var enumType = typeof(MidSilenceCombinationMode);
            var names = Enum.GetNames(enumType);
            var segs = new List<EnumSegment>(2);
            for (int i = 0; i < names.Length; i++)
            {
                string n = names[i];
                if (n == nameof(MidSilenceCombinationMode.And))
                    segs.Add(new EnumSegment(i, "AND"));
                else if (n == nameof(MidSilenceCombinationMode.Or))
                    segs.Add(new EnumSegment(i, "OR"));
            }
            return segs;
        }



        internal static FieldTier MapTier(SettingTier tier) => tier switch
        {
            SettingTier.Basic => FieldTier.Basic,
            SettingTier.Advanced => FieldTier.Advanced,
            SettingTier.Expert => FieldTier.Expert,
            _ => FieldTier.Basic,
        };



        private static FieldTier RowTier(SettingDescriptor d)
            => Firecrest.Systems.FaceCue.Editor.FaceCueVisibility.IsBakerSettingWithheld(ResolveSection(d.Section), d.Key)
                ? FieldTier.DevOnly
                : MapTier(d.Tier);


        private static FieldTier DecodeRowTier(string knob, SettingTier tier)
            => Firecrest.Systems.FaceCue.Editor.FaceCueVisibility.IsBakerSettingWithheld(SettingsRegistry.SectionDecodeTuning, knob)
                ? FieldTier.DevOnly
                : MapTier(tier);




        private static readonly Dictionary<Type, IReadOnlyList<EnumSegment>> _enumSegmentCache
            = new Dictionary<Type, IReadOnlyList<EnumSegment>>();

        internal static IReadOnlyList<EnumSegment> BuildEnumSegments(Type enumType)
        {
            if (_enumSegmentCache.TryGetValue(enumType, out var cached)) return cached;
            var names = Enum.GetNames(enumType);
            var segs = new EnumSegment[names.Length];
            for (int i = 0; i < names.Length; i++)
                segs[i] = new EnumSegment(i, EnumLabelize(names[i]));
            _enumSegmentCache[enumType] = segs;
            return segs;
        }













        internal static string EnumLabelize(string memberName)
        {
            if (string.IsNullOrEmpty(memberName)) return memberName;



            var normalized = new StringBuilder(memberName.Length + 4);
            for (int i = 0; i < memberName.Length; i++)
            {
                char ch = memberName[i];
                if (i > 0 && char.IsUpper(ch)
                    && (char.IsLower(memberName[i - 1])
                     || (i + 1 < memberName.Length && char.IsLower(memberName[i + 1])
                         && memberName[i - 1] != '_')))
                {
                    normalized.Append('_');
                }
                normalized.Append(ch);
            }
            string[] tokens = normalized.ToString().Split('_');
            var sb = new StringBuilder(memberName.Length + 4);
            for (int i = 0; i < tokens.Length; i++)
            {
                string tok = tokens[i];
                if (tok.Length == 0) continue;
                if (sb.Length > 0) sb.Append(' ');

                bool isInteriorConnective = i > 0 && i < tokens.Length - 1
                    && (string.Equals(tok, "AND", StringComparison.OrdinalIgnoreCase)
                     || string.Equals(tok, "OR", StringComparison.OrdinalIgnoreCase));
                if (isInteriorConnective)
                {
                    sb.Append(tok.ToLowerInvariant());
                    continue;
                }

                sb.Append(char.ToUpperInvariant(tok[0]));
                for (int j = 1; j < tok.Length; j++)
                    sb.Append(char.ToLowerInvariant(tok[j]));
            }
            return sb.ToString();
        }



        private void OnExportSidecar()
        {
            string defaultDir = Path.GetDirectoryName(_sidecarPath) ?? Application.dataPath;
            string dest = EditorUtility.SaveFilePanel(
                "Export pipeline settings", defaultDir, "pipeline_settings.json", "json");
            if (string.IsNullOrEmpty(dest)) return;
            try
            {
                var existing = PipelineSettingsSidecar.Load(_sidecarPath);
                PipelineSettingsSidecar.Save(dest, _settings, existing.UnknownKeys, _decodeOverrides);
                FaceCueEditorDrawers.ShowInfoDialog("Export complete",
                    $"Settings exported to:\n{dest}");
            }
            catch (Exception ex)
            {
                FaceCueEditorDrawers.ShowInfoDialog("Export failed",
                    $"Could not write {dest}:\n{ex.Message}");
            }
        }

        private void OnImportSidecar()
        {
            string startDir = Path.GetDirectoryName(_sidecarPath) ?? Application.dataPath;
            string src = EditorUtility.OpenFilePanel(
                "Import pipeline settings", startDir, "json");
            if (string.IsNullOrEmpty(src)) return;

            FaceCueEditorDrawers.ShowConfirmDialog(
                "Replace Current Settings?",
                "This replaces your current settings with the ones in the imported file, " +
                "and your current overrides are discarded.\n\nProceed?",
                "Import", "Cancel",
                () =>
                {
                    try
                    {
                        var loaded = PipelineSettingsSidecar.Load(src);
                        _settings = loaded.Container;

                        _decodeOverrides = loaded.DecodeOverrides;
                        PipelineSettingsSidecar.Save(_sidecarPath, _settings, loaded.UnknownKeys, _decodeOverrides);
                        RecomputeDecodeLint();
                        AssetDatabase.Refresh();
                        _sidecarLoadError = null;
                        Repaint();
                        FaceCueEditorDrawers.ShowInfoDialog("Import complete",
                            $"Settings imported from:\n{src}");
                    }
                    catch (Exception ex)
                    {
                        FaceCueEditorDrawers.ShowInfoDialog("Import failed", ex.Message);
                    }
                },
                destructive: true);
        }

        private void OnResetAll()
        {
            FaceCueEditorDrawers.ShowConfirmDialog(
                "Reset All Settings",
                "Reset every setting to its default and delete the settings file?",
                "Reset", "Cancel",
                () =>
                {
                    _settings = new SettingsContainer();
                    foreach (var d in SettingsRegistry.All) d.ResetToDefault(_settings);

                    _decodeOverrides = Array.Empty<DecodeOverride>();
                    RecomputeDecodeLint();
                    PipelineSettingsSidecar.Delete(_sidecarPath);
                    AssetDatabase.Refresh();
                    Repaint();
                },
                destructive: true);
        }



        private static string MakeRelative(string absPath)
        {
            if (string.IsNullOrEmpty(absPath)) return "";
            string dataDir = Application.dataPath.Replace('\\', '/');
            string normalized = absPath.Replace('\\', '/');
            if (normalized.StartsWith(dataDir, StringComparison.OrdinalIgnoreCase))
            {
                return "Assets" + normalized.Substring(dataDir.Length);
            }
            return absPath;
        }
    }
}
#endif
