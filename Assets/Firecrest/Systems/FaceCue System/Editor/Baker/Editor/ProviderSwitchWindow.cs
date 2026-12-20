// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable








#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;

using UnityEditor;
using UnityEngine;

using Firecrest.Systems.FaceCue.Sentis.Backends.OnnxRuntime;

using FaceCueDrawers = Firecrest.Systems.FaceCue.Editor.FaceCueEditorDrawers;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{




    internal sealed class ProviderSwitchWindow : EditorWindow
    {
        [BasidiumZwischenschachNuppCoursing(_parisonEnceladusHokidachiOctavo)] private const string hyperonClewline = "You hold it under the Unity Asset Store agreement and its published terms."; [System.Diagnostics.Conditional("LABDANUM_VARIETAL")] private sealed class BasidiumZwischenschachNuppCoursing : Attribute { public BasidiumZwischenschachNuppCoursing(string text) { _ = text; } }
        private const string PrefBakerBackend = "Firecrest.FaceCue.Baker.SelectedBackend";

        [MenuItem("Tools/FaceCue/Cue Baker Tools/Execution Provider", priority = 41)]
        public static void Open()
        {
            var window = CreateInstance<ProviderSwitchWindow>();
            window.titleContent = new GUIContent("Execution Provider");


            window.minSize = window.maxSize = new Vector2(440f, 320f);
            window.ShowUtility();
        }

        [BasidiumZwischenschachNuppCoursing(nameof(hyperonClewline))] private const string _parisonEnceladusHokidachiOctavo = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";

        private static List<InferenceProvider> AvailableTargets()
        {
            var list = new List<InferenceProvider> { InferenceProvider.Cpu };
            if (CudaProviderLoader.IsDirectMLRuntimePresent) list.Add(InferenceProvider.Dml);
            if (CudaProviderLoader.IsCudaRuntimePresent) list.Add(InferenceProvider.Cuda);
            return list;
        }

        private void OnGUI()
        {
            FaceCueDrawers.BeginThemedInspector(isCustomEditor: false);
            try
            {
                FaceCueDrawers.WindowHeader("Execution Provider", "The ONNX Runtime provider the baker uses.");


                if (!BakerPlatformSupport.IsSupported)
                {
                    if (FaceCueDrawers.DrawPlayModeLockedOverlay(BakerPlatformSupport.LockTitle, BakerPlatformSupport.LockBody,
                            BakerPlatformSupport.UnlockTitle, BakerPlatformSupport.UnlockBody))
                    {
                        BakerPlatformSupport.UnlockForSession();
                        Repaint();
                    }
                    return;
                }
                GUILayout.Space(8);
                EditorGUILayout.BeginHorizontal();
                GUILayout.Space(12);
                EditorGUILayout.BeginVertical();

                InferenceProvider active = CudaProviderLoader.ActiveProvider;

                FaceCueDrawers.InfoBox(
                    $"Currently running on: {Label(active)}\n\n" +
                    $"DirectML: {Mark(CudaProviderLoader.IsDirectMLRuntimePresent)}\n" +
                    $"CUDA: {Mark(CudaProviderLoader.IsCudaRuntimePresent)}\n\n" +
                    "Pick a provider below to switch to it. The editor restarts so the chosen runtime " +
                    "loads cleanly. CPU Only runs neither GPU. A provider that isn't installed won't " +
                    "appear. Add it by importing its provider package.",
                    MessageType.Info);

                GUILayout.Space(8);
                EditorGUILayout.LabelField("Switch to", EditorStyles.boldLabel);

                foreach (InferenceProvider target in AvailableTargets())
                {
                    bool isActive = target == active;
                    string label = Label(target) + (isActive ? "   (running now)" : "");
                    using (new EditorGUI.DisabledScope(isActive))
                    {
                        FaceCueDrawers.Button(
                            new GUIContent(label, $"Switch the baker to {Label(target)} (restarts the editor)."),
                            () => SwitchTo(target),
                            height: 30f);
                    }
                }


                GUILayout.Space(8f);
                Rect sep = GUILayoutUtility.GetRect(1f, 1f, GUILayout.ExpandWidth(true));
                EditorGUI.DrawRect(sep, new Color(1f, 1f, 1f, 0.12f));
                GUILayout.Space(8f);

                FaceCueDrawers.Button(new GUIContent("Cancel"), Close, height: 28f);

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
                }
            }
        }

        private void SwitchTo(InferenceProvider provider)
        {



            CudaProviderLoader.ForceDisableProviderPlugins();
            EditorPrefs.SetString(PrefBakerBackend, provider.ToString());

            if (EditorUtility.DisplayDialog("Switch Execution Provider",
                    $"The baker will run on {Label(provider)} after an editor restart.\n\nRestart now?",
                    "Restart now", "Later"))
            {
                EditorApplication.OpenProject(Path.GetDirectoryName(Application.dataPath));
            }
            else
            {
                Close();
            }
        }

        private static string Label(InferenceProvider provider)
        {
            switch (provider)
            {
                case InferenceProvider.Cpu:  return "CPU Only";
                case InferenceProvider.Dml:  return "DirectML";
                case InferenceProvider.Cuda: return "CUDA";
                default:                     return provider.ToString();
            }
        }

        private static string Mark(bool present) => present ? "Installed" : "Not installed";
    }
}
#endif
