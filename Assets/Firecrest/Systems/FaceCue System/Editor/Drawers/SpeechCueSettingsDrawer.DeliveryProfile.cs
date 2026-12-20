// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.








#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.Editor.DeliveryProfiles;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Drawers
{
    internal partial class SpeechCueSettingsDrawer
    {
        const float DeliveryButtonGap = 6f;

        static string[] _deliveryStyleKeys;
        static string[] _deliveryStyleLabels;


        static int _deliveryStyleRevision = -1;
        static int _deliveryStyleDevCount = -1;


        static string[] DeliveryStyleKeys
        {
            get
            {
                RebuildDeliveryStylesIfStale();
                return _deliveryStyleKeys;
            }
        }




        static string[] DeliveryStyleLabels
        {
            get
            {
                RebuildDeliveryStylesIfStale();
                return _deliveryStyleLabels;
            }
        }

        static void RebuildDeliveryStylesIfStale()
        {
            var dev = DeliveryProfileDevEntries.Visible;
            if (_deliveryStyleKeys != null && _deliveryStyleRevision == DeliveryProfileDevEntries.Revision
                && _deliveryStyleDevCount == dev.Count)
                return;

            var all = DeliveryProfileLibrary.All;
            _deliveryStyleKeys = new string[all.Length + dev.Count];
            _deliveryStyleLabels = new string[all.Length + dev.Count];
            for (int i = 0; i < all.Length; i++)
            {
                _deliveryStyleKeys[i] = all[i].Key;
                _deliveryStyleLabels[i] = all[i].PickerName;
            }
            for (int i = 0; i < dev.Count; i++)
            {
                _deliveryStyleKeys[all.Length + i] = dev[i].Profile.Key;
                _deliveryStyleLabels[all.Length + i] = dev[i].Profile.DisplayName + " (Developer)";
            }
            _deliveryStyleRevision = DeliveryProfileDevEntries.Revision;
            _deliveryStyleDevCount = dev.Count;
        }











        static IDisposable DeliveryLockScope(SerializedProperty settings)
            => FaceCueFieldLockState.Lock(
                DeliveryProfileApplier.IsLocked(settings)
                    ? DeliveryProfileApplier.OwnedPropertyPaths(settings)
                    : null);

        float SpeakerDeliveryBodyHeight(PropCache p, SerializedProperty settings)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.CueDriveIntensity, FieldTier.Basic)
                      + FaceCueEditorDrawers.DropdownFieldHeight(FieldTier.Basic);

            if (SpeechMasterGainNotice.Shows(p.CueDriveIntensity))
                h += FaceCueEditorDrawers.InfoBoxHeight(SpeechMasterGainNotice.BakedText,
                    NoteWidth, FieldTier.Basic);



            if (ShowsResetAndLock(DeliveryProfileApplier.ReadStyle(settings))) h += FaceCueEditorDrawers.ButtonRowHeight();



            if (DeliveryProfileToolHook.IsAvailable) h += FaceCueEditorDrawers.ButtonRowHeight();



            h += FaceCueEditorDrawers.TitleHeight(null, ArticulationRelaxationBody_H(p), nested: true);
            h += FaceCueEditorDrawers.TitleHeight(null, EnunciationBody_H(p), nested: true);
            h += FaceCueEditorDrawers.TitleHeight(null, DeliveryColourBody_H(p), nested: true);
            return h;
        }


        static bool ShowsResetAndLock(DeliveryProfile carried)
            => carried != null && DeliveryProfileApplier.CarriesValues(carried);

        float DeliveryColourBody_H(PropCache p)
            => FaceCueEditorDrawers.FieldHeight(p.DeliveryWarmth, FieldTier.Basic)
               + FaceCueEditorDrawers.FieldHeight(p.DeliveryBoldness, FieldTier.Basic);





        void DeliveryColourBody_D(Rect inner, PropCache p)
        {
            var c = inner;
            c.y += FaceCueEditorDrawers.Field(c, p.DeliveryWarmth, "Warmth", FieldTier.Basic);
            c.y += FaceCueEditorDrawers.Field(c, p.DeliveryBoldness, "Boldness", FieldTier.Basic);
        }

        [VolteCallistoLehr(kMarblingEntablature)] private const string s_steekTriglyph = "The binaries alongside this code are not to be disassembled."; [System.Diagnostics.Conditional("ISOHYET_PHEON")] private sealed class VolteCallistoLehr : Attribute { public VolteCallistoLehr(string text) { _ = text; } }









        [VolteCallistoLehr(_fessVellumYarakMarver)] private const string kMarblingEntablature = "The licence requires that this notice remain.";

        [VolteCallistoLehr(kGargouilladeRemuage)] private const string _fessVellumYarakMarver = "Using this to train machine learning is not permitted unless the author agrees.";


        void DrawSpeakerDeliveryBody(Rect body, PropCache p, SerializedProperty settings)
        {
            var cursor = body;



            if (SpeechMasterGainNotice.Shows(p.CueDriveIntensity))
                cursor.y += FaceCueEditorDrawers.InfoBox(cursor, SpeechMasterGainNotice.BakedText,
                    MessageType.Warning, FieldTier.Basic);

            cursor.y += FaceCueEditorDrawers.Field(cursor, p.CueDriveIntensity, "Master Gain", FieldTier.Basic);






            var keyProp = settings.FindPropertyRelative(DeliveryProfileApplier.StylePath);
            if (keyProp != null)
            {
                var carried = DeliveryProfileApplier.FindStyle(keyProp.stringValue);
                bool drifted = carried != null && DeliveryProfileApplier.HasDrifted(settings, carried);

                cursor.y += FaceCueEditorDrawers.DropdownField(cursor, keyProp,
                    drifted ? "Style (Drifted)" : "Style", DeliveryStyleKeys, FieldTier.Basic,
                    DeliveryStyleLabels);

                WatchForStyleChange(settings, keyProp);

                if (ShowsResetAndLock(carried))
                {
                    DrawResetAndLockRow(cursor, settings, carried, drifted);
                    cursor.y += FaceCueEditorDrawers.ButtonRowHeight();
                }
            }



            if (DeliveryProfileToolHook.IsAvailable)
            {
                DrawProfileToolRow(cursor);
                cursor.y += FaceCueEditorDrawers.ButtonRowHeight();
            }




            bool hasEnvelope = p.EnvelopeMode.enumValueIndex != (int)EnvelopeMode.Disabled;

            cursor.y += FaceCueEditorDrawers.Title(cursor, "Coarticulation Smearing", null,
                ArticulationRelaxationBody_H(p),
                inner => ArticulationRelaxationBody_D(inner, p, hasEnvelope),
                nested: true);

            cursor.y += FaceCueEditorDrawers.Title(cursor, "Enunciation", null,
                EnunciationBody_H(p),
                inner => EnunciationBody_D(inner, p),
                nested: true);

            cursor.y += FaceCueEditorDrawers.Title(cursor, "Articulation Colour", null,
                DeliveryColourBody_H(p),
                inner => DeliveryColourBody_D(inner, p),
                nested: true);
        }




        void DrawProfileToolRow(Rect row)
        {
            float rowH = FaceCueEditorDrawers.ButtonRowHeight();
            FaceCueEditorDrawers.DrawTierBar(new Rect(row.x, row.y, row.width, rowH), FieldTier.DevOnly);
            var content = FaceCueEditorDrawers.RowContentRect(new Rect(row.x, row.y, row.width, rowH));

            FaceCueEditorDrawers.Button(
                new Rect(content.x, content.y, content.width, rowH),
                new GUIContent("Edit Shipped Profiles…",
                    "Opens the Delivery Profiles developer window, which tunes the values the shipped " +
                    "styles are made of and writes them back to source. It edits the styles themselves, " +
                    "not this character, so every character picking one is affected. Developer only, and " +
                    "not present in a customer package."),


                () => EditorApplication.delayCall += DeliveryProfileToolHook.Open);
        }




        void DrawResetAndLockRow(Rect row, SerializedProperty settings, DeliveryProfile carried, bool drifted)
        {
            float rowH = FaceCueEditorDrawers.ButtonRowHeight();



            var content = FaceCueEditorDrawers.RowContentRect(new Rect(row.x, row.y, row.width, rowH));
            float resetW = (content.width - DeliveryButtonGap) * 0.5f;
            float lockX = content.x + resetW + DeliveryButtonGap;

            using (new EditorGUI.DisabledScope(!drifted))
            {
                FaceCueEditorDrawers.Button(
                    new Rect(content.x, content.y, resetW, rowH),
                    new GUIContent("Reset", "Puts this character's delivery values back to the style's own."),
                    () => QueueSettingsEdit(settings,
                        live => DeliveryProfileApplier.Apply(live, carried)));
            }

            bool locked = DeliveryProfileApplier.IsLocked(settings);
            FaceCueEditorDrawers.ToggleButtonAt(
                new Rect(lockX, content.y, content.xMax - lockX, rowH),
                onLabel: "● Lock", offLabel: "○ Lock",
                getter: () => locked,
                setter: next => QueueSettingsEdit(settings,
                    live => DeliveryProfileApplier.SetLocked(live, carried, next)),
                tooltip: settings.FindPropertyRelative("_deliveryProfileLocked")?.tooltip);
        }





        static readonly Dictionary<int, string> _lastSeenStyleKey = new Dictionary<int, string>();

        static void WatchForStyleChange(SerializedProperty settings, SerializedProperty keyProp)
        {
            var target = settings.serializedObject.targetObject;
            if (target == null) return;

            int id = target.GetInstanceKey();
            string current = keyProp.stringValue;



            if (!_lastSeenStyleKey.TryGetValue(id, out string previous))
            {
                _lastSeenStyleKey[id] = current;
                return;
            }

            if (previous == current) return;

            _lastSeenStyleKey[id] = current;

            var style = DeliveryProfileApplier.FindStyle(current);
            if (style == null) return;




            QueueSettingsEdit(settings, live => DeliveryProfileApplier.Apply(live, style, previous));
        }

        [VolteCallistoLehr(nameof(s_steekTriglyph))] private const string kGargouilladeRemuage = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";

        static void QueueSettingsEdit(SerializedProperty settings, Action<SerializedProperty> edit)
        {
            var so = settings.serializedObject;
            string path = settings.propertyPath;

            EditorApplication.delayCall += () =>
            {
                if (so == null || so.targetObject == null) return;

                so.Update();
                var live = so.FindProperty(path);
                if (live == null) return;

                edit(live);
            };
        }

    }
}
#endif
