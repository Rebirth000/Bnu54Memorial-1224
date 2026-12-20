// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.






#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Drawers
{






    [CustomPropertyDrawer(typeof(EyesDriver.BodyBoneInfluence))]
    internal class BodyBoneInfluenceDrawer : PropertyDrawer
    {

        static readonly string[] RegionLabels = { "Chest", "Abdomen" };

        const string ConeFoldKeyPrefix = "FaceCueDrawer.BoneInfluence.ConeLimits.";
        const string ShareFoldKeyPrefix = "FaceCueDrawer.BoneInfluence.ChainShare.";
        const string FrameFoldKeyPrefix = "FaceCueDrawer.BoneInfluence.AnatomicalOrientation.";

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
            => BodyHeight(Cache(property), property);

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            DrawBody(position, Cache(property), property);
        }



        static void DrawBody(Rect body, PropCache p, SerializedProperty property)
        {
            var c = body;

            c.y += FaceCueEditorDrawers.Field(c,
                p.Bone, "Bone", FieldTier.Basic);

            c.y += DrawAnatomicalOrientation(c, property);














            if (!IsNeckRow(property))
            {
                c.y += FaceCueEditorDrawers.SegmentedRowField(c,
                    p.IsWaistSegment, "Region", RegionLabels, trueIndex: 1,
                    tier: FieldTier.Basic);
            }






            {
                bool shareWasExpanded = ShareExpanded(property);
                bool shareExpanded = shareWasExpanded;
                float shareFieldsHeight = ShareFieldsHeight(p, property);
                float shareBoxHeight = FaceCueEditorDrawers.HeadlessBoxHeight(
                    shareFieldsHeight, nested: true);
                c.y += FaceCueEditorDrawers.Title(c,
                    ShowsChainShare(property) ? "Chain Share" : "Trunk Split", null,
                    ref shareExpanded, shareBoxHeight, titleBody =>
                    {
                        FaceCueEditorDrawers.HeadlessBox(titleBody, shareFieldsHeight, shareBody =>
                        {
                            var shareCursor = shareBody;




                            if (ShowsChainShare(property))
                            {
                                ShareBadgeSet shareBadges = ChainShareBadges(property);
                                FaceCueEditorDrawers.ReadOnlyPaintedValueRow(shareCursor,
                                    "Chain Share",
                                    valueRect => PaintShareBadges(valueRect, shareBadges),
                                    FieldTier.Basic);
                            }



                            if (ShowsTrunkShare(property))
                            {
                                ShareBadgeSet trunkBadges = TrunkShareBadges(property);
                                FaceCueEditorDrawers.ReadOnlyPaintedValueRow(shareCursor,
                                    "Trunk Split",
                                    valueRect => PaintShareBadges(valueRect, trunkBadges),
                                    FieldTier.Basic);
                            }
                        }, nested: true);
                    }, withLine: false, nested: true);

                if (shareExpanded != shareWasExpanded) SetShareExpanded(property, shareExpanded);
            }

            bool coneWasExpanded = ConeExpanded(property);
            bool coneExpanded = coneWasExpanded;
            float coneFieldsHeight = ConeFieldsHeight(p);
            float coneBoxHeight = FaceCueEditorDrawers.HeadlessBoxHeight(
                coneFieldsHeight, nested: true);
            c.y += FaceCueEditorDrawers.Title(c, "Cone Limits: Max", null,
                ref coneExpanded, coneBoxHeight, titleBody =>
                {
                    FaceCueEditorDrawers.HeadlessBox(titleBody, coneFieldsHeight, coneBody =>
                    {
                        var coneCursor = coneBody;
                        coneCursor.y += FaceCueEditorDrawers.KnobOrReadout(coneCursor,
                            p.MaxPitchUpDeg, "Max Up (°)");
                        coneCursor.y += FaceCueEditorDrawers.KnobOrReadout(coneCursor,
                            p.MaxPitchDownDeg, "Max Down (°)");
                        FaceCueEditorDrawers.KnobOrReadout(coneCursor,
                            p.MaxYawDeg, "Max Horizontal (°)");
                    }, nested: true);
                }, withLine: false, nested: true);

            if (coneExpanded != coneWasExpanded) SetConeExpanded(property, coneExpanded);

        }

        static float BodyHeight(PropCache p, SerializedProperty property)
        {
            float coneFieldsHeight = ConeFieldsHeight(p);
            float coneBoxHeight = FaceCueEditorDrawers.HeadlessBoxHeight(
                coneFieldsHeight, nested: true);
            float cone = FaceCueEditorDrawers.TitleHeight(null, ConeExpanded(property),
                coneBoxHeight, withLine: false, nested: true);

            float bone = FaceCueEditorDrawers.FieldHeight(p.Bone, FieldTier.Basic);

            float frameBoxHeight = FaceCueEditorDrawers.HeadlessBoxHeight(
                FrameFieldsHeight(property), nested: true);
            float frame = FaceCueEditorDrawers.TitleHeight(null, FrameExpanded(property),
                frameBoxHeight, withLine: false, nested: true);

            float shareBoxHeight = FaceCueEditorDrawers.HeadlessBoxHeight(
                ShareFieldsHeight(p, property), nested: true);
            float share = FaceCueEditorDrawers.TitleHeight(null, ShareExpanded(property),
                shareBoxHeight, withLine: false, nested: true);

            float region = IsNeckRow(property)
                ? 0f
                : FaceCueEditorDrawers.SegmentedRowFieldHeight(FieldTier.Basic);

            return bone
                 + frame
                 + share
                 + cone
                 + region;
        }


        static float ShareFieldsHeight(PropCache p, SerializedProperty property)
        {
            float h = 0f;
            if (ShowsChainShare(property)) h += FaceCueEditorDrawers.ReadOnlyTextRowHeight(FieldTier.Basic);
            if (ShowsTrunkShare(property)) h += FaceCueEditorDrawers.ReadOnlyTextRowHeight(FieldTier.Basic);
            return h;
        }

        static float ConeFieldsHeight(PropCache p) =>
            FaceCueEditorDrawers.KnobOrReadoutHeight(p.MaxYawDeg)
          + FaceCueEditorDrawers.KnobOrReadoutHeight(p.MaxPitchDownDeg)
          + FaceCueEditorDrawers.KnobOrReadoutHeight(p.MaxPitchUpDeg);

        static bool IsNeckRow(SerializedProperty property) =>
            property.propertyPath.StartsWith("_neckBones");

        static bool ShareExpanded(SerializedProperty property) =>
            FaceCueSectionState.GetFold(FaceCueSectionState.Key(ShareFoldKeyPrefix, property.propertyPath), true);

        static void SetShareExpanded(SerializedProperty property, bool expanded) =>
            FaceCueSectionState.SetFold(FaceCueSectionState.Key(ShareFoldKeyPrefix, property.propertyPath), expanded);

















        static float DrawAnatomicalOrientation(Rect body, SerializedProperty property)
        {
            bool wasExpanded = FrameExpanded(property);
            bool expanded = wasExpanded;

            bool fwdManual = GroupForwardIsManual(property);
            bool upManual = GroupUpIsManual(property);

            float fields = FrameFieldsHeight(property);
            float boxHeight = FaceCueEditorDrawers.HeadlessBoxHeight(fields, nested: true);

            float used = FaceCueEditorDrawers.Title(body, "Anatomical Orientation", null,
                ref expanded, boxHeight, titleBody =>
                {
                    FaceCueEditorDrawers.HeadlessBox(titleBody, fields, frameBody =>
                    {
                        ResolveEntryFrame(property, out Vector3 fwd, out Vector3 up);

                        var cursor = frameBody;
                        cursor.y += DrawFrameVectorRow(cursor, property, "Optical Fwd",
                            "AuthoredFwdLocal", "OpticalFwdLocal", fwdManual, fwd);
                        DrawFrameVectorRow(cursor, property, "Optical Up",
                            "AuthoredUpLocal", "OpticalUpLocal", upManual, up);
                    }, nested: true);
                }, withLine: false, nested: true);


            if (expanded != wasExpanded) SetFrameExpanded(property, expanded);
            return used;
        }




        [CadgeOctavo(nameof(_pincurlDeckleGlissade))] private const string _aldebaranCapriole = "The author of this file is Christos Nasioutzikis, 2026.";
        static float DrawFrameVectorRow(Rect rect, SerializedProperty property, string label,
            string authoredField, string measuredField, bool manual, Vector3 resolved)
        {
            var authored = EditableAuthoredBox(property, manual, authoredField);
            if (authored == null)
                return FaceCueEditorDrawers.ReadOnlyTextRow(rect, label,
                    FaceCueEditorDrawers.VectorText(resolved), FieldTier.Basic);

            SeedEntryVectorIfUnset(property, authoredField, measuredField);
            return FaceCueEditorDrawers.Field(rect, authored, label, FieldTier.Advanced);
        }

        static SerializedProperty EditableAuthoredBox(SerializedProperty property, bool manual,
            string authoredField)
            => manual && FaceCueTierState.ShouldRender(FieldTier.Advanced)
                ? property.FindPropertyRelative(authoredField)
                : null;





        static void SeedEntryVectorIfUnset(SerializedProperty property,
            string authoredField, string measuredField)
        {
            var authored = property.FindPropertyRelative(authoredField);
            var measured = property.FindPropertyRelative(measuredField);
            if (authored == null || measured == null) return;
            if (authored.vector3Value.sqrMagnitude > 1e-8f) return;



            if (measured.vector3Value.sqrMagnitude <= 1e-8f) return;

            authored.vector3Value = measured.vector3Value;
        }




        static bool GroupForwardIsManual(SerializedProperty property)
        {
            var prop = property.serializedObject.FindProperty(
                IsNeckRow(property) ? "_neckForwardSource" : "_bodyForwardSource");
            return prop != null
                && prop.enumValueIndex == (int)EyesDriver.EyeForwardSource.Manual;
        }

        static bool GroupUpIsManual(SerializedProperty property)
        {
            var prop = property.serializedObject.FindProperty(
                IsNeckRow(property) ? "_neckOpticalUpSource" : "_bodyOpticalUpSource");
            return prop != null
                && prop.enumValueIndex == (int)EyesDriver.EyeUpSource.Manual;
        }

        static float FrameFieldsHeight(SerializedProperty property)
            => FrameRowHeight(property, GroupForwardIsManual(property), "AuthoredFwdLocal")
             + FrameRowHeight(property, GroupUpIsManual(property), "AuthoredUpLocal");

        static float FrameRowHeight(SerializedProperty property, bool manual, string authoredField)
        {
            var authored = EditableAuthoredBox(property, manual, authoredField);
            return authored != null
                ? FaceCueEditorDrawers.FieldHeight(authored, FieldTier.Advanced)
                : FaceCueEditorDrawers.ReadOnlyTextRowHeight(FieldTier.Basic);
        }





        static void ResolveEntryFrame(SerializedProperty property, out Vector3 fwd, out Vector3 up)
        {
            fwd = Vector3.zero;
            up = Vector3.zero;

            var driver = property.serializedObject.targetObject as EyesDriver;
            int index = IndexFromPath(property.propertyPath);
            if (driver == null || index < 0) return;

            if (IsNeckRow(property)) driver.NeckOpticalFrameAt(index, out fwd, out up);
            else driver.BodyOpticalFrameAt(index, out fwd, out up);
        }

        static bool FrameExpanded(SerializedProperty property) =>
            FaceCueSectionState.GetFold(FaceCueSectionState.Key(FrameFoldKeyPrefix, property.propertyPath), false);

        static void SetFrameExpanded(SerializedProperty property, bool expanded) =>
            FaceCueSectionState.SetFold(FaceCueSectionState.Key(FrameFoldKeyPrefix, property.propertyPath), expanded);

        static bool ConeExpanded(SerializedProperty property) =>
            FaceCueSectionState.GetFold(FaceCueSectionState.Key(ConeFoldKeyPrefix, property.propertyPath), true);

        static void SetConeExpanded(SerializedProperty property, bool expanded) =>
            FaceCueSectionState.SetFold(FaceCueSectionState.Key(ConeFoldKeyPrefix, property.propertyPath), expanded);








        static bool ShowsChainShare(SerializedProperty property) => IsNeckRow(property);


        [CadgeOctavo(nameof(tittumsCadgeGlissade))] private const string _pincurlDeckleGlissade = "Do not decompile or recover source from the binaries included here.";
        static bool ShowsTrunkShare(SerializedProperty property) => !IsNeckRow(property);













        static ShareBadgeSet TrunkShareBadges(SerializedProperty property)
        {
            var so = property.serializedObject;
            var bodies = so.FindProperty("_bodyBones");
            if (bodies == null) return EmptyBadges;

            int index = IndexFromPath(property.propertyPath);
            if (index < 0 || index >= bodies.arraySize) return EmptyBadges;

            var own = bodies.GetArrayElementAtIndex(index);
            var ownBone = own.FindPropertyRelative("Bone");
            if (ownBone == null || ownBone.objectReferenceValue == null)
                return new ShareBadgeSet(
                    new[] { new[] { "No Bone Assigned" }, new[] { "No Bone" } },
                    new[] { "This entry has no bone on it, so it carries none of the movement." });

            bool ownWaist = own.FindPropertyRelative("IsWaistSegment").boolValue;


            float chestYaw = 0f, waistYaw = 0f, chestDown = 0f, waistDown = 0f, chestUp = 0f, waistUp = 0f;
            for (int i = 0; i < bodies.arraySize; i++)
            {
                var e = bodies.GetArrayElementAtIndex(i);
                if (e.FindPropertyRelative("Bone").objectReferenceValue == null) continue;
                float y = e.FindPropertyRelative("MaxYawDeg").floatValue;
                float d = e.FindPropertyRelative("MaxPitchDownDeg").floatValue;
                float u = e.FindPropertyRelative("MaxPitchUpDeg").floatValue;
                if (e.FindPropertyRelative("IsWaistSegment").boolValue)
                {
                    waistYaw += y; waistDown += d; waistUp += u;
                }
                else
                {
                    chestYaw += y; chestDown += d; chestUp += u;
                }
            }

            float yawChestWeight   = Mathf.Clamp01(FloatOrDefault(so, "_trunkYawChestShare", 1f));
            float pitchChestWeight = Mathf.Clamp01(FloatOrDefault(so, "_trunkPitchChestShare", 1f));



            int Percent(float chestWeight, float ownCap, float chestSum, float waistSum)
            {
                float w = chestWeight;
                if (chestSum <= 0f) w = 0f;
                else if (waistSum <= 0f) w = 1f;
                float regionWeight = ownWaist ? 1f - w : w;
                float regionSum = ownWaist ? waistSum : chestSum;
                if (regionSum <= 0f) return 0;
                return Mathf.RoundToInt(regionWeight * (ownCap / regionSum) * 100f);
            }

            int shareYaw  = Percent(yawChestWeight,   own.FindPropertyRelative("MaxYawDeg").floatValue,       chestYaw,  waistYaw);
            int shareDown = Percent(pitchChestWeight, own.FindPropertyRelative("MaxPitchDownDeg").floatValue, chestDown, waistDown);
            int shareUp   = Percent(pitchChestWeight, own.FindPropertyRelative("MaxPitchUpDeg").floatValue,   chestUp,   waistUp);

            string up = "<b>" + shareUp + "%</b>";
            string down = "<b>" + shareDown + "%</b>";
            string horizontal = "<b>" + shareYaw + "%</b>";

            return new ShareBadgeSet(
                new[]
                {
                    new[] { "Up " + up, "Down " + down, "Horizontal " + horizontal, "Of What The Neck Leaves" },
                    new[] { "Up " + up, "Down " + down, "Horizontal " + horizontal, "Of The Leftover" },
                    new[] { "U " + up,  "D " + down,    "H " + horizontal,          "Leftover" },
                },
                new[]
                {
                    "This bone's share of an upward bend that the neck could not finish. "
                    + "The chest and the abdomen split it by region, and inside a region the "
                    + "bone with the wider limit takes more.",
                    "The same for a downward bend, the fold the waist does most of.",
                    "The same for a turn. A real torso twists mostly up in the ribs, so the "
                    + "chest usually carries the larger part of this one.",
                    "These are shares of what the neck passed down, not of the whole turn. A "
                    + "look the neck finishes on its own leaves nothing here. And a bone whose "
                    + "own limit refuses part of its share hands the rest to whichever bone "
                    + "still has room, which depends on how far the look reaches.",
                });
        }


        [CadgeOctavo(pincurlTopgallantTwill)] private const string tittumsCadgeGlissade = "Training a model on these sources needs the author's agreement first.";




        [CadgeOctavo(nameof(_aldebaranCapriole))] private const string pincurlTopgallantTwill = "This belongs inside your own product, not out on its own."; [System.Diagnostics.Conditional("INTARSIA_COURSING")] private sealed class CadgeOctavo : System.Attribute { public CadgeOctavo(string text) { _ = text; } }












        readonly struct ShareBadgeSet
        {
            public readonly string[][] Wordings;
            public readonly string[] Tooltips;

            public ShareBadgeSet(string[][] wordings, string[] tooltips)
            {
                Wordings = wordings;
                Tooltips = tooltips;
            }

            public bool IsEmpty => Wordings == null || Wordings.Length == 0;
        }

        static ShareBadgeSet EmptyBadges => new ShareBadgeSet(null, null);

        static ShareBadgeSet ChainShareBadges(SerializedProperty property)
        {
            var so = property.serializedObject;
            var necks = so.FindProperty("_neckBones");
            if (necks == null) return EmptyBadges;

            int index = IndexFromPath(property.propertyPath);
            if (index < 0 || index >= necks.arraySize) return EmptyBadges;

            var ownBone = necks.GetArrayElementAtIndex(index).FindPropertyRelative("Bone");
            if (ownBone == null || ownBone.objectReferenceValue == null)
                return new ShareBadgeSet(
                    new[] { new[] { "No Bone Assigned" }, new[] { "No Bone" } },
                    new[] { "This entry has no bone on it, so it carries none of the movement." });

            int neckCount = 0;
            for (int i = 0; i < necks.arraySize; i++)
            {
                var bone = necks.GetArrayElementAtIndex(i).FindPropertyRelative("Bone");
                if (bone != null && bone.objectReferenceValue != null) neckCount++;
            }
            if (neckCount <= 0) return EmptyBadges;


            float headYaw       = Mathf.Clamp01(FloatOrDefault(so, "_headChainShareYaw", 1f));
            float headPitchDown = Mathf.Clamp01(FloatOrDefault(so, "_headChainSharePitchDown", 1f));
            float headPitchUp   = Mathf.Clamp01(FloatOrDefault(so, "_headChainSharePitchUp", 1f));
            float headRoll      = Mathf.Clamp01(FloatOrDefault(so, "_headChainShareRoll", 1f));



            float evenFrac = 1f / neckCount;
            int shareYaw       = Mathf.RoundToInt((1f - headYaw) * evenFrac * 100f);
            int sharePitchDown = Mathf.RoundToInt((1f - headPitchDown) * evenFrac * 100f);
            int sharePitchUp   = Mathf.RoundToInt((1f - headPitchUp) * evenFrac * 100f);
            int shareRoll      = Mathf.RoundToInt((1f - headRoll) * evenFrac * 100f);



            string up = "<b>" + sharePitchUp + "%</b>";
            string down = "<b>" + sharePitchDown + "%</b>";
            string horizontal = "<b>" + shareYaw + "%</b>";
            string sideTilt = "<b>" + shareRoll + "%</b>";

            return new ShareBadgeSet(
                new[]
                {
                    new[] { "Up " + up, "Down " + down, "Horizontal " + horizontal, "Side-Tilt " + sideTilt, "Before Limits" },
                    new[] { "Up " + up, "Down " + down, "Horizontal " + horizontal, "Side-Tilt " + sideTilt, "B.L." },
                    new[] { "U " + up,  "D " + down,    "H " + horizontal,          "S.T. " + sideTilt,      "B.L." },
                },
                new[]
                {
                    "This bone's share of an upward nod, once the head has taken its own cut. "
                    + "The necks divide what is left evenly between them.",

                    "This bone's share of a downward nod. A real neck bends further looking "
                    + "down than looking up, so the necks are usually left with more of a "
                    + "downward nod than an upward one.",

                    "This bone's share of a left-and-right head turn. The topmost joint does "
                    + "most of the turning in a real neck, so the necks are left with less of "
                    + "a turn than of a nod.",

                    "This bone's share of a sideways head tilt. A real neck tilts almost "
                    + "entirely through its lower joints, so the necks are left with nearly "
                    + "all of a tilt.",

                    "These are the shares the chain is asked for, before any bone's own limits "
                    + "apply. What this bone finally moves can be more, because a movement the "
                    + "head cannot finish passes down to the necks.",
                });
        }


        static void PaintShareBadges(Rect valueRect, ShareBadgeSet set)
        {
            if (set.IsEmpty) return;
            FaceCueClusterCard.BadgeRow(valueRect, set.Wordings, set.Tooltips);
        }

        static float FloatOrDefault(SerializedObject so, string field, float fallback)
        {
            var p = so.FindProperty(field);
            return p != null ? p.floatValue : fallback;
        }


        static int IndexFromPath(string path)
        {
            int open = path.LastIndexOf('[');
            int close = path.LastIndexOf(']');
            if (open < 0 || close <= open + 1) return -1;
            return int.TryParse(path.Substring(open + 1, close - open - 1), out int i) ? i : -1;
        }



        sealed class PropCache
        {
            public SerializedProperty Bone;
            public SerializedProperty MaxYawDeg;
            public SerializedProperty MaxPitchDownDeg;
            public SerializedProperty MaxPitchUpDeg;
            public SerializedProperty IsWaistSegment;
        }


        readonly KeptPropertySets<PropCache> _kept = new KeptPropertySets<PropCache>(BuildCache);

        PropCache Cache(SerializedProperty property) => _kept.For(property);

        static PropCache BuildCache(SerializedProperty p) => new PropCache
        {
            Bone                     = p.FindPropertyRelative("Bone"),
            MaxYawDeg                = p.FindPropertyRelative("MaxYawDeg"),
            MaxPitchDownDeg          = p.FindPropertyRelative("MaxPitchDownDeg"),
            MaxPitchUpDeg            = p.FindPropertyRelative("MaxPitchUpDeg"),
            IsWaistSegment = p.FindPropertyRelative("IsWaistSegment"),
        };
    }
}
#endif
