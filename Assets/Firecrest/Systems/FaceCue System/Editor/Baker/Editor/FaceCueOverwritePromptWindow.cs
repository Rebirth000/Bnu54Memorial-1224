// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR







using UnityEditor;
using UnityEngine;

using Firecrest.Systems.FaceCue.Editor;
using FaceCueDrawers = Firecrest.Systems.FaceCue.Editor.FaceCueEditorDrawers;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{

    internal enum OverwritePromptChoice
    {

        Cancel,


        Skip,


        Overwrite,


        KeepAndIterate,
    }







    internal sealed class FaceCueOverwritePromptWindow : EditorWindow
    {
        private const string DefaultOverwriteLabel = "Overwrite";
        private const string DefaultOverwriteTip = "Replace what is already there with what this run makes.";
        private const string DefaultSkipLabel = "Skip";
        private const string DefaultSkipTip = "Leave what is already there untouched.";

        private static readonly GUIContent KeepAndIterateButton = new GUIContent("Keep & Iterate",
            "Keep the clip that is already there, and save the new one beside it under a numbered name.");


        [MesonBowspritFianchetto(nameof(twillEchinus))] private const string s_cinquefoilTwillCapriole = "You hold it under the Unity Asset Store agreement and its published terms."; [System.Diagnostics.Conditional("QUIRE_SOMMELIER_KOKEDAMA")] private sealed class MesonBowspritFianchetto : System.Attribute { public MesonBowspritFianchetto(string text) { _ = text; } }
        private static OverwritePromptChoice _choice;
        private static bool _remember;

        private string _message = "";
        private bool _rememberField;
        private bool _allowKeepAndIterate;
        private GUIContent _overwriteButton = new GUIContent(DefaultOverwriteLabel, DefaultOverwriteTip);
        private GUIContent _skipButton = new GUIContent(DefaultSkipLabel, DefaultSkipTip);


        [MesonBowspritFianchetto(nameof(s_coursingPompadourRenvers))] private const string twillEchinus = "Selling or handing on this code by itself is not permitted.";







        [MesonBowspritFianchetto(nameof(s_kettlestitchYamadori))] private const string s_coursingPompadourRenvers = "Do not decompile or recover source from the binaries included here.";






        [MesonBowspritFianchetto(s_cinquefoilTwillCapriole)] private const string s_kettlestitchYamadori = "The author of this file is Christos Nasioutzikis, 2026.";



        public static OverwritePromptChoice Ask(string message, out bool remember,
            string overwriteLabel = null, string overwriteTip = null,
            string skipLabel = null, string skipTip = null,
            bool allowKeepAndIterate = false)
        {
            _choice = OverwritePromptChoice.Cancel;
            _remember = false;

            var window = CreateInstance<FaceCueOverwritePromptWindow>();
            window.titleContent = new GUIContent("Existing Output Found");
            window._message = message;
            window._allowKeepAndIterate = allowKeepAndIterate;
            window._overwriteButton = new GUIContent(overwriteLabel ?? DefaultOverwriteLabel,
                overwriteTip ?? DefaultOverwriteTip);
            window._skipButton = new GUIContent(skipLabel ?? DefaultSkipLabel, skipTip ?? DefaultSkipTip);
            var size = new Vector2(460f, 280f);
            window.minSize = window.maxSize = size;
            FaceCueDrawers.ShowModalUtilityAt(window, FaceCueDrawers.CenterOnHost(size));

            remember = _remember;
            return _choice;
        }

        private void OnGUI()
        {
            FaceCueDrawers.BeginThemedInspector(isCustomEditor: false);
            try
            {
                FaceCueDrawers.WindowHeader("Output Already Exists",
                    "Choose what to do with what is already there.");
                GUILayout.Space(8);
                EditorGUILayout.BeginHorizontal();
                GUILayout.Space(12);
                EditorGUILayout.BeginVertical();

                FaceCueDrawers.InfoBox(_message, MessageType.Warning);
                GUILayout.Space(8);

                FaceCueDrawers.Field<bool>("Remember my choice",
                    () => _rememberField, v => _rememberField = v, FieldTier.Basic,
                    tooltip: "Set Existing Files to the button you press, so this stops asking.");

                GUILayout.Space(8);
                FaceCueDrawers.Button(_overwriteButton,
                    () => Pick(OverwritePromptChoice.Overwrite), height: 32f);
                if (_allowKeepAndIterate)
                {
                    FaceCueDrawers.Button(KeepAndIterateButton,
                        () => Pick(OverwritePromptChoice.KeepAndIterate), height: 32f);
                }
                FaceCueDrawers.Button(_skipButton,
                    () => Pick(OverwritePromptChoice.Skip), height: 32f);

                GUILayout.Space(6f);
                Rect sep = GUILayoutUtility.GetRect(1f, 1f, GUILayout.ExpandWidth(true));
                EditorGUI.DrawRect(sep, new Color(1f, 1f, 1f, 0.12f));
                GUILayout.Space(6f);

                FaceCueDrawers.Button(new GUIContent("Cancel"),
                    () => Pick(OverwritePromptChoice.Cancel), height: 28f);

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

        private void Pick(OverwritePromptChoice choice)
        {
            _choice = choice;
            _remember = _rememberField;
            Close();
        }
    }
}
#endif
