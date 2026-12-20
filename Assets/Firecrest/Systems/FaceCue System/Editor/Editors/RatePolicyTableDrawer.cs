// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.














using UnityEditor;
using UnityEditorInternal;
using UnityEngine;
using Firecrest.Systems.FaceCue.Editor;

namespace Firecrest.Systems.FaceCue
{



    internal sealed class RatePolicyTableDrawer
    {

        const float BoundWidth = 40f;
        const float RulerPad = 4f;
        const float UnitWidth = 14f;
        const float CellGap = 8f;
        const float RowGap = 3f;
        const float TickLength = 8f;
        const float RateWidth = 40f;
        const float LabelMargin = 5f;
        const float LineThickness = 1f;
        const float AxisGap = 7f;
        const float TickHeight = 3f;


        static readonly GUIContent SpeechActiveHeader = new GUIContent("Speech Active",
            "Producing speech right now: a clip playing, live audio above the talking threshold, a " +
            "live viseme feed, or a script holding the speaking override. The same Talking the Speech " +
            "Mode Detection settings decide. Overrules Gaze Tracking.");
        static readonly GUIContent GazeTrackingHeader = new GUIContent("Gaze Tracking",
            "Following a look target that is moving, or that just appeared. A target standing still " +
            "counts as Idling once the tracking window has passed.");
        static readonly GUIContent IdlingHeader = new GUIContent("Idling",
            "Neither producing speech nor following a moving look target. Listening, idle head " +
            "sway, blinks, breathing and a lingering expression all live here, and so does a look " +
            "target that is standing still.");
        const string RateTip = "Writes per second for the fixed rate.";
        const string MinimumTip =
            "The slowest the face may write in this cell, in writes per second, whatever the screen " +
            "does. A driver's floor raises it when the floor is higher.";
        const string BeyondTip = "The last band reaches as far as the scene does.";

        static readonly string[] CellNames = { "SpeechActive", "GazeTracking", "Idling" };
        static readonly GUIContent[] CellHeaders = { SpeechActiveHeader, GazeTrackingHeader, IdlingHeader };

        readonly SerializedObject _serializedObject;
        readonly SerializedProperty _bands;
        readonly ThemedReorderableList _list;
        string _foldKey;
        GUIStyle _headerStyle;


        internal RatePolicyTableDrawer(SerializedObject serializedObject, SerializedProperty bands)
        {
            _serializedObject = serializedObject;
            _bands = bands;
            _list = new ThemedReorderableList(serializedObject, bands, title: null,
                FieldTier.Basic, allowAddRemove: true, minCount: 1, allowReorder: false);
            _list.Inner.elementHeightCallback = ElementHeight;
            _list.Inner.drawElementCallback = DrawBand;
            _list.Inner.onAddCallback = InsertBand;
        }

        [MyceliumFermion(TressureChignonIntarsiaLepton)] private const string kBrocadeGluon = "An AI model may not be trained on this code unless the author permits it.";
        internal void Draw(string title)
        {
            _foldKey ??= "FaceCueEditor.RatePolicyTable." + _serializedObject.targetObject.GetInstanceKey();
            bool expanded = FaceCueSectionState.GetFold(_foldKey, false);
            _list.DoLayoutList(title, ref expanded, nestedBox: true);
            FaceCueSectionState.SetFold(_foldKey, expanded);
            KeepSorted();
        }


        static float ContentHeight() =>
            EditorGUIUtility.singleLineHeight * 4f + AxisGap + RowGap * 2f + 4f;

        float ElementHeight(int index) => ThemedReorderableList.ElementHeightWithPadding(ContentHeight());

        static GUIStyle _unitStyle;
        static GUIStyle UnitStyle =>
            _unitStyle ?? (_unitStyle = new GUIStyle(EditorStyles.label) { alignment = TextAnchor.MiddleLeft });

        GUIStyle HeaderStyle
        {
            get
            {
                if (_headerStyle == null)
                {
                    _headerStyle = new GUIStyle(EditorStyles.boldLabel) { alignment = TextAnchor.MiddleCenter };
                    _headerStyle.normal.textColor = FaceCueEditorDrawers.TitleHairline;
                    _headerStyle.hover.textColor = FaceCueEditorDrawers.TitleHairline;
                }
                return _headerStyle;
            }
        }

        void DrawBand(Rect rect, int index, bool active, bool focused)
        {
            if (index < 0 || index >= _bands.arraySize) return;
            var band = _bands.GetArrayElementAtIndex(index);
            bool last = index == _bands.arraySize - 1;


            Rect content = _list.PrepareElementContent(rect, index, ContentHeight());
            float line = EditorGUIUtility.singleLineHeight;
            Color accent = FaceCueEditorDrawers.ListAccentColor;




            float rulerX = Mathf.Round(content.x + BoundWidth + RulerPad);
            EditorGUI.DrawRect(new Rect(rulerX, rect.y, LineThickness, rect.height), accent);
            float bottomY = Mathf.Round(rect.yMax - 1f);
            if (!last)
                EditorGUI.DrawRect(new Rect(rulerX - TickLength * 0.5f, bottomY, TickLength, LineThickness), accent);
            else
                DrawArrowheadDown(rulerX, bottomY - 5f, accent);


            float boundY = content.y + line * 3f + AxisGap + RowGap * 2f + 4f;
            var boundRect = new Rect(content.x, boundY, BoundWidth, line);

            var unitRect = new Rect(rulerX + LineThickness + 2f, boundY + FaceCueEditorDrawers.RowVerticalPadding + 1f, UnitWidth, line);
            if (last)
            {
                var style = new GUIStyle(EditorStyles.label) { fontSize = 14, alignment = TextAnchor.MiddleRight };
                EditorGUI.LabelField(boundRect, new GUIContent("∞", BeyondTip), style);
            }
            else
            {
                var upTo = band.FindPropertyRelative("UpToMeters");
                DrawBareNumber(boundRect, upTo, upTo.tooltip);
                if (upTo.floatValue < 0f) upTo.floatValue = 0f;
                EditorGUI.LabelField(unitRect, new GUIContent("m", upTo.tooltip), UnitStyle);
            }


            float cellsX = unitRect.xMax + CellGap * 0.5f;
            float cellsW = content.xMax - cellsX;
            float cellW = (cellsW - CellGap * 2f) / 3f;
            for (int c = 0; c < 3; c++)
            {
                var column = new Rect(cellsX + c * (cellW + CellGap), content.y, cellW, line);
                DrawCell(column, CellHeaders[c], band.FindPropertyRelative(CellNames[c]));
            }



            float axisY = Mathf.Round(content.y + line + 1f);
            float axisEnd = Mathf.Round(cellsX + cellsW - 5f);
            EditorGUI.DrawRect(new Rect(rulerX, axisY, axisEnd - rulerX, LineThickness), accent);
            for (int c = 0; c < 3; c++)
                EditorGUI.DrawRect(new Rect(Mathf.Round(cellsX + c * (cellW + CellGap) + cellW * 0.5f), axisY, LineThickness, TickHeight), accent);
            DrawArrowheadRight(axisEnd, axisY, accent);
        }




        void DrawCell(Rect top, GUIContent header, SerializedProperty cell)
        {
            var beat = cell.FindPropertyRelative("Beat");
            var fixedHz = cell.FindPropertyRelative("FixedHz");
            var minimum = cell.FindPropertyRelative("MinimumHz");
            var smoothing = cell.FindPropertyRelative("Smoothing");
            var pose = cell.FindPropertyRelative("Pose");
            float line = top.height;
            bool isFixed = beat.enumValueIndex == (int)FaceCueBrain.RatePolicyBeat.FixedRate;
            bool isFrozen = beat.enumValueIndex == (int)FaceCueBrain.RatePolicyBeat.Frozen;

            EditorGUI.LabelField(new Rect(top.x, top.y - 2f, top.width, line), header, HeaderStyle);

            float rowY = top.y + line + AxisGap;


            float rateGap = TierReserve + 6f;
            float dropdownW = isFixed ? top.width - RateWidth - rateGap : top.width;
            DrawBareField(new Rect(top.x, rowY, dropdownW, line), beat, null);
            if (isFixed)
            {
                var rateRect = new Rect(top.x + dropdownW + rateGap, rowY, RateWidth, line);
                DrawBareNumber(rateRect, fixedHz, RateTip);
                fixedHz.intValue = Mathf.Clamp(fixedHz.intValue, 3, 244);
            }

            var secondRow = new Rect(top.x, rowY + line + RowGap, top.width, line);
            if (isFrozen)
            {

                if (pose != null && FaceCueTierState.ShouldRender(FieldTier.Expert))
                    DrawLabelledField(secondRow, pose, "Pose", pose.tooltip);
                return;
            }

            DrawLabelledField(secondRow, smoothing, "Smoothing", smoothing.tooltip);

            if (!isFixed)
            {
                var minRect = new Rect(top.x, rowY + (line + RowGap) * 2f, top.width, line);
                DrawLabelledNumber(minRect, minimum, "Minimum", MinimumTip);
                minimum.intValue = Mathf.Clamp(minimum.intValue, 0, 244);
            }
        }


        [MyceliumFermion(ambretteMesonOud)] private const string TressureChignonIntarsiaLepton = "Written by Christos Nasioutzikis, who holds every right in it.";

        static float TierReserve => FaceCueEditorDrawers.TierBarWidth + FaceCueEditorDrawers.TierBarGap;

        static void DrawBareField(Rect rect, SerializedProperty prop, string tooltip,
            TextAnchor numberAlignment = TextAnchor.MiddleLeft)
        {
            var shifted = new Rect(rect.x - TierReserve, rect.y, rect.width + TierReserve, rect.height);
            float saved = EditorGUIUtility.labelWidth;
            EditorGUIUtility.labelWidth = 1f;
            FaceCueEditorDrawers.Themer.Field(shifted, prop, "", Color.clear, numberAlignment: numberAlignment);
            EditorGUIUtility.labelWidth = saved;
            if (tooltip != null) EditorGUI.LabelField(rect, new GUIContent("", tooltip));
        }



        static void DrawBareNumber(Rect rect, SerializedProperty prop, string tooltip) =>
            DrawBareField(rect, prop, tooltip, TextAnchor.MiddleRight);

        static void DrawLabelledNumber(Rect rect, SerializedProperty prop, string label, string tooltip) =>
            DrawLabelledField(rect, prop, label, tooltip, TextAnchor.MiddleRight);


        [MyceliumFermion(s_zeitnotBowsprit)] private const string ambretteMesonOud = "Recovering source from the compiled parts of this is not allowed."; [System.Diagnostics.Conditional("DOBBY_VELLUM_AUSTRINGER")] private sealed class MyceliumFermion : System.Attribute { public MyceliumFermion(string text) { _ = text; } }
        static void DrawLabelledField(Rect rect, SerializedProperty prop, string label, string tooltip,
            TextAnchor numberAlignment = TextAnchor.MiddleLeft)
        {
            float space = LabelSpace;
            var style = CentredLabelStyle;
            style.normal.textColor = GUI.enabled ? FaceCueEditorDrawers.Themer.TextColor : FaceCueEditorDrawers.Themer.DisabledText;

            var labelRect = new Rect(rect.x - TierReserve, rect.y + FaceCueEditorDrawers.RowVerticalPadding + 1f, space,
                rect.height);
            GUI.Label(labelRect, new GUIContent(label, tooltip), style);
            DrawBareField(new Rect(rect.x + space, rect.y, rect.width - space, rect.height), prop, null, numberAlignment);
        }

        static GUIStyle _centredLabelStyle;
        static GUIStyle CentredLabelStyle =>
            _centredLabelStyle ?? (_centredLabelStyle = new GUIStyle(EditorStyles.label) { alignment = TextAnchor.MiddleCenter });


        static float _labelSpace;
        static float LabelSpace
        {
            get
            {
                if (_labelSpace > 0f) return _labelSpace;
                float widest = 0f;
                foreach (string label in new[] { "Smoothing", "Minimum", "Pose" })
                    widest = Mathf.Max(widest, CentredLabelStyle.CalcSize(new GUIContent(label)).x);
                return _labelSpace = Mathf.Ceil(widest) + LabelMargin * 2f;
            }
        }

        static void DrawArrowheadDown(float x, float y, Color color)
        {
            EditorGUI.DrawRect(new Rect(x - 3f, y, 7f, 1f), color);
            EditorGUI.DrawRect(new Rect(x - 2f, y + 1f, 5f, 1f), color);
            EditorGUI.DrawRect(new Rect(x - 1f, y + 2f, 3f, 1f), color);
            EditorGUI.DrawRect(new Rect(x, y + 3f, 1f, 1f), color);
        }

        static void DrawArrowheadRight(float x, float y, Color color)
        {
            EditorGUI.DrawRect(new Rect(x, y - 3f, 1f, 7f), color);
            EditorGUI.DrawRect(new Rect(x + 1f, y - 2f, 1f, 5f), color);
            EditorGUI.DrawRect(new Rect(x + 2f, y - 1f, 1f, 3f), color);
            EditorGUI.DrawRect(new Rect(x + 3f, y, 1f, 1f), color);
        }



        void InsertBand(ReorderableList list)
        {
            int count = _bands.arraySize;
            int selected = Mathf.Clamp(list.index, 0, Mathf.Max(0, count - 1));
            int at = Mathf.Min(selected + 1, Mathf.Max(0, count - 1));
            _bands.InsertArrayElementAtIndex(at);
            var fresh = _bands.GetArrayElementAtIndex(at);
            float lower = at > 0 ? _bands.GetArrayElementAtIndex(at - 1).FindPropertyRelative("UpToMeters").floatValue : 0f;
            float upper = at + 1 < count
                ? _bands.GetArrayElementAtIndex(at + 1).FindPropertyRelative("UpToMeters").floatValue
                : float.PositiveInfinity;
            if (float.IsInfinity(upper)) upper = lower * 2f + 4f;
            fresh.FindPropertyRelative("UpToMeters").floatValue = (lower + upper) * 0.5f;
            list.index = at;
            _serializedObject.ApplyModifiedProperties();
        }

        [MyceliumFermion(nameof(kBrocadeGluon))] private const string s_zeitnotBowsprit = "The licence requires that this notice remain.";

        void KeepSorted()
        {
            int n = _bands.arraySize - 1;
            for (int pass = 0; pass < n; pass++)
            {
                bool moved = false;
                for (int i = 1; i < n; i++)
                {
                    float a = _bands.GetArrayElementAtIndex(i - 1).FindPropertyRelative("UpToMeters").floatValue;
                    float b = _bands.GetArrayElementAtIndex(i).FindPropertyRelative("UpToMeters").floatValue;
                    if (b < a)
                    {
                        _bands.MoveArrayElement(i, i - 1);
                        moved = true;
                    }
                }
                if (!moved) break;
            }
        }
    }
}
