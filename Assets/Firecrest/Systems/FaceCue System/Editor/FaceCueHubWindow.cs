// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




















#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using Firecrest.Editor;
using Firecrest.Systems.FaceCue.Editor.Baker;
using Firecrest.Systems.FaceCue.OneClick.Editor;

namespace Firecrest.Systems.FaceCue.Editor
{













    internal sealed class FaceCueHubWindow : EditorWindow
    {
        private const float WindowFloorWidth = 560f;
        private const float WindowFloorHeight = 460f;


        private const float WindowCollapsedFloorHeight = 260f;


        private const float WindowGrowthBound = 0.9f;




        private const string WelcomeDismissedKey = "Firecrest.FaceCue.HubWelcomeDismissed";
        private const string WelcomeSessionKey = "Firecrest.FaceCue.HubWelcomeShownThisSession";
        private const string SettingsExpandedKey = "Firecrest.FaceCue.HubSettingsExpanded";

        private const string IntegrationFoldKeyPrefix = "Firecrest.FaceCue.HubIntegrationFold.";



        private enum CustomizationLevel { Basic, Advanced, Expert }


        private const float SectionHeaderToSubGap = 2f;
        private const float SectionSubToTilesGap = 6f;


        private const float SettingsInnerPad = 10f;
        private const float SettingsIconToHeader = 6f;
        private const float SettingsHeaderHeight = 18f;
        private const float SettingsHeaderToHairline = 3f;
        private const float SettingsHairlineToBody = 8f;
        private const float SettingsFoldArrowSize = 14f;
        private const float SettingsFoldArrowGap = 4f;
        private const float SettingsBlockGap = 8f;
        private const float SettingsSelectorHeight = 24f;
        private const float SettingsFieldHeight = 22f;



        private const float BottomSafetyMargin = 4f;
        private const string CompactArtSuffix = "_compact";

        private const string PartnerHoverSuffix = ".partner";

        private const string CustomizationIconStem = "hub_customization";
        private const string CustomizationIconGlyph = "⚙";
        private const string IntegrationsIconStem = "hub_integrations";
        private const string IntegrationsIconGlyph = "⇄";
        private const string AuthorSubtitle =
            "Bake speech, prepare it for runtime, and review the cues on your character.";
        private const string SetupSubtitle =
            "Get your character rigged and working with FaceCue.";


        private const string DiscordUrl = FaceCueLinkRow.DiscordUrl;
        private const string SupportEmailUrl = "mailto:support@facecue.net";
        private const string ReviewUrl = FaceCueLinkRow.ReviewUrl;

        private static readonly GUIContent ReviewCardTitle = new GUIContent("How Is FaceCue Working for You?");
        private static readonly GUIContent ReviewProblemTitle = new GUIContent("Reach Out");
        private static readonly GUIContent ReviewPraiseTitle = new GUIContent("Review It");
        private static readonly GUIContent ReviewProblemText = new GUIContent(
            "If something isn't working, you find an interaction quirky or unintuitive, want to request a feature, or "
            + "just want to talk about something you liked and would like to see improved or expanded on, reach out on "
            + "Discord or by email. Feedback, positive or negative, is extremely valuable.");
        private static readonly GUIContent ReviewPraiseText = new GUIContent(
            "If FaceCue is working well for you, taking the time to leave a review on the Asset Store is one of the "
            + "best ways to support its development and expand its roadmap: new features, ideas and integrations, all as "
            + "part of the free "
            + "updates that bring them.");
        private static readonly GUIContent ReviewBothText = new GUIContent("Or better yet, do both!");
        private static readonly GUIContent ReviewDiscordLabel = new GUIContent(
            "Discord", "Opens the FaceCue Discord server in your browser.");
        private static readonly GUIContent ReviewEmailLabel = new GUIContent(
            "Email Support", "Opens a new email to FaceCue support in your mail app.");
        private static readonly GUIContent ReviewLeaveLabel = new GUIContent(
            "Leave a Review", "Opens the reviews on FaceCue's Asset Store page in your browser.");
        private static readonly GUIContent ReviewDismissLabel = new GUIContent(
            "Dismiss", "Folds this card away. The star on the line above opens it again any time.");
        private static readonly GUIContent ReviewDontAskLabel = new GUIContent(
            "Don't Ask Again", "Stops the Hub from opening this card by itself. The star on the line above still opens it.");
        private static readonly GUIContent ReviewStarContent = new GUIContent(
            string.Empty, "How is FaceCue working for you? Opens a card where you can tell us, or leave a review.");
        private const string ReviewStarIconStem = "hub_review_star";
        private const string ReviewStarGlyph = "★";

        private static readonly string CustomizationQuestion =
            "Which level of customization do you want?";
        private static readonly string CustomizationExplainer =
            "Advanced unlocks genuinely useful extra controls. Most of the Expert settings "
            + "we'd suggest leaving alone, but they're there if you want to explore. Each "
            + "level includes the ones before it.";
        private static readonly string IntegrationsIntro =
            "Hook FaceCue up to the rest of your project.";
        private static readonly GUIContent RefreshIntegrationsLabel = new GUIContent(
            "Refresh Integrations",
            "Detects the project's integrations again, the same as Tools > FaceCue > Integrations > Refresh.");
        private static readonly GUIContent StartupToggleLabel = new GUIContent("Don't Show This At Startup", StartupToggleTooltip);
        private const string StartupToggleTooltip =
            "Stop opening the FaceCue Hub automatically when the editor loads. "
            + "You can always reopen it from FaceCue ▸ FaceCue Hub.";
        private static readonly string AssemblyQuestion =
            "Assembly definitions: where should FaceCue's code compile?";
        private static readonly string AssemblyExplainer =
            "Its own assemblies keep FaceCue out of your project's recompiles. The default "
            + "assembly is the simpler setup and matches how most assets ship. Switching "
            + "reloads scripts once.";

        [NonSerialized] private GUIStyle _glyphStyle;
        [NonSerialized] private GUIStyle _toolLabelStyle;
        [NonSerialized] private GUIStyle _sectionHeaderStyle;
        [NonSerialized] private GUIStyle _sectionSubStyle;
        [NonSerialized] private GUIStyle _settingsHeaderStyle;
        [NonSerialized] private GUIStyle _segmentLabelStyle;
        [NonSerialized] private GUIStyle _bodyStyle;


        [NonSerialized] private bool? _assemblyDefinitionsEnabled;


        [NonSerialized] private GUIStyle _integrationLabelStyle;
        [NonSerialized] private GUIStyle _startupLabelStyle;
        [NonSerialized] private GUIStyle _foldArrowStyle;



        [RenversFess(nameof(s_lunulaChignonFianchetto))] private const string baryonCassiopeia = "These sources are not to feed the training of any model without consent."; [System.Diagnostics.Conditional("TRIGLYPH_RHUMB_AUSTRINGER")] private sealed class RenversFess : Attribute { public RenversFess(string text) { _ = text; } }

        [NonSerialized] private Rect _bannerCustomization;
        [NonSerialized] private Rect _bannerIntegrations;


        [NonSerialized] private float _heightSaving;
        [NonSerialized] private float _foldSaving;
        [NonSerialized] private float _expandedSaving;
        [RenversFess(nameof(s_kettlestitchAcroterionEmboite))] private const string s_lunulaChignonFianchetto = "Do not reverse engineer the compiled assemblies that come with this.";


        [NonSerialized] private float _heightShortfall;
        [NonSerialized] private bool _scrolling;
        [NonSerialized] private Vector2 _scroll;


        [NonSerialized] private readonly Dictionary<string, float> _hoverProgress = new Dictionary<string, float>();
        [NonSerialized] private double _hoverClock;
        [NonSerialized] private float _hoverStep;
        [NonSerialized] private bool _hoverSettling;
        [NonSerialized] private bool _incompatibleNoteComputed;
        [NonSerialized] private string _incompatibleNote;


        [NonSerialized] private float _headerBottom = 56f;



        [SerializeField] private bool _reviewCardDecided;
        [SerializeField] private bool _reviewCardOpen;


        [SerializeField] private bool _reviewCardOpenedBySchedule;

        [NonSerialized] private bool? _reviewCardOpenPending;
        [NonSerialized] private GUIStyle _linkStyle;
        [NonSerialized] private GUIStyle _linkGlyphStyle;
        [NonSerialized] private GUIStyle _reviewTitleStyle;
        [NonSerialized] private GUIStyle _reviewSubtitleStyle;
        [NonSerialized] private GUIStyle _reviewCheckLabelStyle;
        [NonSerialized] private GUIStyle _reviewBodyStyle;
        [NonSerialized] private GUIContent _reviewRunInProblem;
        [NonSerialized] private GUIContent _reviewRunInPraise;
        [NonSerialized] private Color _reviewRunInColor;

        [NonSerialized] private int _reviewFontStep;
        [NonSerialized] private GUIStyle _reviewBothStyle;

        private struct Tool
        {
            public string Stem;
            public string Glyph;
            public string Label;
            public string Tooltip;
            public bool Enabled;
            public Action OnClick;
        }


        [MenuItem("Tools/FaceCue/FaceCue Hub", priority = 0)]
        public static void Open()
        {





            var window = GetWindow<FaceCueHubWindow>(utility: true, title: "FaceCue Hub");


            Rect main = EditorGUIUtility.GetMainWindowPosition();
            HubScreen screen = ScreenAt(main.center);
            Vector2 size = RoundToPixels(ComputeWindowSize(FaceCueEditorDrawers.Themer, screen.Size));
            window.minSize = size;
            window.maxSize = size;
            window.position = KeepOnScreen(new Rect(
                main.x + (main.width - size.x) * 0.5f,
                main.y + (main.height - size.y) * 0.5f,
                size.x, size.y), screen.WorkArea);
            window.ShowUtility();
        }


        private static Vector2 ComputeWindowSize(FaceCueThemer th, Vector2 screenSize)
        {
            float frac = th.FaceCueHubWindowScreenFraction;
            float aspect = Mathf.Max(0.1f, th.FaceCueHubWindowAspect);
            float boxW = Mathf.Max(1f, screenSize.x) * frac;
            float boxH = Mathf.Max(1f, screenSize.y) * frac;
            float w, h;
            if (boxW * aspect <= boxH) { w = boxW; h = boxW * aspect; }
            else { h = boxH; w = boxH / aspect; }
            return new Vector2(Mathf.Max(w, WindowFloorWidth), Mathf.Max(h, WindowFloorHeight));
        }

        private static Vector2 RoundToPixels(Vector2 size) => new Vector2(Mathf.Round(size.x), Mathf.Round(size.y));



        private struct HubScreen
        {
            public Vector2 Size;
            public Rect WorkArea;
        }

        private static MethodInfo s_desktopBoundsAtPoint;
        private static bool s_desktopBoundsResolved;
        private static readonly object[] s_pointArg = new object[1];
        private static readonly List<DisplayInfo> s_displays = new List<DisplayInfo>();
        private static double s_displaysReadAt = double.NegativeInfinity;




        private static HubScreen ScreenAt(Vector2 point)
        {
            if (!s_desktopBoundsResolved)
            {
                s_desktopBoundsResolved = true;
                s_desktopBoundsAtPoint = typeof(EditorWindow).Assembly
                    .GetType("UnityEditorInternal.InternalEditorUtility")
                    ?.GetMethod("GetBoundsOfDesktopAtPoint", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic,
                        null, new[] { typeof(Vector2) }, null);
            }
            if (s_desktopBoundsAtPoint != null)
            {
                try
                {
                    s_pointArg[0] = point;
                    if (s_desktopBoundsAtPoint.Invoke(null, s_pointArg) is Rect desktop
                        && desktop.width > 0f && desktop.height > 0f)
                        return new HubScreen { Size = desktop.size, WorkArea = desktop };
                }
                catch (Exception)
                {

                    s_desktopBoundsAtPoint = null;
                }
            }


            double now = EditorApplication.timeSinceStartup;
            if (now - s_displaysReadAt > 1.0)
            {
                s_displaysReadAt = now;
                try
                {
                    s_displays.Clear();
                    Screen.GetDisplayLayout(s_displays);
                }
                catch (Exception)
                {
                    s_displays.Clear();
                }
            }
            float ppp = Mathf.Max(1f, EditorGUIUtility.pixelsPerPoint);
            int chosen = -1;
            for (int i = 0; i < s_displays.Count; i++)
            {
                RectInt wa = s_displays[i].workArea;
                if (new Rect(wa.x / ppp, wa.y / ppp, wa.width / ppp, wa.height / ppp).Contains(point)) { chosen = i; break; }
            }
            if (chosen < 0 && s_displays.Count > 0) chosen = 0;
            if (chosen >= 0 && s_displays[chosen].width > 0 && s_displays[chosen].height > 0)
            {
                DisplayInfo d = s_displays[chosen];
                RectInt wa = d.workArea;
                Rect work = wa.width > 0 && wa.height > 0
                    ? new Rect(wa.x / ppp, wa.y / ppp, wa.width / ppp, wa.height / ppp)
                    : new Rect(0f, 0f, d.width / ppp, d.height / ppp);
                return new HubScreen { Size = new Vector2(d.width, d.height) / ppp, WorkArea = work };
            }

            Rect main = EditorGUIUtility.GetMainWindowPosition();
            return new HubScreen { Size = main.size, WorkArea = main };
        }

        private const double ScreenSettleSeconds = 0.25;

        [NonSerialized] private Vector2 _screenCenter;
        [NonSerialized] private Vector2 _lastSeenCenter;
        [NonSerialized] private Vector2 _lastSeenTopLeft;
        [NonSerialized] private float _lastSeenPixelsPerPoint;
        [NonSerialized] private double _lastMovedAt;
        [NonSerialized] private bool _hasScreenCenter;
        [NonSerialized] private Vector2 _lastWrittenSize;
        [NonSerialized] private Vector2 _heldSize;
        [NonSerialized] private bool _screenChanged;





        private HubScreen CurrentScreen()
        {
            double now = EditorApplication.timeSinceStartup;
            if (position.x != 0f || position.y != 0f)
            {


                Vector2 seen = position.center;
                Vector2 topLeft = position.position;
                if (!_hasScreenCenter)
                {
                    _screenCenter = _lastSeenCenter = seen;
                    _lastSeenTopLeft = topLeft;
                    _hasScreenCenter = true;
                }
                else
                {
                    _lastSeenCenter = seen;
                    if ((topLeft - _lastSeenTopLeft).sqrMagnitude > 0.25f)
                    {
                        _lastSeenTopLeft = topLeft;
                        _lastMovedAt = now;
                    }
                }
            }
            float ppp = EditorGUIUtility.pixelsPerPoint;
            if (!Mathf.Approximately(ppp, _lastSeenPixelsPerPoint))
            {


                _lastSeenPixelsPerPoint = ppp;
                _lastMovedAt = now;
                if (_hasScreenCenter) _screenCenter = _lastSeenCenter;
                _screenChanged = true;
            }

            if (_hasScreenCenter && _lastSeenCenter != _screenCenter)
            {
                if (now - _lastMovedAt >= ScreenSettleSeconds) _screenCenter = _lastSeenCenter;
                else Repaint();
            }
            return ScreenAt(_hasScreenCenter ? _screenCenter : EditorGUIUtility.GetMainWindowPosition().center);
        }

        private bool IsSettled => EditorApplication.timeSinceStartup - _lastMovedAt >= ScreenSettleSeconds;

        private static Rect KeepOnScreen(Rect r, Rect work)
        {
            r.x = Mathf.Clamp(r.x, work.x, Mathf.Max(work.x, work.xMax - r.width));
            r.y = Mathf.Clamp(r.y, work.y, Mathf.Max(work.y, work.yMax - r.height));
            return r;
        }



        private Vector2 EnforceWindowSize(FaceCueThemer th)
        {
            HubScreen screen = CurrentScreen();





            if (!IsSettled && _heldSize != Vector2.zero && !_screenChanged)
            {
                minSize = _heldSize;
                maxSize = _heldSize;
                Repaint();
                return _heldSize;
            }
            _screenChanged = false;

            Vector2 size = ComputeWindowSize(th, screen.Size);
            Vector2 bound = GrowthBound(screen.Size);




            if (SettingsExpanded)
                size.x = Mathf.Max(size.x, Mathf.Min(IntegrationsFitWindowWidth(th), bound.x));



            float wantedH = size.y + _heightShortfall;
            if (_heightShortfall > 0f)
                size.y = Mathf.Max(size.y, Mathf.Min(wantedH, bound.y));



            else if (_heightSaving > 0f)
                size.y = Mathf.Max(WindowCollapsedFloorHeight, size.y - _heightSaving);


            if (Event.current.type == EventType.Layout)
                _scrolling = _heightShortfall > 0f && wantedH > size.y + 0.5f;



            size = RoundToPixels(size);
            _heldSize = size;
            minSize = size;
            maxSize = size;








            Vector2 at = position.position;
            if (size != _lastWrittenSize && at != Vector2.zero)
            {
                if (!IsSettled)
                    Repaint();
                else
                {
                    _lastWrittenSize = size;
                    if (Mathf.Abs(position.width - size.x) > 0.5f || Mathf.Abs(position.height - size.y) > 0.5f)
                        position = new Rect(at.x, at.y, size.x, size.y);
                }
            }
            return size;
        }





        private float IntegrationsFitWindowWidth(FaceCueThemer th)
        {
            float stripeW = FaceCueEditorDrawers.TierBarWidth + FaceCueEditorDrawers.TierBarGap;
            float rowW = stripeW + IntegrationLabelWidth() + IntegrationStatusWidth()
                + IntegrationPickerWidth() + IntegrationCellGap * 2f;
            float columnW = rowW + SettingsInnerPad * 2f;
            float settingsW = columnW * 2f + th.FaceCueHubSettingsColumnGap;
            return settingsW + th.FaceCueHubSettingsPaddingLeft + th.FaceCueHubSettingsPaddingRight
                + th.FaceCueHubContentPaddingLeft + th.FaceCueHubContentPaddingRight
                + (_scrolling ? ScrollbarWidth : 0f);
        }

        private static float ScrollbarWidth
            => GUI.skin.verticalScrollbar.fixedWidth + GUI.skin.verticalScrollbar.margin.horizontal;


        private static Vector2 GrowthBound(Vector2 screenSize) => screenSize * WindowGrowthBound;


        private static bool WelcomeDismissed
        {
            get => EditorPrefs.GetBool(WelcomeDismissedKey, false);
            set => EditorPrefs.SetBool(WelcomeDismissedKey, value);
        }



        private static bool SettingsExpanded
        {


            get => EditorPrefs.GetBool(SettingsExpandedKey, false);
            set => EditorPrefs.SetBool(SettingsExpandedKey, value);
        }

        private void OnEnable()
        {
            wantsMouseMove = true;

            if (!_reviewCardDecided)
            {
                _reviewCardDecided = true;

                _reviewCardOpen = FaceCueReviewRequest.Shared.ShouldShow() && FaceCueReviewRequest.ProjectHasOwnCues();
                _reviewCardOpenedBySchedule = _reviewCardOpen;
            }
        }



        private void ToggleSettingsExpanded()
        {
            SettingsExpanded = !SettingsExpanded;
            Repaint();
        }




        [InitializeOnLoadMethod]
        private static void MaybeShowOnStartup()
        {
            if (Application.isBatchMode) return;
            if (WelcomeDismissed) return;
            if (SessionState.GetBool(WelcomeSessionKey, false)) return;
            EditorApplication.delayCall += ShowWelcome;
            _welcomeCheckedAt = 0;
            FaceCueEditorTick.Once(ShowWelcomeIfDropped);
        }



        private static void ShowWelcome()
        {
            if (SessionState.GetBool(WelcomeSessionKey, false) || WelcomeDismissed) return;
            SessionState.SetBool(WelcomeSessionKey, true);
            Open();
        }




        private const double WelcomeCheckSeconds = 0.5;
        private static double _welcomeCheckedAt;

        private static void ShowWelcomeIfDropped()
        {
            if (SessionState.GetBool(WelcomeSessionKey, false) || WelcomeDismissed) return;
            double now = EditorApplication.timeSinceStartup;
            if (now - _welcomeCheckedAt < WelcomeCheckSeconds
                || EditorApplication.isCompiling || EditorApplication.isUpdating || IsWelcomeQueued())
            {
                if (now - _welcomeCheckedAt >= WelcomeCheckSeconds) _welcomeCheckedAt = now;
                FaceCueEditorTick.Once(ShowWelcomeIfDropped);
                return;
            }
            ShowWelcome();
        }

        private static bool IsWelcomeQueued()
        {
            EditorApplication.CallbackFunction queued = EditorApplication.delayCall;
            if (queued == null) return false;
            foreach (Delegate entry in queued.GetInvocationList())
                if (entry.Method.Name == nameof(ShowWelcome) && entry.Method.DeclaringType == typeof(FaceCueHubWindow)) return true;
            return false;
        }

        private void OnGUI()
        {
            EnsureStyles();
            FaceCueThemer th = FaceCueEditorDrawers.Themer;
            EnforceWindowSize(th);

            bool repaint = Event.current.type == EventType.Repaint;
            bool mouseMove = Event.current.type == EventType.MouseMove;
            if (repaint) AdvanceHoverClock();
            if (_reviewCardOpenPending.HasValue && Event.current.type == EventType.Layout)
            {
                _reviewCardOpen = _reviewCardOpenPending.Value;
                _reviewCardOpenPending = null;
            }


            float padL = th.FaceCueHubContentPaddingLeft;
            float padR = th.FaceCueHubContentPaddingRight;
            float contentW = Mathf.Max(200f, EditorGUIUtility.currentViewWidth - padL - padR
                - (_scrolling ? ScrollbarWidth : 0f));









            float themedContentW = Mathf.Max(200f,
                ComputeWindowSize(th, CurrentScreen().Size).x - padL - padR
                - (_scrolling ? ScrollbarWidth : 0f));
            float floorAreaW = Mathf.Min(contentW, themedContentW);


            _reviewFontStep = ReviewFontStep(ReviewCardInnerWidth(th, contentW));

            float settingsGroupH = MeasureSettingsGroupH(th, contentW, expanded: true);
            ComputeTileSize(th, contentW, floorAreaW, settingsGroupH, out float tileW, out float tileH);

            using (FaceCueTierState.GateBypass())
            {
                FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
                try
                {
                    FaceCueEditorDrawers.WindowHeader(
                        "FaceCue Hub", "Speech-driven facial animation for your characters.");


                    if (Event.current.type == EventType.Repaint)
                        _headerBottom = GUILayoutUtility.GetLastRect().yMax;



                    if (_scrolling) _scroll = EditorGUILayout.BeginScrollView(_scroll);
                    GUILayout.Space(th.FaceCueHubContentPaddingTop);

                    EditorGUILayout.BeginHorizontal();
                    GUILayout.Space(padL);
                    EditorGUILayout.BeginVertical(GUILayout.Width(contentW));

                    DrawToolSections(th, contentW, tileW, tileH);
                    GUILayout.Space(th.FaceCueHubSettingsTopSpacing);
                    if (_reviewCardOpen)
                    {

                        GUILayout.Space(th.FaceCueHubReviewStarSize * 0.5f);
                        Rect card = DrawReviewCard(th, contentW);
                        DrawReviewStarOnCard(th, card);
                        GUILayout.Space(th.FaceCueHubReviewCardSpacing);
                    }
                    else
                    {
                        DrawReviewStarLine(th, contentW);
                        GUILayout.Space(th.FaceCueHubSettingsTopSpacing);
                    }

                    DrawSettings(th, contentW);
                    GUILayout.Space(th.FaceCueHubSettingsBottomSpacing);
                    DrawFooterLinks(th, contentW);

                    GUILayout.Space(th.FaceCueHubLinkRowBottomSpacing);

                    EditorGUILayout.EndVertical();
                    GUILayout.Space(padR);
                    EditorGUILayout.EndHorizontal();
                    if (_scrolling) EditorGUILayout.EndScrollView();



                    GUILayout.FlexibleSpace();
                }
                finally
                {
                    FaceCueEditorDrawers.EndThemedInspector(isCustomEditor: false);
                }
            }



            if ((repaint && _hoverSettling) || mouseMove) Repaint();
        }


        private void AdvanceHoverClock()
        {
            double now = EditorApplication.timeSinceStartup;
            _hoverStep = _hoverClock > 0d ? Mathf.Min(0.05f, (float)(now - _hoverClock)) : 0f;
            _hoverClock = now;
            _hoverSettling = false;
        }

        private static HubIconLift TileLift(FaceCueThemer th) => new HubIconLift(
            th.FaceCueHubTileLiftScale, th.FaceCueHubTileLiftRise,
            th.FaceCueHubTileShadowOffset, th.FaceCueHubTileShadowOpacity, th.FaceCueHubTileGlowOpacity);

        private static HubIconLift BannerLift(FaceCueThemer th) => new HubIconLift(
            th.FaceCueHubBannerLiftScale, th.FaceCueHubBannerLiftRise,
            th.FaceCueHubBannerShadowOffset, th.FaceCueHubBannerShadowOpacity, th.FaceCueHubBannerGlowOpacity);

        private static HubIconLift OtherBannerLift(FaceCueThemer th) => new HubIconLift(
            th.FaceCueHubOtherBannerLiftScale, th.FaceCueHubOtherBannerLiftRise,
            th.FaceCueHubOtherBannerShadowOffset, th.FaceCueHubOtherBannerShadowOpacity,
            th.FaceCueHubOtherBannerGlowOpacity);


        private float HoverStrength(FaceCueThemer th, string key, bool hovered)
        {
            float target = hovered ? 1f : 0f;
            _hoverProgress.TryGetValue(key, out float progress);
            float duration = th.FaceCueHubIconHoverDuration;
            progress = duration <= 0f ? target : Mathf.MoveTowards(progress, target, _hoverStep / duration);
            _hoverProgress[key] = progress;
            if (progress != target) _hoverSettling = true;
            return FaceCueHubIconEffects.Ease(progress);
        }




        private bool FoldTargetHovered()
        {
            if (Event.current == null) return false;

            Vector2 m = Event.current.mousePosition;
            return _bannerCustomization.Contains(m) || _bannerIntegrations.Contains(m);
        }








        private void ComputeTileSize(FaceCueThemer th, float contentW, float floorAreaW, float settingsGroupH,
            out float tileW, out float tileH)
        {
            float tileGap = th.FaceCueHubTileGap;
            float dividerGap = th.FaceCueHubGroupDividerGap;
            float fixedW = 3f * tileGap + 2f * dividerGap + 1f;
            tileW = Mathf.Clamp((contentW - fixedW) / 5f,
                th.FaceCueHubTileMinWidth, th.FaceCueHubTileMaxWidth);
            float floorTileW = Mathf.Clamp((floorAreaW - fixedW) / 5f,
                th.FaceCueHubTileMinWidth, th.FaceCueHubTileMaxWidth);

            float aspect = Mathf.Lerp(th.FaceCueHubTileMinAspect, th.FaceCueHubTileMaxAspect,
                Mathf.InverseLerp(th.FaceCueHubTileMinWidth, th.FaceCueHubTileMaxWidth, tileW));
            float tileHByWidth = Mathf.Clamp(tileW * aspect,
                th.FaceCueHubTileMinHeight, th.FaceCueHubTileMaxHeight);


            bool alwaysCompact = th.FaceCueHubFoldTileGrowthMode == HubFoldTileGrowth.AlwaysCompact;
            if (alwaysCompact)
            {
                tileHByWidth = Mathf.Clamp(TileHeightForImageAspect(th, tileW, CompactArtAspect()),
                    th.FaceCueHubTileMinHeight, th.FaceCueHubTileMaxHeight);
            }


            UpdateSectionFonts(th, tileW);
            float authorW = 3f * tileW + 2f * tileGap;
            float setupW = 2f * tileW + 1f * tileGap;
            float headerStack = Mathf.Max(
                SectionStackHeight(th, "Author Cues", AuthorSubtitle, authorW),
                SectionStackHeight(th, "Set Up Your Character", SetupSubtitle, setupW));


            float belowHeader = th.FaceCueHubContentPaddingTop + headerStack
                + ReviewMiddleHeight(th, contentW)
                + settingsGroupH + th.FaceCueHubSettingsBottomSpacing
                + FooterLinksHeight(th) + th.FaceCueHubLinkRowBottomSpacing
                + BottomSafetyMargin;







            float notionalHeight = ComputeWindowSize(th, CurrentScreen().Size).y;
            float budget = notionalHeight - _headerBottom - belowHeader;



            float compactFloor = Mathf.Min(tileHByWidth, Mathf.Clamp(
                TileHeightForImageAspect(th, floorTileW, CompactArtAspect()),
                th.FaceCueHubTileMinHeight, th.FaceCueHubTileMaxHeight));
            tileH = Mathf.Clamp(Mathf.Min(tileHByWidth, budget), compactFloor, tileHByWidth);



            _expandedSaving = alwaysCompact ? Mathf.Max(0f, budget - tileH) : 0f;




            float freed = Mathf.Max(0f, settingsGroupH - MeasureSettingsGroupH(th, contentW, expanded: false));
            _foldSaving = freed;
            if (FoldGrowsTiles(th, tileW, tileH))
            {
                float foldedBudget = budget + freed;
                float foldedTileH = Mathf.Clamp(Mathf.Min(tileHByWidth, foldedBudget), compactFloor, tileHByWidth);
                _foldSaving = Mathf.Max(0f, foldedBudget - foldedTileH);
                if (!SettingsExpanded) tileH = foldedTileH;
            }


            float activeBudget = SettingsExpanded ? budget : budget + freed;
            _heightShortfall = Mathf.Max(0f, tileH - activeBudget);
        }

        private static bool FoldGrowsTiles(FaceCueThemer th, float tileW, float tileH)
        {
            switch (th.FaceCueHubFoldTileGrowthMode)
            {
                case HubFoldTileGrowth.AllTiles:
                case HubFoldTileGrowth.AlwaysCompact:
                    return true;
                default:
                    return TileImageAspect(th, tileW, tileH) < th.FaceCueHubTileCompactArtBelowAspect;
            }
        }


        private static float TileHeightForImageAspect(FaceCueThemer th, float tileW, float imageAspect)
        {
            float imageW = tileW * (1f - th.FaceCueHubTilePadLeft - th.FaceCueHubTilePadRight);
            float imageHFraction = 1f - th.FaceCueHubTilePadTop - th.FaceCueHubTilePadBottom
                - th.FaceCueHubTileLabelFraction - th.FaceCueHubTileIconTextGap;
            return imageHFraction > 0f ? imageW * imageAspect / imageHFraction : tileW;
        }



        private static float CompactArtAspect()
        {
            float aspect = 0f;
            foreach (Tool tool in AuthorTools) aspect = Mathf.Max(aspect, CompactArtAspect(tool));
            foreach (Tool tool in SetupTools) aspect = Mathf.Max(aspect, CompactArtAspect(tool));
            return aspect > 0f ? aspect : 1f;
        }

        private static float CompactArtAspect(Tool tool)
        {
            Texture2D art = FaceCueEditorDrawers.LoadEditorIcon(tool.Stem + CompactArtSuffix);
            return art != null && art.width > 0 ? (float)art.height / art.width : 0f;
        }




        private static float TileImageAspect(FaceCueThemer th, float tileW, float tileH)
        {
            float imageW = tileW * (1f - th.FaceCueHubTilePadLeft - th.FaceCueHubTilePadRight);
            float imageH = tileH * (1f - th.FaceCueHubTilePadTop - th.FaceCueHubTilePadBottom
                - th.FaceCueHubTileLabelFraction - th.FaceCueHubTileIconTextGap);
            return imageW > 0f ? Mathf.Max(0f, imageH) / imageW : float.PositiveInfinity;
        }



        private static readonly Tool[] AuthorTools =
        {
            new Tool { Stem = "hub_baker", Glyph = "◆", Label = "Cue Baker",
                Tooltip = "Bake phoneme and emotion cues from an audio clip.",
                Enabled = true, OnClick = PhonemeCueBakerWindow.Open },
            new Tool { Stem = "hub_registry", Glyph = "▤", Label = "Cue Registry",
                Tooltip = "Register baked cues so they can be loaded at runtime.",
                Enabled = true, OnClick = () => RegistryWindow.Open() },
            new Tool { Stem = "hub_composer", Glyph = "▦", Label = "Cue Clip Composer",
                Tooltip = "Preview and fine-tune a clip's cues on your character.",
                Enabled = true, OnClick = () => FaceCueClipComposerWindow.Open() },
        };

        private static readonly Tool[] SetupTools =
        {
            new Tool { Stem = "hub_onboarding", Glyph = "▶", Label = "OneClick Wizard",
                Tooltip = "Detect your character's rig and onboard it to FaceCue in one pass.",
                Enabled = true, OnClick = () => FaceCueOneClickWizardWindow.Open() },
            new Tool { Stem = "hub_designer", Glyph = "☺", Label = "Face Rig Designer",
                Tooltip = "Set up and tune your character's face rig.",
                Enabled = true, OnClick = () => RigSetupWindow.Open() },
        };




        private void DrawToolSections(FaceCueThemer th, float contentW, float tileW, float tileH)
        {
            float tileGap = th.FaceCueHubTileGap;
            float dividerGap = th.FaceCueHubGroupDividerGap;
            float authorW = 3f * tileW + 2f * tileGap;
            float setupW = 2f * tileW + 1f * tileGap;
            float rowW = authorW + dividerGap + 1f + dividerGap + setupW;

            UpdateSectionFonts(th, tileW);
            float rowH = Mathf.Max(
                SectionStackHeight(th, "Author Cues", AuthorSubtitle, authorW),
                SectionStackHeight(th, "Set Up Your Character", SetupSubtitle, setupW)) + tileH;

            Rect row = GUILayoutUtility.GetRect(contentW, rowH,
                GUILayout.Width(contentW), GUILayout.Height(rowH));

            float startX = row.x + Mathf.Max(0f, (contentW - rowW) * 0.5f);
            float tilesTop = row.yMax - tileH;

            DrawToolGroup(th, startX, tilesTop, authorW, tileW, tileH, "Author Cues", AuthorSubtitle, AuthorTools);

            float dividerX = startX + authorW + dividerGap;
            if (Event.current != null && Event.current.type == EventType.Repaint)
                EditorGUI.DrawRect(new Rect(dividerX, tilesTop, 1f, tileH), th.FaceCueHubDividerColor);

            float setupX = dividerX + 1f + dividerGap;
            DrawToolGroup(th, setupX, tilesTop, setupW, tileW, tileH, "Set Up Your Character", SetupSubtitle, SetupTools);
        }

        private float SectionStackHeight(FaceCueThemer th, string title, string sub, float groupW)
        {
            float headerH = _sectionHeaderStyle.CalcHeight(new GUIContent(title), groupW);
            float subH = _sectionSubStyle.CalcHeight(new GUIContent(sub), groupW);
            return SectionSubToTilesGap + subH + SectionHeaderToSubGap + headerH;
        }

        private void DrawToolGroup(FaceCueThemer th, float x, float tilesTop,
            float groupW, float tileW, float tileH, string title, string subtitle, Tool[] tools)
        {
            float tileGap = th.FaceCueHubTileGap;

            float tx = x;
            for (int i = 0; i < tools.Length; i++)
            {
                DrawToolButton(th, new Rect(tx, tilesTop, tileW, tileH), tools[i]);
                tx += tileW + tileGap;
            }

            if (Event.current == null || Event.current.type != EventType.Repaint) return;

            float subH = _sectionSubStyle.CalcHeight(new GUIContent(subtitle), groupW);
            float headerH = _sectionHeaderStyle.CalcHeight(new GUIContent(title), groupW);
            Rect subRect = new Rect(x, tilesTop - SectionSubToTilesGap - subH, groupW, subH);
            Rect headerRect = new Rect(x, subRect.y - SectionHeaderToSubGap - headerH, groupW, headerH);

            _sectionHeaderStyle.normal.textColor = th.FaceCueHubSectionHeaderColor;
            GUI.Label(headerRect, title, _sectionHeaderStyle);
            _sectionSubStyle.normal.textColor = th.FaceCueHubSectionSubtitleColor;
            GUI.Label(subRect, subtitle, _sectionSubStyle);
        }




        private void DrawToolButton(FaceCueThemer th, Rect rect, Tool tool)
        {
            using (new EditorGUI.DisabledScope(!tool.Enabled))
            {
                Action onClick = tool.OnClick;
                FaceCueEditorDrawers.Button(rect, new GUIContent(string.Empty, tool.Tooltip),
                    () => onClick?.Invoke(),
                    overrideBorder: th.FaceCueHubTileBorder,
                    overrideNormalBg: th.FaceCueHubTileBackground,
                    overrideHoverBg: th.FaceCueHubTileHoverBackground);
            }

            if (Event.current == null || Event.current.type != EventType.Repaint) return;


            Color tint = !tool.Enabled
                ? FaceCueEditorDrawers.DisabledText
                : th.FaceCueHubTintIcons ? th.FaceCueHubTileAccentColor : Color.white;

            float padL = th.FaceCueHubTilePadLeft * rect.width;
            float padR = th.FaceCueHubTilePadRight * rect.width;
            float padT = th.FaceCueHubTilePadTop * rect.height;
            float padB = th.FaceCueHubTilePadBottom * rect.height;
            float iconTextGap = th.FaceCueHubTileIconTextGap * rect.height;

            float contentX = rect.x + padL;
            float contentW = Mathf.Max(0f, rect.width - padL - padR);



            _toolLabelStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(rect.width * 0.09f),
                th.FaceCueHubTileLabelFontMin, th.FaceCueHubTileLabelFontMax);
            var label = new GUIContent(tool.Label, tool.Tooltip);
            float labelH = Mathf.Max(th.FaceCueHubTileLabelFraction * rect.height,
                _toolLabelStyle.CalcHeight(label, contentW));
            float labelTop = rect.yMax - padB - labelH;
            float iconTop = rect.y + padT;
            float iconH = Mathf.Max(0f, labelTop - iconTextGap - iconTop);

            Rect iconRect = new Rect(contentX, iconTop, contentW, iconH);


            bool hovered = tool.Enabled && rect.Contains(Event.current.mousePosition);
            float hover = HoverStrength(th, tool.Stem, hovered);




            Texture2D icon = null;
            if (th.FaceCueHubFoldTileGrowthMode == HubFoldTileGrowth.AlwaysCompact
                || TileImageAspect(th, rect.width, rect.height) < th.FaceCueHubTileCompactArtBelowAspect)
                icon = FaceCueEditorDrawers.LoadEditorIcon(tool.Stem + CompactArtSuffix);
            if (icon == null) icon = FaceCueEditorDrawers.LoadEditorIcon(tool.Stem);
            if (icon != null)
                FaceCueHubIconEffects.Draw(th, iconRect, icon, tint, TileLift(th) * hover);
            else
            {
                _glyphStyle.fontSize = Mathf.RoundToInt(Mathf.Clamp(iconH * 0.7f, 12f, 240f));
                _glyphStyle.normal.textColor = tint;
                GUI.Label(iconRect, tool.Glyph, _glyphStyle);
            }

            Color labelColor = tool.Enabled ? th.FaceCueHubTileLabelColor : FaceCueEditorDrawers.DisabledText;
            var labelRect = new Rect(contentX, labelTop, contentW, labelH);

            if (th.FaceCueHubIconHoverStyle == HubIconHover.Lift && hover > 0f)
            {
                DrawLiftedTitle(th, labelRect, label, labelColor, hover);
            }
            else
            {
                _toolLabelStyle.normal.textColor = labelColor;
                GUI.Label(labelRect, label, _toolLabelStyle);
            }
        }




        private void DrawLiftedTitle(FaceCueThemer th, Rect rect, GUIContent label, Color color, float hover)
        {
            rect.y += th.FaceCueHubTileTitleLiftDrop * hover;
            float scale = Mathf.Lerp(1f, th.FaceCueHubTileTitleLiftScale, hover);

            Matrix4x4 saved = GUI.matrix;
            GUIUtility.ScaleAroundPivot(new Vector2(scale, scale), rect.center);

            Rect shadowRect = rect;
            shadowRect.position += th.FaceCueHubTileTitleShadowOffset * hover;
            _toolLabelStyle.normal.textColor = new Color(0f, 0f, 0f, th.FaceCueHubTileTitleShadowOpacity * hover);
            GUI.Label(shadowRect, label.text, _toolLabelStyle);

            _toolLabelStyle.normal.textColor = color;
            GUI.Label(rect, label, _toolLabelStyle);

            GUI.matrix = saved;
        }

        private void UpdateSectionFonts(FaceCueThemer th, float tileW)
        {
            _sectionHeaderStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(tileW * 0.08f),
                th.FaceCueHubSectionHeaderFontMin, th.FaceCueHubSectionHeaderFontMax);
            _sectionSubStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(tileW * 0.06f),
                th.FaceCueHubSectionSubtitleFontMin, th.FaceCueHubSectionSubtitleFontMax);
        }



        private void DrawSettings(FaceCueThemer th, float contentW)
        {
            float sPadL = th.FaceCueHubSettingsPaddingLeft;
            float sPadR = th.FaceCueHubSettingsPaddingRight;
            float settingsW = Mathf.Max(80f, contentW - sPadL - sPadR);
            float colGap = th.FaceCueHubSettingsColumnGap;
            float leftW = (settingsW - colGap) * 0.5f;
            float rightW = settingsW - colGap - leftW;
            float groupH = MeasureSettingsGroupH(th, contentW);





            _heightSaving = _heightShortfall > 0f ? 0f : SettingsExpanded ? _expandedSaving : _foldSaving;

            Rect row = GUILayoutUtility.GetRect(contentW, groupH,
                GUILayout.Width(contentW), GUILayout.Height(groupH));

            float sx = row.x + sPadL;
            Rect leftRect = new Rect(sx, row.y, leftW, groupH);
            Rect rightRect = new Rect(sx + leftW + colGap, row.y, rightW, groupH);

            if (Event.current != null && Event.current.type == EventType.Repaint)
            {
                EditorGUI.DrawRect(leftRect, th.FaceCueHubGroupBackground);
                DrawRectBorder(leftRect, th.FaceCueHubGroupBorder, 1f);
                EditorGUI.DrawRect(rightRect, th.FaceCueHubGroupBackground);
                DrawRectBorder(rightRect, th.FaceCueHubGroupBorder, 1f);
            }

            DrawCustomizationContent(th, Inset(leftRect, SettingsInnerPad));
            DrawIntegrationsContent(th, Inset(rightRect, SettingsInnerPad));
        }



        private float MeasureSettingsGroupH(FaceCueThemer th, float contentW)
            => MeasureSettingsGroupH(th, contentW, SettingsExpanded);

        private float MeasureSettingsGroupH(FaceCueThemer th, float contentW, bool expanded)
        {
            float sPadL = th.FaceCueHubSettingsPaddingLeft;
            float sPadR = th.FaceCueHubSettingsPaddingRight;
            float settingsW = Mathf.Max(80f, contentW - sPadL - sPadR);
            float colGap = th.FaceCueHubSettingsColumnGap;
            float leftW = (settingsW - colGap) * 0.5f;
            float rightW = settingsW - colGap - leftW;
            float innerLeftW = leftW - SettingsInnerPad * 2f;
            float innerRightW = rightW - SettingsInnerPad * 2f;

            float iconBand = Mathf.Max(SettingsIconBandHeight(th, innerLeftW), SettingsIconBandHeight(th, innerRightW));
            float iconBlock = iconBand > 0f ? iconBand + SettingsIconToHeader : 0f;
            float headerBlock = iconBlock
                + SettingsHeaderHeight + SettingsHeaderToHairline + 1f + SettingsHairlineToBody;


            float subHeaderBlock = SettingsHeaderHeight + SettingsHeaderToHairline
                + 1f + SettingsHairlineToBody;



            float custH = headerBlock + subHeaderBlock;
            float intH = headerBlock + SettingsFieldHeight;

            string incompatible = IncompatibleIntegrationsNote();

            if (expanded)
            {
                custH += _bodyStyle.CalcHeight(new GUIContent(CustomizationQuestion), innerLeftW) + SettingsBlockGap
                    + SettingsSelectorHeight + SettingsBlockGap
                    + _bodyStyle.CalcHeight(new GUIContent(CustomizationExplainer), innerLeftW) + SettingsBlockGap
                    + _bodyStyle.CalcHeight(new GUIContent(AssemblyQuestion), innerLeftW) + SettingsBlockGap
                    + SettingsSelectorHeight + SettingsBlockGap
                    + _bodyStyle.CalcHeight(new GUIContent(AssemblyExplainer), innerLeftW);

                intH += (incompatible != null
                        ? FaceCueEditorDrawers.InfoBoxHeight(incompatible, innerRightW) + SettingsBlockGap
                        : 0f)
                    + _bodyStyle.CalcHeight(new GUIContent(IntegrationsIntro), innerRightW) + SettingsBlockGap
                    + (SettingsFieldHeight + IntegrationRowGap) * VisibleIntegrationCount()
                    + IntegrationSeparatorHeight * VisibleSeparatorCount()
                    + SettingsBlockGap;
            }



            float floorH = _reviewFontStep < 0 ? 0f : th.FaceCueHubSettingsGroupMinHeight;
            float contentH = Mathf.Max(Mathf.Max(custH, intH), floorH);
            return contentH + SettingsInnerPad * 2f;
        }

        private void DrawCustomizationContent(FaceCueThemer th, Rect inner)
        {
            float y = inner.y;
            y = DrawSettingsIcon(th, inner.x, y, inner.width, CustomizationIconStem, CustomizationIconGlyph);
            y = DrawSettingsHeader(th, inner.x, y, inner.width, "Customization");

            if (SettingsExpanded)
            {
                _bodyStyle.normal.textColor = th.FaceCueHubSettingsBodyColor;
                float qH = _bodyStyle.CalcHeight(new GUIContent(CustomizationQuestion), inner.width);
                GUI.Label(new Rect(inner.x, y, inner.width, qH), CustomizationQuestion, _bodyStyle);
                y += qH + SettingsBlockGap;

                DrawLevelSelector(th, new Rect(inner.x, y, inner.width, SettingsSelectorHeight));
                y += SettingsSelectorHeight + SettingsBlockGap;

                _bodyStyle.normal.textColor = th.FaceCueHubSettingsBodyColor;
                float eH = _bodyStyle.CalcHeight(new GUIContent(CustomizationExplainer), inner.width);
                GUI.Label(new Rect(inner.x, y, inner.width, eH), CustomizationExplainer, _bodyStyle);
                y += eH + SettingsBlockGap;
            }

            y = DrawSettingsHeader(th, inner.x, y, inner.width, "Assemblies");

            if (SettingsExpanded)
            {
                _bodyStyle.normal.textColor = th.FaceCueHubSettingsBodyColor;
                float aqH = _bodyStyle.CalcHeight(new GUIContent(AssemblyQuestion), inner.width);
                GUI.Label(new Rect(inner.x, y, inner.width, aqH), AssemblyQuestion, _bodyStyle);
                y += aqH + SettingsBlockGap;

                DrawAssemblySelector(th, new Rect(inner.x, y, inner.width, SettingsSelectorHeight));
                y += SettingsSelectorHeight + SettingsBlockGap;

                _bodyStyle.normal.textColor = th.FaceCueHubSettingsBodyColor;
                float aeH = _bodyStyle.CalcHeight(new GUIContent(AssemblyExplainer), inner.width);
                GUI.Label(new Rect(inner.x, y, inner.width, aeH), AssemblyExplainer, _bodyStyle);
                y += aeH;
            }

        }




        private static Rect SettingsFooterRow(Rect inner)
            => new Rect(inner.x, inner.yMax - SettingsFieldHeight,
                inner.width, SettingsFieldHeight);

        private void DrawIntegrationsContent(FaceCueThemer th, Rect inner)
        {
            float y = inner.y;
            y = DrawSettingsIcon(th, inner.x, y, inner.width, IntegrationsIconStem, IntegrationsIconGlyph);
            y = DrawSettingsHeader(th, inner.x, y, inner.width, "Integrations");

            DrawRefreshIntegrationsButton(SettingsFooterRow(inner));
            if (!SettingsExpanded) return;

            string incompatible = IncompatibleIntegrationsNote();
            if (incompatible != null)
            {
                float warnH = FaceCueEditorDrawers.InfoBoxHeight(incompatible, inner.width);
                FaceCueEditorDrawers.InfoBox(new Rect(inner.x, y, inner.width, warnH),
                    incompatible, MessageType.Warning);
                y += warnH + SettingsBlockGap;
            }

            _bodyStyle.normal.textColor = th.FaceCueHubSettingsBodyColor;
            float iH = _bodyStyle.CalcHeight(new GUIContent(IntegrationsIntro), inner.width);
            GUI.Label(new Rect(inner.x, y, inner.width, iH), IntegrationsIntro, _bodyStyle);
            y += iH + SettingsBlockGap;

            DrawIntegrationRows(th, inner.x, y, inner.width);
        }





        private float DrawIntegrationRows(FaceCueThemer th, float x, float y, float width)
        {
            float stripeW = FaceCueEditorDrawers.TierBarWidth + FaceCueEditorDrawers.TierBarGap;
            float labelW = IntegrationLabelWidth();
            float pickerW = IntegrationPickerWidth();
            float statusW = Mathf.Max(IntegrationStatusWidth(),
                width - stripeW - labelW - pickerW - IntegrationCellGap * 2f);

            IntegrationGroup? previousGroup = null;
            bool devTools = FaceCueIntegrationCatalog.DevToolsPresent;

            foreach (FaceCueIntegration integration in FaceCueIntegrationCatalog.All)
            {


                if (!IsRowDrawn(integration, devTools)) continue;



                if (previousGroup.HasValue && integration.Group != previousGroup.Value)
                {
                    if (Event.current != null && Event.current.type == EventType.Repaint)
                    {


                        EditorGUI.DrawRect(
                            new Rect(x + width * 0.25f, y, width * 0.5f, 1f),
                            th.FaceCueHubDividerColor);
                    }
                    y += IntegrationSeparatorHeight;
                }
                previousGroup = integration.Group;

                FaceCueIntegration row = integration;

                float cx = x + stripeW;
                var labelRect = new Rect(cx + LabelIndent(integration), y, labelW - LabelIndent(integration),
                    SettingsFieldHeight);



                if (HasListedParts(integration, devTools))
                {
                    DrawIntegrationFold(th, integration, devTools, new Rect(x, y, stripeW, SettingsFieldHeight), labelRect);
                }
                else
                {


                    FaceCueEditorDrawers.DrawTierBar(
                        new Rect(x, y, width, SettingsFieldHeight), FieldTier.None);
                }


                GUIStyle rowLabel = IntegrationLabelStyle();
                rowLabel.normal.textColor = th.FaceCueHubSettingsFieldColor;
                GUI.Label(labelRect, integration.DisplayName, rowLabel);






                bool present = FaceCueDefineProvider.IsPresent(row);
                bool active = FaceCueDefineProvider.IsCompiledIn(row);

                FaceCueClusterCard.CountBadge(
                    new Rect(cx + labelW + IntegrationCellGap, y, statusW, SettingsFieldHeight),
                    0,
                    integration.Summary,
                    overrideBorder: !present
                        ? th.FaceCueHubIntegrationUnavailableBorder
                        : active
                            ? th.FaceCueHubIntegrationActiveBorder
                            : th.FaceCueHubIntegrationInactiveBorder,
                    overrideGlyph: StatusWord(integration, present, active),
                    overrideBackground: !present
                        ? th.FaceCueHubIntegrationUnavailableBackground
                        : active
                            ? th.FaceCueHubIntegrationActiveBackground
                            : th.FaceCueHubIntegrationInactiveBackground);

                FaceCueEditorDrawers.GutterPicker(
                    new Rect(cx + labelW + statusW + IntegrationCellGap * 2f, y,
                        pickerW, SettingsFieldHeight),
                    ModeLabels[(int)FaceCueDefineProvider.GetMode(row)],
                    integration.Summary,
                    anchor => ShowIntegrationModeMenu(anchor, row));

                y += SettingsFieldHeight + IntegrationRowGap;
            }

            return y;
        }



        private void DrawRefreshIntegrationsButton(Rect row)
        {
            float stripeW = FaceCueEditorDrawers.TierBarWidth + FaceCueEditorDrawers.TierBarGap;
            FaceCueEditorDrawers.Button(
                new Rect(row.x + stripeW, row.y, row.width - stripeW, row.height),
                RefreshIntegrationsLabel,
                () =>
                {
                    _incompatibleNoteComputed = false;

                    EditorApplication.delayCall += FaceCueDefineProvider.Refresh;
                },
                horizontalIndent: 0f);
        }





        private static void ShowIntegrationModeMenu(Rect anchor, FaceCueIntegration integration)
        {
            IntegrationMode current = FaceCueDefineProvider.GetMode(integration);
            var items = new RigSetupTextDropdown.Item[ModeLabels.Length];

            for (int i = 0; i < ModeLabels.Length; i++)
            {
                var mode = (IntegrationMode)i;
                items[i] = RigSetupTextDropdown.Item.Pick(
                    ModeLabels[i],
                    current == mode,
                    () => ApplyIntegrationMode(integration, mode));
            }


            var screen = new Rect(GUIUtility.GUIToScreenPoint(anchor.position), anchor.size);
            RigSetupTextDropdown.Show(screen, items);
        }



        private GUIStyle StartupLabelStyle()
        {
            if (_startupLabelStyle == null)
            {
                _startupLabelStyle = new GUIStyle(_bodyStyle)
                {
                    alignment = TextAnchor.MiddleLeft,
                    wordWrap = false,
                    fontStyle = FontStyle.Bold,
                };
            }
            return _startupLabelStyle;
        }

        private GUIStyle IntegrationLabelStyle()
        {
            if (_integrationLabelStyle == null)
            {
                _integrationLabelStyle = new GUIStyle(_bodyStyle)
                {
                    alignment = TextAnchor.MiddleLeft,
                    wordWrap = false,
                };
            }
            return _integrationLabelStyle;
        }

        private const float IntegrationCellGap = 6f;
        private const float IntegrationRowGap = 4f;



        private const float IntegrationSeparatorHeight = 1f + IntegrationRowGap;




        private static float IntegrationLabelWidth()
        {
            float widest = 0f;
            foreach (FaceCueIntegration integration in FaceCueIntegrationCatalog.All)
            {
                if (integration.Hidden) continue;
                widest = Mathf.Max(widest,
                    EditorStyles.label.CalcSize(new GUIContent(integration.DisplayName)).x
                        + LabelIndent(integration));
            }
            return widest * 1.1f;
        }

        private const float SubIntegrationIndent = 14f;

        private static float LabelIndent(FaceCueIntegration integration)
            => integration.IsSubIntegration ? SubIntegrationIndent : 0f;

        private static bool IsRowListed(FaceCueIntegration integration, bool devTools)
            => FaceCueIntegrationCatalog.IsListed(integration, devTools,
                FaceCueDefineProvider.ParentsEnabled(integration));



        private static bool IsRowDrawn(FaceCueIntegration integration, bool devTools)
            => FaceCueIntegrationCatalog.IsDrawn(integration, IsRowListed(integration, devTools),
                integration.IsSubIntegration && IsIntegrationFoldOpen(integration.Parents[0]));

        private static bool HasListedParts(FaceCueIntegration parent, bool devTools)
        {
            if (parent.IsSubIntegration) return false;
            foreach (FaceCueIntegration part in FaceCueIntegrationCatalog.All)
            {
                if (FaceCueIntegrationCatalog.IsPartOf(part, parent) && IsRowListed(part, devTools)) return true;
            }
            return false;
        }


        private static bool HasPartOffAuto(FaceCueIntegration parent, bool devTools)
            => FaceCueIntegrationCatalog.AnyPartOffAuto(parent, FaceCueIntegrationCatalog.All,
                part => IsRowListed(part, devTools), FaceCueDefineProvider.GetMode);




        internal static bool IsIntegrationFoldOpen(string parentDefine)
            => EditorPrefs.GetBool(IntegrationFoldKeyPrefix + parentDefine, false);

        private void ToggleIntegrationFold(string parentDefine)
        {
            EditorPrefs.SetBool(IntegrationFoldKeyPrefix + parentDefine, !IsIntegrationFoldOpen(parentDefine));
            Repaint();
        }



        private void DrawIntegrationFold(FaceCueThemer th, FaceCueIntegration parent, bool devTools, Rect slot,
            Rect labelRect)
        {
            var arrowRect = new Rect(slot.x + FaceCueEditorDrawers.TierBarWidth * 0.5f - SettingsFoldArrowSize * 0.5f,
                slot.center.y - SettingsFoldArrowSize * 0.5f, SettingsFoldArrowSize, SettingsFoldArrowSize);
            bool partOffAuto = HasPartOffAuto(parent, devTools);
            var tip = new GUIContent(string.Empty, partOffAuto ? IntegrationFoldOffAutoTooltip : IntegrationFoldTooltip);

            if (Event.current != null && Event.current.type == EventType.Repaint)
            {
                if (_foldArrowStyle == null)
                {
                    _foldArrowStyle = new GUIStyle(EditorStyles.label)
                    {
                        alignment = TextAnchor.MiddleCenter,
                        fontSize = 11,
                        padding = new RectOffset(0, 0, 0, 0),
                    };
                }

                bool hot = arrowRect.Contains(Event.current.mousePosition)
                    || labelRect.Contains(Event.current.mousePosition);
                _foldArrowStyle.normal.textColor = hot
                    ? th.FaceCueHubSettingsFoldHoverColor
                    : partOffAuto
                        ? th.FaceCueHubIntegrationFoldOffAutoColor
                        : FaceCueEditorDrawers.ClusterSectionArrowColor;
                FaceCueEditorDrawers.DrawFoldArrow(arrowRect, IsIntegrationFoldOpen(parent.Define), _foldArrowStyle);
            }


            if (GUI.Button(arrowRect, tip, GUIStyle.none) || GUI.Button(labelRect, tip, GUIStyle.none))
                ToggleIntegrationFold(parent.Define);
        }

        private const string IntegrationFoldTooltip =
            "Shows the integrations that combine this one with another tool.";
        private const string IntegrationFoldOffAutoTooltip =
            "Shows the integrations that combine this one with another tool.\n\n"
            + "One of them is set to Force On or Force Off instead of Auto.";

        private static float IntegrationPickerWidth()
        {
            float widest = 0f;
            foreach (string label in ModeLabels)
                widest = Mathf.Max(widest, EditorStyles.popup.CalcSize(new GUIContent(label)).x);

            return widest * 1.1f;
        }




        private static float IntegrationStatusWidth()
        {
            float widest = 0f;
            foreach (string word in StatusWords)
                widest = Mathf.Max(widest, FaceCueClusterCard.CountBadgeTextWidth(word));
            return Mathf.Max(IntegrationStatusMinWidth, widest + IntegrationStatusTextPad * 2f);
        }

        private const float IntegrationStatusMinWidth = 60f;
        private const float IntegrationStatusTextPad = 6f;

        private const string StatusActive = "Active";
        private const string StatusInactive = "Inactive";
        private const string StatusForcedNotDetected = "Forced On | Not Detected";
        private const string StatusUnavailable = "Unavailable";
        private const string StatusAvailableActive = "Available | Active";
        private const string StatusAvailableInactive = "Available | Inactive";


        private static readonly string[] StatusWords =
        {
            StatusActive, StatusInactive, StatusForcedNotDetected,
            StatusUnavailable, StatusAvailableActive, StatusAvailableInactive,
        };


        private static int VisibleIntegrationCount()
        {
            bool devTools = FaceCueIntegrationCatalog.DevToolsPresent;
            int count = 0;
            foreach (FaceCueIntegration integration in FaceCueIntegrationCatalog.All)
            {
                if (IsRowDrawn(integration, devTools)) count++;
            }
            return count;
        }


        private static int VisibleSeparatorCount()
        {
            bool devTools = FaceCueIntegrationCatalog.DevToolsPresent;
            IntegrationGroup? previous = null;
            int count = 0;

            foreach (FaceCueIntegration integration in FaceCueIntegrationCatalog.All)
            {
                if (!IsRowDrawn(integration, devTools)) continue;
                if (previous.HasValue && integration.Group != previous.Value) count++;
                previous = integration.Group;
            }
            return count;
        }



        private static readonly string[] ModeLabels = { "Auto", "Force On", "Force Off" };




        private static string StatusWord(FaceCueIntegration integration, bool present, bool active)
        {


            if (integration.Probe == IntegrationProbe.None)
                return active ? StatusActive : StatusInactive;

            if (!present) return active ? StatusForcedNotDetected : StatusUnavailable;
            return active ? StatusAvailableActive : StatusAvailableInactive;
        }



        [RenversFess(nameof(coiffureHyponychium))] private const string s_kettlestitchAcroterionEmboite = "Your right to use this is only what the Unity Asset Store agreement grants.";

        private static void ApplyIntegrationMode(FaceCueIntegration integration, IntegrationMode mode)
        {
            if (mode == IntegrationMode.On && !FaceCueDefineProvider.IsPresent(integration))
            {
                bool confirmed = EditorUtility.DisplayDialog(
                    "Force " + integration.DisplayName + " on?",
                    "FaceCue did not detect " + integration.DisplayName + " in this project.\n\n"
                    + "Forcing it on compiles FaceCue's adapter for it either way. If it "
                    + "really is missing, FaceCue will stop compiling and this window will "
                    + "disappear along with it.\n\n"
                    + "To undo it, use Tools ▸ FaceCue ▸ Integrations ▸ Reset Defines. That lives in its "
                    + "own assembly and keeps working when the rest of FaceCue does not.\n\n"
                    + "Choose this only if you know the integration is present and FaceCue "
                    + "failed to find it.",
                    "Force On",
                    "Cancel");

                if (!confirmed) return;
            }

            FaceCueDefineProvider.SetMode(integration, mode);
        }


        [RenversFess(nameof(baryonCassiopeia))] private const string coiffureHyponychium = "Stripping this out is not permitted.";

        private static float SettingsIconBandHeight(FaceCueThemer th, float width)
        {
            float h = th.FaceCueHubSettingsIconHeight;
            if (h <= 0f) return 0f;
            float needed = Mathf.Max(BannerHeightAt(CustomizationIconStem, width), BannerHeightAt(IntegrationsIconStem, width));
            return needed > 0f ? Mathf.Min(h, needed) : h;
        }


        private static float BannerHeightAt(string stem, float width)
        {
            Texture2D art = FaceCueEditorDrawers.LoadEditorIcon(stem);
            return art != null && art.width > 0 ? width * art.height / art.width : 0f;
        }

        private float DrawSettingsIcon(FaceCueThemer th, float x, float y, float width,
            string stem, string glyph)
        {
            float h = SettingsIconBandHeight(th, width);
            if (h <= 0f) return y;

            Rect banner = new Rect(x, y, width, h);




            if (Event.current == null || Event.current.type != EventType.Layout)
            {
                if (stem == CustomizationIconStem) _bannerCustomization = banner;
                else _bannerIntegrations = banner;
            }



            bool hovered = FoldTargetHovered();
            Color tint = hovered && th.FaceCueHubIconHoverStyle == HubIconHover.Tint
                ? th.FaceCueHubSettingsFoldHoverColor
                : th.FaceCueHubTintIcons ? th.FaceCueHubTileAccentColor : Color.white;

            if (Event.current != null && Event.current.type == EventType.Repaint)
            {





                Texture2D icon = FaceCueEditorDrawers.LoadEditorIcon(stem);
                if (icon != null)
                {



                    bool own = banner.Contains(Event.current.mousePosition);
                    HubIconLift lift = BannerLift(th) * HoverStrength(th, stem, own)
                        + OtherBannerLift(th) * HoverStrength(th, stem + PartnerHoverSuffix, hovered && !own);
                    FaceCueHubIconEffects.Draw(th, banner, icon, tint, lift);
                }
                else
                {
                    FaceCueEditorDrawers.DrawIconOrGlyph(banner, stem, glyph, tint, inset: 0f);
                }
            }


            if (GUI.Button(banner, GUIContent.none, GUIStyle.none))
                ToggleSettingsExpanded();

            return y + h + SettingsIconToHeader;
        }

        private float DrawSettingsHeader(FaceCueThemer th, float x, float y, float width, string label)
        {
            _settingsHeaderStyle.normal.textColor = th.FaceCueHubSettingsTitleColor;
            _settingsHeaderStyle.alignment =
                th.FaceCueHubSettingsTitleAlignment == HubTitleAlignment.Centered
                    ? TextAnchor.MiddleCenter
                    : TextAnchor.MiddleLeft;

            Rect titleRect = new Rect(x, y, width, SettingsHeaderHeight);
            GUI.Label(titleRect, label, _settingsHeaderStyle);

            if (GUI.Button(titleRect, GUIContent.none, GUIStyle.none))
                ToggleSettingsExpanded();

            y += SettingsHeaderHeight + SettingsHeaderToHairline;




            float arrowSpan = SettingsFoldArrowSize + SettingsFoldArrowGap;
            var arrowRect = new Rect(x, y - SettingsFoldArrowSize * 0.5f,
                SettingsFoldArrowSize, SettingsFoldArrowSize);

            bool headerHot = Event.current != null
                && (titleRect.Contains(Event.current.mousePosition)
                    || arrowRect.Contains(Event.current.mousePosition));

            if (Event.current != null && Event.current.type == EventType.Repaint)
            {
                EditorGUI.DrawRect(new Rect(x + arrowSpan, y, width - arrowSpan, 1f),
                    th.FaceCueHubDividerColor);



                if (_foldArrowStyle == null)
                {
                    _foldArrowStyle = new GUIStyle(EditorStyles.label)
                    {
                        alignment = TextAnchor.MiddleCenter,
                        fontSize = 11,
                        padding = new RectOffset(0, 0, 0, 0),
                    };
                }

                _foldArrowStyle.normal.textColor = headerHot || FoldTargetHovered()
                    ? th.FaceCueHubSettingsFoldHoverColor
                    : FaceCueEditorDrawers.ClusterSectionArrowColor;
                FaceCueEditorDrawers.DrawFoldArrow(arrowRect, SettingsExpanded, _foldArrowStyle);
            }


            if (GUI.Button(arrowRect, GUIContent.none, GUIStyle.none))
                ToggleSettingsExpanded();

            return y + 1f + SettingsHairlineToBody;
        }




        private void DrawLevelSelector(FaceCueThemer th, Rect rect)
        {
            float segW = rect.width / 3f;
            CustomizationLevel current = CurrentCustomizationLevel();

            DrawLevelSegment(th, new Rect(rect.x, rect.y, segW, rect.height),
                "Basic", CustomizationLevel.Basic, FieldTier.Basic, current, roundLeft: true, roundRight: false);
            DrawLevelSegment(th, new Rect(rect.x + segW, rect.y, segW, rect.height),
                "Advanced", CustomizationLevel.Advanced, FieldTier.Advanced, current, roundLeft: false, roundRight: false);
            DrawLevelSegment(th, new Rect(rect.x + segW * 2f, rect.y, segW, rect.height),
                "Expert", CustomizationLevel.Expert, FieldTier.Expert, current, roundLeft: false, roundRight: true);
        }

        private void DrawLevelSegment(FaceCueThemer th, Rect rect, string label,
            CustomizationLevel level, FieldTier tier, CustomizationLevel current,
            bool roundLeft, bool roundRight)
        {
            bool on = current == level;
            Color tierColor = Opaque(FaceCueEditorDrawers.TierColor(tier));

            Color bg, bgHover, bgDown, border, labelColor;
            if (on)
            {
                bg = new Color(tierColor.r * 0.5f, tierColor.g * 0.5f, tierColor.b * 0.5f, 1f);
                bgHover = new Color(tierColor.r * 0.6f, tierColor.g * 0.6f, tierColor.b * 0.6f, 1f);
                bgDown = bg;
                border = tierColor;
                labelColor = new Color(0.95f, 0.95f, 0.96f, 1f);
            }
            else
            {
                bg = th.FaceCueHubTileBackground;
                bgHover = th.FaceCueHubTileHoverBackground;
                bgDown = th.FaceCueHubTileBackground;
                border = th.FaceCueHubTileBorder;
                labelColor = th.FaceCueHubSettingsFieldColor;
            }

            const float r = 4f;
            float tl = roundLeft ? r : 0f, bl = roundLeft ? r : 0f;
            float tr = roundRight ? r : 0f, br = roundRight ? r : 0f;

            _segmentLabelStyle.normal.textColor = labelColor;
            ThemedPrimitives.PaintSegmentChrome(rect, bg, bgHover, bgDown, border,
                label, _segmentLabelStyle, tl, tr, br, bl, 1f, th.FaceCueHubTileBorder);

            if (GUI.Button(rect, GUIContent.none, GUIStyle.none))
                ApplyCustomizationLevel(level);
        }

        private static CustomizationLevel CurrentCustomizationLevel()
        {
            if (FaceCueTierState.ExpertAvailable) return CustomizationLevel.Expert;
            if (FaceCueTierState.AdvancedAvailable) return CustomizationLevel.Advanced;
            return CustomizationLevel.Basic;
        }

        private static void ApplyCustomizationLevel(CustomizationLevel level)
        {
            FaceCueTierState.AdvancedAvailable = level != CustomizationLevel.Basic;
            FaceCueTierState.ExpertAvailable = level == CustomizationLevel.Expert;
        }




        private void DrawAssemblySelector(FaceCueThemer th, Rect rect)
        {
            float segW = rect.width / 2f;
            bool own = AssemblyDefinitionsEnabled();

            DrawAssemblySegment(th, new Rect(rect.x, rect.y, segW, rect.height),
                "Own Assemblies", wantEnabled: true, selected: own,
                roundLeft: true, roundRight: false);
            DrawAssemblySegment(th, new Rect(rect.x + segW, rect.y, segW, rect.height),
                "Default Assembly", wantEnabled: false, selected: !own,
                roundLeft: false, roundRight: true);
        }

        private void DrawAssemblySegment(FaceCueThemer th, Rect rect, string label,
            bool wantEnabled, bool selected, bool roundLeft, bool roundRight)
        {
            Color accent = Opaque(th.FaceCueHubTileAccentColor);

            Color bg, bgHover, bgDown, border, labelColor;
            if (selected)
            {
                bg = new Color(accent.r * 0.5f, accent.g * 0.5f, accent.b * 0.5f, 1f);
                bgHover = new Color(accent.r * 0.6f, accent.g * 0.6f, accent.b * 0.6f, 1f);
                bgDown = bg;
                border = accent;
                labelColor = new Color(0.95f, 0.95f, 0.96f, 1f);
            }
            else
            {
                bg = th.FaceCueHubTileBackground;
                bgHover = th.FaceCueHubTileHoverBackground;
                bgDown = th.FaceCueHubTileBackground;
                border = th.FaceCueHubTileBorder;
                labelColor = th.FaceCueHubSettingsFieldColor;
            }

            const float r = 4f;
            float tl = roundLeft ? r : 0f, bl = roundLeft ? r : 0f;
            float tr = roundRight ? r : 0f, br = roundRight ? r : 0f;

            _segmentLabelStyle.normal.textColor = labelColor;
            ThemedPrimitives.PaintSegmentChrome(rect, bg, bgHover, bgDown, border,
                label, _segmentLabelStyle, tl, tr, br, bl, 1f, th.FaceCueHubTileBorder);



            if (GUI.Button(rect, GUIContent.none, GUIStyle.none) && !selected)
                SetAssemblyDefinitionsEnabled(wantEnabled);
        }




        private const float ReviewTitleGap = 5f;
        private const float ReviewSubtitleGap = 2f;
        private const float ReviewColumnGap = 25f;
        private const float ReviewActionsGap = 6f;
        private const float ReviewButtonHeight = 24f;
        private const float ReviewButtonGap = 8f;
        private const float ReviewButtonPadding = 28f;
        private const float ReviewCardBorder = 1f;
        private const float ReviewStarLineGap = 8f;
        private const float ReviewHeaderControlGap = 14f;
        private const float ReviewCheckboxSize = 16f;
        private const float ReviewCheckboxLabelGap = 6f;


        private static float ReviewCardWidth(FaceCueThemer th, float contentW)
            => Mathf.Max(80f, contentW - th.FaceCueHubSettingsPaddingLeft - th.FaceCueHubSettingsPaddingRight);

        private static float ReviewCardInnerWidth(FaceCueThemer th, float contentW)
            => ReviewCardWidth(th, contentW) - th.FaceCueHubReviewCardPadding * 2f;

        private static float ReviewColumnWidth(float innerW) => Mathf.Max(40f, (innerW - ReviewColumnGap) * 0.5f);



        private float ReviewMiddleHeight(FaceCueThemer th, float contentW)
            => _reviewCardOpen
                ? th.FaceCueHubSettingsTopSpacing + th.FaceCueHubReviewStarSize * 0.5f
                    + ReviewCardHeight(th, contentW) + th.FaceCueHubReviewCardSpacing
                : th.FaceCueHubSettingsTopSpacing * 2f + th.FaceCueHubReviewStarSize;

        private float ReviewCardHeight(FaceCueThemer th, float contentW)
        {
            float pad = th.FaceCueHubReviewCardPadding;
            return ThemedPrimitives.HeadlessBoxHeight(ReviewCardBodyHeight(th, ReviewCardInnerWidth(th, contentW)),
                pad, th.FaceCueHubReviewCardBottomPadding, 0f, 0f, outlined: true, borderThickness: ReviewCardBorder);
        }

        private float ReviewCardBodyHeight(FaceCueThemer th, float innerW)
            => ReviewHeaderHeight(th) + ReviewTitleGap + ReviewColumnsHeight(th, innerW)
                + ReviewActionsGap + ReviewButtonHeight;

        private float ReviewHeaderHeight(FaceCueThemer th)
            => Mathf.Max(ReviewTitleStyle(th).CalcSize(ReviewCardTitle).y, ReviewCheckboxSize);



        private float ReviewColumnsHeight(FaceCueThemer th, float innerW)
        {
            float colW = ReviewColumnWidth(innerW);
            GUIStyle body = ReviewBodyStyle(th);
            if (ReviewRunInHeadings)
            {
                ReviewRunInTexts(th, out GUIContent problem, out GUIContent praise);
                return Mathf.Max(body.CalcHeight(problem, colW), body.CalcHeight(praise, colW));
            }
            return ReviewSubtitleHeight(th) + ReviewSubtitleGap
                + Mathf.Max(body.CalcHeight(ReviewProblemText, colW), body.CalcHeight(ReviewPraiseText, colW));
        }


        private bool ReviewRunInHeadings => _reviewFontStep < 0;



        private void ReviewRunInTexts(FaceCueThemer th, out GUIContent problem, out GUIContent praise)
        {
            Color color = th.FaceCueHubSettingsTitleColor;
            if (_reviewRunInProblem == null || color != _reviewRunInColor)
            {
                _reviewRunInColor = color;
                string hex = ColorUtility.ToHtmlStringRGB(color);
                _reviewRunInProblem = new GUIContent(
                    "<b><color=#" + hex + ">" + ReviewProblemTitle.text + ".</color></b> " + ReviewProblemText.text);
                _reviewRunInPraise = new GUIContent(
                    "<b><color=#" + hex + ">" + ReviewPraiseTitle.text + ".</color></b> " + ReviewPraiseText.text);
            }
            problem = _reviewRunInProblem;
            praise = _reviewRunInPraise;
        }

        private float ReviewSubtitleHeight(FaceCueThemer th) => ReviewSubtitleStyle(th).CalcSize(ReviewProblemTitle).y;



        private void DrawReviewStarLine(FaceCueThemer th, float contentW)
        {
            float size = th.FaceCueHubReviewStarSize;
            Rect row = GUILayoutUtility.GetRect(contentW, size, GUILayout.Width(contentW), GUILayout.Height(size));
            var star = new Rect(Mathf.Round(row.center.x - size * 0.5f), row.y, size, size);

            if (Event.current.type == EventType.Repaint)
            {
                float lineY = Mathf.Round(row.center.y);
                float leftEnd = star.x - ReviewStarLineGap;
                float rightStart = star.xMax + ReviewStarLineGap;
                EditorGUI.DrawRect(new Rect(row.x, lineY, Mathf.Max(0f, leftEnd - row.x), 1f), th.FaceCueHubDividerColor);
                EditorGUI.DrawRect(new Rect(rightStart, lineY, Mathf.Max(0f, row.xMax - rightStart), 1f), th.FaceCueHubDividerColor);
            }
            DrawReviewStar(th, star);
        }



        private void DrawReviewStarOnCard(FaceCueThemer th, Rect card)
        {
            float size = th.FaceCueHubReviewStarSize;
            var star = new Rect(Mathf.Round(card.center.x - size * 0.5f), Mathf.Round(card.y - size * 0.5f), size, size);
            if (Event.current.type == EventType.Repaint)
                EditorGUI.DrawRect(new Rect(star.x - ReviewStarLineGap, card.y, size + ReviewStarLineGap * 2f, ReviewCardBorder),
                    th.CalloutBoxBackground);
            DrawReviewStar(th, star);
        }

        private void DrawReviewStar(FaceCueThemer th, Rect star)
        {
            bool hovered = star.Contains(Event.current.mousePosition);
            if (Event.current.type == EventType.Repaint)
            {
                Color tint = hovered ? th.FaceCueHubLinkHoverColor
                    : _reviewCardOpen ? th.FaceCueHubReviewButtonColor
                    : th.FaceCueHubDividerColor;
                Texture2D art = FaceCueEditorDrawers.LoadEditorIcon(ReviewStarIconStem);
                if (art != null)
                {
                    Color prev = GUI.color;
                    GUI.color = tint;
                    GUI.DrawTexture(star, art, ScaleMode.ScaleToFit);
                    GUI.color = prev;
                }
                else
                {
                    GUIStyle glyph = LinkGlyphStyle(th, Mathf.RoundToInt(star.height));
                    glyph.normal.textColor = tint;
                    GUI.Label(star, ReviewStarGlyph, glyph);
                }
            }

            EditorGUIUtility.AddCursorRect(star, MouseCursor.Link);
            if (GUI.Button(star, ReviewStarContent, GUIStyle.none)) SetReviewCardOpen(!_reviewCardOpen);
        }


        private void SetReviewCardOpen(bool open)
        {
            if (!open && _reviewCardOpenedBySchedule)
            {
                FaceCueReviewRequest.Shared.Dismiss();
                _reviewCardOpenedBySchedule = false;
            }
            _reviewCardOpenPending = open;
            Repaint();
        }




        private Rect DrawReviewCard(FaceCueThemer th, float contentW)
        {
            float cardH = ReviewCardHeight(th, contentW);
            Rect row = GUILayoutUtility.GetRect(contentW, cardH, GUILayout.Width(contentW), GUILayout.Height(cardH));
            var card = new Rect(row.x + th.FaceCueHubSettingsPaddingLeft, row.y, ReviewCardWidth(th, contentW), cardH);
            float pad = th.FaceCueHubReviewCardPadding;
            float innerW = ReviewCardInnerWidth(th, contentW);

            FaceCueEditorDrawers.HeadlessBox(card, ReviewCardBodyHeight(th, innerW), inner =>
                {
                    float y = inner.y;
                    float headerH = ReviewHeaderHeight(th);
                    DrawReviewCardHeader(th, new Rect(inner.x, y, inner.width, headerH));
                    y += headerH + ReviewTitleGap;

                    float colW = ReviewColumnWidth(inner.width);
                    float colsH = ReviewColumnsHeight(th, inner.width);
                    GUIStyle body = ReviewBodyStyle(th);
                    if (ReviewRunInHeadings)
                    {
                        ReviewRunInTexts(th, out GUIContent problem, out GUIContent praise);
                        GUI.Label(new Rect(inner.x, y, colW, colsH), problem, body);
                        GUI.Label(new Rect(inner.xMax - colW, y, colW, colsH), praise, body);
                    }
                    else
                    {
                        float subH = ReviewSubtitleHeight(th);
                        float textY = y + subH + ReviewSubtitleGap;
                        float textH = colsH - subH - ReviewSubtitleGap;
                        GUIStyle subtitle = ReviewSubtitleStyle(th);
                        GUI.Label(new Rect(inner.x, y, colW, subH), ReviewProblemTitle, subtitle);
                        GUI.Label(new Rect(inner.xMax - colW, y, colW, subH), ReviewPraiseTitle, subtitle);
                        GUI.Label(new Rect(inner.x, textY, colW, textH), ReviewProblemText, body);
                        GUI.Label(new Rect(inner.xMax - colW, textY, colW, textH), ReviewPraiseText, body);
                    }
                    if (Event.current.type == EventType.Repaint)
                        EditorGUI.DrawRect(new Rect(Mathf.Round(inner.center.x), y + 2f, 1f, colsH - 2f),
                            FaceCueEditorDrawers.ClusterSectionCountBadgeBorder);
                    y += colsH + ReviewActionsGap;

                    DrawReviewCardActions(th, new Rect(inner.x, y, inner.width, ReviewButtonHeight));
                },
                overrideBackground: th.CalloutBoxBackground, overrideBorder: th.CalloutBoxBorder,
                overrideContentX: pad, overrideContentTop: pad, overrideContentBottom: th.FaceCueHubReviewCardBottomPadding,
                overrideOuterSpacing: 0f, overrideBottomSpacing: 0f, overrideBorderThickness: ReviewCardBorder);
            return card;
        }



        private void DrawReviewCardHeader(FaceCueThemer th, Rect row)
        {
            FaceCueReviewRequest schedule = FaceCueReviewRequest.Shared;
            GUIStyle link = LinkStyle(th, ReviewBodyStyle(th).fontSize);
            GUIStyle checkLabel = ReviewCheckLabelStyle(th);

            float dismissW = link.CalcSize(ReviewDismissLabel).x;
            float x = row.xMax - dismissW;
            if (DrawLink(new Rect(x, row.y, dismissW, row.height), ReviewDismissLabel, link)) SetReviewCardOpen(false);

            x -= ReviewHeaderControlGap + ReviewCheckboxSize;
            FaceCueEditorDrawers.Checkbox(
                new Rect(x, row.y + (row.height - ReviewCheckboxSize) * 0.5f, ReviewCheckboxSize, ReviewCheckboxSize),
                schedule.DontAskAgain,
                v => schedule.DontAskAgain = v);
            float labelW = checkLabel.CalcSize(ReviewDontAskLabel).x;
            x -= ReviewCheckboxLabelGap + labelW;
            GUI.Label(new Rect(x, row.y, labelW, row.height), ReviewDontAskLabel, checkLabel);

            GUIStyle title = ReviewTitleStyle(th);
            float titleW = title.CalcSize(ReviewCardTitle).x;

            float titleX = row.center.x - titleW * 0.5f;
            if (titleX + titleW > x - ReviewHeaderControlGap) titleX = row.x;
            GUI.Label(new Rect(titleX, row.y, titleW, row.height), ReviewCardTitle, title);
        }




        private void DrawReviewCardActions(FaceCueThemer th, Rect row)
        {
            FaceCueReviewRequest schedule = FaceCueReviewRequest.Shared;

            float discordW = ReviewButtonWidth(ReviewDiscordLabel);
            float emailW = ReviewButtonWidth(ReviewEmailLabel);
            float reviewW = ReviewButtonWidth(ReviewLeaveLabel);

            float x = row.x;
            ReviewButton(new Rect(x, row.y, discordW, row.height), ReviewDiscordLabel, null, () =>
            {
                schedule.HelpLinkOpened();
                Application.OpenURL(DiscordUrl);
            });
            x += discordW + ReviewButtonGap;
            ReviewButton(new Rect(x, row.y, emailW, row.height), ReviewEmailLabel, null, () =>
            {
                schedule.HelpLinkOpened();
                Application.OpenURL(SupportEmailUrl);
            });
            float leftEnd = x + emailW;

            float reviewX = row.xMax - reviewW;
            ReviewButton(new Rect(reviewX, row.y, reviewW, row.height), ReviewLeaveLabel, th.FaceCueHubReviewButtonColor, () =>
            {
                schedule.Reviewed();
                Application.OpenURL(ReviewUrl);
            });




            GUIStyle both = ReviewBothStyle(th);
            float bothW = both.CalcSize(ReviewBothText).x;
            float bothX = row.center.x - bothW * 0.5f;
            if (bothX < leftEnd + ReviewButtonGap || bothX + bothW > reviewX - ReviewButtonGap)
                bothX = (leftEnd + reviewX - bothW) * 0.5f;
            GUI.Label(new Rect(bothX, row.y, bothW, row.height), ReviewBothText, both);
        }

        private float ReviewButtonWidth(GUIContent label) => _bodyStyle.CalcSize(label).x + ReviewButtonPadding;


        private static void ReviewButton(Rect rect, GUIContent label, Color? accent, Action onClick)
            => FaceCueEditorDrawers.Button(rect, label, onClick, horizontalIndent: 0f,
                overrideBorder: accent, overrideLabelColor: accent);

        private static float FooterLinksHeight(FaceCueThemer th) => FaceCueLinkRow.Height(th);



        private void DrawFooterLinks(FaceCueThemer th, float contentW)
        {
            float boxH = FooterLinksHeight(th);
            Rect row = GUILayoutUtility.GetRect(contentW, boxH, GUILayout.Width(contentW), GUILayout.Height(boxH));
            float rowX = row.x + th.FaceCueHubSettingsPaddingLeft;
            float rowW = ReviewCardWidth(th, contentW);

            GUIStyle startupStyle = StartupLabelStyle();
            startupStyle.normal.textColor = th.FaceCueHubSettingsFieldColor;
            float startupW = startupStyle.CalcSize(StartupToggleLabel).x + ReviewCheckboxLabelGap + ReviewCheckboxSize
                + FooterBoxPadding * 2f;
            float linksW = Mathf.Max(80f, rowW - startupW - th.FaceCueHubSettingsColumnGap);

            FaceCueLinkRow.Draw(new Rect(rowX, row.y, linksW, boxH), th);
            FaceCueLinkRow.Box(new Rect(rowX + rowW - startupW, row.y, startupW, boxH), th, inner =>
            {
                float x = inner.x + FooterBoxPadding;
                float labelW = startupStyle.CalcSize(StartupToggleLabel).x;
                GUI.Label(new Rect(x, inner.y, labelW, inner.height), StartupToggleLabel, startupStyle);
                x += labelW + ReviewCheckboxLabelGap;
                FaceCueEditorDrawers.Checkbox(
                    new Rect(x, inner.y + (inner.height - ReviewCheckboxSize) * 0.5f, ReviewCheckboxSize, ReviewCheckboxSize),
                    WelcomeDismissed,
                    v => WelcomeDismissed = v);
            });
        }

        private const float FooterBoxPadding = 10f;


        private static bool DrawLink(Rect rect, GUIContent label, GUIStyle style)
        {
            EditorGUIUtility.AddCursorRect(rect, MouseCursor.Link);
            return GUI.Button(rect, label, style);
        }

        private GUIStyle LinkStyle(FaceCueThemer th, int fontSize)
        {
            if (_linkStyle == null)
            {
                _linkStyle = new GUIStyle(EditorStyles.label)
                {
                    alignment = TextAnchor.MiddleCenter,
                    padding = new RectOffset(0, 0, 0, 0),
                    margin = new RectOffset(0, 0, 0, 0),
                    wordWrap = false,
                };
                _linkStyle.normal.background = null;
                _linkStyle.hover.background = null;
                _linkStyle.active.background = null;
            }

            _linkStyle.fontSize = fontSize;
            _linkStyle.normal.textColor = th.FaceCueHubSectionSubtitleColor;
            _linkStyle.hover.textColor = th.FaceCueHubLinkHoverColor;
            _linkStyle.active.textColor = th.FaceCueHubLinkHoverColor;
            return _linkStyle;
        }


        private GUIStyle LinkGlyphStyle(FaceCueThemer th, int fontSize)
        {
            if (_linkGlyphStyle == null)
            {
                _linkGlyphStyle = new GUIStyle(EditorStyles.boldLabel)
                {
                    alignment = TextAnchor.MiddleCenter,
                    padding = new RectOffset(0, 0, 0, 0),
                    wordWrap = false,
                };
            }
            _linkGlyphStyle.fontSize = fontSize;
            return _linkGlyphStyle;
        }


        private GUIStyle ReviewCheckLabelStyle(FaceCueThemer th)
        {
            if (_reviewCheckLabelStyle == null)
            {
                _reviewCheckLabelStyle = new GUIStyle(EditorStyles.label)
                {
                    alignment = TextAnchor.MiddleRight,
                    padding = new RectOffset(0, 0, 0, 0),
                    wordWrap = false,
                };
            }
            _reviewCheckLabelStyle.fontSize = _bodyStyle.fontSize + _reviewFontStep;
            _reviewCheckLabelStyle.normal.textColor = th.FaceCueHubSettingsFieldColor;
            return _reviewCheckLabelStyle;
        }

        private GUIStyle ReviewTitleStyle(FaceCueThemer th)
        {
            if (_reviewTitleStyle == null)
            {
                _reviewTitleStyle = new GUIStyle(EditorStyles.boldLabel)
                {
                    alignment = TextAnchor.MiddleCenter,
                    wordWrap = false,
                };
            }
            _reviewTitleStyle.fontSize = th.FaceCueHubReviewCardTitleFontSize + _reviewFontStep;
            _reviewTitleStyle.normal.textColor = th.FaceCueHubSectionHeaderColor;
            return _reviewTitleStyle;
        }



        private const float ReviewFullSizeTextWidth = 640f;
        private const float ReviewSmallestTextWidth = 540f;

        private static int ReviewFontStep(float cardInnerWidth)
            => cardInnerWidth < ReviewSmallestTextWidth ? -2
                : cardInnerWidth < ReviewFullSizeTextWidth ? -1
                : 0;


        private GUIStyle ReviewBodyStyle(FaceCueThemer th)
        {
            if (_reviewBodyStyle == null) _reviewBodyStyle = new GUIStyle(_bodyStyle) { richText = true };
            _reviewBodyStyle.fontSize = _bodyStyle.fontSize + _reviewFontStep;
            _reviewBodyStyle.normal.textColor = th.FaceCueHubSettingsBodyColor;
            return _reviewBodyStyle;
        }



        private GUIStyle ReviewSubtitleStyle(FaceCueThemer th)
        {
            if (_reviewSubtitleStyle == null)
            {
                _reviewSubtitleStyle = new GUIStyle(EditorStyles.boldLabel)
                {
                    alignment = TextAnchor.MiddleCenter,
                    wordWrap = false,
                };
            }
            _reviewSubtitleStyle.fontSize = _bodyStyle.fontSize + 1 + _reviewFontStep;
            _reviewSubtitleStyle.normal.textColor = th.FaceCueHubSettingsTitleColor;
            return _reviewSubtitleStyle;
        }

        private GUIStyle ReviewBothStyle(FaceCueThemer th)
        {
            if (_reviewBothStyle == null)
            {
                _reviewBothStyle = new GUIStyle(EditorStyles.boldLabel)
                {
                    alignment = TextAnchor.MiddleCenter,
                    wordWrap = false,
                };
            }
            _reviewBothStyle.fontSize = _bodyStyle.fontSize + _reviewFontStep;
            _reviewBothStyle.normal.textColor = th.FaceCueHubSectionHeaderColor;
            return _reviewBothStyle;
        }



        private static void DrawRectBorder(Rect r, Color color, float t)
        {
            EditorGUI.DrawRect(new Rect(r.x, r.y, r.width, t), color);
            EditorGUI.DrawRect(new Rect(r.x, r.yMax - t, r.width, t), color);
            EditorGUI.DrawRect(new Rect(r.x, r.y, t, r.height), color);
            EditorGUI.DrawRect(new Rect(r.xMax - t, r.y, t, r.height), color);
        }

        private static Rect Inset(Rect r, float pad)
            => new Rect(r.x + pad, r.y + pad, r.width - pad * 2f, r.height - pad * 2f);

        private static Color Opaque(Color c) => new Color(c.r, c.g, c.b, 1f);

        private bool AssemblyDefinitionsEnabled()
        {
            if (_assemblyDefinitionsEnabled.HasValue) return _assemblyDefinitionsEnabled.Value;

            bool enabled = FaceCueAssemblyDefinitions.Enabled;
            _assemblyDefinitionsEnabled = enabled;
            return enabled;
        }



        private static void SetAssemblyDefinitionsEnabled(bool on)
        {
            if (on) FaceCueAssemblyDefinitions.Enable();
            else FaceCueAssemblyDefinitions.Disable();
        }



        private string IncompatibleIntegrationsNote()
        {
            if (_incompatibleNoteComputed) return _incompatibleNote;
            _incompatibleNoteComputed = true;

            string names = string.Empty;
            foreach (FaceCueIntegration integration in FaceCueDefineProvider.IncompatibleWithAssemblyDefinitions())
            {
                names = names.Length == 0
                    ? integration.DisplayName
                    : names + ", " + integration.DisplayName;
            }

            _incompatibleNote = names.Length == 0
                ? null
                : "These integrations can't compile while FaceCue's assembly definitions are "
                    + "on: " + names + ".";
            return _incompatibleNote;
        }

        private void EnsureStyles()
        {
            if (_glyphStyle == null)
            {
                _glyphStyle = new GUIStyle(EditorStyles.label)
                {
                    alignment = TextAnchor.MiddleCenter,
                    fontSize = 54,
                };
            }
            if (_toolLabelStyle == null)
            {
                _toolLabelStyle = new GUIStyle(EditorStyles.label)
                {
                    alignment = TextAnchor.MiddleCenter,
                    fontStyle = FontStyle.Bold,
                    wordWrap = true,
                };
            }
            if (_sectionHeaderStyle == null)
            {
                _sectionHeaderStyle = new GUIStyle(EditorStyles.boldLabel)
                {
                    alignment = TextAnchor.LowerCenter,
                    wordWrap = true,
                };
            }
            if (_sectionSubStyle == null)
            {
                _sectionSubStyle = new GUIStyle(EditorStyles.label)
                {
                    alignment = TextAnchor.LowerCenter,
                    wordWrap = true,
                };
            }
            if (_settingsHeaderStyle == null)
            {
                _settingsHeaderStyle = new GUIStyle(EditorStyles.boldLabel)
                {
                    alignment = TextAnchor.MiddleLeft,
                    fontSize = 12,
                };
            }
            if (_segmentLabelStyle == null)
            {
                _segmentLabelStyle = new GUIStyle(EditorStyles.miniLabel)
                {
                    alignment = TextAnchor.MiddleCenter,
                    fontStyle = FontStyle.Bold,
                    fontSize = 11,
                    padding = new RectOffset(0, 0, 0, 0),
                    wordWrap = false,
                };
            }
            if (_bodyStyle == null)
            {
                _bodyStyle = new GUIStyle(EditorStyles.label)
                {
                    alignment = TextAnchor.UpperLeft,
                    fontSize = 11,
                    wordWrap = true,
                };
            }
        }
    }
}
#endif
