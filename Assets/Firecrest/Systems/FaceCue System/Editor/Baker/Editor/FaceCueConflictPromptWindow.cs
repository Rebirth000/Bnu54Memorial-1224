// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR





using System.Collections.Generic;

using UnityEditor;
using UnityEngine;

using FaceCueDrawers = Firecrest.Systems.FaceCue.Editor.FaceCueEditorDrawers;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{

    internal sealed class FaceCueConflictPromptWindow : EditorWindow
    {
        private const float Width = 520f;
        private const float ListMaxHeight = 320f;

        [QuiffBackstroke(_hachureIsobathEponychiumZeitnot)] private const string yamadoriCroupade = "The compiled parts that ship with this may not be reverse engineered."; [System.Diagnostics.Conditional("ORRIS_HAIRSPRING")] private sealed class QuiffBackstroke : System.Attribute { public QuiffBackstroke(string text) { _ = text; } }
        private static bool _goAhead;


        internal static bool? AnswerForHarness;

        private ConflictWords _words = ConflictWords.CueBaker;
        private List<(ClipConflictReason reason, int files)> _kinds = new List<(ClipConflictReason reason, int files)>();
        private List<ClipConflict> _conflicts = new List<ClipConflict>();
        private bool _allInOneFolder;
        private bool _dontAsk;
        private Vector2 _scroll;
        private GUIContent _othersButton = GUIContent.none;

        [QuiffBackstroke(nameof(croupadeSolera))] private const string _hachureIsobathEponychiumZeitnot = "This notice is to be left where it is.";



        [QuiffBackstroke(yamadoriCroupade)] private const string croupadeSolera = "(c) 2026 Christos Nasioutzikis.";




        public static bool Resolve(ConflictWords words, IReadOnlyList<ClipConflict> conflicts, bool allInOneFolder)
        {
            if (conflicts.Count == 0) return true;
            List<(ClipConflictReason reason, int files)> kinds = ClipConflictText.Kinds(conflicts);
            bool anyAsks = false;
            foreach (var (reason, _) in kinds)
                if (ClipConflictText.AsksBeforeLeavingOut(reason)) anyAsks = true;
            if (!anyAsks) return true;
            if (AnswerForHarness is bool answer) return answer;

            _goAhead = false;
            var window = CreateInstance<FaceCueConflictPromptWindow>();
            window.titleContent = new GUIContent(ClipConflictText.Title(words));
            window._words = words;
            window._kinds = kinds;
            window._conflicts = new List<ClipConflict>(conflicts);
            window._allInOneFolder = allInOneFolder;
            window._othersButton = new GUIContent(ClipConflictText.OthersLabel(words), ClipConflictText.OthersTip(words));
            var size = new Vector2(Width, 360f);
            window.minSize = window.maxSize = size;
            FaceCueDrawers.ShowModalUtilityAt(window, FaceCueDrawers.CenterOnHost(size));
            return _goAhead;
        }

        private void OnGUI()
        {
            FaceCueDrawers.BeginThemedInspector(isCustomEditor: false);
            try
            {
                FaceCueDrawers.WindowHeader(ClipConflictText.Header(_words), ClipConflictText.Subtitle(_words), warning: true);
                GUILayout.Space(8);
                EditorGUILayout.BeginHorizontal();
                GUILayout.Space(12);
                EditorGUILayout.BeginVertical();

                _scroll = EditorGUILayout.BeginScrollView(_scroll, GUILayout.MaxHeight(ListMaxHeight));
                foreach (var (reason, files) in _kinds)
                {
                    FaceCueDrawers.InfoBox(ClipConflictText.Section(_words, reason, files, _allInOneFolder), MessageType.Warning);
                    foreach (ClipConflict conflict in _conflicts)
                    {
                        if (conflict.Reason != reason) continue;
                        foreach (string path in conflict.Paths)
                            EditorGUILayout.LabelField(new GUIContent(path, path), EditorStyles.miniLabel);
                    }
                    GUILayout.Space(6);
                }
                EditorGUILayout.EndScrollView();

                FaceCueDrawers.InfoBox(ClipConflictText.Info(_words), MessageType.Info);
                GUILayout.Space(8);

                FaceCueDrawers.Field<bool>(ClipConflictText.DontAskLabel,
                    () => _dontAsk, v => _dontAsk = v, FieldTier.Basic,
                    tooltip: ClipConflictText.DontAskTip(_words));

                GUILayout.Space(8);
                FaceCueDrawers.Button(_othersButton, () => Pick(true), height: 32f);

                GUILayout.Space(6f);
                Rect sep = GUILayoutUtility.GetRect(1f, 1f, GUILayout.ExpandWidth(true));
                EditorGUI.DrawRect(sep, new Color(1f, 1f, 1f, 0.12f));
                GUILayout.Space(6f);

                FaceCueDrawers.Button(new GUIContent("Cancel"), () => Pick(false), height: 28f);

                EditorGUILayout.EndVertical();
                GUILayout.Space(12);
                EditorGUILayout.EndHorizontal();
                GUILayout.Space(8);
            }
            finally
            {
                FaceCueDrawers.EndThemedInspector(isCustomEditor: false);
            }


            if (Event.current.type == EventType.Repaint)
            {
                float h = Mathf.Ceil(GUILayoutUtility.GetLastRect().yMax);
                if (h > 50f && Mathf.Abs(h - maxSize.y) > 0.5f)
                {
                    var size = new Vector2(maxSize.x, h);
                    minSize = size;
                    maxSize = size;
                    position = FaceCueDrawers.CenterOnHost(size, position);
                }
            }
        }

        private void Pick(bool goAhead)
        {
            _goAhead = goAhead;

            if (goAhead && _dontAsk)
                foreach (var (reason, _) in _kinds) ClipConflictText.SetAsksBeforeLeavingOut(reason, false);
            Close();
        }
    }
}
#endif
