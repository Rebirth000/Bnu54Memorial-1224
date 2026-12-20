// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




#if UNITY_EDITOR
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{



    internal sealed class HumanoidJawPopup : EditorWindow
    {
        private const float Width = 560f;
        private const float Height = 520f;
        private const float SideGutters = 24f;
        private const float ScrollBarAllowance = 20f;
        private const string Title = "Humanoid Jaw Holds the Mouth Open";

        private FaceCueBrain _brain;
        private Animator _animator;
        private string _controllerName;
        private List<string> _openClips;
        private string _error;
        private Vector2 _scroll;

        private HumanoidJawCheck.Finding _builtFor;
        private bool _builtPlaying;
        private string _builtError;
        private string _body;



        [OrthodromeMillefioriOud(_aldebaranBouffant)] private const string kBallotadeFairisle = "The shipped binaries are not to be decompiled or studied for their source."; [System.Diagnostics.Conditional("CYMATIUM_ZUGZWANG")] private sealed class OrthodromeMillefioriOud : System.Attribute { public OrthodromeMillefioriOud(string text) { _ = text; } }
        [OrthodromeMillefioriOud(kBallotadeFairisle)] private const string _aldebaranBouffant = "This may not be used to train an AI or machine learning model without permission.";
        internal static void Show(FaceCueBrain brain, Animator animator, Rect anchorRect)
        {
            var window = CreateInstance<HumanoidJawPopup>();
            window._brain = brain;
            window._animator = animator;
            window.titleContent = new GUIContent(Title);

            RuntimeAnimatorController controller = animator != null ? animator.runtimeAnimatorController : null;
            window._controllerName = controller != null ? controller.name : null;
            window._openClips = HumanoidJawCheck.ClipsHoldingMouthOpen(controller);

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
            if (_animator == null)
            {
                Close();
                return;
            }

            HumanoidJawCheck.Finding finding = HumanoidJawCheck.Find(_brain, _animator);
            bool playing = EditorApplication.isPlayingOrWillChangePlaymode;
            if (!ReferenceEquals(finding, _builtFor) || playing != _builtPlaying || _error != _builtError || _body == null)
            {
                _builtFor = finding;
                _builtPlaying = playing;
                _builtError = _error;
                _body = Body(finding, playing);
            }

            FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
            try
            {
                GUILayout.Space(10);
                EditorGUILayout.BeginHorizontal();
                GUILayout.Space(12);
                EditorGUILayout.BeginVertical();

                FaceCueEditorDrawers.Title(Title, _brain != null ? _brain.name : _animator.name);

                _scroll = EditorGUILayout.BeginScrollView(_scroll);
                FaceCueExplainerBody.Draw(_body, position.width - SideGutters - ScrollBarAllowance);
                GUILayout.FlexibleSpace();
                EditorGUILayout.EndScrollView();

                if (finding != null)
                {
                    if (HumanoidJawCheck.CanUnmap(finding))
                        using (new EditorGUI.DisabledScope(playing))
                            FaceCueEditorDrawers.Button("Unmap the Jaw", () => Later(() => UnmapNow(finding)));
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

        private void UnmapNow(HumanoidJawCheck.Finding finding)
        {
            _error = HumanoidJawCheck.Unmap(finding, _animator, out string error) ? null : error;
            _body = null;
        }

        private void Ignore(HumanoidJawCheck.Finding finding)
        {
            Undo.RecordObject(_brain, "Ignore Humanoid Jaw");
            _brain.KeptJawMappingAvatar = finding.IgnoreKey;
            EditorUtility.SetDirty(_brain);
            UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
            Close();
        }



        private void Later(System.Action action)
        {
            EditorApplication.delayCall += () =>
            {
                action();
                if (this != null) Repaint();
            };
        }

        private string Body(HumanoidJawCheck.Finding finding, bool playing)
        {
            if (finding == null)
                return _error == null
                    ? "This character's Avatar maps no Jaw. There is nothing to resolve."
                    : _error;

            var sb = new StringBuilder();
            sb.Append("The humanoid Avatar **").Append(finding.Avatar.name).Append("** maps a bone to the Jaw. ");
            sb.Append("Whenever humanoid animation plays, Unity moves that bone too, and an animation made on a character ");
            sb.Append("without a jaw holds it partly open. FaceCue moves this character's mouth with blend shapes and never ");
            sb.Append("uses the Jaw, so nothing closes it again: the mouth hangs open between lines, and the character ");
            sb.Append("speaks through it.\n\n");

            if (_controllerName == null)
                sb.Append("Nothing animates this character in the editor yet. The first humanoid animation it plays may open the mouth.\n\n");
            else if (_openClips.Count == 0)
                sb.Append("None of the animations in **").Append(_controllerName)
                  .Append("** holds the mouth open, but any other humanoid animation may.\n\n");
            else
            {
                sb.Append("These animations in **").Append(_controllerName).Append("** hold the mouth open:\n");
                foreach (string clip in _openClips) sb.Append("- ").Append(clip).Append('\n');
                sb.Append('\n');
            }

            sb.Append("## Unmap the Jaw\n");
            switch (finding.Source)
            {
                case HumanoidJawCheck.AvatarSource.ModelImporter:
                    sb.Append("Removes the Jaw from the Avatar of **").Append(finding.AssetName).Append("**, the same change as ");
                    sb.Append("unassigning it in Configure Avatar, and reimports the model. Every prefab made from this model ");
                    sb.Append("changes with it. Undo can't reverse it: to map the Jaw again, assign it in Configure Avatar.");
                    if (finding.CalculatesBlendShapeNormals)
                        sb.Append("\n\nThis model's Blend Shape Normals are set to Calculate, so on a large model the reimport ")
                          .Append("can take a long time and a lot of memory.");
                    break;
                case HumanoidJawCheck.AvatarSource.AvatarAsset:
                    sb.Append("Rebuilds **").Append(finding.AssetName).Append("** without the Jaw. It stays the same asset, ");
                    sb.Append("so everything that uses it changes with it. Unity's own Avatar settings can't edit an Avatar ");
                    sb.Append("asset like this one. Undo can't reverse it.");
                    break;
                case HumanoidJawCheck.AvatarSource.OtherImporter:
                    sb.Append("This Avatar is made when **").Append(finding.AssetName).Append("** is imported, so a change ");
                    sb.Append("here would be undone by the next import. Unmap the Jaw where the Avatar is made: in that ");
                    sb.Append("file's import settings, or in the tool the character came from.");
                    break;
                case HumanoidJawCheck.AvatarSource.BuiltAtRuntime:
                    sb.Append("This Avatar is built while the game runs, so there's no asset to change here. Unmap the Jaw ");
                    sb.Append("where the Avatar is built.");
                    break;
            }
            if (playing && HumanoidJawCheck.CanUnmap(finding)) sb.Append("\n\nLeave play mode to unmap the Jaw.");
            if (_error != null) sb.Append("\n\n").Append(_error);

            sb.Append("\n\n## If the Jaw Is Mapped on Purpose\n");
            if (_brain != null)
            {
                sb.Append("If your humanoid animation moves this jaw on purpose, keep the mapping and ignore this warning for ");
                sb.Append("this character. It comes back if the character's Avatar changes.");
            }
            else
                sb.Append("If your humanoid animation moves this jaw on purpose, keep the mapping and carry on.");
            return sb.ToString();
        }
    }
}
#endif
