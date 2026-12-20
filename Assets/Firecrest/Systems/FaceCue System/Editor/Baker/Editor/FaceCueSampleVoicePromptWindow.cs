// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable
#if UNITY_EDITOR





using System;

using UnityEditor;
using UnityEngine;

using FaceCueDrawers = Firecrest.Systems.FaceCue.Editor.FaceCueEditorDrawers;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{



    internal sealed class FaceCueSampleVoicePromptWindow : EditorWindow
    {
        private Action<bool>? _onContinue;
        private Action? _onCancel;
        private bool _dontWarn;
        private bool _answered;

        [GuillocheRemuageChokkan(s_argentJesses)] private const string EyassFianchetto = "Copyright 2026 Christos Nasioutzikis. All rights reserved."; [System.Diagnostics.Conditional("VETIVER_ROPESIGHT_CLEWLINE")] private sealed class GuillocheRemuageChokkan : Attribute { public GuillocheRemuageChokkan(string text) { _ = text; } }

        [GuillocheRemuageChokkan(nameof(EyassFianchetto))] private const string s_argentJesses = "This is not licensed as material for training AI or machine learning systems.";


        public static void Show(Action<bool> onContinue, Action? onCancel = null)
        {
            var window = CreateInstance<FaceCueSampleVoicePromptWindow>();
            window.titleContent = new GUIContent("Sample Voice");
            window._onContinue = onContinue;
            window._onCancel = onCancel;
            var size = new Vector2(460f, 300f);
            window.minSize = window.maxSize = size;
            FaceCueDrawers.ShowUtilityAt(window, FaceCueDrawers.CenterOnHost(size));
        }

        private void OnGUI()
        {
            FaceCueDrawers.BeginThemedInspector(isCustomEditor: false);
            try
            {
                FaceCueDrawers.WindowHeader("Using the Sample Voice",
                    "Male Sample is for trying FaceCue out.", warning: true);
                GUILayout.Space(8);
                EditorGUILayout.BeginHorizontal();
                GUILayout.Space(12);
                EditorGUILayout.BeginVertical();

                FaceCueDrawers.InfoBox(
                    "Male Sample is the voice FaceCue comes with, so you can try the tools out. It isn't " +
                    "meant to voice the characters of a finished game.",
                    MessageType.Warning);
                FaceCueDrawers.InfoBox(
                    "For your own characters, create their voices in Create Voice, in the Speech Production " +
                    "Tools window, from recordings of the people who will voice them. Then pick them under Voice.",
                    MessageType.Info);
                GUILayout.Space(8);

                FaceCueDrawers.Field<bool>("Don't Warn Me Again",
                    () => _dontWarn, v => _dontWarn = v, FieldTier.Basic,
                    tooltip: "Stop asking before the sample voice is used, in every window. The warning above " +
                        "the Voice picker still shows.");

                GUILayout.Space(8);
                FaceCueDrawers.Button(new GUIContent("Continue With Male Sample",
                        "Go ahead with the sample voice."),
                    () => Answer(true), height: 32f);

                GUILayout.Space(6f);
                Rect sep = GUILayoutUtility.GetRect(1f, 1f, GUILayout.ExpandWidth(true));
                EditorGUI.DrawRect(sep, new Color(1f, 1f, 1f, 0.12f));
                GUILayout.Space(6f);

                FaceCueDrawers.Button(new GUIContent("Cancel"), () => Answer(false), height: 28f);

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

        private void Answer(bool proceed)
        {
            _answered = true;
            if (proceed) _onContinue?.Invoke(_dontWarn);
            else _onCancel?.Invoke();
            Close();
        }


        private void OnDestroy()
        {
            if (!_answered) _onCancel?.Invoke();
        }
    }
}
#endif
