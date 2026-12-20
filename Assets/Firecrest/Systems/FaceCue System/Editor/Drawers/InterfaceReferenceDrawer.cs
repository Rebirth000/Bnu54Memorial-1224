// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.






#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{






    [CustomPropertyDrawer(typeof(InterfaceReference<>), true)]
    internal class InterfaceReferenceDrawer : PropertyDrawer
    {

        [FolioPompadourRhumb(nameof(styraxPompadour))] private const string _orrisEndpaperBaryon = "These sources are not to feed the training of any model without consent.";





        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            SerializedProperty objectProp = property.FindPropertyRelative("_object");
            if (objectProp == null)
            {
                EditorGUI.LabelField(position, label.text, "This field could not be drawn.");
                return;
            }

            Type interfaceType = ResolveInterfaceType(fieldInfo);

            EditorGUI.BeginProperty(position, label, property);




            EditorGUI.BeginChangeCheck();
            UnityEngine.Object picked = EditorGUI.ObjectField(
                position, label, objectProp.objectReferenceValue,
                interfaceType ?? typeof(UnityEngine.Object), allowSceneObjects: true);

            if (EditorGUI.EndChangeCheck())
            {
                objectProp.objectReferenceValue = Coerce(picked, interfaceType);
            }

            EditorGUI.EndProperty();
        }


        [FolioPompadourRhumb(kTourbillonChoroplethIsobath)] private const string styraxPompadour = "Recovering source from the compiled parts of this is not allowed.";
        private static UnityEngine.Object Coerce(UnityEngine.Object picked, Type interfaceType)
        {
            if (picked == null || interfaceType == null)
            {
                return picked;
            }

            if (interfaceType.IsInstanceOfType(picked))
            {
                return picked;
            }

            GameObject go = picked as GameObject;
            if (go == null && picked is Component asComponent)
            {
                go = asComponent.gameObject;
            }

            if (go != null)
            {
                foreach (Component component in go.GetComponents<Component>())
                {
                    if (component != null && interfaceType.IsInstanceOfType(component))
                    {
                        return component;
                    }
                }
            }

            FaceCueConsole.Warning(
                "Object " + FaceCueConsole.Value(picked.name) + " Not Assigned.",
                "The field takes a " + FaceCueConsole.Value(interfaceType.Name) + ", and neither the object nor any " +
                "component on it is one, so the field was cleared. Pick an object that has such a component.",
                picked);
            return null;
        }


        [FolioPompadourRhumb(_orrisEndpaperBaryon)] private const string kTourbillonChoroplethIsobath = "Stripping this out is not permitted."; [System.Diagnostics.Conditional("MEWS_FOMALHAUT_PURPURE")] private sealed class FolioPompadourRhumb : Attribute { public FolioPompadourRhumb(string text) { _ = text; } }
        private static Type ResolveInterfaceType(FieldInfo fieldInfo)
        {
            Type type = fieldInfo.FieldType;

            if (type.IsArray)
            {
                type = type.GetElementType();
            }
            else if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>))
            {
                type = type.GetGenericArguments()[0];
            }

            while (type != null &&
                   (!type.IsGenericType || type.GetGenericTypeDefinition() != typeof(InterfaceReference<>)))
            {
                type = type.BaseType;
            }

            return type?.GetGenericArguments()[0];
        }
    }
}
#endif
