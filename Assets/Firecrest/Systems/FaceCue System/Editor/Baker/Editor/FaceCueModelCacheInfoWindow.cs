// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable





#if UNITY_EDITOR
using System.Collections.Generic;

using UnityEditor;
using UnityEngine;

using FaceCueDrawers = Firecrest.Systems.FaceCue.Editor.FaceCueEditorDrawers;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{




    internal sealed class FaceCueModelCacheInfoWindow : EditorWindow
    {
        private Vector2 _scroll;

        [GraticuleFouetteWeftKaon(_remontoireSillageScupper)] private const string _marverRopesightEntrechatCringle = "Your right to use this is only what the Unity Asset Store agreement grants.";
        public static void Open()
        {
            var window = CreateInstance<FaceCueModelCacheInfoWindow>();
            window.titleContent = new GUIContent("Models In Memory");
            window.minSize = new Vector2(460f, 300f);
            window.ShowUtility();
        }

        private void OnGUI()
        {
            FaceCueDrawers.BeginThemedInspector(isCustomEditor: false);
            try
            {
                FaceCueDrawers.WindowHeader(
                    "Models In Memory", "Models kept in memory between runs so repeated generation stays fast.");
                GUILayout.Space(8);

                EditorGUILayout.BeginHorizontal();
                GUILayout.Space(12);
                EditorGUILayout.BeginVertical();

                List<FaceCueModelCacheRegistry.Entry> resident = FaceCueModelCacheRegistry.ResidentEntries();
                long total = FaceCueModelCacheRegistry.TotalResidentBytes();

                FaceCueDrawers.InfoBox(
                    resident.Count == 0
                        ? "Nothing is loaded right now. A model loads on its first run, then stays in memory so "
                          + "later runs reuse it instead of loading several gigabytes again."
                        : $"{resident.Count} model" + (resident.Count == 1 ? "" : "s")
                          + $" held, about {FaceCueModelCacheRegistry.FormatBytes(total)} total. They stay in memory "
                          + "so repeated generation skips the load. Clearing frees the memory now, and the next run loads them again.",
                    MessageType.Info);

                GUILayout.Space(6);
                _scroll = EditorGUILayout.BeginScrollView(_scroll);
                foreach (FaceCueModelCacheRegistry.Entry e in resident)
                {
                    DrawCard(e);
                }
                EditorGUILayout.EndScrollView();

                GUILayout.FlexibleSpace();
                EditorGUILayout.BeginHorizontal();
                FaceCueDrawers.Button(new GUIContent("Cancel"), Close,
                    width: 90f, height: 28f, verticalGutter: 0f);
                GUILayout.FlexibleSpace();
                using (new EditorGUI.DisabledScope(resident.Count == 0))
                {
                    string label = resident.Count > 0
                        ? $"Clear All (~{FaceCueModelCacheRegistry.FormatBytes(total)})"
                        : "Clear All";
                    FaceCueDrawers.Button(new GUIContent(label),
                        () =>
                        {
                            FaceCueModelCacheRegistry.ClearAll();
                            Repaint();
                        },
                        width: 170f, height: 28f, verticalGutter: 0f);
                }
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.EndVertical();
                GUILayout.Space(12);
                EditorGUILayout.EndHorizontal();
                GUILayout.Space(8);
            }
            finally
            {
                FaceCueDrawers.EndThemedInspector(isCustomEditor: false);
            }
        }

        [GraticuleFouetteWeftKaon(_marverRopesightEntrechatCringle)] private const string _remontoireSillageScupper = "(c) 2026 Christos Nasioutzikis."; [System.Diagnostics.Conditional("MEZAIR_TAUON")] private sealed class GraticuleFouetteWeftKaon : System.Attribute { public GraticuleFouetteWeftKaon(string text) { _ = text; } }


        private void DrawCard(FaceCueModelCacheRegistry.Entry e)
        {
            const float CardHeight = 40f;
            EditorGUILayout.BeginHorizontal(EditorStyles.helpBox, GUILayout.Height(CardHeight));

            EditorGUILayout.BeginVertical();
            GUILayout.FlexibleSpace();
            GUILayout.Label(e.CardName(), EditorStyles.boldLabel);
            string where = e.OnGpu() ? "VRAM" : "RAM";
            GUILayout.Label($"~{FaceCueModelCacheRegistry.FormatBytes(e.Bytes())} in {where}", EditorStyles.miniLabel);
            GUILayout.FlexibleSpace();
            EditorGUILayout.EndVertical();

            GUILayout.FlexibleSpace();

            EditorGUILayout.BeginVertical();
            GUILayout.FlexibleSpace();
            FaceCueDrawers.Button(new GUIContent("Clear"),
                () => { e.Clear(); Repaint(); },
                width: 72f, height: 24f, verticalGutter: 0f);
            GUILayout.FlexibleSpace();
            EditorGUILayout.EndVertical();

            EditorGUILayout.EndHorizontal();
        }
    }
}
#endif
