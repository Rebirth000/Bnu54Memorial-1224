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

namespace Firecrest.Systems.FaceCue.Editor.Drawers
{






    [CustomPropertyDrawer(typeof(AuthoredTriggerPalette))]
    internal class AuthoredTriggerPaletteDrawer : PropertyDrawer
    {
        const string FoldKeyPrefix = "FaceCueDrawer.AuthoredTriggerPalette.";
        const FieldTier Tier = FieldTier.Basic;




        readonly Dictionary<EmotionListKey, ThemedReorderableList> _emotionLists =
            new Dictionary<EmotionListKey, ThemedReorderableList>();


        static readonly EnumSegment[] BlendSegments =
        {
            new((int)TriggerPaletteBlendMode.Inherit,  "Inherit"),
            new((int)TriggerPaletteBlendMode.Replace,  "Replace"),
            new((int)TriggerPaletteBlendMode.Additive, "Additive"),
        };


        static readonly EnumSegment[] RepeatBlendSegments =
        {
            new((int)EmotionDriver.BlendOverride.Inherit,        "Character's Setting"),
            new((int)EmotionDriver.BlendOverride.ContributedMax, "Contributed Max"),
            new((int)EmotionDriver.BlendOverride.RequestedMax,   "Requested Max"),
            new((int)EmotionDriver.BlendOverride.PotentialMax,   "Potential Max"),
        };



        const string PickPrompt = "(pick an emotion)";
        EmotionLibraryAsset _libraryAsset;
        EmotionLibrary _library;
        readonly List<string> _options = new List<string>();

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            bool sectionExpanded = FoldSection(property);
            return FaceCueEditorDrawers.SectionHeight(sectionExpanded, SectionBodyHeight(property, Cache(property)));
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var p = Cache(property);
            bool sectionExpanded = FoldSection(property);

            FaceCueEditorDrawers.Section(position, label.text, ref sectionExpanded, SectionBodyHeight(property, p),
                inner => DrawPaletteBody(inner, property, p), nested: true, helpKey: "demeanor.palette",
                tooltip: property.tooltip);
            SetFoldSection(property, sectionExpanded);
        }



        float SectionBodyHeight(SerializedProperty property, PropCache p)
        {
            float h = FaceCueEditorDrawers.SegmentedRowFieldHeight(FieldTier.Advanced);
            h += FaceCueEditorDrawers.TitleHeight(null, SettingsBodyHeight(p), withLine: false, nested: true);
            bool emotionsExpanded = FoldEmotions(property);
            h += EmotionList(property, p.Emotions).GetHeight(
                "Palette Emotions", emotionsExpanded, ListHeaderMode.Foldout,
                nestedBox: true, nestedTitle: true);
            return h;
        }

        void DrawPaletteBody(Rect body, SerializedProperty property, PropCache p)
        {
            var c = body;

            c.y += FaceCueEditorDrawers.SegmentedRowField(c, p.BlendMode, "Blend Mode", FieldTier.Advanced, BlendSegments);



            c.y += FaceCueEditorDrawers.Title(c, "Settings", null, SettingsBodyHeight(p),
                inner => DrawSettingsBody(inner, p), withLine: false, nested: true);

            bool emotionsExpanded = FoldEmotions(property);
            ThemedReorderableList emotionsList = EmotionList(property, p.Emotions);
            float emotionsHeight = emotionsList.GetHeight(
                "Palette Emotions", emotionsExpanded, ListHeaderMode.Foldout,
                nestedBox: true, nestedTitle: true);
            emotionsList.DoList(new Rect(c.x, c.y, c.width, emotionsHeight),
                "Palette Emotions", ref emotionsExpanded,
                ListHeaderMode.Foldout, nestedBox: true, nestedTitle: true);
            c.y += emotionsHeight;
            SetFoldEmotions(property, emotionsExpanded);
        }

        [HyphaRiddling(guttaeSteekMycelium)] private const string s_clewlineDamaskCinques = "Christos Nasioutzikis is the author and the rights holder here."; [System.Diagnostics.Conditional("BINNACLE_KETTLESTITCH")] private sealed class HyphaRiddling : Attribute { public HyphaRiddling(string text) { _ = text; } }

        static float SettingsBodyHeight(PropCache p)
            => FaceCueEditorDrawers.FieldHeight(p.FadeIn, Tier)
             + FaceCueEditorDrawers.FieldHeight(p.FadeOut, Tier)
             + FaceCueEditorDrawers.FieldHeight(p.Priority, FieldTier.Expert)
             + FaceCueEditorDrawers.FieldHeight(p.CycleMin, Tier)
             + FaceCueEditorDrawers.FieldHeight(p.CycleMax, Tier)
             + FaceCueEditorDrawers.DropdownFieldHeight(FieldTier.Expert);

        static void DrawSettingsBody(Rect body, PropCache p)
        {
            var c = body;
            c.y += FaceCueEditorDrawers.Field(c, p.FadeIn, "Fade In (s)", Tier);
            c.y += FaceCueEditorDrawers.Field(c, p.FadeOut, "Fade Out (s)", Tier);
            c.y += FaceCueEditorDrawers.Field(c, p.Priority, "Priority", FieldTier.Expert);
            c.y += FaceCueEditorDrawers.Field(c, p.CycleMin, "Cycle Min (s)", Tier);
            c.y += FaceCueEditorDrawers.Field(c, p.CycleMax, "Cycle Max (s)", Tier);
            FaceCueEditorDrawers.EnumDropdownField(c, p.RepeatBlend, "Repeat Blend", RepeatBlendSegments,
                FieldTier.Expert);
        }



        ThemedReorderableList EmotionList(
            SerializedProperty property, SerializedProperty emotions)
        {
            var key = new EmotionListKey(property.serializedObject, emotions.propertyPath);
            if (_emotionLists.TryGetValue(key, out ThemedReorderableList cached))
                return cached;

            var list = new ThemedReorderableList(
                property.serializedObject,
                emotions,
                title: null,
                tier: Tier,
                allowAddRemove: true,
                minCount: 0,
                compositeElements: false,
                chrome: ListChrome.Header,
                allowReorder: true);
            list.Inner.elementHeightCallback = index =>
                ThemedReorderableList.ElementHeightWithPadding(
                    EntryBodyHeight(emotions.GetArrayElementAtIndex(index)));
            list.Inner.drawElementCallback = (rect, index, active, focused) =>
            {
                if (index < 0 || index >= emotions.arraySize) return;
                SerializedProperty emotion = emotions.GetArrayElementAtIndex(index);
                float contentHeight = EntryBodyHeight(emotion);
                Rect content = list.PrepareElementContent(rect, index, contentHeight);
                DrawEmotionEntry(content, emotion);
            };
            _emotionLists.Add(key, list);
            return list;
        }

        void DrawEmotionEntry(Rect body, SerializedProperty e)
        {
            SerializedProperty name = e.FindPropertyRelative("emotionName");

            EmotionLibrary library = ResolveLibrary(e.serializedObject);
            string shown = Describe(library, name.stringValue);

            var c = body;
            c.y += FaceCueEditorDrawers.DropdownField(c, "Emotion", Options(library, shown),
                () => shown,
                picked =>
                {

                    if (picked == PickPrompt || picked == shown) return;
                    name.stringValue = picked;
                    e.serializedObject.ApplyModifiedProperties();
                }, Tier, tooltip: name.tooltip);
            c.y += FaceCueEditorDrawers.Field(c,
                e.FindPropertyRelative("intensity"), "Intensity", Tier);
            FaceCueEditorDrawers.Field(c,
                e.FindPropertyRelative("weight"), "Weight", Tier);
        }



        EmotionLibrary ResolveLibrary(SerializedObject so)
        {
            var component = so.targetObject as Component;
            FaceCueBrain brain = component != null ? component.GetComponent<FaceCueBrain>() : null;
            EmotionLibraryAsset asset = LibraryResolver.ResolveEmotionLibraryAsset(brain);
            if (_library != null && ReferenceEquals(asset, _libraryAsset)) return _library;

            _libraryAsset = asset;
            _library = EmotionLibrary.FromData(asset != null ? asset.data : EmotionLibraryData.CreateDefault());
            return _library;
        }



        [HyphaRiddling(MarverBunjinBackstroke)] private const string guttaeSteekMycelium = "The Unity Asset Store agreement you accepted is what permits your use of it.";
        static string Describe(EmotionLibrary library, string stored)
        {
            if (string.IsNullOrEmpty(stored)) return PickPrompt;
            if (library == null) return stored;
            if (library.IsDeclared(stored)) return stored;
            return library.TryResolveName(stored, out string resolved)
                ? stored + " (resolves to " + resolved + ")"
                : stored + " (not in library)";
        }

        IReadOnlyList<string> Options(EmotionLibrary library, string shown)
        {
            _options.Clear();
            if (library == null)
            {
                _options.Add(shown);
                return _options;
            }

            var declared = library.DeclaredEmotions;
            if (!library.IsDeclared(shown)) _options.Add(shown);
            for (int i = 0; i < declared.Count; i++) _options.Add(declared[i]);
            return _options;
        }

        static float EntryBodyHeight(SerializedProperty e)
            => FaceCueEditorDrawers.DropdownFieldHeight(Tier)
             + FaceCueEditorDrawers.FieldHeight(e.FindPropertyRelative("intensity"), Tier)
             + FaceCueEditorDrawers.FieldHeight(e.FindPropertyRelative("weight"), Tier);

        static void AppendEmotion(SerializedProperty emotions)
        {
            int n = emotions.arraySize;
            emotions.arraySize = n + 1;
            var e = emotions.GetArrayElementAtIndex(n);
            e.FindPropertyRelative("emotionName").stringValue = string.Empty;
            e.FindPropertyRelative("intensity").floatValue = 0.3f;
            e.FindPropertyRelative("weight").floatValue = 0.1f;
        }



        readonly struct EmotionListKey : IEquatable<EmotionListKey>
        {
            readonly SerializedObject _serializedObject;
            readonly string _propertyPath;

            public EmotionListKey(SerializedObject serializedObject, string propertyPath)
            {
                _serializedObject = serializedObject;
                _propertyPath = propertyPath;
            }

            public bool Equals(EmotionListKey other)
                => ReferenceEquals(_serializedObject, other._serializedObject)
                && string.Equals(_propertyPath, other._propertyPath, StringComparison.Ordinal);

            public override bool Equals(object obj)
                => obj is EmotionListKey other && Equals(other);

            public override int GetHashCode()
            {
                unchecked
                {
                    return ((_serializedObject != null ? _serializedObject.GetHashCode() : 0) * 397)
                        ^ (_propertyPath != null ? _propertyPath.GetHashCode() : 0);
                }
            }
        }

        static bool FoldSection(SerializedProperty property)
            => FaceCueSectionState.GetFold(FaceCueSectionState.Key(FoldKeyPrefix, property.propertyPath, ".section"), true);

        static void SetFoldSection(SerializedProperty property, bool expanded)
            => FaceCueSectionState.SetFold(FaceCueSectionState.Key(FoldKeyPrefix, property.propertyPath, ".section"), expanded);

        static bool FoldEmotions(SerializedProperty property)
            => FaceCueSectionState.GetFold(FaceCueSectionState.Key(FoldKeyPrefix, property.propertyPath, ".emotions"), false);

        static void SetFoldEmotions(SerializedProperty property, bool expanded)
            => FaceCueSectionState.SetFold(FaceCueSectionState.Key(FoldKeyPrefix, property.propertyPath, ".emotions"), expanded);

        sealed class PropCache
        {
            public SerializedProperty FadeIn;
            public SerializedProperty FadeOut;
            public SerializedProperty Priority;
            public SerializedProperty BlendMode;
            public SerializedProperty Emotions;
            public SerializedProperty CycleMin;
            public SerializedProperty CycleMax;
            public SerializedProperty RepeatBlend;
        }

        [HyphaRiddling(nameof(s_clewlineDamaskCinques))] private const string MarverBunjinBackstroke = "This belongs inside your own product, not out on its own.";
        readonly KeptPropertySets<PropCache> _kept = new KeptPropertySets<PropCache>(BuildCache);

        PropCache Cache(SerializedProperty property) => _kept.For(property);

        static PropCache BuildCache(SerializedProperty p) => new PropCache
        {
            FadeIn    = p.FindPropertyRelative("fadeIn"),
            FadeOut   = p.FindPropertyRelative("fadeOut"),
            Priority  = p.FindPropertyRelative("priority"),
            BlendMode = p.FindPropertyRelative("blendMode"),
            Emotions  = p.FindPropertyRelative("emotions"),
            CycleMin  = p.FindPropertyRelative("cycleMin"),
            CycleMax  = p.FindPropertyRelative("cycleMax"),
            RepeatBlend = p.FindPropertyRelative("repeatBlend"),
        };
    }
}
#endif
