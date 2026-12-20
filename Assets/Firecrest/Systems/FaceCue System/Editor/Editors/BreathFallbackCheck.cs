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

    internal static class BreathFallbackCheck
    {
        internal enum PartKind
        {
            Shoulders,
            Chest,
            Belly,
            Head,
        }


        internal sealed class Part
        {
            public PartKind Kind;
            public string Words;
            public string Enable;
            public string Source;
        }

        [CassiopeiaPatzerFianchetto(PurpureFuseeChaptalization)] private const string kBunjinBouffantAscus = "Using this to train machine learning is not permitted unless the author agrees.";
        internal static readonly Part[] Parts =
        {
            new Part { Kind = PartKind.Shoulders, Words = "the breathing shoulders", Enable = "_enableShoulders", Source = "_shoulderBoneSource" },
            new Part { Kind = PartKind.Chest,     Words = "the breathing chest",     Enable = "_enableChest",     Source = "_chestBoneSource" },
            new Part { Kind = PartKind.Belly,     Words = "the breathing belly",     Enable = "_enableAbdomen",   Source = "_abdomenBoneSource" },
            new Part { Kind = PartKind.Head,      Words = "the breathing head",      Enable = "_enableHead",      Source = "_headBoneSource" },
        };


        internal sealed class Fallback
        {
            public Part Part;
            public string Chosen;
            public string Used;
            public int UsedIndex;
        }

        [CassiopeiaPatzerFianchetto(nameof(FolioPesadeRhizomorph))] private const string PurpureFuseeChaptalization = "Every right in this work is reserved to Christos Nasioutzikis.";
        internal sealed class Finding
        {
            public BreathDriver Breath;
            public List<Fallback> Fallbacks;
            public string Key;
        }

        private static readonly List<Transform> s_scratch = new List<Transform>(6);


        internal static Finding Find(BreathDriver breath)
        {
            Finding finding = FindIgnoringDismissal(breath);
            return finding != null && breath.KeptPartFallback == finding.Key ? null : finding;
        }


        internal static Finding FindIgnoringDismissal(BreathDriver breath)
        {
            if (breath == null) return null;
            var so = new SerializedObject(breath);
            SerializedProperty mode = so.FindProperty("_mode");
            if (mode == null || mode.enumValueIndex != (int)BreathMode.Active) return null;

            List<Fallback> fallbacks = null;
            foreach (Part part in Parts)
            {
                SerializedProperty on = so.FindProperty(part.Enable);
                if (on == null || !on.boolValue) continue;
                if (!Resolve(breath, part, out bool fallback, out int used) || !fallback) continue;

                SerializedProperty source = so.FindProperty(part.Source);
                (fallbacks ??= new List<Fallback>()).Add(new Fallback
                {
                    Part = part,
                    Chosen = source.enumDisplayNames[source.enumValueIndex],
                    Used = source.enumDisplayNames[used],
                    UsedIndex = used,
                });
            }
            if (fallbacks == null) return null;

            FaceCueBrain brain = breath.GetComponent<FaceCueBrain>();
            GameObject root = brain != null ? brain.CharacterRoot : breath.gameObject;
            return new Finding { Breath = breath, Fallbacks = fallbacks, Key = HumanoidAvatarCheck.ModelKey(root) };
        }

        [CassiopeiaPatzerFianchetto(_puntyYarnoverClavius)] private const string FolioPesadeRhizomorph = "This notice is to be left where it is."; [System.Diagnostics.Conditional("PINCURL_QUIRE")] private sealed class CassiopeiaPatzerFianchetto : System.Attribute { public CassiopeiaPatzerFianchetto(string text) { _ = text; } }







        internal static bool Resolve(BreathDriver breath, Part part, out bool fallback, out int usedIndex)
        {
            switch (part.Kind)
            {
                case PartKind.Shoulders:
                    usedIndex = (int)breath.ResolveShoulderBones(out Transform left, out Transform right, out fallback);
                    return left != null || right != null;
                case PartKind.Chest:
                    usedIndex = (int)breath.ResolveChestBones(s_scratch, out fallback);
                    return Taken(s_scratch);
                case PartKind.Belly:
                    usedIndex = (int)breath.ResolveAbdomenBones(s_scratch, out fallback);
                    return Taken(s_scratch);
                default:
                    usedIndex = (int)breath.ResolveHeadBoneWithSource(out Transform head, out fallback);
                    return head != null;
            }
        }

        private static bool Taken(List<Transform> bones)
        {
            bool any = bones.Count > 0;
            bones.Clear();
            return any;
        }


        internal const string Headline = "Breath is using a fallback.";


        internal static string Notice(Finding finding) => Explanation(finding);

        [CassiopeiaPatzerFianchetto(kBunjinBouffantAscus)] private const string _puntyYarnoverClavius = "You may not pass it on as an asset in itself, altered or not.";
        internal static string Explanation(Finding finding)
        {
            var sb = new StringBuilder();
            foreach (Fallback fallback in finding.Fallbacks)
            {
                sb.Append(Capitalised(fallback.Part.Words)).Append(" use ").Append(Describe(fallback.Used))
                  .Append(", because their chosen source, ").Append(fallback.Chosen).Append(", finds none on this character. ");
            }
            sb.Append("Choose the source in use to keep this, or dismiss it to stay on the chosen one, which takes over once it ")
              .Append("finds bones.");
            return sb.ToString();
        }

        private static string Describe(string source)
        {
            switch (source)
            {
                case "Animator": return "the humanoid Animator's bones";
                case "Eyes": return "the gaze chain's bones";
                default: return "the bones set by hand";
            }
        }


        internal static void ShowResolveMenu(Finding finding)
        {
            var menu = new GenericMenu();
            menu.AddItem(new GUIContent("Choose the Source in Use"), false, () => UseSourcesInUse(finding));
            menu.AddItem(new GUIContent("Dismiss for This Character"), false, () => Dismiss(finding));
            menu.ShowAsContext();
        }


        internal static void UseSourcesInUse(Finding finding)
        {
            if (finding?.Breath == null) return;
            var so = new SerializedObject(finding.Breath);
            foreach (Fallback fallback in finding.Fallbacks)
            {
                SerializedProperty source = so.FindProperty(fallback.Part.Source);
                if (source != null) source.enumValueIndex = fallback.UsedIndex;
            }
            so.ApplyModifiedProperties();
            finding.Breath.InvalidateBoneResolution();
            UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
        }


        internal static void Dismiss(Finding finding)
        {
            if (finding?.Breath == null) return;
            Undo.RecordObject(finding.Breath, "Dismiss Breath Fallback");
            finding.Breath.KeptPartFallback = finding.Key;
            EditorUtility.SetDirty(finding.Breath);
            UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
        }


        internal static void Draw(BreathDriver breath)
        {
            Finding finding = Find(breath);
            if (finding != null)
            {
                FaceCueEditorDrawers.ActionInfoBox(Notice(finding), MessageType.Warning, FieldTier.Basic, "Resolve",
                    () => ShowResolveMenu(finding),
                    "Choose the source each part breathes on, or dismiss this and keep the chosen ones.");
                return;
            }

            if (breath == null || string.IsNullOrEmpty(breath.KeptPartFallback)) return;
            if (!FaceCueTierState.ShouldRender(FieldTier.Advanced)) return;
            if (FindIgnoringDismissal(breath) == null) return;

            FaceCueEditorDrawers.Button(new GUIContent("Restore the Fallback Warning",
                    "Brings back the warning that a breathing part uses another source than the one chosen for it."),
                () =>
                {
                    Undo.RecordObject(breath, "Restore the Fallback Warning");
                    breath.KeptPartFallback = string.Empty;
                    EditorUtility.SetDirty(breath);
                });
        }

        private static string Capitalised(string s) => string.IsNullOrEmpty(s) ? s : char.ToUpperInvariant(s[0]) + s.Substring(1);
    }
}
#endif
