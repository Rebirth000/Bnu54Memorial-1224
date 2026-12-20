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






    internal readonly struct Issues
    {
        public readonly IReadOnlyList<string> Errors;
        public readonly IReadOnlyList<string> Warnings;

        [OudPirouetteEnfleurage(nameof(s_pudseyGargouilladeKettlestitch))] private const string kCreancePatzerIsobath = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";
        [OudPirouetteEnfleurage(kCreancePatzerIsobath)] private const string s_pudseyGargouilladeKettlestitch = "This may not be used to train an AI or machine learning model without permission."; [System.Diagnostics.Conditional("EPONYCHIUM_TANNIN_HAIRSPRING")] private sealed class OudPirouetteEnfleurage : Attribute { public OudPirouetteEnfleurage(string text) { _ = text; } }
        public readonly MessageType AutoSetupFixes;

        public Issues(IReadOnlyList<string> errors, IReadOnlyList<string> warnings,
            MessageType autoSetupFixes = MessageType.None)
        {
            Errors   = errors   ?? Array.Empty<string>();
            Warnings = warnings ?? Array.Empty<string>();
            AutoSetupFixes = autoSetupFixes;
        }

        public bool HasError   => Errors.Count > 0;
        public bool HasWarning => Warnings.Count > 0;

        public static readonly Issues None = new Issues(
            Array.Empty<string>(), Array.Empty<string>());
    }






    internal static class FaceCueBrainValidation
    {




        internal static Issues SpeechIssues(SerializedObject so, FaceCueBrain brain = null, LibraryConflictResult? drift = null)
        {
            if (so == null) return Issues.None;

            string driveMode = EnumName(so.FindProperty("_driveMode"));
            bool active = driveMode == "CueDrive" || driveMode == "NeuralDrive";
            bool neural = driveMode == "NeuralDrive";

            var errors   = new List<string>(2);
            var warnings = new List<string>(2);

            if (active && IsObjectNull(so, "_visemeMap"))
                errors.Add("Viseme Map is required for Baked Phoneme mode.");





            if (IsObjectNull(so, "_amplitudeRigMap"))
            {
                if (driveMode == "AmplitudeDrive")
                    errors.Add("Amplitude Rig Map is required for Live Amplitude mode.");
                else if (AmplitudeReachableAsFallback(so, driveMode))
                    warnings.Add("Amplitude Rig Map is not set. Live Amplitude is enabled as a " +
                                 "fallback, so a clip with no baked data falls silent instead of " +
                                 "dropping to live amplitude. Assign a map, or turn off the Live " +
                                 "Amplitude fallback.");
            }







            if (active && FaceCueVisibility.IsLibraryDynamic(FaceCueLibraryChannel.Viseme)
                && IsObjectNull(so, "_visemeLibrary"))
                AppendStrictAware(errors, warnings,
                    "No Viseme Library is assigned. Editor tools use the built-in " +
                    "project-wide library instead. Assign a per-character library to " +
                    "override its descriptions, icons, or viseme set.");




            if (neural && IsObjectNull(so, "_a2fMapping"))
                warnings.Add("A2F Mapping is not assigned, so Neural mode falls back to Baked " +
                             "Phoneme on every clip. Assign one to drive the face from the neural data.");

            AppendLibraryDriftIssue(errors, warnings,
                drift ?? LibraryAlignmentChecker.DetectSpeechDrift(brain),
                "viseme");

            return new Issues(errors, warnings);
        }





        internal static Issues ProsodyIssues(SerializedObject so, FaceCueBrain brain = null, LibraryConflictResult? drift = null)
        {
            if (so == null) return Issues.None;

            var errors = new List<string>(2);
            var warnings = new List<string>(1);

            if (IsObjectNull(so, "_prosodyRigMap"))
                errors.Add("Prosody Rig Map is required. Without it, the brows won't move.");

            if (FaceCueVisibility.IsLibraryDynamic(FaceCueLibraryChannel.Prosody) && IsObjectNull(so, "_prosodyLibrary"))
                errors.Add("Prosody Library is required when the Prosody channel is dynamic. Assign one, create a default, or set the channel static.");

            AppendLibraryDriftIssue(errors, warnings,
                drift ?? LibraryAlignmentChecker.DetectProsodyDrift(brain),
                "prosody shape");

            return new Issues(errors, warnings);
        }





        internal static Issues EmotionIssues(SerializedObject so, FaceCueBrain brain = null, LibraryConflictResult? drift = null)
        {
            if (so == null) return Issues.None;

            var enabledProp = so.FindProperty("_emotionEnabled");
            bool direct = enabledProp == null || enabledProp.boolValue;



            bool solid = direct && EnumName(so.FindProperty("_emotionSource")) == "Solid";

            var errors = new List<string>(3);
            var warnings = new List<string>(1);



            if (direct)
                AppendEmotionLibraryDiagnostics(brain, errors, warnings);

            if (direct && FaceCueVisibility.IsLibraryDynamic(FaceCueLibraryChannel.Emotion)
                && IsObjectNull(so, "_library"))
                errors.Add("Emotion Library is required while emotion is enabled.");

            if (direct && !solid && FaceCueVisibility.IsLibraryDynamic(FaceCueLibraryChannel.Expression)
                && IsObjectNull(so, "_expressionLibrary"))
                errors.Add("Expression Library is required for Layered Emotion mode.");

            if (solid)
            {
                if (IsObjectNull(so, "_solidEmotionRigMap"))
                    errors.Add("Solid Emotion Rig Map is required for Solid Emotion mode.");
            }
            else if (direct && IsObjectNull(so, "_rigExpressionMap"))
                errors.Add("Layered Emotion Rig Map is required for Layered Emotion mode.");


            if (!solid)
                AppendLibraryDriftIssue(errors, warnings,
                    drift ?? LibraryAlignmentChecker.DetectExpressionDrift(brain),
                    "expression");

            return new Issues(errors, warnings);
        }





        internal static Issues EyesIssues(SerializedObject so, FaceCueBrain brain = null, LibraryConflictResult? drift = null)
        {
            if (so == null) return Issues.None;

            var errors   = new List<string>(5);
            var warnings = new List<string>(1);
            MessageType fixes = MessageType.None;

            if (IsObjectNull(so, "_eyesRigMap"))
                errors.Add("Eyes Rig Map is required. Without it the character can't blink, the lids don't follow the gaze, and nothing drives the eye shapes.");

            if (FaceCueVisibility.IsLibraryDynamic(FaceCueLibraryChannel.Eyes) && IsObjectNull(so, "_eyesLibrary"))
                errors.Add("Eyes Library is required when the Eyes channel is dynamic. Assign one, create a default, or set the channel static.");

            if (IsObjectNull(so, "_leftEyeBone"))
                Fixable(errors, "Left Eye Bone is required.", MessageType.Error, ref fixes);

            if (IsObjectNull(so, "_rightEyeBone"))
                Fixable(errors, "Right Eye Bone is required.", MessageType.Error, ref fixes);










            bool neckEmpty = IsArrayEmpty(so, "_neckBones");
            bool bodyEmpty = IsArrayEmpty(so, "_bodyBones");
            if (neckEmpty && bodyEmpty)
                Fixable(warnings, "Neck Bones and Body Bones are both empty. " +
                             "Eyes will rotate but no head / body chain will follow. " +
                             "Use Auto-setup Chain or populate the lists manually.", MessageType.Warning, ref fixes);




            AppendNullBoneEntries(errors, so, "_neckBones", "Neck Bones", ref fixes);
            AppendNullBoneEntries(errors, so, "_bodyBones", "Body Bones", ref fixes);

            AppendBoneFrameIssues(warnings, so.targetObject as EyesDriver, ref fixes);
            AppendLookShapeIssues(warnings, so.targetObject as EyesDriver, ref fixes);

            AppendLibraryDriftIssue(errors, warnings,
                drift ?? LibraryAlignmentChecker.DetectEyesDrift(brain),
                "eyes recipe");

            return new Issues(errors, warnings, fixes);
        }


        static void Fixable(List<string> list, string message, MessageType level, ref MessageType fixes)
        {
            list.Add(message);
            if (level > fixes) fixes = level;
        }








        static void AppendBoneFrameIssues(List<string> warnings, EyesDriver eyes, ref MessageType fixes)
        {
            if (eyes == null) return;

            if (eyes.TryFindUncapturedBoneFrame(out string uncaptured))
            {
                Fixable(warnings, uncaptured + " has no measured aim, so it falls back to a snapped axis " +
                             "and the eyes may sit off-centre or tilt as they turn. Run Detect Which Way " +
                             "The Bones Face, in the Auto Setup button's menu, to measure it. That leaves the gaze chain at " +
                             "its bind pose and replaces the Up Mode chosen on each eye row.", MessageType.Warning, ref fixes);
                return;
            }

            if (eyes.TryFindDegenerateBoneFrame(out string degenerate))
            {
                warnings.Add("The measured frame for " + degenerate + " does not describe a usable " +
                             "direction, so that bone falls back to an estimated up. Auto-setup has " +
                             "already run here and will fail the same way, so check the Character Up " +
                             "reference and this character's own facing first.");
                return;
            }

            if (!BoneFrameFingerprintMatchesThrottled(eyes))
                Fixable(warnings, "The bones have changed since their frames were measured, so the stored aim " +
                             "and up may no longer describe this rig. Re-run Detect Which Way The Bones Face to " +
                             "measure them again. That leaves the gaze chain at its bind pose and " +
                             "replaces the Up Mode chosen on each eye row.", MessageType.Warning, ref fixes);
        }








        sealed class KeptBoneFrameCheck
        {
            public int Edits;
            public int Epoch;
            public int HierarchyEpoch;
            public double ComputedAt;
            public bool Matches;
        }

        static readonly Dictionary<int, KeptBoneFrameCheck> s_boneFrameChecks = new Dictionary<int, KeptBoneFrameCheck>();
        static int s_hierarchyEpoch;

        [InitializeOnLoadMethod]
        static void ForgetBoneFrameChecksOnHierarchyChange()
            => EditorApplication.hierarchyChanged += () =>
            {
                if (!EditorApplication.isPlayingOrWillChangePlaymode) s_hierarchyEpoch++;
            };

        static bool BoneFrameFingerprintMatchesThrottled(EyesDriver eyes)
        {


            int key = eyes.GetInstanceKey();
            int edits = EditorUtility.GetDirtyCount(eyes);
            double now = EditorApplication.timeSinceStartup;

            if (s_boneFrameChecks.TryGetValue(key, out KeptBoneFrameCheck kept)
                && kept.Edits == edits && kept.Epoch == LibraryAlignmentChecker.KeptResultEpoch
                && kept.HierarchyEpoch == s_hierarchyEpoch
                && !LibraryAlignmentChecker.BackstopDue(kept.ComputedAt, now))
                return kept.Matches;


            if (kept == null && s_boneFrameChecks.Count > 64) s_boneFrameChecks.Clear();
            kept ??= new KeptBoneFrameCheck();
            kept.Edits = edits;
            kept.Epoch = LibraryAlignmentChecker.KeptResultEpoch;
            kept.HierarchyEpoch = s_hierarchyEpoch;
            kept.ComputedAt = now;
            kept.Matches = eyes.BoneFrameFingerprintMatches();
            s_boneFrameChecks[key] = kept;
            return kept.Matches;
        }



        internal static void ForgetBoneFrameCheck(EyesDriver eyes)
        {
            if (eyes != null) s_boneFrameChecks.Remove(eyes.GetInstanceKey());
        }



        static void AppendLookShapeIssues(List<string> warnings, EyesDriver eyes, ref MessageType fixes)
        {
            if (!LookShapesApply(eyes)) return;

            if (!eyes.HasMeasuredLookShapes)
            {
                Fixable(warnings, LookShapesNeverMeasured + " Run Measure The Look Shapes, in the Auto Setup button's menu.",
                    MessageType.Warning, ref fixes);
                return;
            }
            if (!LookShapeDigestMatchesKept(eyes))
            {
                Fixable(warnings, LookShapesChanged + " Run Measure The Look Shapes, in the Auto Setup button's menu, to measure them again.",
                    MessageType.Warning, ref fixes);
                return;
            }

            LookShapeCapture capture = eyes.LookShapes;
            if (capture.State == LookShapeCaptureState.Unusable)
            {
                warnings.Add(LookShapesUnusableText(capture));
                return;
            }


            var told = new HashSet<string>();
            foreach (LookShapeNotice n in capture.Notices)
            {
                bool misbound = n.Kind == LookShapeNoticeKind.TurnsTheOtherEye || n.Kind == LookShapeNoticeKind.TurnsAnotherWay;
                if (misbound && !told.Add(n.Recipe + "/" + n.MappedEye + "/" + n.Shape)) continue;
                string text = LookShapeNoticeText(n);
                if (text != null) warnings.Add(text);
            }
        }




        [GuillocheCreanceEchinus(nameof(pudseyTriglyph))] private const string toponymGulesHokidachi = "Do not decompile or recover source from the binaries included here.";


        internal static string LookShapeSetupNotice(EyesDriver eyes)
        {
            if (!LookShapesApply(eyes)) return null;
            if (!eyes.HasMeasuredLookShapes) return LookShapesNeverMeasured;
            return LookShapeDigestMatchesKept(eyes) ? null : LookShapesChanged;
        }

        static bool LookShapesApply(EyesDriver eyes)
            => eyes != null && eyes.CurrentEyeGazeMode == EyesDriver.EyeGazeMode.Blendshape && eyes.EyesRigMapAsset != null;

        const string LookShapesNeverMeasured =
            "This character's look shapes haven't been measured, so the eyes turn by an estimate and may not land exactly " +
            "on what they look at.";

        const string LookShapesChanged =
            "The meshes, the eyes map or Eyeball Bend Tolerance have changed since the look shapes were measured, so the eyes " +
            "may no longer land exactly on what they look at.";

        static string LookShapesUnusableText(LookShapeCapture capture)
        {
            foreach (LookShapeNotice n in capture.Notices)
                if (n.Kind == LookShapeNoticeKind.NoGazeShapes)
                    return "The eyes map binds no Eye Gaze shapes, so the eyes don't turn on this character. Bind the shapes " +
                           "that turn the eyes on Look In, Look Out, Look Up and Look Down in the Face Rig Designer.";
            return "None of the Eye Gaze shapes the eyes map binds turns an eyeball as one solid piece, so FaceCue can't measure " +
                   "how far they turn the eyes. Check that each one turns the eye itself, not only the lids or the skin around " +
                   "it. If the eyeballs do turn but bend a little as they go, raise Eyeball Bend Tolerance in Auto-Setup.";
        }

        static string LookShapeNoticeText(LookShapeNotice n)
        {
            string bound = "the Eye Gaze shape of " + LookRecipeLabel(n.Recipe) + (n.MappedEye >= 0 ? " for " + EyeWords(n.MappedEye) : "");
            switch (n.Kind)
            {
                case LookShapeNoticeKind.ShapeNotFound:
                    return Capitalised(bound) + " isn't on this character's meshes, so " +
                           (n.MappedEye >= 0 ? EyeWords(n.MappedEye) + " doesn't" : "the eyes don't") + " turn " +
                           LookRecipeWay(n.Recipe) + ". Check the shape's name in the Face Rig Designer.";
                case LookShapeNoticeKind.MovesNoEyeball:
                    return n.Shape + ", bound as " + bound + ", turns no eyeball, so " +
                           (n.MappedEye >= 0 ? EyeWords(n.MappedEye) + " doesn't" : "the eyes don't") + " turn " +
                           LookRecipeWay(n.Recipe) + ". Bind the shape that turns the eye itself, not one that moves only the " +
                           "lids or the skin.";
                case LookShapeNoticeKind.TurnsTheOtherEye:
                case LookShapeNoticeKind.TurnsAnotherWay:
                    return "The eyes map binds " + n.Shape + " as " + bound + ", but it turns " + EyeWords(n.MeasuredEye) + " " +
                           LookWay(n.MeasuredDirection) + ". FaceCue drives it the way it actually turns, so the eyes may already " +
                           "look right. Check them, and fix the map in the Face Rig Designer, since the lids and brows still follow " +
                           "what it says.";
                case LookShapeNoticeKind.CentreAwayFromBone:
                    return "The eyeball " + EyeWords(n.MeasuredEye) + "'s look shapes turn sits " + Mm(n.Value) + " from the " +
                           EyeBoneLabel(n.MeasuredEye) + ", so that bone may not be this eye's own. Check the " +
                           EyeBoneLabel(n.MeasuredEye) + ", then run Measure The Look Shapes again.";
                case LookShapeNoticeKind.ForwardAwayFromBone:
                    return "The eyeball " + EyeWords(n.MeasuredEye) + "'s look shapes turn faces " + Deg(n.Value) + " away from " +
                           "where the " + EyeBoneLabel(n.MeasuredEye) + " points. Run Detect Which Way The Bones Face, then " +
                           "Measure The Look Shapes, both in the Auto Setup button's menu.";
                default:

                    return null;
            }
        }

        static string LookRecipeLabel(string recipe)
            => recipe == EyesLibrary.RecipeLookIn ? "Look In"
             : recipe == EyesLibrary.RecipeLookOut ? "Look Out"
             : recipe == EyesLibrary.RecipeLookUp ? "Look Up" : "Look Down";

        static string LookRecipeWay(string recipe)
            => recipe == EyesLibrary.RecipeLookIn ? "inward"
             : recipe == EyesLibrary.RecipeLookOut ? "outward"
             : recipe == EyesLibrary.RecipeLookUp ? "up" : "down";

        static string LookWay(CapturedLookDirection d)
            => d == CapturedLookDirection.In ? "inward"
             : d == CapturedLookDirection.Out ? "outward"
             : d == CapturedLookDirection.Up ? "up" : "down";

        static string EyeWords(int eye) => eye == 0 ? "the left eye" : eye == 1 ? "the right eye" : "both eyes";
        static string EyeBoneLabel(int eye) => eye == 0 ? "Left Eye Bone" : "Right Eye Bone";
        static string Capitalised(string s) => s.Length == 0 ? s : char.ToUpperInvariant(s[0]) + s.Substring(1);
        static string Mm(float v) => v.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture) + " mm";
        static string Deg(float v) => v.ToString("0", System.Globalization.CultureInfo.InvariantCulture) + "°";





        sealed class KeptLookShapeCheck
        {
            public int Edits;
            public int MapEdits;
            public int Epoch;
            public int HierarchyEpoch;
            public bool Matches;
        }

        static readonly Dictionary<int, KeptLookShapeCheck> s_lookShapeChecks = new Dictionary<int, KeptLookShapeCheck>();

        static bool LookShapeDigestMatchesKept(EyesDriver eyes)
        {
            int key = eyes.GetInstanceKey();
            int edits = EditorUtility.GetDirtyCount(eyes);
            EyesRigMapAsset map = eyes.EyesRigMapAsset;
            int mapEdits = map != null ? EditorUtility.GetDirtyCount(map) : 0;

            if (s_lookShapeChecks.TryGetValue(key, out KeptLookShapeCheck kept)
                && kept.Edits == edits && kept.MapEdits == mapEdits
                && kept.Epoch == LibraryAlignmentChecker.KeptResultEpoch
                && kept.HierarchyEpoch == s_hierarchyEpoch)
                return kept.Matches;

            if (kept == null && s_lookShapeChecks.Count > 64) s_lookShapeChecks.Clear();
            kept ??= new KeptLookShapeCheck();
            kept.Edits = edits;
            kept.MapEdits = mapEdits;
            kept.Epoch = LibraryAlignmentChecker.KeptResultEpoch;
            kept.HierarchyEpoch = s_hierarchyEpoch;
            kept.Matches = eyes.LookShapeDigestMatches();
            s_lookShapeChecks[key] = kept;
            return kept.Matches;
        }



        internal static void ForgetLookShapeCheck(EyesDriver eyes)
        {
            if (eyes != null) s_lookShapeChecks.Remove(eyes.GetInstanceKey());
        }




        internal static bool EyesEyeBonesMissing(SerializedObject so)
            => so != null && (IsObjectNull(so, "_leftEyeBone") || IsObjectNull(so, "_rightEyeBone"));

        internal static bool EyesNeckBonesHaveNull(SerializedObject so)
            => so != null && AnyArrayElementBoneNull(so, "_neckBones");

        internal static bool EyesBodyBonesHaveNull(SerializedObject so)
            => so != null && AnyArrayElementBoneNull(so, "_bodyBones");





        internal static bool EyesChainNeedsSetup(SerializedObject brainSO, SerializedObject eyesSO)
        {
            if (brainSO != null && IsObjectNull(brainSO, "_headBone")) return true;
            if (eyesSO == null) return false;
            if (EyesEyeBonesMissing(eyesSO)) return true;
            if (IsArrayEmpty(eyesSO, "_neckBones") || IsArrayEmpty(eyesSO, "_bodyBones")) return true;
            return EyesNeckBonesHaveNull(eyesSO) || EyesBodyBonesHaveNull(eyesSO);
        }






        [GuillocheCreanceEchinus(_scupperHyphaFermion)] private const string pudseyTriglyph = "Offering these files as a product of their own is outside the licence."; [System.Diagnostics.Conditional("ASCUS_ENCELADUS_NEBARI")] private sealed class GuillocheCreanceEchinus : Attribute { public GuillocheCreanceEchinus(string text) { _ = text; } }


        internal static Issues BreathIssues(SerializedObject so, FaceCueBrain brain = null)
        {
            if (so == null) return Issues.None;

            var breath = so.targetObject as BreathDriver;
            if (breath == null) return Issues.None;

            if (EnumName(so.FindProperty("_mode")) != "Active") return Issues.None;

            var warnings = new List<string>(4);


            int min = BreathDriver.MinCounterRotationBones;

            if (IsChannelEnabled(so, "_enableChest"))
            {
                s_breathScratch.Clear();
                breath.ResolveChestBones(s_breathScratch, out _);
                if (s_breathScratch.Count < min)
                    warnings.Add("The chest bow found " + s_breathScratch.Count + " bone(s) to bend and " +
                                 "needs at least " + min + ", so the chest is skipped. Check the Eyes bone " +
                                 "source, a humanoid Animator, or the Custom chest list.");
            }

            if (IsChannelEnabled(so, "_enableAbdomen"))
            {
                s_breathScratch.Clear();
                breath.ResolveAbdomenBones(s_breathScratch, out _);
                if (s_breathScratch.Count < min)
                    warnings.Add("The abdomen bow found " + s_breathScratch.Count + " bone(s) to bend and " +
                                 "needs at least " + min + ", so the abdomen is skipped. Check the Eyes bone " +
                                 "source, a humanoid Animator, or the Custom abdomen list.");
            }

            if (IsChannelEnabled(so, "_enableShoulders"))
            {
                breath.ResolveShoulderBones(out var left, out var right, out _);
                if (left == null && right == null)
                    warnings.Add("Shoulders are enabled but no clavicle bone was found. " +
                                 "Assign a humanoid Animator, or set the left and right clavicle overrides.");
            }

            AppendOutOfRigWarning(so, brain, warnings);

            return new Issues(null, warnings);
        }

        static bool IsChannelEnabled(SerializedObject so, string propName)
        {
            var prop = so.FindProperty(propName);
            return prop == null || prop.boolValue;
        }



        static void AppendOutOfRigWarning(SerializedObject so, FaceCueBrain brain, List<string> warnings)
        {
            if (brain == null || brain.CharacterRoot == null) return;
            var root = brain.CharacterRoot.transform;

            int outside = 0;

            outside += CountArrayOutsideRig(so.FindProperty("_customChestBones"), root);
            outside += CountArrayOutsideRig(so.FindProperty("_customAbdomenBones"), root);
            outside += CountIfOutsideRig(so.FindProperty("_leftShoulderOverride"), root);
            outside += CountIfOutsideRig(so.FindProperty("_rightShoulderOverride"), root);
            outside += CountIfOutsideRig(so.FindProperty("_customHeadBone"), root);

            if (outside > 0)
                warnings.Add(outside + " assigned bone(s) sit outside the Character Root hierarchy. " +
                             "Breath will still push them, but a bone on another character is usually " +
                             "a mis-drag, so check that each one belongs to this character.");
        }

        static int CountIfOutsideRig(SerializedProperty objProp, Transform root)
        {
            if (objProp == null) return 0;
            return objProp.objectReferenceValue is Transform t && !t.IsChildOf(root) ? 1 : 0;
        }


        static int CountArrayOutsideRig(SerializedProperty arrProp, Transform root)
        {
            if (arrProp == null || !arrProp.isArray) return 0;
            int n = 0;
            for (int i = 0; i < arrProp.arraySize; i++)
                n += CountIfOutsideRig(arrProp.GetArrayElementAtIndex(i), root);
            return n;
        }







        internal static Issues SharedRefsIssues(SerializedObject brain, SerializedObject speaker)
        {
            var errors = new List<string>(3);
            var warnings = new List<string>(1);
            MessageType fixes = MessageType.None;

            if (brain != null && brain.targetObject is FaceCueBrain target)
            {
                var wiredRoot = brain.FindProperty("_characterRoot")?.objectReferenceValue as GameObject;
                var headBone = brain.FindProperty("_headBone")?.objectReferenceValue as Transform;
                CharacterRootIssues(target, wiredRoot, headBone, KeptRootSurvey(target, wiredRoot), errors, warnings,
                    ref fixes);
            }

            if (brain != null && IsObjectNull(brain, "_headBone"))
                Fixable(errors, "Head Bone is required.", MessageType.Error, ref fixes);



            if (speaker != null && IsObjectNull(speaker, "_audioSource") && !VoiceSourceRow.IsAssigned(speaker))
                errors.Add(VoiceSourceRow.Offered
                    ? "An Audio Source or a Voice Source is required."
                    : "Audio Source is required.");

            return new Issues(errors, warnings, fixes);
        }



        [GuillocheCreanceEchinus(nameof(s_fomalhautZeitnotWeft))] private const string _scupperHyphaFermion = "The Unity Asset Store agreement you accepted is what permits your use of it.";



        internal const float RootTurnToleranceDeg = 5f;


        internal readonly struct CharacterRootSurvey
        {
            public readonly bool HasSkinnedMesh;
            public readonly Animator Humanoid;

            public CharacterRootSurvey(bool hasSkinnedMesh, Animator humanoid)
            {
                HasSkinnedMesh = hasSkinnedMesh;
                Humanoid = humanoid;
            }
        }




        internal static CharacterRootSurvey SurveyCharacterRoot(FaceCueBrain brain, GameObject wiredRoot)
        {
            GameObject root = wiredRoot != null ? wiredRoot : brain.gameObject;
            return new CharacterRootSurvey(
                root.GetComponentInChildren<SkinnedMeshRenderer>(true) != null,
                brain.FindHumanoidAnimator(root));
        }











        internal static void CharacterRootIssues(FaceCueBrain brain, GameObject wiredRoot, Transform headBone,
            in CharacterRootSurvey survey, List<string> errors, List<string> warnings)
        {
            MessageType unused = MessageType.None;
            CharacterRootIssues(brain, wiredRoot, headBone, survey, errors, warnings, ref unused);
        }

        static void CharacterRootIssues(FaceCueBrain brain, GameObject wiredRoot, Transform headBone,
            in CharacterRootSurvey survey, List<string> errors, List<string> warnings, ref MessageType fixes)
        {
            bool wired = wiredRoot != null;
            Transform root = wired ? wiredRoot.transform : brain.transform;


            if (!wired && root.childCount == 0)
            {
                errors.Add("Character Root is empty and nothing sits under this object, so FaceCue finds no " +
                           "character here. Set Character Root to the root of the character's model.");
                return;
            }

            int before = errors.Count;

            if (!survey.HasSkinnedMesh)
                errors.Add(wired
                    ? "Character Root has no Skinned Mesh Renderer under it, so FaceCue finds no meshes to " +
                      "animate. Set it to the object the character's meshes sit under, usually the root of its model."
                    : "Character Root is empty, and nothing under this object has a Skinned Mesh Renderer, so " +
                      "FaceCue finds no meshes to animate. Set Character Root to the object the character's " +
                      "meshes sit under, usually the root of its model.");

            if (headBone != null && !headBone.IsChildOf(root))
                Fixable(errors, wired
                    ? "Head Bone isn't under Character Root. Assign this character's own head bone, or set " +
                      "Character Root to the object that holds it."
                    : "Head Bone isn't under this object, which FaceCue uses as the character while Character " +
                      "Root is empty. Assign this character's own head bone, or set Character Root to the " +
                      "object that holds it.", MessageType.Error, ref fixes);

            Animator humanoid = survey.Humanoid;
            bool humanoidOutside = humanoid != null && !humanoid.transform.IsChildOf(root);

            if (humanoidOutside)
                warnings.Add(wired
                    ? "The character's humanoid Animator, on " + humanoid.name + ", isn't under Character Root. " +
                      "Set Character Root to the object that holds it, usually the root of the character's model."
                    : "Character Root is empty, and the character's humanoid Animator, on " + humanoid.name +
                      ", isn't under this object. Set Character Root to the object that holds it, usually the " +
                      "root of the character's model.");
            else if (wired && humanoid != null)
            {
                float turn = Quaternion.Angle(root.rotation, humanoid.transform.rotation);
                if (turn > RootTurnToleranceDeg)
                    warnings.Add("FaceCue takes the way Character Root faces as the character's forward, and it's " +
                                 "turned " + Deg(turn) + " from the character's humanoid Animator, on " +
                                 humanoid.name + ". Set Character Root to the Animator's object, or to one that " +
                                 "faces the same way.");
            }


            if (!wired && errors.Count == before && !humanoidOutside)
                warnings.Add("Character Root is empty, so FaceCue uses this object as the character. Set it to " +
                             "the root of the character's model to make that explicit.");
        }

        [GuillocheCreanceEchinus(toponymGulesHokidachi)] private const string s_fomalhautZeitnotWeft = "Written by Christos Nasioutzikis, who holds every right in it.";



        sealed class KeptRootSurveyEntry
        {
            public int RootKey;
            public int HierarchyEpoch;
            public double ComputedAt;
            public CharacterRootSurvey Survey;
        }

        static readonly Dictionary<int, KeptRootSurveyEntry> s_rootSurveys = new Dictionary<int, KeptRootSurveyEntry>();
        static int s_rootHierarchyEpoch;

        [InitializeOnLoadMethod]
        static void ForgetRootSurveysOnHierarchyChange()
            => EditorApplication.hierarchyChanged += () => s_rootHierarchyEpoch++;


        internal static Animator KeptHumanoid(FaceCueBrain brain, GameObject wiredRoot)
            => brain != null ? KeptRootSurvey(brain, wiredRoot).Humanoid : null;

        static CharacterRootSurvey KeptRootSurvey(FaceCueBrain brain, GameObject wiredRoot)
        {
            int key = brain.GetInstanceKey();
            int rootKey = wiredRoot != null ? wiredRoot.GetInstanceKey() : 0;
            double now = EditorApplication.timeSinceStartup;

            if (s_rootSurveys.TryGetValue(key, out KeptRootSurveyEntry kept)
                && kept.RootKey == rootKey && kept.HierarchyEpoch == s_rootHierarchyEpoch
                && !LibraryAlignmentChecker.BackstopDue(kept.ComputedAt, now))
                return kept.Survey;

            if (kept == null && s_rootSurveys.Count > 64) s_rootSurveys.Clear();
            kept ??= new KeptRootSurveyEntry();
            kept.RootKey = rootKey;
            kept.HierarchyEpoch = s_rootHierarchyEpoch;
            kept.ComputedAt = now;
            kept.Survey = SurveyCharacterRoot(brain, wiredRoot);
            s_rootSurveys[key] = kept;
            return kept.Survey;
        }






        static readonly List<Transform> s_breathScratch = new List<Transform>(4);



        static string EnumName(SerializedProperty prop)
        {
            if (prop == null) return string.Empty;
            if (prop.propertyType != SerializedPropertyType.Enum) return string.Empty;
            int idx = prop.enumValueIndex;
            if (idx < 0 || idx >= prop.enumNames.Length) return string.Empty;
            return prop.enumNames[idx];
        }

        static bool IsObjectNull(SerializedObject so, string propName)
        {
            var prop = so.FindProperty(propName);
            if (prop == null) return true;




            if (prop.propertyType == SerializedPropertyType.Generic)
            {
                var inner = prop.FindPropertyRelative("_object");
                return inner == null || inner.objectReferenceValue == null;
            }

            return prop.objectReferenceValue == null;
        }







        static bool AmplitudeReachableAsFallback(SerializedObject so, string selectedMode)
        {
            var chain = so.FindProperty("_speechFallbackChain");
            if (chain == null || !chain.isArray || chain.arraySize == 0)
                return selectedMode != "Disabled";

            int start = -1, amp = -1;
            bool ampEnabled = false;
            for (int i = 0; i < chain.arraySize; i++)
            {
                var entry = chain.GetArrayElementAtIndex(i);
                string mode = EnumName(entry.FindPropertyRelative("Mode"));
                if (mode == selectedMode && start < 0) start = i;
                if (mode == "AmplitudeDrive")
                {
                    amp = i;
                    var enabled = entry.FindPropertyRelative("Enabled");
                    ampEnabled = enabled != null && enabled.boolValue;
                }
            }
            return start >= 0 && amp >= start && ampEnabled;
        }

        static bool IsArrayEmpty(SerializedObject so, string propName)
        {
            var prop = so.FindProperty(propName);
            return prop == null || !prop.isArray || prop.arraySize == 0;
        }


        static bool AnyArrayElementBoneNull(SerializedObject so, string propName)
        {
            var prop = so.FindProperty(propName);
            if (prop == null || !prop.isArray) return false;
            for (int i = 0; i < prop.arraySize; i++)
            {
                var bone = prop.GetArrayElementAtIndex(i).FindPropertyRelative("Bone");
                if (bone == null || bone.objectReferenceValue == null) return true;
            }
            return false;
        }


        static void AppendNullBoneEntries(List<string> errors, SerializedObject so, string propName, string label,
            ref MessageType fixes)
        {
            var prop = so.FindProperty(propName);
            if (prop == null || !prop.isArray) return;
            for (int i = 0; i < prop.arraySize; i++)
            {
                var bone = prop.GetArrayElementAtIndex(i).FindPropertyRelative("Bone");
                if (bone == null || bone.objectReferenceValue == null)
                    Fixable(errors, label + " entry " + i + " has no bone assigned, so it is skipped at runtime. Assign a bone or remove the entry.",
                        MessageType.Error, ref fixes);
            }
        }





        static void AppendEmotionLibraryDiagnostics(FaceCueBrain brain, List<string> errors, List<string> warnings)
        {
            EmotionLibraryAsset asset = LibraryResolver.ResolveEmotionLibraryAsset(brain);
            int edits = asset != null ? EditorUtility.GetDirtyCount(asset) : 0;
            double now = EditorApplication.timeSinceStartup;
            if (!s_emotionFindingsKept
                || !ReferenceEquals(asset, s_emotionFindingsAsset) || edits != s_emotionFindingsEdits
                || s_emotionFindingsEpoch != LibraryAlignmentChecker.KeptResultEpoch
                || LibraryAlignmentChecker.BackstopDue(s_emotionFindingsAt, now))
            {
                EmotionLibrary library = EmotionLibrary.FromData(asset != null ? asset.data : EmotionLibraryData.CreateDefault());
                var diagnostics = library.Diagnostics;
                s_emotionFindings.Clear();
                for (int i = 0; i < diagnostics.Count; i++)
                    s_emotionFindings.Add(new KeyValuePair<bool, string>(diagnostics[i].IsError, "Emotion library: " + diagnostics[i].Message));
                s_emotionFindingsKept = true;
                s_emotionFindingsAsset = asset;
                s_emotionFindingsEdits = edits;
                s_emotionFindingsEpoch = LibraryAlignmentChecker.KeptResultEpoch;
                s_emotionFindingsAt = now;
            }

            for (int i = 0; i < s_emotionFindings.Count; i++)
                (s_emotionFindings[i].Key ? errors : warnings).Add(s_emotionFindings[i].Value);
        }





        static readonly List<KeyValuePair<bool, string>> s_emotionFindings = new List<KeyValuePair<bool, string>>();
        static bool s_emotionFindingsKept;
        static EmotionLibraryAsset s_emotionFindingsAsset;
        static int s_emotionFindingsEdits;
        static int s_emotionFindingsEpoch;
        static double s_emotionFindingsAt;


        internal static void ForgetEmotionLibraryFindings() => s_emotionFindingsKept = false;

        static void AppendLibraryDriftIssue(List<string> errors, List<string> warnings,
            LibraryConflictResult drift, string entryNoun)
        {
            if (drift.IsClean) return;

            string head = "Rig map drifts from active library: ";
            string orphPart = drift.HasOrphans
                ? drift.Orphans.Length + " orphan " + entryNoun
                    + (drift.Orphans.Length == 1 ? string.Empty : "s")
                : null;
            string newPart = drift.HasNewlyAvailable
                ? drift.NewlyAvailable.Length + " newly-available " + entryNoun
                    + (drift.NewlyAvailable.Length == 1 ? string.Empty : "s")
                : null;
            string body = orphPart != null && newPart != null
                ? orphPart + ", " + newPart
                : (orphPart ?? newPart);
            AppendStrictAware(errors, warnings,
                head + body + ". Open Face Rig Designer to resolve.");
        }




        static void AppendStrictAware(List<string> errors, List<string> warnings, string message)
        {
            if (FaceCueLibraryStrictMode.Enabled)
                errors.Add(message);
            else
                warnings.Add(message);
        }
    }
}
#endif
