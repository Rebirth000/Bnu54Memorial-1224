// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




#if UNITY_EDITOR
using UnityEditor;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{
    internal partial class EyesDriverEditor
    {
        sealed class BlinkRowGroup
        {
            public string Title;
            public string FoldKey;
            public string[] Labels;
            public SerializedProperty[] Props;
        }

        SerializedProperty _blinkShapePhraseBlinks;
        SerializedProperty _blinkShapeSoftClosure;
        SerializedProperty _blinkShapeHardClosure;
        SerializedProperty _blinkShapeTypicalBlink;
        SerializedProperty _blinkShapeTypicalBlinkAtFull;
        SerializedProperty _blinkShapeSmallestBlink;
        SerializedProperty _blinkShapeHardChance;
        SerializedProperty _blinkShapeSurroundingStrength;
        SerializedProperty _blinkShapeCheekStrength;

        BlinkRowGroup _blinkClosing;
        BlinkRowGroup _blinkOpening;
        BlinkRowGroup _blinkDepthBalance;
        BlinkRowGroup _blinkTimingVariation;
        BlinkRowGroup _blinkHardTuning;
        BlinkRowGroup _blinkHold;
        BlinkRowGroup _blinkDoubles;
        BlinkRowGroup _blinkSurroundingTiming;
        BlinkRowGroup _blinkCheekTiming;
        BlinkRowGroup _blinkPhraseSchedule;
        BlinkRowGroup[] _blinkPhraseProfiles;


        static readonly string[,] BlinkClosingRows =
        {
            { "CloseMs", "Time (ms)" },
            { "ClosePeak", "Peak (%)" },
            { "CloseMainEnd", "Fast Part (%)" },
            { "CloseSlowEnd", "Slow Finish (%)" },
        };

        static readonly string[,] BlinkOpeningRows =
        {
            { "OpenMs", "Time (ms)" },
            { "OpenPeak", "Peak (%)" },
            { "OpenMainEnd", "Fast Part (%)" },
            { "OpenSlowEnd", "Slow Finish (%)" },
        };

        static readonly string[,] BlinkDepthBalanceRows =
        {
            { "DepthSpread", "Variation (%)" },
            { "DeeperAfterShallow", "After Shallow (%)" },
            { "ShallowerAfterDeep", "After Deep (%)" },
            { "DepthMemorySec", "Memory (s)" },
        };

        static readonly string[,] BlinkTimingVariationRows =
        {
            { "VariationAmount", "Overall (×)" },
            { "CloseTimeSpread", "Closing Time (%)" },
            { "OpenTimeSpread", "Opening Time (%)" },
            { "ClosePeakSpread", "Closing Peak (%)" },
            { "OpenPeakSpread", "Opening Peak (%)" },
            { "SlowEndSpread", "Slow Finish (%)" },
            { "BurstTimingSpread", "Tightening Timing" },
            { "BurstStrengthSpread", "Tightening Strength (%)" },
            { "CloseBlinkSpread", "After A Blink (×)" },
            { "CloseBlinkFadeSec", "Fades Over (s)" },
        };

        static readonly string[,] BlinkHardTuningRows =
        {
            { "PressFrom", "From (%)" },
            { "PressLean", "Lean" },
            { "PressHold", "Hold (×)" },
        };

        static readonly string[,] BlinkHoldRows =
        {
            { "HoldShortestMs", "Shortest (ms)" },
            { "HoldLongestMs", "Longest (ms)" },
            { "HoldLean", "Lean" },
            { "HoldFrom", "From (%)" },
        };

        static readonly string[,] BlinkDoubleRows =
        {
            { "ClusterGapShortestMs", "Shortest Gap (ms)" },
            { "ClusterGapLongestMs", "Longest Gap (ms)" },
            { "ClusterGapLean", "Gap Lean" },
            { "ComingHold", "Hold Before (×)" },
            { "ComingClose", "Closing Before (×)" },
            { "CloseBlinkTime", "Time After (×)" },
        };

        static readonly string[,] BlinkSurroundingTimingRows =
        {
            { "BurstRiseFrom", "Rise From" },
            { "BurstRiseTo", "Rise To" },
            { "BurstFallFrom", "Fall From" },
            { "BurstFallTo", "Fall To" },
            { "HoldMove", "Through The Hold (%)" },
        };

        static readonly string[,] BlinkCheekTimingRows =
        {
            { "CheekEnabled", "Cheek" },
            { "CheekJoin", "Joins From" },
            { "CheekRiseFrom", "Rise From" },
            { "CheekRiseTo", "Rise To" },
            { "CheekFallFrom", "Fall From" },
            { "CheekFallTo", "Fall To" },
        };

        static readonly string[,] BlinkPhraseScheduleRows =
        {
            { "LineRateShare", "Baked Line Share (%)" },
            { "QuietAfterBlinkMs", "Quiet After (ms)" },
            { "EveryPauseCounts", "Every Pause Counts" },
            { "ShortestPauseMs", "Shortest Pause (ms)" },
        };

        static readonly string[,] BlinkProfileRows =
        {
            { "Chance", "Chance (%)" },
            { "TimingMs", "Timing (ms)" },
            { "TimingSpreadMs", "Variation (ms)" },
            { "DepthShift", "Depth Shift (%)" },
            { "DoubleChance", "Double (%)" },
            { "TripleChance", "Triple (%)" },
        };

        void BindBlinkShapeRows()
        {
            SerializedProperty root = serializedObject.FindProperty("_blinkShape");
            _blinkShapePhraseBlinks = root.FindPropertyRelative("PhraseBlinks");
            _blinkShapeSoftClosure = root.FindPropertyRelative("SoftClosure");
            _blinkShapeHardClosure = root.FindPropertyRelative("HardClosure");
            _blinkShapeTypicalBlink = root.FindPropertyRelative("TypicalBlink");
            _blinkShapeTypicalBlinkAtFull = root.FindPropertyRelative("TypicalBlinkAtFull");
            _blinkShapeSmallestBlink = root.FindPropertyRelative("SmallestBlink");
            _blinkShapeHardChance = root.FindPropertyRelative("PressChance");
            _blinkShapeSurroundingStrength = root.FindPropertyRelative("BurstStrength");
            _blinkShapeCheekStrength = root.FindPropertyRelative("CheekStrength");

            _blinkClosing = BlinkGroup(root, "Closing", BlinkClosingRows);
            _blinkOpening = BlinkGroup(root, "Opening", BlinkOpeningRows);
            _blinkDepthBalance = BlinkGroup(root, "Depth Balance", BlinkDepthBalanceRows);
            _blinkTimingVariation = BlinkGroup(root, "Timing Variation", BlinkTimingVariationRows);
            _blinkHardTuning = BlinkGroup(root, "Hard Blink Tuning", BlinkHardTuningRows);
            _blinkHold = BlinkGroup(root, "Hold", BlinkHoldRows);
            _blinkDoubles = BlinkGroup(root, "Double Blinks", BlinkDoubleRows);
            _blinkSurroundingTiming = BlinkGroup(root, "Lid Tightening Timing", BlinkSurroundingTimingRows);
            _blinkCheekTiming = BlinkGroup(root, "Cheek Timing", BlinkCheekTimingRows);
            _blinkPhraseSchedule = BlinkGroup(root, "Phrase Schedule", BlinkPhraseScheduleRows);
            _blinkPhraseProfiles = new[]
            {
                BlinkGroup(root.FindPropertyRelative("Schedule"), "Own Rhythm", BlinkProfileRows),
                BlinkGroup(root.FindPropertyRelative("LineStart"), "Line Start", BlinkProfileRows),
                BlinkGroup(root.FindPropertyRelative("PhraseStart"), "Phrase Start", BlinkProfileRows),
                BlinkGroup(root.FindPropertyRelative("Pause"), "Pause", BlinkProfileRows),
                BlinkGroup(root.FindPropertyRelative("PhraseEnd"), "Phrase End", BlinkProfileRows),
                BlinkGroup(root.FindPropertyRelative("LineEnd"), "Line End", BlinkProfileRows),
            };
        }

        static BlinkRowGroup BlinkGroup(SerializedProperty root, string title, string[,] rows)
        {
            int count = rows.GetLength(0);
            var group = new BlinkRowGroup
            {
                Title = title,
                FoldKey = "BlinkShape." + title,
                Labels = new string[count],
                Props = new SerializedProperty[count],
            };
            for (int i = 0; i < count; i++)
            {
                group.Props[i] = root.FindPropertyRelative(rows[i, 0]);
                group.Labels[i] = rows[i, 1];
            }
            return group;
        }

        void DrawBlinkFold(BlinkRowGroup group)
        {
            DrawBiomechanicalFoldGroup(group.FoldKey, group.Title, () =>
            {
                for (int i = 0; i < group.Props.Length; i++)
                    FaceCueEditorDrawers.Field(group.Props[i], group.Labels[i], FieldTier.DevOnly);
            }, FieldTier.DevOnly);
        }

        void DrawBlinkSection(string foldKey, string title, System.Action body, FieldTier gate)
        {
            bool expanded = GetFold(foldKey, false);
            FaceCueEditorDrawers.Section(title, ref expanded, body, nested: true, gateOn: gate);
            SetFold(foldKey, expanded);
        }

        void DrawBlinkMotion()
        {
            DrawBlinkSection("BlinkMotion", "Motion", () =>
            {
                DrawBlinkFold(_blinkClosing);
                DrawBlinkFold(_blinkOpening);
                DrawBlinkFold(_blinkHold);
            }, FieldTier.DevOnly);
        }

        void DrawBlinkDepthRows()
        {
            FaceCueEditorDrawers.Field(_blinkShapeTypicalBlink, "Typical Blink (%)", FieldTier.Advanced);
            FaceCueEditorDrawers.Field(_blinkShapeSmallestBlink, "Smallest Blink (%)", FieldTier.Expert);
        }

        void DrawBlinkVariationFolds()
        {
            DrawBlinkFold(_blinkDepthBalance);
            DrawBlinkFold(_blinkTimingVariation);
            DrawBlinkFold(_blinkDoubles);
        }

        [BinnacleHachure(nameof(kLeptonAustringerCallisto))] private const string s_muonPicot = "The shipped binaries are not to be decompiled or studied for their source."; [System.Diagnostics.Conditional("FUSEE_ARABESQUE_MOYOGI")] private sealed class BinnacleHachure : System.Attribute { public BinnacleHachure(string text) { _ = text; } }
        void DrawBlinkClosure()
        {
            DrawBlinkSection("BlinkClosure", "Lid Closure", () =>
            {
                DrawRecipeIntensityRow(_blinkShapeSoftClosure, "Soft Closure Strength", FieldTier.Advanced, EyesLibrary.RecipeBlink);
                DrawRecipeIntensityRow(_blinkShapeHardClosure, "Hard Closure Strength", FieldTier.Advanced, EyesLibrary.RecipeBlink);
                if (_blinkShapeHardClosure.floatValue < _blinkShapeSoftClosure.floatValue)
                    _blinkShapeHardClosure.floatValue = _blinkShapeSoftClosure.floatValue;
                FaceCueEditorDrawers.Field(_blinkShapeHardChance, "Hard Blink Chance (%)", FieldTier.Advanced);
                DrawBlinkFold(_blinkHardTuning);
            }, FieldTier.Advanced);
        }

        void DrawBlinkSurrounding()
        {
            DrawBlinkSection("BlinkSurrounding", "Lid Tightening & Cheek", () =>
            {
                DrawRecipeIntensityRow(_blinkShapeSurroundingStrength, "Lid Tightening Strength", FieldTier.Advanced, EyesLibrary.RecipeBlink);
                DrawRecipeIntensityRow(_blinkShapeCheekStrength, "Cheek Strength", FieldTier.Advanced, EyesLibrary.RecipeBlink);
                DrawBlinkFold(_blinkSurroundingTiming);
                DrawBlinkFold(_blinkCheekTiming);
            }, FieldTier.Advanced);
        }

        static readonly string[] s_BlinkMomentTips =
        {
            "The blinks between the moments below, on the character's own pace.",
            "A blink as a line begins.",
            "A blink as a new phrase begins.",
            "A blink in a pause inside a line.",
            "A blink as a phrase ends.",
            "A blink as a line ends.",
        };

        string[] _blinkMomentTitles;

        [BinnacleHachure(nameof(s_muonPicot))] private const string kLeptonAustringerCallisto = "(c) 2026 Christos Nasioutzikis.";
        void DrawPhraseBlinkRows()
        {
            FaceCueEditorDrawers.Field(_blinkShapePhraseBlinks, "Phrase Blinks", FieldTier.Expert);

            const string foldName = "BlinkPhraseTuning";
            bool expanded = GetFold(foldName, false);
            FaceCueEditorDrawers.Title("Phrase Blink Tuning", null, () =>
            {
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    for (int i = 0; i < _blinkPhraseSchedule.Props.Length; i++)
                        FaceCueEditorDrawers.Field(_blinkPhraseSchedule.Props[i], _blinkPhraseSchedule.Labels[i], FieldTier.DevOnly);
                });

                if (_blinkMomentTitles == null)
                {
                    _blinkMomentTitles = new string[_blinkPhraseProfiles.Length];
                    for (int i = 0; i < _blinkPhraseProfiles.Length; i++) _blinkMomentTitles[i] = _blinkPhraseProfiles[i].Title;
                }
                int tab = GetTab(foldName, 0);
                int picked = FaceCueEditorDrawers.TabbedBox(_blinkMomentTitles, tab, DrawBlinkMoment, tooltips: s_BlinkMomentTips);
                if (picked != tab) SetTab(foldName, picked);
            },
            ref expanded, withLine: false, nested: true, gateOn: FieldTier.DevOnly);
            SetFold(foldName, expanded);
        }

        void DrawBlinkMoment(int moment)
        {
            BlinkRowGroup group = _blinkPhraseProfiles[moment];
            for (int i = 0; i < group.Props.Length; i++)
                FaceCueEditorDrawers.Field(group.Props[i], group.Labels[i], FieldTier.DevOnly);
        }
    }
}
#endif
