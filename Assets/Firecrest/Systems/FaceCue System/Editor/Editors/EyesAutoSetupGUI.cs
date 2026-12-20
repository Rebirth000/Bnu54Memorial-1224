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







    internal static class EyesAutoSetupGUI
    {
        [ShohinDeckleMarbling(scupperGuttae)] private const string kMurrineWeftOrthodrome = "A modified or repackaged version of this may not be distributed.";












        [ShohinDeckleMarbling(nameof(GargouilladeBaggywrinkleFoliot))] private const string scupperGuttae = "Keeping this statement in place is a condition of the licence.";










        public static void DrawBody(
            SerializedObject driverSO, SerializedObject brainSO,
            EyesDriver driver, FaceCueBrain brain,
            SerializedProperty neckCount,
            SerializedProperty chestCount,
            SerializedProperty waistCount,
            SerializedProperty cervicalYaw,
            SerializedProperty cervicalPitchDown,
            SerializedProperty cervicalPitchUp,
            SerializedProperty chainPreset,
            SerializedProperty brainHeadBone,
            SerializedProperty leftEyeBone,
            SerializedProperty rightEyeBone,
            SerializedProperty restPoseSource = null,
            SerializedProperty eyeballBendTolerance = null,
            MessageType level = MessageType.None)
        {
            if (neckCount == null || chestCount == null || waistCount == null || chainPreset == null) return;

            DrawIntermediateParentNotice(driverSO, driver);
            DrawFacingNotice(driver);
            DrawDriftNotice(driver);
            DrawLookShapeNotice(driverSO, driver);
            DrawRestPoseSource(driverSO, driver, restPoseSource);
            DrawEyeballBendTolerance(driver, eyeballBendTolerance);

            FaceCueEditorDrawers.Field(neckCount,  "Neck Bone Count",  FieldTier.Basic);
            FaceCueEditorDrawers.Field(chestCount, "Chest Bone Count", FieldTier.Basic);
            FaceCueEditorDrawers.Field(waistCount, "Waist Bone Count", FieldTier.Basic);
            if (FaceCueTierState.ShouldRender(FieldTier.DevOnly))
                FaceCueEditorDrawers.Field(driverSO.FindProperty("_autoSetupStopAboveHips"),
                    "Stop The Chain Above The Hips", FieldTier.DevOnly);




            if (cervicalYaw != null && cervicalPitchDown != null && cervicalPitchUp != null)
            {
                GUILayout.Space(6f);
                FaceCueEditorDrawers.Field(cervicalYaw,       "Chain Turn Range (°)",     FieldTier.Advanced);
                FaceCueEditorDrawers.Field(cervicalPitchDown, "Chain Nod Down Range (°)", FieldTier.Advanced);
                FaceCueEditorDrawers.Field(cervicalPitchUp,   "Chain Nod Up Range (°)",   FieldTier.Advanced);




                if (cervicalYaw.floatValue > 90f)
                    FaceCueEditorDrawers.InfoBox(
                        "Chain Turn Range is past 90°, beyond how far a person can turn. " +
                        "Fine for a stylised or non-human character.", MessageType.Info);
                if (cervicalPitchDown.floatValue > 64f)
                    FaceCueEditorDrawers.InfoBox(
                        "Chain Nod Down Range is past 64°, beyond how far a person can look down. " +
                        "Fine for a stylised or non-human character.", MessageType.Info);
                if (cervicalPitchUp.floatValue > 86f)
                    FaceCueEditorDrawers.InfoBox(
                        "Chain Nod Up Range is past 86°, beyond how far a person can look up. " +
                        "Fine for a stylised or non-human character.", MessageType.Info);
            }

            GUILayout.Space(6f);
            FaceCueEditorDrawers.SegmentedRowField(chainPreset,
                "Chain Preset", FieldTier.Basic,
                new EnumSegment[]
                {
                    new((int)EyesDriver.ChainDistributionPreset.Natural,   "Natural"),
                    new((int)EyesDriver.ChainDistributionPreset.HeadHeavy,  "Head Heavy"),
                    new((int)EyesDriver.ChainDistributionPreset.BodyHeavy,  "Body Heavy"),
                });
            GUILayout.Space(6f);


            DrawActionButton(driverSO, brainSO, driver, brain,
                brainHeadBone, leftEyeBone, rightEyeBone,
                Worst(level, FaceCueBrainValidation.LookShapeSetupNotice(driver) != null ? MessageType.Warning : MessageType.None));
        }


        internal static MessageType Worst(MessageType a, MessageType b) => a > b ? a : b;






        internal static MessageType LimitFrameFixes(EyesDriver driver)
        {
            if (driver == null) return MessageType.None;
            bool warns =
                LimitFrameWarns(driver, driver.LeftEyeUpSource,  EyesDriver.DrivenBoneSlot.LeftEye)  ||
                LimitFrameWarns(driver, driver.RightEyeUpSource, EyesDriver.DrivenBoneSlot.RightEye) ||
                LimitFrameWarns(driver, driver.HeadUpSource,     EyesDriver.DrivenBoneSlot.Head)     ||
                LimitFrameWarns(driver, driver.NeckUpSource,     EyesDriver.DrivenBoneSlot.Neck)     ||
                LimitFrameWarns(driver, driver.BodyUpSource,     EyesDriver.DrivenBoneSlot.Body);
            return warns ? MessageType.Warning : MessageType.None;
        }

        static bool LimitFrameWarns(EyesDriver driver, EyesDriver.EyeClampUpSource source, EyesDriver.DrivenBoneSlot slot)
            => source == EyesDriver.EyeClampUpSource.HierarchyParent && driver.SlotHasIntermediateParent(slot);

















        public static void DrawActionButton(
            SerializedObject driverSO, SerializedObject brainSO,
            EyesDriver driver, FaceCueBrain brain,
            SerializedProperty brainHeadBone,
            SerializedProperty leftEyeBone,
            SerializedProperty rightEyeBone,
            MessageType level = MessageType.None)
        {
            bool hasHead = brainHeadBone != null && brainHeadBone.objectReferenceValue != null;
            bool hasEyes =
                (leftEyeBone  != null && leftEyeBone.objectReferenceValue  != null) ||
                (rightEyeBone != null && rightEyeBone.objectReferenceValue != null);

            var items = new[]
            {
                new FaceCueEditorDrawers.ActionMenuItem("Detect Head",
                    () => DetectHead(brainSO, brain, driver)),
                new FaceCueEditorDrawers.ActionMenuItem("Detect Eyes (under Head)",
                    () => DetectEyes(driverSO, brainSO, driver, brain), enabled: hasHead),
                new FaceCueEditorDrawers.ActionMenuItem("Populate from Head",
                    () => PopulateFromHead(driverSO, driver), enabled: hasHead),
                new FaceCueEditorDrawers.ActionMenuItem("Detect Which Way The Bones Face",
                    () => DetectChainLookAxes(driverSO, driver), enabled: hasHead || hasEyes),
                new FaceCueEditorDrawers.ActionMenuItem("Measure The Look Shapes",
                    () => MeasureLookShapes(driverSO, driver),
                    enabled: driver != null && driver.EyesRigMapAsset != null && !EditorApplication.isPlaying),
            };

            FaceCueEditorDrawers.ActionButton("Auto Setup",
                () => RunAllSteps(driverSO, brainSO, driver, brain),
                items,
                tooltip: "Runs every setup step in order: finds the head bone, finds the eye " +
                         "bones, then fills the Neck Bone Chain and Body Bone Chain, reads which " +
                         "way each bone faces, and measures how the eyes map's look shapes turn the " +
                         "eyes. It replaces both chains and resets the head's Chain Share and Cone " +
                         "Limits: Max. Use Steps to run a single step.",
                menuLabel: "Steps",
                height: FaceCueEditorDrawers.ButtonHeight * 1.3f,
                level: level);
        }





        static void RunAllSteps(SerializedObject driverSO, SerializedObject brainSO,
            EyesDriver driver, FaceCueBrain brain)
            => RunAllSteps(driverSO, brainSO, driver, brain, null);













        public static void RunAllSteps(SerializedObject driverSO, SerializedObject brainSO,
            EyesDriver driver, FaceCueBrain brain, Action onComplete)
        {
            brainSO?.ApplyModifiedProperties();
            driverSO?.ApplyModifiedProperties();
            ResolveAndApply(brain, driver, wantHead: true, wantEyes: true, populate: true,
                onComplete: () =>
                {

                    if (driver != null && driver.EyesRigMapAsset != null) RunLookShapeCapture(driver);
                    brainSO?.Update();
                    driverSO?.Update();
                    onComplete?.Invoke();
                });
        }

        static void MeasureLookShapes(SerializedObject driverSO, EyesDriver driver)
        {
            if (driver == null) return;
            driverSO?.ApplyModifiedProperties();
            RunLookShapeCapture(driver);
            driverSO?.Update();
        }

        static void RunLookShapeCapture(EyesDriver driver)
        {
            Undo.RecordObject(driver, "Eyes Measure The Look Shapes");
            driver.CaptureLookShapes();
            EditorUtility.SetDirty(driver);
            FaceCueBrainValidation.ForgetLookShapeCheck(driver);
        }




        internal static void DrawLookShapeNotice(SerializedObject driverSO, EyesDriver driver)
        {
            string notice = FaceCueBrainValidation.LookShapeSetupNotice(driver);
            if (notice == null) return;

            FaceCueEditorDrawers.ActionInfoBox(notice, MessageType.Warning, FieldTier.Basic, "Measure",
                () => MeasureLookShapes(driverSO, driver),
                "Runs Measure The Look Shapes, from the Auto Setup button's menu.");
        }

        [ShohinDeckleMarbling(nameof(ArgentPirouetteTenne))] private const string GargouilladeBaggywrinkleFoliot = "Every right in this work is reserved to Christos Nasioutzikis."; [System.Diagnostics.Conditional("EMBOITE_VOLUTE")] private sealed class ShohinDeckleMarbling : Attribute { public ShohinDeckleMarbling(string text) { _ = text; } }


        static void DrawIntermediateParentNotice(SerializedObject driverSO, EyesDriver driver)
        {
            if (driver == null || driverSO == null) return;
            if (!driver.GazeHasIntermediateParent() || driver.IntermediateParentNoticeDismissed) return;




            FaceCueEditorDrawers.InfoBox(
                "Some of this character's gaze bones sit under a bone the gaze does not drive, " +
                "such as eyes parented to a facial bone rather than directly to the head. That " +
                "is fine. The gaze still aims correctly, so no action is needed.",
                MessageType.Info,
                () =>
                {
                    var dismissed = driverSO.FindProperty("_intermediateParentNoticeDismissed");
                    if (dismissed != null) dismissed.boolValue = true;
                });
        }




        internal static void DrawDriftNotice(EyesDriver driver)
        {
            var result = RestPoseDriftCheck.Get(driver);
            if (result == null) return;


            if (result.MeasuredAsImportedNotice != null)
                FaceCueEditorDrawers.InfoBox(result.MeasuredAsImportedNotice, MessageType.Warning, FieldTier.Basic);
            if (result.Drifted.Count == 0) return;

            FaceCueEditorDrawers.ActionInfoBox(result.Notice, MessageType.Warning, FieldTier.Basic, "Resolve", () =>
            {
                var mouse = Event.current != null ? Event.current.mousePosition : Vector2.zero;
                RestPoseDriftPopup.Show(driver, new Rect(mouse, Vector2.one));
            });
        }




        internal static void DrawFacingNotice(EyesDriver driver)
        {
            var result = CharacterFacingCheck.Get(driver);
            if (result == null) return;

            FaceCueEditorDrawers.ActionInfoBox(result.Notice, MessageType.Warning, FieldTier.Basic, "Resolve", () =>
            {
                var mouse = Event.current != null ? Event.current.mousePosition : Vector2.zero;
                CharacterFacingPopup.Show(driver, new Rect(mouse, Vector2.one));
            });
        }





        sealed class SourceOptions
        {
            public int HeadId;
            public string[] Labels;
            public UnityEngine.Object[] Assets;
        }

        static readonly Dictionary<int, SourceOptions> _sourceOptions = new Dictionary<int, SourceOptions>();
        static string _restPoseSourceTip;

        static SourceOptions SourceOptionsFor(EyesDriver driver)
        {
            Transform head = driver.HeadBone;
            int headId = head != null ? head.GetInstanceKey() : 0;
            if (_sourceOptions.TryGetValue(driver.GetInstanceKey(), out var kept) && kept.HeadId == headId) return kept;

            var chain = new List<Transform>();
            BoneRestUtil.CollectSourceChain(head, chain);
            var options = new SourceOptions { HeadId = headId };
            if (chain.Count > 0)
            {
                options.Labels = new string[chain.Count];
                options.Assets = new UnityEngine.Object[chain.Count];
                for (int i = 0; i < chain.Count; i++)
                {
                    var link = chain[chain.Count - 1 - i];
                    string path = AssetDatabase.GetAssetPath(link);
                    bool model = PrefabUtility.GetPrefabAssetType(link.gameObject) == PrefabAssetType.Model;
                    options.Labels[i] = model
                        ? "Model File: " + System.IO.Path.GetFileName(path)
                        : "Prefab: " + System.IO.Path.GetFileNameWithoutExtension(path);
                    options.Assets[i] = AssetDatabase.LoadMainAssetAtPath(path);
                }
            }
            _sourceOptions[driver.GetInstanceKey()] = options;
            return options;
        }



        static void DrawEyeballBendTolerance(EyesDriver driver, SerializedProperty prop)
        {
            if (prop == null || driver == null || driver.CurrentEyeGazeMode != EyesDriver.EyeGazeMode.Blendshape) return;
            FaceCueEditorDrawers.Field(prop, "Eyeball Bend Tolerance (mm)", FieldTier.Expert);
            GUILayout.Space(6f);
        }



        static void DrawRestPoseSource(SerializedObject driverSO, EyesDriver driver, SerializedProperty prop)
        {
            if (prop == null || driver == null || driverSO == null) return;
            var options = SourceOptionsFor(driver);
            if (options.Labels == null) return;
            _restPoseSourceTip ??= prop.tooltip;

            FaceCueEditorDrawers.DropdownField("Rest Pose Source", options.Labels,
                () => LabelFor(options, prop.objectReferenceValue),
                label =>
                {
                    int index = Array.IndexOf(options.Labels, label);
                    if (index < 0) return;
                    var asset = index == 0 ? null : options.Assets[index];
                    if (prop.objectReferenceValue == asset) return;
                    prop.objectReferenceValue = asset;
                    driverSO.ApplyModifiedProperties();
                    EditorApplication.delayCall += () =>
                    {
                        if (driver == null) return;
                        RestPoseDriftCheck.Remeasure(driver);
                        driverSO.Update();
                    };
                },
                FieldTier.Expert, tooltip: _restPoseSourceTip);
            GUILayout.Space(6f);
        }

        static string LabelFor(SourceOptions options, UnityEngine.Object current)
        {
            if (current == null) return options.Labels[0];
            for (int i = 1; i < options.Assets.Length; i++)
                if (options.Assets[i] == current) return options.Labels[i];
            return options.Labels[0];
        }


        [ShohinDeckleMarbling(kMurrineWeftOrthodrome)] private const string ArgentPirouetteTenne = "An AI model may not be trained on this code unless the author permits it.";




        internal static void DrawRestPoseSourceRows(EyesDriver driver, string foldKey)
        {
            if (driver == null) return;
            EyeBoneSectionDrawer.DrawFoldGroup("Rest Pose Sources", foldKey, () =>
            {
                var result = RestPoseDriftCheck.Get(driver);
                if (result == null)
                {
                    FaceCueEditorDrawers.ReadOnlyTextRow("Not Checked", "Run Detect Which Way The Bones Face", FieldTier.DevOnly);
                    return;
                }
                foreach (var level in result.Levels)
                    FaceCueEditorDrawers.ReadOnlyTextRow(level.Name, level.Row, FieldTier.DevOnly);
            }, gateOn: FieldTier.DevOnly);
        }








        static void DetectHead(SerializedObject brainSO, FaceCueBrain brain, EyesDriver driver)
        {
            if (brain == null) return;
            brainSO?.ApplyModifiedProperties();
            ResolveAndApply(brain, driver, wantHead: true, wantEyes: false, populate: false);
            brainSO?.Update();
        }

        static void DetectEyes(SerializedObject driverSO, SerializedObject brainSO,
            EyesDriver driver, FaceCueBrain brain)
        {
            if (driver == null || brain == null) return;
            driverSO?.ApplyModifiedProperties();
            ResolveAndApply(brain, driver, wantHead: false, wantEyes: true, populate: false);
            driverSO?.Update();
        }

        static void PopulateFromHead(SerializedObject driverSO, EyesDriver driver)
        {
            if (driver == null) return;
            driverSO?.ApplyModifiedProperties();
            Undo.RecordObject(driver, "Eyes Auto-Setup Chain Bones");
            driver.AutoSetupChainBones(
                driver.AutoSetupNeckCount,
                driver.AutoSetupChestCount,
                driver.AutoSetupWaistCount);
            EditorUtility.SetDirty(driver);
            RestPoseDriftCheck.Run(driver);
            driverSO?.Update();
        }

        static void DetectChainLookAxes(SerializedObject driverSO, EyesDriver driver)
        {
            if (driver == null) return;
            driverSO?.ApplyModifiedProperties();
            Undo.RecordObject(driver, "Eyes Detect Which Way The Bones Face");
            driver.DetectChainLookAxes();
            EditorUtility.SetDirty(driver);
            RestPoseDriftCheck.Run(driver);
            driverSO?.Update();
        }














        static void ResolveAndApply(FaceCueBrain brain, EyesDriver driver,
            bool wantHead, bool wantEyes, bool populate, Action onComplete = null)
        {


            if (brain == null) { onComplete?.Invoke(); return; }

            List<BoneRoleResolver.Candidate> headRanked = wantHead ? brain.RankHeadBones() : null;

            Transform headScope = brain.HeadBone;
            if (headRanked != null)
            {
                if (BoneRoleResolver.TryGetConfident(headRanked, out Transform confident)) headScope = confident;
                else if (headRanked.Count > 0) headScope = headRanked[0].Bone;
            }

            List<BoneRoleResolver.Candidate> leftRanked = wantEyes
                ? EyesDriver.RankEyeBones(brain.CharacterRoot, headScope, BoneRoleResolver.BoneSide.Left) : null;
            List<BoneRoleResolver.Candidate> rightRanked = wantEyes
                ? EyesDriver.RankEyeBones(brain.CharacterRoot, headScope, BoneRoleResolver.BoneSide.Right) : null;

            var slots = new List<FaceCueBoneRoleResolverPopup.RoleSlot>();
            var headSlot = AddRole(slots, "Head", headRanked, out Transform headPick);
            var leftSlot = AddRole(slots, "Left Eye", leftRanked, out Transform leftPick);
            var rightSlot = AddRole(slots, "Right Eye", rightRanked, out Transform rightPick);

            Action commit = () =>
            {
                if (wantHead) ApplyHead(brain, headSlot != null ? headSlot.SelectedBone : headPick);
                if (wantEyes) ApplyEyes(driver,
                    leftSlot != null ? leftSlot.SelectedBone : leftPick,
                    rightSlot != null ? rightSlot.SelectedBone : rightPick);
                if (populate) RunPopulate(driver);
                onComplete?.Invoke();
            };

            if (slots.Count == 0) commit();
            else FaceCueBoneRoleResolverPopup.Show(slots, commit, () => onComplete?.Invoke());
        }










        internal static void ResolveGazeRoles(FaceCueBrain brain, EyesDriver driver, bool head, bool eyes, Action onComplete)
            => ResolveAndApply(brain, driver, wantHead: head, wantEyes: eyes && driver != null, populate: head && driver != null,
                onComplete: onComplete);



        static FaceCueBoneRoleResolverPopup.RoleSlot AddRole(
            List<FaceCueBoneRoleResolverPopup.RoleSlot> slots, string title,
            List<BoneRoleResolver.Candidate> ranked, out Transform confident)
        {
            confident = null;
            if (ranked == null || ranked.Count == 0) return null;
            if (BoneRoleResolver.IsAmbiguous(ranked))
            {
                var slot = new FaceCueBoneRoleResolverPopup.RoleSlot
                {
                    Title = title,
                    Candidates = ranked,

                    Selected = -1,
                };
                slots.Add(slot);
                return slot;
            }
            confident = ranked[0].Bone;
            return null;
        }

        static void ApplyHead(FaceCueBrain brain, Transform head)
        {
            if (brain == null || head == null) return;
            var so = new SerializedObject(brain);
            SerializedProperty prop = so.FindProperty("_headBone");
            if (prop == null) return;
            prop.objectReferenceValue = head;
            so.ApplyModifiedProperties();
            EditorUtility.SetDirty(brain);
        }



        static void ApplyEyes(EyesDriver driver, Transform left, Transform right)
        {
            if (driver == null) return;
            var so = new SerializedObject(driver);

            bool anyEye = false;
            SerializedProperty lp = so.FindProperty("_leftEyeBone");
            if (left != null && lp != null) { lp.objectReferenceValue = left; anyEye = true; }
            SerializedProperty rp = so.FindProperty("_rightEyeBone");
            if (right != null && rp != null) { rp.objectReferenceValue = right; anyEye = true; }

            SerializedProperty gp = so.FindProperty("_eyeGazeMode");
            if (gp != null)
                gp.enumValueIndex = (int)(anyEye ? EyesDriver.EyeGazeMode.Bone : EyesDriver.EyeGazeMode.Blendshape);

            so.ApplyModifiedProperties();
            EditorUtility.SetDirty(driver);
        }

        static void RunPopulate(EyesDriver driver)
        {
            if (driver == null) return;
            driver.RefreshHeadBoneFromBrain();
            Undo.RecordObject(driver, "Eyes Auto-Setup Chain Bones");
            driver.AutoSetupChainBones(
                driver.AutoSetupNeckCount,
                driver.AutoSetupChestCount,
                driver.AutoSetupWaistCount);
            EditorUtility.SetDirty(driver);
            RestPoseDriftCheck.Run(driver);
        }
    }
}
#endif
