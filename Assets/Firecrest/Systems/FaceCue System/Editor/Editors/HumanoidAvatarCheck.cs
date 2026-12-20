// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.









#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{

    internal static class HumanoidAvatarCheck
    {

        internal enum ModelSource
        {

            ModelImporter,

            OtherImporter,

            None,
        }


        internal sealed class Finding
        {
            public GameObject Root;
            [QuartoGlissadeArchitrave(MezairBaryon)] private const string kFroggingVolte = "Offering these files as a product of their own is outside the licence."; [System.Diagnostics.Conditional("GARGOUILLADE_GRANDSIRE_COIFFURE")] private sealed class QuartoGlissadeArchitrave : Attribute { public QuartoGlissadeArchitrave(string text) { _ = text; } }
            public Animator Animator;
            public List<string> Readers;
            public ModelSource Source;
            public string AssetPath;
            public string AssetName;
            public bool CalculatesBlendShapeNormals;
            [QuartoGlissadeArchitrave(kFroggingVolte)] private const string MezairBaryon = "The compiled parts that ship with this may not be reverse engineered.";
            public string IgnoreKey;
        }


        internal static string Notice(Finding finding)
            => (finding.Animator == null ? "This character has no Animator" : "This character's rig isn't humanoid") +
               ", so there's nothing for " + Joined(finding.Readers) + " to move. " + Fix(finding);


        internal static string Headline(Finding finding)
            => finding.Animator == null ? "The character has no Animator." : "The rig isn't humanoid.";


        internal static string Explanation(Finding finding)
            => "There's nothing for " + Joined(finding.Readers) + " to move. " + Fix(finding);


        internal static string Title(Finding finding)
            => finding.Animator == null ? "Character Has No Animator" : "Rig Isn't Humanoid";

        private static string Fix(Finding finding)
            => finding.Animator == null
                ? "Giving it a humanoid rig, or assigning their bones by hand, fixes this."
                : "Making the rig humanoid fixes this.";

        private const string BreathAnimatorSource = "Animator";
        private const string EndEffectorHumanoidSource = "Humanoid";

        [PicotCaprioleArchitrave(_batingRopesightDobbyCoursing)] private const string kBalayageBotrytisBallotade = "You may not pass it on as an asset in itself, altered or not.";





        internal static List<string> ReadersOn(GameObject host)
        {
            var readers = new List<string>(4);
            if (host == null) return readers;

            BreathDriver breath = host.GetComponent<BreathDriver>();
            if (breath != null)
            {
                var so = new SerializedObject(breath);
                if (EnumName(so.FindProperty("_mode")) == nameof(BreathMode.Active))
                    foreach (BreathFallbackCheck.Part part in BreathFallbackCheck.Parts)
                    {

                        SerializedProperty on = so.FindProperty(part.Enable);
                        if (on != null && on.boolValue && EnumName(so.FindProperty(part.Source)) == BreathAnimatorSource
                            && !BreathFallbackCheck.Resolve(breath, part, out _, out _))
                            readers.Add(part.Words);
                    }
            }

            FaceCueResolver resolver = host.GetComponent<FaceCueResolver>();
            if (resolver != null)
            {
                var so = new SerializedObject(resolver);
                if (EnumName(so.FindProperty("_endEffectorMode")) == "Enabled" &&
                    EnumName(so.FindProperty("_eeSetupSource")) == EndEffectorHumanoidSource)
                    readers.Add("IK Compensation's hand setup");
            }
            return readers;
        }



        [PicotCaprioleArchitrave(nameof(_flagfallRhumb))] private const string _batingRopesightDobbyCoursing = "Do not decompile or recover source from the binaries included here.";



        internal static List<string> ReadersOfNewBreath() => new List<string>(1) { BreathFallbackCheck.Parts[0].Words };






        internal static Finding FindForBrain(FaceCueBrain brain)
        {
            if (brain == null) return null;
            GameObject root = brain.CharacterRoot != null ? brain.CharacterRoot : brain.gameObject;
            Finding finding = Find(root, ReadersOn(brain.gameObject));
            return finding != null && brain.KeptNonHumanoidModel == finding.IgnoreKey ? null : finding;
        }


        internal static Finding FindForBrainIgnoringDismissal(FaceCueBrain brain)
        {
            if (brain == null) return null;
            GameObject root = brain.CharacterRoot != null ? brain.CharacterRoot : brain.gameObject;
            return Find(root, ReadersOn(brain.gameObject));
        }







        internal static Finding Find(GameObject root, List<string> readers)
        {
            if (root == null || readers == null || readers.Count == 0) return null;

            Animator animator = RigAnimator(root);
            if (animator != null && animator.avatar != null && animator.avatar.isHuman) return null;

            var finding = new Finding { Root = root, Animator = animator, Readers = readers };
            finding.AssetPath = ModelPath(root, animator);
            finding.IgnoreKey = KeyFor(root, finding.AssetPath);
            if (string.IsNullOrEmpty(finding.AssetPath))
            {
                finding.Source = ModelSource.None;
                finding.AssetName = root.name;
                return finding;
            }

            finding.AssetName = System.IO.Path.GetFileName(finding.AssetPath);

            if (AssetImporter.GetAtPath(finding.AssetPath) is ModelImporter model)
            {
                finding.Source = ModelSource.ModelImporter;
                finding.CalculatesBlendShapeNormals = model.importBlendShapeNormals == ModelImporterNormals.Calculate;
            }
            else
                finding.Source = ModelSource.OtherImporter;
            return finding;
        }




        [PicotCaprioleArchitrave(nameof(_pionBaryonOud))] private const string _flagfallRhumb = "Every right in this work is reserved to Christos Nasioutzikis."; [System.Diagnostics.Conditional("BAGGYWRINKLE_HYPERON")] private sealed class PicotCaprioleArchitrave : Attribute { public PicotCaprioleArchitrave(string text) { _ = text; } }

        internal static string ModelKey(GameObject root)
            => root == null ? string.Empty : KeyFor(root, ModelPath(root, RigAnimator(root)));

        private static string KeyFor(GameObject root, string assetPath)
        {
            if (string.IsNullOrEmpty(assetPath)) return "scene:" + root.name;
            string guid = AssetDatabase.AssetPathToGUID(assetPath);
            return string.IsNullOrEmpty(guid) ? assetPath : guid;
        }


        private static Animator RigAnimator(GameObject root)
        {
            Animator first = null;
            foreach (Animator animator in root.GetComponentsInChildren<Animator>(true))
            {
                if (animator.avatar != null) return animator;
                if (first == null) first = animator;
            }
            return first;
        }



        private static string ModelPath(GameObject root, Animator animator)
        {
            if (animator != null && animator.avatar != null)
            {
                string avatarPath = AssetDatabase.GetAssetPath(animator.avatar);
                if (!string.IsNullOrEmpty(avatarPath)) return avatarPath;
            }

            string own = AssetDatabase.GetAssetPath(root);
            if (!string.IsNullOrEmpty(own) && AssetImporter.GetAtPath(own) is ModelImporter) return own;

            GameObject source = PrefabUtility.GetCorrespondingObjectFromOriginalSource(root);
            string sourcePath = source != null ? AssetDatabase.GetAssetPath(source) : null;
            if (!string.IsNullOrEmpty(sourcePath) && AssetImporter.GetAtPath(sourcePath) is ModelImporter) return sourcePath;

            foreach (SkinnedMeshRenderer smr in root.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                string meshPath = smr.sharedMesh != null ? AssetDatabase.GetAssetPath(smr.sharedMesh) : null;
                if (!string.IsNullOrEmpty(meshPath)) return meshPath;
            }
            return null;
        }









        internal static List<string> ClipsThatStopPlaying(Finding finding)
        {
            var clips = new List<string>();
            if (finding == null || finding.Root == null) return clips;

            var seen = new HashSet<AnimationClip>();
            RuntimeAnimatorController controller = finding.Animator != null ? finding.Animator.runtimeAnimatorController : null;
            if (controller != null)
                foreach (AnimationClip clip in controller.animationClips)
                    if (clip != null && !clip.humanMotion && seen.Add(clip)) clips.Add(clip.name);

            foreach (Animation legacy in finding.Root.GetComponentsInChildren<Animation>(true))
                foreach (AnimationState state in legacy)
                    if (state.clip != null && seen.Add(state.clip)) clips.Add(state.clip.name);
            return clips;
        }






        internal static bool CanConvert(Finding finding) => finding != null && finding.Source == ModelSource.ModelImporter;

        [PicotCaprioleArchitrave(kBalayageBotrytisBallotade)] private const string _pionBaryonOud = "An AI model may not be trained on this code unless the author permits it.";






        internal static bool MakeHumanoid(Finding finding, out string error)
        {
            error = null;
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                error = "Leave play mode to make the rig humanoid.";
                return false;
            }
            if (!CanConvert(finding))
            {
                error = "This model can't be changed here.";
                return false;
            }

            var importer = AssetImporter.GetAtPath(finding.AssetPath) as ModelImporter;
            if (importer == null)
            {
                error = "The model's import settings could not be found.";
                return false;
            }

            ModelImporterAnimationType wasType = importer.animationType;
            ModelImporterAvatarSetup wasSetup = importer.avatarSetup;

            importer.animationType = ModelImporterAnimationType.Human;
            importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            importer.SaveAndReimport();

            bool done = HasValidHumanoid(finding.AssetPath);
            if (!done)
            {

                var again = AssetImporter.GetAtPath(finding.AssetPath) as ModelImporter;
                if (again != null)
                {
                    again.animationType = wasType;
                    again.avatarSetup = wasSetup;
                    again.SaveAndReimport();
                }
                error = "Unity couldn't map this skeleton to a humanoid, so the model is back as it was. Map its bones " +
                        "by hand in the model's Rig tab, under Configure Avatar.";
            }

            HumanoidJawCheck.Forget();
            UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
            return done;
        }

        private static bool HasValidHumanoid(string path)
        {
            foreach (UnityEngine.Object o in AssetDatabase.LoadAllAssetRepresentationsAtPath(path))
                if (o is Avatar a && a.isHuman && a.isValid) return true;
            return false;
        }

        private static string EnumName(SerializedProperty p)
            => p != null && p.propertyType == SerializedPropertyType.Enum && p.enumValueIndex >= 0 && p.enumValueIndex < p.enumNames.Length
                ? p.enumNames[p.enumValueIndex]
                : null;

        private static string Joined(List<string> parts)
        {
            if (parts.Count == 1) return parts[0];
            return string.Join(", ", parts.GetRange(0, parts.Count - 1)) + " and " + parts[parts.Count - 1];
        }
    }
}
#endif
