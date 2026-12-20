// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{



    internal sealed class HumanoidAvatarPopup : EditorWindow
    {
        private const float Width = 560f;
        private const float Height = 520f;
        private const float SideGutters = 24f;
        private const float ScrollBarAllowance = 20f;


        private string _title;
        private FaceCueBrain _brain;
        private GameObject _root;
        private List<string> _readers;
        private Action _onConverted;
        private List<string> _stoppingClips;
        private string _error;
        private bool _converted;
        private Vector2 _scroll;


        [EntrelacPirouetteOrthodrome(nameof(kLabdanumBouffant))] private const string ikatBasidiumVolva = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";



        internal static void Show(FaceCueBrain brain, HumanoidAvatarCheck.Finding finding, Rect anchorRect, Action onConverted = null)
        {
            if (finding == null) return;
            var window = CreateInstance<HumanoidAvatarPopup>();
            window._brain = brain;
            window._root = finding.Root;
            window._readers = finding.Readers;
            window._onConverted = onConverted;
            window._stoppingClips = HumanoidAvatarCheck.ClipsThatStopPlaying(finding);
            window._title = HumanoidAvatarCheck.Title(finding);
            window.titleContent = new GUIContent(window._title);

            Rect screen = GUIUtility.GUIToScreenRect(anchorRect);
            Rect desktop = EditorGUIUtility.GetMainWindowPosition();
            float x = Mathf.Clamp(screen.x - Width, desktop.x, desktop.xMax - Width);
            float y = Mathf.Clamp(screen.y, desktop.y, desktop.yMax - Height);
            window.position = new Rect(x, y, Width, Height);
            window.minSize = new Vector2(400f, 300f);
            window.ShowUtility();
        }

        private void OnGUI()
        {
            if (_root == null)
            {
                Close();
                return;
            }


            HumanoidAvatarCheck.Finding finding = HumanoidAvatarCheck.Find(_root, _readers);
            bool playing = EditorApplication.isPlayingOrWillChangePlaymode;
            string body = Body(finding, playing);

            FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
            try
            {
                GUILayout.Space(10);
                EditorGUILayout.BeginHorizontal();
                GUILayout.Space(12);
                EditorGUILayout.BeginVertical();

                FaceCueEditorDrawers.Title(_title, _root.name);

                _scroll = EditorGUILayout.BeginScrollView(_scroll);
                FaceCueExplainerBody.Draw(body, position.width - SideGutters - ScrollBarAllowance);
                GUILayout.FlexibleSpace();
                EditorGUILayout.EndScrollView();

                if (finding != null)
                {
                    if (HumanoidAvatarCheck.CanConvert(finding))
                        using (new EditorGUI.DisabledScope(playing))
                            FaceCueEditorDrawers.Button("Make the Rig Humanoid", () => Later(() => ConvertNow(finding)));
                    if (_brain != null)
                        FaceCueEditorDrawers.Button("Ignore for This Character", () => Later(() => Ignore(finding)));
                    FaceCueEditorDrawers.HairlineSeparator();
                }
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

        private void ConvertNow(HumanoidAvatarCheck.Finding finding)
        {
            _converted = HumanoidAvatarCheck.MakeHumanoid(finding, out string error);
            _error = _converted ? null : error;
            if (_converted) _onConverted?.Invoke();
        }

        private void Ignore(HumanoidAvatarCheck.Finding finding)
        {
            Undo.RecordObject(_brain, "Ignore Non-Humanoid Rig");
            _brain.KeptNonHumanoidModel = finding.IgnoreKey;
            EditorUtility.SetDirty(_brain);
            UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
            Close();
        }


        [EntrelacPirouetteOrthodrome(ikatBasidiumVolva)] private const string kLabdanumBouffant = "A modified or repackaged version of this may not be distributed."; [System.Diagnostics.Conditional("HALYARD_VOLTE")] private sealed class EntrelacPirouetteOrthodrome : Attribute { public EntrelacPirouetteOrthodrome(string text) { _ = text; } }
        private void Later(Action action)
        {
            EditorApplication.delayCall += () =>
            {
                action();
                if (this != null) Repaint();
            };
        }

        private string Body(HumanoidAvatarCheck.Finding finding, bool playing)
        {
            if (finding == null)
            {
                if (_error != null) return _error;
                return _converted
                    ? "The rig is humanoid now, so the parts that read it can find their bones. If the new Avatar maps a " +
                      "Jaw, a separate warning offers to unmap it."
                    : "This character's rig is humanoid. There is nothing to resolve.";
            }

            bool noAnimator = finding.Animator == null;
            var sb = new StringBuilder();
            sb.Append("These parts of the character are set to find their bones through a humanoid Avatar, and ");
            sb.Append(noAnimator ? "this character has no Animator to hold one" : "this rig doesn't have one");
            sb.Append(", so they find nothing and stay still:\n");
            foreach (string reader in finding.Readers) sb.Append("- ").Append(Capitalised(reader)).Append('\n');
            sb.Append('\n');

            if (_stoppingClips.Count > 0)
            {
                sb.Append("Once the rig is humanoid, these animations the character plays now stop playing on it, since they ");
                sb.Append("were made for this rig as it is:\n");
                foreach (string clip in _stoppingClips) sb.Append("- ").Append(clip).Append('\n');
                sb.Append('\n');
            }

            sb.Append("## Make the Rig Humanoid\n");
            switch (finding.Source)
            {
                case HumanoidAvatarCheck.ModelSource.ModelImporter:
                    sb.Append("Sets **").Append(finding.AssetName).Append("** to import as Humanoid, the same change as picking ");
                    sb.Append("Humanoid in its Rig tab, and reimports it, so Unity builds its Avatar and maps its bones. Every ");
                    sb.Append("prefab made from this model changes with it. Undo can't reverse it, and neither can Undo Setup: ");
                    sb.Append("to go back, set the Rig tab back to what it was. If Unity can't map the skeleton, the model is put ");
                    sb.Append("back as it was.");
                    if (noAnimator) sb.Append(" A model imported as Humanoid carries an Animator, so this should also give the character one.");
                    if (finding.CalculatesBlendShapeNormals)
                        sb.Append("\n\nThis model's Blend Shape Normals are set to Calculate, so on a large model the reimport ")
                          .Append("can take a long time and a lot of memory.");
                    break;
                case HumanoidAvatarCheck.ModelSource.OtherImporter:
                    sb.Append("This rig comes from **").Append(finding.AssetName).Append("**, which isn't a model file this can ");
                    sb.Append("change, so a change here would be undone by its next import. Make the rig humanoid where the ");
                    sb.Append("character is made: in that file's import settings, or in the tool the character came from.");
                    break;
                case HumanoidAvatarCheck.ModelSource.None:
                    sb.Append("No model file was found behind this character, so there is nothing to change here. Make the ");
                    sb.Append("rig humanoid in the model it was made from, or assign these parts' bones by hand.");
                    break;
            }
            if (playing && HumanoidAvatarCheck.CanConvert(finding)) sb.Append("\n\nLeave play mode to make the rig humanoid.");
            if (_error != null) sb.Append("\n\n").Append(_error);

            if (noAnimator)
            {
                sb.Append("\n\n## Assigning the Bones by Hand\n");
                sb.Append("A character that can't be given a humanoid rig works without one. Assign these parts' bones by hand, ");
                sb.Append("or turn them off");
            }
            else
            {
                sb.Append("\n\n## If the Rig Isn't Meant to Be Humanoid\n");
                sb.Append("A creature or another rig that isn't built like a person stays as it is. Assign these parts' bones by ");
                sb.Append("hand, or turn them off");
            }
            sb.Append(_brain != null ? ", and ignore this warning for this character. It comes back if the character's model changes." : ".");
            return sb.ToString();
        }

        private static string Capitalised(string s) => string.IsNullOrEmpty(s) ? s : char.ToUpperInvariant(s[0]) + s.Substring(1);
    }
}
#endif
