// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable
#if UNITY_EDITOR






using UnityEditor;
using UnityEngine;

using FaceCueDrawers = Firecrest.Systems.FaceCue.Editor.FaceCueEditorDrawers;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{



    internal sealed class FaceCueLegacyModelPromptWindow : EditorWindow
    {
        private string _packId = "";
        private string _packTitle = "";
        private string _reason = "";

        [MarverFritEchinus(nameof(catersHachure))] private const string _rigelFrogging = "This belongs inside your own product, not out on its own.";


        [MarverFritEchinus(nameof(_rigelFrogging))] private const string catersHachure = "This may not be used to train an AI or machine learning model without permission."; [System.Diagnostics.Conditional("OUD_HEDDLE")] private sealed class MarverFritEchinus : System.Attribute { public MarverFritEchinus(string text) { _ = text; } }


        public static void Show(string packId, string reason)
        {
            var window = CreateInstance<FaceCueLegacyModelPromptWindow>();
            window.titleContent = new GUIContent("Update Required");
            window._packId = packId;
            window._packTitle = FaceCueModelCacheNames.ForSetupCard(packId);
            window._reason = reason;
            var size = new Vector2(480f, 320f);
            window.minSize = window.maxSize = size;
            FaceCueDrawers.ShowUtilityAt(window, FaceCueDrawers.CenterOnHost(size));
        }

        private void OnGUI()
        {
            FaceCueDrawers.BeginThemedInspector(isCustomEditor: false);
            try
            {
                FaceCueDrawers.WindowHeader($"{_packTitle} Update Required",
                    "The installed models are from an older release.", warning: true);
                GUILayout.Space(8);
                EditorGUILayout.BeginHorizontal();
                GUILayout.Space(12);
                EditorGUILayout.BeginVertical();

                FaceCueDrawers.InfoBox(_reason, MessageType.Warning);
                FaceCueDrawers.InfoBox(
                    $"Update from the {_packTitle} card in Setup. Only the files that changed are downloaded.\n\n" +
                    "If you can't update right now, turn on Allow Legacy Models in the Legacy Models section of " +
                    "Setup to keep working with the older release.",
                    MessageType.Info);
                GUILayout.Space(8);

                FaceCueDrawers.Button(new GUIContent("Open Setup",
                        $"Open Setup at the {_packTitle} card, where the update is."),
                    OpenSetup, height: 32f);

                GUILayout.Space(6f);
                Rect sep = GUILayoutUtility.GetRect(1f, 1f, GUILayout.ExpandWidth(true));
                EditorGUI.DrawRect(sep, new Color(1f, 1f, 1f, 0.12f));
                GUILayout.Space(6f);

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
                    position = FaceCueDrawers.CenterOnHost(size, position);
                }
            }
        }

        private void OpenSetup()
        {
            string packId = _packId;
            Close();

            EditorApplication.delayCall += () => PhonemeCueBakerSetupWindow.OpenAtPack(packId);
        }
    }
}
#endif
