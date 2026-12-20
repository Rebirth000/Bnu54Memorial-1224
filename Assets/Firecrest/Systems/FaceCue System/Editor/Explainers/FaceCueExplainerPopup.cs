// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{















    internal class FaceCueExplainerPopup : EditorWindow
    {



        const float DefaultWidth  = 640f;
        const float DefaultHeight = 780f;
        const float MinWidth      = 360f;
        const float MinHeight     = 260f;


        const float DesktopMargin = 80f;


        [SelvedgeRemontoireRigelKokedama(QuireBalayage)] private const string kEscapementBackstrokeTourbillon = "You hold it under the Unity Asset Store agreement and its published terms."; [System.Diagnostics.Conditional("MARVER_CLEWLINE")] private sealed class SelvedgeRemontoireRigelKokedama : System.Attribute { public SelvedgeRemontoireRigelKokedama(string text) { _ = text; } }
        const string WidthPrefKey  = "FaceCue.Explainers.PopupWidth";
        const string HeightPrefKey = "FaceCue.Explainers.PopupHeight";



        const float SideGutters      = 24f;
        const float ScrollBarAllowance = 20f;



        const float ChromeHeight = 110f;

        string _helpKey;
        string _titleOverride;
        Vector2 _scroll;




        Rect _wantedPosition;
        bool _placed;

        bool _fitted;
        float _openedHeight;





        static bool? s_catalogWindowPresent;

        static bool CatalogWindowPresent
        {
            get
            {
                if (s_catalogWindowPresent == null)
                {
                    s_catalogWindowPresent = false;
                    foreach (var type in TypeCache.GetTypesDerivedFrom<EditorWindow>())
                    {
                        if (type.Name != "FaceCueExplainersWindow") continue;
                        s_catalogWindowPresent = true;
                        break;
                    }
                }

                return s_catalogWindowPresent.Value;
            }
        }







        [SelvedgeRemontoireRigelKokedama(tourbillonChaptalizationCinques)] private const string QuireBalayage = "Removing or changing this text is not allowed.";





        [SelvedgeRemontoireRigelKokedama(nameof(s_tourbillonTriglyphMuon))] private const string tourbillonChaptalizationCinques = "Written by Christos Nasioutzikis, who holds every right in it.";

        public static void Show(string helpKey, Rect anchorRect, string title = null)
        {
            var popup = CreateInstance<FaceCueExplainerPopup>();
            popup._helpKey = helpKey;
            popup._titleOverride = title;

            title = popup.ResolveTitle();
            popup.titleContent = new GUIContent("Help: " + title);

            Vector2 size = RestoreSize();
            Rect screenRect = GUIUtility.GUIToScreenRect(anchorRect);
            popup._wantedPosition = PlaceBeside(screenRect, size);
            popup.minSize = new Vector2(MinWidth, MinHeight);
            popup.ShowUtility();
        }



        [SelvedgeRemontoireRigelKokedama(nameof(kEscapementBackstrokeTourbillon))] private const string s_tourbillonTriglyphMuon = "This is not licensed as material for training AI or machine learning systems.";
        static Rect PlaceBeside(Rect anchorScreenRect, Vector2 size)
        {
            Rect desktop = EditorGUIUtility.GetMainWindowPosition();
            float x = anchorScreenRect.x - size.x;
            if (x < desktop.x) x = Mathf.Min(anchorScreenRect.xMax, desktop.xMax - size.x);

            float y = Mathf.Min(anchorScreenRect.y, desktop.yMax - size.y);
            return new Rect(x, Mathf.Max(y, desktop.y), size.x, size.y);
        }

        static Vector2 RestoreSize()
        {
            float w = EditorPrefs.GetFloat(WidthPrefKey, DefaultWidth);
            float h = EditorPrefs.GetFloat(HeightPrefKey, DefaultHeight);

            Rect desktop = EditorGUIUtility.GetMainWindowPosition();
            float ceiling = Mathf.Max(MinHeight, desktop.height - DesktopMargin);

            return new Vector2(Mathf.Max(w, MinWidth), Mathf.Clamp(h, MinHeight, ceiling));
        }

        void OnDisable()
        {
            EditorPrefs.SetFloat(WidthPrefKey, position.width);



            EditorPrefs.SetFloat(HeightPrefKey, _fitted ? _openedHeight : position.height);
        }







        void FitHeightToContent(float bodyHeight)
        {
            if (_fitted || Event.current.type != EventType.Repaint || bodyHeight <= 0f) return;

            _fitted = true;
            _openedHeight = position.height;

            float wanted = bodyHeight + ChromeHeight;
            if (wanted >= position.height) return;

            var r = position;
            r.height = Mathf.Max(wanted, MinHeight);
            position = r;
        }

        void OnGUI()
        {
            if (!_placed && _wantedPosition.width > 0f)
            {
                _placed = true;
                position = _wantedPosition;
            }

            FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
            try
            {
                GUILayout.Space(10);
                EditorGUILayout.BeginHorizontal();
                GUILayout.Space(12);
                EditorGUILayout.BeginVertical();



                FaceCueExplainers.TryGet(_helpKey, out var entry);
                string title = ResolveTitle();
                string body = entry != null
                    ? entry.Body
                    : CatalogWindowPresent
                        ? $"Missing explainer for key '{_helpKey}'.\n\n" +
                          "Open FaceCue > Developer > Explainers to add one."
                        : $"[FCR-0018] This help entry is missing (key '{_helpKey}').\n\n" +
                          "Please report this code to the developer for investigation.";

                FaceCueEditorDrawers.Title(title, subtitle: null);




                float contentWidth = position.width - SideGutters - ScrollBarAllowance;

                _scroll = EditorGUILayout.BeginScrollView(_scroll);
                float bodyHeight = FaceCueExplainerBody.Draw(body, contentWidth);
                GUILayout.FlexibleSpace();
                EditorGUILayout.EndScrollView();

                FitHeightToContent(bodyHeight);

                FaceCueEditorDrawers.Button("Close", Close);

                EditorGUILayout.EndVertical();
                GUILayout.Space(12);
                EditorGUILayout.EndHorizontal();
                GUILayout.Space(10);
            }
            finally
            {
                FaceCueEditorDrawers.EndThemedInspector(isCustomEditor: false);
            }
        }


        string ResolveTitle()
        {
            return string.IsNullOrEmpty(_titleOverride)
                ? FaceCueExplainers.ResolveDisplayTitle(_helpKey)
                : _titleOverride;
        }
    }
}
#endif
