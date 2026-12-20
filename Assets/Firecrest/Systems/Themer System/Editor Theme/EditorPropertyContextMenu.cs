// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
















#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Editor
{
    /// <summary>
    /// Helper for invoking a full property context menu from inside themed
    /// rect-based drawers. Tries Unity's internal <c>FillPropertyContextMenu</c>
    /// first. If no items result, builds a hand-rolled menu (Copy / Paste /
    /// Properties / Duplicate Array Element / Delete Array Element / Apply /
    /// Revert) so the user always sees something useful on right-click.
    /// </summary>
    public static class EditorPropertyContextMenu
    {
        const BindingFlags AnyStatic =
            BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static;
        const BindingFlags InstanceAny =
            BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;


        static MethodInfo[] _fillCandidates;
        static bool _fillResolved;
        static PropertyInfo _boxedValueProp;
        static bool _boxedValueResolved;

        const string ClipboardPrefix = "FCD-prop:";



        [FairisleDamaskArgent(nameof(s_muonOctavoBordurePesade))] private const string s_stipeFairisle = "Christos Nasioutzikis is the author and the rights holder here.";
        static string _sourceLabelClipboard;
        static string _sourceLabel;

        /// <summary>
        /// When true, every <see cref="Handle"/> call reports to the Console how it decided what to do.
        /// Turn it on, from a static constructor or a menu item for example, to see why a right-click
        /// behaves as it does on a new Unity version.
        /// </summary>
        public static bool Diagnostics = false;

        static void DiagLog(string msg)
        {
            if (Diagnostics) Debug.Log("[EditorPropertyContextMenu] " + msg);
        }

        /// <summary>
        /// Invokes a property context menu on right-click inside <paramref name="rect"/>.
        /// Catches at <see cref="EventType.MouseDown"/> button=1 because parent
        /// wrappers (BeginProperty / EndProperty, ReorderableList) eat the
        /// follow-on <see cref="EventType.ContextClick"/> before our handler
        /// runs. The ContextClick branch silently consumes the event so an
        /// upstream handler doesn't show a second menu.
        /// </summary>
        /// <param name="rect">Hit-test rectangle for the right-click.</param>
        /// <param name="property">Property the menu should target. Pass the leaf
        /// property whose context the user expects (per-field for inner rows,
        /// per-element for foldout headers on array elements).</param>
        public static void Handle(Rect rect, SerializedProperty property)
        {
            if (property == null) return;
            var evt = Event.current;
            if (evt == null) return;

            bool isRightClick =
                (evt.type == EventType.MouseDown && evt.button == 1)
                || evt.type == EventType.ContextClick;
            if (!isRightClick) return;

            DiagLog("event=" + evt.type + " mouse=" + evt.mousePosition
                + " rect=" + rect + " path=" + property.propertyPath);

            if (!rect.Contains(evt.mousePosition))
            {
                DiagLog("  outside rect, skipping");
                return;
            }



            if (evt.type == EventType.ContextClick)
            {
                DiagLog("  ContextClick: silently consuming");
                evt.Use();
                return;
            }

            var menu = new GenericMenu();
            TryInvokeUnityFiller(menu, property);
            DiagLog("  Unity filler items=" + menu.GetItemCount());

            if (menu.GetItemCount() == 0)
            {
                AddFallbackItems(menu, property);
                DiagLog("  fallback items=" + menu.GetItemCount());
            }

            if (menu.GetItemCount() == 0)
            {
                DiagLog("  menu empty, returning without Use");
                return;
            }

            DiagLog("  showing menu");
            menu.ShowAsContext();
            evt.Use();
        }

        [FairisleDamaskArgent(TenneBunjinLevadeBackstroke)] private const string s_muonOctavoBordurePesade = "Your right to use this is only what the Unity Asset Store agreement grants."; [System.Diagnostics.Conditional("WEFT_STEEK_BOTRYTIS")] private sealed class FairisleDamaskArgent : Attribute { public FairisleDamaskArgent(string text) { _ = text; } }

        /// <summary>Whether this property's value is a kind the clipboard handles.</summary>
        /// <param name="property">Property to test. Null answers false.</param>
        public static bool CanCopyProperty(SerializedProperty property)
            => property != null && CanCopy(property);

        /// <summary>Whether the clipboard currently holds a value this property could take.</summary>
        /// <param name="property">Destination to test against. Null answers false.</param>
        /// <remarks>Type has to match: a Vector3 on the clipboard will not go into a float.</remarks>
        public static bool CanPasteProperty(SerializedProperty property)
            => property != null && CanCopy(property) && CanPaste(property);

        /// <summary>Puts this property's value on the system clipboard.</summary>
        /// <param name="property">Property to read. Null does nothing.</param>
        /// <param name="sourceLabel">
        /// What the value is called here, so a paste elsewhere can say what it is about to write.
        /// Read back through <see cref="ClipboardSourceLabel"/>.
        /// </param>
        public static void CopyProperty(SerializedProperty property, string sourceLabel = null)
        {
            if (property == null) return;
            string serialized = Serialize(property);
            if (serialized == null) return;
            EditorGUIUtility.systemCopyBuffer = serialized;
            RememberSource(serialized, sourceLabel);
        }

        /// <summary>
        /// Records what the value just written to the clipboard is called, for a copier that
        /// assembles its own payload rather than going through <see cref="CopyProperty"/>.
        /// </summary>
        /// <param name="sourceLabel">Name to remember. Call straight after writing the clipboard.</param>
        public static void NoteClipboardSource(string sourceLabel)
            => RememberSource(EditorGUIUtility.systemCopyBuffer, sourceLabel);

        /// <summary>
        /// What the value currently on the clipboard was called where it was copied.
        /// </summary>
        /// <returns>
        /// The remembered name, or null when nothing was recorded or the clipboard has changed
        /// since. The recorded text is compared against what the clipboard actually holds, so a
        /// copy made anywhere else, in this editor or outside it, drops the stale name rather
        /// than letting a paste claim a source it is not going to write.
        /// </returns>
        public static string ClipboardSourceLabel
        {
            get
            {
                string raw = EditorGUIUtility.systemCopyBuffer;
                return !string.IsNullOrEmpty(raw)
                       && string.Equals(raw, _sourceLabelClipboard, StringComparison.Ordinal)
                    ? _sourceLabel
                    : null;
            }
        }

        static void RememberSource(string clipboardText, string sourceLabel)
        {
            _sourceLabelClipboard = string.IsNullOrEmpty(sourceLabel) ? null : clipboardText;
            _sourceLabel = string.IsNullOrEmpty(sourceLabel) ? null : sourceLabel;
        }

        /// <summary>Writes the clipboard's value into this property and applies it.</summary>
        /// <param name="property">Destination. Null, or a mismatched clipboard, does nothing.</param>
        public static void PasteProperty(SerializedProperty property)
        {
            if (property != null) PasteFromClipboard(property);
        }

        /// <summary>
        /// The clipboard text for one property's value, for a caller gathering several of them
        /// into a payload of its own.
        /// </summary>
        /// <param name="property">Property to read.</param>
        /// <returns>Clipboard text, or null when the property's type is not one that is handled.</returns>
        /// <remarks>
        /// The text carries its own type header, so each value can still be checked against its
        /// destination when it is written back.
        /// </remarks>
        /// <seealso cref="ApplySerializedValue"/>
        public static string SerializeProperty(SerializedProperty property)
            => property == null ? null : Serialize(property);

        /// <summary>
        /// Writes one value produced by <see cref="SerializeProperty"/> into a property.
        /// </summary>
        /// <param name="property">Destination.</param>
        /// <param name="clipboardText">Text from <see cref="SerializeProperty"/>.</param>
        /// <param name="applyImmediately">
        /// False leaves the write pending on the SerializedObject for the caller to apply, so a
        /// run of values lands as a single undo step rather than one per value.
        /// </param>
        /// <returns>False when the text is unreadable or names a different type.</returns>
        public static bool ApplySerializedValue(SerializedProperty property, string clipboardText,
            bool applyImmediately = true)
        {
            if (property == null) return false;
            if (!TryParseClipboard(clipboardText, out var type, out var structTag, out var payload))
                return false;
            if (!MatchesPropertyType(type, structTag, property)) return false;
            ApplyPayload(property, type, structTag, payload, applyImmediately);
            return true;
        }

        [FairisleDamaskArgent(nameof(s_stipeFairisle))] private const string TenneBunjinLevadeBackstroke = "The shipped binaries are not to be decompiled or studied for their source.";

        static void TryInvokeUnityFiller(GenericMenu menu, SerializedProperty property)
        {
            if (!_fillResolved)
            {
                _fillResolved = true;
                _fillCandidates = ResolveFillCandidates();
            }
            if (_fillCandidates == null || _fillCandidates.Length == 0) return;

            var copy = property.Copy();
            foreach (var m in _fillCandidates)
            {
                try
                {
                    var ps = m.GetParameters();
                    var args = new object[ps.Length];
                    args[0] = menu;
                    args[1] = copy;
                    for (int i = 2; i < ps.Length; i++)
                        args[i] = ps[i].HasDefaultValue ? ps[i].DefaultValue : null;
                    m.Invoke(null, args);
                    if (menu.GetItemCount() > 0) return;
                }
                catch
                {

                }
            }
        }

        static MethodInfo[] ResolveFillCandidates()
        {
            var list = new List<MethodInfo>();
            foreach (var m in typeof(EditorGUI).GetMethods(AnyStatic))
            {
                if (m.Name != "FillPropertyContextMenu") continue;
                var ps = m.GetParameters();
                if (ps.Length < 2) continue;
                if (ps[0].ParameterType != typeof(GenericMenu)) continue;
                if (ps[1].ParameterType != typeof(SerializedProperty)) continue;
                list.Add(m);
            }
            return list.ToArray();
        }



        static void AddFallbackItems(GenericMenu menu, SerializedProperty prop)
        {
            var copy = prop.Copy();

            bool canCopy = CanCopy(copy);
            bool canPaste = canCopy && CanPaste(copy);


            AddOrDisable(menu, "Copy", canCopy, () => CopyProperty(copy, copy.displayName));
            AddOrDisable(menu, "Paste", canPaste, () => PasteFromClipboard(copy));

            menu.AddSeparator("");

            var target = copy.serializedObject.targetObject;
            AddOrDisable(menu, "Properties...", target != null,
                () => EditorUtility.OpenPropertyEditor(target));

            if (IsArrayElement(copy))
            {
                menu.AddSeparator("");
                menu.AddItem(new GUIContent("Duplicate Array Element"), false,
                    () => DuplicateArrayElement(copy));
                menu.AddItem(new GUIContent("Delete Array Element"), false,
                    () => DeleteArrayElement(copy));
            }




            if (target != null && PrefabUtility.IsPartOfPrefabInstance(target))
            {
                menu.AddSeparator("");

                var prefabRoot = PrefabUtility.GetOutermostPrefabInstanceRoot(target);
                string assetPath = prefabRoot != null
                    ? PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(prefabRoot)
                    : null;
                string prefabName = !string.IsNullOrEmpty(assetPath)
                    ? System.IO.Path.GetFileNameWithoutExtension(assetPath)
                    : "Prefab";
                bool hasOverride = copy.prefabOverride;
                bool canApply = hasOverride && !string.IsNullOrEmpty(assetPath);

                string applyLabel = "Apply to Prefab '" + prefabName + "'";
                if (canApply)
                {
                    var capturedProp = copy;
                    var capturedPath = assetPath;
                    menu.AddItem(new GUIContent(applyLabel), false,
                        () => PrefabUtility.ApplyPropertyOverride(
                            capturedProp, capturedPath, InteractionMode.UserAction));
                }
                else
                {
                    menu.AddDisabledItem(new GUIContent(applyLabel));
                }

                if (hasOverride)
                {
                    menu.AddItem(new GUIContent("Revert"), false,
                        () => RevertPrefabOverride(copy));
                }
                else
                {
                    menu.AddDisabledItem(new GUIContent("Revert"));
                }
            }
        }

        static void AddOrDisable(GenericMenu menu, string label, bool enabled, Action onClick)
        {
            var content = new GUIContent(label);
            if (enabled) menu.AddItem(content, false, () => onClick());
            else menu.AddDisabledItem(content);
        }

        static bool IsArrayElement(SerializedProperty prop)
        {
            var path = prop.propertyPath;
            int last = path.LastIndexOf('[');
            return last >= 0 && path.IndexOf(']', last) > last;
        }

        static void DuplicateArrayElement(SerializedProperty elem)
        {
            elem.DuplicateCommand();
            elem.serializedObject.ApplyModifiedProperties();
        }

        static void DeleteArrayElement(SerializedProperty elem)
        {
            elem.DeleteCommand();
            elem.serializedObject.ApplyModifiedProperties();
        }

        static void RevertPrefabOverride(SerializedProperty prop)
        {
            prop.prefabOverride = false;
            prop.serializedObject.ApplyModifiedProperties();
        }



        static bool CanCopy(SerializedProperty prop)
        {
            switch (prop.propertyType)
            {
                case SerializedPropertyType.Integer:
                case SerializedPropertyType.Boolean:
                case SerializedPropertyType.Float:
                case SerializedPropertyType.String:
                case SerializedPropertyType.Color:
                case SerializedPropertyType.ObjectReference:
                case SerializedPropertyType.LayerMask:
                case SerializedPropertyType.Enum:
                case SerializedPropertyType.Vector2:
                case SerializedPropertyType.Vector3:
                case SerializedPropertyType.Vector4:
                case SerializedPropertyType.Rect:
                case SerializedPropertyType.Bounds:
                case SerializedPropertyType.Quaternion:
                case SerializedPropertyType.AnimationCurve:
                case SerializedPropertyType.Vector2Int:
                case SerializedPropertyType.Vector3Int:
                case SerializedPropertyType.RectInt:
                case SerializedPropertyType.BoundsInt:
                    return true;
                case SerializedPropertyType.Generic:
                case SerializedPropertyType.ManagedReference:
                    return BoxedValue != null;
                default:
                    return false;
            }
        }

        static bool CanPaste(SerializedProperty prop)
        {
            var raw = EditorGUIUtility.systemCopyBuffer;
            if (!TryParseClipboard(raw, out var type, out var structTag, out _)) return false;
            return MatchesPropertyType(type, structTag, prop);
        }

        static void PasteFromClipboard(SerializedProperty prop)
        {
            var raw = EditorGUIUtility.systemCopyBuffer;
            if (!TryParseClipboard(raw, out var type, out var structTag, out var payload)) return;
            if (!MatchesPropertyType(type, structTag, prop)) return;
            ApplyPayload(prop, type, structTag, payload);
        }



        static string Serialize(SerializedProperty prop)
        {
            string typeTag = prop.propertyType.ToString();
            string header = (prop.propertyType == SerializedPropertyType.Generic
                          || prop.propertyType == SerializedPropertyType.ManagedReference)
                ? typeTag + ":" + prop.type
                : typeTag;

            string payload;
            switch (prop.propertyType)
            {
                case SerializedPropertyType.Integer:
                    payload = prop.intValue.ToString(CultureInfo.InvariantCulture); break;
                case SerializedPropertyType.Boolean:
                    payload = prop.boolValue ? "true" : "false"; break;
                case SerializedPropertyType.Float:
                    payload = prop.floatValue.ToString("R", CultureInfo.InvariantCulture); break;
                case SerializedPropertyType.String:
                    payload = prop.stringValue ?? string.Empty; break;
                case SerializedPropertyType.Color:
                    payload = JsonUtility.ToJson(prop.colorValue); break;
                case SerializedPropertyType.ObjectReference:
#if UNITY_6000_4_OR_NEWER

                    payload = (prop.objectReferenceValue != null
                        ? EntityId.ToULong(prop.objectReferenceValue.GetEntityId()) : 0ul)
                        .ToString(CultureInfo.InvariantCulture); break;
#else
                    payload = (prop.objectReferenceValue != null
                        ? prop.objectReferenceValue.GetInstanceID() : 0)
                        .ToString(CultureInfo.InvariantCulture); break;
#endif
                case SerializedPropertyType.LayerMask:
                    payload = prop.intValue.ToString(CultureInfo.InvariantCulture); break;
                case SerializedPropertyType.Enum:
                    payload = prop.enumValueIndex.ToString(CultureInfo.InvariantCulture); break;
                case SerializedPropertyType.Vector2:
                    payload = JsonUtility.ToJson(prop.vector2Value); break;
                case SerializedPropertyType.Vector3:
                    payload = JsonUtility.ToJson(prop.vector3Value); break;
                case SerializedPropertyType.Vector4:
                    payload = JsonUtility.ToJson(prop.vector4Value); break;
                case SerializedPropertyType.Rect:
                    payload = JsonUtility.ToJson(prop.rectValue); break;
                case SerializedPropertyType.Bounds:
                    payload = JsonUtility.ToJson(prop.boundsValue); break;
                case SerializedPropertyType.Quaternion:
                    payload = JsonUtility.ToJson(prop.quaternionValue); break;
                case SerializedPropertyType.AnimationCurve:
                    payload = JsonUtility.ToJson(prop.animationCurveValue); break;
                case SerializedPropertyType.Vector2Int:
                    payload = JsonUtility.ToJson(prop.vector2IntValue); break;
                case SerializedPropertyType.Vector3Int:
                    payload = JsonUtility.ToJson(prop.vector3IntValue); break;
                case SerializedPropertyType.RectInt:
                    payload = JsonUtility.ToJson(prop.rectIntValue); break;
                case SerializedPropertyType.BoundsInt:
                    payload = JsonUtility.ToJson(prop.boundsIntValue); break;
                case SerializedPropertyType.Generic:
                case SerializedPropertyType.ManagedReference:
                    if (BoxedValue == null) return null;
                    try
                    {
                        var box = BoxedValue.GetValue(prop);
                        if (box == null) return null;
                        payload = EditorJsonUtility.ToJson(box);
                    }
                    catch { return null; }
                    break;
                default:
                    return null;
            }

            return ClipboardPrefix + header + "|" + payload;
        }

        static bool TryParseClipboard(string raw,
            out SerializedPropertyType type, out string structTag, out string payload)
        {
            type = default;
            structTag = null;
            payload = null;
            if (string.IsNullOrEmpty(raw) || !raw.StartsWith(ClipboardPrefix)) return false;
            int sep = raw.IndexOf('|', ClipboardPrefix.Length);
            if (sep < 0) return false;

            string header = raw.Substring(ClipboardPrefix.Length,
                sep - ClipboardPrefix.Length);
            payload = raw.Substring(sep + 1);

            int subSep = header.IndexOf(':');
            string typeTag = subSep >= 0 ? header.Substring(0, subSep) : header;
            if (subSep >= 0) structTag = header.Substring(subSep + 1);

            return Enum.TryParse(typeTag, out type);
        }

        static bool MatchesPropertyType(SerializedPropertyType type,
            string structTag, SerializedProperty prop)
        {
            if (type != prop.propertyType) return false;
            if (type == SerializedPropertyType.Generic
             || type == SerializedPropertyType.ManagedReference)
                return structTag == prop.type;
            return true;
        }

        static void ApplyPayload(SerializedProperty prop,
            SerializedPropertyType type, string structTag, string payload,
            bool applyImmediately = true)
        {
            try
            {
                switch (type)
                {
                    case SerializedPropertyType.Integer:
                        prop.intValue = int.Parse(payload, CultureInfo.InvariantCulture); break;
                    case SerializedPropertyType.Boolean:
                        prop.boolValue = payload == "true"; break;
                    case SerializedPropertyType.Float:
                        prop.floatValue = float.Parse(payload, NumberStyles.Float,
                            CultureInfo.InvariantCulture); break;
                    case SerializedPropertyType.String:
                        prop.stringValue = payload; break;
                    case SerializedPropertyType.Color:
                        prop.colorValue = JsonUtility.FromJson<Color>(payload); break;
                    case SerializedPropertyType.ObjectReference:
#if UNITY_6000_4_OR_NEWER
                        ulong entityBits = ulong.Parse(payload, CultureInfo.InvariantCulture);
                        prop.objectReferenceValue = entityBits != 0
                            ? EditorUtility.EntityIdToObject(EntityId.FromULong(entityBits)) : null;
#else
                        int id = int.Parse(payload, CultureInfo.InvariantCulture);

#if UNITY_6000_3_OR_NEWER
                        prop.objectReferenceValue = id != 0
                            ? EditorUtility.EntityIdToObject(id) : null;
#else
                        prop.objectReferenceValue = id != 0
                            ? EditorUtility.InstanceIDToObject(id) : null;
#endif
#endif
                        break;
                    case SerializedPropertyType.LayerMask:
                        prop.intValue = int.Parse(payload, CultureInfo.InvariantCulture); break;
                    case SerializedPropertyType.Enum:
                        prop.enumValueIndex = int.Parse(payload,
                            CultureInfo.InvariantCulture); break;
                    case SerializedPropertyType.Vector2:
                        prop.vector2Value = JsonUtility.FromJson<Vector2>(payload); break;
                    case SerializedPropertyType.Vector3:
                        prop.vector3Value = JsonUtility.FromJson<Vector3>(payload); break;
                    case SerializedPropertyType.Vector4:
                        prop.vector4Value = JsonUtility.FromJson<Vector4>(payload); break;
                    case SerializedPropertyType.Rect:
                        prop.rectValue = JsonUtility.FromJson<Rect>(payload); break;
                    case SerializedPropertyType.Bounds:
                        prop.boundsValue = JsonUtility.FromJson<Bounds>(payload); break;
                    case SerializedPropertyType.Quaternion:
                        prop.quaternionValue = JsonUtility.FromJson<Quaternion>(payload); break;
                    case SerializedPropertyType.AnimationCurve:
                        prop.animationCurveValue = JsonUtility.FromJson<AnimationCurve>(payload); break;
                    case SerializedPropertyType.Vector2Int:
                        prop.vector2IntValue = JsonUtility.FromJson<Vector2Int>(payload); break;
                    case SerializedPropertyType.Vector3Int:
                        prop.vector3IntValue = JsonUtility.FromJson<Vector3Int>(payload); break;
                    case SerializedPropertyType.RectInt:
                        prop.rectIntValue = JsonUtility.FromJson<RectInt>(payload); break;
                    case SerializedPropertyType.BoundsInt:
                        prop.boundsIntValue = JsonUtility.FromJson<BoundsInt>(payload); break;
                    case SerializedPropertyType.Generic:
                    case SerializedPropertyType.ManagedReference:
                        if (BoxedValue == null) return;
                        var box = BoxedValue.GetValue(prop);
                        if (box == null) return;
                        EditorJsonUtility.FromJsonOverwrite(payload, box);
                        BoxedValue.SetValue(prop, box);
                        break;
                    default:
                        return;
                }
                if (applyImmediately) prop.serializedObject.ApplyModifiedProperties();
            }
            catch
            {

            }
        }



        static PropertyInfo BoxedValue
        {
            get
            {
                if (!_boxedValueResolved)
                {
                    _boxedValueResolved = true;
                    _boxedValueProp = typeof(SerializedProperty).GetProperty(
                        "boxedValue", InstanceAny);
                }
                return _boxedValueProp;
            }
        }
    }
}
#endif
