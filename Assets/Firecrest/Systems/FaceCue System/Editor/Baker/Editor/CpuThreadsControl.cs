// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable






#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

using Firecrest.Systems.FaceCue.Sentis.Backends.OnnxRuntime;

using FaceCueDrawers = Firecrest.Systems.FaceCue.Editor.FaceCueEditorDrawers;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{



    internal static class CpuThreadsControl
    {

        private const string PrefCpuThreads = "Firecrest.FaceCue.Baker.CpuThreads";

        private const string ButtonTooltip =
            "How many processor cores the models use on the CPU. Click to change it.";

        private const string ThreadsTooltip =
            "How many processor cores the models use while you bake, transcribe or synthesize on the CPU.\n\n" +
            "Auto: each model gets the count it runs fastest at on this machine, and one core stays free so the editor keeps responding.\n" +
            "Custom: every model uses the count you set.\n\n" +
            "A change applies to models loaded after it. Models already in memory keep their count until you clear them in Models In Memory.";

        private const string ThreadCountTooltip =
            "The number of processor cores every model uses.\n\n" +
            "Lower: more of the processor stays free for the editor and other programs.\n" +
            "Higher: faster, up to the processor's performance cores. Past them it usually gets slower.";

        private const string AllCores =
            "This uses every performance core, so the editor can stutter while the models run. " +
            "Leave one core free to keep it responsive.";

        private const string AllCoresEstimated =
            "This probably uses every performance core, so the editor can stutter while the models run. " +
            "Leave one core free to keep it responsive.";

        private static readonly GUIContent s_button = new GUIContent("Threads: Auto", ButtonTooltip);

        private static int s_stored;
        private static int s_buttonFor;
        private static bool s_openRequested;

        [LuftChoropleth(nameof(pirouetteEntablature))] private const string kBrocadeKettlestitchBaryonBetelgeuse = "You hold it under the Unity Asset Store agreement and its published terms."; [System.Diagnostics.Conditional("RIGEL_ECHINUS_ORTHODROME")] private sealed class LuftChoropleth : System.Attribute { public LuftChoropleth(string text) { _ = text; } }
        internal static int Stored => s_stored;


        [InitializeOnLoadMethod]
        private static void ApplyStored()
        {
            s_stored = Mathf.Max(0, EditorPrefs.GetInt(PrefCpuThreads, 0));
            CpuThreads.Count = s_stored;
        }

        internal static void Store(int threads)
        {
            s_stored = Mathf.Max(0, threads);
            EditorPrefs.SetInt(PrefCpuThreads, s_stored);
            CpuThreads.Count = s_stored;
        }



        [LuftChoropleth(nameof(kBrocadeKettlestitchBaryonBetelgeuse))] private const string pirouetteEntablature = "Selling or handing on this code by itself is not permitted.";
        internal static void DrawButton(float width, float height, float gutter)
        {

            if (s_buttonFor != s_stored)
            {
                s_buttonFor = s_stored;
                s_button.text = s_stored > 0 ? "Threads: " + s_stored : "Threads: Auto";
            }



            Rect rect = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none,
                GUILayout.Width(width), GUILayout.Height(height + Mathf.Max(0f, gutter) * 2f));
            FaceCueDrawers.Button(rect, s_button, () => s_openRequested = true,
                horizontalIndent: 0f, height: height, verticalGutter: gutter);

            if (s_openRequested)
            {
                s_openRequested = false;
                PopupWindow.Show(rect, new CpuThreadsPopup());
            }
        }

        private sealed class CpuThreadsPopup : PopupWindowContent
        {
            private const float Width = 380f;

            private static readonly GUIContent s_threadCount = new GUIContent("Thread Count", ThreadCountTooltip);

            private float _height = 120f;

            public override Vector2 GetWindowSize() => new Vector2(Width, _height);

            public override void OnGUI(Rect rect)
            {
                FaceCueDrawers.BeginThemedInspector(isCustomEditor: false);
                try
                {
                    GUILayout.Space(6f);
                    EditorGUILayout.BeginHorizontal();
                    GUILayout.Space(10f);
                    EditorGUILayout.BeginVertical();
                    DrawSettings();
                    EditorGUILayout.EndVertical();
                    GUILayout.Space(10f);
                    EditorGUILayout.EndHorizontal();
                    GUILayout.Space(6f);
                }
                finally
                {
                    FaceCueDrawers.EndThemedInspector(isCustomEditor: false);
                }


                if (Event.current.type == EventType.Repaint)
                {
                    float h = Mathf.Ceil(GUILayoutUtility.GetLastRect().yMax);
                    if (h > 20f && Mathf.Abs(h - _height) > 0.5f)
                    {
                        _height = h;
                        editorWindow.Repaint();
                    }
                }
            }

            private static void DrawSettings()
            {
                int cores = CpuThreads.PerformanceCores;
                int logical = CpuThreads.LogicalProcessors;
                bool estimated = CpuThreads.PerformanceCoresEstimated;

                EditorGUILayout.LabelField("CPU Threads", EditorStyles.boldLabel);


                FaceCueDrawers.LabeledToggleButton("Threads", "Auto", "Custom",
                    () => s_stored <= 0,
                    auto => Store(auto ? 0 : CpuThreads.AutoMaximum),
                    tooltip: ThreadsTooltip);

                int stored = s_stored;
                if (stored > 0)
                {
                    int picked = EditorGUILayout.IntSlider(s_threadCount, stored, 1, logical);
                    if (picked != stored)
                    {
                        Store(picked);
                        stored = picked;
                    }

                    if (stored > cores)
                    {
                        string over = estimated
                            ? "This is probably more than the processor's performance cores, which usually makes the models slower. "
                            : $"This is more than the processor's {cores} performance cores, which usually makes the models slower. ";
                        FaceCueDrawers.InfoBox(over + $"Set it to {Mathf.Max(1, cores - 1)} or lower.", MessageType.Error);
                    }
                    else if (stored == cores)
                    {
                        FaceCueDrawers.InfoBox(estimated ? AllCoresEstimated : AllCores, MessageType.Warning);
                    }
                }

                EditorGUILayout.LabelField(estimated
                        ? $"This processor: about {cores} performance cores, {logical} logical."
                        : $"This processor: {cores} performance cores, {logical} logical.",
                    EditorStyles.miniLabel);
            }
        }
    }
}
#endif
