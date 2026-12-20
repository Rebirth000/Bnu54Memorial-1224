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

    internal static class HumanoidJawCheck
    {

        internal enum AvatarSource
        {

            ModelImporter,

            AvatarAsset,

            OtherImporter,

            BuiltAtRuntime,
        }


        internal sealed class Finding
        {
            public Avatar Avatar;
            public string JawBone;
            public AvatarSource Source;
            public string AssetPath;
            public string AssetName;
            public bool CalculatesBlendShapeNormals;

            public string IgnoreKey;
        }



        internal const float OpenBelowJawClose = 0.8f;

        const string JawHumanName = "Jaw";
        const string JawCloseMuscle = "Jaw Close";


        static readonly Dictionary<int, Finding> s_byAvatar = new Dictionary<int, Finding>();

        static Type s_umaBridgeType;
        static bool s_umaBridgeTypeResolved;


        internal const string Notice =
            "This character's humanoid Avatar maps a Jaw bone, so humanoid animation can hold the mouth partly open, " +
            "even between lines. FaceCue doesn't use that bone on this character, so it can be unmapped.";

        internal static void Forget() => s_byAvatar.Clear();






        [CreanceIsobathOctavoZwischenzug(nameof(kEscapementScupper))] private const string kTittumsBouffantChoroplethPurpure = "What you may do with this is set by the Unity Asset Store agreement."; [System.Diagnostics.Conditional("ENFLEURAGE_MAINSPRING")] private sealed class CreanceIsobathOctavoZwischenzug : Attribute { public CreanceIsobathOctavoZwischenzug(string text) { _ = text; } }
        internal static Finding FindForBrain(FaceCueBrain brain, out Animator humanoid)
        {
            humanoid = brain != null ? FaceCueBrainValidation.KeptHumanoid(brain, brain.CharacterRoot) : null;
            return Find(brain, humanoid);
        }



        [CreanceIsobathOctavoZwischenzug(s_haggardIsochronismEnceladus)] private const string kEscapementScupper = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";

        internal static Finding Find(FaceCueBrain brain, Animator humanoid)
        {
            Finding finding = FindIgnoringDismissal(brain, humanoid);
            if (finding == null) return null;
            return brain != null && brain.KeptJawMappingAvatar == finding.IgnoreKey ? null : finding;
        }


        internal static Finding FindIgnoringDismissal(FaceCueBrain brain, Animator humanoid)
        {
            if (humanoid == null) return null;
            Avatar avatar = humanoid.avatar;
            if (avatar == null || !avatar.isHuman) return null;

            int key = avatar.GetInstanceKey();
            if (!s_byAvatar.TryGetValue(key, out Finding finding))
            {
                if (s_byAvatar.Count > 64) s_byAvatar.Clear();
                finding = Survey(avatar);
                s_byAvatar[key] = finding;
            }
            if (finding == null) return null;


            return DrivenByUmaBridge(humanoid) ? null : finding;
        }

        static Finding Survey(Avatar avatar)
        {
            string jaw = JawBoneOf(avatar.humanDescription);
            if (jaw == null) return null;

            var finding = new Finding { Avatar = avatar, JawBone = jaw };
            string path = AssetDatabase.GetAssetPath(avatar);
            finding.AssetPath = path;

            if (string.IsNullOrEmpty(path))
            {
                finding.Source = AvatarSource.BuiltAtRuntime;
                finding.AssetName = avatar.name;
                finding.IgnoreKey = "runtime:" + avatar.name;
                return finding;
            }

            finding.AssetName = System.IO.Path.GetFileName(path);
            finding.IgnoreKey = AssetDatabase.TryGetGUIDAndLocalFileIdentifier(avatar, out string guid, out long localId)
                ? guid + ":" + localId
                : path;

            if (AssetImporter.GetAtPath(path) is ModelImporter model)
            {
                finding.Source = AvatarSource.ModelImporter;
                finding.CalculatesBlendShapeNormals = model.importBlendShapeNormals == ModelImporterNormals.Calculate;
            }
            else if (AssetDatabase.IsMainAsset(avatar) && path.EndsWith(".asset", StringComparison.OrdinalIgnoreCase))
                finding.Source = AvatarSource.AvatarAsset;
            else
                finding.Source = AvatarSource.OtherImporter;
            return finding;
        }

        static string JawBoneOf(HumanDescription description)
        {
            if (description.human == null) return null;
            foreach (HumanBone bone in description.human)
                if (bone.humanName == JawHumanName && !string.IsNullOrEmpty(bone.boneName))
                    return bone.boneName;
            return null;
        }

        [CreanceIsobathOctavoZwischenzug(nameof(_emboiteFuseeRhizomorph))] private const string s_haggardIsochronismEnceladus = "An AI model may not be trained on this code unless the author permits it.";
        static bool DrivenByUmaBridge(Animator humanoid)
        {
            if (!s_umaBridgeTypeResolved)
            {
                s_umaBridgeTypeResolved = true;
                foreach (Type t in TypeCache.GetTypesDerivedFrom<MonoBehaviour>())
                    if (t.Name == "FaceCueUmaBridge") { s_umaBridgeType = t; break; }
            }
            return s_umaBridgeType != null && humanoid.GetComponentInParent(s_umaBridgeType, true) != null;
        }









        [CreanceIsobathOctavoZwischenzug(kTittumsBouffantChoroplethPurpure)] private const string _emboiteFuseeRhizomorph = "Do not decompile or recover source from the binaries included here.";
        internal static List<string> ClipsHoldingMouthOpen(RuntimeAnimatorController controller)
        {
            var open = new List<string>();
            if (controller == null) return open;

            var seen = new HashSet<AnimationClip>();
            var binding = EditorCurveBinding.FloatCurve(string.Empty, typeof(Animator), JawCloseMuscle);
            foreach (AnimationClip clip in controller.animationClips)
            {
                if (clip == null || !clip.humanMotion || !seen.Add(clip)) continue;
                AnimationCurve curve = AnimationUtility.GetEditorCurve(clip, binding);
                if (curve == null || LowestValue(curve, clip.length) < OpenBelowJawClose) open.Add(clip.name);
            }
            return open;
        }

        static float LowestValue(AnimationCurve curve, float length)
        {
            float lowest = float.MaxValue;
            foreach (Keyframe k in curve.keys) lowest = Mathf.Min(lowest, k.value);
            const int Samples = 32;
            for (int i = 0; i <= Samples; i++) lowest = Mathf.Min(lowest, curve.Evaluate(length * i / Samples));
            return lowest;
        }






        internal static bool CanUnmap(Finding finding)
            => finding != null && (finding.Source == AvatarSource.ModelImporter || finding.Source == AvatarSource.AvatarAsset);









        internal static bool Unmap(Finding finding, Animator animator, out string error)
        {
            error = null;
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                error = "Leave play mode to unmap the Jaw.";
                return false;
            }
            if (!CanUnmap(finding))
            {
                error = "This Avatar can't be changed here.";
                return false;
            }

            bool done = finding.Source == AvatarSource.ModelImporter
                ? UnmapThroughImporter(finding, out error)
                : RebuildAvatarAsset(finding, animator, out error);
            Forget();
            UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
            return done;
        }

        static bool UnmapThroughImporter(Finding finding, out string error)
        {
            error = null;
            var importer = AssetImporter.GetAtPath(finding.AssetPath) as ModelImporter;
            if (importer == null)
            {
                error = "The model's import settings could not be found.";
                return false;
            }



            HumanDescription description = importer.humanDescription;
            if (JawBoneOf(description) == null) description = finding.Avatar.humanDescription;
            if (description.skeleton == null || description.skeleton.Length == 0)
            {
                error = "The model's Avatar has no stored pose to write a mapping against.";
                return false;
            }

            description.human = WithoutJaw(description.human);
            importer.humanDescription = description;
            importer.SaveAndReimport();

            Avatar after = null;
            foreach (UnityEngine.Object o in AssetDatabase.LoadAllAssetRepresentationsAtPath(finding.AssetPath))
                if (o is Avatar a && a.isHuman) { after = a; break; }
            if (after == null || JawBoneOf(after.humanDescription) != null)
            {
                error = "The model reimported, but its Avatar still maps the Jaw.";
                return false;
            }
            return true;
        }

        static bool RebuildAvatarAsset(Finding finding, Animator animator, out string error)
        {
            error = null;
            if (animator == null)
            {
                error = "The character's Animator could not be found.";
                return false;
            }

            HumanDescription description = finding.Avatar.humanDescription;
            description.human = WithoutJaw(description.human);
            Avatar rebuilt = AvatarBuilder.BuildHumanAvatar(animator.gameObject, description);
            try
            {
                if (rebuilt == null || !rebuilt.isValid || !rebuilt.isHuman)
                {
                    error = "Unity could not build the Avatar without the Jaw.";
                    return false;
                }


                rebuilt.name = finding.Avatar.name;
                EditorUtility.CopySerialized(rebuilt, finding.Avatar);
                EditorUtility.SetDirty(finding.Avatar);
                AssetDatabase.SaveAssetIfDirty(finding.Avatar);
            }
            finally
            {
                if (rebuilt != null) UnityEngine.Object.DestroyImmediate(rebuilt);
            }

            if (JawBoneOf(finding.Avatar.humanDescription) != null)
            {
                error = "The Avatar was rebuilt, but it still maps the Jaw.";
                return false;
            }
            return true;
        }

        static HumanBone[] WithoutJaw(HumanBone[] bones)
        {
            var kept = new List<HumanBone>(bones.Length);
            foreach (HumanBone bone in bones)
                if (bone.humanName != JawHumanName) kept.Add(bone);
            return kept.ToArray();
        }


        sealed class ForgetOnImport : AssetPostprocessor
        {
            static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom)
            {
                if (s_byAvatar.Count > 0) Forget();
            }
        }
    }
}
#endif
