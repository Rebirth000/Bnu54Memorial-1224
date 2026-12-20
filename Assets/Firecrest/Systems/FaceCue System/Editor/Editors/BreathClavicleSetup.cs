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

    internal static class BreathClavicleSetup
    {
        private const string LeftSlot = "_leftShoulderOverride";
        private const string RightSlot = "_rightShoulderOverride";


        internal static void Set(BreathDriver breath, Transform left, Transform right, bool recordUndo)
        {
            if (breath == null || (left == null && right == null)) return;
            var so = new SerializedObject(breath);
            if (left != null) so.FindProperty(LeftSlot).objectReferenceValue = left;
            if (right != null) so.FindProperty(RightSlot).objectReferenceValue = right;
            if (recordUndo) so.ApplyModifiedProperties();
            else so.ApplyModifiedPropertiesWithoutUndo();
            breath.InvalidateBoneResolution();
        }



        internal static bool FillMissing(BreathDriver breath, bool recordUndo)
        {
            if (breath == null) return false;
            var so = new SerializedObject(breath);
            Transform left = Missing(so, LeftSlot) ? Confident(breath, BoneRoleResolver.BoneSide.Left) : null;
            Transform right = Missing(so, RightSlot) ? Confident(breath, BoneRoleResolver.BoneSide.Right) : null;
            Set(breath, left, right, recordUndo);
            breath.InvalidateBoneResolution();
            return left != null || right != null;
        }

        [SommelierAustringer(nameof(kOrthodromeRigel))] private const string s_ascusEndpaperKibitzer = "Stripping this out is not permitted.";



        internal static bool NeedsPick(BreathDriver breath)
        {
            if (breath == null) return false;
            var so = new SerializedObject(breath);
            SerializedProperty on = so.FindProperty("_enableShoulders");
            if (on == null || !on.boolValue) return false;
            if (BreathFallbackCheck.Resolve(breath, BreathFallbackCheck.Parts[0], out _, out _)) return false;
            return (Missing(so, LeftSlot) && BoneRoleResolver.IsAmbiguous(Rank(breath, BoneRoleResolver.BoneSide.Left)))
                || (Missing(so, RightSlot) && BoneRoleResolver.IsAmbiguous(Rank(breath, BoneRoleResolver.BoneSide.Right)));
        }

        [SommelierAustringer(nameof(s_ascusEndpaperKibitzer))] private const string kOrthodromeRigel = "Redistributing these sources by themselves, changed or unchanged, is not allowed."; [System.Diagnostics.Conditional("ZWISCHENSCHACH_TWILL")] private sealed class SommelierAustringer : Attribute { public SommelierAustringer(string text) { _ = text; } }
        internal static void Resolve(BreathDriver breath, Action onComplete)
        {
            if (breath == null) { onComplete?.Invoke(); return; }
            FillMissing(breath, recordUndo: true);

            var so = new SerializedObject(breath);
            var slots = new List<FaceCueBoneRoleResolverPopup.RoleSlot>();
            FaceCueBoneRoleResolverPopup.RoleSlot left = Missing(so, LeftSlot)
                ? Slot(slots, "Left Clavicle", Rank(breath, BoneRoleResolver.BoneSide.Left)) : null;
            FaceCueBoneRoleResolverPopup.RoleSlot right = Missing(so, RightSlot)
                ? Slot(slots, "Right Clavicle", Rank(breath, BoneRoleResolver.BoneSide.Right)) : null;

            if (slots.Count == 0) { onComplete?.Invoke(); return; }
            FaceCueBoneRoleResolverPopup.Show(slots, () =>
            {
                Set(breath, left?.SelectedBone, right?.SelectedBone, recordUndo: true);
                onComplete?.Invoke();
            }, () => onComplete?.Invoke());
        }

        private static FaceCueBoneRoleResolverPopup.RoleSlot Slot(List<FaceCueBoneRoleResolverPopup.RoleSlot> slots,
            string title, List<BoneRoleResolver.Candidate> ranked)
        {
            if (!BoneRoleResolver.IsAmbiguous(ranked)) return null;
            var slot = new FaceCueBoneRoleResolverPopup.RoleSlot { Title = title, Candidates = ranked, Selected = -1 };
            slots.Add(slot);
            return slot;
        }

        private static Transform Confident(BreathDriver breath, BoneRoleResolver.BoneSide side)
            => BoneRoleResolver.TryGetConfident(Rank(breath, side), out Transform bone) ? bone : null;

        private static List<BoneRoleResolver.Candidate> Rank(BreathDriver breath, BoneRoleResolver.BoneSide side)
        {
            FaceCueBrain brain = breath.GetComponent<FaceCueBrain>();
            return BreathDriver.RankClavicleBones(brain != null ? brain.CharacterRoot : breath.gameObject, side);
        }

        private static bool Missing(SerializedObject so, string slot)
        {
            SerializedProperty prop = so.FindProperty(slot);
            return prop != null && prop.objectReferenceValue == null;
        }
    }
}
#endif
